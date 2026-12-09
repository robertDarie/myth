using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace ThronesOfMyth
{
    // Opt-in disposable QA capture: --thrones-capture-form-march
    // Opens Form March, saves a PNG, gather→recall, saves after delivery. Never touches Host 18080 by itself.
    public sealed partial class PrototypeClient
    {
        [Serializable] private sealed class FormMarchCaptureProof
        {
            public bool formation,afterDelivery;
            public int activeMarches,wood,beforeWood,cargoAtRecall,deliveredAmount,selectedTroops,reservesBefore,reservesAfter;
            public string armyId,reportID;
            public string[] baselineReportIDs;
        }
        private bool formMarchCaptureArmed,formMarchCaptureJoining;
        private void ArmFormMarchCapture()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-capture-form-march") < 0) return;
            formMarchCaptureArmed = true;
            playerName = "FormMarchGuest";
            openingEnabled = false;
        }
        private void TickFormMarchCaptureJoin()
        {
            if (!formMarchCaptureArmed || formMarchCaptureJoining || joining || !string.IsNullOrEmpty(token) || LoadingActive) return;
            if (loadingKingdoms) return;
            formMarchCaptureJoining = true;
            StartCoroutine(Join());
        }
        private IEnumerator RunFormMarchCapture()
        {
            formMarchCaptureArmed = false;
            // Packaged client: .../dist/<pkg>/Game/ThronesOfMyth_Data → repo docs/. Editor Play Mode: client/Assets → same repo docs/.
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, Application.isEditor ? "../../../docs/qa/evidence/form-march-recall-20261204" : "../../../../docs/qa/evidence/form-march-recall-20261204"));
            Directory.CreateDirectory(folder);
            string timberFolder=null;
            if(TimberRoadPresentation.Enabled)
            {
                timberFolder=Path.GetFullPath(Path.Combine(Application.dataPath, Application.isEditor ? "../../../work/TimberRoad-QA/evidence/native-play" : "../../../../work/TimberRoad-QA/evidence/native-play"));
                Directory.CreateDirectory(timberFolder);
            }
            string proofPath=Path.Combine(folder,"native-capture.json");
            // A failed attempt must not leave an earlier successful proof in place.
            if(File.Exists(proofPath))File.Delete(proofPath);
            float deadline = Time.realtimeSinceStartup + 90f;
            while ((me == null || world == null || string.IsNullOrEmpty(token)) && Time.realtimeSinceStartup < deadline) yield return null;
            if (me == null || world == null || string.IsNullOrEmpty(token)) { Debug.LogError("FORM_MARCH_CAPTURE_FAIL join"); yield break; }
            if(me.reserveUnits==null||me.ownedCommanders==null){Debug.LogError("FORM_MARCH_CAPTURE_FAIL reserve snapshot");yield break;}
            var initialMarches=OwnMarches();
            if(initialMarches.Exists(a=>a.deployed)){Debug.LogError("FORM_MARCH_CAPTURE_FAIL existing deployed march");yield break;}
            var initialMarchIDs=new HashSet<string>();foreach(var army in initialMarches)initialMarchIDs.Add(army.id);
            int reservesBefore=me.reserveUnits.Total+me.reserveMythic;
            var node = world.nodes==null?null:Array.Find(world.nodes, n => n != null && n.remaining > 0);
            if (node == null) { Debug.LogError("FORM_MARCH_CAPTURE_FAIL no node"); yield break; }
            if (cityExperience.TargetCity) ExitCity();
            interfacePage = InterfacePage.World;
            selectedId = node.id; selectedKind = "node"; map.selectedId = node.id;
            ReferenceOpenDispatch("gather", node.id);
            referenceDispatch = 2; BeginFormation(false);
            foreach (var id in me.ownedCommanders) if (!OwnMarches().Exists(a => a.deployed && a.commanderId == id)) { formationHeroId = id; break; }
            ReferenceAllReady();
            // This wait runs only in the opt-in capture coroutine, letting the
            // connection toast settle before the formation acceptance frame.
            yield return new WaitForSecondsRealtime(5f);
            var selectedUnits=formationUnits.Copy();int selectedMythic=formationMythic;
            int selectedTroops=selectedUnits.Total+selectedMythic;
            if(selectedTroops<=0||string.IsNullOrEmpty(formationHeroId)){Debug.LogError("FORM_MARCH_CAPTURE_FAIL empty formation");yield break;}
            string selectedCommander=formationHeroId;
            yield return null; yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, "01-formation.png"));
            if(!string.IsNullOrEmpty(timberFolder))ScreenCapture.CaptureScreenshot(Path.Combine(timberFolder,"01-formation-world.png"));
            yield return new WaitForSecondsRealtime(0.35f);
            int beforeWood = me.wood;
            var baselineReportIDs=new HashSet<string>();
            if(me.reports!=null)foreach(var report in me.reports)if(report!=null&&!string.IsNullOrEmpty(report.id))baselineReportIDs.Add(report.id);
            pendingFormationHero = selectedCommander;
            pendingFormationUnits = selectedUnits;
            pendingFormationMythic = selectedMythic;
            pendingFormationReady = true;
            if(!TrySendPendingFormation("gather", node.id)){Debug.LogError("FORM_MARCH_CAPTURE_FAIL send");yield break;}
            referenceDispatch = 0; interfacePage = InterfacePage.World;
            string recalledArmyId=null;int cargoAtRecall=0;
            deadline = Time.realtimeSinceStartup + 120f;
            bool midCaptured=false;
            while (Time.realtimeSinceStartup < deadline)
            {
                var army=OwnMarches().Find(a=>a.deployed&&a.commanderId==selectedCommander&&!initialMarchIDs.Contains(a.id));
                if(army!=null&&!midCaptured&&!string.IsNullOrEmpty(timberFolder))
                {
                    midCaptured=true;yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(Path.Combine(timberFolder,"01b-march-en-route.png"));
                }
                if (army != null && CargoTotal(army) > 0)
                {
                    recalledArmyId=army.id;cargoAtRecall=CargoTotal(army);
                    activeMarchId = army.id;
                    if(!string.IsNullOrEmpty(timberFolder)){yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(timberFolder,"01c-gathering-cargo.png"));}
                    Send(new GameCommand { type = "return", marchId = army.id });
                    break;
                }
                yield return new WaitForSecondsRealtime(0.5f);
            }
            if(string.IsNullOrEmpty(recalledArmyId)||cargoAtRecall<=0){Debug.LogError("FORM_MARCH_CAPTURE_FAIL no positive cargo before recall");yield break;}
            deadline = Time.realtimeSinceStartup + 180f;
            while (Time.realtimeSinceStartup < deadline)
            {
                if(me==null){yield return new WaitForSecondsRealtime(0.5f);continue;}
                bool gone=OwnMarches().TrueForAll(a=>a.id!=recalledArmyId&&!a.deployed)&&me.activeMarches==0;
                var delivered=me.reports==null?null:Array.Find(me.reports,r=>r!=null&&!string.IsNullOrEmpty(r.id)&&!baselineReportIDs.Contains(r.id)&&r.armyId==recalledArmyId&&r.type=="gathering"&&r.outcome=="Delivered");
                int deliveredAmount=delivered?.resources==null?0:delivered.resources.food+delivered.resources.wood+delivered.resources.stone+delivered.resources.gold+delivered.resources.mana+delivered.resources.aether;
                int reservesAfter=me.reserveUnits==null?-1:me.reserveUnits.Total+me.reserveMythic;
                if (gone && deliveredAmount>=cargoAtRecall && deliveredAmount>0 && reservesAfter==reservesBefore)
                {
                    var baseline=new string[baselineReportIDs.Count];baselineReportIDs.CopyTo(baseline);Array.Sort(baseline,StringComparer.Ordinal);
                    var proof=new FormMarchCaptureProof{formation=true,afterDelivery=true,activeMarches=me.activeMarches,wood=me.wood,beforeWood=beforeWood,cargoAtRecall=cargoAtRecall,deliveredAmount=deliveredAmount,armyId=recalledArmyId,reportID=delivered.id,baselineReportIDs=baseline,selectedTroops=selectedTroops,reservesBefore=reservesBefore,reservesAfter=reservesAfter};
                    yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(Path.Combine(folder, "02-after-delivery.png"));
                    if(!string.IsNullOrEmpty(timberFolder))
                    {
                        ScreenCapture.CaptureScreenshot(Path.Combine(timberFolder,"02-after-delivery.png"));
                        File.WriteAllText(Path.Combine(timberFolder,"native-capture.json"),JsonUtility.ToJson(proof,true));
                    }
                    yield return new WaitForSecondsRealtime(0.35f);
                    File.WriteAllText(proofPath,JsonUtility.ToJson(proof,true));
                    Debug.Log("FORM_MARCH_CAPTURE_PASS");
                    yield break;
                }
                yield return new WaitForSecondsRealtime(0.5f);
            }
            Debug.LogError("FORM_MARCH_CAPTURE_FAIL timeout");
        }
    }
}
