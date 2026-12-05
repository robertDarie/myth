using System.IO;
using UnityEditor;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Live kits stay under Resources/Art/Candidates (shipped). Review-only kits live under
    /// ArtCandidates (editor/review only) so they do not enter player builds.
    /// </summary>
    public static class MeshyCandidatePaths
    {
        public const string ResourcesRoot = "Assets/ThronesOfMyth/Resources/Art/Candidates";
        public const string ReviewRoot = "Assets/ThronesOfMyth/ArtCandidates";

        /// <summary>Stems intentionally kept out of Resources so they do not ship.</summary>
        public static readonly string[] ReviewOnlyStems =
        {
            "GreekWorldMapCity",   // ReviewGreekWorldMapCity default false; live uses GreekCitadel1
            "LimestoneRockCluster", // UseMeshyLimestoneRocks default false
            "ForsakenShelter",      // UseMeshyForsakenShelter default false
            "HouseOfRenewal",       // infirmary returns false before Meshy load
            "ForgeOfDawn"           // forge returns false before Meshy load
        };

        public static string Folder(string stem)
        {
            string review = ReviewRoot + "/" + stem;
            if (AssetDatabase.IsValidFolder(review)) return review;
            return ResourcesRoot + "/" + stem;
        }

        public static bool IsReviewOnlyStem(string stem)
        {
            for (int i = 0; i < ReviewOnlyStems.Length; i++)
                if (ReviewOnlyStems[i] == stem) return true;
            return false;
        }

        [MenuItem("Thrones of Myth/Art/Move Review-Only Candidates Out Of Resources")]
        public static void MoveReviewOnlyFromMenu()
        {
            int moved = MoveReviewOnlyCandidates();
            EditorUtility.DisplayDialog("Review-only candidates",
                moved + " folder(s) moved to ArtCandidates (outside Resources).", "OK");
        }

        /// <summary>Batch: -executeMethod ThronesOfMyth.Editor.MeshyCandidatePaths.MoveReviewOnlyFromCommandLine</summary>
        public static void MoveReviewOnlyFromCommandLine()
        {
            int moved = MoveReviewOnlyCandidates();
            UnityEngine.Debug.Log("Moved review-only Meshy candidates out of Resources: " + moved);
        }

        public static int MoveReviewOnlyCandidates()
        {
            if (!AssetDatabase.IsValidFolder(ReviewRoot))
            {
                string parent = "Assets/ThronesOfMyth";
                if (!AssetDatabase.IsValidFolder(parent))
                    throw new IOException("Missing " + parent);
                AssetDatabase.CreateFolder(parent, "ArtCandidates");
            }

            int moved = 0;
            foreach (string stem in ReviewOnlyStems)
            {
                string from = ResourcesRoot + "/" + stem;
                string to = ReviewRoot + "/" + stem;
                if (!AssetDatabase.IsValidFolder(from)) continue;
                if (AssetDatabase.IsValidFolder(to))
                {
                    UnityEngine.Debug.LogWarning("Skip move; already in ArtCandidates: " + stem);
                    continue;
                }
                string error = AssetDatabase.MoveAsset(from, to);
                if (!string.IsNullOrEmpty(error))
                    throw new IOException("Move " + stem + " failed: " + error);
                moved++;
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return moved;
        }
    }
}
