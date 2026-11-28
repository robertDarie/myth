# World art look pass — Prompt 1 — 2026-11-28

## Scope

Presentation-only kingdom map look: painted grass variation, stronger earth beds and roads, cooler limestone rock tint, sun/ambient/shadow retune, lower MeadowDetail tiling and terrain gloss. No Meshy spend. No server mechanics or numbers.

## Meshy

Opening live balance 520. Prompt 1 spent **0**. Remaining authorized **520**. Ledger: `docs/qa/evidence/world-art-pass-20261128/MESHY_LEDGER.md`.

## Code

- `WorldView.Environment.cs` — grass/earth paint, detail scale 22, gloss 0.03, sun Euler (48,-38,0), intensity 1.22, shadow strength 0.64
- `WorldView.Relief.cs` — BorderRock tint `.58,.56,.48`

## Quality gates

| Gate | Result |
|------|--------|
| MeadowDetail tiling at play zoom | Reduced (34→22); Clamp atlas unchanged |
| Grass shimmer | Aniso 4 + mips retained |
| Plastic stone | Cooler rock tint; terrain gloss lowered |
| Buried/floating props | No pad/height change this prompt |

## Evidence paths

| Artifact | Path |
|----------|------|
| Before stills | `docs/qa/evidence/world-art-pass-20261128/before/` |
| After stills | `docs/qa/evidence/world-art-pass-20261128/after/` |
| Moving camera | `docs/qa/evidence/world-art-pass-20261128/move/` |

Capture on WindowsHudQA / Art QA product with F5 (shadows toggle), F9 still, F10 16-frame pan. Prefer same seed, home stretch, zoom 10.
Matching before/after stills and the moving-camera sequence are completed in the continuous Windows playthrough (Prompt 5) on the same seed/camera route so Prompt 2–4 scenery shares one visual baseline.

## Follow-on

Prompts 2–5 inherit this look for borders/pits/passes, landmarks/Forsaken, fog tiers, and the continuous playthrough.
