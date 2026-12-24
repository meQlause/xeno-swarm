# MECHANICS — Xeno Swarm: Last Light (approved 2026-12-03)

Endless twin-stick survival in the Crash Site crater. Survive waves of Xeno Crawlers, a Brood Titan every 5th wave.
No win state: the run ends when the player dies. Score = wave reached, kills, seconds survived (`GameOverScreen`).
Every number below is a starting value, stored in a ScriptableObject under `Assets/Data/<Module>/`, tuned in play-tests.

## 0. Decisions (D1–D4 approved 2026-12-03, D5 approved 2026-12-13)
| # | Question | Proposal |
|---|----------|----------|
| D1 | Swarm tech | MVP: pooled GameObject crawlers (seek + separation), hard cap **150 alive**. Target: 150 crawlers at 60 fps on a mid-range Android phone. If the profiler misses it, switch to Jobs/Burst + flow field + VAT (task 13) |
| D2 | Weapon unlocks | Only Plasma Blaster has art. Slots 2–4 show locked. Shotgun / Laser / Rocket come later as "New weapon" cards |
| D3 | Level-up | Game pauses, 3 cards, pick 1 |
| D4 | Retry | Retry reloads the scene. Best wave is saved on the phone |
| D5 | Multiplayer | Co-op survival, 2 players, online. A separate milestone, not started; until it starts every new runtime file follows the MP-readiness rules (CODING_STANDARDS section 9) |
| D5a | Server | Dedicated: Linux Server build on the project VPS (Indonesia/Singapore, 2 GB), systemd auto-restart. No host phone |
| D5b | Netcode | Netcode for GameObjects, server mode; Android clients connect directly to the VPS IP, no Relay |
| D5c | Level-up | Never pauses in MP: cards show as a small overlay, the run continues |
| D5d | XP | One team level, card picked alternately |
| D5e | Friendly fire | Bolts pass teammates, blasts never hurt them |
| D5f | Waves | Crawler count +50% for 2 players, alive cap stays 150 |
| D5g | Modes | Co-op is wave mode only; story mode (cutscenes, story bosses, save) stays single-player |
| D5h | Death | A dead player spectates the teammate and respawns at full HP when the next wave starts; game over only when both players are dead |
| D5i | Upgrades | Level-up cards apply to the whole team; clients show the team XP bar, no XP orbs. A picker idle past the pick timeout gets a random card |
| D5j | Session reset | After a co-op game over the server starts a fresh run by itself (wave 1, full HP, XP and upgrades reset) once the game-over screen has shown; no process restart needed |
| D5k | Heavy weapons, weapon cards, supply pod | Server-authoritative. Each player owns one heavy slot; the server keeps its ammo, reload and fire gate and simulates every fire style from a fire request with slot 1 (same als.fire message as the pistol; the als.shot relay adds the weapon index, so teammates see and hear the shot of that weapon through `TeammateShotFx`, visual only). The weapon card is the last card of every third team level and equips only the picker. The supply drop (every second wave cleared) lands near the team centroid; the first living player to reach it wins, the pod vanishes for everyone and equips that player (same weapon refills). Every wave clear refills each player's heavy; no ammo drops in co-op |
| D5l | Melee and dodge | Server-authoritative, requested over the same als.fire message (slot 2 = melee, slot 3 = dodge). Melee auto-swings on the client when the pistol is empty or reloading and a ghost is in the arc; the server validates the cooldown (FireGate with rate tolerance), strikes from the avatar position with the single-player damage, and relays the swing so teammates see the slash arc. Dodge movement stays client-side; the server validates the roll cooldown and charges with the team stats (Flicker Roll) and gives the avatar invulnerability for the roll, so enemy hits on the avatar are evaded. Requests from dead players are dropped; a session reset clears the dodge state. Melee and dodge requests travel reliably (slots 2 and 3 use reliable delivery on the same message) so a dropped packet cannot lose a hit or the roll invulnerability; pistol and heavy stay unreliable |
| D5m | Props | Wave-mode props are server-authoritative: only the server's blasts hurt enemies and breakables, and co-op barrel blasts never hurt players (like D5e). On clients barrels, barricades and crystals are cosmetic (effects and sound only, no damage, no orbs); when a server barrel explodes the server tells the clients (als.barrel) and the client barrel detonates too. Crystal orbs drop on the server only and feed team XP. Workbench, heal fields, ammo and item pickups exist only in story mode, which stays single-player (D5g), so co-op has none. Late joiners do not receive barrels destroyed before they connected |
| D5n | Launching co-op | Dedicated server: `XenoSwarm -batchmode -nographics -server [port] -logFile server.log` (default port from `Assets/Data/Net/NetLaunch.asset`, 7777; open UDP on the VPS). Command-line client: `XenoSwarm -client <ip> [port]`. Players: main menu CO-OP, enter the server IPv4 and an optional port (the last values are remembered), CONNECT loads wave mode and joins; a status screen shows connecting, connected, failed (after `Connect Timeout Seconds` in NetLaunch.asset, default 10) or disconnected, with BACK to the menu. Either launch argument skips the menu and loads the wave scene directly. Plain menu play stays offline |

## 1. Player (`ALS.Player`) — data `PlayerData`
- Left stick moves: speed 6 m/s, acceleration 40 m/s², stop 50 m/s², dead zone 0.15. `CharacterController`, stays inside the arena radius.
- Right stick aims. Stick past 0.35 → body turns to it (900°/s) and the weapon fires automatically.
  Right stick idle → body faces move direction, no firing.
- Aim assist: when an enemy is within 12° of the aim direction and 14 m, aim snaps to the nearest one.
- Legs: Animator 2D blend tree on the move vector in body space → Run_Forward / Run_Back / Strafe_Left / Strafe_Right,
  Idle under 0.1 m/s. Upper body: Shoot, Hit, WeaponSwitch, Death.
- **Boot glide** (visual only; `GlideGate`, `GlidePose`, `GlideRig`, data `Assets/Data/Player/Glide.asset`): moving more than 60° away
  from the facing at 2.6 m/s or faster lifts Kai 0.28 m on small boot jets instead of running backward or sideways. Ends under 45°, or
  after 0.12 s under 1.6 m/s. The body leans 16° into the travel around the hips, the spine counters 85% so the gun stays level, the
  legs trail behind. Weight spring f 2.2 Hz, zeta 0.85. The Animator plays Idle under it, so no footsteps. Off during the roll and
  after death, jets off during the jet jump. Speed, collider, aim and bolts do not change. Co-op avatars glide too (`NetAvatarPuppet`).
- **Run carry** (visual only; `CarryGate`, `RunPose`, `RunRig`, `ArmIk`, data `Assets/Data/Player/Run.asset`): running without aiming lowers
  the weapon across the chest with both hands on it, one grip per hold style. Aiming, reload, melee or vent raises it within 0.09 s;
  it lowers again after 0.4 s without them, so quick aim taps never drop it. The muzzle transform stays at its aim place meanwhile, so
  the first shot starts from the usual point. While running the torso leans 9 degrees, hips and chest twist against each other with
  the stride, the body bounces 5 cm and the head cancels 85% of it. While aiming the sway is 55% and the hands stay on the aim pose.
  Co-op avatars do the same; `PuppetAim` reads aiming from a teammate's shots or from facing away from the travel direction.
- Weapon models point along the hand socket's -Y (`WeaponV2Builder.SocketTurn`); `WeaponRecoilRig` kicks along the model's own forward.
- HP 100, 0.5 s invulnerable after a hit, no regen (an upgrade adds it). Death → Death clip → Game Over after 1.5 s.
- Firing slows movement to x0.85 (`PlayerFeelData.FiringSpeedScale`). Leg playback speed = actual speed / stride speed of the direction (`LegSpeed` animator parameter; forward 6, backward 3.25, sideways 2.87 m/s, the last two measured from the clips), idle plays at 1.
- Feel (visual only, `PlayerVisuals` in LateUpdate, springs = `SecondOrderDynamics`, data `PlayerFeelData`; gameplay yaw, aim and bolts stay exact):
  - Shot recoil: each shot kicks the spine back 4 cm and pitches it up 5 degrees, spring f 6 Hz, zeta 0.45 (limit 1.5 stacked shots).
  - Lean: body tilts toward acceleration, max 10 degrees (full at 15 m/s^2), spring f 3 Hz, zeta 0.6.
  - Turning: the visual body yaw follows the gameplay yaw through a spring f 5 Hz, zeta 0.7.
  - Hit flinch: spine pushed 10 degrees along the damage direction, spring f 4 Hz, zeta 0.4, plus 0.3 m knockback (v0 = 3.6 m/s, decay 12 /s) moved through the CharacterController.
