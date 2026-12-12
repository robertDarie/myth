# World V2 phase 1 — art production request

Phase 1B keeps the filenames in `10-MATERIAL-INTEGRATION.md`. Drop those names in `client/Assets/ThronesOfMyth/Resources/Art/WorldV2/`. The older single-file names in the tables below (`WorldV2_Meadow_4096.png`, `WorldV2_OchreRoad_1024.png`, `WorldV2_River_512.png`) are not what the valley loads. Shoulder alpha is required. The road mesh faces up.

Phase 1A adds the material slots and the valley coordinate contract in `10-MATERIAL-INTEGRATION.md`. The playable default no longer bakes a unique 4096 chart. It blends tileable slots in world space. The 4096 chart remains an optional authored file, not a required launch step. Every procedural tile is **temporary**.

The valley prototype reuses project-owned Timber Road illustrations and fills every gap with **temporary** procedural paint or limestone boxes. Nothing in `WorldV2Paint` or `WorldV2Art` is final artwork. Do not treat a screenshot of this prototype as an approved texture.

Shared camera and light for every new plate:

- Strategy camera, orthographic, default size 14. View direction matches the existing cutout sprites: look vector `(0, -42, 30)`.
- Sun rotation `(52, -42, 0)`, warm white `(1.00, 0.93, 0.78)`. Upper-left highlights.
- Built-in pipeline, Gamma. No URP. No second light on pre-painted sprites.
- Reference crop: `docs/qa/evidence/timber-road-world/independent-visual-review/02-valley-reference/Valley-approved-reference.png`.

Import defaults unless a row says otherwise: mipmaps on, bilinear, aniso 8, sRGB/Gamma, no `_DETAIL_MULX2`.

## Ground

| | |
| --- | --- |
| Filename | `WorldV2_Meadow_4096.png` |
| Purpose | Unique ground chart for the first 64×64 valley chunk. Replaces the temporary `WorldV2Paint.Ground` bake. |
| Native resolution | 4096×4096. A 2048 version is only a fallback; it misses one texel per screen pixel at 1920×1080, ortho 14. |
| Aspect | 1:1 |
| Transparency | None. RGB. |
| Tiling | Not tiled. Clamp. One chart covers world `(90, 84)` through `(154, 148)`. |
| Camera | Top-down, matching the strategy view, not a perspective painting. |
| Light | Upper left, soft. Keep shade in the paint. The terrain shader must not multiply the chart by two. |
| Variations | Olive shade, sunlit yellow-green used sparingly, ochre worn into the road corridor, limestone near the river, wildflower clusters, a few rocky pockets. No neon yellow-green, no hard rectangles. |
| Unity import | RGB24, mipmaps, bilinear, aniso 8, Clamp, Read/Write off after the chart is assigned. |
| World size | 64×64 units. Target at least 64 texels per unit. |
| Reference | Valley meadow between the citadel and the bridge. |
| Priority | P0 |
| Status | **Temporary.** The current chart is seeded procedural color, not this file. |

## Road

| | |
| --- | --- |
| Filename | `WorldV2_OchreRoad_1024.png` |
| Purpose | Continuous dirt for the real home–bridge–mill journey. Replaces the temporary 1024 dirt tile. |
| Native resolution | 1024×1024 |
| Aspect | 1:1, sampled along the ribbon |
| Transparency | Alpha at the shoulders so grass can encroach. Opaque ochre in the traveled center. |
| Tiling | Repeat along the road. The cross-section (center, ruts, shoulders) must not repeat as a stripe across the width. |
| Camera | Top-down. |
| Light | Upper left, warm. |
| Variations | Wheel ruts, small stones, width that can be vertex-widened, soft shoulder. |
| Unity import | RGB or RGBA, Repeat, mipmaps, bilinear, aniso 8. |
| World size | About 3.4 units wide on the 23.4-unit route. The mesh already breaks at the deck. |
| Reference | The ochre path from the citadel gate to the bridge in the Valley painting. |
| Priority | P0 |
| Status | **Temporary.** Current road color is a procedural ochre tile plus a painted wear band in the meadow chart. |

## Water

| | |
| --- | --- |
| Filename | `WorldV2_River_512.png` |
| Purpose | Scrolling surface for the single river ribbon. Replaces the temporary near-white modulator. |
| Native resolution | 512×512 |
| Aspect | 1:1 |
| Transparency | Alpha for shore foam. The deep center is a vertex-color band, not a second stacked plate. |
| Tiling | Repeat along the current. No dark seam at the repeat. |
| Camera | Top-down. |
| Light | Upper left. Do not bake a black multiply that the shader then multiplies again. |
| Variations | Fine current, sparse foam specks. Shallow turquoise at the banks, deeper blue-green only in the center band. |
| Unity import | RGBA, Repeat, mipmaps, bilinear. |
| World size | Ribbon about 4 units wide, from 22 units south of the bridge to 20 units north. |
| Reference | The turquoise river in the Valley painting, including the pale shallows. |
| Priority | P0 |
| Status | **Temporary.** The current ribbon is a flat procedural tint. It does not yet read as deep water. |

## Banks and waterfall

