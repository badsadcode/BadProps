using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>Where the crew of a ship sleeps, eats and dresses. Sizes are those of the furniture in the ships of BadDerelict.</summary>
internal static class ShipQuarters
{
    public static readonly PropType Bunk = Type("bunk", "Bunk", Category.Furniture, V(2.1f, 2, 0.95f), 700, "Two beds, one above the other, between thick ends. Two drawers slide out below, and each bed has a reading lamp.", [Open, Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, side = 0.07f, inside = x - side, soft = MathF.Min(0.13f, h * 0.08f);
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), cover = Padding(m, "accent"), sheet = Padding(m, "white");
        Maker.Sides(s => m.Lump(s < 0 ? "end_left" : "end_right", 1.5f, () => m.Always(() => m.Box(hull, s * x, 0, -z, s * inside, h, z, m.Level < 2 ? 0.03f : 0, Faces.Bottom))));
        m.Lump("back", 1, () => m.Always(() => m.Box(frame.Shade(0.8f), -inside, h * 0.14f, -z, inside, h * 0.96f, -z + 0.03f, 0, Faces.Left | Faces.Right)));
        float[] beds = [h * 0.20f, h * 0.675f];
        for (int i = 0; i < 2; i++)
        {
            float y = beds[i];
            m.Lump(i == 0 ? "bed_low" : "bed_high", 2, () =>
            {
                m.Always(() => m.Box(frame, -inside, y - h * 0.05f, -z + 0.03f, inside, y, z * 0.97f, 0, Faces.Left | Faces.Right));
                m.Always(() => m.Box(sheet, -inside + 0.02f, y, -z * 0.88f, inside - 0.02f, y + soft, z * 0.86f, m.Close ? 0.03f : 0, Faces.Bottom));
                m.Always(() => m.Box(cover, -inside * 0.30f, y + 0.01f, -z * 0.90f, inside - 0.015f, y + soft + 0.02f, z * 0.90f, m.Close ? 0.02f : 0, Faces.Bottom));
                if (m.Level < 2) m.Always(() => m.Box(sheet, -inside * 0.94f, y + soft, -z * 0.55f, -inside * 0.62f, y + soft + 0.07f, z * 0.55f, m.Close ? 0.025f : 0, Faces.Bottom));
            });
            if (!m.Broken && m.Level < 2) m.Lamp(i == 0 ? "lamp_low" : "lamp_high", V(-inside * 0.92f, y + h * 0.22f, -z + 0.028f), V(-inside * 0.62f, y + h * 0.245f, -z + 0.07f), "white", m.On("lit"), 1.5f);
            m.Use("sleep", new(0, y + soft + 0.02f, 0), Vector3.UnitX);
        }
        // A rail so that nobody falls out, and rungs to get up there.
        float rail = beds[1] + soft + h * 0.07f;
        if (!m.Broken) m.Always(() => m.Box(trim, -inside, rail - 0.04f, z * 0.90f, inside * 0.36f, rail, z * 0.98f, 0, Faces.Left));
        if (m.Level < 2 && !m.Broken)
        {
            m.Always(() => m.Box(trim, inside * 0.32f, beds[1], z * 0.90f, inside * 0.36f, rail - 0.04f, z * 0.98f, 0, Faces.Top | Faces.Bottom));
            for (int i = 0; i < 3; i++) { float y = Geo.Lerp(beds[0] + soft + 0.06f, beds[1] - h * 0.05f, (i + 0.4f) / 3); m.Always(() => m.Box(trim, inside * 0.58f, y, z * 0.88f, inside, y + 0.035f, z * 0.97f, 0, Faces.Right)); }
            m.Always(() => m.Box(trim, inside * 0.56f, 0, z * 0.88f, inside * 0.60f, beds[1], z * 0.97f, 0, Faces.Top | Faces.Bottom));
        }
        m.Use("climb", new(inside * 0.8f, 0, z), -Vector3.UnitZ);
        if (!m.Broken) Maker.Sides(s => m.Sliding(s < 0 ? "drawer_left" : "drawer_right", new(s * inside * 0.5f, h * 0.07f, z * 0.9f), Vector3.UnitZ, m.D * 0.6f, m.Number("open"), () =>
        {
            float l = s < 0 ? -inside * 0.98f : inside * 0.01f, r = s < 0 ? -inside * 0.01f : inside * 0.54f, top = h * 0.135f;
            if (m.Level < 2) m.Always(() => m.Tray(frame.Shade(1.2f), V(l, 0.03f, -z * 0.7f), V(r, top, z * 0.92f), 0.02f)); else m.Always(() => m.Box(frame.Shade(1.2f), l, 0.03f, -z * 0.7f, r, top, z * 0.92f, 0, Faces.Back | Faces.Bottom | Faces.Top));
            if (m.Level < 2) m.Always(() => m.Box(trim, (l + r) / 2 - 0.10f, top * 0.62f, z * 0.91f, (l + r) / 2 + 0.10f, top * 0.80f, z * 0.95f, 0, Faces.Back));
        }));
        m.Weighs(42 * m.W * h * m.D, Material.Metal, @fixed: true);
        m.Bump(new(-x, 0, -z), new(x, beds[0] + soft, z));
        m.Bump(new(-x, beds[1] - h * 0.05f, -z), new(x, beds[1] + soft, z));
        Maker.Sides(s => m.Bump(new(MathF.Min(s * x, s * inside), 0, -z), new(MathF.Max(s * x, s * inside), h, z)));
    }, breaks: true);

    public static readonly PropType Locker = Type("trooper_locker", "Trooper's locker", Category.Storage, V(0.56f, 1.95f, 0.5f), 240, "One for each trooper, with a shelf for the helmet and a rail for the armour. A wider place gets two or three doors.", [Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, foot = h * 0.04f, head = h * 0.95f, door = z - 0.04f, t = 0.025f;
        int doors = Math.Clamp((int)MathF.Round(m.W / 0.56f), 1, 3);
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        bool shut = m.Level == 2 && m.Number("open") == 0 && !m.Broken;
        m.Lump("foot", 0.5f, () => m.Always(() => m.Box(frame, -x, 0, -z, x, foot, door, 0, Faces.Bottom)));
        m.Lump("head", 0.7f, () => m.Always(() => m.Box(frame, -x, head, -z, x, h, z, m.Level < 2 ? 0.02f : 0)));
        m.Lump("case", 3, () => { if (shut) m.Always(() => m.Box(hull, -x + 0.004f, foot, -z + 0.004f, x - 0.004f, head, door, 0, Faces.Top | Faces.Bottom | Faces.Front)); else m.Always(() => m.Shell(hull, frame, V(-x + 0.004f, foot, -z + 0.004f), V(x - 0.004f, head, door), t)); });
        float wide = m.W / doors;
        for (int i = 0; i < doors; i++)
        {
            float l = -x + wide * i, r = l + wide, mid = (l + r) / 2;
            if (i > 0 && !shut && !m.Broken) m.Always(() => m.Box(frame, l - t / 2, foot + t, -z + t, l + t / 2, head - t, door - 0.002f, 0, Faces.Top | Faces.Bottom | Faces.Back));
            if (m.Close && !m.Broken)
            {
                m.Always(() => m.Box(frame.Shade(1.3f), l + t, h * 0.76f, -z + t, r - t, h * 0.775f, door - 0.05f, 0, Faces.Left | Faces.Right | Faces.Back));
                m.Always(() => m.Box(Maker.Steel, l + t, h * 0.71f, -0.012f, r - t, h * 0.722f, 0.012f, 0, Faces.Left | Faces.Right));
            }
            m.Holds(new(mid, h * 0.775f, 0), wide - t * 3, m.D * 0.7f, head - h * 0.80f);
            m.Holds(new(mid, foot + t, 0), wide - t * 3, m.D * 0.7f, h * 0.6f);
            m.Lump("door_" + (i + 1), 1, () => m.Hinged("door_" + (i + 1), new(l + 0.006f, h / 2, door), -Vector3.UnitY, 110, m.Number("open"), () =>
            {
                m.Always(() => m.Box(hull, l + 0.006f, foot + 0.004f, door + 0.003f, r - 0.006f, head - 0.004f, z - 0.012f, m.Level < 2 ? 0.012f : 0));
                m.Always(() => m.Box(trim, l + wide * 0.14f, h * 0.60f, z - 0.016f, r - wide * 0.14f, h * 0.66f, z - 0.005f, 0, Faces.Back));
                if (m.Level < 2 && !m.Broken) m.Front(Maker.Vent, l + wide * 0.2f, h * 0.80f, r - wide * 0.2f, h * 0.90f, z - 0.009f, 0, 0.25f);
                if (m.Level < 2) m.Always(() => m.Box(frame, r - wide * 0.20f, h * 0.44f, z - 0.016f, r - wide * 0.10f, h * 0.54f, z, 0, Faces.Back));
                m.Bump(new(l, foot, door), new(r, head, z), moves: true);
            }));
        }
        m.Use("open", new(0, h / 2, z), Vector3.UnitZ);
        m.Weighs(110 * m.W * h * m.D, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, h, door));
    }, breaks: true, min: V(0.4f, 1.2f, 0.35f), max: V(1.7f, 2.4f, 0.8f), aliases: ["locker"]);

    public static readonly PropType Rack = Type("scifi_weapon_rack", "Weapon rack, sci-fi", Category.Military, V(1.6f, 2, 0.4f), 370, "Six places for rifles that stand upright, with a lamp above. The weapons come from elsewhere: 'holds' says where each one stands.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, side = 0.08f, inside = x - side, foot = h * 0.20f, bar = h * 0.66f;
        int places = Math.Max(2, (int)(inside * 2 / 0.235f));
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        Maker.Sides(s => m.Always(() => m.Box(hull, s * x, 0, -z, s * inside, h, z * 0.7f, m.Level < 2 ? 0.025f : 0, Faces.Bottom)));
        m.Always(() => m.Box(frame.Shade(0.8f), -inside, foot, -z, inside, h - 0.01f, -z + 0.05f, 0, Faces.Left | Faces.Right | Faces.Bottom));
        m.Always(() => m.Box(frame, -inside, 0, -z, inside, foot, z * 0.98f, 0, Faces.Left | Faces.Right | Faces.Bottom));
        m.Always(() => m.Box(trim, -inside, foot * 0.35f, z * 0.97f, inside, foot * 0.75f, z, 0, Faces.Left | Faces.Right | Faces.Back));
        m.Always(() => m.Box(frame, -inside, h * 0.93f, -z + 0.05f, inside, h, z * 0.7f, 0, Faces.Left | Faces.Right | Faces.Back));
        m.Always(() => m.Box(frame, -inside, bar - 0.03f, -z + 0.05f, inside, bar, -z * 0.1f, 0, Faces.Left | Faces.Right | Faces.Back));
        Downlight(m, "lamp", V(-inside * 0.9f, h * 0.915f, 0), V(inside * 0.9f, h * 0.935f, z * 0.4f), "white", m.On("lit"), 2.5f);
        // Teeth below and above keep the rifles apart.
        float step = inside * 2 / places;
        if (m.Level < 2) for (int i = 0; i <= places; i++)
            {
                float at = Math.Clamp(-inside + step * i, -inside + 0.025f, inside - 0.025f);
                m.Always(() => m.Box(Maker.Rubber, at - 0.025f, foot, -z * 0.5f, at + 0.025f, foot + 0.07f, z * 0.85f, 0, Faces.Bottom));
                m.Always(() => m.Box(Maker.Rubber, at - 0.025f, bar - 0.035f, -z * 0.12f, at + 0.025f, bar + 0.005f, z * 0.45f, 0, Faces.Back));
            }
        for (int i = 0; i < places; i++) m.Holds(new(-inside + step * (i + 0.5f), foot, z * 0.15f), step - 0.05f, m.D * 0.6f, h * 0.70f);
        m.Weighs(95 * m.W * h * m.D, Material.Metal, @fixed: true);
        m.Bump(new(-x, 0, -z), new(x, foot, z));
        m.Bump(new(-x, 0, -z), new(x, h, z * 0.7f));
    });

    public static readonly PropType Mess = Type("mess_table", "Mess table", Category.Furniture, V(1.8f, 0.75f, 1.9f), 640, "A table with stools on arms, bolted down as one piece. Without stools it fills its place with the table alone.", [Setting.Switch("stools", "Stools", true)], m =>
    {
        bool stools = m.On("stools");
        float x = m.W / 2, z = m.D / 2, h = m.H, half = stools ? z * 0.46f : z, seat = h * 0.62f, s0 = MathF.Min(0.17f, z * 0.18f), at = z - s0;
        int each = Math.Max(1, (int)MathF.Round(m.W / 0.62f));
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), soft = Padding(m, "dark");
        m.Lump("top", 3, () =>
        {
            m.Always(() => m.Box(hull, -x, h - 0.05f, -half, x, h, half, m.Level < 2 ? 0.015f : 0));
            if (m.Level < 2) m.Always(() => m.Box(trim, -x * 0.96f, h - 0.08f, -half * 0.94f, x * 0.96f, h - 0.048f, half * 0.94f, 0, Faces.Top));
        });
        Maker.Sides(s => m.Lump(s < 0 ? "leg_left" : "leg_right", 1, () =>
        {
            m.Always(() => m.Box(frame, s * x * 0.62f - 0.06f, 0, -half * 0.55f, s * x * 0.62f + 0.06f, h - 0.05f, half * 0.55f, 0, m.Level < 2 ? Faces.None : Faces.Bottom | Faces.Top));
            if (m.Level < 2) m.Always(() => m.Box(frame, s * x * 0.62f - 0.11f, 0, -half * 0.85f, s * x * 0.62f + 0.11f, 0.05f, half * 0.85f, 0, Faces.Bottom));
        }));
        if (stools) Maker.Sides(s => m.Lump(s < 0 ? "stools_back" : "stools_front", 1, () =>
        {
            // One beam along each side carries them, and two arms carry the beam.
            m.Always(() => m.Box(frame, -x * 0.9f, seat * 0.42f, s * at - 0.035f, x * 0.9f, seat * 0.58f, s * at + 0.035f, 0, m.Level < 2 ? Faces.None : Faces.Bottom));
            if (!m.Broken) Maker.Sides(k => m.Always(() => m.Box(frame, k * x * 0.62f - 0.035f, seat * 0.43f, s * half * 0.5f, k * x * 0.62f + 0.035f, seat * 0.57f, s * at, 0, Faces.Front | Faces.Back)));
            for (int i = 0; i < each; i++)
            {
                float cx = m.W * ((i + 0.5f) / each - 0.5f);
                if (m.Level < 2) m.Always(() => m.Box(frame, cx - 0.04f, seat * 0.55f, s * at - 0.04f, cx + 0.04f, seat - 0.06f, s * at + 0.04f, 0, Faces.Top | Faces.Bottom));
                m.Always(() => m.Box(soft, cx - s0, seat - 0.07f, s * at - s0, cx + s0, seat, s * at + s0, m.Close ? 0.03f : 0, m.Level < 2 ? Faces.None : Faces.Bottom));
                m.Use("sit", new(cx, seat, s * at), new(0, 0, -s));
            }
        }));
        m.Holds(new(0, h, 0), m.W * 0.94f, half * 1.9f, 1);
        m.Weighs(28 * m.W * h * m.D, Material.Metal, @fixed: true);
        m.Bump(new(-x, 0, -half), new(x, h, half));
        if (stools) Maker.Sides(s => m.Bump(new(-x, 0, MathF.Min(s * (at - s0), s * z)), new(x, seat, MathF.Max(s * (at - s0), s * z))));
    }, breaks: true, min: V(0.9f, 0.6f, 0.6f), max: V(3.6f, 0.95f, 2.4f));

    public static readonly PropType Vending = Type("vending_machine", "Vending machine", Category.Furniture, V(0.95f, 2, 0.75f), 310, "Snacks behind a window, a screen to pay at and a flap to take them out. No brand: there is a blank place for one above.", [Lit, Sign], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, front = z - 0.02f, back = front - 0.16f, l = -x + 0.07f, r = x * 0.42f, low = h * 0.36f, high = h * 0.86f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("body", 3, () => m.Always(() => m.Box(trim, -x, 0.04f, -z, x, h, back, 0, Faces.Bottom)));
        m.Lump("foot", 0.5f, () => m.Always(() => m.Box(frame, -x * 0.94f, 0, -z * 0.94f, x * 0.94f, 0.04f, front * 0.94f, 0, Faces.Bottom | Faces.Top)));
        // The front leaves the window open.
        m.Lump("front_low", 1, () => m.Always(() => m.Box(trim, -x, 0.04f, back, x, low, front, 0, Faces.Back)));
        m.Lump("front_side", 1, () => { m.Always(() => m.Box(trim, r, low, back, x, high, front, 0, Faces.Back | Faces.Top | Faces.Bottom)); m.Always(() => m.Box(trim, -x, low, back, l, high, front, 0, Faces.Back | Faces.Top | Faces.Bottom)); });
        m.Lump("front_high", 1, () => { m.Always(() => m.Box(trim, -x, high, back, x, h, front, 0, Faces.Back)); m.Always(() => m.Box(hull, -x * 0.92f, high + 0.03f, front - 0.004f, x * 0.92f, h - 0.03f, z, 0, Faces.Back)); });
        if (!m.Broken)
        {
            m.Always(() => m.Front(frame.Shade(0.6f), l, low, r, high, back + 0.003f, 0, 0.3f));
            string[] colors = ["white", "blue", "green", "yellow", "red"];
            var random = m.Random("goods");
            for (int row = 0; row < 4; row++)
            {
                float y = Geo.Lerp(low, high - 0.05f, row / 4f), tall = (high - 0.05f - low) / 4;
                if (m.Level < 2) m.Always(() => m.Box(frame, l, y, back, r, y + 0.015f, front - 0.03f, 0, Faces.Left | Faces.Right | Faces.Back));
                for (int i = 0; i < 4; i++)
                {
                    string color = random.Pick(colors); bool sold = random.Next() < 0.15f; float up = tall * random.Between(0.5f, 0.78f), at = Geo.Lerp(l, r, (i + 0.5f) / 4), w = (r - l) / 4 * 0.34f;
                    if (sold) continue;
                    if (m.Close) m.Always(() => m.Box(Coat(m, color), at - w, y + 0.015f, back + 0.03f, at + w, y + 0.015f + up, front - 0.05f, 0, Faces.Bottom | Faces.Back));
                    else m.Always(() => m.Front(Coat(m, color), at - w, y + 0.015f, at + w, y + 0.015f + up, front - 0.06f, 0, 0.05f));
                }
            }
            if (m.On("lit")) m.Glowing("light", new((l + r) / 2, high - 0.03f, front - 0.04f), () => m.Front(new(Bands.Signal, Vector3.One), l + 0.02f, high - 0.045f, r - 0.02f, high - 0.012f, front - 0.03f, 0.84f, 0.96f));
            float sl = r + 0.05f, sr = x - 0.06f;
            m.Always(() => m.Front(Maker.DarkGlass, sl, h * 0.62f, sr, h * 0.76f, front + 0.002f, 0, 0.1f));
            if (m.On("lit")) m.Glowing("screen", new((sl + sr) / 2, h * 0.69f, front), () => m.Front(new(Bands.Screen, Vector3.One), sl + 0.008f, h * 0.625f, sr - 0.008f, h * 0.755f, front + 0.005f, 0, 0.2f));
            if (m.Close) for (int i = 0; i < 9; i++) { float cx = Geo.Lerp(sl, sr, (i % 3 + 0.5f) / 3), cy = h * 0.58f - i / 3 * 0.05f, w = (sr - sl) / 9; m.Always(() => m.Front(hull, cx - w, cy - 0.016f, cx + w, cy + 0.016f, front + 0.003f, 0, 0.02f)); }
        }
        m.Hinged("flap", new(0, h * 0.24f, front), Vector3.UnitX, 40, 0, () => { if (!m.Broken) m.Always(() => m.Box(frame, l, h * 0.12f, front - 0.002f, r, h * 0.24f, front + 0.014f, 0, Faces.Back)); });
        if (m.On("label")) m.Blank("label", new(0, h - high - 0.08f, 0), new(-x * 0.86f, high + 0.04f, z + 0.003f), new(x * 0.86f, high + 0.04f, z + 0.003f));
        m.Shine("light", new(0, h * 0.7f, z), m.On("lit") ? new(0.9f, 0.95f, 1) : default, m.On("lit") ? 2.5f : 0, Vector3.UnitZ);
        m.Use("open", new(0, h * 0.6f, z), Vector3.UnitZ);
        m.Weighs(190 * m.W * h * m.D, Material.Metal, hazard: Hazard.Electric);
    }, breaks: true, aliases: ["vending"]);
}
