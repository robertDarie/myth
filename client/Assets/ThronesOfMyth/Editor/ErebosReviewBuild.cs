using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Windows player for the offline Erebos V4 review. The mode stays off unless --thrones-erebos-review is passed.
    /// Batch: -executeMethod ThronesOfMyth.Editor.ErebosReviewBuild.BuildFromCommandLine
    /// </summary>
    public static class ErebosReviewBuild
    {
        public static void BuildFromCommandLine()
        {
            string project = Directory.GetParent(Application.dataPath).FullName;
            string repository = Directory.GetParent(project).FullName;
            PrototypeSceneBuilder.EnsureBuildScene();
            string output = Path.Combine(repository, "dist", "Erebos-Review", "Game", "ThronesOfMyth.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/ThronesOfMyth/Scenes/Prototype.unity" },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("Erebos review player failed: " + report.summary.result + " errors " + report.summary.totalErrors);
            File.WriteAllText(Path.Combine(repository, "dist", "Erebos-Review", "README.txt"),
                "Offline Erebos V4 visual review. This build does not change the default world.\n\n"
                + "Erebos review:\n  Game\\ThronesOfMyth.exe --thrones-erebos-review -screen-fullscreen 0 -screen-width 1440 -screen-height 888\n\n"
                + "The review does not connect to a kingdom. V or F9 hides the interface. 1 grove, 2 fields, 3 realm, H home, M realm.\n");
            Debug.Log("Erebos review player: " + output);
        }
    }
}
