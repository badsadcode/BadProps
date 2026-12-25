using System.Numerics;
using static BadProps.Core.Types.HandTool;

namespace BadProps.Core.Types;

/// <summary>Tools for fields, barns and mines.</summary>
internal static class FieldTools
{
    /// <summary>The socket of a head around the end of a handle.</summary>
    private static void Socket(Maker m, Finish f, float r, float y0, float y1) => m.Lathe(f, [(r * 1.22f, y0), (r * 1.45f, y1)], 6, true, bottom: true, warp: p => p with { Z = p.Z * 0.9f });

    public static readonly HandTool Shovel = new("shovel", "Shovel", 1.35f, 0.26f, 0.09f, 120,
        [new("round", "Pointed"), new("spade", "Spade"), new("grain", "Grain shovel", 0, 0.6f)], (m, kind, r) =>
    {
        var f = kind == "grain" ? m.Wood : Forged(m);
        float x = r.B / 2, low = -r.T / 2, rod = 0.0165f * r.S, y0 = r.L - (kind == "spade" ? 0.30f : 0.33f) * r.S, sheet = kind == "grain" ? 0.014f * r.S : 0.004f * r.S, dish = kind == "spade" ? r.T * 0.12f : r.T * 0.46f, wide = kind == "spade" ? 0.78f : 1;
        // A crossbar for the upper hand, on spades.
        if (kind == "spade") m.Block(m.Wood.Shade(1.1f), new(-0.055f * r.S, 0, -rod), new(0.055f * r.S, 0.032f * r.S, rod), 0.005f * r.S, Edges.AlongX, Faces.None, 0);
        Haft(m, rod, kind == "spade" ? 0.03f * r.S : 0, y0 + 0.02f * r.S, 0, kind == "spade" ? 1 : 1.15f);
        if (kind != "grain") Socket(m, f, rod, y0 - 0.12f * r.S, y0 + 0.03f * r.S);
        float tall = r.L - y0;
        Maker.Sides(s => m.Blade(f, kind == "round"
                ? [(new(0, y0), new(s * x * 0.80f, y0)), (new(0, y0 + tall * 0.45f), new(s * x, y0 + tall * 0.45f)), (new(0, y0 + tall * 0.80f), new(s * x * 0.70f, y0 + tall * 0.80f)), (new(0, r.L), new(0, r.L))]
                : [(new(0, y0), new(s * x * wide, y0)), (new(0, y0 + tall * 0.6f), new(s * x * wide, y0 + tall * 0.6f)), (new(0, r.L), new(s * x * wide * 0.94f, r.L))],
            sheet, sheet, warp: p =>
            {
                // Hollow, and with its tip to the front.
                float a = MathF.Abs(p.X) / x, b = (p.Y - y0) / tall;
                return p with { Z = low + sheet + p.Z + a * a * dish + (1 - b) * (1 - b) * (-low - sheet) };
            }));
    }) { Aliases = ["spade"], HeadDown = true, Hand = 0.12f, Other = 0.5f, WorksForward = true, Butt = 0.0165f };

    public static readonly HandTool Pitchfork = new("pitchfork", "Pitchfork", 1.65f, 0.25f, 0.10f, 210,
        [new("hay", "Hay fork"), new("dung", "Dung fork"), new("wooden", "Of one branch", 0, 0.35f)], (m, kind, r) =>
    {
        var f = kind == "wooden" ? m.Wood.Shade(1.1f) : Forged(m);
        float x = r.B / 2, low = -r.T / 2, rod = 0.0155f * r.S, tine = (kind == "wooden" ? 0.0115f : 0.0074f) * r.S, y0 = r.L - (kind == "dung" ? 0.34f : 0.40f) * r.S, tall = r.L - y0;
        int count = kind switch { "dung" => 4, "wooden" => 2, _ => 3 };
        Haft(m, rod, 0, y0 + (kind == "wooden" ? 0.01f * r.S : -0.01f * r.S));
        if (kind != "wooden") Socket(m, f, rod, y0 - 0.12f * r.S, y0 + 0.01f * r.S);
        for (int i = 0; i < count; i++)
        {
            float at = (i / (count - 1f) * 2 - 1) * (x - tine), belly = tall * 0.25f;
            // They leave the middle sideways, then run up in a shallow bow.
            m.Tube(f, [new(0, y0 - 0.005f * r.S, 0), new(at * 0.72f, y0 + belly * 0.3f, low * 0.42f), new(at, y0 + belly, low + tine * 1.1f), new(at, y0 + tall * 0.68f, low * 0.72f), new(at * 0.96f, r.L, -low - tine)], tine, 4, 0.35f);
        }
    }) { Aliases = ["hayfork", "hay_fork"], HeadDown = false, Hand = 0.2f, Other = 0.55f, WorksForward = true, Butt = 0.0155f };

