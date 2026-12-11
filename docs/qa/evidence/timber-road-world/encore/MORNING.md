# Timber Road Encore — Morning report

**Overnight closed:** `e8f6a670`  
**Encore published through 10–14:** `b8560e7b` (plus Sites.meta)  
**This closeout continues 15–18 on top of that SHA.**

## Launch (verified)

```text
set THRONES_SAVE_PATH=work\TimberRoad-QA\Saves\overnight-world.json
node server\index.mjs --local-playtest --local-port=18180

dist\TimberRoadWorld-Review\Game\ThronesOfMyth.exe ^
  --thrones-timber-road-world --thrones-client-only ^
  --thrones-server http://127.0.0.1:18180 ^
  -screen-fullscreen 0 -screen-width 1600 -screen-height 900
```

Desktop shortcut also refreshed by publish_task: `C:\Users\rober\Desktop\Thrones of Myth.lnk`

## What shipped (presentation-only)

| Pass | Status | Notes |
|------|--------|-------|
| 10 Inspect | PASS | Source hashes OK; factory path traced |
| 11 Four sites | PASS | Granary/Quarry/Mine/Spring + stock props |
| 12 Depletion | PASS | `scripts/check_timber_road_encore_sites.py` (15 rows) |
| 13 Ione trial | LOCAL / not roster | Reference plate only — **owner decision pending** |
| 14 Mounted gait | PASS | Diagonal horse limb pairing |
| 15 State transitions | ALREADY VERIFIED | ArmyPresentationState cues unchanged |
| 16 Occupied sites | PASS | Soft gather particles while working |
| 17 Stress | PARTIAL | Automated multi-zoom capture; avgMs≈6.94 |
| 18 Review page | PASS | `work/TimberRoad-QA/Encore/OPEN.html` |

## Owner decision required

**Ione (`12-Ione.png`)** is artistic direction for a reversible preview. It was **not** applied as a permanent commander roster replacement. Approve, reject, or request a limited preview build.

## Remaining issues

- Live equal-zoom before/after frames for each resource type should be re-shot after fog exploration near real nodes.
- Contact shadows under illustrated props can still read as dark bars at some zooms.
- Full skeletal stylized human roster still gated on new art (see overnight character audit).
- Android / device performance not claimed from desktop samples.

## Performance

| Sample | avgMs | Settings |
|--------|------:|----------|
| Overnight baseline | 6.937 | 1600×900 Ultra, GTX 1080 |
| Encore 11-sites | 6.937 | same |

## Evidence paths

- Tracked: `docs/qa/evidence/timber-road-world/encore/`
- Overnight: `docs/qa/evidence/timber-road-world/overnight/`
- Local kit (gitignored): `work/TimberRoad/Encore/`, `work/TimberRoad-QA/Encore/`

## Commits (Encore)

- `b8560e7b` — sites + depletion tests + gait + Ione reference evidence  
- _dc40e88c0146c8f1bc4cd61ca4a1aa4104f2fa59_

No production deploy. No Meshy credits.
