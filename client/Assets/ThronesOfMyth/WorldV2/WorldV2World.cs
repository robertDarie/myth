using System.Collections.Generic;
using UnityEngine;

namespace ThronesOfMyth
{
    public sealed class WorldV2Marker : MonoBehaviour { }

    /// <summary>Builds the valley meshes. Gameplay coordinates stay on the server snapshot.</summary>
    public static class WorldV2World
    {
        public static float OriginX = 90f;
        public static float OriginZ = 84f;
        public const float ChunkSize = 64f;
        public static Transform ValleyRoot;
        public static float BuildMs;

        public static void Build(Transform root, WorldV2Journey.Span span, int resolution, out Texture2D ground, out int rendererCount)
        {
            float started = Time.realtimeSinceStartup;
            ValleyRoot = root;
            WorldV2Art.LoadTiles();
            bool chart = WorldV2Presentation.UniqueChart || WorldV2Art.TryAuthored("WorldV2_MeadowChart") != null;
            ground = null;
            var groundShader = Shader.Find("ThronesOfMyth/WorldV2Ground");
            if (groundShader == null) throw new System.InvalidOperationException("WorldV2 ground shader was not included in the player.");
            var groundMat = new Material(groundShader);
            if (chart)
            {
                var authored = WorldV2Art.TryAuthored("WorldV2_MeadowChart");
                ground = authored != null ? authored : WorldV2Paint.Ground(resolution, span, OriginX, OriginZ, ChunkSize);
                ground.name = authored != null ? "WorldV2_MeadowChart authored" : "TEMPORARY meadow chart " + resolution;
                BindGround(groundMat, false, ground);
                WorldV2Art.LastMode = "unique chart " + ground.width;
                Debug.Log("WorldV2 unique chart " + ground.width + " in " + ((Time.realtimeSinceStartup - started) * 1000f).ToString("0") + " ms");
            }
            else
            {
                BindGround(groundMat, true, null);
                Debug.Log("WorldV2 skipped the 4096 chart. " + WorldV2Art.LastMode);
            }
            var roadMat = new Material(Shader.Find("ThronesOfMyth/WorldV2Road"));
            roadMat.mainTexture = WorldV2Art.OchreRoad;
            roadMat.SetTexture("_Shoulder", WorldV2Art.RoadShoulder);
            var water = WorldV2Paint.Water();
            var waterMat = new Material(Shader.Find("ThronesOfMyth/WorldV2Water"));
            waterMat.mainTexture = water;
            waterMat.SetTexture("_Shallow", WorldV2Art.ShallowWater);
            waterMat.SetTexture("_Deep", WorldV2Art.DeepWater);
            waterMat.SetTexture("_Foam", WorldV2Art.RiverFoam);
            waterMat.SetFloat("_Authored", WorldV2Art.Authored.Contains("WorldV2_ShallowWater") ? 1f : 0f);
            var stoneMat = new Material(groundShader);
            BindGround(stoneMat, false, WorldV2Paint.Stone());
            stoneMat.mainTextureScale = new Vector2(2.4f, 1.2f);
            var shadows = new[]
            {
                ShadowMaterial(WorldV2Art.ShadowWide),
                ShadowMaterial(WorldV2Art.ShadowOffset),
                ShadowMaterial(WorldV2Art.ShadowIrregular)
            };
            MeshPiece(root, "Valley terrain", Terrain(span), groundMat, true);
            MeshPiece(root, "Valley road", Road(span), roadMat, true);
            MeshPiece(root, "Valley river", River(span), waterMat, false);
            Bridge(root, span, stoneMat, shadows[0]);
            Cascade(root, span);
            Dress(root, span, shadows);
            var plain = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plain.name = "WorldV2 distant plain";
            plain.transform.SetParent(root, false);
            plain.transform.position = new Vector3(128f, -0.45f, 128f);
            plain.transform.localScale = new Vector3(256f, 0.2f, 256f);
            var plainMat = new Material(groundShader);
            BindGround(plainMat, false, Texture2D.whiteTexture);
            plainMat.color = new Color(0.24f, 0.34f, 0.16f);
            var plainRenderer = plain.GetComponent<Renderer>();
            plainRenderer.sharedMaterial = plainMat;
            plainRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Object.Destroy(plain.GetComponent<Collider>());
            string survey = WorldV2Channel.Survey(span, out float clearance, out int violations);
            Debug.Log("WorldV2 river clearance " + clearance.ToString("0.###") + " violations " + violations + "\n" + survey);
            if (violations > 0) Debug.LogError("WorldV2 riverbed is not below the water. " + survey);
            BuildMs = (Time.realtimeSinceStartup - started) * 1000f;
            rendererCount = root.GetComponentsInChildren<Renderer>().Length;
        }

