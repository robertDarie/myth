# First-march target recovery — 2026-11-28

<!-- parity
{
  "id": "first-march-target-recovery",
  "description": "First Steps / campaign Go ranks snapshot-known gather and combat targets, validates each with existing read-only march-preview, selects the first authorized option, explains denials, and offers Find reachable. Remembered resources may use existing authorized last-survey gather. No new mechanics, fog, routes, rewards or migrations.",
  "reference_game": "Rise of Kingdoms",
  "reference_version": "UNKNOWN; presentation bug fix — no RoK numeric claim",
  "checked": "2026-11-28",
  "status": "IMPLEMENTED",
  "parity": "Not claimed; Myth presentation recovery only",
  "sources": [
    {
      "url": "docs/qa/FIRST_STEPS_2026-11-28.md",
      "checked": "2026-11-28",
      "classification": "VERIFIED"
    }
  ],
  "numeric_references": [],
  "numeric_fixtures": [],
  "deviations": [
    {
      "decision": "Presentation-only recovery using existing /march-preview and Forsaken Search",
      "reason": "Prior native replay selected a grove beyond a sealed gate; server already enforced the route",
      "impact": "Guidance no longer highlights an unauthorized nearest node/camp as the next click",
      "authority": "research-first bug-fix exemption; no RoK numeric adoption"
    }
  ],
  "essential_unknowns": [
    "RoK coach exact re-target copy and ranking when a pass blocks the nearest node — UNKNOWN and not required for this fix"
  ],
  "acceptance_checks": [
    "Guided-target presentation contracts",
    "Kingdom play preview and Forsaken search"
  ],
  "covers": [
    "client/Assets/ThronesOfMyth/Scripts/GuidedTargetRecovery.cs",
    "client/Assets/ThronesOfMyth/Scripts/FirstSessionGuide.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Campaign.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.KingdomSearch.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Screens.cs"
  ],
  "coverage_ids": [
    "02-005"
  ]
}
-->

## Scope, evidence and plan before implementation

Presentation bug fix under the research-first exemption, continuing b3241d0b.
No new mechanics, numerical rules, rewards, fog permissions, routes or migrations.
RoK current numerical parity is UNKNOWN and is not claimed or required for this fix.
VERIFIED local evidence: prior native replay selected Suncrest Grove across a
sealed gate (docs/qa/FIRST_STEPS_2026-11-28.md). Reproduce on a copied isolated QA
save before editing; never mutate a real save.

Trace: Campaign chooses nearest snapshot node/camp without a route check. Snapshot
discovery includes last-known landmarks. Screens substitutes Scout to refresh for
remembered nodes although marches.mjs already allows a known-resource gather order.
Server previewMarch uses the authoritative route(), ownership, recovery and slot
rules; attack also applies encounter eligibility and remembered/search-pin rules.
Existing Forsaken Search can provide a legal sighting, including its existing
cooldown/spawn behavior. Reuse that operation without changing it.

## Implemented Thrones of Myth behavior

`GuidedTargetRecovery` ranks snapshot-known gather/combat candidates. `GuideObjective`
for gather/combat validates each candidate with existing GET `/march-preview`, selects
the first authorized target, and focuses it without issuing the march. Opening
level-one combat may call existing `forsaken-search` when no known camp authorizes.
Denied right-clicks keep the denial text and expose **Find reachable**. Remembered
nodes offer **March & gather** when an army is ready. Fog and sealed-gate rules are
unchanged server authority.

## Acceptance evidence

- C#: `GuidedTargetContracts` + FeelContracts target ranking.
- Node: kingdom-play nearest-beyond-gate gather preview denied / local authorized.
- Native Windows: two fresh guests on isolated QA — see docs/qa and development report.


## Sole-owner integration follow-up (2026-11-28)

Owner paused the other writer before this follow-up. Preserved its ranking helpers,
preview-based selection, Find reachable UI and regressions. Fixed the normal primary
March button and definitive order-rejection paths, explained disappearing selections,
and bound guide cancellation to owner/server/march with finally cleanup. Profile
changes discard pending suggestions and previews. Completed First Steps no longer
covers later gathering with the return-home intro cue; ordinary army recovery UI
remains available. Added a regression for that presentation condition. No server
production mechanic changed. The prior overlapping-port attempt is invalid native
evidence; all accepted measurements below must use verified isolated listener PIDs.

Actual combined Unity 6000.3.0f1 build and validator passed. C# presentation contracts:
17,031 passed. Focused route, chapter and first-session tests: 15 passed. Native
results are recorded in docs/qa/FIRST_MARCH_TARGET_RECOVERY_2026-11-28.md after play.
