## Erebos V5.1 finish — seam, crossings, and the cast card (2026-12-15)

Same three flags. The straight bridge split and the procedural bank rocks are gone. The deck is the full bridge image, with a curved lip over the near parapet. Legal marches cross Mist, Dawn, Frost, and Dusk in both directions. The march path was not moved. Center miss on the deck is 0. Id 49 cast once and paid 36 gold. Id 24's own clip ends at gold 922. Rage pixels track the bar, and the cast frame is empty. Fight frame-interval P95 is 5.587 ms. GPU timing was unavailable. The Iron Gate wall stays open. Owner visual approval is pending. Check: `python scripts/check_erebos_v51.py`. Report: `docs/qa/evidence/erebos-v5-1/finish/REVIEW.md`.

## Erebos V5.1 candidate — the crossing and the fight (2026-12-15)

Needs `--thrones-erebos-review`, `--thrones-erebos-v5`, and `--thrones-erebos-v5-1`. Either missing flag leaves this pass off. V4 and V5 players were not rebuilt. No kingdom connection, no server rule, no save, and no Mana or Aether change. The fixture already has one campaign win. Mist Bridge art is parked on the existing route. Forsaken id 49 cast Solar Fury once and delivered 36 gold once. Fight CPU P95 is 5.572 ms, with no sample over 16.67 ms. GPU timing was unavailable. The follow clip is 40.567 s and 1217 decoded frames at 30 fps. The gate wall is still the baked image. Owner visual approval is pending. Check: `python scripts/check_erebos_v51.py`. Report: `docs/qa/evidence/erebos-v5-1/REVIEW.md`.

## Erebos V5 candidate — offline review (2026-12-15)

Both `--thrones-erebos-review` and `--thrones-erebos-v5` are required. The V5 flag alone does not build a review. V4 stays at `dist/Erebos-Review` and `docs/qa/evidence/erebos-v4`. No kingdom connection, no server rule, no save, and no Mana or Aether change. The fixture already has one campaign win. One Forsaken attack cast Solar Fury once and delivered 36 gold once. Fight-only CPU P95 is 10.126 ms, with no sample over 16.67 ms. GPU timing was unavailable. The clip file is 17.680 s and 442 frames; the player wrote 702 raw frames. The Mist Bridge march still meets the anchor and misses the painted arch. Owner visual approval is pending. Check: `python scripts/check_erebos_v5.py`. Report: `docs/qa/evidence/erebos-v5/REVIEW.md`.

## Erebos V4 offline review — live presentation (2026-12-15)

Opt-in `--thrones-erebos-review` only. Legacy and `--thrones-world-v2` stay on their own launches. The clock runs unless `--thrones-erebos-freeze` or the evidence stills hold it at 18 seconds. Soldiers, marches, Rage, and Solar Fury stay inside the offline fixture. No kingdom connection, no server rule, and no production deploy. Owner visual approval is withheld. Trees stay still because the demo does not sway them. Live profile without screenshots, GTX 1080: idle median 5.079 ms (worst 7.093), scroll median 6.504 (worst 9.379), zoom median 5.819 (worst 9.468), combat median 13.740 (worst 17.591). An earlier frozen pan's single 92.018 ms sample did not recur. Browser HUD-off placement error: grove 0.37, fields 0.43, full 0.59. Video: `docs/qa/evidence/erebos-v4/player/erebos-live-60s.mp4` (60.000 s, 1440×888, 1800 frames). Check: `python scripts/check_erebos_review.py`. Report: `docs/qa/evidence/erebos-v4/REVIEW.md`.

## Myth automation hub — local orchestrator (2026-12-14)

Infrastructure only. No gameplay, balance, schema, or visual-repair change. The hub in `tools/automation/` queues tasks and serves `http://127.0.0.1:18770/`. Codex CLI 0.167.0-alpha.3.2 is logged in with ChatGPT. A disposable review reached Codex and received a usage limit for 7:34 AM; the task stayed `WAITING_FOR_QUOTA` and no credits were purchased. Cursor Agent CLI is not installed, so that adapter stays UNAVAILABLE. Overnight mode stays off. Check: `node --experimental-strip-types --test tools/automation/src/self-check.test.ts`. Evidence: `docs/qa/evidence/automation-hub/`.

## World V2 phase 1B — road facing and material slots (2026-12-12)

Opt-in presentation only. `--thrones-world-v2` stays off. The road triangle order `(row, next row, row+1)` faced down because `perp` is `(-dir.y, dir.x)`, so backface culling removed the ribbon. The corrected order faces up on all 336 triangles. The previous order on those same vertices faced up on 0%. `Cull Back` stays on. The river mesh was not rewound. Shoulder alpha blends only the outer band. A Unity import probe checked 27 catalog slots and deleted the diagnostic textures before the player build. The review-save march still crossed both deck ends and returned. Wood went from 49608 to 49694. No server rule change. Evidence: `docs/qa/evidence/world-v2/phase-1b/`. Material contract: `docs/world-v2/10-MATERIAL-INTEGRATION.md`. Temporary tiles are not final art. Visual approval remains pending.

## World V2 phase 1A — riverbed and material slots (2026-12-12)

Opt-in presentation only. `--thrones-world-v2` stays off. The review-save march still crosses the 5.4×2.3 deck: both ends, return, wood 49766 to 49850. No server rule change. The old `Mathf.SmoothStep(2.4, 7.5, north)` call treated a world distance as a 0–1 blend, so the north bank jumped to the clamp, and the road corridor was flattened onto the water plane at y 0.02. The channel is now carved. Minimum water-to-bed clearance on the ribbon is 0.222. Bridge water surface is 0.00, below the deck underside at 0.06. Upstream surface is 0.82 and the drop meets the pool. Normal launches skip the 4096 chart. Cold tile generation was 1630 ms; a cached launch built in 365 ms. Idle frame time on a GTX 1080 at 1600×900 was median 6.95 ms (V2) and 6.94 ms (legacy), without screenshot recording. Evidence: `docs/qa/evidence/world-v2/phase-1a/`. Layout: `docs/world-v2/layout/`. Material contract: `docs/world-v2/10-MATERIAL-INTEGRATION.md`. Temporary tiles are not final art. Visual approval remains pending.

## World V2 phase 1 — valley prototype (2026-12-12)

Opt-in presentation only. `--thrones-world-v2` stays off. Built-in Gamma pipeline, no URP, no server rule or schema change, no paid generation. The review-save march from `(130.36, 116.38)` to `frontier-112-112-wood` at `(107, 115)` is a 23.401-unit straight line. The 8.75-unit east wood cannot hold a deck. The capture scouts the west wood, gathers, and returns. Server samples entered both deck ends (along coverage -2.326 to 2.332) and wood rose by 86. Evidence: `docs/qa/evidence/world-v2/phase-1/`. Route: `docs/world-v2/10-PHASE-1-ROUTE.md`. Art request: `docs/world-v2/09-ART-PRODUCTION-REQUEST.md`. Ground bake about 25 s at 4096. Idle frame time median 6.94 ms on a GTX 1080; the journey recording is 28.57 fps of real frames, not a padded 30. Legacy world still launches without the flag. Visual approval remains pending. Meadow, road, water, and the limestone bridge boxes are temporary prototype materials.

## World V2 phase 0 — architecture audit (2026-12-12)

Documentation only. No gameplay, renderer, balance, or asset-generation change. Owner visual approval remains withheld. The audit recommends a hybrid chunked terrain plus illustrated props (option D), isolated behind a future `--thrones-world-v2` flag, with the current Built-in pipeline left in place. The 1024² ground atlas is treated as a density ceiling, and the painted bridge is not treated as a legal crossing until a server polyline enters its deck. Documents: `docs/world-v2/`. Baseline evidence: `3739bc00e656626c97ffe893b67fde1d8e167782`. No Meshy. No production deploy.

## Independent Timber Road visual review published (2026-12-12)

Evidence only. No gameplay, balance, or visual-repair change. ChatGPT-ready stills, 31 asset pairs, Valley reference, technical notes, importer discrepancy, and the 17.4 MB H.264 review clip are under `docs/qa/evidence/timber-road-world/independent-visual-review/`. Recorded verdict remains NEEDS FIXES. Bridge-deck crossing stays UNVERIFIED. Diagnostic fog-off frames are labeled separately from normal HUD gameplay. No Meshy. No production deploy.

## Timber Road map repair — bridge / river / ground (2026-12-11)

Presentation-only painted-mode repair. Bridge: removed ~96° river-Atan2 extra yaw so StoneBridge isometric deck/arch read. River: Cube→flat Quad channel with overlapped spans (white strip / joins). Ground: soft-alpha grade overlays + RGBA32 readable copies; ambient cloud radial disc. Journey décor cleared on citadel→bridge→yard corridor. Evidence: `docs/qa/evidence/timber-road-world/encore/morning/render-fix/` (REVIEW.md, before/after, toggles, gate-bridge-mill-recall.mp4). Player: `dist/TimberRoadWorld-Review`. Tests: timber-road sprites/terrain/encore sites. Ready for owner visual review — commander/NPC deferred. No Meshy. No production deploy.

## Timber Road morning review — Ione preview + gameplay pack (2026-12-11)

Local reversible Ione materials on Frontier Captain (paired portrait/¾/gameplay stills + idle→walk-proxy→turn→stop clip); soft contact-shadow fix; HUD+fog silent playthrough; fixture full/partial/empty sites; median/p95 before/after with recording disabled (≈6.94 ms @ 1600×900 VSync 1, GTX 1080). Review page: `docs/qa/evidence/timber-road-world/encore/OPEN.html` (35 links verified). Tests: `check_timber_road_encore_sites.py`, `check_timber_road_sprites.py`, `check_timber_road_terrain.py`. Publication rebound: Unity `TimberRoadEvidenceRefresh.Validate` on 6000.3.0f1 (114 scripts, fingerprint `f76566292dfcb0574772a68d50e04f8688e06b6f28667abc97259e126136625f`); refreshed `unity-current.json`, `unity-review.json`, and `runtime-sources.json` PrototypeClient binding; `check-combined-integration.py` and `check_premium_polish_evidence.py` pass. Not a roster replace. No Meshy. No production deploy.

