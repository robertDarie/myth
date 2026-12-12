# ChatGPT Visual Review package

Lightweight evidence package derived from `work/TimberRoad-QA/IndependentVisualReview`.
Evidence preparation only — original evidence and game source were not modified.

Package root: `D:\GitHub\myth\work\TimberRoad-QA\ChatGPT-VisualReview`

## Folder layout

- `01-screenshots/` — native-resolution PNG representatives
- `02-asset-comparisons/` — contact sheets + crop manifest
- `03-reference/` — Valley reference vs in-game composition
- `04-rendering-defects/` — worst visible defects
- `05-technical-reports/` — REPORT, importer diff, technical notes
- `06-gameplay-video/` — compressed review video (kept outside ZIP archives)
- `archives/` — independent ZIP archives each verified < 20 MB

## Archives

| Archive | Size (MB) | Members |
|---|---:|---|
| `01-World-Overview-part1.zip` | 17.054 | 15 |
| `01-World-Overview-part2.zip` | 11.287 | 4 |
| `01b-Valley-Reference.zip` | 3.472 | 2 |
| `02-Asset-Comparisons.zip` | 3.386 | 6 |
| `02b-Asset-Pairs-Individual.zip` | 2.138 | 31 |
| `03-Rendering-Defects.zip` | 8.929 | 13 |
| `04-Technical-Reports.zip` | 0.016 | 8 |

### Archive paths

- `D:\GitHub\myth\work\TimberRoad-QA\ChatGPT-VisualReview\archives\01-World-Overview-part1.zip` — **17.054 MB** — OK (`testzip` clean) — 15 members
- `D:\GitHub\myth\work\TimberRoad-QA\ChatGPT-VisualReview\archives\01-World-Overview-part2.zip` — **11.287 MB** — OK (`testzip` clean) — 4 members
- `D:\GitHub\myth\work\TimberRoad-QA\ChatGPT-VisualReview\archives\01b-Valley-Reference.zip` — **3.472 MB** — OK (`testzip` clean) — 2 members
- `D:\GitHub\myth\work\TimberRoad-QA\ChatGPT-VisualReview\archives\02-Asset-Comparisons.zip` — **3.386 MB** — OK (`testzip` clean) — 6 members
- `D:\GitHub\myth\work\TimberRoad-QA\ChatGPT-VisualReview\archives\02b-Asset-Pairs-Individual.zip` — **2.138 MB** — OK (`testzip` clean) — 31 members
- `D:\GitHub\myth\work\TimberRoad-QA\ChatGPT-VisualReview\archives\03-Rendering-Defects.zip` — **8.929 MB** — OK (`testzip` clean) — 13 members
- `D:\GitHub\myth\work\TimberRoad-QA\ChatGPT-VisualReview\archives\04-Technical-Reports.zip` — **0.016 MB** — OK (`testzip` clean) — 8 members

## Gameplay video (not zipped)

- `D:\GitHub\myth\work\TimberRoad-QA\ChatGPT-VisualReview\06-gameplay-video\native-gameplay-review-1080p30.mp4` — **17.442 MB**

## Contact sheets

- `contact-sheet-01.png` — 1.078 MB — Citadel, Quarry, Mill, Lavender, Bridge, Spring, Crystals, Mine
- `contact-sheet-02.png` — 0.933 MB — Gold-stock, Ancient-olive, Grass-stones, Cypress, Gate, Bound-logs, River-deep, River-shallows
- `contact-sheet-03.png` — 0.76 MB — Meadow, Meadow-flowers, Road, Road-shoulder, Limestone-stock, Boards, Wet-boulders, Flower-ledge
- `contact-sheet-04.png` — 0.647 MB — Cattails, Forest, Painted-cliff, Umbrella-pine, Grove, Granary, Wheat-stock

## Verification

Each archive was opened with Python `zipfile.ZipFile.testzip()` after creation.
Original IndependentVisualReview files and `D:/…/native-gameplay.mp4` were not replaced.
