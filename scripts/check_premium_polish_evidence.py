"""Bind actual Unity polish regressions to current inputs.

This verifies the recorded DTO, geometry and sampling review and the
consistency of a real march-cargo capture. It does not certify general
native input, visual quality, frame rates or the rest of the game.
Run PremiumPolishReview.Validate in Unity to replace stale evidence.
"""
import hashlib
import json
import subprocess
import sys
from datetime import datetime
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
EVIDENCE = "docs/qa/evidence/premium-polish-20261206"
SCRIPTS = "client/Assets/ThronesOfMyth/Scripts/"
EDITOR = "client/Assets/ThronesOfMyth/Editor/"
REQUIRED_SOURCES = {
    SCRIPTS + name for name in (
        "CityDiorama.cs", "MythHudIcons.cs", "PrototypeClient.ReferenceHud.cs",
        "WorldArtFactory.Environment.cs", "WorldArtFactory.cs", "WorldModels.cs",
        "WorldView.Environment.cs", "VisualPerformanceRecorder.cs",
        "CaptainPresentation.cs", "PrototypeClient.Interface.cs",
        "PrototypeClient.CityExperience.cs",
        "PrototypeClient.ReferenceMarch.cs",
        "FormMarchCapture.cs",
    )
} | {
    EDITOR + "MythArtImporter.cs", EDITOR + "PremiumPolishReview.cs",
    EDITOR + "MythPbrVariantAssets.cs",
    "client/Assets/ThronesOfMyth/Resources/Art/WorldPbrVariants.mat",
    "client/Assets/ThronesOfMyth/Resources/Art/WorldNormalVariants.mat",
    "scripts/generate_premium_polish_fixture.mjs", "server/world.mjs",
    EVIDENCE + "/home-formation-fixture.json",
}
REQUIRED_CHECKS = {
    "dto-wire-field-set",
    "dto-no-recursive-serialization-warning",
    "dto-roundtrip-all-fields",
    "dto-conversion-and-copy-isolation",
    "scenery-triangle-material-transform-conservation",
    "scenery-bounds-render-state-and-colliders",
    "scenery-local-cells-and-idempotence",
    "scenery-unsafe-fallbacks",
    "world-map-texture-sampling",
    "interface-texture-sampling-preserved",
    "world-pbr-shader-variants-preserved",
    "city-and-captain-preview-isolation",
}


def require(condition, message):
    if not condition:
        raise ValueError(message)


def source_hash(path):
    text = path.read_text(encoding="utf-8-sig").replace("\r\n", "\n")
    return hashlib.sha256(text.encode("utf-8")).hexdigest()


def validate_native_march(proof):
    """Reject passive income, old deliveries and troop loss as capture proof."""
    require(isinstance(proof, dict), "Missing native march proof object")
    for key in ("formation", "afterDelivery"):
        require(proof.get(key) is True, key + " must be true")
    require(type(proof.get("activeMarches")) is int and proof["activeMarches"] == 0,
            "Native march capture must end with zero active marches")
    cargo = proof.get("cargoAtRecall")
    require(type(cargo) is int and cargo > 0,
            "cargoAtRecall must be a positive integer; passive income is not delivery proof")
    delivered = proof.get("deliveredAmount")
    require(type(delivered) is int and delivered >= cargo,
            "deliveredAmount must be an integer covering the positive recalled cargo")
    for key in ("armyId", "reportID"):
        value = proof.get(key)
        require(isinstance(value, str) and bool(value) and value == value.strip(),
                key + " must be a nonempty canonical string")
    baseline = proof.get("baselineReportIDs")
    require(isinstance(baseline, list), "Missing baseline report IDs")
    require(all(isinstance(value, str) and bool(value) and value == value.strip()
                for value in baseline), "Baseline report IDs must be nonempty canonical strings")
    require(len(baseline) == len(set(baseline)), "Duplicate baseline report IDs")
    require(proof["reportID"] not in baseline, "Delivery report was already present before departure")
    selected, before, after = (proof.get(key) for key in
                               ("selectedTroops", "reservesBefore", "reservesAfter"))
    require(type(selected) is int and selected > 0, "selectedTroops must be a positive integer")
    require(type(before) is int and before >= selected,
            "reservesBefore must cover the selected troops")
    require(type(after) is int and after == before,
            "The complete reserve troop total was not restored")


def validate(root=ROOT):
    report = json.loads((root / EVIDENCE / "unity-review.json").read_text(encoding="utf-8-sig"))
    require(report.get("success") is True, "Unity polish review did not succeed")
    require(report.get("unityVersion") == "6000.3.0f1", "Unexpected Unity version")
    # A recorded run date is required; a date alone does not establish freshness.
    datetime.fromisoformat(report["utc"].replace("Z", "+00:00"))
    require(bool(report.get("testedScope")) and bool(report.get("limitations")),
            "Review must state its scope and limits")
    require(report.get("dtoFieldCount") == 50, "Finite formation wire field count changed")
    before, after = report.get("meshTrianglesBefore"), report.get("meshTrianglesAfter")
    require(type(before) is int and before > 0 and before == after,
            "Scenery triangle conservation was not recorded")
    for key in ("combinedRenderers", "unsafeOriginalsRetained"):
        require(type(report.get(key)) is int and report[key] > 0, key + " was not exercised")

    sources = report.get("sources")
    require(isinstance(sources, list), "Missing source bindings")
    paths = []
    for row in sources:
        relative = row["path"]
        require(isinstance(relative, str) and "\\" not in relative,
                "Source paths must use repository-relative slashes")
        target = (root / relative).resolve()
        require(not Path(relative).is_absolute() and target.is_relative_to(root.resolve()),
                "Source binding escapes the repository")
        paths.append(relative)
        require(row["sha256"] == source_hash(target),
                relative + ": stale review; rerun actual PremiumPolishReview.Validate")
    require(len(paths) == len(set(paths)), "Duplicate source bindings")
    require(REQUIRED_SOURCES <= set(paths),
            "Missing source bindings: " + ", ".join(sorted(REQUIRED_SOURCES - set(paths))))

    checks = report.get("checks")
    require(isinstance(checks, list), "Missing Unity assertions")
    names = []
    for check in checks:
        names.append(check["name"])
        require(check.get("passed") is True, "Failed Unity assertion: " + str(check["name"]))
    require(len(names) == len(set(names)), "Duplicate assertion names")
    require(REQUIRED_CHECKS <= set(names),
            "Missing Unity assertions: " + ", ".join(sorted(REQUIRED_CHECKS - set(names))))
    native = json.loads((root / EVIDENCE / "native-march-capture.json").read_text(encoding="utf-8-sig"))
    validate_native_march(native)
    return len(checks), len(sources)


def main():
    try:
        checks, sources = validate()
        # Regenerate in memory from the real server API; --verify never writes a
        # save, binds a server port or rewrites the versioned fixture/report.
        fixture = subprocess.run(
            ["node", "scripts/generate_premium_polish_fixture.mjs", "--verify"],
            cwd=ROOT, capture_output=True, text=True, timeout=30, check=False,
        )
        require(fixture.returncode == 0,
                "Live formation fixture verification failed: " + (fixture.stderr or fixture.stdout).strip())
    except (OSError, KeyError, TypeError, ValueError, subprocess.SubprocessError) as error:
        print("FAIL premium polish evidence: " + str(error), file=sys.stderr)
        return 1
    print(f"PASS {checks} source-bound Unity polish assertions across {sources} inputs; "
          "positive cargo delivery and reserve-return capture recorded; "
          "broader native input, visual scores and frame-time measurements remain separate")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
