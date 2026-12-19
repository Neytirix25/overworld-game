# Overworld: psionic pixel-art action RPG (Unity 2D URP, C#)

**Status: UNTESTED.** Written in the cloud, where Unity can't run. The scripts compile against
stand-ins for Unity's API, but nothing has been opened in Unity yet. Expect a first round of small fixes.

Built from the "Overworld Game" design doc plus the main designer's notes on gear and drops.
Every number from the doc is a starting value; anything the doc leaves open is a labelled placeholder
(see `OPEN_QUESTIONS.md`). Nothing open has been settled. The lead designer's extra notes are in `DESIGN_NOTES.md`.

## Set it up on your PC (about 10 minutes)

1. **Unity Hub > New project > "Universal 2D"** template, **Unity 6 LTS (6000.0 or newer)**.
   The template sets up URP with the 2D renderer, Tilemap and the 2D sprite tools.
2. Copy the **`Assets/Overworld`** folder from this package into the new project's `Assets` folder.
   Don't copy `Packages/`: the template's own package versions are the right ones for your Unity.
3. In Unity: **Window > Package Manager > Unity Registry**, install:
   - **Input System** (say Yes when it asks to enable the new input backends; Unity restarts)
   - **Cinemachine** (version 3.x)
4. Wait for scripts to compile. If the Console shows red errors, copy them to me.
5. Menu bar: **Overworld > Build Everything**. It sets sorting and physics layers and the Y-sort axis,
   draws placeholder art, creates all the data assets and prefabs, and builds `Assets/Overworld/Scenes/Demo.unity`.
6. Press **Play**.

## Controls (doc's proposed scheme; keys marked * are placeholders)

| Action | Key |
| --- | --- |
| Move / dodge | WASD / Shift (dodge is the only thing that costs stamina) |
| Light / heavy melee | Left / right mouse (aims at the cursor, snapped to 4 directions) |
| Combat powers | 1-4 (Push, Mind Spike, Crush, Teleport) |
| Ultimate | 5 (Mass Havoc) |
| Utility quick slots* | Q (Telekinesis) / E (Mind Reading) |
| Utility bar* | Tab (assign Q/E, test ranks, test tools) |
| Optional utility hotkey example* | R (Project) |
| Interact* | F (talk, open chests, gear upgrader) |
| Consumables* | Z health / X combat / C utility (each category has its own 90 s cooldown) |
| Level-up menu* | L (pick two different stats, +1% each) |

## Phone controls

On a phone or tablet (and only there) the game shows touch controls: a joystick on the left; Attack,
Heavy, Dodge, Q, E, Use, Ult and powers 1-4 on the right; HP/Fury/Tonic above the joystick; Menu and Lvl
at the top. There's no cursor on a phone, so aiming picks the nearest enemy, or else the nearest thing you
can lift, read, compel or break in front of you. Held upright, the game pauses and asks you to turn the
phone sideways. To preview the touch layout on PC, tick **Show In Editor** on the "Touch Controls" object
and use Unity's Device Simulator (Window > General > Device Simulator).

## Web build for testing on a phone

The test page is GitHub Pages, published by the **Web test build** workflow (`.github/workflows/web-test.yml`)
on every push to main, or from **Actions > Web test build > Run workflow** (works from the GitHub app or
mobile browser). In **Settings > Pages**, set **Source** to **GitHub Actions**.

### Build from your phone (after a one-time setup on your PC)

