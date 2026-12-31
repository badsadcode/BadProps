using System.Numerics;
using static BadProps.Core.Types.Modern;
using static BadProps.Core.Types.ModernHome;

namespace BadProps.Core.Types;

/// <summary>Things for work, the harbour, the market and mines of today. Each takes the place of an older type when that is asked for with the tag "modern".</summary>
internal static class ModernWork
{
    private static readonly Setting Cloth = Common.Paint(3, "blue", "green", "orange", "red", "sand", "olive");
    /// <summary>Rope of plastic.</summary>
    private static Finish Nylon(Maker m) => new(Bands.Cloth, m.Choice("rope") switch { "blue" => new(0.24f, 0.44f, 0.70f), "orange" => new(0.88f, 0.42f, 0.14f), "green" => new(0.25f, 0.52f, 0.36f), _ => new(0.88f, 0.85f, 0.76f) });
    private static readonly Setting RopeColor = Setting.Choice("rope", "Rope", new("blue", "Blue"), new("orange", "Orange"), new("green", "Green"), new("white", "White"));

    public static readonly PropType Workbench = Of("workbench", "Workbench, modern", Category.Workshop, V(1.6f, 0.95f, 0.7f), 420, "A steel frame with drawers, a thick top and a vice.", [Common.Paint(3, "blue", "red", "grey", "green"), Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, top = h * 0.88f, t = 0.05f, p = 0.05f;
        var f = m.Painted(Bands.Paint);
        m.Always(() => m.Box(m.Boards, -x, top - t, -z, x, top, z, 0.008f));
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Always(() => m.Box(f, s * (x - 0.04f), 0, k * (z - 0.05f), s * (x - 0.04f - p), top - t, k * (z - 0.05f - p), 0, Faces.Top | Faces.Bottom));
        m.Always(() => m.Box(Maker.Steel, -x + 0.05f, h * 0.17f, -z + 0.06f, x - 0.05f, h * 0.17f + 0.025f, z - 0.06f));
        // A block of drawers on the right.
        float a = x * 0.25f, b = x - 0.04f - p, low = h * 0.45f, high = top - t, front = z - 0.07f;
        m.Shell(f, f.Shade(0.4f), V(a, low, -z * 0.6f), V(b, high, front), 0.012f);
        for (int i = 0; i < 2; i++)
        {
            float y0 = low + 0.012f + i * (high - low - 0.024f) / 2, y1 = y0 + (high - low - 0.024f) / 2;
            m.Sliding("drawer_" + (i + 1), new((a + b) / 2, (y0 + y1) / 2, front), Vector3.UnitZ, m.D * 0.5f, m.Number("open") * (1 - i * 0.5f), () =>
            {
                m.Always(() => m.Box(f, a + 0.004f, y0 + 0.003f, front, b - 0.004f, y1 - 0.003f, front + 0.014f));
                m.Box(Maker.Steel, a + (b - a) * 0.3f, y1 - 0.05f, front + 0.014f, b - (b - a) * 0.3f, y1 - 0.036f, front + 0.03f, 0, Faces.Back);
                if (m.Level < 2) m.Tray(f.Shade(0.7f), V(a + 0.02f, y0 + 0.008f, -z * 0.4f), V(b - 0.02f, y1 - 0.03f, front), 0.005f);
            });
        }
        // The vice at the left end of the front.
        float v = -x * 0.65f, s0 = h - top;
        var iron = m.Coat("blue");
        m.Box(iron, v - 0.05f, top, z - 0.26f, v + 0.05f, top + s0 * 0.45f, z - 0.05f, 0, Faces.Bottom);
        m.Always(() => m.Box(iron, v - 0.07f, top + s0 * 0.35f, z - 0.17f, v + 0.07f, h, z - 0.12f));
        m.Always(() => m.Box(iron, v - 0.07f, top + s0 * 0.35f, z - 0.09f, v + 0.07f, h, z - 0.04f));
        m.Lying(false, v, top + s0 * 0.5f, z - 0.12f, () => m.Lathe(Maker.Steel, [(0.014f, 0), (0.014f, 0.115f)], 6, top: true));
        m.Rod(Maker.Steel, 0.006f, new(v - 0.08f, top + s0 * 0.5f, z - 0.012f), new(v + 0.08f, top + s0 * 0.5f, z - 0.012f));
        m.Weighs(75 * m.W * m.D / 1.12f, Material.Metal);
        m.Use("work", new(0, 0, z + 0.3f), -Vector3.UnitZ);
        m.Bump(new(-x, 0, -z), new(x, top, z));
        m.Holds(new(x * 0.2f, top, -0.03f), m.W * 0.75f, m.D * 0.85f, 1);
    }, max: V(3, 1.3f, 1.1f));

    public static readonly PropType ToolRack = Of("tool_rack", "Tool wall, modern", Category.Workshop, V(1.2f, 0.9f, 0.12f), 810, "A steel board with tools on hooks, on a wall or on legs of its own.", [Common.Paint(2, "grey", "blue", "white"), Setting.Choice("tools", "Tools", new("full", "All there"), new("some", "Some missing"))], m =>
    {
        if (m.Mount == Mount.Wall) { ToolBoard(m, m.H / 2); return; }
        float board = MathF.Min(m.H * 0.6f, 1), z = m.D / 2;
        foreach (int s in (int[])[-1, 1])
        {
            float a = s * (m.W / 2 - 0.08f);
            m.Always(() => m.Box(Maker.Steel, a - 0.02f, 0.03f, -0.04f, a + 0.02f, m.H - 0.05f, 0, 0, Faces.Front | Faces.Bottom));
            m.Always(() => m.Box(Maker.Steel, a - 0.02f, 0, -z, a + 0.02f, 0.03f, z));
        }
        m.Bump(new(-m.W / 2, 0, -z), new(m.W / 2, 0.05f, z));
        m.At(0, m.H - board / 2, 0, () => ToolBoard(m, board / 2));
    }, mounts: [Mount.Wall, Mount.Floor], bend: 0.2f, min: V(0.6f, 0.45f, 0.07f), max: V(2.6f, 2.2f, 0.6f)) with { OtherSizes = [(Mount.Floor, V(1.2f, 1.7f, 0.4f))] };

