using System.Numerics;
using static BadProps.Core.Geo;

namespace BadProps.Core;

/// <summary>The surfaces of a company in space. Nothing rusts there: coating chips down to dark steel, and dust gets everywhere.</summary>
public static partial class Bands
{
    /// <summary>A thick coating on armour plate. It takes a tint.</summary>
    /// <param name="age">0 for the neat look, 1 for the old ones.</param>
    private static Texel PaintPlate(float u, float v, float age)
    {
        float across = v * 8; // as fine in both directions, 16 steps along the band to 1.6 m
        float cloud = Noise.Fractal(u * 8, across * 0.5f, 8, 401), dust = Noise.Fractal(u * 32, across * 2, 32, 402), grain = Noise.At(u * 400, across * 25, 400, 403);
        // Chips come in groups, small and with sharp edges, and leave a pale rim of primer.
        float where = Smooth(0.50f, 0.66f, Noise.Fractal(u * 6, across * 0.375f, 6, 404)), chip = Noise.Fractal(u * 48, across * 3, 48, 405), limit = Lerp(0.86f, 0.80f - where * 0.085f, age);
        float bare = Smooth(limit, limit + 0.012f, chip), rim = Smooth(limit - 0.022f, limit - 0.012f, chip) * (1 - bare);
        // Long scratches at two slants.
        float scratch = MathF.Max(Scratch(u * 24 + across * 0.5f, across * 11, 24, 406), Scratch(u * 20 - across * 0.75f, across * 9, 20, 407)) * (0.25f + age * 0.75f) * Smooth(0.42f, 0.6f, Noise.At(u * 7, across * 0.6f, 7, 408));
        float dirt = Smooth(0.42f, 0.75f, cloud * 0.65f + dust * 0.35f) * age;
        float tone = 0.93f + (cloud - 0.5f) * (0.05f + age * 0.12f) + (grain - 0.5f) * 0.03f + rim * 0.06f - scratch * 0.26f;
        var coat = new Vector3(tone) * Vector3.Lerp(Vector3.One, Rgb(0.74f, 0.69f, 0.61f), dirt * 0.65f);
        var steel = new Vector3(0.36f, 0.37f, 0.39f) * (0.75f + dust * 0.5f);
        return new(Vector3.Lerp(coat, steel, bare), (1 - bare) * 0.6f + rim * 0.15f - scratch * 0.25f + grain * 0.05f, Lerp(0.46f + dirt * 0.3f + dust * 0.08f, 0.45f, bare), Lerp(0.05f, 0.65f, bare));

        static float Scratch(float x, float y, int period, int seed) => Smooth(0.90f, 0.95f, Noise.At(x, y, period, seed));
    }

    /// <summary>Tread plate for floors: short bars that cross, worn bright where people walk.</summary>
    private static Texel PaintDeck(float u, float v, float age)
    {
        // Tiles of 5 cm, every second one turned.
        float x = u * 32, y = v * 8, fx = x - MathF.Floor(x) - 0.5f, fy = y - MathF.Floor(y) - 0.5f;
        bool turned = ((int)MathF.Floor(x) + (int)MathF.Floor(y)) % 2 == 0;
        float along = (turned ? fx + fy : fx - fy) * 0.7071f, side = (turned ? fx - fy : fx + fy) * 0.7071f;
        float bar = 1 - Smooth(0.75f, 1, MathF.Sqrt(along * along / 0.17f + side * side / 0.0095f));
        float cloud = Noise.Fractal(u * 12, v * 3, 12, 411), grain = Noise.At(u * 260, v * 65, 260, 412), dirt = Smooth(0.35f, 0.7f, cloud) * age;
        var color = Vector3.Lerp(new Vector3(0.62f) * (0.90f + grain * 0.12f), Rgb(0.42f, 0.38f, 0.33f), dirt * 0.4f * (1 - bar * 0.6f)) * (1 + bar * 0.38f);
        return new(color, bar * 1.6f + grain * 0.1f, 0.55f + dirt * 0.3f - bar * 0.12f, 0.45f - dirt * 0.25f);
    }

    /// <summary>Slanting stripes of paint and near black, in whatever colour the owner has.</summary>
    private static Texel PaintHazard(float u, float v, float age)
    {
        float at = u * 10 + v * 0.75f, part = at - MathF.Floor(at), dirt = Noise.Fractal(u * 24, v * 3, 24, 421), worn = Smooth(0.62f, 0.66f, Noise.Fractal(u * 64, v * 8, 64, 422)) * age;
        float stripe = part < 0.5f ? 0.95f : 0.13f;
        return new(new Vector3(Lerp(stripe, 0.34f, worn) * (1 - dirt * age * 0.25f)), -worn * 0.3f, 0.5f + dirt * 0.2f);
    }
}
