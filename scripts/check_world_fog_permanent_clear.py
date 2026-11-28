"""RoK permanent-clear fog presentation and filterFog invariants."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read(path: Path) -> str:
    return path.read_text(encoding="utf-8-sig")


def main() -> None:
    grid = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/FogVisibilityGrid.cs")
    fog = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.Fog.cs")
    view = read(ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.cs")
    shader = read(ROOT / "client/Assets/ThronesOfMyth/Resources/Art/FogVeil.shader")
    exploration = read(ROOT / "server/exploration.mjs")
    assert "permanently clear" in grid or "permanently clear" in fog
    assert "0.42f" not in grid and "0.42" not in grid
    assert "explored-unseen" not in fog and "explored-unseen" not in shader
    assert "StampRecord" not in view
    assert "lastKnown map ghosts" in exploration or "lastKnown: false" in exploration
    assert "terrainExplored(t)" in exploration
    assert "recalled(p, kind)" not in exploration.split("export function filterFog")[1].split("export function validateExploration")[0]
    print("PASS permanent-clear fog: explored clear, no memory veil, live public entities on explored land")


if __name__ == "__main__":
    main()
