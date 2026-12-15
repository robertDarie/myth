using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Original V5.1 infantry. Filled limbs, a helmet, and a side shield. The formation slots stay put.
    /// </summary>
    static class ErebosTroop
    {
        public static void Squad(ErebosFrame.Sheet sheet, float x, float y, float dir, int team, string state, float amount, float scale)
        {
            int rows = team != 0 ? 3 : 4;
            int cols = rows;
            int count = Mathf.Max(1, Mathf.CeilToInt(amount * rows * cols));
            var pts = new Vector3[count];
            for (int j = 0; j < count; j++)
            {
                float forward = (Mathf.Floor(j / (float)rows) - (cols - 1) / 2f) * 11f;
                float side = (j % rows - (rows - 1) / 2f) * 12f;
                float px = x + (forward * Mathf.Cos(dir) - side * Mathf.Sin(dir)) * scale;
                float py = y + (forward * Mathf.Sin(dir) + side * Mathf.Cos(dir)) * 0.68f * scale;
                pts[j] = new Vector3(px, py, j);
            }
            System.Array.Sort(pts, (a, b) => a.y.CompareTo(b.y));
            for (int i = 0; i < pts.Length; i++)
                Body(sheet, pts[i].x, pts[i].y, dir, (int)pts[i].z, team, state, scale, (int)pts[i].z == 0);
        }

        static void Limb(ErebosFrame.Sheet sheet, Vector2 a, Vector2 b, float half, float scale, Color color)
        {
            float dx = b.x - a.x, dy = b.y - a.y;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.05f) len = 0.05f;
            float nx = -dy / len * half * scale;
            float ny = dx / len * half * scale;
            sheet.Quad(
                new Vector2(a.x + nx, a.y + ny),
                new Vector2(a.x - nx, a.y - ny),
                new Vector2(b.x - nx, b.y - ny),
                new Vector2(b.x + nx, b.y + ny),
                color);
        }

        static void Body(ErebosFrame.Sheet sheet, float x, float y, float heading, int index, int side, string state, float scale, bool leader)
        {
            bool friend = side == 0;
            bool walking = state == "walk";
            bool fighting = state == "attack";
            float strike = fighting ? Mathf.Clamp01(ErebosFrame.Strike - index * 0.035f) : 0f;
            float gait = walking ? Mathf.Repeat(ErebosFrame.Travel / 26f + index * 0.17f, 1f) : 0f;
            Color cloth = ErebosFrame.Hex(friend ? "#1a4f8c" : "#5c1e28");
            Color clothDeep = ErebosFrame.Hex(friend ? "#102f58" : "#2a1218");
            Color bronze = ErebosFrame.Hex(friend ? "#8d6a3a" : "#6e5a4a");
            Color gold = ErebosFrame.Hex(friend ? "#e4c17a" : "#c45a3a");
            Color charcoal = ErebosFrame.Hex("#242226");
            Color flesh = ErebosFrame.Hex(friend ? "#e8c4a4" : "#c45a3a");
            float lean = 0f;
            if (fighting && strike < 0.18f) lean = friend ? 2.4f : -3.6f;
            else if (fighting && strike > 0.72f) lean = -1.2f;
            float dx = Mathf.Cos(heading), dy = Mathf.Sin(heading);
            bool far = ErebosFrame.Zoom > 0f && ErebosFrame.Zoom < 0.72f;

            Vector2 P(float forward, float lateral, float up)
            {
                return new Vector2(
                    x + (dx * (forward + lean) - dy * lateral) * scale,
                    y + ((dy * (forward + lean) + dx * lateral) * 0.68f - up) * scale);
            }

            if (far)
            {
                sheet.Quad(P(-0.8f, -2.8f, 0.6f), P(-0.8f, 2.8f, 0.6f), P(0.5f, friend ? 2.4f : 3.1f, 8.4f), P(0.5f, -2.6f, 8.4f), cloth);
                sheet.Quad(P(0.4f, -1.5f, 8.2f), P(0.4f, 1.5f, 8.2f), P(-0.2f, 0.8f, 11.2f), P(-0.2f, -0.8f, 11.2f), friend ? bronze : charcoal);
                if (leader)
                {
                    Vector2 grip = P(-0.6f, 0f, 8f);
                    Vector2 top = P(-0.8f, 0f, 13.5f);
                    Limb(sheet, grip, top, 0.18f, scale, charcoal);
                    sheet.Quad(top, P(-0.2f, 0.2f, 13f), P(-2.2f, -2.2f, 10.4f), P(-2.4f, -1.4f, 10.8f), friend ? cloth : ErebosFrame.Hex("#5c1e28"));
                }
                return;
            }
            sheet.Disk(x, y + 0.6f * scale, 3.6f * scale, 1.3f * scale, new Color(0.05f, 0.04f, 0.04f, 0.4f));
            sheet.Quad(P(-0.5f, -2.5f, 5.6f), P(-0.5f, 2.5f, 5.6f), P(0.2f, 2.9f, 11.2f), P(0.2f, -2.9f, 11.2f), new Color(0.05f, 0.04f, 0.05f, 0.85f));

            for (int s = -1; s <= 1; s += 2)
            {
                float lp = Mathf.Repeat(gait + (s < 0 ? 0f : 0.5f), 1f);
                float swing = walking ? Mathf.Sin(lp * Mathf.PI * 2f) * 1.7f : (fighting ? s * 0.45f : s * 0.15f);
                float lift = walking ? Mathf.Max(0f, -Mathf.Cos(lp * Mathf.PI * 2f)) * 1.35f : 0f;
                Vector2 hip = P(0.1f, s * 0.85f, 6.1f);
                Vector2 knee = P(swing * 0.7f, s * 0.9f, 3.2f + lift * 0.35f);
                Vector2 foot = P(swing, s * 0.95f, 0.35f + lift);
                Limb(sheet, hip, knee, 1.05f, scale, clothDeep);
                Limb(sheet, knee, foot, 0.82f, scale, bronze);
                sheet.Quad(foot, P(swing + 1.15f, s * 0.95f, 0.35f + lift), P(swing + 1.05f, s * 0.95f, 1.05f + lift), P(swing - 0.15f, s * 0.95f, 1.05f + lift), charcoal);
            }

            float hipW = friend ? 2.35f : 2.55f;
            float shoulder = friend ? 2.7f : 3.05f;
            sheet.Quad(P(-0.3f, -hipW, 6.2f), P(-0.3f, hipW, 6.2f), P(0.35f, shoulder, 10.6f), P(0.35f, -shoulder, friend ? 10.6f : 9.7f), cloth);
            sheet.Quad(P(0.45f, -0.45f, 7.1f), P(0.45f, 0.55f, 7.1f), P(0.55f, 0.4f, 10.0f), P(0.55f, -0.35f, 10.0f), gold);

            float arm = walking ? Mathf.Sin((gait + 0.5f) * Mathf.PI * 2f) : 0f;
            float reach = 0.2f;
            if (fighting)
            {
                if (strike < 0.18f) reach = 1f - strike / 0.18f;
                else if (strike > 0.72f) reach = (strike - 0.72f) / 0.28f;
            }
            Vector2 shoulderL = P(0.2f, -1.8f, 10.2f);
            Vector2 handL = P(1.1f + reach * 3.4f + arm, -1.5f, 7.6f - reach * 1.4f);
            Limb(sheet, shoulderL, handL, 0.42f, scale, bronze);
            Vector2 tip = P(2.2f + reach * 6.2f + arm, -1.2f, 8.8f + reach * 2.4f);
            Limb(sheet, handL, tip, 0.16f, scale, gold);

            Vector2 shoulderR = P(0.2f, friend ? 1.7f : 2.1f, friend ? 10.1f : 9.4f);
            Vector2 handR = P(0.8f - arm * 0.4f, friend ? 3.1f : 3.5f, 7.4f);
            Limb(sheet, shoulderR, handR, 0.4f, scale, clothDeep);
            Vector2 shieldTop = P(0.6f, friend ? 2.5f : 2.9f, 9.2f);
            Vector2 shieldBot = P(0.5f, friend ? 2.6f : 3.0f, 6.2f);
            Vector2 shieldOut = P(0.4f, friend ? 4.0f : 4.5f, 7.6f);
            Vector2 shieldIn = P(0.7f, friend ? 1.7f : 2.0f, 7.7f);
            sheet.Quad(shieldTop, shieldOut, shieldBot, shieldIn, friend ? cloth : charcoal);
            sheet.Quad(
                P(0.7f, friend ? 2.7f : 3.15f, 8.2f),
                P(0.65f, friend ? 3.3f : 3.7f, 8.0f),
                P(0.6f, friend ? 3.15f : 3.55f, 7.2f),
                P(0.65f, friend ? 2.55f : 3.0f, 7.4f),
                gold);

            float helm = friend ? 0f : 0.55f;
            sheet.Quad(P(0.7f, -1.35f, 10.5f), P(0.7f, 1.35f + helm, 10.5f - helm), P(-0.15f, 0.85f + helm, 13.4f), P(-0.2f, -0.85f, 13.4f), friend ? bronze : charcoal);
            sheet.Quad(P(-0.1f, -0.28f, 13.1f), P(-0.1f, 0.28f, 13.1f), P(-0.45f, 0.18f, 14.6f), P(-0.45f, -0.18f, 14.6f), friend ? gold : ErebosFrame.Hex("#3a1218"));
            sheet.Quad(P(1.15f, -0.55f, 11.0f), P(1.15f, 0.6f, 11.0f), P(0.85f, 0.45f, 12.3f), P(0.85f, -0.4f, 12.3f), flesh);

            if (leader)
            {
                Vector2 grip = P(-0.8f, -0.4f, 10.4f);
                float wag = Mathf.Sin(ErebosFrame.Clock * 2.2f) * 0.35f;
                Vector2 top = P(-1.1f + wag, -0.3f, 16.2f);
                Limb(sheet, grip, top, 0.14f, scale, charcoal);
                sheet.Quad(top, P(-0.7f + wag, -0.15f, 15.7f), P(-2.3f + wag, -2.4f, 13.2f), P(-2.5f + wag, -1.7f, 13.6f), friend ? cloth : ErebosFrame.Hex("#5c1e28"));
            }

            if (leader && friend && ErebosFrame.Casting)
            {
                float age = Mathf.Clamp01(ErebosFrame.CastAge / 0.76f);
                float radius = Mathf.Lerp(2.2f, 5.5f, age);
                float alpha = 1f - age;
                Vector2 crest = P(0.2f, 0f, 15.4f);
                sheet.Disk(crest.x, crest.y, radius * scale, radius * 0.4f * scale, new Color(1f, 0.84f, 0.38f, 0.8f * alpha));
            }
        }
    }
}
