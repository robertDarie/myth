# RoK permanent-clear kingdom fog

<!-- parity
{
  "id": "rok-permanent-clear-fog",
  "description": "Unexplored land stays fogged; once explored, land stays clear permanently and shows current public map state. No explored-unseen veil and no lastKnown map markers. Enemy marches and private scout/recon details stay vision- or report-gated; march routes unchanged.",
  "reference_game": "Rise of Kingdoms",
  "reference_version": "UNKNOWN; live client version not bound; scouting wiki + owner acceptance 2026-11-29",
  "checked": "2026-11-29",
  "status": "IMPLEMENTED",
  "parity": "Partial parity",
  "sources": [
    {
      "url": "https://riseofkingdoms.fandom.com/wiki/Scouting",
      "checked": "2026-11-29",
      "classification": "CORROBORATED"
    },
    {
      "url": "https://www.reddit.com/r/RiseofKingdoms/comments/c90ae0/questions_about_clearing_the_fog/",
      "checked": "2026-11-29",
      "classification": "CORROBORATED"
    }
  ],
  "numeric_references": [
    {
      "quantity": "Fog cell permanence after explore",
      "reference": "RoK Scouting wiki: exploration permanently clears fog blocks for that governor",
      "classification": "CORROBORATED",
      "treatment": "Essential behavior; ToM keeps existing 64×64 / cellSize 4 grid and scout camp numbers"
    },
    {
      "quantity": "Public entities on cleared land without local vision",
      "reference": "Owner acceptance 2026-11-29 + RoK explored-map public camps/cities; not a measured vision radius table",
      "classification": "ESTIMATED",
      "treatment": "Show live public camps/nodes/sites/flags/strongholds/cities on explored cells; enemy marches remain vision-only"
    }
  ],
  "numeric_fixtures": [
    {
      "path": "research/parity/fixtures/rok-permanent-clear-fog.json",
      "checks": [
        "rok permanent-clear fog explored land stays clear and shows live public camps"
      ]
    }
  ],
  "deviations": [
    {
      "decision": "Explored land is permanently clear with live public map entities; remove explored-unseen shading and lastKnown map stamps. Enemy marches stay vision-gated; private scout reports/recon/findings and march-route rules stay as today. Scout camp counts/speed/sight cells unchanged.",
      "reason": "Owner-directed RoK normal kingdom-map exploration match after the presentation three-state veil proved wrong for gameplay.",
      "impact": "Players see Forsaken patrols at current positions on explored ground without a memory ghost; fog returns only on never-explored cells; reconnect preserves explored clear.",
      "authority": "Owner acceptance 2026-11-29: Match RoK normal kingdom-map exploration. Unexplored fog; explored stays clear permanently including after scouts/marches return and reconnect; explored land shows current public map state; remove explored-but-out-of-sight shading and last-seen map markers; keep private scouting details and march-route requirements."
    }
  ],
  "essential_unknowns": [],
  "acceptance_checks": [
    "rok permanent-clear fog explored land stays clear and shows live public camps"
  ],
  "covers": [
    "server/exploration.mjs",
    "server/discovery.mjs",
    "server/marches.mjs",
    "client/Assets/ThronesOfMyth/Scripts/FogVisibilityGrid.cs",
    "client/Assets/ThronesOfMyth/Scripts/WorldView.Fog.cs",
    "client/Assets/ThronesOfMyth/Scripts/WorldView.cs",
    "client/Assets/ThronesOfMyth/Scripts/LandmarkCopy.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.KingdomSearch.cs",
    "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Screens.cs",
    "client/Assets/ThronesOfMyth/Scripts/GuidedTargetRecovery.cs",
    "client/Assets/ThronesOfMyth/Resources/Art/FogVeil.shader"
  ],
  "coverage_ids": [
    "TM-097",
    "02-007"
  ]
}
-->

## Feature and RoK equivalent

