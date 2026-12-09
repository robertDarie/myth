# Presentation polish — 2026-12-06

## Scope and restore point

Owner requests UI/UX, models, lighting and smoothness at the standard of leading strategy games. Baseline `06c324eab72816ca5aa7d3a032a1afbd7b408da3` matches origin/main. An ignored preservation manifest records the 192 pre-existing texture-metadata/ProjectSettings edits and the original source-save hash. All 189 unrelated files remain byte-for-byte unchanged; three world-map metadata files receive only intentional sampling changes while their unrelated local import edits are preserved. Changes are presentation, sampling and rendering correctness; server gameplay numbers, rules, save formats and currencies are unchanged. Disposable cities may progress through normal commands on the isolated save copy. No paid services are used.

## Existing art direction

Style: original painted mythic architecture, five culture silhouettes, existing authored PBR kits and painted interface emblems.
Palette: the existing MythInterfaceTheme bronze/gold, cream, muted blue-gray, teal and red; navy surfaces. These are existing product choices, not a new art bible.
Light story: warm directional daylight, cool sky bounce, restrained reflective bronze and matte stone/timber. Keep Built-in rendering and Gamma color space; no URP/package migration or unsupported post effects.

## Genre research

Checked2026-12-06. VERIFIED below means directly observed official material/developer statement, not independent playtesting of another game.

- VERIFIED developer rationale: https://supercell.com/en/games/clashofclans/blog/news/weve-revamped-the-clash-of-clans-user-interface/ describes navigation around main tasks, contextual currencies/prerequisites, retained village context, useful notification states and known legibility/scrolling problems. Original Myth adaptation: clearer primary/secondary action contrast, icon-plus-label meaning, preserved navigation and selection state. No copied layout, artwork or monetization.
- VERIFIED official commentary: https://www.youtube.com/watch?v=TNidF9xpTSs describes RoK Remastered as connected art/performance/device/light-shadow/zoom work. Video frames were not viewed; no shader/fps assertions derive from its description.
- VERIFIED promotional visual observations: https://callofdragons.farlightgames.com/ and official feature_img1.webp/feature_img2.webp at https://lilithimage.lilithcdn.com/allgames-official-web/samo/en/images/pc/home/ emphasize distinct landmarks, grouped silhouettes and bright focal action against quieter surroundings. These are promotional stills, not measured live-client evidence. CoD evidence remains separate from RoK mechanical evidence.
- UNKNOWN: competitor triangle counts, render budgets, exact exposure/material settings and animation timings. No invented numbers are presented as their implementation.

Unity6000.3 documentation consulted for gradient ambient lighting, shadow distance, and Standard material smoothness. These are rendering controls, not gameplay balance quantities. Skills applied: craft-game-floors (art-direction, scene-lighting, game-feel, camera-rigs, visual-scorecard), existing IMGUI/UI routing, unity-cli and computer-use.

## Baseline findings

Actual isolated Desktop entry/city observed at1600x900 against copied save on port8130. Native input used a disposable PolishHerald city. The source save SHA256 is recorded privately and must remain unchanged. Entry art/menu are coherent; city facades/roads approach white, leaves are shiny yellow, cyan medallions dominate, and stacked city selection labels compete. Source confirms all procedural materials share one gloss response, world texture mips are disabled, all qualities are forced to shadowDistance120, and reference HUD text bypasses physical readability floors.

## Implementation plan before edits

1. Reuse shared Myth palette tokens for quiet HUD surfaces and teal secondary/bronze primary actions. Preserve action hit regions, safe areas, command routing and keyboard controls. Make text physically readable; reflow compact objectives instead of allowing text to overlap.
2. Tune world/city key, fill and ambient to preserve highlight detail. Separate stone/timber/bronze response while keeping existing model silhouettes and authored textures. Respect quality shadow budgets; add supported, bounded city render antialiasing. Keep all existing art shipping flags unchanged.
3. Give 3D world material maps mipmaps/repeat/trilinear sampling while preserving portrait/icon/UI imports. Do not blanket-change pre-existing candidate metadata.
4. Partition static scenery batches spatially while retaining material sharing, mesh transforms, bounds, enabled-state semantics and resource cleanup. This is a culling improvement, not an FPS claim until measured.
5. Capture matched before/after city/world views, plus commander and busy HUD inspection views; inspect desktop and compact/cutout layouts, selection, upgrade, Form March/Recall, camera pan/zoom and reduced motion. Record actual performance/liveness/console state. Compile/build final client, refresh current evidence only from actual review execution, run gates and required publication plan, commit scoped work and use guarded publication. No unrelated dirty files may be silently committed or discarded.

