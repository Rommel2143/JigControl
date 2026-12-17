using System.Data;
using Dapper;
using JIGControl.Web.Common;
using JIGControl.Web.Features.Stickers;
using MySqlConnector;

namespace JIGControl.Web.Features.Robots;

public sealed record MoveResult(int Moved, string? Error);

/// Moves JIGs that are really robot attachments to the Robot Attachment master list (admin only, checked by the pages).
/// In one transaction: copies the rows (date added, status and photo kept; old jig_id in former_jig_id), carries the
/// extra photos/PDFs over to robot_files, cancels open sticker requests and
/// removes the JIGs from jig_masterlist. Their old scan rows stay in jig_inventory but are no longer counted
/// (every count joins jig_masterlist), and come back if the item is moved back. After the commit the files are moved
/// to uploads/robotattachments/{robot_id}/ (RelocateRobotFilesHandler).
public sealed class MoveJigsToRobotsHandler(IDbConnectionFactory db, RelocateRobotFilesHandler relocate, ILogger<MoveJigsToRobotsHandler> log)
{
    public async Task<MoveResult> Handle(IReadOnlyCollection<int> jigIds, int userId, CancellationToken ct = default)
    {
        if (jigIds.Count == 0) return new(0, null);
        using var con = await db.OpenAsync(ct);
        try
        {
            var clash = (await con.QueryAsync<string>("""
                SELECT CONCAT(jm.control_no, ' (', jm.section, ')')
                FROM jig_masterlist jm
                JOIN robot_masterlist rm ON rm.section = jm.section AND rm.control_no = jm.control_no
                WHERE jm.jig_id IN @jigIds
                """, new { jigIds })).ToList();
            if (clash.Count > 0)
                return new(0, $"Already in Robot Attachments with the same Control No: {Names(clash)}. Rename or delete one first.");

            using var tx = con.BeginTransaction();
            var p = new { jigIds, userId, cancelled = StickerRequests.Cancelled, pending = StickerRequests.Pending };
            var moved = await con.ExecuteAsync("""
                INSERT INTO robot_masterlist (control_no, partname, partcode, section, status, imageUrl, former_jig_id, moved_by, moved_at, `timestamp`)
                SELECT control_no, partname, partcode, section, status, imageUrl, jig_id, @userId, NOW(), `timestamp`
                FROM jig_masterlist WHERE jig_id IN @jigIds
                """, p, tx);
            await con.ExecuteAsync("""
                INSERT INTO robot_files (robot_id, kind, file_url, original_name, size_bytes, user_id, uploaded_at)
                SELECT rm.robot_id, ja.kind, ja.file_url, ja.original_name, ja.size_bytes, ja.user_id, ja.uploaded_at
                FROM jig_attachments ja
                JOIN robot_masterlist rm ON rm.former_jig_id = ja.jig_id
                WHERE ja.jig_id IN @jigIds
                ORDER BY ja.attachment_id
                """, p, tx);
            await con.ExecuteAsync("DELETE FROM jig_attachments WHERE jig_id IN @jigIds", p, tx);
            await con.ExecuteAsync("""
                UPDATE jig_sticker_requests SET status = @cancelled, handled_by = @userId, handled_at = NOW()
                WHERE jig_id IN @jigIds AND status = @pending
                """, p, tx);
            await con.ExecuteAsync("DELETE FROM jig_masterlist WHERE jig_id IN @jigIds", p, tx);
            tx.Commit();

            // Then move their photos/files from uploads/jigs/{jig_id} to uploads/robotattachments/{robot_id}.
            // The move itself is done; a file that can't be moved keeps its old (still working) path.
            try
            {
                var robotIds = (await con.QueryAsync<int>("SELECT robot_id FROM robot_masterlist WHERE former_jig_id IN @jigIds", p)).ToList();
                await relocate.Handle(robotIds, ct);
            }
            catch (Exception ex) { log.LogWarning(ex, "Moving files of Robot Attachments {JigIds} failed.", jigIds); }
            return new(moved, null);
        }
        catch (MySqlException ex) when (RobotAttachments.IsMissingTable(ex))
        {
            return new(0, RobotAttachments.NotInstalled);
        }
    }

