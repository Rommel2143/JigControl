namespace JIGControl.Scanner.Forms;

/// The station section's JIG master list: add new JIGs and edit existing ones (double-click or Edit).
public sealed class JigsForm : Form
{
    private readonly ScannerApi _api;
    private readonly string _section;
    private readonly TextBox _search = new() { Dock = DockStyle.Fill, PlaceholderText = "Filter by control no, part code or part name", Font = new Font("Segoe UI", 11f) };
    private readonly ListView _list = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = false };
    private readonly Label _count = new() { Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.Muted };
    private List<Jig> _jigs = [];

    /// Set when the token expired; the caller returns to the login screen.
    public SessionExpiredException? Expired { get; private set; }

    public JigsForm(ScannerApi api, string section)
    {
        _api = api;
        _section = section;
        Text = $"JIG Master List · {section}";
        Font = Theme.Base;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(960, 640);
        MinimizeBox = false;

        _list.Columns.Add("Control No", 150);
        _list.Columns.Add("Part Code", 150);
        _list.Columns.Add("Part Name", 300);
        _list.Columns.Add("Status", 130);
        _list.Columns.Add("Updated", 140);
        _list.DoubleClick += async (_, _) => await EditAsync();
        _list.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) await EditAsync(); };
        _search.TextChanged += (_, _) => Fill();

        var add = Theme.PrimaryButton("+ New JIG");
        add.Width = 130;
        add.Click += async (_, _) => await OpenEditorAsync(null);
        var edit = Theme.FlatButton("Edit", Theme.Brand);
        edit.Click += async (_, _) => await EditAsync();
        var refresh = Theme.FlatButton("Refresh", Theme.Muted);
        refresh.Click += async (_, _) => await LoadAsync();

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false, Padding = new Padding(8, 0, 0, 0) };
        buttons.Controls.AddRange([add, edit, refresh]);
        var top = new Panel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(0, 0, 0, 6) };
        top.Controls.Add(_search);
        top.Controls.Add(buttons);

        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        body.Controls.Add(_list);
        body.Controls.Add(top);
        body.Controls.Add(_count);
        Controls.Add(body);
        Shown += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            _jigs = await _api.JigsAsync();
            Fill();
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

    private void Fill(int? selectJigId = null)
    {
        var f = _search.Text.Trim();
        var shown = _jigs.Where(j => f.Length == 0
            || j.ControlNo.Contains(f, StringComparison.OrdinalIgnoreCase)
            || j.Partcode.Contains(f, StringComparison.OrdinalIgnoreCase)
            || j.Partname.Contains(f, StringComparison.OrdinalIgnoreCase)).ToList();
        _list.BeginUpdate();
        _list.Items.Clear();
        foreach (var j in shown)
        {
            var item = new ListViewItem([j.ControlNo, j.Partcode, j.Partname, j.Status ?? "-", j.Updatestamp?.ToString("yyyy-MM-dd HH:mm") ?? ""]) { Tag = j };
            _list.Items.Add(item);
            if (j.JigId == selectJigId)
            {
                item.Selected = true;
                item.EnsureVisible();
            }
        }
        _list.EndUpdate();
        _count.Text = $"  {shown.Count} of {_jigs.Count} JIGs in {_section}";
    }

    private Task EditAsync() =>
        _list.SelectedItems.Count == 1 ? OpenEditorAsync((Jig)_list.SelectedItems[0].Tag!) : Task.CompletedTask;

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
            MessageBox.Show(this, $"JIG {dlg.Saved.ControlNo} added.\n\nQR code: {dlg.Saved.QrCode}", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        await LoadAsync();
        Fill(dlg.Saved.JigId);
    }

    private void Expire(SessionExpiredException ex)
    {
        Expired = ex;
        Close();
    }
}
