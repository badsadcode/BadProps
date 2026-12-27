using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Books that somebody would search a ruin for, and simple ones to fill shelves.</summary>
internal static class Books
{
    internal static readonly Era[] Eras = [Era.Fantasy, Era.Medieval];
    private static readonly Finish Ink = new(Bands.Soot, new(2.2f, 1.7f, 1.4f)), Bone = new(Bands.Wax, new(0.93f, 0.90f, 0.82f)), Black = new(Bands.Soot, Vector3.One), Gilt = new(Bands.Metal, new(1, 0.74f, 0.30f));
    private static readonly Vector3[] Covers = [new(0.72f, 0.34f, 0.30f), new(0.34f, 0.62f, 0.44f), new(0.30f, 0.50f, 0.96f), new(0.84f, 0.92f, 0.92f), new(0.56f, 0.52f, 0.52f), new(0.52f, 0.36f, 0.78f), new(0.90f, 0.84f, 0.44f), new(0.30f, 0.32f, 0.40f), new(0.36f, 0.66f, 0.78f)];

    private static readonly ChoiceSetting Kinds = Setting.Choice("kind", "Book of", new("spells", "Spells"), new("herbs", "Herbs"), new("death", "Death"), new("beasts", "Beasts"), new("journal", "Travels"), new("lore", "Lore"));

    private static Finish Leather(Maker m, string kind) => new(Bands.Leather, kind switch
    {
        "spells" => new(0.40f, 0.34f, 0.74f), "herbs" => new(0.42f, 0.60f, 0.32f), "death" => new(0.30f, 0.27f, 0.30f), "beasts" => new(0.72f, 0.24f, 0.20f), "journal" => new(0.98f, 0.76f, 0.54f),
        _ => m.Random("cover").Pick(Covers),
    });

    private static Finish Fittings(string kind) => kind switch { "spells" or "lore" => Maker.Brass, "herbs" => Maker.Bronze, "death" => Maker.Steel, _ => new(Bands.Iron, new(1.15f, 1.15f, 1.15f)) };

    /// <summary>Magic ink shines in a fantasy world. Elsewhere it is gold.</summary>
    private static Finish Magic(Maker m) => m.Era == Era.Fantasy ? new(Bands.Arcane, Vector3.One) : Gilt;

