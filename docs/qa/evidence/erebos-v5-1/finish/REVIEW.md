# Erebos V5.1 finish — crossing and combat review

Offline candidate only. It runs when `--thrones-erebos-review`, `--thrones-erebos-v5`, and `--thrones-erebos-v5-1` are all present. The published stills in the parent folder are the before set from `88f038b`. This folder is the repair. V4 and V5 players were not rebuilt.

Launch: `dist\Erebos-V5-1-Finish\Launch-V51.cmd`

Fallback if this build is blocked: `dist\Erebos-V5-1-Review`

**OWNER VISUAL APPROVAL PENDING**

## Five minutes

1. Empty Mist Bridge, then the same bridge with troops: [bridge-18-close.png](bridge-18-close.png), [cross-18-out-mid.png](cross-18-out-mid.png), [cross-18-back-mid.png](cross-18-back-mid.png). The before close shot is [bridge-18-close.png](../bridge-18-close.png).
2. The other three decks: [cross-3-out-mid.png](cross-3-out-mid.png), [cross-35-out-mid.png](cross-35-out-mid.png), [cross-52-out-mid.png](cross-52-out-mid.png).
3. One hit and the cast: [attack-03.png](attack-03.png), [card-cast-1440.png](card-cast-1440.png).
4. The march, at normal speed, is a local file: `work\Erebos-V5-1-QA\2026-12-15-finish\erebos-v51-finish-share.mp4` (6,927,841 bytes, 1,226 frames, 30 fps, 40.867 s).

## Bridge seam

The dark diagonal was a straight cut at texture row 48. After the bridge rotation that cut is a screen diagonal, and bilinear sampling mixed the stone with transparent black. The pale angular borders were procedural rocks drawn on top of artwork that already has banks and flowers. Both are gone.

The deck is now the full bridge image. A curved lip, the bottom 14 pixels of each column's opaque run, is drawn over the soldiers so the near parapet can cover feet. The paving behind the bodies is unbroken. Pan frames [bridge-18-pan-a.png](bridge-18-pan-a.png) and [bridge-18-pan-b.png](bridge-18-pan-b.png) shift the camera 40 map units and show the same deck. The dashed route stays visible on the approaches.

## Crossings

Legal destinations, with the fixture's existing campaign win: Mist 18 to Forsaken 24, Dawn 3 to 9, Frost 35 to 41, Dusk 52 to 58. Bridge nodes stay non-orderable. The march path was not moved.

Samples below are only frames whose march center is within 22 world units of the bridge axis and within 40 units along it. A straight approach can project onto that axis while the army is still hundreds of units away. Those frames are not in this table.

Center lateral miss is 0 world units and 0 screen pixels on every on-deck sample. The outer file is the existing slot 18 world units off the centerline. On the close frames those soldiers stand on the parapet stones. Their feet are on the deck. The bridge was not scaled to hide that.

| Bridge | Dest | Dir | Time (s) | Along | Frames |
| --- | --- | --- | --- | --- | --- |
| Mist 18 | 24 | out | 13.231–14.066 | -39.9 to 39.4 | f2351–f2451 |
| Mist 18 | 24 | back | 26.031–26.893 | -40.0 to 39.7 | f4677–f4786 |
| Dawn 3 | 9 | out | 1.725–2.562 | -40.0 to 39.7 | f304–f409 |
| Dawn 3 | 9 | back | 14.345–15.177 | -39.6 to 39.4 | f2669–f2780 |
| Frost 35 | 41 | out | 32.352–33.187 | -39.5 to 39.2 | f5634–f5727 |
| Frost 35 | 41 | back | 44.906–45.721 | -39.5 to 39.6 | f7827–f7933 |
| Dusk 52 | 58 | out | 21.968–22.805 | -39.7 to 39.6 | f3260–f3358 |
| Dusk 52 | 58 | back | 34.286–35.121 | -40.0 to 39.5 | f5434–f5545 |

