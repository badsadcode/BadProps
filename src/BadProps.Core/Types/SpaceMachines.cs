using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What works in a mine: a drill, belts, a crusher, a pump, and a fan with its duct. Most of it is high enough to hide behind.</summary>
internal static class SpaceMachines
{
    static readonly Setting Load = Setting.Choice("load", "Load", new("empty", "Empty"), new("rock", "Plain rock", 2), new("iron", "Iron, red", 2), new("copper", "Copper, green", 2), new("sulfur", "Sulfur, yellow", 2), new("crystal", "Crystal, blue", 2));

    /// <summary>A plain cylinder with both ends closed, along X or Z, from <paramref name="at"/> on.</summary>
    private static void Cylinder(Maker m, Finish f, bool alongX, Vector3 at, float radius, float length, int sides, float crease = 50)
        => m.Always(() => m.Lying(alongX, at.X, at.Y, at.Z, () => m.Lathe(f, [(radius, 0), (radius, length)], sides, crease: crease, top: true, bottom: true)));

    public static readonly PropType Drill = Type("mine_drill", "Tunnel drill", Category.Mining, V(1.7f, 1.9f, 3.2f), 760, "A low machine on tracks that drills holes into the wall in front of it. The boom lifts, the hammer slides along it, and the drill turns.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, track = x * 0.40f, top = h * 0.36f, deck = h * 0.44f, engine = h * 0.84f, back = -z * 0.22f, bevel = m.Level < 2 ? 0.04f : 0;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), steel = frame.Shade(1.9f);
        Maker.Sides(s => m.Lump(s < 0 ? "track_left" : "track_right", 2, () =>
        {
            // Shorter on the ground than in the middle.
            float a = -z * 0.97f, b = z * 0.46f, half = (b - a) / 2, mid = (a + b) / 2;
            foreach (int k in (int[])[-1, 1]) m.Always(() => m.Box(Maker.Rubber, s * (x - 0.02f), k < 0 ? 0 : top / 2, a, s * (x - track), k < 0 ? top / 2 : top, b, 0, k < 0 ? Faces.Top : Faces.Bottom, p => (p.Y < top * 0.25f || p.Y > top * 0.75f) ? p with { Z = mid + (p.Z - mid) * (1 - top * 0.36f / half) } : p));
            if (!m.Broken && m.Level < 2) for (int i = 0; i < 4; i++) { float at = mid + (i - 1.5f) * half * 0.46f, r = top * 0.30f; m.At(Matrix4x4.CreateRotationZ(-s * MathF.PI / 2) * Matrix4x4.CreateTranslation(s * (x - 0.025f), top / 2, at), () => m.Always(() => m.Lathe(steel, [(r, 0), (r * 0.9f, 0.024f)], 8, facets: true, top: true, open: (_, _) => false))); }
        }));
        m.Lump("body", 3, () =>
        {
            m.Always(() => m.Box(frame, -x + track * 0.9f, h * 0.14f, -z * 0.93f, x - track * 0.9f, top + 0.01f, z * 0.50f, 0));
            m.Always(() => m.Box(hull, -x * 0.96f, top + 0.012f, -z * 0.98f, x * 0.96f, deck, z * 0.50f, m.Level < 2 ? 0.02f : 0));
            if (!m.Broken && m.Level < 2) m.Always(() => m.Box(Warning(m), -x * 0.90f, top + 0.02f, z * 0.49f, x * 0.90f, deck - 0.012f, z * 0.507f, 0, Faces.Back));
        });
        m.Lump("engine", 3, () =>
        {
            m.Always(() => m.Box(hull, -x * 0.88f, deck, -z, x * 0.88f, engine, back, bevel * 1.5f, Faces.Bottom));
            if (m.Broken || m.Level == 2) return;
            m.Always(() => m.Box(trim, -x * 0.886f, engine - 0.16f, -z * 0.94f, x * 0.886f, engine - 0.11f, back - 0.08f, 0, Faces.Top | Faces.Bottom | Faces.Front | Faces.Back));
            m.Always(() => m.Picture(Maker.Vent, new(x * 0.66f, deck + 0.10f, -z - 0.004f), new(-x * 1.32f, 0, 0), new(0, (engine - deck) * 0.52f, 0), 0, 0.8f));
            Maker.Sides(s => m.Always(() => m.Picture(Maker.Vent, new(s * (x * 0.88f + 0.004f), deck + 0.10f, s > 0 ? back - 0.2f : -z * 0.72f), new(0, 0, s * (-z * 0.72f - back + 0.2f)), new(0, (engine - deck) * 0.45f, 0), 0, 0.6f)));
            // The exhaust.
            m.Always(() => m.Pillar(steel.Shade(0.7f), -x * 0.55f, engine - 0.01f, -z * 0.80f, 0.06f, h - engine - 0.01f, 6));
        });
        if (!m.Broken)
        {
            m.Lamp("beacon", new(x * 0.55f - 0.07f, engine - 0.01f, -z * 0.80f - 0.07f), new(x * 0.55f + 0.07f, h - 0.02f, -z * 0.80f + 0.07f), Light(m), m.On("lit"), 5);
            // Two lamps that look at the wall.
            Maker.Sides(s => { m.Lamp(s < 0 ? "lamp_left" : "lamp_right", new(s * x * 0.60f - 0.11f, engine - 0.30f, back - 0.02f), new(s * x * 0.60f + 0.11f, engine - 0.19f, back + 0.06f), "white", m.On("lit"), 8); });
        }
        // The boom with everything on it.
        float pivot = h * 0.56f, pz = z * 0.10f, rail = h * 0.70f, axis = h * 0.86f, from = back + 0.06f, to = z * 0.80f, wide = x * 0.25f;
        m.Lump("turret", 1, () =>
        {
            if (m.Level == 2) return;
            m.Always(() => m.At(0, 0, pz, () => m.Lathe(frame, [(x * 0.38f, deck - 0.01f), (x * 0.38f, deck + 0.05f)], 8, facets: true, top: true, bottom: m.Broken, open: (_, _) => false)));
            Maker.Sides(s => m.Always(() => m.Box(frame, s * (wide + 0.02f), deck + 0.04f, pz - 0.15f, s * (wide + 0.08f), pivot + 0.07f, pz + 0.15f, 0, Faces.None)));
        });
        m.Hinged("boom", new(0, pivot, pz), -Vector3.UnitX, 30, 0, () =>
        {
            m.Lump("boom", 2, () =>
            {
                m.Always(() => m.Beam(trim, new(0, pivot - 0.02f, pz - 0.10f), new(0, rail - 0.05f, z * 0.56f), Vector3.UnitY, wide * 2, 0.17f, bevel * 0.5f));
                m.Always(() => m.Box(frame, -wide * 0.9f, rail - 0.07f, from, wide * 0.9f, rail, to, 0));
                m.Always(() => m.Box(frame, -wide * 0.7f, rail - 0.01f, to - 0.08f, wide * 0.7f, axis + 0.07f, to, m.Close ? 0.015f : 0));
                if (!m.Broken && m.Level < 2) Maker.Sides(s => m.Always(() => m.Rod(steel, 0.028f, new(s * (wide + 0.03f), deck + 0.10f, pz + 0.32f), new(s * (wide * 0.9f), rail - 0.08f, z * 0.54f))));
            });
            float hz = from + 0.03f, hl = MathF.Min(z * 0.30f, 0.55f);
            m.Sliding("hammer", new(0, axis, hz), Vector3.UnitZ, to - 0.10f - hz - hl, 0, () =>
            {
                m.Lump("hammer", 1, () =>
                {
                    m.Always(() => m.Box(hull, -wide * 0.85f, rail + 0.005f, hz, wide * 0.85f, axis + 0.10f, hz + hl, bevel * 0.7f));
                    if (!m.Broken && m.Level < 2) m.Always(() => m.Box(Warning(m), -wide * 0.86f, rail + 0.05f, hz + hl * 0.15f, wide * 0.86f, rail + 0.12f, hz + hl * 0.85f, 0, Faces.Top | Faces.Bottom | Faces.Front | Faces.Back));
                });
                m.Hinged("drill", new(0, axis, hz + hl), Vector3.UnitZ, 360, 0, () => m.Lump("drill", 1, () => m.Always(() => m.Lying(false, 0, axis, hz + hl - 0.01f, () =>
                {
                    float l = z - hz - hl + 0.01f;
                    m.Lathe(steel, [(0.042f, 0), (0.042f, l - 0.20f), (0.085f, l - 0.16f), (0.085f, l - 0.04f), (0.04f, l)], m.Level == 2 ? 4 : 6, facets: true, top: true, bottom: true, open: (_, _) => false);
                }))));
            });
        });
        // A hose from the engine to the hammer would have to bend with it, so it ends at the turret.
        if (!m.Broken && m.Level < 2) Maker.Sides(s => m.Always(() => m.Tube(Maker.Rubber, [new(s * x * 0.34f, deck + 0.16f, back - 0.02f), new(s * x * 0.38f, deck + 0.13f, (back + pz) / 2 - 0.05f), new(s * x * 0.30f, deck + 0.03f, pz - 0.10f)], 0.03f, 5)));
        m.Use("work", new(-x - 0.45f, 0, back), Vector3.UnitX);
        m.Anchor(new(0, h * 0.25f, -z * 0.93f), -Vector3.UnitZ);
        m.Bump(new(-x, 0, -z), new(x, deck, z * 0.50f));
        m.Bump(new(-x * 0.88f, deck, -z), new(x * 0.88f, engine, back));
        m.Bump(new(-wide, rail - 0.07f, from), new(wide, axis + 0.07f, to));
        m.Weighs(420 * m.W * h * m.D, Material.Metal, @fixed: true, hazard: Hazard.Explosive);
    }, breaks: true, aliases: ["tunnel_drill", "drill_jumbo"]);

    /// <summary>A belt between two frames, along Z around the origin. Its surface is at <paramref name="belt"/>, the edges are at <paramref name="high"/>.</summary>
    private static void Belt(Maker m, float half, float length, float belt, float high, float low, string load)
    {
        float z = length / 2, edge = 0.06f, flat = (half - edge) * 0.52f, side = half - edge, lift = (high - belt) * 0.72f;
        Finish hull = Hull(m), frame = Frame(m);
        Maker.Sides(s => m.Always(() => m.Box(hull, s * half, low, -z, s * (half - edge), high, z, 0, Faces.Front | Faces.Back)));
        // A flat middle with sides that slope up.
        m.Always(() => m.Patch(Maker.Rubber.Shade(1.3f), new(-flat, belt, z), new(flat, belt, z), new(flat, belt, -z), new(-flat, belt, -z)));
        Maker.Sides(s => { Vector3 a = new(s * flat, belt, z), b = new(s * side, belt + lift, z), c = b with { Z = -z }, d = a with { Z = -z }; m.Always(() => { if (s > 0) m.Patch(Maker.Rubber, a, b, c, d); else m.Patch(Maker.Rubber, d, c, b, a); }); });
        // The belt on its way back.
        m.Always(() => m.Patch(Maker.Rubber, new(-side, low + 0.04f, -z), new(side, low + 0.04f, -z), new(side, low + 0.04f, z), new(-side, low + 0.04f, z)));
        if (load == "empty") return;
        int heaps = Math.Max(1, (int)MathF.Round(length / 1.0f));
        for (int i = 0; i < heaps; i++) { float at = -z + length * (i + 0.5f) / heaps; SpaceRails.Heap(m, load, new(0, belt + 0.01f, at), new(side * 0.72f, high - belt - 0.005f, length / heaps * 0.47f), 4, 0, 0); }
    }

    private static void Drum(Maker m, string name, float half, float y, float z, float radius)
        => m.Hinged(name, new(0, y, z), Vector3.UnitX, 360, 0, () => Cylinder(m, Frame(m).Shade(1.5f), true, new(-half, y, z), radius, half * 2, 10, 30));

    public static readonly PropType Conveyor = Type("ore_conveyor", "Ore conveyor", Category.Mining, V(1.1f, 0.95f, 2), 420, "A belt in pieces that go on along Z. The end has a drum and a motor at the front; turn it around for the other end.",
        [Setting.Choice("piece", "Piece", new("straight", "Straight"), new("end", "End, with the motor", 2)), Load], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, low = h - MathF.Min(0.36f, h * 0.45f), belt = h - 0.15f;
        Finish frame = Frame(m), trim = Trim(m);
        bool end = m.Choice("piece") == "end";
        float r = (belt - low - 0.02f) / 2, axis = belt - r, front = end ? z - r - 0.03f : z;
        m.At(0, 0, (front - z) / 2, () => Belt(m, x - 0.06f, front + z, belt, h, low, m.Choice("load")));
        int legs = Math.Max(1, (int)MathF.Round(m.D / 2));
        for (int i = 0; i < legs; i++)
        {
            float at = -z + m.D * (i + 0.5f) / legs;
            Maker.Sides(s =>
            {
                m.Always(() => m.Box(frame, s * (x - 0.01f), 0.03f, at - 0.045f, s * (x - 0.06f), h - 0.07f, at + 0.045f, 0, Faces.Bottom));
                if (m.Level < 2) m.Always(() => m.Box(frame, s * x, 0, at - 0.10f, s * (x - 0.13f), 0.03f, at + 0.10f, 0, Faces.Bottom));
            });
            if (m.Level < 2) m.Always(() => m.Box(frame, -x + 0.06f, low * 0.45f, at - 0.025f, x - 0.06f, low * 0.45f + 0.06f, at + 0.025f, 0, Faces.Left | Faces.Right));
        }
        if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(trim, s * (x - 0.052f), h - 0.07f, -z, s * (x - 0.07f), h - 0.03f, front, 0, Faces.Front | Faces.Back | (s > 0 ? Faces.Left : Faces.Right))));
        m.Use("join", new(0, 0, -z), -Vector3.UnitZ);
        if (!end) m.Use("join", new(0, 0, z), Vector3.UnitZ);
        else
        {
            Drum(m, "drum", x - 0.13f, axis, front, r);
            Maker.Sides(s => m.Always(() => m.Box(Hull(m), s * (x - 0.06f), axis - r, front, s * (x - 0.12f), axis + r, front + r, 0, Faces.Back)));
            // The motor hangs below the belt.
            m.Always(() => m.Box(trim, -x * 0.5f, low - 0.30f, front - 0.50f, x * 0.5f, low - 0.01f, front - 0.14f, m.Close ? 0.025f : 0));
            m.Always(() => m.Box(Warning(m), x - 0.062f, axis - r * 0.9f, front - 0.40f, x - 0.02f, axis + r * 0.6f, front + r * 0.7f, 0, Faces.Left));
        }
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Weighs(110 * m.D, Material.Metal, @fixed: true);
    }, joins: true, min: V(0.7f, 0.6f, 1), max: V(1.8f, 1.6f, 6));

    public static readonly PropType Lift = Type("ore_conveyor_ramp", "Ore conveyor, going up", Category.Mining, V(1.1f, 2.9f, 4.6f), 800, "Stands by itself and carries ore from the floor at the back up to the front, for a crusher or a heap.", [Load], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, r = 0.20f;
        Finish frame = Frame(m), trim = Trim(m);
        Vector3 low = new(0, r + 0.06f, -z + r + 0.01f), high = new(0, h - r - 0.01f, z - r - 0.01f), way = high - low, mid = (low + high) / 2;
        float length = way.Length(), slope = MathF.Atan2(way.Y, way.Z);
        Vector3 Along(float f, float side, float down) => low + way * f + new Vector3(side, 0, 0) + Vector3.Normalize(Vector3.Cross(way, Vector3.UnitX)) * -down;
        m.At(Matrix4x4.CreateRotationX(-slope) * Matrix4x4.CreateTranslation(mid), () =>
        {
            Belt(m, x - 0.05f, length, 0.03f, 0.17f, -0.15f, m.Choice("load"));
            if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(trim, s * (x - 0.042f), 0.09f, -length / 2, s * (x - 0.06f), 0.14f, length / 2, 0, Faces.Front | Faces.Back | (s > 0 ? Faces.Left : Faces.Right))));
            Drum(m, "drum_low", x - 0.12f, -0.055f, -length / 2, 0.085f);
            Drum(m, "drum_high", x - 0.12f, -0.055f, length / 2, 0.085f);
            m.Always(() => m.Box(trim, -x * 0.5f, -0.42f, length * 0.34f, x * 0.5f, -0.16f, length * 0.34f + 0.42f, m.Close ? 0.025f : 0));
        });
        // Long legs below the upper half, with wheels that it was pushed here on, and short ones at the lower end.
        Maker.Sides(s =>
        {
            Vector3 foot = new(s * (x - 0.075f), 0.16f, z * 0.24f);
            m.Always(() => m.Beam(frame, foot, Along(0.80f, s * (x - 0.075f), 0.10f), Vector3.UnitX, 0.08f, 0.05f));
            if (m.Level < 2) m.Always(() => m.Beam(frame, foot, Along(0.34f, s * (x - 0.075f), 0.10f), Vector3.UnitX, 0.08f, 0.05f));
            m.At(Matrix4x4.CreateRotationZ(-s * MathF.PI / 2) * Matrix4x4.CreateTranslation(s * (x - 0.05f), 0.16f, z * 0.24f), () => m.Always(() => m.Lathe(Maker.Rubber, [(0.16f, -0.06f), (0.16f, 0.05f)], m.Level == 2 ? 6 : 10, crease: 30, top: true, bottom: true)));
            if (m.Level < 2) m.Always(() => m.Box(frame, s * (x - 0.045f), 0, low.Z + 0.10f, s * (x - 0.10f), low.Y + 0.12f, low.Z + 0.22f, 0, Faces.Bottom | Faces.Top));
        });
        if (m.Level < 2) m.Always(() => m.Box(frame, -x + 0.09f, 0.13f, z * 0.24f - 0.03f, x - 0.09f, 0.19f, z * 0.24f + 0.03f, 0, Faces.Left | Faces.Right));
        // What slants gets several boxes.
        const int steps = 6;
        for (int i = 0; i < steps; i++) { Vector3 a = low + way * i / steps, b = low + way * (i + 1) / steps; m.Bump(new(-x, MathF.Max(a.Y - 0.18f, 0), i == 0 ? -z : a.Z), new(x, MathF.Min(b.Y + 0.1f, h), i == steps - 1 ? z : b.Z)); }
        m.Bump(new(-x, 0, z * 0.24f - 0.16f), new(x, mid.Y, z * 0.24f + 0.16f));
        m.Weighs(130 * length, Material.Metal, @fixed: true);
    }, min: V(0.7f, 1.4f, 2.4f), max: V(1.8f, 6, 10));

    public static readonly PropType Crusher = Type("ore_crusher", "Ore crusher", Category.Mining, V(2.6f, 2.4f, 2.2f), 1000, "Ore goes in at the top, between two rollers with teeth, and comes out at the front, high enough for a belt.", [Load, Lit, Sign], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, out0 = MathF.Min(0.98f, h * 0.46f), body = h * 0.66f, right = x * 0.96f, left = -x * 0.46f, mid = (left + right) / 2, half = (right - left) / 2, t = 0.06f, skid = h * 0.09f;
        float bevel = m.Level < 2 ? 0.03f : 0, deep = z * 0.74f, rim = MathF.Min(z, half + 0.3f);
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), steel = frame.Shade(1.9f);
        m.Always(() => m.Box(frame, -x, 0, -z * 0.9f, x, skid, z * 0.9f, bevel, Faces.Bottom));
        // Two thick walls with the mouth between them, a back, and a slide that the ore comes out on.
        Maker.Sides(s => m.Always(() => m.Box(hull, mid + s * half, skid, -deep, mid + s * (half - 0.16f), body, deep, bevel, Faces.Bottom)));
        m.Always(() => m.Box(hull, mid - half + 0.16f, skid, -deep + 0.03f, mid + half - 0.16f, body - 0.01f, -deep + 0.15f, 0, Faces.Bottom | Faces.Left | Faces.Right));
        m.Always(() => m.Box(hull, mid - half + 0.16f, out0 + 0.34f, deep - 0.14f, mid + half - 0.16f, body - 0.01f, deep - 0.03f, 0, Faces.Left | Faces.Right));
        m.Always(() => m.Box(Warning(m), mid - half + 0.16f, out0 + 0.345f, deep - 0.04f, mid + half - 0.16f, out0 + 0.45f, deep - 0.015f, 0, Faces.Left | Faces.Right | Faces.Back));
        float slope = 0.45f;
        m.Always(() => m.Box(steel.Shade(0.6f), mid - half + 0.16f, out0 - 0.05f, -deep + 0.15f, mid + half - 0.16f, out0, z * 0.98f, 0, Faces.Back, p => p with { Y = p.Y + (z * 0.98f - p.Z) * slope * 0.4f }));
        m.Always(() => m.Box(frame, mid - half + 0.16f, skid, deep - 0.20f, mid + half - 0.16f, out0 + 0.02f, deep - 0.10f, 0, Faces.Left | Faces.Right | Faces.Bottom | Faces.Top));
        // The hopper: four sloping plates, seen from both sides, with a rim.
        float hx = half, hz = z, nx = half - 0.16f, nz = deep - 0.15f, low = body - 0.04f, high = h - 0.07f;
        Vector3[] a = [new(mid - nx, low, -nz), new(mid + nx, low, -nz), new(mid + nx, low, nz), new(mid - nx, low, nz)], b = [new(mid - hx, high, -hz), new(mid + hx, high, -hz), new(mid + hx, high, hz), new(mid - hx, high, hz)];
        for (int i = 0; i < 4; i++) { int k = (i + 1) % 4; Vector3 d = new(0, 0.05f, 0); m.Always(() => { m.Patch(hull.Shade(0.55f), a[i] + d, a[k] + d, b[k] + d, b[i] + d); m.Patch(hull.Shade(0.95f), a[k], a[i], b[i], b[k]); }); }
        Maker.Sides(s =>
        {
            m.Always(() => m.Box(frame, mid - hx, high - 0.02f, s * hz, mid + hx, h, s * (hz - t), 0));
            m.Always(() => m.Box(frame, mid + s * hx, high - 0.016f, -hz + t, mid + s * (hx - t), h - 0.004f, hz - t, 0, Faces.Front | Faces.Back));
            if (m.Level < 2) foreach (int k in (int[])[-1, 1]) m.Always(() => m.Box(frame, mid + s * (half - 0.02f), body - 0.02f, k * deep * 0.5f - 0.05f, mid + s * (half - 0.10f), high, k * deep * 0.5f + 0.05f, 0, Faces.Top | Faces.Bottom));
        });
        string load = m.Choice("load");
        float r = nz * 0.44f, ry = body - r * 0.55f;
        foreach (int s in (int[])[-1, 1])
        {
            string name = s < 0 ? "roller_back" : "roller_front";
            m.Hinged(name, new(mid, ry, s * nz * 0.5f), Vector3.UnitX * -s, 360, 0, () =>
            {
                Cylinder(m, steel.Shade(0.75f), true, new(mid - nx + 0.01f, ry, s * nz * 0.5f), r * 0.80f, nx * 2 - 0.02f, 8, 20);
                // Rows of teeth; those of one roller reach between those of the other.
                int rows = m.Level switch { 0 => 4, 1 => 3, _ => 0 }, around = 5;
                if (load == "empty") for (int i = 0; i < rows; i++) for (int k = 0; k < around; k++)
                {
                    float at = mid - nx + nx * 2 * (i + (s < 0 ? 0.32f : 0.68f)) / rows, turn = MathF.Tau * (k + i * 0.5f) / around;
                    m.At(Matrix4x4.CreateRotationX(turn) * Matrix4x4.CreateTranslation(at, ry, s * nz * 0.5f), () => m.Always(() => m.Box(steel, -0.05f, r * 0.72f, -0.06f, 0.05f, r * 1.08f, 0.06f, 0, Faces.Bottom, p => p.Y > r ? new(p.X * 0.5f, p.Y, p.Z * 0.4f) : p)));
                }
            });
        }
        if (load != "empty") SpaceRails.Heap(m, load, new(mid, Geo.Lerp(low, high, 0.45f), 0), new(Geo.Lerp(nx, hx, 0.45f) - 0.05f, (h - low) * 0.50f, Geo.Lerp(nz, hz, 0.45f) - 0.05f), 10, 1, 0.35f);
        // The motor on the left, and the gear box that turns the rollers.
        float gear = left - x * 0.16f, my = skid + MathF.Min(0.30f, h * 0.14f), mr = MathF.Min(0.27f, h * 0.13f);
        m.Always(() => m.Box(trim, gear, skid, -deep * 0.80f, left + 0.01f, body - 0.10f, deep * 0.80f, bevel, Faces.Bottom | Faces.Right));
        Cylinder(m, frame.Shade(1.2f), true, new(-x + 0.03f, my, 0), mr, gear + x - 0.03f, 10);
        if (m.Level < 2) foreach (float f in (float[])[0.15f, 0.45f, 0.75f]) Cylinder(m, frame, true, new(Geo.Lerp(-x + 0.03f, gear, f), my, 0), mr * 1.10f, 0.05f, 10);
        if (m.Level < 2) m.Always(() => m.Box(Warning(m), gear - 0.012f, body * 0.66f, -deep * 0.55f, gear + 0.01f, body * 0.80f, deep * 0.55f, 0, Faces.Right));
        // Controls next to the mouth.
        float cx = (gear + left) / 2, cz = deep * 0.80f, cw = (left - gear) * 0.36f;
        if (m.Level < 2) m.Always(() => m.Box(hull, cx - cw, body * 0.62f, cz - 0.01f, cx + cw, body * 0.62f + 0.30f, cz + 0.07f, 0, Faces.Back));
        if (m.Level < 2) { m.Lamp("button", new(cx - cw * 0.5f, body * 0.62f + 0.05f, cz + 0.065f), new(cx + cw * 0.5f, body * 0.62f + 0.05f + cw, cz + 0.085f), "red", m.On("lit"), 0.5f); }
        m.Lamp("beacon", new(cx - 0.07f, body - 0.11f, -0.07f), new(cx + 0.07f, body + 0.08f, 0.07f), Light(m), m.On("lit"), 5);
        if (m.On("label")) { float w = MathF.Min(0.9f, deep * 1.1f); m.Blank("label", new(0, w * 0.4f, 0), new(mid + half + 0.004f, skid + 0.35f, w / 2), new(mid + half + 0.004f, skid + 0.35f, -w / 2)); }
        m.Use("work", new(cx, 0, z + 0.45f), -Vector3.UnitZ);
        m.Bump(new(-x, 0, -z * 0.9f), new(x, skid, z * 0.9f));
        m.Bump(new(gear, skid, -deep), new(right, body, deep));
        m.Bump(new(mid - hx, body, -hz), new(mid + hx, h, hz));
        m.Bump(new(-x, skid, -mr), new(gear, my + mr, mr));
        m.Weighs(330 * m.W * h * m.D, Material.Metal, @fixed: true, hazard: Hazard.Electric);
    }, aliases: ["rock_crusher"]);

    public static readonly PropType Pump = Type("scifi_pump", "Mine pump, sci-fi", Category.Mining, V(1.7f, 1.3f, 0.9f), 620, "Water comes in on the right and goes up through the pipe. The wheel opens the valve.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, skid = h * 0.10f, axis = h * 0.46f, r = MathF.Min(h * 0.33f, z * 0.86f), px = x * 0.36f, pipe = r * 0.40f, bevel = m.Level < 2 ? 0.03f : 0;
        int round = m.Level == 0 ? 12 : m.Level == 1 ? 10 : 7;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("skid", 2, () =>
        {
            m.Always(() => m.Box(frame, -x, 0, -z * 0.9f, x * 0.86f, skid, z * 0.9f, bevel, Faces.Bottom));
            m.Always(() => m.Box(frame, -x * 0.84f, skid - 0.01f, -r * 0.55f, -x * 0.10f, axis - r * 0.55f, r * 0.55f, 0, Faces.Bottom));
        });
        m.Lump("motor", 3, () =>
        {
            Cylinder(m, hull, true, new(-x * 0.92f, axis, 0), r * 0.80f, px - 0.14f + x * 0.92f, round);
            if (m.Level < 2) for (int i = 0; i < 3; i++) Cylinder(m, hull.Shade(0.8f), true, new(-x * (0.72f - i * 0.24f), axis, 0), r * 0.88f, 0.05f, round);
            m.Always(() => m.Box(trim, -x * 0.70f, axis + r * 0.60f, -r * 0.5f, -x * 0.14f, axis + r * 1.12f, r * 0.5f, bevel));
        });
        m.Lump("housing", 3, () =>
        {
            m.Always(() => m.Lying(true, px - 0.15f, axis, 0, () => m.Lathe(frame.Shade(1.2f), [(r * 0.72f, 0), (r, 0.07f), (r, 0.23f), (r * 0.72f, 0.30f)], round, crease: 30, top: true, bottom: true)));
            m.Always(() => m.Box(frame, px - 0.11f, skid - 0.01f, -r * 0.7f, px + 0.11f, axis - r * 0.5f, r * 0.7f, 0, Faces.Bottom));
        });
        m.Lump("inlet", 1, () =>
        {
            Cylinder(m, trim, true, new(px + 0.14f, axis, 0), pipe, x - px - 0.14f - 0.03f, 8);
            Cylinder(m, frame, true, new(x - 0.06f, axis, 0), pipe * 1.45f, 0.06f, 8, 30);
        });
        m.Lump("outlet", 1, () => m.At(px, 0, -r * 0.5f, () =>
        {
            m.Always(() => m.Lathe(trim, [(pipe, axis), (pipe, h - 0.02f)], 8, crease: 50, top: m.Broken, bottom: m.Broken));
            m.Always(() => m.Lathe(frame, [(pipe * 1.45f, h - 0.06f), (pipe * 1.45f, h)], 8, crease: 30, top: true, bottom: true));
        }));
        m.Use("join", new(x, axis, 0), Vector3.UnitX);
        m.Use("join", new(px, h, -r * 0.5f), Vector3.UnitY);
        if (!m.Broken)
        {
            // The valve sits on the pipe that goes up.
            float vy = h - 0.06f - MathF.Min(0.22f, h * 0.15f), vz = -r * 0.5f + pipe + 0.12f, vr = MathF.Min(0.13f, h * 0.1f);
            m.Always(() => m.Rod(frame, 0.022f, new(px, vy, -r * 0.5f + pipe * 0.8f), new(px, vy, vz)));
            m.Hinged("valve", new(px, vy, vz), Vector3.UnitZ, 360, 0, () => m.Lying(false, px, vy, vz - 0.015f, () => { m.Always(() => m.Ring(Finish(m), vr * 0.74f, vr, 0.03f, m.Level == 0 ? 10 : 7)); m.Always(() => m.Box(Finish(m), -vr * 0.8f, 0.004f, -0.014f, vr * 0.8f, 0.026f, 0.014f, 0, Faces.Left | Faces.Right)); m.Always(() => m.Box(Finish(m), -0.014f, 0.006f, -vr * 0.8f, 0.014f, 0.024f, vr * 0.8f, 0, Faces.Front | Faces.Back)); }));
            m.Use("work", new(px, vy, vz), Vector3.UnitZ);
            float bx = -x * 0.42f, by = axis + r * 0.86f;
            m.Lamp("button", new(bx - 0.10f, by - 0.045f, r * 0.5f - 0.005f), new(bx + 0.10f, by + 0.045f, r * 0.5f + 0.02f), "green", m.On("lit"), 1);
            if (m.Level < 2) m.Always(() => m.Box(Warning(m), -x * 0.9f, skid * 0.15f, z * 0.89f, x * 0.76f, skid * 0.85f, z * 0.905f, 0, Faces.Back));
        }
        m.Bump(new(-x, 0, -z * 0.9f), new(x * 0.86f, skid, z * 0.9f));
        m.Bump(new(-x * 0.92f, skid, -r), new(x, axis + r, r));
        m.Bump(new(px - pipe * 1.45f, axis + r, -r * 0.5f - pipe * 1.45f), new(px + pipe * 1.45f, h, -r * 0.5f + pipe * 1.45f));
        m.Weighs(420 * m.W * h * m.D, Material.Metal, @fixed: true, hazard: Hazard.Electric);

        static Finish Finish(Maker m) => m.Painted(Bands.Plate, "red");
    }, breaks: true);

    public static readonly PropType Fan = Type("mine_fan", "Mine fan", Category.Mining, V(1.7f, 1.9f, 1.4f), 620, "Draws air in at the front and blows it into a duct at the back. The blades turn.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, skid = h * 0.07f, r = MathF.Min(x * 0.94f, (h - skid - 0.10f) / 2 * 0.97f), axis = h - 0.08f - r, mouth = r * 0.50f, inner = r * 0.88f;
        int round = m.Level == 0 ? 16 : m.Level == 1 ? 11 : 8;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        // From the duct at the back over the casing into the dark inside.
        m.Lying(false, 0, axis, -z, () =>
        {
            float deep = m.D - 0.03f;
            m.Always(() => m.Lathe(hull, [(mouth, 0), (mouth, deep * 0.14f), (r * 0.92f, deep * 0.38f), (r * 0.92f, deep * 0.90f)], round, crease: 30));
            m.Always(() => m.Lathe(Maker.Rubber, [(mouth * 0.999f, 0), (mouth * 0.999f, 0.02f)], round, bottom: true));
            m.Always(() => m.Lathe(trim, [(r * 0.92f, deep * 0.89f), (r, deep * 0.90f), (r, deep), (inner, deep)], round, crease: 30));
            m.Always(() => m.Lathe(frame.Shade(0.6f), [(inner, deep), (inner, deep * 0.55f), (0.01f, deep * 0.55f)], round, crease: 30));
        });
        float bz = z - m.D * 0.30f;
        m.Hinged("blades", new(0, axis, bz), Vector3.UnitZ, 360, 0, () =>
        {
            m.Lying(false, 0, axis, bz - 0.10f, () => m.Always(() => m.Lathe(trim, [(r * 0.24f, 0), (r * 0.24f, 0.16f), (r * 0.12f, 0.22f)], m.Level == 2 ? 6 : 8, crease: 30, top: true)));
            int n = m.Level == 2 ? 4 : 6;
            for (int i = 0; i < n; i++) m.At(Matrix4x4.CreateRotationY(0.6f) * Matrix4x4.CreateRotationZ(MathF.Tau * i / n) * Matrix4x4.CreateTranslation(0, axis, bz), () => m.Always(() => m.Box(frame.Shade(2.2f), -r * 0.17f, r * 0.18f, -0.012f, r * 0.17f, inner * 0.95f, 0.012f, 0, Faces.Bottom, p => p.Y < r * 0.5f ? p with { X = p.X * 0.6f } : p)));
        });
        // Bars that keep hands out.
        if (m.Level < 2) for (int i = 0; i < (m.Close ? 5 : 3); i++)
        {
            float off = (i - (m.Close ? 2 : 1)) * inner * (m.Close ? 0.36f : 0.6f), half = MathF.Sqrt(r * r * 0.9f - off * off);
            m.Always(() => m.Box(frame, -half, axis + off - 0.014f, z - 0.029f, half, axis + off + 0.014f, z - 0.002f, 0, Faces.Left | Faces.Right));
        }
        m.Always(() => m.Box(frame, -x, 0, -z * 0.84f, x, skid, z * 0.90f, m.Level < 2 ? 0.02f : 0, Faces.Bottom));
        foreach (int s in (int[])[-1, 1]) foreach (float at in (float[])[-z * 0.02f, z * 0.70f]) m.Always(() => m.Box(frame, s * x * 0.90f, skid, at - 0.05f, s * x * 0.72f, axis - r * 0.30f, at + 0.05f, 0, Faces.Top | Faces.Bottom, p => p.Y > skid + 0.1f ? p with { X = p.X + s * (r * 0.90f - x * 0.81f) * 0.9f } : p));
        // The switch box on top.
        float top = axis + r * 0.92f;
        m.Always(() => m.Box(hull.Shade(0.85f), -0.24f, top - 0.06f, -z * 0.02f, 0.24f, h, z * 0.52f, m.Close ? 0.02f : 0, Faces.Bottom));
        m.Lamp("lamp", new(-0.16f, top + 0.0f, z * 0.52f - 0.005f), new(-0.04f, h - 0.03f, z * 0.52f + 0.02f), "green", m.On("lit"), 1);
        if (m.Level < 2) m.Always(() => m.Box(Warning(m), -x * 0.9f, skid * 0.12f, z * 0.89f, x * 0.9f, skid * 0.88f, z * 0.91f, 0, Faces.Back));
        m.Use("join", new(0, axis, -z), -Vector3.UnitZ);
        m.Bump(new(-x, 0, -z * 0.84f), new(x, skid, z * 0.9f));
        m.Bump(new(-r, axis - r, -z), new(r, h, z));
        m.Weighs(210 * m.W * h * m.D, Material.Metal, @fixed: true, hazard: Hazard.Electric);
    });

    public static readonly PropType Duct = Type("mine_duct", "Air duct", Category.Mining, V(0.84f, 1, 3), 460, "A wide hose of cloth that hangs below a ceiling and goes on along Z. The bend leads from the back to the right; torn, it hangs down empty at the front.",
        [Setting.Choice("piece", "Piece", new("straight", "Straight"), new("bend", "Bend", 2), new("torn", "Torn", 2))], m =>
    {
        // Below a ceiling the top is at 0.
        string piece = m.Choice("piece");
        float x = m.W / 2, z = m.D / 2, r = piece == "bend" ? MathF.Min(m.H * 0.42f, MathF.Min(x, z) * 0.72f) : MathF.Min(x, m.H * 0.46f), axis = -m.H + r;
        int round = 12;
        Finish cloth = new(Bands.Plastic, Trim(m).Tint * 0.9f), frame = Frame(m);
        void Hanger(float px, float pz)
        {
            if (m.Level == 2) return;
            m.Always(() => m.Box(frame, px - 0.10f, -0.02f, pz - 0.04f, px + 0.10f, 0, pz + 0.04f, 0, Faces.Top));
            m.Always(() => m.Box(frame, px - 0.015f, axis + r * 0.9f, pz - 0.02f, px + 0.015f, -0.02f, pz + 0.02f, 0, Faces.Top | Faces.Bottom));
        }
        // A hoop holds the cloth open. At an end there is the dark inside.
        void Hoop(Vector3 at, bool alongX) => m.Always(() => m.Lying(alongX, at.X, at.Y, at.Z, () => m.Lathe(frame.Shade(0.7f), [(r, 0), (r, 0.05f)], round, crease: 30, top: true, bottom: true)));
        m.Use("join", piece == "bend" ? new(-x + r, axis, -z) : new(0, axis, -z), -Vector3.UnitZ);
        m.Weighs(4 * m.D, Material.Cloth, @fixed: true);
        if (piece == "bend")
        {
            // A quarter of a circle around the corner on the right at the back.
            float wide = MathF.Min(m.W, m.D) - r - 0.08f, lx = m.W - r - wide, lz = m.D - r - wide;
            int n = m.Level == 0 ? 6 : m.Level == 1 ? 4 : 2;
            float arc = wide * MathF.PI / 2;
            m.Always(() => m.Lathe(cloth, [(r * 0.97f, 0), .. Enumerable.Range(0, n + 1).Select(k => (r * (k % 2 == 0 ? 0.90f : 0.97f), lz + arc * k / n)), (r * 0.97f, lz + arc + lx)], round, crease: 70, warp: v =>
            {
                // The cloth is wide and narrow in turns. A plain tube would lose its rings, as nothing bends in the profile.
                var (sin, cos) = MathF.SinCos(Math.Clamp((v.Y - lz) / arc, 0, 1) * MathF.PI / 2);
                return new(-x + r + wide * (1 - cos) + MathF.Max(v.Y - lz - arc, 0) + cos * v.X, axis - v.Z, -z + MathF.Min(v.Y, lz) + wide * sin - sin * v.X);
            }));
            Hoop(new(-x + r, axis, -z), false); Hoop(new(x - 0.05f, axis, z - r), true);
            m.Use("join", new(x, axis, z - r), Vector3.UnitX);
            Hanger(-x + r + wide * 0.29f, -z + lz + wide * 0.71f);
            m.Bump(new(-x, axis - r, -z), new(x, axis + r, z));
            return;
        }
        int parts = Math.Max(1, (int)MathF.Round(m.D / (m.Level == 0 ? 0.6f : 1)));
        bool torn = piece == "torn";
        // It bulges between the hoops inside. Where it is torn, it sinks and gets flat.
        List<(float, float)> p = [(r * 0.95f, 0)];
        for (int i = 0; i < parts; i++) { if (m.Level < 2) p.Add((r, m.D * (i + 0.5f) / parts)); p.Add((r * 0.95f, m.D * (i + 1) / parts)); }
        Func<Vector3, Vector3>? sink = torn ? v =>
        {
            float f = Math.Clamp((v.Y / m.D - 0.35f) / 0.65f, 0, 1), flat = 1 - 0.86f * f;
            return new(v.X * (1 + 0.04f * f), v.Y, r - (r - v.Z) * flat);
        } : null;
        m.Lying(false, 0, axis, -z, () => m.Always(() => m.Lathe(cloth, [.. p], round, crease: 70, top: torn, warp: sink)));
        Hoop(new(0, axis, -z), false);
        if (!torn) Hoop(new(0, axis, z - 0.05f), false);
        if (m.Level < 2) Hoop(new(0, axis, torn ? -z * 0.55f - 0.025f : -0.025f), false);
        foreach (float at in torn ? (float[])[-z * 0.55f] : [-z * 0.5f, z * 0.5f]) Hanger(0, at);
        if (!torn) m.Use("join", new(0, axis, z), Vector3.UnitZ);
        m.Bump(new(-x, axis - r, -z), new(x, torn ? axis : axis + r, z));
    }, joins: true, min: V(0.4f, 0.45f, 0.8f), max: V(1.8f, 2.2f, 6), mounts: [Mount.Ceiling]);

    public static readonly PropType Reel = Type("cable_drum", "Cable drum", Category.Mining, V(0.9f, 1.3f, 1.3f), 440, "Stands on its rims, or lies on its side. It may be full, half empty or empty.",
        [Setting.Choice("state", "State", new("standing", "Standing"), new("lying", "Lying", 2)), Setting.Choice("cable", "Cable", new("full", "Full"), new("half", "Half empty", 2), new("empty", "Empty", 2))], m =>
    {
        bool lying = m.Choice("state") == "lying";
        float r = lying ? MathF.Min(m.W, m.D) / 2 : MathF.Min(m.H, m.D) / 2, wide = lying ? m.H : m.W, rim = MathF.Min(0.08f, wide * 0.1f);
        int round = m.Level switch { 0 => 14, 1 => 10, _ => 8 };
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        float core = m.Choice("cable") switch { "full" => r * 0.84f, "half" => r * 0.60f, _ => r * 0.36f };
        void Body()
        {
            foreach (bool far in (bool[])[false, true])
            {
                float a = far ? wide - rim : 0;
                m.Always(() => m.Lathe(hull, [(r, a), (r, a + rim)], round, crease: 30, top: true, bottom: true));
                if (m.Level == 2) continue;
                float b = far ? wide - 0.012f : 0;
                // A hole for the axle, and bars on the sides.
                m.Always(() => m.Lathe(frame, [(r * 0.20f, far ? wide - 0.02f : -0.008f), (r * 0.20f, far ? wide + 0.008f : 0.02f)], 8, facets: true, top: far, bottom: !far, open: (_, _) => false));
                for (int i = 0; i < 3; i++) m.At(Matrix4x4.CreateRotationY(MathF.Tau * i / 3), () => m.Always(() => m.Box(trim, -r * 0.07f, b - (far ? 0 : 0.006f), r * 0.26f, r * 0.07f, b + (far ? 0.018f : 0.012f), r * 0.86f, 0, far ? Faces.Bottom : Faces.Top)));
            }
            bool bare = m.Choice("cable") == "empty";
            int turns = bare || m.Level > 0 ? 0 : Math.Clamp((int)(wide / 0.13f), 3, 7);
            List<(float, float)> p = [(core, rim - 0.01f)];
            float from = rim, l = wide - rim * 2;
            for (int i = 0; i < turns; i++) { p.Add((core, from + l * (i + 0.55f) / turns)); if (i < turns - 1) p.Add((core * 0.965f, from + l * (i + 1) / turns)); }
            p.Add((core, wide - rim + 0.01f));
            m.Always(() => m.Lathe(bare ? frame : Maker.Rubber.Shade(1.5f), [.. p], round, crease: 60));
        }
        m.Weighs(40 + 420 * wide * core * core * 3.1f, Material.Metal, @fixed: lying);
        if (lying) { Body(); m.Bump(new(-r, 0, -r), new(r, wide, r), round: true); m.Holds(new(0, wide, 0), r * 1.3f, r * 1.3f, 1); return; }
        m.Lying(true, -wide / 2, r, 0, Body);
        m.Bump(new(-wide / 2, 0, -r), new(wide / 2, r * 2, r));
    }, min: V(0.4f, 0.4f, 0.4f), max: V(2, 2.4f, 2.4f));
}
