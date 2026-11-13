using ClosedXML.Excel;
using JIGControl.Web.Common;

namespace JIGControl.Web.Features.Stickers;

public static class StickerEndpoints
{
    /// Excel list for printing labels: /stickers/export?status=&section= (empty = all). Admin only.
    public static void MapStickerEndpoints(this WebApplication app)
    {
        app.MapGet("/stickers/export", async (string? status, string? section, ListStickerRequestsHandler list) =>
        {
            var st = StickerRequests.Statuses.Contains(status) ? status : null;
            var sec = Lookups.SectionOrNull(section);
            var rows = await list.Handle(st, sec, limit: 100_000);
            if (rows is null) return Results.BadRequest(StickerRequests.NotInstalled);

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Sticker requests");
            ws.Cell(1, 1).InsertTable(rows.Select(r => new
            {
                r.ControlNo, QrCode = r.QrCode, r.Partcode, r.Partname, r.Section, r.Reason, r.Remarks,
                RequestedBy = r.RequestedBy ?? "Automatic", r.RequestedAt, r.Status, r.HandledBy, r.HandledAt,
            }));
            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(1);

            var ms = new MemoryStream();
            wb.SaveAs(ms);
            ms.Position = 0;
            return Results.File(ms, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"JIG_stickers_{st ?? "all"}_{sec ?? "all"}_{DateTime.Now:yyyy-MM-dd}.xlsx");
        }).RequireAuthorization(p => p.RequireRole(AppClaims.AdminRole));
    }
}
