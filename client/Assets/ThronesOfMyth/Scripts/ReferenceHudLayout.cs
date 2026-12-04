namespace ThronesOfMyth
{
    // Editable reference-space geometry measured from the supplied 1280x720 frames.
    // Safe-area variants keep the same relative chrome while clearing notches/cutouts.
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
            =>FitCard(x,y,width,height,viewWidth,viewHeight,8,8,82,12);
        public static UiRect FitCard(float x,float y,float width,float height,float viewWidth,float viewHeight,float padL,float padR,float padT,float padB)
        {
            float maxW=System.Math.Max(120,viewWidth-padL-padR);
            float maxH=System.Math.Max(120,viewHeight-padT-padB);
            width=System.Math.Min(width,maxW);height=System.Math.Min(height,maxH);
            // Prefer the lower third so Gather/Attack stays in thumb reach on landscape phones.
            float preferY=System.Math.Max(padT,viewHeight-padB-height-24);
            if(y<preferY*.55f)y=preferY;
            float nx=System.Math.Max(padL,System.Math.Min(viewWidth-width-padR,x));
            float ny=System.Math.Max(padT,System.Math.Min(viewHeight-height-padB,y));
            return new UiRect(nx,ny,width,height);
        }
        public static UiRect FormationIn(float viewWidth,float viewHeight,float padL,float padR,float padT,float padB)
        {
            float x=System.Math.Max(padL+8,127);float y=System.Math.Max(padT+8,15);
            float w=System.Math.Min(1026,viewWidth-x-padR-8);float h=System.Math.Min(692,viewHeight-y-padB-8);
            return new UiRect(x,y,System.Math.Max(320,w),System.Math.Max(280,h));
        }
    }
}
