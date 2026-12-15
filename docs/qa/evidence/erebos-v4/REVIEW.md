# Erebos V4 — offline Unity review

Owner visual approval is withheld. This is not a launch scene.

The review runs only with `--thrones-erebos-review`. A normal launch and `--thrones-world-v2` do not build it. Nothing in this review is sent to a kingdom server, and the authoritative world map is unchanged. Combat, Rage, and Solar Fury exist only inside this offline fixture.

## What plays

The default clock advances. `--thrones-erebos-freeze`, and the parity stills inside `--thrones-erebos-evidence`, hold the reference clock at 18 seconds.

Live motion follows the Erebos V4 demo: banner wave, river glints, altar and camp sparks, embers, fog wisps, birds, building glows, two walking patrols, and the player's march. Trees and ground cover stay still, because the demo does not sway them. Adding sway would move the frozen frame off the browser stills.

Soldiers are drawn as separate limbs, shields, weapons, and a banner. Idle, walk, and attack cycles come from the demo's soldier function. A selected site shows a dashed approach. A march uses that road, then fights or gathers on its own. Rage rises by 20 on each swing. At 100 Rage, Solar Fury fires on its own, spends the Rage, and continues the fight. There is no skill button.

The interface is English. Panels are rounded with a gold rim. The title mark is a twelve-ray sun. The resource bar, campaign card, minimap, selection card, health bar, and Rage bar are drawn in the review. The 1440×888 HUD-off stills are the placement check. Browser HUD stills are JPEGs with the browser's own type, so their channel error is not a placement error.

A 1920×1080 capture is a native framebuffer of the same camera center and zoom. The orthographic height stays tied to the 888-pixel logical view, so the wider window shows more of the map around that center.

## Performance

Machine: GeForce GTX 1080, Direct3D 12, vSync off. The player log says vSync does not limit the frame rate, so frame time is taken from the CPU clock. Screenshot capture is not part of these samples.

| Scenario | Samples | Median | P95 | P99 | Worst |
| --- | ---: | ---: | ---: | ---: | ---: |
| Idle at the grove | 709 | 5.079 ms | 5.939 ms | 6.370 ms | 7.093 ms |
| Continuous scroll | 561 | 6.504 ms | 7.992 ms | 8.551 ms | 9.379 ms |
| Zoom | 607 | 5.819 ms | 7.597 ms | 8.866 ms | 9.468 ms |
| Combat | 406 | 13.740 ms | 15.788 ms | 16.372 ms | 17.591 ms |

An earlier pan on the frozen build, also without screenshots, recorded 4000 samples: average 0.514 ms, median 0.48 ms, P95 0.856 ms, worst 92.018 ms. That 92 ms figure is one sample. It did not recur. The live profile's worst frame is 17.591 ms, during combat, where both formations and the dashed route are rebuilt.

## Evidence

Stills and the video are in `player/`. Browser-versus-Unity pairs are in `compare/`.

Placement against the browser HUD-off stills, mean absolute channel error, no anchor shift:

| View | Mean absolute error |
| --- | ---: |
| Grove | 0.37 |
| Fields | 0.43 |
| Full kingdom | 0.59 |

Remaining visible differences: soldier outlines are filled shapes rather than the browser's antialiased strokes, spark edges are a little harder, and the Unity type is Georgia/Arial rather than the browser's exact font rendering. Those are recorded, not approved.

`player/erebos-live-60s.mp4` is 1440×888, 30 frames per second, 1800 frames, 60.000 seconds. It shows the grove, a move to the fields, a march, the fight, and a return to the full kingdom.

## Launch check

On this player build, `--thrones-client-only` did not log an Erebos build and did attempt a local kingdom connection. `--thrones-world-v2 --thrones-client-only` logged `WorldV2 presentation active` and did not build Erebos.

No production deploy.
