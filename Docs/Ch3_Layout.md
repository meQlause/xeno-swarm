# Ch3 "Spore Marsh" - Level Layout

Pure design; machine-readable twin: `Ch3_Layout.json`, map: `Ch3_Layout.png`. Units metres, Unity axes (x right, z forward/north, y up), chapter start at the origin of its own scene. All positions are [x, z].

## Overview
- Main path: **2108 m** along the polyline (22 waypoints), about 6 min of pure running at 6 m/s; with 13 encounters, a boss, secrets, puzzles, voices and story beats 22-32 min. The path winds counter-clockwise around the central toxic lake: north-east through the fungus wood, up the east marsh and the north spore fields, down the west side and out on a pier to the lake heart; 4 turns of 45-80 degrees plus gentle bends.
- 8 open areas (60-150+ m across, firm islands in the marsh) joined by 100 m wide marsh fields (50 m radius capsule round the path); boardwalks (520 m) cross the toxic channels; the only narrow place is the 110 m pier to the arena.
- 4 side branches (B1-B4 and the required beacon isle R1), 1 optional loop (L1), 13 encounters (14 to 36 enemies: Crawler, Spitter, Burrower, Sporeling) plus the boss, 4 checkpoints, 7 height changes, 10 landmarks.
- Lighting profile: sickly green fog, no sun; bioluminescent mushrooms, spore pods and lanterns; thick fog with short sight (20-45 m); flashlight cone important; cyan only for human tech (beacon).
- Guidance: glow lines (Lantern Cap, boardwalk lanterns, beacon blink, lake-heart pulse), boardwalk planks lit faintly, hills that rise above the fog (Great Stump, Heron Rise), and Lyra's voice (a lure, not a guide).
- Fog rule: enemies are seen only when closer than the sight range; Sporelings drift in swarms and burst into poison clouds; Spitters stand on hummocks; Burrowers erupt from mud.
- Hidden-twist notes: the voice and the final flashlight are the real Lyra and her call, but are read as hive lures and later as hope; Kai's shouts are never answered (fog and distance); no line says Kai is dead; the ring is shown as hers and he fears the worst for her.

## Areas (in sequence)
| # | Name | Centre | Size (w x d) | Ground y | Path s range (m) | Nav box centre / half-extents |
|---|---|---|---|---|---|---|
| A1 | Landing Hummock | [50.0, 50.0] | 140 x 120 (rot 0 deg) | +0 (rim +3) | 10-140 | [49, 52] / [85, 70] |
| A2 | Fungus Wood Verge | [227.9, 194.3] | 150 x 130 (rot 20 deg) | +3 (rim +5) | 250-390 | [222, 195] / [90, 80] |
| A3 | Reed Flats | [289.2, 459.1] | 150 x 120 (rot 0 deg) | -1 (rim +2) | 560-680 | [305, 485] / [105, 100] |
| A4 | Great Cap Grove | [294.7, 726.4] | 150 x 140 (rot 0 deg) | +2 (rim +8) | 830-970 | [277, 740] / [110, 95] |
| A5 | Wreck Shallows | [180.9, 968.6] | 150 x 120 (rot 0 deg) | -1 (rim +2) | 1110-1240 | [158, 998] / [115, 100] |
| A6 | North Spore Fields | [-42.1, 1046.5] | 160 x 120 (rot 0 deg) | +1 (rim +7) | 1340-1500 | [-77, 1045] / [130, 75] |
| A7 | Drowned Wood | [-249.5, 854.0] | 150 x 130 (rot 35 deg) | -1 (rim +2) | 1660-1830 | [-249, 856] / [85, 80] |
| A8 | Lake Heart (Myco Mother arena) | [-0.3, 800.0] | 150 x 130 (rot 0 deg) | +2 (rim +4) | 1960-2110 | [-3, 800] / [90, 80] |

Connector fields (broad open ground, rock fields on the flanks, dressed like a thinner version of the neighbours): A1-A2 s 140-250, A2-A3 s 390-560, A3-A4 s 680-830, A4-A5 s 970-1110, A5-A6 s 1240-1340, A6-A7 s 1500-1660, A7-A8 s 1830-1960

### A1 Landing Hummock
- Mood / light: Sickly green dusk, the sky a smear of teal; fog is thin here (sight ~45 m) and gets thicker with every step; air hums with drifting spores.
- Memorable: The canyon exit opens onto a firm mud hummock ringed by reeds and the first small mushroom clusters; a wall of fog stands 40 m out in every direction, the first sign that the world is closing in.
- Light sources: Kai's flashlight cone (strongest here, then it fights the fog), Glow_Spore motes, 1 Floodlight_Post on a leaning crate (last human light), Glow_Green drip on the first pods.
- Living world: 5 Critter_Skitter in the reeds, 1 Critter_Flyer flock (6) of marsh moths, 10 Critter_Floater (fireflies), reeds and moss swaying, gentle frog-like croaks from the dark, ripples on the water edge.
- Boundaries: West and south: dense reed beds, a mud bank and Cliff_Low rubble at the canyon mouth; north and east: tall Reed_Bed and Mushroom_Medium thickets 55+ m from the line; beyond the fog the marsh continues as backdrop tiles and mushroom silhouettes.
- Flow-field nav bounds: centre [49, 52], half-extents [85, 70]

### A2 Fungus Wood Verge
- Mood / light: Deep green-black, amber and green glow of mushroom gills under a ceiling of caps; fog ~35 m; spores hang like snow; wonder with unease.
- Memorable: The edge of a giant fungus forest: caps 10-14 m wide form a canopy, light shafts of Glow_Spore filter down, and the Lantern Cap (a huge amber-glowing mushroom) guides the way. The first Sporelings drift between stalks.
- Light sources: Glow_Spore amber from mushroom gills and Spore_Pod_Glow, Glow_Green on Hive_Pod_Tall, the Lantern Cap pulse (landmark), 2 Floodlight_Post (dying), flashlight.
- Living world: 8 Critter_Skitter between stalks, 2 Critter_Flyer flocks (8) circling the Lantern Cap, 20 Critter_Floater (spore sparks), moss veils swaying, soft popping of pods, distant calls.
- Boundaries: Dense Mushroom_Giant wall 3-deep with Mushroom_Shelf_Bracket and Alien_Bush undergrowth on the west and north; east: Marsh_Hummock banks sliding into water; south: reed beds. The forest continues as backdrop.
- Flow-field nav bounds: centre [222, 195], half-extents [90, 80]

### A3 Reed Flats
- Mood / light: Cold green-grey and quiet, mist on black water, fog ~28 m; reeds close in and the boardwalks glow faintly; every step sounds wet.
- Memorable: A broad flat of firm islands (50-100 m across) divided by toxic channels: BW1 and BW2 boardwalks, 6 m wide with 12 m platforms, link them. Falling in costs HP; the shallows are walkable but burn.
- Light sources: Toxic_Water_Plane green glow (low emission), Pier_Lamp_Post lanterns on the boardwalks (Glow_Orange), Lily_Pad_Glow_Cluster, Glow_Spore pods, flashlight.
- Living world: 6 Critter_Skitter on the islands, 2 Critter_Flyer flocks (10) low over the reeds, 15 Critter_Floater, ripples, 1 Critter_Grazer silhouette wading 90 m away in the fog (docile), water bubbles popping.
- Boundaries: Toxic water channels and deep pools all around (edged by Water_Bank_Edge and Reed_Bed_Tall), mushroom thickets 60+ m off the line; no wall anywhere, the water and reeds are the soft boundary.
- Flow-field nav bounds: centre [305, 485], half-extents [105, 100]

