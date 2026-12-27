# Prop types and the format around them

This is the list that BadProps, BadVillages and BadShipyard share. A generator that leaves room for a prop uses a `type` from here.
When a name is missing, add it to the table at the end first, then use it.

## A place for a prop

A glTF node with this in its extras is a place that a prop can fill. BadVillages describes what it writes in its own `docs/props.md`, BadShipyard in `docs/format.md` under "Loose objects"; this is the same format.

```json
"prop": {
  "type": "fireplace",
  "size": [1.1, 2.475, 1.04],
  "mount": "floor",
  "tags": ["stone", "plaster", "medieval"],
  "seed": 1927869470,
  "connect": [{ "kind": "chimney", "at": [0, 2.475, -0.05], "size": [0.72, 0.72] }]
}
```

| Field | Meaning |
|---|---|
| `type` | One of the names below, in snake_case. The only field that must be there. |
| `size` | Width, height and depth in metres it may fill, along the node's own X, Y and Z. |
| `mount` | `floor`, `surface` (on a table or shelf), `wall` or `ceiling`. |
| `tags` | Words. BadProps understands the ones below and ignores the rest. |
| `seed` | A whole number. The same number gives the same prop. |
| `connect` | For fires: where the house's chimney begins. The prop ends exactly there. Without it, as on ships, the prop has its own end. |
| `on` | For `surface`: the name of what it stands on, such as `prop_crate_2` or `table`. Optional. |
| `parts` | Names of separate moving nodes that belong to the piece that is there now, such as `chest_lid`. Optional. Whoever swaps the piece has to take these away with it. |

BadProps needs neither `on` nor `parts` to make a prop: `slot` accepts them and leaves them alone, like every other field it does not know. An entry from the `props` list of a ship's JSON can therefore be given to it as it is. Its own lids and doors are nodes below the prop, so it writes no `parts`.

The origin is in the middle of the base for `floor` and `surface`, and at the point of contact for `wall` and `ceiling`.
A wall prop reaches from `-height/2` to `+height/2` and from the wall towards +Z; a ceiling prop hangs down from 0.
The front is +Z, up is +Y. Nodes have a position and a turn, never a scale.

**Tags that change something:** `poor`, `common`, `rich`, `noble` (wealth); `new`, `old`, `worn`, `ruined` (wear); `rustic`, `stylized` (look); `medieval`, `fantasy`, `scifi`, `modern` (era, if the type has it);
the name of a village (its colours, see below);
and every option of the type's settings, such as `oak`, `iron`, `arch` or `plaster`. `badprops describe <type>` lists them.

**Villages:** `alpine`, `cabins`, `english`, `highland`, `japanese`, `medieval`, `mediterranean`, `mudhuts`, `nordic`, `oasis`, `savanna`, `slavic`, `stonehuts`, `vietnamese`, `viking`, `vikingturf`, `wildwest`. These are the styles of BadVillages.
Some tags lead to another type: `bed` tagged `futon`, `low` or `box_bed` becomes a `futon`, `low_bed` or `box_bed`, `tome` tagged `open` an `open_tome`, `table_set` tagged `low` a `low_table`, `stove` tagged `low` a `low_stove`, `mine_support` tagged `junction` or `collapsed` a `mine_junction` or `mine_collapse`, and `mine_rails` tagged `curve`, `switch` or `end` a `mine_rails_curve`, `mine_rails_switch` or `mine_rails_end`. The first such tag counts.

A village decides the colour of the wood, the stone and the cloth, not the shape. A wood or cloth that is named in the tags comes first. `medieval` is an era and a village at once.

Fill one from the command line:

```
badprops slot place.json --out props
```

`place.json` holds the object above. The JSON itself can stand there too, or come through the input with `-`, but Windows PowerShell and some programs lose the quotes on the way, so a file is the safe way. Without JSON it is

```
badprops make chest --size 1,0.535,0.56 --mount floor --tags rich --seed 7 --out props
```

A place that is smaller than the smallest size of a type gets that size, shrunk as a whole. A place larger than the largest size is not filled completely. Both are said in a message.

## What an exported prop says

The root node of a prop has the same `prop` object, so an export can be replaced in turn. It adds:

| Field | Meaning |
|---|---|
| `use` | Where something is done, in the prop's own space: `kind` is `sit`, `sleep`, `open`, `fire`, `light`, `work`, `track`, `grip` or `support`, with `at` and mostly `facing`. |
| `up` | In a `use` of kind `grip` or `support`: along the handle, towards the head of the tool. **New here.** See "Tools" below. |
| `color`, `range` | In a `use` of kind `fire` or `light`: linear RGB and metres for a game's light. A cold hearth has range 0. **New here**; BadVillages does not write them. |
| `holds` | Flat places where something smaller can stand: `at`, `size` [width, depth] and how much height is `clear`. **New here.** |

Moving parts are nodes with their origin on the hinge. They have `moves` in their own extras:

```json
"moves": { "kind": "turn", "axis": [-1, 0, 0], "max": 105, "rest": 0 }
```

`turn` is in degrees around `axis`, `slide` in metres along it. `rest` is how far it is open in the file. Flames, kettles and crystals are nodes without `moves`, so that a game can hide or swap them.

## Tools

A hand tool can be put in three ways, and its place decides which:

- **Lying**, on `floor` or `surface`: the handle runs along X with the head on the right.
- **Leaning**, on `floor` or `surface` in a place that is taller than wide: against whatever is behind it, at -Z. Axes and shovels stand on their heads, the rest has them up.
- **Hanging**, on `wall`.

To put one into a hand, take the `use` of kind `grip`: `at` is the middle of the grip, `up` runs along the handle to the head and `facing` is the working side, such as the edge of an axe. Moved and turned so that `at` is the origin, `up` is +Y and `facing` is +Z, it is held upright. `support` is the place of the second hand, if it takes two.

## Mines

Only mines get timber, natural caves do not. BadProps makes the pieces; where they stand is up to the generator of the mine.

**Supports.** A `mine_support` is exactly as wide and as high as its place, from 1.2 x 1.4 m to 5 x 4.5 m, so give it the width and height of the gallery. Its depth is along the gallery, with the timber in the middle.
Without planks 0.3 m of depth is enough. Tagged `roof`, `walls` or `lined` it has planks as long as the place is deep, up to 4 m, and the next one can follow without a gap.
Other tags: `logs` or `hewn`, and `plain`, `braced` or `cracked`. The timber takes about 0.2 m on each side and 0.2 m from above, and the braces a little more in the upper corners.
Tagged `junction`, it stands where galleries meet: `corner` is open to +Z and +X, `branch` to -X too, `crossing` to all sides.

