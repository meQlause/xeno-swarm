# Ch7 "Sunken Lab" - Level Layout

Pure design; machine-readable twin: `Ch7_Layout.json`, map: `Ch7_Layout.png`. Units metres, Unity axes (x right, z forward/north, y up), start at origin. All positions are [x, z].

## Overview
- Main path: **2048 m** along the polyline (31 waypoints), about 6 min of pure running at 6 m/s (in water at 0.7x it takes closer to 7); with 12 encounters, stealth, the CCTV room, the valve puzzle and the boss 25-35 min. The path winds north-east through eight great halls (turns of 3-98 degrees), ending at the boss hall in the north-east.
- 8 areas, all large halls and atriums 110-160 m across (the Great Tank Hall is 120 m round): lift landing atrium, flooded atrium, pump hall, tank farm, security block, specimen gallery, drain hall, great tank hall. They are joined by broad hall floors 100 m wide (open ground with pillars, tanks and pipe forests on the flanks); no corridor is the main way. Ventilation ducts (1.8 m wide) are optional sneak routes only (D1-D3).
- 5 side branches (B1-B5), 1 optional loop (L1: dry steel gantry), 3 vent duct routes, 12 encounters (87 enemies counted, 10 of them Hollows), 4 checkpoints, 7 height changes, 8 landmarks, 7 knee-deep water zones.
- Roster: Crawler, Spitter, Sporeling, Stalker, Carapace, Mimic copies, Hollow (stealth), boss The Rememberer. No Burrowers (water floor), no Leviathan.
- Water rules: knee-deep zones (marked on the map in blue; water mesh Water_Plane_Large, collider tag Water_Knee) slow the player to 0.7x (the sump 0.6x), triple the footstep noise and spawn splash rings; the flow field gives enemies the same cost multiplier (Crawlers 0.8x, Hollows ignore the slowdown but make loud splashes). Catwalks and platform slabs are dry.
- Lighting profile (MAPS: flooded dark with red alarms): no sky; near-black ambient (#0b1220 fog), rotating red alarm sweeps, cyan lamps under the water, teal-green vat glow in the tank farm, pale white nest glow in the gallery, the Great Tank's teal glow as the goal beacon; the flashlight cone stays the primary light. Roofs are never drawn: the camera sees open halls with 7-16 m walls fading when between the camera and the player.
- Guidance: the Great Tank glow (LM4) is visible from A4 on and grows; red alarm sweeps and the red flood-gate beacon mark the way; floor strips (Emergency_Strip_Red) run along the main flow; arrows are never used.

## Areas (in sequence)
| # | Name | Centre | Size (w x d) | Ground y | Path s range (m) | Nav box centre / half-extents |
|---|---|---|---|---|---|---|
| A1 | Lift Landing Atrium | [0, 0] | 120 x 100 (rot 0 deg) | +0 (rim +8) | 0-70 | [0, 0] / [70, 60] |
| A2 | Flooded Atrium | [241, 123] | 150 x 120 (rot 0 deg) | -4 (rim -4) | 200-400 | [241, 123] / [85, 70] |
| A3 | Pump Hall | [370, 302] | 130 x 110 (rot 0 deg) | -4 (rim -4) | 520-660 | [370, 302] / [75, 65] |
| A4 | Tank Farm | [370, 526] | 160 x 130 (rot 0 deg) | -6 (rim -6) | 780-970 | [370, 526] / [90, 75] |
| A5 | Security Block | [213, 661] | 110 x 90 (rot 0 deg) | -2 (rim -2) | 1070-1180 | [213, 661] / [65, 55] |
| A6 | Specimen Gallery | [78, 818] | 140 x 110 (rot 10 deg) | -2 (rim -2) | 1300-1450 | [78, 818] / [85, 75] |
| A7 | Drain Hall | [302, 941] | 130 x 100 (rot 0 deg) | -8 (rim -8) | 1600-1740 | [302, 941] / [75, 60] |
| A8 | Great Tank Hall | [570, 1060] | 120 x 120 (rot 0 deg) | -8 (rim -5) | 1930-2050 | [570, 1060] / [70, 70] |

Connector floors between areas (open hall floor 100 m wide, columns, tank rows and pipe forests on the flanks): A1-A2 s 70-200 (stairs and drowned floor), A2-A3 s 400-520, A3-A4 s 660-780, A4-A5 s 970-1070 (stairs up), A5-A6 s 1180-1300, A6-A7 s 1450-1600, A7-A8 s 1740-1930 (flood gate and the approach). Connectors hold no encounters.

### A1 Lift Landing Atrium
- Mood / light: Flooded dark with red alarms: rotating red lights sweep an empty lobby, a dim strip along the ceiling, a calm automated voice repeating a flood protocol; the quiet before the water.
- Memorable: The wire elevator cage hangs on its shaft at the west wall; a dry upper deck with a balustrade looks over the first flooded stairs; an alarm siren cycles, the only sound.
- Light sources: 6 Alarm_Light_Rotating (Glow_Red), Emergency_Strip_Red along the balcony, Light_Hall_Fluorescent (2 of 8 flicker), Floodlight_Post at CP0, cyan glow from below on the stairs.
- Living world: Water dripping from 6 Drip_Source, 3 Critter_Skitter-like pale rats near the lockers that flee, dust motes (red in the alarm sweep), the siren, distant metal groans, a bubbling hiss.
- Boundaries: Hall_Wall_Straight/Corner ring 55-60 m off the line with Hall_Pillar_Square rows; the only exits are the east stairs (8 m x 5 abreast) and the north doorframe (D2, closed); beyond the walls: Backdrop_Concrete_Wall_Segment and cavern rim.
- Rooms (roof hidden / cutaway while the player is inside; walls to 3 m height fade when between camera and player):
  - R1 Elevator Cage Platform - centre [18.1, -3.4], 26 x 26 m, floor y +0: Start platform around Elevator_Cage; CP0 workbench beside it.
- Flow-field nav bounds: centre [0, 0], half-extents [70, 60]

### A2 Flooded Atrium
- Mood / light: Cyan underwater lamps and red alarm sweeps on black water, knee-deep over the whole floor; cold wet reflections, long ripples; a patrolling Hollow turns every sound into danger.
- Memorable: A grand lab atrium drowned to the knee: a shattered skylight frame, stairs down into water, dry stepping platforms and fallen slabs, a Hollow slowly walking a loop; splashes carry.
- Light sources: 8 Lamp_Underwater_Cyan under the water, 4 Alarm_Light_Rotating, Emergency_Strip_Red on the west gallery, Floodlight_Hall_Wall x4 (2 flicker), faint light from the broken skylight.
- Living world: Water dripping and ripples that spread when anything moves, 5 pale Critter_Floater-like jellies drifting under the surface, fish-like shadows (decor), sparks from 4 cable piles, steam from a vent, creaking girders.
- Boundaries: Hall_Wall ring and Glass_Wall_Intact windows 60+ m off the line (west and north); south: collapsed ceiling debris heap and deep black water (impassable decor, no void: water plane continues under the dark); east: Pillar row and the doorframe to the Pump Hall.
- Flow-field nav bounds: centre [241, 123], half-extents [85, 70]

### A3 Pump Hall
- Mood / light: Constant thunder of pumps masks small sounds (a loud zone), red alarms, steam, wet black steel; the chapter's best sneaking space and its loudest.
- Memorable: A pump room of three giant pumps and a pipe forest, with a lattice of catwalks 2.5 m above the water; a control booth above the west side; thick steam columns.
- Light sources: Alarm_Light_Rotating x5 on the pump tower, Emergency_Strip_Red along the catwalks, Glow_Orange furnace glow from the Boiler_Tank, Lamp_Underwater_Cyan in the pit, steam lit red.
- Living world: Pump thrum (loud zone), steam hiss, pipes knocking, water spraying from leaks, sparks, a swinging chain, rats scuttling under catwalks, rippled water pulsing with each pump stroke.
- Boundaries: Walls 60 m off with pipe forests (Pipe_Cluster_Large) and Hall_Wall; west side: the control booth and a stack of Boiler_Tank; south: a tank wall (Tank_Large row) before the Tank Farm; east: a pump wall; all dense.
- Rooms (roof hidden / cutaway while the player is inside; walls to 3 m height fade when between camera and player):
  - R2 Pump Control Booth - centre [398.6, 303.4], 28 x 20 m, floor y -1.5: Catwalk-level office above the pump pit; log terminal and a Valve_Wheel_Lure; reached by Catwalk_Stairs.
- Flow-field nav bounds: centre [370, 302], half-extents [75, 65]

### A4 Tank Farm
- Mood / light: Teal-green bioluminescent glow from the vats against red alarms; sickly light on wet floors; spores drifting; the central giant tank glowing in the distance.
- Memorable: Rows of 12 m storage tanks like a city block with 10 m aisles between them, burst vats leaking glowing fluid, hive growth on the pipes; between the rows lie flooded channels. The Great Tank glows beyond the south wall.
- Light sources: Glow_Green/Glow_Spore in vats (Hive_Pod_Tall glow), Alarm_Light_Rotating x3, Emergency_Strip_Red on the tank walkways, Lamp_Underwater_Cyan in channels, Tank_Giant_Central glow on the horizon.
- Living world: Spore wisps drifting (floaters) 14, glowing fluid dripping, tank hum, water ripples in the channels, hive growth pulsing, creaking steel, 4 Critter_Floater near burst vats, distant Hollow wails.
- Boundaries: Tank rows form soft walls; outer wall: Hall_Wall_Tall_Backdrop and Pipe_Cluster_Large banks 60+ m off; hive growth and rubble close the corners; no void: the far tank rows continue as Backdrop_Pillar_Far and Backdrop_Pipe_Bundle_Far into fog.
- Flow-field nav bounds: centre [370, 526], half-extents [90, 75]

### A5 Security Block
- Mood / light: The calm interior: dim white security lights, one clean cyan screen glow, the alarm distant and muffled; a safe place to breathe, until the monitors say otherwise.
- Memorable: A dry raised block of security rooms: a hub with a map table, the CCTV room with a wall of 12 monitors, a break room and a server closet; the door lets nothing in but the Hollows' absence.
- Light sources: CCTV_Monitor_Wall (Glow_Cyan static), Light_Hall_Fluorescent (steady white, 2 flicker), a desk lamp, Emergency_Strip_Red only in the corridors outside, CP2 Floodlight_Post.
- Living world: A kettle ticking, static hiss from the monitors, a ventilation fan, a clock; muffled alarm outside; no critters. The only room where the sound floor drops to almost silence.
- Boundaries: Hall_Wall shells with 3 m fader; windows (Glass_Wall_Intact) show the dark flooded halls (no void: water plane and far walls continue); two doors, W and E (both 8 m wide).
- Rooms (roof hidden / cutaway while the player is inside; walls to 3 m height fade when between camera and player):
  - R3 Security Hub - centre [240, 640], 44 x 34 m, floor y -2: Map table and terminals, 2 doors W/E; E8 Stalkers cut the lights here.
  - R4 CCTV Room - centre [190, 664], 36 x 28 m, floor y -2: The wall of 12 monitors (CCTV_Monitor_Wall); body-bag footage beat SB8; doors N and S (8 m).
  - R5 Break Room - centre [240, 685], 30 x 24 m, floor y -2: Bunks, kettle, a Memory_Shard in a drawer (B4 side).
  - R6 Server Closet - centre [183, 630], 20 x 18 m, floor y -2: Hardware closet, scrap cache; Vent_Grate_Entrance to the Gallery duct D3.
- Flow-field nav bounds: centre [213, 661], half-extents [65, 55]

### A6 Specimen Gallery
- Mood / light: Pale white-blue nest glow, red alarm sweeps through broken glass, wet echoing; whispers from the speakers; the Hollows' lair, dread over fear.
- Memorable: A gallery of broken glass walls and shattered specimen cases around a central open floor with pale Hollow nests; four Hollows pace between them; fallen glass lights the floor like ice.
- Light sources: Glow_White on nest mounds and cases (Hollow eyes), Alarm_Light_Rotating x3, Emergency_Strip_Red along the case rows, Glass_Shard_Cluster glints, 6 Light_Hall_Fluorescent flickering.
- Living world: Faint whispers from the PA speakers, dripping, glass ticking as it settles, Hollow wails far off, water ripples, 8 pale Critter_Floater near nests, chittering in the dark; dust motes.
- Boundaries: Glass_Wall_Broken rows and the specimen cases form the walls 55-60 m off; north: the Cold Store and a Hall_Wall tier; south: the drain-hall approach pipe forest; Hive_Tendrils grow over broken glass; no void: the dark halls continue behind glass.
- Rooms (roof hidden / cutaway while the player is inside; walls to 3 m height fade when between camera and player):
  - R7 Cold Store - centre [87.2, 837.0], 30 x 24 m, floor y -2: Side room with scrap (B5); guarded by 3 hidden crawlers.
- Flow-field nav bounds: centre [78, 818], half-extents [85, 75]

### A7 Drain Hall
- Mood / light: Deep cold: the lowest dry-ish floor, red alarm pulses, water pouring from huge outfalls, thick fog low over the sump; the Rememberer's voice speaks from the PA clearly for the first time.
- Memorable: A cavernous drain hall with a sump (the deepest water in the chapter, still knee-deep for the player), three giant valve wheels, a long ramp down, and the flood gate to the tank hall in the east wall.
- Light sources: Alarm_Light_Rotating x5, Emergency_Strip_Red along the outfalls, Lamp_Underwater_Cyan in the sump, a red flood-gate beacon (Glow_Red) above the Blast_Door_Large, the glow of the Great Tank leaking from beneath the gate.
- Living world: Outfall roar (loud zone near the outfalls), echoing drips, valve hiss, sparks, 6 Critter_Floater, fog layer low over the water; Hollow wails; the PA whisper 'Kai'.
- Boundaries: Walls: Hall_Wall_Tall_Backdrop 60+ m off with outfall pipes (Pipe_Cluster_Large); north and south: Tank_Large banks and rubble; the flood gate wall at the east; beyond: the Great Tank Hall; no void.
- Rooms (roof hidden / cutaway while the player is inside; walls to 3 m height fade when between camera and player):
  - R8 Valve Gallery - centre [288.9, 904.8], 36 x 24 m, floor y -8: Raised gallery with the 3 drain valves V1-V3 (see Flood gate puzzle).
- Flow-field nav bounds: centre [302, 941], half-extents [75, 60]

### A8 Great Tank Hall
- Mood / light: Cold teal from the giant tank against red alarm flashes, the water rippling in rings, a vast dark circular hall; the Rememberer's pale light, Lyra's face glowing in the glass.
- Memorable: A circular hall 120 m across around a 32 m glass tank (24 m high) with a catwalk ring, a ring of 6 tall vats, pillars and a moat of knee-deep water; the nest of The Rememberer. See Boss arena.
- Light sources: Tank_Giant_Central teal glow (Glow_Cyan), Alarm_Light_Rotating x8 on pillars, Emergency_Strip_Red on the catwalk ring, Lamp_Underwater_Cyan x12 in the moat, Glow_White on the boss mask.
- Living world: Water ripples in concentric rings, slow bubbles in the tank, sparks from ceiling cables (hazard tell), glass ticking, whispers; no critters.
- Boundaries: Hall_Wall_Tall_Backdrop ring at r 60-65 with Hall_Pillar_Round rows; the catwalk ring at r 48-56; the west door (flood gate) and the north service lift; beyond the wall: dark concrete and pipe bundles in fog.
- Flow-field nav bounds: centre [570, 1060], half-extents [70, 70]

## Main path waypoints
(0,0), (56,45), (118,28), (179,78), (241,134), (297,112), (336,185), (381,241), (336,325), (392,375), (381,442), (336,493), (403,538), (358,588), (302,610), (252,638), (196,661), (157,672), (123,734), (67,784), (56,840), (112,885), (179,896), (241,935), (302,952), (370,918), (437,974), (488,1004), (525,1035), (540,1085), (590,1118)

Turns at waypoints (deg, + = left): -54, 55, 3, -64, 83, -11, 67, -76, 58, 32, -98, 98, 27, -8, 7, 7, -46, 19, -37, -62, -29, 23, -17, -42, 66, -9, 9, 33, -40.

## Height changes (all walked, none are cliffs)
| ID | Where | Position | What |
|---|---|---|---|
| H1 | Atrium stairs (A1/A2) | [73.5, 40.2] | stairs down 0 to -4 over 24 m, 5 Stair_Run_8m abreast (40 m); vantage reveals the atrium and its Hollow (path s 70-110) |
| H2 | Pump catwalk network (A3) | [359.0, 282.1] | optional catwalks at -1.5 (2.5 m above the water) with Catwalk_Stairs; dry but clanging; main line is the floor (path s 540-620) |
| H3 | Tank farm descent (A4) | [368.8, 455.8] | ramp down -4 to -6 over 30 m, 6 Ramp_Floor_8m abreast; vantage: the Great Tank glow (path s 760-800) |
| H4 | Security stairs (A4/A5) | [309.2, 607.2] | stairs up -6 to -2 over 40 m, 5 abreast, into the dry block (path s 1000-1060) |
| H5 | Gallery steps (A6) | [57.7, 831.2] | 2 low steps, -2 to -2.6 into the sunken gallery floor (path s 1370-1385) |
| H6 | Drain Hall descent (A7) | [248.8, 937.2] | long ramp -2.6 to -8 over 60 m, 6 abreast; the loud outfalls ahead (path s 1590-1660) |
| H7 | Arena ring (A8) | [541.5, 1086.0] | arena floor -8; the catwalk ring at -5 reached by 4 gangway ramps; vantage from the ring over the whole hall (path s 1930-2040) |

Ground y along the path: s0:0, s70:0, s110:-4, s520:-4, s660:-4, s770:-4, s800:-6, s1000:-6, s1060:-2, s1370:-2, s1385:-2.6, s1590:-2.6, s1660:-8, s2048:-8. Vantage points: atrium stairs (H1) reveal the drowned atrium and its Hollow, tank farm descent (H3) reveals the Great Tank glow, security stairs (H4) reveal the dry block, drain hall ramp (H6) reveals the sump and the flood gate, the arena catwalk ring (H7) reveals the whole boss hall.

## Encounters
| ID | Name | Area | Trigger (s, pos, r) | Count | Mix | Spawns (kind pos xN) | Pacing |
|---|---|---|---|---|---|---|---|
| E1 | Lift Welcome | A1 | s50 [39.0, 31.3] r16 | 4 | 4 Crawler | vent [39.0, 45.3] x2; vent [39.0, 17.3] x2 | short warm-up after the lift: 4 crawlers drop from vent grates in the lobby; teaches the flooded stairs ahead. |
| E2 | The First Hollow | A2 | s240 [197.6, 94.8] r20 | 1 | 1 Hollow | patrol [197.6, 112.8] x1 | stealth tutorial: one Hollow walks loop H1; the prompt explains 'walk slowly' and the HUD shows the noise ring; sneaking past or shooting both work. |
| E3 | Atrium Swarm | A2 | s335 [274.9, 120.7] r22 | 10 | 8 Crawler, 2 Spitter | water_burst [271.1, 142.4] x4; water_burst [271.1, 99.0] x4; balcony [299.3, 129.6] x2 | 8 crawlers erupt from the flooded floor (splash noise draws them), 2 Spitters on the north balcony; use pillars and the dry slabs. |
| E4 | Pump Hollows | A3 | s545 [366.0, 268.9] r18 | 2 | 2 Hollow | patrol [366.0, 286.9] x1; patrol [366.0, 250.9] x1 | two Hollows pace the pit (H2, H3); the pump roar masks sound (radius x0.5) so sneaking is easy here; shooting reveals position. |
| E5 | Pipe Spitters | A3 | s620 [344.5, 332.6] r22 | 9 | 3 Spitter, 6 Crawler | catwalk [336.5, 346.5] x3; vent [344.5, 310.6] x3; vent [366.5, 332.6] x3 | 3 Spitters on catwalks, crawlers from vents; the open pit floor lets the player kite; CP1 right after. |
| E6 | Vat Burst | A4 | s820 [336.3, 493.2] r22 | 12 | 8 Sporeling, 4 Crawler | vat_burst [336.3, 513.2] x4; vat_burst [336.3, 473.2] x4; vent [360.3, 493.2] x4 | vats burst on the walk through the first aisles: 8 Sporelings (poison clouds, short sight in the teal haze) and 4 crawlers; keep moving. |
| E7 | Carapace Row | A4 | s930 [383.1, 560.1] r24 | 8 | 2 Carapace, 6 Crawler | aisle [383.1, 582.1] x1; aisle [383.1, 538.1] x1; vent [409.1, 560.1] x6 | two Carapaces walk down the tank aisles toward the player (roll behind, rockets and shots to the back) with 6 crawlers on the flanks; the big open aisle is 12 m wide. |
| E8 | Lights Out | A5 | s1090 [247.4, 639.9] r14 | 3 | 3 Stalker | vent [247.4, 651.9] x1; vent [247.4, 627.9] x2 | the security hub lights cut: 3 Stalkers lunge only when the strips flicker; short, then the CCTV room and CP2. |
| E9 | The Nest | A6 | s1345 [64.5, 796.9] r20 | 4 | 4 Hollow | patrol [64.5, 808.9] x1; patrol [64.5, 782.9] x1; patrol [82.5, 796.9] x1; patrol [50.5, 796.9] x1 | the stealth gauntlet: 4 Hollows on 4 overlapping loops (H4-H7) across the open gallery; the duct D3 bypasses it entirely; a mistake becomes a fight in the open. |
| E10 | Glass Breaks | A6 | s1410 [72.4, 853.2] r22 | 8 | 6 Crawler, 2 Stalker | case_burst [79.4, 865.3] x3; case_burst [65.4, 841.1] x3; vent [90.4, 853.2] x2 | leaving the nest: the remaining specimen cases burst; 6 crawlers and 2 Stalkers; spread-out cases give 3 lanes. |
| E11 | Drain Hall Rush | A7 | s1650 [287.3, 947.9] r24 | 13 | 3 Hollow, 8 Crawler, 2 Spitter | patrol [287.3, 969.9] x1; patrol [287.3, 925.9] x1; patrol [313.3, 947.9] x1; outfall [263.3, 947.9] x8; balcony [287.3, 975.9] x2 | the Valve puzzle under noise: 3 Hollows on loops H8-H10 hear each valve turn; crawlers pour from the outfalls when the gate opens. |
| E12 | The Rememberer | A8 | s1960 [531.9, 1057.9] r30 | 13 | 1 Rememberer, 12 Mimic | boss [531.9, 1057.9] x1 | boss fight in the Great Tank Hall; adds spawn in waves of 2-3 Mimic copies near the vats (12 over the fight); see Boss arena. |

Enemy count ramp: 4, 1, 10, 2, 9, 12, 8, 3, 4, 8, 13, 13 (total 87). Spawn kinds: vent (grate), water_burst (from the flooded floor), balcony/catwalk (elevated Spitters), vat_burst, aisle, case_burst, outfall, patrol (a Hollow starts on its loop at that point), boss. Waves inside one encounter come 6 s apart. Trigger fires once when the player enters the radius; Hollow encounters trigger when a Hollow hears the player or when entering the radius with weapon fire; enemies only wake inside the area nav box.

## Pacing and story beats
| ID | s | Position | Beat |
|---|---|---|---|
| SB1 | 0 | [0.0, 0.0] | Kai rides the wire elevator down from the outpost's shaft; the sign 'SUBLEVEL 4 - XENOBIOLOGY ANNEX'; the HUD still shows comms jammed; an automated voice repeats the flood protocol; Kai: 'Lyra's tracks led down here.' |
| SB2 | 90 | [73.5, 40.2] | The stairs: the water begins (knee-deep). Prompt: 'Water slows you and splashes carry.' |
| SB3 | 240 | [197.6, 94.8] | First Hollow: prompt 'Hollows are blind - they hunt by sound. Walk slowly (hold the slow-walk stick) to stay quiet, or fight.' Kai whispers: 'What the hell is that?' |
| SB4 | 420 | [325.9, 166.1] | Quiet beat: the pump hall thunder; a pump-room log: 'The specimens strip the wrecks first... the queen wears what it remembers.' (links to Ch2, misdirection about Lyra copies). |
| SB5 | 560 | [359.0, 282.1] | Pump Control Booth: a Memory_Shard-free log screen; a Valve_Wheel_Lure demo: turning it makes a loud hiss at the far end, Hollows turn toward it (the lure tutorial). |
| SB6 | 780 | [362.2, 463.3] | Tank Farm: the first sight of the Tank_Giant_Central glow beyond the south wall; Kai: 'What are they growing down here?' |
| SB7 | 990 | [337.1, 596.2] | Quiet beat after the tanks: a long walk across the flooded channels, rows of empty vats, hive growth; the alarm fades behind. |
| SB8 | 1146 | [195.6, 661.1] | CCTV ROOM: 12 monitors, heavy static. Eleven show flooded halls and Hollows; one tuned feed shows a rescue team in snow lifting a body bag at a wreck (the crashed ship is only debris and static; timestamp garbled). Kai: 'Is that... Lyra's team?' and, quieter, 'Is that her?' (the player fears Lyra is dead). The monitors are shown water damaged to cover the static. |
| SB9 | 1192 | [154.2, 677.2] | CP2 in the Security Block; a Lyra Memory_Shard in the break room (B4): a memory of Lyra's laugh. |
| SB10 | 1320 | [75.9, 776.1] | Specimen Gallery: the PA speakers whisper 'Kai...' in Lyra's voice; Kai hesitates; the nest in front. (Rememberer's lure) |
| SB11 | 1600 | [239.4, 934.0] | Drain Hall: the PA speaks clearly: 'Kai. I'm here. Come to the tank hall.' Kai: 'Not again.' (He suspects a trap but goes.) The 3 valves puzzle begins. |
| SB12 | 1780 | [399.7, 942.8] | Flood gate opens: vantage onto the Great Tank Hall: the giant tank, a pale figure standing inside the glass, in Lyra's silhouette. |
| SB13 | 1930 | [520.4, 1031.1] | Boss intro cutscene: the Rememberer unfolds from the tank wearing Lyra's face and voice: 'You came back.' She lowers her mask over her face; the fight begins. |
| SB14 | 2000 | [549.8, 1091.5] | At 33% of the boss HP (Phase 3): the Rememberer whispers in Lyra's voice: 'She's not coming back for you.' (heard as: Lyra is dead; true meaning: she came back for his body). |
| SB15 | 2040 | [583.2, 1113.5] | Boss death: Ember burst (4 Ember_Orb), the tank water drains, the service lift rises; Kai alone: 'Keep going. The crater.' Level end (next: Ch8 Last Light). |

