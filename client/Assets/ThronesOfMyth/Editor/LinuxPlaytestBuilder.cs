using System;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ThronesOfMyth.Editor
{
    public static class LinuxPlaytestBuilder
    {
        [MenuItem("Thrones of Myth/Build Linux x86_64 Playtest")]
        public static void BuildFromMenu()
        {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            try{EditorUtility.RevealInFinder(Build());}catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Linux build failed",e.Message,"OK");}
        }
        public static void BuildFromCommandLine(){Build();}
        private static string Build()
        {
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneLinux64))throw new BuildFailedException("Install Linux Build Support (Mono) for Unity 6000.3.0f1 in Unity Hub.");
            string root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!Directory.Exists(Path.Combine(root,"packaging/linux")))throw new BuildFailedException("Missing Linux packaging sources; pull the complete repository.");
            ArtReview.ValidateAssets(false);PrototypeSceneBuilder.EnsureBuildScene();
            using var identity=new PlaytestIdentity(root,"linux-x86_64");
            PlayerSettings.companyName="ThronesOfMyth";PlayerSettings.productName="Thrones of Myth";PlayerSettings.bundleVersion=ReleaseVersion.Current;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=900;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;PlayerSettings.runInBackground=true;AssetDatabase.SaveAssets();
            string packageName="Linux";var args=Environment.GetCommandLineArgs();int outputArg=Array.IndexOf(args,"-thronesLinuxPackage");
            if(outputArg>=0)
            {
                if(outputArg+1>=args.Length||!System.Text.RegularExpressions.Regex.IsMatch(args[outputArg+1],@"\A[A-Za-z0-9][A-Za-z0-9_-]{0,63}\z"))throw new BuildFailedException("Linux package must be a simple folder name inside dist.");
                packageName=args[outputArg+1];
            }
            string package=Path.Combine(root,"dist",packageName);string zip=Path.Combine(root,"dist",packageName=="Linux"?"Thrones-of-Myth-Linux-x86_64.zip":"Thrones-of-Myth-"+packageName+".zip");
            if(File.Exists(zip))File.Delete(zip);if(Directory.Exists(package))Directory.Delete(package,true);Directory.CreateDirectory(Path.Combine(package,"Game"));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/ThronesOfMyth/Scenes/Prototype.unity"},locationPathName=Path.Combine(package,"Game/ThronesOfMyth.x86_64"),target=BuildTarget.StandaloneLinux64,options=BuildOptions.None});
            if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Linux player build failed; inspect the first Unity Console error.");
            Directory.CreateDirectory(Path.Combine(package,"Server"));
            foreach(string file in Directory.GetFiles(Path.Combine(root,"server"),"*.mjs",SearchOption.TopDirectoryOnly))if(!file.EndsWith(".test.mjs",StringComparison.Ordinal))File.Copy(file,Path.Combine(package,"Server",Path.GetFileName(file)),true);
            File.Copy(Path.Combine(root,"server/balance-reference.json"),Path.Combine(package,"Server/balance-reference.json"),true);
            foreach(string file in Directory.GetFiles(Path.Combine(root,"packaging/linux")))File.Copy(file,Path.Combine(package,Path.GetFileName(file)),true);
            identity.WriteManifest(package);ZipFile.CreateFromDirectory(package,zip,System.IO.Compression.CompressionLevel.Optimal,false);
            Debug.Log("Linux package built: "+zip+" · "+identity.Data.commit+(identity.Data.dirty?" · DIRTY SOURCE CHECKOUT":"")+". Requires host Node.js 24+. Native playtest remains required.");return zip;
        }
    }
}
