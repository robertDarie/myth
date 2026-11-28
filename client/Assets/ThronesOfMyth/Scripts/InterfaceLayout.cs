using System;
namespace ThronesOfMyth
{
    public static class InterfaceLayout
    {
        public static float FormationRosterWidth(float available)=>Math.Min(286,Math.Max(220,available*.27f));
        public static float TroopTitleWidth(float rowWidth)=>Math.Max(1,rowWidth-74);
        public const float TroopRowHeight=104,TroopRowStep=110;
        // Stable tree cells. Newly introduced technologies must not overlap an authored cell.
        public static int ResearchSlot(string id,int fallbackIndex)
        {
            switch(id)
            {
                case "harvest":return 0;case "masonry":return 1;case "stores":return 2;case "writing":return 4;
                case "logistics":return 6;case "march":return 7;case "caravan":return 8;case "drill":return 9;
                case "vitality":return 10;case "beastlore":return 11;case "veterans":return 12;
                case "veilreading":return 13;case "columns":return 15;case "bulwarks":return 16;case "titanhost":return 17;
                case "drills":return 18;case "mercy":return 19;default:return 21+Math.Max(0,fallbackIndex);
            }
        }
        public static float Scale(float width,float height,float preference)=>Math.Min(Math.Min(width/(width<1280?1440f:1600f),height/900f)*preference,Math.Min(width/1280f,height/720f));
        public static void CommanderWindow(float screenW,float screenH,float preference,out float innerW,out float innerH)
        {
            float scale=Scale(screenW,screenH,preference);float viewW=screenW/scale,viewH=screenH/scale;
            float winW=Math.Min(1320f,viewW-72f),winH=viewH-204f;innerW=winW-40f;innerH=winH-90f;
        }
        public static bool ShowItem(InventoryItem item,string category,bool catalogue)=>item!=null&&(catalogue||item.count>0)&&(string.IsNullOrEmpty(category)||item.category==category);

        // World-map HUD tokens. Keep drawers on these helpers so resolutions share one chrome.
        public const float HudHeight=68,Gutter=10,ChromeX=12,QuestWidth=236,RailWidth=228,RailRightInset=12;
        public const float MarchHeaderH=22,MarchRowH=52,LockedSummaryH=36,ToolTabH=30,ToolBodyMinH=120;
        public const float BottomNavH=84,FloorControlsH=100,MinimapChrome=36;
        public const float ActivityTop=HudHeight+4,QuestTop=HudHeight+36;
        public static float RailX(float viewWidth)=>viewWidth-RailWidth-RailRightInset;
        public static float PlayfieldLeft=>ChromeX+QuestWidth+Gutter;
        public static float PlayfieldRightInset=>RailWidth+RailRightInset+Gutter;
        public static float PlayfieldTop=>HudHeight+8;
        public static float PlayfieldBottomInset=>FloorControlsH;
        public static UiRect Playfield(float viewWidth,float viewHeight)=>new UiRect(PlayfieldLeft,PlayfieldTop,Math.Max(0,viewWidth-PlayfieldLeft-PlayfieldRightInset),Math.Max(0,viewHeight-PlayfieldTop-PlayfieldBottomInset));

        public static UiRect ProfileRect=>new UiRect(ChromeX,10,200,48);
        public static UiRect ResourceStrip(float viewWidth)
        {
            float left=ProfileRect.XMax+Gutter,right=viewWidth-160;
            return new UiRect(left,14,Math.Max(120,right-left),28);
        }
        public static UiRect EnergyStrip(float viewWidth)
        {
            float left=ProfileRect.XMax+Gutter,right=viewWidth-160;
            return new UiRect(left,44,Math.Max(120,right-left),18);
        }
        public static UiRect ActivityRect=>new UiRect(ChromeX,ActivityTop,QuestWidth,26);
        public static UiRect QuestCard(bool tall)=>new UiRect(ChromeX,QuestTop,QuestWidth,tall?118:96);
        public static float QuestBottom(bool tall)=>QuestCard(tall).YMax;

        public static int VisibleMarchRows(int unlockedSlots,int ownedCount)=>Math.Max(0,Math.Min(Math.Max(unlockedSlots,ownedCount),5));
        public static bool ShowLockedSummary(int unlockedSlots)=>unlockedSlots<5;
        public static UiRect RightRail(float viewWidth,float viewHeight)
        {
            float top=PlayfieldTop,bottom=viewHeight-BottomNavH-MinimapHeight(viewHeight)-8;
            return new UiRect(RailX(viewWidth),top,RailWidth,Math.Max(80,bottom-top));
        }
        public static UiRect MarchHeader(float viewWidth)=>new UiRect(RailX(viewWidth),PlayfieldTop,RailWidth,MarchHeaderH);
        public static UiRect MarchSlot(float viewWidth,int index)=>new UiRect(RailX(viewWidth),PlayfieldTop+MarchHeaderH+index*MarchRowH,RailWidth,MarchRowH-4);
        public static UiRect LockedSummary(float viewWidth,int visibleRows)=>new UiRect(RailX(viewWidth),PlayfieldTop+MarchHeaderH+visibleRows*MarchRowH,RailWidth,LockedSummaryH);
        public static float ToolTop(float viewWidth,int visibleRows,bool lockedSummary)
        {
            float y=PlayfieldTop+MarchHeaderH+visibleRows*MarchRowH;
            if(lockedSummary)y+=LockedSummaryH+4;
            else y+=4;
            return y;
        }
        public static UiRect ToolTabs(float viewWidth,float toolTop)=>new UiRect(RailX(viewWidth),toolTop,RailWidth,ToolTabH);
        public static UiRect ToolBody(float viewWidth,float viewHeight,float toolTop)
        {
            float y=toolTop+ToolTabH+4;
            float bottom=viewHeight-BottomNavH-MinimapHeight(viewHeight)-12;
            return new UiRect(RailX(viewWidth),y,RailWidth,Math.Max(ToolBodyMinH,bottom-y));
        }
        public static UiRect Minimap(float viewWidth,float viewHeight)
        {
            float h=MinimapHeight(viewHeight);
            return new UiRect(RailX(viewWidth),viewHeight-BottomNavH-h-4,RailWidth,h);
        }

