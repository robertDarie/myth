#!/usr/bin/env python3
"""Validate Timber Road Atlas 02 hand-painted terrain tiles and wiring."""
from __future__ import annotations

import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
TERRAIN = ROOT / "client/Assets/ThronesOfMyth/Resources/Art/TimberRoad/Terrain"
PRESENTATION = ROOT / "client/Assets/ThronesOfMyth/Scripts/TimberRoadPresentation.cs"
ENVIRONMENT = ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.Environment.cs"
NAMES = ("SunlitMeadow", "WildflowerMeadow", "GoldenDirtRoad", "RockyRoadside")


def fail(msg: str) -> None:
    print(f"FAIL: {msg}", file=sys.stderr)
    raise SystemExit(1)


def main() -> None:
    try:
        from PIL import Image
    except ImportError:
        fail("Pillow required")

    for name in NAMES:
        png = TERRAIN / f"{name}.png"
        meta = Path(str(png) + ".meta")
        if not png.is_file():
            fail(f"missing {png}")
        if not meta.is_file():
            fail(f"missing {meta}")
        text = meta.read_text(encoding="utf-8")
        if "enableMipMap: 1" not in text:
            fail(f"{name} needs mipmaps")
        if "filterMode: 1" not in text:
            fail(f"{name} needs bilinear")
        # Unity wrapU 0 = Repeat
        if "wrapU: 0" not in text:
            fail(f"{name} needs Repeat wrap for tiling")
        if "maxTextureSize: 1024" not in text and "maxTextureSize: 2048" not in text:
            fail(f"{name} maxTextureSize too low")
        im = Image.open(png)
        if im.mode not in ("RGB", "RGBA"):
            fail(f"{name} unexpected mode {im.mode}")
        if im.size[0] < 400 or im.size[1] < 400:
            fail(f"{name} unexpectedly small {im.size}")

    atlas = TERRAIN / "AtlasSource02.png"
    if not atlas.is_file():
        fail("missing AtlasSource02.png")
    a = Image.open(atlas)
    if a.size != (1254, 1254):
        fail(f"AtlasSource02 must be 1254x1254, got {a.size}")

    # Preserve Phase 2 sprites
    sprites = ROOT / "client/Assets/ThronesOfMyth/Resources/Art/TimberRoad/Sprites"
    for name in ("GreekCitadel", "TimberMill", "StoneBridge", "OliveCypress", "LimestoneCliff", "MediterraneanForest"):
        if not (sprites / f"{name}.png").is_file():
            fail(f"sprite missing {name}")

    pres = PRESENTATION.read_text(encoding="utf-8")
    env = ENVIRONMENT.read_text(encoding="utf-8")
    for token in ("SunlitMeadowMap", "WildflowerMeadowMap", "GoldenDirtRoadMap", "RockyRoadsideMap"):
        if token not in pres:
            fail(f"TimberRoadPresentation missing {token}")
    if "WildflowerMeadowMap" not in env or "RockyRoadsideMap" not in env:
        fail("WorldView.Environment not sampling wildflower/roadside")
    if "SunlitMeadowMap" not in env or "GoldenDirtRoadMap" not in env:
        fail("WorldView.Environment not sampling sunlit/golden road")

    print(json.dumps({"ok": True, "textures": NAMES, "atlas": list(a.size)}, indent=2))
    print("check_timber_road_terrain: PASS")


if __name__ == "__main__":
    main()
