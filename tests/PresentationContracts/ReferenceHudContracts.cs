using System;
using ThronesOfMyth;
static class ReferenceHudContracts
{
 public static int Run(){int n=0;void Check(bool v,string m){n++;if(!v)throw new Exception(m);}
 foreach(var size in new[]{(1280f,720f),(1600f,900f),(1920f,1080f)}){
 float s=ReferenceHudLayout.Scale(size.Item1,size.Item2);Check(Math.Abs((ReferenceHudLayout.Switch.X+50)*s-62*s)<.01,"Switch center follows measured reference");Check(Math.Abs((ReferenceHudLayout.Search.Y+35)*s-540*s)<.01,"Search center follows measured reference");Check(Math.Abs((ReferenceHudLayout.Menu.X+40)*s-1232*s)<.01,"Menu center follows measured reference");
 foreach(var p in new[]{(-50f,-50f),(1280f,720f),(640f,360f)}){var r=ReferenceHudLayout.FitCard(p.Item1,p.Item2,424,380,1280,720);Check(r.X>=8&&r.XMax<=1272&&r.Y>=82&&r.YMax<=708,"A moving edge target keeps every action inside the viewport");}}
 Check(ReferenceHudLayout.Formation.X==127&&ReferenceHudLayout.Formation.Y==15&&ReferenceHudLayout.Formation.XMax==1153&&ReferenceHudLayout.Formation.YMax==707,"Formation uses the measured main panel edges");
 var guide=new FirstSessionGuide();var city=new ArmyData{numericVersion=1,cityLevel=1,journeyCampaign=new JourneyCampaign()};var shell=new ArmyData{commanderId="",troops=0,health=0,maxHealth=100};Check(guide.Next(city,shell).Title=="Discover your city","A dissolved empty shell must not conceal the first real tutorial action with recovery advice");guide.CityViewed=true;Check(guide.Next(city,shell).Guide=="heroes","Inspecting the city continues to the real Captain screen");
 var pointer=new MapPointerGesture();pointer.Down(10,10);pointer.Move(12,13,6);Check(pointer.Up(),"Small pointer jitter still selects the target");pointer.Down(10,10);pointer.Move(30,10,6);Check(!pointer.Up(),"Dragging the map must never select or order a march");Check(!pointer.Up(),"A release cannot replay an earlier click");pointer.Down(10,10);pointer.Cancel();Check(!pointer.Up(),"Closing a panel cancels a held selection");
 Console.WriteLine("Reference HUD contracts: "+n+" passed.");return n;}
}
