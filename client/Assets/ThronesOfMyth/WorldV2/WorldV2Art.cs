using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Loads project-owned World V2 paintings from Resources/Art/WorldV2 when they exist.
    /// Missing files stay temporary procedural tiles. A temporary tile is never final art.
    /// </summary>
    public static class WorldV2Art
    {
        public const string ResourceRoot = "Art/WorldV2/";
        public static int CacheHits;
        public static int CacheMisses;
        public static float LastBytes;
        public static string LastMode = "unbuilt";
        public static readonly List<string> Authored = new List<string>();
        public static readonly List<string> Temporary = new List<string>();

        public static Texture2D MeadowSun;
        public static Texture2D MeadowShade;
        public static Texture2D MeadowFlowers;
        public static Texture2D DryGrass;
        public static Texture2D RockyGround;
        public static Texture2D OchreRoad;
        public static Texture2D RoadShoulder;
        public static Texture2D Riverbed;
        public static Texture2D ShallowWater;
        public static Texture2D DeepWater;
        public static Texture2D RiverFoam;
        public static Texture2D Riverbank;
        public static Texture2D Foundation;
        public static Texture2D ShadowWide;
        public static Texture2D ShadowOffset;
        public static Texture2D ShadowIrregular;

        public static void LoadTiles()
        {
            Authored.Clear();
            Temporary.Clear();
            CacheHits = 0;
            CacheMisses = 0;
            float started = Time.realtimeSinceStartup;
            MeadowSun = Slot("WorldV2_MeadowSun", () => Tile(new Color(0.42f, 0.52f, 0.20f), new Color(0.55f, 0.60f, 0.24f), 0.04f));
            MeadowShade = Slot("WorldV2_MeadowShade", () => Tile(new Color(0.16f, 0.28f, 0.10f), new Color(0.28f, 0.40f, 0.14f), 0.05f));
            MeadowFlowers = Slot("WorldV2_MeadowFlowers", FlowerTile);
            DryGrass = Slot("WorldV2_DryGrass", () => Tile(new Color(0.46f, 0.42f, 0.22f), new Color(0.58f, 0.50f, 0.26f), 0.03f));
            RockyGround = Slot("WorldV2_RockyGround", () => Tile(new Color(0.42f, 0.40f, 0.34f), new Color(0.58f, 0.54f, 0.46f), 0.02f));
            OchreRoad = Slot("WorldV2_OchreRoad", () => Tile(new Color(0.46f, 0.30f, 0.14f), new Color(0.58f, 0.38f, 0.18f), 0.02f));
            RoadShoulder = Slot("WorldV2_RoadShoulder", () => Tile(new Color(0.36f, 0.32f, 0.16f), new Color(0.48f, 0.40f, 0.20f), 0.035f));
            Riverbed = Slot("WorldV2_Riverbed", () => Tile(new Color(0.34f, 0.30f, 0.24f), new Color(0.50f, 0.44f, 0.34f), 0.025f));
            ShallowWater = Slot("WorldV2_ShallowWater", () => Tile(new Color(0.55f, 0.82f, 0.74f), new Color(0.72f, 0.90f, 0.84f), 0.02f));
            DeepWater = Slot("WorldV2_DeepWater", () => Tile(new Color(0.06f, 0.28f, 0.38f), new Color(0.12f, 0.40f, 0.50f), 0.02f));
            RiverFoam = Slot("WorldV2_RiverFoam", FoamTile);
            Riverbank = Slot("WorldV2_Riverbank", () => Tile(new Color(0.50f, 0.44f, 0.32f), new Color(0.64f, 0.56f, 0.42f), 0.03f));
            Foundation = Slot("WorldV2_FoundationMask", RaggedMask);
            ShadowWide = Slot("WorldV2_ShadowWide", () => Shadow(1.15f, 0.55f, 0f, 0f));
            ShadowOffset = Slot("WorldV2_ShadowOffset", () => Shadow(0.9f, 0.7f, 0.18f, -0.08f));
            ShadowIrregular = Slot("WorldV2_ShadowIrregular", () => Shadow(0.8f, 0.62f, -0.1f, 0.12f));
            LastBytes = 0f;
            foreach (var tex in new[] { MeadowSun, MeadowShade, MeadowFlowers, DryGrass, RockyGround, OchreRoad, RoadShoulder, Riverbed, ShallowWater, DeepWater, RiverFoam, Riverbank, Foundation, ShadowWide, ShadowOffset, ShadowIrregular })
                if (tex != null) LastBytes += tex.width * tex.height * 4f;
            LastMode = "splat tiles, authored " + Authored.Count + ", temporary " + Temporary.Count + ", cache hits " + CacheHits + ", cache misses " + CacheMisses;
            Debug.Log("WorldV2 " + LastMode + " in " + ((Time.realtimeSinceStartup - started) * 1000f).ToString("0") + " ms. Temporary tiles are not final art.");
        }

        public static Texture2D TryAuthored(string file)
        {
            var tex = Resources.Load<Texture2D>(ResourceRoot + file);
            return tex;
        }

        public static Texture2D ShadowFor(int x, int z)
        {
            int roll = Mathf.Abs(x * 13 + z * 7) % 3;
            return roll == 0 ? ShadowWide : roll == 1 ? ShadowOffset : ShadowIrregular;
        }

        private static Texture2D Slot(string file, Func<Texture2D> temporary)
        {
            var authored = Resources.Load<Texture2D>(ResourceRoot + file);
            if (authored != null)
            {
                authored.name = file + " authored";
                Authored.Add(file);
                return authored;
            }
            string dir = Path.Combine(Application.persistentDataPath, "WorldV2", "seed-" + WorldV2Paint.Seed);
            string path = Path.Combine(dir, file + ".png");
            if (File.Exists(path))
            {
                var cached = new Texture2D(2, 2, TextureFormat.RGBA32, true, false);
                if (cached.LoadImage(File.ReadAllBytes(path)))
                {
                    cached.name = "TEMPORARY " + file;
                    cached.wrapMode = TextureWrapMode.Repeat;
                    cached.filterMode = FilterMode.Bilinear;
                    cached.anisoLevel = 8;
                    cached.Apply(true, false);
                    Temporary.Add(file);
                    CacheHits++;
                    return cached;
                }
            }
            var made = temporary();
            made.name = "TEMPORARY " + file;
            made.wrapMode = TextureWrapMode.Repeat;
            made.filterMode = FilterMode.Bilinear;
            made.anisoLevel = 8;
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(path, made.EncodeToPNG());
            Temporary.Add(file);
            CacheMisses++;
            return made;
        }

        private static Texture2D Tile(Color dark, Color light, float grain)
        {
            const int size = 512;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = TiledNoise(x, y, size, 0.018f);
                float fine = TiledNoise(x, y, size, 0.07f);
                Color c = Color.Lerp(dark, light, n);
                c += new Color(fine - 0.5f, fine - 0.5f, fine - 0.5f) * grain;
                pixels[y * size + x] = c;
            }
            tex.SetPixels32(pixels);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D FlowerTile()
        {
            var tex = Tile(new Color(0.30f, 0.44f, 0.16f), new Color(0.44f, 0.54f, 0.20f), 0.04f);
            var pixels = tex.GetPixels32();
            const int size = 512;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int cell = Hash(x / 28, y / 28, size);
                if ((cell & 255) < 210) continue;
                int lx = x % 28 - 14;
                int ly = y % 28 - 14;
                if (lx * lx + ly * ly > 18) continue;
                int hue = cell & 3;
                Color petal = hue == 0 ? new Color(0.62f, 0.42f, 0.62f) : hue == 1 ? new Color(0.78f, 0.68f, 0.30f) : new Color(0.82f, 0.78f, 0.70f);
                pixels[y * size + x] = Color.Lerp(pixels[y * size + x], petal, 0.75f);
            }
            tex.SetPixels32(pixels);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D FoamTile()
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = TiledNoise(x, y, size, 0.04f);
                float streak = Mathf.Abs(Mathf.Sin(y * 0.11f + n * 4f));
                float alpha = streak < 0.18f ? 0.85f : n > 0.82f ? 0.55f : 0.05f;
                pixels[y * size + x] = new Color(0.92f, 0.96f, 0.94f, alpha);
            }
            tex.SetPixels32(pixels);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D RaggedMask()
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float n = TiledNoise(x, y, size, 0.03f);
                float edge = 0.72f + (n - 0.5f) * 0.45f;
                float d = Mathf.Sqrt(dx * dx * 1.15f + dy * dy * 0.8f);
                float alpha = Mathf.Clamp01((edge - d) * 3.2f);
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha * alpha);
            }
            tex.SetPixels32(pixels);
            tex.Apply(true, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        private static Texture2D Shadow(float scaleX, float scaleY, float ox, float oy)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, false);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f - ox;
                float dy = (y + 0.5f) / size * 2f - 1f - oy;
                float d = Mathf.Sqrt(dx * dx / (scaleX * scaleX) + dy * dy / (scaleY * scaleY));
                float a = Mathf.Clamp01(1f - d);
                a = a * a * 0.55f;
                pixels[y * size + x] = new Color(0f, 0f, 0f, a);
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        private static float TiledNoise(int x, int y, int period, float freq)
        {
            float fx = x * freq;
            float fy = y * freq;
            int x0 = Mathf.FloorToInt(fx);
            int y0 = Mathf.FloorToInt(fy);
            float tx = fx - x0;
            float ty = fy - y0;
            tx = tx * tx * (3f - 2f * tx);
            ty = ty * ty * (3f - 2f * ty);
            float a = Hash(x0, y0, period);
            float b = Hash(x0 + 1, y0, period);
            float c = Hash(x0, y0 + 1, period);
            float d = Hash(x0 + 1, y0 + 1, period);
            return Mathf.Lerp(Mathf.Lerp(a / 255f, b / 255f, tx), Mathf.Lerp(c / 255f, d / 255f, ty), ty);
        }

        private static int Hash(int x, int y, int period)
        {
            int px = period < 1 ? 1 : period;
            x = ((x % px) + px) % px;
            y = ((y % px) + px) % px;
            uint n = (uint)(x * 374761393 + y * 668265263 + WorldV2Paint.Seed);
            n = (n ^ (n >> 13)) * 1274126177u;
            return (int)(n & 255);
        }
    }
}
