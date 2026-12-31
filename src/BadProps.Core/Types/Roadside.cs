using System.Numerics;
using static BadProps.Core.Types.Modern;

namespace BadProps.Core.Types;

/// <summary>What stands along the streets of a town.</summary>
internal static class Roadside
{
    public static readonly PropType Sign = Type("road_sign", "Road sign", Category.Street, V(0.7f, 2.4f, 0.1f), 230, "Its face is blank, so that a game can put a picture there.", [Setting.Choice("shape", "Shape", new("round", "Round"), new("triangle", "Triangle"), new("square", "Rectangle"), new("arrow", "Direction board")), Common.Paint(2, "red", "blue", "yellow", "green")], m =>
    {
        float x = m.W / 2, h = m.H, z = m.D / 2, r = MathF.Min(0.03f, z * 0.6f), front = r + 0.004f, back = -r;
        var f = m.Painted(Bands.Paint);
        var white = m.Coat("white");
        string shape = m.Choice("shape");
        float tall = MathF.Min(m.W, h * 0.36f), y = h - tall / 2;
        if (shape == "arrow") { tall = MathF.Min(m.W * 0.45f, h * 0.2f); y = h - tall / 2 - 0.02f; }
        m.Lump("post_lower", 2, () => m.Always(() => m.Pillar(Maker.Steel, 0, 0, 0, r, h * 0.5f, 7)));
        m.Lump("post_upper", 2, () => m.Always(() => m.Pillar(Maker.Steel, 0, h * 0.5f, 0, r, h * 0.49f - (shape is "round" or "triangle" ? tall * 0.1f : 0), 7)));
        m.Lump("sign", 1, () => m.Always(() =>
        {
            float t = MathF.Min(0.012f, z * 0.2f);
            switch (shape)
            {
                case "round": Round(f, 24, tall / 2, y, 0); if (m.Level < 2) Round(white, 24, tall * 0.41f, y, t); Rectangle(tall * 0.56f, tall * 0.56f, y); break;
                case "triangle": Round(f, 3, tall * 0.575f, y - tall * 0.075f, 0); if (m.Level < 2) Round(white, 3, tall * 0.42f, y - tall * 0.075f, t); Rectangle(tall * 0.30f, tall * 0.30f, y - tall * 0.12f); break;
                case "square": m.Box(f, -x, y - tall / 2, front, x, y + tall / 2, front + t); Rectangle(m.W * 0.9f, tall * 0.9f, y); break;
                default:
                    // A board with a point on the right.
                    float a = x * 0.7f, lo = y - tall / 2, hi = y + tall / 2, z0 = front, z1 = front + t;
                    Vector3[] rim = [new(-x, lo, z1), new(a, lo, z1), new(x, y, z1), new(a, hi, z1), new(-x, hi, z1)];
                    m.Patch(f, rim);
                    m.Patch(f, [.. rim.Reverse().Select(p => p with { Z = z0 })]);
                    for (int i = 0; i < 5; i++) { Vector3 p = rim[i], q = rim[(i + 1) % 5]; m.Patch(f, p with { Z = z0 }, q with { Z = z0 }, q, p); }
                    Rectangle((x + a) * 0.94f, tall * 0.8f, y, (a - x) / 2);
                    break;
            }
            void Round(Finish paint, int sides, float radius, float middle, float lift) => m.Lying(false, 0, middle, front + lift, () => m.Lathe(paint, [(radius, 0), (radius, t)], m.Level > 0 && sides > 12 ? 12 : Math.Min(sides, 18), top: true, bottom: true));
            void Rectangle(float w, float high, float middle, float off = 0) => m.Blank("label", new(0, high, 0), new(off - w / 2, middle - high / 2, front + t * 2.3f), new(off + w / 2, middle - high / 2, front + t * 2.3f));
        }));
        if (m.Close) m.Lump("clamps", 0.2f, () => { foreach (int s in (int[])[-1, 1]) m.Box(Maker.Steel, -r * 1.8f, y + s * tall * 0.2f - 0.02f, back - 0.004f, r * 1.8f, y + s * tall * 0.2f + 0.02f, front); });
        m.Weighs(12 * h / 2.4f, Material.Metal, @fixed: true);
        m.Bump(new(-r, 0, -r), new(r, h, r), true);
        m.Bump(new(-x, y - tall / 2, -r), new(x, y + tall / 2, z));
    }, breaks: true, bend: 0.9f, max: V(1.8f, 3.6f, 0.2f));

    public static readonly PropType Cone = Type("traffic_cone", "Traffic cone", Category.Street, V(0.35f, 0.7f, 0.35f), 160, "In a place wider than 1 m there is a row of them.", [Setting.Switch("fallen", "One has fallen over", false)], m =>
    {
        int n = Math.Clamp((int)MathF.Round(m.W / 0.9f), 1, 5);
        float one = m.W / n, r = MathF.Min(MathF.Min(m.D, one) / 2, m.H * 0.32f), h = m.H;
        var orange = Maker.Pvc(0.88f, 0.34f, 0.12f).Shade(m.Random("sun").Between(0.9f, 1.05f));
        var random = m.Random("row");
        int fallen = m.On("fallen") && n > 1 ? (int)(random.Next() * n) : -1;
        for (int i = 0; i < n; i++)
        {
            float x = (i + 0.5f) * one - m.W / 2, z = n == 1 ? 0 : random.Around(MathF.Max(0, m.D / 2 - r) * 0.8f), spare = n == 1 ? 0 : MathF.Max(0, one / 2 - r) * 0.5f;
            // A fallen one lies on the edge of its foot and its tip.
            float lean = MathF.Atan2(r * 0.87f, h);
            var place = Matrix4x4.CreateTranslation(x + random.Around(spare), 0, z);
            if (i == fallen && one > h * 0.7f) place = Matrix4x4.CreateTranslation(0, -h / 2, 0) * Matrix4x4.CreateRotationZ(-MathF.PI / 2 - lean) * Matrix4x4.CreateTranslation(x * 0.9f, r * 0.13f + h / 2 * MathF.Sin(lean) + 0.01f, z * 0.3f);
            m.At(place, () =>
            {
                m.Always(() => m.Box(Maker.Rubber, -r, 0, -r, r, h * 0.05f, r, 0, i == fallen ? Faces.None : Faces.Bottom));
                float R(float t) => Geo.Lerp(r * 0.74f, r * 0.13f, t);
                (float From, float To, Finish F)[] rings = m.Level == 2 ? [(0, 1, orange)] : [(0, 0.38f, orange), (0.38f, 0.58f, m.Molded("white")), (0.58f, 0.72f, orange), (0.72f, 0.82f, m.Molded("white")), (0.82f, 1, orange)];
                foreach (var (a, b, f) in rings) m.Always(() => m.Lathe(f, [(R(a), h * (0.05f + a * 0.95f)), (R(b), h * (0.05f + b * 0.95f))], n > 1 ? 8 : 12, top: b == 1));
            });
        }
        m.Weighs(4 * n * h / 0.7f, Material.Plastic, floats: true);
        m.Bump(new(-m.W / 2, 0, -r), new(m.W / 2, h * 0.9f, r));
    }, max: V(4.5f, 1, 0.8f));

