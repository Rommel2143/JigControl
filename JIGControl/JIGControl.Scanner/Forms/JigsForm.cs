namespace JIGControl.Scanner.Forms;

/// The station section's JIG master list: add and edit JIGs, and request new QR stickers.
/// The Sticker column shows JIGs already waiting for a print (new JIGs get a request automatically).
/// The search box also takes a scanned QR (TRCJIG|id) and jumps to that JIG.
public sealed class JigsForm : Form
{
    private readonly ScannerApi _api;
    private readonly string _section;
    private readonly TextBox _search = new() { Dock = DockStyle.Fill, PlaceholderText = "Search control no, part code or name — or scan the JIG's QR", Font = new Font("Segoe UI", 11f) };
    private readonly CheckBox _onlyWaiting = new() { Text = "Waiting for sticker only", AutoSize = true, Dock = DockStyle.Right, Padding = new Padding(12, 6, 0, 0) };
    private readonly ListView _list = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = false };
    private readonly Label _count = new() { Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.Muted };
    private readonly Label _message = new() { Dock = DockStyle.Bottom, Height = 36, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0), Visible = false, Font = new Font("Segoe UI Semibold", 10f) };
    private readonly Button _edit = Theme.FlatButton("Edit", Theme.Brand);
    private readonly Button _sticker = Theme.PrimaryButton("Request sticker");
    private List<Jig> _jigs = [];
    private Dictionary<int, StickerRequest> _waiting = [];
    private bool _stickersAvailable = true;

    /// Set when the token expired; the caller returns to the login screen.
    public SessionExpiredException? Expired { get; private set; }

    public JigsForm(ScannerApi api, string section)
    {
        _api = api;
        _section = section;
        Text = $"JIG Master List · {section}";
        Font = Theme.Base;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1100, 660);
        MinimumSize = new Size(900, 480);
        MinimizeBox = false;

        _list.Columns.Add("Control No", 150);
        _list.Columns.Add("Part Code", 140);
        _list.Columns.Add("Part Name", 290);
        _list.Columns.Add("Status", 120);
        _list.Columns.Add("Sticker", 220);
        _list.Columns.Add("Updated", 130);
        _list.DoubleClick += async (_, _) => await EditAsync();
        _list.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) await EditAsync(); };
        _list.SelectedIndexChanged += (_, _) => UpdateButtons();
        _list.ContextMenuStrip = BuildMenu();
        _search.TextChanged += (_, _) => Fill();
        _search.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            SelectFirstMatch();
        };
        _onlyWaiting.CheckedChanged += (_, _) => Fill();

        var add = Theme.PrimaryButton("+ New JIG");
        add.Width = 120;
        add.Click += async (_, _) => await OpenEditorAsync(null);
        _edit.Click += async (_, _) => await EditAsync();
        _sticker.Width = 150;
        _sticker.Click += async (_, _) => await RequestStickerAsync();
        var refresh = Theme.FlatButton("Refresh", Theme.Muted);
        refresh.Click += async (_, _) => await LoadAsync();

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false, Padding = new Padding(8, 0, 0, 0) };
        buttons.Controls.AddRange([add, _sticker, _edit, refresh]);
        _sticker.Margin = new Padding(8, 3, 3, 3);
        var top = new Panel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(0, 0, 0, 6) };
        top.Controls.Add(_search);
        top.Controls.Add(_onlyWaiting);
        top.Controls.Add(buttons);

        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        body.Controls.Add(_list);
        body.Controls.Add(top);
        body.Controls.Add(_message);
        body.Controls.Add(_count);
        Controls.Add(body);
        UpdateButtons();
        Shown += async (_, _) => { _search.Focus(); await LoadAsync(); };
    }

    private ContextMenuStrip BuildMenu()
    {
        var menu = new ContextMenuStrip();
        var request = menu.Items.Add("Request sticker…", null, async (_, _) => await RequestStickerAsync());
        var edit = menu.Items.Add("Edit…", null, async (_, _) => await EditAsync());
        menu.Opening += (_, e) =>
        {
            if (Selected is null) { e.Cancel = true; return; }
            request.Enabled = _stickersAvailable && !_waiting.ContainsKey(Selected.JigId);
        };
        return menu;
    }

    private Jig? Selected => _list.SelectedItems.Count == 1 ? (Jig)_list.SelectedItems[0].Tag! : null;

    private void UpdateButtons()
    {
        _edit.Enabled = Selected is not null;
        _sticker.Enabled = _stickersAvailable && Selected is not null;
        _sticker.Text = Selected is { } j && _waiting.ContainsKey(j.JigId) ? "Sticker requested ✔" : "Request sticker";
    }

    private async Task LoadAsync(int? selectJigId = null)
    {
        try
        {
            var jigs = _api.JigsAsync();
            var waiting = LoadWaitingAsync();
            _jigs = await jigs;
            _waiting = await waiting;
            Fill(selectJigId ?? Selected?.JigId);
        }
        catch (SessionExpiredException ex)
        {
            Expire(ex);
        }
        catch (Exception ex)
        {
            _count.Text = "  Cannot load JIGs: " + ex.Message;
        }
    }

    /// Pending sticker requests by JIG. If the server can't answer (e.g. an older web app), the list still works.
    private async Task<Dictionary<int, StickerRequest>> LoadWaitingAsync()
    {
        try
        {
            var rows = await _api.StickerRequestsAsync("Pending");
            _stickersAvailable = true;
            return rows.GroupBy(r => r.JigId).ToDictionary(g => g.Key, g => g.First());
        }
        catch (SessionExpiredException) { throw; }
        catch (Exception ex)
        {
            _stickersAvailable = false;
            ShowMessage(false, "Sticker requests unavailable: " + ex.Message);
            return [];
        }
    }

    private IEnumerable<Jig> Matches()
    {
        var f = _search.Text.Trim();
        var qrId = f.StartsWith("TRCJIG|", StringComparison.OrdinalIgnoreCase) && int.TryParse(f[7..], out var id) ? id : (int?)null;
        return _jigs.Where(j => (!_onlyWaiting.Checked || _waiting.ContainsKey(j.JigId))
            && (f.Length == 0
                || j.JigId == qrId
                || j.ControlNo.Contains(f, StringComparison.OrdinalIgnoreCase)
                || j.Partcode.Contains(f, StringComparison.OrdinalIgnoreCase)
                || j.Partname.Contains(f, StringComparison.OrdinalIgnoreCase)));
    }

    private void Fill(int? selectJigId = null)
    {
        var shown = Matches().ToList();
        _list.BeginUpdate();
        _list.Items.Clear();
        foreach (var j in shown)
        {
            var sticker = _waiting.TryGetValue(j.JigId, out var r) ? $"Requested {r.RequestedAt:MMM d} · {r.Reason}" : "";
            var item = new ListViewItem([j.ControlNo, j.Partcode, j.Partname, j.Status ?? "-", sticker, j.Updatestamp?.ToString("yyyy-MM-dd HH:mm") ?? ""])
            {
                Tag = j,
                UseItemStyleForSubItems = false,
            };
            if (r is not null)
            {
                item.SubItems[4].ForeColor = Color.FromArgb(0xB2, 0x6B, 0x00);
                item.SubItems[4].Font = new Font(_list.Font, FontStyle.Bold);
            }
            _list.Items.Add(item);
            if (j.JigId == selectJigId)
            {
                item.Selected = true;
                item.EnsureVisible();
            }
        }
        _list.EndUpdate();
        _count.Text = $"  {shown.Count} of {_jigs.Count} JIGs in {_section}" + (_stickersAvailable ? $" · {_waiting.Count} waiting for a sticker" : "");
        UpdateButtons();
    }

    /// Enter in the search box (or a scanner's QR) selects the first match, ready for Request sticker.
    private void SelectFirstMatch()
    {
        if (_list.Items.Count == 0) return;
        _list.Items[0].Selected = true;
        _list.Items[0].EnsureVisible();
        _list.Focus();
    }

    private async Task RequestStickerAsync()
    {
        if (Selected is not { } jig) return;
        if (_waiting.TryGetValue(jig.JigId, out var open))
        {
            ShowMessage(true, $"{jig.ControlNo} already has a sticker request ({open.Reason}, {open.RequestedAt:MMM d}). The admins will print it.");
            return;
        }
        using var dlg = new StickerRequestDialog(_api, jig);
        var result = dlg.ShowDialog(this);
        if (result == DialogResult.Abort && dlg.Expired is not null)
        {
            Expire(dlg.Expired);
            return;
        }
        if (result != DialogResult.OK || dlg.Result is null) return;

        ShowMessage(true, dlg.Result.AlreadyPending
            ? $"{jig.ControlNo} already had a sticker request ({dlg.Result.Request.Reason}). The admins will print it."
            : $"Sticker requested for {jig.ControlNo}. {Lookups.StickerCallIt}");
        _waiting[jig.JigId] = dlg.Result.Request;
        Fill(jig.JigId);
    }

    private void ShowMessage(bool ok, string text)
    {
        _message.Visible = true;
        _message.Text = (ok ? "✔  " : "✖  ") + text;
        _message.BackColor = ok ? Theme.OkBack : Theme.ErrorBack;
        _message.ForeColor = ok ? Theme.OkText : Theme.ErrorText;
    }

    private Task EditAsync() => Selected is { } jig ? OpenEditorAsync(jig) : Task.CompletedTask;

    private async Task OpenEditorAsync(Jig? jig)
    {
        using var dlg = new JigEditForm(_api, _section, jig);
        var result = dlg.ShowDialog(this);
        if (result == DialogResult.Abort && dlg.Expired is not null)
        {
            Expire(dlg.Expired);
            return;
        }
        if (result != DialogResult.OK || dlg.Saved is null) return;

        if (jig is null)
            ShowMessage(true, $"JIG {dlg.Saved.ControlNo} added; its sticker was requested automatically. {Lookups.StickerCallIt}");
        await LoadAsync(dlg.Saved.JigId);
    }

    private void Expire(SessionExpiredException ex)
    {
        Expired = ex;
        Close();
    }
}
