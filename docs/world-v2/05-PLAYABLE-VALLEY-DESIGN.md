# First playable valley

Region name: **Valley slice**. It is the first World V2 window, not a new kingdom and not a new schema.

The approved image is `work/TimberRoad/Reference/Valley.png` (published copy: `docs/qa/evidence/timber-road-world/independent-visual-review/02-valley-reference/Valley-approved-reference.png`). That file is the look target. It is not a measurement of Rise of Kingdoms.

## Gameplay path that must exist

The playable loop, using current server rules:

1. City entrance at server `homeX`/`homeZ`.
2. A visible dirt road from that entrance to the bridge.
3. A bridge whose **deck footprint** is a published rectangle.
4. A timber mill at the server wood node used for the gather order.
5. March out, gather, return home, using `army.route` with no client-side warp.

If the wood node and the home are not on one side-to-side walk that intersects the deck, the slice is **not playable yet**. The prototype’s first job is to measure those server points in the review save and either:

- place the visual road and bridge **on** the actual route (the painting’s layout bends to the server), or
- stop and ask the owner before any server waypoint is added.

The scenic points `(33,33)` and the river samples in `TimberRoadRiver.Path` are **references for art**, not authority.

## Contents

| Element | Presentation | Authority |
|---|---|---|
| Greek citadel | Reused cutout or a new plate if the cutout fails zoom | Server home |
| Entrance | Clear ground in front of the gate, no label on the opening | Same building |
| Painted meadow | Chunk splat, not the 1024² world atlas | Visual |
| Winding dirt road | Splat or decal along an authored polyline that follows the server route | Visual, endpoints locked |
| Stone bridge | Deck mesh or a flat card **plus** a parapet card split for sort | Deck rectangle |
| Turquoise river | One ribbon following the road’s crossing, width continuous | Visual |
| Waterfall | Short drop in the ribbon where the height field steps. Reuse `TwinCascade` only if it sits on that drop. | Visual |
| Rocky banks | Splat plus a few reused ledge sprites | Visual |
| Timber mill | Reused mill sprite at the wood node | Server node |
| Forest, olive, cypress, flowers | Scatter outside road, deck, and node pads | Visual |
| Elevation | Low height field (see budgets). Gameplay y of orders stays 0. | Visual |
| Sun | Existing directional light, Timber Road key color, soft shadows | Visual |

No new resource type. No new troop.

## Camera

Keep the strategy camera so this can ship beside the old world.

| Setting | Prototype value |
|---|---|
| Projection | Orthographic |
| Default size | 14 |
| Close / far checks | 6 and 24 (inside current min 3 and the far range) |
| Offset | `(0, 42, -30)` scaled as today |
| Capture sizes | 1600×900 and 1920×1080 |

A second, **non-interactive** “painting camera” may frame a still for art compare. It is not the gameplay camera and cannot be the only evidence.

## Proportions

Author against world units, not against the PNG’s pixel scale.

| Object | Target footprint |
|---|---|
| Citadel sprite | About the current gameplay width (review matched ~255 px at normal zoom, which is a few world units). Do not scale it up to fill the painting. |
| Bridge deck | Long enough for a formation to read as “on deck” for at least one second of travel at current march speed. Record that length in the deck rectangle. |
| Road width | 2.5–3.5 world units of distinct dirt, wider than today’s sub-texel core. |
| River width | Continuous 3–4 world units, no second overlapping quad. |
| Mill | Same order as the current sprite at the node. |

Exact march speed stays whatever the server already uses. Do not tune it for the shot.

## Terrain resolution

Target: **at least one ground texel per screen pixel** at orthographic size 14 and 1600×900.

That is about 32 texels per world unit vertically (900/28). A 64×64 unit valley is about 2048×2048 texels of **unique** ground if packed in one chart, or several 1024² chunks with no shared atlas stretched over 256 units.

Practical prototype budget:

| Chunk | World size | Texture |
|---|---|---|
| Valley ground | 64×64 | 2048² meadow/dirt/rock splat set, or 4× 1024² chunks |
| Height | 64×64 samples | ±1.5 world units. Not a mountain range. |
| Water | Ribbon, ~2 m segments | 1024² surface, Repeat **authored**, not an importer accident |

Mipmaps on, bilinear, anisotropy 8, **no** second detail map multiplied by two.

## Lighting

One directional light, yaw about −42°, pitch about 52°, intensity near the current Timber Road key (`1.12` unless the capture is blown out). Ambient trilight as in `BuildKingdomEnvironment` for the timber path. Shadows soft, distance capped at 120 as today. No fog-as-beauty. Exploration veil is separate and HUD-tested both ways.

## Polygon budgets (prototype)

| Piece | Tris, rough cap |
|---|---|
| Terrain chunk | 32k |
| River ribbon | 4k |
| Bridge (if mesh) | 3k |
| Sprite props | Existing quads |
| Armies | Current unit builders |

These are ceilings for the slice, not a platform spec.

## Artist workflow

1. Paint meadow, dirt, and rock tileables that match Valley color **at 100% zoom on the terrain**, not as a concept JPEG.
2. Paint or trace the road as a decal strip with soft edges.
3. Place reused sprites. Reject any sprite that breaks into rectangles at orthographic size 6.
4. Capture with the acceptance sheet before adding flowers.
5. Do not run a paid generator. This phase forbids it, and the prototype should stay inside existing art plus hand edits.

## What “playable” means

A developer can start the flagged player on the review save, march from the city entrance to the mill, see the army enter and leave the deck rectangle, gather, and recall to home. Frame time and memory are recorded, not optimized yet. If the deck test fails, the slice is reported as blocked by route authority, not as a shader bug.
