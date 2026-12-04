# Task 13 perf report: 150 crawlers (decision D1)

Date 2026-12-04. Unity 6000.6.7f1 (Mono editor, active build target Android, IL2CPP), URP asset `PC_RPAsset` in the editor, Game view 2400x1080, desktop CPU. The editor is a proxy: use the ratios and the per-system ms, not the editor fps, to judge a phone.

## Setup (no test hooks committed)
Play mode in `CrashSite`. All runtime-only, driven by `execute_code`:
- Player HP raised to 100,000,000, virtual gamepad with `IgnoreFocus`, right stick held so the player fires continuously. Restored after.
- 150 crawlers spawned around the player by calling `BurrowSpawner.SpawnAt` on a ring (radius 14), then topped up every frame to keep at least 150 active. Pool size at the end: 162 (12 came from the wave director's first wave).
- `WaveDirector` stopped (`BurrowSpawner` disabled) and `XpOrbField` disabled during the run, otherwise the run was ended by a level-up pause or a wave 6 boss. Orb pull cost is a simple loop over the ledger and was not measured separately.
- Per-frame samples from `ProfilerRecorder` (frame sums), steady state, first 100 to 200 frames dropped.
- Phase A: swarm only, weapon off, 1722 frames. Phase B: weapon firing, kills and respawns, 1139 frames.

## Numbers (editor, ms per frame unless noted)
| Metric | Phase A swarm, no fire | Phase B swarm + firing |
|---|---|---|
| Frame wall time avg / p95 / max | 9.3 / 12.3 / 24.5 | 12.8 / 18.4 / 28.0 |
| Render-thread-free "CPU Main Thread Frame Time" avg | 6.1 | 7.5 |
| Scripts (`BehaviourUpdate`) avg / p95 / max | 1.78 / 2.60 / 3.73 | 1.75 / 3.45 / 7.63 |
| of which `Physics.OverlapSphereNonAlloc` (separation) | 0.41 | 0.30 |
| of which `Physics.SphereCast` (avoidance) | 0.26 | 0.20 |
| `Physics.Simulate` | 0.09 | 0.11 |
| Animators.Update (150 Animators, CPU sum over threads) | 0.59 | 0.56 |
| Skinned mesh update | 0.26 | 0.24 |
| ParticleSystem.Update | 0.04 | 0.43 |
| SetPass calls avg / p95 | 37 / 38 | 150 / 218 |
| Triangles | 240 k | 231 k (243 k peak) |
| Shadow casters | 617 | 587 |
| Visible skinned meshes | 163 | 153 |
| Managed alloc in player loop per frame | 27 B (11 of 1921 frames) | about 320 B (60 of 1239 frames) |

The ProfilerRecorder "GC Allocated In Frame" counter reads 10 to 48 KB per frame in the editor even when the game is idle or paused; it counts editor UI work and is not usable here. The numbers above come from bracketing the player loop (first and last system) with `Profiler.GetMonoUsedSizeLong`.

## Findings
- Crawler cost is small. Scripts + physics + animation + skinning is about 2.7 ms in the editor at 150 alive, about 20 percent of a 16.6 ms frame on a desktop CPU.
- Per-crawler Update (steering, separation query, one spherecast): roughly 0.01 ms each on desktop (1.8 ms scripts over about 160 crawlers). No per-frame allocation in the crawler path: with the weapon off the player loop allocates 0 B except 27 B average from the HUD health text under constant damage.
- Allocation with firing is about 320 B per frame average, in bursts on hit frames. Attribution by elimination: weapon off gives 0, and a direct call of `DamageNumbers.Show` allocates about 1 KB per call (DOTween sequence and tweeners, closures, TMP text). `DOTween.defaultRecyclable = true` did not change the rate. This is about 20 KB/s, a UI feedback cost, not a swarm cost.
- Animator culling is `AlwaysAnimate` (`m_CullingMode: 0` in `XenoCrawler.prefab`). In the test all crawlers were on screen, so culling would have changed nothing; not changed.
- Rendering: with no effects the swarm is only 37 SetPass calls (SRP batcher on, 163 skinned meshes). Firing raises it to 150 average, 218 p95, because each `VFX_CrawlerDeath` instance has 10 particle renderers using 8 different materials, plus the gibs system and the plasma hit and muzzle effects. This is the top rendering risk for mobile.
- Shadows: 617 casters, 4 cascades at 50 m, 2048 map in the editor asset. Not changed; check the Android quality asset on device.

## Fixes made
None. No hot spot met "clear and cheap": the crawler code is already allocation free and well under budget, the remaining allocation is DOTween-based UI, and the render cost is VFX content design. Code is unchanged, so the EditMode tests and lint are unaffected.

## Decision (D1)
Criterion: scripts + physics + animation under about 6 ms in the editor and 0 B in the crawler path. Result 2.7 ms and 0 B, so the pooled-GameObject MVP stays. No Jobs, Burst, flow field or VAT now. Revisit only if the device profile below shows scripts + animation above about 5 ms on the phone or the swarm alone under 50 fps.

## Remaining risks and next steps
1. Death VFX draw calls under heavy kill rate (150 SetPass in the editor, p95 218). Next step if the device is GPU or driver bound: merge the death effect into fewer renderers and one atlas material, and lower the effect pool size.
2. About 1 KB per hit from `DamageNumbers` (DOTween). Next step if GC spikes show on device: replace the tween with a small pooled struct animation driven by one `Update`.
3. 150 Animators at about 0.6 ms desktop may be 3 to 5 times that on a mid-range phone. Cheap options if needed: `AnimatorCullingMode.CullUpdateTransforms` on the crawler prefab, update every other frame for far crawlers, then VAT as a last resort.
4. 617 shadow casters including 163 skinned meshes: consider turning shadows off on crawlers on low quality.
5. XP orb pull cost and the boss fight were not part of this run.

## Profiling on a real device
1. File > Build Profiles > Android: tick Development Build, Autoconnect Profiler (optional: Deep Profiling Support off for timing runs).
2. Build and run to the phone over USB (or build, install the APK, use Window > Analysis > Profiler > Target: the device).
3. Reproduce the 150-crawler case: temporarily spawn 150 crawlers from a throwaway editor script or dev scene, not committed.
4. Read: CPU Usage (Scripts, Animation, Physics, Rendering), Rendering module (SetPass, batches), Memory > GC Allocated In Frame, and the Frame Timing module for GPU time. Targets: 16.6 ms frame at 60 fps, 0 B steady-state in swarm code.
5. For a GPU view use Android GPU Inspector or Snapdragon Profiler; for thermal behavior run at least 5 minutes.

## Android build configuration
Android module installed, active build target Android, IL2CPP backend, 2 scenes in Build Settings, Development Build currently off. No build was run in this task.

## After follow-up (2026-12-04)

### 1. Death VFX draw cost
`VFX_CrawlerDeath` now uses 2 materials instead of 8: `VFX_Atlas_Add` (additive) and `VFX_Atlas_Alpha` (alpha blend), both sampling one 1024x512 atlas `Assets/VFX/Textures/VFX_Atlas.png` (glow, ring, spark, goo splat, droplet, smoke tiles). Each particle system picks its tile with Texture Sheet Animation (Grid 4x2, fixed start frame, no animation) and its old per-material brightness through start color (the green tints share one hue, so only the HDR magnitude differs: the material holds the largest tint, start color scales it down). Alpha systems sort at order 0, additive at 1, so all instances batch their material runs across the whole screen. The 0.08 s white `Core` flash system was dropped (it only existed to use the white glow material). `CrawlerGibs` is already one renderer with one Lit material and was left alone.

Same harness as above, 150 crawlers topped up, weapon firing, then measured frames 600 on (3400 frames), XP orbs hidden (see the finding below):

| Metric | Before | After |
|---|---|---|
| SetPass avg / p95 / max | 63.8 / 76 / 93 | 55.7 / 63 / 68 |
| Draw calls avg / p95 | 1192 / 1211 | 1194 / 1210 |
| Death VFX materials | 8 | 2 |

The saving is about 8 SetPass on average (30 percent of the above-idle excess over 37). Draw calls are unchanged: particle renderers are not SRP-batched either way; the gain is fewer state changes. Screenshots: `perf_before_*.png`, `perf_after_*.png` in the scratchpad. The splat, burst, sparks and droplets read the same.

Finding that dominates the earlier 150/218 figure: every XP orb (`VFX_XPOrb`) has 3 particle renderers on 3 different additive materials (cyan glow, green glow, white star). With the orb field disabled the 200 orbs pile up and the swarm test shows SetPass 180 to 290 average, p95 500 to 590 (before and after the VFX change alike). In real play the player collects orbs, but a field of uncollected orbs is the real draw call risk. Next step: give the orb the same atlas treatment (one additive material for glow and star), or draw orbs with a single quad mesh.

### 2. DamageNumbers allocation
`DamageNumbers` no longer uses DOTween. Pooled labels are animated by one `Update` over a list of small structs (scale pop with out-back easing, rise with out-cubic, fade), and the text is set with `SetText("{0}", amount)`. Measured with the Mono-used-size bracket on a warm pool: `Show` x100 = 0 B, `Update` x100 with 100 active labels = 0 B (was about 1 KB per `Show`). Note a cold pool allocates when it instantiates new labels (about 9 KB each, once per pool slot).

### 3. Animator culling
`XenoCrawler.prefab` Animator is now `CullUpdateTransforms` (was `AlwaysAnimate`). Verified in play: off-screen crawlers still move toward the player (movement is script driven, root motion is off), the state machine and the `Footsteps.Step` animation event keep running, only skinned transform writes are skipped while the renderer is invisible. `BroodTitan` stays `AlwaysAnimate` (one large, nearly always visible animator; its attack timing is not worth the risk). With all 150 on screen there is no change in the editor numbers; the saving is for crawlers off screen.

### 4. TMP font churn
The four SDF assets were Dynamic with a nearly empty atlas, so every play session added glyphs and rewrote them. Each atlas now holds ASCII 32 to 126 (96 characters, one 1024x1024 page each) and is `Static`. No non-ASCII character is used by any script, prefab, asset or scene. A 45 s play session (wave 1 to 5 incl. boss, damage numbers, wave banners, 4 level-up cards, pause menu, game over) left all four font files byte identical (md5 before and after), and no missing-glyph warnings. The diff of the fonts is large (the atlas bytes are now serialized once).

### 5. Android quality and build
Android uses quality level `Mobile` which uses `Mobile_RPAsset`. Values: HDR on (kept, Bloom and the HDR particle tints above 1 need it), HDR precision 32 bit, MSAA off, render scale 0.8, main light shadow map 1024, 1 cascade, soft shadows off, additional lights per vertex without shadows. Changed: shadow distance 50 to 35 m. PC asset untouched.

Development build: Android, IL2CPP, ARM64, Development Build on, Autoconnect Profiler off, scenes CrashSite then SampleScene, to `D:\game\Builds\XenoSwarm-dev.apk` (outside the repo). Build time 12 min 14 s (733.7 s, incremental IL2CPP, 0 errors, 8 warnings: TMP large-method notes, pre-baked collision on `Ground_Crater`, Unity Services notices). APK size 56.2 MB (54.7 MiB). Not run on a device in this task.

## After follow-up 2 (2026-12-04)

### 1. XP orb draw cost
`VFX_XPOrb` had 4 active particle renderers (Core, Halo, Sparkle, Trail) on 3 additive materials (cyan glow, green glow, white star). Now: `Core` removed (a small brighter copy of the halo, added little), `Halo`, `Sparkle` and `Trail` use `VFX_Atlas_Add` with Texture Sheet Animation (grid 4x2, glow tile 0 for Halo and Trail, spark tile 2 for Sparkle), same sorting order, sizes and start colors rescaled to the atlas tint. The atlas and the material are unchanged. The orb is now a single hue (green) because the shared material carries the green tint; the old cyan core and cyan-to-green sparkles are gone.

Setup: play mode in `CrashSite`, player HP raised, `BurrowSpawner` and `XpOrbField` disabled, `XpOrbField.Drop` called 200 times on a ring of 2 to 12 m around the player (orbs never collected), 300 frames sampled after a 30 frame warmup (`ProfilerRecorder`, Render category).

| Metric | Before | After |
|---|---|---|
| SetPass calls avg / p95 / max | 521 / 531 / 540 | 45.7 / 47 / 47 |
| Draw calls avg / p95 | 854 / 858 | 681 / 685 |

Idle scene with no effects is about 37 SetPass, so 200 orbs now cost about 9 SetPass instead of about 485. Screenshots: `orbs_before.png`, `orbs_after.png` in the scratchpad.

### 2. AcidGlob MissingReferenceException on play exit
Not reproduced. Forced a boss (wave 5 by setting the director wave, and by invoking `BossSpawner.Emerge` directly), player HP raised, 3 attempts; each exited play mode with 3 globs in flight and the console stayed empty (no exception). Code read: `AcidGlob`, `AcidSpitter` (ObjectPool, release lambda), `BossController`, `BossSpawner`, `EffectPool`, `PrefabSpawner`. Globs have no OnDisable/OnDestroy, no tweens and no events; every release path runs from a live glob's `Update`, and the pool only calls `Destroy` on overflow. No evident root cause in the code, so nothing was changed. The in-flight count never exceeded 3 in the runs (pool size 9).

### 3. Development APK
Android, IL2CPP, ARM64, Development Build on, Autoconnect Profiler off, scenes CrashSite then SampleScene, `D:\game\Builds\XenoSwarm-dev.apk`. Build time 34.7 s (IL2CPP cache warm after the previous build, no C# change), 0 errors, 3 warnings (Ground_Crater pre-baked collision and two Unity Services notices). APK size 56.4 MB (53.7 MiB). The build rewrote `GraphicsSettings.asset`, `ProjectSettings.asset` (preloadedAssets), `UnityConnectSettings.asset` and the URP global settings; reverted with git checkout. Not run on a device.

## Addendum: grid flow field navigation (2026-12-04)
`ObstacleAvoidance` (one sphere cast per crawler per frame) was replaced by `ALS.Navigation`. Editor (Mono) numbers: 74x74 cells at 0.5 m; bake of the whole grid about 5 ms once at start (two layers); `FlowField.Rebuild` 0.35 to 0.39 ms per layer, run at most every 0.2 s and only when the player changes cell or a prop breaks (two layers, crawler and boss, about 0.7 ms per rebuild). With 166 crawlers alive: `BehaviourUpdate` 1.66 ms average (was 1.78 ms with the sphere cast), 987 of 992 frames with 0 B managed allocation in the player loop. Play test: 40 crawlers from the far side of the ship reached the player parked behind it (36 within 2 m after 15 s, all within 4 m, 0 stuck); a second wave of 40 into the pocket between ship and boulder: 0 stuck; the boss reached 3 m (its stop distance) around the ship; a broken barricade opened the gap in the next field rebuild (path cost 578 to 120).

## Addendum: crawler feel (2026-12-04)
Pose springs, attack lunge, hit punch, turn roll and emerge (`CrawlerPose`, `CrawlerLocomotion`) run in the crawler's Update and LateUpdate. Harness: play mode in `CrashSite`, `BurrowSpawner` disabled, player HP raised, 150 crawlers spawned on a ring of 14 m (157 to 162 active, they converge and attack in a clump), `ScriptRunBehaviourUpdate` and `ScriptRunBehaviourLateUpdate` bracketed with a stopwatch through `PlayerLoop`, Mono used size bracketed around the player loop, about 2500 frames after a 400 frame warmup, editor on desktop, same harness before and after.

| Metric | Before | After |
|---|---|---|
| BehaviourUpdate avg / max (ms) | 1.57 / 4.05 | 1.67 / 5.65 |
| LateUpdate avg (ms) | 0.11 | 0.40 |
| Update + LateUpdate (ms) | 1.68 | 2.07 (+0.39, +23 percent) |
| Frames with 0 B managed allocation | 2760 of 2767 | 2573 of 2588 |
| Largest non-zero frame | 16 KB (GC heap growth) | 16 KB (same) |

The extra 0.4 ms is the worst case where every crawler is attacking (attack offset keeps the pose active, so each LateUpdate writes the armature transform). Settled crawlers skip the springs and the transform write (the emerge spring runs 1.2 s, the punch spring 1.2 s per hit, roll only while turning). No per-frame allocation was added; non-zero frames are the same sparse heap-growth steps as before.
