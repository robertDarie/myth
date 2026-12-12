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

        public static void Build(Transform root, WorldV2Journey.Span span, int resolution, out Texture2D ground, out int rendererCount)
        {
            float started = Time.realtimeSinceStartup;
            ground = WorldV2Paint.Ground(resolution, span, OriginX, OriginZ, ChunkSize);
            var dirt = WorldV2Paint.Dirt();
            var water = WorldV2Paint.Water();
            Debug.Log("WorldV2 textures " + resolution + " in " + ((Time.realtimeSinceStartup - started) * 1000f).ToString("0") + " ms");
            var groundShader = Shader.Find("ThronesOfMyth/WorldV2Ground");
            if (groundShader == null) throw new System.InvalidOperationException("WorldV2 ground shader was not included in the player.");
            var groundMat = new Material(groundShader);
            groundMat.mainTexture = ground;
            var roadMat = new Material(Shader.Find("ThronesOfMyth/WorldV2Road"));
            roadMat.mainTexture = dirt;
            var waterMat = new Material(Shader.Find("ThronesOfMyth/WorldV2Water"));
            waterMat.mainTexture = water;
            var stoneMat = new Material(groundShader);
            stoneMat.mainTexture = WorldV2Paint.Stone();
            stoneMat.color = Color.white;
            stoneMat.mainTextureScale = new Vector2(2.4f, 1.2f);
            var shadowShader = Shader.Find("Sprites/Default");
            var shadowMat = new Material(shadowShader != null ? shadowShader : Shader.Find("Unlit/Transparent"));
            shadowMat.mainTexture = WorldV2Paint.ShadowBlob();
            shadowMat.color = Color.white;
            MeshPiece(root, "Valley terrain", Terrain(span), groundMat, true);
            MeshPiece(root, "Valley road", Road(span), roadMat, true);
            MeshPiece(root, "Valley river", River(span), waterMat, false);
            Bridge(root, span, stoneMat);
            Cascade(root, span, shadowMat);
            Dress(root, span, shadowMat);
            var plain = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plain.name = "WorldV2 distant plain";
            plain.transform.SetParent(root, false);
            plain.transform.position = new Vector3(128f, -0.45f, 128f);
            plain.transform.localScale = new Vector3(256f, 0.2f, 256f);
            var plainMat = new Material(groundShader);
            plainMat.color = new Color(0.24f, 0.34f, 0.16f);
            var plainRenderer = plain.GetComponent<Renderer>();
            plainRenderer.sharedMaterial = plainMat;
            plainRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Object.Destroy(plain.GetComponent<Collider>());
            rendererCount = root.GetComponentsInChildren<Renderer>().Length;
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
            var tris = new int[n * n * 6];
            for (int z = 0; z <= n; z++)
            for (int x = 0; x <= n; x++)
            {
                float u = x / (float)n;
                float v = z / (float)n;
                float wx = OriginX + u * ChunkSize;
                float wz = OriginZ + v * ChunkSize;
                verts[z * (n + 1) + x] = new Vector3(wx, WorldV2Paint.Height(wx, wz, span), wz);
                uvs[z * (n + 1) + x] = new Vector2(u, v);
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
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh Road(WorldV2Journey.Span span)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var colors = new List<Color>();
            var tris = new List<int>();
            float start = -span.length * WorldV2Journey.DeckAlong + 0.35f;
            float end = span.length * (1f - WorldV2Journey.DeckAlong) - 0.45f;
            AddRoadSpan(span, verts, uvs, colors, tris, start, -WorldV2Journey.HalfLength - 0.05f);
            AddRoadSpan(span, verts, uvs, colors, tris, WorldV2Journey.HalfLength + 0.05f, end);
            return Colored(verts, uvs, colors, tris, "WorldV2 road");
        }

        private static void AddRoadSpan(WorldV2Journey.Span span, List<Vector3> verts, List<Vector2> uvs, List<Color> colors, List<int> tris, float from, float to)
        {
            const int steps = 28;
            int origin = verts.Count;
            Color shoulder = new Color(0.40f, 0.32f, 0.16f, 0.55f);
            Color ochre = new Color(0.52f, 0.34f, 0.16f, 1f);
            for (int i = 0; i <= steps; i++)
            {
                float t = Mathf.Lerp(from, to, i / (float)steps);
                float wobble = Mathf.Sin(t * 0.47f) * 0.16f;
                float half = 1.85f + 0.22f * Mathf.Sin(t * 0.83f + 0.7f);
                Vector2 mid = span.center + span.dir * t + span.perp * wobble;
                AddRoad(verts, uvs, colors, mid - span.perp * half, t, 0f, shoulder);
                AddRoad(verts, uvs, colors, mid - span.perp * half * 0.42f, t, 0.35f, ochre);
                AddRoad(verts, uvs, colors, mid + span.perp * half * 0.42f, t, 0.65f, ochre);
                AddRoad(verts, uvs, colors, mid + span.perp * half, t, 1f, shoulder);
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

        private static void AddRoad(List<Vector3> verts, List<Vector2> uvs, List<Color> colors, Vector2 p, float along, float v, Color color)
        {
            verts.Add(new Vector3(p.x, 0.06f, p.y));
            uvs.Add(new Vector2(along * 0.18f, v));
            colors.Add(color);
        }

        private static Mesh River(WorldV2Journey.Span span)
        {
            const int steps = 56;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var colors = new List<Color>();
            var tris = new List<int>();
            for (int i = 0; i <= steps; i++)
            {
                float s = Mathf.Lerp(-22f, 20f, i / (float)steps);
                float bow = Mathf.Sin(s * 0.18f) * 1.6f;
                Vector2 mid = span.center + span.perp * s + span.dir * bow;
                Vector2 tangent = (span.perp + span.dir * Mathf.Cos(s * 0.18f) * 0.29f).normalized;
                Vector2 side = new Vector2(-tangent.y, tangent.x);
                float half = 2.15f + 0.32f * Mathf.Sin(s * 0.37f + 0.4f);
                float y = WaterY(s);
                Color shore = new Color(0.42f, 0.78f, 0.70f, 0.8f);
                Color channel = new Color(0.10f, 0.48f, 0.58f, 0.94f);
                Color deep = new Color(0.04f, 0.28f, 0.42f, 0.98f);
                AddRiver(verts, uvs, colors, mid - side * half, i, 0f, y, shore);
                AddRiver(verts, uvs, colors, mid - side * half * 0.45f, i, 0.28f, y, channel);
                AddRiver(verts, uvs, colors, mid, i, 0.5f, y, deep);
                AddRiver(verts, uvs, colors, mid + side * half * 0.45f, i, 0.72f, y, channel);
                AddRiver(verts, uvs, colors, mid + side * half, i, 1f, y, shore);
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

        private static float WaterY(float across)
        {
            return 0.02f;
        }

        private static void AddRiver(List<Vector3> verts, List<Vector2> uvs, List<Color> colors, Vector2 p, int step, float v, float y, Color color)
        {
            verts.Add(new Vector3(p.x, y, p.y));
            uvs.Add(new Vector2(step * 0.08f, v));
            colors.Add(color);
        }

        private static void Bridge(Transform root, WorldV2Journey.Span span, Material stone)
        {
            // Temporary limestone boxes. The painted diagonal bridge plate does not match this east-west crossing.
            StoneBox(root, "Bridge deck", span.center, 0.11f, new Vector3(WorldV2Journey.HalfWidth * 2f, 0.10f, WorldV2Journey.HalfLength * 2f), span.dir, stone);
            Rail(root, span, 1f, 0.92f, stone, "Bridge near parapet");
            Rail(root, span, -1f, 0.52f, stone, "Bridge far parapet");
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector2 mid = span.center + span.dir * (sign * (WorldV2Journey.HalfLength + 0.48f));
                StoneBox(root, "Bridge abutment", mid, 0.1f, new Vector3(WorldV2Journey.HalfWidth * 2f + 0.35f, 0.16f, 0.85f), span.dir, stone);
            }
        }

        private static void Rail(Transform root, WorldV2Journey.Span span, float side, float height, Material stone, string name)
        {
            Vector2 mid = span.center + span.perp * (side * (WorldV2Journey.HalfWidth - 0.16f));
            StoneBox(root, name, mid, 0.16f + height * 0.5f, new Vector3(0.34f, height, WorldV2Journey.HalfLength * 2f - 0.05f), span.dir, stone);
            for (int i = 0; i < 5; i++)
            {
                float along = Mathf.Lerp(-WorldV2Journey.HalfLength + 0.35f, WorldV2Journey.HalfLength - 0.35f, i / 4f);
                Vector2 post = span.center + span.dir * along + span.perp * (side * (WorldV2Journey.HalfWidth - 0.16f));
                StoneBox(root, name + " post", post, 0.16f + (height + 0.22f) * 0.5f, new Vector3(0.42f, height + 0.22f, 0.42f), span.dir, stone);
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
            box.AddComponent<WorldV2Marker>();
        }

        private static void Cascade(Transform root, WorldV2Journey.Span span, Material shadow)
        {
            var tex = Resources.Load<Texture2D>("Art/TimberRoad/Cascade/TwinCascade");
            if (tex == null) return;
            Vector2 at = span.center + span.perp * -4.4f + span.dir * (Mathf.Sin(-4.4f * 0.18f) * 1.6f);
            PlaceSprite(root, tex, new Vector3(at.x, 0.35f, at.y), 2.6f, "Waterfall sheet", shadow);
        }

        private static void Dress(Transform root, WorldV2Journey.Span span, Material shadow)
        {
            Place(root, "Art/TimberRoad/Sprites/GreekCitadel", new Vector3(span.home.x, 0f, span.home.y), 5.4f, shadow);
            Place(root, "Art/TimberRoad/Sprites/TimberMill", new Vector3(span.wood.x, 0f, span.wood.y), 3.2f, shadow);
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
            var placed = new List<Vector2>();
            int attempts = 0;
            while (placed.Count < 78 && attempts < 500)
            {
                attempts++;
                float x = OriginX + 4f + (float)rng.NextDouble() * (ChunkSize - 8f);
                float z = OriginZ + 4f + (float)rng.NextDouble() * (ChunkSize - 8f);
                var p = new Vector2(x, z);
                if (Mathf.Abs(WorldV2Journey.Across(p, span)) < 3.05f && Mathf.Abs(WorldV2Journey.Along(p, span)) < span.length) continue;
                WorldV2Paint.RiverFrame(p, span, out _, out _, out float riverDist);
                if (Mathf.Abs(riverDist) < 2.3f) continue;
                if (WorldV2Journey.Inside(p, span, -0.8f, -0.5f)) continue;
                if (Vector2.Distance(p, span.home) < 4.4f || Vector2.Distance(p, span.wood) < 3.4f) continue;
                if (Vector2.Distance(p, new Vector2(WorldV2Journey.NearWoodX, WorldV2Journey.NearWoodZ)) < 2.4f) continue;
                bool crowded = false;
                foreach (var other in placed)
                    if (Vector2.Distance(other, p) < 2.15f) { crowded = true; break; }
                if (crowded) continue;
                int roll = rng.Next(16);
                string path = roll < 2 ? props[0] : roll < 4 ? props[1] : roll < 6 ? props[2] : roll < 9 ? props[3] : roll < 12 ? props[4] : props[5 + rng.Next(3)];
                float h = path.Contains("Cypress") ? 2.8f + (float)rng.NextDouble() * 0.9f : path.Contains("Forest") ? 3.6f + (float)rng.NextDouble() * 0.8f : 1.15f + (float)rng.NextDouble() * 0.7f;
                if (path.Contains("Olive")) h = 2.3f + (float)rng.NextDouble() * 0.7f;
                Place(root, path, new Vector3(x, 0f, z), h, shadow);
                placed.Add(p);
            }
            for (int i = 0; i < 18; i++)
            {
                float s = Mathf.Lerp(-18f, 16f, i / 17f);
                if (Mathf.Abs(s) < 2.4f) continue;
                float side = i % 2 == 0 ? 1f : -1f;
                float bow = Mathf.Sin(s * 0.18f) * 1.6f;
                Vector2 mid = span.center + span.perp * s + span.dir * bow;
                Vector2 tangent = (span.perp + span.dir * Mathf.Cos(s * 0.18f) * 0.29f).normalized;
                Vector2 bankSide = new Vector2(-tangent.y, tangent.x);
                Vector2 at = mid + bankSide * side * (2.55f + (i % 3) * 0.28f);
                if (Vector2.Distance(at, span.home) < 4f) continue;
                string path = i % 3 == 0 ? props[5] : i % 3 == 1 ? props[6] : props[7];
                Place(root, path, new Vector3(at.x, 0f, at.y), 1.15f + (i % 4) * 0.18f, shadow);
            }
            Place(root, "Art/TimberRoad/Haul/BoundLogs", new Vector3(WorldV2Journey.NearWoodX, 0f, WorldV2Journey.NearWoodZ), 1.4f, shadow);
        }

        private static void Place(Transform root, string resource, Vector3 at, float height, Material shadow)
        {
            var tex = Resources.Load<Texture2D>(resource);
            if (tex == null) return;
            PlaceSprite(root, tex, at, height, resource, shadow);
        }

        private static void PlaceSprite(Transform root, Texture2D tex, Vector3 at, float height, string name, Material shadow)
        {
            float aspect = tex.width / (float)Mathf.Max(1, tex.height);
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "WorldV2 " + name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(root, false);
            go.transform.position = at + Vector3.up * (height * 0.5f);
            go.transform.localScale = new Vector3(height * aspect, height, 1f);
            go.transform.rotation = Quaternion.LookRotation(new Vector3(0f, -42f, 30f).normalized, Vector3.up);
            var shader = Shader.Find("ThronesOfMyth/TimberRoadCutout");
            var mat = new Material(shader != null ? shader : Shader.Find("Unlit/Transparent Cutout"));
            mat.mainTexture = tex;
            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            go.AddComponent<WorldV2Marker>();
            if (shadow == null) return;
            var shade = GameObject.CreatePrimitive(PrimitiveType.Quad);
            shade.name = "WorldV2 contact";
            Object.Destroy(shade.GetComponent<Collider>());
            shade.transform.SetParent(root, false);
            float footprint = Mathf.Clamp(height * 0.38f, 0.55f, 2.4f);
            shade.transform.position = new Vector3(at.x, 0.07f, at.z);
            shade.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            shade.transform.localScale = new Vector3(footprint, footprint * 0.62f, 1f);
            var shadeRenderer = shade.GetComponent<Renderer>();
            shadeRenderer.sharedMaterial = shadow;
            shadeRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            shade.AddComponent<WorldV2Marker>();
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
