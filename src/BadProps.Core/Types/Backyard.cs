using System.Numerics;
using static BadProps.Core.Types.Modern;

namespace BadProps.Core.Types;

/// <summary>Porches, yards and small shops of a village.</summary>
internal static class Backyard
{
    public static readonly PropType Hammock = Type("hammock", "Hammock", Category.Household, V(3, 1.2f, 1), 270, "Between two posts of its own, or with hooks for two trees at its ends.", [Setting.Choice("posts", "Hangs from", new("posts", "Its own posts"), new("trees", "Two trees")), Common.Paint(4, "red", "blue", "green", "orange", "white")], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, tie = h * 0.92f, r = 0.045f, end = x * 0.62f, low = h * 0.36f, half = MathF.Min(z * 0.92f, 0.5f);
        var cloth = m.Painted(Bands.Cloth);
        bool posts = m.Choice("posts") == "posts";
        if (posts) foreach (int s in (int[])[-1, 1])
        {
            m.Always(() => m.Beam(m.Wood, new(s * (x - 0.05f), 0, 0), new(s * (x - 0.05f), h, 0), Vector3.UnitZ, r * 2, r * 2));
            m.Always(() => m.Box(m.Wood, s * (x - 0.05f) - r, 0, -z, s * (x - 0.05f) + r, r * 1.5f, z, 0, Faces.Bottom));
            m.Bump(new(s < 0 ? -x : x - 0.1f, 0, -0.06f), new(s < 0 ? -x + 0.1f : x, h, 0.06f));
        }
        float hook = posts ? x - 0.05f - r : x - 0.01f;
        Vector3 At(float u, float v)
        {
            // Gathered at both ends, deep in the middle, and its edges hang higher than its middle.
            float wide = Geo.Lerp(0.18f, 1, MathF.Sin(MathF.PI * u)), a = v * 2 - 1;
            float y = Geo.Lerp(tie - h * 0.16f, low, MathF.Sin(MathF.PI * u)) + a * a * h * 0.16f * wide;
            return new((u * 2 - 1) * end, y, a * half * wide);
        }
        m.Always(() => m.Sheet(cloth, 8, 4, new(end * 2.2f, half * 2), (u, v) => At(u, 1 - v)));
        m.Always(() => m.Sheet(cloth.Shade(0.75f), 8, 4, new(end * 2.2f, half * 2), (u, v) => At(u, v) - V(0, 0.006f, 0)));
        foreach (int s in (int[])[-1, 1])
        {
            for (int i = -1; i <= 1; i++) m.Always(() => m.Tube(m.Linen, [At(s < 0 ? 0 : 1, 0.5f + i * 0.45f), new(s * Geo.Lerp(end, hook, 0.6f), tie - h * 0.03f, 0)], 0.007f, 3));
            m.Always(() => m.Tube(m.Linen, [new(s * Geo.Lerp(end, hook, 0.55f), tie - h * 0.034f, 0), new(s * hook, tie, 0)], 0.012f, 4));
            if (!posts) m.Use("hook", new(s * hook, tie, 0), Vector3.UnitX * s);
        }
        m.Weighs(posts ? 35 : 3, Material.Cloth, floats: true);
        m.Use("sleep", new(0, low, 0), Vector3.UnitX);
        m.Bump(new(-end, low - 0.03f, -half * 0.8f), new(end, low + h * 0.12f, half * 0.8f));
    }, bend: 0.2f, max: V(4.5f, 1.6f, 1.4f));

    public static readonly PropType ClothesLine = Type("clothes_line", "Clothes line", Category.Household, V(4, 2, 0.8f), 460, "Two posts with washing between them.", [Setting.Choice("washing", "Washing", new("full", "Full"), new("empty", "None"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, arm = z - 0.02f, y = h * 0.95f, r = 0.03f, post = x - 0.04f;
        var random = m.Random("washing");
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "post_left" : "post_right", 3, () => m.Always(() =>
        {
            m.Box(m.Wood, s * post - r, 0, -r, s * post + r, h, r, 0, Faces.Bottom);
            m.Box(m.Wood, s * post - r * 0.8f, y - 0.03f, -arm, s * post + r * 0.8f, y + 0.03f, arm);
        }));
        float Sag(float a) => y + 0.02f - (1 - a * a / (post * post)) * h * 0.06f;
        if (!m.Broken) foreach (int k in (int[])[-1, 1]) m.Tube(m.Linen, [.. Enumerable.Range(0, 7).Select(i => { float a = (i / 3f - 1) * post; return new Vector3(a, Sag(a), k * arm * 0.85f); })], 0.005f, 3);
        Vector3[] colors = [new(0.90f, 0.88f, 0.82f), new(0.62f, 0.22f, 0.18f), new(0.30f, 0.44f, 0.62f), new(0.85f, 0.66f, 0.28f), new(0.42f, 0.56f, 0.40f), new(0.88f, 0.60f, 0.55f)];
        int n = 0;
        if (m.Choice("washing") == "full") foreach (int k in (int[])[-1, 1]) m.Lump(k < 0 ? "washing_back" : "washing_front", 1, () =>
        {
            float at = -post * 0.90f + random.Next() * 0.2f;
            while (at < post * 0.75f && n < 12)
            {
                n++;
                float pick = random.Next(), wide = MathF.Min(pick < 0.4f ? 0.9f : 0.5f, post * 0.5f), tall = h * (pick < 0.4f ? 0.55f : random.Between(0.28f, 0.40f)), a0 = at, blow = random.Around(arm * 0.09f), fall = m.Broken ? 0.02f : 0.006f;
                if (a0 + wide > post * 0.95f) break;
                var f = new Finish(Bands.Cloth, colors[(int)(random.Next() * 5.99f)]);
                bool shirt = pick > 0.65f;
                Vector3 P(float u, float v, float lift)
                {
                    float px = a0 + wide * u;
                    // A shirt is narrow at the bottom, its sleeves stick out above.
                    if (shirt && v < 0.6f) px = a0 + wide * Geo.Lerp(0.24f, 0.76f, u);
                    return new(px, Sag(px) - (1 - v) * tall, k * arm * 0.85f + MathF.Sin(u * 5 + n) * arm * 0.04f * (1 - v) + blow * (1 - v) + lift);
                }
                if (m.Broken)
                {
                    Vector3 a = P(0, 0, 0), b = P(1, 0, 0), c = P(1, 1, 0), d = P(0, 1, 0), t = V(0, 0, fall);
                    m.Patch(f, a + t, b + t, c + t); m.Patch(f, a + t, c + t, d + t); m.Patch(f, c, b, a); m.Patch(f, d, c, a);
                    m.Patch(f, a, b, b + t, a + t); m.Patch(f, b, c, c + t, b + t); m.Patch(f, c, d, d + t, c + t); m.Patch(f, d, a, a + t, d + t);
                }
                else if (shirt)
                {
                    float[] rows = [0, 0.599f, 0.6f, 1];
                    foreach (var (v0, v1) in ((float, float)[])[(0, 0.599f), (0.6f, 1)])
                    {
                        m.Always(() => m.Patch(f, P(0, v0, 0), P(1, v0, 0), P(1, v1, 0), P(0, v1, 0)));
                        m.Always(() => m.Patch(f.Shade(0.85f), P(1, v0, -fall), P(0, v0, -fall), P(0, v1, -fall), P(1, v1, -fall)));
                    }
                }
                else
                {
                    m.Always(() => m.Sheet(f, 4, 2, new(wide, tall), (u, v) => P(u, v, 0)));
                    m.Always(() => m.Sheet(f.Shade(0.85f), 4, 2, new(wide, tall), (u, v) => P(1 - u, v, -fall)));
                }
                at += wide + random.Between(0.08f, 0.35f);
            }
        });
        if (m.Broken) m.Lump("line", 0.2f, () => m.Tube(m.Linen, [new(-post * 0.9f, Sag(post), 0), new(0, Sag(0), 0), new(post * 0.9f, Sag(post), 0)], 0.01f, 3, ends: true));
        m.Weighs(26, Material.Wood, @fixed: true);
        foreach (int s in (int[])[-1, 1]) m.Bump(new(s * post - 0.05f, 0, -0.05f), new(s * post + 0.05f, h, 0.05f));
    }, breaks: true, bend: 0.2f);

    public static readonly PropType WaterTank = Type("water_tank", "Water tank", Category.Household, V(1.1f, 1.3f, 1.1f), 430, "Plastic, for a roof.", [Common.Paint(2, "black", "blue", "white", "sand"), Setting.Switch("stand", "On a stand", false)], m =>
    {
        float h = m.H, r = MathF.Min(m.W, m.D) / 2, low = m.On("stand") ? h * 0.18f : 0, tall = h - low;
        var f = m.Painted(Bands.Plastic);
        if (m.On("stand")) m.Lump("stand", 2, () =>
        {
            float a = r * 0.68f;
            foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Always(() => m.Box(m.Wood, s * a, 0, k * a, s * (a - 0.07f), low - 0.04f, k * (a - 0.07f), 0, Faces.Bottom | Faces.Top));
            m.Always(() => m.Box(m.Wood, -r * 0.70f, low - 0.04f, -r * 0.70f, r * 0.70f, low, r * 0.70f));
        });
        // Rings press it, so that it does not bulge.
        m.Lump("tank", 5, () => m.Always(() => m.Lathe(f, [(r * 0.94f, low), (r, low + tall * 0.05f), (r, low + tall * 0.24f), (r * 0.95f, low + tall * 0.27f), (r, low + tall * 0.30f), (r, low + tall * 0.49f), (r * 0.95f, low + tall * 0.52f), (r, low + tall * 0.55f), (r, low + tall * 0.72f), (r * 0.84f, low + tall * 0.84f), (r * 0.38f, low + tall * 0.94f)], 14, crease: 55, top: true, bottom: m.Broken || low > 0)));
        m.Lump("lid", 1, () => m.Always(() => m.Pillar(f.Shade(0.85f), 0, low + tall * 0.93f, 0, r * 0.36f, tall * 0.07f, 10, 0.9f)));
        m.Lump("pipe", 0.4f, () => m.Rod(m.Molded("white"), 0.022f, new(r * 0.35f, low + tall * 0.10f, r * 0.80f), new(r * 0.35f, low + tall * 0.10f, r * 0.965f), new(r * 0.35f, low + 0.03f, r * 0.965f)));
        m.Use("water", new(r * 0.35f, low + 0.03f, r * 0.965f), -Vector3.UnitY);
        m.Weighs(MathF.PI * r * r * tall * 620, Material.Plastic, floats: true);
        m.Bump(new(-r, 0, -r), new(r, h, r), true);
        if (m.Broken && !m.On("stand")) m.Piece("piece", 1, () => m.At(Matrix4x4.CreateRotationY(0.6f) * Matrix4x4.CreateTranslation(0, low + tall * 0.4f, 0), () => m.Box(f, r * 0.80f, -tall * 0.12f, -r * 0.2f, r * 0.84f, tall * 0.12f, r * 0.2f)));
    }, breaks: true, max: V(2, 2.4f, 2));

    public static readonly PropType Antenna = Type("tv_antenna", "TV antenna", Category.Household, V(1.2f, 1.8f, 0.8f), 210, "For a roof.", [Setting.Choice("state", "State", new("straight", "Straight"), new("bent", "Bent"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, r = 0.013f, y = h * 0.90f, lean = m.Choice("state") == "bent" ? 0.10f : 0;
        Finish f = Maker.Steel.Shade(m.Random("steel").Between(0.75f, 1));
        m.Lump("foot", 2, () => { m.Box(Maker.Rust, -0.09f, 0, -0.09f, 0.09f, 0.012f, 0.09f, 0, Faces.Bottom); m.Pillar(Maker.Rust, 0, 0.01f, 0, 0.022f, 0.10f, 6); });
        m.Lump("mast", 3, () => m.Always(() => m.Rod(f, r, new(0, 0.012f, 0), new(0, h - 0.01f, 0))));
        m.Lump("boom", 2, () => m.At(Matrix4x4.CreateRotationX(lean) * Matrix4x4.CreateTranslation(0, y, 0), () => m.Always(() =>
        {
            float reach = z * 0.97f;
            m.Box(f, -0.009f, -0.009f, -reach, 0.009f, 0.009f, reach);
            // The rods get shorter towards the front.
            for (int i = 0; i < 8; i++) { if (m.Level == 2 && i % 2 == 1) continue; float at = Geo.Lerp(-reach * 0.95f, reach * 0.95f, i / 7f), w = x * Geo.Lerp(0.985f, 0.5f, i / 7f); m.Box(f, -w, -0.005f, at - 0.005f, w, 0.005f, at + 0.005f); }
        })));
        m.Lump("box", 0.5f, () => m.Box(Maker.Rubber, -0.035f, y - 0.09f, -0.05f, 0.035f, y - 0.01f, -0.01f));
        if (!m.Broken) m.Tube(Maker.Rubber, [new(0.02f, y - 0.09f, -0.03f), new(0.03f, h * 0.5f, -0.035f), new(0.02f, 0.05f, -0.03f)], 0.005f, 3);
        m.Weighs(4, Material.Metal, @fixed: true);
        m.Bump(new(-0.03f, 0, -0.03f), new(0.03f, h, 0.03f));
    }, breaks: true, bend: 0.8f);

    public static readonly PropType Sofa = Type("sofa", "Sofa", Category.Furniture, V(1.9f, 0.85f, 0.9f), 440, "For one to three people, depending on its width.", [Common.Paint(4, "brown", "green", "blue", "red", "sand", "grey"), Setting.Choice("cover", "Cover", new("cloth", "Cloth"), new("leather", "Leather"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, foot = h * 0.10f, seat = h * 0.52f, arm = MathF.Min(0.20f, m.W * 0.16f), back = -z + m.D * 0.26f, rest = h * 0.72f;
        var f = m.Painted(m.Choice("cover") == "cloth" ? Bands.Cloth : Bands.Leather);
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Box(m.Wood.Shade(0.6f), s * x * 0.94f, 0, k * z * 0.90f, s * (x * 0.94f - 0.06f), foot, k * (z * 0.90f - 0.06f), 0, Faces.Top | Faces.Bottom);
        m.Always(() => m.Box(f.Shade(0.8f), -x + arm * 0.5f, foot, -z + 0.03f, x - arm * 0.5f, seat - h * 0.16f, z - 0.03f, 0, Faces.Left | Faces.Right));
        foreach (int s in (int[])[-1, 1]) m.Always(() => m.Block(f, new(s < 0 ? -x : x - arm, foot, -z + 0.02f), new(s < 0 ? -x + arm : x, rest, z), 0.055f, Edges.AlongZ, Faces.Bottom));
        m.Always(() => m.Block(f.Shade(0.95f), new(-x + arm * 0.6f, foot, -z), new(x - arm * 0.6f, h - 0.03f, back - 0.08f), 0.05f, Edges.AlongX, Faces.Bottom));
        int n = Math.Clamp((int)MathF.Round((m.W - arm * 2) / 0.62f), 1, 4);
        float one = (m.W - arm * 2) / n;
        var random = m.Random("cushions");
        for (int i = 0; i < n; i++)
        {
            float a = -x + arm + i * one, b = a + one, sag = random.Between(0, 0.025f);
            var g = f.Shade(random.Between(0.94f, 1.05f));
            m.Always(() => m.Box(g, a + 0.004f, seat - h * 0.16f, back - 0.09f, b - 0.004f, seat - sag, z - 0.01f, 0.035f, Faces.Bottom | Faces.Back));
            m.Always(() => m.Box(g, a + 0.006f, seat - sag - 0.01f, back - 0.10f, b - 0.006f, h, back + 0.05f, 0.04f, Faces.Bottom, p => p.Y > h * 0.7f ? p with { Z = p.Z - 0.05f } : p));
            m.Use("sit", new((a + b) / 2, seat - sag, z * 0.3f), Vector3.UnitZ);
        }
        m.Weighs(26 * m.W, Material.Cloth, floats: true, hazard: Hazard.Flammable);
        m.Bump(new(-x, 0, -z), new(x, seat, z));
        m.Bump(new(-x, seat, -z), new(x, h, back));
        foreach (int s in (int[])[-1, 1]) m.Bump(new(s < 0 ? -x : x - arm, seat, back), new(s < 0 ? -x + arm : x, rest, z));
        m.Holds(new(0, seat, z * 0.25f), m.W - arm * 2, m.D * 0.6f, h);
    }, min: V(0.8f, 0.6f, 0.7f));

    public static readonly PropType Barbecue = Type("barbecue", "Barbecue", Category.Household, V(1, 1, 0.6f), 420, "Half an oil drum on legs. Its lid is the other half.", [Setting.Switch("lit", "Coal glows", true), Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, r = MathF.Min(z * 0.88f, h * 0.32f), y = h - r - 0.03f, end = x * 0.80f;
        Finish f = Maker.Rust.Shade(0.75f), steel = Maker.Steel;
        int n = m.Level == 0 ? 7 : 4;
        // Half a cylinder along X, seen from both sides.
        void Half(int up)
        {
            Vector3 P(float u, float v, float k) { float a = MathF.PI * v; return new((u * 2 - 1) * end, y + up * MathF.Sin(a) * r * k, up * -MathF.Cos(a) * r * k); }
            m.Always(() => m.Sheet(f, 1, n, new(end * 2, r * 3), (u, v) => P(u, up > 0 ? 1 - v : 1 - v, 1)));
            m.Always(() => m.Sheet(f.Shade(0.5f), 1, n, new(end * 2, r * 3), (u, v) => P(1 - u, 1 - v, 0.97f)));
            foreach (int s in (int[])[-1, 1])
            {
                Vector3[] rim = [.. Enumerable.Range(0, n + 1).Select(i => P(s < 0 ? 0 : 1, i / (float)n, 1))];
                if (s > 0) Array.Reverse(rim);
                m.Patch(f, rim);
                m.Patch(f.Shade(0.5f), [.. rim.Reverse().Select(p => p with { X = p.X - s * 0.006f })]);
            }
        }
        Half(-1);
        m.Hinged("lid", new(0, y, -r), -Vector3.UnitX, 100, m.Number("open"), () =>
        {
            Half(1);
            m.Tube(m.Wood.Shade(0.8f), [new(-end * 0.3f, y + r * 0.42f, r * 0.90f), new(-end * 0.28f, y + r * 0.44f, r * 1.05f), new(end * 0.28f, y + r * 0.44f, r * 1.05f), new(end * 0.3f, y + r * 0.42f, r * 0.90f)], 0.012f, 4);
            m.Pillar(f, end * 0.6f, y + r * 0.96f, 0, 0.028f, h - y - r * 0.96f, 7);
        });
        foreach (int s in (int[])[-1, 1])
        {
            foreach (int k in (int[])[-1, 1]) m.Always(() => m.Beam(steel, new(s * end * 0.86f, y - r * 0.55f, k * r * 0.72f), new(s * end * 1.02f, 0.012f, k * (z - 0.03f)), Vector3.UnitX, 0.03f, 0.03f));
            m.Beam(steel, new(s * end * 0.98f, h * 0.18f, -z * 0.80f), new(s * end * 0.98f, h * 0.18f, z * 0.80f), Vector3.UnitX, 0.025f, 0.02f);
        }
        m.Box(m.Wood, end + 0.004f, y - 0.03f, -r * 0.7f, x, y - 0.005f, r * 0.7f);
        m.Box(m.Wood, -end - 0.004f, y - 0.03f, -r * 0.7f, -x, y - 0.005f, r * 0.7f);
        // Coal, and the grill above it.
        float coal = y - r * 0.45f, wide = r * 0.80f;
        m.Always(() => m.Box(Maker.Rubber.Shade(1.5f), -end + 0.01f, coal - 0.03f, -wide, end - 0.01f, coal, wide, 0, Faces.All & ~Faces.Top));
        if (m.On("lit")) m.Glowing("glow", new(0, coal, 0), () => { for (int i = 0; i < 6; i++) { float a = (i - 2.5f) * end * 0.3f, b = (i % 2 - 0.5f) * wide * 0.8f; m.Picture(new(Bands.Signal, new Vector3(0.95f, 0.60f, 0.45f)), new(a - 0.05f, coal + 0.004f, b + 0.04f), new(0.10f, 0, 0), new(0.02f, 0, -0.08f), i % 3 == 0 ? 0.05f : 0.65f, i % 3 == 0 ? 0.15f : 0.75f); } });
        m.Shine("light", new(0, y, 0), m.On("lit") ? new Vector3(1, 0.45f, 0.12f) : default, m.On("lit") ? 2 : 0);
        if (m.Close) for (int i = 0; i < 9; i++) { float a = (i / 4f - 1) * end * 0.94f; m.Tube(steel, [new(a, y - 0.03f, -r * 0.95f), new(a, y - 0.03f, r * 0.95f)], 0.004f, 3); }
        m.Weighs(32 * m.W * h * m.D / 0.6f, Material.Metal);
        m.Use("open", new(0, h * 0.8f, z), Vector3.UnitZ);
        m.Holds(new(0, y - 0.02f, 0), end * 1.8f, r * 1.8f, r);
        m.Bump(new(-x, 0, -z * 0.8f), new(x, h, z * 0.8f));
    });

    public static readonly PropType Bicycle = Type("bicycle", "Bicycle", Category.Yard, V(0.6f, 1.05f, 1.75f), 900, "On its stand, leaning on a wall at its left, or lying on the ground.", [Setting.Choice("pose", "Pose", new("stand", "On its stand"), new("leaning", "Leaning"), new("lying", "Lying", 2)), Common.Paint(5, "red", "blue", "green", "black", "yellow")], m =>
    {
        // Built upright along Z, then put into its pose.
        bool lying = m.Choice("pose") == "lying";
        float length = m.D, tall = lying ? m.W * 0.96f : m.H, span = lying ? m.H : m.W, r = MathF.Min(length * 0.195f, tall * 0.33f), t = 0.017f, bar = MathF.Min(0.27f, span * (lying ? 0.45f : 0.42f));
        float lean = m.Choice("pose") switch { "leaning" => MathF.Min(0.16f, span * 0.22f / tall), "stand" => 0.05f, _ => 0 };
        if (!lying) bar = MathF.Min(0.27f, (span - MathF.Sin(lean) * tall) / 2 - 0.012f);
        float back = -length / 2 + r + 0.028f, front = length / 2 - r - 0.028f, top = tall / MathF.Max(1, MathF.Cos(lean));
        var place = lying ? Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(-m.W / 2 + 0.004f, bar + 0.012f, 0) : Matrix4x4.CreateRotationZ(lean) * Matrix4x4.CreateTranslation(MathF.Sin(lean) * tall * 0.5f, 0.004f, 0);
        Finish f = m.Painted(Bands.Paint), steel = Maker.Steel;
        m.At(place, () =>
        {
            Vector3 P(float y, float z, float x = 0) => new(x, y * top, z);
            foreach (float at in (float[])[back, front])
            {
                m.Always(() => m.Lying(true, 0, r, at, () => m.Lathe(Maker.Rubber, m.Level == 2 ? [(r, -0.016f), (r, 0.016f), (r * 0.88f, 0), (r, -0.016f)] : [(r * 0.90f, -0.012f), (r, -0.012f), (r, 0.012f), (r * 0.90f, 0.012f), (r * 0.90f, -0.012f)], 16)));
                if (m.Level < 2) for (int i = 0; i < (m.Close ? 5 : 3); i++) { float a = i * MathF.PI / (m.Close ? 5 : 3); Vector3 way = new(0, MathF.Cos(a) * r * 0.91f, MathF.Sin(a) * r * 0.91f); m.Tube(steel, [new Vector3(0, r, at) - way, new Vector3(0, r, at) + way], 0.003f, 3); }
                m.Lying(true, 0, r, at, () => m.Lathe(steel, [(0.022f, -0.05f), (0.022f, 0.05f)], 6, top: true, bottom: true));
                // A mudguard.
                if (m.Close) m.Bar(f, [.. Enumerable.Range(0, 5).Select(i => { float a = (at < 0 ? -1.5f : -1.1f) + i * 0.62f; return (new Vector3(0, r + MathF.Cos(a) * (r + 0.02f), at + MathF.Sin(a) * (r + 0.02f)), 0.045f); })], Vector3.UnitX, 0.006f);
            }
            Vector3 crank = P(0.27f, back + (front - back) * 0.42f), seat = P(0.72f, back + (front - back) * 0.27f), head = P(0.74f, front - (front - back) * 0.17f), neck = P(0.62f, front - (front - back) * 0.13f), hub = new(0, r, back), axle = new(0, r, front);
            m.Always(() => { m.Rod(f, t, crank, seat); m.Rod(f, t, crank, neck); m.Rod(f, t, Vector3.Lerp(crank, seat, 0.88f), head); m.Rod(f, t * 1.2f, neck, head); });
            foreach (int s in (int[])[-1, 1])
            {
                Vector3 o = V(s * 0.036f, 0, 0);
                m.Always(() => m.Rod(f, t * 0.65f, hub + o, crank + o * 0.4f));
                m.Rod(f, t * 0.65f, hub + o, Vector3.Lerp(crank, seat, 0.85f) + o * 0.4f);
                m.Always(() => m.Rod(f, t * 0.8f, axle + o, neck + o));
                m.Rod(steel, t * 0.6f, crank + o * 1.4f, crank + o * 1.4f + V(0, s * 0.10f, s * 0.12f));
                m.Box(Maker.Rubber, crank.X + s * 0.05f, crank.Y + s * 0.10f - 0.012f, crank.Z + s * 0.12f - 0.035f, crank.X + s * 0.13f, crank.Y + s * 0.10f + 0.012f, crank.Z + s * 0.12f + 0.035f);
            }
            m.Lying(true, 0.05f, crank.Y, crank.Z, () => m.Lathe(steel, [(0.085f, 0), (0.085f, 0.006f)], 10, top: true, bottom: true));
            if (m.Close) foreach (int s in (int[])[-1, 1]) m.Rod(Maker.Rubber, 0.005f, crank + V(0.052f, s * 0.082f, 0), hub + V(0.052f, s * 0.035f, 0));
            // Saddle, handlebar and lamp.
            Vector3 sit = P(0.86f, seat.Z - 0.04f);
            m.Always(() => m.Rod(steel, t * 0.8f, seat, sit));
            m.Always(() => m.Box(Maker.Rubber, -0.075f, sit.Y - 0.005f, sit.Z - 0.12f, 0.075f, sit.Y + 0.04f, sit.Z + 0.15f, 0, Faces.None, p => p.Z > sit.Z ? p with { X = p.X * 0.35f } : p));
            float hy = 0.965f * top;
            m.Always(() => m.Rod(steel, t * 0.8f, head, new(0, hy, head.Z - 0.02f)));
            m.Always(() => m.Rod(steel, t * 0.8f, new(-bar, hy - 0.03f, head.Z - 0.14f), new(-bar * 0.65f, hy, head.Z), new(bar * 0.65f, hy, head.Z), new(bar, hy - 0.03f, head.Z - 0.14f)));
            foreach (int s in (int[])[-1, 1]) m.Rod(Maker.Rubber, t * 1.15f, new(s * bar * 0.86f, hy - 0.018f, head.Z - 0.085f), new(s * bar, hy - 0.03f, head.Z - 0.14f));
            m.Lying(false, 0, hy - 0.09f, head.Z + 0.03f, () => m.Lathe(steel, [(0.02f, 0), (0.038f, 0.05f)], 7, top: true, bottom: true));
            // A rack for things.
            if (m.Level < 2) { float y = r * 2 + 0.05f; m.Box(steel, -0.06f, y, back - r * 0.4f, 0.06f, y + 0.012f, seat.Z); foreach (int s in (int[])[-1, 1]) m.Rod(steel, 0.005f, new(s * 0.05f, y, back - r * 0.3f), hub + V(s * 0.045f, 0, 0)); m.Holds(new(0, y + 0.012f, back), 0.2f, r, 0.4f); }
            if (m.Choice("pose") == "stand") m.Rod(steel, 0.009f, crank - V(0, 0.02f, 0.08f), new(-MathF.Min(0.19f, span * 0.3f), 0.02f, crank.Z - 0.14f));
        });
        m.Weighs(16 * length / 1.75f, Material.Metal);
        m.Bump(new(-m.W * 0.25f, 0, -length / 2), new(m.W * 0.25f, m.H * 0.75f, length / 2));
        m.Use("ride", new(0, m.H * 0.85f, 0), Vector3.UnitZ);
    }, bend: 0.15f, min: V(0.45f, 0.45f, 1.1f), max: V(1.2f, 1.2f, 2));

    public static readonly PropType TyreStack = Type("tyre_stack", "Tyres", Category.Yard, V(0.65f, 0.9f, 0.65f), 880, "One, a stack, or one with flowers in it: as many as fit.", [Setting.Choice("use", "Use", new("stack", "Old tyres"), new("pot", "A flower pot", 2))], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H;
        bool pot = m.Choice("use") == "pot";
        float bed = pot ? h * 0.42f : h;
        int n = Math.Clamp((int)MathF.Round(bed / (r * 0.62f)), 1, 6);
        float one = bed / n;
        var random = m.Random("stack");
        for (int i = 0; i < n; i++)
        {
            float off = n == 1 ? 0 : r * 0.06f, a = random.Around(off), b = random.Around(off);
            m.At(a, i * one, b, () => m.Always(() => m.Lathe(pot ? m.Coat(i % 2 == 0 ? "white" : "turquoise") : Maker.Rubber.Shade(random.Between(0.9f, 1.4f)), m.Level == 2 ? i < n - 1 ? [(r * 0.94f, 0), (r * 0.94f, one)] : [(r * 0.94f, 0), (r * 0.94f, one), (r * 0.58f, one), (r * 0.58f, 0)] : [(r * 0.58f, one * 0.06f), (r * 0.82f, 0), (r * 0.94f, one * 0.22f), (r * 0.94f, one * 0.78f), (r * 0.82f, one), (r * 0.58f, one * 0.94f), (r * 0.58f, one * 0.06f)], 11, crease: 50)));
        }
        if (pot)
        {
            m.Always(() => m.Pillar(new(Bands.Concrete, new(0.36f, 0.27f, 0.20f)), 0, bed * 0.7f, 0, r * 0.6f, bed * 0.16f, 10));
            var green = Maker.Pvc(0.22f, 0.40f, 0.17f);
            m.At(0, bed * 0.8f, 0, () => m.Always(() => m.Lathe(green, [(r * 0.3f, 0), (r * 0.66f, (h - bed) * 0.35f), (r * 0.5f, (h - bed) * 0.75f), (0, (h - bed) * 0.95f)], 8, crease: 30)));
            string[] colors = ["red", "yellow", "white"];
            if (m.Close) for (int i = 0; i < 8; i++) { float a = i * 2.4f, t = 0.3f + i % 4 * 0.15f, k = Geo.Lerp(0.66f, 0.46f, (t - 0.35f) / 0.4f); m.At(MathF.Sin(a) * r * k, bed * 0.8f + (h - bed) * t, MathF.Cos(a) * r * k, () => m.Lathe(m.Molded(colors[i % 3]), [(0, 0), (0.035f, 0.02f), (0, 0.04f)], 5)); }
        }
        m.Weighs(9 * n * r * r / 0.105f, Material.Plastic, floats: true);
        m.Bump(new(-r, 0, -r), new(r, bed, r), true);
        if (!pot) m.Holds(new(0, h, 0), r, r, 0.6f);
    }, min: V(0.45f, 0.16f, 0.45f), max: V(1.3f, 1.8f, 1.3f));

    public static readonly PropType FoodCart = Type("food_cart", "Food cart", Category.Street, V(1.8f, 2.2f, 0.9f), 720, "On two wheels, with a parasol that closes as a node of its own.", [Common.Paint(5, "red", "yellow", "blue", "green", "turquoise"), Setting.Switch("goods", "With goods", true), Setting.Switch("label", "Place for a sign", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, top = MathF.Min(h * 0.44f, 1), low = top * 0.42f, bx = x * 0.72f, bz = z * 0.80f, r = low * 0.75f;
        Finish f = m.Painted(Bands.Paint), steel = Maker.Steel;
        m.Lump("body", 4, () => m.Always(() => m.Box(f, -bx, low, -bz, bx, top - 0.03f, bz, 0, m.Broken ? Faces.None : Faces.Top)));
        m.Lump("counter", 2, () => m.Always(() => m.Box(steel, -bx - 0.03f, top - 0.03f, -bz - 0.03f, bx + 0.03f, top, bz + 0.03f)));
        m.Lump("wheels", 2, () => { foreach (int s in (int[])[-1, 1]) m.Wheel(-bx * 0.45f, r, s * (bz + 0.03f), r, 0.05f, false); });
        m.Lump("legs", 1, () => { foreach (int s in (int[])[-1, 1]) m.Box(steel, bx * 0.80f, 0, s * bz * 0.9f, bx * 0.80f + 0.04f, low, s * (bz * 0.9f - 0.04f), 0, Faces.Bottom); });
        m.Lump("handle", 1, () => m.Tube(steel, [new(bx, top * 0.80f, -bz * 0.8f), new(x - 0.02f, top * 0.86f, -bz * 0.75f), new(x - 0.02f, top * 0.86f, bz * 0.75f), new(bx, top * 0.80f, bz * 0.8f)], 0.016f, 5, ends: true));
        // A pan at one end, and trays behind a low glass.
        m.Lump("pan", 1, () => { m.Pillar(Maker.Rubber, bx * 0.60f, top, 0, MathF.Min(bz, bx * 0.3f) * 0.8f, 0.05f, 11, 1.1f); });
        if (!m.Broken)
        {
            m.Always(() => m.Tray(steel, V(-bx * 0.95f, top, -bz * 0.85f), V(bx * 0.22f, top + 0.07f, bz * 0.80f), 0.012f));
            if (m.On("goods") && m.Level < 2)
            {
                string[] colors = ["yellow", "orange", "green", "red", "brown"];
                var random = m.Random("goods");
                for (int i = 0; i < 3; i++)
                {
                    float a0 = Geo.Lerp(-bx * 0.93f, bx * 0.20f, i / 3f) + 0.01f, a1 = Geo.Lerp(-bx * 0.93f, bx * 0.20f, (i + 1) / 3f) - 0.01f;
                    var g = m.Molded(colors[(i + (int)(random.Next() * 4.9f)) % 5]);
                    m.Box(g.Shade(0.8f), a0, top + 0.02f, -bz * 0.80f, a1, top + 0.075f, bz * 0.75f, 0, Faces.Bottom);
                    if (m.Close) for (int k = 0; k < 4; k++) m.At((a0 + a1) / 2 + random.Around(0.04f), top + 0.07f, Geo.Lerp(-bz * 0.6f, bz * 0.55f, k / 3f), () => m.Lathe(g, [(0.075f, 0), (0.05f, 0.045f), (0, 0.06f)], 6));
                }
            }
        }
        // The parasol.
        float reach = MathF.Min(x, z / 0.98f) * 0.99f, rim = h * 0.84f, px = -bx * 0.05f;
        m.Lump("pole", 1, () => m.Always(() => m.Rod(m.Coat("white"), 0.018f, new(px, top - 0.01f, -bz * 0.92f), new(px, rim * 0.985f, -bz * 0.92f), new(px, h * 0.93f, 0))));
        m.Lump("parasol", 2, () => m.Loose("parasol", new(px, h * 0.93f, 0), () => m.Always(() =>
        {
            const int n = 8;
            float sx = MathF.Min(x - MathF.Abs(px), reach * 1.6f), sz = z * 0.99f;
            Vector3 tip = new(px, h - 0.01f, 0);
            Vector3 Rim(int i, float k, float y) { float a = (i + 0.5f) * MathF.Tau / n; return new(px + MathF.Sin(a) * sx * k, y, MathF.Cos(a) * sz * k); }
            for (int i = 0; i < n; i++)
            {
                var g = i % 2 == 0 ? new Finish(Bands.Cloth, m.Molded(m.Choice("color")).Tint) : m.Linen;
                Vector3 a = Rim(i, 1, rim), b = Rim(i + 1, 1, rim), c = Rim(i + 1, 1, rim - 0.09f), d = Rim(i, 1, rim - 0.09f);
                m.Patch(g, a, b, tip);
                m.Patch(g, d, c, b, a);
                Vector3 t = V(0, 0.012f, 0);
                if (m.Broken) { m.Patch(g, tip, Rim(i + 1, 1, rim - 0.09f), Rim(i, 1, rim - 0.09f)); }
                else { m.Patch(g.Shade(0.7f), tip - t, b - t, a - t); m.Patch(g.Shade(0.7f), Rim(i, 0.99f, rim), Rim(i + 1, 0.99f, rim), Rim(i + 1, 0.99f, rim - 0.09f), Rim(i, 0.99f, rim - 0.09f)); }
            }
        })));
        if (m.On("label")) m.Blank("label", new(0, (top - low) * 0.55f, 0), new(-bx * 0.6f, low + (top - low) * 0.18f, bz + 0.003f), new(bx * 0.6f, low + (top - low) * 0.18f, bz + 0.003f));
        m.Weighs(85 * m.W * m.D / 1.62f, Material.Metal);
        m.Bump(new(-bx, 0, -z), new(bx, top, z));
        m.Bump(new(px - 0.03f, top, -bz), new(px + 0.03f, h, -bz + 0.1f));
        m.Holds(new(bx * 0.6f, top, 0), bx * 0.6f, bz * 1.6f, h * 0.35f);
    }, breaks: true, bend: 0.25f);

    public static readonly PropType ShopShelf = Type("shop_shelf", "Shop shelf", Category.Storage, V(1, 1.8f, 0.45f), 230, "With tins and packets, or empty.", [Setting.Choice("goods", "Goods", new("full", "Full"), new("some", "Half empty"), new("empty", "Nothing")), Common.Paint(1, "white", "grey", "sand")], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.025f;
        var f = m.Painted(Bands.Paint);
        int n = Math.Clamp((int)MathF.Round(h / 0.4f), 2, 6);
        var random = m.Random("goods");
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "side_left" : "side_right", 1, () => m.Always(() => m.Box(f, s * x, 0, -z, s * (x - t), h, z * 0.92f, 0, Faces.Bottom)));
        m.Lump("back", 2, () => m.Always(() => m.Box(f, -x + t, 0.04f, -z, x - t, h - 0.02f, -z + 0.012f, 0, Faces.Left | Faces.Right)));
        for (int i = 0; i < n; i++)
        {
            float y = 0.08f + i * (h - 0.10f) / n, room = (h - 0.10f) / n - t, deep = z;
            if (m.Broken && i >= 4) break;
            m.Lump("shelf_" + (i + 1), 1, () => { m.Always(() => m.Box(f, -x + t, y, -z + 0.012f, x - t, y + t, deep, 0, Faces.Left | Faces.Right)); });
            m.Holds(new(0, y + t, 0), m.W * 0.92f, m.D * 0.85f, room);
            if (m.Broken || m.Choice("goods") == "empty") continue;
            // Blocks of goods next to each other, each with its own pictures on the front.
            float at = -x + t + 0.01f;
            for (int k = 0; k < 6 && at < x - t - 0.08f; k++)
            {
                int items = 1 + (int)(random.Next() * 2.99f);
                float tall = room * random.Between(0.50f, 0.86f), one = tall * 0.75f, wide = MathF.Min(one * items, x - t - 0.01f - at), back = random.Between(-z * 0.4f, z * 0.1f), first = (int)(random.Next() * 13.99f) / 16f;
                bool gone = m.Choice("goods") == "some" && random.Next() < 0.5f;
                if (!gone && m.Level < 2)
                {
                    float a = at, front = deep - 0.03f;
                    m.Box(m.Coat("grey").Shade(0.9f), a, y + t, back, a + wide, y + t + tall, front, 0, Faces.Bottom | Faces.Front | Faces.Back);
                    m.Front(new(Bands.Goods, Vector3.One), a, y + t, a + wide, y + t + tall, front, first, first + wide / one / 16);
                }
                at += wide + 0.012f;
            }
        }
        if (m.Broken && n >= 1) m.Lump("top", 0.5f, () => m.Box(f, -x + t, h - 0.02f, -z, x - t, h, -z * 0.5f));
        else m.Box(f, -x + t, h - 0.02f, -z, x - t, h, -z * 0.5f, 0, Faces.Left | Faces.Right);
        m.Weighs(38 * m.W * h / 1.8f, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, h, z));
    }, breaks: true, max: V(1.6f, 2.4f, 0.7f));
}
