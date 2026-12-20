# Overworld map spec

Dec 19, 2026

You build each part of the world as a map section: a few PNG pictures and a short text file in one folder. Put the folders in the repo and run **Overworld > Build Everything**, and the game turns them into the playable map. You don’t need to paint anything inside Unity.

## How you hand over a map

Each map section gets its own folder, named after the section:

- Kingdom: `Assets/Overworld/Maps/Real/<Section name>/`
- Astral Plane: `Assets/Overworld/Maps/Astral/<Section name>/`

| File | Needed | What it holds |
| --- | --- | --- |
| `ground.png` | Yes | Everything drawn under the characters: ground, paths, water, and the bottoms of walls, trees and buildings. |
| `overhead.png` | No | Everything drawn over the characters, like treetops, roofs and arches. Transparent everywhere else, and the same size as `ground.png`. |
| `collision.png` | Yes | Where the player can’t walk. |
| `markers.png` | No | Coloured marks for spawn points, chests, rifts, people and the other things in the Markers section. |
| `section.txt` | Yes | Where the section sits in the world, and its settings. |

`section.txt` is plain text, one setting per line:

```
name: Monastery Courtyard
x: 0
y: 0
zone: Monastery
encounters: off
```

- **name:** shown in the game. Leave it out and the folder name is used.
- **x, y:** where the section’s bottom-left corner sits on the world grid, counted in tiles. x grows to the east and y grows to the north. Sections that touch edge to edge connect.
- **zone:** which encounter rules apply, like `Monastery`, `CapitalRoad` or `AstralMonastery`. A new name makes a new zone with no encounters yet. Its rates and parties get set later.
- **encounters:** `on` or `off`. Use `off` for safe places like the Monastery. A moving map can add fps too (see Moving ground and overhead).
- **training:** optional, the training yard's area as `left, top, right, bottom` in tiles, counted from the picture's top-left corner like the other map files. The Monastery Courtyard has `training: 3, 13, 14, 21`, the open yard on its left. The yard lays out its own crates, targets and cart, and the test menu spawns into it.

Once any map folder exists, Build Everything builds the playable scene from your maps instead of the three demo sections. Take the folders out and the demo comes back.

## Grid, size and the camera

Maps use the same 32-pixel grid as the art spec. One tile is 32x32 pixels and one world unit.

- **Image size:** width and height are whole numbers of tiles, so multiples of 32 pixels. All of a section’s full-size pictures are the same size.
- **Smallest section:** 20x12 tiles (640x384 px). The camera shows 640x360 pixels, about 20 tiles across and 11 down. It follows the player and stops at the section’s edges, so anything smaller leaves dark space at the sides.
- **Largest section:** 128 tiles on a side (4096 px). Bigger pictures use too much memory on phones.
- **Suggested size:** 40x24 to 64x40 tiles (1280x768 to 2048x1280 px). The design doc asks for sections big enough to hold several points of interest.
- **Scale:** characters are about 2 tiles tall. Make paths and doorways at least 2 tiles wide, so a character and an enemy fit side by side.
- **View:** the same top-down three-quarter view as the art spec. The camera looks down at an angle, light comes from the upper left, and shadows fall down and to the right.

## Layers in each map

Each section is drawn in two picture layers with characters walking between them, plus one collision picture.

### Ground (`ground.png`)

- Fully painted, with no transparent pixels.
- Holds everything flat, and the lower part of anything tall: the foot of a tree, a wall’s base and face, a house’s walls up to the eaves.
- Keep ground texture low in contrast, so characters stand out against it.

### Overhead (`overhead.png`)

- Draw here what should cover a character who walks behind it: treetops, roofs, arches, the top of a tall pillar, hanging banners.
- Leave everything else transparent.
- The part of a thing that touches the ground stays on `ground.png`. A tree’s trunk and roots go on ground, and its leafy top goes on overhead.

### Moving ground and overhead

