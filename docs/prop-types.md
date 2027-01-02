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

With `--shared` it has textures of its own, `badprops_rustic_crafted_*.png` (`badprops_rustic_factory_*.png` for the modern era, `badprops_rustic_scifi_*.png` for sci-fi). They have the layout of the neat ones, so everything said about bare wood holds, and a game needs one more material for each look. Stone, clay, glass, wax and hay are the same in both.
Dark wear, like cracks, stains, dents and gaps, is in the colour and shows through any two colours a game paints the wood with. How grey the wood has gone is in the **red** channel of the surface texture, which glTF leaves free: 1 is fresh, 0 is all grey. In the neat textures red is 1 everywhere, so one shader does for both. [godot/raw_wood.gdshader](../godot/raw_wood.gdshader) shows how.
A set is either neat or not, because it has one texture. Rustic and stylized props can be in one set.

## Stylized

`--look stylized` is for games where nothing should look drawn with a ruler: boards are bowed and sag, legs are thick and bent, edges are broad, pots and bottles are not quite round, and the whole prop leans a little. The tag is `stylized`. Another `--seed` bends it in another way.
It is worn like the rustic one and has the same textures, `badprops_rustic_*.png`, so a game needs one material for both.
A prop is bent as a whole, so parts that touch go on touching, and it stays inside the box of the neat one. Node names and movements are the same. **Not the same:** pivots and the places in `use` and `holds` move along with the shape, by up to 8 cm on workstations and more on very large props. A game has to read them from the file it loads. A table top is about 3 cm lower in the middle; `holds` has the height there.
Close by it has up to twice the triangles that a neat one may have; the far levels cost the same.
These come out rustic but straight, because they have to fit: rails and mine supports, whatever has a chimney given in its place, and types from the modern and sci-fi eras that say nothing else.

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

## The modern world

These have more in their `.prop.json` than older types. The root node of the model has `physics` in its extras too, beside `prop`.

```json
"physics": { "mass": 183.4, "material": "metal", "fixed": false, "floats": true, "hazard": "explosive",
  "anchors": [{ "at": [0.3, 0.88, 0], "way": [0.37, 0.93, 0] }] },
"glows": ["glow"],
"labels": { "label": { "size": [0.31, 0.19], "uv": [0, 0.6, 0.1, 0.63] } },
"broken": { "model": "x_broken.glb", "pieces": { "seat": { "at": [0, 0.4, 0], "size": [0.4, 0.1, 0.4], "mass": 0.7 } } }
```

| Field | Meaning |
|---|---|
| `mass` | Kilograms, for the size and contents it has. An estimate, good enough for a winch |
| `material` | `metal`, `wood`, `plastic`, `glass`, `concrete` or `cloth`: what it is mostly made of |
| `fixed` | It stands in the ground, or is too heavy to push, until something hits it hard |
| `floats` | It stays on top of the water. A closed container does so for a while |
| `hazard` | `none`, `explosive`, `flammable`, `electric` or `gas` |
| `anchors` | Where a cable can be hooked, and the way it may pull there. Left out if there are none |
| `glows` | Nodes that are lamps or screens that are on. **Hide them and the light is out**: what a dead lamp looks like is behind them. They have `glows` in their extras and stay nodes of their own at every level, unless the export is `--static` |
| `labels` | Flat blank nodes for a sign, label or poster, asked for with `--label yes`. `size` is in metres and `uv` the rectangle on the texture: left, top, right, bottom. Give the node a material of its own whose texture is scaled and moved by it. They are gone from level 2 |
| `broken` | The pieces of the broken version, where they are while it is whole. Each node has its origin in its middle, so a box of `size` around it is its collision. Their masses add up to that of the prop. `--broken no` leaves the file out |

**Moving doors** take their collision along: with `--godot` it hangs below the door's node.

**Wire mesh** is the only thing with holes. It has a second material with the same textures, `alphaMode` `BLEND`, and the holes are in the alpha of the colour texture. Turn on mipmaps for the shared texture (the Godot editor does it by itself, an import without a window does not): from afar the mesh then becomes a thin veil. Do not cut it out at a fixed alpha, or it vanishes there. Godot draws the shadow of such a mesh almost solid; if that is too dark, switch off the shadows of the fence.

**Joining.** `sandbag_wall`, `sandbag_corner`, `chain_link_fence`, `chain_link_corner`, `gabion_barrier`, `concrete_barrier`, `razor_wire`, `modern_railing` and `radio_mast` (upwards) have a `use` of kind `join` wherever the next piece goes on: `at` is on the ground at the edge of the place, `facing` points outwards. Two pieces fit if these points meet and look at each other. A corner has its middle where the two walls would cross, comes from +X and turns to +Z.
At each end of a fence stands half a post, and two halves make a whole one. A `sandbag_wall` tagged `end` steps down towards +X. Keep the height, thickness and top the same in one line.

**Oil drums** are `closed`, `dented` or `open` and hold `fuel` (explodes), `oil` (burns) or nothing (`empty`).
**Containers** 12.19 m deep are the 40 foot ones. The walls are thin and hollow, and both doors turn almost all the way round.
**Plastic chairs** in a place higher than 0.92 m become a stack, one more for every 7.5 cm.
**Street lamps** stand with their mast at the origin and reach out to +X. An old one with a single light carries it on top.

**Older types in a modern version.** A place for a `table` that is tagged `modern` gets a `modern_table`, and the same goes for 30 more: `chair`, `stool`, `bench`, `bar_counter`, `bed`, `cupboard`, `drawer_chest`, `shelf`, `kitchen_table`, `bucket`, `bottle`, `lantern`, `workbench`, `tool_rack`, `ladder`, `wheelbarrow`, `rope_coil`, `net_pile`, `lobster_pot`, `anchor`, `fishing_rod`, `market_stall`, `awning`, `tent`, `backpack`, `railing`, `mine_support`, `mine_cart`, `warning_sign` and `rubble`. They can also be asked for by their own names. A table or chair tagged `plastic` is the one from the garden.

**What turns, opens and lights up** is a node of its own, also when it is shut: doors, drawers, lids, the blades of a fan, the dish of the radar, wheels, the arm of the gate. What sits on a moving part hangs below its node: the glow in the lamp of a `searchlight`, and that lamp in the fork that turns. `badprops describe <type>` lists the settings of one type.

In the stylized look they are bent less than hand-made things, and what joins stays straight. Paint is tinted, so its rust gets darker on dark paint and redder on red paint. `badprops_factory_*.png` is their texture, `badprops_rustic_factory_*.png` in the two old looks.

## An outpost in space

What the section before says about physics, glows, labels, broken pieces and joining holds here too. `examples/scifi.ps1` makes the whole set on one texture, `badprops_rustic_scifi_*.png`, or `badprops_scifi_*.png` in the neat look.
**For something worn but straight take `--look rustic`.** Nothing here is bent in the stylized look either; it only gets somewhat thicker in places. The coating chips down to dark steel, and there is dust, but no rust.

- `--color` is the plates: `white`, `bone` (softer, for bright sun), `grey`, `graphite`, `sand` or `olive`. The frame is always dark.
- `--accent` is whoever owns it: `orange`, `yellow`, `red`, `blue`, `turquoise`, `green` or `white`. The small lamps go with it.

