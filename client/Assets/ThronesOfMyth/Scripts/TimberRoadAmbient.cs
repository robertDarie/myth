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
            cloudShadow = art.Shape(transform, PrimitiveType.Quad, new Vector3(ReleaseVersion.WorldSize * 0.45f, 18f, ReleaseVersion.WorldSize * 0.4f),
                new Vector3(28f, 18f, 1f), new Color(0.12f, 0.16f, 0.14f, 0.18f));
            cloudShadow.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var renderer = cloudShadow.GetComponent<Renderer>();
            if (renderer != null)
            {
                var material = new Material(Shader.Find("Standard")) { color = new Color(0.10f, 0.14f, 0.12f, 0.16f), name = "Timber Road cloud shadow" };
                material.SetFloat("_Mode", 3f);
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.renderQueue = 3000;
                material.SetFloat("_Glossiness", 0f);
                material.SetFloat("_Metallic", 0f);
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
                ReleaseVersion.WorldSize * (0.25f + Mathf.Repeat(t, 0.5f)),
                18f,
                ReleaseVersion.WorldSize * (0.2f + 0.3f * Mathf.Sin(t * 0.7f)));
        }
    }
}
