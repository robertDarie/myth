using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Windows player that can launch World V2 with --thrones-world-v2. The flag stays off unless passed.
    /// Batch: -executeMethod ThronesOfMyth.Editor.WorldV2ReviewBuild.BuildFromCommandLine
    /// </summary>
    public static class WorldV2ReviewBuild
    {
        public static void BuildFromCommandLine()
        {
            string project = Directory.GetParent(Application.dataPath).FullName;
            string repository = Directory.GetParent(project).FullName;
            PrototypeSceneBuilder.EnsureBuildScene();
            WorldV2MaterialProbe.Run();
            PlayerSettings.companyName = "ThronesOfMyth";
            PlayerSettings.productName = "Thrones of Myth";
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            string output = Path.Combine(repository, "dist", "WorldV2-Valley", "Game", "ThronesOfMyth.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/ThronesOfMyth/Scenes/Prototype.unity" },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("World V2 player failed: " + report.summary.result + " errors " + report.summary.totalErrors);
            File.WriteAllText(Path.Combine(repository, "dist", "WorldV2-Valley", "README.txt"),
                "World V2 valley prototype. Default launch is the legacy world.\n\n"
                + "Legacy:\n  Game\\ThronesOfMyth.exe --thrones-client-only --thrones-server http://127.0.0.1:8080 -screen-fullscreen 0 -screen-width 1600 -screen-height 900\n\n"
                + "World V2:\n  Game\\ThronesOfMyth.exe --thrones-world-v2 --thrones-client-only --thrones-server http://127.0.0.1:8080 -screen-fullscreen 0 -screen-width 1600 -screen-height 900\n\n"
                + "HUD toggle in play: F9\n");
            Debug.Log("World V2 player: " + output);
        }
    }
}