**Walls.** A `scifi_wall` is `solid`, a `gate` or a `breach` that was shot open. It joins on the left and right, and above 2.35 m a gate has a lintel. A `scifi_wall_corner` is a post as thick as the wall: a `corner` joins at +X and +Z, an `end` at -X, `between` at both sides, a `crossing` all around. With walls of 4.9 m and posts of 0.7 m everything stands on a grid of 5.6 m. Walls also join without a post.
**Barriers** are flat on top, half a metre deep. The `folding` one has a part `shield` that turns down onto its back, and two struts on it that fold against it.
**Containers** bear another one: a `join` on top says where. Their doors are at +X. The `passage` is open at both ends, and its floor lies almost on the ground.
**`command_post`:** its `screen` is a glowing node with nothing else on it. Give it a material of the game's own to show who holds the base. `light` in `use` is its shine.
**`beacon_mast`:** the node `lamp` is the light on top. **`turret_base`:** the `ring` turns, and the `join` on top is where the gun goes. **`floodlight`** and **`antenna_dish`** turn around, and tilt on what turns.
**`habitat_module`:** `--ends right`, `left` or `through` opens ends, and two open ends join to one room. The floor is 0.18 m up. Its windows are glows. From level 2 on it is an outline with nothing inside.
**`fuel_cell_rack`:** `cell_1` to `cell_6` are nodes, each with its glow below it. `--cells` says how many are left.
**`cable_run`, `pipe_run`** and their corners join like walls. A pipe corner fits a pipe run of the same height that is 0.7 m deep.


**Crates and things to pick up.** Each has an outline of its own, so that nobody has to read a label.
`weapon_crate`: its `lid` opens. Two entries in `holds` say where rifles lie, along X.
`medical_crate`: its `door` opens to the side. The cross is green, because a red one on white is protected by law and games have been asked to leave it out.
`grenade_crate`: `grenade_1` to `grenade_8` are nodes, `--grenades` says how many are left.
`supply_pod`: `door_front`, `door_right`, `door_back` and `door_left` fall outwards until they touch the ground, and then need twice the room. The anchor for its parachute is on top. From level 2 on it is one closed shape unless it was exported open.
`data_core`: the light is the node `core`. `sample_canister`: it is `sample`, and `--sample` gives its colour. `fuel_cell`: it is `glow`.
`drop_pod`: for one trooper, and a little larger than the `supply_pod`. `door_front` falls outwards as a ramp and reaches about 2.8 m from the middle. The `harness` of the seat swings up, the use `sit` says where to sit, `screen` and `cabin` glow inside. Its collision is hollow. From level 2 on it is one closed shape unless it was exported open.
`demolition_charge`: its `screen` glows when it is armed. It lies flat, and a game turns it by 90° for a wall.
What fits in a hand (`ammo_box`, `data_core`, `sample_canister`, `fuel_cell`, `demolition_charge`) has a `grip` in `use`.

**Inside ships.** Sizes are those of the furniture in the ships of BadDerelict, so one can take the place of the other. The `slot_...` nodes there are **not** empty places: each marks a piece that is part of the room's mesh, for example a `bunk` where somebody lies on it. A game that wants these props in such a room has to build it without that piece, or put them where there is still room.
What stands against a wall has its back at -Z. `fire_extinguisher` and `wall_pipes` hang on a `wall`, `ceiling_light` below a `ceiling`; their origin is where they touch it.
`bunk`: two uses `sleep`, one `climb`. Its drawers slide, and the lamps are `lamp_low` and `lamp_high`.
`trooper_locker`: a place about 1.1 or 1.7 m wide gets two or three doors, `door_1` and so on. `holds` has the shelf and the floor of each.
`scifi_weapon_rack`: empty. `holds` has one entry for each rifle. It is not called `weapon_rack`, because BadVillages means a medieval one by that.
`mess_table`: a `sit` for every stool. `--stools no` makes a table alone.
`crash_seat`: the `harness` swings up over the head. `chair_swivel`: everything above the post is the node `seat`.
`briefing_table`: `map` is the glowing grid. `wall_console`: `screen_1` and so on, one for every 0.75 m.
`clone_tank`: `liquid` glows, `clone` is the outline of somebody on the front. `--clone no` leaves it out, `--liquid` is its colour.
`medical_bed`: `backrest` can be raised, by up to 60°.
`cargo_net`: `net` and `crate_1` to `crate_4`. The net is made of flat belts, not of see-through texture.
`tool_cart`: `drawer_1` to `drawer_3`, counted from below. `vending_machine`: `light`, `screen` and `flap`; `--label yes` for a name above the window.
`floor_grate` is 6 cm high. For a level floor, sink it.

**Out on the planets.** All of these stand on flat ground; sink them a little on a slope.
`crash_debris`: `--kind` is `plate`, `strut` or `engine`. The plate is high at the back, and there is room below it.
`dead_trooper_gear`: `helmet` and `pack` are nodes, so either can be taken.
`supply_parachute`: `--state fallen` is a heap with slack lines. `--state open` hangs from its lowest point and has its anchor there; it goes on top of a `supply_pod`, and wants a size like 6,7,6.
`drill_rig`: `drive` slides down the mast by a third of the height and takes `drill` with it, which turns. Its point then is in the ground.
`weather_station`: `cups` and `vane` turn. `probe`: `head` turns, and its `eye` glows.
`field_tent_scifi`: people can walk in. The `door` swings up and becomes a roof. Collision is walls and a roof, with the doorway free.
`camp_light`: `--light` gives its colour. It has a `grip`.
`cargo_sled`: `load` is a node, and the anchor for a rope is at the front, which is +Z.
`portable_bridge`: one walks along X. The node `half` folds by 180° onto the other half. It is meant for a ditch of up to about 4 m, with a ramp on each side. The collision of a ramp is four low steps.

