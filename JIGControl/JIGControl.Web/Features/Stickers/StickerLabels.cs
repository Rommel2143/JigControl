using System.Text;
using Dapper;
using JIGControl.Web.Common;
using QRCoder;

namespace JIGControl.Web.Features.Stickers;

/// One printed JIG sticker: QR "TRCJIG|&lt;jig_id&gt;" + control no, part code, part name
/// (the same content PrintLabel's JIG sticker used).
public sealed record StickerLabel(int JigId, string ControlNo, string Partcode, string Partname, QrSvg Qr)
{
    public string QrText => $"TRCJIG|{JigId}";
}

/// QR code as an SVG path in module units (viewBox 0 0 Size Size), drawn with crispEdges so each module stays
/// a sharp square when the browser rasterizes it for the label printer.
public sealed record QrSvg(int Size, string Path)
{
    /// Error correction Q (as PrintLabel used); QRCoder's 4-module quiet zone is trimmed to 2, which is plenty on
    /// a white label and lets the code itself be bigger.
    public static QrSvg Create(string text)
    {
        const int quietKept = 2;
        using var gen = new QRCodeGenerator();
        using var data = gen.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
        var matrix = data.ModuleMatrix;
        var skip = 4 - quietKept;
        var size = matrix.Count - 2 * skip;
        var d = new StringBuilder();
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                if (!matrix[y + skip][x + skip]) continue;
                // Merge runs of dark modules in a row into one rectangle.
                var run = 1;
                while (x + run < size && matrix[y + skip][x + run + skip]) run++;
                d.Append($"M{x} {y}h{run}v1h-{run}z");
                x += run - 1;
            }
        }
        return new QrSvg(size, d.ToString());
    }
}

public sealed class StickerLabelsHandler(IDbConnectionFactory db)
{
    /// Labels for the given JIGs, in the order asked for (unknown ids are skipped).
    public async Task<List<StickerLabel>> Handle(IReadOnlyCollection<int> jigIds, CancellationToken ct = default)
    {
        if (jigIds.Count == 0) return [];
        using var con = await db.OpenAsync(ct);
        var rows = (await con.QueryAsync<(int JigId, string ControlNo, string Partcode, string Partname)>(
            "SELECT jig_id, control_no, partcode, partname FROM jig_masterlist WHERE jig_id IN @jigIds",
            new { jigIds })).ToDictionary(r => r.JigId);
        return jigIds.Where(rows.ContainsKey).Select(id =>
        {
            var r = rows[id];
            return new StickerLabel(r.JigId, r.ControlNo ?? "", r.Partcode ?? "", r.Partname ?? "", QrSvg.Create($"TRCJIG|{r.JigId}"));
        }).ToList();
    }
}
