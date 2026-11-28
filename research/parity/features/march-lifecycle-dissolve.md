# March lifecycle dissolve (form-at-deploy)

<!-- parity
{
  "id": "march-lifecycle-dissolve",
  "description": "Marches exist only while deployed; arrival settles once, returns troops and commanders, frees the slot, and removes the march. Every departure requires fresh formation.",
  "reference_game": "Rise of Kingdoms",
  "reference_version": "UNKNOWN; live RoK dissolve-on-return sequence not version-bound in repo contracts",
  "checked": "2026-11-28",
  "status": "IMPLEMENTED",
  "parity": "Not yet verified",
  "sources": [
    {
      "url": "https://riseofkingdoms.fandom.com/wiki/Troops",
      "checked": "2026-11-28",
      "classification": "UNKNOWN"
    }
  ],
  "numeric_references": [
    {
      "quantity": "Age march slot unlocks",
      "reference": "Existing ToM AGES.marches table unchanged (1–5)",
      "classification": "UNKNOWN",
      "treatment": "Keep current ToM Age slot counts; not claiming RoK exactness"
    }
  ],
  "numeric_fixtures": [
    {
      "path": "research/parity/fixtures/march-lifecycle-dissolve.json",
      "checks": [
        "march dissolve on home arrival and form-and-send cargo settle once",
        "march dissolve progression and world regressions"
      ]
    }
  ],
  "deviations": [
    {
      "decision": "No standing home formations; form-at-deploy; dissolve on home arrival including post-combat",
      "reason": "Owner-directed mechanical redesign for Myth march UX",
      "impact": "HUD shows Form march at 0/N; First Steps prepare merges into deployment; combat no longer leaves a recovering Home formation card; wounded still enter the House of Renewal",
      "authority": "Authorize form-at-deploy and dissolve-on-home-arrival including post-combat dissolve into reserves/hospital. Schema-29 migrates every idle undeployed home formation (primary and secondary) into reserves so pre-schema-29 standing shells cannot bypass Form march; in-field marches and cargo trips stay. Keep existing Age march slot counts, hospital wounded share, gather/cargo settle-once rules, and carry formulas unchanged."
    }
  ],
  "essential_unknowns": [],
  "acceptance_checks": [
    "march dissolve on home arrival and form-and-send cargo settle once",
    "march dissolve progression and world regressions",
    "world-art Prompt 5 dissolve loop and schema-28 idle primary migration"
  ],
  "covers": [
    "server/marches.mjs",
    "server/field-logistics.mjs",
    "server/numeric-migration.mjs",
    "server/world.mjs",
    "server/war.mjs",
    "server/troops.mjs",
    "server/progression.mjs",
    "server/world-map.mjs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Formation.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Interface.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Campaign.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Commands.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Feel.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.KingdomSearch.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Screens.cs",
    "client/Assets/ThronesOfMyth/Scripts/WorldModels.cs",
    "client/Assets/ThronesOfMyth/Scripts/WorldView.cs",
    "client/Assets/ThronesOfMyth/Scripts/FirstSessionGuide.cs"
  ],
  "coverage_ids": [
    "TM-038",
    "TM-045",
    "02-007"
  ]
}
-->

## Feature and RoK equivalent

RoK-style compose-at-dispatch / dissolve-on-return. ToM previously kept standing home formations after `dock()`. Exact live RoK mesh/UI dissolve sequence is not version-bound here; this change follows an explicit owner UX directive.

## Reference version and sources

Fandom Troops page checked 2026-11-28 as UNKNOWN secondary context only. No live-client measurement of dissolve timing. Age slot counts remain the existing ToM table.

## Verified mechanics and prerequisites

Owner requirement: marches stay visible and occupy slots while traveling home; on arrival settle cargo once, return troops/commanders to reserves, free the slot, remove the march from map/HUD; at 0/N show Form march; every departure needs a fresh formation. Combat wounded still use the House of Renewal; survivors return to reserves instead of a recovering Home card.

## Numeric reference

AGES.marches stays 1–5 by city level. No new troop caps, gather rates, hospital shares, or carry formulas. Schema bumps to 29 only to migrate idle home formations into reserves once.

## Formulas and modifiers

`dock()` settles cargo when present, then if `wasDeployed` and `recovery<=0` calls `dissolveMarch`. `dissolveMarch` returns units/mythic to reserves, clears commander/composition, removes secondary marches, empties the founding shell. `form-and-send` fills the empty founding shell or creates a secondary and applies move/gather/attack in one command. Join starts with reserves filled and founding empty.

## Known uncertainties

Live RoK dissolve animation and tutorial wording remain unbound. ToM uses original copy (Form march, Outlook naming elsewhere). Uncertainty does not block this owner-directed mechanical change.

## Current Thrones of Myth behavior

Before this change, `deploy-march` created `deployed=false` home formations; field orders set `deployed=true`; `dock()` settled cargo and kept the army at home. Defeat teleported home with an 8-second recovery card.

## Planned Thrones of Myth behavior

Marches exist only while deployed or returning. Form march drafts client-side then `form-and-send` on destination. Arrival dissolves. Schema 29 migrates idle home formations into reserves. Tutorial prepare copy points at Form march.

## Differences and project decisions

Standing home formations removed by owner authority. Hospital share (25% wounded) unchanged. Light survivors go to reserves immediately after defeat dissolve. Legacy test World still auto-forms a Captain after join so older fixtures keep a starting march.

## Systems affected

Field logistics, marches, world join/snapshot/save validation, war retreat/finishBattle, troop validation for empty shells, client march HUD/formation/map orders, First Steps prepare wording, schema 29.

## Save migration

WORLD_SCHEMA 29. On load from schema less than 29, `migrateHomeFormations` dissolves idle undeployed armies into reserves while preserving in-field marches and cargo trips. Empty founding shells with no commander are valid. No live player saves rewritten outside the normal load path.

## Acceptance tests

Publish plan entries `march dissolve on home arrival and form-and-send cargo settle once` and `march dissolve progression and world regressions` cover core-corrections dissolve/form-and-send cases plus progression/war/world/army-control suites.

## Implementation status

IMPLEMENTED 2026-11-28. Server dissolve, form-and-send, schema 29 migration, and client Form march draft-to-destination path are in tree. Native fresh-guest tutorial replay remains part of the broader world-view queue after this publish.
