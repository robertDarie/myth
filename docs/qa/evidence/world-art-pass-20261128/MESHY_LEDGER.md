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

## Notes

Prompt 1 spent zero Meshy credits (paint/light/detail + rock tint). Prompt 2 spent zero; LimestoneRockCluster remains disabled (`UseMeshyLimestoneRocks=false`) so rock tris stay on the Sculpt / ProvinceRidge baseline (~1.82× cost if enabled per OakScenery compare). Prompt 3 spent zero; FrontierFort/SupplyBeacon reused with silhouette adjustments; mobile Forsaken keep troop art (`UseMeshyForsakenShelter=false`) so the shelter does not travel with patrols. Live balance re-checked 2026-11-28: 520. Spend only when a later prompt needs a form that staged kits cannot read at gameplay zoom.
