"""The Erebos V5 candidate stays behind both review flags and leaves the V4 control in place."""
import pathlib
import subprocess
import sys

ROOT = pathlib.Path(__file__).resolve().parents[1]
REVIEW = ROOT / "client/Assets/ThronesOfMyth/Erebos/ErebosReview.cs"
BUILD = ROOT / "client/Assets/ThronesOfMyth/Editor/ErebosReviewBuild.cs"
WORLD = ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.cs"
CLIENT = ROOT / "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.cs"
V4 = ROOT / "docs/qa/evidence/erebos-v4/player"
V5 = ROOT / "docs/qa/evidence/erebos-v5"


def run_action_tests():
    project = ROOT / "scripts/ErebosV5ActionTests/ErebosV5ActionTests.csproj"
    if shutil_which("dotnet"):
        return subprocess.run(["dotnet", "run", "--project", str(project), "-c", "Release"], cwd=ROOT).returncode
    csc = pathlib.Path(r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe")
    if not csc.is_file():
        print("no C# compiler for the action tests", file=sys.stderr)
        return 1
    out = ROOT / "work/Erebos-V5-QA/action-tests"
    out.mkdir(parents=True, exist_ok=True)
    exe = out / "ErebosV5ActionTests.exe"
    compiled = subprocess.run([
        str(csc), "/nologo", "/target:exe", "/out:" + str(exe),
        str(ROOT / "scripts/ErebosV5ActionTests/Program.cs"),
        str(ROOT / "client/Assets/ThronesOfMyth/Erebos/ErebosActions.cs"),
    ])
    if compiled.returncode != 0:
        return compiled.returncode
    return subprocess.run([str(exe)]).returncode


def shutil_which(name):
    import shutil
    return shutil.which(name)


def main():
    review = REVIEW.read_text(encoding="utf-8")
    build = BUILD.read_text(encoding="utf-8")
    world = WORLD.read_text(encoding="utf-8")
    client = CLIENT.read_text(encoding="utf-8")
    assert 'Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-erebos-review")' in review
    assert 'Enabled && Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-erebos-v5")' in review
    assert "if (Candidate) { ClickCandidate(x, y); return; }" in review
    assert "Coordinates were not sent to a kingdom." in review
    assert "serverUrl" not in review
    assert "dist" in build and "Erebos-V5-Review" in build
    assert "Erebos-Review" in build
    assert "if (ErebosReview.Enabled)" in world
    assert "if (ErebosReview.Enabled)" in client
    assert (V4 / "erebos-live-60s.mp4").is_file()
    stills = [
        "REVIEW.md",
        "grove-hud-1440x888.png",
        "combat-hud-1440x888.png",
        "full-hud-1440x888.png",
        "pose-00.png",
        "pose-07.png",
    ]
    missing = [name for name in stills if not (V5 / name).is_file()]
    assert not missing, missing
    assert run_action_tests() == 0, "action tests failed"
    print("erebos v5 candidate stays opt-in and offline")


if __name__ == "__main__":
    sys.exit(main() or 0)
