# First-march target recovery — native Windows QA, 2026-11-28

Combined the useful pending work from both agents after the owner paused Cursor.
Started from `b3241d0b673dcb48798168143922047c64383fa7` on main. No server
production mechanic, numerical balance, fog permission, gate ownership, reward,
save schema, or migration changed. Zero paid service calls.

## Repair and authority trace

- Existing First Steps / campaign guidance ranked targets by distance and level.
  Discovery snapshots also contain remembered landmarks, so being on the map
  did not mean the selected army had a legal route.
- `server/marches.mjs` previews and commands use `route()` from navigation.mjs,
  with ownership, recovery, deployment-slot and encounter checks. Scouting may
  cross a physical route that is still unavailable to military marches. Discovery
  never grants a gate. Those production rules remain unchanged.
- Guidance now ranks only snapshot-known candidates, checks the existing read-only
  `/march-preview`, skips denied candidates, and focuses an authorized target.
  With no eligible opening camp it may use the existing Forsaken Search and its
  unchanged cooldown/search-pin behavior. Clicking guidance never sends a march.
- Primary March buttons and right-click actions use the same preflight/recovery
  path. A definitive attack/gather command rejection also offers Find reachable.
  A removed selection explains that the target moved or became unavailable.
- Guide coroutines bind to the initiating player, server and march; finally cleanup
  releases their busy state. Profile changes invalidate pending suggestions and
  previews. Existing authority remains responsible for the final command decision.
- Remembered resource cards permit the server's existing march-to-last-survey
  action, without showing hidden current stock. The guidance warns stock may have
  changed. Completed First Steps no longer hides later cargo-delivery guidance.

## Build and isolation

Actual Unity **6000.3.0f1** batch build:
`dist/WindowsFirstMarchCombinedQA/Game/ThronesOfMyth.exe`, version **0.45.0**,
protocol **17**. Manifest base is b3241d0b and correctly says modified sources;
the gameplay script edits in this publication were included in the final build.
Subsequent edits were tests/docs/current evidence. No Unity Editor UI was used.

Two separate, initially empty worlds used ports **61870** and **61871**. Before
launching each player the launcher verified health, listener PID and the intended
save path. Greek guests joined through the normal entry UI. No progression grants,
API gameplay commands, fabricated march orders or time advances were used in these
two fresh runs. Real saves were not used. QA players and task-owned servers were
closed after testing.

The earlier overlapping-port attempt described in CONCURRENT_REVIEW.md is **invalid
native evidence** and is excluded. Two fixture startup failures were also excluded;
the fixture was corrected and passed the production save validator before play.

## Two fresh layouts

Measured from clicking Enter your kingdom to the first visibly accepted attack:

- **A: 33.758s**, home **(170.358, 220.471)**. Initial map showed a higher-level
  camp and wood but no eligible level-one target. Show used existing search, selected
  an authorized sighting, and the primary March & attack button succeeded.
  [Accepted march A](evidence/first-march-20261128/a02-first-march-click.webp).
- **B: 37.350s**, home **(36.712, 205.905)**. Different initial resource/terrain
  arrangement, with wood and stone. Show again found a legal level-one sighting;
  primary March & attack succeeded. Approaching and real combat were observed.
  [Accepted march B](evidence/first-march-20261128/b02-first-march-accepted.webp).

**Zero rejected march orders in either fresh run.** Guidance/search and preview
requests are separate from march orders. A later automatic preview of A's defeated
camp reported unavailable on reconnect; it did not issue or reject another attack.
Timings include operator/capture overhead and are two observations, not a benchmark.
The prior 89.177s replay had a different layout and is not a controlled comparison.

## Actual loaded-cargo Recall, delivery and restart

A won one real battle, reviewed its report, recalled, recovered and upgraded the
Citadel through its normal UI. Continue campaign selected a reachable Grove.
The primary Gather button was accepted. The HUD showed cargo aboard while delivered
progress remained zero, then offered Recall.

Clicked the **quest HUD Recall** (not an API or hidden QA control). At acceptance,
the march carried **1,440 wood**, trip `9e08eb46-e312-4f27-890a-d4940d9374f2`.
It changed to Returning, and the HUD explicitly said progress would advance at home.
At arrival:

