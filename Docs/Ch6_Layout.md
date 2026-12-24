# Ch6 "Ice Outpost" - Level Layout

Pure design; machine-readable twin: `Ch6_Layout.json`, map: `Ch6_Layout.png`. Units metres, Unity axes (x right, z forward/north, y up), start at origin. All positions are [x, z].

## Overview
- Main path: **2100 m** along the polyline (32 waypoints), about 6 min of pure running at 6 m/s; with 12 encounters, puzzles, keycard hunts and story beats 20-30 min. Roughly 650 m of approach across the ice plain (A1-A3), then 1450 m through the compound: gate yard, lab, antenna field, dome, quarters, server hall, hangar. The path winds (turns of 50-77 degrees), never straight and never parallel.
- 10 areas: 5 open outdoor areas (60-170 m across: shore, plain, convoy graveyard, gate yard, antenna field) joined by 100 m wide snow connector fields, and 5 explorable interiors (lab 140 x 100, dome r 55, quarters 110 x 90, server hall 120 x 90, hangar 170 x 150 with landing field) built from 17 prefab rooms 18-90 m wide. Rooms are big halls, not corridors; the only short links are 12 m connectors used twice.
- 5 side branches (B1-B5), 1 optional loop (L1), 12 encounters (78 enemies, the smallest count of the game: the quietest chapter), 4 checkpoints, 7 height changes, 9 landmarks, 19 doors with 3 keycards, 2 breakers and one keypad code. Ch6 has no boss: its climax is the Mimic set-piece (E9 Embrace, E10 Chase, E12 Hangar Stand).
- Roster: Crawler, Spitter, Burrower, Stalker, Carapace, and the Mimic disguised as Lyra. New weapon: Rocket launcher (Gate House, CP1; refills in the Hangar armory). Sporelings and Hollows do not appear (too cold / not yet).
- Lighting profile (MAPS: cold blue night): moon blue directional, faint teal aurora, fog #1b2a45, hard blue floodlight pools, warm amber only inside the quarters, the warm teal-white of the dome (the lure), and a dawn horizon only at the very end. Interiors are lit by fluorescent strips that flicker; all breakage reads as 'one more broken system'.
- Interior reading rule: roofs are separate meshes (`*_Roof`) and walls get a 3 m fader. When the player enters a room's footprint (trigger = room rect) the roof fades out over 0.4 s and re-appears on leaving; from outside, roofs are visible and lit with snow. Interior floors are always inside the area nav box so one flow field covers the whole building. Doors are 6 m wide (never 1-2 m gaps).
- Guidance: the antenna blink (LM2) is the compass; light pools and snow-plough tracks lead along the path; keycard doors always sit next to a lit terminal; guidance in interiors is by lit doorways and floor strips (Glow_Cyan) rather than walls.

## Areas (in sequence)
| # | Name | Centre | Size (w x d) | Ground y | Path s range (m) | Nav box centre / half-extents |
|---|---|---|---|---|---|---|
| A1 | Frozen Shore | [55, 20] | 160 x 120 (rot 0 deg) | +0 (rim +3) | 0-150 | [55, 20] / [90, 70] |
| A2 | Crevasse Plain | [215, 75] | 150 x 100 (rot 10 deg) | -1 (rim +1) | 180-340 | [215, 75] / [85, 85] |
| A3 | Convoy Graveyard | [345, 225] | 140 x 120 (rot 0 deg) | +0 (rim +2) | 440-590 | [345, 225] / [80, 70] |
| A4 | Gate Yard | [480, 350] | 140 x 120 (rot 0 deg) | +3 (rim +5) | 660-810 | [480, 350] / [80, 70] |
| A5 | Research Lab | [600, 480] | 140 x 100 (rot 0 deg) | +3.2 (rim +3.2) | 870-1030 | [600, 480] / [80, 60] |
| A6 | Antenna Field | [750, 610] | 170 x 140 (rot 0 deg) | +3.5 (rim +6) | 1080-1240 | [750, 610] / [95, 80] |
| A7 | Greenhouse Dome | [650, 775] | 110 x 110 (rot 0 deg) | +3 (rim +22) | 1330-1440 | [650, 775] / [65, 65] |
| A8 | Quarters Block | [490, 790] | 110 x 90 (rot 0 deg) | +3 (rim +3) | 1490-1610 | [490, 790] / [65, 55] |
| A9 | Server Hall | [330, 760] | 120 x 90 (rot 0 deg) | +3 (rim +3) | 1670-1800 | [330, 760] / [70, 55] |
| A10 | Hangar and Landing Field | [140, 625] | 170 x 150 (rot 0 deg) | +3 (rim +5) | 1920-2080 | [140, 625] / [95, 85] |

Connector fields between areas (broad open snow, 100 m wide, ice ridges and drifts on the flanks): A1-A2 s 150-180, A2-A3 s 340-440 (long quiet walk), A3-A4 s 590-660 (the berm climb), A4-A5 s 810-870 (yard to lab door), A5-A6 s 1030-1080 (east door to the field), A6-A7 s 1240-1330 (snow yard to the dome gate), A7-A8 s 1440-1490 (open yard, the chase), A8-A9 s 1610-1670 (service yard), A9-A10 s 1800-1920 (open snow to the hangar). Buildings sit in snow yards so the camera always sees finished terrain.

### A1 Frozen Shore
- Mood / light: Cold blue night, a pale moon low in the north-east, faint teal aurora overhead, wind-blown snow in thin ribbons. Quiet and lonely.
- Memorable: Kai steps out of the Hive Tunnels onto a shelf of glacier ice: the cave mouth arch behind him, the frozen sea ahead, and far to the north-east the red aviation blink of the outpost's antenna array.
- Light sources: Moon directional (cold blue), Floodlight_Post on the tent workbench (CP0), faint Glow_Cyan ice veins in the cave arch, the red blink of Antenna_Array_Tall seen through fog.
- Living world: 8 Critter_Skitter (arctic scavengers) between boulders that flee within 8 m, 1 Critter_Flyer flock (6) over the ice, 5 Critter_Floater drifting in the aurora, snow ribbons every ~20 s, ice creaking under the pressure ridges, wind loop.
- Boundaries: West and south: Ice_Cliff_Wall glacier face (5+ m) with the cave arch as the only opening; north: sea ice with pressure-ridge Ice_Cliff_Low and Ice_Boulder piles; east: crevasse-edged plain. Backdrop: snow tiles and Backdrop_Ice_Ridge far away.
- Flow-field nav bounds: centre [55, 20], half-extents [90, 70]

### A2 Crevasse Plain
- Mood / light: Open blue-white snowfield under the moon, long soft shadows, blowing snow, dark crevasse lines glowing faint cyan; the widest quiet open ground.
- Memorable: A huge snowfield cut by crevasses crossed on packed-snow bridges; a wrecked snowcat with Lyra's team logo half buried at the south edge (a first sign that she was here).
- Light sources: Moon rim light, Glow_Cyan from deep crevasse cracks, a dying Floodlight_Post on the snowcat (flicker), red blink of the antenna array growing.
- Living world: 6 Critter_Skitter, 2 Critter_Flyer flocks (5), 10 Critter_Floater, 1 Critter_Grazer (arctic) very far south (> 120 m) walking along the ridge, snow gusts that cross the field every ~15 s, crevasse wind howl.
- Boundaries: North: pressure-ridge Ice_Cliff chain 60-70 m off the main line; south: crevasse field and ice ridge beyond; east and west: open snow continuing as drift fields into fog. The plain's centre has no wall.
- Flow-field nav bounds: centre [215, 75], half-extents [85, 85]

### A3 Convoy Graveyard
- Mood / light: Blue night with a pale haze, frozen trucks as black shapes with ice crusts, a few lit cabin windows flickering amber, a strange stillness.
- Memorable: A convoy frozen in a line where the plain climbs toward the compound: trucks, sleds and an overturned crawler-tractor as tall as a house; engine blocks coated in ice.
- Light sources: Amber cabin lights flickering in 3 trucks (Glow_Orange), Emergency_Light_Red on the tractor, Floodlight_Post cluster at the convoy end, antenna blink ahead.
- Living world: 6 Critter_Skitter under the trucks, 1 Critter_Flyer flock (6), 6 Critter_Floater, loose tarp flapping, metal groaning in the cold, snow gusts, a stuck radio crackling inside a cab.
- Boundaries: North: Ice_Cliff_Wall chain and spire cluster 60 m off the line; south: crevasse edge and ridge; east: berm (Snow_Mound and Ice_Plateau) hiding the compound fence until the climb; west: open snow.
- Flow-field nav bounds: centre [345, 225], half-extents [80, 70]

### A4 Gate Yard
- Mood / light: Hard blue floodlight pools in a dark yard, long cold shadows, flicker: some lights burn, others buzz and die; snow falling thinly.
- Memorable: The perimeter fence and its half-frozen gate on a +3 m berm; inside, a wide yard of parked loaders, idle turrets pointing at nothing, a guard house and the first look at the dark outpost silhouette beyond.
- Light sources: 4 Floodlight_Tall (2 flicker, 2 dead), Lamp_Wall_Flicker on the Gate House, Emergency_Light_Red on the gate, the antenna blink, CP1 Floodlight_Post.
- Living world: 5 Critter_Skitter on the fuel drums, 1 Critter_Flyer flock (4) over the fence, 4 Critter_Floater, steam venting from a pipe, a loose gate chain clanking in the wind, a distant alarm that never finishes its cycle.
- Boundaries: Perimeter: Fence_Section_4m chain 70-80 m off the main line broken by Fence_Broken_Section and snow-banked Ice_Cliff_Low; beyond the fence: dark snowfield with Ice_Spire silhouettes; the compound buildings stand along the north-east as soft walls.
- Rooms (roof hidden / cutaway while the player is inside; walls to 3 m height fade when between camera and player):
  - R6 Gate House - centre [525, 385], 18 x 14 m, floor y +3: Guard hut: BLUE keycard, Weapon_Crate_Rocket (Rocket launcher), CP1 workbench just outside.
