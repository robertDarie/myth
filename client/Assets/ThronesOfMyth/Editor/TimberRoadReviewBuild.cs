using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Windows review player with Timber Road painted mode available via CLI.
    /// Run: -executeMethod ThronesOfMyth.Editor.TimberRoadReviewBuild.BuildFromCommandLine
    /// Default product remains reversible: omit --thrones-timber-road-world for the current renderer.
    /// </summary>
    public static class TimberRoadReviewBuild
    {
        /// <summary>Batch compile only: -executeMethod ThronesOfMyth.Editor.TimberRoadReviewBuild.CompileOnly</summary>
        public static void CompileOnly()
        {
            AssetDatabase.Refresh();
            Debug.Log("Timber Road CompileOnly OK");
        }

        public static void BuildFromCommandLine()
        {
            string project = Directory.GetParent(Application.dataPath).FullName;
            string repository = Directory.GetParent(project).FullName;
            string settings = Path.Combine(project, "ProjectSettings", "ProjectSettings.asset");
            string backup = Path.Combine(repository, "work", "TimberRoad-QA", "ProjectSettings.backup");
            Directory.CreateDirectory(Path.GetDirectoryName(backup));
            File.Copy(settings, backup, true);
            try
            {
                PrototypeSceneBuilder.EnsureBuildScene();
                PlayerSettings.companyName = "ThronesOfMyth";
                PlayerSettings.productName = "Thrones of Myth";
                PlayerSettings.defaultScreenWidth = 1600;
                PlayerSettings.defaultScreenHeight = 900;
                PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
                PlayerSettings.resizableWindow = true;
                PlayerSettings.runInBackground = true;
                string output = Path.Combine(repository, "dist", "TimberRoadWorld-Review", "Game", "ThronesOfMyth.exe");
                Directory.CreateDirectory(Path.GetDirectoryName(output));
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { "Assets/ThronesOfMyth/Scenes/Prototype.unity" },
                    locationPathName = output,
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.None
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new System.Exception("Timber Road review player failed: " + report.summary.result + " errors " + report.summary.totalErrors);
                string readme = Path.Combine(repository, "dist", "TimberRoadWorld-Review", "README.txt");
                File.WriteAllText(readme,
                    "Timber Road painted-world review player\n\n"
                    + "Painted mode (new visual target):\n"
                    + "  Game\\ThronesOfMyth.exe --thrones-timber-road-world --thrones-client-only --thrones-server http://127.0.0.1:8080 -screen-fullscreen 0 -screen-width 1600 -screen-height 900\n\n"
                    + "Original / current renderer comparison:\n"
                    + "  Game\\ThronesOfMyth.exe --thrones-client-only --thrones-server http://127.0.0.1:8080 -screen-fullscreen 0 -screen-width 1600 -screen-height 900\n"
                    + "  Optional legacy light: add --thrones-legacy-lighting\n\n"
                    + "Or use docs\\qa\\evidence\\timber-road-world\\Play Thrones of Myth - Timber Road Painted World.cmd\n");
                Debug.Log("Timber Road review player: " + output);
            }
            finally
            {
                if (File.Exists(backup)) File.Copy(backup, settings, true);
            }
        }
    }
}
