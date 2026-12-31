using System.Numerics;

namespace BadProps.Core;

public enum Era { Medieval, Fantasy, SciFi, Modern }

/// <summary>
/// What a prop hangs on or stands on, which is also where its origin is: the middle of the base for floor and surface,
/// the point of contact for wall and ceiling.
/// </summary>
public enum Mount { Floor, Surface, Wall, Ceiling }

public enum Category { Furniture, Storage, Household, Lighting, Fire, Workshop, Tools, Harbour, Yard, Camp, Mining, Magic, Worship, Cargo, Airfield, Street, Military }

/// <summary>Something the user can set for one type of prop. The panel in the app and the options of the command line come from these.</summary>
public abstract record Setting(string Key, string Label, string Help)
{
    public abstract string Default { get; }
    /// <summary>The value in its usual spelling, or a <see cref="FormatException"/> that says what is possible.</summary>
    public abstract string Check(string value);

    public static NumberSetting Number(string key, string label, float usual, float min, float max, float step, string help = "") => new(key, label, usual, min, max, step, help);
    public static SwitchSetting Switch(string key, string label, bool on, string help = "") => new(key, label, on, help);
    /// <summary>One of several. Unless told otherwise, wealth and seed choose.</summary>
    public static ChoiceSetting Choice(string key, string label, params Option[] options) => new(key, label, options, "");
}

public sealed record NumberSetting(string Key, string Label, float Usual, float Min, float Max, float Step, string Help) : Setting(Key, Label, Help)
{
    public override string Default => Text(Usual);
    public override string Check(string value) => float.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, out float v) && float.IsFinite(v) ? Text(Math.Clamp(MathF.Round(v / Step) * Step, Min, Max))
        : throw new FormatException($"{Key} needs a number from {Text(Min)} to {Text(Max)}, not '{value}'.");
    private static string Text(float v) => MathF.Round(v, 3).ToString(System.Globalization.CultureInfo.InvariantCulture);
}

public sealed record SwitchSetting(string Key, string Label, bool On, string Help) : Setting(Key, Label, Help)
{
    public override string Default => On ? "yes" : "no";
    public override string Check(string value) => value.ToLowerInvariant() switch { "yes" or "true" or "1" => "yes", "no" or "false" or "0" => "no", _ => throw new FormatException($"{Key} is yes or no, not '{value}'.") };
}

/// <param name="From">The least wealth it suits, when nobody chooses.</param>
/// <param name="To">The most.</param>
public sealed record Option(string Id, string Label, float From = 0, float To = 1);

public sealed record ChoiceSetting(string Key, string Label, Option[] Options, string Help) : Setting(Key, Label, Help)
{
    public const string Auto = "auto";
    public override string Default => Auto;
    public override string Check(string value) => value == Auto || Options.Any(o => o.Id == value) ? value : throw new FormatException($"{Key} is one of: {string.Join(", ", Options.Select(o => o.Id).Prepend(Auto))}; not '{value}'.");
}

/// <summary>
/// One kind of prop: what it is called, how big it may be, what can be set and how it is put together.
/// Adding one means writing such an object and naming it in <see cref="Catalog"/>. Nothing else has to change.
/// </summary>
public sealed record PropType(string Id, string Label, Category Category)
{
    public string About { get; init; } = "";
    public Era[] Eras { get; init; } = [Era.Medieval];
    /// <summary>The first one is the usual one.</summary>
    public Mount[] Mounts { get; init; } = [Mount.Floor];
    /// <summary>Width, height and depth in metres.</summary>
    public required Vector3 Size { get; init; }
    public required Vector3 Min { get; init; }
    public required Vector3 Max { get; init; }
    /// <summary>The size for another mount, where it differs.</summary>
    public (Mount Mount, Vector3 Size)[] OtherSizes { get; init; } = [];
    /// <summary>Most triangles it may have from close by, whatever its settings.</summary>
    public required int Budget { get; init; }
    public Setting[] Settings { get; init; } = [];
    /// <summary>Other names that slots may use for it.</summary>
    public string[] Aliases { get; init; } = [];
    /// <summary>A place for another type with this tag is meant for this one, like a bed tagged futon.</summary>
    public (string Type, string Tag)? For { get; init; }
    /// <summary>It continues in the next piece or is built to fit a place, so no look may bend it.</summary>
    public bool Joins { get; init; }
    /// <summary>How much of the bending that hand-made things get in the stylized look suits this one from a factory. 0 leaves it straight.</summary>
    public float FactoryBend { get; init; }
    /// <summary>It comes with a broken version. <see cref="Make"/> builds that too, in pieces, when <see cref="Maker.Broken"/> says so.</summary>
    public bool Breaks { get; init; }
    public required Action<Maker> Make { get; init; }

    public Vector3 UsualSize(Mount mount) => OtherSizes.FirstOrDefault(o => o.Mount == mount) is { Size: var s } && s != default ? s : Size;
    public Vector3 Fit(Vector3 size) => Vector3.Clamp(size, Min, Max);
}

/// <summary>A place where something is used or happens, in the prop's own coordinates.</summary>
/// <param name="Kind">sit, sleep, open, fire, light, grip, support, track or join.</param>
/// <param name="Color">For lights: linear RGB.</param>
/// <param name="Range">For lights: metres.</param>
/// <param name="Up">For grips: along the handle, towards the head of the tool.</param>
public sealed record Use(string Kind, Vector3 At, Vector3? Facing = null, Vector3? Color = null, float Range = 0, Vector3? Up = null);

/// <summary>A flat place where something smaller can stand.</summary>
public sealed record Shelfspace(Vector3 At, Vector2 Size, float Clear);

/// <summary>A simple solid for physics: a box, or an upright cylinder if <paramref name="Round"/>.</summary>
/// <param name="Part">The moving part it belongs to, if any. Its place is given for the closed part.</param>
public sealed record Solid(Vector3 Min, Vector3 Max, bool Round = false, string Part = "");

/// <summary>What it is mostly made of, for sounds, sparks and bullet holes.</summary>
public enum Material { Metal, Wood, Plastic, Glass, Concrete, Cloth }

public enum Hazard { None, Explosive, Flammable, Electric, Gas }

/// <summary>A point where a cable can be hooked, and the way it may pull there.</summary>
public sealed record Anchor(Vector3 At, Vector3 Way);

/// <summary>What a game's physics need to know.</summary>
/// <param name="Mass">Kilograms.</param>
/// <param name="Fixed">It stands in the ground, or is too heavy to push, until something hits it hard.</param>
public sealed record Physics(float Mass, Material Material, bool Fixed = false, bool Floats = false, Hazard Hazard = Hazard.None)
{
    public IReadOnlyList<Anchor> Anchors { get; init; } = [];
}

/// <summary>A piece of a broken prop. Its node has its origin in its middle.</summary>
public sealed record Shard(PropPart Part, Vector3 Size, float Mass);

/// <summary>How a part moves. Its node has its origin on the hinge.</summary>
/// <param name="Slides">Metres along the axis instead of degrees around it.</param>
/// <param name="Rest">Where it stands in the exported file. 0 is closed.</param>
public sealed record Motion(Vector3 Axis, float Max, float Rest, bool Slides = false)
{
    public Matrix4x4 At(float value) => Slides ? Matrix4x4.CreateTranslation(Axis * value) : Matrix4x4.CreateFromAxisAngle(Axis, Geo.Radians(value));
}
