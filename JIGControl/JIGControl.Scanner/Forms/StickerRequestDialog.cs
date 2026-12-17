namespace JIGControl.Scanner.Forms;

/// Ask the admins to print new QR stickers for one or more JIGs: pick a reason (big buttons), optional remark, Send.
/// Opened from the JIG Master List (selected row, or every ticked row). The same reason and remark go on every request.
/// The server returns the existing request for a JIG that already has a pending one, so nothing is doubled.
public sealed class StickerRequestDialog : Form
{
    private readonly ScannerApi _api;
    private readonly IReadOnlyList<Jig> _jigs;
    private readonly List<RadioButton> _reasons = [];
    private readonly InputBox _remarks = new();
    private readonly Label _error = new() { Dock = DockStyle.Top, Height = 30, ForeColor = Theme.ErrorText, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Button _send;

    /// One result per JIG that was sent (in order); failures are in Failed.
    public List<(Jig Jig, StickerRequestResult Result)> Results { get; } = [];
    public List<(Jig Jig, string Error)> Failed { get; } = [];

    /// Set when the token expired while sending; the caller returns to the login screen.
    public SessionExpiredException? Expired { get; private set; }

    public StickerRequestDialog(ScannerApi api, IReadOnlyList<Jig> jigs)
    {
        _api = api;
        _jigs = jigs;
        var many = jigs.Count > 1;
        _send = Theme.PrimaryButton(many ? $"Send {jigs.Count} requests" : "Send request");
        Text = many ? "Request stickers" : "Request sticker";
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(560, many ? 500 : 420);
        BackColor = Theme.Surface;

        var header = many
            ? Theme.DialogHeader($"New QR stickers for {jigs.Count} JIGs", string.Join(", ", jigs.Select(j => j.ControlNo)))
            : Theme.DialogHeader($"New QR sticker for {jigs[0].ControlNo}", jigs[0].Partname);

        // Reasons as big toggle buttons: one tap, no dropdown.
        var reasonGrid = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 104, WrapContents = true };
        foreach (var reason in Lookups.StickerReasons)
        {
            var rb = new RadioButton
            {
                Text = reason, Appearance = Appearance.Button, FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(160, 44), Margin = new Padding(0, 0, 8, 8), Font = new Font("Segoe UI Semibold", 11f), Cursor = Cursors.Hand,
            };
            rb.FlatAppearance.BorderColor = Theme.Border;
            rb.FlatAppearance.CheckedBackColor = Theme.Brand;
            rb.FlatAppearance.MouseOverBackColor = Theme.BrandLight;
            rb.CheckedChanged += (_, _) =>
            {
                rb.ForeColor = rb.Checked ? Color.White : Theme.Text;
                rb.FlatAppearance.BorderColor = rb.Checked ? Theme.Brand : Theme.Border;
                _error.Text = "";
            };
            _reasons.Add(rb);
            reasonGrid.Controls.Add(rb);
        }
        _remarks.Box.MaxLength = 255;
        _remarks.Box.Font = new Font("Segoe UI", 11f);
        _remarks.Box.PlaceholderText = "Remarks (optional), e.g. label peeled off";

        _send.Size = new Size(190, 44);
        _send.Click += async (_, _) => await SendAsync();
        var cancel = Theme.SecondaryButton("Cancel");
        cancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        cancel.Margin = new Padding(0, 3, 10, 3);
        AcceptButton = _send;
        CancelButton = cancel;
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 58, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
        buttons.Controls.Add(_send);
        buttons.Controls.Add(cancel);
        var callIt = new Label
        {
            Text = "☎  " + Lookups.StickerCallIt, Dock = DockStyle.Bottom, Height = 38, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0), BackColor = Theme.WarnBack, ForeColor = Theme.WarnText, Font = new Font("Segoe UI Semibold", 10f),
        };

        // Docked Top controls stack in reverse order of adding.
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22, 14, 22, 14), BackColor = Theme.Surface };
        body.Controls.Add(_error);
        body.Controls.Add(_remarks);
        body.Controls.Add(Theme.Gap(4));
        body.Controls.Add(reasonGrid);
        if (many)
            body.Controls.Add(new Label
            {
                Text = "The same reason and remark go on every request.", Dock = DockStyle.Top, Height = 24, ForeColor = Theme.Muted,
            });
        body.Controls.Add(new Label { Text = many ? "Why do they need new stickers?" : "Why does it need a new sticker?", Dock = DockStyle.Top, Height = 30, Font = Theme.Heading });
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
        Results.Clear();
        Failed.Clear();
        try
        {
            var done = 0;
            foreach (var jig in _jigs)
            {
                _send.Text = _jigs.Count > 1 ? $"Sending {++done} of {_jigs.Count}…" : "Sending…";
                try
                {
                    Results.Add((jig, await _api.RequestStickerAsync(jig.JigId, reason, _remarks.Box.Text)));
                }
                catch (SessionExpiredException) { throw; }
                catch (Exception ex) { Failed.Add((jig, ex.Message)); }
            }
            if (Results.Count == 0 && Failed.Count > 0)
            {
                _error.Text = Failed.Count == 1 ? Failed[0].Error : $"None were sent: {Failed[0].Error}";
                return;
            }
            DialogResult = DialogResult.OK;
        }
        catch (SessionExpiredException ex)
        {
            Expired = ex;
            DialogResult = DialogResult.Abort;
        }
        finally
        {
            _send.Enabled = true;
            _send.Text = _jigs.Count > 1 ? $"Send {_jigs.Count} requests" : "Send request";
            UseWaitCursor = false;
        }
    }
}
