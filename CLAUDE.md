# Xeno Swarm: Last Light

Android twin-stick survival shooter, Unity 6000.6.7f1 URP, landscape.
Full rules: `CODING_STANDARDS.md`. Gameplay spec and task list: `MECHANICS.md`. Read both before writing code.

## C# rules (every file under Assets/Scripts, Assets/Editor, Assets/Tests, Assets/Dev)
- NO comments of any kind: no `//`, `/* */`, `///`, `#region`. Names explain the code.
- Identifier names at least 3 characters (locals, params, fields, lambda params, loop counters). Only `id`, `hp`, `xp`, `ui` may be shorter.
- Method body at most 30 lines, file at most 200 lines, at most 4 parameters (more: a readonly struct), complexity at most 10, nesting at most 3, line length at most 120.
- Zero dead code: every type, member, parameter and using must be used by runtime code or tests. Do not add code "for later".
- One public type per file, file name = type name. Block-scoped namespaces (`namespace ALS.X { }`), Unity compiles C# 9.
- `_camelCase` private fields, `[SerializeField] private` instead of public fields. No magic numbers: tunables live in ScriptableObjects under `Assets/Data/<Module>/`.
- No `Find`, `GetComponent`, LINQ, allocations, string concatenation or `Debug.Log` in per-frame code. Spawned things use `UnityEngine.Pool.ObjectPool`.
- No singletons, no static mutable state, no event bus. Modules expose C# events; `GameBootstrap` (ALS.Game) wires them.
- Module references follow CODING_STANDARDS.md section 4. Gameplay never references ALS.UI.
- Pure rules are plain C# with EditMode tests written first in `Assets/Tests/EditMode/`.

## Done means
- Unity console: 0 errors, 0 warnings (warnings are errors; Roslyn analyzers in `Assets/Analyzers` run on every compile).
- All EditMode tests green.
- `dotnet csharpier format .` applied.
- Play-tested in `Assets/Scenes/CrashSite.unity` for anything that touches a scene. Exit play mode afterwards.
- No screenshots or temp files left under `Assets/`.

## Working with the Unity Editor
- Never bring the Unity window to the front (no AppActivate/focus tricks): the user works on this machine.
  The editor runs unthrottled and `Run In Background` is on, so play mode advances unfocused; trigger compiles with
  the MCP `refresh_unity` tool (it compiles and waits) instead of focusing the window.
- Only one agent may use the Editor at a time. Pure C# work can run in parallel in a git worktree.
- Virtual gamepad for play tests: `InputSystem.AddDevice<Gamepad>()` + `InputSystem.QueueStateEvent`; set `InputSystem.settings.backgroundBehavior = IgnoreFocus` while testing and restore `ResetAndDisableNonBackgroundDevices` after.
- Renamed serialized fields: add `[FormerlySerializedAs]`, reserialize the assets, then remove the attribute.

## Agents and token budget
- Close agents that are finished or idle; hand their remaining work to an agent already on that area.
- Keep parallel agents few: one agent per work stream (e.g. all Blender kits in one agent, in order), not one per item.
- New task = fresh agent with a short summary brief; retire agents whose history has grown long instead of reusing them.
- Wait for renders/builds in a background shell (`sleep` then check) and get notified on exit; never poll every minute
  through agent tool calls.

## Git
- Commit as `meQlause <ardialbrian@gmail.com>`. Never add a Co-Authored-By trailer or any Claude attribution.
- The repo is public: never commit keys, `.env`, or the ElevenLabs test SFX folder.
- Commit only when asked or when a task is verified done.
