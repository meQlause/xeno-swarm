# Ch5 "Hive Tunnels" - Level Layout

Pure design; machine-readable twin: `Ch5_Layout.json`, map: `Ch5_Layout.png`. Units metres, Unity axes (x right, z forward/north, y up), chapter origin at the start point (own scene, own origin). All positions are [x, z].

## Overview
- Main path: **2110 m** along the polyline (31 waypoints), about 6 min of pure running at 6 m/s; with 14 encounters, flesh-door puzzles, secrets and the boss 25-35 min. The hive descends in a wide S-zigzag: east through the Mouth and the vein delta, south round the Pod Gallery, a westward run through the heart doors and the dark hollows, down into the Egg Chamber, then east again across the chasm, the Carapace Hall and the antechamber to the Warden's throne (turns of 40-65 degrees plus gentle bends). The boss tunnel (Brood Throat, 187 m) continues east but is not counted in the main length.
- The hive is caves but follows the open-area rule: 10 big caverns (A1-A10, 100-150 m across) joined by 36-50 m wide passages (capsule 24 m radius). Maze-like small branching exists only in 6 side branches (B1-B6). Tight spots are 3 short chokes (K1-K3: 10-12 m wide, <= 18 m long, blocked by Carapaces: roll behind) and the Brood Throat boss tunnel.
- 5 flesh doors (D1-D4 with 8 heart nodes) opened by shooting the heart node next to them, 3 Stalker darkness zones (Z1-Z3), 6 side branches, 1 optional loop (L1), 14 encounters (6 to 22 enemies plus the boss), 4 checkpoints plus a boss-gate respawn, 6 height changes, 13 landmarks.
- Enemies: Crawler, Spitter, Burrower, Stalker (ambush from the dark), Carapace (new here: armoured front, weak back; roll behind it) and the boss Hive Warden (phase 2 in a collapsing tunnel). Sporelings do not appear.
- Lighting: dark hive glow. Green bioluminescence on near-black, magenta-pink flesh around the heart nodes, fog thick (start 25 m), no sky and no visible ceiling (ceiling-free for the top-down camera), breathing pulse every 6 s (vein light, fog, doors, heartbeat). Each cavern differs: A2 brightest green, A3 warm yellow-green pods, A4 magenta, A5 almost black, A6 sickly yellow, A7 cold teal, A8 cold blue, A9 quiet lamp, A10 red-magenta.
- Camera shows only ~30x18 m, so guidance is by tall glowing landmarks near the line of travel (shaft light, vein hub, pod platform, heart doors, nest mound, Warden glow across the chasm, the Warden Gate), glowing vein trails that fan toward the next passage, fungus islands in the dark and the heartbeat getting louder. A "vantage" is a high spot (pod platform +6 m, chasm lip, nest vista) where the next landmark appears in the upper frame; a short camera nudge (2 s) covers longer reveals.

## Areas (in sequence)
| # | Name | Centre | Size (w x d) | Ground y | Path s range (m) | Nav box centre / half-extents |
|---|---|---|---|---|---|---|
| A1 | Hive Mouth | [45, -40] | 140 x 110 (rot 20 deg) | +0 | 2-120 | [40, -40] / [80, 70] |
| A2 | Glow Vein Cavern | [255, -115] | 150 x 120 (rot -10 deg) | -8 (rim -4) | 224-370 | [260, -115] / [85, 70] |
| A3 | Pod Gallery | [405, -310] | 120 x 150 (rot 10 deg) | -2 (rim +4) | 484-646 | [410, -310] / [70, 90] |
| A4 | Heart Node Cavern | [260, -430] | 130 x 110 (rot 0 deg) | -4 (rim +0) | 718-858 | [260, -430] / [80, 65] |
| A5 | Stalker Hollows | [85, -485] | 130 x 100 (rot 15 deg) | -4 (rim +0) | 920-1060 | [85, -485] / [75, 65] |
| A6 | Egg Chamber | [-100, -625] | 150 x 140 (rot 40 deg) | -10 (rim -6) | 1152-1328 | [-105, -625] / [85, 85] |
| A7 | Bone Bridge Chasm | [35, -760] | 130 x 100 (rot -20 deg) | -10 | 1414-1548 | [30, -760] / [75, 65] |
| A8 | Carapace Hall | [240, -855] | 140 x 110 (rot -15 deg) | -16 (rim -12) | 1650-1784 | [245, -850] / [80, 70] |
| A9 | Warden Antechamber | [420, -930] | 110 x 90 (rot -30 deg) | -12 (rim -8) | 1852-1968 | [420, -930] / [65, 60] |
| A10 | Hive Warden Throne | [565, -1000] | 120 x 95 (rot -35 deg) | -18 (rim -12) | 2014-2110 | [565, -1000] / [70, 60] |
| A11 | Brood Throat (phase 2 / exit) | [740, -1055] | 190 x 56 (rot -17 deg) | -18 (rim -14) | off path (boss phase 2) | [740, -1055] / [100, 50] |

Connector passages between areas (36-50 m wide, 24 m radius capsule, lined with Hive_Cavern_Edge and stalagmites; never a corridor, they open into the next cavern within 40-80 m): A1-A2 s 120-224 (flesh ramp H1 and door D1), A2-A3 s 370-484 (long quiet vein walk), A3-A4 s 646-718 (choke K1), A4-A5 s 858-920 (door D2b), A5-A6 s 1060-1152 (door D3, H4), A6-A7 s 1328-1414 (chasm lip, CP2), A7-A8 s 1548-1650 (choke K3), A8-A9 s 1784-1852 (Warden Gate D4, CP3), A9-A10 s 1968-2014 (throne maw, boss gate). Quiet stretches: 370-484 and 1328-1414.

### A1 Hive Mouth
- Mood / light: Entry cavern, dim green-teal glow, the first breathing: slow 6 s pulse of vein light and fog; a shaft of grey light from the burrow tunnel above (the way Kai came) fades behind him.
- Memorable: The Leviathan's burrow ends in a wide fleshy cavern: a raised lip at the north (the tunnel mouth), glowing vein floors fanning out and the first flesh door with its heart node at the south-east gate neck.
- Light sources: Glow_Green and Glow_Spore on Hive_Pod_Tall and Spore_Vent, vein floors (Hive_Vein_Floor_Tile) pulsing, 2 Floodlight_Post at CP0, the burrow shaft light fading.
- Living world: 6 Critter_Skitter (pale cave scavengers) near the walls that flee, 8 Critter_Floater (glow orbs) drifting, Hive_Tendrils swaying with the breathing, wet drips and heartbeat sub-bass, spores rising from Spore_Vent.
- Boundaries: Cavern edge of organic rock: Hive_Cavern_Edge_A/B and corners ring at r 70-85 with Hive_Cavern_Edge_Low skirts, broken only by the south-east gate neck (24 m); the burrow tunnel at the north is sealed by rubble behind the player (Hive_Tunnel_Rubble_Heap). Beyond: Backdrop rock tiles.
- Flow-field nav bounds: centre [40, -40], half-extents [80, 70]

### A2 Glow Vein Cavern
- Mood / light: Brighter green: a cavern floored by a river of glowing veins that branch like a delta; the brightest, most readable hive area, with a slow wave of light travelling along the veins every 6 s.
- Memorable: A vein delta cavern with a pulsing Hive_Vein_Junction heart-hub in the centre; spore puffers bob over it; the Carapace is introduced here in open ground.
- Light sources: Emissive Hive_Vein_Floor tiles, Glow_Green pods, Glow_Spore vent plumes, heart-hub light pulsing with the breathing.
- Living world: 8 Critter_Skitter, 14 Critter_Floater (glow orbs follow the veins), 2 Critter_Flyer flocks (cave bats, 8) circling the hub, Hive_Tendrils and Alien_Flower_Glow swaying, deep heartbeat.
- Boundaries: Rim of Hive_Cavern_Edge A/B with 8-10 m high rock lips and Hive_Stalagmite_Tall groves; north: the Brood Warrens mouth (B1, a maze side area) behind a rubble gap; south: Hive_Membrane_Wall veils over dead ends; passages east (A3) 36 m wide.
- Flow-field nav bounds: centre [260, -115], half-extents [85, 70]

