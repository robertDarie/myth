# World-map HUD redesign — native Windows, 2026-11-28

Presentation / layout redesign on `0b9d8e5e5b070697f8cd478b8a8c2b8dc0c80cf5`
sources. No new objective, reward, fog permission, route rule, schema, migration,
or numerical balance change. Server remains the sole progress and reward
authority. Published first-march recovery and homecoming guidance stay intact.

## Problem

The world HUD crowded the map: a second Sites column covered the march roster,
Forsaken copy clipped against the minimap, and First Steps competed with tall
resource tiles and multi-line guidance.

## Repair

- Compact Myth-styled resource strip (`HudHeight=68`) keeps seven currencies.
- First Steps presents one clear primary action (Go / Claim / Recall).
- March roster stays visible; Sites and Forsaken share one tabbed body below it.
- Locked march slots collapse to a single summary until Age unlocks them.
- Selected target card shows name, route status, and one prominent March action.
- Layout tokens in `InterfaceLayout` keep chrome clear of the map playfield.

## Native evidence (`dist/WindowsHudQA`)

Isolated playtest port **61734**, city **Fresh Handoff**, save under
`work/world-map-hud-20261128/qa-run/`. Unity player with `-thronesQaReferenceClient`.

| Check | Result |
| --- | --- |
| 1600×900 world HUD: marches visible, Sites\|Forsaken tabs, one First Steps CTA | PASS |
| 1600×900 search → Frontier Fields → authorized route + March & gather | PASS |
| First gather through cargo delivery + Claim (Suncrest Grove → Credited · 6300 wood) | PASS |
| Homecoming: Frontier Captain Home formation; quest advances to Gather 40 food | PASS |
| 1280×720 (window ≈1296×759): Sites open; Go → authorized route + March & gather | PASS |
| 1920×1080 (window ≈1936×1119): Sites open; Go → March & gather; gather order accepted | PASS |

Matched before/after and resolution captures:
[evidence/world-map-hud-20261128/](evidence/world-map-hud-20261128/).

## Remaining visual issues

- Left target-card title and route line still OneLine-truncate at `QuestWidth=236`
  (e.g. “Frontier Fi…”, “Authorized route from the sel…”).
- Sites list footer “Select a target, then right-click…” truncates at the rail edge.
- Quest sub-copy (“Next · Gath…”) truncates inside the First Steps card.
- Computer-use clicks on Sites rows and March & gather remain flaky; map Go /
  right-click orders were used when the primary button missed.

## Contracts

Presentation contracts include the stacked march / tool-body / minimap checks and
SelectionFits dock checks at 1280×720, 1600×900, and 1920×1080. Publication plan
commands are recorded in `docs/development-report.md`.
