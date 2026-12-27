using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Where hides, yarn and cloth are worked, and clay.</summary>
internal static class ClothStations
{
    private static readonly Era[] Eras = [Era.Medieval, Era.Fantasy];

    public static readonly PropType HideFrame = new("hide_frame", "Hide frame", Category.Workshop)
    {
        About = "A hide stretched with cords. Hide and cords are nodes of their own.",
        Size = new(1.5f, 1.7f, 0.5f), Min = new(0.8f, 0.9f, 0.26f), Max = new(2.6f, 2.6f, 1.0f), Budget = 230, Eras = Eras, Aliases = ["stretching_frame"],
        Settings = [Setting.Choice("hide", "Hide", new("raw", "Scraped"), new("fur", "With hair"), new("empty", "None", 2)), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, pole = MathF.Min(0.036f, m.W * 0.03f), px = x - 0.07f, low = m.H * 0.13f, high = m.H * 0.93f;
            var bark = m.Wood.Shade(0.88f);
            Maker.Sides(s =>
            {
                m.Always(() => m.Tube(bark, [new(s * px, 0.03f, 0), new(s * px, m.H, 0)], pole, 6, 0.85f, true));
                m.Always(() => m.Block(m.Wood, new(s * px - 0.05f, 0, -z), new(s * px + 0.05f, 0.07f, z), 0.010f, Edges.Top, Faces.Bottom, 2));
                m.Beam(m.Wood, new(s * px, 0.05f, -z * 0.80f), new(s * px, m.H * 0.40f, 0), Vector3.UnitX, 0.045f, 0.045f);
                m.Bump(new(s * px - 0.05f, 0, -z), new(s * px + 0.05f, m.H * 0.4f, z)); 
            });
            foreach (float y in (float[])[low, high]) m.Always(() => m.Tube(bark, [new(-x, y, pole * 1.4f), new(x, y, pole * 1.4f)], pole * 0.9f, 6, 0.9f, true));
            m.Bump(new(-x, low, -0.05f), new(x, m.H, 0.08f));
            m.Use("work", new(0, m.H * 0.55f, z), -Vector3.UnitZ);
            string kind = m.Choice("hide");
            if (kind == "empty") return;

            // Half the width from the hind legs at the bottom to the neck at the top.
            float mid = (low + high) / 2, tall = (high - low) / 2 * 0.80f, wide = px * 0.80f, depth = pole * 1.4f;
            (float W, float Y)[] line = [(0.62f, -1), (0.98f, -0.86f), (0.72f, -0.52f), (0.66f, 0), (0.74f, 0.42f), (0.96f, 0.78f), (0.52f, 0.90f), (0.26f, 1)];
            var random = m.Random("hide");
            float[] more = [.. line.Select(_ => random.Around(0.06f))];
            Vector3 At(float u, int row) => new((u * 2 - 1) * wide * (line[row].W + (u is > 0.3f and < 0.7f ? 0 : more[row] * (u < 0.5f ? 1 : -0.6f))), mid + tall * (line[row].Y - (row == 0 ? (1 - MathF.Abs(u * 2 - 1)) * -0.14f : 0)), depth + 0.012f * MathF.Sin(row * 1.7f + u * 5));
            var f = kind == "fur" ? new Finish(Bands.Leather, new(0.48f, 0.47f, 0.46f)) : Station.Hide;
            m.Loose("hide", new(0, high, depth), () =>
            {
                if (!m.Close)
                {
                    // From further away a plain outline has to do.
                    Vector3[] flat = [.. (((float X, float Y)[])[(-0.72f, -1), (0.72f, -1), (0.76f, 0.80f), (0.40f, 1), (-0.40f, 1), (-0.76f, 0.80f)]).Select(p => new Vector3(p.X * wide, mid + p.Y * tall, depth))];
                    m.Always(() => m.Face(f, flat)); m.Always(() => m.Face(Station.Hide.Shade(0.72f), [.. flat.Reverse()]));
                    return;
                }
                int up = line.Length - 1;
                m.Always(() => m.Sheet(f, 2, up, new(wide * 2, tall * 2), (u, v) => At(u, (int)MathF.Round(v * up))));
                m.Always(() => m.Sheet(Station.Hide.Shade(0.72f), 2, up, new(wide * 2, tall * 2), (u, v) => At(1 - u, (int)MathF.Round(v * up)) - new Vector3(0, 0, 0.002f)));
            });
            m.Loose("cords", new(0, high, depth), () =>
            {
                foreach (int s in (int[])[-1, 1])
                {
                    int u = s < 0 ? 0 : 1;
                    foreach (int row in (int[])[1, 3, 5]) Cord(At(u, row), new(s * px, At(u, row).Y + (row == 3 ? 0 : (row - 3) * 0.02f), 0));
                    Cord(At(u, 0), new(s * wide * 0.72f, low, depth)); Cord(At(u, 7), new(s * wide * 0.36f, high, depth)); Cord(At(u, 6), new(s * wide * 0.80f, high, depth));
                }
                void Cord(Vector3 a, Vector3 b) => m.Tube(m.Rope, [a, b], 0.006f, 3);
            });
        },
    };