### A3 Pod Gallery
- Mood / light: Warm green-yellow glow of thousands of pods on tiered terraces, fog thicker, heavy wet air; pods pulse and settle, slightly oppressive; light from below on faces.
- Memorable: A cavern of stacked terraces and walls of glowing hive pods (some hold dim shapes); a raised platform (+6 m) lets the player see the Heart Node Cavern doors below; Kai: "It's keeping them".
- Light sources: Hive_Pod_Tall and Hive_Pod_Cluster glow, Glow_Spore motes, 1 Floodlight_Post at CP1, platform glow.
- Living world: 6 Critter_Skitter, 10 Critter_Floater, 3 Critter_Flyer flocks (cave bats, 10) in the high cavern, pod walls bulging slowly, sticky drip audio, hum.
- Boundaries: Terraced rock walls of Hive_Cavern_Edge_A/B 6-10 m, Hive_Pod_Cluster walls and Hive_Cavern_Pillar ranks 60 m off the line; west: the Pod Nursery (B2 maze side area); east: Hive_Membrane_Wall; the gallery narrows to the choke K1 at the south.
- Flow-field nav bounds: centre [410, -310], half-extents [70, 90]

### A4 Heart Node Cavern
- Mood / light: Magenta-pink flesh tones with green veins; the cavern pulses with the heart nodes' heartbeat (louder per opened door); darker and more menacing.
- Memorable: A cavern divided by two breathing flesh doors; each door has a Hive_Heart_Node in an alcove on the far side of the room guarded by waves; opening both reveals the passage to the hollows.
- Light sources: Heart node pulse (Glow_Weak pink and Glow_Green), Hive_Vein_Floor glow, door seams lit, spore glints.
- Living world: 4 Critter_Skitter, 8 Critter_Floater, 1 Critter_Flyer flock (6), doors breathing (scale +-3 percent at 6 s), heartbeat sub-bass rising with progress, drips.
- Boundaries: Rim of Hive_Cavern_Edge with 3 alcoves for the nodes (each a 20 m pocket, not a corridor); flesh doors Hive_Flesh_Door_Large at the two necks; walls of Hive_Membrane_Wall; south: Heart Knot (B3 maze).
- Flow-field nav bounds: centre [260, -430], half-extents [80, 65]

### A5 Stalker Hollows
- Mood / light: Almost dark: low green-teal islands of light in black, fog thick (start 15 m); Kai's flashlight cone is the main light and shrinks; Stalkers visible only when lunging. Tense stealth-like atmosphere.
- Memorable: Pitch-dark hollows with sparse glowing fungus islands every ~25 m, stalagmite groves and a dead-silence feeling; the heartbeat is the only sound; tall stalagmites cast shadows.
- Light sources: Hive_Glow_Fungus_Cluster islands (the only fixed light), dim Glow_Green veins, flashlight cone; Glow_Spore specks.
- Living world: No critters (they do not live here), spore motes, faint skittering from off-screen (audio), the breathing slower and louder.
- Boundaries: Rock walls of Hive_Cavern_Edge ringed by dense Hive_Stalagmite_Tall groves; side holes of the Stalker Burrows (B4 maze); darkness vignette hides the far wall but finished rock continues; never a void.
- Flow-field nav bounds: centre [85, -485], half-extents [75, 65]

### A6 Egg Chamber
- Mood / light: Sickly yellow-green nest glow, the biggest cavern; eggs pulse; warm and dreadful; the Lyra helmet beat sits in the middle on a nest mound.
- Memorable: A huge egg chamber (150 m): central Hive_Nest_Mound (12 m) with eggs hatching in waves; ring of egg walls; Lyra's helmet on a bone ledge at the north-west.
- Light sources: Hive_Egg_Large (Glow_Green + Glow_Spore) pulsing, nest mound glow, egg clusters, Hive_Glow_Fungus.
- Living world: 6 Critter_Skitter at the edges (hatchlings), 12 Critter_Floater, 2 Critter_Flyer flocks (8), eggs wobbling, hatching sounds, breathing.
- Boundaries: Egg walls Hive_Egg_Chamber_Cluster ringed with Hive_Cavern_Edge, stalagmites and membranes 60+ m from the line; the Larder (B5 maze) opens to the west; south exit passage 36 m wide to the chasm.
- Flow-field nav bounds: centre [-105, -625], half-extents [85, 85]

### A7 Bone Bridge Chasm
- Mood / light: Cold teal-green from far below: a glowing chasm (-30 m, finished glowing vein floor, no void) crossed by wide bone bridges; the Warden's glow and heartbeat seen across the far lip; vertigo and awe.
- Memorable: A 40 m wide chasm spanned by three 12 m wide bone bridges and two platforms; the first view of the Hive Warden's glow; the field recorder with Lyra's log is wedged in the bone rail.
- Light sources: Chasm floor glow (Hive_Chasm_Floor_Tile_Glow), bone bridge rail Glow_Spore beads, far Glow_Weak pink pulse from the throne.
- Living world: 3 Critter_Flyer flocks (cave bats, 12) circling the chasm, 14 Critter_Floater rising in the updraft, bone rails creak, a wind of warm air from below, breathing.
- Boundaries: Chasm lip: Hive_Chasm_Edge ring (finished walls and glowing floor below the camera, never black) with Hive_Cavern_Edge outside; each bridge 12 m wide; two platforms for fights; side maze (B6 Ossuary).
- Flow-field nav bounds: centre [30, -760], half-extents [75, 65]

### A8 Carapace Hall
- Mood / light: Cold blue-green hall of chitin pillars, glints off dark Carapace plating, lit from veins in the floor; the Warden's heartbeat is felt in the floor.
- Memorable: A hall of 12 chitin pillars (4 m) where Carapaces patrol; pillars serve as roll-behind points; the Warden Gate (D4) with three heart nodes sits at the east end.
- Light sources: Hive_Vein_Floor glow, Glow_Weak on Carapace backs, node pulses at the three alcoves, door seams, Glow_Green fungus islands.
- Living world: 4 Critter_Skitter, 8 Critter_Floater, 1 Critter_Flyer flock (6), Carapaces' plates clack, faint organ rumble, breathing.
- Boundaries: Hall walls of Hive_Cavern_Edge A/B and Hive_Cavern_Pillar ranks; membrane curtains hide the dead ends; the Warden Gate at the east end with 3 nodes in alcoves (30 m pockets); the hall is 110 m wide, not a corridor.
- Flow-field nav bounds: centre [245, -850], half-extents [80, 70]

### A9 Warden Antechamber
- Mood / light: Quiet and dim: a small warm lamp light amid green; the Warden's heartbeat is loud; foreboding; a breather.
- Memorable: A small chamber with Lyra's old camp: a bedroll, a burnt-out lamp and a crate, three weeks old; beyond it the Warden's door-sized gate (the throne maw).
- Light sources: A dim yellow lamp (Glow_Spore tinted) on the camp, Glow_Weak pulse from the throne, vein floor.
- Living world: 2 Critter_Skitter (shy), 4 Critter_Floater, rolling heartbeat, dripping, the camp lamp flickers, no flocks.
- Boundaries: Chitin walls of Hive_Cavern_Edge close and curved, Hive_Membrane_Wall veils; the throne maw at the east (12 m neck, one beat) opens into the arena.
- Flow-field nav bounds: centre [420, -930], half-extents [65, 60]

### A10 Hive Warden Throne
- Mood / light: Boss light: deep red-magenta underlight in green, strong pulse in time with the Warden; dust from the ceiling begins as the fight proceeds.
- Memorable: A round chitin throne cavern with a raised dais (24 m) at the north-east, four heart pods on pillars feeding the Warden's shield and a smashed east wall that hides the Brood Throat.
- Light sources: Glow_Weak throbbing pink (Warden weak spots, heart pods), Glow_Green veins, red alarm-like lamps, ceiling dust highlights.
- Living world: Before: still; during: acid mist, falling dust and stalactite shadows; afterwards: the light from the exit throat.
- Boundaries: Ring of Hive_Cavern_Edge and Hive_Cavern_Pillar at r 55-65 m; the east wall of Hive_Tunnel_Support_Rib breaks in phase 2; entry from the west (12 m maw).
- Flow-field nav bounds: centre [565, -1000], half-extents [70, 60]

