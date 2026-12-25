using System.Numerics;

namespace BadProps.Core.Types;

internal static class Lights
{
    private static readonly Vector3 Warm = new(1, 0.62f, 0.27f);

    public static readonly PropType Candle = new("candle", "Candle", Category.Lighting)
    {
        About = "On a dish, in a stick, in a sconce on the wall, or several on an iron stand.",
        Mounts = [Mount.Surface, Mount.Wall, Mount.Floor], Size = new(0.12f, 0.20f, 0.12f), OtherSizes = [(Mount.Wall, new(0.16f, 0.36f, 0.16f)), (Mount.Floor, new(0.40f, 1.45f, 0.40f))],
        Min = new(0.05f, 0.08f, 0.05f), Max = new(0.7f, 2.0f, 0.7f), Budget = 560, Aliases = ["candle_stand", "candlestick"],
        Settings =
        [
            Setting.Choice("holder", "Holder", new("dish", "Dish with a ring", 0, 0.6f), new("stick", "Candlestick", 0.4f), new("stubs", "Stubs of wax", 0, 0.25f)), Setting.Number("arms", "Arms of the stand", 3, 1, 5, 1), Setting.Switch("lit", "Lit", true), Common.Metal,
        ],
        Make = m =>
        {
            if (m.Mount == Mount.Wall) Sconce(m); else if (m.Mount == Mount.Floor) Stand(m); else Table(m);
        },
    };

    /// <summary>A candle with its flame, together <paramref name="room"/> high.</summary>
    private static void Lit(Maker m, string name, Vector3 at, float room, float radius, float range = 4, int sides = 7)
    {
        bool lit = m.On("lit");
        float flame = lit ? MathF.Min(0.07f, room * 0.36f) : radius * 0.45f, wax = room - flame;
        m.Candle(at, wax, radius, sides);
        if (lit) m.Flame(name, at + new Vector3(0, wax, 0), flame, range); else m.Shine("light", at + new Vector3(0, room, 0), Vector3.Zero, 0);
    }