- **Frames:** number them `ground_01.png`, `ground_02.png` and so on, in play order. Each one is a whole picture the same size as the map, and together they replace `ground.png`.
- **Overhead:** number it the same way, `overhead_01.png` and so on, with the same number of frames as the ground so the two stay in step. A single `overhead.png` stays still.
- **Speed:** add a line like `fps: 8` to `section.txt`. Leave it out and the game plays 8 frames a second. The last frame loops back to the first.
- **Frame count:** keep it to 4 to 6 frames. Every frame is a whole map picture, and many of them can run out of memory on a phone.
- **Fixed outlines:** paths, walls, roofs and shores stay in the same place in every frame, so the collision picture still fits. Only things like water, flames, leaves and glows move.

### Props (`props/`) (added Dec 20)

Some things stand on the ground but still have to cover the player when they walk behind them: tree trunks, lampposts, fountains, awnings, wall ends. Paint the scenery itself into `ground.png`, and give these their own pictures:

- **Where:** a `props` folder inside the section's folder, one picture per object, like `props/big_tree.png` or `props/lamppost_1.png`.
- **How:** each picture is the full map size (the same size as `ground.png`), transparent except for the one object, standing exactly where it is on the map. It's the same way you already cut out the overhead layer.
- **Sorting:** the game puts each prop at its lowest pixels, its base. The player walks in front of it below that line and behind it above, so the whole trunk covers them on the far side.
- **Ground under it:** paint the ground under the object too, as if it weren't there. The ground shows through anywhere the prop is transparent.
- **Moving props:** number the frames like the map layers (`big_tree_01.png`, `big_tree_02.png`) and they loop at the section's fps.
- **What stays on overhead:** treetops, roofs and arches that always cover the player still go on `overhead.png`. A tree can be a trunk in `props/` and a canopy on overhead.
- **Collision:** a prop doesn't block by itself. Paint its footprint, such as the bottom of the trunk, in `collision.png`.
- **Loose objects aren't props:** crates, barrels, pots, chairs, tables, loose rocks and carts become game objects you can lift, with their own shadow and collider. Mark crates with violet in `markers.png` and leave them out of the painted map. Send other loose objects as their own small sprites in `Art/Props/` (see Not decided yet).

### Collision (`collision.png`)

Paint an opaque colour over every tile the player can’t walk on, and leave walkable tiles transparent. You can make it either of two sizes:

- **Full size,** the same size as `ground.png`. The game reads it in quarter tiles (8 by 8 pixels), and a quarter counts as blocked when at least half of it is painted. Use this for exact footprints: a trunk, a fountain base, the face of a wall, a raised path's edge.
- **Small,** one pixel per tile. A 40x24-tile section is a 40x24-pixel picture. A painted pixel blocks the whole tile.

What to block:

- Water, cliffs, the void on the Astral Plane, fences and wall bases.
- The whole face of a wall the player could otherwise walk up, not only its top edge.
- Only the footprint of tall things: the trunk of a tree or the walls of a house. The player can then walk behind the parts on the overhead layer.
- Leave stairs, tunnel entrances and gaps open.

The player collides with a small oval around their feet, so line the collision up with where feet should stop.
- The section’s outer edge, except where it opens onto the next section.

## Making moving frames, step by step

A moving map is the still scene drawn 6 times, with only a few things changing from frame to frame. The game loops the frames, so the player sees water, fire and light moving while everything they walk on stays put.

