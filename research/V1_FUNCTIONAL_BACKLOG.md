# V1 functional backlog

## Erebos V5.1 finish — 2026-12-15

Not a gameplay feature and not RoK parity. The seam, the bank halos, the four bridge marches, and the cast card were repaired inside the existing three-flag review. The march, the awards, Mana, and Aether are unchanged. The Iron Gate wall remains an open art gap. Owner visual approval is pending. Evidence: `docs/qa/evidence/erebos-v5-1/finish/`.

## Erebos V5.1 offline visual candidate — 2026-12-15

Not a gameplay feature and not RoK parity. The candidate runs only with `--thrones-erebos-review`, `--thrones-erebos-v5`, and `--thrones-erebos-v5-1`. It does not change the authoritative map, server rules, saves, Mana, or Aether. V4 and V5 remain the comparison controls. Owner visual approval is pending. Evidence: `docs/qa/evidence/erebos-v5-1/`.

## Erebos V5 offline visual candidate — 2026-12-15

Not a gameplay feature and not RoK parity. The candidate runs only with both `--thrones-erebos-review` and `--thrones-erebos-v5`. It does not change the authoritative map, server rules, saves, Mana, or Aether. V4 remains the comparison control. Owner visual approval is pending. Evidence: `docs/qa/evidence/erebos-v5/`.

## Erebos V4 offline visual review — 2026-12-15

Not a gameplay feature and not RoK parity. Opt-in `--thrones-erebos-review`. Live animation, articulated soldiers, and automatic Rage / Solar Fury are confined to the offline fixture. The authoritative map, server rules, saves, Mana, and Aether are unchanged. Owner visual approval is withheld. Evidence: `docs/qa/evidence/erebos-v4/`.

## Timber Road Phase 2–3 painted art — 2026-12-09 / 2026-12-11

Opt-in `--thrones-timber-road-world` only. Owned albedo atlases under `Resources/Art/TimberRoad`, extracted 2.5D cutout sprites via `TimberRoadSprites` from native **1536×1024** Atlas 01, and Phase 3 hand-painted terrain from **1254×1254** Atlas 02 (`SunlitMeadow`/`WildflowerMeadow`/`GoldenDirtRoad`/`RockyRoadside`) baked into the realm ground with wildflower blotches and rocky shoulders. Capacity-% cargo stacks, orthographic occlusion fade, hoist-below-boom motion, dual-march harness. No Meshy spend. Server authority unchanged. Visual acceptance vs `Valley.png` remains **open** — interactive review deferred. Evidence: `docs/qa/evidence/timber-road-world/`. Scope: `docs/qa/TIMBER_ROAD_20261209.md`.

## Premium presentation polish — 2026-12-06 (verification through 2026-12-09)

Owner-directed presentation/rendering implementation is verified on published baseline `06c324e`; final publication is pending. Original Myth culture silhouettes, the painted palette and Built-in/Gamma rendering remain. Server prices, timers, rewards, combat, fog/access authority, protocol 17 and save formats are unchanged. No paid art services are used. Existing unrelated texture metadata/ProjectSettings and the original source save are preserved.

Unity 6000.3.0f1 passed 12 source-bound assertions across 21 inputs for the final font-measured formation/strict-capture build (latest actual review 2026-12-09 11:15:23.981 UTC after property-preserving asset whitespace cleanup): finite DTO field preservation, scenery conservation/state/idempotence/fallback, texture sampling, persisted mapped-material states and preview isolation. The fixture verifies all 50 live server formation fields. Native city/world/commander views were inspected, and the final city inspector supports picking, scroll zoom and Home/Fit with camera controls clear of the World Switch. A normal copied-save Citadel 1 → 2 job showed working/completed feedback and survived server restart with Citadel 2, stone 110, gold 925 and no active job; existing legacy progression is retained.

Stationary 1600×900 Ultra samples from the build with the city camera fix on i5-11400 / GTX 1080 each record 600 intervals after 12 seconds of warm-up: World average 6.944530 ms / p95 6.951552 ms / max 6.959892 ms; City average 6.944509 ms / p95 6.951849 ms / max 6.959999 ms, with actual city RenderTexture 2× MSAA. Both have zero sample warnings/errors and stable focus/page/configuration. These short vSync-paced observations are not isolated CPU/GPU timings, a before/after speedup or busy-battle/device acceptance. The 107-command publication plan passed for that build; subjective frame scores and limits are recorded. Compact native input passes at 852×393 with simulated 44-pixel left/right cutouts: entry options scroll into reach, resource rows remain readable, covered controls stay inactive and + closes the popover. This is a desktop simulation; physical Android remains unverified. The earlier capture helper could accept passive wood income after recalling before positive cargo; its preliminary PASS is excluded as delivery proof. The strict helper passed copied-save replays on ports 8131 and 8132: positive cargo 80, a new matching Delivered report for 80 food, zero active marches and all 900 selected infantry restored. The final desktop replay excluded two prior delivery IDs; older reports cannot satisfy the check. All five historical captures were byte-restored; nine checker test groups exercise 76 invalid proof cases. The final desktop and compact formation frames show the font-measured footer inside the body, unobstructed action row and one-line ALL READY label. The final build exited 0 with a 667,648-byte player and 534,409,700-byte client ZIP. The original QA profile name and four application display preferences are restored without changing session credentials; owned QA clients are absent and temporary ports 8130/8131/8132 are closed. The source save remains hash-identical. All 108 required publication commands passed on 2026-12-09, with 514 server tests passed and the same five platform-fixture skips; every required command ran. The actual Unity and current evidence validators passed again after whitespace-only asset cleanup. Only the scoped commit/push and confirmed remote SHA remain pending. Broader authored-art, device, crowd and performance acceptance stays open. Detailed evidence: [PREMIUM_POLISH_20261206.md](../docs/qa/PREMIUM_POLISH_20261206.md).

## Reference target-first interaction - 2026-12-01

Search -> target -> dispatch -> formation -> authoritative March; native two-spawn
attack/gather, loaded Recall once-only delivery, dissolve/reform, partial resume and
three display sizes exercised. New controls preserve existing server semantics.
See docs/qa/overnight-ui/CHECKPOINT_2.md; combined art still awaits its handoff.

## Reference HUD checkpoint - 2026-12-01

City/kingdom edge anchors, blue/gold controls and real objective/resource bindings
implemented; native 1280 city-switch/search/Escape exercised. Target-first dispatch
and combined-art validation remain pending. docs/qa/overnight-ui/CHECKPOINT_1.md.
No mechanical or numerical change.

## First Steps homecoming and campaign handoff — 2026-11-28

After first-march return, cargo delivery and Citadel→campaign handoff, First Steps
and the quest HUD name what Reports credited, what to do next, and how to open the
next chronicle objective (GatheringHint / Claim / Continue campaign). Reuses the
existing countdown and Reports ledger. Native fresh-guest evidence:
`docs/qa/FIRST_STEPS_HOMECOMING_HANDOFF_20261128.md`. No balance/reward/schema change.

## First Steps clear next-action — 2026-11-28