    /// <summary>What the book is about, as a flat picture inside a circle with the radius 1.</summary>
    /// <param name="on">From the picture to the prop. The number is the layer: higher ones lie on lower ones.</param>
    private static void Picture(Maker m, string kind, bool page, Func<float, float, int, Vector3> on)
    {
        if (m.Level == 2) return;
        void Fill(Finish f, int layer, params (float X, float Y)[] points) => m.Face(f, [.. points.Select(p => on(p.X, p.Y, layer))]);
        (float, float)[] Round(float x, float y, float rx, float ry, int sides) => [.. Enumerable.Range(0, sides).Select(i => { float a = MathF.Tau * (i + 0.5f) / sides; return (x + MathF.Cos(a) * rx, y + MathF.Sin(a) * ry); })];
        void Ring(Finish f, int layer, float inner, float outer, int sides, float turn)
        {
            (float, float) At(int i, float r) { float a = turn + MathF.Tau * i / sides; return (MathF.Cos(a) * r, MathF.Sin(a) * r); }
            for (int i = 0; i < sides; i++) Fill(f, layer, At(i, inner), At(i, outer), At(i + 1, outer), At(i + 1, inner));
        }
        switch (kind)
        {
            case "spells":
                // On pale paper it needs something dark to shine on.
                if (page) Fill(new(Bands.Plaster, new(0.24f, 0.18f, 0.40f)), 1, Round(0, 0, 1.14f, 1.14f, 8));
                Ring(Magic(m), 2, 0.86f, 1, 8, 0.39f);
                if (page) Ring(Magic(m), 3, 0.68f, 0.84f, 4, 0);
                else Ring(Magic(m), 3, 0.64f, 0.84f, 3, MathF.PI / 2);
                if (page) Ring(Magic(m), 4, 0.68f, 0.84f, 4, MathF.PI / 4);
                break;
            case "herbs":
                var leaf = page ? new Finish(Bands.Plaster, new(0.38f, 0.56f, 0.26f)) : Gilt;
                Fill(leaf.Shade(0.75f), 1, (-0.05f, -1), (0.05f, -1), (0.04f, 0.6f), (-0.04f, 0.6f));
                foreach (int s in (int[])[-1, 1])
                    for (int i = 0; i < 3; i++)
                    {
                        float y = -0.62f + i * 0.42f + (s > 0 ? 0.12f : 0), l = 0.80f - i * 0.16f;
                        (float, float)[] blade = [(s * 0.03f, y), (s * l * 0.62f, y + 0.06f), (s * l, y + 0.42f), (s * l * 0.36f, y + 0.30f)];
                        Fill(leaf, 2, s > 0 ? blade : [.. blade.Reverse()]);
                    }
                Fill(leaf, 2, (0, 0.44f), (0.17f, 0.70f), (0, 1), (-0.17f, 0.70f));
                break;
            case "death":
                var bone = page ? Ink : Bone;
                var hole = page ? new Finish(Bands.Plaster, new(0.97f, 0.89f, 0.72f)) : Black;
                Fill(bone, 1, Round(0, 0.22f, 0.76f, 0.72f, 8));
                Fill(bone, 2, (-0.42f, -0.92f), (0.42f, -0.92f), (0.46f, -0.2f), (-0.46f, -0.2f));
                foreach (int s in (int[])[-1, 1]) { Fill(hole, 3, Round(s * 0.32f, 0.16f, 0.21f, 0.22f, 6)); Fill(hole, 3, (s * 0.15f - 0.03f, -0.90f), (s * 0.15f + 0.03f, -0.90f), (s * 0.15f + 0.03f, -0.56f), (s * 0.15f - 0.03f, -0.56f)); }
                Fill(hole, 3, (-0.1f, -0.32f), (0.1f, -0.32f), (0, -0.1f));
                break;
            case "beasts":
                // An eye, and what it was that scratched the book.
                Fill(page ? Ink : Bone, 1, (-1, 0), (-0.5f, -0.38f), (0, -0.50f), (0.5f, -0.38f), (1, 0), (0.5f, 0.38f), (0, 0.50f), (-0.5f, 0.38f));
                Fill(new(Bands.Plaster, new(0.86f, 0.58f, 0.12f)), 2, Round(0, 0, 0.42f, 0.42f, 8));
                Fill(Black, 3, (0, -0.38f), (0.10f, 0), (0, 0.38f), (-0.10f, 0));
                for (int i = 0; i < 3; i++) Fill(page ? Ink : Black, 1, (-0.7f + i * 0.45f, 0.62f), (-0.62f + i * 0.45f, 0.60f), (-0.40f + i * 0.45f, 1));
                break;
            case "journal" when page:
                // A map: mountains, a way and a cross.
                foreach (var (x, y, s) in ((float, float, float)[])[(-0.5f, 0.35f, 0.42f), (0.1f, 0.5f, 0.5f), (0.62f, 0.3f, 0.34f)]) { Fill(Ink, 1, (x - s, y - s * 0.5f), (x + s, y - s * 0.5f), (x, y + s)); Fill(new(Bands.Plaster, new(0.97f, 0.89f, 0.72f)), 2, (x - s * 0.55f, y - s * 0.42f), (x + s * 0.7f, y - s * 0.42f), (x + 0.02f, y + s * 0.72f)); }
                for (int i = 0; i < 4; i++) { float x = -0.8f + i * 0.32f, y = -0.75f + MathF.Sin(i * 1.3f) * 0.18f; Fill(Ink, 1, (x, y), (x + 0.18f, y + 0.02f), (x + 0.17f, y + 0.10f), (x - 0.01f, y + 0.08f)); }
                foreach (int s in (int[])[-1, 1]) Fill(new(Bands.Plaster, new(0.70f, 0.14f, 0.10f)), 1 + (s + 1) / 2, (0.55f, -0.55f - s * 0.20f), (0.65f, -0.55f - s * 0.20f), (0.95f, -0.55f + s * 0.20f), (0.85f, -0.55f + s * 0.20f));
                break;
            case "lore":
                Ring(page ? new Finish(Bands.Plaster, new(0.66f, 0.16f, 0.12f)) : Gilt, 1, 0.76f, 1, 4, MathF.PI / 4);
                Fill(page ? Ink : Gilt, 1, Round(0, 0, 0.36f, 0.36f, 4));
                break;
        }
    }

