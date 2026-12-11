using UnityEngine;
using UnityEngine.Rendering;

namespace ThronesOfMyth
{
    /// <summary>
    /// Soft mist and splash masks at the TwinCascade impact lines. Presentation only.
    /// Rocks/plants stay still; only mask offsets scroll downward.
    /// </summary>
    public sealed class TimberRoadCascadeFx : MonoBehaviour
    {
        private Material mistMaterial, splashMaterial;
        private float flow;

        public static void Place(Transform scenery)
        {
            if (!TimberRoadPresentation.Enabled || scenery == null) return;
            var mist = Resources.Load<Texture2D>("Art/TimberRoad/Atmosphere/MistMask");
            var splash = Resources.Load<Texture2D>("Art/TimberRoad/Atmosphere/SplashMask");
            if (mist == null && splash == null) return;

            var host = new GameObject("Timber Road cascade mist").transform;
            host.SetParent(scenery, false);
            var fx = host.gameObject.AddComponent<TimberRoadCascadeFx>();
            // Two impact lines on the twin cascade plate near (10.5, 50.5).
            if (mist != null)
            {
                fx.mistMaterial = fx.MakePlate(host, mist, new Vector3(10.2f, 1.4f, 49.8f), new Vector3(3.2f, 2.4f, 1f), 0.22f);
                fx.MakePlate(host, mist, new Vector3(11.1f, 0.55f, 48.9f), new Vector3(2.6f, 1.6f, 1f), 0.18f);
            }
            if (splash != null)
                fx.splashMaterial = fx.MakePlate(host, splash, new Vector3(10.6f, 0.12f, 48.4f), new Vector3(2.8f, 0.9f, 1f), 0.28f);
        }

        private Material MakePlate(Transform parent, Texture2D tex, Vector3 at, Vector3 scale, float alpha)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(quad.GetComponent<Collider>());
            var t = quad.transform;
            t.SetParent(parent, false);
            t.position = at;
            t.localScale = scale;
            t.rotation = Quaternion.LookRotation(-new Vector3(0f, 42f, -30f).normalized, Vector3.up);
            var material = new Material(Shader.Find("ThronesOfMyth/TimberRoadCutout") ?? Shader.Find("Standard"))
            {
                name = "Cascade atmosphere",
                mainTexture = tex,
                color = new Color(1f, 1f, 1f, alpha)
            };
            material.SetTexture("_MainTex", tex);
            material.SetFloat("_Cutoff", 0.12f);
            material.renderQueue = (int)RenderQueue.Transparent;
            var renderer = quad.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return material;
        }

        private void Update()
        {
            if (!TimberRoadPresentation.Enabled) return;
            flow += Time.deltaTime * 0.35f;
            if (mistMaterial != null) mistMaterial.mainTextureOffset = new Vector2(0f, -flow * 0.15f);
            if (splashMaterial != null) splashMaterial.mainTextureOffset = new Vector2(0.03f * Mathf.Sin(flow), -flow * 0.4f);
        }
    }
}