Discover your city no longer auto-completes on city entry. First Steps buttons name
the exact next click and toast the completed step plus the following title across
city, world and open menus. Native Enter→first accepted march replay recorded in
`docs/qa/FIRST_STEPS_CLEAR_ACTION_20261128.md`. No balance/reward/schema change.

## First-march target recovery — 2026-11-28

First Steps / campaign Go no longer stops on the nearest snapshot node or camp when
that target fails existing `/march-preview`. Guidance ranks known candidates, keeps
the first authorized route, explains sealed-gate and unavailable denials, and offers
Find reachable. Opening combat may reuse Forsaken Search. Remembered resources may
March & gather under the same server rules. Fog, gates, rewards and schema are
unchanged. See `research/parity/features/first-march-target-recovery.md` and the
native QA note in `docs/development-report.md`.

Sole-owner combined replay: two fresh unmodified Greek layouts accepted attacks at
33.758s / 37.350s with no rejected march orders. The native quest Recall shortcut
delivered 1440 wood once, retained one report/claim across server restart, and resumed
the partially completed opening. A separate memory fixture verified blocked primary
March preflight, explanation, Find reachable and a farther accepted gathering route.
C#17031 / focused server15 passed. Natural moving-target disappearance and timed
profile-switch races were not forced in native play. Evidence and remaining checks:
`docs/qa/FIRST_MARCH_TARGET_RECOVERY_2026-11-28.md`.

## First Steps guidance repair — 2026-11-28

Native Windows baseline (10:09) and fresh replay verified three presentation gaps:
modal pages lost the next action, gathering omitted delivery feedback, and Citadel 2
lost the campaign handoff. The guide now stays in modal layouts, gathering explains
delivered progress with a cargo-aware Recall action, and the city shows construction
progress and completion/continuation. Step-6 guest reconnect resumed without a reset;
kills, gold and claimed ids were unchanged. C# 17,016 and focused server 11/11 passed;
Unity build and integration validator passed. Native loaded-cargo Recall was blocked
in that pass by a cross-gate remembered resource; first-march target recovery addresses
that guidance gap. No balance/reward/schema change or new reference parity claim. See
`docs/qa/FIRST_STEPS_2026-11-28.md`.

## Release-candidate package — partial

The 2026-11-21 packages are stamped with `23f58ceb23fd3fa0da729e3face4445e2714305a`. Server checks and both Unity player compiles passed. Playing the new Windows executable, and playing the Linux ELF on a glibc machine, are still open. The handoff is `docs/qa/OVERNIGHT_HANDOFF_2026-11-21.md`. No reward, cost, or season-power value changed in that pass.

## Usability of daily, event and campaign screens

On 2026-11-21 the daily chest row at 1280×720 crushed each chest to a few words, so "Locked" drew as "Lock" / "ed", and the Event hub control was not a usable tab. Chapter titles at a large interface size ran off the row, leaving the last chronicle only partly visible. The layout now keeps a readable chest width, puts Event hub on the same tab grid, and wraps the six chronicle titles onto full rows. A disabled claim states why it is locked. An unscheduled event family says "Not scheduled" and has no reward button. Reward amounts, claim ids, season power and the Greek art were not changed. Native screenshots are in `docs/qa/evidence/ui/`. The slider's reachable high end on the maximized window read 113 percent; 0.85 and 1.15 were checked by the layout contract. No frame-time capture was run.

## City resources, jobs, speedups and offline catch-up

On 2026-11-21 Mason exercised the existing five-level city on an isolated port 8105 kingdom. Production stayed the five-second tick. Founding supplies were collected once and resource packs were not opened. Construction, research and the 100 Oathguard order each spent the quoted cost once. Locked prerequisites, a busy crew, a short stockpile and a second click spent nothing. One Builder's Hourglass finished the Blessed Fields job and did not change the Oathguard job id. Echo of Haste stayed at 2 because no job was selected. Restarting the kingdom process caught up the real outage only: gold stayed 505, Citadel stayed 3, Fields stayed 3, and the training job kept counting. The eight-hour production bound and the five-level profile were not changed. A 25-level city was not activated and no save was converted. No new defect was found, so no new server test was added.

## Scout, fog, search and pass locks

On 2026-11-21 Surveyor auto-explored an isolated port 8104 kingdom at the existing speed 7 and reveal 9. Olive Rest was claimed once for 25 gold and a second claim was refused. An uninvestigated cave claim was refused and spent nothing. A denied cross-pass march preview named the open scout route and left action points at 1500. The scout preview of that point stayed authorized. Ledger's snapshot omitted Surveyor's stockpile, findings and explored cells. Explored land, the one claim, and one private survey report were still in the save after the kingdom process restarted. The native window was played at 1280×720 and maximized on the 1920×1080 display. A completed cave gift was not claimed from the client because no cave had finished investigation.

## Two clients in one kingdom — privacy and one seeded duel

On 2026-11-21 two real client windows joined an isolated port 8103 kingdom as Herald and Banner. Their homes landed in different provinces, about 254.3 units apart, and the passes stayed sealed, so no legal field or pass fight was available. After a server restart both clients reconnected at Citadel 2 with their own food and wood, 900 troops, empty inventories, and no reports. Foreign snapshots omitted stockpiles, troops, inventory, and reports. An unseen attack, an alliance-less rally, and an unheld garrison were rejected. Native combat was not completed. `server/two-player-privacy.test.mjs` covers the legal same-province path in a seeded world: one accepted duel, the existing 225-wound defeat, one shared report, no plunder, a bystander who cannot read it, and the same rally and garrison refusals after reload.

## Task 8B — casualty classes and one treatment order

The hospital ledger remains the severe-wound ledger. Light wounds are the march that is already recovering with its commander. Deaths and overflow deaths stay blocked. Treatment costs and bed counts were not retuned. Native hospital clicks were not run for the original Task 8B pass. On 2026-11-21 an isolated Outer Marches defeat put 225 of Seeker's 900 Oathguard in the hospital and left 675 recovering, with 0 dead. Ten completed into reserves and one cancellation refunded once. The fresh march had no archers, cavalry or mythic.


## Phase 3 — inventory order receipts

Resource packs, category speedups, universal speedups, commander XP, shards, sigils, AP tonics and attack/defense oaths already ran on the server. The hole was a second delivery of the same order. That second delivery no longer spends the stack. Live Rise of Kingdoms VIP, teleports, peace shields, equipment chests, multi-duration speedups and drop rates remain unknown and were not invented. Experimental city jobs still need the integration owner before a speedup can see them. On 2026-11-21 the native bag was checked per family: founding supplies, food, wood, the sigil, both oaths, and one universal training speedup passed; the builder hourglass showed the empty-job refusal and was not spent; the AP tonic showed the cap refusal and was not restored; commander XP, shards, and the research, training, and healing hourglasses were not owned. Restart replay of the saved food and universal receipts did not spend again.

## Phase 4 task 8A — training orders and a closed siege class

