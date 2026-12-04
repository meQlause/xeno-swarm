# Ch4 "Glass Desert" - Level Layout

Pure design; machine-readable twin: `Ch4_Layout.json`, map: `Ch4_Layout.png`. Units metres, Unity axes (x right, z forward/north, y up), chapter origin at the start point (own scene, own origin). All positions are [x, z].

## Overview
- Main path: **2088 m** along the polyline (28 waypoints), about 6 min of pure running at 6 m/s; with 14 encounters, secrets, the chase and the boss 25-35 min. The path is a long counter-clockwise S then a south-west arc: east through the dunes, a hairpin climb to the spire terrace, back west across the Singing Flats, the 496 m chase curving south-west, then north-west into the ruins and the arena (8 turns of 40-85 degrees plus gentle bends; the chase bends are 10-20 degrees).
- 9 open areas (60-150+ m across) joined by 100 m wide connector fields (50 m radius capsule round the path; never a corridor). The chase lane is 90-130 m wide. No canyon: the only narrow place is the tunnel mouth exit (14 m, one beat).
- 5 side branches (B1-B5), 1 optional loop (L1), 14 encounters (5 to 20 enemies plus the boss), 4 checkpoints plus a boss-gate respawn, 6 height changes, 9 landmarks, 1 chase of 496 m with 4 respawn gates.
- Enemies: Crawler, Spitter, Burrower (known), Stalker (new here, semi-transparent, lunges), boss Dune Leviathan (about 20 m glass worm). The Laser Rifle is found at the survey skiff (A2).
- Lighting: pale moonlit glass. Cold silver-blue moon as rim light, thin silver ground mist, magenta and cyan crystal glow, bloom on glass; each area differs: A2 brightest glare, A3 deep indigo, A4 eerie underlight, the chase a bright readable white-magenta, the ruins quiet blue, the arena rising cyan-magenta.
- Camera shows only ~30x18 m, so guidance is by tall landmarks near the line of travel (Glint_Monolith 40 m, the Crystal_Spire_Giant 22 m, the hull rib gate 18 m, the Crown), glowing seams that point the way and wildlife that flees or stops. A "vantage" is a high spot where the player sees the next landmark in the upper part of the frame; a short camera nudge (2 s) covers longer reveals.

## Areas (in sequence)
| # | Name | Centre | Size (w x d) | Ground y | Path s range (m) | Nav box centre / half-extents |
|---|---|---|---|---|---|---|
| A1 | Dune Landing | [70, 0] | 170 x 120 (rot -20 deg) | +0 (rim +4) | 0-166 | [70, 0] / [90, 75] |
| A2 | Shard Field | [275, -115] | 150 x 110 (rot -25 deg) | +2 | 252-406 | [275, -115] / [80, 70] |
| A3 | Spire Forest | [335, -320] | 140 x 190 (rot 8 deg) | +4 (rim +10) | 496-726 | [335, -320] / [80, 105] |
| A4 | Singing Flats | [240, -515] | 170 x 120 (rot -10 deg) | -2 | 844-1012 | [240, -515] / [95, 75] |
| A5 | Glass Basin | [50, -625] | 230 x 130 (rot 35 deg) | -2 | 1052-1276 | [50, -630] / [110, 95] |
| A6 | Mirror Flats | [-130, -695] | 230 x 130 (rot 5 deg) | -6 | 1246-1474 | [-130, -695] / [130, 75] |
| A7 | Rift Run | [-300, -655] | 200 x 120 (rot -25 deg) | -2 (rim +0) | 1442-1642 | [-300, -655] / [100, 80] |
| A8 | Old Ship Ruins | [-405, -470] | 160 x 220 (rot -5 deg) | +8 (rim +12) | 1668-1896 | [-405, -465] / [85, 120] |
| A9 | Leviathan Arena | [-250, -285] | 130 x 105 (rot -30 deg) | +4 (rim +8) | 1988-2088 | [-250, -285] / [70, 65] |

Connector fields between areas (broad open ground, dune sea and shard thickets on the flanks, dressed as a thinner version of the neighbours): A1-A2 s 166-252 (the dune crest, H1), A2-A3 s 406-496 (Moon Gate arch walk), A3-A4 s 726-844 (Glass Stair, H3), A4-A5 s 1012-1052 (the eruption), A5/A6/A7 overlap as one continuous chase lane (blobs touch), A7-A8 s 1642-1668 (Ruin Rise top), A8-A9 s 1896-1988 (the pilot ship and the arena descent). Quiet stretches: 406-496 and 726-844.

### A1 Dune Landing
- Mood / light: Pale moonlight, cold silver-blue, long soft shadows, low silver mist in the hollows, faint magenta glints from buried crystals. The mud of the marsh ends and the ground turns to glass.
- Memorable: A bowl of soft crystal dunes (4 m crests) where the marsh dries into glass; the huge pale moon hangs over the east crest and the Glint_Monolith (40 m) shows above it as the first leading light.
- Light sources: Moon directional rim light (cold white-blue), Glow_Magenta glints in Crystal_Cluster_Low, 2 Floodlight_Post at the workbench, flashlight cone grows stronger on the glass.
- Living world: 8 Critter_Skitter (glass beetles) that flee when the player is within 8 m, 1 Critter_Flyer flock (6) over the east crest, 8 Critter_Floater as drifting glints, sand ribbons blowing off the crests, glass chime ambience in wind, 1 Critter_Grazer silhouette far on the east dune (> 110 m).
- Boundaries: Soft sand-dune sea: Crystal_Dune_Large rows 10-14 m high on the north and west (steep, glassy, impassable) with Rock_Spire_Tall and Crystal_Spire_Small outcrops; south: rough rock field and Cliff_Low_A; east: the dune crest ramp (H1) is the way on. Beyond: Backdrop dune tiles and far glass mesas.
- Flow-field nav bounds: centre [70, 0], half-extents [90, 75]

### A2 Shard Field
- Mood / light: Brightest area: mirror glare off acres of standing glass, bloom on every shard, hard dark shadows between; the moon doubles in the shards. Cold and sharp.
- Memorable: Hectares of upright glass shards like a frozen splash, 1-3 m tall, a path of fused ground winding through; a wrecked survey skiff with the Laser Rifle crate sits in the middle.
- Light sources: Moon glint reflections (animated light cards on Glass_Shard_Field), Glow_Magenta cores in Crystal_Cluster_Low, dying skiff Floodlight_Post, orange sparks on a cut cable pile.
- Living world: 8 Critter_Skitter between shards, 2 Critter_Flyer flocks (8) circling the monolith, 12 Critter_Floater (glints), glass chimes, sparks on the skiff cables, dust devils (Smoke_Puff) crossing the field every ~40 s.
- Boundaries: North: Crystal_Dune_Large rows and a Cliff_Wall chain 60-70 m off the line; south: dense Glass_Shard_Field thickets (impassable shard wall 2-3 m) then the Great Glass Dune Sea; east: spire outcrops rising into A3. Chase-free, no hazards beyond shards as cover.
- Flow-field nav bounds: centre [275, -115], half-extents [80, 70]

### A3 Spire Forest
- Mood / light: Deep indigo shadows cut by cyan and magenta crystal glow; spires throw long coloured shadows; eerie and tight in sight lines (spire shade) but wide underfoot.
- Memorable: A forest of crystal spires 6-22 m tall on a raised terrace; the 22 m Crystal_Spire_Giant glows as the landmark; the terrace edge looks down over the cracked Singing Flats.
- Light sources: Glow_Magenta and Glow_Cyan inside Crystal_Spire_Tall/Giant, Crystal_Cluster_Low pools of magenta, moon shafts between spires, 1 Floodlight_Post at the stair.
- Living world: 6 Critter_Skitter in the spire roots, 3 Critter_Flyer flocks (10) circling the giant spire, 14 Critter_Floater drifting between spires, glass tinkle when wind passes, spore-like glitter motes falling.
- Boundaries: Dense Crystal_Spire thickets (3-deep, 6-12 m) on west and north-east; east: terrace edge over a drop (finished flats below, no void); south-west: Cliff_Wall chain and dune sea. Spire gaps are never wider than the camera view so the wall reads solid.
- Flow-field nav bounds: centre [335, -320], half-extents [80, 105]

