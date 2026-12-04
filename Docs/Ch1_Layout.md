# Ch1 "Wreck" - Level Layout

Pure design; machine-readable twin: `Ch1_Layout.json`, map: `Ch1_Layout.png`. Units metres, Unity axes (x right, z forward/north, y up), start crater at origin. All positions are [x, z].

## Overview
- Main path: **2112 m** along the polyline (26 waypoints), about 6 min of pure running at 6 m/s; with 12 fights, secrets and story beats 20-30 min. Path winds clockwise around a central massif (rock field), 10 turns of 45-81 degrees plus gentle bends; it ends on the rim overlooking the start crater (the crater is the first and last thing the player sees, matching Ch8).
- 7 open areas (60-150+ m across) joined by 100 m wide connector fields (50 m radius capsule round the path; never a corridor). The only narrow place is the final Cliff Gap (3-4 m wide, 30 m long, one dramatic moment).
- 5 side branches (B1-B5), 1 optional loop (L1), 12 encounters (3 to 40 Crawlers), 4 checkpoints, 7 height changes, 9 landmarks.
- Camera shows only ~30x18 m, so guidance is by tall landmarks near the line of travel (smoke columns 60 m, spires, beacon 45 m with red/white pulse), light pools, debris and glowing-flora trails pointing the way, and the radio beacon volume growing along the route. A "vantage" is a high spot where the player sees the next landmark in the upper part of the frame; a short camera nudge (2 s) covers longer reveals.

## Areas (in sequence)
| # | Name | Centre | Size (w x d) | Ground y | Path s range (m) | Nav box centre / half-extents |
|---|---|---|---|---|---|---|
| A1 | Impact Crater | [0, 0] | 170 x 150 (rot 0 deg) | +0 (rim +5) | 0-80 | [0, 0] / [95, 85] |
| A2 | Wing Graveyard Field | [205, -60] | 150 x 90 (rot -15 deg) | +1 | 160-310 | [215, -30] / [95, 85] |
| A3 | Smoking Engine Crater | [335, -215] | 120 x 120 (rot 0 deg) | -6 | 420-540 | [320, -215] / [100, 90] |
| A4 | Alien Forest Edge | [260, -500] | 130 x 150 (rot 20 deg) | +4 | 740-880 | [225, -490] / [105, 105] |
| A5 | Bone Plain | [60, -615] | 160 x 110 (rot 10 deg) | -1 | 1050-1230 | [65, -660] / [110, 115] |
| A6 | Rim Rise | [-240, -380] | 110 x 150 (rot -55 deg) | +7 (rim +14) | 1520-1620 | [-240, -380] / [100, 110] |
| A7 | Rim Overlook | [-200, -55] | 120 x 150 (rot 0 deg) | +14 (rim +14) | 1880-2020 | [-205, -45] / [100, 110] |

Connector fields between areas (broad open ground, rock fields on the flanks, dressed like a thinner version of the neighbours): A1-A2 s 80-160, A2-A3 s 310-420, A3-A4 s 540-740 (long quiet walk), A4-A5 s 880-1050, A5-A6 s 1230-1520 (longest quiet stretch, twin-spire gate), A6-A7 s 1620-1890.

### A1 Impact Crater
- Mood / light: Dusk dust-haze, warm orange emergency flicker from the ship, cold teal sky. Low sun behind the east rim.
- Memorable: The crashed ship still smouldering in a scorched bowl (r 16), debris trail fanning east, rim ridge ringing the crater at r 70-85 (+5 m).
- Light sources: Ship cabin strobes (Glow_Orange/Glow_Red), 2 Floodlight_Post on the ship, 5 Smoke_Column_Base fires, Glow_Cyan beacon pulse from the ship.
- Living world: 6 Critter_Skitter near wreck piles that flee when the player is within 8 m, 1 Critter_Flyer flock (6) circling over the rim, 6 Critter_Floater low in the east dust, sparks on 3 cable piles, dust gust every ~30 s, Alien_Grass swaying on the east slope.
- Boundaries: Rim ridge crest is a rock rim: Cliff_Wall_Straight/Corner ring at r 95-105 broken by the east lip ramp (the only way out); Cliff_Low_B rubble skirts in front. Beyond the ring: Backdrop ground and mesas.
- Flow-field nav bounds: centre [0, 0], half-extents [95, 85]

