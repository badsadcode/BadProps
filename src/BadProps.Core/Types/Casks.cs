using System.Numerics;

namespace BadProps.Core.Types;

internal static class Casks
{
    internal static readonly ChoiceSetting Hoops = Setting.Choice("hoops", "Hoops", new("wood", "Bent wood", 0, 0.25f), new("iron", "Iron", 0.12f));
    internal static readonly Finish Water = new(Bands.Glass, new(0.23f, 0.36f, 0.40f));

    internal static Finish HoopFinish(Maker m) => m.Choice("hoops") == "iron" ? m.Iron : new Finish(Bands.Wood, m.Wood.Tint * 0.62f);

    public static readonly PropType Barrel = new("barrel", "Barrel", Category.Storage)
    {
        Size = new(0.62f, 0.86f, 0.62f), Min = new(0.2f, 0.25f, 0.2f), Max = new(1.4f, 1.8f, 1.4f), Budget = 360, Aliases = ["cask", "keg"],
        Settings =
        [
            Setting.Choice("inside", "Lid", new("closed", "Closed"), new("water", "Full of water", 2), new("empty", "Open and empty", 2)), Hoops,
            Setting.Number("belly", "Belly", 0.14f, 0, 0.3f, 0.01f, "How much wider it is in the middle"), Setting.Switch("tap", "Tap", false), Common.Wood,
        ],
        Make = m =>
        {
            float r = MathF.Min(m.W, m.D) / 2 - 0.006f, h = m.H, belly = m.Number("belly"), end = r * (1 - belly);
            const int staves = 14;
            float Radius(float y) { float t = y / h * 2 - 1; return Geo.Lerp(r, end, t * t); }
            float[] ys = [0, 0.22f, 0.5f, 0.78f, 1];
            m.Lathe(m.Boards, [.. ys.Select(t => new Vector2(Radius(t * h), t * h)), new(end - 0.02f, h), new(end - 0.028f, h - 0.035f)], staves, true, 50);
            string inside = m.Choice("inside");
            if (inside == "closed") m.Plate(new(m.Boards.Band, m.Boards.Tint), end - 0.026f, h - 0.034f, 12);
            else
            {
                float low = inside == "water" ? h * 0.86f : h * 0.12f;
                if (inside == "empty") m.Lathe(m.Boards.Shade(0.55f), [(end - 0.026f, h - 0.03f), (r - 0.03f, h / 2), (end - 0.03f, low)], staves, true, 80);
                m.Plate(inside == "water" ? Water : m.Boards.Shade(0.6f), (inside == "water" ? Radius(low) : end) - 0.026f, low, 12);
            }
            var hoop = HoopFinish(m);
            float tall = MathF.Min(0.05f, h * 0.055f);
            foreach (float t in (float[])[0.03f, 0.25f, 0.70f, 0.915f]) { float y = t * h; m.Hoop(hoop, Radius(y), y, Radius(y + tall), y + tall, staves); }
            if (m.On("tap"))
            {
                float y = h * 0.16f, z = Radius(y);
                m.Beam(m.Wood, new(0, y, z - 0.01f), new(0, y, z + 0.0f), Vector3.UnitY, 0.05f, 0.05f, 0.008f, Edges.AlongX);
            }
            m.Bump(new(-r, 0, -r), new(r, h, r), true);
            if (inside == "closed") m.Holds(new(0, h, 0), end * 1.4f, end * 1.4f, 1); else m.Use("open", new(0, h, 0), Vector3.UnitZ);
        },
    };

    /// <summary>What a bucket or tub can be full of. Unless somebody chooses, it is water.</summary>
    private static readonly ChoiceSetting Inside = Setting.Choice("inside", "Inside", new("water", "Water"), new("empty", "Nothing", 2), new("milk", "Milk", 2), new("coal", "Coal", 2), new("grain", "Grain", 2), new("ash", "Ash", 2));

    /// <summary>A level filling, or a heap of what can be heaped. Of an empty one it shows the floor.</summary>
    private static void Fill(Maker m, string what, Finish wall, float floor, float low, float full, float radius)
    {
        switch (what)
        {
            case "empty": m.Plate(wall.Shade(0.6f), floor, low, 10); break;
            case "water" or "milk": m.Plate(what == "water" ? Water : new(Bands.Glaze, new(1, 0.98f, 0.92f)), radius, full, 10); break;
            default:
                var f = what switch { "coal" => new Finish(Bands.Soot, new(1.7f, 1.7f, 1.8f)), "ash" => new(Bands.Plaster, new(0.56f, 0.55f, 0.54f)), _ => new(Bands.Burlap, new(1, 0.86f, 0.56f)) };
                m.Lathe(f, [(radius, full), (radius * 0.6f, full + radius * 0.16f), (0, full + radius * 0.24f)], 10, crease: 80, heap: true);
                break;
        }
    }

