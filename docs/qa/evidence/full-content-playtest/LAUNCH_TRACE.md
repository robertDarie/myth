# Playtest launch trace — 2026-12-01

## One launcher (use this)

`docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd`  
→ `dist/WindowsHost18080-b76af0b/`  
**Client SHA:** `b76af0be89808e8d634a18abb153e2a89de80020`  
**Args:** `--thrones-client-only --thrones-server http://127.0.0.1:18080 --thrones-record --thrones-profile -screen-fullscreen 0 -screen-width 1600 -screen-height 900`

Coordinated with Codex package `work/host-18080/` / `HOST-18080-README.txt`. Host: `node scripts/host_full_content_playtest.mjs` (PID preserved; do not reset SQLite).

## Confirmed: why the old-looking session happened

| Check | Result |
|-------|--------|
| Executable | **Confirmed** `dist/PermanentClearFog20261129/Game/ThronesOfMyth.exe` |
| Client SHA | **Confirmed** `eadb2a25a7669c5d2ef800f55b7c00de3ec175df` (Nov-29 manifest) |
| Server | **Confirmed** `http://127.0.0.1:18080` via `--thrones-server` |
| Docs/scripts that pointed there | **Confirmed** prior `LOGIN.txt` / `REPORT.md` / `credentials.json` / `host_full_content_playtest.mjs` |
| Desktop shortcut | **Confirmed absent** (no Thrones shortcut on Desktop) |
| `Start Thrones of Myth.cmd` for Herald | **Likely unused** for that session (would bind `:8080` + personal LocalAppData save) |

Same `level0` scene hash as Host18080. HUD age is the **packaged binary**, not a PlayerPrefs scene switch. Host18080 `resources.assets` ~34.5 MB vs PermanentClearFog ~27 MB.

## Verified on this PC

- Cold launch → footer `0.45.0 · b76af0be` · server `18080` (`01-cold-launch-entry.png`)
- Kingdom PlaytestHerald power 5745 · redesigned circular HUD (`02-kingdom-playtestherald.png`)
- City Citadel of Mortals Level 5 (`03-city-citadel-level5.png`)
- Reconnect via same launcher → entry with saved session + `18080` (`05-reconnect-*.png`)
- Historical `dist/PermanentClearFog20261129/` and `work/full-content-playtest/playtest.sqlite` left intact