    public static readonly PropType Barricade = Type("road_barricade", "Road barricade", Category.Street, V(1.5f, 1.1f, 0.6f), 140, "Folds up. A lamp warns at night.", [Setting.Choice("boards", "Boards", new("two", "Two"), new("one", "One, wide")), Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, top = h * 0.88f, t = 0.04f;
        var f = m.Coat("white");
        foreach (int s in (int[])[-1, 1])
            foreach (int k in (int[])[-1, 1])
                m.Lump($"leg_{(s < 0 ? "left" : "right")}_{(k < 0 ? "back" : "front")}", 1, () => m.Always(() => m.Beam(f, new(s * (x - 0.10f), 0.015f, k * (z - 0.02f)), new(s * (x - 0.10f), top, k * 0.022f), Vector3.UnitX, t, t * 0.8f)));
        (float, float)[] boards = m.Choice("boards") == "two" ? [(0.68f, 0.88f), (0.36f, 0.54f)] : [(0.52f, 0.88f)];
        int i = 0;
        foreach (var (a, b) in boards)
        {
            float at = Geo.Lerp(z - 0.02f, 0.022f, (a + b) / 2 / 0.88f) + t * 0.45f, lean = MathF.Atan2(z - 0.04f, top);
            m.Lump("board_" + ++i, 2, () => m.At(Matrix4x4.CreateRotationX(-lean) * Matrix4x4.CreateTranslation(0, h * (a + b) / 2, at), () =>
            {
                float tall = h * (b - a) / 2;
                m.Always(() => m.Box(f, -x, -tall, 0, x, tall, 0.018f));
                m.Always(() => m.Front(Maker.Striped, -x, -tall, x, tall, 0.020f, 0, m.W / 1.6f));
            }));
        }
        m.Lump("lamp", 0.4f, () =>
        {
            float at = -x + 0.2f;
            m.Box(Maker.Rubber, at - 0.05f, h * 0.86f, -0.03f, at + 0.05f, h * 0.905f, 0.03f);
            m.Lamp("glow", V(at - 0.04f, h * 0.905f, -0.025f), V(at + 0.04f, h, 0.025f), "amber", m.On("lit"), 3);
        });
        m.Weighs(14 * m.W / 1.5f, Material.Wood, floats: true);
        m.Bump(new(-x, 0, -z * 0.7f), new(x, top, z * 0.7f));
    }, breaks: true);

    public static readonly PropType Bin = Type("rubbish_bin", "Rubbish bin", Category.Street, V(0.6f, 1.1f, 0.7f), 420, "One on a post, one with wheels, or a dented can. The lids open.", [Setting.Choice("kind", "Kind", new("wheelie", "With wheels"), new("street", "Street bin"), new("can", "Metal can")), Common.Paint(4, "green", "blue", "grey", "black"), Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, open = m.Number("open");
        string kind = m.Choice("kind");
        if (kind == "wheelie")
        {
            var f = m.Painted(Bands.Plastic);
            float rim = h * 0.90f, t = 0.012f, low = h * 0.06f, fx = x * 0.96f, fz = z * 0.90f;
            // Narrower at its foot.
            Vector3 Taper(Vector3 p) { float k = Geo.Lerp(0.78f, 1, (p.Y - low) / (rim - low)); return new(p.X * k, p.Y, Geo.Lerp(p.Z * k * 0.95f - z * 0.05f, p.Z, (p.Y - low) / (rim - low))); }
            foreach (int s in (int[])[-1, 1])
            {
                m.Always(() => m.Box(f, s * fx, low, -fz, s * (fx - t), rim, fz, 0, Faces.Bottom, Taper));
                m.Always(() => m.Box(f, -fx + t, low, s * fz, fx - t, rim, s * (fz - t), 0, Faces.Left | Faces.Right | Faces.Bottom, Taper));
                { float r = MathF.Min(h * 0.10f, z * 0.3f); m.Wheel(s * (x * 0.74f), r, -z + r, r, 0.05f); }
            }
            m.Always(() => m.Box(f.Shade(0.6f), -fx + t, low, -fz + t, fx - t, low + t, fz - t, 0, Faces.Left | Faces.Right, Taper));
            if (m.Level < 2) m.Box(f, -x, rim - 0.05f, z * 0.90f, x, rim, z * 0.96f, 0, Faces.Back);
            m.Hinged("lid", new(0, rim, -z * 0.90f), -Vector3.UnitX, 110, open, () => { m.Always(() => m.Box(f.Shade(0.88f), -x, rim, -z * 0.90f, x, h, z, 0.02f, Faces.None, p => p.Y > rim + 0.02f && p.Z > 0 ? p with { Y = rim + (p.Y - rim) * 0.55f } : p)); m.Bump(new(-x, rim, -z * 0.9f), new(x, h, z), moves: true); });
            m.Tube(f, [new(-x * 0.7f, rim - 0.06f, -z * 0.90f), new(-x * 0.7f, rim - 0.03f, -z * 0.975f), new(x * 0.7f, rim - 0.03f, -z * 0.975f), new(x * 0.7f, rim - 0.06f, -z * 0.90f)], 0.011f, 4);
            m.Weighs(13 * m.W * h * m.D / 0.46f, Material.Plastic, floats: true);
            m.Bump(new(-x, 0, -z), new(x, rim, z));
        }
        else if (kind == "can")
        {
            var f = Maker.Steel;
            float r = MathF.Min(x, z) * 0.94f, rim = h * 0.86f;
            var dent = m.Random("dents");
            float a0 = dent.Next() * MathF.Tau, y0 = dent.Between(0.3f, 0.6f) * h, deep = dent.Between(0.05f, 0.12f) * r;
            Vector3 Dented(Vector3 p) { float a = MathF.Atan2(p.X, p.Z), d = MathF.Max(0, MathF.Cos(a - a0) - 0.5f) * 2 * MathF.Max(0, 1 - MathF.Abs(p.Y - y0) / (h * 0.4f)); return new(p.X * (1 - deep / r * d), p.Y, p.Z * (1 - deep / r * d)); }
            m.Always(() => m.Lathe(f, [(r * 0.86f, 0), (r * 0.90f, h * 0.28f), (r * 0.93f, h * 0.56f), (r * 0.96f, rim)], 12, true, crease: 70, warp: Dented));
            m.Always(() => m.Lathe(f.Shade(0.5f), [(r * 0.95f, rim), (r * 0.85f, 0.02f), (0, 0.02f)], 12, crease: 50, warp: Dented));
            m.Hinged("lid", new(0, rim, -r * 0.94f), -Vector3.UnitX, 100, open, () => { m.Always(() => m.Lathe(f, [(r, rim - 0.01f), (r, rim + h * 0.03f), (r * 0.6f, rim + h * 0.08f), (0, rim + h * 0.09f)], 12, crease: 40)); m.Always(() => m.Lathe(f.Shade(0.6f), [(0, rim + h * 0.03f), (r, rim - 0.01f)], 12)); m.Rod(f, 0.009f, new(-r * 0.25f, rim + h * 0.075f, 0), new(-r * 0.2f, h - 0.012f, 0), new(r * 0.2f, h - 0.012f, 0), new(r * 0.25f, rim + h * 0.075f, 0)); });
            foreach (int s in (int[])[-1, 1]) m.Tube(f, [new(s * r * 0.92f, h * 0.62f, -0.07f), new(s * (r * 0.94f + 0.02f), h * 0.60f, -0.06f), new(s * (r * 0.94f + 0.02f), h * 0.60f, 0.06f), new(s * r * 0.92f, h * 0.62f, 0.07f)], 0.008f, 3);
            m.Weighs(9 * h / 1.1f, Material.Metal);
            m.Bump(new(-r, 0, -r), new(r, rim, r), true);
        }
        else
        {
            var f = m.Painted(Bands.Paint);
            float r = MathF.Min(x, z) * 0.94f, low = h * 0.10f, rim = h * 0.74f;
            m.Always(() => m.Box(Maker.Steel, -0.03f, 0, -r, 0.03f, h * 0.90f, -r + 0.05f, 0, Faces.Bottom));
            m.Box(Maker.Steel, -0.12f, 0, -r, 0.12f, 0.012f, r * 0.4f, 0, Faces.Bottom);
            m.At(0, 0, 0.03f, () =>
            {
                float k = r * 0.94f;
                m.Always(() => m.Lathe(f, [(0, low), (k * 0.88f, low), (k, low + h * 0.03f), (k, rim), (k * 0.92f, rim)], 12, true, crease: 50));
                m.Always(() => m.Lathe(f.Shade(0.4f), [(k * 0.92f, rim), (k * 0.86f, low + 0.03f), (0, low + 0.03f)], 12, crease: 50));
                if (m.Close) for (int i = 0; i < 2; i++) m.Lathe(Maker.Steel, [(k * 1.02f, h * (0.3f + i * 0.28f)), (k * 1.02f, h * (0.325f + i * 0.28f))], 12);
                foreach (int s in (int[])[-1, 1]) m.Rod(Maker.Steel, 0.012f, new(s * k * 0.9f, rim - 0.05f, 0), new(s * k * 0.9f, h * 0.92f, 0));
                m.Always(() => m.Lathe(f, [(k, h * 0.90f), (k * 0.94f, h * 0.95f), (0, h)], 12, crease: 30));
                m.Always(() => m.Lathe(f.Shade(0.5f), [(0, h * 0.905f), (k, h * 0.90f)], 12));
            });
            m.Weighs(28, Material.Metal, @fixed: true);
            m.Bump(new(-r, 0, -r), new(r, h, r), true);
        }
        m.Use("open", new(0, h * 0.85f, z), Vector3.UnitZ);
    });

