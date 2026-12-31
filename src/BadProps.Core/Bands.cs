using System.Numerics;
using static BadProps.Core.Geo;

namespace BadProps.Core;

/// <summary>What a point of a texture looks like.</summary>
/// <param name="Color">sRGB. Bands that get a tint are painted light, because a tint can only darken.</param>
/// <param name="Height">In millimetres. Only the slope matters.</param>
/// <param name="Glow">Light of its own.</param>
/// <param name="Solid">Below 0.5 there is a hole, in bands that have holes.</param>
/// <param name="Grey">How much of its colour old wood has lost, from 0 to 1. It is in the colour already; games that colour the wood themselves need the number.</param>
public readonly record struct Texel(Vector3 Color, float Height, float Rough = 0.8f, float Metal = 0, Vector3 Glow = default, float Grey = 0, float Solid = 1);

/// <summary>
/// One strip of the texture: as wide as the whole atlas, so it repeats along U without an end. A new material is a new row in <see cref="Bands"/>.
/// </summary>
/// <param name="Rows">Height in pixels. The atlas is <see cref="Atlas.Width"/> pixels wide.</param>
/// <param name="Length">Metres until it repeats along U.</param>
/// <param name="Width">Metres from its upper to its lower edge.</param>
/// <param name="Planks">How many boards or tiles lie side by side in it; 0 if it has none.</param>
/// <param name="Whole">A picture rather than a material: whatever wears it gets all of it, from edge to edge.</param>
/// <param name="Paint">Takes U and V from 0 to 1.</param>
public sealed record Band(string Name, int Rows, float Length, float Width, Func<float, float, Texel> Paint, int Planks = 0, bool Glows = false, bool Whole = false)
{
    public int Index { get; internal set; }
    /// <summary>One can see through it in places. Faces with it get a second material, which cuts them out.</summary>
    public bool Holes { get; init; }
    /// <summary>Rows at both edges that nothing points at, so that neighbours do not bleed in. One with holes needs more, as a neighbour would show there, and its pattern carries on in them.</summary>
    public int Guard { get; init; } = 3;
    /// <summary>How much of the shade in corners it takes. Less for bands on wide walls, which only have vertices in their corners: the shade there would lie on the whole wall.</summary>
    public float Shade { get; init; } = 1;
    /// <summary>The same surface after a hard life, for <see cref="Look.Rustic"/>. Nothing if it does not age.</summary>
    public Func<float, float, Texel>? Old { get; init; }

    private readonly Lazy<Vector3> _average = new(() =>
    {
        const int across = 96, down = 16;
        var sum = Vector3.Zero;
        for (int y = 0; y < down; y++) for (int x = 0; x < across; x++) sum += VillageStyle.Linear(Vector3.Clamp(Paint((x + 0.5f) / across, (y + 0.5f) / down).Color, Vector3.Zero, Vector3.One));
        return sum / (across * down);
    });
    /// <summary>Its colour as a whole, linear.</summary>
    internal Vector3 Average => _average.Value;
}

