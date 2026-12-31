using System.Numerics;
using static BadProps.Core.Types.Modern;

namespace BadProps.Core.Types;

/// <summary>A harbour of today.</summary>
internal static class Quay
{
    public static readonly PropType Bollard = Type("bollard", "Bollard", Category.Harbour, V(0.4f, 0.5f, 0.4f), 380, "Cast iron, for the ropes of ships.", [Setting.Choice("shape", "Shape", new("head", "Round head"), new("double", "Two posts"), new("horn", "With horns")), Common.Paint(2, "black", "yellow", "white", "grey")], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, r = MathF.Min(x, z);
        var f = m.Painted(Bands.Paint);
        string shape = m.Choice("shape");
        if (shape == "double")
        {
            m.Box(f, -x, 0, -z, x, h * 0.12f, z, 0.015f, Faces.Bottom);
            float p = MathF.Min(x * 0.38f, z * 0.8f);
            foreach (int s in (int[])[-1, 1]) m.At(s * (x - p * 1.15f), 0, 0, () => m.Lathe(f, [(p * 0.8f, h * 0.12f), (p * 0.8f, h * 0.84f), (p, h * 0.88f), (p, h * 0.97f), (p * 0.8f, h)], 10, crease: 50, top: true));
        }
        else
        {
            m.Lathe(f, [(r, 0), (r, h * 0.08f), (r * 0.62f, h * 0.16f), (r * 0.52f, h * 0.55f), (r * 0.86f, h * 0.74f), (r * 0.88f, h * 0.84f), (r * 0.5f, h * 0.98f), (0, h)], 14, crease: 45);
            if (shape == "horn") m.Always(() => m.Lying(true, 0, h * 0.62f, 0, () => m.Lathe(f, [(r * 0.10f, -x), (r * 0.16f, -x * 0.95f), (r * 0.13f, 0), (r * 0.16f, x * 0.95f), (r * 0.10f, x)], 7, top: true, bottom: true)));
            if (m.Close) for (int i = 0; i < 6; i++) { float a = i * MathF.Tau / 6; m.Pillar(Maker.Rust, MathF.Sin(a) * r * 0.82f, h * 0.075f, MathF.Cos(a) * r * 0.82f, r * 0.07f, h * 0.05f, 5); }
        }
        m.Weighs(300 * m.W * h * m.D / 0.08f, Material.Metal, @fixed: true);
        foreach (int s in (int[])[-1, 1]) { m.Anchor(new(0, h * 0.5f, s * r * 0.5f), new(0, 0.1f, s)); m.Anchor(new(s * r * 0.5f, h * 0.5f, 0), new(s, 0.1f, 0)); }
        m.Bump(new(-x, 0, -z), new(x, h, z), shape != "double");
    });

    public static readonly PropType Cleat = Type("dock_cleat", "Cleat", Category.Harbour, V(0.4f, 0.15f, 0.12f), 130, "For small boats.", [Setting.Choice("metal", "Metal", new("steel", "Galvanised"), new("iron", "Rusty iron"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        var f = m.Choice("metal") == "steel" ? Maker.Steel : Maker.Rust;
        m.Box(f, -x * 0.62f, 0, -z, x * 0.62f, h * 0.14f, z, 0.006f, Faces.Bottom);
        foreach (int s in (int[])[-1, 1]) m.Always(() => m.Box(f, s * x * 0.42f, h * 0.14f, -z * 0.4f, s * x * 0.20f, h * 0.7f, z * 0.4f, 0, Faces.Bottom | Faces.Top));
        m.Bar(f, [(new(-x, h * 0.90f, 0), z * 0.5f), (new(-x * 0.45f, h * 0.80f, 0), z), (new(x * 0.45f, h * 0.80f, 0), z), (new(x, h * 0.90f, 0), z * 0.5f)], Vector3.UnitZ, h * 0.19f);
        if (m.Close) foreach (int s in (int[])[-1, 1]) m.Pillar(Maker.Rust, s * x * 0.52f, h * 0.13f, z * 0.6f, z * 0.2f, h * 0.06f, 5);
        m.Weighs(3 * m.W / 0.4f, Material.Metal, @fixed: true);
        m.Anchor(new(0, h * 0.5f, 0), new(0, 0.2f, 1));
    });

    public static readonly PropType Fender = Type("tyre_fender", "Tyre fender", Category.Harbour, V(0.9f, 0.9f, 0.3f), 340, "An old tyre that hangs on chains from the edge of a quay. The origin is on the wall.", [Setting.Choice("chains", "Chains", new("two", "Two"), new("one", "One"))], m =>
    {
        float h = m.H, r = MathF.Min(m.W / 2, h * 0.40f), low = -h / 2 + r, deep = MathF.Min(m.D * 0.85f, r * 0.7f);
        m.Lying(false, 0, low, 0.012f, () => Tyre(m, r, deep));
        foreach (float a in m.Choice("chains") == "two" ? (float[])[-0.45f, 0.45f] : [0])
        {
            float x = a * r, top = low + MathF.Sqrt(r * r - x * x) * 0.6f;
            m.Tube(Maker.Rust, [new(x, h / 2 - 0.03f, 0.03f), new(x, top + r * 0.42f, 0.04f), new(x, top + r * 0.28f, deep + 0.02f), new(x, top - r * 0.1f, deep * 0.7f), new(x, top + r * 0.1f, 0.03f)], 0.014f, 4);
            m.Box(Maker.Rust, x - 0.05f, h / 2 - 0.1f, 0, x + 0.05f, h / 2, 0.02f, 0, Faces.Back);
        }
        m.Weighs(28 * r * r / 0.13f, Material.Plastic, @fixed: true);
        m.Bump(new(-r, -h / 2, 0), new(r, low + r, deep));
    }, mounts: [Mount.Wall]);

    public static readonly PropType LifeRing = Type("life_ring_post", "Life ring", Category.Harbour, V(0.8f, 1.6f, 0.3f), 290, "On its stand, with a rope.", [Common.Paint(2, "red", "orange"), Setting.Switch("ring", "The ring is there", true)], m =>
    {
        float h = m.H, r = MathF.Min(m.W / 2, h * 0.26f), y = h - r, z = m.D / 2, deep = MathF.Min(0.1f, z - 0.065f);
        var white = m.Coat("white");
        m.Lump("post", 2, () => m.Always(() => m.Box(white, -0.035f, 0, -0.035f, 0.035f, h * 0.99f, 0.035f, 0, Faces.Bottom)));
        m.Lump("board", 1.5f, () => m.Box(white, -r * 0.9f, y - r * 0.9f, 0.035f, r * 0.9f, y + r * 0.9f, 0.055f));
        m.Lump("roof", 0.6f, () => m.Box(m.Painted(Bands.Paint), -r, h - 0.03f, -z * 0.4f, r, h, z));
        if (m.On("ring") || m.Broken) m.Lump("ring", 1, () => m.Loose("ring", new(0, y - 0.02f, 0.055f), () => m.Always(() =>
        {
            m.Lying(false, 0, y - 0.03f, 0.056f, () => m.Ring(m.Molded(m.Choice("color")), r * 0.50f, r * 0.88f, deep));
            if (m.Close) for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationZ(MathF.PI / 4 + i * MathF.PI / 2) * Matrix4x4.CreateTranslation(0, y - 0.03f, 0.056f), () => m.Box(m.Molded("white"), r * 0.485f, -r * 0.12f, 0.001f, r * 0.895f, r * 0.12f, deep + 0.004f, 0, Faces.Back));
        })));
        if (!m.Broken) m.Tube(m.Linen, [new(r * 0.55f, y + r * 0.5f, 0.08f), new(r * 0.75f, y - r * 0.9f, 0.09f), new(r * 0.3f, y - r * 1.5f, 0.06f), new(0.03f, y - r * 1.2f, 0.045f)], 0.008f, 3);
        m.Weighs(22, Material.Wood, @fixed: true);
        m.Bump(new(-0.05f, 0, -0.05f), new(0.05f, h, 0.05f));
        m.Bump(new(-r, y - r, 0), new(r, h, z));
    }, breaks: true);

    public static readonly PropType Buoy = Type("buoy", "Buoy", Category.Harbour, V(1.8f, 3.5f, 1.8f), 320, "A channel buoy with a lamp, or a small one for nets in a place lower than 1 m.", [Setting.Choice("kind", "Kind", new("channel", "Channel buoy"), new("net", "Net buoy", 2)), Common.Paint(4, "red", "green", "yellow", "orange"), Lit], m =>
    {
        float h = m.H, r = MathF.Min(m.W, m.D) / 2;
        var f = m.Painted(Bands.Paint);
        if (m.IsOpen("kind") ? h < 1 : m.Choice("kind") == "net")
        {
            r = MathF.Min(r, h * 0.45f);
            m.Lathe(m.Painted(Bands.Plastic), [(0, 0), (r * 0.55f, h * 0.06f), (r * 0.95f, h * 0.25f), (r, h * 0.42f), (r * 0.8f, h * 0.65f), (r * 0.4f, h * 0.80f), (r * 0.2f, h * 0.84f)], 12, top: true);
            m.Lying(false, 0, h * 0.90f, -r * 0.09f, () => m.Ring(Maker.Rubber, h * 0.04f, h * 0.095f, r * 0.18f, 8));
            m.Weighs(40 * r * r * h, Material.Plastic, floats: true);
            m.Anchor(new(0, h * 0.93f, 0), Vector3.UnitY);
            return;
        }
        float deck = h * 0.32f, top = h * 0.86f, foot = r * 0.62f, neck = r * 0.24f;
        m.Lathe(f, [(r * 0.72f, 0), (r, h * 0.06f), (r, h * 0.22f), (r * 0.86f, deck)], 14, crease: 40, top: true);
        m.Always(() => { for (int i = 0; i < 4; i++) { var (a, b) = Leg(i); m.Rod(f, r * 0.045f, a, b); } });
        for (int k = 1; k <= 2; k++) for (int i = 0; i < 4; i++) { float t = k * 0.4f; m.Rod(f, r * 0.032f, Vector3.Lerp(Leg(i).Low, Leg(i).High, t), Vector3.Lerp(Leg(i + 1).Low, Leg(i + 1).High, t)); }
        m.Always(() => m.Pillar(f, 0, top, 0, neck * 1.35f, h * 0.02f, 8));
        // A radar reflector.
        if (m.Level < 2) { float s = neck * 0.8f, y = h * 0.74f; m.Box(Maker.Steel, -s, y, -0.006f, s, y + s * 1.6f, 0.006f); m.Box(Maker.Steel, -0.006f, y, -s, 0.006f, y + s * 1.6f, s); }
        string light = m.Choice("color") switch { "green" => "green", "red" => "red", _ => "amber" };
        m.Lamp("glow", V(-neck * 0.55f, h * 0.88f, -neck * 0.55f), V(neck * 0.55f, h * 0.975f, neck * 0.55f), light, m.On("lit"), h * 3);
        m.Box(Maker.Rubber, -neck * 0.7f, h * 0.978f, -neck * 0.7f, neck * 0.7f, h, neck * 0.7f);
        m.Weighs(650 * r * r * h / 2.8f, Material.Metal, floats: true);
        foreach (int s in (int[])[-1, 1]) m.Anchor(new(s * r * 0.7f, deck, 0), new(s * 0.4f, 1, 0));
        m.Bump(new(-r, 0, -r), new(r, deck, r), true);
        m.Bump(new(-foot, deck, -foot), new(foot, h, foot));

        (Vector3 Low, Vector3 High) Leg(int i) { float a = i * MathF.PI / 2 + MathF.PI / 4; Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a)); return (way * foot + V(0, deck - 0.01f, 0), way * neck + V(0, top + 0.01f, 0)); }
    }, min: V(0.2f, 0.3f, 0.2f), bend: 0.5f, aliases: ["net_buoy"]);

    public static readonly PropType FuelPump = Type("fuel_pump_marine", "Fuel pump", Category.Harbour, V(0.8f, 1.6f, 0.5f), 280, "For boats, at the end of a jetty.", [Common.Paint(4, "red", "blue", "white", "green"), Setting.Switch("label", "Place for a sign", true), Lit], m =>
    {
        float x = m.W / 2 - 0.08f, z = m.D / 2, h = m.H, bz = z * 0.86f;
        Finish f = m.Painted(Bands.Paint), white = m.Coat("white");
        m.Lump("plinth", 3, () => m.Box(Maker.Concrete, -x - 0.05f, 0, -z, x + 0.05f, h * 0.08f, z, 0.015f, Faces.Bottom));
        m.Lump("body", 4, () => { m.Box(f, -x, h * 0.08f, -bz, x, h * 0.62f, bz, 0.02f, Faces.Bottom); m.Front(Maker.Vent, -x * 0.7f, h * 0.14f, x * 0.7f, h * 0.24f, bz + 0.002f); });
        m.Lump("head", 2, () =>
        {
            m.Box(white, -x, h * 0.62f, -bz, x, h * 0.86f, bz, 0.02f);
            m.Box(Maker.DarkGlass, -x * 0.75f, h * 0.67f, bz, x * 0.75f, h * 0.82f, bz + 0.012f, 0, Faces.Back);
        });
        m.Lump("top", 1, () => m.Box(f, -x, h * 0.86f, -bz * 0.6f, x, h, bz * 0.6f, 0.02f));
        if (m.On("lit")) m.Glowing("glow", new(0, h * 0.75f, bz), () => m.Front(new(Bands.Signal, new(0.8f)), -x * 0.72f, h * 0.68f, x * 0.72f, h * 0.81f, bz + 0.014f, 0.85f, 0.95f));
        m.Lump("hose", 0.5f, () =>
        {
            m.Box(Maker.Rubber, x, h * 0.50f, -0.04f, x + 0.05f, h * 0.68f, 0.04f);
            m.Tube(Maker.Rubber, [new(x + 0.03f, h * 0.51f, 0), new(x + 0.05f, h * 0.24f, 0.03f), new(x + 0.05f, h * 0.17f, bz * 0.35f), new(x + 0.05f, h * 0.24f, bz * 0.62f), new(x + 0.03f, h * 0.40f, bz * 0.66f)], 0.017f, 5, ends: true);
        });
        if (m.On("label")) m.Blank("label", new(0, h * 0.11f, 0), new(-x * 0.85f, h * 0.875f, bz * 0.6f + 0.002f), new(x * 0.85f, h * 0.875f, bz * 0.6f + 0.002f));
        m.Weighs(180 * m.W * h * m.D / 0.64f, Material.Metal, @fixed: true, hazard: Hazard.Explosive);
        m.Use("open", new(0, h * 0.55f, z), Vector3.UnitZ);
        m.Bump(new(-x - 0.05f, 0, -z), new(x + 0.05f, h, z));
    }, breaks: true);

    public static readonly PropType Crane = Type("quay_crane", "Quay crane", Category.Harbour, V(1.2f, 4, 3.5f), 410, "A small crane that turns by hand or with a motor. Its hook is a node of its own below the boom.", [Common.Paint(3, "yellow", "red", "blue", "grey"), Setting.Choice("drive", "Drive", new("motor", "Motor"), new("hand", "By hand"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, at = -z + x * 0.9f, t = MathF.Min(h * 0.035f, m.W * 0.10f), tip = z - 0.06f;
        var f = m.Painted(Bands.Paint);
        m.Box(Maker.Concrete, -x * 0.9f, 0, -z, x * 0.9f, h * 0.05f, at + x * 0.9f, 0.02f, Faces.Bottom);
        m.Pillar(f, 0, h * 0.05f, at, t * 2.6f, h * 0.05f, 10);
        m.Hinged("crane", new(0, h * 0.10f, at), Vector3.UnitY, 360, 0, () => m.Always(() =>
        {
            m.Pillar(f, 0, h * 0.10f, at, t * 1.5f, h * 0.76f, 9);
            // The boom slopes up, and a stay holds it.
            m.Beam(f, new(0, h * 0.80f, at), new(0, h * 0.93f, tip), Vector3.UnitY, t * 1.8f, t * 2.2f, taper: 0.7f);
            m.Rod(Maker.Steel, t * 0.3f, new(0, h * 0.99f, at), new(0, h * 0.95f, Geo.Lerp(at, tip, 0.8f)));
            m.Pillar(f, 0, h * 0.86f, at, t, h * 0.14f, 6);
            m.Beam(f, new(0, h * 0.52f, at + t), new(0, h * 0.83f, Geo.Lerp(at, tip, 0.35f)), Vector3.UnitX, t, t);
            if (m.Level < 2)
            {
                // The winch and what drives it.
                m.Lying(true, 0, h * 0.40f, at + t * 3, () => m.Lathe(Maker.Steel, [(t * 1.6f, -t * 2.2f), (t * 1.6f, -t * 1.9f), (t, -t * 1.8f), (t, t * 1.8f), (t * 1.6f, t * 1.9f), (t * 1.6f, t * 2.2f)], 8, crease: 50, top: true, bottom: true));
                foreach (int s in (int[])[-1, 1]) m.Box(f, s * t * 2.2f, h * 0.33f, at, s * t * 2.6f, h * 0.46f, at + t * 4.5f);
                if (m.Choice("drive") == "motor") m.Box(f.Shade(0.8f), t * 2.6f, h * 0.36f, at + t, MathF.Min(t * 6, x * 0.9f), h * 0.45f, at + t * 4.6f, 0.02f, Faces.Left);
                else m.Rod(Maker.Steel, t * 0.3f, new(t * 2.5f, h * 0.40f, at + t * 3), new(t * 3.2f, h * 0.40f, at + t * 3), new(t * 3.2f, h * 0.46f, at + t * 5), new(t * 4.4f, h * 0.46f, at + t * 5));
                m.Tube(Maker.Rubber, [new(0, h * 0.42f, at + t * 4), new(0, h * 0.86f, at + t * 2), new(0, h * 0.965f, tip - t)], t * 0.13f, 3);
            }
            m.Lying(true, 0, h * 0.945f, tip - t, () => m.Lathe(Maker.Steel, [(t, -t * 0.35f), (t, t * 0.35f)], 8, top: true, bottom: true));
        }));
        m.Loose("hook", new(0, h * 0.92f, tip), () => m.Always(() =>
        {
            float low = h * 0.42f;
            m.Tube(Maker.Rubber, [new(0, h * 0.93f, tip), new(0, low + t * 3, tip)], t * 0.15f, 3);
            m.Box(m.Coat("yellow"), -t * 0.6f, low + t * 1.5f, tip - t * 0.8f, t * 0.6f, low + t * 3.4f, MathF.Min(tip + t * 0.8f, z));
            m.Tube(Maker.Steel, [new(0, low + t * 1.6f, tip), new(0, low + t * 0.8f, tip), new(0, low, tip - t * 0.7f), new(0, low + t * 0.5f, tip - t * 1.5f)], t * 0.24f, 5, 0.6f, ends: true);
        }));
        m.Weighs(900 * h / 4, Material.Metal, @fixed: true);
        m.Anchor(new(0, h * 0.42f, tip), -Vector3.UnitY);
        m.Anchor(new(0, h * 0.92f, tip), Vector3.UnitY);
        m.Bump(new(-x * 0.9f, 0, -z), new(x * 0.9f, h * 0.05f, at + x * 0.9f));
        m.Bump(new(-t * 1.5f, 0, at - t * 1.5f), new(t * 1.5f, h, at + t * 1.5f), true);
        m.Bump(new(-t, h * 0.80f, at), new(t, h * 0.95f, tip));
    });

    public static readonly PropType Cradle = Type("boat_cradle", "Boat cradle", Category.Harbour, V(2.2f, 1.4f, 3), 280, "Holds a boat ashore. The keel stands on the beam in the middle.", [Common.Paint(4, "blue", "red", "grey", "green")], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = MathF.Min(0.10f, h * 0.08f);
        var f = m.Painted(Bands.Paint);
        m.Always(() => m.Box(m.Wood, -t, t, -z, t, t * 2.4f, z));
        foreach (int k in (int[])[-1, 1])
        {
            float at = k * z * 0.72f;
            m.Always(() => m.Box(f, -x, 0, at - t * 0.6f, x, t * 1.2f, at + t * 0.6f));
            m.Bump(new(-x, 0, at - t), new(x, t * 1.2f, at + t));
            foreach (int s in (int[])[-1, 1])
            {
                m.Always(() => m.Beam(f, new(s * (x - t * 0.6f), t, at), new(s * (x - t * 0.8f), h * 0.80f, at), Vector3.UnitZ, t, t));
                m.Beam(f, new(s * x * 0.45f, t * 1.1f, at), new(s * (x - t), h * 0.62f, at), Vector3.UnitZ, t * 0.6f, t * 0.6f);
                m.Rod(Maker.Steel, t * 0.22f, new(s * (x - t * 0.8f), h * 0.74f, at), new(s * x * 0.80f, h * 0.88f, at));
                // The pad that lies against the hull.
                m.At(Matrix4x4.CreateRotationZ(s * 0.75f) * Matrix4x4.CreateTranslation(s * x * 0.78f, h * 0.88f, at), () => m.Always(() => m.Box(Maker.Rubber, -t * 1.4f, -t * 0.25f, -t * 1.4f, t * 1.4f, t * 0.25f, t * 1.4f)));
                m.Bump(new(s < 0 ? -x : x - t * 1.6f, 0, at - t), new(s < 0 ? -x + t * 1.6f : x, h, at + t));
            }
        }
        foreach (int s in (int[])[-1, 1]) m.Box(f, s * (x - t * 1.2f), t * 0.1f, -z * 0.72f, s * (x - t * 0.2f), t * 1.1f, z * 0.72f, 0, Faces.Front | Faces.Back);
        m.Weighs(140 * m.W * m.D / 6.6f, Material.Metal);
        Freight.Corners(m, x, t, z * 0.72f);
        m.Holds(new(0, t * 2.4f, 0), m.W * 0.7f, m.D, h);
    });

    public static readonly PropType Outboard = Type("outboard_motor", "Outboard motor", Category.Harbour, V(0.5f, 1.3f, 0.7f), 320, "On a stand, with its propeller at the back.", [Common.Paint(4, "white", "black", "blue", "grey")], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, w = MathF.Min(x * 0.62f, h * 0.14f);
        Finish f = m.Painted(Bands.Plastic), dark = m.Coat("grey");
        // The stand.
        float bar = h * 0.62f, front = z * 0.55f;
        foreach (int s in (int[])[-1, 1])
        {
            m.Always(() => m.Beam(m.Wood, new(s * (x - 0.035f), 0.03f, z - 0.06f), new(s * x * 0.6f, bar + 0.06f, front - 0.02f), Vector3.UnitX, 0.05f, 0.04f));
            m.Beam(m.Wood, new(s * (x - 0.035f), 0.028f, z - 0.03f), new(s * (x - 0.035f), 0.028f, -z + 0.03f), Vector3.UnitY, 0.04f, 0.04f);
            m.Beam(m.Wood, new(s * (x - 0.035f), 0.035f, -z * 0.2f), new(s * x * 0.68f, bar * 0.8f, front), Vector3.UnitX, 0.04f, 0.03f);
        }
        m.Always(() => m.Box(m.Wood, -x * 0.75f, bar - 0.07f, front - 0.025f, x * 0.75f, bar + 0.07f, front + 0.02f));
        // The motor behind it.
        float back = -z * 0.62f;
        m.Box(f, -w, h * 0.70f, back, w, h, z * 0.42f, w * 0.45f, Faces.None, p => p.Y > h * 0.86f && p.Z > 0 ? p with { Y = p.Y - h * 0.05f } : p);
        m.Always(() => m.Box(dark, -w * 0.6f, h * 0.60f, back * 0.75f, w * 0.6f, h * 0.70f, z * 0.3f, 0, Faces.Top | Faces.Bottom));
        m.Always(() => m.Box(dark, -w * 0.32f, h * 0.16f, -z * 0.42f, w * 0.32f, h * 0.60f, z * 0.10f, 0, Faces.Top, p => p.Y < h * 0.3f ? p with { X = p.X * 0.7f, Z = p.Z * 0.9f } : p));
        m.Box(dark, -w * 0.5f, bar - 0.09f, front - 0.09f, w * 0.5f, bar + 0.09f, front - 0.026f);
        m.Box(dark, -w * 0.6f, h * 0.285f, -z * 0.62f, w * 0.6f, h * 0.30f, z * 0.05f);
        m.Box(dark, -w * 0.12f, h * 0.05f, -z * 0.32f, w * 0.12f, h * 0.17f, z * 0.02f, 0, Faces.Top, p => p.Y < h * 0.1f ? p with { Z = p.Z * 0.6f - z * 0.08f } : p);
        m.Lying(false, 0, h * 0.20f, -z * 0.62f, () => m.Lathe(dark, [(w * 0.12f, 0), (w * 0.28f, z * 0.15f), (w * 0.30f, z * 0.5f), (0, z * 0.72f)], 7, bottom: true));
        for (int i = 0; i < 3; i++) m.At(Matrix4x4.CreateRotationY(0.5f) * Matrix4x4.CreateRotationZ(i * MathF.Tau / 3) * Matrix4x4.CreateTranslation(0, h * 0.20f, -z * 0.54f), () => m.Box(Maker.Steel, -w * 0.28f, w * 0.15f, -0.006f, w * 0.28f, MathF.Min(h * 0.13f, w * 1.1f), 0.006f));
        m.Rod(Maker.Rubber, 0.016f, new(0, h * 0.74f, z * 0.40f), new(0, h * 0.78f, z * 0.94f));
        m.Weighs(48 * h / 1.3f, Material.Metal, hazard: Hazard.Flammable);
    });

    public static readonly PropType IceBox = Type("ice_box", "Ice box", Category.Harbour, V(1.2f, 0.8f, 0.7f), 320, "Keeps the catch cold. Under the lid it is hollow.", [Common.Paint(3, "white", "blue", "orange", "green"), Setting.Choice("contents", "Contents", new("empty", "Nothing"), new("ice", "Ice and fish")), Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, foot = h * 0.10f, rim = h * 0.82f, t = MathF.Min(0.05f, m.W * 0.06f);
        Finish f = m.Painted(Bands.Plastic), white = m.Molded("white");
        bool ice = m.Choice("contents") == "ice";
        foreach (int s in (int[])[-1, 1]) m.Box(f.Shade(0.7f), s * x * 0.9f, 0, -z * 0.92f, s * x * 0.62f, foot, z * 0.92f, 0, Faces.Top | Faces.Bottom);
        m.Tray(f, V(-x + 0.012f, foot, -z + 0.012f), V(x - 0.012f, rim, z - 0.012f), t);
        if (ice)
        {
            m.Always(() => m.Box(Maker.Pvc(0.86f, 0.92f, 0.95f), -x + t, rim * 0.7f, -z + t, x - t, rim * 0.78f, z - t, 0, Faces.All & ~Faces.Top));
            if (m.Close) for (int i = 0; i < 4; i++) { float a = (i - 1.5f) * x * 0.4f, l = z * 0.6f; m.Bar(new(Bands.Metal, new(0.6f, 0.66f, 0.72f)), [(new(a, rim * 0.79f, l), 0.03f), (new(a, rim * 0.80f, l * 0.4f), 0.10f), (new(a, rim * 0.79f, -l * 0.7f), 0.025f), (new(a, rim * 0.78f, -l), 0.08f)], Vector3.UnitX, 0.04f); }
        }
        m.Hinged("lid", new(0, rim, -z + 0.02f), -Vector3.UnitX, 100, m.Number("open"), () =>
        {
            m.Box(white, -x, rim, -z + 0.004f, x, h, z - 0.004f, 0.02f);
            m.Bump(new(-x, rim, -z), new(x, h, z), moves: true);
        });
        if (m.Level < 2) foreach (int s in (int[])[-1, 1])
        {
            m.Box(Maker.Rubber, s * x * 0.55f - 0.03f, rim * 0.86f, z - 0.013f, s * x * 0.55f + 0.03f, rim + 0.01f, z, 0, Faces.Back);
            m.Tube(m.Linen, [new(s * (x - 0.013f), rim * 0.8f, -z * 0.3f), new(s * (x - 0.010f), rim * 0.62f, 0), new(s * (x - 0.013f), rim * 0.8f, z * 0.3f)], 0.009f, 3);
        }
        m.Weighs((24 + (ice ? 120 : 0)) * m.W * h * m.D / 0.67f, Material.Plastic, floats: true);
        m.Bump(new(-x, 0, -z), new(x, rim, z));
        m.Use("open", new(0, rim, z), Vector3.UnitZ);
        if (!ice) m.Holds(new(0, foot + t, 0), m.W * 0.8f, m.D * 0.7f, rim - foot - t);
    });

    public static readonly PropType Marker = Type("channel_marker", "Channel marker", Category.Harbour, V(0.8f, 4, 0.8f), 170, "A pile in the water with a board and a lamp.", [Setting.Choice("color", "Side", new("red", "Red, a square"), new("green", "Green, a triangle")), Lit], m =>
    {
        float h = m.H, r = MathF.Min(MathF.Min(m.W, m.D) * 0.19f, h * 0.045f), x = m.W / 2, y = h * 0.78f, tall = MathF.Min(m.W, h * 0.22f), z = r + 0.01f;
        bool red = m.Choice("color") == "red";
        Finish f = m.Painted(Bands.Paint), white = m.Coat("white");
        m.Lump("pile_lower", 3, () => m.Pillar(m.Wood.Shade(0.75f), 0, 0, 0, r, h * 0.42f, 9, 0.95f));
        m.Lump("pile_upper", 3, () => m.Pillar(m.Wood, 0, h * 0.42f, 0, r * 0.95f, h * 0.48f, 9, 0.88f));
        m.Lump("board", 1, () => m.Always(() =>
        {
            Shape(f, 1, 0, 0.025f);
            if (m.Close) { Shape(white, 0.86f, 0.02f, 0.030f); Shape(f, 0.70f, 0.025f, 0.035f); }
        }));
        m.Lump("lamp", 0.5f, () =>
        {
            m.Pillar(Maker.Rubber, 0, h * 0.90f, 0, r * 0.7f, h * 0.02f, 7);
            m.Lamp("glow", V(-r * 0.45f, h * 0.92f, -r * 0.45f), V(r * 0.45f, h * 0.985f, r * 0.45f), red ? "red" : "green", m.On("lit"), h * 2.5f);
            m.Box(Maker.Rubber, -r * 0.55f, h * 0.987f, -r * 0.55f, r * 0.55f, h, r * 0.55f);
        });
        m.Weighs(700 * MathF.PI * r * r * h + 15, Material.Wood, @fixed: true);
        m.Bump(new(-r, 0, -r), new(r, h, r), true);

        // A square, or a triangle that stands on its side.
        void Shape(Finish paint, float by, float from, float to)
        {
            if (red) m.Box(paint, -x * by, y - tall / 2 * by, z + from, x * by, y + tall / 2 * by, z + to);
            else m.Lying(false, 0, y - tall * 0.10f, z + from, () => m.Lathe(paint, [(tall * 0.56f * by, 0), (tall * 0.56f * by, to - from)], 3, top: true, bottom: true));
        }
    }, breaks: true, bend: 0.8f);

    /// <summary>An old tyre that lies on the ground.</summary>
    internal static void Tyre(Maker m, float r, float w)
        => m.Lathe(Maker.Rubber, [(r * 0.60f, w * 0.12f), (r * 0.72f, 0), (r * 0.92f, w * 0.05f), (r, w * 0.22f), (r, w * 0.78f), (r * 0.92f, w * 0.95f), (r * 0.72f, w), (r * 0.60f, w * 0.88f), (r * 0.66f, w * 0.5f), (r * 0.60f, w * 0.12f)], 14, crease: 50);
}
