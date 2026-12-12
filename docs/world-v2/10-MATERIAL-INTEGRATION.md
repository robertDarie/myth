# World V2 material integration

Phase 1A presentation contract. World V2 stays off unless `--thrones-world-v2` is passed. No server rule change. The deck footprint stays 5.4 by 2.3 on the review-save straight march.

Drop finished paintings in `work/WorldV2/SourceArt/`, then copy the approved files into `client/Assets/ThronesOfMyth/Resources/Art/WorldV2/`. The resource name is the filename without `.png`. If a file is missing, the player generates a **temporary** tile, caches it under the local app-data folder for seed `20261212-1b`, and names the texture `TEMPORARY …`. A temporary tile is not final artwork. The `1b` cache is separate from the phase 1A tiles so the shoulder alpha is not stuck on an older opaque PNG.

Phase 1B: the road ribbon faces upward. `Cull Back` stays on. `WorldV2_RoadShoulder.png` alpha is the grass blend on the outer band of the mesh. The traveled center stays opaque. A file dropped on its catalog name replaces that slot with no code change. The art importer sets sRGB, mipmaps, bilinear, aniso 8, and max size 4096. Repeat or Clamp follows that file’s row. Contact marks accept `WorldV2_ContactWide`, `WorldV2_ContactOffset`, and `WorldV2_ContactIrregular`. The older `WorldV2_ShadowWide` names still load as aliases.

Shared import unless a row says otherwise: Gamma / sRGB, mipmaps, bilinear, aniso 8, no `_DETAIL_MULX2`. Built-in pipeline. Do not multiply a painted albedo by two.

Shared light: sun rotation `(52, -42, 0)`, color `(1.00, 0.93, 0.78)`, intensity `0.95`. Upper-left highlights. Illustrated sprites stay on the unlit cutout shader so the paint is not lit a second time.

Shared camera for upright plates: orthographic strategy view, look vector `(0, -42, 30)`. Ground, road, and water plates are top-down, not isometric.

Reference painting: `docs/qa/evidence/timber-road-world/independent-visual-review/02-valley-reference/Valley-approved-reference.png`.

Coordinate layout, analytical elevation, no meadow noise: `docs/world-v2/layout/valley-layout.png` and `docs/world-v2/layout/valley-layout.json`. The chunk is world `(90, 84)` through `(154, 148)`. Image north is up.

## How the materials combine

The terrain mesh is one carved heightfield. Vertex color carries the blend: riverbed, rock, flowers, and sun versus shade. The ground shader samples two incommensurate world-space scales (`0.12` and `0.2484` tiles per unit) and mixes them with a smooth sine, so a repeat does not form a visible grid. One tile is about 8.3 units across. A 512 texture at that scale is about 61 texels per unit, above one texel per screen pixel at ortho 14 on 1920×1080 (about 39 pixels per unit).

An optional unique chart `WorldV2_MeadowChart` replaces the splat when it is present, or when the launch passes `--thrones-world-v2-ground 2048` or `4096`. Normal launches do not bake that chart.

Water keeps depth testing. The riverbed is carved at least 0.18 units under the water surface inside the ribbon. The shader does not draw water over the whole scene.

## Ground tiles

Each ground file: 512×512 minimum, 1024×1024 recommended, aspect 1:1, opaque RGB, seamless on both axes, top-down, upper-left light, Repeat wrap. World coverage is the tile period, about 8.3 units, not the whole chunk. Variations are the separate files below, not alternate frames inside one file. Material: `ThronesOfMyth/WorldV2Ground` splat. Color should stay in the Valley range: olive shade, limited sunlit yellow-green, limestone, ochre. No neon yellow-green.