## Timber Road Encore Passes 15–18 (2026-12-11)

Occupied-site gather particles, review OPEN.html/MORNING closeout. Ione remains owner-review-only. No Meshy. No production deploy.

## Timber Road Encore Passes 10–14 (2026-12-11)

Illustrated food/stone/gold/mana sites with capacity-% stock props; depletion contract tests; mounted gait diagonal fix; Ione retained as reversible art-direction reference only (not roster). Evidence: \docs/qa/evidence/timber-road-world/encore/\. No Meshy. No production deploy.

## Timber Road Overnight Passes 07–09 (2026-12-11)

March dust suppressed over painted river water; character/animation audit published under overnight evidence; MORNING.md closed overnight queue before Encore. No Meshy. No production deploy.

# Development report — 2026-11-21

## Timber Road Overnight Pass 01 (2026-12-11)

Baseline painted-world capture with distance-based road UVs, dedicated TimberRoadCutout shader (opaque atlas pads fixed), illustrated Greek citadel under `--thrones-timber-road-world`, and overnight atlases 03–11 imported for later passes. Evidence: `docs/qa/evidence/timber-road-world/overnight/01-baseline/`. Perf: ~6.94 ms avg @ 1600×900 Ultra (GTX 1080). No Meshy spend. No production deploy.

## Timber Road Overnight Passes 02–06 (2026-12-11)

Painted-mode river flow (\TimberRoadRiver\), cascade mist (\TimberRoadCascadeFx\), grades/shade (\TimberRoadGrades\), trees/understory dress, and yard haul props. Evidence under \docs/qa/evidence/timber-road-world/overnight/\. No Meshy. No production deploy.


## Timber Road painted-world opt-in — 2026-12-09 / illustrated sprites + terrain 2026-12-11

Presentation-only reversible look from `work/TimberRoad/` art direction. Flag `--thrones-timber-road-world` (default off). Ivory/terracotta/lapis Greek tints, timber-yard hoist, warmer meadow, resource-site motion, owned cargo cart, occlusion fade, city diorama light match, quieter HUD plates. Phase 2 integrates owned cutout sprites; Phase 2.1 recovers native 1536×1024 prop plates; Phase 3 wires Atlas 02 hand-painted terrain (`SunlitMeadow`/`WildflowerMeadow`/`GoldenDirtRoad`/`RockyRoadside`) into the realm ground bake with dual-frequency meadow sampling and irregular road shoulders. No Meshy spend. Interactive painted-mode visual review remains deferred. Details: [TIMBER_ROAD_20261209.md](qa/TIMBER_ROAD_20261209.md). Evidence: `docs/qa/evidence/timber-road-world/atlas/` and `docs/qa/evidence/timber-road-world/terrain/`. Checkpoint: gitignored `work/TimberRoad-QA/STATUS.md`.

## Premium presentation polish — 2026-12-06 (verification through 2026-12-09)

Owner-directed presentation/rendering implementation is verified on published baseline `06c324e`; final publication is pending. Original Myth culture silhouettes, the painted palette and Built-in/Gamma rendering remain. Server prices, timers, rewards, combat, fog/access authority, protocol 17 and save formats are unchanged. No paid art services are used. Existing unrelated texture metadata/ProjectSettings and the original source save are preserved.

Unity 6000.3.0f1 passed 12 source-bound assertions across 21 inputs for the final font-measured formation/strict-capture build (latest actual review 2026-12-09 11:15:23.981 UTC after property-preserving asset whitespace cleanup): finite DTO field preservation, scenery conservation/state/idempotence/fallback, texture sampling, persisted mapped-material states and preview isolation. The fixture verifies all 50 live server formation fields. Native city/world/commander views were inspected, and the final city inspector supports picking, scroll zoom and Home/Fit with camera controls clear of the World Switch. A normal copied-save Citadel 1 → 2 job showed working/completed feedback and survived server restart with Citadel 2, stone 110, gold 925 and no active job; existing legacy progression is retained.

Stationary 1600×900 Ultra samples from the build with the city camera fix on i5-11400 / GTX 1080 each record 600 intervals after 12 seconds of warm-up: World average 6.944530 ms / p95 6.951552 ms / max 6.959892 ms; City average 6.944509 ms / p95 6.951849 ms / max 6.959999 ms, with actual city RenderTexture 2× MSAA. Both have zero sample warnings/errors and stable focus/page/configuration. These short vSync-paced observations are not isolated CPU/GPU timings, a before/after speedup or busy-battle/device acceptance. The 107-command publication plan passed for that build; subjective frame scores and limits are recorded. Compact native input passes at 852×393 with simulated 44-pixel left/right cutouts: entry options scroll into reach, resource rows remain readable, covered controls stay inactive and + closes the popover. This is a desktop simulation; physical Android remains unverified. The earlier capture helper could accept passive wood income after recalling before positive cargo; its preliminary PASS is excluded as delivery proof. The strict helper passed copied-save replays on ports 8131 and 8132: positive cargo 80, a new matching Delivered report for 80 food, zero active marches and all 900 selected infantry restored. The final desktop replay excluded two prior delivery IDs; older reports cannot satisfy the check. All five historical captures were byte-restored; nine checker test groups exercise 76 invalid proof cases. The final desktop and compact formation frames show the font-measured footer inside the body, unobstructed action row and one-line ALL READY label. The final build exited 0 with a 667,648-byte player and 534,409,700-byte client ZIP. The original QA profile name and four application display preferences are restored without changing session credentials; owned QA clients are absent and temporary ports 8130/8131/8132 are closed. The source save remains hash-identical. All 108 required publication commands passed on 2026-12-09, with 514 server tests passed and the same five platform-fixture skips; every required command ran. The actual Unity and current evidence validators passed again after whitespace-only asset cleanup. Only the scoped commit/push and confirmed remote SHA remain pending. Broader authored-art, device, crowd and performance acceptance stays open. Detailed evidence: [PREMIUM_POLISH_20261206.md](qa/PREMIUM_POLISH_20261206.md).

## Desktop PC package + auto-refresh — 2026-12-06

Stable Windows playtest lives at `dist/Desktop` with a Desktop shortcut `Thrones of Myth.lnk` (bronze throne icon). `scripts/refresh_desktop_pc.ps1` rebuilds that package from Unity and rewrites the shortcut. `publish_task.py --push` runs the refresh after a successful `origin/main` update (best-effort; Unity failure does not undo the push). Icon sources: `client/Assets/ThronesOfMyth/Art/Branding/AppIcon.png`, `packaging/windows/ThronesOfMyth.ico`.

## Android Play Internal rebuild tooling — 2026-12-05

Recovered from parked stash onto `main`: `AndroidReleaseAabBuilder` (package `com.thronesofmyth.kingdom`, versionCode 2, targetSdk 36, landscape L/R only, 16 KB linker flag, optional upload-key env), `AndroidSizeReducePass` + texture overrides + `MeshyCandidatePaths`, `scripts/measure_android_play_aab.ps1`, and `client/ProjectSettings` release identity. Upload keystore env still absent on this machine (debug signing only). Device/HTTPS guest HUD capture remains a named blocker when adb/HTTPS are unavailable. Play Console upload stays with the owner.

## Form March / Recall presentation — 2026-12-04

Presentation-only: `MarchCopy` labels keep server `activeMarches`/`marchSlots` distinct from selected/field troops so “0/N marches deployed” and “1,000 troops selected” can both be true before Send. Renamed New Troops→Form March and MARCH→SEND; elide long player/commander names; thumb RECALL/RETURNING. Disposable guest gather→Returning→one Delivered→dissolve→form-and-send again via `node scripts/form_march_recall_playtest.mjs`. Evidence: `docs/qa/evidence/form-march-recall-20261204/`. Launcher: `docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Form March Recall.cmd` → `dist/WindowsHost18080-FormMarch`. Host 18080 untouched. Commands: `python -X utf8 scripts/run_presentation_contracts.py` (17196); `node scripts/form_march_recall_playtest.mjs`. Publication rebound: Unity `CombinedIntegrationReview.Validate` on 6000.3.0f1 (101 scripts, fingerprint `f45854fe7747457dc31178da6beefb67247ac78e52cd629e538abbd6a7c61eac`); refreshed `docs/qa/evidence/combined-integration/unity-current.json`, `runtime-sources.json`, and `docs/qa/evidence/recovery/map-camera.json` StrategyCamera binding.

## Landscape HUD safe-area / cutout — 2026-12-04

Presentation-only continuation of the painted HUD: `HudSafeArea` + `--thrones-cutout` insets City/Search/resource chrome, target cards and immersive city panels clear of a simulated left camera island at landscape 16:9 (1280×720) and 20:9 (1600×720). Draw and hit rects share the same geometry; drag and pinch (multitouch or Alt+vertical desktop stand-in) cancel selection/orders; selected GATHER/ATTACK docks in the bottom thumb zone beside City/Kingdom. Evidence: `docs/qa/evidence/hud-safearea-20261204/` (DEVICE.txt + native GameplayQA frames). Launcher: `docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd` → `dist/WindowsHost18080-HudSafeArea`. Host 18080 playtest.sqlite preserved. Commands: `python -X utf8 scripts/run_presentation_contracts.py` (17191); Unity `WindowsPlaytestBuilder.BuildClientOnlyFromCommandLine -thronesClientPackage WindowsHost18080-HudSafeArea`.