- **Roll and jet jump** (two separate moves, neither can overlap the other, neither works while dead, paused or in level-up; firing stays possible and follows the aim stick in both)
- Roll (`DodgeController`, `DodgeStateMachine`, `DodgeRules`, data `DodgeData`; input action `Roll`: Space, gamepad south, HUD button above the aim stick with a cooldown ring that drains):
  - Grounded: no hop, the body stays on the ground. 4 m along the move stick (facing when the stick is under 0.3), 0.45 s, 0.04 s anticipation crouch (scale y 0.9), 0.12 s landing, 2.5 s cooldown after landing (`DodgeData`). Not available while a jump is in progress.
  - Phases: Ready, Anticipation, Airborne (the roll itself), Landing, Cooldown.
  - Invulnerable for the whole roll. Enemy colliders are ignored during the roll (`excludeLayers`), solids still block; on landing overlapping enemies push the player out by 0.6 m.
  - Visual only (`PlayerVisuals`): one full 360 degree forward roll around the axis perpendicular to the travel direction, pivoting about the body centre (0.9 m up, `DodgeData.RollPivotHeight`), smoothstep eased (`DodgeRules.RollAngle`), tucked to scale y 0.75 eased in and out over the first and last 20% (`DodgeRules.TuckScale`).
  - Feel: landing squash (y 0.85, xz 1.08) recovering through a spring (f 5 Hz, zeta 0.4), landing dust, camera impulse 0.25, sound `Roll` (armour and cloth scraping gravel ending in a soft heavy body thud, 3 variations).
  - Dust (`RollFx`, pooled, one burst prefab and one trail system per scene tint: `VFX_RollBurst_*`, `VFX_RollTrail_*`, `_Sand` in CrashSite, `_Moss` dusty moss-brown in Ch1): a dust and gravel spray kicked up against the roll direction at the start with 6 pebbles that skip on the ground (particle world collision, bounce 0.45), a low dust trail emitted by distance along the path, the existing `LandingDust` puff at the end.
- Jet jump (`JumpController`, `JumpRules`, data `JumpData` in `Assets/Data/Player/Jump.asset`; input action `Jump`: E or LeftShift, gamepad north, second HUD button left of the roll button):
  - Boot thrusters lift Kai 2.7 m (`PeakHeight`) in 0.9 s of air time (`AirSeconds`): a fast burst up (35% of the time, `RiseFraction`, ease-out) then a slow hang and drop (`JumpRules.Height`). Uses the same phase machine as the roll with no anticipation: Airborne, Landing 0.12 s, then Cooldown.
  - The stick keeps moving Kai in the air at normal speed and firing works. Enemy colliders are ignored while airborne, so Kai can hop over a swarm; landing pushes overlapping enemies out. The jump is a height value lifted onto the model (`PlayerVisuals`); the CharacterController, the bolts (shooter feet height) and the camera stay on the ground.
  - Out of crawler melee reach: while the height is above `ReachHeight` (0.5 m) crawlers neither start an attack nor deal contact damage (`IMeleeReach`, read by `CrawlerController`). Bosses and their projectiles are unaffected.
  - Cooldown 6 s (`CooldownSeconds`) starting at the landing; the HUD ring is a refill gauge (empty at take-off, filling up, full = ready, `JumpRules.Refill`), not stamina. A quiet `JumpReady` click plays when it is full.
  - Feel: `JetFx` shows two gas plumes from the feet pointing down (pale blue-white gas with a warm core) and gas rising around the legs during thrust; on landing a small gas puff (`VFX_JetPuff`), `LandingDust` and camera impulse 0.25. Sounds `JumpStart` (gas ignition hiss over a low rumble), `JumpLand` (boot impact on dirt plus a gas puff), `JumpReady`, 3 variations each.
  - More jump effects (`JetFx`, pooled, tinted per scene like the roll): at take-off a ground blast ring of dust and flattened grass-coloured debris (`VFX_JetBlast_*`) and a bright additive flash at each boot (`Flash` child of the plume); the plumes only burn while the burst rises (first 35%), with a thin fading gas trail behind the feet; sparks and embers fall from the boots during the hang (`VFX_JetEmbers`, stop at landing); on landing a gas puff plus a small dust ring (`VFX_JetPuff_*`).
- Overheat feedback (visual only, `WeaponHeatFx` + `VentPose` + `OverheatLabel`, wired by `HeatWiring` from `WeaponMount.Heat` events; data `HeatFxData`, `PlayerFeelData`): the blaster coil tints from cyan to orange-red with heat (`MaterialPropertyBlock`), red flash and steam burst on overheat, light vapour from the muzzle while locked, blinking OVERHEAT label above the player, gun arm raised 45 degrees muzzle-up and tilted 40 degrees with a small shake while locked, rack-back kick plus a cyan ready sparkle on cool down.
- Bolt impacts (`BoltImpact`): hit VFX and damage numbers appear where the camera ray through the bolt's visual tip meets the hit collider (fallback: closest point on the collider), so the flash sits on the visible surface of the enemy.

## 2. Combat rules (`ALS.Combat`, plain C#, tested first)
- `damage = round(base × (1 + damageBonus) × (isCrit ? critMultiplier : 1))`, crit when `roll < critChance`.
- Random rolls go through an `IRandomSource` so tests are deterministic.
- `Health`: current, max, `Damaged(DamageInfo)`, `Died` events. `DamageInfo` = amount, isCrit, point, direction.

## 3. Weapons (`ALS.Weapons`) — data `WeaponData`
| Plasma Blaster | Value |
|----------------|-------|
| Damage / fire rate | 10 / 8 shots per s |
| Bolt speed / range | 40 m/s / 18 m |
| Spread / pierce | 2° / 0 |
| Crit chance / multiplier | 10% / ×2 |
| Knockback | 0.5 m |
**Bolt rules (2.5D, `BoltCaster`, `BoltRules`, `BoltGround`, data `WeaponData`)**
- A bolt hits an enemy in its path whatever the height difference: the enemy test is a tall vertical capsule cast along the horizontal (XZ) path (`EnemyReach` 40 m up and down), so uphill, downhill, above or below all count.
- Props, scenery and the terrain (`Ground` layer) block bolts in 3D. The flight line leaves the shooter at feet height + `BoltHeight` and is tilted once, at launch, to the slope of the ground under the shooter (ground sampled at the feet and `ProbeAhead` 2.5 m ahead, clamped to `MaxSlope` 0.7). Ground that rises above that line (ridge, hill, cliff) stops the bolt, so an enemy behind it cannot be shot; ground the shooter stands on does not. The first thing hit, enemy or blocker, wins.
- A bolt never hits the shooter: every collider under the shooter is skipped by the cast.
- Explosions (the explosion upgrade) also hurt Kai: `BlastMask` covers the `Enemy` layer and `Default`, the layer of the player, so a blast within 1.5 m of Kai damages him for the blast fraction (40% of a bolt) through the normal damage path, i-frames from a roll still protect him. Barrels, barricades and crystals are on the `Props` layer and are not part of the mask, so nothing chain-reacts from bolt blasts.
Bolts are pooled; hit = `VFX_PlasmaHit`, muzzle = `VFX_MuzzleFlash`, shell = `ShellEject`. Bolts stop at barricades and at every solid scenery object (rocks, ship, debris, damaged barricades).

**Overheat (no ammo)** � pure rule `HeatGauge`, numbers in `WeaponData`
| Rule | Value |
|------|-------|
| Heat per shot (a multi-bolt volley counts once) | 0.045 of the bar, so 23 shots fill it, about 2.8 s of continuous fire at 8 shots per s |
| Cooling | 0.6 of the bar per s, starts 0.25 s after the last shot |
| Overheated | bar at 100%: firing locked until the bar reaches 0, cooling takes a fixed 1.5 s, no delay |
| Feedback | active weapon slot ring fills with heat (cyan), turns red and blinks while locked; `overheat` sound (steam hiss + beeps) at lock, `weapon_ready` click at unlock |
Rapid Fire raises shots per s but not heat per shot, so it overheats sooner (trade-off kept). Tap fire (about 3 shots per s) never reaches the limit.

