using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>Steel rails and ore carts. The track runs where <see cref="Rails"/> lays it, so wooden and steel pieces fit together.</summary>
internal static class SpaceRails
{
    /// <summary>Polished by wheels.</summary>
    internal static Finish Steel { get; } = new(Bands.Metal, new(0.62f, 0.60f, 0.58f));

    internal static void Rail(Maker m, float top, Vector3[] path)
    {
        const float head = 0.057f, foot = 0.018f;
        (Vector3, float)[] At(float y, float high) => [.. path.Select(p => (p with { Y = y - high / 2 }, high))];
        if (m.Level == 2) { m.Always(() => m.Bar(Steel, At(top, head + foot), Vector3.UnitY, 0.06f)); return; }
        m.Always(() => m.Bar(Steel, At(top, head), Vector3.UnitY, 0.05f));
        m.Always(() => m.Bar(Maker.Rust.Shade(0.8f), At(top - head, foot), Vector3.UnitY, 0.11f));
    }

    /// <summary>A flat beam with a clamp on each rail.</summary>
    internal static void Sleeper(Maker m, Vector3 left, Vector3 right, Vector3 middle, float gauge, float top, float shade)
    {
        float high = top - 0.075f;
        m.Always(() => m.Beam(Frame(m).Shade(shade + 0.3f), left with { Y = high / 2 }, right with { Y = high / 2 }, Vector3.UnitY, 0.18f, high, 0, Edges.None, Faces.Bottom));
        if (!m.Close || Vector3.Distance(left, right) > gauge + 0.5f) return;
        var way = Vector3.Normalize(right - left);
        Maker.Sides(s =>
        {
            Vector3 at = (middle + way * s * (gauge / 2 + 0.085f)) with { Y = high + 0.014f };
            m.Always(() => m.Beam(Trim(m), at - way * 0.03f, at + way * 0.03f, Vector3.UnitY, 0.09f, 0.028f, 0, Edges.None, Faces.Bottom));
        });
    }

    public static readonly PropType Track = Type("scifi_mine_rails", "Rails, sci-fi", Category.Mining, V(1, 0.12f, 2.4f), 260, "A straight piece of steel track along its depth. Pieces laid end to end look like one.", [Rails.Gauge],
        m => Rails.Track.Make(m), joins: true, min: Rails.Track.Min, max: Rails.Track.Max, @for: ("mine_rails", "scifi"));

    public static readonly PropType Bend = Type("scifi_mine_rails_curve", "Rails, curve, sci-fi", Category.Mining, V(2, 0.12f, 2), 480, "A quarter turn from the front to one side.", [Side(), Rails.Gauge],
        m => Rails.Bend.Make(m), joins: true, min: Rails.Bend.Min, max: Rails.Bend.Max, @for: ("mine_rails_curve", "scifi"));

    public static readonly PropType Switch = Type("scifi_mine_rails_switch", "Rails, switch, sci-fi", Category.Mining, V(2.2f, 0.12f, 2.4f), 620, "A track straight on and another that turns off to one side. The tongue moves.", [Side(), Rails.Gauge],
        m => Rails.Switch.Make(m), joins: true, min: Rails.Switch.Min, max: Rails.Switch.Max, @for: ("mine_rails_switch", "scifi"));

    private static Setting Side() => Setting.Choice("side", "Turns to", new("right", "The right"), new("left", "The left", 2));

    public static readonly PropType End = Type("scifi_mine_rails_end", "Rails, end stop, sci-fi", Category.Mining, V(1, 0.85f, 1.2f), 330, "The track ends at the back, at a striped beam with two rubber buffers.", [Rails.Gauge], m =>
    {
        float gauge = Rails.Fit(m, m.W), z = m.D / 2, t = 0.13f, at = -z + MathF.Min(0.46f, m.D * 0.42f), y = m.H;
        Rails.Straight(m, 0, at - t, z, gauge, Rails.Top);
        Maker.Sides(s =>
        {
            m.Always(() => m.Box(Frame(m).Shade(1.2f), s * gauge / 2 - t / 2, 0, at - t, s * gauge / 2 + t / 2, y - 0.03f, at, m.Close ? 0.012f : 0, Faces.Bottom));
            m.Always(() => m.Beam(Hull(m), new(s * gauge / 2, 0.05f, -z + 0.08f), new(s * gauge / 2, y * 0.74f, at - t * 0.8f), Vector3.UnitX, 0.10f, 0.09f));
            if (m.Level < 2) m.Always(() => m.Lying(false, s * gauge / 2, y - 0.15f, at + 0.09f, () => m.Pillar(Maker.Rubber, 0, 0, 0, 0.075f, 0.07f, 8)));
        });
        m.Always(() => m.Box(Warning(m), -m.W / 2, y - 0.27f, at, m.W / 2, y, at + 0.09f, m.Level < 2 ? 0.012f : 0));
        m.Use("track", new(0, Rails.Top, z), Vector3.UnitZ);
        m.Bump(new(-m.W / 2, 0, -z), new(m.W / 2, m.H, at + 0.16f));
        m.Weighs(180, Material.Metal, @fixed: true);
    }, joins: true, min: V(0.8f, 0.5f, 0.9f), max: V(1.4f, 1.3f, 4), @for: ("mine_rails_end", "scifi"));

