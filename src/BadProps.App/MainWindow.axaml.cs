using System.Numerics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using BadProps.Core;
using BadProps.Rendering;

namespace BadProps.App;

public sealed partial class MainWindow : Window
{
    private readonly EditorSession _session = new();
    private readonly Dictionary<string, Button> _tiles = [];
    private readonly Dictionary<string, float> _open = [];
    private string _moving = "";
    private bool _updating;

    public MainWindow() : this(null) { }

    public MainWindow(string? file)
    {
        InitializeComponent();
        Parameters.Bind(_session);
        EraList.ItemsSource = new[] { "All eras" }.Concat(Enum.GetValues<Era>().Select(ParameterPanel.Say)).ToList();
        EraList.SelectionChanged += (_, _) => ListTypes();
        EraList.SelectedIndex = 0;

        _session.RecipeChanged += ShowRecipe;
        _session.PropChanged += () => { ShowMovingParts(); ShowFacts(); ShowScene(); StatusText.Text = ""; };
        _session.TrayChanged += () => { ShowTray(); ShowScene(); };
        _session.Failed += m => StatusText.Text = m;
        View.Failed += m => StatusText.Text = m;

        NameBox.TextChanged += (_, _) => { if (!_updating) _session.Edit("name", r => r with { Name = NameBox.Text?.Trim() ?? "" }); };
        SeedBox.ValueChanged += (_, e) => { if (!_updating && e.NewValue is { } v) _session.Edit("seed", r => r with { Seed = (ulong)v }); };
        UndoButton.Click += (_, _) => _session.Undo();
        RedoButton.Click += (_, _) => _session.Redo();
        ShuffleButton.Click += (_, _) => _session.Shuffle();
        SurpriseButton.Click += (_, _) => _session.Surprise();
        OpenButton.Click += async (_, _) => await OpenFile();
        SaveButton.Click += async (_, _) => await SaveFile();
        ExportButton.Click += async (_, _) => await Export(false);
        ExportSetButton.Click += async (_, _) => await Export(true);
        AddButton.Click += (_, _) => _session.AddToTray();
        ShowSetBox.IsCheckedChanged += (_, _) => { ShowScene(); View.Frame(); };
        LevelList.SelectionChanged += (_, _) => View.Change(v => v with { Level = LevelList.SelectedIndex - 1 });
        ModeList.SelectionChanged += (_, _) => View.Change(v => v with { Mode = ModeList.SelectedIndex switch { 1 => ViewMode.Wireframe, 2 => ViewMode.Clay, _ => ViewMode.Shaded } });
        DuskBox.IsCheckedChanged += (_, _) => View.Change(v => v with { Dusk = DuskBox.IsChecked == true });
        SolidsBox.IsCheckedChanged += (_, _) => View.Change(v => v with { Collision = SolidsBox.IsChecked == true });
        View.Change(v => v with { Level = 0 });
        KeyDown += OnKey;

        ShowTray();
        _session.Start();
        if (file is not null) Load(file);
    }

    private async void OnKey(object? sender, KeyEventArgs e)
    {
        if (!e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;
        e.Handled = true;
        switch (e.Key)
        {
            case Key.Z: _session.Undo(); break;
            case Key.Y: _session.Redo(); break;
            case Key.R when e.KeyModifiers.HasFlag(KeyModifiers.Shift): _session.Surprise(); break;
            case Key.R: _session.Shuffle(); break;
            case Key.O: await OpenFile(); break;
            case Key.S: await SaveFile(); break;
            default: e.Handled = false; break;
        }
    }

    // ---------------------------------------------------------------- left

    private Era? ChosenEra => EraList.SelectedIndex > 0 ? (Era)(EraList.SelectedIndex - 1) : null;

    private void ListTypes()
    {
        TypeList.Children.Clear();
        _tiles.Clear();
        foreach (var group in Catalog.All.Where(t => ChosenEra is not { } era || t.Eras.Contains(era)).GroupBy(t => t.Category).OrderBy(g => g.Key))
        {
            TypeList.Children.Add(new TextBlock { Text = group.Key.ToString(), Classes = { "group" }, Margin = new Thickness(3, 10, 0, 3) });
            var tiles = new WrapPanel();
            foreach (var t in group)
            {
                var content = new StackPanel();
                // A type without a picture is still listed.
                var picture = new Uri($"avares://BadProps/Assets/{t.Id}.png");
                if (AssetLoader.Exists(picture)) content.Children.Add(new Avalonia.Controls.Image { Source = new Bitmap(AssetLoader.Open(picture)), Width = 88, Height = 66 });
                content.Children.Add(new TextBlock { Text = t.Label, FontSize = 11, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 1) });
                var tile = new Button { Classes = { "tile" }, Content = content, Width = 96 };
                AutomationProperties.SetName(tile, t.Label);
                if (t.About != "") ToolTip.SetTip(tile, t.About);
                tile.Click += (_, _) => { ShowSetBox.IsChecked = false; _session.Choose(t, ChosenEra); };
                _tiles[t.Id] = tile;
                tiles.Children.Add(tile);
            }
            TypeList.Children.Add(tiles);
        }
        ShowChosen();
    }

