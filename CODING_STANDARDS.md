# CODING STANDARDS — Xeno Swarm: Last Light (approved 2026-12-03)

Applies to every C# file under `Assets/Scripts`, `Assets/Editor` and `Assets/Tests`.
Base: Microsoft C# coding conventions + Unity C# style guide. Rules below override them.
Every rule is enforced by a tool (section 6). A rule nobody checks is not a rule.

## 1. Hard limits (build fails when broken)
| Rule | Limit |
|------|-------|
| Lines per method / property / lambda body | ≤ 30 |
| Lines per file | ≤ 200 |
| Public types per file | 1 (file name == type name) |
| Parameters per method | ≤ 4 (more → a struct) |
| Cyclomatic complexity per method | ≤ 10 |
| Nesting depth | ≤ 3 |
| Line length | ≤ 120 chars |
| Identifier length (locals, params, fields, lambda params, loop counters, types, methods) | ≥ 3 chars. Allowed short names: `id`, `hp`, `xp`, `ui` |
| Comments (`//`, `/* */`, `///`, `#region`) | 0. Code must explain itself through names |
| Dead code: unused usings, locals, params, private and public members, types, files | 0 |
| Compiler warnings | 0 (warnings are errors) |

## 2. Naming
- Types, methods, properties, events, constants, enum values: `PascalCase`.
- Locals and parameters: `camelCase`. Private and serialized fields: `_camelCase`.
- Interfaces `IName`. Booleans read as questions: `isDead`, `hasTarget`, `canFire`.
- Methods are verbs (`FireWeapon`), types are nouns (`WeaponMount`). No abbreviations except the allowed short names.

## 3. Unity rules
- No public fields. Inspector data = `[SerializeField] private`; expose read-only properties when needed.
- No magic numbers. Tunables are serialized fields or `ScriptableObject` data (weapons, enemies, waves, upgrades).
- No `Find`, `GetComponent`, LINQ, `new` allocations, string concatenation or `Debug.Log` inside per-frame code.
- Spawned things (projectiles, enemies, VFX, damage numbers, SFX voices) go through `UnityEngine.Pool.ObjectPool`.
- Pure game rules (damage, XP curve, wave tables, upgrade rolls) live in plain C# classes so they can be unit-tested.
- Composition over inheritance. Inheritance depth ≤ 2 below `MonoBehaviour`.
- No singletons and no static mutable state. One composition root (`GameBootstrap`) wires the modules together.
- No event bus. A module exposes plain C# `event`s; the composition root subscribes.

## 4. Modules (one Assembly Definition each; arrows = allowed references, no cycles)
```
Core  <──  Combat  <──  Player
  ^          ^   ^───  Enemies
  |          |   ^───  Weapons
  |          ^──────── Map (destructible props)
  ^──  Feedback (camera shake, hitstop, VFX/SFX pools)
  ^──  Audio
  ^──  UI            (never referenced by gameplay modules)
  ^──  Net           (Core, Combat, Player + NGO; referenced only by Game and Tests, never by gameplay modules)
Game (composition root) ──> every module above
Editor ──> any runtime module      Tests ──> the module under test
```
| Module | Assembly | Owns |
|--------|----------|------|
| Core | `ALS.Core` | game state machine, timers, pooling helpers, shared data types |
| Combat | `ALS.Combat` | health, damage, hit info, damage rules |
| Player | `ALS.Player` | input reading, movement, aim, locomotion animation |
| Weapons | `ALS.Weapons` | weapon data, firing, projectiles, upgrades applied to weapons |
| Enemies | `ALS.Enemies` | crawler swarm, boss, spawners, waves, grid flow field navigation (`Enemies/Navigation`, namespace `ALS.Navigation`) |
| Progression | `ALS.Progression` | XP, levels, upgrade card rolls |
| Map | `ALS.Map` | destructible props, burrows, arena bounds |
| Feedback | `ALS.Feedback` | camera impulse, hitstop, VFX pool, juice timing |
| Audio | `ALS.Audio` | SFX player (variations, cooldowns, voice limits), footsteps, music |
| Streaming | `ALS.Streaming` | chapter layout (areas, bounds, checkpoints, vegetation data), pure streaming plan, `ZoneStreamer` (additive scene load/unload). Depends on nothing; `Game` wires it |
| Atmosphere | `ALS.Atmosphere` | lighting profiles (sun, ambient, fog, sky, post-process, flashlight, wind), camera-radius GPU-instanced vegetation (`Vegetation*`), foliage fade over the player |
| Net | `ALS.Net` | Netcode for GameObjects and Unity Transport code: launch modes (`-server`, `-client <ip> <port>`), session host, network player avatar, replicated health. Only `ALS.Game` (and Tests) reference it; `ALS.Game` may also reference NGO directly to wire network objects; gameplay modules never reference `ALS.Net` or NGO |
| UI | `ALS.UI` | HUD views, joystick views, menus |
| Game | `ALS.Game` | `GameBootstrap`, scene wiring |
| Editor | `ALS.Editor` | asset builders, importers (Editor platform only) |
| Tests | `ALS.Tests.EditMode` (add `ALS.Tests.PlayMode` with the first PlayMode test) | Unity Test Framework tests |

