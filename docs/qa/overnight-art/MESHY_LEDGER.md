# Overnight Meshy ledger — art/overnight-kingdom

## Budget

| Field | Value |
|-------|-------|
| Authorized ceiling | **520** |
| Live balance at open | **520** |
| Target spend | **495–510** |
| Spent so far | **255** |
| Balance now | **265** |
| Wave 1 landmarks | **120** (8 models) |
| Wave 2 terrain | **~135** (9 models) |
| Wave 3 remaining | ~230–245 to hit target |

## Live flags (defaults)

| Candidate | Flag | Notes |
|-----------|------|-------|
| UseMeshyMapLandmarks | true | Stronghold/pass/flag/camp kits |
| UseMeshyForsakenShelter | false | Patrols stay troops |
| UseMeshyLimestoneRocks | false | Dense field still off |
| UseMeshyTwistingOak | true | Reuse |

## Wave 1 spend

| task refine | Credits | Spawn |
|-------------|---------|-------|
| GodbreakerStronghold | 15 | `kind=stronghold` |
| PassGateway | 15 | `site` gate-* |
| PassSeal | 15 | sealed gate + corridor plug |
| PassWallStraight | 15 | open corridor spans |
| PassWallCorner | 15 | province border ends |
| PassWallEnd | 15 | corridor mouths |
| ForsakenCampStation | 15 | `forsaken-tier-N-station` |
| AllianceSignal | 15 | non-fort flags |

## Wave 2 spend

| Candidate | Credits | Spawn |
|-----------|---------|-------|
| ProvinceCliffFace | 15 | ProvinceRidge mountain borders |
| PitStoneLedge | 15 | deep pit rims (`PitLedge`) |
| RidgeEndRock | 15 | pass mouths (`RidgeRock`) |
| BrushOliveCluster | 15 | sparse meadow (`OliveBrush`) |
| DistinctScreeBoulder | 15 | sparse field (`ScreeBoulder`) |
| CypressGrove | 15 | sparse woodland |
| PassMouthScree | 15 | pass mouths (`PassScree`) |
| DryGrassTuft | 15 | meadow punctuations (`DryGrass`) |
| PitFloorSlab | 15 | deep pit floors (`PitFloor`) |

## Inspect

- Stronghold / gates / sealed corridor midpoints / alliance flags
- Stationary Forsaken (PAUSING/IDLE/ENGAGED) vs roaming troops
- Province cliffs along zone borders; pit pockets; pass mouths