/// <summary>Every surface there is.</summary>
public static partial class Bands
{
    public static readonly Band
        Wood = new("wood", 128, 1.6f, 0.2f, (u, v) => Timber(u, v, 0.2f, 1)) { Old = PaintOldWood },
        Boards = new("boards", 320, 1.6f, 0.8f, PaintBoards, 8) { Old = PaintOldBoards },
        EndGrain = new("end_grain", 64, 0.8f, 0.1f, PaintEndGrain) { Old = PaintOldEndGrain },
        Iron = new("iron", 64, 0.8f, 0.08f, PaintIron) { Old = PaintOldIron },
        Metal = new("metal", 32, 0.8f, 0.05f, PaintMetal) { Old = PaintOldMetal },
        Stone = new("stone", 128, 1.6f, 0.24f, PaintStone),
        Rubble = new("rubble", 160, 1.6f, 0.6f, PaintRubble),
        Brick = new("brick", 160, 1.6f, 0.5f, PaintBrick, 7),
        Plaster = new("plaster", 96, 1.6f, 0.4f, PaintPlaster),
        Tiles = new("tiles", 64, 1.6f, 0.2f, PaintTiles, 1, false, true),
        Glaze = new("glaze", 64, 0.8f, 0.16f, PaintGlaze),
        Clay = new("clay", 64, 0.8f, 0.16f, PaintClay),
        Cloth = new("cloth", 96, 0.8f, 0.2f, PaintCloth) { Old = Stained(PaintCloth, 295) },
        Burlap = new("burlap", 64, 0.8f, 0.2f, PaintBurlap) { Old = Stained(PaintBurlap, 296) },
        Leather = new("leather", 64, 0.8f, 0.1f, PaintLeather) { Old = PaintOldLeather },
        Wax = new("wax", 32, 0.8f, 0.1f, (u, v) => { float n = Noise.Fractal(u * 12, v * 3, 12, 71); return new(new Vector3(0.95f, 0.91f, 0.80f) * (0.92f + n * 0.12f), n * 0.4f, 0.45f); }),
        Rope = new("rope", 32, 0.4f, 0.03f, PaintRope),
        Glass = new("glass", 32, 0.8f, 0.1f, PaintGlass),
        Soot = new("soot", 64, 0.8f, 0.2f, PaintSoot),
        Flame = new("flame", 64, 0.8f, 0.1f, PaintFlame, 0, true, true),
        Embers = new("embers", 64, 0.8f, 0.16f, PaintEmbers, 0, true),
        Pane = new("pane", 32, 0.4f, 0.1f, PaintPane, 0, true, true),
        Arcane = new("arcane", 64, 0.8f, 0.2f, PaintArcane, 0, true),
        Net = new("net", 32, 0.8f, 0.06f, PaintNet),
        Hay = new("hay", 64, 0.8f, 0.16f, PaintHay),
        Panel = new("panel", 128, 1.6f, 0.4f, PaintPanel),
        Plastic = new("plastic", 32, 0.8f, 0.1f, PaintPlastic) { Old = PaintOldPlastic },
        Screen = new("screen", 32, 0.4f, 0.1f, PaintScreen, 0, true, true),
        Bulb = new("bulb", 16, 0.4f, 0.1f, (_, _) => new(new Vector3(1, 0.93f, 0.78f), 0, 0.4f, 0, new Vector3(1, 0.86f, 0.62f)), 0, true),
        Paint = new("paint", 128, 1.6f, 0.4f, (u, v) => Painted(u, v, 0.4f, 0)) { Old = (u, v) => Painted(u, v, 0.4f, 1) },
        Rust = new("rust", 64, 0.8f, 0.16f, PaintRust),
        Corrugated = new("corrugated", 192, 1.6f, 1.2f, (u, v) => PaintCorrugated(u, v, 0)) { Old = (u, v) => PaintCorrugated(u, v, 1), Shade = 0.25f },
        Concrete = new("concrete", 128, 1.6f, 0.4f, PaintConcrete),
        ChainLink = new("chain_link", 128, 1.6f, 0.30f, PaintChainLink) { Holes = true, Guard = 16 },
        Blank = new("blank", 64, 0.8f, 0.4f, PaintBlank, 0, false, true) { Shade = 0.25f },
        Stripes = new("stripes", 32, 1.6f, 0.2f, PaintStripes, 0, false, true),
        Grille = new("grille", 32, 0.8f, 0.2f, PaintGrille, 0, false, true),
        Goods = new("goods", 64, 3.2f, 0.2f, PaintGoods, 0, false, true),
        Camo = new("camo", 64, 16, 0.75f, PaintCamo) { Holes = true, Guard = 8 },
        Signal = new("signal", 16, 0.8f, 0.1f, PaintSignal, 0, true, true),
        Plate = new("plate", 256, 1.6f, 0.8f, (u, v) => PaintPlate(u, v, 0)) { Old = (u, v) => PaintPlate(u, v, 1) },
        Deck = new("deck", 128, 1.6f, 0.4f, (u, v) => PaintDeck(u, v, 0)) { Old = (u, v) => PaintDeck(u, v, 1) },
        Hazard = new("hazard", 32, 1.6f, 0.2f, (u, v) => PaintHazard(u, v, 0), 0, false, true) { Old = (u, v) => PaintHazard(u, v, 1) };

