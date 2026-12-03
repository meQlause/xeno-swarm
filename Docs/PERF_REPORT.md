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