Fifteen prototype troop rows remain trainable when their existing Citadel, Hall of Spears and Athenaeum gates are met. Siege has no verified cost or stat row, so a siege order is rejected and spends nothing. Per-class facilities and the wounded, severely wounded and dead split stay blocked. A native reference-scale city ordered 100 of each class from the one Hall of Spears, finished one infantry batch into 100 reserves, and promoted those 100 into Veteran Oathguard for the existing 5000 food / 5000 wood difference. Siege stayed closed on screen and rejected by the server.


## Phase 2 task 4 — season receipts and rankings

Season of the First Throne remains a 28-day single-kingdom prototype. Its rewards and the local power formula were not replaced. KvK preparation, matchmaking, Lost Kingdom entry, occupation, and return migration stay blocked. Native season and ranking clicks were not run.

Oath of the Builders and Frontier Vigil remain the only paying events. Closed periods are kept as history. Construction, research, training, commander, gathering, broader PvE, alliance, and ranked event families are listed and unscored because live Rise of Kingdoms rates were not verified. Native event-hub clicks were not run.

## Phase 2 task 2 — daily activity receipts

Daily, chest, login and alliance claims already used server events. The hole was a second delivery of the same completion id. That second delivery is now ignored. Existing payout numbers were not replaced. Live Rise of Kingdoms chest contents and VIP dailies remain unknown. Native activity clicks were not run.

## Cursor overnight 5 — kingdom search and march preview

The world screen can list resources, passes, sanctuaries, strongholds and the player's own alliance targets from the snapshot the server already sent. The first right-click reads `/march-preview`; a second right-click sends the existing march only when that preview is authorized. Hidden camps, unseen nodes and another city's Forsaken pin stay private. No march speed or reward changed. Native clicks were not run.

## Cursor overnight 4 — alliance invitations and warfare

Officers can invite an unaffiliated city, and that invitation counts toward the existing 100-member ceiling. Deleting an alliance returns marches still assigned to its rallies or garrisons. A defended pass fight kept each city's troops, opened only that pass corridor, and left an unrelated province closed. Donation costs, alliance technology effects and gift probabilities were not invented. Native alliance clicks were not run.

## Cursor overnight 3 — commander battle skills

A paired secondary active now spends the next 1,000 rage. The primary still spends the first bar. Existing damage, shield, heal and expertise factors were not retuned, and the secondary level multiplier stays absent. Primary talents apply. Secondary talents do not. PvE still uses the PvE factor and PvP does not. Casualty conservation and restart passed in the new battle test. Exact RoK cast order and hidden combat formulas remain unresolved. Native commander clicks were not run.

## Cursor overnight 2 — Forsaken encounters

Search now returns one lawful Forsaken pin, the owner can march to it, and the world HUD can send that search. Level-1 victory, AP, restart, kingdom gates through level 25, fog privacy, insufficient AP and solo Godbreaker rejection passed. Enemy stats and the 10 percent rare chance were not changed. Fort, guardian and event-boss reference tables remain unresolved. Native search clicks were not run.

## Cursor overnight 1 — scouting, fog and discovery

Fresh legal automatic exploration reached 4096/4096 fog cells in 1079 simulated seconds and the same 4096 cells reloaded. Scout camp speeds and slot counts were not changed. Reference Scout Camp costs for 25 levels were fetched and not applied because scout capacity and speed were absent and city construction is outside this checkpoint. Native scouting clicks remain NOT TESTED. Partial parity only.

## Task7 official reference follow-up and traceability repair

Verified official Lilith public patch posts1.1.09 and1.0.90;11historical patch-bound facts supplement the70table observations. Current complete VIP/building/tax profiles remain unresolved; no numeric gameplay enablement. First B0 publication correctly refused to push for missing new-module audit coverage. Added dated hashed supplement instead of rewriting historical Task3 audit; required checks rerun. Blank CH3 prerequisite cells now explicitly UNKNOWN. research/parity/task7/README.md.

## Task7 checkpoint B0 — non-converting production foundation

Production city quotes now use an isolated legacy policy without numeric changes. Strict future25-row table validation rejects missing/unknown/imprecise data but does not activate new progression.4new tests;2720prior-source complete-card comparisons;8historical paid-job saves;53legal commands to existingCitadel5/3965simulated seconds; focused65PASS. Windows runtime dependency copy fixed/closure tested. Owner option1 preserved; no old level mapping, no real-save changes. Complete new-city25 progression NOT IMPLEMENTED; live prerequisite/modifier conflicts remain explicit. Native NOT TESTED. research/parity/task7/README.md.

## Task7 checkpoint A —2026-11-18

Starting1d0d56f. Three read-only research topics returned classified public evidence;70source-specific scalar observations merged by generator into7200canonical rows. Conflicting prerequisites, cumulative-vs-increment power and truncated timers recorded; no fabricated live binding. Safe production policy architecture and a concrete non-converting migration proposal documented before source edits. Full25-level progression remains unimplemented; owner migration decision and current reference gaps explicit. Native NOT TESTED. Frozen Creator ZIP hash preserved. research/parity/task7/README.md.

## Private creator preview delivered —2026-11-17

Clean source89a4b967,0.45.0/protocol17, actual Unity exit0; versioned131443936-byte ZIP with216hashed payload files, privacy/static-link audit PASS.51required source checks, five launcher/production-server and five archive regressions PASS. Actual extracted CMD ready/game/Greek creation/city render PASS. User ended further native input; nine remaining cases explicitly NOT TESTED, no backend-as-native substitution. Read-only synthetic save restore/owned cleanup verified; original name preference and saves/releases preserved. Offline7image/11effect creator pack/proposed backlog included; two owner tracker/brief files absent and NOT INCLUDED. See docs/creator-preview-release.md. Tasks7–10 untouched.

## Private creator preview packaging preparation —2026-11-17

Added creator-only isolated owned-server launcher, public guides/proposed art/audio production brief, content-derived identity roster, offline read-only reference index assembly and strict archive/privacy validation. Five launcher regressions and five archive tests passed. Actual clean Unity build/final ZIP/native QA remain pending; docs/creator-preview-release.md records acceptance. Missing owner tracker/brief explicitly NOT INCLUDED. No gameplay source, balance, real save or Tasks7–10 changes.

## Native Windows verification final bounded result —2026-11-17

Actual native Greek creation, wheel/keyboard controls, neutral army denial, scout crossing/return, alliance, pass rally capture, owning-alliance crossing and process/client restart executed.900troops/100reserves, exact field position/alliance/pass ownership survived. Final74185be pass card native PASS after fixing clipped details and deployed-ribbon overlap; obsolete scouting denominator fixed/native PASS. Each correction passed49 required publication checks;16784 C# contracts. Outsider sees the same pass blocked and native distant-route denial; sole-border isolation remains NOT TESTED. Full7labels/10models visual inspection, middle-drag and exhaustive boundaries/resolutions remain partial/NOT TESTED.51-command accelerated preparation explicitly excluded from native organic progression proof. Unity serialization-depth warning recorded without unproved loss claim. See docs/qa/RECOVERY_A_NATIVE_WINDOWS.md and manual checklist. Original saves/packages preserved; Tasks7–10 untouched; numerical parity UNVERIFIED.

