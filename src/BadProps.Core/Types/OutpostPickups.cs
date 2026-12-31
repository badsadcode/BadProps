using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>Things to carry off, to set off, or to stay away from.</summary>
internal static class OutpostPickups
{
    public static readonly PropType Core = Type("data_core", "Data core", Category.Military, V(0.36f, 0.52f, 0.36f), 260, "Shaped like an hourglass, with the light in its waist. The light is the node 'core'.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, foot = h * 0.26f, head = h * 0.62f, top = h * 0.86f, waist = 0.62f, r = MathF.Min(x, z) * 0.50f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("foot", 2, () =>
        {
            m.Always(() => m.Box(frame, -x, 0, -z, x, foot * 0.45f, z, m.Level < 2 ? 0.02f : 0, Faces.Bottom));
            m.Always(() => m.Box(hull, -x * 0.92f, foot * 0.45f, -z * 0.92f, x * 0.92f, foot, z * 0.92f, 0, Faces.Bottom, p => p.Y > foot * 0.7f ? new(p.X * waist, p.Y, p.Z * waist) : p));
        });
        m.Lump("glass", 1, () => m.Always(() => m.Lathe(Maker.DarkGlass, [(r * 0.92f, foot), (r * 0.92f, head)], 6, facets: true, top: m.Broken, bottom: m.Broken, open: (_, _) => false)));
        if (m.On("lit")) m.Glowing("core", new(0, (foot + head) / 2, 0), () => GlowingDrum(m, r, foot + 0.004f, head - 0.004f, 6));
        m.Lump("head", 2, () =>
        {
            m.Always(() => m.Box(hull, -x * 0.92f, head, -z * 0.92f, x * 0.92f, top - h * 0.07f, z * 0.92f, 0, Faces.Top, p => p.Y < head + 0.01f ? new(p.X * waist, p.Y, p.Z * waist) : p));
            m.Always(() => m.Box(frame, -x, top - h * 0.07f, -z, x, top, z, m.Level < 2 ? 0.015f : 0));
            m.At(Matrix4x4.CreateTranslation(0, top - 0.004f, 0), () => Handle(m, trim, x * 0.60f, h - top + 0.004f, 0.03f, Vector3.UnitY));
        });
        if (m.Level < 2 && !m.Broken) foreach (int s in (int[])[-1, 1]) foreach (int d in (int[])[-1, 1])
                    m.Always(() => m.Box(frame, s * x * 0.50f, foot * 0.9f, d * z * 0.50f, s * x * 0.60f, head * 1.02f, d * z * 0.60f, 0, Faces.Top | Faces.Bottom));
        m.Shine("light", new(0, h * 0.45f, z), m.On("lit") ? Bands.SignalColor(LightIndex(m)) : default, m.On("lit") ? 2 : 0);
        m.Grip("grip", new(0, h - 0.015f, 0), Vector3.UnitZ, Vector3.UnitX);
        m.Weighs(180 * m.W * h * m.D, Material.Metal, hazard: Hazard.Electric);
    }, breaks: true);

    private static readonly ChoiceSetting Sample = Setting.Choice("sample", "Sample", new("green", "Green"), new("amber", "Amber", 2), new("red", "Red", 2), new("blue", "Blue", 2));

    public static readonly PropType Canister = Type("sample_canister", "Sample canister", Category.Military, V(0.24f, 0.56f, 0.24f), 280, "A slim glass with a round cap on a square foot. Something from the planet glows in it. The sample is a node of its own.", [Sample, Lit], m =>
    {
        float a = MathF.Min(m.W, m.D) / 2, h = m.H, r = a * 0.80f, low = h * 0.20f, high = h * 0.72f;
        int sides = m.Level == 0 ? 12 : 8, light = Array.IndexOf(["red", "green", "blue", "amber", "white"], m.Choice("sample"));
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("foot", 2, () =>
        {
            m.Always(() => m.Box(frame, -a, 0, -a, a, h * 0.07f, a, m.Level < 2 ? 0.012f : 0, Faces.Bottom));
            m.Always(() => m.Lathe(hull, [(r, h * 0.07f), (r, low)], sides, crease: 30, top: true, bottom: m.Broken, open: (_, _) => false));
        });
        m.Lump("glass", 1, () => m.Always(() => m.Lathe(Maker.DarkGlass, [(r * 0.84f, low), (r * 0.84f, high)], sides, crease: 60, top: m.Broken, bottom: m.Broken, open: (_, _) => false)));
        if (m.On("lit")) m.Glowing("sample", new(0, (low + high) / 2, 0), () => GlowingDrum(m, r * 0.88f, low + 0.002f, Geo.Lerp(low, high, 0.72f), sides, light));
        m.Lump("cap", 2, () =>
        {
            m.Always(() => m.Lathe(hull, [(r, high), (r, h * 0.80f), (r * 0.78f, h * 0.90f), (r * 0.30f, h * 0.95f)], sides, crease: 30, top: true, bottom: true, open: (_, _) => false));
            m.Always(() => m.Box(trim, -r * 0.30f, h * 0.94f, -r * 0.30f, r * 0.30f, h, r * 0.30f, 0, Faces.Bottom));
        });
        // Three bars protect the glass.
        if (m.Level < 2 && !m.Broken) for (int i = 0; i < 3; i++) m.At(Matrix4x4.CreateRotationY(MathF.Tau * (i + 0.5f) / 3), () => m.Always(() => m.Box(frame, -a * 0.09f, low - 0.01f, r * 0.86f, a * 0.09f, high + 0.01f, r * 1.04f, 0, Faces.Top | Faces.Bottom)));
        m.Shine("light", new(0, h * 0.45f, a), m.On("lit") ? Bands.SignalColor(light) : default, m.On("lit") ? 1.5f : 0);
        m.Grip("grip", new(0, (low + high) / 2, 0), Vector3.UnitZ, Vector3.UnitY);
        m.Weighs(110 * m.W * h * m.D, Material.Glass);
    }, breaks: true);

    public static readonly PropType Cell = Type("fuel_cell", "Fuel cell", Category.Military, V(0.34f, 0.44f, 0.34f), 230, "Short and thick, with a guard on either side and a bar across the top. The larger brother of those in the fuel cell rack.", [Lit], m =>
    {
        float a = MathF.Min(m.W, m.D) / 2, h = m.H, guard = a * 0.16f, r = (a - guard * 0.5f) / 0.924f, low = h * 0.22f, high = h * 0.62f, top = h * 0.80f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("foot", 2, () => m.Always(() => Octagon(m, hull, [(r * 0.9f, 0), (r, h * 0.05f), (r, low)])));
        m.Lump("glass", 1, () => m.At(Matrix4x4.CreateRotationY(MathF.PI / 8), () => m.Always(() => m.Lathe(Maker.DarkGlass, [(r * 0.80f, low), (r * 0.80f, high)], 8, facets: true, top: m.Broken, bottom: m.Broken, open: (_, _) => false))));
        if (m.On("lit")) m.Glowing("glow", new(0, (low + high) / 2, 0), () => m.At(Matrix4x4.CreateRotationY(MathF.PI / 8), () => GlowingDrum(m, r * 0.84f, low + 0.002f, high - 0.002f, 8)));
        m.Lump("cap", 2, () =>
        {
            m.Always(() => m.Lathe(hull, [(r, high), (r, h * 0.74f), (r * 0.72f, top)], 8, facets: true, top: true, bottom: true, turn: MathF.PI / 8, open: (_, _) => false));
            m.At(Matrix4x4.CreateTranslation(0, top - 0.004f, 0), () => Handle(m, trim, a * 0.58f, h - top + 0.004f, 0.034f, Vector3.UnitY));
        });
        Maker.Sides(s => m.Lump(s < 0 ? "guard_left" : "guard_right", 0.5f, () => m.Always(() => m.Box(frame, s * a, h * 0.08f, -a * 0.26f, s * (a - guard * 1.6f), h * 0.72f, a * 0.26f, 0, s > 0 ? Faces.Left : Faces.Right))));
        // Two contacts underneath the bar show which way it goes in.
        if (m.Close && !m.Broken) Maker.Sides(s => m.Always(() => m.Box(Maker.Brass, -0.012f, top - 0.004f, s * a * 0.30f - 0.012f, 0.012f, top + 0.018f, s * a * 0.30f + 0.012f, 0, Faces.Bottom)));
        m.Shine("light", new(0, h * 0.42f, a), m.On("lit") ? Bands.SignalColor(LightIndex(m)) : default, m.On("lit") ? 2 : 0);
        m.Grip("grip", new(0, h - 0.017f, 0), Vector3.UnitZ, Vector3.UnitX);
        m.Weighs(350 * m.W * h * m.D, Material.Metal, hazard: Hazard.Explosive);
    }, breaks: true);

    public static readonly PropType Barrel = Type("explosive_barrel", "Explosive barrel", Category.Military, V(0.64f, 0.95f, 0.64f), 420, "A round barrel in a square cage, in the owner's colour with warning stripes around it. Everybody knows what happens next.", [Lit], m =>
    {
        float a = MathF.Min(m.W, m.D) / 2, h = m.H, plate = h * 0.08f, collar = h * 0.80f, top = h * 0.87f, r = a * 0.84f, mid = Geo.Lerp(plate, collar, 0.5f), band = h * 0.11f;
        int sides = m.Level == 0 ? 12 : 8;
        Finish frame = Frame(m), trim = Trim(m);
        Func<int, int, bool> all = (_, _) => false;
        m.Lump("foot", 1, () => m.Always(() => m.Box(frame, -a, 0, -a, a, plate, a, m.Level < 2 ? 0.03f : 0, Faces.Bottom)));
        m.Lump("barrel_low", 2, () => m.Always(() => m.Lathe(trim, m.Level == 0 ? [(r, plate), (r, mid - band * 1.5f), (r * 1.05f, mid - band * 1.35f), (r * 1.05f, mid - band * 1.1f), (r * 0.98f, mid - band)] : [(r, plate), (r, mid - band)], sides, crease: 30, top: m.Broken, bottom: m.Broken, open: all)));
        m.Lump("stripes", 1, () => m.Always(() => m.Lathe(Warning(m), [(r * 0.98f, mid - band), (r * 0.98f, mid + band)], sides, crease: 50, top: m.Broken, bottom: m.Broken, open: all)));
        m.Lump("barrel_high", 2, () => m.Always(() => m.Lathe(trim, m.Level == 0 ? [(r * 0.98f, mid + band), (r * 1.05f, mid + band * 1.1f), (r * 1.05f, mid + band * 1.35f), (r, mid + band * 1.5f), (r, collar)] : [(r, mid + band), (r, collar)], sides, crease: 30, top: m.Broken, bottom: m.Broken, open: all)));
        m.Lump("collar", 1, () =>
        {
            m.Always(() => m.Box(frame, -a, collar, -a, a, top, a, m.Level < 2 ? 0.03f : 0));
            // A valve with a wheel on it.
            m.Always(() => m.Box(frame.Shade(1.3f), -a * 0.16f, top - 0.004f, -a * 0.16f, a * 0.16f, h * 0.955f, a * 0.16f, 0, Faces.Bottom));
            m.Always(() => m.Lathe(trim, [(a * 0.36f, h * 0.955f), (a * 0.36f, h)], 8, facets: true, top: true, bottom: true, open: all));
        });
        if (m.Level < 2 && !m.Broken) foreach (int s in (int[])[-1, 1]) foreach (int d in (int[])[-1, 1])
                    m.Always(() => m.Box(frame, s * a * 0.80f, plate - 0.02f, d * a * 0.80f, s * a * 0.94f, collar + 0.02f, d * a * 0.94f, 0, Faces.Top | Faces.Bottom));
        if (!m.Broken) m.Lamp("glow", V(-a * 0.30f, collar + (top - collar) * 0.25f, a - 0.01f), V(a * 0.30f, collar + (top - collar) * 0.75f, a + 0.006f), Light(m), m.On("lit"), 1.5f);
        m.Weighs(280 * m.W * h * m.D, Material.Metal, hazard: Hazard.Explosive);
        m.Bump(new(-a, 0, -a), new(a, top, a));
    }, breaks: true);

    public static readonly PropType Charge = Type("demolition_charge", "Demolition charge", Category.Military, V(0.36f, 0.16f, 0.28f), 330, "Three blocks strapped to a plate, with a clock beside them. It lies flat; for a wall or a door a game turns it. Not lit, it is not armed.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, plate = h * 0.20f, high = h * 0.72f, split = x * 0.30f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Always(() => m.Box(frame, -x, 0, -z, x, plate, z, m.Level < 2 ? 0.012f : 0, Faces.Bottom));
        float from = -x * 0.94f, wide = (split - from) / 3;
        for (int i = 0; i < 3; i++) m.Always(() => m.Box(m.Painted(Bands.Plate, "sand").Shade(0.95f - i * 0.04f), from + wide * i + 0.004f, plate, -z * 0.88f, from + wide * (i + 1) - 0.004f, high, z * 0.88f, m.Level == 0 ? 0.012f : 0, Faces.Bottom));
        Maker.Sides(s => m.Always(() => m.Box(trim, from - 0.006f, plate - 0.002f, s * z * 0.34f, split + 0.002f, high + 0.006f, s * z * 0.58f, 0, Faces.Bottom)));
        // The clock: a box whose top leans towards whoever sets it.
        float l = split + 0.012f, r = x * 0.95f, back = -z * 0.80f, front = z * 0.80f, drop = h * 0.22f;
        m.Always(() => m.Box(frame.Shade(1.25f), l, plate, back, r, h, front, 0, Faces.Bottom, p => p.Y > plate + 0.01f && p.Z > 0 ? p with { Y = p.Y - drop } : p));
        Vector3 up = Vector3.Normalize(new(0, drop, back - front)), off = Vector3.Normalize(Vector3.Cross(Vector3.UnitX, up));
        float slope = new Vector2(drop, front - back).Length();
        void Flat(Finish f, float a, float b, float c, float d, float lift, float u1)
        {
            Vector3 corner = new Vector3(Geo.Lerp(l, r, a), h - drop, front) + up * slope * c + off * lift;
            m.Picture(f, corner, new((r - l) * (b - a), 0, 0), up * slope * (d - c), 0, u1);
        }
        m.Always(() => Flat(Maker.DarkGlass, 0.10f, 0.90f, 0.54f, 0.92f, 0.002f, 0.2f));
        if (m.On("lit")) m.Glowing("screen", new Vector3((l + r) / 2, h - drop, front) + up * slope * 0.73f, () => Flat(new(Bands.Screen, Vector3.One), 0.13f, 0.87f, 0.56f, 0.90f, 0.005f, 0.35f));
        if (m.Close) for (int i = 0; i < 6; i++) { float a = 0.14f + i % 3 * 0.26f, c = 0.10f + i / 3 * 0.20f; m.Always(() => Flat(i == 5 ? trim : hull, a, a + 0.19f, c, c + 0.14f, 0.003f, 0.03f)); }
        // Two wires go into the blocks, and a stub of an aerial.
        if (m.Close) Maker.Sides(s => m.Always(() => m.Rod(s > 0 ? trim : Maker.Rubber, 0.006f, new(l + 0.02f, h * 0.60f, back + 0.02f + (s + 1) * 0.012f), new(l - 0.03f, high + 0.022f, back + 0.02f + (s + 1) * 0.012f), new(split - wide * (s > 0 ? 0.5f : 1.5f), high - 0.004f, s * z * 0.10f))));
        m.Shine("light", new((l + r) / 2, h, 0), m.On("lit") ? new(0.45f, 0.95f, 0.85f) : default, m.On("lit") ? 1 : 0, Vector3.UnitY);
        m.Grip("grip", new(0, h * 0.5f, 0), Vector3.UnitZ, Vector3.UnitX);
        m.Weighs(360 * m.W * h * m.D, Material.Plastic, hazard: Hazard.Explosive);
    });
}
