# Independent visual review — ChatGPT evidence

Published copy of the lightweight ChatGPT visual-review package.
Source review: IndependentVisualReview of commit `f268927614152fc0b037764a9ce1ee02f5e6db2a` (12 December 2026).
This folder is evidence only. It does not change gameplay, repair visuals, or approve the scene.

**Verdict recorded by the independent review: NEEDS FIXES. Recommend withholding owner approval.**

The review player launched. These are visual acceptance blockers, not executable-start failures.

## Findings preserved (including failed and unverified checks)

- River joins and straight strip edges near the bridge at world `(33,33)`. Deep-water-off still retains bands.
- Large hard rectangles on grass and isolated resource floors. Cloud-off does not remove them. Exact renderer for the large meadow rectangles remains unverified.
- Repeated white stone / pass-wall pieces east of the mill and north of the bridge.
- Labels and resource art cover the bridge at `(33,33)`.
- **Physical bridge crossing, deck alignment, and parapet occlusion remain UNVERIFIED.** The army reaches the far bank through the Spring/river overlap and beside the bridge, not as a clean deck-aligned line.
- Recall succeeds by the delivery/reserve message; final physical home arrival is off-camera in this clip. An earlier return is in the recall-complete still.
- The failed external `continuous-gameplay.mkv` captured a stale window and is **excluded**.
- The commit's automated diagnostic clip is **excluded** from hands-on crossing proof.
- Diagnostic scenic captures hide the kingdom veil and disable fog. They are not normal-route proof. A generated toggle report that says “HUD + fog on” is incorrect for those captures.
- Several assets have no matched pair (ReedBank, Daisies, Oleander, OliveCypress fallback, TwinCascade, 3D province borders, forts). Absence of a reproduced problem is not a pass.
- Fresh-import caveat: `MythArtImporter` rewrites river textures to Repeat / mipmaps on / anisotropy 4, while committed river metadata says Clamp / mipmaps off / anisotropy 8. Causal contribution to the river joins is not isolated. See `importer-differences.diff`.
- Sprite comparisons match silhouette width approximately. They are not pixel-registered. Texture panels are equal-size patches, not proven identical UVs.
- There is no dedicated HUD-off capture. The scenic fog-off frame is the closest available view with exploration fog/veil suppressed; labels may still appear.
- Relative nearer/farther zoom checks are not proof of absolute zoom limits.

Full narrative: [REPORT.md](06-technical-reports/REPORT.md). Asset limits: [ASSET-COVERAGE.md](06-technical-reports/ASSET-COVERAGE.md).

Original report links such as `captures/` and `Evidence/native-gameplay.mp4` refer to the local IndependentVisualReview layout. Use this index for the published files. The optimized review video is [native-gameplay-review-1080p30.mp4](07-gameplay/native-gameplay-review-1080p30.mp4) (H.264, 1600×900, 30 fps, source was 5 fps with frames duplicated). The original 5 fps recording was not replaced.

## Capture classes

- **NORMAL** — hands-on gameplay with ordinary HUD and exploration fog. No render override.
- **DIAGNOSTIC** — isolated player with kingdom veil hidden and fog disabled. Not normal-route proof.

## 01 World overview

Native 1600×900 PNGs. No sharpening, upscaling, color correction, or beauty enhancement.

