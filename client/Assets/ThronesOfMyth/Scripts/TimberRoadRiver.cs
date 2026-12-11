using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ThronesOfMyth
{
    /// <summary>
    /// Opt-in Timber Road river: deep current, pebble shallows, scrolling ripples and foam.
    /// Presentation only — Ground y=0 remains authoritative for movement.
    /// Flat quads (not cubes) so segment joins and side faces never read as a white strip.
    /// </summary>
    public sealed class TimberRoadRiver : MonoBehaviour
    {
        private static readonly Vector3[] Path =
        {
            new Vector3(8f, 0.04f, 48f), new Vector3(18f, 0.04f, 42f), new Vector3(28f, 0.04f, 36f),
            new Vector3(38f, 0.04f, 30f), new Vector3(48f, 0.04f, 26f), new Vector3(58f, 0.04f, 22f)
        };

        private readonly List<Material> rippleMaterials = new List<Material>();
        private Transform deepRoot, shallowRoot, rippleRoot, foamRoot;
        private float flow;

        public Transform DeepRoot => deepRoot;
        public Transform ShallowRoot => shallowRoot;
        public Transform RippleRoot => rippleRoot;
        public Transform FoamRoot => foamRoot;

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

            deepRoot = new GameObject("Deep channel").transform;
            deepRoot.SetParent(transform, false);
            shallowRoot = new GameObject("Pebble shallows").transform;
            shallowRoot.SetParent(transform, false);
            rippleRoot = new GameObject("Ripples").transform;
            rippleRoot.SetParent(transform, false);
            foamRoot = new GameObject("Foam").transform;
            foamRoot.SetParent(transform, false);

            for (int i = 0; i < Path.Length - 1; i++)
            {
                Vector3 a = Path[i], b = Path[i + 1];
                Vector3 mid = (a + b) * 0.5f;
                Vector3 dir = b - a;
                float length = dir.magnitude;
                float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                // Overlap neighbors so joins never flash meadow through the seam.
                float span = length + 0.95f;

                var channel = FlatWater(deepRoot, art, mid + Vector3.up * 0.002f, 1.75f, span, yaw);
                ApplyWaterMaterial(channel, deep, new Color(0.38f, 0.58f, 0.62f, 0.92f), new Vector2(1.05f, span * 0.22f), false);

                var bank = FlatWater(shallowRoot, art, mid + Vector3.up * 0.006f, 2.45f, span + 0.15f, yaw);
                ApplyWaterMaterial(bank, shallow, new Color(0.62f, 0.68f, 0.55f, 0.48f), new Vector2(1.35f, span * 0.18f), false);

                if (ripple != null)
                {
                    var rip = FlatWater(rippleRoot, art, mid + Vector3.up * 0.012f, 1.55f, span * 0.92f, yaw);
                    var mat = ApplyWaterMaterial(rip, ripple, new Color(0.85f, 0.92f, 0.95f, 0.22f), new Vector2(1.15f, span * 0.32f), true);
                    if (mat != null) rippleMaterials.Add(mat);
                }
            }

            if (foam != null)
            {
                for (int i = 1; i < Path.Length - 1; i += 2)
                {
                    if (Vector3.Distance(Path[i], new Vector3(33f, 0f, 33f)) < 5.5f) continue;
                    var tongue = FlatWater(foamRoot, art, Path[i] + new Vector3(0f, 0.016f, 0f), 1.0f, 0.55f, i * 17f);
                    ApplyWaterMaterial(tongue, foam, new Color(0.92f, 0.96f, 0.98f, 0.32f), new Vector2(1f, 1f), false);
                }
            }

            // Continuous deep under the stone bridge so the deck does not leak meadow light.
            var under = FlatWater(deepRoot, art, new Vector3(33f, 0.01f, 33f), 2.05f, 3.6f, -35f);
            ApplyWaterMaterial(under, deep, new Color(0.34f, 0.54f, 0.60f, 0.95f), new Vector2(1.15f, 1.05f), false);
        }

        private static Transform FlatWater(Transform parent, WorldArtFactory art, Vector3 at, float width, float length, float yaw)
        {
            // Quad lies on XZ — never a cube (cube side faces read as white strip joins).
            var plate = art.Shape(parent, PrimitiveType.Quad, at, new Vector3(width, length, 1f), new Color(0.3f, 0.5f, 0.55f));
            plate.localRotation = Quaternion.Euler(90f, yaw, 0f);
            Object.Destroy(plate.GetComponent<Collider>());
            return plate;
        }

        private static Material ApplyWaterMaterial(Transform plate, Texture2D map, Color tint, Vector2 scale, bool softGloss)
        {
            var renderer = plate.GetComponent<Renderer>();
            if (renderer == null) return null;
            var material = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Standard"))
            {
                name = "Timber Road water",
                color = tint,
                mainTexture = map
            };
            if (map != null) material.mainTextureScale = scale;
            if (material.shader != null && material.shader.name == "Standard")
            {
                SetFade(material);
                material.SetFloat("_Glossiness", softGloss ? 0.28f : 0.12f);
                material.SetFloat("_Metallic", 0.02f);
            }
            material.renderQueue = 3000;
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
                mat.mainTextureOffset = new Vector2(0.02f * Mathf.Sin(flow * 0.7f + i), -flow);
            }
        }
    }
}