1. **Start from the finished still.** Frame 1 is your current `ground.png`, and overhead frame 1 is your current `overhead.png`.
2. **Pick what moves.** Choose a few things per section, like water, flames, smoke, leaves, banners, fog, glowing runes, lava or glyphs. Everything else stays pixel for pixel the same in every frame.
3. **Plan one loop.** Make 6 frames and set `fps: 6` in `section.txt`, so the loop lasts one second. Draw each movement as a cycle that ends where it started, like a flame that rises and falls or a glow that brightens and dims. Frame 6 has to lead smoothly back into frame 1.
4. **Keep the movement small.** Leaves and ripples move 1 to 3 pixels a frame. Flames change shape. Glows change by one or two shades. Never flash or brighten the whole scene, because it’s tiring to look at and can be unsafe for some players.
5. **Move the overhead with the ground.** If something moving is on the overhead layer, like a swaying treetop or a banner on a roof, make overhead frames too, with the same number of frames. Overhead frame 3 always shows with ground frame 3. If nothing on the overhead moves, keep one `overhead.png`.
6. **Don’t move what the player touches.** Walls, shorelines, cliff edges, tree trunks, roofs, doorways and exits stay exactly where they are, so `collision.png` and `markers.png` still fit every frame. Keep each ground frame fully opaque and 1536x1024.
7. **Name the files.** `ground_01.png` to `ground_06.png`, plus `overhead_01.png` to `overhead_06.png` if the overhead moves. Once the frames are in the folder the game uses them instead of `ground.png`, so you can leave the still out.
8. **Check the loop.** Flip through the frames in order and then from 6 back to 1. Only the moving parts should change, and nothing should jump.

The props the game places itself, like the rift, checkpoint, braziers and crystals, already move from your animation strips. Only what’s painted into the scene needs these frames.

### Example: the Monastery Courtyard

Four things move: the rune circle, the four braziers, the forge smoke and the big tree. The tree’s top is on the overhead, so this section gets overhead frames too.

| Frame | Rune circle | Brazier flames | Forge smoke | Tree top (overhead) |
| --- | --- | --- | --- | --- |
| 1 | As in the still | Shape A | Puff at the chimney | At rest |
| 2 | One shade brighter | Shape B | Up 3 px | 1 px right |
| 3 | Two shades brighter | Shape C | Up 6 px | 1 px right |
| 4 | One shade brighter | Shape A | Up 9 px, fainter | At rest |
| 5 | As in the still | Shape B | Fading out, new puff forming | 1 px left |
| 6 | One shade darker | Shape C | Small puff at the chimney | 1 px left |

`section.txt` gets one new line, `fps: 6`. The Astral Monastery works the same way: its runes pulse violet and cyan, a few stars in the void twinkle, and the braziers flicker. Other sections follow the same pattern, like the Capital’s fountain water falling and the Volcano Trail’s lava glowing brighter and dimmer.

## Markers

`markers.png` puts the game’s working pieces on the map. It comes in the same two sizes as the collision picture. Mark a tile by putting at least one pixel of the exact colour below inside it, fully opaque and with smoothing off. Each marked tile gets one thing, standing at the bottom middle of the tile.

| Colour | Hex | What goes there |
| --- | --- | --- |
| Orange | `#FF8000` | Where a new game starts. Only one in the whole world. |
| Blue | `#0000FF` | Start of the area: where the player comes back when they pick “start of area” after dying. One per section. |
| Green | `#00FF00` | Checkpoint shrine. |
| Red | `#FF0000` | Where encounter parties appear. Give each section that has encounters two or three. |
| Yellow | `#FFFF00` | Chest. |
| Cyan | `#00FFFF` | Rift to the other plane (see the next section). |
| Magenta | `#FF00FF` | A person stands here. |
| Violet | `#8000FF` | Crate the player can lift with Telekinesis. |
| Brown | `#A0522D` | Wooden barricade, broken with Project. |
| Grey | `#808080` | Stone barricade. |
| Dark grey | `#404040` | Metal barricade. |
| Mint | `#00FF80` | Psycrystal barricade, the hardest. |
| Peach | `#FFC080` | Warm light, like a lantern or a stall. Characters standing within about 3 tiles take on a warm tint. |
| Slate blue | `#304060` | Shade, like under a big tree. Characters within about 2.5 tiles look cooler and darker. |

The painted map already has its light and glow, so these tint only characters and loose objects, never the map.

- **No blue mark:** the section’s middle is used as its start of area.
- **No orange mark:** the game starts at the first section’s start of area.
- **People:** magenta spots are counted left to right, then top to bottom. Tell me who stands at each spot and what they say, and I’ll hook them up. Until then they’re plain townspeople.
- **Encounter spots:** keep red marks at least 6 tiles from the section’s entrances, so a party doesn’t appear on top of the player.

