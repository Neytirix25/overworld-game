# Overworld art spec

Everything the game needs from the art, with the sizes, sheet layouts and file names that the build picks up. Make each file to these exact sizes, drop it in its folder, and run **Overworld > Build Everything** in Unity: your file replaces the current art with the same name, and character sheets replace the current single frames. Nothing else needs changing.

All designs must stay original: no characters, names or art from other games or shows.

Characters marked **(undefined)** haven't been designed yet in the design doc. Their look is yours to decide.

## 1. Rules for every file

- **Format:** PNG with a transparent background, saved at exact size. One art pixel is one image pixel. If your tool works at 2x or 4x, shrink the result with nearest-neighbour scaling (no smoothing) to the exact size below.
- **Edges:** hard pixel edges, no blur and no soft anti-aliasing into the background. Glows, magic and shadows can use a few semi-transparent pixels.
- **Grid:** one tile is 32x32 pixels and one world unit. The game imports everything at 32 pixels per unit.
- **Camera:** 640x360 pixels, about 20 tiles across and 11 tiles down, scaled up with sharp pixels.
- **View:** top-down three-quarter view. The camera looks down at an angle, so you see the tops of heads and the fronts of walls, people and objects.
- **Light:** from the upper left. Lit sides face up-left and shadows fall down-right.
- **Outlines:** a faint gray outline, 1 px wide, around characters and props (decided Dec 19, replacing the dark violet #120a20). Sheets already drawn with dark violet outlines need recolouring to gray. Selective outlines (a darker shade of the colour beside them) are welcome. Ground tiles have no outline.
- **Shading:** 4 to 6 shades per material, with shadows shifting toward blue-violet and highlights toward warm yellow.

### Palette (from your dusk references)

| Use | Colours |
|---|---|
| Night shadows and outlines | #120a20, #1a1430, #2a1c48 |
| Violets (dusk sky, Astral Plane, psionics) | #3a2a6a, #5a3c9a, #8a5ce0, #b48cff, #f0e6ff |
| Cyan psionic light | #2a7ad0, #48c8f0, #c4f6ff |
| Fire and lamplight (use sparingly) | #a82a2a, #e8582c, #ffb040, #fff2c0 |
| Moss and grass | #1e3a2c, #30563c, #4a7a44, #7aa860 |
| Stone, blue-grey | #3a3850, #5c5a78, #8a88a8, #b8b6cc |
| Wood and leather | #3a2018, #6a4430, #9a6a48, #c89a6a |

The kingdom is muted green and stone under a dusk sky, with warm light only where something burns. The Astral Plane is deep violet stone and void with glowing violet and cyan runes.

### Faction colours and outlines (lead designer notes, Dec 19)

Recorded as given. Items marked **Open** differ from this spec or the design doc and still need a decision.

| Faction | Signature colour | Shadow | Midtone | Highlight |
|---|---|---|---|---|
| Psions | astral blue | #1A2A4F | #42629B | #8AADE7 |
| Vampires | crimson | #500F22 | #A51D38 | #E95C67 |
| Undead | sickly (spectral) green | #103725 | #248050 | #78D79A |
| Demons | black | #040308 | #08060B | #110F16 |
| Winter Court fae | soft pastel pink | #87556F | #D596AC | #FFD3E2 |

- **Psions row:** these are the colours for psionic spell effects, not only for psion characters.
- **Normal outline:** a faint gray outline, 1 px wide.
- **Demons:** while hidden, a demon has the normal faint gray 1 px outline. Once revealed, its outline turns black and grows to 2 to 3 px, so it looks wrong.
- **Outline timing:** an ordinary unit's outline moves with its body. An Ulum's outline follows 0.2 seconds behind. Dagon's outline in the Astral Plane moves 0.4 seconds ahead of his body.
- **Dagon:** he looks relatively normal in the real world and very strange in his Astral true form. The lead designer is drawing both forms, and the final look waits on that art. Their mood references so far: the real-world form is a gaunt green-grey sea creature with a humanoid upper body and an eel-like tail, long spindly limbs, fins on the arms and back, tendrils on the head and glowing eyes, in murky teal underwater light. The Astral true form is a towering mass of many eyes and faces in saturated reds, oranges and greens, dwarfing a tiny figure at its base. The designer's own concept art (Dec 19, in the repo's ConceptArt/Dagon folder) shows the real-world form as a dark teal-blue fish-man with a fin crown, yellow eyes, two large and two small arms, a serpent tail and glowing green markings, and the true form as a many-eyed mass of bone spines, toothed mouths, teal coils and see-through violet parts in violet space. The real-world form should read as the classic Lovecraft Dagon. Designer's direction (Dec 19): the true form uses violet, bone ivory and teal, as in the concept art and the design doc, not the red, orange and green reference. The design doc's descriptions of both forms are in Dagon's row in section 3.

