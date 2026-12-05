using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Batch: move review-only kits out of Resources, then apply Android texture overrides.
    /// -executeMethod ThronesOfMyth.Editor.AndroidSizeReducePass.RunFromCommandLine
    /// </summary>
    public static class AndroidSizeReducePass
    {
        public static void RunFromCommandLine()
        {
            int moved = MeshyCandidatePaths.MoveReviewOnlyCandidates();
            string texture = AndroidCandidateTextureOverrides.Apply();
            Debug.Log("Android size reduce pass complete. movedReviewOnly=" + moved + " · " + texture);
        }
    }
}
