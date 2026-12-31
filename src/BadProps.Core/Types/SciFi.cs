using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>
/// Short ways to describe what a company in space buys: thick plates in one colour on a dark frame, a little of the owner's colour, and small lamps.
/// All of it is straight, whatever the look.
/// </summary>
internal static class SciFi
{
    /// <summary>The colour of the plates.</summary>
    public static readonly Setting Color = Common.Paint(1, "white", "bone", "grey", "graphite", "sand", "olive");
    /// <summary>The colour of whoever owns it. The small lamps go with it.</summary>
    public static readonly ChoiceSetting Accent = Setting.Choice("accent", "Owner's colour", new("orange", "Orange"), new("yellow", "Yellow", 2), new("red", "Red", 2), new("blue", "Blue", 2), new("turquoise", "Turquoise", 2), new("green", "Green", 2), new("white", "White", 2));
    public static Vector3 V(float x, float y, float z) => new(x, y, z);
    public static readonly Setting Open = Modern.Open, Lit = Modern.Lit, Sign = Setting.Switch("label", "Place for a sign", false);

    public static PropType Type(string id, string label, Category category, Vector3 size, int budget, string about, Setting[] settings, Action<Maker> make, bool breaks = false, bool joins = false, Vector3? min = null, Vector3? max = null, string[]? aliases = null, (string, string)? @for = null, Mount[]? mounts = null)
        => Modern.Type(id, label, category, size, budget, about, [Color, Accent, .. settings], make, breaks, joins, 0, min, max, mounts: mounts, aliases: aliases, @for: @for) with { Eras = [Era.SciFi] };

    public static Finish Hull(Maker m) => m.Painted(Bands.Plate).Shade(m.Random("sun").Between(0.92f, 1.02f));
    public static Finish Frame(Maker m) => m.Painted(Bands.Plate, "graphite").Shade(m.Random("sun").Between(0.94f, 1.04f));
    public static Finish Trim(Maker m) => m.Painted(Bands.Plate, m.Choice("accent"));
    public static Finish Warning(Maker m) => m.Painted(Bands.Hazard, m.Choice("accent"));
    /// <summary>For floors that people walk on.</summary>
    public static Finish Deck { get; } = new(Bands.Deck, new(0.62f, 0.64f, 0.66f));
    /// <summary>A second colour next to the frame and the plates.</summary>
    public static Finish Coat(Maker m, string color) => m.Painted(Bands.Plate, color);
    /// <summary>What people sit and lie on: 'dark' or 'white', or 'accent' for the owner's colour.</summary>
    public static Finish Padding(Maker m, string color) => color == "dark" ? new(Bands.Cloth, new(0.17f, 0.18f, 0.20f)) : m.Painted(Bands.Cloth, color == "accent" ? m.Choice("accent") : color);
    /// <summary>A large piece of cloth, for tents and parachutes. The weave and its stains are as much larger as the cloth is.</summary>
    public static void Canvas(Maker m, Finish f, params Vector3[] corners) => m.Enlarged(5, () => m.Patch(f, [.. corners.Select(p => p / 5)]));
    /// <summary>The lamp that goes with the owner's colour.</summary>
    public static string Light(Maker m) => m.Choice("accent") switch { "orange" or "yellow" => "amber", "turquoise" => "blue", var c => c };

    /// <summary>Upright, with eight flat sides at every level, one of which looks to the front.</summary>
    public static void Octagon(Maker m, Finish f, (float R, float Y)[] profile) => m.Lathe(f, profile, 8, facets: true, top: true, bottom: m.Broken, turn: MathF.PI / 8, open: (_, _) => false);

    /// <summary>Which of the coloured lamps on the texture that is.</summary>
    public static int LightIndex(Maker m) => Array.IndexOf(["red", "green", "blue", "amber", "white"], Light(m));

    /// <summary>A round lamp in the owner's colour or another one, upright like a lathe. It goes into <see cref="Maker.Glowing"/>.</summary>
    public static void GlowingDrum(Maker m, float radius, float low, float high, int sides, int? light = null)
    {
        float u = (light ?? LightIndex(m)) / 5f;
        for (int i = 0; i < sides; i++)
        {
            float a = MathF.Tau * i / sides, b = MathF.Tau * (i + 1) / sides;
            Vector3 from = new(MathF.Sin(a) * radius, low, MathF.Cos(a) * radius), to = new(MathF.Sin(b) * radius, low, MathF.Cos(b) * radius);
            m.Picture(new(Bands.Signal, Vector3.One), from, to - from, new(0, high - low, 0), u + 0.04f, u + 0.16f);
        }
    }

    /// <summary>A square bar on two short legs, along X. It rises from the origin to <paramref name="rise"/> along Y, or along Z on a side.</summary>
    public static void Handle(Maker m, Finish f, float half, float rise, float thick, Vector3 way)
    {
        bool up = way.Y > 0;
        Vector3 At(float x, float off, float across) => up ? new(x, off, across) : new(x, across, off);
        void Part(float x0, float off0, float x1, float off1, Faces hide) { var (a, b) = (At(x0, off0, -thick / 2), At(x1, off1, thick / 2)); m.Always(() => m.Box(f, a.X, a.Y, a.Z, b.X, b.Y, b.Z, 0, hide)); }
        Part(-half, rise - thick, half, rise, Faces.None);
        float leg = MathF.Max(rise - thick, 0.001f);
        Maker.Sides(s => Part(s * half, 0, s * (half - thick), leg, up ? Faces.Top | Faces.Bottom : Faces.Front | Faces.Back));
    }

    /// <summary>A lamp that shines downwards. Its light is seen from below and from the long sides.</summary>
    public static void Downlight(Maker m, string name, Vector3 min, Vector3 max, string color, bool lit, float range)
    {
        int i = Array.IndexOf(["red", "green", "blue", "amber", "white"], color);
        var light = Bands.SignalColor(i);
        m.Always(() => m.Box(Maker.Pvc(light.X * 0.45f + 0.05f, light.Y * 0.45f + 0.05f, light.Z * 0.45f + 0.05f), min.X, min.Y, min.Z, max.X, max.Y, max.Z, 0, Faces.Top));
        if (lit) m.Glowing(name, (min + max) / 2, () =>
        {
            const float e = 0.003f;
            Finish f = new(Bands.Signal, Vector3.One);
            Vector3 wide = new(max.X - min.X, 0, 0), up = new(0, max.Y - min.Y, 0), deep = new(0, 0, max.Z - min.Z);
            float u0 = (i + 0.2f) / 5, u1 = (i + 0.8f) / 5;
            m.Picture(f, new(min.X, min.Y - e, min.Z), wide, deep, u0, u1);
            m.Picture(f, new(min.X, min.Y, max.Z + e), wide, up, u0, u1);
            m.Picture(f, new(max.X, min.Y, min.Z - e), -wide, up, u0, u1);
        });
        m.Shine("light", new((min.X + max.X) / 2, min.Y - 0.02f, (min.Z + max.Z) / 2), lit ? light : default, lit ? range : 0, -Vector3.UnitY);
    }

    /// <summary>Two places where the next piece goes on, at the left and right end.</summary>
    public static void JoinsAtBothEnds(Maker m) => Maker.Sides(s => m.Use("join", new(s * m.W / 2, 0, 0), Vector3.UnitX * s));
}