### A2 Wing Graveyard Field
- Mood / light: Long cold teal shadows, dusk rim light from the west, thin dust, a few fires.
- Memorable: Dozens of torn wings and fins stand upright like tombstones; one wing hangs from a leaning spire (falling debris, roll tutorial).
- Light sources: 4 Floodlight_Post (dying, flickering), Glow_Orange coals in 3 Wreck_Engine halves, Alien_Flower_Glow clusters in the lee of wings.
- Living world: 8 Critter_Skitter between wings, 2 Critter_Flyer flocks (8) circling the spire garden, 10 Critter_Floater, sparks on cut cables, grass sway, creak of loose wing panels.
- Boundaries: North: Cliff_Wall chain 60-70 m off the main line broken by Rock_Spire_Tall clusters (spire garden B2 behind a rubble gap); south: rough rock field (Rock_Small piles, Cliff_Low) then the central massif. East: low talus slope up to Cliff_Wall at the A3 approach.
- Flow-field nav bounds: centre [215, -30], half-extents [95, 85]

### A3 Smoking Engine Crater
- Mood / light: Orange fire glow under grey smoke, low ground fog filling the bowl, the sky dimmer; heavier and warmer than A2.
- Memorable: A secondary impact bowl (-6 m) around a half-buried burning engine with a tall smoke column; the path descends in and climbs out (two elevation changes).
- Light sources: Burning engine Glow_Orange point lights (flicker), 3 Smoke_Column_Base fires, Spore_Vent green accents on the rim, 2 Floodlight_Post askew.
- Living world: 6 Critter_Skitter fleeing the smoke, 1 Critter_Flyer flock (10) circling the smoke column, ember sparks rising, ground fog layer in the bowl, hissing engine audio, 4 Critter_Floater near the vents.
- Boundaries: Bowl walls are Cliff_Wall (steep, 5+ m) all around except the two 24 m ramps; rim rock field beyond; deep smoke hides the far rim; central massif to the west.
- Flow-field nav bounds: centre [320, -215], half-extents [100, 90]

### A4 Alien Forest Edge
- Mood / light: Darker, teal-green bioluminescent glow, drifting spores, cooler fog; the quiet before the bigger fights.
- Memorable: A wall of alien trees on a 4 m terrace; glowing flowers and egg clusters at the tree line; the glade branch glows deeper in.
- Light sources: Alien_Flower_Glow carpets, Glow_Green/Glow_Spore on Hive_Pod_Tall and Spore_Vent, 1 Floodlight_Post (last human light) at the checkpoint, flashlight cone gets stronger here.
- Living world: 10 Critter_Skitter in the undergrowth, 3 Critter_Flyer flocks over the canopy, 25 Critter_Floater drifting, 1 Critter_Grazer far in the forest clearing (> 100 m), grass and canopy swaying, distant calls.
- Boundaries: West and north: dense Alien_Tree wall (3-deep) with Alien_Bush undergrowth; south and east: Cliff_Wall chain above a drop; beyond the trees the forest continues as backdrop (dark tile ground + tree silhouettes).
- Flow-field nav bounds: centre [225, -490], half-extents [105, 105]

### A5 Bone Plain
- Mood / light: Cool violet, widest and emptiest area, soft ground haze, big sky; pause and awe.
- Memorable: The ribcage and spine of a giant beast (scaled Alien_Skeleton_Big x3, ribs 10 m tall) spanning the plain; the skull cavern branch lies to the south.
- Light sources: Glow_Spore on bone joints (dim), Alien_Flower_Glow around the skull, Hive_Pod_Tall glow in the south forest strip, 2 Floodlight_Post at CP2 (no CP here, only dim).
- Living world: 6 Critter_Skitter, 3 Critter_Flyer flocks (12) high over the skeleton, 15 Critter_Floater, 1 Critter_Grazer docile far north-west (> 120 m) walking, wind carrying dust ribbons, deep wind ambience.
- Boundaries: North: low Cliff_Wall and the central massif; south: dense forest strip and Cliff_Wall; west: rock field; east: tree line. All 60+ m from the main line, the plain's open centre has no wall.
- Flow-field nav bounds: centre [65, -660], half-extents [110, 115]

