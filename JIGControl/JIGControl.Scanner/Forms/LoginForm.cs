using System.Drawing.Drawing2D;

namespace JIGControl.Scanner.Forms;

/// Sign-in with the same jig_users accounts as the other apps. The section is fixed by the station settings;
/// the Settings button changes them (no sign-in needed) and closes this form with DialogResult.Retry.
/// Left: green station panel (which section this PC scans). Right: username, password (with Show), Sign in.
public sealed class LoginForm : Form
{
    private readonly ScannerApi _api;
    private readonly InputBox _username = new();
    private readonly Button _show = Theme.FlatButton("Show", Theme.Brand);
    private readonly InputBox _password;
    private readonly Label _capsLock = new()
    {
        Dock = DockStyle.Top, Height = 24, ForeColor = Theme.WarnText, Font = Theme.Small, Visible = false,
        Text = "⚠  Caps Lock is on", TextAlign = ContentAlignment.MiddleLeft,
    };
    private readonly Label _error = new()
    {
        Dock = DockStyle.Top, Height = 0, ForeColor = Theme.ErrorText, BackColor = Theme.ErrorBack,
        Padding = new Padding(10, 0, 10, 0), TextAlign = ContentAlignment.MiddleLeft, Font = Theme.Strong,
    };
    private readonly Button _signIn = Theme.PrimaryButton("Sign in");

    public Operator? Operator { get; private set; }

    /// Set when new settings were saved; the caller restarts with them.
    public StationConfig? NewConfig { get; private set; }

    public LoginForm(ScannerApi api, StationConfig config)
    {
        _api = api;
        _password = new InputBox(_show);
        Text = "JIG Scanner · Sign in";
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(820, 500);
        BackColor = Theme.Surface;

        _username.Box.PlaceholderText = "Your username";
        _password.Box.PlaceholderText = "Your password";
        _password.Box.UseSystemPasswordChar = true;
        _show.Font = Theme.Strong;
        _show.Padding = new Padding(0);
        _show.Margin = new Padding(0);
        _show.Click += (_, _) =>
        {
            _password.Box.UseSystemPasswordChar = !_password.Box.UseSystemPasswordChar;
            _show.Text = _password.Box.UseSystemPasswordChar ? "Show" : "Hide";
            _password.Box.Focus();
        };
        foreach (var box in new[] { _username.Box, _password.Box })
        {
            box.KeyUp += (_, _) => UpdateCapsLock();
            box.GotFocus += (_, _) => UpdateCapsLock();
            box.TextChanged += (_, _) => SetError(null);
        }

        _signIn.Dock = DockStyle.Top;
        _signIn.Height = 46;
        _signIn.Font = new Font("Segoe UI Semibold", 11.5f);
        _signIn.Click += async (_, _) => await SignInAsync();
        AcceptButton = _signIn;

        // Right side: the form. Docked Top controls stack in reverse order of adding.
        var form = new Panel { Dock = DockStyle.Fill, Padding = new Padding(48, 44, 48, 16), BackColor = Theme.Surface };
        form.Controls.AddRange(
        [
            _signIn,
            Theme.Gap(14),
            _error,
            _capsLock,
            _password,
            Theme.Caption("Password"),
            Theme.Gap(6),
            _username,
            Theme.Caption("Username"),
            Theme.Gap(18),
            new Label { Text = "Use your JIG Control account.", Dock = DockStyle.Top, Height = 24, ForeColor = Theme.Muted },
            new Label { Text = "Sign in", Dock = DockStyle.Top, Height = 42, Font = new Font("Segoe UI Semibold", 20f), ForeColor = Theme.Text },
        ]);

        var settings = Theme.FlatButton("⚙  Station settings", Theme.Muted);
        settings.Dock = DockStyle.Right;
        settings.Click += (_, _) =>
        {
            using var dlg = new SettingsForm(config);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            NewConfig = dlg.Config;
            DialogResult = DialogResult.Retry;
        };
        var server = new Label
        {
            Text = "Server: " + config.ApiUrl.Replace("https://", "").Replace("http://", ""), Dock = DockStyle.Fill,
            ForeColor = Theme.Muted, Font = Theme.Small, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true,
        };
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(48, 0, 24, 8), BackColor = Theme.Surface };
        footer.Controls.Add(server);
        footer.Controls.Add(settings);

