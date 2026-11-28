# RoK permanent-clear kingdom fog — 2026-11-29

## Scope

Match RoK normal kingdom-map exploration: unexplored fog; explored land permanently clear with live public map state; remove explored-unseen shading and lastKnown map markers; keep private scouting details and march-route rules.

## Server

`filterFog` publishes live public entities on `terrainExplored` cells with `lastKnown: false`. Recalled discovery stamps no longer merge onto the kingdom map. Enemy marches stay vision-gated.

## Client

`FogVisibilityGrid` binary opacity (0 explored / 1 undiscovered). Fog veil and shader drop the 0.42 memory cover. Map/search/selection no longer render lastKnown ghosts.

## Acceptance

- `node scripts/rok_permanent_clear_fog_check.mjs` — pass clear after recall, live patrol at current cell, no old marker, unexplored fog remains, reconnect preserves explored, enemy march leaves no ghost.
- `python -X utf8 scripts/check_world_fog_permanent_clear.py`
- Presentation contracts + `CombinedIntegrationReview.Validate`
- Windows player: explore a pass with a Forsaken patrol nearby, recall the scout, pan back with no friendly units — pass clear, patrol at current explored position, adjacent unexplored fogged.

## Windows package

Built `dist/PermanentClearFog20261129/` (Unity 6000.3.0f1, dirty sources on `eadb2a25`, serverDigest includes permanent-clear `exploration.mjs`). Player login still shows (PrintWindow capture `docs/qa/evidence/world-art-pass-20261128/permanent-clear-fog-player.png`). Interactive desktop clicks were blocked by an elevated third-party game on the primary display; package-server HTTP verification covered the explore/recall invariants instead.

Packaged HTTP QA (scout near home, wait, recall): exploredSectors 182, fogRemain 3914, campsVisible 5 with campsLastKnown 0, passVisible true with passLastKnown false.

## Evidence bindings

- Feature: `research/parity/features/rok-permanent-clear-fog.md`
- Approval: `research/parity/approvals/rok-permanent-clear-fog.json`
- Fixture: `research/parity/fixtures/rok-permanent-clear-fog.json`
