using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ThronesOfMyth
{
    /// <summary>
    /// Opt-in Timber Road river: deep current, pebble shallows, scrolling ripples and foam.
    /// Presentation only — Ground y=0 remains authoritative for movement.
    /// </summary>
    public sealed class TimberRoadRiver : MonoBehaviour
    {
        private static readonly Vector3[] Path =
        {
            new Vector3(8f, 0.04f, 48f), new Vector3(18f, 0.04f, 42f), new Vector3(28f, 0.04f, 36f),
            new Vector3(38f, 0.04f, 30f), new Vector3(48f, 0.04f, 26f), new Vector3(58f, 0.04f, 22f)
        };

        private readonly List<Material> rippleMaterials = new List<Material>();
        private readonly List<Vector2> rippleScales = new List<Vector2>();
        private float flow;

        public static TimberRoadRiver Place(Transform scenery, WorldArtFactory art)
        {
            if (!TimberRoadPresentation.Enabled || scenery == null || art == null) return null;
            var root = new GameObject("Timber Road river").transform;
            root.SetParent(scenery, false);
            var river = root.gameObject.AddComponent<TimberRoadRiver>();
            river.Build(art);
            return river;
        }

        private void Build(WorldArtFactory art)
        {
            var deep = Resources.Load<Texture2D>("Art/TimberRoad/River/DeepCurrent");
            var shallow = Resources.Load<Texture2D>("Art/TimberRoad/River/PebbleShallows");
            var ripple = Resources.Load<Texture2D>("Art/TimberRoad/River/RippleMask");
            var foam = Resources.Load<Texture2D>("Art/TimberRoad/River/FoamMask");

            for (int i = 0; i < Path.Length - 1; i++)
            {
                Vector3 a = Path[i], b = Path[i + 1];
                Vector3 mid = (a + b) * 0.5f;
                Vector3 dir = b - a;
                float length = dir.magnitude;
                float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;

                // Deep channel
                var channel = art.Shape(transform, PrimitiveType.Cube, mid, new Vector3(1.85f, 0.035f, length + 0.25f), new Color(0.22f, 0.48f, 0.58f));
                channel.localRotation = Quaternion.Euler(0f, yaw, 0f);
                ApplyWaterMaterial(channel, deep, new Color(0.45f, 0.72f, 0.82f, 0.88f), new Vector2(1.1f, length * 0.28f), false);

                // Shallow pebble banks (slightly wider, lower opacity)
                var bank = art.Shape(transform, PrimitiveType.Cube, mid + Vector3.up * 0.008f,
                    new Vector3(2.55f, 0.02f, length + 0.2f), new Color(0.55f, 0.62f, 0.48f));
                bank.localRotation = Quaternion.Euler(0f, yaw, 0f);
                ApplyWaterMaterial(bank, shallow, new Color(0.72f, 0.78f, 0.62f, 0.55f), new Vector2(1.4f, length * 0.22f), false);
                Object.Destroy(bank.GetComponent<Collider>());

                // Scrolling ripple overlay in local tangent space
                if (ripple != null)
                {
                    var rip = art.Shape(transform, PrimitiveType.Cube, mid + Vector3.up * 0.018f,
                        new Vector3(1.65f, 0.01f, length + 0.15f), Color.white);
                    rip.localRotation = Quaternion.Euler(0f, yaw, 0f);
                    var mat = ApplyWaterMaterial(rip, ripple, new Color(1f, 1f, 1f, 0.28f), new Vector2(1.2f, length * 0.4f), true);
                    if (mat != null)
                    {
                        rippleMaterials.Add(mat);
                        rippleScales.Add(mat.mainTextureScale);
                    }
                    Object.Destroy(rip.GetComponent<Collider>());
                }

                Object.Destroy(channel.GetComponent<Collider>());
            }

            // Foam only near bends / turbulence — not under the bridge deck span.
            if (foam != null)
            {
                for (int i = 1; i < Path.Length - 1; i += 2)
                {
                    if (Vector3.Distance(Path[i], new Vector3(33f, 0f, 33f)) < 5.5f) continue;
                    var tongue = art.Shape(transform, PrimitiveType.Cube, Path[i] + new Vector3(0f, 0.025f, 0f),
                        new Vector3(1.05f, 0.012f, 0.5f), new Color(0.95f, 0.98f, 1f, 0.5f));
                    var renderer = tongue.GetComponent<Renderer>();
                    if (renderer != null)
                    {
                        var material = new Material(Shader.Find("Standard"))
                        {
                            name = "Timber Road foam",
                            mainTexture = foam,
                            color = new Color(1f, 1f, 1f, 0.38f)
                        };
                        SetFade(material);
                        renderer.sharedMaterial = material;
                        renderer.shadowCastingMode = ShadowCastingMode.Off;
                    }
                    Object.Destroy(tongue.GetComponent<Collider>());
                }
            }

            // Continuous deep channel under the stone bridge so the deck does not leak meadow light.
            var under = art.Shape(transform, PrimitiveType.Cube, new Vector3(33f, 0.035f, 33f),
                new Vector3(2.1f, 0.03f, 3.4f), new Color(0.2f, 0.42f, 0.52f));
            under.localRotation = Quaternion.Euler(0f, -35f, 0f);
            ApplyWaterMaterial(under, deep, new Color(0.4f, 0.68f, 0.78f, 0.92f), new Vector2(1.2f, 1.1f), false);
            Object.Destroy(under.GetComponent<Collider>());
        }

        private static Material ApplyWaterMaterial(Transform plate, Texture2D map, Color tint, Vector2 scale, bool additiveSoft)
        {
            var renderer = plate.GetComponent<Renderer>();
            if (renderer == null) return null;
            var material = new Material(Shader.Find("Standard"))
            {
                name = "Timber Road water",
                color = tint,
                mainTexture = map,
                mainTextureScale = scale
            };
            SetFade(material);
            if (additiveSoft) material.SetFloat("_Glossiness", 0.65f);
            else material.SetFloat("_Glossiness", 0.42f);
            material.SetFloat("_Metallic", 0.04f);
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return material;
        }

        private static void SetFade(Material material)
        {
            material.SetFloat("_Mode", 3f);
            material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.DisableKeyword("_ALPHATEST_ON");
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = 3000;
        }

        private void Update()
        {
            if (!TimberRoadPresentation.Enabled) return;
            flow += Time.deltaTime * 0.085f;
            for (int i = 0; i < rippleMaterials.Count; i++)
            {
                var mat = rippleMaterials[i];
                if (mat == null) continue;
                // Scroll downstream in V (along channel)
                mat.mainTextureOffset = new Vector2(0.02f * Mathf.Sin(flow * 0.7f + i), -flow);
            }
        }
    }
}