## Acceptance and reporting

Visual-scorecard axes: palette, style, lighting depth, silhouette, UI intentionality, feedback. Scores are subjective frame assessments with evidence; they do not certify a studio-equivalent budget or promise zero defects. Native rendering/input and performance must be distinguished from portable C# assertions. Tests should verify bounded shadow quality, spatial mesh preservation and layout behavior; do not mirror arbitrary aesthetic constants as mechanical parity fixtures.

Status: implementation and native verification are recorded through 2026-12-09. The final font-measured formation build passed the 21-input Unity review and desktop/compact positive-cargo delivery replays; the earlier footer clipping and wrapped ALL READY label are resolved in the accepted frames. Temporary QA profile/display preferences are restored, session credentials are untouched, owned clients are absent and temporary ports are closed. All 108 required publication commands passed against the frozen implementation. The scoped commit/push and confirmed remote SHA remain pending below.

## Publication classification and evidence boundaries

Dated2026-12-06: presentation, rendering and finite client DTO warning fixes use the research policy's explicit non-gameplay exemption, recorded narrowly in research/parity/registry.json. No new mechanical feature, numerical fixture, compatibility approval or gameplay publication_scope binding is asserted. HomeFormationData represents the already finite server armySnapshot payload; it removes recursive client serialization/type-depth warnings without changing protocol17 or saved worlds.

The scenery cell width32world units is a local culling budget on Myth's256-unit map. It is not researched competitor tuning. Material/topology, root-relative transforms, layer/shadow/probe/sorting/occlusion/motion state and source colliders must survive; disabled/force-off sources and existing combined outputs must not be rebatched. Property-block, lightmapped, LOD, extra-vertex-stream, transparent/mismatched-material and mirrored/singular cases stay on their original renderer when flattening cannot preserve their semantics. Fresh Unity checks must measure triangle conservation, bounded geometry and repeated-call behavior before any performance conclusion.

Official references were accessed2026-12-06: Supercell's [UI overhaul](https://supercell.com/en/games/clashofclans/blog/news/weve-revamped-the-clash-of-clans-user-interface/) includes acknowledged active/disabled contrast, label/layout and scrolling issues as well as navigation rationale; its [November update](https://supercell.com/en/games/clashofclans/blog/release-notes/the-clash-of-titans-update-is-rolling-out/) records restored preference/tray state and milestone feedback. These support negative test cases and consistency goals; they do not prove any game is error-free. Call of Dragons [map](https://lilithimage.lilithcdn.com/allgames-official-web/samo/en/images/pc/home/feature_img1.webp) and [battle](https://lilithimage.lilithcdn.com/allgames-official-web/samo/en/images/pc/home/feature_img2.webp) promotional stills were visually inspected; no shader, live-client frame time or production budget is inferred.

Unity6000.3 [CombineMeshes](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/mesh/combinemeshes) documents matching material/topology and explicit transform semantics; [shadow modes](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rendering/shadowcastingmode) distinguish Off/On/ShadowsOnly/TwoSided. These are engine API references, not RoK mechanical evidence.

## Verification record

