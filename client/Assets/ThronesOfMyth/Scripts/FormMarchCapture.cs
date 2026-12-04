using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace ThronesOfMyth
{
    // Opt-in disposable QA capture: --thrones-capture-form-march
    // Opens Form March, saves a PNG, gather→recall, saves after delivery. Never touches Host 18080 by itself.
    public sealed partial class PrototypeClient
    {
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
            float deadline = Time.realtimeSinceStartup + 90f;
            while ((me == null || world == null || string.IsNullOrEmpty(token)) && Time.realtimeSinceStartup < deadline) yield return null;
            if (me == null || world == null) { Debug.LogError("FORM_MARCH_CAPTURE_FAIL join"); yield break; }
            var node = Array.Find(world.nodes, n => n != null && n.remaining > 0);
            if (node == null) { Debug.LogError("FORM_MARCH_CAPTURE_FAIL no node"); yield break; }
            if (cityExperience.TargetCity) ExitCity();
            interfacePage = InterfacePage.World;
            selectedId = node.id; selectedKind = "node"; map.selectedId = node.id;
            ReferenceOpenDispatch("gather", node.id);
            referenceDispatch = 2; BeginFormation(false);
            foreach (var id in me.ownedCommanders) if (!OwnMarches().Exists(a => a.deployed && a.commanderId == id)) { formationHeroId = id; break; }
            ReferenceAllReady();
            yield return null; yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, "01-formation.png"));
            yield return new WaitForSecondsRealtime(0.35f);
            int beforeWood = me.wood;
            pendingFormationHero = formationHeroId;
            pendingFormationUnits = formationUnits.Copy();
            pendingFormationMythic = formationMythic;
            pendingFormationReady = true;
            TrySendPendingFormation("gather", node.id);
            referenceDispatch = 0; interfacePage = InterfacePage.World;
            deadline = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < deadline)
            {
                var army = ActiveArmy ?? (OwnMarches().Count > 0 ? OwnMarches()[0] : null);
                if (army != null && army.deployed && (ArmyPresentationState.IsGathering(army) || CargoTotal(army) > 0))
                {
                    activeMarchId = army.id;
                    Send(new GameCommand { type = "return", marchId = army.id });
                    break;
                }
                yield return new WaitForSecondsRealtime(0.5f);
            }
            deadline = Time.realtimeSinceStartup + 180f;
            while (Time.realtimeSinceStartup < deadline)
            {
                bool gone = OwnMarches().TrueForAll(a => !a.deployed) && (me.activeMarches == 0);
                bool delivered = me.reports != null && Array.Exists(me.reports, r => r != null && r.type == "gathering" && r.outcome == "Delivered");
                if (gone && (delivered || me.wood > beforeWood))
                {
                    yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(Path.Combine(folder, "02-after-delivery.png"));
                    yield return new WaitForSecondsRealtime(0.35f);
                    File.WriteAllText(Path.Combine(folder, "native-capture.json"), "{\"formation\":true,\"afterDelivery\":true,\"activeMarches\":" + me.activeMarches + ",\"wood\":" + me.wood + ",\"beforeWood\":" + beforeWood + "}");
                    Debug.Log("FORM_MARCH_CAPTURE_PASS");
                    yield break;
                }
                yield return new WaitForSecondsRealtime(0.5f);
            }
            Debug.LogError("FORM_MARCH_CAPTURE_FAIL timeout");
        }
    }
}
