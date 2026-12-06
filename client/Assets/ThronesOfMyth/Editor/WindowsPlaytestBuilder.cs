using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ThronesOfMyth.Editor
{
    public static class WindowsPlaytestBuilder
    {
        private const string ScenePath = "Assets/ThronesOfMyth/Scenes/Prototype.unity";

        [MenuItem("Thrones of Myth/Build Windows Playtest")]
        public static void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            try
            {
                string result = Build();
                EditorUtility.RevealInFinder(result);
                EditorUtility.DisplayDialog("Windows playtest ready", "The portable ZIP is ready. Extract all files and run Start Thrones of Myth.cmd.\n\nIf Inno Setup is installed, an installer is generated too.", "OK");
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                EditorUtility.DisplayDialog("Playtest build failed", error.Message + "\n\nSee the Console for details.", "OK");
            }
        }

        // Can also be invoked with Unity -batchmode -quit -executeMethod
        // ThronesOfMyth.Editor.WindowsPlaytestBuilder.BuildFromCommandLine
        public static void BuildFromCommandLine() { Build(); }

        [MenuItem("Thrones of Myth/Build Windows Client Only")]
        public static void BuildClientOnlyFromMenu() { BuildClientOnlyFromCommandLine(); }

        public static void BuildClientOnlyFromCommandLine()
        {
            if (Application.platform != RuntimePlatform.WindowsEditor || !BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
                throw new BuildFailedException("Use a Windows Unity Editor with Windows Build Support.");
            string repository=Directory.GetParent(Application.dataPath).Parent.FullName;
            string packageName="WindowsClient";
            var arguments=Environment.GetCommandLineArgs();
            int outputArgument=Array.IndexOf(arguments,"-thronesClientPackage");
            if(outputArgument>=0)
            {
                if(outputArgument+1>=arguments.Length)throw new BuildFailedException("Missing client package folder name.");
                packageName=arguments[outputArgument+1];
                if(!System.Text.RegularExpressions.Regex.IsMatch(packageName,@"\A[A-Za-z0-9][A-Za-z0-9_-]{0,63}\z"))throw new BuildFailedException("Client package must be a simple folder name inside dist.");
            }
            string package=Path.GetFullPath(Path.Combine(repository,"dist",packageName));
            string expected=Path.GetFullPath(Path.Combine(repository,"dist"))+Path.DirectorySeparatorChar;
            if(!package.StartsWith(expected,StringComparison.OrdinalIgnoreCase))throw new BuildFailedException("Client output must remain inside dist.");
            ArtReview.ValidateAssets(false);PrototypeSceneBuilder.EnsureBuildScene();
            PlayerSettings.companyName="ThronesOfMyth";PlayerSettings.productName="Thrones of Myth";
            PlayerSettings.bundleVersion=ReleaseVersion.Current;PlayerSettings.runInBackground=true;
            ApplyDesktopAppIcon();
            using var qaProduct=new QaReferenceProductIdentity(Array.IndexOf(arguments,"-thronesQaReferenceClient")>=0);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
            if(Directory.Exists(package))Directory.Delete(package,true);
            Directory.CreateDirectory(Path.Combine(package,"Game"));
            using var identity=new PlaytestIdentity(repository,"windows-client-only-x86_64");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName=Path.Combine(package,"Game","ThronesOfMyth.exe"),target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Windows client-only build failed.");
            foreach(string file in new[]{"Start Thrones of Myth Online.cmd","CLIENT-ONLY-README.txt"})File.Copy(Path.Combine(repository,"packaging","windows",file),Path.Combine(package,file),true);
            // Only the freshly built Game folder, launcher and public instructions
            // enter this package. No server, runtime, preferences or operator data.
            identity.WriteManifest(package);
            string zip=Path.Combine(repository,"dist",packageName=="WindowsClient"?"Thrones-of-Myth-Windows-Client.zip":"Thrones-of-Myth-"+packageName+".zip");
            if(File.Exists(zip))File.Delete(zip);
            ZipFile.CreateFromDirectory(package,zip,System.IO.Compression.CompressionLevel.Optimal,false);
            Debug.Log("Client-only ZIP created: "+zip);
        }

        // Dedicated QA product keeps native PlayerPrefs/session keys out of the real game.
        private sealed class QaReferenceProductIdentity : IDisposable
        {
            private readonly string company,product;
            private readonly bool enabled;
            public QaReferenceProductIdentity(bool enabled)
            {
                this.enabled=enabled;company=PlayerSettings.companyName;product=PlayerSettings.productName;
                if(enabled){PlayerSettings.companyName="ThronesOfMythQA";PlayerSettings.productName="Thrones of Myth B2 QA";}
            }
            public void Dispose(){if(enabled){PlayerSettings.companyName=company;PlayerSettings.productName=product;}}
        }

        private static string Build()
        {
            if (Application.platform != RuntimePlatform.WindowsEditor)
                throw new BuildFailedException("Build this Windows package using the Unity Editor on Windows.");
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
                throw new BuildFailedException("Install Windows Build Support for this editor through Unity Hub.");
            string repository = Directory.GetParent(Application.dataPath).Parent.FullName;
            string packageName="Windows";
            var buildArguments=Environment.GetCommandLineArgs();int packageArgument=Array.IndexOf(buildArguments,"-thronesFullPackage");
            if(packageArgument>=0)
            {
                if(packageArgument+1>=buildArguments.Length)throw new BuildFailedException("Missing full package folder name.");
                packageName=buildArguments[packageArgument+1];
                if(!System.Text.RegularExpressions.Regex.IsMatch(packageName,@"\A[A-Za-z0-9][A-Za-z0-9_-]{0,63}\z"))throw new BuildFailedException("Full package must be a simple folder name inside dist.");
            }
            string packaging = Path.Combine(repository, "packaging", "windows");
            if (!Directory.Exists(packaging)) throw new BuildFailedException("The packaging/windows folder is missing. Pull the latest main branch.");
            string node = FindTool("node.exe");
            if (node == null) throw new BuildFailedException("Install Node.js 24 LTS on this build PC, then restart Unity so it sees the updated PATH. Players will not need Node installed.");
            string version = Run(node, "--version").Trim().TrimStart('v');
            if (!Version.TryParse(version, out var nodeVersion) || nodeVersion.Major < 24)
                throw new BuildFailedException("Node.js 24 or later is required on the build PC.");
            string license = ResolveNodeLicense(node, nodeVersion.ToString(), repository);

            ArtReview.ValidateAssets(false);
            PrototypeSceneBuilder.EnsureBuildScene();
            if (!File.Exists(ScenePath)) throw new BuildFailedException("Prototype scene could not be created.");
            PlayerSettings.companyName = "ThronesOfMyth";
            PlayerSettings.productName = "Thrones of Myth";
            PlayerSettings.bundleVersion = ReleaseVersion.Current;
            // Respect the versioned project resolution instead of dirtying it
            // during packaging or changing an operator's chosen defaults.
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            // Mono avoids requiring a separate C++/IL2CPP toolchain for this playtest.
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            ApplyDesktopAppIcon();
            AssetDatabase.SaveAssets();

            using var qaProduct=new QaReferenceProductIdentity(Array.IndexOf(buildArguments,"-thronesQaReferenceClient")>=0);
            using var identity=new PlaytestIdentity(repository,"windows-x86_64");
            string dist = Path.Combine(repository, "dist");
            string package = Path.GetFullPath(Path.Combine(dist, packageName));
            if(!package.StartsWith(Path.GetFullPath(dist)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new BuildFailedException("Full output must remain inside dist.");
            // Rebuild only our generated output folder, never project sources.
            if (Directory.Exists(package)) Directory.Delete(package, true);
            Directory.CreateDirectory(Path.Combine(package, "Game"));
            string installer = Path.Combine(dist, "Thrones-of-Myth-Setup.exe");
            // Do not leave an installer from an older successful build beside new output.
            if (packageName=="Windows"&&File.Exists(installer)) File.Delete(installer);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = Path.Combine(package, "Game", "ThronesOfMyth.exe"),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Unity Windows player build failed. Check the first red Console error.");

            string runtime = Path.Combine(package, "Runtime"); Directory.CreateDirectory(runtime);
            File.Copy(node, Path.Combine(runtime, "node.exe"), true);
            File.Copy(license, Path.Combine(runtime, "LICENSE"), true);
            string server = Path.Combine(package, "Server"); Directory.CreateDirectory(server);
            foreach (string file in new[] { "forsaken-population.mjs", "forsaken.mjs", "numerics.mjs", "numeric-migration.mjs", "balance-reference.json", "index.mjs", "backup.mjs", "migrate.mjs", "http.mjs", "checkpoint.mjs", "spawning.mjs", "world-map.mjs", "realms.mjs", "season.mjs", "events.mjs", "diplomacy.mjs", "telemetry.mjs", "world.mjs", "inventory.mjs", "power.mjs", "content.mjs", "storage.mjs", "database.mjs", "identity.mjs", "downtime.mjs", "city.mjs", "city-policy.mjs", "city-content.mjs", "progression.mjs", "marches.mjs", "troops.mjs", "war.mjs", "social.mjs", "campaign.mjs", "navigation.mjs", "exploration.mjs", "scout-camp.mjs", "findings.mjs", "recon.mjs", "chapters.mjs", "strongholds.mjs", "activity.mjs", "kingdom.mjs", "field-logistics.mjs", "economy.mjs", "discovery.mjs" })
                File.Copy(Path.Combine(repository, "server", file), Path.Combine(server, file), true);
            foreach (string file in new[] { "Launcher.ps1", "Start Thrones of Myth.cmd", "README.txt", "ThronesOfMyth.ico" })
            {
                string source = Path.Combine(packaging, file);
                if (File.Exists(source)) File.Copy(source, Path.Combine(package, file), true);
            }
            if(Array.IndexOf(buildArguments,"-thronesQaReferenceClient")>=0)
            {
                string launcherPath=Path.Combine(package,"Launcher.ps1");
                string launcher=File.ReadAllText(launcherPath)
                    .Replace("$packageRoot = $PSScriptRoot", "$packageRoot = $PSScriptRoot\n$env:THRONES_SAVE_PATH = Join-Path $env:LOCALAPPDATA 'ThronesOfMythQA/VisualPolish/Saves/world.json'")
                    .Replace("ThronesOfMyth\\Logs", "ThronesOfMythQA\\VisualPolish\\Logs")
                    .Replace("Local\\ThronesOfMythPrototypeLauncher", "Local\\ThronesOfMythVisualPolishLauncher");
                File.WriteAllText(launcherPath,launcher);
            }
            identity.WriteManifest(package);
            string zip = Path.Combine(dist, "Thrones-of-Myth-"+packageName+".zip");
            if (File.Exists(zip)) File.Delete(zip);
            ZipFile.CreateFromDirectory(package, zip, System.IO.Compression.CompressionLevel.Optimal, false);
            Debug.Log("Portable playtest created: " + zip);

            string compiler = packageName=="Windows"?FindInnoSetup():null;
            if (compiler != null)
            {
                // Failure here leaves a usable portable ZIP and is reported clearly.
                try
                {
                    Run(compiler, "/Qp /DPackageSource=\"" + package + "\" /DInstallerOutput=\"" + dist + "\" \"" + Path.Combine(packaging, "Installer.iss") + "\"");
                    Debug.Log("Installer created: " + installer);
                }
                catch (Exception error) { Debug.LogWarning("Portable ZIP succeeded, but installer compilation failed: " + error.Message); }
            }
            else Debug.Log("Optional installer skipped: install Inno Setup 6.3+ to produce a Setup.exe. The portable ZIP is ready.");
            return zip;
        }

        private static void ApplyDesktopAppIcon()
        {
            const string path = "Assets/ThronesOfMyth/Art/Branding/AppIcon.png";
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null)
            {
                Debug.LogWarning("Desktop app icon missing at " + path);
                return;
            }
            // Standalone expects a full size ladder; Unity scales the same readable master.
            foreach (IconKind kind in new[] { IconKind.Application, IconKind.Any })
            {
                int[] sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, kind);
                if (sizes == null || sizes.Length == 0) continue;
                var icons = new Texture2D[sizes.Length];
                for (int i = 0; i < sizes.Length; i++) icons[i] = texture;
                PlayerSettings.SetIcons(NamedBuildTarget.Standalone, icons, kind);
            }
        }

        private static string FindTool(string file)
        {
            foreach (string directory in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
            {
                string candidate = Path.Combine(directory.Trim().Trim('"'), file);
                if (File.Exists(candidate)) return candidate;
            }
            return null;
        }
        private static bool IsNodeLicense(string path)
        {
            if (!File.Exists(path)) return false;
            string content = File.ReadAllText(path);
            return content.Length > 1000 && content.Contains("Node.js is licensed for use as follows");
        }
        private static string ResolveNodeLicense(string node, string version, string repository)
        {
            foreach (string name in new[] { "LICENSE", "LICENSE.txt", "LICENSE.md" })
            {
                string local = Path.Combine(Path.GetDirectoryName(node), name);
                if (IsNodeLicense(local)) return local;
            }
            // Retrieve the full license, including third-party notices, for this
            // exact runtime release. Cache outside the output folder being rebuilt.
            string cache = Path.Combine(repository, "work", "node-licenses", "v" + version, "LICENSE");
            if (IsNodeLicense(cache)) return cache;
            string url = "https://raw.githubusercontent.com/nodejs/node/v" + version + "/LICENSE";
            try
            {
                EditorUtility.DisplayProgressBar("Windows playtest", "Retrieving Node.js " + version + " license and notices…", 0.05f);
                using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) })
                {
                    string content = client.GetStringAsync(url).GetAwaiter().GetResult();
                    if (content.Length <= 1000 || !content.Contains("Node.js is licensed for use as follows"))
                        throw new InvalidDataException("The response was not the expected Node.js license.");
                    Directory.CreateDirectory(Path.GetDirectoryName(cache));
                    File.WriteAllText(cache, content);
                }
                Debug.Log("Retrieved Node.js " + version + " redistribution notices from " + url);
                return cache;
            }
            catch (Exception error)
            {
                throw new BuildFailedException("Could not retrieve the Node.js license: " + error.Message +
                    "\nConnect to the internet and retry, or save the complete license from " + url + " to " + cache + ". No Node reinstall is needed.");
            }
            finally { EditorUtility.ClearProgressBar(); }
        }
        private static string FindInnoSetup()
        {
            string path = FindTool("ISCC.exe"); if (path != null) return path;
            foreach (string directory in new[] { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) })
                foreach (string version in new[] { "Inno Setup 7", "Inno Setup 6" })
                {
                    string candidate = Path.Combine(directory, version, "ISCC.exe");
                    if (File.Exists(candidate)) return candidate;
                }
            return null;
        }
        private static string Run(string executable, string arguments)
        {
            using (var process = Process.Start(new ProcessStartInfo(executable, arguments)
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true
            }))
            {
                if (process == null) throw new BuildFailedException("Could not start " + executable);
                string output = process.StandardOutput.ReadToEnd(); process.WaitForExit();
                if (process.ExitCode != 0) throw new BuildFailedException(executable + " failed with exit code " + process.ExitCode + ": " + output);
                return output;
            }
        }
    }
}