**Psionic light palettes** (her visual reference sheet):

| Use | Colours |
|---|---|
| Psionics, the protagonist | #1A2A4F, #42629B, #8AADE7, #C7DAFA, #F8FAFF |
| Astral Plane | #152152, #324A9C, #6A86EA, #B2C7FA, #F4F7FF |
| Runes and enchantments | #13274D, #3462A4, #60B9F7, #B1E7FF, #F6FEFF |

**Psycrystals:** each cluster has a broad base and a few uneven points, with one spire rising well above the others. Use milky white with pale blue in the cloudy interior, and leave a dark edge where two spires overlap.

**The vampire court** (proposed palettes):

| Use | Colours | Note |
|---|---|---|
| Court dress | #17101D, #500F22, #A51D38, #B9874D, #F2E2CD | Put the strongest reds on velvet. Pick out collars and clasps in ivory and antique gold. |
| State rooms | #14111B, #392633, #65202A, #975D3A, #F4C985 | Keep curtains and runners a shade darker than a vampire's coat. Save bright gold for candlelight. |
| Castle exterior | #0D101B, #22283D, #45526B, #788DA0, #DDE1D8 | Stack dark spires against a pale sky. Let moonlight catch the roof edges and upper windows. |

**Astral Blue pixel kit** (lead designer, Dec 19). Three 5-colour ramps with the role of each colour. They're the same three blue palettes as the psionic light palettes above, under her kit's names:

| Kit set | Matches | Outline | Shadow | Glow | Light | Core |
|---|---|---|---|---|---|---|
| 04 + 06, Pleiades and star shower | Psionics, the protagonist | #1A2A4F | #42629B | #8AADE7 | #C7DAFA | #F8FAFF |
| 06 + 09, star shower and cobalt rings | Astral Plane | #152152 | #324A9C | #6A86EA | #B2C7FA | #F4F7FF |
| 04 + 05, Pleiades and constellation | Runes and enchantments | #13274D | #3462A4 | #60B9F7 | #B1E7FF | #F6FEFF |

The kit also has small studies for each set: a ringed star, a constellation, a star shower and cobalt rings. They show how the ramp works: a dark blue outline, a soft glow and a near-white core. They're reference only, not game files.

**The capital gate and Kingdom colours** (lead designer, Dec 19, from the Kingdom pixel studies palette and the capital gate reference). Decided Dec 19: all three styles are used, each for a different purpose:

- **01 + 02 + 06:** green roofs and warm limestone. The default colouring of the capital.
- **01 + 04:** timber beams and weathered copper. The wooden buildings outside the capital. Its teal is a once-brighter green washed out by wear, tear and cheaper dye.
- **03 + 08:** pointed arches and hanging gardens. The armour of the capital's elite knights.