- Actual Unity `PremiumPolishReview.Validate` output: `docs/qa/evidence/premium-polish-20261206/unity-review.json`. The sanitized synthetic formation fixture is generated from the actual current server `armySnapshot` field set by `scripts/generate_premium_polish_fixture.mjs`; it contains no save or account data. Current production, review, generator, fixture and server source fingerprints must match the actual run. `python -X utf8 scripts/check_premium_polish_evidence.py` is the new required publication check. It verifies recorded assertions and stale-source detection; it does not certify native input, visual scores or frame times. Do not hand-rebind a previous compile result.
- Portable C# assertions: python -X utf8 scripts/run_presentation_contracts.py. These verify documented DTO/layout/policy behavior; they are not rendered/native proof.
- Matched before/after Desktop city/world captures, plus final entry, commander and busy-HUD inspection views; record build/source, dimensions, capture provenance and missing scenarios. Only city/world have baseline counterparts. Record current render pipeline and quality.
- Native checks for selection, locked/affordable upgrade, Form March/Recall, camera pan/zoom, compact/cutout placement and reduced motion. Verify liveness and console state. Original save hash must remain unchanged.
- Bounded frame measurements must state warm-up, sample/window, resolution, quality and whether native or synthetic. Record latency/frame distributions; no FPS benefit or native score is claimed yet.
- Keep historical dated Unity evidence and its dated_source bindings immutable. For current combined-integration checks, rerun actual CombinedIntegrationReview and update only the current result/current runtime bindings from that verified run.
- Run python -X utf8 scripts/check_parity.py, python -X utf8 scripts/check_rok_contract.py and the complete python -X utf8 scripts/publish_task.py plan. After verified scoped commit, run python -X utf8 scripts/publish_task.py --push and confirm HEAD equals the fetched origin/main SHA. No skipped checks, unrelated staged work, private inputs or real saves may be published.

The existing `VisualPerformanceRecorder` remains enabled only by `--thrones-profile`. F8 starts a capture with a 12-second warm-up, followed by 600 native frame intervals and the actual resolution, quality, device and warning/error counts. `--thrones-profile-output <absolute-output-json-path>` selects a one-shot report destination; its existing persistent-data output remains the default. These intervals include scheduling, background contention and frame pacing; they are not isolated CPU or GPU timings. Normal play creates no recorder, reserves no F8 key, writes no report and sends no telemetry. A sample is not a mass-battle or device-matrix acceptance result.

## Verified implementation and evidence — 2026-12-09

Unity 6000.3.0f1 ran the final font-measured formation build review, then reran `PremiumPolishReview.Validate` at 11:15:23.981 UTC on 2026-12-09 after whitespace-only cleanup of four generated material/metadata assets. The rerun exited 0 and its 12 assertions passed against all 21 current source-bound inputs, including the final formation layout and opt-in capture helper. The cleanup changed no asset properties or player code; a player rebuild was not required. `python -X utf8 scripts/check_premium_polish_evidence.py` verifies these bindings, the synthetic fixture against the current live server field set, and the strict native march proof. This is source/transport consistency evidence; it is not independent verification of RoK numerical parity.

- All 50 finite formation fields and 72 nondefault scalar expectations survive parsing, containing-world roundtrip and isolated view conversion without serialization warnings.
- Synthetic scenery retains all 8 triangles across 6 compatible replacement renderers, preserves transforms/materials/bounds/render state/colliders, keeps 11 unsafe originals and remains idempotent. These fixtures verify conservation and fallback correctness; they are not a large-world rendering benchmark.
- Importer checks verify mipmapped/repeating/trilinear sampling for the three world-map textures and unchanged interface sampling.
- The persisted `WorldPbrVariants.mat` and `WorldNormalVariants.mat` retain their expected textures and local keyword states before saving and after actual AssetDatabase reload. The first represents mapped metal plus normal; the second represents normal-only dielectric foliage. The assertion checks these concrete material states, not final shader bytecode or every possible lighting/fog permutation.
- The actual preview-isolation assertion verifies that hidden city/commander stages cannot contribute preview renderers/lights to the other view. The containing menu binds stage visibility to the current page and city transition state.

The current combined Unity review also passes for 101 compiled runtime scripts (`docs/qa/evidence/combined-integration/unity-current.json`, fingerprint `831ab78500519a1c7988d39ace247cd902ddade508293df54946afd3a7943726`). `check-combined-integration.py` and the existing three-source `check-map-camera-evidence.py` pass. Historical dated geometry/native evidence remains unchanged. The Unity review does not itself execute shadow-distance or city RenderTexture MSAA assertions; recorded native quality values and native view inspection remain separate evidence.