## 4. Enemies (`ALS.Enemies`)
**Xeno Crawler** — data `EnemyData`
- HP `20 × (1 + 0.15 × (wave − 1))`. Speed `3.5 × (1 + 0.02 × (wave − 1))`, max 5.5 m/s.
- Seeks the player, keeps 0.8 m apart from other crawlers, walks around props.
- Navigation (`Enemies/Navigation`, namespace `ALS.Navigation`, data `NavSettings`): a grid flow field. `NavGrid` 0.5 m cells over a 37 m square, baked at start with `Physics.CheckBox` on the Props layer, obstacles inflated by the agent radius (crawler 0.35 m, boss 1.2 m, two layers). `FlowField` (8-neighbour, 10/14 costs, no corner cutting, ring-buffer queue, zero allocation) is rebuilt toward the player's cell at most every 0.2 s, only when the player changes cell or a prop breaks. A crawler or the boss walks along the direction of its cell; within 2 m with a clear grid line of sight it seeks the player directly. Breaking a barricade, barrel or crystal re-bakes only the cells around it. Unreachable cells point straight at the player; a blocked target uses the nearest walkable cell; a blocked cell points to its best walkable neighbour, so knockback cannot trap a crawler.
- Attack: in range 1.2 m → 0.4 s wind-up (Attack clip) → 10 damage → 1 s cooldown.
- Hit: white flash 0.06 s + knockback. Death: gibs + `VFX_CrawlerDeath`, drops 1 XP orb.
- Feel (visual only on the `Armature` child, `CrawlerPose` springs = `SecondOrderDynamics` in LateUpdate, data `CrawlerFeelData`; colliders, hit test and flow-field movement unchanged except where stated):
  - Per individual at spawn (`CrawlerVariation`): speed +-10 percent (gameplay), scale +-8 percent, random animation cycle offset, animator speed = actual speed / 3.5 m/s.
  - Turning: max 360 deg/s (`EnemyData.TurnSpeed`) and velocity acceleration limit 25 m/s^2 (`CrawlerLocomotion`); body rolls into turns up to 12 degrees (full at 360 deg/s), spring f 4 Hz, zeta 0.7.
  - Emerge: visual y -0.6 m to 0 with overshoot, spring f 2.5 Hz, zeta 0.5 (about 0.4 s to first reach 0); gameplay unchanged.
  - Attack: wind-up backs the visual off 0.2 m (smoothstep over 0.4 s); strike lunges 0.6 m in 0.12 s (ease-in cubic from the back-off), recovers in 0.3 s. The hit test stays at range 1.2 m.
  - Hit: scale punch 1 to 1.15 and back (spring f 5 Hz, zeta 0.4; crit x2 = 1.3), stagger speed x0.4 for 0.15 s (gameplay), knockback as before.
  - Death: visual launched along the hit direction plus up at 4 m/s with gravity 9.81 and spin 720 deg/s for 0.15 s, then `VFX_CrawlerDeath` and gibs play at the visual position (Died event, XP and kill count fire immediately).
  - Poses stop updating and writing transforms once settled (`CrawlerPose.NeedsApply`).

