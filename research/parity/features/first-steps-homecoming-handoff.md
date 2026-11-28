# First Steps homecoming and campaign handoff guidance

## Scope and policy exemption

Presentation bug-fix under the research-first exemption. Continues the First
Steps guidance repairs on `f00b7f907bb5175e757c859cd89124e17f5dbb86`. No new
objective, reward, fog permission, route rule, schema, migration, or numerical
balance change. Server remains the sole progress and reward authority.

## Problem

After the first march returns, after cargo delivery, and at the Citadel→campaign
handoff, the player could not reliably tell:

1. what the march brought home (report credit),
2. what to do next,
3. how to reach the next campaign objective.

The countdown, Reports archive, GatheringHint, and First Steps strip already
existed; the persistent hint after panel close and at handoff stayed generic.

## Expected behavior (before code)

- Latest non-empty CoreReport resources surface as `OutcomeSummary.Credited` in
  First Steps outcome/return hints and in campaign continue copy.
- Handoff names the next campaign task title and reuses GatheringHint / Claim.
- Returning with `canClaim` keeps Claim and names the delivered credit.
- Citadel upgrade still shows the existing construction countdown.
- Closing Reports or restarting mid-march / mid-upgrade resumes the same stage
  with the same credit/next-objective copy (flags stay local; progress stays server).

## Implementation status

IMPLEMENTED and natively verified 2026-11-28. Paths: `FirstSessionGuide.cs`,
`PrototypeClient.Feel.cs`, `PrototypeClient.Interface.cs`, `FeelContracts.cs`.
Evidence: `docs/qa/FIRST_STEPS_HOMECOMING_HANDOFF_20261128.md`.
