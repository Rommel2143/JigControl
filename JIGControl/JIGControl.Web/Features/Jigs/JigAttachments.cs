using Dapper;
using JIGControl.Web.Common;
using MySqlConnector;

namespace JIGControl.Web.Features.Jigs;

/// Extra photos and PDF documents of a JIG (table jig_attachments, Database/002_jig_attachments.sql).
/// The main photo stays in jig_masterlist.imageUrl. Files are saved under wwwroot/uploads like the main photo.
public sealed class JigAttachment
{
    public int AttachmentId { get; set; }
    public int JigId { get; set; }
    public string Kind { get; set; } = "";
    public string FileUrl { get; set; } = "";
    public string OriginalName { get; set; } = "";
    public int SizeBytes { get; set; }
    public string? UploadedBy { get; set; }
    public DateTime UploadedAt { get; set; }

    public bool IsImage => Kind == JigAttachments.Image;
}

public static class JigAttachments
{
    public const string Image = "image", Pdf = "pdf";
    public const int MaxImages = 4, MaxPdfs = 5;
    public const long MaxPdfBytes = 20 * 1024 * 1024;

    /// MySQL "table doesn't exist": the 002 migration has not been run yet.
    internal static bool IsMissingTable(MySqlException ex) => ex.ErrorCode == MySqlErrorCode.NoSuchTable;

    /// Checks an extra photo / PDF upload. Kind comes from the file type: images become extra photos, PDFs documents.
    /// Shared with Robot Attachment files.
    public static async Task<(string Kind, string Ext, string? Error)> CheckFileAsync(Stream content, string originalName, string contentType, long size, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(originalName).ToLowerInvariant();
        var isPdf = ext == ".pdf" && contentType is "" or "application/pdf" or "application/x-pdf" or "application/octet-stream";
        var isImage = PhotoStorage.AllowedExtensions.Contains(ext) && contentType.StartsWith("image/");
        if (!isPdf && !isImage) return ("", ext, "Only images (JPG, PNG, WEBP, GIF) and PDF files are allowed.");
        if (isPdf && !await LooksLikePdfAsync(content, ct)) return ("", ext, $"{Path.GetFileName(originalName)} is not a valid PDF file.");
        if (isImage && size > PhotoStorage.MaxBytes) return ("", ext, "The photo is larger than 10 MB.");
        if (isPdf && size > MaxPdfBytes) return ("", ext, "The PDF is larger than 20 MB.");
        return (isPdf ? Pdf : Image, ext, null);
    }

    /// PDF files start with "%PDF"; rewinds the stream after peeking (uploads arrive as seekable streams).
    private static async Task<bool> LooksLikePdfAsync(Stream content, CancellationToken ct)
    {
        if (!content.CanSeek) return true;
        var head = new byte[4];
        var read = await content.ReadAsync(head, ct);
        content.Position = 0;
        return read == 4 && head is [(byte)'%', (byte)'P', (byte)'D', (byte)'F'];
    }
}

public sealed class ListJigAttachmentsHandler(IDbConnectionFactory db)
{
    /// Null when the jig_attachments table does not exist yet (migration not run).
    public async Task<List<JigAttachment>?> Handle(int jigId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        try
        {
            var rows = await con.QueryAsync<JigAttachment>("""
                SELECT ja.attachment_id, ja.jig_id, ja.kind, ja.file_url, ja.original_name, ja.size_bytes, ja.uploaded_at,
                       CONCAT(ju.firstname, ' ', ju.lastname) AS uploaded_by
                FROM jig_attachments ja
                LEFT JOIN jig_users ju ON ju.user_id = ja.user_id
                WHERE ja.jig_id = @jigId
                ORDER BY ja.kind, ja.attachment_id
                """, new { jigId });
            return rows.AsList();
        }
        catch (MySqlException ex) when (JigAttachments.IsMissingTable(ex))
        {
            return null;
        }
    }
}

public sealed class AddJigAttachmentHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    /// Kind comes from the file type: images become extra photos, PDFs become documents.
    /// Returns the new attachment, or an error message.
    public async Task<(JigAttachment? Attachment, string? Error)> Handle(int jigId, Stream content, string originalName, string contentType, long size, int userId, CancellationToken ct = default)
    {
        var (kind, ext, invalid) = await JigAttachments.CheckFileAsync(content, originalName, contentType, size, ct);
        if (invalid is not null) return (null, invalid);
        var isPdf = kind == JigAttachments.Pdf;
        var limit = isPdf ? JigAttachments.MaxPdfs : JigAttachments.MaxImages;

        using var con = await db.OpenAsync(ct);
        int count;
        try
        {
            if (await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM jig_masterlist WHERE jig_id = @jigId", new { jigId }) == 0)
                return (null, $"JIG {jigId} was not found.");
            count = await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM jig_attachments WHERE jig_id = @jigId AND kind = @kind", new { jigId, kind });
        }
        catch (MySqlException ex) when (JigAttachments.IsMissingTable(ex))
        {
            return (null, "Attachments are not set up yet: run Database/002_jig_attachments.sql.");
        }
        if (count >= limit)
            return (null, isPdf ? $"A JIG can have up to {limit} PDF files. Remove one first." : $"A JIG can have up to {limit} extra photos. Remove one first.");

        string fileUrl;
        try
        {
            fileUrl = await storage.SaveAsync(jigId, content, ext, ct);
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
                INSERT INTO jig_attachments (jig_id, kind, file_url, original_name, size_bytes, user_id)
                VALUES (@jigId, @kind, @fileUrl, @name, @size, @userId);
                SELECT LAST_INSERT_ID();
                """, new { jigId, kind, fileUrl, name, size = (int)size, userId });
            return (new JigAttachment
            {
                AttachmentId = id, JigId = jigId, Kind = kind, FileUrl = fileUrl, OriginalName = name,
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

public sealed class RemoveJigAttachmentHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    public async Task Handle(int attachmentId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        var fileUrl = await con.QuerySingleOrDefaultAsync<string?>("SELECT file_url FROM jig_attachments WHERE attachment_id = @attachmentId", new { attachmentId });
        await con.ExecuteAsync("DELETE FROM jig_attachments WHERE attachment_id = @attachmentId", new { attachmentId });
        storage.Delete(fileUrl);
    }
}
