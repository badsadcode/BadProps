using System.Numerics;

namespace BadProps.Core;

/// <summary>Short ways to build what comes out of factories.</summary>
public sealed partial class Maker
{
    public static Finish Rubber { get; } = new(Bands.Plastic, new(0.10f, 0.10f, 0.10f));
    public static Finish Cardboard { get; } = new(Bands.Plastic, new(0.62f, 0.46f, 0.30f));
    public static Finish DarkGlass { get; } = new(Bands.Glass, new(0.55f, 0.62f, 0.66f));
    public static Finish Vent { get; } = new(Bands.Grille, Vector3.One);
    public static Finish Striped { get; } = new(Bands.Stripes, Vector3.One);
    /// <summary>Plastic in any colour.</summary>
    public static Finish Pvc(float r, float g, float b) => new(Bands.Plastic, new(r, g, b));
    public Finish Coat(string color) => Painted(Bands.Paint, color);
    public Finish Molded(string color) => Painted(Bands.Plastic, color);

    /// <summary>Something that becomes a piece of its own in the broken version. It has to be closed, but may be made of several closed shapes.</summary>
    public void Lump(string name, float share, Action build) { if (Broken) Piece(name, share, build); else build(); }

    /// <summary>A block between two corners, in any order. In the broken version all its faces are there.</summary>
    public void Box(Finish f, float x0, float y0, float z0, float x1, float y1, float z1, float bevel = 0, Faces hide = Faces.None, Func<Vector3, Vector3>? warp = null)
        => Block(f, new(MathF.Min(x0, x1), MathF.Min(y0, y1), MathF.Min(z0, z1)), new(MathF.Max(x0, x1), MathF.Max(y0, y1), MathF.Max(z0, z1)), bevel, bevel > 0 ? Edges.All : Edges.None, Broken ? Faces.None : hide, -1, warp);

    /// <summary>A round bar along a path, closed at its ends.</summary>
    public void Rod(Finish f, float radius, params Vector3[] path) => Tube(f, path, radius, 5, 1, true);

    /// <summary>An upright cylinder that stands at a point. <paramref name="taper"/> is how wide its top is.</summary>
    public void Pillar(Finish f, float x, float y, float z, float radius, float height, int sides = 10, float taper = 1)
        => At(x, y, z, () => Lathe(f, [(radius, 0), (radius * taper, height)], sides, true, crease: 50, top: true, bottom: Broken || y > 0.01f));

    /// <summary>What is built upright inside lies along an axis: X or Z.</summary>
    public void Lying(bool alongX, float x, float y, float z, Action build)
        => At((alongX ? Matrix4x4.CreateRotationZ(-MathF.PI / 2) : Matrix4x4.CreateRotationX(MathF.PI / 2)) * Matrix4x4.CreateTranslation(x, y, z), build);

    /// <summary>A ring around the Y axis, as thick as a rope or a tyre. Its hole is <paramref name="inner"/> wide.</summary>
    public void Ring(Finish f, float inner, float outer, float height, int sides = 14)
    {
        float round = MathF.Min((outer - inner) * 0.35f, height * 0.3f);
        Lathe(f, [(inner, 0), (outer - round, 0), (outer, round), (outer, height - round), (outer - round, height), (inner, height), (inner, 0)], sides, crease: 60);
    }

    /// <summary>A wheel around an axle along X, or along Z.</summary>
    public void Wheel(float x, float y, float z, float radius, float width, bool alongX = true) => Lying(alongX, x, y, z, () =>
    {
        Lathe(Rubber, [(radius * 0.86f, -width / 2), (radius, -width / 4), (radius, width / 4), (radius * 0.86f, width / 2)], 12, crease: 60, top: true, bottom: true);
        if (Close) Lathe(Steel, [(radius * 0.5f, -width * 0.54f), (radius * 0.5f, width * 0.54f)], 8, top: true, bottom: true);
    });

    /// <summary>A picture on a front that faces +Z.</summary>
    public void Front(Finish f, float x0, float y0, float x1, float y1, float z, float u0 = 0, float u1 = 0.25f) => Picture(f, new(x0, y0, z), new(x1 - x0, 0, 0), new(0, y1 - y0, 0), u0, u1);

