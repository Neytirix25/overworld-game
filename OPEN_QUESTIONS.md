# Open design points

Nothing here is settled. Each has a placeholder so the game runs; change the value in the named asset.

## Marked open in the design doc
1. **Power ranks:** how many ranks each power has, and how ranks split between level requirements, world
   discoveries and talent points. Placeholder: 1-2 ranks per power. (`Data/Powers/*`)
2. **Cooldown Reduction and Critical Chance:** where diminishing returns start and the hard caps.
   Placeholder: 20% threshold, half value past it, caps 40% CDR / 50% crit. (`GameBalance`)
3. **Martial Psionics:** the remaining weapon talents, exact shield bonuses, how fast martial points come.
   Placeholder shield node: +15 armor and -10% attack speed at rank 1, penalty gone at rank 2, +5 armor and
   Shield Slam at rank 3 (rank 3 is the doc's proposal). (`MartialTalents` on the Player prefab)
4. **Random loot:** item level offsets per rarity, extra rarities, drop ceilings. Placeholder: Common -3,
   Uncommon -1, a Rare tier at +0, random drops capped at item level 45. (`GameBalance`)
5. **Explorer powers:** the doc wants 6-8; four exist. Should Levitate be an explorer power instead of combat?
6. **Encounter rates per zone:** placeholder 0% Monastery, 25% road, 80% Astral; friendly share 20% on the road;
   30 s cooldown after a hit; +5% per missed roll. (`Data/Zones/*`, `GameBalance`)
7. **Mind Reading perk to see a creature's level:** not built until you decide.
8. **Recollections journal extension** (people, creatures, places, names that change as you learn): not built.

## From the main designer's notes
9. **Romance NPCs:** concepts not written down yet. None are in the game. Any that get built stay original characters.
   - Named so far: the transmuter is **Niles Alverne**, whom other wizards call **Professor Pleurodeles**
     because of his obsession with one particular axolotl (lead designer, Dec 18). The rest of his design is open.
10. **Zone level ranges:** placeholder ranges on the three demo zones only.
11. **Quest connections:** waiting on the designer's notes.
12. **Second currency name:** using the designer's placeholder "Dissonant Prism" (`Scripts/Items/CurrencyInfo.cs`).
13. **Upgrade costs:** placeholder 50 gold + 30 per level, 1 prism + 1 per level, max +10. Which upgraders take
    gold work vs prism work, and where they stand. (`GameBalance`, `GearUpgrader`)

14. **Lilith's fight:** a hidden anchor to destroy so the player can return to the Astral Plane, or simply no Astral buff in that fight. See DESIGN_NOTES.md.

## Doc sections still to write
Protagonist, zones, factions (only the Ulum are named; the other demo factions are placeholders), Ulum lore,
major NPCs, full talent trees.

## Numbers the doc doesn't give (my defaults, tune freely)
- Astral Plane: the lead designer set the player's bonus at a flat +25% (Dec 18), applied as x1.25. Astral natives' x1.5 health is still my default.
- Critical hits: 5% base chance, x1.5 damage. Armor: damage x 100 / (100 + armor).
- XP to next level: 100 x level^1.5. Enemy scaling: +10% health and +8% damage per level.
- Telekinesis: lift limits 2 / 6 / 15 / 40 weight by rank (the demo cart weighs 5, so it needs rank 2);
  +10% telekinetic damage per rank; throw damage 6 + 8 x object size; 4 s before the same creature can be grabbed again.
- Mind Reading: +10% telepathy damage per rank.
- Keys the doc doesn't name: Q/E quick utilities, Tab utility bar, F interact, Z/X/C consumables, L level-up.
- Melee aims toward the cursor (GameBalance can switch it to facing direction).
- Dodge: speed 11, 0.22 s long, 0.18 s of invulnerability.