        public static void SetVisible(System.Predicate<string> keep)
        {
            if (ValleyRoot == null) return;
            foreach (var renderer in ValleyRoot.GetComponentsInChildren<Renderer>(true))
                renderer.enabled = keep(renderer.gameObject.name);
        }

        private static void BindGround(Material mat, bool splat, Texture chart)
        {
            mat.SetFloat("_Splat", splat ? 1f : 0f);
            mat.SetFloat("_Tile", 0.12f);
            mat.color = Color.white;
            if (chart != null) mat.mainTexture = chart;
            mat.SetTexture("_Sun", WorldV2Art.MeadowSun);
            mat.SetTexture("_Shade", WorldV2Art.MeadowShade);
            mat.SetTexture("_Flower", WorldV2Art.MeadowFlowers);
            mat.SetTexture("_Dry", WorldV2Art.DryGrass);
            mat.SetTexture("_Rock", WorldV2Art.RockyGround);
            mat.SetTexture("_Bed", WorldV2Art.Riverbed);
            mat.SetTexture("_Bank", WorldV2Art.Riverbank);
        }

        private static Material ShadowMaterial(Texture2D tex)
        {
            var shader = Shader.Find("Sprites/Default");
            var mat = new Material(shader != null ? shader : Shader.Find("Unlit/Transparent"));
            mat.mainTexture = tex;
            mat.color = Color.white;
            return mat;
        }

        private static void MeshPiece(Transform root, string name, Mesh mesh, Material material, bool shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            go.AddComponent<WorldV2Marker>();
        }

        private static Mesh Terrain(WorldV2Journey.Span span)
        {
            const int n = 120;
            var verts = new Vector3[(n + 1) * (n + 1)];
            var uvs = new Vector2[verts.Length];
            var colors = new Color[verts.Length];
            var tris = new int[n * n * 6];
            for (int z = 0; z <= n; z++)
            for (int x = 0; x <= n; x++)
            {
                float u = x / (float)n;
                float v = z / (float)n;
                float wx = OriginX + u * ChunkSize;
                float wz = OriginZ + v * ChunkSize;
                int index = z * (n + 1) + x;
                verts[index] = new Vector3(wx, WorldV2Channel.Height(wx, wz, span), wz);
                uvs[index] = new Vector2(u, v);
                colors[index] = Mask(wx, wz, span);
            }
            int t = 0;
            for (int z = 0; z < n; z++)
            for (int x = 0; x < n; x++)
            {
                int i = z * (n + 1) + x;
                tris[t++] = i;
                tris[t++] = i + n + 1;
                tris[t++] = i + 1;
                tris[t++] = i + 1;
                tris[t++] = i + n + 1;
                tris[t++] = i + n + 2;
            }
            var mesh = new Mesh { name = "WorldV2 terrain" };
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.colors = colors;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Color Mask(float wx, float wz, WorldV2Journey.Span span)
        {
            WorldV2Channel.Frame(new Vector2(wx, wz), span, out _, out float across, out float fromCenter);
            float absD = Mathf.Abs(fromCenter);
            float bed = absD <= WorldV2Channel.WaterReach ? 1f
                : absD >= WorldV2Channel.BankOuter ? 0f
                : Mathf.Lerp(0.62f, 0f, Mathf.InverseLerp(WorldV2Channel.WaterReach, WorldV2Channel.BankOuter, absD));
            float sun = Mathf.PerlinNoise(wx * 0.03f + 0.2f, wz * 0.03f);
            float rock = bed < 0.2f && Mathf.PerlinNoise(wx * 0.05f + 4f, wz * 0.05f) > 0.72f ? 0.85f : 0f;
            float flower = bed < 0.12f && Mathf.Abs(across) > 3.4f && Mathf.PerlinNoise(wx * 0.08f + 2f, wz * 0.07f) > 0.7f ? 0.8f : 0f;
            return new Color(bed, rock, flower, Mathf.Lerp(0.22f, 0.92f, sun));
        }

        private static Mesh Road(WorldV2Journey.Span span)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var colors = new List<Color>();
            var tris = new List<int>();
            float start = -span.length * WorldV2Journey.DeckAlong + 0.35f;
            float end = span.length * (1f - WorldV2Journey.DeckAlong) - 0.45f;
            AddRoadSpan(span, verts, uvs, colors, tris, start, -WorldV2Channel.RoadInner);
            AddRoadSpan(span, verts, uvs, colors, tris, WorldV2Channel.RoadInner, end);
            return Colored(verts, uvs, colors, tris, "WorldV2 road");
        }

