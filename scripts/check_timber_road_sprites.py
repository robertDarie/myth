#!/usr/bin/env python3
"""Validate Timber Road illustrated sprite PNGs and Unity wiring (presentation-only)."""
from __future__ import annotations

import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SPRITES = ROOT / "client/Assets/ThronesOfMyth/Resources/Art/TimberRoad/Sprites"
SCRIPT = ROOT / "client/Assets/ThronesOfMyth/Scripts/TimberRoadSprites.cs"
NAMES = (
    "GreekCitadel",
    "TimberMill",
    "StoneBridge",
    "OliveCypress",
    "LimestoneCliff",
    "MediterraneanForest",
)


def fail(msg: str) -> None:
    print(f"FAIL: {msg}", file=sys.stderr)
    raise SystemExit(1)


def main() -> None:
    try:
        from PIL import Image
    except ImportError:
        fail("Pillow required")

    if not SCRIPT.is_file():
        fail(f"missing {SCRIPT}")
    text = SCRIPT.read_text(encoding="utf-8")
    for name in NAMES:
        if f'"{name}"' not in text and f" = \"{name}\"" not in text:
            # constants are public const string Name = "Name";
            if name not in text:
                fail(f"TimberRoadSprites.cs missing {name}")
        png = SPRITES / f"{name}.png"
        meta = Path(str(png) + ".meta")
        if not png.is_file():
            fail(f"missing sprite {png}")
        if not meta.is_file():
            fail(f"missing meta {meta}")
        meta_text = meta.read_text(encoding="utf-8")
        if "alphaIsTransparency: 1" not in meta_text:
            fail(f"{name} meta missing alphaIsTransparency")
        if "enableMipMap: 1" not in meta_text:
            fail(f"{name} meta missing mipmaps")
        if "filterMode: 1" not in meta_text:
            fail(f"{name} meta expected bilinear filterMode 1")
        im = Image.open(png)
        if im.mode != "RGBA":
            fail(f"{name} expected RGBA got {im.mode}")
        w, h = im.size
        # Native extracts from the 1536×1024 atlas are ~2× the prior 819×545 plates.
        if w < 400 or h < 350:
            fail(f"{name} below native-resolution floor {w}x{h}")
        if "maxTextureSize: 2048" not in meta_text:
            fail(f"{name} meta must allow 2048 so Unity does not downscale")
        alpha = im.split()[-1]
        bbox = alpha.getbbox()
        if bbox is None:
            fail(f"{name} fully transparent")
        # Non-empty interior and some transparent padding
        pad_l, pad_t = bbox[0], bbox[1]
        pad_r, pad_b = w - bbox[2], h - bbox[3]
        if min(pad_l, pad_t, pad_r, pad_b) < 2:
            fail(f"{name} insufficient transparent padding bbox={bbox} size={w}x{h}")
        opaque = 0
        for y in range(0, h, 2):
            for x in range(0, w, 2):
                if alpha.getpixel((x, y)) > 200:
                    opaque += 1
        if opaque < 200:
            fail(f"{name} too little opaque content ({opaque})")

    atlas = SPRITES / "AtlasSource.png"
    if not atlas.is_file():
        fail("missing preserved AtlasSource.png")
    atlas_im = Image.open(atlas)
    if atlas_im.size != (1536, 1024) or atlas_im.mode != "RGBA":
        fail(f"AtlasSource must be 1536x1024 RGBA, got {atlas_im.size} {atlas_im.mode}")
    atlas_meta = Path(str(atlas) + ".meta").read_text(encoding="utf-8")
    if "maxTextureSize: 2048" not in atlas_meta:
        fail("AtlasSource meta must allow 2048")

    factory = (ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldArtFactory.cs").read_text(encoding="utf-8")
    craft = (ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldArtFactory.Craft.cs").read_text(encoding="utf-8")
    env = (ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.Environment.cs").read_text(encoding="utf-8")
    if "TimberRoadSprites.GreekCitadel" not in factory:
        fail("City() not wired to GreekCitadel sprite")
    if "TimberRoadSprites.TimberMill" not in craft:
        fail("TimberRoadWoodYard not wired to TimberMill sprite")
    if "TimberRoadSprites.DressScenery" not in env:
        fail("Environment not calling DressScenery")

    report = {
        "ok": True,
        "sprites": NAMES,
        "atlasBytes": atlas.stat().st_size,
    }
    print(json.dumps(report, indent=2))
    print("check_timber_road_sprites: PASS")


if __name__ == "__main__":
    main()