**Rails.** All of them have a gauge of 0.6 m between the middles of the rails, and their upper side is 0.12 m above the floor if the place is 0.12 m high. The gauge is a setting; keep it the same for all pieces and carts.
Track ends at the edge of its place with a `use` of kind `track`: `at` is the middle of the track on top of the rails, `facing` points to where the next piece goes on. Two pieces fit if these points meet and look at each other.

| Type | Where the track ends, seen from the middle of its place |
|---|---|
| `mine_rails` | In the middle of the front and of the back |
| `mine_rails_curve` | At the front, 0.5 m from the left side, and on the right side, 0.5 m from the back. Tagged `left` the other way round |
| `mine_rails_switch` | As the curve, and straight on at the back |
| `mine_rails_end` | At the front only |

A straight piece is at most 4 m long. Curves turn by a quarter; for other turns lay short straight pieces.

**Carts.** The origin of a `mine_cart` belongs on top of the rails, not on the floor. `wheels_front` and `wheels_back` turn. Tagged `tipped` it lies on the floor and wants a place about 1.7 m wide.

**Shafts.** A `mine_windlass` stands over a hole that the mine has to have; between its beams it is open. For ladders use `ladder`: in a place only 0.1 m deep it is upright. Its largest height is 6 m.

**Ore** is `copper`, `tin`, `iron`, `silver`, `gold`, `coal` or `rock`, in an `ore_heap`, an `ore_crate` (tagged `crate`, `basket` or `tub`) and a `mine_cart`.

Older types that fit too: `lantern` (hanging or on the wall), `candle`, `barrel` tagged `water`, `bucket`, `wheelbarrow`, `pickaxe`, `shovel`, `sledgehammer`, `chisel`, `rope_coil`, `timber_stack`, and `tool_set` tagged `miner`.

## Woods

Most wooden things take one of the woods `weathered`, `pine`, `oak`, `walnut` and `ebony`, which are tints on one texture. A tint can only darken, so birch or spruce are not possible that way.

For games with many kinds of wood there is `raw`: no tint, only shade and small differences between boards. The game gives it its colour. In the shared texture (`--shared`) of the medieval and fantasy eras **bare wood is everything with V below 0.25**, and nothing else is there, so iron, cloth and dishes keep their colours. No second model and no second texture is needed.
[godot/raw_wood.gdshader](../godot/raw_wood.gdshader) does it with two colours for each wood, one for the board and one for the grain. Use `--wear 0` too, because worn wood is greyed.

## Rustic

`--look rustic` makes any prop as if it had seen a hard life: boards of uneven width and length, chipped edges, splits, pegs and nails, a patched board, legs out of true, rust on the iron. `neat` is the usual look. A slot asks for it with the tag `rustic`.
It can take the place of the neat one: the same recipe gives the same size, origin, node names, pivots, movements and places to use. Corners only move inwards, by a few millimetres, and board ends by up to 14 mm. Close by, tops and lids of several pieces cost some triangles more; the far levels cost the same.
`--wear` still counts, but starts from the middle: a rustic prop with `--wear 0` is not new.

With `--shared` it has textures of its own, `badprops_rustic_crafted_*.png` (`badprops_rustic_factory_*.png` for the modern eras). They have the layout of the neat ones, so everything said about bare wood holds, and a game needs one more material for each look. Stone, clay, glass, wax and hay are the same in both.
Dark wear, like cracks, stains, dents and gaps, is in the colour and shows through any two colours a game paints the wood with. How grey the wood has gone is in the **red** channel of the surface texture, which glTF leaves free: 1 is fresh, 0 is all grey. In the neat textures red is 1 everywhere, so one shader does for both. [godot/raw_wood.gdshader](../godot/raw_wood.gdshader) shows how.
A set is either neat or not, because it has one texture. Rustic and stylized props can be in one set.

## Stylized

`--look stylized` is for games where nothing should look drawn with a ruler: boards are bowed and sag, legs are thick and bent, edges are broad, pots and bottles are not quite round, and the whole prop leans a little. The tag is `stylized`. Another `--seed` bends it in another way.
It is worn like the rustic one and has the same textures, `badprops_rustic_*.png`, so a game needs one material for both.
A prop is bent as a whole, so parts that touch go on touching, and it stays inside the box of the neat one. Node names and movements are the same. **Not the same:** pivots and the places in `use` and `holds` move along with the shape, by up to 8 cm on workstations and more on very large props. A game has to read them from the file it loads. A table top is about 3 cm lower in the middle; `holds` has the height there.
Close by it has up to twice the triangles that a neat one may have; the far levels cost the same.
These come out rustic but straight, because they have to fit: rails and mine supports, whatever has a chimney given in its place, and the modern and sci-fi eras.

## Woodwork

A `saw_bench` holds a log along X. In a place 0.84 m high it lies at 0.74 m, and 0.1 m of the stops stands above that. At 1.62 m width the trestles are at x = -0.7 and +0.7. The room between them is open.
A `whipsaw` hangs upright on a `wall`, wide end up, with its teeth towards -X and its grips along Z.
A `plank` has exactly the size of its place and twelve triangles; another seed gives another part of the grain.
`--middle` puts the origin of an export into its middle, for things that a game turns or stacks. It moves the root node, and what `prop` says is still in the space of that node.
A `cupboard` tagged `open` has shelves and no doors.

## Workstations

`examples/stations.ps1` (with `-Look rustic` or `-Look stylized` for old ones) makes twenty of them, in raw wood and with the shared texture. Those where somebody works have a use `work` that says where a person stands and which way they look. Flat free places for the thing being worked on are in `holds`.
What a game may want to hide, swap or colour is a node of its own: `pot`, `contents`, `meat`, `hide`, `cords`, `liquid`, `cloth`, `warp`, `food`, `clay`, `bait`. What moves has `moves` in its extras and is listed under `parts` in the .prop.json: vices, the stone of the quern, the potter's wheel, the plunger, the press, the beam of the scales. The potter's `clay` turns around the same axle as the `wheel`.
From afar (level 2) everything is one mesh again. A game that needs an empty frame at that distance exports a second one with `--hide empty`; the same goes for `--inside empty`, `--liquid empty`, `--food nothing` and `--clay nothing`.

## Types that exist

<!-- types: written by 'badprops docs' -->