    private static void Table(Maker m)
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H;
        switch (m.Choice("holder"))
        {
            case "dish":
                // The ring sticks out to the left; the dish makes room for it.
                float dish = r * 0.86f, x = m.W / 2 - dish;
                m.At(x, 0, 0, () =>
                {
                    m.Lathe(m.Metal, [(dish * 0.72f, 0), (dish, h * 0.09f), (dish * 0.93f, h * 0.09f), (dish * 0.68f, h * 0.02f), (r * 0.30f, h * 0.025f), (r * 0.28f, h * 0.16f), (r * 0.2f, h * 0.16f)], 12, crease: 45);
                    if (m.Close) m.Tube(m.Metal, [new(-dish * 0.93f, h * 0.07f, 0), new(-dish * 1.05f, h * 0.15f, 0), new(-dish * 1.0f, h * 0.24f, 0), new(-dish * 0.72f, h * 0.20f, 0), new(-dish * 0.74f, h * 0.05f, 0)], r * 0.05f, 4);
                    Lit(m, "flame", new(0, h * 0.03f, 0), h * 0.97f, r * 0.235f);
                });
                break;
            case "stick":
                float foot = r * 0.94f, stem = h * 0.46f;
                m.Lathe(m.Metal, [(foot, 0), (foot * 0.96f, h * 0.03f), (foot * 0.42f, h * 0.09f), (r * 0.17f, h * 0.16f), (r * 0.33f, h * 0.23f), (r * 0.15f, h * 0.30f), (r * 0.20f, stem * 0.9f), (r * 0.62f, stem), (r * 0.58f, stem + h * 0.015f), (r * 0.2f, stem - h * 0.01f)], 10, crease: 60);
                Lit(m, "flame", new(0, stem - h * 0.012f, 0), h - stem + h * 0.012f, r * 0.22f);
                break;
            default:
                m.Lathe(m.Wax, [(r * 0.95f, 0), (r * 0.80f, h * 0.035f), (0, h * 0.05f)], 9, crease: 90, warp: p => { float a = MathF.Atan2(p.X, p.Z), s = 1 - 0.12f * (1 + MathF.Sin(a * 3 + 1)); return new(p.X * s, p.Y, p.Z * s); });
                Lit(m, "flame", new(-r * 0.1f, h * 0.02f, -r * 0.18f), h * 0.98f, r * 0.27f);
                Lit(m, "flame_2", new(r * 0.42f, h * 0.02f, r * 0.10f), h * 0.66f, r * 0.24f);
                Lit(m, "flame_3", new(-r * 0.22f, h * 0.02f, r * 0.45f), h * 0.48f, r * 0.25f);
                break;
        }
    }

    private static void Sconce(Maker m)
    {
        float h = m.H, d = m.D, w = m.W, plate = w * 0.32f, r = MathF.Min(w * 0.36f, d * 0.32f), z = d - r, y = -h * 0.10f;
        m.Lathe(m.Metal, [(1, 0), (0.9f, 0.008f), (0, 0.012f)], 10, crease: 60, warp: p => new(p.X * plate, -h * 0.18f - p.Z * h * 0.31f, p.Y));
        m.Tube(m.Metal, [new(0, -h * 0.30f, 0.008f), new(0, -h * 0.36f, z * 0.45f), new(0, -h * 0.30f, z * 0.9f), new(0, y - h * 0.02f, z)], w * 0.055f, 5);
        m.At(0, y, z, () => m.Lathe(m.Metal, [(r * 0.3f, -h * 0.03f), (r, h * 0.02f), (r * 0.9f, h * 0.02f), (r * 0.35f, -h * 0.004f)], 10, crease: 50, top: true));
        Lit(m, "flame", new(0, y - h * 0.004f, z), h / 2 - y, r * 0.42f);
    }

    private static void Stand(Maker m)
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H, ring = h * 0.80f, thick = MathF.Min(0.016f, r * 0.09f);
        for (int i = 0; i < 3; i++)
            m.At(Matrix4x4.CreateRotationY(MathF.Tau * i / 3), () => m.Tube(m.Metal, [new(0, h * 0.20f, 0), new(0, h * 0.11f, r * 0.42f), new(0, h * 0.045f, r * 0.72f), new(0, thick * 0.9f, r * 0.94f)], thick * 0.85f, 4));
        m.Lathe(m.Metal, [(thick, h * 0.14f), (thick * 2.1f, h * 0.20f), (thick, h * 0.24f), (thick * 0.9f, h * 0.48f), (thick * 2, h * 0.51f), (thick * 0.9f, h * 0.54f), (thick * 0.9f, ring)], 6, true, 90);
        int arms = (int)m.Number("arms");
        if (arms == 1) { Top(default, "flame"); return; }
        for (int i = 0; i < arms; i++)
        {
            float a = MathF.Tau * i / arms;
            Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a)), end = way * r * 0.76f;
            m.Tube(m.Metal, [new(0, ring - h * 0.05f, 0), way * r * 0.38f + new Vector3(0, ring - h * 0.085f, 0), way * r * 0.70f + new Vector3(0, ring - h * 0.05f, 0), end + new Vector3(0, ring, 0)], thick * 0.7f, 4);
            Top(end, i == 0 ? "flame" : "flame_" + (i + 1));
        }

        void Top(Vector3 at, string name)
        {
            float cup = r * 0.21f;
            m.At(at.X, ring, at.Z, () => m.Lathe(m.Metal, [(cup * 0.3f, -0.004f), (cup, 0.014f), (cup * 0.85f, 0.014f)], 8, crease: 60, top: true));
            Lit(m, name, new(at.X, ring + 0.005f, at.Z), h - ring - 0.005f, cup * 0.55f, 5, 6);
        }
    }

    public static readonly PropType Lantern = new("lantern", "Lantern", Category.Lighting)
    {
        About = "Horn windows around a candle. Stands, hangs from a chain or on a bracket.",
        Mounts = [Mount.Surface, Mount.Ceiling, Mount.Wall, Mount.Floor], Size = new(0.18f, 0.36f, 0.18f), OtherSizes = [(Mount.Ceiling, new(0.22f, 0.8f, 0.22f)), (Mount.Wall, new(0.20f, 0.52f, 0.36f))],
        Min = new(0.09f, 0.16f, 0.09f), Max = new(0.6f, 2.5f, 0.7f), Budget = 300,
        Settings = [Setting.Choice("style", "Style", new("square", "Square frame"), new("round", "Round", 0.4f)), Setting.Switch("lit", "Lit", true), Common.Metal, Common.Wood],
        Make = m =>
        {
            float w = MathF.Min(m.W, m.Mount == Mount.Wall ? m.D * 0.62f : m.D), body = MathF.Min(w * 2, m.Mount is Mount.Ceiling or Mount.Wall ? m.H * 0.78f : m.H);
            switch (m.Mount)
            {
                case Mount.Ceiling:
                    m.Lathe(m.Metal, [(0.018f, -0.03f), (0.032f, -0.004f), (0.032f, 0)], 7);
                    m.Chain(m.Metal, new(0, -0.024f, 0), new(0, -m.H + body - 0.008f, 0), MathF.Min(0.026f, w * 0.14f));
                    m.At(0, -m.H, 0, () => Body(m, w, body));
                    break;
                case Mount.Wall:
                    float top = m.H / 2, z = m.D - w / 2, arm = top - m.H * 0.09f, thick = MathF.Min(0.02f, w * 0.1f);
                    m.Block(m.Metal, new(-w * 0.15f, top - m.H * 0.52f, 0), new(w * 0.15f, top, 0.012f), 0.004f, Edges.Front, Faces.Back, 1);
                    m.Beam(m.Metal, new(0, arm, 0.01f), new(0, arm, z + w * 0.12f), Vector3.UnitY, thick, thick, thick * 0.2f, Edges.AlongX, Faces.Left);
                    m.Tube(m.Metal, [new(0, top - m.H * 0.46f, 0.01f), new(0, top - m.H * 0.34f, z * 0.22f), new(0, top - m.H * 0.18f, z * 0.38f), new(0, arm, z * 0.72f)], thick * 0.45f, 4);
                    float gap = MathF.Max(0.01f, arm + m.H / 2 - body);
                    m.At(0, arm - gap - body, z, () => Body(m, w, body));
                    m.Tube(m.Metal, [new(0, arm - thick / 2, z), new(0, arm - gap - 0.012f, z)], thick * 0.3f, 3);
                    break;
                default: Body(m, w, m.H); break;
            }
        },
    };

    private static void Body(Maker m, float w, float h)
    {
        bool lit = m.On("lit"), round = m.Choice("style") == "round";
        float x = w / 2, foot = h * 0.07f, eaves = h * 0.62f, peak = h * 0.83f, post = w * 0.09f, inner = x * 0.86f;
        var pane = lit ? new Finish(Bands.Pane, Vector3.One) : new Finish(Bands.Wax, new(0.72f, 0.56f, 0.34f));
        var frame = m.Metal == m.Iron && m.Wealth < 0.35f ? m.Wood : m.Metal;
        if (round)
        {
            m.Lathe(frame, [(x, 0), (x, foot), (inner, foot * 1.25f)], 10, crease: 30);
            m.Lathe(pane, [(inner * 0.95f, foot), (inner * 0.95f, eaves)], 10);
            for (int i = 0; i < 5; i++) { float a = MathF.Tau * (i + 0.5f) / 5; m.Beam(frame, new(MathF.Sin(a) * inner, foot, MathF.Cos(a) * inner), new(MathF.Sin(a) * inner, eaves, MathF.Cos(a) * inner), new(MathF.Sin(a), 0, MathF.Cos(a)), post, post, 0, Edges.None, Faces.Left | Faces.Right | Faces.Bottom); }
            m.Lathe(m.Metal, [(inner, eaves - h * 0.02f), (x, eaves), (x * 0.92f, eaves + h * 0.02f), (x * 0.36f, peak - h * 0.05f), (x * 0.36f, peak), (0, peak + h * 0.03f)], 10, crease: 40);
        }
        else
        {
            m.Block(frame, new(-x, 0, -x), new(x, foot, x), foot * 0.3f, Edges.Top, Faces.None, 0);
            for (int i = 0; i < 4; i++)
                m.At(Matrix4x4.CreateRotationY(i * MathF.PI / 2), () =>
                {
                    float px = inner - post / 2;
                    m.Always(() => m.Picture(pane, new(-px, foot, px + post * 0.1f), new(px * 2, 0, 0), new(0, eaves - foot, 0), 0.25f * i, 0.25f * (i + 1)));
                    m.Block(frame, new(px - post / 2, foot, px - post / 2), new(px + post / 2, eaves, px + post / 2), 0, Edges.None, Faces.Top | Faces.Bottom | Faces.Left | Faces.Back, 1);
                    // The bars across the window.
                    if (m.Close) m.Block(frame, new(-px, Geo.Lerp(foot, eaves, 0.5f) - post * 0.22f, px), new(px, Geo.Lerp(foot, eaves, 0.5f) + post * 0.22f, px + post * 0.4f), 0, Edges.None, Faces.Back | Faces.Left | Faces.Right, 0);
                });
            m.Block(frame, new(-inner, eaves - h * 0.03f, -inner), new(inner, eaves, inner), 0, Edges.None, Faces.Top, 0);
            // A roof of sheet metal with a small chimney on it.
            m.Lathe(m.Metal, [(x * 1.41f, eaves), (x * 1.41f, eaves + h * 0.012f), (x * 0.42f, peak - h * 0.05f)], 4, crease: 20, facets: true, turn: MathF.PI / 4);
            m.Lathe(m.Metal, [(x * 0.40f, peak - h * 0.055f), (x * 0.40f, peak), (0, peak + h * 0.02f)], 8, crease: 30);
        }
        float ring = (h - peak - h * 0.02f) / 2;
        m.Tube(m.Metal, [.. Enumerable.Range(0, 7).Select(i => { float a = MathF.Tau * i / 6; return new Vector3(MathF.Sin(a) * ring * 0.94f, h - ring - ring * 0.06f - MathF.Cos(a) * ring * 0.92f, 0); })], ring * 0.12f, 4);
        m.Shine("light", new(0, Geo.Lerp(foot, eaves, 0.5f), 0), lit ? Warm : Vector3.Zero, lit ? 6 : 0);
    }
}