### A11 Brood Throat (phase 2 / exit)
- Mood / light: Collapse mood: dark red-green, light shafts from the cracks above, dust sheets, rumbling; the exit light at the east end warms to grey daylight.
- Memorable: A 56 m wide, 190 m long curving throat (the only long narrow stretch, a dramatic boss moment, not the main way) that collapses from the west in 3 stages; the exit is the surface light at the east.
- Light sources: Warden Glow_Weak, falling-rock sparks, daylight shaft at the exit (Glow_White).
- Living world: Rubble, dust sheets, bats burst out of the cracks, no ground critters.
- Boundaries: Walls of Hive_Tunnel_Support_Rib and Hive_Cavern_Edge, rubble heaps; the exit maw at the east; collapsed sections fill with Hive_Tunnel_Rubble_Heap.
- Flow-field nav bounds: centre [740, -1055], half-extents [100, 50]

## Main path waypoints
(0,0), (45,-45), (105,-65), (165,-100), (225,-85), (290,-120), (345,-175), (395,-245), (420,-320), (385,-385), (320,-420), (255,-405), (200,-445), (140,-480), (85,-470), (30,-510), (-30,-540), (-85,-585), (-135,-640), (-110,-700), (-40,-725), (30,-745), (110,-790), (170,-830), (240,-850), (310,-880), (370,-905), (430,-940), (500,-960), (560,-1000), (600,-1015)

Turns at waypoints (deg, + = left): 27, -12, 44, -42, -17, -9, -17, -47, -33, -41, 49, -6, -41, 46, -9, 13, 8, 65, 48, 4, -13, -4, 18, -7, 1, -8, 14, -18, 13.

## Height changes (all walked, none are cliffs)
| ID | Where | Position | What |
|---|---|---|---|
| H1 | Flesh ramp (A1/A2) | [103.2, -64.4] | ramp down 0 to -8 over 70 m, 4 Ramp_Rock_8m abreast (32 m wide) lined with Hive_Bone_Ramp_8m; vantage reveals the vein delta glow (s 70-140) |
| H2 | Pod platform (A3) | [408.1, -342.1] | ramp up -8 to +4 over 90 m in two steps with 6 abreast ramps (48 m), platform +6 at the top; vantage over the Heart Node Cavern (s 520-620) |
| H3 | Heart descent (A4) | [303.0, -416.1] | ramp down +4 to -4 over 50 m, 24 m wide; leads into the heart doors (s 700-760) |
| H4 | Hollow shelf (A5/A6) | [21.6, -514.2] | ramp down -4 to -10 over 60 m, 36 m wide (the gate neck) (s 1051-1110) |
| H5 | Chasm lip (A6/A7) | [-128.5, -655.6] | slope down -10 to -14, then the bone bridge (flat, 12 m wide) over the -30 m chasm; vantage across the chasm (s 1263-1330) |
| H6 | Warden rise (A9/A10) | [494.9, -958.5] | ramp down -12 to -18 into the throne, 24 m wide; the dais rises +3 m (s 1950-2020) |

Ground y along the path: s0:0, s70:0, s140:-8, s520:-8, s620:4, s700:4, s760:-4, s1000:-4, s1060:-4, s1110:-10, s1263:-10, s1330:-14, s1400:-14, s1560:-14, s1650:-16, s1790:-16, s1850:-12, s1925:-12, s2020:-18, s2110:-18. Vantage points: flesh ramp (H1) reveals the vein delta, the pod platform (H2) reveals the heart doors, the chasm lip (H5) reveals the Warden glow, the Warden rise (H6) reveals the throne dais.

## Encounters
| ID | Name | Area | Trigger (s, pos, r) | Count | Spawns (kind pos xN) | Pacing |
|---|---|---|---|---|---|---|
| E1 | Hive Welcome | A1 | s75 [55.8, -48.6] r14 | 8 (8 Crawler) | egg_pod [70.0, -85.0] x4; vein_hatch [93.1, -31.5] x4 | welcome in the cavern: 8 crawlers hatch from pods in 2 bursts (4+4); open floor, easy kiting; the first flesh door (D1) waits after. |
| E2 | Vein Burrow | A2 | s255 [221.9, -85.8] r18 | 11 (3 Burrower, 8 Crawler) | burrow [205.4, -122.9] x3 Burrower; vein_hatch [255.8, -67.5] x4 Crawler; vein_hatch [236.3, -120.6] x4 Crawler | Burrowers erupt from the vein delta (veins glow brighter before a burst); crawlers flood from the vein channels; wide floor to kite. |
| E3 | First Carapace | A2 | s335 [292.1, -122.1] r18 | 8 (2 Carapace, 6 Crawler) | flesh_wall [285.0, -160.3] x2 Carapace; vein_hatch [326.0, -113.6] x6 Crawler | Carapace tutorial in open ground: shots bounce off the armoured front; prompt "roll behind it" and shoot the Glow_Weak back; plenty of room, crawlers add pressure. |
| E4 | Pod Terraces | A3 | s545 [410.6, -291.7] r20 | 13 (4 Spitter, 8 Crawler, 1 Carapace) | pod_wall [385.3, -323.3] x2 Spitter; pod_wall [451.7, -307.5] x2 Spitter; pod_wall [375.8, -282.2] x4 Crawler; pod_wall [435.2, -264.5] x4 Crawler; flesh_wall [419.9, -320.1] x1 Carapace | Spitters on pod terraces (+4 m) fire down; the Carapace walks in from the south; use the platform and terraces for cover; CP1 follows. |
| E5 | Throat Plug | A4 | s738 [304.9, -416.5] r20 | 8 (2 Carapace, 6 Crawler) | door_gap [290.7, -407.1] x2 Carapace; pod_wall [323.4, -390.0] x3 Crawler; pod_wall [309.9, -448.5] x3 Crawler | CHOKE K1: the 10 m wide neck is blocked by 2 Carapaces; the player rolls behind (the neck is 10 m, 18 m long) while crawlers push from behind the player; first tight spot, a short moment. |
| E6 | Heart Doors | A4 | s800 [246.3, -411.3] r22 | 15 (10 Crawler, 3 Spitter, 2 Carapace) | door_gap [235.6, -379.6] x5 Crawler; door_gap [273.2, -431.3] x5 Crawler; flesh_wall [206.1, -398.5] x3 Spitter; flesh_wall [218.0, -431.9] x2 Carapace | door puzzle fight: shooting heart nodes (N2,N3 then N4) opens the doors D2a/D2b; each opened door releases a wave (6 s apart); alcove nodes are guarded; total 15. |
| E7 | Dark Ambush | A5 | s960 [107.2, -474.0] r22 | 14 (8 Stalker, 6 Crawler) | dark_shadow [137.6, -447.0] x4 Stalker; dark_shadow [121.2, -509.1] x4 Stalker; dark_shadow [79.0, -474.3] x6 Crawler | STALKER ambush in darkness zone Z1: 8 Stalkers circle at the edge of the flashlight; light islands (fungus) hold them back; Sixth Sense warning fits; 14 in 2 waves. |
| E8 | Hollow Knot | A5 | s1035 [42.6, -500.8] r18 | 6 (3 Carapace, 3 Stalker) | door_gap [27.9, -506.6] x3 Carapace; dark_shadow [81.3, -509.8] x3 Stalker | CHOKE K2: a 12 m neck with 3 Carapaces and Stalkers behind the player; roll through the gap behind a Carapace and shoot the back; the second tight spot, 6 total. |
| E9 | Hatching | A6 | s1190 [-85.8, -585.9] r24 | 22 (14 Crawler, 4 Burrower, 4 Spitter) | egg_pod [-90.7, -540.5] x7 Crawler; egg_pod [-46.4, -602.5] x7 Crawler; spawn_hole [-99.3, -600.7] x4 Burrower; pod_wall [-132.7, -583.9] x4 Spitter | the largest open fight of the chapter (22 in 3 waves 8+8+6) in the egg chamber (150 m), eggs burst around the player; full kiting space; the helmet beat is next. |
| E10 | Brood Guard | A6 | s1275 [-130.4, -651.0] r20 | 14 (4 Carapace, 4 Stalker, 6 Crawler) | flesh_wall [-153.3, -684.4] x4 Carapace; dark_shadow [-91.3, -656.4] x4 Stalker; egg_pod [-118.9, -678.7] x6 Crawler | after the helmet: 4 Carapaces advance in a wall, Stalkers flank in the Z2 shadow; the player circles around the nest mound (12 m) to flank; 14. |
| E11 | Bridge Crossing | A7 | s1470 [25.0, -743.6] r22 | 18 (5 Spitter, 10 Crawler, 3 Stalker) | pod_wall [29.9, -779.4] x5 Spitter; door_gap [14.5, -707.3] x5 Crawler; door_gap [-1.1, -769.4] x5 Crawler; dark_shadow [51.6, -757.1] x3 Stalker | on the 12 m wide bone bridges and platforms: Spitters shoot from the far lip, crawlers come over the bridges; rolling is safe on the 12 m width; the log recorder is mid-bridge. |
| E12 | Carapace Hall | A8 | s1670 [199.7, -838.5] r22 | 20 (6 Carapace, 10 Crawler, 4 Spitter) | flesh_wall [207.7, -876.1] x3 Carapace; flesh_wall [237.9, -814.0] x3 Carapace; door_gap [179.9, -864.0] x5 Crawler; door_gap [196.9, -804.4] x5 Crawler; pod_wall [230.5, -847.3] x4 Spitter | main Carapace fight: the hall has 12 pillars to roll behind; CHOKE K3 at the entry (s1650) is the third tight spot; the three node alcoves (N6-N8) open the Warden Gate; 20 in 2 waves. |
| E13 | Last Guard | A9 | s1900 [410.5, -928.6] r20 | 13 (3 Carapace, 4 Stalker, 6 Crawler) | flesh_wall [411.0, -963.6] x3 Carapace; dark_shadow [417.0, -897.7] x4 Stalker; egg_pod [431.4, -940.4] x6 Crawler | short, sharp 13 in the antechamber before the Warden: the camp lamp is the only light; CP3 behind; the heartbeat doubles; ends with a calm before the boss gate. |
| E14 | Hive Warden | A10 | s2040 [537.2, -984.8] r26 | 13 (1 HiveWarden, 10 Crawler, 2 Carapace) | flesh_wall [537.2, -1020.8] x1 HiveWarden; egg_pod [542.4, -949.8] x5 Crawler; egg_pod [508.0, -1001.4] x5 Crawler; flesh_wall [549.6, -993.1] x2 Carapace | BOSS: Hive Warden with crawler adds from egg pods and 2 Carapaces in phase 1; phase 2 in the collapsing Brood Throat (see BOSS ARENA). |