**Waves** — data `WaveTable` (plain C# `WaveRules`, tested first)
- Crawlers in wave `n`: `12 + 6 × (n − 1)`. Spawn rate `min(4 + 0.5 × (n − 1), 12)` per s. Alive cap 150.
- Active burrows `min(6, 2 + n / 2)`. A burrow rumbles (`VFX_BurrowRumble`) 1 s before it spawns.
- Wave ends when all its crawlers are dead → 3 s break → banner "WAVE n" + `wave_start`.
- Every 5th wave is a boss wave: Brood Titan + half the normal crawlers.

**Brood Titan** — data `BossData`
- HP `1500 × (1 + 0.5 × (bossIndex − 1))`, speed 2 m/s. Enters with Roar (1.5 s) + big camera shake.
- Player within 5 m → Stomp: 0.8 s cracked red disc warning, 25 damage in 4 m, look `Titan_Stomp`.
- Otherwise every 3 s, alternating: Spit (3 `AcidGlob`, 20° fan, 15 damage each, look `Titan_Spit`) or Spawn (8 crawlers).
- Death: `BroodTitan_Gibs` + `VFX_BossDeath` + long hitstop.
- Heavy feel (visual only on the `Armature` child, `BossPose` spring f 1.4 Hz, zeta 0.55, data `BossFeelData`; attack timings unchanged): during the 1.5 s roar the body rears up (pitch -22 degrees, lift 0.35 m); during the 0.8 s stomp telegraph it rises 0.5 m and leans back 12 degrees, the stomp slams it down (kick 9 degrees, 0.3 m). Every footstep (`Footsteps.Step` animation event) gives a camera impulse 0.12 (`FeedbackData.BossStepImpulse`).

**Alien kinds** — data `EnemyData.Aliens` (`XenoCrawler.asset`), behaviours in `Enemies/Alien`, rules tested first
- `CrawlerController` asks one `AlienBehaviour` per kind for an intent (move, strike, form, cue). `AlienWorld` holds what they share: noise, spore clouds, ambush tells.
- Spitter: keeps firing, runs back when the player is within 5 m until it is 8 m away, then stands for 2 s.
- Burrower: tunnels unseen and unhittable, dust tell for 1.5 s, erupts in 2.2 m, stays up 4 s, dives again.
- Stalker: cloaked orbit at 6 m, shows itself 0.5 s before a 9 m lunge, visible until it recovers.
- Carapace: front 70 degrees each side takes 15 percent, back 60 degrees each side takes double; turns at 30 percent speed.
- Mimic: stands disguised until the player is within 10 m (or 12 s), takes x2.5 while it transforms, then lunges.
- Hollow: hunts by noise only. Steps 10 m (walking slowly 2 m), pistol 30 m, heavy weapons 38 m, being hurt 16 m; touching it within 3 m also wakes it.
- Sporeling: bursts on contact or death and leaves a 2.2 m see-through cloud for 4 s, 6 damage per second (look: `CLOUDS` in `Tools/StrikeVfx`).

**Attack looks** — data `StrikeLook` (`Assets/Data/Enemies/Strikes`), code in `Enemies/Strike`, assets generated by `Tools/StrikeVfx`
- Every alien kind (`EnemyData.Aliens`) and every boss move (`BossMove._look`, `BossData._looks` for the Titan) names one look: gather, tell, strike, flourish and wake effects, ground marking, wind-up and strike sound.
- Red rim and rising fill always mean danger; the pattern inside belongs to the boss. Green stays for weak spots. What stays behind after a strike is dark, never red.
- `StampEffect` prefabs hold one set of particle systems per effect in the scene; the first use creates it, later attacks move it and emit. `maxParticles` is the budget.
- Wind-up clips are paced so the blow lands when the telegraph ends (`_contactSeconds`). Damage and timing do not depend on looks.
- Clips the first rigs lacked (`Tools/StrikeClips`): Hive Warden spine volley and brood call, Leviathan sand pulse, Heart pore spit and heartbeat, Mimic lunge.
- Bosses publish a `BossCue` (telegraph, strike, volley, settle, expose, quiet) with its areas. `BossShow` plays it on the host and `NetCueChannel` sends it to co-op clients, where globs are shown but deal no damage.

**Boss patterns** — data `BossData.Pattern` (`Assets/Data/Story/Ch*/Boss.asset`), code in `Enemies/Boss/Pattern`, rules tested first
- A boss with moves in its pattern uses `PatternMind`; one without (Brood Titan) keeps `BossBrain`.
- Each `BossMove` has a shape (circle, cone, lanes, ring, rain, volley, summon, dash, blink), a health window, timings and an optional exposed time. The longest-waiting ready move goes next.
- Red ground marks show where a move will land; a green disc under the boss means its weak spot is open.
- Myco Mother: 6 root lanes, spore ring, core open 3 s every 12 s (x2); Sporelings and Crawlers from 65 percent; poison rain and 5 s openings from 30 percent.
- Dune Leviathan: 34 m dive at 17 m/s, head slam, glass spit; adds, quake ring and shard rain from 65 percent; +25 percent speed and a 3 s opening after each slam from 30 percent.
- Hive Warden: armoured front (25 percent), claw sweep, acid lanes, slam, eggs; at 50 percent the armour breaks and it charges (a miss opens it for 3 s) and drops stalactites.
- The Rememberer: lash and grab open it (x2.5) when they miss; whisper ring, teleport strikes, Mimic copies.
- Heart of the Hive: does not move, takes half damage until open; 6 spokes, spore volley, wall roots then 5 s open from 66 percent, shock ring from 33 percent.

**Leviathan chase** (Ch4) — data `PursuitTuning` on `ChapterPursuit`
- Starts 55 m behind at 5.5 m/s, 7.5 m/s for 2 s after the player is hurt, 6.2 m/s beyond 85 m. Under 12 m it marks the ground for 0.6 s and lunges, then falls back to 20 m, once per 15 s. After 3 fails the base speed drops 10 percent.

## 5. Progression (`ALS.Progression`, plain C#, tested first) — data `ProgressionData`, `UpgradeData`
- XP orbs (`VFX_XPOrb`): pulled in within 3 m at 15 m/s, `pickup_xp`. Cap 200 orbs on the ground (oldest merges).
- XP for next level: `round(5 × level^1.3)`.
- Level-up: pause, roll 3 different cards. Rarity weights: Common 60, Rare 28, Epic 10, Legendary 2.
  An upgrade at its max stacks is not offered.
- `Rarity` moves from `ALS.UI` to `ALS.Core` (shared type). Progression owns `UpgradeData`; Game maps it to `CardData`.

| Upgrade | Rarity | Effect | Max |
|---------|--------|--------|-----|
| Sharp Rounds | Common | +15% damage | 5 |
| Rapid Fire | Common | +12% fire rate | 5 |
| Light Boots | Common | +8% move speed | 3 |
| Thick Armor | Common | +20 max HP, heal 20 | 5 |
| Magnet | Common | +40% pickup radius | 3 |
| Weak Spot | Rare | +5% crit chance | 4 |
| Piercing | Rare | +1 pierce | 3 |
| Nanobots | Rare | +1 HP per s | 3 |
| Triple Tap | Epic | +1 bolt, 10° spread | 2 |
| Blast Radius | Legendary | bolts explode, 1.5 m, 40% damage | 1 |

## 6. Map (`ALS.Map`) — data `PropData`
| Prop | HP | Behaviour |
|------|----|-----------|
| Barricade | 60 | Blocks crawlers and bolts. Below 50% → `Barricade_Damaged`. Breaks → gibs + `VFX_BarricadeBreak` |
| Energy barrel | 15 | Explodes: 60 damage in 4 m to enemies, 20 to the player, chains to other barrels, `VFX_BarrelExplosion` |
| Crystal | 30 | Shatters (`VFX_CrystalShatter`), drops 3 XP orbs |
Arena = crater radius; burrows are the 6 spawn points. Props do not respawn during a run.
Solid scenery (boulders, crashed ship, ship debris, damaged barricades) has box colliders on the `Props` layer: the player cannot walk through, crawlers and the Titan steer around them, bolts and acid globs stop on them. Cliffs, burrows and the ground are not solid (the arena radius keeps the player in; burrows are spawn points).

## 7. Feedback (`ALS.Feedback`) — data `FeedbackData`
- One time owner in Core (`TimeScaleController`): requests from Pause, LevelUp, Hitstop; the lowest scale wins.
  All UI tweens use unscaled time.
- Hitstop: player hurt 0.04 s, barrel 0.06 s, boss death 0.12 s.
- Camera impulse (Cinemachine): per shot tiny, explosion medium, stomp / roar big.
- VFX pool for every `VFX_*` prefab. Damage numbers on every hit, crits big.
- Multi-kill: 5 kills within 0.3 s → `multi_kill` sound.

## 8. Audio (`ALS.Audio`)
- `SfxPlayer`: pooled AudioSources (24 voices), clip variations, ±6% pitch jitter, per-sound cooldown and max voices.
- `Footsteps` moves onto `SfxPlayer` (its static dictionary goes). Music later.

## 9. Game (`ALS.Game`) — `GameBootstrap` wires events to UI
| Gameplay event | UI call |
|----------------|---------|
| Player health changed | `HealthBar.SetHealth`, `DamageFlash.Play` on hit, `LowHealthAlarm` under 30% |
| XP / level changed | `ExperienceBar.SetExperience` |
| Level-up | `LevelUpPanel.Show(cards, onPick)` |
| Wave started | `WaveLabel.SetWave`, `BannerView.Show("WAVE n")` |
| Boss spawned / hit / died | `BossBar.Show` / `SetHealth` / `Hide` |
| Weapon selected / locked / cooldown | `WeaponBar.Select` / `SetLocked` / `SetCooldown` |
| Enemy damaged | `DamageNumbers.Show(point, amount, isCrit)` |
| Pause pressed (button, Android back, app sent to the background outside co-op) | `PauseMenu.Show`; Resumed / RestartRequested / QuitRequested; the last two fire only after a yes in `ConfirmDialog` (texts in `PauseTexts`) |
| Banner text "KIND: TITLE" or "Ch2 Place" | `BannerMessage` puts the kind above the title; `BannerQueue` shows up to 3 waiting messages in turn, repeats once |
| Scene change, restart, quit | `SceneTravel.Go` with `LoadingScreen`: real `AsyncOperation` progress in a ring |
| Story arrival and respawn | `ScreenFade.ShowProgress`: share of the areas around the checkpoint that `ZoneStreamer` has loaded or unloaded |
| Game over | wave, kills, time, best wave, RETRY and MENU; co-op shows the seconds until the next run instead of RETRY |
| First use of a control | `ControlHint` names it until it is pressed once (PlayerPrefs `ControlHint.*`) |
| Player died | `GameOverScreen.Show(wave, kills, seconds)`; RetryRequested → reload |
Game state: Playing → Paused / LevelUp → Playing → GameOver.

Story mode has no level-up cards: in chapters (a `ChapterDirector` is present) `GameBootstrap` skips the XP tracker,
`LevelUpFlow` and orb drops, the orb field stays disabled and the game never pauses for a level-up. Story
progression is Scrap and Ember (STORY.md). Survival (CrashSite) is unchanged.

## 9b. Critters (`ALS.Critters`) - data `CritterData`
Ambient wildlife on the CraterKit critter prefabs (no colliders, never block bolts or the player).
- `FlyerCritter`: circles its placed position (per-individual radius, height, speed, direction), with a slight bob.
- `SkitterCritter`: wanders within a leash around its home, flees Kai inside the flee radius, calms down after
  `CalmSeconds`, then wanders again.
- Beyond `CullDistance` (40 m) from Kai a critter does not update. Pure rules in `CritterRules` and `FleeTimer`.

## 9c. Story progression (`ALS.Progression`, `ALS.Game`, `ALS.UI`) - Scrap, Ember, "Last Light" skill tree
Story mode only (a `ChapterDirector` is present). Wiring: one `StoryKit` prefab (`Assets/Prefabs/Progression/StoryKit.prefab`)
referenced by `GameBootstrap._storyKit`; Survival leaves it empty.

**Currencies.** `Wallet` (pure) wraps a `StoryInventory` (Core, serializable): Scrap and Ember balances, `Add`, `TrySpend`
(never negative, ignores non-positive adds), `Changed(currency, balance)`. `StorySave` has a new `_inventory` field
(scrap, ember, owned skill ids, bought weapon tiers); old saves without it load as an empty inventory (tested).
`StoryProgress` owns the inventory, `ChapterSaver` writes it. Checkpoint save: a checkpoint reached and the workbench
screen closed. Autosave (same respawn point, medkits stay as at the checkpoint): a fight cleared, a device or story beat
done, a placed pickup taken, a boss defeated, the app sent to the background, RESTART and QUIT. Nothing is written during a
cutscene, so a film or beat that was cut short plays again. Crates, barrels and ammo wait for the next save.

**Pickups.** `PickupField` (one per currency, pooled via `OrbLedger` slots like `XpOrbField`) magnet-pulls drops to the
player (`PickupData`: prefab, cap, height, pull radius/speed, contact distance; Scavenger widens the radius through the
`PickupRadius` stat). `PickupMagnet.Classify` (pure) decides idle/pulling/touching. `PlacedPickup` is the same magnet for
fixed objects: its unique `_id` is saved in `StoryProgress` as `pickup:<id>` so collected ones stay gone after a reload
(an empty or duplicate id breaks this: give every placed instance its own id).
- Scrap drop: each killed crawler rolls `StoryEconomyData` (25%, 1 to 3 Scrap; `PickupRules.RollScrapDrop`, tested).
  Scrap collected is scaled by the `ScrapGain` stat (`PickupRules.Scaled`, rounds up so +25% helps on a 1-Scrap drop).
- Ember: each boss death drops `BossEmberDrop` (12) Ember through the Ember field; secrets and Lyra memories are placed
  prefabs.
- Placeable prefabs (`Assets/Prefabs/Progression/`): `ScrapCrate` (6 Scrap), `WreckCache` (15 Scrap), `EmberShard`
  (3 Ember, secrets), `MemoryShard` (5 Ember, Lyra memories). Set `_id` per instance; change `_amount` per instance.

**Skill tree** (data `Assets/Data/Progression/Story/`): one `SkillNode` SO per node (id, title, description, branch,
Ember cost, graph position, effects list of `UpgradeEffect` + amount), one `SkillTree` SO (root CORE, all nodes, the
edge list, `EmberBudget`). Pure rules: `SkillGraph` (defs + links), `SkillLedger`:
- `CanUnlock`: not owned and connected to an owned node (CORE is always owned). A **Hybrid** node needs an owned
  neighbour in EVERY branch it touches (Blitz: Phantom + Instinct, Rampage: Juggernaut + Instinct, Bullet Dancer:
  Phantom + Juggernaut, Unstoppable: both capstones). `StateOf` gives Owned / Available / Locked.
- `TryUnlock` spends Ember; `Respec` refunds every owned node in full (free, only offered at a workbench) and drops
  saved ids that no longer exist.
- Effects are rebuilt from scratch by `StoryStats.Apply()` after every unlock, respec or weapon purchase: reset
  `StatModifiers`, add all owned node effects and weapon tiers, then max HP = (base + flat) x (1 + percent) and armour.
- Graph (edges): CORE-Quick Step-Ghost Roll-{Flicker, Hunter's Eye}; Hunter's Eye-Glass Cannon; {Flicker, Hunter's Eye}-
  Run & Gun. CORE-Heavy Frame-Stagger Shot-{Iron Skin, Brace}; Iron Skin-Big Bore; {Iron Skin, Brace}-Siege.
  CORE-Sixth Sense-Scavenger-Perfect Dodge-{Shockwave, Echo}-Last Breath. Blitz: Quick Step + Sixth Sense. Rampage: Heavy
  Frame + Sixth Sense. Bullet Dancer: Hunter's Eye + Iron Skin. Unstoppable: Run & Gun + Siege.
- Ember costs (total 279): Phantom 67 (Quick Step 5, Ghost Roll 8, Flicker 12, Hunter's Eye 10, Glass Cannon 10,
  Run & Gun 22); Juggernaut 67 (Heavy Frame 5, Stagger Shot 8, Iron Skin 10, Brace 12, Big Bore 10, Siege 22);
  Instinct 77 (Sixth Sense 5, Scavenger 8, Perfect Dodge 12, Shockwave 14, Echo 14, Last Breath 24); hybrids 68
  (Blitz 14, Rampage 14, Bullet Dancer 12, Unstoppable 28).
- Ember budget for one playthrough (design numbers, STORY.md gives none): 6 bosses x 12 = 72, 8 chapters x 3 Lyra
  memories x 2 = 48, 8 chapters x 2 secrets x 3 = 48, total 168 = 60% of 279 (`SkillTree._emberBudget`; a test keeps the
  ratio within 55 to 65%). Retune costs or the placed amounts together.
- Ch1 as placed (no boss): 2 `EmberShard` secrets x 3 + 3 `MemoryShard` x 2 = 12 Ember (matches 8 chapters x (6 + 6)).
  The other 16 former secret spots are Scrap caches (`WreckCache` 15 / `ScrapCrate` 6, ids `scrap_13..28`).

**Implemented effects** (stats via `StatModifiers`): Quick Step move +12%; Ghost Roll roll cooldown -0.9 s (2.5 to 1.6 s,
`DodgeStateMachine.SetCooldownReduction`, never below 0.1 s); Hunter's Eye crit +15% (base crit x2); Glass Cannon crit
multiplier +1 (x3) and max HP -20%; Heavy Frame damage +30%, move -10%; Iron Skin max HP +40 and armour 15%
(`Health.SetArmor`, damage x (1 - armour), at least 1, capped 90%); Big Bore pierce +2 and fire rate -20% (the "bigger
bolts" visual is not built); Scavenger Scrap +25% and pickup radius +50%. Weapon tracks use fire rate, damage and heat
(`HeatGauge.SetHeatScale`).

**Skill mechanics** (all numbers in `SkillTuning` / `ActiveSkillData` SOs under `Assets/Data/Progression/Story/`, bolt
stagger in `WeaponData`, plant hold in `DodgeData`, crawler push time in `CrawlerFeelData`). `StoryKit` builds a
`SkillKit` (Game) in `BindWorld`; it resolves the scene objects once with `FindAnyObjectByType` (player, dodge, weapon,
sfx, shaker, HUD) and ticks from `StoryKit.Update`. Skills are Story only.
- Conditional buffs live in `StatModifiers.Stance` (`StanceBuffs`), which `Reset()` never clears: damage multiplier (x),
  fire rate, heat reduction, explosive, move scale, knockback immunity. `StanceCalculator` (pure) recomputes it every
  frame from `StanceState` (moving, still, planted, dancer shots left). `PlasmaBolt` snapshots damage, explosive and
  stagger at launch, so a shot keeps the buff it was fired with.
- **Flicker**: `DodgeStateMachine.SetCharges(2)`; a second roll may start during the cooldown after the first roll,
  the full cooldown follows the second. Charges refill when the cooldown ends.
- **Stagger Shot**: bolts call `IStaggerable.Stagger` (Core) on the target: push 1.2 m, speed x0.5 for 1.5 s. Crawlers
  implement it (`CrawlerStatus` + `CrawlerLocomotion.Push`); bosses do not, so they resist.
- **Brace**: `StillnessTimer`; standing still 1 s: damage x1.25 and no player knockback (`Knock` ignores it).
- **Siege**: hold the roll button 0.5 s (`PlantHold`; the press still rolls at once, no latency) to plant while not
  rolling or jumping; planted: move scale 0, damage x2, bolts explode, no knockback. Release unplants.
- **Run & Gun**: speed above 0.5 m/s: fire rate +25% and heat -30% (added to other bonuses); stops when still.
- **Sixth Sense**: Burrower and Stalker do not exist yet, so it warns on every burrow rumble (spawn and boss
  telegraph, `BurrowSpawner.RumbleStarted`): banner "AMBUSH" plus a chime, at most one per 6 s.
- **Perfect Dodge**: `HealthComponent.Evaded` fires when a hit is rejected by invulnerability; if the roll is airborne
  and started at most 0.25 s ago, time scale 0.3 for 1 s (real time, stops while paused; `TimeScaleSource.PerfectDodge`).
- **Shockwave** (active): radius 6 m, push 3 m, 1 s stun (speed 0 and no attack), cooldown 12 s. Bosses resist.
- **Echo** (active): decoy at Kai's position for 3 s; every 0.5 s it lures crawlers within 12 m (`ILurable`, they walk
  to it) and at the end explodes for 40 damage in 4 m, cooldown 14 s. The decoy is a holographic afterimage of Kai (EchoHologram: the player's skinned meshes baked once per deploy into preallocated meshes, additive cyan-teal fresnel ALS/EchoHologram shader with scanlines, flicker, vertical jitter, soft ground ring, fade in/out by HologramFade) plus a spark effect.
- **Equipped active**: HUD button `Active` (StoryHudView, left of Jump, `ActionButton` ring = cooldown), shown once
  Shockwave or Echo is owned. The equipped skill is chosen at the workbench (SkillTreeScreen `ACTIVE SKILL` selector, shown when both are owned), saved in `StoryInventory.ActiveSkill` (old saves load as none; `ActiveSlot.Resolve` falls back to the owned one, Shockwave first). The button shows the equipped skill's icon.
- **Last Breath**: `Health.SetDeathSave(IDeathSave)`; `LastBreath` rescues at 50% max HP instead of `Died`, once per
  checkpoint (re-armed by `ChapterDirector.CheckpointReached` and `Respawned`), 2 s invulnerability (`Health.Rescued`).
- **Blitz**: each roll start deals 25 damage and a 1.5 m push to enemies within 2.5 m of the start point.
- **Rampage**: each crawler or boss kill reduces the active cooldown by 1 s.
- **Bullet Dancer**: after a roll lands, the next 3 shots deal x2 (`ShotCharges`).
- **Unstoppable**: while planted, move scale 0.35 instead of 0; Run & Gun keeps working because it reads real speed.
- Effects reused: Shockwave VFX_BossStomp, Echo VFX_ElectricSparks and VFX_BarrelExplosion, Blitz VFX_PlasmaHit, Last Breath VFX_LevelUp. Every skill has its own `SoundId` with 3 generated variations (Shockwave, EchoDeploy, EchoBlast, SiegePlant, SiegeUnplant, BraceReady, PerfectDodge, LastBreath, SixthSense, FlickerRoll, DancerShot, BlitzPunch).

**TODO (not built):** the "bigger bolts" visual of Big Bore, all skills play-tested (hologram look and skill sounds especially). Heavy weapons: see 9f. The
pistol tracks below stay as they were. No pickup sound or collect VFX yet.

**Workbench and weapon upgrades.** `Workbench` prefab = art + `Checkpoint` (save point, heals 30% of max HP on first reach (see 9e), must
also be added to `ChapterDirector._checkpoints` with a unique id) + `Workbench` (presence check against the
checkpoint radius). `RespawnGate` is the same `Checkpoint` without a bench.
`CheckpointLamp` lights every checkpoint (breathing amber = not reached, steady teal = saved), `CheckpointSignals` flashes it and
shows the banner, `SoundId.CheckpointSaved` plays; all values are in `CheckpointFeel` (Assets/Data/Game). Standing inside shows the WORKBENCH button (`StoryHudView`); tapping it enters
`GameState.Workbench` (time scale 0, `TimeScaleSource.Workbench`), opens `SkillTreeScreen` and `WorkbenchFlow` saves on
close. The screen (ALS.UI, `StoryUi` prefab inside `StoryKit`) has a SKILLS tab (scrollable graph of `SkillNodeButton`s;
colour = branch, dimmed = available/locked, cost under the name; tap a node for the detail panel with UNLOCK), a WEAPON
tab (three `UpgradeRow`s), RESPEC, CLOSE and an Ember/Scrap line. `GameBootstrap` passes the data; UI never sees
Progression types (`SkillNodeData`, `UpgradeRowData`, `SkillLinkData` view classes).
Weapon tracks (section 9f replaces the global tracks with per-weapon ones; the pistol keeps these numbers): Plasma Damage +15% per tier (30/60/100),
Cycle Rate +10% fire rate per tier (40/80/120), Heat Sink -10% heat per shot per tier (30/60/100); total 620 Scrap.
Rebuild the prefabs after changing the UI code: menu `ALS/Story/Build Progression Prefabs`
(`StoryPrefabBuilder`); the SO assets under `Assets/Data/Progression/Story/` are authored directly.
## 9e. Loot, breakables and healing (`ALS.Map`, `ALS.Progression`, `ALS.Game`) - story mode only, Survival unchanged
**Health.** No regeneration in story. First reach of a checkpoint heals +30% of max HP (`_checkpointHealFraction`, capped;
`HealthWiring`). Respawn gives full HP, the medkit count saved at the checkpoint (`StoryProgress.MedkitsAtSave`) and at least half of the
pistol rounds (`StoryEconomyData.RespawnAmmoFraction`). Zones, devices and the pursuit stand still until Kai is placed
(`ChapterArrival.IsPending`); an unfinished pursuit starts over at its trigger, or
right behind Kai when the current checkpoint is one of `ChapterPursuit._gates`. An encounter with `_halfwaySeconds` (E12, the Ch8
stand) saves `<zone id>-half` once and resumes from that second after a death or a quit.
**Medkits** (`MedkitStock`, `StoryEconomyData`): carry max 2, price 25 Scrap, heal 40% of max HP, 3 s cooldown; HUD button
with count and cooldown ring (disabled at full HP or 0 kits, `MedkitKit`); bought as the 4th row of the workbench WEAPON tab.
Saved in `StoryInventory._medkits` (old saves load 0). Small medkit pickup (`HealPickupData`, `HealPickupField`) heals 15%.
`HealRules.Amount` = ceil(max * fraction), at least 1.
**Breakables.** One `Breakable` component + `BreakableData` SO (health, kind, debris prefab, `DropTable`). Bolts and blasts
both damage it (`BoltBlast` mask now includes Props; Barrel blasts use `PropData._breakableMask`); bolts stay blocked by
non-breakable props. Persistence key `brk:<id>` in `StoryProgress`; bound at runtime by `LootWiring` as area scenes stream in
(area scenes hold only prefab and SO refs). Prefabs in `Assets/Prefabs/Progression/Loot/`, data in `Assets/Data/Map/Loot/`.
- Supply crate (hp 20, Scrap 0-10, 8% small medkit) and cargo container (hp 45, Scrap 6-20, 20% medkit).
- Fuel barrel: `Barrel` + `BarrelLeak` (sparks on first non-lethal hit); blast radius 5, 70 to enemies, 25 to Kai, chain delay
  0.3 s, also breaks crates. Persisted as `barrel:<id>` once exploded (ids `barrel_A#_NN`, `WorldKeys`).
- Egg sac (hp 15): Kai within 9 m and not destroyed in 4 s hatches 2-3 crawlers (`EggSac`); destroyed drops 2-4 Scrap, never
  Ember (Ch1 Ember budget stays 12).
- Nest mouth (hp 150, Scrap 25-40, 50% medkit): destroying it seals its spawn slots in its `ChapterZone._nests`
  (`SpawnSlots.Pick`, `EncounterTracker`). Ch1: E4 (3 of 12 slots), E9 (6 of 24).
- Locked cache: shoot the lock (hp 12) to open; 60-90 Scrap.
- Heavy-ammo pickup (`AmmoPickupData`, `AmmoPickup`, prefab) calls `IAmmoReceiver.AddAmmoShare(float)` (ALS.Core), implemented by `WeaponLoadout` (see 9f).
**Ch1 population** (area scenes A1..A7, `A#/Loot`): 34 crates, 6 containers, 12 fuel barrels, 6 egg sacs, 3 caches, 2 nests,
ids unique (`crate_A1_00`), grounded by raycast, kept off checkpoints, paths and dense foliage.
`PlasmaBlaster.asset` `_blastMask` changed 257 to 769 (adds Props): a one-bit weapon-data merge point.
Rebuild UI additions with menu `ALS/Story/Patch Loot Prefabs`. Dedicated sounds: crate and container (`BreakSounds`) have own hit and break clips (`crate_*`, `barrel_*`, made by
`tools/make_sfx.py`, procedural); egg, nest and lock keep reused ids. Skipped: optional "Nests destroyed x/y" HUD text.

## 9d. Zone streaming (`ALS.Streaming`, `ALS.Game`) - data `ChapterLayout`
Chapters are streamed area by area: `ZoneStreamer` keeps the current area plus `Ahead`/`Behind` neighbours loaded (default
1 and 1) as additive scenes, `StreamingPlan` (pure, tested) decides the next load or unload, and respawn loads the checkpoint's
area before placing Kai behind a short fade. Full description, authoring steps and the
`ALS/Streaming/Split Chapter Into Areas` tool: `MAPS.md`, section "Zone streaming (all chapters)".

## 9f. Weapons, ammo and upgrades (`ALS.Weapons`, `ALS.Game`, `ALS.UI`) - data `HeavyWeaponData`, `WeaponCatalog`
Story mode only (Survival keeps the single Plasma Blaster and the card upgrades). Replaces the global weapon tracks of 9c.

**Loadout** (`WeaponLoadout`, pure, state lives in `StoryInventory`: `HeavyId`, `HeavyMagazine`, `HeavyReserve`, `Weapons`).
- Slot 1 is always the plasma pistol (unlimited, overheats through `HeatGauge`, numbers unchanged from section 3).
- Slot 2 holds at most one heavy weapon with limited ammo (magazine + reserve). `Equip` swaps: the old heavy is raised
  through `Displaced(HeavyStack)` and `HeavyPickups` drops it as a world pickup with its ammo. The dropped pickup shows that weapon's own model (`HeavyModels` on the pickup prefab, driven by `HeavyPickup`). Railgun and flamer have their own models (`Prefabs/Art/Railgun`, `Flamer`, built from primitives by `HeavyArtBuilder`). Equipping the same weapon id
  adds the ammo to the reserve instead (capped at max, a full weapon ignores the pickup).
- `Toggle()` switches slots (refused without a heavy or with an empty one). An empty heavy (magazine and reserve 0)
  auto-switches to the pistol on the last shot. Events: `ActiveChanged` (slot or heavy), `AmmoChanged`, `Displaced`.
  The HUD swap button (`HeavyHudView`, left of the medkit button) calls `Toggle()`; it also shows magazine / reserve, RELOADING and a railgun charge bar.
- Magazine empty with reserve left: automatic reload (`ReloadSeconds`), no firing meanwhile. Persisted with the save.
- The pistol is suppressed (`WeaponMount.IsSuppressed`) while slot 2 is active; heat keeps cooling.

**Heavy weapons** (data-driven `HeavyWeaponData` SOs in `Assets/Data/Weapons/Heavy/`, each with a `WeaponData` bolt asset
reused by the bolt/blast systems). Three firing strategies behind `IHeavyFire`: `VolleyFire` (pooled `PlasmaBolt`s, N
pellets fanned + random spread), `LobFire` (pooled `PlasmaGrenade`, ballistic arc `LobRules`, `BoltBlast` on impact, the
blast also hurts Kai through `BlastMask`), `ConeFire` (cone test `Cone` on the ground plane + `FlameBurn` damage over time
through `BurnLedger`). `HeavyMount` owns trigger, charge (`ChargeTimer`, charge time shortens with fire rate bonus), reload.
| Weapon | Behaviour | Damage | Rate | Magazine / reserve | Notes | Price / refill |
|--------|-----------|--------|------|--------------------|-------|----------------|
| Assault Rifle (`rifle`) | single bolt, 0.8 deg spread, 24 m, 55 m/s | 14 | 10/s | 30 / 150 | fast, accurate | 200 / 60 |
| Shotgun (`shotgun`) | 8 pellets fanned 4.5 deg apart + 3 deg spread, 9 m | 9 x 8 | 1.6/s | 6 / 36 | every pellet pushes 1.5 m (`AlwaysStagger`) | 250 / 50 |
| Plasma Grenade Launcher (`launcher`) | lobbed 14 m in 0.8 s, blast 3.5 m | 60 blast | 1.2/s | 4 / 16 | hurts Kai like other blasts | 350 / 90 |
| Railgun (`railgun`) | hold 1.2 s to charge, 140 m/s, 40 m, pierces every enemy | 90 | 1 charge | 3 / 15 | blocked by terrain and props (`PiercesEnemiesOnly`) | 600 / 100 |
| Flamer (`flamer`) | cone 5.5 m, 20 deg half angle | 5 per tick + burn 2 per 0.5 s for 3 s | 12/s | 100 / 300 | short range | 400 / 70 |
Chapter plan: Ch1 rifle (locked cache, placed `Pickup_rifle`) and shotgun (`IsListedInShop`, buyable at the workbench);
launcher Ch3, flamer Ch4, railgun Ch6 as chapter finds (placed pickups). A weapon that is not listed and not owned does not
appear at the workbench; set `IsListedInShop` (or find it) when the chapter opens. A lost weapon can be bought back at its
price once owned. Pickup reserve of a placed heavy = `PickupReserveShare` (50%) of its max reserve.

**Ammo.** `IAmmoReceiver` (Core): `bool AddAmmoShare(float share)`. `WeaponLoadout` implements it: adds
`ceil(maxReserve x share)` to the current heavy reserve, returns false (pickup stays in the world) without a heavy, with a
full reserve or a share <= 0. Scene-placed ammo pickups with an `_id` are saved as `ammo:<id>` once collected; dropped ones (no id) are transient. An ammo pickup prefab only needs a reference to the receiver (given by `GameBootstrap` /
`StoryKit`: `StoryLedgers.Loadout`) and a share (suggested 25%). Refills at the workbench cost Scrap in proportion to the
missing rounds (`AmmoPricing.RefillCost`, at least 1, full price in `HeavyWeaponData.RefillPrice`).

**Upgrades.** One `WeaponUpgradeTrack` per weapon and stat (`_weaponId`, ids `<weapon>.<stat>`), tiers bought in order for
Scrap, 3 tiers each, 9 per weapon:
| Weapon | Damage +15% / tier | Fire rate +10% / tier | Third track | Costs (damage = fire rate, ammo x0.75) |
|--------|--------------------|-----------------------|-------------|----------------------------------------|
| Pistol | 30/60/100 | 40/80/120 | Heat Sink -10% heat / tier, 30/60/100 | existing prices (620 total) |
| Rifle, Shotgun | 40/80/140 | | Ammo Capacity +25% max reserve / tier, 30/60/105 | 260 + 260 + 195 |
| Launcher | 60/120/200 | | ammo 45/90/150 | |
| Railgun | 70/140/240 | | ammo 50/105/180 | |
| Flamer | 50/100/170 | | ammo 40/75/130 | |
`StoryStats.Apply` applies the tiers of the ACTIVE weapon only (`TrackScope`), plus the Ammo Capacity tiers of the held
heavy at all times (`UpgradeEffect.AmmoCapacity`, `StatModifiers.AmmoCapacityBonus`, sets `WeaponLoadout.SetCapacity`).
It reruns on every `ActiveChanged`, so skills, crits and stance still stack on top. Old saves: `UpgradeIdMigration`
rewrites the legacy global ids `damage`, `fire_rate`, `heat` to `pistol.<id>` when `StoryProgress` loads (idempotent,
tested); old saves without weapon fields load with only the pistol owned.
`StoryInventory` (save): `Weapons` (owned ids, the pistol is implicit), `HeavyId`, `HeavyMagazine`, `HeavyReserve`.
Ownership: found or bought (`Equip` adds it). `WeaponShop.TryBuy` costs `ScrapPrice`, equips with full ammo (drops the old
heavy), refused for a weapon already held, not listed and not owned, or without enough Scrap.

**Signature mods** (design + data in `SignatureInfo` on every `HeavyWeaponData` and `WeaponCatalog._pistolSignature`; unlocked
when all 9 tiers of that weapon are bought, `WeaponInfo.IsSignatureUnlocked`, shown on the workbench page). Effects are NOT built:
pistol Charged Shot (hold fire to charge one heavy piercing shot; next step: reuse `ChargeTimer` in `WeaponMount` and a
piercing `PlasmaBolt` with `BasePierce`, it needs a pistol hold input state so it was left out), rifle Piercing Rounds
(pierce 2), shotgun Incendiary Pellets (`FlameBurn` on pellet hits), launcher Cluster Bomblets (child blasts on impact),
railgun Chain Arc (lightning to enemies near each pierced target), flamer Lingering Fire (burning ground patches).

**Workbench UI.** The WEAPON page has a weapon selector (pistol, owned and listed heavies), the selected weapon's three
upgrade rows, and a panel with ammo, signature status and the BUY or REFILL button. `WeaponPagePresenter` (Game) builds the
data (`WeaponPageData`, `WeaponTabData`, `WeaponPanelData`), UI never sees `ALS.Weapons` or `ALS.Progression` types.
Authoring: menu `ALS/Story/Build Weapon Assets` creates the data (`HeavySpecs` is the source table), menu
`ALS/Story/Build Progression Prefabs` rebuilds `StoryKit` (HeavyMount, tracks, catalog, drop prefab), the workbench UI,
`PlasmaGrenade` and the `Pickup_<weapon>` placeables. Placeables need a unique `_id` per instance (saved as `pickup:<id>`).

**Wiring (built).** `HeavyKit` (Game, made by `StoryKit.BindHeavy`) binds `HeavyMount`, `HeavyHud`, `HeavyPresentation` (held model through
`HeavyModels` under the player's WeaponSocket, pistol parts hidden while a heavy is active; shot sound and camera shake per weapon from
`HeavyFeel` SO, sounds `RifleShot`..`FlamerShot`, each with its own clip from `Tools/make_weapon_sfx.py`, the shotgun keeps `shotgun_blast`), `HeavyPickups`
and `AmmoPickups`, both bound to every scene as it streams in (`SceneManager.sceneLoaded`), so pickups inside area scenes work.
Ch1: `Pickup_rifle` (id `rifle_cache_A3`) sits inside the A3 locked cache (appears when the lock is shot; the lock must be shot from its
open side, bolts fly 0.4 m above the feet and the crate body blocks them), the shotgun is `IsListedInShop`. Pickup visuals reuse the art
prefabs LaserRifle, Shotgun and RocketLauncher on a flat cyan plate (flamer uses the launcher model, railgun the rifle model).
**Ammo drops.** `DropTable._ammoChance` (crate 20%, container 30%, nest 50%) rolls `LootDrop.HasAmmo`; the drop is skipped while Kai has no
heavy. `AmmoPickupData._ammoShare` is 25% of max reserve. Four placed `AmmoPickup` instances in A3..A6 (not persisted).
Workbench rows: 3 weapon rows + Medkit, row height 90 so the info panel does not overlap.
**Readability.** `GlowPulse` (Map) pulses the emission of egg sacs and nests; the nest has a dark pit with a glowing orange rim.

**TODO (not built):** reload sound, the signature effects, flame cone line-of-sight against walls.

## 10. Implementation tasks (one agent each, run in order, each ends with `lint.ps1` green + play-test)
| # | Task | Module | Done when |
|---|------|--------|-----------|
| 1 | Core: `TimeScaleController`, `GameState`, `IRandomSource`, move `Rarity` | Core, UI | tests pass |
| 2 | Combat: `Health`, `DamageInfo`, `DamageRules` | Combat | tests pass |
| 3 | Player: move, aim, assist, leg blend tree | Player | runs and turns in CrashSite |
| 4 | Plasma Blaster: auto-fire, pooled bolts | Weapons | bolts hit a dummy |
| 5 | Crawler: chase, separate, attack, die, pooled; simple burrow spawner | Enemies | crawlers chase and die |
| 6 | **Playable slice**: `GameBootstrap`, HP, pause, Game Over, retry | Game | a full run is playable |
| 7 | Waves: `WaveRules` + director + banners | Enemies, Game | waves 1–10 play |
| 8 | XP orbs, level curve, card rolls, upgrades | Progression, Weapons, Game | cards change stats |
| 9 | Props: barricade, barrel, crystal | Map | all three break |
| 10 | Brood Titan | Enemies | boss wave 5 playable |
| 11 | Juice: hitstop, impulse, VFX pool, damage numbers | Feedback, Game | effects visible |
| 12 | `SfxPlayer`, Footsteps refactor, all SFX hooked | Audio, Game | no static state left |
| 13 | Stress test: 150 crawlers, profile; Jobs/VAT only if below target | Enemies | profiler report |

## 9g. Living world: loot variety, hazards, devices, critters, ambient (`ALS.Map`, `ALS.Game`, `ALS.Feedback`, `ALS.UI`) - story mode only
Reuses 9e (Breakable, DropTable, LootWiring, `brk:<id>` keys) and 9c (pickups). Numbers below are the design; tunables live in SOs.

**Phase 1 - glowing drops and loot variety (implemented).**
- Glow: every drop (Scrap, medkit, ammo, Ember, buff, grenade, lore) has `PickupGlow` (ALS.Feedback): bob 0.12 m at 2.2 rad/s,
  spin 90 deg/s, emissive pulse +-35% at 3 rad/s through one shared material per type, plus a billboard additive "beam" quad
  (`ALS/GlowSprite`, vertex-billboarded, no script cost). No real-time lights. Pop-out: on enable the pickup arcs 1.2 m to a random
  side over 0.45 s, peak 0.9 m (`PopArc`, pure). Colours: Scrap gold, medkit green, ammo orange, Ember violet, buffs cyan,
  grenade red-orange, lore white.
- Buffs (`BuffLedger`, pure; `BuffTuning` SO): Overdrive +30% fire rate 15 s; Shield absorbs 25% of max HP, 20 s (`Health` shield
  pool, spent before HP, expires with the timer); Piercing +2 bolt pierce 12 s. Re-collecting refreshes the timer (no stacking).
  HUD: one name + seconds chip per active buff, top left under the health and shield bars.
- Grenade: 1-3 charges per pickup, carry max 6 (`StoryInventory._grenades`), HUD button with count. Thrown 7 m along aim, fuse
  0.6 s, blast radius 4, 70 to enemies, 0 to Kai, also breaks crates and chains barrels (blast code of `Barrel`).
- Lore (`StoryInventory._lore`, list of ids, deduped): crew log, Lyra photo, dog tag. Collected ones never drop again (a repeat
  converts to 10 Scrap). Banner on pickup.
- DropTable gains: item options (kind, amount, weight) + `_itemChance`, `_emberChance`/`_emberAmount`, `_trapMin/_trapMax`.
  Supply crate: item 10% (weights overdrive 3, shield 3, piercing 2, grenade 4, lore 2), ember 1% x1. Container: item 22%, ember 3%.
  Trap crate (hp 20, BreakKind.Trap): looks like a crate, rattles when Kai is within 9 m (`TrapRattle`), bursts 2-4 crawlers, small
  Scrap. Golden crate (hp 35, BreakKind.Golden): gold glow, Scrap 40-80, Ember 3, guaranteed item, own sound id. Placement per
  chapter: 1 golden and 2 trap crates per chapter (Ch1 test set in A3 and A5). Persisted as `brk:<id>`; buffs are not saved
  across a quit, grenades and lore are (saved with the checkpoint inventory).

**Phase 2 - hazards (components + BreakableData variants; reuse Barrel blast).** Placement counts per chapter in brackets.
Falling rock (Ch2, 3): shoot the support (hp 25) and the rock drops, 60 damage to anything in 2.5 m. Fragile boardwalk (Ch2, Ch5, 2):
breaks after 40 damage, 3 s later falls. Bounce mushroom (Ch3, 3): launches Kai to a target point over 0.7 s. Spore pod (Ch3, 4): cloud
radius 4, 6 s, enemies speed x0.4 and blinded. Healing fruit (Ch3, Ch8, 3): hp 10, heals 20%. Glass crystal (Ch4, 4): hp 15, shrapnel
cone 6 x 12 damage, 5 m. Quicksand (Ch4, 2): speed x0.5 for all. Glow sac (Ch5, 4): lights radius 12 for 20 s. Acid pod (Ch6, 3): puddle
radius 3, 8 s, 8 damage per second to enemies. Cryo canister (Ch6, 3): radius 5, freeze 4 s. Capacitor (Ch7, 3): chain 3 targets, 30
damage, x1.5 in water. Hive root barrier (Ch8, 3): hp 120, blocks a path until destroyed.

**Phase 3 - devices.** Repairable turret (cost 40 Scrap, hp 60, fires 4 shots/s at crawlers for 45 s, 2 per chapter); floodlight (shoot
to switch, cone 25 m / 40 deg, Stalkers and Hollows revealed and speed x0.6, 1 per chapter from Ch4); alarm panel (shoot ON: lure for
20 s radius 40, Hollows path to it, Ch7, 2); generator (shoot 3 times to power a door, 2 per chapter).

**Phase 4 - critters and ambient.** Scavenger critter (1 per area, carries 8 Scrap, flees at 7 m/s, shoot or catch drops it, timeout
60 s). Flocks (6-12, scatter when Kai within 8 m, regroup 10 s later). Ambient pooled emitters, each with random start offset and
period +-30%: smoke column, flickering fire, steam vent (burst every 6-12 s), sparking cable (every 2-5 s), drifting spores/embers/snow/
dust per biome, dripping water; `AmbientScatter` places 6-14 per area on a seeded grid.

## 9h. Combat variety (queued after 9g)
**Phase 5 - unique feel per weapon.** Each weapon (pistol + heavy) gets a `WeaponFeel` entry: muzzle flash prefab, tracer/trail,
impact VFX, shell or cell eject, recoil kick (camera impulse + model back 0.05-0.15 m), fire/reload/overheat SoundIds. Moving-part clips
(Fire, Reload, Idle, ChargeUp, SpinUp, Overheat) are driven by an Animator on the Weapons_v2 models when they land; current visuals stay.
**Shot looks (built).** Every `HeavyWeaponData` links a `ShotLook` (`Assets/Data/Weapons/Looks/`): muzzle, impact, blast, stream,
lightning, bolt trail and projectile body. An empty field falls back to the plasma effects on `HeavyMount`.
| Weapon | Element | What you see |
|--------|---------|--------------|
| Pistol, Launcher | Plasma | round cyan plasma balls; the grenade bursts in a cyan ring |
| Rifle, Minigun, Shotgun | Kinetic | short hot tracers, pronged flash, sparks and dust; the shotgun throws embers, its Incendiary mod lights flames on hit |
| Flamer | Fire | flame stream that follows the muzzle, embers, soot, flames on the target |
| Cryo Blaster | Frost | freezing mist, snowflakes and ice shards |
| Arc Gun, Railgun | Shock | jagged violet lightning (`LightningArc`) from the muzzle and between chained targets; the railgun leaves an electric trail |
| Black-Hole Grenade | Void | dark core with a violet swirl that grows while it pulls, then collapses |
| Saw Launcher, Mine Layer, Companion Drone | own model | spinning blade with sparks, blinking mine, drone with green bolts |
Textures, materials, prefabs and looks come from `python Tools/ShotVfx/build.py` (rerunning overwrites edits made in Unity).

**Phase 6 - explosions and deaths.** Damage types Plasma, Fire, Cryo, Shock, Acid each with explosion VFX, shockwave ring, debris,
scorch/frost decal (pooled, max 24, fade 20 s), shake scaled by radius. Deaths: burned (ash dissolve 1.2 s), frozen (shatter into shards),
shocked (twitch 0.6 s), acid (melt to puddle), gib (heavy blast). Meshes from Weapons_v2.
**Phase 7 - elements and combos.** Statuses (pure `StatusLedger`): Burn 5 dmg/s 4 s; Chill slow x0.7 per stack, freeze at 3 stacks for
2.5 s; Shock stun 0.4 s + chain 2 targets 12 m; Acid armour -30% 5 s. Combos: wet + shock chain +50%; frozen + blast shatter x2 damage;
oil + fire spreading flames. Signature mods of 9f: pistol charged shot, rifle piercing, shotgun incendiary, launcher cluster, railgun
chain arc, flamer lingering fire.
**Phase 8 - new heavy weapons** (`HeavyWeaponData`, price in Scrap): Arc Gun (chain lightning, 450), Cryo Blaster (freeze, 500), Saw
Launcher (ricochet x3, 600), Minigun (spin-up 1.2 s, 650), Mine Layer (5 mines, 400), Black-Hole Grenade (pull 5 m 3 s, 550), Companion
Drone (45 s, 700). Appear in the shop from the chapter named in the chapter plan, one new weapon per chapter from Ch2.
