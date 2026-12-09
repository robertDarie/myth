# Thrones of Myth — Codex handoff resume (2026-12-06)

Use this document for **verification and improvement proposals**. Do not treat it as authorization to change balance, rewards, schemas, or RoK-parity numbers without the research-first process below.

**Current published tip:** `origin/main` = `06c324eab72816ca5aa7d3a032a1afbd7b408da3`  
**Product version:** `0.45.0` · **protocol:** 17 · **Unity:** `6000.3.0f1`

---

## 1. What the game is

**Thrones of Myth** is an original shared-world mythology strategy prototype (mobile/desktop):

- Found a city, grow civic/military institutions, train mortal + mythic troops.
- Form marches, gather, scout, fight PvE (Forsaken camps, Godbreaker Strongholds) and PvP.
- Join alliances, contest passes/gates/shrines, progress through an opening campaign.
- Five civilizations with original names/art (Greek, Norse, Egyptian, Chinese, Japanese kits).
- **Rise of Kingdoms** is the primary *mechanical/numerical* reference only.
- **Call of Dragons** evidence must stay separate.
- **Not** a copy of RoK names, art, UI layout, dialogue, or characters.

### Product identity rules (non-negotiable)

| Rule | Meaning |
|------|---------|
| Original lore | Citadel of Mortals, Hall of Spears, Temple of Echoes, Outlook of the Horizon, etc. |
| Mana vs Aether | Mana = ordinary resource. Aether = premium. Never merge/rename. |
| Research-first | No new gameplay/numerical change without evidence classification + plan in `research/parity/`. |
| Zero unapproved RoK deviations | Follow versioned RoK contract; historical drafts ≠ new exceptions. |
| Publish on `main` only | `python -X utf8 scripts/publish_task.py --push`; verify remote SHA; no force-push. |

Authoritative policy: `AGENTS.md`, `research/parity/README.md`, `.cursor/rules/*`.

Concept overview: `docs/game-design.md`. Playable-slice notes: root `README.md`.

---

## 2. Architecture (high level)

```
Unity client (C#)  ↔  Node server (ESM .mjs)  ↔  SQLite / JSON saves
     │                        │
     │ IMGUI / PrototypeClient│ protocol 17 HTTP (+ local playtest)
     │ WorldView / HUD        │ city, marches, war, exploration, social…
     └────────────────────────┘
```

| Layer | Location | Role |
|-------|----------|------|
| Client | `client/Assets/ThronesOfMyth/` | Unity 6000.3 player: city + kingdom map, HUD, formation/march UX |
| Server | `server/*.mjs` | Authoritative world sim, economy, combat, fog, alliances |
| Content names | `server/city-content.mjs` | Building/research player-facing names |
| Packaging | `packaging/windows/`, Editor builders | Windows portable ZIP + Desktop shortcut; Android AAB tooling |
| Research | `research/parity/` | Feature evidence, fixtures, publication gate |
| QA | `docs/qa/`, `scripts/publish-tests.json` | Evidence + ~106 publish regression commands |

**Local play:** Desktop shortcut **Thrones of Myth** → `dist/Desktop/` (full client + embedded Node server on `:8080`).  
**Long-lived playtest host:** often `:18080` with preserved `playtest.sqlite` — do not wipe unless explicitly asked.

---

## 3. Core gameplay systems (implemented slice)

Already in the 0.45 line (server-authoritative; many have native visual gaps):

- City development: Citadel + production/military/divine buildings, jobs, hourglasses, offline catch-up.
- Troops: typed infantry/archers/cavalry (+ mythic), Tier II–V promotion path, hospital/wounds.
- Marches: form-at-deploy shell → Form March → Send → gather/attack/scout → Recall → once-only cargo delivery → dissolve.
- Scouting / fog: permanent clear explored land; military vision separate; Outlook of the Horizon.
- Combat: PvE camps, stronghold rallies, field PvP, private reports.
- Commanders: skills/talents/equipment rules with documented limits vs RoK.
- Alliance: membership, help, territory/gates/shrines, chat/roles.
- Economy: Food/Wood/Stone/Gold + Mana; Aether premium; inventory packs/speedups.
- Accounts: SQLite identity, sessions, recovery codes.
- Campaign / First Steps / daily activity / events / season ledger (usability still uneven).

Forsaken combat/numerics: **Partial parity** — see `research/parity/features/forsaken-numerics.md`.  
Forsaken population draft: **Not yet verified** — do not finalize without research record.

---

## 4. Recent work (last ~week) — what just shipped