Enemy count ramp (without boss adds): 8, 11, 8, 13, 8, 15, 14, 6, 22, 14, 18, 20, 13 (total 170). Per type: Crawler 98, Burrower 7, Carapace 23, Spitter 20, Stalker 22. Spawn kinds: burrow (ground eruption), egg_pod (hatch), vein_hatch (from vein channels), flesh_wall (peels out of the wall), pod_wall, door_gap (through an opened door or choke), spawn_hole, dark_shadow (Stalker out of darkness). Waves inside one encounter come 6 s apart. Trigger fires once when the player enters the radius; enemies only wake inside the area nav box. E14 is the boss (counts in the JSON but not in the ramp).

## HIVE CAVE RULES (open caverns, flesh doors, chokes, darkness zones)
### Open caverns and wide passages
- Caverns A1-A10 are 100-150 m across; every passage between them is 36-50 m wide with a lit cavern edge on each side and stalagmite groves; the camera always sees open floor around the player, no tunnel feel. The cavern edge is built from Hive_Cavern_Edge pieces (lit rim, dark outer face), so the ceiling never needs rendering: the camera sees only floor, rim and fog.
- Small maze-like branching only in side areas: B1 Brood Warrens, B2 Pod Nursery, B3 Heart Knot, B4 Stalker Burrows, B5 The Larder, B6 Bone Ossuary (passages 14-18 m wide between Hive_Maze_Wall pieces, 2-3 forks each).

### Flesh doors and heart nodes
| Door | s | Area | Nodes | Guard | Opens |
|---|---|---|---|---|---|
| D1 | 150 | A1/A2 | N1 | none (tutorial) | Mouth to vein delta |
| D2a | 765 | A4 | N2, N3 | E6 first wave per node | first heart door |
| D2b | 835 | A4 | N4 | a Carapace at the alcove (roll behind) | way to the Stalker Hollows |
| D3 | 1075 | A5/A6 | N5 | node inside darkness zone Z1; Stalkers lunge | way down to the Egg Chamber |
| D4 | 1800 | A8 | N6, N7, N8 | E12 Carapaces at each alcove | Warden Antechamber (Warden Gate) |

Rule: the door opens only when its heart node (a pulsing Hive_Heart_Node) is shot; the node pops in 6 frames, the door opens in 1.2 s and stays open. Nodes sit in alcoves 30-50 m from the door and are always guarded. The heartbeat gets louder per opened door, so the player feels progress. A node re-closes only if the player dies and respawns before its door.

### Carapace chokes (tight spots, roll behind)
- K1 s720 (A3/A4): 10 m wide, 18 m long; 2 Carapaces block; E5.
- K2 s1035 (A5): 12 m wide, 16 m long; 3 Carapaces; E8.
- K3 s1650 (A7/A8): 12 m wide, 14 m long; Carapaces of E12.
- A roll covers 5 m, the neck is >= 10 m, so the player rolls past the Carapace beside its wide body and shoots the Glow_Weak back; the chokes are short (<= 18 m) and never the main way for more than one beat each; shots at the front bounce.

### Stalker ambush darkness zones
- Z1 (A5, r 55 m, [85, -485]): the main ambush, 8 Stalkers (E7); Z2 (A6, r 35 m, [-165, -690]): flank shadow for E10; Z3 (A8, r 30 m, [300, -820]): node alcove N7 in shadow.
- In a zone ambient light is almost zero, the flashlight cone is 30 percent shorter, and Hive_Glow_Fungus_Cluster islands every about 25 m are safe pockets where Stalkers hesitate; they lunge 3 s after the player leaves an island and are visible only when lunging. The player steps island to island or rolls through the lunge. Sixth Sense gives a warning.

## Pacing and story beats
| ID | s | Position | Beat |
|---|---|---|---|
| SB1 | 0 | [-9.9, -9.9] | Arrival: Kai drops down the Leviathan's burrow into the green dark; the shaft light fades; the walls breathe (a 6 s pulse). Radio: static, nobody answers (hive biology jams it); the beacon loop is faint, muffled. |
| SB2 | 150 | [125.0, -76.6] | First flesh door and heart node: tutorial prompt "shoot the heart"; the node pops, the door opens (breathing aids understanding). |
| SB3 | 340 | [295.6, -125.6] | Carapace tutorial (E3): "armoured front, roll behind it, shoot the glowing back". |
| SB4 | 570 | [446.9, -305.9] | Pod Gallery: pods hold dim silhouettes; Kai: "It's keeping them." (suspicion of the hive; sets the helmet fear). |
| SB5 | 655 | [385.1, -398.6] | CP1: workbench use, Laser upgrade offered; the platform vantage over the doors below. |
| SB6 | 775 | [268.9, -408.2] | Heart Node Cavern: the doors' heartbeat grows louder with each node shot. |
| SB7 | 940 | [126.9, -477.6] | Entering the darkness zone: the flashlight cone shrinks, light islands guide; Kai: "Stay in the light." (Stalker ambush; Sixth Sense warning). |
| SB8 | 1235 | [-130.9, -605.8] | LYRA'S HELMET on the nest mound: her helmet, name stencilled, visor cracked, the strap cut clean (hive-bitten to the player; the strap detail is an easter egg that points to Lyra cutting it herself). Kai pockets it. Prompt: interact. |
| SB9 | 1380 | [-57.1, -706.2] | CP2 (A6/A7 gap): workbench; vantage: first glow of the Hive Warden across the chasm; Kai: "Something huge is breathing." |
| SB10 | 1520 | [69.0, -767.0] | Mid-bridge: Lyra's field recorder wedged in the bone rail: log: "The hive keeps what it eats. It remembers them." (player now fears Lyra was taken). Quiet beat. |
| SB11 | 1822 | [346.7, -880.1] | CP3 behind the Warden Gate: the last workbench. |
| SB12 | 1885 | [397.6, -921.1] | Warden Antechamber: Lyra's old camp (bedroll, burnt lamp), empty, three weeks old: Kai reads it as a good sign and a bad one. Radio: static, again no one answers. |
| SB13 | 1965 | [470.8, -951.7] | Boss gate (autosave, full HP, no workbench): the maw opens; the Warden rises on the dais. |
| SB14 | 2110 | [599.8, -1014.9] | Phase 2 starts (Warden at 50 percent): it smashes the east supports and drags the fight into the Brood Throat; collapse stages follow; after the kill the exit maw shows grey daylight: Kai climbs out toward the cold (Ch6). |

