using System;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Opt-in Timber Road painted presentation. Default builds stay on the current renderer.
    /// Activate with <c>--thrones-timber-road-world</c>. Never changes gameplay, pathfinding or IDs.
    /// </summary>
    public static class TimberRoadPresentation
    {
        public static readonly bool Enabled = Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-timber-road-world") >= 0;

        // Warm Greek valley palette from work/TimberRoad/Reference/Art-direction.md.
        public static readonly Color Ivory = new Color(0.92f, 0.90f, 0.82f);
        public static readonly Color DarkEntrance = new Color(0.16f, 0.13f, 0.11f);
        public static readonly Color Terracotta = new Color(0.78f, 0.36f, 0.20f);
        public static readonly Color Lapis = new Color(0.18f, 0.34f, 0.72f);
        public static readonly Color RestrainedBronze = new Color(0.70f, 0.52f, 0.28f);
        public static readonly Color MeadowSun = new Color(0.42f, 0.62f, 0.28f);
        public static readonly Color WornEarth = new Color(0.72f, 0.58f, 0.36f);
        public static readonly Color CoolShade = new Color(0.22f, 0.36f, 0.30f);
        public static readonly Color OliveCrown = new Color(0.40f, 0.50f, 0.28f);
        public static readonly Color Cypress = new Color(0.18f, 0.34f, 0.28f);
        public static readonly Color TimberYard = new Color(0.36f, 0.24f, 0.14f);
        public static readonly Color ApronEarth = new Color(0.62f, 0.50f, 0.34f);
        public static readonly Color SunKey = new Color(1f, 0.94f, 0.82f);
        public static readonly Color SkyFill = new Color(0.55f, 0.68f, 0.82f);

        public static Color GreekRoof => Enabled ? Terracotta : new Color(0.66f, 0.25f, 0.14f);
        public static Color GreekStone => Enabled ? Ivory : new Color(0.83f, 0.77f, 0.61f);
        public static Color GreekBanner(Color team) => Enabled ? Color.Lerp(Lapis, team, 0.18f) : team;
        public static Color GreekBronze => Enabled ? RestrainedBronze : new Color(0.79f, 0.57f, 0.24f);
        public static Color GreekRecess => Enabled ? DarkEntrance : new Color(0.16f, 0.21f, 0.23f);

        public static void ApplyKingdomLight(Light sun)
        {
            if (!Enabled || sun == null) return;
            sun.color = SunKey;
            sun.intensity = 1.12f;
            sun.shadowStrength = 0.58f;
            sun.transform.rotation = Quaternion.Euler(52f, -42f, 0f);
        }

        public static void ApplyKingdomAmbient()
        {
            if (!Enabled) return;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = SkyFill;
            RenderSettings.ambientEquatorColor = new Color(0.34f, 0.40f, 0.34f);
            RenderSettings.ambientGroundColor = new Color(0.18f, 0.16f, 0.12f);
            RenderSettings.fogColor = new Color(0.42f, 0.52f, 0.48f);
        }

        public static void ApplyCityLights(Light key, Light fill)
        {
            if (!Enabled) return;
            if (key != null)
            {
                key.color = SunKey;
                key.intensity = 1.02f;
                key.shadowStrength = 0.48f;
                key.transform.localRotation = Quaternion.Euler(48f, -32f, 0f);
            }
            if (fill != null)
            {
                fill.color = SkyFill;
                fill.intensity = 0.22f;
            }
        }
    }
}
