using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>The room one tool has, in its own coordinates: its handle goes up from 0 to <paramref name="L"/>, and it is centred in the other two directions.</summary>
/// <param name="L">Along the handle, Y.</param>
/// <param name="B">Along X, where the working side points on most tools.</param>
/// <param name="T">Along Z.</param>
/// <param name="S">How large it is compared to the usual size, for everything that has no size of its own.</param>
internal readonly record struct Room(float L, float B, float T, float S);

/// <summary>
/// A tool that somebody picks up. It is built upright, as if a hand held it, and <see cref="Put"/> lays it down, hangs it up or leans it against something.
/// </summary>
internal sealed record HandTool(string Id, string Label, float Length, float Breadth, float Thick, int Budget, Option[] Kinds, Action<Maker, string, Room> Build)
{
    public string About { get; init; } = "";
    public Era[] Eras { get; init; } = [Era.Medieval, Era.Fantasy, Era.Modern];
    public string[] Aliases { get; init; } = [];
    /// <summary>Whether it has a wooden part whose wood can be chosen, and a metal one.</summary>
    public bool Wooden { get; init; } = true;
    public bool Metal { get; init; } = true;
    /// <summary>Usually found on the ground rather than on a table.</summary>
    public bool Long => Length > 0.6f;
    public bool Hangs { get; init; } = true;
    /// <summary>Leans and hangs with its working end down.</summary>
    public bool HeadDown { get; init; }
    /// <summary>Half the thickness of the handle at its end, which touches the ground when the tool lies on a thick head. 0 if it lies flat.</summary>
    public float Butt { get; init; }
    /// <summary>Where the first and the second hand hold it, as parts of the length. 0 if it takes only one.</summary>
    public float Hand { get; init; } = 0.2f;
    public float Other { get; init; }
    /// <summary>The working side is at +Z instead of +X, as on a shovel.</summary>
    public bool WorksForward { get; init; }

    public static readonly ChoiceSetting Metals = Setting.Choice("metal", "Metal", new("iron", "Iron", 0, 0.75f), new("steel", "Steel", 0.6f), new("bronze", "Bronze", 2), new("gold", "Gold", 2));

    /// <summary>The metal of tools. No two pieces are equally dark.</summary>
    public static Finish Forged(Maker m) => m.Metal.Shade(1.08f + m.Random("forged").Around(0.10f));

    /// <summary>A round wooden handle, thicker at its end.</summary>
    public static void Haft(Maker m, float r, float y0, float y1, float x = 0, float swell = 1.2f, bool top = false, Finish? f = null)
        => m.Lathe(f ?? m.Wood.Shade(1.1f), [(r * swell, y0), (r * 0.94f, Geo.Lerp(y0, y1, 0.22f)), (r, y1)], 6, true, 60, bottom: true, top: top, warp: p => new(p.X + x, p.Y, p.Z * 0.84f));

    public PropType Type()
    {
        Vector3 lies = new(Length, Thick, Breadth), hangs = new(Breadth, Length, Thick);
        return new(Id, Label, Category.Tools)
        {
            About = About != "" ? About : Long ? "Lies on the ground. In a place taller than wide it leans against what is behind it." : "",
            Eras = Eras,
            Mounts = [Long ? Mount.Floor : Mount.Surface, .. Long ? Array.Empty<Mount>() : [Mount.Floor], .. Hangs ? new[] { Mount.Wall } : []],
            Size = lies, OtherSizes = [(Mount.Wall, hangs)],
            // Small enough and large enough for every way it can be put.
            Min = Rounded(new Vector3(MathF.Min(Length, Breadth), Thick, MathF.Min(Thick, Breadth)) * 0.5f),
            Max = Rounded(new Vector3(Length, Length, MathF.Max(Breadth, MathF.Max(Thick, Length * 0.3f))) * 1.7f),
            Budget = Budget, Aliases = Aliases,
            Settings = [.. Kinds.Length > 1 ? new Setting[] { Setting.Choice("kind", "Kind", Kinds) } : [], .. Metal ? new Setting[] { Metals } : [], .. Wooden ? new Setting[] { Common.Wood } : []],
            Make = m => Put(m, Kinds.Length > 1 ? m.Choice("kind") : Kinds.Length == 1 ? Kinds[0].Id : ""),
        };
        static Vector3 Rounded(Vector3 v) => new(MathF.Round(v.X, 3), MathF.Round(v.Y, 3), MathF.Round(v.Z, 3));
    }

