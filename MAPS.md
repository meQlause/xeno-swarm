# MAPS — Story mode (approved 2026-12-04)

Adventure maps, not arenas: a main path with side branches (secrets: Ember, Lyra memories, Scrap), combat zones,
small puzzles, workbenches (checkpoint + save + upgrades) and a boss arena. Story context: `STORY.md`.

## Principles
- Rhythm per zone: explore, fight, a quiet story beat, workbench, a bigger fight.
- Length: about 2 km from start to end per chapter (the player runs 6 m/s, so 300 m is under a minute), plus side
  branches; 20 to 35 minutes of play with fights, secrets and puzzles. The path winds and changes direction; never a
  straight or parallel corridor. Dense dressing: wreckage, rocks, alien grass and trees, smoke, alien growth, scatter.
- No black void: everything the camera can see is finished terrain. Outside the playable path the ground continues
  (backdrop ground tiles, mesas, outer cliffs), distance fog hides the far edge, and the camera never looks past it.
- The world feels alive: grass and trees sway in the wind, dust and spores drift in the air, smoke rises from
  wreckage, sparks and flickering lights on the ship debris, ambient wildlife (small scavengers that flee, flocks of
  flyers circling, glowing floaters, a big docile grazer in the distance), gusts of dust, positional ambient sounds
  (wind, creaks, distant calls, sparking cables), and light changes between zones.
- Mood: never bright daylight. Dusk or night under an alien sky (dark purple/teal), a low dim sun or moon as rim
  light, thick distance fog plus low ground fog in hollows, strong colour grading, bloom so glows read, vignette.
  Light comes from the scene: emergency lights, fires, bioluminescent plants and alien growth, and a flashlight cone
  from Kai's suit that lights the way. Each chapter has its own lighting profile (Ch1 dusk dust-haze, Ch3 sickly
  green fog, Ch4 pale moonlit glass, Ch5 dark hive glow, Ch6 cold blue night, Ch7 flooded dark with red alarms).
- Checkpoints: 4 to 5 workbenches per chapter (heal, save, respawn point; death respawns there in Story mode), plus
  `RespawnGate` prefabs without a bench: before the boss (`BG`, Ch3, Ch4, Ch5, Ch7), inside the Ch4 chase (`G2`, `G3`, listed in
  `ChapterPursuit._gates`) and after the Ch8 stand (`SINK`). `CP0B` (Ch3, Ch4) and all gates are placed by hand in the main
  scenes, so a rebuild through ALS > Campaign drops them.
- Open and wide, never corridors: the chapter is a chain of large open areas (60 to 150 m across) joined by broad
  open ground, with room to roam, explore off the main line and kite enemies. Boundaries are soft and natural and sit far
  from the path: distant cliffs, chasms, rough rock fields, dense alien forest, deep water. The player is guided by
  landmarks (spires, beacon lights, smoke columns), light and the terrain's flow, not by walls. A narrow gap or
  canyon may appear once as a short dramatic moment, never as the main way. Same top-down camera.
- One scene per chapter, split into zones loaded in turn so phones stay light.
- Navigation: the flow field covers one area at a time and must be large enough for a 150 m open area.
- Workflow: greybox blockout first (simple shapes), play-test on the phone, then biome art from Blender.
  Order: Ch1, Ch2, Ch3 and onward.

## Ch1 "Wreck" — Crash Crater (tutorial)
```
 [Crashed ship] -> [Emergency crate: blaster] -> [Crater slope: first crawlers]
       | (cockpit jammed)                               |
 [Scattered debris: roll tutorial] -> [Workbench 1] -> [Cliff gap] -> exit
       \ secret: the ship's black box                 ^ woman's silhouette on the crater rim
```
- The existing crater becomes the starting area, extended with slopes and an exit through a cliff gap.
- Tutorial while moving: shoot, roll past falling debris, then overheat.
- Ending: a crawler swarm covers the ship and Kai runs for the cliff gap.

## Ch2 "Whispering Canyon"
```
 [Entry gap] -> [Canyon floor: Spitters on the upper ledges] -> [Broken bridge]
                     | find 2 power cells                            ^
          [Side cave: Burrowers]  [Crashed drone: log] -> [Power the bridge]
                                                                     |
              [Lyra's footprints] -> [Dead end: ambush] -> [BOSS ARENA: Brood Titan]
```
- Narrow canyon, wind, dust, crashed research drones.
- Puzzle: two power cells for the bridge. Spitters shoot from the ledges, Burrowers erupt from the ground.

## Ch3 "Spore Marsh"
- Giant fungus forest, thick fog, short sight range: enemies appear only when close.
- Boardwalk paths over toxic water; falling in costs HP.
- Lyra's voice from shifting directions; one branch leads to the wedding ring.
- Boss arena: Myco Mother in the middle of the lake. Afterwards the fog parts and Lyra is seen across the water.

## Ch4 "Glass Desert" (chase chapter)
- Part 1: explore the crystal plain; glints and ground cracks hint at something below.
- Part 2, the chase: the Dune Leviathan erupts and the path becomes a forward run: roll through crystal spray,
  jump cracks, shoot obstacles.
- Part 3: the old ship ruins (the skeleton pilot), then the boss fight there.

## Ch5 "Hive Tunnels"
- Breathing organic caves, green light, branching small-maze paths.
- Flesh doors open only when a small "heart" next to them is shot.
- Carapaces block narrow corridors (roll behind them); Stalkers ambush from the dark.
- Boss: Hive Warden; in phase 2 the tunnel collapses and the arena shrinks.