| | |
| --- | --- |
| Filename | `WorldV2_BankCluster.png` |
| Purpose | One illustrated cluster of limestone, wet stones, and low flowers for the river edge. The existing `WetBoulders`, `FlowerLedge`, and `Cattails` stay in use until this exists. |
| Native resolution | 1024×1024 |
| Aspect | 1:1 |
| Transparency | Cutout around the cluster. |
| Tiling | None. |
| Camera | Same isometric as `TimberRoadCutout` sprites. |
| Light | Upper left, matching the olives and the citadel. |
| Variations | Three clusters, different silhouettes. |
| Unity import | Existing Timber Road sprite settings. Unlit cutout. No receive-light on the painted highlights. |
| World size | About 1.2 to 2.0 units tall. |
| Reference | Rocks and flowers along the painted river. |
| Priority | P1 |

The waterfall uses the existing `Art/TimberRoad/Cascade/TwinCascade` plate. A dedicated east-west fall is not required for this chunk if that plate stays. It is placed just north of the deck, inside city vision.

## Bridge

| | |
| --- | --- |
| Filename | `WorldV2_StoneBridge_EW_Deck.png` and `WorldV2_StoneBridge_EW_NearRail.png` |
| Purpose | East-west bridge for this route. `StoneBridge.png` is a painted diagonal and does not match the server line, so it is not used as the deck. |
| Native resolution | Deck 1024×512. Near rail 1024×256. |
| Aspect | Deck 2:1. Rail 4:1. |
| Transparency | Cutout outside the stone. The near rail is a separate layer so it can draw in front of troops. |
| Tiling | None. |
| Camera | Same isometric as the citadel. The road enters the short ends, not a corner. |
| Light | Upper left. |
| Variations | One deck, one near rail, one far rail if the far rail cannot be part of the deck plate. |
| Unity import | Unlit cutout, same as the other Timber Road plates. |
| World size | Deck footprint 5.4 units along the road and 2.3 units across. Near rail about 0.9 units tall. Corners are listed in `10-PHASE-1-ROUTE.md`. |
| Reference | The stone arch in the Valley painting, redrawn for an east-west crossing. |
| Priority | P0 |
| Status | **Temporary.** The prototype deck, rails, posts, and abutments are limestone-colored cubes with a 128 procedural block texture. They are not the bridge plate. |

## Buildings

The Greek citadel and the timber mill plates are reused:

- `Art/TimberRoad/Sprites/GreekCitadel`
- `Art/TimberRoad/Sprites/TimberMill`

They are the right illustrations. They still need ground contact.

| | |
| --- | --- |
| Filename | `WorldV2_CitadelYard.png`, `WorldV2_MillYard.png` |
| Purpose | Flat yard and path where each building meets the road, so the sprite does not sit on a hard oval of shadow. |
| Native resolution | 1024×512 each |
| Aspect | 2:1 |
| Transparency | Soft alpha at the outer edge only. |
| Tiling | None. |
| Camera | Top-down, aligned to the road. |
| Light | Upper left, low contrast. |
| Variations | One yard per building. |
| Unity import | RGBA, Clamp, mipmaps. |
| World size | Citadel yard about 6 units wide. Mill yard about 4 units wide. |
| Reference | Stairs and path at the citadel gate in the Valley painting. |
| Priority | P1 |

Prototype scales, not final: citadel height 5.4 (the live Timber Road plate is 7.4), mill height 3.2 (live plate 3.6). The smaller citadel keeps the 23.4-unit route readable. Do not treat these heights as the approved building size.

## Vegetation

Reused, and acceptable as the prototype set:

- `Trees/AncientOlive`, `Trees/Cypress`
- `Sprites/MediterraneanForest`
- `Understory/Lavender`, `Understory/GrassStones`
- `Haul/BoundLogs` on the near wood, not a second mill

| | |
| --- | --- |
| Filename | `WorldV2_Understory_A.png`, `WorldV2_Understory_B.png`, `WorldV2_Understory_C.png` |
| Purpose | Three different low clumps so the valley is not one lavender and one grass card repeated. |
| Native resolution | 512×512 each |
| Aspect | 1:1 |
| Transparency | Cutout. |
| Tiling | None. |
| Camera | Same isometric as the olives. |
| Light | Upper left. |
| Variations | The three files are the variations. No identical spacing. |
| Unity import | Unlit cutout. |
| World size | 1.0 to 1.6 units tall. |
| Reference | Flowers and grass tufts in the Valley foreground. |
| Priority | P1 |
| Status | Current scatter is a seeded placement of the existing cards. The placement seed is temporary. |

## Contact shadow

| | |
| --- | --- |
| Filename | `WorldV2_ContactBlob.png` |
| Purpose | Soft oval under each illustrated sprite. Replaces the temporary 64×64 radial blob. |
| Native resolution | 128×128 |
| Aspect | 1:1 |
| Transparency | Soft alpha, zero at the rim. |
| Tiling | None. Clamp. |
| Camera | Top-down. |
| Light | The blob is the shadow. Do not paint a hard rectangle. |
| Variations | One. |
| Unity import | RGBA, Clamp, no mipmaps needed at this size. |
| World size | Scaled per sprite, clamped to about 0.6–2.4 units. |
| Priority | P1 |
| Status | **Temporary.** |

## Not requested

No new civilization, commander, or NPC art. No URP materials. No replacement of Mana or Aether icons. The legacy world keeps its current assets when `--thrones-world-v2` is absent.
