# Ch6 IceKit props: placement in Unity

Models are in `Assets/Models/StoryKits/IceKit/`. Modelled and re-imported in Blender 5.3.1. Not opened in Unity yet.
Sizes are metres. The pivot is at floor level. All pieces import upright with zero root rotation.

## Updated in place (same GUID, scenes pick them up on import)
`Frozen_Truck`, `Frozen_Snowcat`, `Frozen_Cargo_Sled`, `Frozen_Snowmobile`, `Frozen_Crawler_Tractor`, `Frozen_Lander_Skiff`:
orange is now the embedded material `Accent_Orange_Frost`, with frost and bare metal patches. `Cable_Run_Ice`: dark cables on
brackets, 312 triangles instead of 784.

`Tools/Campaign/prepare.py` copies models from `../tools/blender/export/IceKit`. Copy these seven files there before running
it again, or it restores the old versions.

## Keycard doors
`Door_Keycard_Locked.fbx` holds the blue, green and red door on the same spot, and all four gates show the three at once.
In `Ch6_IceOutpost.unity`, under `Chapter Mechanics/<gate>/Barrier`, delete `Door_Keycard_Locked` and drag in the new model at
position 0, rotation 0.

| Gate | Model | Marks |
|---|---|---|
| D3 | `Door_Keycard_Blue` | cyan, one bar |
| D13, D16 | `Door_Keycard_Red` | red, two bars |
| D18 | `Door_Keycard_Green` | green, three bars |

## Lyra's room (area A8)
Drag `Lyra_Room_Set` under `Module_Lyra_Quarters` and set position (0, 0.065, 0), rotation 0, scale 1. The offset keeps the rug above the terrain. It holds the rug, bed, desk, photo
board, bookshelf, armchair, lamp, folding screen, packed bag and broken window, already arranged along the west wall. Move
random dressing that overlaps it. Each piece is also a separate `Lyra_*` model.

## Other props
| Model | Where |
|---|---|
| `Specimen_Cage_Open` | Specimen Vault, one or two between the closed cages |
| `Cart_Overturned` | Lab Hall lanes, Cryo Lab |
| `Stain_Dark_Pool`, `Stain_Dark_Drag`, `Stain_Dark_Splatter` | Floors: drag from the open cage toward the exit |
| `Window_Broken_Frost` | On a module window: pivot on the pane, floor level, frost side into the room |
| `Fence_Run_24m` | Gate Yard and landing field perimeter, end to end, small yaw change per run |
| `Fence_Section_4m_Lean`, `Fence_Section_4m_Sag` | Mixed into single 4 m sections |