Rhythm: arrive (s0) - E1 - D1 tutorial - walk - E2 - E3 Carapace tutorial - long quiet walk - E4 pod terraces - CP1 - E5 choke K1 - heart doors E6 - quiet - Z1 darkness: E7 Stalkers, E8 choke K2 - D3 - Egg Chamber E9/E10 + the helmet - CP2 - chasm vantage - bridge E11 + the log - E12 Carapace Hall + Warden Gate - CP3 - antechamber and camp - E13 - boss gate - Warden phase 1 - collapse phase 2 - exit.

## Checkpoints (workbenches: refill HP, save, respawn)
| ID | Position | Path s | Area |
|---|---|---|---|
| CP0 | [-9.9, -9.9] | 0 | A1 |
| CP1 | [385.1, -398.6] | 655 | A3 |
| CP2 | [-57.1, -706.2] | 1380 | A6 |
| CP3 | [346.7, -880.1] | 1822 | A9 |

CP0 sits beside the arrival, safe at start. Place each Checkpoint_Workbench 8 m beside the path with a Floodlight_Post (a dim human lamp inside the hive). The arena has a boss-gate respawn at s1965 (autosave, full HP, no workbench); the JSON `bossArena.entry` lists it.

## Side branches, loop and secrets
| ID | Name | Branch start s | Polyline | Reward |
|---|---|---|---|---|
| B1 | Brood Warrens | 285 | [[240.1, -113.6], [222.5, -146.1], [221.5, -179.7], [240.8, -207.1]] + forks [[[222.5, -146.1], [183.9, -165.1], [236.0, -203.9]], [[221.5, -179.7], [222.5, -220.0], [210.8, -217.6]]] | Ember_Orb + 2 Scrap caches: Small maze side area north-west of the vein cavern: three forks of 14-18 m passages between Hive_Maze_Wall pieces (the only maze-like branching), with a hidden pod stash; 6 hidden Crawlers guard it. |
| B2 | Pod Nursery | 585 | [[399.4, -320.4], [366.8, -302.8], [337.8, -342.2], [304.6, -321.7]] + forks [[[366.8, -302.8], [328.5, -310.6], [299.4, -312.0]]] | Memory_Shard (Lyra) + Ember_Orb: Maze pocket of pods west of the gallery; the shard glows in a pod; 5 hidden Stalkers guard it (secret guard). |
| B3 | Heart Knot | 830 | [[230.3, -440.3], [246.2, -470.7], [280.0, -483.2], [236.6, -503.4]] + forks [[[246.2, -470.7], [228.6, -509.4], [228.2, -538.5]]] | 2 Ember_Orb + 1 Scrap cache: A bonus puzzle: three small heart nodes in a knot of passages; shoot them in order (the veins show the order) to open a flesh door to a vault. |
| B4 | Stalker Burrows | 1000 | [[79.2, -491.6], [100.3, -520.7], [130.1, -536.1], [89.4, -572.4]] + forks [[[100.3, -520.7], [97.8, -559.6], [93.4, -587.6]]] | Ember_Orb + 2 Scrap caches: A dark maze of burrows south of the hollows (Z1 darkness); 6 hidden Stalkers guard it. |
| B5 | The Larder | 1220 | [[-95.7, -617.5], [-72.4, -645.4], [-34.8, -645.8], [-10.3, -646.6]] + forks [[[-72.4, -645.4], [-67.0, -684.1], [-40.0, -607.9]]] | Memory_Shard (Lyra) + 1 Scrap cache: Maze pocket of egg walls west of the nest: the hive's larder with bones and a Lyra memory shard. |
| B6 | Bone Ossuary | 1500 | [[44.7, -769.3], [22.7, -798.3], [29.8, -836.7], [48.6, -864.5]] + forks [[[22.7, -798.3], [3.0, -820.5], [-18.3, -840.4]]] | Ember_Orb + 2 Scrap caches: A bone-walled maze pocket north of the chasm bridges. |
| L1 | Vein Ring Loop (optional) | 1189 to 1402 | [[-85.2, -585.2], [-144.4, -546.2], [-207.6, -556.3], [-223.1, -727.5], [-97.4, -789.4], [-40.4, -724.9]] | 2 Ember_Orb + 1 Scrap cache + Nest Vista: Optional wide detour on the egg chamber rim, a vein-lit ring with a high vantage over the nest and the chasm; no encounters (enemies leash). |

Secret objects: ember x8, scrap_cache x9, memory_shard x2. Full positions in the JSON `secrets`.

## Landmarks
- LM1 Burrow shaft light (fading) [21.2, 21.2] (A1): Grey light from the Leviathan tunnel behind the start; fades as Kai goes deeper
- LM2 Vein hub (Hive_Vein_Junction) [255, -115] (A2): Pulsing light hub in the centre of the vein delta, visible from the entrance passage
- LM3 Pod platform (+6 m) [368.5, -320.8] (A3): High pod terrace with a view down to the heart doors
- LM4 Heart doors [246.3, -411.3] (A4): Two big flesh doors pulsing; a heartbeat that grows louder
- LM5 Fungus beacon island [126.9, -477.6] (A5): The first glow island in the darkness: the player walks island to island
- LM6 Nest mound (12 m) [-95, -640] (A6): Central egg mound with the helmet ledge
- LM7 Bone bridge span [51.6, -757.1] (A7): The first of three bridges; Warden glow far beyond
- LM8 Warden glow (far) [320, -940] (A7): A deep pink pulse visible across the chasm from A7
- LM9 Pillar hall [228.5, -846.7] (A8): Twelve 4 m chitin pillars; roll-behind points
- LM10 Warden Gate (D4) [321.0, -884.6] (A8): Biggest flesh door, three nodes around it
- LM11 Lyra's old camp lamp [408.7, -902.1] (A9): A warm yellow lamp; the only warm light in the hive
- LM12 Warden dais [595, -985] (A10): Raised throne dais with four pillar pods
- LM13 Exit maw (daylight) [830, -1080] (A11): Grey daylight at the end of the throat: the level exit

## BOSS ARENA
**Hive Warden arena, "The Throne and the Brood Throat"**: phase 1 in the throne cavern A10, centre [565, -1000], oval 120 x 95 m (rotated -35 degrees), floor y -18; phase 2 in the Brood Throat A11, a 187 m long, 56 m wide curving tunnel [650, -1030] to [830, -1080] that collapses from the west in three stages and shrinks the live arena.