## The kingdom and the Astral Plane

The Astral Plane is a second map laid over the kingdom. A section with the same folder name under `Real` and `Astral` is a pair, and the two line up tile for tile.

- **Same size and same x, y:** a pair’s pictures are the same size, and both `section.txt` files give the same x and y. A tile in one map is the same place in the other.
- **Same bones, different look:** keep paths, walls and landmarks in the same spots, and draw them in astral stone, void and runes. The Astral Monastery is the Monastery as it looks on the other side.
- **Rifts:** a cyan mark is a rift. Stepping into it takes the player to the same tile on the other plane, one tile south of it. Put a rift on the same tile in both maps so the player can come back, and keep the tile below each rift walkable on both.
- **Not every place has a twin:** the design doc says only places of psionic importance need one. The capital in the north has the least astral activity, and the desert in the south has the most.
- **Astral-only places:** an `Astral` folder with no `Real` twin is fine, like the astral ruins. Give it the x and y where it would sit in the kingdom.
- **Lilith’s house:** the designer notes say it’s identical on both planes. Draw the house the same in both maps. On the Astral Plane the player hits 25% harder, and Lilith pulls them back to the kingdom if they start the fight there.
- **Dagon:** the fight starts in a cavern in the kingdom and moves to the Astral Plane in phase 2, so the cavern needs an astral twin.

## Places in the world

The design doc places four regions by direction: the capital in the north, the Winter Court in the west, the volcano in the east and the desert in the south. Everything else has no direction yet. Its Zones section is still empty, so this list keeps to the places the doc and the designer notes name.

| Place | Where | What the map needs | Astral twin |
| --- | --- | --- | --- |
| Monastery | Not given | The introduction, training ground and home base, repaired in stages. The Ulum raid happens here. Courtyard with the smith’s anvil and a checkpoint. | Yes, for astral quests and the Ulum |
| Monastery road | Leads out of the Monastery | A gate a trainee carries a roof beam through after the raid. | Not given |
| Capital | North | The most visited place. Streets, a library across town, a side road blocked by a cart that Telekinesis II lifts, leading to a small dungeon. Two guards diverting traffic on the outskirts. | Least astral activity |
| Tournament grounds | In the capital | The Knights’ arena and the tournament road, where two squires wait. | Not given |
| Northern meadow | North, with the capital | Kingdom land around the capital. | Not given |
| Vampire castle and village | Not given | The castle of the Vampire King and the village around it. A village road where a guard and a herald carry a summons. | Not given |
| Demon village | Not given | Village lanes and shops, the clock tower square where people gather, the stables with room behind them for the fight over the stablehand, and Lilith’s house. | Lilith’s house, identical on both |
| Winter Court | West, frigid | The court approach, where nutcracker patrols block or escort the player, and the ball. | Not given |
| Volcano | East | The volcano trail of the tribe that hunts the red dragon, and the dragon’s lair. | Not given |
| Desert ruins | South | The desert road, the archaeologists’ dig and camps, the ruins of the extinct civilization, and a body hidden somewhere in the sand. | Yes, the most astral activity, with an astral clue |
| Swamp | Not given | The Cult of the Great Old One and Dagon’s cavern, where plane shifting is blocked until he flees. | Phase 2 of the Dagon fight |
| Astral ruins | Astral Plane only | Where Ulum hunters cut off exits. | Astral only |

The doc also names the four elemental planes, repeatable dungeons and an endgame megadungeon, with no layout yet.

The demo’s three sections are placeholders: the Monastery Courtyard (24x14 tiles at 0, 0), the Road to the Capital (24x14 at 24, 0, heading east) and the Astral Monastery, the courtyard’s twin. Your world map replaces them, so the capital can sit north as the doc says.

## Mood and palette by area

