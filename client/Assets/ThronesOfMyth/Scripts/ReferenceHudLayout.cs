namespace ThronesOfMyth
{
    // Editable reference-space geometry measured from the supplied 1280x720 frames.
    public static class ReferenceHudLayout
    {
        public static float Scale(float width,float height)=>System.Math.Min(width/1280f,height/720f);
        public static UiRect Switch=>new UiRect(12,606,100,100);
        public static UiRect Search=>new UiRect(24,505,70,70);
        public static UiRect Menu=>new UiRect(1192,628,80,80);
        public static UiRect Mail=>new UiRect(1195,536,74,74);
        public static UiRect Quest=>new UiRect(10,204,192,250);
        public static UiRect Formation=>new UiRect(127,15,1026,692);
        public static UiRect SearchCard=>new UiRect(120,309,303,234);
        public static UiRect DispatchRail=>new UiRect(1150,5,125,704);
        public static UiRect FitCard(float x,float y,float width,float height,float viewWidth,float viewHeight)
            =>new UiRect(System.Math.Max(8,System.Math.Min(viewWidth-width-8,x)),System.Math.Max(82,System.Math.Min(viewHeight-height-12,y)),width,height);
    }
}