- Flow-field nav bounds: centre [480, 350], half-extents [80, 70]

### A5 Research Lab
- Mood / light: Interior, cold blue-white fluorescent strips flickering, amber emergency strips in the south; frost on glass, breath fog; the camera sees through a cutaway roof.
- Memorable: A huge main lab hall with two rows of benches and notes pinned to walls; the cryo lab with empty pods; the burst cages of the vault; Lyra's bench with her handwriting.
- Light sources: Light_Ceiling_Fluorescent (4 of 12 flicker), Emergency_Light_Red in the vault, terminal screens (Glow_Cyan), moon through the gallery windows.
- Living world: 3 Critter_Floater-like dust motes, drip and ice cracking sounds, flickering strips, a terminal reboot loop, a freezer compressor shutting down, papers fluttering in a draught.
- Boundaries: Walls: Module shells with 3 m cutaway wall faders; window frames show the snowfield (no void outside: snow ground tiles continue past the building and fog hides the far edge).
- Rooms (roof hidden / cutaway while the player is inside; walls to 3 m height fade when between camera and player):
  - R1 Lab Hall - centre [575, 478], 70 x 50 m, floor y +3.2: Main lab: benches in two long rows with 8 m lanes between, central open floor for kiting; entrance W (D3), exits E to the Vault (D6), S to the Director office (D5), N door to the Cryo lab (D4).
  - R2 Cryo Lab - centre [645, 462], 44 x 36 m, floor y +3.2: Frosted cryo pods and the Breaker B1; powers D4; E5 stalkers hide here in the flicker.
  - R3 Specimen Vault - centre [640, 508], 44 x 32 m, floor y +3.2: Burst cages along the walls; the path to the east exit runs through its open centre (E6).
  - R4 Director Office - centre [562, 516], 40 x 24 m, floor y +3.2: Keypad room (D5). Holds the RED keycard and the director's log.
  - R5 Observation Gallery - centre [580, 441], 80 x 16 m, floor y +3.2: Long window strip looking over the yard (vantage on the snowfield); optional dead-end with a scrap cache.
- Flow-field nav bounds: centre [600, 480], half-extents [80, 60]

### A6 Antenna Field
- Mood / light: Wind-swept open snow under the moon, red aviation blinks pulsing across the whole field, dishes as black silhouettes, aurora curtain overhead; harsh and big.
- Memorable: The outpost's antenna farm: a 60 m lattice mast, a tilted 16 m dish, small masts on a gantry deck (+6 m, vantage onto the Dome), cable runs buried in drifts.
- Light sources: Antenna_Array_Tall red blink (Glow_Red), 3 Floodlight_Tall on the gantry, Glow_Cyan indicator on the dish, Emergency_Light_Red on the Relay Hut (CP2), CP2 Floodlight_Post.
- Living world: 6 Critter_Skitter near cable drifts, 2 Critter_Flyer flocks (6), 8 Critter_Floater, wind whistling on the masts, guy wires humming, dish creak, cables sparking in the wind, snow gusts.
- Boundaries: North: ice ridge with Ice_Cliff_Wall chain and a drop to the crevasse sea; east: Ice_Cliff_Low and boulders then deep snowfield; south: low berm and the Dome's outer fence; all 60+ m from the line.
- Flow-field nav bounds: centre [750, 610], half-extents [95, 80]

### A7 Greenhouse Dome
- Mood / light: The only warm light of the chapter: dim teal-white grow lamps in a frozen glass dome, frost on every pane, moonlight through glass facets, still air and a faint lullaby; unsettling beauty.
- Memorable: A frozen garden under a glass dome: rings of dead planters, a frozen fountain plaza in the centre where a woman waits, lamps blinking on one by one as Kai walks in.
- Light sources: Grow_Lamp (24, dim teal-white Glow_Cyan, 6 flicker), moon through the dome facets, frost glints, a warm Glow_Orange wall lamp on the west door.
- Living world: No critters except 4 Critter_Floater (dust motes) and drifting frost crystals; lamps humming; water dripping from Ice_Stalactite; a woman's quiet humming (the lure); ice tick-tick as the dome expands.
- Boundaries: Dome wall: Module_Dome_Frame glass facets all round at r 52-55 with frost texture so the player sees only moonlit white; two openings (NE gate D8, W door D9); beyond the glass the snow continues (no void). Planter rings and Plant_Frozen_Tall screen the inner wall.
- Flow-field nav bounds: centre [650, 775], half-extents [65, 65]

### A8 Quarters Block
- Mood / light: Interior, muted amber lamps, the only room with a human warmth: unmade beds, a half-written note, steam on windows; sad and quiet. Outside, the blizzard thickens.
- Memorable: The crew's living block: a mess hall with a photo wall, dorms and a west lounge; at the south-west Lyra's quarters, her bed made, a desk with her journal and photos of Kai.
- Light sources: Warm Glow_Orange wall lamps (Lamp_Wall_Flicker), a desk lamp in Lyra's room, window glow (moon blue), dim Emergency_Light_Red in the stores.
- Living world: Floating dust motes, a wall clock ticking, a kettle on the stove still dripping, wind against the windows, the Mimic's claws scratching at D10 (right after the chase) fading away.
- Boundaries: Walls: Module shells; windows look onto the snow yard (finished snow ground; blizzard fog hides the far edge). No void.
- Rooms (roof hidden / cutaway while the player is inside; walls to 3 m height fade when between camera and player):
  - R11 Mess Hall - centre [510, 782], 56 x 44 m, floor y +3: Big mess: tables pushed aside, photo wall; first calm room after the Mimic, entrance E (D10).
  - R12 Dorm - centre [462, 764], 36 x 24 m, floor y +3: Bunks, personal items; dressing only.
  - R13 West Lounge - centre [462, 788], 36 x 24 m, floor y +3: Link room between mess and the west door (D12) and Lyra's door (D11).
  - R14 Lyra's Quarters - centre [462, 814], 36 x 28 m, floor y +3: Bed, desk with journal (Lyra_Journal), wall photos of Kai and Lyra. No enemies, no fight. Soft light.
  - R15 Stores - centre [510, 822], 56 x 20 m, floor y +3: Washroom and stores strip; scrap cache.
- Flow-field nav bounds: centre [490, 790], half-extents [65, 55]

### A9 Server Hall
- Mood / light: Interior, near dark: only rack LEDs (green and red), a cold blue glow from the dead main screen, steam, flicker; the dread of an empty machine room.
- Memorable: A machine hall of racks in broken rows around open lanes; a control room with the main computer; a cooling plant with a breaker; a vault with the green keycard.
- Light sources: Rack LEDs (Glow_Green/Glow_Red strips), Computer_Main_Screen (Glow_Cyan), Emergency_Light_Red sweeps in the control room, steam vents lit by LEDs.
- Living world: Fan whine dying, relay clicks, a distant hard drive grinding, steam hiss, a rack LED row 'chasing' unpredictably.
- Boundaries: Walls: Module shells; no outside visible except two narrow frosted windows. No void.
- Rooms (roof hidden / cutaway while the player is inside; walls to 3 m height fade when between camera and player):
  - R7 Server Floor - centre [330, 755], 60 x 50 m, floor y +3: Open floor of server racks in broken rows (8 m lanes), dark; E11 stalkers.
  - R8 Control Room - centre [375, 729], 26 x 24 m, floor y +3: Main computer: the Rescue team dispatched log. Needs power from Breaker B2.
  - R9 Cooling Plant - centre [284, 728], 28 x 22 m, floor y +3: Breaker B2 and pipe maze; steam vents.
  - R10 Server Core - centre [286, 792], 32 x 26 m, floor y +3: Vault room: GREEN keycard (hangar). RED door D16.
- Flow-field nav bounds: centre [330, 760], half-extents [70, 55]

### A10 Hangar and Landing Field
- Mood / light: Hangar interior: hard amber work lights and hazard stripes in black shadow; outside the landing field in cold blue night with the first sign of dawn at the horizon (the end of the long night).
- Memorable: A hangar with a parked skiff and crate stacks, an armory for rocket ammo, and a snow landing field beyond with snowcat tracks that lead toward the crater sector.
- Light sources: Hazard Glow_Orange work lamps, Floodlight_Tall x3, green beacon (Glow_Green) on the hangar roof, landing-field lights (Floodlight_Post), horizon glow.
- Living world: 6 Critter_Skitter on the landing field, 1 Critter_Flyer flock (5) over the field, 4 Critter_Floater, hangar echo, rotor-ice dripping, wind through the open exit door.
- Boundaries: Hangar walls: Module shell; landing field: Ice_Cliff_Wall chain 60 m off, Fence_Section_4m perimeter and snow berm; beyond: open snow continuing as backdrop tiles and a far ridge. The exit tracks run through a 40 m wide gap in the berm (not a corridor).
- Rooms (roof hidden / cutaway while the player is inside; walls to 3 m height fade when between camera and player):
  - R16 Hangar Hall - centre [140, 640], 90 x 70 m, floor y +3: Big hall: parked skiff, crate stacks; E12 arena; blast door S (D18), exit door N (D19).
  - R17 Armory - centre [205, 625], 30 x 26 m, floor y +3: Rocket ammo refill crates and locker row; entered from the hall.
