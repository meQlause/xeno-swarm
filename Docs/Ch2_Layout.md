# Ch2 "Whispering Canyon" - Level Layout

Pure design; machine-readable twin: `Ch2_Layout.json`, map: `Ch2_Layout.png`. Units metres, Unity axes (x right, z forward/north, y up), chapter start at the origin of its own scene. All positions are [x, z].

## Overview
- Main path: **2135 m** along the polyline (27 waypoints), about 6 min of pure running at 6 m/s; with 13 encounters, a boss, secrets, two puzzles and story beats 22-32 min. The path is a serpentine: it descends into the canyon, swings west around a mesa block, east across the burrower flats, climbs to a chasm, crosses a bridge and ends in a rock bowl; 4 turns of 45-80 degrees plus gentle bends, never straight or parallel.
- 8 open areas (60-150+ m across) joined by 100 m wide connector fields (50 m radius capsule round the path; never a corridor). Narrow places: the Ch1 gap tail at the very start (3-4 m wide, 35 m long) and the powered bridge (10 m wide, 36 m long): each is one short dramatic moment.
- 4 side branches (B1-B4, plus the required cave R1), 1 optional loop (L1), 13 encounters (8 to 28 enemies, Crawler/Spitter/Burrower) plus the boss, 4 checkpoints, 7 height changes, 9 landmarks.
- Lighting profile: rose-violet twilight in a wind-carved canyon with ochre dust haze, last sun on the wall tops, cyan machine accents (power, drones); the sound of the canyon is a whisper in the pipes of the rock (Whispering Canyon).
- Guidance: tall landmarks near the line of travel (wind pillars 30 m, carrier strobes, cave mouth glints, twin bridge towers, a 50 m cyan Pylon beam), light pools, footprints and the whisper's volume; vantages: see Height changes.
- Spitters stand on wall ledges (+5-6 m): the player kites using pillars as cover. Burrowers show sand puffs 1.5 s before they erupt (tell), then dive back after 4 s.
- Hidden-twist notes: the drone log and the footprints are told as straightforward story; the footprints are Lyra's real prints (Ch2 clue: the real Lyra crossing paths), covered as 'a hive trail'; no line says Kai is dead; the beacon is only ever 'the signal'.

## Areas (in sequence)
| # | Name | Centre | Size (w x d) | Ground y | Path s range (m) | Nav box centre / half-extents |
|---|---|---|---|---|---|---|
| A1 | Gap Mouth Plaza | [-10.8, 53.2] | 150 x 130 (rot 0 deg) | +0 (rim +6) | 0-130 | [-12, 56] / [90, 75] |
| A2 | Wind Pillar Floor | [-164.3, 158.7] | 150 x 130 (rot -20 deg) | -5 (rim +3) | 200-330 | [-171, 157] / [95, 80] |
| A3 | Drone Boneyard | [-174.7, 387.7] | 150 x 120 (rot 20 deg) | +3 (rim +7) | 460-580 | [-147, 377] / [115, 85] |
| A4 | Burrower Flats | [126.0, 447.7] | 140 x 130 (rot 0 deg) | +0 (rim +4) | 760-900 | [130, 444] / [85, 80] |
| A5 | Chasm Rim | [116.9, 703.2] | 160 x 100 (rot 0 deg) | +6 (rim +10) | 1130-1280 | [120, 673] / [95, 95] |
| A6 | Far Rim Flats | [13.2, 840.3] | 170 x 120 (rot 0 deg) | +6 (rim +11) | 1340-1480 | [-2, 930] / [115, 165] |
| A7 | Dead-End Amphitheatre | [129.6, 1169.1] | 140 x 130 (rot 0 deg) | -3 (rim +8) | 1810-1930 | [130, 1171] / [85, 80] |
| A8 | Brood Titan Arena | [134.0, 1328.1] | 130 x 120 (rot 0 deg) | -6 (rim +8) | 1980-2090 | [132, 1328] / [80, 75] |

Connector fields (broad open ground, rock fields on the flanks, dressed like a thinner version of the neighbours): A1-A2 s 130-200, A2-A3 s 330-460, A3-A4 s 580-760, A4-A5 s 900-1130, A5-A6 s 1280-1340, A6-A7 s 1480-1810, A7-A8 s 1930-1980

### A1 Gap Mouth Plaza
- Mood / light: Rose-violet twilight, the last sun streaking down the canyon from the west, ochre dust haze, cold teal shadows; the wind starts to whisper.
- Memorable: The tail of the Ch1 cliff gap (3-4 m wide, 30 m long, the only tight moment of the level start) opens into a wide plaza of fallen slabs and wind-carved rock bowls; the canyon's first tall layered wall rises on the east.
- Light sources: Low sun glow through the gap (directional rim light), 2 Floodlight_Post stuck in the sand (one flickering), Glow_Cyan blinking of a dead drone beacon, Spore_Vent glints on the walls.
- Living world: 4 Critter_Skitter between slabs, 1 Critter_Flyer flock (6) riding the canyon updraft, 6 Critter_Floater in the dust, grit blowing in ribbons, Scrap_Windchime ringing in gusts, dust gust every ~25 s.
- Boundaries: West: Canyon_Wall chain 60 m off the line (the gap wall); east: tall layered Canyon_Wall 24 m with talus; south: the gap itself (closed behind the player by a rockfall); north: broken rock field with Canyon_Pillar_Short. Beyond: backdrop canyon floor and mesas.
- Flow-field nav bounds: centre [-12, 56], half-extents [90, 75]

### A2 Wind Pillar Floor
- Mood / light: Cold violet shadows in a sunken floor, ochre dust streaming through, the sun only on the high walls; the whisper rises: wind in a thousand pipes.
- Memorable: A forest of wind-swept rock pillars (6-14 m) on a sunken sandy floor; Spitters stand on stone ledges high up the walls (+6 m) and shell the floor while the player kites between pillars.
- Light sources: Sun-struck wall tops (warm rim), 3 Glow_Cyan drone beacons blinking in pillar shadows, 2 Floodlight_Post at the descent, Glow_Spore dust motes.
- Living world: 6 Critter_Skitter between pillars, 2 Critter_Flyer flocks (8) circling the tallest pillar, 10 Critter_Floater, dust devils crossing the floor, Scrap_Windchime strings singing, pebbles trickling off the walls.
- Boundaries: North-west: Canyon_Wall 28 m with ledge shelves 55-70 m off the line; south-east: the stepped wall and the first mesa block; east: talus up to the next shelf (A3 approach). Pillar clusters thin the gaps so no wall is ever a straight line.
- Flow-field nav bounds: centre [-171, 157], half-extents [95, 80]