- [01-normal-gameplay-with-HUD.png](01-world-overview/01-normal-gameplay-with-HUD.png) — NORMAL — home/citadel gameplay with HUD and fog
- [02-scenic-fog-off-chrome-reduced.png](01-world-overview/02-scenic-fog-off-chrome-reduced.png) — DIAGNOSTIC — fog/veil off; closest available scenic view (not a dedicated HUD-off mode)
- [03-close-zoom.png](01-world-overview/03-close-zoom.png) — NORMAL — nearer relative zoom with HUD
- [04-far-zoom.png](01-world-overview/04-far-zoom.png) — NORMAL — farther relative zoom with HUD
- [05-citadel-and-surrounding-terrain.png](01-world-overview/05-citadel-and-surrounding-terrain.png) — NORMAL — citadel and surrounding terrain (same native frame as the home HUD shot)
- [06-bridge-and-river.png](01-world-overview/06-bridge-and-river.png) — NORMAL — bridge and river
- [07-timber-mill.png](01-world-overview/07-timber-mill.png) — NORMAL — timber mill / bridge-to-mill leg
- [08-forest-and-vegetation.png](01-world-overview/08-forest-and-vegetation.png) — NORMAL — forest and vegetation on the far bank
- [09-resource-nodes.png](01-world-overview/09-resource-nodes.png) — NORMAL — resource nodes on the mill route
- [10-roads-and-terrain-transitions.png](01-world-overview/10-roads-and-terrain-transitions.png) — NORMAL — roads and terrain transitions
- [11-worst-defects-river-joins.png](01-world-overview/11-worst-defects-river-joins.png) — NORMAL — worst river-join defects (same native frame as the mill arrival)
- [12-worst-defects-repeated-white-borders.png](01-world-overview/12-worst-defects-repeated-white-borders.png) — NORMAL — repeated white border pieces (same native frame as far zoom)
- [13-worst-defects-platforms-and-labels.png](01-world-overview/13-worst-defects-platforms-and-labels.png) — NORMAL — platforms and labels covering the bridge (same native frame as the bridge shot)

## 02 Valley reference

- [reference-vs-closest-gameplay.png](02-valley-reference/reference-vs-closest-gameplay.png)
- [reference-vs-first-view-existing.png](02-valley-reference/reference-vs-first-view-existing.png)
- [reference-vs-home-view.png](02-valley-reference/reference-vs-home-view.png)
- [reference-vs-route-existing.png](02-valley-reference/reference-vs-route-existing.png)
- [Valley-approved-reference.png](02-valley-reference/Valley-approved-reference.png)

The full citadel → bridge → mill route does not fit one normal-zoom frame. Closest composition is the bridge/mill leg.

## 03 Asset comparison contact sheets

All 31 pairs, split so labels stay readable. Detail strips are 100% pixel crops.

- [contact-sheet-01.png](03-asset-comparisons/contact-sheet-01.png)
- [contact-sheet-02.png](03-asset-comparisons/contact-sheet-02.png)
- [contact-sheet-03.png](03-asset-comparisons/contact-sheet-03.png)
- [contact-sheet-04.png](03-asset-comparisons/contact-sheet-04.png)
- [crop-manifest.json](03-asset-comparisons/crop-manifest.json) — exact source and player crop boxes

## 04 Individual asset pairs

Original art beside the in-game crop. Ground is retained. No scene retouching.

- [Ancient-olive.png](04-individual-asset-pairs/Ancient-olive.png) — NORMAL
- [Boards.png](04-individual-asset-pairs/Boards.png) — NORMAL
- [Bound-logs.png](04-individual-asset-pairs/Bound-logs.png) — NORMAL
- [Bridge.png](04-individual-asset-pairs/Bridge.png) — NORMAL
- [Cattails.png](04-individual-asset-pairs/Cattails.png) — DIAGNOSTIC: fog/veil off; HUD overlaps
- [Citadel.png](04-individual-asset-pairs/Citadel.png) — NORMAL
- [Crystals.png](04-individual-asset-pairs/Crystals.png) — NORMAL
- [Cypress.png](04-individual-asset-pairs/Cypress.png) — NORMAL
- [Flower-ledge.png](04-individual-asset-pairs/Flower-ledge.png) — DIAGNOSTIC: fog/veil off
- [Forest.png](04-individual-asset-pairs/Forest.png) — DIAGNOSTIC: fog/veil off; also seen on far bank in normal capture 08
- [Gate.png](04-individual-asset-pairs/Gate.png) — NORMAL
- [Gold-stock.png](04-individual-asset-pairs/Gold-stock.png) — NORMAL
- [Granary.png](04-individual-asset-pairs/Granary.png) — DIAGNOSTIC: fog/veil off; also partly visible at normal route left edge
- [Grass-stones.png](04-individual-asset-pairs/Grass-stones.png) — NORMAL
- [Grove.png](04-individual-asset-pairs/Grove.png) — DIAGNOSTIC: fog/veil off; not verified on normal route
- [Lavender.png](04-individual-asset-pairs/Lavender.png) — NORMAL
- [Limestone-stock.png](04-individual-asset-pairs/Limestone-stock.png) — NORMAL
- [Meadow-flowers.png](04-individual-asset-pairs/Meadow-flowers.png) — NORMAL
- [Meadow.png](04-individual-asset-pairs/Meadow.png) — NORMAL
- [Mill.png](04-individual-asset-pairs/Mill.png) — NORMAL
- [Mine.png](04-individual-asset-pairs/Mine.png) — NORMAL
- [Painted-cliff.png](04-individual-asset-pairs/Painted-cliff.png) — DIAGNOSTIC: fog/veil off; not verified on normal route
- [Quarry.png](04-individual-asset-pairs/Quarry.png) — NORMAL
- [River-deep.png](04-individual-asset-pairs/River-deep.png) — NORMAL
- [River-shallows.png](04-individual-asset-pairs/River-shallows.png) — NORMAL
- [Road-shoulder.png](04-individual-asset-pairs/Road-shoulder.png) — NORMAL
- [Road.png](04-individual-asset-pairs/Road.png) — NORMAL
- [Spring.png](04-individual-asset-pairs/Spring.png) — NORMAL
- [Umbrella-pine.png](04-individual-asset-pairs/Umbrella-pine.png) — DIAGNOSTIC: fog/veil off; not verified on normal route
- [Wet-boulders.png](04-individual-asset-pairs/Wet-boulders.png) — DIAGNOSTIC: fog/veil off
- [Wheat-stock.png](04-individual-asset-pairs/Wheat-stock.png) — DIAGNOSTIC: fog/veil off

