using System;
using UnityEngine;

namespace ThronesOfMyth
{
    // Desktop playtests simulate a camera cutout with --thrones-cutout=left:88 (screen pixels).
    // Live devices keep Screen.safeArea; simulated insets only grow the protected edges.
    public static class HudSafeArea
    {
        private static float simLeft, simRight, simTop, simBottom;
        private static bool parsed;
        public static string SimulatorLabel { get; private set; } = "device-safe-area";

        public static void EnsureParsed()
        {
            if (parsed) return;
            parsed = true;
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                string value = null;
                if (a == "--thrones-cutout" && i + 1 < args.Length) value = args[++i];
                else if (a.StartsWith("--thrones-cutout=", StringComparison.Ordinal)) value = a.Substring("--thrones-cutout=".Length);
                if (string.IsNullOrEmpty(value)) continue;
                ApplySpec(value);
            }
            if (simLeft + simRight + simTop + simBottom > 0)
                SimulatorLabel = "cutout L" + simLeft.ToString("0") + " R" + simRight.ToString("0") + " T" + simTop.ToString("0") + " B" + simBottom.ToString("0");
        }

        private static void ApplySpec(string spec)
        {
            foreach (var part in spec.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var kv = part.Split(new[] { ':', '=' }, 2, StringSplitOptions.RemoveEmptyEntries);
                if (kv.Length != 2) continue;
                if (!float.TryParse(kv[1].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float px) || px < 0) continue;
                switch (kv[0].Trim().ToLowerInvariant())
                {
                    case "left": case "l": simLeft = Mathf.Max(simLeft, px); break;
                    case "right": case "r": simRight = Mathf.Max(simRight, px); break;
                    case "top": case "t": simTop = Mathf.Max(simTop, px); break;
                    case "bottom": case "b": simBottom = Mathf.Max(simBottom, px); break;
                }
            }
        }

        // View-space insets (after InterfaceScale), never smaller than Screen.safeArea.
        public static void Insets(float interfaceScale, out float left, out float right, out float top, out float bottom)
        {
            EnsureParsed();
            float s = Mathf.Max(0.01f, interfaceScale);
            var sa = Screen.safeArea;
            left = Mathf.Max(sa.xMin, simLeft) / s;
            right = Mathf.Max(Screen.width - sa.xMax, simRight) / s;
            // Unity safeArea y is bottom-up; GUI y is top-down.
            top = Mathf.Max(Screen.height - sa.yMax, simTop) / s;
            bottom = Mathf.Max(sa.yMin, simBottom) / s;
        }
    }
}