### Furniture

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `table` |  | medieval | floor | 1.5 x 0.76 x 0.8 | 0.5 x 0.45 x 0.4 | 3.2 x 0.95 x 1.4 | 520 |
| `table_set` | `long_table_set` | medieval | floor | 1.6 x 0.96 x 1.72 | 0.9 x 0.7 x 1.2 | 4 x 1.3 x 2.4 | 1500 |
| `chair` |  | medieval | floor | 0.48 x 0.98 x 0.5 | 0.34 x 0.7 x 0.34 | 0.8 x 1.7 x 0.75 | 420 |
| `stool` |  | medieval | floor | 0.36 x 0.45 x 0.36 | 0.2 x 0.2 x 0.2 | 0.6 x 0.8 x 0.6 | 190 |
| `bench` | `pew` | medieval | floor | 1.5 x 0.45 x 0.34 | 0.6 x 0.3 x 0.22 | 3.2 x 1.2 x 0.7 | 130 |
| `throne` | `high_seat` | medieval | floor | 1 x 2.06 x 0.84 | 0.65 x 1.2 x 0.55 | 1.8 x 3.4 x 1.6 | 520 |
| `bar_counter` | `bar` | medieval | floor | 2.3 x 1.6 x 1.7 | 0.9 x 0.85 x 0.4 | 5 x 2.4 x 2.6 | 1320 |
| `bed` |  | medieval | floor | 1.1 x 0.95 x 2 | 0.6 x 0.45 x 1.2 | 2.2 x 2.4 x 2.5 | 450 |
| `bedding` |  | medieval | surface, floor | 0.9 x 0.18 x 1.9 | 0.4 x 0.08 x 0.9 | 2.2 x 0.45 x 2.4 | 170 |
| `box_bed` |  | medieval | floor | 2.12 x 1.95 x 1.04 | 1.4 x 1.3 x 0.65 | 2.8 x 2.6 x 1.6 | 420 |
| `futon` |  | medieval | floor | 1.1 x 0.26 x 2 | 0.6 x 0.12 x 1.2 | 2.2 x 0.6 x 2.5 | 260 |
| `low_bed` |  | medieval | floor | 1.1 x 0.55 x 2 | 0.6 x 0.28 x 1.2 | 2.4 x 0.9 x 2.6 | 420 |
| `cradle` |  | medieval | floor | 0.64 x 0.6 x 0.84 | 0.4 x 0.4 x 0.55 | 0.95 x 1.1 x 1.4 | 330 |
| `low_table` |  | medieval | floor | 1.6 x 0.55 x 1.6 | 0.9 x 0.3 x 0.9 | 3.2 x 0.9 x 2.6 | 1110 |
| `cushion` |  | medieval | floor, surface | 0.52 x 0.13 x 0.52 | 0.25 x 0.05 x 0.25 | 1 x 0.6 x 1 | 225 |
| `folding_screen` |  | medieval | floor | 1.6 x 1.6 x 0.34 | 0.7 x 0.7 x 0.14 | 3.6 x 2.3 x 0.9 | 680 |

### Storage

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `chest` |  | medieval | floor | 1 x 0.58 x 0.54 | 0.3 x 0.2 x 0.2 | 1.8 x 1 x 0.9 | 560 |
| `cupboard` | `dresser`, `wardrobe` | medieval | floor | 1.1 x 1.85 x 0.5 | 0.5 x 0.7 x 0.28 | 2.2 x 2.5 x 0.8 | 620 |
| `drawer_chest` | `tansu` | medieval | floor | 1.04 x 1.2 x 0.48 | 0.45 x 0.4 x 0.25 | 2.4 x 2.6 x 1 | 1260 |
| `shelf` |  | medieval | floor, wall | 1 x 1.8 x 0.36 | 0.4 x 0.25 x 0.14 | 2.4 x 2.4 x 0.7 | 1300 |
| `barrel` | `cask`, `keg` | medieval | floor | 0.62 x 0.86 x 0.62 | 0.2 x 0.25 x 0.2 | 1.4 x 1.8 x 1.4 | 360 |
| `crate` | `box` | medieval | floor | 0.62 x 0.46 x 0.46 | 0.25 x 0.18 x 0.2 | 1.6 x 1.6 x 1.4 | 260 |
| `sacks` | `sack` | medieval | floor | 1 x 0.75 x 0.7 | 0.25 x 0.25 x 0.25 | 2.4 x 1.4 x 1.8 | 700 |
| `barrel_stack` |  | medieval | floor | 1.9 x 1.2 x 0.95 | 0.7 x 0.4 x 0.4 | 4 x 2.6 x 2 | 860 |
| `crate_stack` |  | medieval | floor | 1.7 x 1.2 x 1.1 | 0.7 x 0.45 x 0.45 | 3.6 x 2.8 x 2.2 | 620 |
| `sack_stack` |  | medieval | floor | 1.66 x 0.82 x 1.04 | 0.6 x 0.2 x 0.4 | 3.2 x 1.6 x 2 | 760 |
| `clay_jars` | `jars` | medieval | floor, surface | 1.17 x 0.8 x 0.92 | 0.35 x 0.25 x 0.25 | 2.4 x 1.6 x 2 | 760 |
| `baskets` | `basket` | medieval | floor, surface | 0.9 x 0.6 x 0.68 | 0.22 x 0.14 x 0.22 | 2 x 1.2 x 1.6 | 1400 |
| `grain_bin` |  | medieval | floor | 1.4 x 0.88 x 0.8 | 0.5 x 0.4 x 0.35 | 2.8 x 1.5 x 1.6 | 170 |
| `supply_case` |  | scifi | floor | 1 x 0.5 x 0.55 | 0.35 x 0.2 x 0.25 | 2.4 x 1.4 x 1.4 | 300 |

