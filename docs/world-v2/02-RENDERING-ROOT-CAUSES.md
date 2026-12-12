# Rendering root causes

Evidence: `docs/qa/evidence/timber-road-world/independent-visual-review/` at baseline `3739bc00`. Images were compared with the source that produced them. Classes:

- **Confirmed** — source mechanism and a published image agree.
- **Probable** — mechanism is in source and matches the picture, but a toggle did not isolate it.
- **Unverified** — reported or suspected, not isolated.

Owner approval remains withheld.

## Density of the whole-world atlas

**Confirmed.**

`WorldView.Environment.BuildKingdomEnvironment` builds one `Texture2D` of **1024×1024** `RGB24` when `--thrones-timber-road-world` is on (512 otherwise). The ground cube is scaled to `WorldSize` **256**.

| Quantity | Value at normal gameplay |
|---|---|
| Texels per world unit | 1024 / 256 = **4** |
| Orthographic size | 14 (`StrategyCamera`) |
| Visible height | 28 world units |
| 1600×900 vertical pixels per unit | 900 / 28 ≈ **32** |
| Screen pixels per ground texel | 32 / 4 ≈ **8** |

At the close-zoom floor (orthographic size 3) the same texel covers on the order of **30+ screen pixels**. Mipmaps and bilinear filtering blur a signal that was already coarser than the framebuffer. Anisotropy 8 does not create texels that were never baked.

The review stills `01-world-overview/03-close-zoom.png` and `04-far-zoom.png` show that softness. Far zoom hides it by making the whole valley a carpet, which matches a single Clamp atlas.

## Color space and sampling

**Confirmed path. Probable share of the yellow-green cast.**

- Project color space is Gamma (`ProjectSettings` `m_ActiveColorSpace: 0`).
- The atlas is RGB24. Painted sources are copied with `TimberRoadPresentation.ReadableCopy` (sRGB read/write blit) and then `SetPixels` into the atlas.
- South meadow procedural color includes about `(0.78, 0.64, 0.30)` and `(0.38, 0.72, 0.28)` before a 90% lerp toward the painted sample (`WorldView.Environment.cs`).
- A second sample of the meadow or wildflower map is assigned to `_DetailAlbedoMap` with scale `(36, 36)` and keyword `_DETAIL_MULX2` on the Built-in Standard shader. That keyword is a multiply-by-two detail blend.

The review asset notes say the in-game meadow is brighter and coarser than `SunlitMeadow.png`. The multipliers exist. No capture in the package disables only `_DETAIL_MULX2`, so the exact fraction of the cast is **probable**, not a single-cause proof.

## Roads

**Confirmed.**

`RoadFrame` / `RoadDistance` paint a band a couple of world units wide into the same 4-texel-per-unit atlas. A one-unit road core is about four texels. At normal zoom that is a faint smear, not the Valley painting’s ochre track.

The road polyline is a client constant. It is not `MAP_CORRIDORS` and not the server march route. `02-valley-reference/reference-vs-closest-gameplay.png` shows the painting’s continuous road and the gameplay frame’s lack of that read.

## Rectangular ground patches

| Artifact | Class | Source |
|---|---|---|
| Gray pad under painted resource nodes | **Confirmed** | `WorldArtFactory.Resources.Resource` calls `CityTerrace` even after `TimberRoadResourceSites.TryPaint` |
| Orange apron under the timber yard | **Confirmed** | `WorldArtFactory.Craft.TimberRoadWoodYard` box in `ApronEarth` |
| Large soft rectangles on open meadow | **Probable** | Review: cloud-off does not remove them (`REPORT.md`). `TimberRoadGrades` and `TimberRoadAmbient` try to hide atlas-pad rectangles. The remaining meadow blocks were not pinned to one renderer. |
| Occupation “beds” baked into the atlas | **Probable** | `Clearings` darken disks in the ground bake. They are round-ish, not hard quads. |

Stills: `05-rendering-defects/D-rectangular-meadow-patches-home.png`, `E-mill-platforms.png`, `F-quarry-platform.png`.

## River joins and importer mismatch

**Confirmed joins. Unverified cause split.**

`TimberRoadRiver.Build` lays flat quads, span `length + 0.95`, deep and shallow stacked, plus a extra quad under `(33, 0.01, 33)`. Materials are `Sprites/Default` with tint. The review still shows dark transverse bands and straight ends (`A-river-joins-mill-arrival.png`, `B-river-deep-pair.png`). Deep-water off still leaves bands (`K-deep-water-toggle-off.png`), so the deep layer alone is not the whole defect.

`MythArtImporter.OnPreprocessTexture` forces Timber Road river textures to **Repeat, mipmaps on, anisotropy 4**. Committed `River/DeepCurrent.png.meta` still records **Clamp, mipmaps off, anisotropy 8**. The fresh-import diff is `06-technical-reports/importer-differences.diff`. The review states the causal share of that mismatch is **not isolated**.

