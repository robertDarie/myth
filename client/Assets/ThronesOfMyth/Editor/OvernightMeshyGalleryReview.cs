using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Places every overnight Meshy candidate through the live ImportedPbrCandidate path
    /// (same materials + fit scale as the kingdom map) and writes PNGs for playtest review.
    /// Run: -executeMethod ThronesOfMyth.Editor.OvernightMeshyGalleryReview.Capture
    /// Menu: Thrones of Myth/Art Review/Capture Overnight Meshy Gallery
    /// </summary>
    public static class OvernightMeshyGalleryReview
    {
        private const string ReportFolder = "docs/qa/evidence/overnight-meshy-gallery";

        // Overnight waves 1–3 from docs/qa/overnight-art/MESHY_LEDGER.md (34 kits).
        private static readonly (string stem, string wave, string spawnHint, float ortho)[] Kits =
        {
            ("GodbreakerStronghold", "wave1", "kind=stronghold", 7.2f),
            ("PassGateway", "wave1", "site gate-*", 4.2f),
            ("PassSeal", "wave1", "sealed gate / corridor plug", 4.2f),
            ("PassWallStraight", "wave1", "PassWallStraight()", 3.2f),
            ("PassWallCorner", "wave1", "PassWallCorner()", 3.2f),
            ("PassWallEnd", "wave1", "PassWallEnd()", 3.2f),
            ("ForsakenCampStation", "wave1", "forsaken-tier-N-station", 3.4f),
            ("AllianceSignal", "wave1", "flag connected|inactive", 3.2f),
            ("ProvinceCliffFace", "wave2", "ProvinceRidge()", 4.0f),
            ("PitStoneLedge", "wave2", "EnvironmentModel PitLedge", 2.8f),
            ("RidgeEndRock", "wave2", "EnvironmentModel RidgeRock", 2.8f),
            ("BrushOliveCluster", "wave2", "EnvironmentModel OliveBrush", 2.6f),
            ("DistinctScreeBoulder", "wave2", "EnvironmentModel ScreeBoulder", 2.4f),
            ("CypressGrove", "wave2", "EnvironmentModel CypressGrove", 3.6f),
            ("PassMouthScree", "wave2", "EnvironmentModel PassScree", 2.8f),
            ("DryGrassTuft", "wave2", "EnvironmentModel DryGrass", 2.0f),
            ("PitFloorSlab", "wave2", "EnvironmentModel PitFloor", 2.6f),
            ("FoodResourceNode", "wave3", "kind=node food", 3.0f),
            ("WoodResourceNode", "wave3", "kind=node wood", 3.0f),
            ("StoneResourceNode", "wave3", "kind=node stone", 3.0f),
            ("GoldResourceNode", "wave3", "kind=node gold", 3.0f),
            ("NorthernPineCluster", "wave3", "EnvironmentModel PineTree", 3.8f),
            ("RuinColumnPair", "wave3", "finding ruin-*", 3.2f),
            ("CavernMouth", "wave3", "finding cavern-*", 3.6f),
            ("SettlementHut", "wave3", "finding settlement-*", 3.2f),
            ("HeatherBrushCluster", "wave3", "EnvironmentModel HeatherBrush", 2.4f),
            ("FlatStonePlateau", "wave3", "EnvironmentModel StonePlateau", 3.0f),
            ("WatchfireBeacon", "wave3", "flag fallback after AllianceSignal", 3.0f),
            ("BrokenArchFragment", "wave3", "finding ruin fallback", 3.2f),
            ("CoastalRockStack", "wave3", "EnvironmentModel CoastalRock", 2.8f),
            ("WheatSheafStack", "wave3", "packed accent (food dressing)", 2.2f),
            ("TimberFencePost", "wave3", "packed accent (border prop)", 2.0f),
            ("ClayAmphoraStack", "wave3", "packed accent (trade prop)", 2.2f),
            ("MarbleBoulderField", "wave3", "EnvironmentModel MarbleBoulder", 2.6f),
        };

        [Serializable]
        private sealed class Entry
        {
            public string stem;
            public string wave;
            public string spawnHint;
            public string screenshot;
            public bool loaded;
            public int triangles;
            public string bounds;
            public string detail;
        }

        [Serializable]
        private sealed class Report
        {
            public string unityVersion;
            public bool success;
            public string outputFolder;
            public Entry[] kits;
        }

        [MenuItem("Thrones of Myth/Art Review/Capture Overnight Meshy Gallery")]
        public static void Capture()
        {
            if (EditorApplication.isPlaying)
                throw new InvalidOperationException("Stop Play mode before overnight Meshy gallery capture.");

            AssetDatabase.Refresh();
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../..", ReportFolder));
            Directory.CreateDirectory(outDir);

            var method = typeof(WorldArtFactory).GetMethod(
                "ImportedPbrCandidate",
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                new[] { typeof(Transform), typeof(string), typeof(float?) },
                null);
            if (method == null)
                throw new InvalidOperationException("WorldArtFactory.ImportedPbrCandidate not found.");

            WorldArtFactory.UseMeshyMapLandmarks = true;
            WorldArtFactory.UseMeshyResourceNodes = true;
            WorldArtFactory.UseMeshyTwistingOak = true;

            var entries = new List<Entry>();
            int failed = 0;
            foreach (var kit in Kits)
            {
                var entry = CaptureOne(outDir, method, kit.stem, kit.wave, kit.spawnHint, kit.ortho);
                entries.Add(entry);
                if (!entry.loaded) failed++;
                Debug.Log((entry.loaded ? "GALLERY_OK" : "GALLERY_MISS") + "\t" + kit.stem + "\t" + entry.detail);
            }

            WriteIndexHtml(outDir, entries);
            var report = new Report
            {
                unityVersion = Application.unityVersion,
                success = failed == 0,
                outputFolder = outDir.Replace('\\', '/'),
                kits = entries.ToArray()
            };
            File.WriteAllText(Path.Combine(outDir, "gallery-report.json"), JsonUtility.ToJson(report, true));

            var summary = new StringBuilder();
            summary.AppendLine(failed == 0 ? "OVERNIGHT_MESHY_GALLERY_PASS" : "OVERNIGHT_MESHY_GALLERY_FAIL");
            summary.AppendLine("folder\t" + outDir);
            summary.AppendLine("kits\t" + entries.Count + "\tfailed\t" + failed);
            foreach (var e in entries)
                summary.AppendLine((e.loaded ? "OK" : "MISS") + "\t" + e.stem + "\t" + e.screenshot + "\ttris~" + e.triangles + "\t" + e.detail);
            File.WriteAllText(Path.Combine(outDir, "gallery-report.txt"), summary.ToString());
            Debug.Log(summary.ToString());
            if (failed > 0)
                throw new InvalidOperationException("Overnight Meshy gallery missed " + failed + " kits. See " + outDir);
        }

        private static Entry CaptureOne(string outDir, MethodInfo method, string stem, string wave, string spawnHint, float ortho)
        {
            string shotName = wave + "_" + stem + ".png";
            string shotPath = Path.Combine(outDir, shotName);
            var entry = new Entry
            {
                stem = stem,
                wave = wave,
                spawnHint = spawnHint,
                screenshot = shotName,
                loaded = false,
                triangles = 0,
                bounds = "",
                detail = ""
            };

            string folder = "Assets/ThronesOfMyth/Resources/Art/Candidates/" + stem;
            string fbx = folder + "/" + stem + ".fbx";
            if (!File.Exists(fbx))
            {
                entry.detail = "missing FBX " + fbx;
                return entry;
            }

            foreach (var path in new[]
                     {
                         folder + "/" + stem + "_Albedo.png",
                         folder + "/" + stem + "_Normal.png",
                         folder + "/" + stem + "_MetallicSmoothness.png",
                         fbx
                     })
            {
                if (File.Exists(path))
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }

            var art = new WorldArtFactory();
            var stage = new GameObject("Overnight gallery · " + stem);
            Camera camera = null;
            Light sun = null;
            try
            {
                // Flat plot pad so the kit reads the way it sits on kingdom terrain.
                var pad = GameObject.CreatePrimitive(PrimitiveType.Plane);
                pad.name = "Plot pad";
                pad.transform.SetParent(stage.transform, false);
                pad.transform.localScale = new Vector3(1.4f, 1f, 1.4f);
                var padRenderer = pad.GetComponent<Renderer>();
                var padMat = new Material(Shader.Find("Standard"))
                {
                    color = new Color(0.42f, 0.50f, 0.36f)
                };
                padMat.SetFloat("_Metallic", 0f);
                padMat.SetFloat("_Glossiness", 0.04f);
                padRenderer.sharedMaterial = padMat;
                UnityEngine.Object.DestroyImmediate(pad.GetComponent<Collider>());

                var mount = new GameObject("Candidate mount").transform;
                mount.SetParent(stage.transform, false);
                bool ok = (bool)method.Invoke(art, new object[] { mount, stem, null });
                if (!ok)
                {
                    entry.detail = "ImportedPbrCandidate returned false";
                    return entry;
                }

                int tris = 0;
                Bounds bounds = new Bounds(mount.position, Vector3.zero);
                bool any = false;
                foreach (var filter in mount.GetComponentsInChildren<MeshFilter>())
                {
                    if (filter.sharedMesh == null) continue;
                    tris += filter.sharedMesh.triangles.Length / 3;
                    var renderer = filter.GetComponent<Renderer>();
                    if (renderer == null || !renderer.enabled) continue;
                    if (!any) { bounds = renderer.bounds; any = true; }
                    else bounds.Encapsulate(renderer.bounds);
                }

                Vector3 lookAt = any
                    ? new Vector3(bounds.center.x, Mathf.Max(0.35f, bounds.center.y), bounds.center.z)
                    : Vector3.up * 0.8f;
                float span = any ? Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z) : 2f;
                float size = Mathf.Max(ortho, span * 0.85f + 0.6f);
                ApplyKingdomGalleryLighting();
                camera = CreateCamera(new Vector3(size * 1.15f, size * 1.05f, -size * 1.15f), lookAt, size);
                sun = CreateSun();
                var fill = CreateFill();
                try
                {
                    Capture(camera, shotPath, 1280, 860);
                }
                finally
                {
                    if (fill != null) UnityEngine.Object.DestroyImmediate(fill.gameObject);
                }

                entry.loaded = File.Exists(shotPath);
                entry.triangles = tris;
                entry.bounds = any ? bounds.size.ToString("F2") : "empty";
                entry.detail = entry.loaded ? "ok" : "png write failed";
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }

            return entry;
        }

        private static void WriteIndexHtml(string outDir, List<Entry> entries)
        {
            var html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang=\"en\"><head><meta charset=\"utf-8\"/>");
            html.AppendLine("<title>Overnight Meshy gallery — Thrones of Myth</title>");
            html.AppendLine("<style>");
            html.AppendLine("body{margin:0;padding:24px;font:15px/1.45 Georgia,serif;background:#10161a;color:#e8efe8}");
            html.AppendLine("h1{font-size:1.6rem;margin:0 0 .35rem} p{color:#a9b7ad;margin:0 0 1.4rem}");
            html.AppendLine(".grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(320px,1fr));gap:18px}");
            html.AppendLine("figure{margin:0;background:#182228;border:1px solid #2a3940;padding:10px}");
            html.AppendLine("img{display:block;width:100%;height:auto;background:#0c1215}");
            html.AppendLine("figcaption{margin-top:8px} strong{display:block} .meta{color:#8fa097;font-size:.86rem}");
            html.AppendLine("</style></head><body>");
            html.AppendLine("<h1>Overnight Meshy gallery</h1>");
            html.AppendLine("<p>In-engine captures via WorldArtFactory.ImportedPbrCandidate (live map materials + fit). " +
                            entries.Count + " kits.</p>");
            html.AppendLine("<div class=\"grid\">");
            foreach (var e in entries)
            {
                html.AppendLine("<figure>");
                if (e.loaded)
                    html.AppendLine("<img src=\"" + e.screenshot + "\" alt=\"" + e.stem + "\"/>");
                else
                    html.AppendLine("<div style=\"aspect-ratio:1280/860;display:grid;place-items:center;color:#c87\">MISSING</div>");
                html.AppendLine("<figcaption><strong>" + e.stem + "</strong>");
                html.AppendLine("<div class=\"meta\">" + e.wave + " · " + e.spawnHint + "<br/>tris~" + e.triangles +
                                " · " + e.bounds + "</div></figcaption>");
                html.AppendLine("</figure>");
            }
            html.AppendLine("</div></body></html>");
            File.WriteAllText(Path.Combine(outDir, "index.html"), html.ToString());
        }

        /// <summary>
        /// Match WorldView kingdom ambient so Meshy PBR does not render as a lone harsh key light.
        /// </summary>
        private static void ApplyKingdomGalleryLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.52f, 0.60f, 0.66f);
            RenderSettings.ambientEquatorColor = new Color(0.38f, 0.44f, 0.38f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.20f, 0.15f);
            // Soft fill under a warm key — closer to Meshy's IBL than a lone harsh sun.
            RenderSettings.ambientIntensity = 0.95f;
            RenderSettings.reflectionIntensity = 0.28f;
            RenderSettings.fog = false;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowDistance = 48f;
            QualitySettings.shadowResolution = UnityEngine.ShadowResolution.High;
            QualitySettings.antiAliasing = 4;
        }

        private static Camera CreateCamera(Vector3 offset, Vector3 lookAt, float ortho)
        {
            var go = new GameObject("Overnight Meshy gallery camera");
            var camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = ortho;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 160f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            // Softer meadow-sky backdrop; less crushed contrast than near-black.
            camera.backgroundColor = new Color(0.28f, 0.38f, 0.42f);
            camera.allowHDR = false;
            camera.allowMSAA = true;
            camera.transform.position = lookAt + offset;
            camera.transform.LookAt(lookAt);
            return camera;
        }

        private static Light CreateSun()
        {
            var go = new GameObject("Overnight Meshy gallery sun");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.93f, 0.76f);
            light.intensity = 1.18f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.48f;
            light.shadowBias = 0.05f;
            light.shadowNormalBias = 0.4f;
            go.transform.rotation = Quaternion.Euler(48f, -38f, 0f);
            return light;
        }

        private static Light CreateFill()
        {
            var go = new GameObject("Overnight Meshy gallery fill");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.62f, 0.74f, 0.88f);
            light.intensity = 0.34f;
            light.shadows = LightShadows.None;
            go.transform.rotation = Quaternion.Euler(18f, 140f, 0f);
            return light;
        }

        private static void Capture(Camera camera, string path, int width, int height)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                throw new InvalidOperationException("PNG capture needs graphics-enabled Unity batch (omit -nographics).");
            var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
            {
                antiAliasing = 4
            };
            target.Create();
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
            UnityEngine.Object.DestroyImmediate(target);
            UnityEngine.Object.DestroyImmediate(image);
        }
    }
}
