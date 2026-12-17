using JIGControl.Web.Common;

namespace JIGControl.Web.Features.Jigs;

public static class JigExportEndpoints
{
    /// JIG Master List to Excel with the page's filters: /jigs/export?section=&status=&search= (empty = all).
    public static void MapJigExportEndpoints(this WebApplication app)
    {
        app.MapGet("/jigs/export", async (string? section, string? status, string? search, ListJigsHandler list) =>
        {
            var sec = Lookups.SectionOrNull(section);
            var st = Lookups.JigStatuses.Contains(status) ? status : null;
            var rows = (await list.Handle(sec))
                .Where(j => st is null || j.Status == st)
                .Where(j => ExcelExport.Matches(search, j.ControlNo, j.Partcode, j.Partname))
                .Select(j => new
                {
                    j.Section, j.ControlNo, QrCode = $"TRCJIG|{j.JigId}", j.Partcode, j.Partname, j.Status,
                    Photo = string.IsNullOrEmpty(j.ImageUrl) ? "No" : "Yes", Updated = j.Updatestamp,
                });
            return ExcelExport.Sheet("JIG Master List", rows,
                $"JIG_masterlist_{ExcelExport.Part(sec)}_{ExcelExport.Part(st)}_{DateTime.Now:yyyy-MM-dd}.xlsx");
        }).RequireAuthorization();
    }
}
