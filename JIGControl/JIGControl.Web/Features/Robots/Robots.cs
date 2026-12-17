using Dapper;
using JIGControl.Web.Common;
using JIGControl.Web.Features.Jigs;
using MySqlConnector;

namespace JIGControl.Web.Features.Robots;

/// Robot Attachments (tables robot_masterlist and robot_files, Database/004_robot_attachments.sql): items that were
/// recorded as JIGs but are robot attachments. A master list with photos and PDFs only: they are never scanned and
/// never counted in the JIG inventory, missing lists or reports.
public static class RobotAttachments
{
    public const string NotInstalled = "Robot Attachments are not set up yet: run Database/004_robot_attachments.sql.";

    /// Photos and files of Robot Attachments live in wwwroot/uploads/robotattachments/{robot_id}/
    /// (files of moved JIGs are moved there too, see RelocateRobotFilesHandler).
    public const string UploadFolder = "robotattachments";

    internal static bool IsMissingTable(MySqlException ex) => ex.ErrorCode == MySqlErrorCode.NoSuchTable;

    internal const string SelectItems = """
        SELECT robot_id, control_no, partcode, partname, section, status, updatestamp, imageUrl, former_jig_id, moved_at
        FROM robot_masterlist
        """;
}

public sealed class RobotItem
{
    public int RobotId { get; set; }
    public string ControlNo { get; set; } = "";
    public string Partcode { get; set; } = "";
    public string Partname { get; set; } = "";
    public string Section { get; set; } = "";
    public string? Status { get; set; } = Lookups.JigStatuses[0];
    public DateTime? Updatestamp { get; set; }
    public string? ImageUrl { get; set; }

    /// The jig_id it had on the JIG list (its old QR sticker is TRCJIG|FormerJigId); null when added here.
    public int? FormerJigId { get; set; }
    public DateTime? MovedAt { get; set; }

    /// Browser URL for the photo; older photos on the network share go through /robot-photos/{id}.
    public string? PhotoSrc => string.IsNullOrEmpty(ImageUrl) ? null
        : ImageUrl.StartsWith(PhotoStorage.WebPrefix, StringComparison.OrdinalIgnoreCase) ? ImageUrl
        : $"/robot-photos/{RobotId}?v={Path.GetFileNameWithoutExtension(ImageUrl)}";
}

public sealed class RobotFile
{
    public int FileId { get; set; }
    public int RobotId { get; set; }
    public string Kind { get; set; } = "";
    public string FileUrl { get; set; } = "";
    public string OriginalName { get; set; } = "";
    public int SizeBytes { get; set; }
    public string? UploadedBy { get; set; }
    public DateTime UploadedAt { get; set; }

    public bool IsImage => Kind == JigAttachments.Image;
}

public sealed class ListRobotsHandler(IDbConnectionFactory db)
{
    /// Null when migration 004 has not been run.
    public async Task<List<RobotItem>?> Handle(string? section, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        try
        {
            var rows = await con.QueryAsync<RobotItem>(
                $"{RobotAttachments.SelectItems} WHERE (@section IS NULL OR section = @section) ORDER BY section, control_no",
                new { section });
            return rows.AsList();
        }
        catch (MySqlException ex) when (RobotAttachments.IsMissingTable(ex))
        {
            return null;
        }
    }
}

public sealed class GetRobotHandler(IDbConnectionFactory db)
{
    public async Task<RobotItem?> Handle(int robotId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        return await con.QuerySingleOrDefaultAsync<RobotItem>($"{RobotAttachments.SelectItems} WHERE robot_id = @robotId", new { robotId });
    }
}

public sealed class CreateRobotHandler(IDbConnectionFactory db)
{
    public async Task<int> Handle(string controlNo, string partcode, string partname, string section, string? status, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        return await con.ExecuteScalarAsync<int>("""
            INSERT INTO robot_masterlist (control_no, partcode, partname, section, status) VALUES (@controlNo, @partcode, @partname, @section, @status);
            SELECT LAST_INSERT_ID();
            """, new { controlNo, partcode, partname, section, status = status ?? Lookups.JigStatuses[0] });
    }
}

public sealed class UpdateRobotHandler(IDbConnectionFactory db)
{
    public async Task Handle(RobotItem robot, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        await con.ExecuteAsync("""
            UPDATE robot_masterlist
            SET control_no = @ControlNo, partcode = @Partcode, partname = @Partname, status = @Status
            WHERE robot_id = @RobotId
            """, robot);
    }
}

public sealed class DeleteRobotHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    /// Deletes the Robot Attachment with its photo and files.
    public async Task Handle(int robotId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        var files = (await con.QueryAsync<string>("SELECT imageUrl FROM robot_masterlist WHERE robot_id = @robotId AND imageUrl IS NOT NULL", new { robotId })).ToList();
        files.AddRange(await con.QueryAsync<string>("SELECT file_url FROM robot_files WHERE robot_id = @robotId", new { robotId }));
        await con.ExecuteAsync("DELETE FROM robot_files WHERE robot_id = @robotId", new { robotId });
        await con.ExecuteAsync("DELETE FROM robot_masterlist WHERE robot_id = @robotId", new { robotId });
        foreach (var f in files) storage.Delete(f);
    }
}

