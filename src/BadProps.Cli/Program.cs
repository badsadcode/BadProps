using System.Globalization;
using System.Numerics;
using BadProps.Cli;
using BadProps.Core;
using BadProps.Rendering;

CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
try { return Commands.Run(args); }
catch (Exception e) when (e is ArgumentException or FormatException or IOException or UnauthorizedAccessException or OverflowException)
{
    Console.Error.WriteLine(e.Message);
    return 1;
}

namespace BadProps.Cli
{
    internal static class Commands
    {
        public static int Run(string[] args)
        {
            if (args.Length == 0 || args[0] is "help" or "--help" or "-h") { Help(); return 0; }
            var words = new List<string>();
            var options = new Dictionary<string, string>();
            for (int i = 1; i < args.Length; i++)
            {
                if (!args[i].StartsWith("--")) { words.Add(args[i]); continue; }
                string key = args[i][2..];
                if (key is "static" or "godot" or "shared" or "middle" or "dusk" or "wire" or "shards") options[key] = "yes";
                else options[key] = ++i < args.Length ? args[i] : throw new ArgumentException($"--{key} needs a value.");
            }
            switch (args[0])
            {
                case "list": List(options); break;
                case "describe": Describe(Catalog.Get(One(words, "a type"))); break;
                case "make": Make(One(words, "a type or a recipe file"), options); break;
                case "slot": MakeSlot(One(words, "the JSON of a slot, or - to read it from the input"), options); break;
                case "set": MakeSet(One(words, "a set file"), options); break;
                case "picture": Picture(words, options); break;
                case "sheet": Sheet(words, options); break;
                case "atlas": SaveAtlas(options); break;
                case "docs": Docs(options); break;
                default: throw new ArgumentException($"There is no command '{args[0]}'. Run 'badprops help'.");
            }
            if (options.Count > 0) throw new ArgumentException($"Unknown option --{options.Keys.First()}. Run 'badprops help', or 'badprops describe <type>' for the settings of a type.");
            return 0;
        }

        private static string One(List<string> words, string what) => words.Count == 1 ? words[0] : throw new ArgumentException($"This command needs {what}.");
        private static string? Take(Dictionary<string, string> options, string key) => options.Remove(key, out var value) ? value : null;
        private static bool Flag(Dictionary<string, string> options, string key) => options.Remove(key);

        private static void Help() => Console.WriteLine("""
            badprops list [--era medieval|fantasy|scifi|modern]    every type of prop
            badprops describe <type>                               its sizes and settings
            badprops make <type> [options]                         makes one
            badprops make <file.prop.json>                         makes it again from an export or a saved recipe
            badprops slot <place.json>                             fills the place another generator left; takes JSON itself too, or - for the input
            badprops set <file.set.json>                           many props in one model with one material
            badprops picture <type or file> [options]              a PNG of a prop or a set
            badprops sheet [types] [--seeds 4]                     a PNG with many
            badprops atlas [--era modern] [--look rustic]          the shared textures
            badprops docs                                          writes docs/prop-types.md

            Options for a prop
              --size 1.2,0.8,0.6    width, height and depth in metres
              --mount wall          floor, surface, wall or ceiling
              --era fantasy  --wealth 0.8  --wear 0.2  --seed 7  --name my_chest
              --village japanese    the colours of a village; see docs/prop-types.md
              --detail rich         every board and edge, for things seen from very near
              --look rustic         uneven, chipped and rusty; has textures of its own
              --look stylized       the same textures on bowed, chunky shapes that are out of square
              --tags old,oak        words as in a slot
              --<setting> value     see 'describe', for example --lid domed

            Options for files
              --out folder          where to write; "out" if left out
              --static              one mesh without moving parts
              --shared              textures as PNG files that all props of the era share
              --middle              the origin in the middle of the prop, not of its base
              --godot               collision inside the model, for Godot
              --levels no  --collision no  --broken no

            Options for pictures
              --size-px 1200x800  --lod 0  --open 1  --yaw 30  --pitch 20  --dusk  --wire  --shards (the broken version)
            """);

