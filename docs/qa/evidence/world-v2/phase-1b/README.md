# World V2 phase 1B evidence

Opt-in valley after the road winding fix. `--thrones-world-v2` stays off by default. Visual approval is still withheld.

The before frames are the phase 1A shots where the ochre route did not read. The after frames are this folder.

- `before/` phase 1A comparison
- `01-road/road-normals.txt` 336 triangles, 100% facing up. The previous index order on the same vertices faced up on 0%. `Cull Back` stayed on.
- `01-road/road-normals.png` diagnostic green means the normal points up. That material is not used in ordinary play.
- `01-road/road-only.png` and `road-only-solid.png` the ribbon alone
- `01-road/road-route.png` the ribbon at ortho 24
- `02-material-slots/import-matrix.json` 27 slots imported in Unity and deleted before the player build
- `02-material-slots/runtime-matrix.json` live temporary tiles plus an in-memory PNG roundtrip that is not assigned to the valley
- `02-material-slots/mask-*.png` terrain blend weights
- `08-normal-gameplay/G-normal-1920x1080-hud-on.png` normal gameplay after the troops returned
- `09-hud-off/explored-hud-off.png` the same valley without the HUD
- `05-bridge/crossing-verdict.txt` both deck ends, return, wood 49608 to 49694
- `10-near-normal-far/` ortho 6, 14, and 24
- `13-remaining-defects/REMAINING.md`

Material contract: `docs/world-v2/10-MATERIAL-INTEGRATION.md`.
