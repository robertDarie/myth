# Existing feature inventory

Baseline `3739bc00e656626c97ffe893b67fde1d8e167782`. Sources are `server/*.mjs` and `client/Assets/ThronesOfMyth/Scripts/`. Status words mean what the code does today, not Rise of Kingdoms parity.

**Reuse key:** *Keep* = authoritative logic stays. *Adapter* = World V2 must translate snapshots into presentation objects. *Independent* = no world-mesh dependency.

World rendering dependency is almost entirely client-side. The server publishes coordinates, routes, explored cells, and entity ids. It does not publish meshes, cameras, or textures.

## Authentication and accounts

| | |
|---|---|
| Status | Implemented for SQLite accounts. JSON kingdoms use resume tokens. |
| Server | `identity.mjs`, `http.mjs`, `database.mjs`, `world.mjs` join/session |
| Client | Login UI in `PrototypeClient` partials |
| Rendering dependency | None |
| World V2 | Keep. No adapter. |
| Tests | `identity.test.mjs`, `login.test.mjs` |
| Limits | Accounts require SQLite. Off-loopback credentials expect HTTPS. Device cap 5. |

## Server architecture and persistence

| | |
|---|---|
| Status | Implemented. Schema **29**, protocol **17**, world **256**, cell **4**. |
| Server | `index.mjs`, `http.mjs`, `world.mjs`, `storage.mjs`, `database.mjs`, `migrate.mjs`, `backup.mjs`, `checkpoint.mjs`, `downtime.mjs` |
| Client | HTTP client inside `PrototypeClient` |
| Rendering dependency | None |
| World V2 | Keep. Read `/world` snapshots only. |
| Tests | `storage.test.mjs`, `persistence.test.mjs`, `realms.test.mjs` |
| Limits | JSON or SQLite, not both. Offline production cap is separate from combat. Unsupported schema throws. |

## Multiplayer synchronization

| | |
|---|---|
| Status | Implemented. HTTP JSON, 1–4 kingdoms per host, tick about 100 ms. |
| Server | `http.mjs`, `realms.mjs`, `telemetry.mjs` |
| Client | Poll/command loop in `PrototypeClient` |
| Rendering dependency | None. Positions arrive as `x`/`z`. |
| World V2 | Adapter: interpolate presentation transforms toward server positions. Do not invent positions. |
| Tests | `multiplayer-readiness.test.mjs`, `two-player-privacy.test.mjs`, `scalability.test.mjs` |
| Limits | Default listen host is loopback. `--local-playtest` ignores realms. |

## World generation and coordinates

| | |
|---|---|
| Status | Implemented fixed provinces and passes. Spawns are chosen, not relocated later. |
| Server | `world-map.mjs` (`PROVINCES`, `MAP_CORRIDORS`, `PASS_DEFINITIONS`, `WORLD_SIZE`), `spawning.mjs`, `content.mjs` |
| Client | `ReleaseVersion.WorldSize` (256). Scenic Timber Road polylines are **not** this map. |
| Rendering dependency | Province AABBs drive ridge meshes. Scenic river/bridge ignore them. |
| World V2 | Adapter from server `x`/`z` into the valley frame. Do not replace `PROVINCES`. |
| Tests | `world-map.test.mjs`, `spawning.test.mjs`, `world.test.mjs` |
| Limits | Divine Gate numbers are marked unverified in source. Starting province is `0..40` by `0..40`. Passes near home are at the borders (for example `(39,20)–(41,20)` and `(20,39)–(20,41)`), not at the painted bridge `(33,33)`. |

## Cities and buildings

| | |
|---|---|
| Status | Implemented. Legacy and reference numeric profiles both exist. |
| Server | `city.mjs`, `city-content.mjs`, `city-policy.mjs`, `scout-camp.mjs` |
| Client | `CityDiorama.cs` for the city view; world citadel sprite is presentation at `homeX`/`homeZ` |
| Rendering dependency | World citadel mesh/sprite is client-only. Building levels are server fields. |
| World V2 | Keep rules. Adapter places the citadel sprite or a new model at the server home point. |
| Tests | `city.test.mjs`, `city-policy.test.mjs` |
| Limits | Citadel curves in comments are original tuning, not a verified external table. |

## Construction

| | |
|---|---|
| Status | Implemented. One or two lanes. |
| Server | `city.mjs` upgrade/tick, alliance help |
| Client | Job timers in IMGUI |
| Rendering dependency | None for rules. City diorama shows a local stage. |
| World V2 | Independent of the valley renderer. |
| Tests | `city.test.mjs`, `chapters.test.mjs` |

## Research

| | |
|---|---|
| Status | Implemented. One research lane. |
| Server | `city.mjs`, `city-content.mjs` `TECHNOLOGIES`, `troops.mjs` `TIER_TECH` |
| Client | Research panel |
| Rendering dependency | None |
| World V2 | Keep. |
| Tests | `research-expansion.test.mjs`, `tiers.test.mjs` |

## Economy and production