- Entry: the maw from the antechamber at [500, -960] (12 m neck, s 1990), a 24 m ramp (H6). Exit: the Brood Throat's east end, the Hive_Exit_Maw with grey daylight at [830, -1080], opening when the Warden dies.
- Shape: round chitin cavern with a raised dais (24 m, +3 m) at the north-east where the Warden sits; four heart pods on pillars (the node ring) at the cavern corners feed its shield; 8 Hive_Warden_Cover_Chitin_Slab clusters (waist-high 1.1 m) and 6 Hive_Cavern_Pillar around the middle for rolling behind; the east wall of Hive_Tunnel_Support_Rib is the passage to the throat (closed until phase 2).
- Hazards: Hive_Acid_Pool_Decal (3 DPS, 12 s) where acid lands; falling stalactites telegraphed by a shadow circle (5 m radius, 1.2 s); egg pods spawn crawlers (E14 adds); in phase 2: falling slabs along the collapse front and the dust.
- Phase 1 (100 to 50 percent), "Throne": the Warden has a Carapace_Plate front and a Glow_Weak back; the 4 pillar pods keep a front shield: shoot all of them to stun it for 6 s and expose the back; attacks: claw sweep (a 90 degree arc, 16 m, 1.2 s telegraph), acid spit lines (3 lanes 4 m wide), egg summon (4 crawlers, pods open), ground slam (circle 10 m). Lanes: sweep arcs left or right, spit fans from the dais, slam on the player; the player circles the cover slabs and rolls behind on the sweep.
- Phase 2 (50 to 0 percent), "Collapse": the Warden smashes the east support wall and charges into the Brood Throat (the cavern behind begins to collapse); it fights from the front near the exit while the collapse pushes the player toward it. Attacks: charge along the throat (14 m/s, 1.5 s telegraph, 56 m wide lane: dodge by rolling), acid spit volleys (5 lanes), stalactite drops, slabs falling at the collapse front.
- Collapse stages (Brood Throat): C1 at 50 percent HP, the throne cavern west half and dais collapse; live zone about 250 m x 56 m. C2 at 35 percent: the first 70 m of the throat collapse; live zone about 120 m x 56 m. C3 at 20 percent: collapse reaches 60 m from the exit; live zone about 60 m x 44 m (the side ribs fall). Each stage: 3 s dust telegraph, then the front advances at 1.5 m/s; the player stays ahead of it; the Warden's weak back is shown when it charges and misses.
- Camera notes: boss camera +20 percent zoom-out (about 36x22 m), offset to the Warden, never losing Kai; in the throat the camera looks ahead 8 m toward the exit and shows the collapse dust behind; the 56 m width means a wide frame, not a corridor; an edge arrow marks the collapse front.
- Boss vs player: 6 m/s run; Warden 7 m/s walk, 14 m/s charge; the throne cavern shortest crossing is 95 m.

## Dressing plan (counts of kit pieces per area; dense target about 25-35 pieces per 1000 m2 of area outline)

| Piece | A1 | A2 | A3 | A4 | A5 | A6 | A7 | A8 | A9 | A10 | A11 | Total |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Alien_Flower_Glow | 10 | 14 | - | - | - | - | - | - | - | - | - | 24 |
| Bones_Small | 9 | 10 | 10 | 8 | 10 | 11 | 7 | 8 | 6 | 6 | 6 | 91 |
| Checkpoint_Workbench | 1 | - | 1 | - | - | 0 | - | 1 | - | - | - | 3 |
| Ember_Orb | - | - | 1 | - | - | - | 1 | 1 | - | - | - | 3 |
| Floodlight_Post | 2 | - | 1 | - | - | - | - | 1 | 1 | 0 | - | 5 |
| Ground_Patch_A | 10 | 11 | 11 | 9 | 8 | 13 | 8 | 10 | 6 | 7 | 7 | 100 |
| Ground_Patch_C | 8 | 9 | 8 | 7 | 6 | 10 | 6 | 7 | 5 | 5 | 5 | 76 |
| Hive_Acid_Pool_Decal [new] | - | - | - | - | - | - | - | - | - | 3 | 2 | 5 |
| Hive_Bone_Bridge_12m [new] | - | - | - | - | - | - | 6 | - | - | - | - | 6 |
| Hive_Bone_Bridge_Rail [new] | - | - | - | - | - | - | 12 | - | - | - | - | 12 |
| Hive_Bone_Platform_12 [new] | - | - | - | - | - | - | 4 | - | - | - | - | 4 |
| Hive_Bone_Ramp_8m [new] | - | - | - | - | - | - | 5 | - | - | - | - | 5 |
| Hive_Brood_Sac [new] | - | - | - | - | 3 | 7 | - | - | - | - | - | 10 |
| Hive_Cavern_Edge_A [new] | 6 | 6 | 7 | 6 | 6 | 8 | 4 | 6 | 5 | 5 | 5 | 64 |
| Hive_Cavern_Edge_B [new] | 6 | 6 | 7 | 6 | 6 | 8 | 4 | 6 | 5 | 5 | 5 | 64 |
| Hive_Cavern_Edge_Corner_In [new] | 3 | 2 | 3 | 2 | 2 | 3 | 2 | 2 | 2 | 2 | - | 23 |
| Hive_Cavern_Edge_Corner_Out [new] | 3 | 2 | 3 | 2 | 2 | 3 | 2 | 2 | 2 | 2 | - | 23 |
| Hive_Cavern_Edge_Low [new] | 11 | 13 | 13 | 10 | 9 | 15 | 9 | 11 | 7 | 8 | 7 | 113 |
| Hive_Cavern_Pillar [new] | 2 | 3 | 4 | 3 | 4 | - | - | 11 | 2 | 4 | - | 33 |
| Hive_Chasm_Edge [new] | - | - | - | - | - | - | 9 | - | - | - | - | 9 |
| Hive_Chasm_Floor_Tile_Glow [new] | - | - | - | - | - | - | 10 | - | - | - | - | 10 |
| Hive_Choke_Rib_Gate [new] | - | - | 1 | - | 1 | - | - | 1 | - | - | - | 3 |
| Hive_Egg_Chamber_Cluster [new] | - | - | - | - | - | 10 | - | - | - | - | - | 10 |
| Hive_Egg_Cluster | - | 4 | 7 | 5 | - | 10 | - | - | - | - | - | 26 |
| Hive_Egg_Large [new] | - | - | - | - | - | 15 | - | - | - | - | - | 15 |
| Hive_Exit_Maw [new] | - | - | - | - | - | - | - | - | - | - | 1 | 1 |
| Hive_Flesh_Door_Large [new] | - | - | - | 2 | - | - | - | 1 | 1 | - | - | 4 |
| Hive_Flesh_Door_Small [new] | 1 | - | - | - | 1 | - | - | - | - | - | - | 2 |
| Hive_Floor_Tile_Flesh [new] | 43 | 48 | 48 | 38 | 35 | 55 | 35 | 41 | 27 | 30 | 28 | 428 |
| Hive_Glow_Fungus_Cluster [new] | 28 | 31 | 31 | 25 | 12 | 36 | 23 | 26 | 18 | 19 | 18 | 267 |
| Hive_Heart_Cord [new] | 3 | - | - | 9 | 2 | - | - | 9 | - | - | - | 23 |
| Hive_Heart_Node [new] | 1 | - | - | 3 | 1 | - | - | 3 | - | 4 | - | 12 |
| Hive_Membrane_Drape [new] | 3 | - | 6 | - | - | - | - | 4 | - | - | - | 13 |
| Hive_Membrane_Wall [new] | - | 2 | - | 2 | - | 3 | - | - | 3 | - | - | 10 |
| Hive_Mouth_Maw_Arch [new] | 1 | - | - | - | - | - | - | - | - | - | - | 1 |
| Hive_Nest_Mound [new] | - | - | - | - | - | 2 | - | - | - | - | - | 2 |
| Hive_Passage_Arch [new] | - | 1 | - | - | - | - | - | - | - | - | - | 1 |
| Hive_Pod_Cluster [new] | - | - | 20 | - | - | 5 | - | - | - | - | - | 25 |
| Hive_Pod_Small [new] | 6 | 13 | 23 | 7 | - | - | 4 | 4 | 3 | - | - | 60 |
| Hive_Pod_Tall | 4 | - | 11 | 5 | - | - | - | - | - | - | - | 20 |
| Hive_Spawn_Hole [new] | - | - | - | - | - | 5 | - | - | - | - | - | 5 |
| Hive_Stalagmite_Small [new] | 25 | 28 | 28 | 23 | 16 | 33 | 21 | 24 | 16 | 18 | 17 | 249 |
| Hive_Stalagmite_Tall [new] | - | 7 | - | - | 14 | - | 4 | 5 | - | - | - | 30 |
| Hive_Tendrils | 4 | 6 | 6 | 6 | - | 7 | 3 | - | - | - | - | 32 |
| Hive_Tunnel_Collapse_Slab [new] | - | - | - | - | - | - | - | - | - | 6 | 3 | 9 |
| Hive_Tunnel_Rubble_Heap [new] | 1 | - | - | - | - | - | - | - | - | 3 | 3 | 7 |
| Hive_Tunnel_Support_Rib [new] | - | - | - | - | - | - | - | - | - | 3 | 7 | 10 |
| Hive_Vein_Floor_Tile_A [new] | 25 | 37 | 28 | 23 | 5 | 33 | 21 | 24 | 11 | 12 | 8 | 227 |
| Hive_Vein_Floor_Tile_B [new] | 20 | 34 | 23 | 18 | 16 | 26 | 17 | 17 | 13 | 12 | 13 | 209 |
| Hive_Vein_Floor_Tile_C [new] | - | 20 | - | 16 | - | - | - | - | - | - | - | 36 |
| Hive_Vein_Junction [new] | - | 2 | - | - | - | - | - | - | - | - | - | 2 |
| Hive_Warden_Cover_Chitin_Slab [new] | - | - | - | - | - | - | - | - | - | 6 | - | 6 |
| Hive_Warden_Dais [new] | - | - | - | - | - | - | - | - | - | 1 | - | 1 |
| Lyra_Camp_Props [new] | - | - | - | - | - | - | - | - | 1 | - | - | 1 |
| Lyra_Field_Recorder [new] | - | - | - | - | - | - | 1 | - | - | - | - | 1 |
| Lyra_Helmet [new] | - | - | - | - | - | 1 | - | - | - | - | - | 1 |
| Pebbles_Cluster | 40 | 46 | 45 | 36 | 33 | 52 | 33 | 38 | 26 | 28 | 27 | 404 |
| Plateau_Rock_8x8 | - | - | 4 | - | - | - | - | - | - | - | - | 4 |
| Ramp_Rock_8m | - | - | 6 | - | - | - | - | - | - | - | - | 6 |
| Rock_Small_A | 28 | 31 | 31 | 25 | 23 | 36 | 23 | 26 | 18 | 19 | 18 | 278 |
| Rock_Small_B | 23 | 26 | 25 | 20 | 18 | 29 | 19 | 22 | 15 | 16 | 15 | 228 |
| Spore_Vent | 4 | 4 | - | - | - | - | - | - | - | - | - | 8 |
| Supply_Crate | - | - | - | - | - | - | - | - | 1 | - | - | 1 |
| **All pieces** | 331 | 416 | 412 | 316 | 233 | 436 | 293 | 311 | 194 | 224 | 195 | 3361 |
| Est. tris (budget x count) | 65k | 75k | 91k | 63k | 46k | 88k | 60k | 59k | 37k | 44k | 37k | 670k |

