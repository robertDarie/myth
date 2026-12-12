# World V2 phase 1 evidence

Isolated valley prototype. The flag `--thrones-world-v2` is off unless the command line sets it. Server routes and the save schema are unchanged.

## Launch

Player (built, not committed): `dist/WorldV2-Valley/Game/ThronesOfMyth.exe`

Legacy world:

```text
ThronesOfMyth.exe --thrones-client-only --thrones-server http://127.0.0.1:18282 -screen-fullscreen 0 -screen-width 1600 -screen-height 900
```

World V2:

```text
ThronesOfMyth.exe --thrones-world-v2 --thrones-client-only --thrones-server http://127.0.0.1:18282 -screen-fullscreen 0 -screen-width 1600 -screen-height 900
```

F9 hides the HUD. `--thrones-world-v2-hud-off` starts with the HUD hidden. `--thrones-world-v2-ground 2048` bakes the comparison chart. The default chart is 4096.

The review server for these shots used an isolated copy of the Timber Road review save and `node server/index.mjs --local-playtest --local-port=18282`.

## Folders

| Folder | What it is |
| --- | --- |
| `01-reference` | The approved Valley painting, copied from the visual-review set. |
| `02-legacy-comparison` | Legacy world at the same home, and a side-by-side of the painting with the HUD-off prototype. |
| `03-terrain` | Meadow stills, 100% crop, 2048 stills, texel notes. |
| `04-road-and-river` | Road and river before and after the scout reveal, plus a 100% crop. |
| `05-bridge` | Deck, army on the deck, close view, exit, crossing verdict, sample coordinates. |
| `06-buildings` | Citadel and timber mill. |
| `07-vegetation` | Valley dressing and a 100% crop. |
| `08-normal-gameplay` | 1600×900 and 1920×1080 gameplay, fog, gather, return. |
| `09-hud-off` | Same valley with the HUD hidden. |
| `10-near-normal-far` | Ortho 6, 14, and 24 at 1600×900 and 1920×1080. |
| `11-gameplay-frames` | `valley-journey.mp4` at the measured 28.57 fps, plus six frames from that sequence. |
| `12-performance` | Frame times, memory, loading. |
| `13-remaining-defects` | What is still wrong, and the first-capture fog. |

The 1920×1080 gameplay still is taken after the troops return. The 1600×900 HUD-on still is the view before the scout.

Unity compile for this player: batch build `WorldV2ReviewBuild.BuildFromCommandLine` completed and wrote `dist/WorldV2-Valley/Game/ThronesOfMyth.exe`.
