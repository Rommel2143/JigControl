using JIGControl.Web.Common;

namespace JIGControl.Web.Features.Robots;

public static class RobotExportEndpoints
{
    /// Robot Attachment master list to Excel with the page's filters: /robots/export?section=&search= (empty = all).
    public static void MapRobotExportEndpoints(this WebApplication app)
    {
        app.MapGet("/robots/export", async (string? section, string? search, ListRobotsHandler list) =>
        {
            var sec = Lookups.SectionOrNull(section);
            var items = await list.Handle(sec);
            if (items is null) return Results.BadRequest(RobotAttachments.NotInstalled);
            var rows = items
                .Where(r => ExcelExport.Matches(search, r.ControlNo, r.Partcode, r.Partname))
                .Select(r => new
                {
                    r.Section, r.ControlNo, r.Partcode, r.Partname, r.Status,
                    OldJigQr = r.FormerJigId is int old ? $"TRCJIG|{old}" : "",
                    MovedFromJigs = r.MovedAt,
                    Photo = string.IsNullOrEmpty(r.ImageUrl) ? "No" : "Yes", Updated = r.Updatestamp,
                });
            return ExcelExport.Sheet("Robot Attachments", rows,
                $"Robot_attachments_{ExcelExport.Part(sec)}_{DateTime.Now:yyyy-MM-dd}.xlsx");
        }).RequireAuthorization();
    }
}
