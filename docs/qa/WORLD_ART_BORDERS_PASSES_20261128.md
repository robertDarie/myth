# World art borders / pits / passes — Prompt 2 — 2026-11-28

## Scope

Presentation-only extension of the Prompt 1 terrain look across rocky province borders, cosmetic pits, pass gates, and corridor seals. Modular wall-end and sealed-plug pieces. No Meshy spend. No server mechanics or numbers. Limestone Meshy rocks stay off (`UseMeshyLimestoneRocks=false`) so Sculpt / ProvinceRidge remain the rock baseline.

## Meshy

Opening live balance after Prompt 1: **520**. Prompt 2 spent **0**. Remaining authorized **520**. Ledger: `docs/qa/evidence/world-art-pass-20261128/MESHY_LEDGER.md`.

## Live placement (gameplay role unchanged)

| Element | Live role | Presentation change |
|---------|-----------|---------------------|
| Province borders | Client topology from server zone graph; gaps at corridors | Ridge planted on `TerrainHeight`; modular `PassWallEnd` at corridor mouths |
| Passes / gates | Authoritative sites; locked / militaryAccess / contested | Variant `gate-sealed` / `gate-open` / `gate-contested` rebuilds mesh (portcullis vs clear arch + wall stubs) |
| Corridor lines | Topology overlay | Sealed lanes thicker; locked midpoints get cosmetic `PassSeal` |
| Pits | Cosmetic only; movement stays y=0 | Deeper Perlin pockets, darker basin paint, rim BorderRock |
| Limestone Meshy | Staged, default off | Kept off; 1.82× rock-tri cost documented in ledger / OakScenery compare |

## Code

- `WorldView.cs` — gate variant encodes sealed / open / contested
- `WorldArtFactory.cs` — sealed portcullis vs open arch; modular wall-end stubs on gate
- `WorldArtFactory.Showcase.cs` — `PassWallEnd`, `PassSeal`
- `WorldView.Territory.cs` — slope-planted ridges, wall ends, sealed corridor width + plugs
- `WorldView.Relief.cs` — deeper pit pockets; rim rocks on deep basins
- `WorldView.Environment.cs` — basin-floor darkening from `TerrainHeight`

## Quality gates

| Gate | Result |
|------|--------|
| Sealed vs open readable | Distinct gate mesh + thicker sealed corridor + PassSeal plug |
| Pit depth / rim | Deeper pockets + dark paint + rim BorderRock |
| Slope-matched rock bases | ProvinceRidge and BorderRock use `TerrainHeight` |
| Modular ends / gate connections | `PassWallEnd` + gate wall stubs |
| Limestone perf | Flag remains false; Sculpt baseline retained |
| Route authority | Unchanged; presentation only |

## Evidence

Stills and moving-camera capture remain on the continuous Windows playthrough (Prompt 5) with the same seed/camera route as Prompt 1. Perf note: Limestone stays disabled so rock tris match the Prompt 1 Sculpt baseline.

## Follow-on

Prompt 3 landmarks / Forsaken polish. Prompt 4 fog tiers. Prompt 5 continuous playthrough deliverables.