### A4 Singing Flats
- Mood / light: Eerie hum: cracked glass lit faintly from below (cyan and magenta seams), moon straight overhead so shadows vanish; the world goes silent. The quiet before the run.
- Memorable: A vast flat plate of cracked glass ground tiles with glowing seams that hum and tremble; a beast skeleton lies half-sunk; the cracks run toward one point west where the ground is already heaving.
- Light sources: Glow_Magenta and Glow_Cyan seams in Glass_Ground_Tile_Cracked, soft up-light, CP2 Floodlight_Post pair (last human light), faint pulse in the seams that speeds up toward the eruption.
- Living world: Wildlife leaves: flocks fly out at the area edge as the player enters, skitters bolt for the dunes, floaters sink into the cracks; wind drops; deep hum audio builds; sand pops from cracks. Silence is the cue.
- Boundaries: North: Glass terrace stair and the Spire Forest cliffs; south: tall Crystal_Dune_Large sea and Cliff_Low_A; east: the stair; west: the open run (chase start) with a Crystal_Spire_Tall funnel 80 m out. All 60+ m from the main line.
- Flow-field nav bounds: centre [240, -515], half-extents [95, 75]

### A5 Glass Basin
- Mood / light: Chase leg 1: the moon is behind the player, the ground glow is white-magenta, rolling quake dust, red-tinted flashes from sprays; sprinting tension, bright and readable.
- Memorable: A broad shallow basin of glass 130 m across; spray vents and cracks laid out in a lazy S; the Leviathan trail ridge rolling up behind.
- Light sources: Glow_Magenta spray vents, white moon, quake dust glowing from below, Leviathan Glow_Weak-pink eyes seen at the back edge of the frame.
- Living world: No wildlife (it fled). Glass shards jump and sing along the worm trail, dust sheets, falling slabs, ground rumble audio.
- Boundaries: Both sides: tall Crystal_Dune_Large rows and Crystal_Spire_Tall funnels 40-60 m from the lane axis forming soft banks, then the Great Glass Dune Sea. The basin is 110-130 m wide so dodging is never a corridor.
- Flow-field nav bounds: centre [50, -630], half-extents [110, 95]

### A6 Mirror Flats
- Mood / light: Chase leg 2: a polished glass flat that doubles the sky; reflections of the worm trail; coldest white with magenta spray flashes; speed lines of dust.
- Memorable: A long glass flat after a gentle 4 m slide down; a field of staggered cracks and boulders; the sky reflected, moon below the horizon line of the player.
- Light sources: Mirror reflection of the moon, Glow_Magenta spray vents, Glow_Cyan crack seams, Leviathan hide glints.
- Living world: No wildlife; worm-trail shards shake; dust and glass dust trailing; deep drum audio of the Leviathan synced to its speed.
- Boundaries: Banks of Crystal_Dune_Large and glass mesas 50-70 m off the axis; the flats edge fades into a shard thicket; the Great Glass Dune Sea beyond.
- Flow-field nav bounds: centre [-130, -695], half-extents [130, 75]

### A7 Rift Run
- Mood / light: Chase finish: the glass thins and metal shows through (old hull plates); orange-white sparks where the worm grazes alloy; the Ruin Rise ahead lit warmer.
- Memorable: The last cracks open onto a field of buried alloy plates; two giant hull ribs (Oldship_Hull_Rib_Large, 18 m) frame the Ruin Rise ramp where the Leviathan recoils.
- Light sources: Warm Glow_Orange sparks on alloy, Glow_Magenta sprays, Floodlight_Post on the rib gate (only human-made light before the ruins), moon fading.
- Living world: Still no wildlife; flocks return when the worm dives and the hum fades; falling dust sheets; metallic echo.
- Boundaries: West: Oldship_Hull_Rib walls and Cliff_Wall chain of the ruin plateau; east and south: Crystal_Dune_Large and rough rock; the ramp itself is 40 m wide.
- Flow-field nav bounds: centre [-300, -655], half-extents [100, 80]

### A8 Old Ship Ruins
- Mood / light: Silent cold ruins under the moon, deep blue shadows, dust motes, a little warm glow where the ancient hull plates hold heat; melancholy, lonely.
- Memorable: The graveyard of an ancient alien fleet: hull ribs like a rib cage, nacelles half-sunk in glass, plate fields; at the east end the pilot ship nose with the skeleton still strapped in its seat.
- Light sources: Moon, faint Glow_Cyan hull seams, Glow_Orange coals in 2 nacelles, Floodlight_Post at CP3, the pilot cockpit gives a dim cyan instrument glow.
- Living world: 4 Critter_Skitter nesting in hull ribs, 2 Critter_Flyer flocks (8) circling the rib crown, 8 Critter_Floater, loose plates creak and ring, distant tremors that stop; the hum is far away.
- Boundaries: Hull-rib walls (Oldship_Hull_Rib_Large) and the Cliff_Wall chain on the east; west: tall hull slabs and Crystal_Dune_Large; ruin plateau edge drops to finished glass flats. Nothing within 60 m of the line.
- Flow-field nav bounds: centre [-405, -465], half-extents [85, 120]

### A9 Leviathan Arena
- Mood / light: Boss light: low moon overhead, cyan-magenta glow rising from the cracks as the Leviathan nears; dust rings on every quake; sound floor thudding.
- Memorable: A sunken oval deck of old ship plating ringed by hull ribs; the "Crown" (a cluster of ribs) rises north; four dark cracks hint where it surfaces; the tunnel mouth hides under the north-east plates.
- Light sources: Moon rim, Glow_Magenta crack seams that brighten before each burst, Glow_Weak pink on the Leviathan, Glow_Orange sparks on hull plates when it scrapes.
- Living world: Before the fight: skitters hide in ribs; during: no wildlife; after: first wind, flocks return, hum gone.
- Boundaries: Ring of Oldship_Hull_Rib_Large and Cliff_Wall segments (+8 m) around the oval, broken only by the west entry and the north-east tunnel mouth (opens after the kill); outer ring is the ruin plateau and dune sea.
- Flow-field nav bounds: centre [-250, -285], half-extents [70, 65]

## Main path waypoints
(0,0), (45,20), (105,5), (165,-45), (225,-120), (290,-130), (345,-170), (375,-215), (335,-260), (290,-320), (310,-390), (370,-430), (335,-495), (260,-540), (190,-520), (130,-560), (55,-625), (-30,-675), (-125,-700), (-225,-690), (-315,-650), (-385,-600), (-430,-520), (-410,-430), (-350,-365), (-285,-320), (-245,-290), (-215,-255)

Turns at waypoints (deg, + = left): -38, -26, -12, 43, -27, -20, -75, 5, 53, 40, -85, -31, -47, 50, 7, -10, -16, -20, -18, -12, -25, -42, -30, -13, 2, 13.

