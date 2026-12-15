"""The Erebos V5.1 candidate needs the review flags and the extra switch."""
import pathlib
import subprocess
import sys

ROOT = pathlib.Path(__file__).resolve().parents[1]
REVIEW = ROOT / "client/Assets/ThronesOfMyth/Erebos/ErebosReview.cs"
BUILD = ROOT / "client/Assets/ThronesOfMyth/Editor/ErebosReviewBuild.cs"
EVIDENCE = ROOT / "docs/qa/evidence/erebos-v5-1"
V5 = ROOT / "docs/qa/evidence/erebos-v5"
V4 = ROOT / "docs/qa/evidence/erebos-v4/player"


def deck_tests():
    csc = pathlib.Path(r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe")
    if not csc.is_file():
        print("no C# compiler for the deck tests", file=sys.stderr)
        return 1
    out = ROOT / "work/Erebos-V5-1-QA/deck-tests"
    out.mkdir(parents=True, exist_ok=True)
    exe = out / "ErebosV51DeckTests.exe"
    compiled = subprocess.run([
        str(csc), "/nologo", "/target:exe", "/out:" + str(exe),
        str(ROOT / "scripts/ErebosV51DeckTests/DeckProgram.cs"),
        str(ROOT / "client/Assets/ThronesOfMyth/Erebos/ErebosDeck.cs"),
    ])
    if compiled.returncode != 0:
        return compiled.returncode
    return subprocess.run([str(exe)]).returncode


def main():
    review = REVIEW.read_text(encoding="utf-8")
    build = BUILD.read_text(encoding="utf-8")
    assert 'Candidate && Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-erebos-v5-1")' in review
    assert "if (Detail) { yield return DetailPass(); yield break; }" in review
    assert "bridge lip" in review
    assert "Erebos-V5-1-Review" in build
    assert "Erebos-V5-1-Finish" in build
    assert "Erebos-V5-Review" in build
    assert "Erebos-Review" in build
    assert (V4 / "erebos-live-60s.mp4").is_file()
    assert (V5 / "REVIEW.md").is_file()
    required = [
        "REVIEW.md",
        "bridge-18-close.png",
        "cross-out-mid.png",
        "stride-00.png",
        "stride-07.png",
        "attack-00.png",
        "attack-07.png",
        "card-cast-1440.png",
        "card-fight-1920.png",
        "gate-near.png",
        "performance.csv",
        "capture-audit.csv",
    ]
    missing = [name for name in required if not (EVIDENCE / name).is_file()]
    assert not missing, missing
    finish = EVIDENCE / "finish"
    finish_required = [
        "REVIEW.md",
        "bridge-18-close.png",
        "bridge-18-pan-a.png",
        "cross-18-out-mid.png",
        "cross-18-back-mid.png",
        "cross-3-out-mid.png",
        "cross-35-out-mid.png",
        "cross-52-out-mid.png",
        "stride-00.png",
        "stride-07.png",
        "attack-03.png",
        "card-cast-1440.png",
        "crossings.csv",
        "fight-49.csv",
        "controls.csv",
        "profile.txt",
        "ART-NEEDED.md",
        "gate-joins.png",
    ]
    missing_finish = [name for name in finish_required if not (finish / name).is_file()]
    assert not missing_finish, missing_finish
    assert deck_tests() == 0, "deck tests failed"
    print("erebos v5.1 candidate stays behind the extra flag")


if __name__ == "__main__":
    sys.exit(main() or 0)
