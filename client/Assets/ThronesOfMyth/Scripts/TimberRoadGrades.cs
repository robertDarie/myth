using UnityEngine;
using UnityEngine.Rendering;

namespace ThronesOfMyth
{
    /// <summary>
    /// Soft canopy/cloud shade modulation and mill/gate surface chips (Atlas 10).
    /// Presentation only — polarity checked as darkening multiply overlays.
    /// </summary>
    public sealed class TimberRoadGrades : MonoBehaviour
    {
        private Material cloudMaterial;
        private float drift;
        private Transform cloudRoot, canopyRoot, millRoot, gravelRoot;

        public Transform CloudRoot => cloudRoot;
        public Transform CanopyRoot => canopyRoot;
        public Transform MillRoot => millRoot;
        public Transform GravelRoot => gravelRoot;

        public static TimberRoadGrades Place(Transform scenery, WorldArtFactory art)
        {
            if (!TimberRoadPresentation.Enabled || scenery == null || art == null) return null;
            var host = new GameObject("Timber Road grades").transform;
            host.SetParent(scenery, false);
            var grades = host.gameObject.AddComponent<TimberRoadGrades>();
            grades.Build(art);
            return grades;
        }

        private void Build(WorldArtFactory art)
        {
            var canopy = Resources.Load<Texture2D>("Art/TimberRoad/Grades/CanopyShade");
            var cloud = Resources.Load<Texture2D>("Art/TimberRoad/Grades/CloudShade");
            var mill = Resources.Load<Texture2D>("Art/TimberRoad/Grades/MillChips");
            var gravel = Resources.Load<Texture2D>("Art/TimberRoad/Grades/GateGravel");

            cloudRoot = new GameObject("Cloud shade").transform;
            cloudRoot.SetParent(transform, false);
            // Soft drifting shade — never a solid rectangle. White atlas pads become transparent.
            if (cloud != null)
            {
                var plate = art.Shape(cloudRoot, PrimitiveType.Quad,
                    new Vector3(36f, 0.055f, 36f), new Vector3(22f, 16f, 1f), new Color(1f, 1f, 1f, 0.14f));
                plate.localRotation = Quaternion.Euler(90f, 18f, 0f);
                cloudMaterial = ApplySoftOverlay(plate, SoftAlphaFromLuminance(cloud, invertBright: true),
                    new Color(0.22f, 0.26f, 0.22f, 0.28f), new Vector2(1.8f, 1.4f));
            }

            canopyRoot = new GameObject("Canopy dapples").transform;
            canopyRoot.SetParent(transform, false);
            if (canopy != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    float x = 16f + i * 6.5f + (i % 2) * 1.8f;
                    float z = 45f + (i % 3) * 2.6f - 1.2f;
                    var plate = art.Shape(canopyRoot, PrimitiveType.Quad,
                        new Vector3(x, 0.048f, z), new Vector3(4.2f, 3.4f, 1f), Color.white);
                    plate.localRotation = Quaternion.Euler(90f, i * 23f + 11f, 0f);
                    ApplySoftOverlay(plate, SoftAlphaFromLuminance(canopy, invertBright: true),
                        new Color(0.28f, 0.34f, 0.24f, 0.32f), new Vector2(1.1f, 1.1f));
                }
            }

            millRoot = new GameObject("Mill apron chips").transform;
            millRoot.SetParent(transform, false);
            // Very soft chips — MillChips albedo is warm wood; keep it a hint, not orange squares.
            if (mill != null)
            {
                foreach (var at in new[] { new Vector3(21.5f, 0.042f, 21.2f), new Vector3(28.4f, 0.042f, 18.6f) })
                {
                    var plate = art.Shape(millRoot, PrimitiveType.Quad, at, new Vector3(2.0f, 1.55f, 1f), Color.white);
                    plate.localRotation = Quaternion.Euler(90f, 18f, 0f);
                    ApplySoftOverlay(plate, AlbedoWithRadialAlpha(mill, 0.35f),
                        new Color(0.72f, 0.64f, 0.48f, 0.16f), new Vector2(1.05f, 0.95f));
                }
            }

            gravelRoot = new GameObject("Gate gravel").transform;
            gravelRoot.SetParent(transform, false);
            if (gravel != null)
            {
                var plate = art.Shape(gravelRoot, PrimitiveType.Quad,
                    new Vector3(20f, 0.042f, 18f), new Vector3(2.8f, 2.0f, 1f), Color.white);
                plate.localRotation = Quaternion.Euler(90f, -12f, 0f);
                ApplySoftOverlay(plate, AlbedoWithRadialAlpha(gravel, 0.4f),
                    new Color(0.80f, 0.78f, 0.70f, 0.14f), new Vector2(1.05f, 0.95f));
            }
        }

        private static Material ApplySoftOverlay(Transform plate, Texture2D map, Color tint, Vector2 scale)
        {
            var renderer = plate.GetComponent<Renderer>();
            if (renderer == null) return null;
            var material = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Standard"))
            {
                name = "Timber Road grade soft",
                mainTexture = map,
                color = tint
            };
            if (material.shader != null && material.shader.name == "Standard")
            {
                material.SetFloat("_Mode", 3f);
                material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.SetFloat("_Glossiness", 0f);
                material.SetFloat("_Metallic", 0f);
            }
            if (map != null) material.mainTextureScale = scale;
            material.renderQueue = 2900;
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            Object.Destroy(plate.GetComponent<Collider>());
            return material;
        }

        /// <summary>Atlas plates ship with opaque white pads — convert luminance to alpha so overlays feather.</summary>
        private static Texture2D SoftAlphaFromLuminance(Texture2D source, bool invertBright)
        {
            var readable = TimberRoadPresentation.ReadableCopy(source);
            if (readable == null) return source;
            var pixels = readable.GetPixels32();
            for (int i = 0; i < pixels.Length; i++)
            {
                var p = pixels[i];
                float lum = (p.r + p.g + p.b) / (3f * 255f);
                float a = invertBright ? Mathf.Clamp01((1f - lum) * 1.35f) : Mathf.Clamp01(lum * 1.1f);
                a = a * a;
                pixels[i] = new Color32(p.r, p.g, p.b, (byte)Mathf.RoundToInt(a * 255f));
            }
            readable.SetPixels32(pixels);
            readable.Apply(false, true);
            readable.name = source.name + " · soft-alpha";
            return readable;
        }

        /// <summary>Keep painted RGB; replace opaque atlas alpha with a soft radial falloff.</summary>
        private static Texture2D AlbedoWithRadialAlpha(Texture2D source, float inner)
        {
            var readable = TimberRoadPresentation.ReadableCopy(source);
            if (readable == null) return source;
            int w = readable.width, h = readable.height;
            var pixels = readable.GetPixels32();
            float midX = (w - 1) * 0.5f, midY = (h - 1) * 0.5f;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                float nx = (x - midX) / midX;
                float ny = (y - midY) / midY;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float edge = 1f - Mathf.SmoothStep(inner, 1.02f, d);
                var p = pixels[i];
                pixels[i] = new Color32(p.r, p.g, p.b, (byte)Mathf.RoundToInt(edge * 255f));
            }
            readable.SetPixels32(pixels);
            readable.Apply(false, true);
            readable.name = (source.name ?? "grade") + " · radial-alpha";
            return readable;
        }

        private void Update()
        {
            if (!TimberRoadPresentation.Enabled || cloudMaterial == null) return;
            drift += Time.deltaTime * 0.008f;
            cloudMaterial.mainTextureOffset = new Vector2(drift, drift * 0.35f);
        }
    }
}
