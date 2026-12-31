using System.Numerics;
using static BadProps.Core.Types.Modern;

namespace BadProps.Core.Types;

/// <summary>What stands on quays and in sheds: drums, pallets, crates, cans and tanks.</summary>
internal static class Freight
{
    public static readonly PropType PlasticDrum = Type("plastic_drum", "Plastic drum", Category.Cargo, V(0.6f, 0.95f, 0.6f), 300, "With a black lid and a clamp around it.", [Common.Paint(3, "blue", "white", "black", "green")], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H;
        var body = m.Painted(Bands.Plastic);
        m.Lathe(body, [(r * 0.86f, 0), (r * 0.98f, h * 0.05f), (r, h * 0.30f), (r * 0.95f, h * 0.33f), (r, h * 0.36f), (r, h * 0.66f), (r * 0.95f, h * 0.69f), (r * 0.98f, h * 0.72f), (r * 0.88f, h * 0.90f)], 12, crease: 50);
        m.Always(() => m.Lathe(Maker.Rubber, [(r * 0.93f, h * 0.90f), (r * 0.93f, h), (r * 0.80f, h), (r * 0.78f, h * 0.975f)], 12, crease: 50, top: true));
        if (m.Close) m.Box(Maker.Steel, r * 0.90f, h * 0.915f, -r * 0.14f, r * 0.97f, h * 0.955f, r * 0.14f);
        m.Weighs(9 * h / 0.95f, Material.Plastic, floats: true);
        m.Bump(new(-r, 0, -r), new(r, h, r), true);
        m.Holds(new(0, h, 0), r * 1.2f, r * 1.2f, 1);
    });

    public static readonly PropType DrumPallet = Type("drum_pallet", "Drums on a pallet", Category.Cargo, V(1.2f, 1.1f, 1.2f), 400, "Four oil drums with straps around them.", [Common.Paint(4, "blue", "green", "red", "yellow", "black"), Setting.Choice("contents", "Contents", new("fuel", "Fuel, explodes"), new("oil", "Oil, burns", 2), new("empty", "Nothing", 2))], m =>
    {
        float x = m.W / 2, z = m.D / 2, low = MathF.Min(0.15f, m.H * 0.2f), h = m.H - low, r = MathF.Min(x, z) * 0.485f;
        Pallet(m, -x, -z, x, z, 0, low);
        foreach (int i in (int[])[-1, 1])
            foreach (int k in (int[])[-1, 1])
                m.At(i * (x - r * 1.03f), low, k * (z - r * 1.03f), () =>
                {
                    var paint = m.Painted(Bands.Paint).Shade(0.93f + 0.07f * i * k);
                    m.Lathe(paint, [(r * 0.97f, 0), (r * 0.97f, h * 0.32f), (r, h * 0.34f), (r * 0.97f, h * 0.36f), (r * 0.97f, h * 0.65f), (r, h * 0.67f), (r * 0.97f, h * 0.69f), (r, h)], 11, crease: 60);
                    m.Always(() => m.Lathe(paint, [(r, h * (m.Close ? 0.975f : 1)), (0, h * (m.Close ? 0.975f : 1))], 11, heap: true));
                });
        foreach (float y in (float[])[0.42f, 0.80f]) Belt(m, Maker.Pvc(0.75f, 0.62f, 0.15f), x - 0.002f, z - 0.002f, low + h * y, 0.05f, r * 0.5f);
        string contents = m.Choice("contents");
        m.Weighs(25 + 4 * (18 + (contents == "empty" ? 0 : 165)) * MathF.Pow(r / 0.29f, 2) * h / 0.95f, Material.Metal, floats: contents == "empty", hazard: contents switch { "fuel" => Hazard.Explosive, "oil" => Hazard.Flammable, _ => Hazard.None });
        Corners(m, x, m.H * 0.95f, z);
        m.Bump(new(-x, 0, -z), new(x, m.H, z));
        m.Holds(new(0, m.H, 0), x * 1.5f, z * 1.5f, 1);
    });

    public static readonly PropType PalletType = Type("pallet", "Pallet", Category.Cargo, V(1.2f, 0.15f, 0.8f), 110, "A wooden pallet. In a place higher than 0.22 m there is a stack of them.", [Common.Wood], m =>
    {
        int count = Math.Clamp((int)MathF.Round(m.H / 0.15f), 1, 6);
        float one = m.H / count, x = m.W / 2, z = m.D / 2;
        var random = m.Random("stack");
        var off = Enumerable.Range(0, count).Select(i => count == 1 ? 0 : random.Around(0.02f)).ToArray();
        if (!m.Broken) { for (int i = 0; i < count; i++) Pallet(m, -x + 0.02f + off[i], -z, x - 0.02f + off[i], z, i * one, (i + 1) * one, count > 1); }
        else
        {
            foreach (int half in (int[])[0, 1]) m.Piece(half == 0 ? "boards_front" : "boards_back", 2, () => { for (int i = 0; i < count; i++) foreach (int b in half == 0 ? (int[])[3, 4] : [0, 1, 2]) Board(m, m.Wood, -x + 0.02f, -z, x - 0.02f, z, (i + 1) * one, one, b); });
            foreach (int s in (int[])[-1, 0, 1]) m.Piece("skid_" + (s + 2), 1, () => { for (int i = 0; i < count; i++) Skid(m, m.Wood, -x + 0.02f, -z, x - 0.02f, z, i * one, one, s); });
        }
        m.Weighs(22 * count * m.W * m.D / 0.96f, Material.Wood, floats: true);
        m.Bump(new(-x, 0, -z), new(x, m.H, z));
        m.Holds(new(0, m.H, 0), m.W * 0.95f, m.D * 0.95f, 2);
    }, breaks: true, bend: 0.25f, max: V(1.6f, 0.9f, 1.4f));

    public static readonly PropType CargoPallet = Type("cargo_pallet", "Loaded pallet", Category.Cargo, V(1.2f, 1.5f, 1), 890, "Boxes with straps, a bale in film, or sacks.", [Setting.Choice("load", "Load", new("boxes", "Boxes"), new("film", "Wrapped in film"), new("sacks", "Sacks")), Setting.Switch("label", "Place for a label", false)], m =>
    {
        float x = m.W / 2, z = m.D / 2, low = MathF.Min(0.15f, m.H * 0.15f), h = m.H - low, e = 0.03f;
        string load = m.Choice("load");
        m.Lump("pallet", 1, () => Pallet(m, -x, -z, x, z, 0, low));
        if (load == "film" && !m.Broken)
        {
            var film = Maker.Pvc(0.80f, 0.82f, 0.80f);
            m.Box(film, -x + e, low, -z + e, x - e, m.H, z - e, 0.07f, Faces.Bottom);
            // Its folds.
            if (m.Close) for (int i = 1; i < 6; i++) { float y = low + h * i / 6; Belt(m, film.Shade(i % 2 == 0 ? 0.9f : 1), x - e + 0.012f, z - e + 0.012f, y + h * 0.03f, h * 0.05f, 0.09f); }
        }
        else if (m.Level == 2) m.Box(load == "sacks" ? new Finish(Bands.Cloth, new(0.70f, 0.65f, 0.54f)) : Maker.Cardboard, -x + e, low, -z + e, x - e, m.H, z - e, 0, Faces.Bottom);
        else
        {
            int layers = Math.Max(2, (int)MathF.Round(h / (load == "sacks" ? 0.26f : 0.42f)));
            float tall = h / layers;
            foreach (int a in (int[])[0, 1])
                foreach (int b in (int[])[0, 1])
                    m.Lump($"load_{a * 2 + b + 1}", 6, () =>
                    {
                        for (int i = 0; i < layers; i++)
                        {
                            float shade = 0.82f + 0.2f * Rng.At(new(a, i, b), 421), gap = load == "sacks" ? 0 : 0.006f;
                            float x0 = -x + e + a * (x - e), z0 = -z + e + b * (z - e);
                            var f = load == "sacks" ? new Finish(Bands.Cloth, new Vector3(0.80f, 0.74f, 0.62f) * shade) : Maker.Cardboard.Shade(shade * 1.1f);
                            m.Block(f, new(x0 + gap, low + i * tall, z0 + gap), new(x0 + x - e - gap, low + (i + 1) * tall - (load == "sacks" ? 0 : 0.004f), z0 + z - e - gap), load == "sacks" ? tall * 0.32f : 0, load == "sacks" ? x > z ? Edges.AlongX : Edges.AlongZ : Edges.None, m.Broken || i == 0 ? Faces.None : Faces.Bottom);
                        }
                    });
            if (!m.Broken && load == "boxes") foreach (float s in (float[])[-0.4f, 0.4f]) m.Strap(Maker.Rubber, [new(s * x, low, z - e), new(s * x, m.H - 0.006f, z - e), new(s * x, m.H - 0.006f, -z + e), new(s * x, low, -z + e)], [Vector3.UnitZ, V(0, 1, 1), V(0, 1, -1), -Vector3.UnitZ], 0.04f, 0.005f);
        }
        if (m.On("label")) { float w = MathF.Min(0.4f, m.W * 0.3f); m.Blank("label", new(0, w * 0.7f, 0), new(-w / 2, low + h * 0.55f, z - e + 0.02f), new(w / 2, low + h * 0.55f, z - e + 0.02f)); }
        m.Weighs(22 + m.W * h * m.D * (load == "sacks" ? 900 : 220), load == "sacks" ? Material.Cloth : Material.Wood, floats: load != "sacks");
        Corners(m, x, low * 0.5f, z);
        m.Bump(new(-x, 0, -z), new(x, m.H, z));
        m.Holds(new(0, m.H, 0), m.W * 0.8f, m.D * 0.8f, 1);
    }, breaks: true);

    public static readonly PropType ShippingCrate = Type("shipping_crate", "Plywood crate", Category.Cargo, V(1.5f, 1.5f, 1.5f), 290, "On skids, with a frame around each side.", [Common.Wood, Setting.Switch("label", "Place for a stencil", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, low = MathF.Min(0.12f, m.H * 0.12f), t = MathF.Min(0.022f, m.W * 0.03f), b = MathF.Min(0.11f, m.W * 0.1f), h = m.H;
        var ply = new Finish(Bands.Boards, new(1, 0.93f, 0.80f));
        float ix = x - t, iz = z - t;
        m.Lump("skids", 2, () => { foreach (int s in (int[])[-1, 0, 1]) m.Box(m.Wood.Shade(0.8f), s * (x - b) - b / 2, 0, -z, s * (x - b) + b / 2, low, z, 0, Faces.Top); });
        if (!m.Broken) m.Box(ply, -ix, low, -iz, ix, h - t, iz, 0, Faces.Bottom);
        else m.Piece("floor", 2, () => m.Box(ply, -ix, low, -iz, ix, low + t, iz));
        foreach (int s in (int[])[-1, 1])
        {
            m.Lump(s > 0 ? "front" : "back", 2, () =>
            {
                if (m.Broken) m.Box(ply, -ix, low + t, s * (iz - t), ix, h - t, s * iz);
                if (m.Level < 2) Frame(-x, low, x, h - t, (u0, y0, u1, y1) => m.Box(m.Wood, u0, y0, s * iz, u1, y1, s * z, 0, s > 0 ? Faces.Back : Faces.Front));
            });
            m.Lump(s > 0 ? "right" : "left", 2, () =>
            {
                if (m.Broken) m.Box(ply, s * (ix - t), low + t, -iz, s * ix, h - t, iz);
                if (m.Level < 2) Frame(-iz, low, iz, h - t, (u0, y0, u1, y1) => m.Box(m.Wood, s * ix, y0, u0, s * x, y1, u1, 0, s > 0 ? Faces.Left : Faces.Right));
            });
        }
        m.Lump("lid", 2, () =>
        {
            if (m.Broken) m.Box(ply, -ix, h - t, -iz, ix, h - t * 0.5f, iz);
            foreach (int s in (int[])[-1, 0, 1]) m.Box(m.Wood, -x, h - t, s * (z - b / 2) - b / 2, x, h, s * (z - b / 2) + b / 2, 0, Faces.Bottom);
        });
        if (m.On("label")) { float w = m.W * 0.4f; m.Blank("label", new(0, w * 0.6f, 0), new(-w / 2, h * 0.4f, iz + 0.004f), new(w / 2, h * 0.4f, iz + 0.004f)); }
        m.Weighs(240 * m.W * h * m.D / 3.4f, Material.Wood, floats: true);
        Corners(m, x, low, z);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Holds(new(0, h, 0), m.W * 0.9f, m.D * 0.9f, 1.5f);

        void Frame(float u0, float y0, float u1, float y1, Action<float, float, float, float> board)
        {
            board(u0, y0, u0 + b, y1);
            board(u1 - b, y0, u1, y1);
            board(u0 + b, y0, u1 - b, y0 + b);
            board(u0 + b, y1 - b, u1 - b, y1);
        }
    }, breaks: true);

    public static readonly PropType CardboardBoxes = Type("cardboard_boxes", "Cardboard boxes", Category.Cargo, V(0.5f, 0.4f, 0.4f), 80, "One box, or a pile that somebody meant to clear away.", [Setting.Choice("amount", "Amount", new("one", "One"), new("pile", "A pile")), Setting.Switch("label", "Place for a label", false)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        var random = m.Random("boxes");
        var tape = Maker.Pvc(0.72f, 0.60f, 0.42f);
        bool one = m.Choice("amount") == "one";
        m.Weighs(6 * m.W * h * m.D / 0.08f, Material.Cloth, floats: true, hazard: Hazard.Flammable);
        m.Bump(new(-x, 0, -z), new(x, h * (one ? 1 : 0.6f), z));
        if (one)
        {
            var card = Maker.Cardboard.Shade(random.Between(0.9f, 1.15f));
            float t = 0.008f;
            if (m.Broken)
            {
                Maker.Sides(s => m.Piece(s < 0 ? "left" : "right", 1, () => m.Box(card, s * x, 0, -z, s * (x - t), h, z)));
                Maker.Sides(s => m.Piece(s < 0 ? "back" : "front", 1, () => m.Box(card, -x + t, 0, s * z, x - t, h, s * (z - t))));
                m.Piece("bottom", 1, () => m.Box(card, -x + t, 0, -z + t, x - t, t, z - t));
                return;
            }
            m.Box(card, -x, 0, -z, x, h - 0.002f, z, 0.006f, Faces.Bottom);
            m.Strap(tape, [new(-x, h * 0.75f, 0), new(-x, h - 0.002f, 0), new(x, h - 0.002f, 0), new(x, h * 0.75f, 0)], [-Vector3.UnitX, V(-1, 1, 0), V(1, 1, 0), Vector3.UnitX], 0.05f, 0.002f);
        }
        else
        {
            (float X, float Y, float Z, float W, float H, float D)[] pile = [(-0.48f, 0, -0.42f, 0.94f, 0.55f, 0.95f), (0.48f, 0, -0.35f, 0.86f, 0.42f, 1.05f), (0.1f, 0, 0.62f, 1.1f, 0.36f, 0.66f), (-0.42f, 0.55f, -0.38f, 0.76f, 0.45f, 0.80f), (0.46f, 0.42f, -0.3f, 0.66f, 0.30f, 0.72f)];
            int i = 0;
            foreach (var p in pile)
            {
                float turn = random.Around(0.08f), shade = random.Between(0.82f, 1.15f);
                m.Lump("box_" + ++i, p.W * p.H * p.D, () => m.At(Matrix4x4.CreateRotationY(turn) * Matrix4x4.CreateTranslation(p.X * x, p.Y * h, p.Z * z), () =>
                {
                    float bx = p.W * x / 2 * 0.92f, bz = p.D * z / 2 * 0.92f, by = p.H * h * 0.995f;
                    m.Box(Maker.Cardboard.Shade(shade), -bx, 0, -bz, bx, by, bz, 0, Faces.Bottom);
                    if (m.Close) m.Box(tape.Shade(shade), -bx, by - 0.001f, -0.025f, bx, by + 0.002f, 0.025f, 0, Faces.All & ~Faces.Top);
                }));
            }
        }
        if (m.On("label")) { float w = m.W * 0.3f, lz = one ? z + 0.002f : z * 0.96f; m.Blank("label", new(0, w * 0.6f, 0), new(-w / 2, h * (one ? 0.3f : 0.05f), lz), new(w / 2, h * (one ? 0.3f : 0.05f), lz)); }
    }, breaks: true, max: V(2, 1.6f, 1.6f), aliases: ["cardboard_box"]);

    public static readonly PropType PlasticCrate = Type("plastic_crate", "Plastic crate", Category.Cargo, V(0.6f, 0.3f, 0.4f), 700, "For fish, fruit or bottles. They stack.", [Common.Paint(5, "blue", "red", "green", "yellow", "grey"), Setting.Choice("contents", "Contents", new("empty", "Nothing"), new("fruit", "Fruit"), new("fish", "Fish"), new("bottles", "Bottles"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.014f, rim = h * 0.13f;
        var f = m.Painted(Bands.Plastic);
        string contents = m.Choice("contents");
        var random = m.Random("contents");
        m.Tray(f, V(-x + 0.01f, 0, -z + 0.01f), V(x - 0.01f, h - rim, z - 0.01f), t);
        // A thick rim, and ribs on the outside.
        Belt(m, f, x, z, h - rim, rim, 0, 0.026f);
        if (m.Close)
            foreach (int s in (int[])[-1, 1])
            {
                for (int i = -2; i <= 2; i++) m.Box(f.Shade(0.85f), i * x * 0.38f - 0.008f, 0, s * (z - 0.011f), i * x * 0.38f + 0.008f, h - rim, s * z, 0, Faces.Top | Faces.Bottom | (s > 0 ? Faces.Back : Faces.Front));
                m.Box(Maker.Rubber, s * (x + 0.0005f), h - rim * 0.8f, -z * 0.35f, s * (x - 0.01f), h - rim * 0.25f, z * 0.35f, 0, Faces.Top | Faces.Bottom | Faces.Front | Faces.Back);
            }
        float full = h * 0.72f;
        if (contents == "fruit")
        {
            var fruit = random.Next() < 0.5f ? Maker.Pvc(0.86f, 0.46f, 0.12f) : Maker.Pvc(0.80f, 0.68f, 0.18f);
            m.Always(() => m.Box(fruit.Shade(0.7f), -x + 0.025f, full - 0.02f, -z + 0.025f, x - 0.025f, full, z - 0.025f, 0, Faces.All & ~Faces.Top));
            float r = MathF.Min(x, z) * 0.19f;
            if (m.Close) for (int i = 0; i < 4; i++) for (int k = 0; k < 3; k++)
            {
                float a = (i - 1.5f) * x * 0.44f + random.Around(0.01f), b = (k - 1) * z * 0.56f + random.Around(0.01f);
                m.At(a, full - r * 0.4f, b, () => m.Lathe(fruit, [(r, r * 0.6f), (r * 0.75f, r * 1.3f), (0, r * 1.6f)], 5));
            }
        }
        else if (contents == "fish")
        {
            m.Always(() => m.Box(Maker.Pvc(0.80f, 0.86f, 0.90f), -x + 0.025f, full - 0.02f, -z + 0.025f, x - 0.025f, full - 0.01f, z - 0.025f, 0, Faces.All & ~Faces.Top));
            if (m.Level < 2) for (int i = 0; i < 5; i++)
            {
                float a = (i - 2) * x * 0.34f, way = i % 2 == 0 ? 1 : -1, l = z * 0.75f;
                m.Bar(new(Bands.Metal, new Vector3(0.62f, 0.68f, 0.74f) * random.Between(0.8f, 1.1f)), [(new(a, full + 0.015f, way * l), 0.03f), (new(a, full + 0.02f, way * l * 0.4f), x * 0.26f), (new(a, full + 0.015f, -way * l * 0.65f), 0.025f), (new(a, full + 0.01f, -way * l), x * 0.18f)], Vector3.UnitX, 0.03f);
            }
        }
        else if (contents == "bottles" && m.Level < 2)
        {
            var glass = random.Next() < 0.5f ? Maker.Pvc(0.16f, 0.30f, 0.14f) : Maker.Pvc(0.34f, 0.18f, 0.08f);
            float r = MathF.Min(x / 5.2f, z / 3.6f);
            for (int i = 0; i < 4; i++) for (int k = 0; k < 3; k++) m.At((i - 1.5f) * x * 0.44f, h * 0.46f, (k - 1) * z * 0.56f, () => m.Lathe(glass, [(r, 0), (r, h * 0.2f), (r * 0.35f, h * 0.42f), (r * 0.35f, h * 0.55f)], 5, crease: 60, top: true));
        }
        m.Weighs((1.8f + contents switch { "empty" => 0, "bottles" => 14, _ => 16 }) * m.W * h * m.D / 0.072f, Material.Plastic, floats: contents == "empty");
        m.Bump(new(-x, 0, -z), new(x, h, z));
        if (contents == "empty") m.Holds(new(0, t, 0), m.W * 0.85f, m.D * 0.8f, h);
    });

    public static readonly PropType JerryCan = Type("jerry_can", "Jerry can", Category.Cargo, V(0.35f, 0.47f, 0.17f), 200, "For fuel, of steel or of plastic.", [Setting.Choice("kind", "Kind", new("steel", "Steel"), new("plastic", "Plastic")), Common.Paint(4, "olive", "red", "green", "blue", "black"), Setting.Switch("full", "Full", true)], m =>
    {
        bool steel = m.Choice("kind") == "steel";
        float x = m.W / 2, z = m.D / 2, h = m.H, top = h * 0.84f;
        var f = m.Painted(steel ? Bands.Paint : Bands.Plastic);
        m.Box(f, -x, 0, -z + 0.003f, x, top, z - 0.003f, z * 0.42f);
        // Pressed crosswise, so that it does not bulge.
        if (m.Close) foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1])
            m.Beam(f.Shade(0.8f), new(-x * 0.66f, top * (0.5f - 0.32f * k), s * (z - 0.002f)), new(x * 0.66f, top * (0.5f + 0.32f * k), s * (z - 0.002f)), Vector3.UnitZ, 0.018f, 0.003f, hide: s > 0 ? Faces.Bottom : Faces.Top);
        foreach (float a in steel ? (float[])[-0.55f, 0, 0.55f] : [0]) m.Tube(f, [new(-x * 0.50f, top - 0.01f, a * z), new(-x * 0.42f, h - 0.012f, a * z), new(x * 0.34f, h - 0.012f, a * z), new(x * 0.42f, top - 0.01f, a * z)], steel ? 0.008f : 0.012f, 4);
        m.At(Matrix4x4.CreateRotationZ(-0.35f) * Matrix4x4.CreateTranslation(x * 0.62f, top - h * 0.03f, 0), () => m.Lathe(steel ? f : Maker.Rubber, [(z * 0.42f, 0), (z * 0.42f, h * 0.11f)], 8, top: true));
        float liters = m.W * top * m.D * 0.75f * 1000;
        m.Weighs((steel ? 4 : 1.3f) + (m.On("full") ? liters * 0.75f : 0), steel ? Material.Metal : Material.Plastic, floats: true, hazard: m.On("full") ? Hazard.Explosive : Hazard.None);
    });

    public static readonly PropType GasBottle = Type("gas_bottle", "Gas bottle", Category.Cargo, V(0.3f, 0.6f, 0.3f), 250, "For the kitchen, or a tall one for welding in a place higher than 0.9 m.", [Setting.Choice("kind", "Kind", new("household", "Household"), new("welding", "Welding", 2)), Common.Paint(4, "blue", "red", "grey", "orange", "green")], m =>
    {
        float h = m.H;
        bool tall = m.IsOpen("kind") ? h > 0.9f : m.Choice("kind") == "welding";
        float r = MathF.Min(MathF.Min(m.W, m.D) / 2, tall ? h * 0.12f : h * 0.4f);
        var f = m.Painted(Bands.Paint);
        if (tall)
        {
            m.Lathe(f, [(r, 0), (r, h * 0.76f), (r * 0.82f, h * 0.84f), (r * 0.42f, h * 0.88f), (r * 0.38f, h * 0.90f)], 11, true);
            m.Lathe(m.Coat("grey"), [(r * 0.50f, h * 0.885f), (r * 0.50f, h * 0.985f), (r * 0.30f, h)], 8, top: true);
        }
        else
        {
            m.Lathe(f, [(r * 0.86f, 0), (r * 0.86f, h * 0.06f), (r, h * 0.12f), (r, h * 0.60f), (r * 0.82f, h * 0.72f), (r * 0.30f, h * 0.78f), (0, h * 0.785f)], 12);
            // A collar that protects the valve, open at the front.
            m.Lathe(f, [(r * 0.62f, h * 0.72f), (r * 0.62f, h), (r * 0.54f, h), (r * 0.54f, h * 0.74f)], 10, crease: 50, open: (_, c) => c is 4 or 5);
            m.Lathe(Maker.Brass, [(r * 0.14f, h * 0.76f), (r * 0.14f, h * 0.90f)], 6, top: true);
        }
        m.Weighs(16 * MathF.Pow(r / 0.15f, 2) * h / 0.6f * (tall ? 1.6f : 1.4f), Material.Metal, hazard: Hazard.Gas);
        m.Anchor(new(0, h * 0.95f, 0), Vector3.UnitY);
        m.Bump(new(-r, 0, -r), new(r, h, r), true);
    }, max: V(0.5f, 1.8f, 0.5f));

    public static readonly PropType IbcTank = Type("ibc_tank", "Tank in a cage", Category.Cargo, V(1.2f, 1.16f, 1), 400, "A thousand litres in white plastic, on a steel pallet.", [Setting.Choice("contents", "Contents", new("water", "Water"), new("empty", "Nothing"), new("chemicals", "Chemicals", 2)), Setting.Switch("label", "Place for a label", false)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, low = h * 0.13f, bar = MathF.Min(0.011f, m.W * 0.012f), ix = x - bar * 3, iz = z - bar * 3, high = h * 0.94f;
        string contents = m.Choice("contents");
        var steel = Maker.Steel;
        m.Lump("pallet", 3, () =>
        {
            m.Box(steel.Shade(0.7f), -x, low * 0.8f, -z, x, low, z);
            foreach (int s in (int[])[-1, 0, 1]) m.Box(steel.Shade(0.6f), s * (x - 0.05f) - 0.05f, 0, -z, s * (x - 0.05f) + 0.05f, low * 0.8f, z, 0, Faces.Top);
        });
        m.Lump("tank", 4, () =>
        {
            m.Box((contents == "chemicals" ? Maker.Pvc(0.80f, 0.78f, 0.60f) : Maker.Pvc(0.88f, 0.90f, 0.88f)).Shade(m.Random("sun").Between(0.9f, 1.02f)), -ix, low, -iz, ix, high, iz, 0.06f, Faces.Bottom);
            m.Pillar(Maker.Rubber, 0, high, 0, MathF.Min(x, z) * 0.24f, h - high, 10);
            if (m.Level < 2) m.Lying(false, 0, low + 0.06f, iz, () => m.Lathe(Maker.Rubber, [(0.04f, 0), (0.04f, bar * 2.9f)], 7, top: true, bottom: m.Broken));
        });
        foreach (int s in (int[])[-1, 1])
        {
            m.Lump(s < 0 ? "cage_back" : "cage_front", 1, () => Cage(-x + bar, x - bar, (u, y) => new(u, y, s * (z - bar))));
            m.Lump(s < 0 ? "cage_left" : "cage_right", 1, () => Cage(-z + bar, z - bar, (u, y) => new(s * (x - bar), y, u)));
        }
        if (m.On("label")) { float w = m.W * 0.3f; m.Blank("label", new(0, w * 0.7f, 0), new(-w / 2, h * 0.5f, z - bar), new(w / 2, h * 0.5f, z - bar)); }
        m.Weighs((60 + (contents == "empty" ? 0 : 1000)) * m.W * h * m.D / 1.39f, Material.Plastic, floats: true);
        Corners(m, x, low, z);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Holds(new(0, h, 0), m.W * 0.8f, m.D * 0.8f, 1);

        void Cage(float from, float to, Func<float, float, Vector3> at)
        {
            foreach (float y in m.Close ? (float[])[0.18f, 0.44f, 0.70f, 0.96f] : [0.52f, 0.96f]) m.Tube(steel, [at(from, h * y - bar), at(to, h * y - bar)], bar, 4, ends: m.Broken);
            int n = m.Close ? 4 : 2;
            if (m.Level < 2) for (int i = 0; i <= n; i++) if (m.Broken || i < n) m.Tube(steel, [at(Geo.Lerp(from, to, i / (float)n), low), at(Geo.Lerp(from, to, i / (float)n), h * 0.96f - bar)], bar, 3, ends: m.Broken);
        }
    }, breaks: true);

    public static readonly PropType TarpPile = Type("tarp_pile", "Tarpaulin", Category.Cargo, V(2, 1.2f, 1.5f), 330, "Something lies under it, and ropes hold it down.", [Common.Paint(3, "blue", "green", "olive", "orange", "grey")], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H * 0.985f;
        var random = m.Random("lumps");
        (float X, float Z, float R, float H)[] under = [(random.Between(-0.45f, -0.2f), random.Around(0.2f), 0.55f, 1), (random.Between(0.25f, 0.5f), random.Around(0.25f), 0.5f, random.Between(0.55f, 0.8f)), (random.Around(0.2f), random.Between(0.1f, 0.4f), 0.5f, random.Between(0.5f, 0.8f))];
        var f = m.Painted(Bands.Cloth);
        m.Always(() => m.Sheet(f, 9, 9, new(m.W, m.D), (u, v) => At(u * 2 - 1, 1 - v * 2)));
        foreach (float a in (float[])[-1 / 3f, 1 / 3f]) m.Tube(m.Linen.Shade(0.7f), [.. Enumerable.Range(0, 10).Select(i => At(a, -1 + i / 4.5f) + V(0, 0.010f, 0))], 0.013f, 3);
        m.Weighs(160 * m.W * h * m.D / 3.6f, Material.Cloth);
        m.Bump(new(-x * 0.9f, 0, -z * 0.9f), new(x * 0.9f, h * 0.7f, z * 0.9f));

        Vector3 At(float a, float b)
        {
            float up = 0.12f, edge = MathF.Max(MathF.Abs(a), MathF.Abs(b));
            foreach (var u in under) up = MathF.Max(up, u.H * Math.Clamp(1.7f - 1.3f * MathF.Max(MathF.Abs(a - u.X), MathF.Abs(b - u.Z)) / u.R, 0, 1));
            if (edge > 0.99f) up = 0;
            return new(a * x * 0.99f, up * h, b * z * 0.99f);
        }
    }, aliases: ["covered_pile"]);

    // ---------------------------------------------------------------- shared

    /// <summary>A wooden pallet with five boards on three skids.</summary>
    internal static void Pallet(Maker m, float x0, float z0, float x1, float z1, float y0, float y1, bool plain = false)
    {
        var wood = m.Wood.Shade(0.95f);
        float h = y1 - y0;
        if (m.Level == 2) m.Always(() => m.Box(wood, x0, plain ? y1 - h * 0.4f : y0, z0, x1, y1, z1, 0, Faces.Bottom));
        else for (int b = 0; b < 5; b++) Board(m, wood, x0, z0, x1, z1, y1, h, b);
        if (m.Level < 2 || plain) foreach (int s in m.Level == 2 ? (int[])[0] : [-1, 0, 1]) Skid(m, wood.Shade(0.85f), x0, z0, x1, z1, y0, h, s);
    }
    private static void Board(Maker m, Finish wood, float x0, float z0, float x1, float z1, float top, float h, int i)
    {
        float one = (z1 - z0) / 5, a = z0 + i * one + (i == 0 ? 0 : one * 0.08f), b = z0 + (i + 1) * one - (i == 4 ? 0 : one * 0.08f);
        m.Always(() => m.Box(wood, x0, top - h * 0.17f, a, x1, top, b));
    }
    private static void Skid(Maker m, Finish wood, float x0, float z0, float x1, float z1, float y, float h, int s)
    {
        float wide = (x1 - x0) * 0.045f, at = (x0 + x1) / 2 + s * ((x1 - x0) / 2 - wide);
        m.Always(() => m.Box(wood, at - wide, y, z0 + 0.004f, at + wide, y + h * 0.83f, z1 - 0.004f, 0, Faces.Top));
    }

    /// <summary>A flat band around something square, with its corners cut off if wanted.</summary>
    internal static void Belt(Maker m, Finish f, float x, float z, float y, float high, float corner = 0, float thick = 0.004f)
    {
        if (corner > 0)
        {
            Vector3[] path = [new(-x + corner, y, z), new(x - corner, y, z), new(x, y, z - corner), new(x, y, -z + corner), new(x - corner, y, -z), new(-x + corner, y, -z), new(-x, y, -z + corner), new(-x, y, z - corner)];
            if (m.Level < 2) for (int i = 0; i < 8; i++) { Vector3 a = path[i], b = path[(i + 1) % 8], up = new(0, high, 0); m.Patch(f, a, b, b + up, a + up); }
            return;
        }
        foreach (int s in (int[])[-1, 1])
        {
            m.Box(f, -x, y, s * z, x, y + high, s * (z - thick));
            m.Box(f, s * x, y, -z + thick, s * (x - thick), y + high, z - thick, 0, Faces.Front | Faces.Back);
        }
    }

    /// <summary>Hooks at the four corners, for a winch.</summary>
    internal static void Corners(Maker m, float x, float y, float z) { foreach (int s in (int[])[-1, 1]) foreach (int t in (int[])[-1, 1]) m.Anchor(new(s * x, y, t * z), new(s * 0.5f, 1, t * 0.5f)); }
}
