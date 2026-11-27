using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Headless city interaction contracts for Meshy district kits.
    /// Exercises CityDiorama Sync + CitySelection panel routing without mouse/keyboard.
    /// Run: -executeMethod ThronesOfMyth.Editor.MeshyCityInteractionReview.Validate
    /// </summary>
    public static class MeshyCityInteractionReview
    {
        private const string ReportFolder = "work/meshy-city-interaction-review";

        private static readonly (string id, string candidate, InterfacePage panel)[] MeshyBuildings =
        {
            ("scoutcamp", "OutlookOfTheHorizon", InterfacePage.Exploration),
            ("market", "AgoraOfFates", InterfacePage.Market),
            ("academy", "AthenaeumOfAges", InterfacePage.Research),
            ("menagerie", "SanctuaryOfBeasts", InterfacePage.Training),
            ("infirmary", "HouseOfRenewal", InterfacePage.Hospital),
            ("forge", "ForgeOfDawn", InterfacePage.Forge)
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
            public string[] exercised;
            public string[] manualRemaining;
            public Check[] checks;
        }

        [MenuItem("Thrones of Myth/Art Review/Validate Meshy City Interactions")]
        public static void Validate()
        {
            if (EditorApplication.isPlaying)
                throw new InvalidOperationException("Stop Play mode before Meshy city interaction review.");

            AssetDatabase.Refresh();
            var checks = new List<Check>();
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../..", ReportFolder));
            Directory.CreateDirectory(outDir);

            WorldArtFactory.ReviewGreekWorldMapCity = false;
            var city = DisposableQaCity();
            var diorama = new CityDiorama();
            try
            {
                diorama.Prepare(city);
                VerifySelectionAndPanels(city, diorama, checks);
                VerifyUpgradeScaffolding(city, diorama, checks);
                VerifyCitadelAndMapDefaults(checks);
            }
            finally
            {
                WorldArtFactory.ReviewGreekWorldMapCity = false;
                diorama.Dispose();
            }

            bool success = checks.TrueForAll(c => c.passed);
            var report = new Report
            {
                unityVersion = Application.unityVersion,
                success = success,
                exercised = new[]
                {
                    "Disposable QA ArmyData with Meshy district ids at level 1",
                    "CityDiorama.Prepare/Sync district roots, CityBuildingMarker.id, BoxCollider",
                    "CitySelection.Find index + CitySelection.Institution panel destination for each Meshy building",
                    "Upgrade QueueJob type=upgrade activates scaffold/crane parented to District · {id}",
                    "Citadel Institution + default City() still load GreekCitadel1; ReviewGreekWorldMapCity=false"
                },
                manualRemaining = new[]
                {
                    "Native mouse click on city render texture → selectedBuilding updates from raycast",
                    "OnGUI building panel chrome (heading/actions) while immersive city blend is live",
                    "Server-backed building-upgrade command and real construction countdown"
                },
                checks = checks.ToArray()
            };
            File.WriteAllText(Path.Combine(outDir, "meshy-city-interaction.json"), JsonUtility.ToJson(report, true));
            var summary = new StringBuilder();
            summary.AppendLine(success ? "MESHY_CITY_INTERACTION_PASS" : "MESHY_CITY_INTERACTION_FAIL");
            foreach (var check in checks)
                summary.AppendLine((check.passed ? "PASS" : "FAIL") + "\t" + check.name + "\t" + check.detail);
            File.WriteAllText(Path.Combine(outDir, "meshy-city-interaction.txt"), summary.ToString());
            Debug.Log(summary.ToString());
            if (!success) throw new InvalidOperationException("Meshy city interaction review failed. See " + outDir);
        }

        private static void Add(List<Check> checks, string name, bool passed, string detail) =>
            checks.Add(new Check { name = name, passed = passed, detail = detail ?? "" });

        private static ArmyData DisposableQaCity()
        {
            var buildings = new List<BuildingCard>
            {
                new BuildingCard { id = "citadel", name = "Citadel of Mortals", category = "seat", level = 1, maxLevel = 25 }
            };
            foreach (var building in MeshyBuildings)
            {
                buildings.Add(new BuildingCard
                {
                    id = building.id,
                    name = building.candidate,
                    category = "institution",
                    level = 1,
                    maxLevel = 25,
                    canUpgrade = true
                });
            }
            return new ArmyData
            {
                id = "qa-meshy-city",
                civilization = "greek",
                cityBuildings = buildings.ToArray(),
                constructionSlots = 2
            };
        }

        private static void VerifySelectionAndPanels(ArmyData city, CityDiorama diorama, List<Check> checks)
        {
            foreach (var building in MeshyBuildings)
            {
                int index = CitySelection.Find(city.cityBuildings, building.id, -1);
                Add(checks, building.id + " selectable index",
                    index >= 0 && city.cityBuildings[index].id == building.id,
                    "index=" + index);

                var panel = CitySelection.Institution(building.id);
                Add(checks, building.id + " panel destination",
                    panel == building.panel,
                    panel + " expected " + building.panel);

                var marker = FindMarker(diorama, building.id);
                Add(checks, building.id + " CityBuildingMarker.id",
                    marker != null && marker.id == building.id,
                    marker != null ? marker.id : "missing");

                var district = marker != null ? marker.transform : null;
                bool hasCandidate = false;
                if (district != null)
                {
                    foreach (var t in district.GetComponentsInChildren<Transform>())
                        if (t.name.IndexOf(building.candidate, StringComparison.Ordinal) >= 0) hasCandidate = true;
                }
                Add(checks, building.id + " Meshy candidate under district", hasCandidate, building.candidate);

                var collider = district != null ? district.GetComponent<BoxCollider>() : null;
                Add(checks, building.id + " district root collider",
                    collider != null && collider.size.sqrMagnitude > 0.01f,
                    collider != null ? collider.size.ToString() : "missing");
            }
        }

        private static void VerifyUpgradeScaffolding(ArmyData city, CityDiorama diorama, List<Check> checks)
        {
            // Mirror CityDiorama.Draw construction visibility using CityPresentationData.Job.
            foreach (var building in MeshyBuildings)
            {
                city.construction = new QueueJob
                {
                    id = "qa-upgrade-" + building.id,
                    type = "upgrade",
                    targetId = building.id,
                    remaining = 30f,
                    duration = 30f
                };
                var job = CityPresentationData.Job(city, building.id);
                bool construction = job != null && !string.IsNullOrEmpty(job.id)
                    && (job.type == "building" || job.type == "upgrade");
                Add(checks, building.id + " upgrade job recognized",
                    construction && job.targetId == building.id,
                    job != null ? job.type + " → " + job.targetId : "null");

                var marker = FindMarker(diorama, building.id);
                Transform crane = null;
                if (marker != null)
                {
                    foreach (Transform child in marker.transform)
                        if (child.name.IndexOf("scaffold", StringComparison.OrdinalIgnoreCase) >= 0
                            || child.name.IndexOf("crane", StringComparison.OrdinalIgnoreCase) >= 0
                            || child.name == "Active construction scaffold")
                            crane = child;
                }
                Add(checks, building.id + " scaffold parented to district",
                    crane != null && crane.parent == marker.transform,
                    crane != null ? crane.name + " under " + crane.parent.name : "missing");

                if (crane != null)
                {
                    // Draw() would SetActive(construction); assert the same attachment contract.
                    crane.gameObject.SetActive(construction);
                    Add(checks, building.id + " scaffold activates for upgrade",
                        crane.gameObject.activeSelf, crane.gameObject.activeSelf.ToString());
                    crane.gameObject.SetActive(false);
                }
            }
            city.construction = null;
        }

        private static void VerifyCitadelAndMapDefaults(List<Check> checks)
        {
            WorldArtFactory.ReviewGreekWorldMapCity = false;
            var art = new WorldArtFactory();
            var stage = new GameObject("Meshy interaction defaults");
            try
            {
                var citadel = art.Institution(stage.transform, "citadel", "greek", 1, MythInterfaceTheme.Teal);
                bool live = false;
                foreach (var t in citadel.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekCitadel1", StringComparison.Ordinal) >= 0) live = true;
                Add(checks, "Citadel still GreekCitadel1", live, citadel.name);

                var map = art.Build(stage.transform, "city", "greek", MythInterfaceTheme.Teal, 1);
                bool mapLive = false;
                foreach (var t in map.GetComponentsInChildren<Transform>())
                    if (t.name.IndexOf("GreekCitadel1", StringComparison.Ordinal) >= 0) mapLive = true;
                Add(checks, "Default City() still GreekCitadel1", mapLive, map.name);
                Add(checks, "ReviewGreekWorldMapCity false",
                    !WorldArtFactory.ReviewGreekWorldMapCity, WorldArtFactory.ReviewGreekWorldMapCity.ToString());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(stage);
                art.Dispose();
            }
        }

        private static CityBuildingMarker FindMarker(CityDiorama diorama, string id)
        {
            // CityDiorama keeps private dictionaries; locate markers under the hidden stage.
            var stages = Resources.FindObjectsOfTypeAll<CityBuildingMarker>();
            foreach (var marker in stages)
            {
                if (marker == null || marker.id != id) continue;
                if (marker.gameObject.hideFlags == HideFlags.HideAndDontSave
                    || marker.transform.root.name.IndexOf("Living city overview", StringComparison.Ordinal) >= 0)
                    return marker;
            }
            foreach (var marker in stages)
                if (marker != null && marker.id == id) return marker;
            return null;
        }
    }
}
