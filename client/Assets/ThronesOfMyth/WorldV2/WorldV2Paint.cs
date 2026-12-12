using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Temporary prototype paints. Not final artwork. Seeded so a clean player reproduces the same pixels.
    /// No detail-multiply. Colors stay darker than the rejected yellow-green atlas tint.
    /// </summary>
    public static class WorldV2Paint
    {
        public const int Seed = 20261212;

        public static Texture2D Ground(int size, WorldV2Journey.Span span, float originX, float originZ, float worldSize)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true, false)
            {
                name = "WorldV2 temporary meadow " + size,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 8
            };
            var pixels = new Color32[size * size];
            float denom = size - 1f;
            for (int y = 0; y < size; y++)
            {
                float v = y / denom;
                for (int x = 0; x < size; x++)
                {
                    float u = x / denom;
                    float wx = originX + u * worldSize;
                    float wz = originZ + v * worldSize;
                    pixels[y * size + x] = Meadow(wx, wz, span);
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(true, false);
            return tex;
        }

        public static Texture2D Dirt()
        {
            const int size = 1024;
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true, false)
            {
                name = "WorldV2 temporary dirt",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 8
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = Fbm(x * 0.02f, y * 0.035f, 4);
                float grit = Hash(x / 3, y / 3);
                float pebble = grit > 0.92f ? 0.18f : 0f;
                float rut = Mathf.Abs(Mathf.Sin(y * 0.08f + n * 2f)) < 0.08f ? -0.06f : 0f;
                Color c = new Color(0.50f, 0.34f, 0.16f) * (0.82f + n * 0.28f);
                c.r += pebble + rut;
                c.g += pebble * 0.7f;
                c.b += pebble * 0.4f;
                pixels[y * size + x] = (Color32)c;
            }
            tex.SetPixels32(pixels);
            tex.Apply(true, false);
            return tex;
        }

        public static Texture2D Water()
        {
            const int size = 512;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false)
            {
                name = "WorldV2 temporary water",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = Fbm(x * 0.03f, y * 0.02f, 3);
                // Near-white modulator. The ribbon vertex color carries the turquoise, so this must not darken it.
                Color c = Color.Lerp(new Color(0.82f, 0.94f, 0.92f, 1f), new Color(1f, 1f, 1f, 1f), n);
                if (Hash(x / 6, y / 2) > 0.97f) c = Color.Lerp(c, Color.white, 0.45f);
                pixels[y * size + x] = (Color32)c;
            }
            tex.SetPixels32(pixels);
            tex.Apply(true, false);
            return tex;
        }

        public static Texture2D Stone()
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true, false)
            {
                name = "WorldV2 temporary limestone",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int shift = ((y / 16) % 2) * 16;
                int cellX = (x + shift) % 32;
                int cellY = y % 16;
                bool mortar = cellX < 2 || cellY < 2;
                float n = Hash(x / 2, y / 2);
                Color block = Color.Lerp(new Color(0.62f, 0.56f, 0.46f), new Color(0.78f, 0.72f, 0.60f), n);
                if (mortar) block = new Color(0.42f, 0.38f, 0.32f);
                pixels[y * size + x] = (Color32)block;
            }
            tex.SetPixels32(pixels);
            tex.Apply(true, false);
            return tex;
        }

        public static Texture2D ShadowBlob()
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, false)
            {
                name = "WorldV2 temporary contact shadow",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d);
                a = a * a * 0.62f;
                pixels[y * size + x] = new Color32(0, 0, 0, (byte)(a * 255f));
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            return tex;
        }

        public static Color32 Meadow(float wx, float wz, WorldV2Journey.Span span)
        {
            RiverFrame(new Vector2(wx, wz), span, out float along, out float across, out float riverDist);
            float broad = Fbm(wx * 0.04f + 3f, wz * 0.035f + 8f, 3);
            float tuft = Fbm(wx * 0.15f, wz * 0.13f, 2);
            Color shade = new Color(0.15f, 0.26f, 0.09f);
            Color mid = new Color(0.30f, 0.44f, 0.15f);
            Color sun = new Color(0.50f, 0.56f, 0.20f);
            Color grass = Color.Lerp(shade, mid, 0.22f + broad * 0.62f);
            grass = Color.Lerp(grass, sun, Mathf.SmoothStep(0.58f, 0.88f, tuft) * 0.5f);
            float cluster = Fbm(wx * 0.06f + 18f, wz * 0.055f - 6f, 2);
            if (cluster > 0.58f)
            {
                float petal = Hash(Mathf.FloorToInt(wx * 2.5f), Mathf.FloorToInt(wz * 2.5f));
                if (petal > 0.45f)
                {
                    Color bloom = petal > 0.78f ? new Color(0.55f, 0.38f, 0.62f) : new Color(0.78f, 0.68f, 0.28f);
                    grass = Color.Lerp(grass, bloom, Mathf.Clamp01((cluster - 0.58f) * 2.2f));
                }
            }
            float rock = Fbm(wx * 0.05f + 40f, wz * 0.05f, 2);
            if (rock > 0.74f && Mathf.Abs(across) > 3.2f)
                grass = Color.Lerp(grass, new Color(0.48f, 0.45f, 0.38f), (rock - 0.74f) * 2.2f);
            float bank = Mathf.Clamp01(1f - (Mathf.Abs(riverDist) - 2.05f) / 1.7f);
            if (bank > 0.02f) grass = Color.Lerp(grass, new Color(0.58f, 0.52f, 0.42f), bank * 0.9f);
            float homeAlong = -span.length * WorldV2Journey.DeckAlong;
            float woodAlong = span.length * (1f - WorldV2Journey.DeckAlong);
            bool onDeck = Mathf.Abs(along) < WorldV2Journey.HalfLength + 0.15f && Mathf.Abs(across) < WorldV2Journey.HalfWidth + 0.4f;
            if (!onDeck && Mathf.Abs(across) < 2.7f && along > homeAlong - 1.5f && along < woodAlong + 1.5f)
            {
                float wear = Mathf.Clamp01(1f - Mathf.Abs(across) / 2.45f);
                wear *= wear;
                Color ochre = new Color(0.48f, 0.32f, 0.15f);
                Color rut = new Color(0.32f, 0.22f, 0.11f);
                grass = Color.Lerp(grass, Color.Lerp(ochre, rut, Mathf.Abs(across) < 0.35f ? 0.45f : 0f), wear * 0.94f);
            }
            return grass;
        }

        public static void RiverFrame(Vector2 p, WorldV2Journey.Span span, out float alongRoad, out float acrossRoad, out float riverDist)
        {
            alongRoad = WorldV2Journey.Along(p, span);
            acrossRoad = WorldV2Journey.Across(p, span);
            float bow = Mathf.Sin(acrossRoad * 0.18f) * 1.6f;
            riverDist = alongRoad - bow;
        }

        public static float Bank(float wx, float wz, WorldV2Journey.Span span)
        {
            RiverFrame(new Vector2(wx, wz), span, out _, out _, out float riverDist);
            return Mathf.Clamp01(1f - (Mathf.Abs(riverDist) - 1.7f) / 1.2f);
        }

        public static float Height(float wx, float wz, WorldV2Journey.Span span)
        {
            RiverFrame(new Vector2(wx, wz), span, out float alongRoad, out float acrossRoad, out float riverDist);
            float homeAlong = -span.length * WorldV2Journey.DeckAlong;
            float woodAlong = span.length * (1f - WorldV2Journey.DeckAlong);
            if (Mathf.Abs(acrossRoad) < 2.4f && alongRoad > homeAlong - 1f && alongRoad < woodAlong + 1f) return 0.02f;
            float hills = (Fbm(wx * 0.03f, wz * 0.03f, 3) - 0.5f) * 0.45f;
            float banks = Mathf.Clamp01((Mathf.Abs(riverDist) - 1.8f) / 2.2f) * 0.35f;
            float north = -acrossRoad;
            float fall = 0f;
            if (north > 2.4f && north < 14f && Mathf.Abs(riverDist) < 2.6f)
                fall = Mathf.SmoothStep(2.4f, 7.5f, north) * 0.95f;
            return Mathf.Clamp(hills + banks + fall, -0.12f, 1.5f);
        }

        private static float Hash(int x, int y)
        {
            uint n = (uint)(x * 374761393 + y * 668265263 + Seed);
            n = (n ^ (n >> 13)) * 1274126177u;
            return (n & 0xFFFFFF) / 16777215f;
        }

        private static float Noise(float x, float y)
        {
            int x0 = Mathf.FloorToInt(x);
            int y0 = Mathf.FloorToInt(y);
            float fx = x - x0;
            float fy = y - y0;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Hash(x0, y0);
            float b = Hash(x0 + 1, y0);
            float c = Hash(x0, y0 + 1);
            float d = Hash(x0 + 1, y0 + 1);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        private static float Fbm(float x, float y, int octaves)
        {
            float sum = 0f, amp = 0.5f, freq = 1f;
            for (int i = 0; i < octaves; i++)
            {
                sum += Noise(x * freq, y * freq) * amp;
                freq *= 2.1f;
                amp *= 0.5f;
            }
            return Mathf.Clamp01(sum / 0.875f);
        }
    }
}
