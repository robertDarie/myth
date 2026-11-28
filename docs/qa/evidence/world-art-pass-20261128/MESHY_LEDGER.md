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
| 1 | — | none | 0 | Paint/light/detail only (no generation) | 520 |
| 2 | — | none | 0 | Borders/pits/passes use Sculpt + procedural gates (Limestone stays off) | 520 |
| 3 | — | none | 0 | Fort/stronghold/beacon silhouette polish; ForsakenShelter stays off | 520 |
| 4 | — | none | 0 | Three-state fog presentation (no generation) | 520 |
| 5 | — | none | 0 | Playthrough / migration close-out (no generation) | 520 |

## Notes

Prompts 1–5 spent **zero** Meshy credits. LimestoneRockCluster remains disabled; ForsakenShelter remains off for mobile patrols; staged FrontierFort/SupplyBeacon reused with silhouette adjustments. Live balance at queue open: 520. Queue closed without paid generation.
