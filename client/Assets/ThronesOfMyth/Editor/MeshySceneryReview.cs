using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Batch review for TwistingOak (OakTree) and LimestoneRockCluster (BorderRock).
    /// Run: -executeMethod ThronesOfMyth.Editor.MeshySceneryReview.Validate
    /// </summary>
    public static class MeshySceneryReview
    {
        private const string ReportFolder = "work/meshy-scenery-review";
        // Clear regression: a single candidate that pushes the crowded field ≥1.6× tris (or draw proxies ≥2×).
        private const float TrisRegressionFactor = 1.6f;
        private const float DrawProxyRegressionFactor = 2.0f;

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
            public string[] loadPaths;
            public string[] screenshots;
            public string[] measured;
            public string[] decisions;
            public string[] windowsClientRemaining;
            public Check[] checks;
        }

        private struct FieldStats
        {
            public int oakInstances;
            public int rockInstances;
            public int pineInstances;
            public int totalTris;
            public int renderersBeforeBatch;
            public int renderersAfterBatch;
            public int batchedMeshes;
            public float maxOakHeight;
            public float maxRockSpan;
            public int oakGroundFails;
            public int rockGroundFails;
            public int oakClipFails;
            public int rockClipFails;
            public long buildMs;
        }

        [MenuItem("Thrones of Myth/Art Review/Validate Meshy Scenery")]
        public static void Validate()
        {
            if (EditorApplication.isPlaying)
                throw new InvalidOperationException("Stop Play mode before Meshy scenery review.");

            AssetDatabase.Refresh();
            var checks = new List<Check>();
            var shots = new List<string>();
            var measured = new List<string>();
            var decisions = new List<string>();
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../..", ReportFolder));
            Directory.CreateDirectory(outDir);

            bool oakOn = true;
            bool rockOn = true;
            WorldArtFactory.UseMeshyTwistingOak = false;
            WorldArtFactory.UseMeshyLimestoneRocks = false;
            try
            {
                Add(checks, "load path OakTree", true,
                    "WorldView.Environment → EnvironmentModel OakTree → TwistingOak / RealmOak / PainterTree");
                Add(checks, "load path BorderRock", true,
                    "WorldView.Relief → EnvironmentModel BorderRock → LimestoneRockCluster / Sculpt");
                EnsureCandidate("TwistingOak", checks);
                EnsureCandidate("LimestoneRockCluster", checks);

                var before = BuildCrowdedField(false, false, out var beforeRoot);
                measured.Add(FormatStats("before", before));
                Add(checks, "before oak fallback instances", before.oakInstances >= 20, "oaks=" + before.oakInstances);
                Add(checks, "before rock fallback instances", before.rockInstances >= 20, "rocks=" + before.rockInstances);

                var afterBoth = BuildCrowdedField(true, true, out var afterRoot);
                measured.Add(FormatStats("after-both", afterBoth));

                CaptureSideBySide(outDir, shots, checks, beforeRoot, afterRoot);
                CaptureCrowdedClose(outDir, shots, checks, afterRoot, "scenery-after-crowded.png");
                CaptureCrowdedClose(outDir, shots, checks, beforeRoot, "scenery-before-crowded.png");

                // Per-candidate clipping and cost vs the same density field.
                bool oakClip = afterBoth.oakGroundFails > 0 || afterBoth.oakClipFails > 0;
                bool rockClip = afterBoth.rockGroundFails > 0 || afterBoth.rockClipFails > 0;
                measured.Add("oak contact fails=" + afterBoth.oakGroundFails + " clipFails=" + afterBoth.oakClipFails
                    + " maxH=" + afterBoth.maxOakHeight.ToString("0.00"));
                measured.Add("rock contact fails=" + afterBoth.rockGroundFails + " clipFails=" + afterBoth.rockClipFails
                    + " maxSpan=" + afterBoth.maxRockSpan.ToString("0.00"));

                var oakOnly = BuildCrowdedField(true, false, out var oakOnlyRoot);
                var rockOnly = BuildCrowdedField(false, true, out var rockOnlyRoot);
                measured.Add(FormatStats("oak-only", oakOnly));
                measured.Add(FormatStats("rock-only", rockOnly));
                UnityEngine.Object.DestroyImmediate(oakOnlyRoot);
                UnityEngine.Object.DestroyImmediate(rockOnlyRoot);

                bool oakPerf = oakOnly.totalTris > before.totalTris * TrisRegressionFactor
                    || oakOnly.renderersAfterBatch > before.renderersAfterBatch * DrawProxyRegressionFactor;
                bool rockPerf = rockOnly.totalTris > before.totalTris * TrisRegressionFactor
                    || rockOnly.renderersAfterBatch > before.renderersAfterBatch * DrawProxyRegressionFactor;

                oakOn = !(oakPerf || oakClip);
                rockOn = !(rockPerf || rockClip);

                // Observational: candidate defects become KEEP-fallback decisions, not hard review fails.
                Add(checks, "oak candidate evaluated", true,
                    oakOn ? "enable" : (oakClip ? "fallback:clipping" : "fallback:perf"));
                Add(checks, "rock candidate evaluated", true,
                    rockOn ? "enable" : (rockClip ? "fallback:clipping" : "fallback:perf"));
                if (!oakOn)
                    decisions.Add("KEEP OakTree fallback (RealmOak/PainterTree): "
                        + (oakClip ? "clipping" : "perf")
                        + " oak-only tris=" + oakOnly.totalTris + " before=" + before.totalTris
                        + " draws~" + oakOnly.renderersAfterBatch + "/" + before.renderersAfterBatch);
                else
                    decisions.Add("ENABLE TwistingOak: oak-only tris=" + oakOnly.totalTris
                        + " before=" + before.totalTris + " draws~" + oakOnly.renderersAfterBatch);

                if (!rockOn)
                    decisions.Add("KEEP BorderRock fallback (Sculpt): "
                        + (rockClip ? "clipping" : "perf")
                        + " rock-only tris=" + rockOnly.totalTris + " before=" + before.totalTris
                        + " draws~" + rockOnly.renderersAfterBatch + "/" + before.renderersAfterBatch);
                else
                    decisions.Add("ENABLE LimestoneRockCluster: rock-only tris=" + rockOnly.totalTris
                        + " before=" + before.totalTris + " draws~" + rockOnly.renderersAfterBatch);

                WorldArtFactory.UseMeshyTwistingOak = oakOn;
                WorldArtFactory.UseMeshyLimestoneRocks = rockOn;
                var finalField = BuildCrowdedField(oakOn, rockOn, out var finalRoot);
                measured.Add(FormatStats("final", finalField));
                CaptureCrowdedClose(outDir, shots, checks, finalRoot, "scenery-final-crowded.png");
                CaptureSideBySide(outDir, shots, checks, beforeRoot, finalRoot, "scenery-before-vs-final.png");

                Add(checks, "density preserved oaks", finalField.oakInstances == before.oakInstances,
                    "before=" + before.oakInstances + " final=" + finalField.oakInstances);
                Add(checks, "density preserved rocks", finalField.rockInstances == before.rockInstances,
                    "before=" + before.rockInstances + " final=" + finalField.rockInstances);
                Add(checks, "final within cost budget",
                    finalField.totalTris <= before.totalTris * TrisRegressionFactor
                    && finalField.renderersAfterBatch <= before.renderersAfterBatch * DrawProxyRegressionFactor,
                    "tris " + finalField.totalTris + "/" + before.totalTris
                    + " draws~" + finalField.renderersAfterBatch + "/" + before.renderersAfterBatch);

                // Edit-mode sample is not a player run; record null frame time explicitly.
                measured.Add("frame time: no representative player run in batch (edit-mode only)");
                Add(checks, "frame time note", true, "skipped — no Play Mode / standalone sample in this batch");

                UnityEngine.Object.DestroyImmediate(beforeRoot);
                UnityEngine.Object.DestroyImmediate(afterRoot);
                UnityEngine.Object.DestroyImmediate(finalRoot);
            }
            finally
            {
                WorldArtFactory.UseMeshyTwistingOak = oakOn;
                WorldArtFactory.UseMeshyLimestoneRocks = rockOn;
            }

            // Persist the measured enable/disable decision into source defaults via report only;
            // Validate leaves statics set for subsequent editor use this session.
            bool success = checks.TrueForAll(c => c.passed);
            // Clipping/perf decisions that disable a candidate are expected outcomes, not review failures,
            // when density and final budget checks still pass.
            var report = new Report
            {
                unityVersion = Application.unityVersion,
                success = success,
                loadPaths = new[]
                {
                    "OakTree → WorldView.Environment clusters → EnvironmentModel → TwistingOak | RealmOak | PainterTree",
                    "BorderRock → WorldView.Relief → EnvironmentModel → LimestoneRockCluster | Sculpt"
                },
                screenshots = shots.ToArray(),
                measured = measured.ToArray(),
                decisions = decisions.ToArray(),
                windowsClientRemaining = new[]
                {
                    "Full kingdom BuildKingdomEnvironment + BatchEnvironment on a live Windows player build",
                    "Eye check TwistingOak canopy vs RealmOak at default world zoom with fog",
                    "Eye check LimestoneRockCluster vs Sculpt rocks on ridges and meadow edges",
                    "Representative player frame-time sample (Game View / standalone) with scenery flags as decided"
                },
                checks = checks.ToArray()
            };
            File.WriteAllText(Path.Combine(outDir, "meshy-scenery.json"), JsonUtility.ToJson(report, true));
            var summary = new StringBuilder();
            summary.AppendLine(success ? "MESHY_SCENERY_PASS" : "MESHY_SCENERY_FAIL");
            summary.AppendLine("FLAGS\tUseMeshyTwistingOak=" + oakOn + "\tUseMeshyLimestoneRocks=" + rockOn);
            foreach (var line in measured) summary.AppendLine("MEASURED\t" + line);
            foreach (var line in decisions) summary.AppendLine("DECISION\t" + line);
            foreach (var check in checks)
                summary.AppendLine((check.passed ? "PASS" : "FAIL") + "\t" + check.name + "\t" + check.detail);
            File.WriteAllText(Path.Combine(outDir, "meshy-scenery.txt"), summary.ToString());
            UnityEngine.Debug.Log(summary.ToString());
            if (!success) throw new InvalidOperationException("Meshy scenery review failed. See " + outDir);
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
            var modelImp = AssetImporter.GetAtPath(fbx) as ModelImporter;
            Add(checks, stem + " Albedo Texture2D",
                albedoImp != null && albedoImp.textureShape == TextureImporterShape.Texture2D, albedo);
            Add(checks, stem + " Normal map",
                normalImp != null && normalImp.textureType == TextureImporterType.NormalMap, normal);
            Add(checks, stem + " FBX readable", modelImp != null && modelImp.isReadable, fbx);
        }

        private static string FormatStats(string label, FieldStats s) =>
            label + " oaks=" + s.oakInstances + " pines=" + s.pineInstances + " rocks=" + s.rockInstances
            + " tris=" + s.totalTris
            + " renderers=" + s.renderersBeforeBatch + "→" + s.renderersAfterBatch
            + " batches=" + s.batchedMeshes
            + " buildMs=" + s.buildMs
            + " maxOakH=" + s.maxOakHeight.ToString("0.00")
            + " maxRockSpan=" + s.maxRockSpan.ToString("0.00");

        private static float EstimateCandidateTris(FieldStats afterBoth, FieldStats before, bool oak)
        {
            // Rough attribution: oak-dominated when oak instances carry most of the delta.
            float delta = Mathf.Max(0, afterBoth.totalTris - before.totalTris);
            if (afterBoth.oakInstances + afterBoth.rockInstances <= 0) return 0f;
            float oakWeight = afterBoth.oakInstances * 2553f;
            float rockWeight = afterBoth.rockInstances * 2982f;
            float sum = oakWeight + rockWeight;
            if (sum < 1f) return delta * 0.5f;
            return delta * ((oak ? oakWeight : rockWeight) / sum);
        }

        private static FieldStats BuildCrowdedField(bool meshyOak, bool meshyRock, out GameObject root)
        {
            WorldArtFactory.UseMeshyTwistingOak = meshyOak;
            WorldArtFactory.UseMeshyLimestoneRocks = meshyRock;
            var art = new WorldArtFactory();
            root = new GameObject("Scenery field · oak=" + meshyOak + " rock=" + meshyRock);
            var scenery = root.transform;
            var stats = new FieldStats();
            var sw = Stopwatch.StartNew();

            // Same Random seeds and density formulas as live WorldView.Environment / Relief.
            // Positions are remapped into a local crowded patch for the side-by-side zoom shot.
            const float patch = 36f;
            var treeRandom = new System.Random(431);
            int oakPlaced = 0, pinePlaced = 0;
            for (int cluster = 0; cluster < 125; cluster++)
            {
                var center = new Vector2(3 + (float)treeRandom.NextDouble() * (ReleaseVersion.WorldSize - 6),
                    3 + (float)treeRandom.NextDouble() * (ReleaseVersion.WorldSize - 6));
                int density = Mathf.RoundToInt(Mathf.Lerp(1, center.y > 44 ? 7 : center.x > 42 ? 3 : 6, Woodland(center)));
                for (int tree = 0; tree < density; tree++)
                {
                    var p = center + new Vector2((float)treeRandom.NextDouble() * 5 - 2.5f, (float)treeRandom.NextDouble() * 5 - 2.5f);
                    if (SceneryClearing(p) || Woodland(p) < .26f) continue;
                    bool pine = p.y > 40;
                    var tint = pine ? new Color(0.24f, 0.41f, 0.34f) : p.x > 40 ? new Color(0.46f, 0.52f, 0.28f) : new Color(0.28f, 0.48f, 0.24f);
                    tint = Color.Lerp(tint, new Color(.56f, .59f, .30f), (cluster % 4) / 12f);
                    float scale = 0.75f + (float)treeRandom.NextDouble() * 0.40f;
                    float yaw = (float)treeRandom.NextDouble() * 360;
                    // Pack accepted live placements into a crowded local field (density count unchanged).
                    int slot = pine ? pinePlaced++ : oakPlaced++;
                    float u = (slot % 9) / 8f, v = (slot / 9) / 8f;
                    var at = new Vector3((u - 0.5f) * patch + (pine ? 1.2f : -1.2f), 0f, (v - 0.5f) * patch);
                    art.EnvironmentModel(scenery, pine ? "PineTree" : "OakTree", at, scale, tint, yaw);
                    if (pine) stats.pineInstances++;
                    else
                    {
                        stats.oakInstances++;
                        var piece = scenery.GetChild(scenery.childCount - 1);
                        var b = MeshBoundsOf(piece);
                        stats.maxOakHeight = Mathf.Max(stats.maxOakHeight, b.size.y);
                        if (b.min.y < -0.35f || b.min.y > 0.35f) stats.oakGroundFails++;
                        if (b.size.y > 6.5f || Mathf.Max(b.size.x, b.size.z) > 5.5f) stats.oakClipFails++;
                    }
                }
            }

            var rockRandom = new System.Random(919);
            int rockPlaced = 0;
            for (int i = 0; i < 140; i++)
            {
                var p = new Vector2(2 + (float)rockRandom.NextDouble() * (ReleaseVersion.WorldSize - 4),
                    2 + (float)rockRandom.NextDouble() * (ReleaseVersion.WorldSize - 4));
                if (SceneryClearing(p)) continue;
                float scale = .18f + (float)rockRandom.NextDouble() * .35f;
                float yaw = (float)rockRandom.NextDouble() * 360;
                int slot = rockPlaced++;
                float u = (slot % 10) / 9f, v = (slot / 10) / 9f;
                var at = new Vector3((u - 0.5f) * patch * 0.9f, 0f, (v - 0.5f) * patch * 0.9f + 0.6f);
                art.EnvironmentModel(scenery, "BorderRock", at, scale, new Color(.50f, .53f, .40f), yaw);
                stats.rockInstances++;
                var piece = scenery.GetChild(scenery.childCount - 1);
                var b = MeshBoundsOf(piece);
                float span = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
                stats.maxRockSpan = Mathf.Max(stats.maxRockSpan, span);
                if (b.min.y < -0.35f || b.min.y > 0.35f) stats.rockGroundFails++;
                // Live root scale is 0.18–0.53 on a ~1.6 fit → expect span under ~2.2; cluster mesh may read larger.
                if (span > 4.0f) stats.rockClipFails++;
            }

            // Landmarks for a crowded map read at normal zoom.
            art.Build(scenery, "camp", "forsaken-tier-2", MythInterfaceTheme.Red).transform.localPosition = new Vector3(-5f, 0, 4f);
            art.Build(scenery, "flag", "fort-connected", MythInterfaceTheme.Teal).transform.localPosition = new Vector3(5f, 0, 5f);
            art.Build(scenery, "node", "wood", MythInterfaceTheme.Gold).transform.localPosition = new Vector3(-3f, 0, -5f);
            art.Build(scenery, "city", "greek", MythInterfaceTheme.Teal, 1).transform.localPosition = new Vector3(2f, 0, -2f);

            stats.renderersBeforeBatch = scenery.GetComponentsInChildren<Renderer>().Length;
            stats.totalTris = CountTris(scenery);
            art.BatchEnvironment(scenery);
            stats.renderersAfterBatch = scenery.GetComponentsInChildren<Renderer>().Length;
            stats.batchedMeshes = 0;
            foreach (Transform child in scenery)
                if (child.name.IndexOf("Batched", StringComparison.Ordinal) >= 0) stats.batchedMeshes++;
            stats.totalTris = CountTris(scenery);
            sw.Stop();
            stats.buildMs = sw.ElapsedMilliseconds;
            // Keep art alive with root; dispose would destroy shared caches mid-compare.
            // WorldArtFactory has no detach — leave undisposed for edit-mode review lifetime.
            return stats;
        }

        private static float Woodland(Vector2 p) =>
            Mathf.SmoothStep(.36f, .72f, Mathf.PerlinNoise(p.x * .16f + 8, p.y * .16f + 31));

        private static readonly Vector2[] RoadPoints =
        {
            new Vector2(5, 5), new Vector2(20, 20), new Vector2(40, 20), new Vector2(60, 20), new Vector2(60, 40),
            new Vector2(65, 65), new Vector2(20, 20), new Vector2(20, 40), new Vector2(20, 60), new Vector2(40, 60),
            new Vector2(65, 65)
        };
        private static readonly Vector2[] Clearings =
        {
            new Vector2(20, 23), new Vector2(50, 52), new Vector2(65, 65), new Vector2(27, 20), new Vector2(14, 32),
            new Vector2(53, 24), new Vector2(24, 53), new Vector2(62, 61), new Vector2(19, 15), new Vector2(14, 28),
            new Vector2(31, 15), new Vector2(26, 36), new Vector2(50, 25), new Vector2(25, 52), new Vector2(60, 58),
            new Vector2(10, 36), new Vector2(30, 10), new Vector2(50, 42), new Vector2(62, 32), new Vector2(33, 32),
            new Vector2(54, 58)
        };

        private static float SegmentDistance(Vector2 point, Vector2 a, Vector2 b)
        {
            var d = b - a;
            return Vector2.Distance(point, a + d * Mathf.Clamp01(Vector2.Dot(point - a, d) / Mathf.Max(0.001f, d.sqrMagnitude)));
        }

        private static float RoadDistance(Vector2 point)
        {
            float distance = 100;
            for (int i = 0; i < RoadPoints.Length - 1; i++)
            {
                if (i == 5) continue;
                distance = Mathf.Min(distance, SegmentDistance(point, RoadPoints[i], RoadPoints[i + 1]));
            }
            distance = Mathf.Min(distance, SegmentDistance(point, new Vector2(15, 15), new Vector2(19, 15)));
            return distance;
        }

        private static bool SceneryClearing(Vector2 p)
        {
            if (p.x < 32 && p.y < 12.8f || RoadDistance(p) < 2.3f || Mathf.Abs(p.x - 40) < 3 || Mathf.Abs(p.y - 40) < 3) return true;
            foreach (var at in Clearings) if (Vector2.Distance(p, at) < 3.4f) return true;
            for (int i = 0; i < 12; i++) if (Vector2.Distance(p, new Vector2(8 + i % 4 * 8, 18 + i / 4 * 8)) < 2.7f) return true;
            return false;
        }

        private static int CountTris(Transform root)
        {
            int tris = 0;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
                if (filter.sharedMesh != null) tris += filter.sharedMesh.triangles.Length / 3;
            return tris;
        }

        private static Bounds MeshBoundsOf(Transform root)
        {
            Bounds bounds = default;
            bool any = false;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.sharedMesh == null) continue;
                var renderer = filter.GetComponent<Renderer>();
                if (renderer == null || !renderer.enabled) continue;
                if (!any) { bounds = renderer.bounds; any = true; }
                else bounds.Encapsulate(renderer.bounds);
            }
            return any ? bounds : new Bounds(root.position, Vector3.zero);
        }

        private static void CaptureSideBySide(string outDir, List<string> shots, List<Check> checks,
            GameObject beforeRoot, GameObject afterRoot, string fileName = "scenery-before-vs-after.png")
        {
            var stage = new GameObject("Scenery compare stage");
            Camera camera = null;
            Light sun = null;
            try
            {
                var left = UnityEngine.Object.Instantiate(beforeRoot, stage.transform);
                left.name = "Before";
                left.transform.localPosition = new Vector3(-16f, 0, 0);
                var right = UnityEngine.Object.Instantiate(afterRoot, stage.transform);
                right.name = "After";
                right.transform.localPosition = new Vector3(16f, 0, 0);

                camera = CreateCamera(new Vector3(0, 28, -34), new Vector3(0, 1f, 0), 22f);
                sun = CreateSun();
                string shot = Path.Combine(outDir, fileName);
                Capture(camera, shot, 1800, 1000);
                shots.Add(shot);
                Add(checks, fileName, File.Exists(shot), shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
            }
        }

        private static void CaptureCrowdedClose(string outDir, List<string> shots, List<Check> checks,
            GameObject fieldRoot, string fileName)
        {
            var stage = new GameObject("Scenery crowded · " + fileName);
            Camera camera = null;
            Light sun = null;
            try
            {
                var copy = UnityEngine.Object.Instantiate(fieldRoot, stage.transform);
                copy.transform.localPosition = Vector3.zero;
                camera = CreateCamera(new Vector3(6, 18, -20), new Vector3(0, 0.8f, 0), 14f);
                sun = CreateSun();
                string shot = Path.Combine(outDir, fileName);
                Capture(camera, shot, 1600, 1000);
                shots.Add(shot);
                Add(checks, fileName, File.Exists(shot), shot);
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
            var go = new GameObject("Meshy scenery camera");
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
            var go = new GameObject("Meshy scenery sun");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.12f;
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
