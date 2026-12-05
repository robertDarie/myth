using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Release Android App Bundle (Play upload) + companion APK path notes.
    /// Batch: -executeMethod ThronesOfMyth.Editor.AndroidReleaseAabBuilder.BuildFromCommandLine
    /// Optional: -thronesAabLabel play-internal
    /// Signing: set THRONES_ANDROID_KEYSTORE, THRONES_ANDROID_KEYALIAS, THRONES_ANDROID_KEYSTORE_PASS, THRONES_ANDROID_KEY_PASS
    /// for the Play upload key. Without those, Unity debug signing is used and Play upload stays blocked.
    /// </summary>
    public static class AndroidReleaseAabBuilder
    {
        private const string ScenePath = "Assets/ThronesOfMyth/Scenes/Prototype.unity";
        public const string PackageId = "com.thronesofmyth.kingdom";
        // ProjectSettings currently ships AndroidBundleVersionCode=1; next unused for Play internal.
        public const int VersionCode = 2;

        [MenuItem("Thrones of Myth/Build Android Release AAB")]
        public static void BuildFromMenu()
        {
            try
            {
                string aab = Build("manual");
                EditorUtility.RevealInFinder(aab);
                EditorUtility.DisplayDialog("Android AAB ready", aab, "OK");
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                EditorUtility.DisplayDialog("Android AAB failed", error.Message, "OK");
            }
        }

        public static void BuildFromCommandLine()
        {
            string label = "play-internal";
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-thronesAabLabel");
            if (i >= 0 && i + 1 < args.Length) label = args[i + 1];
            Build(label);
        }

        public static string Build(string label)
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new BuildFailedException("Android Build Support is not installed for this Editor.");

            string repository = Directory.GetParent(Application.dataPath).Parent.FullName;
            string evidence = Path.Combine(repository, "docs", "qa", "evidence", "android-play-internal");
            Directory.CreateDirectory(evidence);
            string dist = Path.Combine(repository, "dist", "Android");
            Directory.CreateDirectory(dist);

            PrototypeSceneBuilder.EnsureBuildScene();
            ApplyPlayPlayerSettings();
            ApplyLandscapeOnly();
            ApplySixteenKbPageSize();
            bool uploadSigned = ApplyUploadSigningIfPresent(evidence);

            string stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            string aabName = "ThronesOfMyth-PlayInternal-" + stamp + ".aab";
            string aabPath = Path.GetFullPath(Path.Combine(dist, aabName));
            if (File.Exists(aabPath)) File.Delete(aabPath);

            EditorUserBuildSettings.buildAppBundle = true;
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;

            using (new PlaytestIdentity(repository, "android-arm64-aab-" + label))
            {
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = aabPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.DetailedBuildReport
                });
                WriteUnitySizeReport(report, Path.Combine(evidence, "unity-size-" + label + "-" + stamp + ".txt"));
                if (report.summary.result != BuildResult.Succeeded)
                    throw new BuildFailedException("Android AAB build failed. See Editor.log / unity-size report.");
            }

            string manifest = Path.Combine(evidence, "build-manifest-" + stamp + ".json");
            File.WriteAllText(manifest,
                "{\n" +
                "  \"aab\": " + JsonString(aabPath) + ",\n" +
                "  \"packageId\": " + JsonString(PackageId) + ",\n" +
                "  \"versionName\": " + JsonString(ReleaseVersion.Current) + ",\n" +
                "  \"versionCode\": " + VersionCode + ",\n" +
                "  \"targetSdk\": 36,\n" +
                "  \"minSdk\": 25,\n" +
                "  \"architecture\": \"ARM64\",\n" +
                "  \"landscapeOnly\": true,\n" +
                "  \"uploadKeySigned\": " + (uploadSigned ? "true" : "false") + ",\n" +
                "  \"sizeBytes\": " + new FileInfo(aabPath).Length + ",\n" +
                "  \"unityVersion\": " + JsonString(Application.unityVersion) + ",\n" +
                "  \"gitHint\": \"see worktree HEAD at build time\"\n" +
                "}\n");
            File.WriteAllText(Path.Combine(evidence, "aab-" + label + "-path.txt"),
                aabPath + "\nsizeBytes=" + new FileInfo(aabPath).Length + "\nuploadKeySigned=" + uploadSigned + "\n");
            Debug.Log("Android AAB created: " + aabPath + " (" + (new FileInfo(aabPath).Length / (1024.0 * 1024.0)).ToString("0.0") + " MB) uploadKeySigned=" + uploadSigned);
            return aabPath;
        }

        private static void ApplyPlayPlayerSettings()
        {
            PlayerSettings.companyName = "ThronesOfMyth";
            PlayerSettings.productName = "Thrones of Myth";
            PlayerSettings.bundleVersion = ReleaseVersion.Current;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageId);
            PlayerSettings.Android.bundleVersionCode = VersionCode;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            // API 36 / Android 16 — cast keeps older Editor enum compatibility.
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Medium);
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.Android.androidIsGame = true;
            PlayerSettings.Android.fullscreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.Android.renderOutsideSafeArea = true;
            PlayerSettings.Android.resizeableActivity = true;
        }

        private static void ApplyLandscapeOnly()
        {
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.useAnimatedAutorotation = true;
        }

        private static void ApplySixteenKbPageSize()
        {
            // NDK r27c supports 16 KB ELF alignment via linker max-page-size; Play requires this for Android 15+.
            const string flag = "-Wl,-z,max-page-size=16384";
            string existing = PlayerSettings.GetAdditionalIl2CppArgs() ?? "";
            if (existing.IndexOf("max-page-size=16384", StringComparison.Ordinal) < 0)
            {
                string merged = string.IsNullOrWhiteSpace(existing)
                    ? "--linker-flags=\"" + flag + "\""
                    : existing.Trim() + " --linker-flags=\"" + flag + "\"";
                PlayerSettings.SetAdditionalIl2CppArgs(merged);
            }
        }

        private static bool ApplyUploadSigningIfPresent(string evidence)
        {
            string keystore = Environment.GetEnvironmentVariable("THRONES_ANDROID_KEYSTORE");
            string alias = Environment.GetEnvironmentVariable("THRONES_ANDROID_KEYALIAS");
            string storePass = Environment.GetEnvironmentVariable("THRONES_ANDROID_KEYSTORE_PASS");
            string keyPass = Environment.GetEnvironmentVariable("THRONES_ANDROID_KEY_PASS");
            var note = new StringBuilder();
            if (string.IsNullOrWhiteSpace(keystore) || string.IsNullOrWhiteSpace(alias)
                || string.IsNullOrWhiteSpace(storePass) || string.IsNullOrWhiteSpace(keyPass)
                || !File.Exists(keystore))
            {
                PlayerSettings.Android.useCustomKeystore = false;
                note.AppendLine("UPLOAD_KEY_MISSING");
                note.AppendLine("Set THRONES_ANDROID_KEYSTORE, THRONES_ANDROID_KEYALIAS, THRONES_ANDROID_KEYSTORE_PASS, THRONES_ANDROID_KEY_PASS");
                note.AppendLine("Build will use Unity/debug signing — suitable for local install checks, not Play Console upload.");
                File.WriteAllText(Path.Combine(evidence, "signing-status.txt"), note.ToString());
                Debug.LogWarning(note.ToString());
                return false;
            }

            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = Path.GetFullPath(keystore);
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keystorePass = storePass;
            PlayerSettings.Android.keyaliasPass = keyPass;
            note.AppendLine("UPLOAD_KEY_CONFIGURED");
            note.AppendLine("keystore=" + Path.GetFullPath(keystore));
            note.AppendLine("alias=" + alias);
            File.WriteAllText(Path.Combine(evidence, "signing-status.txt"), note.ToString());
            return true;
        }

        private static string JsonString(string value)
        {
            if (value == null) return "null";
            return "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }

        private static void WriteUnitySizeReport(BuildReport report, string path)
        {
            var sb = new StringBuilder();
            sb.AppendLine("result=" + report.summary.result);
            sb.AppendLine("platform=" + report.summary.platform);
            sb.AppendLine("totalSizeBytes=" + report.summary.totalSize);
            sb.AppendLine("totalSizeMB=" + (report.summary.totalSize / (1024.0 * 1024.0)).ToString("0.00"));
            sb.AppendLine("totalTime=" + report.summary.totalTime);
            sb.AppendLine();
            sb.AppendLine("=== Packed assets (largest first) ===");
            try
            {
                var packed = report.packedAssets;
                var rows = new System.Collections.Generic.List<(ulong size, string path, string type)>();
                if (packed != null)
                {
                    foreach (var pack in packed)
                    {
                        if (pack == null) continue;
                        foreach (var entry in pack.contents)
                            rows.Add((entry.packedSize, entry.sourceAssetPath, entry.type?.ToString() ?? ""));
                    }
                }
                rows.Sort((a, b) => b.size.CompareTo(a.size));
                int limit = Math.Min(80, rows.Count);
                for (int i = 0; i < limit; i++)
                {
                    var row = rows[i];
                    sb.AppendLine((row.size / (1024.0 * 1024.0)).ToString("0.000") + " MB\t" + row.type + "\t" + row.path);
                }
            }
            catch (Exception error)
            {
                sb.AppendLine("packedAssets enumeration failed: " + error.Message);
            }
            File.WriteAllText(path, sb.ToString());
            Debug.Log("Unity size report: " + path);
        }
    }
}
