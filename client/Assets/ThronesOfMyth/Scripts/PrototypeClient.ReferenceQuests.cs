using System;
using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class PrototypeClient
    {
        private Vector2 referenceQuestScroll;
        private void ReferencePanel(Rect r,string title)
        {
            ReferencePaper(r);MythInterfaceTheme.Fill(new Rect(r.x+1,r.y+54,r.width-2,r.height-66),new Color(.015f,.37f,.51f));
            GUI.Label(new Rect(r.x+55,r.y+4,r.width-110,46),title,ReferenceText(25,new Color(.43f,.43f,.36f),true,TextAnchor.MiddleCenter));
            if(ReferenceButton(new Rect(r.xMax-55,r.y+8,39,39),"×"))CloseInterface();
        }
        private void DrawReferenceQuestWindow()
        {
            var r=new Rect(152,56,976,614);ReferencePanel(r,"Chronicles");var campaign=me.journeyCampaign;var chapter=Array.Find(campaign.chapters,c=>c.id==selectedChapterId)??CurrentChapter;if(chapter==null)return;
            int ci=Array.IndexOf(campaign.chapters,chapter);if(ReferenceButton(new Rect(42,130,100,75),"‹ CHAPTER")){selectedChapterId=campaign.chapters[(ci+campaign.chapters.Length-1)%campaign.chapters.Length].id;referenceQuestScroll=Vector2.zero;}
            if(ReferenceButton(new Rect(42,270,100,75),"CHAPTER ›")){selectedChapterId=campaign.chapters[(ci+1)%campaign.chapters.Length].id;referenceQuestScroll=Vector2.zero;}
            GUI.Label(new Rect(192,119,850,30),chapter.title,ReferenceText(18,referenceGold,true));
            var v=new Rect(174,151,932,501);int rows=(chapter.tasks?.Length??0)+1;
            referenceQuestScroll=GUI.BeginScrollView(v,referenceQuestScroll,new Rect(0,0,911,rows*133));
            for(int i=0;i<rows;i++){
                bool final=i==rows-1;var task=final?null:chapter.tasks[i];bool claimed=final?chapter.claimed:task.claimed,claim=final?chapter.canClaim:task.canClaim;
                var cell=new Rect(0,i*133,911,121);MythInterfaceTheme.Fill(cell,new Color(.035f,.56f,.76f));MythInterfaceTheme.Fill(new Rect(157,cell.y+68,580,40),new Color(.02f,.43f,.60f));
                theme.Circle(new Rect(30,cell.y+16,88,88),referenceGold);GUI.Label(new Rect(30,cell.y+16,88,88),final?"★":(i+1).ToString(),ReferenceText(32,Color.white,true,TextAnchor.MiddleCenter));
                GUI.Label(new Rect(161,cell.y+14,540,29),final?"Chapter reward":task.title,ReferenceText(21,Color.white,true));
                GUI.Label(new Rect(161,cell.y+43,540,27),final?chapter.story:task.description+"  "+task.progress+" / "+task.goal,ReferenceText(15,Color.white));
                GUI.Label(new Rect(166,cell.y+72,550,31),JourneyRewardText(final?chapter.reward:task.reward),ReferenceText(15,Color.white,true));
                if(ReferenceButton(new Rect(765,cell.y+66,132,44),claimed?"CLAIMED":claim?"CLAIM":final?"LOCKED":"GO",claim,!claimed&&!processing&&(!final||claim))){
                    if(claim)Send(final?"chapter-claim":"journey-claim",final?chapter.id:task.id);else if(task!=null)GuideObjective(task);
                }
            }GUI.EndScrollView();
        }
        private bool referenceExplore;
        private float referenceExploreX,referenceExploreZ;
        private Rect ReferenceExploreRect=>new Rect(Mathf.Min(ViewWidth-300,664),146,278,425);
        private void ReferenceAimScout(float x,float z){referenceExplore=true;referenceExploreX=x;referenceExploreZ=z;selectedId="";map.selectedId="";marchPreview=null;}
        private void DrawReferenceExplore()
        {
            var r=ReferenceExploreRect;ReferencePaper(r);var ink=new Color(.30f,.32f,.28f);
            GUI.Label(new Rect(r.x+22,r.y+17,235,28),"X: "+referenceExploreX.ToString("F0")+"  Y: "+referenceExploreZ.ToString("F0"),ReferenceText(15,ink));
            var preview=new Rect(r.x+48,r.y+49,182,182);MythInterfaceTheme.Fill(preview,new Color(.62f,.87f,.95f));
            if(map.MinimapTerrain!=null){float size=world.size;GUI.DrawTextureWithTexCoords(preview,map.MinimapTerrain,new Rect(Mathf.Clamp01(referenceExploreX/size-.06f),Mathf.Clamp01(referenceExploreZ/size-.06f),.12f,.12f));}
            GUI.Label(new Rect(preview.x+10,preview.y+45,162,94),"SCOUT DESTINATION",ReferenceText(17,Color.white,true,TextAnchor.MiddleCenter));
            GUI.Label(new Rect(r.x+20,r.y+254,238,77),"Discover the fallen world. Your scout follows the kingdom’s existing gate routes.",ReferenceText(16,ink));
            if(ReferenceButton(new Rect(r.x+44,r.y+340,192,65),"Explore",true,!processing&&pendingOrder==null))ScoutAt(referenceExploreX,referenceExploreZ);
            if(ReferenceButton(new Rect(r.xMax-34,r.y+8,26,26),"×"))CancelScoutAim();
        }
    }
}
