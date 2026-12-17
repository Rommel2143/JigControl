using ClosedXML.Excel;

namespace JIGControl.Web.Common;

/// One-sheet Excel download (table with filters, fitted columns, frozen header), as the other exports.
public static class ExcelExport
{
    public static IResult Sheet<T>(string sheetName, IEnumerable<T> rows, string fileName)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(sheetName);
        ws.Cell(1, 1).InsertTable(rows);
        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(1);
        var ms = new MemoryStream();
        wb.SaveAs(ms);
        ms.Position = 0;
        return Results.File(ms, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// Same search as the master list pages: control no, part code or part name contains the text.
    public static bool Matches(string? search, params string[] fields) =>
        string.IsNullOrWhiteSpace(search) || fields.Any(f => f.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase));

    /// File-name part for a filter value ("all" when empty).
    public static string Part(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "all" : string.Concat(value.Trim().Split(Path.GetInvalidFileNameChars())).Replace(' ', '-');
}