## Ch6 "Ice Outpost"
- Frozen, empty research base, indoor exploration: lab, Lyra's room, server room.
- Keycard doors, flickering lights, broken scanners (story cover for the "0 personnel" clue).
- The Mimic as Lyra waits at the end of a corridor.
- More story and tension than combat: the quietest chapter.

## Ch7 "Sunken Lab"
- Flooded underground lab: knee-deep water slows movement; ventilation ducts as an alternative route.
- Hollows hunt by sound: sneak (walk slowly) or fight.
- CCTV room, then the boss arena: The Rememberer in a giant tank hall.

## Ch8 "Last Light" — Heart of the Crater
- Back to the Ch1 crater, wrecked and full of every alien type.
- First a wave defence (Survival mode woven into the story), then the descent under the ship.
- Final boss arena: Heart of the Hive in the cave beneath the crater, roots around the cockpit. Then the reveal.

## Zone streaming (all chapters)
Every story chapter is one main scene plus one additive scene per area, loaded in turn. Module `ALS.Streaming`; a chapter only
supplies data and area roots, no chapter-specific code.

Chapter 2–8 scenes can be regenerated from the chapter layout JSON and the FBX kits in `../tools/blender/export`.
With NumPy, SciPy, and Pillow installed, run `python Tools/Campaign/prepare.py` from the project root, then use
**ALS → Campaign → Assemble Chapter 2–8** in Unity. This command regenerates the existing chapter scenes.

The generated scenes use the authored routes, area outlines, checkpoints, encounters, and puzzle coordinates.
They share the Chapter 1 player, camera, and HUD. The Chapter 8 cavern is offset horizontally so the surface
and the underground level can use the same heightfield navigation.

How it works
- `ChapterLayout` (SO, `Assets/Data/Story/<Ch#>_Layout.asset`): ordered areas (id `A1..`, additive scene name, XZ bounds,
  vegetation data `.bytes`, ids of the checkpoints inside) plus tunables `Behind` (1), `Ahead` (1), `FadeSeconds`, `HoldSeconds`.
- `ZoneStreamer` (main scene): the current area is the one whose bounds contain Kai (nearest bounds in the gaps; ties keep the
  current area, so no flicker on overlaps). It keeps current-Behind .. current+Ahead loaded and unloads the rest, one
  `LoadSceneAsync(Additive)` or `UnloadSceneAsync` at a time (the next step is recomputed by the pure `StreamingPlan`, so there
  is no queue allocation). The current area is never unloaded; if it is missing it loads first, otherwise unloads run before
  loads so the peak is the window size. Area change is by player position against the bounds, not by `ChapterZone` triggers,
  so it works for any chapter layout.
- Respawn and continue: `ChapterDirector` fades to black, focuses the streamer on the checkpoint's area (`AreaOfCheckpoint`),
  waits until the window is loaded, holds `HoldSeconds`, recentres the flow field, places Kai and fades in. The same path runs
  at scene start, so the start area is loaded before Kai is placed. A chapter without a streamer keeps the instant respawn.
- Vegetation: `VegetationRenderer.Add/Remove` is called by `StreamingWiring` when an area loads or unloads, so only loaded
  areas' `.bytes` are parsed and drawn (draw arrays are reused; a new area allocates its parsed index once, at load time).
- Encounters: `ChapterZone` triggers, spawn points, `EncounterData`, checkpoints, pickups and secrets live in the MAIN scene and
  crawlers come from the main-scene pool, so an encounter never holds a reference into an area scene. Decision: an encounter
  that started keeps running to its end when Kai leaves its area (nothing dangles); only a respawn cancels encounters
  (`ReleaseAll` + tracker clear). Never put anything that holds scene references in an area scene.

Authoring a chapter for streaming
1. Scene `Assets/Scenes/Story/<Ch#_Name>.unity` with a root `Ch#_Map` and area roots `Ch#_Map/A1 .. An` that hold only static
   dressing, critters and local lights. Terrain, mountains, backdrop, player, camera, systems, `Ch#_Map/Zones`, `Checkpoints`,
   `Pickups`, `Secrets`, `ChapterDirector` and `Vegetation` stay outside the A# roots.
2. Per-area vegetation data named `<Ch#>_Veg_A#.bytes` anywhere under Assets (found by name).
3. With the chapter scene active and saved run `ALS/Streaming/Split Chapter Into Areas (Dry Run)` (read the Console log), then
   `ALS/Streaming/Split Chapter Into Areas`. The tool scans for references between objects of different areas or between an
   area and the main scene (WARNING lines: fix them, a split would null them); moves each `A#` into
   `Assets/Scenes/Story/<Scene>/<Scene>_A#.unity`; creates or updates `Assets/Data/Story/<Ch#>_Layout.asset` (bounds from the
   renderers, vegetation by name, checkpoints by position); adds the area scenes to Build Settings; adds a `Streaming` object
   with `ZoneStreamer` and assigns `ChapterDirector._streamer` and `_vegetation`; saves the main scene. Re-running is safe:
   once the roots are gone it reports "nothing to split" and changes nothing.
4. Check the bounds in the layout asset (they are the dressing's renderer bounds; widen them if an area should own the open
   ground around it) and the checkpoint ids per area.

Memory expectations: at most `Behind + 1 + Ahead` areas are resident (3 by default) instead of all of them, so dressing,
colliders and the vegetation index of the other areas are not in memory. Terrain, mountains and systems stay resident.
Colliders of an area exist only while it is loaded: the nav grid bakes after the area is loaded (respawn flow) and zones only
recentre the flow field inside the current area. Device memory before/after is not measured yet.