/// One main photo per Robot Attachment; uploading again replaces the old photo and deletes its file.
public sealed class UploadRobotPhotoHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    public async Task<(string? ImageUrl, string? Error)> Handle(int robotId, Stream content, string originalName, string contentType, long size, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(originalName).ToLowerInvariant();
        if (!PhotoStorage.AllowedExtensions.Contains(ext) || !contentType.StartsWith("image/"))
            return (null, "Only JPG, PNG, WEBP or GIF images are allowed.");
        if (size > PhotoStorage.MaxBytes)
            return (null, "The photo is larger than 10 MB.");

        using var con = await db.OpenAsync(ct);
        if (await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM robot_masterlist WHERE robot_id = @robotId", new { robotId }) == 0)
            return (null, $"Robot Attachment {robotId} was not found.");

        string imageUrl;
        try
        {
            imageUrl = await storage.SaveAsync(RobotAttachments.UploadFolder, robotId, content, ext, ct);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return (null, $"Cannot save the photo ({ex.Message}).");
        }

        try
        {
            var old = await con.QuerySingleOrDefaultAsync<string?>("SELECT imageUrl FROM robot_masterlist WHERE robot_id = @robotId", new { robotId });
            await con.ExecuteAsync("UPDATE robot_masterlist SET imageUrl = @imageUrl WHERE robot_id = @robotId", new { robotId, imageUrl });
            if (old is not null) storage.Delete(old);
        }
        catch
        {
            storage.Delete(imageUrl);
            throw;
        }
        return (imageUrl, null);
    }
}

public sealed class RemoveRobotPhotoHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    public async Task Handle(int robotId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        var old = await con.QuerySingleOrDefaultAsync<string?>("SELECT imageUrl FROM robot_masterlist WHERE robot_id = @robotId", new { robotId });
        await con.ExecuteAsync("UPDATE robot_masterlist SET imageUrl = NULL WHERE robot_id = @robotId", new { robotId });
        if (old is not null) storage.Delete(old);
    }
}

public sealed class ListRobotFilesHandler(IDbConnectionFactory db)
{
    public async Task<List<RobotFile>> Handle(int robotId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        var rows = await con.QueryAsync<RobotFile>("""
            SELECT rf.file_id, rf.robot_id, rf.kind, rf.file_url, rf.original_name, rf.size_bytes, rf.uploaded_at,
                   CONCAT(ju.firstname, ' ', ju.lastname) AS uploaded_by
            FROM robot_files rf
            LEFT JOIN jig_users ju ON ju.user_id = rf.user_id
            WHERE rf.robot_id = @robotId
            ORDER BY rf.kind, rf.file_id
            """, new { robotId });
        return rows.AsList();
    }
}

/// Extra photos (up to 4) and PDFs (up to 5), same rules as JIG attachments.
public sealed class AddRobotFileHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    public async Task<(RobotFile? File, string? Error)> Handle(int robotId, Stream content, string originalName, string contentType, long size, int userId, CancellationToken ct = default)
    {
        var (kind, ext, invalid) = await JigAttachments.CheckFileAsync(content, originalName, contentType, size, ct);
        if (invalid is not null) return (null, invalid);
        var isPdf = kind == JigAttachments.Pdf;
        var limit = isPdf ? JigAttachments.MaxPdfs : JigAttachments.MaxImages;

        using var con = await db.OpenAsync(ct);
        if (await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM robot_masterlist WHERE robot_id = @robotId", new { robotId }) == 0)
            return (null, $"Robot Attachment {robotId} was not found.");
        var count = await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM robot_files WHERE robot_id = @robotId AND kind = @kind", new { robotId, kind });
        if (count >= limit)
            return (null, isPdf ? $"Up to {limit} PDF files are allowed. Remove one first." : $"Up to {limit} extra photos are allowed. Remove one first.");

        string fileUrl;
        try
        {
            fileUrl = await storage.SaveAsync(RobotAttachments.UploadFolder, robotId, content, ext, ct);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return (null, $"Cannot save the file ({ex.Message}).");
        }

        try
        {
            var name = Path.GetFileName(originalName);
            if (name.Length > 255) name = name[..255];
            var id = await con.ExecuteScalarAsync<int>("""
                INSERT INTO robot_files (robot_id, kind, file_url, original_name, size_bytes, user_id)
                VALUES (@robotId, @kind, @fileUrl, @name, @size, @userId);
                SELECT LAST_INSERT_ID();
                """, new { robotId, kind, fileUrl, name, size = (int)size, userId });
            return (new RobotFile
            {
                FileId = id, RobotId = robotId, Kind = kind, FileUrl = fileUrl, OriginalName = name,
                SizeBytes = (int)size, UploadedAt = DateTime.Now,
            }, null);
        }
        catch
        {
            storage.Delete(fileUrl);
            throw;
        }
    }
}

public sealed class RemoveRobotFileHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    public async Task Handle(int fileId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        var fileUrl = await con.QuerySingleOrDefaultAsync<string?>("SELECT file_url FROM robot_files WHERE file_id = @fileId", new { fileId });
        await con.ExecuteAsync("DELETE FROM robot_files WHERE file_id = @fileId", new { fileId });
        storage.Delete(fileUrl);
    }
}

public static class RobotPhotoEndpoints
{
    /// Older main photos still on the network share, by Robot Attachment id (signed-in users only).
    /// New photos are served by /uploads/... like JIG photos.
    public static void MapRobotPhotoEndpoints(this WebApplication app)
    {
        app.MapGet("/robot-photos/{robotId:int}", async (int robotId, IDbConnectionFactory db, PhotoStorage storage) =>
        {
            using var con = await db.OpenAsync();
            var imageUrl = await con.QuerySingleOrDefaultAsync<string?>("SELECT imageUrl FROM robot_masterlist WHERE robot_id = @robotId", new { robotId });
            return JigPhotoEndpoints.Serve(storage.Resolve(imageUrl));
        }).RequireAuthorization();
    }
}