- Flow-field nav bounds: centre [140, 625], half-extents [95, 85]

## Main path waypoints
(0,0), (60,45), (125,25), (185,85), (250,70), (300,130), (285,200), (345,255), (410,240), (455,300), (510,350), (480,405), (530,450), (575,470), (625,495), (680,520), (730,570), (780,640), (740,700), (690,725), (650,775), (600,790), (545,790), (490,770), (440,800), (390,770), (330,745), (275,770), (210,720), (160,670), (120,610), (60,555)

Turns at waypoints (deg, + = left): -54, 62, -58, 63, 52, -60, -56, 66, -11, 76, -77, -18, 3, -2, 21, 9, 69, 30, -25, 35, 17, 20, -51, 62, -8, -47, 62, 7, 11, -14.

## Height changes (all walked, none are cliffs)
| ID | Where | Position | What |
|---|---|---|---|
| H1 | Shore ramp (A1) | [32.0, 24.0] | ramp down 0 to -1 m over 60 m, 4 Ice_Ramp_8m abreast; vantage at the top reveals the first antenna blink (path s 20-80) |
| H2 | Crevasse bridges (A2) | [226.1, 75.5] | 3 Ice_Bridge_8m crossings (flat, 6 m wide, with 4 m wide ledges beside them) over 3-5 m deep crevasses; players can also walk around on the plain (path s 250-330) |
| H3 | Convoy rise (A3) | [378.5, 247.3] | slope up -1 to 0 and onto a ridge: vantage on the convoy and the Gate House roof (SB4) (path s 520-600) |
| H4 | Gate Yard berm (A4) | [450.6, 294.1] | ramp up 0 to +3 over 40 m, 4 Ice_Ramp_8m abreast, onto the compound pad; vantage over the yard (path s 640-690) |
| H5 | Antenna gantry deck (A6) | [766.1, 620.5] | optional stairs to a +6 m deck on 2 Ice_Plateau_8x8 rows; vantage reveals the Dome glow (SB9); the main line passes below (path s 1150-1190) |
| H6 | Dome steps (A7) | [685.0, 731.3] | 3 shallow steps down into the dome (-0.6 m); level plaza (path s 1320-1345) |
| H7 | Landing slope (A10) | [89.4, 582.0] | ramp down +3 to 0 over 50 m, 4 abreast, to the landing field; vantage on the dawn horizon (path s 2030-2095) |

Ground y along the path: s0:0, s60:-1, s130:-1, s400:-1, s560:0, s640:0, s690:3, s1300:3, s1330:3, s1345:2.4, s1390:2.4, s1420:3, s2030:3, s2095:0. Vantage points: shore ramp (H1) reveals the antenna blink, convoy ridge (H3) reveals the Gate House roof, gate berm (H4) reveals the yard, gantry deck (H5) reveals the Dome glow, landing slope (H7) reveals the dawn horizon.

## Encounters
| ID | Name | Area | Trigger (s, pos, r) | Count | Mix | Spawns (kind pos xN) | Pacing |
|---|---|---|---|---|---|---|---|
| E1 | Drifting Shapes | A2 | s190 [158.2, 58.2] r16 | 4 | 4 Crawler | snow_drift [160.6, 72.0] x2; snow_drift [160.6, 44.4] x2 | first contact after 190 m of quiet: 4 frost-crusted crawlers rise out of drifts at the flanks; easy, teaches that snow hides enemies. |
| E2 | Crevasse Burrowers | A2 | s290 [245.5, 71.0] r18 | 3 | 3 Burrower | crevasse [250.6, 85.1] x1; crevasse [251.3, 55.0] x1; crevasse [231.5, 71.0] x1 | three Burrowers erupt from crevasse lips; ice bridges cross the cracks so the player can kite on the packed snow (cracks glow faint cyan as a tell). |
| E3 | Frozen Convoy | A3 | s500 [326.1, 237.7] r20 | 8 | 6 Crawler, 2 Spitter | under_vehicle [326.1, 253.7] x3; under_vehicle [326.1, 221.7] x3; truck_roof [345.8, 241.2] x2 | convoy ambush: 6 crawlers from under the trucks, 2 Spitters on truck roofs; use the trucks as cover. |
| E4 | Fence Breach | A4 | s700 [479.1, 322.0] r22 | 9 | 8 Crawler, 1 Carapace | fence_breach [475.6, 341.7] x4; fence_breach [475.6, 302.3] x4; snow_drift [501.1, 322.0] x1 | yard fight at the berm: the fence tears open, 8 crawlers and one Carapace (first fight with the new Rocket launcher from the Gate House; roll behind it). |
| E5 | Cryo Stalkers | A5 | s930 [583.2, 474.1] r14 | 2 | 2 Stalker | vent [583.2, 486.1] x1; vent [590.2, 462.0] x1 | inside the Lab Hall, under flickering light: 2 Stalkers lunge only when the strip flickers dark; short and tense. |
| E6 | Specimen Cages | A5 | s990 [637.1, 500.5] r14 | 6 | 6 Crawler | cage_burst [637.1, 510.5] x3; cage_burst [637.1, 490.5] x3 | triggered by taking the RED keycard: the vault's cages burst open as the player crosses the open vault floor to the exit. |
| E7 | Antenna Gantry | A6 | s1130 [742.9, 588.0] r24 | 13 | 10 Crawler, 2 Spitter, 1 Carapace | snow_drift [738.7, 611.6] x4; gantry [769.2, 597.6] x2; snow_drift [738.7, 564.4] x3; snow_drift [718.9, 588.0] x3; gantry [757.9, 614.0] x1 | the biggest fight: 10 crawlers in 2 waves (6+4) over the open field, Spitters on the gantry deck, a Carapace walking in from the cable drifts; 150 m kiting, rockets work. |
| E8 | Snow Erupts | A6 | s1205 [773.8, 649.2] r22 | 7 | 3 Burrower, 4 Crawler | burrow [773.8, 667.2] x2; burrow [758.2, 658.2] x1; snow_drift [762.8, 668.3] x4 | short sharp fight before the Relay Hut; CP2 immediately after. |
| E9 | The Embrace | A7 | s1370 [660.0, 762.5] r22 | 1 | 1 Mimic | mimic_plaza [670.0, 762.5] x1 | scripted set-piece at the Fountain Plaza, see Tension set-piece: Lyra's silhouette turns, Kai holds her, the Mimic transforms; no fight, a forced stagger, HP drops to 40% (never to death). |
| E10 | The Chase | A7 | s1425 [612.6, 786.2] r26 | 7 | 1 Mimic, 6 Crawler | mimic_plaza [601.3, 790.3] x1; vent [636.6, 786.2] x3; vent [612.6, 766.2] x3 | the Mimic hunts Kai across the Dome and the 55 m snow yard to the Quarters; crawlers pour from the dome vents; the Mimic cannot be hurt, only escaped; D10 closes behind Kai. |
| E11 | Dark Aisles | A9 | s1700 [360.7, 757.8] r22 | 7 | 3 Stalker, 4 Crawler | vent [360.7, 775.8] x2; vent [360.7, 739.8] x2; rack_gap [384.7, 757.8] x3 | in the dark server floor: 3 Stalkers and 4 crawlers lurk between racks; the rack LEDs are the only tell; calm afterwards in the Core. |
| E12 | Hangar Stand | A10 | s1960 [152.5, 658.7] r24 | 11 | 1 Mimic, 8 Crawler, 2 Carapace | mimic_hangar [172.5, 658.7] x1; roof_drop [148.7, 680.4] x4; roof_drop [148.7, 637.0] x4; door_burst [128.5, 658.7] x2 | the finale: the Mimic returns in the hangar and is now killable (take rockets from the Armory; weak spot: the chest seam after it lunges); 8 crawlers and 2 Carapaces in 2 waves; D19 opens at the end. |

Enemy count ramp: 4, 3, 8, 9, 2, 6, 13, 7, 1, 7, 7, 11 (total 78). Spawn kinds: snow_drift (rises out of a drift), crevasse (burrow from a crack lip), under_vehicle, truck_roof, fence_breach, vent, cage_burst, gantry (deck), burrow, rack_gap, roof_drop, door_burst, mimic_plaza, mimic_hangar. Waves inside one encounter come 6 s apart. Trigger fires once when the player enters the radius; enemies only wake inside the area nav box; interiors use door_burst/vent spawns inside rooms.

