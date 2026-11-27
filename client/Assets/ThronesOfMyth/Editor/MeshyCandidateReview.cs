using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Headless / batch review for the first Meshy candidate group.
    /// Run: -executeMethod ThronesOfMyth.Editor.MeshyCandidateReview.ValidateAndCapture
    /// Prefer graphics-enabled batchmode (omit -nographics) for PNG captures.
    /// </summary>
    public static class MeshyCandidateReview
    {
        private const string ReportFolder = "work/meshy-candidate-review";
        private const string CitadelCandidateFolder = "Assets/ThronesOfMyth/ArtCandidates/GreekCityHall";
        private const string CitadelPrefabPath = CitadelCandidateFolder + "/GreekCityHallCandidate.prefab";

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
            public Check[] checks;
            public string[] interactiveHandoff;
            public string note;
        }

        [MenuItem("Thrones of Myth/Art Review/Validate Meshy Candidate Group")]
        public static void ValidateAndCapture()
        {
            if (EditorApplication.isPlaying)
                throw new InvalidOperationException("Stop Play mode before Meshy candidate review.");

            AssetDatabase.Refresh();
            var checks = new List<Check>();
            var shots = new List<string>();
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../..", ReportFolder));
            Directory.CreateDirectory(outDir);

            try
            {
                EnsureCandidateMaterials(checks);
                CreateCitadelCandidatePrefab(checks);
                CaptureCitadelCompare(outDir, shots, checks);
                CaptureOutlookCityPlot(outDir, shots, checks);
                CaptureWorldMapMarker(outDir, shots, checks);
                VerifyLiveCitadelUnchanged(checks);
            }
            finally
            {
                WorldArtFactory.ReviewGreekWorldMapCity = false;
            }

            bool success = checks.TrueForAll(c => c.passed);
            var report = new Report
            {
                unityVersion = Application.unityVersion,
                success = success,
                screenshots = shots.ToArray(),
                checks = checks.ToArray(),
                interactiveHandoff = new[]
                {
                    "Play mode: select Outlook of the Horizon (scoutcamp) in the Greek city diorama and confirm the building panel opens for scoutcamp.",
                    "Play mode: queue a scoutcamp upgrade and confirm the scaffold/crane overlays still attach to the district root.",
                    "Play mode: click-select the district collider and confirm CityBuildingMarker.id remains scoutcamp.",
                    "Play mode map: with ReviewGreekWorldMapCity left false, confirm live Greek cities still show GreekCitadel1.",
                    "Optional review build: set WorldArtFactory.ReviewGreekWorldMapCity=true before map spawn to eyeball the dedicated marker at play zoom."
                },
                note = "Batch review covers import, PBR metallic/smoothness, footprint/pivot/bounds, Citadel side-by-side, and review City() load. Native click/upgrade UX needs Play mode."
            };
            File.WriteAllText(Path.Combine(outDir, "meshy-candidate-review.json"), JsonUtility.ToJson(report, true));
            var summary = new StringBuilder();
            summary.AppendLine(success ? "MESHY_CANDIDATE_REVIEW_PASS" : "MESHY_CANDIDATE_REVIEW_FAIL");
            foreach (var check in checks) summary.AppendLine((check.passed ? "PASS" : "FAIL") + "\t" + check.name + "\t" + check.detail);
            File.WriteAllText(Path.Combine(outDir, "meshy-candidate-review.txt"), summary.ToString());
            Debug.Log(summary.ToString());
            if (!success) throw new InvalidOperationException("Meshy candidate review failed. See " + outDir);
        }

        private static void Add(List<Check> checks, string name, bool passed, string detail) =>
            checks.Add(new Check { name = name, passed = passed, detail = detail ?? "" });

        private static void EnsureCandidateMaterials(List<Check> checks)
        {
            foreach (var folder in new[]
            {
                "Assets/ThronesOfMyth/Resources/Art/Candidates/OutlookOfTheHorizon",
                "Assets/ThronesOfMyth/Resources/Art/Candidates/GreekWorldMapCity",
                CitadelCandidateFolder
            })
            {
                string stem = Path.GetFileName(folder);
                string fbx = folder + "/" + (folder.Contains("GreekCityHall") ? "GreekCityHallCandidate" : stem) + ".fbx";
                string albedo = folder + "/" + (folder.Contains("GreekCityHall") ? "GreekCityHall" : stem) + "_Albedo.png";
                string normal = folder + "/" + (folder.Contains("GreekCityHall") ? "GreekCityHall" : stem) + "_Normal.png";
                string ms = folder + "/" + (folder.Contains("GreekCityHall") ? "GreekCityHall" : stem) + "_MetallicSmoothness.png";
                Add(checks, stem + " FBX present", File.Exists(fbx), fbx);
                Add(checks, stem + " Albedo present", File.Exists(albedo), albedo);
                Add(checks, stem + " Normal present", File.Exists(normal), normal);
                Add(checks, stem + " MetallicSmoothness present", File.Exists(ms), ms);

                // Force reimport so MeshyCandidateImport wins after MythArtImporter exclusion.
                foreach (var path in new[] { albedo, normal, ms, fbx })
                {
                    if (File.Exists(path))
                        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }

                var albedoImp = AssetImporter.GetAtPath(albedo) as TextureImporter;
                var normalImp = AssetImporter.GetAtPath(normal) as TextureImporter;
                var msImp = AssetImporter.GetAtPath(ms) as TextureImporter;
                Add(checks, stem + " Albedo sRGB", albedoImp != null && albedoImp.sRGBTexture, albedo);
                Add(checks, stem + " Normal map type", normalImp != null && normalImp.textureType == TextureImporterType.NormalMap, normal);
                Add(checks, stem + " MetallicSmoothness linear+alpha",
                    msImp != null && !msImp.sRGBTexture && msImp.alphaSource == TextureImporterAlphaSource.FromInput, ms);

                var modelImp = AssetImporter.GetAtPath(fbx) as ModelImporter;
                Add(checks, stem + " model materialImportMode None",
                    modelImp != null && modelImp.materialImportMode == ModelImporterMaterialImportMode.None, fbx);
            }
        }

        private static void CreateCitadelCandidatePrefab(List<Check> checks)
        {
            string fbxPath = CitadelCandidateFolder + "/GreekCityHallCandidate.fbx";
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (source == null)
            {
                Add(checks, "Citadel candidate prefab", false, "FBX missing: " + fbxPath);
                return;
            }
            var root = PrefabUtility.InstantiatePrefab(source) as GameObject;
            if (root == null) root = UnityEngine.Object.Instantiate(source);
            root.name = "GreekCityHallCandidate";
            NormalizeCandidateScale(root, targetMaxAxis: 2.4f);
            var material = BuildEditorPbrMaterial(
                CitadelCandidateFolder + "/GreekCityHall_Albedo.png",
                CitadelCandidateFolder + "/GreekCityHall_Normal.png",
                CitadelCandidateFolder + "/GreekCityHall_MetallicSmoothness.png",
                "GreekCityHallCandidate");
            string matPath = CitadelCandidateFolder + "/GreekCityHallCandidate.mat";
            AssetDatabase.CreateAsset(UnityEngine.Object.Instantiate(material), matPath);
            var savedMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
            {
                var slots = new Material[Mathf.Max(1, renderer.sharedMaterials.Length)];
                for (int i = 0; i < slots.Length; i++) slots[i] = savedMat;
                renderer.sharedMaterials = slots;
            }
            PrefabUtility.SaveAsPrefabAsset(root, CitadelPrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            UnityEngine.Object.DestroyImmediate(material);
            AssetDatabase.SaveAssets();
            Add(checks, "Citadel candidate prefab created", File.Exists(CitadelPrefabPath), CitadelPrefabPath);
            Add(checks, "Citadel PBR material metallic map",
                savedMat != null && savedMat.HasProperty("_MetallicGlossMap") && savedMat.GetTexture("_MetallicGlossMap") != null,
                matPath);
        }

        private static Material BuildEditorPbrMaterial(string albedoPath, string normalPath, string msPath, string name)
        {
            var shader = Shader.Find("Standard");
            var material = new Material(shader != null ? shader : Shader.Find("Diffuse")) { name = name + " · Meshy PBR" };
            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);
            var ms = AssetDatabase.LoadAssetAtPath<Texture2D>(msPath);
            if (albedo != null) material.mainTexture = albedo;
            if (normal != null)
            {
                material.SetTexture("_BumpMap", normal);
                material.EnableKeyword("_NORMALMAP");
            }
            if (ms != null)
            {
                material.SetTexture("_MetallicGlossMap", ms);
                material.EnableKeyword("_METALLICGLOSSMAP");
                material.SetFloat("_Metallic", 1f);
                material.SetFloat("_GlossMapScale", 1f);
            }
            return material;
        }

        private static void CaptureCitadelCompare(string outDir, List<string> shots, List<Check> checks)
        {
            var live = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThronesOfMyth/Resources/Art/Models/GreekCitadel1.fbx");
            var candidate = AssetDatabase.LoadAssetAtPath<GameObject>(CitadelPrefabPath);
            if (live == null || candidate == null)
            {
                Add(checks, "Citadel compare assets", false, "live=" + (live != null) + " candidate=" + (candidate != null));
                return;
            }
            var stage = new GameObject("Citadel compare stage");
            Camera camera = null;
            Light sun = null;
            try
            {
                var left = PrefabUtility.InstantiatePrefab(live) as GameObject;
                if (left == null) left = UnityEngine.Object.Instantiate(live);
                left.name = "GreekCitadel1 · live";
                left.transform.SetParent(stage.transform, false);
                left.transform.localPosition = new Vector3(-1.6f, 0, 0);

                var right = PrefabUtility.InstantiatePrefab(candidate) as GameObject;
                if (right == null) right = UnityEngine.Object.Instantiate(candidate);
                right.name = "GreekCityHallCandidate · review";
                right.transform.SetParent(stage.transform, false);
                right.transform.localPosition = new Vector3(1.6f, 0, 0);
                // Prefer a fresh normalize/snap in the compare stage so nested FBX scale and
                // prefab scale composition cannot leave the candidate buried or undersized.
                NormalizeCandidateScale(right, targetMaxAxis: 2.2f);
                right.transform.localScale = Vector3.Scale(right.transform.localScale, Vector3.one * 1.05f);
                SnapToGround(right);

                var leftBounds = BoundsOf(left.transform);
                var rightBounds = BoundsOf(right.transform);
                float leftBottom = leftBounds.min.y;
                float rightBottom = rightBounds.min.y;
                Add(checks, "Citadel candidate ground pivot", Mathf.Abs(rightBottom) < 0.35f,
                    "candidate min.y=" + rightBottom.ToString("0.###") + " live min.y=" + leftBottom.ToString("0.###"));
                bool footprintOk =
                    rightBounds.size.x > leftBounds.size.x * 0.35f &&
                    rightBounds.size.z > leftBounds.size.z * 0.35f &&
                    rightBounds.size.x < leftBounds.size.x * 2.2f &&
                    rightBounds.size.z < leftBounds.size.z * 2.2f &&
                    rightBounds.size.y > 0.5f;
                Add(checks, "Citadel candidate footprint vs live", footprintOk,
                    "candidate size=" + rightBounds.size + " live size=" + leftBounds.size);

                var candMat = right.GetComponentInChildren<MeshRenderer>()?.sharedMaterial;
                Add(checks, "Citadel candidate keeps MetallicGlossMap",
                    candMat != null && candMat.GetTexture("_MetallicGlossMap") != null, candMat != null ? candMat.name : "null");

                // Live kit is role-tint; ensure we did not replace the Resources citadel asset.
                Add(checks, "Live GreekCitadel1 still role-tint path asset",
                    AssetDatabase.GetAssetPath(live).Replace('\\', '/').Contains("/Art/Models/GreekCitadel1.fbx"),
                    AssetDatabase.GetAssetPath(live));

                // Shared city-zoom framing: same sun + ortho camera for both models.
                var look = stage.transform.position + Vector3.up * 0.55f;
                camera = CreateReviewCamera(new Vector3(9.5f, 12.5f, -14.5f), look, 2.85f);
                sun = CreateSun();
                PlaceReviewLabel(stage.transform, camera, left.transform.position + Vector3.up * (leftBounds.size.y + 0.35f), "GreekCitadel1 · live");
                PlaceReviewLabel(stage.transform, camera, right.transform.position + Vector3.up * (rightBounds.size.y + 0.35f), "GreekCityHall · candidate");
                string shot = Path.Combine(outDir, "citadel-compare-city-camera.png");
                CaptureCamera(camera, shot, 1600, 1000);
                shots.Add(shot);
                Add(checks, "Citadel compare screenshot", File.Exists(shot), shot);

                // Candidate-only scale follow-up: match live citadel height so city-zoom labels align.
                float heightRatio = rightBounds.size.y / Mathf.Max(0.01f, leftBounds.size.y);
                if (heightRatio > 1.12f || heightRatio < 0.88f)
                {
                    float adjust = (leftBounds.size.y * 1.05f) / Mathf.Max(0.01f, rightBounds.size.y);
                    right.transform.localScale = Vector3.Scale(right.transform.localScale, Vector3.one * adjust);
                    SnapToGround(right);
                    rightBounds = BoundsOf(right.transform);
                    // Soften Meshy gloss on the candidate only for the adjusted capture.
                    foreach (var renderer in right.GetComponentsInChildren<MeshRenderer>())
                    {
                        var mat = renderer.sharedMaterial;
                        if (mat == null || !mat.HasProperty("_GlossMapScale")) continue;
                        mat = new Material(mat);
                        mat.SetFloat("_GlossMapScale", 0.55f);
                        renderer.sharedMaterial = mat;
                    }
                    PlaceReviewLabel(stage.transform, camera, right.transform.position + Vector3.up * (rightBounds.size.y + 0.35f), "GreekCityHall · scale+gloss");
                    string shot2 = Path.Combine(outDir, "citadel-compare-city-camera-adjusted.png");
                    CaptureCamera(camera, shot2, 1600, 1000);
                    shots.Add(shot2);
                    Add(checks, "Citadel compare adjusted screenshot", File.Exists(shot2),
                        "heightRatio was " + heightRatio.ToString("0.###") + " adjust=" + adjust.ToString("0.###") + " → " + shot2);
                }
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
            }
        }

        private static void CaptureOutlookCityPlot(string outDir, List<string> shots, List<Check> checks)
        {
            var art = new WorldArtFactory();
            var stage = new GameObject("Outlook city review");
            Camera camera = null;
            Light sun = null;
            try
            {
                var district = art.Institution(stage.transform, "scoutcamp", "greek", 1, MythInterfaceTheme.Teal);
                district.localPosition = new Vector3(0, 0, -5.5f); // CityDiorama DistrictPosition scoutcamp
                bool loadedPbr = false;
                foreach (Transform child in district.GetComponentsInChildren<Transform>())
                    if (child.name.IndexOf("OutlookOfTheHorizon", StringComparison.Ordinal) >= 0) loadedPbr = true;
                Add(checks, "Outlook wired through scoutcamp", loadedPbr, district.name);

                var bounds = BoundsOf(district);
                Add(checks, "Outlook plot footprint",
                    bounds.size.x < 3.2f && bounds.size.z < 3.2f && bounds.size.y < 4.5f,
                    bounds.size.ToString());
                Add(checks, "Outlook ground contact",
                    bounds.min.y > -0.4f && bounds.min.y < 0.45f,
                    "min.y=" + bounds.min.y.ToString("0.###"));

                // District always gets a stone plinth first; PBR lives on the Outlook child.
                MeshRenderer outlookRenderer = null;
                foreach (var renderer in district.GetComponentsInChildren<MeshRenderer>())
                {
                    if (renderer.transform.name.IndexOf("OutlookOfTheHorizon", StringComparison.Ordinal) >= 0
                        || (renderer.sharedMaterial != null && renderer.sharedMaterial.name.IndexOf("Meshy PBR", StringComparison.Ordinal) >= 0))
                    {
                        outlookRenderer = renderer;
                        break;
                    }
                }
                var mat = outlookRenderer != null ? outlookRenderer.sharedMaterial : null;
                Add(checks, "Outlook PBR MetallicGlossMap",
                    mat != null && mat.HasProperty("_MetallicGlossMap") && mat.GetTexture("_MetallicGlossMap") != null,
                    mat != null ? mat.name : "null");
                Add(checks, "Outlook not role-tint MythBrushwork",
                    mat != null && (mat.mainTexture == null || mat.mainTexture.name.IndexOf("MythBrushwork", StringComparison.Ordinal) < 0),
                    mat != null && mat.mainTexture != null ? mat.mainTexture.name : "no mainTex");

                // Selection collider contract mirrors CityDiorama.
                var collider = district.gameObject.AddComponent<BoxCollider>();
                var pick = new Bounds(Vector3.up * 0.3f, new Vector3(1.4f, 0.6f, 1.3f));
                foreach (var r in district.GetComponentsInChildren<Renderer>())
                {
                    var local = r.localBounds;
                    for (int corner = 0; corner < 8; corner++)
                        pick.Encapsulate(district.InverseTransformPoint(r.transform.TransformPoint(local.center + Vector3.Scale(local.extents, new Vector3((corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1)))));
                }
                collider.center = pick.center;
                collider.size = pick.size + Vector3.one * 0.08f;
                Add(checks, "Outlook selection collider sized from mesh",
                    collider.size.x > 0.4f && collider.size.y > 0.4f, collider.size.ToString());

                camera = CreateReviewCamera(new Vector3(4.5f, 5.5f, -5.5f), district.position + Vector3.up * 0.45f, 1.8f);
                sun = CreateSun();
                string shot = Path.Combine(outDir, "outlook-scoutcamp-city-camera.png");
                CaptureCamera(camera, shot, 1600, 1000);
                shots.Add(shot);
                Add(checks, "Outlook screenshot", File.Exists(shot), shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static void CaptureWorldMapMarker(string outDir, List<string> shots, List<Check> checks)
        {
            var stage = new GameObject("World map city paired review");
            Camera camera = null;
            Light sun = null;
            WorldArtFactory liveArt = null;
            WorldArtFactory reviewArt = null;
            try
            {
                // Same map zoom scale WorldView applies for cityLevel 3.
                float mapScale = 0.82f + 0.035f * 3f;

                WorldArtFactory.ReviewGreekWorldMapCity = false;
                liveArt = new WorldArtFactory();
                var live = liveArt.Build(stage.transform, "city", "greek", MythInterfaceTheme.Teal, 3);
                live.name = "GreekCitadel1 · current map marker";
                live.transform.localPosition = new Vector3(-2.4f, 0, 0);
                live.transform.localScale = Vector3.one * mapScale;
                bool liveCitadel = false;
                foreach (var t in live.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekCitadel1", StringComparison.Ordinal) >= 0) liveCitadel = true;
                Add(checks, "Paired default City() GreekCitadel1", liveCitadel, live.name);

                WorldArtFactory.ReviewGreekWorldMapCity = true;
                reviewArt = new WorldArtFactory();
                var review = reviewArt.Build(stage.transform, "city", "greek", MythInterfaceTheme.Teal, 3);
                review.name = "GreekWorldMapCity · dedicated marker";
                review.transform.localPosition = new Vector3(2.4f, 0, 0);
                review.transform.localScale = Vector3.one * mapScale;
                bool loaded = false;
                foreach (var t in review.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekWorldMapCity", StringComparison.Ordinal) >= 0) loaded = true;
                Add(checks, "Review City() loads GreekWorldMapCity", loaded, review.name);

                var liveBounds = BoundsOf(live.transform);
                var reviewBounds = BoundsOf(review.transform);
                Add(checks, "World marker silhouette height",
                    reviewBounds.size.y > 0.4f && reviewBounds.size.y < 6f, reviewBounds.size.ToString());
                bool footprintOk =
                    reviewBounds.size.x > liveBounds.size.x * 0.35f &&
                    reviewBounds.size.z > liveBounds.size.z * 0.35f &&
                    reviewBounds.size.x < liveBounds.size.x * 2.4f &&
                    reviewBounds.size.z < liveBounds.size.z * 2.4f;
                Add(checks, "World marker footprint vs live", footprintOk,
                    "candidate size=" + reviewBounds.size + " live size=" + liveBounds.size);

                var ring = review.selection != null ? review.selection.GetComponent<LineRenderer>() : null;
                Add(checks, "World marker selection ring present",
                    ring != null && ring.positionCount > 0,
                    ring != null ? "positions=" + ring.positionCount : "missing");

                // Label anchor: WorldView lifts city labels ~3.7 up from root (pre-scale local).
                var liveLabel = live.transform.position + Vector3.up * (3.7f * mapScale);
                var reviewLabel = review.transform.position + Vector3.up * (3.7f * mapScale);
                Add(checks, "World marker label anchor above mesh",
                    reviewLabel.y > reviewBounds.center.y,
                    "anchor.y=" + reviewLabel.y.ToString("0.###") + " meshTop.y=" + reviewBounds.max.y.ToString("0.###"));
                Add(checks, "World marker label clears mesh top",
                    reviewLabel.y >= reviewBounds.max.y - 0.05f,
                    "anchor.y=" + reviewLabel.y.ToString("0.###") + " meshTop.y=" + reviewBounds.max.y.ToString("0.###"));

                var mat = review.GetComponentInChildren<MeshRenderer>()?.sharedMaterial;
                Add(checks, "World marker PBR MetallicGlossMap",
                    mat != null && mat.GetTexture("_MetallicGlossMap") != null, mat != null ? mat.name : "null");

                var look = stage.transform.position + Vector3.up * 0.55f;
                camera = CreateReviewCamera(new Vector3(10f, 12f, -12f), look, 3.6f);
                sun = CreateSun();
                PlaceReviewLabel(stage.transform, camera, liveLabel, "Mason · GreekCitadel1");
                PlaceReviewLabel(stage.transform, camera, reviewLabel, "Mason · GreekWorldMapCity");
                MarkLabelAnchor(stage.transform, liveLabel);
                MarkLabelAnchor(stage.transform, reviewLabel);

                string shot = Path.Combine(outDir, "greek-world-map-marker-compare.png");
                CaptureCamera(camera, shot, 1600, 1000);
                shots.Add(shot);
                Add(checks, "World marker paired screenshot", File.Exists(shot), shot);

                // Keep the solo candidate shot for continuity with prior handoff docs.
                string solo = Path.Combine(outDir, "greek-world-map-city-marker.png");
                File.Copy(shot, solo, true);
                shots.Add(solo);

                // Candidate-only follow-up: drop Meshy gloss so the dedicated marker reads matte
                // like the live citadel kit under the same ShowcaseDistrict arch.
                foreach (var renderer in review.GetComponentsInChildren<MeshRenderer>())
                {
                    var glossMat = renderer.sharedMaterial;
                    if (glossMat == null || glossMat.name.IndexOf("Meshy PBR", StringComparison.Ordinal) < 0) continue;
                    if (!glossMat.HasProperty("_GlossMapScale")) continue;
                    glossMat = new Material(glossMat);
                    glossMat.SetFloat("_GlossMapScale", 0.45f);
                    if (glossMat.HasProperty("_Metallic")) glossMat.SetFloat("_Metallic", 0.35f);
                    renderer.sharedMaterial = glossMat;
                }
                PlaceReviewLabel(stage.transform, camera, review.transform.position + Vector3.up * (reviewBounds.size.y + 0.25f),
                    "GreekWorldMapCity · gloss-adjusted");
                string shot2 = Path.Combine(outDir, "greek-world-map-marker-compare-adjusted.png");
                CaptureCamera(camera, shot2, 1600, 1000);
                shots.Add(shot2);
                Add(checks, "World marker adjusted screenshot", File.Exists(shot2),
                    "GlossMapScale=0.45 Metallic=0.35 on Meshy PBR only → " + shot2);
            }
            finally
            {
                WorldArtFactory.ReviewGreekWorldMapCity = false;
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                liveArt?.Dispose();
                reviewArt?.Dispose();
            }
        }

        private static void PlaceReviewLabel(Transform parent, Camera camera, Vector3 worldPosition, string text)
        {
            var go = new GameObject("ReviewLabel · " + text);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPosition;
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 48;
            tm.characterSize = 0.045f;
            tm.anchor = TextAnchor.LowerCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Color.white;
            if (camera != null) go.transform.rotation = Quaternion.LookRotation(camera.transform.forward);
            else go.transform.rotation = Quaternion.Euler(25f, -35f, 0f);
        }

        private static void MarkLabelAnchor(Transform parent, Vector3 worldPosition)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "LabelAnchor";
            go.transform.SetParent(parent, false);
            go.transform.position = worldPosition;
            go.transform.localScale = Vector3.one * 0.18f;
            var col = go.GetComponent<Collider>();
            if (col != null) UnityEngine.Object.DestroyImmediate(col);
            var renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                var shader = Shader.Find("Unlit/Color") ?? Shader.Find("Standard");
                renderer.sharedMaterial = new Material(shader) { color = new Color(1f, 0.85f, 0.25f) };
            }
        }

        private static void VerifyLiveCitadelUnchanged(List<Check> checks)
        {
            WorldArtFactory.ReviewGreekWorldMapCity = false;
            var art = new WorldArtFactory();
            var stage = new GameObject("Live citadel gameplay check");
            try
            {
                var cityDistrict = art.Institution(stage.transform, "citadel", "greek", 1, MythInterfaceTheme.Teal);
                bool live = false;
                foreach (var t in cityDistrict.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekCitadel1", StringComparison.Ordinal) >= 0) live = true;
                Add(checks, "Gameplay citadel still GreekCitadel1", live, cityDistrict.name);

                var mapActor = art.Build(stage.transform, "city", "greek", MythInterfaceTheme.Teal, 1);
                bool mapLive = false;
                foreach (var t in mapActor.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekCitadel1", StringComparison.Ordinal) >= 0) mapLive = true;
                Add(checks, "Default City() still GreekCitadel1", mapLive, mapActor.name);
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

        /// <summary>
        /// Meshy FBX exports often arrive with a nested 0.01 file-scale node. Prefer renderer
        /// world bounds for the rescale basis, then snap the lowest mesh vertex to y=0.
        /// </summary>
        private static void NormalizeCandidateScale(GameObject root, float targetMaxAxis)
        {
            var world = BoundsOf(root.transform);
            float worldMax = Mathf.Max(world.size.x, Mathf.Max(world.size.y, world.size.z));
            if (worldMax < targetMaxAxis * 0.7f || worldMax > targetMaxAxis * 1.45f)
            {
                float basis = worldMax > 1e-5f ? worldMax : 0.01f;
                root.transform.localScale *= targetMaxAxis / basis;
            }
            SnapToGround(root);
        }

        private static void SnapToGround(GameObject root)
        {
            float minY = float.PositiveInfinity;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.sharedMesh == null) continue;
                var b = filter.sharedMesh.bounds;
                Vector3[] corners =
                {
                    new Vector3(b.min.x, b.min.y, b.min.z), new Vector3(b.min.x, b.min.y, b.max.z),
                    new Vector3(b.min.x, b.max.y, b.min.z), new Vector3(b.min.x, b.max.y, b.max.z),
                    new Vector3(b.max.x, b.min.y, b.min.z), new Vector3(b.max.x, b.min.y, b.max.z),
                    new Vector3(b.max.x, b.max.y, b.min.z), new Vector3(b.max.x, b.max.y, b.max.z)
                };
                foreach (var corner in corners)
                {
                    float y = filter.transform.TransformPoint(corner).y;
                    if (y < minY) minY = y;
                }
            }
            if (float.IsInfinity(minY)) return;
            root.transform.position += new Vector3(0f, -minY, 0f);
        }

        private static Camera CreateReviewCamera(Vector3 localOffset, Vector3 lookAt, float orthoSize)
        {
            var go = new GameObject("Meshy review camera");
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
            var go = new GameObject("Meshy review sun");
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
            UnityEngine.Object.DestroyImmediate(target);
        }
    }
}
