using System;
using ThronesOfMyth;
static class ReferenceHudContracts
{
 public static int Run(){int n=0;void Check(bool v,string m){n++;if(!v)throw new Exception(m);}
 foreach(var size in new[]{(1280f,720f),(1600f,900f),(1920f,1080f),(1600f,720f)}){
 float s=ReferenceHudLayout.Scale(size.Item1,size.Item2);Check(Math.Abs((ReferenceHudLayout.Switch.X+50)*s-62*s)<.01,"Switch center follows measured reference");Check(Math.Abs((ReferenceHudLayout.Search.Y+35)*s-540*s)<.01,"Search center follows measured reference");Check(Math.Abs((ReferenceHudLayout.Menu.X+40)*s-1232*s)<.01,"Menu center follows measured reference");
 foreach(var p in new[]{(-50f,-50f),(1280f,720f),(640f,360f)}){var r=ReferenceHudLayout.FitCard(p.Item1,p.Item2,424,380,1280,720);Check(r.X>=8&&r.XMax<=1272&&r.Y>=82&&r.YMax<=708,"A moving edge target keeps every action inside the viewport");}}
 Check(ReferenceHudLayout.Formation.X==127&&ReferenceHudLayout.Formation.Y==15&&ReferenceHudLayout.Formation.XMax==1153&&ReferenceHudLayout.Formation.YMax==707,"Formation uses the measured main panel edges");
 // Landscape phone cutout: card and formation stay inside the safe inset and prefer the thumb half.
 var cut=ReferenceHudLayout.FitCard(40,40,424,380,1600,720,88,8,8,24);
 Check(cut.X>=88&&cut.XMax<=1592&&cut.YMax<=696,"16:9/20:9 cutout keeps the target card clear of the camera island");
 Check(cut.Y>=720-380-24-40,"Target card prefers the lower thumb reach zone");
 var form=ReferenceHudLayout.FormationIn(1600,720,88,12,10,20);
 Check(form.X>=96&&form.Y>=18&&form.XMax<=1588&&form.YMax<=700,"Formation panel fits inside a landscape cutout");
 var guide=new FirstSessionGuide();var city=new ArmyData{numericVersion=1,cityLevel=1,journeyCampaign=new JourneyCampaign()};var shell=new ArmyData{commanderId="",troops=0,health=0,maxHealth=100};Check(guide.Next(city,shell).Title=="Discover your city","A dissolved empty shell must not conceal the first real tutorial action with recovery advice");guide.CityViewed=true;Check(guide.Next(city,shell).Guide=="heroes","Inspecting the city continues to the real Captain screen");
 var pointer=new MapPointerGesture();pointer.Down(10,10);pointer.Move(12,13,6);Check(pointer.Up(),"Small pointer jitter still selects the target");pointer.Down(10,10);pointer.Move(30,10,6);Check(!pointer.Up(),"Dragging the map must never select or order a march");Check(!pointer.Up(),"A release cannot replay an earlier click");pointer.Down(10,10);pointer.Cancel();Check(!pointer.Up(),"Closing a panel cancels a held selection");
 pointer.Down(40,40);pointer.MarkPinch();Check(!pointer.Up(),"A pinch must never select a resource or issue an order");
 Check(MarchCopy.Deployed(0,2)=="0/2 marches deployed","Deployed slots use server activeMarches/marchSlots");
 Check(MarchCopy.Selected(1000)=="1,000 troops selected","Selected troops stay a separate count from deployed marches");
 Check(MarchCopy.FormationSubtitle(0,2,1000).Contains("0/2 marches deployed")&&MarchCopy.FormationSubtitle(0,2,1000).Contains("1,000 troops selected"),"Formation can truthfully show zero deployed marches with troops selected");
 Check(MarchCopy.RailHeader(1,2)=="Marches\n1/2 deployed"&&MarchCopy.FieldTroops(900)=="900 troops","Rail header names marches; field buttons name troops");
 Check(TextElision.Fit("VeryLongCommanderNameForPortrait",12,s=>s.Length)=="VeryLongCom…"&&TextElision.Fit("VeryLongCommanderNameForPortrait",12,s=>s.Length).EndsWith("…"),"Long commander names stay readable with ellipsis");
 Console.WriteLine("Reference HUD contracts: "+n+" passed.");return n;}
}