    /// <summary>A heavy book, shut and lying on its back cover, from y = 0. Its spine is on the left and it is read from the front.</summary>
    private static void Shut(Maker m, string kind, float w, float h, float d)
    {
        Finish cover = Leather(m, kind), metal = Fittings(kind);
        float relief = MathF.Min(h * 0.12f, 0.010f), top = h - relief, board = MathF.Min(top * 0.13f, 0.008f), x = w / 2, z = d / 2, round = MathF.Min(top * 0.22f, w * 0.12f), left = -x + round, edge = d * 0.03f;
        m.Always(() =>
        {
            m.Block(cover, new(left, 0, -z), new(x, board, z), 0, Edges.None, Faces.Bottom | Faces.Left, 2);
            m.Block(cover, new(left, top - board, -z), new(x, top, z), board * 0.4f, Edges.Top, Faces.Left, 2);
            m.Block(Desk.Paper, new(left, board, -z + edge), new(x - edge, top - board, z - edge), 0, Edges.None, Faces.Top | Faces.Bottom | Faces.Left, 2);
            m.Sheet(cover, 1, 4, new(d, top * 1.3f), (u, v) => Spine(Geo.Lerp(-z, z, u), v, 0.86f));
        });
        Vector3 Spine(float at, float v, float @out) => new(left - MathF.Sin(v * MathF.PI) * round * @out, v * top, at);
        if (m.Close)
        {
            // What fills the spine at both ends, and the cords under its leather.
            Maker.Sides(s => { Vector3[] end = [.. Enumerable.Range(0, 5).Select(i => Spine(s * (z - edge), i / 4f, 0.84f))]; m.Face(Desk.Paper.Shade(0.7f), s > 0 ? [.. end.Reverse()] : end); });
            foreach (float at in (float[])[-0.62f, 0, 0.62f]) m.Sheet(cover.Shade(0.8f), 1, 4, new(d * 0.06f, top * 1.3f), (u, v) => Spine(at * z + (u - 0.5f) * d * 0.06f, v, 1));
        }
        if (kind == "journal")
        {
            // A cord around it instead of a lock.
            foreach (float at in (float[])[x * 0.42f, x * 0.54f])
                m.Strap(new(Bands.Leather, new(0.50f, 0.36f, 0.28f)), [new(at, 0, -z - 0.0005f), new(at, top, -z - 0.0005f), new(at, top, z + 0.0005f), new(at, 0, z + 0.0005f)], [-Vector3.UnitZ, new(0, 1, -1), new(0, 1, 1), Vector3.UnitZ], w * 0.045f, 0.0015f);
            m.Block(new(Bands.Leather, new(0.50f, 0.36f, 0.28f)), new(x * 0.36f, top, -d * 0.04f), new(x * 0.60f, h, d * 0.04f), 0.002f, Edges.Top, Faces.Bottom, 0);
            return;
        }
        if (m.Level < 2)
        {
            // Metal on the corners.
            float a = MathF.Min(w, d) * 0.20f, y = top + 0.0010f;
            foreach (int s in (int[])[-1, 1]) m.Face(metal, s > 0 ? [new(x, y, z), new(x, y, z - a), new(x - a, y, z)] : [new(x, y, -z), new(x - a, y, -z), new(x, y, -z + a)]);
            foreach (int s in (int[])[-1, 1]) m.Face(metal, s > 0 ? [new(left, y, z), new(left + a, y, z), new(left, y, z - a)] : [new(left, y, -z), new(left, y, -z + a), new(left + a, y, -z)]);
        }
        if (kind != "herbs")
            foreach (float at in (float[])[-0.45f, 0.45f])
                m.Strap(metal, [new(x * 0.66f, top, at * z), new(x + 0.0005f, top, at * z), new(x + 0.0005f, top * 0.22f, at * z)], [Vector3.UnitY, new(0.7f, 0.7f, 0), Vector3.UnitX], d * 0.07f, 0.0015f);
        float centre = (left + x * 0.66f) / 2, r = MathF.Min((x * 0.66f - left) * 0.46f, z * 0.62f);
        Picture(m, kind, false, (px, py, layer) => new(centre + px * r, top + 0.0009f * layer, -py * r));
        if (kind == "spells")
            m.Always(() => m.At(centre, top, 0, () => m.Lathe(Magic(m), [(r * 0.30f, 0), (r * 0.20f, relief * 0.7f), (0, relief)], 6, crease: 5, facets: true)));
    }

