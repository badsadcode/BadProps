using System.Numerics;
using static BadProps.Core.Types.Modern;

namespace BadProps.Core.Types;

/// <summary>Furniture and household things of today. Each takes the place of an older type when that is asked for with the tag "modern".</summary>
internal static class ModernHome
{
    private static readonly Setting Color = Common.Paint(3, "white", "turquoise", "blue", "red", "green", "sand");
    private static readonly ChoiceSetting Top = Setting.Choice("top", "Top", new("wood", "Wood"), new("laminate", "Coloured"));
    private static Finish Plate(Maker m) => m.Choice("top") == "wood" ? m.Boards : m.Painted(Bands.Plastic);

    /// <summary>A type that stands in for an older one.</summary>
    internal static PropType Of(string old, string label, Category category, Vector3 size, int budget, string about, Setting[] settings, Action<Maker> make, Vector3? min = null, Vector3? max = null, Mount[]? mounts = null, float bend = 0.45f, bool joins = false)
        => Type("modern_" + old, label, category, size, budget, about, settings, make, joins: joins, bend: bend, min: min, max: max, mounts: mounts, @for: (old, "modern"));

    /// <summary>Four legs of steel tube with a frame below a top.</summary>
    private static void Legs(Maker m, Finish f, float x, float z, float y, float r)
    {
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Always(() => m.Box(f, s * x, 0, k * z, s * (x - r * 2), y, k * (z - r * 2), 0, Faces.Bottom | Faces.Top));
        foreach (int k in (int[])[-1, 1]) m.Box(f, -x + r * 2, y - r * 2.4f, k * z, x - r * 2, y, k * (z - r * 1.4f), 0, Faces.Left | Faces.Right | Faces.Top);
        foreach (int s in (int[])[-1, 1]) m.Box(f, s * x, y - r * 2.4f, -z + r * 2, s * (x - r * 1.4f), y, z - r * 2, 0, Faces.Front | Faces.Back | Faces.Top);
    }

