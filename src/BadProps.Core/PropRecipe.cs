using System.Collections.Immutable;
using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BadProps.Core;

/// <summary>The lower end of a chimney that a fireplace or stove has to meet, in the prop's own coordinates.</summary>
public sealed record Chimney(Vector3 At, Vector2 Size);

/// <summary>How much is modelled for close by. The levels for further away are the same.</summary>
public enum Detail
{
    /// <summary>For playing: cut edges only where they show, boards in the texture.</summary>
    Lean,
    /// <summary>For things a player looks at for long: every board and edge is there. Two to three times the triangles.</summary>
    Rich,
}

/// <summary>What kind of hands it has been through. Sizes, parts and options are the same.</summary>
public enum Look
{
    /// <summary>Planed and joined with care.</summary>
    Neat,
    /// <summary>Uneven boards, crooked legs, chipped edges, cracks and rust. It has textures of its own.</summary>
    Rustic,
    /// <summary>As if drawn by hand: bowed boards, splayed legs, thick soft edges and nothing square. It is as worn as the rustic one and has the same textures.</summary>
    Stylized,
}

/// <summary>Everything needed to make one prop again, to the last byte.</summary>
public sealed record PropRecipe
{
    public const string Format = "badprops-1";

    public string Name { get; init; } = "";
    public string Type { get; init; } = "stool";
    public Era Era { get; init; }
    public Mount Mount { get; init; }
    /// <summary>Whose colours it has: the name of a <see cref="VillageStyle"/>, or nothing.</summary>
    public string Village { get; init; } = "";
    public Vector3 Size { get; init; }
    /// <summary>From 0, a hovel, to 1, a palace.</summary>
    public float Wealth { get; init; } = 0.45f;
    /// <summary>From 0, fresh from the workshop, to 1, nearly firewood.</summary>
    public float Wear { get; init; } = 0.3f;
    public Detail Detail { get; init; }
    public Look Look { get; init; }
    /// <summary>The wear it shows. Nothing rustic is new.</summary>
    internal float Age => Look != Look.Neat ? 0.5f + Wear * 0.5f : Wear;
    /// <summary>Stylized, and free to be out of shape. What has to fit something else, like rails or a chimney, is only rustic then, and so are most things that come out of a factory.</summary>
    internal bool Bent => Look == Look.Stylized && Bending > 0 && !Definition.Joins && Chimney is null;
    /// <summary>How far <see cref="Wonk"/> may go.</summary>
    internal float Bending => Era is Era.Medieval or Era.Fantasy ? 1 : Definition.FactoryBend;
    public ulong Seed { get; init; } = 1;
    public Chimney? Chimney { get; init; }
    /// <summary>Only what differs from the defaults of the type.</summary>
    public ImmutableSortedDictionary<string, string> Settings { get; init; } = ImmutableSortedDictionary.Create<string, string>(StringComparer.Ordinal);

