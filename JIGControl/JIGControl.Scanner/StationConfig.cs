using System.Text.Json;

namespace JIGControl.Scanner;

/// Per-PC settings, set after installation from the Settings button (no sign-in needed).
/// Saved in %ProgramData%\JIGControl\Scanner\station.json so it is writable when the app is installed
/// under Program Files; a station.json next to the exe is still read (development, older installs).
/// Scans are locked to the section saved here: JIGs of other sections are rejected.
/// Out of the box the station points at the production server (DefaultApiUrl) and trusts its self-signed
/// certificate (DefaultCertificateThumbprint, from \\ptif1-ds\SystemServer\SystemAccess\Profiles\JigMonitoring.json),
/// so a fresh install only asks for the section.
public sealed class StationConfig
{
    public const string DefaultApiUrl = "https://jigmonitoring.ptrci.local";
    public const string DefaultCertificateThumbprint = "50782DBFC7B82F952877619D7617D5EDE70A076F";

    /// Base URL of JIGControl.Web.
    public string ApiUrl { get; set; } = DefaultApiUrl;
    public string Section { get; set; } = "";

    /// Server certificate to trust even when Windows doesn't (self-signed). Set it in station.json when the
    /// server's certificate is renewed; empty means the default above.
    public string? CertificateThumbprint { get; set; }

    public string PinnedThumbprint => string.IsNullOrWhiteSpace(CertificateThumbprint) ? DefaultCertificateThumbprint : CertificateThumbprint.Replace(" ", "");

    public const string FileName = "station.json";

    public static string SavePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "JIGControl", "Scanner", FileName);

    private static string LocalPath => Path.Combine(AppContext.BaseDirectory, FileName);

    private static readonly JsonSerializerOptions Json = new() { ReadCommentHandling = JsonCommentHandling.Skip, WriteIndented = true };

    /// Returns the saved settings (possibly empty or invalid) and what is wrong with them, if anything.
    public static (StationConfig Config, string? Error) Load()
    {
        var path = File.Exists(SavePath) ? SavePath : File.Exists(LocalPath) ? LocalPath : null;
        if (path is null)
            return (new StationConfig(), "New install: choose this station's section. The server address is already set.");

        StationConfig? cfg;
        try
        {
            cfg = JsonSerializer.Deserialize<StationConfig>(File.ReadAllText(path), Json);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return (new StationConfig(), $"{path} could not be read: {ex.Message}");
        }
        cfg ??= new StationConfig();
        if (string.IsNullOrWhiteSpace(cfg.ApiUrl)) cfg.ApiUrl = DefaultApiUrl;
        return (cfg, cfg.Validate());
    }

    /// Null when the settings are usable, otherwise a message for the settings screen.
    public string? Validate()
    {
        if (!Uri.TryCreate(ApiUrl, UriKind.Absolute, out var url) || url.Scheme is not ("http" or "https"))
            return $"Enter the web app address, e.g. {DefaultApiUrl}";
        if (!Lookups.Sections.Contains(Section))
            return "Choose this station's section.";
        return null;
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
        File.WriteAllText(SavePath, JsonSerializer.Serialize(this, Json));
    }
}

/// Same lists as JIGControl.Web Common/Lookups.cs; keep them in sync.
public static class Lookups
{
    public static readonly string[] Sections =
    [
        "ASSY-ADF", "ASSY-OTHER", "ASSY-SCANNER", "MOLDING", "MOTOR ASSY", "PAINTING",
        "QC F2", "QC F1", "RETAINER", "RUBBER", "SHAFT", "TUBEPUMP"
    ];

    public static readonly string[] JigStatuses = ["Available", "In-Use", "Under Repair", "For Modification", "Other"];

    /// Same as JIGControl.Web StickerRequests.Reasons ("New JIG" is only set automatically by the server).
    public static readonly string[] StickerReasons = ["Damaged", "Missing", "Faded", "Wrong info", "Other"];

    /// Shown with every sticker request so IT knows to print it (same text as JIGControl.Web StickerRequests.CallIt).
    public const string StickerCallIt = "Please call IT at Local 702 to notify them of your sticker request.";
}
