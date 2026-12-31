using System.Numerics;
using static BadProps.Core.Geo;

namespace BadProps.Core;

/// <summary>
/// The surfaces of the modern world, and what sun and salt do to them. Paint is tinted, and a tint also darkens the rust in it.
/// So that rust is painted too bright: blue, red or green times that is the brown of real rust.
/// </summary>
public static partial class Bands
{
    /// <param name="age">0 for the neat look, 1 for the old ones.</param>
    /// <param name="width">Metres across.</param>
    private static Texel Painted(float u, float v, float width, float age)
    {
        float across = v * width * 10; // as fine in both directions, 16 steps along the band to 1.6 m
        float cloud = Noise.Fractal(u * 8, across * 0.5f, 8, 301), fine = Noise.Fractal(u * 64, across * 4, 64, 302), dust = Noise.Fractal(u * 16, across * 0.35f, 16, 303);
        // Rust eats from single places outwards and leaves a pale rim of lifted paint.
        float eaten = cloud * 0.62f + fine * 0.38f, limit = Lerp(0.74f, 0.585f, age), rust = Smooth(limit, limit + 0.02f, eaten), rim = Smooth(limit - 0.022f, limit - 0.004f, eaten) * (1 - rust);
        float scratch = Smooth(0.88f, 0.94f, Noise.At(u * 40 + across, across * 9, 40, 304)) * Smooth(0.55f, 0.7f, Noise.At(u * 9, across, 9, 305)) * (0.5f + age * 0.5f);
        // Below a rusty place the paint is stained.
        float stain = Smooth(limit - 0.10f, limit, Noise.Fractal(u * 8, across * 0.42f - 0.12f, 8, 301) * 0.62f + 0.19f) * age;
        float tone = 0.90f + (dust - 0.5f) * (0.10f + age * 0.16f) + rim * 0.07f + scratch * 0.07f;
        var paint = new Vector3(tone) * Vector3.Lerp(Vector3.One, Rgb(1, 0.84f, 0.68f), stain * 0.7f);
        var brown = Vector3.Lerp(Rgb(0.60f, 0.36f, 0.21f), Rgb(0.95f, 0.58f, 0.34f), Noise.Fractal(u * 90, across * 6, 90, 306));
        return new(Vector3.Lerp(paint, brown, rust), rim * 0.5f - rust * 0.5f + fine * rust * 0.8f, Lerp(0.42f + age * 0.16f + dust * 0.12f, 0.92f, rust), Lerp(0.05f, 0.1f, rust));
    }

    /// <summary>Steel that lost its paint long ago.</summary>
    private static Texel PaintRust(float u, float v)
    {
        float cloud = Noise.Fractal(u * 10, v * 2, 10, 311), fine = Noise.Fractal(u * 100, v * 20, 100, 312), pit = Smooth(0.68f, 0.82f, Noise.At(u * 160, v * 32, 160, 313));
        var color = Vector3.Lerp(Rgb(0.30f, 0.17f, 0.11f), Rgb(0.66f, 0.38f, 0.21f), Math.Clamp(cloud * 0.9f + (fine - 0.5f) * 0.7f, 0, 1));
        return new(color * (1 - pit * 0.35f), cloud * 1.2f + fine * 0.9f - pit * 0.8f, 0.9f, 0.1f);
    }

    /// <summary>The wall of a container: painted steel, folded six times in 1.6 m. The folds run along V, and at both edges it is free of rust, so that it can repeat.</summary>
    private static Texel PaintCorrugated(float u, float v, float age)
    {
        float t = u * 6 % 1, flank = 0.13f;
        // Out, down, in, up.
        float fold = Smooth(0, flank, t) * (1 - Smooth(0.5f, 0.5f + flank, t)), calm = Smooth(0, 0.08f, MathF.Min(v, 1 - v));
        var paint = Painted(u, 0.05f + v * 0.9f, 1.2f, age * 0.72f);
        // Dirt stays in the hollows, and in the sun every fold has one light and one dark side.
        float shade = 0.80f + fold * 0.17f;
        var clean = new Vector3(0.90f);
        return new(Vector3.Lerp(clean, paint.Color, 0.25f + 0.75f * calm) * shade, fold * 26 + paint.Height * calm, Lerp(0.5f, paint.Rough, calm), paint.Metal * calm);
    }