    public static readonly HandTool Rake = new("rake", "Rake", 1.65f, 0.60f, 0.09f, 240,
        [new("hay", "Hay rake"), new("garden", "Garden rake", 0.2f)], (m, kind, r) =>
    {
        bool hay = kind == "hay";
        var f = hay ? m.Wood : Forged(m);
        float x = r.B / 2 * (hay ? 1 : 0.72f), low = -r.T / 2, rod = 0.0145f * r.S, bar = (hay ? 0.017f : 0.008f) * r.S, y = r.L - bar;
        Haft(m, rod, 0, y);
        m.Block(f, new(-x, y - bar, low), new(x, y + bar, low + bar * 2), bar * 0.3f, Edges.AlongX, Faces.None, 0);
        // Two struts keep the head of a hay rake straight.
        if (hay) Maker.Sides(s => m.Tube(m.Wood, [new(0, r.L * 0.76f, 0), new(s * x * 0.5f, y - bar, low + bar)], 0.007f * r.S, 4));
        int count = m.Level == 0 ? hay ? 9 : 10 : m.Level == 1 ? 5 : 0;
        for (int i = 0; i < count; i++)
        {
            float at = Geo.Lerp(-x, x, (i + 0.5f) / count), half = (hay ? 0.006f : 0.0045f) * r.S;
            m.Block(f, new(at - half, y - half, low + bar * 2), new(at + half, y + half, -low), 0, Edges.None, Faces.Back, 2, p => p.Z > 0 ? new(at + (p.X - at) * 0.5f, y + (p.Y - y) * 0.5f, p.Z) : p);
        }
    }) { About = "Lies with its teeth up, as everybody who ever stepped on one knows. In a place taller than wide it leans against what is behind it.", Hand = 0.2f, Other = 0.5f, WorksForward = true, Butt = 0.0145f };