| | |
|---|---|
| Status | Implemented. Mana ordinary, Aether premium. |
| Server | `economy.mjs`, `city.mjs` passive production, `activity.mjs` |
| Client | Resource HUD |
| Rendering dependency | None |
| World V2 | Keep. Do not rename currencies. |
| Tests | `economy.test.mjs` |
| Limits | Direct self-trade is closed. Production pauses at the vault cap. |

## Resource gathering

| | |
|---|---|
| Status | Implemented. Cargo stays out of the treasury until dock. |
| Server | `field-logistics.mjs`, `marches.mjs`, node defs in `city-content.mjs` |
| Client | `ResourceSiteVisual`, `TimberRoadResourceSites`, labels |
| Rendering dependency | **High.** Pads, stock props, and labels are why nodes cover the bridge in review stills. Depletion itself is server state. |
| World V2 | Keep depletion. Adapter places a prop at server `x`/`z` with a presentation offset only if the gameplay point stays the interaction point. |
| Tests | `core-corrections.test.mjs`, `first-session.test.mjs` |

## Troops, training, healing

| | |
|---|---|
| Status | Implemented. Fatality policy is blocked (wounded, not verified deaths). |
| Server | `troops.mjs`, `war.mjs` hospital, training queue on `world.mjs` |
| Client | `WorldArtFactory.Units.cs`, `WorldActorAnimation.cs` |
| Rendering dependency | Unit meshes are presentation. Counts are server. |
| World V2 | Keep. New valley may reuse unit prefabs. Animation quality is out of this phase. |
| Tests | `troops.test.mjs`, `casualties.test.mjs`, `formation.test.mjs` |

## Marches and formations

| | |
|---|---|
| Status | Implemented. Schema 29 dissolves idle home formations into reserves. |
| Server | `marches.mjs`, `field-logistics.mjs`, `progression.mjs` slots |
| Client | `WorldView` lerps to `army.x`/`z`. Route dashes use `army.route`. |
| Rendering dependency | **High for the crossing proof.** The client does not steer onto the bridge. |
| World V2 | Adapter draws the server polyline. Deck alignment is a test, not a secret warp. |
| Tests | `army-control.test.mjs`, `formation.test.mjs` |

## Pathfinding

| | |
|---|---|
| Status | Implemented. Military corridors vs scout corridors. |
| Server | `navigation.mjs` (`route`, `scoutRoute`, `travel`) |
| Client | Displays the route. `GameNavigation.cs` is client UX, not the authority. |
| Rendering dependency | None in the solver. Visual roads are a different polyline (`RoadPoints` in `WorldView.Environment.cs`). |
| World V2 | Do not fork Dijkstra. If the valley road must be the legal path, that is a later server proposal, not a renderer shortcut. |
| Tests | `military-route-safety.test.mjs`, `scout-pass-access.test.mjs` |

## Combat

| | |
|---|---|
| Status | Implemented PvE and PvP. Fatalities blocked. |
| Server | `war.mjs`, `world.mjs` battles, `campaign.mjs` sieges, `forsaken.mjs` when `numericVersion===1` |
| Client | Reports and unit actors |
| Rendering dependency | Low for rules. Hit sparks are presentation. |
| World V2 | Keep. |
| Tests | `war.test.mjs`, `commander-battle.test.mjs`, `alliance-warfare.test.mjs` |
| Limits | `DAMAGE_COEFFICIENT` is documented as not a published external damage equation. |

## Commanders

| | |
|---|---|
| Status | Implemented (ownership, XP, skills, talents, armaments). |
| Server | `progression.mjs`, `content.mjs`, `city.mjs` |
| Client | Commander screens, `CaptainPresentation.cs` |
| Rendering dependency | Portrait/3D captain is separate from the world map. |
| World V2 | Keep. This phase does not implement commanders or NPCs. |
| Tests | `progression.test.mjs`, `armament.test.mjs` |

## Alliances, diplomacy, coalition

| | |
|---|---|
| Status | Implemented. |
| Server | `social.mjs`, `diplomacy.mjs` |
| Client | `PrototypeClient.Diplomacy.cs`, `PrototypeClient.Coalition.cs` |
| Rendering dependency | Alliance markers need map coordinates. |
| World V2 | Adapter for markers only. |
| Tests | `diplomacy.test.mjs`, `coalition.test.mjs`, `social.test.mjs` |

## Territory and strongholds

| | |
|---|---|
| Status | Implemented. |
| Server | `campaign.mjs`, `strongholds.mjs`, `kingdom.mjs` |
| Client | `WorldView.Territory.cs` draws supply links and **province ridges** |
| Rendering dependency | **High.** Ridge meshes are the repeated white pieces. |
| World V2 | Keep territory rules. Do not reuse `ProvinceRidge` as valley cliffs. |
| Tests | `campaign.test.mjs`, `strongholds.test.mjs` |

## Inventory, items, rewards