## Native deployed pass-card overlap follow-up

Actual packaged client/server restart preserved native capture, field position,900troops/100reserves and alliance. The first expanded-card native retest found the deployed order ribbon still overlaying lower intelligence lines; correction moves that existing ribbon above the context card. Two additional geometry cases;16784 C# contracts passed. Native readability not called PASS before corrected binary retest. See docs/qa/RECOVERY_A_NATIVE_WINDOWS.md.

## Native pass encounter and card readability correction

Actual Windows rally captured Gate of Eos and the same formerly rejected ground click crossed into Sunward. Additional kingdom/beacon/discovery prerequisites were prepared separately with51 production commands / accelerated ticks, ten neutral passes retained; no native organic progression claim. NA-001 corrected caption1631/409639.8% observed. NA-002 found existing five-line pass subtitle clipped by one-line card; pass-only wrapped284px correction plus six geometry regressions; all16782 C# contracts and rerun Unity actual objects passed. Updated-card native and post-capture restart still pending. See docs/qa/RECOVERY_A_NATIVE_WINDOWS.md. Tasks7–10 untouched.

## 2026-11-17 native QA display correction checkpoint

Supported Windows capture now works. Actual native Greek creation, city/world controls, unauthorized army rejection, scout crossing/return, alliance creation and initial legal progression observed. Found obsolete400-sector scouting caption/bar on64x64 map; display-only correction plus seven C# regressions (16,776 total passed), no gameplay/save/balance change. Native corrected-binary and remaining capture/restart acceptance still in progress. Added isolated bundled-Node QA launcher, actual empty-world launch/shutdown smoke exit0. See docs/qa/RECOVERY_A_NATIVE_WINDOWS.md. Tasks7–10 untouched.

## 2026-11-17 Windows artifact verification checkpoint

Source checkpoint `f6cb144db0fc0ff1472b7f0d122274e3203c5506` was published with all 49 required checks passing and independently verified on origin/main. Both actual Unity Windows builds exited zero from that clean source: client ZIP 145 verified files / 87,201,157 bytes; full ZIP 193 verified files / 121,944,847 bytes, protocol17. Isolated package names contain `Passes-f6cb144`; all three pre-existing archives remain byte-identical. Generated packages remain local and untracked.

Actual bundled Windows Node and Server/index.mjs passed nine runtime checks: matching build, unauthorized rejection, three fresh authenticated cities, military denial/scout exemption, foreign-army rejection, paid training, real 20.10-second Citadel construction, process restart preserving identities/city/job, and graceful shutdown. This is independent of the accelerated legal expedition.

Native gameplay interaction is **NOT TESTED**. The new executable launched against a private loopback QA world, but the UI tool failed to capture its selected window reliably. After refresh and the exposed Raise action, it reported no screenshot target. No gameplay input was sent; an unrelated foreground screenshot was not retained. Only the owned QA client/host were closed. This does not certify native pass visibility, clicking, readable labels, camera comfort or FPS. See `docs/qa/evidence/recovery-a/windows-package-verification.json`. Numerical parity remains UNVERIFIED; no Tasks7–10 started.


## 2026-11-17 Recovery A functional source checkpoint

Seven original zones, ten distinct persistent adjacent passes, no missing or distant shared pass links. User explicitly approved unchanged original Divine Gate encounter/opening compatibility; numerical parity UNVERIFIED. Six initial topology/recall cases red0/6→green6/6; expanded19 scenarios include20 production conquests/two sides, enemy recapture/cargo-safe recall, garrisons, route previews, all borders/corners and32 seeded starter worlds. Separate fresh default-profile56-command expedition opens the real milestone, captures two passes and crosses both borders in2009.75simulated seconds; outsider denied, scout completes. No state grants.

Schema28 appends eight pass objects; original IDs/cities/armies/commanders/alliances preserved. Real hosted JSON/SQLite migration/two starts per backend preserve control and archive schema27 input byte-for-byte. Full server435 tests/430 pass/0 fail/5 existing platform skips. Actual Unity scene-object validation:7 zone labels,10 pass models/10 crossings,447 mountain mesh renderers, exit0. Portable C#16769 and contract gate19 cases passed. Source-bound report/fixture check added; publication plan49 required. Native updated-binary usability pending the separate build/verification checkpoint; no compile-as-native claim. Existing Windows packages preserved; isolated full-package output supported. See docs/qa/RECOVERY_A_ZONES_PASSES.md.

Removed stale prior-camera publication exemptions; all15 changed gameplay paths are covered by the current implemented evidence and exact owner-approved scope. Historical Task11 source assessment stays bound to9dde979 rather than being relabeled current. Five contract scopes now PARTIAL, whole reference parity still NOT CERTIFIED. Tasks7–10 not started.

## 2026-11-17 cross-feature assessment and independent handoff

Published contract checkpoint9dde979:43 required checks passed, remote verified. Final assessment covers all206 discovered contract scopes with independent implemented/server/native/progression/numerical/mechanical/persistence/multiplayer/reference verdicts. Complete server416 tests/411 pass/0 fail/5 platform skips; fresh JSON3/SQLite10 HTTP identities22/22 checks. Source comparison confirms133 tracked gameplay files match clean Windows artifact05ab132. Final publication plan adds source-bound report consistency; all44 required checks passed before publication. Contract gate now13 offline cases; deterministic regeneration/scoped acceptance execute even with a custom plan.

NOT CERTIFIED. Full reference denominator UNKNOWN; no global percentage. Tasks7–10 full implementations remain NOT COMPLETED, and complete Task6 discovery is open. Missing current-version reference data and coherent migration remain prerequisites; no speculative gameplay changes. Updated native GUI, Linux native and remote-human multiplayer NOT TESTED. See docs/qa/CHATGPT_DEVELOPMENT_HANDOFF.md and TASK7_10_READINESS.csv. This interim Task11 assessment is not successful completion of blocked acceptance scenarios. Next corrective milestone remains full RecoveryA functional passes.

## 2026-11-17 versioned reference contract checkpoint

Task6 policy/tooling checkpoint:206 discovered scopes,7130 numerical rows,3260 published source observations,0 current-version-bound rows; whole reference denominator UNKNOWN. Permanent zero-unapproved-deviations policy and fail-closed scoped publication gate added. Historical prototype choices retained as history, not automatic exceptions. Eleven offline gate cases pass; full certification intentionally blocked. Full server416 tests/411 pass/0 fail/5 skipped; required publication plan43 checks passed. No gameplay or save/schema changes; Tasks7–10 essential reference/migration requirements remain open. See research/parity/ROK_FULL_SCOPE_ROADMAP.md.


## 2026-11-17 E/F evidence checkpoint

