# Three-state fog — Prompt 4 — 2026-11-28

## Scope

Presentation-only kingdom veil using existing snapshot `exploration.explored` and `exploration.visible`. No server fog authority, lastKnown rules, costs, or schema changes. Entity privacy remains server `filterFog` + client `lastKnown` / `LandmarkCopy` / `TerritoryReach.Live`.

## States

| State | Snapshot | Veil | Minimap |
|-------|----------|------|---------|
| Undiscovered | not explored | Opaque dark veil | Near-black |
| Explored-unseen | explored, not visible | Soft memory veil (~0.42 cover) | Cool grey |
| Visible | in `visible` | Clear | Meadow green |

Point-filtered cover texture avoids bilinear shimmer when panning across sector edges.

## lastKnown privacy (unchanged authority)

While a site is hidden, the player sees only permitted remembered copy (`LandmarkCopy`), no live health bar (`StampRecord`), no supply rings (`TerritoryReach.Live` requires `!lastKnown`), and search hits stay prefixed with last-survey wording. Live troops outside vision stay off the snapshot.

## Code

- `FogVisibilityGrid.cs` — three sector states from explored + visible
- `WorldView.Fog.cs` — packed cover pixels + three minimap tones
- `FogVeil.shader` — opaque unknown / soft memory / clear visible
- `PrototypeClient.Exploration.cs` / `LandmarkCopy.cs` — player-facing copy

## Follow-on

Prompt 5 continuous playthrough captures fog transitions on the same seed/camera route.
