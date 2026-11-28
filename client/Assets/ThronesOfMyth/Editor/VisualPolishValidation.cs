using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    public static class VisualPolishValidation
    {
        public static void BuildWindowsReview()
        {
            Validate();
            WindowsPlaytestBuilder.BuildClientOnlyFromCommandLine();
        }
        public static void Validate()
        {
            var checks = new List<string>();
            var stage = new GameObject("Visual polish transform regression");
            var art = new WorldArtFactory();
            try
            {
                stage.transform.position = new Vector3(31, 7, -42);
                stage.transform.rotation = Quaternion.Euler(0, 37, 0);
                art.EnvironmentModel(stage.transform, "OakTree", new Vector3(0, 1.2f, 0), .26f, Color.white, 23);
                art.EnvironmentModel(stage.transform, "OakTree", new Vector3(6, 1.2f, 0), .65f, Color.white, 23);
                var small = BoundsIn(stage.transform.GetChild(0), stage.transform);
                var large = BoundsIn(stage.transform.GetChild(1), stage.transform);
                Require(Mathf.Abs(small.size.magnitude / large.size.magnitude - .4f) < .003f,
                    "Caller-owned tree scale survives candidate fitting", checks);
                Require(Mathf.Abs(small.min.y - 1.2f) < .003f && Mathf.Abs(large.min.y - 1.2f) < .003f,
                    "Candidate remains planted at caller terrain elevation", checks);
                WorldArtFactory.UseMeshyMapLandmarks = true;
                WorldArtFactory.UseMeshyForsakenShelter = false;
                var camp = art.Build(stage.transform, "camp", "forsaken-tier-4", Color.red);
                Require(camp.rigs.Count > 0 && !HasName(camp.transform, "ForsakenShelter"),
                    "Mobile Forsaken defaults to original troop silhouette", checks);
                var node = art.Build(stage.transform, "node", "food", Color.yellow);
                MeshFilter pad = null;
                foreach (var filter in node.GetComponentsInChildren<MeshFilter>())
                    if (filter.name == "Chamfered civic terrace") pad = filter;
                Require(pad != null && BoundsIn(pad.transform, node.transform).max.y > .019f,
                    "Resource pad top clears flat terrain instead of depth-fighting", checks);
                var beacon = art.Build(stage.transform, "flag", "connected", Color.blue);
                bool bakedReach = false;
                foreach (var line in beacon.GetComponentsInChildren<LineRenderer>(true))
                    for (int i = 0; i < line.positionCount; i++)
                        if (new Vector2(line.GetPosition(i).x, line.GetPosition(i).z).magnitude > 4.5f) bakedReach = true;
                Require(!bakedReach, "Beacon artwork contains no duplicate supply-reach ring", checks);
                Require(beacon.selection != null && beacon.FootprintRadius > .9f,
                    "Beacon retains selection footprint", checks);
                var fort = art.Build(stage.transform, "flag", "fort-connected", Color.blue);
                var stronghold = art.Build(stage.transform, "stronghold", "3", Color.red);
                Require(stronghold.FootprintRadius > fort.FootprintRadius * 1.35f,
                    "Stronghold remains larger than alliance fort", checks);
                var fortBounds = BoundsIn(fort.transform, fort.transform);
                var strongholdBounds = BoundsIn(stronghold.transform, stronghold.transform);
                Require(strongholdBounds.size.y > fortBounds.size.y * 1.15f || strongholdBounds.size.x > fortBounds.size.x * 1.35f,
                    "Stronghold silhouette stays distinct from alliance fort without labels", checks);
                var inactive = art.Build(stage.transform, "flag", "inactive", Color.gray);
                Require(inactive.FootprintRadius < beacon.FootprintRadius * 0.92f || BoundsIn(inactive.transform, inactive.transform).size.magnitude < BoundsIn(beacon.transform, beacon.transform).size.magnitude * 0.92f,
                    "Inactive beacon stays slimmer than a connected supply beacon", checks);
                string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../work/visual-polish-validation.txt"));
                Directory.CreateDirectory(Path.GetDirectoryName(output));
                File.WriteAllLines(output, checks);
                Debug.Log("VISUAL_POLISH_VALIDATION_PASS\n" + string.Join("\n", checks));
            }
            finally { UnityEngine.Object.DestroyImmediate(stage); art.Dispose(); }
        }
        private static void Require(bool value, string name, List<string> checks)
        {
            if (!value) throw new InvalidOperationException(name);
            checks.Add("PASS " + name);
        }
        private static bool HasName(Transform root, string name)
        {
            foreach (var child in root.GetComponentsInChildren<Transform>()) if (child.name.Contains(name)) return true;
            return false;
        }
        private static Bounds BoundsIn(Transform root, Transform reference)
        {
            var bounds = new Bounds(); bool first = true;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                var local = filter.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var corner = local.center + Vector3.Scale(local.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var point = reference.InverseTransformPoint(filter.transform.TransformPoint(corner));
                    if (first) { bounds = new Bounds(point, Vector3.zero); first = false; } else bounds.Encapsulate(point);
                }
            }
            return bounds;
        }
    }
}