Pieces that only live in secrets (Memory_Shard, Ember_Orb, Scrap caches as Supply_Crate) are counted in the table or the JSON secrets list. Maze wall pieces (Hive_Maze_Wall_*) are used only inside B1-B6 (about 12 pieces each, listed in the JSON branch notes, not in the area totals). Branch interiors get 1.5x the density of their area. Est. tris is count x piece budget, an upper bound per zone (Unity streams one area at a time).

## Boundaries and backdrop
- Playable region = union of area outlines + 24 m capsule round the main path + branch capsules (r 18-22 m). Invisible colliders on that edge; visible blockers (Hive_Cavern_Edge pieces, stalagmite groves, membrane walls, pillar ranks, chasm lips) sit within 8 m of the collider so nothing feels like an invisible wall. The camera sees 15 m beyond the player, so finished terrain continues >= 60 m past every collider.
- Inside the S-zigzag: the Hive Rock Mass (centre [200, -650], r 120 m): impassable dense organic rock and mounds; soft inner boundary.
- Outside: Backdrop_Hive_Rock_Tile_32 grid on every tile within 130 m of the playable region (about 828 tiles, load per zone), then a far ground plane; 33 Backdrop_Hive_Mound_A/B placed 150+ m out (JSON `backdrop.mesas`); Backdrop_Hive_Wall_Segment ring ellipse centre [224, -631], radii [1160, 715] m rotated -65 deg, about 373 segments, double layer, always >= 200 m from the path.
- Fog: colour #123023, start 25 m, end 150 m, far plane 220 m; heavier in the darkness zones (start 12 m) and the chasm (a glowing haze); no sky and no ceiling are rendered: a dark green gradient and a vignette hide the top; the camera never sees past the cavern edges. No black void anywhere the camera can reach (chasm floor and cavern floors are finished terrain).

## Flow-field areas (grid must cover the whole nav box; 2 m cells suggested)
| Area | Centre | Half-extents | Grid cells (2 m) |
|---|---|---|---|
| A1 | [40, -40] | [80, 70] | 80x70 (5600) |
| A2 | [260, -115] | [85, 70] | 85x70 (5950) |
| A3 | [410, -310] | [70, 90] | 70x90 (6300) |
| A4 | [260, -430] | [80, 65] | 80x65 (5200) |
| A5 | [85, -485] | [75, 65] | 75x65 (4875) |
| A6 | [-105, -625] | [85, 85] | 85x85 (7225) |
| A7 | [30, -760] | [75, 65] | 75x65 (4875) |
| A8 | [245, -850] | [80, 70] | 80x70 (5600) |
| A9 | [420, -930] | [65, 60] | 65x60 (3900) |
| A10 | [565, -1000] | [70, 60] | 70x60 (4200) |
| A11 | [740, -1055] | [100, 50] | 100x50 (5000) |
| B1 (pocket) | [210, -165] | [50, 75] | 50x75 (3750) |
| B2 (pocket) | [350, -320] | [75, 45] | 75x45 (3375) |
| B3 (pocket) | [255, -490] | [50, 75] | 50x75 (3750) |
| B4 (pocket) | [105, -540] | [50, 70] | 50x70 (3500) |
| B5 (pocket) | [-55, -645] | [65, 60] | 65x60 (3900) |
| B6 (pocket) | [15, -815] | [55, 70] | 55x70 (3850) |

One grid is loaded at a time (switch when the player crosses into the next area box; boxes of neighbours overlap only in connector passages, which have no encounters). The side maze branches B1-B6 have pocket grids when their maze extends past the parent nav box (listed above). A10 and A11 are separate grids; the phase 2 hand-off happens at the Warden's charge into the throat. The loop L1 has no encounters (enemies leash). Flesh doors are navmesh blockers until opened (the flow field treats the door cells as walls and updates on open); the Carapace chokes have 10-12 m of free width.

## kitNeeds (new biome pieces; CraterKit lacks them)
Reuse from CraterKit (no new art): Hive_Pod_Tall, Hive_Egg_Cluster, Hive_Tendrils, Spore_Vent, Alien_Flower_Glow, Alien_Skeleton_Big, Bones_Small, Rock_Small_A/B/C, Pebbles_Cluster, Ground_Patch_A/B/C, Ramp_Rock_8m, Plateau_Rock_8x8, Rock_Spire_Tall, Checkpoint_Workbench, Floodlight_Post, Supply_Crate, Memory_Shard, Ember_Orb, the Critter_* wildlife (cave variants by colour).

New hive-kit pieces the Blender agent builds (CraterKit lacks them): low-poly flat shaded, ART_SPEC materials only (Hive_Flesh, Carapace_Plate, Glow_Green, Glow_Spore, Glow_Weak, Alien_Pale for bone, Ground_Dark); origin at ground centre; rigged pieces (doors, heart node, eggs) follow the rig rules (Armature, named clips, 30 fps); Gibs `_Gibs.fbx` for Hive_Tunnel_Collapse_Slab and Hive_Tunnel_Support_Rib (each gib <= 80 tris). Budgets follow CraterKit: props <= 200, scatter <= 450, walls/pillars <= 600, big set pieces <= 800, backdrop <= 800.

