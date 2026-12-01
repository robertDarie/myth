# Overnight Meshy ledger — art/overnight-kingdom

## Budget

| Field | Value |
|-------|-------|
| Authorized ceiling | **520** |
| Live balance at open | **520** |
| Target spend | **495–510** |
| Spent so far | **510** |
| Balance now | **10** |
| Wave 1 landmarks | **120** (8 models) |
| Wave 2 terrain | **135** (9 models) |
| Wave 3 remaining | **255** (17 models) |

## Live flags (defaults)

| Candidate | Flag | Notes |
|-----------|------|-------|
| UseMeshyMapLandmarks | true | Stronghold/pass/flag/camp/findings |
| UseMeshyForsakenShelter | false | Patrols stay troops |
| UseMeshyLimestoneRocks | false | Dense field still off |
| UseMeshyResourceNodes | true | Food/wood/stone/gold clearings |
| UseMeshyTwistingOak | true | Reuse |

## Wave 1 spend

| Candidate | Credits | Spawn |
|-----------|---------|-------|
| GodbreakerStronghold | 15 | `kind=stronghold` |
| PassGateway | 15 | `site` gate-* |
| PassSeal | 15 | sealed gate + corridor plug |
| PassWallStraight | 15 | open corridor spans |
| PassWallCorner | 15 | province border ends |
| PassWallEnd | 15 | corridor mouths |
| ForsakenCampStation | 15 | `forsaken-tier-N-station` |
| AllianceSignal | 15 | non-fort flags |

## Wave 2 spend

| Candidate | Credits | Spawn |
|-----------|---------|-------|
| ProvinceCliffFace | 15 | ProvinceRidge mountain borders |
| PitStoneLedge | 15 | deep pit rims (`PitLedge`) |
| RidgeEndRock | 15 | pass mouths (`RidgeRock`) |
| BrushOliveCluster | 15 | sparse meadow (`OliveBrush`) |
| DistinctScreeBoulder | 15 | sparse field (`ScreeBoulder`) |
| CypressGrove | 15 | sparse woodland |
| PassMouthScree | 15 | pass mouths (`PassScree`) |
| DryGrassTuft | 15 | meadow punctuations (`DryGrass`) |
| PitFloorSlab | 15 | deep pit floors (`PitFloor`) |

## Wave 3 spend

| Candidate | Credits | Spawn |
|-----------|---------|-------|
| FoodResourceNode | 15 | gather `food` |
| WoodResourceNode | 15 | gather `wood` |
| StoneResourceNode | 15 | gather `stone` |
| GoldResourceNode | 15 | gather `gold` |
| NorthernPineCluster | 15 | `PineTree` northern woodland |
| RuinColumnPair | 15 | finding `ruin-*` |
| CavernMouth | 15 | finding `cavern-*` |
| SettlementHut | 15 | finding `settlement-*` |
| HeatherBrushCluster | 15 | northern meadow (`HeatherBrush`) |
| FlatStonePlateau | 15 | northern ridges (`StonePlateau`) |
| WatchfireBeacon | 15 | flag fallback after AllianceSignal |
| BrokenArchFragment | 15 | ruin finding fallback |
| CoastalRockStack | 15 | eastern shore (`CoastalRock`) |
| WheatSheafStack | 15 | packed accent (food dressing available) |
| TimberFencePost | 15 | packed accent (border prop) |
| ClayAmphoraStack | 15 | packed accent (trade prop) |
| MarbleBoulderField | 15 | sparse rock (`MarbleBoulder`) |

## Inspect

- Stronghold / gates / sealed corridor midpoints / alliance flags / watchfire fallback
- Stationary Forsaken (PAUSING/IDLE/ENGAGED) vs roaming troops
- Province cliffs; pit pockets; pass mouths; northern pine / heather / plateaus
- Resource clearings (food/wood/stone/gold); cavern / ruin / settlement findings
- Eastern coastal rock stacks

## In-engine gallery (playtest shots)

All 34 overnight kits captured through `WorldArtFactory.ImportedPbrCandidate` (live map materials + fit):

- Folder: `docs/qa/evidence/overnight-meshy-gallery/`
- Browse: `docs/qa/evidence/overnight-meshy-gallery/index.html`
- Re-run: Unity `-executeMethod ThronesOfMyth.Editor.OvernightMeshyGalleryReview.Capture` (omit `-nographics`)
- Gate: `python -X utf8 scripts/check_overnight_meshy_gallery.py`
- Polish: PBR gloss/bump tuned for kingdom sun (not Meshy IBL); gallery uses ambient + fill lights
