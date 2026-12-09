using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ThronesOfMyth.Editor
{
    // Executed by the actual Unity Editor. Portable contracts cannot prove mesh
    // combination, importer state, or JsonUtility's finite serialization graph.
    public static class PremiumPolishReview
    {
        [Serializable] private sealed class Source { public string path, sha256; }
        [Serializable] private sealed class Check { public string name; public bool passed = true; }
        [Serializable] private sealed class Scalar { public string path, value; }
        [Serializable] private sealed class Fixture { public string[] wireFields; public Scalar[] scalarExpectations; public WorldSnapshot snapshot; }
        [Serializable] private sealed class Evidence
        {
            public bool success = true;
            public string unityVersion, utc;
            public string testedScope = "Actual Unity JsonUtility, Mesh.CombineMeshes, renderer state, geometry, and texture importer assertions.";
            public string limitations = "Not native input, visual quality scoring, Android/device QA, frame-time measurement, shadow-distance execution, or city RenderTexture MSAA execution.";
            public Source[] sources;
            public Check[] checks;
            public int dtoFieldCount, meshTrianglesBefore, meshTrianglesAfter, combinedRenderers, unsafeOriginalsRetained;
        }
        private static readonly string[] Inputs = {
            "client/Assets/ThronesOfMyth/Scripts/CityDiorama.cs",
            "client/Assets/ThronesOfMyth/Scripts/MythHudIcons.cs",
            "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.ReferenceHud.cs",
            "client/Assets/ThronesOfMyth/Scripts/WorldArtFactory.Environment.cs",
            "client/Assets/ThronesOfMyth/Scripts/WorldArtFactory.cs",
            "client/Assets/ThronesOfMyth/Scripts/WorldModels.cs",
            "client/Assets/ThronesOfMyth/Scripts/WorldView.Environment.cs",
            "client/Assets/ThronesOfMyth/Scripts/VisualPerformanceRecorder.cs",
            "client/Assets/ThronesOfMyth/Scripts/CaptainPresentation.cs",
            "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.Interface.cs",
            "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.CityExperience.cs",
            "client/Assets/ThronesOfMyth/Scripts/PrototypeClient.ReferenceMarch.cs",
            "client/Assets/ThronesOfMyth/Scripts/FormMarchCapture.cs",
            "client/Assets/ThronesOfMyth/Editor/MythArtImporter.cs",
            "client/Assets/ThronesOfMyth/Editor/MythPbrVariantAssets.cs",
            "client/Assets/ThronesOfMyth/Resources/Art/WorldPbrVariants.mat",
            "client/Assets/ThronesOfMyth/Resources/Art/WorldNormalVariants.mat",
            "client/Assets/ThronesOfMyth/Editor/PremiumPolishReview.cs",
            "scripts/generate_premium_polish_fixture.mjs",
            "docs/qa/evidence/premium-polish-20261206/home-formation-fixture.json",
            "server/world.mjs"
        };
        private const string Folder = "docs/qa/evidence/premium-polish-20261206";
        private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        private static void Passed(List<Check> checks, string name) { checks.Add(new Check { name = name }); }

        public static void ValidateAndBuildClient()
        {
            Validate();
            CombinedIntegrationReview.Validate();
            WindowsPlaytestBuilder.BuildClientOnlyFromCommandLine();
            // Building may normalize newly created material assets on disk. Bind
            // the final evidence to the persisted state that will be committed.
            Validate();
        }

        public static void Validate()
        {
            string repository = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
            string output = Path.Combine(repository, Folder, "unity-review.json");
            // A failed run cannot leave an older successful report in place.
            if (File.Exists(output)) File.Delete(output);
            var evidence = new Evidence { unityVersion = Application.unityVersion, utc = DateTime.UtcNow.ToString("o") };
            var checks = new List<Check>();
            var variantAnchor = MythPbrVariantAssets.Ensure();
            Require(Resources.Load<Material>("Art/WorldPbrVariants") == variantAnchor && variantAnchor.shader.name == "Standard"
                && variantAnchor.IsKeywordEnabled("_NORMALMAP") && variantAnchor.IsKeywordEnabled("_METALLICGLOSSMAP"), "Runtime PBR variant anchor is not preserved in Resources");
            var normalVariantAnchor = Resources.Load<Material>("Art/WorldNormalVariants");
            Require(normalVariantAnchor != null && normalVariantAnchor.shader.name == "Standard" && normalVariantAnchor.IsKeywordEnabled("_NORMALMAP")
                && !normalVariantAnchor.IsKeywordEnabled("_METALLICGLOSSMAP"), "Normal-only PBR variant anchor is not preserved in Resources");
            Passed(checks, "world-pbr-shader-variants-preserved");
            ValidateDto(repository, evidence, checks);
            ValidatePreviewIsolation(checks);
            ValidateScenery(evidence, checks);
            ValidateSampling(checks);
            evidence.checks = checks.ToArray();
            evidence.sources = Inputs.Select(path => new Source { path = path, sha256 = HashText(Path.Combine(repository, path)) }).ToArray();
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            File.WriteAllText(output, JsonUtility.ToJson(evidence, true) + "\n", new UTF8Encoding(false));
            Debug.Log("PASS premium polish actual Unity DTO, geometry, renderer, and sampling review; native input/performance remain independent.");
        }

        private static string HashText(string path)
        {
            string text = File.ReadAllText(path).TrimStart('\ufeff').Replace("\r\n", "\n");
            using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-", "").ToLowerInvariant();
        }

        private static object At(object value, string path)
        {
            foreach (string segment in path.Split('.'))
            {
                if (value is Array array) value = array.GetValue(int.Parse(segment, CultureInfo.InvariantCulture));
                else value = value.GetType().GetField(segment, BindingFlags.Public | BindingFlags.Instance).GetValue(value);
            }
            return value;
        }
        private static void CheckScalars(object value, Scalar[] expected)
        {
            foreach (var scalar in expected)
            {
                object actual = At(value, scalar.path);
                string text = actual is bool flag ? flag.ToString().ToLowerInvariant() : Convert.ToString(actual, CultureInfo.InvariantCulture);
                Require(text == scalar.value, "DTO scalar lost or changed: " + scalar.path + " expected " + scalar.value + " actual " + text);
            }
        }
        private static void ValidateDto(string repository, Evidence evidence, List<Check> checks)
        {
            string json = File.ReadAllText(Path.Combine(repository, Folder, "home-formation-fixture.json"));
            var fields = typeof(HomeFormationData).GetFields(BindingFlags.Public | BindingFlags.Instance);
            var messages = new List<string>();
            Application.LogCallback onLog = (message, stack, type) => { if (type == LogType.Warning || type == LogType.Error || type == LogType.Exception || type == LogType.Assert) messages.Add(message); };
            Fixture fixture;
            HomeFormationData roundtrip;
            Application.logMessageReceived += onLog;
            try
            {
                fixture = JsonUtility.FromJson<Fixture>(json);
                Require(fixture?.snapshot?.players?.Length == 1 && fixture.snapshot.players[0].homeFormations?.Length == 1, "Synthetic world snapshot failed to deserialize its home formation");
                var leaf = fixture.snapshot.players[0].homeFormations[0];
                roundtrip = JsonUtility.FromJson<HomeFormationData>(JsonUtility.ToJson(leaf));
                // Also serialize/parse the containing city graph that used to recurse.
                var worldRoundtrip = JsonUtility.FromJson<WorldSnapshot>(JsonUtility.ToJson(fixture.snapshot));
                Require(worldRoundtrip.players[0].homeFormations.Length == 1, "World DTO roundtrip lost home formations");
                CheckScalars(worldRoundtrip.players[0].homeFormations[0], fixture.scalarExpectations);
            }
            finally { Application.logMessageReceived -= onLog; }
            Require(messages.Count == 0, "JsonUtility warning/error: " + string.Join(" | ", messages));
            Passed(checks, "dto-no-recursive-serialization-warning");
            Require(fields.Select(field => field.Name).OrderBy(name => name, StringComparer.Ordinal).SequenceEqual(fixture.wireFields), "HomeFormationData differs from live armySnapshot fields; regenerate/verify fixture first");
            Require(!fields.Any(field => field.FieldType == typeof(ArmyData) || field.FieldType == typeof(ArmyData[]) || field.FieldType == typeof(HomeFormationData) || field.FieldType == typeof(HomeFormationData[])), "Home formation wire graph became recursive");
            evidence.dtoFieldCount = fields.Length;
            Passed(checks, "dto-wire-field-set");
            var original = fixture.snapshot.players[0].homeFormations[0];
            CheckScalars(original, fixture.scalarExpectations);
            CheckScalars(roundtrip, fixture.scalarExpectations);
            Passed(checks, "dto-roundtrip-all-fields");
            var converted = original.ToArmyData();
            CheckScalars(converted, fixture.scalarExpectations);
            Require(!ReferenceEquals(converted.cargo, original.cargo) && !ReferenceEquals(converted.units, original.units) && !ReferenceEquals(converted.route, original.route) && !ReferenceEquals(converted.route[0], original.route[0]), "View conversion aliases mutable wire data");
            converted.cargo.food = -1; converted.units.titanInfantry = -2; converted.route[0].x = -3;
            CheckScalars(original, fixture.scalarExpectations);
            Passed(checks, "dto-conversion-and-copy-isolation");
        }

        private static Mesh MakeMesh()
        {
            var mesh = new Mesh { name = "Public synthetic two-material scenery" };
            mesh.vertices = new[] { new Vector3(-1, 0, -1), new Vector3(-1, .2f, 1), new Vector3(1, .1f, 1), new Vector3(1, 0, -1) };
            mesh.normals = Enumerable.Repeat(Vector3.up, 4).ToArray();
            mesh.uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right };
            mesh.subMeshCount = 2;
            mesh.SetTriangles(new[] { 0, 1, 2 }, 0); mesh.SetTriangles(new[] { 0, 2, 3 }, 1); mesh.RecalculateBounds();
            return mesh;
        }
        private static MeshRenderer AddMesh(Transform parent, string name, Vector3 position, Mesh mesh, Material[] materials)
        {
            var obj = new GameObject(name); obj.transform.SetParent(parent, false); obj.transform.localPosition = position;
            obj.transform.localRotation = Quaternion.Euler(0, 13, 0); obj.transform.localScale = new Vector3(1.2f, .8f, .9f);
            obj.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = obj.AddComponent<MeshRenderer>(); renderer.sharedMaterials = materials;
            // Explicit unbaked values keep this fixture independent of an open scene's lightmaps.
            renderer.lightmapIndex = -1; renderer.realtimeLightmapIndex = -1;
            obj.AddComponent<BoxCollider>();
            return renderer;
        }
        private static string Point(Vector3 point) => Mathf.RoundToInt(point.x * 1000) + "," + Mathf.RoundToInt(point.y * 1000) + "," + Mathf.RoundToInt(point.z * 1000);
        private static string State(MeshRenderer r) => string.Join("|", r.gameObject.layer, r.gameObject.isStatic, r.shadowCastingMode, r.receiveShadows, r.renderingLayerMask, r.rendererPriority, r.sortingLayerID, r.sortingOrder, r.allowOcclusionWhenDynamic, r.motionVectorGenerationMode, r.lightProbeUsage, r.reflectionProbeUsage, r.receiveGI, r.staticShadowCaster);
        private static List<string> Triangles(IEnumerable<MeshRenderer> renderers)
        {
            var result = new List<string>();
            foreach (var renderer in renderers)
            {
                var mesh = renderer.GetComponent<MeshFilter>().sharedMesh; var vertices = mesh.vertices; var materials = renderer.sharedMaterials;
                for (int sub = 0; sub < mesh.subMeshCount; sub++)
                {
                    int[] indices = mesh.GetTriangles(sub);
                    for (int i = 0; i < indices.Length; i += 3)
                        result.Add(materials[sub].name + "|" + State(renderer) + "|" + Point(renderer.transform.TransformPoint(vertices[indices[i]])) + ";" + Point(renderer.transform.TransformPoint(vertices[indices[i + 1]])) + ";" + Point(renderer.transform.TransformPoint(vertices[indices[i + 2]])));
                }
            }
            result.Sort(StringComparer.Ordinal); return result;
        }
        private static MeshRenderer[] Batches(GameObject root) => root.GetComponentsInChildren<MeshRenderer>().Where(renderer => renderer.enabled && renderer.GetComponent<MeshFilter>().sharedMesh.name == "Batched kingdom scenery").ToArray();
        private static void ValidatePreviewIsolation(List<Check> checks)
        {
            Require(CaptainPresentation.Available,"The real Captain presentation asset is missing");
            var main=Camera.main;int mainMask=main!=null?main.cullingMask:0;
            var city=new CityDiorama();CaptainPresentation captain=null;Material[] captainMaterials=Array.Empty<Material>();
            try
            {
                captain=new CaptainPresentation();
                var cityStage=(GameObject)typeof(CityDiorama).GetField("stage",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(city);
                var captainStage=(GameObject)typeof(CaptainPresentation).GetField("stage",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(captain);
                var cityCamera=cityStage.GetComponentInChildren<Camera>(true);
                var captainCamera=captainStage.GetComponentInChildren<Camera>(true);
                var cityLights=cityStage.GetComponentsInChildren<Light>(true);
                var captainLights=captainStage.GetComponentsInChildren<Light>(true);
                var captainRenderers=captainStage.GetComponentsInChildren<Renderer>(true);
                captainMaterials=captainRenderers.SelectMany(renderer=>renderer.sharedMaterials).Where(material=>material!=null).Distinct().ToArray();
                int cityMask=cityCamera.cullingMask,captainMask=captainCamera.cullingMask;
                Require(cityMask!=0&&captainMask!=0&&(cityMask&captainMask)==0,"City and Captain cameras share a preview layer");
                Require(cityLights.Length>0&&captainLights.Length>0,"Real preview lights were not constructed");
                Require(cityLights.All(light=>light.cullingMask==cityMask&&(light.cullingMask&captainMask)==0),"City lights spill into the Captain portrait");
                Require(captainLights.All(light=>light.cullingMask==captainMask&&(light.cullingMask&cityMask)==0),"Captain lights spill into the city");
                Require(captainRenderers.Length>0&&captainRenderers.All(renderer=>(captainMask&(1<<renderer.gameObject.layer))!=0&&(cityMask&(1<<renderer.gameObject.layer))==0),"Captain geometry shares city visibility");
                city.SetVisible(true);captain.SetVisible(false);
                Require(!captainStage.activeSelf&&captainLights.All(light=>!light.isActiveAndEnabled)&&cityLights.All(light=>light.isActiveAndEnabled),"Hiding the Captain leaves portrait lights active or hides city lights");
                captain.SetVisible(true);city.SetVisible(false);
                Require(captainStage.activeSelf&&captainLights.All(light=>light.isActiveAndEnabled)&&cityLights.All(light=>!light.isActiveAndEnabled),"Captain visibility fails to restore only the portrait stage");
                Require(!cityCamera.enabled&&!captainCamera.enabled,"A preview camera became a continuously rendered world camera");
                Passed(checks,"city-and-captain-preview-isolation");
            }
            finally
            {
                captain?.Dispose();city.Dispose();
                foreach(var material in captainMaterials)UnityEngine.Object.DestroyImmediate(material);
                if(main!=null)main.cullingMask=mainMask;
            }
        }
        private static void ValidateScenery(Evidence evidence, List<Check> checks)
        {
            var root = new GameObject("Premium polish synthetic scenery root");
            var mesh = MakeMesh();
            var materialA = new Material(Shader.Find("Standard")) { name = "Synthetic stone" };
            var materialB = new Material(Shader.Find("Standard")) { name = "Synthetic timber" };
            var transparent = new Material(Shader.Find("Standard")) { name = "Synthetic transparent", renderQueue = 3000 };
            var art = new WorldArtFactory();
            try
            {
                root.transform.position = new Vector3(9, 1, 7); root.transform.rotation = Quaternion.Euler(0, 37, 0); root.transform.localScale = new Vector3(1.1f, .9f, 1.2f);
                var nested = new GameObject("Nested nonuniform transform").transform; nested.SetParent(root.transform, false); nested.localPosition = new Vector3(2, .5f, 2); nested.localRotation = Quaternion.Euler(0, 9, 0); nested.localScale = new Vector3(.9f, 1.2f, 1.1f);
                var materials = new[] { materialA, materialB };
                var a = AddMesh(nested, "Near A", Vector3.zero, mesh, materials);
                var b = AddMesh(nested, "Near B", new Vector3(3, 0, 1), mesh, materials);
                var far = AddMesh(root.transform, "Far cell", new Vector3(128, 0, 128), mesh, materials);
                var state = AddMesh(nested, "Different renderer state", new Vector3(1, 0, 3), mesh, materials);
                state.gameObject.layer = 5; state.shadowCastingMode = ShadowCastingMode.Off; state.receiveShadows = false; state.renderingLayerMask = 7; state.rendererPriority = 3; state.sortingOrder = 4; state.allowOcclusionWhenDynamic = false; state.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; state.lightProbeUsage = LightProbeUsage.Off; state.reflectionProbeUsage = ReflectionProbeUsage.Off;
                var originals = new[] { a, b, far, state };
                var expected = Triangles(originals); evidence.meshTrianglesBefore = expected.Count;
                var unsafeRenderers = new List<MeshRenderer>();
                MeshRenderer Unsafe(string name) { var renderer = AddMesh(root.transform, name, new Vector3(5, 0, 7), mesh, materials); unsafeRenderers.Add(renderer); return renderer; }
                var propertyBlock = Unsafe("Property block"); var block = new MaterialPropertyBlock(); block.SetColor("_Color", Color.red); propertyBlock.SetPropertyBlock(block);
                Unsafe("Transparent").sharedMaterials = new[] { materialA, transparent };
                Unsafe("Mirrored").transform.localScale = new Vector3(-1, 1, 1);
                Unsafe("Singular").transform.localScale = new Vector3(1, 0, 1);
                Unsafe("LOD").gameObject.AddComponent<LODGroup>();
                Unsafe("Additional vertex data").additionalVertexStreams = mesh;
                Unsafe("Mismatched materials").sharedMaterials = new[] { materialA };
                Unsafe("Null material").sharedMaterials = new Material[] { materialA, null };
                Unsafe("Baked lightmap").lightmapIndex = 0;
                var disabled = Unsafe("Disabled"); disabled.enabled = false;
                var forcedOff = Unsafe("Forced off"); forcedOff.forceRenderingOff = true;
                art.BatchEnvironment(root.transform);
                var batches = Batches(root);
                var actual = Triangles(batches); evidence.meshTrianglesAfter = actual.Count;
                Require(expected.SequenceEqual(actual), "Scenery batching changed world-space triangles, winding, materials, or renderer state");
                Require(originals.All(renderer => !renderer.enabled), "Batched source renderer remains visible");
                Passed(checks, "scenery-triangle-material-transform-conservation");
                foreach (var renderer in batches)
                {
                    var combined = renderer.GetComponent<MeshFilter>().sharedMesh;
                    Require(combined.subMeshCount == 1 && renderer.sharedMaterials.Length == 1, "A batch has mismatched material/submesh count");
                    foreach (var vertex in combined.vertices)
                    {
                        var expanded = combined.bounds; expanded.Expand(.002f);
                        Require(expanded.Contains(vertex), "Combined mesh bounds fail to enclose a vertex");
                        var worldBounds = renderer.bounds; worldBounds.Expand(.003f);
                        Require(worldBounds.Contains(renderer.transform.TransformPoint(vertex)), "Renderer bounds fail to enclose transformed geometry");
                    }
                }
                Require(originals.All(renderer => renderer.GetComponent<BoxCollider>() != null && renderer.GetComponent<BoxCollider>().enabled), "Batching removed a source collider");
                Require(batches.Any(renderer => renderer.gameObject.layer == 5 && renderer.shadowCastingMode == ShadowCastingMode.Off && !renderer.receiveShadows), "Distinct render state was flattened");
                Passed(checks, "scenery-bounds-render-state-and-colliders");
                Require(batches.Length >= 6, "Separated cells/materials/render states were collapsed into a world-wide batch");
                int count = batches.Length; art.BatchEnvironment(root.transform);
                Require(Batches(root).Length == count && actual.SequenceEqual(Triangles(Batches(root))), "A second batching pass changed or duplicated existing geometry");
                evidence.combinedRenderers = count;
                Passed(checks, "scenery-local-cells-and-idempotence");
                Require(unsafeRenderers.All(renderer => renderer.enabled == (renderer != disabled)), "Unsupported or disabled source renderer was altered");
                Require(forcedOff.forceRenderingOff && propertyBlock.HasPropertyBlock() && unsafeRenderers.All(renderer => renderer.GetComponent<BoxCollider>() != null), "Unsupported fallback lost source data");
                evidence.unsafeOriginalsRetained = unsafeRenderers.Count;
                Passed(checks, "scenery-unsafe-fallbacks");
            }
            finally
            {
                // Runtime WorldArtFactory.Dispose uses deferred Destroy. This Editor
                // fixture instead destroys only its own meshes immediately.
                var generated = root.GetComponentsInChildren<MeshFilter>(true).Select(filter => filter.sharedMesh).Where(value => value != null && value != mesh).Distinct().ToArray();
                UnityEngine.Object.DestroyImmediate(root);
                foreach (var generatedMesh in generated) UnityEngine.Object.DestroyImmediate(generatedMesh);
                UnityEngine.Object.DestroyImmediate(mesh); UnityEngine.Object.DestroyImmediate(materialA); UnityEngine.Object.DestroyImmediate(materialB); UnityEngine.Object.DestroyImmediate(transparent);
            }
        }
        private static void ValidateSampling(List<Check> checks)
        {
            foreach (string name in new[] { "MythBrushwork", "RoofTiles", "MeadowDetail" })
            {
                string path = "Assets/ThronesOfMyth/Resources/Art/" + name + ".png";
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Require(importer != null && importer.mipmapEnabled && importer.wrapMode == TextureWrapMode.Repeat && importer.filterMode == FilterMode.Trilinear && importer.anisoLevel == 4, name + " world-map sampling is not active");
            }
            Passed(checks, "world-map-texture-sampling");
            foreach (string name in new[] { "CommanderAtlas", "SanctuaryDawn", "LoadingMarch" })
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath("Assets/ThronesOfMyth/Resources/Art/" + name + ".png");
                Require(importer != null && !importer.mipmapEnabled && importer.wrapMode == TextureWrapMode.Clamp && importer.filterMode == FilterMode.Bilinear, name + " interface sampling changed");
            }
            Passed(checks, "interface-texture-sampling-preserved");
        }
    }
}
