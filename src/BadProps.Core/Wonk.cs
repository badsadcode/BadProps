using System.Numerics;

namespace BadProps.Core;

/// <summary>
/// Bends a finished prop as a whole, for <see cref="Look.Stylized"/>. Every point moves by where it is and not by what it belongs to,
/// so what touches goes on touching. The corners of the box around the prop come in, each by its own measure, and what is long sags.
/// Nothing leaves the box of the neat prop.
/// </summary>
internal sealed class Wonk
{
    private readonly Vector3 _min, _size, _from, _scale;
    private readonly (Vector3 Min, Vector3 Max) _neat;
    private readonly Vector3[] _corners = new Vector3[8];
    private readonly float _sag;
    private readonly int _long;

    public static Wonk For(PropRecipe recipe, Vector3 size, Maker maker)
    {
        var neat = new Maker(recipe with { Look = Look.Neat }, size, 0);
        recipe.Definition.Make(neat);
        return new(recipe, maker, Box(neat));
    }

    private static (Vector3 Min, Vector3 Max) Box(Maker maker)
    {
        var points = maker.Nodes.SelectMany(n => n.Positions).DefaultIfEmpty();
        return (points.Aggregate(Vector3.Min), points.Aggregate(Vector3.Max));
    }

    private Wonk(PropRecipe recipe, Maker maker, (Vector3 Min, Vector3 Max) neat)
    {
        // Thicker legs and bowed boards may have made it larger.
        var (from, to) = Box(maker);
        _neat = neat;
        _from = from;
        _min = Vector3.Max(from, neat.Min);
        _size = Vector3.Max(Vector3.Min(to, neat.Max) - _min, new(1e-4f));
        _scale = _size / Vector3.Max(to - from, new(1e-4f));
        var random = maker.Random("wonk");
        // A tall thing leans further than a low one, but nothing loses much of its width.
        Vector3 most = new Vector3(MathF.Min(0.09f, MathF.Min(_size.Y * 0.10f, _size.X * 0.15f)), MathF.Min(0.022f, MathF.Min(_size.Y, MathF.Max(_size.X, _size.Z)) * 0.03f), MathF.Min(0.09f, MathF.Min(_size.Y * 0.10f, _size.Z * 0.15f))) * recipe.Bending;
        // It leans one way: there the top hardly gives, and on the other side it comes in a lot.
        int leanX = random.Next() < 0.5f ? 0 : 1, leanZ = random.Next() < 0.5f ? 0 : 1;
        for (int i = 0; i < 8; i++)
        {
            Vector3 side = new(i & 1, i >> 1 & 1, i >> 2 & 1), by = new(random.Next(), random.Next(), random.Next());
            if (side.Y == 1) (by.X, by.Z) = (side.X == leanX ? by.X * 0.25f : 0.65f + by.X * 0.35f, side.Z == leanZ ? by.Z * 0.25f : 0.65f + by.Z * 0.35f);
            else (by.X, by.Z) = (by.X * 0.35f, by.Z * 0.35f);
            var move = by * most * (Vector3.One - side * 2);
            if (recipe.Mount == Mount.Wall && side.Z == 0) move.Z = 0;
            if (recipe.Mount == Mount.Ceiling ? side.Y == 1 : side.Y == 0) move.Y = 0;
            _corners[i] = move;
        }
        _long = _size.X >= _size.Z ? 0 : 2;
        _sag = recipe.Mount == Mount.Ceiling ? 0 : MathF.Min(MathF.Min(0.028f, _size.Y * 0.15f), _size[_long] * 0.018f) * random.Between(0.6f, 1) * recipe.Bending;
    }

    private Vector3 At(Vector3 p)
    {
        p = _min + (p - _from) * _scale;
        var t = Vector3.Clamp((p - _min) / _size, Vector3.Zero, Vector3.One);
        for (int i = 0; i < 8; i++) p += _corners[i] * ((i & 1) == 1 ? t.X : 1 - t.X) * ((i & 2) == 2 ? t.Y : 1 - t.Y) * ((i & 4) == 4 ? t.Z : 1 - t.Z);
        // Whatever stands on the ground stays there.
        p.Y -= _sag * 4 * t[_long] * (1 - t[_long]) * t.Y;
        return p;
    }

    private Vector3 Turned(Vector3 at, Vector3 normal)
    {
        const float step = 0.002f;
        Vector3 side = Vector3.Normalize(Vector3.Cross(normal, MathF.Abs(normal.Y) > 0.9f ? Vector3.UnitX : Vector3.UnitY)), other = Vector3.Cross(normal, side);

        Vector3 Way(Vector3 d) => At(at + d * step) - At(at - d * step);
        return Geo.Normal(Vector3.Cross(Way(side), Way(other)));
    }

    public void Bend(Maker maker)
    {
        foreach (var node in maker.Nodes)
        {
            var pivot = At(node.Pivot);
            // What turns all the way round has to stay round.
            bool whole = node.Motion is { Slides: false, Max: >= 360 } && node.Positions.Count > 0;
            var move = pivot - node.Pivot;
            if (whole)
            {
                Vector3 low = _neat.Min - node.Positions.Aggregate(Vector3.Min), high = _neat.Max - node.Positions.Aggregate(Vector3.Max);
                pivot = node.Pivot + (move = Vector3.Clamp(move, Vector3.Min(low, Vector3.Zero), Vector3.Max(high, Vector3.Zero)));
            }
            for (int i = 0; i < node.Positions.Count; i++)
            {
                if (whole) { node.Positions[i] += move; continue; }
                node.Normals[i] = Turned(node.Positions[i], node.Normals[i]);
                node.Positions[i] = At(node.Positions[i]);
            }
            if (node != maker.Nodes[0]) node.Pivot = pivot;
        }
        for (int i = 0; i < maker.Anchors.Count; i++) maker.Anchors[i] = maker.Anchors[i] with { At = At(maker.Anchors[i].At) };
        for (int i = 0; i < maker.Uses.Count; i++) maker.Uses[i] = maker.Uses[i] with { At = At(maker.Uses[i].At) };
        for (int i = 0; i < maker.Shelves.Count; i++) maker.Shelves[i] = maker.Shelves[i] with { At = At(maker.Shelves[i].At) };
    }
}
