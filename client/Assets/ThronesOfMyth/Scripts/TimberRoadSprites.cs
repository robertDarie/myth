using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ThronesOfMyth
{
    /// <summary>
    /// Opt-in Timber Road illustrated 2.5D sprites. Presentation only — no colliders or gameplay.
    /// Quads face the strategy camera and use cutout materials for depth sorting.
    /// </summary>
    public static class TimberRoadSprites
    {
        public const string GreekCitadel = "GreekCitadel";
        public const string TimberMill = "TimberMill";
        public const string StoneBridge = "StoneBridge";
        public const string OliveCypress = "OliveCypress";
        public const string LimestoneCliff = "LimestoneCliff";
        public const string MediterraneanForest = "MediterraneanForest";

        private static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        private static readonly Vector3 CameraOffset = new Vector3(0f, 42f, -30f);

        public static bool Available(string id) => Load(id) != null;

        public static Texture2D Load(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (textures.TryGetValue(id, out var cached) && cached != null) return cached;
            var tex = Resources.Load<Texture2D>("Art/TimberRoad/Sprites/" + id);
            if (tex != null) textures[id] = tex;
            return tex;
        }

        public static Transform Place(Transform parent, string id, Vector3 worldAt, float worldHeight, float yawDegrees = 0f, float shadowRadius = 0f)
        {
            if (!TimberRoadPresentation.Enabled || parent == null) return null;
            var tex = Load(id);
            if (tex == null) return null;
            float aspect = tex.width / (float)Mathf.Max(1, tex.height);
            float width = worldHeight * aspect;
            var root = new GameObject("Illustrated · " + id).transform;
            root.SetParent(parent, false);
            // Local so city/mill roots place at their actor origin; scenery uses world==local.
            root.localPosition = worldAt;
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = id + " plate";
            UnityEngine.Object.Destroy(quad.GetComponent<Collider>());
            var plate = quad.transform;
            plate.SetParent(root, false);
            // Pivot at ground contact: quad is centered by default, shift up by half height.
            plate.localPosition = new Vector3(0f, worldHeight * 0.5f, 0f);
            plate.localScale = new Vector3(width, worldHeight, 1f);
            // Face strategy camera; optional yaw for bridge/road alignment.
            var face = Quaternion.LookRotation(-CameraOffset.normalized, Vector3.up);
            root.localRotation = face * Quaternion.Euler(0f, yawDegrees, 0f);
            var renderer = plate.GetComponent<Renderer>();
            renderer.sharedMaterial = MaterialFor(id, tex);
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            // Stable transparent sort key: farther Z draws first for soft stacks.
            renderer.sortingOrder = Mathf.RoundToInt(-root.position.z * 10f + root.position.x);
            if (shadowRadius > 0.05f)
                TimberRoadPresentation.PlaceContactShadow(root, root.position + Vector3.up * 0.03f, shadowRadius);
            return root;
        }

        public static void PlaceBridgeOnRiver(Transform scenery)
        {
            if (!TimberRoadPresentation.Enabled || scenery == null) return;
            // Match PlaceShallowRiver mid-span so both ends meet the worn road visually.
            var a = new Vector3(28f, 0.05f, 36f);
            var b = new Vector3(38f, 0.05f, 30f);
            var mid = (a + b) * 0.5f;
            var dir = b - a;
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            // Bridge art faces camera; yaw tweak aligns deck with river crossing.
            Place(scenery, StoneBridge, mid, 2.8f, yaw - 25f, 1.4f);
        }

        public static void DressScenery(Transform scenery, System.Random random)
        {
            if (!TimberRoadPresentation.Enabled || scenery == null || random == null) return;
            PlaceBridgeOnRiver(scenery);
            // Cliffs on northern / eastern rim bands — deterministic seeds.
            for (int i = 0; i < 10; i++)
            {
                float x = 6f + (i % 5) * 14f + (i * 3 % 5) * 0.4f;
                float z = 58f + (i % 3) * 3.5f + (i * 7 % 4) * 0.3f;
                if (x > ReleaseVersion.WorldSize - 4f || z > ReleaseVersion.WorldSize - 3f) continue;
                Place(scenery, LimestoneCliff, new Vector3(x, 0f, z), 3.2f + (i % 3) * 0.25f, (i % 2) * 8f - 4f, 1.1f);
            }
            for (int i = 0; i < 8; i++)
            {
                float x = 62f + (i % 3) * 4f;
                float z = 10f + i * 7f;
                if (z > ReleaseVersion.WorldSize - 4f) continue;
                Place(scenery, LimestoneCliff, new Vector3(x, 0f, z), 3.0f + (i % 2) * 0.35f, 12f + i * 3f, 1.0f);
            }
            // Olive / cypress accents — avoid road centerlines (caller already clears some).
            for (int i = 0; i < 22; i++)
            {
                float x = 8f + (i * 17 % 55) + (i % 3) * 0.35f;
                float z = 12f + (i * 13 % 48) + (i % 4) * 0.28f;
                if (RoadBlocked(x, z)) continue;
                float scale = 2.2f + (i % 5) * 0.18f;
                Place(scenery, OliveCypress, new Vector3(x, 0f, z), scale, (i * 19) % 20 - 10f, 0.7f + (i % 3) * 0.08f);
            }
            for (int i = 0; i < 14; i++)
            {
                float x = 10f + (i * 23 % 50);
                float z = 40f + (i * 11 % 22);
                if (RoadBlocked(x, z) || z < 34f) continue;
                Place(scenery, MediterraneanForest, new Vector3(x, 0f, z), 3.4f + (i % 4) * 0.2f, (i * 11) % 16 - 8f, 1.2f);
            }
        }

        private static bool RoadBlocked(float x, float z)
        {
            // Coarse match to main road corridors so marches stay readable.
            if (Mathf.Abs(x - z) < 2.2f && x < 70f) return true;
            if (Mathf.Abs(z - 20f) < 1.8f && x > 18f && x < 62f) return true;
            if (Mathf.Abs(x - 20f) < 1.8f && z > 18f && z < 62f) return true;
            return false;
        }

        private static Material MaterialFor(string id, Texture2D tex)
        {
            if (materials.TryGetValue(id, out var existing) && existing != null) return existing;
            var material = new Material(Shader.Find("Standard"))
            {
                name = "Timber Road illustrated · " + id,
                mainTexture = tex,
                color = Color.white
            };
            // Cutout keeps ZWrite so armies sort behind/forward correctly.
            material.SetFloat("_Mode", 1f);
            material.SetInt("_SrcBlend", (int)BlendMode.One);
            material.SetInt("_DstBlend", (int)BlendMode.Zero);
            material.SetInt("_ZWrite", 1);
            material.EnableKeyword("_ALPHATEST_ON");
            material.DisableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.SetFloat("_Cutoff", 0.32f);
            material.renderQueue = (int)RenderQueue.AlphaTest;
            material.SetFloat("_Glossiness", 0.08f);
            material.SetFloat("_Metallic", 0f);
            materials[id] = material;
            return material;
        }
    }
}
