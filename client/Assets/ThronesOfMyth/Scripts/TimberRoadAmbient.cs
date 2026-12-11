using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Slow cloud-shadow drift and leaf motes for Timber Road. Honors reduced motion.
    /// Cosmetic only — never writes fog, vision, supply or selection state.
    /// </summary>
    public sealed class TimberRoadAmbient : MonoBehaviour
    {
        private Transform cloudShadow;
        private ParticleSystem leaves;
        private bool reducedMotion;

        public Transform CloudShadowRoot => cloudShadow;

        public static TimberRoadAmbient Attach(Transform scenery, WorldArtFactory art)
        {
            if (!TimberRoadPresentation.Enabled || scenery == null || art == null) return null;
            var host = new GameObject("Timber Road ambient life").transform;
            host.SetParent(scenery, false);
            var ambient = host.gameObject.AddComponent<TimberRoadAmbient>();
            ambient.Build(art);
            return ambient;
        }

        private void Build(WorldArtFactory art)
        {
            // Soft radial disc — a solid Standard fade quad previously read as a gray meadow rectangle.
            cloudShadow = art.Shape(transform, PrimitiveType.Quad,
                new Vector3(ReleaseVersion.WorldSize * 0.45f, 0.08f, ReleaseVersion.WorldSize * 0.4f),
                new Vector3(18f, 12f, 1f), new Color(0.12f, 0.16f, 0.14f, 0.18f));
            cloudShadow.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var renderer = cloudShadow.GetComponent<Renderer>();
            if (renderer != null)
            {
                var material = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Standard"))
                {
                    name = "Timber Road cloud shadow",
                    color = new Color(0.08f, 0.10f, 0.09f, 0.22f),
                    mainTexture = SoftDisc()
                };
                if (material.shader != null && material.shader.name == "Standard")
                {
                    material.SetFloat("_Mode", 3f);
                    material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    material.SetInt("_ZWrite", 0);
                    material.DisableKeyword("_ALPHATEST_ON");
                    material.EnableKeyword("_ALPHABLEND_ON");
                    material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                    material.SetFloat("_Glossiness", 0f);
                    material.SetFloat("_Metallic", 0f);
                }
                material.renderQueue = 2950;
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            var leafHost = new GameObject("Isolated leaf drift");
            leafHost.transform.SetParent(transform, false);
            leaves = leafHost.AddComponent<ParticleSystem>();
            var main = leaves.main;
            main.loop = true;
            main.startLifetime = 6f;
            main.startSize = 0.08f;
            main.startSpeed = 0.35f;
            main.maxParticles = 40;
            main.startColor = new Color(0.55f, 0.62f, 0.28f, 0.55f);
            var emission = leaves.emission;
            emission.rateOverTime = 3f;
            var shape = leaves.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(40f, 4f, 40f);
            leafHost.transform.localPosition = new Vector3(22f, 4f, 24f);
        }

        private static Texture2D SoftDisc()
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Timber Road ambient soft disc",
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
                float d = Mathf.Sqrt(nx * nx + ny * ny * 0.72f);
                float a = Mathf.Clamp01(1f - d);
                a = a * a * (0.9f - 0.45f * d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            tex.Apply(false, true);
            return tex;
        }

        public void SetReducedMotion(bool value)
        {
            reducedMotion = value;
            if (leaves != null)
            {
                var emission = leaves.emission;
                emission.enabled = !reducedMotion;
            }
            if (cloudShadow != null) cloudShadow.gameObject.SetActive(!reducedMotion);
        }

        private void LateUpdate()
        {
            if (reducedMotion || cloudShadow == null) return;
            float t = Time.unscaledTime * 0.015f;
            cloudShadow.localPosition = new Vector3(
                ReleaseVersion.WorldSize * (0.28f + Mathf.Repeat(t, 0.42f)),
                0.08f,
                ReleaseVersion.WorldSize * (0.22f + 0.28f * Mathf.Sin(t * 0.7f)));
        }
    }
}
