namespace JIGControl.Scanner.Forms;

/// Ask the admins to print a new QR sticker for one JIG: pick a reason (big buttons), optional remark, Send.
/// Opened from the JIG Master List. If the JIG already has a pending request, the server returns that one.
public sealed class StickerRequestDialog : Form
{
    private readonly ScannerApi _api;
    private readonly Jig _jig;
    private readonly List<RadioButton> _reasons = [];
    private readonly TextBox _remarks = new() { Dock = DockStyle.Top, Font = new Font("Segoe UI", 11f), MaxLength = 255, PlaceholderText = "Remarks (optional), e.g. label peeled off" };
    private readonly Label _error = new() { Dock = DockStyle.Top, Height = 30, ForeColor = Theme.ErrorText, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Button _send = Theme.PrimaryButton("Send request");

    public StickerRequestResult? Result { get; private set; }

    /// Set when the token expired while sending; the caller returns to the login screen.
    public SessionExpiredException? Expired { get; private set; }

    public StickerRequestDialog(ScannerApi api, Jig jig)
    {
        _api = api;
        _jig = jig;
        Text = "Request sticker";
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(520, 390);
        BackColor = Color.White;

        var header = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Theme.Brand, Padding = new Padding(20, 10, 20, 8) };
        header.Controls.Add(new Label { Text = jig.Partname, Dock = DockStyle.Top, Height = 24, ForeColor = Color.FromArgb(220, 255, 255, 255), AutoEllipsis = true });
        header.Controls.Add(new Label { Text = $"New QR sticker for {jig.ControlNo}", Dock = DockStyle.Top, Height = 32, ForeColor = Color.White, Font = Theme.Title });

        // Reasons as big toggle buttons: one tap, no dropdown.
        var reasonGrid = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 104, WrapContents = true };
        foreach (var reason in Lookups.StickerReasons)
        {
            var rb = new RadioButton
            {
                Text = reason, Appearance = Appearance.Button, FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(152, 44), Margin = new Padding(0, 0, 8, 8), Font = new Font("Segoe UI Semibold", 11f), Cursor = Cursors.Hand,
            };
            rb.FlatAppearance.BorderColor = Theme.Brand;
            rb.FlatAppearance.CheckedBackColor = Theme.Brand;
            rb.CheckedChanged += (_, _) =>
            {
                rb.ForeColor = rb.Checked ? Color.White : Color.Black;
                _error.Text = "";
            };
            _reasons.Add(rb);
            reasonGrid.Controls.Add(rb);
        }

        _send.Size = new Size(160, 42);
        _send.Click += async (_, _) => await SendAsync();
        var cancel = Theme.FlatButton("Cancel", Theme.Muted);
        cancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        AcceptButton = _send;
        CancelButton = cancel;
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 6, 0, 0) };
        buttons.Controls.Add(_send);
        buttons.Controls.Add(cancel);
        var callIt = new Label
        {
            Text = "☎  " + Lookups.StickerCallIt, Dock = DockStyle.Bottom, Height = 36, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0), BackColor = Color.FromArgb(0xFF, 0xF4, 0xCE), ForeColor = Color.FromArgb(0x8A, 0x5A, 0x00),
            Font = new Font("Segoe UI Semibold", 10f),
        };

        // Docked Top controls stack in reverse order of adding.
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 14, 20, 12) };
        body.Controls.Add(_error);
        body.Controls.Add(_remarks);
        body.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4 });
        body.Controls.Add(reasonGrid);
        body.Controls.Add(new Label { Text = "Why does it need a new sticker?", Dock = DockStyle.Top, Height = 28, Font = new Font("Segoe UI Semibold", 10.5f) });
        body.Controls.Add(callIt);
        body.Controls.Add(buttons);

        Controls.Add(body);
        Controls.Add(header);
    }

    private async Task SendAsync()
    {
        var reason = _reasons.FirstOrDefault(r => r.Checked)?.Text;
        if (reason is null)
        {
            _error.Text = "Tap a reason first.";
            return;
        }
        _send.Enabled = false;
        UseWaitCursor = true;
        try
        {
            Result = await _api.RequestStickerAsync(_jig.JigId, reason, _remarks.Text);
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
            _send.Enabled = true;
            UseWaitCursor = false;
        }
    }
}
