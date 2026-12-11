using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Overnight visual baseline / pass captures. Opt-in:
    /// --thrones-timber-road-overnight-baseline
    /// Writes under work/TimberRoad-QA/Overnight/evidence/
    /// </summary>
    public sealed partial class PrototypeClient
    {
        private bool timberOvernightArmed, timberOvernightRunning;

        private void ArmTimberRoadOvernight()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-timber-road-overnight-baseline") < 0
                && Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-timber-road-overnight-pass") < 0)
                return;
            timberOvernightArmed = true;
            playerName = "TimberOvernight";
            openingEnabled = false;
        }

        private void TickTimberRoadOvernightJoin()
        {
            if (!timberOvernightArmed || timberOvernightRunning || joining || !string.IsNullOrEmpty(token) || LoadingActive) return;
            if (loadingKingdoms) return;
            timberOvernightRunning = true;
            StartCoroutine(Join());
        }

        private IEnumerator RunTimberRoadOvernight()
        {
            timberOvernightArmed = false;
            string pass = "01-baseline";
            foreach (var arg in Environment.GetCommandLineArgs())
            {
                if (arg.StartsWith("--thrones-overnight-pass=", StringComparison.Ordinal))
                    pass = arg.Substring("--thrones-overnight-pass=".Length).Trim();
            }
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath,
                Application.isEditor
                    ? "../../../work/TimberRoad-QA/Overnight/evidence/" + pass
                    : "../../../../work/TimberRoad-QA/Overnight/evidence/" + pass));
            Directory.CreateDirectory(folder);
            float deadline = Time.realtimeSinceStartup + 75f;
            while ((me == null || world == null || string.IsNullOrEmpty(token)) && Time.realtimeSinceStartup < deadline)
                yield return null;
            if (me == null || world == null)
            {
                UnityEngine.Debug.LogError("TIMBER_OVERNIGHT_FAIL join");
                Application.Quit(2);
                yield break;
            }
            if (cityExperience != null && cityExperience.TargetCity) ExitCity();
            interfacePage = InterfacePage.World;
            yield return null;
            yield return new WaitForEndOfFrame();

            // Presentation-only: hide the unexplored veil so scenic valley captures are inspectable.
            // Server exploration authority is unchanged; this does not grant gameplay vision.
            HideKingdomVeilForOvernightCapture();

            var cam = FindObjectOfType<StrategyCamera>();
            Vector3 home = new Vector3(me.homeX, 0f, me.homeZ);

            // Gameplay zoom at the player's real home
            if (cam != null) cam.SetView(home + new Vector3(8f, 0f, 6f), 14f, true);
            yield return CaptureShot(folder, "01-gameplay-zoom.png", 0.6f);

            // Near zoom — citadel apron
            if (cam != null) cam.SetView(home + new Vector3(1.5f, 0f, -2f), 6.5f, true);
            yield return CaptureShot(folder, "02-near-citadel.png", 0.5f);

            // Painted scenic valley (fixed kit landmarks: bridge / river mid)
            if (cam != null) cam.SetView(new Vector3(33f, 0f, 33f), 10f, true);
            yield return CaptureShot(folder, "03-bridge-river.png", 0.55f);

            // Cascade / upstream ledge
            if (cam != null) cam.SetView(new Vector3(12f, 0f, 48f), 11f, true);
            yield return CaptureShot(folder, "04-cascade-banks.png", 0.55f);

            // Far valley overview of the painted kit region
            if (cam != null) cam.SetView(new Vector3(36f, 0f, 36f), 28f, true);
            yield return CaptureShot(folder, "05-far-valley.png", 0.55f);

            // Wood yard if present near any explored/visible node
            var wood = world.nodes == null ? null : Array.Find(world.nodes, n => n != null && n.resource == "wood" && n.remaining > 0);
            if (wood != null && cam != null)
            {
                cam.SetView(new Vector3(wood.x, 0f, wood.z) + new Vector3(0f, 0f, -1.2f), 7.5f, true);
                yield return CaptureShot(folder, "06-timber-mill.png", 0.5f);
            }

            // Home again at mid zoom for tree/meadow readability
            if (cam != null) cam.SetView(home + new Vector3(4f, 0f, 3f), 11f, true);
            yield return CaptureShot(folder, "07-home-meadow.png", 0.5f);

            // Frame-time sample after warmup in fixed home view
            if (cam != null) cam.SetView(home + new Vector3(10f, 0f, 8f), 16f, true);
            yield return new WaitForSecondsRealtime(1.2f);
            var sw = Stopwatch.StartNew();
            int frames = 0;
            float maxDt = 0f, sumDt = 0f;
            while (frames < 120)
            {
                yield return null;
                float dt = Time.unscaledDeltaTime;
                sumDt += dt;
                if (dt > maxDt) maxDt = dt;
                frames++;
            }
            sw.Stop();
            float avgMs = (sumDt / frames) * 1000f;
            float maxMs = maxDt * 1000f;
            File.WriteAllText(Path.Combine(folder, "perf.json"),
                "{\n  \"frames\": " + frames + ",\n  \"avgMs\": " + avgMs.ToString("0.###")
                + ",\n  \"maxMs\": " + maxMs.ToString("0.###")
                + ",\n  \"resolution\": \"" + Screen.width + "x" + Screen.height + "\""
                + ",\n  \"quality\": \"" + QualitySettings.names[QualitySettings.GetQualityLevel()] + "\""
                + ",\n  \"device\": \"" + SystemInfo.graphicsDeviceName.Replace("\\", "/") + "\""
                + ",\n  \"pass\": \"" + pass + "\"\n}\n");
            UnityEngine.Debug.Log("TIMBER_OVERNIGHT_PASS " + pass + " avgMs=" + avgMs.ToString("0.00") + " maxMs=" + maxMs.ToString("0.00"));
            yield return new WaitForSecondsRealtime(0.5f);
            Application.Quit(0);
        }

        private static IEnumerator CaptureShot(string folder, string file, float settle)
        {
            yield return new WaitForSecondsRealtime(settle);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, file));
            yield return new WaitForSecondsRealtime(0.35f);
        }

        private static void HideKingdomVeilForOvernightCapture()
        {
            var veil = GameObject.Find("Unexplored kingdom veil");
            if (veil != null) veil.SetActive(false);
            // Also disable linear distance fog so scenic mid-shots stay readable.
            RenderSettings.fog = false;
        }
    }
}
