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
- Ties to the doc: "In the demon village, successive events replace more residents while the problem
  remains unresolved." Story stages can be StoryFlags (e.g. Village_Stage1..4) that set the clock and
  which residents appear.