        private static void List(Dictionary<string, string> options)
        {
            Era? era = Take(options, "era") is { } e ? PropRecipe.Parse<Era>(e) : null;
            foreach (var group in Catalog.All.Where(t => era is null || t.Eras.Contains(era.Value)).GroupBy(t => t.Category))
            {
                Console.WriteLine(group.Key);
                foreach (var t in group) Console.WriteLine($"  {t.Id,-14} {t.Label,-18} {string.Join(", ", t.Eras.Select(PropRecipe.Word)),-18} up to {t.Budget} triangles");
            }
        }

        private static void Describe(PropType t)
        {
            Console.WriteLine($"{t.Id}: {t.Label}. {t.About}");
            Console.WriteLine($"  eras    {string.Join(", ", t.Eras.Select(PropRecipe.Word))}\n  mounts  {string.Join(", ", t.Mounts.Select(PropRecipe.Word))}");
            Console.WriteLine($"  size    {t.Size.X} x {t.Size.Y} x {t.Size.Z} m, from {t.Min.X} x {t.Min.Y} x {t.Min.Z} to {t.Max.X} x {t.Max.Y} x {t.Max.Z}\n  budget  {t.Budget} triangles");
            foreach (var s in t.Settings) Console.WriteLine($"  --{s.Key,-10} {Values(s)}{(s.Help != "" ? "  (" + s.Help + ")" : "")}");
        }

        private static string Values(Setting s) => s switch
        {
            NumberSetting n => $"{n.Min} to {n.Max}, usually {n.Usual}",
            ChoiceSetting c => "auto, " + string.Join(", ", c.Options.Select(o => o.Id)),
            _ => $"yes or no, usually {s.Default}",
        };

        private static PropRecipe Recipe(string what, Dictionary<string, string> options)
        {
            var r = File.Exists(what) ? Exporter.LoadRecipe(what) : PropRecipe.For(what);
            if (Take(options, "mount") is { } mount) r = r.On(PropRecipe.Parse<Mount>(mount));
            if (Take(options, "tags") is { } tags) r = Slot.Tagged(r, tags.Split(',', StringSplitOptions.TrimEntries));
            if (Take(options, "size") is { } size) { var n = size.Split(',', 'x').Select(p => PropRecipe.Parse(p, "--size")).ToArray(); r = n.Length == 3 ? r with { Size = new(n[0], n[1], n[2]) } : throw new FormatException("--size needs width, height and depth, like 1.2,0.8,0.6."); }
            if (Take(options, "era") is { } era) r = r with { Era = PropRecipe.Parse<Era>(era) };
            if (Take(options, "village") is { } village) r = r with { Village = village == "any" ? "" : village };
            if (Take(options, "wealth") is { } wealth) r = r with { Wealth = PropRecipe.Parse(wealth, "--wealth") };
            if (Take(options, "wear") is { } wear) r = r with { Wear = PropRecipe.Parse(wear, "--wear") };
            if (Take(options, "detail") is { } detail) r = r with { Detail = PropRecipe.Parse<Detail>(detail) };
            if (Take(options, "look") is { } look) r = r with { Look = PropRecipe.Parse<Look>(look) };
            if (Take(options, "seed") is { } seed) r = r with { Seed = ulong.TryParse(seed, out ulong s) ? s : throw new FormatException($"--seed needs a whole number, not '{seed}'.") };
            if (Take(options, "name") is { } name) r = r with { Name = name };
            foreach (var setting in r.Definition.Settings) if (setting.Key != "open" && Take(options, setting.Key) is { } value) r = r.With(setting.Key, value);
            return r.Checked();
        }

        private static ExportOptions Files(Dictionary<string, string> options) => new()
        {
            MovingParts = !Flag(options, "static"), Godot = Flag(options, "godot"), Middle = Flag(options, "middle"), Textures = Flag(options, "shared") ? Textures.Shared : Textures.Inside,
            Levels = Take(options, "levels") != "no", Collision = Take(options, "collision") != "no", Broken = Take(options, "broken") != "no",
        };

