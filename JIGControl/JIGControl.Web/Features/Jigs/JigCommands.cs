using Dapper;
using JIGControl.Web.Common;
using JIGControl.Web.Features.Stickers;
using MySqlConnector;

namespace JIGControl.Web.Features.Jigs;

public sealed class GetJigHandler(IDbConnectionFactory db)
{
    public async Task<JigItem?> Handle(int jigId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        return await con.QuerySingleOrDefaultAsync<JigItem>(
            "SELECT jig_id, control_no, partcode, partname, section, status, updatestamp, imageUrl FROM jig_masterlist WHERE jig_id = @jigId",
            new { jigId });
    }
}

public sealed class CreateJigHandler(IDbConnectionFactory db)
{
    /// Every new JIG also gets a "New JIG" sticker request, so admins print its QR label.
    public async Task<int> Handle(string controlNo, string partcode, string partname, string section, int? userId = null, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        var id = await con.ExecuteScalarAsync<int>("""
            INSERT INTO jig_masterlist (control_no, partcode, partname, section) VALUES (@controlNo, @partcode, @partname, @section);
            SELECT LAST_INSERT_ID();
            """, new { controlNo, partcode, partname, section });
        await StickerRequests.AddForNewJigAsync(con, id, userId);
        return id;
    }
}

public sealed class UpdateJigHandler(IDbConnectionFactory db)
{
    public async Task Handle(JigItem jig, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        await con.ExecuteAsync("""
            UPDATE jig_masterlist
            SET control_no = @ControlNo, partcode = @Partcode, partname = @Partname, status = @Status
            WHERE jig_id = @JigId
            """, jig);
    }
}

public sealed class DeleteJigHandler(IDbConnectionFactory db, PhotoStorage storage)
{
    public async Task Handle(int jigId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        var files = (await con.QueryAsync<string>("SELECT imageUrl FROM jig_masterlist WHERE jig_id = @jigId AND imageUrl IS NOT NULL", new { jigId })).ToList();
        try
        {
            // Extra photos and PDFs (jig_attachments may not exist yet if migration 002 was not run).
            files.AddRange(await con.QueryAsync<string>("SELECT file_url FROM jig_attachments WHERE jig_id = @jigId", new { jigId }));
            await con.ExecuteAsync("DELETE FROM jig_attachments WHERE jig_id = @jigId", new { jigId });
        }
        catch (MySqlException ex) when (JigAttachments.IsMissingTable(ex)) { }
        try
        {
            await con.ExecuteAsync("DELETE FROM jig_sticker_requests WHERE jig_id = @jigId", new { jigId });
        }
        catch (MySqlException ex) when (JigAttachments.IsMissingTable(ex)) { }
        await con.ExecuteAsync("DELETE FROM jig_masterlist WHERE jig_id = @jigId", new { jigId });
        foreach (var f in files) storage.Delete(f);
    }
}
