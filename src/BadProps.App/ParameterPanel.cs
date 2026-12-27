using System.Globalization;
using System.Numerics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using BadProps.Core;

namespace BadProps.App;

/// <summary>Builds itself from the definition of the type: what every prop has, then a row for each of its settings.</summary>
public sealed class ParameterPanel : StackPanel
{
    private EditorSession _session = null!;
    private readonly List<Action<PropRecipe>> _refresh = [];
    private string _type = "";
    private bool _updating;

    public void Bind(EditorSession session)
    {
        _session = session;
        session.RecipeChanged += () =>
        {
            // Rows report their first values while they are made; those are not edits.
            _updating = true;
            if (_type != session.Recipe.Type) Build(session.Recipe.Definition);
            foreach (var refresh in _refresh) refresh(session.Recipe);
            _updating = false;
        };
    }

    private void Build(PropType t)
    {
        _type = t.Id;
        _refresh.Clear();
        Children.Clear();
        Title("Every prop has");
        if (t.Eras.Length > 1) Row("Era", "", List([.. t.Eras.Select(Say)], r => Array.IndexOf(t.Eras, r.Era), (r, i) => r with { Era = t.Eras[i] }));
        if (t.Mounts.Length > 1) Row("Placed on", "Where it stands or hangs. The size changes with it.", List([.. t.Mounts.Select(m => m.ToString())], r => Array.IndexOf(t.Mounts, r.Mount), (r, i) => r.On(t.Mounts[i])));
        Row("Village", "Whose colours it has: wood, stone and cloth. What you choose below comes first", List(["Any", .. VillageStyle.All.Select(s => s.Label)], r => VillageStyle.All.ToList().FindIndex(s => s.Id == r.Village) + 1, (r, i) => r with { Village = i == 0 ? "" : VillageStyle.All[i - 1].Id }));
        Number("Width", "Metres", t.Min.X, t.Max.X, 0.01f, r => r.Size.X, (r, v) => r with { Size = r.Size with { X = v } });
        Number("Height", "Metres", t.Min.Y, t.Max.Y, 0.01f, r => r.Size.Y, (r, v) => r with { Size = r.Size with { Y = v } });
        Number("Depth", "Metres", t.Min.Z, t.Max.Z, 0.01f, r => r.Size.Z, (r, v) => r with { Size = r.Size with { Z = v } });
        Number("Wealth", "From a hovel to a palace. Decides everything left on auto", 0, 1, 0.01f, r => r.Wealth, (r, v) => r with { Wealth = v });
        Number("Wear", "From new to nearly firewood", 0, 1, 0.01f, r => r.Wear, (r, v) => r with { Wear = v });
        Row("Detail", "Rich models every board and edge, for two to three times the triangles", List(["Lean, for playing", "Rich, for showing"], r => (int)r.Detail, (r, i) => r with { Detail = (Detail)i }));
        Row("Look", "Rustic has uneven boards, chips and rust; stylized is also bowed, chunky and out of square. All are the same size", List(["Neat", "Rustic", "Stylized"], r => (int)r.Look, (r, i) => r with { Look = (Look)i }));
        if (t.Settings.Length > 0) Title(t.Label);
        foreach (var s in t.Settings)
            switch (s)
            {
                case NumberSetting n: Number(n.Label, n.Help, n.Min, n.Max, n.Step, r => float.Parse(r[n.Key], CultureInfo.InvariantCulture), (r, v) => r.With(n.Key, v.ToString(CultureInfo.InvariantCulture))); break;
                case SwitchSetting w:
                    var check = new CheckBox { MinHeight = 24 };
                    check.IsCheckedChanged += (_, _) => Edit(w.Key, r => r.With(w.Key, check.IsChecked == true ? "yes" : "no"));
                    _refresh.Add(r => check.IsChecked = r[w.Key] == "yes");
                    Row(w.Label, w.Help, check);
                    break;
                case ChoiceSetting c: Row(c.Label, c.Help, List(["Auto", .. c.Options.Select(o => o.Label)], r => Array.FindIndex(c.Options, o => o.Id == r[c.Key]) + 1, (r, i) => r.With(c.Key, i == 0 ? ChoiceSetting.Auto : c.Options[i - 1].Id))); break;
            }
    }

    public static string Say(Era era) => era == Era.SciFi ? "Sci-fi" : era.ToString();

    private void Edit(string key, Func<PropRecipe, PropRecipe> change) { if (!_updating) _session.Edit(key, change); }

    private void Title(string text) => Children.Add(new TextBlock { Text = text, Classes = { "group" } });

    private ComboBox List(string[] labels, Func<PropRecipe, int> get, Func<PropRecipe, int, PropRecipe> with)
    {
        var list = new ComboBox { ItemsSource = labels, HorizontalAlignment = HorizontalAlignment.Stretch, MinHeight = 26 };
        list.SelectionChanged += (_, _) => { if (list.SelectedIndex >= 0) Edit("", r => with(r, list.SelectedIndex)); };
        _refresh.Add(r => list.SelectedIndex = get(r));
        return list;
    }

    private void Number(string label, string help, float min, float max, float step, Func<PropRecipe, float> get, Func<PropRecipe, float, PropRecipe> with)
    {
        int decimals = step >= 1 ? 0 : 2;
        var slider = new Slider { Minimum = min, Maximum = max, SmallChange = step, LargeChange = step * 10 };
        if (step >= 1) { slider.TickFrequency = step; slider.IsSnapToTickEnabled = true; }
        AutomationProperties.SetName(slider, label);
        var box = new NumericUpDown
        {
            Minimum = (decimal)min, Maximum = (decimal)max, Increment = (decimal)step, FormatString = "F" + decimals, ShowButtonSpinner = false, NumberFormat = NumberFormatInfo.InvariantInfo,
            MinWidth = 0, MinHeight = 24, Height = 24, Padding = new Thickness(6, 2), VerticalContentAlignment = VerticalAlignment.Center,
        };
        void Changed(double v) => Edit(label, r => with(r, MathF.Round(MathF.Round((float)v / step) * step, 3)));
        slider.ValueChanged += (_, e) => Changed(e.NewValue);
        box.ValueChanged += (_, e) => { if (e.NewValue is { } v) Changed((double)v); };
        _refresh.Add(r => { slider.Value = get(r); box.Value = Math.Clamp(Math.Round((decimal)get(r), decimals), (decimal)min, (decimal)max); });
        Row(label, help, slider, box);
    }

    private void Row(string label, string help, Control input, Control? extra = null)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("96,*,Auto"), Margin = new Thickness(0, 1), Background = Brushes.Transparent };
        if (help != "") ToolTip.SetTip(grid, help);
        AutomationProperties.SetName(input, label);
        Place(new TextBlock { Text = label, TextTrimming = TextTrimming.CharacterEllipsis }, 0);
        Place(input, 1);
        if (extra is not null) { extra.Width = 58; extra.Margin = new Thickness(6, 0, 0, 0); AutomationProperties.SetName(extra, label + " value"); Place(extra, 2); }
        Children.Add(grid);

        void Place(Control c, int column) { c.VerticalAlignment = VerticalAlignment.Center; Grid.SetColumn(c, column); grid.Children.Add(c); }
    }
}
