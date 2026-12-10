using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ThronesOfMyth
{
    /// <summary>
    /// Soft-fades decorative scenery between the camera and a selected visible march.
    /// Orthographic-aware; caches scenery renderers. Never reveals concealed armies.
    /// </summary>
    public sealed class MarchOcclusionFade : MonoBehaviour
    {
        private readonly List<Renderer> faded = new List<Renderer>();
        private readonly List<Material> restored = new List<Material>();
        private Renderer[] cached;
        private int cachedChildCount = -1;
        private Transform cachedRoot;
        private Material fadeTemplate;
        private readonly Dictionary<Material, Material> fadeVariants = new Dictionary<Material, Material>();

        public void Clear()
        {
            for (int i = 0; i < faded.Count; i++)
            {
                if (faded[i] == null) continue;
                faded[i].sharedMaterial = restored[i];
            }
            faded.Clear();
            restored.Clear();
        }

        public void Refresh(Camera camera, Vector3 selectedWorld, Transform sceneryRoot, bool selected)
        {
            Clear();
            if (!TimberRoadPresentation.Enabled || !selected || camera == null || sceneryRoot == null) return;
            EnsureCache(sceneryRoot);
            if (cached == null || cached.Length == 0) return;

            Vector3 cam = camera.transform.position;
            Vector3 forward = camera.orthographic ? camera.transform.forward.normalized : (selectedWorld - cam).normalized;
            float unitAlong = camera.orthographic
                ? Vector3.Dot(selectedWorld - cam, forward)
                : Vector3.Distance(selectedWorld, cam);
            if (unitAlong < 0.1f) return;
            Vector3 right = camera.transform.right;
            Vector3 up = camera.transform.up;
            float lateralLimit = camera.orthographic ? Mathf.Max(2.2f, camera.orthographicSize * 0.12f) : 2.8f;
            float lateralSq = lateralLimit * lateralLimit;

            for (int i = 0; i < cached.Length; i++)
            {
                var renderer = cached[i];
                if (renderer == null || !renderer.enabled || renderer is LineRenderer || renderer is ParticleSystemRenderer) continue;
                Vector3 point = renderer.bounds.center;
                float along = Vector3.Dot(point - cam, forward);
                if (along < 0.6f || along > unitAlong - 0.6f) continue;
                Vector3 closest = cam + forward * along;
                Vector3 delta = point - closest;
                float lateral = camera.orthographic
                    ? Vector3.Dot(delta, right) * Vector3.Dot(delta, right) + Vector3.Dot(delta, up) * Vector3.Dot(delta, up)
                    : delta.sqrMagnitude;
                if (lateral > lateralSq) continue;
                if (renderer.bounds.size.y < 1.2f) continue;
                var source = renderer.sharedMaterial;
                if (source == null || !source.HasProperty("_Color")) continue;
                faded.Add(renderer);
                restored.Add(source);
                renderer.sharedMaterial = FadeVariant(source);
            }
        }

        private void EnsureCache(Transform sceneryRoot)
        {
            int count = sceneryRoot.childCount;
            if (cachedRoot == sceneryRoot && cached != null && cachedChildCount == count) return;
            cachedRoot = sceneryRoot;
            cachedChildCount = count;
            cached = sceneryRoot.GetComponentsInChildren<Renderer>();
        }

        private Material FadeVariant(Material source)
        {
            if (fadeVariants.TryGetValue(source, out var existing) && existing != null) return existing;
            if (fadeTemplate == null)
            {
                fadeTemplate = new Material(Shader.Find("Standard")) { name = "Timber Road occlusion fade" };
                ApplyFadeMode(fadeTemplate);
            }
            var variant = new Material(source);
            ApplyFadeMode(variant);
            Color color = variant.HasProperty("_Color") ? variant.color : Color.white;
            color.a = 0.28f;
            variant.color = color;
            fadeVariants[source] = variant;
            return variant;
        }

        private static void ApplyFadeMode(Material material)
        {
            material.SetFloat("_Mode", 2f);
            material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.DisableKeyword("_ALPHATEST_ON");
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = 3000;
        }

        private void OnDestroy()
        {
            Clear();
            foreach (var pair in fadeVariants)
                if (pair.Value != null) Destroy(pair.Value);
            fadeVariants.Clear();
            if (fadeTemplate != null) Destroy(fadeTemplate);
        }
    }
}