        private static void Report(IEnumerable<string> files) { foreach (string f in files) Console.WriteLine($"{f}  {new FileInfo(f).Length / 1024.0:F0} KB"); }

        private static void Make(string what, Dictionary<string, string> options)
        {
            var recipe = Recipe(what, options);
            if (Take(options, "open") is { } open) recipe = recipe.With("open", open);
            Save(recipe, options);
        }

        private static void MakeSlot(string json, Dictionary<string, string> options)
        {
            var recipe = Slot.Fill(json == "-" ? Console.In.ReadToEnd() : File.Exists(json) ? File.ReadAllText(json) : json);
            if (Take(options, "name") is { } name) recipe = recipe with { Name = name };
            Save(recipe, options);
        }

        private static void Save(PropRecipe recipe, Dictionary<string, string> options)
        {
            string folder = Take(options, "out") ?? "out";
            var files = Files(options);
            if (options.Count > 0) return; // the caller says which one is wrong
            foreach (string note in Prop.Generate(recipe).Notes) Console.WriteLine(note);
            Report(Exporter.Save(recipe, folder, files));
        }

        private static void MakeSet(string file, Dictionary<string, string> options)
        {
            string folder = Take(options, "out") ?? "out";
            var files = Files(options);
            if (options.Count == 0) Report(Exporter.Save(Exporter.LoadSet(file), folder, files));
        }

        private static (int Width, int Height) Pixels(Dictionary<string, string> options, string usual)
        {
            var n = (Take(options, "size-px") ?? usual).Split('x');
            return n.Length == 2 && int.TryParse(n[0], out int w) && int.TryParse(n[1], out int h) && w is > 15 and <= 4096 && h is > 15 and <= 4096 ? (w, h) : throw new FormatException("--size-px needs something like 1200x800, up to 4096.");
        }

        private static void SavePicture(Image picture, string path)
        {
            if (Path.GetDirectoryName(path) is { Length: > 0 } folder) Directory.CreateDirectory(folder);
            File.WriteAllBytes(path, picture.ToPng());
            Console.WriteLine(path);
        }

        private static void Picture(List<string> words, Dictionary<string, string> options)
        {
            string what = One(words, "a type or a recipe file");
            var (width, height) = Pixels(options, "1000x800");
            float yaw = Geo.Radians(PropRecipe.Parse(Take(options, "yaw") ?? "34", "--yaw")), pitch = Geo.Radians(PropRecipe.Parse(Take(options, "pitch") ?? "20", "--pitch")), open = PropRecipe.Parse(Take(options, "open") ?? "0", "--open");
            int lod = Math.Clamp((int)PropRecipe.Parse(Take(options, "lod") ?? "0", "--lod"), 0, 2);
            bool dusk = Flag(options, "dusk"), wire = Flag(options, "wire"), shards = Flag(options, "shards");
            string? path = Take(options, "out");
            if (what.EndsWith(".set.json"))
            {
                if (options.Count > 0) return;
                var scene = Scenes.Rows([.. Exporter.LoadSet(what).Props.Select(Prop.Generate)]);
                var (min, max) = Scenes.Bounds(scene);
                using var camera = new Snapshot();
                var (picture, stats) = camera.Take(scene, View.Of(min, max, width, height, yaw, pitch, 0.78f) with { Level = lod, Dusk = dusk, Mode = wire ? ViewMode.Wireframe : ViewMode.Shaded });
                SavePicture(picture, path ?? "out/set.png");
                Console.WriteLine($"{stats.Triangles} triangles in {scene.Count} props");
                return;
            }
            var recipe = Recipe(what, options);
            if (options.Count > 0) return;
            var prop = Prop.Generate(recipe);
            if (shards) prop = prop.InPieces();
            using var snapshot = new Snapshot();
            SavePicture(snapshot.Portrait(prop, width, height, yaw, pitch, lod, open, wire ? ViewMode.Wireframe : ViewMode.Shaded, dusk), path ?? $"out/{recipe.FileName}.png");
            Console.WriteLine($"{string.Join(" / ", prop.Levels.Select(l => l.Triangles))} triangles, budget {prop.Type.Budget}");
        }

