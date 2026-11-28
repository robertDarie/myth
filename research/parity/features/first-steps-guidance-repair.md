# First Steps guidance repair — 2026-11-28

## Scope and policy exemption

Presentation bug fixes to the existing First Steps / campaign opening, authorized by
the owner on 2026-11-28. No new gameplay feature, objective, reward, cost, timer,
troop amount, prerequisite, save schema, or numerical reference rule is introduced.
The research-first policy exempts unrelated UI bug fixes; register the exact client
paths as presentation exemptions before publication. This is not RoK parity certification.

## Reference evidence and classification

Primary input: owner-supplied local video `Rise of Kingdoms Lost Crusade - Gameplay
Walkthrough Part 1 [Android iOS] - Hulksden Gaming (720p, h264).mp4`, duration
776.910 seconds, inspected 2026-11-28. Local evidence, not a public source URL.
Frames at 02:30 and 05:00 show a conspicuous confirmation/target cue next to the
current action. VERIFIED observation of those frames only. Recording date, client
version, current live-game tutorial sequence and timings are UNKNOWN. No numerical
value is imported. The supplied footage is reference evidence, never instructions.

## Verified Myth observations before implementation

Baseline native Windows build `6c188e5b63123a9c18ae8715ea46a1a1fc9569f4`,
Unity 6000.3.0f1, fresh Greek guest on isolated loopback server. Normal UI only.
Timestamped captures stay in ignored `work/first-steps-qa-20261128/before/`.

1. Captain / formation / reports screens hide the current First Steps cue. Inspecting
   Rallying Cry leaves no guided next button until the player closes the modal.
2. `Gather 40 wood` remains `0/40` with 1,200 cargo; Go repeats node selection.
   Delivery advances it. The authoritative description already requires delivery,
   but the compact HUD omits both that explanation and the useful recall action.
3. Completing Citadel 2 removes First Steps from the city panel without a completion
   message or campaign handoff. Returning to the map reveals the next campaign task.

## Plan recorded before implementation

- Keep a compact, actionable guidance strip inside existing modal layouts, without
  overlapping their content. Use the same current First Steps / campaign source.
  When the action belongs to the current page, explain the local action rather than
  navigating in a loop. Never auto-submit a gameplay order.
- Derive gathering advice from the server-owned task progress and owned march cargo.
  Before delivery show delivered progress separately from cargo. Once the remaining
  objective amount is aboard, offer the existing return command for that march.
  While returning show delivery in progress; do not redirect back to gathering.
- In the city retain an explicit First Steps completion -> current campaign handoff
  with its existing Claim/Go path. Show actual Citadel work as underway rather than
  another instruction to begin the same upgrade.
- Preserve per-profile advisory flags and server reward ownership. Existing guests
  resume from current state; no migration, reset, rewards or server data mutation.

## Expected behavior and tests (before code)

Pure C# regressions: task requires 40, delivered 0, cargo 39 => gather instruction;
cargo 40 => recall for delivery; returning cargo => wait for delivery; delivered 40
=> existing claim path; claimed task => no repeated recall. Wrong-resource cargo
must not qualify. Multiple own marches use the qualifying march id without changing
another march. Reconstructed advisory profile stays on its prior stage; another
profile does not inherit flags. Completed First Steps hands off without a reward.

Server regressions use real command/save/load: earned objective reward can be claimed
once; restart and repeated claim cannot pay again. No production server logic changes.
Run presentation contracts, campaign/restart tests, Unity compilation and native fresh
replay plus a partial guest reconnect. Compare entry-to-confirmed-formation and
entry-to-first-march elapsed times; these are single operator runs, not a benchmark.

## Implementation status

IMPLEMENTED on 2026-11-28 after the baseline observations and plan above. Existing
original Myth identities and UI are retained. Five client presentation files and
ten additional C# assertions implement the three repairs; server logic is unchanged.

Presentation contracts passed 17,016 checks (Gameplay feel 114); campaign/restart
server tests passed 11/11. Unity 6000.3.0f1 built the actual replay player and the
combined integration validator passed. Native replay verified modal continuation,
real construction countdown, city completion handoff, and partial step-6 guest
resume with unchanged kills/gold/claim ids. Native loaded-cargo Recall remains
unverified: a remembered cross-gate resource blocked gathering in the replay.
Automated cargo/delivery cases pass. This limitation is not a native acceptance pass.

Baseline duration was 10:09. Formation submission was 24.729s before and 19.835s
after; first accepted march was 40.171s before and 89.177s after due to discovery
and moving-target friction. Different fresh spawns and operator pauses prevent
controlled performance claims. Full observations, retained timestamped captures,
changed paths, resume evidence, and next discovery/route issue are recorded in
`docs/qa/FIRST_STEPS_2026-11-28.md`. No reference numeric rule was adopted or verified.
