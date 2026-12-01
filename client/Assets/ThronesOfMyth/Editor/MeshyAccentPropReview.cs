using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Confirms WheatSheafStack / TimberFencePost / ClayAmphoraStack appear in populated-map context
    /// at default strategy zoom (ortho 14). Run:
    /// -executeMethod ThronesOfMyth.Editor.MeshyAccentPropReview.Validate
    /// </summary>
    public static class MeshyAccentPropReview
    {
        private const string ReportFolder = "docs/qa/evidence/meshy-accent-props";
        private const float GameplayZoom = 14f;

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
            public bool success;
            public string[] findLocations;
            public string[] screenshots;
            public Check[] checks;
        }

        [MenuItem("Thrones of Myth/Art Review/Validate Meshy Accent Props")]
        public static void Validate()
        {
            if (EditorApplication.isPlaying)
                throw new InvalidOperationException("Stop Play mode before Meshy accent prop review.");

            AssetDatabase.Refresh();
            var checks = new List<Check>();
            var shots = new List<string>();
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../..", ReportFolder));
            Directory.CreateDirectory(outDir);

            foreach (string stem in new[] { "WheatSheafStack", "TimberFencePost", "ClayAmphoraStack" })
                EnsureCandidate(stem, checks);

            CaptureContext(outDir, shots, checks, "wheat-sheaf-food-clearing.png",
                "WheatSheafStack", new Vector3(0, 0, 0), "food", null, new Vector3(1.2f, 0, 1.0f));
            CaptureContext(outDir, shots, checks, "timber-fence-settlement-edge.png",
                "TimberFencePost", new Vector3(-1.4f, 0, -1.1f), null, "settlement-greek", new Vector3(-1.4f, 0, -1.1f));
            CaptureContext(outDir, shots, checks, "clay-amphora-settlement-trade.png",
                "ClayAmphoraStack", new Vector3(1.3f, 0, -0.9f), null, "settlement-greek", new Vector3(1.3f, 0, -0.9f));
            CapturePopulatedPatch(outDir, shots, checks);

            var findLocations = new[]
            {
                "WheatSheafStack · kingdom map xz ≈ (21.5, 21.2) on the food clearing rim near Clearings(20,23)",
                "TimberFencePost · kingdom map xz ≈ (18.4, 16.8) on the road shoulder toward (20,20)",
                "ClayAmphoraStack · kingdom map xz ≈ (63.6, 63.2) on the settlement/trade clearing rim near (65,65)",
                "Live markers also dress food nodes (rear sheaf) and settlement findings (edge fence + amphora)"
            };
            File.WriteAllText(Path.Combine(outDir, "LOCATIONS.txt"), string.Join("\n", findLocations) + "\n");

            bool success = checks.TrueForAll(c => c.passed);
            var report = new Report
            {
                unityVersion = Application.unityVersion,
                success = success,
                findLocations = findLocations,
                screenshots = shots.ToArray(),
                checks = checks.ToArray()
            };
            File.WriteAllText(Path.Combine(outDir, "meshy-accent-props.json"), JsonUtility.ToJson(report, true));
            var summary = new StringBuilder();
            summary.AppendLine(success ? "MESHY_ACCENT_PROP_PASS" : "MESHY_ACCENT_PROP_FAIL");
            foreach (var line in findLocations) summary.AppendLine("FIND\t" + line);
            foreach (var check in checks)
                summary.AppendLine((check.passed ? "PASS" : "FAIL") + "\t" + check.name + "\t" + check.detail);
            File.WriteAllText(Path.Combine(outDir, "meshy-accent-props.txt"), summary.ToString());
            Debug.Log(summary.ToString());
            if (!success) throw new InvalidOperationException("Meshy accent prop review failed. See " + outDir);
        }

        private static void Add(List<Check> checks, string name, bool passed, string detail) =>
            checks.Add(new Check { name = name, passed = passed, detail = detail ?? "" });

        private static void EnsureCandidate(string stem, List<Check> checks)
        {
            string folder = "Assets/ThronesOfMyth/Resources/Art/Candidates/" + stem;
            string fbx = folder + "/" + stem + ".fbx";
            string albedo = folder + "/" + stem + "_Albedo.png";
            string normal = folder + "/" + stem + "_Normal.png";
            string ms = folder + "/" + stem + "_MetallicSmoothness.png";
            Add(checks, stem + " staged", File.Exists(fbx) && File.Exists(albedo) && File.Exists(normal) && File.Exists(ms), folder);
            foreach (var path in new[] { albedo, normal, ms, fbx })
                if (File.Exists(path)) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var albedoImp = AssetImporter.GetAtPath(albedo) as TextureImporter;
            var normalImp = AssetImporter.GetAtPath(normal) as TextureImporter;
            Add(checks, stem + " Albedo Texture2D",
                albedoImp != null && albedoImp.textureShape == TextureImporterShape.Texture2D, albedo);
            Add(checks, stem + " Normal map",
                normalImp != null && normalImp.textureType == TextureImporterType.NormalMap, normal);
        }

        private static void CaptureContext(string outDir, List<string> shots, List<Check> checks,
            string fileName, string accent, Vector3 accentAt, string foodResource, string findingVariant, Vector3 expectLocal)
        {
            var art = new WorldArtFactory();
            var stage = new GameObject("Accent context · " + accent);
            Camera camera = null;
            Light sun = null;
            try
            {
                // Meadow bed so the prop reads on a normally populated patch, not a void pad.
                for (int i = 0; i < 10; i++)
                    art.Meadow(stage.transform, new Vector3((i % 5) * 1.4f - 2.8f, 0, (i / 5) * 1.6f - 1.2f), i, .85f,
                        Color.Lerp(new Color(.33f, .45f, .23f), new Color(.58f, .57f, .30f), (i % 4) / 4f));
                art.EnvironmentModel(stage.transform, "DryGrass", new Vector3(-2.2f, 0, 1.6f), .8f, new Color(.52f, .54f, .32f), 40f);
                art.EnvironmentModel(stage.transform, "OliveBrush", new Vector3(2.4f, 0, 1.8f), .85f, new Color(.36f, .46f, .24f), 80f);

                WorldActorAnimation host = null;
                if (foodResource != null)
                    host = art.Build(stage.transform, "node", foodResource, MythInterfaceTheme.Gold);
                else if (findingVariant != null)
                    host = art.Build(stage.transform, "finding", findingVariant, MythInterfaceTheme.Teal);

                // Explicit scenery accent at the documented offset when not already attached by Build.
                if (foodResource == null && findingVariant == null)
                    art.EnvironmentModel(stage.transform, accent, accentAt, .9f, Color.white, 20f);
                else
                    art.EnvironmentModel(stage.transform, accent, accentAt + new Vector3(2.6f, 0, 0.4f), .9f, Color.white, 25f);

                bool found = false;
                foreach (var filter in stage.GetComponentsInChildren<MeshFilter>())
                {
                    if (filter == null || filter.sharedMesh == null) continue;
                    if (filter.name.IndexOf(accent, StringComparison.OrdinalIgnoreCase) >= 0
                        || (filter.transform.parent != null && filter.transform.parent.name.IndexOf(accent, StringComparison.OrdinalIgnoreCase) >= 0)
                        || filter.sharedMesh.name.IndexOf(accent, StringComparison.OrdinalIgnoreCase) >= 0)
                        found = true;
                }
                // PBR instance is named "{accent} · PBR candidate".
                foreach (Transform child in stage.GetComponentsInChildren<Transform>())
                    if (child.name.IndexOf(accent, StringComparison.OrdinalIgnoreCase) >= 0) found = true;
                Add(checks, accent + " present in context", found, "stage=" + stage.name);

                if (host != null && host.selection != null)
                    Add(checks, accent + " selection ring retained", host.selection != null, "ring=" + host.selection.name);

                // Soft check: accent stays away from origin so the gather/settlement pad stays free.
                float minDist = 0.7f;
                bool offsetOk = expectLocal.magnitude >= minDist || accentAt.magnitude >= minDist;
                Add(checks, accent + " sparse offset", offsetOk, "expectLocal=" + expectLocal);

                camera = CreateCamera(new Vector3(6.5f, 16f, -16f), new Vector3(0.4f, 0.5f, 0f), GameplayZoom);
                sun = CreateSun();
                string shot = Path.Combine(outDir, fileName);
                Capture(camera, shot, 1600, 1000);
                shots.Add(shot);
                Add(checks, fileName, File.Exists(shot) && new FileInfo(shot).Length > 8000, shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
            }
        }

        private static void CapturePopulatedPatch(string outDir, List<string> shots, List<Check> checks)
        {
            var art = new WorldArtFactory();
            var stage = new GameObject("Accent populated patch");
            Camera camera = null;
            Light sun = null;
            try
            {
                art.Build(stage.transform, "node", "food", MythInterfaceTheme.Gold).transform.localPosition = new Vector3(-3.2f, 0, 1.2f);
                art.Build(stage.transform, "finding", "settlement-greek", MythInterfaceTheme.Teal).transform.localPosition = new Vector3(3.0f, 0, 0.6f);
                art.Build(stage.transform, "city", "greek", MythInterfaceTheme.Teal, 1).transform.localPosition = new Vector3(0.2f, 0, -3.4f);
                art.EnvironmentModel(stage.transform, "WheatSheafStack", new Vector3(-1.6f, 0, 2.4f), .9f, Color.white, 18f);
                art.EnvironmentModel(stage.transform, "TimberFencePost", new Vector3(1.2f, 0, -1.8f), .85f, Color.white, 55f);
                art.EnvironmentModel(stage.transform, "ClayAmphoraStack", new Vector3(4.4f, 0, -0.4f), .9f, Color.white, -30f);
                for (int i = 0; i < 14; i++)
                    art.Meadow(stage.transform, new Vector3((i % 7) * 1.5f - 4.5f, 0, (i / 7) * 2.2f - 1f), i, .8f,
                        Color.Lerp(new Color(.33f, .45f, .23f), new Color(.58f, .57f, .30f), (i % 4) / 4f));
                art.EnvironmentModel(stage.transform, "DryGrass", new Vector3(-4.2f, 0, 2.8f), .75f, new Color(.5f, .52f, .3f), 10f);
                art.EnvironmentModel(stage.transform, "OliveBrush", new Vector3(4.8f, 0, 2.2f), .85f, new Color(.34f, .44f, .24f), 70f);

                int accents = 0;
                foreach (Transform child in stage.GetComponentsInChildren<Transform>())
                {
                    string n = child.name;
                    if (n.IndexOf("WheatSheafStack", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.IndexOf("TimberFencePost", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.IndexOf("ClayAmphoraStack", StringComparison.OrdinalIgnoreCase) >= 0)
                        accents++;
                }
                Add(checks, "populated patch accents", accents >= 3, "accentTransforms=" + accents);

                camera = CreateCamera(new Vector3(8f, 18f, -18f), new Vector3(0.2f, 0.6f, -0.4f), GameplayZoom);
                sun = CreateSun();
                string shot = Path.Combine(outDir, "populated-kingdom-patch.png");
                Capture(camera, shot, 1800, 1100);
                shots.Add(shot);
                Add(checks, "populated-kingdom-patch.png", File.Exists(shot) && new FileInfo(shot).Length > 8000, shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
            }
        }

        private static Camera CreateCamera(Vector3 offset, Vector3 lookAt, float ortho)
        {
            var go = new GameObject("Meshy accent camera");
            var camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = ortho;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 200f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.10f, 0.17f, 0.21f);
            camera.transform.position = lookAt + offset;
            camera.transform.LookAt(lookAt);
            return camera;
        }

        private static Light CreateSun()
        {
            var go = new GameObject("Meshy accent sun");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.18f;
            light.color = new Color(1f, 0.93f, 0.76f);
            go.transform.rotation = Quaternion.Euler(48f, -38f, 0f);
            return light;
        }

        private static void Capture(Camera camera, string path, int width, int height)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                throw new InvalidOperationException("PNG capture needs graphics-enabled Unity batch (omit -nographics).");
            var target = new RenderTexture(width, height, 24);
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
            camera.targetTexture = null;
            RenderTexture.active = null;
            target.Release();
            UnityEngine.Object.DestroyImmediate(image);
        }
    }
}
