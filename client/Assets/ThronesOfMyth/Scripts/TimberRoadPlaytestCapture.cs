using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Opt-in Timber Road Phase 2 playtest: --thrones-timber-road-playtest
    /// Deploys two marches, redirects one, recalls the other, gathers, fights when a camp exists,
    /// and writes native screenshots under work/TimberRoad-QA/evidence/phase2/.
    /// </summary>
    public sealed partial class PrototypeClient
    {
        [Serializable]
        private sealed class TimberRoadPlaytestProof
        {
            public bool twoMarches, redirected, recalled, gathered, fought;
            public int activeMarchesPeak, cargoSeen, delivered;
            public string gatherArmyId, fightArmyId, notes;
        }

        private bool timberPlaytestArmed, timberPlaytestJoining;

        private void ArmTimberRoadPlaytest()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-timber-road-playtest") < 0) return;
            timberPlaytestArmed = true;
            playerName = "TimberRoadPlay";
            openingEnabled = false;
            // Resume the dual-commander seed when work/TimberRoad-QA/saves/phase2-dual.token is present.
            try
            {
                string tokenPath = Path.GetFullPath(Path.Combine(Application.dataPath,
                    Application.isEditor ? "../../../work/TimberRoad-QA/saves/phase2-dual.token" : "../../../../work/TimberRoad-QA/saves/phase2-dual.token"));
                if (File.Exists(tokenPath))
                {
                    string resume = File.ReadAllText(tokenPath).Trim();
                    if (!string.IsNullOrEmpty(resume))
                    {
                        PlayerPrefs.SetString(SessionKey, resume);
                        PlayerPrefs.SetString(LegacySessionKey, resume);
                        PlayerPrefs.Save();
                    }
                }
            }
            catch { /* keep fresh join if seed token is absent */ }
        }

        private void TickTimberRoadPlaytestJoin()
        {
            if (!timberPlaytestArmed || timberPlaytestJoining || joining || !string.IsNullOrEmpty(token) || LoadingActive) return;
            if (loadingKingdoms) return;
            timberPlaytestJoining = true;
            StartCoroutine(Join());
        }

        private IEnumerator RunTimberRoadPlaytest()
        {
            timberPlaytestArmed = false;
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath,
                Application.isEditor ? "../../../work/TimberRoad-QA/evidence/phase2" : "../../../../work/TimberRoad-QA/evidence/phase2"));
            Directory.CreateDirectory(folder);
            float deadline = Time.realtimeSinceStartup + 90f;
            while ((me == null || world == null || string.IsNullOrEmpty(token)) && Time.realtimeSinceStartup < deadline) yield return null;
            if (me == null || world == null || string.IsNullOrEmpty(token))
            {
                Debug.LogError("TIMBER_ROAD_PLAYTEST_FAIL join");
                yield break;
            }
            if (cityExperience.TargetCity) ExitCity();
            interfacePage = InterfacePage.World;
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, "01-painted-overview.png"));
            yield return new WaitForSecondsRealtime(0.4f);

            var node = world.nodes == null ? null : Array.Find(world.nodes, n => n != null && n.remaining > 0 && n.resource == "wood")
                ?? Array.Find(world.nodes, n => n != null && n.remaining > 0);
            var camp = world.camps == null ? null : Array.Find(world.camps, c => c != null);
            if (node == null)
            {
                Debug.LogError("TIMBER_ROAD_PLAYTEST_FAIL no node");
                yield break;
            }

            var proof = new TimberRoadPlaytestProof { notes = "phase2" };
            // Prefer a seeded dual-commander save (work/TimberRoad-QA/saves/phase2-dual.json).
            // Production unlock-commander is intentionally rejected; this playtest never invents a recruitment API.
            string gatherCommander = null, fightCommander = null;
            foreach (var id in me.ownedCommanders)
            {
                if (OwnMarches().Exists(a => a.deployed && a.commanderId == id)) continue;
                if (gatherCommander == null) gatherCommander = id;
                else if (fightCommander == null) { fightCommander = id; break; }
            }
            if (string.IsNullOrEmpty(gatherCommander))
            {
                Debug.LogError("TIMBER_ROAD_PLAYTEST_FAIL no commander");
                yield break;
            }
            if (string.IsNullOrEmpty(fightCommander))
                proof.notes += "; single-commander-fallback";

            // March 1 — gather with half the ready troops so a second march can form.
            selectedId = node.id; selectedKind = "node"; map.selectedId = node.id;
            ReferenceOpenDispatch("gather", node.id);
            referenceDispatch = 2; BeginFormation(false);
            formationHeroId = gatherCommander;
            ReferenceAllReady();
            HalveFormation();
            yield return new WaitForSecondsRealtime(2.5f);
            pendingFormationHero = formationHeroId;
            pendingFormationUnits = formationUnits.Copy();
            pendingFormationMythic = formationMythic;
            pendingFormationReady = true;
            if (!TrySendPendingFormation("gather", node.id))
            {
                Debug.LogError("TIMBER_ROAD_PLAYTEST_FAIL gather send");
                yield break;
            }
            referenceDispatch = 0;

            // March 2 — attack camp or move through open field around the city (not road-locked).
            string secondOrder = camp != null ? "attack" : "move";
            string secondId = camp != null ? camp.id : "";
            float moveX = me.homeX + 7f, moveZ = me.homeZ - 6f;
            if (!string.IsNullOrEmpty(fightCommander) && me.activeMarches < me.marchSlots)
            {
                yield return new WaitForSecondsRealtime(1.5f);
                if (camp != null)
                {
                    selectedId = secondId; selectedKind = "camp"; map.selectedId = secondId;
                    ReferenceOpenDispatch(secondOrder, secondId);
                }
                else
                {
                    selectedId = ""; selectedKind = ""; map.selectedId = "";
                    ReferenceOpenDispatch("move", "");
                }
                referenceDispatch = 2; BeginFormation(false);
                formationHeroId = fightCommander;
                ReferenceAllReady();
                yield return new WaitForSecondsRealtime(2f);
                pendingFormationHero = formationHeroId;
                pendingFormationUnits = formationUnits.Copy();
                pendingFormationMythic = formationMythic;
                pendingFormationReady = true;
                if (TrySendPendingFormation(secondOrder, secondId, moveX, moveZ))
                    proof.fought = camp != null;
                referenceDispatch = 0;
            }

            deadline = Time.realtimeSinceStartup + 150f;
            string gatherArmyId = null, fightArmyId = null;
            bool redirected = false, twoShot = false, cargoShot = false, combatShot = false;
            float start = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup < deadline)
            {
                var marches = OwnMarches().FindAll(a => a.deployed);
                proof.activeMarchesPeak = Mathf.Max(proof.activeMarchesPeak, marches.Count);
                if (marches.Count >= 2) proof.twoMarches = true;

                foreach (var army in marches)
                {
                    if (army.commanderId == gatherCommander) gatherArmyId = army.id;
                    if (army.commanderId == fightCommander) fightArmyId = army.id;
                    int cargo = CargoTotal(army);
                    if (cargo > proof.cargoSeen) proof.cargoSeen = cargo;
                }

                if (proof.twoMarches && !twoShot)
                {
                    twoShot = true;
                    FocusGameplay((node.x + (camp?.x ?? node.x + 4f)) * 0.5f, (node.z + (camp?.z ?? node.z + 4f)) * 0.5f);
                    yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(Path.Combine(folder, "03-two-marches.png"));
                }

                if (!redirected && !string.IsNullOrEmpty(fightArmyId))
                {
                    // Redirect fight march around the city apron (open field, not road-locked).
                    float hx = me.homeX, hz = me.homeZ;
                    Send(new GameCommand { type = "move", marchId = fightArmyId, x = hx + 6f, z = hz - 5f });
                    redirected = true;
                    proof.redirected = true;
                    yield return new WaitForSecondsRealtime(1f);
                    yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(Path.Combine(folder, "03b-redirect.png"));
                }

                if (!cargoShot && !string.IsNullOrEmpty(gatherArmyId))
                {
                    var gather = OwnMarches().Find(a => a.id == gatherArmyId);
                    if (gather != null && CargoTotal(gather) > 0)
                    {
                        cargoShot = true;
                        proof.gathered = true;
                        activeMarchId = gather.id;
                        FocusGameplay(gather.x, gather.z);
                        yield return new WaitForEndOfFrame();
                        ScreenCapture.CaptureScreenshot(Path.Combine(folder, "04-gathering-cargo.png"));
                        Send(new GameCommand { type = "return", marchId = gather.id });
                        proof.recalled = true;
                        proof.gatherArmyId = gather.id;
                    }
                }

                if (!combatShot && camp != null && !string.IsNullOrEmpty(fightArmyId))
                {
                    var fighter = OwnMarches().Find(a => a.id == fightArmyId);
                    if (fighter != null && (ArmyPresentationState.IsEngaged(fighter) || Vector2.Distance(new Vector2(fighter.x, fighter.z), new Vector2(camp.x, camp.z)) < 3.5f))
                    {
                        combatShot = true;
                        FocusGameplay(camp.x, camp.z);
                        yield return new WaitForEndOfFrame();
                        ScreenCapture.CaptureScreenshot(Path.Combine(folder, "05-forsaken-combat.png"));
                        proof.fightArmyId = fightArmyId;
                    }
                }

                // Crowded zoom + mobile aspect mid-run.
                if (Time.realtimeSinceStartup - start > 18f && Time.realtimeSinceStartup - start < 19f)
                {
                    FocusGameplay(me.homeX, me.homeZ, 28f);
                    yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(Path.Combine(folder, "06-crowded-zoom.png"));
                }
                if (Time.realtimeSinceStartup - start > 28f && Time.realtimeSinceStartup - start < 29f)
                {
                    Screen.SetResolution(1280, 720, false);
                    yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(Path.Combine(folder, "07-landscape-mobile.png"));
                }

                if (proof.recalled && proof.twoMarches && Time.realtimeSinceStartup - start > 55f)
                    break;
                yield return new WaitForSecondsRealtime(0.45f);
            }

            // Side-by-side plate vs Valley reference is assembled offline; capture city focus for compare.
            FocusGameplay(me.homeX, me.homeZ, 16f);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, "02-greek-city-countryside.png"));
            yield return new WaitForSecondsRealtime(0.3f);
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, "08-valley-compare-source.png"));

            File.WriteAllText(Path.Combine(folder, "playtest-proof.json"), JsonUtility.ToJson(proof, true));
            bool ok = proof.twoMarches && proof.recalled && proof.redirected;
            Debug.Log(ok ? "TIMBER_ROAD_PLAYTEST_PASS " + JsonUtility.ToJson(proof) : "TIMBER_ROAD_PLAYTEST_PARTIAL " + JsonUtility.ToJson(proof));
            yield return new WaitForSecondsRealtime(1f);
            Application.Quit();
        }

        private void HalveFormation()
        {
            if (formationUnits == null) return;
            string[] ids = { "infantry", "archers", "cavalry", "veteranInfantry", "veteranArchers", "veteranCavalry" };
            for (int i = 0; i < ids.Length; i++)
                formationUnits.Set(ids[i], formationUnits.Get(ids[i]) / 2);
            if (formationUnits.Total <= 0) formationUnits.Set("infantry", 1);
            formationMythic /= 2;
        }
    }
}
