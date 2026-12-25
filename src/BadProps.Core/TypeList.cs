using System.Numerics;
using System.Text;

namespace BadProps.Core;

/// <summary>The table of types in docs/prop-types.md, written from the catalog so that it is never out of date.</summary>
public static class TypeList
{
    private const string Start = "<!-- types: written by 'badprops docs' -->", End = "<!-- end of types -->";

    public static string Update(string document)
    {
        int from = document.IndexOf(Start, StringComparison.Ordinal), to = document.IndexOf(End, StringComparison.Ordinal);
        if (from < 0 || to < from) throw new FormatException("The document has lost the marks between which the types go.");
        return document[..(from + Start.Length)] + "\n" + Table() + document[to..];
    }

    private static string Table()
    {
        var text = new StringBuilder();
        foreach (var group in Catalog.All.GroupBy(t => t.Category))
        {
            text.Append($"\n### {group.Key}\n\n| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |\n|---|---|---|---|---|---|---|---|\n");
            foreach (var t in group)
                text.Append($"| `{t.Id}` | {string.Join(", ", t.Aliases.Select(a => $"`{a}`"))} | {Words(t.Eras)} | {Words(t.Mounts)} | {Size(t.Size)} | {Size(t.Min)} | {Size(t.Max)} | {t.Budget} |\n");
        }
        return text.Append('\n').ToString();

        static string Size(Vector3 v) => FormattableString.Invariant($"{v.X} x {v.Y} x {v.Z}");
        static string Words<T>(T[] values) where T : struct, Enum => string.Join(", ", values.Select(PropRecipe.Word));
    }
}
