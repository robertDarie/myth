# Meshy ledger — world-view queue 2026-11-28

## Budget ceiling

| Field | Value |
|-------|-------|
| Authorized total (prompts 2–5) | **520** |
| Live spendable at open (meshy_check_balance) | **520** (460 monthly + 60 permanent) |
| Effective ceiling | **min(authorized remaining, live balance)** = 520 at open |
| Monthly resets | ~2026-12-11 |

Before every paid generation: re-check live balance; charge at most `min(live, remaining_authorized)`.

## Inventory (reuse first — no generation yet)

| Candidate | Status | Live flag |
|-----------|--------|-----------|
| TwistingOak | Staged PBR | `UseMeshyTwistingOak=true` |
| LimestoneRockCluster | Staged PBR | `UseMeshyLimestoneRocks=false` (1.82× rock tris) |
| FrontierFort | Staged PBR | `UseMeshyMapLandmarks=true` (fort + scaled stronghold) |
| SupplyBeacon | Staged PBR | landmarks on |
| ForsakenShelter | Staged PBR | `UseMeshyForsakenShelter=false` (patrols use troops) |
| Food/Wood/Stone/GoldResourceNode | Staged | `UseMeshyResourceNodes=false` |
| Ground | Runtime paint + MeadowDetail | N/A |
| ProvinceRidge / Sculpt rocks | Procedural | Baseline |

## Spend log

| Prompt | task_id | Tool / model | Credits | Asset shipped | Remaining authorized |
|--------|---------|--------------|---------|---------------|----------------------|
| — | — | — | 0 | Opening balance | 520 |

## Notes

Prompt 1 prefers zero Meshy spend (paint/light/detail). Spend only when a site stays hard to identify at gameplay zoom after reviewing staged kits.