Unity 6000.3 documents that [keywords select shader branches](https://docs.unity3d.com/6000.3/Documentation/Manual/shader-keywords.html) and that [stripping a runtime-needed variant can make Unity select a similar available variant](https://docs.unity3d.com/6000.3/Documentation/Manual/shader-variant-stripping.html). Myth's runtime-created PBR materials therefore have small persisted Resources anchors for the specific mapped states. [LocalKeyword](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Rendering.LocalKeyword.html) provides shader-specific handles used to set and verify those states after texture/property assignment. These engine sources were accessed on 2026-12-08; no competitor implementation or numerical parity is inferred.

The evidence checker itself accepted a synthetic valid format and rejected seven stale, failed or malformed variants: changed recorded hash, changed current source, missing/duplicate binding, escaped repository path, failed Unity assertion and lost triangles. This checks publication freshness enforcement; it is not additional Unity execution.

## Native observations and bounded frame measurement

The Windows player was reviewed against isolated save copies on ports 8130, 8131 and 8132. World PBR surfaces read as matte stone and foliage, with restrained metal accents; camps no longer show the erroneous chrome-like finish. City lighting remains steady when opening the Hall of Commanders, and the Captain's mapped skin/material response no longer overexposes the city. Actual entry, city, world and commander captures are in `docs/qa/evidence/premium-polish-20261206/after/`. Only city/world have baseline counterparts; entry/commander frames are final-view inspection evidence, not matched before/after comparisons.

The compact-screen resource popover now draws in the final HUD pass, computes row height from the actual readable font metrics, separates full amounts from fitted labels, and shares its computed rectangle with map input blocking. It consumes pointer events before underlying windows and blocks covered medallion/button hits. All seven resource labels, exact balances and explanatory tooltips remain available; the primary HUD anchors and game commands are unchanged. Compact entry content scrolls within its visible safe panel. On 2026-12-09, native input at 852×393 with 44-pixel simulated left and right cutout margins reached Sign In and Connection settings by scrolling and entered the kingdom. The final popover displays all seven labels and exact balances without the earlier overlap. Clicking the covered Hero location kept the World page open, and the + control closed the popover. Captures: [entry top](evidence/premium-polish-20261206/after/compact-cutout-entry-top.jpg), [entry bottom](evidence/premium-polish-20261206/after/compact-cutout-entry-bottom.jpg), [resource popover](evidence/premium-polish-20261206/after/compact-cutout-resources.jpg). This is a desktop cutout simulation, not physical Android input/device acceptance.

The reports for the build with the city camera fix, recorded before the later formation-only palette/layout and QA-helper changes, use the same i5-11400 / GTX 1080 at 1600×900, Ultra quality, 2× antialiasing, shadow distance 120, vSync 1 and no explicit target frame-rate cap. Each sample starts after a 12-second warm-up and records 600 native frame intervals over about 4.17 seconds:

- [`native-world-performance.json`](evidence/premium-polish-20261206/native-world-performance.json), recorded at 10:24:48 UTC: average 6.944530 ms, p95 6.951552 ms, maximum 6.959892 ms. It records 91 generation-zero collections and a managed-heap change of −712,704 bytes.
- [`native-city-performance.json`](evidence/premium-polish-20261206/native-city-performance.json), recorded at 10:25:55 UTC: average 6.944509 ms, p95 6.951849 ms, maximum 6.959999 ms. The actual city RenderTexture reports 2 samples. It records 35 generation-zero collections and a managed-heap change of −69,632 bytes.

Both samples record zero warnings/errors and no focus, page or configuration change. Their frame counters advance by 600, providing native liveness evidence. These are elapsed frame intervals including frame pacing and system scheduling, not isolated CPU/GPU timings or evidence of an improvement over the old build. The short stationary samples do not cover busy marches, battles, zoom changes, thermal behavior or other devices. Collection counts and heap differences alone neither prove a leak nor establish allocation headroom under load.

## Normal-command and input verification

A disposable PolishHerald city on the copied save completed the existing normal-server Citadel 1 → 2 upgrade: 100 wood, 40 stone, 75 gold and a 20-second job. [`city-working.jpg`](evidence/premium-polish-20261206/after/city-working.jpg) shows accepted/working feedback; [`city-details-feedback.jpg`](evidence/premium-polish-20261206/after/city-details-feedback.jpg) shows the live countdown, progress and refund quote; [`city-upgrade-complete.jpg`](evidence/premium-polish-20261206/after/city-upgrade-complete.jpg) shows level 2 separately from Age of Oaths. This exercises the retained legacy five-level progression; it does not enable the separate 25-level playtest or migrate an existing city.

The next upgrade remains disabled with the explicit Athenaeum of Ages level 1 prerequisite. That frame verifies the UI's disabled state and explanatory copy, not a server-side rejection transaction. After restarting only the copied-save server on port 8130, observed state remained Citadel 2, stone 110, gold 925 and no active construction job. The ignored before/after observations match exactly for these fields, confirming no second charge to those balances on restart. Passive food/wood production continues under existing rules; no exact net wood-delta claim is derived from snapshots taken at different times. The source save remains hash-identical to the preservation manifest.

The final native inspector pass exercised scroll zoom, picked Sacred Grove while keeping the inspector open, then used Home/Fit. [`city-inspector-zoom.jpg`](evidence/premium-polish-20261206/after/city-inspector-zoom.jpg) and [`city-inspector-pick.jpg`](evidence/premium-polish-20261206/after/city-inspector-pick.jpg) show the changed framing and selected institution. Hit testing now blocks only visible inspector/HUD controls, and the shared camera-control strip sits above the World Switch. These fixes preserve the existing rotation/zoom/fit/list commands.

The first opt-in march-capture helper was not sufficient delivery evidence. Its gathering/near-target condition could recall before cargo became positive, and its success fallback accepted an increase in wood that passive production could supply. Inspection found no gathering-delivery report for that preliminary run. Its PASS marker is excluded from delivery acceptance. The corrected helper requires positive observed cargo, a new Delivered report matching the actual army, and restored reserves after return; it fails on timeout instead of accepting passive income. This changes only the opt-in QA helper. Its fresh replay on separate port 8131 used a new guest and observed 80 cargo before Recall. Final desktop and compact replays also passed: each new matching Delivered report records 80 food, zero other delivered resources, zero active marches and all 900 selected infantry restored to reserves (900 before/after). The final desktop report `15c24aac-48c0-4166-8702-b37179c63162` excludes two earlier report IDs captured in its baseline, demonstrating that an older success cannot satisfy the replay. Passive wood increases are not the delivery proof. Evidence: [strict client capture](evidence/premium-polish-20261206/native-march-capture.json), [confirmation from the actual copied server save](evidence/premium-polish-20261206/native-march-server-confirmation.json), [formation](evidence/premium-polish-20261206/after/formation.png), [after delivery](evidence/premium-polish-20261206/after/after-delivery.png). All five pre-existing historical capture files were restored byte-for-byte. The strict checker and nine test groups pass; the negative tests exercise 76 invalid cases, including zero/invalid cargo, short delivery, reused or mismatched identities, missing reserves and malformed success state. A subsequent native review found formation-footer text clipped by the bottom rail. The final player now reserves a font-measured footer inside the body, places a separate three-action row above it, and measures the ALL READY control to keep its label on one line. Both desktop and 852×393 simulated-cutout formation frames show the footer and action labels unobstructed. The portrait, name, summary and troop scroller end before adjacent controls. Draw and hit rectangles move together; command and selection expressions remain unchanged. The compact replay uses a separate copied save on port 8132 and also satisfies the strict positive-cargo/new-report/reserve-return conditions. Evidence: [compact formation](evidence/premium-polish-20261206/after/formation-compact-cutout.png), [compact strict proof](evidence/premium-polish-20261206/native-march-compact.json). This remains desktop simulation, not physical Android acceptance.

## Subjective frame scorecard

Assessed on 2026-12-09 against the existing original Myth art direction. A score of 3 denotes a deliberate playable presentation; it is not a large-studio production score. The baseline city frame shows louder cyan/gold chrome, shiny foliage and duplicate selected-building labels. The final frames reduce those conflicts while retaining the existing models. Entry/commander have no matched baseline captures, so no numerical before/after score improvement is asserted for them. The scoped Unity material/sampling tests and source inspection support the review, but a full live-scene audit of every default material, font and particle tint was not performed. These scores are frame assessments, not that broader palette certification.

Standard city — [`city.jpg`](evidence/premium-polish-20261206/after/city.jpg):

Palette discipline: 4/5 — navy/cream/bronze HUD and restrained vegetation fit the established red/teal civic palette.

Style uniformity: 3/5 — the painted interface and simple civic meshes read deliberately; detailed imported foliage and repeated foundation plots still need art-direction work.

Lighting depth: 3/5 — facade and canopy detail survive the softer key/fill balance; ground contact and broader terrain depth remain simple.

Silhouette: 3/5 — civic roofs and resource props are distinguishable, but several low-level institutions remain generic.

UI intentionality: 4/5 — one selected-building caption, named age plate, fitted quest text and quieter medallions improve hierarchy.

Feedback visibility: 3/5 — build/lock/status affordances are visible in the calm view; the working frame below supplies the active-job proof.

Commander close view — [`commander.jpg`](evidence/premium-polish-20261206/after/commander.jpg):

Palette discipline: 4/5 — the navy/bronze frame supports gold/blue equipment and readable skin.

Style uniformity: 3/5 — the detailed figure is coherent inside its card, while its bright court and simpler city backdrop remain visibly different treatments.

Lighting depth: 3/5 — isolated key/fill/rim lighting preserves the model's form without bleaching the city; the court remains bright.

Silhouette: 4/5 — spear, shield and crest distinguish the Captain at this framing.

UI intentionality: 4/5 — role, level, stars, skills and assignment actions have clear grouping.

Feedback visibility: 3/5 — pose controls and selected state are legible; a still does not establish animation quality.

Working-job view — [`city-details-feedback.jpg`](evidence/premium-polish-20261206/after/city-details-feedback.jpg):

Palette discipline: 4/5 — active progress uses the same bronze/navy/cream vocabulary.

Style uniformity: 3/5 — construction props and the inspector fit the current scene; repeated low-level art remains visible.

Lighting depth: 3/5 — the job frame retains the same readable scene exposure.

Silhouette: 3/5 — the selected Citadel and crane remain identifiable behind the inspector.

UI intentionality: 4/5 — the institution, target level, remaining time and refund resources are grouped in one inspector.

Feedback visibility: 4/5 — the actual paid job shows countdown/progress and was subsequently observed complete.

The fix pass replaced duplicate selected labels, balanced scene light/material response, retained mapped shader states in the player, isolated preview lighting, corrected compact popover layering/row sizing, and restored inspector picking/scrolling. Larger authored building/terrain sets, consistent character/environment treatment, crowd/march readability, color-vision/device audits and measured busy battles remain product work. This pass does not certify AAA or studio-equivalent completion.

## Build and publication evidence

The final Windows x86_64 client build command exited 0. `work/premium-polish-20261206/unity-final-label-build.log` records `Build Finished, Result: Success`, the created ZIP and no C# build errors, followed by the final source-bound review. The generated player is `dist/PremiumPolish-20261206/Game/ThronesOfMyth.exe` (667,648 bytes); the client ZIP is `dist/Thrones-of-Myth-PremiumPolish-20261206.zip` (534,409,700 bytes). The final desktop and compact captures exercise this build. Generated builds and private work data are not source-control inputs.

`python -X utf8 scripts/publish_task.py` completed all 107 required publication commands on 2026-12-08; the ignored `publication-final-checks.log` records success. The plan includes the 17,196 portable presentation assertions and relevant server/infrastructure regressions. Its full server suite reports 514 passed and five Linux/symlink fixture skips on Windows; every required publication command ran. This is scoped regression evidence, not a full-game audit. That 107-command result is historical for the build with the city camera fix. The expanded plan adds strict native-evidence validation and negative tests as command 108. `work/premium-polish-20261206/publication-frozen-108.log` records a successful final 108-command run on 2026-12-09, including 514 server tests passed and the same five platform-fixture skips on Windows; every required command ran. After the whitespace-only asset cleanup, the actual Unity review and the current combined/polish evidence validators passed again. Guarded publication and the remote SHA remain unconfirmed.

Cleanup is recorded in [`native-verification.json`](evidence/premium-polish-20261206/native-verification.json): the original profile name and four application display preferences are restored, session credentials are untouched, owned QA clients are absent, and temporary ports 8130/8131/8132 are closed. The original source-save hash is unchanged. The same record binds the final build/assembly and 16 capture hashes; it contains no save or session credentials.

## Remaining verification

- Commit only verified scope, run guarded publication and confirm the remote SHA. Publication is not yet claimed.

Physical Android, reduced-motion behavior across the broader UI, color-vision/device audits, a full live-scene material/font/particle audit and busy-battle performance remain outside this acceptance record.
