namespace ThronesOfMyth
{
    // Input geometry only: a drag or pinch must never become a selection/order on release.
    public sealed class MapPointerGesture
    {
        private bool held;private float x,y;
        public bool Dragging {get;private set;}
        public bool Pinched {get;private set;}
        public void Down(float px,float py){held=true;Dragging=false;Pinched=false;x=px;y=py;}
        public bool Move(float px,float py,float tolerance){if(held&&((px-x)*(px-x)+(py-y)*(py-y)>tolerance*tolerance))Dragging=true;return held&&Dragging;}
        public void MarkPinch(){if(held){Pinched=true;Dragging=true;}}
        public bool Up(){bool click=held&&!Dragging&&!Pinched;Cancel();return click;}
        public void Cancel(){held=false;Dragging=false;Pinched=false;}
    }
}
