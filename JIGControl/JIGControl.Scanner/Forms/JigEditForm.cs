namespace JIGControl.Scanner.Forms;

/// Add a JIG to the station's section, or edit one (control no, part code, part name, status).
/// Deleting JIGs and photos stay on the web app (admin only).
public sealed class JigEditForm : Form
{
    private readonly ScannerApi _api;
    private readonly Jig? _jig;
    private readonly TextBox _controlNo = Field();
    private readonly TextBox _partcode = Field();
    private readonly TextBox _partname = Field();
    private readonly ComboBox _status = new() { Dock = DockStyle.Top, Font = new Font("Segoe UI", 12f), DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label _error = new() { Dock = DockStyle.Top, ForeColor = Theme.ErrorText, AutoSize = false, Height = 44 };
    private readonly Button _save = Theme.PrimaryButton("Save");

    /// The saved JIG, set when the dialog closes with OK.
    public Jig? Saved { get; private set; }

    /// Set when the token expired while saving; the caller returns to the login screen.
    public SessionExpiredException? Expired { get; private set; }

    public JigEditForm(ScannerApi api, string section, Jig? jig)
    {
        _api = api;
        _jig = jig;
        Text = jig is null ? $"New JIG · {section}" : $"Edit JIG · {jig.ControlNo}";
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(420, jig is null ? 360 : 450);
        BackColor = Color.White;

        _status.Items.AddRange(Lookups.JigStatuses);
        if (jig is not null)
        {
            _controlNo.Text = jig.ControlNo;
            _partcode.Text = jig.Partcode;
            _partname.Text = jig.Partname;
            _status.SelectedItem = Lookups.JigStatuses.Contains(jig.Status) ? jig.Status : null;
        }

        _save.Dock = DockStyle.Top;
        _save.Click += async (_, _) => await SaveAsync();
        AcceptButton = _save;

        // Docked Top controls stack in reverse order of adding.
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 16, 28, 16) };
        body.Controls.Add(_save);
        body.Controls.Add(_error);
        if (jig is not null)
        {
            body.Controls.Add(new Label { Text = $"QR code: {jig.QrCode}", Dock = DockStyle.Top, Height = 30, ForeColor = Theme.Muted });
            body.Controls.Add(_status);
            body.Controls.Add(Caption("Status"));
        }
        body.Controls.AddRange(
        [
            _partname, Caption("Part Name"),
            _partcode, Caption("Part Code"),
            _controlNo, Caption("Control No"),
            new Label { Text = $"Section: {section}", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI Semibold", 10.5f) },
        ]);
        Controls.Add(body);
        Shown += (_, _) => _controlNo.Focus();
    }

    private static TextBox Field() => new() { Dock = DockStyle.Top, Font = new Font("Segoe UI", 12f) };

    private static Label Caption(string text) => new() { Text = text, Dock = DockStyle.Top, Height = 26, ForeColor = Theme.Muted, TextAlign = ContentAlignment.BottomLeft };

    private async Task SaveAsync()
    {
        _error.Text = "";
        if (_controlNo.Text.Trim().Length == 0 || _partcode.Text.Trim().Length == 0 || _partname.Text.Trim().Length == 0)
        {
            _error.Text = "Control No, Part Code and Part Name are required.";
            return;
        }
        if (_jig is not null && _status.SelectedItem is null)
        {
            _error.Text = "Choose a status.";
            return;
        }

        _save.Enabled = false;
        UseWaitCursor = true;
        try
        {
            Saved = _jig is null
                ? await _api.CreateJigAsync(_controlNo.Text.Trim(), _partcode.Text.Trim(), _partname.Text.Trim())
                : await _api.UpdateJigAsync(_jig.JigId, _controlNo.Text.Trim(), _partcode.Text.Trim(), _partname.Text.Trim(), (string)_status.SelectedItem!);
            DialogResult = DialogResult.OK;
        }
        catch (SessionExpiredException ex)
        {
            Expired = ex;
            DialogResult = DialogResult.Abort;
        }
        catch (Exception ex)
        {
            _error.Text = ex.Message;
        }
        finally
        {
            _save.Enabled = true;
            UseWaitCursor = false;
        }
    }
}