### A3 Drone Boneyard
- Mood / light: Rust-orange under violet dust, sickly cyan blinks from dead machines, wind groans in the hulls; eerie and sad, a graveyard of Lyra's research.
- Memorable: A raised shelf (+3 m) where a whole fleet of Lyra's research drones crashed in a canyon storm; the huge Drone_Wreck_B carrier lies cracked open, still holding Power Cell 1 and a log terminal.
- Light sources: Red/cyan strobes on the carrier (Glow_Red, Glow_Cyan), 3 Floodlight_Post dying, sparks from Wreck_Cable_Pile, Glow_Orange coals in a drone engine, faint Glow_Cyan from the Power_Cell.
- Living world: 6 Critter_Skitter nosing the wrecks (they flee), 1 Critter_Flyer flock (10), 8 Critter_Floater, sparks on cut cables, creaking hull plates, a rotor spinning idly in the wind.
- Boundaries: West and north: stepped Canyon_Wall with Spitter ledges at +6 m; south: ramp edges and a Cliff_Low skirt dropping back to the floor; east: Canyon_Mesa_Block rock field then the next wall. The shelf is reached by two 24 m ramps.
- Flow-field nav bounds: centre [-147, 377], half-extents [115, 85]

### A4 Burrower Flats
- Mood / light: Flat copper dusk, long cold shadows, thin swirling dust over pocked sand; quiet that feels watched; the whisper becomes a low hum from the ground.
- Memorable: A wide pocked plain where the ground itself ambushes: Burrow_Mound craters ring a shallow bowl; the Hollow Wind Cave (Cave_Mouth_Rock, 14 m wide mouth) opens in the south wall with Power Cell 2 inside.
- Light sources: Glow_Spore dust shimmer at the burrow mounds, 1 Floodlight_Post (last light before the climb, CP), Glow_Green glints from the cave back, red work-light on a wrecked drone.
- Living world: 8 Critter_Skitter that dive into holes when the player nears, 1 Critter_Flyer flock (8), 12 Critter_Floater, sand puffs from sleeping Burrowers (a tell), wind-chime whisper from the cave mouth.
- Boundaries: South: wall with the cave mouth and fallen slabs; north: stepped wall and Canyon_Pillar clusters; east and west: rough rock fields and Cliff_Low, then the climb ramp to the chasm plateau. All 60+ m from the main line.
- Flow-field nav bounds: centre [130, 444], half-extents [85, 80]

### A5 Chasm Rim
- Mood / light: Wind at full strength, amber-violet last light, dust streaming over the edge; the chasm breathes cold mist; tension and scale.
- Memorable: The south rim of a 34 m wide, 60 m deep chasm: the broken bridge stands as two cyan-lit anchor towers with torn cables over the gap; the Power_Pylon (socket for 2 cells) stands 15 m from the edge.
- Light sources: Power_Pylon (dark until powered, then Glow_Cyan beam 50 m up), 2 Bridge_Anchor_Tower lamps, 3 Floodlight_Post along the rim, mist glow from the depths, sparking cable ends of the broken bridge.
- Living world: 4 Critter_Skitter on the rim (flee), 2 Critter_Flyer flocks (12) soaring along the chasm, 6 Critter_Floater lifted by the updraft, mist plumes, loose stones falling into the depths, deep wind roar.
- Boundaries: South and west: layered Canyon_Wall and mesas; east: Chasm_Edge to the east-running gorge; north: the chasm itself with a finished floor (Chasm_Floor_Tile, mist) and the far rim 34 m away. No void: the chasm bottom is lit terrain under mist.
- Flow-field nav bounds: centre [120, 673], half-extents [95, 95]

### A6 Far Rim Flats
- Mood / light: Deep blue shade under red-gold wall tops, wind lighter, a strange hush after the bridge; Lyra's footprints give the quiet a purpose.
- Memorable: The north rim flats after the bridge: a wide dusty plateau where fresh boot prints begin at the bridge end and wind east through rock gardens; the Whisper Arch (Rock_Arch with wind chimes) sings the loudest here.
- Light sources: Bridge_Anchor_Tower lamps behind, Glow_Cyan from Lyra's dropped flare stub, 3 Floodlight_Post on the old survey line, sun-struck wall tops, 2 Spore_Vent glints.
- Living world: 6 Critter_Skitter, 2 Critter_Flyer flocks (8) gliding along the gorge, 10 Critter_Floater, dust ribbons erasing and revealing footprints, windchime whispers, distant Titan bellow far east (once).
- Boundaries: North and east: Canyon_Wall with Spitter ledges 55-75 m off the line; west: Chasm_Edge and a mesa shoulder; south: the chasm. The plateau narrows only gradually toward A7, always 60+ m wide.
- Flow-field nav bounds: centre [-2, 930], half-extents [115, 165]

### A7 Dead-End Amphitheatre
- Mood / light: Dim blood-orange glow trapped in a bowl of rock, shadows pooled, wind muffled; the whisper turns into a heartbeat-like thump from the north wall.
- Memorable: A horseshoe amphitheatre ringed by ledges: the footprints walk straight to a sheer blocking wall (Titan_Breach_Wall) and stop. Behind the wall the nest glows through the cracks.
- Light sources: Glow_Orange seams in the Titan_Breach_Wall (cracks pulsing), 2 Hive_Egg_Cluster glows, 4 Floodlight_Post marking the old survey end, Glow_Green drips, lights flicker when the heartbeat thumps.
- Living world: Wind stops (silence is the tell), 3 Critter_Skitter flee north, 1 Critter_Flyer flock (6) leaves the amphitheatre as the player enters, 6 Critter_Floater, dust trembling with each thump, small stones dancing.
- Boundaries: A closed horseshoe of Canyon_Wall (28 m) with 6 Spitter ledges around the rim, entered through the wide south mouth (60 m); the north wall is Titan_Breach_Wall (intact). The bowl is 110 m across so the ambush can be kited.
- Flow-field nav bounds: centre [130, 1171], half-extents [85, 80]

### A8 Brood Titan Arena
- Mood / light: Red-orange hive glow under torn rock, dust haze lit from below, heavy and loud; the whisper becomes a roar.
- Memorable: The Titan's nest bowl (see BOSS ARENA): a 100 m wide oval with a hive-flesh floor in the centre, broken breach wall to the south, wrecked drone hulls and rock pillars for cover, an exit ramp climbing north-east.
- Light sources: Glow_Orange/Glow_Green hive seams, 6 Hive_Egg_Cluster pulsing, Hive_Pod_Tall glow, Glow_Weak on the Titan's weak spots, 4 Floodlight_Post on the pillar tops (cover markers), ember glints.
- Living world: Crawlers spill from burrows, small Critter_Skitter flee at the start, Critter_Flyer flock above the rim panics, dust and egg-sac spores drift, nest breathing audio.
- Boundaries: Closed oval of Canyon_Wall 18-28 m high all round except the breach (south) and the exit ramp (north-east, locked until the Titan dies); rim shelves above with finished rock; nothing but terrain beyond.
- Flow-field nav bounds: centre [132, 1328], half-extents [80, 75]