    /// <summary>In the order of the atlas. New bands go to the end of their page, so that older exports keep fitting.</summary>
    public static IReadOnlyList<Band> All { get; } = Number(
        Wood, Boards, EndGrain, Iron, Metal, Stone, Rubble, Brick, Plaster, Tiles, Glaze, Clay, Cloth, Burlap, Leather, Wax, Rope, Glass, Soot, Flame, Embers, Pane, Arcane,
        Panel, Plastic, Screen, Bulb, Net, Hay, Paint, Rust, Corrugated, Concrete, ChainLink, Blank, Stripes, Grille, Goods, Camo, Signal, Plate, Deck, Hazard);

    private static readonly Band[] Workshop = [Panel, Plastic, Screen, Bulb, Paint, Rust, Corrugated, Concrete, ChainLink, Blank, Stripes, Grille, Goods, Camo, Signal];
    private static readonly Band[] Space = [Plate, Deck, Hazard];

    /// <summary>The bands a whole era shares. Three pages, because one would grow too high: hand-made things, factory-made ones, and those from space.</summary>
    public static IReadOnlyList<Band> Page(Era era) => era is Era.Medieval or Era.Fantasy ? [.. All.Except(Workshop).Except(Space)]
        : era is Era.SciFi ? [Screen, Bulb, Signal, Iron, Metal, Cloth, Glass, Panel, Plastic, Rust, Concrete, ChainLink, Blank, Grille, .. Space] // what glows is away from the large pale ones
        : [Wood, Boards, EndGrain, Iron, Metal, Glaze, Cloth, Leather, Glass, .. Workshop];

    private static Band[] Number(params Band[] bands) { for (int i = 0; i < bands.Length; i++) bands[i].Index = i; return bands; }

    // ---------------------------------------------------------------- painters

    private static Vector3 Rgb(float r, float g, float b) => new(r, g, b);
    private static float Around(float a, float b) { float d = MathF.Abs(a - b); return MathF.Min(d, 1 - d); }

    /// <param name="width">Metres across, so that the grain is as fine on a board as on a beam.</param>
    private static Texel Timber(float u, float v, float width, int seed)
    {
        float across = v * width * 100; // centimetres
        float bend = (Noise.Fractal(u * 3, v * width * 5, 3, seed, 2) - 0.5f) * 3.4f, dark = 0;
        for (int k = 0; k < 2; k++)
        {
            float ku = Noise.At(k * 7.3f + 0.5f, seed + 0.5f, 99, 5), kv = 0.2f + 0.6f * Noise.At(k * 3.1f + 0.5f, seed + 9.5f, 99, 6);
            float du = Around(u, ku) * 160 / 2.6f, dv = (v - kv) * width * 100, d = MathF.Sqrt(du * du + dv * dv);
            bend += MathF.Sign(dv) * 1.1f * MathF.Exp(-d * 0.55f);
            dark = MathF.Max(dark, 1 - Smooth(0.35f, 0.95f, d));
        }
        float ring = 0.5f + 0.5f * MathF.Sin((across + bend) * 5.2f), fine = Noise.At(u * 30, across * 9, 30, seed + 3), wide = Noise.Fractal(u * 4, across * 0.5f, 4, seed + 4, 3);
        float crack = Smooth(0.80f, 0.90f, Noise.At(u * 7, across * 2.6f, 7, seed + 8)) * Smooth(0.45f, 0.7f, Noise.At(u * 5, across * 0.6f, 5, seed + 9));
        float tone = 0.70f + (wide - 0.5f) * 0.55f - ring * ring * 0.17f - fine * 0.17f + 0.1f;
        tone = Math.Clamp(tone, 0, 1) * (1 - crack * 0.6f) * (1 - dark * 0.55f);
        var color = Vector3.Lerp(Rgb(0.36f, 0.235f, 0.14f), Rgb(0.93f, 0.745f, 0.53f), tone);
        return new(color, 0.5f * (1 - ring) + 0.3f * (1 - fine) - crack * 1.3f - dark * 0.3f, 0.74f + 0.1f * ring);
    }