### A6 Rim Rise
- Mood / light: Warm amber dust, wind gusts, the beacon's red and white pulse; slope-lit, long lit ramps; rising tension.
- Memorable: A long switchback ramp (0 to +14 m) up to the crater rim; the Signal_Beacon_Tower stands on the plateau with a red/white pulse seen from the whole climb.
- Light sources: Signal_Beacon_Tower (Glow_Red/Glow_White pulse), 3 Floodlight_Post along the ramp, ember glints in dust, Glow_Orange sunset on the ridge.
- Living world: 6 Critter_Skitter on the lower slope, 2 Critter_Flyer flocks riding the rim updraft, 6 Critter_Floater, wind gusts with dust ribbons, loose pebbles trickling, beacon tower hum.
- Boundaries: Left of the ramp: Cliff_Wall face rising 14 m (the rim); right: steep Cliff_Wall drop and rock fields; plateau lip ringed with Cliff_Low and spires. The ramp itself is 40 m wide (5 Ramp_Rock_8m abreast).
- Flow-field nav bounds: centre [-240, -380], half-extents [100, 110]

### A7 Rim Overlook
- Mood / light: Last light: red-orange low sun rim light across the crater, long shadows, wind-blown dust, the sky darkest purple; the Ch1 finale.
- Memorable: A plateau on the crater rim looking down the 190 m slope to the crashed ship; the cliff gap exit in the north-west corner.
- Light sources: Low sun glow (Directional rim light), 4 Floodlight_Post on the ledge, ship strobes visible far away, swarm silhouette, Ember_Orb glow at the ledge.
- Living world: 4 Critter_Skitter, 2 Critter_Flyer flocks circling the crater below, 6 Critter_Floater, strong wind and dust gusts, distant crawler shrieks growing from the crater.
- Boundaries: East: crater-side slope edge as Cliff_Wall drop (visible as dark crater, no void: crater floor and ship are finished terrain); north and west: Cliff_Wall chain; the cliff gap (3-4 m wide, 30 m long) at the north-west is the dramatic exit.
- Flow-field nav bounds: centre [-205, -45], half-extents [100, 110]

## Main path waypoints
(0,0), (40,-10), (95,-35), (150,-20), (205,-75), (265,-60), (320,-130), (310,-215), (360,-290), (345,-380), (290,-440), (225,-520), (250,-600), (170,-640), (90,-600), (20,-650), (-60,-600), (-130,-560), (-190,-480), (-250,-390), (-300,-320), (-260,-250), (-200,-160), (-190,-60), (-240,20), (-300,60)

Turns at waypoints (deg, + = left): -10, 40, -60, 59, -66, -45, 40, -43, -33, 3, 56, -81, -53, 62, -68, 2, -23, -3, 2, -65, -4, 28, 38, 24.

## Height changes (all walked, none are cliffs)
| ID | Where | Position | What |
|---|---|---|---|
| H1 | Crater lip ramp (A1) | [79.8, -28.1] | ramp up +5 then down to 0 over 60 m, 3 Ramp_Rock_8m abreast (24 m wide) (path s 55-115) |
| H2 | Bowl descent (A3) | [316.2, -162.5] | ramp down 0 to -6 over 40 m, 3 abreast; vantage on the rim reveals the smoke bowl (s 410-450) |
| H3 | Bowl climb (A3) | [350.0, -275.0] | ramp up -6 to 0 over 40 m, 3 abreast (s 515-560) |
| H4 | Forest terrace (A4) | [255.7, -482.2] | step 0 to +4 via 2 ramps + Plateau_Rock_8x8 row; vantage over the plain beyond (s 780-830) |
| H5 | Rim rise (A6) | [-244.1, -398.8] | switchback ramp 0 to +14 over 150 m, 5 Ramp_Rock_8m abreast (40 m); beacon on top (s 1490-1690) |
| H6 | Overlook plateau (A7) | [-192.2, -56.5] | plateau at +14 with a drop edge to the crater; vantage reveals the ship and the swarm (s 1880-2010) |
| H4b | Terrace descent (A4/A5) | [194.2, -627.9] | ramp down +4 to -1 over 50 m, 3 abreast (s 960-1010) |