    /// <summary>A heavy book, open at the page that matters.</summary>
    private static void Open(Maker m, string kind, float w, float h, float d)
    {
        float x = w / 2, z = d * 0.47f, board = MathF.Min(h * 0.12f, 0.008f), wide = x - d * 0.035f;
        var y = Desk.Open(m, Leather(m, kind), x, z, h * 0.95f, board, kind != "lore" ? 1 : 0);
        float r = MathF.Min(wide * 0.28f, z * 0.66f), centre = wide * 0.66f;
        if (kind == "lore") (r, centre) = (wide * 0.12f, -wide * 0.52f);
        Picture(m, kind, true, (px, py, layer) => { float at = centre + px * r; return new(at, y(at) + MathF.Max(0.0008f, h * 0.012f) * layer, -py * r - (kind == "lore" ? z * 0.60f : 0)); });
        // A ribbon to find the page again.
        if (m.Close)
            m.Strap(new(Bands.Cloth, new(0.72f, 0.14f, 0.14f)), [new(-wide * 0.10f, y(-wide * 0.10f) + 0.001f, z * 0.45f), new(-wide * 0.12f, y(-wide * 0.12f) + 0.001f, z * 0.93f), new(-wide * 0.13f, board, d / 2 - 0.002f), new(-wide * 0.10f, 0.001f, d / 2 - 0.002f)], [Vector3.UnitY, Vector3.UnitY, new(0, 0.3f, 1), Vector3.UnitZ], w * 0.022f, 0.0006f);
        if (kind == "spells" && m.Era == Era.Fantasy) m.Shine("light", new(centre, h + 0.05f, 0), new(0.25f, 0.75f, 0.9f), 1.2f);
    }

