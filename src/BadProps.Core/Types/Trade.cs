using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>For selling, and for fishing with a rod.</summary>
internal static class Trade
{
    private static readonly Era[] Eras = [Era.Medieval, Era.Fantasy];

    /// <summary>A balance with its foot at the origin. The beam swings.</summary>
    private static void Balance(Maker m, float w, float h, float d)
    {
        var f = m.Metal.Shade(1.5f);
        float pan = MathF.Min(d * 0.48f, w * 0.23f), arm = w / 2 - pan, axis = h * 0.90f, hang = h * 0.20f, foot = MathF.Min(d * 0.42f, w * 0.20f), rod = MathF.Max(h * 0.018f, 0.004f);
        m.Always(() => m.Lathe(m.Wood, [(foot, 0), (foot, h * 0.05f), (foot * 0.72f, h * 0.085f)], 9, crease: 40, top: true));
        m.Always(() => m.Lathe(f, [(rod * 1.8f, h * 0.08f), (rod * 1.1f, h * 0.16f), (rod * 1.1f, h * 0.86f), (rod * 2.2f, axis), (0, h)], 6, crease: 60));
        m.Hinged("beam", new(0, axis, 0), Vector3.UnitZ, 12, 0, () =>
        {
            m.Always(() => m.Beam(f, new(-arm, axis, rod * 1.8f), new(arm, axis, rod * 1.8f), Vector3.UnitZ, rod * 2.6f, rod * 1.4f));
            Maker.Sides(s =>
            {
                for (int i = 0; i < 3; i++) { float a = MathF.Tau * i / 3 + 0.5f; m.Tube(f, [new(s * arm, axis, rod * 1.8f), new(s * arm + MathF.Sin(a) * pan * 0.94f, hang, MathF.Cos(a) * pan * 0.94f)], rod * 0.36f, 3); }
                m.At(s * arm, hang - h * 0.07f, 0, () => { m.Always(() => m.Lathe(f, [(0, 0), (pan * 0.62f, h * 0.012f), (pan, h * 0.07f)], 9, crease: 80)); m.Always(() => m.Lathe(f.Shade(0.8f), [(pan * 0.995f, h * 0.07f), (pan * 0.60f, h * 0.022f), (0, h * 0.014f)], 9, crease: 80)); });
            });
        });
    }