Ground y along the path: s0:0, s55:0, s85:5, s115:0, s410:1, s450:-6, s515:-6, s560:0, s780:1, s830:4, s960:4, s1010:-1, s1490:-1, s1690:14, s2010:14, s2112:8. Vantage points: crater lip (H1) reveals the wing field fires, bowl rim (H2) reveals the smoke bowl, terrace top (H4) reveals the Bone Plain, rise top (H5) reveals the beacon plateau, overlook (H6) reveals the crater and ship.

## Encounters (all Crawlers)
| ID | Name | Area | Trigger (s, pos, r) | Count | Spawns (kind pos xN) | Pacing |
|---|---|---|---|---|---|---|
| E1 | Slope Welcome | A1 | s70 [66.2, -21.9] r14 | 3 | burrow [78.4, -38.5] x1; burrow [89.5, -23.7] x1; burrow [89.9, -32.7] x1 | shoot tutorial: 3 slow crawlers climb the lip; quiet after (walk the crest). |
| E2 | Under the Wing | A2 | s165 [154.5, -24.5] r16 | 5 | wreck [154.5, -44.3] x2; wreck [177.1, -30.1] x2; burrow [175.7, -45.7] x1 | roll tutorial: debris drops from the hanging wing at s 150, crawlers then pour from under wreckage. |
| E3 | Overheat | A2 | s215 [189.8, -59.8] r18 | 8 | wreck [187.0, -88.1] x3; wreck [216.7, -49.9] x3; burrow [214.6, -84.6] x2 | overheat tutorial: 8 crawlers in 2 waves (5+3, 6 s apart) so the heat bar fills; quiet after, then CP-ward walk and the spire garden. |
| E4 | Into the Bowl | A3 | s440 [313.8, -182.3] r18 | 12 | burrow [293.4, -202.1] x3; burrow [329.1, -206.3] x3; burrow [299.9, -214.9] x3; burrow [319.8, -217.3] x3 | descending the ramp into fog: 12 crawlers burst from the bowl floor in 2 waves (6+6). |
| E5 | Engine Flank | A3 | s525 [338.9, -258.4] r18 | 10 | wreck [340.6, -235.6] x5; burrow [324.5, -280.0] x5 | as the player climbs out, 5 crawlers come from under the engine behind and 5 from the side; CP1 right after. |
| E6 | Tree Line | A4 | s745 [284.1, -447.2] r20 | 16 | forest_edge [248.2, -443.8] x6; forest_edge [291.0, -486.3] x6; burrow [275.3, -458.1] x4 | 2 waves (10+6) from the tree line while crossing the terrace ramp. |
| E7 | The Terrace | A4 | s815 [240.0, -501.6] r20 | 20 | forest_edge [199.7, -497.2] x5; forest_edge [252.5, -540.1] x5; forest_edge [217.3, -529.5] x5; burrow [233.7, -509.3] x5 | on the +4 m terrace: 20 crawlers (12+8), kite space on both sides. |
| E8 | Under the Ribs | A5 | s1070 [118.1, -614.1] r20 | 20 | wreck [100.2, -605.1] x6; burrow [119.0, -585.4] x7; burrow [95.8, -632.0] x7 | 20 crawlers from under the rib cage and burrows, open plain to kite; vantage was the skeleton silhouette. |
| E9 | The Big Plain | A5 | s1150 [50.5, -628.2] r22 | 24 | burrow [14.7, -619.4] x6; burrow [47.2, -665.0] x6; burrow [12.1, -643.3] x6; burrow [24.9, -661.2] x6 | largest open fight (24 in 2 waves 10+14), full 150 m kiting; CP2 after the walk out. |
| E10 | Foot of the Rise | A6 | s1480 [-199.7, -465.4] r18 | 16 | burrow [-192.0, -441.0] x6; burrow [-225.3, -463.2] x6; rim_drop [-216.4, -440.4] x4 | short sharp 16 after the long quiet connector walk; breather on the ramp base. |
| E11 | Down the Slope | A6 | s1595 [-264.2, -370.1] r22 | 28 | rim_drop [-269.3, -332.0] x10; rim_drop [-298.6, -352.9] x10; burrow [-271.2, -360.4] x8 | on the long ramp: 28 crawlers (14+14) flow down toward the player; beacon tower is the goal. |
| E12 | The Swarm Runs | A7 | s1960 [-197.5, -48.1] r20 | 40 | rim_drop [-150, -70] x14; rim_drop [-145, -30] x13; rim_drop [-146, -100] x13 | after the ship cutscene: 40 crawlers pour up the crater slope behind the player (20+20); the player runs 150 m to the cliff gap. |

