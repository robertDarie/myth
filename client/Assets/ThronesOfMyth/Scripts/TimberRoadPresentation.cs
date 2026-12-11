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

        private static Texture2D meadowGrass, wornRoad, limestone, shallowWater, terracottaRoof, ivoryStone;
        private static Texture2D sunlitMeadow, wildflowerMeadow, goldenDirtRoad, rockyRoadside;

        /// <summary>Hand-painted sunlit meadow (Atlas 02). Falls back to earlier MeadowGrass plate.</summary>
        public static Texture2D SunlitMeadowMap => sunlitMeadow != null ? sunlitMeadow : (sunlitMeadow = Resources.Load<Texture2D>("Art/TimberRoad/Terrain/SunlitMeadow") ?? MeadowGrassMap);
        /// <summary>Wildflower patches blended into the meadow via world-space noise.</summary>
        public static Texture2D WildflowerMeadowMap => wildflowerMeadow != null ? wildflowerMeadow : (wildflowerMeadow = Resources.Load<Texture2D>("Art/TimberRoad/Terrain/WildflowerMeadow"));
        /// <summary>Golden dirt road surface for traveled bands.</summary>
        public static Texture2D GoldenDirtRoadMap => goldenDirtRoad != null ? goldenDirtRoad : (goldenDirtRoad = Resources.Load<Texture2D>("Art/TimberRoad/Terrain/GoldenDirtRoad") ?? WornRoadMap);
        /// <summary>Rocky roadside shoulder blend along irregular road edges.</summary>
        public static Texture2D RockyRoadsideMap => rockyRoadside != null ? rockyRoadside : (rockyRoadside = Resources.Load<Texture2D>("Art/TimberRoad/Terrain/RockyRoadside"));

        public static Texture2D MeadowGrassMap => meadowGrass != null ? meadowGrass : (meadowGrass = Resources.Load<Texture2D>("Art/TimberRoad/MeadowGrass"));
        public static Texture2D WornRoadMap => wornRoad != null ? wornRoad : (wornRoad = Resources.Load<Texture2D>("Art/TimberRoad/WornRoad"));
        public static Texture2D LimestoneMap => limestone != null ? limestone : (limestone = Resources.Load<Texture2D>("Art/TimberRoad/Limestone"));
        public static Texture2D ShallowWaterMap => shallowWater != null ? shallowWater : (shallowWater = Resources.Load<Texture2D>("Art/TimberRoad/ShallowWater"));
        public static Texture2D TerracottaRoofMap => terracottaRoof != null ? terracottaRoof : (terracottaRoof = Resources.Load<Texture2D>("Art/TimberRoad/TerracottaRoof"));
        public static Texture2D IvoryStoneMap => ivoryStone != null ? ivoryStone : (ivoryStone = Resources.Load<Texture2D>("Art/TimberRoad/IvoryStone"));

        public static Color GreekRoof => Enabled ? Terracotta : new Color(0.66f, 0.25f, 0.14f);
        public static Color GreekStone => Enabled ? Ivory : new Color(0.83f, 0.77f, 0.61f);
        public static Color GreekBanner(Color team) => Enabled ? Color.Lerp(Lapis, team, 0.18f) : team;
        public static Color GreekBronze => Enabled ? RestrainedBronze : new Color(0.79f, 0.57f, 0.24f);
        public static Color GreekRecess => Enabled ? DarkEntrance : new Color(0.16f, 0.21f, 0.23f);

        /// <summary>Painted albedo for Timber Road materials. Falls back to MythBrushwork when absent.</summary>
        public static Texture2D SurfaceMapFor(Color color)
        {
            if (!Enabled) return null;
            if (Approximately(color, Ivory) || Approximately(color, Ivory * 0.88f) || Approximately(color, Ivory * 0.82f))
                return IvoryStoneMap ?? LimestoneMap;
            if (Approximately(color, Terracotta)) return TerracottaRoofMap;
            if (Approximately(color, WornEarth) || Approximately(color, ApronEarth)) return GoldenDirtRoadMap ?? WornRoadMap;
            if (Approximately(color, MeadowSun) || Approximately(color, CoolShade) || Approximately(color, OliveCrown) || Approximately(color, Cypress))
                return SunlitMeadowMap ?? MeadowGrassMap;
            if (color.r > 0.5f && color.g > 0.5f && color.b > 0.4f && color.r < 0.85f) return LimestoneMap;
            return null;
        }

        private static bool Approximately(Color a, Color b) =>
            Mathf.Abs(a.r - b.r) < 0.02f && Mathf.Abs(a.g - b.g) < 0.02f && Mathf.Abs(a.b - b.b) < 0.02f;

        /// <summary>GPU blit so painted atlases can be sampled into the realm ground even when importer marks them non-readable.</summary>
        public static Texture2D ReadableCopy(Texture2D source)
        {
            if (source == null) return null;
            var rt = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(source, rt);
            var previous = RenderTexture.active;
            RenderTexture.active = rt;
            // RGBA32 so SoftAlpha / radial falloff on Timber Road grade overlays keep alpha.
            var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false)
            {
                name = source.name + " · readable",
                wrapMode = source.wrapMode,
                filterMode = source.filterMode
            };
            copy.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            copy.Apply(false, false);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);
            return copy;
        }

        public static Color Sample(Texture2D map, float u, float v)
        {
            if (map == null) return Color.white;
            return map.GetPixelBilinear(Mathf.Repeat(u, 1f), Mathf.Repeat(v, 1f));
        }

        public static void PlaceContactShadow(Transform parent, Vector3 at, float radius)
        {
            if (!Enabled || parent == null || radius < 0.08f) return;
            // Soft radial disc on the ground plane. Never inherit billboard facing — that
            // previously read as a dark bar under illustrated props.
            var shadow = GameObject.CreatePrimitive(PrimitiveType.Quad);
            shadow.name = "Contact shadow · presentation";
            // Keep world pose; parent only for lifetime cleanup.
            shadow.transform.SetParent(null, false);
            shadow.transform.position = new Vector3(at.x, at.y, at.z);
            shadow.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            shadow.transform.localScale = new Vector3(radius * 1.6f, radius * 1.05f, 1f);
            if (parent != null) shadow.transform.SetParent(parent, true);
            shadow.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            UnityEngine.Object.Destroy(shadow.GetComponent<Collider>());
            var renderer = shadow.GetComponent<Renderer>();
            var material = new Material(Shader.Find("Sprites/Default"))
            {
                name = "Timber Road contact shadow",
                color = new Color(0.05f, 0.06f, 0.04f, 0.28f),
                mainTexture = SoftShadowMap()
            };
            material.renderQueue = 2900;
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private static Texture2D softShadowMap;

        private static Texture2D SoftShadowMap()
        {
            if (softShadowMap != null) return softShadowMap;
            const int size = 64;
            softShadowMap = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Timber Road soft contact shadow",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.HideAndDontSave
            };
            float mid = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float nx = (x - mid) / mid;
                float ny = (y - mid) / mid;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float a = Mathf.Clamp01(1f - d);
                a = a * a * (0.85f - 0.55f * d);
                softShadowMap.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            softShadowMap.Apply(false, true);
            return softShadowMap;
        }

        /// <summary>Decorative turquoise ribbon. No collider; Ground y=0 stays authoritative for movement.</summary>
        public static void PlaceShallowRiver(Transform scenery, WorldArtFactory art)
        {
            if (!Enabled || scenery == null || art == null) return;
            var waterMap = ShallowWaterMap;
            var path = new[]
            {
                new Vector3(8f, 0.04f, 48f), new Vector3(18f, 0.04f, 42f), new Vector3(28f, 0.04f, 36f),
                new Vector3(38f, 0.04f, 30f), new Vector3(48f, 0.04f, 26f), new Vector3(58f, 0.04f, 22f)
            };
            for (int i = 0; i < path.Length - 1; i++)
            {
                Vector3 a = path[i], b = path[i + 1];
                Vector3 mid = (a + b) * 0.5f;
                Vector3 dir = b - a;
                float length = dir.magnitude;
                float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                float span = length + 0.85f;
                var segment = art.Shape(scenery, PrimitiveType.Quad, mid, new Vector3(1.55f, span, 1f), new Color(0.28f, 0.62f, 0.68f));
                segment.localRotation = Quaternion.Euler(90f, yaw, 0f);
                var renderer = segment.GetComponent<Renderer>();
                if (renderer != null)
                {
                    var material = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Standard"))
                    {
                        name = "Timber Road shallow water",
                        color = new Color(0.42f, 0.68f, 0.72f, 0.78f),
                        mainTexture = waterMap
                    };
                    if (waterMap != null) material.mainTextureScale = new Vector2(1.2f, span * 0.28f);
                    if (material.shader != null && material.shader.name == "Standard")
                    {
                        material.SetFloat("_Mode", 3f);
                        material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                        material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                        material.SetInt("_ZWrite", 0);
                        material.DisableKeyword("_ALPHATEST_ON");
                        material.EnableKeyword("_ALPHABLEND_ON");
                        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                        material.SetFloat("_Glossiness", 0.12f);
                        material.SetFloat("_Metallic", 0.04f);
                    }
                    material.renderQueue = 3000;
                    renderer.sharedMaterial = material;
                    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
                UnityEngine.Object.Destroy(segment.GetComponent<Collider>());
            }
            // Soft foam tongues at a couple of bends.
            for (int i = 1; i < path.Length - 1; i += 2)
            {
                var foam = art.Shape(scenery, PrimitiveType.Quad, path[i] + new Vector3(0f, 0.015f, 0f), new Vector3(1.0f, 0.5f, 1f), new Color(0.92f, 0.96f, 0.98f, 0.4f));
                foam.localRotation = Quaternion.Euler(90f, i * 17f, 0f);
                UnityEngine.Object.Destroy(foam.GetComponent<Collider>());
            }
        }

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