    static readonly Setting Load = Setting.Choice("load", "Load", new("empty", "Empty"), new("rock", "Plain rock"), new("iron", "Iron, red", 2), new("copper", "Copper, green", 2), new("sulfur", "Sulfur, yellow", 2), new("crystal", "Crystal, blue", 2));

    /// <summary>What an ore looks like: most of it, and the pieces worth digging for.</summary>
    internal static (Finish Dull, Finish Bright) Ore(string name)
    {
        var (dull, bright) = name switch
        {
            "iron" => (V(0.40f, 0.25f, 0.19f), V(0.70f, 0.33f, 0.19f)), "copper" => (V(0.26f, 0.35f, 0.31f), V(0.18f, 0.62f, 0.48f)),
            "sulfur" => (V(0.48f, 0.43f, 0.22f), V(0.95f, 0.80f, 0.18f)), "crystal" => (V(0.27f, 0.29f, 0.40f), V(0.32f, 0.60f, 0.98f)),
            _ => (V(0.43f, 0.40f, 0.38f), V(0.62f, 0.58f, 0.54f)),
        };
        return (new(Bands.Concrete, dull), new(Bands.Concrete, bright));
    }

    public static readonly PropType Cart = Type("scifi_mine_cart", "Ore cart, sci-fi", Category.Mining, V(1, 1.1f, 1.6f), 900, "Its wheels turn and fit the rails: the origin goes on top of them, 12 cm above the floor. Tipped over, it lies on its right side on the floor with the load in front of it.",
        [Setting.Choice("state", "State", new("standing", "On its wheels"), new("tipped", "Tipped over", 2)), Load, Rails.Gauge], m =>
    {
        string load = m.Choice("load");
        m.Weighs(340 * m.W * m.D / 1.6f + (load == "empty" ? 0 : 1100 * m.W * m.D * m.H / 1.76f), Material.Metal);
        if (m.Choice("state") != "tipped")
        {
            Body(m, m.Size, load);
            Maker.Sides(s => m.Anchor(new(0, m.H * 0.24f, s * m.D / 2), Vector3.UnitZ * s));
            m.Bump(new(-m.W / 2, 0, -m.D / 2), new(m.W / 2, m.H, m.D / 2));
            return;
        }
        // Lying down, its height goes to the left and its width upwards.
        float wide = m.H, high = MathF.Min(m.W * 0.62f, wide * 1.15f), x = m.W / 2;
        m.At(Matrix4x4.CreateRotationZ(MathF.PI / 2) * Matrix4x4.CreateTranslation(x, wide / 2, 0), () => Body(m, new(wide, high, m.D), "empty"));
        m.Bump(new(x - high, 0, -m.D / 2), new(x, wide, m.D / 2));
        if (load != "empty") Heap(m, load, new(-x + (m.W - high * 0.72f) / 2, 0, m.D * 0.05f), new((m.W - high * 0.72f) / 2, m.H * 0.40f, m.D * 0.42f), 11, 0, 0);
    }, min: V(0.7f, 0.6f, 0.9f), max: V(2.4f, 1.8f, 3), @for: ("mine_cart", "scifi"));

    internal static void Heap(Maker m, string ore, Vector3 at, Vector3 half, int stones, float square, float full)
    {
        var (dull, bright) = Ore(ore);
        Rocks.Pile(m, at, half, dull.Shade(0.72f), dull, bright, stones, square, full);
    }