### Presentation / UX
- Form March vs selected troops copy clarity; SEND/RECALL; long-name elision; guest gather→Recall lifecycle evidence (`e08843c` / `1b94a4d`).
- Landscape HUD cutout-safe chrome; drag/pinch cancels selection (`d0d3161`).
- Phone-scale painted HUD resource/action icons (`e6a6926`).
- Overnight Meshy PBR soften + 34-kit gallery; world art look/borders/landmarks/fog passes (late Nov).

### Platforms
- **Desktop PC:** stable `dist/Desktop` + Desktop shortcut with throne icon; auto-refresh after `publish_task.py --push` (`06c324e`).
- **Android Play Internal tooling:** package `com.thronesofmyth.kingdom`, versionCode **2**, targetSdk **36**, landscape L/R, 16 KB ELF align, measure script (`6bd2046`). Built AAB is **debug-signed** until upload keystore env is set. Device/HTTPS guest HUD screenshot still blocked.

### Publication hygiene
- Combined Unity + map-camera evidence rebound for Form March publish.
- Publish plan: research gate + ~106 commands; presentation contracts ~17k C# checks (not a full native game audit).

---

## 5. Known open gaps (good Codex verification targets)

Prioritize **verification / polish / correctness** that does not invent RoK numbers:

1. **Native play quality** — FPS, audio, input feel, first-session guidance clarity, city↔world camera on Desktop.
2. **Android Play upload** — upload-key signing, real-device install, landscape 180° HUD capture vs HTTPS tester host.
3. **HUD/reference UX** — remaining overnight-ui items; formation empty-reserves edge cases; Search→target→Form March consistency across phone/landscape.
4. **Art pipeline** — review-only Meshy kits vs Resources shipping (`AndroidSizeReducePass` / `check_android_ship_resources.mjs`); keep Limestone/ForsakenShelter flags honest.
5. **Forsaken population** — research document still incomplete; do not ship speculative spawn radii/rates as parity.
6. **Evidence freshness** — Unity fingerprint / `runtime-sources.json` go stale when scripts change; CombinedIntegrationReview must be re-run, not hand-edited.
7. **Disk hygiene** — C: filled during Desktop builds; reclaim stale `dist/*` QA packages before large Unity builds.
8. **Dirty Desktop manifest** — last Desktop build may report `"dirty": true` if worktree wasn’t clean; prefer rebuild from clean `origin/main`.

Out of scope unless research is completed first: troop costs, timers, drop rates, AP formulas, hospital shares, march capacity numbers, power formulas.

---

## 6. How to verify (commands)

```bash
# Research / contract gate
python -X utf8 scripts/check_parity.py
python -X utf8 scripts/check_rok_contract.py

# Full publication plan (long)
python -X utf8 scripts/publish_task.py

# After a real task is done
python -X utf8 scripts/publish_task.py --push
git rev-parse HEAD origin/main   # must match

# Presentation contracts (no Unity rendering)
python -X utf8 scripts/run_presentation_contracts.py

# Desktop rebuild + shortcut
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/refresh_desktop_pc.ps1

# Android AAB (needs Unity Android support + optional THRONES_ANDROID_* keystore env)
# Unity: ThronesOfMyth.Editor.AndroidReleaseAabBuilder.BuildFromCommandLine
# Then: scripts/measure_android_play_aab.ps1 -AabPath dist/Android/<aab>
```

Never commit: credentials, `.env`, private Excel research workbooks, kingdom saves, SQLite DBs, generated `dist/` players (except committed tooling/docs).

---

## 7. Suggested Codex improvement modes

**Safe / preferred**
- Bugfixes and presentation clarity with no numerical change.
- Test coverage for existing documented behavior.
- Desktop/Android packaging reliability, icons, launchers, disk-safe builds.
- Docs/evidence consistency; find stale fingerprints or broken launchers.
- UX copy consistency with `server/city-content.mjs` names.

**Requires research plan first**
- Any cost/timer/reward/combat/capacity/power change.
- New buildings, troop tiers, skills, or Forsaken encounter types.
- Schema/protocol migrations.

**Ask the owner before**
- Wiping Host `:18080` / playtest.sqlite.
- Force-push, branch divergence, paid APIs, Meshy spend.
- Play Console upload (owner keeps the upload key).

---

## 8. One-paragraph elevator (for humans)

Thrones of Myth is an original mythic shared-kingdom strategy game: build a civilization city, form marches, scout a permanently clearing fog map, fight camps and strongholds, and ally for territory—using Rise of Kingdoms as a *balance reference* while keeping original lore, art, and currencies (Mana ordinary, Aether premium). Version 0.45.0 on Unity 6000.3 + Node protocol 17 is playable on Windows Desktop (auto-refreshed package) with Android Play Internal tooling ready but not upload-key signed; next wins are native polish, Android device QA, and research-gated completion of remaining Forsaken/parity gaps—not freeform numerical redesign.