## Height changes (all walked, none are cliffs)
| ID | Where | Position | What |
|---|---|---|---|
| H1 | Dune crest ramp (A1) | [134.9, -19.9] | ramp up 0 to +6 over 50 m then down to +2, 4 Ramp_Rock_8m abreast (32 m wide); vantage reveals the shard field and the monolith (s 120-200) |
| H2 | Terrace climb (A3) | [294.6, -336.1] | ramp up +4 to +10 over 60 m, 6 Ramp_Rock_8m abreast (48 m); vantage over the whole Singing Flats (s 590-660) |
| H3 | Glass Stair (A3/A4) | [357.3, -453.6] | ramp down +10 to -2 over 90 m, 40 m wide in steps of Plateau_Rock_8x8 and ramps; vantage of the cracks glow (s 740-830) |
| H4 | Glass Slide (chase leg 2) | [-61.6, -683.3] | gentle slope down -2 to -6 over 60 m (7 percent, run speed unchanged), full lane width (s 1259-1330) |
| H5 | Ruin Rise (A7/A8) | [-352.0, -623.6] | ramp up -6 to +8 over 190 m, 40 m wide, hull rib gate at the foot; vantage of the whole ruin graveyard at the top (s 1456-1660) |
| H6 | Arena descent (A9) | [-299.0, -329.7] | ramp down +6 to +4 into the oval arena, 24 m wide (3 Ramp_Rock_8m); the arena rim ring stays at +8 (s 1940-1990) |

Ground y along the path: s0:0, s110:0, s150:6, s200:2, s285:2, s420:2, s520:4, s590:4, s660:10, s730:10, s780:4, s830:-2, s1200:-2, s1259:-2, s1330:-6, s1456:-6, s1555:-2, s1660:8, s1732:8, s1913:6, s1990:4, s2088:4. Vantage points: dune crest (H1) reveals the shard field and the monolith, terrace top (H2) reveals the Singing Flats, Glass Stair (H3) the cracks glow, Ruin Rise top (H5) reveals the ruin graveyard and the pilot ship glow.

## Encounters
| ID | Name | Area | Trigger (s, pos, r) | Count | Spawns (kind pos xN) | Pacing |
|---|---|---|---|---|---|---|
| E1 | Glint Welcome | A1 | s100 [94.2, 7.7] r14 | 6 (6 Crawler) | burrow [105.7, -26.8] x2; burrow [138.2, 6.0] x2; burrow [136.4, -21.2] x2 | refresher after the marsh: 6 crawlers burst from the glass in 2 bursts (3+3, 6 s apart); quiet walk after, glints hint at the wider desert. |
| E2 | Crest Spitters | A1 | s140 [127.2, -13.5] r16 | 7 (5 Crawler, 2 Spitter) | dune_crest [118.8, -45.5] x2 Spitter; burrow [157.4, -2.2] x5 Crawler | on the dune crest ramp (H1): 2 Spitters on the crest back off while 3 crawlers rush; kite uphill, use the crest for cover; vantage reveal at the top. |
| E3 | Shard Burrow | A2 | s305 [244.5, -123.0] r18 | 9 (3 Burrower, 6 Crawler) | burrow [230.1, -151.1] x3 Burrower; shard_gap [276.8, -97.6] x3 Crawler; shard_gap [280.1, -154.8] x3 Crawler | Burrowers erupt among the shards; shard stands are cover (hit-blocking at 2-3 m) so players weave; Sixth Sense warning fits. |
| E4 | Glint Stalkers | A2 | s385 [317.5, -150.0] r18 | 7 (3 Stalker, 4 Crawler) | shimmer [273.2, -159.8] x3 Stalker; burrow [346.5, -134.0] x4 Crawler | Stalker intro: three semi-transparent Stalkers circle at the field edge and lunge only when visible; tutorial prompt "watch the shimmer"; Laser Rifle pierce lane shown. |
| E5 | Spire Perch | A3 | s545 [328.0, -269.4] r18 | 12 (4 Spitter, 8 Crawler) | spire_perch [287.4, -270.2] x2 Spitter; spire_perch [336.0, -315.4] x2 Spitter; burrow [358.0, -279.4] x4 Crawler; burrow [319.6, -235.2] x4 Crawler | Spitters perched on spire stumps (+4 m) shoot over crawlers; the player must break line of sight behind spires then push. |
| E6 | Terrace Rush | A3 | s640 [298.7, -350.5] r20 | 16 (10 Crawler, 3 Burrower, 3 Stalker) | burrow [271.5, -379.0] x3 Burrower; spire_gap [335.8, -371.1] x5 Crawler; spire_gap [261.6, -329.9] x5 Crawler; shimmer [330.6, -331.0] x3 Stalker | on the +10 m terrace: 16 in 2 waves (10 crawlers first, then burrowers and Stalkers 6 s later); the cliff edge is a soft limit, kite along the terrace top. |
| E7 | Glass Stair | A3 | s690 [317.4, -394.9] r18 | 14 (8 Crawler, 3 Spitter, 3 Stalker) | spire_gap [276.7, -382.8] x4 Crawler; spire_gap [339.1, -375.3] x4 Crawler; spire_perch [297.4, -424.9] x3 Spitter; shimmer [338.2, -372.7] x3 Stalker | downhill fight on the 40 m wide Glass Stair (H3): 14 enemies push down toward the Flats; CP1 right after. |
| E8 | Singing Flats | A4 | s905 [268.1, -535.1] r22 | 18 (10 Crawler, 4 Burrower, 4 Stalker) | crack [277.4, -492.2] x5 Crawler; crack [310.3, -547.1] x5 Crawler; crack [259.5, -539.9] x4 Burrower; shimmer [252.8, -508.8] x4 Stalker | last big fight before the run: 18 in 2 waves (10+8) pop out of cracks that glow before bursting; the hum rises; CP2 after, then the quiet before the eruption. |
| E9 | Crack Spill | A5 | s1135 [72.9, -609.5] r18 | 10 (10 Crawler) | crack [32.0, -608.3] x5; crack [45.5, -660.8] x5 | chase: 10 crawlers spill from fissures ahead and run alongside; do not stop, shoot while moving or roll through, the Leviathan is behind; slows the worm if shot (crawlers do not). |
| E10 | Flank Stalkers | A6 | s1335 [-105.2, -694.8] r18 | 5 (5 Stalker) | shimmer [-133.2, -667.0] x3; shimmer [-129.9, -733.7] x2 | chase: 5 Stalkers flank across the mirror flats and lunge into the lane; they are visible by reflection on the polished glass; roll their lunge, never stand still. |
| E11 | Spitter Ridge | A7 | s1500 [-265.2, -672.1] r20 | 10 (4 Spitter, 6 Crawler) | ridge [-268.0, -629.3] x2 Spitter; ridge [-304.4, -696.3] x2 Spitter; crack [-306.3, -653.9] x6 Crawler | chase finale: Spitters on both ridges fire across the lane while 6 crawlers cut in; barricade seal ahead; the worm closes. |
| E12 | Hull Graveyard | A8 | s1715 [-421.5, -535.1] r20 | 20 (12 Crawler, 4 Spitter, 4 Burrower) | ruin_gap [-379.6, -540.2] x6 Crawler; ruin_gap [-435.4, -571.6] x6 Crawler; spire_perch [-400.1, -523.9] x4 Spitter; burrow [-453.3, -535.7] x4 Burrower | first fight after CP3: 20 in 2 waves (12 + 8) among hull plates; plates give cover and sight lines; Spitters perch on nacelles. |
| E13 | Pilot's Wake | A8 | s1820 [-411.0, -434.4] r20 | 16 (6 Stalker, 10 Crawler) | shimmer [-384.1, -460.9] x6 Stalker; ruin_gap [-419.6, -393.2] x5 Crawler; ruin_gap [-369.3, -430.1] x5 Crawler | 16 in 2 waves (Stalkers first then crawlers) on the approach to the pilot ship; quiet after, the pilot beat is the breather before the boss. |
| E14 | Dune Leviathan | A9 | s2025 [-258.6, -300.2] r26 | 19 (1 Leviathan, 12 Crawler, 6 Stalker) | crack [-259.8, -348.6] x1 Leviathan; crack [-255.4, -337.8] x6 Crawler; crack [-267.0, -264.0] x6 Crawler; shimmer [-266.6, -306.2] x6 Stalker | BOSS: Dune Leviathan, 12 crawlers + 6 stalkers as phase adds (see BOSS ARENA); the Leviathan itself erupts from 4 crack points. |

