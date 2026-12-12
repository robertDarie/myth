# Visual acceptance

Owner approval requires gameplay captures from a build they can launch. This audit does not grant it. The independent review remains **NEEDS FIXES**, including the unverified bridge crossing.

## Prototype before reconstruction

Build the valley slice in [05-PLAYABLE-VALLEY-DESIGN.md](05-PLAYABLE-VALLEY-DESIGN.md) behind `--thrones-world-v2` before replacing `WorldView`. The prototype is accepted or rejected as a **feasibility** test. Rejection leaves the current world in place.

Feasibility questions:

1. At orthographic size 14, is meadow detail about one texel per screen pixel, measured by sampling the ground texture in the capture?
2. Does the road stay visible from the gate to the bridge at that zoom?
3. Does the river read as one surface, with no dark crossbar at the old join spacing?
4. Does the deck test report the army inside the deck rectangle, or a documented route miss?
5. Do citadel and mill sprites still read at size 6 and size 14?

If (1) or (4) fails, do not expand the renderer.

## Comparison set

For every milestone, capture both cameras only as labeled files. The gameplay camera is the one that counts.

| Id | View | HUD | Fog | Zoom | Resolution |
|---|---|---|---|---|---|
| G-near | Gameplay | on | normal exploration | size 6 | 1600×900 and 1920×1080 |
| G-normal | Gameplay | on | normal | size 14 | both |
| G-far | Gameplay | on | normal | size 24 | both |
| G-hudless | Gameplay | off | normal | size 14 | 1600×900 |
| G-clear | Gameplay | on | explored cells only, no extra veil hack | size 14 | 1600×900 |
| P-frame | Painting camera, labeled non-gameplay | off | off | n/a | match Valley aspect if possible |
| Ref | `Valley-approved-reference.png` | | | | native file, not recolored |

Also record a 30-second gameplay clip: leave the gate, cross or fail the deck, reach the mill, recall.

## Checks

| Check | Pass |
|---|---|
| Reference versus gameplay | Differences are listed. No claim that the orthographic view is the painting. |
| Ground clarity | Close-up crop at 100% shows authored texels, not an 8-pixel smear. |
| Road | A reviewer can trace dirt from gate to bridge without the debug line. |
| River | No straight transparent end and no periodic dark band in the normal shot. |
| Props | No `CityTerrace` or `ApronEarth` rectangle in the frame. |
| Light | One sun direction across meadow, water, and stone. Shadows contact the ground. |
| Fog | Unexplored cells opaque. Explored cells do not hide the road the player already walked. Edges may be soft. Hidden armies stay hidden. |
| Bridge | Log line: enter deck, travel, exit deck. Clip shows troops between parapets. A miss is a **failed** check, not a crop. |
| Gather and return | Server report of delivery, and the army visible at home at the end. The previous review’s home arrival was off-camera. That does not count. |
| Frame time | Median and p95 ms at 1600×900, vsync stated, GPU named. Not a pass/fail number in this phase. |
| Memory | Texture memory of the valley chunks, stated in MB. |
| Clean import | Delete `Library`, import, play the flag. River and ground `.meta` match the importer. Screenshot the same gate. |

HUD off is required here because the last review had no real HUD-off still.

## File layout for captures

`docs/qa/evidence/world-v2/feasibility-01/` when the prototype exists. Do not overwrite `independent-visual-review/`.

Name files `G-normal-1600x900-hud-on.png` so the matrix is obvious.

## What still fails closed

- Stale window recordings (the excluded `continuous-gameplay.mkv` case).
- Diagnostic fog-off shots presented as normal gameplay.
- A bridge clip that does not include the deck log.
- Beauty grades, sharpening, or upscales in the evidence PNGs.