E progression design is PLANNED/essentialreferenceblocked, no isolatednumericalrewrite. F fresh legal fullmap scouting4096/4096with380manualsend/redirect commands,1315.25simsec,Worldroundtrip; automaticlocalarea759cells andfullautoUNKNOWN remains explicit. Fresh productionpolicy827commands/sixmilestones still3at30m,4at1h,5later andpaidinfantryT5, notRoKendgame. Current41matrix updated withscope distinctions; source unchanged. See RECOVERY_E_F_VERIFICATION.md and registered recovery-e-progression-design.md. Plan40checks required. No fullRecoveryA–F or Tasks6–11 completion claim.

## 2026-11-16 recovery D source/geometry checkpoint

Clean05ab132Windows artifacts built/verified:145-file recoveryclient and193-file fullbundle, dirtyfalse/protocol17. PackagedactualNode/server9/9 production checks,3fresh identities,20.08actual seconds paid Citadel2 andrestart; no artificialclock. Existingtwo open clients preserved. FullZIPverifier plus3offlinearchive tests added; plan39checks. NativeupdatedGUI stillNOTTESTED; no fullD/alpha/parity claim.

Corrected minimap snapshot dimensions/fog overlay and province presentation; explicit camera buttons/cursor zoom, scalable altitude/depth fixes real Unity overview-ray defect. Redlegacyminimap +cursor2.420525drift +4,724boundaryerrors→12purechecks/all16,769portable contracts,13,774Unityboundarychecks0errors,drift0.00001707194; Unityexit0. Plan38checks passed; originalUI bugfix exemption, no gameplay rebalance/schema. Native input/appearance remainsNOTTESTED; full D not certified. Old disposablehost cleanedup/prefs restored; later packaging verified separately. See MAP_CAMERA_CORRECTION.md.

## 2026-11-16 recovery C passive/level subset

B remote192a3ca confirmed36checks. Corrected secondary learned passives and primary-only talents/gear, removed flatlevelbonus, preserved original coefficients and primary175battle results. Six red0/6→green6/6; finalseven tests all11passiveprofiles bothpositions, actual skill-upgrade/pair commands and PvP; focused27pass; full416tests411pass/0fail/5skips. Original four defectprobes nowPASS at their narrow scope. Unitycompile0,37checks. Schema unchanged; paired derivedHP cap idempotent/unitsXPwardinventory preserved. Secondary active timing CONFLICTING and unimplemented; exact numerical/native parity unknown. Full C not complete; no later task completion claim.

## 2026-11-16 recovery B server correction

A safety checkpoint de42f6c remote-confirmed35checks. Implemented independent scout physical routing across locked/enemy passes for send/redirect/auto/investigation/recon/recall; military policy unchanged. Red0/4→green4/4 plus fifth scenario; focused41/41; full409tests404pass/0fail/5skips; HTTP22/22. No schema/numeric changes, full scout numerical/native parity unverified. Plan36checks. See current recovery/migration reports and matrix; historic Task4 evidence retained. C secondary effects, D native map, E progression research and full A frontier objectives still open.

## 2026-11-16 recovery A safety subset

After publishedTask4 bd1b157, implemented fail-closed military corridors and complete-route admission in production commands. Five originaltests red2pass/3fail→green5/5; expandedfocused24/24; full404tests399pass/0fail/5skips; freshHTTP20/20. No balance/migration changes. Full RecoveryA **incomplete**: two frontier crossings are contained/closed until real researched capturable passes exist. Scouts/secondary effects remain unresolved. See `docs/qa/CRITICAL_GAMEPLAY_RECOVERY.md`, migration/native acceptance and reference blocker documents. Current matrix/coverage10-031 updated; historical Task4 evidence retained. User authorizes remaining Tasks6–11, but their missing prerequisites and unsupported reference values cannot be treated as completion.

## 2026-11-16 Task4 QA delivered — alpha NOT READY

User authorized Task4 after reviewing published Task3 audit at f5c0cdf75af286c33a9c116f46139ee40c8fbce1. Executed actual clean Windows build/native guest-city-upgrade-training checks, fresh3/10-player production HTTP scenarios, process restart/save checks,120.80-second loopback soak and prepared large-world performance measurements. Full server suite393pass/0fail/5skips outof398. See `docs/qa/ALPHA_READINESS_REPORT.md` and its41-row matrix for exact axes and NOTTESTED native/remote cases. This is delivered QA, not a queued application job.

All four critical gameplay requirements still FAIL: military frontier ownership, scouts crossing passes, secondary passives and arbitrary secondary-level scaling. No numerical/gameplay correction in this task. Real saves preserved; no migration. Existing TM-001/TM-057 evidence updated conservatively. Dated QA validator plus fresh short HTTP smoke now required by publication plan (34 checks). Full RoK parity remains NOTCERTIFIED. Task4 ends after verified publication; next milestone is Critical Recovery A, **not started**.

## 2026-11-16 resumed Task3 execution

Executed the expanded audit against `384d023030fa42922f62ed56175147e48b75fb4e`:124 behavior groups across17 subsystems; all44 server modules and784 mixed register rows inventoried/reconciled;1,859 exported numeric fields;650 published building levels;150 City Hall comparison rows; and a10-sheet workbook. Six production-clock milestones reach local maximum5 and paid infantryT1–T5 without injected progress. See `research/parity/audits/full-rok-audit/FULL_PARITY_AUDIT.md` for exact scope, artifacts and unresolved reference evidence. Full parity remains NOT CERTIFIED, and full numerical reference verification is incomplete.

The only server-file change is a deterministic spawn fixture in the kingdom HTTP test, retaining the gate-privacy assertion after a random valid near-gate spawn exposed flakiness. Complete post-correction server run:393 pass /0 fail /5 existing platform skips,398 tests. Production gameplay, real saves and schema/protocol are unchanged. AP evidence now explicitly records conflicting published caps/recovery intervals. Application jobs were not created for Tasks4–11; their prompts remain future work subject to the stated order and independent review.

## 2026-11-16 audit/recovery ordering

User decision: complete Task 3 (full RoK audit), then Task 4 (playable-alpha QA), before recovery checkpoints A–F. Task 3 is IN PROGRESS at main `1e345c6347f0d8673a541b68768eb5450742656c`; see `research/parity/audits/full-rok-audit/FULL_PARITY_AUDIT.md`. Initial extraction: 1,187 parameter/level rows, 10 narrowly source-supported comparison rows (seven distinct quantities), 1,177 UNKNOWN reference rows. Full workbook, feature inventory and remaining subsystem research are incomplete.

Current production-engine diagnostics reproduce unauthorized frontier crossing, blocked scouts, inert secondary passive and arbitrary secondary-level scaling. All four are gameplay FAIL, not passing feature verification. Fresh save/reload smoke passes; full server baseline is 388 pass / 4 fail / 5 existing platform skips out of 397. All four failures reject authored Forsaken patrol state during restore. No live-save corruption is established by those fixture failures. Publication is not verified; Task 4 and gameplay recovery have not started. No balance changes are authorized by this audit entry.

The fixture-only repair moves its patrol frame with its authored camp and adds malformed-save rejection coverage. Post-repair: 393 pass / 0 fail / 5 existing platform skips out of 398; focused Forsaken 8/8; mandatory publication plan 31/31. Initial three-sheet workbook is exported and visually inspected, with 1,187 rows reconciled against CSV/JSON. Full Task 3 remains incomplete; this is a verified baseline checkpoint, not a gameplay recovery or full audit completion.

