# Asset reuse and production

Source art lives in `client/Assets/ThronesOfMyth/Resources/Art/TimberRoad/`. The Valley painting is `work/TimberRoad/Reference/Valley.png` (gitignored `work/` tree locally; a copy is in the published visual-review folder).

Reuse means the PNG can appear in World V2 without pretending the current ground bake is reusable.

## Reuse as sprites

These survived the review as recognizable silhouettes. They may be placed in the valley if a zoom-6 capture stays clean.

| Asset | Pixels | Notes |
|---|---|---|
| `Sprites/GreekCitadel.png` | 556×556 | Gate is part of this sprite. Labels covered it. |
| `Sprites/TimberMill.png` | 576×508 | Keep off the orange apron box. |
| `Sprites/StoneBridge.png` | 556×433 | Yaw must stay 0 for this camera. Deck sort is unsolved. |
| `Trees/AncientOlive.png` | 629×583 | |
| `Trees/Cypress.png` | 228×621 | Reads thin at gameplay size. |
| `Trees/Grove.png` | 521×599 | Diagnostic visibility only in the review. |
| `Trees/UmbrellaPine.png` | 626×567 | Diagnostic visibility only. |
| `Sprites/MediterraneanForest.png` | 556×556 | Repeats if tiled along a border. |
| `Understory/Lavender.png` | 579×416 | |
| `Understory/GrassStones.png` | 578×341 | |
| `Banks/WetBoulders.png` | 533×285 | Sparse in the old scene. |
| `Banks/FlowerLedge.png` | 586×365 | |
| `Banks/Cattails.png` | 507×470 | |
| `Haul/Boards.png`, `Haul/BoundLogs.png` | small props | Yard dressing only. |
| `Cascade/TwinCascade.png` | 1752×650 | Only if it sits on the new waterfall. Not a river. |

Cutoff shader: `TimberRoadCutout.shader`. Do not put these on Standard if the atlas padding returns.

## Do not reuse as the valley ground

| Asset | Why |
|---|---|
| Baked 1024² runtime atlas | Density ceiling. It is generated, not authored. |
| `Terrain/SunlitMeadow.png` 623² as a world-scaled map | Review: brighter and coarser in game. May be a **tile** sample, not the valley chart. |
| `Terrain/GoldenDirtRoad.png` the same way | Current road UV never read as the painting. |
| `River/DeepCurrent.png` on stacked quads | Joins failed. Texture might be reused on **one** ribbon after the importer settings are chosen on purpose. |
| `Grades/CloudShade.png`, `MillChips.png`, `GateGravel.png` as opaque cards | These are the rectangular-pad family. |
| `ProvinceCliffFace` / ridge meshes | Different style from the painting. Repeated every 4 units. |
| Fort and gate meshes that are not the Greek citadel | Review called the style clash out. No honest pair was claimed. |

## New production the valley needs

| Need | Why existing files are not enough |
|---|---|
| Meadow/dirt/rock textures authored for ~32 texels per world unit at the chunk | The 623² tiles cannot cover 64×64 units at that density without repeating into noise. |
| Road decal with a soft shoulder | The bake’s road is a few texels wide. |
| River surface for a single mesh | Current river is a stack of quads plus a tint. |
| Bank blend | Ledge sprites are props, not a continuous shore. |
| Bridge depth split or a simple deck mesh | One card cannot occlude troops correctly. The review left parapet occlusion unverified. |
| Optional waterfall sheet | Only if `TwinCascade` cannot be anchored to the height step. |

No paid generation. No replacement of commander portraits.

## Importer rule for anything new

Write the `.meta` you intend to ship, and make `MythArtImporter` agree with it. The river mismatch (Repeat/mips/aniso 4 versus Clamp/mips off/aniso 8) is the precedent. Valley ground should be Clamp, mipmaps on, uncompressed, max size at least 2048 for the chunk map. River ribbon, if it tiles along length, should be Repeat **in both the meta and the importer**, with mips on. Do not discover the setting at fresh import time.

## Work the old scene can abandon inside the valley

When the flag is on, the valley host should not spawn `CityTerrace` under painted sites, `ApronEarth` boxes, `TimberRoadRiver` quads, or `ProvinceRidge` inside the valley rect. Those objects are why the painting does not survive contact with the current scene.
