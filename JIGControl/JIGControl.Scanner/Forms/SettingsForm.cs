namespace JIGControl.Scanner.Forms;

/// Station setup: web app address and the section this station scans. No sign-in is needed, so anyone at the
/// station can change it. Saving checks that the address answers; if the server can't be reached the settings
/// can still be saved (e.g. setting up a station while the server is down).
public sealed class SettingsForm : Form
{
    private readonly InputBox _apiUrlBox = new();
    private TextBox _apiUrl => _apiUrlBox.Box;
    private readonly ComboBox _section = new() { Dock = DockStyle.Top, Font = Theme.Input, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label _error = new() { Dock = DockStyle.Top, ForeColor = Theme.ErrorText, AutoSize = false, Height = 44 };
    private readonly Button _save = Theme.PrimaryButton("Save settings");

    public StationConfig? Config { get; private set; }

    // Not shown on the form; kept as-is when saving (set by hand in station.json after a certificate renewal).
    private readonly string? _certificateThumbprint;

    public SettingsForm(StationConfig current, string? message = null)
    {
        Text = "JIG Scanner settings";
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(480, 400);
        BackColor = Theme.Surface;

        var header = Theme.DialogHeader("Station settings", "Which server and section this PC uses");

        _certificateThumbprint = current.CertificateThumbprint;
        _apiUrl.Text = current.ApiUrl;
        _section.Items.AddRange(Lookups.Sections);
        _section.SelectedItem = Lookups.Sections.Contains(current.Section) ? current.Section : null;
        _error.Text = message ?? "";
        _error.ForeColor = message is null ? Theme.ErrorText : Theme.Muted;

        _save.Dock = DockStyle.Top;
        _save.Height = 44;
        _save.Click += async (_, _) => await SaveAsync();
        AcceptButton = _save;

        // Docked Top controls stack in reverse order of adding.
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 12, 28, 16), BackColor = Theme.Surface };
        body.Controls.AddRange(
        [
            _save,
            _error,
            _section,
            Caption("Section of this station"),
            Gap(),
            _apiUrlBox,
            Caption("Web app address (e.g. https://jigmonitoring.ptrci.local)"),
        ]);

        Controls.Add(body);
        Controls.Add(header);
        Shown += (_, _) => (_apiUrl.Text.Length == 0 ? (Control)_apiUrl : _section).Focus();
    }

    private static Label Caption(string text) => Theme.Caption(text);

    private static Panel Gap(int height = 8) => new() { Dock = DockStyle.Top, Height = height };

    private async Task SaveAsync()
    {
        _error.ForeColor = Theme.ErrorText;
        var config = new StationConfig
        {
            ApiUrl = _apiUrl.Text.Trim().TrimEnd('/'),
            Section = (string?)_section.SelectedItem ?? "",
            CertificateThumbprint = _certificateThumbprint,
        };
        _error.Text = config.Validate() ?? "";
        if (_error.Text.Length > 0) return;

        _save.Enabled = false;
        UseWaitCursor = true;
        try
        {
            var problem = await ScannerApi.CheckServerAsync(config);
            if (problem is not null && MessageBox.Show(this,
                    $"Cannot reach the web app at {config.ApiUrl}:\n{problem}\n\nSave these settings anyway?",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                _error.Text = "Not saved. Check the web app address.";
                _apiUrl.Focus();
                return;
            }
            config.Save();
            Config = config;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _error.Text = $"Cannot save {StationConfig.SavePath}: {ex.Message}";
        }
        finally
        {
            _save.Enabled = true;
            UseWaitCursor = false;
        }
    }
}
