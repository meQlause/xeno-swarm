# Ch8 "Last Light" - Level Layout

Pure design; machine-readable twin: `Ch8_Layout.json`, map: `Ch8_Layout.png`. Units metres, Unity axes (x right, z forward/north, y up), same origin as Ch1: the crater with the crashed ship at [0, 0]. All positions are [x, z]. Underground areas C1 and C2 share the x/z frame of A1 and lie below it (y 0 to -22): the zone swaps, the surface and the cavern are never loaded together.

## Overview
- Main path: **1964 m** along the polyline (47 waypoints): **1512 m on the surface** (rim to crater) plus **452 m underground** (Throat spiral and the Heart arena). About 5.5 min of pure running at 6 m/s; with 14 fights, the 8 min stand, secrets, the boss and the reveal about 30-35 min. Big turns (>= 40 degrees): 65, 89, 80, 60, -40, -96, -117, 90.
- Ch8 is Ch1 walked backwards and wrecked: the same origin, the same crater (A1), wing field (A2), rim rise (A6), rim overlook (A7) and the cliff gap, but at night, burning, hive-grown. The player arrives where Ch1 ended (outside the cliff gap), re-enters the gap, crosses A7 and A6 downhill, takes a NEW route through the Central Massif (a landslide scar, M1) because the Ch1 slope from the overlook to the crater has collapsed, crosses A2, climbs the Ch1 crater lip (A1), holds the ship, descends the Hive Throat and fights the Heart of the Hive.
- 7 areas (84-200 m across) joined by 100 m wide connector fields (50 m radius capsule round the path; never a corridor). The narrow places are the cliff gap (reverse of Ch1, 3-4 m wide, 30 m long) and nothing else; the Throat ramp is 24 m wide.
- 4 side branches (B1-B4), 1 optional loop (L1), 14 encounters (580 enemies incl. the 293-enemy stand), 4 checkpoints, 8 height changes, 9 landmarks, 20 secrets, 53 new kit pieces.
- Every alien type of STORY.md appears: Crawler (always), Spitter (E1), Burrower (E2), Sporeling (E3), Stalker (E6), Carapace (E4), Mimic (E9), Hollow (E7), then all of them in the stand and the Throat; the boss is the Heart of the Hive. Totals by type in the Encounters section.
- Guidance (camera shows ~30x18 m): the 40 m Hive_Spire_Giant over the ship is visible from A7, A6, M1 and A2 (orange/green glow); the fallen beacon stutters red/white; two far searchlight beams sweep the NE rim (the real rescue team, only explained in the reveal); hive-green vein trails and ember glints point the way; the radio beacon gets louder and, in the Throat, the Heart pulse is mixed in time with the HUD heart.

## Areas (in sequence)
| # | Name | Centre | Size (w x d) | Ground y | Path s range (m) | Nav box centre / half-extents |
|---|---|---|---|---|---|---|
| A7 | Rim Overlook (burning) | [-200, -55] | 120 x 150 (rot 0 deg) | +14 (rim +14) | 96-327 | [-205, -45] / [100, 110] |
| A6 | Rim Rise (collapsed) | [-240, -380] | 110 x 150 (rot -55 deg) | +14 to -1 | 480-710 | [-240, -380] / [100, 110] |
| M1 | Massif Cut (landslide scar) | [-15, -345] | 200 x 110 (rot 45 deg) | -3 (rim +4) | 840-1066 | [-15, -345] / [112, 112] |
| A2 | Wing Graveyard Field (hive-grown) | [205, -60] | 150 x 90 (rot -15 deg) | +1 | 1221-1417 | [215, -30] / [95, 85] |
| A1 | Impact Crater (The Stand) | [0, 0] | 170 x 150 (rot 0 deg) | +0 (rim +5) | 1417-1577 | [0, 0] / [95, 85] |
| C1 | Hive Throat (descent) | [0, 0] | 132 x 132 (rot 0 deg) | 0 to -22 | 1577-1874 | [0, 0] / [70, 70] |
| C2 | Heart Arena | [0, 0] | 84 x 76 (rot 0 deg) | -22 (dais -18) | 1874-1964 | [0, 0] / [48, 44] |

Connector fields (broad open ground, rock fields on the flanks, a thinner version of the neighbours): gap approach s 0-96, A7-A6 s 327-480 (the quiet descent, CP1), A6-M1 s 710-840 (CP2), M1-A2 s 1066-1221, A2-A1 inside the crater lip s 1417-1434.

### A7 Rim Overlook (burning)
- Mood / light: Night, burning: the Ch1 sunset is gone. Black violet sky, a low dim moon behind the north rim, the crater below throbbing orange and hive-green; ash falls like snow. Longest sightlines of the chapter, the reveal of how bad it is.
- Memorable: The same plateau and ledge from Ch1 (E12 cutscene spot), but the east lip has slumped into the Rim Collapse (a 40 m wide sinkhole of glowing hive tissue where the slope to the crater used to be): the shortcut is gone and the ledge now looks down into it. The cliff gap exit of Ch1 is the entrance, walked in reverse.
- Light sources: Fires in 6 Wreck_Panel_Burnt piles, 4 Floodlight_Post (2 askew, 2 dead), Glow_Green hive veins in the collapse, ship column glow (orange) and distant red searchlight sweeps over the NE rim, moon rim light (Directional, 12% intensity).
- Living world (turned hostile/eerie): 4 Critter_Skitter husks twitching beside the cliffs (do not flee, they just shudder), 2 Critter_Flyer flocks (9) circling the hive column in a slow vortex instead of the crater, 6 Critter_Floater turned sickly green drifting into the collapse, ash fall, gusts that carry embers, crawler shrieks rising from the crater as in Ch1 but constant.
- Boundaries: East: the Rim Collapse (hive-flesh chasm, finished glowing terrain below, no void) with Ground_Collapse_Edge pieces; north and west: the Ch1 Cliff_Wall chain, the cliff gap NW; south: Cliff_Wall with the connector gap to A6. Beyond: backdrop tiles and mesas lit by fire.
- Flow-field nav bounds: centre [-205, -45], half-extents [100, 110]

### A6 Rim Rise (collapsed)
- Mood / light: Smoke-choked amber-black, the fallen beacon strobing red/white irregularly, wind gusts of ash; tense and vertical. The Ch1 climb, now a descent through wreckage.
- Memorable: The long switchback ramp now runs downhill. Its middle span snapped in a landslide (6 m gap): the way on is a ledge detour along the cliff and a rubble climb-down. The Signal_Beacon_Tower lies toppled across the upper ramp, still pulsing, and is the first thing Kai sees descending.
- Light sources: Fallen beacon Glow_Red/Glow_White stutter, 3 Floodlight_Post_Broken sparking along the ramp, ember glints in ash, Fire_Burn_Large in the landslide, Glow_Spore pods in the lower rubble.
- Living world (turned hostile/eerie): 6 Critter_Skitter pile (husks) clustered around the beacon base, 2 Critter_Flyer flocks (7) riding the rim updraft but all heading east toward the crater, 6 Critter_Floater, loose rubble trickling, beacon hum with dropouts.
- Boundaries: Left of the ramp: Cliff_Wall face (the 14 m rim); right: steep Cliff_Wall drop and rock fields; the landslide scar has Cliff_Wall_Landslide and Massif_Scar_Slab blockers. Ramp 40 m wide (5 Ramp_Rock_8m abreast) except the 24 m ledge detour.
- Flow-field nav bounds: centre [-240, -380], half-extents [100, 110]

### M1 Massif Cut (landslide scar)
- Mood / light: Cold black rock, green hive veins crawling up the walls, very low light and red firefly sparks; claustrophobic yet wide (110 m); the dark middle of the route.
- Memorable: NEW: part of the impassable Ch1 Central Massif has slid away, opening a 200 m long scar valley that cuts diagonally from the rim foot to the wing field. Tilted slabs make ledges; a hive spire splits the path at the middle. Side pocket: the camp of the real Lyra (B1).
- Light sources: Glow_Green hive veins and Hive_Pod_Tall pods, Alien_Flower_Glow trails on the slabs, Fire_Patch_Ground embers, flashlight cone is the main light (cone range +25%), Glow_Spore dust.
- Living world (turned hostile/eerie): 10 Critter_Skitter husks, floaters caught in hive webbing, a Critter_Grazer carcass half-eaten by hive growth far east (the grazer from Ch1/Ch5 plains, seen silhouetted > 100 m), cave-like echo of distant calls, rubble drizzles.
- Boundaries: Both sides: tall Cliff_Wall_Landslide/Cliff_Wall chain and Massif_Scar_Slab terraces (soft inner boundary is still the rest of the Central Massif); valley ends in rubble fans. Floor 110 m wide, no corridor.
- Flow-field nav bounds: centre [-15, -345], half-extents [112, 112]