## Phone HUD painted icons + accent props — 2026-12-04

Presentation-only: MythHudIcons paints Food/Wood/Stone/Gold and City/Kingdom/Search/March/Recall emblems for phone-scale (720x1280) chips; Reference HUD strip uses those four ordinary resources (Aether stays in +). Restored sparse WheatSheafStack / TimberFencePost / ClayAmphoraStack map placements from 553dde7a using existing models. No reward, cost, claim, fog, route, schema or numerical change.

Native Existing Host 18080 (playtest.sqlite, not wiped): City ↔ Kingdom, Frontier Fields gather card, New Troops with Frontier Captain portrait. PlaytestHerald reserveUnits empty so cargo Recall was not completed. Evidence: docs/qa/evidence/hud-icons-20261204/. Launcher: docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd → dist/WindowsHost18080-HudIcons.


## Overnight Meshy PBR polish + gallery — 2026-12-01

Presentation-only Meshy candidate materials: lower `GlossMapScale` (map kits
~0.28, foliage ~0.16) and `_BumpScale` 0.62 so kingdom-map lighting no longer
washes stone/timber into plastic highlights versus Meshy's IBL viewer. Gallery
capture uses WorldView-like trilight ambient, warm key + cool fill, soft
shadows, 4x MSAA. Recaptured 34/34 PNGs under
`docs/qa/evidence/overnight-meshy-gallery/`. Commands:
`python -X utf8 scripts/check_overnight_meshy_gallery.py`; Unity
`OvernightMeshyGalleryReview.Capture` → `OVERNIGHT_MESHY_GALLERY_PASS`.

## Overnight UI checkpoint 2 - 2026-12-01

Target-first dispatch with server preflight, real commanders/reserves/AP, recovery
identity and cancellation cleanup. Native two-layout attack/gather; 2,800 Stone
Recall delivery credited once; 900 reserves restored and reusable. 17,181 C#
contracts and actual Unity review pass. docs/qa/overnight-ui/CHECKPOINT_2.md.

## Overnight UI checkpoint 1 - 2026-12-01

Editable reference-sized city/kingdom HUD and empty-home-shell guidance fix.
17,175 presentation checks and actual Unity compile/topology review passed.
Native fresh Greek guest city/world/search/Escape exercised at 1280x720.
See docs/qa/overnight-ui/CHECKPOINT_1.md for scope and remaining work.

## RoK permanent-clear kingdom fog — 2026-11-29

Unexplored land stays fogged; once explored, land stays clear permanently (after scout/march recall and reconnect) and shows live public map state. Removed explored-unseen memory veil and lastKnown map markers. Enemy marches and private scout/recon details stay vision- or report-gated; march routes unchanged. Evidence: `research/parity/features/rok-permanent-clear-fog.md`, approval `research/parity/approvals/rok-permanent-clear-fog.json`, `docs/qa/WORLD_FOG_PERMANENT_CLEAR_20261129.md`. Package `dist/PermanentClearFog20261129/`. Commands: `node scripts/rok_permanent_clear_fog_check.mjs`; `python -X utf8 scripts/check_world_fog_permanent_clear.py`; exploration/core-corrections/gameplay-parity/multiplayer-readiness/scouting regressions; presentation contracts 17,154; `CombinedIntegrationReview.Validate` fingerprint `a7d641d304c77a13de7439eabdf30e61e2180fc0a928107a90a2966208f81917`; `python -X utf8 scripts/check-combined-integration.py`; `python -X utf8 scripts/check_parity.py`; full `scripts/publish-tests.json`.

## World art playthrough close-out (Prompt 5) — 2026-11-28

Dissolve loop evidence (`scripts/world_art_playthrough_p5.mjs`): return stays visible, cargo settles once, slot frees, fresh form-and-send. Schema-28 idle primary/secondary dissolve into reserves so Form march cannot be bypassed; troops conserved; numeric migration skips empty commander ids. Windows package `dist/WorldArtPass20261128/` (`Game/ThronesOfMyth.exe`), ZIP `dist/Thrones-of-Myth-WorldArtPass20261128.zip`. Native evidence under `docs/qa/evidence/world-art-pass-20261128/{before,after,move,playthrough}/` including 8s camera MP4 and paired stills. Meshy spend still 0/520. Evidence: `docs/qa/WORLD_ART_PLAYTHROUGH_20261128.md`. Commands: `node scripts/world_art_playthrough_p5.mjs`; `python -X utf8 scripts/check_rok_contract.py`; `python -X utf8 scripts/check-combined-integration.py`; full `scripts/publish-tests.json` via `work/run_publish_plan_p3.py` (DONE all ok).

## Three-state fog (Prompt 4) — 2026-11-28

Presentation-only veil from existing `exploration.explored` + `exploration.visible`: undiscovered opaque, explored-unseen soft memory, live vision clear. Point-filtered cover avoids edge shimmer. lastKnown privacy unchanged. Evidence: `docs/qa/WORLD_FOG_THREE_STATE_20261128.md`. Commands: presentation contracts 17,154; `python -X utf8 scripts/check_world_fog_three_state_p4.py`; `CombinedIntegrationReview.Validate` fingerprint `4393ce4f8d5da2aa5bb0e548de7973e25347d077b8096a0c46c427e73e1e5f36`; `python -X utf8 scripts/check-combined-integration.py`; `python -X utf8 scripts/check_parity.py`; full `scripts/publish-tests.json`.

## World art landmarks / Forsaken (Prompt 3) — 2026-11-28

Presentation-only fort/stronghold/beacon/Forsaken readability: Godbreaker bailey + dual banners distinct from alliance fort; inactive beacons slim beside camps; ForsakenShelter stays off so patrols do not carry a building mesh. Zero Meshy credits (remaining 520). Evidence: `docs/qa/WORLD_ART_LANDMARKS_FORSAKEN_20261128.md`. Commands: Unity `VisualPolishValidation.Validate` 9/9; `CombinedIntegrationReview.Validate` fingerprint `b815af1d509a92f1e5f954734353ab94877ba0358dd90960d66cfb5434891541`; `python -X utf8 scripts/check_parity.py`; `python -X utf8 scripts/check-combined-integration.py`; `python -X utf8 scripts/check_world_art_landmarks_p3.py`; presentation contracts 17,154; full `scripts/publish-tests.json`.

## World art borders / pits / passes (Prompt 2) — 2026-11-28

Presentation-only rocky borders, cosmetic pits, sealed vs open pass gates, and modular wall-end / seal plugs. ProvinceRidge and BorderRock plant on TerrainHeight; Limestone Meshy rocks stay off. Zero Meshy credits (remaining 520). Evidence: `docs/qa/WORLD_ART_BORDERS_PASSES_20261128.md`, ledger `docs/qa/evidence/world-art-pass-20261128/MESHY_LEDGER.md`. Commands: `python -X utf8 scripts/check_parity.py`; `python -X utf8 scripts/check_recovery_a_evidence.py`; Unity `CombinedIntegrationReview.Validate` (fingerprint `9996282f30ee903c2282c57a555ef4fe5766ee1034568be735ca5edb1d776b02`); `python -X utf8 scripts/check-combined-integration.py`; `python -X utf8 scripts/check_world_art_borders_p2.py`; presentation contracts 17,154; full `scripts/publish-tests.json` (513 pass / 0 fail / 5 skips).

## World art look pass (Prompt 1) — 2026-11-28

Presentation-only kingdom terrain look: broader grass color range, stronger road and clearing earth beds, cooler limestone BorderRock tint, sun/ambient/shadow retune, MeadowDetail scale 22, terrain gloss 0.03. Zero Meshy credits (live balance still 520). Evidence: `docs/qa/WORLD_ART_LOOK_PASS_20261128.md`, ledger `docs/qa/evidence/world-art-pass-20261128/MESHY_LEDGER.md`.

## March lifecycle dissolve — 2026-11-28

Owner-directed form-at-deploy: join leaves an empty founding shell with starter
troops in reserves; Form march drafts then `form-and-send` departs; recall keeps
the march visible until home; `dock()` settles cargo once then dissolves; combat
defeat sends wounded to the House of Renewal and returns survivors to reserves
with no recovering Home card. Schema 29 migrates idle home formations into
reserves. Client OwnMarches shows deployed armies only; empty slots say Form march.
Commands run: `python -X utf8 scripts/check_parity.py` (bound dissolve acceptance);
`node --test` core-corrections dissolve/form-and-send; progression, war, world,
army-control; casualties hospital-share suite; full `scripts/publish-tests.json`
path including forsaken recalibration (`node scripts/forsaken-calibration.mjs`)
and Unity `CombinedIntegrationReview.Validate` (fingerprint
`f2fc383014e43c3160ae782f207b96b6a62e444054251625a02cbdf4d6ff1ecb`). Feature
evidence: `research/parity/features/march-lifecycle-dissolve.md`.

## World-map HUD redesign — 2026-11-28

Presentation-only world HUD layout. Marches stay visible; Sites and Forsaken share
one tabbed body; locked slots collapse to a summary; First Steps shows one CTA;
the selected target keeps route status plus one March action. No server mechanics
or numbers changed. First-march recovery and homecoming guidance preserved.
Native WindowsHudQA on isolated port 61734 (Fresh Handoff): complete gather through
cargo Claim at 1600×900; search→target→March readable at 1280×720, 1600×900, and
1920×1080. Evidence: `docs/qa/WORLD_MAP_HUD_REDESIGN_20261128.md`. Presentation
contracts 17,154 passed (`python -X utf8 scripts/run_presentation_contracts.py`).
Remaining: OneLine truncation on the narrow target card and Sites footer at
QuestWidth 236 / RailWidth 228.

## First Steps homecoming and campaign handoff — 2026-11-28