## 05 Rendering defects

- [A-river-joins-mill-arrival.png](05-rendering-defects/A-river-joins-mill-arrival.png) — NORMAL — river joins at mill arrival
- [B-river-deep-pair.png](05-rendering-defects/B-river-deep-pair.png) — NORMAL — deep-water source/player pair
- [C-river-shallows-pair.png](05-rendering-defects/C-river-shallows-pair.png) — NORMAL — shallows source/player pair
- [D-rectangular-meadow-patches-home.png](05-rendering-defects/D-rectangular-meadow-patches-home.png) — NORMAL — rectangular meadow patches at home
- [E-mill-platforms.png](05-rendering-defects/E-mill-platforms.png) — NORMAL — mill platforms
- [F-quarry-platform.png](05-rendering-defects/F-quarry-platform.png) — NORMAL — quarry platform
- [G-repeated-white-borders-far.png](05-rendering-defects/G-repeated-white-borders-far.png) — NORMAL — repeated white borders at far zoom
- [H-far-bank-white-pieces.png](05-rendering-defects/H-far-bank-white-pieces.png) — NORMAL — white pieces on the far bank
- [I-bridge-label-obstruction.png](05-rendering-defects/I-bridge-label-obstruction.png) — NORMAL — labels covering the bridge
- [J-bridge-pair.png](05-rendering-defects/J-bridge-pair.png) — NORMAL — bridge source/player pair
- [K-deep-water-toggle-off.png](05-rendering-defects/K-deep-water-toggle-off.png) — DIAGNOSTIC — deep water toggled off; bands remain
- [L-crossing-motion-frames.jpg](05-rendering-defects/L-crossing-motion-frames.jpg) — NORMAL — crossing-attempt frame sequence; deck crossing not established

## 06 Technical reports

- [REPORT.md](06-technical-reports/REPORT.md)
- [TECHNICAL-NOTES.md](06-technical-reports/TECHNICAL-NOTES.md)
- [ASSET-COVERAGE.md](06-technical-reports/ASSET-COVERAGE.md)
- [importer-differences.diff](06-technical-reports/importer-differences.diff)
- [PACKAGE-MANIFEST.md](06-technical-reports/PACKAGE-MANIFEST.md)
- [build.provenance.json](06-technical-reports/build.provenance.json)
- [archive-verification.json](06-technical-reports/archive-verification.json)

## 07 Gameplay video

- [native-gameplay-review-1080p30.mp4](07-gameplay/native-gameplay-review-1080p30.mp4) — H.264 review copy, 1600×900, 30 fps, about 17.4 MB. Source clip was 1600×900 at 5 fps, 901 frames, 180.2 s.

Approximate timings from the independent report: departure 37–40 s; bridge approach 48 s; opposite-bank move 60.4–62 s; mill about 86 s; Recall 96 s; delivery message about 103 s.

## 08 Gameplay frames

Decoded from the review MP4. Every fifth second, plus labeled moments. Timestamps are in the filenames. These are video frames, not the native still captures above.

