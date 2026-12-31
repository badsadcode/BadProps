using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>What stands along a road.</summary>
internal static class Street
{
    public static readonly PropType Lamp = new("street_lamp", "Street lamp", Category.Street)
    {
        About = "Its mast stands at the origin. The arm reaches to the right, or to both sides.", Eras = [Era.Modern], FactoryBend = 1, Breaks = true, Aliases = ["lamp_post"],
        Size = new(2.4f, 7, 0.3f), Min = new(0.5f, 2.4f, 0.2f), Max = new(6, 12, 0.8f), Budget = 292,
        Settings = [Setting.Choice("style", "Style", new("steel", "Steel mast"), new("concrete", "Concrete mast", 0, 0.5f), new("old", "Old, cast iron", 0.4f)), Setting.Choice("arms", "Arms", new("single", "One"), new("double", "Two", 2)), Common.Paint(4, "grey", "green", "white", "black"), Setting.Switch("lit", "Lit", true)],
        Make = m =>
        {
            string style = m.Choice("style");
            bool old = style == "old", concrete = style == "concrete", two = m.Choice("arms") == "double";
            int[] sides = two ? [1, -1] : [1];
            float h = m.H, thin = MathF.Min(h * 0.012f * m.Chunky, m.D / 2 / (old ? 2.3f : concrete ? 1.9f : 1.7f)), reach = m.W / 2, wide = MathF.Min(m.D, 0.3f);
            var paint = m.Painted(Bands.Paint);
            // An old lamp with one light carries it on top.
            bool crown = old && !two;
            float light = MathF.Min(h * 0.14f, 0.7f), mast = old ? crown ? h - light : h - thin * 2 : h * 0.955f;

            m.Weighs((concrete ? 95 : old ? 32 : 16) * h + 12 * sides.Length, concrete ? Material.Concrete : Material.Metal, @fixed: true, hazard: m.On("lit") ? Hazard.Electric : Hazard.None);
            m.Anchor(new(0, h * 0.62f, thin), new(0, 0.3f, 1));
            m.Anchor(new(0, 0.5f, thin * 1.5f), new(0, 0.2f, 1));
            if (m.Broken)
            {
                float a = MathF.Min(0.7f, h * 0.12f), b = h * 0.52f;
                m.Piece("stump", a * 2, () => Mast(0, a, true));
                m.Piece("mast_lower", b - a, () => Mast(a, b, true));
                m.Piece("mast_upper", mast - b, () => { Mast(b, mast, true); if (!old) foreach (int s in sides) Arm(s); });
                foreach (int s in sides) m.Piece(two ? s > 0 ? "head_right" : "head_left" : "head", 0.6f, () => Head(s, true));
                return;
            }
            Mast(0, mast, false);
            foreach (int s in sides) { if (!crown) Arm(s); Head(s, false); }
            float r = Radius(0) * 1.3f;
            m.Bump(new(-r, 0, -r), new(r, mast, r), !concrete);
            foreach (int s in sides) if (!old) m.Bump(new(MathF.Min(0, s * reach), h * 0.93f, -wide / 2), new(MathF.Max(0, s * reach), h, wide / 2));

            float Radius(float y) => thin * (concrete ? 1.45f : 1.15f) * Geo.Lerp(1, 0.58f, y / h);

            void Mast(float from, float to, bool torn) => m.Always(() =>
            {
                Func<Vector3, Vector3>? tear = !torn ? null : p => (MathF.Abs(p.Y - from) < 1e-3f && from > 0) || (MathF.Abs(p.Y - to) < 1e-3f && to < mast) ? p + new Vector3(0, (Rng.At(new(p.X > 0 ? 1 : 0, p.Z > 0 ? 1 : 0, MathF.Abs(p.X) > MathF.Abs(p.Z) ? 1 : 0), 411) - 0.5f) * thin * 3, 0) : p;
                float R(float y) => Radius(y);
                if (concrete)
                {
                    m.Lathe(Maker.Concrete, [(R(from) * 1.3f, from), (R(to) * 1.3f, to)], 4, true, facets: true, top: torn || m.Close, bottom: torn, turn: MathF.PI / 4, warp: tear);
                    return;
                }
                List<(float, float)> line = [(R(from), from)];
                if (old)
                {
                    // A foot with a ring, and another ring half way up.
                    if (from == 0) line = [(thin * 2.3f, 0), (thin * 2.3f, h * 0.03f), (thin * 1.7f, h * 0.045f), (thin * 1.5f, h * 0.095f)];
                    if (from <= h * 0.13f && to > h * 0.15f) line.AddRange([(thin * 1.8f, h * 0.125f), (R(h * 0.14f), h * 0.14f)]);
                    if (from < h * 0.6f && to > h * 0.62f) line.AddRange([(R(h * 0.6f), h * 0.6f), (thin * 1.4f, h * 0.608f), (R(h * 0.616f), h * 0.616f)]);
                }
                else if (from == 0) line = [(thin * 1.7f, 0), (thin * 1.7f, h * 0.075f), (R(h * 0.08f), h * 0.08f)];
                if (to > line[^1].Item2 + 0.01f) line.Add((R(to), to));
                line.RemoveAll(p => p.Item2 > to + 1e-4f);
                m.Lathe(paint, [.. line], 8, true, crease: 50, top: torn || m.Close, bottom: torn, warp: tear);
            });

            void Arm(int s) => m.Always(() =>
            {
                float t = thin * 0.62f, end = reach - (old ? wide * 0.5f : wide * 1.2f);
                var steel = concrete ? m.Painted(Bands.Paint, "grey") : paint;
                if (old) m.Tube(steel, [new(0, h * 0.90f, 0), new(s * end * 0.45f, h * 0.955f, 0), new(s * end * 0.8f, h - t, 0), new(s * end, h * 0.965f, 0), new(s * end, h * 0.93f, 0)], t * 0.8f, 5, ends: true);
                else m.Tube(steel, [new(0, mast - thin * 2, 0), new(s * end * 0.12f, h * 0.975f, 0), new(s * end * 0.5f, h - thin * 1.4f, 0), new(s * end, h - thin * 1.4f, 0)], t, 5, 0.8f, ends: true);
            });

            void Head(int s, bool broken) => m.Always(() =>
            {
                bool lit = m.On("lit") && !broken;
                string name = two ? s > 0 ? "glow_right" : "glow_left" : "glow";
                var glass = new Finish(Bands.Glaze, new(0.80f, 0.80f, 0.76f));
                var bulb = new Finish(Bands.Bulb, Vector3.One);
                Vector3 warm = new(1, 0.70f, 0.38f), down = -Vector3.UnitY;
                if (crown)
                {
                    float r = MathF.Min(light * 0.36f, m.D * 0.5f), y = mast;
                    m.At(0, y, 0, () =>
                    {
                        m.Lathe(paint, [(r * 0.62f, 0), (r * 0.66f, light * 0.07f)], 6, facets: true, top: true, bottom: true);
                        m.Lathe(glass, [(r * 0.56f, light * 0.07f), (r * 0.86f, light * 0.66f)], 6, facets: true, top: broken, bottom: broken);
                        m.Lathe(paint, [(r, light * 0.66f), (r * 0.42f, light * 0.88f), (r * 0.12f, light)], 6, facets: true, top: true, bottom: true);
                        if (lit) m.Glowing(name, new(0, light * 0.36f, 0), () => m.Lathe(bulb, [(r * 0.575f, light * 0.08f), (r * 0.872f, light * 0.65f)], 6, facets: true));
                    });
                    if (!broken) m.Shine("light", new(0, y + light * 0.36f, 0), lit ? warm : default, lit ? h * 2.4f : 0);
                    return;
                }
                if (old)
                {
                    float end = reach - wide * 0.5f, r = wide * 0.5f, top = h * 0.935f, tall = wide * 1.1f;
                    m.At(s * end, top - tall, 0, () =>
                    {
                        m.Lathe(paint, [(r, 0), (r * 0.72f, tall * 0.42f), (r * 0.3f, tall * 0.62f), (r * 0.2f, tall)], 7, top: true, bottom: true);
                        m.Lathe(glass, [(0, -tall * 0.28f), (r * 0.48f, -tall * 0.14f), (r * 0.6f, 0)], 7, crease: 80, top: broken);
                        if (lit) m.Glowing(name, new(0, -tall * 0.14f, 0), () => m.Lathe(bulb, [(0, -tall * 0.30f), (r * 0.50f, -tall * 0.15f), (r * 0.62f, -0.002f)], 7, crease: 80));
                    });
                    if (!broken) m.Shine("light", new(s * end, top - tall * 1.15f, 0), lit ? warm : default, lit ? h * 2 : 0, down);
                    return;
                }
                // A flat head that is thickest where the lamp sits.
                float inner = reach - wide * 2.3f, thick = wide * 0.42f, y1 = h, y0 = h - thick;
                m.At(new Matrix4x4(s, 0, 0, 0, 0, 1, 0, 0, 0, 0, s, 0, 0, 0, 0, 1), () =>
                {
                    Vector3 a = new(inner, y0, -wide * 0.45f), b = new(reach, y1, wide * 0.45f);
                    m.Block(paint, a, b, thick * 0.3f, Edges.Top, Faces.None, 0, p => p.X < (a.X + b.X) / 2 ? new(p.X, Geo.Lerp(p.Y, y1 - thick * 0.45f, 0.5f), p.Z * 0.6f) : p.Y > (y0 + y1) / 2 ? new(p.X, p.Y - thick * 0.12f, p.Z * 0.9f) : p);
                    float g0 = Geo.Lerp(inner, reach, 0.36f), g1 = Geo.Lerp(inner, reach, 0.93f), gz = wide * 0.31f;
                    m.Block(glass, new(g0, y0 - 0.02f, -gz), new(g1, y0 + 0.03f, gz), 0, Edges.None, broken ? Faces.None : Faces.Top, 0);
                    if (lit) m.Glowing(name, new((g0 + g1) / 2, y0 - 0.02f, 0), () => m.Block(bulb, new(g0 - 0.003f, y0 - 0.024f, -gz - 0.003f), new(g1 + 0.003f, y0, gz + 0.003f), 0, Edges.None, Faces.Top, 0));
                });
                if (!broken) m.Shine("light", new(s * (reach - wide), y0 - 0.05f, 0), lit ? warm : default, lit ? h * 2.4f : 0, down);
            });
        },
    };
}
