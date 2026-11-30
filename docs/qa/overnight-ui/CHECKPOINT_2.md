# Target-first interaction checkpoint - 2026-12-01

## Actual Windows interaction checks

Two fresh isolated Greek guests used different naturally chosen homes: (8.05,4.27)
and (32.20,200.18). First guest: Search, server-pinned level-one target, Attack,
New Troops, Captain plus 900 ready infantry, March accepted, field combat observed.
Second guest: repaired Citadel Info button advanced Discover city, Captain button
opened the actual commander screen; resumed after player restart at the partially
completed tutorial instead of repeating city/Captain steps. Food Search had no
reachable known node and opened Scouts with the no-route advice.

At 1600x900: clicked a real Stone node, Gather, New Troops, formed the Captain's
900 infantry and departed. Observed loaded cargo, clicked the native Recall
shortcut, saw Returning, delivery and dissolution. Exactly 2,800 Stone was
credited once (150 -> 2,950); one Delivered report, zero field troops and 900
reserves. Later observations and authority restart retained 2,950 / one report.
Reopened formation with the returned 900 reserves, then Escape to slots and
Escape to the original target without another order. Opened/dismissed Chronicles.
See cargo-delivery.json and the original Myth captures in this directory.

1920x1080 used actual fullscreen (Alt+Enter, to avoid a desktop-clipped oversized
window). HUD, menu expansion, map list, slot and formation clicks worked. A copied
disposable QA fixture revealed one existing Food node across sealed gates, without
changing routes, resources, progression or rewards. The primary March preflight
denied it; no troops departed or AP changed. The new reachable-action control
appeared. An inherited combat recovery resource was found and corrected; the rebuilt native client names Food and its reachable action searches Food rather than combat.

## Implementation / checks

Presentation intent only; /march-preview and existing form-and-send remain the
authority. Target cards avoid the chat/footer, stay fixed while a target moves,
and reposition with camera movement. Accepted commands clear stale route previews.
Known-target loss explains the disappearance before clearing selection. Definitive
atomic-send errors retain the destination resource for Find reachable. Escape and
profile cancellation invalidate in-flight presentation callbacks. Left map drag
pans; a dragged release cannot become a city entry or target order. Middle drag
and keyboard controls remain available. No server, schema, balance or reward change.

17,181 production C# contracts pass, including four pointer-cancellation tests and
two resource-recovery identity tests. Actual Unity 6000.3.0f1 compiled/built the
client and CombinedIntegrationReview passed current DTO/camera/topology checks.
Reference frames and overlays remain in ignored local QA. Pre-departure ETA for a not-yet-formed commander composition is not fabricated;
current route feedback is authoritative, and the marching/Recall rail shows actual
server-speed ETA after departure. Full hypothetical-composition ETA remains a
visible difference from the reference. Native captures are
original Myth images. Supplied frame version is UNKNOWN; measured pixel geometry
is VERIFIED locally and does not certify external mechanical parity.

The full-art final package, continuous final gameplay clip and timing are the
next checkpoint. Cursor art HANDOFF.md is not present at this checkpoint. No
Meshy calls or paid jobs were made by Codex.

Rebuilt 1280 native replay: denied Food keeps Food in recovery text; Find reachable
opens scouting when only the denied Food site is known. Chose a manual scout
destination, observed Explore confirmation and cancelled with Escape before send.
Left-drag native automation did not produce observable camera displacement in
the boundary fixture; do not treat the pure gesture checks as native pan proof.
Keyboard pan responded; scroll/drag receive a fresh test in the final player.