After first-march return, cargo delivery and Citadel→campaign handoff, First Steps
and the quest HUD name the latest report credit (`OutcomeSummary.Credited`), the
next action (Recall / Claim / Go) and the named chronicle objective (GatheringHint
reuse). Countdown and Reports unchanged. No server mechanics or numbers changed.
Native Homecoming Guest on port 61882: victory credit, panel-close Recall, mid-return
restart to Citadel, countdown, handoff, gather delivery Claim, already-complete
restart. Fresh Handoff on port 61883 through victory credit and Gather 40 wood
handoff. Evidence: `docs/qa/FIRST_STEPS_HOMECOMING_HANDOFF_20261128.md`.
Presentation contracts 17,043 passed (Gameplay-feel 127).

## First Steps clear next-action — 2026-11-28

Fresh guest play showed step 1 auto-completing on city entry with no toast, so the
player landed on 2/8 without an intentional click. Guide buttons now name the exact
action (Inspect Citadel, Meet the Captain, Find Forsaken, …) in city, world HUD and
open menus, and a toast announces each completed step plus the next title. Fog and
gate rules are unchanged. Native replay on isolated port 61881: Enter → Inspect
Citadel toast → Meet Captain toast → Prepare → Find Forsaken → accepted attack march
in ≈318s (operator/capture overhead). Captures and UTC stamps:
`docs/qa/FIRST_STEPS_CLEAR_ACTION_20261128.md`. Presentation contracts 17,036 passed.

## First-march target recovery — sole-owner native QA, 2026-11-28

Combined pending guidance/preview work after Cursor paused. Normal March buttons now
preflight and recover; disappearing selections explain the lost target; guidance
cancellation uses owner/server/march guards and finally cleanup. No server production
mechanics changed. Actual combined Unity 6000.3.0f1 player: two unmodified fresh Greek
layouts accepted first attacks at 33.758s and 37.350s, zero rejected march orders.
Native HUD Recall returned 1440 wood once, with one delivery report and an empty
cargo hold. Partial step-6 resume and post-claim authority restart passed; the reward
stayed Claimed and delivered metric stayed 1440. A separate memory-only fixture
verified sealed-gate primary-button denial, Find reachable choosing a farther legal
site, and an accepted gathering march. C#17031 and focused server15 passed. Natural
moving-target disappearance and timed profile-switch races were not forced natively.
See `docs/qa/FIRST_MARCH_TARGET_RECOVERY_2026-11-28.md` for retained captures, limits
and exact evidence. Zero Meshy credits.

## First Steps Windows replay and presentation repairs — 2026-11-28

Played the published Windows build from a fresh guest for 10:09 on an isolated
kingdom, then built and replayed the repaired Unity 6000.3.0f1 client. Kept guidance
visible in modal pages, explained delivered-versus-carried gathering progress with
the existing Recall command, and retained a completion/campaign handoff after
Citadel 2. No server mechanics or numbers changed. Partial step-6 guest resume
worked with unchanged kills/gold/claimed ids. Formation submission took 24.729s
before and 19.835s after; first accepted march took 40.171s before and 89.177s after
because the fresh spawn exposed discovery/moving-target friction. This is not a
controlled timing improvement. Native cargo Recall remains untested in the repaired
player because the guide chose a cross-gate remembered resource; pure cargo cases
pass. Presentation 17,016 checks, focused server 11/11, actual Windows build, and
Unity integration validator passed. Timestamped captures and explicit remaining
checks: `docs/qa/FIRST_STEPS_2026-11-28.md`. No Meshy credits or other paid calls.

## Release candidate from the published UI commit

The Windows and Linux playtest packages were built from clean `23f58ceb23fd3fa0da729e3face4445e2714305a`. Both manifests say version 0.45.0, protocol 17, and dirty false. The publication plan passed: 95 commands, including the server suite at 511 passed, 0 failed, and 5 Linux-only skips. The new Windows executable was not clicked. The Linux player is a StandaloneLinux64 ELF and was not executed: this machine's WSL disk is full and has musl rather than the glibc loader. The shared server modules match; the Linux archive also carries four unimported reference-city files, so its server digest differs. Details, hashes, ports, and tomorrow's checklist are in `docs/qa/OVERNIGHT_HANDOFF_2026-11-21.md`. The production save hash stayed `699A555BF038E28082626EDA55F9F5F53B725DF021FEF5FED2D9989700744101`.

## Daily, event and campaign controls stay readable

The daily chest row at 1280×720 and interface scale 1.0 kept each column at its 90-pixel minimum inside the scroll view. "Locked" wrapped to "Lock" / "ed", reward names broke mid-word, and the Event hub toggle was not a row the player could use. At a maximized 1920×1009 window with the interface slider at 113 percent, the six chronicle titles shared one row and the last title was cut off at "VI · A".

Chests now flow at a 168-pixel minimum, so five chests sit on one row and "Locked" stays one word, with the point requirement under the button. Daily activity, alliance weekly goals, seven-day rewards and the event hub share one tab grid. Chronicle titles use a 240-pixel cell and a taller row, so "V · Raise the Banners · Locked" and "VI · An Oath at Dawn · Locked" are both visible. Disabled activity, login, event, season, hospital, training, commander, campaign and journal actions say why they are locked. Scheduled events still show a claim control. A family that is not scheduled says "Not scheduled" and "No score or reward is enabled for this event family." and has no claim button.

No reward amount, claim id, season power formula, cost or duration changed. The existing activity, event, season and social tests passed: 39 tests, 0 failures. The presentation contracts passed, including the chest-column and tab-row checks at 1280×720 and 1920×1080 for scales 0.85, 1.0 and 1.15. Native play used the rebuilt client on isolated port 8106. Screenshots: `docs/qa/evidence/ui/`. The 1280×720 scale-1 before and after are the Mason window and the review client. The 1920 check is that client maximized; the client area was 1920×1009 because of the taskbar, not a hidden 1080-pixel client. The slider reached 113 percent at that size, not a displayed 115. Scale 0.85 was not played as its own native screenshot. No frame-time recorder was started, so no FPS number is claimed.

## City jobs — one spend, one completion, one bounded restart

Mason, a fresh Greek city, joined an isolated kingdom on port 8105. The client was the already-built Scout window, footer `THRONES OF MYTH · 0.45.0 · d9c7ee07 · modified sources`. The server advertised that identity so the existing executable could connect. No cost, duration, batch, queue size, five-second cadence, stockpile formula, or eight-hour offline bound was changed. The five-level city profile stayed the only active profile. No save was converted to a 25-level city.

Production is paid by the city tick, not by a collect button. Founding supplies were the receive action: the button disappeared after one acceptance, and the resource packs were left sealed. At Citadel 2 and Vault 1 the Fields card said the stockpile was 850,000. After the Citadel reached 3 it said 900,000. Farm level 2 with Blessings of Plenty rank 1 read 4.6 food every five seconds. Farm level 3 read 6.9. Sacred Grove level 2 read 4 wood. Titan Stoneworks level 1 read 2.3 stone. Those are the existing `2 × level` payment with the existing 15 percent rank.

Each accepted order spent its on-screen quote once and finished once. Citadel 2 was 100 wood / 40 stone / 75 gold and 20 seconds, and stone and gold stayed at 110 and 925. Temple of Echoes was 60 wood / 30 stone / 40 gold and 12 seconds. Athenaeum of Ages was 70 wood / 40 stone / 50 gold and 12 seconds. Blessed Fields level 2 was 80 wood / 40 gold and 24 seconds. Sacred Grove level 2 was 80 food / 40 gold and 24 seconds. Titan Stoneworks was 20 food / 40 wood and 12 seconds. Citadel 3, after the Stoneworks prerequisite was met, was 200 wood / 80 stone / 150 gold and 40 seconds; gold moved from 725 to 575 and stayed there. Blessed Fields level 3 was 140 wood / 70 gold and 36 seconds; gold moved from 575 to 505. Blessings of Plenty rank 1 was 20 food / 30 wood / 30 gold and 12 seconds; gold moved from 755 to 725 before the Citadel spend, and the card then read rank 1 of 3. The Hall of Spears order for 100 Oathguard spent 5000 food and 5000 wood once and kept job id `3b83d495-5e51-4c69-85e0-1e1306b8daa3`.

Clicks that were not ready spent nothing. Hall level 2 before the Citadel said "Upgrade the Citadel first." Blessings of Plenty before the Athenaeum said "Athenaeum level 1 required." A second click on a running structure said "This structure is already under construction." Athenaeum level 2 said "Not enough resources" while stone was 40 and the quote was 106. Citadel level 4 said "Hall of Spears level 3 required" and showed 300 wood / 120 stone / 225 gold and 60 seconds. Blessed Fields level 4 said "Upgrade the Citadel first" and showed 209 wood / 105 gold and 48 seconds. A second training click said "More resources required: 5000 food / 5000 wood." Rank 2 of Blessings of Plenty said "Athenaeum level 2 required" and showed 80 food / 120 wood / 120 gold and 24 seconds.

The Builder's Hourglass refused the Oathguard job while construction was empty: "No construction job is active." With Citadel level 3 running, the hourglass listed only that construction job. The same was true for Blessed Fields. The accepted use said other jobs do not advance, spent the one hourglass, and finished Fields. The receipt read "Removes up to 1 seconds from Blessed Fields" because about one second remained when the server applied the item; the unused part of the minute was not returned. Gold stayed 505, the hourglass count went from 1 to 0, and Echo of Haste stayed at 2. The Oathguard job id was still there. An unselected Echo of Haste click said "Select a compatible active job" and left the stack at 2. The experimental reference city was not opened.

