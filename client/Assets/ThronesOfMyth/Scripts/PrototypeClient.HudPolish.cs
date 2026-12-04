using System;
using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class PrototypeClient
    {
        private readonly string[] resourceIds={"food","wood","stone","gold","mana","aether","sigil"};
        private readonly string[] resourceNames={"FOOD","WOOD","STONE","GOLD","MANA","AETHER","SIGILS"};
        private int ResourceValue(string id){switch(id){case "food":return me.food;case "wood":return me.wood;case "stone":return me.stone;case "gold":return me.gold;case "mana":return me.mana;case "aether":return me.aether;default:return me.sigils;}}
        private void DrawEnergyRibbon()
        {
            var e=me?.economy;if(e==null)return;
            var energy=InterfaceLayout.EnergyStrip(ViewWidth);var r=new Rect(energy.X,energy.Y,energy.W,energy.H);float elapsed=Time.unscaledTime-lastSnapshotAt;
            float next=InterfaceLayout.Countdown(e.nextAPSeconds,elapsed),full=InterfaceLayout.Countdown(e.fullAPSeconds,elapsed);
            string text="AP "+e.ap+" / "+e.apCap+(e.ap<e.apCap?"   +1 in "+InterfaceLayout.Duration(next)+" · Full "+InterfaceLayout.Duration(full):"   Full");
            theme.Icon(new Rect(r.x,r.y+3,13,16),"aether",MythInterfaceTheme.Teal);
            theme.Bar(new Rect(r.x+20,r.y+8,72,5),e.ap/(float)Mathf.Max(1,e.apCap),MythInterfaceTheme.Teal);
            int active=0;foreach(var buff in e.buffs)if(buff.remaining>0)active++;
            theme.OneLine(new Rect(r.x+101,r.y,r.width-108-active*100,r.height),text,theme.Small);
            string details="Action Points · Camps "+e.rules.campAP+" AP · Strongholds "+e.rules.strongholdAP+" AP. Movement, PvP, gathering and scouting are free.\n"+text;
            foreach(var buff in e.buffs)if(buff.remaining>0)details+="\n"+buff.kind+" +"+(buff.percent*100).ToString("F0")+"% · "+InterfaceLayout.Duration(InterfaceLayout.Countdown(buff.remaining,elapsed));
            theme.Hint(r,details);if(GUI.Button(r,GUIContent.none,GUIStyle.none))OpenInterface(InterfacePage.Inventory);
            float x=r.xMax-196;foreach(var buff in e.buffs)if(buff.remaining>0){var badge=new Rect(x,r.y,94,22);theme.Panel(badge,false,true);theme.OneLine(new Rect(x+5,r.y,84,22),(buff.kind=="attack"?"ATK":"DEF")+" +"+(buff.percent*100).ToString("F0")+"%",theme.Eyebrow);theme.Hint(badge,buff.kind+" oath · "+InterfaceLayout.Duration(buff.remaining));x+=100;}
        }
        private Rect MarchOrdersRect { get { SelectionChrome(out _,out var orders); return orders; } }
        private void DrawMarchOrders()
        {
            var a=ActiveArmy;if(a==null||!a.deployed)return;var r=MarchOrdersRect;theme.Panel(r,false,true);
            theme.Text(new Rect(r.x+8,r.y+4,r.width-168,38),marchStatus.Status(a),theme.Small);
            bool ready=!processing&&pendingOrder==null;
            // Painted March/Recall medallions match the City/Search chips and stay legible at phone size.
            var stop=new Rect(r.xMax-150,r.y+2,52,52);var recall=new Rect(r.xMax-88,r.y+2,52,52);
            if(ready&&a.hasOrder&&string.IsNullOrEmpty(a.assignmentKind))
            {
                theme.Circle(stop,MythInterfaceTheme.Gold);theme.PaintedIcon(new Rect(stop.x+8,stop.y+8,36,36),"march");theme.Hint(stop,"Stop the current order");
                if(GUI.Button(stop,GUIContent.none,GUIStyle.none))Send(new GameCommand{type="stop",marchId=a.id});
            }
            else theme.Button(new Rect(r.xMax-150,r.y+10,52,32),"Stop",false,false,"Use Recall to leave an alliance assignment.");
            theme.Circle(recall,MythInterfaceTheme.Gold);theme.PaintedIcon(new Rect(recall.x+8,recall.y+8,36,36),"recall");theme.Hint(recall,"Recall · deliver cargo and free the march slot");
            var old=GUI.enabled;GUI.enabled=old&&ready;if(GUI.Button(recall,GUIContent.none,GUIStyle.none)&&ready)Send(new GameCommand{type="return",marchId=a.id});GUI.enabled=old;
        }
        private void FocusGameplay(float x,float z,float zoom=10)
        {cameraControl?.SetView(new Vector3(x,0,z),zoom);ShowKingdomForTarget();}
    }
}
