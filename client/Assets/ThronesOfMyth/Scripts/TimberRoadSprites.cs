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
        public const string TwinCascade = "TwinCascade";
        public const string AncientOlive = "AncientOlive";
        public const string Cypress = "Cypress";
        public const string UmbrellaPine = "UmbrellaPine";
        public const string Grove = "Grove";
        public const string Oleander = "Oleander";
        public const string Lavender = "Lavender";
        public const string Daisies = "Daisies";
        public const string GrassStones = "GrassStones";
        public const string ReedBank = "ReedBank";
        public const string FlowerLedge = "FlowerLedge";
        public const string WetBoulders = "WetBoulders";
        public const string Cattails = "Cattails";

        private static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        private static readonly Vector3 CameraOffset = new Vector3(0f, 42f, -30f);
        private static readonly string[] SearchFolders =
        {
            "Art/TimberRoad/Sprites/",
            "Art/TimberRoad/Cascade/",
            "Art/TimberRoad/Trees/",
            "Art/TimberRoad/Understory/",
            "Art/TimberRoad/Banks/",
            "Art/TimberRoad/Haul/",
            "Art/TimberRoad/March/",
            "Art/TimberRoad/Sites/"
        };

        public static bool Available(string id) => Load(id) != null;

        public static Texture2D Load(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (textures.TryGetValue(id, out var cached) && cached != null) return cached;
            for (int i = 0; i < SearchFolders.Length; i++)
            {
                var tex = Resources.Load<Texture2D>(SearchFolders[i] + id);
                if (tex != null)
                {
                    textures[id] = tex;
                    return tex;
                }
            }
            return null;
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
            // StoneBridge is already painted in the strategy-camera isometric
            // (deck upper-right → lower-left). Adding river Atan2 yaw (~121°)
            // minus 25° ≈ 96° of extra yaw twisted the arch into vertical
            // pillar stacks. Keep zero extra yaw so the deck and arch read.
            Place(scenery, StoneBridge, mid, 3.1f, 0f, 1.5f);
        }

        public static void DressScenery(Transform scenery, System.Random random)
        {
            if (!TimberRoadPresentation.Enabled || scenery == null || random == null) return;
            PlaceBridgeOnRiver(scenery);
            PlaceCascade(scenery);
            TimberRoadCascadeFx.Place(scenery);
            PlaceRiverbanks(scenery);
            // Cliffs on northern / eastern rim bands — jittered so they never read as parade rows.
            for (int i = 0; i < 10; i++)
            {
                if ((i % 4) == 3) continue; // skip every fourth to break the grid
                float x = 6f + (i % 5) * 13.2f + ((i * 17) % 9) * 0.55f - 2f;
                float z = 56.5f + (i % 3) * 2.8f + ((i * 11) % 7) * 0.45f;
                if (x > ReleaseVersion.WorldSize - 4f || z > ReleaseVersion.WorldSize - 3f) continue;
                if (JourneyCorridor(x, z)) continue;
                Place(scenery, LimestoneCliff, new Vector3(x, 0f, z), 3.0f + (i % 3) * 0.35f, (i * 13) % 28 - 14f, 1.05f);
            }
            for (int i = 0; i < 8; i++)
            {
                if ((i % 3) == 2) continue;
                float x = 60f + (i % 3) * 3.2f + ((i * 7) % 5) * 0.6f;
                float z = 9f + i * 6.4f + ((i * 5) % 4) * 0.7f;
                if (z > ReleaseVersion.WorldSize - 4f) continue;
                if (JourneyCorridor(x, z)) continue;
                Place(scenery, LimestoneCliff, new Vector3(x, 0f, z), 2.9f + (i % 2) * 0.4f, 8f + i * 11f, 0.95f);
            }
            // Field-edge olives, sparse cypress near architecture, pines on ridges, groves at forest belt.
            PlaceTreesAndUnderstory(scenery);
            PlaceHaulProps(scenery);
            // Legacy atlas-01 clusters when newer trees unavailable.
            if (!Available(AncientOlive))
            {
                for (int i = 0; i < 22; i++)
                {
                    float x = 8f + (i * 17 % 55) + (i % 3) * 0.35f;
                    float z = 12f + (i * 13 % 48) + (i % 4) * 0.28f;
                    if (RoadBlocked(x, z)) continue;
                    float scale = 2.2f + (i % 5) * 0.18f;
                    Place(scenery, OliveCypress, new Vector3(x, 0f, z), scale, (i * 19) % 20 - 10f, 0.7f + (i % 3) * 0.08f);
                }
            }
            for (int i = 0; i < 14; i++)
            {
                float x = 10f + (i * 23 % 50);
                float z = 40f + (i * 11 % 22);
                if (RoadBlocked(x, z) || z < 34f) continue;
                Place(scenery, MediterraneanForest, new Vector3(x, 0f, z), 3.4f + (i % 4) * 0.2f, (i * 11) % 16 - 8f, 1.2f);
            }
        }

        private static void PlaceCascade(Transform scenery)
        {
            if (!Available(TwinCascade)) return;
            // Upstream of the painted river, elevated ledge — not on the bridge deck.
            Place(scenery, TwinCascade, new Vector3(10.5f, 0.02f, 50.5f), 4.6f, -18f, 1.6f);
        }

        private static void PlaceRiverbanks(Transform scenery)
        {
            // Alternate bank props along the river path; leave bridge approaches clear.
            var spots = new[]
            {
                new Vector3(12f, 0f, 45f), new Vector3(22f, 0f, 39f), new Vector3(42f, 0f, 28f),
                new Vector3(52f, 0f, 24f), new Vector3(16f, 0f, 46.5f), new Vector3(46f, 0f, 27f)
            };
            string[] ids = { ReedBank, FlowerLedge, WetBoulders, Cattails, ReedBank, FlowerLedge };
            for (int i = 0; i < spots.Length; i++)
            {
                if (!Available(ids[i])) continue;
                // Keep clear of bridge mid-span (~33,33)
                if (Vector3.Distance(spots[i], new Vector3(33f, 0f, 33f)) < 6f) continue;
                Place(scenery, ids[i], spots[i], 1.8f + (i % 3) * 0.15f, (i * 17) % 24 - 12f, 0.55f);
            }
        }

        private static void PlaceTreesAndUnderstory(Transform scenery)
        {
            // Ancient olives around field edges
            for (int i = 0; i < 16; i++)
            {
                float x = 7f + (i * 19 % 48) + (i % 3) * 0.4f;
                float z = 10f + (i * 11 % 28) + (i % 2) * 0.3f;
                if (RoadBlocked(x, z) || NearRiver(x, z)) continue;
                if (Available(AncientOlive))
                    Place(scenery, AncientOlive, new Vector3(x, 0f, z), 2.6f + (i % 4) * 0.2f, (i * 13) % 18 - 9f, 0.85f);
            }
            // Sparse cypress near citadel / architecture band — staggered, not a fence row.
            for (int i = 0; i < 6; i++)
            {
                if ((i % 3) == 1) continue;
                float x = 13.2f + i * 2.6f + ((i * 3) % 2) * 1.1f;
                float z = 15.4f + (i % 3) * 1.9f - 0.6f;
                if (RoadBlocked(x, z) || JourneyCorridor(x, z)) continue;
                if (Available(Cypress))
                    Place(scenery, Cypress, new Vector3(x, 0f, z), 3.0f + (i % 2) * 0.3f, i * 19f, 0.42f);
            }
            // Umbrella pines along northern ridge — broken spacing
            for (int i = 0; i < 10; i++)
            {
                if ((i % 4) == 3) continue;
                float x = 7.5f + i * 5.8f + ((i * 5) % 4) * 0.8f;
                float z = 54.2f + (i % 3) * 1.6f + ((i * 2) % 3) * 0.5f;
                if (x > ReleaseVersion.WorldSize - 4f) continue;
                if (JourneyCorridor(x, z)) continue;
                if (Available(UmbrellaPine))
                    Place(scenery, UmbrellaPine, new Vector3(x, 0f, z), 2.9f + (i % 3) * 0.22f, (i * 13) % 24 - 12f, 0.85f);
            }
            // Groves at forest transition
            for (int i = 0; i < 8; i++)
            {
                float x = 12f + (i * 21 % 40);
                float z = 42f + (i * 7 % 14);
                if (RoadBlocked(x, z)) continue;
                if (Available(Grove))
                    Place(scenery, Grove, new Vector3(x, 0f, z), 3.5f + (i % 3) * 0.2f, (i * 11) % 14 - 7f, 1.15f);
            }
            // Understory pockets — quiet clearings stay sparse
            string[] under = { Oleander, Lavender, Daisies, GrassStones };
            for (int i = 0; i < 28; i++)
            {
                float x = 6f + (i * 29 % 58) * 0.95f;
                float z = 8f + (i * 17 % 50) * 0.95f;
                if (RoadBlocked(x, z) || NearRiver(x, z)) continue;
                // Exclusion: leave quiet cores around clearings
                if ((i % 5) == 0) continue;
                string id = under[i % under.Length];
                if (!Available(id)) continue;
                Place(scenery, id, new Vector3(x, 0f, z), 1.15f + (i % 4) * 0.12f, (i * 23) % 30 - 15f, 0.4f);
            }
        }

        private static void PlaceHaulProps(Transform scenery)
        {
            // Loose boards / tied logs communicate yard state without duplicating mill art.
            if (Available("Boards"))
            {
                Place(scenery, "Boards", new Vector3(22.2f, 0f, 20.4f), 1.35f, 18f, 0.35f);
                Place(scenery, "Boards", new Vector3(19.6f, 0f, 22.1f), 1.2f, -12f, 0.3f);
            }
            if (Available("BoundLogs"))
            {
                Place(scenery, "BoundLogs", new Vector3(23.1f, 0f, 19.2f), 1.5f, 8f, 0.4f);
                Place(scenery, "BoundLogs", new Vector3(27.8f, 0f, 17.8f), 1.4f, -22f, 0.35f);
            }
            // Cart plates are wardrobe/shape references only — never a fake empty cart actor.
        }

        private static bool NearRiver(float x, float z)
        {
            // Coarse match to decorative river ribbon.
            float t = Mathf.InverseLerp(8f, 58f, x);
            float riverZ = Mathf.Lerp(48f, 22f, t);
            return Mathf.Abs(z - riverZ) < 2.4f;
        }

        private static bool RoadBlocked(float x, float z)
        {
            // Coarse match to main road corridors so marches stay readable.
            if (Mathf.Abs(x - z) < 2.2f && x < 70f) return true;
            if (Mathf.Abs(z - 20f) < 1.8f && x > 18f && x < 62f) return true;
            if (Mathf.Abs(x - 20f) < 1.8f && z > 18f && z < 62f) return true;
            return false;
        }

        /// <summary>
        /// Keep the citadel → worn road → stone bridge → timber mill journey readable.
        /// Gameplay road bounds stay unchanged; this only suppresses decorative crowding.
        /// </summary>
        private static bool JourneyCorridor(float x, float z)
        {
            // Diagonal haul toward bridge mid (33,33) and onward to typical mill clearings.
            if (Mathf.Abs(x - z) < 3.4f && x > 14f && x < 40f) return true;
            if (Vector2.Distance(new Vector2(x, z), new Vector2(33f, 33f)) < 7.5f) return true;
            if (Vector2.Distance(new Vector2(x, z), new Vector2(22f, 20.5f)) < 4.5f) return true;
            if (Vector2.Distance(new Vector2(x, z), new Vector2(28f, 18.5f)) < 3.8f) return true;
            return false;
        }

        private static Material MaterialFor(string id, Texture2D tex)
        {
            if (materials.TryGetValue(id, out var existing) && existing != null) return existing;
            // Dedicated cutout — Built-in Standard/Unlit cutout mode toggles left black atlas pads
            // opaque in the review player; clip() against alpha is authoritative here.
            var shader = Shader.Find("ThronesOfMyth/TimberRoadCutout") ?? Shader.Find("Unlit/Transparent Cutout") ?? Shader.Find("Standard");
            var material = new Material(shader)
            {
                name = "Timber Road illustrated · " + id,
                mainTexture = tex,
                color = Color.white
            };
            material.SetTexture("_MainTex", tex);
            material.SetFloat("_Cutoff", 0.35f);
            material.renderQueue = (int)RenderQueue.AlphaTest;
            materials[id] = material;
            return material;
        }
    }
}