    public static readonly PropType Dumpster = Type("dumpster", "Dumpster", Category.Street, V(2, 1.4f, 1.2f), 680, "With two lids, on wheels.", [Common.Paint(4, "green", "blue", "red", "grey", "brown"), Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, low = h * 0.13f, back = h * 0.93f, front = h * 0.74f, bx = x - 0.08f, t = 0.025f;
        var f = m.Painted(Bands.Paint);
        // The front leans out and is lower than the back.
        Vector3 Shape(Vector3 p) { float up = (p.Y - low) / (back - low), k = (p.Z + z) / (2 * z); return new(p.X, low + up * (Geo.Lerp(back, front, k) - low), p.Z - (1 - up) * k * z * 0.35f); }
        foreach (int s in (int[])[-1, 1])
        {
            m.Always(() => m.Box(f, s * bx, low, -z + 0.03f, s * (bx - t), back, z - 0.03f, 0, Faces.None, Shape));
            foreach (int k in (int[])[-1, 1]) m.Wheel(s * bx * 0.85f, low * 0.5f, k * z * 0.55f - z * 0.08f, low * 0.5f, 0.06f);
            // Pockets for the forks of a lorry.
            m.Box(f.Shade(0.8f), s * bx, h * 0.42f, -z * 0.45f, s * x, h * 0.54f, z * 0.45f, 0, s > 0 ? Faces.Left : Faces.Right);
            m.Anchor(new(s * x, h * 0.48f, 0), new(s, 0.5f, 0));
        }
        m.Always(() => m.Box(f, -bx + t, low, -z + 0.03f, bx - t, back, -z + 0.03f + t, 0, Faces.Left | Faces.Right, Shape));
        m.Always(() => m.Box(f, -bx + t, low, z - 0.03f - t, bx - t, back, z - 0.03f, 0, Faces.Left | Faces.Right, Shape));
        m.Always(() => m.Box(f.Shade(0.6f), -bx + t, low, -z + 0.03f + t, bx - t, low + 0.01f, z * 0.62f, 0, Faces.Left | Faces.Right));
        if (m.Close) for (int i = -2; i <= 2; i++) m.Box(f.Shade(0.9f), i * bx * 0.45f - 0.03f, low + 0.02f, z - 0.031f, i * bx * 0.45f + 0.03f, back - 0.06f, z - 0.002f, 0, Faces.Back, p => Shape(p));
        var dark = Maker.Rubber.Shade(1.5f);
        foreach (int s in (int[])[-1, 1]) m.Hinged(s < 0 ? "lid_left" : "lid_right", new(s * bx / 2, back, -z + 0.03f), -Vector3.UnitX, 115, s < 0 ? m.Number("open") : m.Number("open") * 0.3f, () =>
        {
            m.Always(() => m.Box(dark, s * 0.006f, back, -z + 0.01f, s * (x - 0.02f), back + 0.035f, z, 0, Faces.None, p => p with { Y = p.Y - (back - front) * (p.Z + z) / (2 * z) }));
            m.Box(Maker.Steel, s * bx * 0.3f, front + 0.02f, z * 0.90f, s * bx * 0.6f, front + 0.07f, z * 0.93f, 0, Faces.Bottom);
        });
        // A frame at the back reaches the full height.
        foreach (int s in (int[])[-1, 1]) m.Box(f, s * bx * 0.9f, back - 0.02f, -z, s * (bx * 0.9f - 0.04f), h, -z + 0.04f, 0, Faces.Bottom);
        m.Box(f, -bx * 0.9f + 0.04f, h - 0.04f, -z, bx * 0.9f - 0.04f, h, -z + 0.04f, 0, Faces.Left | Faces.Right);
        m.Weighs(260 * m.W * h * m.D / 3.4f, Material.Metal);
        m.Bump(new(-bx, 0, -z), new(bx, front, z));
        m.Use("open", new(0, front, z), Vector3.UnitZ);
        m.Holds(new(0, low + 0.01f, -z * 0.15f), m.W * 0.85f, m.D * 0.7f, front - low);
    });

