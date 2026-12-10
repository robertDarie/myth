# Timber Road Phase 2 — remaining illustrated asset requests

Generated tileable albedos are already integrated under
`client/Assets/ThronesOfMyth/Resources/Art/TimberRoad/`:

| File | Role |
|------|------|
| MeadowGrass.jpg | Meadow detail / grass |
| WornRoad.jpg | Sandy road / apron |
| Limestone.jpg | Cliff / rock masonry |
| IvoryStone.jpg | Citadel stone |
| TerracottaRoof.jpg | Fired roof tiles |
| ShallowWater.jpg | River / water ribbon |

Image generation returned **JPEG plates with opaque backdrops** for the following.
They are staged for reference but **not** wired as cutout sprites until true
transparent PNG / atlas plates are supplied:

1. **Olive tree crown** — silver-green canopy, gnarled trunk, transparent PNG, ~512–1024, orthographic 3/4.
2. **Cypress spire** — tall dark Mediterranean cypress, transparent PNG.
3. **Forest cluster** — 3–5 pine/olive mix as one sprite, transparent PNG.
4. **Flowering bush** — pink/purple Mediterranean blooms, transparent PNG.
5. **Wildflower patch** — low ground flowers, transparent PNG.
6. **Timber mill log stack** — individually readable bark rings, transparent or albedo+alpha.
7. **Greek citadel elevation** — painted orthographic facade plate for Greek keep (optional atlas).
8. **Waterfall foam sheet** — soft white foam strips, transparent PNG.
9. **Contact-shadow disc** — soft elliptical shadow, transparent grayscale PNG (optional; procedural discs are in code).

Preferred delivery: PNG with straight alpha, gamma, no baked UI chrome, matching
`work/TimberRoad/Reference/Valley.png` saturation. Place under
`client/Assets/ThronesOfMyth/Resources/Art/TimberRoad/` with matching names
`OliveTree.png`, `Cypress.png`, `ForestCluster.png`, `FlowerBush.png`,
`WildflowerPatch.png`, `LogStack.png`, `CitadelFacade.png`, `WaterfallFoam.png`.
