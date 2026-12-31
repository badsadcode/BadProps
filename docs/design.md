# How BadProps is put together

BadProps makes the things that stand around in a game: furniture, tools, containers, lamps. For any era. This note says what it covers, how a type is made, and what it leaves to others.

## Rules that decide

1. **Few triangles first.** Every type has a budget and a test holds it to that. The shape carries the silhouette; grain, joints, nails and dents are in the texture and the normal map; corners are darkened in the vertex colours.
2. **One material.** Everything made by hand (medieval, fantasy) is on one texture page, everything from a factory of today on another, and everything from space (sci-fi) on a third. A room full of props can be one material. The exception is wire mesh: a second material with the same textures cuts out its holes.
3. **The same recipe gives the same bytes.**
4. **A type is cheap to add.** One object, no other file changes except its line in the catalogue.

## Eras and categories

- Eras: medieval, fantasy, sci-fi, modern. A type lists the eras it can be made for. An era is an input like the others: `bottle` is glass in the Middle Ages and glows in a fantasy world.
- Categories: furniture, storage, household, lighting, fire, workshop, tools, harbour, yard, camp, mining, magic, worship, cargo, street, military. They only sort the lists.

## How a type is made

A `PropType` is data plus one function:

```csharp
public static readonly PropType Stool = new("stool", "Stool", Category.Furniture)
{
    Size = new(0.36f, 0.45f, 0.36f), Min = new(0.2f, 0.2f, 0.2f), Max = new(0.6f, 0.8f, 0.6f), Budget = 190,
    Settings = [Setting.Choice("style", "Style", new("round", "Round, three legs", 0, 0.7f), new("four", "Round, four legs", 0.3f)), Common.Wood],
    Make = m =>
    {
        float r = MathF.Min(m.W, m.D) / 2;
        m.Lathe(m.Wood, [(r * 0.9f, m.H - 0.04f), (r, m.H - 0.02f), (r, m.H)], 12, top: true);
        m.SquareLeg(foot, top, 0.04f); // and so on
        m.Use("sit", new(0, m.H, 0), Vector3.UnitZ);
    },
};
```

- `Settings` are all there is to the parameter panel, the command line options and the tags of a slot. Nothing else has to be written for them.
- A **village** (`VillageStyle.cs`) only gives colours: wood, stone and cloth. `Maker.Materials.cs` uses them where the wood and cloth are left on *auto*.
- An option may say for which **wealth** it is usual (`0, 0.7f`). Left on *auto*, the seed picks among the options that suit.
- **Wealth**, **wear**, **era**, **seed** and the **size** are the same for all types. Wealth also chooses wood and metal; wear bleaches, dirties and loosens boards.
- `Maker` has three layers: shapes (`Block`, `Lathe`, `Tube`, `Sheet`, `Face`...), materials (`Wood`, `Boards`, `Metal`, `Cloth`...), and parts (`TurnedLeg`, `Panelled`, `Candle`, `Fire`, `Arch`...). A part that a second type needs moves from the type into `Maker.Parts.cs`.

## Levels of detail

The function runs once per level. The shapes themselves drop what cannot be seen: chamfers, sides of round things, parts below a share of the prop's size. A definition says `if (m.Close)` only for things it wants gone early. The last level is one mesh.

`Until` in the JSON is the distance up to which a level is meant: 6, 20 and 130 times the diagonal of the prop.

**Detail** is a wish in the recipe. *Lean*, the usual one, has chamfers only on pieces large enough to show them and draws boards in the texture. *Rich* models every board, edge and chain link, for two to three times the triangles. The two further levels are the same for both.

## The texture

The page is a trim sheet: every material is a strip that repeats sideways. That gives any length of beam sharp grain without a texture of its own. A single export carries only the strips it uses; a set carries the union; `--shared` writes the whole page once beside the models.

The page for hand-made things is full: all of its 2048 rows are taken. Hay got its rows from rubble and tiles, which moved the bands after them: models exported with `--shared` before that need their page exported again. The next material needs a smaller one elsewhere too, or a second page.

The page for factory-made things has 1984 rows taken of 2048, so it is as good as full. New bands go to its end, so that older exports keep fitting. What comes next has to make do with the materials that are there, or gets a second page.

The page for sci-fi has 1824 of 2048 rows taken, because every band there has a gutter of 16 rows on both sides that repeats its edge. Without one, small versions of a texture mix neighbours, which shows as coloured specks from afar. The two older pages have only the three rows inside each band. What glows comes first, away from the pale plates; new bands go to the end. It shares plain materials such as plastic, glass and screens with the one for today, and has its own armour plate, tread plate and warning stripes, all of which take a tint.

Glass is dark and shiny, not see-through. That keeps one opaque material, and nothing has to be sorted.

## What is left to others

| Generator | Its business | Where the line is |
|---|---|---|
| BadVillages | Buildings with doors, windows, stairs, fences | It leaves places, BadProps fills them ([prop-types.md](prop-types.md)) |
| BadShipyard | Ships and what is bolted to them: helm, cannon, anchor gear | A barrel or a lantern on deck may come from here |
| BadVeggies | Plants, crops, fruit | Pots, sacks and crates are here, what grows is not. Loaves and stew are decoration on a table |
| NoorArmory | Weapons | Racks to put them on are here, and axes and hammers that are for work |
| AvatarLab | Clothes, and things held in the hand during an animation | Tools and buckets that lie, lean or hang are here. They say where a hand holds them, so a game may pick them up |

Nothing is imported from any of them. Files are the only contact.
