# Technical configuration notes (ChatGPT visual review)

Evidence-only summary drawn from IndependentVisualReview (`REPORT.md`, `importer-differences.diff`) and the reviewed commit sources. No game source was modified for this package.

## Capture / player context

- Reviewed commit: `f268927614152fc0b037764a9ce1ee02f5e6db2a`
- Unity Editor: **6000.3.0f1** (`d1870ce95baf`)
- Build: StandaloneWindows64 via `ThronesOfMyth.Editor.TimberRoadReviewBuild.BuildFromCommandLine`
- Capture resolution: **1600×900** PNG screenshots; continuous native clip **1600×900**, **5 fps**, **901 frames**, **180.2 s**
- GPU at capture: NVIDIA GeForce GTX 1080, Direct3D 12 feature level 12.1
- Fresh player `Assembly-CSharp.dll` SHA-256: `4B275D8D19C3CEF9911291CE21E5E812C26A9B333B4202E1A1A80E0AFBCFB7D0`

## Camera configuration

From `StrategyCamera.cs` (reviewed commit behavior):

| Setting | Value |
|---|---|
| Projection | Orthographic |
| Default orthographic size | 14 |
| Minimum zoom | `min(3, MaximumZoom)` |
| Near / far clip | 0.1 / ≥512 (far expands with zoom) |
| Pose offset | `(0, 42, -30)` scaled by `orthographicSize/14` |
| Clear | Solid color `(0.16, 0.23, 0.26)` |

Relative zoom checks used mouse-wheel nearer/farther captures; not proof of absolute zoom limits.

## Shader configuration

- Illustrated Timber Road props: **`ThronesOfMyth/TimberRoadCutout`**
  - AlphaTest queue, Cull Off, ZWrite On, Lighting Off
  - Alpha cutoff default **0.35**
- River / soft water / grade / ambient overlays: **`Sprites/Default`**
- River geometry: flat Quads with overlapped spans (`length + 0.95`); material “Timber Road water”
- Bridge: illustrated sprite; yaw 0

## Texture import settings (`MythArtImporter.OnPreprocessTexture`)

Default for `Resources/Art/` (non-candidate): max 2048, **Uncompressed**, NPOT None, typical Bilinear/Clamp, mipmaps off unless allowlisted.

Timber Road Terrain / River override: wrap **Repeat**, mipmaps **On**, anisotropy **4**, alphaIsTransparency false.

Other Timber Road illustrated cutouts: Clamp, mipmaps **On** + preserve coverage, anisotropy **4**, alphaIsTransparency true.

### Fresh-import discrepancy (critical)

Committed river `.meta` (example `River/DeepCurrent.png.meta`) still records **Clamp**, **mipmaps off**, **anisotropy 8**. Clean Library import runs `MythArtImporter` and rewrites to Repeat / mips on / aniso 4. Thirteen texture `.meta` files changed in the isolated fresh build. See `importer-differences.diff`.

**Acceptance criterion:** import from an empty Library and rebuild; verify intended importer settings persist and river seams/near-far quality pass. Causal contribution to observed river joins is **not isolated**.

## Filtering, compression, mipmapping

- Art path compression: uncompressed at import
- Filter: Bilinear for illustrated sprites; Trilinear for allowlisted world material maps
- Runtime Timber Road painted ground atlas: Bilinear, anisotropy 8

## Lighting / fog / render presentation

- Strategy camera solid clear color; cutout shader `Lighting Off`
- Normal captures: ordinary HUD + exploration fog/veil
- Diagnostic scenic set: kingdom veil hidden, `RenderSettings.fog` disabled (not normal-route proof)

## Render scale / anti-aliasing

- Hands-on captures are full-window **1600×900** screenshots
- Continuous native clip: 1600×900 @ 5 fps (recording overhead — not a performance benchmark)
- Exact QualitySettings anti-aliasing for the reviewed session was **not separately logged**

## Sprite / texture pixel dimensions (Timber Road Resources)

| Asset | Pixels |
|---|---|
| `Atmosphere/DustMask.png` | 627×627 |
| `Atmosphere/GlintMask.png` | 627×627 |
| `Atmosphere/MistMask.png` | 627×627 |
| `Atmosphere/SplashMask.png` | 627×627 |
| `Banks/Cattails.png` | 507×470 |
| `Banks/FlowerLedge.png` | 586×365 |
| `Banks/ReedBank.png` | 590×313 |
| `Banks/WetBoulders.png` | 533×285 |
| `Cascade/TwinCascade.png` | 1752×650 |
| `Grades/CanopyShade.png` | 627×627 |
| `Grades/CloudShade.png` | 627×627 |
| `Grades/GateGravel.png` | 627×627 |
| `Grades/MillChips.png` | 627×627 |
| `Haul/Boards.png` | 568×382 |
| `Haul/BoundLogs.png` | 528×424 |
| `Haul/CartFront.png` | 617×544 |
| `Haul/CartRear.png` | 577×489 |
| `March/CourierFront.png` | 380×605 |
| `March/CourierRear.png` | 328×607 |
| `March/HorseFront.png` | 474×607 |
| `March/HorseRear.png` | 410×640 |
| `River/DeepCurrent.png` | 627×627 |
| `River/FoamMask.png` | 627×627 |
| `River/PebbleShallows.png` | 627×627 |
| `River/RippleMask.png` | 627×627 |
| `Sites/Crystals.png` | 635×635 |
| `Sites/Gold.png` | 635×635 |
| `Sites/Granary.png` | 635×630 |
| `Sites/Limestone.png` | 633×629 |
| `Sites/Mine.png` | 635×635 |
| `Sites/Quarry.png` | 619×622 |
| `Sites/Spring.png` | 635×635 |
| `Sites/Wheat.png` | 635×622 |
| `Sprites/AtlasSource.png` | 1536×1024 |
| `Sprites/GreekCitadel.png` | 556×556 |
| `Sprites/LimestoneCliff.png` | 576×556 |
| `Sprites/MediterraneanForest.png` | 556×556 |
| `Sprites/OliveCypress.png` | 556×556 |
| `Sprites/StoneBridge.png` | 556×433 |
| `Sprites/TimberMill.png` | 576×508 |
| `Terrain/AtlasSource02.png` | 1254×1254 |
| `Terrain/GoldenDirtRoad.png` | 623×623 |
| `Terrain/RockyRoadside.png` | 623×623 |
| `Terrain/SunlitMeadow.png` | 623×623 |
| `Terrain/WildflowerMeadow.png` | 623×623 |
| `Trees/AncientOlive.png` | 629×583 |
| `Trees/Cypress.png` | 228×621 |
| `Trees/Grove.png` | 521×599 |
| `Trees/UmbrellaPine.png` | 626×567 |
| `Understory/Daisies.png` | 585×288 |
| `Understory/GrassStones.png` | 578×341 |
| `Understory/Lavender.png` | 579×416 |
| `Understory/Oleander.png` | 579×418 |

## Package notes

- This ChatGPT package copies evidence; it does not replace IndependentVisualReview
- Original `native-gameplay.mp4` on D: is preserved
- Commander / NPC / animation work remains out of scope