| File | Purpose | Color | Priority |
| --- | --- | --- | --- |
| `WorldV2_MeadowSun.png` | Sunlit grass | Warm olive, not neon | P0 |
| `WorldV2_MeadowShade.png` | Shade and hollows | Darker olive | P0 |
| `WorldV2_MeadowFlowers.png` | Wildflower breaks | Sparse lavender and cream on grass | P0 |
| `WorldV2_DryGrass.png` | Dry shoulders | Straw over olive | P1 |
| `WorldV2_RockyGround.png` | Rocky patches | Limestone chips in soil | P1 |
| `WorldV2_Riverbed.png` | Bed seen through the water | Wet stone, darker in the trough | P0 |
| `WorldV2_Riverbank.png` | Soil where the bank leaves the water | Limestone and damp earth | P0 |

`WorldV2_MeadowChart.png` is optional. 4096×4096, 1:1, opaque, Clamp, not tiled. It covers the 64×64 chunk once. UV origin is the chunk corner `(90, 84)`, V increases with world Z (north). Use it only if a single painting is preferred over the tiles. Status of the runtime chart bake: **temporary**, and it is not the default.

## Road

| | `WorldV2_OchreRoad.png` | `WorldV2_RoadShoulder.png` |
| --- | --- | --- |
| Purpose | Traveled center of the real home–bridge–mill road | Soft edge where grass returns |
| Minimum | 512×512 | 512×512 |
| Recommended | 1024×1024 | 1024×1024 |
| Aspect | 1:1 | 1:1 |
| World size | Ribbon about 3.7 units wide. The mesh stops 3.42 units from the deck center so it does not enter the channel. | Same ribbon, outer UV |
| Transparency | Opaque. Alpha is ignored on the center band. | Alpha is the blend. Keep the middle of the tile opaque. Let alpha fall off irregularly toward V 0 and V 1 so the mesh rectangle disappears into the meadow. A fully opaque shoulder leaves a hard edge. |
| Tiling | Seamless along the road (texture U). The cross-section must not stripe across the width. | Seamless along the road |
| UV | U along the route, V across. V 0.5 is the center. | Same |
| Camera | Top-down | Top-down |
| Light | Upper left, warm | Upper left |
| Variations | Ruts and small stones live in this file | Grass encroachment lives in this file |
| Import | Repeat, mipmaps, bilinear, aniso 8 | Repeat, mipmaps, bilinear, aniso 8 |
| Material | `ThronesOfMyth/WorldV2Road` `_MainTex` | `_Shoulder` |
| Pivot | Not a sprite. UV origin is the tile corner. | Same |
| Reference | Ochre path in the Valley painting | Soft shoulder beside that path |
| Priority | P0 | P0 |
| Status | **Temporary** procedural ochre until the file exists | **Temporary** |

## Water

The ribbon is one mesh. Surface height is 0.82 upstream of across `-5.6`, falls to 0.00 by across `-3.4`, and stays 0.00 through the bridge and downstream. Across is the coordinate perpendicular to the road, negative toward north. Vertex color is the temporary turquoise. When `WorldV2_ShallowWater.png` is authored, the shader uses the paintings instead of multiplying a second dark color onto the vertex tint.

| | Shallow | Deep | Foam |
| --- | --- | --- | --- |
| File | `WorldV2_ShallowWater.png` | `WorldV2_DeepWater.png` | `WorldV2_RiverFoam.png` |
| Purpose | Bank-side water | Center current | Shore foam, added where the ribbon UV approaches either edge |
| Minimum | 512×512 | 512×512 | 256×256 |
| Recommended | 1024×1024 | 1024×1024 | 512×512 |
| Aspect | 1:1 | 1:1 | 1:1 |
| World size | Ribbon up to 4.1 units wide, from 20 units north of the bridge to 18 units south | Same | Edge of that ribbon |
| Transparency | Opaque RGB. The mesh alpha is the depth, not a hole in the tile. | Opaque RGB | Alpha holds the foam. Empty texels stay alpha 0. |
| Tiling | Seamless. No dark seam. | Seamless | Seamless along the current |
| UV | U follows the current. V 0 and 1 are the shores, 0.5 is the center. | Same | Same, scrolled slowly |
| Camera | Top-down | Top-down | Top-down |
| Light | Pale turquoise, upper-left glints only | Deeper blue-green, still readable | Near white |
| Variations | Fine current | Slightly darker trough | Broken streaks, not a solid bar |
| Import | Repeat, mipmaps, bilinear | Repeat, mipmaps, bilinear | Repeat, RGBA, mipmaps |
| Material | `WorldV2Water` `_Shallow` | `_Deep` | `_Foam` |
| Pivot | Tile corner | Tile corner | Tile corner |
| Reference | Pale edges of the Valley river | Center of that river | Foam on the painted rocks |
| Priority | P0 | P0 | P1 |
| Status | **Temporary** vertex color plus a near-white modulator | **Temporary** | **Temporary** streaks |

