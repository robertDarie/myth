using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Batch review for Greek city Meshy PBR district kits (Outlook import path).
    /// Wave 1: -executeMethod ThronesOfMyth.Editor.MeshyCityDistrictReview.ValidateAgoraAndAthenaeum
    /// Wave 2: -executeMethod ThronesOfMyth.Editor.MeshyCityDistrictReview.ValidateSanctuaryInfirmaryForge
    /// </summary>
    public static class MeshyCityDistrictReview
    {
        private const string ReportFolder = "work/meshy-city-district-review";

        [Serializable]
        private sealed class Check
        {
            public string name;
            public bool passed;
            public string detail;
        }

        [Serializable]
        private sealed class Report
        {
            public string unityVersion;
            public string wave;
            public bool success;
            public string[] screenshots;
            public Check[] checks;
            public string[] interactiveHandoff;
        }

        private readonly struct BuildingSpec
        {
            public readonly string BuildingId;
            public readonly string Candidate;
            public readonly Vector3 Plot;
            public BuildingSpec(string buildingId, string candidate, Vector3 plot)
            {
                BuildingId = buildingId;
                Candidate = candidate;
                Plot = plot;
            }
        }

        [MenuItem("Thrones of Myth/Art Review/Validate Agora + Athenaeum")]
        public static void ValidateAgoraAndAthenaeum()
        {
            Run("agora-athenaeum", new[]
            {
                new BuildingSpec("market", "AgoraOfFates", new Vector3(0f, 0f, 5.5f)),
                new BuildingSpec("academy", "AthenaeumOfAges", new Vector3(2.8f, 0f, 2.8f))
            });
        }

        [MenuItem("Thrones of Myth/Art Review/Validate Sanctuary + Infirmary + Forge")]
        public static void ValidateSanctuaryInfirmaryForge()
        {
            Run("sanctuary-infirmary-forge", new[]
            {
                new BuildingSpec("menagerie", "SanctuaryOfBeasts", new Vector3(2.8f, 0f, -2.8f)),
                new BuildingSpec("infirmary", "HouseOfRenewal", new Vector3(-2.8f, 0f, -5.5f)),
                new BuildingSpec("forge", "ForgeOfDawn", new Vector3(5.5f, 0f, 3.8f))
            });
        }

        private static void Run(string wave, BuildingSpec[] buildings)
        {
            if (EditorApplication.isPlaying)
                throw new InvalidOperationException("Stop Play mode before Meshy city district review.");

            AssetDatabase.Refresh();
            var checks = new List<Check>();
            var shots = new List<string>();
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../..", ReportFolder));
            Directory.CreateDirectory(outDir);

            try
            {
                WorldArtFactory.ReviewGreekWorldMapCity = false;
                foreach (var building in buildings)
                {
                    EnsureCandidateImport(building.Candidate, checks);
                    CaptureDistrict(building, outDir, shots, checks);
                }
                VerifyDefaults(checks);
            }
            finally
            {
                WorldArtFactory.ReviewGreekWorldMapCity = false;
            }

            bool success = checks.TrueForAll(c => c.passed);
            var handoff = new List<string>();
            foreach (var building in buildings)
            {
                handoff.Add("Play mode: select " + building.Candidate + " (" + building.BuildingId + ") and confirm the building panel opens for id=" + building.BuildingId + ".");
                handoff.Add("Play mode: queue a " + building.BuildingId + " upgrade and confirm scaffold/crane overlays still parent to District · " + building.BuildingId + ".");
                handoff.Add("Play mode: click the district collider and confirm CityBuildingMarker.id remains " + building.BuildingId + ".");
            }
            handoff.Add("Play mode: confirm Citadel district still loads GreekCitadel1 and world-map City() still uses GreekCitadel1 by default.");

            var report = new Report
            {
                unityVersion = Application.unityVersion,
                wave = wave,
                success = success,
                screenshots = shots.ToArray(),
                checks = checks.ToArray(),
                interactiveHandoff = handoff.ToArray()
            };
            File.WriteAllText(Path.Combine(outDir, wave + ".json"), JsonUtility.ToJson(report, true));
            var summary = new StringBuilder();
            summary.AppendLine(success ? "MESHY_CITY_DISTRICT_PASS" : "MESHY_CITY_DISTRICT_FAIL");
            summary.AppendLine("wave\t" + wave);
            foreach (var check in checks)
                summary.AppendLine((check.passed ? "PASS" : "FAIL") + "\t" + check.name + "\t" + check.detail);
            File.WriteAllText(Path.Combine(outDir, wave + ".txt"), summary.ToString());
            Debug.Log(summary.ToString());
            if (!success) throw new InvalidOperationException("Meshy city district review failed. See " + outDir);
        }

        private static void Add(List<Check> checks, string name, bool passed, string detail) =>
            checks.Add(new Check { name = name, passed = passed, detail = detail ?? "" });

        private static void EnsureCandidateImport(string stem, List<Check> checks)
        {
            string folder = "Assets/ThronesOfMyth/Resources/Art/Candidates/" + stem;
            string fbx = folder + "/" + stem + ".fbx";
            string albedo = folder + "/" + stem + "_Albedo.png";
            string normal = folder + "/" + stem + "_Normal.png";
            string ms = folder + "/" + stem + "_MetallicSmoothness.png";
            Add(checks, stem + " FBX present", File.Exists(fbx), fbx);
            Add(checks, stem + " maps present", File.Exists(albedo) && File.Exists(normal) && File.Exists(ms), folder);
            foreach (var path in new[] { albedo, normal, ms, fbx })
            {
                if (File.Exists(path))
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            var albedoImp = AssetImporter.GetAtPath(albedo) as TextureImporter;
            var normalImp = AssetImporter.GetAtPath(normal) as TextureImporter;
            var msImp = AssetImporter.GetAtPath(ms) as TextureImporter;
            Add(checks, stem + " Albedo Texture2D",
                albedoImp != null && albedoImp.textureShape == TextureImporterShape.Texture2D && albedoImp.sRGBTexture, albedo);
            Add(checks, stem + " Normal map type",
                normalImp != null && normalImp.textureType == TextureImporterType.NormalMap
                && normalImp.textureShape == TextureImporterShape.Texture2D, normal);
            Add(checks, stem + " MetallicSmoothness linear+alpha",
                msImp != null && !msImp.sRGBTexture && msImp.alphaSource == TextureImporterAlphaSource.FromInput
                && msImp.textureShape == TextureImporterShape.Texture2D, ms);
        }

        private static void CaptureDistrict(BuildingSpec building, string outDir, List<string> shots, List<Check> checks)
        {
            var art = new WorldArtFactory();
            var stage = new GameObject("District review · " + building.BuildingId);
            Camera camera = null;
            Light sun = null;
            try
            {
                var district = art.Institution(stage.transform, building.BuildingId, "greek", 1, MythInterfaceTheme.Teal);
                district.localPosition = building.Plot;
                Add(checks, building.BuildingId + " district root id",
                    district.name == "District · " + building.BuildingId, district.name);

                bool loaded = false;
                MeshRenderer pbrRenderer = null;
                foreach (var t in district.GetComponentsInChildren<Transform>())
                {
                    if (t.name.IndexOf(building.Candidate, StringComparison.Ordinal) < 0) continue;
                    loaded = true;
                    pbrRenderer = t.GetComponentInChildren<MeshRenderer>();
                    if (pbrRenderer != null) break;
                }
                Add(checks, building.BuildingId + " loads " + building.Candidate, loaded, district.name);

                var bounds = BoundsOf(district);
                Add(checks, building.BuildingId + " plot footprint",
                    bounds.size.x < 3.2f && bounds.size.z < 3.2f && bounds.size.y < 4.5f && bounds.size.y > 0.35f,
                    bounds.size.ToString());
                Add(checks, building.BuildingId + " ground contact",
                    bounds.min.y > -0.4f && bounds.min.y < 0.45f,
                    "min.y=" + bounds.min.y.ToString("0.###"));

                var mat = pbrRenderer != null ? pbrRenderer.sharedMaterial : null;
                if (mat == null)
                {
                    foreach (var renderer in district.GetComponentsInChildren<MeshRenderer>())
                    {
                        if (renderer.sharedMaterial != null &&
                            renderer.sharedMaterial.name.IndexOf("Meshy PBR", StringComparison.Ordinal) >= 0)
                        {
                            mat = renderer.sharedMaterial;
                            break;
                        }
                    }
                }
                Add(checks, building.BuildingId + " PBR MetallicGlossMap",
                    mat != null && mat.HasProperty("_MetallicGlossMap") && mat.GetTexture("_MetallicGlossMap") != null,
                    mat != null ? mat.name : "null");
                Add(checks, building.BuildingId + " PBR albedo bound",
                    mat != null && mat.mainTexture != null && mat.mainTexture.name.IndexOf(building.Candidate, StringComparison.Ordinal) >= 0,
                    mat != null && mat.mainTexture != null ? mat.mainTexture.name : "no mainTex");
                Add(checks, building.BuildingId + " not role-tint MythBrushwork",
                    mat != null && mat.mainTexture != null && mat.mainTexture.name.IndexOf("MythBrushwork", StringComparison.Ordinal) < 0,
                    mat != null && mat.mainTexture != null ? mat.mainTexture.name : "no mainTex");

                // Mirror CityDiorama collider attachment on the district root.
                var marker = district.gameObject.AddComponent<CityBuildingMarker>();
                marker.id = building.BuildingId;
                var collider = district.gameObject.AddComponent<BoxCollider>();
                collider.center = new Vector3(0f, 0.7f, 0f);
                collider.size = new Vector3(1.6f, 1.8f, 1.5f);
                Add(checks, building.BuildingId + " marker+collider on district root",
                    marker.id == building.BuildingId && collider != null, marker.id);

                camera = CreateReviewCamera(new Vector3(4.5f, 5.5f, -5.5f), district.position + Vector3.up * 0.45f, 1.9f);
                sun = CreateSun();
                string shot = Path.Combine(outDir, building.BuildingId + "-" + building.Candidate + ".png");
                CaptureCamera(camera, shot, 1400, 900);
                shots.Add(shot);
                Add(checks, building.BuildingId + " screenshot", File.Exists(shot), shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static void VerifyDefaults(List<Check> checks)
        {
            WorldArtFactory.ReviewGreekWorldMapCity = false;
            var art = new WorldArtFactory();
            var stage = new GameObject("Defaults check");
            try
            {
                var citadel = art.Institution(stage.transform, "citadel", "greek", 1, MythInterfaceTheme.Teal);
                bool liveCitadel = false;
                foreach (var t in citadel.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekCitadel1", StringComparison.Ordinal) >= 0) liveCitadel = true;
                Add(checks, "Gameplay citadel still GreekCitadel1", liveCitadel, citadel.name);

                var map = art.Build(stage.transform, "city", "greek", MythInterfaceTheme.Teal, 1);
                bool mapLive = false;
                foreach (var t in map.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekCitadel1", StringComparison.Ordinal) >= 0) mapLive = true;
                Add(checks, "Default City() still GreekCitadel1", mapLive, map.name);
                Add(checks, "ReviewGreekWorldMapCity stays false",
                    WorldArtFactory.ReviewGreekWorldMapCity == false, WorldArtFactory.ReviewGreekWorldMapCity.ToString());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static Bounds BoundsOf(Transform root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(root.position, Vector3.zero);
            var bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        private static Camera CreateReviewCamera(Vector3 localOffset, Vector3 lookAt, float orthoSize)
        {
            var go = new GameObject("Meshy district review camera");
            var camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = orthoSize;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 80f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.10f, 0.17f, 0.21f);
            camera.transform.position = lookAt + localOffset;
            camera.transform.LookAt(lookAt);
            return camera;
        }

        private static Light CreateSun()
        {
            var go = new GameObject("Meshy district review sun");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            go.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
            return light;
        }

        private static void CaptureCamera(Camera camera, string path, int width, int height)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                throw new InvalidOperationException("PNG capture needs a graphics-enabled Unity batch (omit -nographics).");
            var target = new RenderTexture(width, height, 24);
            var previous = camera.targetTexture;
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
            camera.targetTexture = previous;
            RenderTexture.active = null;
            target.Release();
            UnityEngine.Object.DestroyImmediate(image);
        }
    }
}
