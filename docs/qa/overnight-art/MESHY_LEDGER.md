# Overnight Meshy ledger — art/overnight-kingdom

## Budget

| Field | Value |
|-------|-------|
| Authorized ceiling | **520** |
| Live balance at open | **520** (460 monthly + 60 permanent) |
| Target spend | **495–510** |
| Wave 1 landmark budget | ~150 (spent **120**) |
| Wave 2 terrain budget | ~210 |
| Wave 3 remaining | remainder to target |
| Balance after Wave 1 | **400** (2026-12-01) |

## Live flags (defaults)

| Candidate | Flag | Notes |
|-----------|------|-------|
| FrontierFort / SupplyBeacon | `UseMeshyMapLandmarks=true` | Keep fort; beacon falls back under AllianceSignal |
| GodbreakerStronghold | via landmarks | Dedicated stronghold mesh |
| PassGateway / PassSeal / PassWall* | via landmarks | Gate site + corridor topology |
| AllianceSignal | via landmarks | Preferred non-fort flag mesh |
| ForsakenCampStation | via landmarks + `-station` variant | Patrols stay troops (`-patrol`) |
| ForsakenShelter | `UseMeshyForsakenShelter=false` | Do not attach to roaming units |
| LimestoneRockCluster | `UseMeshyLimestoneRocks=false` | Until density check passes |
| TwistingOak | `UseMeshyTwistingOak=true` | Reuse |

## Spend log

| Wave | task_id | Tool / model | Credits | Outcome | Spawn / variant |
|------|---------|--------------|---------|---------|-----------------|
| — | — | opening | 0 | balance 520 | — |
| 1 | preview → refine `01a22eef-196a-71e1-8bcd-36a667b21e85` | t2.5 | 15 | installed | `kind=stronghold` → GodbreakerStronghold@6.2 |
| 1 | `01a22eee-f21f…` → `01a22ef0-6f2d-72aa-a925-ce6551696bad` | t2.5 | 15 | installed | `site` gate-* → PassGateway |
| 1 | `01a22eee-f785…` → `01a22ef0-874d-7466-bddf-9d408ae808cc` | t2.5 | 15 | installed | sealed gate + corridor PassSeal |
| 1 | `01a22eef-219e…` → `01a22ef0-8b30-73b6-b5e3-1060462a3909` | t2.5 | 15 | installed | PassWallStraight on open corridor spans |
| 1 | `01a22eef-2acf-709b…` → `01a22ef0-f968-723e-9337-77d4ac53df20` | t2.5 | 15 | installed | camp `forsaken-tier-N-station` |
| 1 | `01a22ef1-11c5…` → `01a22ef2-1518-7699-bd20-10620364676a` | t2.5 | 15 | installed | flag non-fort → AllianceSignal |
| 1 | `01a22ef1-1695…` → `01a22ef2-2c24-7651-b70a-031f8cb513df` | t2.5 | 15 | installed | PassWallCorner at border ends |
| 1 | `01a22ef1-3a60…` → `01a22ef2-2eef-7123-ad17-848f547f311b` | t2.5 | 15 | installed | PassWallEnd at corridor mouths |

## Wave 1 live spawns (inspect)

- Godbreaker: any `stronghold`
- Pass gateway/seal: province gate sites; sealed corridor midpoints
- Pass walls: DrawPassTopology mountain borders
- Alliance signal: non-fort flags (`connected` / `inactive`)
- Stationary Forsaken: `patrolState` PAUSING/IDLE/ENGAGED → architecture
- Roaming Forsaken: PATROLLING/RETURNING → troop visuals

## Wave 2

Starting terrain cliffs / ridge ends / pit ledges / distinct rocks / vegetation clusters.