## Pacing and story beats
| ID | s | Position | Beat |
|---|---|---|---|
| SB1 | 0 | [0.0, 0.0] | Kai exits the Hive Tunnels onto the ice; comms HUD shows jammed (cover for the silent radio); far in the north-east the red blink of the outpost's antenna. Kai: 'That's her base.' |
| SB2 | 130 | [112.6, 28.8] | Frozen Snowcat with Lyra's team logo, half buried; sled tracks lead toward the compound. Kai: 'She was here.' Nothing else to read: the radio only hisses. |
| SB3 | 330 | [272.7, 97.2] | Quiet stretch (300-420): walk the crevasse bridges, aurora overhead, antenna blink grows, wind. No enemies. |
| SB4 | 560 | [378.5, 247.3] | Vantage above the convoy: a woman's silhouette stands on the Gate House roof, turns, and steps behind it (the Mimic's lure; the gate yard later turns out to be empty). |
| SB5 | 690 | [471.8, 315.2] | Broken systems montage (cover for the scanner): the gate stuck half open, idle Sentry_Turret pointing at the sky, floodlights buzzing out, Gate House scanner 'SENSOR FROZEN'. All shown before the lab. |
| SB6 | 790 | [486.9, 392.4] | Gate House: BLUE keycard and the Rocket launcher crate; log of the last day (storm, evacuation order, comms cut); CP1 workbench: Scrap upgrade. |
| SB7 | 869 | [528.1, 448.3] | Lab entrance: the door scanner logs 'PERSONNEL: 0' mid-way through a glitching log (also 'TEMP -999 C', 'DOOR 3: OPEN/CLOSED'); the screen flickers and Kai hits it: 'Piece of junk.' (the 0 personnel clue). |
| SB8 | 925 | [578.7, 471.9] | Lab Hall: Lyra's bench with her handwriting, notes about the hive 'copying' what it eats, the keypad code 0714 ('our day'); the Cryo lab; the Director's log says 'we stayed after the evacuation order because Lyra found the signal' (does not mention Kai). |
| SB9 | 1180 | [771.9, 628.7] | Antenna gantry vantage: the Dome far south-west lights up, lamp by lamp; a figure stands inside. Kai: 'Lyra...' |
| SB10 | 1330 | [685.0, 731.3] | Dome east gate opens by itself; warm teal light, a lullaby hummed; the woman stands with her back turned at the Fountain Plaza (60 m walk, no enemies). |
| SB11 | 1370 | [660.0, 762.5] | THE EMBRACE: Kai runs to her and holds her; she is real, warm, familiar; then the arms tighten and she turns into the Mimic (the lowest point). Kai is thrown back, HP at 40%, the dome west door slams and locks. |
| SB12 | 1425 | [612.6, 786.2] | The chase: the lamps die one by one, the door unlocks; Kai runs; reaches the Quarters and slams D10; the claws scratch the door and stop. |
| SB13 | 1490 | [548.2, 790.0] | Kai sits in the dark mess hall, alone, silent for a beat (no dialogue); then the west lounge. |
| SB14 | 1530 | [510.4, 777.4] | Lyra's quarters: bed, photos, the journal. Last entry: 'A ship came down in the crater. I know that ship. I'm going to bring him home.' Kai reads it as hope: she knows he is there and is coming. A beat of quiet; rocket ammo and CP-free rest. |
| SB15 | 1700 | [360.7, 757.8] | Server Control Room: the computer reboots: 'RESCUE TEAM DISPATCHED: CRATER SECTOR' (timestamp 3 days ago). A second scanner prints 'PERSONNEL: 412' and another 'PERSONNEL: -3' so the '0' reads as one more malfunction. Kai: 'She sent a team. They're out there.' |
| SB16 | 1790 | [278.4, 768.5] | Server Core: GREEN keycard; the main screen shows a map with the crater sector circled. |
| SB17 | 1960 | [152.5, 658.7] | Hangar: the Mimic returns in Lyra's silhouette from the skiff's shadow; Kai: 'You are not her.' The stand (E12). |
| SB18 | 2090 | [67.3, 561.7] | Exit: snowcat tracks lead off toward the crater sector; dawn light on the horizon. Kai: 'Hold on. I'm coming.' (Level end, next: Ch7 Sunken Lab). |

Rhythm: approach (s0-190, quiet) - E1 - E2 - crevasse bridges - convoy E3 - silhouette on the roof - gate yard (broken systems) - E4 - CP1 - lab door (0 personnel) - lab E5/E6 - antenna E7/E8 - CP2 - Dome walk (quiet) - E9 Embrace (the lowest point) - E10 Chase - Quarters (silence, journal) - Server Hall E11 - Core (rescue log) - CP3 - Hangar E12 - exit.

## Checkpoints (workbenches: refill HP, save, respawn)
| ID | Position | Path s | Area |
|---|---|---|---|
| CP0 | [7.2, -9.6] | 0 | A1 |
| CP1 | [473.3, 396.4] | 800 | A4 |
| CP2 | [748.9, 704.7] | 1265 | A6 |
| CP3 | [235.3, 729.3] | 1850 | A10 |