    private static Texel PaintBoards(float u, float v)
    {
        float at = v * 8;
        int k = Math.Min(7, (int)at);
        float t = at - k, edge = MathF.Min(t, 1 - t) * 100; // millimetres to the gap
        var wood = Timber((u + k * 0.37f) % 1, t, 0.1f, 20 + k);
        float gap = 1 - Smooth(0.6f, 3.2f, edge), rim = Smooth(2, 4, edge) * (1 - Smooth(5, 12, edge));
        float tone = 0.86f + 0.2f * Noise.At(k + 0.5f, 0.5f, 8, 41);
        return wood with { Color = wood.Color * tone * (1 + rim * 0.1f) * (1 - gap * 0.72f), Height = wood.Height - gap * 3 - (1 - Smooth(2, 8, edge)) * 1.2f };
    }

    private static Texel PaintEndGrain(float u, float v)
    {
        // Rings around a heart below the strip, one heart for every eighth of it.
        float x = (u * 8 % 1 - 0.5f) * 10, y = 7 - v * 10, d = MathF.Sqrt(x * x + y * y) + Noise.Fractal(u * 24, v * 4, 24, 51) * 1.2f;
        float ring = 0.5f + 0.5f * MathF.Sin(d * 9), speck = Noise.At(u * 200, v * 26, 200, 52), split = Smooth(0.94f, 1, MathF.Cos(MathF.Atan2(x, y) * 9 + d * 0.2f)) * Smooth(2, 5, d);
        return new(Vector3.Lerp(Rgb(0.42f, 0.28f, 0.17f), Rgb(0.80f, 0.61f, 0.41f), Math.Clamp(0.75f - ring * 0.35f - speck * 0.2f - split * 0.4f, 0, 1)), -ring * 0.2f - split * 0.8f, 0.86f);
    }

    private static Texel PaintIron(float u, float v)
    {
        var (first, second, id) = Noise.Cells(u * 90, v * 9f, 90, 61);
        float dent = Smooth(0, 0.5f, second - first), grime = Noise.Fractal(u * 14, v * 2, 14, 62), rust = Smooth(0.62f, 0.8f, Noise.Fractal(u * 20, v * 3, 20, 64));
        var color = Rgb(0.335f, 0.34f, 0.355f) * (0.88f + dent * 0.10f + id * 0.06f + (grime - 0.5f) * 0.40f);
        return new(Vector3.Lerp(color, Rgb(0.36f, 0.225f, 0.15f), rust * 0.5f), dent * 0.4f + grime * 0.3f, 0.50f + rust * 0.3f, 0.55f - rust * 0.4f);
    }

    private static Texel PaintMetal(float u, float v)
    {
        float brush = Noise.At(u * 40, v * 26, 40, 66), cloud = Noise.Fractal(u * 10, v * 2, 10, 67);
        return new(Rgb(0.90f, 0.89f, 0.87f) * (0.86f + brush * 0.08f + cloud * 0.10f), brush * 0.12f, 0.30f + cloud * 0.16f, 0.75f);
    }

    private static Texel PaintStone(float u, float v)
    {
        float big = Noise.Fractal(u * 12, v * 2, 12, 91), grain = Noise.At(u * 260, v * 40, 260, 92), pit = Smooth(0.72f, 0.92f, Noise.At(u * 150, v * 23, 150, 93)), vein = 1 - Smooth(0, 0.035f, MathF.Abs(Noise.Fractal(u * 8, v * 1.4f, 8, 94) - 0.5f));
        float tone = 0.64f + (big - 0.5f) * 0.26f + grain * 0.08f - pit * 0.07f - vein * 0.035f;
        return new(Vector3.Lerp(Rgb(0.80f, 0.77f, 0.72f), Rgb(0.90f, 0.86f, 0.77f), big) * tone * 1.25f, big * 3 + grain * 0.4f - pit * 1.1f, 0.88f);
    }

