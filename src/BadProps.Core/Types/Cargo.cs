using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>What goods travel in today.</summary>
internal static class Cargo
{
    public static readonly PropType OilDrum = new("oil_drum", "Oil drum", Category.Cargo)
    {
        About = "A steel drum for 200 litres.", Eras = [Era.Modern], FactoryBend = 0.35f, Aliases = ["steel_drum"],
        Size = new(0.6f, 0.9f, 0.6f), Min = new(0.25f, 0.35f, 0.25f), Max = new(0.9f, 1.4f, 0.9f), Budget = 330,
        Settings = [Setting.Choice("state", "State", new("closed", "Closed"), new("dented", "Dented", 0, 0.6f), new("open", "Open", 2)), Setting.Choice("contents", "Contents", new("fuel", "Fuel, explodes"), new("oil", "Oil, burns", 2), new("empty", "Nothing", 2)),
            Common.Paint(6, "blue", "red", "green", "yellow", "black", "grey"), Setting.Switch("label", "Place for a label", false)],
        Make = m =>
        {
            string state = m.Choice("state"), contents = m.Choice("contents");
            bool open = state == "open";
            float r = MathF.Min(m.W, m.D) / 2, h = m.H, wall = r * 0.965f, rim = r * 0.93f;
            var paint = m.Painted(Bands.Paint);
            var random = m.Random("dent");
            // Up to three dents. The label side, at the front, is spared.
            var dents = Enumerable.Range(0, state == "dented" ? 3 : 0).Select(i => (Angle: 1.3f + i * 1.7f + random.Around(0.5f), Y: h * random.Between(0.3f, 0.85f), Deep: r * random.Between(0.24f, 0.42f))).ToArray();
            m.Lathe(paint, [(r, 0), (wall, h * 0.03f), (wall, h * 0.32f), (r, h * 0.34f), (wall, h * 0.36f), (wall, h * 0.65f), (r, h * 0.67f), (wall, h * 0.69f), (wall, h * 0.97f), (r, h), (rim, h), (rim, h * 0.972f)], 14, crease: 60, warp: Dent);
            if (open)
            {
                m.Lathe(Maker.Rust.Shade(0.75f), [(rim, h * 0.972f), (rim, h * 0.03f)], 14);
                m.Plate(contents == "empty" ? Maker.Rust.Shade(0.6f) : new(Bands.Plastic, new(0.09f, 0.08f, 0.075f)), rim, contents == "empty" ? h * 0.03f : h * 0.78f, 14);
            }
            else
            {
                m.Always(() => m.Lathe(paint, [(rim, h * 0.972f), (0, h * 0.972f)], 14, heap: true, warp: Dent));
                // The two bungs.
                if (m.Close) foreach (var (z, size) in ((float, float)[])[(0.62f, 0.13f), (-0.66f, 0.08f)]) m.At(0, h * 0.970f, r * z, () => m.Lathe(Maker.Steel, [(r * size, 0), (r * size, h * 0.018f)], 6, top: true));
            }
            if (m.On("label")) m.Blank("label", new(0, h * 0.20f, 0), new(-r * 0.5f, h * 0.41f, r * 0.866f), new(0, h * 0.41f, r), new(r * 0.5f, h * 0.41f, r * 0.866f));

            float liters = MathF.PI * r * r * h * 0.87f * 1000, steel = 18 * liters / 210;
            // An open one that is not empty is full of rain and old oil.
            m.Weighs(steel + (contents == "empty" ? 0 : liters * 0.82f * (open ? 0.8f : 0.95f)), Material.Metal, floats: !open, hazard: contents switch { "fuel" => open ? Hazard.Flammable : Hazard.Explosive, "oil" => Hazard.Flammable, _ => Hazard.None });
            m.Bump(new(-r, 0, -r), new(r, h, r), true);
            Maker.Sides(s => m.Anchor(new(s * r, h * 0.98f, 0), new(s * 0.4f, 1, 0)));
            if (!open) m.Holds(new(0, h, 0), r * 1.2f, r * 1.2f, 1);

            Vector3 Dent(Vector3 p)
            {
                float angle = MathF.Atan2(p.X, p.Z), inward = 0;
                foreach (var d in dents)
                {
                    float off = MathF.IEEERemainder(angle - d.Angle, MathF.Tau);
                    inward = MathF.Max(inward, d.Deep * MathF.Exp(-off * off * 3.2f - (p.Y - d.Y) * (p.Y - d.Y) / (h * h * 0.02f)));
                }
                float far = MathF.Sqrt(p.X * p.X + p.Z * p.Z);
                return far < 1e-4f ? p : new(p.X * (1 - inward / far), p.Y, p.Z * (1 - inward / far));
            }
        },
    };