This is the working order for functional completeness. It is not a line-by-line audit of the coverage register. Most register rows still say `NOT AUDITED` even where server tests already exist. A passing test is not treated as proof that a whole system is finished. Future 3D, randomized inscriptions, and unapproved premium commerce stay out of this list.

## Done in this package

### A. Commanders, equipment and troops

- **TM-056 / 09-009 / 16-031 — commander armament.** Forge of Dawn crafts Frontier Spearhead, Frontier Cuirass, and Frontier Standard. The city owns each piece once. One commander wears it in Weapon, Armor, or Banner. Two pieces of Oath of the Frontier add camp and stronghold damage × 1.02 once. Equip and unequip wait until every march that commander serves is home. Bronze Aegis and Ember Spear stay march relics. Schema 19. Protocol 16.
- **TM-057 — secondary commander.** One companion per march. They add 1% damage and maximum health per companion level, do not cast a skill, and receive half of the primary's camp experience grant on top of it. A commander cannot serve twice. Old saves keep the primary and an empty companion.
- **TM-041 / 02-022 — troop tiers III–V.** Bronze Column, Ashen Bows, and Dawn Lancers; Oath Bulwark, Far Marks, and Storm Couriers; Titan Guard, Echo Marks, and Horizon Lancers. Bronze Columns, Oath Bulwarks, and Titan Host unlock them inside the five-level Citadel. Training, adjacent promotion, healing, power, and combat use the same ids. Schema 20. Protocol 16. The balance is in `docs/tm-041-troop-tiers.md`.

- **TM-055 — Combined Arms.** One formation. Infantry, archers, and cavalry must each be at least 15% of the march's mortal troops. Tiers of a class count together. Mythic escorts do not. The march then has ×1.04 maximum health, once, inside `stats()`. A damaged march cannot be reformed. A full march adopts the new maximum, and a lower maximum clamps current health. Schema stays 20. Protocol stays 16. The rule is in `docs/tm-055-combined-arms.md`.

Acceptance for the commander package is `server/armament.test.mjs`. Acceptance for the five tiers is `server/tiers.test.mjs`, with the existing veteran suite still passing. Acceptance for Combined Arms is `server/formation.test.mjs`.

- **TM-070 — seven-day offerings.** One explicit claim per UTC day, for seven ordinary rewards, then Day 1 again. A missed day resets the streak. Daily tasks, chests, and weekly alliance goals are unchanged. Schema 21. Protocol 16. The schedule is in `docs/tm-070-seven-day-rewards.md`.

Acceptance for the seven-day streak is `server/login.test.mjs`.

- **Expanded Athenaeum research.** Drills of the Dawn, Mercy of the Healers, Stores of the Ages, and Caravan Pledges. Three ranks each. Training and healing orders keep the duration they were paid with. Schema stays 21. The values are in `docs/tm-060-expanded-research.md`.

Acceptance is `server/research-expansion.test.mjs`.

- **TM-071 — event hub.** Oath of the Builders runs Monday to Thursday UTC and pays 200 wood, 150 stone, and 100 gold after two completed building or research jobs. Frontier Vigil runs Thursday to Monday UTC and pays 200 food, 150 gold, and 10 Mana after two completed surveys and one Forsaken camp victory. Schema 22. Protocol 16. The schedule is in `docs/tm-071-event-hub.md`.

Acceptance is `server/events.test.mjs`.

- **TM-077 — alliance diplomacy and coalitions.** Leaders sign bilateral non-aggression pacts. A coalition holds at most three alliances, with its own invitation, chat, and the same combat protection. Territory, vision, treasuries, and rallies stay inside one alliance. Schema 24. Protocol 16. The rules are in `docs/tm-077-diplomacy.md`.

Acceptance is `server/diplomacy.test.mjs` and `server/coalition.test.mjs`.

- **TM-072 — Season of the First Throne.** A 28-day UTC season with four phases, capped scores, personal and alliance boards, milestones, one-time placement rewards, a 28-day claim window, and a frozen archive. The next season starts without resetting the city, army, alliance, coalition, or territory. Schema 25. Protocol 16. The rules are in `docs/tm-072-seasons.md`.

Acceptance is `server/season.test.mjs`.

- **TM-017 — multiple kingdoms.** One process hosts up to four configured kingdoms. Each has its own world, save, sessions, alliances, diplomacy, combat, chat, fog, rankings, events, and season. The game asks the server for the kingdom list before creating a city. Schema 25. Protocol 16. The host is described in `docs/tm-017-multiple-kingdoms.md`.

Acceptance is `server/realms.test.mjs`.

## Next package

### A. Large-world battle scale

TM-025 / TM-084 has a first measured server optimization checkpoint. Encoded rollback images, scoped army indexes, bounded fog checks and faster static memory updates are implemented; schema 25 and protocol 16 remain. All 21 publication checks and 364 server tests passed (5 skipped). Four-realm SQLite host p95 improved from 88.761 to 54.854 ms; JSON from 207.149 to 135.985 ms. Heavy polling still causes lag, so mass-battle acceptance remains OPEN. See `docs/tm-025-084-scalability.md` and its raw evidence. Next is sustained mass-battle reliability/load, snapshot and persistence work. Cross-kingdom migration, shared accounts, and war between kingdoms stay out until they are designed.

## Later functional packages

### B. City, research and economy

Citadel ages, one shared training hall, the forge, and production cycles exist. The next economic work is more military and civic research with effects that already have a stat to change, not a new currency. Rates were server-tested and not rebalanced.

### C. World map, exploration and combat

Fog, camps, gathering, and one relic per march exist. Separate kingdoms on one host exist. Kingdom age and migration are not built. The first TM-025/TM-084 CPU optimization checkpoint is implemented; full large-world and mass-battle scale acceptance remains open.

### D. Alliances, diplomacy and warfare

Beacons, supply radius, rallies, garrisons, and strongholds exist. Non-aggression pacts and coalitions block hostile action between the alliances they cover. Territory is a beacon supply radius, not an ownership polygon or a resource bonus. A coalition does not merge that territory.

### E. Daily progression, events and seasons

Daily, weekly, seven-day, the two recurring event claims, and Season of the First Throne exist and are server-tested.

### F. Multiplayer infrastructure and operations

Protocol 16 and schema 25 persistence exist for one kingdom. Multiple kingdoms, migration, and the scale of many simultaneous battles are the remaining operations gap.

### G. Functional UI and accessibility

The forge, hall, training, and guide screens send server commands for the systems they already cover. Missing functional screens follow the systems above. Commander-specific stages and extra 3D motion (TM-058, TM-059) wait for the visual phase. The Frontier Captain presentation stays as it is.

## Kept out

- Randomized inscriptions, loot chests, and extra armament copies (09-010).
- Aether prices and new premium currencies.
- New 3D models and cinematic effects.
- Roads, claim polygons, and territory resource bonuses that this game has already declined.