    private static Texel PaintRubble(float u, float v)
    {
        float wx = (Noise.At(u * 18, v * 7, 18, 95) - 0.5f) * 0.34f, wy = (Noise.At(u * 18, v * 7, 18, 96) - 0.5f) * 0.34f;
        var (first, second, id) = Noise.Cells(u * 9 + wx, v * 4.6f + wy, 9, 97, 0.72f);
        float body = Smooth(0.05f, 0.20f, second - first), round = Smooth(0.04f, 0.5f, second - first), big = Noise.Fractal(u * 24, v * 9, 24, 98), grain = Noise.At(u * 220, v * 80, 220, 99);
        var stone = Vector3.Lerp(Rgb(0.60f, 0.575f, 0.54f), Rgb(0.79f, 0.74f, 0.655f), id) * (0.74f + big * 0.38f + grain * 0.07f) * (0.80f + round * 0.24f);
        return new(Vector3.Lerp(Rgb(0.50f, 0.455f, 0.395f) * (0.8f + grain * 0.2f), stone, body), body * 2 + round * 5 + big * 1.5f, 0.9f);
    }

    private static Texel PaintBrick(float u, float v)
    {
        float row = v * 7;
        int r = Math.Min(6, (int)row);
        float along = u * 8 + (r % 2) * 0.5f + (Noise.At(r + 0.5f, 0.5f, 9, 101) - 0.5f) * 0.12f;
        int c = (int)MathF.Floor(along) % 8;
        float x = (along - MathF.Floor(along)) * 200, y = (row - r) * 71, wobble = Noise.At(u * 60, v * 20, 60, 102) * 3;
        float edge = MathF.Min(MathF.Min(x, 200 - x), MathF.Min(y, 71 - y)) + wobble, body = Smooth(4.5f, 8, edge), tone = Noise.At(c + 0.5f, r + 0.5f, 8, 103), big = Noise.Fractal(u * 30, v * 10, 30, 104), grain = Noise.At(u * 250, v * 70, 250, 105);
        var brick = Vector3.Lerp(Rgb(0.60f, 0.335f, 0.235f), Rgb(0.80f, 0.50f, 0.345f), tone) * (0.74f + big * 0.36f + grain * 0.08f);
        return new(Vector3.Lerp(Rgb(0.68f, 0.62f, 0.54f) * (0.76f + grain * 0.2f), brick, body), body * 3 + big, 0.9f);
    }

    private static Texel PaintPlaster(float u, float v)
    {
        float big = Noise.Fractal(u * 7, v * 1.8f, 7, 111), stroke = Noise.At(u * 26 + v * 4, v * 34, 26, 112), grain = Noise.At(u * 240, v * 60, 240, 113), crack = (1 - Smooth(0, 0.013f, MathF.Abs(Noise.Fractal(u * 5, v * 1.3f, 5, 114) - 0.52f))) * Smooth(0.5f, 0.65f, Noise.At(u * 6, v * 2, 6, 115));
        return new(Rgb(0.955f, 0.925f, 0.865f) * (0.85f + big * 0.18f + stroke * 0.04f - crack * 0.22f), big * 5 + stroke * 0.7f + grain * 0.15f - crack, 0.92f);
    }

    private static Texel PaintTiles(float u, float v)
    {
        // Stove tiles, 20 cm wide, with a raised frame and a hollow that has a flower in it.
        float x = MathF.Abs(u * 8 % 1 - 0.5f) * 2, y = MathF.Abs(v - 0.5f) * 2, side = MathF.Max(x, y), r = MathF.Sqrt(x * x + y * y), angle = MathF.Atan2(y, x);
        float joint = Smooth(0.955f, 0.985f, side), frame = Smooth(0.70f, 0.78f, side) * (1 - Smooth(0.90f, 0.95f, side)), petal = 1 - Smooth(-0.05f, 0.05f, r - 0.46f * (0.62f + 0.38f * MathF.Abs(MathF.Cos(angle * 4)))), heart = 1 - Smooth(0.10f, 0.15f, r);
        float cloud = Noise.Fractal(u * 16, v * 2, 16, 121), height = frame * 5 + petal * 3.5f + heart * 2 - joint * 6;
        // Glaze runs thin over edges and pools in hollows.
        float tone = 0.70f + frame * 0.2f + petal * 0.18f + heart * 0.06f + (cloud - 0.5f) * 0.14f;
        return new(Vector3.Lerp(new Vector3(tone), Rgb(0.34f, 0.32f, 0.30f), joint), height, 0.22f + joint * 0.6f);
    }