    public static readonly PropType Bucket = new("bucket", "Bucket", Category.Household)
    {
        About = "Its handle swings.",
        Mounts = [Mount.Floor, Mount.Surface],
        Size = new(0.34f, 0.50f, 0.32f), Min = new(0.14f, 0.18f, 0.14f), Max = new(0.7f, 0.9f, 0.7f), Budget = 300, Aliases = ["pail"],
        Settings = [Setting.Choice("kind", "Kind", new("staves", "Staves"), new("metal", "Iron", 2), new("leather", "Leather", 2)), Inside, Hoops, Setting.Choice("handle", "Handle", new("rope", "Rope", 0, 0.3f), new("iron", "Iron", 0.15f)), Common.Wood],
        Make = m =>
        {
            float r = MathF.Min(m.W / 2 - 0.022f, m.D / 2 - 0.006f), h = m.H * 0.60f, foot = r * 0.80f, ear = h + m.H * 0.09f;
            const int staves = 11;
            string kind = m.Choice("kind"), inside = m.Choice("inside");
            bool rope = m.Choice("handle") == "rope", staved = kind == "staves";
            float Radius(float y) => Geo.Lerp(foot, r, y / h);
            var wall = kind switch { "metal" => m.Iron.Shade(1.35f), "leather" => new(Bands.Leather, new(0.86f, 0.80f, 0.76f)), _ => m.Boards };
            // Under water nobody sees the lowest ring of the inside. The hoops get the same argument, because it also decides how many sides there are.
            Func<int, int, bool>? open = inside != "empty" && m.Close ? (row, _) => row == 3 : null;
            if (staved) m.Lathe(wall, [(foot, 0), (r, h), (r - 0.018f, h), (r - 0.024f, h * 0.55f), (foot - 0.016f, h * 0.06f)], staves, true, 50, open: open);
            else m.Lathe(wall, [(foot, 0), (r, h), (r - 0.007f, h), (r - 0.012f, h * 0.55f), (foot - 0.005f, h * 0.06f)], staves, false, 50, open: open, warp: kind == "leather" ? Sag : null);
            Fill(m, inside, wall, foot - 0.014f, h * 0.06f, h * 0.78f, Radius(h * 0.78f) - (staved ? 0.018f : 0.010f));
            if (staved)
            {
                var hoop = HoopFinish(m);
                foreach (float t in (float[])[0.10f, 0.72f]) Ring(hoop, t, t + 0.10f);
            }
            // A rolled rim, or one that is sewn on.
            else foreach (float t in (float[])[0.02f, 0.92f]) Ring(kind == "metal" ? wall : wall.Shade(0.72f), t, t + 0.07f);
            // Two staves stand up as ears, or something is riveted on.
            Maker.Sides(s => m.Always(() => m.Block(staved ? m.Wood : wall, new(s * (r - 0.009f) - 0.010f, h * 0.6f, -r * 0.17f), new(s * (r - 0.009f) + 0.010f, ear, r * 0.17f), 0.004f, Edges.Top, Faces.Bottom, 1)));
            float hinge = Geo.Lerp(h, ear, 0.5f), reach = r + 0.012f;
            m.Hinged("handle", new(0, hinge, 0), Vector3.UnitX, 95, 0, () => m.At(0, hinge, 0, () => m.Always(() => m.Bail(rope ? m.Rope : m.Iron, reach, m.H - hinge - (rope ? 0.012f : 0.008f), rope ? 0.011f : 0.007f))));
            m.Bump(new(-r, 0, -r), new(r, h, r), true);
            m.Use("open", new(0, h, 0), Vector3.UnitZ);

            void Ring(Finish f, float t0, float t1) => m.Lathe(f, [(Radius(t0 * h) + 0.004f, t0 * h), (Radius(t1 * h) + 0.004f, t1 * h)], staves, open: open);
            // Leather gives way a little.
            Vector3 Sag(Vector3 p) { float dent = 1 - 0.035f * (1 + MathF.Sin(MathF.Atan2(p.X, p.Z) * 3 + 1)) * MathF.Sin(MathF.Min(1, p.Y / h) * MathF.PI); return new(p.X * dent, p.Y, p.Z * dent); }
        },
    };