The port 8105 process was stopped and started again on the same `work/city-kingdom/world.json`. The gap was the real outage, about one minute, not a rewritten timestamp. After catch-up the client reconnected as Age of Myths, Citadel 3, gold 505, Fields level 3, and the same Oathguard job still counting down. Reserves stayed 900, so the training job was not paid early and was not deleted. Over the 75 seconds from the pre-stop reading to the first settled save, food rose 97, wood 64 and stone 32, which is fourteen five-second payments at 6.9, 4.6 and 2.3. Gold did not move. Screenshots: `docs/qa/evidence/city/`. No new server test was added: the accepted and refused paths already match `server/city.test.mjs`, `server/persistence.test.mjs` and `server/inventory-orders.test.mjs`, and no mismatch was found to correct.

## Scout, fog and search — one gift, one refusal, no action points

Surveyor, a fresh Greek city, joined an isolated kingdom on port 8104. Auto explore ran at the existing Outlook values: speed 7.0, reveal 9, survey 0.80s. Explored land grew past the starting ring, from 20 cells to several thousand, and the scout stayed outbound. Action points stayed 1500. A second coordinate send while that scout was out returned "Your scout is already deployed. Recall it or wait for its return."

The discovery journal listed Olive Rest of the Low Road as ready: 80 food, 60 wood, 25 gold, 40 commander experience, and 1 Harvest Satchel. Claim gift was accepted once. Gold moved from 1000 to 1025, and the journal changed to 1 claimed. The claim button was gone. A later `finding-claim` for `olive-rest` returned "That gift has already been claimed." and gold stayed 1025. The Whispering Cleft was known and not investigated. Claiming it returned "Investigate this place with a scout before claiming its gift." and the cave stayed unclaimed. A completed cave was not claimed from this client because none had finished investigation.

The kingdom was stopped and started again on the same save. The new client, footer `THRONES OF MYTH · 0.45.0 · d9c7ee07 · modified sources`, resumed Surveyor. Gold was still 1025, stone 150, action points 1500, and the resource list still named Suncrest Grove, Amber Vein, Sacred Grove and Golden Vein. Search found a Forsaken camp on a legal route. During the cooldown the button read "Wait 18s" and the reason was "Wait 18s before searching again." The Chronicle minimap moved the camera to a mountain line, and Home [H] brought it back to the city. A right-click past that line said "No authorized gate route from this march to that destination. A scout can still survey it. Scouting follows the physical route and spends no action points." The Frontier Captain stayed in the home formation. The same preview over HTTP was unauthorized, with an empty route, and a scout preview of that point stayed authorized. Neither changed action points.

A second city, Ledger, saw Surveyor with only the public card: alliance, civilization, construction, id, map visibility, name, research and terrain. Food, troops, findings and explored cells were absent. Ledger's own exploration was the starting 21 cells and 0 findings, while Surveyor had thousands of explored cells. Ledger did not have Olive Rest. One private survey report, with one camp and no armies, was written after a redirect onto the scout's current tile and was still in the save with action points at 1500. Screenshots: `docs/qa/evidence/scout/`. The 1280×720 window was the first session. The 1920×1080 check is the same client maximized on the 1920×1080 display.

## Two clients — separate cities survived restart; they did not fight

Herald, a Greek city, and Banner, a Japanese city, joined one isolated kingdom on port 8103 from two windows of the already-built Inventory client. The footer read `THRONES OF MYTH · 0.45.0 · 84b3148a · modified sources`. The server advertised that same client identity so the existing executable could connect. No gameplay rule was changed to make them meet. Herald's home is about (159.5, 238.2) in the Outer Marches. Banner's home is about (18.5, 26.6) in the First Frontier. The distance is about 254.3. The passes stay sealed, so a field march from one province to the other is not a legal route, and a defended pass fight is not available.

Each city paid its own Citadel level 2 quote: 100 wood, 40 stone, and 75 gold. The server was then stopped and started again on the same save. Both windows came back with a green connection mark. The label is clipped to `Connec...` at this window width. Herald was already Age of Oaths and Citadel 2. Banner's paid upgrade finished on catch-up and also read Citadel 2. Stone stayed 110 and gold stayed 925 on both cities, so the quote was not refunded and was not charged a second time. Troops stayed 900 and 900. Inventories stayed empty. Battle reports stayed at 0 because no attack was accepted. Food and wood kept accruing separately: at the authenticated read after reconnect, Herald had 10364 food and 10264 wood, and Banner had 10338 food and 10238 wood. Explored land stayed separate as well, 19 cells and 0 findings for Herald, 21 cells and 1 finding for Banner.

Each player's snapshot hid the other city. `mapVisible` was false, and the foreign card contained no food, wood, stone, gold, troops, inventory, wounded, reports, or explored-cell list. Kingdom events on that snapshot were empty. Herald's attack on Banner returned HTTP 400: "That enemy march is outside current allied vision. Scout the area first." Herald's rally returned "Join an alliance before leading a rally." Banner's garrison returned "Choose a completed structure held by your alliance." No battle, rally, or garrison was stored.

Native two-client combat was not completed. These two windows never formed armies against each other and never exchanged a report. The deterministic coverage is a different world: `server/two-player-privacy.test.mjs` seeds two fresh cities into Dawn Reach, has them pay the existing Citadel quote, marches them until the existing vision rule allows one attack, and fights that attack to the end. The loser takes the existing 225 severe wounds, each side still totals 900, gold and stone do not move, both copies of the report share one id, a third city cannot read it, and a reload keeps that single report. Screenshot of the reconnected native pair: `docs/qa/evidence/pvp/reconnect-herald-and-banner.webp`.

## Native training — three classes, one finished batch, one promotion

Muster, a fresh Greek city on an isolated kingdom at port 8101, used the published Overnight client (`d57c38baa44f0a6e5b99da75d07fa8ca8ba926ef`) against the existing fifteen troop rows and the one Hall of Spears. No batch size, cost, duration, or building table was added. Siege stayed a sentence on the training screen: "Siege training is closed. Costs, stats, load, speed, power and a separate facility are not verified." There was no siege row to click. The server rejects `targetId` `siege`.

Tier I quotes, before any order, were Train 100 Oathguard for 1500s at 5000 food / 5000 wood, Train 100 Dawn Archers for 1500s at 4000 food / 6000 wood, and Train 100 Dawn Riders for 1500s at 6000 food / 4000 wood. Dawn Riders were disabled with "Citadel level 2 required." After the Citadel reached level 2 through the city screen, that lock cleared. A click while food was short showed "More resources required: 6000 food / 4000 wood" and spent nothing. The three orders then spent those quotes once. A fourth click, with the queue at 3/3, showed "Training queue is full." and spent nothing. Cancelling the waiting Dawn Riders job returned 6000 food and 4000 wood once; the button disappeared. Restarting only the port 8101 process kept the Oathguard job counting down from the time already elapsed and kept the Dawn Archers job waiting. The client reconnected and showed the same two orders.

The Oathguard batch finished in real time. Reserves became exactly 100 infantry, the Dawn Archers job became the head at 1496s of its original 1500s, and a later read still had 100 infantry. Higher tiers stayed locked on the live button: Tier III "Citadel level 3 required.", Tier IV "Citadel level 4 required.", Tier V "Citadel level 5 required." The static tier sentence also names the Hall of Spears, the Athenaeum, and the research rank. The button reason is the gate that blocks the click.

Promotion needed Hall of Spears 2, Athenaeum of Ages 2, and Veteran Oaths. Those were bought through the city and research screens: Athenaeum level 2 was 185 wood / 106 stone / 132 gold and 24 seconds; Hall of Spears level 2 was 106 food / 159 wood / 53 stone and 24 seconds; Veteran Oaths rank 1 was 100 food / 80 wood / 50 stone / 80 gold and 12 seconds, after Heroic Formations rank 1. Before the infantry batch finished, Promote 100 was disabled with "Needs 100 ready Oathguard." and a click spent nothing. After it finished, the quote was Promote 100 · 1364s · 5000 food / 5000 wood, and the line said promotion preserves all 100 soldiers. The order spent 5000 food and 5000 wood once and moved the 100 Oathguard out of reserves. The Dawn Archers job was then cancelled once so the promotion could run; the refund was 4000 food and 6000 wood, and a second cancel of that same job id returned "Queue order no longer exists." with food and wood unchanged. The promotion finished to exactly 100 Veteran Oathguard and 0 Oathguard. Eight seconds later the count was still 100 and the queue was empty. Tier III then read "Ready Veteran Oathguard: 100 · promotion preserves all 100 soldiers" and stayed disabled with "Citadel level 3 required."

After the Hall reached level 2, a new direct train quote became 200 soldiers and the promotion duration used the existing hall speed. The two jobs already accepted stayed at 100 soldiers and their original 1500 seconds. No new numeric table was written. The client mints a new id on every click, so a repeated request id and a conflicting reuse were not sent from the game. Those cases, the locked cavalry and veteran orders, the broke-city refusal, the fourth order, the siege refusal, restart replay, one completion, and one promotion refund are in `server/military-roster.test.mjs`. The archer and cavalry batches were ordered and then cancelled before they finished, so their completion was not watched. Screenshots: `docs/qa/evidence/training/`.

## Field defeat and House of Renewal — one real loss, one treatment, one refund

Seeker, a fresh Greek city in an isolated kingdom on port 8100, reached the Age of Oaths and marched into the Outer Marches. Rival 1, an Egyptian city spawned in the same province, met that march away from both homes and attacked. The published Overnight client (`d57c38baa44f0a6e5b99da75d07fa8ca8ba926ef`) stayed joined to that kingdom. No casualty rate, bed count, or treatment cost changed. Permanent losses stayed blocked.

The report that survived a server restart reads: before 900 Oathguard and 0 mythic; after 675; sent to hospital 225; with the commander, recovering, 675; permanently lost, no mortal troops; fatalities and overflow deaths are blocked. 675 + 225 + 0 = 900. Archers, cavalry and mythic were not in that fresh march.

