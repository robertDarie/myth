using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Batch review for Meshy food/wood/stone/gold resource nodes through Resource().
    /// Run: -executeMethod ThronesOfMyth.Editor.MeshyResourceNodeReview.Validate
    /// </summary>
    public static class MeshyResourceNodeReview
    {
        private const string ReportFolder = "work/meshy-resource-node-review";
        private const int GoldTriangleTarget = 3000;
        private const int CrowdedTriangleWarn = 120000;

        private static readonly (string resource, string candidate, int manifestTris, int? overshoot)[] Nodes =
        {
            ("food", "FoodResourceNode", 2100, null),
            ("wood", "WoodResourceNode", 2948, null),
            ("stone", "StoneResourceNode", 2976, null),
            ("gold", "GoldResourceNode", 3242, 242)
        };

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
            public string[] screenshots;
            public string[] flags;
            public Check[] checks;
            public string[] interactiveHandoff;
        }

        [MenuItem("Thrones of Myth/Art Review/Validate Meshy Resource Nodes")]
        public static void Validate()
        {
            if (EditorApplication.isPlaying)
                throw new InvalidOperationException("Stop Play mode before Meshy resource node review.");

            AssetDatabase.Refresh();
            var checks = new List<Check>();
            var shots = new List<string>();
            var flags = new List<string>();
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../..", ReportFolder));
            Directory.CreateDirectory(outDir);

            foreach (var node in Nodes)
                EnsureCandidate(node.candidate, checks);

            CaptureCompareRow(outDir, shots, checks, flags);
            CaptureCrowded(outDir, shots, checks, flags);
            VerifyStockContract(checks);
            VerifyCitadelUntouched(checks);

            bool success = checks.TrueForAll(c => c.passed);
            var report = new Report
            {
                unityVersion = Application.unityVersion,
                success = success,
                screenshots = shots.ToArray(),
                flags = flags.ToArray(),
                checks = checks.ToArray(),
                interactiveHandoff = new[]
                {
                    "Play mode map: select a Meshy food/wood/stone/gold node and confirm the gather panel still uses the same node id/resource.",
                    "Play mode: deplete a node and confirm ResourceSiteVisual stock sections hide while the picking collider remains.",
                    "Play mode: confirm node labels and compact remaining counts still update from the server snapshot."
                }
            };
            File.WriteAllText(Path.Combine(outDir, "meshy-resource-nodes.json"), JsonUtility.ToJson(report, true));
            var summary = new StringBuilder();
            summary.AppendLine(success ? "MESHY_RESOURCE_NODE_PASS" : "MESHY_RESOURCE_NODE_FAIL");
            foreach (var flag in flags) summary.AppendLine("FLAG\t" + flag);
            foreach (var check in checks)
                summary.AppendLine((check.passed ? "PASS" : "FAIL") + "\t" + check.name + "\t" + check.detail);
            File.WriteAllText(Path.Combine(outDir, "meshy-resource-nodes.txt"), summary.ToString());
            Debug.Log(summary.ToString());
            if (!success) throw new InvalidOperationException("Meshy resource node review failed. See " + outDir);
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
            Add(checks, stem + " present", File.Exists(fbx) && File.Exists(albedo) && File.Exists(normal) && File.Exists(ms), folder);
            foreach (var path in new[] { albedo, normal, ms, fbx })
                if (File.Exists(path)) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var albedoImp = AssetImporter.GetAtPath(albedo) as TextureImporter;
            var normalImp = AssetImporter.GetAtPath(normal) as TextureImporter;
            Add(checks, stem + " Albedo Texture2D",
                albedoImp != null && albedoImp.textureShape == TextureImporterShape.Texture2D, albedo);
            Add(checks, stem + " Normal map",
                normalImp != null && normalImp.textureType == TextureImporterType.NormalMap, normal);
        }

        private static void CaptureCompareRow(string outDir, List<string> shots, List<Check> checks, List<string> flags)
        {
            var art = new WorldArtFactory();
            var stage = new GameObject("Resource compare row");
            Camera camera = null;
            Light sun = null;
            try
            {
                float x = -4.5f;
                foreach (var node in Nodes)
                {
                    var actor = art.Build(stage.transform, "node", node.resource, MythInterfaceTheme.Gold);
                    actor.transform.localPosition = new Vector3(x, 0f, 0f);
                    x += 3f;

                    bool loaded = false;
                    int tris = 0;
                    foreach (var t in actor.GetComponentsInChildren<Transform>())
                        if (t.name.IndexOf(node.candidate, StringComparison.Ordinal) >= 0) loaded = true;
                    foreach (var filter in actor.GetComponentsInChildren<MeshFilter>())
                        if (filter.sharedMesh != null) tris += filter.sharedMesh.triangles.Length / 3;

                    if (node.resource == "gold" && node.overshoot != null)
                        flags.Add("GoldResourceNode manifest tris=" + node.manifestTris + " target=" + GoldTriangleTarget + " overshoot=" + node.overshoot);

                    if (!loaded)
                    {
                        Add(checks, node.resource + " Meshy landmark", false, "fallback procedural retained");
                        continue;
                    }
                    Add(checks, node.resource + " Meshy landmark", true, node.candidate + " tris~" + tris);

                    var stock = actor.GetComponentInChildren<ResourceSiteVisual>();
                    Add(checks, node.resource + " ResourceSiteVisual", stock != null && stock.stock != null && stock.stock.Length == 4, stock != null ? "sections=" + stock.stock.Length : "missing");

                    var ring = actor.selection != null ? actor.selection.GetComponent<LineRenderer>() : null;
                    Add(checks, node.resource + " selection ring", ring != null && ring.positionCount > 0,
                        ring != null ? "positions=" + ring.positionCount : "missing");

                    var mat = FindPbr(actor.transform, node.candidate);
                    Add(checks, node.resource + " PBR maps",
                        mat != null && mat.mainTexture != null && mat.GetTexture("_MetallicGlossMap") != null,
                        mat != null ? mat.name : "null");

                    var bounds = BoundsOf(actor.transform);
                    Add(checks, node.resource + " ground/plot",
                        bounds.min.y > -0.5f && bounds.min.y < 0.5f && bounds.size.x < 4.5f && bounds.size.z < 4.5f,
                        bounds.ToString());
                }

                camera = CreateCamera(new Vector3(0, 9, -11), stage.transform.position + Vector3.up * 0.4f, 5.2f);
                sun = CreateSun();
                string shot = Path.Combine(outDir, "resource-nodes-compare-map-zoom.png");
                Capture(camera, shot, 1600, 900);
                shots.Add(shot);
                Add(checks, "compare screenshot", File.Exists(shot), shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static void CaptureCrowded(string outDir, List<string> shots, List<Check> checks, List<string> flags)
        {
            var art = new WorldArtFactory();
            var stage = new GameObject("Resource crowded map");
            Camera camera = null;
            Light sun = null;
            try
            {
                int copies = 4;
                int totalTris = 0;
                for (int i = 0; i < copies; i++)
                {
                    foreach (var node in Nodes)
                    {
                        var actor = art.Build(stage.transform, "node", node.resource, MythInterfaceTheme.Gold);
                        float gx = (i % 2) * 8f + (node.resource == "food" ? -3f : node.resource == "wood" ? -1f : node.resource == "stone" ? 1f : 3f);
                        float gz = (i / 2) * 7f + (i % 2 == 0 ? -2f : 2f);
                        actor.transform.localPosition = new Vector3(gx, 0f, gz);
                        foreach (var filter in actor.GetComponentsInChildren<MeshFilter>())
                            if (filter.sharedMesh != null) totalTris += filter.sharedMesh.triangles.Length / 3;
                    }
                }
                Add(checks, "crowded repeated nodes spawned", true, "copies=" + copies + " kinds=4 totalTris~" + totalTris);
                if (totalTris > CrowdedTriangleWarn)
                {
                    flags.Add("Crowded map triangle load " + totalTris + " exceeds warn budget " + CrowdedTriangleWarn);
                    Add(checks, "crowded triangle budget", false, totalTris.ToString());
                }
                else
                {
                    Add(checks, "crowded triangle budget", true, totalTris.ToString());
                    if (totalTris > CrowdedTriangleWarn / 2)
                        flags.Add("Crowded map triangle load " + totalTris + " is elevated but under warn budget " + CrowdedTriangleWarn);
                }

                camera = CreateCamera(new Vector3(4, 14, -16), new Vector3(2, 0, 2), 9f);
                sun = CreateSun();
                string shot = Path.Combine(outDir, "resource-nodes-crowded-map.png");
                Capture(camera, shot, 1600, 1000);
                shots.Add(shot);
                Add(checks, "crowded screenshot", File.Exists(shot), shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static void VerifyStockContract(List<Check> checks)
        {
            var art = new WorldArtFactory();
            var stage = new GameObject("Resource stock contract");
            try
            {
                foreach (var node in Nodes)
                {
                    var actor = art.Build(stage.transform, "node", node.resource, MythInterfaceTheme.Gold);
                    var stock = actor.GetComponentInChildren<ResourceSiteVisual>();
                    if (stock == null)
                    {
                        Add(checks, node.resource + " stock Observe", false, "missing ResourceSiteVisual");
                        continue;
                    }
                    bool ok = true;
                    string detail = "";
                    foreach (var sample in new[]
                    {
                        new Vector2Int(600, 4), new Vector2Int(300, 2), new Vector2Int(1, 1),
                        new Vector2Int(0, 0), new Vector2Int(-1, 0)
                    })
                    {
                        stock.Observe(sample.x, 600);
                        if (stock.VisibleSections != sample.y) { ok = false; detail = "at " + sample.x + " got " + stock.VisibleSections; break; }
                        int active = 0;
                        foreach (var section in stock.stock) if (section != null && section.gameObject.activeSelf) active++;
                        if (active != sample.y) { ok = false; detail = "active hierarchy " + active + " at " + sample.x; break; }
                    }
                    Add(checks, node.resource + " stock Observe", ok, string.IsNullOrEmpty(detail) ? "sections match PresentationReview samples" : detail);
                    Add(checks, node.resource + " depleted root remains",
                        actor.gameObject.activeSelf, actor.name);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static void VerifyCitadelUntouched(List<Check> checks)
        {
            WorldArtFactory.ReviewGreekWorldMapCity = false;
            var art = new WorldArtFactory();
            var stage = new GameObject("Resource review defaults");
            try
            {
                var map = art.Build(stage.transform, "city", "greek", MythInterfaceTheme.Teal, 1);
                bool live = false;
                foreach (var t in map.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekCitadel1", StringComparison.Ordinal) >= 0) live = true;
                Add(checks, "Default City() still GreekCitadel1", live, map.name);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static Material FindPbr(Transform root, string candidate)
        {
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
            {
                var mat = renderer.sharedMaterial;
                if (mat != null && mat.name.IndexOf(candidate, StringComparison.Ordinal) >= 0) return mat;
                if (mat != null && mat.name.IndexOf("Meshy PBR", StringComparison.Ordinal) >= 0) return mat;
            }
            return null;
        }

        private static Bounds BoundsOf(Transform root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(root.position, Vector3.zero);
            var bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        private static Camera CreateCamera(Vector3 offset, Vector3 lookAt, float ortho)
        {
            var go = new GameObject("Meshy resource review camera");
            var camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = ortho;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 120f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.10f, 0.17f, 0.21f);
            camera.transform.position = lookAt + offset;
            camera.transform.LookAt(lookAt);
            return camera;
        }

        private static Light CreateSun()
        {
            var go = new GameObject("Meshy resource review sun");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            go.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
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