    private static void ToolBoard(Maker m, float y)
    {
        float x = m.W / 2, t = 0.02f, at = t + 0.018f;
        m.Always(() => m.Box(m.Painted(Bands.Paint), -x, -y, 0, x, y, t, 0, m.Mount == Mount.Wall ? Faces.Back : Faces.None));
        if (m.Close) foreach (int s in (int[])[-1, 1]) m.Box(Maker.Steel, -x, s * y, 0, x, s * (y - 0.018f), t + 0.012f, 0, Faces.Back);
        var random = m.Random("missing");
        int n = Math.Max(3, (int)MathF.Round(m.W / 0.17f));
        for (int row = 0; row < 2; row++) for (int i = 0; i < n; i++)
        {
            bool gone = random.Next() < 0.35f;
            if (m.Choice("tools") == "some" && gone || m.Level == 2) continue;
            float a = -x + (i + 0.5f) * m.W / n, top = row == 0 ? y * 0.86f : -y * 0.10f, l = y * Geo.Lerp(0.55f, 0.8f, Rng.At(new(i, row, 3), 77)), w = MathF.Min(0.05f, m.W / n * 0.32f);
            if (m.Close) m.Rod(Maker.Steel, 0.004f, new(a, top - 0.02f, t), new(a, top - 0.02f, at + 0.015f));
            m.At(a, top, at, () =>
            {
                switch ((i + row * 2) % 5)
                {
                    case 0: // A hammer.
                        m.Box(m.Wood, -0.012f, -l, -0.008f, 0.012f, -0.02f, 0.010f); m.Box(Maker.Steel, -w, -0.035f, -0.014f, w, 0, 0.016f); break;
                    case 1: // A spanner.
                        m.Box(Maker.Steel, -0.010f, -l * 0.9f, -0.004f, 0.010f, -0.03f, 0.004f); m.Box(Maker.Steel, -w * 0.5f, -0.045f, -0.006f, w * 0.5f, 0, 0.006f); m.Box(Maker.Steel, -w * 0.4f, -l, -0.006f, w * 0.4f, -l * 0.9f, 0.006f); break;
                    case 2: // A screwdriver.
                        m.Box(m.Molded("red"), -0.015f, -l * 0.42f, -0.012f, 0.015f, 0, 0.014f); m.Box(Maker.Steel, -0.004f, -l * 0.95f, -0.004f, 0.004f, -l * 0.42f, 0.004f, 0, Faces.Top); break;
                    case 3: // A saw.
                        m.Box(m.Molded("yellow"), -w * 0.9f, -l * 0.28f, -0.010f, w * 0.9f, 0, 0.012f); m.Box(Maker.Steel, -w * 0.8f, -l, -0.002f, w * 0.8f, -l * 0.28f, 0.002f, 0, Faces.Top, p => p.Y < -l * 0.6f && p.X > 0 ? p with { X = -w * 0.2f } : p); break;
                    default: // Pliers.
                        m.Box(Maker.Steel, -w * 0.35f, -l * 0.35f, -0.007f, w * 0.35f, 0, 0.007f); foreach (int s in (int[])[-1, 1]) m.Box(m.Molded("blue"), s * w * 0.10f, -l * 0.85f, -0.007f, s * w * 0.55f, -l * 0.35f, 0.008f); break;
                }
            });
        }
        m.Weighs(28 * m.W * y, Material.Metal, @fixed: m.Mount == Mount.Wall);
        m.Bump(new(-x, -y, 0), new(x, y, 0.07f));
    }

