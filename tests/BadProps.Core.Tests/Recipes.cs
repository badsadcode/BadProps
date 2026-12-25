using System.Numerics;
using BadProps.Core;

namespace BadProps.Core.Tests;

internal static class Recipes
{
    /// <summary>All types, by name, for theories.</summary>
    public static TheoryData<string> Types => [.. Catalog.All.Select(t => t.Id)];

    /// <summary>Anything a user could ask for: any size, mount and setting.</summary>
    public static PropRecipe Any(string type, int number)
    {
        var random = new Random(number * 7919 + 13);
        var t = Catalog.Get(type);
        var r = PropRecipe.For(type) with { Era = t.Eras[random.Next(t.Eras.Length)], Seed = (ulong)number, Wealth = random.NextSingle(), Wear = random.NextSingle() };
        r = r.On(t.Mounts[number % t.Mounts.Length]);
        if (number % 3 != 0)
        {
            // Around the usual size: a very wide and very low thing is not what budgets are for.
            Vector3 wild = new(0.7f + random.NextSingle() * 0.6f, 0.7f + random.NextSingle() * 0.6f, 0.7f + random.NextSingle() * 0.6f);
            r = r with { Size = t.Fit(r.Size * wild) };
        }
        foreach (var s in t.Settings)
            if (random.Next(2) == 0)
                r = r.With(s.Key, s switch { NumberSetting n => (n.Min + (n.Max - n.Min) * random.NextSingle()).ToString(System.Globalization.CultureInfo.InvariantCulture), ChoiceSetting c => c.Options[random.Next(c.Options.Length)].Id, _ => random.Next(2) == 0 ? "yes" : "no" });
        return r.With("open", "0", t);
    }

    private static PropRecipe With(this PropRecipe r, string key, string value, PropType t) => t.Settings.Any(s => s.Key == key) ? r.With(key, value) : r;
}
