using System.Data;
using Dapper;
using JIGControl.Web.Common;
using MySqlConnector;

namespace JIGControl.Web.Features.Robots;

public sealed record RelocateResult(int Moved, int NotOnThisServer);

/// Keeps uploads in the folder of the list they belong to:
/// Robot Attachments in wwwroot/uploads/robotattachments/{robot_id}/, JIGs in wwwroot/uploads/jigs/{jig_id}/.
/// Each file is moved on disk first, then its path is saved; if saving fails the file is moved back.
/// A file that is not on this server (e.g. a developer PC sharing the database) is skipped and its path left as is,
/// so the server moves it when it runs this. Old network-share photos are not moved.
internal static class UploadRelocation
{
    internal sealed record Item(int RowId, string Url);

    internal static async Task<RelocateResult> RunAsync(IDbConnection con, PhotoStorage storage, string folder,
        IEnumerable<(int OwnerId, Item Item)> items, string updateSql)
    {
        int moved = 0, missing = 0;
        foreach (var (ownerId, item) in items)
        {
            string? newUrl;
            try { newUrl = storage.Relocate(item.Url, folder, ownerId); }
            catch (IOException) { newUrl = null; }
            if (newUrl is null)
            {
                if (storage.Resolve(item.Url) is not { } path || !File.Exists(path)) missing++;
                continue;
            }
            try
            {
                await con.ExecuteAsync(updateSql, new { id = item.RowId, newUrl, oldUrl = item.Url });
                moved++;
            }
            catch
            {
                storage.Undo(newUrl, item.Url);
                throw;
            }
        }
        return new(moved, missing);
    }
}

/// Moves Robot Attachment photos/files that are not yet in uploads/robotattachments/{robot_id}/ (e.g. still in the
/// old JIG folder after a move). Null robotIds = all Robot Attachments.
public sealed class RelocateRobotFilesHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    public async Task<RelocateResult> Handle(IReadOnlyCollection<int>? robotIds = null, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        var filter = robotIds is null ? "" : "AND robot_id IN @robotIds";
        var prefix = $"{PhotoStorage.WebPrefix}{RobotAttachments.UploadFolder}/%";
        var p = new { robotIds, prefix, uploads = PhotoStorage.WebPrefix + "%" };

        var mains = await con.QueryAsync<(int RobotId, string ImageUrl)>(
            $"SELECT robot_id, imageUrl FROM robot_masterlist WHERE imageUrl LIKE @uploads AND imageUrl NOT LIKE @prefix {filter}", p);
        var a = await UploadRelocation.RunAsync(con, storage, RobotAttachments.UploadFolder,
            mains.Select(m => (m.RobotId, new UploadRelocation.Item(m.RobotId, m.ImageUrl))),
            "UPDATE robot_masterlist SET imageUrl = @newUrl WHERE robot_id = @id AND imageUrl = @oldUrl");

        var files = await con.QueryAsync<(int FileId, int RobotId, string FileUrl)>(
            $"SELECT file_id, robot_id, file_url FROM robot_files WHERE file_url LIKE @uploads AND file_url NOT LIKE @prefix {filter}", p);
        var b = await UploadRelocation.RunAsync(con, storage, RobotAttachments.UploadFolder,
            files.Select(f => (f.RobotId, new UploadRelocation.Item(f.FileId, f.FileUrl))),
            "UPDATE robot_files SET file_url = @newUrl WHERE file_id = @id AND file_url = @oldUrl");

        return new(a.Moved + b.Moved, a.NotOnThisServer + b.NotOnThisServer);
    }
}

/// After moving Robot Attachments back to the JIG list: moves their photos/files into uploads/jigs/{jig_id}/.
public sealed class RelocateJigFilesHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    public async Task<RelocateResult> Handle(IReadOnlyCollection<int> jigIds, CancellationToken ct = default)
    {
        if (jigIds.Count == 0) return new(0, 0);
        using var con = await db.OpenAsync(ct);
        var p = new { jigIds, uploads = PhotoStorage.WebPrefix + "%" };

        var mains = (await con.QueryAsync<(int JigId, string ImageUrl)>(
            "SELECT jig_id, imageUrl FROM jig_masterlist WHERE jig_id IN @jigIds AND imageUrl LIKE @uploads", p))
            .Where(m => !InJigFolder(m.ImageUrl, m.JigId));
        var a = await UploadRelocation.RunAsync(con, storage, "jigs",
            mains.Select(m => (m.JigId, new UploadRelocation.Item(m.JigId, m.ImageUrl))),
            "UPDATE jig_masterlist SET imageUrl = @newUrl WHERE jig_id = @id AND imageUrl = @oldUrl");

        var files = (await con.QueryAsync<(int AttachmentId, int JigId, string FileUrl)>(
            "SELECT attachment_id, jig_id, file_url FROM jig_attachments WHERE jig_id IN @jigIds AND file_url LIKE @uploads", p))
            .Where(f => !InJigFolder(f.FileUrl, f.JigId));
        var b = await UploadRelocation.RunAsync(con, storage, "jigs",
            files.Select(f => (f.JigId, new UploadRelocation.Item(f.AttachmentId, f.FileUrl))),
            "UPDATE jig_attachments SET file_url = @newUrl WHERE attachment_id = @id AND file_url = @oldUrl");

        return new(a.Moved + b.Moved, a.NotOnThisServer + b.NotOnThisServer);
    }

    private static bool InJigFolder(string url, int jigId) =>
        url.StartsWith($"{PhotoStorage.WebPrefix}jigs/{jigId}/", StringComparison.OrdinalIgnoreCase);
}

/// Once at startup: moves any Robot Attachment files still outside uploads/robotattachments (items moved before
/// this existed, or files that were not on this server when they were moved). Never stops the site from starting.
/// Production only: a developer PC shares the database but not the server's files, and must not rewrite paths.
public sealed class RobotFileRelocationStartup(IServiceScopeFactory scopes, IHostEnvironment env, ILogger<RobotFileRelocationStartup> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!env.IsProduction()) return;
        try
        {
            using var scope = scopes.CreateScope();
            var r = await scope.ServiceProvider.GetRequiredService<RelocateRobotFilesHandler>().Handle(ct: stoppingToken);
            if (r.Moved > 0 || r.NotOnThisServer > 0)
                log.LogInformation("Robot Attachment files: {Moved} moved to uploads/{Folder}, {Missing} not on this server.",
                    r.Moved, RobotAttachments.UploadFolder, r.NotOnThisServer);
        }
        catch (MySqlException ex) when (RobotAttachments.IsMissingTable(ex)) { }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning(ex, "Moving Robot Attachment files to uploads/{Folder} failed.", RobotAttachments.UploadFolder);
        }
    }
}