Rhythm: lift - E1 - stairs down - first Hollow E2 (stealth tutorial) - E3 swarm - quiet pump walk - E4 sneak - E5 - CP1 - tank farm E6/E7 - quiet - Security Block E8 - CCTV room beat - CP2 - gallery stealth gauntlet E9 - E10 - drain hall puzzle E11 - CP3 - flood gate - boss E12 - lift up.

## Checkpoints (workbenches: refill HP, save, respawn)
| ID | Position | Path s | Area |
|---|---|---|---|
| CP0 | [12.2, -5.6] | 6 | A1 |
| CP1 | [363.9, 363.4] | 655 | A3 |
| CP2 | [145.4, 672.4] | 1192 | A5 |
| CP3 | [368.8, 929.8] | 1735 | A7 |

Place each Checkpoint_Workbench 8-10 m beside the path with a Floodlight_Post, on dry ground (a platform slab if the area is flooded). CP3 sits in the Drain Hall before the flood gate so the boss fight always restarts from the arena door; Hollows never enter checkpoint radii (they 'do not hear' inside).

## Side branches, loop and secrets
| ID | Name | Branch start s | Polyline | Reward |
|---|---|---|---|---|
| B1 | Dry Archive | 330 | [[270.3, 122.5], [250.3, 152.5], [240.3, 172.5]] | Memory_Shard 1 (Lyra) + Ember_Orb: A raised dry records room beside the atrium: Lyra's memory shard 'The day I told him I was scared of the sea.' |
| B2 | Pump Basement | 590 | [[344.8, 308.6], [364.8, 333.6], [379.8, 353.6]] | Ember_Orb + 2 Scrap caches: Down a ladder under the pump pit: a dry basement with a hidden stash. |
| B3 | Tank Maintenance Loft | 870 | [[377.8, 521.1], [347.8, 501.1], [332.8, 476.1]] | Ember_Orb + 3 Scrap caches: A catwalk loft over the tank rows; quiet, dry. |
| B4 | Break Room Shard | 1085 | [[252.0, 638.0], [252.0, 668.0], [254.0, 682.0]] | Memory_Shard 2 (Lyra) + 1 Scrap cache: A drawer in the break room: Lyra's memory shard of Kai's wedding vow. |
| B5 | Cold Store | 1390 | [[56.8, 840.6], [86.8, 880.6], [96.8, 892.6]] | Ember_Orb + 2 Scrap caches: Side room beyond the gallery; guarded by 3 hidden Hollows' worth of crawlers (secret guard, not counted). |
| L1 | Service Gantry Loop (optional) | 700 to 1020 | [[389.4, 391.1], [470, 440], [490, 560], [440, 640], [330, 660], [309.2, 607.2]] | 2 Ember_Orb + 1 Scrap cache + Great Tank vista: Optional steel gantry over the tank farm's east side: dry but loud (catwalks clang: noise x1.5), views of the Great Tank; rejoins before the Security Block; no encounters. |

