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
            if(icon=="menu")for(int i=0;i<3;i++){theme.Circle(new Rect(r.x+r.width*.24f,r.y+r.height*(.30f+i*.17f),6,6),Color.white);MythInterfaceTheme.Fill(new Rect(r.x+r.width*.40f,r.y+r.height*(.30f+i*.17f),r.width*.34f,6),Color.white);}
            else if(icon=="world"){
                var c=r.center;float u=r.width/100f;MythInterfaceTheme.Line(new Vector2(c.x-25*u,c.y-24*u),new Vector2(c.x-25*u,c.y+24*u),3*u,Color.white);MythInterfaceTheme.Line(new Vector2(c.x-25*u,c.y-24*u),new Vector2(c.x-8*u,c.y-16*u),3*u,Color.white);MythInterfaceTheme.Line(new Vector2(c.x-8*u,c.y-16*u),new Vector2(c.x+10*u,c.y-24*u),3*u,Color.white);MythInterfaceTheme.Line(new Vector2(c.x+10*u,c.y-24*u),new Vector2(c.x+27*u,c.y-15*u),3*u,Color.white);MythInterfaceTheme.Line(new Vector2(c.x+27*u,c.y-15*u),new Vector2(c.x+27*u,c.y+29*u),3*u,Color.white);for(int i=0;i<3;i++)MythInterfaceTheme.Line(new Vector2(c.x+(-25+i*17)*u,c.y+24*u),new Vector2(c.x+(-8+i*17)*u,c.y+30*u),3*u,Color.white);MythInterfaceTheme.Line(new Vector2(c.x-8*u,c.y-16*u),new Vector2(c.x-8*u,c.y+30*u),3*u,Color.white);theme.Icon(new Rect(c.x,c.y-18*u,24*u,29*u),"scoutcamp",Color.white);}
            else if(icon=="search"){var a=new Rect(r.x+r.width*.24f,r.y+r.height*.22f,r.width*.40f,r.height*.40f);theme.Circle(a,Color.white);theme.Circle(new Rect(a.x+3,a.y+3,a.width-6,a.height-6),referenceBlue);MythInterfaceTheme.Line(new Vector2(r.x+r.width*.59f,r.y+r.height*.57f),new Vector2(r.x+r.width*.78f,r.y+r.height*.77f),4,Color.white);}
            else theme.Icon(new Rect(r.x+r.width*.25f,r.y+r.height*.23f,r.width*.50f,r.height*.50f),icon,Color.white);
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
        private Rect ReferenceSwitch=>new Rect(12,ViewHeight-114,100,100);
        private Rect ReferenceSearch=>new Rect(24,ViewHeight-215,70,70);
        private Rect ReferenceMenu=>new Rect(ViewWidth-88,ViewHeight-92,80,80);
        private Rect ReferenceMail=>new Rect(ViewWidth-85,ViewHeight-184,74,74);
        private bool ReferenceHudHit(Vector2 p)
        {
            if(referenceExplore)return new Rect(8,0,275,102).Contains(p)||new Rect(ViewWidth-380,0,380,80).Contains(p);
            if(interfacePage==InterfacePage.City&&referenceCityDetails)return true;
            if(interfacePage==InterfacePage.City&&cityDiorama!=null&&me?.cityBuildings!=null&&me.cityBuildings.Length>0){
                var b=me.cityBuildings[Mathf.Clamp(selectedBuilding,0,me.cityBuildings.Length-1)];var at=cityDiorama.ActionAnchor(CityCanvas,b.id);
                at.x=Mathf.Clamp(at.x,335,ViewWidth-315);at.y=Mathf.Clamp(at.y,330,ViewHeight-190);
                if(new Rect(at.x-181,at.y+45,90,90).Contains(p)||new Rect(at.x-48,at.y+67,90,90).Contains(p)||new Rect(at.x+85,at.y+45,90,90).Contains(p))return true;
            }
            if(referenceSearchOpen&&(U(ReferenceHudLayout.SearchCard).Contains(p)||new Rect(156,ViewHeight-111,968,111).Contains(p)||new Rect(12,2,54,40).Contains(p)))return true;
            if(ReferenceSwitch.Contains(p)||ReferenceSearch.Contains(p)||ReferenceMenu.Contains(p)||ReferenceMail.Contains(p))return true;
            if(new Rect(8,0,275,102).Contains(p)||new Rect(ViewWidth-380,0,380,80).Contains(p)||new Rect(ViewWidth-156,80,156,185).Contains(p))return true;
            if(referenceQuests&&U(ReferenceHudLayout.Quest).Contains(p)||new Rect(10,130,190,73).Contains(p))return true;
            if(new Rect(110,ViewHeight-83,740,83).Contains(p))return true;
            if(referenceResources&&new Rect(ViewWidth-380,43,370,180).Contains(p))return true;
            if(referenceMenu&&new Rect(ViewWidth-405,ViewHeight-483,390,378).Contains(p))return true;
            if(referenceMapList&&new Rect(ViewWidth-435,92,345,Mathf.Min(440,ViewHeight-210)).Contains(p))return true;
            if(pendingFindReachable!=null&&new Rect(216,ViewHeight-129,210,35).Contains(p))return true;
            if(new Rect(ViewWidth-96,260,90,OwnMarches().Count*74).Contains(p))return true;
            return false;
        }
        private void DrawReferenceTop()
        {
            if(me==null)return;
            MythInterfaceTheme.Fill(new Rect(8,0,85,95),referenceBlue);MythInterfaceTheme.Fill(new Rect(8,93,42,7),referenceBlue);
            theme.Circle(new Rect(16,3,65,73),referenceGold);theme.Portrait(new Rect(20,7,57,65),string.IsNullOrEmpty(ActiveArmy?.commanderId)?"captain":ActiveArmy.commanderId,referenceGold);
            var power=new Rect(93,3,171,38);MythInterfaceTheme.Fill(power,new Color(.88f,.87f,.80f,.94f));theme.Icon(new Rect(98,12,23,23),"camp",new Color(.45f,.44f,.38f));
            GUI.Label(new Rect(126,4,125,34),(me.powerBreakdown?.total??0).ToString("N0"),ReferenceText(23,new Color(.24f,.24f,.19f),true,TextAnchor.MiddleCenter));
            if(GUI.Button(new Rect(8,0,256,78),GUIContent.none,GUIStyle.none))OpenInterface(InterfacePage.Marches);
            GUI.Label(new Rect(99,47,190,28),me.name,ReferenceText(14,Color.white,true));
            theme.Hint(new Rect(8,0,256,100),me.name+" · "+me.ageName+" · Citadel "+me.cityLevel);
            string[] ids={"food","wood","aether"};float[] widths={110,122,98};float x=ViewWidth-374;
            for(int i=0;i<3;i++){var r=new Rect(x,0,widths[i]-4,38);MythInterfaceTheme.Fill(r,new Color(.13f,.19f,.10f,.8f));theme.Icon(new Rect(x+3,4,27,28),ids[i],i==2?new Color(.98f,.30f,.38f):new Color(.98f,.88f,.36f));GUI.Label(new Rect(x+33,0,r.width-35,38),ShortNumber(ResourceValue(ids[i])),ReferenceText(18,Color.white));theme.Hint(r,ResourceValue(ids[i])+" "+ids[i]);if(GUI.Button(r,GUIContent.none,GUIStyle.none))OpenInterface(i==2?InterfacePage.Temple:InterfacePage.Inventory);x+=widths[i];}
            if(ReferenceButton(new Rect(ViewWidth-35,6,29,29),"+"))referenceResources=!referenceResources;
            GUI.Label(new Rect(ViewWidth-240,46,230,25),me.ageName,ReferenceText(17,Color.black,true,TextAnchor.MiddleRight));
            if(referenceResources){var r=new Rect(ViewWidth-380,43,370,180);ReferencePaper(r);for(int i=0;i<resourceIds.Length;i++){theme.Icon(new Rect(r.x+12,r.y+8+i*23,18,18),resourceIds[i],referenceBlue);GUI.Label(new Rect(r.x+42,r.y+5+i*23,310,24),resourceNames[i]+"   "+ResourceValue(resourceIds[i]).ToString("N0"),ReferenceText(14,new Color(.23f,.28f,.22f)));}}
        }
        private void ReferenceContinue()
        {var c=CurrentChapter;var t=NextTask(c);if(c?.canClaim==true)Send("chapter-claim",c.id);else if(t?.canClaim==true)Send("journey-claim",t.id);else if(Opening!=null)GuideOpening(Opening);else if(t!=null)GuideObjective(t);else GuidePage(InterfacePage.Campaign);}
        private void DrawReferenceQuests()
        {
            if(ReferenceRound(new Rect(14,130,68,68),"chronicle","Chronicles and objectives"))OpenInterface(InterfacePage.Campaign);
            if(ReferenceButton(new Rect(170,174,27,29),referenceQuests?"‹":"›"))referenceQuests=!referenceQuests;
            if(!referenceQuests)return;
            var chapter=CurrentChapter;var task=NextTask(chapter);var cue=Opening;
            string title=cue?.Title??task?.title??"Chronicles";
            string hint=cue!=null?OpeningHint(cue):FirstSessionGuide.CampaignContinueHint(task,OwnMarches(),me?.reports);
            var top=new Rect(10,204,192,90);MythInterfaceTheme.Fill(top,new Color(.07f,.13f,.035f,.80f));
            GUI.Label(new Rect(18,207,176,35),title,ReferenceText(15,new Color(1,.83f,.18f),true,TextAnchor.UpperLeft));
            GUI.Label(new Rect(18,244,176,44),hint,ReferenceText(12,Color.white,false,TextAnchor.UpperLeft));theme.Hint(top,hint);
            if(GUI.Button(top,GUIContent.none,GUIStyle.none))ReferenceContinue();
            int n=0;if(chapter?.tasks!=null)foreach(var t in chapter.tasks){if(t.claimed||t==task)continue;var r=new Rect(10,298+n*76,192,71);MythInterfaceTheme.Fill(r,new Color(.07f,.13f,.035f,.73f));GUI.Label(new Rect(r.x+8,r.y+5,176,30),t.title,ReferenceText(14,Color.white,true));GUI.Label(new Rect(r.x+8,r.y+36,176,27),t.progress+" / "+t.goal+(t.canClaim?" · Claim":""),ReferenceText(13,Color.white));if(GUI.Button(r,GUIContent.none,GUIStyle.none)){if(t.canClaim)Send("journey-claim",t.id);else GuideObjective(t);}if(++n==2)break;}
        }
        private void DrawReferenceUtilities()
        {
            if(referenceSearchOpen){DrawReferenceSearch();return;}
            if(ReferenceRound(ReferenceSwitch,interfacePage==InterfacePage.City?"world":"city","City / Kingdom [C]")){if(cityExperience.TargetCity)ExitCity();else BeginCity();}
            if(referenceCityDetails&&interfacePage==InterfacePage.City)return;
            if(ReferenceRound(ReferenceSearch,interfacePage==InterfacePage.City?"builders":"search",interfacePage==InterfacePage.City?"Districts and construction":"Search the kingdom")){if(interfacePage==InterfacePage.City){referenceCityDetails=!referenceCityDetails;}else {worldToolTab=1;referenceSearchOpen=!referenceSearchOpen;}}
            if(ReferenceRound(ReferenceMail,"chronicle","Reports"))OpenInterface(InterfacePage.Reports);
            if(ReferenceRound(ReferenceMenu,"menu","All Myth screens",referenceMenu))referenceMenu=!referenceMenu;
            if(ReferenceRound(new Rect(ViewWidth-150,83,62,62),"heroes","Commanders"))OpenInterface(InterfacePage.Heroes);
            if(ReferenceRound(new Rect(ViewWidth-75,83,62,62),"chronicle","Activities"))OpenActivity();
            if(ReferenceRound(new Rect(ViewWidth-80,181,64,64),"scoutcamp","Scouting"))OpenInterface(InterfacePage.Exploration);
            var chat=new Rect(112,ViewHeight-83,690,83);MythInterfaceTheme.Fill(chat,new Color(.04f,.07f,.02f,.64f));
            theme.Icon(new Rect(125,ViewHeight-65,34,32),"chronicle",Color.white);GUI.Label(new Rect(175,ViewHeight-76,612,66),kingdomName+" · "+me.name+"\n"+(string.IsNullOrEmpty(status)?"The fallen kingdoms await.":status),ReferenceText(13,Color.white));
            if(GUI.Button(chat,GUIContent.none,GUIStyle.none))OpenInterface(InterfacePage.Chat);
            if(referenceMenu){var r=new Rect(ViewWidth-405,ViewHeight-432,390,327);ReferencePaper(r);var pages=new[]{InterfacePage.Heroes,InterfacePage.Marches,InterfacePage.Campaign,InterfacePage.Training,InterfacePage.Inventory,InterfacePage.Alliance,InterfacePage.Research,InterfacePage.Exploration,InterfacePage.Reports,InterfacePage.Activity,InterfacePage.Kingdom,InterfacePage.Settings,InterfacePage.Temple,InterfacePage.Forge,InterfacePage.Menu};for(int i=0;i<pages.Length;i++){var b=new Rect(r.x+10+(i%3)*126,r.y+10+(i/3)*62,119,53);if(ReferenceButton(b,GameNavigation.Title(pages[i]),false,true,14)){referenceMenu=false;OpenInterface(pages[i]);}}}
            if(referenceMenu){
                var bar=new Rect(ViewWidth-405,ViewHeight-483,390,44);ReferencePaper(bar);
                if(ReferenceButton(new Rect(bar.x+6,bar.y+5,117,34),"HOME"))FocusGameplay(me.homeX,me.homeZ);
                if(ReferenceButton(new Rect(bar.x+130,bar.y+5,124,34),"SUPPLY")){PlayerPrefs.SetInt("ThronesOfMyth.supplyReach",SupplyReachShown()?0:1);ApplySupplyReach();}
                if(ReferenceButton(new Rect(bar.x+260,bar.y+5,124,34),"MAP LIST")){referenceMapList=!referenceMapList;referenceMenu=false;}
            }
            if(referenceMapList){var list=new Rect(ViewWidth-435,92,345,Mathf.Min(440,ViewHeight-210));ReferencePaper(list);CollectKingdomSearch();
                if(ReferenceButton(new Rect(list.x+8,list.y+8,list.width-16,32),KingdomSearchNames[kingdomSearchCategory]))kingdomSearchCategory=(kingdomSearchCategory+1)%KingdomSearchNames.Length;
                for(int i=0;i<kingdomHits.Count;i++){var h=kingdomHits[i];if(ReferenceButton(new Rect(list.x+8,list.y+47+i*43,list.width-16,38),h.title)){Select(h.id,h.kind);FocusGameplay(h.x,h.z);referenceMapList=false;}}
            }
            if(pendingFindReachable!=null){var b=new Rect(216,ViewHeight-129,210,35);if(ReferenceButton(b,guideReachableBusy?"CHECKING…":"FIND REACHABLE",false,!processing&&!guideReachableBusy)){referenceMapList=false;GuideObjective(pendingFindReachable);}}
            if(referenceSearchOpen)DrawReferenceSearch();
            var own=OwnMarches();for(int i=0;i<own.Count;i++){var a=own[i];var r=new Rect(ViewWidth-80,263+i*73,68,68);if(ReferenceRound(r,"army",a.name+" · "+a.state,a.id==activeMarchId)){activeMarchId=a.id;FocusGameplay(a.x,a.z);}if(a.deployed)GUI.Label(new Rect(r.x-57,r.y+47,125,21),a.state,ReferenceText(11,Color.white,true,TextAnchor.MiddleRight));}
        }
        private bool referenceMapList;
        private int referenceSearchCategory;
        private void DrawReferenceSearch()
        {
            var r=U(ReferenceHudLayout.SearchCard);ReferencePaper(r);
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
            var tray=new Rect(156,ViewHeight-102,968,102);MythInterfaceTheme.Fill(tray,new Color(.25f,.31f,.10f,.52f));string[] icons={"camp","food","wood","stone","gold"};
            for(int i=0;i<icons.Length;i++)if(ReferenceRound(new Rect(205+i*190,ViewHeight-110,115,115),icons[i],i==0?"Forsaken":icons[i],i==referenceSearchCategory))referenceSearchCategory=i;
            if(ReferenceButton(new Rect(12,2,54,40),"‹"))referenceSearchOpen=false;
        }
        private bool referenceSearchOpen;
        private void DrawReferenceHud(){DrawReferenceTop();DrawReferenceQuests();DrawReferenceUtilities();}
        private void DrawReferenceCityActions()
        {
            if(referenceCityDetails){DrawImmersiveCity();return;}
            selectedBuilding=Mathf.Clamp(selectedBuilding,0,me.cityBuildings.Length-1);var b=me.cityBuildings[selectedBuilding];
            var at=cityDiorama!=null?cityDiorama.ActionAnchor(CityCanvas,b.id):new Vector2(ViewWidth*.5f,ViewHeight*.65f);
            at.x=Mathf.Clamp(at.x,335,ViewWidth-315);at.y=Mathf.Clamp(at.y,330,ViewHeight-190);
            var name=new Rect(at.x-132,at.y-160,264,47);MythInterfaceTheme.Fill(name,referenceBlue);GUI.Label(name,b.name+"\nLevel "+b.level,ReferenceText(16,Color.white,true,TextAnchor.MiddleCenter));
            if(ReferenceRound(new Rect(at.x-181,at.y+45,90,90),"research",b.description)){var cue=Opening;if(b.id=="citadel"&&cue?.Number==1)GuideOpening(cue);referenceCityDetails=true;}
            if(ReferenceRound(new Rect(at.x-48,at.y+67,90,90),"builders",b.canUpgrade?"Upgrade "+b.name:b.lockedReason)){if(b.canUpgrade)Send("building-upgrade",b.id);else {status=b.lockedReason;toastUntil=Time.unscaledTime+8;}}
            var dest=CitySelection.Institution(b.id);if(dest!=InterfacePage.City&&ReferenceRound(new Rect(at.x+85,at.y+45,90,90),b.id,"Open "+b.name)){if(b.level>0)OpenInterface(dest);else referenceCityDetails=true;}
        }
    }
}
