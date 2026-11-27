using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Windows review player for RealmOak vs TwistingOak.
    /// Run: -executeMethod ThronesOfMyth.Editor.OakSceneryReviewBuild.BuildFromCommandLine
    /// </summary>
    public static class OakSceneryReviewBuild
    {
        public static void BuildFromCommandLine()
        {
            string project = Directory.GetParent(Application.dataPath).FullName;
            string repository = Directory.GetParent(project).FullName;
            string settings = Path.Combine(project, "ProjectSettings", "ProjectSettings.asset");
            string backup = Path.Combine(repository, "work", "scenery-review-player", "ProjectSettings.backup");
            Directory.CreateDirectory(Path.GetDirectoryName(backup));
            File.Copy(settings, backup, true);
            try
            {
                PrototypeSceneBuilder.EnsureBuildScene();
                PlayerSettings.companyName = "ThronesOfMyth";
                PlayerSettings.productName = "Thrones of Myth";
                PlayerSettings.defaultScreenWidth = 1280;
                PlayerSettings.defaultScreenHeight = 800;
                PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
                PlayerSettings.resizableWindow = true;
                PlayerSettings.runInBackground = true;
                string output = Path.Combine(repository, "work", "scenery-review-player", "Game", "ThronesOfMyth.exe");
                Directory.CreateDirectory(Path.GetDirectoryName(output));
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { "Assets/ThronesOfMyth/Scenes/Prototype.unity" },
                    locationPathName = output,
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.None
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new System.Exception("Oak scenery review player failed: " + report.summary.result + " errors " + report.summary.totalErrors);
                File.WriteAllText(Path.Combine(repository, "work", "scenery-review-player", "README.txt"),
                    "RealmOak vs TwistingOak review player\n\n"
                    + "Same seed, camera (focus 22,28 zoom 10), fog, 1280x800, Sculpt rocks.\n\n"
                    + "Game\\ThronesOfMyth.exe --thrones-oak-compare=realmoak -screen-fullscreen 0 -screen-width 1280 -screen-height 800\n"
                    + "Game\\ThronesOfMyth.exe --thrones-oak-compare=twistingoak -screen-fullscreen 0 -screen-width 1280 -screen-height 800\n\n"
                    + "Outputs: Game\\oak-compare\\<variant>\\performance.json and *-gameplay-zoom.bmp\n");
                Debug.Log("Oak scenery review player: " + output);
            }
            finally
            {
                if (File.Exists(backup)) File.Copy(backup, settings, true);
            }
        }
    }
}
