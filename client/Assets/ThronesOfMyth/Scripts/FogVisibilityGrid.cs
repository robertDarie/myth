using System;
namespace ThronesOfMyth
{
    // Presentation cache only; server visibility still controls which entities exist.
    // 0 = currently visible, 1 = explored but unseen, 2 = undiscovered.
    public sealed class FogVisibilityGrid
    {
        private bool[] known = new bool[400];
        private bool[] sight = new bool[400];
        private byte[] sectors = new byte[400];
        public int Width { get; private set; } = 20;
        private bool initialized;
        public bool Update(ExplorationData data)
        {
            if (data == null) return false;
            int width = data.width > 0 ? data.width : 20;
            if (width < 1 || width > 256) return false;
            if (Width != width) { Width = width; known = new bool[width * width]; sight = new bool[width * width]; sectors = new byte[width * width]; initialized = false; }
            Array.Clear(known, 0, known.Length);
            Array.Clear(sight, 0, sight.Length);
            if (data.explored != null) foreach (int index in data.explored) if ((uint)index < (uint)known.Length) known[index] = true;
            if (data.visible != null) foreach (int index in data.visible) if ((uint)index < (uint)sight.Length) sight[index] = true;
            bool changed = !initialized;
            for (int i = 0; i < known.Length; i++)
            {
                byte next = sight[i] ? (byte)0 : known[i] ? (byte)1 : (byte)2;
                if (next != sectors[i]) changed = true;
                sectors[i] = next;
            }
            initialized = true; return changed;
        }
        public float Opacity(int x, int z)
        {
            byte state = sectors[Math.Max(0, Math.Min(Width - 1, z)) * Width + Math.Max(0, Math.Min(Width - 1, x))];
            return state == 0 ? 0f : state == 1 ? 0.42f : 1f;
        }
        public byte State(int x, int z)
        {
            return sectors[Math.Max(0, Math.Min(Width - 1, z)) * Width + Math.Max(0, Math.Min(Width - 1, x))];
        }
        public void Reset()
        {
            initialized = false;
            Array.Clear(known, 0, known.Length);
            Array.Clear(sight, 0, sight.Length);
            // Cleared sectors must read as undiscovered (2), not visible (0).
            for (int i = 0; i < sectors.Length; i++) sectors[i] = 2;
        }
    }
}