- cargo cleared to zero;
- delivered wood metric advanced from **0 to 1,440**;
- exactly **one** Delivered report with that trip ID recorded **1,440 wood**;
- the objective became **40/40 READY**;
- stockpile increased by cargo plus normal passive production, so stockpile alone
  was not used as an exact delivery measurement.

[Loaded cargo](evidence/first-march-20261128/a08-loaded-cargo.webp),
[HUD Recall accepted](evidence/first-march-20261128/a09-hud-recall.webp),
[arrival](evidence/first-march-20261128/a10-delivery-arrived.webp).

Claimed the wood objective once: **40 food + 20 gold**, gold **1925 → 1945**.
Then closed the player, stopped its server, and restarted the same isolated saved
world. Normal guest entry resumed on Gather food. Gold stayed **1945**, claimed ids
remained `[gather-wood]`, delivered wood stayed **1440**, and the same single delivery
report remained. The campaign page showed the wood reward disabled as **Claimed**.
[Post-restart claimed state](evidence/first-march-20261128/a14-reward-stays-claimed.webp).
No repeat claim was submitted through a disabled control; authoritative repeat-claim
refusal is covered by the passing server regressions.

Earlier, the player was closed at partial tutorial step 6 and re-entered the same
guest. Step 6 resumed; player id, kills, gold and report ids were unchanged. Review →
Recall → city upgrade then completed normally.
[Resumed tutorial](evidence/first-march-20261128/a05-resumed-step6.webp).

## No candidate and sealed-gate recovery

In the unmodified A run, food Go had no known valid target. It opened Scouts &
discovery, said to scout near home and retry, and exposed the normal Auto explore
control. Continue campaign remained available. It sent no march. Food acquisition
itself was not completed in this run.
[No-known-target recovery](evidence/first-march-20261128/a12-no-known-food.webp).

A separate **explicit memory fixture** copied A's post-claim world. It added two
historical food observations, cleared scouts and disabled auto-exploration. It did
not move the city, nodes, gates or army, and granted no progression/rewards. Food was
used because wood was already claimed; this exercises the same resource route rule.

The nearer remembered field at **(53,211)** was across a sealed boundary (distance
117.739); the farther field at **(117,115)** was authorized (distance 118.200).
Selecting the blocked field displayed the existing server denial. Clicking its
primary March button revalidated it and explained the sealed pass plus Find
reachable; the army did not deploy. This was a **denied preflight**, not a rejected
paid/issued march. Find reachable skipped it, selected the farther last-survey field,
warned that stock might have changed, and a subsequent primary March was accepted.
Arrival and actual gathering at that recovered target were observed.

[Primary-button denial/recovery](evidence/first-march-20261128/f01-primary-button-recovery.webp),
[farther target selected](evidence/first-march-20261128/f02-farther-reachable-selected.webp),
[recovered march accepted](evidence/first-march-20261128/f03-recovered-march-accepted.webp).

## Validation, artifacts and limits

- C# presentation suite: **17,031 passed**, including 14 guided-target checks and
  115 Gameplay feel checks.
- Focused route/chapters/first-session tests: **15 passed**.
- Actual final Windows build and `CombinedIntegrationReview.Validate`: succeeded.
  Current Unity source fingerprint and affected runtime bindings refreshed; historical
  native evidence was not rebound to this change.
- Required full publication run: `python -X utf8 scripts/publish_task.py --push`;
  local output is `work/first-march-qa-20261128/publication.log`. Final outcome and
  verified origin/main SHA are in the task response.

Sanitized [native measurements and delivery proof](evidence/first-march-20261128/native-results.json)
and [UTC capture timestamps](evidence/first-march-20261128/timestamps.json) are retained.
These are timestamped captures, not continuous video. Raw saves, disposable session
credentials, logs and built players stay ignored under work/ and dist/.

A naturally disappearing moving camp and an intentionally timed profile/march switch
during an in-flight preview were not forced in native play. Those cleanup/recovery
paths were repaired and compiled; native claims above are limited to what was
actually exercised. Next useful QA is those races plus no-target scouting through
to a newly discovered, gatherable food site at smaller UI sizes.
