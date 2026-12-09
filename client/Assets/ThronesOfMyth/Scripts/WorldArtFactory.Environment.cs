using System.Collections.Generic;
using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class WorldArtFactory
    {
        private readonly Dictionary<string, GameObject> importedModels = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, Material> pbrCandidateMaterials = new Dictionary<string, Material>();
        private readonly bool legacyFoliage=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--thrones-standard-vegetation")>=0;
        private readonly Dictionary<Color,Material> foliageMaterials=new Dictionary<Color,Material>();
        private Material FoliageMaterial(Color tint)
        {
            if(legacyFoliage)return MaterialFor(tint);
            if(!foliageMaterials.TryGetValue(tint,out var m))
            {m=new Material(Shader.Find("ThronesOfMyth/Vegetation")){color=tint,name="Opaque canopy pigment"};foliageMaterials[tint]=m;}
            return m;
        }
        private bool Imported(Transform parent, string model, Color team, string culture = "greek")
        {
            if (!importedModels.TryGetValue(model, out var asset)) { asset = Resources.Load<GameObject>("Art/Models/" + model); importedModels[model] = asset; }
            if (asset == null) return false;
            var instance = Object.Instantiate(asset, parent, false); instance.name = model + " · original mesh";
            Color roof = culture == "egyptian" ? new Color(0.16f, 0.51f, 0.54f) : culture == "norse" ? new Color(0.22f, 0.34f, 0.32f) : culture == "chinese" ? new Color(0.18f, 0.44f, 0.34f) : culture == "japanese" ? new Color(0.20f, 0.28f, 0.45f) : TimberRoadPresentation.GreekRoof;
            Color stoneBase = culture == "greek" || string.IsNullOrEmpty(culture) ? TimberRoadPresentation.GreekStone : new Color(0.83f, 0.77f, 0.61f);
            Color banner = culture == "greek" || string.IsNullOrEmpty(culture) ? TimberRoadPresentation.GreekBanner(team) : team;
            Color bronzeAccent = culture == "greek" || string.IsNullOrEmpty(culture) ? TimberRoadPresentation.GreekBronze : new Color(0.79f, 0.57f, 0.24f);
            Color recess = culture == "greek" || string.IsNullOrEmpty(culture) ? TimberRoadPresentation.GreekRecess : new Color(0.16f, 0.21f, 0.23f);
            foreach (var renderer in instance.GetComponentsInChildren<MeshRenderer>())
            {
                var source = renderer.sharedMaterials; var palette = new Material[source.Length];
                for (int i = 0; i < source.Length; i++)
                {
                    string role = source[i] == null ? "Stone" : source[i].name;
                    Color tint = role.Contains("LeafLight") ? Color.Lerp(team,new Color(.62f,.65f,.36f),.28f) : role.Contains("LeafDark") ? team*.72f : role.Contains("Recess") ? recess : role.Contains("Roof") ? roof : role.Contains("Banner") ? banner : role.Contains("Gold") ? bronzeAccent : role.Contains("Window") ? new Color(0.98f, 0.75f, 0.31f) : role.Contains("Wood") || role.Contains("Bark") ? new Color(0.31f, 0.21f, 0.13f) : role.Contains("Green") ? team : role.Contains("Rock") ? new Color(0.48f, 0.51f, 0.43f) : role.Contains("Ground") ? new Color(0.51f, 0.57f, 0.35f) : stoneBase;
                    palette[i] = role.Contains("Leaf")||role.Contains("Green")?FoliageMaterial(tint):role.Contains("Roof")?RoofMaterial(tint):MaterialFor(tint);
                }
                renderer.sharedMaterials = palette;
            }
            foreach (var collider in instance.GetComponentsInChildren<Collider>()) Object.Destroy(collider);
            return true;
        }
        /// <summary>
        /// Loads a Meshy PBR candidate from Resources/Art/Candidates/{name}/ without role-tint remapping.
        /// Live civic kits still use <see cref="Imported"/>.
        /// </summary>
        private bool ImportedPbrCandidate(Transform parent, string name, float? fitTarget = null)
        {
            string key = "candidate:" + name;
            if (!importedModels.TryGetValue(key, out var asset))
            {
                asset = Resources.Load<GameObject>("Art/Candidates/" + name + "/" + name);
                importedModels[key] = asset;
            }
            if (asset == null) return false;
            var instance = Object.Instantiate(asset, parent, false);
            instance.name = name + " · PBR candidate";
            var material = PbrCandidateMaterial(name);
            foreach (var renderer in instance.GetComponentsInChildren<MeshRenderer>())
            {
                var slots = renderer.sharedMaterials;
                var palette = new Material[Mathf.Max(1, slots.Length)];
                for (int i = 0; i < palette.Length; i++) palette[i] = material;
                renderer.sharedMaterials = palette;
            }
            foreach (var collider in instance.GetComponentsInChildren<Collider>()) Object.Destroy(collider);
            FitPbrCandidateScale(instance, name, fitTarget);
            return true;
        }
        /// <summary>
        /// Meshy candidates sometimes import with centimetre-sized bounds when file scale is 1.
        /// Fit only those outliers; leave already plot-sized meshes alone.
        /// Optional <paramref name="fitTarget"/> overrides the named default (stronghold reuses FrontierFort larger).
        /// </summary>
        private static void FitPbrCandidateScale(GameObject instance, string name, float? fitTarget = null)
        {
            // Fit in the attachment parent's coordinates. World-space bounds include
            // caller-owned scale/yaw and terrain height, which must survive fitting.
            var parent = instance.transform.parent;
            if (!CandidateBounds(instance, parent, out var bounds)) return;
            float maxAxis = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            float target = fitTarget ?? (name == "GreekWorldMapCity" ? 3.5f
                : name == "OutlookOfTheHorizon" || name == "AgoraOfFates" || name == "AthenaeumOfAges"
                    || name == "SanctuaryOfBeasts" || name == "HouseOfRenewal" || name == "ForgeOfDawn" ? 1.9f
                : name == "FoodResourceNode" || name == "WoodResourceNode"
                    || name == "StoneResourceNode" || name == "GoldResourceNode" ? 1.8f
                : name == "ForsakenShelter" ? 2.2f
                : name == "FrontierFort" ? 3.2f
                : name == "GodbreakerStronghold" ? 6.2f
                : name == "PassGateway" || name == "PassSeal" ? 3.4f
                : name == "PassWallStraight" || name == "PassWallCorner" || name == "PassWallEnd" ? 2.2f
                : name == "ForsakenCampStation" ? 2.4f
                : name == "AllianceSignal" ? 2.2f
                : name == "SupplyBeacon" ? 2.0f
                : name == "TwistingOak" ? 2.4f
                : name == "LimestoneRockCluster" ? 1.6f
                : name == "ProvinceCliffFace" ? 2.8f
                : name == "PitStoneLedge" ? 1.8f
                : name == "RidgeEndRock" ? 1.9f
                : name == "DistinctScreeBoulder" ? 1.5f
                : name == "BrushOliveCluster" ? 1.6f
                : name == "CypressGrove" ? 2.6f
                : name == "PassMouthScree" ? 2.0f
                : name == "DryGrassTuft" ? 1.1f
                : name == "PitFloorSlab" ? 1.7f
                : name == "NorthernPineCluster" ? 2.8f
                : name == "CavernMouth" ? 2.8f
                : name == "RuinColumnPair" ? 2.4f
                : name == "SettlementHut" ? 2.2f
                : name == "HeatherBrushCluster" ? 1.5f
                : name == "FlatStonePlateau" ? 2.0f
                : name == "WatchfireBeacon" ? 2.0f
                : name == "BrokenArchFragment" ? 2.2f
                : name == "CoastalRockStack" ? 1.7f
                : name == "WheatSheafStack" ? 1.4f
                : name == "TimberFencePost" ? 1.2f
                : name == "ClayAmphoraStack" ? 1.3f
                : name == "MarbleBoulderField" ? 1.6f
                : 2.4f);
            if (maxAxis < 1e-5f) return;
            if (maxAxis < target * .7f || maxAxis > target * 1.45f)
                instance.transform.localScale *= target / maxAxis;
            if (CandidateBounds(instance, parent, out bounds))
                instance.transform.localPosition -= Vector3.up * bounds.min.y;
        }
        private static bool CandidateBounds(GameObject instance, Transform parent, out Bounds bounds)
        {
            bounds = new Bounds(); bool found = false;
            foreach (var filter in instance.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.sharedMesh == null) continue;
                var local = filter.sharedMesh.bounds;
                var matrix = parent.worldToLocalMatrix * filter.transform.localToWorldMatrix;
                for (int corner = 0; corner < 8; corner++)
                {
                    var point = matrix.MultiplyPoint3x4(local.center + Vector3.Scale(local.extents,
                        new Vector3((corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1)));
                    if (!found) { bounds = new Bounds(point, Vector3.zero); found = true; }
                    else bounds.Encapsulate(point);
                }
            }
            return found;
        }
        private Material PbrCandidateMaterial(string name)
        {
            if (pbrCandidateMaterials.TryGetValue(name, out var existing)) return existing;
            string folder = "Art/Candidates/" + name + "/" + name;
            var albedo = Resources.Load<Texture2D>(folder + "_Albedo");
            var normal = Resources.Load<Texture2D>(folder + "_Normal");
            var metallicSmoothness = Resources.Load<Texture2D>(folder + "_MetallicSmoothness");
            var shader = Shader.Find("Standard");
            var material = new Material(shader != null ? shader : Shader.Find("Diffuse")) { name = name + " · Meshy PBR" };
            // Keep albedo tint neutral so Meshy basecolor reads like the source viewer.
            material.color = Color.white;
            if (albedo != null) material.mainTexture = albedo;
            if (normal != null)
            {
                material.SetTexture("_BumpMap", normal);
                material.EnableKeyword("_NORMALMAP");
                // Meshy normals are often strong for map-scale orthographic lighting; tame streaking.
                material.SetFloat("_BumpScale", 0.62f);
            }
            // Kingdom map lighting has little IBL versus Meshy's viewer. Full GlossMapScale=1
            // washes stone/timber into plastic highlights; stay below Captain body (.42) for map kits.
            float gloss = CandidateGlossScale(name);
            // These are fallback scalars, not texture multipliers in Standard. Keep
            // untextured variants matte if a platform lacks the mapped shader variant.
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Glossiness", gloss * 0.35f);
            if (metallicSmoothness != null)
            {
                material.SetTexture("_MetallicGlossMap", metallicSmoothness);
                material.EnableKeyword("_METALLICGLOSSMAP");
                material.SetFloat("_GlossMapScale", gloss);
            }
            else
            {
                material.SetFloat("_Metallic", 0f);
                material.SetFloat("_Glossiness", gloss * 0.35f);
            }
            if (name == "TwistingOak" || name == "BrushOliveCluster" || name == "CypressGrove" || name == "DryGrassTuft"
                || name == "NorthernPineCluster" || name == "HeatherBrushCluster")
            {
                // Bark and leaves are dielectrics. The generated kit packs a metalness
                // channel even on foliage; using it turns the canopy into reflective foil.
                material.SetTexture("_MetallicGlossMap", null);
                material.DisableKeyword("_METALLICGLOSSMAP");
                material.SetFloat("_Metallic", 0f);
                material.SetFloat("_Glossiness", 0.10f);
                // Soft foliage lift beside the painted civic palette — keep albedo readable.
                material.color = name == "CypressGrove" ? new Color(.86f, .90f, .84f)
                    : name == "NorthernPineCluster" ? new Color(.84f, .90f, .86f)
                    : name == "HeatherBrushCluster" ? new Color(.92f, .88f, .94f)
                    : name == "DryGrassTuft" ? new Color(.94f, .92f, .82f)
                    : new Color(.90f, .94f, .88f);
            }
            pbrCandidateMaterials[name] = material;
            return material;
        }
        /// <summary>
        /// Effective smoothness multiplier for Meshy candidates under kingdom-map lighting.
        /// Metal accents stay a bit livelier; foliage and earth stay matte.
        /// </summary>
        private static float CandidateGlossScale(string name)
        {
            if (name == "TwistingOak" || name == "BrushOliveCluster" || name == "CypressGrove" || name == "DryGrassTuft"
                || name == "NorthernPineCluster" || name == "HeatherBrushCluster" || name == "WheatSheafStack")
                return 0.16f;
            if (name == "AllianceSignal" || name == "WatchfireBeacon" || name == "SupplyBeacon"
                || name == "GoldResourceNode" || name == "ClayAmphoraStack")
                return 0.40f;
            if (name == "FoodResourceNode" || name == "WoodResourceNode" || name == "StoneResourceNode")
                return 0.28f;
            // Landmarks, rocks, walls, ruins, camps — matte stone/timber under kingdom sun.
            return 0.28f;
        }
        public void EnvironmentModel(Transform parent, string model, Vector3 position, float scale, Color tint, float yaw)
        {
            var root = new GameObject(model).transform; root.SetParent(parent, false); root.localPosition = position; root.localScale = Vector3.one * scale; root.localRotation = Quaternion.Euler(0, yaw, 0);
            // Live paths: WorldView.Environment OakTree clusters → RealmOak / PainterTree; WorldView.Relief BorderRock → Sculpt.
            // Meshy candidates keep PBR (no role-tint); parent scale/yaw/density stay caller-owned.
            if (model == "OakTree" && UseMeshyTwistingOak && ImportedPbrCandidate(root, "TwistingOak")) return;
            if(model=="OakTree"&&Imported(root,"RealmOak"+(Mathf.Abs(Mathf.RoundToInt(yaw))%2+1),tint))return;
            if (model == "PineTree" && ImportedPbrCandidate(root, "NorthernPineCluster", 2.8f)) return;
            if(model=="OakTree"||model=="PineTree"){PainterTree(root,model=="PineTree",tint,Mathf.Abs(Mathf.RoundToInt(yaw))%4);return;}
            if (model == "BorderRock")
            {
                if (UseMeshyLimestoneRocks && ImportedPbrCandidate(root, "LimestoneRockCluster")) return;
                Sculpt(root, "rock" + (Mathf.Abs(Mathf.RoundToInt(yaw)) % 3), Vector3.zero, Vector3.one, tint);
                return;
            }
            // Sparse terrain kits: pit rims, pass mouths, and meadow brush. Mass BorderRock stays off Meshy by default.
            if (model == "PitLedge" && ImportedPbrCandidate(root, "PitStoneLedge", 1.8f)) return;
            if (model == "RidgeRock" && ImportedPbrCandidate(root, "RidgeEndRock", 1.9f)) return;
            if (model == "ScreeBoulder" && ImportedPbrCandidate(root, "DistinctScreeBoulder", 1.5f)) return;
            if (model == "PassScree" && ImportedPbrCandidate(root, "PassMouthScree", 2.0f)) return;
            if (model == "PitFloor" && ImportedPbrCandidate(root, "PitFloorSlab", 1.7f)) return;
            if (model == "OliveBrush" && ImportedPbrCandidate(root, "BrushOliveCluster", 1.6f)) return;
            if (model == "DryGrass" && ImportedPbrCandidate(root, "DryGrassTuft", 1.1f)) return;
            if (model == "HeatherBrush" && ImportedPbrCandidate(root, "HeatherBrushCluster", 1.5f)) return;
            if (model == "StonePlateau" && ImportedPbrCandidate(root, "FlatStonePlateau", 2.0f)) return;
            if (model == "CoastalRock" && ImportedPbrCandidate(root, "CoastalRockStack", 1.7f)) return;
            if (model == "MarbleBoulder" && ImportedPbrCandidate(root, "MarbleBoulderField", 1.6f)) return;
            if (model == "CypressGrove" && ImportedPbrCandidate(root, "CypressGrove", 2.6f)) return;
            // Sparse kingdom accents: food clearing rims, fence/settlement edges, settlement/trade pads.
            if (model == "WheatSheafStack" && ImportedPbrCandidate(root, "WheatSheafStack", 1.4f)) return;
            if (model == "TimberFencePost" && ImportedPbrCandidate(root, "TimberFencePost", 1.2f)) return;
            if (model == "ClayAmphoraStack" && ImportedPbrCandidate(root, "ClayAmphoraStack", 1.3f)) return;
            if (model == "WheatSheafStack" || model == "TimberFencePost" || model == "ClayAmphoraStack")
            {
                if (model == "ClayAmphoraStack") Vessel(root, Vector3.zero, .42f, new Color(.66f, .43f, .24f));
                else Pillar(root, 0, .35f, 0, model == "TimberFencePost" ? .08f : .18f, model == "TimberFencePost" ? .7f : .55f, timber);
                return;
            }
            if (model == "PitLedge" || model == "RidgeRock" || model == "ScreeBoulder" || model == "PassScree" || model == "PitFloor")
            {
                Sculpt(root, "rock" + (Mathf.Abs(Mathf.RoundToInt(yaw)) % 3), Vector3.zero, Vector3.one, tint);
                return;
            }
            if (model == "OliveBrush" || model == "DryGrass" || model == "HeatherBrush") { Meadow(root, Vector3.zero, Mathf.Abs(Mathf.RoundToInt(yaw)), 1f, tint); return; }
            if (model == "StonePlateau" || model == "CoastalRock" || model == "MarbleBoulder")
            {
                Sculpt(root, "rock" + (Mathf.Abs(Mathf.RoundToInt(yaw)) % 3), Vector3.zero, Vector3.one, tint);
                return;
            }
            if (model == "CypressGrove") { PainterTree(root, true, tint, Mathf.Abs(Mathf.RoundToInt(yaw)) % 4); return; }
            if (!Imported(root, model, tint))
            {
                if (model == "BorderRock") Shape(root, PrimitiveType.Sphere, new Vector3(0, 0.7f, 0), new Vector3(2, 1.4f, 1.5f), tint);
                else { Pillar(root, 0, 0.6f, 0, 0.2f, 1.2f, timber); Ball(root, 0, 1.7f, 0, 1.5f, 1.8f, 1.5f, tint); }
            }
        }
        public void BatchEnvironment(Transform root)
        {
            if (root == null) return;
            // A local culling budget, not a reference-game value. Material-only batches
            // span the whole 256-unit kingdom and remain visible when most trees do not.
            const float cellSize = 32f;
            const string batchName = "Batched kingdom scenery";
            var groups = new Dictionary<(Material material, Vector2Int cell, MeshTopology topology), List<(MeshRenderer source, List<CombineInstance> instances)>>();
            var originals = new List<MeshRenderer>();
            bool SameState(MeshRenderer a, MeshRenderer b) =>
                a.gameObject.layer == b.gameObject.layer && a.gameObject.isStatic == b.gameObject.isStatic
                && a.shadowCastingMode == b.shadowCastingMode && a.receiveShadows == b.receiveShadows
                && a.renderingLayerMask == b.renderingLayerMask && a.rendererPriority == b.rendererPriority
                && a.sortingLayerID == b.sortingLayerID && a.sortingOrder == b.sortingOrder
                && a.allowOcclusionWhenDynamic == b.allowOcclusionWhenDynamic
                && a.motionVectorGenerationMode == b.motionVectorGenerationMode
                && a.lightProbeUsage == b.lightProbeUsage && a.reflectionProbeUsage == b.reflectionProbeUsage
                && a.probeAnchor == b.probeAnchor && a.lightProbeProxyVolumeOverride == b.lightProbeProxyVolumeOverride
                && a.staticShadowCaster == b.staticShadowCaster
#if UNITY_EDITOR
                && a.receiveGI == b.receiveGI
#endif
                ;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                var renderer = filter.GetComponent<MeshRenderer>();
                var mesh = filter.sharedMesh;
                if (renderer == null || !renderer.enabled || renderer.forceRenderingOff || !renderer.gameObject.activeInHierarchy
                    || mesh == null || !mesh.isReadable || renderer.isPartOfStaticBatch) continue;
                // Originals stay disabled after batching; generated replacements must
                // also be ignored if the same root is visited again or receives new art.
                if (mesh.name == batchName && authoredMeshes.Contains(mesh)) continue;
                // Keep features with per-renderer data or visibility on their original
                // renderer rather than silently flattening their lighting/LOD/overrides.
                if (renderer.HasPropertyBlock() || renderer.additionalVertexStreams != null || renderer.GetComponentInParent<LODGroup>() != null
                    || renderer.lightmapIndex >= 0 && renderer.lightmapIndex < 0xfffe
                    || renderer.realtimeLightmapIndex >= 0 && renderer.realtimeLightmapIndex < 0xfffe) continue;
                var source = renderer.sharedMaterials;
                if (source.Length != mesh.subMeshCount || source.Length == 0) continue;
                bool compatible = true;
                foreach (var material in source)
                    if (material == null || material.renderQueue >= (int)UnityEngine.Rendering.RenderQueue.Transparent) { compatible = false; break; }
                var matrix = root.worldToLocalMatrix * filter.transform.localToWorldMatrix;
                // Mirrored instances need individual winding/culling treatment.
                if (!compatible || matrix.determinant <= 0f) continue;
                var center = renderer.bounds.center;
                var cell = new Vector2Int(Mathf.FloorToInt(center.x / cellSize), Mathf.FloorToInt(center.z / cellSize));
                for (int i = 0; i < source.Length; i++)
                {
                    var key = (source[i], cell, mesh.GetTopology(i));
                    if (!groups.TryGetValue(key, out var states)) groups[key] = states = new List<(MeshRenderer source, List<CombineInstance> instances)>();
                    int state = states.FindIndex(batch => SameState(batch.source, renderer));
                    if (state < 0) { state = states.Count; states.Add((renderer, new List<CombineInstance>())); }
                    states[state].instances.Add(new CombineInstance { mesh = mesh, subMeshIndex = i, transform = matrix });
                }
                originals.Add(renderer);
            }
            var combinedMeshes = new List<Mesh>();
            var replacements = new List<GameObject>();
            try
            {
                foreach (var group in groups) foreach (var state in group.Value)
                {
                    var mesh = new Mesh { name = batchName, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                    combinedMeshes.Add(mesh);
                    mesh.CombineMeshes(state.instances.ToArray(), true, true, false);
                    mesh.RecalculateBounds();
                    var obj = new GameObject(batchName + " · " + group.Key.cell.x + "," + group.Key.cell.y);
                    replacements.Add(obj); obj.transform.SetParent(root, false);
                    obj.layer = state.source.gameObject.layer; obj.isStatic = state.source.gameObject.isStatic;
                    obj.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var renderer = obj.AddComponent<MeshRenderer>(); renderer.sharedMaterial = group.Key.material;
                    renderer.shadowCastingMode = state.source.shadowCastingMode; renderer.receiveShadows = state.source.receiveShadows;
                    renderer.renderingLayerMask = state.source.renderingLayerMask; renderer.rendererPriority = state.source.rendererPriority;
                    renderer.sortingLayerID = state.source.sortingLayerID; renderer.sortingOrder = state.source.sortingOrder;
                    renderer.allowOcclusionWhenDynamic = state.source.allowOcclusionWhenDynamic;
                    renderer.motionVectorGenerationMode = state.source.motionVectorGenerationMode;
                    renderer.lightProbeUsage = state.source.lightProbeUsage; renderer.reflectionProbeUsage = state.source.reflectionProbeUsage;
                    renderer.probeAnchor = state.source.probeAnchor; renderer.lightProbeProxyVolumeOverride = state.source.lightProbeProxyVolumeOverride;
                    renderer.staticShadowCaster = state.source.staticShadowCaster;
#if UNITY_EDITOR
                    // This authoring setting is stripped from the player API.
                    renderer.receiveGI = state.source.receiveGI;
#endif
                }
            }
            catch
            {
                foreach (var obj in replacements) Object.Destroy(obj);
                foreach (var mesh in combinedMeshes) Object.Destroy(mesh);
                throw;
            }
            authoredMeshes.AddRange(combinedMeshes);
            // Only renderer visibility changes; source transforms and colliders survive.
            foreach (var renderer in originals) renderer.enabled = false;
        }
    }
}