RoK scouts permanently clear fog for that governor. Cleared land stays visible; public map entities (terrain, cities, camps, passes) appear on explored ground. Fog is personal. This replaces ToM’s explored-unseen veil and lastKnown map ghosts.

## Reference version and sources

Fandom Scouting page (permanent clear) and community confirmation that fog clear is personal. Exact live vision radii / barbarian spawn tables are not required for this behavior change. Owner acceptance dated 2026-11-29 binds the functional scope.

## Verified mechanics and prerequisites

- Unexplored sectors remain opaque fog until a legal scout/army/city vision explores them.
- Explored sectors stay clear permanently for that player after recall, march return, and reconnect.
- Explored land publishes live public camps, nodes, sites, flags, strongholds, and city cards; `lastKnown` map stamps are not attached.
- Enemy marches remain vision-only and leave no ghost when vision ends.
- Private scout reports, recon, findings journal, and march-route legality stay on existing rules.
- Scout camp capacity, speed, sight radius, and 64×64 / cellSize 4 fog grid are unchanged.

## Numeric reference

No new cost/time/capacity tables. Bound fixture `research/parity/fixtures/rok-permanent-clear-fog.json` asserts permanent clear + live public camps without lastKnown stamps. Scout numeric rows remain under `scouting-exploration.md`.

## Formulas and modifiers

No numerical formula change. Visibility rule: `terrainExplored(cell) || currentlySeen || (allied flag/site)` ⇒ include live public entity with `lastKnown: false`. Veil opacity: explored ⇒ 0, else 1.

## Known uncertainties

Live RoK client version and exact public-entity refresh cadence on explored land without local vision are not measured; owner acceptance binds the intended ToM behavior. Scout camp numerics remain separately unresolved as before.

## Current Thrones of Myth behavior

`filterFog` merges live public entities on explored cells and never attaches recalled lastKnown map stamps. Client `FogVisibilityGrid` is binary (explored clear / undiscovered opaque). `WorldView` skips any residual lastKnown markers. Discovery ledger still records observations for private report integrity but does not drive kingdom-map ghosts.

## Planned Thrones of Myth behavior

Same as implemented: RoK-style permanent clear with live public map state on explored land; private scouting and march routes unchanged.

## Differences and project decisions

Owner-approved deviation from the prior three-state presentation veil and lastKnown map stamps. Enemy march privacy and private recon/scout report surfaces are intentionally unchanged.

## Comparison

| Topic | Before | Target |
|-------|--------|--------|
| Explored without local vision | Soft memory veil + lastKnown stamps | Clear veil; live public entities |
| Never explored | Opaque fog | Opaque fog |
| Enemy marches | Vision only | Vision only (unchanged) |
| Scout reports / recon / findings | Private | Private (unchanged) |
| March routes | Existing graph | Unchanged |

## Systems affected

`server/exploration.mjs` filterFog, client fog veil/grid/shader, kingdom map rendering/search/selection copy. Discovery ledger retained for private reports. March pathfinding and scout camp tables untouched.

## Save migration

None. Explored cell lists and schema 29 stay as today; reconnect already restores `p.explored`.

## Acceptance tests

- Explore pass near Forsaken patrol, recall scout, pan with no friendly units: pass clear; patrol at current explored position; no old-position marker; adjacent unexplored fogged.
- `node scripts/rok_permanent_clear_fog_check.mjs`
- `python -X utf8 scripts/check_world_fog_permanent_clear.py`
- Presentation contracts + combined-integration fingerprint for touched client scripts.

## Implementation status

IMPLEMENTED 2026-11-29. Bound in `publication_scope.json` via `research/parity/approvals/rok-permanent-clear-fog.json`.

## Versioned contract binding

Feature ID `ROK-EXPLORATION-FULL-MAP`. Approval `OWNER_APPROVED` 2026-11-29. Reference parity remains UNVERIFIED for live RoK client measurement; functional scope is owner-bound.