    /// <summary>A box that is open at the front: walls, floor and top of one thickness.</summary>
    public void Shell(Finish f, Finish inside, Vector3 min, Vector3 max, float thick)
    {
        var (a, b) = (min + new Vector3(thick, thick, thick), max - new Vector3(thick, thick, 0));
        Box(f, min.X, min.Y, min.Z, a.X, max.Y, max.Z, 0, Faces.Right);
        Box(f, b.X, min.Y, min.Z, max.X, max.Y, max.Z, 0, Faces.Left);
        Box(f, a.X, b.Y, min.Z, b.X, max.Y, max.Z, 0, Faces.Left | Faces.Right | Faces.Bottom);
        Box(f, a.X, min.Y, min.Z, b.X, a.Y, max.Z, 0, Faces.Left | Faces.Right | Faces.Top);
        Box(f, a.X, a.Y, min.Z, b.X, b.Y, a.Z, 0, Faces.All & ~Faces.Back);
        if (Broken) return;
        Face(inside, new(a.X, a.Y, a.Z), new(b.X, a.Y, a.Z), new(b.X, b.Y, a.Z), new(a.X, b.Y, a.Z));
        Face(inside, new(a.X, a.Y, b.Z), new(a.X, a.Y, a.Z), new(a.X, b.Y, a.Z), new(a.X, b.Y, b.Z));
        Face(inside, new(b.X, a.Y, a.Z), new(b.X, a.Y, b.Z), new(b.X, b.Y, b.Z), new(b.X, b.Y, a.Z));
        Face(inside, new(a.X, a.Y, b.Z), new(b.X, a.Y, b.Z), new(b.X, a.Y, a.Z), new(a.X, a.Y, a.Z));
        Face(inside, new(a.X, b.Y, a.Z), new(b.X, b.Y, a.Z), new(b.X, b.Y, b.Z), new(a.X, b.Y, b.Z));
    }

    /// <summary>A box that is open at the top, with four walls and a floor.</summary>
    public void Tray(Finish f, Vector3 min, Vector3 max, float thick, float floor = -1)
    {
        if (floor < 0) floor = thick;
        Box(f, min.X, min.Y, min.Z, min.X + thick, max.Y, max.Z);
        Box(f, max.X - thick, min.Y, min.Z, max.X, max.Y, max.Z);
        Box(f, min.X + thick, min.Y, min.Z, max.X - thick, max.Y, min.Z + thick, 0, Faces.Left | Faces.Right);
        Box(f, min.X + thick, min.Y, max.Z - thick, max.X - thick, max.Y, max.Z, 0, Faces.Left | Faces.Right);
        Box(f, min.X + thick, min.Y, min.Z + thick, max.X - thick, min.Y + floor, max.Z - thick, 0, Faces.All & ~(Faces.Top | Faces.Bottom));
    }

    /// <summary>A coloured lamp in the shape of a box: red, green, blue, amber or white. It has its own dark glass for when it is off.</summary>
    public void Lamp(string name, Vector3 min, Vector3 max, string color, bool lit, float range)
    {
        int i = Array.IndexOf(["red", "green", "blue", "amber", "white"], color);
        var light = Bands.SignalColor(i);
        Always(() => Box(new(Bands.Plastic, light * 0.45f + new Vector3(0.05f)), min.X, min.Y, min.Z, max.X, max.Y, max.Z));
        if (Broken) return;
        var middle = (min + max) / 2;
        if (lit) Glowing(name, middle, () =>
        {
            const float e = 0.003f;
            Vector3 a = min - new Vector3(e), b = max + new Vector3(e), s = b - a;
            var f = new Finish(Bands.Signal, Vector3.One);
            float u0 = (i + 0.2f) / 5, u1 = (i + 0.8f) / 5;
            Picture(f, new(a.X, a.Y, b.Z), new(s.X, 0, 0), new(0, s.Y, 0), u0, u1);
            Picture(f, new(b.X, a.Y, a.Z), new(-s.X, 0, 0), new(0, s.Y, 0), u0, u1);
            Picture(f, new(b.X, a.Y, b.Z), new(0, 0, -s.Z), new(0, s.Y, 0), u0, u1);
            Picture(f, new(a.X, a.Y, a.Z), new(0, 0, s.Z), new(0, s.Y, 0), u0, u1);
            Picture(f, new(a.X, b.Y, b.Z), new(s.X, 0, 0), new(0, 0, -s.Z), u0, u1);
        });
        Shine("light", middle, lit ? light : default, lit ? range : 0);
    }
}