    public static readonly PropType Vat = new("tanning_vat", "Tanning vat", Category.Workshop)
    {
        About = "For tanning and for dyeing. The liquid is a node of its own. Lowered into the ground by a third it looks dug in.",
        Size = new(1.15f, 1.25f, 1.05f), Min = new(0.5f, 0.6f, 0.45f), Max = new(2.4f, 2.0f, 2.4f), Budget = 270, Eras = Eras, Aliases = ["dye_vat"],
        Settings = [Station.Dye, Setting.Choice("over", "Over the rim", new("hide", "A hide"), new("cloth", "A cloth", 2), new("nothing", "Nothing", 2)), Common.Cloth, Common.Wood],
        Make = m =>
        {
            float r = MathF.Min(m.W / 2, m.D / 2) - 0.03f, rim = m.H * 0.62f, foot = r * 1.0f - 0.005f, top = r * 0.93f;
            var wide = Station.Staved(m, foot, top, 0, rim, 0.038f, 14);
            string inside = m.Choice("liquid"), over = m.Choice("over");
            var liquid = Station.Liquid(inside);
            float level = rim * (liquid is null ? 0.12f : 0.84f);
            if (liquid is { } drink) m.Loose("liquid", new(0, level, 0), () => m.Always(() => m.Plate(drink, wide(level) + 0.005f, level, 14)));
            else m.Always(() => m.Plate(m.Boards.Shade(0.6f), wide(level) + 0.005f, level, 14));
            if (over != "nothing")
            {
                // Out of the liquid, over the rim and down outside, on the right.
                float half = r * 0.36f, down = rim * 0.52f;
                Vector2[] way = [new(top - 0.10f, rim * 0.80f), new(top - 0.052f, rim + 0.004f), new(top - 0.016f, rim + 0.016f), new(top + 0.020f, rim - 0.006f), new(Geo.Lerp(top, foot, 0.35f) + 0.022f, rim - down * 0.6f), new(Geo.Lerp(top, foot, 0.6f) + 0.022f, rim - down)];
                var random = m.Random("over");
                float skew = random.Around(0.12f);
                m.Loose("draped", new(top, rim, 0), () => Camp.Double(m, over == "hide" ? Station.Hide.Shade(0.8f) : m.Cloth, 2, 5, new(half * 2, down * 1.6f), (u, v) =>
                {
                    int i = 5 - (int)MathF.Round(v * 5);
                    float a = (u * 2 - 1) * -0.34f * (1 - 0.18f * MathF.Sin(i * 2.1f + u * 3)) + skew;
                    float away = way[i].X * (i >= 3 ? 1.01f : 1);
                    return new(MathF.Cos(a) * away, way[i].Y - (i == 5 ? MathF.Abs(u * 2 - 1) * -0.05f * rim : 0), MathF.Sin(a) * away);
                }));
            }
            Vector3 dip = new(r * 0.15f, level - 0.02f, r * 0.10f), end = new(-r * 0.86f, m.H - 0.014f, -r * 0.30f);
            if (liquid is null) dip.Y = level + 0.02f;
            m.Loose("pole", dip, () => m.Always(() => m.Tube(m.Wood.Shade(1.1f), [dip, end], 0.021f, 6, 0.85f, true)));
            m.Use("work", new(0, rim, m.D / 2), -Vector3.UnitZ);
            m.Bump(new(-r, 0, -r), new(r, rim, r), true);
        },
    };