        private static void AddRoadSpan(WorldV2Journey.Span span, List<Vector3> verts, List<Vector2> uvs, List<Color> colors, List<int> tris, float from, float to)
        {
            const int steps = 28;
            int origin = verts.Count;
            Color shoulder = new Color(0.40f, 0.32f, 0.16f, 0.35f);
            Color ochre = new Color(0.52f, 0.34f, 0.16f, 1f);
            for (int i = 0; i <= steps; i++)
            {
                float t = Mathf.Lerp(from, to, i / (float)steps);
                float wobble = Mathf.Sin(t * 0.47f) * 0.16f;
                float half = 1.85f + 0.22f * Mathf.Sin(t * 0.83f + 0.7f);
                Vector2 mid = span.center + span.dir * t + span.perp * wobble;
                AddRoad(span, verts, uvs, colors, mid - span.perp * half, t, 0f, shoulder);
                AddRoad(span, verts, uvs, colors, mid - span.perp * half * 0.42f, t, 0.35f, ochre);
                AddRoad(span, verts, uvs, colors, mid + span.perp * half * 0.42f, t, 0.65f, ochre);
                AddRoad(span, verts, uvs, colors, mid + span.perp * half, t, 1f, shoulder);
                if (i == 0) continue;
                int b = origin + i * 4;
                int a = b - 4;
                for (int e = 0; e < 3; e++)
                {
                    tris.Add(a + e); tris.Add(b + e); tris.Add(a + e + 1);
                    tris.Add(a + e + 1); tris.Add(b + e); tris.Add(b + e + 1);
                }
            }
        }

        private static void AddRoad(WorldV2Journey.Span span, List<Vector3> verts, List<Vector2> uvs, List<Color> colors, Vector2 p, float along, float v, Color color)
        {
            float y = WorldV2Channel.Height(p.x, p.y, span) + 0.045f;
            float surface = WorldV2Channel.WaterSurface(WorldV2Journey.Across(p, span));
            if (y < surface + 0.1f) y = surface + 0.1f;
            verts.Add(new Vector3(p.x, y, p.y));
            uvs.Add(new Vector2(along * 0.18f, v));
            colors.Add(color);
        }

        private static Mesh River(WorldV2Journey.Span span)
        {
            const int steps = 64;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var colors = new List<Color>();
            var tris = new List<int>();
            for (int i = 0; i <= steps; i++)
            {
                float s = Mathf.Lerp(-20f, 18f, i / (float)steps);
                float half = 1.78f + 0.18f * Mathf.Sin(s * 0.37f + 0.4f);
                float y = WorldV2Channel.WaterSurface(s);
                Color shore = new Color(0.45f, 0.80f, 0.72f, 0.78f);
                Color channel = new Color(0.12f, 0.50f, 0.60f, 0.9f);
                Color deep = new Color(0.05f, 0.30f, 0.44f, 0.94f);
                AddRiver(verts, uvs, colors, WorldV2Channel.RiverPoint(span, s, -half), i, 0f, y, shore);
                AddRiver(verts, uvs, colors, WorldV2Channel.RiverPoint(span, s, -half * 0.45f), i, 0.28f, y, channel);
                AddRiver(verts, uvs, colors, WorldV2Channel.RiverPoint(span, s, 0f), i, 0.5f, y, deep);
                AddRiver(verts, uvs, colors, WorldV2Channel.RiverPoint(span, s, half * 0.45f), i, 0.72f, y, channel);
                AddRiver(verts, uvs, colors, WorldV2Channel.RiverPoint(span, s, half), i, 1f, y, shore);
                if (i == 0) continue;
                int b = i * 5;
                int a = b - 5;
                for (int e = 0; e < 4; e++)
                {
                    tris.Add(a + e); tris.Add(b + e); tris.Add(a + e + 1);
                    tris.Add(a + e + 1); tris.Add(b + e); tris.Add(b + e + 1);
                }
            }
            return Colored(verts, uvs, colors, tris, "WorldV2 river");
        }