    internal static string Names(List<string> names) =>
        string.Join(", ", names.Take(10)) + (names.Count > 10 ? $" and {names.Count - 10} more" : "");
}

/// Undo for a wrong move (admin only, checked by the pages): puts Robot Attachments back on the JIG list.
/// An item that came from the JIG list gets its old jig_id back, so its old QR sticker and scan history work again;
/// one added as a Robot Attachment gets a new jig_id and a "New JIG" sticker request.
public sealed class MoveRobotsToJigsHandler(IDbConnectionFactory db, RelocateJigFilesHandler relocate, ILogger<MoveRobotsToJigsHandler> log)
{
    private sealed class Row
    {
        public int RobotId { get; set; }
        public string ControlNo { get; set; } = "";
        public string Partname { get; set; } = "";
        public string Partcode { get; set; } = "";
        public string Section { get; set; } = "";
        public string Status { get; set; } = "";
        public string? ImageUrl { get; set; }
        public int? FormerJigId { get; set; }
        public DateTime Timestamp { get; set; }
    }

    /// Returns how many moved and the new/restored jig_id of the first one.
    public async Task<(MoveResult Result, int? FirstJigId)> Handle(IReadOnlyCollection<int> robotIds, int userId, CancellationToken ct = default)
    {
        if (robotIds.Count == 0) return (new(0, null), null);
        using var con = await db.OpenAsync(ct);
        var clash = (await con.QueryAsync<string>("""
            SELECT CONCAT(rm.control_no, ' (', rm.section, ')')
            FROM robot_masterlist rm
            JOIN jig_masterlist jm ON jm.section = rm.section AND jm.control_no = rm.control_no
            WHERE rm.robot_id IN @robotIds
            """, new { robotIds })).ToList();
        if (clash.Count > 0)
            return (new(0, $"A JIG with the same Control No already exists: {MoveJigsToRobotsHandler.Names(clash)}."), null);

        var rows = (await con.QueryAsync<Row>("""
            SELECT robot_id, control_no, partname, partcode, section, status, imageUrl, former_jig_id, `timestamp`
            FROM robot_masterlist WHERE robot_id IN @robotIds ORDER BY robot_id
            """, new { robotIds })).ToList();

        using var tx = con.BeginTransaction();
        int? first = null;
        var jigIds = new List<int>();
        foreach (var r in rows)
        {
            var restore = r.FormerJigId is int old
                && await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM jig_masterlist WHERE jig_id = @old", new { old }, tx) == 0;
            var jigId = await con.ExecuteScalarAsync<int>($"""
                INSERT INTO jig_masterlist ({(restore ? "jig_id, " : "")}control_no, partname, partcode, section, status, imageUrl, `timestamp`)
                VALUES ({(restore ? "@FormerJigId, " : "")}@ControlNo, @Partname, @Partcode, @Section, @Status, @ImageUrl, @Timestamp);
                SELECT {(restore ? "@FormerJigId" : "LAST_INSERT_ID()")};
                """, r, tx);
            await con.ExecuteAsync("""
                INSERT INTO jig_attachments (jig_id, kind, file_url, original_name, size_bytes, user_id, uploaded_at)
                SELECT @jigId, kind, file_url, original_name, size_bytes, user_id, uploaded_at
                FROM robot_files WHERE robot_id = @RobotId ORDER BY file_id
                """, new { jigId, r.RobotId }, tx);
            if (!restore)
                await con.ExecuteAsync(
                    "INSERT INTO jig_sticker_requests (jig_id, reason, requested_by) VALUES (@jigId, @reason, @userId)",
                    new { jigId, reason = StickerRequests.NewJig, userId }, tx);
            first ??= jigId;
            jigIds.Add(jigId);
        }
        await con.ExecuteAsync("DELETE FROM robot_files WHERE robot_id IN @robotIds", new { robotIds }, tx);
        await con.ExecuteAsync("DELETE FROM robot_masterlist WHERE robot_id IN @robotIds", new { robotIds }, tx);
        tx.Commit();

        // Then move their photos/files back to uploads/jigs/{jig_id}.
        try { await relocate.Handle(jigIds, ct); }
        catch (Exception ex) { log.LogWarning(ex, "Moving files of JIGs {JigIds} failed.", jigIds); }
        return (new(rows.Count, null), first);
    }
}
