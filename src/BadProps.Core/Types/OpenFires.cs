using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Fires one can walk around.</summary>
internal static class OpenFires
{
    public static readonly PropType Forge = new("forge", "Forge", Category.Fire)
    {
        About = "A raised hearth of a smithy with glowing charcoal, open on three sides under a hood. Bellows are a prop of their own.",
        Size = new(1.3f, 2.8f, 1.05f), Min = new(0.9f, 1.8f, 0.7f), Max = new(2.4f, 5.5f, 1.8f), Budget = 520,
        Settings = [Setting.Choice("walls", "Walls", new("stone", "Field stones", 0, 0.7f), new("brick", "Bricks", 0.45f)), Hearths.Burning, Setting.Switch("iron", "Iron in the fire", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, slab = 0.07f, bed = Math.Clamp(m.H * 0.28f, 0.55f, 0.80f), open = MathF.Min(bed + 0.85f, m.H * 0.64f), beam = 0.14f, wall = MathF.Min(0.18f, m.D * 0.2f), post = 0.16f;
            var stones = m.Choice("walls") == "brick" ? new Finish(Bands.Brick, Vector3.One) : new Finish(Bands.Rubble, m.Stone.Tint);
            int heat = Hearths.Heat(m);

            // The block it burns on, with a niche for firewood.
            float half = x * 0.46f, front = z - 0.03f, side = x - 0.03f;
            m.Mouth(stones, Hearths.Sooty, -side, side, 0, bed - slab, front, half, 0, bed * 0.40f, bed * 0.28f, m.D * 0.55f, 6);
            m.Masonry(stones, new(-side, 0, -z), new(side, bed - slab, front), Faces.Front | Faces.Back | Faces.Bottom | Faces.Top);
            m.Block(m.Stone, new(-x, bed - slab, -z), new(x, bed, z), 0.014f, Edges.Top, Faces.Back, 0);
            float log = MathF.Min(0.06f, half * 0.22f);
            if (m.Close) foreach (var (px, py) in ((float, float)[])[(-1.1f, 1), (1.1f, 1), (0, 2.7f)]) m.Log(new(px * log, py * log, front - 0.45f * m.D), new(px * log, py * log, front - 0.03f), log);

            // Wall, corner posts and the beams that carry the hood.
            m.Masonry(stones, new(-side, bed, -z), new(side, open, -z + wall), Faces.Bottom | Faces.Back | Faces.Top);
            Maker.Sides(s => m.Always(() => m.Masonry(stones, new(s > 0 ? side - post : -side, bed, front - post), new(s > 0 ? side : -side + post, open, front), Faces.Bottom | Faces.Top)));
            m.Block(m.Wood, new(-x, open, z - post), new(x, open + beam, z), 0.016f, Edges.AlongX, Faces.None, 0);
            Maker.Sides(s => m.Block(m.Wood, new(s > 0 ? x - post : -x, open, -z), new(s > 0 ? x : -x + post, open + beam, z - post), 0.016f, Edges.AlongZ, Faces.Front | Faces.Back, 2));
            var (flue, pipe) = Hearths.Flue(m, MathF.Min(0.72f, m.W * 0.45f), MathF.Min(0.6f, m.D * 0.55f));
            float low = open + beam, neck = Geo.Lerp(low, flue.Y, 0.48f);
            m.Hood(stones, new(0, low - 0.01f, 0), new(m.W - 0.05f, m.D - 0.05f), flue with { Y = neck }, pipe, back: true);
            m.Hood(stones, flue with { Y = neck }, pipe, flue, pipe, back: true);
            m.Face(Hearths.Sooty, new(-side, open + 0.03f, -z), new(side, open + 0.03f, -z), new(side, open + 0.03f, front), new(-side, open + 0.03f, front));
            Hearths.FlueTop(m, stones, flue, pipe);

            float r = MathF.Min(m.W * 0.27f, (m.D - wall) * 0.36f), middle = -z + wall + (m.D - wall) * 0.44f;
            m.Coals(new(0, bed, middle), r, MathF.Min(0.34f, (open - bed) * 0.5f), heat, 5, Vector3.UnitZ);
            if (m.On("iron"))
            {
                // One end glows, the other waits for the tongs.
                Vector3 hot = new(-r * 0.1f, bed + r * 0.50f, middle), cold = new(x * 0.62f, bed + 0.05f, z - 0.02f), mid = Vector3.Lerp(hot, cold, 0.32f);
                m.Beam(m.Iron, mid, cold, Vector3.UnitY, 0.028f, 0.014f);
                if (heat > 0) m.Beam(new(Bands.Embers, new(1, 0.95f, 0.8f)), hot, mid, Vector3.UnitY, 0.030f, 0.016f);
            }
            m.Bump(new(-x, 0, -z), new(x, bed, z));
            m.Bump(new(-x, bed, -z), new(x, open, -z + wall));
            m.Bump(new(-x, open, -z), new(x, m.H, z));
        },
    };

    public static readonly PropType FirePit = new("fire_pit", "Fire pit", Category.Fire)
    {
        About = "A fire on the ground inside a kerb of stones: round, or long as in the middle of a hall where the place is long. The kettle needs 0.8 m of height.",
        Size = new(1.1f, 1.15f, 1.1f), Min = new(0.45f, 0.35f, 0.45f), Max = new(4.5f, 2.2f, 2.0f), Budget = 620, Aliases = ["campfire", "firepit"],
        Settings = [Hearths.Burning, Setting.Switch("kettle", "Kettle", true), Common.Wood],
        Make = m =>
        {
            bool isLong = m.W > m.D * 1.5f;
            float kerb = MathF.Min(0.17f, m.H * 0.3f), thick = Math.Clamp(MathF.Min(m.W, m.D) * 0.17f, 0.07f, 0.18f), z = m.D / 2 - 0.012f, x = isLong ? m.W / 2 - 0.012f : MathF.Min(m.W, m.D) / 2 - 0.012f;
            if (!isLong) z = x;
            if (isLong) LongKerb(m, x, z, thick, kerb); else RoundKerb(m, x, thick, kerb);

            float inX = x - thick, inZ = z - thick;
            m.Lathe(new(Bands.Soot, new(2.2f, 2.1f, 2.0f)), isLong ? [(1.35f, 0.012f), (0, 0.03f)] : [(1.02f, 0.012f), (0, 0.03f)], 10, crease: 90, heap: true, warp: p => new(Math.Clamp(p.X, -1, 1) * inX, p.Y, Math.Clamp(p.Z, -1, 1) * inZ));
            bool kettle = m.On("kettle") && m.H > 0.8f;
            float r = MathF.Min(0.15f, inZ * 0.42f), hang = kerb + (m.H - kerb) * 0.36f, wide = MathF.Min(inX * 1.7f, inZ * 2.6f);
            m.Fire(new(0, 0.02f, 0), wide, inZ * 1.6f, kettle ? MathF.Min(0.42f, hang + r * 0.2f) : MathF.Min(0.5f, m.H - 0.03f), Hearths.Heat(m), 6);
            if (kettle)
            {
                float bar = m.H - 0.05f;
                if (isLong)
                {
                    // Forked posts and a pole between them.
                    float px = MathF.Min(inX - 0.03f, wide / 2 + 0.16f);
                    Maker.Sides(s =>
                    {
                        m.Always(() => m.SquareLeg(new(s * px, 0, 0), new(s * px, bar, 0), 0.045f));
                        if (m.Close) Maker.Sides(t => m.Beam(m.Wood, new(s * px, bar - 0.06f, t * 0.012f), new(s * px, m.H, t * 0.045f), Vector3.UnitX, 0.028f, 0.022f));
                    });
                    m.Always(() => m.Beam(m.Wood, new(-px - 0.05f, bar, 0), new(px + 0.05f, bar, 0), Vector3.UnitY, 0.034f, 0.034f, 0.008f));
                }
                else for (int i = 0; i < 3; i++)
                    {
                        // Three poles, tied where they cross.
                        float a = MathF.Tau * i / 3 + 0.5f;
                        Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a));
                        m.Always(() => m.Tube(m.Wood, [way * (x - 0.02f) , new Vector3(0, m.H - 0.03f, 0) - way * 0.045f], 0.02f, 5, 0.8f, ends: true));
                    }
                m.Kettle(new(0, hang, 0), r);
                m.Chain(m.Iron, new(0, bar - (isLong ? 0 : 0.06f), 0), new(0, hang + r * 2.1f, 0), 0.03f);
            }
            m.Bump(new(-x, 0, -z), new(x, kerb, z), !isLong);
        },
    };

    private static void RoundKerb(Maker m, float r, float thick, float high)
    {
        if (!m.Close) { m.Lathe(m.Stone, [(r, 0), (r * 0.97f, high), (r - thick, high), (r - thick, 0.02f)], 12); return; }
        int count = Math.Clamp((int)MathF.Round(MathF.Tau * (r - thick / 2) / (thick * 1.55f)), 7, 14);
        float half = MathF.PI * (r - thick) / count;
        for (int i = 0; i < count; i++)
        {
            float a = MathF.Tau * i / count, tall = high * (0.82f + 0.18f * Rng.At(new(i, 1, 0), 31));
            // Wedges, so that they touch inside and outside. Their middle reaches the edge of the place.
            m.At(Geo.Place(0, 0, 0, a), () => Stone(m, new(-half, 0, r - thick), new(half, tall, r * 0.985f), p => new(p.X * p.Z / (r - thick) * 0.97f, p.Y, p.Z)));
        }
    }

    private static void LongKerb(Maker m, float x, float z, float thick, float high)
    {
        int along = m.Close ? Math.Clamp((int)MathF.Round(x * 2 / 0.36f), 3, 9) : 1;
        Maker.Sides(s =>
        {
            for (int i = 0; i < along; i++)
            {
                float a = Geo.Lerp(-x, x, i / (float)along), b = Geo.Lerp(-x, x, (i + 1f) / along) - (m.Close ? 0.008f : 0), tall = high * (0.82f + 0.18f * Rng.At(new(i, s, 0), 31));
                Stone(m, new(a, 0, s > 0 ? z - thick : -z), new(b, tall, s > 0 ? z : -z + thick));
            }
            Stone(m, new(s > 0 ? x - thick : -x, 0, -z + thick), new(s > 0 ? x : -x + thick, high * 0.9f, z - thick));
        });
    }

    /// <summary>A fieldstone: narrower at the top, and a little crooked.</summary>
    private static void Stone(Maker m, Vector3 min, Vector3 max, Func<Vector3, Vector3>? then = null)
    {
        var middle = (min + max) / 2;
        m.Always(() => m.Block(m.Stone.Shade(0.84f + 0.24f * Rng.At(middle, 32)), min, max, 0, Edges.None, Faces.Bottom, -1, p =>
        {
            if (p.Y > min.Y + 0.01f && m.Close) p = new(Geo.Lerp(p.X, middle.X, 0.14f), p.Y - 0.018f * Rng.At(p, 33), Geo.Lerp(p.Z, middle.Z, 0.14f + 0.12f * Rng.At(p, 34)));
            return then is null ? p : then(p);
        }));
    }
}