### A2 Wing Graveyard Field (hive-grown)
- Mood / light: Hive-green underglow, shadows crossed by drifting spores, orange fire behind the wings; eerie and crowded with silhouettes.
- Memorable: The tombstone wings are now furred with hive growth and Mimics stand among them as woman silhouettes. The Leaning Wing Spire still holds its hanging wing, a callback to the Ch1 roll tutorial, now a trap on a hair trigger.
- Light sources: Wreck_Engine_Burning fires, Alien_Flower_Glow carpets mutated green-magenta, 4 Floodlight_Post (2 on), Glow_Green pods on wings, lone searchlight beam from the NE crossing the field once per minute.
- Living world (turned hostile/eerie): 8 Critter_Skitter husks between wings, 2 Critter_Flyer flocks (8) circling the spire garden, 10 Critter_Floater, sparking cables, creaking panels louder, wing flaps like breathing.
- Boundaries: North: Cliff_Wall chain with Rock_Spire_Tall (spire garden B2 behind a rubble gap); south: rock field with the Massif Cut mouth; east: talus to the Ch1 A3 approach, now a wall of hive growth; west: the crater lip.
- Flow-field nav bounds: centre [215, -30], half-extents [95, 85]

### A1 Impact Crater (The Stand)
- Mood / light: Full night, burning wreckage and hive glow: the crater is an arena lit by flames and floodlights, roots and membranes pulsing. Ominous, loud, claustrophobic in sound.
- Memorable: The ship is wrapped in a 40 m Hive_Spire_Giant column, its hull cracked open at the hold. The scorched bowl (r 16) is the stand centre; the east lip ramp (the way Kai came) and the rim ring are the spawn ridge. The Sink Mouth to the west wall will burn open at the end of the stand.
- Light sources: Ship hull strobes (Glow_Red/Glow_Orange), 8 Floodlight_Post ring (die in wave 5), 5 Smoke_Column_Base fires, Glow_Cyan beacon pulse from the hold (the "signal"), hive veins Glow_Green, reactor leak Glow_Orange, Reactor_Burn_Console ring Glow_White.
- Living world (turned hostile/eerie): All Critter_Skitter dead husks around the wreck, a vortex of 12 Critter_Flyer (flock) over the hive column, 6 Critter_Floater inside the smoke, constant crawler shrieks, cables sparking, ash gusts every ~15 s, hive membranes breathing.
- Boundaries: Rim ridge crest ring (r 95-105) of Cliff_Wall pieces, +5 m; the east lip ramp is the only way in or out; west rim gets the membrane wall of the Sink Mouth. Beyond: backdrop ground and burning mesas.
- Flow-field nav bounds: centre [0, 0], half-extents [95, 85]

### C1 Hive Throat (descent)
- Mood / light: Underground, nearly lightless; green-magenta hive glow below, orange firelight leaking from the ship above. The descent: awe and dread.
- Memorable: A 315-degree spiral ramp (24 m wide) along the funnel wall of a giant sinkhole, dropping 22 m. The arena floor with the Heart is visible below the whole way, the ship's torn nose and the root-wrapped cockpit hang over the north edge of the pit. Hive membranes line the wall.
- Light sources: Hive veins (Glow_Green), Glow_Magenta crystals, Glow_Spore dust, firelight shafts from 6 light-wells in the roof, Heart glow rising from below (Glow_Weak pulse), flashlight cone only.
- Living world (turned hostile/eerie): Hive husks of every type frozen in the walls, Critter_Floater drifting upward, Critter_Flyer silhouettes circling the roof breach far above, dripping, deep heartbeat audio that grows with depth.
- Boundaries: Outside: funnel wall of Cavern_Wall pieces (r 62-70) hung with Hive_Membrane_Wall; inside: Cavern_Pit_Rim_Edge drop to the arena floor (finished terrain below, no void). Roof is cut-away for the camera, edged with Cavern_Ceiling_Edge.
- Flow-field nav bounds: centre [0, 0], half-extents [70, 70]

### C2 Heart Arena
- Mood / light: Dark red and green, the Heart as the only strong light, pulsing; the roots to the cockpit hum. Phase 3 shifts to near-black with the core glowing.
- Memorable: An 84 x 76 m round cavern floor (-22 m). The Heart of the Hive at [6,-6] with six root limbs, giant roots running 34 m north to the cockpit pod on the Dais (+4 m) at the north rim; eight Root Pillars of cover around it.
- Light sources: Heart core Glow_Weak (red-pink, pulsing), pore Glow_Green, hive veins, Glow_Magenta crystals, orange firelight from the breach over the dais, flashlight cone. After the boss: white-blue floodlights of the rescue rig.
- Living world (turned hostile/eerie): Husks and bones from every earlier chapter's victims, floaters pulled toward the Heart, roots twitch to the Heart's pulse, spores rain from the roof, a huge heartbeat bass that Kai's HUD heart pulse tracks.
- Boundaries: Full ring of Cavern_Wall pieces at r 40-44 with Root_Wall_Socket every 45 degrees; the south-west landing is the only entry; the north edge is the Dais. Roof cut-away with Cavern_Ceiling_Edge, rock continues past every wall.
- Flow-field nav bounds: centre [0, 0], half-extents [48, 44]

## Main path waypoints
Surface: (-345,100), (-310,70), (-270,40), (-240,20), (-190,-60), (-200,-160), (-260,-250), (-300,-320), (-250,-390), (-190,-480), (-120,-435), (-65,-390), (-10,-340), (45,-290), (85,-255), (130,-190), (170,-125), (205,-75), (150,-20), (95,-35), (79.8,-28.1), (40,-10), (6,-4).
Throat: mouth (-59,0) then the ramp centreline r 59 to 49, 315 degrees clockwise, ending at the landing (-34.6,-34.6); arena path (12,-14), (-4,22).

Turns at waypoints (deg, + = left): 4, 3, -24, -38, -28, 4, 65, -2, 89, 7, 3, 0, -1, 14, 3, -3, 80, 60, -40, 0, 14, 6, -96, -15, -15, -15, -14, -16, -15, -15, -15, -15, -15, -15, -15, -15, -15, -15, -15, -15, -14, -16, -15, -117, 90.

## Height changes (all walked or ramped; the Rim Collapse is a visible no-go chasm, not a path)
| ID | Where | Position | What |
|---|---|---|---|
| H1 | Cliff gap approach (A7) | [-285, 50] | rim path rises +8 to +14 over 96 m, ends in the 30 m cliff gap walked in reverse (hive veins on the walls) (s 0-132) |
| H2 | Rim Collapse (A7) | [-140, -55] | the east lip has slumped into a 40 m wide chasm, 20 m deep, floored with glowing hive flesh; path detours along the ledge, no way down here any more (s 190-327) |
| H3 | Broken ramp gap (A6) | [-268, -356] | mid-span of the switchback ramp snapped: 6 m gap; a 24 m wide ledge detour 4 m below, rubble climb-down (path descends +14 to +6) (s 516-602) |
| H4 | Rise descent (A6) | [-225, -440] | lower ramp +6 to -1 over 110 m, 5 Ramp_Rock_8m abreast (40 m), Ch1 H5 walked down (s 602-710) |
| H5 | Massif Cut terraces (M1) | [-15, -345] | valley floor -3, entered by a 4 m step of Massif_Scar_Slab terraces, tilted slabs form ledges for Spitters (s 793-1066) |
| H6 | Crater lip (A1) | [79.8, -28.1] | ramp up +5 then down to 0 over 60 m, 3 Ramp_Rock_8m abreast (Ch1 H1 reversed); vantage reveals the ship and the stand ground (s 1417-1478) |
| H7 | Throat spiral ramp (C1) | [0, 0] | 24 m wide spiral on the funnel wall, 315 degrees clockwise, r 59 to 49, drops 0 to -22 over 297 m (grade 4.2 degrees), 21 segments of 15 degrees (s 1577-1874) |
| H8 | Dais fan ramp (C2) | [-3, 12] | arena floor -22 up to the dais at -18 over 16 m, 26 m wide at the base; the reveal stage (s end) |

Ground y along the path: s0:8, s46:8, s96:12, s132:14, s516:14, s560:7, s602:6, s710:-1, s793:-1, s864:-3, s1066:-3, s1145:0, s1221:1, s1417:1, s1434:5, s1456:0, s1512:0, s1577:0, s1874:-22, s1924:-22, s1964:-18.

