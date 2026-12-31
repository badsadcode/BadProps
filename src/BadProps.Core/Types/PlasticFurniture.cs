using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>What stands in every yard on earth.</summary>
internal static class PlasticFurniture
{
    private const float Nest = 0.075f;

    public static readonly PropType Chair = new("plastic_chair", "Plastic chair", Category.Furniture)
    {
        About = "The white one that is everywhere. In a place that is higher than a chair there is a stack of them.", Eras = [Era.Modern], FactoryBend = 0.55f, Breaks = true, For = ("chair", "plastic"), Aliases = ["garden_chair"],
        Size = new(0.55f, 0.85f, 0.55f), Min = new(0.35f, 0.5f, 0.35f), Max = new(0.75f, 1.2f, 0.75f), Budget = 640,
        Settings = [Common.Paint(2, "white", "green", "blue", "red", "brown")],
        Make = m =>
        {
            // A chair is at most 0.92 m high. What is left over is for more of them, each a little higher than the one it sits in.
            int count = 1 + Math.Max(0, (int)MathF.Ceiling((m.H - 0.92f) / Nest));
            float h = m.H - (count - 1) * Nest, x = m.W / 2, z = m.D / 2, seat = h * 0.50f, thick = 0.014f * m.Chunky, rest = h * 0.75f;
            var plastic = m.Painted(Bands.Plastic);
            // Its seat has few corners from afar, and all of them are in the shade of an arm rest.
            if (!m.Close) m.Reach = 0.25f;
            m.Weighs(2.5f * count, Material.Plastic, floats: true);
            float top = seat + (count - 1) * Nest;
            m.Use("sit", new(0, top, 0), Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, top, z));
            m.Bump(new(-x, top, -z), new(x, m.H, -z + m.D * 0.25f));

            if (m.Broken)
            {
                m.Piece("seat", 3, () => { for (int i = 0; i < count; i++) m.At(0, i * Nest, 0, () => Seat(true)); });
                m.Piece("back", 2, () => { for (int i = 0; i < count; i++) m.At(0, i * Nest, 0, Back); });
                Maker.Sides(s => m.Piece(s < 0 ? "side_left" : "side_right", 1.4f, () => { for (int i = 0; i < count; i++) m.At(0, i * Nest, 0, () => Front(s)); }));
                Maker.Sides(s => m.Piece(s < 0 ? "leg_left" : "leg_right", 0.8f, () => { for (int i = 0; i < count; i++) m.At(0, i * Nest, 0, () => Behind(s)); }));
                return;
            }
            for (int i = 0; i < count; i++)
                m.At(0, i * Nest, 0, () => m.Always(() =>
                {
                    // In a stack only the uppermost shows its seat, and of the others little more than their sides.
                    bool last = i == count - 1;
                    Maker.Sides(s => { if (last || i == 0 || m.Level < 2) Front(s); if (last || i == 0) Behind(s); });
                    if (last) { Seat(false); Back(); }
                    else if (m.Close) { m.Block(plastic, new(-x * 0.76f, seat - 0.035f, z * 0.62f), new(x * 0.76f, seat, z * 0.70f), 0, Edges.None, Faces.Back | Faces.Left | Faces.Right); Rail(); }
                }));

            // The front leg, the arm rest and the way back to the back rest are one bar.
            void Front(int s) => m.Bar(plastic, [(new(s * x * 0.90f, 0, z * 0.95f), 0.045f), (new(s * x * 0.86f, seat, z * 0.80f), 0.07f), (new(s * x * 0.88f, rest * 0.95f, z * 0.72f), 0.055f), (new(s * x * 0.89f, rest, z * 0.50f), 0.06f), (new(s * x * 0.86f, rest * 1.01f, -z * 0.62f), 0.045f)], Vector3.UnitX, thick * 1.4f);

            void Behind(int s) => m.Bar(plastic, [(new(s * x * 0.86f, 0, -z * 0.95f), 0.045f), (new(s * x * 0.80f, seat, -z * 0.60f), 0.075f), (new(s * x * 0.76f, rest, -z * 0.74f), 0.06f), (new(s * x * 0.58f, h * 0.955f, -z * 0.90f), 0.055f)], Vector3.UnitX, thick * 1.4f);

            void Rail() => m.Bar(plastic, [(new(-x * 0.64f, h - 0.062f, -z * 0.87f), 0.07f), (new(-x * 0.25f, h - 0.035f, -z * 0.955f), 0.07f), (new(x * 0.25f, h - 0.035f, -z * 0.955f), 0.07f), (new(x * 0.64f, h - 0.062f, -z * 0.87f), 0.07f)], Vector3.Normalize(new(0, 1, -0.3f)), thick);

            void Back()
            {
                float low = seat + 0.035f;
                Rail();
                if (m.Level == 2) { m.Block(plastic, new(-x * 0.55f, low, -z * 0.86f), new(x * 0.55f, h * 0.93f, -z * 0.80f)); return; }
                for (int i = -2; i <= 2; i++) m.Bar(plastic, [(new(i * x * 0.24f, low - 0.05f, -z * 0.60f), x * 0.17f), (new(i * x * 0.25f, h * 0.94f, -z * (0.945f - 0.012f * i * i)), x * 0.17f)], Vector3.UnitX, thick * 0.8f);
            }

            void Seat(bool closed)
            {
                // A shallow tray with a rounded front edge.
                Vector3 Top(float u, float v)
                {
                    float a = u * 2 - 1, b = v * 2 - 1; // left to right, front to back
                    return new(a * x * Geo.Lerp(0.84f, 0.78f, v), seat - 0.022f * (1 - a * a) * (1 - b * b) - (v < 0.01f ? 0.022f : 0), -b * z * (v < 0.5f ? 0.80f : 0.62f));
                }
                m.Sheet(plastic, 2, 4, new(m.W * 0.8f, m.D * 0.7f), Top);
                if (closed) m.Sheet(plastic, 2, 4, new(m.W * 0.8f, m.D * 0.7f), (u, v) => Top(1 - u, v) - new Vector3(0, 0.03f, 0));
                else { Vector3 d = new(0, 0.02f, 0); m.Face(plastic.Shade(0.8f), Top(0, 1) - d, Top(1, 1) - d, Top(1, 0) - d, Top(0, 0) - d); }
                // The apron around it.
                var rim = new List<Vector3>();
                for (int i = 0; i < 2; i++) rim.Add(Top(i / 2f, 0));
                for (int i = 0; i < 4; i++) rim.Add(Top(1, i / 4f));
                for (int i = 2; i > 0; i--) rim.Add(Top(i / 2f, 1));
                for (int i = 4; i > 0; i--) rim.Add(Top(0, i / 4f));
                Vector3 deep = new(0, closed ? 0.03f : 0.045f, 0);
                // From further away the corners are enough.
                if (m.Level > 0) rim = [rim[0], rim[2], rim[6], rim[8]];
                for (int i = 0; i < rim.Count; i++) { Vector3 a = rim[i], b = rim[(i + 1) % rim.Count]; m.Patch(plastic, a - deep, b - deep, b, a); }
            }
        },
    };

    public static readonly PropType Table = Modern.Type("plastic_table", "Plastic table", Category.Furniture, new(0.9f, 0.72f, 0.9f), 260, "Goes with the chairs, with a hole for a parasol. Square, or round with the other setting.",
        [Setting.Choice("shape", "Shape", new("square", "Square"), new("round", "Round")), Common.Paint(2, "white", "green", "blue", "red", "brown")], m =>
        {
            m.Reach = 0.3f;
            float x = m.W / 2, z = m.D / 2, h = m.H, rim = 0.045f, hole = 0.022f;
            bool round = m.Choice("shape") == "round";
            var f = m.Painted(Bands.Plastic).Shade(m.Random("sun").Between(0.92f, 1));
            m.Lump("top", 4, () =>
            {
                if (round) m.At(Matrix4x4.CreateScale(x, 1, z), () => m.Always(() => m.Lathe(f, [(0.94f, h - rim), (1, h - rim), (1, h - 0.008f), (0.985f, h), (0, h)], 16, crease: 40, bottom: true)));
                else m.Always(() => m.Box(f, -x, h - rim, -z, x, h, z, 0.012f));
                if (m.Close && !m.Broken) m.At(0, h, 0, () => m.Lathe(Maker.Rubber, [(hole, 0.003f), (0, 0.003f)], 8));
            });
            // Legs with an open corner, as they are cast.
            float a = round ? x * 0.66f : x - 0.03f, b = round ? z * 0.66f : z - 0.03f;
            int n = 0;
            foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1])
                m.Lump("leg_" + ++n, 0.6f, () =>
                {
                    Vector3 In(Vector3 p) => p.Y < h * 0.5f ? p : new(p.X - s * x * 0.05f, p.Y, p.Z - k * z * 0.05f);
                    m.Always(() => m.Box(f, s * a, 0, k * b, s * (a - 0.075f), h - rim + 0.004f, k * (b - 0.012f), 0, Faces.Top, In));
                    m.Always(() => m.Box(f, s * a, 0, k * (b - 0.012f), s * (a - 0.012f), h - rim + 0.004f, k * (b - 0.075f), 0, Faces.Top, In));
                });
            m.Weighs(6.5f * m.W * m.D / 0.81f, Material.Plastic, floats: true);
            m.Holds(new(0, h, 0), m.W * (round ? 0.7f : 0.95f), m.D * (round ? 0.7f : 0.95f), 1);
            m.Bump(new(-x, h - rim, -z), new(x, h, z));
            foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Bump(Vector3.Min(new(s * a, 0, k * b), new(s * (a - 0.08f), h, k * (b - 0.08f))), Vector3.Max(new(s * a, 0, k * b), new(s * (a - 0.08f), h, k * (b - 0.08f))));
        }, breaks: true, aliases: ["garden_table"], @for: ("table", "plastic"));
}