Clean entry, middle, and exit stills are the `cross-*-entry.png`, `cross-*-mid.png`, and `cross-*-exit.png` files. The full sample log is [crossings.csv](crossings.csv). No debug lines were drawn on the stills.

The fixed-camera clip holds Mist through the return. Its notes record `return-crossing 25.694`. Decoded length is 27.300 s, 819 frames, matching 819 submitted frames. Dropped 0. Duplicated 12. Unsampled 1,809. Presented 2,616.

## Troops and the card

Eos stays blue, bronze, and gold. Forsaken stays dark red and charcoal. At realm zoom the figure becomes a cloak, helmet, and the leader's banner. At the close zoom the bodies have a torso, limbs, spears, and shields. Formation slots are unchanged.

[stride-00.png](stride-00.png) through [stride-07.png](stride-07.png) are eight frames across one 26-unit gait as the army leaves Asteria. The follow clip is the full walk, the turn onto Mist, the fight, and the return.

[attack-03.png](attack-03.png) is the frame at fight age 0.62 s, the existing sim hit. The front spears are extended and a contact spark sits between the ranks. The bodies stay in their slots. [card-cast-1440.png](card-cast-1440.png) shows one gold ring on the Forsaken and the crest on the Eos leader. The Forsaken label sits below the group.

The card groups each label with its own value. Health is the cyan bar. Foe is text on the next row. Rage is its own bar. "Eos · Solar Fury" appears beside that bar during the cast. There is no skill button.

Rendered rage fill, read from the bar pixels on the id 49 fight: 0, 0.188, 0.385, 0.573, 0.771, then 0 on the cast frame, then 0.188 on the next gain. The cast frame is rage 0. No 100% frame was held. The log is [fight-49.csv](fight-49.csv).

## Deliveries and controls

Id 49, its own run: one Eos cast, march cleared, gold delta 36. The control poke during the outbound march left the order on 49 (`held`). Recall clicks during the fight left the phase on fight.

Id 24, its own follow clip: one cast, march removed at 38.837 s, and the closing frame shows gold 922 with "Delivered to Asteria +36". Fixture gold starts at 886. That +36 is this march, not the id 49 table. The recording-off profile of the same destination also ended at gold 922 and one cast.

[controls.csv](controls.csv), all through the real hit path except Escape:

- Early Recall on 24 paid 0 gold and the march cleared.
- Recall during the timber gather paid 0 wood. The next completed gather paid 120 wood once.
- A second mission on Forsaken 1 started, then Recall.
- Dismiss, a world click, the minimap, the HUD toggle, and Find march left the id 49 order in place.
- Escape was the handler itself (clear the selection and show the HUD). A key was not injected. The march stayed.

## Performance

Recording off. The clock is the frame interval (`unscaledDeltaTime`), not a smoothness claim. GPU timing was unavailable.

| Phase | n | Median ms | P95 ms | Worst ms |
| --- | --- | --- | --- | --- |
| idle | 747 | 3.498 | 4.236 | 11.116 |
| scroll | 693 | 3.769 | 4.622 | 5.264 |
| zoom | 731 | 3.574 | 4.498 | 6.578 |
| crossing | 369 | 5.078 | 6.145 | 6.843 |
| fight | 1166 | 4.680 | 5.587 | 6.725 |
| return | 3468 | 4.580 | 5.557 | 11.802 |

No sample was over 16.67 ms. Source: [profile.txt](profile.txt).

Follow clip of id 24: presented 3,578, captured 1,202, submitted 1,226, decoded 1,226, unsampled 2,376, duplicated 24, dropped 0. Wall 40.838 s. Decoded duration 40.867 s at 30 fps.

## Iron Gate

Open. The baked wall and the existing gate stamp are unchanged. No second wall was added. The marked crop is [gate-joins.png](gate-joins.png). The request is [ART-NEEDED.md](ART-NEEDED.md).

## Owner decisions

These are separate. Technical checks do not grant them.

1. Troop readability and motion.
2. HUD clarity.
3. World integration, including the open Iron Gate.

**OWNER VISUAL APPROVAL PENDING**
