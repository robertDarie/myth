# World-map HUD redesign

## Scope and policy exemption

Presentation / layout redesign under the research-first exemption. No new objective,
reward, fog permission, route rule, schema, migration, or numerical balance change.
Server remains the sole progress and reward authority. First-march recovery and
homecoming guidance behavior are preserved.

## Problem

The world HUD crowded the map: a second Sites column covered the march roster,
Forsaken copy clipped against the minimap, and First Steps competed with tall
resource tiles and multi-line guidance.

## Expected behavior (before code)

- Compact Myth-styled resource strip shows all seven currencies.
- First Steps presents one clear primary action.
- March roster stays visible; Sites and Forsaken share one tabbed body below it.
- Locked march slots collapse to a single summary until unlocked.
- Selected target card shows name, route status, and one prominent action.
- Layout tokens in InterfaceLayout keep chrome clear of the map playfield at
  1280×720, 1600×900, and 1920×1080.

## Implementation status

IMPLEMENTED 2026-11-28. Paths: InterfaceLayout.cs, PrototypeClient.Interface.cs,
PrototypeClient.KingdomSearch.cs, PrototypeClient.HudPolish.cs,
PrototypeClient.Screens.cs, InterfacePolishContracts.cs. Evidence:
docs/qa/WORLD_MAP_HUD_REDESIGN_20261128.md.
