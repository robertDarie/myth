# Full-content playtest — 2026-12-01

Accelerated **legal** production playthrough on current `main` server code, then hosted on an isolated SQLite kingdom for native login. No direct resource/XP/fog/ownership cheats.

## How far we got (resume)

| Area | Result |
|------|--------|
| City age / Citadel | **City level 5** (production max age). Citadel progress is `cityLevel`, not `buildings.citadel`. |
| Buildings | Most civic/military/economy buildings raised (oracle/academy/barracks/farms/etc. typically 3–4; oathhall 4; builders 1). |
| Research | Veterans + Columns unlocked; Bulwarks/Titan Host not finished. Economy/military techs largely mid-tree. |
| Troops | ~**1000** infantry-scale army formed; training loop exercised. |
| Scouting / fog | Auto/manual scouts; **~569** explored cells. |
| Forsaken | **Unlocked 2 / 25**. 33 recorded victories, almost all at level 1; first-clear of level 2 did not stick in this run. |
| Alliance | **Playtest Concord** created; **PlaytestAlly** joined and promoted. |
| Flags | **2** connected beacons at northern home (~15, 160). |
| Gates / forts / rallies | **0 gates captured**. Rallies refused: no authorized gate route from this spawn’s short flag chain to legacy gates at z≈20–40. |
| Commanders | Frontier Captain **★2 / Lv13**; talents started (line-oath, forsaken-bane). Extra owned: rune-seer, tomoe, heracles (summons). Skills not fully ranked (shard/gold gated). |
| Other | Login claim / temple offering / inventory supplies / hospital path attempted; season/event claims mostly no-ops when ineligible. |

Simulated kingdom time ≈ **14 182 s** of `tick(0.25)`; **1754** accepted commands. Save: `work/full-content-playtest/world.json` → SQLite `work/full-content-playtest/playtest.sqlite`.

## Native client

- Host: `http://127.0.0.1:18080` (`node scripts/host_full_content_playtest.mjs`) — preserve this save; do not reset.
- **Normal playtest entry (one path):** `docs/qa/evidence/full-content-playtest/Play Thrones of Myth - Existing Host 18080.cmd`
  → `dist/WindowsHost18080-b76af0b/` · client SHA **`b76af0be89808e8d634a18abb153e2a89de80020`** · protocol 17 · client-only to `:18080`.
- Coordinated with Codex Host18080 package (`HOST-18080-README.txt`, `BUILD-PROVENANCE.json`). Historical `dist/PermanentClearFog20261129/` stays on disk and is **not** the entry.

### Launch-path trace (old-looking session)

| Item | Finding |
|------|---------|
| Confirmed executable | `dist/PermanentClearFog20261129/Game/ThronesOfMyth.exe` |
| Confirmed args | `--thrones-server http://127.0.0.1:18080` (no `--thrones-client-only`) |
| Confirmed client SHA | **`eadb2a25a7669c5d2ef800f55b7c00de3ec175df`** (manifest 2026-11-29, dirty) |
| Confirmed docs/scripts that pointed there | `LOGIN.txt`, `REPORT.md`, `credentials.json` howToLogin, `scripts/host_full_content_playtest.mjs` |
| Confirmed shortcut | No Desktop/Start-Menu Thrones shortcut found; launch was direct exe / documented path |
| Likely (not proven this PC) | Double-clicking that package’s `Start Thrones of Myth.cmd` would also open the Nov-29 HUD against bundled `:8080` and risk the personal LocalAppData save — not used for the Herald session |

Compare: PermanentClearFog `resources.assets` ~27 MB vs Host18080 ~34.5 MB (Meshy candidates + current UI). Same `level0` scene hash; HUD age is the **binary/package**, not a PlayerPrefs scene switch.

## Login (check this account yourself)

Credentials file (local): `docs/qa/evidence/full-content-playtest/credentials.json` and `LOGIN.txt`.

1. Ensure the host is running (`node scripts/host_full_content_playtest.mjs` from repo root). If the SQLite DB already exists it will re-open; delete `work/full-content-playtest/playtest.sqlite*` only when re-migrating from JSON.
2. Run **only** this launcher (never PermanentClearFog for normal playtest):
   ```text
   docs\qa\evidence\full-content-playtest\Play Thrones of Myth - Existing Host 18080.cmd
   ```
3. Open **Account** on the entry / city shell if needed.
4. Sign in:
   - **Username:** `PlaytestHerald`
   - **Password:** `PlaytestHerald!2026`
5. Recovery code is in `credentials.json` (shown once at register).

Ally city `PlaytestAlly` shares the kingdom; resume via `allySessionToken` in `playthrough-summary.json` if you need a second client.

**Do not** point this host at `%LOCALAPPDATA%\ThronesOfMyth\Saves\world.json` — that is your personal save and was left untouched.

## Problem list

### Gameplay / systems

1. **Forsaken ladder stall at unlock 2** — Many wins on level-1 pools; level-2 first clear did not advance unlock in this automated path (search cooldown + pool mix + power). Max 25 not reached.
2. **Gate / fort capture blocked by geography** — Spawned in northern frontier (~z 160). Short beacon chain cannot authorize routes to `gate-east` / `gate-north` / `gate-crown-south`. Needs long connected flag roads or a southern spawn.
3. **Rally UX footgun** — `rally-create` `count` is assembly **seconds** (10/30/60), not troop count; wrong values fail loudly.
4. **Commander ceiling soft-locked by gold** — Mentoring/promotions starve when gold is spent on city; mint/gather must be sustained to push ★6 / skill 5 / full talent trees.
5. **Tier V research incomplete** — Bulwarks / Titan Host not finished in the time budget.
6. **Production city max is age 5** — Not RoK City Hall 25; “max buildings” means Citadel 5 + district caps, not a 25-level hall.
7. **Packaged client vs current art** — Nov-29 Windows ZIP cannot show overnight Meshy candidates; only current Editor/main player build can.

### Visual / presentation (observed or known)

8. Meshy kits still read flatter than Meshy’s IBL viewer under kingdom lighting (gloss/bump polish shipped earlier; mesh melt/topology remains).
9. Isolated gallery/playtest pads are not the live fogged kingdom map — live density, fog, and UI overlays differ.
10. Packaged build still advertises placeholder graphics in its README.
11. **HUD name truncation** — long city names clip to `PlaytestHer...` in the top-left profile chip.
12. **Marches panel inconsistency** — header can read “0 armies in kingdom” while the selected march still shows 1000 Oathguard / full HP and damage.
13. **Combined Arms warning** — pure-infantry 1000 stack correctly flags that infantry/archers/cavalry mix is inactive (expected rule, easy to miss in accelerated training).
14. Live map around the northern spawn reads very flat green with sparse props under the Nov-29 package; Alliance Fort / Beacon labels are readable.

### Automation / QA limits

11. This run is **accelerated server simulation + login host**, not a multi-hour human click-through of every UI affordance.
12. Season / event / daily chests mostly skipped when clocks/eligibility did not line up.
13. Stronghold / shrine captures not completed (same route/territory limits as gates).
14. Second native client for live rally UI was not dual-booted; ally exists in save for you to join.

## Reproduce

```text
node scripts/full_content_playthrough.mjs
node scripts/host_full_content_playtest.mjs
docs\qa\evidence\full-content-playtest\Play Thrones of Myth - Existing Host 18080.cmd
```

Evidence: `playthrough-summary.json`, `playthrough-log.json`, `credentials.json`, `LOGIN.txt`, launch screenshots under this folder.
