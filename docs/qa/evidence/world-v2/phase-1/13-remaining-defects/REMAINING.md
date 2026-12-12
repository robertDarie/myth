# Remaining defects after phase 1

Visual approval is not granted. These are the defects still visible on the final capture.

## Still wrong

- The meadow is a temporary procedural chart. It is darker and less neon than the first capture, and it has flower and ochre bands, but it is not the painted Valley ground. Broad areas still read as one olive color.
- The road is a straight ochre band with a small wobble. It is readable at ortho 14. It does not yet have the irregular shoulders, stones, and gate connection of the reference.
- The river is one flat ribbon. Turquoise shows, and a darker center is in the vertex colors, but the surface still looks like a simple blue shape. Shore foam is thin. The ribbon remains visible past the far parapet because the river is wider than the deck.
- The bridge is temporary limestone boxes: deck, two rails, posts, abutments. Troops can travel the deck, and the near rail is a separate mesh, but it is not a stone arch and the block texture repeats.
- Fog follows authoritative cells. The edge feathers over a little more than one cell, so the old star-shaped holes are gone, and the cell steps are still visible. Deep unexplored cells stay opaque.
- Illustrated sprites sit on the terrain with a soft oval shadow. They do not yet have a painted yard, and some still read as cutouts on a flat field.
- Node labels (`Lv 6`, resource counts) still appear beside resource props. The city name is kept off the citadel, and the deck blocks labels that land on it. The march caption still sits above the formation.
- The orthographic strategy camera cannot reproduce the Valley painting’s lens. The comparison plate in `02-legacy-comparison` is for color and content, not for matching the painting’s perspective.
- The 8.75-unit east wood cannot hold this valley. The prototype uses the 23.4-unit west route and scouts it first. See `docs/world-v2/10-PHASE-1-ROUTE.md`.
- 2048 and 4096 look alike because the paint is low-frequency. The texel counts are in `03-terrain/texel-density.txt`. A painted 4096 chart is still required.
- Ground bake is about 25 seconds on the GTX 1080 before the valley appears.
- Journey capture measured 28.57 fps (351 frames, 12.29 s, 349 late against a 30 Hz clock). It was not padded to 30.

## What the three passes changed

1. Removed the star-shaped fog holes, replaced the two floating bars with a deck and rails, stopped the dark water multiply, and replaced hard rectangular contact quads with a radial blob. Before: `iteration-1-before-star-fog.png`.
2. Darkened the road toward ochre, moved the waterfall into the explored band north of the bridge, and widened the river’s deep center.
3. Lowered ambient light that was washing the ground, lengthened the fog feather, and kept the river flat so a rising sheet no longer climbed through the deck.

## Not in this phase

Map expansion, commanders, NPCs, new civilizations, server rule changes, and URP. World V2 stays off unless `--thrones-world-v2` is passed.
