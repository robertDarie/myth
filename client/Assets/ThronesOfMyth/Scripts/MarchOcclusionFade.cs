using System.Collections.Generic;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Soft-fades decorative scenery between the camera and a selected visible march.
    /// Never reveals concealed armies. Decorative art keeps no input collider.
    /// </summary>
    public sealed class MarchOcclusionFade : MonoBehaviour
    {
        private readonly List<Renderer> faded = new List<Renderer>();
        private readonly List<Color> original = new List<Color>();
        private MaterialPropertyBlock block;

        public void Clear()
        {
            if (block == null) block = new MaterialPropertyBlock();
            for (int i = 0; i < faded.Count; i++)
            {
                if (faded[i] == null) continue;
                block.Clear();
                block.SetColor("_Color", original[i]);
                faded[i].SetPropertyBlock(block);
            }
            faded.Clear();
            original.Clear();
        }

        public void Refresh(Camera camera, Vector3 selectedWorld, Transform sceneryRoot, bool selected)
        {
            Clear();
            if (!TimberRoadPresentation.Enabled || !selected || camera == null || sceneryRoot == null) return;
            Vector3 cam = camera.transform.position;
            Vector3 toUnit = selectedWorld - cam;
            float unitDist = toUnit.magnitude;
            if (unitDist < 0.1f) return;
            Vector3 dir = toUnit / unitDist;
            var renderers = sceneryRoot.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                var renderer = renderers[i];
                if (renderer == null || !renderer.enabled || renderer is LineRenderer) continue;
                Vector3 point = renderer.bounds.center;
                Vector3 toPoint = point - cam;
                float along = Vector3.Dot(toPoint, dir);
                if (along < 1f || along > unitDist - 0.8f) continue;
                Vector3 closest = cam + dir * along;
                if ((point - closest).sqrMagnitude > 2.8f * 2.8f) continue;
                if (renderer.bounds.size.y < 1.2f) continue;
                var mat = renderer.sharedMaterial;
                if (mat == null || !mat.HasProperty("_Color")) continue;
                Color color = mat.color;
                faded.Add(renderer);
                original.Add(color);
                block.Clear();
                color.a = 0.28f;
                block.SetColor("_Color", color);
                renderer.SetPropertyBlock(block);
            }
        }
    }
}
