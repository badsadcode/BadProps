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
and every option of the type's settings, such as `oak`, `iron`, `arch` or `plaster`. `badprops describe <type>` lists them.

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
| `bed` |  | medieval | floor | 1.1 x 0.95 x 2 | 0.6 x 0.45 x 1.2 | 2.2 x 2.4 x 2.5 | 450 |

### Storage

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `chest` |  | medieval | floor | 1 x 0.58 x 0.54 | 0.3 x 0.2 x 0.2 | 1.8 x 1 x 0.9 | 560 |
| `cupboard` | `dresser`, `wardrobe` | medieval | floor | 1.1 x 1.85 x 0.5 | 0.5 x 0.7 x 0.28 | 2.2 x 2.5 x 0.8 | 620 |
| `shelf` |  | medieval | floor, wall | 1 x 1.8 x 0.36 | 0.4 x 0.25 x 0.14 | 2.4 x 2.4 x 0.7 | 1300 |
| `barrel` | `cask`, `keg` | medieval | floor | 0.62 x 0.86 x 0.62 | 0.2 x 0.25 x 0.2 | 1.4 x 1.8 x 1.4 | 360 |
| `crate` | `box` | medieval | floor | 0.62 x 0.46 x 0.46 | 0.25 x 0.18 x 0.2 | 1.6 x 1.6 x 1.4 | 260 |
| `sacks` | `sack` | medieval | floor | 1 x 0.75 x 0.7 | 0.25 x 0.25 x 0.25 | 2.4 x 1.4 x 1.8 | 700 |
| `supply_case` |  | scifi | floor | 1 x 0.5 x 0.55 | 0.35 x 0.2 x 0.25 | 2.4 x 1.4 x 1.4 | 300 |

### Household

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `bucket` | `pail` | medieval | floor, surface | 0.34 x 0.5 x 0.32 | 0.14 x 0.18 x 0.14 | 0.7 x 0.9 x 0.7 | 300 |
| `bottle` | `bottles`, `potion` | medieval, fantasy | surface, floor | 0.1 x 0.27 x 0.1 | 0.04 x 0.08 x 0.04 | 0.8 x 0.6 x 0.5 | 620 |
| `jug` | `pitcher`, `jar`, `amphora` | medieval | surface, floor | 0.2 x 0.26 x 0.17 | 0.07 x 0.08 x 0.07 | 0.8 x 1.1 x 0.8 | 260 |
| `bowl` | `plate`, `dish` | medieval | surface, floor | 0.2 x 0.075 x 0.2 | 0.06 x 0.02 x 0.06 | 0.7 x 0.4 x 0.7 | 440 |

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

<!-- end of types -->

Of the 71 names BadVillages uses, 18 can be filled: `barrel`, `bed`, `bench`, `bucket`, `candle_stand`, `chest`, `crate`, `cupboard`, `fireplace`, `long_table_set`, `pew`, `sacks`, `shelf`, `stool`, `stove`, `table`, `table_set`, `wall_fireplace`. The others are under Planned.

BadShipyard uses `chest`, `crate`, `barrel`, `sacks`, `lantern` and `stove` from this list; its `docs/format.md` says how they are swapped. Its `chest` tagged `seat` is a rower's seat too: it keeps its height, but BadProps does not mark where to sit on it. Its `stove` is a small iron one on the galley, which BadProps does not have: it would put a shrunk kitchen stove there.

## Planned

Names that BadVillages (V) or BadShipyard (S) already use and that BadProps cannot make yet. A slot with one of them gives an error that says so; the village then keeps its own piece.

| Type | Used by | Remark |
|---|---|---|
| `forge` | V | Open hearth of a smithy. The next fire to make |
| `fire_pit` | V | |
| `anvil` | V | |
| `bellows` | V | Is a part of `furnace` already |
| `grindstone` | V | |
| `smith_rack` | V | |
| `tool_rack` | V | |
| `workbench` | V | |
| `weapon_rack` | V | The rack only. Weapons come from NoorArmory |
| `cradle` | V | |
| `throne` | V | |
| `altar` | V | |
| `font` | V | |
| `offering_table` | V | |
| `floor_mat` | V | |
| `bar_counter` | V | |
| `spinning_wheel` | V | |
| `millworks` | V | |
| `grain_bin` | V | |
| `manger` | V | |
| `water_trough` | V | |
| `ladder` | V | |
| `hay_pile` | V | |
| `net_pile` | V, S | |
| `barrel_stack` | V | From `barrel` |
| `crate_stack` | V | From `crate` |
| `sack_stack` | V | From `sacks` |
| `timber_stack` | V | |
| `woodpile` | V | |
| `clay_jars` | V | From `jug` |
| `well` | V | |
| `cart` | V | |
| `wagon_wheel` | V | |
| `market_stall` | V | |
| `awning` | V | |
| `hitching_rail` | V | |
| `haystack` | V | |
| `beehives` | V | |
| `drying_rack` | V | |
| `fish_rack` | V | |
| `net_rack` | V | |
| `fish_crates` | V | Several. A single one is `fish_crate` |
| `fish_crate` | S | |
| `lobster_pots` | V | Several. A single one is `lobster_pot` |
| `lobster_pot` | S | |
| `rope_coil` | S | |
| `bedding` | S | Mattress, blanket and pillow on a bunk that is there already |
| `chart` | S | |
| `book` | S | |
| `shield` | S | Perhaps NoorArmory's |
| `mortar` | V | |
| `anchor` | V | One lying ashore. The one in use belongs to its ship |
| `grave_marker` | V | |
| `shrine` | V | |
| `rune_stone` | V | |
| `stone_lantern` | V | |
| `training_dummy` | V | |
| `archery_target` | V | |
| `water_tower` | V | Perhaps a building rather than a prop |
| `granary` | V | Perhaps a building rather than a prop |
