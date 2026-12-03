# CODING STANDARDS — Alien Last Stand (DRAFT, awaiting approval)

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
Game (composition root) ──> every module above
Editor ──> any runtime module      Tests ──> the module under test
```
| Module | Assembly | Owns |
|--------|----------|------|
| Core | `ALS.Core` | game state machine, timers, pooling helpers, shared data types |
| Combat | `ALS.Combat` | health, damage, hit info, damage rules |
| Player | `ALS.Player` | input reading, movement, aim, locomotion animation |
| Weapons | `ALS.Weapons` | weapon data, firing, projectiles, upgrades applied to weapons |
| Enemies | `ALS.Enemies` | crawler swarm sim (Jobs/Burst, flow field, VAT), boss, spawners, waves |
| Progression | `ALS.Progression` | XP, levels, upgrade card rolls |
| Map | `ALS.Map` | destructible props, burrows, arena bounds |
| Feedback | `ALS.Feedback` | camera impulse, hitstop, VFX pool, juice timing |
| Audio | `ALS.Audio` | SFX player (variations, cooldowns, voice limits), footsteps, music |
| UI | `ALS.UI` | HUD views, joystick views, menus |
| Game | `ALS.Game` | `GameBootstrap`, scene wiring |
| Editor | `ALS.Editor` | asset builders, importers (Editor platform only) |
| Tests | `ALS.Tests.EditMode`, `ALS.Tests.PlayMode` | Unity Test Framework tests |

## 5. Folder structure
```
Assets/
  Scripts/<Module>/            runtime code, one folder per module, each with its .asmdef
  Editor/                      editor-only tools (ALS.Editor.asmdef)
  Tests/EditMode/  Tests/PlayMode/
  Data/<Module>/               ScriptableObject assets (weapons, enemies, waves, upgrades)
  Prefabs/<Module>/            gameplay prefabs (UI prefabs stay in UI/Prefabs)
  Dev/                         preview harnesses (AssetShowcase, UIDemo) — excluded from release builds
  Models/ Materials/ Audio/ VFX/ UI/ Scenes/   (art, unchanged)
```

## 6. Toolchain
| Job | Tool | Where |
|-----|------|-------|
| Formatter | CSharpier (pinned in `.config/dotnet-tools.json`, `printWidth: 120`) | `dotnet csharpier format .` |
| Linter in Unity (live, as you type in the IDE + console) | Roslyn analyzers as DLLs labelled `RoslynAnalyzer`: Microsoft.Unity.Analyzers, StyleCop.Analyzers, Roslynator; severities in `.editorconfig` | Unity console / IDE |
| Limits from section 1 the analyzers cannot express (lines, name length, comments) | `tools/lint/check_rules.py` (tree-sitter C# parser) | CI + pre-commit |
| Dead code across files (unused public members, types, files) | jcodemunch `get_dead_code_v2`, Unity messages (`Awake`, `Update`, animation events…) allow-listed | `tools/lint/lint.ps1` |
| Everything at once | `tools/lint/lint.ps1` → exit code ≠ 0 on any violation | before every commit |

## 7. Workflow
1. Plan the change, list touched modules.
2. Write the EditMode test for any pure rule first.
3. Smallest code that passes. 4. `lint.ps1` green. 5. Play-test in `CrashSite`.

## 8. Existing code that will be brought into line before gameplay starts
`HudView.cs` (308 lines), `Editor/UIBuilder.cs` (379), comments in `Footsteps.cs`, `SafeArea.cs`, `StickView.cs`,
`AssetShowcase.cs`, `UIDemo.cs` → split, rename, strip comments, move harnesses to `Assets/Dev/`.
