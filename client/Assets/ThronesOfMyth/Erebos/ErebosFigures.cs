using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// V5 review figures. Formations stay on their route slots. Only limbs, shields and banners move.
    /// </summary>
    static class ErebosFigures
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

        public static void Ground(ErebosFrame.Sheet sheet, System.Collections.Generic.List<ErebosReview.Node> nodes)
        {
            if (ErebosFrame.Detail) return;
            ErebosReview.Node gate = null, bridge = null;
            float clusterX = 774f, clusterY = 1930f;
            foreach (var node in nodes)
            {
                if (gate == null && node.type == "gate") gate = node;
                if (bridge == null && node.type == "bridge") bridge = node;
            }
            if (gate != null) Contact(sheet, gate.x, gate.y + 18f, gate.size * 0.42f, new Color(0.08f, 0.05f, 0.04f, 0.28f));
            if (bridge != null) Contact(sheet, bridge.x, bridge.y + 10f, bridge.size * 0.34f, new Color(0.10f, 0.08f, 0.06f, 0.22f));
            foreach (var node in nodes)
            {
                if (node.type != "res" || node.zone != 1) continue;
                if (Mathf.Abs(node.x - clusterX) > 220f || Mathf.Abs(node.y - clusterY) > 220f) continue;
                Contact(sheet, node.x, node.y + 8f, node.size * 0.46f, new Color(0.12f, 0.10f, 0.07f, 0.2f));
            }
        }

        static void Contact(ErebosFrame.Sheet sheet, float x, float y, float rx, Color color)
        {
            sheet.Disk(x, y, rx, rx * 0.28f, color);
        }

        static void Body(ErebosFrame.Sheet sheet, float x, float y, float heading, int index, int side, string state, float scale, bool leader)
        {
            bool friend = side == 0;
            bool walking = state == "walk";
            bool fighting = state == "attack";
            float strike = fighting ? Mathf.Repeat(ErebosFrame.Strike + index * 0.04f, 1f) : 0f;
            float gait = ErebosFrame.Clock * 7.2f + index * 0.85f;
            float step = walking ? Mathf.Sin(gait) : 0f;
            float planted = walking ? Mathf.Cos(gait) : 0f;
            Color cloth = ErebosFrame.Hex(friend ? "#1a4f8c" : "#5c1e28");
            Color clothDeep = ErebosFrame.Hex(friend ? "#102f58" : "#2a1218");
            Color bronze = ErebosFrame.Hex(friend ? "#8d6a3a" : "#6e5a4a");
            Color gold = ErebosFrame.Hex(friend ? "#e4c17a" : "#8a7560");
            Color charcoal = ErebosFrame.Hex("#242226");
            Color opening = ErebosFrame.Hex(friend ? "#f0d2b0" : "#c45a3a");
            Color rim = friend ? clothDeep : charcoal;
            float dx = Mathf.Cos(heading), dy = Mathf.Sin(heading);
            float hipShift = walking ? -planted * 1.4f : fighting && strike < 0.18f && !friend ? -2.2f : 0f;
            float lean = fighting ? (strike > 0.72f ? (strike - 0.72f) / 0.28f * 4.5f : strike < 0.16f ? -1.6f : 0.4f) : 0f;
            if (fighting && !friend && strike < 0.18f) lean -= 3.2f;
            Vector2 P(float forward, float lateral, float up)
            {
                return new Vector2(
                    x + (dx * forward - dy * lateral) * scale,
                    y + ((dy * forward + dx * lateral) * 0.68f - up) * scale);
            }
            void Limb(Vector2 a, Vector2 b, float width, Color color)
            {
                sheet.Line(a.x, a.y, b.x, b.y, rim, (width + 0.35f) * scale);
                sheet.Line(a.x, a.y, b.x, b.y, color, width * scale);
            }
            void Disk(Vector2 p, float rx, float ry, Color fill)
            {
                sheet.Disk(p.x, p.y, (rx + 0.25f) * scale, (ry + 0.25f) * scale, rim);
                sheet.Disk(p.x, p.y, rx * scale, ry * scale, fill);
            }

            sheet.Disk(x, y + 1.2f * scale, 6.2f * scale, 2.4f * scale, new Color(0.04f, 0.04f, 0.05f, 0.35f));
            Vector2 hip = P(lean * 0.15f, hipShift, 7.2f);
            Vector2 chest = P(lean, hipShift * 0.4f, 13.2f);
            Vector2 shoulder = P(lean * 0.8f, hipShift * 0.2f - step * 0.6f, 15.4f);
            for (int s = -1; s <= 1; s += 2)
            {
                float stride = walking ? s * step : fighting ? s * 1.6f : s * 1.8f;
                float footLift = walking ? Mathf.Max(0f, s * planted) * 3.1f : 0f;
                Vector2 knee = P(1.2f + stride * 0.45f, s * 2.4f + hipShift * 0.3f, 4.1f + footLift * 0.35f);
                Vector2 foot = P(4.2f * stride, s * 2.2f, footLift);
                Limb(hip, knee, 2.6f, clothDeep);
                Limb(knee, foot, 2.2f, bronze);
                sheet.Disk(foot.x, foot.y, 1.7f * scale, 0.9f * scale, charcoal);
            }
            Limb(hip, chest, 5.2f, cloth);
            sheet.Quad(
                P(lean * 0.2f, -4.2f, 14.6f),
                P(lean * 0.2f, 4.2f, 14.6f),
                P(-1.2f, 4.6f, 8.2f),
                P(-1.6f, -4.4f, 8.4f),
                cloth);
            sheet.Quad(
                P(lean * 0.5f, -3.2f, 15.2f),
                P(lean * 0.5f, 0.4f, 15.6f),
                P(lean * 0.1f, 0.2f, 11.4f),
                P(lean * 0.1f, -2.8f, 11.2f),
                friend ? gold : bronze);
            float shieldAngle = fighting ? 0.4f + strike * 0.8f : walking ? 0.15f * step : 0.2f;
            Vector2 shield = P(2.2f + lean * 0.3f, 3.6f, 11.2f + shieldAngle);
            Disk(shield, 4.4f, 5.2f, friend ? cloth : charcoal);
            sheet.Ring(shield.x, shield.y, 3.4f * scale, 4.1f * scale, gold, 0.7f * scale);
            float reach = fighting ? Mathf.Lerp(6f, 14f, strike > 0.55f ? (strike - 0.55f) / 0.45f : 0.15f) : 8f;
            float weaponUp = fighting ? Mathf.Lerp(16f, 8f, strike > 0.55f ? (strike - 0.55f) / 0.45f : 0f) : 18f + step;
            Vector2 arm = shoulder;
            Vector2 wrist = P(reach * 0.45f + lean, -3.6f, weaponUp + 2f);
            Vector2 tip = P(reach + lean, -3.8f, weaponUp);
            Limb(arm, wrist, 2.1f, bronze);
            Limb(wrist, tip, 1.15f, gold);
            if (fighting && strike < 0.12f)
                sheet.Disk(tip.x, tip.y, 3.2f * scale, 3.2f * scale, new Color(1f, 0.86f, 0.45f, 0.85f));
            Vector2 head = P(lean * 0.7f, hipShift * 0.15f, 19.2f);
            Disk(head, 4.6f, 4.8f, friend ? bronze : charcoal);
            sheet.Disk(head.x + dx * 2.1f * scale, head.y - 0.4f * scale, 2.3f * scale, 1.5f * scale, opening);
            if (friend)
            {
                Vector2 crest = P(lean * 0.4f, 0f, 23.4f);
                sheet.Line(head.x, head.y - 3.2f * scale, crest.x, crest.y, gold, 1.3f * scale);
            }
            else
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector2 a = P(lean + 2.4f, s * 1.1f, 20.4f);
                    Vector2 b = P(lean + 3.6f, s * 2.4f, 22.2f);
                    sheet.Line(a.x, a.y, b.x, b.y, ErebosFrame.Hex("#6e2430"), 1.1f * scale);
                }
            }
            if (leader && friend && ErebosFrame.Casting)
            {
                Vector2 crest = P(0f, 0f, 28f);
                sheet.Disk(crest.x, crest.y, 7f * scale, 3f * scale, new Color(1f, 0.84f, 0.4f, 0.9f));
                sheet.Ring(crest.x, crest.y, 8f * scale, 3.4f * scale, gold, 1.2f * scale);
            }
            if (leader) ErebosFrame.Banner(sheet, x - 8f * scale, y - 6f * scale, friend ? ErebosFrame.Hex("#1a4f8c") : ErebosFrame.Hex("#5c1e28"), scale * 0.72f);
        }
    }
}
