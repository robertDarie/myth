using System;
using System.IO;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Opt-in World V2 valley. Default builds keep WorldView.
    /// <c>--thrones-world-v2</c> never changes server rules, schemas, or march admission.
    /// Scripts stay in Assembly-CSharp because snapshot types live there. An asmdef cannot reference that assembly.
    /// </summary>
    public static class WorldV2Presentation
    {
        public static readonly bool Enabled = Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-world-v2") >= 0;
        public static bool HudHidden { get; private set; }

        public static bool UniqueChart
        {
            get
            {
                var args = Environment.GetCommandLineArgs();
                for (int i = 0; i < args.Length - 1; i++)
                    if (args[i] == "--thrones-world-v2-ground") return true;
                return false;
            }
        }

        public static int GroundResolution
        {
            get
            {
                var args = Environment.GetCommandLineArgs();
                for (int i = 0; i < args.Length - 1; i++)
                    if (args[i] == "--thrones-world-v2-ground" && int.TryParse(args[i + 1], out int size) && (size == 2048 || size == 4096))
                        return size;
                return 4096;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void SeedResume()
        {
            if (!Enabled) return;
            HudHidden = Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-world-v2-hud-off") >= 0;
            string path = ArgValue("--thrones-world-v2-resume");
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            var resume = JsonUtility.FromJson<ResumeFile>(File.ReadAllText(path));
            if (resume == null || string.IsNullOrEmpty(resume.token) || string.IsNullOrEmpty(resume.name)) return;
            string server = ArgValue("--thrones-server");
            if (string.IsNullOrEmpty(server)) server = "http://127.0.0.1:8080";
            server = server.TrimEnd('/');
            PlayerPrefs.SetString("ThronesOfMyth.name", resume.name);
            PlayerPrefs.SetString("ThronesOfMyth.session." + server + ".local." + resume.name.Trim(), resume.token);
            PlayerPrefs.Save();
        }

        public static void ToggleHud() { SetHud(!HudHidden); }
        public static void SetHud(bool hidden) { HudHidden = hidden; Debug.Log(hidden ? "WorldV2 HUD hidden" : "WorldV2 HUD shown"); }

        private static string ArgValue(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == name) return args[i + 1];
            return "";
        }

        [Serializable] private sealed class ResumeFile { public string name; public string token; }
    }
}
