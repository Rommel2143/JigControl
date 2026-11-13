namespace JIGControl.Web.Common;

/// Fixed lists shared by the web app and the scanner (copy in JIGControl.Scanner/StationConfig.cs Lookups).
public static class Lookups
{
    public static readonly string[] Sections =
    [
        "ASSY-ADF", "ASSY-OTHER", "ASSY-SCANNER", "MOLDING", "MOTOR ASSY", "PAINTING",
        "QC F2", "QC F1", "RETAINER", "RUBBER", "SHAFT", "TUBEPUMP"
    ];

    /// Section dropdowns on list pages; AllSections maps to a null (no) filter.
    public const string AllSections = "All sections";
    public static readonly string[] SectionFilter = [AllSections, .. Sections];
    public static string? SectionOrNull(string? s) => Sections.Contains(s) ? s : null;

    public static readonly string[] JigStatuses = ["Available", "In-Use", "Under Repair", "For Modification", "Other"];

    public static readonly string[] Months =
        System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12).ToArray();
}
