using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Android max-size overrides for Meshy PBR candidates. Keeps landmark/civic albedos
    /// readable at play zoom; downsizes scenery, accents, and metallic-smoothness maps.
    /// Does not touch HUD, portraits, or CommanderAtlas (outside Candidates).
    /// </summary>
    public static class AndroidCandidateTextureOverrides
    {
        // Live map landmarks / districts / resource nodes — stay sharper on device.
        private static readonly HashSet<string> LandmarkStems = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "FrontierFort", "AllianceSignal", "WatchfireBeacon", "SupplyBeacon",
            "PassGateway", "PassSeal", "PassWallStraight", "PassWallEnd", "PassWallCorner",
            "GodbreakerStronghold", "ForsakenCampStation", "CavernMouth",
            "RuinColumnPair", "BrokenArchFragment", "SettlementHut",
            "AgoraOfFates", "AthenaeumOfAges", "SanctuaryOfBeasts", "OutlookOfTheHorizon",
            "FoodResourceNode", "WoodResourceNode", "StoneResourceNode", "GoldResourceNode",
            "ProvinceCliffFace"
        };

        [MenuItem("Thrones of Myth/Build/Apply Android Candidate Texture Overrides")]
        public static void ApplyFromMenu()
        {
            string report = Apply();
            EditorUtility.DisplayDialog("Android texture overrides", report, "OK");
        }

        /// <summary>Batch: -executeMethod ThronesOfMyth.Editor.AndroidCandidateTextureOverrides.ApplyFromCommandLine</summary>
        public static void ApplyFromCommandLine()
        {
            UnityEngine.Debug.Log(Apply());
        }

        public static string Apply()
        {
            var roots = new[]
            {
                MeshyCandidatePaths.ResourcesRoot,
                MeshyCandidatePaths.ReviewRoot
            };
            int touched = 0, scanned = 0;
            var log = new StringBuilder();
            foreach (string root in roots)
            {
                if (!AssetDatabase.IsValidFolder(root)) continue;
                string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { root });
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.IsNullOrEmpty(path)) continue;
                    if (path.IndexOf("/Candidates/", StringComparison.OrdinalIgnoreCase) < 0
                        && path.IndexOf("/ArtCandidates/", StringComparison.OrdinalIgnoreCase) < 0)
                        continue;
                    // Ignore FBX sidecar maps; packed PBR names are authoritative.
                    if (path.IndexOf(".fbm/", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (importer == null) continue;
                    scanned++;
                    string stem = StemFromPath(path);
                    int max = MaxFor(path, stem);
                    var android = new TextureImporterPlatformSettings
                    {
                        name = "Android",
                        overridden = true,
                        maxTextureSize = max,
                        resizeAlgorithm = TextureResizeAlgorithm.Mitchell,
                        format = TextureImporterFormat.ASTC_6x6,
                        compressionQuality = (int)TextureCompressionQuality.Normal,
                        allowsAlphaSplitting = false
                    };
                    var existing = importer.GetPlatformTextureSettings("Android");
                    if (existing != null && existing.overridden && existing.maxTextureSize == max
                        && existing.format == TextureImporterFormat.ASTC_6x6)
                        continue;
                    importer.SetPlatformTextureSettings(android);
                    // Metallic maps rarely need HQ BC on editor; keep default platform but
                    // allow Android override to dominate device builds.
                    if (path.IndexOf("MetallicSmoothness", StringComparison.OrdinalIgnoreCase) >= 0
                        && importer.maxTextureSize > 1024)
                        importer.maxTextureSize = 1024;
                    importer.SaveAndReimport();
                    touched++;
                    log.AppendLine(max + "\t" + path);
                }
            }
            string summary = "Android candidate texture overrides: scanned=" + scanned + " touched=" + touched;
            UnityEngine.Debug.Log(summary + "\n" + log);
            string outDir = Path.GetFullPath(Path.Combine(Directory.GetParent(Application.dataPath).Parent.FullName,
                "docs", "qa", "evidence", "android-size"));
            Directory.CreateDirectory(outDir);
            File.WriteAllText(Path.Combine(outDir, "android-texture-overrides.txt"), summary + "\n" + log);
            return summary;
        }

        private static string StemFromPath(string assetPath)
        {
            // .../Candidates/Stem/Stem_Albedo.png or .../ArtCandidates/Stem/...
            string norm = assetPath.Replace('\\', '/');
            int idx = norm.IndexOf("/Candidates/", StringComparison.OrdinalIgnoreCase);
            if (idx < 0) idx = norm.IndexOf("/ArtCandidates/", StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return "";
            string rest = norm.Substring(idx);
            int slash = rest.IndexOf('/', 1);
            if (slash < 0) return "";
            rest = rest.Substring(slash + 1);
            int next = rest.IndexOf('/');
            return next < 0 ? rest : rest.Substring(0, next);
        }

        private static int MaxFor(string path, string stem)
        {
            bool metallic = path.IndexOf("MetallicSmoothness", StringComparison.OrdinalIgnoreCase) >= 0;
            bool normal = path.IndexOf("_Normal", StringComparison.OrdinalIgnoreCase) >= 0
                || path.IndexOf("Normal.", StringComparison.OrdinalIgnoreCase) >= 0;
            bool landmark = LandmarkStems.Contains(stem);

            if (metallic) return landmark ? 512 : 256;
            if (landmark) return normal ? 1024 : 1024;
            // Scenery / accents / review-only kits
            if (normal) return 512;
            return 512;
        }
    }
}