## Encounters
| ID | Name | Area | Trigger (s, pos, r) | Count | Mix | Spawns (kind pos xN) | Pacing |
|---|---|---|---|---|---|---|---|
| E1 | Overlook Ruin | A7 | s190 [-209.3, -29.1] r18 | 12 | Crawler 10, Spitter 2 | rim_drop Crawler [-177.3, -53.1] x6; wreck Crawler [-233.3, -43.1] x4; ledge Spitter [-169.3, -15.1] x2 | warm-up: the first Spitters of the finale on the rim ledges, crawlers drop from the slumped lip; Kai relearns the weapon. Quiet after, walk the ledge. |
| E2 | Rim Collapse | A7 | s290 [-196.3, -123.2] r20 | 16 | Crawler 12, Burrower 4 | burrow Crawler [-218.3, -113.2] x6; hive_vent Crawler [-170.3, -133.2] x6; burrow Burrower [-192.3, -149.2] x4 | Burrowers ambush from below around the chasm lip; Sixth Sense or shock-roll. Then CP1. |
| E3 | Fallen Beacon | A6 | s500 [-292.2, -306.3] r20 | 22 | Crawler 10, Spitter 4, Sporeling 8 | rim_drop Crawler [-267.2, -288.3] x10; ledge Spitter [-262.2, -281.3] x4; hive_vent Sporeling [-320.2, -326.3] x8 | at the top of the broken ramp: Spitters above on the rim shelf, Sporeling puffs from the pods, crawlers pour down the ramp; use the toppled tower as cover. |
| E4 | Broken Ramp | A6 | s570 [-268.5, -364.1] r20 | 14 | Carapace 2, Crawler 12 | wreck Carapace [-246.5, -372.1] x2; burrow Crawler [-288.5, -350.1] x6; burrow Crawler [-260.5, -394.1] x6 | at the 6 m gap detour: 2 Carapaces block the ledge, roll behind them for the back weak spot while crawlers flow around. |
| E5 | Foot of the Rise | A6 | s680 [-206.6, -455.1] r20 | 24 | Crawler 10, Sporeling 14 | hive_vent Sporeling [-231.6, -445.1] x14; burrow Crawler [-186.6, -441.1] x10 | smoke-and-fog fight: 14 Sporelings burst in poison clouds in 2 waves (8+6), crawlers rush the gaps; CP2 right after. |
| E6 | Scar Mouth | M1 | s865 [-64.4, -389.5] r20 | 14 | Crawler 8, Stalker 6 | ledge Stalker [-94.4, -369.5] x6; burrow Crawler [-42.4, -407.5] x8 | first Stalkers: they are only visible when lunging, in the dark scar; the flashlight cone is the defence. |
| E7 | Hollow Cut | M1 | s940 [-9.0, -339.0] r22 | 11 | Burrower 6, Hollow 5 | hive_vent Hollow [-41.0, -321.0] x5; burrow Burrower [17.0, -353.0] x6 | sound hunt: 5 Hollows wake on noise; sneak/roll past or fight, then Burrowers erupt behind. Side branch B1 starts after. |
| E8 | Bone Scar | M1 | s1005 [39.1, -295.3] r22 | 23 | Carapace 3, Spitter 4, Crawler 16 | wreck Carapace [21.1, -273.3] x3; ledge Spitter [67.1, -277.3] x4; burrow Crawler [13.1, -311.3] x8; burrow Crawler [49.1, -267.3] x8 | the big scar fight: Carapaces plus Spitters on the slab ledges; kite along the 110 m floor (2 waves 12+11). |
| E9 | Wing Tombstones | A2 | s1250 [186.4, -101.6] r22 | 20 | Crawler 12, Mimic 4, Stalker 4 | wreck Mimic [196.4, -71.6] x4; burrow Crawler [164.4, -79.6] x12; ledge Stalker [220.4, -89.6] x4 | Mimics stand as woman silhouettes between wings (Ch6 memory); they transform when Kai nears. Stalkers hit from the dark side. |
| E10 | Hanging Wing | A2 | s1350 [157.3, -27.3] r22 | 28 | Crawler 20, Burrower 8 | burrow Burrower [177.3, -52.3] x8; wreck Crawler [142.3, -57.3] x10; hive_vent Crawler [127.3, -7.3] x10 | the Ch1 roll callback: the hanging wing drops its spar and panels as the trigger fires, then 20 crawlers and 8 Burrowers; roll through the debris. |
| E11 | Lip Swarm | A1 | s1425 [88.0, -31.8] r22 | 30 | Crawler 24, Spitter 4, Carapace 2 | rim_drop Crawler [84.0, 8.2] x12; rim_drop Crawler [82.0, -61.8] x12; ledge Spitter [68.0, -6.8] x4; wreck Carapace [58.0, -39.8] x2 | the crater welcomes Kai on the same slope as Ch1 E1, 24 crawlers (12+12) from both flanks, then CP3 just inside the crater. |
| E12 | The Last Stand | A1 | s1512 [6, -4] r30 | 293 | Crawler 164, Spitter 21, Burrower 20, Sporeling 42, Carapace 11, Stalker 16, Hollow 10, Mimic 9 | see Survival stand (10 spawn points) | see Survival stand: 8 waves, 480 s, every alien type. |
| E13 | Throat Descent | C1 | s1739 [51.9, 13.9] r22 | 42 | Crawler 16, Hollow 4, Stalker 6, Sporeling 10, Carapace 2, Spitter 4 | membrane Hollow [32.0, 55.4] x4; ledge Stalker [61.8, 16.6] x6; hive_vent Sporeling [51.2, -9.0] x10; membrane Carapace [52.4, -36.7] x2; ledge Spitter [-5.6, 63.8] x4; burrow Crawler [-28.2, -10.3] x8; membrane Crawler [-41.1, 49.0] x8 | on the spiral: 2 waves of 20+22 from the funnel wall membranes and the pit; the arena below is visible and glowing. CP4 at the landing. |
| E14 | Heart of the Hive | C2 | s1874 [-22, -26] r16 | 31 | Crawler 24, Spitter 4, Carapace 2, Boss 1 | hive_vent Crawler [21.9, 26.0] x6; hive_vent Crawler [-24.0, 24.0] x6; hive_vent Crawler [-27.9, -19.5] x6; hive_vent Crawler [27.9, -19.5] x6; ledge Spitter [-12, 24] x2; ledge Spitter [8, 24] x2; membrane Carapace [0.0, 38.0] x1; membrane Carapace [-0.0, -38.0] x1; boss Boss [6, -6] x1 | boss fight, three phases (see Boss arena); adds from 4 egg spawners, 2 ledges and 2 wall membranes. |

Totals over all encounters: Crawler 338, Spitter 43, Burrower 38, Sporeling 74, Carapace 22, Stalker 32, Hollow 19, Mimic 13, Boss 1 (E12 stand = 293). Spawn kinds: burrow (ground eruption), wreck (from under wreckage), rim_drop (down a slope), hive_vent (egg/vent cluster), ledge (Spitters and Stalkers on high ground), membrane (out of a hive membrane on the wall). Waves inside an encounter come 6 s apart (the stand uses its own timetable). The trigger fires once when the player enters the radius; enemies only wake inside the area nav box.

Count ramp (E1-E11, E13): 12, 16, 22, 14, 24, 14, 11, 23, 20, 28, 30, then the stand (293, 480 s), the Throat (42) and the boss (30 adds + boss).

## Last Stand at the crashed ship (Survival mode woven into the story, A1, encounter E12)
- Story: the hive membrane over the shaft under the ship will not open. The reactor in the hold is still cracked and hot (Ch1: "anything out here will be drawn to the core"). Kai overloads it at the Reactor_Burn_Console [6,-4]; the burn ring fills for **480 s** and burns open the Sink Mouth [-59,0] at the west wall. The core pulls every alien to the ship.
- Format: 8 waves, 480 s, **293 enemies**: Crawler 164, Spitter 21, Burrower 20, Sporeling 42, Carapace 11, Stalker 16, Hollow 10, Mimic 9. Kai may roam r 60 around the ship; the burn bar never pauses; the stand ends when the bar is full and wave 8 is below 25% alive (the rest flee into the Throat). Death respawns at CP3 and resets the stand; an auto-save at the end of wave 4 does not heal. A workbench inside the ring [-10,-8] upgrades between waves.
| Wave | t (s) | Mix | Total | Spawn points | Note |
|---|---|---|---|---|---|
| 1 | 0 | Crawler 24 | 24 | SP1, SP2, SP7 | Welcome: the hive tests the defence from the east. |
| 2 | 55 | Crawler 20, Spitter 4 | 24 | SP1, SP3, SP10 | Spitters on the ledges force Kai to move. |
| 3 | 110 | Crawler 14, Burrower 6, Sporeling 12 | 32 | SP8, SP4, SP6 | Burrowers erupt inside the ring; Sporelings drift in with the ash. |
| 4 | 165 | Crawler 18, Carapace 3, Spitter 5 | 26 | SP1, SP2, SP9, SP10 | Armour: Carapaces walk straight at the hull; roll behind. Auto-save at wave end. |
| 5 | 225 | Crawler 16, Stalker 8, Sporeling 10 | 34 | SP5, SP6, SP7 | Power surge: floodlights die for 25 s, only fires and the flashlight; Stalkers hunt in the dark. |
| 6 | 290 | Crawler 20, Carapace 4, Hollow 6 | 30 | SP3, SP5, SP8 | Hollows come to the noise of the fight; keep rolling, do not stand still. |
| 7 | 360 | Crawler 16, Mimic 6, Burrower 8, Spitter 6 | 36 | SP1, SP4, SP8, SP10 | Mimics appear on the rim as Lyra silhouettes calling for Kai; they transform on approach. |
| 8 | 430 | Crawler 36, Carapace 4, Stalker 8, Spitter 6, Hollow 4, Sporeling 20, Mimic 3, Burrower 6 | 87 | SP1, SP2, SP3, SP4, SP5, SP6, SP7, SP8 | Everything at once from all eight directions; the burn bar hits 100% at 480 s and the membrane to the west glows white. |

Spawn directions (inward arrows in the PNG stand inset):
| ID | Name | Kind | Position | Note |
|---|---|---|---|---|
| SP1 | East Lip | rim_drop | [80, -28] | bearing 0 deg |
| SP2 | NE Rim | rim_drop | [58, 50] | bearing 45 deg |
| SP3 | North Rim | rim_drop | [10, 70] | bearing 90 deg |
| SP4 | NW Rim | rim_drop | [-48, 58] | bearing 135 deg |
| SP5 | West Membrane (future Sink Mouth) | hive_vent | [-76, 2] | bearing 180 deg |
| SP6 | SW Rim | rim_drop | [-45, -58] | bearing 225 deg |
| SP7 | South Rim | rim_drop | [10, -72] | bearing 270 deg |
| SP8 | Floor burrow ring | burrow | [0, -40] | ring r 38-44 around the ship, 6 burrow points at 60 deg steps |
| SP9 | Wreck piles | wreck | [24, -30] | 4 points: [24,-30], [-30,24], [38,26], [-34,-26] |
| SP10 | Rim ledges (Spitters) | ledge | [60, -48] | 3 points: [60,-48], [-60,40], [20,66] |

