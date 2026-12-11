using System.IO;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Local reversible Ione preview captures on the Frontier Captain rig.
    /// Batch: -executeMethod ThronesOfMyth.Editor.TimberRoadIoneReviewCapture.CaptureFromCommandLine
    /// Writes under docs/qa/evidence/timber-road-world/encore/morning/ione/ — not a roster change.
    /// </summary>
    public static class TimberRoadIoneReviewCapture
    {
        public static void CaptureFromCommandLine()
        {
            string project = Directory.GetParent(Application.dataPath).FullName;
            string repository = Directory.GetParent(project).FullName;
            string folder = Path.Combine(repository, "docs", "qa", "evidence", "timber-road-world", "encore", "morning", "ione");
            Directory.CreateDirectory(folder);
            Directory.CreateDirectory(Path.Combine(folder, "clip"));

            if (!CaptainPresentation.Available)
                throw new System.Exception("Frontier Captain presentation missing");

            using (var current = new CaptainPresentation(false, Vector3.zero))
            using (var ione = new CaptainPresentation(true, new Vector3(80f, 0f, 0f)))
            {
                // Identical lighting / camera / scale: portrait, three-quarter, gameplay zoom.
                SavePair(folder, "01-portrait", current, ione, 0f, "Idle", 4.55f, 0f, 720, 960);
                SavePair(folder, "02-three-quarter", current, ione, 38f, "Ready", 4.55f, 0f, 720, 960);
                SavePair(folder, "03-gameplay-zoom", current, ione, 18f, "Idle", 7.2f, 0.15f, 960, 720);

                // Idle → walk proxy → turn → stop. Frontier Captain has no Walk clip.
                RecordMotion(folder, ione);
            }

            File.WriteAllText(Path.Combine(folder, "MESH_VS_NEW_ART.md"),
                "# Ione preview — mesh vs new art\n\n"
                + "Local trial only. Existing Frontier Captain rig + materials. Not a roster replace.\n\n"
                + "## Achievable with the existing mesh / materials\n\n"
                + "- Warm skin / cloth albedo tint and reduced metal sheen (Ione painterly lean).\n"
                + "- Teal cloth multiply where cloak/cape/cloth mesh names exist.\n"
                + "- Gold-lean shield/spear tint without new atlases.\n"
                + "- Shared Idle / Ready / Attack / Victory poses and yaw turns at identical camera.\n"
                + "- Side-by-side portrait, three-quarter, and gameplay-distance stills.\n\n"
                + "## Needs new character art\n\n"
                + "- Voluminous ponytail silhouette, white streak, and laurel hair prop.\n"
                + "- Graphic brow / chin dimple face sculpt (current atlas cannot read as Ione's face).\n"
                + "- One-shoulder teal cape with meander border and sunburst brooch geometry.\n"
                + "- Soft chiton folds, belt, boots, and hands-on-hips idle silhouette from the sheet.\n"
                + "- True Walk locomotion clip (controller only exposes Idle, Ready, Attack, Victory).\n"
                + "- Expression sheet (skeptical / laugh) as separate face targets or blendshapes.\n");

            Debug.Log("TimberRoadIoneReviewCapture OK " + folder);
        }

        private static void SavePair(string folder, string stem, CaptainPresentation current, CaptainPresentation ione,
            float yaw, string clip, float distance, float heightBias, int width, int height)
        {
            var left = current.CaptureStill(width, height, yaw, clip, distance, heightBias);
            var right = ione.CaptureStill(width, height, yaw, clip, distance, heightBias);
            File.WriteAllBytes(Path.Combine(folder, stem + "-current.png"), left.EncodeToPNG());
            File.WriteAllBytes(Path.Combine(folder, stem + "-ione.png"), right.EncodeToPNG());
            var plate = new Texture2D(width * 2 + 16, height, TextureFormat.RGB24, false);
            var pad = new Color(0.12f, 0.13f, 0.11f);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < plate.width; x++)
                plate.SetPixel(x, y, pad);
            plate.SetPixels(0, 0, width, height, left.GetPixels());
            plate.SetPixels(width + 16, 0, width, height, right.GetPixels());
            plate.Apply(false, false);
            File.WriteAllBytes(Path.Combine(folder, stem + "-compare.png"), plate.EncodeToPNG());
            Object.DestroyImmediate(left);
            Object.DestroyImmediate(right);
            Object.DestroyImmediate(plate);
        }

        private static void RecordMotion(string folder, CaptainPresentation ione)
        {
            string clipFolder = Path.Combine(folder, "clip");
            ione.PlayReviewPose("Idle", 0f, false);
            int frame = 0;
            // Idle settle
            for (int i = 0; i < 18; i++)
            {
                ione.StepAnimator(1f / 24f);
                WriteFrame(clipFolder, frame++, ione);
            }
            // Walk proxy: Ready + slow forward yaw drift (no Walk clip on this controller)
            ione.PlayReviewPose("Ready", 0f, false);
            for (int i = 0; i < 28; i++)
            {
                ione.SetReviewYaw(i * 1.1f);
                ione.StepAnimator(1f / 24f);
                WriteFrame(clipFolder, frame++, ione);
            }
            // Turn
            for (int i = 0; i < 24; i++)
            {
                ione.SetReviewYaw(30f + i * 4.5f);
                ione.StepAnimator(1f / 24f);
                WriteFrame(clipFolder, frame++, ione);
            }
            // Stop
            ione.PlayReviewPose("Idle", 0f, false);
            ione.SetReviewYaw(138f);
            for (int i = 0; i < 16; i++)
            {
                ione.StepAnimator(1f / 24f);
                WriteFrame(clipFolder, frame++, ione);
            }
            File.WriteAllText(Path.Combine(clipFolder, "capture.txt"),
                "Ione local preview motion on Frontier Captain. Frames=" + frame
                + ". Sequence idle→Ready(walk-proxy)→yaw-turn→Idle stop. No Walk clip in FrontierCaptain.controller.");
        }

        private static void WriteFrame(string folder, int frame, CaptainPresentation ione)
        {
            var shot = ione.CaptureLiveFrame(640, 800);
            File.WriteAllBytes(Path.Combine(folder, frame.ToString("D4") + ".jpg"), shot.EncodeToJPG(85));
            Object.DestroyImmediate(shot);
        }
    }
}