    /// <summary>Cast against boards, washed out by rain.</summary>
    private static Texel PaintConcrete(float u, float v)
    {
        float big = Noise.Fractal(u * 9, v * 2.2f, 9, 321), grain = Noise.At(u * 240, v * 60, 240, 322), pore = Smooth(0.80f, 0.90f, Noise.At(u * 120, v * 30, 120, 323)), streak = Noise.Fractal(u * 40, v * 1.2f, 40, 324, 2);
        float crack = (1 - Smooth(0, 0.012f, MathF.Abs(Noise.Fractal(u * 6, v * 1.5f, 6, 325) - 0.5f))) * Smooth(0.5f, 0.62f, Noise.At(u * 7, v * 2, 7, 326));
        float tone = 0.70f + (big - 0.5f) * 0.30f + grain * 0.07f + (streak - 0.5f) * 0.12f - pore * 0.16f - crack * 0.25f;
        return new(Rgb(1, 0.975f, 0.925f) * tone, big * 2 + grain * 0.5f - pore * 1.6f - crack * 1.4f, 0.93f);
    }

    /// <summary>Wire woven to diamonds of 8 cm. Around the wire the picture gets less solid little by little, so that small versions of it do not lose the wire at once.</summary>
    private static Texel PaintChainLink(float u, float v)
    {
        float x = u * 16, y = v * 3, a = x + y, b = x - y;
        float da = MathF.Abs(a - MathF.Round(a)), db = MathF.Abs(b - MathF.Round(b)), near = MathF.Min(da, db), far = MathF.Max(da, db); // parts of a mesh; 0.707 * 10 cm
        float round = MathF.Max(0, 1 - near / 0.075f), rust = Smooth(0.5f, 0.66f, Noise.Fractal(u * 12, v * 2.4f, 12, 331)), grain = Noise.At(u * 200, v * 40, 200, 332);
        var color = Vector3.Lerp(Rgb(0.62f, 0.64f, 0.65f), Rgb(0.50f, 0.37f, 0.28f), rust * 0.75f) * (0.62f + round * 0.36f + grain * 0.12f) * (far < 0.11f ? 0.85f : 1);
        return new(color, round * 3, 0.55f + rust * 0.35f, 0.5f - rust * 0.4f) { Solid = Math.Clamp((0.125f - near) / 0.05f, 0, 1) };
    }

    /// <summary>A sign that nobody has written on, or that the sun has wiped clean.</summary>
    private static Texel PaintBlank(float u, float v)
    {
        float cloud = Noise.Fractal(u * 12, v * 3, 12, 341), grain = Noise.At(u * 150, v * 40, 150, 342);
        return new(Rgb(0.88f, 0.86f, 0.80f) * (0.86f + cloud * 0.16f + grain * 0.03f), cloud * 0.4f, 0.6f);
    }

    private static Texel PaintPlastic(float u, float v) { float n = Noise.At(u * 256, v * 24, 256, 81); return new(new Vector3(0.93f) * (0.985f + n * 0.03f), n * 0.12f, 0.42f); }

    /// <summary>Chalky from the sun, with dirt in the scratches.</summary>
    private static Texel PaintOldPlastic(float u, float v)
    {
        float cloud = Noise.Fractal(u * 14, v * 2, 14, 351), fine = Noise.At(u * 180, v * 20, 180, 352), scratch = Smooth(0.86f, 0.93f, Noise.At(u * 50 + v * 6, v * 14, 50, 353));
        return new(Rgb(0.95f, 0.93f, 0.87f) * (0.80f + cloud * 0.20f + fine * 0.04f - scratch * 0.13f), fine * 0.2f - scratch * 0.3f, 0.66f + cloud * 0.12f);
    }

    /// <summary>Red and white, for barriers and barricades.</summary>
    private static Texel PaintStripes(float u, float v)
    {
        float at = u * 8 + v * 0.8f, part = at - MathF.Floor(at), dirt = Noise.Fractal(u * 24, v * 3, 24, 361);
        return new((part < 0.5f ? Rgb(0.70f, 0.13f, 0.09f) : Rgb(0.90f, 0.88f, 0.83f)) * (0.78f + dirt * 0.26f), dirt * 0.2f, 0.6f);
    }