        private static void AddRiver(List<Vector3> verts, List<Vector2> uvs, List<Color> colors, Vector2 p, int step, float v, float y, Color color)
        {
            verts.Add(new Vector3(p.x, y, p.y));
            uvs.Add(new Vector2(step * 0.08f, v));
            colors.Add(color);
        }

        private static void Bridge(Transform root, WorldV2Journey.Span span, Material stone, Material shadow)
        {
            var assembly = new GameObject("Bridge assembly");
            assembly.transform.SetParent(root, false);
            assembly.AddComponent<WorldV2Marker>();
            // Temporary limestone until an east-west arch plate is supplied. Footprint stays 5.4 by 2.3.
            StoneBox(assembly.transform, "Bridge deck", span.center, WorldV2Channel.DeckCenterY, new Vector3(WorldV2Journey.HalfWidth * 2f, WorldV2Channel.DeckThickness, WorldV2Journey.HalfLength * 2f), span.dir, stone);
            Rail(assembly.transform, span, 1f, 0.92f, stone, "Bridge near parapet");
            Rail(assembly.transform, span, -1f, 0.52f, stone, "Bridge far parapet");
            var arch = new GameObject("Bridge arch");
            arch.transform.SetParent(assembly.transform, false);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector2 pierAt = span.center + span.perp * (sign * 0.72f);
                float bed = WorldV2Channel.Height(pierAt.x, pierAt.y, span);
                float pierHeight = Mathf.Max(0.2f, WorldV2Channel.DeckBottom - bed);
                StoneBox(arch.transform, "Bridge arch pier", pierAt, bed + pierHeight * 0.5f, new Vector3(0.42f, pierHeight, 1.35f), span.dir, stone);
                Vector2 end = span.center + span.dir * (sign * (WorldV2Journey.HalfLength + 0.48f));
                float ground = WorldV2Channel.Height(end.x, end.y, span);
                StoneBox(assembly.transform, "Bridge abutment", end, ground + 0.08f, new Vector3(WorldV2Journey.HalfWidth * 2f + 0.35f, 0.16f, 0.85f), span.dir, stone);
                Decal(assembly.transform, "Bridge ground transition", end, span, new Vector2(2.6f, 1.5f), 0.35f * sign, new Color(0.50f, 0.42f, 0.30f, 0.55f));
            }
            float bedCenter = WorldV2Channel.Height(span.center.x, span.center.y, span);
            var contact = GameObject.CreatePrimitive(PrimitiveType.Quad);
            contact.name = "Bridge water contact";
            Object.Destroy(contact.GetComponent<Collider>());
            contact.transform.SetParent(assembly.transform, false);
            contact.transform.position = new Vector3(span.center.x, bedCenter + 0.04f, span.center.y);
            contact.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            contact.transform.localScale = new Vector3(1.7f, 4.4f, 1f);
            var contactRenderer = contact.GetComponent<Renderer>();
            contactRenderer.sharedMaterial = shadow;
            contactRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            contact.AddComponent<WorldV2Marker>();
            var illustrated = WorldV2Art.TryAuthored("WorldV2_StoneBridge_EW_Deck");
            if (illustrated != null) Debug.Log("WorldV2 authored deck texture is present. The temporary boxes remain until the plate pivot is bound.");
        }