Crawler count ramp: 3, 5, 8, 12, 10, 16, 20, 20, 24, 16, 28, 40 (total 202). Spawn kinds: burrow (ground eruption), wreck (from under wreckage), forest_edge (tree line), rim_drop (down a slope from above). Waves inside one encounter come 6 s apart. Trigger fires once when the player enters the radius; enemies only wake inside the area nav box.

## Pacing and story beats
| ID | s | Position | Beat |
|---|---|---|---|
| SB1 | 0 | [0, 0] | Wake in the crater; tutorial prompt: move. Suit HUD runs damage warnings in order: HULL, COMMS, NAV, BIO-MONITOR OFFLINE (crash damage), then clears (shown once, one of many). |
| SB2 | 3 | [-4, 6] | Jammed cockpit: interact prompt, 'cockpit's jammed - got out through the cargo hatch'. |
| SB3 | 22 | [14, -14] | Kai's reactor log at the leaking reactor: 'Reactor's cracked. Anything out here will be drawn to the core.' |
| SB4 | 38 | [34.4, -18.9] | Emergency_Crate: opens, Plasma Blaster; tutorial: aim and shoot, then radio picks up the looping beacon (volume grows along the route). |
| SB5 | 100 | [82, 18] | The silhouette on the rim: a woman turns, a dust gust, gone (camera nudge 2 s). After E1. |
| SB6 | 150 | [141.6, -22.3] | Roll tutorial: spar and debris fall from the hanging wing; prompt 'roll'. |
| SB7 | 330 | [284.6, -84.9] | Quiet stretch (330-420): walk, leading smoke column, skitters flee, Kai's reactions. |
| SB8 | 545 | [350.0, -275.0] | CP1: first workbench use (Scrap upgrade). |
| SB9 | 900 | [243.3, -578.5] | Quiet forest edge walk: spores, grazer silhouette far; beacon signal louder. |
| SB10 | 1240 | [-28.8, -628.9] | CP2 after the big plain. |
| SB11 | 1700 | [-278.5, -282.3] | Plateau reached: beacon tower lights (Kai tries the radio: static). Quiet beat, vantage to the east. |
| SB12 | 1955 | [-190, -60] | Overlook cutscene: radio spike, a crawler mass swallows the crashed ship in the crater below (Kai blames the core); then E12 and the run to the cliff gap (exit s 2112). |

Rhythm: explore (s0-70) - fight E1 - story (silhouette) - walk - tutorial fights E2/E3 - quiet - bowl fights E4/E5 - CP1 - long quiet walk - forest fights E6/E7 - quiet - plain fights E8/E9 - CP2 - longest quiet walk - E10/E11 climb - beacon quiet - CP3 - overlook cutscene - E12 run - exit.

## Checkpoints (workbenches: refill HP, save, respawn)
| ID | Position | Path s | Area |
|---|---|---|---|
| CP0 | [-14, 12] | 0 | A1 |
| CP1 | [365.0, -283.0] | 560 | A3 |
| CP2 | [-29.3, -629.8] | 1240 | A5 |
| CP3 | [-206.5, -144.7] | 1860 | A7 |