Place each Checkpoint_Workbench 8-10 m beside the path with a Floodlight_Post. CP2 sits in the Relay Hut right before the Dome so death in E9/E10 respawns outside the set-piece; the Quarters have no workbench on purpose (no upgrade menu in Lyra's room).

## Side branches, loop and secrets
| ID | Name | Branch start s | Polyline | Reward |
|---|---|---|---|---|
| B1 | Snowcat Ice Cave | 110 | [[93.5, 34.7], [68.5, -10.3], [38.5, -35.3]] | Ember_Orb + 1 Scrap cache: A small blue ice cave off the shore with a wrecked sled and a hidden stash. |
| B2 | Crevasse Ledge | 260 | [[216.3, 77.8], [206.3, 107.8], [231.3, 129.8]] | Memory_Shard 1 (Lyra: field recorder) + Ember_Orb: A packed-snow ledge along a crevasse; Lyra's field recorder glows in a drift: 'Day 41. I keep talking to him in my head. I tell him the sky here is the colour of his jacket.' |
| B3 | Convoy Fuel Depot | 520 | [[340.8, 251.2], [370.8, 221.2], [395.8, 191.2]] | Ember_Orb + 3 Scrap caches: A fuel depot of frozen drums behind the tractor; sparking generator. |
| B4 | Dish Ridge | 1150 | [[754.5, 604.3], [794.5, 624.3], [814.5, 594.3], [824.5, 564.3]] | Memory_Shard 2 (Lyra) + Ember_Orb: Up the ridge behind the big dish: Lyra's second recorder: 'The hive copies what it eats. I am not afraid of that. I am afraid of what it will copy next: him.' (misdirection: she fears for Kai). |
| B5 | Boiler House | 700 | [[479.1, 322.0], [444.1, 342.0], [419.1, 357.0]] | Ember_Orb + 2 Scrap caches: A boiler shed west of the yard: warm steam, a hidden stash; guarded by 3 hidden crawlers (secret guard). |
| L1 | Outer Fence Loop (optional) | 1215 to 1450 | [[768.3, 657.6], [835, 690], [800, 770], [730, 830], [650, 860], [585, 845], [588.2, 790.0]] | 2 Ember_Orb + 1 Scrap cache + Dome exterior vista: Optional detour around the dome's outside under the glass wall; rejoins by the Dome west door; no encounters. |

Secret objects: ember x8, scrap_cache x9, memory_shard x2. Full positions in the JSON `secrets`.

## Landmarks
- LM1 Glacier cave arch [-10, 2] (A1): Ice_Arch at the cave mouth: the start frame
- LM2 Antenna array tower [800, 655] (A6): 60 m lattice with red aviation blink, seen as a red pulse from the whole approach
- LM3 Overturned crawler-tractor [345, 225] (A3): House-sized frozen tractor, lit by Emergency_Light_Red
- LM4 Outpost gate sign [455, 297] (A4): Stuck-open perimeter gate under a lit sign 'VEYRA-9 RESEARCH OUTPOST'
- LM5 Lab roof radome [655, 520] (A5): Roof radome and the lit gallery window strip
- LM6 Greenhouse dome glow [650, 775] (A7): Teal-white glass dome glowing in the dark, seen from the gantry
- LM7 Dead wind turbine [570, 835] (A8): Stopped turbine whose blade creaks round in gusts
- LM8 Hangar green beacon [140, 678] (A10): Green beacon on the hangar roof: the goal marker
- LM9 Exit tracks [60, 555] (A10): Snowcat tracks over the landing field toward the crater sector

## Keycard and door logic
| Door | Name | Position | Type | Requires | Note |
|---|---|---|---|---|---|
| D1 | Perimeter Gate | [455, 297] | stuck | none | Fence_Gate_Main frozen half open; Kai squeezes through (broken system #1, cover for later stuck doors). |
| D2 | Gate House Door | [517, 385] | free | none | Lock broken; always open. |
| D3 | Lab Main Entrance | [532, 452] | blue | BLUE keycard | Scanner panel beside it logs PERSONNEL 0 (see Broken systems). Reader shows blue. |
| D4 | Cryo Lab Door | [615, 462] | power | Breaker B1 on | Dead until Breaker B1 (Breaker_Panel on the Lab Hall wall at [552, 470]) is thrown. |
| D5 | Director Office Door | [562, 503] | keypad | Keypad code 0714 | Code on a note in the Lab Hall bench (Lyra's handwriting: 'our day, 0714') and on the Dome plaque; after 3 wrong tries Kai says 'It's our anniversary' and the code fills. |
| D6 | Vault Door | [614, 500] | free | none | Opens normally. E6 fires when the RED keycard is picked up. |
| D7 | Lab East Exit | [672, 518] | free | none | Wedged open by a toppled crate; leads to the Antenna Field. |
| D8 | Dome East Gate | [700, 735] | script | story | Opens on its own when Kai reaches 20 m; grow lamps switch on inside (the lure). |
| D9 | Dome West Door | [598, 788] | script | story | Locks when the Mimic transforms; unlocks when the chase starts (E10) so Kai can run out. |
| D10 | Quarters East Door | [541, 790] | free | none | Heavy; Kai slams it behind him: the Mimic claws at it and gives up (safe room). |
| D11 | Lyra's Door | [462, 800] | keypad | Keypad code 0714 | Same code as D5; Kai enters it with no hesitation. |
| D12 | Quarters West Door | [444, 788] | free | none | Opens to the service yard toward the Server Hall. |
| D13 | Server Hall East Door | [390, 770] | red | RED keycard | Main server hall entrance. |
| D14 | Control Room Door | [374, 741] | free | none | Always open; computer needs Breaker B2. |
| D15 | Cooling Plant Door | [298, 735] | free | none | Open; contains Breaker B2 at [278, 726]. |
| D16 | Server Core Door | [302, 792] | red | RED keycard | Vault door; GREEN keycard inside. |
| D17 | Server Hall West Door | [270, 770] | free | none | Always open. |
| D18 | Hangar Blast Door | [172, 676] | green | GREEN keycard | Heavy blast door, opens slowly. |
| D19 | Hangar Exit Door | [118, 605] | script | E12 cleared | Locks at E12 start, opens when the Mimic dies; leads to the landing field and the exit. |

Keycards:

| Card | Found | Position | Opens | Hint |
|---|---|---|---|---|
| BLUE | Gate House (A4) | [524, 380] | D3 Lab Main Entrance | Found in the Gate House after the yard fight; the Gate House scanner blinks blue in the dark. |
| RED | Director Office (A5) | [552, 516] | D13 Server Hall East Door, D16 Server Core Door | In a drawer: door D5 keypad code 0714 (note in the Lab Hall). Picking it up triggers E6. |
| GREEN | Server Core (A9) | [284, 794] | D18 Hangar Blast Door | In the Core vault behind D16; the main screen shows the hangar map. |

Puzzles (small, never blocking longer than ~2 min):

| Puzzle | Where | What |
|---|---|---|
| Breaker B1 | Lab Hall [552, 470] | powers D4 (Cryo lab): throw 1 of 3 switches (the right one glows amber; the others spark: clear hint, no trial and error); 20 s. |
| Keypad 0714 | D5 and D11 | code on the bench note (Lab Hall) and the plaque in the Dome; auto-fill after 3 failures ('It's our anniversary'); no softlock. |
| Breaker B2 | Cooling Plant [278, 726] | turns on the Control Room computer (rescue log) and the rack LEDs; the Control Room is optional for the exit but gives the log and the hangar map. |

Softlock guards: every keycard sits on the main line side of its door within 90 m; a keycard lost on death stays collected (saved at the next checkpoint or when picked up); doors never lock the player into an area without a way back (D9 reopens when E10 starts; D19 opens when E12 ends); each card pickup shows a compass pulse toward its door. Flow field: locked doors are blocked cells for enemies; scripted doors flip at the given beats.

## Broken systems and the '0 personnel' cover
The '0 personnel' clue must read as one malfunction of many. The scanner is shown ONLY after the player has seen at least 4 other broken systems (SB5) and is followed by readings that are obviously nonsense.

| # | Broken system | Where | How it is shown |
|---|---|---|---|
| 1 | Perimeter gate stuck half open | D1 [455, 297] | Door_Stuck / Fence_Gate_Main jammed in ice, Kai squeezes through |
| 2 | Sentry turrets never turn | A4 yard (x4) | Sentry_Turret_Idle pointing at the sky, one clicks dryly when passed |
| 3 | Floodlights buzz out | A4, A6 | Floodlight_Tall flicker then die; Lamp_Wall_Flicker |
| 4 | Gate House scanner | D2 [517, 385] | 'SENSOR FROZEN, ERR 0x3F' |
| 5 | Lab door scanner (the clue) | D3 [532, 452] | Garbled log: 'DOOR 3 ... TEMP -999 C ... PERSONNEL: 0 ... CLOCK 00:00:00' scrolling past in 4 s |
| 6 | Fluorescent strips flicker | A5, A9 | Light_Ceiling_Fluorescent |
| 7 | Cryo pods read nonsense | R2 | Terminal 'POD 4: -88%' |
| 8 | Dead terminal screens | A5, A9 | Terminal_Console showing a reboot loop |
| 9 | Server Hall scanner (distractor) | D13 [390, 770] | 'PERSONNEL: 412' |
| 10 | Quarters scanner (distractor) | D12 [444, 788] | 'PERSONNEL: -3' |
| 11 | Hangar door panel | D18 [172, 676] | 'ID: ERROR' then opens on the card |
| 12 | Heating pumps run backwards | A8 | Steam_Vent breathing into the room |

Rule: never an on-screen reaction from Kai to '0 personnel'; HUD text only appears as part of the scrolling log; the text is brief and cannot be paused.

## Tension set-piece: The Mimic (no boss)
No boss in Ch6. The tension comes from one scripted sequence in four beats in the Greenhouse Dome and the yard, and the final stand in the hangar. The Mimic can only appear as Lyra's silhouette; harmless decoys build the paranoia (8 Parka_Pole silhouettes in A4/A6/A7: coats on poles that look like a figure at night).

**Beat 1 - The Lure (A7, s 1320-1370, no enemies).** Dome gate D8 [700, 735] slides open at 20 m; grow lamps switch on one by one toward the plaza (lamp wave 4 s); a lullaby plays positionally from the Fountain Plaza [650, 775] (r 12). A woman stands there with her back to Kai (Mimic_Lyra silhouette, Alien_Pale hidden by Lyra's coat). 60 m of open frozen garden, planters make a loose spiral so the walk winds; Kai speaks at 15 m: 'Lyra?'. Control stays with the player until 12 m, then the camera pushes in for 2 s and movement slows to 2 m/s.

**Beat 2 - The Embrace (E9, scripted, 12 s).** She turns, with Lyra's face; Kai drops the weapon and holds her: camera pulls up, the lullaby stops, the ice cracks audibly. Her arms tighten, the coat splits, chitin: transformation to the Mimic (Idle -> Grab -> Lash clips). Kai is thrown 8 m to the south-west, HP clamped to 40% (never death), the weapon is back in his hand, D9 slams and locks, the lamps go out except a path of 6 lamps toward D9.

**Beat 3 - The Chase (E10, ~25 s).** The Mimic is invulnerable (shots only stagger it for 0.3 s; its aura flickers). Run 50 m across the dome to D9 [598, 788] (unlocks when the first lamp dies), then 55 m across the open snow yard (3 Floodlight_Post make a lit lane 40 m wide) to D10 [541, 790]. The Mimic walks fast at 5 m/s and lunges every 4 s: 14 m dash with a 0.8 s telegraph (eyes Glow_White, screech), roll i-frames avoid it; a hit costs 15% HP but never drops below 10% (mercy clamp). 6 crawlers pour from dome vents to pressure the flanks. Reaching D10: Kai slams it, the claws scratch the door and fade away: safe room (Quarters). Respawn on death: CP2.

**Beat 4 - The Silence (A8, s 1490-1560, no enemies).** Kai sits in the dark mess hall for a beat; no HUD text; wind. Then the west lounge and Lyra's door (keypad 0714) and the journal (SB14).

**Beat 5 - The Hangar Stand (E12, s 1960).** The Mimic is now killable (Rocket launcher refills in the Armory [205, 625]): it hides as Lyra's silhouette in the skiff shadow, reveals at 10 m; 2 phases: lunge/lash with crawler waves (8), then 2 Carapaces; the Mimic's weak spot (chest seam, Glow_Weak) shows for 2 s after each lunge; 3 rockets or about 12 blaster hits kill it; D19 [118, 605] opens when it dies.

Fairness: every attack is telegraphed; the arena is the open hangar hall (90 x 70) so kiting works; deaths respawn at CP2 (Dome) or CP3 (hangar). Audio: the lullaby, then silence, then Lyra's voice warping into a screech (foreshadows Ch7's Rememberer). Camera: a push-in at the embrace, then free again.

## Lighting per area
- Areas A1-A4, A6 outdoors: moon blue + aurora, fog #1b2a45, floodlight pools with bloom; light grading: desaturated blue-teal, slight vignette, snow sparkle.
- Interiors: cold white fluorescent strips (flicker 4-7 Hz on 1/3 of them), amber emergency strips; a flashlight cone from Kai's suit gets stronger in dark rooms.
- Dome: the only warm-white light (Glow_Cyan dim teal-white), blooming; Quarters: amber (Glow_Orange).
- Hangar and landing field: orange hazard lamps inside, dawn horizon outside.

## Dressing plan (counts of kit pieces per area; dense target >= 1 prop per 25 m2 of playable ground)

| Piece | A1 | A2 | A3 | A4 | A5 | A6 | A7 | A8 | A9 | A10 | Total |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Antenna_Array_Tall | - | - | - | - | - | 1 | - | - | - | - | 1 |
| Antenna_Dish_Large | - | - | - | - | - | 1 | - | - | - | - | 1 |
| Antenna_Mast_Small | - | - | - | - | - | 5 | - | - | - | - | 5 |
| Bed_Single | - | - | - | - | - | - | - | 20 | - | - | 20 |
| Breaker_Panel | - | - | - | - | 1 | - | - | - | 1 | - | 2 |
| Bunk_Bed | - | - | - | - | - | - | - | 30 | - | - | 30 |
| Cable_Run_Ice | - | - | 39 | 39 | - | 76 | - | - | 54 | 60 | 268 |
| Chair_Office | - | - | - | - | 70 | - | 3 | 50 | 43 | - | 166 |
| Checkpoint_Workbench | 1 | - | - | 1 | - | 1 | - | - | - | 1 | 4 |
| Computer_Main_Screen | - | - | - | - | - | - | - | - | 1 | - | 1 |
| Crevasse_Ledge_Straight | - | 58 | - | - | - | - | - | - | - | - | 58 |
| Cryo_Pod | - | - | - | - | 42 | - | - | - | - | - | 42 |
| Debris_Litter_Papers | - | - | - | 65 | 140 | 57 | 38 | 99 | 76 | 60 | 535 |
| Desk_Work | - | - | - | - | 42 | - | 2 | 30 | 32 | - | 106 |
| Door_Blast_Hangar | - | - | - | - | - | - | - | - | - | 1 | 1 |
| Door_Keycard_Locked | - | - | - | - | 1 | - | - | - | 2 | 1 | 4 |
| Door_Scanner_Panel | - | - | - | - | 1 | - | - | - | 2 | - | 3 |
| Door_Sliding_Double | - | - | - | - | - | - | 2 | - | - | - | 2 |
| Door_Sliding_Single | - | - | - | - | 6 | 1 | - | 6 | 4 | - | 17 |
| Emergency_Light_Red | - | - | 4 | 4 | 3 | 3 | - | 2 | 4 | 3 | 23 |
| Fence_Broken_Section | - | - | - | 16 | - | 19 | - | - | - | - | 35 |
| Fence_Gate_Main | - | - | - | 1 | - | - | - | - | - | - | 1 |
| Fence_Post_Corner | - | - | - | 13 | - | - | - | - | - | - | 13 |
| Fence_Section_4m | - | - | - | 104 | - | 57 | 19 | - | - | 60 | 240 |
| Floodlight_Post | 2 | 2 | 3 | 2 | - | 2 | - | - | - | 3 | 14 |
| Floodlight_Tall | - | - | - | 4 | - | 3 | - | - | - | 3 | 10 |
| Fountain_Frozen | - | - | - | - | - | - | 1 | - | - | - | 1 |
| Frozen_Cargo_Sled | - | 2 | 16 | - | - | - | - | - | - | - | 18 |
| Frozen_Crawler_Tractor | - | - | 1 | - | - | - | - | - | - | - | 1 |
| Frozen_Lander_Skiff | - | - | - | - | - | - | - | - | - | 1 | 1 |
| Frozen_Snowcat | - | 2 | 13 | - | - | 1 | - | - | - | 2 | 18 |
| Frozen_Snowmobile | 2 | - | 13 | 3 | - | 3 | - | - | - | 3 | 24 |
| Frozen_Truck | - | - | 16 | 2 | - | - | - | - | - | - | 18 |
| Fuel_Drum_Frosted | - | - | 65 | 65 | - | 76 | - | - | - | 80 | 286 |
| Generator_Unit | - | - | - | 3 | - | 2 | - | - | 2 | 2 | 9 |
| Grow_Lamp | - | - | - | - | - | - | 24 | - | - | - | 24 |
| Ice_Arch | 1 | - | - | - | - | - | - | - | - | - | 1 |
| Ice_Boulder_A | 135 | 58 | 39 | - | - | 76 | - | - | - | 60 | 368 |
| Ice_Boulder_B | 135 | 70 | 52 | 39 | - | 95 | - | - | - | 80 | 471 |
| Ice_Bridge_8m | - | 6 | - | - | - | - | - | - | - | - | 6 |
| Ice_Cliff_Corner_In | - | 17 | 20 | - | - | - | - | - | - | 20 | 57 |
| Ice_Cliff_Corner_Out | 30 | 17 | 20 | - | - | 23 | - | - | - | 20 | 110 |
| Ice_Cliff_Low_A | 105 | 46 | - | 65 | - | 76 | - | - | - | 80 | 372 |
| Ice_Cliff_Wall_Straight_A | 105 | 58 | 59 | - | - | 76 | - | - | - | 70 | 368 |
| Ice_Cliff_Wall_Straight_B | 105 | 58 | 59 | - | - | 76 | - | - | - | 70 | 368 |
| Ice_Crack_Decal_A | 75 | 105 | 52 | - | - | 57 | - | - | - | - | 289 |
| Ice_Crack_Decal_B | 45 | 70 | - | - | - | - | - | - | - | - | 115 |
| Ice_Plateau_8x8 | - | 3 | - | 4 | - | 6 | - | - | - | - | 13 |
| Ice_Ramp_8m | 3 | - | 3 | 4 | - | 4 | - | - | - | 4 | 18 |
| Ice_Rubble_Cluster | 150 | 105 | 78 | 65 | 42 | 133 | 47 | - | - | 100 | 720 |
| Ice_Sheet_Tile_16 | 75 | - | - | - | - | - | - | - | - | - | 75 |
| Ice_Spire_Tall | 15 | 17 | 16 | - | - | 19 | - | - | - | - | 67 |
| Ice_Stalactite | 6 | - | - | - | - | - | 14 | - | - | - | 20 |
| Icicle_Cluster | 45 | - | - | - | 56 | - | 47 | 30 | 32 | - | 210 |
| Keycard_Pickup | - | - | - | 1 | 1 | - | - | - | 1 | - | 3 |
| Keycard_Reader | - | - | - | - | 1 | - | - | - | 2 | - | 3 |
| Keypad_Door_Lock | - | - | - | - | 1 | - | - | 1 | - | - | 2 |
| Lab_Bench_Long | - | - | - | - | 126 | - | - | - | - | - | 126 |
| Lamp_Wall_Flicker | - | - | - | 4 | - | - | - | 10 | - | - | 14 |
| Light_Ceiling_Fluorescent | - | - | - | - | 84 | - | - | 50 | 65 | 60 | 259 |
| Locker_Row | - | - | - | - | 28 | - | - | 25 | - | 3 | 56 |
| Lyra_Journal | - | - | - | - | - | - | - | 1 | - | - | 1 |
| Mess_Table | - | - | - | - | - | - | - | 50 | - | - | 50 |
| Module_Armory | - | - | - | - | - | - | - | - | - | 1 | 1 |
| Module_Control_Room | - | - | - | - | - | - | - | - | 1 | - | 1 |
| Module_Cooling_Plant | - | - | - | - | - | - | - | - | 1 | - | 1 |
| Module_Dome_Floor_Ring | - | - | - | - | - | - | 1 | - | - | - | 1 |
| Module_Dome_Frame | - | - | - | - | - | - | 1 | - | - | - | 1 |
| Module_Dorm | - | - | - | - | - | - | - | 1 | - | - | 1 |
| Module_Gate_House | - | - | - | 1 | - | - | - | - | - | - | 1 |
| Module_Hangar_Hall | - | - | - | - | - | - | - | - | - | 1 | 1 |
| Module_Lab_Cryo | - | - | - | - | 1 | - | - | - | - | - | 1 |
| Module_Lab_Gallery | - | - | - | - | 1 | - | - | - | - | - | 1 |
| Module_Lab_Hall | - | - | - | - | 1 | - | - | - | - | - | 1 |
| Module_Lab_Office | - | - | - | - | 1 | - | - | - | - | - | 1 |
| Module_Lab_Vault | - | - | - | - | 1 | - | - | - | - | - | 1 |
| Module_Link_Corridor | - | - | - | - | - | 1 | - | - | - | - | 1 |
| Module_Lounge | - | - | - | - | - | - | - | 1 | - | - | 1 |
| Module_Lyra_Quarters | - | - | - | - | - | - | - | 1 | - | - | 1 |
| Module_Mess_Hall | - | - | - | - | - | - | - | 1 | - | - | 1 |
| Module_Server_Core | - | - | - | - | - | - | - | - | 1 | - | 1 |
| Module_Server_Floor | - | - | - | - | - | - | - | - | 1 | - | 1 |
| Module_Stores | - | - | - | - | - | - | - | 1 | - | - | 1 |
| Pallet_Stack | - | - | 52 | 52 | - | 57 | - | - | - | 80 | 241 |
| Parka_Pole | - | - | - | - | - | 6 | 2 | - | - | - | 8 |
| Pebbles_Cluster | 135 | 93 | 91 | 65 | 28 | 95 | 28 | 30 | 22 | 80 | 667 |
| Photo_Wall | - | - | - | - | - | - | - | 2 | - | - | 2 |
| Plant_Frozen_Low | - | - | - | - | - | - | 113 | - | - | - | 113 |
| Plant_Frozen_Tall | - | - | - | - | - | - | 85 | - | - | - | 85 |
| Planter_Frozen_Large | - | - | - | - | - | - | 42 | - | - | - | 42 |
| Radome_Dome | - | - | - | - | 1 | - | - | - | - | - | 1 |
| Sample_Fridge | - | - | - | - | 28 | - | - | 10 | - | - | 38 |
| Sentry_Turret_Idle | - | - | - | 4 | - | - | - | - | - | - | 4 |
| Shelf_Metal | - | - | - | - | 42 | - | - | 30 | 22 | - | 94 |
| Snow_Drift_A | 209 | 139 | 156 | 130 | 42 | 208 | 28 | 30 | - | 201 | 1143 |
| Snow_Drift_B | 120 | 93 | 104 | 91 | - | 152 | - | - | - | 140 | 700 |
| Snow_Drift_C | 45 | 46 | 52 | 39 | - | 76 | - | - | - | 60 | 318 |
| Snow_Mound_Large | - | 29 | 26 | - | - | 38 | - | - | - | - | 93 |
| Snow_Pile_Door | - | - | - | 3 | 2 | - | 2 | 2 | 2 | - | 11 |
| Specimen_Cage_Big | - | - | - | - | 28 | - | - | - | - | - | 28 |
| Specimen_Tank_Small | - | - | - | - | 56 | - | - | - | - | - | 56 |
| Steam_Vent | - | - | - | 3 | - | 2 | 1 | - | 5 | 2 | 13 |
| Stove_Kitchen | - | - | - | - | - | - | - | 10 | - | - | 10 |
| Supply_Barrel | - | - | 39 | 39 | 28 | - | - | 20 | - | 60 | 186 |
| Supply_Crate | 2 | 2 | - | - | - | - | - | - | - | - | 4 |
| Supply_Crate_Frosted | - | - | 65 | 65 | 42 | 76 | 19 | 30 | 32 | 100 | 429 |
| Terminal_Console | - | - | - | - | 42 | - | - | 1 | 32 | - | 75 |
| Terminal_Server_Rack | - | - | - | - | - | - | - | - | 97 | - | 97 |
| Weapon_Crate_Rocket | - | - | - | 1 | - | - | - | - | - | 2 | 3 |
| Wind_Turbine_Dead | - | - | - | - | - | 2 | - | - | - | - | 2 |
| **All pieces** | 1546 | 1096 | 1153 | 997 | 989 | 1662 | 519 | 574 | 537 | 1574 | 10647 |

Density (pieces per 100 m2 of area, target >= 4): A1 10.3, A2 9.4, A3 8.9, A4 7.7, A5 7.1, A6 8.8, A7 5.5, A8 5.8, A9 5.0, A10 7.8. Pieces that only live in secrets (Memory_Shard, Ember_Orb, scrap caches as Supply_Crate_Frosted) are in the table or the JSON secrets. Interior areas count their furniture inside the building footprint (their density counts furniture plus decals); outdoor areas 1.0-1.6x density within 30 m of the path. Branch interiors get 1.5x the density of their area. Keycards, Lyra_Journal, Weapon_Crate_Rocket are story items placed from `keycards`/`storyBeats`.

## Boundaries and backdrop
- Playable region = union of area outlines + 50 m capsule round the main path + branch capsules (r 22-24 m). Invisible colliders on that edge; visible blockers (ice cliffs, fences, snow berms, crevasse edges, building walls) sit within 8 m of the collider so nothing feels like an invisible wall. The camera sees 15 m beyond the player, so finished terrain (snow tiles, drifts) continues >= 60 m past every collider.
- Outside: Backdrop_Snow_Tile_32 grid on every tile within 130 m of the playable region (about 848 tiles, load per zone), then a far snow plane; 30 Backdrop_Ice_Ridge_A/B placed 140+ m out (JSON `backdrop.mesas`); Backdrop_Glacier_Wall_Segment ring around the whole compound (JSON `boundaries.outerRing`, about 296 segments, double layer, always >= 200 m from the path).
- Fog: colour #1b2a45, start 30 m, end 150 m, far plane 220 m; thicker blowing-snow fog in A6 (start 20 m), low snow fog in crevasses; skybox cold blue night with a faint teal aurora, pale moon in the north-east. Interiors use short fog (start 10 m, end 60 m) tinted to the room light and the window frames show the snow beyond. No black void anywhere the camera can reach.

## Flow-field areas (grid must cover the whole nav box; 2 m cells suggested)
| Area | Centre | Half-extents | Grid cells (2 m) |
|---|---|---|---|
| A1 | [55, 20] | [90, 70] | 90x70 (6300) |
| A2 | [215, 75] | [85, 85] | 85x85 (7225) |
| A3 | [345, 225] | [80, 70] | 80x70 (5600) |
| A4 | [480, 350] | [80, 70] | 80x70 (5600) |
| A5 | [600, 480] | [80, 60] | 80x60 (4800) |
| A6 | [750, 610] | [95, 80] | 95x80 (7600) |
| A7 | [650, 775] | [65, 65] | 65x65 (4225) |
| A8 | [490, 790] | [65, 55] | 65x55 (3575) |
| A9 | [330, 760] | [70, 55] | 70x55 (3850) |
| A10 | [140, 625] | [95, 85] | 95x85 (8075) |

One grid is loaded at a time (switch when the player crosses into the next area box; neighbouring boxes overlap only in connector fields, which have no encounters). Interior boxes cover the whole building including its rooms; the flow field marks door cells as passable once open and blocked while locked, so enemies path through open doors only (locked D3/D13/D16/D18 are blocked for enemies and player alike until opened; D9 is blocked during E9). Branch pockets lie inside their parent nav box. The loop L1 has no encounters (enemies leash). Heavy crowds: encounters never exceed 13 enemies at once in an interior.

## kitNeeds (for the Blender agent; sizes in metres W x D x H, tris per ART_SPEC style: flat shaded, no textures, <= 4 materials per mesh)
Ice outpost kit (prefab research modules with cutaway roofs, snow ground tiles, ice cliffs, frozen vehicles, antenna arrays, doors, terminals, beds/desks/lab benches, crates, fences, floodlights, snow drifts). Modules export as two meshes (`<Name>` shell + `<Name>_Roof`). Budgets follow the CraterKit scale (cliff segment <= 1500, boulder <= 600, prop <= 600, big module <= 3500 + roof). Same low-poly flat-shaded style, same material names plus these new shared materials: `Snow_White` #DCE6F2, `Ice_Blue` #8FC1DA (slightly glossy), `Panel_Grey` #6C7480, `Panel_Dark` #2B3038, `Glass_Frost` #BFD9E6 (alpha 0.5), `Hazard_Yellow` (existing), `Glow_Cyan`/`Glow_Red`/`Glow_Green`/`Glow_Orange` (existing). Export to `D:/game/tools/blender/export/OutpostKit/` (NOT into Assets).
| Category | Piece | Size | Tri budget | Note |
|---|---|---|---|---|
| Modules | Module_Lab_Hall | 70x50x5 shell + 70x50 roof | 2800 + 500 | Main lab hall: shell (walls, window frames, floor slab) and separate _Roof mesh named Module_Lab_Hall_Roof for cutaway; 3 door openings (W, E, S) and 2 window rows |
| Modules | Module_Lab_Cryo | 44x36x5 shell + roof | 2000 + 400 | Cryo lab room with 4 floor sockets for Cryo_Pod, door opening W |
| Modules | Module_Lab_Vault | 44x32x5 shell + roof | 1800 + 350 | Specimen vault: 2 doors (W, E) and floor anchors for cages |
| Modules | Module_Lab_Office | 40x24x4 shell + roof | 1500 + 300 | Director office: 1 door opening N side, glass partition |
| Modules | Module_Lab_Gallery | 80x16x4 shell + roof | 1200 + 250 | Observation gallery strip with long windows facing the snowfield |
| Modules | Module_Gate_House | 18x14x4 shell + roof | 900 + 200 | Guard hut at the gate yard: 1 door, 2 windows |
| Modules | Module_Server_Floor | 60x50x6 shell + roof | 3000 + 500 | Server hall floor: 2 door openings (E, W) and a recessed channel for racks |
| Modules | Module_Server_Core | 32x26x5 shell + roof | 1800 + 300 | Core vault room with heavy door frame |
| Modules | Module_Control_Room | 26x24x4 shell + roof | 1500 + 300 | Control room with a big wall screen slot |
| Modules | Module_Cooling_Plant | 28x22x6 shell + roof | 1500 + 300 | Cooling plant: pipe stubs on walls |
| Modules | Module_Mess_Hall | 56x44x4.5 shell + roof | 2200 + 400 | Mess hall with 3 door openings |
| Modules | Module_Dorm | 36x24x4 shell + roof | 1800 + 350 | Dorm room (bunk anchors) |
| Modules | Module_Lyra_Quarters | 36x28x4 shell + roof | 1800 + 300 | Lyra's room: 1 door (keypad), window with frost |
| Modules | Module_Lounge | 36x24x4 shell + roof | 1500 + 300 | West lounge link room: 2 openings |
| Modules | Module_Stores | 56x20x4 shell + roof | 1200 + 250 | Washroom / stores strip |
| Modules | Module_Hangar_Hall | 90x70x14 shell + roof | 3500 + 700 | Hangar hall: one blast door opening (S), exit door opening (N), roof trusses visible when cut away |
| Modules | Module_Armory | 30x26x4 shell + roof | 1000 + 200 | Armory side room with locker anchors |
| Modules | Module_Dome_Frame | r 55 dome frame x 22 m high | 3500 | Greenhouse dome as 24 ribs and low-poly glass facets (alpha); 2 gate openings (NE, W); roof is the dome itself, fades above the player inside |
| Modules | Module_Dome_Floor_Ring | 110x110 | 1500 | Dome floor with planter ring cutouts and a central fountain plaza r 12 |
| Modules | Module_Link_Corridor | 12x8x3.5 | 500 | Short link used twice only (gate house to yard, dome to quarters yard); never a main route |
| Ground | Snow_Ground_Tile_16 | 16x16x0.3 | 250 | Flat snow ground tile, 3 variants by vertex colour only |
| Ground | Snow_Ground_Tile_Slope_16 | 16x16x3 | 300 | Slope tile, ramps and berms |
| Ground | Ice_Sheet_Tile_16 | 16x16x0.2 | 200 | Glossy bare-ice tile for the frozen shore and cracks |
| Ground | Ice_Crack_Decal_A | 8x1x0.05 | 60 | Crack lines on ice |
| Ground | Ice_Crack_Decal_B | 12x2x0.05 | 80 | Wide crack branch |
| Ground | Snow_Drift_A | 6x3x1.2 | 150 | Small wind-blown drift |
| Ground | Snow_Drift_B | 10x4x1.8 | 200 | Medium drift |
| Ground | Snow_Drift_C | 14x6x2.5 | 250 | Large drift against walls and vehicles |
| Ground | Snow_Mound_Large | 20x20x4 | 400 | Soft mound for sight-line breakup on open fields |
| Ground | Snow_Pile_Door | 4x3x1.5 | 150 | Snow banked against doors |
| Ground | Ice_Rubble_Cluster | 3x3x0.6 | 200 | Ice chunks scatter |
| Ground | Icicle_Cluster | 0.8x0.8x1.4 | 120 | Hanging/standing icicles |
| Ground | Ice_Stalactite | 1.5x1.5x6 | 150 | Cave and dome ceiling icicle (cave mouth, dome) |
| Cliffs | Ice_Cliff_Wall_Straight_A | 8x4x5.2 | 1200 | Glacier face segment, straight |
| Cliffs | Ice_Cliff_Wall_Straight_B | 8x4x5.2 | 1200 | Variant B (blue veins) |
| Cliffs | Ice_Cliff_Corner_In | 8x8x5.2 | 1200 | Inner corner |
| Cliffs | Ice_Cliff_Corner_Out | 8x8x5.2 | 1200 | Outer corner |
| Cliffs | Ice_Cliff_End | 6x4x5.2 | 1000 | Wall end |
| Cliffs | Ice_Cliff_Low_A | 6x3x1.8 | 500 | Low ice skirt |
| Cliffs | Ice_Spire_Tall | 4x4x18 | 600 | Tall landmark spire |
| Cliffs | Ice_Arch | 14x6x9 | 1000 | Ice arch (cave mouth, shore) |
| Cliffs | Ice_Ramp_8m | 8x8x2.5 | 700 | Ramp, 4-5 abreast |
| Cliffs | Ice_Plateau_8x8 | 8x8x2.5 | 500 | Terrace block |
| Cliffs | Ice_Boulder_A | 3x3x2.5 | 500 | Boulder |
| Cliffs | Ice_Boulder_B | 2x2x1.6 | 400 | Boulder small |
| Cliffs | Crevasse_Ledge_Straight | 8x4x3 | 800 | Crevasse lip with dark pit below (walkable ledge, bridge slot) |
| Cliffs | Ice_Bridge_8m | 8x6x0.6 | 300 | Packed snow bridge over crevasse |
| Vehicles | Frozen_Snowcat | 7x3.2x3 | 1800 | Tracked snowcat with ice crust, 2 states (intact, door open) |
| Vehicles | Frozen_Truck | 9x3x3.5 | 1800 | Hauler truck |
| Vehicles | Frozen_Crawler_Tractor | 12x6x5 | 2400 | Giant overturned landmark tractor (LM3) |
| Vehicles | Frozen_Snowmobile | 2.5x1x1.2 | 400 | Snowmobile |
| Vehicles | Frozen_Cargo_Sled | 5x2x1.5 | 500 | Cargo sled |
| Vehicles | Frozen_Lander_Skiff | 14x8x4 | 2500 | Parked skiff in the hangar |
| Antenna | Antenna_Array_Tall | 6x6x60 | 2500 | Lattice mast with red aviation blink (Glow_Red) and guy wires (LM2) |
| Antenna | Antenna_Dish_Large | 16x16x14 | 2200 | Parabolic dish, tilted, ice on rim |
| Antenna | Antenna_Mast_Small | 2x2x14 | 500 | Small mast |
| Antenna | Radome_Dome | 9x9x7 | 800 | Roof radome |
| Antenna | Cable_Run_Ice | 6x0.4x0.4 | 150 | Cable bundle draped with ice |
| Doors | Door_Sliding_Single | 3x0.4x3 | 200 | Interior door, 3 states (closed, open, stuck half) via separate swap meshes |
| Doors | Door_Sliding_Double | 6x0.4x3.5 | 300 | Wide door |
| Doors | Door_Keycard_Locked | 6x0.4x3.5 | 350 | Door with reader strip; Glow_Cyan blue, Glow_Red red, Glow_Green green variants |
| Doors | Door_Stuck_Half | 6x0.4x3.5 | 350 | Frozen half-open door (cover story) |
| Doors | Door_Blast_Hangar | 24x1x12 | 1200 | Hangar blast door with hazard stripes |
| Doors | Fence_Gate_Main | 14x1x4 | 600 | Perimeter gate, stuck half open |
| Doors | Fence_Section_4m | 4x0.2x2.4 | 120 | Chain-link fence section |
| Doors | Fence_Post_Corner | 0.3x0.3x2.6 | 40 | Fence corner post |
| Doors | Fence_Broken_Section | 4x1x2.4 | 150 | Torn fence section |
| Terminals | Terminal_Console | 1.4x0.9x1.4 | 300 | Interactive terminal, screen is a swappable emissive quad |
| Terminals | Terminal_Server_Rack | 1x1x2.3 | 200 | Server rack, 3 LED strip variants |
| Terminals | Computer_Main_Screen | 5x1.5x3 | 500 | Control room main screen (Rescue team dispatched log) |
| Terminals | Door_Scanner_Panel | 0.6x0.2x1.2 | 120 | Door personnel scanner with glitching screen |
| Terminals | Keycard_Reader | 0.3x0.1x0.5 | 60 | Reader (blue, red, green emissive) |
| Terminals | Keypad_Door_Lock | 0.3x0.1x0.4 | 80 | Four-digit keypad for Lyra's door and the Director office |
| Terminals | Breaker_Panel | 1.2x0.4x2 | 150 | Breaker puzzle panel with 3 switches |
| Terminals | Keycard_Pickup | 0.2x0.3x0.02 | 30 | Keycard item, 3 colour variants |
| Furniture | Bed_Single | 2x1x0.6 | 250 | Bed, made (Lyra's) and unmade variant |
| Furniture | Bunk_Bed | 2x1x1.8 | 350 | Bunk bed |
| Furniture | Desk_Work | 1.8x0.8x0.8 | 200 | Desk |
| Furniture | Chair_Office | 0.5x0.5x0.9 | 120 | Chair |
| Furniture | Lab_Bench_Long | 4x1.2x0.9 | 350 | Lab bench with instruments |
| Furniture | Locker_Row | 4x0.6x2 | 250 | Locker row |
| Furniture | Shelf_Metal | 2.4x0.6x2.2 | 250 | Shelf |
| Furniture | Cryo_Pod | 2.4x1.2x1.4 | 500 | Cryo pod (empty, frosted) |
| Furniture | Specimen_Tank_Small | 1.2x1.2x2 | 350 | Empty specimen tank |
| Furniture | Specimen_Cage_Big | 3x3x2.5 | 450 | Cage, closed and burst variants (E6) |
| Furniture | Sample_Fridge | 1x0.8x1.8 | 150 | Fridge |
| Furniture | Mess_Table | 3x1x0.8 | 150 | Mess table |
| Furniture | Stove_Kitchen | 2x0.8x1 | 150 | Stove |
| Furniture | Photo_Wall | 3x0.1x1.5 | 100 | Wall of photos in the mess hall |
| Furniture | Lyra_Journal | 0.3x0.2x0.05 | 60 | Journal item with glow outline (the Lyra beat) |
| Furniture | Debris_Litter_Papers | 2x2x0.02 | 30 | Paper litter decal |
| Greenhouse | Planter_Frozen_Large | 4x2x1 | 250 | Planter box with dead soil |
| Greenhouse | Plant_Frozen_Tall | 1x1x2.5 | 200 | Frozen tall plant |
| Greenhouse | Plant_Frozen_Low | 1x1x1 | 150 | Frozen low plant |
| Greenhouse | Fountain_Frozen | 6x6x3 | 500 | Fountain plaza centre piece |
| Greenhouse | Grow_Lamp | 1x1x1.2 | 100 | Grow lamp, emissive teal-white variant (Glow_Cyan dim) |
| Props | Supply_Crate_Frosted | 2x2x2 | 250 | Large frosted crate |
| Props | Pallet_Stack | 2x1.2x1.4 | 200 | Pallet with boxes |
| Props | Generator_Unit | 2x1x1.4 | 350 | Generator with exhaust |
| Props | Wind_Turbine_Dead | 3x3x14 | 700 | Stopped turbine (LM8), blades turn slowly when the wind gusts |
| Props | Sentry_Turret_Idle | 1.4x1.4x1.6 | 500 | Turret that never turns (broken system) |
| Props | Parka_Pole | 0.6x0.6x1.8 | 200 | Empty parka on a pole (Mimic decoy lookalike) |
| Props | Weapon_Crate_Rocket | 1x0.6x0.5 | 150 | Rocket launcher crate pickup |
| Props | Steam_Vent | 1x1x1 | 150 | Steam vent with a particle anchor |
| Props | Floodlight_Tall | 1x1x9 | 250 | Yard floodlight pole |
| Props | Lamp_Wall_Flicker | 0.4x0.3x0.3 | 60 | Wall lamp (flicker driver) |
| Props | Light_Ceiling_Fluorescent | 1.2x0.2x0.1 | 30 | Ceiling light strip, stays when roof is cut away |
| Props | Emergency_Light_Red | 0.4x0.4x0.3 | 80 | Red emergency light (Glow_Red) |
| Props | Fuel_Drum_Frosted | 0.8x0.8x1.1 | 300 | Fuel drum |
| Backdrop | Backdrop_Snow_Tile_32 | 32x32x0.3 | 250 | Far snow ground tile |
| Backdrop | Backdrop_Ice_Ridge_A | 40x20x12 | 600 | Far ridge |
| Backdrop | Backdrop_Ice_Ridge_B | 50x24x16 | 700 | Far ridge, taller |
| Backdrop | Backdrop_Glacier_Wall_Segment | 32x8x30 | 800 | Outer glacier wall ring segment |

Total new kit pieces: 113. Reused unchanged from CraterKit: Floodlight_Post, Checkpoint_Workbench, Memory_Shard, Ember_Orb, Supply_Crate, Supply_Barrel, Pebbles_Cluster.

## Known limits
- Heights and distances are greybox targets, not measured. Piece counts are design targets, not checked against the actual OutpostKit export or tri budgets. Room trigger volumes (roof fade) need playtesting for the camera angle at the building edge. The Mimic chase speed and lunge cadence are unverified on device.
