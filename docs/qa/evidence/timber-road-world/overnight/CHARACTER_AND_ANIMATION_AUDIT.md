# Character and animation audit — Timber Road overnight

**Date:** 2026-12-11  
**Scope:** Existing assets only. No Meshy credits. No purchased packs. Courier/Pack Horse atlas (11) is clothing/material/color reference only — not facial or proportion canon.

## Permanent art direction (adopted)

Premium stylized 3D fantasy: expressive simplified faces, slightly oversized heads, strong silhouettes, exaggerated but convincing proportions, sculpted hair, clean hand-painted materials, bold palettes, soft stylized lighting, distinct personalities, mobile-readable.

Avoid: photoreal pores/noise, plastic skin, generic AI faces, flat cardboard human cutouts, stiff poses, inconsistent scales.

## Existing systems (reuse — do not duplicate)

| System | Role | Verdict |
|--------|------|---------|
| `WorldActorAnimation` | Formation locomotion, idle breath, combat lean, horse legs, dust cues, captions | **Retain / extend** |
| `AuthoredUnit` | Legacy `Animation` clips: Idle/March/Attack/Skill/Retreat/Victory/Gather/Hit | **Retain** |
| `CaptainPresentation` | Animator + FrontierCaptain controller (close-up) | **Retain / improve** facial set |
| `WorldArtFactory.Soldier` | Procedural box/ball/pillar humanoid + mount | **Improve or replace** with stylized authored meshes |
| `BattlefieldFeedback` | Dust / impact / gather VFX pool | **Retain**; feed Atlas-09 dust/glint masks |
| `ResourceSiteMotion` | Hoist / site activity tied to state | **Retain** |
| `TimberRoadAmbient` | Cloud drift + leaf motes | **Retain** |
| `TimberRoadRiver` / `TimberRoadCascadeFx` / `TimberRoadGrades` | Env animation | **Retain** |

## Character models

| Asset | Type | Suitability |
|-------|------|-------------|
| Procedural infantry/archer/cavalry (WorldArtFactory) | Primitive silhouette | Placeholder — **replace** with stylized skinned humans |
| Authored FBX units under Resources (where present) | Skinned + Animation clips | **Reuse** if proportions match new bible |
| Frontier Captain (CaptainPresentation) | Animator humanoid | **Improve** face/hair toward stylized bible |
| Atlas 11 CourierFront/Rear | 2D clothing study | **Reference only** — do not slide as locomotion |
| Atlas 11 HorseFront/Rear | 2D mount study | Color/material guide for mounts — **not** locomotion plates |

## Rigs and clips

- Procedural `WorldActorAnimation.Rig`: body, left/right leg, weapon, offhand, cloak, horseLegs — phase-offset strides already present (`phase + i * 0.7f`).
- `AuthoredUnit` expects clip aliases: Idle, March, Attack, Skill, Retreat, Victory, Gather, Hit.
- Captain uses RuntimeAnimatorController `Commanders/FrontierCaptain/FrontierCaptain`.

### Missing animations (spec for future art)

| Need | Format | Notes |
|------|--------|-------|
| Stylized commander idle + talk | Humanoid FBX, Y-up, meters, root at feet | 30 FPS facial eval; clip ≥ 2s loop |
| Soldier walk/run start/stop | Same rig family as infantry | Foot locks; no root motion (server owns XZ) |
| Mounted walk/canter | Horse + rider hierarchy | Rider sockets; 30 FPS eval |
| Worker gather / haul | Humanoid | 20–30 FPS; cargo prop socket |
| Civilian idle variants | Humanoid, low poly | 15–24 FPS |
| Distant LOD poses | 2–3 baked poses or reduced skeleton | 10–15 FPS eval |

**Technical:** FBX or glTF; Unity Humanoid or compatible generic; no root motion on locomotion; textures hand-painted 1–2K albedo (+ optional soft AO); no photoreal skin maps.

## Sampling targets (evaluation rates)

| Role | Target |
|------|--------|
| Commander close-up | 30–60 |
| Commander facial | 30 |
| Soldier locomotion | 30 |
| Mounted | 30 |
| Worker | 20–30 |
| Civilian | 15–24 |
| Distant formations | 10–15 |
| Particle flipbooks | 12–24 |

Global experience target: smooth 60 FPS desktop; stable mobile mode via existing `reducedMotion` / wide-view culling (`SetWideView`).

## Overnight achievable with existing assets

- Keep skeletal/`Animation` locomotion; never slide Atlas-11 PNGs as units.
- Env: river ripples, cascade mist offsets, cloud shade drift, contact dust via BattlefieldFeedback.
- Phase offsets already desync ranks.
- Document Courier/Horse as wardrobe references in MORNING.md.

## Gaps requiring new artwork

1. Full stylized human commander set (5 cultures) with facial blendshapes or flipbook faces.
2. Soldier infantry/archer kits matching commander silhouette language.
3. Mounted set consistent with horse material refs from Atlas 11.
4. Worker + civilian NPCs.
5. Optional LOD meshes / impostors for distant formations.

## Performance (Pass 01 baseline)

1600×900 Ultra, GTX 1080: avgMs ≈ 6.94 (vsync-paced observation). Re-measure after each scenery pass; investigate >10% regression vs baseline.
