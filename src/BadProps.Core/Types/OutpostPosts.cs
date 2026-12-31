using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What people fight over in an outpost.</summary>
internal static class OutpostPosts
{
    public static readonly PropType Command = Type("command_post", "Command post", Category.Military, V(1.5f, 1.15f, 0.9f), 290, "A console with a sloping screen. The screen is a node of its own, so a game can give it the colour of whoever holds the base.", [Lit, Sign], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, foot = h * 0.10f, desk = h * 0.58f, front = h * 0.70f, wide = x * 0.86f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        // Two wide legs on a foot, and a desk that rises towards the back.
        m.Lump("foot", 2, () => m.Always(() => m.Box(frame, -x, 0, -z, x, foot, z * 0.72f, 0.04f, Faces.Bottom)));
        m.Lump("body", 3, () =>
        {
            m.Always(() => m.Box(frame.Shade(0.75f), -wide * 0.72f, foot, -z * 0.78f, wide * 0.72f, desk, z * 0.30f, 0, Faces.Top | Faces.Bottom));
            if (m.Level < 2) m.Front(Maker.Vent, -wide * 0.45f, foot + h * 0.10f, wide * 0.45f, desk - h * 0.10f, z * 0.30f + 0.004f, 0, 0.6f);
        });
        Maker.Sides(s => m.Lump(s < 0 ? "side_left" : "side_right", 1, () => m.Always(() => m.Box(hull, s * x * 0.96f, foot, -z * 0.92f, s * wide * 0.72f, h * 0.90f, z * 0.62f, 0.05f, Faces.Bottom, p => p.Y > h * 0.5f && p.Z > 0 ? p with { Y = p.Y - h * 0.24f, Z = z * 0.90f } : p))));
        float back = -z * 0.86f, nose = z * 0.98f, rise = h - front;
        m.Lump("desk", 2, () =>
        {
            m.Always(() => m.Box(frame, -wide * 0.74f, desk, back, wide * 0.74f, h, nose, 0.03f, Faces.None, p => p.Z > 0 ? p with { Y = p.Y > desk + 0.1f ? p.Y - rise : p.Y + h * 0.02f } : p));
            m.Always(() => m.Box(trim, -wide * 0.5f, desk + h * 0.05f, back - 0.035f, wide * 0.5f, h * 0.93f, back + 0.02f, 0.015f, Faces.Front));
        });
        // Along the slope: the screen above, keys below. Its up is the way to the back.
        Vector3 up = Vector3.Normalize(new(0, rise, back - nose)), outside = Vector3.Normalize(Vector3.Cross(Vector3.UnitX, up));
        float slope = new Vector2(rise, nose - back).Length();
        Vector3 At(float side, float along, float off) => new Vector3(side * wide * 0.74f, front, nose) + up * slope * along + outside * off;
        void Flat(Finish f, float l, float r, float from, float to, float off, float u1) => m.Picture(f, At(l, from, off), At(r, from, off) - At(l, from, off), At(l, to, off) - At(l, from, off), 0, u1);
        m.Always(() => Flat(Maker.DarkGlass, -0.86f, 0.86f, 0.36f, 0.92f, 0.006f, 0.5f));
        if (m.On("lit")) m.Glowing("screen", At(0, 0.64f, 0.01f), () => Flat(new(Bands.Screen, Vector3.One), -0.82f, 0.82f, 0.385f, 0.895f, 0.010f, 1));
        if (m.Level < 2 && !m.Broken)
        {
            Flat(Maker.Vent, -0.80f, 0.30f, 0.10f, 0.29f, 0.006f, 0.6f);
            Flat(trim, 0.44f, 0.80f, 0.10f, 0.29f, 0.006f, 0.2f);
        }
        m.Shine("light", At(0, 0.6f, 0.15f), m.On("lit") ? new(0.45f, 0.95f, 0.85f) : default, m.On("lit") ? 2.5f : 0, outside);
        if (m.On("label")) { float w = wide * 0.7f, y = foot + h * 0.12f; m.Blank("label", new(0, w * 0.4f, 0), new(w / 2, y, -z * 0.78f - 0.004f), new(-w / 2, y, -z * 0.78f - 0.004f)); }
        m.Use("open", new(0, front, z), Vector3.UnitZ);
        m.Weighs(240 * m.W * h * m.D, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-x, 0, -z), new(x, front, z));
        m.Bump(new(-x, front, -z), new(x, h, 0));
    }, breaks: true);

    public static readonly PropType Ammo = Type("ammo_station", "Ammunition station", Category.Military, V(1.5f, 0.75f, 0.8f), 490, "A low chest with a lid in the owner's colour and three cartridges on its front, to be known from far away.", [Open, Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, rim = h * 0.66f, end = x * 0.80f, deep = z * 0.88f, t = 0.05f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        // Thick ends with a grip, a trough between them.
        Maker.Sides(s => m.Lump(s < 0 ? "end_left" : "end_right", 1, () =>
        {
            m.Always(() => m.Box(frame, s * x * 0.97f, 0, -z, s * end, h * 0.92f, z, 0.06f, Faces.Bottom));
            if (m.Level < 2) m.Always(() => m.Box(trim, s * x * 0.96f, h * 0.44f, -z * 0.4f, s * x, h * 0.62f, z * 0.4f, 0.01f, s > 0 ? Faces.Left : Faces.Right));
        }));
        m.Lump("chest", 3, () => { if (m.Broken) m.Box(hull, -end, 0.05f, -deep, end, rim, deep); else m.Always(() => m.Tray(hull, V(-end, 0.05f, -deep), V(end, rim, deep), t, h * 0.16f)); });
        m.Lump("lid", 2, () => m.Hinged("lid", new(0, rim, -deep), -Vector3.UnitX, 100, m.Number("open"), () =>
        {
            m.Always(() => m.Box(trim, -end + 0.01f, rim + 0.006f, -deep, end - 0.01f, h, deep, 0.07f));
            if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(frame, s * end * 0.55f, rim - 0.05f, deep - 0.005f, s * end * 0.75f, rim + 0.08f, deep + 0.03f, 0.01f)));
            m.Bump(new(-end, rim, -deep), new(end, h, deep), moves: true);
        }));
        // Magazines in rows.
        if (m.Close && !m.Broken) for (int i = 0; i < 7; i++) { float at = Geo.Lerp(-end + t * 2, end - t * 2, (i + 0.5f) / 7), w = (end * 2 - t * 4) / 7 * 0.36f; m.Always(() => m.Box(i % 3 == 2 ? trim : frame, at - w, h * 0.16f, -deep + t * 2, at + w, rim - 0.05f, deep - t * 2, 0, Faces.Bottom)); }
        // The sign: three cartridges on a dark plate, each a case with a pointed tip.
        if (!m.Broken) m.Always(() => m.Box(frame, -h * 0.30f, h * 0.10f, deep - 0.01f, h * 0.30f, h * 0.62f, deep + 0.012f, 0, Faces.Back));
        for (int i = -1; i <= 1; i++)
        {
            float at = i * h * 0.17f, w = h * 0.06f, low = h * 0.15f, neck = h * 0.40f, tip = h * 0.57f, f = deep + 0.03f;
            if (!m.Broken) m.Always(() =>
            {
                m.Box(trim, at - w, low, deep - 0.01f, at + w, neck, f, 0, Faces.Back);
                m.Box(Coat(m, "white"), at - w, neck + 0.008f, deep - 0.01f, at + w, tip, f, 0, Faces.Back | Faces.Bottom, p => p.Y > neck + 0.02f ? p with { X = at + (p.X - at) * 0.25f } : p);
            });
        }
        if (!m.Broken) Maker.Sides(s => m.Lamp(s < 0 ? "glow_left" : "glow_right", V(s * (x + end) / 2 - x * 0.03f, h * 0.18f, z), V(s * (x + end) / 2 + x * 0.03f, h * 0.76f, z + 0.008f), Light(m), m.On("lit"), 2.5f));
        m.Use("open", new(0, rim, z), Vector3.UnitZ);
        m.Holds(new(0, h * 0.16f, 0), end * 1.8f, deep * 1.7f, rim - h * 0.16f);
        m.Weighs(260 * m.W * h * m.D, Material.Metal, hazard: Hazard.Explosive);
        m.Bump(new(-x, 0, -z), new(x, rim, z));
    }, breaks: true);

    public static readonly PropType Beacon = Type("beacon_mast", "Beacon mast", Category.Military, V(1.2f, 15, 1.2f), 480, "Seen from everywhere. The lamp on top is a node of its own.", [Lit], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H, foot = 0.35f, lamp = MathF.Min(0.7f, h * 0.06f), top = h - lamp;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        // Four corner feet, then three lengths of post, each thinner than the one below.
        m.Lump("foot", 4, () =>
        {
            m.Always(() => m.Box(frame, -r, 0, -r, r, foot, r, 0.06f, Faces.Bottom));
            for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () => m.Always(() => m.Beam(frame, new(0, foot, r * 0.86f), new(0, foot + r * 2, r * 0.36f), Vector3.UnitX, 0.10f, 0.16f)));
        });
        float[] at = [foot, foot + (top - foot) * 0.38f, foot + (top - foot) * 0.72f, top], thick = [r * 0.44f, r * 0.32f, r * 0.20f];
        for (int i = 0; i < 3; i++) m.Lump("post_" + (i + 1), 3 - i, () =>
        {
            float w = thick[i];
            m.Always(() => m.Box(hull.Shade(1 - i * 0.04f), -w, at[i], -w, w, at[i + 1], w, w * 0.4f, Faces.Top | Faces.Bottom));
            m.Always(() => m.Box(i == 1 ? trim : frame, -w * 1.35f, at[i + 1] - 0.30f, -w * 1.35f, w * 1.35f, at[i + 1], w * 1.35f, 0.03f));
        });
        // Rungs, a box to look after it, and two short aerials.
        if (m.Close && !m.Broken)
        {
            int rungs = (int)((at[2] - foot - r * 2) / 0.45f);
            for (int i = 0; i < rungs; i++) { float y = foot + r * 2 + i * 0.45f, w = y < at[1] ? thick[0] : thick[1]; if (y < at[1] - 0.35f || y > at[1]) m.Always(() => m.Box(frame, -0.18f, y, w, 0.18f, y + 0.035f, w + 0.10f, 0, Faces.Back)); }
        }
        if (!m.Broken) m.Always(() => m.Box(frame, -r * 0.34f, foot, -r * 0.80f, r * 0.34f, foot + 0.9f, -r * 0.40f, 0.03f, Faces.Bottom));
        if (m.Level < 2 && !m.Broken) Maker.Sides(s =>
        {
            m.Always(() => m.Beam(frame, new(0, at[2] + 0.4f, 0), new(s * r * 0.8f, at[2] + 0.4f, 0), Vector3.UnitY, 0.06f, 0.06f));
            m.Always(() => m.Beam(hull, new(s * r * 0.8f, at[2] + 0.1f, 0), new(s * r * 0.8f, at[2] + 1.5f, 0), Vector3.UnitZ, 0.07f, 0.07f));
        });
        // The lamp: a dark cage with the light in it.
        float c = r * 0.30f;
        if (!m.Broken) m.Lamp("lamp", V(-c, top, -c), V(c, h - 0.10f, c), Light(m), m.On("lit"), 30);
        m.Lump("hat", 0.3f, () => m.Always(() => m.Box(frame, -c * 1.3f, h - 0.10f, -c * 1.3f, c * 1.3f, h, c * 1.3f, 0.03f)));
        m.Anchor(new(0, top, 0), Vector3.UnitY);
        m.Weighs(60 * h, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-r, 0, -r), new(r, foot, r));
        m.Bump(new(-thick[0], 0, -thick[0]), new(thick[0], h, thick[0]));
    }, breaks: true, min: V(0.8f, 6, 0.8f), max: V(2, 30, 2));

    public static readonly PropType Boundary = Type("boundary_light", "Boundary light", Category.Military, V(0.1f, 0.8f, 0.1f), 40, "A post with a light on it, for a whole ring of them.", [Lit], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H, neck = h * 0.80f;
        m.Always(() => m.Box(Hull(m), -r, 0, -r, r, neck, r, 0, Faces.Bottom | Faces.Top, p => p.Y > 0.01f ? new(p.X * 0.7f, p.Y, p.Z * 0.7f) : p));
        m.Lamp("glow", V(-r * 0.85f, neck, -r * 0.85f), V(r * 0.85f, h - 0.004f, r * 0.85f), Light(m), m.On("lit"), 2.5f);
        m.Weighs(3, Material.Metal, @fixed: true);
        m.Bump(new(-r, 0, -r), new(r, h, r));
    });
}
