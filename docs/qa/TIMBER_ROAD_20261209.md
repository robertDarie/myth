# Timber Road painted-world review — 2026-12-09 (Phase 2)

Presentation-only opt-in. Default client omits `--thrones-timber-road-world` and keeps the current renderer. No Meshy credits spent. Gameplay, pathfinding, Ground at y=0, selection IDs, Form March/Recall and server authority are unchanged.

## Launch

- Painted: `docs/qa/evidence/timber-road-world/Play Thrones of Myth - Timber Road Painted World.cmd`
- Original compare: `docs/qa/evidence/timber-road-world/Play Thrones of Myth - Original Renderer Compare.cmd`
- Dual-march playtest (seeded save): `--thrones-timber-road-world --thrones-timber-road-playtest` with `work/TimberRoad-QA/saves/phase2-dual.json`
- Package: `dist/TimberRoadWorld-Review/Game/ThronesOfMyth.exe`
- Windows player stub SHA256: `E1883B7568BA0B88B9461CAC9232286C01508A5F5610C97522A0A7DF68AE1380` (engine bootstrap; content lives in `ThronesOfMyth_Data`)
- `resources.assets.resS` size/stamp: 812238976 bytes @ 2026-12-10 11:49
- Alpha cutout asset ask: `docs/qa/TIMBER_ROAD_ASSET_REQUEST_PHASE2.md`

## Phase 2 delivered

- Owned painted albedo atlases under `client/Assets/ThronesOfMyth/Resources/Art/TimberRoad/` (meadow, road, limestone, ivory stone, terracotta roof, shallow water) baked into the realm atlas and materials when the flag is on.
- Bug fixes: cargo stacks track `carryCapacity` fill; orthographic occlusion fade with cached scenery renderers and real Fade materials; hoist load hangs below the boom; depleted sites hide suspended load only.
- Decorative river ribbon, contact shadows, irregular road shoulders, dual-march native playtest harness.
- Continuous native capture ≈70s at 5fps under `work/TimberRoad-QA/evidence/phase2/continuous-70s/` (gitignored QA folder).
- Illustrated 2.5D sprite batch (citadel, mill, bridge, olive/cypress, limestone cliff, Mediterranean forest) extracted from the owned atlas into `Resources/Art/TimberRoad/Sprites/`, wired through `TimberRoadSprites.cs` under the same opt-in flag. Extraction contact sheets: `docs/qa/evidence/timber-road-world/atlas/`.
- Phase 2.1 recovered the native **1536×1024 RGBA** atlas from `work/TimberRoad/SourceArt/TimberRoad_Atlas_01.png` (same pixels as `Sunlit Mediterranean sprite atlas.png`). Replaced the prior 819×545 plates without upscaling; Unity GUIDs and world-space placement unchanged. Side-by-side compares: `docs/qa/evidence/timber-road-world/atlas/resolution-compare/`.
- Phase 3 integrates Atlas 02 hand-painted terrain (`work/TimberRoad/SourceArt/TimberRoad_Atlas_02.png`, 1254×1254): SunlitMeadow + WildflowerMeadow patches, GoldenDirtRoad + RockyRoadside shoulders into the realm ground bake. Offline terrain evidence: `docs/qa/evidence/timber-road-world/terrain/`.

## Visual acceptance — NOT COMPLETE

Native captures were inspected against `work/TimberRoad/Reference/Valley.png`. Largest remaining gaps:

1. Meadow/road still read as soft tiled albedos, not Valley-level illustrated brushwork at gameplay zoom.
2. First illustrated cutout batch is integrated; denser olive/forest packs, mill-yard ground plates, and waterfall/citadel facade variants remain open (`docs/qa/TIMBER_ROAD_ASSET_REQUEST_PHASE2.md`).
3. Cliffs and river banks still need more illustrated density to match Valley reference.
4. Fog/tile silhouette and sparse scenery near spawn still flatten the valley read.
5. Interactive painted-mode visual review of army occlusion behind sprites is **pending** (deferred while desktop stays with the operator).

Do **not** treat compile success or dual-march PASS as visual completion.

## Playability evidence

- `TIMBER_ROAD_PLAYTEST_PASS` achieved with two simultaneous marches, redirect, gather/cargo and recall on seeded dual-commander save.
- Free movement off roads preserved (second march used open-field `move` around the city).
- Forsaken combat coverage depends on reachable camps; not always present in a fresh seed.

## Classification

Client presentation / lighting / materials / decorative motion. Research-policy non-gameplay exemption. Mana remains ordinary; Aether remains premium.