    public static readonly PropType Loom = new("loom", "Loom", Category.Household)
    {
        About = "Upright, with a half-woven cloth. Cloth, warp and beater are nodes of their own.",
        Size = new(1.5f, 1.8f, 0.7f), Min = new(0.8f, 1.0f, 0.36f), Max = new(2.8f, 2.6f, 1.2f), Budget = 280, Eras = Eras, Settings = [Setting.Number("woven", "How much is woven", 0.45f, 0, 0.7f, 0.05f), Common.Cloth, Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, post = MathF.Min(0.085f, m.W * 0.065f), px = x - post * 0.75f, low = m.H * 0.24f, high = m.H * 0.92f, beam = post * 0.62f, inner = (px - post) * 0.94f, back = -z * 0.35f;
            Maker.Sides(s =>
            {
                m.Always(() => m.Beam(m.Wood, new(s * px, 0.03f, back), new(s * px, m.H, back), Vector3.UnitZ, post, post, 0.009f, Edges.AlongX, Faces.Left));
                m.Always(() => m.Block(m.Wood, new(s * px - post * 0.6f, 0, -z), new(s * px + post * 0.6f, 0.075f, z), 0.010f, Edges.Top, Faces.Bottom, 2));
                m.Beam(m.Wood, new(s * px, 0.06f, z * 0.70f), new(s * px, low * 1.2f, back), Vector3.UnitX, post * 0.6f, post * 0.6f);
                m.Bump(new(s * px - post, 0, -z), new(s * px + post, 0.1f, z));
            });
            var lie = Matrix4x4.CreateRotationZ(-MathF.PI / 2);
            float front = back + beam;
            foreach (float y in (float[])[low, high]) m.At(lie * Matrix4x4.CreateTranslation(0, y, back), () => m.Always(() => m.Lathe(m.Wood.Shade(0.92f), [(beam, -x), (beam, x)], 8, true, top: true, bottom: true)));
            float done = Geo.Lerp(low, high, m.Number("woven")), t = 0.004f;
            var yarn = new Finish(Bands.Cloth, new(1, 0.95f, 0.84f));
            m.Loose("warp", new(0, high, front), () =>
            {
                // Every strand stands for a few threads.
                int strands = m.Level switch { 0 => 15, 1 => 9, _ => 6 };
                float w = inner * (m.Level == 2 ? 0.05f : 0.018f);
                for (int i = 0; i < strands; i++)
                {
                    float at = Geo.Lerp(-inner, inner, (i + 0.5f) / strands);
                    foreach (int side in (int[])[1, -1]) m.Always(() => m.Sheet(yarn.Shade(side > 0 ? 1 : 0.75f), 1, 1, new(w * 2, high - done), (u, v) => new(at + side * Geo.Lerp(-w, w, u), Geo.Lerp(done, high, v), front)));
                }
            });
            m.Loose("cloth", new(0, low, front), () =>
            {
                m.At(lie * Matrix4x4.CreateTranslation(0, low, back), () => m.Always(() => m.Lathe(m.Cloth, [(beam + 0.014f, -inner), (beam + 0.014f, inner)], 8, top: true, bottom: true)));
                if (done > low + beam)
                {
                    m.Always(() => m.Face(m.Cloth, new(-inner, low, front + t), new(inner, low, front + t), new(inner, done, front + t), new(-inner, done, front + t)));
                    m.Always(() => m.Face(m.Cloth.Shade(0.78f), new(inner, low, front - t), new(-inner, low, front - t), new(-inner, done, front - t), new(inner, done, front - t)));
                    if (m.Close) foreach (float s in (float[])[0.30f, 0.62f]) { float y = Geo.Lerp(low + beam, done, s), h = 0.022f; m.Face(m.Linen, new(-inner, y, front + t * 1.6f), new(inner, y, front + t * 1.6f), new(inner, y + h, front + t * 1.6f), new(-inner, y + h, front + t * 1.6f)); }
                }
            });
            // The rod that parts the warp, on two pegs, and the beater just above the cloth.
            float rod = Geo.Lerp(done, high, 0.62f);
            m.Tube(m.Wood.Shade(1.1f), [new(-px, rod, front + 0.05f), new(px, rod, front + 0.05f)], 0.016f, 5, ends: true);
            Maker.Sides(s => m.Block(m.Wood, new(s * px - 0.018f, rod - 0.034f, back + post * 0.4f), new(s * px + 0.018f, rod - 0.012f, front + 0.08f), 0, Edges.None, Faces.Back, 2));
            float beat = MathF.Min(done + m.H * 0.055f, rod - 0.07f);
            m.Sliding("beater", new(0, beat, front), -Vector3.UnitY, MathF.Max(0.02f, beat - done - 0.02f), 0, () => m.Always(() => m.Block(m.Wood.Shade(1.05f), new(-px + post * 0.4f, beat - 0.020f, front + 0.008f), new(px - post * 0.4f, beat + 0.024f, front + 0.030f), 0.006f, Edges.AlongX, Faces.None, 0)));
            m.Use("work", new(0, done, z), -Vector3.UnitZ);
            m.Bump(new(-x, low * 0.8f, back - 0.07f), new(x, m.H, front + 0.03f));
        },
    };