CP0 sits beside the ship, safe at start. Place each Checkpoint_Workbench 8 m beside the path with a Floodlight_Post.

## Side branches, loop and secrets
| ID | Name | Branch start s | Polyline | Reward |
|---|---|---|---|---|
| B1 | Severed Tail Section | 60 | [[57.1, -17.8], [74, 22], [66, 60]] | Black_Box (story log, Ember hint) + 1 Scrap cache: Short climb over the rim to the tail; ship's black box. |
| B2 | Spire Garden | 285 | [[252.1, -63.2], [262, -20], [250, 25], [285, 48]] | Memory_Shard 1 (Lyra) + Ember_Orb: Winding spire garden north of the wing field; shard glows between spires. |
| B3 | Arch Hollow | 445 | [[313.3, -187.3], [270, -185], [245, -215]] | Ember_Orb + 2 Scrap caches: Rock_Arch alcove west of the bowl, behind a burning wreck. |
| B4 | Glow Glade | 800 | [[249.4, -489.9], [215, -460], [190, -440], [160, -430]] | Memory_Shard 2 (Lyra) + Ember_Orb optional: Bioluminescent glade; guarded by 6 hidden crawlers (secret guard, not counted in main encounters). |
| B5 | Skull Cavern | 1150 | [[50.5, -628.2], [40, -700], [70, -745]] | Ember_Orb + 3 Scrap caches: Under the giant skull: bone cave with a hidden stash. |
| L1 | Ridge Loop (optional) | 1330 to 1657 | [[-101.8, -576.1], [-170, -620], [-270, -590], [-340, -500], [-340, -410], [-299.8, -319.7]] | 2 Ember_Orb + 1 Scrap cache + Fallen Beacon vista: Optional detour around the outer ridge rejoining the main line at the foot of the plateau. |

Secret objects: black box x1, Lyra memory shards x2 (B2, B4), Ember orbs x8, Scrap caches x10. Full positions in the JSON `secrets`.

## Landmarks
- LM1 Crashed ship [0, 0] (A1): Smoke column + cabin strobes, seen from the whole crater
- LM2 Leaning Wing Spire [150, -20] (A2): Tallest wing/spire with hanging wing; first leading light east
- LM3 Engine smoke column [345, -195] (A3): 60 m column + orange glow visible from A2 east
- LM4 Glowing great tree [235, -545] (A4): Bioluminescent tree silhouette on the terrace
- LM5 Giant beast skeleton [60, -615] (A5): Ribs 10 m tall, readable from the forest exit
- LM6 Twin Spires gate [-130, -560] (A5): Two Rock_Spire_Tall framing the way west
- LM7 Signal_Beacon_Tower [-285, -300] (A6): Red/white pulse on the rim plateau; the goal of the climb
- LM8 Overlook ledge floodlights [-190, -60] (A7): Lit ledge above the crater
- LM9 Cliff Gap exit [-270, 40] (A7): 3-4 m wide, 30 m long rock gap; one short dramatic moment, then level end

## Dressing plan (counts of kit pieces per area; dense target >= 1 prop per 25 m2 of playable ground)