    public static readonly PropType Scales = new("scales", "Scales", Category.Household)
    {
        About = "The beam swings around its middle.",
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.42f, 0.38f, 0.18f), Min = new(0.2f, 0.18f, 0.09f), Max = new(1.0f, 1.0f, 0.5f), Budget = 360, Eras = Eras, Aliases = ["balance"], Settings = [Setting.Switch("weights", "Weights", true), Common.Metal, Common.Wood],
        Make = m =>
        {
            Balance(m, m.W, m.H, m.D);
            if (m.On("weights"))
                for (int i = 0; i < 3; i++) { float r = MathF.Min(m.W, m.D * 2) * (0.042f - i * 0.009f); m.At((i - 0.6f) * m.W * 0.10f, 0, m.D / 2 - r - 0.002f, () => m.Lathe(m.Iron, [(r, 0), (r, r * 1.5f), (r * 0.4f, r * 1.7f), (r * 0.5f, r * 2.1f)], 6, crease: 40, top: true)); }
        },
    };

    public static readonly PropType Counter = new("trade_counter", "Trade counter", Category.Household)
    {
        About = "Buyers stand in front, the seller behind it, where the shelves are. The lid of the money box opens.",
        Size = new(1.7f, 1.32f, 0.65f), Min = new(0.9f, 0.8f, 0.4f), Max = new(3.4f, 1.9f, 1.2f), Budget = 700, Eras = Eras, Aliases = ["shop_counter"],
        Settings = [Setting.Switch("scales", "Scales", true), Setting.Switch("money", "Money box", true), Common.Metal, Common.Wood],
        Make = m =>
        {
            bool scales = m.On("scales"), money = m.On("money");
            float x = m.W / 2, z = m.D / 2, high = MathF.Min(m.H * 0.29f, 0.42f), top = m.H - (scales ? high : money ? 0.15f : 0), thick = 0.05f, side = 0.04f, bx = x - 0.05f, front = z - 0.045f, under = top - thick;
            m.Always(() => m.Planking(new(-x, under, -z), new(x, top, z), 0, 2, 2, 0.010f, Edges.Top));
            Maker.Sides(s => m.Always(() => m.Block(m.Wood, new(s > 0 ? bx - side : -bx, 0, -z + 0.03f), new(s > 0 ? bx : -bx + side, under, front - 0.03f), 0.005f, Edges.AlongY, Faces.Top | Faces.Bottom, 1)));
            m.Always(() => m.Planking(new(-bx, 0.06f, front - 0.03f), new(bx, under, front), 1, 0, Math.Clamp((int)(m.W / 0.22f), 4, 10), 0.006f, Edges.AlongY));
            // A plinth and a rail in front.
            foreach (var (a, b) in ((float, float)[])[(0, 0.10f), (under - 0.09f, under)]) m.Block(m.Wood.Shade(0.88f), new(-bx - 0.012f, a, front - 0.005f), new(bx + 0.012f, b, front + 0.018f), 0.006f, Edges.AlongX, Faces.Back, 0);
            foreach (float t in (float[])[0.12f, 0.54f])
            {
                float y = under * t;
                m.Block(m.Wood, new(-bx + side, y - 0.022f, -z + 0.05f), new(bx - side, y, front - 0.03f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Front, 0);
                m.Holds(new(0, y, -0.01f), (bx - side) * 1.92f, m.D * 0.76f, under * 0.38f);
            }
            float u = MathF.Min(1, m.D / 0.65f), left = -x, right = x;
            if (scales) { float w = MathF.Min(0.44f * u, m.W * 0.30f); m.At(-x + w / 2 + 0.05f, top, 0, () => Balance(m, w, high, w * 0.42f)); left += w + 0.09f; }
            if (money)
            {
                float hw = 0.13f * u, hd = 0.085f * u, tall = 0.10f, cx = x - hw - 0.06f, cz = -z * 0.35f;
                m.Loose("money_box", new(cx, top, cz), () =>
                {
                    m.Always(() => m.Block(m.Wood.Shade(0.7f), new(cx - hw, top, cz - hd), new(cx + hw, top + tall, cz + hd), 0.004f, Edges.AlongY, Faces.Bottom | Faces.Top, 0));
                    m.Always(() => m.Face(m.Soot, new(cx - hw, top + tall - 0.012f, cz + hd), new(cx + hw, top + tall - 0.012f, cz + hd), new(cx + hw, top + tall - 0.012f, cz - hd), new(cx - hw, top + tall - 0.012f, cz - hd)));
                    if (m.Close) for (int i = 0; i < 4; i++) { float a = i * 1.9f; m.At(cx + MathF.Sin(a) * hw * 0.5f, top + tall - 0.012f, cz + MathF.Cos(a) * hd * 0.5f, () => m.Lathe(new(Bands.Metal, new(1, 0.74f, 0.30f)), [(0.022f * u, 0), (0.022f * u, 0.006f)], 7, top: true)); }
                });
                // It opens towards the seller, so the hinge is in front.
                m.Hinged("money_lid", new(cx, top + tall, cz + hd), Vector3.UnitX, 100, 0, () =>
                {
                    m.Always(() => m.Block(m.Wood.Shade(0.7f), new(cx - hw - 0.004f, top + tall + 0.0005f, cz - hd - 0.004f), new(cx + hw + 0.004f, top + tall + 0.032f, cz + hd + 0.004f), 0.008f, Edges.Top, Faces.None, 0));
                    foreach (float at in (float[])[-0.55f, 0.55f]) m.Block(m.Metal, new(cx + at * hw - 0.010f, top + tall + 0.002f, cz - hd - 0.007f), new(cx + at * hw + 0.010f, top + tall + 0.035f, cz + hd + 0.007f), 0, Edges.None, Faces.Bottom, 2);
                });
                right -= hw * 2 + 0.10f;
            }
            m.Holds(new((left + right) / 2, top, 0), (right - left) * 0.96f, m.D * 0.9f, 0.8f);
            m.Use("work", new(0, top, -z), Vector3.UnitZ);
            m.Use("buy", new(0, top, z), -Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, top, z));
        },
    };

    public static readonly HandTool Rod = new("fishing_rod", "Fishing rod", 2.1f, 0.12f, 0.05f, 160, [new("wood", "Wooden rod"), new("cane", "Cane", 0.3f)], (m, kind, r) =>
    {
        float t = r.T / 2, x = r.B / 2, back = -x + t * 0.9f;
        var f = kind == "cane" ? new Finish(Bands.Wood, new(1, 0.88f, 0.56f), Bands.EndGrain) : m.Wood.Shade(1.05f);
        m.Always(() => m.Lathe(f, [(t * 0.62f, 0), (t * 0.52f, r.L * 0.25f), (t * 0.38f, r.L * 0.6f), (t * 0.14f, r.L)], 6, true, 70, bottom: true, top: true, warp: p => p with { X = p.X + back }));
        m.Always(() => m.Lathe(new(Bands.Leather, new(0.55f, 0.42f, 0.36f)), [(t * 0.72f, r.L * 0.06f), (t * 0.68f, r.L * 0.20f)], 6, warp: p => p with { X = p.X + back }));
        // Rings where the line is tied on, and the cane has its knots.
        foreach (float at in (float[])[0.36f, 0.56f, 0.76f]) m.Lathe(kind == "cane" ? f.Shade(0.7f) : m.Rope, [(t * Geo.Lerp(0.66f, 0.30f, at), r.L * at), (t * Geo.Lerp(0.66f, 0.30f, at), r.L * at + 0.014f * r.S)], 5, warp: p => p with { X = p.X + back });
        // The line is wound up: from the tip back to a peg, with float and hook.
        var line = new Finish(Bands.Cloth, new(0.95f, 0.92f, 0.84f));
        float peg = r.L * 0.24f, bob = r.L * 0.42f, fx = x - t * 0.62f;
        m.Tube(line, [new(back, r.L * 0.985f, 0), new(fx * 0.5f, r.L * 0.72f, 0), new(fx, bob, 0), new(fx * 0.7f, peg, 0)], 0.0022f * r.S, 3);
        m.At(fx, bob, 0, () => m.Lathe(new(Bands.Glaze, new(0.90f, 0.20f, 0.14f)), [(0, -t * 1.5f), (t * 0.62f, -t * 0.2f), (t * 0.4f, t * 0.9f), (0, t * 1.6f)], 6, crease: 70));
        m.Tube(m.Metal, [new(fx * 0.7f, peg + 0.004f, 0), new(fx * 0.62f, peg - 0.04f * r.S, 0), new(fx * 0.25f, peg - 0.05f * r.S, 0), new(fx * 0.18f, peg - 0.026f * r.S, 0)], 0.0028f * r.S, 3);
    }) { Eras = [Era.Medieval, Era.Fantasy], Aliases = ["rod"], Hand = 0.13f, Butt = 0.012f };

    public static readonly PropType Bait = new("bait_bucket", "Bait bucket", Category.Harbour)
    {
        About = "A small bucket of earth with worms, or of small fish.",
        Mounts = [Mount.Floor, Mount.Surface], Size = new(0.24f, 0.30f, 0.23f), Min = new(0.12f, 0.14f, 0.12f), Max = new(0.6f, 0.7f, 0.6f), Budget = 300, Eras = Eras, Settings = [Setting.Choice("bait", "Bait", new("worms", "Worms"), new("fish", "Small fish"), new("empty", "None", 2)), Common.Wood],
        Make = m =>
        {
            float r = MathF.Min(m.W, m.D) / 2 - 0.012f, h = m.H * 0.62f, foot = r * 0.80f;
            var wide = Station.Staved(m, foot, r, 0, h, r * 0.09f, 11);
            string bait = m.Choice("bait");
            float level = h * (bait == "empty" ? 0.12f : 0.76f);
            m.Always(() => m.Plate(bait == "worms" ? new(Bands.Clay, new(0.34f, 0.24f, 0.18f)) : bait == "fish" ? Station.Liquid("water")! : m.Boards.Shade(0.6f), wide(level) + 0.003f, level, 11));
            var random = m.Random("bait");
            if (bait != "empty")
                m.Loose("bait", new(0, level, 0), () =>
                {
                    for (int i = 0; i < 5; i++)
                    {
                        float a = i * 1.26f + random.Next() * 0.7f, far = r * random.Between(0.18f, 0.44f), turn = random.Next() * 6, w = r * 0.28f;
                        m.At(Geo.Place(MathF.Sin(a) * far, level, MathF.Cos(a) * far, turn), () =>
                        {
                            if (bait == "worms") m.Tube(new(Bands.Clay, new(0.95f, 0.55f, 0.50f)), [new(-w, -0.002f, 0), new(-w * 0.4f, r * 0.10f, w * 0.4f), new(w * 0.3f, r * 0.05f, -w * 0.3f), new(w, r * 0.02f, w * 0.2f)], r * 0.050f, 4, 0.7f, true);
                            else m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(0, r * 0.05f, -w * 1.4f), () => m.Lathe(new(Bands.Glaze, new Vector3(0.62f, 0.70f, 0.76f) * random.Between(0.85f, 1.1f)), [(0, 0), (w * 0.34f, w * 1.0f), (w * 0.08f, w * 2.2f), (w * 0.32f, w * 2.8f)], 5, crease: 80, warp: p => p with { X = p.X * 0.6f }));
                        });
                    }
                });
            m.At(0, h * 0.92f, 0, () => m.Always(() => m.Bail(m.Rope, r * 0.97f, m.H - h * 0.92f - 0.006f, 0.0055f)));
            m.Use("open", new(0, h, 0), Vector3.UnitZ);
        },
    };
}