        // Legacy names used by existing drawers / contracts.
        public const float RailWidthCompat=RailWidth;
        public static float MarchTop=>PlayfieldTop+MarchHeaderH;
        public static float MarchStep=>MarchRowH;
        public static float ContextHeight(bool pass)=>pass?260:112;
        public static float ContextDescriptionHeight(bool pass)=>pass?148:20;
        public static float ContextHealthY(bool pass)=>ContextHeight(pass)-52;
        public static float ContextActionY(bool pass)=>ContextHeight(pass)-40;
        public static float MarchOrdersTop(float viewHeight,bool pass)=>viewHeight-90-ContextHeight(pass)-56;
        public const float ChromeWidth=QuestWidth;
        public static void Dock(float viewWidth,float viewHeight,bool pass,bool collapsed,bool deployed,out UiRect selection,out UiRect orders)
        {
            float bottom=viewHeight-FloorControlsH-8f,ordersH=deployed?42f:0f,gap=deployed?6f:0f,selH=collapsed?40f:ContextHeight(pass);
            float y=bottom-(selH+gap+ordersH);
            selection=new UiRect(ChromeX,y+ordersH+gap,ChromeWidth,selH);
            orders=new UiRect(ChromeX,y,deployed?ChromeWidth:0f,ordersH);
        }
        public static bool SelectionFits(float viewWidth,float viewHeight,bool pass,bool collapsed,bool deployed)
        {
            Dock(viewWidth,viewHeight,pass,collapsed,deployed,out var selection,out var orders);
            var quest=QuestCard(true);
            var floor=new UiRect(0,viewHeight-FloorControlsH,420,FloorControlsH);
            var play=Playfield(viewWidth,viewHeight);
            if(selection.Overlaps(quest)||selection.Overlaps(floor)||selection.Overlaps(play))return false;
            if(deployed&&(orders.Overlaps(quest)||orders.Overlaps(floor)||orders.Overlaps(selection)||orders.Overlaps(play)))return false;
            return selection.W>0&&selection.H>0;
        }
        public static UiRect ActionButton(UiRect card,bool pass,bool collapsed)=>collapsed?new UiRect(card.X+card.W-118,card.Y+4,86,30):new UiRect(card.X+10,card.Y+ContextActionY(pass),card.W-20,30);
        public static bool ContainsCard(UiRect card,UiRect inner)=>card.Contains(inner.X+1,inner.Y+1)&&card.Contains(inner.XMax-1,inner.YMax-1);
        public static float MinimapHeight(float viewHeight)=>viewHeight<800?120:140;
        public static int TabColumns(float logicalWidth,int count)=>Math.Max(1,Math.Min(count,(int)(logicalWidth/150)));
        // Keep a readable cell. Extra items wrap instead of crushing a label onto two clipped lines.
        public static int FlowColumns(float width,int count,float minimum)
        {
            if(count<1)return 1;
            int fit=(int)Math.Floor(Math.Max(0,width)/Math.Max(1,minimum));
            return Math.Max(1,Math.Min(count,fit));
        }
        public static string Duration(float seconds)
        {int s=Math.Max(0,(int)Math.Ceiling(seconds));return s>=3600?(s/3600)+"h "+(s%3600/60)+"m":s>=60?(s/60)+"m "+(s%60)+"s":s+"s";}
        public static float Countdown(float observed,float elapsed)=>Math.Max(0,observed-Math.Max(0,Math.Min(elapsed,3)));
        public static string ResourceHint(string id)=>id=="aether"?"Earned premium Aether · summon and item options":id=="sigil"?"Oracle Sigils · used at the Temple of Echoes":id=="mana"?"Mana · ordinary resource for mythic development and research":"Available city stockpile · alliance transfers at the Market";
    }
    public struct UiRect
    {
        public float X,Y,W,H;
        public UiRect(float x,float y,float w,float h){X=x;Y=y;W=w;H=h;}
        public float XMax=>X+W;public float YMax=>Y+H;
        public bool Contains(float x,float y)=>x>=X&&y>=Y&&x<XMax&&y<YMax;
        public bool Overlaps(UiRect o)=>W>0&&H>0&&o.W>0&&o.H>0&&X<o.XMax&&XMax>o.X&&Y<o.YMax&&YMax>o.Y;
    }
    public static class MarchClick
    {
        public static bool IssuesOrder(bool busy,bool authorized,bool sameTarget)=>!busy&&authorized&&sameTarget;
    }
}