## Main path waypoints
(0,0), (5,45), (-30,110), (-90,160), (-170,175), (-225,235), (-210,320), (-150,385), (-70,400), (10,445), (95,430), (165,470), (240,540), (230,630), (160,690), (80,705), (40,735), (40,800), (0,860), (-70,900), (-60,990), (10,1050), (90,1090), (130,1170), (110,1250), (140,1330), (185,1415)

Turns at waypoints (deg, + = left): 35, 22, 29, -37, -53, -33, -37, 19, -39, 40, 13, 53, 43, 30, -26, -53, 34, 27, -67, -43, -14, 37, 41, -35, -7.

## Height changes (all walked, none are cliffs)
| ID | Where | Position | What |
|---|---|---|---|
| H1 | Canyon descent (A1/A2) | [-61.4, 136.2] | ramp down 0 to -5 over 60 m, 3 Ramp_Rock_8m abreast (24 m); vantage on the lip reveals the pillar floor and the first Spitter ledges (path s 130-200) |
| H2 | Shelf climb (A2/A3) | [-213.7, 299.0] | ramp up -5 to +3 over 90 m (two switchbacks), 3 abreast; vantage reveals the Drone Boneyard strobes (path s 380-470) |
| H3 | Shelf descent (A3/A4) | [-66.7, 401.9] | ramp down +3 to 0 over 60 m, 3 abreast; vantage over the Burrower Flats (sand puffs are visible from here) (path s 590-650) |
| H4 | Chasm climb (A4/A5) | [238.2, 538.3] | ramp up 0 to +6 over 70 m, 4 abreast (32 m); vantage at the top reveals the chasm, the broken bridge and the cyan Pylon beacon (path s 940-1010) |
| H5 | Bridge (A5/A6) | [40.0, 763.4] | level bridge deck at +6 over the 34 m chasm (5 spans of 8 m, 10 m wide with rails); the only walk over the drop, spans appear when powered (path s 1295-1350) |
| H6 | Amphitheatre descent (A6/A7) | [17.1, 1053.5] | ramp down +6 to -3 over 100 m, 5 abreast (40 m); vantage reveals the horseshoe and the blocking wall (path s 1650-1750) |
| H7 | Arena bowl (A7/A8) | [128.1, 1298.3] | breach slope down -3 to -6 over 40 m, 5 abreast, the bowl floor below; vantage at the breach shows the whole Titan nest (path s 1980-2020) |

Ground y along the path: s0:0, s130:0, s200:-5, s380:-5, s470:3, s590:3, s650:0, s940:0, s1010:6, s1650:6, s1750:-3, s1960:-3, s2020:-6. Vantage points: descent lip (H1) reveals the pillar floor, shelf top (H2) the Boneyard strobes, climb top (H4) the chasm and bridge stubs, bridge (H5) the whole gorge, amphitheatre rim (H6) the Titan Wall, breach (H7) the nest.