    private static void Body(Maker m, Vector3 size, string load)
    {
        float x = size.X / 2, z = size.Z / 2, h = size.Y, wheel = Math.Clamp(h * 0.15f, 0.09f, 0.2f), gauge = MathF.Min(m.Number("gauge"), size.X - 0.14f), low = wheel * 1.9f, axle = z * 0.50f;
        float rim = load == "empty" ? h : h * 0.88f, knee = Geo.Lerp(low, rim, 0.42f), end = z - 0.09f, t = 0.045f, narrow = 0.70f, shorter = 0.84f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), inside = hull.Shade(0.55f);
        foreach (int s in (int[])[1, -1]) m.Hinged(s > 0 ? "wheels_front" : "wheels_back", new(0, wheel, s * axle), Vector3.UnitX, 360, 0, () =>
        {
            if (m.Level < 2) m.Rod(Steel, 0.022f, new(-gauge / 2, wheel, s * axle), new(gauge / 2, wheel, s * axle));
            // The flange that keeps it on the rail is on the inside.
            Maker.Sides(k => m.At(Matrix4x4.CreateRotationZ(k * MathF.PI / 2) * Matrix4x4.CreateTranslation(k * gauge / 2, wheel, s * axle), () => m.Always(() => m.Lathe(Steel.Shade(0.8f),
                m.Level == 2 ? [(wheel, -0.03f), (wheel, 0.03f)] : [(wheel * 0.94f, -0.034f), (wheel, -0.026f), (wheel, 0.020f), (wheel + 0.010f, 0.024f), (wheel + 0.010f, 0.036f)], m.Level == 2 ? 8 : 10, crease: 30, top: true, bottom: true))));
        });
        // The frame: two beams, and a buffer at each end.
        Maker.Sides(s => m.Always(() => m.Box(frame, s * (gauge / 2 - 0.06f), low - 0.085f, -z + 0.06f, s * (gauge / 2 - 0.15f), low, z - 0.06f, 0, Faces.Front | Faces.Back)));
        Maker.Sides(s =>
        {
            m.Always(() => m.Box(frame, -x * 0.66f, low - 0.10f, s * (z - 0.07f), x * 0.66f, low + 0.05f, s * (z - 0.012f), m.Close ? 0.01f : 0));
            if (m.Close) m.Always(() => m.Box(Maker.Rubber, -0.09f, low - 0.07f, s * (z - 0.02f), 0.09f, low + 0.02f, s * z, 0, s > 0 ? Faces.Back : Faces.Front));
        });
        // A hopper that widens up to the knee.
        Vector3 In(Vector3 p) => p.Y < (low + knee) / 2 ? new(p.X * narrow, p.Y, p.Z * shorter) : p;
        m.Always(() => m.Box(hull.Shade(0.86f), -x + 0.03f, low, -end + 0.02f, x - 0.03f, knee + 0.01f, end - 0.02f, 0, Faces.Top, In));
        // Straight walls above it, one piece thick, with a dark rim.
        foreach (int s in (int[])[-1, 1])
        {
            m.Always(() => m.Box(hull, s * (x - 0.012f), knee, -end, s * (x - 0.012f - t), rim - 0.05f, end, 0, Faces.Top));
            m.Always(() => m.Box(hull, -x + 0.012f + t, knee, s * end, x - 0.012f - t, rim - 0.05f, s * (end - t), 0, Faces.Top | Faces.Left | Faces.Right));
            m.Always(() => m.Box(frame, s * x, rim - 0.06f, -end - 0.012f, s * (x - 0.07f), rim, end + 0.012f, 0));
            m.Always(() => m.Box(frame, -x + 0.07f, rim - 0.06f, s * (end + 0.012f), x - 0.07f, rim, s * (end - 0.06f), 0, Faces.Left | Faces.Right));
            if (m.Level == 2) continue;
            // Posts on the corners and a rib between them, down to where the hopper begins.
            foreach (float at in (float[])[-end * 0.90f, 0, end * 0.90f]) m.Always(() => m.Box(frame, s * x, knee - 0.03f, at - 0.045f, s * (x - 0.03f), rim - 0.06f, at + 0.045f, 0, Faces.Top));
            m.Always(() => m.Box(Warning(m), -x * 0.62f, knee + 0.05f, s * (end + 0.010f), x * 0.62f, rim - 0.11f, s * (end - 0.01f), 0, s > 0 ? Faces.Back : Faces.Front));
            if (m.Close) foreach (int k in (int[])[-1, 1]) m.Always(() => m.Box(trim, s * (x - 0.004f), Geo.Lerp(knee, rim, 0.30f), k * end * 0.20f, s * (x - 0.02f), Geo.Lerp(knee, rim, 0.62f), k * end * 0.68f));
        }
        if (load != "empty") { Heap(m, load, new(0, rim - 0.07f, 0), new(x - 0.06f, h - rim + 0.07f, end - 0.06f), 12, 1, 0.35f); return; }
        float ix = x - 0.012f - t, iz = end - t, lx = ix * narrow, lz = iz * shorter, floor = low + 0.03f;
        Vector3[] a = [new(-lx, floor, -lz), new(lx, floor, -lz), new(lx, floor, lz), new(-lx, floor, lz)], b = [new(-ix, knee, -iz), new(ix, knee, -iz), new(ix, knee, iz), new(-ix, knee, iz)];
        m.Face(inside, a[3], a[2], a[1], a[0]);
        for (int i = 0; i < 4; i++) { int k = (i + 1) % 4; m.Face(inside, a[i], a[k], b[k], b[i]); }
        if (m.Choice("state") != "tipped") m.Holds(new(0, floor, 0), lx * 1.8f, lz * 1.8f, h - floor);
    }
}
