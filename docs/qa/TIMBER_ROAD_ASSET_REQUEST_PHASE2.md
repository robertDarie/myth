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

## Delivered — first illustrated atlas (2026-12-11)

Owned 3×2 atlas extracted to transparent PNGs under
`client/Assets/ThronesOfMyth/Resources/Art/TimberRoad/Sprites/` and wired in
painted mode:

| Sprite | Role |
|--------|------|
| GreekCitadel.png | World-map Greek city / keep |
| TimberMill.png | Wood gathering site (includes hoist/logs — do not duplicate props) |
| StoneBridge.png | River crossing plate |
| OliveCypress.png | Olive + cypress accent |
| LimestoneCliff.png | Rim cliff formation |
| MediterraneanForest.png | Dense grove cluster |

Evidence: `docs/qa/evidence/timber-road-world/atlas/`.
Native source: `work/TimberRoad/SourceArt/TimberRoad_Atlas_01.png` (1536×1024 RGBA; permanent SourceArt directory for future batches).

## Delivered — terrain atlas 02 (2026-12-11)

`work/TimberRoad/SourceArt/TimberRoad_Atlas_02.png` (1254×1254) extracted to
`Resources/Art/TimberRoad/Terrain/`: SunlitMeadow, WildflowerMeadow, GoldenDirtRoad,
RockyRoadside. Wired into the painted ground bake. Evidence:
`docs/qa/evidence/timber-road-world/terrain/`.

## Still needed (next batch)

1. **Additional meadow / road variants** — alternate sunlit or damp meadow tiles for less long-range periodicity (optional now that Atlas 02 is in).
2. **Additional olive / cypress variants** — 2–3 alternate silhouettes for less repetition.
3. **Flowering bush** — pink/purple Mediterranean blooms, transparent PNG.
4. **Wildflower patch** — low ground flowers, transparent PNG.
5. **Mill apron / packed-earth plate** — ground under mill without repeating the mill machinery.
6. **Waterfall foam sheet** — soft white foam strips, transparent PNG.
7. **Extra cliff / bank pieces** — shorter outcrops for river edges.
8. **Contact-shadow disc** — soft elliptical shadow, transparent grayscale PNG (optional; procedural discs are in code).

Preferred delivery: PNG with straight alpha, gamma, no baked UI chrome, matching
`work/TimberRoad/Reference/Valley.png` saturation. Place under
`client/Assets/ThronesOfMyth/Resources/Art/TimberRoad/Sprites/` with clear names.
