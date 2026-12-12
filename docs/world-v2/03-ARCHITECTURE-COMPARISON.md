# Architecture comparison

The target is the approved Valley painting, judged in gameplay at normal zoom, not as a beauty render. The current pipeline is **Built-in**, Gamma, `m_CustomRenderPipeline` unset, and `Packages/manifest.json` has no Universal or High Definition Render Pipeline package. Any URP migration is a separate project. It is not evidence that the Valley can be matched.

Scores are relative to that target: High / Medium / Low. They are engineering judgments from the source above, not measurements from a prototype.

## A. Refactor the current world renderer

Keep `WorldView`, the 256-unit ground cube, IMGUI labels, and Timber Road sprites. Fix pads, river quads, ridge meshes, and label offsets in place.

| Criterion | Assessment |
|---|---|
| Fidelity | Low ceiling. The 1024² atlas cannot supply 1 texel per screen pixel at orthographic size 14. |
| Zoom | Close zoom magnifies the same texels. |
| Terrain and water | Water can become one mesh. Terrain density cannot, without replacing the atlas. |
| Animation | Existing sprite and unit clips stay. |
| Occlusion | Billboard sort and `MarchOcclusionFade` only. |
| Dynamic changes | Already works (nodes, fog cells, marches). |
| Large map | One atlas is why the large map looks soft. |
| Desktop | Already runs on the review GPU. |
| Mobile later | Same density problem, tighter memory. |
| Memory | Low. |
| Art workload | Small, but cannot reach the painting. |
| Asset reuse | Highest. |
| Complexity | Lowest. |
| Maintenance | One more layer of flags on `WorldView`. |
| Integration risk | Lowest, and the review already showed the ceiling. |

Use A only for defects that are pure bugs (label offset, removing `CityTerrace` under a painted site) if the owner wants those before V2. Do not call that a reconstruction.

## B. Separate hand-painted 2.5D renderer

A new scene: painted ground cards or a single high-resolution valley plate, billboard props, orthographic camera. The 256 map stays on the old renderer.

| Criterion | Assessment |
|---|---|
| Fidelity | Medium for a **fixed** camera that matches the painting. Low once the player pans and zooms, unless the plate is huge. |
| Zoom | A plate authored at 1600×900 blurs when zoomed in, same failure mode as the atlas. |
| Terrain and water | A painted plate can include the river. Elevation is a drawing, not a surface armies stand on. |
| Animation | Sprites and flipbooks. Weak for water flow across a zoom. |
| Occlusion | Sort by depth. Bridges need a manual front/back split. |
| Dynamic changes | Fog and depletion must be overlaid. A baked plate fights that. |
| Large map | Streaming many plates. Seams return. |
| Desktop | Cheap. |
| Mobile later | Best of the set if art stays 2D. |
| Memory | Large if every zoom level has a unique plate. |
| Art workload | High for every camera the player can reach. |
| Asset reuse | Strong for citadel, trees, mill, bridge sprites. |
| Complexity | Medium. |
| Maintenance | Two renderers. |
| Integration risk | Medium. Route alignment is still unsolved. |

B matches the painting in one screenshot and fails the zoom requirement that rejected the current atlas.

## C. Fully stylized hand-painted 3D

Replace props and terrain with modeled, hand-painted meshes. Likely wants a lit pipeline (URP) for consistent sun and shadow.

| Criterion | Assessment |
|---|---|
| Fidelity | High **after** a new art set. Current sprites are not that set. |
| Zoom | Good if texel density is authored per asset. |
| Terrain and water | High. |
| Animation | High (skeletons, water, cloth). |
| Occlusion | Real depth. |
| Dynamic changes | Standard. |
| Large map | Streaming and LOD required. |
| Desktop | Fine if budgets are capped. |
| Mobile later | Possible with LOD. URP is the usual route. **Not installed today.** |
| Memory | High during production. |
| Art workload | Highest. Little of the Valley PNG becomes a model without repainting. |
| Asset reuse | Low for sprites. Some trim textures could be sampled. |
| Complexity | Highest. |
| Maintenance | New art pipeline plus a renderer migration. |
| Integration risk | High. Built-in shaders (`TimberRoadCutout`, `KingdomVeil`, Standard detail) would be rewritten. |

No prototype evidence in this repo shows a URP migration. `GraphicsSettings` and the package manifest are the evidence that C starts with a pipeline change, not a scene change. Defer C.

## D. Hybrid: 3D terrain, illustrated environment

Chunked terrain mesh with painted splat or decal textures at gameplay density. Water is one ribbon mesh. Citadel, trees, mill, and bridge stay illustrated cards or card-on-mesh until a modeled replacement exists. Camera stays the strategy orthographic rig so HUD and picking math survive. Lighting stays the current sun for the prototype.

| Criterion | Assessment |
|---|---|
| Fidelity | Medium-high for ground, water, and road. Props stay at current sprite quality until repainted. |
| Zoom | Meets the target if chunks are authored for ortho size 3 through 14. |
| Terrain and water | Continuous river, banks, and a modest height field. |
| Animation | Sprite props plus scrolling water UVs. Unit animation unchanged. |
| Occlusion | Terrain occludes by depth. Sprites still need a sort or a split bridge (deck vs near parapet). |
| Dynamic changes | Splat weights and prop visibility from snapshots. |
| Large map | Chunk streaming. The rest of the 256 map can stay on `WorldView` until replaced. |
| Desktop | One extra mesh per visible chunk. Review machine was a GTX 1080. Budget in the valley doc. |
| Mobile later | Same content can move to URP later if textures stay within a budget. Not required now. |
| Memory | A valley chunk set, not a 1024² world plate. |
| Art workload | New ground, road, and river textures. Reuse prop PNGs. |
| Asset reuse | Best balance. |
| Complexity | Medium. New assembly, old gameplay. |
| Maintenance | Flag-isolated. Delete the assembly to roll back. |
| Integration risk | Medium, concentrated in coordinates and fog, not in combat math. |

## Recommendation

**D.** A is already exhausted for fidelity. B fails zoom. C spends the art budget and a pipeline migration before a playable valley exists.

```mermaid
flowchart TD
  painting[Valley painting]
  A[A refactor atlas]
  B[B painted plate]
  C[C full 3D plus URP]
  D[D chunk terrain plus sprites]
  painting --> D
  A -->|density ceiling| stopA[Do not make this the reconstruction]
  B -->|zoom blur| stopB[Screenshot only]
  C -->|no URP in project| later[Later if D ground is approved]
  D --> proto[Feasibility prototype]
```

Tradeoff accepted: the first valley will not have modeled cliffs or skeletal crowds. It will have a road and river that stay sharp when the camera moves, and a honest test of whether armies can cross the bridge the server actually uses.
