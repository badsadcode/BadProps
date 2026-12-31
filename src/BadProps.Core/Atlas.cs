using System.Collections.Concurrent;
using System.Numerics;

namespace BadProps.Core;

/// <summary>
/// Bands on top of each other in one texture. A prop on its own carries only the bands it uses; props that should share
/// a material use the same atlas, either one made for their set or the page of their era.
/// </summary>
public sealed class Atlas
{
    public const int Width = 1024;
    private const float NormalStrength = 0.75f;

    private sealed record Painted(Image Color, Image Normal, Image Surface, Image Glow);
    private static readonly ConcurrentDictionary<(Band, Look), Lazy<Painted>> Done = new();
    private static readonly ConcurrentDictionary<(Era, Look), Atlas> Pages = new();

    private readonly Dictionary<int, int> _top = [];
    private readonly Lazy<Painted> _pictures;
    private readonly Look _look;
    private readonly int _gutter;

    /// <param name="gutter">Rows above and below every band that repeat its edge, so that small versions of the texture do not mix neighbours. With one, the bands stay in the order they are given in.</param>
    public Atlas(IEnumerable<Band> bands, Look look = Look.Neat, int gutter = 0)
    {
        _look = PaintedAs(look);
        _gutter = gutter;
        Bands = gutter > 0 ? [.. bands.Distinct()] : [.. bands.Distinct().OrderBy(b => b.Index)];
        int y = 0;
        foreach (var band in Bands) { _top[band.Index] = y + gutter; y += band.Rows + gutter * 2; }
        Height = (int)BitOperations.RoundUpToPowerOf2((uint)Math.Max(y, 64));
        _pictures = new(Compose);
    }

    /// <summary>The atlas that all props of an era and look can share, whenever they were exported. Every look has the same band in the same place.</summary>
    public static Atlas For(Era era, Look look = Look.Neat) => Pages.GetOrAdd((era, PaintedAs(look)), k => Of(k.Item1, Core.Bands.Page(k.Item1), k.Item2));

    /// <summary>For some bands of an era. The pages of the older eras are full and in use, so only the one for sci-fi has gutters.</summary>
    public static Atlas Of(Era era, IReadOnlyList<Band> used, Look look) => era == Era.SciFi ? new(Core.Bands.Page(era).Where(used.Contains), look, 16) : new(used, look);

    /// <summary>Old things have the same textures, whatever their shape.</summary>
    public static Look PaintedAs(Look look) => look == Look.Neat ? Look.Neat : Look.Rustic;

    public IReadOnlyList<Band> Bands { get; }
    public int Height { get; }
    public int UsedRows => Bands.Sum(b => b.Rows + _gutter * 2);
    public bool Glows => Bands.Any(b => b.Glows);

    public Image Color => _pictures.Value.Color;
    public Image Normal => _pictures.Value.Normal;
    /// <summary>glTF's order: roughness in green, metal in blue. Red is not glTF's: white, and darker where wood has gone grey.</summary>
    public Image Surface => _pictures.Value.Surface;
    public Image Glow => _pictures.Value.Glow;

    /// <summary>From a place on a band to a place on the atlas.</summary>
    public Vector2 Map(int band, Vector2 uv)
    {
        var b = Core.Bands.All[band];
        return new(uv.X, (_top[band] + b.Guard + Math.Clamp(uv.Y, 0, 1) * (b.Rows - 2 * b.Guard)) / Height);
    }

    private Painted Compose()
    {
        var all = new Painted(new(Width, Height), new(Width, Height), new(Width, Height), new(Width, Height));
        for (int i = 0; i < Width * Height; i++) { all.Normal.Pixels[i * 4] = all.Normal.Pixels[i * 4 + 1] = 128; all.Normal.Pixels[i * 4 + 2] = 255; }
        foreach (var image in new[] { all.Color, all.Normal, all.Surface, all.Glow }) for (int i = 3; i < image.Pixels.Length; i += 4) image.Pixels[i] = 255;
        foreach (var band in Bands)
        {
            var one = Done.GetOrAdd((band, band.Old is null ? Look.Neat : _look), k => new(() => Paint(k.Item1, k.Item2))).Value;
            foreach (var (page, strip) in new[] { (all.Color, one.Color), (all.Normal, one.Normal), (all.Surface, one.Surface), (all.Glow, one.Glow) })
            {
                int top = _top[band.Index], row = Width * 4, last = (band.Rows - 1) * row;
                page.Paste(strip, top);
                for (int i = 1; i <= _gutter; i++)
                {
                    Array.Copy(strip.Pixels, 0, page.Pixels, (top - i) * row, row);
                    Array.Copy(strip.Pixels, last, page.Pixels, (top + band.Rows - 1 + i) * row, row);
                }
            }
        }
        return all;
    }

    private static Painted Paint(Band band, Look look)
    {
        var paint = look == Look.Rustic && band.Old is { } old ? old : band.Paint;
        int rows = band.Rows;
        var picture = new Painted(new(Width, rows), new(Width, rows), new(Width, rows), new(Width, rows));
        var heights = new float[Width * rows];
        Parallel.For(0, rows, new ParallelOptions { MaxDegreeOfParallelism = 4 }, y =>
        {
            float v = (y + 0.5f - band.Guard) / (rows - 2 * band.Guard);
            v = band.Holes ? v - MathF.Floor(v) : Math.Clamp(v, 0, 0.9999f);
            for (int x = 0; x < Width; x++)
            {
                var t = paint((x + 0.5f) / Width, v);
                heights[y * Width + x] = t.Height;
                picture.Color.Set(x, y, t.Color, t.Solid);
                picture.Surface.Set(x, y, new Vector3(1 - t.Grey, t.Rough, t.Metal));
                picture.Glow.Set(x, y, t.Glow);
            }
        });
        float perColumn = band.Length * 1000 / Width * 2, perRow = band.Width * 1000 / (rows - 2 * band.Guard) * 2;
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < Width; x++)
            {
                float H(int dx, int dy) => heights[Math.Clamp(y + dy, 0, rows - 1) * Width + (x + dx + Width) % Width];
                // glTF wants green to point up the picture, against V.
                var n = Vector3.Normalize(new Vector3((H(-1, 0) - H(1, 0)) / perColumn * NormalStrength, (H(0, 1) - H(0, -1)) / perRow * NormalStrength, 1));
                picture.Normal.Set(x, y, n * 0.5f + new Vector3(0.5f));
            }
        return picture;
    }
}