| Piece | Group | Size w x d x h (m) | Tris (budget) | Qty in chapter | Notes |
|---|---|---|---|---|---|
| Hive_Cavern_Edge_A | edges | 12 x 6 x 7 | 600 | 64 | organic rock lip, readable top-down by a lit rim edge and a dark outer face; the ceiling is never modelled; Hive_Flesh + Ground_Dark |
| Hive_Cavern_Edge_B | edges | 12 x 7 x 9 | 600 | 64 | taller variant with an overhang lip and a vein stripe |
| Hive_Cavern_Edge_Corner_In | edges | 12 x 12 x 8 | 600 | 23 | inner corner |
| Hive_Cavern_Edge_Corner_Out | edges | 12 x 12 x 8 | 600 | 23 | outer corner |
| Hive_Cavern_Edge_Low | edges | 10 x 4 x 1.5 | 300 | 113 | low rib skirt in front of the edge, kite-blocking but shots pass over (<= 1.5 m) |
| Hive_Cavern_Pillar | edges | 4 x 4 x 8 | 400 | 33 | organic column, roll-behind point for Carapaces; also used in tall ranks at cavern rims |
| Hive_Stalagmite_Tall | edges | 3 x 3 x 7 | 300 | 30 | tall stalagmite grove piece, 2 variants |
| Hive_Stalagmite_Small | edges | 1.5 x 1.5 x 2.2 | 150 | 249 | small stalagmite for scatter |
| Hive_Passage_Arch | edges | 40 x 8 x 10 | 600 | 1 | wide (36-40 m) passage frame between caverns, an arch lip not a tunnel |
| Hive_Choke_Rib_Gate | edges | 12 x 6 x 6 | 500 | 3 | pair of ribs that shape a 10-12 m wide Carapace choke (K1-K3) |
| Hive_Maze_Wall_Straight | maze | 8 x 1.5 x 2.5 | 200 | - | low flesh-rib wall for the six side-branch mazes only |
| Hive_Maze_Wall_Corner | maze | 8 x 8 x 2.5 | 200 | - | corner of the maze wall |
| Hive_Maze_Wall_T | maze | 8 x 8 x 2.5 | 250 | - | T junction of the maze wall |
| Hive_Mouth_Maw_Arch | edges | 24 x 10 x 12 | 800 | 1 | the burrow maw the player arrives through, sealed by rubble |
| Hive_Exit_Maw | edges | 24 x 10 x 12 | 800 | 1 | exit maw at the end of the throat with a Glow_White daylight face |
| Hive_Flesh_Door_Large | doors | 24 x 4 x 6 | 800 | 4 | BREATHING flesh door: 3 leaves; rigged, Armature with clips Breathe (loop 6 s, scale +-3 percent), Open (1.2 s), Close; Hive_Flesh, vein seams Glow_Green |
| Hive_Flesh_Door_Small | doors | 8 x 3 x 4 | 500 | 2 | small breathing door in a 24 m neck, same clips |
| Hive_Heart_Node | doors | 1.2 x 1.2 x 1.6 | 300 | 12 | HEART NODE: a pulsing heart on a stalk, Glow_Weak, rigged clips Beat (loop 1 s) and Pop (6 frames), socket for the cord and a hit socket; 3 pulse states by progress |
| Hive_Heart_Cord | doors | 6 x 0.5 x 0.3 | 100 | 23 | vein cord linking a node to its door, modular (straight and bend) and glowing when active |
| Hive_Membrane_Wall | membranes | 8 x 0.6 x 5 | 300 | 10 | translucent veined membrane sheet (alpha in Unity), hides dead ends and cavern edges |
| Hive_Membrane_Drape | membranes | 6 x 0.5 x 6 | 250 | 13 | hanging veil piece for rims and the Pod Gallery |
| Hive_Pod_Small | pods | 1.5 x 1.5 x 1.8 | 150 | 60 | small glowing pod, 2 variants (some hold dim shapes) |
| Hive_Pod_Cluster | pods | 4 x 4 x 2.2 | 300 | 25 | cluster of 5 pods for the Pod Gallery walls |
| Hive_Egg_Large | pods | 3 x 3 x 3.5 | 250 | 15 | large pulsing egg on a stalk, hatch animation Hatch (0.6 s) |
| Hive_Egg_Chamber_Cluster | pods | 8 x 8 x 4 | 450 | 10 | cluster of 6 large eggs for the Egg Chamber walls |
| Hive_Nest_Mound | pods | 12 x 12 x 3 | 600 | 2 | central nest mound with a bone ledge for the helmet |
| Hive_Brood_Sac | pods | 2 x 2 x 1 | 120 | 10 | floor sac, Stalker and Crawler spawn marker with burst clip |
| Hive_Spawn_Hole | pods | 3 x 3 x 0.5 | 100 | 5 | ground hole for burrowers and crawlers with a wet rim |
| Hive_Floor_Tile_Flesh | floors | 8 x 8 x 0.2 | 80 | 428 | neutral flesh floor patch |
| Hive_Vein_Floor_Tile_A | floors | 8 x 8 x 0.2 | 120 | 227 | glowing vein floor, straight channels |
| Hive_Vein_Floor_Tile_B | floors | 8 x 8 x 0.2 | 120 | 209 | glowing vein floor, Y-branch |
| Hive_Vein_Floor_Tile_C | floors | 8 x 8 x 0.2 | 120 | 36 | glowing vein floor, ring and node junction |
| Hive_Vein_Junction | floors | 6 x 6 x 0.4 | 150 | 2 | vein hub with a pulsing core (the delta hub) |
| Hive_Glow_Fungus_Cluster | floors | 1.5 x 1.5 x 1 | 100 | 267 | light island piece for darkness zones, Glow_Green + Glow_Spore |
| Hive_Bone_Bridge_12m | bone | 12 x 28 x 1.5 | 700 | 6 | 12 m wide bone bridge span, readable edge; 2 variants |
| Hive_Bone_Bridge_Rail | bone | 12 x 0.4 x 1.2 | 150 | 12 | bone rail with Glow_Spore beads (recorder socket) |
| Hive_Bone_Platform_12 | bone | 12 x 12 x 1.5 | 500 | 4 | bone platform for mid-bridge fights |
| Hive_Bone_Ramp_8m | bone | 8 x 12 x 2 | 400 | 5 | bone ramp (use beside Ramp_Rock_8m) |
| Hive_Chasm_Edge | bone | 16 x 6 x 6 | 600 | 9 | chasm lip with a finished glowing wall |
| Hive_Chasm_Floor_Tile_Glow | bone | 16 x 16 x 0.5 | 120 | 10 | glowing chasm floor 30 m below, no void |
| Hive_Tunnel_Collapse_Slab | boss | 12 x 8 x 4 | 300 | 9 | falling roof slab, animation Collapse; _Gibs with 6 chunks of 80 tris |
| Hive_Tunnel_Rubble_Heap | boss | 12 x 8 x 3 | 400 | 7 | rubble heap that fills collapsed sections and seals the mouth |
| Hive_Tunnel_Support_Rib | boss | 10 x 2 x 10 | 500 | 10 | support rib that the Warden smashes in phase 2; _Gibs with 6 chunks |
| Hive_Warden_Dais | boss | 24 x 24 x 3 | 500 | 1 | raised throne dais with 4 pillar sockets |
| Hive_Warden_Cover_Chitin_Slab | boss | 4 x 1.2 x 1.1 | 200 | 6 | waist-high chitin cover slab (<= 1.1 m) |
| Hive_Acid_Pool_Decal | boss | 5 x 5 x 0.05 | 60 | 5 | flat acid pool, Glow_Green |
| Lyra_Helmet | story | 0.35 x 0.35 x 0.3 | 100 | 1 | Lyra's helmet: visor cracked, name stencil, strap cut clean (nothing else); interact anchor |
| Lyra_Field_Recorder | story | 0.4 x 0.3 x 0.3 | 100 | 1 | field recorder wedged in the bone rail (log trigger) |
| Lyra_Camp_Props | story | 4 x 4 x 1.2 | 300 | 1 | bedroll, burnt-out lamp and a crate (Glow_Spore lamp), three weeks old |
| Backdrop_Hive_Rock_Tile_32 | backdrop | 32 x 32 x 6 | 400 | 828 | dark fleshy rock plain tile, non-walkable |
| Backdrop_Hive_Mound_A | backdrop | 60 x 50 x 40 | 800 | 33 total with B | big organic mound for the outer mass |
| Backdrop_Hive_Mound_B | backdrop | 80 x 60 x 30 | 800 | - | long organic ridge |
| Backdrop_Hive_Wall_Segment | backdrop | 16 x 8 x 30 | 600 | 373 | outer organic wall ring segment, double layer |

53 new pieces. Total of one of each new piece is about 19k triangles. Cavern edges must read top-down: a bright rim edge and a darker outer face, not a ceiling. Materials per mesh <= 4.

## Known limits
- Heights are targets for the greybox, not measured. Piece counts and tri budgets are design targets, not checked against the actual Blender export. Readability of the cavern edge from the top-down camera (rim light vs dark face) needs a greybox test. The darkness zones and the Stalker lunge timing are tuned by play-test. The Warden phase numbers, collapse speed (1.5 m/s) and door node re-close rule are placeholders.