The House of Renewal showed 2,000 beds and the existing policy sentence. Ten Oathguard were selected at 20 food and 10 gold. Treatment ran for 12 seconds and the toast said the House of Renewal had begun treatment. Those ten moved into reserves once: 675 with the commander, 215 still wounded, 10 in reserve. A second order of ten spent the same cost, gold moved from 915 to 905, and Cancel treatment returned the wounded and the 20 food / 10 gold once. The cancel control was gone after that, and gold stayed at 915. The client reconnected after the kingdom process restarted and still showed 215 patients, 915 gold, and the same battle report.

The client creates a new treatment id on every click, so a repeated identical request and a conflicting reuse of one id were not sent from the game. Those two cases, plus an empty order, a negative count, all three mortal classes, and one mythic severe wound, are in `server/casualties.test.mjs`. That test also loads a fresh schema-28 copy and an older-shaped copy with the casualty fields and treatment receipts removed, without rewriting the source JSON. Screenshots: `docs/qa/evidence/defeat-healing/native-battle-report.webp` and `docs/qa/evidence/defeat-healing/native-hospital-after-restart.webp`.

## Fresh Forsaken search — a camp outside city sight stays reachable

A fresh city's explored disk sits inside city sight, and ordinary level-1 camps are spawned outside that sight. Search used to require current sight, so it reported that no Forsaken of that level was reachable, including a camp a short march away. Search now returns the nearest camp of the requested level that already has a legal military route, as a private pin. The pin does not add fog cells. If no legal camp exists, levels 1 through 12 can still be placed on explored land that is outside the city footprint and on a legal route. A locked pass still has no route. Enemy stats, the 50 AP charge, commander XP, respawn and the rare-item chance are unchanged.

`node --test server/forsaken-encounters.test.mjs server/forsaken.test.mjs server/kingdom-play.test.mjs` is the focused check. Forty fresh cities all received a legal level-1 pin and none gained fog cells from the search.

Native play used the published Overnight Windows client (`d57c38baa44f0a6e5b99da75d07fa8ca8ba926ef`) against this server on port 8099 and a new save, `work/forsaken-loop/world.json`. Commander Seeker searched level 1, saw "Found a Forsaken on a legal route," previewed the attack, and sent the Frontier Captain. The fight spent 50 AP once, granted 100 captain XP once, wrote one core report titled "Forsaken Lv. 1 · Victory," and left 900 infantry with no severe wounded. Recall brought the march home. A second city, Outsider, received no Forsaken search record and no pin for that camp. Port 8095 was not started. The production save hash stayed `699A555BF038E28082626EDA55F9F5F53B725DF021FEF5FED2D9989700744101`. Screenshot: `docs/qa/evidence/forsaken-loop/native-return-home.webp`.

## Overnight package — clean Windows build of the published march-card commit

Unity 6000.3.0f1 built `dist/Thrones-of-Myth-OvernightWindows.zip` (121,961,219 bytes) from clean `d57c38baa44f0a6e5b99da75d07fa8ca8ba926ef`. The manifest says version 0.45.0, protocol 17, dirty false, and server digest `67533707637586487b7d78a028a22f1fc7c2f9d4ea6a902469f4c02d4452e39f`. The packaged server answered `/health` on port 8098 with that same commit. Its save is the new empty file `work/overnight-kingdom/world.json`. Port 8095 was not started. The production save hash stayed `699A555BF038E28082626EDA55F9F5F53B725DF021FEF5FED2D9989700744101`. The new executable was not clicked. Linux launcher tests were not run: the WSL root is 127 MB and full, and it has no Node, Python, or glibc loader. Details are in `docs/qa/OVERNIGHT_2026-11-21_HANDOFF.md`.

## March card — the selection panel no longer covers the map

The selected-march card and the deployed Stop and Recall controls now sit in the left column instead of across the lower middle of the map. A click on those buttons stays on the button. A second right-click on the same authorized target is what sends the march. No route, combat, or action-point value changed.

Native play used the default interface preference of 1. A 1280×720 window (client 1264×681, interface scale 0.80) confirmed the Frontier Captain's 900 infantry, previewed Starwell Spring, and the next right-click on that node accepted a gather. The spring stayed in the open map while the card stayed on the left. A 1920×1080 window (client 1904×1041, interface scale about 1.16) kept the same dock. The preference slider was not moved to 0.85 or 1.15; those two values are covered by the presentation contract and were not played. Action points stayed at 1500. Screenshots: `docs/qa/evidence/march-card/native-1280-gather-ordered.png` and `docs/qa/evidence/march-card/native-1920-card-docked.png`.

# Development report — 2026-11-20


## Phone HUD painted icons + accent props — 2026-12-04

Presentation-only: MythHudIcons paints Food/Wood/Stone/Gold and City/Kingdom/Search/March/Recall emblems for phone-scale (720x1280) chips; Reference HUD strip uses those four ordinary resources (Aether stays in +). Restored sparse WheatSheafStack / TimberFencePost / ClayAmphoraStack map placements from 553dde7a using existing models. No reward, cost, claim, fog, route, schema or numerical change.

Native Existing Host 18080 (playtest.sqlite, not wiped): City ↔ Kingdom, Frontier Fields gather card, New Troops with Frontier Captain portrait. PlaytestHerald reserveUnits empty so cargo Recall was not completed. Evidence: docs/qa/evidence/hud-icons-20261204/. Launcher: docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd → dist/WindowsHost18080-HudIcons.

## QA-01 — native Windows playtest

The packaged Windows client from `0b7e102` joined an isolated kingdom, collected founding supplies, used one food pack, and queued one infantry batch without a second spend. Siege training stayed refused. Two clients created two cities. A fight and a hospital treatment were not completed, so those paths stay unproven. Details are in `docs/qa/QA01_NATIVE_GAMEPLAY_REPORT.md`. No gameplay rule changed.

## Task 8B — casualty classes and one treatment order

A defeat still moves the existing quarter of each class into the House of Renewal. The soldiers who stay with the commander are reported as light wounds, and permanent losses stay at zero because no verified death rule exists. A repeated treatment request does not heal twice. Schema stays 28. Native clicks were not run.

# Development report — 2026-11-20


## Phone HUD painted icons + accent props — 2026-12-04

Presentation-only: MythHudIcons paints Food/Wood/Stone/Gold and City/Kingdom/Search/March/Recall emblems for phone-scale (720x1280) chips; Reference HUD strip uses those four ordinary resources (Aether stays in +). Restored sparse WheatSheafStack / TimberFencePost / ClayAmphoraStack map placements from 553dde7a using existing models. No reward, cost, claim, fog, route, schema or numerical change.

Native Existing Host 18080 (playtest.sqlite, not wiped): City ↔ Kingdom, Frontier Fields gather card, New Troops with Frontier Captain portrait. PlaytestHerald reserveUnits empty so cargo Recall was not completed. Evidence: docs/qa/evidence/hud-icons-20261204/. Launcher: docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd → dist/WindowsHost18080-HudIcons.

## Phase 3 — inventory order receipts

A repeated inventory request no longer spends a second item or moves the same job again. Pack sizes, 60-second speedups, 100 commander XP, the 20 AP tonic and the 10 percent oaths stayed on the existing table. Construction, research, training, healing and universal speedups still affect only the selected legacy job. Experimental city timers are unchanged and are not speedup targets. On 2026-11-21 Scribe, on an isolated port 8102 kingdom, founding supplies, one food pack, one wood pack, one sigil, one attack oath, one defense oath, and one universal hourglass on a 100-Oathguard training job each spent once. Builder's Hourglass refused an empty construction lane and was not applied to the Citadel level 3 job before that job finished. The AP tonic refused a full 1500 cap and was not used below the cap. Chronicle pages, Warden shards, and the research, training, and healing hourglasses were not owned. After restart, the saved food and universal receipts did not spend again, and a conflicting digest on the food request was refused.

## Phase 4 task 8A — training orders and a closed siege class

A repeated train or promotion request no longer opens a second batch. Infantry, archers and cavalry keep the existing five-tier table. Siege is named on the training screen and refused by the server. Separate class buildings and 25-level facilities were not added. Native clicks were not run.

## Phase 2 task 4 — season receipts and rankings

A season completion id is no longer dropped, so it cannot score a second time. A reward that would pass the resource ceiling stays claimable. Milestone and placement amounts are unchanged. The season screen shows those server amounts and says this is not a cross-kingdom war. Power coefficients were not edited. Native clicks were not run.

## Phase 2 task 3 — event hub history

A repeated completion id no longer adds event progress, and a closed period with progress or a claim stays visible without becoming claimable. Oath of the Builders and Frontier Vigil keep their existing rewards. Eight other event families are shown as not scheduled and do not score. Native clicks were not run.

## Phase 2 task 2 — daily activity receipts

A repeated completion id no longer adds a second daily or alliance credit. Chest thresholds and the day-1 login reward stayed on the existing table. A full resource balance refuses the chest and leaves it unclaimed. The world button opens the seven-day tab when that claim is the one ready. Native clicks were not run.

# Development report — 2026-11-19


## Phone HUD painted icons + accent props — 2026-12-04

Presentation-only: MythHudIcons paints Food/Wood/Stone/Gold and City/Kingdom/Search/March/Recall emblems for phone-scale (720x1280) chips; Reference HUD strip uses those four ordinary resources (Aether stays in +). Restored sparse WheatSheafStack / TimberFencePost / ClayAmphoraStack map placements from 553dde7a using existing models. No reward, cost, claim, fog, route, schema or numerical change.

Native Existing Host 18080 (playtest.sqlite, not wiped): City ↔ Kingdom, Frontier Fields gather card, New Troops with Frontier Captain portrait. PlaytestHerald reserveUnits empty so cargo Recall was not completed. Evidence: docs/qa/evidence/hud-icons-20261204/. Launcher: docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd → dist/WindowsHost18080-HudIcons.

