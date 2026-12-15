using System.Collections.Generic;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Frozen Erebos V4 frame at the reference clock (18 seconds).
    /// Coordinates stay in the demo's y-down space until a vertex is written.
    /// </summary>
    static class ErebosFrame
    {
        public static float Time = 18f;
        public static float Clock => Time;
        public static bool Candidate;
        public static bool Detail;
        public static float Strike;
        public static bool Casting;
        public static float CastAge;
        public static float Travel;
        public static float Zoom = 1f;
        const float X = 1800f, Y = 1110f, S = 0.62f, R = 1250f;

        public static Vector2 Polar(float radius, float angle)
        {
            return new Vector2(X + radius * Mathf.Cos(angle), Y + radius * Mathf.Sin(angle) * S);
        }

        public static float River(float angle)
        {
            return R + 24f * Mathf.Sin(9f * angle) + 13f * Mathf.Cos(13f * angle) + 6f * Mathf.Sin(27f * angle);
        }

        public static Color Hex(string hex, float alpha = -1f)
        {
            if (hex.StartsWith("#")) hex = hex.Substring(1);
            byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
            float a = alpha >= 0f ? alpha : hex.Length >= 8 ? byte.Parse(hex.Substring(6, 2), System.Globalization.NumberStyles.HexNumber) / 255f : 1f;
            return new Color(r / 255f, g / 255f, b / 255f, a);
        }

        public static void RiverGlints(Sheet sheet)
        {
            for (int j = 0; j < 600; j++)
            {
                float angle = Mathf.Repeat(j * 2.39f + Clock * 0.012f, Mathf.PI * 2f);
                float radius = River(angle) + Mathf.Sin(43f * j) * 30f;
                Vector2 p = Polar(radius, angle);
                float alpha = 0.35f * Mathf.Abs(Mathf.Sin(Clock * 2f + j));
                var color = new Color(169f / 255f, 236f / 255f, 1f, alpha);
                sheet.Line(p.x, p.y, p.x - 7f * Mathf.Sin(angle), p.y + 5f * Mathf.Cos(angle), color, 1.25f);
            }
        }

        public static void PolarFires(Sheet sparks, System.Action<float, float, float, Color, float> glow)
        {
            for (int j = 0; j < 10; j++)
            {
                Vector2 p = Polar(320f + 135f * Mathf.Cos(j * 22f), j * Mathf.PI * 2f / 10f + 0.25f);
                glow(p.x, p.y, 61f, Hex("#fc3921"), 0.29f);
                Sparks(sparks, p.x, p.y, 27f, Hex("#f96835"), 12);
            }
        }

        public static void Embers(Sheet sheet, System.Action<float, float, float, Color, float> glow)
        {
            for (int j = 0; j < 185; j++)
            {
                Vector2 p = Polar(575f * Mathf.Sqrt(Mathf.Repeat(j * 0.7867f, 1f)), j * 52f);
                p.x += 9f * Mathf.Sin(Clock * 1.4f + j);
                p.y -= Mathf.Repeat(Clock * 24f + 117f * j, 137f) - 57f;
                glow(p.x, p.y, 5f, Hex("#ff310a"), 0.6f + 0.38f * Mathf.Sin(Clock * 3f + j));
                sheet.Disk(p.x, p.y, 0.94f, 1.5f, Hex("#ffb35a"));
            }
        }

        public static void Birds(Sheet sheet)
        {
            Color dark = Hex("#151326");
            for (int i = 0; i < 14; i++)
            {
                float x = Mathf.Repeat(Clock * 48f + i * 149f, 3650f);
                float y = 350f + Mathf.Sin(i * 73f) * 296f + (i % 3) * 510f + Mathf.Sin(Clock) * 11f;
                float h = Mathf.Sin(Clock * 5f + i) * 4f;
                for (int d = -1; d <= 1; d += 2)
                {
                    sheet.Line(x, y, x + 5f * d, y - 3f + h, dark, 1.9f);
                    sheet.Line(x + 5f * d, y - 3f + h, x + 10f * d, y - 2f + h * 1.6f, dark, 1.3f);
                }
            }
        }

        public static void WalkingPatrols(Sheet sheet)
        {
            for (int j = 0; j < 2; j++)
            {
                float k = Mathf.Repeat(Clock * 0.042f + j * 0.47f, 1f);
                float q = k > 0.5f ? 2f - 2f * k : 2f * k;
                float angle = 1.05f + j * Mathf.PI + q * 0.95f;
                Vector2 p = Polar(1510f, angle);
                float dir = Mathf.PI / 2f + angle + (k > 0.5f ? Mathf.PI : 0f);
                Squad(sheet, p.x, p.y, dir, 0, "walk", 0.45f, 0.82f);
            }
        }

        public static void Formation(Sheet sheet, float x, float y, float dir, int team, string state, float amount, float scale)
        {
            Squad(sheet, x, y, dir, team, state, amount, scale);
        }

        public static void EnemySquad(Sheet sheet, float x, float y, int id)
        {
            float dir = Mathf.PI + 0.14f * Mathf.Sin(Clock + id);
            Squad(sheet, x, y, dir, 1, "idle", 1f, 1f);
        }

        public static void NodeEffects(Sheet sheet, ErebosReview.Node node, float height, System.Action<float, float, float, Color, float> glow, int phase)
        {
            string type = node.type;
            float x = node.x, y = node.y, w = node.size;
            if (phase == 0 && (type == "altar" || type == "shrine" || type == "keep"))
            {
                string col = type == "altar" ? "#d881ff" : type == "shrine" ? "#71eaff" : "#ff4213";
                sheet.Disk(x, y - 12f, w * 0.6f, w * 0.21f, Hex(col + "17"));
                sheet.Ring(x, y - 12f, w * 0.6f, w * 0.21f, Hex(col + "97"), 1.25f);
                for (int i = 0; i < 8; i++)
                {
                    float p = i * Mathf.PI / 4f + Clock * 0.28f;
                    glow(x + w * 0.6f * Mathf.Cos(p), y - 12f + w * 0.21f * Mathf.Sin(p), 6f, Hex(col), 0.7f);
                }
            }
            if (phase == 1 && (type == "home" || type == "ally"))
            {
                Color flag = node.name.Contains("EOS") ? Hex("#2075da") : Hex("#6549b4");
                Banner(sheet, x - w * 0.16f, y - height * 0.81f, flag, 0.9f);
                glow(x, y - 17f, 17f + Mathf.Sin(Clock * 4f) * 2f, Hex("#ffac34"), 0.7f);
            }
            if (phase == 1 && (type == "camp" || type == "fort" || type == "keep" || type == "gate" || type == "tower"))
            {
                float yy = y - height * (type == "tower" ? 0.87f : type == "keep" ? 0.74f : 0.26f);
                glow(x, yy, w * 0.23f + Mathf.Sin(Clock * 6f + x) * 3f, Hex("#ff6126"), 0.7f);
                Sparks(sheet, x, yy, w * 0.18f, Hex("#ffbd50"), 15);
            }
            if (phase == 1 && (type == "shrine" || type == "altar"))
            {
                glow(x, y - height * 0.44f, 30f + 4f * Mathf.Cos(Clock * 3f), type == "shrine" ? Hex("#71eaff") : Hex("#ce6aff"), 0.7f);
                Sparks(sheet, x, y - height * 0.42f, 28f, Hex("#dcffff"), 19);
            }
        }

        static void Sparks(Sheet sheet, float x, float y, float width, Color color, int count)
        {
            for (int j = 0; j < count; j++)
            {
                float a = Mathf.Repeat(Clock * 0.48f + j * 0.729f + x * 0.017f, 1f);
                float px = x + Mathf.Sin(j * 51f + a * 3f) * width * a;
                float py = y - a * width * 2.7f;
                sheet.Disk(px, py, 0.9f, 1.3f, color);
            }
        }

        public static void Banner(Sheet sheet, float x, float y, Color color, float scale)
        {
            Color gold = Hex("#ffd27e");
            sheet.Line(x, y, x, y - 54f * scale, Hex("#2c201b"), 3f * scale);
            sheet.Line(x + 0.6f * scale, y, x + 0.6f * scale, y - 54f * scale, Hex("#d39b55"), 1.3f * scale);
            sheet.Disk(x, y - 55f * scale, 2f * scale, 2f * scale, gold);
            for (int j = 0; j < 26; j++)
            {
                float wave = Mathf.Sin(Clock * 5f + j * 0.23f) * j * 0.09f;
                float y0 = y + (-52f + wave) * scale;
                float y1 = y + (-34f + wave - Mathf.Max(0f, j - 17) * 0.9f) * scale;
                sheet.Line(x - j * scale, y0, x - j * scale, y1, color, 1.5f * scale);
            }
            float v = -43f + Mathf.Sin(Clock * 5f + 2.6f);
            Vector2 P(float lx, float ly) => new Vector2(x + lx * scale, y + ly * scale);
            sheet.Quad(P(-17f, v), P(-11f, v - 6f), P(-6f, v), P(-11f, v + 6f), gold);
            sheet.Disk(x - 11f * scale, y + v * scale, 2f * scale, 2f * scale, color);
        }

        static void Squad(Sheet sheet, float x, float y, float dir, int team, string state, float amount, float scale)
        {
            if (Detail) { ErebosTroop.Squad(sheet, x, y, dir, team, state, amount, scale); return; }
            if (Candidate) { ErebosFigures.Squad(sheet, x, y, dir, team, state, amount, scale); return; }
            int rows = team != 0 ? 3 : 4;
            int cols = rows;
            int count = Mathf.Max(1, Mathf.CeilToInt(amount * rows * cols));
            var pts = new List<Vector3>(count);
            for (int j = 0; j < count; j++)
            {
                float forward = (Mathf.Floor(j / (float)rows) - (cols - 1) / 2f) * 11f;
                float side = (j % rows - (rows - 1) / 2f) * 12f;
                if (state == "attack")
                {
                    forward += Mathf.Sin(Time * 3f + j) * 2f + (cols - Mathf.Ceil(count / (float)rows)) * 5.5f;
                    side += 1.75f * Mathf.Sin(j * 77f);
                }
                if (team != 0 && state == "idle")
                {
                    forward += 4f * Mathf.Sin(j * 42f);
                    side += Mathf.Cos(j * 17f) * 4f;
                }
                float px = x + (forward * Mathf.Cos(dir) - side * Mathf.Sin(dir)) * scale;
                float py = y + (forward * Mathf.Sin(dir) + side * Mathf.Cos(dir)) * 0.68f * scale;
                pts.Add(new Vector3(px, py, j));
            }
            pts.Sort((a, b) => a.y.CompareTo(b.y));
            foreach (var p in pts) Body(sheet, p.x, p.y, dir, (int)p.z, team, state, scale, (int)p.z == 0);
        }

        static float Smooth(float v)
        {
            v = Mathf.Clamp01(v);
            return v * v * (3f - 2f * v);
        }

        static void Body(Sheet sheet, float x, float y, float heading, int index, int side, string state, float scale, bool leader)
        {
            bool friend = side == 0;
            Color team = Hex(friend ? "#2167df" : "#b03137");
            Color bright = Hex(friend ? "#71d8ff" : "#ff793b");
            Color plate = Hex(friend ? "#ffc664" : "#ac8480");
            Color dark = Hex("#151425");
            Color gold = Hex("#ffd27e");
            float dx = Mathf.Cos(heading), dy = Mathf.Sin(heading);
            bool walking = state == "walk", fighting = state == "attack";
            float phi = Clock * 11f + index * 1.72f;
            float stride = walking ? Mathf.Sin(phi) : 0f;
            float blow = fighting ? Mathf.Repeat(Clock * 1.31f + index * 0.14f + side * 0.41f, 1f) : 0f;
            float wind = Smooth(blow / 0.32f);
            float snap = Smooth((blow - 0.32f) / 0.14f);
            float recover = Smooth((blow - 0.46f) / 0.54f);
            float lean = (-2f * wind + 6f * snap) * (1f - recover);
            float lift = walking ? Mathf.Abs(Mathf.Cos(phi)) * 1.6f : fighting ? Mathf.Sin(blow * Mathf.PI * 2f) : 0.38f * Mathf.Sin(index + Clock * 3f);
            Vector2 P(float forward, float lateral, float up)
            {
                return new Vector2(x + (dx * forward - dy * lateral) * scale, y + ((dy * forward + dx * lateral) * 0.68f - up) * scale);
            }
            void Limb(Vector2 a, Vector2 b, float width, Color color)
            {
                sheet.Line(a.x, a.y, b.x, b.y, dark, (width + 1.25f) * scale);
                sheet.Line(a.x, a.y, b.x, b.y, color, width * scale);
                sheet.Disk(a.x, a.y, width * 0.5f * scale, width * 0.5f * scale, color);
                sheet.Disk(b.x, b.y, width * 0.5f * scale, width * 0.5f * scale, color);
            }
            void Disk(Vector2 p, float rx, float ry, Color fill, Color edge, float width, bool stroked)
            {
                if (stroked) sheet.Disk(p.x, p.y, (rx + width * 0.5f) * scale, (ry + width * 0.5f) * scale, edge);
                if (fill.a > 0.001f) sheet.Disk(p.x, p.y, rx * scale, ry * scale, fill);
            }

            sheet.Disk(x + scale, y + scale, 7.8f * scale, 3.8f * scale, Hex("#07091790"));
            Vector2 hip = P(lean * 0.22f, 0f, 7f + lift);
            Vector2 chest = P(lean, 0f, 13f + lift);
            for (int s = -1; s <= 1; s += 2)
            {
                float footLift = walking ? Mathf.Max(0f, s * Mathf.Cos(phi)) * 3f : 0f;
                Vector2 foot = P(4.5f * s * stride + (walking ? 0f : s * 2.3f), s * 2.3f, footLift);
                Vector2 knee = P(2f + 2f * s * stride, s * 2.5f, 4f + lift);
                Limb(hip, knee, 3f, team);
                Limb(knee, foot, 2.7f, Hex("#70442a"));
            }
            sheet.Quad(
                P(lean, -4f, 14f + lift),
                P(lean, 4f, 14f + lift),
                P(-7f + stride, 5f, 4f + lift),
                P(-9f - stride, -4f, 5f + lift),
                team);
            Limb(hip, chest, 7f, team);
            Disk(chest, 5f, 3.7f, plate, dark, 0.8f, true);
            Vector2 arm = P(lean, -4f, 13f + lift);
            Vector2 wrist = P(4f + lean * 1.8f, -4f, 11f + lift + wind * 5f * (1f - snap));
            Limb(arm, wrist, 2.8f, plate);
            float tipUp = walking ? 20f + stride * 2f : fighting ? 14f + wind * 15f * (1f - snap) - 2f * snap : 22f;
            Vector2 tip = P(13f + lean * 2f, -4f, tipUp);
            Limb(wrist, tip, 1.2f, Hex("#b27b46"));
            Disk(tip, 1.3f, 2f, Hex("#fff8cd"), default, 0f, false);
            if (fighting && blow > 0.4f && blow < 0.54f) Disk(tip, 2f, 2f, Hex("#ffb52e"), default, 0f, false);
            Vector2 shield = P(3f + lean, 4f, 10f + lift);
            Disk(shield, 4.7f, 5.1f, team, dark, 1.6f, true);
            sheet.Ring(shield.x, shield.y, 4.1f * scale, 4.5f * scale, plate, 1.1f * scale);
            Disk(shield, 1.3f, 1.3f, gold, default, 0f, false);
            Vector2 head = P(lean, 0f, 18f + lift);
            Disk(head, 5.3f, 5.2f, Hex(friend ? "#c98633" : "#443341"), dark, 1.25f, true);
            Disk(P(lean + 2f, 0f, 17f + lift), 3.7f, 2.9f, dark, default, 0f, false);
            Disk(P(lean + 3f, 0f, 17.4f + lift), 2.2f, 0.7f, bright, default, 0f, false);
            Limb(P(lean - 3f, 0f, 21f + lift), P(lean + 1f, 0f, 23f + lift), 3.4f, team);
            Vector2 crestA = P(lean - 2f, 0f, 22f + lift), crestB = P(lean + 1f, 0f, 24f + lift);
            sheet.Line(crestA.x, crestA.y, crestB.x, crestB.y, bright, 1f * scale);
            if (!friend)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector2 a = P(lean + 3f, s * 0.65f, 17.2f + lift);
                    Vector2 b = P(lean + 3f, s * 2.35f, 18.05f + lift);
                    sheet.Line(a.x, a.y, b.x, b.y, Hex("#ff852c"), 0.85f * scale);
                }
            }
            else
            {
                Vector2 a = P(lean + 3.45f, 0f, 20.2f + lift);
                Vector2 b = P(lean + 3.9f, 0f, 15.2f + lift);
                sheet.Line(a.x, a.y, b.x, b.y, plate, 1.05f * scale);
            }
            if (leader) Banner(sheet, x - 3f * scale, y - 8f * scale, team, scale * 0.8f);
        }

        public sealed class Sheet
        {
            readonly List<Vector3> verts = new List<Vector3>(256);
            readonly List<Color32> colors = new List<Color32>(256);
            readonly List<Vector2> uv = new List<Vector2>(256);
            readonly List<int> tris = new List<int>(512);
            static readonly Vector2 Mid = new Vector2(0.5f, 0.5f);

            public int Vertices => verts.Count;

            public void Clear()
            {
                verts.Clear();
                colors.Clear();
                uv.Clear();
                tris.Clear();
            }

            public void Apply(Mesh mesh)
            {
                mesh.Clear();
                if (verts.Count == 0) return;
                if (verts.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(verts);
                mesh.SetColors(colors);
                mesh.SetUVs(0, uv);
                mesh.SetTriangles(tris, 0);
                mesh.RecalculateBounds();
            }

            public void Disk(float x, float y, float rx, float ry, Color color)
            {
                if (rx <= 0.01f || ry <= 0.01f || color.a <= 0.001f) return;
                int c = verts.Count;
                Push(x, y, color);
                const int slices = 12;
                for (int i = 0; i <= slices; i++)
                {
                    float a = i * Mathf.PI * 2f / slices;
                    Push(x + Mathf.Cos(a) * rx, y + Mathf.Sin(a) * ry, color);
                    if (i > 0)
                    {
                        tris.Add(c);
                        tris.Add(c + i);
                        tris.Add(c + i + 1);
                    }
                }
            }

            public void Ring(float x, float y, float rx, float ry, Color color, float width)
            {
                if (width <= 0.01f || color.a <= 0.001f) return;
                float ox = rx + width * 0.5f, oy = ry + width * 0.5f;
                float ix = Mathf.Max(0.01f, rx - width * 0.5f), iy = Mathf.Max(0.01f, ry - width * 0.5f);
                const int slices = 12;
                int start = verts.Count;
                for (int i = 0; i <= slices; i++)
                {
                    float a = i * Mathf.PI * 2f / slices;
                    float cos = Mathf.Cos(a), sin = Mathf.Sin(a);
                    Push(x + cos * ox, y + sin * oy, color);
                    Push(x + cos * ix, y + sin * iy, color);
                    if (i == 0) continue;
                    int b = start + (i - 1) * 2;
                    tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
                    tris.Add(b + 1); tris.Add(b + 3); tris.Add(b + 2);
                }
            }

            public void Line(float x0, float y0, float x1, float y1, Color color, float width)
            {
                float dx = x1 - x0, dy = y1 - y0;
                float len = Mathf.Sqrt(dx * dx + dy * dy);
                if (len < 0.001f || width <= 0f) return;
                float nx = -dy / len * width * 0.5f, ny = dx / len * width * 0.5f;
                int c = verts.Count;
                Push(x0 + nx, y0 + ny, color);
                Push(x0 - nx, y0 - ny, color);
                Push(x1 - nx, y1 - ny, color);
                Push(x1 + nx, y1 + ny, color);
                tris.Add(c); tris.Add(c + 1); tris.Add(c + 2);
                tris.Add(c); tris.Add(c + 2); tris.Add(c + 3);
            }

            public void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color color)
            {
                int i = verts.Count;
                Push(a.x, a.y, color);
                Push(b.x, b.y, color);
                Push(c.x, c.y, color);
                Push(d.x, d.y, color);
                tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
                tris.Add(i); tris.Add(i + 2); tris.Add(i + 3);
            }

            public Mesh ToMesh()
            {
                var mesh = new Mesh();
                if (verts.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(verts);
                mesh.SetColors(colors);
                mesh.SetUVs(0, uv);
                mesh.SetTriangles(tris, 0);
                mesh.RecalculateBounds();
                return mesh;
            }

            void Push(float x, float y, Color color)
            {
                verts.Add(new Vector3(x, -y, 0f));
                colors.Add(color);
                uv.Add(Mid);
            }
        }
    }
}
