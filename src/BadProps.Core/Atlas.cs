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
    /// <summary>Rows at both edges of a band that nothing points at, so that neighbours do not bleed in.</summary>
    private const int Guard = 3;
    private const float NormalStrength = 0.75f;

    private sealed record Painted(Image Color, Image Normal, Image Surface, Image Glow);
    private static readonly ConcurrentDictionary<(Band, Look), Lazy<Painted>> Done = new();
    private static readonly ConcurrentDictionary<(Era, Look), Atlas> Pages = new();

    private readonly Dictionary<int, int> _top = [];
    private readonly Lazy<Painted> _pictures;
    private readonly Look _look;

    public Atlas(IEnumerable<Band> bands, Look look = Look.Neat)
    {
        _look = PaintedAs(look);
        Bands = [.. bands.Distinct().OrderBy(b => b.Index)];
        int y = 0;
        foreach (var band in Bands) { _top[band.Index] = y; y += band.Rows; }
        Height = (int)BitOperations.RoundUpToPowerOf2((uint)Math.Max(y, 64));
        _pictures = new(Compose);
    }

    /// <summary>The atlas that all props of an era and look can share, whenever they were exported. Every look has the same band in the same place.</summary>
    public static Atlas For(Era era, Look look = Look.Neat) => Pages.GetOrAdd((era, PaintedAs(look)), k => new Atlas(Core.Bands.Page(k.Item1), k.Item2));

    /// <summary>Old things have the same textures, whatever their shape.</summary>
    public static Look PaintedAs(Look look) => look == Look.Neat ? Look.Neat : Look.Rustic;

    public IReadOnlyList<Band> Bands { get; }
    public int Height { get; }
    public int UsedRows => Bands.Sum(b => b.Rows);
    public bool Glows => Bands.Any(b => b.Glows);

    public Image Color => _pictures.Value.Color;
    public Image Normal => _pictures.Value.Normal;
    /// <summary>glTF's order: roughness in green, metal in blue. Red is not glTF's: white, and darker where wood has gone grey.</summary>
    public Image Surface => _pictures.Value.Surface;
    public Image Glow => _pictures.Value.Glow;

    /// <summary>From a place on a band to a place on the atlas.</summary>
    public Vector2 Map(int band, Vector2 uv)
    {
        int rows = Core.Bands.All[band].Rows;
        return new(uv.X, (_top[band] + Guard + Math.Clamp(uv.Y, 0, 1) * (rows - 2 * Guard)) / Height);
    }

    private Painted Compose()
    {
        var all = new Painted(new(Width, Height), new(Width, Height), new(Width, Height), new(Width, Height));
        for (int i = 0; i < Width * Height; i++) { all.Normal.Pixels[i * 4] = all.Normal.Pixels[i * 4 + 1] = 128; all.Normal.Pixels[i * 4 + 2] = 255; }
        foreach (var image in new[] { all.Color, all.Normal, all.Surface, all.Glow }) for (int i = 3; i < image.Pixels.Length; i += 4) image.Pixels[i] = 255;
        foreach (var band in Bands)
        {
            var one = Done.GetOrAdd((band, band.Old is null ? Look.Neat : _look), k => new(() => Paint(k.Item1, k.Item2))).Value;
            all.Color.Paste(one.Color, _top[band.Index]);
            all.Normal.Paste(one.Normal, _top[band.Index]);
            all.Surface.Paste(one.Surface, _top[band.Index]);
            all.Glow.Paste(one.Glow, _top[band.Index]);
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
            float v = Math.Clamp((y + 0.5f - Guard) / (rows - 2 * Guard), 0, 0.9999f);
            for (int x = 0; x < Width; x++)
            {
                var t = paint((x + 0.5f) / Width, v);
                heights[y * Width + x] = t.Height;
                picture.Color.Set(x, y, t.Color);
                picture.Surface.Set(x, y, new Vector3(1 - t.Grey, t.Rough, t.Metal));
                picture.Glow.Set(x, y, t.Glow);
            }
        });
        float perColumn = band.Length * 1000 / Width * 2, perRow = band.Width * 1000 / (rows - 2 * Guard) * 2;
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
