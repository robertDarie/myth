#!/usr/bin/env python3
"""Verify overnight Meshy in-engine gallery captures are present (34 wave kits)."""
from __future__ import annotations

import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
GALLERY = ROOT / "docs" / "qa" / "evidence" / "overnight-meshy-gallery"
EXPECTED = 34


def main() -> int:
    report = GALLERY / "gallery-report.json"
    index = GALLERY / "index.html"
    if not report.is_file():
        print(f"FAIL missing {report}")
        return 1
    if not index.is_file():
        print(f"FAIL missing {index}")
        return 1
    data = json.loads(report.read_text(encoding="utf-8"))
    kits = data.get("kits") or []
    pngs = sorted(GALLERY.glob("wave*_*.png"))
    if len(pngs) != EXPECTED:
        print(f"FAIL expected {EXPECTED} PNGs, found {len(pngs)}")
        return 1
    if len(kits) != EXPECTED:
        print(f"FAIL report kits={len(kits)} expected {EXPECTED}")
        return 1
    missing = [k["stem"] for k in kits if not k.get("loaded") or not (GALLERY / k["screenshot"]).is_file()]
    if missing:
        print("FAIL missing shots: " + ", ".join(missing))
        return 1
    if not data.get("success"):
        print("FAIL gallery-report success=false")
        return 1
    print(f"PASS overnight Meshy gallery {EXPECTED} kits at {GALLERY.as_posix()}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