## Encounters (enemy mix per row)
| ID | Name | Area | Trigger (s, pos, r) | Count | Mix | Spawns (kind enemy pos xN) | Pacing |
|---|---|---|---|---|---|---|---|
| E1 | Gap Greeting | A1 | s75 [-9.1, 71.2] r16 | 8 | Crawler 8 | rim_drop Crawler [2.5, 103.1] x4; rim_drop Crawler [-27.1, 102.4] x4 | shoot warm-up after the gap: 8 Crawlers slide down the wall talus; quiet after, the plaza walk. |
| E2 | First Spit | A2 | s240 [-132.1, 167.9] r18 | 10 | Spitter 2, Crawler 8 | ledge Spitter [-169.7, 181.6] x1; ledge Spitter [-166.5, 143.8] x1; burrow Crawler [-144.1, 188.7] x3; burrow Crawler [-141.0, 143.5] x3; wreck Crawler [-117.1, 141.9] x2 | Spitter tutorial: 2 Spitters on the ledge, kite behind pillars, crawlers keep the player moving. |
| E3 | Whisper Gallery | A2 | s330 [-204.7, 212.9] r18 | 12 | Spitter 4, Crawler 8 | ledge Spitter [-165.2, 227.3] x2; ledge Spitter [-219.7, 232] x2; burrow Crawler [-225.4, 205.4] x4; burrow Crawler [-182.2, 199.9] x4 | 4 Spitters on two ledges plus 8 Crawlers; use the pillar gallery as cover, break line of sight to stop the acid. |
| E4 | Drone Wake | A3 | s470 [-193.9, 337.4] r18 | 13 | Burrower 3, Spitter 4, Crawler 6 | burrow Burrower [-190.1, 359.1] x3; ledge Spitter [-228.5, 357.4] x2; ledge Spitter [-226.8, 318.4] x2; wreck Crawler [-193.9, 307.4] x6 | first Burrower surprise in the wreck field: 3 ground eruptions, ledges shell from above; wave of 6 crawlers from under hulls. |
| E5 | Carrier Guard | A3 | s565 [-118.4, 380.7] r20 | 16 | Burrower 2, Spitter 4, Crawler 10 | burrow Burrower [-118.4, 404.7] x2; ledge Spitter [-154.8, 401.7] x2; ledge Spitter [-156.0, 367.0] x2; wreck Crawler [-128.0, 354.4] x5; wreck Crawler [-95.9, 367.7] x5 | fires when Power Cell 1 is lifted: 16 mixed enemies in 2 waves (8+8, 6 s apart); CP1 right after. |
| E6 | Flat Ambush | A4 | s760 [61.3, 436.0] r20 | 13 | Burrower 5, Crawler 8 | burrow Burrower [72.3, 455.1] x3; burrow Burrower [50, 427.1] x2; burrow Crawler [50, 462.0] x4; burrow Crawler [76.3, 410.0] x4 | sand puffs warn the sharp-eyed; 5 Burrowers erupt under the player's feet; open plain to kite. |
| E7 | Hollow Wind Nest | A4 | s830 [148.4, 408.7] r18 | 18 | Burrower 8, Crawler 10 | cave_mouth Burrower [122.4, 408.7] x4; burrow Burrower [141.6, 427.5] x4; cave_mouth Crawler [127.6, 396.7] x5; cave_mouth Crawler [127.6, 420.7] x5 | inside the cave pocket guarding Power Cell 2: 18 enemies (10+8), dead end is wide (60 m) so the player can roll out. |
| E8 | Open Ground | A4 | s880 [168.7, 473.5] r22 | 18 | Burrower 6, Spitter 4, Crawler 8 | burrow Burrower [176.9, 496.1] x3; burrow Burrower [159.8, 449.1] x3; ledge Spitter [146.7, 511.6] x2; ledge Spitter [190.7, 511.6] x2; burrow Crawler [192.9, 459.5] x4; burrow Crawler [139.2, 468.3] x4 | the biggest flat fight: 6 Burrowers, 4 Spitters on the south ledges, 8 Crawlers; full 130 m kiting before the climb. |
| E9 | Rim Guard | A5 | s1160 [160.2, 689.9] r20 | 18 | Spitter 6, Crawler 12 | ledge Spitter [160.2, 731.9] x3; ledge Spitter [125.6, 709.9] x3; rim_drop Crawler [192.1, 701.5] x6; rim_drop Crawler [192.1, 678.3] x6 | first sight of the pylon: 6 Spitters on the rim ledges, 12 Crawlers; clear the rim so the player can work the Pylon in peace. |
| E10 | Power Up | A5 | s1255 [74.1, 719.4] r22 | 24 | Burrower 4, Crawler 20 | burrow Burrower [49.9, 733.4] x2; burrow Burrower [49.9, 705.4] x2; rim_drop Crawler [92.1, 750.6] x6; rim_drop Crawler [55.1, 752.3] x7; wreck Crawler [101.8, 703.4] x7 | HOLD 30 s while the bridge powers (progress bar at the Pylon): 24 attackers in 3 waves (8+8+8), the Pylon beam draws them; CP2 beside. |
| E11 | Far Rim | A6 | s1455 [-22.8, 873.0] r20 | 16 | Spitter 6, Crawler 10 | ledge Spitter [-0.8, 911.1] x3; ledge Spitter [-44.8, 911.1] x3; burrow Crawler [-47.2, 864.1] x5; burrow Crawler [1.4, 859.0] x5 | immediately past the bridge: Spitters on the north ledges, 10 Crawlers; the footprints begin after it is quiet. |
| E12 | Rock Garden | A7 | s1830 [111.7, 1133.3] r20 | 18 | Burrower 4, Spitter 4, Crawler 10 | burrow Burrower [111.7, 1157.3] x4; ledge Spitter [149.8, 1155.3] x2; ledge Spitter [73.6, 1155.3] x2; rim_drop Crawler [105.1, 1170.7] x5; rim_drop Crawler [98.7, 1097.6] x5 | in the amphitheatre mouth, following the prints: 18 enemies; the lure is that everything seems to point at the dead end. |
| E13 | Dead-End Ambush | A7 | s1945 [112.0, 1241.8] r24 | 28 | Burrower 8, Spitter 6, Crawler 14 | burrow Burrower [131.9, 1246] x4; burrow Burrower [87.6, 1232.9] x4; ledge Spitter [155.2, 1246] x2; ledge Spitter [112.0, 1246] x2; ledge Spitter [68.8, 1246] x2; rim_drop Crawler [143.2, 1223.8] x7; rim_drop Crawler [94.0, 1246] x7 | the prints stop at the wall: 28 enemies in 2 waves (14+14) close in from all sides of the bowl; the wall cracks afterwards (BOSS). |
| BOSS | Brood Titan | A8 | s2040 [140.5, 1331.0] r40 | boss | Brood Titan (boss) + Crawler summons | see BOSS ARENA | see BOSS ARENA: 3 phases, no checkpoint inside the fight; CP3 just before the breach. |