### A4 Great Cap Grove
- Mood / light: Dark teal-green with warm gold gill light, spores falling like slow rain, fog ~25 m; towering giants hide the sky; reverent and dangerous.
- Memorable: The tallest mushrooms of the marsh (Mushroom_Giant_A, 16 m) form a cathedral around the Great Stump (a 24 m wide cut stump, +5 m): its top rises above the fog layer and reveals the glow of the lake heart; CP1 sits at its foot.
- Light sources: Great Stump top (clear air, moonlit), Glow_Spore gills and Spore_Pod_Glow carpets, Hive_Pod_Tall, 1 Floodlight_Post (last human light) at CP1, flashlight beams catch falling spores.
- Living world: 10 Critter_Skitter in the undergrowth, 3 Critter_Flyer flocks (12) above the caps, 25 Critter_Floater, spore showers when the player runs under a cap, moss veils, 1 Critter_Grazer far in the grove (> 90 m).
- Boundaries: West and north: a 3-deep wall of Mushroom_Giant with Alien_Bush undergrowth; east: Reed_Bed and marsh banks, then water; south: Marsh_Hummock banks and a toxic channel. The grove continues as backdrop silhouettes.
- Flow-field nav bounds: centre [277, 740], half-extents [110, 95]

### A5 Wreck Shallows
- Mood / light: Grey-green mist over black water, cyan beacon glints, fog ~22 m; the wrecks of old survey skiffs rot in the shallows; cold and hushed.
- Memorable: A shallow bay where research skiffs sank (Sunken_Wreck_Hull_Large); the main line must cross a 45 m toxic gap on a sunken pier (BW4) that the Research_Beacon on Beacon Isle can raise; wading across is possible but costs HP.
- Light sources: Research_Beacon (Glow_Cyan/Glow_White, pulses; blinks faster when powered), Research_Sample_Marker lights, Glow_Cyan mist glow, Lily_Pad_Glow_Cluster, 2 Pier_Lamp_Post, flashlight.
- Living world: 6 Critter_Skitter on the wrecks, 2 Critter_Flyer flocks (8) circling the beacon, 15 Critter_Floater, bubbles from the sunken hulls, hull creaking, 1 Critter_Grazer silhouette crossing the shallows.
- Boundaries: West and east: toxic open water with Reed_Bed and Marsh_Dead_Tree rims; north: thicket and mushroom wall; south: hummock banks. Everything is shallow water or reed, no cliff.
- Flow-field nav bounds: centre [158, 998], half-extents [115, 100]

### A6 North Spore Fields
- Mood / light: Thickest fog of the marsh (sight ~20 m), sickly yellow-green, glowing pods like lanterns in a white wall, Lyra's voice strongest here; dread and longing.
- Memorable: A broad field of spore pods and mid-size mushrooms; Heron Rise (+6 m) lifts you above the fog for one breath; the wedding-ring mushroom (Fungus_Ring_Perch) hides in a hollow just north of the line.
- Light sources: Spore_Pod_Glow lantern fields (Glow_Spore), Glow_Green gills, 1 Research_Sample_Marker line, flashlight cone nearly useless in the thick fog, 2 Floodlight_Post.
- Living world: 6 Critter_Skitter, 2 Critter_Flyer flocks (6), 25 Critter_Floater (dense), spore bursts popping, Lyra's voice from shifting directions, the sound of water everywhere, 1 Critter_Grazer far off.
- Boundaries: North: dense Mushroom_Giant wall and Cliff_Low hills; south: Reed_Bed and the lake's north bank; west and east: thickets. Heron Rise is a low Cliff_Wall hill; fog hides the rest, backdrop silhouettes behind.
- Flow-field nav bounds: centre [-77, 1045], half-extents [130, 75]

### A7 Drowned Wood
- Mood / light: Black water and bone-pale dead trees under a green-grey fog (sight ~25 m), cold blue-green light from the lake, mournful; the voice comes from everywhere at once.
- Memorable: A flooded forest of dead trees: BW5, a long boardwalk, winds between trunks; at its end the Ferry Landing (CP3) and the lit pier to the lake heart. The lake's glow pulses through the trees.
- Light sources: Pier_Lamp_Post lanterns along BW5 and BW6 (Glow_Orange), Lily_Pad_Glow_Cluster, the Lake Heart pulse (Glow_Spore) in the fog, 2 Floodlight_Post at the landing, flashlight.
- Living world: 8 Critter_Skitter on the roots, 2 Critter_Flyer flocks (10), 15 Critter_Floater, water ripples, trees creaking, 1 Critter_Grazer silhouette in the shallows, drips and distant calls.
- Boundaries: Toxic water all round with Marsh_Dead_Tree walls and Reed_Bed_Tall; thickets on the land side; the lake itself (finished water plane with bank pieces) to the east. No cliff, soft water edges.
- Flow-field nav bounds: centre [-249, 856], half-extents [85, 80]

### A8 Lake Heart (Myco Mother arena)
- Mood / light: Green-gold glow under a bank of fog, spore rain, the sound of the water and a slow breathing pulse; the sky is hidden until the fight ends.
- Memorable: A round island (124 m across, +2 m) in the middle of the toxic lake with the Myco Mother rooted at its heart; a 110 m pier leads in from the west; when the Mother dies the fog parts and the real Lyra stands on the far south shore with a flashlight.
- Light sources: Myco core Glow_Spore pulse, Glow_Weak on the cap lobes, Spore_Pod_Big glow, 4 Pier_Lamp_Post at the island, Lyra's flashlight (after the fight), flashlight.
- Living world: Sporelings stream from the pods, Critter_Floater (30) spiral in the glow, ripples from rising roots, water slaps, no wildlife (it fled): the silence is the tell.
- Boundaries: Toxic lake on every side beyond the 8 m island bank (Water_Bank_Edge ring) with fog and finished water plane to the horizon; the south shore (Lyra) and the other banks are visible only after the fog parts; backdrop hills and silhouettes beyond.
- Flow-field nav bounds: centre [-3, 800], half-extents [90, 80]

## Main path waypoints
(0,0), (80,60), (180,95), (245,175), (235,270), (290,340), (270,425), (315,505), (290,595), (305,685), (280,785), (240,880), (180,970), (100,1030), (0,1060), (-100,1040), (-190,980), (-250,890), (-260,810), (-110,800), (0,800), (70,820)

Turns at waypoints (deg, + = left): -18, 32, 45, -44, 51, -43, 45, -25, 23, 9, 11, 19, 20, 28, 22, 23, 27, 93, 4, 16.

## Height changes (all walked, none are cliffs)
| ID | Where | Position | What |
|---|---|---|---|
| H1 | Wood ridge (A2) | [240.7, 215.7] | ramp up 0 to +3 over 50 m onto the fungus ridge, 3 Ramp_Rock_8m abreast (24 m); vantage at the top reveals the Lantern Cap (amber glow) through a fog gap (path s 330-380) |
| H2 | Reed descent (A2/A3) | [278.2, 390.1] | ramp down +3 to -1 over 50 m, 3 abreast; the first boardwalk glows below (path s 520-570) |
| H3 | Great Stump climb (A4) | [297.1, 716.7] | ramp up -1 to +5 over 60 m, 3 abreast, onto Mushroom_Stump_Great (24 m wide); the top is above the fog layer: vantage reveals the lake-heart glow and the Myco silhouette (path s 860-920) |
| H4 | Stump descent (A4/A5) | [278.2, 789.2] | ramp down +5 to -1 over 50 m, 3 abreast; CP1 at the foot (path s 940-990) |
| H5 | Sunken pier (A5) | [107.7, 1024.2] | BW4 deck at -1.5 m (submerged until the Research_Beacon is activated), rises to 0 over 6 s; wading the 45 m gap instead costs ~50 HP (path s 1235-1290) |
| H6 | Heron Rise (A6) | [-33.3, 1053.3] | ramp up -1 to +6 over 70 m, 3 abreast, low hill above the fog; vantage reveals the whole lake bank and the lake-heart glow; Lyra's voice is loudest here (path s 1370-1440) |
| H7 | Island ramp (A7/A8) | [-55.3, 800.0] | pier ramp up -1 to +2 onto the island over 40 m, 4 abreast; the arena lies below the fog layer (path s 1950-2000) |

