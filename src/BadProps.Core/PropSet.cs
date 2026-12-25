using System.Text.Json;
using System.Text.Json.Nodes;

namespace BadProps.Core;

/// <summary>Several props that are exported together and share one texture and one material.</summary>
public sealed record PropSet(string Name, IReadOnlyList<PropRecipe> Props)
{
    public const string Format = "badprops-set-1";

    public string FileName => new PropRecipe { Name = Name, Type = "set" }.FileName;

    /// <summary>A different name for each prop: its own, or its type with a number.</summary>
    public IReadOnlyList<(string Id, PropRecipe Recipe)> Named()
    {
        var used = new Dictionary<string, int>();
        var all = new List<(string, PropRecipe)>();
        foreach (var r in Props)
        {
            int count = used[r.FileName] = used.GetValueOrDefault(r.FileName) + 1;
            bool alone = Props.Count(o => o.FileName == r.FileName) == 1;
            all.Add((alone ? r.FileName : $"{r.FileName}_{count}", r));
        }
        return all;
    }

    public string ToJson() => new JsonObject { ["format"] = Format, ["name"] = Name, ["props"] = new JsonArray([.. Props.Select(p => (JsonNode)p.ToNode())]) }.ToJsonString(new JsonSerializerOptions { WriteIndented = true });

    public static PropSet FromJson(string text)
    {
        JsonNode? node;
        try { node = JsonNode.Parse(text); }
        catch (JsonException e) { throw new FormatException("This is not a set: " + e.Message); }
        if (node is not JsonObject o || (string?)o["format"] != Format || o["props"] is not JsonArray { Count: > 0 } props) throw new FormatException($"This is not a {Format} file with props in it.");
        return new((string?)o["name"] ?? "set", [.. props.Select(PropRecipe.FromNode)]);
    }
}