    public static readonly PropType Tub = new("tub", "Washtub", Category.Household)
    {
        About = "Low and wide, with two handles. For washing, or for whatever has to stand in water.",
        Size = new(0.80f, 0.40f, 0.72f), Min = new(0.35f, 0.18f, 0.32f), Max = new(1.8f, 0.9f, 1.6f), Budget = 330, Aliases = ["washtub", "wash_tub"],
        Settings = [Setting.Choice("inside", "Inside", new("water", "Water"), new("laundry", "Laundry"), new("empty", "Nothing", 2)), Hoops, Common.Cloth, Common.Wood],
        Make = m =>
        {
            float rx = m.W / 2 - 0.008f, rz = m.D / 2 - 0.008f, h = m.H * 0.80f, flare = 0.90f;
            const int staves = 14;
            string inside = m.Choice("inside");
            Func<int, int, bool>? open = inside != "empty" && m.Close ? (row, _) => row == 3 : null;
            // Oval, by stretching a round one.
            Vector3 Oval(Vector3 p) => p with { Z = p.Z * rz / rx };
            float Radius(float t) => rx * Geo.Lerp(flare, 1, t);
            m.Lathe(m.Boards, [(Radius(0), 0), (rx, h), (rx - 0.024f, h), (Radius(0.5f) - 0.028f, h * 0.5f), (Radius(0) - 0.022f, h * 0.10f)], staves, true, 50, warp: Oval, open: open);
            foreach (float t in (float[])[0.10f, 0.74f]) m.Lathe(HoopFinish(m), [(Radius(t) + 0.005f, t * h), (Radius(t + 0.1f) + 0.005f, (t + 0.1f) * h)], staves, warp: Oval, open: open);
            float level = inside == "empty" ? h * 0.10f : h * 0.74f, wide = Radius(level / h) - 0.026f;
            m.Lathe(inside == "empty" ? m.Boards.Shade(0.6f) : Water, [(wide, level), (0, level + 0.001f)], 12, crease: 90, heap: true, warp: Oval);
            if (inside == "laundry")
            {
                var random = m.Random("laundry");
                // Two pieces that float half under water, one of them over the edge.
                float a = random.Next() * 6;
                m.At(-rx * 0.30f, level, rz * 0.1f, () => m.Lathe(m.Cloth, [(rx * 0.44f, -0.01f), (rx * 0.36f, h * 0.12f), (rx * 0.12f, h * 0.17f), (0, h * 0.14f)], 9, crease: 90, warp: p => p with { Y = p.Y * (0.8f + 0.3f * MathF.Sin(p.X * 22 + p.Z * 13 + a)), Z = p.Z * 0.9f * rz / rx }));
                float x0 = rx * 0.18f, w = rx * 0.52f;
                m.Sheet(m.Linen, 4, 5, new(w, h), (u, v) =>
                {
                    // From the outside at the bottom, over the rim and into the water.
                    float x = x0 + u * w, rim = rz * MathF.Sqrt(MathF.Max(0.05f, 1 - x * x / (rx * rx))), fold = 0.012f * MathF.Sin(u * 11 + a);
                    return v < 0.5f ? new(x, Geo.Lerp(h * (0.42f + 0.08f * MathF.Sin(u * 5 + a)), h + 0.012f, v / 0.5f), MathF.Min(rim + 0.016f + fold * 0.3f, m.D / 2)) : new(x, Geo.Lerp(h + 0.012f, level + 0.004f, (v - 0.5f) / 0.5f), Geo.Lerp(rim + 0.008f, rim * 0.35f, (v - 0.5f) / 0.5f));
                });
            }
            // Two pairs of staves are longer and hold a grip.
            Maker.Sides(s => m.Always(() =>
            {
                float x = s * (rx - 0.012f), half = rz * 0.22f;
                foreach (int t in (int[])[-1, 1]) m.Block(m.Wood, new(x - 0.012f, h * 0.7f, t * half - rz * 0.05f), new(x + 0.012f, m.H * 0.96f, t * half + rz * 0.05f), 0, Edges.None, Faces.Bottom, 1);
                m.Block(m.Wood, new(x - 0.013f, m.H * 0.90f, -half * 1.4f), new(x + 0.013f, m.H, half * 1.4f), 0.005f, Edges.AlongZ, Faces.None, 2);
            }));
            m.Bump(new(-rx, 0, -rz), new(rx, h, rz));
            m.Use("open", new(0, h, 0), Vector3.UnitZ);
        },
    };
}
