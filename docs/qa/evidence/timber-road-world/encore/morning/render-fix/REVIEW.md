# Timber Road map repair — ready for owner visual review

**Priority:** map repair (commander/NPC work waits on your approval)  
**Commit base when captured:** `524de83` + uncommitted repair sources in this pack  
**Player:** `dist/TimberRoadWorld-Review/Game/ThronesOfMyth.exe`  
**Assembly-CSharp rebuilt:** 2026-12-11 (see `BUILD.txt` / `LAUNCH.txt`)  
**Flags:** `--thrones-timber-road-world --thrones-timber-road-render-diag`  
**Save:** `work/TimberRoad-QA/Saves/overnight-world.json` · server `http://127.0.0.1:18180`  
**Profile:** TimberOvernight · HUD on

## How to open

1. Side-by-side river/bridge: [`COMPARE-bridge-before-after.png`](COMPARE-bridge-before-after.png)
2. After stills (painted kit unveiled for inspectability): [`after/`](after/)
3. Before stills (broken overnight capture): [`before/`](before/)
4. Layer toggles: [`toggles/`](toggles/) + [`TOGGLE_REPORT.md`](TOGGLE_REPORT.md)
5. Gameplay clip (fog restored): [`clip/gate-bridge-mill-recall.mp4`](clip/gate-bridge-mill-recall.mp4)
6. Proof: [`GAMEPLAY.md`](GAMEPLAY.md)

Scenic stills hide the unexplored kingdom veil (same as overnight scenic captures) so the absolute painted kit (~10–60) is visible. The gameplay clip restores normal fog.

## Confirmed causes

| Defect | Cause | Fix |
|--------|--------|-----|
| Bridge as vertical pillar stacks | `PlaceBridgeOnRiver` applied river `Atan2` yaw (~121°) − 25° ≈ **96° extra yaw** on top of camera-facing billboard. StoneBridge art is already isometric for the strategy camera. | Extra yaw **0°**; slightly taller plate (3.1). |
| Solid white river strip + segment joins | Deep/shallow/ripple used **Cube** primitives; side faces + seams read as white; glossy Standard materials. | Flat **Quads**, overlapped spans, Sprites/Default, lower gloss; isolate roots for toggles. |
| Gray meadow rectangle | Ambient cloud was a solid Standard fade quad; grade cloud atlas pads were **opaque white** and `ReadableCopy` used **RGB24** (alpha discarded). | Soft radial disc; luminance→alpha; **RGBA32** readable copies. |
| Orange squares under mill/gate | MillChips / GateGravel atlases drawn as opaque quads. | Radial alpha + very low tint alpha; smaller plates. |
| Journey crowding | Decorative cliffs/trees lined the haul corridor. | `JourneyCorridor` skips décor on citadel→bridge→yard path. |

## Pixel check (center band)

| Shot | White % | Notes |
|------|--------:|-------|
| before/03-bridge-river | ~13–16% | Broken white strip |
| after/03-bridge-river | ~2% | Strip largely gone |

## Gameplay proof (fog on)

- Marched toward bridge (33,33); army within ~9 of mid
- Redirected to mill apron; off-road move; Recall
- See `GAMEPLAY.md` and the mp4

## Remaining gaps (owner call)

1. Painted kit uses **absolute** world coords; city home on this save is ~(22, 3.5). Fog still veils the kit until explored — scenic stills unveil for review only.
2. Soft mill-chip / gravel hints may still read warm on close zoom; can disable entirely if you prefer bare meadow.
3. City / gate labels and Eastern Divine Gate crowding are unchanged presentation debt.
4. Commander / NPC work **not started** — waiting on your map approval.

## Not claimed

Native device QA, RoK numerical parity, Meshy spend (0), production deploy.
