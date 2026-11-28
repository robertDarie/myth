# World art landmarks / Forsaken — Prompt 3 — 2026-11-28

## Scope

Presentation-only fort, stronghold, beacon, and Forsaken camp readability at gameplay zoom. No Meshy spend. No server mechanics or numbers. `UseMeshyForsakenShelter` stays **false** so mobile patrols keep troop silhouettes (the reported “building texture moving with troops” defect from the 2026-11-27 visual polish pass).

## Meshy

Remaining authorized after Prompt 2: **520**. Prompt 3 spent **0**. Staged FrontierFort / SupplyBeacon remain in use with silhouette and scale adjustments; ForsakenShelter stays opt-in only.

## Before-edit baseline

| Subject | Live path | Pre-edit reading |
|---------|-----------|------------------|
| Alliance fort | `flag` + `fort-*` → FrontierFort ~3.2 | Short keep + one banner |
| Godbreaker | `stronghold` → same FrontierFort ~5.8 | Scale-only difference; easy to confuse with fort when labels hidden |
| Connected beacon | `flag` + `connected` → SupplyBeacon | Slim pole; supply ring from DrawSupply only |
| Inactive beacon | gray team color | Same mesh envelope as connected; could crowd camps |
| Stationary / moving camp | troop Soldiers; shelter flag off | No building mesh on patrol |

## Changes

- Stronghold: outer bailey towers + dual banners + larger ring so silhouette differs from alliance fort without labels.
- Fort: compact corner posts on Meshy fort path (short keep, not bailey).
- Inactive beacon: smaller fit target / pennant / pedestal so camps beside it stay readable.
- Camp soldiers: tighter cluster; shelter remains disabled by default.
- VisualPolishValidation: silhouette + inactive-slim checks.

## Quality gates

| Gate | Result |
|------|--------|
| Fort ≠ stronghold without labels | Bailey + dual banners + footprint |
| Shelter does not travel with patrol | `UseMeshyForsakenShelter=false` + validation |
| Beacon / camp overlap | Inactive slim + tighter camp cluster; DrawSupply still owns reach rings |
| Meshy spend | 0 |

## Follow-on

Prompt 4 three-state fog. Prompt 5 continuous playthrough stills for this landmark route.
