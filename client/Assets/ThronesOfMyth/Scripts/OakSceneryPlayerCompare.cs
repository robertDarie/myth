using System;
using System.IO;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Standalone oak A/B harness. Activate with
    /// <c>--thrones-oak-compare=realmoak|twistingoak</c>.
    /// Builds the live WorldView scenery seeds, keeps Sculpt rocks, fixes camera/fog/resolution
    /// path, warms up, records frame times, captures a PNG, then quits — no mouse/keyboard.
    /// </summary>
    public sealed class OakSceneryPlayerCompare : MonoBehaviour
    {
        [Serializable]
        private sealed class Report
        {
            public string variant, unityVersion, platform, cpu, gpu, note;
            public int width, height, warmUpFrames, sampleFrames, oakInstances, pineInstances, rockInstances, tris, renderers;
            public float medianFrameMs, p95FrameMs, averageFrameMs, maxFrameMs, zoom, focusX, focusZ;
            public bool twistingOak, limestoneRocks;
            public string screenshot;
        }

        private const int WarmUpFrames = 180;
        private const int SampleFrames = 600;
        private const float ReviewZoom = 10f;
        private static readonly Vector3 ReviewFocus = new Vector3(22f, 0f, 28f);

        private readonly float[] samples = new float[SampleFrames];
        private int warm, sample;
        private bool sampling;
        private string variant, outDir;
        private int oakCount, pineCount, rockCount, tris, renderers;
        private Camera view;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyCliFlags()
        {
            string mode = CompareMode();
            if (mode == null) return;
            WorldArtFactory.UseMeshyLimestoneRocks = false;
            WorldArtFactory.UseMeshyTwistingOak = mode == "twistingoak";
            Debug.Log("Oak scenery compare flags · twisting=" + WorldArtFactory.UseMeshyTwistingOak + " limestone=false · mode=" + mode);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            string mode = CompareMode();
            if (mode == null) return;
            foreach (var client in UnityEngine.Object.FindObjectsByType<PrototypeClient>(FindObjectsSortMode.None))
                UnityEngine.Object.Destroy(client.gameObject);
            foreach (var map in UnityEngine.Object.FindObjectsByType<WorldView>(FindObjectsSortMode.None))
                UnityEngine.Object.Destroy(map.gameObject);
            foreach (var camera in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
                camera.enabled = false;
            var root = new GameObject("Oak scenery player compare");
            var compare = root.AddComponent<OakSceneryPlayerCompare>();
            compare.Begin(mode);
        }

        private static string CompareMode()
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (a == "--thrones-oak-compare" && i + 1 < args.Length) return Normalize(args[++i]);
                if (a.StartsWith("--thrones-oak-compare=", StringComparison.Ordinal))
                    return Normalize(a.Substring("--thrones-oak-compare=".Length));
            }
            return null;
        }

        private static string Normalize(string value)
        {
            value = (value ?? "").Trim().ToLowerInvariant();
            if (value == "realmoak" || value == "realm" || value == "before") return "realmoak";
            if (value == "twistingoak" || value == "twisting" || value == "after") return "twistingoak";
            return null;
        }

        private void Begin(string mode)
        {
            variant = mode;
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "oak-compare", variant));
            Directory.CreateDirectory(outDir);

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            Screen.SetResolution(1280, 800, FullScreenMode.Windowed);

            WorldArtFactory.UseMeshyLimestoneRocks = false;
            WorldArtFactory.UseMeshyTwistingOak = mode == "twistingoak";

            var cameraGo = new GameObject("Oak compare camera");
            cameraGo.transform.SetParent(transform, false);
            view = cameraGo.AddComponent<Camera>();
            var strategy = cameraGo.AddComponent<StrategyCamera>();
            strategy.blockInput = true;
            strategy.SetMapBounds(new Rect(0, 0, ReleaseVersion.WorldSize, ReleaseVersion.WorldSize));
            strategy.SetView(ReviewFocus, ReviewZoom, true);

            ApplyKingdomLighting();
            BuildSeededScenery();

            warm = 0;
            sample = 0;
            sampling = false;
            Debug.Log("Oak scenery compare ready · " + variant + " → " + outDir);
        }

        private void ApplyKingdomLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.51f, .60f, .66f);
            RenderSettings.ambientEquatorColor = new Color(.37f, .43f, .38f);
            RenderSettings.ambientGroundColor = new Color(.22f, .23f, .17f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(.32f, .43f, .44f);
            RenderSettings.fogStartDistance = 105;
            RenderSettings.fogEndDistance = 185;
            QualitySettings.shadowDistance = 110;
            QualitySettings.shadows = ShadowQuality.All;

            var sun = GameObject.Find("Sun");
            if (sun == null)
            {
                sun = new GameObject("Sun");
                var light = sun.AddComponent<Light>();
                light.type = LightType.Directional;
            }
            var sunLight = sun.GetComponent<Light>();
            if (sunLight != null)
            {
                sunLight.color = new Color(1, 0.94f, 0.79f);
                sunLight.intensity = 1.12f;
                sunLight.shadows = LightShadows.Soft;
                sunLight.shadowStrength = 0.58f;
                sun.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
            }
        }

        private void BuildSeededScenery()
        {
            var art = new WorldArtFactory();
            var scenery = new GameObject("Painted realm scenery · oak compare").transform;
            scenery.SetParent(transform, false);

            var treeRandom = new System.Random(431);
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
                    art.EnvironmentModel(scenery, pine ? "PineTree" : "OakTree",
                        new Vector3(p.x, TerrainHeight(p), p.y), scale, tint, yaw);
                    if (pine) pineCount++; else oakCount++;
                }
            }

            var rockRandom = new System.Random(919);
            for (int i = 0; i < 140; i++)
            {
                var p = new Vector2(2 + (float)rockRandom.NextDouble() * (ReleaseVersion.WorldSize - 4),
                    2 + (float)rockRandom.NextDouble() * (ReleaseVersion.WorldSize - 4));
                if (SceneryClearing(p)) continue;
                float scale = .18f + (float)rockRandom.NextDouble() * .35f;
                float yaw = (float)rockRandom.NextDouble() * 360;
                art.EnvironmentModel(scenery, "BorderRock",
                    new Vector3(p.x, TerrainHeight(p), p.y), scale, new Color(.50f, .53f, .40f), yaw);
                rockCount++;
            }

            art.BatchEnvironment(scenery);
            renderers = scenery.GetComponentsInChildren<Renderer>().Length;
            tris = 0;
            foreach (var filter in scenery.GetComponentsInChildren<MeshFilter>())
                if (filter.sharedMesh != null) tris += filter.sharedMesh.triangles.Length / 3;
        }

        private void Update()
        {
            if (view == null) return;
            if (!sampling)
            {
                warm++;
                if (warm < WarmUpFrames) return;
                sampling = true;
                sample = 0;
                return;
            }
            if (sample >= SampleFrames) return;
            samples[sample++] = Time.unscaledDeltaTime * 1000f;
            if (sample < SampleFrames) return;
            Finish();
        }

        private void Finish()
        {
            var sorted = new float[SampleFrames];
            Array.Copy(samples, sorted, SampleFrames);
            Array.Sort(sorted);
            float sum = 0f;
            for (int i = 0; i < SampleFrames; i++) sum += sorted[i];
            float median = SampleFrames % 2 == 0
                ? 0.5f * (sorted[SampleFrames / 2 - 1] + sorted[SampleFrames / 2])
                : sorted[SampleFrames / 2];
            float p95 = sorted[Mathf.Clamp(Mathf.CeilToInt(SampleFrames * 0.95f) - 1, 0, SampleFrames - 1)];

            string shot = Path.Combine(outDir, variant + "-gameplay-zoom.bmp");
            CaptureBmp(view, shot, 1280, 800);
            var report = new Report
            {
                variant = variant,
                unityVersion = Application.unityVersion,
                platform = Application.platform.ToString(),
                cpu = SystemInfo.processorType,
                gpu = SystemInfo.graphicsDeviceName,
                width = Screen.width,
                height = Screen.height,
                warmUpFrames = WarmUpFrames,
                sampleFrames = SampleFrames,
                oakInstances = oakCount,
                pineInstances = pineCount,
                rockInstances = rockCount,
                tris = tris,
                renderers = renderers,
                medianFrameMs = median,
                p95FrameMs = p95,
                averageFrameMs = sum / SampleFrames,
                maxFrameMs = sorted[SampleFrames - 1],
                zoom = ReviewZoom,
                focusX = ReviewFocus.x,
                focusZ = ReviewFocus.z,
                twistingOak = WorldArtFactory.UseMeshyTwistingOak,
                limestoneRocks = WorldArtFactory.UseMeshyLimestoneRocks,
                screenshot = shot,
                note = "Standalone oak compare · same seed/camera/fog/resolution · Sculpt rocks · no keyboard"
            };
            string json = Path.Combine(outDir, "performance.json");
            File.WriteAllText(json, JsonUtility.ToJson(report, true));
            File.WriteAllText(Path.Combine(outDir, "summary.txt"),
                "variant=" + variant
                + "\nmedianMs=" + median.ToString("0.000")
                + "\np95Ms=" + p95.ToString("0.000")
                + "\navgMs=" + report.averageFrameMs.ToString("0.000")
                + "\nmaxMs=" + report.maxFrameMs.ToString("0.000")
                + "\noaks=" + oakCount + " pines=" + pineCount + " rocks=" + rockCount
                + "\ntris=" + tris + " renderers=" + renderers
                + "\nshot=" + shot + "\n");
            Debug.Log("Oak scenery compare complete · " + json);
            Application.Quit();
        }

        private static void CaptureBmp(Camera camera, string path, int width, int height)
        {
            var target = new RenderTexture(width, height, 24);
            var prior = camera.targetTexture;
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            camera.targetTexture = prior;
            RenderTexture.active = null;
            target.Release();
            WriteBmp(path, image);
            Destroy(image);
        }

        private static void WriteBmp(string path, Texture2D image)
        {
            int width = image.width, height = image.height;
            int row = ((width * 3 + 3) / 4) * 4;
            int pixels = row * height;
            var pixelsRgb = image.GetPixels32();
            using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write((byte)'B'); writer.Write((byte)'M');
                writer.Write(54 + pixels); writer.Write(0); writer.Write(54);
                writer.Write(40); writer.Write(width); writer.Write(height);
                writer.Write((short)1); writer.Write((short)24); writer.Write(0);
                writer.Write(pixels); writer.Write(0); writer.Write(0); writer.Write(0); writer.Write(0);
                var rowBytes = new byte[row];
                for (int y = 0; y < height; y++)
                {
                    int srcY = y;
                    for (int x = 0; x < width; x++)
                    {
                        var c = pixelsRgb[srcY * width + x];
                        int o = x * 3;
                        rowBytes[o] = c.b; rowBytes[o + 1] = c.g; rowBytes[o + 2] = c.r;
                    }
                    writer.Write(rowBytes);
                }
            }
        }

        // Mirrored from WorldView.Environment / Relief so the player harness matches live placement.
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
            return Mathf.Min(distance, SegmentDistance(point, new Vector2(15, 15), new Vector2(19, 15)));
        }

        private static bool SceneryClearing(Vector2 p)
        {
            if (p.x < 32 && p.y < 12.8f || RoadDistance(p) < 2.3f || Mathf.Abs(p.x - 40) < 3 || Mathf.Abs(p.y - 40) < 3) return true;
            foreach (var at in Clearings) if (Vector2.Distance(p, at) < 3.4f) return true;
            for (int i = 0; i < 12; i++) if (Vector2.Distance(p, new Vector2(8 + i % 4 * 8, 18 + i / 4 * 8)) < 2.7f) return true;
            return false;
        }

        private static float TerrainHeight(Vector2 p)
        {
            float edge = Mathf.Min(p.x, p.y, ReleaseVersion.WorldSize - p.x, ReleaseVersion.WorldSize - p.y);
            if (edge < 1.5f || SceneryClearing(p)) return 0;
            float broad = Mathf.PerlinNoise(p.x * .085f + 19, p.y * .085f + 7);
            return -(.10f + .38f * broad) * Mathf.SmoothStep(0, 1, (edge - 1.5f) / 2);
        }
    }
}