    private static Texel PaintGlaze(float u, float v)
    {
        float ring = Noise.At(0.5f, v * 40, 1, 131), cloud = Noise.Fractal(u * 9, v * 2.4f, 9, 132), speck = Smooth(0.83f, 0.9f, Noise.At(u * 110, v * 24, 110, 133));
        return new(Rgb(0.95f, 0.93f, 0.89f) * (0.87f + cloud * 0.14f + ring * 0.05f - speck * 0.2f), ring * 0.4f, 0.24f + cloud * 0.1f);
    }

    private static Texel PaintClay(float u, float v)
    {
        float ring = Noise.At(u * 3, v * 46, 3, 135), cloud = Noise.Fractal(u * 10, v * 2.4f, 10, 136), grain = Noise.At(u * 200, v * 40, 200, 137);
        return new(Rgb(0.86f, 0.62f, 0.45f) * (0.80f + cloud * 0.22f + ring * 0.09f + grain * 0.05f), ring * 0.7f + grain * 0.1f, 0.86f);
    }

    private static Texel PaintCloth(float u, float v)
    {
        float x = u * 128, y = v * 32, over = ((int)x + (int)y) % 2 == 0 ? MathF.Sin((x % 1) * MathF.PI) : MathF.Sin((y % 1) * MathF.PI);
        float fold = Noise.Fractal(u * 5, v * 1.4f, 5, 141, 3), thread = Noise.At(u * 128, v * 3, 128, 142);
        return new(new Vector3(0.70f + over * 0.11f + fold * 0.17f + thread * 0.05f), over * 0.25f + fold * 7, 0.94f);
    }

    private static Texel PaintBurlap(float u, float v)
    {
        float x = u * 100, y = v * 25, warp = MathF.Sin((x % 1) * MathF.PI), weft = MathF.Sin((y % 1) * MathF.PI), slub = Noise.At(u * 12, v * 25, 12, 144), blotch = Noise.Fractal(u * 6, v * 1.6f, 6, 145);
        float body = MathF.Min(1, MathF.Max(warp, weft) + 0.15f);
        return new(Rgb(0.80f, 0.685f, 0.50f) * (0.50f + body * 0.32f + slub * 0.12f + blotch * 0.2f), body * 0.7f + blotch * 4, 0.96f);
    }

    private static Texel PaintLeather(float u, float v)
    {
        var (first, second, _) = Noise.Cells(u * 90, v * 11, 90, 151);
        float cell = Smooth(0, 0.3f, second - first), wear = Noise.Fractal(u * 9, v * 1.5f, 9, 152);
        return new(Rgb(0.74f, 0.49f, 0.32f) * (0.62f + cell * 0.14f + wear * 0.36f), cell * 0.4f + wear * 2, 0.6f);
    }

    private static Texel PaintRope(float u, float v)
    {
        float strand = MathF.Abs(MathF.Sin((u * 20 + v * 1.5f) * MathF.PI)), fibre = Noise.At(u * 120 + v * 9, v * 12, 120, 155);
        return new(Rgb(0.80f, 0.67f, 0.47f) * (0.42f + strand * 0.45f + fibre * 0.16f), strand * 3, 0.95f);
    }

