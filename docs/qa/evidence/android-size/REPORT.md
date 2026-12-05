# Android local AAB size — 2026-12-01

Google Play upload is **out of scope**. Local release AAB only.

## Disk inventory (this PC)

See [disk-inventory-20261201.md](../disk-inventory-20261201.md).

| Tree | Size | Notes |
|------|------|------|
| `myth` | 30.58 GB | dist 20.7 · work 5.7 · client 3.4 · .git 1.4 |
| `myth-ui-overnight-rok` | 12.35 GB | dist 9.5 · Library 1.7 |
| `myth-art-overnight-kingdom` | 3.00 GB | active art worktree |

**Preserve:** unique Meshy masters (`work/asset-inbox`), saves, active worktrees, Host18080 + newest rollback, `.git`/LFS, source Assets.  
**Reclaimable (not deleted here):** Unity `Library/` (~4.6 GB across trees), stale duplicate `dist` QA packages (~8–12 GB on myth), superseded `work/` review players (~3–4 GB).

## Cuts applied (after load-path check)

1. **Android texture overrides** on Meshy Candidates — ASTC 6×6; landmarks/civic 1024 (MS 512); scenery/accents 512 (MS 256). HUD, portraits, CommanderAtlas untouched.
2. **Review-only kits moved out of Resources** → `ArtCandidates/` (still on disk for editor review): `GreekWorldMapCity`, `LimestoneRockCluster`, `ForsakenShelter`, `HouseOfRenewal`, `ForgeOfDawn`. Live flags already false / early-return; `Resources.Load` no longer ships them.
3. **Duplicate PBR:** no exact duplicate PNG hashes across candidates; FBX sidecar `.fbm` maps already stripped at import. Largest packed waste before cut was 2048 MetallicSmoothness (~5.3 MB each).

## Measurements

Representative ARM64 phone: `device-spec-arm64.json` (arm64-v8a, locale en, density 420, SDK 34).  
`bundletool get-size total` on device-spec APKS.

| | Before | After | Delta |
|--|--------|-------|-------|
| AAB file | 206.13 MB | **87.48 MB** | −118.65 MB |
| Download (ARM64 get-size) | 205.12 MB | **87.00 MB** | −118.12 MB |
| Installed estimate (APK entry uncompressed; no device attached) | 585.3 MB | **169.7 MB** | −415.6 MB |

Deliverable AAB: `dist/AndroidAab/ThronesOfMyth-after-20261201-154216.aab`

Suggested target ≤150 MB initial download: **met** (~87 MB).

### Mandatory download through first city / kingdom entry

No Play Asset Delivery / on-demand packs in this local build. The base AAB carries city + kingdom art. **Mandatory download ≈ full ARM64 get-size (~87 MB).** No extra content download required for first city or kingdom entry beyond installing that package.

### Largest shipped assets after cut

Top remaining packed textures are Frontier Captain portraits/MS (kept sharp), loading/showcase art, then landmark normals/albedos at ~0.6 MB. Review-only civic/map kits no longer appear.

## Reproduce

```text
Unity 6000.3.0f1 -batchmode -executeMethod ThronesOfMyth.Editor.AndroidSizeReducePass.RunFromCommandLine
Unity 6000.3.0f1 -batchmode -executeMethod ThronesOfMyth.Editor.AndroidReleaseAabBuilder.BuildFromCommandLine -thronesAabLabel after
java -jar docs/qa/evidence/android-size/bundletool-all.jar build-apks --bundle=<aab> --output=<apks> --device-spec=docs/qa/evidence/android-size/device-spec-arm64.json
java -jar docs/qa/evidence/android-size/bundletool-all.jar get-size total --apks=<apks> --device-spec=docs/qa/evidence/android-size/device-spec-arm64.json
```