    public static readonly PropType Container = new("shipping_container", "Shipping container", Category.Cargo)
    {
        About = "20 feet long, or 40 in a place 12.19 m deep. The doors are at the front and one can walk in.", Eras = [Era.Modern], FactoryBend = 0.3f,
        Size = new(2.44f, 2.59f, 6.06f), Min = new(1.8f, 1.9f, 2f), Max = new(3, 3.2f, 12.2f), Budget = 620,
        Settings = [Common.Paint(8, "blue", "red", "green", "orange", "white", "grey", "brown", "turquoise"), Setting.Number("open", "Doors open", 0, 0, 1, 0.05f), Setting.Switch("label", "Place for a label", true)],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, h = m.H, post = 0.15f * m.Chunky, foot = 0.15f, head = 0.09f, front = z - 0.085f, skin = 0.035f, inner = 0.07f;
            Finish paint = m.Painted(Bands.Paint), folds = m.Painted(Bands.Corrugated), inside = folds.Shade(0.8f), corner = paint.Shade(0.72f);
            foreach (int s in (int[])[-1, 1])
                foreach (int t in (int[])[-1, 1])
                {
                    float end = t > 0 ? front : z;
                    m.Block(paint, Low(s * x, foot, t * end, s * (x - post), t * (end - post)), High(s * x, h - 0.12f, t * end, s * (x - post), t * (end - post)), 0.02f, Edges.AlongY, Faces.Top | Faces.Bottom, 1);
                    // The castings that cranes and lashings hold on to.
                    foreach (float y in (float[])[0, h - 0.13f])
                    {
                        if (m.Level < 2) m.Block(corner, Low(s * x, y, t * z, s * (x - 0.19f), t * (z - 0.21f)), High(s * x, y + 0.13f, t * z, s * (x - 0.19f), t * (z - 0.21f)), 0.012f, Edges.None, y == 0 ? Faces.Bottom : Faces.None);
                        m.Anchor(new(s * x, y + 0.065f, t * z), new(s * 0.5f, y == 0 ? 0.2f : 1, t * 0.5f));
                    }
                }
            Maker.Sides(s =>
            {
                m.Block(paint, Low(s * x, 0.02f, z - 0.2f, s * (x - 0.09f), -z + 0.2f), High(s * x, foot, z - 0.2f, s * (x - 0.09f), -z + 0.2f), 0, Edges.None, Faces.Front | Faces.Back | (s > 0 ? Faces.Left : Faces.Right), 2);
                m.Block(paint, Low(s * x, h - head, z - 0.2f, s * (x - 0.09f), -z + 0.2f), High(s * x, h - 0.01f, z - 0.2f, s * (x - 0.09f), -z + 0.2f), 0, Edges.None, Faces.Front | Faces.Back, 2);
                Wall(folds, s * (x - skin), s, foot, h - head);
                Wall(inside, s * (x - inner), -s, foot, h - 0.05f);
            });
            Across(-z, -z + 0.09f, 0.02f, foot, Faces.Front);
            Across(-z, -z + 0.09f, h - head, h - 0.01f, Faces.None);
            Across(front - 0.12f, front, 0.02f, foot, Faces.Back);
            Across(front - 0.12f, front, h - 0.13f, h - 0.01f, Faces.None);
            float a = x - post, b = x - inner;
            m.Face(folds, new(a, foot, -z + skin), new(-a, foot, -z + skin), new(-a, h - head, -z + skin), new(a, h - head, -z + skin));
            m.Face(inside, new(-b, foot, -z + inner), new(b, foot, -z + inner), new(b, h - 0.05f, -z + inner), new(-b, h - 0.05f, -z + inner));
            float edge = x - 0.05f, last = front - 0.05f;
            m.Face(folds, new(-edge, h - 0.025f, last), new(edge, h - 0.025f, last), new(edge, h - 0.025f, -z + 0.05f), new(-edge, h - 0.025f, -z + 0.05f));
            m.Face(inside, new(-b, h - 0.05f, -z + inner), new(b, h - 0.05f, -z + inner), new(b, h - 0.05f, front - 0.1f), new(-b, h - 0.05f, front - 0.1f));
            m.Block(m.Boards.Shade(0.8f), new(-b, foot - 0.03f, -z + inner), new(b, foot, front - 0.01f), 0, Edges.None, Faces.All & ~Faces.Top, 2);
            if (m.Close) m.Face(Maker.Rust.Shade(0.6f), new(-edge, 0.03f, -z + 0.05f), new(edge, 0.03f, -z + 0.05f), new(edge, 0.03f, last), new(-edge, 0.03f, last));

            Maker.Sides(s => m.Hinged(s < 0 ? "door_left" : "door_right", new(s * (x - 0.02f), h / 2, front), Vector3.UnitY * s, 265, m.Number("open"), () =>
            {
                float from = s * (x - 0.02f), to = s * 0.006f, low = 0.14f, high = h - 0.14f, face = front + 0.04f;
                var (left, right) = (MathF.Min(from, to), MathF.Max(from, to));
                m.Block(paint, new(left, low, front), new(right, high, face), 0.01f, Edges.None, Faces.Front, 1);
                m.Face(folds, new(left, low, face), new(right, low, face), new(right, high, face), new(left, high, face));
                m.Bump(new(left, low, front), new(right, high, face), moves: true);
                if (!m.Close) return;
                foreach (float at in (float[])[0.24f, 0.72f])
                {
                    float bar = s * (x - 0.02f) * at;
                    m.Tube(Maker.Steel.Shade(0.8f), [new(bar, low - 0.02f, face + 0.02f), new(bar, high + 0.02f, face + 0.02f)], 0.017f * m.Chunky, 5);
                    m.Block(paint.Shade(0.8f), new(bar - 0.05f, low + 0.02f, face), new(bar + 0.05f, low + 0.12f, face + 0.038f), 0, Edges.None, Faces.Back);
                    m.Block(paint.Shade(0.8f), new(bar - 0.05f, high - 0.12f, face), new(bar + 0.05f, high - 0.02f, face + 0.038f), 0, Edges.None, Faces.Back);
                    m.Block(Maker.Steel, new(MathF.Min(bar, bar - s * 0.34f), h * 0.42f, face + 0.02f), new(MathF.Max(bar, bar - s * 0.34f), h * 0.42f + 0.045f, face + 0.043f), 0, Edges.None, Faces.None, 0);
                }
            }));
            // On the side at +X, where it is longest.
            if (m.On("label")) { float wide = MathF.Min(2, m.D * 0.3f), tall = wide / 2; Vector3 low = new(x - skin + 0.004f, h * 0.55f - tall / 2, wide / 2); m.Blank("label", new(0, tall, 0), low, low with { Z = -wide / 2 }); }

            m.Weighs(2200 * m.D / 6.06f * m.W * h / 6.32f, Material.Metal, floats: true);
            m.Bump(new(-x, 0, -z), new(x, foot, front));
            m.Bump(new(-x, h - head, -z), new(x, h, front));
            Maker.Sides(s => m.Bump(Low(s * x, foot, front, s * (x - inner), -z), High(s * x, h - head, front, s * (x - inner), -z)));
            m.Bump(new(-x, foot, -z), new(x, h - head, -z + inner));
            m.Use("open", new(0, h * 0.45f, z), Vector3.UnitZ);
            m.Holds(new(0, foot, (front - z) / 2), b * 2, m.D - 0.2f, h - head - foot);
            m.Holds(new(0, h, 0), m.W * 0.95f, m.D * 0.95f, 3);

            void Wall(Finish f, float at, int way, float y0, float y1)
            {
                float z0 = (-z + inner) * -way, z1 = (front - 0.02f) * -way;
                if (way > 0) (z0, z1) = (front - 0.02f, -z + inner); else (z0, z1) = (-z + inner, front - 0.02f);
                m.Face(f, new(at, y0, z0), new(at, y0, z1), new(at, y1, z1), new(at, y1, z0));
            }
            void Across(float z0, float z1, float y0, float y1, Faces hide) => m.Block(paint, new(-x + 0.19f, y0, z0), new(x - 0.19f, y1, z1), 0, Edges.None, Faces.Left | Faces.Right | hide, 0);
            static Vector3 Low(float x0, float y, float z0, float x1, float z1) => new(MathF.Min(x0, x1), y, MathF.Min(z0, z1));
            static Vector3 High(float x0, float y, float z0, float x1, float z1) => new(MathF.Max(x0, x1), y, MathF.Max(z0, z1));
        },
    };
}