    public static readonly PropType Tailor = new("tailor_table", "Tailor's table", Category.Household)
    {
        About = "Cloth, shears and thread at one end, room for the work at the other.",
        Size = new(1.8f, 0.92f, 0.9f), Min = new(0.9f, 0.55f, 0.45f), Max = new(3.4f, 1.3f, 1.6f), Budget = 470, Eras = Eras, Settings = [Setting.Switch("shelf", "Shelf below", true), Common.Cloth, Common.Wood],
        Make = m =>
        {
            float x = m.W / 2 - 0.012f, z = m.D / 2 - 0.004f, high = 0.10f, top = m.H - high, u = MathF.Min(1, MathF.Min(m.D / 0.8f, m.W / 1.4f));
            Station.Table(m, x, z, top, 0.045f, 0.075f, m.On("shelf") ? m.H * 0.22f : 0);
            // The cloth comes from its roll and hangs over the left end.
            float wide = z * 0.74f, roll = 0.045f * u, start = -x * 0.30f, drop = m.H * 0.30f;
            m.Loose("cloth", new(-x, top, 0), () =>
            {
                m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(start, top + roll, 0), () => m.Always(() => m.Lathe(m.Cloth.Shade(0.94f), [(roll, -wide), (roll, wide)], 8, top: true, bottom: true)));
                Vector2[] way = [new(start, top + 0.005f), new(-x * 0.72f, top + 0.006f), new(-x + 0.004f, top + 0.006f), new(-x - 0.009f, top - 0.012f), new(-x - 0.006f, top - drop)];
                if (!m.Close)
                {
                    float edge = -x - 0.008f, on = top + 0.008f;
                    m.Always(() => m.Face(m.Cloth, new(edge, on, wide), new(start, on, wide), new(start, on, -wide), new(edge, on, -wide)));
                    m.Always(() => m.Face(m.Cloth, new(edge, top - drop, -wide), new(edge, top - drop, wide), new(edge, on, wide), new(edge, on, -wide)));
                }
                else m.Always(() => m.Sheet(m.Cloth, 3, 4, new(wide * 2, x + drop), (a, v) => { var p = way[4 - (int)MathF.Round(v * 4)]; return new(p.X, p.Y + (v < 0.1f ? 0.02f * MathF.Sin(a * 7) : 0), Geo.Lerp(-wide, wide, a)); }));
                m.Always(() => m.Face(m.Cloth.Shade(0.7f), new(-x - 0.003f, top - drop + 0.02f, wide), new(-x - 0.003f, top - drop + 0.02f, -wide), new(-x - 0.003f, top - 0.05f, -wide), new(-x - 0.003f, top - 0.05f, wide)));
            });
            var random = m.Random("tailor");
            m.Loose("shears", new(-x * 0.62f, top, z * 0.3f), () => m.At(Station.Lying(-x * 0.66f, top + 0.020f, z * 0.62f, 0.5f + random.Around(0.4f)), () => CraftTools.Shears.Build(m, "", new(0.30f * u, 0.085f * u, 0.022f, u))));
            Vector3[] threads = [new(0.95f, 0.30f, 0.24f), new(0.30f, 0.46f, 0.80f), new(1, 0.95f, 0.84f)];
            for (int i = 0; i < 3; i++)
            {
                float h = (i == 0 ? high : high * 0.8f) - 0.004f, r = 0.024f * u;
                m.At(start + roll + (0.06f + i * 0.055f) * u, top, -z * 0.80f + (i % 2) * 0.05f * u, () =>
                {
                    m.Lathe(new(Bands.Wood, new(0.9f, 0.8f, 0.68f), Bands.EndGrain), [(r, 0), (r, h * 0.12f), (r * 0.5f, h * 0.14f), (r * 0.5f, h * 0.88f), (r, h * 0.9f), (r, h)], 7, crease: 40, top: true);
                    m.Lathe(new(Bands.Rope, threads[i]), [(r * 0.86f, h * 0.14f), (r * 0.86f, h * 0.86f)], 7);
                });
            }
            float free = start + roll + 0.02f;
            m.Holds(new((free + x) / 2, top, z * 0.12f), (x - free) * 0.94f, m.D * 0.78f, 0.7f);
        },
    };

    public static readonly PropType Potter = new("potters_wheel", "Potter's wheel", Category.Workshop)
    {
        About = "The heavy wheel below is kicked. Wheel and clay turn around the same axle.",
        Size = new(0.95f, 0.98f, 0.85f), Min = new(0.5f, 0.55f, 0.45f), Max = new(1.8f, 1.5f, 1.6f), Budget = 440, Eras = Eras,
        Settings = [Setting.Choice("clay", "On the wheel", new("pot", "A pot"), new("lump", "A lump of clay"), new("nothing", "Nothing", 2)), Common.Wood],
        Make = m =>
        {
            string clay = m.Choice("clay");
            float x = m.W / 2, z = m.D / 2, shelf = m.H * 0.66f, head = m.H * 0.735f, leg = 0.065f, r = MathF.Min(x, z) * 0.46f, fly = MathF.Min(x, z) * 0.78f, low = m.H * 0.10f;
            Maker.Sides(s =>
            {
                Maker.Sides(t => m.Always(() => m.SquareLeg(new(s * (x - leg / 2), 0, t * (z - leg / 2)), new(s * (x - leg / 2), shelf, t * (z - leg / 2)), leg)));
                m.Always(() => m.Block(m.Wood, new(s * (x - leg * 0.5f) - 0.018f, shelf - 0.10f, -z + leg), new(s * (x - leg * 0.5f) + 0.018f, shelf - 0.02f, z - leg), 0, Edges.None, Faces.Front | Faces.Back, 2));
                // Boards beside the wheel for tools and pots.
                m.Always(() => m.Block(m.Wood, new(s < 0 ? -x : r * 1.12f, shelf - 0.02f, -z), new(s < 0 ? -r * 1.12f : x, shelf + 0.012f, z), 0.006f, Edges.Top, Faces.None, 2));
            });
            m.Always(() => m.Block(m.Wood, new(-x + leg, shelf - 0.09f, -z + 0.008f), new(x - leg, shelf - 0.02f, -z + 0.044f), 0, Edges.None, Faces.Left | Faces.Right, 0));
            m.Block(m.Wood, new(-x + leg * 0.4f, 0.004f, -0.05f), new(x - leg * 0.4f, 0.044f, 0.05f), 0.006f, Edges.Top, Faces.Bottom, 0);
            m.Hinged("wheel", new(0, head, 0), Vector3.UnitY, 360, 0, () =>
            {
                m.Always(() => m.Lathe(m.Wood.Shade(0.86f), [(0, low), (fly, low), (fly, low + m.H * 0.07f), (0.04f, low + m.H * 0.075f)], 12, crease: 40));
                m.Always(() => m.Lathe(m.Iron, [(0.022f, 0.044f), (0.022f, head - 0.035f)], 6));
                m.Always(() => m.Lathe(m.Wood.Shade(1.05f), [(0, head - 0.035f), (r, head - 0.035f), (r, head), (0, head)], 12, crease: 40));
            });
            if (clay != "nothing")
                m.Hinged("clay", new(0, head, 0), Vector3.UnitY, 360, 0, () =>
                {
                    float h = m.H - head, w = MathF.Min(r * 0.70f, h * 0.55f);
                    var wet = new Finish(Bands.Clay, new(0.78f, 0.72f, 0.68f));
                    if (clay == "pot") m.At(0, head, 0, () => m.Always(() => m.Lathe(wet, [(w * 0.62f, 0), (w, h * 0.36f), (w * 0.90f, h * 0.66f), (w * 0.58f, h * 0.86f), (w * 0.70f, h), (w * 0.60f, h * 0.99f), (w * 0.48f, h * 0.84f), (0, h * 0.74f)], 11, crease: 60)));
                    else m.At(0, head, 0, () => m.Always(() => m.Lathe(wet, [(w * 0.95f, 0), (w * 0.86f, h * 0.28f), (w * 0.40f, h * 0.50f), (0, h * 0.54f)], 10, crease: 80)));
                });
            Maker.Sides(s => m.Holds(new(s * (x + r * 1.12f) / 2, shelf + 0.012f, 0), (x - r * 1.12f) * 0.92f, m.D * 0.9f, 0.5f));
            m.Use("work", new(0, head, z), -Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, shelf, z));
        },
    };
}
