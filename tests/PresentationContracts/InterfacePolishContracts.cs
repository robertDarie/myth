using System;
using ThronesOfMyth;
static class InterfacePolishContracts
{
 public static int Run()
 {
  int n=0;void Check(bool v,string why){n++;if(!v)throw new Exception(why);}
  foreach(var size in new[]{(1200,720),(1280,720),(1366,768),(1600,900),(1920,1080),(2560,1440),(2560,1080),(1024,768),(1280,800)})foreach(float pref in new[]{.85f,1f,1.15f})
  {
   float scale=InterfaceLayout.Scale(size.Item1,size.Item2,pref);float w=size.Item1/scale,h=size.Item2/scale;
   int rows=InterfaceLayout.VisibleMarchRows(1,1);
   float toolTop=InterfaceLayout.ToolTop(w,rows,true);
   var body=InterfaceLayout.ToolBody(w,h,toolTop);
   var mini=InterfaceLayout.Minimap(w,h);
   var march=InterfaceLayout.MarchSlot(w,rows-1);
   Check(InterfaceLayout.TroopTitleWidth(Math.Min(1320,w-72)-40-InterfaceLayout.FormationRosterWidth(Math.Min(1320,w-72)-40)-16-42)>200,"Formation title has dedicated width independent of quantity controls");
   Check(83+16<=InterfaceLayout.TroopRowHeight&&InterfaceLayout.TroopRowStep>InterfaceLayout.TroopRowHeight,"Slider stays inside row with space between stacks");
   Check(w>=1279&&h>=719,"Minimum logical viewport");
   Check(march.YMax+1<body.Y&&body.YMax+1<=mini.Y,"March strip, Sites/Forsaken body and minimap must stack without overlap");
   Check(InterfaceLayout.HudHeight<=72,"Compact resource strip must leave the map tall");
   Check(InterfaceLayout.RailX(w)>InterfaceLayout.PlayfieldLeft+80,"Rails must leave gameplay viewport");
   Check(InterfaceLayout.TabColumns(w-280,7)>=2,"Responsive tab columns");
   float activity=Math.Min(1320f,w-72f)-302f;
   int chests=InterfaceLayout.FlowColumns(activity,5,168f);
   Check(activity/chests>=168f,"Daily chests keep a readable column at "+size.Item1+"x"+size.Item2+" scale "+pref);
   int tabs=InterfaceLayout.TabColumns(activity,4);
   Check(tabs==InterfaceLayout.FlowColumns(activity,4,150f)&&tabs>=2,"Activity tabs including the event hub stay on full rows");
   Check(InterfaceLayout.ShowLockedSummary(1)&&!InterfaceLayout.ShowLockedSummary(5),"Locked march slots collapse until Age unlocks them");
  }
  var cells=new System.Collections.Generic.HashSet<int>();
  foreach(string id in new[]{"harvest","masonry","writing","logistics","march","drill","vitality","beastlore","veterans","veilreading"})
   Check(cells.Add(InterfaceLayout.ResearchSlot(id,0)),"Research cards including veil reading never overlap");
  for(int i=0;i<12;i++)Check(cells.Add(InterfaceLayout.ResearchSlot("future-"+i,i)),"Additional research gets a distinct scrollable cell");
  Check(InterfaceLayout.ShowItem(new InventoryItem{count=1,category="Resources"},"Resources",false),"Owned items visible");
  Check(!InterfaceLayout.ShowItem(new InventoryItem{count=0},"",false)&&InterfaceLayout.ShowItem(new InventoryItem{count=0},"",true),"Empty stacks hidden with explicit catalogue access");
  Check(InterfaceLayout.Scale(1024,768,1)>.64f,"Small display text receives larger physical scale");
  Check(InterfaceLayout.Duration(61)=="1m 1s"&&InterfaceLayout.Duration(3601)=="1h 0m","Duration format");Check(InterfaceLayout.Duration(-1)=="0s","Duration clamp");
  Check(InterfaceLayout.Countdown(2,4)==0&&InterfaceLayout.Countdown(10,100)==7,"Countdown must not extrapolate beyond short snapshot window");
  Check(InterfaceLayout.ContextHeight(false)<=120&&InterfaceLayout.ContextHeight(true)>=240,"Ordinary target cards stay compact; pass cards keep intelligence room");
  foreach(bool pass in new[]{false,true}){
   float card=InterfaceLayout.ContextHeight(pass);
   Check(40+InterfaceLayout.ContextDescriptionHeight(pass)<=InterfaceLayout.ContextHealthY(pass)+8,"Pass details and fortification health must not overlap");
   Check(InterfaceLayout.ContextHealthY(pass)+5<InterfaceLayout.ContextActionY(pass)&&InterfaceLayout.ContextActionY(pass)+32<=card-6,"Context actions must sit below intelligence and health and inside their panel");
  }
  Check(InterfaceLayout.ContextDescriptionHeight(true)>=8*16,"Pass owner, opening, access, adjacent zones and defender lines have room to wrap");
  foreach(var size in new[]{(1280f,720f),(1600f,900f),(1920f,1080f)})foreach(float pref in new[]{.85f,1f,1.15f})foreach(bool pass in new[]{false,true})foreach(bool deployed in new[]{false,true})
  {
   float scale=InterfaceLayout.Scale(size.Item1,size.Item2,pref),w=size.Item1/scale,h=size.Item2/scale;
   bool expandedFits=InterfaceLayout.SelectionFits(w,h,pass,false,deployed);
   bool collapsedFits=InterfaceLayout.SelectionFits(w,h,pass,true,deployed);
   Check(expandedFits||collapsedFits,"Selection card must fit the left column at "+size.Item1+"x"+size.Item2+" scale "+pref);
   bool collapsed=!expandedFits;
   InterfaceLayout.Dock(w,h,pass,collapsed,deployed,out var card,out var orders);
   var play=InterfaceLayout.Playfield(w,h);
   var quest=InterfaceLayout.QuestCard(true);
   Check(!card.Overlaps(quest),"Docked selection must clear First Steps");
   Check(!card.Overlaps(play),"Docked selection card must leave the map playfield clear");
   Check(deployed==false||!orders.Overlaps(play),"Docked march orders must leave the map playfield clear");
   Check(play.Contains(play.X+play.W/2f,play.Y+play.H/2f)&&!card.Contains(play.X+play.W/2f,play.Y+play.H/2f),"A legal map point at the playfield center stays clickable");
   var action=InterfaceLayout.ActionButton(card,pass,collapsed);
   Check(InterfaceLayout.ContainsCard(card,action),"The march action button stays inside the card that blocks world clicks");
   Check(!play.Contains(action.X+1,action.Y+1),"Pressing the action button is not a map click");
  }
  Check(MarchClick.IssuesOrder(false,true,true),"A second click on the same authorized target issues the march");
  Check(!MarchClick.IssuesOrder(true,true,true)&&!MarchClick.IssuesOrder(false,false,true)&&!MarchClick.IssuesOrder(false,true,false),"A busy check, a refused route, or a different target does not issue a march");
  Check(ReleaseVersion.Current=="0.45.0"&&ReleaseVersion.Protocol==17,"Release identity advances with the expanded-map protocol");
  foreach(var size in new[]{(1024f,768f),(1280f,800f),(1920f,1080f)})
  {
   InterfaceLayout.CommanderWindow(size.Item1,size.Item2,1f,out float innerW,out float innerH);
   Check(CommanderHallLayout.Separated(innerW,innerH),"Commander hall keeps the roster, figure and card apart at "+size.Item1+"x"+size.Item2);
  }
  Check(ReconCopy.Depth(1).Contains("approximate strength")&&ReconCopy.Depth(2).Contains("quantities")&&ReconCopy.Depth(3).Contains("ordinary stores")&&ReconCopy.Stale.Contains("may have changed"),"Veil reading copy states depth and staleness");
  Check(!LandmarkCopy.ShowRemembered(true)&&!LandmarkCopy.ShowRemembered(false),"Kingdom map never draws lastKnown memory markers");
  Check(LandmarkCopy.MapLabel(true,"Stone Cutting")=="Stone Cutting"&&!LandmarkCopy.MapLabel(true,"Stone Cutting").Contains("Last seen"),"Explored landmarks keep their live name without a last-seen label");
  Check(LandmarkCopy.Inspection(true).Contains("public map state")&&LandmarkCopy.Inspection(false).Contains("Concealed"),"Explored ground is live public; unexplored stays concealed");
  Check(OutcomeSummary.Credited(new ResourceAmounts{gold=50,food=30,mana=5})=="Credited · 50 gold · 30 food · 5 Mana","Reward presentation must use exact report values");
  Check(!OutcomeSummary.Credited(new ResourceAmounts()).Contains("Credited")&&!OutcomeSummary.Credited(null).Contains("Credited"),"No fabricated reward for missing or empty report");
  Console.WriteLine("UI layout/identity contracts: "+n+" passed; font rendering pending.");return n;
 }
}
