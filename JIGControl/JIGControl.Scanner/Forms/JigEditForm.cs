namespace JIGControl.Scanner.Forms;

/// Add a JIG to the station's section, or edit one (control no, part code, part name, status).
/// A new JIG always gets a "New JIG" sticker request from the server; the form says so.
/// Deleting JIGs and photos stay on the web app (admin only).
public sealed class JigEditForm : Form
{
    private readonly ScannerApi _api;
    private readonly Jig? _jig;
    private readonly InputBox _controlNo = new();
    private readonly InputBox _partcode = new();
    private readonly InputBox _partname = new();
    private readonly ComboBox _status = new() { Dock = DockStyle.Top, Font = Theme.Input, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label _error = new() { Dock = DockStyle.Top, ForeColor = Theme.ErrorText, AutoSize = false, Height = 40, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Button _save;

    /// The saved JIG, set when the dialog closes with OK.
    public Jig? Saved { get; private set; }

    /// Set when the token expired while saving; the caller returns to the login screen.
    public SessionExpiredException? Expired { get; private set; }

    public JigEditForm(ScannerApi api, string section, Jig? jig)
    {
        _api = api;
        _jig = jig;
        _save = Theme.PrimaryButton(jig is null ? "Add JIG and request sticker" : "Save changes");
        Text = jig is null ? $"New JIG · {section}" : $"Edit JIG · {jig.ControlNo}";
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(460, jig is null ? 520 : 540);
        BackColor = Theme.Surface;

        _status.Items.AddRange(Lookups.JigStatuses);
        if (jig is not null)
        {
            _controlNo.Box.Text = jig.ControlNo;
            _partcode.Box.Text = jig.Partcode;
            _partname.Box.Text = jig.Partname;
            _status.SelectedItem = Lookups.JigStatuses.Contains(jig.Status) ? jig.Status : null;
        }

        _save.Dock = DockStyle.Top;
        _save.Height = 44;
        _save.Click += async (_, _) => await SaveAsync();
        AcceptButton = _save;

        // Docked Top controls stack in reverse order of adding.
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 10, 28, 16), BackColor = Theme.Surface };
        body.Controls.Add(_save);
        body.Controls.Add(_error);
        if (jig is null)
        {
            body.Controls.Add(new Label
            {
                Text = "✓  A QR sticker request is created automatically, so the admins print its label.",
                Dock = DockStyle.Top, Height = 44, BackColor = Theme.BrandLight, ForeColor = Theme.Brand, Font = Theme.Strong,
                Padding = new Padding(10, 0, 10, 0), TextAlign = ContentAlignment.MiddleLeft,
            });
            body.Controls.Add(Theme.Gap(14));
        }
        else
        {
            body.Controls.Add(new Label { Text = $"QR code: {jig.QrCode}", Dock = DockStyle.Top, Height = 30, ForeColor = Theme.Muted, TextAlign = ContentAlignment.BottomLeft });
            body.Controls.Add(_status);
            body.Controls.Add(Theme.Caption("Status"));
        }
        body.Controls.AddRange(
        [
            _partname, Theme.Caption("Part Name"),
            _partcode, Theme.Caption("Part Code"),
            _controlNo, Theme.Caption("Control No"),
        ]);
        Controls.Add(body);
        Controls.Add(Theme.DialogHeader(jig is null ? "New JIG" : $"Edit {jig.ControlNo}", $"Section: {section}"));
        Shown += (_, _) => _controlNo.Box.Focus();
    }

    private async Task SaveAsync()
    {
        _error.Text = "";
        string controlNo = _controlNo.Box.Text.Trim(), partcode = _partcode.Box.Text.Trim(), partname = _partname.Box.Text.Trim();
        if (controlNo.Length == 0 || partcode.Length == 0 || partname.Length == 0)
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
                ? await _api.CreateJigAsync(controlNo, partcode, partname)
                : await _api.UpdateJigAsync(_jig.JigId, controlNo, partcode, partname, (string)_status.SelectedItem!);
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
