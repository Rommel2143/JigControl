namespace JIGControl.Scanner.Forms;

/// The station section's JIG master list: add and edit JIGs, and request new QR stickers.
/// Tick several rows and press "Request stickers" to ask for all of them at once (one reason for all).
/// The Sticker column shows JIGs already waiting for a print (new JIGs get a request automatically, so they show here).
/// The search box also takes a scanned QR (TRCJIG|id) and jumps to that JIG.
public sealed class JigsForm : Form
{
    private readonly ScannerApi _api;
    private readonly string _section;
    private readonly InputBox _search = new();
    private readonly CheckBox _onlyWaiting = new() { Text = "Waiting for sticker only", AutoSize = true, Margin = new Padding(16, 12, 0, 0) };
    private readonly CheckBox _tickAll = new() { Text = "Tick all shown", AutoSize = true, Margin = new Padding(16, 12, 0, 0) };
    private readonly ListView _list = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = false, CheckBoxes = true };
    private readonly Label _count = new() { Dock = DockStyle.Bottom, Height = 30, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.Muted };
    private readonly Label _message = new() { Dock = DockStyle.Bottom, Height = 40, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), Visible = false, Font = Theme.Strong };
    private readonly Button _edit = Theme.SecondaryButton("Edit");
    private readonly Button _sticker = Theme.PrimaryButton("Request sticker");
    private readonly HashSet<int> _ticked = [];
    private List<Jig> _jigs = [];
    private Dictionary<int, StickerRequest> _waiting = [];
    private bool _stickersAvailable = true;
    private bool _filling;

    /// Set when the token expired; the caller returns to the login screen.
    public SessionExpiredException? Expired { get; private set; }

    public JigsForm(ScannerApi api, string section)
    {
        _api = api;
        _section = section;
        Text = $"JIG Master List · {section}";
        Font = Theme.Base;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1180, 720);
        MinimumSize = new Size(960, 520);
        MinimizeBox = false;
        BackColor = Theme.Page;

        _list.Columns.Add("Control No", 170);
        _list.Columns.Add("Part Code", 140);
        _list.Columns.Add("Part Name", 290);
        _list.Columns.Add("Status", 120);
        _list.Columns.Add("Sticker", 230);
        _list.Columns.Add("Updated", 130);
        Theme.RoomyRows(_list);
        _list.DoubleClick += async (_, _) => await EditAsync();
        _list.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) await EditAsync(); };
        _list.SelectedIndexChanged += (_, _) => UpdateButtons();
        _list.ItemCheck += (_, e) =>
        {
            if (_filling || e.NewValue != CheckState.Checked) return;
            var jig = (Jig)_list.Items[e.Index].Tag!;
            if (_waiting.TryGetValue(jig.JigId, out var open))
            {
                e.NewValue = CheckState.Unchecked;
                ShowMessage(true, $"{jig.ControlNo} is already waiting for a sticker ({open.Reason}, {open.RequestedAt:MMM d}).");
            }
        };
        _list.ItemChecked += (_, e) =>
        {
            if (_filling) return;
            var id = ((Jig)e.Item.Tag!).JigId;
            if (e.Item.Checked) _ticked.Add(id); else _ticked.Remove(id);
            UpdateButtons();
        };
        _list.ContextMenuStrip = BuildMenu();

        _search.Box.PlaceholderText = "Search control no, part code or name, or scan the JIG's QR";
        _search.Box.Font = new Font("Segoe UI", 11f);
        _search.Dock = DockStyle.Fill;
        _search.Box.TextChanged += (_, _) => Fill();
        _search.Box.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            SelectFirstMatch();
        };
        _onlyWaiting.CheckedChanged += (_, _) => Fill();
        _tickAll.CheckedChanged += (_, _) =>
        {
            if (_filling) return;
            foreach (var j in Matches().Where(j => !_waiting.ContainsKey(j.JigId)))
                if (_tickAll.Checked) _ticked.Add(j.JigId); else _ticked.Remove(j.JigId);
            Fill(Selected?.JigId);
        };

        var add = Theme.PrimaryButton("+  New JIG");
        add.Width = 130;
        add.Click += async (_, _) => await OpenEditorAsync(null);
        _edit.Click += async (_, _) => await EditAsync();
        _sticker.Width = 210;
        _sticker.Click += async (_, _) => await RequestStickersAsync();
        var refresh = Theme.SecondaryButton("↻  Refresh");
        refresh.Click += async (_, _) => await LoadAsync();

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false, Padding = new Padding(12, 0, 0, 0), BackColor = Theme.Page };
        foreach (var b in new Control[] { _sticker, add, _edit, refresh }) b.Margin = new Padding(8, 2, 0, 2);
        buttons.Controls.AddRange([_sticker, add, _edit, refresh]);
        var searchRow = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Theme.Page };
        searchRow.Controls.Add(_search);
        searchRow.Controls.Add(buttons);
        var filters = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false, BackColor = Theme.Page };
        filters.Controls.Add(new Label { Text = "Tick JIGs to request several stickers at once.", AutoSize = true, ForeColor = Theme.Muted, Margin = new Padding(0, 12, 0, 0) });
        filters.Controls.Add(_tickAll);
        filters.Controls.Add(_onlyWaiting);

        var listCard = new Card { Dock = DockStyle.Fill, Padding = new Padding(8) };
        listCard.Controls.Add(_list);

        // Docked Top controls stack in reverse order of adding.
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18, 14, 18, 10), BackColor = Theme.Page };
        body.Controls.Add(listCard);
        body.Controls.Add(Theme.Gap(6));
        body.Controls.Add(filters);
        body.Controls.Add(searchRow);
        body.Controls.Add(_message);
        body.Controls.Add(_count);
        Controls.Add(body);
        Controls.Add(Theme.DialogHeader("JIG Master List", $"{section} · add or edit JIGs and request new QR stickers"));
        UpdateButtons();
        Shown += async (_, _) => { _search.Box.Focus(); await LoadAsync(); };
    }

    private ContextMenuStrip BuildMenu()
    {
        var menu = new ContextMenuStrip();
        var request = menu.Items.Add("Request sticker…", null, async (_, _) => await RequestStickersAsync(single: true));
        var edit = menu.Items.Add("Edit…", null, async (_, _) => await EditAsync());
        menu.Opening += (_, e) =>
        {
            if (Selected is null) { e.Cancel = true; return; }
            request.Enabled = _stickersAvailable && !_waiting.ContainsKey(Selected.JigId);
        };
        return menu;
    }

    private Jig? Selected => _list.SelectedItems.Count == 1 ? (Jig)_list.SelectedItems[0].Tag! : null;

    /// Ticked JIGs that can still get a request (in list order).
    private List<Jig> Ticked => _jigs.Where(j => _ticked.Contains(j.JigId) && !_waiting.ContainsKey(j.JigId)).ToList();

    private void UpdateButtons()
    {
        _edit.Enabled = Selected is not null;
        var ticked = Ticked.Count;
        if (ticked > 0)
        {
            _sticker.Enabled = _stickersAvailable;
            _sticker.Text = $"Request {ticked} sticker{(ticked == 1 ? "" : "s")}";
        }
        else
        {
            _sticker.Enabled = _stickersAvailable && Selected is { } s && !_waiting.ContainsKey(s.JigId);
            _sticker.Text = Selected is { } j && _waiting.ContainsKey(j.JigId) ? "Sticker requested ✔" : "Request sticker";
        }
        UpdateCount();
    }

    private async Task LoadAsync(int? selectJigId = null)
    {
        try
        {
            var jigs = _api.JigsAsync();
            var waiting = LoadWaitingAsync();
            _jigs = await jigs;
            _waiting = await waiting;
            _ticked.RemoveWhere(id => _waiting.ContainsKey(id) || _jigs.All(j => j.JigId != id));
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
        var f = _search.Box.Text.Trim();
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
        _filling = true;
        _list.BeginUpdate();
        _list.Items.Clear();
        foreach (var j in shown)
        {
            var sticker = _waiting.TryGetValue(j.JigId, out var r) ? $"Requested {r.RequestedAt:MMM d} · {r.Reason}" : "";
            var item = new ListViewItem([j.ControlNo, j.Partcode, j.Partname, j.Status ?? "-", sticker, j.Updatestamp?.ToString("yyyy-MM-dd HH:mm") ?? ""])
            {
                Tag = j,
                UseItemStyleForSubItems = false,
                Checked = _ticked.Contains(j.JigId),
            };
            item.SubItems[0].Font = new Font(_list.Font, FontStyle.Bold);
            if (r is not null)
            {
                item.SubItems[4].ForeColor = Theme.WarnText;
                item.SubItems[4].Font = new Font(_list.Font, FontStyle.Bold);
                item.ForeColor = Theme.Muted;
            }
            _list.Items.Add(item);
            if (j.JigId == selectJigId)
            {
                item.Selected = true;
                item.EnsureVisible();
            }
        }
        _list.EndUpdate();
        var tickable = shown.Where(j => !_waiting.ContainsKey(j.JigId)).ToList();
        _tickAll.Checked = tickable.Count > 0 && tickable.All(j => _ticked.Contains(j.JigId));
        _filling = false;
        UpdateButtons();
    }

    private void UpdateCount()
    {
        var shown = _list.Items.Count;
        var ticked = Ticked.Count;
        _count.Text = $"  {shown} of {_jigs.Count} JIGs in {_section}"
            + (_stickersAvailable ? $" · {_waiting.Count} waiting for a sticker" : "")
            + (ticked > 0 ? $" · {ticked} ticked" : "");
    }

    /// Enter in the search box (or a scanner's QR) selects the first match, ready for Request sticker.
    private void SelectFirstMatch()
    {
        if (_list.Items.Count == 0) return;
        _list.Items[0].Selected = true;
        _list.Items[0].EnsureVisible();
        _list.Focus();
    }

    /// Ticked JIGs if any, otherwise the selected one (single = always the selected one, from the right-click menu).
    private async Task RequestStickersAsync(bool single = false)
    {
        var jigs = single ? new List<Jig>() : Ticked;
        if (jigs.Count == 0)
        {
            if (Selected is not { } jig) return;
            if (_waiting.TryGetValue(jig.JigId, out var open))
            {
                ShowMessage(true, $"{jig.ControlNo} already has a sticker request ({open.Reason}, {open.RequestedAt:MMM d}). The admins will print it.");
                return;
            }
            jigs = [jig];
        }

        using var dlg = new StickerRequestDialog(_api, jigs);
        var result = dlg.ShowDialog(this);
        if (result == DialogResult.Abort && dlg.Expired is not null)
        {
            Expire(dlg.Expired);
            return;
        }
        if (result != DialogResult.OK) return;

        foreach (var (jig, r) in dlg.Results)
        {
            _waiting[jig.JigId] = r.Request;
            _ticked.Remove(jig.JigId);
        }
        var sent = dlg.Results.Count(r => !r.Result.AlreadyPending);
        var already = dlg.Results.Count - sent;
        var text = jigs.Count == 1 && dlg.Results.Count == 1
            ? (already == 1 ? $"{jigs[0].ControlNo} already had a sticker request. The admins will print it." : $"Sticker requested for {jigs[0].ControlNo}.")
            : $"{sent} sticker request{(sent == 1 ? "" : "s")} sent" + (already > 0 ? $", {already} already waiting" : "") + ".";
        if (dlg.Failed.Count > 0)
            ShowMessage(false, $"{text} Not sent: {string.Join(", ", dlg.Failed.Select(f => f.Jig.ControlNo))} ({dlg.Failed[0].Error})");
        else
            ShowMessage(true, $"{text} {Lookups.StickerCallIt}");
        Fill(Selected?.JigId);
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
            ShowMessage(true, $"JIG {dlg.Saved.ControlNo} added and its sticker requested automatically. {Lookups.StickerCallIt}");
        await LoadAsync(dlg.Saved.JigId);
    }

    private void Expire(SessionExpiredException ex)
    {
        Expired = ex;
        Close();
    }
}