    public PropType Definition => Catalog.Get(Type);
    public string FileName => Name != "" ? string.Concat(Name.Select(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' ? c : '_')) : Type;

    public static PropRecipe For(string type)
    {
        var t = Catalog.Get(type);
        return new() { Type = t.Id, Era = t.Eras[0], Mount = t.Mounts[0], Size = t.UsualSize(t.Mounts[0]) };
    }

    public string this[string key] => Settings.TryGetValue(key, out var value) ? value : Setting(key).Default;

    private Setting Setting(string key) => Definition.Settings.FirstOrDefault(s => s.Key == key)
        ?? throw new FormatException($"A {Type} has no setting '{key}'. It has: {string.Join(", ", Definition.Settings.Select(s => s.Key))}.");

    public PropRecipe With(string key, string value)
    {
        var setting = Setting(key);
        value = setting.Check(value);
        return this with { Settings = value == setting.Default ? Settings.Remove(key) : Settings.SetItem(key, value) };
    }

    /// <summary>Another way to hang it up, in the size that goes with it.</summary>
    public PropRecipe On(Mount mount) => mount == Mount ? this : this with { Mount = mount, Size = Definition.UsualSize(mount) };

    /// <summary>Throws a <see cref="FormatException"/> if it cannot be made.</summary>
    public PropRecipe Checked()
    {
        var t = Definition;
        if (!t.Eras.Contains(Era)) throw new FormatException($"There is no {Word(Era)} {Type}. It comes as: {string.Join(", ", t.Eras.Select(Word))}.");
        if (!t.Mounts.Contains(Mount)) throw new FormatException($"A {Type} cannot be mounted on the {Word(Mount)}. It takes: {string.Join(", ", t.Mounts.Select(m => Word(m)))}.");
        if (!(Size.X > 0 && Size.Y > 0 && Size.Z > 0 && Size.Length() < 100)) throw new FormatException("The size needs three numbers above 0, in metres.");
        VillageStyle.Find(Village);
        // Rounded as in the file, so that the file makes the same prop.
        var clean = this with { Type = t.Id, Size = new(Round(Size.X), Round(Size.Y), Round(Size.Z)), Wealth = Round(Unit(Wealth, "wealth")), Wear = Round(Unit(Wear, "wear")),
            Chimney = Chimney is { } c ? new(new(Round(c.At.X), Round(c.At.Y), Round(c.At.Z)), new(Round(c.Size.X), Round(c.Size.Y))) : null, Settings = Settings.Clear() };
        foreach (var (key, value) in Settings) clean = clean.With(key, value);
        return clean;

        static float Unit(float v, string what) => v is >= 0 and <= 1 ? v : throw new FormatException($"{what} goes from 0 to 1.");
    }

    // ---------------------------------------------------------------- text

    public static string Word<T>(T value) where T : struct, Enum => value.ToString().ToLowerInvariant();
    public static T Parse<T>(string text) where T : struct, Enum => Enum.TryParse<T>(text, true, out var v) && Enum.IsDefined(v) && !char.IsAsciiDigit(text[0]) ? v
        : throw new FormatException($"'{text}' is not one of: {string.Join(", ", Enum.GetNames<T>()).ToLowerInvariant()}.");

    public static JsonArray Numbers(Vector3 v) => new(Round(v.X), Round(v.Y), Round(v.Z));
    // Without the minus that rounding leaves on a zero.
    public static float Round(float v) => MathF.Round(v, 4) + 0f;

    public static Vector3 Vector(JsonNode? node, string what)
    {
        try { if (node is JsonArray { Count: 3 } a) return new((float)a[0]!, (float)a[1]!, (float)a[2]!); }
        catch (Exception e) when (e is InvalidOperationException or NullReferenceException) { }
        throw new FormatException($"{what} needs three numbers.");
    }

    public JsonObject ToNode()
    {
        var json = new JsonObject { ["format"] = Format };
        if (Name != "") json["name"] = Name;
        json["type"] = Type;
        json["era"] = Word(Era);
        json["mount"] = Word(Mount);
        if (Village != "") json["village"] = Village;
        json["size"] = Numbers(Size);
        json["wealth"] = Round(Wealth);
        json["wear"] = Round(Wear);
        if (Detail != Detail.Lean) json["detail"] = Word(Detail);
        if (Look != Look.Neat) json["look"] = Word(Look);
        json["seed"] = Seed;
        if (Chimney is { } c) json["chimney"] = new JsonObject { ["at"] = Numbers(c.At), ["size"] = new JsonArray(Round(c.Size.X), Round(c.Size.Y)) };
        if (Settings.Count > 0) json["settings"] = new JsonObject(Settings.Select(s => KeyValuePair.Create(s.Key, (JsonNode?)JsonValue.Create(s.Value))));
        return json;
    }

    public string ToJson() => ToNode().ToJsonString(new JsonSerializerOptions { WriteIndented = true });

    public static PropRecipe FromJson(string text)
    {
        JsonNode? node;
        try { node = JsonNode.Parse(text); }
        catch (JsonException e) { throw new FormatException("This is not a recipe: " + e.Message); }
        return FromNode(node);
    }

    public static PropRecipe FromNode(JsonNode? node)
    {
        if (node is not JsonObject o || (string?)o["format"] != Format) throw new FormatException($"This is not a {Format} recipe.");
        try
        {
            var r = For((string?)o["type"] ?? throw new FormatException("The recipe has no type."));
            r = r with
            {
                Name = (string?)o["name"] ?? "", Village = (string?)o["village"] ?? "", Era = o["era"] is { } era ? Parse<Era>((string)era!) : r.Era, Mount = o["mount"] is { } mount ? Parse<Mount>((string)mount!) : r.Mount,
                Wealth = (float?)o["wealth"] ?? r.Wealth, Wear = (float?)o["wear"] ?? r.Wear, Detail = o["detail"] is { } detail ? Parse<Detail>((string)detail!) : r.Detail, Look = o["look"] is { } look ? Parse<Look>((string)look!) : r.Look, Seed = o["seed"] is { } seed ? Whole(seed) : r.Seed,
                Chimney = o["chimney"] is JsonObject c ? new Chimney(Vector(c["at"], "chimney"), Pair(c["size"])) : null,
            };
            r = r with { Size = o["size"] is { } size ? Vector(size, "size") : r.Definition.UsualSize(r.Mount) };
            if (o["settings"] is JsonObject settings) foreach (var (key, value) in settings) r = r.With(key, value?.ToString() ?? "");
            return r.Checked();
        }
        catch (InvalidOperationException e) { throw new FormatException("The recipe has a value of the wrong kind: " + e.Message); }
    }

    /// <summary>A seed. Some programs, Godot among them, write every number with a decimal point.</summary>
    internal static ulong Whole(JsonNode node)
    {
        if (node is not JsonValue v) throw new FormatException("seed needs a whole number.");
        if (v.TryGetValue(out ulong whole)) return whole;
        return v.TryGetValue(out double d) && d >= 0 && d < 1ul << 53 && d == Math.Floor(d) ? (ulong)d : throw new FormatException("seed needs a whole number, 0 or more.");
    }

    internal static Vector2 Pair(JsonNode? node) => node is JsonArray { Count: 2 } a ? new((float)a[0]!, (float)a[1]!) : throw new FormatException("size of a chimney needs two numbers.");
    public static float Parse(string text, string what) => float.TryParse(text, CultureInfo.InvariantCulture, out float v) && float.IsFinite(v) ? v : throw new FormatException($"{what} needs a number like 0.5, not '{text}'.");
}
