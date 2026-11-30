using System;
using System.Collections;
using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class PrototypeClient
    {
        private string selectedChapterId, lastActiveChapter;
        private JourneyTask pendingFindReachable;
        private int guideReachableSerial;
        private bool guideReachableBusy;
        private JourneyChapter CurrentChapter => me.journeyCampaign == null ? null : Array.Find(me.journeyCampaign.chapters, c => c.id == me.journeyCampaign.activeId);
        private JourneyTask NextTask(JourneyChapter c) => c == null ? null : Array.Find(c.tasks, t => t.canClaim) ?? Array.Find(c.tasks, t => !t.claimed);
        private string JourneyRewardText(JourneyRewards r)
        {
            if(r==null)return "Not currently observed";
            var text = "";
            foreach (var pair in new[] { new { name = "wood", value = r.wood }, new { name = "food", value = r.food }, new { name = "gold", value = r.gold }, new { name = "stone", value = r.stone }, new { name = "mana", value = r.mana }, new { name = "sigils", value = r.sigils } })
                if (pair.value > 0) text += (text.Length > 0 ? " · " : "") + pair.value + " " + pair.name;
            if(r.aether>0)text+=(text.Length>0?" · ":"")+r.aether+" premium Aether";
            if(r.itemRewards!=null)foreach(var item in r.itemRewards)text+=" · "+item.count+" "+item.name+" (stored)";
            return text;
        }
        private void GuidePage(InterfacePage page) { if (interfacePage != page) OpenInterface(page); }
        private void GuideObjective(JourneyTask task)
        {
            if (task == null) return;
            switch (task.guide)
            {
                case "city": selectedBuilding = Mathf.Max(0, Array.FindIndex(me.cityBuildings, b => b.id == task.targetId)); GuidePage(InterfacePage.City); break;
                case "training": trainingTier=0;GuidePage(InterfacePage.Training); break;
                case "temple": GuidePage(InterfacePage.Temple); break;
                case "exploration": GuidePage(InterfacePage.Exploration); break;
                case "research":
                    if (BuildingLevel("academy") < 1) { selectedBuilding = Mathf.Max(0, Array.FindIndex(me.cityBuildings, b => b.id == "academy")); GuidePage(InterfacePage.City); }
                    else { GuidePage(InterfacePage.Research); inspectedTechnology = Mathf.Max(0, Array.FindIndex(me.researchOptions, t => t.id == task.targetId)); rosterScroll.y = task.targetId == "drill" ? 360 : 240; }
                    break;
                case "heroes": GuidePage(InterfacePage.Heroes); inspectedHeroId = string.IsNullOrEmpty(task.targetId)?ActiveArmy.commanderId:task.targetId; break;
                case "marches": GuidePage(InterfacePage.Marches); break;
                case "alliance": GuidePage(InterfacePage.Alliance); break;
                case "warfare": GuidePage(InterfacePage.Warfare); break;
                case "territory":
                    var shrine = Array.Find(world.sites, s => s.kind == "shrine" && s.x <= 40 && s.z <= 40);
                    if (shrine != null) { interfacePage = InterfacePage.World; Select(shrine.id, "site"); FocusGameplay(shrine.x,shrine.z); }
                    break;
                case "gather":
                    var delivery=FirstSessionGuide.DeliveryMarch(task,OwnMarches());
                    if(delivery!=null)
                    {
                        activeMarchId=delivery.id;ShowKingdomForTarget();
                        if(delivery.state!="Returning")Send("return");
                        else {status="Your cargo is returning. The objective advances on delivery.";toastUntil=Time.unscaledTime+6;}
                        return;
                    }
                    pendingFindReachable = task;
                    StartCoroutine(GuideReachableGather(task));
                    break;
                case "patrol": interfacePage = InterfacePage.World; FocusGameplay(ActiveArmy.x,ActiveArmy.z); status = "Right-click accessible ground to march. Scout travel and forced retreats do not count as army patrol distance."; break;
                case "combat":
                    pendingFindReachable = task;
                    StartCoroutine(GuideReachableCombat(task));
                    break;
            }
        }
        private IEnumerator GuideReachableGather(JourneyTask task)
        {
            int serial = ++guideReachableSerial;
            guideReachableBusy = true;
            string owner = playerId, origin = serverUrl, march = ActiveArmy?.id;
            try
            {
            if (ActiveArmy == null) { status = "Select your own march before gathering."; ClearGuideReachable(serial); yield break; }
            if (world?.nodes == null) { GuidePage(InterfacePage.Exploration); status = "Scout nearby land to reveal a " + task.targetId + " gathering site."; ClearGuideReachable(serial); yield break; }
            status = "Finding an authorized " + task.targetId + " site…";
            interfacePage = InterfacePage.World;
            string denial = null;
            var candidates = GuidedTargetRecovery.RankGatherNodes(world.nodes, task.targetId, ActiveArmy.x, ActiveArmy.z);
            foreach (var node in candidates)
            {
                if (serial != guideReachableSerial || owner != playerId || origin != serverUrl || march != ActiveArmy?.id || ActiveArmy == null) { ClearGuideReachable(serial); yield break; }
                yield return FetchMarchPreview("gather", node.id, 0, 0);
                if (serial != guideReachableSerial || owner != playerId || origin != serverUrl || march != ActiveArmy?.id) { ClearGuideReachable(serial); yield break; }
                if (marchPreview != null && marchPreview.authorized && PreviewMatches("gather", node.id, 0, 0))
                {
                    Select(node.id, "node");
                    FocusGameplay(node.x, node.z);
                    status = GuidedTargetRecovery.SelectedGatherStatus(node);
                    toastUntil = Time.unscaledTime + 6f;
                    ClearGuideReachable(serial);
                    yield break;
                }
                if (marchPreview != null && !string.IsNullOrEmpty(marchPreview.message)) denial = marchPreview.message;
            }
            if (serial != guideReachableSerial) { ClearGuideReachable(serial); yield break; }
            GuidePage(InterfacePage.Exploration);
            status = GuidedTargetRecovery.BlockedGatherAdvice(task.targetId, denial);
            toastUntil = Time.unscaledTime + 8f;
            ClearGuideReachable(serial);
            }
            finally { ClearGuideReachable(serial); }
        }
        private void ClearGuideReachable(int serial)
        {
            if (serial == guideReachableSerial) guideReachableBusy = false;
        }
        private IEnumerator GuideReachableCombat(JourneyTask task)
        {
            int serial = ++guideReachableSerial;
            guideReachableBusy = true;
            string owner = playerId, origin = serverUrl, march = ActiveArmy?.id;
            try
            {
            if (ActiveArmy == null) { status = "Select your own march before attacking."; ClearGuideReachable(serial); yield break; }
            status = "Finding an authorized Forsaken…";
            interfacePage = InterfacePage.World;
            string denial = null;
            var camps = GuidedTargetRecovery.RankCombatCamps(world?.camps, task.targetId, ActiveArmy.x, ActiveArmy.z, me != null && me.numericVersion == 1);
            foreach (var camp in camps)
            {
                if (serial != guideReachableSerial || owner != playerId || origin != serverUrl || march != ActiveArmy?.id || ActiveArmy == null) { ClearGuideReachable(serial); yield break; }
                yield return FetchMarchPreview("attack", camp.id, 0, 0);
                if (serial != guideReachableSerial || owner != playerId || origin != serverUrl || march != ActiveArmy?.id) { ClearGuideReachable(serial); yield break; }
                if (marchPreview != null && marchPreview.authorized && PreviewMatches("attack", camp.id, 0, 0))
                {
                    Select(camp.id, "camp");
                    FocusGameplay(camp.x, camp.z);
                    status = GuidedTargetRecovery.SelectedCombatStatus(camp);
                    toastUntil = Time.unscaledTime + 6f;
                    ClearGuideReachable(serial);
                    yield break;
                }
                if (marchPreview != null && !string.IsNullOrEmpty(marchPreview.message)) denial = marchPreview.message;
            }
            if (serial != guideReachableSerial || owner != playerId || origin != serverUrl || march != ActiveArmy?.id) { ClearGuideReachable(serial); yield break; }
            // Existing Forsaken Search when no known camp is authorized (opening level-one).
            if (task.targetId == "opening-level-one" && me?.forsaken != null && me.forsaken.searchReadySeconds <= 0)
            {
                int seen = me.forsaken.searchResult?.sequence ?? -1;
                Send(new GameCommand { type = "forsaken-search", count = 1 });
                float deadline = Time.unscaledTime + 8f;
                while (Time.unscaledTime < deadline)
                {
                    if (serial != guideReachableSerial || owner != playerId || origin != serverUrl || march != ActiveArmy?.id) { ClearGuideReachable(serial); yield break; }
                    var result = me?.forsaken?.searchResult;
                    if (result != null && result.sequence != seen)
                    {
                        if (result.status == "found" && !string.IsNullOrEmpty(result.id))
                        {
                            yield return FetchMarchPreview("attack", result.id, 0, 0);
                            if (serial != guideReachableSerial || owner != playerId || origin != serverUrl || march != ActiveArmy?.id) { ClearGuideReachable(serial); yield break; }
                            if (marchPreview != null && marchPreview.authorized)
                            {
                                var found = world?.camps == null ? null : Array.Find(world.camps, item => item.id == result.id);
                                Select(result.id, "camp");
                                FocusGameplay(found != null ? found.x : result.x, found != null ? found.z : result.z);
                                status = GuidedTargetRecovery.SelectedCombatStatus(found);
                                toastUntil = Time.unscaledTime + 6f;
                                ClearGuideReachable(serial);
                                yield break;
                            }
                            if (marchPreview != null) denial = marchPreview.message;
                        }
                        else if (!string.IsNullOrEmpty(result.message)) denial = result.message;
                        break;
                    }
                    yield return null;
                }
            }
            if (serial != guideReachableSerial) { ClearGuideReachable(serial); yield break; }
            GuidePage(InterfacePage.Exploration);
            status = GuidedTargetRecovery.BlockedCombatAdvice(denial);
            toastUntil = Time.unscaledTime + 8f;
            ClearGuideReachable(serial);
            }
            finally { ClearGuideReachable(serial); }
        }
        private void OfferFindReachable(string kind, string denial)
        {
            if (pendingFindReachable == null)
            {
                var cue = Opening;
                if (cue != null && (cue.Guide == "combat" || cue.Guide == "gather"))
                    pendingFindReachable = new JourneyTask { guide = cue.Guide, targetId = cue.Target };
                else
                {
                    var task = NextTask(CurrentChapter);
                    if (task != null && (task.guide == "gather" || task.guide == "combat")) pendingFindReachable = task;
                }
            }
            if (kind == "gather")
                status = GuidedTargetRecovery.BlockedGatherAdvice(pendingFindReachable?.targetId, denial);
            else if (kind == "attack" || kind == "combat")
                status = GuidedTargetRecovery.BlockedCombatAdvice(denial);
            else
                status = denial;
            toastUntil = Time.unscaledTime + 8f;
        }
        private bool targetMarchBusy;
        private void ResetGuidedTargets()
        {
            ReferenceCancelDispatch();
            guideReachableSerial++;guideReachableBusy=false;pendingFindReachable=null;
            marchPreviewSerial++;marchPreviewBusy=false;marchPreview=null;marchPreviewKey="";
            targetMarchBusy=false;
        }
        private void TrySelectedMarch(string type,string id)
        {if(!targetMarchBusy&&!guideReachableBusy&&MarchClickReady())StartCoroutine(ValidateSelectedMarch(type,id));}
        private IEnumerator ValidateSelectedMarch(string type,string id)
        {
            targetMarchBusy=true;string owner=playerId,origin=serverUrl,march=ActiveArmy?.id;
            try
            {
                yield return FetchMarchPreview(type,id,0,0);
                if(owner!=playerId||origin!=serverUrl||march!=ActiveArmy?.id||selectedId!=id)yield break;
                if(PreviewMatches(type,id,0,0)&&marchPreview?.authorized==true)
                {
                    if(TrySendPendingFormation(type,id))yield break;
                    Send(type,id);
                }
                else
                {
                    var node=type=="gather"?Array.Find(world.nodes,n=>n.id==id):null;
                    pendingFindReachable=new JourneyTask{guide=type=="gather"?"gather":"combat",targetId=node?.resource??"opening-level-one"};
                    OfferFindReachable(type,marchPreview?.message??"That sighting is unavailable.");
                }
            }
            finally {targetMarchBusy=false;}
        }
        private void DrawCampaign()
        {
            var campaign = me.journeyCampaign;
            if (campaign == null || campaign.chapters == null || campaign.chapters.Length == 0) return;
            if (lastActiveChapter != campaign.activeId) { selectedChapterId = campaign.activeId; lastActiveChapter = campaign.activeId; }
            GUILayout.Label("CHRONICLES OF THE FALLEN GODS", theme.Eyebrow);
            GUILayout.Label(campaign.complete ? "Opening campaign complete" : "Your path through the fallen world", theme.Heading);
            GUILayout.Label("Tasks track your actions even before their chapter unlocks. Claim each objective, then its chapter reward. City work continues while armies and scouts are away.", noteStyle);
            var chapterTitles=new string[campaign.chapters.Length];int selectedIndex=0;
            for(int i=0;i<chapterTitles.Length;i++){var c=campaign.chapters[i];chapterTitles[i]=c.title+(c.claimed?" · Complete":c.locked?" · Locked":"");if(c.id==selectedChapterId)selectedIndex=i;}
            selectedIndex=Mathf.Clamp(theme.Tabs(selectedIndex,chapterTitles,WindowRect.width-280,240,52),0,campaign.chapters.Length-1);
            var chapter=campaign.chapters[selectedIndex];
            selectedChapterId=chapter.id;
            GUILayout.Space(12); GUILayout.Label(chapter.title, sectionStyle); GUILayout.Label(chapter.story, noteStyle);
            if (chapter.locked) GUILayout.Label("Finish and claim earlier chapters to unlock these rewards. Progress made early is remembered.", theme.Small);
            foreach (var task in chapter.tasks)
            {
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label((task.claimed ? "✓ " : "") + task.title + " · " + task.progress + "/" + task.goal, sectionStyle);
                GUILayout.Label(task.description, noteStyle);
                theme.Bar(GUILayoutUtility.GetRect(80, 7, GUILayout.ExpandWidth(true)), (float)task.progress / Mathf.Max(1, task.goal), MythInterfaceTheme.Gold);
                GUILayout.Label("Reward · " + JourneyRewardText(task.reward), theme.Small);
                GUILayout.BeginHorizontal();
                string taskReason = processing ? "Sending your order…" : task.claimed ? "This objective reward was already claimed." : task.canClaim ? "" : task.progress >= task.goal ? "Finish and claim the earlier chapters first." : "This objective is still in progress.";
                if (theme.Action(task.claimed ? "Claimed" : task.canClaim ? "Claim" : task.progress >= task.goal ? "Complete · chapter locked" : "In progress", task.canClaim && !processing, taskReason)) Send("journey-claim", task.id);
                GUI.enabled = !processing;
                if (!task.claimed && GUILayout.Button("GO", GUILayout.Width(100))) GuideObjective(task);
                GUI.enabled = true; GUILayout.EndHorizontal(); GUILayout.EndVertical();
            }
            GUILayout.Space(12); GUILayout.Label("CHAPTER REWARD", theme.Eyebrow);
            GUILayout.Label(JourneyRewardText(chapter.reward) + (string.IsNullOrEmpty(chapter.commanderReward) ? "" : " · Guaranteed Epic Atalanta"), noteStyle);
            string chapterReason = processing ? "Sending your order…" : chapter.claimed ? "This chapter reward was already claimed." : chapter.canClaim ? "" : chapter.locked ? "Finish and claim the earlier chapters first." : "Finish this chapter's objectives first.";
            if (theme.Action(chapter.claimed ? "Chapter reward claimed" : "Claim chapter reward", chapter.canClaim && !processing, chapterReason)) Send("chapter-claim", chapter.id);
            if (campaign.complete) GUILayout.Label("Your opening chronicle is complete. Continue building your alliance, holding sacred sites and developing your commanders. Later kingdom chapters are still in development.", noteStyle);
        }
    }
}