        var right = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };
        right.Controls.Add(form);
        right.Controls.Add(footer);

        Controls.Add(right);
        Controls.Add(new StationPanel(config.Section) { Dock = DockStyle.Left, Width = 330 });
        Shown += (_, _) => _username.Box.Focus();
    }

    private void UpdateCapsLock() => _capsLock.Visible = IsKeyLocked(Keys.CapsLock);

    private void SetError(string? message)
    {
        _error.Text = message ?? "";
        _error.Height = message is null ? 0 : 40;
    }

    private async Task SignInAsync()
    {
        SetError(null);
        if (_username.Box.Text.Trim().Length == 0)
        {
            SetError("Enter your username.");
            _username.Box.Focus();
            return;
        }

        _signIn.Enabled = false;
        _signIn.Text = "Signing in…";
        UseWaitCursor = true;
        try
        {
            Operator = await _api.LoginAsync(_username.Box.Text.Trim(), _password.Box.Text);
            if (Operator is null)
            {
                SetError("Wrong username or password.");
                _password.Box.SelectAll();
                _password.Box.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            SetError("Can't reach the server. " + ex.GetBaseException().Message);
        }
        finally
        {
            _signIn.Enabled = true;
            _signIn.Text = "Sign in";
            UseWaitCursor = false;
        }
    }

    /// Green panel on the left: app name, this station's section and what the app is for.
    private sealed class StationPanel : Panel
    {
        private readonly string _section;

        public StationPanel(string section)
        {
            _section = section;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using (var bg = new LinearGradientBrush(ClientRectangle, Theme.Brand, Theme.BrandDark, LinearGradientMode.ForwardDiagonal))
                g.FillRectangle(bg, ClientRectangle);

            // Soft decorative circles.
            using (var soft = new SolidBrush(Color.FromArgb(18, 255, 255, 255)))
            {
                g.FillEllipse(soft, Width - 150, -70, 240, 240);
                g.FillEllipse(soft, -90, Height - 170, 260, 260);
            }

            const int x = 40;
            // App badge: rounded square with a QR-like mark.
            var badge = new Rectangle(x, 48, 56, 56);
            using (var path = Theme.Rounded(badge, 14))
            using (var white = new SolidBrush(Color.White))
                g.FillPath(white, path);
            using (var brand = new SolidBrush(Theme.Brand))
            {
                foreach (var (cx, cy) in new[] { (0, 0), (2, 0), (0, 2) })
                    g.FillRectangle(brand, badge.X + 12 + cx * 12, badge.Y + 12 + cy * 12, 9, 9);
                g.FillRectangle(brand, badge.X + 36, badge.Y + 36, 8, 8);
                g.FillRectangle(brand, badge.X + 26, badge.Y + 30, 5, 5);
            }

            using var white2 = new SolidBrush(Color.White);
            using var dim = new SolidBrush(Color.FromArgb(205, 255, 255, 255));
            using var titleFont = new Font("Segoe UI Semibold", 22f);
            using var labelFont = new Font("Segoe UI Semibold", 9f);
            using var sectionFont = new Font("Segoe UI Semibold", 18f);
            g.DrawString("JIG Scanner", titleFont, white2, x - 3, 122);
            g.DrawString("Monthly JIG inventory", Theme.Base, dim, x, 164);

            // Section chip.
            g.DrawString("THIS STATION SCANS", labelFont, dim, x, 230);
            var size = g.MeasureString(_section, sectionFont);
            var chip = new Rectangle(x, 252, (int)size.Width + 28, 46);
            using (var path = Theme.Rounded(chip, 10))
            using (var chipBrush = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                g.FillPath(chipBrush, path);
            g.DrawString(_section, sectionFont, white2, chip.X + 14, chip.Y + 7);

            var tips = "✓  Scan each JIG once a month\n✓  Only " + _section + " JIGs can be scanned here";
            g.DrawString(tips, Theme.Base, dim, new RectangleF(x, Height - 110, Width - x - 24, 60));
        }
    }
}