## Cursor overnight 5 — kingdom search and march preview

`node --test server/kingdom-play.test.mjs` passed. A cross-province military preview is denied without changing the save, while the scout preview still uses the physical route. An authenticated GET cannot start a march. The world list does not add hidden targets. Native UI remains NOT TESTED.

## Cursor overnight 4 — alliance invitations and warfare

The alliance hall can send, accept and withdraw invitations. Weekly help, gather and stronghold counts already stored for a member are shown on the roster. Disbanding the last member releases any leftover rally or garrison march back to its owner. `node --test server/alliance-warfare.test.mjs server/social.test.mjs server/campaign.test.mjs` passed. A Dawn rally took a Dusk-held pass without mixing troop counts, and the east corridor opened only for Dawn. Native UI remains NOT TESTED.

## Cursor overnight 3 — commander battle skills

Field battles, Forsaken fights, strongholds and campaign rounds now cast the paired secondary active on the rage bar after the primary cast. The skill card and the commander hall use the same sentence. A production duel recorded Rallying Cry, then Runes of Renewal, and a higher secondary rank and expertise changed the recorded result. Secondary level 60 did not change damage at fixed skills. Wounded troops moved once into treatment and back to reserves. `node --test server/commander-battle.test.mjs` passed, along with the secondary-passive, progression, war, Forsaken and stronghold regressions. Native UI remains NOT TESTED.

## Cursor overnight 2 — Forsaken encounters

Players can search an unlocked Forsaken level from the world HUD. The result is a private pin, including a camp placed on explored land, and the march follows the military route to that camp. A fresh city defeated one level-1 Forsaken, spent 50 AP once, gained 100 commander XP, and kept that report after restart. Levels 21 and 25 stay blocked until both the personal unlock and the kingdom age allow them. A second city does not receive the search record. A solo attack on a Godbreaker still fails. Population anchors stayed off cities and passes, and 200 ticks finished in the test budget. Ordinary reference rows, respawn and the rare-item chance were not edited. Native UI remains NOT TESTED. `node --test server/forsaken-encounters.test.mjs server/forsaken.test.mjs` passed.

# Development report — 2026-11-19


## Phone HUD painted icons + accent props — 2026-12-04

Presentation-only: MythHudIcons paints Food/Wood/Stone/Gold and City/Kingdom/Search/March/Recall emblems for phone-scale (720x1280) chips; Reference HUD strip uses those four ordinary resources (Aether stays in +). Restored sparse WheatSheafStack / TimberFencePost / ClayAmphoraStack map placements from 553dde7a using existing models. No reward, cost, claim, fog, route, schema or numerical change.

Native Existing Host 18080 (playtest.sqlite, not wiped): City ↔ Kingdom, Frontier Fields gather card, New Troops with Frontier Captain portrait. PlaytestHerald reserveUnits empty so cargo Recall was not completed. Evidence: docs/qa/evidence/hud-icons-20261204/. Launcher: docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd → dist/WindowsHost18080-HudIcons.

## Cursor overnight 1 — scouting, fog and discovery

Automatic scouts now leave the local ring and continue to the nearest fog cell that a physical corridor can reach. A fresh Greek city explored 4096/4096 cells in 4316 ticks (1079 simulated seconds, about 5.9 wall seconds) using `scout-auto` and `World.tick` only. Restart preserved 4096. Locked passes still reject armies. Settlement and cave claims fail on the second request after reload. A second city does not receive the scout report or explored list. Local scout speeds and slot counts were not changed. rokstats Scout Camp page fetched 2026-11-19 shows 25 cost levels and no scout speed or capacity; Fandom Scouting returned 403. Native client controls were adjusted and not played. `node --test server/exploration-coverage.test.mjs` passed. Remote publication was intentionally not run.

# Development report — 2026-11-16


## Phone HUD painted icons + accent props — 2026-12-04

Presentation-only: MythHudIcons paints Food/Wood/Stone/Gold and City/Kingdom/Search/March/Recall emblems for phone-scale (720x1280) chips; Reference HUD strip uses those four ordinary resources (Aether stays in +). Restored sparse WheatSheafStack / TimberFencePost / ClayAmphoraStack map placements from 553dde7a using existing models. No reward, cost, claim, fog, route, schema or numerical change.

Native Existing Host 18080 (playtest.sqlite, not wiped): City ↔ Kingdom, Frontier Fields gather card, New Troops with Frontier Captain portrait. PlaytestHerald reserveUnits empty so cargo Recall was not completed. Evidence: docs/qa/evidence/hud-icons-20261204/. Launcher: docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd → dist/WindowsHost18080-HudIcons.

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


## 2026-11-17 recovery E/F research and legal verification

Baseline remote3c99fa65a3ced900ceb6054297346f66a4b52fe6/39checks. E detailed coupled progression/migration plan registeredPLANNED with essential unknowns, no unsupported25level/74point/siege rewrite. F new fresh legal scout proof: auto queuedrange759cells/310.25simsec thenstops; fullauto referenceUNKNOWN. Manual380send/redirect commands finish4096/4096at1315.25simsec,15.7845wallseconds; productionWorldroundtrip retainsall, no resourcesXPpositionsfog injected. No claim native/normalelapsed/completeautomaticparity. Source research describes camp-dependentqueuedareas, so no speculative global scheduler change. Current production progression rerun827actions reaches3at30m,4at1h,5later/T5infantry; all six roundtrips. Exact milestones/ledger/current41rowmatrix updated conservatively. Plan40checks; no gameplay change. Full A pass objectives/C active/native/Tasks6–11 remain unfinished pending real reference dependencies, not application jobs.

## Recovery D — map and camera geometry

Clean package builds from05ab132928f4eb4d148f189ef09c29592598421e succeeded without altering the two open clients: separate recovery client145files/87198971bytes; fullWindows193files/121940931bytes, bothdirtyfalse/protocol17. FullZIPpayload hashes/serverdigest and clientZIP verifier pass. Actual bundledNode+packagedindexmjs9/9checks pass, three fresh production cities, real20.0806679-second Citadel2, paid training, military/scout split, foreign-army refusal, actual process restart and graceful shutdown. Native post-fix GUI stillNOTTESTED. Added repeatable optional packaged-runtime tool and read-only fullZIP verifier; offline3/3tamper/privacy/inventory tests now39th publication command. Artifact SHA256s/identities in public sanitized metadata; no binaries/saves committed. Isolated builder output option rejectstraversal and preserves versioned resolution. Publication must confirm allthree D commits remotely before completion is claimed.

Baseline0f9bbcd remote-confirmed37checks. Reproduced old20-column minimap helper failure; corrected snapshot-sized indexing and removed redundant bad fog mask. Added truthful public province outlines/known gate dots and explicit zoom controls. Actual Unity review found4,724errors/13,774checks with fixed-height expanded-world overview rays below ground; corrected scalable altitude/depth and cursor focus. Isolated cursor drift2.420525→0.00001707194; final13,774boundary checks0errors, guarded scroll preserved; Unityexit0;12newpurechecks/all16,769C#contracts pass. Plan38checks passed; source-bound geometry validator preserves native NOTTESTED. No server balance/save/protocol change. Original QA process exited; scopedhost stopped and exactQA-only name/server prefs restored, sessions preserved. Native desktop unavailable (no foreground process ID), no source-only native certification. Clean package build follows source commit before push; full D acceptance remains partial.

## Recovery C — passive/level subset

Baseline remote192a3ca (B,36checks). Actual secondary learned factors now contribute without secondary talents, equipment or flat level scaling; existing original skill coefficients retained/disclosed, active timing unresolved. Six tests0pass/6fail→6/6green; seven final tests cover all11commanders' passive slots in both positions, real paid upgrades/assignment, actual first-round PvP and derived-HP save cap/conservation. Commander-focused27/27; full416tests411pass/0fail/5skips. Original four reconstructed probes now4PASS (narrow scope); exact values/source fingerprint in public sanitized evidence.175Forsaken rows unchanged. Unity6000.3.0f1 compilation exit0;37publication checks/16757C#contracts passed. No native post-fix gameplay claim. Schema27/protocol17; no troop/inventory/XP deletion; paired HP capped only if above corrected max. Updated misleading companion UI text. Full C/A objectives and later parity tasks remain incomplete, not disguised as full parity.

## Recovery B — separate scout passage

First guarded push of B was blocked by the multi-kingdom suite's hard-coded rally target becoming unreachable for some random spawns. Repaired that hand-written fixture to choose a reachable real stronghold and the actual leader home; kept every isolation/foreign-action assertion. Focused realms3/3PASS. No production rule weakened. Guarded publication reruns36checks before remote confirmation; a1bd3d4 is not called published until that succeeds.

After remote-confirmed A safety checkpoint de42f6cf29cf524ba87d3313a4db15abac64e5f5 (35checks), corrected actual scout routes independently of missing frontier pass objectives. Dedicated scout route/travel policy preserves physical corridors, bounds, speed, capacity and privacy without military ownership. Applies to send/redirect/auto/investigate/recon/ETA/ongoing travel/recall. Originalfour regressions0pass/4fail→4/4green; additional legitimate cave discovery/investigation/claim and private recon test; focused41/41; full409tests404pass/0fail/5skips; real JSON/SQLite HTTP22/22 including foreign scout denial and ordinary military refusal. No schema/numeric/client change; native NOTTESTED. Existing obsolete scout-gate expectations replaced with required positive passage and explicit manual-recall assertions. Mandatory plan36checks, registered evidence/fixture. Full A–F and Tasks6–11 remain incomplete; no fabricated parity/timing claim.

## Recovery A — military route safety subset

