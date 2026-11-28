# World art continuous playthrough — Prompt 5 — 2026-11-28

## Scope

Close the world-view art queue: dissolve loop evidence, schema-28 idle-primary migration fix (no Form-march bypass), Windows build path, Meshy ledger, terrain/border stills + moving-camera footage, and published SHA.

## Meshy

Prompt 5 spent **0**. Remaining authorized **520**. Ledger: `docs/qa/evidence/world-art-pass-20261128/MESHY_LEDGER.md`.

## Dissolve loop (server authority)

`node scripts/world_art_playthrough_p5.mjs` → `docs/qa/evidence/world-art-pass-20261128/playthrough/dissolve-loop.json`

| Step | Result |
|------|--------|
| Form and deploy gather | March visible in field |
| Return | Returning march remains on snapshot until dock |
| Dock | Cargo credited once; commander cleared; homeFormations 0 |
| Form again | Fresh form-and-send deploys |

## Schema-28 idle primary

`migrateHomeFormations` dissolves **all** idle undeployed home formations (primary and secondary) into reserves so an old standing primary cannot march without Form march. In-field marches and cargo trips are preserved. Troops and commanders stay owned (reserves / ownedCommanders). Covered by `schema-28 idle primary and secondary dissolve…` in `server/core-corrections.test.mjs`. Numeric migration skips empty commander ids so `heroRecords['']` is never invented.

## Windows build

| Field | Value |
|-------|-------|
| Package folder | `dist/WorldArtPass20261128/` |
| Executable | `dist/WorldArtPass20261128/Game/ThronesOfMyth.exe` |
| Portable ZIP | `dist/Thrones-of-Myth-WorldArtPass20261128.zip` |
| Unity | 6000.3.0f1 batch `WindowsPlaytestBuilder.BuildFromCommandLine` |
| Native launch | `Start Thrones of Myth.cmd` (bundled server + client) |

## Frame times / stills / video

Native evidence under `docs/qa/evidence/world-art-pass-20261128/`:

| Folder | Contents |
|--------|----------|
| `playthrough/` | City still, world Form-march HUD, fog boundary, CopyFromScreen world PNG, 8s playthrough MP4, paired still, `dissolve-loop.json`, `perf-notes.txt` |
| `before/` | Baseline paired still + early route frame from the same camera path |
| `after/` | Post-look world stills + late route frame |
| `move/` | Moving-camera MP4 (`02-native-camera-route.mp4`) + mid-route frame |

Route notes: same WorldArtPass20261128 package, primary-display capture, WASD pan across home grass/stone/fog edge. Operator note: no hitch observed during form UI and pan on this route (`playthrough/perf-notes.txt`).

## Publication

| Field | Value |
|-------|-------|
| Published SHA | `1d68f44f9120a09eb3fb98f7c87f0f6f79b3210a` |
