# First Steps homecoming and campaign handoff — native Windows, 2026-11-28

Presentation bug-fix on `f00b7f907bb5175e757c859cd89124e17f5dbb86`. No new
objective, reward, fog, gate, route, schema or migration. Server remains the sole
progress and reward authority. Reports stay the ledger; First Steps / quest HUD
only name the latest credited amounts via `OutcomeSummary.Credited`.

## Gap

After first-march victory, cargo delivery and Citadel→campaign handoff, persistent
guidance did not say what the march brought home, what to do next, or how to open
the next chronicle objective once First Steps ended.

## Repair

- `LatestCredit` / `MarchHomeHint` / `CampaignContinueHint` on First Steps and the
  quest HUD (always when intro is null).
- Reuses construction countdown, GatheringHint, Reports and Claim / Continue
  campaign actions. No new reward grant.

## Native evidence (`dist/WindowsHomecomingQA`, footer `f00b7f90 · modified sources`)

Isolated playtest ports **61882** (Homecoming Guest) and **61883** (Fresh Handoff).
Unity **6000.3.0f1**, protocol **17**, version **0.45.0**.

| Check | Result |
| --- | --- |
| Victory credit on First Steps 6/7 | PASS — Credited · 2000 wood (Guest) / 1500 stone (Fresh) |
| Panel close keeps credit + Recall | PASS |
| Mid-return restart → Citadel 8/8 | PASS |
| Citadel countdown copy | PASS — “Citadel upgrade underway · Ns remaining” |
| Mid-upgrade restart | Upgrade finished during downtime; landed on handoff |
| Handoff names Gather 40 wood + credit | PASS |
| Cargo delivery → Claim ready | PASS — Credited · 240 wood · Objective ready · Claim |
| Already-complete after restart | PASS — Claim retained, credit retained |
| Fresh guest through handoff | PASS — Credited · 1500 stone · Next · Gather 40 wood |

Captures under [evidence/homecoming-handoff-20261128/](evidence/homecoming-handoff-20261128/).

## Friction remaining

- Small HUD **Report** / **March & attack** clicks stay flaky under computer-use;
  API / panel-title clicks were used when the primary button missed.
- Nearby wood can stay fog-hidden until scouts reveal; gather guidance is correct
  once a wood site is visible.
- Citadel level-1→2 is only ~20s, so a mid-upgrade restart often completes before
  the client is back online.

## Contracts

Presentation contracts include `HomecomingGuidance` (+7 feel checks). Publication
plan commands are recorded in `docs/development-report.md`.