Ground y along the path: s0:0, s330:0, s380:3, s520:3, s570:-1, s860:-1, s920:5, s940:5, s990:-1, s1370:-1, s1440:6, s1480:6, s1530:1, s1950:-1, s2000:2, s2105:2. Vantage points (above the fog layer +3.5 m): wood ridge (H1) reveals the Lantern Cap, Great Stump (H3) the lake glow and the Myco silhouette, Heron Rise (H6) the lake bank; in fog everywhere else sight is 20-45 m.

## Encounters (enemy mix per row)
| ID | Name | Area | Trigger (s, pos, r) | Count | Mix | Spawns (kind enemy pos xN) | Pacing |
|---|---|---|---|---|---|---|---|
| E1 | Marsh Welcome | A1 | s90 [72.0, 54.0] r16 | 8 | Crawler 8 | fog_edge Crawler [89.0, 83.4] x4; burrow Crawler [44.3, 70.0] x4 | first fog fight: 8 Crawlers loom out of the fog at 20 m; shoot warm-up, quiet walk after. |
| E2 | First Spores | A2 | s300 [239.3, 168.0] r18 | 14 | Sporeling 10, Crawler 4 | pod_burst Sporeling [230.4, 192.4] x5; pod_burst Sporeling [253.3, 143.8] x5; fog_edge Crawler [209.2, 157.1] x4 | Sporeling tutorial: 10 spore swarms burst from pods; shoot them at range (their burst poisons), 4 Crawlers distract. |
| E3 | Cap Shadow | A2 | s390 [236.5, 255.5] r18 | 14 | Burrower 4, Crawler 6, Sporeling 4 | burrow Burrower [236.5, 270] x2; burrow Burrower [236.5, 233.5] x2; fog_edge Crawler [204.5, 255.5] x6; pod_burst Sporeling [266.5, 255.5] x4 | under the great caps: 4 Burrowers erupt among stalks, crawlers rush from fog, a Sporeling puff: 14 in 2 waves. |
| E4 | Boardwalk Rush | A3 | s575 [271.4, 419.3] r20 | 18 | Crawler 12, Sporeling 6 | fog_edge Crawler [297.4, 441.2] x6; fog_edge Crawler [239.5, 407.7] x6; pod_burst Sporeling [286.4, 393.3] x6 | on BW1: 18 enemies come along the planks; kite onto the 12 m platforms (not the water); roll the crowd. |
| E5 | Reed Hunters | A3 | s670 [313.7, 502.7] r20 | 18 | Spitter 4, Crawler 8, Sporeling 6 | hummock Spitter [348.3, 522.7] x2; hummock Spitter [279.1, 522.7] x2; fog_edge Crawler [313.7, 472.7] x8; pod_burst Sporeling [308.8, 530.3] x6 | 4 Spitters on reed hummocks shell the islands; visibility 28 m hides them: follow the acid arcs; 18 total. |
| E6 | Cap Grove | A4 | s850 [303.8, 677.8] r20 | 20 | Burrower 6, Sporeling 10, Spitter 4 | burrow Burrower [315.8, 698.6] x3; burrow Burrower [291.8, 657.0] x3; pod_burst Sporeling [279.6, 691.8] x10; mushroom_shelf Spitter [335.0, 659.8] x4 | inside the cathedral: 6 Burrowers, 10 Sporelings between the stalks, 4 Spitters on shelf fungi: 20 in 2 waves. |
| E7 | Spore Bloom | A4 | s950 [282.5, 774.9] r22 | 28 | Sporeling 20, Crawler 8 | pod_burst Sporeling [305.5, 794.2] x10; pod_burst Sporeling [259.5, 755.6] x10; fog_edge Crawler [265.5, 804.3] x4; fog_edge Crawler [299.5, 745.5] x4 | a spore bloom bursts: 20 Sporelings and 8 Crawlers (28) while descending from the stump; use the open grove, don't stand in poison clouds. |
| E8 | Wreck Shallows | A5 | s1130 [203.1, 935.3] r20 | 20 | Spitter 6, Burrower 6, Crawler 8 | hummock Spitter [203.1, 977.3] x3; hummock Spitter [166.7, 956.3] x3; burrow Burrower [203.1, 913.3] x6; fog_edge Crawler [235.0, 946.9] x8 | 20 enemies in the wreck field: Spitters on the hulls, Burrowers under the mud, crawlers from the fog. |
| E9 | Beacon Defence | A5 | s1215 [152.5, 1005.6] r22 | 28 | Sporeling 16, Crawler 12 | pod_burst Sporeling [146.9, 1037.1] x8; pod_burst Sporeling [146.9, 974.1] x8; fog_edge Crawler [119.0, 999.7] x6; fog_edge Crawler [184.4, 994.0] x6 | HOLD 25 s while the Research_Beacon charges: 28 in 3 waves (10+10+8), the beacon light draws them; CP2 right after. |
| E10 | Voice in the Fog | A6 | s1400 [-23.5, 1055.3] r22 | 24 | Sporeling 12, Spitter 6, Burrower 6 | pod_burst Sporeling [-18.3, 1084.8] x6; pod_burst Sporeling [-51.7, 1045.0] x6; mushroom_shelf Spitter [-4.5, 1022.4] x6; burrow Burrower [0.1, 1051.1] x6 | thickest fog: 24 enemies while Lyra's voice calls from shifting directions; ignore the voice or follow it. |
| E11 | North Spore Fields | A6 | s1500 [-118.3, 1027.8] r22 | 28 | Sporeling 14, Crawler 10, Spitter 4 | pod_burst Sporeling [-103.3, 1053.8] x7; pod_burst Sporeling [-133.3, 1001.8] x7; fog_edge Crawler [-135.3, 1057.2] x5; fog_edge Crawler [-92.3, 1005.9] x5; mushroom_shelf Spitter [-158.3, 1027.8] x4 | 28 enemies on the open field (3 waves); the ring hollow lies right of the line. |
| E12 | Drowned Wood | A7 | s1690 [-247.6, 893.6] r22 | 28 | Burrower 10, Crawler 12, Sporeling 6 | burrow Burrower [-239.4, 916.2] x5; burrow Burrower [-255.8, 871.0] x5; fog_edge Crawler [-279.5, 905.2] x6; fog_edge Crawler [-215.7, 882.0] x6; pod_burst Sporeling [-218.1, 898.8] x6 | on BW5 between dead trees: 28 enemies, they come along the planks and out of the fog; platforms are kite spots. |
| E13 | Ferry Landing | A7 | s1810 [-225.1, 807.7] r24 | 36 | Sporeling 20, Crawler 10, Burrower 6 | pod_burst Sporeling [-209.1, 835.4] x10; pod_burst Sporeling [-236.0, 781] x10; fog_edge Crawler [-254.5, 824.7] x5; fog_edge Crawler [-195.7, 790.7] x5; burrow Burrower [-246.8, 803.9] x3; burrow Burrower [-202.5, 815.9] x3 | the largest fight (36 in 3 waves) at the lit landing: a last stand before the pier; CP3 right after. |
| BOSS | Myco Mother | A8 | s2040 [4.5, 801.3] r45 | boss | Myco Mother (boss) + Sporeling swarms | see BOSS ARENA | see BOSS ARENA: 3 phases, no checkpoint inside the fight; CP3 at the Ferry Landing. |

Enemy count ramp: 8, 14, 14, 18, 18, 20, 28, 20, 28, 24, 28, 28, 36 (total 284). Spawn kinds: fog_edge (walk out of the fog at ~20 m), pod_burst (Sporeling swarms from Spore_Pod_Glow), burrow (ground eruption), hummock / mushroom_shelf (Spitters on reed hummocks and shelf fungi), root (boss). Waves inside one encounter come 6 s apart. Trigger fires once when the player enters the radius; enemies only wake inside the area nav box.