        private static void Rail(Transform root, WorldV2Journey.Span span, float side, float height, Material stone, string name)
        {
            Vector2 mid = span.center + span.perp * (side * (WorldV2Journey.HalfWidth - 0.16f));
            StoneBox(root, name, mid, WorldV2Channel.DeckTop + height * 0.5f, new Vector3(0.34f, height, WorldV2Journey.HalfLength * 2f - 0.05f), span.dir, stone);
            for (int i = 0; i < 5; i++)
            {
                float along = Mathf.Lerp(-WorldV2Journey.HalfLength + 0.35f, WorldV2Journey.HalfLength - 0.35f, i / 4f);
                Vector2 post = span.center + span.dir * along + span.perp * (side * (WorldV2Journey.HalfWidth - 0.16f));
                StoneBox(root, name + " post", post, WorldV2Channel.DeckTop + (height + 0.22f) * 0.5f, new Vector3(0.42f, height + 0.22f, 0.42f), span.dir, stone);
            }
        }

        private static void StoneBox(Transform root, string name, Vector2 at, float y, Vector3 scale, Vector2 forward, Material stone)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            Object.Destroy(box.GetComponent<Collider>());
            box.transform.SetParent(root, false);
            box.transform.position = new Vector3(at.x, y, at.y);
            box.transform.rotation = Quaternion.LookRotation(new Vector3(forward.x, 0f, forward.y), Vector3.up);
            box.transform.localScale = scale;
            var renderer = box.GetComponent<Renderer>();
            renderer.sharedMaterial = stone;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
            if (name.Contains("near parapet")) renderer.sortingOrder = 20;
            box.AddComponent<WorldV2Marker>();
        }

        private static void Cascade(Transform root, WorldV2Journey.Span span)
        {
            var tex = Resources.Load<Texture2D>("Art/TimberRoad/Cascade/TwinCascade");
            if (tex == null) return;
            float s = (WorldV2Channel.FallsLip + WorldV2Channel.FallsPool) * 0.5f;
            Vector2 at = WorldV2Channel.RiverPoint(span, s, 0f);
            float mid = (WorldV2Channel.UpstreamSurface + WorldV2Channel.PoolSurface) * 0.5f;
            const float spriteH = 1.45f;
            var go = SpriteQuad(root, tex, "Waterfall sheet");
            go.transform.position = new Vector3(at.x, mid + spriteH * 0.15f, at.y);
            float aspect = tex.width / (float)Mathf.Max(1, tex.height);
            go.transform.localScale = new Vector3(spriteH * aspect, spriteH, 1f);
        }

        private static void Dress(Transform root, WorldV2Journey.Span span, Material[] shadows)
        {
            Place(root, "Art/TimberRoad/Sprites/GreekCitadel", new Vector3(span.home.x, 0f, span.home.y), 5.4f, span, shadows);
            Place(root, "Art/TimberRoad/Sprites/TimberMill", new Vector3(span.wood.x, 0f, span.wood.y), 3.2f, span, shadows);
            Decal(root, "Citadel courtyard", span.home, span, new Vector2(4.6f, 3.4f), 18f, new Color(0.58f, 0.50f, 0.38f, 0.5f));
            Decal(root, "Mill working yard", span.wood, span, new Vector2(3.1f, 2.4f), -12f, new Color(0.50f, 0.34f, 0.16f, 0.48f));
            Decal(root, "Gate entrance ground", span.home + span.dir * 2.2f, span, new Vector2(2.4f, 1.35f), 0f, new Color(0.48f, 0.32f, 0.16f, 0.42f));
            var props = new[]
            {
                "Art/TimberRoad/Trees/AncientOlive",
                "Art/TimberRoad/Trees/Cypress",
                "Art/TimberRoad/Sprites/MediterraneanForest",
                "Art/TimberRoad/Understory/Lavender",
                "Art/TimberRoad/Understory/GrassStones",
                "Art/TimberRoad/Banks/WetBoulders",
                "Art/TimberRoad/Banks/FlowerLedge",
                "Art/TimberRoad/Banks/Cattails"
            };
            var rng = new System.Random(WorldV2Paint.Seed);
            var groves = new List<Vector2>();
            int guard = 0;
            while (groves.Count < 8 && guard++ < 240)
            {
                var anchor = new Vector2(OriginX + 6f + (float)rng.NextDouble() * (ChunkSize - 12f), OriginZ + 6f + (float)rng.NextDouble() * (ChunkSize - 12f));
                if (!Open(anchor, span, 3.3f)) continue;
                bool spaced = true;
                foreach (var other in groves)
                    if (Vector2.Distance(other, anchor) < 7.4f) spaced = false;
                if (!spaced) continue;
                groves.Add(anchor);
                int trees = 3 + rng.Next(3);
                for (int i = 0; i < trees; i++)
                {
                    float ang = (float)(rng.NextDouble() * Mathf.PI * 2f);
                    float rad = 0.35f + (float)rng.NextDouble() * (i == 0 ? 0.2f : 1.9f);
                    var spot = anchor + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * rad;
                    if (!Open(spot, span, 2.8f)) continue;
                    WorldV2Channel.Frame(spot, span, out _, out _, out float fromCenter);
                    bool bankSide = Mathf.Abs(fromCenter) < WorldV2Channel.BankOuter + 0.8f;
                    string path = bankSide ? props[5 + rng.Next(3)] : rng.Next(6) == 0 ? props[1] : rng.Next(5) == 0 ? props[2] : rng.Next(3) == 0 ? props[3] : props[0];
                    float h = path.Contains("Cypress") ? 2.6f + (float)rng.NextDouble() * 0.9f
                        : path.Contains("Forest") ? 3.4f + (float)rng.NextDouble() * 0.8f
                        : path.Contains("Olive") ? 2.2f + (float)rng.NextDouble() * 0.7f
                        : 1.05f + (float)rng.NextDouble() * 0.55f;
                    Place(root, path, new Vector3(spot.x, 0f, spot.y), h, span, shadows);
                }
                for (int i = 0; i < 4; i++)
                {
                    float ang = (float)(rng.NextDouble() * Mathf.PI * 2f);
                    var spot = anchor + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (1.2f + (float)rng.NextDouble());
                    if (!Open(spot, span, 2.8f)) continue;
                    Place(root, rng.Next(2) == 0 ? props[3] : props[4], new Vector3(spot.x, 0f, spot.y), 0.9f + (float)rng.NextDouble() * 0.45f, span, shadows);
                }
            }
            for (int i = 0; i < 22; i++)
            {
                float s = Mathf.Lerp(-16f, 14f, i / 21f);
                if (s > WorldV2Channel.FallsLip - 0.3f && s < WorldV2Channel.FallsPool + 0.7f) continue;
                float side = i % 2 == 0 ? 1f : -1f;
                float jitter = ((i * 17) % 5 - 2) * 0.12f;
                Vector2 at = WorldV2Channel.RiverPoint(span, s, side * (WorldV2Channel.ChannelShore + 0.45f + jitter));
                if (!BankSpot(at, span)) continue;
                string path = i % 3 == 0 ? props[5] : i % 3 == 1 ? props[6] : props[7];
                Place(root, path, new Vector3(at.x, 0f, at.y), 1.05f + (i % 4) * 0.16f, span, shadows);
            }
            Place(root, "Art/TimberRoad/Haul/BoundLogs", new Vector3(WorldV2Journey.NearWoodX, 0f, WorldV2Journey.NearWoodZ), 1.4f, span, shadows);
        }

        private static bool Open(Vector2 p, WorldV2Journey.Span span, float roadPad)
        {
            if (p.x < OriginX + 3f || p.x > OriginX + ChunkSize - 3f || p.y < OriginZ + 3f || p.y > OriginZ + ChunkSize - 3f) return false;
            WorldV2Channel.Frame(p, span, out float along, out float across, out float fromCenter);
            if (Mathf.Abs(fromCenter) < WorldV2Channel.ChannelShore + 0.1f) return false;
            if (Mathf.Abs(across) < roadPad && Mathf.Abs(along) < span.length) return false;
            if (WorldV2Journey.Inside(p, span, -1.3f, -0.9f)) return false;
            if (Vector2.Distance(p, span.home) < 4.8f || Vector2.Distance(p, span.wood) < 3.6f) return false;
            if (Vector2.Distance(p, new Vector2(WorldV2Journey.NearWoodX, WorldV2Journey.NearWoodZ)) < 2.6f) return false;
            return true;
        }

        private static bool BankSpot(Vector2 p, WorldV2Journey.Span span)
        {
            if (p.x < OriginX + 2f || p.x > OriginX + ChunkSize - 2f || p.y < OriginZ + 2f || p.y > OriginZ + ChunkSize - 2f) return false;
            WorldV2Channel.Frame(p, span, out float along, out _, out float fromCenter);
            if (Mathf.Abs(fromCenter) < WorldV2Channel.ChannelShore + 0.05f) return false;
            if (Mathf.Abs(along) < WorldV2Channel.RoadInner) return false;
            if (Vector2.Distance(p, span.home) < 4.2f) return false;
            return true;
        }

        private static void Decal(Transform root, string name, Vector2 at, WorldV2Journey.Span span, Vector2 size, float yaw, Color tint)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "TEMPORARY " + name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(root, false);
            float y = WorldV2Channel.Height(at.x, at.y, span) + 0.03f;
            go.transform.position = new Vector3(at.x, y, at.y);
            go.transform.rotation = Quaternion.Euler(90f, yaw, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var mat = ShadowMaterial(WorldV2Art.Foundation);
            mat.color = tint;
            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.AddComponent<WorldV2Marker>();
        }

        private static void Place(Transform root, string resource, Vector3 at, float height, WorldV2Journey.Span span, Material[] shadows)
        {
            var tex = Resources.Load<Texture2D>(resource);
            if (tex == null) return;
            var go = SpriteQuad(root, tex, resource);
            float ground = WorldV2Channel.Height(at.x, at.z, span);
            float aspect = tex.width / (float)Mathf.Max(1, tex.height);
            go.transform.position = new Vector3(at.x, ground + height * 0.5f, at.z);
            go.transform.localScale = new Vector3(height * aspect, height, 1f);
            if (shadows == null || shadows.Length == 0) return;
            int kind = Mathf.Abs(Mathf.RoundToInt(at.x * 10f) + Mathf.RoundToInt(at.z * 7f)) % shadows.Length;
            var shade = GameObject.CreatePrimitive(PrimitiveType.Quad);
            shade.name = "WorldV2 contact";
            Object.Destroy(shade.GetComponent<Collider>());
            shade.transform.SetParent(root, false);
            float footprint = Mathf.Clamp(height * (0.28f + (kind * 0.06f)), 0.45f, 2.6f);
            float stretch = 0.48f + (Mathf.Abs(Mathf.RoundToInt(at.x)) % 5) * 0.08f;
            var sun = Quaternion.Euler(52f, -42f, 0f) * Vector3.forward;
            shade.transform.position = new Vector3(at.x + sun.x * 0.18f, ground + 0.035f, at.z + sun.z * 0.18f);
            shade.transform.rotation = Quaternion.Euler(90f, (Mathf.RoundToInt(at.x + at.z) % 7) * 8f, 0f);
            shade.transform.localScale = new Vector3(footprint * (0.75f + kind * 0.18f), footprint * stretch, 1f);
            var shadeRenderer = shade.GetComponent<Renderer>();
            shadeRenderer.sharedMaterial = shadows[kind];
            shadeRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var block = new MaterialPropertyBlock();
            block.SetColor("_Color", new Color(1f, 1f, 1f, 0.42f + (kind * 0.12f)));
            shadeRenderer.SetPropertyBlock(block);
            shade.AddComponent<WorldV2Marker>();
        }

        private static GameObject SpriteQuad(Transform root, Texture2D tex, string name)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "WorldV2 " + name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(root, false);
            go.transform.rotation = Quaternion.LookRotation(new Vector3(0f, -42f, 30f).normalized, Vector3.up);
            var shader = Shader.Find("ThronesOfMyth/TimberRoadCutout");
            var mat = new Material(shader != null ? shader : Shader.Find("Unlit/Transparent Cutout"));
            mat.mainTexture = tex;
            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            go.AddComponent<WorldV2Marker>();
            return go;
        }

        private static Mesh Colored(List<Vector3> verts, List<Vector2> uvs, List<Color> colors, List<int> tris, string name)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetColors(colors);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
