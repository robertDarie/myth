# Proposed World V2 architecture

Isolated presentation inside the existing Unity project. Default off. `WorldView` remains the player people launch today.

## Folder structure

```text
client/Assets/ThronesOfMyth/WorldV2/
  Runtime/          ThronesOfMyth.WorldV2.asmdef
  Rendering/
  Adapters/
  Camera/
  Fog/
  Content/Valley/
  Editor/           ThronesOfMyth.WorldV2.Editor.asmdef
```

No new files under `server/`. No edits to schema or `navigation.mjs` in the prototype.

## Assemblies

| Assembly | References | Must not reference |
|---|---|---|
| `ThronesOfMyth.WorldV2` | Snapshot DTOs (`WorldModels`), `ReleaseVersion` constants | `WorldView` concrete build methods, `TimberRoadRiver` |
| `ThronesOfMyth.WorldV2.Editor` | Runtime assembly, UnityEditor | Player build scenes |

Sharing DTOs avoids a second march struct. Sharing `WorldView` would drag the atlas back in. If DTOs today live in the default Assembly-CSharp, the prototype may start in that assembly behind a folder, then split once the seam is proven. Prefer the asmdef before the second region.

## Scene and entry

- Scene `WorldV2Valley.unity` is additive, not the boot scene.
- Entry: `WorldV2Host` on a root object.
- Flag: command line `--thrones-world-v2`. Absent means the host disables itself and the legacy world renders.
- `PrototypeClient` gains one branch: if the flag is set, do not call `WorldView` environment build; feed the same snapshot into `WorldV2Host.Apply(snapshot)`. HUD `OnGUI` stays.

Rollback: omit the flag. No save migration.

## Server adapter

`WorldV2SnapshotAdapter` reads the existing snapshot:

| Server field | Presentation use |
|---|---|
| `homeX`, `homeZ` | Citadel anchor |
| Node `x`, `z`, `kind`, remaining | Resource prop and depletion |
| `army.x`, `army.z`, `army.route` | March ghost and the crossing test |
| `explored` cells | Fog mask, same 4-unit grid |
| Provinces / passes | Not drawn as white ridges in the valley scene |

The adapter does not call `route()`. It only displays what the server already decided.

## Coordinates

World V2 uses the same world units as the server (256 map, y up, ground gameplay at y=0). The valley is a window on that map, not a second coordinate space.

```text
server (x, z) == presentation (x, height(x,z), z)
```

Height is visual. Gameplay selection and march endpoints use `x,z`. A prop may draw above the deck; its hit point stays on the server coordinate.

**Constraint:** the painted bridge at `(33, 33)` is inside `first-frontier` (`0..40`, `0..40`). Authoritative gates near that province are on the borders. A valley composition that puts the only road across `(33, 33)` will show armies walking beside the bridge whenever the server polyline does not enter the deck rectangle. The prototype must log that miss. It must not silently retarget the march.

If the owner later wants the legal path to be the painted road, that is a server waypoint change with tests in `navigation` / `military-route-safety`. It is out of phase 0.

## Terrain streaming

For the first region, one loaded chunk set is enough (about 64×64 world units around the home-to-mill walk). Interface:

- `TerrainChunk` id, world rect, mesh, splat textures
- `TerrainStream` loads chunks intersecting the camera ground rect plus a margin
- Unloaded chunks are not simulated

Do not stream the full 256 map in the prototype.

## Rendering and materials

Stay on Built-in for this design.

| Surface | Material |
|---|---|
| Ground | Unlit or lightly lit shader, two or three painted maps (meadow, dirt, rock) blended by vertex or splat weights. No `_DETAIL_MULX2` on the base color. |
| Road | Decal or a dedicated splat with U along the polyline. Width in world units, not in a 4-texel atlas. |
| Water | One ribbon mesh, opaque or alpha blend, single material, no stacked quads. |
| Props | Existing `TimberRoadCutout` until a prop fails the zoom test. |
| Fog | New material sampling the same point mask, with a optional 1-texel bleed only in the shader. Opacity 0 and 1 stay the explored rule. |

Gamma stays. Do not convert the project to linear in the prototype. That would recolor every existing UI texture.

## Camera

Reuse `StrategyCamera` numbers so zoom limits and HUD scale stay familiar: orthographic, size 14 default, min 3, offset `(0, 42, -30)`.

The Valley painting will not fill this frustum. Acceptance compares a **gameplay** frame to the painting, and also a framed still. It does not pretend they are the same lens. See [05-PLAYABLE-VALLEY-DESIGN.md](05-PLAYABLE-VALLEY-DESIGN.md).

## Placement

| Object | Rule |
|---|---|
| Citadel | Server home. Sprite yaw fixed for the strategy camera (the bridge lesson: do not add river Atan2). |
| Road | Authored polyline through gate, bridge, mill **visual** anchors. |
| Bridge | Deck rectangle published in data (`deckMin`, `deckMax` in x,z). |
| Mill | Server wood node if one exists in the region; otherwise the prototype is not allowed to invent a gather node. |
| Forest, olives, cypress, flowers | Presentation scatter outside the road and deck. |
| Province ridges | Not spawned inside the valley scene. |

## Navigation integration

Display `army.route` as a debug line in development builds. The army transform lerps along that polyline in world x,z. Each frame records whether the transform’s x,z is inside `deck` rectangle. The acceptance clip needs a **true** on entry and exit. A visual that looks like a crossing while the test is false fails.

## Fog

`FogVisibilityGrid` rules stay: explored cells clear, unexplored opaque, no client-side reveal. The valley veil samples that texture. Hard edges may be softened visually. Cell authority may not.

## Selection and UI

Picking raycasts the terrain and prop colliders, then returns the server id (city, node, army). Labels use the collider bounds top, with a screen offset that keeps the bridge deck rectangle free. IMGUI HUD is unchanged.

## Testing and rollback

| Check | Where |
|---|---|
| Flag off ⇒ legacy world still builds | Editor menu playmode, manual once per milestone |
| Adapter does not mutate snapshot structs | Playmode test |
| Deck test matches a fixture polyline | Edit-mode test with a fake route |
| Server suite | Unchanged `server/*.test.mjs` must stay green because server files do not change |

Rollback is “do not pass the flag”. The valley scene is not in the default build list until the owner accepts captures.

## Gameplay constraints that block the painting

1. **Route authority.** The painting’s bridge is not a pass corridor. Armies will not naturally walk that deck.
2. **Node positions.** A mill sprite at a wood node that is not on the painted road cannot sit in the painting’s mill clearing without moving the server node (a gameplay change) or drawing the mill away from the node (a lie).
3. **Fog cells are 4×4.** A soft painting edge cannot encode a different explored shape than the server grid.
4. **Orthographic window.** Citadel, bridge, and mill will not appear together at size 14 if they are separated by more than ~50×28 units. The current scenic span from a home near `(20,20)` to a bridge at `(33,33)` can share a view; a mill far from that pair cannot.
5. **Labels.** HUD-on acceptance will fail if labels stay at sprite pivots on the deck.

These are design inputs, not permission to change the server in this phase.
