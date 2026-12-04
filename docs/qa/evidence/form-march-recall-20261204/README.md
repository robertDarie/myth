# Form March → Send → Recall presentation — 2026-12-04

Landscape HUD polish for the target → Form March → commander/troops → Send → Recall route.

## Copy fix (reproduced report)

Before departure, kingdom `world.armies` can be empty while city reserves are selected for a new formation. The old Marches header used army-list length (“0 armies”) beside a 1,000-troop selection and looked contradictory.

Server fields now drive distinct labels via `MarchCopy`:

| Count | Source | Example |
|-------|--------|---------|
| Deployed marches | `me.activeMarches` / `me.marchSlots` | `0/2 marches deployed` |
| Troops selected | formation total (reserves chosen) | `1,000 troops selected` |
| Field troops on a march | `army.troops` | `900 troops` |

Both “0/2 marches deployed” and “1,000 troops selected” are true before Send.

## Flow verified (disposable guest)

`node scripts/form_march_recall_playtest.mjs` (in-memory World; Host 18080 untouched):

1. Form March / form-and-send with ready reserves  
2. Gather cargo  
3. Recall → state `Returning`  
4. One `Delivered` gathering report; wood credited once  
5. March dissolves (`activeMarches` 0, no owned army in snapshot)  
6. Next departure accepts form-and-send again  

See `api-lifecycle.json`.

## UI naming

- Dispatch tip: **Form March** (was New Troops)  
- Formation confirm: **SEND** (was MARCH)  
- Thumb: **RECALL** while gathering/cargo; **RETURNING** while en route home  
- Long player and commander names use `TextElision` / `FitRef`

## Native captures

- `01-formation.png` — Form March with subtitle **0/1 marches deployed · 900 troops selected**, SEND enabled  
- `02-after-delivery.png` — dissolve toast after cargo delivery; Form March available again  
- `native-capture.json` — `activeMarches: 0` after arrival  

Package: `dist/WindowsHost18080-FormMarch`  
Launcher: `docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Form March Recall.cmd`  
Opt-in: `--thrones-capture-form-march` against disposable `:18191` (Host 18080 untouched).
