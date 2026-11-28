# First Steps native Windows replay — 2026-11-28

Three presentation repairs were implemented without changing server mechanics,
costs, rewards, timers, objectives, save schema, or Myth's opening identities.
This is a bounded agent-operated usability pass, not reference parity certification.

## What was played

Baseline: published `6c188e5b63123a9c18ae8715ea46a1a1fc9569f4`,
`dist/WindowsVisualPolish/Game/ThronesOfMyth.exe`. Fresh Greek guest on isolated
loopback server 61158, separate ignored save. Normal UI from joining through
formation, first attack/victory, report, recall, Citadel 2, wood delivery/claim,
and searching for food. Baseline lasted **609.228 seconds (10:09)** after Join.

Replay: Unity **6000.3.0f1**, version **0.45.0**, protocol **17**,
`dist/WindowsFirstStepsQA/Game/ThronesOfMyth.exe`, same base plus the five client
source repairs described below (manifest correctly records modified sources).
Fresh guest on isolated server 61159. Both servers and players were closed after
testing. Real saves were not reset or edited. No fixture progression grants,
API gameplay commands, simulated ticks, or paid services were used.

Evidence is timestamped window captures, **not a continuous video recording**.
The full local timeline and originals are in ignored
`work/first-steps-qa-20261128/`; eight compressed captures are retained alongside
[their UTC timestamps](evidence/first-steps-20261128/timestamps.json).

## Hesitations, repair, and observed result

1. **Losing the next action in menus.** Opening the Captain hid First Steps;
   continuing required closing the page and finding the quest again. Added an
   actionable strip to existing modal layouts, reserving its own space. Replay
   Captain → Prepare march → formation confirmation worked without closing the
   Captain page. The formation strip says to confirm below; it never submits an
   order automatically. Victory report also kept Recall available.
   [Before](evidence/first-steps-20261128/before-captain.webp) /
   [after](evidence/first-steps-20261128/after-captain.webp).
2. **Gathering appeared not to advance.** Baseline showed `0/40 wood` while the
   march carried 1,200; Go selected the node again. Manual recall delivered cargo,
   advanced the task, and allowed one claim. The HUD now explains that only
   delivered cargo counts, names qualifying cargo, and offers the existing Recall
   command for that owned march. Returning cargo says to wait for delivery.
   Replay visibly showed the new delivery instruction. **Native Recall with loaded
   cargo was not exercised in the repaired player:** Go chose a remembered Grove
   beyond a sealed gate and the route was refused. Cargo thresholds, wrong-resource
   exclusion, returning state, and completed/claimed cases passed C# regressions.
   [Baseline cargo](evidence/first-steps-20261128/before-cargo.webp) /
   [replay instruction and route blocker](evidence/first-steps-20261128/after-gather-route.webp).
3. **Citadel success lost the objective.** Baseline Citadel 2 removed the guide
   without a completion message or next action. Replay showed the real builder
   countdown, then `FIRST STEPS COMPLETE`, `Gather 40 wood`, and `Continue campaign`
   inside the city. That button opened the resource objective on the map.
   [Before](evidence/first-steps-20261128/before-citadel.webp) /
   [countdown](evidence/first-steps-20261128/after-countdown.webp) /
   [handoff](evidence/first-steps-20261128/after-handoff.webp).

## Before / after times

Measured from clicking Join, using wall-clock capture timestamps:

- First meaningful action, defined as **submitting the starting formation**:
  **24.729s → 19.835s**. Replay acceptance was visibly confirmed at 25.517s;
  submission timing is not a server acknowledgement latency measurement.
- First accepted attack march: **40.171s → 89.177s**. This got slower. The replay
  spawn first revealed a level-4 camp, required scouting for level 1, and lost a
  moving target before the first attempt could issue. The existing Forsaken Search
  then found a legal target and the march was accepted. The capture named
  `after/09-first-march` is an unsuccessful attempt, not the accepted march;
  `after/13-first-accepted-march` is the actual accepted order.

These are two single-operator fresh profiles with different world/spawn states,
operator learning, capture overhead, and pauses for inspection. They establish
observed interactions, not a controlled speedup or a 10-tester acceptance result.

## Existing guest resume and rewards

Closed the repaired player at step 6 after one victory, before reviewing its report.
Relaunched against the same isolated server/save and entered through the normal
guest UI. It resumed at step 6, then report → Recall → Citadel upgrade worked.
No repeated formation or new guest onboarding was required.
[Resumed state](evidence/first-steps-20261128/after-resume.webp).

Read-only save comparison: same player, kills **1 → 1**, gold **1000 → 1000**,
claimed objective ids **[] → []**. The single report still showed its original
2,000 wood reward; wood also accrues passively, so its total was not treated as an
exact duplication check. Native resume did not exercise an already-claimed
campaign reward. Server restart/repeated-claim regressions cover that case and
passed without modifying server logic.

## Validation and changed paths

- Presentation contracts: **17,016 passed**, including **114 Gameplay feel** checks.
- `node --test server/chapters.test.mjs server/first-session.test.mjs`: **11 passed**
  outside the restricted loopback sandbox, including saved claim/restart behavior.
- Unity Windows player build: succeeded; actual native replay used that output.
- Unity `CombinedIntegrationReview.Validate`: exit 0; tracked current evidence
  refreshed for the changed client fingerprint.
- First publication run stopped on stale current runtime source hashes for
  CityExperience and Interface. Refreshed only those two current bindings after
  the actual Unity compilation and native replay above; historical native proof
  remains unchanged. The standalone combined evidence checker then passed.
- Full publication checks run through the required guarded publisher; its log is
  local at `work/first-steps-qa-20261128/publication.log`. Publication outcome and
  verified remote commit are reported in the task response.

Runtime edits: `FirstSessionGuide.cs`, `PrototypeClient.Feel.cs`,
`PrototypeClient.Interface.cs`, `PrototypeClient.CityExperience.cs`, and
`PrototypeClient.Campaign.cs` under `client/Assets/ThronesOfMyth/Scripts/`.
Regression edits: `tests/PresentationContracts/FeelContracts.cs`. Policy exemption
and pre-code plan: `research/parity/registry.json` and
`research/parity/features/first-steps-guidance-repair.md`. Backlog, coverage,
development report, and the evidence files document this bounded pass.

## Next issue

Make guided targets reliably actionable under the existing visibility and gate
rules. First-camp guidance can lose a moving target; gathering Go can choose an
unreachable remembered node, while auto-exploration makes Scout to refresh fail
with a busy-scout message. Baseline food stayed stuck during menu searching, and
the fresh replay hit the sealed-gate version. Next pass should test authorized
target selection and scout recovery without changing fog, gates, rewards, or
movement balance. Then exercise repaired loaded-cargo Recall natively, restart
after an actual campaign claim, and repeat at smaller UI sizes.
