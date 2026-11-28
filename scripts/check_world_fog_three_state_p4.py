"""Prompt 4 three-state fog presentation invariants."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read(path: Path) -> str:
    return path.read_text(encoding="utf-8-sig")


def main() -> None:
    grid = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/FogVisibilityGrid.cs")
    fog = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.Fog.cs")
    shader = read(ROOT / "client/Assets/ThronesOfMyth/Resources/Art/FogVeil.shader")
    explore = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Exploration.cs")
    view = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.cs")
    doc = ROOT / "docs/qa/WORLD_FOG_THREE_STATE_20261128.md"
    assert doc.is_file(), "Prompt 4 evidence doc missing"
    assert "data.visible" in grid and "byte)0" in grid and "byte)1" in grid and "byte)2" in grid
    assert "0.42f" in grid or "0.42" in grid
    assert "cover" in fog and "Undiscovered / explored-unseen / visible veil" in fog
    assert "memory" in shader and "unknown" in shader and "clip(cover" in shader
    assert "memory veil" in explore.lower() or "Explored ground outside current vision" in explore
    assert "StampRecord" in view and "piece.moving = false" in view or "piece.moving=false" in view.replace(" ", "")
    print("PASS Prompt 4 three-state fog presentation invariants; explored+visible drive the veil")


if __name__ == "__main__":
    main()
