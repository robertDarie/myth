# Implementation roadmap

Phase 0 is this audit. No gameplay code ships with it. Later phases start only after the owner reads these documents. Visual approval stays withheld until a gameplay capture passes [07-VISUAL-ACCEPTANCE.md](07-VISUAL-ACCEPTANCE.md).

```mermaid
flowchart LR
  p0[Phase 0 audit]
  p1[Phase 1 valley prototype]
  gate{Owner accepts captures}
  p2[Phase 2 route agreement]
  p3[Phase 3 more regions]
  p0 --> p1 --> gate
  gate -->|yes| p2 --> p3
  gate -->|no| hold[Legacy WorldView stays default]
```

## Phase 1 — feasibility prototype

**First implementation milestone.**

- Add `WorldV2` behind `--thrones-world-v2`, default off.
- One valley chunk, one river ribbon, reused citadel, mill, olive, cypress, and forest sprites.
- Deck rectangle and a log that says whether `army.route` enters it.
- No server change, no schema change, no URP install, no paid art.
- Acceptance set in `07`.
- Stop if texel density or the deck test fails.

## Phase 2 — route and placement agreement

Only if the owner wants the painted road to be the legal road.

- Server waypoints or pass data so the authoritative polyline enters the published deck.
- Tests in the existing navigation and military-route suites.
- Wood-node coordinates must match the mill the player gathers.
- This is the first phase that can change gameplay. It needs the research-first note if numbers or march rules change. A coordinate move of an existing node is still a behavior change and gets tests.

## Phase 3 — presentation expansion

- Replace province ridges and the 1024² atlas **inside** regions that have chunks.
- Soft fog sampling with the same cell authority.
- Label layout that avoids decks.
- Other cultures’ cities only after the Greek valley is accepted.
- URP, if ever, is its own project with a package diff and a shader port plan. It is not implied by phase 1.

## Explicitly out of scope

- Commanders and NPCs.
- Production deployment and desktop package behavior beyond the normal publish script.
- Rewriting historical QA docs that still mention `C:\Users\rober\Documents\GitHub\myth`.
- Deleting the legacy renderer.

## Path check after the disk move

Checked while writing this audit:

| Check | Result |
|---|---|
| Git root | `D:\GitHub\myth` |
| `origin/main` at audit start | `3739bc00e656626c97ffe893b67fde1d8e167782` |
| `ProjectSettings` product | Thrones of Myth. No C: path in `ProjectSettings.asset`. |
| Render pipeline asset | None (`m_CustomRenderPipeline` fileID 0). |
| Packages | No URP package in `Packages/manifest.json`. |
| Older docs | Some QA notes still say `C:\Users\rober\Documents\GitHub\myth`. They are history. This audit does not edit them. |
| `C:\Users\rober\Documents\GitHub\myth` | Empty locked stub from the move. Not the working tree. |

## Publication of this phase

Documentation only. `scripts/publish_task.py --push` still runs the research gate and the publish-test list. Gameplay paths should stay at zero.