| Piece | A1 | A2 | A3 | A4 | A5 | A6 | A7 | Total |
|---|---|---|---|---|---|---|---|---|
| Alien_Bush_A | - | 10 | - | 40 | 16 | - | - | 66 |
| Alien_Bush_B | - | - | - | 40 | - | 10 | - | 50 |
| Alien_Flower_Glow | - | 16 | - | 50 | 24 | - | - | 90 |
| Alien_Grass_A | 30 | 40 | 14 | 60 | 60 | 30 | 20 | 254 |
| Alien_Grass_B | - | 24 | - | 40 | 40 | - | - | 104 |
| Alien_Grass_C | 20 | 24 | - | 40 | 40 | 20 | 16 | 160 |
| Alien_Grass_Patch_Large | - | 10 | - | 16 | 14 | - | - | 40 |
| Alien_Skeleton_Big | - | - | - | - | 5 | - | - | 5 |
| Alien_Tree_A | - | - | - | 30 | 10 | - | - | 40 |
| Alien_Tree_B | - | - | - | 30 | 10 | - | - | 40 |
| Alien_Tree_C | - | - | - | 30 | - | - | - | 30 |
| Black_Box | 1 | - | - | - | - | - | - | 1 |
| Bones_Small | 4 | 6 | 4 | 6 | 50 | 4 | 3 | 77 |
| Checkpoint_Workbench | 1 | - | - | - | - | - | 1 | 2 |
| Cliff_Low_A | - | 14 | 10 | 16 | 14 | 18 | 16 | 88 |
| Cliff_Low_B | 14 | - | - | - | 10 | 14 | 12 | 50 |
| Cliff_Wall_Corner_In | 6 | 4 | 8 | 4 | 4 | 8 | 8 | 42 |
| Cliff_Wall_Corner_Out | 6 | 6 | 6 | 4 | 4 | 8 | 8 | 42 |
| Cliff_Wall_End | - | 4 | 4 | - | - | 4 | 6 | 18 |
| Cliff_Wall_Straight_A | 22 | 24 | 26 | 18 | 18 | 30 | 34 | 172 |
| Cliff_Wall_Straight_B | 22 | 24 | 26 | 18 | 18 | 30 | 34 | 172 |
| Dead_Shrub_A | 14 | 18 | 8 | - | 24 | 20 | 14 | 98 |
| Dead_Shrub_B | 14 | 18 | 8 | 8 | 24 | 20 | 14 | 106 |
| Debris_Scrap_A | 30 | 40 | 30 | - | - | 20 | 16 | 136 |
| Debris_Scrap_B | 30 | 40 | 30 | - | - | 20 | 16 | 136 |
| Ember_Orb | - | 1 | 1 | - | 1 | 2 | - | 5 |
| Emergency_Crate | 1 | - | - | - | - | - | - | 1 |
| Floodlight_Post | 4 | 4 | 2 | 1 | 2 | 4 | 4 | 21 |
| Ground_Patch_A | 10 | 10 | 10 | - | 12 | 10 | 8 | 60 |
| Ground_Patch_B | 8 | - | 10 | - | - | 10 | - | 28 |
| Ground_Patch_C | - | 10 | 6 | - | 12 | - | 8 | 36 |
| Hive_Egg_Cluster | - | - | - | 8 | 6 | - | - | 14 |
| Hive_Pod_Tall | - | - | - | 4 | 4 | - | - | 8 |
| Hive_Tendrils | - | - | 2 | 6 | 4 | - | - | 12 |
| Memory_Shard | - | 1 | - | 1 | - | - | - | 2 |
| Pebbles_Cluster | 40 | 40 | 30 | 20 | 50 | 40 | 30 | 250 |
| Plateau_Rock_8x8 | - | - | 4 | 6 | - | 10 | 8 | 28 |
| Ramp_Rock_8m | 3 | 2 | 8 | 4 | - | 14 | 3 | 34 |
| Rock_Arch | - | - | 1 | 1 | 2 | 1 | 1 | 6 |
| Rock_Small_A | 40 | 50 | 40 | 30 | 40 | 50 | 40 | 290 |
| Rock_Small_B | 30 | 40 | 36 | 24 | 40 | 40 | 36 | 246 |
| Rock_Small_C | 22 | 24 | 20 | - | 24 | 24 | 20 | 134 |
| Rock_Spire_Tall | 3 | 9 | 4 | 3 | 4 | 8 | 8 | 39 |
| Signal_Beacon_Tower | - | - | - | - | - | 1 | - | 1 |
| Smoke_Column_Base | 5 | 3 | 6 | - | - | - | - | 14 |
| Smoke_Puff_A | 14 | - | 20 | - | - | 6 | 6 | 46 |
| Smoke_Puff_B | 14 | 16 | 20 | - | - | - | - | 50 |
| Smoke_Puff_C | - | 10 | 16 | 6 | 4 | - | - | 36 |
| Spore_Vent | - | - | 4 | 6 | 4 | 2 | - | 16 |
| Supply_Barrel | 5 | 4 | 8 | - | - | 4 | - | 21 |
| Supply_Crate | 6 | 4 | - | - | 2 | 4 | 2 | 18 |
| Wreck_Cable_Pile | 10 | 8 | 8 | - | - | 6 | - | 32 |
| Wreck_Cargo_Container | 4 | 5 | 3 | - | - | - | - | 12 |
| Wreck_Engine | 1 | 3 | 3 | - | - | - | - | 7 |
| Wreck_Fuselage_Chunk | 8 | 7 | 6 | - | - | - | - | 21 |
| Wreck_Panel_A | 18 | 20 | 16 | - | - | 10 | 6 | 70 |
| Wreck_Panel_B | 18 | 20 | 14 | 4 | 4 | 10 | - | 70 |
| Wreck_Seat | 4 | 3 | - | - | - | - | 2 | 9 |
| Wreck_Wing | 3 | 16 | - | - | - | - | - | 19 |
| **All pieces** | 485 | 632 | 472 | 574 | 600 | 512 | 400 | 3675 |