## Legacy geometry beside painted props

**Confirmed.**

Painted citadel, mill, bridge, trees, and sites are cutout sprites (`TimberRoadSprites`, `TimberRoadCutout.shader`, cutoff 0.35). The same scene still instances:

- `ProvinceRidge` / pass wall ends every 4 units on shared province borders (`WorldView.Territory.MountainBorder`)
- Procedural resource pads and yard boxes
- Imported fort/gate meshes the review describes as a different style (exact material instance **unverified** per asset)

`08-gameplay-frames` and `12-worst-defects-repeated-white-borders.png` show the repeated bright pieces. Spacing of 4 matches the loop `for (distance=2; distance<length; distance+=4)`.

The painted river polyline runs from `(8,48)` to `(58,22)`. Province `first-frontier` ends at z=40 and x=40. The river therefore crosses an authoritative border that is also a ridge line. That collision is **confirmed** in data, and the pictures show both systems at once.

## Fog

**Confirmed hard edge.**

`WorldView.Fog` builds a veil mask of one texel per explored cell (`cellSize` 4, width 64) with `FilterMode.Point`. Explored opacity is 0, undiscovered is 1. `KingdomVeil` clips on that cover. `RenderSettings.fog` is a separate linear distance haze (start 105, end 185) and is not the exploration grid.

`01-world-overview/01-normal-gameplay-with-HUD.png` is the normal fogged view. `02-scenic-fog-off-chrome-reduced.png` is diagnostic (veil and fog suppressed). It is not a HUD-off mode.

## Labels, resources, and the bridge

**Confirmed overlap.**

Labels are IMGUI in `WorldView.DrawLabels` from `WorldToScreenPoint`. They are not occluded by the bridge mesh. Harvest Fields and the mana spring sit on the river approach in `06-bridge-and-river.png` and `I-bridge-label-obstruction.png`. Moving the label requires a presentation offset or a server position change. Only the first is in scope for a prototype. The interaction point must remain the server coordinate.

## Sprite edges

**Probable.**

`TimberRoadCutout` discards alpha below 0.35, lighting off, mips intended for illustrated props. The review says silhouettes of citadel, mill, olive, and cypress survive, while meadow and road do not. Atlas-pad halos are a known Built-in cutout issue called out in `TimberRoadSprites`. A pixel-level edge audit of every prop was not repeated for this phase. Pair crops are in `04-individual-asset-pairs/`.

## Camera and composition

**Confirmed.**

`StrategyCamera` is orthographic. Pose offset is `(0, 42, -30)` scaled by zoom, so the view looks down along that diagonal. Default size 14 cannot contain citadel, bridge, and mill together. The review states that explicitly. The Valley image is a composed painting, not a 28-unit orthographic window. `reference-vs-closest-gameplay.png` is the bridge/mill leg, not a matched lens.

Absolute scenic anchors (client only):

| Anchor | Position |
|---|---|
| Bridge mid | `(33, 33)` from span `(28,36)–(38,30)`, yaw 0, scale 3.1 |
| River samples | `(8,48) (18,42) (28,36) (38,30) (48,26) (58,22)` |
| Citadel | City actor at server `homeX`/`homeZ` |
| Timber mill | Wood node actor at server node `x`/`z` |

Whether a given save’s home and wood node sit on that painted road depends on the save. The overnight review save did not reproduce the painting’s connected composition. That is **confirmed** by the review narrative and **unverified** as a universal spawn (other seeds can differ).

## Bridge geometry versus movement

**Confirmed mismatch. Crossing unverified.**

- Movement authority is server `x`/`z` on ground y=0 (`TimberRoadRiver` comment; `WorldView` lerp).
- No client code projects the army onto the bridge deck.
- Authoritative near-home corridors are the province-border gates, not `(33,33)`.
- Review clip frames `t0061s-army-movement.png` and `t0062s-defect-bridge-bypass.png`: the army reaches the far bank beside the spring/river overlap. Deck alignment was not established.

A prettier bridge mesh will not create a legal crossing unless the server polyline enters the deck footprint.

## Classification index

| Finding | Class |
|---|---|
| 1024² whole-map atlas and texel density | Confirmed |
| Bright meadow sampling path | Confirmed path; yellow-green share probable |
| Unreadable baked road | Confirmed |
| CityTerrace and ApronEarth | Confirmed |
| Large meadow rectangles | Probable |
| Overlapping water quads and dark joins | Confirmed picture; layer split unverified |
| Importer Repeat/mips vs Clamp/no mips | Confirmed discrepancy; causal share unverified |
| Repeated white border pieces | Confirmed |
| Hard exploration fog | Confirmed |
| Label and prop overlap on the bridge | Confirmed |
| Sprite cutoff quality | Probable |
| Orthographic camera cannot match the painting frame | Confirmed |
| Scenic coordinates ≠ pass corridors | Confirmed |
| Army on the deck | Unverified (failed in the published clip) |