## Friends alpha milestone - checkpoint A

Random continuous city spawning in the gate-free First Frontier is implemented. Four-unit city spacing, static-object clearance, reachable starter deposits/camps, bounded full-land rejection and durable join rollback preserve old positions and sessions. Five spawn tests, 369 server tests and the 22-command plan passed (five Linux packaging checks skipped on Windows). Schema 25 / protocol 16. See `docs/random-city-spawns.md`. Map expansion and the friends distribution workflow remain next.


## Expanded kingdom - checkpoint B

Real world expanded to 256x256 with the legacy area preserved, three populated frontier provinces, explicit gated routes, 293 deposits, 62 camps, 11 sites and eight strongholds. Schema 26 converts 20-column fog to 64 columns; protocol 17 requires matching clients. Registered identity ceiling 256; default operational cap stays 32; alliance membership ceiling 100 with role/chat/contribution persistence. Unity batch compilation passed; 376 Node tests and 23 publication checks passed (five platform skips); portable presentation contracts: 16,754. The ten-client benchmark succeeded at 32/128/256 registrations but loaded 256-city command p95 was 1025.749 ms, so no 256-active-client claim. See `docs/expanded-kingdom.md` and `docs/benchmarks/expanded-kingdom.json`. Private-alpha packaging/connection workflow is checkpoint C; native and real remote play remain unverified.


## Friends multiplayer alpha workflow - checkpoint C

Dedicated loopback server script uses a separate persistent FriendsAlpha directory, requires invitations, protects real/isolated saves, supports multi-realm configuration and restores its environment. A separate Windows client-only builder/launcher never starts Node or a local kingdom. Remote entry requires HTTPS and checks protocol/source identity. The host/friend guide covers private encrypted mesh HTTPS, existing hosted Docker/Caddy preparation, readiness, backups, safe restart and a real 3-10-player checklist. No public deployment, firewall changes or purchases were performed. Native Windows client-only build succeeded; 145 ZIP payloads passed integrity/privacy verification. Three generated production-spawn cities passed real local HTTP/SQLite scouting, cargo, alliance chat, movement and restart/reconnect. Full Node suite: 378 passed, five platform skips; all 25 publication checks passed; Unity compilation passed. Schema remains 26, protocol 17. Actual remote Windows friends, rendering/FPS and manual checklist remain NOT YET PLAYER-VERIFIED. See `docs/friends-multiplayer-playtest.md`. The additional numeric balance and Forsaken ecosystem milestones follow this published workflow.


## RoK numerical foundation - balance checkpoint (14 November 2026)

Published A/B/C remain intact. Checked the requested public references and recorded per-column provenance, conflicts, assumptions and missing values in `research/rok-pve-numerical-reference.md` and `server/balance-reference.json`. The compatibility plan in `docs/tm-forsaken-balance-and-spawning.md` was written before production balance edits. No hidden combat equation or unknown loot rate is claimed exact.

Production numeric profile1 / schema27 uses real starting900 T1 soldiers, reference troop attributes and power1/2/3/4/10, per-soldier costs/time/load, five-age mapped march capacity plus the primary commander, full-batch promotion quotes,1500 AP cap/36-second recovery/50 ordinary admission, rarity-dependent commander XP progression, actual severe wounded transfers and larger rally/garrison storage. Explicit original adaptations cover missing XP rows, inferred cavalry costs, aggregate damage/defense, economy throughput, hospital rules, mythic escorts, existing Godbreakers and alliance fortifications. Building/research/commander power coefficients remain original; exact parity is not claimed.

Unversioned schemas1–26 migrate once after old-state validation and normal combat restart recovery. Mortal typed ledgers and paid jobs scale50×, health fractions/AP fractions/XP progress and banked experience survive, queues retain paid cost/time, stocks/cargo remain, historical reports stay original. JSON archives include schema26. Explicit legacy fixtures preserve old regression baselines; seven new production tests cover reference rows, real training/promotion accounting, AP generation/restart, migration conservation, hospital transfer and actual engine PvE/PvP. Production friends HTTP testing continues with the new default.

Validation: `node --test server/*.test.mjs`:385 passed, five platform skips, zero failures (390 total). All26 commands in `scripts/publish-tests.json` passed, including16754 portable C# contracts. Unity6000.3.0f1 batch compilation exited0. Native gameplay, remote friends, all25-level combat calibration, randomized NPC population/patrol/search and special-category encounters remain unverified or pending their separate checkpoints. The previous clean client ZIP belongs to checkpoint C; regenerate the distributable from final published source before sharing it with the final server.


## Calibrated Forsaken - combat/reward checkpoint (14 November 2026)

Ordinary production enemies are Forsaken Lv.1–25 with mortal soldier visuals, stable legacy IDs, separate displayed power/recommendations and source-based troop attributes. AP admission is once per actual march and NPC generation, including across restart. Real damage, rage, shield expiry, severe wounds, direct commander XP, usable Chronicle pages, resource alternatives, speedups, first-clear unlocks and detailed reports settle through the production engine. Unknown rare/resource branch probabilities are explicit ToM policy; advertised gems are not guaranteed currency. Existing paid legacy owner admissions are grandfathered. Private encounter ledgers stay out of snapshots, scouting and map memory.

`node scripts/forsaken-calibration.mjs` ran175 actual command/tick battles and wrote JSON/CSV evidence in `docs/benchmarks/forsaken-calibration.*`. All25 recommended cases won, all25 half-count cases lost;120% count, stronger commander, higher/lower tier and technology cases each won25/25. Lower tiers retained less health. Legal capacities and real troop conservation are checked. Fixed loot randomness is a reproducibility tool, not a drop-rate measurement. Wounds on victories remain zero under the disclosed prototype casualty model; combat is an explicitly approximate ToM equation, not exact RoK parity.

Source-derived first-clear quantities are separate from repeat loot. The new Chronicle item has a real commander selection/use flow; commander XP bars use cumulative rarity thresholds. The reference opening guide prepares the existing900 soldiers without a mandatory25-minute archer batch or a20-soldier attack. Nearby guidance covers the enlarged map. The earlier two-player progression script now explicitly selects its legacy balance; production friends-alpha testing continues with production defaults.

Validation:392 server tests passed, five platform skips, zero failures (397 total). All27 publication checks passed; portable C# contracts16757; Unity6000.3.0f1 compilation exited0. Rendering, remote players and natural population/patrol/search remain pending their own verification/checkpoint. The current static placement does not yet represent the requested natural roaming population. Details and numerical limits: `docs/tm-forsaken-balance-and-spawning.md`.


## Permanent research-first policy —14 November2026

User-directed project policy now lives in `research/parity/README.md`, with concise root `AGENTS.md` and Cursor links. No new gameplay or numerical balance implementation without identifying the reference, verifying/classifying evidence, comparing current/reference values and dependencies, documenting decisions/migration and defining expected formulas/tests first. RoK is primary; Call of Dragons evidence remains separate. Unrelated fixes, security, formatting and infrastructure do not require invented reference research. Essential exact unknowns must be reported before speculation; estimates/conflicts cannot be labeled full verified parity.