    /// <summary>Slats with darkness between them.</summary>
    private static Texel PaintGrille(float u, float v)
    {
        float at = v * 7, part = at - MathF.Floor(at), slat = Smooth(0.30f, 0.45f, part), dust = Noise.Fractal(u * 16, v * 3, 16, 371);
        return new(Vector3.Lerp(Rgb(0.05f, 0.05f, 0.05f), Rgb(0.62f, 0.62f, 0.60f) * (0.75f + part * 0.3f), slat) * (0.85f + dust * 0.2f), slat * 3, 0.6f, slat * 0.3f);
    }

    /// <summary>Sixteen squares with what is on the shelves of a shop: tins, packets and bottles that nobody makes.</summary>
    private static Texel PaintGoods(float u, float v)
    {
        int square = Math.Min(15, (int)(u * 16)), kind = square % 3, items = kind == 1 ? 2 : 3;
        float x = u * 16 - square, up = 1 - v, one = x * items;
        int item = Math.Min(items - 1, (int)one);
        float a = MathF.Abs(one - item - 0.5f) * 2, tall = kind switch { 0 => 0.62f, 1 => 0.86f, _ => 0.92f };
        float half = kind == 2 ? up > 0.62f ? 0.32f : 0.78f : 0.90f;
        if (a > half || up > tall) return new(Rgb(0.10f, 0.09f, 0.08f) * (0.6f + v * 0.4f), 0, 0.8f);
        Vector3[] colors = [Rgb(0.72f, 0.20f, 0.14f), Rgb(0.88f, 0.68f, 0.20f), Rgb(0.20f, 0.42f, 0.58f), Rgb(0.30f, 0.52f, 0.28f), Rgb(0.86f, 0.82f, 0.72f), Rgb(0.80f, 0.44f, 0.18f)];
        // What stands next to each other on a shelf is mostly the same.
        var color = colors[(square * 5 + (kind == 1 ? item * 2 : 0)) % 6];
        if (up > tall * 0.30f && up < tall * 0.62f && kind != 2 || kind == 2 && up is > 0.2f and < 0.45f) color = Vector3.Lerp(color, Rgb(0.93f, 0.90f, 0.82f), 0.8f);
        if (kind == 0 && (up < 0.05f || up > tall - 0.05f)) color = Rgb(0.60f, 0.60f, 0.58f);
        return new(color * (kind == 1 ? 1 : 1.05f - a * a * 0.5f), 1 - a * a, 0.45f);
    }

    /// <summary>Rags in three greens and browns, knotted into a net.</summary>
    private static Texel PaintCamo(float u, float v)
    {
        float x = u * 64, y = v * 3, best = 9;
        int kind = 0;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                int cx = (int)MathF.Floor(x) + i, cy = (int)MathF.Floor(y) + j;
                Vector3 seed = new((cx + 64) % 64, (cy + 3) % 3, 0);
                float dx = x - cx - 0.3f - 0.4f * Rng.At(seed, 381), dy = y - cy - 0.3f - 0.4f * Rng.At(seed, 382), turn = Rng.At(seed, 383) * MathF.PI;
                float along = dx * MathF.Cos(turn) + dy * MathF.Sin(turn), across = dy * MathF.Cos(turn) - dx * MathF.Sin(turn), far = MathF.Sqrt(along * along * 0.8f + across * across * 2.4f);
                if (far < best) { best = far; kind = (int)(Rng.At(seed, 384) * 3); }
            }
        var color = kind switch { 0 => Rgb(0.34f, 0.38f, 0.20f), 1 => Rgb(0.46f, 0.40f, 0.26f), _ => Rgb(0.24f, 0.30f, 0.17f) };
        return new(color * (1.1f - best * 0.4f), 1 - best, 0.9f) { Solid = Math.Clamp((0.70f - best) / 0.10f, 0, 1) };
    }

    /// <summary>Coloured lamps, side by side: red, green, blue, amber and white.</summary>
    private static Texel PaintSignal(float u, float v)
    {
        var color = SignalColor(Math.Min(4, (int)(u * 5)));
        return new(Vector3.Lerp(color, Vector3.One, 0.25f), 0, 0.35f, 0, color);
    }
    internal static Vector3 SignalColor(int i) => i switch { 0 => new(1, 0.12f, 0.06f), 1 => new(0.12f, 1, 0.35f), 2 => new(0.15f, 0.40f, 1), 3 => new(1, 0.55f, 0.10f), _ => new(1, 0.95f, 0.85f) };
}