Pieces that only live in secrets (Black_Box, Memory_Shard, Ember_Orb, scrap caches as Supply_Crate) are counted in the table or the JSON secrets list. Checkpoint_Workbench 0 in tables means placed from `checkpoints`, 1 where listed in the area. Scale Alien_Skeleton_Big x2.5 for the giant beast. Branch interiors get 1.5x the density of their area.

## Boundaries and backdrop
- Playable region = union of area outlines + 50 m capsule round the main path + branch capsules (r 22-24 m). Invisible colliders on that edge; visible blockers (cliff walls, tree wall, rock-field piles, drops) sit within 8 m of the collider so nothing feels like an invisible wall. The camera sees 15 m beyond the player, so finished terrain continues >= 60 m past every collider.
- Inside the loop: the Central Massif (centre [80, -330], r 140 m): rough rock field, mesas, cliffs; impassable, soft inner boundary.
- Outside: Backdrop_Ground_Tile_32 grid on every tile within 130 m of the playable region (about 911 tiles, load per zone), then a far ground plane; 33 Backdrop_Mesa_A/B placed 140+ m out (JSON `backdrop.mesas`); Backdrop_Cliff_Ring_Segment ring ellipse centre [30, -295], radii [650, 620] m, about 249 segments, double layer, always >= 200 m from the path.
- Fog: colour #3a2f4d, start 40 m, end 190 m, far plane 260 m; low ground fog in the A3 bowl and the A4 hollows; skybox dark purple/teal dusk, low dim sun (east in A1, red-orange west by A7). No black void anywhere the camera can reach.

## Flow-field areas (grid must cover the whole nav box; 2 m cells suggested)
| Area | Centre | Half-extents | Grid cells (2 m) |
|---|---|---|---|
| A1 | [0, 0] | [95, 85] | 95x85 (8075) |
| A2 | [215, -30] | [95, 85] | 95x85 (8075) |
| A3 | [320, -215] | [100, 90] | 100x90 (9000) |
| A4 | [225, -490] | [105, 105] | 105x105 (11025) |
| A5 | [65, -660] | [110, 115] | 110x115 (12650) |
| A6 | [-240, -380] | [100, 110] | 100x110 (11000) |
| A7 | [-205, -45] | [100, 110] | 100x110 (11000) |

One grid is loaded at a time (switch when the player crosses into the next area box; boxes of neighbours overlap only in connector fields, which have no encounters). Branch pockets lie inside their parent nav box except B1 (inside A1), B2 (A2), B3 (A3), B4 (A4), B5 (A5): all covered. The loop L1 has no encounters (enemies leash).

## Known limits
- Crawler speed vs the 150 m final run is unverified; tune E12 spawn distance. Heights are targets for the greybox, not measured. Piece counts are design targets, not checked against tri budgets or the actual CraterKit export.