Enemy count ramp (without boss adds): 6, 7, 9, 7, 12, 16, 14, 18, 10, 5, 10, 20, 16 (total 150). Per type: Crawler 95, Spitter 17, Burrower 14, Stalker 24. Spawn kinds: burrow (ground eruption), crack (glass fissure that glows 1.5 s first), dune_crest, shard_gap, spire_perch, spire_gap, shimmer (Stalker emerging from transparency), ridge, ruin_gap. Waves inside one encounter come 6 s apart. Trigger fires once when the player enters the radius; enemies only wake inside the area nav box. E14 is the boss (counts in the JSON but not in the ramp).

## CHASE SEQUENCE
The chase is the chapter's centre: a forward run of 496 m (s 1059-1555), about 83 s at 6 m/s, 95-110 s in practice. It is open (lane 90-130 m wide, banks 40-60 m off the axis), never a corridor, gently curving right (5 bends of 10-20 degrees, 76 degrees in total) so the player always sees 15-24 m ahead and keeps the worm behind.

### Eruption (s 1030, position [205, -505])
- After CP2 the player walks the last 70 m of the Singing Flats. Wildlife left at s 960; the seams pulse faster. At s 1030 (pos [155, -545]) the ground bulges 55 m behind (north-east) at the Leviathan_Burrow_Mound; the real-time cutscene (4 s): crystal sprays, the 20 m glass-plated Dune Leviathan arcs out, the camera pulls out, a HUD "RUN" flash; control returns at G1 (s 1059).
- The Leviathan_Trail_Ridge follows the worm so the player can see the pursuit as a bulging ridge and glowing seams, plus an edge arrow when the head is off-screen.

### Route (3 legs, 4 respawn gates)
| Leg | Area | Path s | Gate | Hazards |
|---|---|---|---|---|
| R1 Glass Basin | A5 | 1059-1259 | G1 s1059 | collapse tutorial, spray pair, short crack with 2 bridges, boulder row, spray quintet, wide crack (Ember on the risky lane), barricade pair |
| R2 Mirror Flats | A6 | 1259-1456 | G2 s1259 | glass slide (-2 to -6), L R L R spray volley, crack zigzag, dense boulder field plus 2 barricades, collapse zone, spray quintet, wide crack (Ember) |
| R3 Rift Run | A7 | 1456-1555 | G3 s1456, G4 finish s1555 | spray volley, wide crack, last wide crack, barricade seal (3 abreast), alloy shelf |

### Hazard types (all dodge-able, none block the whole lane)
- **Crystal spray** (roll through): Crystal_Spray_Vent fans, 8 m wide, 3.0 s cycle, 0.8 s active; rolling grants i-frames; a hit costs 12 HP and a 1 s stagger. Patterns: pair, quintet alternating halves, L R L R.
- **Cracks to cross**: 4 m cracks (short) and 6 m cracks (wide) across the whole lane; Glass_Crack_Span_Short bridges (5 m) offer a safe but spray-covered route; anywhere else the player rolls across (a roll covers about 5 m, wide cracks need a 3 m run-up). A miss drops the player into the crack: 0.8 s lost, 8 damage, climbs out in front (finished crack floor, no void).
- **Obstacles to shoot**: Glass_Boulder_Breakable (2 hits, Laser pierces a line) and Glass_Barricade_Wall (3-4 hits); gaps are always 10 m or more so the player may also dodge, but dodging puts him in the spray lanes.
- **Collapsing ground behind the player**: Collapsing_Ground_Slab rows (C1, C11, last 25 m before the shelf) fall 0.6 s after the player leaves them, so standing still means falling with them; the Leviathan erupts through the gaps behind. The collapse never touches the ground ahead.
- **Risk lanes**: 3 Ember_Orb on the edge lanes beside the heaviest hazards (C6, C13, C15) and 4 Scrap spills; the centre line is safe.

### Leviathan speed vs the player
| Quantity | Value |
|---|---|
| Player run | 6.0 m/s |
| Worm baseline | 5.5 m/s (closes only when the player errs) |
| After a mistake | 7.5 m/s for 2 s |
| Rubber band | worm 6.2 m/s when the gap is above 85 m (keeps it visible and tense) |
| Start gap | 55 m |
| Mistake cost | spray hit -9 m (stagger 1 s), crack fall -7 m, obstacle crash -10 m |
| Warning zone | gap < 25 m: screen shake, red vignette, drum audio |
| Lunge zone | gap < 12 m: 0.6 s telegraph, a shadow on the ground; roll sideways to dodge (gap resets to 20 m, once per 15 s) |
| Caught | gap <= 6 m after a failed dodge |

A clean run ends with about 85 m of gap; each mistake costs 7-10 m, so about 5 mistakes bring the worm into the lunge zone. Shooting does not slow the worm; stopping does.

### Fail and checkpoint rule
- Caught or HP 0: respawn at the last respawn gate (G1 s1059, G2 s1259, G3 s1456, G4 s1555 autosave) with full HP and the worm reset to a 55 m gap; the leg re-arms; Scrap and Ember picked up stay. CP2 (s990) is the workbench before the run, the first fail returns to G1.
- Assist (quiet, no prompt): after 3 fails on the same leg the worm base speed is -10 percent and spray damage -50 percent.
- Enemies in the chase: E9 Crack Spill (s1135), E10 Flank Stalkers (s1335), E11 Spitter Ridge (s1500), all small and timed so they interrupt but never make the run impossible.

### Camera
- Look-ahead 9 m along the movement direction, blended in over 1.5 s once the run starts, plus a 12 percent zoom-out (about 34x20 m visible); the worm cue is an edge arrow and tremor, with shake amplitude scaling with the gap. Cutscene pull-outs at the eruption (4 s) and the finish (3 s).

### Transition into the ruins (s 1555 to arena)
1. Finish (s 1555): the buried alloy shelf (the first old hull plates). The Leviathan hits it, rears 20 m, shrieks and dives; camera pulls out for 3 s; the hum fades, flocks return.
2. Kai (radio line): "It can't dig through this. Keep to the metal." The worm cannot tunnel through alloy, which is why the ruins are the arena (the ruins are the only ground it must break through).
3. Ruin Rise (H5, 40 m wide ramp up +14 m over 190 m), the hull rib gate (two 18 m ribs) at the foot, then CP3 at s1655: workbench, breather.
4. E12 Hull Graveyard, E13 Pilot's Wake, then the PILOT BEAT (s 1890): the pilot ship nose on the east side of the yard: Kai's light finds the skeleton strapped in the pilot seat, canopy cracked, instruments still blinking. Interact: Kai salutes: "Poor guy never got out." (atmosphere; a hindsight mirror of Kai; no hint beyond tone).
5. Arena gate (s 1965, boss-gate autosave with full HP), plates begin to hum, the Dune Leviathan bursts up from beneath.