Secret objects: memory_shard x2, ember x7, scrap_cache x11. Full positions in the JSON `secrets`.

## Landmarks
- LM1 Elevator cage [-38, -4] (A1): Wire cage on the shaft with a red alarm sweep: the start frame
- LM2 Shattered skylight frame [241, 150] (A2): Skylight lattice above the flooded atrium, moonless cyan lamps below
- LM3 Pump tower [370, 310] (A3): Three giant pumps and a steam stack with a red beacon; heard before seen
- LM4 Great Tank glow [370, 560] (A4): A teal glow beyond the south wall of the tank farm: the goal, visible from A4 through A7
- LM5 CCTV wall glow [196, 661] (A5): Cyan monitor glow through the security windows
- LM6 Nest glow [78, 818] (A6): Pale white nest glow in the gallery
- LM7 Flood gate beacon [370, 960] (A7): Red beacon over the Blast_Door_Large
- LM8 Giant tank [570, 1060] (A8): 32 m glass cylinder with the nest inside, the boss arena centre

## Water zones
Water zones (blue on the map; every one is knee-deep, 0.5 m): speed factors apply to the player and the flow field; footstep noise in water is about 2x (see Stealth layer).

| Zone | Area | Centre | Size | Speed | Note |
|---|---|---|---|---|---|
| W1 | A2 | [241, 123] | 142 x 112 | x0.7 | whole atrium floor is knee-deep; dry platform slabs (Platform_Slab_8x8 x10) and the stairs are dry |
| W2 | A3 | [350, 302] | 66 x 96 | x0.7 | the pump pit (west half); catwalks stay dry |
| W3 | A4 | [340, 540] | 24 x 120 | x0.7 | west flooded channel between tank rows |
| W4 | A4 | [410, 520] | 24 x 120 | x0.7 | east flooded channel |
| W5 | A6 | [78, 818] | 90 x 70 | x0.7 | gallery floor sunken area |
| W6 | A7 | [320, 940] | 92 x 70 | x0.6 | the sump: deepest water, knee-deep for Kai, speed x0.6 |
| W7 | A8 | [570, 1060] | 100 x 100 | x0.7 | arena moat ring r 36-50, knee-deep; the inner floor (r < 36) is dry |