    public static readonly PropType Ladder = Of("ladder", "Ladder, aluminium", Category.Tools, V(0.45f, 2.6f, 0.9f), 260, "A step ladder, or one that leans against what is behind it.", [Setting.Choice("kind", "Kind", new("leaning", "Leaning"), new("step", "Step ladder"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.022f;
        var f = Maker.Steel.Shade(m.Random("alloy").Between(1.0f, 1.15f));
        bool step = m.Choice("kind") == "step";
        Vector3 foot = new(0, 0.01f, z - 0.03f), top = step ? new(0, h - 0.02f, -z * 0.05f) : new(0, h - 0.015f, -z + 0.03f);
        var way = Vector3.Normalize(top - foot);
        var side = Vector3.Cross(Vector3.UnitX, way);
        foreach (int s in (int[])[-1, 1])
        {
            float a = s * (x - t * 0.6f);
            m.Always(() => m.Beam(f, foot + V(a, 0, 0), top + V(a, 0, 0), side, t, 0.05f));
            m.Box(Maker.Rubber, a - t * 0.6f, 0, z - 0.06f, a + t * 0.6f, 0.03f, z);
            if (step) { m.Always(() => m.Beam(f, new(a, 0.01f, -z + 0.02f), new(a, h - 0.05f, -z * 0.05f - 0.04f), Vector3.UnitZ, t, 0.03f)); m.Rod(Maker.Steel, 0.005f, new(a, h * 0.45f, Geo.Lerp(foot.Z, top.Z, 0.45f)), new(a, h * 0.45f, Geo.Lerp(-z, -z * 0.05f, 0.45f))); }
        }
        int n = Math.Max(2, (int)MathF.Round(h / 0.28f));
        for (int i = 1; i < n; i++)
        {
            var at = Vector3.Lerp(foot, top, i / (float)n);
            if (m.Level == 2 && i % 2 == 0) continue;
            m.Always(() => m.Box(f, -x + t, at.Y - 0.012f, at.Z - (step ? 0.045f : 0.018f), x - t, at.Y + 0.012f, at.Z + (step ? 0.045f : 0.018f), 0, Faces.Left | Faces.Right));
        }
        if (step) { m.Always(() => m.Box(m.Coat("grey"), -x, h - 0.03f, -z * 0.05f - 0.09f, x, h, -z * 0.05f + 0.09f)); foreach (float k in (float[])[0.25f, 0.6f]) m.Box(f, -x + t, h * k - 0.012f, Geo.Lerp(-z, -z * 0.05f, k), x - t, h * k + 0.012f, Geo.Lerp(-z, -z * 0.05f, k) + 0.012f, 0, Faces.Left | Faces.Right); }
        m.Use("climb", new(0, 0, z), -Vector3.UnitZ);
        m.Weighs(3.6f * h, Material.Metal);
        for (int i = 0; i < 3; i++) { Vector3 a = Vector3.Lerp(foot, top, i / 3f), b = Vector3.Lerp(foot, top, (i + 1) / 3f); m.Bump(new(-x, a.Y, b.Z - 0.03f), new(x, b.Y, a.Z + 0.03f)); }
    }, min: V(0.3f, 1.2f, 0.3f), max: V(0.7f, 5.5f, 1.8f));

    public static readonly PropType Wheelbarrow = Of("wheelbarrow", "Wheelbarrow, modern", Category.Yard, V(0.66f, 0.62f, 1.45f), 310, "A steel tray on tubes, with a rubber wheel at the front.", [Common.Paint(3, "green", "red", "blue", "black"), Setting.Choice("load", "Load", new("empty", "Nothing"), new("earth", "Earth"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, r = MathF.Min(h * 0.29f, z * 0.26f), rim = h * 0.985f, low = h * 0.50f, back = -z * 0.30f, front = z * 0.80f, t = 0.015f;
        var f = m.Painted(Bands.Paint);
        // The tray gets narrower towards its floor.
        Vector3 P(int s, int k, bool up, float inward = 0) => up ? new(s * (x - inward), rim, k < 0 ? back + inward : front - inward) : new(s * (x * 0.62f - inward), low + inward * 0.6f, k < 0 ? back + z * 0.22f + inward : front - z * 0.36f - inward);
        m.Always(() =>
        {
            foreach (bool inside in (bool[])[false, true])
            {
                float i = inside ? 0.007f : 0;
                var g = inside ? f.Shade(0.75f) : f;
                void Q(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { if (inside) m.Patch(g, d, c, b, a); else m.Patch(g, a, b, c, d); }
                Q(P(-1, 1, false, i), P(1, 1, false, i), P(1, 1, true, i), P(-1, 1, true, i));
                Q(P(1, -1, false, i), P(-1, -1, false, i), P(-1, -1, true, i), P(1, -1, true, i));
                Q(P(1, 1, false, i), P(1, -1, false, i), P(1, -1, true, i), P(1, 1, true, i));
                Q(P(-1, -1, false, i), P(-1, 1, false, i), P(-1, 1, true, i), P(-1, -1, true, i));
                Q(P(-1, -1, false, i), P(1, -1, false, i), P(1, 1, false, i), P(-1, 1, false, i));
            }
            for (int i = 0; i < 4; i++) { var (a, b) = i switch { 0 => ((-1, 1), (1, 1)), 1 => ((1, 1), (1, -1)), 2 => ((1, -1), (-1, -1)), _ => ((-1, -1), (-1, 1)) }; m.Patch(f, P(a.Item1, a.Item2, true), P(b.Item1, b.Item2, true), P(b.Item1, b.Item2, true, 0.007f), P(a.Item1, a.Item2, true, 0.007f)); }
        });
        foreach (int s in (int[])[-1, 1])
        {
            float a = s * x * 0.55f;
            m.Always(() => m.Rod(m.Coat("black"), t, new(a * 1.35f, h * 0.70f, -z + 0.02f), new(a * 1.1f, low - t, back + z * 0.2f), new(a * 0.75f, low - t * 1.5f, front - z * 0.5f), new(s * 0.055f, r, z - r)));
            m.Rod(Maker.Rubber, t * 1.35f, new(a * 1.35f, h * 0.70f, -z + 0.021f), new(a * 1.28f, h * 0.70f - (h * 0.70f - low) * 0.18f, -z + z * 0.15f));
            m.Always(() => m.Rod(m.Coat("black"), t, new(a, low - t, back + z * 0.45f), new(a, t, back + z * 0.12f), new(a, t, back - z * 0.05f)));
        }
        m.Hinged("wheel", new(0, r, z - r), Vector3.UnitX, 360, 0, () => m.Always(() => m.Wheel(0, r, z - r, r, 0.08f)));
        if (m.Choice("load") == "earth") m.Always(() => m.Sheet(new(Bands.Concrete, new(0.50f, 0.38f, 0.27f)), 4, 4, new(m.W, z), (u, v) => new((u * 2 - 1) * x * 0.94f, h * 0.90f + MathF.Sin(MathF.PI * u) * MathF.Sin(MathF.PI * v) * h * 0.095f, Geo.Lerp(front - 0.03f, back + 0.03f, v))));
        m.Weighs(15 + (m.Choice("load") == "earth" ? 90 : 0), Material.Metal);
        foreach (int s in (int[])[-1, 1]) m.Grip(s > 0 ? "grip" : "support", new(s * x * 0.74f, h * 0.70f, -z + 0.06f), Vector3.UnitZ, Vector3.UnitY);
        m.Bump(new(-x, low, back), new(x, h, front));
        m.Bump(new(-x * 0.6f, 0, back), new(x * 0.6f, low, z));
    }, max: V(0.95f, 0.9f, 2));

    public static readonly PropType RopeCoil = Of("rope_coil", "Coil of nylon rope", Category.Harbour, V(0.44f, 0.16f, 0.44f), 660, "In a loud colour.", [RopeColor], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H, t = MathF.Min(h * 0.18f, r * 0.12f);
        var f = Nylon(m);
        var random = m.Random("coil");
        int layers = Math.Clamp((int)MathF.Round(h / (t * 1.75f)), 2, 5);
        float one = (h - t * 2) / Math.Max(1, layers - 1);
        if (m.Level == 2) { m.Always(() => m.Lathe(f, [(r * 0.62f, 0), (r, 0), (r, h), (r * 0.62f, h), (r * 0.62f, 0)], 9)); }
        else for (int i = 0; i < layers; i++)
        {
            float k = random.Between(0.92f, 1) * (r - t), off = r - t - k, a = random.Next() * MathF.Tau;
            m.At(MathF.Sin(a) * off, t + i * one, MathF.Cos(a) * off, () => { foreach (float q in i == layers - 1 ? (float[])[1, 0.72f] : [1]) m.Always(() => m.Lathe(f.Shade(random.Between(0.88f, 1.06f)), [(k * q, -t), (k * q + t * 0.9f - (q == 1 ? t * 0.0f : 0), 0), (k * q, t), (k * q - t * 0.9f, 0), (k * q, -t)], 12, crease: 180)); });
        }
        if (m.Close) m.Tube(f, [new(r * 0.55f, h - t, 0), new(r * 0.2f, h * 0.7f, r * 0.2f), new(-r * 0.1f, t, r * 0.3f), new(-r * 0.3f, t, -r * 0.1f)], t * 0.9f, 5, ends: true);
        m.Weighs(5 * r * r / 0.048f, Material.Cloth, floats: true);
        m.Bump(new(-r, 0, -r), new(r, h, r), true);
    }, mounts: [Mount.Floor, Mount.Surface]);

    public static readonly PropType NetPile = Of("net_pile", "Heap of nylon nets", Category.Harbour, V(1.1f, 0.42f, 0.9f), 530, "Green or blue, with floats of plastic.", [Setting.Choice("rope", "Net", new("green", "Green"), new("blue", "Blue"), new("orange", "Orange"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        var random = m.Random("folds");
        float p = random.Next() * 6, q = random.Next() * 6;
        float Up(float a, float b)
        {
            // Three lumps that run into each other, and folds.
            float far = a * a + b * b, high = 0.30f;
            for (int i = 0; i < 3; i++) { float t = p + i * 2.1f, dx = a - MathF.Sin(t) * 0.42f, dy = b - MathF.Cos(t) * 0.42f; high = MathF.Max(high, (1 - 0.17f * i) * MathF.Exp(-(dx * dx + dy * dy) * 4.5f)); }
            return Math.Clamp(high * (0.92f + 0.08f * MathF.Sin(a * 9 + q) * MathF.Cos(b * 8 + p)) * MathF.Min(1, (1 - far) * 2.6f), 0, 0.98f);
        }
        // Around a middle, so that its outline is round.
        Vector3 At(float turn, float k) { float a = MathF.Sin(turn) * k, b = MathF.Cos(turn) * k, edge = k > 0.9f ? 0.93f + 0.055f * MathF.Sin(turn * 5 + p) : 0.985f; return new(a * x * edge, Up(a, b) * h, b * z * edge); }
        m.Always(() => m.Sheet(Nylon(m).Shade(0.85f), 14, 5, new(MathF.PI * x * 1.6f, x), (u, v) => At(u * MathF.Tau, 1 - v * 0.97f)));
        // Ropes and floats lie on top.
        if (m.Level < 2) for (int i = 0; i < 2; i++) { float off = i * 0.5f - 0.25f; m.Tube(m.Linen, [.. Enumerable.Range(0, 7).Select(n => { float a = (n / 3f - 1) * 0.72f, b = off + 0.22f * MathF.Sin(a * 4 + p + i * 2); return new Vector3(a * x, MathF.Min(h - 0.012f, Up(a, b) * h + 0.008f), b * z); })], 0.010f, 3); }
        for (int i = 0; i < 6; i++)
        {
            float a = random.Around(0.62f), b = random.Around(0.62f), r = 0.055f;
            float y = MathF.Min(Up(a, b) * h, h - r * 1.9f);
            m.At(a * x, y - r * 0.2f, b * z, () => m.Lathe(m.Molded(i % 3 == 0 ? "white" : "orange"), [(0, 0), (r * 0.85f, r * 0.4f), (r, r), (r * 0.7f, r * 1.7f), (0, r * 2)], 7, crease: 60));
        }
        m.Weighs(28 * m.W * h * m.D / 0.42f, Material.Cloth);
        m.Bump(new(-x * 0.8f, 0, -z * 0.8f), new(x * 0.8f, h * 0.7f, z * 0.8f));
    });

    public static readonly PropType LobsterPot = Of("lobster_pot", "Lobster pot, modern", Category.Harbour, V(0.75f, 0.35f, 0.5f), 770, "A steel frame with net, and a rope with a small buoy.", [RopeColor, Common.Paint(5, "black", "green", "orange")], m =>
    {
        float x = m.W / 2, z = m.D / 2 - 0.03f, h = m.H, r = 0.012f, round = h - r;
        Finish f = m.Painted(Bands.Plastic), net = Nylon(m);
        m.Always(() => m.Box(Maker.Rust, -x, 0, -z, x, 0.018f, -z + 0.03f)); m.Always(() => m.Box(Maker.Rust, -x, 0, z - 0.03f, x, 0.018f, z));
        foreach (float a in (float[])[-1, 0, 1])
        {
            float px = a * (x - r);
            m.Always(() => m.Rod(f, r, new(px, r, -z + r), new(px, h * 0.62f, -z + r), new(px, round, -z * 0.45f), new(px, round, z * 0.45f), new(px, h * 0.62f, z - r), new(px, r, z - r)));
            m.Rod(f, r * 0.8f, new(px, r, -z + r), new(px, r, z - r));
        }
        foreach (var (y, at) in ((float, float)[])[(h * 0.62f, -z + r), (h * 0.62f, z - r), (round, -z * 0.45f), (round, z * 0.45f)]) m.Rod(f, r * 0.7f, new(-x + r, y, at), new(x - r, y, at));
        // The net is real strings, wide ones.
        if (m.Level < 2)
        {
            Vector2[] line = [new(-z + r, 0.02f), new(-z + r, h * 0.62f), new(-z * 0.45f, round), new(z * 0.45f, round), new(z - r, h * 0.62f), new(z - r, 0.02f)];
            int n = m.Close ? 5 : 2;
            foreach (int side in (int[])[-1, 1]) for (int i = 0; i < n; i++)
            {
                float a0 = Geo.Lerp(-x, x, i / (float)n), a1 = Geo.Lerp(-x, x, (i + 1f) / n);
                m.Tube(net, [.. Enumerable.Range(0, 6).Select(k => new Vector3(Math.Clamp(Geo.Lerp(side < 0 ? a0 : a1, side < 0 ? a1 : a0, k % 2), -x + r, x - r), line[k].Y, line[k].X))], 0.0035f, 3);
            }
            foreach (int s in (int[])[-1, 1]) { float px = s * (x - r); for (int i = 0; i < 3; i++) { float k = (i - 1) * 0.55f * z; m.Tube(net, [new(px, 0.02f, k - z * 0.25f), new(px, h * 0.60f, k + z * 0.2f)], 0.0035f, 3); m.Tube(net, [new(px, 0.02f, k + z * 0.25f), new(px, h * 0.60f, k - z * 0.2f)], 0.0035f, 3); } }
        }
        float b = MathF.Min(0.055f, h * 0.16f);
        m.Lying(true, 0, round + r - b * 1.05f, 0, () => m.Lathe(m.Molded("orange"), [(b * 0.4f, -b * 1.6f), (b, -b * 0.7f), (b, b * 0.7f), (b * 0.4f, b * 1.6f)], 8, crease: 50, top: true, bottom: true));
        m.Tube(net, [new(-b * 1.5f, round - b, 0), new(-x * 0.5f, round - 0.004f, z * 0.25f), new(-x * 0.85f, h * 0.70f, z * 0.80f), new(-x * 0.6f, 0.03f, z + 0.018f), new(x * 0.1f, 0.012f, z + 0.018f)], 0.008f, 4);
        m.Weighs(11 * m.W * h * m.D / 0.13f, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, h, z));
    }, mounts: [Mount.Floor, Mount.Surface]);

    public static readonly PropType Anchor = Of("anchor", "Anchor, modern", Category.Harbour, V(0.75f, 0.28f, 1.2f), 230, "Of galvanised steel with two flukes, lying on the ground.", [Setting.Choice("metal", "Metal", new("steel", "Galvanised"), new("rust", "Rusty")), Setting.Switch("chain", "Chain", true)], m =>
    {
        // In a wide place it lies across.
        bool across = m.W > m.D * 1.2f;
        float length = across ? m.W : m.D, wide = MathF.Min(across ? m.D : m.W, length * 0.8f);
        m.At(Matrix4x4.CreateRotationY(across ? MathF.PI / 2 : 0), () => LyingAnchor(m, wide / 2, length / 2, MathF.Min(m.H, length * 0.32f)));
    }, mounts: [Mount.Floor, Mount.Surface], max: V(2.4f, 1, 2.4f));

    private static void LyingAnchor(Maker m, float x, float z, float h)
    {
        float t = MathF.Min(0.05f, h * 0.18f), hub = z * 0.55f;
        var f = m.Choice("metal") == "steel" ? Maker.Steel : Maker.Rust;
        // The shank lies on its end, the flukes dig in at the other one.
        m.Always(() => m.Beam(f, new(0, h * 0.45f, hub), new(0, t * 0.7f, -z + t), Vector3.UnitY, t * 0.7f, t * 1.3f));
        m.Always(() => m.Lying(true, 0, h * 0.45f, hub, () => m.Lathe(f, [(t * 0.75f, -x), (t * 0.75f, x)], 7, top: true, bottom: true)));
        foreach (int s in (int[])[-1, 1])
        {
            // A fluke: a flat blade with a point.
            Vector3 a = new(s * t * 1.2f, h * 0.45f, hub), b = new(s * x * 0.72f, h * 0.45f, hub), tip = new(s * x * 0.22f, h - 0.012f, -z * 0.10f), n = Vector3.Normalize(Vector3.Cross(b - a, tip - a)) * (s * -0.012f);
            Vector3[] top = [a + n, b + n, tip + n * 0.4f], low = [a - n, b - n, tip - n * 0.4f];
            void Tri(params Vector3[] p) { if (s < 0) Array.Reverse(p); m.Always(() => m.Patch(f, p)); }
            Tri(top[0], top[2], top[1]);
            Tri(low[0], low[1], low[2]);
            for (int i = 0; i < 3; i++) { int k = (i + 1) % 3; Tri(top[i], top[k], low[k], low[i]); }
            m.Always(() => m.Beam(f, new(s * t, h * 0.42f, hub), new(s * t * 1.8f, t * 0.35f, z - t * 0.6f), Vector3.UnitX, t * 1.2f, t * 0.6f));
        }
        m.Lying(true, 0, t * 0.8f, -z + t * 1.4f, () => m.Lathe(f, [(t * 0.42f, -t * 0.7f), (t * 0.42f, t * 0.7f)], 6, top: true, bottom: true));
        if (m.On("chain") && m.Level < 2) for (int i = 0; i < 7; i++) { float a = i * 0.45f, r = t * 0.75f; Vector3 at = new(x * 0.12f + MathF.Sin(a) * x * 0.45f, t * 0.28f, -z + t * 2 + i * t * 1.15f), way = Vector3.Normalize(new(MathF.Cos(a) * x * 0.2f, 0, t * 1.15f)); m.Beam(f.Shade(0.8f), at - way * r, at + way * r, i % 2 == 0 ? Vector3.UnitY : Vector3.UnitX, t * (i % 2 == 0 ? 0.8f : 0.45f), t * (i % 2 == 0 ? 0.35f : 0.5f)); }
        m.Weighs(22 * x * h * z / 0.0625f, Material.Metal);
        m.Anchor(new(0, t, -z + t), -Vector3.UnitZ);
        m.Bump(new(-x * 0.8f, 0, -z * 0.1f), new(x * 0.8f, h * 0.8f, z));
        m.Bump(new(-t, 0, -z), new(t, t * 2, z * 0.5f));
    }

    public static readonly HandTool Rod = new("modern_fishing_rod", "Fishing rod, modern", 2.1f, 0.12f, 0.05f, 260, [new("black", "Black"), new("blue", "Blue", 0), new("red", "Red", 0)], (m, kind, r) =>
    {
        float t = r.T / 2, x = r.B / 2, back = -x + t * 0.9f;
        m.Always(() => m.Lathe(m.Molded(kind), [(t * 0.40f, r.L * 0.20f), (t * 0.28f, r.L * 0.6f), (t * 0.12f, r.L)], 6, true, 70, top: true, warp: p => p with { X = p.X + back }));
        m.Always(() => m.Lathe(Maker.Rubber.Shade(1.5f), [(t * 0.72f, 0), (t * 0.60f, r.L * 0.06f), (t * 0.60f, r.L * 0.17f), (t * 0.42f, r.L * 0.21f)], 7, bottom: true, warp: p => p with { X = p.X + back }));
        // The reel, and rings that lead the line.
        float at = r.L * 0.19f, reel = MathF.Min(t * 0.95f, x * 0.5f);
        m.Box(Maker.Steel, back, at - 0.008f * r.S, -0.006f * r.S, x - reel, at + 0.012f * r.S, 0.006f * r.S);
        m.Lying(false, x - reel, at, -t * 0.8f, () => m.Lathe(Maker.Rubber.Shade(1.5f), [(reel * 0.95f, 0), (reel * 0.95f, t * 0.3f), (reel * 0.6f, t * 0.32f), (reel * 0.6f, t * 1.2f), (reel * 0.95f, t * 1.22f), (reel * 0.95f, t * 1.5f)], 9, crease: 40, top: true, bottom: true));
        Vector3 last = new(x - reel, at + reel * 0.6f, 0);
        foreach (float k in (float[])[0.36f, 0.56f, 0.76f, 0.985f])
        {
            float out_ = back + (x - back) * 0.45f * (1.1f - k);
            m.Box(Maker.Steel, back, r.L * k - 0.002f * r.S, -0.002f * r.S, out_, r.L * k + 0.002f * r.S, 0.002f * r.S);
            m.Tube(m.Linen, [last, new(out_, r.L * k, 0)], 0.0012f * r.S, 3);
            last = new(out_, r.L * k, 0);
        }
        m.Weighs(0.6f * r.S, Material.Plastic, floats: true);
    }) { Eras = [Era.Modern], Metal = false, Wooden = false, Hand = 0.11f, Butt = 0.012f };

    public static readonly PropType FishingRod = Rod.Type() with { For = ("fishing_rod", "modern") };

    public static readonly PropType Stall = Of("market_stall", "Market stall, modern", Category.Yard, V(2.6f, 2.4f, 2), 1100, "Tubes with a roof of plastic sheet, and folding tables with crates.", [Cloth, Setting.Switch("goods", "With goods", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, r = 0.02f, eave = h * 0.84f, px = x - 0.08f, pz = z - 0.12f, top = MathF.Min(0.78f, h * 0.34f);
        Finish f = m.Coat("white"), sheet = m.Painted(Bands.Plastic);
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1])
        {
            m.Always(() => m.Box(f, s * px - r, 0, k * pz - r, s * px + r, eave, k * pz + r, 0, Faces.Bottom | Faces.Top));
            m.Bump(new(s * px - 0.03f, 0, k * pz - 0.03f), new(s * px + 0.03f, eave, k * pz + 0.03f));
        }
        Roof(m, sheet, x, z, eave, h);
        // Two tables, with room for the seller behind them.
        float front = pz - 0.10f, deep = MathF.Min(0.75f, z * 0.8f);
        m.Always(() => m.Box(m.Molded("white"), -px + 0.05f, top - 0.04f, front - deep, px - 0.05f, top, front));
        m.Always(() => m.Box(sheet.Shade(0.9f), -px + 0.05f, 0.10f, front - 0.004f, px - 0.05f, top - 0.04f, front + 0.004f));
        foreach (float a in (float[])[-0.85f, 0, 0.85f]) m.Rod(Maker.Steel, 0.014f, new(a * px, top - 0.04f, front - deep + 0.06f), new(a * px, 0.014f, front - deep + 0.06f), new(a * px, 0.014f, front - 0.05f));
        if (m.On("goods"))
        {
            var random = m.Random("goods");
            string[] colors = ["orange", "green", "yellow", "red", "brown"];
            int n = Math.Clamp((int)(px * 2 / 0.55f), 2, 6);
            for (int i = 0; i < n; i++)
            {
                float a = -px + 0.10f + (px * 2 - 0.2f) * i / n, b = -px + 0.10f + (px * 2 - 0.2f) * (i + 1) / n - 0.03f, d = deep * 0.8f, z0 = front - deep * 0.9f, z1 = z0 + d;
                var g = m.Molded(colors[(int)(random.Next() * 4.99f)]);
                if (m.Level == 2) { m.Box(g, a, top, z0, b, top + 0.14f, z1, 0, Faces.Bottom); continue; }
                m.Always(() => m.Tray(m.Molded(i % 2 == 0 ? "blue" : "green").Shade(0.9f), V(a, top, z0), V(b, top + 0.13f, z1), 0.012f));
                m.Always(() => m.Box(g.Shade(0.75f), a + 0.012f, top + 0.02f, z0 + 0.012f, b - 0.012f, top + 0.11f, z1 - 0.012f, 0, Faces.All & ~Faces.Top));
                if (m.Close) for (int k = 0; k < 6; k++) m.At(Geo.Lerp(a, b, 0.28f + 0.44f * (k % 2)), top + 0.09f, Geo.Lerp(z0, z1, 0.2f + 0.3f * (k / 2)), () => m.Lathe(g, [(0.07f, 0), (0.055f, 0.05f), (0, 0.075f)], 6));
            }
        }
        m.Weighs(55 * m.W * m.D / 5.2f, Material.Metal);
        m.Use("work", new(0, 0, front - deep - 0.3f), Vector3.UnitZ);
        m.Bump(new(-px, 0, front - deep), new(px, top, front));
        m.Bump(new(-x, eave - 0.05f, -z), new(x, h * 0.95f, z));
        m.Holds(new(0, top, front - deep / 2), m.W * 0.85f, deep * 0.9f, eave - top);
    }, bend: 0.25f, min: V(1.4f, 1.9f, 1.2f), max: V(5, 3.2f, 3.2f));

    /// <summary>A roof of cloth or plastic with four slopes and an edge that hangs down.</summary>
    private static void Roof(Maker m, Finish f, float x, float z, float eave, float h)
    {
        float ridge = MathF.Max(0.05f, x - z);
        Vector3 L = new(-ridge, h - 0.006f, 0), R = new(ridge, h - 0.006f, 0);
        Vector3 P(int s, int k, float y, float i = 0) => new(s * (x - i), y, k * (z - i));
        m.Always(() =>
        {
            foreach (int k in (int[])[-1, 1])
            {
                // Seen from its own side, left and right change places at the back.
                Vector3 l = k > 0 ? L : R, r = k > 0 ? R : L, d = V(0, 0.012f, 0);
                m.Patch(f, P(-k, k, eave), P(k, k, eave), r, l);
                m.Patch(f, P(k, k, eave), P(k, -k, eave), r);
                m.Patch(f.Shade(0.65f), l - d, r - d, P(k, k, eave) - d, P(-k, k, eave) - d);
                m.Patch(f.Shade(0.65f), r - d, P(k, -k, eave) - d, P(k, k, eave) - d);
                float low = eave - (h - eave) * 0.45f;
                m.Patch(f.Shade(0.95f), P(-k, k, low), P(k, k, low), P(k, k, eave), P(-k, k, eave));
                m.Patch(f.Shade(0.95f), P(k, k, low), P(k, -k, low), P(k, -k, eave), P(k, k, eave));
                m.Patch(f.Shade(0.6f), P(-k, k, eave, 0.004f), P(k, k, eave, 0.004f), P(k, k, low, 0.004f), P(-k, k, low, 0.004f));
                m.Patch(f.Shade(0.6f), P(k, k, eave, 0.004f), P(k, -k, eave, 0.004f), P(k, -k, low, 0.004f), P(k, k, low, 0.004f));
            }
        });
    }

    public static readonly PropType Awning = Of("awning", "Pavilion", Category.Yard, V(3, 2.6f, 3), 230, "A folding frame with a roof of cloth. One can walk under it.", [Cloth], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, eave = h * 0.80f, r = 0.02f, px = x - 0.03f, pz = z - 0.03f;
        Finish f = m.Coat("white");
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1])
        {
            m.Always(() => m.Box(f, s * px - r, 0, k * pz - r, s * px + r, eave, k * pz + r, 0, Faces.Bottom | Faces.Top));
            m.Box(f, s * px - 0.03f, 0, k * pz - 0.03f, s * px + 0.03f, 0.012f, k * pz + 0.03f, 0, Faces.Bottom);
            m.Bump(new(s * px - 0.03f, 0, k * pz - 0.03f), new(s * px + 0.03f, eave, k * pz + 0.03f));
        }
        Roof(m, m.Painted(Bands.Cloth), x, z, eave, h);
        // The frame folds like scissors.
        if (m.Close) foreach (int k in (int[])[-1, 1]) for (int i = 0; i < 2; i++) foreach (int s in (int[])[-1, 1])
        {
            float a = -px + i * px, b = a + px, y0 = eave - 0.42f, y1 = eave - 0.05f;
            m.Beam(f, new(a, s < 0 ? y0 : y1, k * pz), new(b, s < 0 ? y1 : y0, k * pz), Vector3.UnitZ, 0.012f, 0.022f);
        }
        m.Weighs(20 * m.W * m.D / 9, Material.Metal);
        m.Bump(new(-x, eave, -z), new(x, h * 0.92f, z));
    }, bend: 0.25f, min: V(1.5f, 1.9f, 1.5f), max: V(6, 3.6f, 6));

    public static readonly PropType Tent = Of("tent", "Dome tent", Category.Camp, V(2.2f, 1.3f, 2.4f), 520, "Of nylon over two bent rods. The entrance is at the front.", [Cloth, Setting.Switch("closed", "Closed", false)], m =>
    {
        float x = m.W / 2 - 0.01f, z = m.D / 2 - 0.01f, h = m.H - 0.018f;
        Finish f = m.Painted(Bands.Cloth), inside = f.Shade(0.5f);
        const int around = 16, up = 5;
        // Round above, almost square on the ground.
        Vector3 At(float a, float k, float inward = 0)
        {
            float s = MathF.Sin(a), c = MathF.Cos(a), square = 1 / MathF.Max(MathF.Abs(s), MathF.Abs(c)), wide = Geo.Lerp(square, 1, k) * MathF.Cos(k * MathF.PI / 2 * 0.96f) * (square > 1.2f ? 0.92f : 1);
            return new(s * wide * (x - inward), MathF.Sin(k * MathF.PI / 2) * (h - inward), c * wide * (z - inward));
        }
        bool open = !m.On("closed");
        int n = m.Level == 2 ? around / 2 : around, rows = m.Level == 2 ? 2 : up;
        float half = MathF.Tau / n / 2;
        // The door is the face in the middle of the front.
        for (int i = 0; i < n; i++) for (int k = 0; k < rows; k++)
        {
            float a = i * MathF.Tau / n - half, b = a + MathF.Tau / n, v0 = k / (float)rows, v1 = (k + 1f) / rows;
            bool door = open && i == 0 && v1 < 0.65f && m.Level < 2, wing = open && m.Level < 2 && (i == 1 || i == n - 1) && v1 < 0.45f;
            if (door || wing) continue;
            var g = i % 4 < 2 ? f : f.Shade(0.88f);
            Vector3 p0 = At(a, v0), p1 = At(b, v0), p2 = At(b, v1), p3 = At(a, v1), q0 = At(a, v0, 0.012f), q1 = At(b, v0, 0.012f), q2 = At(b, v1, 0.012f), q3 = At(a, v1, 0.012f);
            m.Always(() => { m.Patch(g, p0, p1, p2); m.Patch(g, p0, p2, p3); if (m.Level < 2) { m.Patch(inside, q2, q1, q0); m.Patch(inside, q3, q2, q0); } });
        }
        m.Always(() => m.Box(m.Coat("grey"), -x * 0.96f, 0, -z * 0.96f, x * 0.96f, 0.012f, z * 0.96f, 0, Faces.Bottom));
        // The rods run in sleeves over the outside.
        if (m.Level < 2) foreach (int s in (int[])[-1, 1]) m.Tube(Maker.Rubber.Shade(1.5f), [.. Enumerable.Range(0, 9).Select(i => { float t = i / 4f - 1, a = (s > 0 ? MathF.PI / 4 : -MathF.PI / 4) + (t > 0 ? MathF.PI : 0); return At(a, 1 - MathF.Abs(t)) + V(0, 0.008f, 0); })], 0.010f, 4);
        m.Weighs(6, Material.Cloth, floats: true, hazard: Hazard.Flammable);
        m.Use("sleep", new(0, 0.02f, 0), Vector3.UnitZ);
        m.Bump(new(-x * 0.95f, 0, -z * 0.95f), new(x * 0.95f, h * 0.7f, -z * 0.8f));
        foreach (int s in (int[])[-1, 1]) m.Bump(new(s < 0 ? -x : x * 0.8f, 0, -z * 0.9f), new(s < 0 ? -x * 0.8f : x, h * 0.7f, z * 0.9f));
    }, bend: 0.3f, max: V(4, 2.2f, 4.5f));

    public static readonly PropType Backpack = Of("backpack", "Backpack, modern", Category.Camp, V(0.36f, 0.55f, 0.28f), 410, "Of nylon, with a pocket and a rolled mat.", [Cloth, Setting.Switch("mat", "Mat", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, mat = m.On("mat") ? h * 0.18f : 0, top = h - mat, front = z * 0.45f, back = -z + 0.03f;
        Finish f = m.Painted(Bands.Cloth), dark = Maker.Rubber.Shade(1.5f);
        m.Always(() => m.Box(f, -x * 0.90f, 0, back, x * 0.90f, top, front, x * 0.22f, Faces.None, p => p.Y > top * 0.6f ? p with { X = p.X * 0.86f } : p));
        m.Always(() => m.Box(f.Shade(0.82f), -x * 0.62f, h * 0.06f, front - 0.01f, x * 0.62f, top * 0.55f, z, x * 0.14f, Faces.Back));
        foreach (int s in (int[])[-1, 1])
        {
            m.Box(f.Shade(0.82f), s * x * 0.86f, h * 0.05f, back + z * 0.25f, s * x, top * 0.36f, front * 0.6f, 0.012f);
            m.Bar(dark, [(new(s * x * 0.32f, top * 0.92f, back + 0.006f), 0.05f), (new(s * x * 0.42f, top * 0.65f, -z + 0.008f), 0.055f), (new(s * x * 0.52f, top * 0.30f, -z + 0.008f), 0.035f), (new(s * x * 0.62f, h * 0.06f, back + 0.004f), 0.025f)], Vector3.UnitX, 0.012f);
            m.Box(dark, s * x * 0.42f - 0.012f, top * 0.56f, front + 0.001f, s * x * 0.42f + 0.012f, top * 0.94f, front + 0.012f, 0, Faces.Back);
        }
        m.Tube(dark, [new(-0.04f, top - 0.01f, back + 0.04f), new(-0.03f, top - (mat > 0 ? -0.008f : 0.007f), back + 0.03f), new(0.03f, top - (mat > 0 ? -0.008f : 0.007f), back + 0.03f), new(0.04f, top - 0.01f, back + 0.04f)], 0.006f, 4);
        if (mat > 0) m.Always(() => m.Lying(true, 0, h - mat / 2, 0, () => m.Lathe(m.Molded("blue"), [(mat * 0.18f, -x), (mat / 2, -x), (mat / 2, x), (mat * 0.18f, x)], 9, crease: 40, top: true, bottom: true)));
        m.Weighs(9, Material.Cloth, floats: true);
        m.Bump(new(-x, 0, -z), new(x, top, z));
    }, mounts: [Mount.Floor, Mount.Surface]);

    public static readonly PropType Railing = Of("railing", "Railing, steel", Category.Street, V(2, 1.1f, 0.12f), 170, "Goes on to the left and right: half a post at each end.", [Common.Paint(2, "grey", "yellow", "white", "blue"), Setting.Choice("style", "Between the posts", new("bars", "Two bars"), new("upright", "Upright bars"))], m =>
    {
        float x = m.W / 2, h = m.H, z = MathF.Min(m.D / 2, 0.03f), r = z * 0.75f;
        var f = m.Painted(Bands.Paint);
        foreach (int s in (int[])[-1, 1])
        {
            m.Always(() => m.Box(f, s * x, 0, -z, s * (x - z), h, z, 0, (s > 0 ? Faces.Right : Faces.Left) | Faces.Bottom));
            m.Box(f, s * x, 0, -m.D / 2, s * (x - m.D / 2), 0.012f, m.D / 2, 0, (s > 0 ? Faces.Right : Faces.Left) | Faces.Bottom);
            m.Use("join", new(s * x, 0, 0), Vector3.UnitX * s);
        }
        m.Always(() => m.Box(f, -x + z, h - r * 2, -r, x - z, h, r, 0, Faces.Left | Faces.Right));
        bool bars = m.Choice("style") == "bars";
        foreach (float y in bars ? (float[])[0.33f, 0.65f] : [0.12f]) m.Always(() => m.Box(f, -x + z, h * y, -r * 0.8f, x - z, h * y + r * 1.6f, r * 0.8f, 0, Faces.Left | Faces.Right));
        if (!bars && m.Level < 2) { int n = Math.Max(2, (int)MathF.Round(m.W / (m.Close ? 0.18f : 0.5f))); for (int i = 1; i < n; i++) { float a = -x + m.W * i / n; m.Always(() => m.Box(f, a - 0.007f, h * 0.12f + r * 1.6f, -0.007f, a + 0.007f, h - r * 2, 0.007f, 0, Faces.Top | Faces.Bottom)); } }
        m.Weighs(14 * m.W, Material.Metal, @fixed: true);
        m.Bump(new(-x, 0, -z), new(x, h, z));
    }, joins: true, max: V(4, 1.4f, 0.3f));

    public static readonly PropType Support = Of("mine_support", "Mine support, steel", Category.Mining, V(2.6f, 2.4f, 0.3f), 340, "An arch or a frame of steel beams. One walks through along Z.", [Setting.Choice("shape", "Shape", new("arch", "Arch"), new("frame", "Frame")), Setting.Choice("state", "State", new("rust", "Rusty"), new("paint", "Painted"))], m =>
    {
        float x = m.W / 2, h = m.H, w = MathF.Min(m.D * 0.9f, 0.16f), t = MathF.Min(0.14f, m.W * 0.06f);
        var f = (m.Choice("state") == "rust" ? Maker.Rust : m.Coat("yellow")).Shade(m.Random("steel").Between(0.8f, 1));
        Vector3[] line;
        if (m.Choice("shape") == "arch")
        {
            float r = MathF.Min(x, h * 0.6f), n = m.Level == 2 ? 4 : 8;
            line = [new(-x + t / 2, 0, 0), .. Enumerable.Range(0, (int)n + 1).Select(i => { float a = MathF.PI * i / n; return new Vector3(-MathF.Cos(a) * (x - t / 2), h - r + MathF.Sin(a) * (r - t / 2), 0); }), new(x - t / 2, 0, 0)];
        }
        else line = [new(-x + t / 2, 0, 0), new(-x + t / 2, h - t / 2, 0), new(x - t / 2, h - t / 2, 0), new(x - t / 2, 0, 0)];
        // A web with a flange on its inner and outer side.
        void Along(float off, float wide, float thick)
        {
            var path = line.Select((p, i) =>
            {
                Vector3 a = i > 0 ? Vector3.Normalize(p - line[i - 1]) : Vector3.Normalize(line[1] - p), b = i < line.Length - 1 ? Vector3.Normalize(line[i + 1] - p) : a;
                Vector3 na = new(-a.Y, a.X, 0), nb = new(-b.Y, b.X, 0), n = Vector3.Normalize(na + nb);
                return (p + n * off / MathF.Max(0.5f, Vector3.Dot(n, na)), wide);
            }).ToArray();
            m.Always(() => m.Bar(f, path, Vector3.UnitZ, thick));
        }
        if (m.Level == 2) Along(0, w, t);
        else { Along(t / 2 - 0.007f, w, 0.014f); Along(-t / 2 + 0.007f, w, 0.014f); Along(0, 0.014f, t - 0.028f); }
        foreach (int s in (int[])[-1, 1])
        {
            m.Box(f, s * x, 0, -m.D / 2, s * (x - t * 1.6f), 0.02f, m.D / 2, 0, Faces.Bottom);
            if (m.Choice("shape") == "frame") m.Beam(f, new(s * (x - t), h * 0.72f, 0), new(s * (x - h * 0.24f), h - t, 0), Vector3.UnitZ, w * 0.6f, 0.03f);
            m.Bump(new(s < 0 ? -x : x - t, 0, -w / 2), new(s < 0 ? -x + t : x, h * 0.8f, w / 2));
        }
        m.Bump(new(-x * 0.6f, h - t, -w / 2), new(x * 0.6f, h, w / 2));
        m.Weighs(30 * (m.W + h * 2), Material.Metal, @fixed: true);
    }, bend: 0.2f, min: V(1.4f, 1.6f, 0.12f), max: V(5, 4, 0.6f));

    public static readonly PropType MineCart = Of("mine_cart", "Mine cart, steel", Category.Mining, V(0.85f, 0.95f, 1.4f), 620, "A tub of steel plates. The origin goes on top of the rails, 12 cm above the floor.", [Common.Paint(3, "yellow", "grey", "blue", "red"), Setting.Choice("load", "Load", new("empty", "Empty"), new("rock", "Rock"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, r = MathF.Min(0.15f, h * 0.17f), low = r * 1.7f, gauge = MathF.Min(0.30f, x * 0.72f), end = z - 0.09f, rim = h * (m.Choice("load") == "rock" ? 0.84f : 1), t = 0.02f;
        Finish f = m.Painted(Bands.Paint), iron = Maker.Rust.Shade(0.8f);
        Vector3 In(Vector3 p) => p.Y < low + 0.06f ? new(p.X * 0.66f, p.Y, p.Z * 0.90f) : p;
        foreach (int s in (int[])[-1, 1])
        {
            m.Always(() => m.Box(f, s * x, low, -end, s * (x - t), rim, end, 0, Faces.None, In));
            m.Always(() => m.Box(f, -x + t, low, s * end, x - t, rim, s * (end - t), 0, Faces.Left | Faces.Right, In));
            m.Box(iron, s * x * 0.55f, low - 0.07f, -z + 0.04f, s * (x * 0.55f - 0.06f), low, z - 0.04f);
            // Buffers with a hook.
            m.Box(iron, -x * 0.3f, low - 0.07f, s * (z - 0.05f), x * 0.3f, low + 0.03f, s * z);
            m.Anchor(new(0, low - 0.02f, s * z), Vector3.UnitZ * s);
            if (m.Close) foreach (int k in (int[])[-1, 1]) m.Box(f.Shade(0.85f), s * (x - 0.001f), low + 0.1f, k * end * 0.45f - 0.02f, s * (x + 0f) - s * 0.006f, rim, k * end * 0.45f + 0.02f);
        }
        m.Always(() => m.Box(f.Shade(0.6f), -x + t, low, -end + t, x - t, low + 0.012f, end - t, 0, Faces.Left | Faces.Right | Faces.Front | Faces.Back, In));
        if (m.Level < 2) Freight.Belt(m, f.Shade(0.9f), x, end + 0.012f, rim - 0.04f, 0.04f, 0, 0.012f);
        foreach (int k in (int[])[-1, 1]) m.Hinged(k < 0 ? "wheels_back" : "wheels_front", new(0, r, k * z * 0.48f), Vector3.UnitX, 360, 0, () =>
        {
            foreach (int s in (int[])[-1, 1]) m.Always(() => m.Lying(true, 0, r, k * z * 0.48f, () => m.Lathe(iron, s > 0 ? [(r * 1.0f, gauge - 0.045f), (r, gauge + 0.03f)] : [(r, -gauge - 0.03f), (r * 1.0f, -gauge + 0.045f)], 12, crease: 50, top: true, bottom: true)));
            m.Rod(iron, 0.02f, new(-gauge, r, k * z * 0.48f), new(gauge, r, k * z * 0.48f));
        });
        if (m.Choice("load") == "rock") m.Always(() =>
        {
            var random = m.Random("rock");
            float[] bump = [.. Enumerable.Range(0, 49).Select(_ => random.Between(0.55f, 1))];
            m.Sheet(new(Bands.Concrete, new(0.55f, 0.50f, 0.46f)), 6, 6, new(m.W, m.D), (u, v) => { float edge = MathF.Min(1, MathF.Min(MathF.Min(u, 1 - u), MathF.Min(v, 1 - v)) * 4); return new((u * 2 - 1) * (x - t), rim - 0.05f + edge * (h - rim + 0.045f) * bump[Math.Clamp((int)(u * 6.01f) * 7 + (int)(v * 6.01f), 0, 48)], (1 - v * 2) * (end - t)); }, [.. Enumerable.Repeat(true, 7)]);
        });
        else m.Holds(new(0, low + 0.012f, 0), x * 1.2f, end * 1.7f, h - low);
        m.Weighs(260 + (m.Choice("load") == "rock" ? 900 : 0), Material.Metal);
        m.Bump(new(-x, low, -end), new(x, h, end));
        m.Bump(new(-gauge, 0, -z), new(gauge, low, z));
    }, max: V(1.6f, 1.5f, 2.4f));

    public static readonly PropType WarningSign = Of("warning_sign", "Warning sign, modern", Category.Mining, V(0.6f, 1.5f, 0.1f), 80, "A blank yellow plate on a post, or on a wall.", [Setting.Choice("shape", "Shape", new("square", "Rectangle"), new("triangle", "Triangle")), Common.Paint(3, "yellow", "red", "white")], m =>
    {
        bool wall = m.Mount == Mount.Wall;
        float x = m.W / 2, h = m.H, shift = wall ? -h / 2 : 0, tall = wall ? h : MathF.Min(h * 0.45f, m.W), r = MathF.Min(0.02f, m.D * 0.25f), y = shift + h - tall / 2, back = wall ? 0 : r, t = 0.008f;
        var f = m.Painted(Bands.Paint);
        if (!wall) m.Always(() => m.Pillar(Maker.Steel, 0, 0, 0, r, h - (m.Choice("shape") == "triangle" ? tall * 0.12f : 0.01f), 7));
        if (m.Choice("shape") == "triangle")
        {
            float R = MathF.Min(tall / 1.5f, x / 0.866f), mid = y + tall / 2 - R;
            m.Always(() => m.Lying(false, 0, mid, back, () => m.Lathe(Maker.Rubber, [(R, 0), (R, t)], 3, top: true, bottom: true)));
            m.Always(() => m.Lying(false, 0, mid, back + t, () => m.Lathe(f, [(R * 0.84f, 0), (R * 0.84f, 0.002f)], 3, top: true)));
            float s = R * 0.55f;
            m.Blank("label", new(0, s, 0), new(-s / 2, mid - R * 0.36f, back + t + 0.005f), new(s / 2, mid - R * 0.36f, back + t + 0.005f));
        }
        else
        {
            m.Always(() => m.Box(f, -x, y - tall / 2, back, x, y + tall / 2, back + t));
            m.Blank("label", new(0, tall * 0.84f, 0), new(-x * 0.86f, y - tall * 0.42f, back + t + 0.003f), new(x * 0.86f, y - tall * 0.42f, back + t + 0.003f));
        }
        if (m.Close) foreach (int s in (int[])[-1, 1]) m.Lying(false, 0, y + s * tall * 0.45f * (m.Choice("shape") == "triangle" && s > 0 ? 0.35f : 1) * (m.Choice("shape") == "triangle" && s < 0 ? 0.92f : 1), back + t, () => m.Lathe(Maker.Steel, [(0.010f, 0), (0.007f, 0.005f)], 6, top: true));
        m.Weighs(4, Material.Metal, @fixed: true);
        m.Bump(new(-x, y - tall / 2, wall ? 0 : -r), new(x, y + tall / 2, back + 0.02f));
    }, mounts: [Mount.Floor, Mount.Wall], bend: 0.9f, min: V(0.3f, 0.3f, 0.02f), max: V(1.2f, 2.4f, 0.2f)) with { OtherSizes = [(Mount.Wall, V(0.6f, 0.6f, 0.03f))] };

    public static readonly PropType Rubble = Of("rubble", "Concrete rubble", Category.Yard, V(1.8f, 0.6f, 1.5f), 420, "Broken slabs with bent steel. It can be climbed over.", [Setting.Number("steel", "Steel bars", 7, 0, 12, 1)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        var random = m.Random("rubble");
        // A low heap of dust, and slabs that lean on each other.
        m.Always(() => m.Sheet(Maker.Concrete.Shade(0.75f), 12, 3, new(m.W * 2, x), (u, v) =>
        {
            float a = u * MathF.Tau, k = 1 - v * 0.97f, wob = 0.86f + 0.10f * MathF.Sin(a * 3 + 1) + 0.03f * MathF.Sin(a * 5);
            return new(MathF.Sin(a) * k * x * wob, (1 - k * k) * h * 0.42f, MathF.Cos(a) * k * z * wob);
        }));
        for (int i = 0; i < 9; i++)
        {
            bool large = i < 4;
            float a = i * 2.4f + random.Around(0.4f), far = large ? random.Between(0.12f, 0.35f) : random.Between(0.55f, 0.76f);
            float w = MathF.Min(x, z) * (large ? random.Between(0.34f, 0.46f) : random.Between(0.12f, 0.2f)), d = w * random.Between(0.6f, 0.9f), t = h * (large ? 0.16f : 0.12f), tilt = random.Between(0.15f, 0.4f) * (large ? 1 : 0.6f);
            float lift = MathF.Sin(tilt) * MathF.Max(w, d) + t, y = large ? MathF.Min(h * 0.94f - lift, h * (0.28f + 0.09f * i)) : h * 0.10f + MathF.Sin(tilt) * w;
            var corners = Enumerable.Range(0, 8).Select(_ => new Vector3(random.Between(0.72f, 1), 1, random.Between(0.72f, 1))).ToArray();
            var place = Matrix4x4.CreateRotationZ(tilt * (i % 2 == 0 ? 1 : -1)) * Matrix4x4.CreateRotationX(tilt * 0.5f) * Matrix4x4.CreateRotationY(random.Next() * 3) * Matrix4x4.CreateTranslation(MathF.Sin(a) * far * x, MathF.Max(y, t * 0.3f + MathF.Sin(tilt) * w), MathF.Cos(a) * far * z);
            void Slab() => m.At(place, () => m.Box(Maker.Concrete.Shade(random.Between(0.85f, 1.05f)), -w, 0, -d, w, t, d, 0, Faces.None, p => p * corners[(p.X > 0 ? 1 : 0) + (p.Y > t / 2 ? 2 : 0) + (p.Z > 0 ? 4 : 0)]));
            if (large) m.Always(Slab); else Slab();
        }
        for (int i = 0; i < (int)m.Number("steel"); i++)
        {
            float a = i * 2.1f + random.Around(0.5f), k = random.Between(0.1f, 0.45f), up = random.Between(0.70f, 0.97f), bend = random.Between(0.12f, 0.3f);
            Vector3 low = new(MathF.Sin(a) * k * x, h * 0.35f, MathF.Cos(a) * k * z), way = new(MathF.Sin(a + 0.6f) * x, 0, MathF.Cos(a + 0.6f) * z);
            m.Tube(Maker.Rust, [low, low + way * bend * 0.4f + V(0, h * (up - 0.35f) * 0.8f, 0), low + way * bend * 1.1f + V(0, h * (up - 0.35f), 0), low + way * bend * 1.7f + V(0, h * (up - 0.35f) * 0.7f, 0)], 0.009f, 4, ends: true);
        }
        m.Weighs(1300 * m.W * h * m.D * 0.35f, Material.Concrete);
        m.Bump(new(-x * 0.8f, 0, -z * 0.8f), new(x * 0.8f, h * 0.35f, z * 0.8f));
        m.Bump(new(-x * 0.45f, h * 0.35f, -z * 0.45f), new(x * 0.45f, h * 0.7f, z * 0.45f));
    });
}
