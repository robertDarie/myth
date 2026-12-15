# Erebos V5 candidate

**OWNER VISUAL APPROVAL PENDING**

This is an offline visual candidate. It is not the default game, and it is not a server map.

The candidate starts only when the player is given both `--thrones-erebos-review` and `--thrones-erebos-v5`. `--thrones-erebos-v5` by itself does not build the review. A launch with `--thrones-world-v2` logged `WorldV2 presentation active; legacy kingdom environment was not built` and did not build Erebos. The only connection attempts in those isolated launches were refused by `127.0.0.1`. No kingdom was contacted.

The V4 control remains `dist/Erebos-Review` and `docs/qa/evidence/erebos-v4`. This candidate is `dist/Erebos-V5-Review`. The desktop game shortcut was not replaced.

Base revision: `0dc35d0cc68852736b70e1d2bd4f887382f62b5a`.

## Play

```text
dist\Erebos-V5-Review\Launch-V5.cmd
dist\Erebos-V5-Review\Launch-V4.cmd
```

Kit: `work/Erebos-V4/Erebos-V4`. The fixture starts with one campaign win already recorded. That is the existing review fixture, not a new-player progression test.

One attack on Forsaken (id 49) cast Solar Fury once, returned, and added 36 gold once. An early Recall during the outbound march returned with no cargo and did not pay. A second Recall during the return did not start another return. Dismiss, the minimap, and Escape left the order on Forsaken. Home, the ally, and Mist Bridge stay labeled Zoom in and cannot start a march.

## Motion and the world

The eight pose stills are `pose-00.png` through `pose-07.png`. Teams stay blue and dark red, with shields and banners. The figures are drawn from parts in this player. They do not yet have dedicated stride and strike art, so the attack frames stay close together. That is an owner decision, not a claimed finish.

Mist Bridge (id 18) matches its route anchor. The measured anchor miss is 0. The painted arch is shifted by the existing sprite (local Y -35, vertical scale 0.89), and the march dash crosses beside the deck. The march was not bent to hide that.

Contact shading was added under one gate, one bridge, and the nearby Eos resource cluster. The wall ring, gate masonry, and bridge banks are still the baked picture. They need their own art before they can read as built structure. This is not a server-authoritative crossing.

## Performance

Machine frame times are CPU `unscaledDeltaTime`, vSync off, screenshots off. `FrameTimingManager` returned no GPU time, so GPU timing is unavailable. The historical V4 combat P95 of 15.788 ms mixed travel and fighting. This table is fight-only and is not that sample.

| Phase | Samples | Median | P95 | P99 | Worst | Share over 16.67 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Idle | 928 | 3.845 | 4.716 | 5.115 | 5.768 | 0 |
| Scroll | 821 | 4.391 | 5.441 | 6.007 | 6.648 | 0 |
| Zoom | 843 | 4.195 | 5.582 | 6.342 | 8.940 | 0 |
| Outbound | 604 | 8.671 | 10.071 | 10.484 | 11.545 | 0 |
| Fight | 588 | 9.048 | 10.126 | 10.909 | 12.606 | 0 |
| Return | 656 | 7.988 | 9.367 | 10.100 | 10.668 | 0 |

No phase had a frame over 33.33 ms. Route-length caching was left unchanged because these frame times do not show that allocation as the thing to fix.

The continuous clip is local: `work/Erebos-V5-QA/2026-12-15/capture/erebos-v5-live.mp4`. Departure 1.003 s, fight 6.500 s, one cast at 9.644 s, return 12.150 s, march removed 17.663 s. The player wrote 702 raw frames. ffprobe reads 442 frames in a 17.680 s, 1440×888 file. The difference is timestamp packing in the encoder, not a second take.

## Owner decisions

1. Troop readability and motion.
2. HUD clarity.
3. World integration, including the bridge deck that the march does not follow.

**OWNER VISUAL APPROVAL PENDING**
