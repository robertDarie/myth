#!/usr/bin/env python3
"""Encore resource site extract + ResourceSiteVisual depletion contract (presentation)."""
from __future__ import annotations

import json
import math
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SITES = ROOT / "client/Assets/ThronesOfMyth/Resources/Art/TimberRoad/Sites"
MANIFEST = ROOT / "work/TimberRoad/Encore/manifest.json"
NAMES = ("Granary", "Quarry", "Mine", "Spring", "Wheat", "Limestone", "Gold", "Crystals")


def fail(msg: str) -> None:
    print(f"FAIL: {msg}", file=sys.stderr)
    raise SystemExit(1)


def visible_sections(remaining: int, capacity: int, sections: int = 4) -> int:
    remaining = max(0, remaining)
    if capacity > 0:
        return max(0, min(sections, math.ceil(min(1.0, max(0.0, remaining / float(capacity))) * sections)))
    return sections if remaining > 0 else 0


def main() -> None:
    try:
        from PIL import Image
    except ImportError:
        fail("Pillow required")
    for name in NAMES:
        png = SITES / f"{name}.png"
        meta = Path(str(png) + ".meta")
        if not png.is_file():
            fail(f"missing {png}")
        if not meta.is_file():
            fail(f"missing {meta}")
        text = meta.read_text(encoding="utf-8")
        if "alphaIsTransparency: 1" not in text:
            fail(f"{name} needs alphaIsTransparency")
        if "enableMipMap: 1" not in text:
            fail(f"{name} needs mipmaps")
        im = Image.open(png)
        if im.mode != "RGBA":
            fail(f"{name} expected RGBA")
        if min(im.size) < 200:
            fail(f"{name} too small {im.size}")

    if not MANIFEST.is_file():
        fail("Encore manifest missing (local kit)")
    tests = json.loads(MANIFEST.read_text(encoding="utf-8"))["tests"]
    for row in tests:
        got = visible_sections(row["remaining"], row["capacity"])
        exp = row["expectedVisibleSections"]
        if got != exp:
            fail(f"depletion remaining={row['remaining']} capacity={row['capacity']}: got {got} expected {exp}")

    script = ROOT / "client/Assets/ThronesOfMyth/Scripts/TimberRoadResourceSites.cs"
    if "TryPaint" not in script.read_text(encoding="utf-8"):
        fail("TimberRoadResourceSites.TryPaint missing")
    print(json.dumps({"ok": True, "sites": list(NAMES), "tests": len(tests)}))
    print("check_timber_road_encore_sites: PASS")


if __name__ == "__main__":
    main()