    private void ShowChosen() { foreach (var (id, tile) in _tiles) tile.Classes.Set("chosen", id == _session.Recipe.Type); }

    private void ShowRecipe()
    {
        var r = _session.Recipe;
        _updating = true;
        if ((NameBox.Text?.Trim() ?? "") != r.Name) NameBox.Text = r.Name;
        SeedBox.Value = r.Seed;
        _updating = false;
        (UndoButton.IsEnabled, RedoButton.IsEnabled) = (_session.CanUndo, _session.CanRedo);
        ShowChosen();
    }

    // ---------------------------------------------------------------- right

    private void ShowScene()
    {
        bool set = ShowSetBox.IsChecked == true && _session.Tray.Count > 0;
        if (set) View.Show(Scenes.Rows(_session.Tray));
        else if (_session.Prop is { } prop) View.Show([new Placed(prop, Matrix4x4.Identity, new Dictionary<string, float>(_open))]);
    }

    private void ShowMovingParts()
    {
        var parts = _session.Prop!.Levels[0].Parts.Where(p => p.Motion is not null).ToList();
        string moving = _session.Prop.Type.Id + string.Join(",", parts.Select(p => p.Name));
        if (moving == _moving) return;
        _moving = moving;
        _open.Clear();
        MovingPanel.Children.Clear();
        if (parts.Count == 0) return;
        MovingPanel.Children.Add(new TextBlock { Text = "Moving parts", Classes = { "group" } });
        foreach (var part in parts)
        {
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("80,*") };
            var slider = new Slider { Maximum = 1, Value = part.Motion!.Rest / part.Motion.Max };
            AutomationProperties.SetName(slider, "Open " + part.Name);
            slider.ValueChanged += (_, e) => { _open[part.Name] = (float)e.NewValue; ShowScene(); };
            Grid.SetColumn(slider, 1);
            row.Children.Add(new TextBlock { Text = part.Name.Replace('_', ' '), VerticalAlignment = VerticalAlignment.Center });
            row.Children.Add(slider);
            MovingPanel.Children.Add(row);
        }
    }

    private void ShowFacts()
    {
        var p = _session.Prop!;
        var size = p.Bounds.Max - p.Bounds.Min;
        Facts.Children.Clear();
        Facts.RowDefinitions.Clear();
        int allowed = p.Type.Budget * (p.Recipe.Detail == Detail.Rich ? 3 : 1);
        Fact("Triangles", $"{string.Join(" / ", p.Levels.Select(l => l.Triangles))}");
        Fact("Allowed", $"{allowed} for the closest");
        Fact("Meant up to", string.Join(" / ", p.Levels.Select(l => $"{l.Until:F0}")) + " m");
        Fact("Real size", $"{size.X:F2} x {size.Y:F2} x {size.Z:F2} m");
        Fact("Nodes", $"{p.Levels[0].Parts.Count} / {p.Levels[1].Parts.Count} / {p.Levels[2].Parts.Count}, one material");
        if (p.Uses.Count > 0) Fact("For using", string.Join(", ", p.Uses.GroupBy(u => u.Kind).Select(g => g.Count() == 1 ? g.Key : $"{g.Count()} x {g.Key}")));
        if (p.Shelves.Count > 0) Fact("Can hold", p.Shelves.Count == 1 ? "things in one place" : $"things in {p.Shelves.Count} places");
        NotesText.Text = string.Join("\n", p.Notes);

        void Fact(string name, string value)
        {
            int row = Facts.RowDefinitions.Count;
            Facts.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var a = new TextBlock { Text = name, Classes = { "muted" }, Margin = new Thickness(0, 2) };
            var b = new TextBlock { Text = value, TextWrapping = Avalonia.Media.TextWrapping.Wrap, Margin = new Thickness(0, 2) };
            Grid.SetRow(a, row); Grid.SetRow(b, row); Grid.SetColumn(b, 1);
            Facts.Children.Add(a); Facts.Children.Add(b);
        }
    }

    private void ShowTray()
    {
        TrayList.Children.Clear();
        for (int i = 0; i < _session.Tray.Count; i++)
        {
            int index = i;
            var prop = _session.Tray[i];
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto,Auto") };
            Button edit = new() { Classes = { "small" }, Content = "Edit" }, away = new() { Classes = { "small" }, Content = "Remove" };
            edit.Click += (_, _) => { ShowSetBox.IsChecked = false; _session.Open(prop.Recipe); };
            away.Click += (_, _) => _session.RemoveFromTray(index);
            var count = new TextBlock { Text = prop.Levels[0].Triangles.ToString(), Classes = { "muted" }, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0) };
            Grid.SetColumn(count, 1); Grid.SetColumn(edit, 2); Grid.SetColumn(away, 3);
            row.Children.Add(new TextBlock { Text = prop.Recipe.Name != "" ? prop.Recipe.Name : prop.Type.Label, VerticalAlignment = VerticalAlignment.Center });
            row.Children.Add(count); row.Children.Add(edit); row.Children.Add(away);
            TrayList.Children.Add(row);
        }
        bool any = _session.Tray.Count > 0;
        SetTitle.Text = any ? $"Set: {_session.Tray.Count} prop{(_session.Tray.Count == 1 ? "" : "s")}, {_session.Tray.Sum(p => p.Levels[0].Triangles)} triangles" : "Set";
        SetHint.IsVisible = !any;
        ExportSetButton.IsEnabled = ShowSetBox.IsEnabled = any;
        if (!any) ShowSetBox.IsChecked = false;
    }

    // ---------------------------------------------------------------- files

    private static readonly FilePickerFileType Json = new("Recipes, exports and sets") { Patterns = ["*.json"] };

    private async Task OpenFile()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new() { Title = "Open", FileTypeFilter = [Json] });
        if (files.FirstOrDefault()?.TryGetLocalPath() is { } path) Load(path);
    }

    private void Load(string path)
    {
        try
        {
            if (path.EndsWith(".set.json")) { _session.FillTray(Exporter.LoadSet(path)); ShowSetBox.IsChecked = true; }
            else { ShowSetBox.IsChecked = false; _session.Open(Exporter.LoadRecipe(path)); }
        }
        catch (Exception e) when (e is FormatException or IOException or UnauthorizedAccessException) { StatusText.Text = e.Message; }
    }

    private async Task SaveFile()
    {
        var file = await StorageProvider.SaveFilePickerAsync(new() { Title = "Save recipe", SuggestedFileName = _session.Recipe.FileName + ".recipe.json", FileTypeChoices = [Json] });
        if (file?.TryGetLocalPath() is not { } path) return;
        try { await File.WriteAllTextAsync(path, _session.Recipe.ToJson()); StatusText.Text = "Saved " + Path.GetFileName(path); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { StatusText.Text = e.Message; }
    }

    private async Task Export(bool set)
    {
        ExportMenu.Flyout?.Hide();
        var folders = await StorageProvider.OpenFolderPickerAsync(new() { Title = "Export to" });
        if (folders.FirstOrDefault()?.TryGetLocalPath() is not { } folder) return;
        var options = new ExportOptions
        {
            MovingParts = PartsBox.IsChecked == true, Levels = LevelsBox.IsChecked == true, Collision = CollisionBox.IsChecked == true, Godot = GodotBox.IsChecked == true,
            Textures = SharedBox.IsChecked == true ? Textures.Shared : Textures.Inside,
        };
        var recipe = _session.Recipe;
        var props = new PropSet(recipe.Name != "" ? recipe.Name : "set", [.. _session.Tray.Select(p => p.Recipe)]);
        StatusText.Text = "Exporting...";
        try
        {
            var files = await Task.Run(() => set ? Exporter.Save(props, folder, options) : Exporter.Save(recipe, folder, options));
            StatusText.Text = $"Exported {files.Count} files to {folder}";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or FormatException) { StatusText.Text = e.Message; }
    }
}
