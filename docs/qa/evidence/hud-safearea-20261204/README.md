# HUD safe-area / landscape cutout evidence — 2026-12-04

Continuation of the painted HUD icons build. City and kingdom were exercised at landscape **16:9 (1280×720)** and **20:9 (1600×720)** with a simulated left camera cutout (`--thrones-cutout=left:88` / `left:96`).

## Device / simulator

| Folder | Label |
|--------|--------|
| `16x9/` | Windows landscape simulator 16:9 1280×720 cutout-left-88 |
| `20x9/` | Windows landscape simulator 20:9 1600×720 cutout-left-96 |
| `clips/*-native-frames/` | Opt-in `--thrones-record` + F11 native backbuffer capture (~5 fps) |

Each folder has `DEVICE.txt` with the same identity string.

## Sequence

Tap resource → close card → drag across another resource → pinch zoom (desktop stand-in: Alt+vertical drag, same path as real multitouch pinch) → tap a moving Forsaken.

Drag and pinch must finish without opening a card or issuing an order. Search, City/Kingdom, and the selected target’s GATHER/ATTACK sit in the bottom thumb zone clear of the cutout.

## Launcher

`docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd`  
→ `dist/WindowsHost18080-HudSafeArea` (also `Play Thrones of Myth - Landscape 16x9 Cutout.cmd` / `…20x9…`)

Host: existing `:18080` playtest SQLite (not wiped).
