using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Media;

namespace JIGControl.Scanner.Forms;

/// Main station screen. The barcode scanner types the QR code and sends Enter, which scans it.
/// Top: three stat cards (scanned, still missing, progress). Middle: condition buttons, QR box, result banner.
/// Bottom: latest scans and a short how-to.
public sealed class ScanForm : Form
{
    private readonly ScannerApi _api;
    private readonly string _section;
    private readonly Operator _operator;

    private readonly List<RadioButton> _statuses = [];
    private readonly InputBox _qr = new();
    private readonly Label _result = new()
    {
        Dock = DockStyle.Top, Height = 64, Font = Theme.Big, TextAlign = ContentAlignment.MiddleCenter,
        Text = "Ready: scan a JIG QR label", ForeColor = Theme.Muted, BackColor = Theme.Page,
    };
    private readonly Label _scannedValue = StatValue(Theme.Brand);
    private readonly Label _scannedSub = StatSub();
    private readonly Label _missingValue = StatValue(Theme.ErrorText);
    private readonly Label _missingSub = StatSub();
    private readonly Label _pctValue = StatValue(Theme.Text);
    private readonly ProgressStrip _bar = new() { Dock = DockStyle.Bottom, Height = 10 };
    private readonly Label _month = new() { Dock = DockStyle.Top, Height = 26, ForeColor = Theme.Muted, Text = "Loading this month's inventory…" };
    private readonly ListView _recent = new()
    {
        Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = false,
        HeaderStyle = ColumnHeaderStyle.Nonclickable,
    };
    private bool _busy;

    public bool SignedOut { get; private set; }

    public ScanForm(ScannerApi api, string section, Operator op)
    {
        _api = api;
        _section = section;
        _operator = op;

        Text = $"JIG Scanner · {section}";
        Font = Theme.Base;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 700);
        Size = new Size(1220, 880);
        BackColor = Theme.Page;
        KeyPreview = true;

