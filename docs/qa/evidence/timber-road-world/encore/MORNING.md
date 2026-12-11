# Timber Road Encore — Morning report

**Review page (open this):** `docs/qa/evidence/timber-road-world/encore/OPEN.html`  
**Morning evidence root:** `docs/qa/evidence/timber-road-world/encore/morning/`  
**Local kit mirror:** `work/TimberRoad-QA/Encore/morning/` (gitignored)

Ione is approved for **one reversible local Frontier Captain preview** only. Not a roster replace. No Meshy. No production deploy.

## Launch (verified)

```text
set THRONES_SAVE_PATH=work\TimberRoad-QA\Saves\phase2-dual.json
node server\index.mjs --local-playtest --local-port=18180

dist\TimberRoadWorld-Review\Game\ThronesOfMyth.exe ^
  --thrones-timber-road-world --thrones-client-only ^
  --thrones-server http://127.0.0.1:18180 ^
  -screen-fullscreen 0 -screen-width 1600 -screen-height 900
```

Morning capture flag: `--thrones-timber-road-morning-review`  
Ione materials (local): `--thrones-ione-preview` or editor `TimberRoadIoneReviewCapture.CaptureFromCommandLine`

## What this morning pack shows

| Item | Path | Status |
|------|------|--------|
| Silent HUD+fog playthrough | `morning/gameplay/clip/hud-fog-playthrough.mp4` | PASS |
| Two armies / gather / partial Recall / dock | `morning/gameplay/01…06-*.png` | PASS |
| Independent second-march path | `morning/gameplay/02-bridge-crossing.png` | PASS (painted bridge kit still veiled) |
| Ione vs current portrait / ¾ / gameplay zoom | `morning/ione/*-compare.png` | PASS |
| Idle→walk-proxy→turn→stop | `morning/ione/clip/idle-walk-turn-stop.mp4` | PASS (no Walk clip on controller) |
| Mesh vs new art | `morning/ione/MESH_VS_NEW_ART.md` | PASS |
| Fixture full/partial/empty sites | `morning/sites/fixture/*` | PASS |
| Live site equal zoom | `morning/sites/live/wood-live-stock.png` | PARTIAL (wood only) |
| Contact-shadow dark bars | soft radial discs; stock props shadow radius 0 | FIXED under stock props; mill/citadel plates may still show baked pads in art |
| Perf median/p95 (recording off) | `morning/perf/{before,after}.json` | PASS |

## Performance (recording disabled)

| Sample | median ms | p95 ms |
|--------|----------:|-------:|
| Before | 6.945 | 6.952 |
| After  | 6.937 | 6.937 |

- Hardware: NVIDIA GeForce GTX 1080 / 11th Gen Intel Core i5-11400 @ 2.60GHz  
- Resolution: 1600×900 · VSync: 1 · Quality: Ultra · 600 frames each  
- Details: `morning/perf/compare.md`

## Ione — achievable vs new art

**With existing Frontier Captain mesh/materials:** warm albedo tint, reduced metal sheen, teal cloth multiply when cloak/cape names exist, gold gear lean, shared Idle/Ready/Attack/Victory + yaw turns, paired stills.

**Needs new character art:** ponytail / white streak / laurel, graphic brows and chin sculpt, one-shoulder teal cape + brooch geometry, chiton/belt/boots silhouette, true Walk clip, expression sheet.

## Remaining gaps

1. **Painted bridge crossing** — fog veil still covers the Timber Road bridge kit on `phase2-dual`; second army path captured instead (`proof.notes`).
2. **Mounted movement** — this save’s reserves had no cavalry for PreferMountedFormation (`mountedSeen: false`).
3. **Live food / stone / gold / mana** — no explored remaining nodes; only LIVE wood. Fixture plates cover all four illustrated types.
4. **Baked dark pads** in some mill/citadel atlas plates can still read as bars even after contact-shadow fix — art pass if they remain objectionable.
5. Android / device perf not claimed from this desktop sample.

## Proof

`morning/proof.json` — twoMarches, gathered, partialRecall, docked, cargoSettled=160.

## Prior Encore / Overnight

- Encore passes 10–18 closed on earlier SHAs (sites, depletion tests, gait, Ione reference).
- Overnight: `docs/qa/evidence/timber-road-world/overnight/MORNING.md`
