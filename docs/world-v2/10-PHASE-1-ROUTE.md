# World V2 phase 1 — review-save route

Measured from the Timber Road review save with the server `route()` in `server/navigation.mjs`. Same-province marches are a straight line. This prototype does not change routes, schemas, or march admission.

Player `TimberRoadPlay`, civilization Greek, province `outer-marches`.

| Point | Id | X | Z | Notes |
| --- | --- | --- | --- | --- |
| Home | city of `01926225-d4c2-4016-8c6d-a6a297ed33f2` | 130.360 | 116.383 | Deck log 130.361, 116.383 |
| Near wood | `frontier-144-112-wood` Suncrest Grove | 139 | 115 | 8.75 units east. Fully explored. Too short for the citadel plate plus a one-second deck. Bound logs only. |
| West wood | `frontier-112-112-wood` Suncrest Grove | 107 | 115 | 23.401 units west. Same province. Straight route. Hidden by fog until `scout-send`. |
| Deck center | — | 119.147 | 115.719 | 48% of the way from home to the west wood |

Direction toward the wood is approximately `(-0.998, -0.059)`. The camera-facing perpendicular (south) is approximately `(0.059, -0.998)`.

Deck half-length 2.7, half-width 1.15. Oriented corners:

- 121.775, 117.027
- 121.911, 114.731
- 116.384, 116.708
- 116.520, 114.412

The river and the road are built on this line. The road mesh stops at the deck ends. Decorative props are kept off the deck and off the road centerline. The near wood is not given a second mill.

## Fog blocker

The west wood is legal once it is visible. On the fresh review copy, fog hides it from about the middle of the segment until a scout reaches `(107, 115)`. The capture sends `scout-send`, waits until `frontier-112-112-wood` appears with remaining wood, then `form-and-send` gather. That is the server’s own reveal. The army is not moved by the client.

First-frontier wood does not have an outbound route from this city: the city does not own a gate, and `route()` fails closed.

## Crossing record

Server army positions on the final capture entered the east end, crossed the deck, and left the west end. Consecutive positions are joined by the same straight line the server uses between polls. Segments longer than 6 units are ignored.

- Inside the deck, along-track coverage reached **-2.326** and **2.332** (the pass requires both ends beyond ±1.6).
- A server sample was inside at along **-1.890**, then **-1.022**, **0.275**, and **1.577**.
- The next sample was outside at along **2.440**, west of the deck, toward the mill.
- The return march crossed the same deck. Wood rose by 86 (49608 to 49694) and a new Delivered report arrived.

A corner touch does not satisfy the inset test. The log is `05-bridge/crossing-verdict.txt` plus the sample excerpt `05-bridge/deck-samples.txt`.