Defensive props: 18 Defense_Barricade_Plate in 3 chevrons (6 each) at r 18-22 from the ship opening to E, N and W (waist height <= 1.1 m so aliens stay visible), 6 Supply_Barrel energy barrels at [28,6], [24,-18], [-26,20], [-30,-14], [6,30], [-6,-30], 6 Wreck_Cargo_Container kill pockets with 6 m gaps NE and SW, a ring of 8 Floodlight_Post at r 26 (they die in wave 5, a 25 s power surge), the Reactor_Burn_Console, the workbench, hull wreckage as low cover. The ship is CrashedShip_Hive (hive-wrapped, cracked at the hold). Pacing: waves 1-4 teach the new threats at 1 min intervals, wave 5 blackout, wave 6 Hollows (noise), wave 7 Mimics as Lyra silhouettes on the rim (misdirection), wave 8 everything from all 8 directions.

## Descent beneath the ship (C1 Hive Throat, encounter E13)
- Route: from the Sink Mouth [-59,0] (y 0) a 24 m wide ramp spirals **clockwise** (west, north, east, south) along the funnel wall, r 59 to 49, **315 degrees, 297 m long, 22 m deep** (grade about 4.2 degrees, 21 segments of 15 degrees). It lands at [-34.6,-34.6] (south-west) on the arena floor at y -22. Checkpoint CP4 at the landing.
- Depth profile: y 0 at the mouth, -5.5 at the north (90 degrees), -11 at the east, -16.5 at the south, -22 at the landing. The first 60 degrees run under open sky (fires, smoke), a rock roof closes over after about 100 degrees (cut away for the camera, edged by Cavern_Ceiling_Edge); 6 light-wells in the roof drop orange firelight shafts; the roof breach over the dais is open.
- Lighting: almost dark; Glow_Green veins, Glow_Magenta crystals, spore dust, the Heart glow rising from below, the flashlight (cone +25%); the arena floor and the root-wrapped cockpit pod are visible below/ahead the whole way (at the north the pod is 28 m away and 12 m below: 'That's my cockpit'). Secret B4 Throat Ledge on the inner wall at about 245 degrees overlooks the arena.
- Fight E13: 42 enemies in 2 waves (20+22) out of the funnel wall membranes, ledges and the pit; roll along the 24 m ramp; the drop edge to the arena is Cavern_Pit_Rim_Edge (no falling off, blocked).

## Boss arena: Heart of the Hive (C2, encounter E14)
- Size and shape: round cavern floor **84 x 76 m** (ellipse, centre [0,0], radii 42 x 38), floor y -22, walls 16 m (Cavern_Wall pieces at r 40-44), roof cut-away at y -8. Entry only at the south-west landing; the north edge is the Dais.
- Heart at [6, -6] (base 5.2 m, core at y -18.3); boss front (-Y) faces the landing, so the yaw is -55 degrees and the six root limbs (local [310, 6, 62, 118, 174, 230]) point at world bearings [255, 311, 7, 63, 119, 175]. Static boss, the arena does the moving.
- Cockpit position: the pod (6 x 3.6 x 3 m, door south) sits at [-2, 31.5] on a round **Dais** (centre [-3,29], r 9.5, top y -18, +4 m) at the north rim, **34 m north of the Heart**; a 26 m fan ramp climbs to it from the south. Three giant roots cable the Heart to the pod and Root_Cockpit_Wrap clamps it (the Heart is feeding on what is inside). The ship's torn nose hangs in the roof breach (centre [-3,29], r 12) above the dais, lit orange from the burning hull.
- Cover: 8 Root_Pillars (r 2, 5 m tall; they block shots and wall roots): [[26.3, 2.4], [14.4, 14.3], [-14.3, 2.4], [-14.3, -14.4], [-2.4, -26.3], [14.4, -26.3], [26.3, -14.4], [-4.3, -34.2]]; 8 low hull slabs (<= 1.1 m): [[30.5, 4.9], [23.7, 18.0], [-19.9, 21.4], [-29.1, 9.6], [-30.5, -4.9], [5.4, -27.6], [19.9, -21.4], [29.1, -9.6]]. All pillars crumble when the Heart dies.
- Hazards: 4 Spore_Vent pits [[8.5, 13.0], [-14.7, 7.5], [-8.5, -13.0], [14.7, -7.5]] (6 s on / 10 s off); 3 acid pools (r 3.5): [[-27.6, -4.3], [14.0, -21.7], [27.6, -4.3]]; 4 egg spawners (Crawler packs): [[21.9, 26.0], [-24.0, 24.0], [-27.9, -19.5], [27.9, -19.5]].
- Root attack lanes: (a) **6 spoke lanes** from the Heart at world bearings [255, 311, 7, 63, 119, 175], 3.5 m wide, 14 m long, 1.0 s telegraph (Root_Lane_Telegraph_Decal), rotating in 60 degree steps; (b) **8 wall roots** from the Root_Wall_Socket at [[37.9, 14.2], [15.7, 34.2], [-15.7, 34.2], [-37.9, 14.2], [-37.9, -14.2], [-15.7, -34.2], [15.7, -34.2], [37.9, -14.2]], lane 4 m x 36 m, 1.2 s telegraph, 0.5 s lunge, 1.0 s retract, aimed at the player's position at telegraph start; pillars stop a lane.
- Phases:
  - **P1 Guarded Heart** (100% to 66%): Rib plates closed; shoot the 4 pores (weak spots) to open the ribs. Spoke slam (6 lanes, 60 degree rotations, 1.0 s telegraph) and pore spore volleys (4 pores, arc bolts, 0.8 s tell). A pack of 6 Crawlers from one egg spawner every 25 s. Cover: pillars and low slabs. Lighting: green hive glow, red pulse.
  - **P2 Feeding** (66% to 33%): Ribs open: the core is exposed for 5 s after every wall-root volley. 2 Wall Root lanes at a time every 6 s (aimed at the player position at telegraph start), spore vents pulse, 2 Carapaces (roll for the back) and 4 Spitters on the ledges join. The cockpit roots tighten and the camera shakes with the heartbeat. Lighting: heartbeat flicker, magenta crystals brighten.
  - **P3 Last Light** (33% to 0%): Arena goes near-black: only the core, the flashlight and fires from the breach. A shockwave ring leaves the Heart every 8 s (14 m/s, up to r 40): roll over it, or hide behind a pillar. Spoke lanes sweep continuously at 20 degrees/s, packs of 8 Crawlers every 15 s, all vents active. At 0% the roots release the cockpit. Lighting: near black, core red-pink, breach firelight.
- Adds (E14): 24 Crawlers from the 4 egg spawners (packs of 6 on a timer), 4 Spitters on the ledges [-12,24] and [8,24], 2 Carapaces out of wall membranes.
- Death staging: Heart collapses to a husk at [6,-6]; pillars crumble; all hive glow drops to dim; cockpit roots go limp and swap to Root_Cockpit_Wrap_Withered; 3 s of silence with a held tone; interaction marker appears at the Dais edge [-4,22].
- Twist protection: Heart pulse audio is mixed in time with the HUD heart beat from the Throat on (cover: the suit HUD reacts to nearby bio-signals); no on-screen text names the occupant of the cockpit before R1.

## Reveal staging (C2, after the boss)
Key positions: Heart death [6,-6]; Kai interaction mark [-4,22] (dais edge, y -18); pod door [-2,28.5]; pilot seat [-2,31.2] (eye y -16.6); Lyra kneel point (-1.9, 26.0); rescue landing [-34.6,-34.6]; Rover park [-27,-44]; breach centre [-3,29]. The landing, Kai's mark and the kneel point are **collinear** (run direction [0.476, 0.88], 64.3 m), so Lyra passes exactly through Kai. The Throat ramp is the rescue team's route and lets the player watch the lights circle the whole funnel (visible direction: first from the Sink Mouth in the west, then north, east, south). Camera positions are [x, y, z] (y -22 is the arena floor, -18 the dais top); timings are seconds after the Heart dies.

| Step | Story step | t (s) | Shot | Camera pos / look-at / FOV / move | Action |
|---|---|---|---|---|---|
| R0 | setup | 0-6 | gameplay camera, then cut-in on the Heart | [6, -8, -30] -> [6, -18, -6], FOV 36, slow push 3 m | Heart collapses at [6,-6]; pillars crumble; lights dim; roots to the cockpit go limp (Withered swap); silence with a held tone. Control returns for 3 s only to walk to the marker at [-4,22], then locks. |
| R1 | 1 The cockpit opens | 6-16 | push-in to the pod | [-4, -8, 12] -> [-2, -16.8, 30.5], FOV 32, dolly to [-3.5,-9.5,16] over 8 s | Interact at the marker; Cockpit_Pod_Wreck Open clip at t 8; the canopy lifts, dead cockpit light flickers on; Kai_Body_Seated at [-2,-17.4,31.2] holding Lyra_Photo. Kai (player model) at [-4,-18,22] stands lower left, silent. No text. |
| R2 | 2 HUD flatlines, fades | 16-26 | insert on the photo, HUD overlay | [-2, -12, 24.5] -> [-2, -17, 31], FOV 24, push 4 m over 5 s | The HUD heart flatlines with one long tone, then HUD elements fade one by one over 4 s (heat, ammo, HP, buttons, stick) until the screen is clean letterbox; the Heart pulse audio is gone. |
| R3a | 3 Searchlights | 26-33 | wide, looking at the Sink Mouth | [-6, -15, 16] -> [-59, -2, 0], FOV 42, static | Silence broken: two white beams stab down the funnel from the Sink Mouth at [-59,0] (y 0), sweep across the wall and the roof breach; engine hum. |
| R3b | 3 Searchlights | 33-45 | slow pan following the lights around the funnel | [-2, -15, 14] -> [0, -5.5, 59], FOV 45, pan from north to east, 90 degrees over 12 s | the Rover and its beams circle the spiral: north [0,59] at t 34.7, east [59,0] at 42.3; beams cross the pod and the roots; Kai (standing) is lit and casts no reaction. |
| R3c | 3 Searchlights | 45-56 | low wide at the landing | [-14, -21, -12] -> [-34.6, -22, -34.6], FOV 34, static, slight rise | Rover arrives at the landing, parks at [-27,-44]; Floodlight_Rig turns the arena white-blue; troopers dismount; Lyra first, flashlight in hand, sees the cockpit and the pod. CP4 workbench lit. |
| R4a | 3 Lyra runs | 56-65.7 | tracking behind and above Lyra | [-42, -10, -46] -> [-34.6, -22, -34.6], FOV 32, dolly along the run line 9 m behind, 10 m above, ends at [-9,-10,16] | Lyra sprints from [-34.6,-34.6] straight toward the Dais at 7 m/s (9.2 s), through ramp and fan ramp; troopers follow 5 m behind. |
| R4b | 3 Through Kai | 65.7-67.5 | locked side shot at Kai | [-12, -16.3, 16] -> [-4, -17, 22], FOV 26, static | Lyra runs straight through Kai at [-4,22] without a flicker of reaction from either (a short radio static spike on the audio only); she carries on to the kneel point. |
| R5 | 3 Kneels, 4 Turns | 67.5-80 | over the pilot's shoulder (pod eye) | [-2, -16.4, 32.2] -> [-3.5, -17.5, 24.5], FOV 30, static | Lyra kneels at [-1.9,26.0] hands on the pod rim, calls 'Kai.' (subtitle KAI), t 74: she turns her head and shoulders about 150 degrees to look back at Kai's spot for 3 s, as if she felt something, then turns back to the cockpit. |
| R6 | final in-level shot | 80-94 | crane pull-up out of the pit | [-2, -11, 18] -> [-2, -17, 28], FOV 40, crane up the axis x -2..-3 / z 18..29, through the roof breach, to [-3,70,29] pitch 55 to 90 degrees | The camera rises through the ship's torn nose and the breach to the night sky; below: the crater with the burning hull, the hive column dying, rescue floodlights and 2 Searchlight_Tower; stars. White fade 92-95 s. |
| R7 | 5 Prolog cockpit | 95-103 | Prolog cockpit interior (not in the level) | [0, 1.2, 1.5] -> [0, 1.0, 0], FOV 40, static | Cockpit_Interior_Set with Lyra_Photo on the dashboard, the storm outside; cut to credits. After credits (step 6): radio static, "...I'll take you home, Kai." |

Rescue team: Lyra + 4 Rescue_Trooper + Rescue_Rover with Floodlight_Rig and 2 Searchlights; 2 Searchlight_Tower on the crater rim above sweep the sky; lights: roving white-blue searchlight beams (Searchlight_Beam_Cone), rig floods the arena white-blue, headlamps on the troopers. Final shot: the crane pull-up R6 (through the ship's torn nose to the night sky above the crater, 2 Searchlight_Tower and the rescue floodlights below), white fade 92-95 s, then the Prolog cockpit shot with Lyra's photo (R7), credits, and after the credits the radio static: "...I'll take you home, Kai."

## Pacing and story beats
| ID | s | Position | Beat |
|---|---|---|---|
| SB1 | 0 | [-345, 100] | Arrival on the outer rim: the crater glows orange beyond the ridge, the radio beacon is almost a continuous tone now, louder than ever. Kai: 'Same crater. The signal's under the ship.' HUD heart beats normally. No tutorial. |
| SB2 | 60 | [-295, 55] | The Cliff Gap in reverse: 3-4 m wide, 30 m long, hive veins on the walls, the burning crater at the far end; Kai: 'I came out of here running.' (the one narrow place). |
| SB3 | 190 | [-209, -30] | Overlook vantage (camera nudge 3 s): the crater is a burning bowl, a 40 m hive column grows from the ship, the east slope has collapsed; far on the NE rim two searchlight beams sweep and vanish. Kai: 'Hive lights. Or someone's out there.' |
| SB4 | 327 | [-193.3, -164.4] | CP1: workbench, Scrap upgrade; Kai: "Everything on this planet came here. All of it, following the core." |
| SB5 | 500 | [-292, -306] | Fallen beacon: the tower from Ch1 lies across the ramp, the red/white pulse stutters, the radio spikes; Kai tries it again: static, then the loop. Sets the objective: 'Reach the ship.' |
| SB6 | 718 | [-187.6, -468.9] | CP2 + quiet: a woman silhouette stands on the far scar rim (a Mimic bait). Kai: "Not again." It dissolves in the smoke. |
| SB7 | 900 | [-40, -367] | Massif Cut: fresh boot prints on the scar floor (the real rescue team, cover: the hive copies), a dropped glove stick light. Kai follows them without suspecting. |
| SB8 | 960 | [-10, -340] | Branch B1 sign: a faint green lantern glow up a side pocket: Lyra's Camp (optional, the last Lyra memory). |
| SB9 | 1282 | [205, -75] | Wing tombstones: a lone searchlight crosses the field; Mimics stand among wings. Kai: 'Ch6 taught me.' |
| SB10 | 1434 | [79.8, -28.1] | Crater lip vantage: the ship wrapped in hive, the Cyan beacon pulsing from the hold. Kai decides: 'If I overload the reactor core, the membrane over the shaft burns.' Objective: Hold the ship. |
| SB11 | 1470 | [43.7, -20.5] | CP3: last workbench before the stand (Scrap upgrades). The stand starts when Kai interacts with the Reactor_Burn_Console at the hold hatch. |
| SB12 | 1512 | [6, -4] | The stand: Reactor_Burn_Console ring fills in 480 s; HUD shows the burn bar and wave number; Kai: "Drawn to the core. Fine. Come get it." After wave 8 the west membrane burns away and the Throat opens. |
| SB13 | 1623 | [-40.3, 40.3] | Descent: from the spiral Kai sees the root-wrapped cockpit hanging over the pit: 'That's my cockpit. Something's holding it.' (the Heart's pulse starts in the audio, in time with the HUD heart). |
| SB14 | 1874 | [-43.6, -43.6] | CP4: landing workbench; the arena floor, the dais and the pod lie ahead, quiet before the boss. |
| SB15 | 1904 | [12, -14] | Boss intro: the Heart opens its ribs, the cockpit roots tighten; Kai: 'Let her go.' (he believes Lyra is inside). |
| SB16 | 1964 | [-4, 22] | The reveal (see Reveal staging R0-R7): Heart dies, cockpit opens on Kai's body, HUD flatlines and fades, searchlights, Lyra runs through Kai, kneels, turns, white fade to the Prolog cockpit; credits; the post-credit static "...I'll take you home, Kai." |

Rhythm: arrive (quiet, gap) - E1/E2 - overlook vantage - CP1 - descent E3/E4/E5 - CP2 - dark scar E6/E7/E8 (side: Lyra's Camp) - wing field E9/E10 - crater lip E11 - CP3 - STAND E12 (workbench between waves) - Throat E13 - CP4 - boss E14 - reveal.

## Checkpoints (workbenches: refill HP, save, respawn)
| ID | Position | Path s | Area |
|---|---|---|---|
| CP1 | [-193.3, -164.4] | 327 | A7 |
| CP2 | [-187.6, -468.9] | 718 | A6 |
| CP3 | [43.7, -20.5] | 1470 | A1 |
| CP4 | [-43.6, -43.6] | 1874 | C1 |

CP3 is the checkpoint before the stand; CP4 is the checkpoint before the boss. Place each Checkpoint_Workbench 8 m beside the path with a Floodlight_Post (Post_Broken where the light would be dead).

## Side branches, loop and secrets
| ID | Name | Branch start s | Polyline | Reward |
|---|---|---|---|---|
| B1 | Lyra's Camp | 950 | [[-10, -340], [-45, -305], [-85, -285], [-110, -255]] | Memory_Shard 8 (the last Lyra memory) + Ember_Orb + 1 Scrap cache: A cold camp in a pocket the landslide opened: field tent, scan rig, her flashlight, fresh bootprints of a team. The last shard: Lyra's voice recorded here ('Tomorrow at first light, the crater. Hold on, Kai.'). Read as hope by the player; in hindsight she is searching for his body. |
| B2 | Spire Garden Ashes | 1290 | [[215, -72], [252, -55], [262, -20], [250, 25]] | 2 Ember_Orb + 1 Scrap cache: Burnt spire garden of Ch1 B2; the old shard spot is a hive nest guarded by 6 hidden Crawlers (secret guard). |
| B3 | Severed Tail | 1440 | [[57.1, -17.8], [74, 22], [66, 60]] | Ember_Orb + 2 Scrap caches: Ch1 B1 reversed: the tail section is hive-eaten, the black box is gone but the cargo of Scrap is intact. |
| B4 | Throat Ledge | 1682 | [[-9.4, -53.2], [-17.2, -42.7], [-21.2, -31.5]] | Ember_Orb + 2 Scrap caches: A broken ledge on the inner funnel wall that overlooks the arena; the closest look at the roots wrapped around the cockpit before the fight. |
| L1 | Outer Ridge Loop (optional) | 516 to 710 | [[-299.8, -319.7], [-340, -410], [-340, -500], [-265, -545], [-190, -480]] | 2 Ember_Orb + 1 Scrap cache + Fallen Beacon vista: Ch1 L1 revived: optional detour along the outer ridge from the beacon plateau to the Rise foot; no encounters (enemies leash); the vista shows the burning crater and the far searchlight sweeps. |

Secret objects: 1 Lyra memory shard (the last one, B1 Lyra's Camp), Ember orbs x8, Scrap caches x11. Full positions in the JSON `secrets`. The camp tells the story the hindsight way: Lyra's recorded voice, a field tent, fresh bootprints of a team; the player reads hope, the reveal reads: she was searching for his body.

## Landmarks
- LM1 Crashed ship + Hive_Spire_Giant [0, 0] (A1): 40 m hive column and burning hull; seen from every area, the goal
- LM2 Fallen Signal_Beacon_Tower [-285, -300] (A6): toppled across the upper ramp, red/white stutter
- LM3 Cliff Gap entrance [-270, 40] (A7): 3-4 m, 30 m rock gap walked in reverse; the one narrow place
- LM4 Rim Collapse glow [-140, -55] (A7): 40 m chasm of glowing hive flesh east of the ledge
- LM5 Split Hive Spire [-60, -385] (M1): a spire wrapped in hive and split in two, framing the Massif Cut
- LM6 Leaning Wing Spire (hive-grown) [150, -20] (A2): hanging wing still threatens (Ch1 callback)
- LM7 Sink Mouth [-59, 0] (A1): glowing membrane in the west rim that burns open after the stand
- LM8 Cockpit pod on the Dais [-2, 31.5] (C2): root-wrapped pod, seen from the whole descent; reveal location
- LM9 Heart of the Hive [6, -6] (C2): pulsing red-pink core, the arena landmark

## Light sources (global)
- Ship column [0, 0]: orange hull strobes + hive-green veins on the 40 m Hive_Spire_Giant; the chapter's beacon, visible from A7, A6, M1, A2
- Fires all: Fire_Burn_Large / Fire_Patch_Ground (point light 2200 K flicker, 8 m range) in every surface area
- Searchlights (far) [330, 120]: two distant beams sweep the NE rim every 40-60 s from A7 on (the real rescue team approaching); never explained until R3
- Floodlights [0, 0]: Floodlight_Post ring at the stand dies in wave 5; Floodlight_Rig at R3c floods the arena white-blue
- Hive glow all: Glow_Green veins/pods, Glow_Magenta crystals, Glow_Spore dust; strongest in M1, C1, C2
- Moon sky: dim alien moon, Directional rim light 12%, cold blue-violet; no sun
- Flashlight Kai: suit cone range +25% in M1 and C1/C2 where it is the main light
- Heart [6,-6]: Glow_Weak pulse light, intensity follows the heartbeat; the only strong light in the arena in phase 3

## Dressing plan (counts of kit pieces per area; Ch8 pieces marked * are in kitNeeds)

| Piece | A7 | A6 | M1 | A2 | A1 | C1 | C2 | Total |
|---|---|---|---|---|---|---|---|---|
| Alien_Flower_Glow | - | - | 29 | 18 | - | 16 | 9 | 72 |
| Alien_Grass_A | 11 | - | - | - | 12 | - | - | 23 |
| Alien_Grass_B | - | - | - | 11 | - | - | - | 11 |
| Alien_Skeleton_Big | - | - | 1 | - | - | - | 2 | 3 |
| Bones_Small | 3 | 4 | 17 | 11 | 12 | 20 | 22 | 89 |
| Cavern_Ceiling_Edge* | - | - | - | - | - | 24 | 18 | 42 |
| Cavern_Floor_Tile_16* | - | - | - | - | - | - | 22 | 22 |
| Cavern_Pit_Rim_Edge* | - | - | - | - | - | 28 | 11 | 39 |
| Cavern_Ramp_Segment_24* | - | - | - | - | - | 21 | - | 21 |
| Cavern_Wall_Corner_In* | - | - | - | - | - | 8 | 5 | 13 |
| Cavern_Wall_Corner_Out* | - | - | - | - | - | 8 | 5 | 13 |
| Cavern_Wall_Straight_A* | - | - | - | - | - | 40 | 24 | 64 |
| Cavern_Wall_Straight_B* | - | - | - | - | - | 40 | 24 | 64 |
| Checkpoint_Workbench | 1 | - | - | - | 1 | 1 | - | 3 |
| Cliff_Low_A | 18 | 19 | 19 | 15 | - | - | - | 71 |
| Cliff_Low_B | 13 | 15 | 12 | - | 16 | - | - | 56 |
| Cliff_Wall_Corner_In | 9 | 8 | 7 | 4 | 7 | - | - | 35 |
| Cliff_Wall_Corner_Out | 9 | 8 | 7 | 7 | 7 | - | - | 38 |
| Cliff_Wall_End | 7 | 4 | - | 4 | - | - | - | 15 |
| Cliff_Wall_Landslide* | - | 13 | 41 | - | - | - | - | 54 |
| Cliff_Wall_Straight_A | 38 | 32 | 24 | 24 | 25 | - | - | 143 |
| Cliff_Wall_Straight_B | 38 | 32 | 24 | 24 | 25 | - | - | 143 |
| Cockpit_Pod_Wreck* | - | - | - | - | - | - | 1 | 1 |
| CrashedShip_Hive* | - | - | - | - | 1 | - | - | 1 |
| Critter_Husk* | 7 | 6 | 12 | 9 | 12 | 10 | 5 | 61 |
| Dais_Fan_Ramp* | - | - | - | - | - | - | 1 | 1 |
| Dais_Rock_Platform* | - | - | - | - | - | - | 1 | 1 |
| Dead_Shrub_A | 16 | 17 | - | 15 | 14 | - | - | 62 |
| Dead_Shrub_B | 16 | 17 | 14 | 15 | 14 | - | - | 76 |
| Debris_Scrap_A | 18 | 21 | 12 | 33 | 35 | 8 | 7 | 134 |
| Debris_Scrap_B | 18 | 21 | 12 | 33 | 35 | 8 | 7 | 134 |
| Defense_Barricade_Plate* | - | - | - | - | 21 | - | - | 21 |
| Ember_Orb | - | 2 | - | 2 | 1 | 1 | - | 6 |
| Fire_Burn_Large* | 6 | 6 | 4 | 6 | 9 | - | - | 31 |
| Fire_Patch_Ground* | 11 | 13 | 17 | 11 | 16 | - | - | 68 |
| Floodlight_Post | 2 | 1 | - | 2 | 9 | - | - | 14 |
| Floodlight_Post_Broken* | 4 | 3 | - | 2 | 5 | - | - | 14 |
| Floodlight_Rig* | - | - | - | - | - | - | 2 | 2 |
| Ground_Collapse_Edge_A* | 18 | 13 | - | 7 | 9 | - | - | 47 |
| Ground_Collapse_Edge_Corner* | 7 | 4 | - | - | 5 | - | - | 16 |
| Ground_Patch_A | 9 | 11 | 12 | 9 | 9 | - | - | 50 |
| Ground_Patch_B | - | 8 | - | - | 9 | - | - | 17 |
| Ground_Patch_C | 7 | - | 10 | 9 | - | - | - | 26 |
| Ground_Patch_Hive_A* | 16 | 13 | 19 | 15 | 18 | 12 | 9 | 102 |
| Ground_Patch_Hive_B* | 11 | 8 | 14 | 11 | 14 | 10 | 7 | 75 |
| Hive_Egg_Cluster | 7 | 4 | 12 | 9 | 9 | 14 | 4 | 59 |
| Hive_Membrane_Wall* | - | - | - | - | 2 | 16 | 5 | 23 |
| Hive_Overgrowth_Large* | 7 | 5 | 14 | 9 | 9 | 6 | - | 50 |
| Hive_Pod_Tall | 4 | 4 | 12 | 7 | 5 | 10 | 7 | 49 |
| Hive_Spire_Giant* | - | - | 2 | - | 1 | - | - | 3 |
| Hive_Tendrils | 11 | 8 | 17 | 9 | 12 | 16 | 15 | 88 |
| Kai_Body_Seated* | - | - | - | - | - | - | 1 | 1 |
| Lyra_NPC* | - | - | - | - | - | - | 1 | 1 |
| Lyra_Photo* | - | - | - | - | - | - | 1 | 1 |
| Massif_Scar_Slab* | - | 4 | 36 | - | - | - | - | 40 |
| Pebbles_Cluster | 33 | 42 | 48 | 38 | 46 | 24 | 11 | 242 |
| Plateau_Rock_8x8 | 9 | 11 | 12 | - | - | - | - | 32 |
| Ramp_Rock_8m | 3 | 15 | - | 2 | 3 | - | - | 23 |
| Ramp_Rock_8m_Broken* | 2 | 4 | - | - | - | - | - | 6 |
| Reactor_Burn_Console* | - | - | - | - | 1 | - | - | 1 |
| Rescue_Rover* | - | - | - | - | - | - | 1 | 1 |
| Rescue_Trooper* | - | - | - | - | - | - | 4 | 4 |
| Rock_Arch | - | 1 | - | - | - | - | - | 1 |
| Rock_Small_A | 45 | 53 | 53 | 44 | 46 | 24 | 9 | 274 |
| Rock_Small_B | 40 | 42 | 48 | 38 | 35 | 20 | 7 | 230 |
| Rock_Small_C | 22 | 25 | 29 | 22 | 25 | 10 | - | 133 |
| Rock_Spire_Tall | 9 | 8 | 7 | 10 | 3 | - | - | 37 |
| Rock_Spire_Tall_Broken* | 4 | 4 | 7 | 3 | - | - | - | 18 |
| Root_Cockpit_Wrap* | - | - | - | - | - | - | 1 | 1 |
| Root_Cockpit_Wrap_Withered* | - | - | - | - | - | - | 1 | 1 |
| Root_Giant_Curve* | - | - | - | - | - | 6 | 5 | 11 |
| Root_Giant_Straight* | - | - | - | - | - | 14 | 11 | 25 |
| Root_Lane_Lunge* | - | - | - | - | - | - | 8 | 8 |
| Root_Lane_Telegraph_Decal* | - | - | - | - | - | - | 13 | 13 |
| Root_Pillar* | - | - | - | - | - | - | 8 | 8 |
| Root_Wall_Socket* | - | - | - | - | - | - | 8 | 8 |
| Searchlight_Beam_Cone* | - | - | - | - | - | - | 4 | 4 |
| Searchlight_Tower* | - | - | - | - | 2 | - | - | 2 |
| Signal_Beacon_Tower_Fallen* | - | 1 | - | - | - | - | - | 1 |
| Smoke_Column_Base | 3 | - | - | 3 | 6 | - | - | 12 |
| Smoke_Puff_A | 7 | 6 | - | - | 16 | - | - | 29 |
| Smoke_Puff_B | 7 | - | - | 13 | 16 | - | - | 36 |
| Smoke_Puff_C | - | - | 12 | 9 | - | - | - | 21 |
| Spore_Vent | 4 | 2 | 10 | - | 5 | 6 | 4 | 31 |
| Supply_Barrel | - | 4 | - | 4 | 12 | - | - | 20 |
| Supply_Crate | 2 | 4 | 2 | 4 | 12 | 2 | - | 26 |
| Wreck_Cable_Pile | - | 6 | - | 9 | 14 | - | - | 29 |
| Wreck_Cargo_Container | - | - | - | 6 | 7 | - | - | 13 |
| Wreck_Engine_Burning* | - | 2 | - | 3 | 2 | - | - | 7 |
| Wreck_Fuselage_Chunk_Burnt* | 3 | - | - | 3 | 7 | - | - | 13 |
| Wreck_Fuselage_Hive* | - | - | 5 | 4 | 5 | - | - | 14 |
| Wreck_Panel_A | 7 | 11 | - | 15 | 18 | - | - | 51 |
| Wreck_Panel_B | - | - | - | 15 | 16 | - | 9 | 40 |
| Wreck_Panel_Burnt* | 16 | 11 | 7 | 15 | 16 | 10 | 9 | 84 |
| Wreck_Seat | 2 | - | - | 3 | 5 | - | - | 10 |
| Wreck_Wing_Burnt* | - | - | - | 13 | 3 | - | - | 16 |
| Wreck_Wing_Hive* | - | - | - | 9 | - | - | - | 9 |
| **All pieces** | 560 | 576 | 640 | 616 | 700 | 433 | 329 | 3854 |

Pieces that live only in secrets (Memory_Shard 8, Ember_Orb, scrap caches as Supply_Crate) are listed in the JSON secrets. Ch1 totals were 3675; Ch8 is denser in the underground (C1 and C2 are cave walls and roots). Branch interiors get 1.5x the density of their area. Scale Alien_Skeleton_Big x2.5 for the bones in M1 and C2.

## Boundaries and backdrop
- Playable region = union of area outlines + 50 m capsule round the surface path + branch capsules (r 22-24 m, B4 18 m) + C1 annulus + C2 ellipse. Invisible colliders on that edge; visible blockers (cliff walls, collapse edges, root walls, cavern walls) sit within 8 m of the collider so nothing feels like an invisible wall. The camera sees 15 m beyond the player, so finished terrain continues >= 60 m past every collider.
- Surface: the Ch1 Central Massif (centre [80,-330], r 140) stays the soft inner boundary, now cut by M1. Outside: the same Backdrop_Ground_Tile_32 grid (about 911 tiles, JSON `backdrop`), 33 Backdrop_Mesa_A/B (same positions as Ch1, 8 of them near the crater glow orange), Backdrop_Cliff_Ring_Segment ellipse centre [30,-295], radii [650,620], about 249 segments. Ch1 A3-A5 stay visible only as hive-overrun silhouettes in the backdrop (a green glow on the east horizon); no gameplay there.
- Underground: no void ever. The roof is cut away (not rendered) for the top-down camera; every cavern wall rises 16 m past the camera frame and dark rock tile ground continues behind it; Cavern_Ceiling_Edge frames the cut and the breach.
- Fog: surface night colour #150f22, start 30 m, end 150 m, far plane 210 m, low ground fog in M1 and the A2 hollows; underground #0a0612, start 20 m, end 90 m, far 120 m. Skybox: night, dark violet, dim alien moon, red-orange glow over the crater, green glow east. Never bright daylight.

## Flow-field areas (grid must cover the whole nav box; 2 m cells suggested)
| Area | Centre | Half-extents | Grid cells (2 m) |
|---|---|---|---|
| A7 | [-205, -45] | [100, 110] | 100x110 (11000) |
| A6 | [-240, -380] | [100, 110] | 100x110 (11000) |
| M1 | [-15, -345] | [112, 112] | 112x112 (12544) |
| A2 | [215, -30] | [95, 85] | 95x85 (8075) |
| A1 | [0, 0] | [95, 85] | 95x85 (8075) |
| C1 | [0, 0] | [70, 70] | 70x70 (4900) |
| C2 | [0, 0] | [48, 44] | 48x44 (2112) |

One grid is loaded at a time (switch at the area box edge; neighbour boxes overlap only in connector fields, which have no encounters). C1 and C2 share one stage and may share one grid of [0,0] half [70,70] (4900 cells). Branch pockets lie inside or beside their parent box (B1 beyond M1's box: give it its own small grid [-85,-285] half [45,45]). The loop L1 has no encounters (enemies leash).

## kitNeeds (new Blender pieces for Ch8; names/materials per ART_SPEC, budgets: wreck 800, hive 600, walls 600, land 800, scatter 200, smoke 300, ship 5000, character 1500/3000)
| ID | Piece | Group | Size m (x,y,z) | Tri budget | Used in | Note |
|---|---|---|---|---|---|---|
| K01 | Wreck_Fuselage_Chunk_Burnt | wreck | [8, 4, 3.2] | 800 | A7,A6,A2,A1 | Burning variant of Wreck_Fuselage_Chunk: charred Metal_Hull, Glow_Orange cracks, flame socket. |
| K02 | Wreck_Wing_Burnt | wreck | [14, 7, 5] | 800 | A2,A1 | Leaning, half-melted wing (Ch1 Wreck_Wing, burnt); tombstone silhouettes. |
| K03 | Wreck_Engine_Burning | wreck | [6, 4.5, 4.5] | 800 | A2,A1,A6 | Engine half with an open Glow_Orange core; socket for Fire_Burn_Large. |
| K04 | Wreck_Panel_Burnt | wreck | [3, 0.3, 2] | 300 | A7,A6,A2,A1 | Single panel, charred; 2 vertex-colour variants A/B. |
| K05 | Wreck_Fuselage_Hive | wreck | [8, 4, 4.5] | 800 | A2,A1,M1 | Hive-covered fuselage: Hive_Flesh growth over Metal_Hull with Glow_Green veins. |
| K06 | Wreck_Wing_Hive | wreck | [14, 7, 6] | 800 | A2 | Hive-furred wing for the tombstone field. |
| K07 | Hive_Overgrowth_Large | hive | [10, 8, 6] | 600 | A7,A6,M1,A2,A1,C1 | Free-standing hive mound with pods; overlays any wreck. |
| K08 | Hive_Spire_Giant | hive | [6, 6, 40] | 600 | A1,M1 | Tapered 40 m hive column (ship landmark) with a glowing vein spiral; also the Split Hive Spire in M1. |
| K09 | Hive_Membrane_Wall | hive | [8, 6, 1.2] | 600 | A1,C1,C2 | Translucent flesh curtain with veins; the burn-through door at the Sink Mouth and funnel wall lining. |
| K10 | Ground_Patch_Hive_A | walls | [7.8, 0.1, 7.8] | 60 | all | Hive-flesh ground patch with veins (same 60-tri class as Ground_Patch_A). |
| K11 | Ground_Patch_Hive_B | walls | [7.8, 0.1, 7.8] | 60 | all | second variant with pustules. |
| K12 | Ground_Collapse_Edge_A | walls | [8, 4, 3] | 600 | A7,A6,A2,A1 | Crumbled rim: snapped edge with a hanging slab; frames the Rim Collapse and the ramp gap. |
| K13 | Ground_Collapse_Edge_Corner | walls | [8, 8, 3] | 600 | A7,A6,A1 | Corner variant of the collapse edge. |
| K14 | Ramp_Rock_8m_Broken | walls | [8, 8, 3.5] | 600 | A6,A7 | Snapped ramp section with a 3 m gap and a tilted slab (two abreast make the 6 m ramp gap). |
| K15 | Cliff_Wall_Landslide | walls | [12, 6, 8] | 600 | A6,M1 | Scar piece: a cliff face with a rubble fan at its foot. |
| K16 | Massif_Scar_Slab | walls | [8, 8, 4] | 600 | M1,A6 | Tilted Plateau_Rock_8x8 variant forming the ledges of the Massif Cut. |
| K17 | Rock_Spire_Tall_Broken | walls | [5, 5, 14] | 600 | A7,A6,M1,A2 | Snapped Rock_Spire_Tall. |
| K18 | Signal_Beacon_Tower_Fallen | land | [16, 4, 6] | 800 | A6 | Toppled beacon segment across the ramp; Glow_Red/Glow_White stutter sockets. |
| K19 | Cavern_Wall_Straight_A | walls | [12, 4, 16] | 600 | C1,C2 | Cavern wall, hive-veined rock 16 m tall (Ch1 cliff-wall class, kit budget 600). |
| K20 | Cavern_Wall_Straight_B | walls | [12, 5, 16] | 600 | C1,C2 | Variant with an alcove and a root veil. |
| K21 | Cavern_Wall_Corner_In | walls | [10, 10, 16] | 600 | C1,C2 | Inner corner. |
| K22 | Cavern_Wall_Corner_Out | walls | [10, 10, 16] | 600 | C1,C2 | Outer corner. |
| K23 | Cavern_Floor_Tile_16 | walls | [16, 16, 0.6] | 400 | C1,C2 | 16 m cracked cave floor tile (Backdrop_Ground_Tile_32 class). |
| K24 | Cavern_Ramp_Segment_24 | walls | [24, 14, 1.2] | 600 | C1 | One 15-degree arc segment of the Throat spiral ramp at r 54, 24 m wide, with an edge lip; 21 segments. |
| K25 | Cavern_Pit_Rim_Edge | walls | [8, 3, 2.5] | 600 | C1,C2 | Drop edge between the ramp and the arena floor, hanging roots. |
| K26 | Cavern_Ceiling_Edge | hive | [12, 6, 4] | 600 | C1,C2 | Roof fringe with stalactites and hanging roots; frames the cut-away roof and the breach. |
| K27 | Dais_Rock_Platform | walls | [19, 19, 4] | 600 | C2 | Round dais for the cockpit (r 9.5, +4 m). |
| K28 | Dais_Fan_Ramp | walls | [26, 16, 4] | 600 | C2 | Fan ramp 26 m wide up to the dais. |
| K29 | Root_Giant_Straight | hive | [14, 2.4, 2.4] | 600 | C1,C2 | Giant root, 14 m; Heart-to-cockpit cables and wall roots. |
| K30 | Root_Giant_Curve | hive | [12, 12, 2.4] | 600 | C2 | 90-degree arc root. |
| K31 | Root_Cockpit_Wrap | hive | [8, 6, 6] | 600 | C2 | Three root bands and four arms clamping the pod; wrapped state. |
| K32 | Root_Cockpit_Wrap_Withered | hive | [8, 6, 6] | 400 | C2 | Withered swap mesh used after the Heart dies (roots release, then the canopy opens). |
| K33 | Root_Pillar | hive | [4, 4, 5] | 600 | C2 | Root column r 2, 5 m tall, boss cover; crumbles on the Heart death (Gib_01..). |
| K34 | Root_Wall_Socket | hive | [6, 5, 4] | 600 | C2 | Wall socket hole from which a wall root lunges. |
| K35 | Root_Lane_Lunge | hive | [3.5, 3.5, 14] | 1500 | C2 | Animated hazard root (regular alien budget): clips Idle, Telegraph, Lunge, Retract; lane 4 m wide x 30 m. |
| K36 | Root_Lane_Telegraph_Decal | scatter | [4, 0.05, 30] | 60 | C2 | Flat strip of Glow_Weak cracks for the 1.2 s telegraph. |
| K37 | Cockpit_Pod_Wreck | ship | [6, 3.6, 3] | 2500 | C2 | Cockpit pod of the Ch1 ship (ship class <= 5000): glass canopy, pilot seat, dashboard. Sockets Canopy_Hinge, Seat, Door_Mark, Photo_Mount; clip Open (1.6 s). Interior readable from the camera. |
| K38 | Cockpit_Interior_Set | ship | [4, 3, 2.4] | 2000 | Prolog shot | Prolog/finale cockpit interior set: dashboard with Lyra_Photo, seat, window; used for the last white-fade shot. |
| K39 | Kai_Body_Seated | ship | [1, 0.8, 1.2] | 1200 | C2 | Kai as a body in the pilot seat: helmet, suit, hand holding the photo (below the 3000 Player budget). |
| K40 | Lyra_Photo | scatter | [0.15, 0.1, 0.01] | 80 | C2, Prolog | Photo frame prop (Memory_Shard class, 80 tris). |
| K41 | Rescue_Rover | ship | [6.5, 3.2, 3.2] | 2500 | C1,C2 | Rescue team tracked vehicle; sockets Searchlight_L, Searchlight_R, Floodlight_Mount, Door_Side; drives the ramp (24 m wide). |
| K42 | Floodlight_Rig | land | [2.4, 2.4, 6] | 800 | C2,A1 | Mast with four lamps (Glow_White); mounted on the Rover and ground tripod variant; the white-blue flood of the reveal. |
| K43 | Searchlight_Tower | land | [2, 2, 9] | 800 | A1 | Rotating searchlight tower of the surface rescue team (final pull-up shot). |
| K44 | Searchlight_Beam_Cone | smoke | [4, 40, 4] | 48 | C1,C2,A1 | Additive light-shaft cone, 2 sizes (searchlight 4x40 m, handheld 1.5x12 m); animated sweep in Unity. |
| K45 | Lyra_NPC | ship | [0.7, 0.5, 1.7] | 3000 | C2 | Lyra, parka and flashlight (Player-class 3000): clips Run, Kneel, TurnBack, Call. |
| K46 | Rescue_Trooper | ship | [0.7, 0.5, 1.8] | 1500 | C2 | Rescue team member (regular budget 1500); 4 instances share the mesh. |
| K47 | CrashedShip_Hive | ship | [24, 12, 9] | 5000 | A1 | Ch1 ship, hive-wrapped and nose-down: cracked open at the hold, torn nose over the breach; ship budget 5000. |
| K48 | Reactor_Burn_Console | land | [2.2, 1.6, 1.8] | 800 | A1 | The interactive console at the hold with a Glow_White burn ring (stand progress). |
| K49 | Defense_Barricade_Plate | scatter | [6, 0.6, 1.1] | 500 | A1 | Stand barricade with Hazard_Yellow stripes (barricade <= 600), low cover waist height <= 1.1 m. |
| K50 | Fire_Burn_Large | smoke | [3, 3, 4] | 120 | A7,A6,M1,A2,A1 | Flame cards + Glow_Orange point light socket (Smoke group budget 300). |
| K51 | Fire_Patch_Ground | smoke | [2, 2, 1] | 80 | A7,A6,M1,A2,A1 | Small ground flames. |
| K52 | Floodlight_Post_Broken | land | [0.6, 0.6, 4] | 300 | A7,A6,A2,A1 | Askew post, sparking. |
| K53 | Critter_Husk | scatter | [0.6, 0.5, 0.3] | 150 | all | Dead/twitching Critter_Skitter pile for the eerie living world (scatter budget 200). |

53 pieces, 42758 tris if each is built once. Covered: burning debris (K01-K04, K50-K52), hive-covered wreckage and growth (K05-K11, ship K47), collapsed ground (K12-K18), cavern walls, floor, ramp and dais (K19-K28), giant roots (K29-K36), cockpit wreck with interior pilot seat, interior set, body and photo (K37-K40), rescue vehicle and floodlight rig (K41-K42), searchlights (K43-K44), the characters Lyra and troopers (K45-K46), stand props (K48-K49) and eerie critters (K53).

## Known limits
- Heights, depths and shot coordinates are targets for the greybox, not measured. The enemy mix per wave and the 480 s stand length are untested; tune after a phone play-test. Piece counts are design targets, not checked against tri budgets or the actual CraterKit export. The cockpit/dais positions assume the ship nose at +z; the boss yaw assumes the Heart front is local -Y. Hollow noise rules inside the stand need a design pass (Hollows hunt by sound, the stand is loud by definition). Camera FOV/pitch values assume the Cinemachine game camera and are placeholders for Timeline.
