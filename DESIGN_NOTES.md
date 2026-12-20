# Designer notes

Notes from the lead designer that aren't in the design doc yet. They're decisions to build toward;
anything still undecided stays in OPEN_QUESTIONS.md.

## Gear economy and drops (Dec 18) - built into the data
- Gear is mostly found. Gear upgraders stand at set spots in the world and are the main currency sink.
- Gold upgrades random equipment (and found equipment early on). Special drops upgrade with the second
  currency, placeholder name **Dissonant Prism**: "A small, color-shifting crystal that seems to be the
  dominant currency of the Astral Plane. When your mind focuses on it, the crystals seem unusually loud,
  and discordant." (Not "Astral Prism": too many things already carry the Astral prefix.)
- Most mobs drop at least some currency, though not all. Bandits drop coin. Animals drop generic
  "Animal Parts" that vendors buy for a little. Ulum usually drop no coin, only the second currency.
  Both currencies also come from chests and quest rewards.

## Characters (Dec 18)
- The transmuter romance character is **Niles Alverne**. Other wizards call him **Professor Pleurodeles**
  because he's obsessed with using one particular axolotl. (The newt/axolotl mismatch is an intended joke.)

## The demon village and the clock (Dec 18) - not built yet
- Progressing the main story has cut-offs that mimic time passing. With each stage, more villagers are replaced.
- The village clock is the key hint that time is moving.
- **Stage 3** is the last chance to stop **Andramalech's** plot before all the villagers are gone.
  The clock reads **3:33** then (3:33 am is said to be the height of demonic activity).
- **Stage 4** is the failure state, if the player doesn't stop him before then, either by beating him or by
  stopping the portal through a quest chain. Everyone else is gone: the replaced villager demons have left
  and Andramalech is the only one in town, waiting there for the player. The clock's hour, minute and
  second hands all point at 6.
- In each time stage, different people are around the clock.
- **Inspect clock:** a feature that shows a bigger version of the clock on screen so the time is easy to read.
  The hour, minute and second hands have different widths, so it's clear that all three are on 6 in stage 4.
- **Behind the stables (creepy interaction):** the player finds two already-replaced villagers in the
  middle of killing a third, the stablehand. The player can intervene in a couple of ways. Attacking makes
  them call the guards (this doesn't make the player a criminal; it's for immersion). If the player doesn't
  crowd-control or otherwise stop them, they go for the stablehand first. If he dies, in either case, he's
  replaced, and in a later time stage "he" is in the stables as if nothing happened.
- Ties to the doc: "In the demon village, successive events replace more residents while the problem
  remains unresolved." Story stages can be StoryFlags (e.g. Village_Stage1..4) that set the clock and
  which residents appear.

## Lilith's boss fight (Dec 18) - not built yet
- The fight happens in her house. When it starts, the room turns hellish and grows bigger.
- Her house is exactly the same in the real world and on the Astral Plane.
- The player is stronger on the Astral Plane thanks to psionics: a flat +25% damage.
  (The game already uses x1.25 for this in GameBalance.)
- If the player starts the fight on the Astral Plane, she comments on it and pulls them back to the real
  world, where it's even.
- **Undecided, two options:**
  1. A hidden anchor in the room that the player can find and destroy to return to the Astral Plane, as a
     reward for finding it (inspired by a similar mechanic in another RPG; the version here should be its own).
  2. Simply no Astral buff in this fight.

## Art size (decided Dec 19)

The designer chose to redraw the art at 32 pixels to match her style references (dusk palette, deep violets,
warm fire glow, glowing crystals, mossy ruins). The spec changes from the design doc's 16 px:

- Tiles 32x32 at 32 pixels per unit, so one tile is still one world unit and map layouts are unchanged.
- Characters 32x48 (big bodies 36x52), still four directions, two walk frames and an attack pose.
- Pixel Perfect Camera at 640x360 (was 320x180), 32 assets PPU; the camera shows the same area of the world.
- Icons 32x32, clock faces and touch buttons 128x128.

