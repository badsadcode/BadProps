using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Where food is made ready.</summary>
internal static class FoodStations
{
    private static readonly Era[] Eras = [Era.Medieval, Era.Fantasy];
    private static readonly Finish Pale = new(Bands.Wood, new(1, 0.93f, 0.80f), Bands.EndGrain);

    public static readonly PropType Kitchen = new("kitchen_table", "Kitchen table", Category.Household)
    {
        About = "A board with a knife and a bowl stand on the left; the rest of the top is free.",
        Size = new(1.5f, 0.96f, 0.7f), Min = new(0.8f, 0.55f, 0.42f), Max = new(3.0f, 1.3f, 1.3f), Budget = 440, Eras = Eras, Aliases = ["prep_table"],
        Settings = [Setting.Choice("food", "Food", new("greens", "Vegetables"), new("bread", "Bread"), new("nothing", "Nothing", 2)), Setting.Switch("shelf", "Shelf below", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, high = 0.11f, top = m.H - high, u = MathF.Min(1, m.D / 0.7f);
            Station.Table(m, x, z, top, 0.055f, 0.085f, m.On("shelf") ? m.H * 0.22f : 0);
            var random = m.Random("kitchen");
            float bx = -x + 0.25f * u, bz = z * 0.22f, bw = 0.19f * u, bd = 0.125f * u, on = top + 0.022f;
            m.Always(() => m.Block(Pale, new(bx - bw, top, bz - bd), new(bx + bw, on, bz + bd), 0.005f, Edges.Top, Faces.Bottom, 0));
            m.At(Station.Lying(bx + bw * 0.55f, on + 0.006f, bz + bd * 0.8f, 0.25f + random.Around(0.2f)), () => Station.Knife(m, 0.27f * u, false));
            var food = m.Choice("food");
            m.Loose("bowl", new(bx, top, -z * 0.55f), () => m.Always(() => m.Bowl(m.Clay.Shade(1.1f), new(bx + random.Around(0.04f), top, -z * 0.52f), 0.115f * u, high - 0.004f, food == "nothing" ? null : food == "bread" ? new(Bands.Plaster, Vector3.One) : new(Bands.Glaze, new(0.42f, 0.62f, 0.24f)), 10)));
            if (food == "bread") m.Loose("food", new(bx, on, bz), () => m.Loaf(new(bx - bw * 0.25f, on, bz - bd * 0.1f), 0.075f * u, 0.4f));
            if (food == "greens")
                m.Loose("food", new(bx, on, bz), () =>
                {
                    // Carrots, and an onion that waits for the knife.
                    for (int i = 0; i < 3; i++)
                        m.At(Station.Lying(bx - bw * 0.62f + i * 0.042f * u, on + 0.014f * u, bz + bd * 0.62f, random.Around(0.25f)), () => m.Lathe(new(Bands.Glaze, new(0.98f, 0.46f, 0.10f)), [(0, 0), (0.014f * u, 0.12f * u), (0.006f * u, 0.135f * u)], 5, crease: 80, top: true));
                    m.At(bx + bw * 0.25f, on, bz - bd * 0.35f, () => m.Lathe(new(Bands.Glaze, new(0.86f, 0.62f, 0.36f)), [(0.012f * u, 0), (0.036f * u, 0.026f * u), (0.008f * u, 0.062f * u), (0, 0.072f * u)], 7, crease: 80));
                });
            float free = bx + bw + 0.04f;
            m.Holds(new((free + x) / 2, top, 0), (x - free) * 0.94f, m.D * 0.88f, 0.7f);
        },
    };

    public static readonly PropType Pot = new("cooking_pot", "Pot on a tripod", Category.Household)
    {
        About = "Stands over a fire_pit; there is room for the fire between the legs. Pot and contents are nodes of their own.",
        Size = new(1.1f, 1.4f, 1.1f), Min = new(0.5f, 0.6f, 0.5f), Max = new(2.2f, 2.4f, 2.2f), Budget = 330, Eras = Eras, Aliases = ["tripod_pot"],
        Settings = [Setting.Choice("legs", "Tripod of", new("wood", "Poles", 0, 0.7f), new("iron", "Iron", 0.4f)), Setting.Choice("inside", "Inside", new("stew", "Stew"), new("water", "Water"), new("empty", "Nothing", 2)), Common.Wood],
        Make = m =>
        {
            bool iron = m.Choice("legs") == "iron";
            float thick = iron ? 0.013f : 0.026f, rx = m.W / 2 - thick - 0.004f, rz = m.D / 2 - thick - 0.004f, knot = m.H * (iron ? 0.965f : 0.90f), r = MathF.Min(MathF.Min(rx, rz) * 0.36f, m.H * 0.17f), low = m.H * 0.34f;
            var leg = iron ? m.Iron : m.Wood.Shade(0.86f);
            for (int i = 0; i < 3; i++)
            {
                // Squeezed into the corners of the place, so that they stand wide.
                float a = MathF.Tau * i / 3 + MathF.PI;
                Vector3 foot = new(MathF.Sin(a) * rx * 1.15f, 0, i == 0 ? -rz : rz * 0.92f), over = -foot * (iron ? 0 : 0.11f);
                foot.X = Math.Clamp(foot.X, -rx, rx);
                m.Always(() => m.Tube(leg, [foot + new Vector3(0, thick * 0.35f, 0), new(over.X, m.H - 0.012f, over.Z)], thick, 5, 0.8f, true));
                m.Bump(new Vector3(foot.X, 0, foot.Z) - new Vector3(0.05f, 0, 0.05f), new Vector3(foot.X, m.H * 0.5f, foot.Z) + new Vector3(0.05f, 0, 0.05f));
            }
            if (iron) m.At(0, m.H - 0.05f, 0, () => m.Lathe(m.Iron, [(0.030f, 0), (0.030f, 0.046f)], 6, top: true)); else m.At(0, knot, 0, () => m.Lathe(m.Rope, [(0.055f, -0.03f), (0.055f, 0.03f)], 6));
            float body = r * 1.65f, rim = low + body, bail = rim + r * 0.75f;
            m.Always(() => m.Chain(m.Iron, new(0, knot - 0.02f, 0), new(0, bail - 0.01f, 0), 0.026f));
            m.Loose("pot", new(0, bail, 0), () =>
            {
                m.Always(() => m.Lathe(m.Iron.Shade(1.1f), [(0, low), (r * 0.62f, low + body * 0.05f), (r, low + body * 0.42f), (r * 0.84f, low + body * 0.86f), (r * 0.95f, rim), (r * 0.80f, rim - 0.004f), (r * 0.80f, low + body * 0.68f)], 11, crease: 50));
                m.Always(() => m.Plate(m.Soot, r * 0.84f, low + body * 0.60f, 9));
                m.At(0, rim - r * 0.10f, 0, () => m.Bail(m.Iron, r * 0.90f, bail - rim + r * 0.10f, 0.008f));
            });
            string inside = m.Choice("inside");
            if (inside != "empty")
                m.Loose("contents", new(0, low + body * 0.80f, 0), () =>
                {
                    m.Always(() => m.Plate(inside == "stew" ? new(Bands.Clay, new(0.78f, 0.52f, 0.32f)) : Station.Liquid("water")!, r * 0.83f, low + body * 0.80f, 11));
                    var random = m.Random("stew");
                    if (inside == "stew" && m.Close) for (int i = 0; i < 4; i++) { float a = i * 1.7f + random.Next(), far = r * random.Between(0.2f, 0.55f); m.At(MathF.Sin(a) * far, low + body * 0.80f, MathF.Cos(a) * far, () => m.Lathe(new(Bands.Clay, i % 2 == 0 ? new(0.95f, 0.50f, 0.22f) : new(0.72f, 0.70f, 0.40f)), [(r * 0.12f, 0), (0, r * 0.08f)], 5, crease: 80)); }
                });
            m.Use("work", new(0, rim, rz), -Vector3.UnitZ);
            m.Bump(new(-r, low, -r), new(r, rim, r), true);
        },
    };

    public static readonly PropType Butcher = new("butcher_block", "Butcher's block", Category.Household)
    {
        About = "The rail above it has hooks. What hangs there is a node of its own.",
        Size = new(1.0f, 1.62f, 0.7f), Min = new(0.6f, 0.9f, 0.42f), Max = new(2.0f, 2.3f, 1.2f), Budget = 480, Eras = Eras, Settings = [Setting.Switch("meat", "Meat on the hooks", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, top = m.H * 0.525f, thick = m.H * 0.135f, leg = MathF.Min(0.11f, m.W * 0.13f), post = 0.055f, bz = -z + post, front = z, under = top - thick, back = -z + post * 2, lx = x - post - leg * 0.75f, rail = m.H - 0.04f;
            // End grain on top, held together by an iron band.
            m.Always(() => m.Block(m.Wood, new(-x + post, under, back), new(x - post, top, front - 0.006f), 0.016f, Edges.Top | Edges.AlongY, Faces.None, 1));
            float band = under + thick * 0.30f;
            Vector3 ax = new(x - post + 0.0035f, 0, 0);
            if (m.Level < 2) m.Block(m.Iron, new(-ax.X, band, back - 0.003f), new(ax.X, band + 0.028f, front - 0.002f), 0.016f, Edges.AlongY, Faces.Top | Faces.Bottom);
            foreach (float pz in (float[])[back + leg * 0.75f, front - leg * 0.75f]) Maker.Sides(s => m.Always(() => m.SquareLeg(new(s * lx, 0, pz), new(s * lx, under, pz), leg)));
            Maker.Sides(s =>
            {
                m.Always(() => m.Beam(m.Wood, new(s * (x - post / 2), 0, bz), new(s * (x - post / 2), rail + 0.02f, bz), Vector3.UnitZ, post * 0.96f, post * 0.96f, 0.007f, Edges.AlongX, Faces.Left));
                m.Block(m.Wood, new(s * lx - leg * 0.3f, under * 0.30f, back + leg), new(s * lx + leg * 0.3f, under * 0.30f + 0.06f, front - leg), 0, Edges.None, Faces.Front | Faces.Back, 2);
            });
            m.Always(() => m.Block(m.Wood, new(-x, rail - 0.03f, bz - post * 0.4f), new(x, m.H, bz + post * 0.4f), 0.007f, Edges.AlongX, Faces.None, 0));
            int hooks = Math.Clamp((int)(m.W / 0.24f), 3, 6);
            var random = m.Random("butcher");
            float room = (m.W - post * 4) / hooks, hz = bz + post * 0.4f;
            for (int i = 0; i < hooks; i++) { float hx = -x + post * 2 + room * (i + 0.5f); if (m.Close) m.Tube(m.Iron, [new(hx, rail, hz), new(hx, rail - 0.035f, hz + 0.006f), new(hx, rail - 0.075f, hz + 0.018f), new(hx, rail - 0.055f, hz + 0.042f)], 0.0045f, 3); }
            if (m.On("meat"))
                m.Loose("meat", new(0, rail, bz), () =>
                {
                    int bare = (int)(random.Next() * hooks), first = (int)(random.Next() * 3);
                    float length = MathF.Min((rail - top) * 0.60f, room * 2.0f);
                    for (int i = 0; i < hooks; i++)
                    {
                        float size = random.Between(0.80f, 1), shade = random.Between(0.85f, 1.1f);
                        if (i != bare) m.At(-x + post * 2 + room * (i + 0.5f), rail - 0.060f, hz + 0.024f, () => Station.Hanging(m, (i + first) % 3 == 1 ? "sausages" : "ham", length * size, shade));
                    }
                });
            // The cleaver stands in the wood where the last cut was made.
            float cx = x * 0.52f, big = MathF.Min(0.32f, m.W * 0.32f);
            m.Loose("cleaver", new(cx, top, z * 0.3f), () => m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2 - 0.30f) * Geo.Place(cx - big * 0.55f, top + big * 0.44f, z * 0.25f, 0.5f + random.Around(0.3f)), () => Station.Knife(m, big, true)));
            m.Holds(new(-x * 0.22f, top, (back + front) / 2 + 0.03f), m.W * 0.58f, (front - back) * 0.80f, 0.3f);
            m.Use("work", new(0, top, z), -Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, top, z)); m.Bump(new(-x, top, -z), new(x, m.H, -z + post * 2));
        },
    };

    public static readonly PropType Smoker = new("smoking_rack", "Smoking rack", Category.Yard)
    {
        About = "Embers under hanging food, with a small roof that keeps the smoke in. The food is a node of its own.",
        Size = new(1.4f, 1.9f, 1.0f), Min = new(0.8f, 1.1f, 0.6f), Max = new(2.8f, 2.8f, 2.0f), Budget = 680, Eras = Eras, Aliases = ["smoker"],
        Settings = [Setting.Choice("food", "Hanging there", new("fish", "Fish"), new("ham", "Meat"), new("sausages", "Sausages"), new("nothing", "Nothing", 2)), Setting.Switch("lit", "Burning", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, post = 0.055f, eave = m.H * 0.76f, px = x * 0.84f, pz = z * 0.74f, ridge = m.H - 0.02f, hang = eave * 0.94f;
            foreach (int s in (int[])[-1, 1])
            {
                Maker.Sides(t => { m.Always(() => m.Beam(m.Wood, new(s * px, 0, t * pz), new(s * px, eave + 0.03f, t * pz), Vector3.UnitZ, post, post, 0.007f, Edges.AlongX, Faces.Left | Faces.Right)); m.Bump(new(s * px - post, 0, t * pz - post), new(s * px + post, eave, t * pz + post)); });
                m.Beam(m.Wood, new(s * px, hang - 0.02f, -pz), new(s * px, hang - 0.02f, pz), Vector3.UnitY, post * 0.7f, post * 0.7f);
            }
            // The roof, two sheets of boards.
            Vector3 top = new(0, ridge, 0), side = new(0, eave - 0.03f, z - 0.012f);
            Maker.Sides(s =>
            {
                Vector3 low = side with { Z = s * side.Z }, up = Vector3.Normalize(new(0, side.Z, s * (ridge - side.Y)));
                for (int i = 0; i < 2; i++)
                {
                    int k = i;
                    Vector3 a = Vector3.Lerp(low, top, k * 0.5f) + up * 0.012f * k, b = Vector3.Lerp(low, top, MathF.Min(1, (k + 1.12f) * 0.5f)) + up * 0.012f * k, mid = (a + b) / 2;
                    m.Always(() => m.Beam(m.Boards.Shade(0.9f + 0.1f * k), mid with { X = -x }, mid with { X = x }, up, Vector3.Distance(a, b), 0.016f, 0, Edges.None));
                }
            });
            int poles = m.D > 0.75f ? 2 : 1;
            string food = m.Choice("food");
            var random = m.Random("smoke");
            for (int p = 0; p < poles; p++) { float at = poles == 1 ? 0 : (p * 2 - 1) * pz * 0.45f; m.Always(() => m.Tube(m.Wood, [new(-px - 0.04f, hang + 0.012f, at), new(px + 0.04f, hang + 0.012f, at)], 0.014f, 4, ends: true)); }
            if (food != "nothing")
                m.Loose("food", new(0, hang, 0), () =>
                {
                    float length = m.H * (food == "fish" ? 0.23f : 0.19f), gap = length * (food == "fish" ? 0.46f : 0.62f);
                    int count = Math.Clamp((int)(px * 1.8f / gap), 3, 5);
                    for (int p = 0; p < poles; p++)
                        for (int i = 0; i < count; i++)
                        {
                            float at = poles == 1 ? 0 : (p * 2 - 1) * pz * 0.45f, fx = ((i + 0.5f) / count - 0.5f) * px * 1.8f + random.Around(0.02f), size = random.Between(0.82f, 1.05f), shade = random.Between(0.75f, 1), turn = random.Around(0.6f);
                            if (m.Level == 2 && i % 2 == 1) continue;
                            m.At(Geo.Place(fx, hang, at, turn), () => Station.Hanging(m, food, length * size, shade));
                        }
                });
            float r = MathF.Min(x, z) * 0.52f;
            m.Always(() => m.Lathe(m.Stone, [(r * 1.18f, 0), (r * 1.10f, 0.09f), (r * 0.86f, 0.10f), (r * 0.80f, 0.03f)], 9, crease: 40));
            m.Always(() => m.Plate(m.Soot, r * 0.86f, 0.028f, 9));
            m.Coals(new(0, 0.03f, 0), r * 0.82f, 0.05f, m.On("lit") ? 1 : 0, 2.5f);
            m.Use("work", new(0, hang, z), -Vector3.UnitZ);
            m.Bump(new(-x, eave, -z), new(x, m.H, z)); m.Bump(new(-r, 0, -r), new(r, 0.12f, r), true);
        },
    };

    public static readonly PropType Quern = new("quern", "Quern", Category.Household)
    {
        About = "A mill for one hand. The upper stone turns around its centre.",
        Mounts = [Mount.Floor, Mount.Surface], Size = new(0.62f, 0.44f, 0.62f), Min = new(0.28f, 0.2f, 0.28f), Max = new(1.3f, 0.9f, 1.3f), Budget = 270, Eras = Eras, Aliases = ["hand_mill"],
        Settings = [Setting.Switch("flour", "Grain and flour", true), Common.Wood],
        Make = m =>
        {
            float place = MathF.Min(m.W, m.D) / 2, tray = place * 0.98f, r = place * 0.72f, foot = m.H * 0.10f, low = m.H * 0.36f, seam = low + m.H * 0.012f, high = m.H * 0.62f, hole = r * 0.20f;
            var stone = m.Stone.Shade(1.05f);
            // A round tray catches the flour.
            m.Always(() => m.Lathe(m.Boards, [(tray, 0), (tray, foot * 1.7f), (tray * 0.93f, foot * 1.7f), (tray * 0.92f, foot)], 12, true, 40));
            m.Always(() => m.Plate(m.Wood.Shade(0.9f), tray * 0.95f, foot, 12));
            m.Always(() => m.Lathe(stone.Shade(0.85f), [(r * 1.03f, foot), (r * 1.03f, low * 0.96f), (r * 0.98f, low), (0, seam - 0.001f)], 12, crease: 40));
            m.Hinged("stone", new(0, seam, 0), Vector3.UnitY, 360, 0, () =>
            {
                m.Always(() => m.Lathe(stone, [(0, seam), (r, seam + 0.002f), (r, high * 0.94f), (r * 0.90f, high), (hole * 1.5f, high), (hole, high * 0.93f)], 12, crease: 40));
                m.Plate(m.On("flour") ? new(Bands.Burlap, new(1, 0.86f, 0.58f)) : m.Soot, hole * 1.15f, high * 0.945f, 7);
                m.At(r * 0.76f, high - 0.01f, 0, () => m.Always(() => m.Lathe(m.Wood.Shade(1.1f), [(r * 0.055f, 0), (r * 0.075f, (m.H - high) * 0.55f), (r * 0.06f, m.H - high + 0.01f)], 6, true, 70, top: true)));
            });
            if (m.On("flour")) m.Plate(new(Bands.Plaster, Vector3.One), tray * 0.92f, foot * 1.3f, 12);
            m.Use("work", new(0, high, m.D / 2), -Vector3.UnitZ);
            m.Bump(new(-tray, 0, -tray), new(tray, high, tray), true);
        },
    };

    public static readonly PropType Churn = new("butter_churn", "Butter churn", Category.Household)
    {
        About = "The plunger slides up and down.",
        Size = new(0.36f, 1.05f, 0.36f), Min = new(0.18f, 0.5f, 0.18f), Max = new(0.8f, 1.7f, 0.8f), Budget = 215, Eras = Eras, Settings = [Common.Wood],
        Make = m =>
        {
            float r = MathF.Min(m.W, m.D) / 2 - 0.008f, h = m.H * 0.62f, neck = r * 0.68f;
            m.Always(() => m.Lathe(m.Boards, [(r, 0), (neck, h), (neck * 0.84f, h), (neck * 0.86f, h * 0.94f)], 10, true, 50));
            foreach (float t in (float[])[0.08f, 0.45f, 0.84f]) m.Lathe(m.Iron, [(Geo.Lerp(r, neck, t) + 0.006f, h * t), (Geo.Lerp(r, neck, t + 0.06f) + 0.006f, h * (t + 0.06f))], 10);
            m.Always(() => m.Lathe(m.Wood.Shade(0.86f), [(neck * 0.86f, h * 0.95f), (neck * 0.82f, h * 1.015f), (neck * 0.25f, h * 1.03f), (neck * 0.22f, h * 1.10f), (0, h * 1.10f)], 9, crease: 40));
            m.Sliding("plunger", new(0, h * 1.10f, 0), -Vector3.UnitY, m.H * 0.22f, 0, () =>
            {
                m.Always(() => m.Lathe(m.Wood.Shade(1.15f), [(0.013f, h * 1.08f), (0.013f, m.H * 0.97f), (0.019f, m.H * 0.98f), (0.012f, m.H)], 6, true, 70, top: true));
            });
            m.Use("work", new(0, m.H * 0.9f, m.D / 2), -Vector3.UnitZ);
            m.Bump(new(-r, 0, -r), new(r, h, r), true);
        },
    };

    public static readonly PropType Brewing = new("brewing_tub", "Brewing tub", Category.Household)
    {
        About = "On legs, with a tap to draw the ale and a paddle to stir it. The ale is a node of its own.",
        Size = new(1.1f, 1.5f, 1.1f), Min = new(0.5f, 0.7f, 0.5f), Max = new(2.2f, 2.4f, 2.2f), Budget = 380, Eras = Eras, Aliases = ["mash_tun"],
        Settings = [Setting.Choice("inside", "Inside", new("ale", "Ale"), new("mash", "Mash"), new("empty", "Nothing", 2)), Common.Wood],
        Make = m =>
        {
            float r = MathF.Min(m.W, m.D) / 2 - 0.07f, low = m.H * 0.22f, rim = m.H * 0.76f, foot = r * 0.90f;
            for (int i = 0; i < 4; i++) { float a = MathF.PI * (0.25f + i * 0.5f), px = MathF.Sin(a) * foot * 0.80f, pz = MathF.Cos(a) * foot * 0.80f; m.Always(() => m.SquareLeg(new(px, 0, pz), new(px, low, pz), 0.085f)); }
            Maker.Sides(s => m.Block(m.Wood, new(-foot * 0.86f, low - 0.08f, s * foot * 0.57f - 0.04f), new(foot * 0.86f, low, s * foot * 0.57f + 0.04f), 0.006f, Edges.AlongX, Faces.None, 0));
            var wide = Station.Staved(m, foot, r, low, rim - low, 0.030f);
            string inside = m.Choice("inside");
            float level = Geo.Lerp(low, rim, inside == "empty" ? 0.12f : 0.80f);
            if (inside == "empty") m.Always(() => m.Plate(m.Boards.Shade(0.6f), wide(level) + 0.005f, level, 13));
            else
                m.Loose("contents", new(0, level, 0), () =>
                {
                    m.Always(() => m.Plate(inside == "ale" ? Station.Liquid("ale")! : new(Bands.Burlap, new(0.80f, 0.62f, 0.36f)), wide(level) + 0.005f, level, 13));
                    // Foam in patches.
                    var random = m.Random("foam");
                    if (inside == "ale") for (int i = 0; i < 6; i++) { float a = i * 1.05f + random.Next() * 0.6f, size = r * random.Between(0.13f, 0.24f), far = r * random.Between(0.45f, 0.62f); m.At(MathF.Sin(a) * far, level, MathF.Cos(a) * far, () => m.Lathe(new(Bands.Plaster, new(1, 0.96f, 0.86f)), [(size, 0), (size * 0.7f, size * 0.12f), (0, size * 0.18f)], 7, crease: 90, heap: true)); }
                });
            // The tap in front.
            float ty = low + (rim - low) * 0.12f, tz = Geo.Lerp(foot, r, 0.12f);
            m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(0, ty, tz - 0.01f), () => m.Lathe(m.Wood.Shade(0.8f), [(0.026f, 0), (0.018f, 0.074f)], 6, top: true));
            m.Block(m.Wood.Shade(0.8f), new(-0.009f, ty, tz + 0.030f), new(0.009f, ty + 0.055f, tz + 0.048f), 0, Edges.None, Faces.Bottom, 1);
            // The paddle leans on the rim.
            Vector3 dip = new(-r * 0.25f, level - (inside == "empty" ? 0 : 0.03f), 0), end = new(r * 0.80f, m.H - 0.012f, -r * 0.15f), way = Vector3.Normalize(end - dip);
            if (inside == "empty") dip.Y += 0.02f;
            m.Loose("paddle", dip, () => { m.Always(() => m.Beam(m.Wood.Shade(1.1f), dip, end, Vector3.UnitZ, 0.034f, 0.028f)); m.Beam(m.Wood.Shade(1.1f), dip, dip + way * (rim - low) * 0.34f, Vector3.UnitZ, 0.020f, r * 0.24f); });
            m.Use("work", new(0, rim, m.D / 2), -Vector3.UnitZ);
            m.Bump(new(-r, 0, -r), new(r, rim, r), true);
        },
    };

    public static readonly PropType Cheese = new("cheese_press", "Cheese press", Category.Household)
    {
        About = "The screw with its plate slides down on the mould. The mould with the cheese can be taken out.",
        Size = new(0.62f, 1.15f, 0.46f), Min = new(0.3f, 0.55f, 0.24f), Max = new(1.2f, 1.9f, 1.0f), Budget = 340, Eras = Eras, Settings = [Setting.Switch("cheese", "Cheese in it", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, post = m.W * 0.13f, bed = m.H * 0.44f, thick = m.H * 0.055f, beam = m.H * 0.78f, tall = m.H * 0.10f, px = x - post * 0.8f, r = MathF.Min(px - post * 0.7f, z * 0.84f);
            Maker.Sides(s =>
            {
                m.Always(() => m.Beam(m.Wood, new(s * px, 0.03f, 0), new(s * px, beam + tall + 0.02f, 0), Vector3.UnitZ, post, post * 0.8f, 0.007f, Edges.AlongX, Faces.Left));
                m.Always(() => m.Block(m.Wood, new(s * px - post * 0.62f, 0, -z), new(s * px + post * 0.62f, 0.06f, z), 0.008f, Edges.Top, Faces.Bottom, 2));
            });
            m.Always(() => m.Block(m.Wood, new(-px, beam, -post * 0.75f), new(px, beam + tall, post * 0.75f), 0.010f, Edges.AlongX, Faces.Left | Faces.Right, 0));
            m.Always(() => m.Block(m.Wood, new(-x, bed - thick, -z * 0.92f), new(x, bed, z * 0.92f), 0.008f, Edges.Top | Edges.AlongY, Faces.None, 0));
            float mould = m.H * 0.14f;
            if (m.On("cheese"))
                m.Loose("mould", new(0, bed, 0), () =>
                {
                    m.Always(() => m.Lathe(m.Boards, [(r * 0.86f, bed), (r * 0.86f, bed + mould * 0.72f), (r * 0.78f, bed + mould * 0.72f)], 10, true, 40));
                    m.Lathe(m.Rope, [(r * 0.88f, bed + mould * 0.28f), (r * 0.88f, bed + mould * 0.40f)], 10);
                    m.Always(() => m.Lathe(new(Bands.Wax, new(1, 0.86f, 0.48f)), [(r * 0.78f, bed + mould * 0.60f), (r * 0.76f, bed + mould), (0, bed + mould)], 10, crease: 40));
                });
            float plate = bed + (m.On("cheese") ? mould : m.H * 0.18f);
            m.Sliding("press", new(0, plate, 0), -Vector3.UnitY, m.On("cheese") ? mould * 0.3f : m.H * 0.17f, 0, () =>
            {
                m.Always(() => m.Lathe(m.Wood.Shade(0.85f), [(0, plate), (r * 0.74f, plate), (r * 0.74f, plate + m.H * 0.035f), (r * 0.22f, plate + m.H * 0.045f)], 10, crease: 40));
                m.Always(() => m.Lathe(m.Wood.Shade(1.05f), [(r * 0.16f, plate + m.H * 0.03f), (r * 0.16f, m.H * 0.94f), (r * 0.24f, m.H * 0.945f), (r * 0.24f, m.H)], 8, true, 40, top: true));
                m.Always(() => m.Tube(m.Wood.Shade(1.1f), [new(-px * 0.86f, m.H * 0.968f, 0), new(px * 0.86f, m.H * 0.968f, 0)], m.H * 0.014f, 5, ends: true));
            });
            m.Use("work", new(0, bed, z), -Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, bed, z)); m.Bump(new(-x, bed, -post), new(x, m.H, post));
        },
    };
}