| | |
|---|---|
| Status | Implemented. |
| Server | `inventory.mjs`, grants from chapters/events/season/findings |
| Client | `PrototypeClient.Inventory.cs` |
| Rendering dependency | None |
| World V2 | Keep. |
| Tests | `inventory.test.mjs`, `inventory-orders.test.mjs` |

## Quests, chapters, tutorials

| | |
|---|---|
| Status | Implemented server journey. Tutorials are client guides, not a second rules engine. |
| Server | `chapters.mjs`, `activity.mjs` |
| Client | `FirstSessionGuide.cs`, `PrototypeClient.ReferenceQuests.cs` |
| Rendering dependency | Guides point at world objects by id/position. |
| World V2 | Adapter so a guide target still resolves when the visual is a valley prop. |
| Tests | `chapters.test.mjs`, `first-session.test.mjs`, `activity.test.mjs` |

## Fog of war and exploration

| | |
|---|---|
| Status | Implemented. Explored land stays clear. Live enemy detail stays vision-gated. |
| Server | `exploration.mjs`, `scout-camp.mjs`, `discovery.mjs`, `recon.mjs`, `findings.mjs` |
| Client | `WorldView.Fog.cs`, `FogVisibilityGrid.cs`, `FogVeil.shader` |
| Rendering dependency | **High for the veil look.** Rules stay on the server. The hard edge is the point-sampled mask. |
| World V2 | Same explored-cell mask. A new veil material may soften pixels. It must not reveal hidden armies. |
| Tests | `exploration.test.mjs`, `scouting.test.mjs`, `recon.test.mjs` |

## UI systems

| | |
|---|---|
| Status | Implemented IMGUI. No UI Toolkit / uGUI game HUD found. |
| Client | `PrototypeClient*.cs`, `MythInterfaceTheme`, `WorldView.DrawLabels`, `ReferenceHudLayout`, `HudSafeArea` |
| Rendering dependency | World labels are screen-space and ignore mesh bounds. |
| World V2 | Keep HUD. Add a label anchor on the prop bounds so the bridge deck can stay readable. |
| Tests | `tests/PresentationContracts/` via `scripts/run_presentation_contracts.py` |

## Save compatibility

| | |
|---|---|
| Status | Implemented ladder through schema 29. |
| Server | `world.mjs` `fromSave`, `numeric-migration.mjs`, `migrateMap` |
| World V2 | **No schema change** in the presentation prototype. |
| Tests | `numerics.test.mjs`, `storage.test.mjs` |

## Build and deployment

| | |
|---|---|
| Status | Implemented local packages. Not a production fleet. |
| Paths | `scripts/publish_task.py`, `scripts/refresh_desktop_pc.ps1`, `server/package.json` (`node index.mjs`) |
| Unity | `client/` Built-in player. Editor 6000.3.0f1 was used for the visual-review build. |
| World V2 | Same player, new flag. No second product name. |
| Tests | `linux-package.test.mjs`, publish plan in `scripts/publish-tests.json` |

## Automated testing (map)

| Layer | Where |
|---|---|
| Server rules | `server/*.test.mjs` (node:test) |
| Presentation contracts | `tests/PresentationContracts/*.cs` |
| Timber Road art wiring | `scripts/check_timber_road_sprites.py`, `check_timber_road_terrain.py`, `check_timber_road_encore_sites.py` |
| Research gate | `scripts/check_parity.py`, `scripts/check_rok_contract.py` |
| Publish | `python -X utf8 scripts/publish_task.py` |

These tests do not certify the Valley painting. Visual acceptance is [07-VISUAL-ACCEPTANCE.md](07-VISUAL-ACCEPTANCE.md).

## Additional systems found

| System | Files | World V2 |
|---|---|---|
| Kingdom milestones | `kingdom.mjs` | Keep |
| Season / events / activity | `season.mjs`, `events.mjs`, `activity.mjs` | Keep |
| Forsaken camps | `forsaken.mjs`, `forsaken-population.mjs` | Keep rules. Population patrol is reference-scale gated. Not this phase. |
| Reference QA cities | `reference-city.mjs`, `qa-reference-*.mjs` | Do not treat as the live world authority |
| Power / rankings | `power.mjs` | Independent |
| Findings / ruins | `findings.mjs` | Adapter if a ruin is drawn in the valley |
| Telemetry | `telemetry.mjs` | Optional. It does not record FPS. |
| Minimap | `MinimapGeometry.cs`, fog minimap texture | Must keep using explored cells |
| March occlusion fade | `MarchOcclusionFade.cs` | Reuse only if props stay billboards |
| City diorama camera | `CityDiorama.cs` | Stays a separate view |

## Rendering coupling summary

```mermaid
flowchart LR
  server[Server snapshot x z route explored cells]
  worldView[WorldView]
  scenic[Timber Road scenic polylines]
  ridges[Province ridges from server AABBs]
  server --> worldView
  scenic --> worldView
  server --> ridges
  ridges --> worldView
```

The failure mode is two geometries in one view: server topology and a painted valley that was not authored as that topology.