The workflow builds the game in the cloud with [GameCI](https://game.ci/docs/github/activation/) once:
1. **The repo is a full Unity project:** follow "Working from the repo" below and push `Packages` and
   `ProjectSettings`.
2. **Unity secrets are set** (Settings > Secrets and variables > Actions > New repository secret):
   - `UNITY_LICENSE`: the text of your license file. In Unity Hub, sign in, go to Preferences > Licenses >
     Add > Get a free personal license. Then open `C:\ProgramData\Unity\Unity_lic.ulf` (Windows) in Notepad
     and paste all of it. After copying it, sign out of Unity Hub so the license seat is free for the cloud.
   - `UNITY_EMAIL` and `UNITY_PASSWORD`: your Unity account login.

After that, every push (including fixes) rebuilds the page, and you can rerun it from your phone.
The first cloud build takes the longest (often 20-40 minutes); later ones reuse a cache.

### Build on your PC instead

1. In Unity Hub: **Installs > your Unity 6 version > Add modules > Web Build Support**.
2. In Unity: **Overworld > Build Web Test (for phones)**. It builds into `docs/`.
3. Commit and push `docs`. Without the Unity secrets, the workflow publishes `docs` as it is.

Either way, anyone with the page's link can open it.

## Working from the repo

The repo holds `Assets/`, `Packages/manifest.json` and a starter `ProjectSettings/` (Unity 6000.3.28f1, Unity 6.3 LTS, the version the cloud build uses). Opening the folder in Unity Hub with that version works; Unity fills in the rest of the settings. The steps below are the other way, from Unity's own template. To make your Unity project and the repo the
same folder (so your changes can be pushed):
1. Create the Universal 2D project as above (step 1).
2. Clone this repo with GitHub Desktop (File > Clone repository).
3. Copy the new project's `Packages` and `ProjectSettings` folders into the cloned folder.
4. In Unity Hub: **Add > Add project from disk** and pick the cloned folder. Install Input System and
   Cinemachine if asked, then commit `Packages` and `ProjectSettings` too.

## Things to try in the demo

- **Monastery Courtyard** (home base, no encounters): talk to Sister Maren (F), read her mind (E).
  Raise Mind Reading to rank 2 in the utility bar (Tab) to hear her secret. Bring gear to the Smith (F).
- Walk **east** to the **Road to the Capital**: the camera scrolls smoothly at the section edge and an
  encounter roll happens (top-right shows the chance, roll and result). Walk back and forth to see misses,
  hits, the cooldown and the pity bonus.
- Pick up a crate with **Q** (Telekinesis), click to throw it. Try the **cart** in the wall gap: it needs
  Telekinesis rank 2 (Tab > rank +). Behind it: a mindless Clockwork Sentinel (Sleep and Charm fail on it)
  and a psycrystal barricade (Project rank 4).
- Break the wood and stone barricades with **R** (Project rank 1, then 2).
- Grab a bandit with Telekinesis: it keeps attacking while held. Turn on Choking Grasp in Tab > Test tools.
- Equip the **Shard of Overwhelming Force** (Tab > Test tools): thrown objects do double, the heavy
  Telekinetic Fist hits for +500% but goes on a 4-second cooldown that CDR can't shorten.
- Swap Foci (Tab > Test tools): Greatsword and Rapier change your moveset; Ember keeps your default and turns it to fire.
- Step into the **rift** in the courtyard's north-east to cross to the **Astral Monastery**: its own palette,
  color grade and drifting motes, frequent encounters, and you deal more damage there.
- Die on purpose: choose the last checkpoint or the start of the area. No other penalty.
- Toggle **Ulum aware** in Tab > Test tools to make Ulum parties far more common on the road.

## Where things live

```
Assets/Overworld/
  Scripts/Core         GameInput (controls), GameBalance (every tunable number), StoryFlags, enums
  Scripts/Stats        stat buckets (additive % + separate multipliers), leveling
  Scripts/Combat       health, stamina, damage, status effects, melee combos, weapon forms, martial talents
  Scripts/Powers       combat powers 1-4 + ultimate as data, effects (push/pull, area, projectile, status, teleport, aegis)
  Scripts/Explorer     Telekinesis lift/throw, Project + breakables, Mind Reading, Compel
  Scripts/Items        Foci, magic items, relics, consumables, equipment slots, wallet, gear upgraders
  Scripts/Loot         loot tables, item level rules, loot bags
  Scripts/Encounters   zones, factions, party templates, the encounter director
  Scripts/World        map sections + camera switching, Astral Plane look, rifts, checkpoints, respawn, chests
  Scripts/Characters   player controller, enemy AI, NPCs, 4-direction sprite animation
  Scripts/UI           play-test HUD (IMGUI, to be replaced by real UI), phone touch controls
  Editor/              the Overworld menu: setup, placeholder art, default data, demo scene, web build
Assets/WebGLTemplates/Landscape   web page for phone builds: full screen, landscape, rotate prompt
.github/workflows/web-test.yml     publishes the phone test page (cloud build or docs/)
  Data/                generated ScriptableObjects (tune these in the Inspector)
  Resources/           GameBalance and GameDatabase
```

## Art

**Making your own art:** ART_SPEC.md lists every file the game uses, with sizes, sprite sheet layouts and folders.

**Making your own maps:** MAP_SPEC.md says how to paint map sections (ground, overhead, collision and marker pictures plus `section.txt` in `Assets/Overworld/Maps/Real|Astral/<Section>/`). Once any exist, Build Everything builds the scene from them instead of the demo sections.

The art in `Assets/Overworld/Art` is the designer's own pack (Dec 19), made to ART_SPEC.md: character sprite
sheets in `Art/Sheets/<Name>/` (96x96 cells, 128x128 for large bodies, 256x256 for Dagon), 32x32 tiles for the
kingdom and the Astral Plane, props, 32x32 icons, effect strips, the village clock faces and touch buttons.
Build Everything cuts the sheets into animations. Sheets for characters not placed yet (Niles, Lilith,
Andramalech, villagers, the vampire councilors, the Lazy Lich, Dagon) are ready for when they are.

## Tuning and replacing art

- **Numbers:** select `Assets/Overworld/Resources/GameBalance` and edit in the Inspector. Powers, items,
  enemies, factions, zones and loot are separate assets under `Data/`. Re-running Build Everything keeps
  your edits (it only creates missing assets) but rebuilds the demo scene.
- **Art:** overwrite any PNG under `Assets/Overworld/Art/` with your own at the same size. Anything under
  `Art/` imports as crisp pixel art (point filter, no compression, 32 px per unit); `Art/Props` get a feet
  pivot for Y sorting, and sheets in `Art/Sheets` are cut into the animation sets in `Data/Animation/*Anim`.

## How the engine pieces fit the brief

- **Tilemap layers:** Ground, GroundDetail, Walls (collision, Y-sorted), Objects (Y-sorted), Overhead (always on top).
- **Y sorting:** custom transparency sort axis (0, 1, 0) on the 2D renderer; characters use a Sorting Group
  and feet pivot, so they walk in front of and behind walls, trees and each other.
- **Camera:** each map section has a Cinemachine camera confined to its bounds; the brain blends between them,
  so it follows the player and stops at section edges. Pixel Perfect Camera at 640x360, 32 PPU.
- **Input:** new Input System actions built in code (`GameInput`), ready for a rebinding menu later.
- **Data-driven:** powers, items, relics, factions, zones, encounter tables, loot and balance are ScriptableObjects.

## Known gaps (not built yet)

Dialogue system, quest journal (Recollections), Monastery restoration, companions and relationships,
save/load, real UI, vendors, transmog, Levitate and pits, the late-game power that pulls an enemy into the
Astral Plane, procedural dungeons, elemental planes and the endgame megadungeon.

## If something goes wrong

- **Red errors after installing packages:** usually a small API difference in your Unity or package version.
  Send me the Console text.
- **Pink sprites or effects:** the project isn't on URP. Start from the Universal 2D template.
- **No sorting by Y:** run Overworld > Steps > 1 again with the Universal 2D project open.
- **Input does nothing:** Edit > Project Settings > Player > Active Input Handling should be "Input System Package" or "Both".
