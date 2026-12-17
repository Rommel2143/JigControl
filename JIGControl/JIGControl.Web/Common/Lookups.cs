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

    /// The standard JIG status a typed value means, ignoring case, spaces and dashes ("INUSE", "in use" → "In-Use");
    /// null when it is none of them (e.g. a QR code scanned into the status field).
    public static string? CanonicalStatus(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var key = Letters(value);
        return JigStatuses.FirstOrDefault(s => string.Equals(Letters(s), key, StringComparison.OrdinalIgnoreCase));
    }

    private static string Letters(string s) => new(s.Where(char.IsLetter).ToArray());

    public static readonly string[] Months =
        System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12).ToArray();
}