### Household

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `bucket` | `pail` | medieval | floor, surface | 0.34 x 0.5 x 0.32 | 0.14 x 0.18 x 0.14 | 0.7 x 0.9 x 0.7 | 300 |
| `tub` | `washtub`, `wash_tub` | medieval | floor | 0.8 x 0.4 x 0.72 | 0.35 x 0.18 x 0.32 | 1.8 x 0.9 x 1.6 | 330 |
| `bottle` | `bottles` | medieval, fantasy | surface, floor | 0.1 x 0.27 x 0.1 | 0.04 x 0.08 x 0.04 | 0.8 x 0.6 x 0.5 | 620 |
| `jug` | `pitcher`, `jar`, `amphora` | medieval | surface, floor | 0.2 x 0.26 x 0.17 | 0.07 x 0.08 x 0.07 | 0.8 x 1.1 x 0.8 | 260 |
| `bowl` | `plate`, `dish` | medieval | surface, floor | 0.2 x 0.075 x 0.2 | 0.06 x 0.02 x 0.06 | 0.7 x 0.4 x 0.7 | 440 |
| `spinning_wheel` |  | medieval | floor | 0.9 x 0.94 x 0.5 | 0.5 x 0.55 x 0.28 | 1.6 x 1.6 x 0.9 | 760 |
| `floor_mat` | `rug`, `carpet` | medieval | floor | 1.64 x 0.1 x 0.5 | 0.4 x 0.02 x 0.3 | 4 x 0.3 x 3 | 130 |
| `book` |  | medieval | surface, floor | 0.21 x 0.05 x 0.15 | 0.08 x 0.015 x 0.06 | 0.8 x 0.2 x 0.6 | 110 |
| `chart` | `map` | medieval | surface | 0.63 x 0.012 x 0.44 | 0.2 x 0.006 x 0.15 | 1.6 x 0.08 x 1.2 | 90 |
| `kitchen_table` | `prep_table` | medieval, fantasy | floor | 1.5 x 0.96 x 0.7 | 0.8 x 0.55 x 0.42 | 3 x 1.3 x 1.3 | 440 |
| `cooking_pot` | `tripod_pot` | medieval, fantasy | floor | 1.1 x 1.4 x 1.1 | 0.5 x 0.6 x 0.5 | 2.2 x 2.4 x 2.2 | 330 |
| `butcher_block` |  | medieval, fantasy | floor | 1 x 1.62 x 0.7 | 0.6 x 0.9 x 0.42 | 2 x 2.3 x 1.2 | 480 |
| `quern` | `hand_mill` | medieval, fantasy | floor, surface | 0.62 x 0.44 x 0.62 | 0.28 x 0.2 x 0.28 | 1.3 x 0.9 x 1.3 | 270 |
| `butter_churn` |  | medieval, fantasy | floor | 0.36 x 1.05 x 0.36 | 0.18 x 0.5 x 0.18 | 0.8 x 1.7 x 0.8 | 215 |
| `brewing_tub` | `mash_tun` | medieval, fantasy | floor | 1.1 x 1.5 x 1.1 | 0.5 x 0.7 x 0.5 | 2.2 x 2.4 x 2.2 | 380 |
| `cheese_press` |  | medieval, fantasy | floor | 0.62 x 1.15 x 0.46 | 0.3 x 0.55 x 0.24 | 1.2 x 1.9 x 1 | 340 |
| `loom` |  | medieval, fantasy | floor | 1.5 x 1.8 x 0.7 | 0.8 x 1 x 0.36 | 2.8 x 2.6 x 1.2 | 280 |
| `tailor_table` |  | medieval, fantasy | floor | 1.8 x 0.92 x 0.9 | 0.9 x 0.55 x 0.45 | 3.4 x 1.3 x 1.6 | 470 |
| `trade_counter` | `shop_counter` | medieval, fantasy | floor | 1.7 x 1.32 x 0.65 | 0.9 x 0.8 x 0.4 | 3.4 x 1.9 x 1.2 | 700 |
| `scales` | `balance` | medieval, fantasy | surface, floor | 0.42 x 0.38 x 0.18 | 0.2 x 0.18 x 0.09 | 1 x 1 x 0.5 | 360 |

### Lighting

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `candle` | `candle_stand`, `candlestick` | medieval | surface, wall, floor | 0.12 x 0.2 x 0.12 | 0.05 x 0.08 x 0.05 | 0.7 x 2 x 0.7 | 560 |
| `lantern` |  | medieval | surface, ceiling, wall, floor | 0.18 x 0.36 x 0.18 | 0.09 x 0.16 x 0.09 | 0.6 x 2.5 x 0.7 | 300 |
| `torch` | `torch_holder` | medieval, fantasy | wall, floor | 0.16 x 0.75 x 0.3 | 0.08 x 0.35 x 0.08 | 0.5 x 2.6 x 0.6 | 210 |
| `crystal_lamp` |  | fantasy | surface, floor | 0.22 x 0.42 x 0.22 | 0.08 x 0.15 x 0.08 | 1.4 x 2.6 x 1.4 | 420 |
| `desk_lamp` |  | modern | surface | 0.24 x 0.44 x 0.34 | 0.12 x 0.2 x 0.18 | 0.5 x 0.9 x 0.8 | 420 |

### Fire

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `fireplace` | `hearth`, `wall_fireplace` | medieval | floor | 1.8 x 2.4 x 0.95 | 1 x 1.2 x 0.6 | 3.2 x 4.5 x 1.6 | 1150 |
| `stove` | `oven` | medieval | floor | 1.25 x 2.2 x 1.1 | 0.8 x 1.2 x 0.7 | 2.4 x 4.5 x 2.2 | 1150 |
| `low_stove` | `kamado` | medieval | floor | 1.4 x 0.95 x 0.8 | 0.55 x 0.5 x 0.5 | 2.6 x 4.5 x 1.6 | 1350 |
| `furnace` | `smelter`, `bloomery`, `kiln` | medieval | floor | 1.5 x 1.9 x 1.4 | 0.8 x 1 x 0.8 | 3 x 4 x 3 | 1050 |
| `forge` |  | medieval | floor | 1.3 x 2.8 x 1.05 | 0.9 x 1.8 x 0.7 | 2.4 x 5.5 x 1.8 | 520 |
| `fire_pit` | `campfire`, `firepit` | medieval | floor | 1.1 x 1.15 x 1.1 | 0.45 x 0.35 x 0.45 | 4.5 x 2.2 x 2 | 620 |