## Bridge plates

Temporary limestone boxes remain until these files exist. The army walks the server line through the deck center. A plate that only covers a corner is not usable.

Deck center is the bridge center in `valley-layout.json`. Local +Z is toward the mill (world `dir`). Local +X is toward the near parapet (world `perp`, the camera side). Deck top is y `0.16`. Deck bottom is y `0.06`. Water at the crossing is y `0.00`.

| | Deck | Near parapet | Far parapet | Arch |
| --- | --- | --- | --- | --- |
| File | `WorldV2_StoneBridge_EW_Deck.png` | `WorldV2_StoneBridge_EW_NearRail.png` | `WorldV2_StoneBridge_EW_FarRail.png` | `WorldV2_StoneBridge_EW_Arch.png` |
| Purpose | Walk surface. Replaces the deck box when this file is present. | Foreground rail, in front of troops. Replaces the near parapet boxes. | Far rail, behind troops. Replaces the far parapet boxes. | South facade of the opening. Replaces the arch piers. Abutment boxes stay. |
| Minimum | 1026×437 | 1026×200 | 1026×137 | 1026×219 |
| Recommended | 2052×874 | 2052×400 | 2052×274 | 2052×437 |
| Aspect | 5.4:2.3 | 5.4:1.05 | 5.4:0.72 | 5.4:1.15 |
| World size | 5.4 along the road, 2.3 across. Pivot center, y = 0.18. | 5.4 along the road, 1.05 tall. Bottom on the deck top, south lip. | 5.4 along the road, 0.72 tall. Bottom on the deck top, north lip. | 5.4 along the road, 1.15 tall, bottom at the riverbed. The 2.3 roadway is the depth, not this width. |
| Transparency | Alpha 0 outside the stone. Short ends stay opaque where the road meets them. | Cutout around the rail | Cutout | Cutout. The opening must be transparent so the river shows through. |
| Tiling | None | None | None | None |
| UV / orientation | Image right = near parapet (south, camera). Image top = mill end (west). | Upright, facing south. Local width runs toward the mill. Bottom edge on the deck. | Same facing. Bottom edge on the north lip. | Upright, facing south. The opening is transparent. |
| Camera | Top-down | Isometric `(0, -42, 30)` | Same | Same |
| Light | Upper left | Upper left | Upper left | Upper left |
| Pivot | Center pixel. That pixel is the deck center. | Bottom center | Bottom center | Center of the opening |
| Import | Unlit cutout, Clamp, mipmaps, bilinear | Same. Render after the troops. | Same. Render with the deck. | Unlit cutout, Clamp |
| Material | Replacement for the `Bridge deck` box | `Bridge near parapet` | `Bridge far parapet` | `Bridge arch` |
| Reference | Valley stone arch, redrawn east-west | Near wall of that arch | Far wall | The opening and the water contact |
| Priority | P0 | P0 | P1 | P1 |
| Status | **Temporary** boxes | **Temporary** boxes | **Temporary** boxes | **Temporary** piers under the deck, leaving the center line clear |

`StoneBridge.png` remains the wrong diagonal and is not the deck.

