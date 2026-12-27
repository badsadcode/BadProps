using System.Numerics;
using static BadProps.Core.Geo;

namespace BadProps.Core;

/// <summary>
/// The surfaces of the rustic look: weathered wood, rusty iron, tarnished metal. Each lies in the same place of the texture as the neat one, so nothing else has to know.
/// Dark wear, like cracks, stains and dents, is painted. How grey the wood has become is written down as well, for games that colour the wood themselves.
/// </summary>
public static partial class Bands
{
    /// <summary>Where one board ends and the next begins, in eighths. No two are as wide.</summary>
    private static readonly float[] Seams = [0, 1.15f, 1.95f, 2.95f, 4.25f, 5.0f, 6.1f, 6.95f, 8];

    /// <summary>From a place on eight boards of the same width to the same place on the uneven ones.</summary>
    internal static float Uneven(float v)
    {
        float at = Math.Clamp(v, 0, 1) * 8;
        int k = Math.Min(7, (int)at);
        return Lerp(Seams[k], Seams[k + 1], at - k) / 8;
    }

    private static Texel PaintOldBoards(float u, float v)
    {
        float at = v * 8;
        int k = 0;
        while (k < 7 && at >= Seams[k + 1]) k++;
        float width = (Seams[k + 1] - Seams[k]) * 0.1f, t = (at - Seams[k]) / (Seams[k + 1] - Seams[k]), y = t * width * 1000, edge = MathF.Min(y, width * 1000 - y); // millimetres
        float turned = (u + k * 0.37f) % 1;
        var wood = Aged(Timber(turned, t, width, 220 + k), turned, y, 240 + k);

        // Chips along the edges, deeper here and there, with a dark line where the wood broke off.
        int side = k * 2 + (t < 0.5f ? 0 : 1);
        float bite = 1.5f + 13 * Smooth(0.55f, 0.85f, Noise.At(u * 26, side + 0.5f, 26, 231)) + 2.5f * Noise.At(u * 110, side + 0.5f, 110, 232);
        float chip = 1 - Smooth(-0.8f, 0.8f, edge - bite), broken = 1 - Smooth(0.4f, 1.8f, MathF.Abs(edge - bite)), gap = 1 - Smooth(0.8f, 2.6f, edge);
        // Splinters are fresher than the face.
        var color = Vector3.Lerp(wood.Color * (0.86f + 0.24f * Noise.At(k + 0.5f, 0.5f, 8, 233)), Rgb(0.62f, 0.47f, 0.32f) * (0.8f + 0.4f * Noise.At(u * 200, y * 0.2f, 200, 234)), chip * 0.85f) * (1 - broken * 0.58f) * (1 - gap * 0.75f);
        float height = wood.Height - chip * 1.8f - gap * 2, grey = Math.Clamp(wood.Grey + 0.18f * (1 - Smooth(6, 22, edge)) - chip * 0.5f, 0, 1), rough = wood.Rough;

        // What holds the boards to the battens below: a peg on some, a nail with its rust on the others.
        foreach (float where in (float[])[0.12f, 0.62f])
        {
            float x = Off(u, where + (Noise.At(k + 0.5f, where * 9, 8, 235) - 0.5f) * 0.012f) * 1600, from = MathF.Sqrt(x * x + (y - width * 500) * (y - width * 500));
            if (k % 3 == 1)
            {
                float peg = 1 - Smooth(8, 9, from), ring = 1 - Smooth(0.6f, 1.8f, MathF.Abs(from - 9.3f));
                color = Vector3.Lerp(color, Rgb(0.66f, 0.50f, 0.34f) * (0.78f + 0.3f * Noise.At(u * 400, y * 0.4f, 400, 236)), peg * 0.85f) * (1 - ring * 0.62f);
                (height, grey) = (height + peg * 1.6f - ring * 1.2f, grey * (1 - peg * 0.4f));
            }
            else
            {
                float nail = 1 - Smooth(3.6f, 4.6f, from), run = (1 - Smooth(3, 9, MathF.Abs(y - width * 500))) * (1 - Smooth(10, 55, MathF.Abs(x)));
                color *= 1 - run * 0.38f;
                color = Vector3.Lerp(color, Rgb(0.19f, 0.145f, 0.12f), nail);
                (height, grey) = (height + nail * 1.2f, grey * (1 - MathF.Max(nail, run)));
            }
        }
        // One board had a hole and got a patch, another lost a knot.
        if (k == 3)
        {
            float x = Off(u, 0.36f) * 1600, px = 85 - MathF.Abs(x + (y - 65) * 0.12f), py = 40 - MathF.Abs(y - 66), inside = MathF.Min(px, py), nails = MathF.Sqrt((px - 11) * (px - 11) + (py - 11) * (py - 11));
            float patch = Smooth(-0.5f, 0.5f, inside), joint = 1 - Smooth(0.7f, 2, MathF.Abs(inside));
            var other = Aged(Timber((u + 0.51f) % 1, t, width, 229), u, y, 251);
            color = Vector3.Lerp(color, other.Color * 1.12f, patch) * (1 - joint * 0.66f);
            color = Vector3.Lerp(color, Rgb(0.17f, 0.13f, 0.11f), patch * (1 - Smooth(2.6f, 3.6f, nails)));
            (height, grey) = (Lerp(height, other.Height + 1.8f, patch) - joint * 1.5f, Lerp(grey, other.Grey * 0.5f, patch));
        }
        if (k == 6)
        {
            float x = Off(u, 0.83f) * 1600, from = MathF.Sqrt(x * x * 0.45f + (y - 34) * (y - 34)) + Noise.At(u * 90, y * 0.15f, 90, 237) * 3, hole = 1 - Smooth(9, 11, from);
            color *= (1 - hole * 0.78f) * (1 - (1 - Smooth(11, 19, from)) * 0.25f);
            (height, grey) = (height - hole * 4, grey * (1 - hole));
        }
        return new(color, height, rough, Grey: grey);
    }