    public static readonly PropType Heap = Type("rubbish_heap", "Rubbish heap", Category.Street, V(1.5f, 0.7f, 1.2f), 800, "Bags, boxes and an old tyre.", [Setting.Switch("tyre", "A tyre", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        var random = m.Random("heap");
        string[] colors = ["black", "black", "grey", "white", "blue"];
        (float X, float Y, float Z, float R)[] bags = [(-0.55f, 0, -0.35f, 0.40f), (0.12f, 0, -0.50f, 0.42f), (-0.05f, 0, 0.35f, 0.38f), (-0.60f, 0, 0.45f, 0.34f), (0.58f, 0, 0.05f, 0.36f), (-0.10f, 0.46f, -0.15f, 0.38f)];
        foreach (var b in bags)
        {
            float r = MathF.Min(b.R * x, b.R * z * 1.2f), tall = h * (b.Y > 0 ? 0.53f : random.Between(0.52f, 0.72f)), turn = random.Next() * 3, k = random.Between(0.85f, 1.1f);
            var f = m.Molded(colors[(int)(random.Next() * 4.99f)]).Shade(random.Between(0.8f, 1.05f));
            var bump = Enumerable.Range(0, 7).Select(_ => random.Between(0.82f, 1.02f)).ToArray();
            m.At(Matrix4x4.CreateRotationY(turn) * Matrix4x4.CreateTranslation(b.X * x, b.Y * h, b.Z * z), () => m.Always(() => m.Lathe(f, m.Level == 2 ? [(r, 0), (r * 0.9f, tall * 0.5f), (r * 0.18f, tall * 0.84f)] : [(r * 0.75f, 0), (r, tall * 0.28f), (r * 0.80f, tall * 0.62f), (r * 0.18f, tall * 0.84f), (r * 0.26f, tall)], 7, crease: 45, top: true, warp: p => { int i = (int)MathF.Round((MathF.Atan2(p.X, p.Z) / MathF.Tau + 1) * 7) % 7; return p.Y > tall * 0.7f ? p : new(p.X * bump[i], p.Y, p.Z * bump[i] * k); })));
        }
        foreach (var (px, pz, s) in ((float, float, float)[])[(0.62f, 0.58f, 0.26f), (0.66f, -0.60f, 0.30f)])
            m.At(Matrix4x4.CreateRotationY(random.Around(0.5f)) * Matrix4x4.CreateTranslation(px * x, 0, pz * z), () => m.Box(Maker.Cardboard.Shade(random.Between(0.8f, 1.1f)), -s * x * 0.8f, 0, -s * z * 0.8f, s * x * 0.8f, h * s * 1.5f, s * z * 0.8f, 0, Faces.Bottom));
        if (m.On("tyre") && m.Level < 2) { float r = MathF.Min(MathF.Min(x, z) * 0.46f, h * 0.47f); m.At(Matrix4x4.CreateRotationX(1.15f) * Matrix4x4.CreateTranslation(-x * 0.12f, r * 0.94f, z - r * 0.84f), () => Quay.Tyre(m, r * 0.98f, r * 0.45f)); }
        if (m.Close) for (int i = 0; i < 5; i++)
        {
            float a = random.Around(x * 0.85f), b = z * random.Between(0.72f, 0.9f), way = random.Next() * 3;
            m.At(Matrix4x4.CreateRotationZ(MathF.PI / 2) * Matrix4x4.CreateRotationY(way) * Matrix4x4.CreateTranslation(a * 0.9f, 0.032f, b), () => m.Lathe(i % 2 == 0 ? Maker.Steel : m.Coat("red"), [(0.032f, -0.05f), (0.032f, 0.05f)], 6, top: true, bottom: true));
        }
        m.Weighs(45, Material.Plastic, floats: true, hazard: Hazard.Flammable);
        m.Bump(new(-x * 0.9f, 0, -z * 0.9f), new(x * 0.9f, h * 0.5f, z * 0.9f));
    });

    public static readonly PropType BusStop = Type("bus_stop", "Bus stop", Category.Street, V(3, 2.4f, 1.4f), 180, "A shelter with a bench, or only a post in a place narrower than 1 m.", [Setting.Choice("kind", "Kind", new("shelter", "Shelter"), new("post", "Post", 2)), Common.Paint(3, "blue", "green", "yellow", "red", "grey"), Setting.Switch("label", "Place for a poster", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish f = m.Painted(Bands.Paint), steel = Maker.Steel;
        if (m.IsOpen("kind") ? m.W < 1 : m.Choice("kind") == "post")
        {
            float s = MathF.Min(MathF.Min(x, 0.25f), h * 0.12f), r = MathF.Min(0.03f, z * 0.3f);
            m.Lump("foot", 2, () => m.Pillar(Maker.Concrete, 0, 0, 0, MathF.Min(MathF.Min(x, z), 0.22f), h * 0.04f, 8));
            m.Lump("post", 2, () => m.Always(() => m.Pillar(f, 0, h * 0.04f, 0, r, h * 0.95f, 7)));
            m.Lump("sign", 1, () => m.Always(() => m.Box(f, -s, h - s * 2, r, s, h, r + 0.02f)));
            m.Lump("timetable", 1, () => m.Box(m.Coat("white"), -s * 0.6f, h * 0.5f, r, s * 0.6f, h * 0.68f, r + 0.02f));
            if (m.On("label")) m.Blank("label", new(0, s * 1.8f, 0), new(-s * 0.9f, h - s * 1.9f, r + 0.022f), new(s * 0.9f, h - s * 1.9f, r + 0.022f));
            m.Weighs(35, Material.Metal, @fixed: true);
            m.Bump(new(-r, 0, -r), new(r, h, r), true);
            return;
        }
        float t = 0.05f, wall = -z + 0.12f, eave = h - 0.10f, side = x - 0.12f;
        m.Lump("roof", 3, () => m.Always(() => m.Box(f, -x, h - 0.10f, -z, x, h, z, 0, Faces.None, p => p.Z > 0 ? p : p with { Y = p.Y - (p.Y > h - 0.05f ? 0.04f : 0) })));
        m.Lump("wall_back", 3, () =>
        {
            foreach (float a in (float[])[-1, 0, 1]) m.Always(() => m.Box(f, a * side - t / 2, 0, wall - t / 2, a * side + t / 2, eave, wall + t / 2, 0, Faces.Bottom | Faces.Top));
            foreach (int s in (int[])[-1, 1]) m.Always(() => m.Box(Maker.DarkGlass, s * (t / 2 + 0.02f), 0.25f, wall - 0.008f, s * (side - t / 2 - 0.02f), eave - 0.12f, wall + 0.008f));
            foreach (float y in (float[])[0.22f, eave - 0.12f]) m.Box(f, -side + t / 2, y - 0.02f, wall - 0.02f, side - t / 2, y + 0.02f, wall + 0.02f, 0, Faces.Left | Faces.Right);
        });
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "wall_left" : "wall_right", 2, () =>
        {
            float end = z * 0.45f;
            m.Always(() => m.Box(f, s * side - t / 2, 0, end - t, s * side + t / 2, eave, end, 0, Faces.Bottom | Faces.Top));
            m.Always(() => m.Box(Maker.DarkGlass, s * side - 0.008f, 0.25f, wall + t / 2 + 0.02f, s * side + 0.008f, eave - 0.12f, end - t - 0.02f));
            m.Bump(new(s * side - t, 0, wall), new(s * side + t, eave, end));
        });
        m.Lump("bench", 2, () =>
        {
            float seat = 0.46f;
            m.Always(() => m.Box(m.Wood, -side * 0.75f, seat - 0.04f, wall + 0.14f, side * 0.55f, seat, wall + 0.50f));
            foreach (float a in (float[])[-0.6f, 0.4f]) m.Box(steel, a * side - 0.03f, 0, wall + 0.24f, a * side + 0.03f, seat - 0.04f, wall + 0.42f, 0, Faces.Top | Faces.Bottom);
            m.Bump(new(-side * 0.75f, 0, wall + 0.14f), new(side * 0.55f, seat, wall + 0.50f));
            m.Use("sit", new(-side * 0.4f, seat, wall + 0.4f), Vector3.UnitZ);
            m.Use("sit", new(side * 0.2f, seat, wall + 0.4f), Vector3.UnitZ);
        });
        if (m.On("label")) { float w = MathF.Min(0.7f, side * 0.4f), y = 0.8f; m.Blank("label", new(0, MathF.Min(1, eave - y - 0.2f), 0), new(side * 0.6f - w / 2, y, wall + 0.012f), new(side * 0.6f + w / 2, y, wall + 0.012f)); }
        m.Weighs(420 * m.W / 3, Material.Metal, @fixed: true);
        m.Bump(new(-side, 0, wall - t / 2), new(side, eave, wall + t / 2));
        m.Bump(new(-x, h - 0.12f, -z), new(x, h, z));
    }, breaks: true, min: V(0.3f, 2, 0.3f), max: V(5, 3, 2), bend: 0.3f);

    public static readonly PropType ParkBench = Type("park_bench", "Park bench", Category.Street, V(1.7f, 0.85f, 0.65f), 210, "Boards on iron legs, or concrete.", [Setting.Choice("kind", "Kind", new("iron", "Wood and iron"), new("concrete", "Concrete")), Common.Paint(2, "green", "brown", "blue", "white")], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, seat = MathF.Min(0.45f, h * 0.55f), t = 0.032f;
        bool iron = m.Choice("kind") == "iron";
        Finish f = m.Painted(Bands.Paint), leg = iron ? m.Coat("black") : Maker.Concrete;
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "leg_left" : "leg_right", 3, () => m.Always(() =>
        {
            float a = s * x * 0.78f;
            if (iron)
            {
                m.Bar(leg, [(new(a, 0, z - 0.02f), 0.05f), (new(a, seat - t * 1.2f, z * 0.72f), 0.05f), (new(a, seat - t * 1.3f, -z * 0.35f), 0.05f), (new(a, h - 0.03f, -z + 0.07f), 0.05f)], Vector3.UnitX, 0.03f);
                m.Bar(leg, [(new(a, 0, -z + 0.03f), 0.05f), (new(a, seat - t * 1.4f, -z * 0.30f), 0.05f)], Vector3.UnitX, 0.03f);
            }
            else m.Box(leg, a - 0.06f, 0, -z * 0.80f, a + 0.06f, seat - t, z * 0.85f, 0.015f, Faces.Top | Faces.Bottom);
        }));
        if (iron)
        {
            m.Lump("seat", 2, () => { for (int i = 0; i < 4; i++) { float a = Geo.Lerp(-z * 0.28f, z - 0.05f, i / 3f); m.Always(() => m.Box(f, -x, seat - t, a - 0.045f, x, seat, a + 0.045f)); } });
            m.Lump("back", 2, () => { for (int i = 0; i < 3; i++) { float k = 0.3f + i * 0.32f, y = Geo.Lerp(seat, h - 0.03f, k), at = Geo.Lerp(-z * 0.35f, -z + 0.07f, k); m.Always(() => m.Beam(f, new(-x, y, at + 0.028f), new(x, y, at + 0.028f), Vector3.Normalize(new(0, 0.25f, 1)), 0.09f, 0.025f)); } });
        }
        else
        {
            m.Lump("seat", 3, () => m.Always(() => m.Box(leg, -x, seat - t, -z * 0.9f, x, seat + 0.04f, z, 0.015f)));
            m.Lump("back", 3, () => m.Always(() => m.Box(leg, -x, seat + 0.04f, -z, x, h, -z * 0.72f, 0.015f)));
        }
        m.Weighs(iron ? 45 : 420, iron ? Material.Wood : Material.Concrete);
        m.Bump(new(-x, 0, -z * 0.8f), new(x, seat, z));
        m.Bump(new(-x, seat, -z), new(x, h, -z * 0.5f));
        foreach (int s in (int[])[-1, 1]) m.Use("sit", new(s * x * 0.45f, seat, z * 0.3f), Vector3.UnitZ);
        m.Holds(new(0, seat, z * 0.2f), m.W * 0.9f, z, h - seat);
    }, breaks: true);

    public static readonly PropType Billboard = Type("billboard", "Billboard", Category.Street, V(6, 6, 1), 310, "Blank, on two legs, with a ladder and a walkway that can be stood on.", [Common.Paint(2, "grey", "green", "white"), Setting.Switch("lit", "Lamps are on", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, low = h * 0.42f, t = MathF.Min(0.16f, m.W * 0.035f), at = -z + t, face = at + t * 1.1f, walk = low - 0.05f;
        Finish f = m.Painted(Bands.Paint), steel = Maker.Steel.Shade(0.85f);
        foreach (int s in (int[])[-1, 1])
        {
            float a = s * x * 0.55f;
            m.Lump(s < 0 ? "leg_left" : "leg_right", 3, () =>
            {
                m.Always(() => m.Box(steel, a - t / 2, 0, at - t * 0.6f, a + t / 2, h * 0.94f, at + t * 0.6f, 0, Faces.Bottom));
                m.Box(Maker.Concrete, a - t * 1.6f, 0, at - t, a + t * 1.6f, h * 0.03f, at + t * 2, 0, Faces.Bottom);
            });
            m.Bump(new(a - t / 2, 0, at - t * 0.6f), new(a + t / 2, low, at + t * 0.6f));
        }
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "panel_left" : "panel_right", 3, () => m.Always(() => m.Box(f, m.Broken || m.Level < 2 ? s * 0.002f : 0, low, face, s * x, h, face + 0.06f)));
        if (m.Close && !m.Broken) foreach (float y in (float[])[low + 0.3f, h - 0.3f]) m.Box(steel, -x * 0.95f, y - 0.04f, at + t * 0.6f, x * 0.95f, y + 0.04f, face, 0, Faces.Front | Faces.Back);
        m.Lump("walkway", 2, () =>
        {
            m.Always(() => m.Box(steel, -x, walk - 0.05f, face + 0.02f, x, walk, z));
            foreach (int s in (int[])[-1, 1]) m.Beam(steel, new(s * x * 0.55f, walk - 0.05f, z - 0.08f), new(s * x * 0.55f, walk - 0.4f, at + t * 0.6f), Vector3.UnitX, 0.05f, 0.05f);
        });
        m.Lump("ladder", 1, () =>
        {
            float a = x * 0.80f, lz = z - 0.05f;
            foreach (int s in (int[])[-1, 1]) m.Always(() => m.Rod(steel, 0.022f, new(a + s * 0.2f, 0.02f, lz), new(a + s * 0.2f, walk - 0.05f, lz)));
            if (m.Level < 2) for (float y = 0.3f; y < walk - 0.1f; y += m.Close ? 0.3f : 0.6f) m.Always(() => m.Tube(steel, [new(a - 0.2f, y, lz), new(a + 0.2f, y, lz)], 0.013f, 3, ends: m.Broken));
            m.Use("climb", new(a, 0, z), -Vector3.UnitZ);
        });
        m.Lump("lamps", 0.5f, () => { for (int i = 0; i < 3; i++) { float a = (i - 1) * x * 0.6f; m.Rod(steel, 0.016f, new(a, walk, z - 0.10f), new(a, walk + 0.12f, z - 0.10f)); m.Box(m.Coat("black"), a - 0.12f, walk + 0.10f, z - 0.16f, a + 0.12f, walk + 0.18f, z - 0.03f); } });
        for (int i = 0; i < 3; i++)
        {
            float a = (i - 1) * x * 0.6f;
            if (m.On("lit")) m.Glowing("glow_" + (i + 1), new(a, walk + 0.18f, z - 0.1f), () => m.Picture(new(Bands.Signal, Vector3.One), new(a - 0.10f, walk + 0.183f, z - 0.04f), new(0.20f, 0, 0), new(0, 0, -0.10f), 0.85f, 0.95f));
            m.Shine("light", new(a, walk + 0.2f, z - 0.1f), m.On("lit") ? Bands.SignalColor(4) : default, m.On("lit") ? 5 : 0, new(0, 0.9f, -0.4f));
        }
        m.Blank("label", new(0, (h - low) * 0.94f, 0), new(-x * 0.97f, low + (h - low) * 0.03f, face + 0.064f), new(x * 0.97f, low + (h - low) * 0.03f, face + 0.064f));
        m.Weighs(900 * m.W * h / 36, Material.Metal, @fixed: true);
        m.Bump(new(-x, low, face), new(x, h, face + 0.06f));
        m.Bump(new(-x, walk - 0.08f, face), new(x, walk, z));
        m.Holds(new(0, walk, (face + z) / 2), m.W * 0.9f, z - face, h - walk);
    }, breaks: true, bend: 0.3f, max: V(9, 9, 1.8f));

    public static readonly PropType Phone = Type("phone_booth", "Phone booth", Category.Street, V(0.9f, 2.3f, 0.9f), 290, "Out of order since 1998. There is a place for the note that says so.", [Common.Paint(3, "red", "blue", "yellow", "green"), Open, Lit, Setting.Switch("label", "Place for a note", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, low = 0.08f, eave = h * 0.89f, t = 0.05f, e = 0.02f, wx = x - e, wz = z - e;
        var f = m.Painted(Bands.Paint);
        m.Lump("floor", 2, () => m.Box(Maker.Concrete, -x, 0, -z, x, low, z, 0, Faces.Bottom));
        m.Lump("roof", 2, () => { m.Always(() => m.Box(f, -x, eave, -z, x, h, z, 0.03f)); });
        if (m.On("lit")) m.Glowing("glow", new(0, (eave + h) / 2, z), () => m.Front(new(Bands.Signal, new(0.9f)), -x * 0.75f, eave + (h - eave) * 0.25f, x * 0.75f, h - (h - eave) * 0.25f, z + 0.002f, 0.85f, 0.95f));
        m.Shine("light", new(0, eave - 0.1f, 0), m.On("lit") ? Bands.SignalColor(4) : default, m.On("lit") ? 3 : 0);
        m.Lump("posts", 2, () => { foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Always(() => m.Box(f, s * wx, low, k * wz, s * (wx - t), eave, k * (wz - t), 0, Faces.Top | Faces.Bottom)); });
        m.Lump("wall_back", 2, () => m.Always(() => m.Box(f, -wx + t, low, -wz, wx - t, eave, -wz + 0.03f, 0, Faces.Left | Faces.Right | Faces.Top | Faces.Bottom)));
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "wall_left" : "wall_right", 1, () =>
        {
            m.Always(() => m.Box(f, s * wx, low, -wz + t, s * (wx - 0.03f), h * 0.32f, wz - t, 0, Faces.Front | Faces.Back | Faces.Bottom));
            m.Box(f, s * wx, h * 0.60f, -wz + t, s * (wx - 0.03f), h * 0.625f, wz - t, 0, Faces.Front | Faces.Back);
            m.Bump(new(s < 0 ? -wx : wx - t, 0, -wz), new(s < 0 ? -wx + t : wx, eave, wz));
        });
        m.Lump("phone", 1, () =>
        {
            float y = h * 0.52f, back = -wz + 0.03f;
            m.Box(m.Coat("grey"), -0.13f, y, back, 0.13f, y + 0.42f, back + 0.14f, 0.012f);
            m.Box(Maker.Rubber, -0.115f, y + 0.12f, back + 0.14f, -0.065f, y + 0.36f, back + 0.18f);
            if (m.Broken) return;
            m.Front(Maker.Vent, -0.03f, y + 0.12f, 0.10f, y + 0.24f, back + 0.142f, 0, 0.15f);
            m.Tube(Maker.Rubber, [new(-0.09f, y + 0.13f, back + 0.16f), new(-0.08f, y - 0.10f, back + 0.15f), new(0.02f, y - 0.14f, back + 0.12f), new(0.06f, y + 0.01f, back + 0.10f)], 0.007f, 3);
            m.Box(m.Coat("grey"), -wx + t, y - 0.12f, back, -0.16f, y - 0.09f, back + 0.25f, 0, Faces.Left | Faces.Back);
        });
        m.Lump("door", 1, () => m.Hinged("door", new(-wx + t, h * 0.45f, wz), -Vector3.UnitY, 100, m.Number("open"), () =>
        {
            float a = -wx + t + 0.005f, b = wx - t - 0.005f, bar = 0.05f, top = eave - 0.01f;
            m.Always(() =>
            {
                m.Box(f, a, low + 0.01f, wz - 0.035f, a + bar, top, wz);
                m.Box(f, b - bar, low + 0.01f, wz - 0.035f, b, top, wz);
                m.Box(f, a + bar, low + 0.01f, wz - 0.035f, b - bar, h * 0.30f, wz, 0, Faces.Left | Faces.Right);
                m.Box(f, a + bar, top - bar, wz - 0.035f, b - bar, top, wz, 0, Faces.Left | Faces.Right);
            });
            m.Box(Maker.Steel, a + bar, h * 0.46f, wz - 0.03f, b - bar, h * 0.48f, wz + 0.01f, 0, Faces.Left | Faces.Right);
            if (m.On("label") && m.Level < 2) { float w = (b - a) * 0.42f; m.Box(m.Coat("white"), (a + b - w) / 2, h * 0.48f, wz - 0.004f, (a + b + w) / 2, h * 0.48f + w * 0.7f, wz + 0.003f); m.Blank("label", new(0, w * 0.7f, 0), new((a + b - w) / 2, h * 0.48f, wz + 0.005f), new((a + b + w) / 2, h * 0.48f, wz + 0.005f)); }
            m.Bump(new(a, low, wz - 0.035f), new(b, top, wz), moves: true);
        }));
        m.Weighs(190, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-x, 0, -z), new(x, low, z));
        m.Bump(new(-x, eave, -z), new(x, h, z));
        m.Bump(new(-wx, 0, -wz), new(wx, eave, -wz + 0.05f));
        m.Use("open", new(0, h * 0.45f, z), Vector3.UnitZ);
    }, breaks: true, min: V(0.8f, 2.1f, 0.8f), bend: 0.25f);

    public static readonly PropType Mailbox = Type("mailbox", "Mailbox", Category.Street, V(0.5f, 1.3f, 0.4f), 160, "For a house, or a large one for a street.", [Setting.Choice("kind", "Kind", new("house", "House"), new("street", "Street")), Common.Paint(4, "red", "blue", "yellow", "green", "white"), Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        var f = m.Painted(Bands.Paint);
        if (m.Choice("kind") == "house")
        {
            float low = h * 0.80f, w = MathF.Min(x * 0.62f, 0.14f), r = w, wall = MathF.Max(low + 0.02f, h - r);
            m.Lump("post", 3, () => m.Always(() => m.Box(m.Wood, -0.045f, 0, -0.045f, 0.045f, low, 0.045f, 0, Faces.Bottom)));
            m.Lump("shelf", 1, () => m.Box(m.Wood, -w, low - 0.025f, -z * 0.8f, w, low, z * 0.8f));
            m.Lump("box", 2, () => m.Always(() => Arch(f, -z, z - 0.025f)));
            m.Lump("flap", 0.5f, () => m.Hinged("flap", new(0, low, z - 0.012f), Vector3.UnitX, 95, m.Number("open"), () => m.Always(() => Arch(f.Shade(0.85f), z - 0.022f, z - 0.002f))));
            m.Lump("flag", 0.3f, () => { m.Rod(m.Coat("red"), 0.006f, new(w + 0.008f, low + 0.05f, 0), new(w + 0.008f, h - 0.01f, 0)); m.Box(m.Coat("red"), w + 0.003f, h - 0.06f, 0, w + 0.013f, h - 0.005f, 0.09f); });
            void Arch(Finish paint, float z0, float z1)
            {
                Vector2[] rim = [new(-w, low), new(w, low), new(w, wall), .. Enumerable.Range(1, 4).Select(i => new Vector2(MathF.Cos(i * MathF.PI / 5) * w, wall + MathF.Sin(i * MathF.PI / 5) * (h - wall) / 0.951f)), new(-w, wall)];
                m.Patch(paint, [.. rim.Select(p => new Vector3(p, z1))]);
                m.Patch(paint, [.. rim.Reverse().Select(p => new Vector3(p, z0))]);
                for (int i = 0; i < rim.Length; i++) { Vector2 p = rim[i], q = rim[(i + 1) % rim.Length]; m.Patch(paint, new(p, z1), new(p, z0), new(q, z0), new(q, z1)); }
            }
        }
        else
        {
            float low = h * 0.20f, body = h * 0.88f;
            m.Lump("legs", 1, () => { foreach (int s in (int[])[-1, 1]) m.Always(() => m.Box(m.Coat("grey"), s * x * 0.85f, 0, -z * 0.8f, s * x * 0.65f, low, z * 0.8f, 0, Faces.Bottom | Faces.Top)); });
            m.Lump("body", 3, () => m.Always(() => m.Box(f, -x, low, -z, x, body, z * 0.96f, 0.015f)));
            m.Lump("hood", 1, () => m.Always(() => m.Box(f, -x, body, -z, x, h, z * 0.96f, 0.02f, Faces.Bottom, p => p.Y > body + 0.02f ? p with { Z = p.Z * 0.6f } : p)));
            m.Lump("slot", 0.4f, () => { m.Box(Maker.Rubber, -x * 0.7f, body - h * 0.10f, z * 0.96f, x * 0.7f, body - h * 0.06f, z * 0.98f); m.Box(Maker.Steel, -x * 0.78f, body - h * 0.06f, z * 0.96f, x * 0.78f, body - h * 0.045f, z); });
            m.Blank("label", new(0, h * 0.2f, 0), new(-x * 0.6f, low + h * 0.15f, z * 0.96f + 0.003f), new(x * 0.6f, low + h * 0.15f, z * 0.96f + 0.003f));
        }
        m.Weighs(m.Choice("kind") == "house" ? 12 : 60, Material.Metal, @fixed: true);
        m.Bump(new(-x * 0.8f, 0, -z), new(x * 0.8f, h, z));
        m.Use("open", new(0, h * 0.85f, z), Vector3.UnitZ);
    }, breaks: true);

    public static readonly PropType Hydrant = Type("fire_hydrant", "Fire hydrant", Category.Street, V(0.35f, 0.75f, 0.35f), 330, "Water shoots up from the point that is marked, once it is broken off.", [Common.Paint(2, "red", "yellow", "blue")], m =>
    {
        float h = m.H, r = MathF.Min(m.W, m.D) / 2, k = r * 0.62f;
        Finish f = m.Painted(Bands.Paint).Shade(m.Random("sun").Between(0.9f, 1.05f)), cap = m.Coat("grey");
        m.Lump("foot", 2, () => m.Lathe(f, [(r * 0.94f, 0), (r * 0.94f, h * 0.05f), (k, h * 0.07f), (k, h * 0.16f)], 9, true, crease: 40, top: true, bottom: m.Broken));
        m.Lump("body", 3, () =>
        {
            m.Always(() => m.Lathe(f, [(k, h * 0.16f), (k, h * 0.70f), (k * 1.16f, h * 0.72f), (k * 1.16f, h * 0.76f)], 9, true, crease: 40, top: true, bottom: m.Broken));
            m.Lying(false, 0, h * 0.50f, 0, () => m.Lathe(cap, [(k * 0.62f, k * 0.6f), (k * 0.62f, r * 0.94f), (k * 0.25f, r * 0.95f), (k * 0.25f, r)], 7, crease: 40, top: true, bottom: m.Broken));
        });
        m.Lump("bonnet", 1, () => { m.Always(() => m.Lathe(f, [(k * 1.08f, h * 0.76f), (k * 0.92f, h * 0.86f), (k * 0.45f, h * 0.93f), (k * 0.22f, h * 0.94f), (k * 0.22f, h)], 9, crease: 40, top: true, bottom: m.Broken)); });
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "cap_left" : "cap_right", 0.5f, () => m.Lying(true, 0, h * 0.58f, 0, () => m.Lathe(cap, s > 0 ? [(k * 0.46f, k * 0.7f), (k * 0.46f, r * 0.92f), (k * 0.2f, r * 0.93f), (k * 0.2f, r)] : [(k * 0.2f, -r), (k * 0.2f, -r * 0.93f), (k * 0.46f, -r * 0.92f), (k * 0.46f, -k * 0.7f)], 6, crease: 40, top: true, bottom: true)));
        m.Weighs(75 * h / 0.75f, Material.Metal, @fixed: true);
        m.Use("water", new(0, h * 0.16f, 0), Vector3.UnitY);
        m.Bump(new(-k, 0, -k), new(k, h, k), true);
    }, breaks: true);

    public static readonly PropType Shrine = Type("roadside_shrine", "Roadside shrine", Category.Street, V(0.6f, 1.5f, 0.5f), 560, "A painted niche on a post, with candles, flowers and a place for a picture.", [Common.Paint(2, "white", "blue", "turquoise", "yellow"), Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, low = h * 0.52f, eave = h * 0.84f, w = x * 0.82f, back = -z * 0.85f, front = z * 0.62f, t = 0.05f;
        var f = m.Painted(Bands.Concrete);
        m.Reach = 0.3f;
        m.Box(Maker.Concrete, -x * 0.9f, 0, -z, x * 0.9f, h * 0.07f, z * 0.9f, 0.015f, Faces.Bottom);
        m.Always(() => m.Box(f, -x * 0.55f, h * 0.07f, -z * 0.7f, x * 0.55f, low - 0.04f, z * 0.45f, 0, Faces.Bottom | Faces.Top));
        m.Always(() => m.Box(f, -w - 0.03f, low - 0.05f, back - 0.02f, w + 0.03f, low, z, 0.01f));
        m.Shell(f, m.Coat("blue"), V(-w, low - 0.001f, back), V(w, eave, front), t);
        // A small roof of two slopes, with a gable below it.
        foreach (int s in (int[])[-1, 1]) m.Always(() => m.Beam(m.Coat("red"), new(s * x * 0.97f, eave - 0.015f, (back + front) / 2), new(0, h - 0.03f, (back + front) / 2), Vector3.Normalize(new(s * (h - eave), x, 0)), front - back + MathF.Min(0.08f, z * 0.2f), 0.035f));
        foreach (int s in (int[])[-1, 1]) { float a = s > 0 ? front : back; m.Patch(f, new(-s * w, eave, a), new(s * w, eave, a), new(0, h - 0.05f, a)); }
        float floor = low + t;
        m.Blank("picture", new(0, (eave - low) * 0.55f, 0), new(-w * 0.45f, floor + 0.04f, back + t + 0.006f), new(w * 0.45f, floor + 0.04f, back + t + 0.006f));
        var random = m.Random("candles");
        for (int i = 0; i < 3; i++)
        {
            float a = (i - 1) * w * 0.5f, tall = random.Between(0.05f, 0.11f), at = front - 0.05f - (i == 1 ? 0 : 0.05f);
            m.Pillar(m.Coat(i == 1 ? "red" : "white"), a, floor, at, 0.018f, tall, 6);
            if (m.On("lit")) m.Glowing("glow_" + (i + 1), new(a, floor + tall, at), () => m.At(a, floor + tall, at, () => m.Lathe(new(Bands.Bulb, Vector3.One), [(0.004f, 0), (0.010f, 0.012f), (0, 0.04f)], 4)));
        }
        m.Shine("light", new(0, floor + 0.12f, front - 0.05f), m.On("lit") ? new Vector3(1, 0.65f, 0.3f) : default, m.On("lit") ? 2 : 0);
        // Flowers in two pots.
        if (m.Level < 2) foreach (int s in (int[])[-1, 1])
        {
            float a = s * x * 0.72f, pot = h * 0.07f, r = 0.055f;
            m.Pillar(m.Molded("brown"), a, pot, z * 0.62f, r * 0.75f, 0.09f, 7, 1.3f);
            m.At(a, pot + 0.08f, z * 0.62f, () => m.Lathe(Maker.Pvc(0.20f, 0.36f, 0.16f), [(r * 0.5f, 0), (r * 1.3f, 0.05f), (r * 0.7f, 0.12f), (0, 0.13f)], 6));
            if (m.Close) for (int i = 0; i < 4; i++) { float b = i * 1.6f + s; Vector3 at = new(a + MathF.Sin(b) * r * 0.8f, pot + 0.17f + 0.02f * (i % 2), z * 0.62f + MathF.Cos(b) * r * 0.8f); m.At(at.X, at.Y, at.Z, () => m.Lathe(s < 0 ? Maker.Pvc(0.85f, 0.25f, 0.42f) : Maker.Pvc(0.95f, 0.75f, 0.2f), [(0, 0), (0.026f, 0.012f), (0, 0.022f)], 5)); }
        }
        m.Weighs(320 * m.W * h * m.D / 0.45f, Material.Concrete, @fixed: true);
        m.Bump(new(-x * 0.9f, 0, -z), new(x * 0.9f, h * 0.9f, z * 0.9f));
    });
}
