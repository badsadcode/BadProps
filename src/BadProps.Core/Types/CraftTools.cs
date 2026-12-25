using System.Numerics;
using static BadProps.Core.Types.HandTool;

namespace BadProps.Core.Types;

/// <summary>Tools of smiths, carpenters and masons.</summary>
internal static class CraftTools
{
    /// <summary>Turns up into +X.</summary>
    private static Matrix4x4 Sideways(float x, float y) => Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(x, y, 0);
    /// <summary>Turns up into +Z, for rivets and rings.</summary>
    private static Matrix4x4 Forward(float x, float y) => Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(x, y, 0);

    // ---------------------------------------------------------------- striking

    public static readonly HandTool Hammer = new("hammer", "Hammer", 0.34f, 0.13f, 0.04f, 190,
        [new("claw", "Claw hammer"), new("smith", "Smith's"), new("ball", "Ball peen", 0.3f), new("club", "Mason's club"), new("mallet", "Wooden mallet", 0, 0.7f)], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, tall = r.S * (kind switch { "mallet" => 0.085f, "club" => 0.052f, _ => 0.036f }), y = r.L - tall / 2;
        Haft(m, 0.0135f * r.S, 0, r.L - (kind == "mallet" ? 0 : 0.002f), top: true);
        switch (kind)
        {
            case "mallet":
                // Its faces lean towards each other, so that they hit flat.
                m.Block(m.Wood.Shade(0.92f), new(-x, y - tall / 2, -t), new(x, y + tall / 2, t), 0.006f * r.S, Edges.All, Faces.None, 0, p => p.Y < y ? new(p.X * 0.88f, p.Y, p.Z) : p);
                break;
            case "club":
                m.Block(f, new(-x * 0.86f, y - tall / 2, -t), new(x * 0.86f, y + tall / 2, t), 0.007f * r.S, Edges.All, Faces.None, 0);
                break;
            case "smith":
                m.Block(f, new(-x * 0.30f, y - tall / 2, -t), new(x, y + tall / 2, t), 0.006f * r.S, Edges.All, Faces.Left, 0);
                m.Block(f, new(-x, y - tall / 2, -t), new(-x * 0.30f, y + tall / 2, t), 0, Edges.None, Faces.Right, 0, p => p.X < -x * 0.5f ? p with { Y = y + (p.Y - y) * 0.22f } : p);
                break;
            default:
                if (m.Level == 2) { m.Block(f, new(-x, y - tall * 0.42f, -t * 0.8f), new(x, y + tall * 0.42f, t * 0.8f)); break; }
                m.Block(f, new(-x * 0.34f, y - tall * 0.42f, -t * 0.8f), new(x * 0.34f, y + tall * 0.42f, t * 0.8f), 0.004f * r.S, Edges.AlongX, Faces.None, 0);
                m.At(Sideways(0, y), () => m.Lathe(f, [(t * 0.62f, x * 0.30f), (t * 0.60f, x * 0.62f), (t * 0.96f, x * 0.70f), (t * 0.96f, x * 0.95f), (t * 0.80f, x)], 8, true, 40, top: true));
                if (kind == "ball") m.At(Sideways(0, y), () => m.Lathe(f, [(0, -x), (t * 0.70f, -x * 0.84f), (t * 0.84f, -x * 0.60f), (t * 0.55f, -x * 0.32f)], 8, true, 80));
                // Two prongs that bend down to the handle.
                else Maker.Sides(s => m.Blade(f,
                    [(new(-x * 0.30f, y - tall * 0.40f), new(-x * 0.30f, y + tall * 0.40f)), (new(-x * 0.62f, y - tall * 0.12f), new(-x * 0.62f, y + tall * 0.36f)), (new(-x * 0.86f, y - tall * 0.34f), new(-x * 0.90f, y - tall * 0.06f)), (new(-x, y - tall * 0.86f), new(-x, y - tall * 0.78f))],
                    t * 0.62f, t * 0.62f, warp: p => p with { Z = s * (t * 0.36f + MathF.Max(0, -p.X / x - 0.3f) * t * 0.42f) + p.Z }));
                break;
        }
    }) { Aliases = ["mallet"], Hand = 0.18f, Butt = 0.0135f };

    public static readonly HandTool Sledgehammer = new("sledgehammer", "Sledgehammer", 0.92f, 0.19f, 0.08f, 100,
        [new("sledge", "Iron head"), new("beetle", "Wooden beetle", 0, 0.5f)], (m, kind, r) =>
    {
        float x = r.B / 2, t = r.T / 2, tall = r.T, y = r.L - 0.012f * r.S - tall / 2;
        Haft(m, 0.018f * r.S, 0, r.L, top: true);
        if (kind == "sledge") { m.Block(Forged(m), new(-x, y - tall / 2, -t), new(x, y + tall / 2, t), 0.018f * r.S, Edges.All, Faces.None, 0); return; }
        m.At(Sideways(0, y), () =>
        {
            m.Lathe(m.Wood.Shade(0.86f), [(t * 0.9f, -x), (t * 0.9f, x)], 8, true, top: true, bottom: true);
            if (m.Level < 2) Maker.Sides(s => m.Hoop(Forged(m), t * 0.9f, s * x * 0.78f - x * 0.12f, t * 0.9f, s * x * 0.78f + x * 0.12f, 8, t * 0.08f));
        });
    }) { Aliases = ["sledge", "beetle"], HeadDown = true, Hand = 0.15f, Other = 0.55f, Butt = 0.018f };

    /// <summary>The bit of an axe from the eye at <paramref name="x"/> to its edge. The edge reaches further up and down than the eye.</summary>
    private static void Bit(Maker m, Finish f, float x, float edge, float y, float tall, float above, float below, float thick)
        => m.Blade(f, [(new(x, y + tall / 2), new(edge - tall * 0.16f, y + tall / 2 + above)), (new(x, y + tall / 6), new(edge, y + tall / 5)), (new(x, y - tall / 6), new(edge, y - tall / 5 - below * 0.4f)), (new(x, y - tall / 2), new(edge - tall * 0.16f, y - tall / 2 - below))], thick, 0, 0.16f);

    private static void Axe(Maker m, string kind, Room r)
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, tall = r.S * 0.075f, thick = kind == "splitting" ? 1 : 0.72f;
        // Weapons aside, an axe is as tall as it is wide.
        tall = MathF.Min(tall, r.B * 0.5f);
        float above = kind switch { "broad" => tall * 0.12f, "splitting" => 0, "double" => tall * 0.28f, _ => tall * 0.14f }, below = kind switch { "broad" => tall * 0.9f, "splitting" => tall * 0.05f, "double" => tall * 0.28f, _ => tall * 0.24f };
        float y = r.L - tall / 2 - MathF.Max(above, 0.004f * r.S), eye = kind == "double" ? 0 : -x + r.S * 0.032f, half = r.S * 0.024f;
        Haft(m, 0.0165f * r.S, 0, y + tall / 2 + 0.004f * r.S, eye, 1.3f, true);
        if (kind == "double")
        {
            m.Block(f, new(-half, y - tall / 2, -t * thick), new(half, y + tall / 2, t * thick), hide: Faces.Left | Faces.Right);
            for (int i = 0; i < 2; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI * i), () => Bit(m, f, half, x, y, tall, above, below, t * 2 * thick));
            return;
        }
        m.Block(f, new(-x, y - tall / 2, -t * thick), new(eye + half, y + tall / 2, t * thick), 0.006f * r.S, Edges.AlongY, Faces.Right, 0);
        Bit(m, f, eye + half, x, y, tall, above, below, t * 2 * thick);
    }

    public static readonly HandTool FellingAxe = new("axe", "Axe", 0.82f, 0.21f, 0.045f, 110,
        [new("felling", "Felling axe"), new("broad", "Broad axe", 0.2f), new("splitting", "Splitting maul"), new("double", "Double-bitted", 0.3f)], Axe) { Aliases = ["felling_axe", "woodaxe"], HeadDown = true, Hand = 0.15f, Other = 0.6f, Butt = 0.0165f };

    public static readonly HandTool Hatchet = new("hatchet", "Hatchet", 0.40f, 0.145f, 0.032f, 90,
        [new("felling", "Plain"), new("broad", "Bearded", 0.2f)], (m, kind, r) => Axe(m, kind, r with { S = r.S * 0.82f })) { Aliases = ["hand_axe"], Hand = 0.2f, Butt = 0.0135f };

    public static readonly HandTool Adze = new("adze", "Adze", 0.70f, 0.21f, 0.085f, 90, [], (m, _, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, eye = -x + 0.05f * r.S, tall = 0.05f * r.S, y = r.L - tall / 2;
        Haft(m, 0.016f * r.S, 0, r.L, eye, 1.25f, true);
        m.Block(f, new(-x, y - tall / 2, -t * 0.52f), new(eye + 0.03f * r.S, y + tall / 2, t * 0.52f), 0.005f * r.S, Edges.AlongX, Faces.None, 0);
        // The blade lies across the handle and bends down to it. It is built flat, between X and Z, and then set upright.
        float from = eye + 0.03f * r.S, reach = x - from;
        m.Blade(f, [(new(from, t * 0.5f), new(from, -t * 0.5f)), (new(from + reach * 0.5f, t * 0.8f), new(from + reach * 0.5f, -t * 0.8f)), (new(from + reach * 0.9f, t), new(from + reach * 0.9f, -t)), (new(x, t), new(x, -t))],
            1, 1, warp: p => { float a = (p.X - from) / reach; return new(p.X, y + tall * 0.25f - a * a * reach * 0.42f + p.Z * tall * Geo.Lerp(0.46f, 0.03f, a), p.Y); });
    }) { HeadDown = true, Hand = 0.15f, Other = 0.6f, Butt = 0.016f };

    // ---------------------------------------------------------------- gripping and turning

    /// <summary>A flat ring in the plane of X and Y.</summary>
    private static void Ring(Maker m, Finish f, float x, float y, float inner, float outer, float half, int sides = 8)
    {
        // From afar the hole is closed.
        if (m.Level == 2) { m.Block(f, new(x - outer * 0.9f, y - outer * 0.9f, -half), new(x + outer * 0.9f, y + outer * 0.9f, half)); return; }
        m.At(Forward(x, y), () => m.Lathe(f, [(inner, -half), (outer, -half), (outer, half), (inner, half), (inner, -half)], sides, crease: 30));
    }

    /// <summary>The open jaws of a spanner that points up.</summary>
    private static void Jaws(Maker m, Finish f, float y, float wide, float thick) => Maker.Sides(s => m.Blade(f,
        [(new(0, y), new(s * wide * 0.22f, y)), (new(0, y + wide * 0.36f), new(s * wide * 0.5f, y + wide * 0.34f)), (new(s * wide * 0.23f, y + wide * 0.51f), new(s * wide * 0.5f, y + wide * 0.62f)), (new(s * wide * 0.23f, y + wide), new(s * wide * 0.36f, y + wide * 0.96f))], thick, thick));

    public static readonly HandTool Wrench = new("wrench", "Wrench", 0.28f, 0.072f, 0.018f, 200,
        [new("open", "Open-ended"), new("ring", "Ring"), new("monkey", "Adjustable", 0.3f)], (m, kind, r) =>
    {
        var f = Forged(m);
        float t = r.T / 2, w = r.B;
        if (kind == "monkey")
        {
            // The upper jaw is one piece with the bar, the lower one slides on it.
            float bar = w * 0.13f, x = -w * 0.18f, grip = r.L * 0.46f;
            Haft(m, MathF.Min(t, w * 0.16f), 0, grip, x, 1);
            m.Block(f, new(x - bar, grip, -t * 0.55f), new(x + bar, r.L - w * 0.2f, t * 0.55f), hide: Faces.Top);
            m.Block(f, new(-w / 2, r.L - w * 0.38f, -t), new(w / 2, r.L, t), 0.003f * r.S, Edges.AlongZ, Faces.None, 0, p => p.X > 0 && p.Y > r.L - w * 0.1f ? p with { Y = p.Y - w * 0.10f } : p);
            m.Block(f, new(-w * 0.42f, r.L - w * 1.16f, -t), new(w / 2, r.L - w * 0.74f, t), 0.003f * r.S, Edges.AlongZ, Faces.None, 0, p => p.X > 0 && p.Y < r.L - w ? p with { Y = p.Y + w * 0.14f } : p);
            // The nut that moves it.
            m.Lathe(Maker.Brass, [(t * 0.95f, r.L - w * 1.44f), (t * 0.95f, r.L - w * 1.2f)], 7, true, bottom: true, top: true, warp: p => p with { X = p.X * 1.4f + x });
            return;
        }
        float shank = w * 0.17f, low = kind == "ring" ? w * 0.36f : w * 0.7f;
        m.Block(f, new(-shank, low * 0.92f, -t * 0.62f), new(shank, r.L - w * 0.66f, t * 0.62f), 0.002f * r.S, Edges.AlongY, Faces.Top | Faces.Bottom, 1);
        if (kind == "ring")
        {
            Ring(m, f, 0, w * 0.36f, w * 0.19f, w * 0.36f, t);
            Ring(m, f, 0, r.L - w * 0.5f, w * 0.28f, w * 0.5f, t);
        }
        else
        {
            Jaws(m, f, r.L - w, w, t * 2);
            // The smaller end, turned over.
            m.At(Matrix4x4.CreateRotationZ(MathF.PI) * Matrix4x4.CreateTranslation(0, w * 0.76f, 0), () => Jaws(m, f, 0, w * 0.76f, t * 2));
        }
    }) { Aliases = ["spanner"], Hand = 0.3f, Wooden = true };

    public static readonly HandTool Crowbar = new("crowbar", "Crowbar", 0.76f, 0.12f, 0.034f, 150,
        [new("hooked", "Hooked"), new("straight", "Straight")], (m, kind, r) =>
    {
        var f = Forged(m);
        float rod = 0.0115f * r.S, x = -r.B / 2 + rod, wide = r.T / 2, tip = 0.055f * r.S;
        if (kind == "straight") x = 0;
        // Both ends are beaten flat. Up here so that they do not bend with the rod.
        m.Block(f, new(x - rod, 0, -rod), new(x + rod, tip, rod), 0, Edges.None, Faces.Top, 1, p => p.Y < tip / 2 ? new(x + (p.X - x) * 0.15f + rod, p.Y, p.Z / rod * wide) : p);
        if (kind == "straight")
        {
            m.Tube(f, [new(x, tip, 0), new(x, r.L - tip * 1.4f, 0)], rod * 1.1f, 6);
            m.Lathe(f, [(rod * 1.1f, r.L - tip * 1.4f), (rod * 1.1f, r.L - tip), (0, r.L)], 6, true, 20);
            // A foot to pry on.
            m.Block(f, new(x, tip * 0.7f, -wide * 0.8f), new(x + r.B / 2, tip * 1.05f, wide * 0.8f), 0, Edges.None, Faces.Left, 0, p => p.X > x + r.B * 0.3f ? p with { Y = p.Y - tip * 0.4f } : p);
            return;
        }
        float bow = (r.B - rod * 2) * 0.42f, top = r.L - rod - bow;
        Vector3 On(float a) => new(x + bow - MathF.Cos(a) * bow, top + MathF.Sin(a) * bow, 0);
        Vector3 end = On(MathF.PI * 0.86f), way = Vector3.Normalize(new Vector3(0.36f, -1, 0));
        m.Tube(f, [new(x, tip, 0), new(x, top, 0), .. Enumerable.Range(1, 5).Select(i => On(MathF.PI * 0.86f * i / 5))], rod * 1.1f, 6);
        float length = MathF.Min(tip * 1.3f, (r.B / 2 - end.X) / way.X);
        m.Beam(f, end, end + way * length, Vector3.UnitZ, rod * 1.9f, rod * 1.9f, hide: Faces.Left);
        Maker.Sides(s => m.Beam(f, end + way * length * 0.5f + new Vector3(0, 0, s * wide * 0.5f), end + way * length, Vector3.UnitZ, rod * 1.2f, wide, taper: 0.4f));
    }) { Aliases = ["pry_bar"], Wooden = false, Hand = 0.15f, Other = 0.45f };

    /// <summary>Two arms that cross at a rivet. <paramref name="jaw"/> gives the inside of one jaw from the rivet to its tip, the arm goes down to 0.</summary>
    private static void Crossed(Maker m, Finish f, Room r, float rivet, float rod, Vector2[] jaw, float spread)
    {
        Maker.Sides(s =>
        {
            float z = s * r.T * 0.2f;
            // From the tip of one side through the rivet to the grip of the other.
            m.Tube(f, [.. jaw.Reverse().Select(p => new Vector3(s * p.X, p.Y, z * 0.8f)), new(0, rivet, z), new(-s * spread * 0.8f, rivet * 0.72f, z), new(-s * spread, rivet * 0.3f, z), new(-s * spread * 0.9f, 0, z)], rod, 5, ends: true);
        });
        if (m.Level < 2) m.At(Forward(0, rivet), () => m.Lathe(f.Shade(1.15f), [(rod * 1.7f, -r.T / 2), (rod * 1.7f, r.T / 2)], 6, true, top: true, bottom: true));
    }

    public static readonly HandTool Tongs = new("tongs", "Smith's tongs", 0.52f, 0.11f, 0.034f, 210,
        [new("flat", "Flat jaws"), new("round", "Round jaws"), new("hooked", "Hooked jaws")], (m, kind, r) =>
    {
        var f = Forged(m);
        float rod = 0.0068f * r.S, w = r.B / 2 - rod, y = r.L * 0.78f, up = r.L - y;
        Crossed(m, f, r, y, rod, kind switch
        {
            "round" => [new(w * 0.72f, y + up * 0.42f), new(w * 0.62f, y + up * 0.8f), new(w * 0.14f, r.L)],
            "hooked" => [new(w * 0.92f, y + up * 0.30f), new(w, y + up * 0.66f), new(w * 0.52f, r.L), new(w * 0.10f, y + up * 0.72f)],
            _ => [new(w * 0.36f, y + up * 0.30f), new(w * 0.26f, y + up * 0.6f)],
        }, w);
        // Flat pieces that lie on the iron.
        if (kind == "flat") Maker.Sides(s => m.Block(f, new(s > 0 ? w * 0.10f : -w * 0.42f, y + up * 0.42f, -r.T * 0.36f), new(s > 0 ? w * 0.42f : -w * 0.10f, r.L, r.T * 0.36f), 0, Edges.None, Faces.None, 1));
    }) { Aliases = ["smith_tongs"], Wooden = false, Hand = 0.2f };

    public static readonly HandTool Pincers = new("pincers", "Pincers", 0.24f, 0.07f, 0.02f, 170,
        [new("nippers", "Pincers"), new("pliers", "Pliers", 0.3f)], (m, kind, r) =>
    {
        var f = Forged(m);
        float rod = 0.0052f * r.S, w = r.B / 2 - rod, y = r.L * 0.70f, up = r.L - y;
        Crossed(m, f, r, y, rod, kind == "pliers" ? [new(w * 0.30f, y + up * 0.24f), new(w * 0.24f, r.L - rod)] : [new(w * 0.86f, y + up * 0.44f), new(w * 0.72f, y + up * 0.78f), new(w * 0.10f, r.L - rod)], w);
        if (kind == "pliers") Maker.Sides(s => m.Block(f, new(s > 0 ? w * 0.03f : -w * 0.40f, y + up * 0.2f, -r.T * 0.4f), new(s > 0 ? w * 0.40f : -w * 0.03f, r.L, r.T * 0.4f), 0, Edges.None, Faces.None, 1, p => p.Y > r.L - 0.001f ? new(p.X * 0.7f, p.Y, p.Z * 0.7f) : p));
    }) { Aliases = ["pliers"], Wooden = false, Hand = 0.25f };

    // ---------------------------------------------------------------- cutting

    public static readonly HandTool Chisel = new("chisel", "Chisel", 0.27f, 0.036f, 0.034f, 80,
        [new("wood", "For wood"), new("cold", "For iron"), new("punch", "Punch")], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2;
        if (kind != "wood")
        {
            float half = MathF.Min(x, t) * 0.62f;
            m.Lathe(f, [(half * 0.9f, 0), (half, r.L * 0.04f), (half, r.L * 0.55f)], 8, true, 60, bottom: true);
            if (kind == "punch") m.Lathe(f, [(half, r.L * 0.55f), (half * 0.3f, r.L)], 8, true, top: true);
            else m.Block(f, new(-half, r.L * 0.55f, -half), new(half, r.L, half), 0, Edges.None, Faces.Bottom, 1, p => p.Y > r.L * 0.8f ? new(p.X / half * x, p.Y, p.Z * 0.08f) : p * new Vector3(0.9f, 1, 0.9f));
            return;
        }
        m.Lathe(m.Wood.Shade(1.1f), [(t * 0.80f, 0), (t * 0.98f, r.L * 0.10f), (t * 0.74f, r.L * 0.34f), (t * 0.62f, r.L * 0.42f)], 7, true, 80, bottom: true, top: true);
        if (m.Close) m.Hoop(f, t * 0.82f, 0.004f * r.S, t * 0.92f, r.L * 0.05f, 7, t * 0.07f);
        m.Block(f, new(-x * 0.36f, r.L * 0.42f, -t * 0.2f), new(x * 0.36f, r.L * 0.56f, t * 0.2f), hide: Faces.Top | Faces.Bottom);
        m.Blade(f, [(new(-x * 0.8f, r.L * 0.56f), new(x * 0.8f, r.L * 0.56f)), (new(-x * 0.9f, r.L * 0.90f), new(x * 0.9f, r.L * 0.90f)), (new(-x * 0.92f, r.L), new(x * 0.92f, r.L))], t * 0.44f, t * 0.44f, warp: p => p.Y > r.L * 0.95f ? p with { Z = -t * 0.2f } : p);
    }) { Aliases = ["punch"], Hand = 0.2f };

    public static readonly HandTool File = new("file", "File", 0.36f, 0.034f, 0.03f, 80,
        [new("flat", "Flat"), new("round", "Round"), new("rasp", "Farrier's rasp")], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, grip = kind == "rasp" ? 0 : r.L * 0.32f;
        if (grip > 0) m.Lathe(m.Wood.Shade(1.1f), [(t * 0.70f, 0), (t * 0.96f, grip * 0.22f), (t * 0.66f, grip * 0.72f), (t * 0.74f, grip)], 7, true, 80, bottom: true, top: true);
        if (kind == "round") m.Lathe(f, [(t * 0.48f, grip), (t * 0.46f, r.L * 0.8f), (t * 0.2f, r.L)], 6, true, top: true);
        else m.Block(f, new(-x, grip + (grip > 0 ? r.L * 0.05f : 0), -t * 0.34f), new(x, r.L, t * 0.34f), 0, Edges.None, Faces.None, 1, p => p.Y > r.L * 0.7f && kind == "flat" ? p with { X = p.X * 0.6f } : p);
        if (kind == "flat") m.Block(f, new(-x * 0.3f, grip, -t * 0.25f), new(x * 0.3f, grip + r.L * 0.05f, t * 0.25f), hide: Faces.Top | Faces.Bottom);
    }) { Aliases = ["rasp"], Hand = 0.15f };

    public static readonly HandTool HandSaw = new("hand_saw", "Saw", 0.62f, 0.20f, 0.03f, 210,
        [new("panel", "Hand saw", 0.2f), new("frame", "Bow saw", 0, 0.8f)], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2;
        if (kind == "frame")
        {
            // Two cheeks around a stretcher. A twisted cord on one side pulls the blade on the other side tight.
            float cheek = 0.016f * r.S, y0 = cheek, y1 = r.L - cheek;
            foreach (float y in (float[])[y0, y1])
                m.Block(m.Wood.Shade(1.1f), new(-x, y - cheek, -t * 0.7f), new(x, y + cheek, t * 0.7f), 0.004f * r.S, Edges.AlongX, Faces.None, 0, p => MathF.Abs(p.X) > x * 0.9f ? p with { Y = y + (p.Y - y) * 0.7f } : p);
            m.Block(m.Wood, new(-x * 0.1f, y0 + cheek, -t * 0.55f), new(x * 0.1f, y1 - cheek, t * 0.55f), hide: Faces.Top | Faces.Bottom);
            m.Tube(new(Bands.Cloth, new(0.80f, 0.68f, 0.48f)), [new(-x * 0.84f, y0, 0), new(-x * 0.84f, y1, 0)], 0.005f * r.S, 4);
            Vector2 a = new(x * 0.94f, y0 + cheek), b = new(x * 0.94f, y1 - cheek);
            m.Blade(f, [(new(x * 0.72f, a.Y), a), (new(x * 0.72f, b.Y), b)], 0.003f * r.S, 0.003f * r.S);
            m.Teeth(f, a, b, 22, x * 0.05f);
            return;
        }
        float grip = r.L * 0.20f;
        // The handle has a hole for the fingers.
        var wood = m.Wood.Shade(1.05f);
        float hold = t * 0.85f, cut = 0.005f * r.S;
        m.Block(wood, new(-x * 0.86f, 0, -hold), new(x * 0.70f, grip * 0.27f, hold), cut, Edges.AlongX, Faces.None, 0);
        m.Block(wood, new(-x * 0.86f, grip * 0.72f, -hold), new(x * 0.92f, grip * 1.12f, hold), cut, Edges.AlongX, Faces.None, 0);
        if (m.Level < 2) foreach (float at in (float[])[-0.80f, 0.30f]) m.Block(wood, new(x * at, grip * 0.27f, -hold), new(x * (at + 0.34f), grip * 0.72f, hold), cut, Edges.AlongY, Faces.Top | Faces.Bottom, 1);
        Vector2 toe = new(x * 0.95f, r.L);
        m.Blade(f, [(new(-x * 0.9f, grip), new(x * 0.95f, grip)), (new(-x * 0.36f, r.L * 0.7f), new(x * 0.95f, r.L * 0.7f)), (new(x * 0.10f, r.L), toe)], 0.003f * r.S, 0.003f * r.S);
        m.Teeth(f, new(x * 0.95f, grip * 1.15f), toe, 22, x * 0.05f);
    }) { Aliases = ["saw", "bow_saw"], Hand = 0.08f };

    public static readonly HandTool CrosscutSaw = new("crosscut_saw", "Two-man saw", 1.6f, 0.30f, 0.034f, 220, [], (m, _, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, end = 0.024f * r.S, back = x * 0.30f;
        // A handle at each end stands on the back of the blade.
        foreach (float y in (float[])[end, r.L - end])
            m.At(Sideways(0, y), () => m.Lathe(m.Wood.Shade(1.1f), [(r.T * 0.42f, -x), (r.T * 0.50f, -x * 0.7f), (r.T * 0.36f, 0), (r.T * 0.36f, x * 0.3f)], 6, true, 80, top: true, bottom: true));
        // The toothed side is a wide bow, so that it bites in the middle.
        Vector2 Edge(float u) => new(Geo.Lerp(back, x * 0.94f, 1 - MathF.Pow(u * 2 - 1, 2)), Geo.Lerp(end, r.L - end, u));
        const int parts = 6;
        m.Blade(f, [.. Enumerable.Range(0, parts + 1).Select(i => (new Vector2(-x * 0.2f, Edge(i / (float)parts).Y), Edge(i / (float)parts)))], 0.004f * r.S, 0.004f * r.S);
        for (int i = 0; i < parts; i++) m.Teeth(f, Edge(i / (float)parts), Edge((i + 1f) / parts), 6, x * 0.09f);
    }) { Hand = 0.03f, Other = 0.97f };

    /// <summary>It lies on its sole: X is across it and Z is up.</summary>
    public static readonly HandTool Plane = new("hand_plane", "Wood plane", 0.26f, 0.07f, 0.13f, 110, [], (m, _, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, low = -r.T / 2, body = low + r.T * 0.52f, mouth = r.L * 0.56f;
        m.Block(m.Wood, new(-x, 0, low), new(x, r.L, body), 0.004f * r.S, Edges.All, Faces.None, 1);
        // Iron and wedge lean back in the mouth.
        m.Beam(f, new(0, mouth, body - 0.004f * r.S), new(0, mouth - r.T * 0.26f, r.T / 2 - 0.006f * r.S), Vector3.UnitY, x * 1.3f, 0.005f * r.S, hide: Faces.Left);
        m.Beam(m.Wood.Shade(0.85f), new(0, mouth + 0.012f * r.S, body - 0.004f * r.S), new(0, mouth - r.T * 0.12f, body + r.T * 0.26f), Vector3.UnitY, x * 1.1f, 0.014f * r.S, hide: Faces.Left);
        // The horn in front and the handle behind.
        m.Beam(m.Wood.Shade(1.1f), new(0, r.L * 0.90f, body - 0.002f * r.S), new(0, r.L * 0.93f, body + r.T * 0.36f), Vector3.UnitY, x * 0.7f, r.L * 0.09f, 0.006f * r.S, Edges.AlongX, Faces.Left, 0.75f);
        m.Beam(m.Wood.Shade(1.1f), new(0, r.L * 0.20f, body - 0.002f * r.S), new(0, r.L * 0.12f, body + r.T * 0.42f), Vector3.UnitY, x * 0.6f, r.L * 0.12f, 0.006f * r.S, Edges.AlongX, Faces.Left, 0.8f);
    }) { Aliases = ["plane"], Hangs = false, Hand = 0.15f, WorksForward = true };

    /// <summary>A bit that winds upwards.</summary>
    private static void Twist(Maker m, Finish f, float y0, float y1, float half, float turns)
    {
        int steps = (int)(turns * 5);
        m.Tube(f, [new(0, y0, 0), new(0, y1, 0)], half * 0.34f, 4, 0.5f);
        if (m.Level < 2) m.Blade(f, [.. Enumerable.Range(0, steps + 1).Select(i => { float y = Geo.Lerp(y0, y1 - half, i / (float)steps); return (new Vector2(-half, y), new Vector2(half, y)); })], half * 0.24f, half * 0.24f,
            warp: p => Vector3.Transform(p, Matrix4x4.CreateRotationY((p.Y - y0) / (y1 - y0) * turns * MathF.Tau)));
    }

    public static readonly HandTool Auger = new("auger", "Auger", 0.48f, 0.30f, 0.036f, 270,
        [new("auger", "Auger"), new("brace", "Brace", 0.35f)], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2;
        if (kind == "auger")
        {
            m.At(Sideways(0, t), () => m.Lathe(m.Wood.Shade(1.1f), [(t * 0.62f, -x), (t, -x * 0.3f), (t, x * 0.3f), (t * 0.62f, x)], 6, true, 80, top: true, bottom: true));
            m.Block(f, new(-t * 0.42f, t * 1.8f, -t * 0.42f), new(t * 0.42f, r.L * 0.52f, t * 0.42f), hide: Faces.Bottom);
            Twist(m, f, r.L * 0.52f, r.L, t * 0.72f, 3);
            return;
        }
        // A crank: a knob to lean on, a bow to turn, the bit in front.
        float bow = MathF.Min(x * 0.9f, r.L * 0.2f), y0 = r.L * 0.10f, y1 = r.L * 0.64f, bar = t * 0.52f;
        m.Lathe(m.Wood.Shade(0.95f), [(t * 0.5f, 0), (t * 1.6f, r.L * 0.015f), (t * 1.6f, r.L * 0.05f), (t * 0.6f, y0)], 8, true, 50, bottom: true, warp: p => p with { Z = Math.Clamp(p.Z, -t, t) });
        m.Tube(f, [new(0, y0 * 0.9f, 0), new(0, y0 + r.L * 0.07f, 0), new(bow, y0 + r.L * 0.15f, 0), new(bow, y1 - r.L * 0.15f, 0), new(0, y1 - r.L * 0.07f, 0), new(0, y1, 0)], bar, 5);
        m.At(bow, 0, 0, () => m.Lathe(m.Wood.Shade(1.1f), [(t * 0.7f, y0 + r.L * 0.17f), (t * 0.95f, (y0 + y1) / 2), (t * 0.7f, y1 - r.L * 0.17f)], 6, true, 80, bottom: true, top: true));
        m.Lathe(f, [(t * 0.6f, y1 - r.L * 0.01f), (t * 0.8f, y1 + r.L * 0.03f), (t * 0.5f, y1 + r.L * 0.09f)], 6, true, 50, bottom: true, top: true);
        Twist(m, f, y1 + r.L * 0.09f, r.L, t * 0.5f, 2);
    }) { Aliases = ["brace", "drill"], Hand = 0.05f };

    public static readonly HandTool Drawknife = new("drawknife", "Drawknife", 0.42f, 0.13f, 0.032f, 125, [], (m, _, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, end = t * 1.1f, y0 = r.L * 0.18f, back = x - r.B * 0.34f;
        m.Blade(f, [(new(back, y0), new(x * 0.92f, y0)), (new(back, r.L / 2), new(x, r.L / 2)), (new(back, r.L - y0), new(x * 0.92f, r.L - y0))], 0.006f * r.S, 0, 0.3f);
        Maker.Sides(s =>
        {
            float Y(float v) => s < 0 ? v : r.L - v;
            m.Tube(f, [new(back + r.B * 0.05f, Y(y0), 0), new(back + r.B * 0.05f, Y(end), 0), new(x - r.B * 0.52f, Y(end), 0)], 0.004f * r.S, 4);
            m.At(Sideways(0, Y(end)), () => m.Lathe(m.Wood.Shade(1.1f), [(t * 0.7f, -x), (t, -x * 0.7f), (t * 0.75f, x - r.B * 0.5f)], 6, true, 80, bottom: true, top: true));
        });
    }) { Hand = 0.05f, Other = 0.95f };

    public static readonly HandTool Trowel = new("trowel", "Trowel", 0.29f, 0.11f, 0.055f, 125,
        [new("pointed", "Mason's"), new("square", "Square"), new("garden", "Garden")], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, low = -r.T / 2 + 0.002f * r.S, grip = r.L * 0.38f, y0 = r.L * 0.50f, wide = kind == "garden" ? 0.66f : 1, r0 = r.T * 0.26f, high = r.T / 2 - r0 * 1.1f;
        m.At(0, 0, high, () => m.Lathe(m.Wood.Shade(1.1f), [(r0 * 0.8f, 0), (r0 * 1.1f, grip * 0.25f), (r0 * 0.75f, grip * 0.8f), (r0 * 0.8f, grip)], 6, true, 80, bottom: true, top: true));
        m.Tube(f, [new(0, grip, high), new(0, grip + r.L * 0.06f, high), new(0, y0, low), new(0, y0 + r.L * 0.08f, low)], 0.0045f * r.S, 4);
        // Two halves, so that a garden trowel can be hollow.
        Maker.Sides(s => m.Blade(f, kind switch
        {
            "square" => [(default(Vector2) with { Y = y0 }, new(s * x, y0)), (new(0, r.L), new(s * x, r.L))],
            "garden" => [(new(0, y0), new(s * x * wide * 0.8f, y0)), (new(0, r.L * 0.80f), new(s * x * wide, r.L * 0.80f)), (new(0, r.L * 0.93f), new(s * x * wide * 0.62f, r.L * 0.93f)), (new(0, r.L), new(0, r.L))],
            _ => [(new(0, y0), new(s * x * 0.55f, y0)), (new(0, y0 + r.L * 0.09f), new(s * x, y0 + r.L * 0.09f)), (new(0, r.L), new(0, r.L))],
        }, 0.003f * r.S, 0.003f * r.S, warp: p => new(p.X, p.Y, low + p.Z + (kind == "garden" ? MathF.Pow(MathF.Abs(p.X) / (x * wide), 2) * r.T * 0.34f : 0))));
    }) { Hand = 0.18f, WorksForward = true };

    public static readonly HandTool Shears = new("shears", "Shears", 0.32f, 0.09f, 0.024f, 100, [], (m, _, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, joint = r.L * 0.50f, rod = 0.005f * r.S;
        // One strip of iron: two arms and the spring between them.
        m.Tube(f, [new(-x * 0.55f, joint, -t * 0.3f), new(-x + rod, r.L * 0.28f, 0), new(-x * 0.72f, r.L * 0.08f, 0), new(0, rod, 0), new(x * 0.72f, r.L * 0.08f, 0), new(x - rod, r.L * 0.28f, 0), new(x * 0.55f, joint, t * 0.3f)], rod, 4);
        Maker.Sides(s => m.Blade(f, [(new(s * x * 0.80f, joint - r.L * 0.03f), new(-s * x * 0.05f, joint + r.L * 0.03f)), (new(s * x * 0.62f, r.L * 0.74f), new(-s * x * 0.10f, r.L * 0.74f)), (new(s * x * 0.12f, r.L), new(s * x * 0.02f, r.L))], t * 0.5f, 0, 0.25f, p => p with { Z = p.Z + s * t * 0.3f }));
    }) { Aliases = ["sheep_shears"], Wooden = false, Hand = 0.25f };

    // ---------------------------------------------------------------- at the fire

    public static readonly HandTool Poker = new("poker", "Poker", 0.82f, 0.13f, 0.036f, 130,
        [new("poker", "Poker"), new("scraper", "Ash scraper"), new("shovel", "Coal shovel")], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, rod = 0.0068f * r.S, ring = 0.020f * r.S;
        // A ring to hang it up by.
        Ring(m, f, 0, ring + rod, ring - rod * 0.8f, ring + rod * 0.8f, rod * 0.7f, 6);
        float top = kind switch { "poker" => r.L, "scraper" => r.L - rod, _ => r.L * 0.79f };
        m.Tube(f, kind == "poker" ? [new(0, ring * 2 + rod, 0), new(0, r.L * 0.9f, 0), new(0, r.L, 0)] : [new(0, ring * 2 + rod, 0), new(0, top, 0)], rod, 5, kind == "poker" ? 0.8f : 1, true);
        if (kind == "poker") m.Tube(f, [new(0, r.L * 0.86f, 0), new(x * 0.7f, r.L * 0.875f, 0), new(x - rod, r.L * 0.93f, 0)], rod * 0.9f, 4, 0.5f);
        else if (kind == "scraper") m.Block(f, new(-x, r.L - rod * 1.4f, -t), new(x, r.L, t), 0, Edges.None, Faces.None, 0);
        else
        {
            m.Block(f, new(-x, r.L * 0.78f, -t), new(x, r.L, -t + 0.004f * r.S), hide: Faces.None);
            Maker.Sides(s => m.Block(f, new(s > 0 ? x - 0.004f * r.S : -x, r.L * 0.78f, -t), new(s > 0 ? x : -x + 0.004f * r.S, r.L, t), 0, Edges.None, Faces.Bottom, 1, p => p.Y > r.L * 0.9f && p.Z > 0 ? p with { Z = -t * 0.4f } : p));
            m.Block(f, new(-x, r.L * 0.78f, -t), new(x, r.L * 0.78f + 0.004f * r.S, t));
        }
    }) { Aliases = ["fire_iron"], Wooden = false, Hand = 0.1f };

    public static readonly HandTool Ladle = new("ladle", "Ladle", 0.40f, 0.10f, 0.07f, 130,
        [new("soup", "For soup"), new("casting", "For casting")], (m, kind, r) =>
    {
        var f = Forged(m);
        float x = r.B / 2, t = r.T / 2, y = r.L - x, rod = 0.005f * r.S, wall = 0.004f * r.S;
        // The bowl opens to +Z.
        m.At(Forward(0, y), () => m.Lathe(f, [(x * 0.42f, -t), (x * 0.84f, -t * 0.3f), (x, t * 0.7f), (x - wall, t * 0.7f), (x * 0.62f, -t * 0.55f), (0, -t * 0.7f)], 8, crease: 50, bottom: true));
        float back = y - x * 0.92f;
        if (kind == "casting") { m.Block(f, new(-rod, r.L * 0.36f, t * 0.35f - rod), new(rod, back, t * 0.35f + rod), hide: Faces.Top); m.At(0, 0, t * 0.35f, () => m.Lathe(m.Wood.Shade(1.1f), [(rod * 2.2f, 0), (rod * 2.8f, r.L * 0.1f), (rod * 2, r.L * 0.36f)], 6, true, 80, bottom: true, top: true)); }
        else m.Tube(f, [new(0, back, t * 0.45f), new(0, r.L * 0.10f, t * 0.45f), new(0, rod, t * 0.2f), new(0, r.L * 0.03f, -t * 0.3f)], rod, 4);
    }) { Hand = 0.18f, WorksForward = true };
}