    /// <summary>Stalks along V, so that they hang down and may be stretched. Some lie across the others.</summary>
    private static Texel PaintHay(float u, float v)
    {
        float height = 0, tone = 0.15f;
        for (int layer = 0; layer < 4; layer++)
        {
            // Each layer leans another way and lies on top of the one before.
            int count = 70 - layer * 10;
            float across = u * count + (v - 0.5f) * (layer - 1.5f) * 3.2f + layer * 0.37f, column = MathF.Floor(across), t = across - column;
            column = (column % count + count) % count;
            float shown = Smooth(0.42f, 0.52f, Noise.At(column + 0.5f, v * 2.2f + layer * 9, count, 201 + layer)), round = 1 - MathF.Abs(t * 2 - 1), body = shown * Smooth(0.10f, 0.45f, round);
            tone = Lerp(tone, 0.30f + layer * 0.08f + 0.36f * Noise.At(column + 0.5f, layer + 0.5f, count, 205) + round * 0.14f, body);
            height = Lerp(height, layer + round, body);
        }
        return new(Vector3.Lerp(Rgb(0.36f, 0.27f, 0.14f), Rgb(0.90f, 0.78f, 0.53f), tone), height * 1.3f, 0.95f);
    }

    /// <summary>A net with another one in the shade behind it. One mesh from the upper to the lower edge, so that it can be mirrored there.</summary>
    private static Texel PaintNet(float u, float v)
    {
        // Threads that cross in the middle and at the corners of a mesh.
        float x = MathF.Abs(u * 14 % 1 - 0.5f) * 2, y = MathF.Abs(v - 0.5f) * 2, thread = 1 - Smooth(0.10f, 0.22f, MathF.Abs(x - y)), knot = 1 - Smooth(0.16f, 0.30f, MathF.Min(x + y, 2 - x - y));
        float body = MathF.Max(thread, knot), fibre = Noise.At(u * 200, v * 14, 200, 157);
        float bx = MathF.Abs((u * 28 + 0.3f) % 1 - 0.5f) * 2, by = MathF.Abs((v * 2 + 0.25f) % 1 - 0.5f) * 2, behind = 1 - Smooth(0.12f, 0.45f, MathF.Abs(bx - by));
        var dark = Vector3.Lerp(Rgb(0.13f, 0.115f, 0.09f), Rgb(0.40f, 0.34f, 0.25f), behind);
        return new(Vector3.Lerp(dark, Rgb(0.80f, 0.72f, 0.56f) * (0.8f + fibre * 0.25f), body), body * 4, 0.95f);
    }

    private static Texel PaintGlass(float u, float v)
    {
        float cloud = Noise.Fractal(u * 7, v * 2, 7, 161), bubble = Smooth(0.86f, 0.93f, Noise.At(u * 70, v * 14, 70, 162));
        return new(new Vector3(0.80f + cloud * 0.18f + bubble * 0.14f), cloud * 0.7f, 0.07f);
    }

    private static Texel PaintSoot(float u, float v)
    {
        float big = Noise.Fractal(u * 10, v * 3, 10, 165), grain = Noise.At(u * 160, v * 40, 160, 166);
        return new(Rgb(0.115f, 0.10f, 0.09f) * (0.6f + big * 0.8f + grain * 0.2f), big * 4 + grain * 0.4f, 0.97f);
    }

    /// <summary>From the root of the flame at V = 1 to its tip at V = 0.</summary>
    private static Texel PaintFlame(float u, float v)
    {
        float t = 1 - v + (Noise.Fractal(u * 14, v * 2.5f, 14, 171, 2) - 0.5f) * 0.3f;
        var glow = t < 0.45f ? Vector3.Lerp(Rgb(1, 0.90f, 0.50f), Rgb(1, 0.70f, 0.20f), Smooth(0, 0.45f, t)) : Vector3.Lerp(Rgb(1, 0.70f, 0.20f), Rgb(0.90f, 0.25f, 0.05f), Smooth(0.45f, 1, t));
        return new(glow, 0, 1, 0, glow);
    }

