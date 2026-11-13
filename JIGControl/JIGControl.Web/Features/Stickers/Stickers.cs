using System.Data;
using Dapper;
using JIGControl.Web.Common;
using MySqlConnector;

namespace JIGControl.Web.Features.Stickers;

/// QR sticker requests (table jig_sticker_requests, Database/003_jig_sticker_requests.sql).
/// Operators request from the scanner app or the web JIG page; every new JIG gets a "New JIG" request
/// automatically; admins print them and mark them Printed (or Cancelled) on the Sticker Requests page.
/// At most one Pending request per JIG: asking again returns the open one.
public static class StickerRequests
{
    public const string Pending = "Pending", Printed = "Printed", Cancelled = "Cancelled";
    public const string NewJig = "New JIG";

    /// Reasons a person can pick; "New JIG" is only set automatically.
    public static readonly string[] Reasons = ["Damaged", "Missing", "Faded", "Wrong info", "Other"];
    public static readonly string[] Statuses = [Pending, Printed, Cancelled];

    public const string NotInstalled = "Sticker requests are not set up yet: run Database/003_jig_sticker_requests.sql.";

    /// Shown with every sticker request so IT knows to print it (same text in the scanner's Lookups.StickerCallIt).
    public const string CallIt = "Please call IT at Local 702 to notify them of your sticker request.";

    internal static bool IsMissingTable(MySqlException ex) => ex.ErrorCode == MySqlErrorCode.NoSuchTable;

    internal const string SelectRows = """
        SELECT sr.request_id, sr.jig_id, jm.control_no, jm.partcode, jm.partname, jm.section,
               sr.reason, sr.remarks, sr.status, sr.requested_at, sr.handled_at,
               CONCAT(ru.firstname, ' ', ru.lastname) AS requested_by,
               CONCAT(hu.firstname, ' ', hu.lastname) AS handled_by
        FROM jig_sticker_requests sr
        JOIN jig_masterlist jm ON jm.jig_id = sr.jig_id
        LEFT JOIN jig_users ru ON ru.user_id = sr.requested_by
        LEFT JOIN jig_users hu ON hu.user_id = sr.handled_by
        """;

    /// Adds the automatic "New JIG" request on the connection that just created the JIG.
    /// Skipped quietly when migration 003 hasn't been run, so creating JIGs never fails because of it.
    internal static async Task AddForNewJigAsync(IDbConnection con, int jigId, int? userId)
    {
        try
        {
            await con.ExecuteAsync(
                "INSERT INTO jig_sticker_requests (jig_id, reason, requested_by) VALUES (@jigId, @reason, @userId)",
                new { jigId, reason = NewJig, userId });
        }
        catch (MySqlException ex) when (IsMissingTable(ex)) { }
    }
}

public sealed class StickerRequestRow
{
    public int RequestId { get; set; }
    public int JigId { get; set; }
    public string ControlNo { get; set; } = "";
    public string Partcode { get; set; } = "";
    public string Partname { get; set; } = "";
    public string Section { get; set; } = "";
    public string Reason { get; set; } = "";
    public string? Remarks { get; set; }
    public string Status { get; set; } = "";
    public string? RequestedBy { get; set; }
    public DateTime RequestedAt { get; set; }
    public string? HandledBy { get; set; }
    public DateTime? HandledAt { get; set; }

    public string QrCode => $"TRCJIG|{JigId}";
}

public sealed record StickerRequestResult(StickerRequestRow? Request, bool AlreadyPending, string? Error);