### Workshop

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `anvil` |  | medieval | floor | 0.84 x 0.87 x 0.52 | 0.4 x 0.45 x 0.26 | 1.3 x 1.2 x 0.9 | 230 |
| `bellows` |  | medieval | floor | 0.6 x 0.92 x 1.24 | 0.3 x 0.6 x 0.7 | 1.1 x 1.4 x 2.2 | 170 |
| `grindstone` |  | medieval | floor | 0.9 x 0.9 x 0.56 | 0.45 x 0.5 x 0.3 | 1.6 x 1.6 x 1 | 300 |
| `workbench` |  | medieval | floor | 1.6 x 0.95 x 0.7 | 0.8 x 0.6 x 0.4 | 3.2 x 1.3 x 1.2 | 250 |
| `saw_bench` |  | medieval | floor | 1.62 x 0.84 x 1.05 | 0.8 x 0.4 x 0.5 | 4 x 1.3 x 1.8 | 260 |
| `plank` | `board` | medieval | floor, surface | 2.2 x 0.035 x 0.2 | 0.2 x 0.01 x 0.04 | 6 x 0.12 x 0.6 | 12 |
| `sawdust` |  | medieval | floor | 1 x 0.2 x 0.8 | 0.4 x 0.08 x 0.3 | 3 x 0.8 x 3 | 150 |
| `tool_rack` |  | medieval | floor | 1.2 x 1.72 x 0.28 | 0.5 x 1.1 x 0.18 | 2.4 x 2.3 x 0.6 | 330 |
| `smith_rack` |  | medieval | floor | 1.3 x 1.89 x 0.24 | 0.6 x 1.2 x 0.16 | 2.4 x 2.4 x 0.6 | 570 |
| `water_trough` | `trough` | medieval | floor | 1.2 x 0.56 x 0.52 | 0.5 x 0.25 x 0.3 | 3 x 1 x 1.2 | 200 |
| `millworks` |  | medieval | floor | 1.9 x 2.17 x 1.6 | 1.2 x 1.5 x 1.05 | 3 x 3.2 x 2.6 | 1300 |
| `carpenter_bench` | `joiners_bench` | medieval, fantasy | floor | 1.8 x 0.86 x 0.7 | 1 x 0.55 x 0.42 | 3.2 x 1.2 x 1.2 | 480 |
| `shaving_horse` |  | medieval, fantasy | floor | 1.55 x 0.9 x 0.46 | 0.9 x 0.55 x 0.28 | 2.4 x 1.4 x 0.9 | 230 |
| `pole_lathe` |  | medieval, fantasy | floor | 1.6 x 2 x 0.85 | 0.9 x 1.2 x 0.45 | 2.8 x 2.8 x 1.5 | 330 |
| `hide_frame` | `stretching_frame` | medieval, fantasy | floor | 1.5 x 1.7 x 0.5 | 0.8 x 0.9 x 0.26 | 2.6 x 2.6 x 1 | 230 |
| `tanning_vat` | `dye_vat` | medieval, fantasy | floor | 1.15 x 1.25 x 1.05 | 0.5 x 0.6 x 0.45 | 2.4 x 2 x 2.4 | 270 |
| `potters_wheel` |  | medieval, fantasy | floor | 0.95 x 0.98 x 0.85 | 0.5 x 0.55 x 0.45 | 1.8 x 1.5 x 1.6 | 440 |

### Tools

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `hammer` | `mallet` | medieval, fantasy, modern | surface, floor, wall | 0.34 x 0.04 x 0.13 | 0.065 x 0.02 x 0.02 | 0.578 x 0.578 x 0.221 | 190 |
| `sledgehammer` | `sledge`, `beetle` | medieval, fantasy, modern | floor, wall | 0.92 x 0.08 x 0.19 | 0.095 x 0.04 x 0.04 | 1.564 x 1.564 x 0.469 | 100 |
| `axe` | `felling_axe`, `woodaxe` | medieval, fantasy, modern | floor, wall | 0.82 x 0.045 x 0.21 | 0.105 x 0.022 x 0.022 | 1.394 x 1.394 x 0.418 | 110 |
| `hatchet` | `hand_axe` | medieval, fantasy, modern | surface, floor, wall | 0.4 x 0.032 x 0.145 | 0.072 x 0.016 x 0.016 | 0.68 x 0.68 x 0.246 | 90 |
| `adze` |  | medieval, fantasy, modern | floor, wall | 0.7 x 0.085 x 0.21 | 0.105 x 0.042 x 0.042 | 1.19 x 1.19 x 0.357 | 90 |
| `wrench` | `spanner` | medieval, fantasy, modern | surface, floor, wall | 0.28 x 0.018 x 0.072 | 0.036 x 0.009 x 0.009 | 0.476 x 0.476 x 0.143 | 200 |
| `crowbar` | `pry_bar` | medieval, fantasy, modern | floor, wall | 0.76 x 0.034 x 0.12 | 0.06 x 0.017 x 0.017 | 1.292 x 1.292 x 0.388 | 150 |
| `tongs` | `smith_tongs` | medieval, fantasy, modern | surface, floor, wall | 0.52 x 0.034 x 0.11 | 0.055 x 0.017 x 0.017 | 0.884 x 0.884 x 0.265 | 210 |
| `pincers` | `pliers` | medieval, fantasy, modern | surface, floor, wall | 0.24 x 0.02 x 0.07 | 0.035 x 0.01 x 0.01 | 0.408 x 0.408 x 0.122 | 170 |
| `chisel` | `punch` | medieval, fantasy, modern | surface, floor, wall | 0.27 x 0.034 x 0.036 | 0.018 x 0.017 x 0.017 | 0.459 x 0.459 x 0.138 | 80 |
| `file` | `rasp` | medieval, fantasy, modern | surface, floor, wall | 0.36 x 0.03 x 0.034 | 0.017 x 0.015 x 0.015 | 0.612 x 0.612 x 0.184 | 80 |
| `hand_saw` | `saw`, `bow_saw` | medieval, fantasy, modern | floor, wall | 0.62 x 0.03 x 0.2 | 0.1 x 0.015 x 0.015 | 1.054 x 1.054 x 0.34 | 210 |
| `crosscut_saw` |  | medieval, fantasy, modern | floor, wall | 1.6 x 0.034 x 0.3 | 0.15 x 0.017 x 0.017 | 2.72 x 2.72 x 0.816 | 220 |
| `hand_plane` | `plane` | medieval, fantasy, modern | surface, floor | 0.26 x 0.13 x 0.07 | 0.035 x 0.065 x 0.035 | 0.442 x 0.442 x 0.221 | 110 |
| `auger` | `brace`, `drill` | medieval, fantasy, modern | surface, floor, wall | 0.48 x 0.036 x 0.3 | 0.15 x 0.018 x 0.018 | 0.816 x 0.816 x 0.51 | 270 |
| `drawknife` |  | medieval, fantasy, modern | surface, floor, wall | 0.42 x 0.032 x 0.13 | 0.065 x 0.016 x 0.016 | 0.714 x 0.714 x 0.221 | 125 |
| `trowel` |  | medieval, fantasy, modern | surface, floor, wall | 0.29 x 0.055 x 0.11 | 0.055 x 0.028 x 0.028 | 0.493 x 0.493 x 0.187 | 125 |
| `shears` | `sheep_shears` | medieval, fantasy, modern | surface, floor, wall | 0.32 x 0.024 x 0.09 | 0.045 x 0.012 x 0.012 | 0.544 x 0.544 x 0.163 | 100 |
| `poker` | `fire_iron` | medieval, fantasy, modern | floor, wall | 0.82 x 0.036 x 0.13 | 0.065 x 0.018 x 0.018 | 1.394 x 1.394 x 0.418 | 130 |
| `ladle` |  | medieval, fantasy, modern | surface, floor, wall | 0.4 x 0.07 x 0.1 | 0.05 x 0.035 x 0.035 | 0.68 x 0.68 x 0.204 | 130 |
| `shovel` | `spade` | medieval, fantasy, modern | floor, wall | 1.35 x 0.09 x 0.26 | 0.13 x 0.045 x 0.045 | 2.295 x 2.295 x 0.689 | 120 |
| `pitchfork` | `hayfork`, `hay_fork` | medieval, fantasy, modern | floor, wall | 1.65 x 0.1 x 0.25 | 0.125 x 0.05 x 0.05 | 2.805 x 2.805 x 0.842 | 210 |
| `rake` |  | medieval, fantasy, modern | floor, wall | 1.65 x 0.09 x 0.6 | 0.3 x 0.045 x 0.045 | 2.805 x 2.805 x 1.02 | 240 |
| `hoe` |  | medieval, fantasy, modern | floor, wall | 1.45 x 0.16 x 0.2 | 0.1 x 0.08 x 0.08 | 2.465 x 2.465 x 0.74 | 90 |
| `scythe` |  | medieval, fantasy, modern | floor, wall | 1.6 x 0.13 x 0.86 | 0.43 x 0.065 x 0.065 | 2.72 x 2.72 x 1.462 | 260 |
| `sickle` | `billhook` | medieval, fantasy, modern | surface, floor, wall | 0.44 x 0.032 x 0.22 | 0.11 x 0.016 x 0.016 | 0.748 x 0.748 x 0.374 | 120 |
| `threshing_flail` | `flail` | medieval, fantasy, modern | floor, wall | 1.45 x 0.05 x 0.17 | 0.085 x 0.025 x 0.025 | 2.465 x 2.465 x 0.74 | 130 |
| `pickaxe` | `pick`, `mattock` | medieval, fantasy, modern | floor, wall | 0.92 x 0.05 x 0.6 | 0.3 x 0.025 x 0.025 | 1.564 x 1.564 x 1.02 | 125 |
| `broom` | `besom` | medieval, fantasy | floor, wall | 1.35 x 0.13 x 0.26 | 0.13 x 0.065 x 0.065 | 2.295 x 2.295 x 0.689 | 130 |
| `tool_set` | `tools` | medieval, fantasy, modern | surface, floor | 1 x 0.06 x 0.62 | 0.5 x 0.03 x 0.3 | 2 x 0.12 x 1.2 | 700 |
| `toolbox` | `tool_box` | medieval, fantasy, modern | floor, surface | 0.62 x 0.32 x 0.28 | 0.35 x 0.18 x 0.16 | 1.2 x 0.65 x 0.55 | 480 |
| `tool_barrel` |  | medieval, fantasy | floor | 0.8 x 1.75 x 0.8 | 0.5 x 1 x 0.5 | 1.4 x 2.4 x 1.4 | 720 |
| `chopping_block` | `stump` | medieval, fantasy, modern | floor | 0.92 x 0.96 x 0.5 | 0.5 x 0.5 x 0.28 | 1.7 x 1.6 x 1 | 230 |
| `saw_horse` | `sawhorse`, `sawbuck`, `trestle` | medieval, fantasy, modern | floor | 1.1 x 0.74 x 0.62 | 0.5 x 0.4 x 0.32 | 2.2 x 1.2 x 1.1 | 110 |
| `whipsaw` | `pit_saw` | medieval, fantasy, modern | wall | 0.2 x 1.5 x 0.36 | 0.1 x 0.8 x 0.2 | 0.34 x 2.4 x 0.5 | 230 |
| `wheelbarrow` | `barrow` | medieval, fantasy | floor | 0.66 x 0.66 x 1.6 | 0.4 x 0.4 x 0.9 | 1.1 x 1.1 x 2.4 | 480 |
| `watering_can` |  | medieval, fantasy | floor, surface | 0.56 x 0.38 x 0.21 | 0.25 x 0.18 x 0.1 | 1 x 0.7 x 0.42 | 230 |
| `fishing_rod` | `rod` | medieval, fantasy | floor, wall | 2.1 x 0.05 x 0.12 | 0.06 x 0.025 x 0.025 | 3.57 x 3.57 x 1.071 | 160 |

