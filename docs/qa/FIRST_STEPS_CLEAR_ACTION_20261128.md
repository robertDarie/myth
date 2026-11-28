# First Steps clear next-action — native Windows replay, 2026-11-28

Presentation-only repair on `139e95167e286dc5451f8cd3eb9d39737e25a256`.
No new objective, reward, fog, gate, route, schema or migration.

## Earliest guess-point (baseline)

Fresh guest on isolated port **61880** with the published CombinedQA player
entered the city and immediately saw **FIRST STEPS · 2 / 8 · Meet your Frontier
Captain**. Step 1 (`Discover your city`) had auto-completed on city entry with
no toast and no intentional click. The quest/world button still said a vague
**Show** for other steps.

[Baseline silent skip](evidence/first-steps-clear-action-20261128/before-step1-silent.webp)

## Repair

- Step 1 no longer sets `CityViewed` merely by opening the city view.
- Guide buttons name the exact click: **Inspect Citadel**, **Meet the Captain**,
  **Train archers**, **Prepare march**, **Find Forsaken** / compact **Fight**, etc.
- Completing a flagged step shows an immediate toast:
  `Discover your city complete · next: Meet your Frontier Captain`.
- The same labels appear in the immersive city panel, open menus (Hall of
  Commanders / Assemble march strip), and the world quest HUD.

## Replay (timing start = Enter your kingdom)

Unity **6000.3.0f1** build `dist/WindowsFirstStepsClearQA`, version **0.45.0**,
protocol **17**, footer `139e9516 · modified sources`. Isolated empty save on
port **61881**. Greek guest through the normal entry UI. Fog and sealed-gate
rules unchanged.

Measured from **Enter your kingdom** (same start point as the first-march report)
to the first visibly accepted attack march:

- Enter UTC: `2026-11-28T13:11:55.618Z`
- First accepted march UTC: `2026-11-28T13:17:13Z` (wall ≈ **318s**)
- Toast after Inspect Citadel; toast after Meet the Captain; world HUD showed
  **Fight**; open formation menu showed **Find Forsaken**; Forsaken search found a
  legal route; primary **March & attack** accepted with
  `ORDER ACCEPTED · Your march advances into battle` and Deployed **1 / 1**.

Timing includes operator/capture overhead and is one observation, not a benchmark.
The prior first-march 33.758s / 37.350s runs used a different build and layout.

Captures:

- [1/8 Inspect Citadel ready](evidence/first-steps-clear-action-20261128/after-01-inspect-citadel-ready.webp)
- [City complete toast](evidence/first-steps-clear-action-20261128/after-02-city-complete-toast.webp)
- [Captain menu + toast](evidence/first-steps-clear-action-20261128/after-03-captain-menu-toast.webp)
- [World Fight guidance](evidence/first-steps-clear-action-20261128/after-04-world-fight-ready.webp)
- [Open-menu Find Forsaken](evidence/first-steps-clear-action-20261128/after-05-menu-find-forsaken.webp)
- [First accepted march](evidence/first-steps-clear-action-20261128/after-06-first-accepted-march.webp)

UTC map: [timestamps.json](evidence/first-steps-clear-action-20261128/timestamps.json).

## Checks

- Presentation contracts: **17,036** passed (Gameplay-feel **120**).
- Publication plan + push recorded in the development report.
