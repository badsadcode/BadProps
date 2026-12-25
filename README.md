# BadProps

Makes game-ready props: furniture, containers, lamps, fires. For any era, although nearly everything so far is medieval. One recipe and one seed always give the same files, byte for byte.

![A cottage's worth of props, 5719 triangles and one material](docs/images/cottage.jpg)

This is the first slice: the core, 21 medieval types and one or two small ones from each other era, to show that the core does not mind.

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
badprops slot place.json --out props
badprops set examples/cottage.set.json --out props
```

`slot` fills a place that BadVillages or BadShipyard left for a prop: type, size, mount, tags and seed. The format and all types are in [docs/prop-types.md](docs/prop-types.md).

## What comes out

| File | |
|---|---|
| `chest.glb`, `chest_lod1.glb`, `chest_lod2.glb` | Three levels of detail. Lids, doors and drawers are nodes with their origin on the hinge; the last level is one mesh. |
| `chest_collision.glb` | A box or two. With `--godot` it is inside the model and Godot makes a static body of it. |
| `chest.prop.json` | Size, triangles, distances for the levels, how parts move, and the recipe that makes it again. |

One opaque material per file with colour, normal, roughness and glow. `--shared` writes one texture page beside the models that all props of the era use. Fires and candles say where their light is, seats where one sits.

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

## Other eras

![Potions, a crystal lamp, a supply case and a desk lamp](docs/images/other_eras.jpg)

## Checks

```
dotnet test
```

holds every type to its triangle budget, its place, sound geometry and equal bytes, over many random recipes. `godot/` is a small Godot 4.8 project that imports exports from `godot/props`, compares them with their JSON and takes pictures; [check.gd](godot/check.gd) says how to run it, also with a house from BadVillages.

How it is built and what it leaves to the other generators: [docs/design.md](docs/design.md).