### Five-second intervals

- [t0000s.png](08-gameplay-frames/t0000s.png)
- [t0005s.png](08-gameplay-frames/t0005s.png)
- [t0010s.png](08-gameplay-frames/t0010s.png)
- [t0015s.png](08-gameplay-frames/t0015s.png)
- [t0020s.png](08-gameplay-frames/t0020s.png)
- [t0025s.png](08-gameplay-frames/t0025s.png)
- [t0030s.png](08-gameplay-frames/t0030s.png)
- [t0035s.png](08-gameplay-frames/t0035s.png)
- [t0040s.png](08-gameplay-frames/t0040s.png)
- [t0045s.png](08-gameplay-frames/t0045s.png)
- [t0050s.png](08-gameplay-frames/t0050s.png)
- [t0055s.png](08-gameplay-frames/t0055s.png)
- [t0060s.png](08-gameplay-frames/t0060s.png)
- [t0065s.png](08-gameplay-frames/t0065s.png)
- [t0070s.png](08-gameplay-frames/t0070s.png)
- [t0075s.png](08-gameplay-frames/t0075s.png)
- [t0080s.png](08-gameplay-frames/t0080s.png)
- [t0085s.png](08-gameplay-frames/t0085s.png)
- [t0090s.png](08-gameplay-frames/t0090s.png)
- [t0095s.png](08-gameplay-frames/t0095s.png)
- [t0100s.png](08-gameplay-frames/t0100s.png)
- [t0105s.png](08-gameplay-frames/t0105s.png)
- [t0110s.png](08-gameplay-frames/t0110s.png)
- [t0115s.png](08-gameplay-frames/t0115s.png)
- [t0120s.png](08-gameplay-frames/t0120s.png)
- [t0125s.png](08-gameplay-frames/t0125s.png)
- [t0130s.png](08-gameplay-frames/t0130s.png)
- [t0135s.png](08-gameplay-frames/t0135s.png)
- [t0140s.png](08-gameplay-frames/t0140s.png)
- [t0145s.png](08-gameplay-frames/t0145s.png)
- [t0150s.png](08-gameplay-frames/t0150s.png)
- [t0155s.png](08-gameplay-frames/t0155s.png)
- [t0160s.png](08-gameplay-frames/t0160s.png)
- [t0165s.png](08-gameplay-frames/t0165s.png)
- [t0170s.png](08-gameplay-frames/t0170s.png)
- [t0175s.png](08-gameplay-frames/t0175s.png)
- [t0180s.png](08-gameplay-frames/t0180s.png)

### Labeled moments

- [t0020s-camera-movement.png](08-gameplay-frames/t0020s-camera-movement.png) — NORMAL — camera / travel movement
- [t0038s-city-gate.png](08-gameplay-frames/t0038s-city-gate.png) — NORMAL — departure past the city gate (about 37–40 s)
- [t0048s-bridge-approach.png](08-gameplay-frames/t0048s-bridge-approach.png) — NORMAL — bridge approach (about 48 s)
- [t0049s-defect-river-and-labels.png](08-gameplay-frames/t0049s-defect-river-and-labels.png) — NORMAL — river joins and labels at the bridge
- [t0052s-river-rendering.png](08-gameplay-frames/t0052s-river-rendering.png) — NORMAL — river surface while approaching the crossing
- [t0061s-army-movement.png](08-gameplay-frames/t0061s-army-movement.png) — NORMAL — army movement at the opposite-bank attempt (about 60–62 s)
- [t0062s-defect-bridge-bypass.png](08-gameplay-frames/t0062s-defect-bridge-bypass.png) — NORMAL — crossing does not establish a deck-aligned line
- [t0086s-timber-mill.png](08-gameplay-frames/t0086s-timber-mill.png) — NORMAL — timber mill arrival (about 86 s)
- [t0096s-recall.png](08-gameplay-frames/t0096s-recall.png) — NORMAL — Recall (about 96 s)
- [t0103s-recall-message.png](08-gameplay-frames/t0103s-recall-message.png) — NORMAL — delivery / reserves message (about 103 s); physical home arrival stays off-camera

## What this publication does not contain

ZIP archives, Unity Library caches, player executables, kingdom saves, credentials, and the excluded stale `continuous-gameplay.mkv` are not in this folder.

