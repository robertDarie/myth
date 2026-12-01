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
- Tip: `origin/art/overnight-kingdom` (sparse accent props checkpoint; use branch HEAD)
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
| Food clearing / food node rear | WheatSheafStack |
| Road shoulder / settlement edge | TimberFencePost |
| Settlement/trade rim + finding edge | ClayAmphoraStack |

## Still off by default

- `UseMeshyLimestoneRocks=false` (dense BorderRock field)
- `UseMeshyForsakenShelter=false` (moving patrols keep troops)

## Sparse accent props (live on populated maps)

| Prop | Placement | Find on map (xz) |
|------|-----------|------------------|
| WheatSheafStack | Food clearing rims + food-node rear dressing | **(21.5, 21.2)** |
| TimberFencePost | Road shoulders / settlement edges | **(18.4, 16.8)** |
| ClayAmphoraStack | Settlement/trade clearing rims + finding edge jars | **(63.6, 63.2)** |

Keep sparse (fixed coords + site rim offsets). Colliders stripped; centers of routes and selection pads stay clear. Evidence: `docs/qa/evidence/meshy-accent-props/`.

## Codex merge notes

1. Fast-forward merge `art/overnight-kingdom` into the art half of main when ready; do not rewrite Meshy flags without checking denser tris cost.
2. UI work stays on `ui/overnight-rok`; art does not touch HUD.
3. LFS: candidate FBX + PBR textures are Git LFS objects.
4. After merge, smoke: stronghold, open/sealed gates, stationary camp beside beacon, resource nodes, cavern/ruin findings, northern pine band.

## Files of record

- `docs/qa/overnight-art/MESHY_LEDGER.md`
- `docs/qa/overnight-art/HANDOFF.md` (this file)
- Wiring: `WorldArtFactory*.cs`, `WorldView.Environment.cs`