        /// <summary>Rows of types, columns of seeds from poor to rich.</summary>
        private static void Sheet(List<string> words, Dictionary<string, string> options)
        {
            int seeds = Math.Clamp((int)PropRecipe.Parse(Take(options, "seeds") ?? "4", "--seeds"), 1, 12), lod = Math.Clamp((int)PropRecipe.Parse(Take(options, "lod") ?? "0", "--lod"), 0, 2);
            float open = PropRecipe.Parse(Take(options, "open") ?? "0", "--open"), wear = PropRecipe.Parse(Take(options, "wear") ?? "0.3", "--wear");
            var (width, height) = Pixels(options, "360x300");
            string path = Take(options, "out") ?? "out/sheet.png";
            bool dusk = Flag(options, "dusk"), wire = Flag(options, "wire");
            var detail = PropRecipe.Parse<Detail>(Take(options, "detail") ?? "lean");
            var look = PropRecipe.Parse<Look>(Take(options, "look") ?? "neat");
            string village = Take(options, "village") ?? "";
            VillageStyle.Find(village);
            Mount? mount = Take(options, "mount") is { } text ? PropRecipe.Parse<Mount>(text) : null;
            if (options.Count > 0) return;
            var types = words.Count > 0 ? words.Select(Catalog.Get).ToList() : [.. Catalog.All];
            var sheet = new Image(width * seeds, height * types.Count);
            using var snapshot = new Snapshot();
            for (int row = 0; row < types.Count; row++)
                for (int column = 0; column < seeds; column++)
                {
                    var recipe = PropRecipe.For(types[row].Id) with { Seed = (ulong)column + 1, Wealth = seeds == 1 ? 0.5f : 0.08f + 0.86f * column / (seeds - 1), Wear = wear, Detail = detail, Look = look, Village = village };
                    if (mount is { } m && types[row].Mounts.Contains(m)) recipe = recipe.On(m);
                    var prop = Prop.Generate(recipe);
                    sheet.Paste(snapshot.Portrait(prop, width, height, 0.58f, 0.34f, lod, open, wire ? ViewMode.Wireframe : ViewMode.Shaded, dusk), column * width, row * height);
                    Console.WriteLine($"{prop.Type.Id,-14} {recipe.Wealth:F2}  {string.Join(" / ", prop.Levels.Select(l => l.Triangles)),-18} of {prop.Type.Budget}{(prop.Levels[0].Triangles > prop.Type.Budget ? "  OVER" : "")}");
                }
            SavePicture(sheet, path);
        }

        private static void SaveAtlas(Dictionary<string, string> options)
        {
            var atlas = Atlas.For(Take(options, "era") is { } era ? PropRecipe.Parse<Era>(era) : Era.Medieval, PropRecipe.Parse<Look>(Take(options, "look") ?? "neat"));
            string folder = Take(options, "out") ?? "out";
            if (options.Count > 0) return;
            foreach (var (name, image) in new[] { ("color", atlas.Color), ("normal", atlas.Normal), ("surface", atlas.Surface), ("glow", atlas.Glow) }) SavePicture(image, Path.Combine(folder, $"atlas_{name}.png"));
            Console.WriteLine($"{Atlas.Width} x {atlas.Height}, {atlas.UsedRows} rows used by {atlas.Bands.Count} bands");
        }

        private static void Docs(Dictionary<string, string> options)
        {
            string path = Take(options, "out") ?? "docs/prop-types.md";
            if (options.Count > 0) return;
            File.WriteAllText(path, TypeList.Update(File.ReadAllText(path)));
            Console.WriteLine(path);
        }
    }
}
