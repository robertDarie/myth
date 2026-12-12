using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// River profile for the review-save crossing. The deck footprint stays 5.4 by 2.3.
    /// Keep these constants aligned with scripts/check_world_v2_route.py.
    /// </summary>
    public static class WorldV2Channel
    {
        public const float BowAmp = 1.6f;
        public const float BowFreq = 0.18f;
        public const float FallsLip = -5.6f;
        public const float FallsPool = -3.4f;
        public const float UpstreamSurface = 0.82f;
        public const float PoolSurface = 0.00f;
        public const float WaterReach = 2.05f;
        public const float ChannelShore = 2.55f;
        public const float BankOuter = 4.20f;
        public const float BedDepth = 0.48f;
        public const float WaterEdgeClearance = 0.18f;
        public const float DeckCenterY = 0.11f;
        public const float DeckThickness = 0.10f;
        public const float DeckBottom = 0.06f;
        public const float DeckTop = 0.16f;
        public const float RoadInner = 3.42f;

        public static void Frame(Vector2 p, WorldV2Journey.Span span, out float along, out float across, out float fromCenter)
        {
            along = WorldV2Journey.Along(p, span);
            across = WorldV2Journey.Across(p, span);
            fromCenter = along - Mathf.Sin(across * BowFreq) * BowAmp;
        }

        public static float WaterSurface(float across)
        {
            if (across <= FallsLip) return UpstreamSurface;
            if (across >= FallsPool) return PoolSurface;
            float t = Mathf.InverseLerp(FallsLip, FallsPool, across);
            return Mathf.Lerp(UpstreamSurface, PoolSurface, Smooth(t));
        }

        public static Vector2 RiverPoint(WorldV2Journey.Span span, float across, float fromCenter)
        {
            float bow = Mathf.Sin(across * BowFreq) * BowAmp;
            return span.center + span.perp * across + span.dir * (bow + fromCenter);
        }

        public static float Height(float wx, float wz, WorldV2Journey.Span span)
        {
            Frame(new Vector2(wx, wz), span, out float along, out float across, out float fromCenter);
            float surface = WaterSurface(across);
            float absD = Mathf.Abs(fromCenter);
            float meadow = 0.08f + (Fbm(wx * 0.03f, wz * 0.03f) - 0.5f) * 0.22f;
            if (meadow < 0.02f) meadow = 0.02f;
            float bankLip = BankLip(across);
            float height;
            if (absD <= WaterReach)
            {
                float u = absD / WaterReach;
                float depth = Mathf.Lerp(BedDepth, WaterEdgeClearance, u * u);
                height = surface - depth;
            }
            else if (absD <= ChannelShore)
            {
                float t = Mathf.InverseLerp(WaterReach, ChannelShore, absD);
                height = Mathf.Lerp(surface - WaterEdgeClearance, bankLip, Smooth(t));
            }
            else
            {
                float t = Mathf.InverseLerp(ChannelShore, BankOuter, Mathf.Min(absD, BankOuter));
                height = Mathf.Lerp(bankLip, meadow, Smooth(t));
                if (absD > BankOuter) height = meadow;
            }
            if (across < FallsLip && absD > ChannelShore)
            {
                float rise = Smooth(Mathf.InverseLerp(FallsLip, FallsLip - 8f, across));
                height += rise * 0.28f;
            }
            float homeAlong = -span.length * WorldV2Journey.DeckAlong;
            float woodAlong = span.length * (1f - WorldV2Journey.DeckAlong);
            bool route = Mathf.Abs(across) < 2.5f && along > homeAlong - 2f && along < woodAlong + 2f;
            if (route && absD > WaterReach + 0.35f)
            {
                float influence = 1f - Mathf.Clamp01((Mathf.Abs(across) - 0.35f) / 2.2f);
                float approach = Mathf.Clamp01((absD - (WaterReach + 0.35f)) / 1.15f);
                height = Mathf.Lerp(height, 0.05f, influence * approach);
                height = Mathf.Max(height, surface + 0.06f);
            }
            return height;
        }

        public static string Survey(WorldV2Journey.Span span, out float minClearance, out int violations)
        {
            minClearance = 99f;
            violations = 0;
            var text = new StringBuilder();
            text.AppendLine("channel clearance is water surface minus terrain. Positive means the bed is below the water.");
            for (float s = -18f; s <= 16f; s += 0.5f)
            {
                for (float d = -1.9f; d <= 1.9f; d += 0.25f)
                {
                    Vector2 p = RiverPoint(span, s, d);
                    float clearance = WaterSurface(s) - Height(p.x, p.y, span);
                    if (clearance < minClearance) minClearance = clearance;
                    if (clearance < 0.12f) violations++;
                }
            }
            Vector2 center = RiverPoint(span, 0f, 0f);
            float centerBed = Height(center.x, center.y, span);
            float fallsAcross = (FallsLip + FallsPool) * 0.5f;
            Vector2 falls = RiverPoint(span, fallsAcross, 0f);
            text.AppendLine("minClearance " + minClearance.ToString("0.###", CultureInfo.InvariantCulture));
            text.AppendLine("violations " + violations);
            text.AppendLine("bridgeSurface " + WaterSurface(0f).ToString("0.###", CultureInfo.InvariantCulture));
            text.AppendLine("bridgeBed " + centerBed.ToString("0.###", CultureInfo.InvariantCulture));
            text.AppendLine("deckBottom " + DeckBottom.ToString("0.###", CultureInfo.InvariantCulture));
            text.AppendLine("fallsAcross " + fallsAcross.ToString("0.###", CultureInfo.InvariantCulture));
            text.AppendLine("fallsSurface " + WaterSurface(fallsAcross).ToString("0.###", CultureInfo.InvariantCulture));
            text.AppendLine("fallsBed " + Height(falls.x, falls.y, span).ToString("0.###", CultureInfo.InvariantCulture));
            text.AppendLine("upstreamSurface " + WaterSurface(-8f).ToString("0.###", CultureInfo.InvariantCulture));
            text.AppendLine("downstreamSurface " + WaterSurface(8f).ToString("0.###", CultureInfo.InvariantCulture));
            text.AppendLine("coplanarSamples " + violations);
            return text.ToString();
        }

        public static Texture2D CrossSection(WorldV2Journey.Span span)
        {
            const int width = 960;
            const int height = 420;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false, false);
            var pixels = new Color32[width * height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(28, 32, 28, 255);
            Plot(span, pixels, width, height, 24, 24, 900, 180, -18f, 16f, true);
            Plot(span, pixels, width, height, 24, 220, 900, 180, -3.2f, 3.2f, false);
            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            return tex;
        }

        private static void Plot(WorldV2Journey.Span span, Color32[] pixels, int width, int height, int x0, int y0, int plotW, int plotH, float a, float b, bool alongRiver)
        {
            float minY = -0.7f;
            float maxY = 1.25f;
            for (int i = 1; i < plotW; i++)
            {
                float t0 = Mathf.Lerp(a, b, (i - 1) / (float)(plotW - 1));
                float t1 = Mathf.Lerp(a, b, i / (float)(plotW - 1));
                Vector2 p0 = alongRiver ? RiverPoint(span, t0, 0f) : RiverPoint(span, 0f, t0);
                Vector2 p1 = alongRiver ? RiverPoint(span, t1, 0f) : RiverPoint(span, 0f, t1);
                float bed0 = Height(p0.x, p0.y, span);
                float bed1 = Height(p1.x, p1.y, span);
                float water0 = alongRiver ? WaterSurface(t0) : WaterSurface(0f);
                float water1 = alongRiver ? WaterSurface(t1) : WaterSurface(0f);
                Line(pixels, width, height, x0 + i - 1, y0 + Y(bed0, plotH, minY, maxY), x0 + i, y0 + Y(bed1, plotH, minY, maxY), new Color32(150, 124, 78, 255));
                Line(pixels, width, height, x0 + i - 1, y0 + Y(water0, plotH, minY, maxY), x0 + i, y0 + Y(water1, plotH, minY, maxY), new Color32(64, 168, 168, 255));
            }
        }

        public static void WriteRuntimeLayout(string path, WorldV2Journey.Span span)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var text = new StringBuilder();
            text.AppendLine("{");
            text.AppendLine("  \"note\": \"Runtime centerline from the built valley. Analytical art layout is docs/world-v2/layout/valley-layout.json.\",");
            text.AppendLine("  \"deckBottom\": " + DeckBottom.ToString("0.###", CultureInfo.InvariantCulture) + ",");
            text.AppendLine("  \"waterReach\": " + WaterReach.ToString("0.###", CultureInfo.InvariantCulture) + ",");
            text.AppendLine("  \"fallsLip\": " + FallsLip.ToString("0.###", CultureInfo.InvariantCulture) + ",");
            text.AppendLine("  \"fallsPool\": " + FallsPool.ToString("0.###", CultureInfo.InvariantCulture) + ",");
            text.AppendLine("  \"bridgeCenter\": [" + span.center.x.ToString("0.###", CultureInfo.InvariantCulture) + ", " + span.center.y.ToString("0.###", CultureInfo.InvariantCulture) + "],");
            text.AppendLine("  \"river\": [");
            for (int i = 0; i <= 20; i++)
            {
                float s = Mathf.Lerp(-18f, 16f, i / 20f);
                Vector2 p = RiverPoint(span, s, 0f);
                text.Append("    [" + p.x.ToString("0.###", CultureInfo.InvariantCulture) + ", " + p.y.ToString("0.###", CultureInfo.InvariantCulture) + ", " + WaterSurface(s).ToString("0.###", CultureInfo.InvariantCulture) + "]");
                text.AppendLine(i == 20 ? "" : ",");
            }
            text.AppendLine("  ]");
            text.AppendLine("}");
            File.WriteAllText(path, text.ToString());
        }

        private static float BankLip(float across)
        {
            if (across <= FallsLip) return UpstreamSurface + 0.12f;
            if (across >= FallsPool + 0.8f) return PoolSurface + 0.10f;
            float t = Mathf.InverseLerp(FallsLip, FallsPool + 0.8f, across);
            return Mathf.Lerp(UpstreamSurface + 0.12f, PoolSurface + 0.10f, Smooth(t));
        }

        private static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        private static int Y(float value, int plotH, float minY, float maxY)
        {
            float t = Mathf.InverseLerp(minY, maxY, value);
            return Mathf.Clamp(Mathf.RoundToInt(t * (plotH - 1)), 0, plotH - 1);
        }

        private static void Line(Color32[] pixels, int width, int height, int x0, int y0, int x1, int y1, Color32 color)
        {
            int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            if (steps < 1) steps = 1;
            for (int i = 0; i <= steps; i++)
            {
                int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, i / (float)steps));
                int y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, i / (float)steps));
                if (x < 0 || y < 0 || x >= width || y >= height) continue;
                pixels[y * width + x] = color;
            }
        }

        private static float Fbm(float x, float y)
        {
            float sum = 0f;
            float amp = 0.5f;
            float freq = 1f;
            for (int i = 0; i < 3; i++)
            {
                sum += Noise(x * freq, y * freq) * amp;
                freq *= 2.1f;
                amp *= 0.5f;
            }
            return Mathf.Clamp01(sum / 0.875f);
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

        private static float Hash(int x, int y)
        {
            uint n = (uint)(x * 374761393 + y * 668265263 + WorldV2Paint.Seed);
            n = (n ^ (n >> 13)) * 1274126177u;
            return (n & 0xFFFFFF) / 16777215f;
        }
    }
}