Task4 published/remote-confirmed `bd1b157c2db54f81049b1b74a1b131cfe63d7288`,34 checks. New user instruction authorizes continuing through Task11; none of those later milestones is falsely marked complete. Implemented actual route containment: missing gate IDs deny ordinary crossings; move/PvE/gather/capture/PvP/rally admission validates full routes. Originalfive tests red2pass/3fail, then samefive green; expanded route/exploration/map focused24/24; full404tests399pass/0fail/5platform skips; freshHTTP20/20. Preserved home recall and saved troops/positions, no schema/protocol/balance changes. Full frontier pass construction remains incomplete, not replaced with guessed defender values.

Research record/fixture added before implementation; route acceptance bound to publication gate. Added critical recovery, migration, native acceptance and exact reference-blocker reports. Current matrix movement row updated, dated Task4 matrix retained under its evidence folder. Coverage10-031 updated conservatively. Mandatory plan35checks must pass before guarded publication. No post-fix native pass proof, scout or secondary correction claim. Source URLs/access limitations and later-task dependencies remain visible.

## Task 4 — executed playable-alpha QA

Tested clean gameplay/client `f5c0cdf75af286c33a9c116f46139ee40c8fbce1`. **NOT READY — BLOCKERS REMAIN.** Delivered the four required reports, a 41-row evidence-axis matrix and sanitized reproducible evidence under `docs/qa/`. All three supplied independent retest reports reviewed; prior Linux results remain attributed, not silently re-certified.

Built Windows client-only Unity6000.3.0f1, exit0; package verified145 files/protocol17/clean identity. Actual Windows guest/civilization/city entry, own-city camera, paid Citadel2 completion, 100-infantry queue/debit and world switch observed. Further native input blocked by tool detecting user input; controlled zoom, other resolutions, training completion, combat, native recovery/FPS/audio remain NOT TESTED. One native client, zero remote friends. Isolated native QA process/world left under user control; real saves and port8091 untouched.

New fresh HTTP runner passed20/20 checks for JSON3 players and SQLite10: roles/chat/help/trade, foreign army/realm authority, replay/concurrent training, legal root garrison, actual process shutdown/restart/resume. Setup109 accelerated production seconds explicitly labeled. SQLite120.80-second movement/poll soak:10 clients,0 battles, snapshot p95 74.27ms, command p95 144.23ms, peak sampled RSS205234176bytes. Separate prepared large-world benchmark measures4 concurrent battles with10 HTTP clients and32/128/256 registered cities; no256-active-player or legitimate-progression claim.

Production progression tool ran independently through827 accepted commands and six save-round-tripped milestones: Citadel3 at30 simulated minutes,4 atone hour,5 later; later offline reconnect policy is explicitly distinguished from combat. Four critical recovery probes still FAIL. Full server regression:398 tests,393pass,0fail,5platform skips,53712.57ms. No production gameplay source, schema, protocol or balance changed. Only test/documentation tools added, plus optional progression output argument. No game bug is claimed fixed. Updated existing TM-001/TM-057 evidence without rewriting historical audit data.

Publication plan extended from32 to34 required checks: dated QA evidence integrity plus a short fresh HTTP restart smoke. Research gate and guarded publisher must pass and remote SHA must be confirmed. QA completion does not certify numerical or functional RoK parity. Stop at Task4; Recovery A has not started.

## Resumed Task3 execution

Audited HEAD/origin main `384d023030fa42922f62ed56175147e48b75fb4e`. Expanded the actual audit files:124 behavior groups/17 subsystems,44 source modules,784 register dispositions,1,859 exported numeric fields,258 function records,650 published building-level observations,150 City Hall comparison rows, a10-sheet workbook and production-command progression/purchase evidence through local maxima and infantryT5. References are partial and source confidence/unknowns are explicit. No exact live-game version, hidden formula, native client or remote-player claim is made.

Executed `scripts/parity-audit-inventory.py`, `parity-audit-parameters.mjs`, `parity-audit-buildings.py`, `parity-audit-reference.mjs`, refreshed `parity-audit-baseline.mjs`, and `parity-audit-progression.mjs`. The progression run uses production quarter-second ticks for the first hour and production offline city catch-up thereafter; six milestones restart safely. Captured actual costs/timers, observed100T1 completion and paid training throughT5. It is not offline field combat or a native playthrough.

Found a genuinely flaky existing kingdom HTTP privacy test: random cities could validly see the gate that the test assumed was hidden. Fixed only its spawn fixture; retained its assertions and all production validation. Red full run:392 pass/1 fail/5 skips. Focused green:7/7. Full green:393 pass/0 fail/5 existing platform skips,398 tests,24,172.8278ms. No production source, schema, protocol or real-save migration changed.

`check-parity-audit.py` and new `check-parity-audit-scope.py` validate all canonical data and all expanded workbook views. Formula error scan found no matches; all new sheets and the changed cover were rendered/visually inspected, with clipped feature-gap columns corrected. Source/table consistency caught a level23 timer transcription error before publication. AP evidence was corrected to CONFLICTING after investigating competing published baselines; AP code was not changed.

The mandatory plan now includes32 checks. The pre-publication run passed all32, including16,757 portable C# contracts and the research gate's three bound numerical checks. Both dataset validators pass again after the final all-resource comparison update. Guarded publication reruns the plan and must independently confirm the remote SHA before publication is reported complete. Full reference verification remains incomplete, with the exact current-client and independent evidence requirements enumerated in the audit. No later implementation task was started, and no application job was created for the previously supplied prompts.

---

## Earlier initial checkpoint

Status: **Task 3 IN PROGRESS; Task 4 and recovery A–F queued. Verified initial audit/fixture-maintenance checkpoint.**

User clarified that the full RoK audit and playable-alpha QA must precede the new recovery implementation. Fetched origin/main and confirmed local main at `1e345c6347f0d8673a541b68768eb5450742656c`. No gameplay source or real save has been edited.

Created the initial `research/parity/audits/full-rok-audit/` baseline and two read-only audit tools. `FULL_PARITY_AUDIT.md` records the exact scope, red diagnostics, source access limitations and unfinished deliverables. Existing historical register/test claims are not upgraded to current functional or parity certification.

Executed:

- `node scripts/parity-audit-baseline.mjs research/parity/audits/full-rok-audit`: extracted 1,187 local parameter/level records; four reconstructed gameplay requirements FAIL. Includes a fresh in-memory save/reload smoke. All prepared fixture state is disclosed.
- `python -X utf8 scripts/check-parity-audit.py`: PASS dataset consistency, 10 source-supported rows / 1,177 UNKNOWN rows. This does not certify external source truth or full audit coverage.
- `node --test --test-concurrency=4`, from `server/`, Node 24.18.0, loopback-capable run: 397 tests, 388 PASS, 4 FAIL, 5 existing platform skips, 0 cancelled, 29,358.7714 ms. All failures are Forsaken patrol validation on restore; exact tests/root-path evidence are in the audit report. Earlier sandbox-restricted run was interrupted and is not a passing test run.
- `python -X utf8 scripts/check_parity.py`: PASS for current non-gameplay scope; 2 registered feature documents, 0 changed gameplay paths, 0 bound numeric checks. This result does not certify the new incomplete audit or validate all gameplay.

The four baseline failures were traced to the authored combat fixture moving its camp without the patrol anchor/target/province. Test-only maintenance now relocates that frame together; all existing assertions and production validators remain. Added a round-trip plus malformed-patrol rejection check. Focused Forsaken suite: 8 passed. Full post-correction server suite: **398 tests, 393 passed, 0 failed, 5 existing platform skips, 29,083.3209 ms**. This does not fix the four gameplay defects.

`python -X utf8 scripts/publish_task.py`: **31 required checks passed**, including 16,757 portable C# presentation contracts. Initial three-sheet XLSX exported, summary counts recalculated, no formula errors found, and all three sheet previews visually inspected. Its cover explicitly says IN PROGRESS. Comprehensive audit coverage is still unfinished.

Not executed: new Unity compilation, native Windows interaction, remote human multiplayer, legal long-term progression. Publication must use the guarded push and verify the remote SHA before being called complete. No real saves or gameplay source changed.


## Task7 B1 — isolated working experimental building engine (2026-11-18)

Eleven functional engine tests pass. Eleven independent buildings have actual paid construction/effects and producer, trainer, research or transfer actions. Synthetic engine capability run:270paid upgrades/540commands/11670simulated seconds to all25, using production and collection from declared fixture birth state; not RoK progression. Prepared Academy1 Quarrying1 quote tested100food/100wood/60seconds/+5power, not birth proof. Actual browser create/collect/Citadel upgrade/Barracks/train reserve observed. Native Unity NOT TESTED. Normal new/legacy cities remain unchanged max5; complete25-level activation disabled. No fully verified consecutive CH birth slice: birth state, CH2/3 prerequisites and Academy conflicts remain blocking.650row requirements matrix records missing fields explicitly; no interpolation. No Tasks8–10 implementation. See research/parity/features/task7-b1-experimental-city.md and docs/qa/evidence/task7-b1/.


B1 follow-up: reproduced and removed an implicit matching-Cityhall-level cap from the generic engine. Explicit supplied row prerequisites now exclusively govern eligibility; this allows reference tables whose building levels differ from CityHall. Regression red on f6d915f, green with11engine tests. Synthetic270-upgrade ledger unchanged. Initial checkpoint f6d915f passed all55publication checks and confirmed origin/main; follow-up reruns the same required plan. No normal-source values or frozen package changed.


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

Played and iterated in the native Windows QA player using existing staged assets and original fallback art. Corrected candidate scale/planting, excessive foliage, mobile shelter presentation, opaque resource readability, civic consistency, construction visibility, labels and duplicate reach rings. Zero Meshy credits. Windows acceptance and explicit remaining Linux/driver limits: docs/qa/VISUAL_POLISH_2026-11-27.md.