    private static float Off(float u, float where) { float d = u - where; return d - MathF.Round(d); }

    /// <summary>For beams and legs: hewn with an axe rather than sawn.</summary>
    private static Texel PaintOldWood(float u, float v)
    {
        var wood = Aged(Timber(u, v, 0.2f, 201), u, v * 200, 260);
        float cut = u * 22 + Noise.At(u * 9, v * 3, 9, 241) * 1.6f, facet = cut - MathF.Floor(cut);
        return wood with { Height = wood.Height - MathF.Sin(facet * MathF.PI) * 1.3f, Color = wood.Color * (1 - 0.10f * Smooth(0.35f, 0.7f, Noise.At(u * 31, v * 5, 31, 242)) * (1 - Smooth(0, 0.16f, MathF.Min(facet, 1 - facet)))) };
    }

    /// <summary>What sun, rain, boots and knives do to wood.</summary>
    /// <param name="y">Millimetres across the grain.</param>
    private static Texel Aged(Texel wood, float u, float y, int seed)
    {
        float split = (1 - Smooth(0, 0.045f, MathF.Abs(Noise.Fractal(u * 3, y * 0.075f, 3, seed, 3) - 0.5f))) * Smooth(0.58f, 0.74f, Noise.At(u * 5, y * 0.025f, 5, seed + 1));
        float stain = Smooth(0.50f, 0.80f, Noise.Fractal(u * 7, y * 0.022f, 7, seed + 2)), grime = Noise.Fractal(u * 26, y * 0.03f, 26, seed + 3);
        var (near, _, id) = Noise.Cells(u * 44, y * 0.03f, 44, seed + 4);
        float dent = id > 0.86f ? (1 - Smooth(0.05f, 0.12f + (id - 0.86f) * 1.6f, near)) * Smooth(0.45f, 0.6f, Noise.At(u * 11, y * 0.02f, 11, seed + 8)) : 0;
        float knife = Smooth(0.90f, 0.97f, Noise.At(u * 170 + y * 0.10f, y * 0.012f, 170, seed + 5)) * Smooth(0.6f, 0.75f, Noise.Fractal(u * 7, y * 0.01f, 7, seed + 6));
        float grey = Math.Clamp(Smooth(0.22f, 0.78f, Noise.Fractal(u * 6, y * 0.011f, 6, seed + 7)) * 0.75f + 0.18f + (grime - 0.5f) * 0.5f, 0, 1) * (1 - stain * 0.75f);
        var color = wood.Color * (1 - split * 0.66f) * (1 - stain * 0.20f) * (1 - dent * 0.40f) * (1 - knife * 0.30f) * (0.93f + grime * 0.18f);
        // The colour goes out of it, how light it is stays about the same.
        color = Vector3.Lerp(color, Rgb(1.02f, 1.0f, 0.95f) * (color.Y * 1.04f), grey * 0.85f);
        return new(color, wood.Height * 1.3f - split * 1.2f - dent * 1.4f - knife * 0.6f, 0.86f - stain * 0.12f, Grey: grey);
    }

