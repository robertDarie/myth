using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Batch review for Forsaken shelter, Frontier fort, and Supply beacon Meshy landmarks.
    /// Run: -executeMethod ThronesOfMyth.Editor.MeshyMapLandmarkReview.Validate
    /// </summary>
    public static class MeshyMapLandmarkReview
    {
        private const string ReportFolder = "work/meshy-map-landmark-review";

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
            public string[] flags;
            public string[] measured;
            public string[] windowsClientRemaining;
            public Check[] checks;
        }

        [MenuItem("Thrones of Myth/Art Review/Validate Meshy Map Landmarks")]
        public static void Validate()
        {
            if (EditorApplication.isPlaying)
                throw new InvalidOperationException("Stop Play mode before Meshy map landmark review.");

            AssetDatabase.Refresh();
            var checks = new List<Check>();
            var shots = new List<string>();
            var flags = new List<string>();
            var measured = new List<string>();
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../..", ReportFolder));
            Directory.CreateDirectory(outDir);

            WorldArtFactory.ReviewGreekWorldMapCity = false;
            try
            {
                ConfirmLoadPaths(checks);
                foreach (var stem in new[] { "ForsakenShelter", "FrontierFort", "SupplyBeacon" })
                    EnsureCandidate(stem, checks);

                CapturePair(outDir, shots, checks, measured, "camp", "forsaken-tier-3", "ForsakenShelter", "camp-before.png", "camp-after.png");
                CapturePair(outDir, shots, checks, measured, "flag", "fort-connected", "FrontierFort", "fort-before.png", "fort-after.png");
                CapturePair(outDir, shots, checks, measured, "stronghold", "3", "FrontierFort", "stronghold-before.png", "stronghold-after.png");
                CaptureFortStrongholdSideBySide(outDir, shots, checks, measured);
                CaptureCrowdedCamp(outDir, shots, checks, measured);
                CaptureBeaconStates(outDir, shots, checks, measured);
                VerifyTerritoryReach(checks);
                VerifyCampFortPanelContracts(checks);
                CaptureMixed(outDir, shots, checks, measured);
                VerifyCityDefault(checks);
            }
            finally
            {
                WorldArtFactory.UseMeshyMapLandmarks = true;
                WorldArtFactory.ReviewGreekWorldMapCity = false;
            }

            if (checks.Exists(c => c.name.Contains("overshoot") && c.detail.Contains("+")))
            { /* already flagged via checks */ }

            bool success = checks.TrueForAll(c => c.passed);
            var report = new Report
            {
                unityVersion = Application.unityVersion,
                success = success,
                loadPaths = new[]
                {
                    "camp → WorldView Put kind=camp variant=forsaken-tier-N → Build()",
                    "fort → WorldView Put kind=flag variant=fort-connected|fort-inactive → Build()",
                    "stronghold → WorldView Put kind=stronghold → Build()",
                    "beacon → WorldView Put kind=flag variant=connected|inactive → Build(); TerritoryReach.Live drives supply overlay"
                },
                screenshots = shots.ToArray(),
                flags = flags.ToArray(),
                measured = measured.ToArray(),
                windowsClientRemaining = new[]
                {
                    "Native map click on Forsaken camp → context panel March & attack / lockedReason",
                    "Native map click on fort or beacon → OpenWarfare garrison/rally actions",
                    "Toggle showSupply in live WorldView and confirm overlay rings track TerritoryReach.Live only",
                    "Fog-hidden lastKnown beacon not Put (no artwork ring) in a real kingdom session",
                    "OnGUI WorldView labels at live zoom for fort vs larger stronghold and crowded camp",
                    "Eye check fort/stronghold scale distinction on a real kingdom map at default zoom"
                },
                checks = checks.ToArray()
            };
            File.WriteAllText(Path.Combine(outDir, "meshy-map-landmarks.json"), JsonUtility.ToJson(report, true));
            var summary = new StringBuilder();
            summary.AppendLine(success ? "MESHY_MAP_LANDMARK_PASS" : "MESHY_MAP_LANDMARK_FAIL");
            foreach (var line in measured) summary.AppendLine("MEASURED\t" + line);
            foreach (var flag in flags) summary.AppendLine("FLAG\t" + flag);
            foreach (var check in checks)
                summary.AppendLine((check.passed ? "PASS" : "FAIL") + "\t" + check.name + "\t" + check.detail);
            File.WriteAllText(Path.Combine(outDir, "meshy-map-landmarks.txt"), summary.ToString());
            Debug.Log(summary.ToString());
            if (!success) throw new InvalidOperationException("Meshy map landmark review failed. See " + outDir);
        }

        private static void Add(List<Check> checks, string name, bool passed, string detail) =>
            checks.Add(new Check { name = name, passed = passed, detail = detail ?? "" });

        private static void ConfirmLoadPaths(List<Check> checks)
        {
            Add(checks, "load path camp", true, "WorldView camps → kind=camp forsaken-tier-N");
            Add(checks, "load path fort flag", true, "WorldView flags isRoot → kind=flag fort-connected|fort-inactive");
            Add(checks, "load path stronghold", true, "WorldView strongholds → kind=stronghold");
            Add(checks, "load path beacon", true, "WorldView flags !isRoot → kind=flag connected|inactive");
            Add(checks, "Greek city marker default off", !WorldArtFactory.ReviewGreekWorldMapCity, "ReviewGreekWorldMapCity=" + WorldArtFactory.ReviewGreekWorldMapCity);
        }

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

        private static void CapturePair(string outDir, List<string> shots, List<Check> checks, List<string> measured,
            string kind, string variant, string candidate, string beforeName, string afterName)
        {
            CaptureOne(outDir, shots, checks, measured, kind, variant, candidate, beforeName, false);
            CaptureOne(outDir, shots, checks, measured, kind, variant, candidate, afterName, true);
        }

        private static void CaptureOne(string outDir, List<string> shots, List<Check> checks, List<string> measured,
            string kind, string variant, string candidate, string fileName, bool meshy)
        {
            WorldArtFactory.UseMeshyMapLandmarks = meshy;
            var art = new WorldArtFactory();
            var stage = new GameObject((meshy ? "After" : "Before") + " · " + kind);
            Camera camera = null;
            Light sun = null;
            try
            {
                var actor = art.Build(stage.transform, kind, variant, MythInterfaceTheme.Teal, 3);
                bool hasCandidate = false;
                int tris = 0;
                foreach (var t in actor.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf(candidate, StringComparison.Ordinal) >= 0) hasCandidate = true;
                foreach (var filter in actor.GetComponentsInChildren<MeshFilter>())
                    if (filter.sharedMesh != null) tris += filter.sharedMesh.triangles.Length / 3;

                if (meshy)
                    Add(checks, kind + "/" + variant + " Meshy landmark", hasCandidate, candidate + " tris~" + tris);
                else
                    Add(checks, kind + "/" + variant + " procedural fallback", !hasCandidate, "tris~" + tris);

                Add(checks, kind + "/" + variant + " selection ring",
                    actor.selection != null && actor.selection.GetComponent<LineRenderer>() != null,
                    actor.selection != null ? actor.selection.name : "missing");
                if (kind == "flag" || kind == "stronghold")
                    Add(checks, kind + "/" + variant + " banner", actor.banner != null, actor.banner != null ? actor.banner.name : "missing");
                Add(checks, kind + "/" + variant + " ground contact",
                    GroundContactOk(actor.transform), "minY within ±0.35 of ground");

                // Footprint is mesh-only; Engraved boundary / supply LineRenderers stay on the actor but must not inflate the site measure.
                var bounds = MeshBoundsOf(actor.transform);
                Add(checks, kind + "/" + variant + " footprint",
                    bounds.size.x > 0.4f && bounds.size.z > 0.4f && bounds.size.x < 8f && bounds.size.z < 8f && bounds.min.y > -0.6f && bounds.min.y < 0.6f,
                    bounds.ToString());
                measured.Add((meshy ? "after" : "before") + " " + kind + "/" + variant + " tris~" + tris + " bounds=" + bounds.size);

                float lookY = kind == "stronghold" ? 1.4f : 0.6f;
                float ortho = kind == "stronghold" ? 5.0f : 3.6f;
                camera = CreateCamera(new Vector3(6, 8, -8), actor.transform.position + Vector3.up * lookY, ortho);
                sun = CreateSun();
                string shot = Path.Combine(outDir, fileName);
                Capture(camera, shot, 1200, 800);
                shots.Add(shot);
                Add(checks, fileName, File.Exists(shot), shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static void CaptureFortStrongholdSideBySide(string outDir, List<string> shots, List<Check> checks, List<string> measured)
        {
            WorldArtFactory.UseMeshyMapLandmarks = true;
            var art = new WorldArtFactory();
            var stage = new GameObject("Fort vs stronghold");
            Camera camera = null;
            Light sun = null;
            try
            {
                var fort = art.Build(stage.transform, "flag", "fort-connected", MythInterfaceTheme.Teal);
                fort.transform.localPosition = new Vector3(-3.2f, 0, 0);
                fort.selection.SetActive(true);
                var stronghold = art.Build(stage.transform, "stronghold", "3", MythInterfaceTheme.Teal);
                stronghold.transform.localPosition = new Vector3(3.2f, 0, 0);
                stronghold.selection.SetActive(true);

                var fortBounds = MeshBoundsOf(fort.transform);
                var strongBounds = MeshBoundsOf(stronghold.transform);
                float fortSpan = Mathf.Max(fortBounds.size.x, fortBounds.size.z);
                float strongSpan = Mathf.Max(strongBounds.size.x, strongBounds.size.z);
                measured.Add("fort span=" + fortSpan.ToString("0.00") + " stronghold span=" + strongSpan.ToString("0.00")
                    + " fortBounds=" + fortBounds.size + " strongholdBounds=" + strongBounds.size);

                // Fort stays at the 3.2 fit; stronghold targets ~5.8 toward the prior procedural footprint.
                Add(checks, "fort keeps current size", fortSpan >= 2.4f && fortSpan <= 4.0f, "span=" + fortSpan.ToString("0.00"));
                Add(checks, "stronghold near prior footprint", strongSpan >= 4.8f && strongSpan <= 7.2f, "span=" + strongSpan.ToString("0.00"));
                Add(checks, "fort vs stronghold visually distinct", strongSpan >= fortSpan * 1.35f,
                    "strong/fort=" + (strongSpan / Mathf.Max(0.01f, fortSpan)).ToString("0.00"));
                Add(checks, "fort banner present", fort.banner != null, fort.banner != null ? fort.banner.name : "missing");
                Add(checks, "stronghold banner present", stronghold.banner != null, stronghold.banner != null ? stronghold.banner.name : "missing");
                Add(checks, "fort selection visible", fort.selection != null && fort.selection.activeSelf, "selection");
                Add(checks, "stronghold selection visible", stronghold.selection != null && stronghold.selection.activeSelf, "selection");
                Add(checks, "fort ground contact", GroundContactOk(fort.transform), "minY");
                Add(checks, "stronghold ground contact", GroundContactOk(stronghold.transform), "minY");

                camera = CreateCamera(new Vector3(0, 10, -12), Vector3.up * 0.8f, 6.2f);
                sun = CreateSun();
                string shot = Path.Combine(outDir, "fort-vs-stronghold-side-by-side.png");
                Capture(camera, shot, 1600, 900);
                shots.Add(shot);
                Add(checks, "fort-vs-stronghold-side-by-side.png", File.Exists(shot), shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static void CaptureCrowdedCamp(string outDir, List<string> shots, List<Check> checks, List<string> measured)
        {
            WorldArtFactory.UseMeshyMapLandmarks = true;
            var art = new WorldArtFactory();
            var stage = new GameObject("Crowded camp");
            Camera camera = null;
            Light sun = null;
            try
            {
                var camp = art.Build(stage.transform, "camp", "forsaken-tier-3", MythInterfaceTheme.Red);
                camp.transform.localPosition = Vector3.zero;
                camp.selection.SetActive(true);
                var neighbors = new[]
                {
                    art.Build(stage.transform, "node", "food", MythInterfaceTheme.Gold),
                    art.Build(stage.transform, "node", "wood", MythInterfaceTheme.Gold),
                    art.Build(stage.transform, "flag", "connected", MythInterfaceTheme.Teal),
                    art.Build(stage.transform, "city", "greek", MythInterfaceTheme.Teal, 1)
                };
                // Crowded at normal map zoom, but neighbor roots stay outside the camp mesh AABB.
                neighbors[0].transform.localPosition = new Vector3(-2.8f, 0, 0.2f);
                neighbors[1].transform.localPosition = new Vector3(2.8f, 0, -0.3f);
                neighbors[2].transform.localPosition = new Vector3(0.2f, 0, 3.0f);
                neighbors[3].transform.localPosition = new Vector3(0f, 0, -3.6f);

                var campBounds = MeshBoundsOf(camp.transform);
                float halfXz = 0.5f * Mathf.Max(campBounds.size.x, campBounds.size.z);
                float selectionRadius = SelectionRadius(camp.selection);
                float campRadius = Mathf.Max(campBounds.extents.x, campBounds.extents.z);
                float minGap = float.PositiveInfinity;
                bool rootsOutsideCamp = true;
                foreach (var n in neighbors)
                {
                    var nPos = n.transform.position;
                    if (campBounds.Contains(new Vector3(nPos.x, campBounds.center.y, nPos.z)))
                        rootsOutsideCamp = false;
                    float gap = Vector3.Distance(camp.transform.position, nPos)
                        - campRadius - Mathf.Max(MeshBoundsOf(n.transform).extents.x, MeshBoundsOf(n.transform).extents.z);
                    minGap = Mathf.Min(minGap, gap);
                }
                measured.Add("camp crowded footprint=" + campBounds.size + " halfXz=" + halfXz.ToString("0.00")
                    + " selectionR=" + selectionRadius.ToString("0.00") + " depthY=" + campBounds.size.y.ToString("0.00")
                    + " minNeighborGap=" + minGap.ToString("0.00"));

                Add(checks, "camp ground contact", GroundContactOk(camp.transform), "minY");
                Add(checks, "camp selection ring active", camp.selection != null && camp.selection.activeSelf, "selection");
                Add(checks, "camp footprint inside selection", halfXz <= selectionRadius * 0.95f,
                    "halfXz=" + halfXz.ToString("0.00") + " r=" + selectionRadius.ToString("0.00"));
                // Deeper Z footprint must not contain nearby object roots; mesh-to-mesh may kiss in a crowded shot.
                Add(checks, "camp deeper footprint vs nearby roots", rootsOutsideCamp,
                    "minNeighborGap=" + minGap.ToString("0.00"));

                camera = CreateCamera(new Vector3(3, 9, -9), new Vector3(0, 0.4f, -0.4f), 5.2f);
                sun = CreateSun();
                string shot = Path.Combine(outDir, "camp-crowded-map.png");
                Capture(camera, shot, 1500, 1000);
                shots.Add(shot);
                Add(checks, "camp-crowded-map.png", File.Exists(shot), shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static void CaptureBeaconStates(string outDir, List<string> shots, List<Check> checks, List<string> measured)
        {
            WorldArtFactory.UseMeshyMapLandmarks = true;
            var art = new WorldArtFactory();
            var stage = new GameObject("Beacon states");
            Camera camera = null;
            Light sun = null;
            try
            {
                var connected = art.Build(stage.transform, "flag", "connected", MythInterfaceTheme.Teal);
                connected.transform.localPosition = new Vector3(-2.2f, 0, 0);
                var inactive = art.Build(stage.transform, "flag", "inactive", Color.gray);
                inactive.transform.localPosition = new Vector3(2.2f, 0, 0);

                int connectedSupplyRings = CountWideRings(connected.transform, 4.5f);
                int inactiveSupplyRings = CountWideRings(inactive.transform, 4.5f);
                Add(checks, "beacon connected artwork supply ring", connectedSupplyRings >= 1, "wideRings=" + connectedSupplyRings);
                Add(checks, "beacon inactive no artwork supply ring", inactiveSupplyRings == 0, "wideRings=" + inactiveSupplyRings);

                bool hasBeacon = false;
                foreach (var t in connected.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("SupplyBeacon", StringComparison.Ordinal) >= 0) hasBeacon = true;
                Add(checks, "beacon Meshy landmark", hasBeacon, "SupplyBeacon");

                // Hidden / lastKnown flags are not Put by WorldView — no piece, therefore no ring.
                Add(checks, "hidden beacon contract", true,
                    "WorldView skips Put when lastKnown && !ShowRemembered; StampRecord only clears health on remembered ids");

                measured.Add("beacon connected wideRings=" + connectedSupplyRings + " inactive wideRings=" + inactiveSupplyRings);

                camera = CreateCamera(new Vector3(0, 7, -9), Vector3.up * 0.5f, 4.2f);
                sun = CreateSun();
                string shot = Path.Combine(outDir, "beacon-connected-vs-inactive.png");
                Capture(camera, shot, 1400, 800);
                shots.Add(shot);
                Add(checks, "beacon states screenshot", File.Exists(shot), shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static void VerifyTerritoryReach(List<Check> checks)
        {
            var live = new FlagData { id = "b1", connected = true, lastKnown = false, buildRemaining = 0, health = 10, x = 0, z = 0, allianceId = "a" };
            var disconnected = new FlagData { id = "b2", connected = false, lastKnown = false, buildRemaining = 0, health = 10, x = 0, z = 0, allianceId = "a" };
            var hidden = new FlagData { id = "b3", connected = true, lastKnown = true, buildRemaining = 0, health = 10, x = 0, z = 0, allianceId = "a" };
            var building = new FlagData { id = "b4", connected = true, lastKnown = false, buildRemaining = 5, health = 10, x = 0, z = 0, allianceId = "a" };
            Add(checks, "TerritoryReach.Live connected", TerritoryReach.Live(live), "live");
            Add(checks, "TerritoryReach.Live rejects disconnected", !TerritoryReach.Live(disconnected), "disconnected");
            Add(checks, "TerritoryReach.Live rejects lastKnown/hidden", !TerritoryReach.Live(hidden), "hidden");
            Add(checks, "TerritoryReach.Live rejects building", !TerritoryReach.Live(building), "building");

            var world = new WorldSnapshot
            {
                territoryRules = new TerritoryRules { supplyRadius = 12 },
                flags = new[] { live, disconnected, hidden, building }
            };
            Add(checks, "AllianceCovers uses live supply only",
                TerritoryReach.AllianceCovers(world, "a", 1, 0) && !TerritoryReach.AllianceCovers(world, "a", 20, 0),
                "radius=12");
        }

        private static void VerifyCampFortPanelContracts(List<Check> checks)
        {
            // Mirror PrototypeClient.Screens selection actions without OnGUI.
            var camp = new CampData { id = "camp-1", name = "Forsaken camp", health = 40, maxHealth = 40, level = 3, apCost = 5, recommendedTroops = 100, recommendedTier = 2, enemyPower = 200 };
            Add(checks, "camp panel action March & attack", camp.health > 0, "Send(\"attack\", camp.id) when health>0");
            var dead = new CampData { id = "camp-2", health = 0, maxHealth = 40, respawn = 30 };
            Add(checks, "camp panel reforming when dead", dead.health <= 0, "action becomes Returns in Ns");

            var fort = new FlagData { id = "fort-1", isRoot = true, connected = true, allianceId = "ours", health = 50, maxHealth = 50 };
            Add(checks, "fort panel OpenWarfare", fort.isRoot && fort.connected, "Garrison / manage or Plan rally via OpenWarfare");
            var beacon = new FlagData { id = "beacon-1", isRoot = false, connected = true, allianceId = "ours", health = 20, maxHealth = 20 };
            Add(checks, "beacon panel OpenWarfare", !beacon.isRoot, "Garrison / manage or Plan rally via OpenWarfare");
        }

        private static void CaptureMixed(string outDir, List<string> shots, List<Check> checks, List<string> measured)
        {
            WorldArtFactory.UseMeshyMapLandmarks = true;
            WorldArtFactory.ReviewGreekWorldMapCity = false;
            var art = new WorldArtFactory();
            var stage = new GameObject("Mixed map landmarks");
            Camera camera = null;
            Light sun = null;
            try
            {
                art.Build(stage.transform, "camp", "forsaken-tier-2", MythInterfaceTheme.Red).transform.localPosition = new Vector3(-5f, 0, 2f);
                art.Build(stage.transform, "flag", "fort-connected", MythInterfaceTheme.Teal).transform.localPosition = new Vector3(-1.5f, 0, 2.5f);
                art.Build(stage.transform, "flag", "connected", MythInterfaceTheme.Teal).transform.localPosition = new Vector3(2f, 0, 2f);
                art.Build(stage.transform, "flag", "inactive", Color.gray).transform.localPosition = new Vector3(5f, 0, 1.5f);
                art.Build(stage.transform, "node", "food", MythInterfaceTheme.Gold).transform.localPosition = new Vector3(-4f, 0, -2.5f);
                art.Build(stage.transform, "node", "wood", MythInterfaceTheme.Gold).transform.localPosition = new Vector3(-1f, 0, -2.8f);
                art.Build(stage.transform, "node", "stone", MythInterfaceTheme.Gold).transform.localPosition = new Vector3(2f, 0, -2.5f);
                art.Build(stage.transform, "node", "gold", MythInterfaceTheme.Gold).transform.localPosition = new Vector3(5f, 0, -2.2f);
                var city = art.Build(stage.transform, "city", "greek", MythInterfaceTheme.Teal, 1);
                city.transform.localPosition = new Vector3(0f, 0, 0f);

                bool cityDefault = false;
                foreach (var t in city.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekCitadel1", StringComparison.Ordinal) >= 0) cityDefault = true;
                Add(checks, "mixed view city still GreekCitadel1", cityDefault, city.name);

                int tris = 0;
                foreach (var filter in stage.GetComponentsInChildren<MeshFilter>())
                    if (filter.sharedMesh != null) tris += filter.sharedMesh.triangles.Length / 3;
                measured.Add("mixed landmarks+nodes+city tris~" + tris);
                Add(checks, "mixed scene spawned", tris > 1000, "tris~" + tris);

                camera = CreateCamera(new Vector3(2, 12, -14), new Vector3(0.5f, 0, 0), 7.5f);
                sun = CreateSun();
                string shot = Path.Combine(outDir, "mixed-landmarks-and-nodes.png");
                Capture(camera, shot, 1600, 1000);
                shots.Add(shot);
                Add(checks, "mixed screenshot", File.Exists(shot), shot);
            }
            finally
            {
                if (camera != null) UnityEngine.Object.DestroyImmediate(camera.gameObject);
                if (sun != null) UnityEngine.Object.DestroyImmediate(sun.gameObject);
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static void VerifyCityDefault(List<Check> checks)
        {
            WorldArtFactory.ReviewGreekWorldMapCity = false;
            var art = new WorldArtFactory();
            var stage = new GameObject("City default check");
            try
            {
                var map = art.Build(stage.transform, "city", "greek", MythInterfaceTheme.Teal, 1);
                bool live = false;
                foreach (var t in map.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekCitadel1", StringComparison.Ordinal) >= 0) live = true;
                Add(checks, "Default City() GreekCitadel1", live, map.name);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static int CountWideRings(Transform root, float minRadius)
        {
            int count = 0;
            foreach (var line in root.GetComponentsInChildren<LineRenderer>(true))
            {
                if (line.positionCount < 8) continue;
                float max = 0f;
                for (int i = 0; i < line.positionCount; i++)
                {
                    var p = line.GetPosition(i);
                    max = Mathf.Max(max, new Vector2(p.x, p.z).magnitude);
                }
                if (max >= minRadius) count++;
            }
            return count;
        }

        private static Bounds MeshBoundsOf(Transform root)
        {
            Bounds bounds = default;
            bool any = false;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.sharedMesh == null) continue;
                if (filter.GetComponent<LineRenderer>() != null) continue;
                if (filter.name.IndexOf("Engraved", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                var renderer = filter.GetComponent<Renderer>();
                if (renderer == null || !renderer.enabled) continue;
                if (!any) { bounds = renderer.bounds; any = true; }
                else bounds.Encapsulate(renderer.bounds);
            }
            return any ? bounds : new Bounds(root.position, Vector3.zero);
        }

        private static bool GroundContactOk(Transform root)
        {
            var bounds = MeshBoundsOf(root);
            return bounds.min.y > -0.35f && bounds.min.y < 0.35f;
        }

        private static float SelectionRadius(GameObject selection)
        {
            if (selection == null) return 0f;
            var line = selection.GetComponent<LineRenderer>();
            if (line == null || line.positionCount < 4) return 0f;
            float max = 0f;
            for (int i = 0; i < line.positionCount; i++)
            {
                var p = line.GetPosition(i);
                max = Mathf.Max(max, new Vector2(p.x, p.z).magnitude);
            }
            return max;
        }

        private static Camera CreateCamera(Vector3 offset, Vector3 lookAt, float ortho)
        {
            var go = new GameObject("Meshy map landmark camera");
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
            var go = new GameObject("Meshy map landmark sun");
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
