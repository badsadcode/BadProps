using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BadProps.Core;

/// <summary>
/// A place that another generator left for a prop: the object "prop" in the extras of a glTF node. docs/prop-types.md has the format.
/// </summary>
public static class Slot
{
    private static readonly Dictionary<string, Func<PropRecipe, PropRecipe>> Words = new()
    {
        ["poor"] = r => r with { Wealth = 0.12f }, ["common"] = r => r with { Wealth = 0.45f }, ["rich"] = r => r with { Wealth = 0.88f }, ["noble"] = r => r with { Wealth = 1 },
        ["new"] = r => r with { Wear = 0.05f }, ["old"] = r => r with { Wear = 0.6f }, ["worn"] = r => r with { Wear = 0.7f }, ["ruined"] = r => r with { Wear = 1 }, ["rustic"] = r => r with { Look = Look.Rustic }, ["stylized"] = r => r with { Look = Look.Stylized },
        ["medieval"] = r => To(r, Era.Medieval), ["fantasy"] = r => To(r, Era.Fantasy), ["scifi"] = r => To(r, Era.SciFi), ["sci_fi"] = r => To(r, Era.SciFi), ["modern"] = r => To(r, Era.Modern),
    };

    private static PropRecipe To(PropRecipe r, Era era) => r.Definition.Eras.Contains(era) ? r with { Era = era } : r;

    /// <summary>
    /// The recipe that fills a slot. A tag may lead to another type, like futon on a bed. Tags that name wealth, wear, an era or an option of the type (like "oak") are used, others are left alone,
    /// because a slot may say more than a prop needs to know.
    /// </summary>
    public static PropRecipe Fill(JsonNode? prop)
    {
        if (prop is JsonObject { Count: > 0 } outer && outer["prop"] is JsonObject inner) prop = inner;
        if (prop is not JsonObject o || o["type"] is null) throw new FormatException("A slot is an object with at least a type, like {\"type\":\"chest\"}.");
        try
        {
            string[] tags = [.. (o["tags"] as JsonArray ?? []).Select(t => (string?)t ?? "")];
            var r = PropRecipe.For(Catalog.Meant((string)o["type"]!, tags));
            if (o["mount"] is { } mount) r = r.On(Usable(r.Definition, PropRecipe.Parse<Mount>((string)mount!)));
            if (o["size"] is { } size) r = r with { Size = PropRecipe.Vector(size, "size") };
            if (o["seed"] is { } seed) r = r with { Seed = PropRecipe.Whole(seed) };
            r = Tagged(r, tags);
            if (o["connect"] is JsonArray ends && ends.FirstOrDefault(e => (string?)e?["kind"] == "chimney") is { } end) r = r with { Chimney = new Chimney(PropRecipe.Vector(end["at"], "chimney"), PropRecipe.Pair(end["size"])) };
            return r.Checked();
        }
        catch (InvalidOperationException e) { throw new FormatException("The slot has a value of the wrong kind: " + e.Message); }
    }

    public static PropRecipe Fill(string json)
    {
        try { return Fill(JsonNode.Parse(json)); }
        catch (JsonException e) { throw new FormatException("This is not JSON: " + e.Message); }
    }

    public static PropRecipe Tagged(PropRecipe r, IEnumerable<string> tags)
    {
        foreach (string tag in tags)
        {
            if (Words.TryGetValue(tag, out var word)) r = word(r);
            // "medieval" is both an era and a village.
            if (VillageStyle.All.Any(s => s.Id == tag)) r = r with { Village = tag };
            if (word is not null) continue;
            if (r.Definition.Settings.OfType<ChoiceSetting>().FirstOrDefault(s => s.Options.Any(o => o.Id == tag)) is { } choice) r = r.With(choice.Key, tag);
        }
        return r;
    }

    // Floor and surface have the same origin, so one stands in for the other.
    private static Mount Usable(PropType type, Mount wanted) => type.Mounts.Contains(wanted) ? wanted
        : wanted is Mount.Floor or Mount.Surface && type.Mounts.FirstOrDefault(m => m is Mount.Floor or Mount.Surface, Mount.Wall) is var other and not Mount.Wall ? other : wanted;

    // Without a village it doesn't say "medieval", which would be read as one. That era goes without saying.
    private static IEnumerable<string> Tags(PropRecipe r)
    {
        if (r.Era != r.Definition.Eras[0] || r.Era != Era.Medieval) yield return PropRecipe.Word(r.Era);
        if (r.Village != "") yield return r.Village;
        yield return r.Wealth < 0.3f ? "poor" : r.Wealth > 0.7f ? "rich" : "common";
        if (r.Look != Look.Neat) yield return PropRecipe.Word(r.Look);
    }

    /// <summary>What an exported prop says about itself, in the same words.</summary>
    public static JsonObject Describe(Prop prop)
    {
        var r = prop.Recipe;
        var json = new JsonObject
        {
            ["type"] = r.Type, ["size"] = PropRecipe.Numbers(r.Size), ["mount"] = PropRecipe.Word(r.Mount),
            ["tags"] = new JsonArray([.. Tags(r).Select(t => (JsonNode)t)]), ["seed"] = r.Seed,
        };
        if (prop.Uses.Count > 0)
            json["use"] = new JsonArray([.. prop.Uses.Select(u =>
            {
                var use = new JsonObject { ["kind"] = u.Kind, ["at"] = PropRecipe.Numbers(u.At) };
                if (u.Facing is { } facing) use["facing"] = PropRecipe.Numbers(facing);
                if (u.Up is { } up) use["up"] = PropRecipe.Numbers(up);
                if (u.Color is { } color) { use["color"] = PropRecipe.Numbers(color); use["range"] = PropRecipe.Round(u.Range); }
                return (JsonNode)use;
            })]);
        if (prop.Shelves.Count > 0)
            json["holds"] = new JsonArray([.. prop.Shelves.Select(s => (JsonNode)new JsonObject { ["at"] = PropRecipe.Numbers(s.At), ["size"] = new JsonArray(PropRecipe.Round(s.Size.X), PropRecipe.Round(s.Size.Y)), ["clear"] = PropRecipe.Round(s.Clear) })]);
        return json;
    }
}
