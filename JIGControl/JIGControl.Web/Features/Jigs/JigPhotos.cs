using Dapper;
using JIGControl.Web.Common;
using Microsoft.AspNetCore.StaticFiles;

namespace JIGControl.Web.Features.Jigs;

/// One photo per JIG, saved under wwwroot/uploads (see PhotoStorage); its web path goes in jig_masterlist.imageUrl.
/// Uploading again replaces the old photo and deletes the old file.
public sealed class UploadJigPhotoHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    /// Returns the new imageUrl, or an error message.
    public async Task<(string? ImageUrl, string? Error)> Handle(int jigId, Stream content, string originalName, string contentType, long size, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(originalName).ToLowerInvariant();
        if (!PhotoStorage.AllowedExtensions.Contains(ext) || !contentType.StartsWith("image/"))
            return (null, "Only JPG, PNG, WEBP or GIF images are allowed.");
        if (size > PhotoStorage.MaxBytes)
            return (null, "The photo is larger than 10 MB.");

        using var con = await db.OpenAsync(ct);
        var exists = await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM jig_masterlist WHERE jig_id = @jigId", new { jigId });
        if (exists == 0) return (null, $"JIG {jigId} was not found.");

        string imageUrl;
        try
        {
            imageUrl = await storage.SaveAsync(jigId, content, ext, ct);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return (null, $"Cannot save the photo ({ex.Message}).");
        }

        try
        {
            var old = await con.QuerySingleOrDefaultAsync<string?>("SELECT imageUrl FROM jig_masterlist WHERE jig_id = @jigId", new { jigId });
            await con.ExecuteAsync("UPDATE jig_masterlist SET imageUrl = @imageUrl WHERE jig_id = @jigId", new { jigId, imageUrl });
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

public sealed class RemoveJigPhotoHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    public async Task Handle(int jigId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        var old = await con.QuerySingleOrDefaultAsync<string?>("SELECT imageUrl FROM jig_masterlist WHERE jig_id = @jigId", new { jigId });
        await con.ExecuteAsync("UPDATE jig_masterlist SET imageUrl = NULL WHERE jig_id = @jigId", new { jigId });
        if (old is not null) storage.Delete(old);
    }
}

public static class JigPhotoEndpoints
{
    private static readonly FileExtensionContentTypeProvider Types = new();

    /// Photos are served here (signed-in users only) instead of as public static files.
    public static void MapJigPhotoEndpoints(this WebApplication app)
    {
        // New photos: /uploads/jigs/{jigId}/{file}
        app.MapGet("/uploads/{**path}", (string path, PhotoStorage storage) =>
            Serve(storage.Resolve(PhotoStorage.WebPrefix + path))).RequireAuthorization();

        // Any photo by JIG id, including old ones still on the network share.
        app.MapGet("/jig-photos/{jigId:int}", async (int jigId, IDbConnectionFactory db, PhotoStorage storage) =>
        {
            using var con = await db.OpenAsync();
            var imageUrl = await con.QuerySingleOrDefaultAsync<string?>("SELECT imageUrl FROM jig_masterlist WHERE jig_id = @jigId", new { jigId });
            return Serve(storage.Resolve(imageUrl));
        }).RequireAuthorization();
    }

    internal static IResult Serve(string? file)
    {
        if (file is null || !File.Exists(file)) return Results.NotFound();
        var type = Types.TryGetContentType(file, out var t) ? t : "application/octet-stream";
        return Results.File(file, type, enableRangeProcessing: true);
    }
}
