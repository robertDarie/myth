using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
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
        public const string CacheRevision = "20261212-1b";
        public static int CacheHits;
        public static int CacheMisses;
        public static float LastBytes;
        public static string LastMode = "unbuilt";
        public static readonly List<string> Authored = new List<string>();
        public static readonly List<string> Temporary = new List<string>();
        public static readonly List<LiveSlot> Live = new List<LiveSlot>();

        public sealed class LiveSlot
        {
            public string File;
            public string Source;
            public int Width;
            public int Height;
            public int Mipmaps;
            public int Aniso;
            public string Wrap;
            public string Filter;
            public bool Srgb;
            public string Shader;
            public string Property;
        }

        public sealed class SlotSpec
        {
            public string File;
            public string Shader;
            public string Property;
            public bool Repeat;
            public bool UsesAlpha;
            public int MinSize;
            public string Alias;
        }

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
            Live.Clear();
            CacheHits = 0;
            CacheMisses = 0;
            float started = Time.realtimeSinceStartup;
            MeadowSun = Slot("WorldV2_MeadowSun", () => Tile(new Color(0.42f, 0.52f, 0.20f), new Color(0.55f, 0.60f, 0.24f), 0.04f));
            MeadowShade = Slot("WorldV2_MeadowShade", () => Tile(new Color(0.16f, 0.28f, 0.10f), new Color(0.28f, 0.40f, 0.14f), 0.05f));
            MeadowFlowers = Slot("WorldV2_MeadowFlowers", FlowerTile);
            DryGrass = Slot("WorldV2_DryGrass", () => Tile(new Color(0.46f, 0.42f, 0.22f), new Color(0.58f, 0.50f, 0.26f), 0.03f));
            RockyGround = Slot("WorldV2_RockyGround", () => Tile(new Color(0.42f, 0.40f, 0.34f), new Color(0.58f, 0.54f, 0.46f), 0.02f));
            OchreRoad = Slot("WorldV2_OchreRoad", () => Tile(new Color(0.62f, 0.38f, 0.14f), new Color(0.78f, 0.50f, 0.18f), 0.02f));
            RoadShoulder = Slot("WorldV2_RoadShoulder", ShoulderTile);
            Riverbed = Slot("WorldV2_Riverbed", () => Tile(new Color(0.34f, 0.30f, 0.24f), new Color(0.50f, 0.44f, 0.34f), 0.025f));
            ShallowWater = Slot("WorldV2_ShallowWater", () => Tile(new Color(0.55f, 0.82f, 0.74f), new Color(0.72f, 0.90f, 0.84f), 0.02f));
            DeepWater = Slot("WorldV2_DeepWater", () => Tile(new Color(0.06f, 0.28f, 0.38f), new Color(0.12f, 0.40f, 0.50f), 0.02f));
            RiverFoam = Slot("WorldV2_RiverFoam", FoamTile);
            Riverbank = Slot("WorldV2_Riverbank", () => Tile(new Color(0.50f, 0.44f, 0.32f), new Color(0.64f, 0.56f, 0.42f), 0.03f));
            Foundation = Slot("WorldV2_FoundationMask", RaggedMask, false);
            ShadowWide = Slot("WorldV2_ContactWide", () => Shadow(1.15f, 0.55f, 0f, 0f), false, "WorldV2_ShadowWide");
            ShadowOffset = Slot("WorldV2_ContactOffset", () => Shadow(0.9f, 0.7f, 0.18f, -0.08f), false, "WorldV2_ShadowOffset");
            ShadowIrregular = Slot("WorldV2_ContactIrregular", () => Shadow(0.8f, 0.62f, -0.1f, 0.12f), false, "WorldV2_ShadowIrregular");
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

        private static Texture2D Slot(string file, Func<Texture2D> temporary, bool repeat = true, string alias = null)
        {
            var authored = Resources.Load<Texture2D>(ResourceRoot + file);
            if (authored == null && !string.IsNullOrEmpty(alias)) authored = Resources.Load<Texture2D>(ResourceRoot + alias);
            if (authored != null)
            {
                authored.name = file + " authored";
                Authored.Add(file);
                Remember(file, authored, "authored");
                return authored;
            }
            string dir = Path.Combine(Application.persistentDataPath, "WorldV2", "seed-" + CacheRevision);
            string path = Path.Combine(dir, file + ".png");
            if (File.Exists(path))
            {
                var cached = new Texture2D(2, 2, TextureFormat.RGBA32, true, false);
                if (cached.LoadImage(File.ReadAllBytes(path)))
                {
                    Configure(cached, repeat);
                    cached.name = "TEMPORARY " + file;
                    Temporary.Add(file);
                    CacheHits++;
                    Remember(file, cached, "temporary-cache");
                    return cached;
                }
            }
            var made = temporary();
            Configure(made, repeat);
            made.name = "TEMPORARY " + file;
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(path, made.EncodeToPNG());
            Temporary.Add(file);
            CacheMisses++;
            Remember(file, made, "temporary-generated");
            return made;
        }

        public static void Configure(Texture2D tex, bool repeat)
        {
            tex.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 8;
            tex.Apply(true, false);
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

        private static Texture2D ShoulderTile()
        {
            const int size = 512;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false);
            var pixels = new Color32[size * size];
            var dark = new Color(0.40f, 0.30f, 0.14f);
            var light = new Color(0.62f, 0.44f, 0.18f);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = TiledNoise(x, y, size, 0.02f);
                float fine = TiledNoise(x, y, size, 0.08f);
                Color c = Color.Lerp(dark, light, n);
                c += new Color(fine - 0.5f, fine - 0.4f, fine - 0.5f) * 0.04f;
                float across = Mathf.Abs((y + 0.5f) / size * 2f - 1f);
                float edge = Mathf.InverseLerp(0.38f, 0.98f, across);
                float wobble = TiledNoise(x, y / 3, size, 0.012f);
                float alpha = Mathf.Clamp01(1f - edge * Mathf.Lerp(0.05f, 1f, wobble));
                pixels[y * size + x] = new Color(c.r, c.g, c.b, alpha);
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

        private static void Remember(string file, Texture2D tex, string source)
        {
            SlotSpec spec = null;
            foreach (var item in Catalog())
                if (item.File == file) spec = item;
            Live.Add(new LiveSlot
            {
                File = file,
                Source = source,
                Width = tex.width,
                Height = tex.height,
                Mipmaps = tex.mipmapCount,
                Aniso = tex.anisoLevel,
                Wrap = tex.wrapMode.ToString(),
                Filter = tex.filterMode.ToString(),
                Srgb = tex.isDataSRGB,
                Shader = spec != null ? spec.Shader : "",
                Property = spec != null ? spec.Property : ""
            });
        }

        public static SlotSpec[] Catalog()
        {
            return new[]
            {
                Spec("WorldV2_MeadowSun", "ThronesOfMyth/WorldV2Ground", "_Sun", true, false, 512),
                Spec("WorldV2_MeadowShade", "ThronesOfMyth/WorldV2Ground", "_Shade", true, false, 512),
                Spec("WorldV2_MeadowFlowers", "ThronesOfMyth/WorldV2Ground", "_Flower", true, false, 512),
                Spec("WorldV2_DryGrass", "ThronesOfMyth/WorldV2Ground", "_Dry", true, false, 512),
                Spec("WorldV2_RockyGround", "ThronesOfMyth/WorldV2Ground", "_Rock", true, false, 512),
                Spec("WorldV2_Riverbed", "ThronesOfMyth/WorldV2Ground", "_Bed", true, false, 512),
                Spec("WorldV2_Riverbank", "ThronesOfMyth/WorldV2Ground", "_Bank", true, false, 512),
                Spec("WorldV2_MeadowChart", "ThronesOfMyth/WorldV2Ground", "_MainTex", false, false, 2048),
                Spec("WorldV2_OchreRoad", "ThronesOfMyth/WorldV2Road", "_MainTex", true, false, 512),
                Spec("WorldV2_RoadShoulder", "ThronesOfMyth/WorldV2Road", "_Shoulder", true, true, 512),
                Spec("WorldV2_ShallowWater", "ThronesOfMyth/WorldV2Water", "_Shallow", true, false, 512),
                Spec("WorldV2_DeepWater", "ThronesOfMyth/WorldV2Water", "_Deep", true, false, 512),
                Spec("WorldV2_RiverFoam", "ThronesOfMyth/WorldV2Water", "_Foam", true, true, 256),
                Spec("WorldV2_FoundationMask", "Sprites/Default", "_MainTex", false, true, 256),
                Spec("WorldV2_ContactWide", "Sprites/Default", "_MainTex", false, true, 128, "WorldV2_ShadowWide"),
                Spec("WorldV2_ContactOffset", "Sprites/Default", "_MainTex", false, true, 128, "WorldV2_ShadowOffset"),
                Spec("WorldV2_ContactIrregular", "Sprites/Default", "_MainTex", false, true, 128, "WorldV2_ShadowIrregular"),
                Spec("WorldV2_CitadelYard", "Sprites/Default", "_MainTex", false, true, 512),
                Spec("WorldV2_MillYard", "Sprites/Default", "_MainTex", false, true, 512),
                Spec("WorldV2_GateGround", "Sprites/Default", "_MainTex", false, true, 512),
                Spec("WorldV2_StoneBridge_EW_Deck", "ThronesOfMyth/TimberRoadCutout", "_MainTex", false, true, 1026),
                Spec("WorldV2_StoneBridge_EW_NearRail", "ThronesOfMyth/TimberRoadCutout", "_MainTex", false, true, 1026),
                Spec("WorldV2_StoneBridge_EW_FarRail", "ThronesOfMyth/TimberRoadCutout", "_MainTex", false, true, 1026),
                Spec("WorldV2_StoneBridge_EW_Arch", "ThronesOfMyth/TimberRoadCutout", "_MainTex", false, true, 1026),
                Spec("WorldV2_Understory_A", "ThronesOfMyth/TimberRoadCutout", "_MainTex", false, true, 512),
                Spec("WorldV2_Understory_B", "ThronesOfMyth/TimberRoadCutout", "_MainTex", false, true, 512),
                Spec("WorldV2_Understory_C", "ThronesOfMyth/TimberRoadCutout", "_MainTex", false, true, 512)
            };
        }

        private static SlotSpec Spec(string file, string shader, string property, bool repeat, bool alpha, int min, string alias = null)
        {
            return new SlotSpec { File = file, Shader = shader, Property = property, Repeat = repeat, UsesAlpha = alpha, MinSize = min, Alias = alias };
        }

        public static byte[] DiagnosticPng(SlotSpec spec, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, false);
            var pixels = new Color32[size * size];
            int index = 0;
            foreach (var item in Catalog())
            {
                if (item.File == spec.File) break;
                index++;
            }
            byte blue = (byte)Mathf.Clamp(index * 8, 0, 255);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size;
                float v = (y + 0.5f) / size;
                float alpha = 1f;
                if (spec.UsesAlpha)
                {
                    float edge = Mathf.Max(Mathf.Abs(u - 0.5f), Mathf.Abs(v - 0.5f)) * 2f;
                    alpha = Mathf.Clamp01(1f - Mathf.InverseLerp(0.45f, 0.95f, edge));
                }
                pixels[y * size + x] = new Color(u, v, blue / 255f, alpha);
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            byte[] png = tex.EncodeToPNG();
            if (Application.isPlaying) UnityEngine.Object.Destroy(tex);
            else UnityEngine.Object.DestroyImmediate(tex);
            return png;
        }

        public static void WriteRuntimeMatrix(string path, WorldV2Journey.Span span)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var text = new StringBuilder();
            text.AppendLine("{");
            text.AppendLine("  \"note\": \"Diagnostic PNGs are loaded in memory and not assigned to the valley. Temporary tiles are not final art.\",");
            text.AppendLine("  \"cacheRevision\": \"" + CacheRevision + "\",");
            text.AppendLine("  \"roadUpwardPercent\": " + WorldV2World.RoadUpwardPercent.ToString("0.###", CultureInfo.InvariantCulture) + ",");
            text.AppendLine("  \"slots\": [");
            for (int i = 0; i < Live.Count; i++)
            {
                var slot = Live[i];
                bool property = PropertyExists(slot.Shader, slot.Property);
                text.AppendLine("    {");
                text.AppendLine("      \"file\": \"" + slot.File + "\",");
                text.AppendLine("      \"shader\": \"" + slot.Shader + "\",");
                text.AppendLine("      \"property\": \"" + slot.Property + "\",");
                text.AppendLine("      \"propertyFound\": " + (property ? "true" : "false") + ",");
                text.AppendLine("      \"source\": \"" + slot.Source + "\",");
                text.AppendLine("      \"width\": " + slot.Width + ",");
                text.AppendLine("      \"height\": " + slot.Height + ",");
                text.AppendLine("      \"mipmaps\": " + slot.Mipmaps + ",");
                text.AppendLine("      \"aniso\": " + slot.Aniso + ",");
                text.AppendLine("      \"wrap\": \"" + slot.Wrap + "\",");
                text.AppendLine("      \"filter\": \"" + slot.Filter + "\",");
                text.AppendLine("      \"srgb\": " + (slot.Srgb ? "true" : "false") + ",");
                text.AppendLine("      \"assignedInValley\": true");
                text.Append("    }");
                text.AppendLine(i == Live.Count - 1 ? "" : ",");
            }
            text.AppendLine("  ],");
            text.AppendLine("  \"awaitingFile\": [");
            var waiting = new List<SlotSpec>();
            foreach (var spec in Catalog())
            {
                bool live = false;
                foreach (var slot in Live)
                    if (slot.File == spec.File) live = true;
                if (!live) waiting.Add(spec);
            }
            for (int i = 0; i < waiting.Count; i++)
            {
                var spec = waiting[i];
                var present = TryAuthored(spec.File);
                text.AppendLine("    {");
                text.AppendLine("      \"file\": \"" + spec.File + "\",");
                text.AppendLine("      \"shader\": \"" + spec.Shader + "\",");
                text.AppendLine("      \"property\": \"" + spec.Property + "\",");
                text.AppendLine("      \"propertyFound\": " + (PropertyExists(spec.Shader, spec.Property) ? "true" : "false") + ",");
                text.AppendLine("      \"present\": " + (present != null ? "true" : "false") + ",");
                text.AppendLine("      \"loader\": \"Resources/Art/WorldV2/" + spec.File + ".png replaces this slot with no code change\"");
                text.Append("    }");
                text.AppendLine(i == waiting.Count - 1 ? "" : ",");
            }
            text.AppendLine("  ],");
            text.AppendLine("  \"diagnosticRoundtrip\": [");
            var specs = Catalog();
            for (int i = 0; i < specs.Length; i++)
            {
                var spec = specs[i];
                byte[] png = DiagnosticPng(spec, 32);
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, true, false);
                bool loaded = tex.LoadImage(png);
                Configure(tex, spec.Repeat);
                Color corner = tex.GetPixel(tex.width - 1, tex.height - 1);
                bool sentinel = loaded && corner.r > 0.9f && corner.g > 0.9f;
                bool edgeFade = true;
                if (spec.UsesAlpha)
                {
                    Color mid = tex.GetPixel(tex.width / 2, tex.height / 2);
                    Color rim = tex.GetPixel(0, tex.height / 2);
                    edgeFade = mid.a > 0.85f && rim.a < 0.25f;
                }
                text.AppendLine("    {");
                text.AppendLine("      \"file\": \"" + spec.File + "\",");
                text.AppendLine("      \"loaded\": " + (loaded ? "true" : "false") + ",");
                text.AppendLine("      \"width\": " + tex.width + ",");
                text.AppendLine("      \"height\": " + tex.height + ",");
                text.AppendLine("      \"mipmaps\": " + tex.mipmapCount + ",");
                text.AppendLine("      \"wrap\": \"" + tex.wrapMode + "\",");
                text.AppendLine("      \"aniso\": " + tex.anisoLevel + ",");
                text.AppendLine("      \"srgb\": " + (tex.isDataSRGB ? "true" : "false") + ",");
                text.AppendLine("      \"uvCorner\": " + (sentinel ? "true" : "false") + ",");
                text.AppendLine("      \"alphaEdge\": " + (edgeFade ? "true" : "false") + ",");
                text.AppendLine("      \"assignedToValley\": false");
                text.Append("    }");
                text.AppendLine(i == specs.Length - 1 ? "" : ",");
                UnityEngine.Object.Destroy(tex);
            }
            text.AppendLine("  ],");
            text.AppendLine("  \"vertexWeights\": [");
            AppendWeight(text, "meadow", span, 0f, 12f, false);
            AppendWeight(text, "road approach", span, 8f, 0.2f, false);
            AppendWeight(text, "channel", span, 0f, 0f, true);
            text.AppendLine("  ]");
            text.AppendLine("}");
            File.WriteAllText(path, text.ToString());
        }

        private static void AppendWeight(StringBuilder text, string name, WorldV2Journey.Span span, float along, float across, bool last)
        {
            Vector2 p = span.center + span.dir * along + span.perp * across;
            Color mask = WorldV2World.SampleMask(p.x, p.y, span);
            text.AppendLine("    {");
            text.AppendLine("      \"name\": \"" + name + "\",");
            text.AppendLine("      \"bed\": " + mask.r.ToString("0.###", CultureInfo.InvariantCulture) + ",");
            text.AppendLine("      \"rock\": " + mask.g.ToString("0.###", CultureInfo.InvariantCulture) + ",");
            text.AppendLine("      \"flower\": " + mask.b.ToString("0.###", CultureInfo.InvariantCulture) + ",");
            text.AppendLine("      \"sun\": " + mask.a.ToString("0.###", CultureInfo.InvariantCulture));
            text.Append("    }");
            text.AppendLine(last ? "" : ",");
        }

        private static bool PropertyExists(string shaderName, string property)
        {
            if (string.IsNullOrEmpty(shaderName) || string.IsNullOrEmpty(property)) return false;
            var shader = Shader.Find(shaderName);
            if (shader == null) return false;
            var mat = new Material(shader);
            bool found = mat.HasProperty(property);
            UnityEngine.Object.Destroy(mat);
            return found;
        }
    }
}