**Down in a mine.** What stands where is up to the generator of the mine, as in [Mines](#mines).
`scifi_mine_support`: exactly as wide and as high as its place, from 1.4 x 1.6 m to 7 x 5.5 m. `--shape` is `frame` or `arch`, `--state` is `intact`, `bent` or `broken`. A beam takes `(width + height) x 3.5 %` on each side and from above, at most 0.3 m. Frames have a knee in the upper corners, and a bent one leaves up to 12 % less height in the middle. A broken one blocks the right half; the way through is on the left.
`scifi_mine_junction`: `corner`, `branch` and `crossing` are open to the same sides as those of a `mine_junction`.
A `mine_support` tagged `scifi` gets these, also together with `junction`, `arch`, `bent` and so on.
`wall_lamp`, `cage_lamp`, `work_light`: `--light` is `white`, `amber`, `red`, `green` or `blue`, and `--lit no` is out. Hiding the node `lamp` puts one out too. `cage_lamp` hangs from a ceiling with its origin there; the cable is as long as the place is high, up to 4 m, and `swing` swings. `work_light`: `head` turns and `lamp_head` tilts.
`scifi_mine_rails`, `scifi_mine_rails_curve`, `scifi_mine_rails_switch`, `scifi_mine_rails_end`: the same track as the wooden one in [Mines](#mines), with the same ends and the same `side`, so the two can even be mixed.
`scifi_mine_cart`: the origin goes on top of the rails. `--load` is `empty`, `rock`, `iron`, `copper`, `sulfur` or `crystal`, and the anchors for pulling are at both ends. `--state tipped` lies on the floor and wants a place about 1.7 m wide, with its load in front of it.
`scifi_ladder`: upright sections, from 0.6 to 6 m high. The wall is behind it (-Z), and the use `climb` is where the climber's body is, 0.5 m in front. Two uses `join` are at the lower and the upper end, in the middle between the rails; the next section goes where they meet. Rungs are 0.3 m apart if the height is a multiple of that, and the step over a joint is the same. `--piece head` goes on top, on the floor above: one climbs up and steps off between its rails, without turning round. Give it a depth of about 0.7 m; its `join` fits that of the last section.
`mine_lift`: the whole prop is what moves. One stands on a deck 8 cm above its origin, so the origin belongs 8 cm below the floor outside. `gate_front` slides to the left and is open to about half the width of the cage; `--gates two` has a `gate_back` too. The gates are solid and move. `work` is in front of the controls, and the anchor on top is for the cable.
`mine_headframe`: stands over a hole that is at most 1.2 m narrower and 2.4 m less deep than the frame, so 4 x 4 m for the usual 5.2 x 6.6 m. The winch is at the back. `wheel` and `drum` turn. The cable ends below the wheel at the anchor, in the middle; a game draws the rest, down to the lift.
`scifi_railing`: joins on the left and right. `--piece gate` has a `gate` of 1 m that swings to the front.
`mine_portal`: the way through is the width less 17 % and the height less 17 %. The front (+Z) is outside. With `--label yes` the plate over the entrance has the node `label` for a name. Lamps are `lamp_left`, `lamp_right`, `beacon_left` and `beacon_right`.
`mine_drill`: looks at the wall with its front (+Z). `boom` lifts by 30 degrees, `hammer` slides along it and takes `drill` with it, which turns.
`ore_conveyor`: joins along Z, from 1 to 6 m long. The belt is 15 cm below the top edge. `--piece end` has the motor and a `drum` at the front; for the other end, turn it around. The belt does not move by itself: a game pushes what lies on it.
`ore_conveyor_ramp`: stands by itself and goes up towards the front. With its usual size it reaches just over the edge of an `ore_crusher`.
`ore_crusher`: the hopper and the mouth are `width x 12.5 %` to the right of the middle. What comes out falls on a belt of 0.95 m height that begins below the mouth. `roller_front` and `roller_back` turn towards each other.
`--load` fills the belts and the crusher with `rock`, `iron`, `copper`, `sulfur` or `crystal`. Without a load the crusher shows its teeth.
`scifi_pump`: water comes in on the right and goes out at the top; both are uses of kind `join`. `valve` turns.
`mine_fan`: `blades` turn, and a use `join` at the back is where a duct begins.
`mine_duct`: hangs below a ceiling, with its origin there, and joins along Z. Its axis is at the height of its uses `join`. `--piece bend` leads from the back to the right, and may be turned in any way; give it about 1.2 x 1 x 1.2 m. `--piece torn` ends at the front.
`cable_drum`: `--state` is `standing` or `lying`, `--cable` is `full`, `half` or `empty`. Lying, its height is the smaller side.

A place for one of these that is tagged `scifi` gets the one from space: `ladder`, `railing`, `mine_support`, `mine_junction`, `mine_rails` and its other shapes, `mine_cart`, `concrete_barrier`, `generator`, `satellite_dish`, `tool_trolley`. `scifi_wall`, `cable_run` and `pipe_run` tagged `corner` get the corner.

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
| `plastic_chair` | `garden_chair` | modern | floor | 0.55 x 0.85 x 0.55 | 0.35 x 0.5 x 0.35 | 0.75 x 1.2 x 0.75 | 640 |
| `plastic_table` | `garden_table` | modern | floor | 0.9 x 0.72 x 0.9 | 0.54 x 0.432 x 0.54 | 1.35 x 1.08 x 1.35 | 260 |
| `sofa` |  | modern | floor | 1.9 x 0.85 x 0.9 | 0.8 x 0.6 x 0.7 | 2.85 x 1.275 x 1.35 | 440 |
| `modern_table` |  | modern | floor | 1.4 x 0.75 x 0.8 | 0.84 x 0.45 x 0.48 | 3 x 1.1 x 1.4 | 130 |
| `modern_chair` |  | modern | floor | 0.45 x 0.85 x 0.5 | 0.27 x 0.51 x 0.3 | 0.7 x 1.2 x 0.75 | 190 |
| `modern_stool` |  | modern | floor | 0.36 x 0.45 x 0.36 | 0.216 x 0.27 x 0.216 | 0.6 x 0.9 x 0.6 | 220 |
| `modern_bench` |  | modern | floor | 1.6 x 0.45 x 0.38 | 0.96 x 0.27 x 0.228 | 3.2 x 0.6 x 0.6 | 130 |
| `modern_bar_counter` |  | modern | floor | 2.4 x 1.1 x 0.7 | 1.44 x 0.66 x 0.42 | 5 x 1.8 x 2.4 | 330 |
| `modern_bed` |  | modern | floor | 1 x 0.8 x 2 | 0.7 x 0.5 x 1.4 | 2.2 x 1.2 x 2.4 | 350 |
| `bunk` |  | scifi | floor | 2.1 x 2 x 0.95 | 1.26 x 1.2 x 0.57 | 3.15 x 3 x 1.425 | 700 |
| `mess_table` |  | scifi | floor | 1.8 x 0.75 x 1.9 | 0.9 x 0.6 x 0.6 | 3.6 x 0.95 x 2.4 | 640 |
| `vending_machine` | `vending` | scifi | floor | 0.95 x 2 x 0.75 | 0.57 x 1.2 x 0.45 | 1.425 x 3 x 1.125 | 310 |
| `crash_seat` |  | scifi | floor | 0.84 x 1.75 x 0.66 | 0.504 x 1.05 x 0.396 | 1.26 x 2.625 x 0.99 | 340 |
| `briefing_table` | `holo_table` | scifi | floor | 2.2 x 0.95 x 1.3 | 1.32 x 0.57 x 0.78 | 3.3 x 1.425 x 1.95 | 250 |
| `wall_console` | `console` | scifi | floor | 1.6 x 1.75 x 0.65 | 0.96 x 1.05 x 0.39 | 3.2 x 2.4 x 1 | 250 |
| `chair_swivel` |  | scifi | floor | 0.62 x 1.1 x 0.62 | 0.372 x 0.66 x 0.372 | 0.93 x 1.65 x 0.93 | 290 |
| `medical_bed` | `med_bed` | scifi | floor | 0.95 x 1.9 x 2.1 | 0.57 x 1.14 x 1.26 | 1.425 x 2.85 x 3.15 | 560 |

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
| `shop_shelf` |  | modern | floor | 1 x 1.8 x 0.45 | 0.6 x 1.08 x 0.27 | 1.6 x 2.4 x 0.7 | 230 |
| `modern_cupboard` |  | modern | floor | 1.1 x 1.9 x 0.55 | 0.66 x 1.14 x 0.33 | 2 x 2.6 x 0.8 | 340 |
| `modern_drawer_chest` |  | modern | floor | 0.8 x 0.9 x 0.45 | 0.48 x 0.54 x 0.27 | 1.6 x 1.5 x 0.7 | 480 |
| `modern_shelf` |  | modern | floor | 1 x 1.8 x 0.4 | 0.6 x 1.08 x 0.24 | 2.4 x 2.6 x 0.8 | 210 |
| `trooper_locker` | `locker` | scifi | floor | 0.56 x 1.95 x 0.5 | 0.4 x 1.2 x 0.35 | 1.7 x 2.4 x 0.8 | 240 |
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
| `fridge` |  | modern | floor | 0.65 x 1.7 x 0.65 | 0.45 x 0.45 x 0.45 | 1 x 2.2 x 2 | 410 |
| `gas_cooker` |  | modern | floor | 0.6 x 0.9 x 0.6 | 0.36 x 0.54 x 0.36 | 0.9 x 1.35 x 0.9 | 630 |
| `sink_unit` |  | modern | floor | 1.4 x 0.9 x 0.6 | 1 x 0.7 x 0.45 | 2.1 x 1.35 x 0.9 | 420 |
| `washing_machine` |  | modern | floor | 0.6 x 0.85 x 0.6 | 0.36 x 0.51 x 0.36 | 0.9 x 1.275 x 0.9 | 330 |
| `television` |  | modern | floor | 0.7 x 0.55 x 0.45 | 0.42 x 0.33 x 0.27 | 1.5 x 0.95 x 0.6 | 190 |
| `radio` |  | modern | floor | 0.35 x 0.2 x 0.12 | 0.21 x 0.12 x 0.072 | 0.525 x 0.3 x 0.18 | 260 |
| `fan` |  | modern | floor | 0.45 x 1.2 x 0.45 | 0.25 x 0.3 x 0.25 | 1.4 x 1.6 x 1.4 | 660 |
| `air_conditioner` |  | modern | wall | 0.8 x 0.6 x 0.3 | 0.48 x 0.36 x 0.18 | 1.2 x 0.9 x 0.45 | 330 |
| `toilet` |  | modern | floor | 0.4 x 0.8 x 0.65 | 0.24 x 0.48 x 0.39 | 1 x 2.3 x 1 | 420 |
| `drinks_cooler` |  | modern | floor | 0.6 x 1.9 x 0.6 | 0.36 x 1.14 x 0.36 | 0.9 x 2.85 x 0.9 | 330 |
| `cash_register` |  | modern | floor | 0.4 x 0.35 x 0.45 | 0.24 x 0.21 x 0.27 | 0.6 x 0.525 x 0.675 | 420 |
| `hammock` |  | modern | floor | 3 x 1.2 x 1 | 1.8 x 0.72 x 0.6 | 4.5 x 1.6 x 1.4 | 270 |
| `clothes_line` |  | modern | floor | 4 x 2 x 0.8 | 2.4 x 1.2 x 0.48 | 6 x 3 x 1.2 | 460 |
| `water_tank` |  | modern | floor | 1.1 x 1.3 x 1.1 | 0.66 x 0.78 x 0.66 | 2 x 2.4 x 2 | 430 |
| `tv_antenna` |  | modern | floor | 1.2 x 1.8 x 0.8 | 0.72 x 1.08 x 0.48 | 1.8 x 2.7 x 1.2 | 210 |
| `barbecue` |  | modern | floor | 1 x 1 x 0.6 | 0.6 x 0.6 x 0.36 | 1.5 x 1.5 x 0.9 | 420 |
| `modern_kitchen_table` |  | modern | floor | 1.2 x 0.9 x 0.6 | 0.72 x 0.54 x 0.36 | 2.6 x 1.1 x 0.9 | 260 |
| `modern_bucket` |  | modern | floor, surface | 0.32 x 0.4 x 0.32 | 0.192 x 0.24 x 0.192 | 0.48 x 0.6 x 0.48 | 180 |
| `modern_bottle` |  | modern | surface, floor | 0.08 x 0.28 x 0.08 | 0.05 x 0.14 x 0.05 | 0.16 x 0.5 x 0.16 | 180 |
| `fire_extinguisher` | `extinguisher` | scifi | wall | 0.3 x 0.72 x 0.22 | 0.18 x 0.432 x 0.132 | 0.45 x 1.08 x 0.33 | 260 |

### Lighting

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `candle` | `candle_stand`, `candlestick` | medieval | surface, wall, floor | 0.12 x 0.2 x 0.12 | 0.05 x 0.08 x 0.05 | 0.7 x 2 x 0.7 | 560 |
| `lantern` |  | medieval | surface, ceiling, wall, floor | 0.18 x 0.36 x 0.18 | 0.09 x 0.16 x 0.09 | 0.6 x 2.5 x 0.7 | 300 |
| `torch` | `torch_holder` | medieval, fantasy | wall, floor | 0.16 x 0.75 x 0.3 | 0.08 x 0.35 x 0.08 | 0.5 x 2.6 x 0.6 | 210 |
| `modern_lantern` |  | modern | surface, floor | 0.18 x 0.34 x 0.18 | 0.108 x 0.204 x 0.108 | 0.27 x 0.51 x 0.27 | 420 |
| `ceiling_light` |  | scifi | ceiling | 1.2 x 0.12 x 0.32 | 0.72 x 0.072 x 0.192 | 1.8 x 0.18 x 0.48 | 180 |
| `camp_light` |  | scifi | floor | 0.26 x 0.42 x 0.26 | 0.156 x 0.252 x 0.156 | 0.39 x 0.63 x 0.39 | 240 |
| `wall_lamp` |  | scifi | wall | 0.46 x 0.3 x 0.2 | 0.276 x 0.18 x 0.12 | 1.4 x 0.7 x 0.5 | 260 |
| `cage_lamp` |  | scifi | ceiling | 0.34 x 0.9 x 0.34 | 0.204 x 0.54 x 0.204 | 1 x 4 x 1 | 300 |
| `work_light` |  | scifi | floor | 1 x 1.9 x 1 | 0.6 x 1.14 x 0.6 | 2 x 3.4 x 2 | 380 |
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
| `modern_workbench` |  | modern | floor | 1.6 x 0.95 x 0.7 | 0.96 x 0.57 x 0.42 | 3 x 1.3 x 1.1 | 420 |
| `modern_tool_rack` |  | modern | wall, floor | 1.2 x 0.9 x 0.12 | 0.6 x 0.45 x 0.07 | 2.6 x 2.2 x 0.6 | 810 |
| `tool_cart` |  | scifi | floor | 0.95 x 1 x 0.5 | 0.57 x 0.6 x 0.3 | 1.425 x 1.5 x 0.75 | 760 |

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
| `modern_ladder` |  | modern | floor | 0.45 x 2.6 x 0.9 | 0.3 x 1.2 x 0.3 | 0.7 x 5.5 x 1.8 | 260 |
| `modern_fishing_rod` |  | modern | floor, wall | 2.1 x 0.05 x 0.12 | 0.06 x 0.025 x 0.025 | 3.57 x 3.57 x 1.071 | 260 |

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
| `bollard` |  | modern | floor | 0.4 x 0.5 x 0.4 | 0.24 x 0.3 x 0.24 | 0.6 x 0.75 x 0.6 | 380 |
| `dock_cleat` |  | modern | floor | 0.4 x 0.15 x 0.12 | 0.24 x 0.09 x 0.072 | 0.6 x 0.225 x 0.18 | 130 |
| `tyre_fender` |  | modern | wall | 0.9 x 0.9 x 0.3 | 0.54 x 0.54 x 0.18 | 1.35 x 1.35 x 0.45 | 340 |
| `life_ring_post` |  | modern | floor | 0.8 x 1.6 x 0.3 | 0.48 x 0.96 x 0.18 | 1.2 x 2.4 x 0.45 | 290 |
| `buoy` | `net_buoy` | modern | floor | 1.8 x 3.5 x 1.8 | 0.2 x 0.3 x 0.2 | 2.7 x 5.25 x 2.7 | 320 |
| `fuel_pump_marine` |  | modern | floor | 0.8 x 1.6 x 0.5 | 0.48 x 0.96 x 0.3 | 1.2 x 2.4 x 0.75 | 280 |
| `quay_crane` |  | modern | floor | 1.2 x 4 x 3.5 | 0.72 x 2.4 x 2.1 | 1.8 x 6 x 5.25 | 410 |
| `boat_cradle` |  | modern | floor | 2.2 x 1.4 x 3 | 1.32 x 0.84 x 1.8 | 3.3 x 2.1 x 4.5 | 280 |
| `outboard_motor` |  | modern | floor | 0.5 x 1.3 x 0.7 | 0.3 x 0.78 x 0.42 | 0.75 x 1.95 x 1.05 | 320 |
| `ice_box` |  | modern | floor | 1.2 x 0.8 x 0.7 | 0.72 x 0.48 x 0.42 | 1.8 x 1.2 x 1.05 | 320 |
| `channel_marker` |  | modern | floor | 0.8 x 4 x 0.8 | 0.48 x 2.4 x 0.48 | 1.2 x 6 x 1.2 | 170 |
| `modern_rope_coil` |  | modern | floor, surface | 0.44 x 0.16 x 0.44 | 0.264 x 0.096 x 0.264 | 0.66 x 0.24 x 0.66 | 660 |
| `modern_net_pile` |  | modern | floor | 1.1 x 0.42 x 0.9 | 0.66 x 0.252 x 0.54 | 1.65 x 0.63 x 1.35 | 530 |
| `modern_lobster_pot` |  | modern | floor, surface | 0.75 x 0.35 x 0.5 | 0.45 x 0.21 x 0.3 | 1.125 x 0.525 x 0.75 | 770 |
| `modern_anchor` |  | modern | floor, surface | 0.75 x 0.28 x 1.2 | 0.45 x 0.168 x 0.72 | 2.4 x 1 x 2.4 | 230 |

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
| `bicycle` |  | modern | floor | 0.6 x 1.05 x 1.75 | 0.45 x 0.45 x 1.1 | 1.2 x 1.2 x 2 | 900 |
| `tyre_stack` |  | modern | floor | 0.65 x 0.9 x 0.65 | 0.45 x 0.16 x 0.45 | 1.3 x 1.8 x 1.3 | 880 |
| `modern_wheelbarrow` |  | modern | floor | 0.66 x 0.62 x 1.45 | 0.396 x 0.372 x 0.87 | 0.95 x 0.9 x 2 | 310 |
| `modern_market_stall` |  | modern | floor | 2.6 x 2.4 x 2 | 1.4 x 1.9 x 1.2 | 5 x 3.2 x 3.2 | 1100 |
| `modern_awning` |  | modern | floor | 3 x 2.6 x 3 | 1.5 x 1.9 x 1.5 | 6 x 3.6 x 6 | 230 |
| `modern_rubble` |  | modern | floor | 1.8 x 0.6 x 1.5 | 1.08 x 0.36 x 0.9 | 2.7 x 0.9 x 2.25 | 420 |

### Camp

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `bedroll` | `sleeping_bag` | fantasy, medieval | floor, surface | 0.75 x 0.16 x 1.9 | 0.3 x 0.08 x 0.1 | 1.6 x 0.6 x 2.4 | 230 |
| `lean_to` | `shelter`, `lean_shack` | fantasy, medieval | floor | 2.6 x 1.75 x 2.1 | 1.4 x 1 x 1.1 | 5 x 2.8 x 4 | 380 |
| `tent` |  | fantasy, medieval | floor | 2 x 1.55 x 2.7 | 1.2 x 0.9 x 1.6 | 4 x 2.8 x 5 | 410 |
| `backpack` | `rucksack`, `pack` | fantasy, medieval | floor, surface | 0.44 x 0.62 x 0.34 | 0.22 x 0.3 x 0.16 | 0.8 x 1.1 x 0.6 | 510 |
| `waterskin` | `water_skin`, `wineskin`, `canteen` | fantasy, medieval | surface, floor, wall | 0.19 x 0.1 x 0.32 | 0.09 x 0.045 x 0.045 | 0.4 x 0.8 x 0.7 | 170 |
| `cooking_spit` | `spit` | fantasy, medieval | floor | 1.35 x 0.95 x 0.36 | 0.7 x 0.5 x 0.2 | 3 x 1.6 x 0.8 | 430 |
| `modern_tent` |  | modern | floor | 2.2 x 1.3 x 2.4 | 1.32 x 0.78 x 1.44 | 4 x 2.2 x 4.5 | 520 |
| `modern_backpack` |  | modern | floor, surface | 0.36 x 0.55 x 0.28 | 0.216 x 0.33 x 0.168 | 0.54 x 0.825 x 0.42 | 410 |
| `field_tent_scifi` |  | scifi | floor | 4 x 2.5 x 3.4 | 2.4 x 2.1 x 2 | 8 x 4 x 8 | 630 |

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
| `modern_mine_support` |  | modern | floor | 2.6 x 2.4 x 0.3 | 1.4 x 1.6 x 0.12 | 5 x 4 x 0.6 | 340 |
| `modern_mine_cart` |  | modern | floor | 0.85 x 0.95 x 1.4 | 0.51 x 0.57 x 0.84 | 1.6 x 1.5 x 2.4 | 620 |
| `modern_warning_sign` |  | modern | floor, wall | 0.6 x 1.5 x 0.1 | 0.3 x 0.3 x 0.02 | 1.2 x 2.4 x 0.2 | 80 |
| `survey_marker` |  | scifi | floor | 0.3 x 1.4 x 0.3 | 0.18 x 0.84 x 0.18 | 0.45 x 2.1 x 0.45 | 160 |
| `drill_rig` |  | scifi | floor | 2.4 x 4.6 x 2.4 | 1.6 x 3 x 1.6 | 4 x 8 x 4 | 1110 |
| `weather_station` |  | scifi | floor | 1.3 x 3 x 1.3 | 0.78 x 1.8 x 0.78 | 1.95 x 4.5 x 1.95 | 710 |
| `probe` |  | scifi | floor | 1.3 x 1.4 x 1.3 | 0.78 x 0.84 x 0.78 | 1.95 x 2.1 x 1.95 | 480 |
| `scifi_mine_support` |  | scifi | floor | 3 x 2.8 x 0.3 | 1.4 x 1.6 x 0.12 | 7 x 5.5 x 0.8 | 330 |
| `scifi_mine_junction` |  | scifi | floor | 3 x 2.8 x 3 | 1.4 x 1.6 x 1.4 | 7 x 5.5 x 7 | 620 |
| `scifi_mine_rails` |  | scifi | floor | 1 x 0.12 x 2.4 | 0.8 x 0.1 x 0.6 | 1.4 x 0.2 x 4 | 260 |
| `scifi_mine_rails_curve` |  | scifi | floor | 2 x 0.12 x 2 | 1.3 x 0.1 x 1.3 | 5 x 0.2 x 5 | 480 |
| `scifi_mine_rails_switch` |  | scifi | floor | 2.2 x 0.12 x 2.4 | 1.4 x 0.1 x 1.4 | 5 x 0.2 x 5 | 620 |
| `scifi_mine_rails_end` |  | scifi | floor | 1 x 0.85 x 1.2 | 0.8 x 0.5 x 0.9 | 1.4 x 1.3 x 4 | 330 |
| `scifi_mine_cart` |  | scifi | floor | 1 x 1.1 x 1.6 | 0.7 x 0.6 x 0.9 | 2.4 x 1.8 x 3 | 900 |
| `scifi_ladder` | `shaft_ladder` | scifi | floor | 0.84 x 3 x 0.24 | 0.5 x 0.6 x 0.12 | 1.2 x 6 x 1.2 | 190 |
| `mine_lift` | `lift_cage` | scifi | floor | 2.55 x 2.7 x 2.55 | 1.6 x 2.3 x 1.6 | 5 x 3.6 x 5 | 720 |
| `mine_headframe` | `head_frame` | scifi | floor | 5.2 x 6.5 x 6.6 | 3.4 x 4.6 x 4.4 | 9 x 14 x 11 | 700 |
| `scifi_railing` |  | scifi | floor | 2 x 1.1 x 0.14 | 0.6 x 0.8 x 0.1 | 4 x 1.4 x 0.4 | 190 |
| `mine_portal` |  | scifi | floor | 6 x 5 x 1.4 | 2.6 x 2.8 x 0.8 | 10 x 8 x 3 | 400 |
| `mine_drill` | `tunnel_drill`, `drill_jumbo` | scifi | floor | 1.7 x 1.9 x 3.2 | 1.02 x 1.14 x 1.92 | 2.55 x 2.85 x 4.8 | 760 |
| `ore_conveyor` |  | scifi | floor | 1.1 x 0.95 x 2 | 0.7 x 0.6 x 1 | 1.8 x 1.6 x 6 | 420 |
| `ore_conveyor_ramp` |  | scifi | floor | 1.1 x 2.9 x 4.6 | 0.7 x 1.4 x 2.4 | 1.8 x 6 x 10 | 800 |
| `ore_crusher` | `rock_crusher` | scifi | floor | 2.6 x 2.4 x 2.2 | 1.56 x 1.44 x 1.32 | 3.9 x 3.6 x 3.3 | 1000 |
| `scifi_pump` |  | scifi | floor | 1.7 x 1.3 x 0.9 | 1.02 x 0.78 x 0.54 | 2.55 x 1.95 x 1.35 | 620 |
| `mine_fan` |  | scifi | floor | 1.7 x 1.9 x 1.4 | 1.02 x 1.14 x 0.84 | 2.55 x 2.85 x 2.1 | 620 |
| `mine_duct` |  | scifi | ceiling | 0.84 x 1 x 3 | 0.4 x 0.45 x 0.8 | 1.8 x 2.2 x 6 | 460 |
| `cable_drum` |  | scifi | floor | 0.9 x 1.3 x 1.3 | 0.4 x 0.4 x 0.4 | 2 x 2.4 x 2.4 | 440 |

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

### Cargo

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `oil_drum` | `steel_drum` | modern | floor | 0.6 x 0.9 x 0.6 | 0.25 x 0.35 x 0.25 | 0.9 x 1.4 x 0.9 | 330 |
| `shipping_container` |  | modern | floor | 2.44 x 2.59 x 6.06 | 1.8 x 1.9 x 2 | 3 x 3.2 x 12.2 | 620 |
| `plastic_drum` |  | modern | floor | 0.6 x 0.95 x 0.6 | 0.36 x 0.57 x 0.36 | 0.9 x 1.425 x 0.9 | 300 |
| `drum_pallet` |  | modern | floor | 1.2 x 1.1 x 1.2 | 0.72 x 0.66 x 0.72 | 1.8 x 1.65 x 1.8 | 400 |
| `pallet` |  | modern | floor | 1.2 x 0.15 x 0.8 | 0.72 x 0.09 x 0.48 | 1.6 x 0.9 x 1.4 | 110 |
| `cargo_pallet` |  | modern | floor | 1.2 x 1.5 x 1 | 0.72 x 0.9 x 0.6 | 1.8 x 2.25 x 1.5 | 890 |
| `shipping_crate` |  | modern | floor | 1.5 x 1.5 x 1.5 | 0.9 x 0.9 x 0.9 | 2.25 x 2.25 x 2.25 | 290 |
| `cardboard_boxes` | `cardboard_box` | modern | floor | 0.5 x 0.4 x 0.4 | 0.3 x 0.24 x 0.24 | 2 x 1.6 x 1.6 | 80 |
| `plastic_crate` |  | modern | floor | 0.6 x 0.3 x 0.4 | 0.36 x 0.18 x 0.24 | 0.9 x 0.45 x 0.6 | 700 |
| `jerry_can` |  | modern | floor | 0.35 x 0.47 x 0.17 | 0.21 x 0.282 x 0.102 | 0.525 x 0.705 x 0.255 | 200 |
| `gas_bottle` |  | modern | floor | 0.3 x 0.6 x 0.3 | 0.18 x 0.36 x 0.18 | 0.5 x 1.8 x 0.5 | 250 |
| `ibc_tank` |  | modern | floor | 1.2 x 1.16 x 1 | 0.72 x 0.696 x 0.6 | 1.8 x 1.74 x 1.5 | 400 |
| `tarp_pile` | `covered_pile` | modern | floor | 2 x 1.2 x 1.5 | 1.2 x 0.72 x 0.9 | 3 x 1.8 x 2.25 | 330 |
| `scifi_container` |  | scifi | floor | 6.1 x 2.6 x 2.45 | 3 x 2.3 x 2 | 12.2 x 3 x 3 | 900 |
| `cargo_net` |  | scifi | floor | 2 x 1.4 x 0.9 | 1.2 x 0.84 x 0.54 | 3 x 2.1 x 1.35 | 770 |
| `floor_grate` |  | scifi | floor | 1.2 x 0.06 x 1.2 | 0.72 x 0.036 x 0.72 | 1.8 x 0.09 x 1.8 | 180 |
| `wall_pipes` |  | scifi | wall | 2 x 0.8 x 0.24 | 1.2 x 0.48 x 0.144 | 5 x 1.4 x 0.5 | 300 |
| `crash_debris` |  | scifi | floor | 2.4 x 1 x 1.8 | 1.44 x 0.6 x 1.08 | 6 x 3 x 5 | 530 |
| `supply_parachute` |  | scifi | floor | 4.6 x 0.65 x 3.8 | 2 x 0.4 x 2 | 12 x 14 x 12 | 420 |
| `cargo_sled` |  | scifi | floor | 1.3 x 1 x 2.6 | 0.78 x 0.6 x 1.56 | 2.6 x 2 x 5 | 430 |

### Military

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `sandbag_wall` |  | modern | floor | 2 x 1.1 x 0.5 | 0.5 x 0.3 x 0.3 | 4 x 2.2 x 1 | 1150 |
| `sandbag_corner` |  | modern | floor | 2 x 1.1 x 2 | 1 x 0.3 x 1 | 4 x 2.2 x 4 | 1450 |
| `gabion_barrier` |  | modern | floor | 1.1 x 1.4 x 1.1 | 0.66 x 0.84 x 0.66 | 4.4 x 2.2 x 1.6 | 180 |
| `concrete_barrier` | `concrete_wall` | modern | floor | 2 x 0.85 x 0.6 | 1.2 x 0.51 x 0.36 | 3 x 4 x 1.4 | 90 |
| `barrier_gate` |  | modern | floor | 5 x 1.2 x 0.5 | 3 x 0.8 x 0.3 | 7.5 x 1.8 x 0.75 | 160 |
| `guard_booth` |  | modern | floor | 1.4 x 2.5 x 1.4 | 1.2 x 2.2 x 1.2 | 2.4 x 3 x 2.4 | 310 |
| `razor_wire` |  | modern | floor | 2 x 0.9 x 0.9 | 1.2 x 0.54 x 0.54 | 3 x 1.35 x 1.35 | 810 |
| `tank_trap` |  | modern | floor | 1.4 x 1.2 x 1.4 | 0.84 x 0.72 x 0.84 | 2.1 x 1.8 x 2.1 | 120 |
| `ammo_crate` |  | modern | floor | 0.9 x 0.4 x 0.4 | 0.3 x 0.18 x 0.16 | 1.35 x 0.6 x 0.6 | 200 |
| `weapon_locker` |  | modern | floor | 1 x 1.9 x 0.5 | 0.6 x 1.14 x 0.3 | 1.5 x 2.85 x 0.75 | 170 |
| `military_tent` |  | modern | floor | 5 x 2.8 x 6 | 3 x 2 x 3 | 7 x 3.6 x 10 | 790 |
| `camo_net` |  | modern | floor | 6 x 2.8 x 6 | 3 x 2 x 3 | 10 x 4 x 10 | 510 |
| `field_radio` |  | modern | floor | 0.4 x 0.35 x 0.3 | 0.24 x 0.21 x 0.18 | 0.6 x 0.525 x 0.45 | 330 |
| `searchlight` |  | modern | floor | 0.8 x 1.5 x 0.8 | 0.48 x 0.9 x 0.48 | 1.2 x 2.25 x 1.2 | 330 |
| `siren` |  | modern | floor | 0.8 x 5 x 0.8 | 0.48 x 3 x 0.48 | 1.2 x 7.5 x 1.2 | 400 |
| `radio_mast` |  | modern | floor | 1 x 6 x 1 | 0.6 x 3.6 x 0.6 | 1.5 x 9 x 1.5 | 640 |
| `satellite_dish` |  | modern | floor | 2.4 x 2.8 x 2 | 0.5 x 0.6 x 0.5 | 3.6 x 4.2 x 3 | 270 |
| `scifi_wall` |  | scifi | floor | 4.9 x 2.6 x 0.7 | 2 x 1.2 x 0.4 | 6 x 4 x 1 | 930 |
| `scifi_wall_corner` |  | scifi | floor | 0.7 x 2.6 x 0.7 | 0.4 x 1.2 x 0.4 | 1 x 4 x 1 | 300 |
| `scifi_barrier` |  | scifi | floor | 3.2 x 1.05 x 0.6 | 1.6 x 0.8 x 0.45 | 4 x 1.3 x 0.9 | 420 |
| `command_post` |  | scifi | floor | 1.5 x 1.15 x 0.9 | 0.9 x 0.69 x 0.54 | 2.25 x 1.725 x 1.35 | 290 |
| `ammo_station` |  | scifi | floor | 1.5 x 0.75 x 0.8 | 0.9 x 0.45 x 0.48 | 2.25 x 1.125 x 1.2 | 490 |
| `beacon_mast` |  | scifi | floor | 1.2 x 15 x 1.2 | 0.8 x 6 x 0.8 | 2 x 30 x 2 | 480 |
| `boundary_light` |  | scifi | floor | 0.1 x 0.8 x 0.1 | 0.06 x 0.48 x 0.06 | 0.15 x 1.2 x 0.15 | 40 |
| `scifi_generator` |  | scifi | floor | 2.2 x 1.6 x 1.2 | 1.32 x 0.96 x 0.72 | 3.3 x 2.4 x 1.8 | 490 |
| `floodlight` |  | scifi | floor | 0.8 x 2.6 x 0.8 | 0.48 x 1.56 x 0.48 | 1.2 x 3.9 x 1.2 | 300 |
| `turret_base` |  | scifi | floor | 1.2 x 1.1 x 1.2 | 0.72 x 0.66 x 0.72 | 1.8 x 1.65 x 1.8 | 640 |
| `habitat_module` |  | scifi | floor | 6 x 3 x 4 | 4 x 2.7 x 3 | 12 x 4 x 6 | 1400 |
| `watchtower` |  | scifi | floor | 3 x 7 x 3 | 2.2 x 4.5 x 2.2 | 5 x 14 x 5 | 900 |
| `antenna_dish` |  | scifi | floor | 2 x 2.4 x 2 | 1.2 x 1.44 x 1.2 | 3 x 3.6 x 3 | 350 |
| `sensor_pole` |  | scifi | floor | 0.6 x 3 x 0.6 | 0.36 x 1.8 x 0.36 | 0.9 x 4.5 x 0.9 | 330 |
| `cable_run` |  | scifi | floor | 2 x 0.14 x 0.5 | 1.2 x 0.084 x 0.3 | 6 x 0.3 x 1 | 90 |
| `cable_run_corner` |  | scifi | floor | 0.6 x 0.14 x 0.6 | 0.36 x 0.084 x 0.36 | 1.5 x 0.3 x 1.5 | 260 |
| `pipe_run` |  | scifi | floor | 3 x 0.7 x 0.7 | 1.8 x 0.42 x 0.42 | 6 x 1.2 x 1.2 | 340 |
| `pipe_run_corner` |  | scifi | floor | 1 x 0.7 x 1 | 0.8 x 0.42 x 0.8 | 2 x 1.05 x 2 | 420 |
| `fuel_cell_rack` |  | scifi | floor | 1.3 x 1.2 x 0.6 | 0.78 x 0.72 x 0.36 | 1.95 x 1.8 x 0.9 | 700 |
| `weapon_crate` |  | scifi | floor | 1.4 x 0.6 x 0.6 | 0.84 x 0.36 x 0.36 | 2.1 x 0.9 x 0.9 | 500 |
| `medical_crate` |  | scifi | floor | 0.55 x 0.65 x 0.32 | 0.33 x 0.39 x 0.192 | 0.825 x 0.975 x 0.48 | 360 |
| `grenade_crate` |  | scifi | floor | 0.72 x 0.34 x 0.46 | 0.432 x 0.204 x 0.276 | 1.08 x 0.51 x 0.69 | 850 |
| `ammo_box` |  | scifi | floor | 0.32 x 0.26 x 0.16 | 0.192 x 0.156 x 0.096 | 0.48 x 0.39 x 0.24 | 300 |
| `supply_pod` |  | scifi | floor | 1.6 x 3 x 1.6 | 0.96 x 1.8 x 0.96 | 2.4 x 4.5 x 2.4 | 900 |
| `drop_pod` |  | scifi | floor | 1.8 x 3.2 x 1.8 | 1.6 x 2.8 x 1.6 | 2.6 x 4.4 x 2.6 | 920 |
| `data_core` |  | scifi | floor | 0.36 x 0.52 x 0.36 | 0.216 x 0.312 x 0.216 | 0.54 x 0.78 x 0.54 | 260 |
| `sample_canister` |  | scifi | floor | 0.24 x 0.56 x 0.24 | 0.144 x 0.336 x 0.144 | 0.36 x 0.84 x 0.36 | 280 |
| `fuel_cell` |  | scifi | floor | 0.34 x 0.44 x 0.34 | 0.204 x 0.264 x 0.204 | 0.51 x 0.66 x 0.51 | 230 |
| `explosive_barrel` |  | scifi | floor | 0.64 x 0.95 x 0.64 | 0.384 x 0.57 x 0.384 | 0.96 x 1.425 x 0.96 | 420 |
| `demolition_charge` |  | scifi | floor | 0.36 x 0.16 x 0.28 | 0.216 x 0.096 x 0.168 | 0.54 x 0.24 x 0.42 | 330 |
| `scifi_weapon_rack` |  | scifi | floor | 1.6 x 2 x 0.4 | 0.96 x 1.2 x 0.24 | 2.4 x 3 x 0.6 | 370 |
| `clone_tank` |  | scifi | floor | 1.2 x 2.4 x 1.2 | 0.72 x 1.44 x 0.72 | 1.8 x 3.6 x 1.8 | 370 |
| `dead_trooper_gear` |  | scifi | floor | 1 x 0.5 x 0.62 | 0.6 x 0.3 x 0.372 | 1.5 x 0.75 x 0.93 | 520 |
| `portable_bridge` |  | scifi | floor | 6 x 0.5 x 1.8 | 3 x 0.35 x 1 | 12 x 0.9 x 3.5 | 300 |

### Street

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `street_lamp` | `lamp_post` | modern | floor | 2.4 x 7 x 0.3 | 0.5 x 2.4 x 0.2 | 6 x 12 x 0.8 | 292 |
| `chain_link_fence` |  | modern | floor | 3 x 2.4 x 0.1 | 1 x 1 x 0.06 | 4 x 4 x 0.4 | 240 |
| `chain_link_corner` |  | modern | floor | 2 x 2.4 x 2 | 1 x 1 x 1 | 4 x 4 x 4 | 170 |
| `utility_pole` |  | modern | floor | 2 x 9 x 0.3 | 1 x 4 x 0.2 | 3 x 13 x 0.6 | 410 |
| `transformer` |  | modern | floor | 1.6 x 1.6 x 1.2 | 0.96 x 0.96 x 0.72 | 2.4 x 2.4 x 1.8 | 560 |
| `electrical_cabinet` |  | modern | floor | 0.9 x 1.3 x 0.4 | 0.54 x 0.78 x 0.24 | 1.35 x 1.95 x 0.6 | 430 |
| `generator` |  | modern | floor | 2.2 x 1.4 x 1 | 0.5 x 0.4 x 0.4 | 4 x 2.2 x 1.6 | 460 |
| `solar_panel` |  | modern | floor | 1.7 x 1 x 1 | 0.8 x 0.18 x 0.6 | 3.4 x 2 x 2 | 140 |
| `road_sign` |  | modern | floor | 0.7 x 2.4 x 0.1 | 0.42 x 1.44 x 0.06 | 1.8 x 3.6 x 0.2 | 230 |
| `traffic_cone` |  | modern | floor | 0.35 x 0.7 x 0.35 | 0.21 x 0.42 x 0.21 | 4.5 x 1 x 0.8 | 160 |
| `road_barricade` |  | modern | floor | 1.5 x 1.1 x 0.6 | 0.9 x 0.66 x 0.36 | 2.25 x 1.65 x 0.9 | 140 |
| `rubbish_bin` |  | modern | floor | 0.6 x 1.1 x 0.7 | 0.36 x 0.66 x 0.42 | 0.9 x 1.65 x 1.05 | 420 |
| `dumpster` |  | modern | floor | 2 x 1.4 x 1.2 | 1.2 x 0.84 x 0.72 | 3 x 2.1 x 1.8 | 680 |
| `rubbish_heap` |  | modern | floor | 1.5 x 0.7 x 1.2 | 0.9 x 0.42 x 0.72 | 2.25 x 1.05 x 1.8 | 800 |
| `bus_stop` |  | modern | floor | 3 x 2.4 x 1.4 | 0.3 x 2 x 0.3 | 5 x 3 x 2 | 180 |
| `park_bench` |  | modern | floor | 1.7 x 0.85 x 0.65 | 1.02 x 0.51 x 0.39 | 2.55 x 1.275 x 0.975 | 210 |
| `billboard` |  | modern | floor | 6 x 6 x 1 | 3.6 x 3.6 x 0.6 | 9 x 9 x 1.8 | 310 |
| `phone_booth` |  | modern | floor | 0.9 x 2.3 x 0.9 | 0.8 x 2.1 x 0.8 | 1.35 x 3.45 x 1.35 | 290 |
| `mailbox` |  | modern | floor | 0.5 x 1.3 x 0.4 | 0.3 x 0.78 x 0.24 | 0.75 x 1.95 x 0.6 | 160 |
| `fire_hydrant` |  | modern | floor | 0.35 x 0.75 x 0.35 | 0.21 x 0.45 x 0.21 | 0.525 x 1.125 x 0.525 | 330 |
| `roadside_shrine` |  | modern | floor | 0.6 x 1.5 x 0.5 | 0.36 x 0.9 x 0.3 | 0.9 x 2.25 x 0.75 | 560 |
| `food_cart` |  | modern | floor | 1.8 x 2.2 x 0.9 | 1.08 x 1.32 x 0.54 | 2.7 x 3.3 x 1.35 | 720 |
| `modern_railing` |  | modern | floor | 2 x 1.1 x 0.12 | 1.2 x 0.66 x 0.072 | 4 x 1.4 x 0.3 | 170 |

### Airfield

| Type | Also | Eras | Mounts | Usual size | Smallest | Largest | Triangles up to |
|---|---|---|---|---|---|---|---|
| `windsock` |  | modern | floor | 3 x 6 x 3 | 1.8 x 3.6 x 1.8 | 4.5 x 9 x 4.5 | 190 |
| `runway_light` |  | modern | floor | 0.25 x 0.35 x 0.25 | 0.15 x 0.21 x 0.15 | 0.375 x 0.525 x 0.375 | 180 |
| `wheel_chocks` |  | modern | floor | 0.5 x 0.2 x 0.3 | 0.3 x 0.12 x 0.18 | 0.75 x 0.3 x 0.45 | 60 |
| `boarding_stairs` |  | modern | floor | 1.6 x 3 x 4 | 0.96 x 1.8 x 2.4 | 2.4 x 4.5 x 6 | 880 |
| `ground_power_unit` |  | modern | floor | 1.8 x 1.4 x 3 | 1.08 x 0.84 x 1.8 | 2.7 x 2.1 x 4.5 | 810 |
| `baggage_cart` |  | modern | floor | 1.6 x 1.8 x 3 | 0.96 x 1.08 x 1.8 | 2.4 x 2.7 x 4.5 | 990 |
| `fuel_tank` |  | modern | floor | 2.5 x 2.8 x 6 | 1.5 x 1.68 x 3.6 | 3.5 x 5 x 8 | 420 |
| `radar_dish` |  | modern | floor | 4 x 5 x 2 | 2.4 x 3 x 1.2 | 6 x 7.5 x 3 | 700 |
| `tool_trolley` |  | modern | floor | 0.8 x 1 x 0.5 | 0.48 x 0.6 x 0.3 | 1.2 x 1.5 x 0.75 | 980 |
| `engine_stand` |  | modern | floor | 1 x 1.3 x 1.2 | 0.6 x 0.78 x 0.72 | 1.5 x 1.95 x 1.8 | 900 |
| `landing_pad_light` |  | scifi | floor | 0.36 x 0.14 x 0.36 | 0.216 x 0.084 x 0.216 | 0.54 x 0.21 x 0.54 | 110 |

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

For the modern world, the first island is complete. After it come resorts, industry, building sites, offices, the capital, farms, the north and the jungle, and then small things to pick up.

For sci-fi, the outpost, crates, things to pick up, the inside of ships and what lies around on planets are complete. For mines there are supports, lamps, rails, carts, shafts, an entrance and machines; small things are to come.