## Pacing and story beats
| ID | s | Position | Beat |
|---|---|---|---|
| SB1 | 0 | [5.7, -12.8] | Arrival: the marsh mud turns to glass under the huge moon; tutorial prompt: Laser Rifle slot appears (empty until A2). Kai tries the radio: static, nobody answers (the planet comms still jammed); the beacon loop is audible, louder toward the south-west. |
| SB2 | 55 | [54.0, 32.2] | Glints in the ground: the suit light flashes on buried crystal; faint hum underfoot, Kai thinks nothing of it (foreshadows the Leviathan). |
| SB3 | 215 | [204.5, -46.4] | Survey skiff wreck: the Emergency_Crate holds the LASER RIFLE (piercing beam, heats fast); tutorial: hold to fire, pierce a line. Survey drone log: "Glass formed where something burrowed for centuries. Heat fused the sand. It feels vibration. Do not stand still." |
| SB4 | 330 | [269.2, -126.8] | Quiet stretch (285-420): the Glint_Monolith leads east; skitters flee; Kai: "Everything on this planet is made to look at me." (flavour line). |
| SB5 | 640 | [298.7, -350.5] | Terrace vantage (H2): camera nudge 2 s reveals the cracked Singing Flats below and a dark dead-straight trail through the glass far west. Kai: "Something turned this ground over." |
| SB6 | 800 | [347.8, -471.2] | CP1 (A3/A4 gap): workbench use, Laser Rifle tier-1 upgrade offered. |
| SB7 | 960 | [216.3, -527.5] | Wildlife leaves and the wind stops: all critters bolt west to east; deep hum builds; seams in the glass pulse faster (cover story: crystal resonance). |
| SB8 | 1030 | [154.5, -543.7] | ERUPTION cutscene (4 s, real time): the ground bulges 55 m behind, the Dune Leviathan bursts out of the Flats, a 20 m glass-plated worm; camera pulls out; HUD flashes RUN; the chase begins at G1 (s 1059). |
| SB9 | 1555 | [-315.4, -649.7] | Chase end: the worm hits the buried alloy shelf, rears 20 m, shrieks and dives; the ground calms. Kai: "It can't dig through this. Keep to the metal." |
| SB10 | 1655 | [-392.1, -587.4] | CP3 at the ruin gate: breather, workbench, Scrap upgrades; first dust-free air; flocks return. |
| SB11 | 1890 | [-375.9, -372.4] | The pilot ship: an ancient wrecked ship nose; Kai's flashlight finds a skeleton strapped in the pilot seat, canopy cracked, instruments still blinking. Interact: Kai salutes. "Poor guy never got out." (atmosphere, a hindsight mirror of Kai). |
| SB12 | 1965 | [-307.2, -335.4] | Boss gate (autosave and full HP, no workbench): the plates start to hum; the Leviathan erupts from beneath the arena. |
| SB13 | 2088 | [-215.1, -255.1] | After the kill: the arena exit tunnel mouth glows green below (the Leviathan's burrow descends into the hive: leads to Ch5); Kai drops in. |

Rhythm: explore (s0-100) - E1/E2 - skiff, Laser Rifle, drone log - quiet - E3/E4 (burrowers, stalkers) - quiet - E5/E6 terrace fights - E7 stair - CP1 - quiet hum walk - E8 Singing Flats - CP2 - eruption - chase R1/R2/R3 (E9-E11) - finish - CP3 - E12/E13 - pilot ship beat - boss gate - Leviathan - tunnel.

## Checkpoints (workbenches: refill HP, save, respawn)
| ID | Position | Path s | Area |
|---|---|---|---|
| CP0 | [5.7, -12.8] | 0 | A1 |
| CP1 | [358.4, -476.9] | 800 | A4 |
| CP2 | [195.5, -533.1] | 990 | A4 |
| CP3 | [-404.3, -594.2] | 1655 | A8 |

CP0 sits beside the landing, safe at start. Place each Checkpoint_Workbench 8 m beside the path with a Floodlight_Post. The chase has respawn gates G1-G4 (not workbenches) and the arena has a boss-gate respawn at s1965 (autosave, full HP); both are listed in the JSON `chase.gates` and `bossArena`.

## Side branches, loop and secrets
| ID | Name | Branch start s | Polyline | Reward |
|---|---|---|---|---|
| B1 | Mirror Hollow | 60 | [[58.3, 29.0], [76.3, 59.6], [99.6, 78.5], [123.8, 84.8]] | Ember_Orb + 1 Scrap cache: A dune hollow north of the landing, a pool of mirror glass; the Ember glows in the middle. |
| B2 | Glass Orchard | 330 | [[267.4, -138.7], [266.6, -177.0], [276.2, -212.9], [249.4, -226.6]] | Memory_Shard (Lyra) + Ember_Orb: A grove of standing crystal trees south of the shard field; the shard glows between them. |
| B3 | Spire Maze | 560 | [[311.0, -275.4], [277.0, -262.4], [262.0, -232.4], [230.2, -239.8], [194.3, -349.1]] | Ember_Orb + 2 Scrap caches: A small maze-like cluster of dense crystal spires west of the main line; 4 hidden Stalkers guard it (secret guard, not counted in main encounters). |
| B4 | Hum Hollow | 880 | [[283.4, -512.0], [273.5, -475.9], [237.8, -455.4], [277.4, -441.0]] | Ember_Orb + 2 Scrap caches + Survey_Drone_Log (story): A cracked basin south of the Flats with a dead survey rover; its log warns of vibration hunters (cover for the chase). |
| B5 | Ruin Cellar | 1760 | [[-410.3, -496.0], [-375.2, -503.8], [-340.7, -496.1], [-325.5, -473.9]] | Memory_Shard (Lyra) + 1 Scrap cache: A hull undercroft west of the Graveyard: a dry alloy vault reached down a Plateau ramp; the shard glows on a console. |
| L1 | Moonlit Ridge Loop (optional) | 645 to 835 | [[300.1, -355.3], [355.6, -360.2], [385.4, -320.0], [457.1, -496.0], [391.2, -517.2], [328.2, -499.1]] | 2 Ember_Orb + 1 Scrap cache + Moon Ridge vista: Optional detour around the Spire Forest terrace edge with a view over the whole Singing Flats; no encounters (enemies leash). |

Secret objects: ember x6, scrap_cache x7, memory_shard x2, story_log x1. Full positions in the JSON `secrets`.

## Landmarks
- LM1 Glint Monolith (40 m obelisk) [255.3, -37.8] (A2): Tall magenta-glowing obelisk visible from the whole start bowl; the first leading light east
- LM2 Moon Gate arch [278.2, -195.6] (A2): Natural crystal arch over the shard path; frames the way into the spires
- LM3 Crystal_Spire_Giant (22 m) [269.4, -244.2] (A3): Glowing giant spire on the terrace; the goal of the climb
- LM4 Dune beast skeleton [312.7, -560.8] (A4): Half-sunk giant bones (Alien_Skeleton_Big x2.5) in the Singing Flats
- LM5 Leviathan eruption mound [205, -505] (A4): A ring-mound that rises as the worm bursts out; marks where the chase started
- LM6 Hull rib gate (chase finish) [-310.9, -651.8] (A7): Two 18 m Oldship_Hull_Rib_Large frame the Ruin Rise; seen from the whole last chase leg
- LM7 Pilot ship nose [-393.5, -356.1] (A8): Ancient wreck nose with a dim cyan cockpit glow: the skeleton pilot
- LM8 The Crown (rib cluster) [-262, -255] (A9): A ring of ribs rising at the north edge of the arena, visible from the entry
- LM9 Burrow tunnel mouth (level exit) [-215.1, -255.1] (A9): Green-glowing hole beneath the arena: the way down to Ch5

## BOSS ARENA
**Dune Leviathan arena, "The Ruin Deck"**: centre [-250, -285] (A9), oval 130 x 105 m (rotated -30 degrees), floor y +4, rim ring +8. Entry from the west (s 1965, pos [-320, -325], 24 m ramp, H6) after the pilot ship; the exit is the burrow tunnel mouth at [-215, -255] (opens after the kill).

- Shape and cover: an oval deck of old alloy plating with 4 dark crack points (Leviathan_Burrow_Mound x2 at the north and south ends; cracks at [-230, -300], [-270, -262], [-210, -260], [-290, -310]), 10 Oldship_Cover_Slab clusters (waist-high, 1.1 m, so the player always sees enemies behind them), 4 half-fuselage/nacelle masses at the rim (4-6 m, block spit but not the camera), the Crown rib cluster at the north edge (landmark).
- Hazards: (1) burrow cracks glow 1.5 s before a burst (12 m radius); (2) glass shard rain from the rim spikes for 6 s after a slam (ground shards stay 8 s, 3 DPS); (3) quake rings (expanding circle 14 m, roll to pass); (4) alloy plates hold ember-red when the worm scrapes them.
- Camera notes: boss camera zoom-out +30 percent (about 39x23 m visible), offset towards the boss head, but never lose Kai; a 20 m worm needs the camera to keep head and body in frame; keep the rim 40 m away; the worm dives off-screen so show an arrow marker at the burst point.
- Attack lanes: three 12 m wide dive lanes cross the arena (north-south through the centre, and two diagonals); the Leviathan emerges at one end, charges the whole length (18 m/s, 1 s telegraph by glowing seam), and dives at the other; the player dodges sideways or rolls; the head slam targets a 9 m circle; the tail sweep arcs 22 m around its tail; a glass spit cone (30 degrees, 3 shards).
- Phase 1 (100 to 65 percent): "Breach and slam": 3 dive lanes in order, head slam after each, no adds.
- Phase 2 (65 to 30 percent): "Undermine": adds 12 crawlers + 6 stalkers in waves, quake rings, two lanes at once, Leviathan_Shed_Plate falls; rapid shard rain.
- Phase 3 (30 to 0 percent): "Shed": the armour plates fall exposing a Glow_Weak throat for 3 s after each slam; +25 percent speed; the arena floor breaks into 4 sink holes the player must avoid; the final kill triggers the death collapse and the tunnel mouth opens.
- Boss vs player: 6 m/s run, roll cooldown 2 s; the Leviathan moves 9 m/s above ground, 16 m/s in a lane charge; the arena is wide enough (shortest crossing 105 m) to kite around the cover slabs.

## Dressing plan (counts of kit pieces per area; dense target about 25-35 pieces per 1000 m2 of area outline)

| Piece | A1 | A2 | A3 | A4 | A5 | A6 | A7 | A8 | A9 | Total |
|---|---|---|---|---|---|---|---|---|---|---|
| Alien_Skeleton_Big | - | - | - | 2 | - | - | - | - | - | 2 |
| Bones_Small | 6 | - | - | 19 | - | - | - | 8 | - | 33 |
| Checkpoint_Workbench | 1 | - | - | 1 | - | - | - | 1 | - | 3 |
| Cliff_Low_A | 11 | 6 | 10 | 8 | - | - | 11 | 16 | - | 62 |
| Cliff_Wall_Corner_In | - | - | - | - | - | - | - | - | 3 | 3 |
| Cliff_Wall_Corner_Out | - | - | - | - | - | - | - | - | 3 | 3 |
| Cliff_Wall_Straight_A | - | - | - | - | - | - | - | 8 | 7 | 15 |
| Cliff_Wall_Straight_B | - | - | - | - | - | - | - | 8 | 7 | 15 |
| Collapsing_Ground_Slab [new] | - | - | - | - | 11 | 16 | - | - | - | 27 |
| Crystal_Arch [new] | - | 1 | - | - | - | - | - | - | - | 1 |
| Crystal_Cluster_Low [new] | 11 | 11 | 25 | 11 | 11 | - | - | - | 4 | 73 |
| Crystal_Dune_Large [new] | 5 | - | - | - | 5 | - | - | - | - | 10 |
| Crystal_Dune_Small [new] | 10 | 4 | - | 6 | - | - | - | - | - | 20 |
| Crystal_Spire_Giant [new] | - | - | 2 | - | - | - | - | - | - | 2 |
| Crystal_Spire_Small [new] | 6 | 10 | 45 | 6 | - | - | 6 | - | - | 73 |
| Crystal_Spire_Tall [new] | - | 3 | 33 | - | 9 | 9 | - | - | - | 54 |
| Crystal_Spray_Vent [new] | - | - | - | - | 21 | 21 | 11 | - | - | 53 |
| Dead_Shrub_A | 10 | 5 | - | - | - | - | - | - | - | 15 |
| Dead_Shrub_B | 10 | - | 8 | - | - | - | - | - | - | 18 |
| Ember_Orb | - | 1 | 1 | 1 | 1 | 1 | - | 1 | 2 | 8 |
| Emergency_Crate | - | 1 | - | - | - | - | - | - | - | 1 |
| Floodlight_Post | 2 | 2 | 1 | 2 | - | - | 2 | 2 | 4 | 15 |
| Glass_Barricade_Wall [new] | - | - | - | - | 5 | 6 | 6 | - | - | 17 |
| Glass_Boulder_Breakable [new] | - | - | - | - | 8 | 12 | 6 | - | - | 26 |
| Glass_Crack_Span_Short [new] | - | - | - | 3 | 3 | 5 | - | - | - | 11 |
| Glass_Crack_Span_Wide [new] | - | - | - | - | - | 2 | - | - | - | 2 |
| Glass_Grass_Tuft [new] | 80 | 63 | 103 | 77 | 114 | 117 | 93 | 135 | 53 | 835 |
| Glass_Ground_Tile_Cracked_A [new] | - | - | - | 40 | 37 | 33 | 15 | - | 8 | 133 |
| Glass_Ground_Tile_Cracked_B [new] | - | - | - | 37 | 27 | - | - | - | 8 | 72 |
| Glass_Ground_Tile_Plain [new] | 19 | 13 | - | 12 | - | 35 | - | - | - | 79 |
| Glass_Shard_Field_A [new] | 8 | 23 | 14 | 9 | - | 12 | - | 11 | - | 77 |
| Glass_Shard_Field_B [new] | - | 18 | - | - | - | - | - | - | - | 18 |
| Glass_Shard_Tall [new] | 13 | 32 | 21 | - | - | - | - | - | - | 66 |
| Glass_Thorn_Bush [new] | 16 | 10 | 17 | - | - | - | - | - | - | 43 |
| Glint_Monolith [new] | - | 1 | - | - | - | - | - | - | - | 1 |
| Ground_Patch_A | 13 | 10 | 17 | 12 | 18 | 19 | 15 | 22 | 8 | 134 |
| Ground_Patch_B | 10 | 8 | 12 | 9 | 14 | 14 | 11 | 16 | 6 | 100 |
| Ground_Patch_C | 8 | 6 | 10 | 8 | 11 | 12 | 9 | 13 | 5 | 82 |
| Leviathan_Burrow_Mound [new] | - | - | - | 1 | - | - | - | - | 2 | 3 |
| Leviathan_Shed_Plate [new] | - | - | - | - | - | - | - | - | 6 | 6 |
| Leviathan_Trail_Ridge [new] | - | - | - | - | 7 | 7 | - | - | - | 14 |
| Leviathan_Tunnel_Mouth [new] | - | - | - | - | - | - | - | - | 1 | 1 |
| Memory_Shard | - | 1 | - | - | - | - | - | 1 | - | 2 |
| Oldship_Antenna_Mast [new] | - | - | - | - | - | - | - | 4 | - | 4 |
| Oldship_Cockpit_Pilot [new] | - | - | - | - | - | - | - | 1 | - | 1 |
| Oldship_Cover_Slab [new] | - | - | - | - | - | - | - | 13 | 10 | 23 |
| Oldship_Debris_A [new] | - | - | - | - | - | - | 22 | 38 | 10 | 70 |
| Oldship_Debris_B [new] | - | - | - | - | - | - | 19 | 32 | 8 | 59 |
| Oldship_Deck_Tile_8 [new] | - | - | - | - | - | - | - | 27 | 32 | 59 |
| Oldship_Engine_Nacelle [new] | - | - | - | - | - | - | - | 2 | 2 | 4 |
| Oldship_Fuselage_Half [new] | - | - | - | - | - | - | - | 2 | 2 | 4 |
| Oldship_Hull_Plate_A [new] | - | - | - | - | - | - | 26 | 32 | - | 58 |
| Oldship_Hull_Plate_B [new] | - | - | - | - | - | - | 22 | 32 | - | 54 |
| Oldship_Hull_Rib_Large [new] | - | - | - | - | - | - | 2 | 9 | 5 | 16 |
| Oldship_Pillar_Arch [new] | - | - | - | - | - | - | - | 8 | - | 8 |
| Oldship_Wing_Slab [new] | - | - | - | - | - | - | - | 2 | - | 2 |
| Pebbles_Cluster | 48 | 38 | 62 | 46 | 68 | 70 | 56 | 81 | 32 | 501 |
| Plateau_Rock_8x8 | - | - | 5 | - | - | - | - | - | - | 5 |
| Ramp_Rock_8m | 4 | - | 6 | - | - | - | 7 | - | - | 17 |
| Rock_Small_A | 35 | 28 | 45 | 34 | 50 | 51 | 41 | 59 | 23 | 366 |
| Rock_Small_B | 29 | 23 | 37 | 28 | 41 | 42 | 33 | 48 | 19 | 300 |
| Rock_Small_C | 16 | 13 | 21 | 15 | 23 | 23 | 19 | 27 | 11 | 168 |
| Rock_Spire_Tall | 4 | 3 | 10 | - | - | - | - | - | - | 17 |
| Sand_Drift_A [new] | 19 | 15 | 25 | 19 | 27 | 28 | 22 | 32 | 13 | 200 |
| Sand_Drift_B [new] | 13 | 10 | 17 | 12 | 18 | 19 | 15 | 22 | 8 | 134 |
| Supply_Crate | - | 3 | - | - | - | - | - | 3 | - | 6 |
| Wreck_Cable_Pile | - | 3 | - | - | - | - | - | 8 | - | 11 |
| Wreck_Cargo_Container | - | 1 | - | - | - | - | - | - | - | 1 |
| Wreck_Fuselage_Chunk | - | 2 | - | - | - | - | - | - | - | 2 |
| Wreck_Panel_A | - | 6 | - | - | - | - | - | - | - | 6 |
| Wreck_Panel_B | - | 6 | - | - | - | - | - | - | - | 6 |
| **All pieces** | 407 | 380 | 547 | 418 | 529 | 554 | 469 | 724 | 302 | 4330 |
| Est. tris (budget x count) | 70k | 80k | 105k | 65k | 77k | 78k | 82k | 142k | 57k | 761k |

Pieces that only live in secrets (Memory_Shard, Ember_Orb, Scrap caches as Supply_Crate) are counted in the table or the JSON secrets list. Alien_Skeleton_Big scales x2.5. Branch interiors get 1.5x the density of their area. Chase areas A5 and A6 carry few kit pieces (hazards come from the chase list); keep dressing low (<= 1 m) in the lane so hazards read. Est. tris is count x piece budget, an upper bound per zone (Unity streams one area at a time).

## Boundaries and backdrop
- Playable region = union of area outlines + 50 m capsule round the main path + branch capsules (r 22-24 m). Invisible colliders on that edge; visible blockers (Crystal_Dune_Large rows, spire thickets, Glass_Shard_Field thickets, Cliff_Low_A rock fields, hull ribs, drops) sit within 8 m of the collider so nothing feels like an invisible wall. The camera sees 15 m beyond the player, so finished terrain continues >= 60 m past every collider.
- Inside the bends: the Great Glass Dune Sea (centre [-20, -330], r 190 m): an impassable sea of 10-14 m glass dunes, spires and mesas that fills the inside of the path; soft inner boundary, seen as moon-lit dune ridges.
- Outside: Backdrop_Dune_Tile_32 grid on every tile within 130 m of the playable region (about 822 tiles, load per zone), then a far ground plane; 33 Backdrop_Glass_Mesa_A/B placed 150+ m out (JSON `backdrop.mesas`); Backdrop_Dune_Ring_Segment ring ellipse centre [-36, -347], radii [695, 660] m rotated 0 deg, about 266 segments, double layer, always >= 200 m from the path.
- Fog: colour #3d5068, start 60 m, end 240 m, far plane 300 m (the desert reads far but never to a void); low silver ground fog in A1 and A2 hollows, thin; none in the chase (clear sight lines); skybox deep indigo with a huge pale moon and stars; the moon rim light moves from east (A1) to overhead (A4) to low west (arena). Chase: slight bloom boost on glass. No black void anywhere the camera can reach.

## Flow-field areas (grid must cover the whole nav box; 2 m cells suggested)
| Area | Centre | Half-extents | Grid cells (2 m) |
|---|---|---|---|
| A1 | [70, 0] | [90, 75] | 90x75 (6750) |
| A2 | [275, -115] | [80, 70] | 80x70 (5600) |
| A3 | [335, -320] | [80, 105] | 80x105 (8400) |
| A4 | [240, -515] | [95, 75] | 95x75 (7125) |
| A5 | [50, -630] | [110, 95] | 110x95 (10450) |
| A6 | [-130, -695] | [130, 75] | 130x75 (9750) |
| A7 | [-300, -655] | [100, 80] | 100x80 (8000) |
| A8 | [-405, -465] | [85, 120] | 85x120 (10200) |
| A9 | [-250, -285] | [70, 65] | 70x65 (4550) |
| B1 (pocket) | [90, 55] | [60, 55] | 60x55 (3300) |
| B2 (pocket) | [265, -185] | [40, 70] | 40x70 (2800) |
| B3 (pocket) | [255, -290] | [85, 85] | 85x85 (7225) |
| B4 (pocket) | [260, -475] | [50, 65] | 50x65 (3250) |
| B5 (pocket) | [-370, -490] | [70, 45] | 70x45 (3150) |

One grid is loaded at a time (switch when the player crosses into the next area box; boxes of neighbours overlap only in connector fields, which have no encounters; the three chase legs A5-A7 overlap by design as one run, hand-off at the gates). Branch pockets lie inside their parent nav box. The loop L1 has no encounters (enemies leash). The chase grids are used only for the chase crawlers and Stalkers; the Leviathan itself is scripted along the route spline and ignores the flow field.

## kitNeeds (new biome pieces; CraterKit lacks them)
Reuse from CraterKit (no new art): Rock_Small_A/B/C, Pebbles_Cluster, Bones_Small, Alien_Skeleton_Big, Dead_Shrub_A/B, Rock_Spire_Tall, Ramp_Rock_8m, Plateau_Rock_8x8, Cliff_Low_A, Cliff_Wall_Straight_A/B and Corner_In/Out, Ground_Patch_A/B/C, Wreck_Fuselage_Chunk, Wreck_Cargo_Container, Wreck_Panel_A/B, Wreck_Cable_Pile, Supply_Crate, Emergency_Crate, Checkpoint_Workbench, Floodlight_Post, Memory_Shard, Ember_Orb, the Critter_* wildlife.

New pieces the Blender agent builds (CraterKit lacks them); all low-poly flat shaded, ART_SPEC materials only (Glass_Shell, Glow_Magenta, Glow_Cyan, Glow_Orange, Ground_Sand, Metal_Hull, Rock_Cliff, Worm_Hide); origin at ground centre; Gibs files `_Gibs.fbx` for Collapsing_Ground_Slab, Glass_Boulder_Breakable and Glass_Barricade_Wall (each gib <= 80 tris). Budgets follow CraterKit: props <= 200, scatter pieces <= 450, boulders <= 600, walls/spires <= 600, ship pieces <= 800 (the pilot cockpit 1500), backdrop <= 800.

| Piece | Group | Size w x d x h (m) | Tris (budget) | Qty in chapter | Notes |
|---|---|---|---|---|---|
| Crystal_Dune_Large | dunes | 28 x 20 x 8 | 400 | 10 | soft glassy dune mound with crystal-vein glints; impassable boundary rows and chase banks; 3 yaw variants by mirroring |
| Crystal_Dune_Small | dunes | 14 x 10 x 3.5 | 250 | 20 | small crest/mound for dune fields and kite cover (low, readable top-down) |
| Sand_Drift_A | dunes | 8 x 3 x 0.6 | 80 | 200 | low wind-drift ridge, ground-hugging, tint matches Ground_Sand |
| Sand_Drift_B | dunes | 14 x 4 x 0.8 | 100 | 134 | long drift with a rippled surface |
| Glass_Shard_Field_A | shards | 6 x 6 x 1.8 | 300 | 77 | cluster of 9-12 upright glass shards 0.6-1.8 m; cover that blocks projectiles; glint cards on edges |
| Glass_Shard_Field_B | shards | 10 x 10 x 2.6 | 450 | 18 | dense field 2-3 m tall; thicket wall for boundaries and the Shard Field |
| Glass_Shard_Tall | shards | 1.5 x 1.5 x 3 | 80 | 66 | single tall shard for scatter and leading glints |
| Crystal_Spire_Small | crystal | 3 x 3 x 5 | 200 | 73 | Glow_Magenta tinted tip; spire stump perch (flat top) variants for Spitters |
| Crystal_Spire_Tall | crystal | 5 x 5 x 12 | 400 | 54 | main spire forest piece; Glow_Cyan seam; 2 variants |
| Crystal_Spire_Giant | crystal | 10 x 10 x 22 | 600 | 2 | landmark spire with a bright Glow_Magenta core; visible from the terrace |
| Crystal_Cluster_Low | crystal | 3 x 3 x 1.1 | 300 | 73 | waist-high magenta crystal cluster (<= 1.1 m cover rule), faint emissive |
| Crystal_Arch | crystal | 22 x 6 x 14 | 600 | 1 | natural crystal arch landmark (Moon Gate) |
| Crystal_Spray_Vent | chase | 3 x 3 x 0.6 | 200 | 53 | ground vent base with a socket for the spray VFX, 2 glow states (idle / firing), fan marker decal |
| Glass_Ground_Tile_Plain | ground | 8 x 8 x 0.2 | 80 | 79 | polished glass ground patch (placed over Ground_Sand), seamless on 8 m grid |
| Glass_Ground_Tile_Cracked_A | ground | 8 x 8 x 0.2 | 120 | 133 | cracked tile with Glow_Magenta seams |
| Glass_Ground_Tile_Cracked_B | ground | 8 x 8 x 0.2 | 120 | 72 | cracked tile with Glow_Cyan seams, different crack pattern |
| Glass_Crack_Span_Short | chase | 12 x 5 x 0.3 | 200 | 11 | a 4 m wide crack with a 5 m wide glass bridge variant (2 mesh states); crossable by roll |
| Glass_Crack_Span_Wide | chase | 24 x 7 x 0.4 | 250 | 2 | a 6 m wide fissure with glowing depth (finished below, no void); optional bridge |
| Collapsing_Ground_Slab | chase | 8 x 8 x 1 | 150 | 27 | slab that tilts and falls (animation Collapse, 0.6 s); exports a _Gibs with 6 chunks of 80 tris each |
| Glass_Boulder_Breakable | chase | 3 x 3 x 2.4 | 200 | 26 | shootable crystal boulder (2 hits); exports _Gibs with 5 chunks |
| Glass_Barricade_Wall | chase | 14 x 2 x 3 | 300 | 17 | shatterable glass wall (3-4 hits); exports _Gibs with 8 chunks |
| Leviathan_Burrow_Mound | leviathan | 24 x 24 x 3 | 400 | 3 | ring mound with a cracked rim, the eruption site and arena burst points |
| Leviathan_Tunnel_Mouth | leviathan | 14 x 14 x 2 | 300 | 1 | hole ring with a Glow_Green inner light, level exit to Ch5 |
| Leviathan_Trail_Ridge | leviathan | 10 x 6 x 1.4 | 150 | 14 | raised ridge segment (the worm moving underground), 2 states: calm / bulging |
| Leviathan_Shed_Plate | leviathan | 5 x 3 x 2 | 200 | 6 | glass plate shed by the Leviathan; arena hazard and debris |
| Oldship_Hull_Rib_Large | oldship | 6 x 3 x 18 | 600 | 16 | giant curved hull rib; rim walls of the ruins and the Crown; 2 variants |
| Oldship_Hull_Plate_A | oldship | 6 x 4 x 0.5 | 250 | 58 | buried alloy plate for the ruin ground |
| Oldship_Hull_Plate_B | oldship | 8 x 5 x 0.6 | 300 | 54 | larger tilted plate with rivet lines |
| Oldship_Engine_Nacelle | oldship | 14 x 6 x 5 | 800 | 4 | half-sunk ancient nacelle, Glow_Orange coal variant |
| Oldship_Fuselage_Half | oldship | 24 x 9 x 6 | 800 | 4 | cutaway fuselage shell, a cover mass at the arena rim |
| Oldship_Wing_Slab | oldship | 16 x 8 x 1.5 | 700 | 2 | fallen wing slab, climbable lip |
| Oldship_Cockpit_Pilot | oldship | 8 x 5 x 3 | 1500 | 1 | THE SKELETON PILOT COCKPIT: ancient ship nose, cracked canopy, pilot seat with a skeleton strapped in, dim cyan instruments (Glow_Cyan), interaction anchor for the salute; separate Skeleton mesh named Pilot_Skeleton so Unity can pose the head |
| Oldship_Debris_A | oldship | 2 x 1.5 x 1 | 150 | 70 | scatter alloy debris |
| Oldship_Debris_B | oldship | 3 x 2 x 1.2 | 200 | 59 | scatter alloy debris, bigger |
| Oldship_Pillar_Arch | oldship | 8 x 4 x 9 | 400 | 8 | collapsed arch fragments |
| Oldship_Cover_Slab | oldship | 4 x 1.2 x 1.1 | 150 | 23 | waist-high cover slab for the arena and the ruins (<= 1.1 m) |
| Oldship_Deck_Tile_8 | oldship | 8 x 8 x 0.3 | 100 | 59 | old deck plating tile for the arena floor |
| Oldship_Antenna_Mast | oldship | 1 x 1 x 14 | 200 | 4 | bent mast landmark with a dead light |
| Glint_Monolith | landmark | 5 x 5 x 40 | 500 | 1 | tall obelisk with a Glow_Magenta pulse; leads the player from the start |
| Glass_Thorn_Bush | dressing | 2 x 2 x 1.2 | 150 | 43 | dead glassy thorn bush (replaces Alien_Bush) |
| Glass_Grass_Tuft | dressing | 0.6 x 0.6 x 0.5 | 60 | 835 | sparse glinting glass-grass tuft (sways in the shader) |
| Backdrop_Dune_Tile_32 | backdrop | 32 x 32 x 6 | 400 | 822 | rolling dune ground tile, no walkable pieces |
| Backdrop_Glass_Mesa_A | backdrop | 60 x 50 x 40 | 800 | 33 total with B | far glass mesa |
| Backdrop_Glass_Mesa_B | backdrop | 80 x 60 x 30 | 800 | - | far glass mesa, long |
| Backdrop_Dune_Ring_Segment | backdrop | 16 x 8 x 30 | 600 | 266 | outer crystal ridge ring segment, double layer |

45 new pieces. Total budget of the new set (one of each) is about 16k triangles; the cockpit is the only piece above 800. Materials per mesh <= 4.

## Known limits
- Heights are targets for the greybox, not measured. Piece counts and tri budgets are design targets, not checked against the actual Blender export. Worm speeds, mistake costs and the 5-mistake margin need a phone play-test; the shader for Glass_Crack_Span depth must not show a void. Stalker visibility (shimmer) against the polished Mirror Flats needs tuning. Boss HP phases and the attack timers are placeholders.
