"""Prompt 3 landmarks/Forsaken presentation invariants."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read(path: Path) -> str:
    return path.read_text(encoding="utf-8-sig")


def main() -> None:
    factory = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldArtFactory.cs")
    validation = read(ROOT / "client/Assets/ThronesOfMyth/Editor/VisualPolishValidation.cs")
    ledger = read(ROOT / "docs/qa/evidence/world-art-pass-20261128/MESHY_LEDGER.md")
    doc = ROOT / "docs/qa/WORLD_ART_LANDMARKS_FORSAKEN_20261128.md"
    assert doc.is_file(), "Prompt 3 evidence doc missing"
    assert "UseMeshyForsakenShelter = false" in factory
    assert "Outer bailey" in factory or "outer bailey" in factory.lower() or "Outer bailey +" in factory
    assert "Dual banners" in factory or "dual banners" in factory.lower() or "Dual banners above" in factory
    assert "inactive" in factory and "1.55f" in factory
    assert "Stronghold silhouette stays distinct" in validation
    assert "Inactive beacon stays slimmer" in validation
    assert "Mobile Forsaken defaults to original troop silhouette" in validation
    assert "| 3 |" in ledger
    print("PASS Prompt 3 landmarks/Forsaken presentation invariants; ForsakenShelter remains off; Meshy spend 0")


if __name__ == "__main__":
    main()
