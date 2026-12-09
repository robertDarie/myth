# Timber Road painted-world review — 2026-12-09

Presentation-only opt-in. Default client omits `--thrones-timber-road-world` and keeps the current renderer. No Meshy credits spent. Gameplay, pathfinding, Ground at y=0, selection IDs, Form March/Recall and server authority are unchanged.

## Launch

- Painted: `docs/qa/evidence/timber-road-world/Play Thrones of Myth - Timber Road Painted World.cmd`
- Original compare: `docs/qa/evidence/timber-road-world/Play Thrones of Myth - Original Renderer Compare.cmd`
- Package: `dist/TimberRoadWorld-Review/Game/ThronesOfMyth.exe`
- Windows exe SHA256: `E1883B7568BA0B88B9461CAC9232286C01508A5F5610C97522A0A7DF68AE1380`

## Verified this session

- Unity 6000.3.0f1 compile and `TimberRoadReviewBuild.BuildFromCommandLine` succeeded.
- Native Form March → gather → Recall under painted mode: `FORM_MARCH_CAPTURE_PASS` (cargo 80 delivered once; reserves unchanged). Evidence under gitignored `work/TimberRoad-QA/evidence/native-play/`.
- Matched entry/world performance JSON under that same QA folder.
- Android AAB `dist/Android/ThronesOfMyth-PlayInternal-20261209-181341.aab` (debug signing; `UPLOAD_KEY_MISSING`) and universal APK `dist/Android/extract-universal-20261209-202046/universal.apk`. No device attached — device performance pending. No store upload.

## Classification

Client presentation / lighting / materials / decorative motion. Research-policy non-gameplay exemption. Mana remains ordinary; Aether remains premium.