    private void Put(Maker m, string kind)
    {
        bool hangs = m.Mount == Mount.Wall, leans = !hangs && m.H > m.W;
        float length = hangs || leans ? m.H : m.W, breadth = hangs || leans ? m.W : m.D, thick = hangs ? m.D : leans ? MathF.Min(m.D * 0.7f, length * Thick / Length) : m.H, slope = 0;
        // A place may be a box of any shape, but a tool keeps more or less its own.
        length = MathF.Min(length, 1.9f * MathF.Min(breadth / Breadth, thick / Thick) * Length);
        breadth = MathF.Min(breadth, 1.9f * length * Breadth / Length);
        thick = MathF.Min(thick, 1.9f * length * Thick / Length);
        if (leans)
        {
            slope = MathF.Min(0.30f, MathF.Asin(Math.Clamp((m.D - thick) / length, 0, 1)));
            length = (length - thick * MathF.Sin(slope)) / MathF.Cos(slope);
        }
        var up = !HeadDown ? Matrix4x4.Identity : Matrix4x4.CreateRotationZ(MathF.PI) * Matrix4x4.CreateTranslation(0, length, 0);
        m.At(hangs ? up * Matrix4x4.CreateTranslation(0, -length / 2, thick / 2)
            : leans ? up * Matrix4x4.CreateRotationX(-slope) * Matrix4x4.CreateTranslation(0, (HeadDown || Butt == 0 ? thick / 2 : Butt) * MathF.Sin(slope), length * MathF.Sin(slope) / 2)
            : Lying(length, thick), () => Make(m, kind, length, breadth, thick));
    }

    /// <summary>On its side, with the head to the right and the working side to the front. The origin is below its middle.</summary>
    private Matrix4x4 Lying(float length, float thick)
    {
        // The end of the handle comes down to the ground too.
        float drop = Butt == 0 ? 0 : MathF.Max(0, thick / 2 - Butt * length / Length);
        return Matrix4x4.CreateTranslation(0, -length, 0) * Matrix4x4.CreateRotationX(MathF.Asin(drop / length)) * new Matrix4x4(0, 0, 1, 0, 1, 0, 0, 0, 0, 1, 0, 0, length / 2, thick / 2, 0, 1);
    }

    /// <summary>One of several things in a prop, lying around <paramref name="at"/> and turned.</summary>
    public void Lie(Maker m, string kind, Vector3 at, float turn, float size = 1)
        => m.At(Lying(Length * size, Thick * size) * Geo.Place(at, turn), () => Make(m, kind, Length * size, Breadth * size, Thick * size, false));

    /// <summary>One of several things in a prop, upright on its handle or, turned over, on its head.</summary>
    public void Stand(Maker m, string kind, Matrix4x4 place, float size = 1)
        => m.At(place, () => Make(m, kind, Length * size, Breadth * size, Thick * size, false));

    private void Make(Maker m, string kind, float length, float breadth, float thick, bool grips = true)
    {
        // Alone it may be held in front of the camera, among others it may not.
        m.Fine = grips;
        // Tools are thin. Left to itself, a handle would be gone from a few steps away.
        m.Always(() => Build(m, kind, new(length, breadth, thick, length / Length)));
        if (!grips) return;
        var works = WorksForward ? Vector3.UnitZ : Vector3.UnitX;
        m.Grip("grip", new(0, Hand * length, 0), works, Vector3.UnitY);
        if (Other > 0) m.Grip("support", new(0, Other * length, 0), works, Vector3.UnitY);
    }
}
