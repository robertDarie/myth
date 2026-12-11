# Timber Road Overnight — Morning report

**Final overnight HEAD (after 02-06):** `85900820`  
**Pass 01 HEAD:** `5e8ce574`  
**Character addendum:** CHARACTER_AND_ANIMATION_AUDIT.md (tracked under docs/qa/evidence/timber-road-world/overnight/)  
**Encore:** queued next at work/TimberRoad/Encore/RUN.md

## Launch

```text
set THRONES_SAVE_PATH=work\TimberRoad-QA\Saves\overnight-world.json
node server\index.mjs --local-playtest --local-port=18180

dist\TimberRoadWorld-Review\Game\ThronesOfMyth.exe --thrones-timber-road-world --thrones-client-only --thrones-server http://127.0.0.1:18180 -screen-fullscreen 0 -screen-width 1600 -screen-height 900
```

**Build:** `dist/TimberRoadWorld-Review/Game/ThronesOfMyth.exe`  
No production deploy. No Meshy credits.

## Pass ledger

| Pass | Status | Commit / notes |
|------|--------|----------------|
| 01 Baseline + terrain | PASS | `5e8ce574` cutout shader, citadel, road UVs |
| 02 River flow | PASS | `85900820` TimberRoadRiver |
| 03 Cascade / banks | PASS | mist/splash FX |
| 04 Trees / meadow | PASS | DressScenery |
| 05 Grades / lighting | PASS | TimberRoadGrades |
| 06 Timber cargo props | PARTIAL | yard boards/logs; server cargo unchanged |
| 07 March motion | PASS | dust skipped on water |
| 08 Quality / perf | pending | |
| 09 Playthrough | pending | |
| Character/anim audit | PASS (doc) | tracked evidence copy |

## Performance baseline

| Metric | Pass 01 | Pass 02 |
|--------|---------|---------|
| avgMs | 6.937 | 6.937 |
| Resolution | 1600×900 Ultra | same |
| Device | GTX 1080 | same |

## Remaining defects

- Scenic valley kit localized; overnight capture hides fog veil for valley shots only.
- Contact shadows under props can read as dark bars.
- Full skeletal stylized roster deferred (see character audit).
- Courier/Horse Atlas 11 = wardrobe reference only.

## Commits

- `5e8ce574` Pass 01
- `85900820` Passes 02–06