Ground transition and water contact are runtime decals named `Bridge ground transition` and `Bridge water contact`. They use the temporary foundation mask until a painted yard exists. They are not final art.

## Yards and contact

| | Citadel yard | Mill yard | Gate ground | Contact marks |
| --- | --- | --- | --- | --- |
| File | `WorldV2_CitadelYard.png` | `WorldV2_MillYard.png` | `WorldV2_GateGround.png` | `WorldV2_ContactWide.png`, `WorldV2_ContactOffset.png`, `WorldV2_ContactIrregular.png` |
| Purpose | Irregular courtyard under the citadel | Working yard under the mill | Short path from the gate onto the road | Three different grounding marks. Not one oval under every sprite. |
| Minimum | 512×384 | 512×384 | 512×256 | 128×128 each |
| Recommended | 1024×768 | 1024×768 | 1024×512 | 256×256 each |
| Aspect | About 4.6:3.4 | About 3.1:2.4 | About 2.4:1.35 | 1:1 |
| World size | 4.6 by 3.4 at the home | 3.1 by 2.4 at the mill | 2.4 by 1.35, 2.2 units from the home toward the bridge | Scaled per sprite, roughly 0.5–2.6 units |
| Transparency | Soft alpha, ragged edge, zero outside | Same | Same | Soft alpha, zero at the rim. No hard rectangle. |
| Tiling | None. Clamp. | None | None | None. Clamp. |
| Camera | Top-down | Top-down | Top-down, road axis vertical in the file | Top-down |
| Light | Warm limestone, low contrast | Timber dust and ochre | Ochre into grass | The mark is the shadow. Upper-left offset is applied in the scene, not as a second light. |
| Pivot | Center | Center | Center | Center |
| Import | RGBA, Clamp, mipmaps | Same | Same | RGBA, Clamp |
| Material | Decal `TEMPORARY Citadel courtyard` until replaced | `TEMPORARY Mill working yard` | `TEMPORARY Gate entrance ground` | Sprite shadow quads |
| Reference | Valley citadel stair and path | Mill yard in that painting | The path leaving the gate | Contact under the olives |
| Priority | P1 | P1 | P1 | P1 |
| Status | **Temporary** ragged mask | **Temporary** | **Temporary** | **Temporary** generated blobs |

## Vegetation

Reuse `AncientOlive`, `Cypress`, `MediterraneanForest`, `Lavender`, `GrassStones`, `WetBoulders`, `FlowerLedge`, `Cattails`, `TwinCascade`, and `BoundLogs`. Groves are grouped on the north and south rims and beside the citadel and mill, with a satellite clump so they are not single islands. The road corridor, the channel, the deck, and the resource nodes stay clear. Bank plants sit outside the water, including the banks north of the bridge. A boulder cluster sits just upstream of the falls lip. The cascade mouth itself stays clear. The waterfall sheet’s bottom meets the pool. Sprites take their base from the terrain height at that point. `WorldV2_Understory_A.png`, `_B.png`, and `_C.png` replace the understory cards when those files are present.

`WorldV2_Understory_A.png`, `_B.png`, and `_C.png` are still requested. 512×512 minimum, 1024×1024 recommended, 1:1, cutout, no tiling, isometric `(0, -42, 30)`, upper-left light, unlit cutout import, about 1.0–1.6 units tall, pivot at the base. Priority P1. The current clumps are the existing cards. That reuse is not a new painting.

## Color treatment

Painted albedo carries the highlight. The terrain wrap light is `ndotl * 0.7 + 0.34`. The road wrap is `ndotl * 0.65 + 0.42`, and the shoulder alpha blends only the outer band. Do not add bloom, a sharpen pass, or a grade to hide a seam. Temporary colors are darker olive, ochre about `(0.62, 0.38, 0.14)`, and turquoise vertex tints. Replace them with the files above. Do not retint Mana or Aether.
