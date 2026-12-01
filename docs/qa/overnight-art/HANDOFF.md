FINAL HANDOFF

Cursor owns Meshy + world models on `art/overnight-kingdom`.
Codex owns HUD/UI on `ui/overnight-rok` and sole `origin/main` writes.

## Spend

| Field | Value |
|-------|-------|
| Ceiling | 520 |
| Spent | **510** |
| Remaining | **10** |
| Target band | 495–510 ✔ |

## Branch / commits (art)

- Branch: `art/overnight-kingdom`
- Tip: `58545f149de8e8942a5c9c300854a4d854a9070e` (`origin/art/overnight-kingdom`)
- Content payload commit: `b04b11ef1690bba749dcac9bfb759c28b9212403`
- Wave 1: landmarks (stronghold/pass/walls/camp/flag)
- Wave 2: sparse terrain (cliffs/pits/rocks/veg)
- Wave 3: resources, findings, pine/heather/plateau, coastal + accent kits

## Default-on Meshy paths

| Live path | Candidate |
|-----------|-----------|
| `kind=stronghold` | GodbreakerStronghold → FrontierFort |
| flag / alliance | AllianceSignal → WatchfireBeacon → SupplyBeacon |
| `site` gate-* | PassGateway (+ PassSeal when sealed) |
| corridor walls | PassWallStraight / Corner / End |
| forsaken station | ForsakenCampStation (`patrolState` station) |
| forsaken patrol | procedural troops (`UseMeshyForsakenShelter=false`) |
| gather food/wood/stone/gold | Food/Wood/Stone/GoldResourceNode |
| finding cavern/ruin/settlement | CavernMouth / RuinColumnPair→BrokenArch / SettlementHut |
| PineTree | NorthernPineCluster |
| OliveBrush / DryGrass / HeatherBrush | BrushOlive / DryGrassTuft / HeatherBrushCluster |
| CypressGrove | CypressGrove |
| StonePlateau / CoastalRock / MarbleBoulder | FlatStonePlateau / CoastalRockStack / MarbleBoulderField |
| PitLedge / RidgeRock / Scree / PassScree / PitFloor | PitStoneLedge / RidgeEndRock / DistinctScree / PassMouthScree / PitFloorSlab |
| ProvinceRidge cliffs | ProvinceCliffFace |

## Still off by default

- `UseMeshyLimestoneRocks=false` (dense BorderRock field)
- `UseMeshyForsakenShelter=false` (moving patrols keep troops)

## Packed accents without dense spawn

WheatSheafStack, TimberFencePost, ClayAmphoraStack — installed under `Resources/Art/Candidates/` for Showcase / later dressing; not mass-spawned.

## Codex merge notes

1. Fast-forward merge `art/overnight-kingdom` into the art half of main when ready; do not rewrite Meshy flags without checking denser tris cost.
2. UI work stays on `ui/overnight-rok`; art does not touch HUD.
3. LFS: candidate FBX + PBR textures are Git LFS objects.
4. After merge, smoke: stronghold, open/sealed gates, stationary camp beside beacon, resource nodes, cavern/ruin findings, northern pine band.

## Files of record

- `docs/qa/overnight-art/MESHY_LEDGER.md`
- `docs/qa/overnight-art/HANDOFF.md` (this file)
- Wiring: `WorldArtFactory*.cs`, `WorldView.Environment.cs`
