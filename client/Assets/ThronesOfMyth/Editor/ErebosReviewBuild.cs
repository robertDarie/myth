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

        /// <summary>
        /// Windows player for the offline Erebos V5 candidate. It does not replace the V4 player or the desktop shortcut.
        /// Batch: -executeMethod ThronesOfMyth.Editor.ErebosReviewBuild.BuildV5FromCommandLine
        /// </summary>
        public static void BuildV5FromCommandLine()
        {
            string project = Directory.GetParent(Application.dataPath).FullName;
            string repository = Directory.GetParent(project).FullName;
            PrototypeSceneBuilder.EnsureBuildScene();
            string folder = Path.Combine(repository, "dist", "Erebos-V5-Review");
            string output = Path.Combine(folder, "Game", "ThronesOfMyth.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/ThronesOfMyth/Scenes/Prototype.unity" },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("Erebos V5 review player failed: " + report.summary.result + " errors " + report.summary.totalErrors);
            File.WriteAllText(Path.Combine(folder, "README.txt"),
                "Offline Erebos V5 visual candidate. This build does not change the default world or the V4 control.\n\n"
                + "V5 candidate (both flags are required):\n  Game\\ThronesOfMyth.exe --thrones-erebos-review --thrones-erebos-v5 -screen-fullscreen 0 -screen-width 1440 -screen-height 888\n\n"
                + "V4 control, if the earlier player is still installed:\n  ..\\Erebos-Review\\Game\\ThronesOfMyth.exe --thrones-erebos-review -screen-fullscreen 0 -screen-width 1440 -screen-height 888\n\n"
                + "Passing only --thrones-erebos-v5 does not open a review. The review does not connect to a kingdom.\n");
            File.WriteAllText(Path.Combine(folder, "Launch-V5.cmd"),
                "@echo off\r\ncd /d \"%~dp0Game\"\r\nstart \"\" ThronesOfMyth.exe --thrones-erebos-review --thrones-erebos-v5 --thrones-erebos-kit \"%~dp0..\\..\\work\\Erebos-V4\\Erebos-V4\" -screen-fullscreen 0 -screen-width 1440 -screen-height 888\r\n");
            File.WriteAllText(Path.Combine(folder, "Launch-V4.cmd"),
                "@echo off\r\ncd /d \"%~dp0..\\Erebos-Review\\Game\"\r\nstart \"\" ThronesOfMyth.exe --thrones-erebos-review --thrones-erebos-kit \"%~dp0..\\..\\work\\Erebos-V4\\Erebos-V4\" -screen-fullscreen 0 -screen-width 1440 -screen-height 888\r\n");
            Debug.Log("Erebos V5 review player: " + output);
        }

        /// <summary>
        /// Offline Erebos V5.1 candidate. It does not replace the V4 or V5 players.
        /// Batch: -executeMethod ThronesOfMyth.Editor.ErebosReviewBuild.BuildV51FromCommandLine
        /// </summary>
        public static void BuildV51FromCommandLine()
        {
            string project = Directory.GetParent(Application.dataPath).FullName;
            string repository = Directory.GetParent(project).FullName;
            PrototypeSceneBuilder.EnsureBuildScene();
            string folder = Path.Combine(repository, "dist", "Erebos-V5-1-Review");
            string output = Path.Combine(folder, "Game", "ThronesOfMyth.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/ThronesOfMyth/Scenes/Prototype.unity" },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("Erebos V5.1 review player failed: " + report.summary.result + " errors " + report.summary.totalErrors);
            File.WriteAllText(Path.Combine(folder, "README.txt"),
                "Offline Erebos V5.1 candidate. V4 and V5 players are left in place.\n\n"
                + "V5.1:\n  Game\\ThronesOfMyth.exe --thrones-erebos-review --thrones-erebos-v5 --thrones-erebos-v5-1 --thrones-erebos-kit ..\\..\\work\\Erebos-V4\\Erebos-V4 -screen-fullscreen 0 -screen-width 1440 -screen-height 888\n\n"
                + "V5:\n  ..\\Erebos-V5-Review\\Game\\ThronesOfMyth.exe --thrones-erebos-review --thrones-erebos-v5 --thrones-erebos-kit ..\\..\\work\\Erebos-V4\\Erebos-V4 -screen-fullscreen 0 -screen-width 1440 -screen-height 888\n");
            File.WriteAllText(Path.Combine(folder, "Launch-V51.cmd"),
                "@echo off\r\ncd /d \"%~dp0Game\"\r\nstart \"\" ThronesOfMyth.exe --thrones-erebos-review --thrones-erebos-v5 --thrones-erebos-v5-1 --thrones-erebos-kit \"%~dp0..\\..\\work\\Erebos-V4\\Erebos-V4\" -screen-fullscreen 0 -screen-width 1440 -screen-height 888\r\n");
            File.WriteAllText(Path.Combine(folder, "Launch-V5.cmd"),
                "@echo off\r\ncd /d \"%~dp0..\\Erebos-V5-Review\\Game\"\r\nstart \"\" ThronesOfMyth.exe --thrones-erebos-review --thrones-erebos-v5 --thrones-erebos-kit \"%~dp0..\\..\\work\\Erebos-V4\\Erebos-V4\" -screen-fullscreen 0 -screen-width 1440 -screen-height 888\r\n");
            Debug.Log("Erebos V5.1 review player: " + output);
        }

        /// <summary>
        /// Fresh V5.1 finish player. The earlier V5.1 build stays in dist/Erebos-V5-1-Review.
        /// Batch: -executeMethod ThronesOfMyth.Editor.ErebosReviewBuild.BuildFinishFromCommandLine
        /// </summary>
        public static void BuildFinishFromCommandLine()
        {
            string project = Directory.GetParent(Application.dataPath).FullName;
            string repository = Directory.GetParent(project).FullName;
            PrototypeSceneBuilder.EnsureBuildScene();
            string folder = Path.Combine(repository, "dist", "Erebos-V5-1-Finish");
            string output = Path.Combine(folder, "Game", "ThronesOfMyth.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/ThronesOfMyth/Scenes/Prototype.unity" },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("Erebos V5.1 finish player failed: " + report.summary.result + " errors " + report.summary.totalErrors);
            string kit = "\"%~dp0..\\..\\work\\Erebos-V4\\Erebos-V4\"";
            File.WriteAllText(Path.Combine(folder, "README.txt"),
                "Offline Erebos V5.1 finish candidate. Earlier players stay in place.\n"
                + "Launch-V51.cmd uses all three flags. The V5.1 flag alone does not build a review.\n");
            File.WriteAllText(Path.Combine(folder, "Launch-V51.cmd"),
                "@echo off\r\ncd /d \"%~dp0Game\"\r\nstart \"\" ThronesOfMyth.exe --thrones-erebos-review --thrones-erebos-v5 --thrones-erebos-v5-1 --thrones-erebos-kit " + kit + " -screen-fullscreen 0 -screen-width 1440 -screen-height 888\r\n");
            File.WriteAllText(Path.Combine(folder, "Launch-V5.cmd"),
                "@echo off\r\ncd /d \"%~dp0..\\Erebos-V5-Review\\Game\"\r\nstart \"\" ThronesOfMyth.exe --thrones-erebos-review --thrones-erebos-v5 --thrones-erebos-kit " + kit + " -screen-fullscreen 0 -screen-width 1440 -screen-height 888\r\n");
            File.WriteAllText(Path.Combine(folder, "Launch-V4.cmd"),
                "@echo off\r\ncd /d \"%~dp0..\\Erebos-Review\\Game\"\r\nstart \"\" ThronesOfMyth.exe --thrones-erebos-review --thrones-erebos-kit " + kit + " -screen-fullscreen 0 -screen-width 1440 -screen-height 888\r\n");
            Debug.Log("Erebos V5.1 finish player: " + output);
        }
    }
}
