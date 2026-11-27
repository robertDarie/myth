# Native visual polish â€” 2026-11-27

Visual-only work over Cursor's dirty Meshy source at 9d975d73aad59b5bbc87c0da0eca8fa21b973474. No new assets were generated and no Meshy credits were spent. The original six modified sources, staged FBX/PBR Resources, import helpers and review assets were preserved. The input ZIP has SHA256 e6cf08bdd3b6754693013d1af3e501ee934f1a1fc56f4bfbb7763825789e8057. Both original archives passed all 177 manifest entries. The separate MeshyQA tarball hashes to 5d8fbd5874afafdc453bd87be96f6cc886e40ae3d7dabd4c82ab4698df3e373a, matching archive-meta.json; its embedded handoff's 739d3489â€¦ checksum is stale.

## Findings and corrections

- The live path is WorldView.Sync(camps) -> Put -> WorldArtFactory.Build -> ImportedPbrCandidate. Native audits recorded actual MeshRenderer, mesh, material and texture IDs, UV0 ranges, transform matrices, and texture scale/offset. At a stationary camera the shelter followed and turned with the existing server patrol. UVs, PBR bindings and texture offsets stayed stable. No independent camera-driven texture sliding or shared-material texture mutation was reproduced. WorldActorAnimation's recoil block sets per-renderer color, not texture coordinates.
- Restore original Forsaken troop art for mobile camps. The rigid shelter looked like a moving building, enlarged the overlap with the fixture beacon and turned with unit animation. Keep the staged shelter available through an explicit review flag. Camp position interpolation now follows the existing army/scout presentation path; authoritative patrol rules, coordinates and speed are unchanged.
- Fit candidate bounds in attachment-parent coordinates. The former world-space fit cancelled caller-owned .26/.42 tree scale and yaw, and planted imported geometry at world Y=0 rather than its caller's terrain elevation. The fix preserves scale variation and ground anchors. Matte olive tint/smoothness reduces TwistingOak's bright plastic appearance.
- Restore readable wheat, rock, timber and ore resource visuals. In native same-camera comparisons the staged kits still read as dark blocks/huts after fitting. ResourceSiteVisual, node IDs, gathering and stock logic are unchanged. Also remove the review candidate's post-fit .85 rescale that lifted its off-center pivot above the fitted ground anchor.
- Keep staged Greek agora, athenaeum, outlook and sanctuary art; normalize civic candidates to a more consistent 1.9 local-unit envelope. Restore the existing House of Renewal and Forge of Dawn silhouettes: the firelit healer and dark gate-like forge remained inconsistent with the civic style after fitting. The Citadel remains the existing Greek art.
- Raise construction hoists above actual district roof bounds. Live Outlook and Athenaeum selection, paid upgrades, countdowns and completion were exercised in the disposable city.
- Remove baked radius-5 connected-landmark rings. WorldView.DrawSupply now owns reach rings through the existing authoritative TerritoryReach rules; native Show/Hide testing confirms they disappear. Supply radius is unchanged.
- Anchor site labels above actual art bounds, and reserve province titles for overview zoom instead of covering the close map.

## Native acceptance

Windows, Unity 6000.3.0f1, GTX 1080, Direct3D 12. Played Greek city and starter region at home map zoom 10, closer city zoom and rotated city views. Map camera supports pan/zoom, not rotation. Compared Meshy/fallback landmarks in the same running WorldView without changing camera/lighting. Reviewed levels 3â€“6, connected fort/beacon, disconnected beacon, Godbreaker, resource nodes and crowded city scenery.

Confirmed matching context panels for camp, fort, beacon and Godbreaker; beacon Garrison/manage opens Rallies & garrisons. Confirmed Outlook panel/upgrade to level 3 and Athenaeum paid construction cue. Disconnected fixture reports DISCONNECTED; fog-hidden beacon shows a label with no visible mesh/reach ring. Supply reach toggles on/off. Candidate transform/terrain elevation, selection footprint and stronghold-versus-fort size checks pass in actual Unity (VisualPolishValidation).

The fixture is synthetic and disposable: a separate QA guest, all existing city districts exposed, starter explored sectors and QA resources for upgrades. No real saves were used or changed. The earlier cloned identity shared Mason's exact location; that artificial duplicate city was separated before the complete before/after captures. No server mechanic or reference numerical change was made. Normal player input was used for acceptance; captured frames are native player screenshots.

## Evidence and build delivery

Native captures and renderer audits are delivered separately with the review builds. Primary pairs are city-before-complete-fit.png / city-after-final-fit.png and map-before-complete-home.png / map-after-final-home.png. They use the same home/fit camera and lighting. The city upgrade exercise advanced Outlook from 2 to 3 between captures; this is fixture progression, not a balance change.

Windows review packaging uses a separate QA PlayerPrefs identity and isolates launcher saves/logs under LocalAppData/ThronesOfMythQA/VisualPolish. Linux has a separate named build output so the supplied archive is preserved. Both builds use the same source and assets; manifests, source inventory and SHA256 sidecars identify the delivered payloads. The updated Linux handoff explicitly distinguishes Windows acceptance from unexecuted Linux runtime testing.

The research gate exemption documents presentation-only changes. The 95-command publication plan initially found stale current Unity evidence and a Windows test-temp cleanup race. Actual CombinedIntegrationReview was rerun, its fresh output copied to the current evidence location, and the test fixture now awaits bounded asynchronous directory cleanup without weakening assertions. Both targeted reruns passed. Full publication results are recorded in the delivery evidence.

## Remaining limits

- Linux runtime was skipped at the user's direction; WSL and Docker were left unchanged. Native glibc/GPU Linux acceptance remains required.
- Independent UV/texture sliding was not reproduced. The staged shelter remains disabled for patrols. Revisit only in an opt-in candidate comparison if a separate shader/driver issue is reported.
- The supplied disconnected beacon at (40,8) lies on a mountain boundary and is partly occluded by scenery. It selects and reports its state correctly; that synthetic fixture placement was not turned into a gameplay placement-rule change.
- No independent user acceptance, full combat/depletion/performance certification, every camp tier, or other-GPU/driver certification is claimed.

## Late native depth-fighting correction

Striping around resource pads reproduced with shadows both enabled and disabled. The actual chamfered-pad geometry had a top at y=0, exactly coplanar with flat clearing terrain. Lifted that top by .02 visual units. Native same-camera stationary, zoom and pan retests show clean earth beds; resource selection remains intact. Added an actual Unity geometry regression. This is depth fighting, independently of the disabled shelter's patrol-transform problem. No shader texture animation or gameplay coordinates were changed.