Added reusable feature template/registry and two current Forsaken records. Published troop/AP/ordinary combat is Partial parity; the unpublished population draft is Not yet verified and cannot pass the gameplay publication gate as IN_PROGRESS. No game values were rebalanced in this policy commit. Existing source-linked tables and measured combat evidence are reused, with explicit uncertainty and migration decisions. Private workbooks remain inputs, not independent proof. The draft was preserved in a named Git stash to keep the policy-only publication clean, and is to be restored after confirmed publication.

The small gate checks fields, dates/labels, changed gameplay scope, updated evidence, explained exemptions, coverage IDs, numeric fixtures and registered acceptance commands. The publisher always runs it before tests, including with a custom plan, and checks metadata again after fetching before a push. Numeric bindings validate the existing tables and compare all175 recorded combat rows to a fresh production-engine run. It cannot establish external source truth, honest exemption classification or complete test coverage; human/independent review remains required. Existing main/clean-tree/privacy/fast-forward safeguards remain. Offline push tests now clear only their own repository's pending marker.

`docs/reference-adaptation-plan.md` retains the8 November baseline as history while making the new effective policy authoritative, including current Mana/Aether terminology. The coverage register gains a separate parity-status column; old entries default to Not yet verified, without changing their historical implementation notes. One pre-existing unquoted comma in TM-095 was repaired without losing text. No retrospective rebalance/audit claim.

Validation:16 research-gate tests passed; six existing offline publication checks passed; the full30-command publication plan passed, including reference assertions,175-row fresh-engine equality and16757 portable C# contracts. No new Unity rendering or remote-player claim is made for this policy-only change.


## Task7 B1 — isolated working experimental building engine (2026-11-18)

Eleven functional engine tests pass. Eleven independent buildings have actual paid construction/effects and producer, trainer, research or transfer actions. Synthetic engine capability run:270paid upgrades/540commands/11670simulated seconds to all25, using production and collection from declared fixture birth state; not RoK progression. Prepared Academy1 Quarrying1 quote tested100food/100wood/60seconds/+5power, not birth proof. Actual browser create/collect/Citadel upgrade/Barracks/train reserve observed. Native Unity NOT TESTED. Normal new/legacy cities remain unchanged max5; complete25-level activation disabled. No fully verified consecutive CH birth slice: birth state, CH2/3 prerequisites and Academy conflicts remain blocking.650row requirements matrix records missing fields explicitly; no interpolation. No Tasks8–10 implementation. See research/parity/features/task7-b1-experimental-city.md and docs/qa/evidence/task7-b1/.


## Task7 B2 — real-game QA integration,2026-11-19

Actual World subclass/custom store now integrate supplied city authority with real HTTP authentication, civilizations, map identities, alliance membership and optional Unity city UI, behind an operator-only loopback QA host. Normal World/index/saves remain unchanged; no profile-selection request or ordinary25-level activation. Seven integration tests plus actual two-process paid-job/session/replay restart pass; integrated synthetic270paid upgrades/540commands/11670seconds across11buildings25 matches an ordinary legacy World. Actual Unity compilation/DTO/command parsing and ten-pass topology rerun. Native Greek entry/resume, collection, Citadel2, Barracks/training, Academy/research observed after fixing source stamp and hidden-city click interception. Native construction-countdown retest/full server restart NOT TESTED after user-input guard. Cross-profile transfer/combat/capacity/reinforcement BLOCKED, not parity-certified; original World birth troops quarantined and TEST_ONLY reserves nondeployable. TrackA blocked before current-account birth initialization; checklist and first-five-level gap overlay preserve all unknowns. Frozen Creator Preview untouched; no Tasks8–10 implementation. research/parity/task7-b2/README.md.


## Overnight1/2 B2 follow-up —2026-11-19

Fetched clean d59c114a7e2c15610aa22c4b0723108c70ab7d27 (original requested baseline3b05027). Existing production-compatible adapters/Unity implementation already published atd59c114 were preserved. Completed the remaining city-QA checks on its clean protocol17/Unity6000.3.0f1 Windows client: observed real Farm2 paid construction countdown1.3seconds, then restarted the dedicated server process and the Unity client. Native session resumed with Citadel2/Farm2/Academy1/Barracks1/research1/reserve1 and exact36food/37wood/46stone/46gold. Seven accepted native command receipts reconcile against actual supplied test quotes; no grants or injected levels. Added that deterministic reconciliation to the existing B2 publication evidence check. Native all25levels/mixed warfare/alliance/map acceptance remains unverified; TrackA birth remains blocked and normal25activation disabled. Real saves, art/audio implementation, frozen Creator ZIP and Tasks8–10 untouched. docs/qa/TASK7_B2_OVERNIGHT_REPORT.md.


## Task7 B3 integration hardening —2026-11-19

Five lasting tests include71 actual HTTP requests,12 concurrent retries, four trainers and seven parallel paid jobs, safe mixed-profile alliance/transfer/military isolation and persisted exactly-once completion. Four reproduced QA defects corrected: expired/zero-time jobs, malformed command types and corrupt saved identity/prerequisites. No supplied balance values or normal World/legacy progression changed. Full270-upgrade synthetic acceptance remains separate from authentic RoK progression: current birth/CH1–5 evidence still blocked. Unity compiled/DTO status and native NOT TESTED explicitly recorded in docs/qa/TASK7_B3_REPORT.md. No normal25 activation, migration, real saves, art/audio/tree work or Task8.


## Combined Codex+Cursor integration —2026-11-20

Six Cursor checkpoints imported sequentially onto ab033864 with additive metadata and both city/Forsaken DTOs preserved. Scouting4096automatic coverage, lawful private Forsaken search, disclosed local secondary actives, private alliance invitations and server route previews coexist with B3. Added decline/reservation/privacy/repeat-click/QA preview repairs and strict declared-default legacy conservation. Historical evidence immutable; new current Unity/runtime fingerprints supplemental. No normal25activation or real-city migration. Commander alternating full rage bar remains explicitly non-parity. Full results/package/native limits: docs/qa/COMBINED_OVERNIGHT_INTEGRATION.md.

Combined native closure: actual Greek city, Forsaken victory50AP100XP, private invitation decline/accept, auto exploration42→320, two-click ground march and full client/server resume900troops/100XP/alliance/fog/position passed on8e013f2. Native caught/fixed empty-reference DTO and initial intro camera return; final clean6ebf698 package smoke passes. Full74checks required; explicit remaining native gaps in docs/qa/COMBINED_OVERNIGHT_INTEGRATION.md. No normal25activation.


## Native visual polish — 2026-11-27

Presentation-only Meshy integration, parent-space scale/planting correction, mobile Forsaken troop fallback, readable resource/civic fallback choices, construction cues and supply-ring visibility verified in native Windows. Actual Unity transform/footprint checks pass. No reference numbers or server rules changed; no new parity certification. Linux runtime remains untested by user direction. Evidence and limits: docs/qa/VISUAL_POLISH_2026-11-27.md.