    public static readonly HandTool Hoe = new("hoe", "Hoe", 1.45f, 0.20f, 0.16f, 90,
        [new("field", "Field hoe"), new("grub", "Grub hoe"), new("warren", "Pointed")], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, rod = 0.0165f * r.S, eye = -x + rod * 1.4f, tall = 0.05f * r.S, y = r.L - tall / 2, narrow = kind == "grub" ? 0.5f : 1, sheet = (kind == "grub" ? 0.012f : 0.005f) * r.S, reach = x - eye;
        Haft(m, rod, 0, r.L, eye, 1.15f, true);
        m.At(eye, 0, 0, () => m.Lathe(f, [(rod * 1.4f, r.L - tall), (rod * 1.4f, r.L - tall * 0.08f)], 6, true, bottom: true, top: true));
        // Built flat between X and Z, then set across the handle and bent towards it.
        (Vector2, Vector2) Rib(float at, float half) => (new(eye + reach * at, half * t), new(eye + reach * at, -half * t));
        m.Blade(f, kind == "warren" ? [Rib(0.1f, 0.14f), Rib(0.45f, 1), Rib(1, 0)] : [Rib(0.1f, 0.18f), Rib(0.4f, narrow * 0.9f), Rib(1, narrow)], 1, 1,
            warp: p => { float a = (p.X - eye) / reach; return new(p.X, y - a * a * reach * 0.34f + p.Z * sheet, p.Y); });
    }) { HeadDown = false, Hand = 0.2f, Other = 0.55f, Butt = 0.0165f };

    public static readonly HandTool Scythe = new("scythe", "Scythe", 1.60f, 0.86f, 0.13f, 260, [], (m, _, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, low = -r.T / 2, rod = 0.0165f * r.S, back = -x + 0.17f * r.S;
        // The snath bends twice, so that the blade lies flat on the ground while the mower stands upright.
        float Bend(float y) { float a = y / r.L; return back + MathF.Sin(a * MathF.Tau * 0.92f) * 0.055f * r.S - a * a * 0.05f * r.S; }
        m.Tube(m.Wood.Shade(1.1f), [.. Enumerable.Range(0, 7).Select(i => { float y = r.L * 0.985f * i / 6; return new Vector3(Bend(y), y, low + rod * 1.4f); })], rod, 6, 1, true);
        foreach (float at in (float[])[0.30f, 0.60f])
        {
            // The two grips stick out to the side away from the blade.
            Vector3 root = new(Bend(r.L * at), r.L * at, low + rod * 1.4f), tip = new(-x + 0.012f * r.S, r.L * at + 0.02f * r.S, r.T / 2 - 0.018f * r.S);
            m.Tube(m.Wood, [root, tip], 0.0125f * r.S, 5, 1.15f, true);
        }
        float heel = Bend(r.L * 0.96f), span = x - heel, top = r.L - 0.004f * r.S;
        // Its back is a long bow, its edge is on the inside.
        (Vector2, Vector2) Rib(float u, float wide) { Vector2 a = new(Geo.Lerp(heel - 0.02f * r.S, x, u), top - u * u * 0.22f * r.S); return (a, a + new Vector2(-0.35f * u, -1) * wide * r.S); }
        m.Blade(f, [Rib(0, 0.055f), Rib(0.12f, 0.085f), Rib(0.35f, 0.080f), Rib(0.58f, 0.068f), Rib(0.80f, 0.045f), Rib(1, 0)], 0.007f * r.S, 0, 0.18f, p => p with { Z = low + 0.006f * r.S + p.Z });
        if (m.Close) m.At(heel, 0, low + rod * 1.4f, () => m.Lathe(f, [(rod * 1.35f, r.L * 0.925f), (rod * 1.35f, r.L * 0.945f)], 6, true, top: true, bottom: true));
    }) { About = "Lies on the ground. In a place taller than wide it leans against what is behind it, blade up.", Hand = 0.30f, Other = 0.60f };

    public static readonly HandTool Sickle = new("sickle", "Sickle", 0.44f, 0.22f, 0.032f, 120,
        [new("sickle", "Sickle"), new("billhook", "Billhook")], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, grip = r.L * 0.30f, hx = kind == "sickle" ? -x * 0.35f : -x * 0.45f;
        Haft(m, t * 0.84f, 0, grip, hx, 1.18f, true);
        if (kind == "billhook")
        {
            m.Blade(f, [(new(hx - t * 0.7f, grip), new(hx + t * 0.7f, grip)), (new(hx - x * 0.32f, r.L * 0.42f), new(hx + x * 0.42f, r.L * 0.44f)), (new(hx - x * 0.40f, r.L * 0.78f), new(hx + x * 0.46f, r.L * 0.74f)), (new(hx - x * 0.22f, r.L * 0.95f), new(hx + x * 0.86f, r.L * 0.84f)), (new(hx + x * 0.55f, r.L), new(hx + x * 1.28f, r.L * 0.86f))], 0.006f * r.S, 0, 0.18f);
            return;
        }
        // Most of a circle that starts at the handle and comes back over it.
        float ry = (r.L - grip) * 0.5f, cy = r.L - ry;
        const int steps = 8;
        m.Blade(f, [.. Enumerable.Range(0, steps + 1).Select(i =>
        {
            float u = i / (float)steps, a = Geo.Lerp(-0.45f, 1.22f, u) * MathF.PI, wide = 0.030f * r.S * MathF.Sin(MathF.PI * MathF.Pow(1 - u, 0.62f) * 0.94f + 0.18f * (1 - u));
            Vector2 way = new(-MathF.Cos(a), MathF.Sin(a)), at = i == 0 ? new(hx - t * 0.4f, grip) : new Vector2(0, cy) + way * new Vector2(x, ry);
            return i == 0 ? (at, new Vector2(hx + t * 0.4f, grip)) : (at, i == steps ? at : at - way * MathF.Max(wide, 0.004f * r.S));
        })], 0.005f * r.S, 0, 0.25f);
    }) { Aliases = ["billhook"], Hand = 0.15f };

    public static readonly HandTool Flail = new("threshing_flail", "Threshing flail", 1.45f, 0.17f, 0.05f, 130, [], (m, _, r) =>
    {
        float x = r.B / 2, t = r.T / 2, rod = 0.0165f * r.S, club = t * 0.95f, left = -x + rod * 1.2f, right = x - club, y1 = r.L - 0.03f * r.S;
        Haft(m, rod, 0, y1, left, 1.15f, true);
        // The club is folded down beside the staff, held by a loop of leather.
        m.At(right, 0, 0, () => m.Lathe(m.Wood.Shade(0.85f), [(club * 0.86f, r.L * 0.36f), (club, r.L * 0.5f), (club * 0.72f, y1)], 7, true, 80, top: true, bottom: true));
        m.Tube(new(Bands.Leather, new(0.75f, 0.68f, 0.62f)), [new(left, y1 - 0.05f * r.S, rod), new(left, r.L - 0.007f * r.S, 0), new((left + right) / 2, r.L - 0.007f * r.S, 0), new(right, r.L - 0.007f * r.S, 0), new(right, y1 - 0.04f * r.S, club * 0.8f)], 0.0065f * r.S, 4);
        if (m.Level < 2) foreach (var (at, radius) in ((float, float)[])[(left, rod), (right, club * 0.76f)])
            m.At(at, 0, 0, () => m.Lathe(new(Bands.Leather, new(0.62f, 0.55f, 0.50f)), [(radius * 1.12f, y1 - 0.075f * r.S), (radius * 1.12f, y1 - 0.035f * r.S)], 6, true, top: true, bottom: true));
    }) { Aliases = ["flail"], Metal = false, Hand = 0.15f, Other = 0.5f };

    public static readonly HandTool Pickaxe = new("pickaxe", "Pickaxe", 0.92f, 0.60f, 0.05f, 125,
        [new("pick", "Two points"), new("mattock", "Mattock")], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, tall = 0.062f * r.S, y = r.L - tall / 2 - 0.006f * r.S, eye = 0.04f * r.S, fall = x * 0.26f;
        Haft(m, 0.0175f * r.S, 0, r.L, 0, 1.2f, true);
        m.Block(f, new(-eye, y - tall / 2, -t), new(eye, y + tall / 2, t), 0.007f * r.S, Edges.AlongY, Faces.None, 0);
        foreach (int s in (int[])[1, -1])
        {
            bool flat = kind == "mattock" && s > 0;
            // An arm that bends down and gets thinner. The end of a mattock is as wide as the hand.
            float High(float a) => tall * 0.36f * (flat ? 1 - a * 0.84f : 1 - a * 0.8f);
            m.Blade(f, [.. ((float[])[0, 0.36f, 0.70f, 1]).Select(a => { float px = Geo.Lerp(eye, x * (flat ? 0.72f : 1), a), mid = y + tall * 0.1f - a * a * fall; return (new Vector2(s * px, mid + High(a)), new Vector2(s * px, mid - High(a))); })], 1, 1,
                warp: p => { float a = (MathF.Abs(p.X) - eye) / (x - eye); return p with { Z = p.Z * t * 2 * (flat ? 0.8f + a * 0.3f : 0.78f * (1 - a * 0.8f)) }; });
        }
    }) { Aliases = ["pick", "mattock"], HeadDown = false, Hand = 0.15f, Other = 0.6f, Butt = 0.0175f };

    public static readonly HandTool Broom = new("broom", "Broom", 1.35f, 0.26f, 0.13f, 130,
        [new("besom", "Besom"), new("flat", "Flat", 0.4f)], (m, kind, r) =>
    {
        float x = r.B / 2, t = r.T / 2, y0 = r.L * 0.68f, rod = 0.0145f * r.S;
        var twigs = kind == "flat" ? new Finish(Bands.Hay, new(1, 0.97f, 0.84f)) : new Finish(Bands.Hay, new(0.92f, 0.76f, 0.62f));
        var random = m.Random("twigs");
        float phase = random.Next() * 6;
        Haft(m, rod, 0, y0 + r.L * 0.06f);
        m.Lathe(twigs, kind == "flat" ? [(x, r.L), (x * 0.86f, r.L * 0.88f), (x * 0.40f, y0 + r.L * 0.07f), (rod * 1.5f, y0)] : [(x * 0.92f, r.L), (x, r.L * 0.90f), (x * 0.42f, y0 + r.L * 0.08f), (x * 0.34f, y0)], 10, true, 80, bottom: false,
            warp: p => { float end = Geo.Smooth(r.L * 0.9f, r.L, p.Y); return new(p.X * (1 - end * 0.12f * (1 + MathF.Sin(p.X * 90 + phase))), p.Y - end * r.L * 0.012f * (1 + MathF.Sin(p.Z * 120 + p.X * 70 + phase)), p.Z * (kind == "flat" ? t / x * (1 - 0.3f * end) : t / x)); });
        if (m.Level < 2)
        {
            // String around the neck.
            var cord = new Finish(Bands.Cloth, new(0.76f, 0.62f, 0.42f));
            foreach (float at in kind == "flat" ? (float[])[0.02f, 0.08f] : [0.015f, 0.06f])
            {
                float y = y0 + r.L * at, wide = kind == "flat" ? Geo.Lerp(rod * 1.5f, x * 0.42f, at / 0.07f) : x * Geo.Lerp(0.34f, 0.42f, at / 0.08f);
                m.Lathe(cord, [(wide * 1.10f, y - 0.006f * r.S), (wide * 1.10f, y + 0.006f * r.S)], 8, warp: p => p with { Z = p.Z * MathF.Max(t / x, 0.5f) });
            }
        }
    }) { Aliases = ["besom"], Metal = false, Hand = 0.2f, Other = 0.45f, WorksForward = true, Butt = 0.0145f, Eras = [Era.Medieval, Era.Fantasy] };
}
