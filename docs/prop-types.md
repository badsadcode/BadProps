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

**Tags that change something:** `poor`, `common`, `rich`, `noble` (wealth); `new`, `old`, `worn`, `ruined` (wear); `medieval`, `fantasy`, `scifi`, `modern` (era, if the type has it);
the name of a village (its colours, see below);
and every option of the type's settings, such as `oak`, `iron`, `arch` or `plaster`. `badprops describe <type>` lists them.

**Villages:** `alpine`, `cabins`, `english`, `highland`, `japanese`, `medieval`, `mediterranean`, `mudhuts`, `nordic`, `oasis`, `savanna`, `slavic`, `stonehuts`, `vietnamese`, `viking`, `vikingturf`, `wildwest`. These are the styles of BadVillages.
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
| `use` | Where something is done, in the prop's own space: `kind` is `sit`, `sleep`, `open`, `fire` or `light`, with `at` and mostly `facing`. |
| `color`, `range` | In a `use` of kind `fire` or `light`: linear RGB and metres for a game's light. A cold hearth has range 0. **New here**; BadVillages does not write them. |
| `holds` | Flat places where something smaller can stand: `at`, `size` [width, depth] and how much height is `clear`. **New here.** |

Moving parts are nodes with their origin on the hinge. They have `moves` in their own extras:

```json
"moves": { "kind": "turn", "axis": [-1, 0, 0], "max": 105, "rest": 0 }
```

`turn` is in degrees around `axis`, `slide` in metres along it. `rest` is how far it is open in the file. Flames, kettles and crystals are nodes without `moves`, so that a game can hide or swap them.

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
| `cradle` |  | medieval | floor | 0.64 x 0.6 x 0.84 | 0.4 x 0.4 x 0.55 | 0.95 x 1.1 x 1.4 | 330 |

### Storage

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `chest` |  | medieval | floor | 1 x 0.58 x 0.54 | 0.3 x 0.2 x 0.2 | 1.8 x 1 x 0.9 | 560 |
| `cupboard` | `dresser`, `wardrobe` | medieval | floor | 1.1 x 1.85 x 0.5 | 0.5 x 0.7 x 0.28 | 2.2 x 2.5 x 0.8 | 620 |
| `shelf` |  | medieval | floor, wall | 1 x 1.8 x 0.36 | 0.4 x 0.25 x 0.14 | 2.4 x 2.4 x 0.7 | 1300 |
| `barrel` | `cask`, `keg` | medieval | floor | 0.62 x 0.86 x 0.62 | 0.2 x 0.25 x 0.2 | 1.4 x 1.8 x 1.4 | 360 |
| `crate` | `box` | medieval | floor | 0.62 x 0.46 x 0.46 | 0.25 x 0.18 x 0.2 | 1.6 x 1.6 x 1.4 | 260 |
| `sacks` | `sack` | medieval | floor | 1 x 0.75 x 0.7 | 0.25 x 0.25 x 0.25 | 2.4 x 1.4 x 1.8 | 700 |
| `barrel_stack` |  | medieval | floor | 1.9 x 1.2 x 0.95 | 0.7 x 0.4 x 0.4 | 4 x 2.6 x 2 | 860 |
| `crate_stack` |  | medieval | floor | 1.7 x 1.2 x 1.1 | 0.7 x 0.45 x 0.45 | 3.6 x 2.8 x 2.2 | 620 |
| `sack_stack` |  | medieval | floor | 1.66 x 0.82 x 1.04 | 0.6 x 0.2 x 0.4 | 3.2 x 1.6 x 2 | 760 |
| `clay_jars` | `jars` | medieval | floor, surface | 1.17 x 0.8 x 0.92 | 0.35 x 0.25 x 0.25 | 2.4 x 1.6 x 2 | 760 |
| `grain_bin` |  | medieval | floor | 1.4 x 0.88 x 0.8 | 0.5 x 0.4 x 0.35 | 2.8 x 1.5 x 1.6 | 170 |
| `supply_case` |  | scifi | floor | 1 x 0.5 x 0.55 | 0.35 x 0.2 x 0.25 | 2.4 x 1.4 x 1.4 | 300 |

### Household

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `bucket` | `pail` | medieval | floor, surface | 0.34 x 0.5 x 0.32 | 0.14 x 0.18 x 0.14 | 0.7 x 0.9 x 0.7 | 300 |
| `bottle` | `bottles`, `potion` | medieval, fantasy | surface, floor | 0.1 x 0.27 x 0.1 | 0.04 x 0.08 x 0.04 | 0.8 x 0.6 x 0.5 | 620 |
| `jug` | `pitcher`, `jar`, `amphora` | medieval | surface, floor | 0.2 x 0.26 x 0.17 | 0.07 x 0.08 x 0.07 | 0.8 x 1.1 x 0.8 | 260 |
| `bowl` | `plate`, `dish` | medieval | surface, floor | 0.2 x 0.075 x 0.2 | 0.06 x 0.02 x 0.06 | 0.7 x 0.4 x 0.7 | 440 |
| `spinning_wheel` |  | medieval | floor | 0.9 x 0.94 x 0.5 | 0.5 x 0.55 x 0.28 | 1.6 x 1.6 x 0.9 | 760 |
| `floor_mat` | `rug`, `carpet` | medieval | floor | 1.64 x 0.1 x 0.5 | 0.4 x 0.02 x 0.3 | 4 x 0.3 x 3 | 130 |
| `book` |  | medieval | surface, floor | 0.21 x 0.05 x 0.15 | 0.08 x 0.015 x 0.06 | 0.8 x 0.2 x 0.6 | 110 |
| `chart` | `map` | medieval | surface | 0.63 x 0.012 x 0.44 | 0.2 x 0.006 x 0.15 | 1.6 x 0.08 x 1.2 | 90 |

