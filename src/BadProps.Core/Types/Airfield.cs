using System.Numerics;
using static BadProps.Core.Types.Modern;

namespace BadProps.Core.Types;

/// <summary>What stands around on a small airfield.</summary>
internal static class Airfield
{
    public static readonly PropType Windsock = Type("windsock", "Windsock", Category.Airfield, V(3, 6, 3), 190, "The sock is a node of its own that turns around the mast.", [Setting.Number("wind", "Wind", 0.6f, 0, 1, 0.05f), Lit], m =>
    {
        float h = m.H, r = MathF.Min(0.06f, h * 0.012f) * m.Chunky, reach = MathF.Min(m.W, m.D) * 0.455f, top = h * 0.95f - MathF.Min(m.W, m.D) * 0.06f, wind = m.Number("wind");
        var white = m.Coat("white").Shade(m.Random("sun").Between(0.88f, 1));
        m.Reach = 0.3f;
        m.Lump("foot", 3, () => m.Pillar(Maker.Concrete, 0, 0, 0, MathF.Min(0.22f, h * 0.045f), h * 0.02f, 8));
        m.Lump("mast_lower", 3, () => m.Always(() => m.Pillar(white, 0, h * 0.02f, 0, r * 1.2f, h * 0.48f, 8)));
        m.Lump("mast_upper", 2, () => m.Always(() => m.Pillar(m.Coat("red"), 0, h * 0.50f, 0, r, h * 0.472f, 8, 0.8f)));
        m.Lump("sock", 0.5f, () => m.Hinged("sock", new(0, top, 0), Vector3.UnitY, 360, 0, () => m.Always(() =>
        {
            float ring = MathF.Min(reach * 0.22f, h * 0.95f - top + h * 0.02f), start = r * 1.4f;
            m.Rod(Maker.Steel, r * 0.25f, new(0, top, 0), new(0, top, start + 0.02f));
            // It hangs when there is no wind.
            float drop = Geo.Lerp(1.35f, 0.08f, wind);
            Vector3 way = new(0, -MathF.Sin(drop), MathF.Cos(drop));
            float length = MathF.Min((reach - start) * 1.15f, (reach - start - ring * 1.55f * -way.Y) / way.Z);
            m.At(Matrix4x4.CreateRotationX(MathF.PI / 2 + drop) * Matrix4x4.CreateTranslation(0, top - ring * MathF.Sin(drop) * 0.2f - (1 - way.Z) * ring * 0.4f, start + ring * MathF.Sin(drop)), () =>
            {
                Finish red = new(Bands.Cloth, new(0.85f, 0.32f, 0.12f)), pale = new(Bands.Cloth, new(0.92f, 0.90f, 0.84f));
                int n = m.Level == 2 ? 1 : 4;
                for (int i = 0; i < n; i++)
                {
                    float a = i / (float)n, b = (i + 1f) / n;
                    var f = i % 2 == 0 ? red : pale;
                    float R(float t) => ring * Geo.Lerp(1, 0.55f, t);
                    m.Lathe(f, [(R(a), length * a), (R(b), length * b)], 8, bottom: m.Broken, top: m.Broken || i == n - 1);
                    if (i == 0 && !m.Broken) m.Lathe(f.Shade(0.5f), [(R(0.3f), length * 0.3f), (R(0), 0)], 8);
                }
            });
        })));
        m.Lump("lamp", 0.2f, () => m.Lamp("glow", V(-r * 0.8f, h * 0.972f, -r * 0.8f), V(r * 0.8f, h, r * 0.8f), "red", m.On("lit"), 6));
        m.Weighs(55 * h / 6, Material.Metal, @fixed: true);
        m.Bump(new(-r * 1.4f, 0, -r * 1.4f), new(r * 1.4f, h, r * 1.4f), true);
    }, breaks: true, bend: 0);

    public static readonly PropType RunwayLight = Type("runway_light", "Runway light", Category.Airfield, V(0.25f, 0.35f, 0.25f), 180, "Low, so that wings pass over it.", [Setting.Choice("light", "Light", new("white", "White"), new("green", "Green"), new("red", "Red"), new("blue", "Blue"), new("amber", "Amber", 2)), Lit], m =>
    {
        float h = m.H, r = MathF.Min(m.W, m.D) / 2, k = r * 0.42f;
        string light = m.Choice("light");
        m.Lump("base", 3, () => m.Lathe(m.Coat("yellow"), [(r, 0), (r, h * 0.08f), (r * 0.5f, h * 0.16f)], 10, top: true, bottom: m.Broken));
        m.Lump("stem", 1, () => m.Always(() => m.Pillar(Maker.Steel, 0, h * 0.15f, 0, r * 0.28f, h * 0.38f, 7)));
        m.Lump("head", 2, () =>
        {
            m.Always(() => m.Pillar(m.Coat("yellow"), 0, h * 0.52f, 0, r * 0.7f, h * 0.10f, 9));
            m.Lamp("glow", V(-k, h * 0.62f, -k), V(k, h * 0.90f, k), light, m.On("lit"), 5);
            m.Pillar(m.Coat("yellow"), 0, h * 0.905f, 0, r * 0.64f, h * 0.095f, 9, 0.5f);
        });
        m.Weighs(4, Material.Metal, @fixed: true, hazard: Hazard.Electric);
    }, breaks: true);