Dry ground: all catwalks, platform slabs (Platform_Slab_8x8 x10 in the atrium), the Security Block, the arena inner floor r < 36, the Control Booth and stairs. Ducts are dry. Deep black water seen at hall edges is impassable decor (no drowning mechanic).

## Stealth layer
**Hollow (blind): hunts by sound.** It has no sight and ignores light; a Hollow reacts only to noise events. Enemy types other than Hollows ignore the stealth layer.

Noise radii (m), loudest event within range counts; pairs are [dry, water]:

| Action | Radius | Note |
|---|---|---|
| Slow-walk (input <= 40%, ~2.4 m/s) | 2 dry / 5 water | the silent way; HUD ring shows the radius |
| Walk/run (6 m/s) | 10 dry / 18 water | |
| Roll | 9 dry / 15 water | i-frames, still loud |
| Fire: Blaster 30, Shotgun 38, Laser 24, Rocket 55 | fixed | gunfire is never quiet; kills do not need silence |
| Terminal use | 6 | |
| Turning a valve (Valve_Wheel_Lure) | 40 for 6 s | the lure: hiss at the valve position |
| Taking damage | 16 | |
| Hollow shriek (a Hollow that is hunting) | 25 | alerts Hollows within 25 m |

Modifiers: catwalk steel x1.5, vent duct x0.5, loud zones (A3 pumps, A7 outfalls) x0.5, checkpoint radius (8 m) is silent. Noise bypasses walls only half (x0.5 through a closed door; they do not open doors).

Hollow behaviour (states and tells): **Patrol** (2.2-2.4 m/s along a loop with pauses; eyes dim Glow_White) -> **Alerted** (a noise heard inside its radius: stops 1 s, head turns, eyes pulse bright white) -> **Investigate** (walks to the noise point at 4 m/s, 6 s) -> **Hunt** (a second noise within 3 s, or the player within 3 m: runs at 5.5 m/s, shrieks; slower than Kai so running away works) -> **Search** (8 s of sweeping around the last noise) -> back to **Patrol**. A Hollow loses the hunt after 5 s without any noise inside 12 m.

Fairness: the HUD draws the player's current noise ring while a Hollow is within 40 m; Hollows are visible as pale shapes against dark water (Alien_Pale + Glow_White eyes) even at 25 m; the first Hollow (E2) is alone and slow.

Ways through: (1) sneak around the loop gaps (loops have 20+ m wide gaps); (2) use a lure (valve) to pull Hollows away; (3) vent ducts D1-D3 bypass E2/E3, E4 and E9 (noise x0.5); (4) fight (Hollow HP is moderate; they fight at close range only); (5) roll past in a pinch (loud).

Patrol routes (loops of 5-6 points, coordinates in the JSON `patrols`):

| ID | Encounter | Area | Speed | Pauses |
|---|---|---|---|---|
| H1 | E2 | A2 | 2.2 m/s | 3 s at each corner |
| H2 | E4 | A3 | 2.2 m/s | 2 s at pump stations |
| H3 | E4 | A3 | 2.2 m/s | 2 s at pump stations |
| H4 | E9 | A6 | 2.4 m/s | 4 s at nest mounds |
| H5 | E9 | A6 | 2.4 m/s | 4 s at nest mounds |
| H6 | E9 | A6 | 2.4 m/s | none (long sweep) |
| H7 | E9 | A6 | 2.4 m/s | 3 s at glass |
| H8 | E11 | A7 | 2.4 m/s | 3 s at valve gallery |
| H9 | E11 | A7 | 2.4 m/s | 3 s at the sump edge |
| H10 | E11 | A7 | 2.4 m/s | none |

