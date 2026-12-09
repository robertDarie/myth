using System;
using System.Collections;
using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class PrototypeClient
    {
        // Presentation intent only. The server still owns route validation, formation and payment.
        private int referenceDispatch; // 0 target, 1 slot, 2 formation
        private string referenceDestination,referenceOrder,referenceGatherResource;
        private bool referenceSending;
        private int referenceDispatchSerial;
        private string referenceCardId;
        private Vector3 referenceCardCamera;
        private float referenceCardZoom;
        private Rect referenceCardRect;
        private Rect ReferenceTargetRect
        {
            get {
                float x=me?.homeX??0,z=me?.homeZ??0;
                var c=Array.Find(world.camps,v=>v.id==selectedId);var n=Array.Find(world.nodes,v=>v.id==selectedId);
                if(c!=null){x=c.x;z=c.z;}else if(n!=null){x=n.x;z=n.z;}
                var camera=Camera.main;
                if(referenceCardId==selectedId&&referenceCardCamera==camera.transform.position&&referenceCardZoom==camera.orthographicSize)return referenceCardRect;
                var at=camera.WorldToScreenPoint(new Vector3(x,0,z));
                referenceCardId=selectedId;referenceCardCamera=camera.transform.position;referenceCardZoom=camera.orthographicSize;
                float padL=SafeL+8,padR=SafeR+8,padT=SafeT+82,padB=SafeB+120;
                referenceCardRect=U(ReferenceHudLayout.FitCard(Mathf.Clamp(at.x/InterfaceScale+70,padL+40,ViewWidth-424-padR),Mathf.Clamp((Screen.height-at.y)/InterfaceScale-190,padT,ViewHeight-380-padB),424,380,ViewWidth,ViewHeight,padL,padR,padT,padB));
                return referenceCardRect;
            }
        }
        private bool ReferenceTarget => !string.IsNullOrEmpty(selectedId)&&(selectedKind=="camp"||selectedKind=="node");
        private void ReferenceCancelDispatch()
        {
            referenceDispatchSerial++;referenceDispatch=0;referenceDestination=referenceOrder=null;referenceSending=false;
            pendingFormationReady=false;pendingFormationUnits=null;pendingFormationMythic=0;
        }
        private bool ReferenceBack()
        {
            if(referenceSending){referenceDispatchSerial++;referenceSending=false;}
            if(referenceDispatch==2){referenceDispatch=1;interfacePage=InterfacePage.World;return true;}
            if(referenceDispatch==1){ReferenceCancelDispatch();return true;}return false;
        }
        private void ReferenceOpenDispatch(string type,string id)
        {
            if(processing||pendingOrder!=null)return;
            referenceOrder=type;referenceDestination=id;referenceGatherResource=Array.Find(world.nodes,n=>n.id==id)?.resource;referenceDispatch=1;
            referenceSearchOpen=false;referenceMenu=false;referenceResources=false;
        }
        private void DrawReferenceTarget()
        {
            if(!ReferenceTarget)return;
            var camp=Array.Find(world.camps,c=>c.id==selectedId);var node=Array.Find(world.nodes,n=>n.id==selectedId);
            if(camp==null&&node==null){OfferFindReachable(selectedKind=="camp"?"attack":"gather","That target moved or is no longer available.");selectedId="";map.selectedId="";ReferenceCancelDispatch();return;}
            var r=ReferenceTargetRect;ReferencePaper(r);var ink=new Color(.27f,.30f,.22f);
            GUI.Label(new Rect(r.x+18,r.y+13,350,34),camp?.name??node.name,ReferenceText(21,ink,true));
            if(ReferenceButton(new Rect(r.xMax-43,r.y+10,32,32),"×")){selectedId="";map.selectedId="";return;}
            float x=camp?.x??node.x,z=camp?.z??node.z;
            GUI.Label(new Rect(r.x+20,r.y+52,380,29),"X: "+x.ToString("F0")+"   Y: "+z.ToString("F0"),ReferenceText(16,ink));
            string details=camp!=null?"Level "+camp.level+" Forsaken\nSuggested "+camp.recommendedTroops.ToString("N0")+" T"+camp.recommendedTier+" troops\nCommander experience: "+camp.commanderXP.ToString("N0"):node.remaining.ToString("N0")+" "+node.resource+" available\nGather cargo and deliver it home. Recall returns the march with its loaded cargo.";
            theme.Icon(new Rect(r.x+24,r.y+101,66,66),camp!=null?"camp":node.resource,referenceBlue);
            GUI.Label(new Rect(r.x+108,r.y+94,286,100),details,ReferenceText(17,ink));
            string route=marchPreviewBusy?"Checking route…":marchPreview?.message??"Choose a march. The kingdom checks the route before departure.";
            GUI.Label(new Rect(r.x+22,r.y+206,380,73),route,ReferenceText(16,ink));
            bool live=camp!=null?camp.health>0&&string.IsNullOrEmpty(camp.lockedReason):node.remaining>0;
            if(!live)GUI.Label(new Rect(r.x+22,r.y+275,380,35),camp?.lockedReason??"This deposit is replenishing.",ReferenceText(14,ink));
            if(ReferenceButton(new Rect(r.x+99,r.y+303,232,61),camp!=null?"ATTACK":"GATHER",true,live&&!processing))ReferenceOpenDispatch(camp!=null?"attack":"gather",selectedId);
        }
        private void DrawReferenceDispatch()
        {
            var rail=new Rect(ViewWidth-SafeR-130,SafeT+5,125,ViewHeight-SafeT-SafeB-16);MythInterfaceTheme.Fill(rail,referenceSurface);
            GUI.Label(new Rect(rail.x+7,rail.y+10,111,55),MarchCopy.RailHeader(me.activeMarches,me.marchSlots),ReferenceText(17,Color.white,true,TextAnchor.MiddleCenter));
            var tip=new Rect(Mathf.Max(ContentLeft,rail.x-248),SafeT+22,214,167);ReferencePaper(tip);GUI.Label(new Rect(tip.x+17,tip.y+16,180,61),"Form a march from city reserves. Deployed slots and selected troops are separate counts.",ReferenceText(16,new Color(.38f,.31f,.22f),false,TextAnchor.MiddleCenter));
            if(ReferenceButton(new Rect(tip.x+15,tip.y+88,184,66),"Form March",false,me.activeMarches<me.marchSlots))
            {
                referenceDispatch=2;BeginFormation(false);
                foreach(var id in me.ownedCommanders)if(!OwnMarches().Exists(a=>a.deployed&&a.commanderId==id)){formationHeroId=id;break;}
                ReferenceAllReady();
            }
            int i=0;foreach(var a in OwnMarches())if(a.deployed){var b=new Rect(rail.x+8,rail.y+80+i++*116,109,107);theme.Portrait(new Rect(b.x+24,b.y+5,61,61),a.commanderId,referenceGold);GUI.Label(new Rect(b.x,b.y+66,109,18),ArmyPresentationState.Label(a),ReferenceText(11,Color.white,true,TextAnchor.MiddleCenter));if(ReferenceButton(new Rect(b.x,b.y+84,109,23),MarchCopy.FieldTroops(a.troops),false,!processing)){activeMarchId=a.id;StartCoroutine(ReferenceValidateDeparture(false));}}
            if(ReferenceButton(new Rect(rail.x+12,rail.yMax-52,101,39),"BACK"))ReferenceBack();
        }
        private void ReferenceAllReady()
        {
            formationUnits=me.reserveUnits.Copy();formationMythic=me.reserveMythic;formationEntries.Clear();
            var h=Array.Find(me.heroProgress,p=>p.id==formationHeroId);int cap=h?.marchTroopCap>0?h.marchTroopCap:me.marchTroopCap;
            int over=cap>0?Mathf.Max(0,formationUnits.Total-cap):0;
            for(int i=world.troopTypes.Length-1;i>=0&&over>0;i--){string id=world.troopTypes[i].id;int drop=Math.Min(over,formationUnits.Get(id));formationUnits.Set(id,formationUnits.Get(id)-drop);over-=drop;}
        }
        private void DrawReferenceFormation()
        {
            var r=U(ReferenceHudLayout.FormationIn(ViewWidth,ViewHeight,SafeL,SafeR,SafeT,SafeB));ReferencePaper(r);MythInterfaceTheme.Fill(new Rect(r.x+1,r.y+54,r.width-2,r.height-66),referenceSurface);
            GUI.Label(new Rect(r.x+24,r.y+7,r.width-80,32),"Form March",ReferenceText(25,referenceInk,true,TextAnchor.MiddleCenter));
            GUI.Label(new Rect(r.x+24,r.y+36,r.width-80,20),MarchCopy.FormationSubtitle(me.activeMarches,me.marchSlots,formationUnits.Total+formationMythic),ReferenceText(14,referenceInk,true,TextAnchor.MiddleCenter));
            if(ReferenceButton(new Rect(r.xMax-55,r.y+8,39,39),"×")){ReferenceBack();return;}
            var hero=Array.Find(world.commanders,h=>h.id==formationHeroId);var ink=MythInterfaceTheme.Cream;
            float leftW=Mathf.Min(352,(r.width-80)*.4f);float rightX=r.x+58+leftW;float rightW=Mathf.Max(280,r.xMax-rightX-24);
            const string checkingFooter="Checking the current target and authorized route…";
            const string invalidFooter="Choose an available commander and ready troops within capacity.";
            const string readyFooter="Unselected troops stay in your city. Deployed marches stay separate from this selection.";
            var footerStyle=ReferenceText(13,ink);
            // Reserve every status at the readable font size so validity changes
            // cannot move the action row or push text out into the cream rail.
            referenceMeasure.text=checkingFooter;float footerHeight=Mathf.Max(24,footerStyle.CalcHeight(referenceMeasure,rightW));
            referenceMeasure.text=invalidFooter;footerHeight=Mathf.Max(footerHeight,footerStyle.CalcHeight(referenceMeasure,rightW));
            referenceMeasure.text=readyFooter;footerHeight=Mathf.Max(footerHeight,footerStyle.CalcHeight(referenceMeasure,rightW));
            var footer=new Rect(rightX,r.yMax-16-footerHeight,rightW,footerHeight);
            referenceMeasure.text="ALL READY";
            var allReadyStyle=ReferenceText(18,MythInterfaceTheme.Cream,true,TextAnchor.MiddleCenter);
            float allReadyWidth=Mathf.Min(rightW,Mathf.Max(125,allReadyStyle.CalcSize(referenceMeasure).x+20));
            float allReadyHeight=Mathf.Max(27,allReadyStyle.lineHeight+8);
            float actionY=footer.y-8-69,allReadyY=actionY-8-allReadyHeight;
            var heroStyle=ReferenceText(23,ink,true,TextAnchor.MiddleCenter);
            float heroNameHeight=Mathf.Max(38,heroStyle.lineHeight+4),heroNameY=actionY-8-heroNameHeight;
            if(hero!=null){theme.PortraitCard(new Rect(r.x+58,r.y+90,leftW,Mathf.Max(1,Mathf.Min(477,heroNameY-8-(r.y+90)))),hero.id,Color.Lerp(referenceGold,RarityColor(hero.color),.25f));GUI.Label(new Rect(r.x+58,heroNameY,leftW,heroNameHeight),FitRef(hero.name,leftW-8,heroStyle),heroStyle);}
            if(ReferenceButton(new Rect(r.x+58,actionY,leftW,69),"CHANGE COMMANDER")){
                int next=Array.IndexOf(me.ownedCommanders,formationHeroId);for(int j=1;j<=me.ownedCommanders.Length;j++){string id=me.ownedCommanders[(next+j)%me.ownedCommanders.Length];if(!OwnMarches().Exists(a=>a.deployed&&a.commanderId==id)){formationHeroId=id;break;}}
            }
            var progress=Array.Find(me.heroProgress,h=>h.id==formationHeroId);int cap=progress?.marchTroopCap>0?progress.marchTroopCap:me.marchTroopCap;
            var camp=Array.Find(world.camps,c=>c.id==referenceDestination);int ap=referenceOrder=="attack"?(camp?.apCost??me.economy.rules.campAP):0;
            var summaryStyle=ReferenceText(18,ink,true);
            referenceMeasure.text=MarchCopy.Selected(formationUnits.Total+formationMythic)+" · capacity "+cap.ToString("N0")+"\nAP "+me.economy.ap+" / "+me.economy.apCap+"   ·   Cost "+ap;
            float summaryHeight=Mathf.Max(56,Mathf.Max(summaryStyle.lineHeight*2+4,summaryStyle.CalcHeight(referenceMeasure,rightW)));
            var summary=new Rect(rightX,allReadyY-8-summaryHeight,rightW,summaryHeight);
            float viewTop=r.y+125;
            var view=new Rect(rightX,viewTop,rightW,Mathf.Max(1,Mathf.Min(345,summary.y-12-viewTop)));formationTroopScroll=GUI.BeginScrollView(view,formationTroopScroll,new Rect(0,0,Mathf.Max(280,rightW-20),Math.Max(345,(world.troopTypes.Length+1)*86)));
            for(int i=0;i<=world.troopTypes.Length;i++){
                bool myth=i==world.troopTypes.Length;var t=myth?null:world.troopTypes[i];string id=myth?"mythic":t.id;
                int available=myth?me.reserveMythic:me.reserveUnits.Get(id),count=myth?formationMythic:formationUnits.Get(id);var row=new Rect(0,i*86,Mathf.Max(280,rightW-24),81);
                MythInterfaceTheme.Fill(row,Color.Lerp(referenceBlue,referenceSurface,.30f));theme.Circle(new Rect(9,row.y+10,46,46),referenceGold);GUI.Label(new Rect(9,row.y+10,46,46),myth?"M":t.tier.ToString(),ReferenceText(22,referenceInk,true,TextAnchor.MiddleCenter));
                GUI.Label(new Rect(67,row.y+3,Mathf.Max(120,row.width-180),30),myth?"Mythic escort":t.name+" · T"+t.tier,ReferenceText(17,ink,true));
                GUI.Label(new Rect(67,row.y+31,Mathf.Max(120,row.width-180),24),"Ready "+available.ToString("N0"),ReferenceText(14,ink));
                count=Mathf.RoundToInt(GUI.HorizontalSlider(new Rect(67,row.y+61,Mathf.Max(120,row.width-190),17),count,0,Math.Max(1,available)));count=Mathf.Clamp(count,0,available);
                string key="reference-"+id;if(!formationEntries.TryGetValue(key,out string entry))entry=count.ToString();
                string edited=GUI.TextField(new Rect(row.xMax-120,row.y+26,105,36),entry,7);if(edited!=entry&&int.TryParse(edited,out int parsed))count=Mathf.Clamp(parsed,0,available);formationEntries[key]=count.ToString();
                if(myth)formationMythic=count;else formationUnits.Set(id,count);
            }GUI.EndScrollView();
            GUI.Label(summary,MarchCopy.Selected(formationUnits.Total+formationMythic)+" · capacity "+cap.ToString("N0")+"\nAP "+me.economy.ap+" / "+me.economy.apCap+"   ·   Cost "+ap,summaryStyle);
            if(ReferenceButton(new Rect(rightX,allReadyY,allReadyWidth,allReadyHeight),"ALL READY"))ReferenceAllReady();
            if(ReferenceButton(new Rect(rightX+50,actionY,168,69),"CLEAR")){formationUnits=new UnitCounts();formationMythic=0;formationEntries.Clear();}
            bool valid=hero!=null&&formationUnits.Total+formationMythic>0&&(cap<=0||formationUnits.Total<=cap)&&!OwnMarches().Exists(a=>a.deployed&&a.commanderId==formationHeroId)&&me.activeMarches<me.marchSlots&&me.economy.ap>=ap;
            if(ReferenceButton(new Rect(r.xMax-271,actionY,247,69),referenceSending?"CHECKING…":"SEND",true,valid&&!processing&&!referenceSending))StartCoroutine(ReferenceValidateDeparture(true));
            GUI.Label(footer,referenceSending?checkingFooter:!valid?invalidFooter:readyFooter,footerStyle);
        }
        private IEnumerator ReferenceValidateDeparture(bool create)
        {
            if(referenceSending||processing)yield break;
            int serial=++referenceDispatchSerial;referenceSending=true;string id=referenceDestination,type=referenceOrder,owner=playerId,server=serverUrl;
            try {
                yield return FetchMarchPreview(type,id,0,0);
                if(serial!=referenceDispatchSerial||owner!=playerId||server!=serverUrl||id!=referenceDestination)yield break;
                if(!PreviewMatches(type,id,0,0)||marchPreview?.authorized!=true){pendingFindReachable=GuidedTargetRecovery.RetryTask(type,Array.Find(world.nodes,n=>n.id==id)?.resource??referenceGatherResource);OfferFindReachable(type,marchPreview?.message??"That target is no longer available.");referenceDispatch=0;interfacePage=InterfacePage.World;yield break;}
                if(create){pendingFormationHero=formationHeroId;pendingFormationUnits=formationUnits.Copy();pendingFormationMythic=formationMythic;pendingFormationReady=true;TrySendPendingFormation(type,id);}
                else Send(type,id);
                referenceDispatch=0;interfacePage=InterfacePage.World;
            }finally{if(serial==referenceDispatchSerial)referenceSending=false;}
        }
    }
}