public sealed class RequestStickerHandler(IDbConnectionFactory db)
{
    public async Task<StickerRequestResult> Handle(int jigId, string reason, string? remarks, int? userId, CancellationToken ct = default)
    {
        if (!StickerRequests.Reasons.Contains(reason))
            return new(null, false, $"Choose a reason: {string.Join(", ", StickerRequests.Reasons)}.");
        remarks = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim();
        if (remarks is { Length: > 255 }) remarks = remarks[..255];

        using var con = await db.OpenAsync(ct);
        try
        {
            if (await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM jig_masterlist WHERE jig_id = @jigId", new { jigId }) == 0)
                return new(null, false, $"JIG {jigId} was not found.");

            var open = await con.QueryFirstOrDefaultAsync<StickerRequestRow>(
                $"{StickerRequests.SelectRows} WHERE sr.jig_id = @jigId AND sr.status = @status ORDER BY sr.request_id LIMIT 1",
                new { jigId, status = StickerRequests.Pending });
            if (open is not null) return new(open, true, null);

            var id = await con.ExecuteScalarAsync<int>("""
                INSERT INTO jig_sticker_requests (jig_id, reason, remarks, requested_by) VALUES (@jigId, @reason, @remarks, @userId);
                SELECT LAST_INSERT_ID();
                """, new { jigId, reason, remarks, userId });
            var row = await con.QuerySingleAsync<StickerRequestRow>($"{StickerRequests.SelectRows} WHERE sr.request_id = @id", new { id });
            return new(row, false, null);
        }
        catch (MySqlException ex) when (StickerRequests.IsMissingTable(ex))
        {
            return new(null, false, StickerRequests.NotInstalled);
        }
    }
}

public sealed class ListStickerRequestsHandler(IDbConnectionFactory db)
{
    /// Newest first. Null status/section/jigId = no filter. Returns null when migration 003 hasn't been run.
    public async Task<List<StickerRequestRow>?> Handle(string? status, string? section, int? jigId = null, int limit = 2000, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        try
        {
            var rows = await con.QueryAsync<StickerRequestRow>($"""
                {StickerRequests.SelectRows}
                WHERE (@status IS NULL OR sr.status = @status)
                  AND (@section IS NULL OR jm.section = @section)
                  AND (@jigId IS NULL OR sr.jig_id = @jigId)
                ORDER BY sr.requested_at DESC, sr.request_id DESC
                LIMIT @limit
                """, new { status, section, jigId, limit });
            return rows.AsList();
        }
        catch (MySqlException ex) when (StickerRequests.IsMissingTable(ex))
        {
            return null;
        }
    }
}

public sealed class StickerRequestCountsHandler(IDbConnectionFactory db)
{
    /// Request count per status (optionally for one section); empty when migration 003 hasn't been run.
    public async Task<Dictionary<string, int>> Handle(string? section, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        try
        {
            var rows = await con.QueryAsync<(string Status, long Count)>("""
                SELECT sr.status, COUNT(*) FROM jig_sticker_requests sr
                JOIN jig_masterlist jm ON jm.jig_id = sr.jig_id
                WHERE (@section IS NULL OR jm.section = @section)
                GROUP BY sr.status
                """, new { section });
            return rows.ToDictionary(r => r.Status, r => (int)r.Count);
        }
        catch (MySqlException ex) when (StickerRequests.IsMissingTable(ex))
        {
            return [];
        }
    }
}

public sealed class SetStickerStatusHandler(IDbConnectionFactory db)
{
    /// Marks requests Printed or Cancelled (records who and when), or reopens them as Pending.
    /// Returns how many rows changed.
    public async Task<int> Handle(IReadOnlyCollection<int> requestIds, string status, int userId, CancellationToken ct = default)
    {
        if (requestIds.Count == 0 || !StickerRequests.Statuses.Contains(status)) return 0;
        var reopen = status == StickerRequests.Pending;
        using var con = await db.OpenAsync(ct);
        return await con.ExecuteAsync("""
            UPDATE jig_sticker_requests
            SET status = @status,
                handled_by = CASE WHEN @reopen THEN NULL ELSE @userId END,
                handled_at = CASE WHEN @reopen THEN NULL ELSE NOW() END
            WHERE request_id IN @requestIds AND status <> @status
            """, new { status, reopen, userId, requestIds });
    }
}
