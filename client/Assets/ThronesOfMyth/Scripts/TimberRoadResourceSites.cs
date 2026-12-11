using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Painted-mode resource site bases + capacity-% stock props (Encore atlases 13–14).
    /// Presentation only — uses ResourceSiteVisual.Observe; never invents quantities.
    /// </summary>
    public static class TimberRoadResourceSites
    {
        private static readonly string[] Keys = { "food", "stone", "gold", "mana" };
        private static readonly string[] Bases = { "Granary", "Quarry", "Mine", "Spring" };
        private static readonly string[] Props = { "Wheat", "Limestone", "Gold", "Crystals" };

        // Anchors from Encore manifest.json — [centreX, contactY, width] in 627px cell.
        private static readonly float[][][] Anchors =
        {
            new[] { new[] { 248f, 401f, 67f }, new[] { 405f, 413f, 67f }, new[] { 181f, 466f, 74f }, new[] { 344f, 482f, 74f } },
            new[] { new[] { 260f, 322f, 87f }, new[] { 382f, 319f, 87f }, new[] { 191f, 465f, 99f }, new[] { 321f, 470f, 99f } },
            new[] { new[] { 100f, 436f, 73f }, new[] { 432f, 382f, 62f }, new[] { 205f, 482f, 82f }, new[] { 339f, 482f, 82f } },
            new[] { new[] { 259f, 377f, 65f }, new[] { 366f, 382f, 65f }, new[] { 225f, 425f, 72f }, new[] { 332f, 437f, 76f } }
        };

        public static bool TryPaint(Transform root, string resource)
        {
            if (!TimberRoadPresentation.Enabled || root == null) return false;
            int index = System.Array.IndexOf(Keys, resource);
            if (index < 0) return false;
            if (!TimberRoadSprites.Available(Bases[index])) return false;

            const float baseHeight = 2.85f;
            TimberRoadSprites.Place(root, Bases[index], Vector3.zero, baseHeight, 0f, 0.9f);

            var visual = root.gameObject.GetComponent<ResourceSiteVisual>();
            if (visual == null) visual = root.gameObject.AddComponent<ResourceSiteVisual>();
            visual.stock = new Transform[4];

            bool propOk = TimberRoadSprites.Available(Props[index]);
            for (int section = 0; section < 4; section++)
            {
                var group = new GameObject("Remaining stock · " + section).transform;
                group.SetParent(root, false);
                visual.stock[section] = group;
                var a = Anchors[index][section];
                // Top-left cell → local XZ under billboard (Y up). Contact stays on ground plane.
                float lx = (a[0] / 627f - 0.5f) * 2.6f;
                float lz = (0.55f - a[1] / 627f) * 2.2f;
                group.localPosition = new Vector3(lx, 0f, lz);
                if (!propOk) continue;
                float propHeight = Mathf.Clamp(a[2] / 627f * baseHeight * 1.15f, 0.45f, 1.15f);
                // Stock props sit on the base plate — no extra contact disc (those read as dark bars).
                TimberRoadSprites.Place(group, Props[index], Vector3.zero, propHeight, (section * 11f) % 16f - 8f, 0f);
            }
            return true;
        }
    }
}
