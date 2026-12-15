"""The Erebos review stays opt-in, offline, and out of the authoritative map."""
import pathlib

ROOT = pathlib.Path(__file__).resolve().parents[1]
REVIEW = ROOT / "client/Assets/ThronesOfMyth/Erebos/ErebosReview.cs"
WORLD = ROOT / "client/Assets/ThronesOfMyth/Scripts/WorldView.cs"
CLIENT = ROOT / "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.cs"
EVIDENCE = ROOT / "docs/qa/evidence/erebos-v4/player"


def main():
    review = REVIEW.read_text(encoding="utf-8")
    world = WORLD.read_text(encoding="utf-8")
    client = CLIENT.read_text(encoding="utf-8")
    assert 'Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-erebos-review")' in review
    assert "Coordinates were not sent to a kingdom." in review
    assert "if (ErebosReview.Enabled)" in world and "World V2 were not built." in world
    assert "if (ErebosReview.Enabled)" in client and "ErebosReview.Boot();" in client
    assert "serverUrl" not in review
    required = [
        "grove-world-1440x888.png",
        "grove-world-1920x1080.png",
        "fields-world-1440x888.png",
        "dark-world-1440x888.png",
        "core-world-1440x888.png",
        "full-world-1440x888.png",
        "full-hud-1440x888.png",
        "resource-world-1440x888.png",
        "resource-world-1920x1080.png",
        "soldiers-world-1440x888.png",
        "soldiers-hud-1440x888.png",
        "combat-world-1440x888.png",
        "combat-hud-1440x888.png",
        "profile.txt",
        "erebos-live-60s.mp4",
    ]
    missing = [name for name in required if not (EVIDENCE / name).is_file()]
    assert not missing, missing
    profile = (EVIDENCE / "profile.txt").read_text(encoding="utf-8")
    for name in ("idle", "scroll", "zoom", "combat"):
        assert name + " " in profile and "median=" in profile and "p95=" in profile and "p99=" in profile and "worst=" in profile
    assert "without screenshots" in profile
    assert (EVIDENCE / "erebos-live-60s.mp4").stat().st_size > 1_000_000
    print("erebos review stays opt-in and offline")


if __name__ == "__main__":
    main()