Enemy count ramp: 8, 10, 12, 13, 16, 13, 18, 18, 18, 24, 16, 18, 28 (total 212). Spawn kinds: burrow (ground eruption, Burrower tells with sand puffs), ledge (Spitters standing on Canyon_Ledge_Spitter), wreck (from under drone hulls), rim_drop (down a talus or wall from above), cave_mouth (from the Hollow Wind Cave), breach (the Titan's wall). Waves inside one encounter come 6 s apart. Trigger fires once when the player enters the radius; enemies only wake inside the area nav box.

## Pacing and story beats
| ID | s | Position | Beat |
|---|---|---|---|
| SB1 | 5 | [0.6, 5.0] | Gap exit: Kai pauses at the edge of the canyon; radio crackles on the looping beacon (stronger, as if from the north). Kai: 'Wind's loud here. Almost sounds like voices.' |
| SB2 | 190 | [-88.3, 150.8] | Descent vantage: the pillar floor and the whisper. Short camera nudge to the far Spitter ledges (2 s), a hint of the first fight. |
| SB3 | 485 | [-192.6, 356.6] | Drone log at the Carrier terminal (Lyra's research drone): 'Specimens strip the wrecks first... metal, fuel, whatever's left inside...' Kai glances at the burning wrecks and mutters about the aliens' appetite (cover for the Ch1 ship). |
| SB4 | 575 | [-107.1, 374.7] | Power Cell 1 lifted from the carrier; E-guard fires. Kai: 'Still warm. Somebody wanted this to work.' Bridge requires 2 cells (HUD hint appears). |
| SB5 | 645 | [-44.9, 414.1] | CP1 bench: Scrap upgrade; a distant Titan bellow shakes dust (first scare, no sight). |
| SB6 | 815 | [135.3, 401.2] | Cave log (second drone): 'Cell 2 in the nest. Do not use the south side after dark.' Power Cell 2 on a rock shelf; the cave hums. |
| SB7 | 1015 | [230.9, 576.7] | Rim vantage: first sight of the chasm, the broken bridge and the Pylon beacon (cyan pulse). Kai: 'Bridge is out. Needs power.' |
| SB8 | 1250 | [66.1, 700.4] | Power Pylon: insert Cell 1 and Cell 2 (interact), the HOLD fight begins; the bridge deploys span by span, cyan beam on. |
| SB9 | 1355 | [40.0, 798.4] | Bridge crossed: the far end reveals the first fresh boot prints in the dust. Kai: 'Fresh. Small boots... Lyra.' (The prints are real; the player assumes a hive trail.) |
| SB10 | 1520 | [-71.8, 910.9] | Prints wind past the Whisper Arch; Kai calls her name, only wind answers back. HUD heart beats; no mark of anything odd. |
| SB11 | 1700 | [17.1, 1053.5] | Descent H6: the horseshoe appears; the prints go straight into the bowl. Kai hesitates: 'Why would she go in there?' |
| SB12 | 1950 | [122.5, 1249.6] | Dead end: prints stop at a sheer wall; scuffed circles in the dust (she turned around, cover: a hive ambush). Ambush fires. |
| SB13 | 1990 | [128.5, 1282.1] | The wall shatters: the Brood Titan emerges, boss title card, camera zoom out (BOSS ARENA). |
| SB14 | 2095 | [155.6, 1385.2] | After the Titan: its roar fades, a faint flashlight flick far off the north rim (1 s, unclear). Exit ramp to the next chapter opens (exit s end). |

Rhythm: explore the gap plaza - E1 - quiet descent - Spitter tutorial E2/E3 - shelf climb - drone story + cell 1 (E4/E5) - CP1 - cave detour for cell 2 (E7) - open flats E6/E8 - climb to the chasm (vantage) - E9 - power the Pylon (E10 hold) - CP2 - cross the bridge - E11 - footprints walk (quiet, Lyra's camp) - rock garden E12 - CP3 - dead-end ambush E13 - breach - BOSS - exit.

## Checkpoints (workbenches: refill HP, save, respawn)
| ID | Position | Path s | Area |
|---|---|---|---|
| CP0 | [-4.1, 35.7] | 35 | A1 |
| CP1 | [-44.8, 403.8] | 640 | A3 |
| CP2 | [103.2, 668.1] | 1212 | A5 |
| CP3 | [130.1, 1275.1] | 1984 | A8 |

Place each Checkpoint_Workbench 8 m beside the path with a Floodlight_Post. CP0 is beside the gap exit, safe at start. CP3 sits at the breach threshold so a boss death never repeats the ambush.

## Side branches, loop and secrets
| ID | Name | Branch start s | Polyline | Reward |
|---|---|---|---|---|
| B1 | Chime Gallery | 230 | [[-122.2, 166.0], [-144.7, 127.5], [-175.4, 99.7], [-254.5, 126.6]] | Ember_Orb + 1 Scrap cache: A side alcove of Scrap_Windchime strings that sing in unison; the Ember glows at the end between pillars. |
| R1 | Hollow Wind Cave (required) | 800 | [[100.0, 432.8], [123.2, 402.3], [156.8, 393.9], [190.5, 375.2]] | Power Cell 2 (REQUIRED for the bridge) + Ember_Orb optional: Wide cave mouth (14 m) in the south wall, a 60 m wide nest chamber, E7 Hollow Wind Nest inside; not a corridor, the chamber has room to roll. |
| B2 | Shelf Aerie | 510 | [[-135.0, 387.8], [-116.9, 345.4], [-92.3, 322.6], [-63.5, 304.6]] | Memory_Shard 3 (Lyra) + 2 Scrap caches: Climb a ramp onto the +6 ledge east of the shelf where Spitters nest; the shard glows beside a dead drone pilot's seat. 3 hidden Spitters guard it. |
| B3 | Old Rope Bridge | 1215 | [[106.2, 700.1], [117.0, 649.2], [133.4, 601.4], [88.4, 590.7]] | Ember_Orb + 3 Scrap caches: Along the rim's south wall to the ruins of the original rope bridge hanging down the cliff; a stash of survey supplies. |
| B4 | Lyra's Camp | 1560 | [[-64.4, 950.3], [-102.5, 969.7], [-106.8, 1044.7], [-106.0, 1082.3]] | Memory_Shard 4 (Lyra) + Ember_Orb: Where the prints split: a little windbreak camp (bedroll, flare stub, tin cup, still warm). Cover: 'she is a day ahead'. 6 hidden Crawlers guard it. |
| L1 | Windward Shelf Loop (optional) | 340 to 640 | [[-211.5, 220.3], [-302.9, 253.8], [-350.7, 328.3], [-270.2, 475.9], [-106.2, 505.1], [-49.2, 411.7]] | 2 Ember_Orb + 1 Scrap cache + Pillar Vista: Optional detour along the high ledge west of A2/A3 (behind the canyon wall), rejoining at the Boneyard exit; lookout over the whole floor. No encounters (enemies leash). |

Secret objects: ember x6, memory_shard x2, power_cell x1, scrap_cache x6. Full positions in the JSON `secrets`.


## Landmarks
- LM1 Gap tail cliff [0, 35] (A1): Last tall wall of Ch1's gap, seen behind the player; the whisper's first source
- LM2 Leaning Wind Pillar [-151.4, 227.5] (A2): Tallest pillar (30 m) leaning over the floor; light pools on its top; guide across A2
- LM3 Carrier strobes [-182.1, 394.5] (A3): Red/cyan strobes on the Drone_Wreck_B carrier hull, visible from the shelf climb
- LM4 Hollow Wind Cave mouth [139.4, 384.0] (A4): Dark mouth with Glow_Green glints; the low hum draws the player
- LM5 Bridge Anchor Towers [58.0, 763.4] (A5): Twin cyan-lit towers over the broken bridge; seen from H4
- LM6 Power Pylon beam [51.3, 689.0] (A5): Cyan beam rising 50 m once powered; goal of the puzzle
- LM7 Whisper Arch [-47.0, 921.4] (A6): Rock_Arch with windchimes; the sound locates the arch before the eye does
- LM8 Titan Wall [72.0, 1237.0] (A7): Blocking wall pulsing with orange cracks; heartbeat sound
- LM9 Exit ramp [153.3, 1380.8] (A8): North-east ramp leading out of the nest; goal after the boss

## Puzzles (spatial layout)
### PZ1 Two Power Cells, One Bridge
The bridge over the Chasm (A5/A6) is dead: collect Power Cell 1 (Drone Boneyard, A3) and Power Cell 2 (Hollow Wind Cave, A4), carry both to the Power_Pylon at the south rim, insert, hold out the 30 s power-up fight (E10), then cross.

- power_cell `PC1` [-117.0, 372.9] (A3): in the cracked Drone_Wreck_B cargo bay; glows Glow_Cyan; log terminal 4 m away
- power_cell `PC2` [190.5, 375.2] (A4): on a rock shelf at the back of the cave chamber; HUD cell icon fills
- power_pylon `PY1` [51.3, 689.0] (A5): 2 sockets; each cell insert lights one ring; both = bridge deploys (5 Bridge_Metal_Span_8m unfold from the anchor towers over 8 s)
- bridge `BR1` polyline [[40, 752], [40, 788]] (A5-A6): deck at +6 m, 5 spans of 8 m with abutments; broken stubs (Bridge_Broken_End_L south, _R north) visible from vantage H4
- chasm `CH1` polyline [[-440, 775], [-260, 762], [-110, 772], [40, 770], [190, 781], [340, 766], [470, 790]]: the only crossing is the bridge; chasm floor is finished mist-lit terrain (no void); the player cannot fall in (soft invisible rail) except by design: roll lands short of the edge
- Flow: Cells can be taken in either order; the HUD shows 0/2, then 1/2; the Pylon hint arrow appears only after seeing the chasm from H4. Total detour for the cave: ~170 m return from the main line.

### PZ2 Lyra's Footprints to the Dead End
Fresh boot prints start at the north end of the bridge and wind through A6 and A7 to the Titan Wall, where they stop (ambush trap, then the breach).

- footprints `FP1` polyline [[35.0, 798.4], [14.5, 829.2], [-7.9, 858.8], [-42.7, 878.6], [-74.3, 906.2], [-69.9, 945.9], [-65.5, 985.7], [-36.6, 1016.6], [-6.2, 1042.7], [28.2, 1064.7], [64.0, 1082.6], [91.5, 1104.3], [109.4, 1140.0], [124.2, 1172.7], [114.5, 1211.5], [105.9, 1253.2]]: Footprint_Pair every 4 m, alternating offsets, 2 variants of stride; they vanish under dust gusts and reappear, so the player must follow the flow
- trap `TR1` [122.5, 1249.6] (A7): prints end at the wall; scuffed circles show she turned back; ambush E13 triggers on reaching the last print
- camp `CMP1` [-106.0, 1082.3] (A6): B4 Lyra's Camp, optional side branch
- Flow: No marker needed: the prints are the guide. They are a story beat only; the real route to the arena is through the wall after the ambush.


## BOSS ARENA
- Name: Brood Titan arena (A8)
- Centre: [134.0, 1328.1]; shape: oval, 110 x 96 m, floor -6 m (bowl), rim walls 18-28 m
- Entry: Breach slope in the south wall (60 m wide, ramps down -3 to -6 over 40 m, 5 Ramp_Rock_8m abreast); sealed by falling rock after the player enters
- Exit: North-east exit ramp 30 m wide (Plateau_Rock_8x8 + Ramp_Rock_8m x3) opens when the Titan dies; chapter exit at the top
- Cover:
  - 6 Canyon_Pillar_Tall (r 2.5 m, 14 m) as large cover: block the acid spit line; each crumbles after 3 Titan hits so the cover shrinks
  - 4 Drone_Wreck_A/B hulls (low cover, 8-12 m long) that stop crawler lines but not the stomp wave
  - 3 rock shelves (Plateau_Rock_8x8 clusters) 1 m high as roll targets
  - Ring of Hive_Egg_Cluster at the edge (do not stand: crawler spawn)
- Hazards:
  - Acid pools left by the spit (3 m radius, 4 s, ticks damage)
  - Stomp shockwave ring (14 m, 0.8 s tell with dust ring) crossed by rolling
  - Phase 3 rockfall: red ground markers (2 s) then Canyon_Boulder_Large impacts
  - 3 burrow holes (radius 35 m ring) spawn Crawlers in phase 2-3
- Attack lanes:
  - Stomp: circle, radius 14 m around the Titan (read: raised foot, dust, rolling is safe)
  - Acid spit fan: 3 globs in a 40 degree cone out to 45 m (read: head back, green glow); lanes aimed at the player and 20 degrees either side
  - Charge lane: 4 m wide, 60 m long straight line from a wall to the opposite side (telegraph: red line 1 s); the Titan crashes into a pillar and stuns 2 s (weak spot Glow_Weak on the back opens)
  - Crawler summon: roar, 3 burrow holes spit 6-10 Crawlers
- Phases:
  - P1 100-65% HP: stomps and acid fans only; arena fully open; learn the lanes
  - P2 65-30% HP: adds the summon (every 20 s) and the charge lane; pillars crumble so cover shrinks
  - P3 30-0% HP: enraged, faster stomps chained in 2s, rockfall markers; weak spot open longer after each charge
- Camera: Camera zoom-out nudge from ~30 m to ~38 m wide view (arena fits), 2 s ease at the intro; the Titan (14 m long) always fits the frame; keep the camera follow tight on the player otherwise; no ceiling; shake on stomps (light).
- Spawn / flow: Boss intro at the breach, health bar appears. Death respawns at CP3 (breach threshold).

## Dressing plan (counts of kit pieces per area; dense target >= 1 prop per 25 m2 of playable ground, existing CraterKit + new Canyon kit)

| Piece | A1 | A2 | A3 | A4 | A5 | A6 | A7 | A8 | Total |
|---|---|---|---|---|---|---|---|---|---|
| Alien_Grass_A | 8 | 5 | - | 7 | 4 | 4 | - | - | 28 |
| Alien_Grass_C | 7 | - | - | 6 | - | - | - | - | 13 |
| Bones_Small | 4 | 5 | 4 | 11 | 3 | 5 | 15 | 24 | 71 |
| Bridge_Anchor_Tower (new) | - | - | - | - | 1 | 1 | - | - | 2 |
| Bridge_Broken_End_L (new) | - | - | - | - | 1 | - | - | - | 1 |
| Bridge_Broken_End_R (new) | - | - | - | - | - | 1 | - | - | 1 |
| Bridge_Metal_Span_8m (new) | - | - | - | - | 5 | - | - | - | 5 |
| Burrow_Mound (new) | - | - | - | 25 | - | - | 13 | 9 | 47 |
| Canyon_Boulder_Large (new) | 8 | 7 | 6 | 7 | 4 | 8 | 10 | 9 | 59 |
| Canyon_Ledge_Spitter (new) | - | 7 | 5 | - | 5 | 8 | 9 | - | 34 |
| Canyon_Mesa_Block (new) | - | - | 4 | - | - | - | - | - | 4 |
| Canyon_Pillar_Short (new) | 8 | 20 | 9 | 9 | 6 | 13 | 10 | - | 75 |
| Canyon_Pillar_Tall (new) | 4 | 32 | 6 | 5 | 8 | 21 | 10 | 9 | 95 |
| Canyon_Wall_Corner_In (new) | 8 | 7 | 6 | 7 | 6 | 8 | 10 | 9 | 61 |
| Canyon_Wall_Corner_Out (new) | 8 | 7 | 6 | 7 | 6 | 8 | 10 | 9 | 61 |
| Canyon_Wall_End (new) | 4 | 5 | 3 | 3 | 3 | 4 | 3 | 2 | 27 |
| Canyon_Wall_Straight_A (new) | 30 | 30 | 24 | 25 | 20 | 29 | 28 | 28 | 214 |
| Canyon_Wall_Straight_B (new) | 30 | 30 | 24 | 25 | 20 | 29 | 28 | 28 | 214 |
| Cave_Mouth_Rock (new) | - | - | - | 1 | - | - | - | - | 1 |
| Chasm_Edge_Corner (new) | - | - | - | - | 4 | 3 | - | - | 7 |
| Chasm_Edge_Straight (new) | - | - | - | - | 16 | 10 | - | - | 26 |
| Chasm_Floor_Tile_32 (new) | - | - | - | - | 14 | 10 | - | - | 24 |
| Checkpoint_Workbench | 1 | - | 1 | - | 1 | - | - | 1 | 4 |
| Cliff_Low_A | 14 | 15 | 11 | 14 | 10 | 16 | 13 | 9 | 102 |
| Cliff_Low_B | - | - | - | 9 | - | - | 8 | - | 17 |
| Dead_Shrub_A | 14 | 15 | 9 | 14 | 10 | 16 | 10 | - | 88 |
| Dead_Shrub_B | 14 | 15 | 9 | 14 | 10 | 16 | 10 | - | 88 |
| Debris_Scrap_A | 11 | - | 26 | - | 6 | 5 | - | - | 48 |
| Debris_Scrap_B | 11 | - | 26 | - | 6 | - | - | - | 43 |
| Drone_Log_Terminal (new) | - | - | 1 | 1 | - | - | - | - | 2 |
| Drone_Wreck_A (new) | - | - | 15 | 5 | - | - | - | 4 | 24 |
| Drone_Wreck_B (new) | - | - | 1 | - | - | - | - | 2 | 3 |
| Floodlight_Post | 3 | 2 | 3 | 1 | 3 | 4 | 5 | 4 | 25 |
| Footprint_Pair (new) | - | - | - | - | - | 105 | 40 | - | 145 |
| Ground_Patch_A | 11 | 10 | 9 | 11 | 8 | 10 | 8 | 7 | 74 |
| Ground_Patch_B | 8 | - | 9 | - | 8 | - | - | - | 25 |
| Ground_Patch_C | - | 10 | - | 11 | - | 10 | 8 | 7 | 46 |
| Hive_Egg_Cluster | - | - | - | 3 | - | - | 6 | 11 | 20 |
| Hive_Pod_Tall | - | - | - | - | - | - | - | 4 | 4 |
| Hive_Tendrils | - | - | - | - | - | - | 8 | 11 | 19 |
| Pebbles_Cluster | 33 | 30 | 26 | 32 | 24 | 34 | 30 | 20 | 229 |
| Plateau_Rock_8x8 | - | - | 4 | - | - | - | - | 4 | 8 |
| Power_Cell (new) | - | - | 1 | 1 | - | - | - | - | 2 |
| Power_Pylon (new) | - | - | - | - | 1 | - | - | - | 1 |
| Ramp_Rock_8m | 2 | 3 | 6 | 4 | - | 3 | 2 | 3 | 23 |
| Rock_Arch | - | - | - | - | - | 1 | - | - | 1 |
| Rock_Small_A | 35 | 27 | 19 | 25 | 22 | 29 | 25 | 15 | 197 |
| Rock_Small_B | 30 | 25 | 17 | 23 | 20 | 26 | 23 | 13 | 177 |
| Rock_Small_C | 16 | 12 | 9 | 11 | 10 | 13 | 13 | 9 | 93 |
| Rock_Spire_Tall | - | 6 | - | - | - | - | - | - | 6 |
| Rope_Bridge_Hanging_8m (new) | - | - | - | - | 2 | - | - | - | 2 |
| Scrap_Windchime (new) | 5 | 10 | 4 | 3 | 3 | 10 | 4 | - | 39 |
| Spore_Vent | - | 2 | - | 5 | - | 3 | - | 3 | 13 |
| Supply_Barrel | - | - | 4 | - | - | - | - | - | 4 |
| Supply_Crate | 4 | - | 4 | - | 4 | - | - | - | 12 |
| Titan_Breach_Wall_Broken (new) | - | - | - | - | - | - | - | 1 | 1 |
| Titan_Breach_Wall_Intact (new) | - | - | - | - | - | - | 1 | - | 1 |
| Wreck_Cable_Pile | - | - | 9 | - | 4 | - | - | - | 13 |
| Wreck_Cargo_Container | - | - | 4 | - | - | - | - | - | 4 |
| Wreck_Panel_A | 8 | - | 15 | - | - | - | - | - | 23 |
| Wreck_Panel_B | - | - | 15 | - | 6 | - | - | - | 21 |
| **All pieces** | 339 | 337 | 354 | 325 | 284 | 463 | 360 | 255 | 2717 |

Pieces that only live in secrets (Memory_Shard, Ember_Orb, scrap caches as Supply_Crate) are counted in the table or the JSON secrets list. Checkpoint_Workbench is placed from `checkpoints`. Branch interiors get 1.5x the density of their area. Alien_Skeleton_Big, Hive_* and Smoke_* are used sparingly in this chapter (arena nest only).

## Kit needs (NEW pieces CraterKit lacks; for the Blender agent)
Style: low-poly flat shaded, no textures, shared materials from ART_SPEC (Story-mode additions) and `CraterKit.py` PAL; origin at ground centre, faces -Y, snap 4 m for walls and ramps. Budgets are per piece after triangulation.

| Piece | Group | Size m (x y z) | Tri budget | Materials | Planned instances | Use |
|---|---|---|---|---|---|---|
| Canyon_Wall_Straight_A | walls | 8x24x6 | 700 | Rock_Cliff, Ground_Dark (layered strata bands) | 214 | tall layered canyon wall, snaps on 4 m |
| Canyon_Wall_Straight_B | walls | 8x28x6 | 700 | Rock_Cliff, Ground_Dark | 214 | taller variant, different strata offset |
| Canyon_Wall_Corner_In | walls | 8x24x8 | 700 | Rock_Cliff, Ground_Dark | 61 | inner corner |
| Canyon_Wall_Corner_Out | walls | 8x24x8 | 700 | Rock_Cliff, Ground_Dark | 61 | outer corner |
| Canyon_Wall_End | walls | 8x24x6 | 700 | Rock_Cliff | 27 | tapered end where walls break at pillars |
| Canyon_Ledge_Spitter | walls | 10x5x6 | 600 | Rock_Cliff | 34 | stone ledge at +5-6 m on a wall with a 1 m lip for Spitters to stand behind; ramp-less (only reachable via side climbs) |
| Canyon_Pillar_Tall | walls | 4x14x4 | 450 | Rock_Cliff | 95 | wind-swept leaning pillar (cover and landmark) |
| Canyon_Pillar_Short | walls | 3x6x3 | 300 | Rock_Cliff | 75 | short pillar, cover |
| Canyon_Mesa_Block | walls | 24x12x24 | 600 | Rock_Cliff, Ground_Dark | 4 | impassable block filling bends (massifs) |
| Canyon_Boulder_Large | scatter | 4x3x4 | 300 | Rock_Cliff | 59 | big boulder, rockfall ammunition |
| Chasm_Edge_Straight | walls | 8x6x6 | 600 | Rock_Cliff | 26 | chasm lip with a sheer drop face 30 m down |
| Chasm_Edge_Corner | walls | 8x6x8 | 600 | Rock_Cliff | 7 | chasm lip corner |
| Chasm_Floor_Tile_32 | back | 32x0.5x32 | 200 | Ground_Dark | 24 | finished chasm floor 60 m below (mist-covered), no void |
| Bridge_Metal_Span_8m | land | 8x1x10 | 500 | Metal_Hull, Hazard_Yellow, Metal_Gun | 5 | metal bridge span with rails, 10 m wide; 5 used |
| Bridge_Anchor_Tower | land | 4x12x4 | 700 | Metal_Hull, Glow_Cyan | 2 | tower with lamp and winch, both rims |
| Bridge_Broken_End_L | land | 6x3x10 | 500 | Metal_Hull, Wreck cables | 1 | south broken stub with hanging cables |
| Bridge_Broken_End_R | land | 6x3x10 | 500 | Metal_Hull | 1 | north broken stub |
| Rope_Bridge_Hanging_8m | land | 8x10x3 | 400 | Metal_Gun, Dead wood colour | 2 | rope bridge ruins hanging on the wall (branch B3 and set dressing) |
| Power_Pylon | land | 2x4x2 | 700 | Metal_Hull, Glow_Cyan, Glow_Orange | 1 | control mast, 2 sockets; dark/powered variants via glow toggle |
| Power_Cell | land | 0.5x0.7x0.5 | 120 | Metal_Light, Glow_Cyan | 2 | pickup, glows Glow_Cyan |
| Drone_Wreck_A | wreck | 3x1.5x3 | 700 | Metal_Hull, Metal_Gun, Glow_Cyan | 24 | crashed quad drone |
| Drone_Wreck_B | wreck | 8x3x5 | 800 | Metal_Hull, Hazard_Yellow, Glow_Red | 3 | carrier drone, hollow cargo bay |
| Drone_Log_Terminal | land | 2x1.5x1 | 400 | Metal_Gun, Glow_Cyan | 2 | screen terminal for story logs |
| Footprint_Pair | scatter | 0.7x0.02x0.4 | 30 | Ground_Dark, Ground_Sand | 145 | flat decal-like pair; ~145 used |
| Burrow_Mound | scatter | 5x1x5 | 250 | Ground_Dark | 47 | pocked mound / crater, Burrower tell |
| Cave_Mouth_Rock | walls | 14x10x8 | 800 | Rock_Cliff, Ground_Dark | 1 | cave mouth frame, 10 m wide opening |
| Titan_Breach_Wall_Intact | walls | 24x18x6 | 800 | Rock_Cliff, Glow_Orange | 1 | dead-end wall with glowing cracks |
| Titan_Breach_Wall_Broken | walls | 24x18x6 | 800 | Rock_Cliff, Hive_Flesh | 1 | same wall shattered, rubble slope |
| Scrap_Windchime | scatter | 1x3x1 | 250 | Metal_Light, Metal_Gun | 39 | hanging metal strips that whisper in gusts |
| Backdrop_Canyon_Mesa_Tall | back | 60x50x50 | 800 | Rock_Cliff | 32 | tall far mesa for the canyon backdrop |
| Backdrop_Canyon_Wall_Ring_Segment | back | 60x70x16 | 700 | Rock_Cliff | 326 | outer cliff ring segment, double layer |

Totals: 31 new pieces (back 3, land 8, scatter 4, walls 14, wreck 2), sum of budgets 16900 tris (one of each). Canyon kit adds 31 pieces: 11 walls/rock, 8 chasm/bridge/pylon, 4 drone/log, 4 scatter/decals, 2 breach wall, 2 backdrop.

## Boundaries and backdrop
- Playable region = union of area outlines + 50 m capsule round the main path + branch capsules (r 22-26 m). Invisible colliders on that edge; visible blockers (Canyon_Wall, Canyon_Pillar clusters, rock-field piles, Chasm_Edge) sit within 8 m of the collider. Canyon walls proper sit 55-75 m from the line. The camera sees 15 m beyond the player, so finished terrain continues >= 60 m past every collider.
- Inside the bends: five Canyon_Mesa_Block massifs (centres in JSON `boundaries.massifs`): rough rock fields, impassable, soft inner boundary.
- The Chasm (34 m wide, 60 m deep) runs east-west across the map at z 752-788 with a finished floor (Chasm_Floor_Tile_32 under mist) and rim pieces; the bridge is the only crossing.
- Outside: Backdrop_Ground_Tile_32 on every tile within 130 m of the playable region (about 820 tiles, load per zone), then a far ground plane; 32 Backdrop_Canyon_Mesa_Tall 140+ m out; Backdrop_Canyon_Wall_Ring_Segment ring ellipse centre [10, 690], radii [690, 960], about 326 segments, double layer, always >= 200 m from the path.
- Fog: colour #4a3040, start 45 m, end 210 m, far plane 280 m; ground mist in the chasm and the cave; skybox rose-violet twilight with ochre dust, low sun streaking from the west over the canyon walls, turning red-orange by the nest. No black void anywhere the camera can reach.

## Flow-field areas (grid must cover the whole nav box; 2 m cells suggested)
| Area | Centre | Half-extents | Grid cells (2 m) |
|---|---|---|---|
| A1 | [-12, 56] | [90, 75] | 90x75 (6750) |
| A2 | [-171, 157] | [95, 80] | 95x80 (7600) |
| A3 | [-147, 377] | [115, 85] | 115x85 (9775) |
| A4 | [130, 444] | [85, 80] | 85x80 (6800) |
| A5 | [120, 673] | [95, 95] | 95x95 (9025) |
| A6 | [-2, 930] | [115, 165] | 115x165 (18975) |
| A7 | [130, 1171] | [85, 80] | 85x80 (6800) |
| A8 | [132, 1328] | [80, 75] | 80x75 (6000) |

One grid is loaded at a time (switch when the player crosses into the next area box; boxes of neighbours overlap only in connector fields, which have no encounters). Branch pockets lie inside their parent nav box except R1 (cave, inside A4) and B2 (shelf ledge, inside A3): all covered. The loop L1 has no encounters (enemies leash). The chasm and walls are blocked cells in the grids; the bridge cells are opened when the bridge is powered.

## Known limits
- Spitter ledge positions and bridge geometry are greybox targets; Spitter range vs the 150 m kiting needs tuning. Heights are targets, not measured. Piece counts are design targets, not checked against tri budgets or an actual export of the Canyon kit.