Every area keeps the dusk style of your art pack: night-violet shadows, moss and blue-grey stone, and warm firelight only where something burns. Use the palette in the art spec as the base. The looks below are suggestions built from what the doc says about each place, so change any of them.

| Area | Mood | Main colours | Light |
| --- | --- | --- | --- |
| Monastery | Home, worn but standing | Mossy green, blue-grey stone, violet shadows | Braziers in the courtyard |
| Capital | Busy and lived in | Cleaner stone, wood, cloth banners | Warm lamplit windows and street lamps |
| Northern meadow | Open and calm | Grass greens, flowers, still water reflecting the dusk sky | Sky only |
| Vampire castle and village | Cold and formal | Desaturated violets, near-black stone, dark red accents | Candles and pale windows |
| Demon village | An ordinary village that feels slightly wrong | The kingdom’s own village colours | Lamplight. Lilith’s house can hold a few small hellish details |
| Winter Court | Frozen and elegant | Frost blues, white, violet dusk | Pale blue ice glow |
| Volcano | Hot and harsh | Black rock, ash grey | Orange lava, the one area where fire colours lead |
| Desert ruins | Ancient and watched | Sand, sandstone, cool violet shadows | Faint glowing glyphs where astral traces are strongest |
| Swamp | Damp and hidden | Dark green-teal water, mud, fog | Small glowing spots, like Dagon’s markings |
| Astral Plane | Another side of the same world | Deep violet stone and void, as in your astral tiles | Violet and cyan runes. Fainter near the capital, strongest near the desert |

## Readability

The player should be able to tell at a glance where they can walk, where they are and where to go next.

- **Walkable vs blocked:** blocked things have a lit top edge and an outline, like your wall tiles. Walkable ground stays flat and low in contrast.
- **Paths:** at least 2 tiles wide and clearly lighter or darker than the ground beside them.
- **Landmarks:** give every screen (about 20x11 tiles) one thing to remember it by, like a statue, a big tree, a ruin or a lit window.
- **Exits:** where two sections touch, leave the openings on exactly the same rows or columns of both maps, at least 2 tiles wide. Mark each exit with a path end, a gate, a sign or a gap in a wall.
- **Room to fight:** sections with encounters need open ground of at least 8x6 tiles where parties appear.
- **Characters first:** keep ground detail quieter than characters and props, so the player and enemies always stand out.
- **Phone screen:** the touch buttons sit in the bottom corners. The camera follows the player, so nothing has to stay clear, but small important details read better away from the edges.

Doors into separate inside maps aren’t supported yet. Draw houses from the outside for now, and tell me when you want interiors.

## Not decided yet

These are open in the design doc or the designer notes. The map can leave room for them until they’re settled.

- [ ] The full list of zones. The doc’s Zones section is empty.
- [ ] Where the Monastery, the vampire castle and village, the demon village and the swamp sit.
- [ ] Difficulty by region. The doc says regions differ but gives no values, and the map shows no level ranges.
- [ ] Encounter rates and parties for each zone.
- [ ] Which places get astral twins besides the Monastery, the desert, Lilith’s house and Dagon’s cavern.
- [ ] How the Monastery’s repair stages show on the map.
- [ ] Lilith’s fight: whether the room that turns hellish and bigger is its own map, and whether there’s a hidden anchor to destroy or simply no astral bonus there.
- [ ] The village clock’s times for stages 1 and 2.
- [ ] Doors and inside maps.
- [ ] Loose prop sprites the game doesn't have yet (Art/Props, bottom-middle at the base, about 32 to 64 pixels): `barrel.png`, `pot.png`, `bench.png`, `table.png`, `chair.png`, `rock.png`, `weapon_rack.png`, `archery_target.png`, `training_dummy.png`, `lantern.png`, and a `crate_secured.png` with visible brackets or straps. Today only the crate, cart, chest, brazier, anvil and pillars exist. The training dummy is used as soon as it's there.
- [ ] Where the foreign kingdom from the factions list and AlchemiCorp are based.
- [ ] The layout of the small dungeon behind the capital’s cart.
- [ ] How quests connect places.
