using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThronesOfMyth
{
    // Painted HUD emblems built from Myth brushwork and original colors so phone-scale
    // chips read as food, timber, stone and gold instead of circle/line glyphs.
    public sealed class MythHudIcons : IDisposable
    {
        private readonly Dictionary<string, Texture2D> painted = new Dictionary<string, Texture2D>();
        private Texture2D brush;
        private Color32[] brushPixels;
        private int brushW, brushH;
        private static readonly HashSet<string> Keys = new HashSet<string>(StringComparer.Ordinal)
        {
            "food","wood","stone","gold","city","world","search","march","recall","builders","camp","aether","mana","menu","heroes","army","chronicle","scoutcamp"
        };
        public bool TryDraw(Rect rect, string id)
        {
            if (string.IsNullOrEmpty(id) || !Keys.Contains(id)) return false;
            if (!painted.TryGetValue(id, out var texture))
            {
                texture = Paint(id);
                if (texture == null) return false;
                painted[id] = texture;
            }
            GUI.DrawTexture(rect, texture, ScaleMode.ScaleToFit, true);
            return true;
        }
        private Texture2D Paint(string id)
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Myth HUD " + id,
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            EnsureBrush();
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (size - 1f), v = y / (size - 1f);
                float dx = u - .5f, dy = v - .5f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                // Harder disc edge so phone-scale chips keep a crisp silhouette.
                float edge = Mathf.Clamp01((.47f - r) * size * 1.6f);
                if (edge <= 0) { pixels[y * size + x] = new Color32(0, 0, 0, 0); continue; }
                Color plate = Plate(id);
                Color mark = Emblem(id, u, v, dx, dy, r);
                float grain = Brush(u * 3.1f + id.GetHashCode() * .01f, v * 2.7f);
                Color baseColor = Color.Lerp(plate, mark, mark.a);
                baseColor = Color.Lerp(baseColor, baseColor * (0.88f + grain * 0.28f), 0.4f);
                baseColor.a = edge;
                pixels[y * size + x] = (Color32)baseColor;
            }
            // Rim light for metal/wood readability under 40 px.
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int i = y * size + x;
                if (pixels[i].a == 0) continue;
                float u = x / (size - 1f), v = y / (size - 1f);
                float lift = Mathf.Clamp01((.55f - Vector2.Distance(new Vector2(u, v), new Vector2(.38f, .34f))) * 1.4f) * .18f;
                pixels[i] = (Color32)((Color)pixels[i] + new Color(lift, lift * .92f, lift * .75f, 0));
            }
            tex.SetPixels32(pixels); tex.Apply(false, true);
            return tex;
        }
        private static Color Plate(string id)
        {
            // Timber Road review keeps the same emblems with a quieter bronze plate.
            bool timber = TimberRoadPresentation.Enabled;
            switch (id)
            {
                case "food": return timber ? new Color(.30f, .20f, .08f, 1) : new Color(.28f, .18f, .05f, 1);
                case "wood": return timber ? new Color(.20f, .13f, .07f, 1) : new Color(.16f, .10f, .05f, 1);
                case "stone": return timber ? new Color(.22f, .22f, .22f, 1) : new Color(.18f, .19f, .20f, 1);
                case "gold": return timber ? new Color(.34f, .22f, .08f, 1) : new Color(.32f, .18f, .04f, 1);
                case "city": case "builders": return new Color(.08f, .22f, .34f, 1);
                case "world": return new Color(.08f, .2f, .28f, 1);
                case "search": return new Color(.06f, .18f, .28f, 1);
                case "march": case "army": case "heroes": return new Color(.22f, .12f, .05f, 1);
                case "recall": return new Color(.06f, .22f, .18f, 1);
                default: return new Color(.08f, .14f, .2f, 1);
            }
        }
        private Color Emblem(string id, float u, float v, float dx, float dy, float r)
        {
            switch (id)
            {
                case "food":
                {
                    // Tall wheat sheaf: stalk + five grain heads that stay readable at 32 px.
                    float cover = 0;
                    if (Mathf.Abs(dx) < .045f && v > .34f && v < .86f) cover = 1;
                    for (int i = -2; i <= 2; i++)
                    {
                        float hx = dx - i * .075f, hy = v - (.30f + Mathf.Abs(i) * .035f);
                        if (hx * hx / .004f + hy * hy / .012f < 1f) cover = 1;
                    }
                    var c = new Color(.98f, .82f, .28f, cover);
                    return c;
                }
                case "wood":
                {
                    // Three stacked timber rounds.
                    float cover = 0;
                    for (int i = 0; i < 3; i++)
                    {
                        float cx = dx, cy = v - (.34f + i * .16f);
                        float rr = cx * cx / .045f + cy * cy / .012f;
                        if (rr < 1f) cover = 1;
                        if (Mathf.Abs(Mathf.Sqrt(cx * cx + cy * cy * 3.2f) - .12f) < .025f) cover = 1;
                    }
                    return new Color(.78f, .52f, .26f, cover);
                }
                case "stone":
                {
                    float cover = 0;
                    if (Mathf.Abs(dx + .08f) < .16f && Mathf.Abs(v - .40f) < .10f) cover = 1;
                    if (Mathf.Abs(dx - .10f) < .17f && Mathf.Abs(v - .60f) < .11f) cover = 1;
                    if (Mathf.Abs(dx) < .12f && Mathf.Abs(v - .78f) < .07f) cover = 1;
                    return new Color(.86f, .86f, .80f, cover);
                }
                case "gold":
                {
                    float cover = 0;
                    for (int i = 0; i < 3; i++)
                    {
                        float cx = dx - (i - 1) * .09f, cy = v - (.36f + i * .12f);
                        if (cx * cx / .018f + cy * cy / .010f < 1f) cover = 1;
                    }
                    return new Color(1f, .88f, .28f, cover);
                }
                case "city": case "builders":
                {
                    float cover = 0;
                    if (v > .28f && v < .46f && Mathf.Abs(dx) < (.42f - (v - .28f))) cover = 1;
                    for (int i = -1; i <= 1; i++) if (Mathf.Abs(dx - i * .14f) < .04f && v > .46f && v < .78f) cover = 1;
                    if (v > .76f && v < .86f && Mathf.Abs(dx) < .34f) cover = 1;
                    return new Color(.95f, .92f, .78f, cover);
                }
                case "world":
                {
                    float land = Mathf.PerlinNoise(u * 4.2f + 2f, v * 3.6f + 1f);
                    float cover = land > .48f ? 1 : 0;
                    return new Color(.55f, .72f, .34f, cover);
                }
                case "search":
                {
                    float lens = Mathf.Abs(Mathf.Sqrt((dx + .05f) * (dx + .05f) + (dy + .05f) * (dy + .05f)) - .16f);
                    float cover = lens < .045f ? 1 : 0;
                    float hx = dx - .16f, hy = dy - .16f;
                    if (hx > 0 && hy > 0 && Mathf.Abs(hx - hy) < .055f && hx < .28f) cover = 1;
                    return new Color(.95f, .97f, 1f, cover);
                }
                case "heroes":
                {
                    // A helmet and cheek guards remain distinct from the march banners.
                    bool helmet = dx * dx / .042f + (v - .56f) * (v - .56f) / .053f < 1f;
                    bool cheeks = Mathf.Abs(dx) > .10f && Mathf.Abs(dx) < .20f && v > .23f && v < .52f;
                    bool crest = Mathf.Abs(dx) < .055f && v > .74f && v < .88f;
                    if (crest) return new Color(.70f,.32f,.22f,1);
                    if (helmet && Mathf.Abs(dx) < .16f && v > .48f && v < .53f) return new Color(.10f,.18f,.21f,1);
                    return new Color(.91f,.74f,.43f,helmet || cheeks ? 1 : 0);
                }
                case "march": case "army":
                {
                    float cover = 0;
                    if (Mathf.Abs(dx) < .035f && v > .22f && v < .82f) cover = 1;
                    if (dx > .03f && dx < .28f && v > .22f && v < .48f - dx * .4f) cover = 1;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float sx = dx - s * .16f;
                        if (Mathf.Abs(sx) < .03f && v > .3f && v < .8f) cover = 1;
                        if (Mathf.Abs(sx) < .08f && v > .22f && v < .34f) cover = 1;
                    }
                    return new Color(.98f, .82f, .34f, cover);
                }
                case "recall":
                {
                    float cover = 0;
                    if (dx * dx / .03f + (v - .62f) * (v - .62f) / .018f < 1f) cover = 1;
                    if (v > .2f && v < .55f && Mathf.Abs(dx) < .05f) cover = 1;
                    if (v > .2f && v < .38f && Mathf.Abs(dx) < (.22f - (v - .2f))) cover = 1;
                    return new Color(.55f, .92f, .74f, cover);
                }
                case "camp":
                {
                    float cover = (v > .35f && v < .78f && Mathf.Abs(dx) < (.28f - (v - .35f) * .35f)) ? 1 : 0;
                    if (Mathf.Abs(Mathf.Abs(dx) - Mathf.Abs(v - .45f)) < .04f && r < .28f) cover = 1;
                    return new Color(.95f, .58f, .28f, cover);
                }
                case "aether": case "mana":
                {
                    float cover = r < .28f ? 1 : 0;
                    return new Color(.98f, .34f, .42f, cover);
                }
                case "menu":
                {
                    float cover = 0;
                    for (int i = 0; i < 3; i++) if (Mathf.Abs(v - (.34f + i * .16f)) < .045f && Mathf.Abs(dx) < .22f) cover = 1;
                    return new Color(1f, 1f, 1f, cover);
                }
                case "chronicle":
                {
                    bool page = Mathf.Abs(dx) < .27f && v > .20f + Mathf.Abs(dx)*.15f && v < .81f - Mathf.Abs(dx)*.12f;
                    if (!page) return Color.clear;
                    if (Mathf.Abs(dx) < .025f) return new Color(.71f,.49f,.24f,1);
                    for (int line=0;line<3;line++)
                        if (Mathf.Abs(v-(.38f+line*.12f))<.018f && Mathf.Abs(dx)>.065f && Mathf.Abs(dx)<.215f)
                            return new Color(.21f,.30f,.32f,1);
                    return new Color(.95f,.90f,.72f,1);
                }
                case "scoutcamp":
                {
                    bool posts = Mathf.Abs(Mathf.Abs(dx)-.14f)<.035f && v>.22f && v<.64f;
                    bool platform = Mathf.Abs(dx)<.23f && (Mathf.Abs(v-.32f)<.035f || Mathf.Abs(v-.63f)<.035f);
                    bool roof = v>.68f && v<.87f && Mathf.Abs(dx)<(.90f-v)*1.25f;
                    return new Color(.93f,.77f,.46f,posts || platform || roof ? 1 : 0);
                }
                default:
                    return new Color(MythInterfaceTheme.Gold.r, MythInterfaceTheme.Gold.g, MythInterfaceTheme.Gold.b, r < .3f ? 1 : 0);
            }
        }
        private void EnsureBrush()
        {
            if (brush != null) return;
            brush = Resources.Load<Texture2D>("Art/MythBrushwork");
            if (brush != null && brush.isReadable)
            {
                brushPixels = brush.GetPixels32();
                brushW = brush.width; brushH = brush.height;
            }
        }
        private float Brush(float u, float v)
        {
            if (brushPixels == null || brushW < 2) return Mathf.PerlinNoise(u, v);
            int x = Mathf.Clamp(Mathf.FloorToInt((u - Mathf.Floor(u)) * (brushW - 1)), 0, brushW - 1);
            int y = Mathf.Clamp(Mathf.FloorToInt((v - Mathf.Floor(v)) * (brushH - 1)), 0, brushH - 1);
            var c = brushPixels[y * brushW + x];
            return (c.r + c.g + c.b) / (3f * 255f);
        }
        public void Dispose()
        {
            foreach (var texture in painted.Values) UnityEngine.Object.Destroy(texture);
            painted.Clear(); brushPixels = null; brush = null;
        }
    }
}