    public static readonly PropType Chocks = Type("wheel_chocks", "Wheel chocks", Category.Airfield, V(0.5f, 0.2f, 0.3f), 60, "A pair of them on a rope.", [Setting.Choice("kind", "Kind", new("rubber", "Rubber"), new("yellow", "Yellow, painted"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, deep = m.D * 0.44f;
        var f = m.Choice("kind") == "rubber" ? Maker.Rubber.Shade(1.4f) : m.Coat("yellow");
        // Two wedges with their slopes towards each other.
        foreach (int s in (int[])[-1, 1])
        {
            float turn = m.Random("lie" + s).Around(0.06f);
            m.At(Matrix4x4.CreateRotationY(turn) * Matrix4x4.CreateTranslation(0, 0, s * (z - deep * 0.55f)), () => m.Block(f, new(-x * 0.94f, 0, -deep / 2), new(x * 0.94f, h, deep / 2), 0, Edges.None, Faces.Bottom, 0, p => p.Y < h * 0.5f ? p : p with { Z = p.Z * 0.22f + s * deep * 0.22f }));
        }
        m.Tube(m.Linen.Shade(0.8f), [new(x * 0.5f, h * 0.5f, z * 0.75f), new(x * 0.75f, h * 0.10f, z * 0.2f), new(x * 0.6f, 0.012f, 0), new(x * 0.78f, h * 0.10f, -z * 0.2f), new(x * 0.5f, h * 0.5f, -z * 0.75f)], 0.011f, 4);
        m.Weighs(6, Material.Plastic);
    });

    public static readonly PropType Stairs = Type("boarding_stairs", "Boarding stairs", Category.Airfield, V(1.6f, 3, 4), 880, "On wheels. The top is at the back, and its platform can be stood on.", [Common.Paint(3, "white", "yellow", "blue", "grey")], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, rail = MathF.Min(1, h * 0.33f), deck = h - rail, start = z - 0.12f, end = -z + m.D * 0.24f, t = 0.05f, low = 0.30f;
        var f = m.Painted(Bands.Paint);
        int steps = Math.Max(4, (int)MathF.Round((deck - low) / 0.22f));
        for (int i = 0; i < steps; i++)
        {
            float y = Geo.Lerp(low, deck, (i + 1f) / (steps + 1)), at = Geo.Lerp(start, end, (i + 0.5f) / steps), run = (start - end) / steps;
            m.Always(() => { if (m.Level < 2 || i % 2 == 0) m.Box(Maker.Steel.Shade(0.8f), -x + t * 2, y - 0.03f, at - run * 0.55f, x - t * 2, y, at + run * 0.55f, 0, Faces.Left | Faces.Right); });
        }
        m.Always(() => m.Box(Maker.Steel.Shade(0.8f), -x + t, deck - 0.05f, -z, x - t, deck, end));
        foreach (int s in (int[])[-1, 1])
        {
            float a = s * (x - t);
            m.Always(() => m.Beam(f, new(a, low - 0.05f, start), new(a, deck - 0.05f, end), Vector3.UnitY, t * 1.6f, 0.18f));
            m.Always(() => m.Rod(f, 0.022f, new(a, low + rail * 0.9f, start), new(a, h - 0.022f, end), new(a, h - 0.022f, -z + 0.03f)));
            m.Rod(f, 0.018f, new(a, low + rail * 0.45f, start), new(a, deck + rail * 0.5f, end), new(a, deck + rail * 0.5f, -z + 0.03f));
            foreach (float k in (float[])[0, 0.5f, 1]) { float zz = Geo.Lerp(start, end, k), y = Geo.Lerp(low, deck, k); m.Rod(f, 0.02f, new(a, y, zz), new(a, y + rail * (k == 0 ? 0.9f : k == 1 ? 0.97f : 0.94f), zz)); }
            m.Rod(f, 0.02f, new(a, deck, -z + 0.03f), new(a, h - 0.022f, -z + 0.03f));
            // The frame below.
            m.Always(() => m.Beam(f, new(a, deck - 0.05f, -z + 0.2f), new(a, 0.28f, -z + 0.2f), Vector3.UnitZ, 0.08f, 0.08f));
            m.Always(() => m.Beam(f, new(a, 0.28f, -z + 0.16f), new(a, 0.28f, start), Vector3.UnitY, 0.08f, 0.1f));
            m.Beam(f, new(a, 0.30f, 0), new(a, deck * 0.9f, end - 0.1f), Vector3.UnitX, 0.05f, 0.05f);
            foreach (float at in (float[])[-z + 0.24f, start - 0.24f]) m.Wheel(s * (x - 0.07f), 0.19f, at, 0.19f, 0.12f);
            m.Bump(new(MathF.Min(a - t, a + t), deck, -z), new(MathF.Max(a - t, a + t), h, end));
        }
        m.Box(f, -x + t, 0.24f, -z + 0.16f, x - t, 0.32f, -z + 0.24f, 0, Faces.Left | Faces.Right);
        m.Box(f, -x + t, 0.24f, start - 0.28f, x - t, 0.32f, start - 0.20f, 0, Faces.Left | Faces.Right);
        // Collision in a few broad steps that a player can climb.
        int blocks = 6;
        for (int i = 0; i < blocks; i++) m.Bump(new(-x + t, i == 0 ? 0 : Geo.Lerp(low, deck, i / (float)blocks) - 0.1f, Geo.Lerp(start, end, (i + 1f) / blocks)), new(x - t, Geo.Lerp(low, deck, (i + 0.5f) / blocks), Geo.Lerp(start, end, i / (float)blocks)));
        m.Bump(new(-x + t, deck - 0.1f, -z), new(x - t, deck, end));
        m.Holds(new(0, deck, (-z + end) / 2), m.W * 0.85f, end + z, 2);
        m.Weighs(420 * m.W * h * m.D / 19, Material.Metal);
        Freight.Corners(m, x - t, 0.28f, z * 0.9f);
    }, bend: 0.3f);

    public static readonly PropType PowerUnit = Type("ground_power_unit", "Ground power unit", Category.Airfield, V(1.8f, 1.4f, 3), 810, "A generator on wheels, with a cable for the aircraft and a bar to tow it.", [Common.Paint(3, "yellow", "white", "blue", "grey"), Setting.Switch("label", "Place for a sign", true), Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, wheel = MathF.Min(0.26f, h * 0.2f), low = wheel * 1.3f, front = z - m.D * 0.24f, w = x - 0.12f;
        var f = m.Painted(Bands.Paint);
        m.Box(f.Shade(0.6f), -w, low - 0.1f, -z, w, low, front, 0, Faces.Top);
        m.Box(f, -w, low, -z + 0.02f, w, h, front - 0.02f, 0.05f, Faces.Bottom);
        foreach (int s in (int[])[-1, 1])
        {
            foreach (float at in (float[])[-z + wheel * 1.4f, front - wheel * 1.4f]) m.Wheel(s * (x - 0.09f), wheel, at, wheel, 0.17f);
            float px = s * (w + 0.003f), z0 = -s * (front - 0.35f), dz = s * (front + z) * 0.36f;
            if (s < 0) z0 = -z + 0.35f;
            m.Picture(Maker.Vent, new(px, low + (h - low) * 0.25f, s > 0 ? front - 0.3f : -z + 0.3f), new(0, 0, s > 0 ? -(front + z) * 0.40f : (front + z) * 0.40f), new(0, (h - low) * 0.45f, 0), 0, 1);
        }
        // The panel and the lamp that says it is running.
        m.Box(Maker.Rubber, -w * 0.7f, low + (h - low) * 0.45f, front - 0.02f, w * 0.7f, h - 0.12f, front - 0.005f, 0, Faces.Back);
        if (m.Close) for (int i = 0; i < 3; i++) { float a = (i - 1) * w * 0.4f; m.Lying(false, a, low + (h - low) * 0.72f, front - 0.006f, () => m.Lathe(Maker.Pvc(0.9f, 0.9f, 0.86f), [(0.055f, 0), (0.055f, 0.01f)], 8, top: true)); }
        m.Lamp("glow", V(-0.05f, low + (h - low) * 0.50f, front - 0.006f), V(0.05f, low + (h - low) * 0.56f, front + 0.012f), "green", m.On("lit"), 1.5f);
        m.Always(() => m.Rod(f.Shade(0.7f), 0.035f, new(-w * 0.5f, low - 0.05f, front - 0.05f), new(0, low * 0.8f, z - 0.12f), new(w * 0.5f, low - 0.05f, front - 0.05f)));
        m.Lying(false, 0, low * 0.8f - 0.02f, z - 0.13f, () => m.Lathe(Maker.Steel, [(0.05f, 0), (0.05f, 0.12f)], 7, top: true, bottom: true));
        m.Pillar(Maker.Rust, w * 0.6f, h - 0.02f, -z * 0.6f, 0.05f, 0.018f, 7);
        // The cable hangs over the front in loops.
        for (int i = 0; i < 2; i++) m.Tube(Maker.Rubber, [new(-w * 0.95f + i * 0.08f, h * 0.80f, front - 0.03f), new(-w * 0.9f + i * 0.08f, h * 0.45f, front + 0.05f), new(-w * 0.55f, h * 0.36f - i * 0.05f, front + 0.07f), new(-w * 0.2f - i * 0.08f, h * 0.45f, front + 0.05f), new(-w * 0.15f - i * 0.08f, h * 0.70f, front - 0.01f)], 0.028f, 5);
        if (m.On("label")) m.Blank("label", new(0, (h - low) * 0.18f, 0), new(w + 0.004f, low + (h - low) * 0.76f, front * 0.3f), new(w + 0.004f, low + (h - low) * 0.76f, front * 0.3f - m.D * 0.25f));
        m.Weighs(1100 * m.W * h * m.D / 7.6f, Material.Metal, hazard: Hazard.Explosive);
        Freight.Corners(m, w, h * 0.98f, -z + 0.1f > 0 ? 0 : z * 0.45f);
        m.Anchor(new(0, low * 0.8f, z - 0.08f), Vector3.UnitZ);
        m.Bump(new(-x, 0, -z), new(x, h, front));
        m.Holds(new(0, h, (front - z) / 2), w * 1.7f, (front + z) * 0.9f, 1);
    });

    public static readonly PropType BaggageCart = Type("baggage_cart", "Baggage cart", Category.Airfield, V(1.6f, 1.8f, 3), 990, "With a roof, open on both sides, empty or loaded.", [Common.Paint(3, "blue", "yellow", "white", "grey"), Setting.Choice("load", "Load", new("empty", "Nothing"), new("bags", "Suitcases"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, wheel = MathF.Min(0.2f, h * 0.14f), deck = wheel * 2.2f, front = z - m.D * 0.13f;
        var f = m.Painted(Bands.Paint);
        m.Always(() => m.Box(f.Shade(0.7f), -x, deck - 0.09f, -z, x, deck, front));
        foreach (int s in (int[])[-1, 1])
        {
            foreach (float at in (float[])[-z + wheel * 1.5f, front - wheel * 1.5f]) m.Wheel(s * (x - 0.10f), wheel, at, wheel, 0.12f);
            foreach (float at in (float[])[-z + 0.03f, front - 0.03f]) m.Always(() => m.Box(f, s * x, deck, at - 0.03f, s * (x - 0.05f), h - 0.05f, at + 0.03f, 0, Faces.Top | Faces.Bottom));
        }
        foreach (float at in (float[])[-z + 0.015f, front - 0.015f]) m.Always(() => m.Box(f, -x + 0.05f, deck, at - 0.012f, x - 0.05f, deck + (h - deck) * 0.92f, at + 0.012f, 0, Faces.Left | Faces.Right));
        m.Always(() => m.Box(m.Coat("white"), -x, h - 0.05f, -z, x, h, front));
        m.Always(() => m.Rod(f.Shade(0.7f), 0.03f, new(0, deck - 0.05f, front), new(0, deck * 0.6f, z - 0.04f)));
        if (m.Choice("load") == "bags")
        {
            var random = m.Random("bags");
            string[] colors = ["red", "blue", "black", "brown", "green", "grey"];
            float at = -z + 0.1f, high = (h - deck) * 0.8f;
            for (int i = 0; at < front - 0.3f && i < 7; i++)
            {
                float d = random.Between(0.30f, 0.42f) * m.D / 3, tall = high * random.Between(0.5f, 0.9f), w = x * random.Between(0.62f, 0.85f), off = random.Around(x * 0.1f);
                var bag = random.Next() < 0.6f ? m.Molded(colors[(int)(random.Next() * 5.99f)]) : new Finish(Bands.Leather, new(0.85f, 0.75f, 0.65f));
                if (at + d > front - 0.05f) break;
                m.Block(bag, new(off - w, deck, at), new(off + w, deck + tall, at + d - 0.02f), 0.03f, Edges.AlongZ, Faces.Bottom);
                if (m.Close) m.Tube(Maker.Rubber, [new(off - 0.09f, deck + tall - 0.005f, at + d / 2), new(off - 0.07f, deck + tall + 0.03f, at + d / 2), new(off + 0.07f, deck + tall + 0.03f, at + d / 2), new(off + 0.09f, deck + tall - 0.005f, at + d / 2)], 0.01f, 3);
                at += d;
            }
        }
        else m.Holds(new(0, deck, (front - z) / 2), m.W * 0.9f, (front + z) * 0.9f, h - deck - 0.05f);
        m.Weighs(260 + (m.Choice("load") == "bags" ? 160 : 0), Material.Metal);
        m.Anchor(new(0, deck * 0.6f, z - 0.04f), Vector3.UnitZ);
        Freight.Corners(m, x, deck, z * 0.8f);
        m.Bump(new(-x, 0, -z), new(x, deck, front));
        m.Bump(new(-x, h - 0.05f, -z), new(x, h, front));
        m.Bump(new(-x, deck, -z), new(x, h, -z + 0.06f));
        m.Bump(new(-x, deck, front - 0.06f), new(x, h, front));
    });

    public static readonly PropType FuelTank = Type("fuel_tank", "Fuel tank", Category.Airfield, V(2.5f, 2.8f, 6), 420, "Lying on feet, with a hose at the front, or standing.", [Setting.Choice("kind", "Kind", new("lying", "Lying"), new("standing", "Standing", 2)), Common.Paint(3, "white", "grey", "green", "yellow"), Setting.Switch("label", "Place for a sign", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish f = m.Painted(Bands.Paint), steel = m.Coat("grey");
        float liters;
        if (m.Choice("kind") == "standing")
        {
            float r = MathF.Min(x, z) - 0.02f, wall = h * 0.86f, lz = MathF.Min(r + 0.16f, z);
            m.Lathe(f, [(r, 0), (r, wall * 0.33f), (r * 1.008f, wall * 0.335f), (r, wall * 0.34f), (r, wall * 0.66f), (r * 1.008f, wall * 0.665f), (r, wall * 0.67f), (r, wall)], 18, true, crease: 60);
            m.Always(() => m.Lathe(f, [(r, wall), (r * 0.3f, h * 0.96f), (0, h * 0.965f)], 18, heap: true));
            m.Pillar(steel, 0, h * 0.95f, 0, r * 0.14f, h * 0.05f, 8);
            if (lz > r + 0.05f) Ladder(m, steel, 0, r, lz, 0, wall);
            m.Lying(false, r * 0.45f, 0.25f, r * 0.85f, () => m.Lathe(Maker.Rust, [(0.09f, 0), (0.09f, r * 0.12f)], 8, top: true));
            if (m.On("label")) { float w = r * 0.7f, a = 0.5f; m.Blank("label", new(0, w * 0.5f, 0), Around(-a - 0.45f), Around(-a - 0.22f), Around(-a), Around(-a + 0.22f)); Vector3 Around(float t) => new(MathF.Sin(t) * (r + 0.02f), h * 0.45f, MathF.Cos(t) * (r + 0.02f)); }
            liters = MathF.PI * r * r * wall * 1000;
            m.Bump(new(-r, 0, -r), new(r, wall, r), true);
        }
        else
        {
            float foot = h * 0.18f, r = MathF.Min(x, (h * 0.95f - foot) / 2), y = foot + r, end = z - 0.35f;
            m.Lying(false, 0, y, 0, () => m.Lathe(f, [(0, -end), (r * 0.6f, -end + r * 0.06f), (r * 0.92f, -end + r * 0.2f), (r, -end + r * 0.38f), (r, end - r * 0.38f), (r * 0.92f, end - r * 0.2f), (r * 0.6f, end - r * 0.06f), (0, end)], 16, true, crease: 30));
            foreach (float k in (float[])[-0.6f, 0.6f])
            {
                m.Always(() => m.Block(Maker.Concrete, new(-r * 0.75f, 0, k * end - 0.14f), new(r * 0.75f, foot + r * 0.36f, k * end + 0.14f), 0, Edges.None, Faces.Bottom | Faces.Top));
                if (m.Level < 2) m.Lying(false, 0, y, k * end - 0.05f, () => m.Lathe(steel, [(r * 1.012f, 0), (r * 1.012f, 0.10f)], 16));
            }
            m.Pillar(steel, 0, y + r * 0.97f, 0, r * 0.2f, h - y - r * 0.97f, 8);
            // The pump at the front, with a hose in loops.
            m.Box(m.Coat("red"), -0.22f, foot * 0.4f, end - 0.02f, 0.22f, y * 0.9f, z - 0.1f, 0.02f);
            m.Box(steel, -0.18f, 0, end + 0.05f, 0.18f, foot * 0.4f, z - 0.15f, 0, Faces.Top | Faces.Bottom);
            for (int i = 0; i < 2; i++) m.Tube(Maker.Rubber, [new(0.23f, y * 0.8f, z - 0.22f), new(0.40f + i * 0.08f, y * 0.45f, z - 0.20f), new(0.41f + i * 0.08f, 0.22f + i * 0.08f, z - 0.19f), new(0.34f + i * 0.04f, 0.12f + i * 0.08f, z - 0.18f), new(0.27f, 0.22f + i * 0.08f, z - 0.17f), new(0.27f, y * 0.45f, z - 0.16f), new(0.23f, y * 0.75f, z - 0.15f)], 0.024f, 5);
            if (m.On("label")) { float w = MathF.Min(1.2f, m.D * 0.25f), t = w * 0.5f, a = t / r / 2; Vector3 low = new(MathF.Cos(a) * r + 0.012f, y - MathF.Sin(a) * r, w / 2); m.Blank("label", new(0.0f, t, 0), low with { X = r + 0.012f }, new(r + 0.012f, low.Y, -w / 2)); }
            liters = MathF.PI * r * r * end * 2 * 900;
            m.Bump(new(-r, 0, -end), new(r, h * 0.95f, end));
            m.Bump(new(-0.22f, 0, end), new(0.22f, y * 0.9f, z - 0.1f));
            foreach (int s in (int[])[-1, 1]) m.Anchor(new(0, y + r, s * end * 0.6f), Vector3.UnitY);
        }
        m.Weighs(liters * 0.08f + liters * 0.6f * 0.75f, Material.Metal, @fixed: true, hazard: Hazard.Explosive);
        m.Holds(new(0, h * 0.95f, 0), 0.5f, 0.5f, 1);
    }, max: V(3.5f, 5, 8));

    public static readonly PropType Radar = Type("radar_dish", "Radar", Category.Airfield, V(4, 5, 2), 700, "Its antenna turns around the mast.", [Common.Paint(2, "white", "grey", "olive"), Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, base_ = MathF.Min(x, z) * 0.62f, neck = base_ * 0.42f, mast = h * 0.55f, t = h * 0.012f, tall = h * 0.30f, mid = h * 0.80f;
        Finish f = m.Painted(Bands.Paint), steel = Maker.Steel.Shade(0.85f);
        m.Lump("foot", 3, () => m.Box(Maker.Concrete, -base_ - 0.1f, 0, -base_ - 0.1f, base_ + 0.1f, h * 0.03f, base_ + 0.1f));
        m.Lump("mast", 3, () => m.Always(() =>
        {
            for (int i = 0; i < 4; i++)
            {
                var (a, b) = (Corner(i, base_, h * 0.03f), Corner(i, neck, mast));
                m.Beam(steel, a, b, Vector3.UnitY, t * 2, t * 2);
                if (m.Level == 2) continue;
                var (c, d) = (Corner(i + 1, base_, h * 0.03f), Corner(i + 1, neck, mast));
                for (int k = 0; k < 2; k++) m.Rod(steel, t * 0.6f, Vector3.Lerp(a, b, k * 0.5f), Vector3.Lerp(c, d, k * 0.5f + 0.5f));
            }
            m.Box(f, -neck * 1.5f, mast, -neck * 1.5f, neck * 1.5f, mast + h * 0.02f, neck * 1.5f);
        }));
        m.Lump("motor", 2, () => m.Pillar(f, 0, mast + h * 0.02f, 0, neck * 0.9f, h * 0.07f, 10, 0.8f));
        m.Lump("antenna", 2, () => m.Hinged("antenna", new(0, mast + h * 0.09f, 0), Vector3.UnitY, 360, 0, () => m.Always(() =>
        {
            float reach = MathF.Min(x, 99) * 0.985f, deep = MathF.Min(z * 0.55f, reach * 0.3f);
            m.Pillar(f, 0, mast + h * 0.09f, 0, neck * 0.5f, h * 0.10f, 8);
            // A curved net of bars, wide and low. It must not leave its place while it stands still.
            int n = m.Close || m.Broken ? 6 : 3, rows = m.Close || m.Broken ? 5 : 2;
            Vector3 At(float u, float v) => new(u * reach, mid + v * tall / 2, -deep * 0.4f + deep * 0.9f * u * u + deep * 0.35f * v * v);
            if (m.Broken) { m.Sheet(f, n, 3, new(reach * 2, tall), (u, v) => At(u * 2 - 1, v * 2 - 1)); m.Sheet(f, n, 3, new(reach * 2, tall), (u, v) => At(1 - u * 2, v * 2 - 1)); }
            else { m.Sheet(f, n, 2, new(reach * 2, tall), (u, v) => At(u * 2 - 1, v * 2 - 1)); m.Sheet(f.Shade(0.8f), n, 2, new(reach * 2, tall), (u, v) => At(1 - u * 2, v * 2 - 1) - V(0, 0, 0.03f)); }
            if (m.Level < 2) for (int i = 0; i < rows; i++) { float v = rows == 1 ? 0 : i * 2f / (rows - 1) - 1; m.Bar(steel, [.. Enumerable.Range(0, n + 1).Select(k => (At(k * 2f / n - 1, v) - V(0, 0, 0.05f), t * 1.6f))], Vector3.UnitY, 0.03f); }
            m.Rod(steel, t, new(0, mast + h * 0.18f, 0), new(0, mid - tall * 0.2f, deep * 0.9f), new(0, mid, z * 0.86f));
            m.Box(m.Coat("grey"), -t * 5, mid - t * 2.5f, z * 0.84f, t * 5, mid + t * 2.5f, z * 0.96f);
        })));
        m.Lump("lamp", 0.2f, () => m.Lamp("glow", V(-t, h * 0.965f, -deepLamp(z) - t), V(t, h, -deepLamp(z) + t), "red", m.On("lit"), 8));
        m.Lump("lamp_post", 0.2f, () => m.Rod(steel, t * 0.5f, new(0, mast + h * 0.02f, -deepLamp(z)), new(0, h * 0.966f, -deepLamp(z))));
        m.Weighs(700 * h / 5, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-base_, 0, -base_), new(base_, mast + h * 0.1f, base_));
        m.Bump(new(-x, mid - tall / 2, -z * 0.3f), new(x, mid + tall / 2, z * 0.4f));

        static float deepLamp(float z) => z * 0.80f;
        static Vector3 Corner(int i, float r, float y) => (i % 4) switch { 0 => new(-r, y, -r), 1 => new(r, y, -r), 2 => new(r, y, r), _ => new(-r, y, r) };
    }, breaks: true, bend: 0.35f);

    public static readonly PropType Trolley = Type("tool_trolley", "Tool trolley", Category.Airfield, V(0.8f, 1, 0.5f), 980, "Four drawers on wheels, each with room inside.", [Common.Paint(3, "red", "blue", "black", "grey"), Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, w = x - 0.04f, wheel = MathF.Min(0.06f, h * 0.07f), low = wheel * 2.3f, top = h * 0.93f, t = 0.015f, front = z - 0.03f;
        Finish f = m.Painted(Bands.Paint), dark = Maker.Rubber.Shade(1.5f);
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Wheel(s * (w - 0.05f), wheel, k * (front - 0.07f), wheel, 0.035f);
        m.Shell(f, f.Shade(0.4f), V(-w, low, -z), V(w, top, front), t);
        m.Box(dark, -x + 0.02f, top, -z, x - 0.02f, h, z, 0.012f, Faces.Bottom);
        m.Tube(Maker.Steel, [new(w, top - 0.12f, -z * 0.7f), new(x - 0.012f, top - 0.12f, -z * 0.6f), new(x - 0.012f, top - 0.12f, z * 0.5f), new(w, top - 0.12f, z * 0.6f)], 0.011f, 5);
        float y = low + t, all = top - t - y;
        float[] parts = [0.36f, 0.26f, 0.19f, 0.19f];
        for (int i = 0; i < 4; i++)
        {
            float a = y, b = y + all * parts[i];
            float open = m.Number("open") * (i % 2 == 0 ? 1 : 0.55f);
            m.Sliding("drawer_" + (i + 1), new(0, (a + b) / 2, front), Vector3.UnitZ, (z + front) * 0.7f, open, () =>
            {
                m.Always(() => m.Box(f, -w + t, a + 0.003f, front - 0.012f, w - t, b - 0.003f, front + 0.008f));
                if (m.Close) m.Box(Maker.Steel, -w * 0.8f, b - 0.022f, front + 0.007f, w * 0.8f, b - 0.010f, front + 0.024f, 0, Faces.Back);
                // The tray behind it.
                if (m.Level < 2) m.Tray(f.Shade(0.7f), V(-w + t * 1.5f, a + 0.006f, -z + t * 1.5f), V(w - t * 1.5f, b - 0.02f, front - 0.012f), 0.004f);
            });
            y = b;
        }
        m.Weighs(65 * m.W * h * m.D / 0.4f, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Use("open", new(0, h * 0.6f, z), Vector3.UnitZ);
        m.Holds(new(0, h, 0), m.W * 0.85f, m.D * 0.85f, 0.6f);
    });

    public static readonly PropType EngineStand = Type("engine_stand", "Engine on a stand", Category.Airfield, V(1, 1.3f, 1.2f), 900, "The engine of an aircraft, with its cylinders in a star, or that of a car.", [Setting.Choice("engine", "Engine", new("radial", "Aircraft"), new("car", "Car")), Common.Paint(3, "blue", "red", "yellow", "grey")], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.07f;
        Finish f = m.Painted(Bands.Paint), iron = m.Coat("grey").Shade(0.8f), steel = Maker.Steel;
        foreach (int s in (int[])[-1, 1])
        {
            m.Always(() => m.Box(f, s * (x - 0.02f), 0.09f, -z, s * (x - 0.02f - t), 0.09f + t, z));
            foreach (int k in (int[])[-1, 1]) m.Wheel(s * (x - 0.055f), 0.05f, k * (z - 0.06f), 0.05f, 0.04f);
        }
        m.Always(() => m.Box(f, -x + 0.02f + t, 0.09f, -z * 0.72f, x - 0.02f - t, 0.09f + t, -z * 0.72f + t, 0, Faces.Left | Faces.Right));
        float y = h * 0.62f;
        m.Always(() => m.Box(f, -t / 2, 0.09f + t, -z * 0.72f, t / 2, y + 0.05f, -z * 0.72f + t, 0, Faces.Bottom));
        m.Beam(f, new(0, h * 0.4f, -z * 0.62f), new(0, 0.12f + t, -z * 0.05f), Vector3.UnitX, t * 0.7f, t * 0.7f);
        m.Always(() => m.Box(f, -t / 2, 0.09f, -z * 0.72f, t / 2, 0.09f + t * 0.8f, z * 0.1f, 0, Faces.Back));
        if (m.Choice("engine") == "radial")
        {
            float r = MathF.Min(x, h - y) * 0.98f;
            m.Lying(false, 0, y, -z * 0.60f, () => m.Lathe(iron, [(r * 0.40f, 0), (r * 0.44f, z * 0.25f), (r * 0.44f, z * 0.8f), (r * 0.30f, z * 1.05f), (r * 0.10f, z * 1.15f), (r * 0.08f, z * 1.45f)], 10, top: true, bottom: true));
            for (int i = 0; i < 7; i++) m.At(Matrix4x4.CreateRotationZ(i * MathF.Tau / 7) * Matrix4x4.CreateTranslation(0, y, -z * 0.02f), () =>
            {
                m.Always(() => m.Lathe(steel.Shade(0.7f), [(r * 0.17f, r * 0.38f), (r * 0.17f, r * 0.78f)], 7));
                if (m.Level < 2) m.Box(iron, -r * 0.16f, r * 0.78f, -r * 0.17f, r * 0.16f, r * 0.97f, r * 0.17f, 0, Faces.Bottom);
                if (m.Close) m.Rod(steel, r * 0.025f, new(r * 0.10f, r * 0.32f, r * 0.19f), new(r * 0.10f, r * 0.84f, r * 0.19f));
            });
        }
        else
        {
            float a = x * 0.42f, b = h - 0.02f;
            m.Box(iron, -a, y - h * 0.16f, -z * 0.55f, a, y + h * 0.12f, z * 0.75f, 0.03f);
            m.Box(steel.Shade(0.7f), -a * 0.7f, y - h * 0.24f, -z * 0.45f, a * 0.7f, y - h * 0.16f, z * 0.6f, 0, Faces.Top);
            m.Box(f, -a * 0.62f, y + h * 0.12f, -z * 0.5f, a * 0.62f, b - h * 0.08f, z * 0.7f, 0.03f, Faces.Bottom);
            m.Pillar(Maker.Rubber, 0, b - h * 0.08f, 0, x * 0.32f, h * 0.08f, 11);
            foreach (var (px, py, pr) in ((float, float, float)[])[(0, -0.08f, 0.10f), (-0.25f, 0.06f, 0.06f), (0.25f, 0.05f, 0.06f)]) m.Lying(false, px * x, y + py * h, z * 0.74f, () => m.Lathe(steel, [(pr * h, 0), (pr * h, z * 0.12f)], 9, top: true));
            for (int i = 0; i < 4; i++) m.Rod(Maker.Rust, 0.025f, new(-a, y + h * 0.07f, z * (0.5f - i * 0.28f)), new(-a * 1.5f, y + h * 0.02f, z * (0.5f - i * 0.28f)), new(-a * 1.5f, y - h * 0.10f, z * (0.3f - i * 0.2f)));
        }
        m.Weighs(290, Material.Metal);
        m.Anchor(new(0, m.Choice("engine") == "radial" ? y + MathF.Min(x, h - y) * 0.9f : h * 0.96f, 0), Vector3.UnitY);
        m.Bump(new(-x, 0, -z), new(x, 0.18f, z));
        m.Bump(new(-x * 0.7f, 0.18f, -z * 0.75f), new(x * 0.7f, h, z * 0.7f));
    });

    /// <summary>A ladder that stands in front of a wall, with rungs along X.</summary>
    internal static void Ladder(Maker m, Finish f, float x, float wall, float z, float y0, float y1)
    {
        float half = 0.2f, at = z - 0.03f;
        foreach (int s in (int[])[-1, 1]) m.Rod(f, 0.02f, new(x + s * half, y0 + 0.02f, at), new(x + s * half, y1, at), new(x + s * half, y1, wall - 0.05f));
        if (m.Level < 2) for (float y = y0 + 0.3f; y < y1; y += m.Close ? 0.3f : 0.6f) m.Tube(f, [new(x - half, y, at), new(x + half, y, at)], 0.014f, 3);
    }
}