Vent duct routes (optional sneak, 1.8 m wide, interior visible by hiding the lid when the player is inside):

| ID | Name | Area | Polyline | Bypasses | Note |
|---|---|---|---|---|---|
| D1 | Atrium duct | A2 | [[183, 169], [211, 175], [271, 175], [311, 169]] | E2/E3 Hollow H1 and the swarm | 1.8 m wide, noise radius x0.5, crawlers may use it. |
| D2 | Pump duct | A3 | [[310, 257], [370, 252], [430, 257]] | E4 Hollows H2/H3 | along the south wall; leaks make the floor wet. |
| D3 | Gallery duct | A6 | [[18, 858], [58, 864], [108, 864], [138, 854]] | E9 nest H4-H7 | entered from the Security closet vent; Ember_Orb inside; exit at the Cold Store side. |


## Flood gate puzzle and doors
The drain hall (A7) holds a noise puzzle that doubles as the flood gate lock.

| Step | What | Where |
|---|---|---|
| V1 | Valve wheel 1: hiss lure | Valve Gallery R8 |
| V2 | Valve wheel 2 | south outfall catwalk |
| V3 | Valve wheel 3 | sump island |
| G5 | Flood Gate opens when V1+V2+V3 are turned | east wall |

Each valve takes 3 s to turn and emits the 40 m noise for 6 s (it hisses where the valve is). The 3 Hollows (H8-H10, E11) walk to each hiss; the player can use the hiss to pull them off the next valve, or turn valves while they are at the far end. The valves can be turned in any order. A fallback: if the player dies at CP3 the valves already turned stay turned. Door table (JSON `doors`): G1 Lift Gate, G2 Atrium Blast Door, G3 Pump Hall Door, G4 Security West Door, G5 Flood Gate.

## CCTV room: the body-bag footage (SB8)
The CCTV Room (R4, Security Block) is the story anchor of the chapter and sits on the main line (doors N and S, both 8 m wide).

- Layout: a CCTV_Monitor_Wall of 12 screens (4 x 3 grid) against the north wall, 3 CCTV_Desk rows facing it, a Security_Chair on its back; the room is dark except the screens' cyan light (Glow_Cyan).
- Screens: 11 show flooded halls from the ship's cameras (the drowned atrium, a Hollow walking the pump hall, a tank row, the nest) in a looping 10 s cycle with static bursts. The 12th screen (CAM 09 'SURFACE EAST') is the tuned feed: heavy static, snowfield, debris of a wreck, four figures in parkas carrying a stretcher; they lift a body bag. The timestamp is garbled; the face of nobody is visible; the wreck is only a dark hull shape in static.
- Interaction: walking near the wall plays the room's feeds; interacting with the CAM 09 screen holds the camera on it for 8 s with the static roaring; Kai: 'Is that... Lyra's team?' then quieter 'Is that her?'. The player assumes either Lyra's team recovering one of their own or Lyra herself.
- Cover story (every clue hidden): the monitors are water-damaged (static, tearing); 11 other feeds show unrelated horror; the crash/wreck is never identified; the feed label is 'SURFACE EAST', not 'crater'; no timestamp is readable; no on-screen text says whose body.
- Pacing: the room is a safe interior (no enemies) right after E8; CP2 is in the next room.

## BOSS ARENA: Great Tank Hall (The Rememberer)
**Arena: Great Tank Hall (A8), centre [570, 1060], radius 60 m (120 m round), floor y -8.** Fully visible to the camera (no roof), a fair open arena with no corridor. Scale: Kai crosses the hall in about 20 s.

Layout (all positions in the JSON `bossArena`):
- Central tank: Tank_Giant_Central r 16 m, 24 m high, with a Tank_Giant_Base_Ring r 20 m. The Rememberer starts inside it; the glass cracks over the fight (Phase 2: cracks, Phase 3: leaks).
- Inner dry floor r 20-36: open kite space with cover.
- Cover: 6 tall vats (Tank_Vat_Small, 4 m: block shots and sight) on a ring r 30 at 30+60n degrees: [[596.0, 1075.0], [570.0, 1090.0], [544.0, 1075.0], [544.0, 1045.0], [570.0, 1030.0], [596.0, 1045.0]]; 4 low pumps (Pump_Station, 1.1 m: block movement, not shots) on a ring r 42: [[599.7, 1089.7], [540.3, 1089.7], [540.3, 1030.3], [599.7, 1030.3]]; 8 pillars (Hall_Pillar_Round) on a ring r 50: [[616.2, 1079.1], [589.1, 1106.2], [550.9, 1106.2], [523.8, 1079.1], [523.8, 1040.9], [550.9, 1013.8], [589.1, 1013.8], [616.2, 1040.9]].
- Moat r 36-50: knee-deep water (speed x0.7, footstep noise x2.5) that is the electric hazard zone.
- Catwalk ring r 50-56 at y -5 (+3 m): dry, reached by 4 Gangway_Ramp_8m at 0/90/180/270 degrees ([[622.0, 1060.0], [570.0, 1112.0], [518.0, 1060.0], [570.0, 1008.0]]); safe from surges and electricity but the Whisper ring and Lash lanes still reach it; clanks (no stealth in this fight).
- Entry: Flood Gate [513.6, 1039.5] at the west-south-west (path enters here); exit: Lift_Service_North [589.8, 1114.5] at the north (opens after the kill). CP3 is outside the gate.

