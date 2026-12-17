namespace JIGControl.Scanner.Forms;

/// JIGs of the station's section not yet scanned this month, so the operator knows what to look for.
public sealed class MissingForm : Form
{
    public MissingForm(string section, DateTime month, List<MissingRow> rows)
    {
        Text = $"Missing JIGs · {section} · {month:MMMM yyyy}";
        Font = Theme.Base;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(960, 640);
        MinimizeBox = false;
        BackColor = Theme.Page;

        var search = new InputBox();
        search.Box.PlaceholderText = "Filter by control no, part code or part name";
        search.Box.Font = new Font("Segoe UI", 11f);
        var list = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true };
        list.Columns.Add("Control No", 160);
        list.Columns.Add("Part Code", 150);
        list.Columns.Add("Part Name", 300);
        list.Columns.Add("JIG Status", 120);
        list.Columns.Add("Last scanned", 130);
        Theme.RoomyRows(list);
        var count = new Label { Dock = DockStyle.Bottom, Height = 30, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.Muted };

        void Fill()
        {
            var f = search.Box.Text.Trim();
            var shown = rows.Where(r => f.Length == 0
                || r.ControlNo.Contains(f, StringComparison.OrdinalIgnoreCase)
                || r.Partcode.Contains(f, StringComparison.OrdinalIgnoreCase)
                || r.Partname.Contains(f, StringComparison.OrdinalIgnoreCase)).ToList();
            list.BeginUpdate();
            list.Items.Clear();
            foreach (var r in shown)
            {
                var item = new ListViewItem([r.ControlNo, r.Partcode, r.Partname, r.Status ?? "-", r.LastScanned?.ToString("yyyy-MM-dd") ?? "Never"])
                {
                    UseItemStyleForSubItems = false,
                };
                item.SubItems[0].Font = new Font(list.Font, FontStyle.Bold);
                if (r.LastScanned is null)
                {
                    item.SubItems[4].ForeColor = Theme.ErrorText;
                    item.SubItems[4].Font = new Font(list.Font, FontStyle.Bold);
                }
                list.Items.Add(item);
            }
            list.EndUpdate();
            count.Text = $"  {shown.Count} of {rows.Count} missing";
        }

        search.Box.TextChanged += (_, _) => Fill();
        var listCard = new Card { Dock = DockStyle.Fill, Padding = new Padding(8) };
        listCard.Controls.Add(list);
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18, 14, 18, 10), BackColor = Theme.Page };
        body.Controls.Add(listCard);
        body.Controls.Add(Theme.Gap(10));
        body.Controls.Add(search);
        body.Controls.Add(count);
        Controls.Add(body);
        Controls.Add(Theme.DialogHeader(
            rows.Count == 0 ? "Nothing missing" : $"{rows.Count} JIG{(rows.Count == 1 ? "" : "s")} still missing",
            $"{section} · not scanned yet in {month:MMMM yyyy}"));
        Shown += (_, _) => search.Box.Focus();
        Fill();
    }
}
