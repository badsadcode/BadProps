# BadProps

Makes game-ready props: furniture, containers, lamps, fires, and what stands in smithies and on quays. For any era: so far mostly the Middle Ages and today, with a first outpost in space. One recipe and one seed always give the same files, byte for byte.

![A cottage's worth of props, 5719 triangles and one material](docs/images/cottage.jpg)

There are 394 types: 182 for the Middle Ages, 127 for the modern world, 84 for sci-fi, and one for fantasy.

## Use it

Needs the .NET 10 SDK. The app with the live view:

```
dotnet run --project src/BadProps.App -c Release
```

![The app](docs/images/app.jpg)

Pick a type, move the sliders, *Shuffle* for another seed, *Surprise me* for something else entirely. Settings left on *Auto* follow the wealth. *Add this prop* collects a set that is exported with one texture and one material.

The command line does the same without a window:

```
dotnet run --project src/BadProps.Cli -c Release -- help
# below, badprops stands for the program that this builds: src/BadProps.Cli/bin/Release/net10.0/badprops.exe
badprops list
badprops describe chest
badprops make chest --wealth 0.9 --lid domed --seed 7 --out props
badprops make bed --village japanese --out props
badprops slot place.json --out props
badprops set examples/cottage.set.json --out props
```

`slot` fills a place that BadVillages or BadShipyard left for a prop: type, size, mount, tags and seed. The format and all types are in [docs/prop-types.md](docs/prop-types.md).

## What comes out

| File | |
|---|---|
| `chest.glb`, `chest_lod1.glb`, `chest_lod2.glb` | Three levels of detail. Lids, doors and drawers are nodes with their origin on the hinge; the last level is one mesh. |
| `chest_collision.glb` | A box or two. With `--godot` it is inside the model and Godot makes a static body of it. |
| `plastic_chair_broken.glb` | For what can break: three to eight closed pieces, each a node with its origin in its middle. |
| `chest.prop.json` | Size, triangles, distances for the levels, how parts move, and the recipe that makes it again. |

One opaque material per file with colour, normal, roughness and glow. Only wire mesh needs a second one, which cuts out its holes. The model's root has the name of the prop, with `_prop` added to a name such as `wagon_wheel`, whose end Godot would take for an order to make a vehicle's wheel. `--shared` writes one texture page beside the models that all props of the era use. Fires and candles say where their light is, seats where one sits.

## Fires

![Fireplaces, stoves and furnaces from poor to rich](docs/images/fires.jpg)

Rows: fireplace, stove, furnace. Columns: from poor to rich. In a slot with a chimney, fireplace and stove end exactly where the chimney begins.

## Beside the furniture of BadVillages

The same rooms from BadVillages in Godot, on the left with its own pieces, on the right with every place filled by `badprops slot`:

![BadVillages on the left, BadProps on the right](docs/images/beside_badvillages.jpg)

| Rooms | BadVillages | BadProps, close | BadProps, middle distance |
|---|---|---|---|
| House A | 2024 | 4935 | 2210 |
| House B | 1845 | 4526 | 2351 |
| Tavern | 3756 | 7259 | 3484 |

Triangles of the furniture that BadProps can make. So close by it costs two to two and a half times as much, and about the same from 6 times its own size on, where the second level takes over.

## Smithy and harbour

![Forge, fire pit, anvil, bellows, grindstone, workbench, two racks, trough, rope, fish, lobster pot, nets, bedding, book and chart](docs/images/smithy_and_harbour.jpg)

A smithy from BadVillages with its own pieces, and with all 13 places filled: 1604 triangles become 3298 close by and 1926 from the middle distance.

![The village's smithy on the left, BadProps on the right](docs/images/smithy.jpg)

## Tools

![Hand tools of smiths, carpenters, masons and farmers, tool sets, toolbox, barrel of tools, chopping block, saw horse, wheelbarrow, watering can, washtub and buckets](docs/images/tools.jpg)

29 hand tools, most of them in two to five kinds, with about 250 triangles at most. They lie on the ground or a bench, hang on a wall, or lean against it if their place is taller than wide. Each says where one or two hands hold it.
`tool_set` lays out what a smith, carpenter, mason or farmer needs.

## Woodwork

![The same furniture in oak, birch and redwood, and planks of ten kinds of wood](docs/images/woods.jpg)

A saw bench, a pit saw, planks and sawdust, and the furniture that can be made from them. All of this is one set of models exported with `--wood raw`; the game gives it the colour of the wood, here with [godot/raw_wood.gdshader](godot/raw_wood.gdshader).
`examples/woodwork.ps1` makes the whole set. How to tell wood from the rest is in [docs/prop-types.md](docs/prop-types.md#woods).

## Rustic

![The same furniture neat on the left and rustic on the right, in birch and in oak](docs/images/rustic.jpg)

`--look rustic` gives every prop a hard life: uneven boards, chipped edges, splits, pegs, a patch, crooked legs and rust. Size, origin and moving parts stay, so it can take the place of the neat one. Nearly all of it is in a second set of textures; a chest has 318 triangles instead of 256, a stool as many as before.
`examples/woodwork.ps1 -Look rustic` and `examples/stations.ps1 -Look rustic` make 34 of them for a game that colours the wood itself. [How](docs/prop-types.md#rustic).

## Stylized

![Eighteen props with sagging tops, bowed legs and thick soft edges](docs/images/stylized.jpg)

`--look stylized` goes further: nothing is ruler-straight. Tops sag, legs bow, posts lean, edges are thick and round. It has the textures of the rustic look, stays within the size of the neat prop, and costs more triangles from close by: a table has 304 instead of 160.
`examples/everything.ps1 -Look stylized` exports one of every type. [How](docs/prop-types.md#stylized).

## Workstations

![Benches, kitchen table, pot on a tripod, butcher's block, hide frame, vats, loom, quern, smoking rack, tailor's table, lathe, potter's wheel, churn, brewing tub, cheese press, trade counter and scales](docs/images/workstations.jpg)

For players who want a trade: joiner, cook, tanner, weaver, miller, potter, brewer, merchant, angler. The tops are mostly free for the work, wheels, stones and presses move, and hides, cloth, food and liquids are nodes of their own.

## Farm and yard

![Stacks of barrels, crates, sacks, wood and timber, jars, grain, fish, lobster pots, hay, loose straw, manger, ladder, well, cart, wheel and hitching rail](docs/images/farm_and_yard.jpg)

`loose_straw` lies flat on the floor of a barn or in front of it, from a few stalks (54 triangles) to a thin patch (405). The stalks are real shapes, because the one material is opaque.

## Mines

![Supports, a lined gallery, a junction, rails, mine carts, windlass, platform, pump, torch, ore, a place to rest and a warning sign](docs/images/mines.jpg)

Supports are exactly as wide and as high as the gallery, bare or with planks on roof and walls, and one of them is cracked. Straight rails, curves, switches and end stops fit together, and the carts fit the rails.
The wheels of a cart turn, and so do the windlass over the shaft and the lever of the pump. The measurements that a mine has to keep to are in [docs/prop-types.md](docs/prop-types.md#mines).

## Camp, books and potions

![Lean-to, bedrolls, tent, backpack, waterskins, spit, tomes, open tomes, scroll, books, potions, vials, cauldron, mortar and lectern](docs/images/camp_and_magic.jpg)

For survival and fantasy games. The lean-to has a roof of boughs, straw, cloth or boards. Bedroll and scroll are open or rolled up, and the spit turns.
A tome is about spells, herbs, death, beasts, travels or lore, and shows it on its cover or on the open page. `tome` tagged `open` is the open one.
In a fantasy world a book of spells and a witch's brew glow; in the Middle Ages the ink is gold and the brew only green.
Glass is not see-through: the lower half of a bottle has the colour of the potion.

## Worship and graves

![Altar, font, offering table, wayside shrine, stone lantern, gravestone, rune stone and a stone cross](docs/images/worship.jpg)

If no kind is chosen, a grave marker decides by its place: a thin one gets a wooden cross, a thicker one a stone. In a fantasy world the runes glow.

## Tavern and home

![Bar counter with kegs, throne, cradle, spinning wheel, mat, and a throne of stone](docs/images/tavern_and_home.jpg)

The wheel of the spinning wheel turns. Mats can be made in any size up to 4 x 3 m.

## Low rooms

![Low tables with cushions, futon, low bed, box bed, folding screens, a pile of cushions and drawer chests](docs/images/floor_rooms.jpg)

For homes where people live close to the floor, as in Japan and Vietnam: low table with cushions, futon, low bed, folding screen and drawer chest. The drawers slide, and the chest like a staircase can be climbed.
The box bed is for the north. It stands along the wall and has a door that opens.

![Baskets with fruit, rice and eggs, with lids and on a carrying pole, and low clay stoves](docs/images/baskets_and_clay_stoves.jpg)

The low clay stove has a mouth for the fire under every pot. It gets a flue if its place is high enough or if the building has a chimney. The baskets hold fruit, rice or eggs, or hang from a carrying pole.

## Market and fishing

![Market stall, awning, fish rack, net on a rack, drying rack, beehives, anchor, and the stall from the seller's side](docs/images/market_and_fishing.jpg)

A stall sells fruit, bread, fish, pots or nothing.

## An outpost in space

![An outpost by day, from inside, in its habitat and at night, in Godot](docs/images/outpost.jpg)

Walls with a gate and a breach, barriers, containers, a command post, an ammunition station, a beacon, a generator, habitats to walk through, a watchtower, and what fills the space between them. Thick, straight and worn, with the owner's colour as a setting: `--accent blue` makes it somebody else's.
![Crates and things to pick up between two supply pods, in Godot](docs/images/supplies.jpg)

Crates for weapons, medicine, grenades and ammunition, a pod that is dropped from orbit, and things to carry off, each with an outline of its own.
![A ship's quarters, sick bay and briefing room, in Godot](docs/images/ship.jpg)

And what stands inside ships: bunks, lockers, a briefing table with a glowing map, consoles, crash seats, a clone tank, a medical bed, and what hangs on walls and ceilings.

![A camp, a drill and a wreck on a planet, in Godot](docs/images/planet.jpg)

And what lies around on a planet: wreckage, a fallen trooper's gear, parachutes, a drill rig, a weather station, a probe, a tent to walk into, a sled and a folding bridge.

![A mine with steel supports, lamps, rails and ore carts, in Godot](docs/images/space_mine.jpg)

And pieces for a mine: steel supports as frames and arches, whole, bent and broken, a junction, lamps for the wall, the ceiling and the floor, and rails with ore carts, standing or tipped over.

![A shaft with a head frame, a ladder and a lift, and the entrance of a mine, in Godot](docs/images/mine_shaft.jpg)

For its shafts there are a ladder in sections, a lift cage, a head frame with a winch, and railings, and for the entrance a portal with a place for its name.

![A crusher between two belts, a tunnel drill, and a fan with its duct, in Godot](docs/images/mine_machines.jpg)

The machines are a tunnel drill, conveyors, a crusher, a pump, a fan with air ducts, and cable drums. What turns or slides on them is a node of its own.

`examples/scifi.ps1` makes 148 pieces of all this on one texture, and [docs/prop-types.md](docs/prop-types.md#an-outpost-in-space) says how they fit together.

## The modern world

![A village, a harbour, and an airfield with a checkpoint, and the village again at night, in Godot](docs/images/island.jpg)

What an island of today needs: cargo, a harbour, an airfield, a small military post, streets with power lines, and village homes. Most have the look `stylized` in mind, with sun-bleached paint and salt rust, and one texture is enough for all of them.
Their files also say what physics needs: weight, material, hazard, whether they float or stand fixed, and where a winch can hook on. 47 types come with a broken version. Lights are nodes that a game hides in a power cut, and there are blank places for signs. No brands and no logos.

![A yard with containers, drums, sandbags, chairs, lamps and a chain-link fence, in Godot](docs/images/modern.jpg)

For 31 older types there is a modern version: a place for a `table` tagged `modern` gets a `modern_table`.
`examples/modern.ps1` makes 182 pieces of all of it, and [docs/prop-types.md](docs/prop-types.md#the-modern-world) describes the fields.

## Other eras

![Potions, a crystal lamp, a supply case and a desk lamp](docs/images/other_eras.jpg)

## Checks

```
dotnet test
```

holds every type to its triangle budget, its place, sound geometry and equal bytes, over many random recipes. `godot/` is a small Godot 4.8 project that imports exports from `godot/props`, compares them with their JSON and takes pictures; [check.gd](godot/check.gd) says how to run it, also with a house from BadVillages.

How it is built and what it leaves to the other generators: [docs/design.md](docs/design.md).