Boss: The Rememberer (mimic queen with Lyra's face and voice; clips Idle, Walk, Whisper, Lash, Grab, Teleport, Summon, Exposed, Hit). HP is a BossSettings tuning value (fight target 3-4 minutes). The fight needs fully open movement; the player is never cornered because the hall is round and cover is spaced 12-20 m apart.

Attack lanes (telegraphed, all roll-avoidable):

| ID | Attack | Shape | Telegraph | Notes |
|---|---|---|---|---|
| AL1 | Lash | 3 m wide x 16 m line | red line 0.9 s | 20 dmg |
| AL2 | Whisper | expanding ring 0-18 m | pale pulse 0.6 s | slow 40% for 2 s, no damage; roll through or hide behind a vat |
| AL3 | Grab | 10 m reach, 40 degree cone | arm raised 0.8 s | 25 dmg; a missed Grab opens Exposed |
| AL4 | Teleport strike | boss reappears 10-14 m behind the player | shimmer on the spot 1.2 s | follow-up Lash or Grab |
| AL5 | Summon | 2-3 Mimic copies at the tall vats | vat glow 1 s | 12 copies total, small and fast; kill or ignore |

Hazards (Phase 2+ so P1 is a clean read):

| ID | Hazard | Telegraph | Rules |
|---|---|---|---|
| HZ1 | Electrified moat cells (8 sectors) | sparks + red ring 1.5 s | active 3 s, 12 dmg per 0.5 s; 1 cell/5 s (P2), 2 cells/4 s (P3); stay on the inner floor or the catwalk |
| HZ2 | Falling glass | red circle r 3 m 1.2 s | 15 dmg, every 6 s near the player (P2+) |
| HZ3 | Flood surge ring | tank base shudder 1 s | 1.2 m high wave at 9 m/s, 10 dmg + 5 m knockback; roll through or stand on the base ring, catwalk or a pillar plinth (P3, every 18 s) |

Phases and the Teleport / Exposed moments:

| Phase | HP | Name | Pattern | Teleport | Exposed |
|---|---|---|---|---|---|
| P1 | 100-66% | Wearing her | Whisper, Lash, Grab; Summon 2 copies at 85% | every 15 s (strike follow-up) | 4 s after a missed Grab/Lash: the mask splits and the chest weak spot glows (Glow_Weak), damage x2.5 |
| P2 | 66-33% | Memory | + HZ1, HZ2; Summon 3 at 60% and 3 at 45%; she whispers 'I kept your face.' | every 10 s | 3.5 s after a dodged Teleport strike |
| P3 | 33-0% | She's not coming back for you | line spoken at 33% (SB14): 'She's not coming back for you.' double Lash, HZ3 surges, Summon 4 at 20% | every 7 s | 3 s windows; 8 s final Exposed at 5% HP (the kill) |

Exposed moments are the main damage windows (about 35% of the fight's damage); the Rememberer is hit-flinched only by weak-spot hits. On death it dissolves into mist, the tank drains, 4 Ember_Orb burst out and the service lift lowers. Checkpoint: respawn at CP3 (Drain Hall); the arena resets, valves stay turned; CP3 workbench heals.

Camera and clarity: the arena is open top-down; telegraphs are floor decals; the water is dark teal so red telegraphs and the Glow_White mask read clearly; adds are small.

## Lighting per area
- A1 Lift atrium: rotating red alarm sweeps, dark ambient, a voice announcement.
- A2 Atrium: cyan lamps under black water, red sweeps.
- A3 Pump hall: red alarms and steam, orange boiler glow; loud zone.
- A4 Tank farm: teal-green vat glow against red alarms.
- A5 Security block: steady white security light, clean cyan screens; the calm room.
- A6 Gallery: pale white nest glow and shards.
- A7 Drain hall: deep dark, red pulses, a red flood-gate beacon, the Great Tank's teal glow under the gate.
- A8 Boss hall: teal tank glow + red alarm flashes + the white mask glow.
Colour grading: desaturated blue-black with red and teal accents, strong vignette, bloom on the glows; the flashlight cone is stronger here than anywhere else.

## Dressing plan (counts of kit pieces per area; dense target >= 1 prop per 25 m2 of playable ground)

| Piece | A1 | A2 | A3 | A4 | A5 | A6 | A7 | A8 | Total |
|---|---|---|---|---|---|---|---|---|---|
| Alarm_Light_Rotating | 6 | 4 | 5 | 3 | - | 3 | 5 | 8 | 34 |
| Alarm_Siren | 2 | - | - | - | - | - | - | - | 2 |
| Balcony_Rail_8m | 8 | - | 12 | - | - | - | 6 | 24 | 50 |
| Blast_Door_Large | - | - | - | - | - | - | 1 | 1 | 2 |
| Boiler_Tank | - | - | 3 | - | - | - | 2 | - | 5 |
| Bunk_Bed_Rusted | - | - | - | - | 4 | - | - | - | 4 |
| CCTV_Desk | - | - | - | - | 5 | - | - | - | 5 |
| CCTV_Monitor_Single | - | - | - | - | 8 | - | - | - | 8 |
| CCTV_Monitor_Wall | - | - | - | - | 1 | - | - | - | 1 |
| Camera_Dome_Ceiling | 3 | - | - | - | 4 | - | - | - | 7 |
| Catwalk_Corner | - | - | 6 | 4 | - | - | - | 8 | 18 |
| Catwalk_Junction | - | - | 4 | 3 | - | - | - | - | 7 |
| Catwalk_Platform_8x8 | - | - | 3 | 4 | - | - | 2 | - | 9 |
| Catwalk_Stairs | - | - | 4 | 3 | - | - | 2 | - | 9 |
| Catwalk_Straight_8m | - | - | 18 | 12 | - | - | 8 | 20 | 58 |
| Catwalk_Support | - | - | 24 | 16 | - | - | 8 | 28 | 76 |
| Checkpoint_Workbench | 1 | - | - | - | 1 | - | - | - | 2 |
| Debris_Ceiling_Slab | - | 6 | - | - | - | - | 4 | 4 | 14 |
| Debris_Chair_Overturned | 6 | 36 | - | - | 4 | 6 | - | 6 | 58 |
| Debris_Crate_Wet | - | 90 | 43 | 62 | - | - | 39 | 4 | 238 |
| Debris_Lab_Equipment | 6 | - | - | - | 30 | 62 | - | 10 | 108 |
| Debris_Papers_Floating | 60 | 144 | - | 83 | 59 | 77 | 39 | 8 | 470 |
| Debris_Rubble_A | 36 | 90 | 43 | 62 | - | 46 | 52 | 14 | 343 |
| Debris_Rubble_B | 48 | 126 | 57 | 104 | 30 | 62 | 65 | 14 | 506 |
| Debris_Wire_Bundle | 36 | 54 | 43 | 42 | - | - | 39 | 8 | 222 |
| Desk_Sunken | 4 | 36 | - | - | 3 | 4 | - | - | 47 |
| Door_Sliding_Wide | - | - | - | - | 4 | - | - | - | 4 |
| Doorframe_Large | 3 | 3 | - | - | 4 | 3 | - | - | 13 |
| Drip_Source | 6 | 8 | 8 | 8 | 2 | 8 | 8 | 6 | 54 |
| Elevator_Cage | 1 | - | - | - | - | - | - | - | 1 |
| Emergency_Strip_Red | 12 | 10 | 16 | 14 | 4 | 14 | 14 | 16 | 100 |
| Floodlight_Hall_Wall | - | 4 | - | - | - | - | - | - | 4 |
| Floodlight_Post | 2 | - | - | 1 | 2 | - | 1 | 2 | 8 |
| Floor_Tile_Grate_16 | - | - | 57 | 62 | - | - | 39 | 23 | 181 |
| Floor_Tile_Lab_16 | 48 | - | - | - | 40 | 46 | - | - | 134 |
| Floor_Tile_Sunken_16 | - | 72 | 43 | 62 | - | 31 | 52 | 45 | 305 |
| Floor_Tile_Wet_16 | 48 | 36 | - | 42 | - | 46 | 26 | 12 | 210 |
| Gangway_Ramp_8m | - | - | 4 | 4 | - | - | - | 4 | 12 |
| Generator_Flooded | - | - | 2 | - | - | - | 2 | - | 4 |
| Glass_Shard_Cluster | - | 10 | - | - | - | 30 | - | 8 | 48 |
| Glass_Wall_Broken_A | - | - | - | - | - | 14 | - | - | 14 |
| Glass_Wall_Broken_B | - | - | - | - | - | 14 | - | - | 14 |
| Glass_Wall_Intact | - | 6 | - | - | 6 | 4 | - | - | 16 |
| Hall_Pillar_Round | - | 6 | - | 6 | - | 8 | 8 | 8 | 36 |
| Hall_Pillar_Square | 10 | 12 | 8 | - | - | - | - | - | 30 |
| Hall_Wall_Corner_In | 12 | 18 | 14 | 21 | 10 | 15 | 13 | 4 | 107 |
| Hall_Wall_Corner_Out | 12 | 18 | 14 | 21 | 10 | 15 | 13 | - | 103 |
| Hall_Wall_End | 4 | - | - | - | 6 | - | - | - | 10 |
| Hall_Wall_Straight_A | 42 | 54 | 43 | - | 40 | 38 | - | - | 217 |
| Hall_Wall_Straight_B | 42 | 54 | 43 | - | 40 | 38 | - | - | 217 |
| Hall_Wall_Tall_Backdrop | - | - | - | 42 | - | - | 39 | 16 | 97 |
| Hanging_Cable_Loop | 6 | 8 | 8 | - | 3 | 6 | 6 | 8 | 45 |
| Hive_Egg_Cluster | - | - | - | 8 | - | 8 | - | - | 16 |
| Hive_Growth_Wall | - | - | - | 10 | - | 14 | - | 8 | 32 |
| Hive_Pod_Tall | - | - | - | 8 | - | 4 | - | - | 12 |
| Hive_Tendrils | - | - | - | 18 | - | 20 | - | 10 | 48 |
| Hollow_Nest_Mound | - | - | - | - | - | 8 | - | - | 8 |
| Lab_Bench_Sunken | - | - | - | - | - | 8 | - | - | 8 |
| Lamp_Underwater_Cyan | - | 8 | 6 | 8 | - | - | 8 | 12 | 42 |
| Lift_Service_North | - | - | - | - | - | - | - | 1 | 1 |
| Light_Hall_Fluorescent | 8 | - | 6 | 4 | 14 | 6 | 4 | 10 | 52 |
| Locker_Row_Rusted | 3 | - | - | - | 4 | - | - | - | 7 |
| Pipe_Cluster_Large | - | - | 36 | 52 | - | - | 39 | 8 | 135 |
| Pipe_Corner | - | - | 43 | 42 | - | - | 26 | - | 111 |
| Pipe_Leak_Spray | 3 | - | 12 | 8 | - | - | 10 | 4 | 37 |
| Pipe_Straight_8m | - | - | 72 | 83 | - | - | 65 | 12 | 232 |
| Pipe_Vertical_6m | 6 | - | 43 | 62 | - | - | 39 | 6 | 156 |
| Platform_Slab_8x8 | - | 10 | - | - | - | - | - | - | 10 |
| Pump_Small | - | - | 14 | - | - | - | - | - | 14 |
| Pump_Station | - | - | 3 | - | - | - | 2 | 4 | 9 |
| Ramp_Floor_8m | - | - | - | - | - | - | 8 | - | 8 |
| Security_Chair | - | - | - | - | 40 | - | - | - | 40 |
| Shelf_Metal_Rusted | 3 | - | - | - | 4 | - | - | - | 7 |
| Spark_Source | 3 | 4 | 5 | 3 | 1 | 3 | 3 | 8 | 30 |
| Specimen_Case_Large | - | - | - | - | - | 18 | - | - | 18 |
| Specimen_Cylinder | - | - | - | 6 | - | 10 | - | - | 16 |
| Splash_Ring_Decal | - | 54 | 29 | 42 | - | 31 | 26 | 23 | 205 |
| Spore_Vent | - | - | - | 6 | - | 3 | - | - | 9 |
| Stair_Run_8m | 5 | 5 | - | - | - | - | - | - | 10 |
| Steam_Vent | - | 2 | 6 | - | - | - | 3 | 2 | 13 |
| Supply_Barrel | 3 | 4 | 4 | 5 | 2 | 3 | 4 | 4 | 29 |
| Supply_Crate | 3 | 4 | 3 | 3 | 30 | 3 | 3 | 4 | 53 |
| Tank_Giant_Base_Ring | - | - | - | - | - | - | - | 1 | 1 |
| Tank_Giant_Central | - | - | - | - | - | - | - | 1 | 1 |
| Tank_Large | - | - | 4 | 20 | - | - | 8 | - | 32 |
| Tank_Pipe_Manifold | - | - | 4 | 10 | - | - | - | - | 14 |
| Tank_Row_Cradle | - | - | - | 12 | - | - | - | - | 12 |
| Tank_Vat_Broken | - | - | - | 8 | - | - | - | - | 8 |
| Tank_Vat_Small | - | - | - | 10 | - | - | - | 6 | 16 |
| Terminal_Console_Sunken | 2 | - | 2 | - | 3 | - | - | - | 7 |
| Valve_Wheel_Lure | - | - | 3 | 2 | - | - | 3 | - | 8 |
| Vent_Duct_Corner | - | 4 | 4 | - | - | 4 | - | - | 12 |
| Vent_Duct_Junction | - | 1 | - | - | - | - | - | - | 1 |
| Vent_Duct_Straight_8m | - | 14 | 14 | - | - | 14 | - | - | 42 |
| Vent_Grate_Entrance | 2 | 2 | 2 | 2 | 2 | 2 | 2 | - | 14 |
| Water_Fall_Pipe | - | - | - | - | - | - | 8 | - | 8 |
| Water_Plane_Edge_Foam | - | 20 | 12 | 14 | - | 10 | 12 | 14 | 82 |
| Water_Plane_Large | - | 4 | 3 | 4 | - | 3 | 3 | 4 | 21 |
| **All pieces** | 505 | 1041 | 855 | 1131 | 420 | 762 | 769 | 451 | 5934 |

Density (pieces per 100 m2 of area, target >= 4): A1 4.2, A2 5.8, A3 6.0, A4 5.4, A5 4.2, A6 4.9, A7 5.9, A8 4.0. Pieces that only live in secrets (Memory_Shard, Ember_Orb, scrap caches as Supply_Crate) are in the table or the JSON secrets. Water_Plane_Large counts overlay the floor tiles (a water plane covers 4 floor tiles). Branch interiors get 1.5x the density of their area. Vent ducts are counted as pieces in the areas they run through.

## Boundaries and backdrop
- Playable region = union of area outlines + 50 m capsule round the main path + branch capsules (r 20-24 m). Invisible colliders on that edge; visible blockers (hall walls, tank rows, pipe forests, collapsed ceilings, deep water pools) sit within 8 m of the collider so nothing feels like an invisible wall. The camera sees 15 m beyond the player, so finished floor and walls continue >= 60 m past every collider.
- Soft boundaries are natural to the setting: tank rows, pipe forests, rubble heaps from ceiling collapse, deep black water (impassable decor), and glass walls. Hard walls are used only far out: Hall_Wall_Tall_Backdrop at 60+ m.
- Outside: Backdrop_Cavern_Rock_Tile_32 grid on every tile within 130 m of the playable region (about 800 tiles, load per zone), then a far plane; 26 Backdrop_Pillar_Far / Backdrop_Pipe_Bundle_Far placed 140+ m out (JSON `backdrop.mesas`); Backdrop_Cavern_Rim_Segment ring around the facility (JSON `boundaries.outerRing`, about 327 segments, double layer, always >= 200 m from the path); Backdrop_Concrete_Wall_Segment for far hall walls.
- Fog: colour #0b1220, start 25 m, end 120 m, far plane 180 m; low teal fog over the water in A4 and A7. No ceiling is rendered; the camera never looks up. No black void anywhere the camera can reach: floors, water and far walls always continue into fog.

## Flow-field areas (grid must cover the whole nav box; 2 m cells suggested)
| Area | Centre | Half-extents | Grid cells (2 m) |
|---|---|---|---|
| A1 | [0, 0] | [70, 60] | 70x60 (4200) |
| A2 | [241, 123] | [85, 70] | 85x70 (5950) |
| A3 | [370, 302] | [75, 65] | 75x65 (4875) |
| A4 | [370, 526] | [90, 75] | 90x75 (6750) |
| A5 | [213, 661] | [65, 55] | 65x55 (3575) |
| A6 | [78, 818] | [85, 75] | 85x75 (6375) |
| A7 | [302, 941] | [75, 60] | 75x60 (4500) |
| A8 | [570, 1060] | [70, 70] | 70x70 (4900) |

One grid is loaded at a time (switch when the player crosses into the next area box; neighbouring boxes overlap only in connector floors, which have no encounters). Water zones are flow-field cost areas (cost x1.4 for Crawlers, x1.0 for Hollows who ignore it, +noise events); ducts are a separate small grid (width 1.8 m, 1 m cells) per duct, used only by Crawlers spawning from the vent. Doors: the flood gate is blocked until open. Hollow patrols use waypoint loops, not the flow field, until they hunt (then they join the area flow field toward the noise source). Branch pockets lie inside their parent nav box. The loop L1 has no encounters.

## kitNeeds (for the Blender agent; sizes in metres W x D x H, tris per ART_SPEC style: flat shaded, no textures, <= 4 materials per mesh)
Sunken lab kit (lab halls, flooded floor water plane, tanks/vats, pipes, pumps, catwalks, broken glass walls, CCTV monitors, alarm lights, vent ducts, debris). Walls are single meshes whose lower 4 m have a vertex-alpha ramp for the camera fader. New shared materials: `Concrete_Dark` #3A4048, `Concrete_Wet` #2A3038, `Steel_Rust` #5A4A40, `Glass_Teal` #6FA8A8 (alpha 0.4), `Water_Knee` #1E4A5C (alpha 0.55), `Hive_Flesh`/`Alien_Pale`/`Glow_White` (existing from Story-mode), `Glow_Red`/`Glow_Cyan`/`Glow_Green`/`Glow_Orange` (existing). Export to `D:/game/tools/blender/export/SunkenLabKit/` (NOT into Assets). Budgets follow CraterKit scale (wall segment <= 1500, prop <= 600, big tank <= 3500).
| Category | Piece | Size | Tri budget | Note |
|---|---|---|---|---|
| Architecture | Hall_Wall_Straight_A | 8x0.8x7 | 1000 | Concrete hall wall segment, 3 m lower part fades when it blocks the camera (separate _Top mesh not needed: single mesh with vertex-alpha ramp) |
| Architecture | Hall_Wall_Straight_B | 8x0.8x7 | 1000 | Variant B with pipe stubs and stains |
| Architecture | Hall_Wall_Corner_In | 8x8x7 | 1000 | Inner corner |
| Architecture | Hall_Wall_Corner_Out | 8x8x7 | 1000 | Outer corner |
| Architecture | Hall_Wall_End | 4x0.8x7 | 700 | Wall end / doorway jamb |
| Architecture | Hall_Wall_Tall_Backdrop | 8x0.8x16 | 900 | Tall far hall wall for the big halls (tank hall, atrium) |
| Architecture | Hall_Pillar_Square | 2x2x8 | 300 | Square concrete pillar with cable stubs |
| Architecture | Hall_Pillar_Round | 2.4x2.4x10 | 400 | Round pillar, tank hall |
| Architecture | Doorframe_Large | 8x1x5 | 400 | Open frame, 8 m wide (never 1-2 m gaps) |
| Architecture | Blast_Door_Large | 10x1x6 | 800 | Big blast door; open and closed state meshes (flood gate and boss entry) |
| Architecture | Door_Sliding_Wide | 6x0.4x3.5 | 300 | Interior sliding door, closed/open/stuck variants |
| Architecture | Stair_Run_8m | 8x4x3 | 600 | Stairs into water; 5 abreast |
| Architecture | Balcony_Rail_8m | 8x0.4x1.1 | 150 | Rail for balconies and catwalk edges |
| Architecture | Ladder_Wall | 1x0.3x4 | 100 | Wall ladder prop |
| Floors | Floor_Tile_Lab_16 | 16x16x0.3 | 250 | Lab floor tile, 3 vertex-colour variants |
| Floors | Floor_Tile_Grate_16 | 16x16x0.3 | 400 | Metal grating floor (also used as drain cover) |
| Floors | Floor_Tile_Wet_16 | 16x16x0.3 | 250 | Wet dark floor tile, puddles by vertex colour |
| Floors | Floor_Tile_Sunken_16 | 16x16x0.3 | 250 | Lower flooded floor tile, 0.5 m deeper |
| Floors | Ramp_Floor_8m | 8x8x2.5 | 400 | Ramp slab (6 abreast on the drain hall descent) |
| Floors | Platform_Slab_8x8 | 8x8x0.8 | 300 | Dry island / platform slab |
| Water | Water_Plane_Large | 64x64x0 | 200 | Flat water mesh (subdivided 8x8) with Water_Knee material: dark teal, alpha 0.55, a scrolling-normal-free flat shading; collider tag Water_Knee |
| Water | Water_Plane_Edge_Foam | 8x1x0.02 | 60 | Foam strip decal at water edges |
| Water | Splash_Ring_Decal | 2x2x0.02 | 40 | Ring decal for splash anchors |
| Water | Water_Fall_Pipe | 1.5x1.5x7 | 150 | Falling water from a pipe, particle anchor |
| Water | Drip_Source | 0.3x0.3x0.3 | 50 | Ceiling drip anchor (positional audio) |
| Water | Lamp_Underwater_Cyan | 0.6x0.6x0.6 | 80 | Submerged lamp (Glow_Cyan) |
| Tanks | Tank_Large | 10x10x12 | 1500 | Cylindrical storage tank (rows in the tank farm) |
| Tanks | Tank_Vat_Small | 4x4x4 | 600 | Small vat, intact (cover) |
| Tanks | Tank_Vat_Broken | 4x4x4 | 700 | Burst vat, glass shards (E6 source) |
| Tanks | Tank_Giant_Central | 32x32x24 | 3500 | Boss tank: giant glass cylinder with a hollowed core (see Boss arena); separate Tank_Giant_Glass mesh (alpha) and frame |
| Tanks | Tank_Giant_Base_Ring | 40x40x1.5 | 1200 | Base platform around the giant tank |
| Tanks | Tank_Row_Cradle | 8x3x1 | 300 | Cradle for tank rows |
| Tanks | Tank_Pipe_Manifold | 6x6x3 | 500 | Manifold between tanks |
| Tanks | Specimen_Cylinder | 2x2x3 | 300 | Glass specimen cylinder (empty) |
| Tanks | Specimen_Case_Large | 3x2x3 | 500 | Broken specimen case for the gallery (glass walls partly gone) |
| Pipes | Pipe_Straight_8m | 1x8x1 | 100 | Pipe run |
| Pipes | Pipe_Corner | 2x2x1 | 150 | Pipe elbow |
| Pipes | Pipe_Vertical_6m | 1x1x6 | 100 | Vertical pipe |
| Pipes | Pipe_Cluster_Large | 8x4x4 | 400 | Cluster of pipes (pipe forest, cover) |
| Pipes | Pipe_Leak_Spray | 1x1x2 | 100 | Leak anchor with spray particle |
| Pipes | Pump_Station | 4x3x3 | 600 | Big pump, low cover (boss arena cover too) |
| Pipes | Pump_Small | 1.5x1x1.2 | 250 | Small pump |
| Pipes | Valve_Wheel_Lure | 1x1x1.5 | 150 | Interactive valve wheel: creates a loud hiss (noise lure and drain puzzle) |
| Pipes | Generator_Flooded | 3x2x2 | 450 | Half-flooded generator |
| Pipes | Boiler_Tank | 4x4x5 | 600 | Boiler |
| Catwalks | Catwalk_Straight_8m | 8x2.4x0.3 | 300 | Steel catwalk 2.4 m wide (clanks: noise x1.5) |
| Catwalks | Catwalk_Corner | 3x3x0.3 | 300 | Corner |
| Catwalks | Catwalk_Junction | 3x3x0.3 | 350 | T-junction |
| Catwalks | Catwalk_Stairs | 4x2.4x3 | 400 | Stairs |
| Catwalks | Catwalk_Support | 1x1x5 | 100 | Support leg |
| Catwalks | Catwalk_Platform_8x8 | 8x8x0.3 | 400 | Platform |
| Catwalks | Gangway_Ramp_8m | 8x3x2.5 | 400 | Ramp gangway |
| Glass | Glass_Wall_Broken_A | 8x0.4x5 | 600 | Glass wall with jagged hole (gallery) |
| Glass | Glass_Wall_Broken_B | 8x0.4x5 | 600 | Variant, mostly gone |
| Glass | Glass_Wall_Intact | 8x0.4x5 | 400 | Intact pane wall |
| Glass | Glass_Shard_Cluster | 3x3x1 | 200 | Shards on the floor (decal-like mesh) |
| Security | CCTV_Monitor_Wall | 8x0.8x3 | 1200 | 12 monitors in 2 rows; each screen a swappable emissive quad (Glow_Cyan static) |
| Security | CCTV_Monitor_Single | 1x0.5x1 | 150 | Single monitor |
| Security | CCTV_Desk | 3x1.2x1.1 | 300 | Desk |
| Security | Security_Chair | 0.6x0.6x1 | 150 | Chair |
| Security | Camera_Dome_Ceiling | 0.6x0.6x0.5 | 100 | Dome camera (decor) |
| Security | Terminal_Console_Sunken | 1.4x0.9x1.4 | 300 | Terminal, interactive, splashed |
| Lights | Alarm_Light_Rotating | 0.4x0.4x0.4 | 120 | Rotating red alarm (Glow_Red) with shader-driven spin |
| Lights | Alarm_Siren | 0.5x0.5x0.5 | 80 | Siren horn (audio anchor) |
| Lights | Emergency_Strip_Red | 4x0.1x0.1 | 60 | Red strip light (Glow_Red) |
| Lights | Light_Hall_Fluorescent | 2x0.2x0.2 | 40 | Hall light, flicker driven by script |
| Lights | Floodlight_Hall_Wall | 1x0.6x0.6 | 100 | Wall floodlight |
| Vents | Vent_Duct_Straight_8m | 8x1.8x2 | 250 | Sneak duct run: removable lid (hidden when the player is inside) |
| Vents | Vent_Duct_Corner | 2.4x2.4x2 | 200 | Duct corner |
| Vents | Vent_Duct_Junction | 3.6x3.6x2 | 250 | T-junction |
| Vents | Vent_Grate_Entrance | 1.8x1.8x0.3 | 150 | Entrance grate (open/closed) |
| Vents | Vent_Fan_Dead | 2x0.4x2 | 200 | Dead fan |
| Debris | Debris_Rubble_A | 3x3x1.2 | 300 | Rubble |
| Debris | Debris_Rubble_B | 2x2x0.8 | 200 | Rubble small |
| Debris | Debris_Ceiling_Slab | 6x4x1.5 | 300 | Fallen slab (soft barrier) |
| Debris | Debris_Wire_Bundle | 2x1x1 | 150 | Cables (spark anchor) |
| Debris | Debris_Crate_Wet | 1.2x1.2x1.2 | 120 | Floating/stuck crate |
| Debris | Debris_Lab_Equipment | 2x1x1 | 200 | Lab junk |
| Debris | Debris_Papers_Floating | 2x2x0.02 | 30 | Paper decal on water |
| Debris | Debris_Chair_Overturned | 0.6x0.6x0.9 | 120 | Chair |
| Furniture | Lab_Bench_Sunken | 4x1.2x0.9 | 350 | Bench |
| Furniture | Desk_Sunken | 1.8x0.8x0.8 | 200 | Desk |
| Furniture | Shelf_Metal_Rusted | 2.4x0.6x2.2 | 250 | Shelf |
| Furniture | Locker_Row_Rusted | 4x0.6x2 | 250 | Lockers |
| Furniture | Bunk_Bed_Rusted | 2x1x1.8 | 350 | Bunk bed for the break room |
| Props | Elevator_Cage | 12x12x8 | 1500 | Start lift cage (LM1); wire cage with a gate; 3 states |
| Props | Lift_Service_North | 8x8x8 | 1000 | Exit service lift (boss arena north) |
| Props | Hollow_Nest_Mound | 6x6x2 | 450 | Pale nest growth for the gallery (Alien_Pale) |
| Props | Hive_Growth_Wall | 4x1x3 | 300 | Hive growth on walls (Hive_Flesh) |
| Props | Spark_Source | 0.3x0.3x0.3 | 50 | Cable spark anchor |
| Props | Steam_Vent | 1x1x1 | 150 | Steam vent |
| Props | Hanging_Cable_Loop | 3x1x2 | 100 | Cable loops from the ceiling |
| Backdrop | Backdrop_Cavern_Rock_Tile_32 | 32x32x0.3 | 300 | Far ground tile |
| Backdrop | Backdrop_Concrete_Wall_Segment | 32x4x20 | 700 | Far concrete hall wall segment |
| Backdrop | Backdrop_Pillar_Far | 6x6x24 | 400 | Far pillars in fog |
| Backdrop | Backdrop_Cavern_Rim_Segment | 32x10x40 | 800 | Outer cavern rim segment |
| Backdrop | Backdrop_Pipe_Bundle_Far | 24x4x4 | 300 | Far pipe bundle |

Total new kit pieces: 97. Reused unchanged from CraterKit: Floodlight_Post, Checkpoint_Workbench, Memory_Shard, Ember_Orb, Supply_Crate, Supply_Barrel, Hive_Tendrils, Hive_Egg_Cluster, Hive_Pod_Tall, Spore_Vent.

## Known limits
- Heights, water speed factors and noise radii are greybox targets, not measured. Piece counts are design targets, not checked against the actual SunkenLabKit export or tri budgets. Hollow hearing radii need device tuning for the 30x18 m camera. Boss HP and phase thresholds are BossSettings placeholders.
