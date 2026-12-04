using System;
using System.Collections.Generic;
using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class PrototypeClient
    {
        private bool referenceMenu,referenceResources,referenceQuests=true,referenceCityDetails;
        private readonly Color referenceBlue=new Color(.025f,.43f,.64f),referenceGold=new Color(.91f,.72f,.28f),referencePaper=new Color(.95f,.94f,.84f);
        private readonly Dictionary<(int,Color,bool,TextAnchor),GUIStyle> referenceTextStyles=new Dictionary<(int,Color,bool,TextAnchor),GUIStyle>();
        private GUIStyle ReferenceText(int size,Color color,bool bold=false,TextAnchor align=TextAnchor.MiddleLeft)
        {var key=(size,color,bold,align);if(referenceTextStyles.TryGetValue(key,out var cached))return cached;var s=new GUIStyle(theme.Body){fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,alignment=align,padding=new RectOffset(0,0,0,0),wordWrap=true};s.normal.textColor=color;referenceTextStyles[key]=s;return s;}
        private string FitRef(string text,float width,GUIStyle style)=>TextElision.Fit(text??"",width,s=>style.CalcSize(new GUIContent(s)).x);
        private GUIStyle referencePaperStyle,referenceBlueStyle,referenceGoldStyle;
        private void DisposeReferenceHud(){foreach(var s in new[]{referencePaperStyle,referenceBlueStyle,referenceGoldStyle})if(s?.normal.background!=null)Destroy(s.normal.background);referenceTextStyles.Clear();}
        private GUIStyle ReferenceSkin(Color top,Color bottom,Color edge)
        {
            var t=new Texture2D(48,48,TextureFormat.RGBA32,false){name="Original Myth editable UI bevel",hideFlags=HideFlags.HideAndDontSave,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color[48*48];for(int y=0;y<48;y++)for(int x=0;x<48;x++){
                float dx=Mathf.Max(9-x,x-38),dy=Mathf.Max(9-y,y-38);float inside=9-Mathf.Sqrt(Mathf.Max(0,dx)*Mathf.Max(0,dx)+Mathf.Max(0,dy)*Mathf.Max(0,dy));
                var c=Color.Lerp(bottom,top,y/47f);if(inside<3)c=edge;else if(y>42)c=Color.Lerp(c,Color.white,.28f);c.a=Mathf.Clamp01(inside);pixels[y*48+x]=c;}
            t.SetPixels(pixels);t.Apply();return new GUIStyle{normal={background=t},border=new RectOffset(12,12,12,12)};
        }
        private bool ReferenceRound(Rect r,string icon,string hint,bool selected=false)
        {
            theme.Circle(new Rect(r.x+1,r.y+3,r.width,r.height),new Color(.14f,.10f,.03f,.7f));
            theme.Circle(r,referenceGold);theme.Circle(new Rect(r.x+3,r.y+3,r.width-6,r.height-6),new Color(.99f,.94f,.64f));
            theme.Circle(new Rect(r.x+5,r.y+5,r.width-10,r.height-10),referenceBlue);
            theme.Circle(new Rect(r.x+9,r.y+8,r.width-18,r.height-18),selected?new Color(.08f,.63f,.85f):new Color(.03f,.50f,.71f));
            theme.Circle(new Rect(r.x+r.width*.22f,r.y+r.height*.12f,r.width*.56f,r.height*.19f),new Color(.6f,.93f,1,.20f));
            // Painted emblems fill most of the medallion so City/Search/March/Recall stay
            // recognizable when the physical window is phone-sized.
            var emblem=new Rect(r.x+r.width*.18f,r.y+r.height*.18f,r.width*.64f,r.height*.64f);
            if(!theme.PaintedIcon(emblem,icon))theme.Icon(emblem,icon,Color.white);
            theme.Hint(r,hint);return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        private void ReferencePaper(Rect r)
        {if(referencePaperStyle==null)referencePaperStyle=ReferenceSkin(new Color(.98f,.97f,.91f),new Color(.92f,.93f,.81f),new Color(.70f,.73f,.56f));GUI.Box(new Rect(r.x+2,r.y+4,r.width,r.height),GUIContent.none,referencePaperStyle);GUI.Box(r,GUIContent.none,referencePaperStyle);}
        private bool ReferenceButton(Rect r,string label,bool primary=false,bool enabled=true,int textSize=18)
        {
            if(referenceBlueStyle==null)referenceBlueStyle=ReferenceSkin(new Color(.22f,.81f,.96f),new Color(.02f,.49f,.69f),new Color(.18f,.54f,.62f));
            if(referenceGoldStyle==null)referenceGoldStyle=ReferenceSkin(new Color(1,.83f,.08f),new Color(1,.57f,.01f),new Color(.70f,.39f,.04f));
            var old=GUI.enabled;GUI.enabled=old&&enabled;GUI.Box(r,GUIContent.none,primary?referenceGoldStyle:referenceBlueStyle);
            GUI.Label(r,label,ReferenceText(textSize,primary?new Color(.42f,.25f,.03f):new Color(.88f,.99f,1),true,TextAnchor.MiddleCenter));
            bool clicked=GUI.Button(r,GUIContent.none,GUIStyle.none);GUI.enabled=old;return clicked;
        }
        // Drawn and hit-tested from the same rects so the visible chip matches its tap area.
        private Rect ReferenceSwitch=>new Rect(SafeL+12,ViewHeight-SafeB-114,100,100);
        private Rect ReferenceSearch=>new Rect(SafeL+24,ViewHeight-SafeB-215,70,70);
        private Rect ReferenceMenu=>new Rect(ViewWidth-SafeR-88,ViewHeight-SafeB-92,80,80);
        private Rect ReferenceMail=>new Rect(ViewWidth-SafeR-85,ViewHeight-SafeB-184,74,74);
        private Rect ReferenceThumbAction=>new Rect(SafeL+122,ViewHeight-SafeB-114,220,72);
        private Rect ReferenceTopPortrait=>new Rect(SafeL+8,SafeT,85,95);
        private Rect ReferenceResourceStrip=>new Rect(ViewWidth-SafeR-452,SafeT,417,40);
        private Rect ReferenceSearchCardRect=>new Rect(SafeL+120,Mathf.Min(SafeT+80,ViewHeight-SafeB-360),303,234);
        private Rect ReferenceSearchTray=>new Rect(SafeL+156,ViewHeight-SafeB-102,Mathf.Min(968,ContentRight-(SafeL+156)),102);
        private Rect ReferenceSearchBack=>new Rect(SafeL+12,SafeT+2,54,40);
        private Rect ReferenceChatBar=>new Rect(SafeL+112,ViewHeight-SafeB-83,Mathf.Min(690,ContentRight-(SafeL+120)),83);
        private bool ReferenceHudHit(Vector2 p)
        {
            if(referenceExplore)return new Rect(SafeL+8,SafeT,275,102).Contains(p)||new Rect(ViewWidth-SafeR-380,SafeT,380,80).Contains(p);
            if(interfacePage==InterfacePage.City&&referenceCityDetails)return true;
            if(interfacePage==InterfacePage.City&&cityDiorama!=null&&me?.cityBuildings!=null&&me.cityBuildings.Length>0){
                var b=me.cityBuildings[Mathf.Clamp(selectedBuilding,0,me.cityBuildings.Length-1)];var at=cityDiorama.ActionAnchor(CityCanvas,b.id);
                at.x=Mathf.Clamp(at.x,SafeL+335,ViewWidth-SafeR-315);at.y=Mathf.Clamp(at.y,SafeT+330,ViewHeight-SafeB-190);
                if(new Rect(at.x-181,at.y+45,90,90).Contains(p)||new Rect(at.x-48,at.y+67,90,90).Contains(p)||new Rect(at.x+85,at.y+45,90,90).Contains(p))return true;
            }
            if(referenceSearchOpen&&(ReferenceSearchCardRect.Contains(p)||ReferenceSearchTray.Contains(p)||ReferenceSearchBack.Contains(p)))return true;
            if(ReferenceSwitch.Contains(p)||ReferenceSearch.Contains(p)||ReferenceMenu.Contains(p)||ReferenceMail.Contains(p))return true;
            if(ReferenceThumbAction.Contains(p)&&(ReferenceTarget||(ActiveArmy!=null&&ActiveArmy.deployed)))return true;
            if(new Rect(SafeL+8,SafeT,275,102).Contains(p)||new Rect(ViewWidth-SafeR-380,SafeT,380,80).Contains(p)||new Rect(ViewWidth-SafeR-156,SafeT+80,156,185).Contains(p))return true;
            if((referenceQuests&&new Rect(SafeL+10,SafeT+204,192,250).Contains(p))||new Rect(SafeL+10,SafeT+130,190,73).Contains(p))return true;
            if(ReferenceChatBar.Contains(p))return true;
            if(referenceResources&&new Rect(ViewWidth-SafeR-380,SafeT+43,370,180).Contains(p))return true;
            if(referenceMenu&&new Rect(ViewWidth-SafeR-405,ViewHeight-SafeB-483,390,378).Contains(p))return true;
            if(referenceMapList&&new Rect(ViewWidth-SafeR-435,SafeT+92,345,Mathf.Min(440,ViewHeight-SafeT-SafeB-210)).Contains(p))return true;
            if(pendingFindReachable!=null&&new Rect(SafeL+216,ViewHeight-SafeB-129,210,35).Contains(p))return true;
            if(new Rect(ViewWidth-SafeR-96,SafeT+260,90,OwnMarches().Count*74).Contains(p))return true;
            return false;
        }
        private void DrawReferenceTop()
        {
            if(me==null)return;
            float t=SafeT,l=SafeL,r=SafeR;
            MythInterfaceTheme.Fill(new Rect(l+8,t,85,95),referenceBlue);MythInterfaceTheme.Fill(new Rect(l+8,t+93,42,7),referenceBlue);
            theme.Circle(new Rect(l+16,t+3,65,73),referenceGold);theme.Portrait(new Rect(l+20,t+7,57,65),string.IsNullOrEmpty(ActiveArmy?.commanderId)?"captain":ActiveArmy.commanderId,referenceGold);
            var power=new Rect(l+93,t+3,171,38);MythInterfaceTheme.Fill(power,new Color(.88f,.87f,.80f,.94f));theme.Icon(new Rect(l+98,t+12,23,23),"camp",new Color(.45f,.44f,.38f));
            GUI.Label(new Rect(l+126,t+4,125,34),(me.powerBreakdown?.total??0).ToString("N0"),ReferenceText(23,new Color(.24f,.24f,.19f),true,TextAnchor.MiddleCenter));
            if(GUI.Button(new Rect(l+8,t,256,78),GUIContent.none,GUIStyle.none))OpenInterface(InterfacePage.Marches);
            var nameStyle=ReferenceText(14,Color.white,true);GUI.Label(new Rect(l+99,t+47,190,28),FitRef(me.name,190,nameStyle),nameStyle);
            theme.Hint(new Rect(l+8,t,256,100),me.name+" · "+me.ageName+" · Citadel "+me.cityLevel);
            // RoK-style ordinary resource strip: Food, Wood, Stone, Gold. Aether stays in the + panel.
            string[] ids={"food","wood","stone","gold"};float[] widths={104,104,104,104};float x=ViewWidth-r-452;
            for(int i=0;i<4;i++){var chip=new Rect(x,t,widths[i]-4,40);MythInterfaceTheme.Fill(chip,new Color(.13f,.19f,.10f,.8f));if(!theme.PaintedIcon(new Rect(x+2,t+3,34,34),ids[i]))theme.Icon(new Rect(x+2,t+3,34,34),ids[i],new Color(.98f,.88f,.36f));GUI.Label(new Rect(x+38,t,chip.width-40,40),ShortNumber(ResourceValue(ids[i])),ReferenceText(18,Color.white));theme.Hint(chip,ResourceValue(ids[i])+" "+ids[i]);if(GUI.Button(chip,GUIContent.none,GUIStyle.none))OpenInterface(InterfacePage.Inventory);x+=widths[i];}
            if(ReferenceButton(new Rect(ViewWidth-r-35,t+6,29,29),"+"))referenceResources=!referenceResources;
            GUI.Label(new Rect(ViewWidth-r-240,t+46,230,25),me.ageName,ReferenceText(17,Color.black,true,TextAnchor.MiddleRight));
            if(referenceResources){var panel=new Rect(ViewWidth-r-380,t+43,370,180);ReferencePaper(panel);for(int i=0;i<resourceIds.Length;i++){theme.Icon(new Rect(panel.x+12,panel.y+8+i*23,18,18),resourceIds[i],referenceBlue);GUI.Label(new Rect(panel.x+42,panel.y+5+i*23,310,24),resourceNames[i]+"   "+ResourceValue(resourceIds[i]).ToString("N0"),ReferenceText(14,new Color(.23f,.28f,.22f)));}}
        }
        private void ReferenceContinue()
        {var c=CurrentChapter;var t=NextTask(c);if(c?.canClaim==true)Send("chapter-claim",c.id);else if(t?.canClaim==true)Send("journey-claim",t.id);else if(Opening!=null)GuideOpening(Opening);else if(t!=null)GuideObjective(t);else GuidePage(InterfacePage.Campaign);}
        private void DrawReferenceQuests()
        {
            float l=SafeL,t=SafeT;
            if(ReferenceRound(new Rect(l+14,t+130,68,68),"chronicle","Chronicles and objectives"))OpenInterface(InterfacePage.Campaign);
            if(ReferenceButton(new Rect(l+170,t+174,27,29),referenceQuests?"‹":"›"))referenceQuests=!referenceQuests;
            if(!referenceQuests)return;
            var chapter=CurrentChapter;var task=NextTask(chapter);var cue=Opening;
            string title=cue?.Title??task?.title??"Chronicles";
            string hint=cue!=null?OpeningHint(cue):FirstSessionGuide.CampaignContinueHint(task,OwnMarches(),me?.reports);
            var top=new Rect(l+10,t+204,192,90);MythInterfaceTheme.Fill(top,new Color(.07f,.13f,.035f,.80f));
            GUI.Label(new Rect(l+18,t+207,176,35),title,ReferenceText(15,new Color(1,.83f,.18f),true,TextAnchor.UpperLeft));
            GUI.Label(new Rect(l+18,t+244,176,44),hint,ReferenceText(12,Color.white,false,TextAnchor.UpperLeft));theme.Hint(top,hint);
            if(GUI.Button(top,GUIContent.none,GUIStyle.none))ReferenceContinue();
            int n=0;if(chapter?.tasks!=null)foreach(var tsk in chapter.tasks){if(tsk.claimed||tsk==task)continue;var r=new Rect(l+10,t+298+n*76,192,71);MythInterfaceTheme.Fill(r,new Color(.07f,.13f,.035f,.73f));GUI.Label(new Rect(r.x+8,r.y+5,176,30),tsk.title,ReferenceText(14,Color.white,true));GUI.Label(new Rect(r.x+8,r.y+36,176,27),tsk.progress+" / "+tsk.goal+(tsk.canClaim?" · Claim":""),ReferenceText(13,Color.white));if(GUI.Button(r,GUIContent.none,GUIStyle.none)){if(tsk.canClaim)Send("journey-claim",tsk.id);else GuideObjective(tsk);}if(++n==2)break;}
        }
        private void DrawReferenceUtilities()
        {
            if(referenceSearchOpen){DrawReferenceSearch();return;}
            if(ReferenceRound(ReferenceSwitch,interfacePage==InterfacePage.City?"world":"city","City / Kingdom [C]")){if(cityExperience.TargetCity)ExitCity();else BeginCity();}
            if(referenceCityDetails&&interfacePage==InterfacePage.City)return;
            if(ReferenceRound(ReferenceSearch,interfacePage==InterfacePage.City?"builders":"search",interfacePage==InterfacePage.City?"Districts and construction":"Search the kingdom")){if(interfacePage==InterfacePage.City){referenceCityDetails=!referenceCityDetails;}else {worldToolTab=1;referenceSearchOpen=!referenceSearchOpen;}}
            DrawReferenceThumbAction();
            if(ReferenceRound(ReferenceMail,"chronicle","Reports"))OpenInterface(InterfacePage.Reports);
            if(ReferenceRound(ReferenceMenu,"menu","All Myth screens",referenceMenu))referenceMenu=!referenceMenu;
            if(ReferenceRound(new Rect(ViewWidth-SafeR-150,SafeT+83,62,62),"heroes","Commanders"))OpenInterface(InterfacePage.Heroes);
            if(ReferenceRound(new Rect(ViewWidth-SafeR-75,SafeT+83,62,62),"chronicle","Activities"))OpenActivity();
            if(ReferenceRound(new Rect(ViewWidth-SafeR-80,SafeT+181,64,64),"scoutcamp","Scouting"))OpenInterface(InterfacePage.Exploration);
            var chat=ReferenceChatBar;MythInterfaceTheme.Fill(chat,new Color(.04f,.07f,.02f,.64f));
            theme.Icon(new Rect(chat.x+13,chat.y+18,34,32),"chronicle",Color.white);
            var chatStyle=ReferenceText(13,Color.white);float chatW=chat.width-70;
            GUI.Label(new Rect(chat.x+63,chat.y+7,chatW,66),FitRef(kingdomName+" · "+me.name,chatW,chatStyle)+"\n"+(string.IsNullOrEmpty(status)?"The fallen kingdoms await.":status),chatStyle);
            if(GUI.Button(chat,GUIContent.none,GUIStyle.none))OpenInterface(InterfacePage.Chat);
            if(referenceMenu){var r=new Rect(ViewWidth-SafeR-405,ViewHeight-SafeB-432,390,327);ReferencePaper(r);var pages=new[]{InterfacePage.Heroes,InterfacePage.Marches,InterfacePage.Campaign,InterfacePage.Training,InterfacePage.Inventory,InterfacePage.Alliance,InterfacePage.Research,InterfacePage.Exploration,InterfacePage.Reports,InterfacePage.Activity,InterfacePage.Kingdom,InterfacePage.Settings,InterfacePage.Temple,InterfacePage.Forge,InterfacePage.Menu};for(int i=0;i<pages.Length;i++){var b=new Rect(r.x+10+(i%3)*126,r.y+10+(i/3)*62,119,53);if(ReferenceButton(b,GameNavigation.Title(pages[i]),false,true,14)){referenceMenu=false;OpenInterface(pages[i]);}}}
            if(referenceMenu){
                var bar=new Rect(ViewWidth-SafeR-405,ViewHeight-SafeB-483,390,44);ReferencePaper(bar);
                if(ReferenceButton(new Rect(bar.x+6,bar.y+5,117,34),"HOME"))FocusGameplay(me.homeX,me.homeZ);
                if(ReferenceButton(new Rect(bar.x+130,bar.y+5,124,34),"SUPPLY")){PlayerPrefs.SetInt("ThronesOfMyth.supplyReach",SupplyReachShown()?0:1);ApplySupplyReach();}
                if(ReferenceButton(new Rect(bar.x+260,bar.y+5,124,34),"MAP LIST")){referenceMapList=!referenceMapList;referenceMenu=false;}
            }
            if(referenceMapList){var list=new Rect(ViewWidth-SafeR-435,SafeT+92,345,Mathf.Min(440,ViewHeight-SafeT-SafeB-210));ReferencePaper(list);CollectKingdomSearch();
                if(ReferenceButton(new Rect(list.x+8,list.y+8,list.width-16,32),KingdomSearchNames[kingdomSearchCategory]))kingdomSearchCategory=(kingdomSearchCategory+1)%KingdomSearchNames.Length;
                for(int i=0;i<kingdomHits.Count;i++){var h=kingdomHits[i];if(ReferenceButton(new Rect(list.x+8,list.y+47+i*43,list.width-16,38),h.title)){Select(h.id,h.kind);FocusGameplay(h.x,h.z);referenceMapList=false;}}
            }
            if(pendingFindReachable!=null){var b=new Rect(SafeL+216,ViewHeight-SafeB-129,210,35);if(ReferenceButton(b,guideReachableBusy?"CHECKING…":"FIND REACHABLE",false,!processing&&!guideReachableBusy)){referenceMapList=false;GuideObjective(pendingFindReachable);}}
            if(referenceSearchOpen)DrawReferenceSearch();
            var own=OwnMarches();for(int i=0;i<own.Count;i++){var a=own[i];var label=ArmyPresentationState.Label(a);var r=new Rect(ViewWidth-SafeR-80,SafeT+263+i*73,68,68);if(ReferenceRound(r,"army",a.name+" · "+label+" · "+MarchCopy.FieldTroops(a.troops),a.id==activeMarchId)){activeMarchId=a.id;FocusGameplay(a.x,a.z);}if(a.deployed)GUI.Label(new Rect(r.x-57,r.y+47,125,21),label,ReferenceText(11,Color.white,true,TextAnchor.MiddleRight));}
        }
        private static int CargoTotal(ArmyData army)=>army?.cargo==null?0:army.cargo.food+army.cargo.wood+army.cargo.stone+army.cargo.gold+army.cargo.mana;
        private void DrawReferenceThumbAction()
        {
            if(referenceDispatch!=0)return;
            var army=ActiveArmy;
            if(army!=null&&army.deployed&&army.state=="Returning")
            {
                ReferenceButton(ReferenceThumbAction,"RETURNING",false,false,18);
                return;
            }
            bool recallReady=army!=null&&army.deployed&&!processing&&pendingOrder==null&&(ArmyPresentationState.IsGathering(army)||CargoTotal(army)>0||(army.state=="Idle"&&army.recovery<=0));
            if(recallReady&&(ArmyPresentationState.IsGathering(army)||CargoTotal(army)>0||!ReferenceTarget))
            {
                if(ReferenceButton(ReferenceThumbAction,"RECALL",true,true,20))Send(new GameCommand{type="return",marchId=army.id});
                return;
            }
            if(!ReferenceTarget)return;
            var camp=Array.Find(world?.camps??System.Array.Empty<CampData>(),c=>c.id==selectedId);
            var node=Array.Find(world?.nodes??System.Array.Empty<NodeData>(),n=>n.id==selectedId);
            if(camp==null&&node==null)return;
            bool live=camp!=null?camp.health>0&&string.IsNullOrEmpty(camp.lockedReason):node.remaining>0;
            if(ReferenceButton(ReferenceThumbAction,camp!=null?"ATTACK":"GATHER",true,live&&!processing,20))ReferenceOpenDispatch(camp!=null?"attack":"gather",selectedId);
        }
        private bool referenceMapList;
        private int referenceSearchCategory;
        private void DrawReferenceSearch()
        {
            var r=ReferenceSearchCardRect;ReferencePaper(r);
            GUI.Label(new Rect(r.x+28,r.y+28,r.width-56,60),referenceSearchCategory==0?"Find Forsaken on a legal route. Your commander leads the march.":"Find a reachable resource site. Cargo counts when delivered home.",ReferenceText(16,new Color(.28f,.32f,.22f),false,TextAnchor.MiddleCenter));
            int.TryParse(forsakenSearchLevel,out int level);level=Mathf.Max(1,level);
            GUI.Label(new Rect(r.x+40,r.y+82,220,24),referenceSearchCategory==0?"Level: "+level:"Gathering site",ReferenceText(14,new Color(.3f,.33f,.24f)));
            if(ReferenceButton(new Rect(r.x+18,r.y+101,31,31),"−"))level=Mathf.Max(1,level-1);
            level=Mathf.RoundToInt(GUI.HorizontalSlider(new Rect(r.x+57,r.y+108,185,20),level,1,Mathf.Max(1,me.forsaken?.unlocked??1)));
            if(ReferenceButton(new Rect(r.x+254,r.y+101,31,31),"+"))level=Mathf.Min(me.forsaken?.unlocked??1,level+1);
            forsakenSearchLevel=level.ToString();
            GUI.Label(new Rect(r.x+20,r.y+137,263,22),referenceSearchCategory==0?"Unlocked level "+(me.forsaken?.unlocked??1):"Known and last-survey sites",ReferenceText(12,new Color(.43f,.45f,.34f),false,TextAnchor.MiddleCenter));
            bool wait=referenceSearchCategory==0&&(me.forsaken?.searchReadySeconds??0)>0;
            if(ReferenceButton(new Rect(r.x+81,r.y+162,144,54),wait?"Wait "+me.forsaken.searchReadySeconds+"s":"SEARCH",false,!processing&&!wait))
            {referenceSearchOpen=false;if(referenceSearchCategory==0)Send(new GameCommand{type="forsaken-search",count=level});else GuideObjective(new JourneyTask{guide="gather",targetId=new[]{"","food","wood","stone","gold"}[referenceSearchCategory]});}
            var tray=ReferenceSearchTray;MythInterfaceTheme.Fill(tray,new Color(.25f,.31f,.10f,.52f));string[] icons={"camp","food","wood","stone","gold"};
            float slot=Mathf.Min(190,(tray.width-40)/icons.Length);
            for(int i=0;i<icons.Length;i++)if(ReferenceRound(new Rect(tray.x+20+i*slot,ViewHeight-SafeB-110,Mathf.Min(115,slot-8),115),icons[i],i==0?"Forsaken":icons[i],i==referenceSearchCategory))referenceSearchCategory=i;
            if(ReferenceButton(ReferenceSearchBack,"‹"))referenceSearchOpen=false;
        }
        private bool referenceSearchOpen;
        private void DrawReferenceHud(){DrawReferenceTop();DrawReferenceQuests();DrawReferenceUtilities();}
        private void DrawReferenceCityActions()
        {
            if(referenceCityDetails){DrawImmersiveCity();return;}
            selectedBuilding=Mathf.Clamp(selectedBuilding,0,me.cityBuildings.Length-1);var b=me.cityBuildings[selectedBuilding];
            var at=cityDiorama!=null?cityDiorama.ActionAnchor(CityCanvas,b.id):new Vector2(ViewWidth*.5f,ViewHeight*.65f);
            at.x=Mathf.Clamp(at.x,SafeL+335,ViewWidth-SafeR-315);at.y=Mathf.Clamp(at.y,SafeT+330,ViewHeight-SafeB-190);
            var name=new Rect(at.x-132,at.y-160,264,47);MythInterfaceTheme.Fill(name,referenceBlue);GUI.Label(name,b.name+"\nLevel "+b.level,ReferenceText(16,Color.white,true,TextAnchor.MiddleCenter));
            if(ReferenceRound(new Rect(at.x-181,at.y+45,90,90),"research",b.description)){var cue=Opening;if(b.id=="citadel"&&cue?.Number==1)GuideOpening(cue);referenceCityDetails=true;}
            if(ReferenceRound(new Rect(at.x-48,at.y+67,90,90),"builders",b.canUpgrade?"Upgrade "+b.name:b.lockedReason)){if(b.canUpgrade)Send("building-upgrade",b.id);else {status=b.lockedReason;toastUntil=Time.unscaledTime+8;}}
            var dest=CitySelection.Institution(b.id);if(dest!=InterfacePage.City&&ReferenceRound(new Rect(at.x+85,at.y+45,90,90),b.id,"Open "+b.name)){if(b.level>0)OpenInterface(dest);else referenceCityDetails=true;}
        }
    }
}
