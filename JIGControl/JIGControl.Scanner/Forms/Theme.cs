using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace JIGControl.Scanner.Forms;

/// Colors, fonts and small building blocks shared by every screen (same green as the web app).
/// Cards and input boxes paint their own anti-aliased rounded corners, so the app looks the same on every PC.
internal static class Theme
{
    public static readonly Color Brand = Color.FromArgb(0x21, 0x73, 0x46);
    public static readonly Color BrandDark = Color.FromArgb(0x18, 0x5C, 0x37);
    public static readonly Color BrandLight = Color.FromArgb(0xE6, 0xF2, 0xEA);
    public static readonly Color Page = Color.FromArgb(0xF4, 0xF5, 0xF6);
    public static readonly Color Surface = Color.White;
    public static readonly Color Border = Color.FromArgb(0xE1, 0xE3, 0xE6);
    public static readonly Color Text = Color.FromArgb(0x1F, 0x1F, 0x1F);
    public static readonly Color OkBack = Color.FromArgb(0xDF, 0xF6, 0xDD);
    public static readonly Color OkText = Color.FromArgb(0x10, 0x7C, 0x10);
    public static readonly Color ErrorBack = Color.FromArgb(0xFD, 0xE7, 0xE9);
    public static readonly Color ErrorText = Color.FromArgb(0xC5, 0x0F, 0x1F);
    public static readonly Color WarnBack = Color.FromArgb(0xFF, 0xF4, 0xCE);
    public static readonly Color WarnText = Color.FromArgb(0x8A, 0x5A, 0x00);
    public static readonly Color Muted = Color.FromArgb(0x61, 0x61, 0x61);

    public static readonly Font Base = new("Segoe UI", 10f);
    public static readonly Font Small = new("Segoe UI", 9f);
    public static readonly Font Strong = new("Segoe UI Semibold", 10.5f);
    public static readonly Font Heading = new("Segoe UI Semibold", 12f);
    public static readonly Font Title = new("Segoe UI Semibold", 14f);
    public static readonly Font Big = new("Segoe UI Semibold", 18f);
    public static readonly Font Huge = new("Segoe UI Semibold", 28f);
    public static readonly Font Input = new("Segoe UI", 12f);

    public static Button PrimaryButton(string text) => new()
    {
        Text = text,
        BackColor = Brand,
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0, MouseOverBackColor = BrandDark, MouseDownBackColor = BrandDark },
        Font = new Font("Segoe UI Semibold", 10.5f),
        Height = 40,
        Cursor = Cursors.Hand,
    };

    /// White button with a thin border, for the second most important action.
    public static Button SecondaryButton(string text) => new()
    {
        Text = text,
        BackColor = Surface,
        ForeColor = Text,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 1, BorderColor = Border, MouseOverBackColor = Page, MouseDownBackColor = Border },
        Font = new Font("Segoe UI Semibold", 10f),
        Height = 40,
        AutoSize = true,
        Padding = new Padding(10, 0, 10, 0),
        Cursor = Cursors.Hand,
    };

    public static Button FlatButton(string text, Color fore) => new()
    {
        Text = text,
        ForeColor = fore,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 },
        AutoSize = true,
        Cursor = Cursors.Hand,
    };

    /// Green bar at the top of a dialog: title plus an optional second line.
    public static Panel DialogHeader(string title, string? subtitle = null)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = subtitle is null ? 60 : 78, BackColor = Brand, Padding = new Padding(22, 12, 22, 10) };
        if (subtitle is not null)
            header.Controls.Add(new Label { Text = subtitle, Dock = DockStyle.Top, Height = 22, ForeColor = Color.FromArgb(215, 255, 255, 255), AutoEllipsis = true });
        header.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 32, ForeColor = Color.White, Font = Title, AutoEllipsis = true });
        return header;
    }

    /// Caption above a field.
    public static Label Caption(string text) => new()
    {
        Text = text, Dock = DockStyle.Top, Height = 26, ForeColor = Muted, Font = new Font("Segoe UI Semibold", 9.5f), TextAlign = ContentAlignment.BottomLeft,
    };

    public static Panel Gap(int height = 10) => new() { Dock = DockStyle.Top, Height = height };

    /// ListView rows are tiny by default; a 1-pixel-wide image list makes every row this tall.
    public static void RoomyRows(ListView list, int height = 30)
    {
        list.SmallImageList = new ImageList { ImageSize = new Size(1, height) };
        list.BorderStyle = BorderStyle.None;
        list.Font = Base;
    }

    public static GraphicsPath Rounded(Rectangle r, int radius)
    {
        var d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

/// White rounded card with a thin border. Its own BackColor should match what it sits on; the card is painted inside.
internal class Card : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Color Fill { get; set; } = Theme.Surface;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Color Stroke { get; set; } = Theme.Border;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public int Radius { get; set; } = 10;

    public Card()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Theme.Page;
        Padding = new Padding(16);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Theme.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
        using var fill = new SolidBrush(Fill);
        using var pen = new Pen(Stroke);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(pen, path);
    }

    /// Child labels etc. should use the card's fill, not the page color behind it.
    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (e.Control is not TextBox and not Button && e.Control!.BackColor == Theme.Page) e.Control.BackColor = Fill;
    }
}

/// A borderless TextBox inside a rounded box that turns green while focused.
internal sealed class InputBox : Panel
{
    public TextBox Box { get; } = new() { BorderStyle = BorderStyle.None, Font = Theme.Input, Dock = DockStyle.Fill, BackColor = Theme.Surface };
    private bool _focused;

    public InputBox(Control? trailing = null)
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Height = 44;
        Dock = DockStyle.Top;
        Padding = new Padding(12, 11, 10, 6);
        BackColor = Theme.Surface;
        Controls.Add(Box);
        if (trailing is not null)
        {
            trailing.Dock = DockStyle.Right;
            Controls.Add(trailing);
        }
        Box.GotFocus += (_, _) => { _focused = true; Invalidate(); };
        Box.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        Click += (_, _) => Box.Focus();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var back = new SolidBrush(Parent?.BackColor ?? Theme.Surface);
        e.Graphics.FillRectangle(back, ClientRectangle);
        using var path = Theme.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), 8);
        using var fill = new SolidBrush(Theme.Surface);
        using var pen = new Pen(_focused ? Theme.Brand : Theme.Border, _focused ? 2f : 1f);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(pen, path);
    }
}