        _qr.Box.Font = Theme.Big;
        _qr.Height = 56;
        _qr.Padding = new Padding(14, 12, 12, 8);
        _qr.Box.PlaceholderText = "Scan the JIG's QR label…";
        _qr.Box.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await ScanAsync();
        };

        _recent.Columns.Add("Time", 110);
        _recent.Columns.Add("Control No", 150);
        _recent.Columns.Add("Part Name", 220);
        _recent.Columns.Add("Status", 110);
        _recent.Columns.Add("Scanned by", 130);
        // Part Name takes whatever width is left, so there is no sideways scrollbar.
        _recent.Resize += (_, _) =>
        {
            var others = _recent.Columns.Cast<ColumnHeader>().Where(c => c.Index != 2).Sum(c => c.Width);
            _recent.Columns[2].Width = Math.Max(140, _recent.ClientSize.Width - others - 4);
        };
        Theme.RoomyRows(_recent);

        // Docked Top controls stack in reverse order of adding: header first on screen, then stats, scan card, body.
        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 20), BackColor = Theme.Page };
        content.Controls.Add(BuildBottom());
        content.Controls.Add(Theme.Gap(14));
        content.Controls.Add(BuildScanCard());
        content.Controls.Add(Theme.Gap(14));
        content.Controls.Add(BuildStats());
        content.Controls.Add(_month);

        Controls.Add(content);
        Controls.Add(BuildHeader());

        Shown += async (_, _) => { _qr.Box.Focus(); await RefreshAsync(); };
        Activated += (_, _) => _qr.Box.Focus();
    }

    private static Label StatValue(Color color) => new() { Dock = DockStyle.Top, Height = 46, Font = Theme.Huge, ForeColor = color, Text = "–" };
    private static Label StatSub() => new() { Dock = DockStyle.Top, Height = 22, ForeColor = Theme.Muted };

    private Control BuildHeader()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Theme.Brand, Padding = new Padding(20, 0, 12, 0) };
        var title = new Label
        {
            Text = "JIG Scanner", ForeColor = Color.White, Font = Theme.Title,
            Dock = DockStyle.Left, AutoSize = false, Width = 150, TextAlign = ContentAlignment.MiddleLeft,
        };
        var chip = new Label
        {
            Text = _section, ForeColor = Color.White, Font = Theme.Strong, BackColor = Theme.BrandDark,
            AutoSize = true, Padding = new Padding(10, 5, 10, 5), Margin = new Padding(0, 15, 0, 0),
        };
        var left = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        left.Controls.Add(chip);

        var right = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 12, 0, 0) };
        var jigs = HeaderButton("☰  JIG Master List");
        jigs.Click += async (_, _) => await ShowJigsAsync();
        right.Controls.Add(jigs);
        right.Controls.Add(new Avatar(_operator.DisplayName) { Margin = new Padding(14, 2, 6, 0) });
        right.Controls.Add(new Label { Text = _operator.DisplayName, ForeColor = Color.White, AutoSize = true, Font = Theme.Strong, Padding = new Padding(0, 8, 10, 0) });
        var signOut = HeaderButton("Sign out");
        signOut.Click += (_, _) => { SignedOut = true; Close(); };
        right.Controls.Add(signOut);

        header.Controls.Add(left);
        header.Controls.Add(title);
        header.Controls.Add(right);
        return header;
    }

    private static Button HeaderButton(string text)
    {
        var b = Theme.FlatButton(text, Color.White);
        b.BackColor = Theme.BrandDark;
        b.Font = Theme.Strong;
        b.Padding = new Padding(8, 4, 8, 4);
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(0x12, 0x4A, 0x2C);
        return b;
    }

    private Control BuildStats()
    {
        var grid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 150, ColumnCount = 3, RowCount = 1, BackColor = Theme.Page };
        for (var i = 0; i < 3; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));

        var scanned = StatCard("Scanned this month", _scannedValue, _scannedSub);
        scanned.Controls.Add(_bar);
        var missing = StatCard("Still missing", _missingValue, _missingSub);
        missing.Cursor = Cursors.Hand;
        var open = Theme.FlatButton("See the list →", Theme.ErrorText);
        open.Font = Theme.Strong;
        open.Dock = DockStyle.Bottom;
        open.TextAlign = ContentAlignment.MiddleLeft;
        open.Padding = new Padding(0);
        open.BackColor = Theme.Surface;
        open.FlatAppearance.MouseOverBackColor = Theme.ErrorBack;
        open.Click += async (_, _) => await ShowMissingAsync();
        missing.Controls.Add(open);
        foreach (Control c in missing.Controls) c.Click += async (_, _) => await ShowMissingAsync();
        missing.Click += async (_, _) => await ShowMissingAsync();
        var pct = StatCard("Progress", _pctValue, new Label { Dock = DockStyle.Top, Height = 22, ForeColor = Theme.Muted, Text = "of this month's JIGs" });

        scanned.Margin = new Padding(0, 0, 8, 0);
        missing.Margin = new Padding(8, 0, 8, 0);
        pct.Margin = new Padding(8, 0, 0, 0);
        grid.Controls.Add(scanned, 0, 0);
        grid.Controls.Add(missing, 1, 0);
        grid.Controls.Add(pct, 2, 0);
        return grid;
    }

    private static Card StatCard(string label, Label value, Label sub)
    {
        var card = new Card { Dock = DockStyle.Fill, Padding = new Padding(18, 14, 18, 14) };
        card.Controls.Add(sub);
        card.Controls.Add(value);
        card.Controls.Add(new Label { Text = label, Dock = DockStyle.Top, Height = 22, ForeColor = Theme.Muted, Font = Theme.Strong });
        return card;
    }

    private Control BuildScanCard()
    {
        var card = new Card { Dock = DockStyle.Top, Height = 284, Padding = new Padding(20, 14, 20, 16) };

        // Step 1: condition as big buttons (one tap, no dropdown).
        var statusRow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, WrapContents = false };
        foreach (var s in Lookups.JigStatuses)
        {
            var rb = new RadioButton
            {
                Text = s, Appearance = Appearance.Button, FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(150, 42), Margin = new Padding(0, 0, 8, 0), Font = Theme.Strong, Cursor = Cursors.Hand, BackColor = Theme.Surface,
            };
            rb.FlatAppearance.BorderColor = Theme.Border;
            rb.FlatAppearance.CheckedBackColor = Theme.Brand;
            rb.FlatAppearance.MouseOverBackColor = Theme.BrandLight;
            rb.CheckedChanged += (_, _) =>
            {
                rb.ForeColor = rb.Checked ? Color.White : Theme.Text;
                rb.FlatAppearance.BorderColor = rb.Checked ? Theme.Brand : Theme.Border;
                if (rb.Checked) _qr.Box.Focus();
            };
            _statuses.Add(rb);
            statusRow.Controls.Add(rb);
        }
        _statuses[0].Checked = true;

        // Step 2: QR box + Scan button.
        var scan = Theme.PrimaryButton("Scan");
        scan.Dock = DockStyle.Right;
        scan.Width = 130;
        scan.Font = Theme.Heading;
        scan.Click += async (_, _) => await ScanAsync();
        var qrRow = new Panel { Dock = DockStyle.Top, Height = 56 };
        qrRow.Controls.Add(_qr);
        _qr.Dock = DockStyle.Fill;
        qrRow.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 12 });
        qrRow.Controls.Add(scan);

        card.Controls.Add(_result);
        card.Controls.Add(Theme.Gap(12));
        card.Controls.Add(qrRow);
        card.Controls.Add(Step("2", "Scan the QR label (the scanner presses Enter for you)"));
        card.Controls.Add(Theme.Gap(4));
        card.Controls.Add(statusRow);
        card.Controls.Add(Step("1", "Choose the JIG's condition"));
        _result.BackColor = Theme.Page; // the card repaints page-colored children white
        return card;
    }

    private static Control Step(string number, string text)
    {
        var row = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 32, WrapContents = false };
        row.Controls.Add(new Label
        {
            Text = number, AutoSize = false, Size = new Size(22, 22), TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Theme.Brand, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9f), Margin = new Padding(0, 4, 8, 0),
        });
        row.Controls.Add(new Label { Text = text, AutoSize = true, Font = Theme.Strong, Margin = new Padding(0, 5, 0, 0) });
        return row;
    }

    private Control BuildBottom()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Page };
        var recent = new Card { Dock = DockStyle.Fill, Padding = new Padding(16, 12, 16, 12) };
        recent.Controls.Add(_recent);
        recent.Controls.Add(new Label { Text = "Latest scans this month", Dock = DockStyle.Top, Height = 30, Font = Theme.Heading });
        panel.Controls.Add(recent);
        panel.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 14 });
        panel.Controls.Add(BuildInstructions());
        return panel;
    }

    private Control BuildInstructions()
    {
        // Each block sizes itself to its text; the card scrolls when the window is too short.
        const int textWidth = 300;
        var card = new Card { Dock = DockStyle.Right, Width = 350, Padding = new Padding(16, 12, 8, 12) };
        var box = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Theme.Surface };
        Label Block(string text, Font? font = null, Color? fore = null, Color? back = null, int padding = 0, int top = 0) => new()
        {
            Text = text, AutoSize = true, MaximumSize = new Size(textWidth, 0), MinimumSize = back is null ? Size.Empty : new Size(textWidth, 0),
            Font = font ?? Theme.Base, ForeColor = fore ?? Theme.Text, BackColor = back ?? Theme.Surface,
            Padding = new Padding(padding), Margin = new Padding(0, top, 0, 0),
        };

        box.Controls.Add(Block("How to scan", Theme.Heading, Theme.Brand));
        box.Controls.Add(Block("Each JIG can be scanned only ONCE per month. A second scan in the same month is rejected.",
            Theme.Strong, Theme.ErrorText, Theme.ErrorBack, padding: 8, top: 6));
        box.Controls.Add(Block(
            "1.  Choose the JIG's condition.\n" +
            "2.  Scan the JIG's QR label.\n" +
            "3.  Green = saved. Red = read the message.", top: 8));
        box.Controls.Add(Block($"Only {_section} JIGs can be scanned here.", Theme.Small, Theme.Muted, top: 6));

        box.Controls.Add(Block("Damaged or missing QR label?", Theme.Heading, Theme.Brand, top: 16));
        box.Controls.Add(Block(
            "1.  Open JIG Master List (top right).\n" +
            "2.  Tick one or more JIGs.\n" +
            "3.  Request stickers → tap a reason → Send.", top: 6));
        box.Controls.Add(Block("New JIGs get a sticker request automatically.", Theme.Small, Theme.Muted, top: 6));
        box.Controls.Add(Block("☎  Then call IT at Local 702 to notify them.",
            new Font("Segoe UI Semibold", 10f), Theme.WarnText, Theme.WarnBack, padding: 8, top: 8));
        card.Controls.Add(box);
        return card;
    }

    private string SelectedStatus => _statuses.First(r => r.Checked).Text;

    private async Task ScanAsync()
    {
        var qr = _qr.Box.Text.Trim();
        if (qr.Length == 0 || _busy) return;
        _busy = true;
        try
        {
            var result = await _api.ScanAsync(qr, SelectedStatus);
            ShowResult(result.Ok, result.Message);
            if (result.Ok) await RefreshAsync();
        }
        catch (SessionExpiredException ex)
        {
            Expire(ex);
        }
        catch (Exception ex)
        {
            ShowResult(false, "Server error: " + ex.Message);
        }
        finally
        {
            _busy = false;
            _qr.Box.Clear();
            _qr.Box.Focus();
        }
    }

    private void ShowResult(bool ok, string message)
    {
        _result.Text = (ok ? "✔  " : "✖  ") + message;
        _result.BackColor = ok ? Theme.OkBack : Theme.ErrorBack;
        _result.ForeColor = ok ? Theme.OkText : Theme.ErrorText;
        (ok ? SystemSounds.Asterisk : SystemSounds.Hand).Play();
    }

    private async Task RefreshAsync()
    {
        var now = DateTime.Now;
        try
        {
            var p = await _api.ProgressAsync(now);
            _month.Text = $"{now:MMMM yyyy} inventory  ·  {_section}  ·  {DateTime.DaysInMonth(now.Year, now.Month) - now.Day} days left";
            _scannedValue.Text = $"{p.Scanned}";
            _scannedSub.Text = $"of {p.Expected} expected";
            _missingValue.Text = $"{p.Missing}";
            _missingValue.ForeColor = p.Missing == 0 ? Theme.OkText : Theme.ErrorText;
            _missingSub.Text = p.Missing == 0 ? "everything found ✓" : "not scanned yet";
            _pctValue.Text = $"{p.Percentage}%";
            _bar.Value = p.Expected == 0 ? 0 : (float)p.Scanned / p.Expected;

            var rows = await _api.RecentScansAsync(now);
            _recent.BeginUpdate();
            _recent.Items.Clear();
            foreach (var r in rows)
                _recent.Items.Add(new ListViewItem([r.Timestamp.ToString("MMM d HH:mm"), r.ControlNo, r.Partname, r.InventoryStatus, r.User]));
            _recent.EndUpdate();
        }
        catch (SessionExpiredException ex)
        {
            Expire(ex);
        }
        catch (Exception ex)
        {
            ShowResult(false, "Cannot load progress: " + ex.Message);
        }
    }

    private async Task ShowMissingAsync()
    {
        try
        {
            var rows = await _api.MissingAsync(DateTime.Now);
            using var dlg = new MissingForm(_section, DateTime.Now, rows);
            dlg.ShowDialog(this);
        }
        catch (SessionExpiredException ex)
        {
            Expire(ex);
            return;
        }
        catch (Exception ex)
        {
            ShowResult(false, "Cannot load missing JIGs: " + ex.Message);
        }
        _qr.Box.Focus();
    }

    private async Task ShowJigsAsync()
    {
        using (var dlg = new JigsForm(_api, _section))
        {
            dlg.ShowDialog(this);
            if (dlg.Expired is not null)
            {
                Expire(dlg.Expired);
                return;
            }
        }
        // A new JIG only counts from next month, but edits can change names in the latest scans.
        await RefreshAsync();
        _qr.Box.Focus();
    }

    /// Token expired (12 h): back to the login screen.
    private void Expire(SessionExpiredException ex)
    {
        MessageBox.Show(this, ex.Message, "JIG Scanner", MessageBoxButtons.OK, MessageBoxIcon.Information);
        SignedOut = true;
        Close();
    }

    /// Thin rounded progress bar (the system ProgressBar can't be colored).
    private sealed class ProgressStrip : Control
    {
        private float _value;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public float Value { get => _value; set { _value = Math.Clamp(value, 0, 1); Invalidate(); } }

        public ProgressStrip()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Theme.Surface;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 1, Width - 1, Height - 3);
            using (var track = Theme.Rounded(r, r.Height / 2))
            using (var b = new SolidBrush(Theme.Border))
                e.Graphics.FillPath(b, track);
            var w = (int)(r.Width * _value);
            if (w < r.Height) return;
            using var fill = Theme.Rounded(new Rectangle(r.X, r.Y, w, r.Height), r.Height / 2);
            using var g = new SolidBrush(Theme.Brand);
            e.Graphics.FillPath(g, fill);
        }
    }

    /// Round initials badge for the signed-in operator.
    private sealed class Avatar : Control
    {
        private readonly string _initials;

        public Avatar(string name)
        {
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _initials = string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
            Size = new Size(32, 32);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var b = new SolidBrush(Color.White);
            e.Graphics.FillEllipse(b, 0, 0, Width - 1, Height - 1);
            TextRenderer.DrawText(e.Graphics, _initials, Theme.Strong, ClientRectangle, Theme.Brand, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