### Harbour

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `rope_coil` | `rope` | medieval | floor, surface | 0.44 x 0.16 x 0.44 | 0.15 x 0.05 x 0.15 | 1.2 x 0.6 x 1.2 | 460 |
| `fish_crate` |  | medieval | floor, surface | 0.64 x 0.2 x 0.42 | 0.3 x 0.1 x 0.2 | 1.2 x 0.45 x 0.9 | 560 |
| `lobster_pot` |  | medieval | floor, surface | 0.6 x 0.34 x 0.42 | 0.3 x 0.18 x 0.22 | 1.2 x 0.7 x 0.9 | 400 |
| `net_pile` | `nets` | medieval | floor | 1.1 x 0.42 x 0.9 | 0.4 x 0.15 x 0.3 | 2.6 x 0.9 x 2.2 | 620 |
| `fish_crates` |  | medieval | floor | 0.94 x 0.6 x 0.69 | 0.4 x 0.24 x 0.3 | 1.6 x 1.4 x 1.2 | 700 |
| `lobster_pots` |  | medieval | floor | 1.11 x 0.72 x 0.88 | 0.5 x 0.34 x 0.4 | 2 x 1.4 x 1.7 | 700 |
| `fish_rack` | `stockfish` | medieval | floor | 3.8 x 1.87 x 1.58 | 1.2 x 1 x 0.6 | 6 x 2.6 x 2.4 | 960 |
| `net_rack` |  | medieval | floor | 4.4 x 1.85 x 0.42 | 1.2 x 0.9 x 0.2 | 8 x 2.6 x 1 | 860 |
| `anchor` |  | medieval | floor | 1.9 x 0.87 x 0.9 | 0.4 x 0.25 x 0.2 | 4 x 2.2 x 2.4 | 230 |
| `bait_bucket` |  | medieval, fantasy | floor, surface | 0.24 x 0.3 x 0.23 | 0.12 x 0.14 x 0.12 | 0.6 x 0.7 x 0.6 | 300 |