| Set | Guard | Gate |
|---|---|---|
| 01 + 02 + 06, green and gold | cloak #193928, shield #336240, leather #885234, trim #ECB550, tabard #FEEBCA | banner #255B34, roof #427C4C, hedge #97B629, shadow #D7BAA5, stone #FEF4DD |
| 01 + 04, teal and brass | wool #143438, lining #3B6764, leather #58392B, wood #A7643E, brass #EEB45C | beam #492F27, oak #B66C39, banner #1E4C56, roof #548B84, paving #D6AD93 |
| 03 + 08, steel and lime | cloth #292828, shade #616071, steel #C4C9CE, light #F6F0EE, sigil #BBD129 | banner #262B36, shade #696976, stone #B6AAA8, light #F6E6D7, foliage #D2DE0E |

**The volcano tribe** (lead designer, Dec 19). Five options for the eastern volcano's faction colours. None has been picked yet:

| Option | For | Dark | Base | Main | Secondary | Accent | Light |
|---|---|---|---|---|---|---|---|
| 01 Barkcloth and ochre | cloth and carved wood | #32211C | #75402A | #BC502A | #CB9360 | #E4B33E | #F3DDB4 |
| 02 Basalt and ember | dark stone and firelight | #211F27 | #494147 | #E95825 | #992F20 | #FFAE39 | #FFE4B8 |
| 03 Reef and coral | bright coastal fabrics | #163C42 | #85513A | #F36D42 | #F0BD80 | #4CC5BC | #FFF0D5 |
| 04 Scarlet and gold | ceremonial dress | #321D1B | #7A2418 | #D9361C | #F7C62F | #FF8027 | #FFF2C5 |
| 05 Obsidian and shell | pale cloth with orange trim | #191F2A | #474E60 | #ECD9B7 | #93705B | #F1742F | #FFF8EB |

**Open:**

