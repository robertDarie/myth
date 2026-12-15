# Erebos V5.1 candidate

**OWNER VISUAL APPROVAL PENDING**

This is a repair pass inside the pending V5 review. It does not approve the picture, and it does not start a server map.

The candidate starts only when the player is given `--thrones-erebos-review`, `--thrones-erebos-v5`, and `--thrones-erebos-v5-1`. The extra flag by itself does not build a review. A launch with only that flag tried `127.0.0.1:9` and did not log `Erebos review built`. A `--thrones-world-v2` launch logged `WorldV2 presentation active; legacy kingdom environment was not built` and the same refused local port. No kingdom was contacted.

V4 stays at `dist/Erebos-Review` (built 2026-12-14). V5 stays at `dist/Erebos-V5-Review` (built 2026-12-15 06:29). This candidate is `dist/Erebos-V5-1-Review`. The normal desktop shortcut was not pointed at it.

Parent revision: `a53e771e73fcddf4e447541de6325d9d789dd3b7`. The published revision is recorded after the push.

The fixture already has one campaign win. That is not a new-player progression test.

## Play

```text
dist\Erebos-V5-1-Review\Launch-V51.cmd
dist\Erebos-V5-1-Review\Launch-V5.cmd
```

Kit: `work/Erebos-V4/Erebos-V4`. The videos stay in `work/Erebos-V5-1-QA/2026-12-15/capture/` and are not in this folder.

## What changed, and what is still a baked picture

| Item | Status | Note |
| --- | --- | --- |
| Paving row parked on the bridge pivot | VERIFIED | Size 164, child offset -59.743. The march path was not an input. |
| Mist Bridge (id 18) troop crossing | OWNER REVIEW | Entry, middle, and exit, both directions, in the stills below. |
| Dawn, Frost, and Dusk bridges (ids 3, 35, 52) | UNVERIFIED | Same transform and a placement still each. No troop march was run on them. |
| Eos and Forsaken figures | OWNER REVIEW | Filled helmets, tunics, limbs, spears, and side shields. Close shots read as soldiers. Realm zoom is still small. |
| Rage number and fill | VERIFIED | Both use the order's Rage. The cast frame shows 0% plus a separate Solar Fury label. |
| One cast and one delivery of 36 gold | VERIFIED | Forsaken id 49. March cleared. Gold delta 36. |
| Early Recall live click | UNVERIFIED | `Recall()` was not changed and still refuses a fight. This capture did not click it. |
| Iron Gate wall | UNVERIFIED | A trial masonry strip doubled the baked wall and was removed. The gate stamp and the baked wall remain. |
| 30 fps clips | VERIFIED | ffprobe matches the submitted frame count. See `capture-audit.csv`. |
| CPU profile, recording off | VERIFIED | Fight P95 5.572 ms. No sample over 16.67 ms. GPU time was unavailable. |

## Bridge

Mist Bridge is the road to Forsaken id 24. The route was not moved. The V5 sprite kept local Y -35 and a vertical scale of 0.89, so the paving sat off the pivot. The candidate parks texture row 32 on the pivot and uses a vertical scale of 1.45. The far parapet draws behind the troops. The near lip draws in front of their feet.

Stills: `cross-out-entry.png`, `cross-out-mid.png`, `cross-out-exit.png`, `cross-back-entry.png`, `cross-back-mid.png`, `cross-back-exit.png`, `bridge-18-close.png`.

Placement stills for the other orientations: `bridge-3-close.png`, `bridge-35-close.png`, `bridge-52-close.png`.

## Soldiers and the cast

`stride-00.png` through `stride-07.png` are live samples from a moving march, about 0.14 s to 1.06 s, travel 17 to 133. `attack-00.png` through `attack-07.png` are one swing, about 0.07 s apart. `card-cast-1440.png` is the automatic Solar Fury on Forsaken id 49: Health 70%, Foe 27%, Rage 0%, and the Solar Fury label. `card-fight-1920.png` is the same fight at 1920×1080 before the cast.

The follow clip runs from departure through one cast, the return, and two seconds after the march disappears. Gold in that ending state is 922, which is the fixture's 886 plus 36. The fixed-camera clip holds Mist Bridge until the fight begins.

## Gate

`gate-near.png`, `gate-normal.png`, and `gate-realm.png` show Iron Gate as it stands. The wall in those frames is the baked land image plus the existing gate stamp. A separate wall overlay was tried, landed as a second outline, and was taken out. A replacement needs a piece cut to the baked crest, about 130 by 46 pixels on the land image, centered near (1346, 756) and rotated about 27 degrees. That art is not in this candidate.

## Performance

Recording was off. CPU time is `unscaledDeltaTime`. `FrameTimingManager` returned no GPU time. The V5 fight P95 of 10.126 ms was an earlier sample on this machine. This table is the V5.1 sample. No phase went over 16.67 ms.

| Phase | Samples | Median | P95 | Worst | Over 16.67 ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| Idle | 636 | 4.117 | 4.891 | 6.081 | 0 |
| Scroll | 610 | 4.284 | 5.171 | 6.350 | 0 |
| Zoom | 624 | 4.165 | 5.112 | 5.887 | 0 |
| Crossing | 370 | 5.085 | 6.067 | 9.268 | 0 |
| Fight | 1166 | 4.676 | 5.572 | 7.843 | 0 |
| Return | 3463 | 4.578 | 5.575 | 7.500 | 0 |

The follow clip submitted 1217 frames and ffprobe decoded 1217 frames at 30 fps, 40.567 s. The fixed-camera clip submitted 562 and decoded 562, 18.733 s. Presented frames that fell between capture instants are counted as unsampled, not as dropped encoder frames.

## Owner decisions

1. Troop motion and readability.
2. HUD clarity.
3. World integration, including Mist Bridge and the unfinished gate wall.

**OWNER VISUAL APPROVAL PENDING**