## Player movement: run, not walk (decided Dec 19)

- The player keeps the full speed of 5 tiles (160 pixels) a second, and moves with a run.
- Art: `Player_run.png`, 8 frames at 14 a second, about 46 pixels per step (ART_SPEC.md "Run, frame by frame").
- The game plays `_run` at 3.5 tiles a second or faster when a character has that sheet, and `_walk` for slower moves (the stick pushed part way, stepping during a swing). Without a run sheet it walks, as before.

## Faction colours, outlines and Dagon's forms (lead designer, Dec 19) - recorded, not built

- Faction colours: psionicists blue, undead sickly green, vampires crimson, demons black, Winter Court fae soft pastel pink. Hex values (shadow, midtone, highlight) are in ART_SPEC.md "Faction colours and outlines".
- The psions colour row is for psionic spell effects (the reference sheet labels it the protagonist's).
- Normal outline: faint gray, 1 px. Demons keep that while hidden; once revealed their outline turns black and 2 to 3 px wide so they look wrong.
- Outline timing: ordinary units' outlines move with the body; an Ulum's outline follows 0.2 s behind; Dagon's outline in the Astral Plane moves 0.4 s ahead.
- Dagon looks relatively normal in the real world and very strange in his Astral true form. More notes from the lead designer are still to come; the Google Doc already describes both forms.
- Reference sheet also gives psionic light palettes (protagonist, Astral Plane, runes), psycrystal look (milky white, pale blue cloudy interior, broad base, one tall spire) and proposed vampire court palettes.
- Decided Dec 19: the normal outline is faint gray, 1 px (replaces the art spec's dark violet #120a20). Existing sheets with dark violet outlines need recolouring by the artist.
- Open (not settled): psionics astral blue vs the spec's violet and cyan; white psycrystals vs the current violet ones; vampires crimson vs the Google Doc grouping them under Undead (green) - which colour the Lazy Lich uses; colours for Ulum, the Kingdom, Knights, volcano tribe, Monastery psions and minor factions; whether the colour is outline only or also clothing and magic; lagging or leading outlines need the game to draw outlines separately from the sprite (not built).

## Reference palettes: Astral Blue kit, the capital gate, the volcano tribe (lead designer, Dec 19) - recorded, not built

- Astral Blue pixel kit: three 5-colour ramps (outline, shadow, glow, light, core), the same as the psionic light palettes: 04+06 psionics/protagonist, 06+09 Astral Plane, 04+05 runes and enchantments, with small star and ring studies (reference only). Hex values in ART_SPEC.md.
- The capital gate and Kingdom colours: three styles with guard and gate colours for each. Decided Dec 19 (lead designer): all three are used. 01+02+06 green roofs and warm limestone = the default colouring of the capital. 01+04 timber beams and weathered copper = wooden buildings outside the capital; its teal is a once-brighter green washed out by wear, tear and cheaper dye. 03+08 pointed arches and hanging gardens = the armour of the capital's elite knights.
- The volcano tribe: five faction colour options (barkcloth and ochre; basalt and ember; reef and coral; scarlet and gold; obsidian and shell), six colours each. Open: which one.
- The kit points psionics, runes and the Astral Plane toward blue; still open against the spec's violet and cyan and the violet Astral maps.

## Dagon's look: mood references (lead designer, Dec 19) - recorded, not built

- The lead designer is drawing both forms; the final look waits on that art. The reference images were found online, so they are not in this repo and won't ship.
- Real-world form (reference): gaunt green-grey sea creature, humanoid upper body with an eel-like tail, long spindly limbs, fins on the arms and back, head tendrils, glowing eyes, murky teal underwater light.
- Astral true form (reference): a towering mass of many eyes and faces in saturated reds, oranges and greens, dwarfing a tiny figure at its base.
- Open: the Google Doc gives the true form near-black, muted violet, dark blue and pale ivory, while the reference is red, orange and green. The doc's real-world form also has four arms and a deep-sea fish head.

## Elemental planes (lead designer, Dec 19) - recorded, not built

- The elemental planes are procedural, in the mystery-dungeon style (the genre only, with nothing taken from any existing game). They are not roguelite.
- The roguelite system is kept for the endgame after the final boss, in the Astral Nexus.
- Mission boards send the player into the planes for companion gifts, randomized items of higher quality than normal drops, and the crystal currency.
- Open: the designer calls the currency "dissonant crystal"; the placeholder name so far is "Dissonant Prism", and the Google Doc leaves it open ("Crystal currency, name open").
- A bigger writeup from the designer is coming.

## Elemental Rifts (lead designer writeup, Dec 19) - recorded, not built

Each of the four elemental rifts leads to a procedurally generated, multi-floor dungeon with its own environmental mechanics, enemy populations, loot tables and secrets.

| Rift | Location | Environmental mechanics |
|---|---|---|
| Air | Northern capital | Wind currents, floating islands, electrical storms, knockback |
| Earth | Southern desert | Collapsing tunnels, destructible walls, buried chambers, earthquakes |
| Fire | Eastern volcano | Lava flows, eruptions, spreading fires, explosive terrain |
| Water | Western tundra | Changing water levels, freezing surfaces, currents, unstable ice |

- The capital's perpetually pleasant spring breeze comes from the Air plane, an apocalyptic realm of hurricanes and lightning storms.

**Dungeon structure.** Each dungeon has a set number of floors; the floors themselves are generated. Example 20-floor dungeon:

| Floor | Contents |
|---|---|
| 1-4 | Randomized floors |
| 5 | Guaranteed landmark or special encounter |
| 6-9 | Randomized floors |
| 10 | Handcrafted chamber and checkpoint |
| 11-14 | Increasingly dangerous randomized floors |
| 15 | Guaranteed special encounter |
| 16-19 | Deep elemental territory |
| 20 | Handcrafted final chamber |

Predetermined rooms can also have a chance to appear on randomized floors: hidden merchants, treasure vaults, rare enemy lairs, ancient ruins, stranded adventurers, environmental puzzles, entrances to secret floors, extremely rare encounters.

**Not roguelite.** Enter with existing equipment and abilities; earn normal experience; keep discovered equipment and currency; keep permanent progression; resume from checkpoints on death; a fresh dungeon is generated only when deliberately starting a new expedition; no temporary build selection or mandatory run-specific upgrades.

**Quest board.** A notice board at the Monastery where requests about the elemental planes periodically appear. The player can accept several requests for the same dungeon at once. Examples:

| Request | Objective |
|---|---|
| Missing Expedition | Rescue an archaeologist stranded on Earth floor 7 |
| Unusual Specimen | Defeat a rare elemental on Fire floor 12 |
| Lost Property | Recover a merchant's missing belongings on Air floor 4 |
| Research Materials | Collect five pieces of exceptionally dense elemental ice |
| Escort | Accompany a researcher to a particular landmark |
| Extermination | Eliminate a designated group of invasive creatures |

Companions periodically post requests that fit their interests: the Lazy Lich wants an exceptionally rare magical material; Professor Pleurodeles wants a living specimen of a creature with unusual regenerative abilities; the Captain of the Knights needs someone to recover a missing patrol.

Open: floor counts per rift (20 is an example); the currency's name (dissonant crystal vs placeholder Dissonant Prism).

## Dagon's fight and concept art (lead designer, Dec 19) - recorded, not built

- The real-world (prime material) form should read as the classic Lovecraft Dagon. When the fight seems over, the astral anchors shatter and he flees to the Astral Plane. Following him there reveals his true form, which has the outline weirdness, while space breaks down. The designer has more ideas for conveying that.
- He is the hardest enemy and the final superboss, so not an immediate priority.
- Concept art by the lead designer (confirmed Dec 19), in `ConceptArt/Dagon/` (dagon-prime-concept.png, dagon-astral-concept.png; concept art only, not game assets): prime form is a dark teal-blue fish-man with a crown of fins, yellow eyes, two large clawed webbed arms and two small arms, scaled shoulders, a pale striped belly, a serpent tail and glowing green markings, in murky underwater light. True form is a broken, many-eyed mass of bone spines, toothed mouths, scaled teal coils, clawed limbs and see-through violet parts against violet space.
- The concept art uses violet, bone ivory and teal, like the Google Doc's astral palette. This violet, bone and teal palette is the designer's direction for Dagon (Dec 19), not the red, orange and green online reference.

## Lilith's three forms (Dec 19 art pack) - not built yet
- The designer drew three forms of Lilith, each with idle, walk, run, attack, cast and hurt sheets plus black-outline revealed versions:
  - Form 1: small pale woman with long living hair and a winged shadow. This is the default, so `Sheets/Lilith/` is a copy of it and the game shows it now.
  - Form 2: the tall, lanky, hunched form with long arms and fingers (the sheets the game showed before this pack).
  - Form 3: a feral form with hair exploding into tendrils, clawed, scuttling run and a claw and hair-lash attack.
- Files: `Art/Sheets/LilithForm1|2|3/` and `Art/Sheets/Revealed/LilithForm1|2|3/`.
- The game can't swap forms yet: that needs the boss fight's phases (not built).
- Lead designer (Dec 19), Lilith's three stages:
  1. Before the reveal she seems totally human, like the other demons. No sheet for this human Lilith exists yet.
  2. After she reveals she is a demon, in her house: the small pale woman (Form 1, the top-left drawing in the designer's image).
  3. The monstrous form is her combat form.
- Nicole (Dec 19): the combat form is both monstrous sheets, in phases (Form 2 tall lanky and Form 3 feral).
- OPEN: the order of the two phases and what switches them. If the fight gets built before that's decided, the placeholder order is Form 2 first, then Form 3 (not confirmed).
- Form 1 stays the default in `Sheets/Lilith/` for now. Once a human pre-reveal Lilith sheet exists, that becomes the default instead.

## Power ranking (lead designer, Dec 19)
- The king of hell manifested in the real world is comparable to Dagon.
- In hell he is comparable to the gods or the Ulum Emperor.
- OPEN: who the king of hell is.

## Why the world is so unstable (lead designer, Dec 19)
- Even next to ordinary fantasy worlds, this one is very unstable, because so many different horrors live in it at once.
- The evil factions explicitly hate each other even more than they hate everything else. Their natures don't mix:
  - The Ulum can't reproduce in demons or undead.
  - Demons can't possess the Ulum or the undead as hosts.
  - Demons and the Ulum can't be reanimated or turned into vampires.
- The Ulum would step in to stop any apocalypse-level event, because organics are literally livestock for their reproduction.
- That also gives a specific reason why the gods don't act more directly against the Ulum as multiversal invaders.
- Heaven and hell have a pact of indirectness only, so the gods can't simply wipe out the demons. The Ulum are under no such obligation.

## Evil factions in random encounters (lead designer, Dec 19) - not built yet
- When a random encounter spawns, Ulum, undead and demons are hostile to each other.
- Ulum and demons go for each other first, even over attacking the player.

## The desert's extinct race and the Ulum's arrival (lead designer, Dec 19)
- The archaeologist in the desert has a mystery: were the extinct race clerics or psions? The answer is both. To them, mastery of the mind and of reality was the best way to worship their deity.
- The Ulum can't reproduce in psionically awakened beings, so they exterminated that race as an unnecessary risk.
- One of the superbosses is a shade of that race's deity, now forgotten and starved of worshippers.
- The gods didn't know about this extermination when they all signed off on giving the Ulum access to the world.
- The mystery of what the Ulum are is tied to how they arrived in the first place. The first hints come on the player's first trip to the desert.
- Link worth noting (not settled): the protagonist is a psion, and the Ulum can't reproduce in psionically awakened beings.

## Why the world still uses swords and castles (lead designer, Dec 19)
- Human civilization is only about a thousand years old.

## Lead designer notes, Dec 20: feeling grounded in the world
The town looks good; it still feels a little like moving across a background picture. The two biggest causes: where you can walk, and how your feet move over the ground. Mockups: a Monastery courtyard with a big tree on the left, a building with steps at the top, a compass rose in the paving, low walls with flowers and a gap in the south wall; props version has stacked crates and barrels and a pot by the tree, a lone crate, a bench with a cloth and jug, a weapon rack and two archery targets at the back, two straw dummies on the right, and a cart with a barrel at the front right (the Telekinesis rank test).

1. **Training ground as the test area** (built): the Monastery Courtyard's open yard on the left (`training:` in its section.txt). A test menu (F2 or the Test button; Editor, development builds, or the web page opened with `?test=1`) spawns an enemy, a group of three, a stationary target, a person with a line of talk and a separate surface thought, light, heavy and secured crates and a cart; sets the level and Telekinesis rank; refills health and stamina; resets cooldowns; clears what it spawned; resets the yard to its starting layout. It uses the game's own prefabs and code. Nothing is saved (the game has no save yet), so test changes can't reach a campaign. Abilities, equipment and relics are in the utility bar's existing test tools (Tab).
   - Quick test: spawn a person and two crates, read the person's mind, talk to them, then reset twice. The yard should come back to its starting layout each time.
2. **Paint, separate or place:** paint pavement, grass, terrain and wall details into the map; separate trees, fountains, awnings and lampposts (they cover the player); place crates, barrels, pots, tables, chairs, loose rocks and carts as reusable objects with their own sprite, collider, shadow and interaction settings, so a crate in the street can be thrown like any other crate. Code: map `props/` folder (MAP_SPEC.md); loose objects come from markers.
3. **Collision at the feet** (built): walking uses a small capsule around the feet; combat keeps its own hit checks. A full-size collision.png is now read in quarter tiles, for exact trunk, fountain and wall-face footprints; stairs and the tunnel stay open. Dashes use continuous collision, so they stop at thin walls.
4. **In front of and behind** (code ready, needs art): Y sorting is on (custom axis 0,1,0 on the 2D renderer), with pivots at the feet. A trunk or lamppost painted into the ground can't hide the player, so each one needs its own picture in `props/`.
   - Quick test: circle the tree and a lamppost both ways; the character covers them on the near side and goes behind them on the far side.
5. **Grounded walking** (built): the walk and run play at a rate matched to real speed (measured from the body's movement), with an idle threshold, so feet don't slide and walking into a wall stops the cycle. Dodge and attack keep their own timing. Soft contact shadows under characters and loose props.
   - Quick test: watch one boot against one cobblestone; while planted it stays on that stone. Walk into a wall holding the key; the cycle stops.
6. **Telekinesis rules** (built): look-alike objects follow the same rules. Each liftable has a weight, a minimum rank, secured or not, and durability. One check (`GetLiftStatus`: Ready, TooHeavy, Secured, AlreadyHeld, NotReady) serves targeting, pickup and the aim hint; walls between the player and the target block it. Lifted things rise with their shadow left on the ground; setting one down (Interact while holding) puts it back at the last clear spot if it's in a wall. The cart needs Telekinesis 2. Secured objects need visible brackets or straps in their art. "Gravitational Center" isn't built yet; it will use the same check.
   - Quick test: lift either crate, cancel, lift it again and throw it at a target. Try the cart at rank 1 and again at rank 2. Check that moving it opens the path.
7. **Light to match the map** (built): warm-light and shade spots tint characters and loose objects near lanterns and under trees, blending in and out; the painted map isn't lit twice. Markers: peach `#FFC080` warm, slate blue `#304060` shade. The training yard has one of each.
   - Quick test: walk from the tree to the lantern and back with a person nearby; both characters change together and the painted glow isn't washed out.