### Yard

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `woodpile` | `firewood` | medieval | floor | 2.1 x 1.1 x 0.85 | 0.6 x 0.4 x 0.3 | 5 x 2 x 1.4 | 680 |
| `timber_stack` | `beams` | medieval | floor | 4.1 x 0.86 x 1.1 | 0.8 x 0.25 x 0.4 | 8 x 2 x 2.4 | 180 |
| `hay_pile` | `hay` | medieval | floor | 2.4 x 1.45 x 2 | 0.5 x 0.3 x 0.5 | 5 x 3 x 5 | 170 |
| `loose_straw` | `straw`, `loose_hay`, `straw_litter` | medieval | floor | 1.6 x 0.05 x 1.3 | 0.3 x 0.02 x 0.3 | 4 x 0.15 x 4 | 420 |
| `haystack` |  | medieval | floor | 3.1 x 3.1 x 3.1 | 1 x 1 x 1 | 6 x 6 x 6 | 280 |
| `manger` |  | medieval | floor | 1.6 x 0.88 x 0.8 | 0.6 x 0.45 x 0.35 | 3.2 x 1.3 x 1.2 | 230 |
| `ladder` |  | medieval | floor | 0.5 x 2.6 x 0.9 | 0.28 x 0.8 x 0.1 | 0.9 x 6 x 2.4 | 110 |
| `well` |  | medieval | floor | 2.6 x 2.88 x 1.9 | 1 x 0.6 x 0.8 | 4 x 4 x 3.2 | 420 |
| `cart` |  | medieval | floor | 1.68 x 1.35 x 5 | 0.7 x 0.6 x 1.6 | 2.6 x 2.4 x 7 | 900 |
| `wagon_wheel` | `cartwheel` | medieval | floor | 1.06 x 1.05 x 0.31 | 0.3 x 0.3 x 0.1 | 2 x 2 x 0.9 | 330 |
| `hitching_rail` |  | medieval | floor | 2.5 x 1.05 x 0.14 | 0.8 x 0.6 x 0.08 | 6 x 1.5 x 0.4 | 120 |
| `drying_rack` |  | medieval | floor | 2.4 x 1.58 x 0.9 | 0.9 x 0.8 x 0.45 | 5 x 2.4 x 1.8 | 520 |
| `beehives` | `beehive`, `skeps` | medieval | floor | 2 x 0.94 x 0.5 | 0.4 x 0.55 x 0.35 | 4 x 1.4 x 0.9 | 660 |
| `market_stall` | `stall` | medieval | floor | 2.7 x 2.45 x 2 | 1.2 x 1.8 x 0.9 | 5 x 3.2 x 3.2 | 980 |
| `awning` | `sun_sail` | medieval | floor | 3.1 x 2.35 x 2.5 | 1.4 x 1.6 x 1.2 | 6 x 3.5 x 5 | 330 |
| `smoking_rack` | `smoker` | medieval, fantasy | floor | 1.4 x 1.9 x 1 | 0.8 x 1.1 x 0.6 | 2.8 x 2.8 x 2 | 680 |

### Camp

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `bedroll` | `sleeping_bag` | fantasy, medieval | floor, surface | 0.75 x 0.16 x 1.9 | 0.3 x 0.08 x 0.1 | 1.6 x 0.6 x 2.4 | 230 |
| `lean_to` | `shelter`, `lean_shack` | fantasy, medieval | floor | 2.6 x 1.75 x 2.1 | 1.4 x 1 x 1.1 | 5 x 2.8 x 4 | 380 |
| `tent` |  | fantasy, medieval | floor | 2 x 1.55 x 2.7 | 1.2 x 0.9 x 1.6 | 4 x 2.8 x 5 | 410 |
| `backpack` | `rucksack`, `pack` | fantasy, medieval | floor, surface | 0.44 x 0.62 x 0.34 | 0.22 x 0.3 x 0.16 | 0.8 x 1.1 x 0.6 | 510 |
| `waterskin` | `water_skin`, `wineskin`, `canteen` | fantasy, medieval | surface, floor, wall | 0.19 x 0.1 x 0.32 | 0.09 x 0.045 x 0.045 | 0.4 x 0.8 x 0.7 | 170 |
| `cooking_spit` | `spit` | fantasy, medieval | floor | 1.35 x 0.95 x 0.36 | 0.7 x 0.5 x 0.2 | 3 x 1.6 x 0.8 | 430 |

### Mining

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `mine_support` | `timber_set`, `gallery_support` | medieval, fantasy | floor | 2.6 x 2.4 x 0.3 | 1.2 x 1.4 x 0.12 | 5 x 4.5 x 4 | 640 |
| `mine_junction` |  | medieval, fantasy | floor | 2.8 x 2.4 x 2.8 | 1.4 x 1.4 x 1.4 | 6 x 4.5 x 6 | 860 |
| `pit_prop` | `mine_post` | medieval, fantasy | floor | 0.6 x 2.4 x 0.3 | 0.25 x 0.8 x 0.15 | 1.4 x 5 x 0.9 | 66 |
| `mine_collapse` | `cave_in` | medieval, fantasy | floor | 2.6 x 1.7 x 2.2 | 1.2 x 0.7 x 1 | 5 x 4 x 5 | 360 |
| `mine_rails` | `rails`, `track` | medieval, fantasy | floor | 1 x 0.12 x 2.4 | 0.8 x 0.1 x 0.6 | 1.4 x 0.2 x 4 | 115 |
| `mine_rails_curve` |  | medieval, fantasy | floor | 2 x 0.12 x 2 | 1.3 x 0.1 x 1.3 | 5 x 0.2 x 5 | 310 |
| `mine_rails_switch` |  | medieval, fantasy | floor | 2.2 x 0.12 x 2.4 | 1.4 x 0.1 x 1.4 | 5 x 0.2 x 5 | 370 |
| `mine_rails_end` | `buffer_stop` | medieval, fantasy | floor | 1 x 0.75 x 1.2 | 0.8 x 0.45 x 0.8 | 1.4 x 1.3 x 4 | 150 |
| `mine_cart` | `minecart`, `ore_cart` | medieval, fantasy | floor | 0.85 x 0.95 x 1.3 | 0.6 x 0.5 x 0.7 | 2.2 x 1.6 x 2.2 | 890 |
| `mine_windlass` | `windlass`, `hoist` | medieval, fantasy | floor | 2 x 1.45 x 1.4 | 1 x 0.8 x 0.7 | 4 x 2.6 x 3 | 400 |
| `mine_platform` | `staging`, `scaffold` | medieval, fantasy | floor | 2 x 2.1 x 1.5 | 0.8 x 0.3 x 0.6 | 5 x 5 x 4 | 500 |
| `railing` | `handrail` | medieval, fantasy | floor | 2 x 1 x 0.12 | 0.5 x 0.5 x 0.06 | 8 x 1.5 x 0.3 | 240 |
| `mine_pump` | `pump` | medieval, fantasy | floor | 0.6 x 1.75 x 1.9 | 0.35 x 1 x 1 | 1.4 x 3.2 x 3.4 | 280 |
| `drain_trough` | `launder` | medieval, fantasy | floor | 0.4 x 0.35 x 2.4 | 0.2 x 0.12 x 0.6 | 1 x 2 x 3.6 | 160 |
| `ore_heap` | `ore_pile` | medieval, fantasy | floor | 1.5 x 0.75 x 1.3 | 0.4 x 0.2 x 0.4 | 5 x 2.5 x 5 | 360 |
| `ore_crate` | `ore_basket`, `ore_bucket` | medieval, fantasy | floor, surface | 0.62 x 0.42 x 0.46 | 0.25 x 0.18 x 0.22 | 1.4 x 1.1 x 1.2 | 370 |
| `rubble` | `debris` | medieval, fantasy | floor | 1.8 x 0.45 x 1.5 | 0.4 x 0.12 x 0.4 | 5 x 2.2 x 5 | 395 |
| `warning_sign` | `sign` | medieval, fantasy | floor, wall | 0.62 x 1.5 x 0.12 | 0.25 x 0.2 x 0.03 | 1.6 x 2.8 x 0.4 | 110 |
| `miners_rest` | `lunch_corner` | medieval, fantasy | floor | 1.5 x 0.85 x 1.2 | 0.8 x 0.5 x 0.7 | 2.6 x 1.2 x 2 | 400 |