    public static readonly PropType Tome = new("tome", "Tome", Category.Magic)
    {
        About = "A heavy book, shut, with its spine on the left. The cover shows what it is about. In a fantasy world a book of spells glows.",
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.26f, 0.08f, 0.34f), Min = new(0.12f, 0.03f, 0.15f), Max = new(0.7f, 0.25f, 0.9f), Budget = 190, Eras = Eras, Aliases = ["spellbook", "grimoire"], Settings = [Kinds],
        Make = m => Shut(m, m.Choice("kind"), m.W, m.H, m.D),
    };

    public static readonly PropType OpenTome = new("open_tome", "Open tome", Category.Magic)
    {
        About = "Open at a page with a picture: a magic circle, a plant, a skull, an eye or a map.",
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.52f, 0.07f, 0.34f), Min = new(0.24f, 0.03f, 0.15f), Max = new(1.4f, 0.22f, 0.9f), Budget = 150, Eras = Eras, For = ("tome", "open"), Settings = [Kinds],
        Make = m => Open(m, m.Choice("kind"), m.W, m.H, m.D),
    };

    /// <summary>A simple book as on a shelf: X from 0 to <paramref name="thick"/>, upright, its spine at +Z.</summary>
    private static void Plain(Maker m, Finish cover, float thick, float tall, float deep, float gilt, bool lies = false)
    {
        float z = deep / 2, board = MathF.Min(thick * 0.14f, 0.006f), edge = tall * 0.025f;
        // On a shelf nobody sees what it stands on.
        var foot = lies ? Faces.None : Faces.Bottom;
        if (!m.Close)
        {
            m.Always(() => m.Block(cover, new(0, 0, -z), new(thick, tall, z), 0, Edges.None, foot | (m.Level == 1 ? Faces.Top | Faces.Back : Faces.None), 1));
            if (m.Level == 1) { m.Face(Desk.Paper, new(0, tall, z), new(thick, tall, z), new(thick, tall, -z), new(0, tall, -z)); m.Face(Desk.Paper, new(thick, 0, -z), new(0, 0, -z), new(0, tall, -z), new(thick, tall, -z)); }
            return;
        }
        m.Always(() =>
        {
            m.Block(cover, new(0, 0, -z), new(board, tall, z - board), 0, Edges.None, foot | Faces.Front, 1);
            m.Block(cover, new(thick - board, 0, -z), new(thick, tall, z - board), 0, Edges.None, foot | Faces.Front, 1);
            m.Block(cover, new(0, 0, z - board), new(thick, tall, z), 0, Edges.None, foot | Faces.Back, 1);
            m.Block(Desk.Paper, new(board, lies ? edge : 0, -z + edge), new(thick - board, tall - edge, z - board), 0, Edges.None, foot | Faces.Front | Faces.Left | Faces.Right, 1);
        });
        // Gold on the spine, or a label.
        if (gilt < 0.25f) return;
        foreach (var (a, b) in gilt < 0.7f ? ((float, float)[])[(0.10f, 0.125f), (0.84f, 0.865f)] : [(0.62f, 0.80f)])
            m.Face(gilt < 0.7f ? Gilt : Desk.Paper, new(gilt < 0.7f ? 0 : thick * 0.14f, tall * a, z + 0.0006f), new(gilt < 0.7f ? thick : thick * 0.86f, tall * a, z + 0.0006f), new(gilt < 0.7f ? thick : thick * 0.86f, tall * b, z + 0.0006f), new(gilt < 0.7f ? 0 : thick * 0.14f, tall * b, z + 0.0006f));
    }

    public static readonly PropType Row = new("book_row", "Row of books", Category.Magic)
    {
        About = "For a shelf, spines to the front. The last one leans on the others.",
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.62f, 0.30f, 0.21f), Min = new(0.25f, 0.14f, 0.1f), Max = new(1.6f, 0.6f, 0.45f), Budget = 620, Eras = Eras, Aliases = ["books"],
        Make = m =>
        {
            var random = m.Random("row");
            float usual = MathF.Max(m.H * 0.15f, m.W / 13), at = -m.W / 2;
            for (int i = 0; i < 16; i++)
            {
                float thick = usual * random.Between(0.65f, 1.3f), tall = m.H * random.Between(0.70f, 0.97f), deep = m.D * random.Between(0.76f, 0.98f), gilt = random.Next();
                var cover = new Finish(Bands.Leather, random.Pick(Covers)).Shade(random.Between(0.8f, 1));
                const float lean = 0.24f;
                float room = m.W / 2 - at, z = m.D / 2 - deep / 2 - 0.004f - random.Next() * m.D * 0.02f;
                bool last = room - thick < usual * 1.4f + MathF.Sin(lean) * m.H * 0.92f;
                if (last)
                {
                    tall = MathF.Min(tall, m.H * 0.92f);
                    thick = MathF.Min(thick, (room - MathF.Sin(lean) * tall) / MathF.Cos(lean));
                    m.At(Matrix4x4.CreateRotationZ(lean) * Matrix4x4.CreateTranslation(at + MathF.Sin(lean) * tall, 0, z), () => Plain(m, cover, thick, tall, deep, gilt));
                    return;
                }
                m.At(at, 0, z, () => Plain(m, cover, thick, tall, deep, gilt));
                at += thick + 0.0008f;
            }
        },
    };

    public static readonly PropType Pile = new("book_pile", "Pile of books", Category.Magic)
    {
        About = "Something small can stand on it.",
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.36f, 0.27f, 0.28f), Min = new(0.18f, 0.07f, 0.14f), Max = new(0.8f, 0.9f, 0.6f), Budget = 330, Eras = Eras, Aliases = ["book_stack"],
        Make = m =>
        {
            var random = m.Random("pile");
            int count = Math.Clamp((int)(m.H / (m.W * 0.13f)), 2, 8);
            float[] thick = [.. Enumerable.Range(0, count).Select(_ => random.Between(0.7f, 1.4f))];
            float scale = m.H / thick.Sum(), y = 0, most = MathF.Min(0.24f, MathF.Min(0.32f * m.D / m.W, 0.24f * m.W / m.D));
            for (int i = 0; i < count; i++)
            {
                float size = i == 0 ? 1 : random.Between(0.76f, 1) * (1 - 0.02f * i), tall = m.W * 0.80f * size, deep = m.D * 0.72f * size, t = thick[i] * scale, turn = random.Around(most) + (random.Next() < 0.3f ? MathF.PI : 0), gilt = random.Next();
                var cover = new Finish(Bands.Leather, random.Pick(Covers)).Shade(random.Between(0.8f, 1));
                m.At(Matrix4x4.CreateRotationZ(MathF.PI / 2) * Matrix4x4.CreateTranslation(tall / 2, 0, 0) * Geo.Place(0, y, 0, turn), () => Plain(m, cover, t, tall, deep, gilt, true));
                y += t;
            }
            m.Holds(new(0, m.H, 0), m.W * 0.5f, m.D * 0.5f, 0.5f);
        },
    };

    public static readonly PropType Lectern = new("lectern", "Lectern", Category.Magic)
    {
        About = "With an open tome on it. Whoever reads stands in front.",
        Size = new(0.60f, 1.25f, 0.50f), Min = new(0.35f, 0.7f, 0.3f), Max = new(1.1f, 1.8f, 0.9f), Budget = 330, Eras = Eras, Aliases = ["book_stand"], Settings = [Setting.Switch("book", "Book on it", true), Kinds, Common.Wood],
        Make = m =>
        {
            const float tilt = 0.42f;
            float x = m.W / 2, z = m.D / 2, book = m.On("book") ? MathF.Min(0.07f, m.H * 0.055f) : 0.03f, deep = m.D * 0.94f, high = m.H - MathF.Sin(tilt) * deep / 2 - MathF.Cos(tilt) * book, foot = m.H * 0.06f, post = 0.075f * m.W / 0.6f;
            m.Always(() =>
            {
                m.Block(m.Wood, new(-x * 0.86f, 0, -foot * 0.7f), new(x * 0.86f, foot, foot * 0.7f), foot * 0.25f, Edges.Top, Faces.Bottom, 0);
                m.Block(m.Wood, new(-foot * 0.7f, 0, -z * 0.9f), new(foot * 0.7f, foot * 0.98f, z * 0.9f), foot * 0.25f, Edges.Top, Faces.Bottom, 2);
                m.TurnedLeg(new(0, foot * 0.9f, 0), high - foot * 0.9f - 0.02f, post);
            });
            m.At(Matrix4x4.CreateRotationX(tilt) * Matrix4x4.CreateTranslation(0, high, 0), () =>
            {
                m.Always(() => m.Planking(new(-x, -0.028f, -deep / 2), new(x, 0, deep / 2), 0, 2, 3, 0.006f, Edges.Top));
                m.Block(m.Wood, new(-x * 0.94f, 0, deep / 2 - 0.022f), new(x * 0.94f, 0.028f, deep / 2), 0.005f, Edges.Top, Faces.Bottom, 0);
                if (m.On("book")) m.At(0, 0, -0.012f, () => Open(m, m.Choice("kind"), m.W * 0.90f, book, MathF.Min(deep * 0.86f, m.W * 0.66f)));
            });
            m.Use("work", new(0, high, z), -Vector3.UnitZ);
            m.Bump(new(-x * 0.86f, 0, -z * 0.8f), new(x * 0.86f, m.H * 0.94f, z * 0.8f));
        },
    };

    public static readonly PropType Scroll = new("scroll", "Scroll", Category.Magic)
    {
        About = "Rolled up with a seal, or spread out with a picture. If nobody chooses, a place that is nearly as deep as wide gets the open one.",
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.32f, 0.05f, 0.22f), Min = new(0.12f, 0.02f, 0.02f), Max = new(1.0f, 0.2f, 0.7f), Budget = 220, Eras = Eras, Settings = [Setting.Choice("pose", "It is", new("rolled", "Rolled up"), new("open", "Spread out")), Kinds],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2;
            var lie = Matrix4x4.CreateRotationZ(-MathF.PI / 2);
            var knob = new Finish(Bands.Wood, new(0.60f, 0.44f, 0.36f));
            string kind = m.Choice("kind");
            if (m.IsOpen("pose") ? m.D < m.W * 0.45f : m.Choice("pose") == "rolled")
            {
                float r = MathF.Min(m.H, m.D) / 2, paper = r * 0.86f, half = x * 0.80f;
                m.At(lie * Matrix4x4.CreateTranslation(0, r, 0), () =>
                {
                    m.Always(() => m.Lathe(Desk.Paper, [(paper * 0.55f, -half), (paper, -half), (paper, half), (paper * 0.55f, half)], 9, crease: 30));
                    Maker.Sides(s => m.Lathe(knob, s > 0 ? [(paper * 0.55f, half - 0.004f), (paper * 0.34f, half + (x - half) * 0.35f), (r * 0.62f, half + (x - half) * 0.7f), (0, x)] : [(0, -x), (r * 0.62f, -half - (x - half) * 0.7f), (paper * 0.34f, -half - (x - half) * 0.35f), (paper * 0.55f, -half + 0.004f)], 7, crease: 70));
                    m.Lathe(new(Bands.Cloth, new(0.66f, 0.16f, 0.16f)), [(r * 0.90f, -x * 0.07f), (r * 0.90f, x * 0.07f)], 9);
                });
                // The seal on its ribbon.
                m.At(Matrix4x4.CreateRotationX(0.7f) * Matrix4x4.CreateTranslation(0, r, 0), () => m.Lathe(kind == "spells" ? Magic(m) : new(Bands.Wax, new(0.70f, 0.13f, 0.11f)), [(r * 0.44f, r * 0.84f), (r * 0.36f, r * 0.99f)], 7, top: true));
                return;
            }
            // The paper lies flat between two rolls that it curls into.
            float roll = MathF.Min(m.H / 2, x * 0.16f), end = x - roll, low = 0.0015f;
            Vector3 On(float at, float to, float up) => new(at, low + up + roll * 0.9f * MathF.Pow(MathF.Abs(at) / end, 6), to);
            m.Always(() => m.Sheet(Desk.Paper, 8, 1, new(end * 2, m.D * 0.86f), (u, v) => On(Geo.Lerp(-end, end, u), Geo.Lerp(z, -z, v) * 0.86f, 0)));
            Maker.Sides(s =>
            {
                var place = Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(s * end, roll, 0);
                m.Always(() => m.At(place, () => m.Lathe(Desk.Paper.Shade(0.94f), [(roll, -z * 0.86f), (roll, z * 0.86f)], 8, top: true, bottom: true)));
                m.At(place, () => m.Lathe(knob, [(roll * 0.4f, -z), (roll * 0.55f, -z * 0.9f), (roll * 0.55f, z * 0.9f), (roll * 0.4f, z)], 6, top: true, bottom: true));
            });
            float r2 = MathF.Min(end * 0.46f, z * 0.62f);
            Picture(m, kind == "lore" ? "journal" : kind, true, (px, py, layer) => On(px * r2, -py * r2, 0.0008f * layer));
            if (kind == "spells" && m.Era == Era.Fantasy) m.Shine("light", new(0, 0.06f, 0), new(0.25f, 0.75f, 0.9f), 1);
        },
    };
}
