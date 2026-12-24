# TODO

## Open questions (skill tree, see STORY.md "Progression")
- [ ] Are the three branches (Phantom, Juggernaut, Instinct) right?
- [ ] Keep trade-off nodes (Heavy Frame, Glass Cannon, Big Bore), or make every node a pure bonus?
- [ ] Respec free at workbenches, or paid?

## Next big steps (after the maps)
- [ ] Prolog and Chapter 1: crash cutscene and the tutorial in the crater; first playable Story mode.
- [ ] New alien AI: Spitter, Burrower and the others behave as designed; try them first in Survival mode.
- [ ] Alien animations in game: Animator controllers per alien and boss (idle/move/attack/hit/death states,
      transitions, loops), wired to their behaviour; Mimic Disguised -> Transform; Hive Warden ArmorBreak phase 2.
- [ ] Boss behaviour: Myco Mother, Dune Leviathan (incl. the chase sequence), Hive Warden, The Rememberer,
      Heart of the Hive (attack patterns, phases, weak spots).
- [ ] New weapons in game: Shotgun, Laser Rifle, Rocket Launcher (firing behaviour, projectiles, muzzle flash,
      sounds, weapon switch, upgrade tiers), using the imported models.
- [ ] Skill tree system: the skill tree screen and its effects.

## Story follow-ups (from the checkpoint work)
- [ ] Story mode: stop level-up cards (XP orbs) in Story; progression there is Scrap + Ember.
- [ ] Checkpoint: own sound, screen fade on death/respawn, respawn facing the path, tunables into a ScriptableObject.

## Imperfection / texture pass (user 2026-12-04: nothing perfect, symmetric or AI-looking)
- [ ] Re-run CraterKit and CanyonKit with the ART_SPEC "Imperfection rules" (vertex jitter, no symmetry, baked vertex
      colour detail) after the MarshKit agent proves the approach; re-import into Unity.
- [ ] Unity environment shader: palette colour x vertex colour + small triplanar grunge noise, base grime, top dust;
      apply to environment materials (and the vegetation sway shader).
- [ ] Ground detail: decals/patches (cracks, stains, scorch, sand drifts) scattered irregularly.

## Ch6 IceKit leftovers
- [x] Models, keycard doors, Lyra's room, open cages, cart and stains (Docs/Ch6_Props.md).
- [x] 3432 single-mesh props in the Ch6 area scenes lay on their side; now upright, flat pieces follow the terrain.
- [ ] Look at Ch6 in Unity after that change: snow mounds in A2 reach over the main path, dome edge touches it in A7.
- [x] Same yaw-only rotation in the Ch2, Ch3, Ch4, Ch5, Ch7 and Ch8 area scenes: 15310 props upright, 276 hanging pieces left
      lying, 324 props moved off the player's sight line. Not opened in Unity yet.
- [ ] Hang Moss_Rope_Long, Moss_Veil_Hanging, Hive_Membrane_Drape, Hanging_Cable_Loop, Light_Hall_Fluorescent and Drip_Source
      from something; they lie on the ground for now.
- [ ] Ch8_LastLight_C2: 13 Root_Lane_Telegraph_Decal sit under the ground, since static ones read as a boss attack. Remove them.
- [ ] Fog_Volume_Card_Cluster (Ch3) has an opaque material and reads as a solid block.
- [ ] Fence_Run_24m lines in A4 and A10, by hand on the terrain.
- [ ] Specimen_Cage_Big, Bed_Single, Frozen_Snowcat, Keycard_Pickup and Terminal_Server_Rack show two or three states at once.

## Zone streaming (user 2026-12-04: implement now, right after the instanced vegetation)
- [ ] Ch1: each area A1-A7 as an additive scene (dressing, vegetation data, lights, critters, encounters' local
      objects); main scene keeps terrain, mountains, player, camera, systems, checkpoints. ChapterZone triggers load
      the next area(s) ahead and unload areas behind; respawn at a checkpoint loads its area before placing Kai.
- [ ] Measure device memory before/after; same pattern for Ch2-Ch8.