    public static readonly PropType Table = Of("table", "Table, modern", Category.Furniture, V(1.4f, 0.75f, 0.8f), 130, "On legs of steel tube.", [Top, Color], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.028f;
        m.Always(() => m.Box(Plate(m), -x, h - t, -z, x, h, z, 0.008f));
        Legs(m, m.Coat("grey"), x - 0.05f, z - 0.05f, h - t, 0.018f);
        m.Weighs(22 * m.W * m.D, Material.Wood, floats: true);
        m.Bump(new(-x, h - 0.08f, -z), new(x, h, z));
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Bump(new(s < 0 ? -x + 0.03f : x - 0.1f, 0, k < 0 ? -z + 0.03f : z - 0.1f), new(s < 0 ? -x + 0.1f : x - 0.03f, h, k < 0 ? -z + 0.1f : z - 0.03f));
        m.Holds(new(0, h, 0), m.W * 0.95f, m.D * 0.95f, 1);
    }, max: V(3, 1.1f, 1.4f));

    public static readonly PropType Chair = Of("chair", "Chair, modern", Category.Furniture, V(0.45f, 0.85f, 0.5f), 190, "Steel tube with a seat and a back.", [Top, Color], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, r = 0.011f, seat = MathF.Min(0.45f, h * 0.54f), a = x - 0.025f;
        var steel = Maker.Steel;
        foreach (int s in (int[])[-1, 1])
        {
            // One tube: from the front foot up, back below the seat, and up to the back.
            m.Always(() => m.Rod(steel, r, new(s * a, 0, z - 0.02f), new(s * a, seat - 0.03f, z - 0.05f), new(s * a, seat - 0.035f, -z * 0.55f), new(s * a, h - 0.03f, -z + 0.03f)));
            m.Always(() => m.Rod(steel, r, new(s * a, 0, -z + 0.02f), new(s * a, seat - 0.05f, -z * 0.40f)));
        }
        m.Rod(steel, r * 0.8f, new(-a, seat * 0.3f, z - 0.03f), new(a, seat * 0.3f, z - 0.03f));
        m.Always(() => m.Box(Plate(m), -x, seat - 0.022f, -z * 0.62f, x, seat, z, 0.008f));
        m.At(Matrix4x4.CreateRotationX(-MathF.Atan2(z * 0.4f, h - seat)) * Matrix4x4.CreateTranslation(0, h, -z + 0.055f), () => m.Always(() => m.Box(Plate(m), -x, -(h - seat) * 0.55f, -0.014f, x, -0.012f, 0.004f, 0.006f)));
        m.Weighs(5, Material.Metal);
        m.Use("sit", new(0, seat, 0), Vector3.UnitZ);
        m.Bump(new(-x, 0, -z * 0.7f), new(x, seat, z));
        m.Bump(new(-x, seat, -z), new(x, h, -z * 0.5f));
    }, max: V(0.7f, 1.2f, 0.75f));

    public static readonly PropType Stool = Of("stool", "Stool, modern", Category.Furniture, V(0.36f, 0.45f, 0.36f), 220, "Round, with a cushion. In a high place it is a bar stool.", [Common.Paint(5, "red", "black", "green", "sand")], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H, pad = MathF.Min(0.06f, h * 0.14f);
        for (int i = 0; i < 4; i++) { float a = i * MathF.PI / 2 + MathF.PI / 4; Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a)); m.Always(() => m.Rod(Maker.Steel, 0.011f, way * (r - 0.013f) + V(0, 0.003f, 0), way * r * 0.62f + V(0, h - pad, 0))); }
        float ring = h * 0.35f, at = Geo.Lerp(r - 0.013f, r * 0.62f, 0.38f);
        m.At(0, ring, 0, () => m.Lathe(Maker.Steel, [(at - 0.012f, 0), (at + 0.004f, 0), (at + 0.004f, 0.014f), (at - 0.012f, 0.014f), (at - 0.012f, 0)], 12));
        m.Always(() => m.Lathe(m.Painted(Bands.Leather), [(r * 0.90f, h - pad), (r, h - pad * 0.7f), (r, h - pad * 0.35f), (r * 0.8f, h - pad * 0.05f), (0, h)], 12, crease: 50, bottom: true));
        m.Weighs(4, Material.Metal);
        m.Use("sit", new(0, h, 0), Vector3.UnitZ);
        m.Bump(new(-r, 0, -r), new(r, h, r), true);
    }, max: V(0.6f, 0.9f, 0.6f));

    public static readonly PropType Bench = Of("bench", "Bench, modern", Category.Furniture, V(1.6f, 0.45f, 0.38f), 130, "Boards on a steel frame, for a changing room or a waiting room.", [Common.Paint(2, "grey", "blue", "black", "green"), Common.Wood], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.026f;
        for (int i = 0; i < 3; i++) { float one = m.D / 3, a = -z + i * one; m.Always(() => m.Box(m.Wood, -x, h - t, a + (i > 0 ? 0.008f : 0), x, h, a + one - (i < 2 ? 0.008f : 0))); }
        foreach (int s in (int[])[-1, 1])
        {
            float a = s * (x - 0.16f);
            foreach (int k in (int[])[-1, 1]) m.Always(() => m.Box(m.Painted(Bands.Paint), a - 0.018f, 0, k * (z - 0.02f), a + 0.018f, h - t, k * (z - 0.055f), 0, Faces.Top | Faces.Bottom));
            m.Box(m.Painted(Bands.Paint), a - 0.018f, h - t - 0.035f, -z + 0.055f, a + 0.018f, h - t, z - 0.055f, 0, Faces.Front | Faces.Back | Faces.Top);
            m.Use("sit", new(s * x * 0.5f, h, 0), Vector3.UnitZ);
        }
        m.Box(m.Painted(Bands.Paint), -x + 0.17f, h * 0.35f, -0.015f, x - 0.17f, h * 0.35f + 0.03f, 0.015f, 0, Faces.Left | Faces.Right);
        foreach (int s in (int[])[-1, 1]) m.Box(m.Painted(Bands.Paint), s * (x - 0.16f) - 0.015f, h * 0.35f, -z + 0.05f, s * (x - 0.16f) + 0.015f, h * 0.35f + 0.03f, z - 0.05f, 0, Faces.Front | Faces.Back);
        m.Weighs(16 * m.W, Material.Wood, floats: true);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Holds(new(0, h, 0), m.W * 0.95f, m.D * 0.9f, 0.6f);
    }, max: V(3.2f, 0.6f, 0.6f));

    public static readonly PropType Bar = Of("bar_counter", "Bar counter, modern", Category.Furniture, V(2.4f, 1.1f, 0.7f), 330, "With shelves on the side of the barkeeper, a steel rail for feet and a tap.", [Color, Top, Setting.Switch("tap", "Beer tap", true)], m =>
    {
        // A deep place has room for the barkeeper, and shelves at its back.
        bool room = m.D > 1.1f;
        if (room) BackShelf(m);
        m.At(0, 0, room ? m.D / 2 - 0.35f : 0, () => Counter(m, room ? 0.35f : m.D / 2, room ? MathF.Min(m.H, 1.35f) : m.H));
        m.Weighs(60 * m.W, Material.Wood);
    }, max: V(5, 1.8f, 2.4f));

    private static void BackShelf(Maker m)
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, deep = 0.28f, t = 0.025f;
        var f = m.Painted(Bands.Paint);
        foreach (int s in (int[])[-1, 1]) m.Always(() => m.Box(f, s * x, 0, -z, s * (x - t), h, -z + deep, 0, Faces.Bottom));
        m.Always(() => m.Box(f.Shade(0.8f), -x + t, 0, -z, x - t, h - t, -z + 0.012f, 0, Faces.Left | Faces.Right | Faces.Bottom | Faces.Top));
        for (int i = 1; i <= 4; i++)
        {
            float y = h * i / 4;
            m.Always(() => m.Box(m.Boards, -x + t, y - t, -z + 0.012f, x - t, y, -z + deep - 0.01f, 0, Faces.Left | Faces.Right | Faces.Back));
            m.Holds(new(0, y, -z + deep / 2), m.W * 0.9f, deep * 0.8f, i == 4 ? 0.5f : h / 4 - t);
        }
        m.Bump(new(-x, 0, -z), new(x, h, -z + deep));
    }

    private static void Counter(Maker m, float z, float h)
    {
        float x = m.W / 2, top = m.On("tap") ? h * 0.80f : h, t = 0.045f, front = z - 0.12f;
        var f = m.Painted(Bands.Paint);
        m.Always(() => m.Box(Plate(m), -x, top - t, -z, x, top, z, 0.012f));
        m.Always(() => m.Box(f, -x + 0.04f, 0, front - 0.03f, x - 0.04f, top - t, front, 0, Faces.Bottom | Faces.Top));
        foreach (int s in (int[])[-1, 1]) m.Always(() => m.Box(f, s * (x - 0.04f), 0, -z + 0.04f, s * (x - 0.07f), top - t, front - 0.03f, 0, Faces.Bottom | Faces.Top | Faces.Front));
        foreach (float y in (float[])[0.10f, 0.52f]) { m.Box(m.Boards, -x + 0.07f, top * y, -z + 0.06f, x - 0.07f, top * y + 0.022f, front - 0.03f, 0, Faces.Left | Faces.Right | Faces.Front); m.Holds(new(0, top * y + 0.022f, -0.05f), m.W * 0.9f, z * 1.2f, top * 0.38f); }
        // Boards on the front, and a rail for feet.
        if (m.Close) { int n = Math.Max(3, (int)(m.W / 0.4f)); for (int i = 0; i <= n; i++) { float a = Geo.Lerp(-x + 0.06f, x - 0.06f, i / (float)n); m.Box(f.Shade(0.85f), a - 0.02f, 0.02f, front, a + 0.02f, top - t, front + 0.014f, 0, Faces.Back | Faces.Top | Faces.Bottom); } }
        m.Rod(Maker.Steel, 0.02f, new(-x + 0.08f, 0.18f, front), new(-x + 0.08f, 0.18f, z - 0.03f), new(x - 0.08f, 0.18f, z - 0.03f), new(x - 0.08f, 0.18f, front));
        if (m.On("tap"))
        {
            float a = x * 0.4f;
            m.Pillar(Maker.Steel, a, top, 0, 0.035f, (h - top) * 0.72f, 8);
            m.Lying(true, a, top + (h - top) * 0.70f, 0, () => m.Lathe(Maker.Steel, [(0.035f, -0.12f), (0.035f, 0.12f)], 8, top: true, bottom: true));
            foreach (int s in (int[])[-1, 1]) { m.Box(Maker.Rubber, a + s * 0.07f - 0.012f, top + (h - top) * 0.76f, 0.01f, a + s * 0.07f + 0.012f, h, 0.03f); m.Rod(Maker.Steel, 0.008f, new(a + s * 0.07f, top + (h - top) * 0.68f, 0), new(a + s * 0.07f, top + (h - top) * 0.60f, -0.08f), new(a + s * 0.07f, top + (h - top) * 0.45f, -0.085f)); }
        }
        m.Use("work", new(0, 0, -z - 0.25f), Vector3.UnitZ);
        m.Bump(new(-x, 0, -z), new(x, top, front));
        m.Holds(new(-x * 0.2f, top, 0), m.W * 0.7f, z * 1.8f, 1);
    }

    public static readonly PropType Bed = Of("bed", "Bed, modern", Category.Furniture, V(1, 0.8f, 2), 350, "A steel or wooden frame with a mattress. The head is at the back.", [Setting.Choice("frame", "Frame", new("steel", "Steel tube"), new("wood", "Wood")), Common.Paint(3, "white", "blue", "green", "red", "sand"), Setting.Choice("bedding", "Bedding", new("made", "Made"), new("bare", "Bare mattress"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, deck = MathF.Min(0.32f, h * 0.42f), thick = 0.16f, r = 0.017f, foot = h * 0.72f;
        bool steel = m.Choice("frame") == "steel";
        Finish f = steel ? m.Coat("grey") : m.Wood, linen = new(Bands.Cloth, new(0.90f, 0.89f, 0.84f));
        foreach (int k in (int[])[-1, 1])
        {
            float at = k * (z - r), high = k < 0 ? h : foot;
            if (steel)
            {
                m.Always(() => m.Rod(f, r, new(-x + r, 0, at), new(-x + r, high - 0.05f, at), new(-x + r + 0.05f, high - r, at), new(x - r - 0.05f, high - r, at), new(x - r, high - 0.05f, at), new(x - r, 0, at)));
                m.Rod(f, r * 0.7f, new(-x + r, deck + 0.02f, at), new(x - r, deck + 0.02f, at));
                if (m.Close) for (int i = 1; i < 6; i++) m.Tube(f, [new(-x + m.W * i / 6, deck + 0.02f, at), new(-x + m.W * i / 6, high - r, at)], r * 0.5f, 3);
            }
            else m.Always(() => m.Box(f, -x, k < 0 ? 0.08f : 0.08f, k * z, x, high, k * (z - 0.03f), 0.008f));
        }
        if (!steel) foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Box(f, s * x, 0, k * z, s * (x - 0.05f), 0.08f, k * (z - 0.05f), 0, Faces.Top | Faces.Bottom);
        foreach (int s in (int[])[-1, 1]) m.Always(() => m.Box(f, s * (x - 0.004f), deck - 0.07f, -z + 0.03f, s * (x - 0.03f), deck + 0.02f, z - 0.03f, 0, Faces.Front | Faces.Back));
        float top = deck + thick;
        m.Always(() => m.Box(linen, -x + 0.035f, deck - 0.02f, -z + 0.04f, x - 0.035f, top, z - 0.04f, 0.035f));
        if (m.Choice("bedding") == "made")
        {
            m.Always(() => m.Box(m.Painted(Bands.Cloth), -x + 0.004f, deck + 0.02f, -z + 0.55f, x - 0.004f, top + 0.03f, z - 0.035f, 0.03f, Faces.Bottom));
            m.Always(() => m.Box(linen.Shade(1.05f), -x * 0.72f, top - 0.01f, -z + 0.08f, x * 0.72f, top + 0.10f, -z + 0.46f, 0.045f, Faces.Bottom));
        }
        m.Weighs(38 * m.W, steel ? Material.Metal : Material.Wood, hazard: Hazard.Flammable);
        m.Use("sleep", new(0, top, 0), Vector3.UnitZ);
        m.Bump(new(-x, 0, -z), new(x, top, z));
        m.Bump(new(-x, 0, -z), new(x, h, -z + 0.05f));
    }, max: V(2.2f, 1.2f, 2.4f), min: V(0.7f, 0.5f, 1.4f));

    /// <summary>A door or drawer front with a small handle, and how it opens.</summary>
    private static void Door(Maker m, string name, Finish f, float x0, float x1, float y0, float y1, float front, float z, bool left)
        => m.Hinged(name, new(left ? x0 : x1, (y0 + y1) / 2, front), left ? -Vector3.UnitY : Vector3.UnitY, 110, m.Number("open"), () =>
        {
            m.Always(() => m.Box(f, x0 + 0.002f, y0, front, x1 - 0.002f, y1, z - 0.014f));
            float a = left ? x1 - 0.04f : x0 + 0.04f, mid = (y0 + y1) / 2;
            m.Box(Maker.Steel, a - 0.006f, mid - 0.06f, z - 0.014f, a + 0.006f, mid + 0.06f, z, 0, Faces.Back);
            m.Bump(new(x0, y0, front), new(x1, y1, z), moves: true);
        });

    public static readonly PropType Cupboard = Of("cupboard", "Wardrobe, modern", Category.Storage, V(1.1f, 1.9f, 0.55f), 340, "Flat doors, with shelves on one side and a bar for clothes on the other.", [Top, Color, Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.02f, front = z - 0.034f, foot = 0.06f;
        var f = Plate(m);
        m.Box(Maker.Rubber, -x + 0.02f, 0, -z, x - 0.02f, foot, front - 0.04f, 0, Faces.Top | Faces.Bottom);
        m.Shell(f, f.Shade(0.6f), V(-x, foot, -z), V(x, h, front), t);
        if (m.Level < 2)
        {
            m.Box(f.Shade(0.8f), -t / 2, foot + t, -z + t, t / 2, h - t, front - 0.01f, 0, Faces.Top | Faces.Bottom | Faces.Back);
            for (int i = 1; i < 4; i++) { float y = Geo.Lerp(foot, h, i / 4f); m.Box(f.Shade(0.8f), t / 2, y, -z + t, x - t, y + t, front - 0.02f, 0, Faces.Left | Faces.Right | Faces.Back); m.Holds(new(x / 2, y + t, 0), x * 0.9f, m.D * 0.8f, h * 0.2f); }
            m.Rod(Maker.Steel, 0.012f, new(-x + t, h - 0.12f, 0), new(-t / 2, h - 0.12f, 0));
        }
        Door(m, "door_left", f, -x, 0, foot + 0.004f, h, front, z, true);
        Door(m, "door_right", f, 0, x, foot + 0.004f, h, front, z, false);
        m.Weighs(65 * m.W * h * m.D / 1.15f, Material.Wood, floats: true);
        m.Bump(new(-x, 0, -z), new(x, h, front));
        m.Use("open", new(0, h * 0.5f, z), Vector3.UnitZ);
        m.Holds(new(0, h, 0), m.W * 0.9f, m.D * 0.8f, 0.5f);
    }, max: V(2, 2.6f, 0.8f));

    public static readonly PropType Drawers = Of("drawer_chest", "Chest of drawers, modern", Category.Storage, V(0.8f, 0.9f, 0.45f), 480, "Its drawers are hollow and slide.", [Top, Color, Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.018f, front = z - 0.034f, foot = 0.05f;
        Finish f = Plate(m), frame = m.Choice("top") == "wood" ? f : m.Molded("white");
        m.Box(Maker.Rubber, -x + 0.02f, 0, -z, x - 0.02f, foot, front - 0.03f, 0, Faces.Top | Faces.Bottom);
        m.Shell(frame, frame.Shade(0.4f), V(-x, foot, -z), V(x, h, front), t);
        int n = Math.Clamp((int)MathF.Round((h - foot) / 0.22f), 2, 6);
        for (int i = 0; i < n; i++)
        {
            float y0 = foot + t + i * (h - foot - t * 2) / n, y1 = foot + t + (i + 1) * (h - foot - t * 2) / n;
            m.Sliding("drawer_" + (i + 1), new(0, (y0 + y1) / 2, front), Vector3.UnitZ, m.D * 0.6f, m.Number("open") * (i % 2 == 0 ? 1 : 0.4f), () =>
            {
                m.Always(() => m.Box(f, -x + 0.004f, y0 + 0.002f, front, x - 0.004f, y1 - 0.002f, z - 0.014f));
                m.Box(Maker.Steel, -0.07f, y1 - 0.05f, z - 0.014f, 0.07f, y1 - 0.038f, z, 0, Faces.Back);
                if (m.Level < 2) m.Tray(frame.Shade(0.7f), V(-x + t * 1.5f, y0 + 0.01f, -z * 0.4f), V(x - t * 1.5f, y1 - 0.04f, front), 0.008f);
            });
        }
        m.Weighs(38 * m.W * h * m.D / 0.32f, Material.Wood, floats: true);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Use("open", new(0, h * 0.6f, z), Vector3.UnitZ);
        m.Holds(new(0, h, 0), m.W * 0.9f, m.D * 0.9f, 0.8f);
    }, max: V(1.6f, 1.5f, 0.7f));

    public static readonly PropType Shelf = Of("shelf", "Shelf, modern", Category.Storage, V(1, 1.8f, 0.4f), 210, "Steel, for a shed or a store room.", [Setting.Number("boards", "Shelves", 5, 2, 6, 1), Common.Paint(2, "grey", "blue", "green")], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, p = 0.035f;
        var f = m.Painted(Bands.Paint);
        // Posts of folded steel: two flat sides at each corner.
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Always(() => { m.Box(f, s * x, 0, k * z, s * (x - p), h, k * (z - 0.004f), 0, Faces.Bottom); m.Box(f, s * x, 0, k * (z - 0.004f), s * (x - 0.004f), h, k * (z - p), 0, Faces.Bottom); });
        int n = (int)m.Number("boards");
        for (int i = 0; i < n; i++)
        {
            float y = Geo.Lerp(0.08f, h - 0.04f, i / (n - 1f));
            m.Always(() => m.Box(Maker.Steel, -x + 0.005f, y - 0.03f, -z + 0.005f, x - 0.005f, y, z - 0.005f));
            m.Holds(new(0, y, 0), m.W * 0.92f, m.D * 0.9f, (h - 0.1f) / n - 0.03f);
        }
        if (m.Level < 2) foreach (int s in (int[])[-1, 1]) m.Beam(Maker.Steel, new(-s * (x - 0.03f), 0.12f, -z + 0.003f), new(s * (x - 0.03f), h - 0.1f, -z + 0.003f), Vector3.UnitZ, 0.02f, 0.004f);
        m.Weighs(24 * m.W * h / 1.8f, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, h, z));
    }, max: V(2.4f, 2.6f, 0.8f));

    public static readonly PropType Kitchen = Of("kitchen_table", "Kitchen counter", Category.Household, V(1.2f, 0.9f, 0.6f), 260, "Cupboards with a worktop. It stands next to the sink and the cooker.", [Top, Color, Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.02f, front = z - 0.05f, foot = 0.08f, slab = 0.035f;
        var f = m.Painted(Bands.Paint);
        m.Box(Maker.Rubber, -x + 0.01f, 0, -z, x - 0.01f, foot, front - 0.05f, 0, Faces.Top | Faces.Bottom);
        m.Shell(f, f.Shade(0.5f), V(-x, foot, -z), V(x, h - slab, front), t);
        m.Always(() => m.Box(m.Choice("top") == "wood" ? m.Boards : m.Coat("grey"), -x, h - slab, -z, x, h, z, 0.006f));
        if (m.Level < 2) m.Box(f.Shade(0.7f), -x + t, h * 0.45f, -z + t, x - t, h * 0.45f + t, front - 0.03f, 0, Faces.Left | Faces.Right | Faces.Back);
        int n = Math.Clamp((int)MathF.Round(m.W / 0.45f), 1, 5);
        for (int i = 0; i < n; i++) Door(m, "door_" + (i + 1), f, -x + i * m.W / n, -x + (i + 1) * m.W / n, foot + 0.004f, h - slab - 0.006f, front, z - 0.012f, i % 2 == 0);
        m.Weighs(45 * m.W, Material.Wood, floats: true);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Use("open", new(0, h * 0.5f, z), Vector3.UnitZ);
        m.Holds(new(0, h, 0), m.W * 0.95f, m.D * 0.9f, 0.6f);
        m.Holds(new(0, foot + t, 0), m.W * 0.9f, m.D * 0.8f, h * 0.3f);
    }, max: V(2.6f, 1.1f, 0.9f));

    public static readonly PropType Bucket = Of("bucket", "Bucket, modern", Category.Household, V(0.32f, 0.40f, 0.32f), 180, "Of plastic or galvanised steel.", [Setting.Choice("kind", "Kind", new("plastic", "Plastic"), new("steel", "Steel")), Common.Paint(4, "blue", "red", "green", "yellow", "black"), Setting.Choice("contents", "Contents", new("empty", "Nothing"), new("water", "Water", 0, 1))], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2 - 0.008f, h = m.H, rim = h * 0.68f;
        var f = m.Choice("kind") == "steel" ? Maker.Steel : m.Painted(Bands.Plastic);
        m.Always(() => m.Lathe(f, [(r * 0.70f, 0), (r * 0.96f, rim * 0.93f), (r, rim * 0.93f), (r, rim), (r * 0.93f, rim), (r * 0.67f, 0.012f), (0, 0.012f)], 12, crease: 40));
        if (m.Choice("contents") == "water") m.Always(() => m.At(0, rim * 0.78f, 0, () => m.Lathe(Maker.DarkGlass.Shade(0.8f), [(r * 0.90f, 0), (0, 0)], 12)));
        m.Tube(Maker.Steel, [.. Enumerable.Range(0, 7).Select(i => { float a = i * MathF.PI / 6; return new Vector3(-MathF.Cos(a) * r, rim * 0.88f + MathF.Sin(a) * (h - rim * 0.88f - 0.012f), 0); })], 0.004f, 3);
        m.Lying(true, 0, h - 0.012f, 0, () => m.Lathe(Maker.Rubber, [(0.011f, -0.045f), (0.011f, 0.045f)], 6, top: true, bottom: true));
        m.Weighs((m.Choice("kind") == "steel" ? 1.4f : 0.7f) + (m.Choice("contents") == "water" ? 9 : 0), m.Choice("kind") == "steel" ? Material.Metal : Material.Plastic, floats: m.Choice("contents") == "empty");
        m.Bump(new(-r, 0, -r), new(r, rim, r), true);
    }, mounts: [Mount.Floor, Mount.Surface]);

    public static readonly PropType Bottle = Of("bottle", "Bottle, modern", Category.Household, V(0.08f, 0.28f, 0.08f), 180, "Of glass or plastic, with a plain label.", [Setting.Choice("kind", "Kind", new("glass", "Glass"), new("plastic", "Plastic")), Setting.Choice("tint", "Colour", new("brown", "Brown"), new("green", "Green"), new("clear", "Clear"))], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H;
        bool glass = m.Choice("kind") == "glass";
        Vector3 tint = m.Choice("tint") switch { "brown" => new(0.42f, 0.24f, 0.10f), "green" => new(0.20f, 0.42f, 0.22f), _ => new(0.78f, 0.86f, 0.88f) };
        var f = new Finish(glass ? Bands.Glaze : Bands.Plastic, tint * m.Random("batch").Between(0.9f, 1.05f));
        m.Lathe(f, glass ? [(r * 0.94f, 0), (r, h * 0.03f), (r, h * 0.56f), (r * 0.42f, h * 0.74f), (r * 0.36f, h * 0.94f)] : [(r * 0.90f, 0), (r, h * 0.05f), (r, h * 0.28f), (r * 0.92f, h * 0.36f), (r, h * 0.44f), (r, h * 0.66f), (r * 0.40f, h * 0.88f), (r * 0.36f, h * 0.94f)], 9, crease: 50);
        m.Always(() => m.Lathe(glass ? Maker.Steel : m.Molded("blue"), [(r * 0.42f, h * 0.93f), (r * 0.42f, h)], 7, top: true));
        if (m.Level < 2) m.Lathe(new(Bands.Plastic, new(0.90f, 0.87f, 0.78f)), glass ? [(r * 1.0f + 0.0008f, h * 0.18f), (r + 0.0008f, h * 0.44f)] : [(r + 0.0008f, h * 0.46f), (r + 0.0008f, h * 0.64f)], 9);
        m.Weighs(glass ? 1.1f : 0.6f, glass ? Material.Glass : Material.Plastic, floats: true);
    }, mounts: [Mount.Surface, Mount.Floor], min: V(0.05f, 0.14f, 0.05f), max: V(0.16f, 0.5f, 0.16f));

    public static readonly PropType Lantern = Of("lantern", "Lantern, modern", Category.Lighting, V(0.18f, 0.34f, 0.18f), 420, "For petroleum with a wire cage, or for batteries.", [Setting.Choice("kind", "Kind", new("petrol", "Petroleum"), new("battery", "Battery")), Common.Paint(3, "red", "green", "blue", "yellow"), Lit], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2 - 0.006f, h = m.H, top;
        if (m.Choice("kind") == "petrol")
        {
            var f = m.Painted(Bands.Paint);
            top = h * 0.80f;
            m.Always(() => m.Lathe(f, [(r * 0.92f, 0), (r * 0.92f, h * 0.10f), (r * 0.55f, h * 0.17f), (r * 0.42f, h * 0.22f)], 11, crease: 40, top: true));
            m.Always(() => m.Lathe(Maker.DarkGlass.Shade(1.2f), [(r * 0.40f, h * 0.22f), (r * 0.62f, h * 0.36f), (r * 0.56f, h * 0.50f), (r * 0.36f, h * 0.60f)], 10, crease: 60));
            m.Always(() => m.Lathe(f, [(r * 0.55f, h * 0.58f), (r * 0.58f, h * 0.62f), (r * 0.34f, h * 0.70f), (r * 0.34f, top * 0.97f), (r * 0.18f, top)], 10, crease: 40, top: true, bottom: true));
            foreach (int s in (int[])[-1, 1]) m.Rod(f, 0.007f, new(s * r * 0.80f, h * 0.10f, 0), new(s * r * 0.92f, h * 0.40f, 0), new(s * r * 0.80f, h * 0.66f, 0), new(s * r * 0.30f, h * 0.72f, 0));
            if (m.On("lit")) m.Glowing("glow", new(0, h * 0.40f, 0), () => m.Lathe(new(Bands.Bulb, Vector3.One), [(r * 0.41f, h * 0.23f), (r * 0.635f, h * 0.36f), (r * 0.575f, h * 0.50f), (r * 0.37f, h * 0.60f)], 10, crease: 60));
        }
        else
        {
            var f = m.Painted(Bands.Plastic);
            top = h * 0.82f;
            m.Always(() => m.Lathe(f, [(r * 0.96f, 0), (r, h * 0.03f), (r, h * 0.22f), (r * 0.7f, h * 0.27f)], 11, crease: 40, top: true));
            m.Always(() => m.Pillar(Maker.Pvc(0.80f, 0.82f, 0.80f), 0, h * 0.26f, 0, r * 0.60f, h * 0.42f, 11));
            m.Always(() => m.Lathe(f, [(r * 0.86f, h * 0.68f), (r * 0.86f, h * 0.74f), (r * 0.5f, top)], 11, crease: 40, top: true, bottom: true));
            for (int i = 0; i < 4; i++) { float a = i * MathF.PI / 2 + MathF.PI / 4; m.Rod(f, 0.006f, new(MathF.Sin(a) * r * 0.76f, h * 0.24f, MathF.Cos(a) * r * 0.76f), new(MathF.Sin(a) * r * 0.76f, h * 0.70f, MathF.Cos(a) * r * 0.76f)); }
            m.Lying(false, 0, h * 0.12f, r * 0.96f, () => m.Lathe(Maker.Rubber, [(0.013f, 0), (0.013f, 0.010f)], 7, top: true));
            if (m.On("lit")) m.Glowing("glow", new(0, h * 0.47f, 0), () => m.Lathe(new(Bands.Bulb, Vector3.One), [(r * 0.612f, h * 0.27f), (r * 0.612f, h * 0.675f)], 11));
        }
        m.Shine("light", new(0, h * 0.42f, 0), m.On("lit") ? new Vector3(1, 0.80f, 0.52f) : default, m.On("lit") ? 6 : 0);
        m.Tube(Maker.Steel, [.. Enumerable.Range(0, 7).Select(i => { float a = i * MathF.PI / 6; return new Vector3(-MathF.Cos(a) * r * 0.6f, h * 0.74f + MathF.Sin(a) * (h * 0.26f - 0.004f), 0); })], 0.0035f, 3);
        m.Weighs(1.2f, m.Choice("kind") == "petrol" ? Material.Metal : Material.Plastic, hazard: m.Choice("kind") == "petrol" ? Hazard.Flammable : Hazard.Electric);
    }, mounts: [Mount.Surface, Mount.Floor]);
}
