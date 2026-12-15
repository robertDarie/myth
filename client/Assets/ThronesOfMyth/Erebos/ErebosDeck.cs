namespace ThronesOfMyth
{
    /// <summary>
    /// Presentation math for the shared bridge texture. The march path is not an input.
    /// Row numbers are pixels from the top of bridge.png (350 by 160).
    /// </summary>
    public static class ErebosDeck
    {
        public const int TexW = 350;
        public const int TexH = 160;
        public const float FarRow = 8f;
        public const float WalkRow = 32f;
        public const float NearRow = 52f;
        public const float LipRow = 48f;
        public const int LipDepth = 14;

        public static float Pixel(float size)
        {
            return size / TexW;
        }

        public static float LocalY(float rowFromTop, float size)
        {
            return (TexH - (rowFromTop + 0.5f)) * Pixel(size);
        }

        public static float LocalX(float column, float size)
        {
            return (column + 0.5f - TexW * 0.5f) * Pixel(size);
        }

        /// <summary>
        /// Child local Y that puts the paving row on the bridge pivot after the parent is scaled.
        /// The parent scale cancels because the target parent-local Y is zero.
        /// </summary>
        public static float ChildOffset(float size)
        {
            return -LocalY(WalkRow, size);
        }

        public static float ParentY(float rowFromTop, float size, float childY, float scaleY)
        {
            return (LocalY(rowFromTop, size) + childY) * scaleY;
        }

        /// <summary>
        /// First texture row of the near lip. The row is measured from the top.
        /// The paving row stays above this when the opaque run is the arch.
        /// </summary>
        public static int FrontStart(int runTop, int runBottom)
        {
            if (runBottom < runTop) return -1;
            int start = runBottom - LipDepth + 1;
            if (start < runTop) start = runTop;
            return start;
        }
    }
}
