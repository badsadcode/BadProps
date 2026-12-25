using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>One small prop from each of the other eras, to keep the core from turning medieval. They will move out when they get company.</summary>
internal static class OtherEras
{
    public static readonly PropType CrystalLamp = new("crystal_lamp", "Crystal lamp", Category.Lighting)
    {
        About = "A glowing crystal in a claw. It turns, if the game lets it.",
        Eras = [Era.Fantasy], Mounts = [Mount.Surface, Mount.Floor], Size = new(0.22f, 0.42f, 0.22f), Min = new(0.08f, 0.15f, 0.08f), Max = new(1.4f, 2.6f, 1.4f), Budget = 420,
        Settings = [Setting.Number("facets", "Facets", 6, 4, 9, 1), Setting.Switch("shards", "Loose shards", true), Common.Metal],
        Make = m =>
        {
            float r = MathF.Min(m.W, m.D) / 2, h = m.H, foot = h * 0.24f;
            m.Lathe(m.Stone.Shade(0.55f), [(r * 0.92f, 0), (r, h * 0.02f), (r * 0.94f, h * 0.055f), (r * 0.52f, h * 0.09f), (r * 0.38f, h * 0.18f), (r * 0.48f, foot), (r * 0.3f, foot)], 8, crease: 25, facets: true, top: true);
            for (int i = 0; i < 4; i++)
                m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () => m.Tube(m.Metal, [new(0, h * 0.17f, r * 0.34f), new(0, h * 0.26f, r * 0.74f), new(0, h * 0.40f, r * 0.82f), new(0, h * 0.50f, r * 0.60f)], r * 0.09f, 4, 0.25f));
            Crystal("crystal", default, r * 0.50f, h * 0.285f, h, (int)m.Number("facets"));
            if (m.On("shards"))
                for (int i = 0; i < 3; i++) { float a = MathF.Tau * i / 3 + 0.5f; Crystal("shard_" + (i + 1), new(MathF.Sin(a) * r * 0.74f, 0, MathF.Cos(a) * r * 0.74f), r * 0.11f, h * (0.60f + 0.06f * i), h * (0.76f + 0.06f * i), 4); }
            m.Shine("light", new(0, h * 0.62f, 0), new(0.25f, 0.75f, 1), h * 9);

            void Crystal(string name, Vector3 at, float cr, float y0, float y1, int facets) => m.Loose(name, at with { Y = (y0 + y1) / 2 }, () => m.At(at.X, y0, at.Z, () =>
                m.Lathe(new(Bands.Arcane, Vector3.One), [(0, 0), (cr * 0.9f, (y1 - y0) * 0.24f), (cr, (y1 - y0) * 0.62f), (0, y1 - y0)], facets, true, 5, true)));
        },
    };

    public static readonly PropType SupplyCase = new("supply_case", "Supply case", Category.Storage)
    {
        About = "Found in every space station, usually empty.",
        Eras = [Era.SciFi], Size = new(1.0f, 0.5f, 0.55f), Min = new(0.35f, 0.2f, 0.25f), Max = new(2.4f, 1.4f, 1.4f), Budget = 300,
        Settings = [Setting.Choice("color", "Colour", new("grey", "Hull grey"), new("orange", "Rescue orange"), new("olive", "Olive", 0, 0.6f), new("white", "Medical white", 0.4f)), Setting.Switch("screen", "Screen", true), Setting.Number("open", "Open", 0, 0, 1, 0.05f)],
        Make = m =>
        {
            var paint = new Finish(Bands.Panel, m.Choice("color") switch { "orange" => new(0.86f, 0.40f, 0.13f), "olive" => new(0.44f, 0.46f, 0.31f), "white" => new(0.95f, 0.95f, 0.93f), _ => new(0.58f, 0.62f, 0.67f) });
            var rubber = new Finish(Bands.Plastic, new(0.13f, 0.135f, 0.15f));
            float x = m.W / 2, z = m.D / 2, h = m.H, foot = h * 0.07f, seam = h * 0.70f, corner = MathF.Min(m.W, h) * 0.16f, inset = corner * 0.16f, wall = 0.03f;
            // The shell is a box with its upright edges cut wide, open at the top.
            m.Block(paint, new(-x + inset, foot, -z + inset), new(x - inset, seam, z - inset), corner * 0.55f, Edges.AlongY, Faces.Top, 0);
            Storage.Hollow(m, new(-x + inset + wall, foot + 0.02f, -z + inset + wall), new(x - inset - wall, seam, z - inset - wall), rubber, "empty");
            Rim(seam, 0.0f);
            foreach (int s in (int[])[-1, 1]) foreach (int t in (int[])[-1, 1])
                    m.Block(rubber, new(s > 0 ? x - corner : -x, 0, t > 0 ? z - corner : -z), new(s > 0 ? x : -x + corner, h * 0.24f, t > 0 ? z : -z + corner), corner * 0.3f, Edges.Top | Edges.AlongY, Faces.Bottom, 1);
            Maker.Sides(s => m.At(Geo.Place(s * (x - inset), h * 0.48f, 0, s * MathF.PI / 2), () =>
            {
                m.Block(rubber, new(-m.D * 0.2f, -h * 0.055f, 0), new(m.D * 0.2f, h * 0.055f, inset * 0.95f), inset * 0.4f, Edges.Front, Faces.Back, 0);
            }));
            float front = z - inset;
            m.Picture(m.On("screen") ? new(Bands.Screen, Vector3.One) : rubber, new(-m.W * 0.10f, h * 0.36f, front + 0.0015f), new(m.W * 0.20f, 0, 0), new(0, h * 0.18f, 0), 0, 0.5f);
            m.Hinged("lid", new(0, seam, -front), -Vector3.UnitX, 100, m.Number("open"), () =>
            {
                m.Block(paint, new(-x + inset, seam + 0.012f, -front), new(x - inset, h, front), corner * 0.5f, Edges.Top | Edges.AlongY, Faces.Bottom, 0);
                Rim(seam + 0.012f, 0);
                m.Face(rubber, new(-x + inset * 2, seam + 0.013f, -front + 0.02f), new(x - inset * 2, seam + 0.013f, -front + 0.02f), new(x - inset * 2, seam + 0.013f, front - 0.02f), new(-x + inset * 2, seam + 0.013f, front - 0.02f));
                foreach (int s in (int[])[-1, 1])
                    m.Block(rubber, new(s * x * 0.55f - 0.035f, seam - h * 0.07f, front), new(s * x * 0.55f + 0.035f, seam + h * 0.12f, front + inset * 0.9f), inset * 0.3f, Edges.Front, Faces.Back, 1);
            });
            m.Use("open", new(0, seam, z), Vector3.UnitZ);
            m.Holds(new(0, h, 0), m.W * 0.8f, m.D * 0.8f, 1);

            // A dark seal between body and lid.
            void Rim(float y, float up) => m.Block(rubber, new(-x + inset * 1.5f, y, -z + inset * 1.5f), new(x - inset * 1.5f, y + 0.012f, z - inset * 1.5f), corner * 0.5f, Edges.AlongY, Faces.Top | Faces.Bottom, 0);
        },
    };

    public static readonly PropType DeskLamp = new("desk_lamp", "Desk lamp", Category.Lighting)
    {
        Eras = [Era.Modern], Mounts = [Mount.Surface], Size = new(0.24f, 0.44f, 0.34f), Min = new(0.12f, 0.2f, 0.18f), Max = new(0.5f, 0.9f, 0.8f), Budget = 420,
        Settings = [Setting.Choice("color", "Colour", new("red", "Red"), new("black", "Black", 0.3f), new("mint", "Mint"), new("cream", "Cream", 0, 0.7f)), Setting.Switch("lit", "Lit", true)],
        Make = m =>
        {
            var paint = new Finish(Bands.Plastic, m.Choice("color") switch { "red" => new(0.76f, 0.16f, 0.13f), "black" => new(0.13f, 0.13f, 0.14f), "mint" => new(0.55f, 0.78f, 0.68f), _ => new(0.92f, 0.87f, 0.75f) });
            float r = MathF.Min(m.W / 2, m.D * 0.32f), h = m.H, back = -m.D / 2, z = back + r;
            m.Lathe(paint, [(r, 0), (r, h * 0.025f), (r * 0.90f, h * 0.045f), (r * 0.18f, h * 0.06f), (r * 0.12f, h * 0.10f)], 16, crease: 35, warp: p => p + new Vector3(0, 0, z));
            // Two arms, the lower one leaning back, the upper one forwards.
            Vector3 low = new(0, h * 0.08f, z), elbow = new(0, h * 0.56f, back + r * 0.22f), head = new(0, h * 0.90f, z + r * 0.35f);
            foreach (int s in (int[])[-1, 1]) { Vector3 off = new(s * r * 0.12f, 0, 0); m.Tube(Maker.Steel, [low + off, elbow + off], r * 0.055f, 5); m.Tube(Maker.Steel, [elbow + off, head + off], r * 0.055f, 5); }
            foreach (var joint in (Vector3[])[elbow, head]) m.Beam(paint, joint - new Vector3(r * 0.2f, 0, 0), joint + new Vector3(r * 0.2f, 0, 0), Vector3.UnitY, r * 0.24f, r * 0.24f, r * 0.05f, Edges.AlongX);
            float shade = MathF.Min(r * 0.86f, (m.D / 2 - head.Z) * 0.66f), length = shade * 1.5f;
            m.Hinged("head", head, Vector3.UnitX, 45, 0, () => m.At(Matrix4x4.CreateRotationX(MathF.PI - 0.62f) * Matrix4x4.CreateTranslation(head), () =>
            {
                m.Lathe(paint, [(shade * 0.24f, -length * 0.16f), (shade * 0.34f, length * 0.02f), (shade * 0.42f, length * 0.28f), (shade, length * 0.86f), (shade * 0.96f, length * 0.86f), (shade * 0.40f, length * 0.32f)], 14, crease: 50, bottom: true, top: true);
                m.Lathe(m.On("lit") ? new(Bands.Bulb, Vector3.One) : new(Bands.Glass, Vector3.One), [(shade * 0.18f, length * 0.32f), (shade * 0.40f, length * 0.58f), (shade * 0.24f, length * 0.74f), (0, length * 0.78f)], 9, crease: 90);
            }));
            var way = Vector3.TransformNormal(Vector3.UnitY, Matrix4x4.CreateRotationX(MathF.PI - 0.62f));
            m.Shine("light", head + way * length * 0.6f, m.On("lit") ? new(1, 0.86f, 0.62f) : Vector3.Zero, m.On("lit") ? 3 : 0, way);
        },
    };
}
