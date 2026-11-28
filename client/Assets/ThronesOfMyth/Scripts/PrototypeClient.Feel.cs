using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class PrototypeClient
    {
        private readonly FirstSessionGuide opening=new FirstSessionGuide(LoadOpeningFlag,SaveOpeningFlag);
        private static string OpeningKey(string identity,string flag)
        {
            using var sha=SHA256.Create();
            var hex=BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(identity??"")),0,8).Replace("-","");
            return "ThronesOfMyth.opening."+flag+"."+hex;
        }
        private static bool LoadOpeningFlag(string identity,string flag)=>PlayerPrefs.GetInt(OpeningKey(identity,flag),0)==1;
        private static void SaveOpeningFlag(string identity,string flag,bool value){PlayerPrefs.SetInt(OpeningKey(identity,flag),value?1:0);PlayerPrefs.Save();}
        private readonly HashSet<string> claimedFeedback=new HashSet<string>();
        private string feelProfile;
        private int encounterShown;
        private bool openingEnabled=true;
        private OpeningCue Opening => openingEnabled&&me!=null?opening.Next(me,ActiveArmy):null;
        private void ObserveSessionFeel()
        {
            string identity=serverUrl.TrimEnd('/')+"/"+playerId;
            opening.Profile(identity);
            if(feelProfile!=identity){ResetGuidedTargets();feelProfile=identity;claimedFeedback.Clear();encounterShown=0;}
            if(!worldReady)encounterShown=0;
            if(map.EncounterSerial!=encounterShown)
            {
                encounterShown=map.EncounterSerial;
                if(pendingOrder==null&&!processing){status=map.LatestEncounterTitle+" · "+map.LatestEncounterDetail;toastUntil=Time.unscaledTime+6;}
            }
        }
        private void GuideOpening(OpeningCue cue)
        {
            if(cue==null)return;
            switch(FirstSessionGuide.Operation(cue))
            {
                case "formation":PrepareCityMarch();return;
                case "reports":
                    GuidePage(InterfacePage.Reports);
                    CompleteOpeningFlag(() => opening.OutcomeViewed=true, cue);
                    return;
                case "return":
                    if(ActiveArmy.state=="Returning")GuidePage(InterfacePage.City);
                    else {Send("return");interfacePage=InterfacePage.World;cameraControl?.Focus(ActiveArmy.x,ActiveArmy.z);}
                    return;
                default:
                    GuideObjective(new JourneyTask{guide=cue.Guide,targetId=cue.Target});
                    if(cue.Guide=="city"&&cue.Number==1)CompleteOpeningFlag(() => opening.CityViewed=true, cue);
                    else if(cue.Guide=="heroes")CompleteOpeningFlag(() => opening.CommanderViewed=true, cue);
                    return;
            }
        }
        private void CompleteOpeningFlag(Action apply, OpeningCue completed)
        {
            bool beforeCity=opening.CityViewed,beforeCommander=opening.CommanderViewed,beforeOutcome=opening.OutcomeViewed,beforeArmy=opening.ArmyPrepared;
            apply();
            bool changed=beforeCity!=opening.CityViewed||beforeCommander!=opening.CommanderViewed||beforeOutcome!=opening.OutcomeViewed||beforeArmy!=opening.ArmyPrepared;
            if(!changed)return;
            var next=Opening;
            status=FirstSessionGuide.CompletionToast(completed, next);
            if(completed.Guide=="outcome")
            {
                var credit=FirstSessionGuide.LatestCredit(me?.reports);
                if(!string.IsNullOrEmpty(credit))status=credit+" · "+status;
            }
            toastUntil=Time.unscaledTime+6f;
            BattlefieldAudio.UiCue("confirm");
        }
        private bool OpeningPanelGuide => openingEnabled&&(Opening!=null||FirstSessionGuide.ShowCampaignHandoff(me));
        private string OpeningHint(OpeningCue cue)
        {
            var task=NextTask(CurrentChapter);
            if(cue==null)return FirstSessionGuide.CampaignContinueHint(task,OwnMarches(),me?.reports);
            if(cue.Guide=="prepare"&&interfacePage==InterfacePage.Formation)return "Your starting troops are ready. Confirm formation below, then choose the guided Forsaken on the map.";
            if(cue.Guide=="city"&&cue.Number==1&&(interfacePage==InterfacePage.City||cityExperience.TargetCity))
                return "Citadel of Mortals is selected. Press Inspect Citadel to finish this step.";
            if(cue.Guide=="heroes"&&interfacePage==InterfacePage.Heroes)
                return "Frontier Captain is open. Inspect Rallying Cry, then press Meet the Captain to continue.";
            if(cue.Guide=="outcome"||cue.Guide=="return")return FirstSessionGuide.MarchHomeHint(cue,me?.reports);
            var job=CityPresentationData.Construction(me,"citadel");
            if(cue.Number==8&&job!=null)return "Citadel upgrade underway · "+Mathf.CeilToInt(job.remaining)+"s remaining. Your builders finish automatically.";
            if(cue.Number==8&&task!=null)return cue.Hint+" Next chronicle after the age rises: "+task.title+".";
            return cue.Hint;
        }
        private string OpeningAction(OpeningCue cue)
        {
            if(cue==null)return NextTask(CurrentChapter)?.canClaim==true?"Claim objective":"Continue campaign";
            if(cue.Guide=="prepare"&&interfacePage==InterfacePage.Formation)return "Confirm below";
            return FirstSessionGuide.ActionLabel(cue);
        }
        private string OpeningQuestAction(OpeningCue cue)=>cue==null?(NextTask(CurrentChapter)?.canClaim==true?"Claim":"Go"):FirstSessionGuide.ActionLabel(cue,true);
        private void ContinueOpeningPanel()
        {
            var cue=Opening;
            if(cue!=null){GuideOpening(cue);return;}
            var chapter=CurrentChapter;var task=NextTask(chapter);
            if(chapter?.canClaim==true)Send("chapter-claim",chapter.id);
            else if(task?.canClaim==true)Send("journey-claim",task.id);
            else if(task!=null)GuideObjective(task);
            else GuidePage(InterfacePage.Campaign);
        }
        private void DrawOpeningPanelGuide(Rect r)
        {
            var cue=Opening;theme.Panel(r,false,true);
            theme.OneLine(new Rect(r.x+12,r.y+3,r.width-210,22),cue!=null?"FIRST STEPS · "+cue.Number+" / 8 · "+cue.Title:"FIRST STEPS COMPLETE · "+(NextTask(CurrentChapter)?.title??"Continue your chronicle"),theme.Eyebrow);
            theme.OneLine(new Rect(r.x+12,r.y+26,r.width-222,24),OpeningHint(cue),theme.Small);
            bool local=cue?.Guide=="prepare"&&interfacePage==InterfacePage.Formation;
            // City/Captain steps stay clickable while already on the destination page so the completion toast is intentional.
            if(theme.Button(new Rect(r.xMax-198,r.y+10,186,36),OpeningAction(cue),true,!processing&&!local))ContinueOpeningPanel();
        }
        private string ClaimRewardPreview(GameCommand command)
        {
            var activityReward=ActivityRewardPreview.Find(command,world?.activity);if(activityReward!=null)return JourneyRewardText(activityReward);
            if(me?.journeyCampaign?.chapters==null)return null;
            foreach(var chapter in me.journeyCampaign.chapters)
            {
                if(command.type=="chapter-claim"&&chapter.id==command.targetId&&chapter.canClaim)return JourneyRewardText(chapter.reward)+(string.IsNullOrEmpty(chapter.commanderReward)?"":" · "+HeroName(chapter.commanderReward));
                foreach(var task in chapter.tasks)if(command.type=="journey-claim"&&task.id==command.targetId&&task.canClaim)return JourneyRewardText(task.reward);
            }
            return null;
        }
        private void OnConfirmedCommand(GameCommand command)
        {
            map.ConfirmDestination(command,me.homeX,me.homeZ);
            if(command.type=="configure-march"||command.type=="deploy-march"||command.type=="form-and-send")
            {
                var prepare=Opening;
                CompleteOpeningFlag(() => opening.ArmyPrepared=true, prepare!=null&&prepare.Guide=="prepare"?prepare:new OpeningCue(4,"Prepare a Scout patrol","", "prepare"));
            }
            switch(command.type)
            {
                case "building-upgrade":case "upgrade":case "train":case "promote":case "research":case "configure-march":case "deploy-march":case "form-and-send":case "upgrade-skill":case "promote-commander":case "upgrade-commander":case "talent-raise":case "talent-respec":BattlefieldAudio.UiCue("confirm");break;
            }
        }
    }
}
