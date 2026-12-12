# World V2 — executive summary

**Phase:** 0, architecture and feasibility audit only.  
**Baseline:** `3739bc00e656626c97ffe893b67fde1d8e167782` on `origin/main`.  
**Owner visual approval:** withheld. The independent review verdict remains **NEEDS FIXES**.  
**This document does not approve a renderer, a balance change, or a parity claim.**

## Decision requested

Keep the authoritative game (accounts, economy, marches, combat, fog, saves) and replace only the world **presentation** layer. The approved Valley painting is the quality target for the first region. Implementation waits for owner review of this audit and of a later gameplay capture.

## Recommendation

**Option D — hybrid: chunked painted terrain plus the existing illustrated props.**

Do not spend the next milestone on another pass over the single 1024×1024 ground atlas. That atlas is the density ceiling of the current look. Do not migrate the project to URP as part of the first valley. The client is Built-in / Gamma, with no Universal Render Pipeline package installed.

Build an isolated World V2 scene behind a default-off flag. The current `WorldView` stays runnable. The first playable slice is one valley whose city gate, road, bridge, and timber mill agree with server positions. A painted bridge that the authoritative route does not cross cannot be presented as a deck crossing.

## Why the current picture fails

Confirmed from source plus the published review stills:

- One RGB24 atlas covers the whole 256×256 map. At normal zoom (orthographic size 14, 1600×900) that is about **4 ground texels per world unit** and about **8 screen pixels per ground texel**.
- Roads are a narrow band inside that atlas, so they disappear at gameplay zoom.
- Meadow color is pushed by bright procedural tints and Built-in `_DETAIL_MULX2` before it is shown.
- The river is overlapping quads (`length + 0.95`). The review still shows dark joins. Fresh import rewrites river wrap/mips; that causal link is **not isolated**.
- Resource nodes still receive a `CityTerrace` pad. The timber yard still adds an `ApronEarth` box.
- Province borders are a wall piece every 4 world units. The painted river crosses the z=40 province edge. Those are different systems occupying the same ground.
- The stone bridge is scenery at about `(33, 33)`. Authoritative passes are short corridors on province borders (x=40 and z=40 near the start). Marches follow server coordinates. Nothing steers them onto the deck.
- Exploration fog is a point-sampled 4-unit grid. Edges are hard by construction.
- Labels are IMGUI projections and cover the bridge in the review captures.

## What must not be rewritten

Server simulation, schema 29, protocol 17, navigation, combat, economy, and save migration stay authoritative. World V2 reads snapshots and draws them. It does not own troop counts, node depletion, or pass access.

## First implementation milestone

A valley feasibility prototype, flag `--thrones-world-v2`, one region, no server change:

1. Chunk terrain at a stated texel density (target at least 1 ground texel per screen pixel at orthographic size 14, 1600×900).
2. One continuous river mesh and a bridge whose deck footprint is published.
3. Reuse Greek citadel, timber mill, olive, cypress, and forest cutouts where they still read.
4. A march ghost that follows the **server** polyline and reports whether that polyline enters the deck footprint.
5. Side-by-side captures against the Valley painting at 1600×900 and 1920×1080, HUD on and off.

Owner approval of those captures is the gate. It is not implied by this audit.

## Repository path check

The live checkout for this audit is `D:\GitHub\myth`. `git rev-parse --show-toplevel` and `origin/main` are that tree. Unity `productName` is “Thrones of Myth”; `ProjectSettings` does not store the old `C:\Users\rober\Documents\GitHub\myth` path. Older QA notes under `docs/qa/` still mention that C: path as history. They were not rewritten in this phase.

## Documents

| Doc | Contents |
|---|---|
| [01-EXISTING-FEATURE-INVENTORY.md](01-EXISTING-FEATURE-INVENTORY.md) | Client/server inventory and reuse |
| [02-RENDERING-ROOT-CAUSES.md](02-RENDERING-ROOT-CAUSES.md) | Classified visual findings |
| [03-ARCHITECTURE-COMPARISON.md](03-ARCHITECTURE-COMPARISON.md) | Options A–D |
| [04-PROPOSED-ARCHITECTURE.md](04-PROPOSED-ARCHITECTURE.md) | Isolated presentation layer |
| [05-PLAYABLE-VALLEY-DESIGN.md](05-PLAYABLE-VALLEY-DESIGN.md) | First region |
| [06-ASSET-REUSE-AND-PRODUCTION.md](06-ASSET-REUSE-AND-PRODUCTION.md) | What to keep and what to paint |
| [07-VISUAL-ACCEPTANCE.md](07-VISUAL-ACCEPTANCE.md) | Capture procedure |
| [08-IMPLEMENTATION-ROADMAP.md](08-IMPLEMENTATION-ROADMAP.md) | Milestones after approval |