### Lighting

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `candle` | `candle_stand`, `candlestick` | medieval | surface, wall, floor | 0.12 x 0.2 x 0.12 | 0.05 x 0.08 x 0.05 | 0.7 x 2 x 0.7 | 560 |
| `lantern` |  | medieval | surface, ceiling, wall, floor | 0.18 x 0.36 x 0.18 | 0.09 x 0.16 x 0.09 | 0.6 x 2.5 x 0.7 | 300 |
| `crystal_lamp` |  | fantasy | surface, floor | 0.22 x 0.42 x 0.22 | 0.08 x 0.15 x 0.08 | 1.4 x 2.6 x 1.4 | 420 |
| `desk_lamp` |  | modern | surface | 0.24 x 0.44 x 0.34 | 0.12 x 0.2 x 0.18 | 0.5 x 0.9 x 0.8 | 420 |

### Fire

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `fireplace` | `hearth`, `wall_fireplace` | medieval | floor | 1.8 x 2.4 x 0.95 | 1 x 1.2 x 0.6 | 3.2 x 4.5 x 1.6 | 1150 |
| `stove` | `oven` | medieval | floor | 1.25 x 2.2 x 1.1 | 0.8 x 1.2 x 0.7 | 2.4 x 4.5 x 2.2 | 1150 |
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
| `tool_rack` |  | medieval | floor | 1.2 x 1.72 x 0.28 | 0.5 x 1.1 x 0.18 | 2.4 x 2.3 x 0.6 | 330 |
| `smith_rack` |  | medieval | floor | 1.3 x 1.89 x 0.24 | 0.6 x 1.2 x 0.16 | 2.4 x 2.4 x 0.6 | 570 |
| `water_trough` | `trough` | medieval | floor | 1.2 x 0.56 x 0.52 | 0.5 x 0.25 x 0.3 | 3 x 1 x 1.2 | 200 |
| `millworks` |  | medieval | floor | 1.9 x 2.17 x 1.6 | 1.2 x 1.5 x 1.05 | 3 x 3.2 x 2.6 | 1300 |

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

Of the 80 names BadVillages uses, 65 can be filled: `altar`, `anchor`, `anvil`, `awning`, `bar_counter`, `barrel`, `barrel_stack`, `bed`, `beehives`, `bellows`, `bench`, `bucket`, `candle_stand`, `cart`, `chest`, `clay_jars`, `cradle`, `crate`, `crate_stack`, `cupboard`, `drying_rack`, `fire_pit`, `fireplace`, `fish_crates`, `fish_rack`, `floor_mat`, `font`, `forge`, `grain_bin`, `grave_marker`, `grindstone`, `hay_pile`, `haystack`, `hitching_rail`, `ladder`, `lobster_pots`, `long_table_set`, `manger`, `market_stall`, `millworks`, `net_pile`, `net_rack`, `offering_table`, `pew`, `rune_stone`, `sack_stack`, `sacks`, `shelf`, `shrine`, `smith_rack`, `spinning_wheel`, `stone_lantern`, `stool`, `stove`, `table`, `table_set`, `throne`, `timber_stack`, `tool_rack`, `wagon_wheel`, `wall_fireplace`, `water_trough`, `well`, `woodpile`, `workbench`. The others are under Planned.

Of the 14 names BadShipyard uses, all but `shield` can be filled; its `docs/format.md` says how they are swapped. Its `chest` tagged `seat` is a rower's seat too: it keeps its height, but BadProps does not mark where to sit on it. Its `stove` is a small iron one on the galley, which BadProps does not have: it would put a shrunk kitchen stove there.

## Planned

Names that BadVillages (V) or BadShipyard (S) already use and that BadProps cannot make yet. A slot with one of them gives an error that says so; the village then keeps its own piece.

| Type | Used by | Remark |
|---|---|---|
| `weapon_rack` | V | The rack only. Weapons come from NoorArmory |
| `shield` | S | Perhaps NoorArmory's |
| `mortar` | V | |
| `training_dummy` | V | |
| `archery_target` | V | |
| `water_tower` | V | Perhaps a building rather than a prop |
| `granary` | V | Perhaps a building rather than a prop |
| `cushion` | V | For low tables |
| `drawer_chest` | V | |
| `folding_screen` | V | |
| `baskets` | V | |
| `washstand` | V | |
| `loom` | V | |
| `quern` | V | |
| `rocking_chair` | V | |
| `piano` | V | |