    private static Texel PaintOldEndGrain(float u, float v)
    {
        var end = PaintEndGrain(u, v);
        float x = (u * 8 % 1 - 0.5f) * 10, y = 7 - v * 10, angle = MathF.Atan2(x, y), split = (1 - Smooth(0, 0.05f, MathF.Abs(Noise.At(angle * 5 + 20, u * 2, 64, 271) - 0.5f))) * Smooth(0.35f, 0.6f, Noise.At(u * 24, v * 2, 24, 272));
        float rot = Noise.Fractal(u * 20, v * 2, 20, 273), grey = 0.35f + 0.5f * rot;
        var color = end.Color * (0.72f + 0.3f * rot) * (1 - split * 0.6f);
        return new(Vector3.Lerp(color, new Vector3(color.Y), grey * 0.6f), end.Height * 1.4f - split * 2.5f, 0.92f, Grey: grey);
    }

    private static Texel PaintOldIron(float u, float v)
    {
        var iron = PaintIron(u, v);
        float cloud = Noise.Fractal(u * 12, v * 1.6f, 12, 281), fine = Noise.Fractal(u * 90, v * 10, 90, 282), rust = Smooth(0.40f, 0.62f, cloud * 0.72f + fine * 0.28f), pit = Smooth(0.70f, 0.82f, Noise.At(u * 150, v * 15, 150, 283));
        var red = Vector3.Lerp(Rgb(0.23f, 0.125f, 0.08f), Rgb(0.50f, 0.275f, 0.145f), fine);
        return new(Vector3.Lerp(iron.Color * 0.88f, red, rust * 0.88f) * (1 - pit * 0.3f), iron.Height + rust * fine * 1.2f - pit * 0.9f, Lerp(iron.Rough + 0.08f, 0.93f, rust), Lerp(iron.Metal, 0.05f, rust));
    }

    private static Texel PaintOldMetal(float u, float v)
    {
        var metal = PaintMetal(u, v);
        float dull = Smooth(0.36f, 0.66f, Noise.Fractal(u * 14, v * 2, 14, 285)), scratch = Smooth(0.86f, 0.93f, Noise.At(u * 40 + v * 5, v * 30, 40, 286));
        return new(metal.Color * (1 - dull * 0.42f) * (1 + scratch * 0.08f), metal.Height - scratch * 0.2f, metal.Rough + dull * 0.32f, metal.Metal - dull * 0.25f);
    }

    private static Texel PaintOldLeather(float u, float v)
    {
        var leather = PaintLeather(u, v);
        float rub = Smooth(0.52f, 0.74f, Noise.Fractal(u * 11, v * 1.8f, 11, 291)), crack = (1 - Smooth(0, 0.05f, MathF.Abs(Noise.At(u * 70, v * 9, 70, 292) - 0.5f))) * Smooth(0.5f, 0.65f, Noise.At(u * 13, v * 2, 13, 293)) * (1 - rub);
        return leather with { Color = Vector3.Lerp(leather.Color * 0.80f, Rgb(0.70f, 0.56f, 0.43f), rub * 0.5f) * (1 - crack * 0.25f), Height = leather.Height - crack * 0.5f, Rough = 0.72f };
    }

    /// <summary>Cloth, sacking and rope that were washed too often or not often enough.</summary>
    private static Func<float, float, Texel> Stained(Func<float, float, Texel> paint, int seed) => (u, v) =>
    {
        var t = paint(u, v);
        float stain = Smooth(0.50f, 0.70f, Noise.Fractal(u * 7, v * 1.8f, 7, seed)), rim = 1 - Smooth(0, 0.05f, MathF.Abs(Noise.Fractal(u * 7, v * 1.8f, 7, seed) - 0.55f));
        return t with { Color = t.Color * Vector3.Lerp(Vector3.One, Rgb(0.80f, 0.74f, 0.64f), MathF.Min(1, stain * 0.8f + rim * 0.35f)) };
    };
}