### Magic

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `tome` | `spellbook`, `grimoire` | fantasy, medieval | surface, floor | 0.26 x 0.08 x 0.34 | 0.12 x 0.03 x 0.15 | 0.7 x 0.25 x 0.9 | 190 |
| `open_tome` |  | fantasy, medieval | surface, floor | 0.52 x 0.07 x 0.34 | 0.24 x 0.03 x 0.15 | 1.4 x 0.22 x 0.9 | 150 |
| `book_pile` | `book_stack` | fantasy, medieval | surface, floor | 0.36 x 0.27 x 0.28 | 0.18 x 0.07 x 0.14 | 0.8 x 0.9 x 0.6 | 330 |
| `book_row` | `books` | fantasy, medieval | surface, floor | 0.62 x 0.3 x 0.21 | 0.25 x 0.14 x 0.1 | 1.6 x 0.6 x 0.45 | 620 |
| `lectern` | `book_stand` | fantasy, medieval | floor | 0.6 x 1.25 x 0.5 | 0.35 x 0.7 x 0.3 | 1.1 x 1.8 x 0.9 | 330 |
| `scroll` |  | fantasy, medieval | surface, floor | 0.32 x 0.05 x 0.22 | 0.12 x 0.02 x 0.02 | 1 x 0.2 x 0.7 | 220 |
| `potion` | `flask`, `elixir`, `vial` | fantasy, medieval | surface, floor | 0.11 x 0.17 x 0.11 | 0.03 x 0.06 x 0.03 | 0.5 x 0.8 x 0.5 | 170 |
| `potions` | `elixirs` | fantasy, medieval | surface, floor | 0.46 x 0.19 x 0.22 | 0.2 x 0.09 x 0.1 | 1.4 x 0.5 x 0.6 | 760 |
| `vial_rack` | `vials`, `test_tubes` | fantasy, medieval | surface, floor | 0.32 x 0.17 x 0.09 | 0.14 x 0.08 x 0.045 | 0.9 x 0.5 x 0.3 | 800 |
| `cauldron` |  | fantasy, medieval | floor | 0.85 x 0.85 x 0.85 | 0.3 x 0.3 x 0.3 | 2 x 1.8 x 2 | 600 |
| `mortar` | `pestle` | fantasy, medieval | surface, floor | 0.17 x 0.19 x 0.17 | 0.07 x 0.08 x 0.07 | 0.6 x 0.7 x 0.6 | 205 |

### Worship

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `altar` |  | medieval | floor | 1.6 x 1.55 x 0.9 | 0.8 x 1 x 0.5 | 3.2 x 2.4 x 1.6 | 480 |
| `font` |  | medieval | floor | 0.66 x 0.93 x 0.66 | 0.35 x 0.6 x 0.35 | 1.4 x 1.4 x 1.4 | 230 |
| `offering_table` |  | medieval | floor | 1.56 x 1.04 x 0.79 | 0.8 x 0.6 x 0.4 | 2.8 x 1.5 x 1.2 | 900 |
| `shrine` |  | medieval | floor | 1.1 x 3.35 x 1.04 | 0.5 x 1.4 x 0.5 | 1.9 x 5 x 1.9 | 500 |
| `stone_lantern` |  | medieval | floor | 0.73 x 1.95 x 0.84 | 0.25 x 0.6 x 0.25 | 1.6 x 3.6 x 1.6 | 430 |
| `grave_marker` | `gravestone`, `headstone` | medieval | floor | 0.56 x 0.9 x 0.16 | 0.25 x 0.4 x 0.05 | 1.2 x 2.2 x 0.6 | 200 |
| `rune_stone` | `runestone`, `menhir` | medieval, fantasy | floor | 1.16 x 2.1 x 0.43 | 0.4 x 0.7 x 0.14 | 2.4 x 4.5 x 1.2 | 470 |

<!-- end of types -->

Of the 81 names BadVillages uses, 73 can be filled: `altar`, `anchor`, `anvil`, `awning`, `bar_counter`, `barrel`, `barrel_stack`, `baskets`, `bed`, `beehives`, `bellows`, `bench`, `bucket`, `candle_stand`, `cart`, `chest`, `clay_jars`, `cradle`, `crate`, `crate_stack`, `cupboard`, `cushion`, `drawer_chest`, `drying_rack`, `fire_pit`, `fireplace`, `fish_crates`, `fish_rack`, `floor_mat`, `folding_screen`, `font`, `forge`, `grain_bin`, `grave_marker`, `grindstone`, `hay_pile`, `haystack`, `hitching_rail`, `ladder`, `lobster_pots`, `long_table_set`, `loom`, `manger`, `market_stall`, `millworks`, `mortar`, `net_pile`, `net_rack`, `offering_table`, `pew`, `quern`, `rubble`, `rune_stone`, `sack_stack`, `sacks`, `shelf`, `shrine`, `smith_rack`, `spinning_wheel`, `stone_lantern`, `stool`, `stove`, `table`, `table_set`, `throne`, `timber_stack`, `tool_rack`, `wagon_wheel`, `wall_fireplace`, `water_trough`, `well`, `woodpile`, `workbench`. The others are under Planned.

Of the 14 names BadShipyard uses, all but `shield` can be filled; its `docs/format.md` says how they are swapped. Its `chest` tagged `seat` is a rower's seat too: it keeps its height, but BadProps does not mark where to sit on it. Its `stove` is a small iron one on the galley, which BadProps does not have: it would put a shrunk kitchen stove there.

## Planned

Names that BadVillages (V) or BadShipyard (S) already use and that BadProps cannot make yet. A slot with one of them gives an error that says so; the village then keeps its own piece.

| Type | Used by | Remark |
|---|---|---|
| `weapon_rack` | V | The rack only. Weapons come from NoorArmory |
| `shield` | S | Perhaps NoorArmory's |
| `training_dummy` | V | |
| `archery_target` | V | |
| `water_tower` | V | Perhaps a building rather than a prop |
| `granary` | V | Perhaps a building rather than a prop |
| `washstand` | V | |
| `rocking_chair` | V | |
| `piano` | V | |
