# Iron Gate wall — OPEN

The finish candidate does not add a wall layer. The last clean view is the baked land image plus the existing gate stamp. A trial masonry strip in the previous V5.1 build sat beside the gate as a second outline and was removed.

## What is already there

- Baked pixels: `work/Erebos-V4/Erebos-V4/art/land.jpg`, 3600 by 2220. Iron Gate id 19 sits on a dark curved band with a repeated square top.
- Live layer: `art/gate.png`, placed by the existing stamp at the gate node. It is a two-tower gate with an eagle and banners. It is not a wall section.
- Marked crop of the two joins: `gate-joins.png` in this folder. The crop is land.jpg pixels (1000, 620) through (1580, 1020). The left yellow box is land pixels (1136, 888)–(1224, 978). The right yellow box is (1328, 692)–(1488, 764). Both sit on the baked crenellated band, on either side of the gate node (1281.6, 850.1), not on the road and not on a second gate.

## What a replacement has to include

- One short stone section on each side of the existing gate, about the length of those boxes.
- The same perspective and light as the gate stamp. A top edge, masonry joints, and a footing that meets the road.
- A mask that hides only the baked squares under the new stone. One wall contour. No second gate, no repeating flat strip.
- Pivot on the gate node. Do not move the node, the road, or the sites.

Until that piece exists, world integration of the gate stays open.
