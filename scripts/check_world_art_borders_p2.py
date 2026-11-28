"""Prompt 2 world-art borders/pits/passes presentation invariants (no Meshy, Limestone off)."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read(path: Path) -> str:
    return path.read_text(encoding="utf-8-sig")


def main() -> None:
    factory = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldArtFactory.cs")
    showcase = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldArtFactory.Showcase.cs")
    view = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.cs")
    territory = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.Territory.cs")
    relief = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.Relief.cs")
    ledger = read(ROOT / "docs/qa/evidence/world-art-pass-20261128/MESHY_LEDGER.md")
    doc = ROOT / "docs/qa/WORLD_ART_BORDERS_PASSES_20261128.md"
    assert doc.is_file(), "Prompt 2 evidence doc missing"
    assert "UseMeshyLimestoneRocks = false" in factory
    assert 'gate-sealed' in view and "gateVariant" in view
    assert 'variant.Contains("sealed")' in factory and "PassWallEnd" in showcase and "PassSeal" in showcase
    assert "PassWallEnd" in territory and "PassSeal" in territory and "TerrainHeight(point)" in territory
    assert "pocket" in relief and "Extra rim stones" in relief
    assert "| 2 |" in ledger and "0 |" in ledger.split("| 2 |", 1)[1].splitlines()[0]
    assert "UseMeshyLimestoneRocks=false" in ledger or "Limestone stays off" in ledger
    print("PASS Prompt 2 borders/pits/passes presentation invariants; Limestone Meshy remains off; Meshy spend 0")


if __name__ == "__main__":
    main()
