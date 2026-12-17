using Dapper;
using JIGControl.Web.Common;

namespace JIGControl.Web.Features.Admin;

public sealed record SectionActivity(string Section, int MasterTotal, int NewThisMonth, DateTime? LastScan);
public sealed record ScannerActivity(string User, int Scans, DateTime LastScan);
public sealed record DayActivity(DateTime Day, int Scans);
public sealed record LabelCount(string Label, int Count);

/// One month of the year trend. Expected/Scanned use the shared rule (JIG existed by the 1st);
/// MasterTotal is the master list size at the end of the month; Added is how many JIGs joined it during the month.
public sealed record MonthTrend(int Month, int Expected, int Scanned, int MasterTotal, int Added)
{
    public int Missing => Math.Max(0, Expected - Scanned);
    public double Percentage => Expected == 0 ? 0 : Math.Round(Scanned * 100.0 / Expected, 1);
}

/// Plant-wide numbers for the admin dashboard that the section pages don't already provide.
/// Coverage/missing per section comes from MissingBySectionHandler so it matches the Missing page.
public sealed record AdminActivity(
    List<SectionActivity> Sections,
    List<ScannerActivity> Scanners,
    List<DayActivity> Days,
    List<LabelCount> JigStatuses,
    List<MonthTrend> Year);

public sealed class AdminDashboardHandler(IDbConnectionFactory db)
{
    public async Task<AdminActivity> Handle(int year, int month, CancellationToken ct = default)
    {
        var from = new DateTime(year, month, 1);
        var p = new { year, month, from, to = from.AddMonths(1) };
        using var con = await db.OpenAsync(ct);

        var sections = await con.QueryAsync<(string Section, long MasterTotal, long NewThisMonth, DateTime? LastScan)>("""
            SELECT jm.section,
                   COUNT(*) AS master_total,
                   SUM(CASE WHEN jm.timestamp >= @from AND jm.timestamp < @to THEN 1 ELSE 0 END) AS new_this_month,
                   MAX(ls.last_scan) AS last_scan
            FROM jig_masterlist jm
            LEFT JOIN (SELECT jig_id, MAX(timestamp) AS last_scan FROM jig_inventory
                       WHERE scan_month = @month AND scan_year = @year GROUP BY jig_id) ls ON ls.jig_id = jm.jig_id
            GROUP BY jm.section
            """, p);

        var scanners = await con.QueryAsync<(string User, long Scans, DateTime LastScan)>("""
            SELECT CONCAT(ju.firstname, ' ', ju.lastname) AS user, COUNT(*) AS scans, MAX(ji.timestamp) AS last_scan
            FROM jig_inventory ji
            JOIN jig_masterlist jm ON jm.jig_id = ji.jig_id
            JOIN jig_users ju ON ju.user_id = ji.user_id
            WHERE ji.scan_month = @month AND ji.scan_year = @year
            GROUP BY ji.user_id, ju.firstname, ju.lastname
            ORDER BY scans DESC
            """, p);

        var days = await con.QueryAsync<(DateTime Day, long Scans)>("""
            SELECT DATE(ji.timestamp) AS day, COUNT(*) AS scans
            FROM jig_inventory ji
            JOIN jig_masterlist jm ON jm.jig_id = ji.jig_id
            WHERE ji.scan_month = @month AND ji.scan_year = @year
            GROUP BY DATE(ji.timestamp)
            ORDER BY day
            """, p);

        var jigStatuses = await con.QueryAsync<(string? Label, long Count)>(
            "SELECT status AS label, COUNT(*) AS count FROM jig_masterlist GROUP BY status ORDER BY count DESC");

        // Year trend: JIGs added per day (for expected and master totals) and scans per month.
        var added = (await con.QueryAsync<(DateTime Day, long Count)>("""
            SELECT DATE(timestamp) AS day, COUNT(*) AS count FROM jig_masterlist
            WHERE timestamp IS NOT NULL GROUP BY DATE(timestamp)
            """, p)).ToList();
        var scannedByMonth = (await con.QueryAsync<(int Month, long Scanned)>("""
            SELECT ji.scan_month AS month, COUNT(DISTINCT ji.jig_id) AS scanned
            FROM jig_inventory ji
            JOIN jig_masterlist jm ON jm.jig_id = ji.jig_id
            WHERE ji.scan_year = @year
              AND DATE(jm.timestamp) <= DATE_ADD(MAKEDATE(@year, 1), INTERVAL ji.scan_month - 1 MONTH)
            GROUP BY ji.scan_month
            """, p)).ToDictionary(r => r.Month, r => (int)r.Scanned);
        var lastMonth = year < DateTime.Now.Year ? 12 : year == DateTime.Now.Year ? DateTime.Now.Month : 0;
        var trend = Enumerable.Range(1, lastMonth).Select(m =>
        {
            var first = new DateTime(year, m, 1);
            return new MonthTrend(m,
                (int)added.Where(a => a.Day <= first).Sum(a => a.Count),
                scannedByMonth.GetValueOrDefault(m),
                (int)added.Where(a => a.Day < first.AddMonths(1)).Sum(a => a.Count),
                (int)added.Where(a => a.Day >= first && a.Day < first.AddMonths(1)).Sum(a => a.Count));
        }).ToList();

        // Fold spelling variants ("INUSE", "in use") onto the standard statuses so each keeps its chart color.
        static string Canonical(string? label) =>
            string.IsNullOrWhiteSpace(label) ? "No status" : Lookups.CanonicalStatus(label) ?? "Unrecognized";
        static List<LabelCount> Labels(IEnumerable<(string? Label, long Count)> rows) =>
            rows.GroupBy(r => Canonical(r.Label))
                .Select(g => new LabelCount(g.Key, (int)g.Sum(r => r.Count)))
                .OrderByDescending(l => l.Count).ToList();

        return new AdminActivity(
            sections.Select(s => new SectionActivity(s.Section ?? "", (int)s.MasterTotal, (int)s.NewThisMonth, s.LastScan)).ToList(),
            scanners.Select(s => new ScannerActivity(s.User, (int)s.Scans, s.LastScan)).ToList(),
            days.Select(d => new DayActivity(d.Day, (int)d.Scans)).ToList(),
            Labels(jigStatuses),
            trend);
    }
}