## Pacing and story beats
| ID | s | Position | Beat |
|---|---|---|---|
| SB1 | 5 | [4.0, 3.0] | Kai leaves the canyon: fog, wet air. Suit HUD runs one more of many contamination warnings (AIR: SPORE LOAD), then clears. Radio: the looping beacon, now under static; 'the planet's comms are jammed by the storm' reads as an excuse again. |
| SB2 | 160 | [134.6, 85.5] | Kai: 'The fog is rising. I'll stay on the high ground.' First hint: Kai takes the boardwalk (tutorial tip: falling into toxic water costs HP). |
| SB3 | 270 | [212.6, 151.0] | Lyra's voice (V1), faint, from the north-east: 'Kai...?' Kai answers; nothing. Radio dead. |
| SB4 | 355 | [240.2, 220.7] | Wood ridge vantage (H1): through a fog gap the Lantern Cap's amber glow, and far beyond it a pulsing glow low on the horizon (the lake heart). |
| SB5 | 600 | [279.4, 441.7] | BW1: first long boardwalk, a warning prompt 'toxic water: -HP'; the glow of the planks keeps the player on line. |
| SB6 | 745 | [287.9, 572.5] | Voice V3 from the west: 'Over here... Kai.' Camera nudge 1 s to a fog shape, nothing there. |
| SB7 | 915 | [291.0, 740.9] | Great Stump summit: above the fog; the lake-heart glow and a huge silhouette in its centre (the Myco Mother's cap). Kai: 'That's where it's coming from.' |
| SB8 | 1000 | [273.9, 825.4] | CP1 at the stump's foot; workbench; Kai: 'I keep hearing her. I don't know whether to trust it.' |
| SB9 | 1140 | [185.1, 935.3] | Sunken skiff log (hull terminal): 'Relay beacon down. Pier 4 sunk when the pumps lost power; raise it from the beacon on the isle.' (Lyra's team). Puzzle explained. |
| SB10 | 1230 | [140.5, 1014.6] | Research Beacon: interact to charge it (hold, E9); sunken pier BW4 rises when it lights. Kai: 'Still has power. Barely.' |
| SB11 | 1330 | [44.1, 1046.8] | CP2 workbench just past the pier; the beacon blinks behind. |
| SB12 | 1420 | [-43.1, 1051.4] | Heron Rise vantage (H6): above the fog for a moment; the lake heart glows; distant silhouette, a single light far south blinks once (1 s, it can read as a firefly): Lyra's flashlight across the lake (clue, a deliberate near-miss). |
| SB13 | 1470 | [-105.8, 1110.2] | Ring Hollow branch: Lyra's wedding ring hangs on a mushroom (Fungus_Ring_Perch). Kai: 'Her ring. She'd never take it off.' The voices stop; silence for 20 s. Story item added. |
| SB14 | 1710 | [-251.9, 874.5] | Drowned Wood: the voice from every direction at once; Kai: 'She's close. Or it wants me to think so.' |
| SB15 | 1860 | [-176.0, 792.4] | CP3 at the Ferry Landing: the pier lights up toward the lake heart. Kai: 'Last stretch.' |
| SB16 | 1995 | [-40.3, 800.0] | Island ramp: the fog thickens to 20 m; the Myco Mother's cap opens above (boss title). |
| SB17 | 2095 | [57.4, 816.4] | After the fight (cutscene): the fog parts across the lake; far south, a small flashlight beam sweeps: the real Lyra. Kai shouts her name; she keeps searching and cannot hear him (wind, water, distance), then turns away into the fog. A collapsed cap forms the exit bridge east. |

Rhythm: fog arrival and first fight E1 - voice V1 - fungus wood E2/E3 - boardwalks E4/E5 (toxic tutorial) - cap grove and Great Stump vantage E6/E7 - CP1 - wreck shallows E8 - beacon puzzle hold E9 - CP2 - Heron Rise vantage - voice fields E10/E11 and the ring branch - drowned wood E12 - Ferry Landing last stand E13 - CP3 - pier - BOSS - the view of the real Lyra - exit.

## Checkpoints (workbenches: refill HP, save, respawn)
| ID | Position | Path s | Area |
|---|---|---|---|
| CP0 | [19.2, 24.4] | 30 | A1 |
| CP1 | [275.8, 820.8] | 995 | A4 |
| CP2 | [55.6, 1032.9] | 1315 | A5 |
| CP3 | [-176.0, 792.4] | 1860 | A7 |

Place each Checkpoint_Workbench 8 m beside the path with a Floodlight_Post. CP3 sits at the Ferry Landing so a boss death costs only the 110 m pier walk.

## Side branches, loop and secrets
| ID | Name | Branch start s | Polyline | Reward |
|---|---|---|---|---|
| B1 | Lantern Hummock | 310 | [[244.9, 176.0], [194.5, 195.8], [160.1, 217.3], [144.5, 250.9]] | Ember_Orb + 1 Scrap cache: Mud hummock behind the Lantern Cap, its gills light the Ember; a spur boardwalk leads in. |
| B2 | Sunken Skiff | 640 | [[299.0, 476.5], [350.6, 470.4], [389.4, 543.6], [400.0, 572.5]] | Ember_Orb + 2 Scrap caches: A skiff half-sunk off a boardwalk spur; its cargo hatch holds supplies; Sporelings hang in the mast rigging. |
| B3 | Spore Cathedral | 880 | [[299.5, 707.0], [251.5, 684.7], [210.1, 693.4], [180.5, 667.9]] | Memory_Shard 5 (Lyra) + Ember_Orb optional: The biggest mushrooms of the grove form a hall; the shard glows in the middle. Guarded by 6 hidden Sporelings (not counted in main encounters). |
| R1 | Beacon Isle (required) | 1195 | [[161.3, 984.0], [177.3, 1022.0], [180.5, 1059.6], [176.5, 1087.6]] | Research_Beacon charge (REQUIRED to raise the sunken pier, or wade): A small isle with the Research_Beacon 70 m off the line, reached by a 6 m wide boardwalk spur; the 25 s HOLD fight (E9) happens here. |
| B4 | Ring Hollow | 1470 | [[-92.1, 1041.6], [-126.9, 1067.8], [-162.4, 1085.0], [-195.9, 1090.2]] | Wedding ring (story) + Ember_Orb: Optional hollow right of the line: a giant mushroom with the wedding ring hanging on its cap (Fungus_Ring_Perch). No fight; the fog feels heavier and the voice is silent. |
| L1 | Outer Boardwalk Ring (optional) | 430 to 800 | [[250.7, 290.0], [215.9, 342.8], [196.3, 345.1], [206.4, 505.7], [223.1, 518.2], [243.0, 616.9], [295.6, 628.4]] | Memory_Shard 6 (Lyra) + 2 Ember_Orb + 1 Scrap cache: Optional long detour on an outer boardwalk ring through the eastern marsh: a lone Sunken_Wreck_Ribs viewpoint over the lake. No encounters (enemies leash). |

Secret objects: beacon x1, ember x6, memory_shard x2, scrap_cache x4, wedding_ring x1. Full positions in the JSON `secrets`.


## Landmarks
- LM1 Marsh Gate fog wall [40, 60] (A1): The pale fog wall at the canyon mouth; the first sign of the Spore Marsh
- LM2 Lantern Cap [202.0, 201.6] (A2): Amber-glowing giant cap; leading light across A2
- LM3 BW1 lantern line [278.8, 430.5] (A3): Lanterns marking the first boardwalk over the dark channel
- LM4 Great Stump [303.1, 733.7] (A4): A 24 m wide stump rising out of the cap forest; top above the fog
- LM5 Sunken skiff mast [173.7, 939.8] (A5): Leaning mast with a blinking cyan light
- LM6 Research Beacon beam [170.7, 1058.2] (A5): Cyan/white pulsing beam, brightest when charged
- LM7 Ring Mushroom [-158.2, 1087.7] (A6): Small gold-lit mushroom crowned with the ring; a lone glint in the fog
- LM8 Drowned Tree Arch [-238.8, 882.9] (A7): Two dead trees leaning into an arch over BW5
- LM9 Ferry Landing lamp [-175.4, 801.4] (A7): Lit pole at the foot of the pier; the glow of the lake heart behind
- LM10 Lake Heart glow [0, 800] (A8): Green-gold pulse in the lake centre, seen from the Stump, Heron Rise and in fog breaks

## Puzzles (spatial layout)
### PZ1 Raise the Sunken Pier
The main line meets a 45 m toxic gap (A5). The Research_Beacon on Beacon Isle (R1) is dark; charge it (HOLD fight E9, 25 s) and the sunken pier BW4 rises. Wading the gap is allowed but costs about 50 HP, so the puzzle is a soft gate.

- beacon `RB1` [176.5, 1087.6] (A5): Research_Beacon on a small isle; spur boardwalk 70 m from the line; interact holds the charge bar
- boardwalk `BW4` polyline [[129.3, 1008.0], [121.3, 1014.0], [113.3, 1020.0], [105.3, 1026.0], [96.8, 1031.0], [87.2, 1033.8]] (A5): sunken pier, deck at -1.5 m until charged, then 0 m; both ends have Boardwalk_Broken_End
- skiff_log `LG1` [185.1, 935.3] (A5): log terminal on the Sunken_Wreck_Hull_Large explaining the beacon; optional read
- Flow: Visible from the Great Stump (H3) as a cyan blink; the beacon spur starts 20 m off the line; the HUD marker points to it once the gap is seen.

### PZ2 Boardwalks and Toxic Water
Six boardwalks (BW1-BW6, 520 m total, 25% of the path) cross toxic channels and the lake. The ground between them is open islands 60-100 m wide. Toxic water: 5 HP/s, movement x0.6, auto-climb after 3 s; bank pieces give exits every ~30 m.

- boardwalk `BW1` polyline [[275.9, 399.8], [299.0, 476.5]] (A3): 85 m: first boardwalk over a toxic channel, 6 m wide with one 12 m platform mid-way (kite spot)
- boardwalk `BW2` polyline [[310.4, 521.7], [291.5, 603.8]] (A3): 85 m: three 12 m platforms linked by 4 m and 8 m planks between three islands; the way narrows to the planks only on the 8 m links
- boardwalk `BW3` polyline [[258.8, 835.3], [228.1, 897.9]] (A4/A5): 70 m: ford of boards over a side channel after the Stump; lit by Pier_Lamp_Post
- boardwalk `BW4` polyline [[129.3, 1008.0], [87.2, 1033.8]] (A5): 50 m: pier (45 m gap plus ends) submerged 1.5 m under toxic water until the Research_Beacon is charged; broken ends (Boardwalk_Broken_End) visible both sides; raises over 6 s
- boardwalk `BW5` polyline [[-211.5, 947.7], [-256.3, 839.8]] (A7): 120 m: winding boardwalk through the Drowned Wood with 3 platforms and a T-junction to a dead-tree stub (Marsh_Stump cache)
- boardwalk `BW6` polyline [[-170.2, 804.0], [-60.3, 800.0]] (A7/A8): 110 m: pier to the island: the dramatic narrow moment of the chapter, lit by lamps; ends in an island ramp (H7)
- Flow: Rolling off the deck is possible; platforms every <= 40 m give kiting room; falling is the cost of a mistake, never a one-hit death.

### PZ3 The Shifting Voice and the Ring
Eight voice triggers (V1-V8, 20 m radius) play Lyra's voice from a source that jumps around the player (bearing and distance in the JSON); the ring branch B4 ends at a mushroom where the wedding ring hangs.

- voice `V1` [217.2, 140.8] (path): bearing 45 deg, 40 m: 'Kai...?' (faint, from the north-east; no radio reply)
- voice `V2` [274.8, 404.7] (path): bearing 180 deg, 45 m: 'Kai... this way...' (from the west, across the water; camera nudge to the fog)
- voice `V3` [295.6, 574.7] (path): bearing 315 deg, 35 m: 'Over here... Kai.' (from the south-east; just a fog shape)
- voice `V4` [260.8, 830.7] (path): bearing 90 deg, 50 m: 'Don't stop. Keep walking.' (from the north over the grove; reads like a warning)
- voice `V5` [34.5, 1049.6] (path): bearing 225 deg, 40 m: 'I can hear your boots...' (from the south-west, close)
- voice `V6` [-62.7, 1047.5] (path): bearing 90 deg, 35 m: 'Kai, look up.' (from the north: she was never up there)
- voice `V7` [-251.3, 879.5] (path): bearing 0 deg, 25 m: 'I'm right here, Kai.' (from all around: 4 speakers rotating)
- voice `V8` [-110.3, 800.0] (path): bearing 0 deg, 90 m: 'Come to me. Across the water.' (from the lake centre; the last lure before the boss)
- wedding_ring `RG1` [-195.9, 1090.2] (A6): Wedding_Ring on a Fungus_Ring_Perch cap, no fight; story item; V6 stops 20 m before it
- lyra `LY1` [0, 648] (A8): real Lyra, south shore, flashlight; visible after the boss only
- Flow: Voice triggers fire once. Cover for the twist: the voice is read as a hive lure ('it shows the dead what they want most'); the flashlight at the end is read as another lure or hope; Kai's shouts get no answer (wind, water, distance, fog).

## Marsh systems
### Toxic water rules
- 5 HP/s, movement x0.6, Water_Bank_Edge pieces (climb-out ramps) every ~30 m along every bank and a hand-hold ramp at each boardwalk end; auto-climb to the nearest bank after 3 s in deep water; shallow channels (< 1 m) are walkable.
### Boardwalks
| ID | Name | Area | Path s | Width | Length | Note |
|---|---|---|---|---|---|---|
| BW1 | Reed Crossing | A3 | 555-640 | 6 | 85 | first boardwalk over a toxic channel, 6 m wide with one 12 m platform mid-way (kite spot) |
| BW2 | Hummock Chain | A3 | 690-775 | 6 | 85 | three 12 m platforms linked by 4 m and 8 m planks between three islands; the way narrows to the planks only on the 8 m links |
| BW3 | Cap Grove Ford | A4/A5 | 1015-1085 | 6 | 70 | ford of boards over a side channel after the Stump; lit by Pier_Lamp_Post |
| BW4 | Sunken Pier (puzzle) | A5 | 1235-1285 | 8 | 50 | pier (45 m gap plus ends) submerged 1.5 m under toxic water until the Research_Beacon is charged; broken ends (Boardwalk_Broken_End) visible both sides; raises over 6 s |
| BW5 | Drowned Walk | A7 | 1625-1745 | 6 | 120 | winding boardwalk through the Drowned Wood with 3 platforms and a T-junction to a dead-tree stub (Marsh_Stump cache) |
| BW6 | Pier to the Heart | A7/A8 | 1865-1975 | 10 | 110 | pier to the island: the dramatic narrow moment of the chapter, lit by lamps; ends in an island ramp (H7) |

Boardwalks total 520 m (25% of the path); the rest is open island ground.
### Water bodies
Lake ellipse 380 x 320 m at [0, 800]; boardwalk channels and marsh pools are listed in JSON `waterBodies` (19). Water plane = Toxic_Water_Plane_32 tiles, finished to the horizon (no void).
### Fog and sight range
| Area | Sight m | Note |
|---|---|---|
| A1 | 45 | thin, thickening |
| A2 | 35 | light shafts under the caps |
| A3 | 28 | mist on water |
| A4 | 25 | rain of spores; clear above +3.5 m on the Great Stump |
| A5 | 22 | cyan beacon haze |
| A6 | 20 | thickest; pods read as lanterns |
| A7 | 25 | cold blue-green over water |
| A8 | 30 | P1 20 m, P2 30 m, P3 40 m (parts in the cutscene to 300 m) |

Enemies spawn at fog_edge (~20 m), so they are seen only when close; Sporelings glow dimly. Short camera range is fog-only: the camera still sees 30x18 m, the fog hides everything beyond ~sight range.
### Lyra voice triggers
Bearing is a map angle (0 = east, 90 = north, counter-clockwise) from the trigger point to the voice source.

| ID | s | Pos | Bearing | Dist | Line | Note |
|---|---|---|---|---|---|---|
| V1 | 265 | [217.2, 140.8] | 45 | 40 | Kai...? | faint, from the north-east; no radio reply |
| V2 | 560 | [274.8, 404.7] | 180 | 45 | Kai... this way... | from the west, across the water; camera nudge to the fog |
| V3 | 745 | [295.6, 574.7] | 315 | 35 | Over here... Kai. | from the south-east; just a fog shape |
| V4 | 1010 | [260.8, 830.7] | 90 | 50 | Don't stop. Keep walking. | from the north over the grove; reads like a warning |
| V5 | 1340 | [34.5, 1049.6] | 225 | 40 | I can hear your boots... | from the south-west, close |
| V6 | 1440 | [-62.7, 1047.5] | 90 | 35 | Kai, look up. | from the north: she was never up there |
| V7 | 1705 | [-251.3, 879.5] | 0 | 25 | I'm right here, Kai. | from all around: 4 speakers rotating |
| V8 | 1925 | [-110.3, 800.0] | 0 | 90 | Come to me. Across the water. | from the lake centre; the last lure before the boss |
### New materials for the marsh kit
- `Toxic_Water` #3E7A2E (yes, 1.5 (low glow)): toxic water plane, banks
- `Moss_Green` #4D6B2F (-): hanging moss, banks, hummocks
- `Mud_Dark` #3B3328 (-): mud patches, hummocks
- `Reed_Green` #6B7A3A (-): reeds
- `Wood_Plank` #7A5A3A (-): boardwalk planks and pilings
- `Fog_White` #BFD6C8 (-): fog cards (alpha)

## BOSS ARENA
- Name: Myco Mother arena (A8, Lake Heart island)
- Centre: [0, 800]; shape: round island 124 m across, ground +2 m, ringed by an 8 m bank (Water_Bank_Edge) and toxic lake; a 24 m wide landing zone on the west where the pier arrives
- Entry: BW6 Pier to the Heart (10 m wide, 110 m) from the Ferry Landing, ramp up onto the island (H7); the pier is cut off by falling reeds after the player enters (no retreat)
- Exit: After the fight a collapsed mushroom cap forms a 12 m wide bridge from the island to the east shore; chapter exit at the east end [70, 820]
- Cover:
  - 8 Mushroom_Medium (4-6 m caps, ring r 30-45 m) as large cover: block the spore rain and root sweeps; they wither one by one in phase 3
  - 4 Sunken_Wreck_Ribs on the bank (low cover, 6 m)
  - 6 Spore_Pod_Big (3 m) around the Mother: shootable, release Sporeling swarms when shot; popping them early denies phase-2 adds
  - Safe pockets under the island's edge hummocks during poison rain
- Hazards:
  - Toxic lake beyond the bank: falling off costs 5 HP/s (the same rule as the boardwalks)
  - Spore rain (phase 3): poison cloud pools 5 m radius, 6 s, ticking
  - Root burrows: 4 holes in an r 30 ring spit Crawlers in phase 2
  - Fog thickens during the fight (sight 20 m to 40 m): the Mother's cap is a green-gold glow you can read
- Attack lanes:
  - Root sweep: 6 radial roots 3 m wide, 55 m long, rotate 60 degrees in 3 s from the Mother (read: ground tremors then roots burst); roll through the gaps between roots
  - Spore ring: expanding ring r 8 to 60 m with 3 gaps of 6 m (read: cap swells, glow pulse); jump or roll through a gap
  - Poison rain (phase 3): 5 random 5 m clouds telegraphed by falling spores 1.5 s before
  - Sporeling swarm: 8-12 per pod burst, homing, burst into poison on death (shoot at range)
- Phases:
  - P1 100-65%: the core is hidden under the cap; root sweeps and spore rings only; every 12 s the cap breathes open for 3 s and fog parts around it: shoot the exposed core (Glow_Weak) for double damage
  - P2 65-30%: adds Sporeling swarms from the 6 pods and Crawlers from root burrows; the cap breathes every 10 s; the roots now come in 2 sweeps
  - P3 30-0%: poison rain and faster root sweeps; Mushroom_Medium cover withers; after each sweep the cap opens for 5 s; at 0% the Mother collapses, fog parts and the lake clears
- Camera: Camera as normal; mild zoom-out nudge (30 to 36 m wide) at the intro; the cap and core glow are readable through fog at 20 m; during the post-fight cutscene a 4 s slow pan south shows Lyra's flashlight 160 m away, then returns; no ceiling; light shake on sweeps.
- Spawn / flow: Boss intro on the island ramp. Death respawns at CP3 (Ferry Landing), then the 110 m pier walk.

## Dressing plan (counts of kit pieces per area; dense target >= 1 prop per 25 m2 of playable ground, existing CraterKit + new Marsh kit)

| Piece | A1 | A2 | A3 | A4 | A5 | A6 | A7 | A8 | Total |
|---|---|---|---|---|---|---|---|---|---|
| Alien_Bush_A | - | 16 | - | 17 | - | 12 | - | - | 45 |
| Alien_Bush_B | - | 16 | - | 17 | - | 12 | - | - | 45 |
| Alien_Flower_Glow | 10 | 11 | 9 | 11 | 8 | 10 | 9 | 10 | 78 |
| Alien_Grass_A | 15 | 16 | 12 | 15 | 12 | 14 | 12 | 14 | 110 |
| Alien_Grass_B | 10 | 11 | 9 | 11 | 8 | 10 | 9 | 10 | 78 |
| Alien_Grass_C | 10 | 11 | 9 | 11 | 8 | 10 | 9 | 10 | 78 |
| Alien_Tree_A | - | 5 | - | - | - | - | - | - | 5 |
| Alien_Tree_B | - | - | - | 4 | - | - | - | - | 4 |
| Boardwalk_Broken_End (new) | - | - | - | - | 2 | - | - | - | 2 |
| Boardwalk_Corner_90 (new) | - | - | 2 | - | - | - | 4 | - | 6 |
| Boardwalk_Junction_T (new) | - | - | - | - | - | - | 1 | - | 1 |
| Boardwalk_Piling_Group (new) | - | - | 12 | - | 12 | - | 16 | 10 | 50 |
| Boardwalk_Platform_12 (new) | - | - | 4 | - | 2 | - | 3 | 1 | 10 |
| Boardwalk_Ramp_Shore (new) | - | - | 4 | - | 2 | - | 2 | - | 8 |
| Boardwalk_Straight_4m (new) | - | - | 4 | - | - | - | 4 | - | 8 |
| Boardwalk_Straight_8m (new) | - | - | 10 | - | 8 | - | 14 | 14 | 46 |
| Bones_Small | 2 | 2 | 2 | 2 | 2 | 2 | 2 | 8 | 22 |
| Checkpoint_Workbench | 1 | - | - | 1 | 1 | - | 1 | - | 4 |
| Cliff_Low_A | 8 | 7 | - | 9 | - | 8 | - | - | 32 |
| Cliff_Low_B | 6 | - | - | - | - | 6 | - | - | 12 |
| Cliff_Wall_Corner_In | - | - | - | - | - | 2 | - | - | 2 |
| Cliff_Wall_Corner_Out | - | - | - | 2 | - | 2 | - | - | 4 |
| Cliff_Wall_Straight_A | - | - | - | 9 | - | 8 | - | - | 17 |
| Cliff_Wall_Straight_B | - | - | - | 9 | - | 8 | - | - | 17 |
| Dead_Shrub_A | 4 | 5 | 3 | 4 | 3 | 4 | 4 | 4 | 31 |
| Dead_Shrub_B | 4 | 5 | 3 | 4 | 3 | 4 | 4 | 4 | 31 |
| Floodlight_Post | 1 | 2 | - | 1 | - | 2 | 2 | - | 8 |
| Fog_Volume_Card_Cluster (new) | 6 | 7 | 5 | 7 | 5 | 6 | 5 | 6 | 47 |
| Fungus_Ring_Perch (new) | - | - | - | - | - | 1 | - | - | 1 |
| Ground_Patch_A | 4 | 5 | 3 | 4 | 3 | 4 | 4 | 4 | 31 |
| Ground_Patch_B | 4 | 5 | 3 | 4 | 3 | 4 | 4 | 4 | 31 |
| Ground_Patch_C | 4 | 5 | 3 | 4 | 3 | 4 | 4 | 4 | 31 |
| Hive_Egg_Cluster | - | 2 | - | 4 | - | 4 | - | 6 | 16 |
| Hive_Pod_Tall | - | 2 | - | 4 | - | - | - | - | 6 |
| Hive_Tendrils | - | - | - | 4 | - | - | - | 8 | 12 |
| Lily_Pad_Glow_Cluster (new) | - | - | 12 | - | 13 | - | 11 | - | 36 |
| Marsh_Dead_Tree_A (new) | - | - | 5 | - | 7 | - | 14 | - | 26 |
| Marsh_Dead_Tree_B (new) | - | - | 5 | - | 7 | - | 14 | - | 26 |
| Marsh_Hummock (new) | 8 | 9 | 7 | 9 | 7 | 8 | 7 | 8 | 63 |
| Marsh_Stump (new) | 4 | 5 | 3 | 4 | 3 | 4 | 7 | 4 | 34 |
| Moss_Rope_Long (new) | 6 | 7 | 5 | 7 | 5 | 6 | 5 | 6 | 47 |
| Moss_Veil_Hanging (new) | 8 | 9 | 7 | 9 | 7 | 8 | 7 | 8 | 63 |
| Mud_Patch (new) | 15 | 16 | 12 | 15 | 12 | 14 | 12 | 14 | 110 |
| Mushroom_Giant_A (new) | - | 10 | - | 15 | - | 6 | - | - | 31 |
| Mushroom_Giant_B (new) | 1 | 12 | - | 13 | - | 8 | - | - | 34 |
| Mushroom_Medium_A (new) | 8 | 16 | 7 | 15 | - | 14 | 7 | 10 | 77 |
| Mushroom_Medium_B (new) | 6 | 16 | 5 | 15 | - | 14 | - | 8 | 64 |
| Mushroom_Shelf_Bracket (new) | - | 11 | - | 13 | - | 8 | 7 | - | 39 |
| Mushroom_Small_Cluster (new) | 15 | 16 | 12 | 15 | 12 | 14 | 12 | 14 | 110 |
| Mushroom_Stump_Great (new) | - | - | - | 1 | - | - | - | - | 1 |
| Pebbles_Cluster | 10 | 11 | 9 | 11 | 8 | 10 | 9 | 10 | 78 |
| Pier_Lamp_Post (new) | - | - | 7 | - | 5 | - | 9 | 4 | 25 |
| Plateau_Rock_8x8 | - | - | - | 2 | - | 3 | - | - | 5 |
| Ramp_Rock_8m | - | 3 | - | 4 | - | 3 | - | 2 | 12 |
| Reed_Bed_Tall (new) | 8 | 9 | 14 | 9 | 12 | 8 | 12 | 8 | 80 |
| Reed_Clump_A (new) | 19 | 20 | 26 | 20 | 22 | 19 | 20 | 14 | 160 |
| Reed_Clump_B (new) | 19 | 20 | 26 | 20 | 22 | 19 | 20 | 14 | 160 |
| Research_Beacon (new) | - | - | - | - | 1 | - | - | - | 1 |
| Research_Sample_Marker (new) | - | - | - | - | 5 | - | - | - | 5 |
| Rock_Arch | - | 1 | - | - | - | - | - | - | 1 |
| Rock_Small_A | 8 | 9 | 7 | 9 | 7 | 8 | 7 | 8 | 63 |
| Rock_Small_B | 6 | 7 | 5 | 7 | 5 | 6 | 5 | 6 | 47 |
| Spore_Pod_Big (new) | - | - | - | - | - | - | - | 6 | 6 |
| Spore_Pod_Glow (new) | 15 | 16 | 12 | 15 | 12 | 29 | 12 | 20 | 131 |
| Spore_Vent | - | 5 | - | 7 | - | 6 | - | - | 18 |
| Sunken_Wreck_Hull_Large (new) | - | - | - | - | 2 | - | - | - | 2 |
| Sunken_Wreck_Mast (new) | - | - | - | - | 2 | - | - | - | 2 |
| Sunken_Wreck_Ribs (new) | - | - | - | - | 5 | - | 4 | 4 | 13 |
| Supply_Barrel | - | - | - | - | 3 | - | - | - | 3 |
| Supply_Crate | 2 | - | - | - | 3 | - | - | - | 5 |
| Toxic_Water_Plane_32 (new) | - | - | 10 | - | 12 | - | 12 | 10 | 44 |
| Water_Bank_Edge (new) | 10 | 11 | 9 | 11 | 8 | 10 | 9 | 10 | 78 |
| Wedding_Ring (new) | - | - | - | - | - | 1 | - | - | 1 |
| Wreck_Panel_A | 2 | - | - | - | 5 | - | - | - | 7 |
| Wreck_Panel_B | - | - | - | - | 5 | - | - | - | 5 |
| **All pieces** | 259 | 372 | 302 | 404 | 302 | 363 | 335 | 305 | 2642 |

Pieces that only live in secrets (Memory_Shard, Ember_Orb, scrap caches as Supply_Crate) are counted in the table or the JSON secrets list. Checkpoint_Workbench is placed from `checkpoints`. Branch interiors get 1.5x the density of their area. Alien_Tree and Cliff_* pieces are used only at hills and forest edges; the marsh relies on the new kit.

## Kit needs (NEW pieces CraterKit lacks; for the Blender agent)
Style: low-poly flat shaded, no textures, shared materials from ART_SPEC (Story-mode additions) and `CraterKit.py` PAL; origin at ground centre, faces -Y, snap 4 m for walls and ramps. Budgets are per piece after triangulation.

| Piece | Group | Size m (x y z) | Tri budget | Materials | Planned instances | Use |
|---|---|---|---|---|---|---|
| Mushroom_Giant_A | veg | 14x16x14 | 800 | Fungus_Cap, Fungus_Flesh, Glow_Spore (gills) | 31 | giant cap 14 m wide on a thick stalk, gills glow; cathedral and forest wall |
| Mushroom_Giant_B | veg | 10x11x10 | 650 | Fungus_Cap, Fungus_Flesh, Glow_Spore | 34 | smaller giant, leaning variant |
| Mushroom_Medium_A | veg | 5x5x5 | 400 | Fungus_Cap, Fungus_Flesh | 77 | flat-cap mushroom, arena cover and thickets |
| Mushroom_Medium_B | veg | 4x6x4 | 400 | Fungus_Cap, Fungus_Flesh, Glow_Spore | 64 | tall narrow cap with glowing spots |
| Mushroom_Small_Cluster | veg | 1.5x0.8x1.5 | 200 | Fungus_Cap, Fungus_Flesh | 110 | 5 small caps, ground scatter |
| Mushroom_Shelf_Bracket | veg | 4x1.5x2 | 250 | Fungus_Flesh, Glow_Spore | 39 | shelf fungus on stalks and trunks, Spitter perch |
| Mushroom_Stump_Great | walls | 24x6x24 | 700 | Fungus_Flesh, Fungus_Cap, Ground_Dark | 1 | cut-off stump with growth rings (Great Stump, vantage +5 m), 3 ramp sides |
| Spore_Pod_Glow | veg | 0.8x0.8x0.8 | 100 | Glow_Spore | 131 | glowing pod cluster, lantern field |
| Spore_Pod_Big | veg | 3x3.5x3 | 300 | Hive_Flesh, Glow_Spore, Glow_Weak | 6 | shootable pod (boss arena), pulses |
| Fungus_Ring_Perch | veg | 3x4x3 | 300 | Fungus_Cap, Fungus_Flesh, Glow_Spore | 1 | small mushroom with a perch for the ring |
| Wedding_Ring | land | 0.25x0.05x0.25 | 60 | Metal_Light, Glow_Spore | 1 | pickup, gold ring glow |
| Boardwalk_Straight_8m | land | 8x0.8x6 | 250 | Wood_Plank, Metal_Gun | 46 | plank deck with rails, snaps on 4 m, 6 m wide |
| Boardwalk_Straight_4m | land | 4x0.8x6 | 150 | Wood_Plank | 8 | short span |
| Boardwalk_Corner_90 | land | 8x0.8x8 | 250 | Wood_Plank | 6 | 90 degree corner |
| Boardwalk_Junction_T | land | 8x0.8x8 | 280 | Wood_Plank | 1 | T junction |
| Boardwalk_Platform_12 | land | 12x0.8x12 | 400 | Wood_Plank, Metal_Gun | 10 | 12 m kiting platform, rails on 2 sides |
| Boardwalk_Broken_End | land | 6x0.8x6 | 250 | Wood_Plank | 2 | splintered planks and posts |
| Boardwalk_Piling_Group | land | 2x3x2 | 100 | Wood_Plank | 50 | piling posts under and beside decks |
| Boardwalk_Ramp_Shore | land | 6x1.2x6 | 250 | Wood_Plank, Mud_Dark | 8 | ramp from bank to deck |
| Pier_Lamp_Post | land | 1x3.5x1 | 200 | Metal_Gun, Glow_Orange | 25 | lantern post, light source for boardwalks |
| Toxic_Water_Plane_32 | land | 32x0.2x32 | 200 | Toxic_Water | 44 | subdivided water tile (shader waves, low emission) |
| Water_Bank_Edge | walls | 8x1.2x4 | 250 | Mud_Dark, Moss_Green | 78 | bank / climb-out ramp piece along every shore |
| Marsh_Hummock | scatter | 10x2x10 | 300 | Mud_Dark, Moss_Green | 63 | mud mound, firm ground island seed |
| Mud_Patch | scatter | 8x0.2x8 | 60 | Mud_Dark | 110 | ground decal patch |
| Reed_Clump_A | veg | 1.5x2.2x1.5 | 80 | Reed_Green | 160 | reed bunch |
| Reed_Clump_B | veg | 1.5x1.8x1.5 | 80 | Reed_Green | 160 | short reed bunch |
| Reed_Bed_Tall | veg | 4x3x4 | 150 | Reed_Green | 80 | dense tall reeds, soft boundary |
| Lily_Pad_Glow_Cluster | veg | 3x0.3x3 | 100 | Moss_Green, Glow_Green | 36 | floating glowing pads |
| Moss_Veil_Hanging | veg | 2x3x0.3 | 100 | Moss_Green | 63 | hanging moss sheet from caps |
| Moss_Rope_Long | veg | 0.6x6x0.6 | 100 | Moss_Green | 47 | long moss rope |
| Fog_Volume_Card_Cluster | back | 10x4x10 | 24 | Fog_White | 47 | 6 alpha cards for fog particles and low fog banks |
| Sunken_Wreck_Hull_Large | wreck | 18x6x8 | 800 | Metal_Hull, Metal_Gun, Moss_Green | 2 | half-submerged research skiff |
| Sunken_Wreck_Ribs | wreck | 6x3x2 | 200 | Metal_Hull | 13 | hull ribs sticking out of water |
| Sunken_Wreck_Mast | wreck | 1x10x1 | 150 | Metal_Gun, Glow_Cyan | 2 | leaning mast with a blink light |
| Research_Beacon | land | 2x6x2 | 700 | Metal_Hull, Glow_Cyan, Glow_White | 1 | survey beacon with dish, off / charged variants |
| Research_Sample_Marker | land | 0.4x1.2x0.4 | 60 | Metal_Light, Glow_Cyan | 5 | stake with blink |
| Marsh_Dead_Tree_A | veg | 3x9x3 | 500 | Alien_Pale, Mud_Dark | 26 | twisted dead tree in water |
| Marsh_Dead_Tree_B | veg | 4x7x4 | 500 | Alien_Pale, Mud_Dark | 26 | leaning dead tree |
| Marsh_Stump | scatter | 2x1x2 | 150 | Alien_Pale | 34 | rotten stump |
| Backdrop_Marsh_Tile_32 | back | 32x0.5x32 | 300 | Mud_Dark, Moss_Green | 764 | backdrop ground tile |
| Backdrop_Mushroom_Silhouette | back | 20x24x20 | 500 | Fungus_Cap | 48 | distant giant mushroom silhouettes in fog |
| Backdrop_Hill_Mist_Ridge | back | 60x30x20 | 600 | Mud_Dark, Moss_Green | 32 | far hill ridges |
| Backdrop_Mist_Ring_Segment | back | 60x40x16 | 600 | Mud_Dark | 268 | outer ring segment, double layer |

Totals: 43 new pieces (back 5, land 13, scatter 3, veg 17, walls 2, wreck 3), sum of budgets 12794 tris (one of each). Marsh kit adds 43 pieces; new shared materials are listed above (Toxic_Water, Moss_Green, Mud_Dark, Reed_Green, Wood_Plank, Fog_White). Fog is a shader plus the Fog_Volume_Card_Cluster particle cards, not geometry.

## Boundaries and backdrop
- Playable region = union of area outlines + 50 m capsule round the main path + branch capsules (r 22-24 m). Invisible colliders on that edge; visible blockers (Mushroom_Giant walls, Reed_Bed_Tall, toxic water with Water_Bank_Edge, dead-tree rims) sit within 8 m of the collider; the fog hides the rest. Finished terrain continues >= 60 m past every collider.
- Inside the loop: the toxic lake (380 x 320 m, deep, with the arena island) and five impassable Thicket Blocks / Spore Hills (JSON `boundaries.massifs`).
- Outside: Backdrop_Marsh_Tile_32 on every tile within 130 m of the playable region (about 764 tiles, load per zone), a far water/ground plane; 32 Backdrop_Hill_Mist_Ridge 140+ m out plus 48 Backdrop_Mushroom_Silhouette (distant giant caps in the fog); Backdrop_Mist_Ring_Segment ring ellipse centre [30, 530], radii [580, 780], about 268 segments, double layer, always >= 200 m from the path.
- Fog: colour #1d3a2a, start 6 m, end 42 m, far plane 100 m; Thick marsh fog: normal sight ~20-45 m (shrinks with the chapter); the far plane is short; fog layer top ~+3.5 m, hills and the Great Stump poke above it; clears around checkpoints and the boss death. Skybox sickly green-black night with a pale teal glow behind low cloud, no sun; a dim moon smear above the fog layer; lake-heart glow from below. No black void anywhere the camera can reach.

## Flow-field areas (grid must cover the whole nav box; 2 m cells suggested)
| Area | Centre | Half-extents | Grid cells (2 m) |
|---|---|---|---|
| A1 | [49, 52] | [85, 70] | 85x70 (5950) |
| A2 | [222, 195] | [90, 80] | 90x80 (7200) |
| A3 | [305, 485] | [105, 100] | 105x100 (10500) |
| A4 | [277, 740] | [110, 95] | 110x95 (10450) |
| A5 | [158, 998] | [115, 100] | 115x100 (11500) |
| A6 | [-77, 1045] | [130, 75] | 130x75 (9750) |
| A7 | [-249, 856] | [85, 80] | 85x80 (6800) |
| A8 | [-3, 800] | [90, 80] | 90x80 (7200) |

One grid is loaded at a time (switch when the player crosses into the next area box; boxes of neighbours overlap only in connector fields, which have no encounters). Branch pockets lie inside their parent nav box (checked); R1 Beacon Isle is inside A5. Water cells are flagged hazard: enemies avoid toxic water (Crawlers use boardwalks, Sporelings fly). The loop L1 has no encounters.

## Known limits
- Fog sight ranges and toxic damage are targets for tuning; boardwalk totals assume the listed s-ranges. Heights are targets, not measured. Piece counts are design targets, not checked against tri budgets or an export of the Marsh kit. Lyra's voice lines are placeholders.