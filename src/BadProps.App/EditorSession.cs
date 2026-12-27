using BadProps.Core;

namespace BadProps.App;

/// <summary>The document: the recipe, its history, the set and the finished prop. Knows nothing about controls.</summary>
public sealed class EditorSession
{
    private readonly Stack<PropRecipe> _undo = new(), _redo = new();
    private string? _lastEdit;
    private DateTime _lastEditTime;
    private bool _busy, _dirty;

    public PropRecipe Recipe { get; private set; } = PropRecipe.For("chest");
    public Prop? Prop { get; private set; }
    /// <summary>What was put aside to be exported together.</summary>
    public List<Prop> Tray { get; } = [];
    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;

    public event Action? RecipeChanged;
    public event Action? PropChanged;
    public event Action? TrayChanged;
    public event Action<string>? Failed;

    /// <summary>One edit. Quick repeats of the same one, like dragging a slider, are a single step to undo.</summary>
    public void Edit(string key, Func<PropRecipe, PropRecipe> change)
    {
        var next = change(Recipe);
        if (next.ToJson() == Recipe.ToJson()) return;
        var now = DateTime.UtcNow;
        if (key == "" || key != _lastEdit || now - _lastEditTime > TimeSpan.FromSeconds(1)) _undo.Push(Recipe);
        (_lastEdit, _lastEditTime) = (key, now);
        _redo.Clear();
        Set(next);
    }

    public void Open(PropRecipe recipe) => Edit("", _ => recipe);

    /// <summary>Another type, with the wealth and wear that are set now.</summary>
    public void Choose(PropType type, Era? era) => Edit("", r => PropRecipe.For(type.Id) with { Era = era is { } e && type.Eras.Contains(e) ? e : type.Eras[0], Village = r.Village, Wealth = r.Wealth, Wear = r.Wear, Seed = r.Seed, Detail = r.Detail, Look = r.Look });

    public void Shuffle() => Edit("", r => r with { Seed = NewSeed() });

    /// <summary>Other settings, wealth, wear and proportions too.</summary>
    public void Surprise() => Edit("", r =>
    {
        var random = Random.Shared;
        var t = r.Definition;
        var usual = t.UsualSize(r.Mount);
        float whole = 0.9f + 0.25f * random.NextSingle();
        r = r with
        {
            Seed = NewSeed(), Wealth = random.NextSingle(), Wear = random.NextSingle() * 0.8f, Settings = r.Settings.Clear(),
            Size = t.Fit(usual * whole * new System.Numerics.Vector3(0.9f + 0.25f * random.NextSingle(), 0.92f + 0.16f * random.NextSingle(), 0.92f + 0.16f * random.NextSingle())),
        };
        // Choices left on auto already follow the seed and the wealth.
        foreach (var n in t.Settings.OfType<NumberSetting>().Where(n => n.Key != "open"))
            r = r.With(n.Key, Math.Clamp(n.Usual + (n.Max - n.Min) * 0.4f * (random.NextSingle() + random.NextSingle() - 1), n.Min, n.Max).ToString(System.Globalization.CultureInfo.InvariantCulture));
        return r;
    });

    private static ulong NewSeed() => (ulong)Random.Shared.Next(1, 1_000_000);

    public void Undo() => Step(_undo, _redo);
    public void Redo() => Step(_redo, _undo);
    public void Start() => Set(Recipe);

    public void AddToTray() { if (Prop is not null) { Tray.Add(Prop); TrayChanged?.Invoke(); } }
    public void RemoveFromTray(int index) { Tray.RemoveAt(index); TrayChanged?.Invoke(); }
    public void FillTray(PropSet set) { Tray.Clear(); Tray.AddRange(set.Props.Select(Prop.Generate)); TrayChanged?.Invoke(); }

    private void Step(Stack<PropRecipe> from, Stack<PropRecipe> to)
    {
        if (!from.TryPop(out var recipe)) return;
        to.Push(Recipe);
        _lastEdit = null;
        Set(recipe);
    }

    private void Set(PropRecipe recipe)
    {
        Recipe = recipe;
        RecipeChanged?.Invoke();
        _ = Regenerate();
    }

    /// <summary>Works beside the window. Edits that come in meanwhile lead to one more run, not to many.</summary>
    private async Task Regenerate()
    {
        _dirty = true;
        if (_busy) return;
        _busy = true;
        while (_dirty)
        {
            _dirty = false;
            var recipe = Recipe;
            try
            {
                Prop = await Task.Run(() => { _ = Atlas.For(recipe.Era, recipe.Look).Color; return Prop.Generate(recipe); });
                PropChanged?.Invoke();
            }
            catch (Exception e) { Failed?.Invoke(e.Message); }
        }
        _busy = false;
    }
}