    private static Texel PaintEmbers(float u, float v)
    {
        var (first, second, id) = Noise.Cells(u * 22, v * 5, 22, 175);
        float lump = Smooth(0.02f, 0.30f, second - first), hot = Smooth(0.35f, 0.85f, Noise.Fractal(u * 9, v * 2.2f, 9, 176) * 0.8f + id * 0.35f);
        var glow = Vector3.Lerp(Rgb(1, 0.52f, 0.12f), Rgb(0.62f, 0.13f, 0.03f), lump) * (0.25f + hot * 0.8f) * (1 - lump * (1 - hot) * 0.75f);
        return new(Vector3.Lerp(Rgb(0.20f, 0.09f, 0.05f), Rgb(0.36f, 0.31f, 0.28f), lump * (1 - hot)), lump * 5, 0.95f, 0, glow);
    }

    /// <summary>A horn window with the flame behind it, brightest in the middle.</summary>
    private static Texel PaintPane(float u, float v)
    {
        float x = MathF.Abs(u * 4 % 1 - 0.5f) * 2, y = MathF.Abs(v - 0.58f) * 2, light = 1 - Smooth(0.1f, 1.25f, MathF.Sqrt(x * x * 0.8f + y * y)), cloud = Noise.Fractal(u * 16, v * 3, 16, 181);
        return new(Rgb(0.90f, 0.66f, 0.34f) * (0.7f + cloud * 0.3f), cloud * 0.5f, 0.35f, 0, Vector3.Lerp(Rgb(0.40f, 0.16f, 0.04f), Rgb(1, 0.78f, 0.38f), light) * (0.8f + cloud * 0.25f));
    }

    private static Texel PaintArcane(float u, float v)
    {
        float flow = Noise.Fractal(u * 6 + v, v * 3, 6, 185), vein = 1 - Smooth(0, 0.09f, MathF.Abs(flow - 0.5f)), core = Noise.Fractal(u * 12, v * 2, 12, 186);
        var glow = Vector3.Lerp(Rgb(0.10f, 0.30f, 0.52f), Rgb(0.32f, 0.78f, 0.90f), core) * 0.75f + Rgb(0.4f, 0.55f, 0.5f) * vein * 0.6f;
        return new(Rgb(0.45f, 0.75f, 0.88f), flow * 2, 0.12f, 0, glow);
    }

    private static Texel PaintPanel(float u, float v)
    {
        // Plates 40 cm long with a sunken seam, four bolts and a stripe of finer grooves.
        float x = (u * 4 % 1) * 400, y = v * 400, ex = MathF.Min(x, 400 - x), ey = MathF.Min(y, 400 - y), edge = MathF.Min(ex, ey), seam = 1 - Smooth(2.5f, 5, edge), rim = Smooth(4, 6, edge) * (1 - Smooth(9, 13, edge));
        float bx = ex - 26, by = ey - 26, bolt = 1 - Smooth(6, 8.5f, MathF.Sqrt(bx * bx + by * by)), groove = x is > 90 and < 310 && y is > 250 and < 330 ? 0.5f + 0.5f * MathF.Sin(y * 0.47f) : 1;
        float dust = Noise.Fractal(u * 9, v * 2.4f, 9, 191), scratch = Smooth(0.82f, 0.9f, Noise.At(u * 30 + v * 3, v * 60, 30, 192));
        float tone = 0.86f + (dust - 0.5f) * 0.13f + rim * 0.08f + scratch * 0.06f - (1 - groove) * 0.3f - bolt * 0.18f;
        return new(new Vector3(tone) * (1 - seam * 0.72f), -seam * 4 + bolt * 2 + groove * 2, 0.45f + dust * 0.15f, 0.35f);
    }

    private static Texel PaintScreen(float u, float v)
    {
        float line = v * 8, row = MathF.Floor(line), t = line - row, x = u * 4 % 1, fill = Noise.At(row + MathF.Floor(u * 4) * 9 + 0.5f, 0.5f, 64, 195);
        bool on = t is > 0.28f and < 0.72f && x is > 0.1f && x < 0.15f + fill * 0.75f && (x * 14 + row * 3) % 5 > 0.7f;
        var glow = on ? Rgb(0.45f, 0.95f, 0.85f) : Rgb(0.02f, 0.13f, 0.15f);
        return new(on ? glow : Rgb(0.03f, 0.08f, 0.09f), 0, 0.15f, 0, glow);
    }
}