## 5. Folder structure
```
Assets/
  Scripts/<Module>/            runtime code, one folder per module, each with its .asmdef
  Editor/                      editor-only tools (ALS.Editor.asmdef)
  Tests/EditMode/
  Data/<Module>/               ScriptableObject assets (weapons, enemies, waves, upgrades)
  Prefabs/<Module>/            gameplay prefabs (UI prefabs stay in UI/Prefabs)
  Dev/                         preview harnesses (AssetShowcase, UIDemo) — excluded from release builds
  Models/ Materials/ Audio/ VFX/ UI/ Scenes/   (art, unchanged)
```

## 6. Toolchain (installed)
| Job | Tool | Where |
|-----|------|-------|
| Formatter | CSharpier 1.2.6 (pinned in `.config/dotnet-tools.json`; `.csharpierrc.yaml` printWidth 120) | `dotnet csharpier format .` in the project root |
| Linter | Roslyn analyzers in `Assets/Analyzers/` (label `RoslynAnalyzer`): Microsoft.Unity.Analyzers 1.28, StyleCop.Analyzers 1.3.180, Roslynator 5.0.1, Roslyn CodeStyle 4.10 (IDE rules). Severities + naming in `.editorconfig`, passed to the compiler by `Assets/csc.rsp` | Unity console, IDE, `lint.ps1` |
| Sonar rules | SonarAnalyzer.CSharp 10.38.0.16364 (`Assets/Analyzers/SonarAnalyzer/`, label `RoslynAnalyzer`). Errors: S104 file ≤ 200 lines, S107 params ≤ 4, S134 nesting ≤ 3, S103 line ≤ 120, S3776 cognitive complexity ≤ 10 (key `threshold`). S138 method length and S1541 cyclomatic complexity exist in the DLL but never report (verified with probes); `check_rules.py` enforces those two. Other Sonar rules: default set as warnings, S2190 disabled (Unity coroutine loops). Parameters in `SonarLint.xml`, passed by `Assets/csc.rsp` (`-additionalfile:SonarLint.xml`); severities in `.editorconfig` | Unity console, IDE, `lint.ps1` |
| Limits the analyzers cannot express (lines, params, complexity, nesting, name length, comments, cross-file dead code) | `../tools/lint/check_rules.py` (tree-sitter C#), self-test `../tools/lint/test_check_rules.py` | `lint.ps1` |
| Dead code | private: IDE0051/IDE0052/IDE0059/IDE0060 + CS0168/0169/0219/0414. Cross-file: `check_rules.py` (identifier usage + scene/prefab/meta references; Unity messages, overrides and attributed methods are entry points). jcodemunch = navigation and second opinion only (its dead-code signals do not work on Unity C#) | `lint.ps1` |
| Performance (per-frame allocations, LINQ, `Debug.Log` in `Update`) | Unity Project Auditor (`com.unity.project-auditor` 2.0.0 + `-rules` 3.2.0). `Assets/Editor/CodeAuditRunner.cs` audits the `ALS.*` runtime assemblies one at a time (batching triggers a Unity AssemblyBuilder race) after every compile into `Library/ProjectAuditor/als_code_issues.json`; `lint.ps1` fails on performance-critical or Moderate+ findings, on a missing/stale report, and on any assembly it could not analyse (assemblies depending on `Unity.InputSystem` — UI, Player and their dependents — are skipped with a WARN until the Unity AssemblyBuilder bug is gone) | `lint.ps1`, Unity compile |
| Everything at once | `../tools/lint/lint.ps1` re-runs Unity's own compiler arguments (`Library/Bee/*.rsp`) outside Unity. Exit ≠ 0 on any warning or violation | `pwsh ../tools/lint/lint.ps1` (local only, not in the repo) |
| Gate | `.githooks/pre-commit` (`core.hooksPath`) runs `lint.ps1` when `.cs`/`.asmdef`/`.editorconfig` are staged | every commit |

## 7. Workflow
1. Plan the change, list touched modules.
2. Write the EditMode test for any pure rule first.
3. Smallest code that passes. 4. `lint.ps1` green. 5. Play-test in `CrashSite`.

## 8. Existing code that will be brought into line before gameplay starts
`HudView.cs` (308 lines), `Editor/UIBuilder.cs` (379), comments in `Footsteps.cs`, `SafeArea.cs`, `StickView.cs`,
`AssetShowcase.cs`, `UIDemo.cs` → split, rename, strip comments, move harnesses to `Assets/Dev/`.

## 9. MP-readiness (D5 approved 2026-12-13; co-op milestone not started)
Every rule below exists so the netcode milestone (MECHANICS.md D5) does not have to undo new work.
Enforced by review; the player-hunt ban is also caught by `check_rules.py` (no `Find*` in runtime code).

- Gameplay gets player positions through injection: a `Bind`/constructor parameter or a method argument
  (`Vector3 playerPosition`). Runtime code never searches for the player itself (no `Find*`,
  `FindAnyObjectByType`) and never caches "the" player in static or global state.
- Pure rules stay player-agnostic: they take positions and values as parameters, never a player object.
- A system whose binding has not arrived yet stays idle: it skips its tick instead of hunting for a
  fallback target, so a network session can wire it later.
- Enemies and bosses target players only through `PlayerTargets` (Combat, owned by `GameBootstrap`, `NearestRule` in Core).
  Network code lives in `ALS.Net` and is wired by `ALS.Game`; gameplay modules never see NGO types.
- Visual-only layers (`*Visuals`, `*Pose`, VFX, audio, UI) read gameplay state and never write it back:
  the co-op server runs gameplay without them.