- **Normal outline colour:** decided Dec 19: faint gray. Section 1 now says so, and the current sheets with dark violet outlines need recolouring.
- **Psionic colours:** these notes and the Astral Blue kit make psionics, runes and the Astral Plane blue, but the palette in section 1 lists violet and cyan for psionics and the Astral Plane, and the Astral maps are painted violet.
- **Psycrystals:** these notes make them milky white and pale blue, but the current psycrystal barricade is violet, following the Dec 19 dusk references.
- **Vampires and undead:** the design doc puts the vampire court under the Undead faction, but these notes give vampires crimson and undead green. Which colour do the Lazy Lich and other non-vampire undead use?
- **Missing factions:** the volcano tribe has five options, with none picked yet (the Kingdom's three sets are decided, see above). The Ulum, the Monastery psions and the minor factions have no colour yet. Do they keep the normal outline?
- **What the colour colours:** is a faction's colour only its outline, or also its clothing and magic accents?
- **How outlines are drawn:** for an outline to lag behind or run ahead of the body, the game has to draw it separately from the sprite. Until that's built, outlines stay painted into the sheets.

## 2. Character sprite sheets

### Size and the feet point

| Body | Cell (frame) size | Character height | Who |
|---|---|---|---|
| Standard | 96x96 | about 56 to 64 px | the player, most people and enemies, the boar, the wisp |
| Large | 128x128 | about 80 to 96 px | Bandit Brute, Clockwork Sentinel, the Smith, Andramalech, bosses |

- **Feet point:** the soles touch a line 8 pixels above the bottom edge of each cell, centred left to right. The game stands the character on that point, so keep it in the same place in every frame.
- A small soft shadow under the feet, inside those bottom 8 pixels, is fine.
- Room above and beside the body is for weapons, swings and spell effects.

### One file per character per animation

- **File:** `<Name>_<animation>.png`, for example `Player_walk.png`.
- **Folder:** `Assets/Overworld/Art/Sheets/<Name>/`, for example `Assets/Overworld/Art/Sheets/Player/Player_walk.png`.
- **Rows, top to bottom:** Down (facing the viewer), Left, Up (back to the viewer), Right.
- **Left row:** leave it empty if the character looks the same mirrored. The game then flips the Right row. Draw Left only for lopsided designs, like a sword always in the same hand or a pet on one shoulder.
- **Frames:** left to right in play order. Cells are square and touch, with no gaps, margins, borders or labels.
- **Sheet size:** width is frames times the cell size, height is 4 times the cell size. `Player_walk.png` with 6 frames of 96x96 is 576x384.
- The game counts frames from the width, so a different frame count works too. Empty cells at the end of a row are skipped.

### Animations

| File | Frames (suggested) | How it plays |
|---|---|---|
| `_idle` | 4 | loops at 6 per second while standing (a breath, a cape stirring) |
| `_walk` | 6 | loops at 10 per second while moving |
| `_run` | 8 | loops at 14 per second while moving at full speed. Slower moves play _walk |
| `_attack` | 6 | once per attack, stretched to the attack's length (about 0.2 to 0.4 seconds). Wind-up, swing, follow-through |
| `_cast` | 4 | once per power, over 0.35 seconds. Hand forward, energy gathers, release |
| `_hurt` | 2 | once when hit, over 0.25 seconds. A flinch |
| `_dodge` | 4 | once per dodge, over 0.22 seconds. A quick roll or dash |

Loops should join up smoothly from the last frame back to the first.

The player needs all six, plus _run for moving at full speed. Enemies need idle, walk, attack and hurt, and cast too if they use psionics or magic. Townspeople need idle and walk.

Only the files that exist are used. A character with just `_walk` still works, and a missing animation falls back to walking.

### Walk and idle, frame by frame

A walk reads as smooth when every frame shows a clearly different leg position. If two frames could be swapped without anyone noticing, the cycle looks like it stutters, however many frames it has. Between neighbouring frames, the feet and hands should move about 3 to 5 pixels.

**Ground line:** the feet point sits 8 pixels above the bottom of the 96 pixel cell. In every frame, the foot that is on the ground touches that line, and the body stays centred in the cell (within 1 pixel left or right). The game moves the character, so never draw the figure drifting across the cell.

#### Walk cycle, 8 frames

Each step has four poses. The second step repeats the first with the other leg.

| Frame | Pose | Legs | Arms | Body height |
|---|---|---|---|---|
| 1 | Contact | right foot forward, left foot back, both touching the ground, legs at their widest | left arm forward, right arm back | normal |
| 2 | Down | right leg takes the weight and bends a little, left heel lifts | arms at their widest swing | 1 pixel lower |
| 3 | Passing | right leg straight under the body, left foot lifts and passes it | arms pass the body, close to the sides | normal |
| 4 | Up | right leg pushes off on its toe, left foot reaches forward | arms start to swap | 1 pixel higher |
| 5 | Contact | left foot forward, right foot back, both touching the ground | right arm forward, left arm back | normal |
| 6 | Down | left leg takes the weight, right heel lifts | arms at their widest swing | 1 pixel lower |
| 7 | Passing | left leg under the body, right foot passes it | arms pass the body | normal |
| 8 | Up | left leg pushes off, right foot reaches forward | arms start to swap | 1 pixel higher |

Frame 8 leads straight back into frame 1, so the loop never jumps. The head, hair and cape follow the body's 1 pixel bob, and loose cloth or hair can trail one frame behind it.

**With 6 frames:** draw contact, down and passing for each leg (frames 1, 2, 3, 5, 6 and 7 above) and leave out the two up frames.

#### What each row shows

- **Down (walking toward the viewer):** the forward foot sits 3 to 4 pixels lower on the sheet than the back foot and looks slightly bigger. The back foot is partly hidden by the forward leg. The forward hand swings toward the viewer, lower and a little bigger, and the other hand moves behind the hip. The shoulders can tip 1 pixel with each step.
- **Up (walking away):** the same as Down, seen from behind. The forward foot sits higher on the sheet, and the sole of the lifting back foot can show for a frame.
- **Right (walking to the side):** a full side-on stride. At contact the front heel and back toe touch the ground with the feet spread wide. The far arm and leg are a shade darker so the two legs stay easy to tell apart.
- **Left:** leave it empty and the game mirrors Right, unless the design is lopsided.

#### Breathing idle

The idle should look like the same pose breathing, not like a new pose.

- Chest, shoulders and head rise 1 pixel on the in-breath and come back down.
- Cape, hair or sleeves can move 1 pixel, a frame after the body.
- The feet never move. The arms stay the same distance from the body, and the outline keeps the same width in every frame. A frame where the arms swing out makes the whole sprite pop.
- A slow breath looks calmer. Repeating cells is fine, for example 8 cells: rest, rest, rise, rise, rise, rise, rest, rest.

#### Matching the steps to the movement speed

For the feet to look planted, the distance the character moves during one cycle should match how far the feet travel in it.

Distance per cycle = movement speed × frames ÷ frames per second.

- **Today's settings:** the player moves 160 pixels a second, and the walk has 6 frames at 10 a second. One cycle takes 0.6 seconds and covers 96 pixels, which is 48 pixels per step.
- **A natural walking step** for a figure about 70 pixels tall, like the player, is about 20 to 30 pixels.
- So at today's settings a walking pose will look like it slides. A planted foot in the Right row would have to move back 16 pixels each frame (160 ÷ 10) to keep up.

Two ways to line them up. The choice made on Dec 19 is the first one, so the player gets a run (see Run, frame by frame below):

- **Keep today's speed and draw a run:** a wider stride of about 45 to 50 pixels, a forward lean and a 2 to 3 pixel bob.
- **Keep a walk and slow the character:** for example 96 pixels a second (3 tiles a second) with 8 frames at 12 a second, which gives 32 pixels per step.

### Run, frame by frame

Decision (Dec 19): the player keeps today's speed of 160 pixels a second, and moves with a run.

**File:** `Player_run.png`, the same layout as every sheet: 4 rows (Down, Left, Up, Right), 96 pixel cells, feet point 8 pixels above the cell bottom. 8 frames make it 768x384. Any character can have a `_run` sheet. Without one, it walks.

**When it plays:** at 3.5 tiles a second or faster, which is the player at full speed. Slower moves still play `_walk`: the stick pushed part way, or stepping during a swing (about 56 pixels a second). Keep `Player_walk.png` for those.

**Speed match:** the run plays 8 frames at 14 a second. One cycle takes 0.57 seconds and covers about 91 pixels, so each step is about 46 pixels. A foot on the ground moves back about 11 pixels each frame (160 ÷ 14), so alternate 11 and 12 pixel moves to keep it planted.

**How the game plays them now (Dec 20):** the walk and run speed up or slow down to match how fast the character really moves, so a planted foot stays on its stone. The walk is timed for a stride drawn at 2.5 tiles a second (80 pixels) and the run for 5 tiles a second (160 pixels). Walking into a wall stops the cycle, because the game measures real movement, not the key held. Every character also gets a soft oval shadow under the feet from the game, so leave contact shadows out of the sheets. The one exception is Lilith, in every form: her painted winged shadow is her only shadow, and the game draws no oval under her (Nicole, Dec 22).

| Frame | Pose | Legs | Arms | Body height |
|---|---|---|---|---|
| 1 | Contact | right foot lands ahead, under the knee; left leg behind, heel up | left arm forward, right arm back, elbows bent | 1 pixel lower |
| 2 | Down | right knee bends under the weight; left knee swings forward | arms at their widest swing | 2 pixels lower |
| 3 | Push | right leg straightens and pushes off its toe; left knee drives forward and up | arms pass the body | normal |
| 4 | Flight | both feet 2 to 3 pixels off the ground line; right foot kicks up behind, left knee high in front | arms start to swap | 1 pixel higher |
| 5 | Contact | left foot lands ahead; right leg behind, heel up | right arm forward, left arm back | 1 pixel lower |
| 6 | Down | left knee bends under the weight; right knee swings forward | arms at their widest swing | 2 pixels lower |
| 7 | Push | left leg pushes off; right knee drives forward and up | arms pass the body | normal |
| 8 | Flight | both feet off the ground; left foot kicks up behind, right knee high in front | arms start to swap | 1 pixel higher |

Frame 8 leads straight back into frame 1. Compared with the walk:

- **Stride:** the feet spread about 30 to 36 pixels at contact, and the rest of each step happens in the air.
- **Bob:** 3 pixels from lowest (down) to highest (flight), against 2 for the walk.
- **Lean:** the head and shoulders sit ahead of the hips, 2 pixels forward in the Right row. In the Down row the head sits 1 pixel lower, and in the Up row 1 pixel higher.
- **Arms:** bent at the elbow, with the hands travelling about 6 to 8 pixels between front and back.
- **Hair and cape:** they stream back and trail the body by a frame.

#### What each run row shows

- **Down:** at contact the forward foot sits 5 to 6 pixels lower on the sheet than the back foot. On the flight frames the forward knee overlaps the lower body, and the kicked-back foot shows only its toe behind the leg.
- **Up:** the same seen from behind. The forward foot sits higher on the sheet, and the sole of the kicked-back foot shows clearly on the flight frames.
- **Right:** the full side-on run, with the lean and the back foot kicking up behind. Shade the far arm and leg darker.
- **Left:** leave it empty and the game mirrors Right.

## 3. Every asset the game uses today

### Player

| Name | Body | Description |
|---|---|---|
| `Player` | Standard | The psionic protagonist **(undefined: the doc's Protagonist section is empty)**. Trained at the Monastery. The look is customisable later, so keep the base clean. Fights with telekinetic punches by default, or a Focus weapon (greatsword, rapier, a fire focus). Needs all six animations. |

### Enemies

| Name | Body | Description |
|---|---|---|
| `BanditCutthroat` | Standard | Quick road bandit with a dagger. Drops coin. |
| `BanditBrute` | Large | Big, slow bandit who hits hard with a club. Armoured. Drops coin. |
| `UlumSeeker` | Standard | Ulum scout who hunts the protagonist after the Monastery raid. Psychic attacks, so it needs a cast animation. **(Undefined: Ulum lore not written yet.)** |
| `UlumThrall` | Standard | Heavier Ulum foot soldier in raiding parties. **(Undefined.)** |
| `ClockworkSentinel` | Large | Mindless construct, immune to mind powers. Heavily armoured and slow. |
| `AstralWisp` | Standard (small body) | Small, fast native of the Astral Plane. Floats, so the walk can be a bob. |
| `AstralStalker` | Standard | Hunter native to the Astral Plane. Tougher than real-world enemies. |
| `WildBoar` | Standard | Wild animal. Drops animal parts. A four-legged walk, and a charge for its attack. |
| `Traveler` | Standard | Traveling merchant met as a friendly road encounter. Idle and walk. |
| `Enemy` | Standard | Grey fallback used for any enemy without its own art. The game tints it. Optional. |
| `Npc` | Standard | Plain fallback townsperson for anyone without their own art. Optional. |

### Townspeople in the demo

These stand in place and play their idle animation facing down. Give them idle and walk.

| Name | Body | Description |
|---|---|---|
| `Maren` | Standard | Sister Maren, a Monastery psion who greets the player. |
| `Warden` | Standard | Road warden who guards a pass. Helmet and spear. |
| `Smith` | Large | Monastery smith who runs the gear upgrader. |

### Story characters not in the game yet

They aren't placed in the game yet, but these sheet names will be picked up the same way once they are.

| Name | Body | Description |
|---|---|---|
| `Niles` | Standard | Niles Alverne, a transmutation wizard and romance option. Other wizards call him Professor Pleurodeles because he's obsessed with one particular axolotl, so the axolotl should be with him. Notices the first use of Compel. **(Rest of his look undefined.)** |
| `Lilith` | Standard | A demon who can be a contact or a superboss, fought in her house, which turns hellish and grows when the fight starts. **(Undefined.)** |
| `Andramalech` | Large | Demon boss of the demon village, behind the plot to replace the villagers. Waits alone in town at stage 4. **(Undefined.)** |
| `Villager` | Standard | Ordinary demon-village resident. Make a few variations. |
| `ReplacedVillager` | Standard | A demon wearing a villager's face. Nearly the same as a villager, with one small wrong detail (the doc's example: a shopkeeper who waves with the wrong hand). |
| `Stablehand` | Standard | Villager attacked behind the stables. Needs a hurt animation. |
| `VampireCouncilorA`, `VampireCouncilorB` | Standard | The two vampire councilors from the castle, a couple. Both can be recruited and romanced. **(Undefined.)** |
| `LazyLich` | Standard | Undead merchant who wants the Vampire King dead. Sells goods and identifies relics at the Monastery. **(Undefined.)** |
| Others | | The Elder Grand Master, the Champion, trainees, the Vampire King, the Captain of the Knights, the Grand Champion and the other romance characters are named in the doc but not designed yet. |
| `Dagon` (superboss) | 256x256 or larger | The doc describes it in detail. Material form: a huge aquatic creature with a humanoid upper body and finned serpent tail, four arms (two large webbed, two smaller), short tentacles, a deep-sea fish head with gills and a crown-like fin crest, dark blue-green skin with grey underside, scales and small glowing markings, slow deliberate motion. Astral form: no fixed anatomy, interlocking limbs, spines, ribs, eyes and mouths around empty space, partly see-through, in near-black, muted violet, dark blue and pale ivory, with parts that move, vanish and reappear on their own. |

## 4. Tiles (32x32)

Each tile is a full 32x32 square that repeats seamlessly. Edges and corners that blend two tiles aren't supported yet.

**Folder:** `Assets/Overworld/Art/Tiles/Kingdom/`

| File | Description |
|---|---|
| `grass.png` | Dusk grass, the main ground. |
| `grass2.png` | A grass variation with clover or moss, mixed in to break up repeats. |
| `flowers.png` | Grass with small flowers. |
| `path.png` | Packed earth road with a little gravel. |
| `sand.png` | Sand. |
| `wall.png` | Stone wall seen from above at an angle: a lit cap on top and the wall's face below. Blocks movement. |
| `stone_floor.png` | Flagstones for the Monastery and town. |
| `wood_floor.png` | Wooden floorboards for interiors. |
| `water.png` | Still water reflecting the evening sky. Blocks movement. |
| `trunk.png` | The foot of a tree, with roots. Blocks movement. |
| `canopy.png` | Dense leaves drawn over the player, on the layer above characters. |
| `bush.png`, `rock.png`, `fence.png` | Objects on a transparent background, sitting on the bottom of the 32x32 square. |

**Folder:** `Assets/Overworld/Art/Tiles/Astral/`

| File | Description |
|---|---|
| `ground.png` | Violet stone floor of the Astral Plane. |
| `ground2.png` | The same floor with a glowing rune carved into it. |
| `path.png` | A seam of light running through the stone. |
| `wall.png` | Dark stone wall split by glowing crystal veins. Blocks movement. |
| `void.png` | The starry void at the edge of the walkable area. |

## 5. Props

**Folder:** `Assets/Overworld/Art/Props/`. Any size. The game stands each prop on the middle of its bottom edge. The sizes below fit the 32-pixel grid.

| File | Size | Description |
|---|---|---|
| `crate.png` | 32x32 | Wooden crate the player can lift and throw with Telekinesis. |
| `lootbag.png` | about 24x20 | The bag a defeated enemy leaves behind, holding its drops. |
| `cart.png` | 64x48 | Cart blocking a side road in the capital, lifted with Telekinesis II. |
| `chest.png`, `chest_open.png` | 32x32 | Treasure chest, closed and open. |
| `anvil.png` | 32x24 | The smith's anvil, the gear upgrader. |
| `barricade_wood.png`, `barricade_stone.png`, `barricade_metal.png`, `barricade_psycrystal.png` | 32x32 | Barriers broken with Project, from weakest to hardest: wood, stone, metal, psycrystal. |
| `rift.png` | 32x48 | A tear into the Astral Plane. Stepping through switches planes. |
| `checkpoint.png` | 32x48 | Respawn point, a shrine the player touches. |
| `clocktower.png` | 64x96 | The demon village's clock tower. Its small face shows the time of the current village stage. |
| `brazier.png`, `crystal.png`, `pillar.png`, `pillar_broken.png` | any | Ruin dressing from your references. Not placed in the demo yet. |

**Moving props:** a prop can have a looping animation in `Art/Fx/<prop>_anim.png`: its frames side by side, each the same size as the prop's own picture, standing on the same bottom-middle point. The game plays it at 8 frames a second for `rift`, `checkpoint`, `brazier` and `crystal`.

## 6. Icons (32x32)

**Folder:** `Assets/Overworld/Art/Icons/`. Shown in menus and the HUD, so make them readable at small size. A dark outline helps.

| Files | Description |
|---|---|
| `coin.png` | Gold. |
| `dissonant_prism.png` | The second currency, placeholder name Dissonant Prism: "A small, color-shifting crystal that seems to be the dominant currency of the Astral Plane. When your mind focuses on it, the crystals seem unusually loud, and discordant." |
| `animal_parts.png` | Animal parts that vendors buy. |
| `relic_shard.png` | Relic, for example the Shard of Overwhelming Force. |
| `potion_health.png`, `potion_fury.png`, `potion_shadow.png` | Health, damage and stealth potions. |
| `focus_greatsword.png`, `focus_rapier.png`, `focus_ember.png` | Foci: a greatsword, a rapier and a fire focus. |
| `ring.png`, `necklace.png`, `circlet.png`, `boots.png`, `cloak.png`, `belt.png` | Magic item slots. |
| `power_push.png`, `power_pull.png`, `power_crush.png`, `power_aegis.png`, `power_teleport.png` | Telekinesis and Astral Shaping powers: Push, Pull, Crush, Aegis (a shield), Teleport. |
| `power_mind_spike.png`, `power_sleep.png`, `power_stagger.png`, `power_charm.png`, `power_mass_havoc.png` | Telepathy powers: Mind Spike, Sleep, Stagger, Charm, Mass Havoc. |
| `explorer_mind_reading.png`, `explorer_telekinesis.png`, `explorer_project.png`, `explorer_compel.png` | Explorer powers. Give them a look of their own so they read apart from combat powers. |

## 7. Effects

**Folder:** `Assets/Overworld/Art/Fx/`.

| File | Size | Description |
|---|---|---|
| `projectile.png` | 16x16 | A psionic bolt. Draw it white or very pale: the game tints it per power. |
| `mote.png` | 4x4 | A spark used in power effects, also pale for tinting. |

These are horizontal strips of square frames (frame size = strip height). The game plays sword_arc on weapon swings (not telekinetic punches), psionic_cast on every power, hit_spark where a hit lands, and plane_shift when the player moves between planes:

| File | Frame | Frames | Description |
|---|---|---|---|
| `sword_arc.png` | 96x96 | 4 to 6 | The glowing arc of a weapon swing, drawn for a swing to the right. |
| `psionic_cast.png` | 96x96 | 4 to 6 | Energy gathering in a hand and bursting. |
| `hit_spark.png` | 32x32 | 4 | A flash where a hit lands. |
| `plane_shift.png` | 96x96 | 6 | The shimmer when the player moves between the real world and the Astral Plane. |

## 8. UI

**Folder:** `Assets/Overworld/Art/UI/`.

| File | Size | Description |
|---|---|---|
| `circle.png`, `ring.png` | 128x128 | The phone's touch buttons: a filled circle and a ring. Draw them white or pale grey: the game tints them. |
| `clock_stage1.png` to `clock_stage4.png` | 256x256 | The inspect-clock close-up of the village clock, one per story stage. The hands differ in width: hour hand thickest and shortest, minute hand medium, second hand thinnest and longest. Stage 3 reads 3:33. Stage 4 has all three hands on 6. **Stages 1 and 2: times not decided yet.** The inspect-clock screen isn't built yet. |

The health, stamina, ability and currency displays are drawn by code for now, so they need no art yet.
