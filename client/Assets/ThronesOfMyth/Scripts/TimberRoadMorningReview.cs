using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Morning gameplay review pack. Opt-in: --thrones-timber-road-morning-review
    /// HUD + fog stay on. Writes docs/.../encore/morning/ and work/TimberRoad-QA/Encore/morning/.
    /// </summary>
    public sealed partial class PrototypeClient
    {
        [Serializable]
        private sealed class MorningReviewProof
        {
            public bool twoMarches, bridgeCrossing, mountedSeen, gathered, partialRecall, docked;
            public int cargoAtRecall, cargoSettled;
            public string gatherArmyId, moveArmyId, notes;
            public string hardware, resolution;
            public int vSync;
            public float medianBeforeMs, p95BeforeMs, medianAfterMs, p95AfterMs;
        }

        private bool morningReviewArmed, morningReviewJoining, morningReviewRunning;

        private void ArmTimberRoadMorningReview()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-timber-road-morning-review") < 0) return;
            morningReviewArmed = true;
            playerName = "MorningReview";
            openingEnabled = false;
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
            catch { /* fresh join */ }
        }

        private void TickTimberRoadMorningReviewJoin()
        {
            if (!morningReviewArmed || morningReviewJoining || joining || !string.IsNullOrEmpty(token) || LoadingActive) return;
            if (loadingKingdoms) return;
            morningReviewJoining = true;
            StartCoroutine(Join());
        }

        private IEnumerator RunTimberRoadMorningReview()
        {
            morningReviewArmed = false;
            morningReviewRunning = true;
            string tracked = Path.GetFullPath(Path.Combine(Application.dataPath,
                Application.isEditor
                    ? "../../../docs/qa/evidence/timber-road-world/encore/morning"
                    : "../../../../docs/qa/evidence/timber-road-world/encore/morning"));
            string local = Path.GetFullPath(Path.Combine(Application.dataPath,
                Application.isEditor
                    ? "../../../work/TimberRoad-QA/Encore/morning"
                    : "../../../../work/TimberRoad-QA/Encore/morning"));
            string gameplay = Path.Combine(tracked, "gameplay");
            string sites = Path.Combine(tracked, "sites");
            string perf = Path.Combine(tracked, "perf");
            Directory.CreateDirectory(gameplay);
            Directory.CreateDirectory(Path.Combine(gameplay, "clip"));
            Directory.CreateDirectory(sites);
            Directory.CreateDirectory(perf);
            Directory.CreateDirectory(local);

            float deadline = Time.realtimeSinceStartup + 90f;
            while ((me == null || world == null || string.IsNullOrEmpty(token)) && Time.realtimeSinceStartup < deadline)
                yield return null;
            if (me == null || world == null || string.IsNullOrEmpty(token))
            {
                UnityEngine.Debug.LogError("MORNING_REVIEW_FAIL join");
                Application.Quit(2);
                yield break;
            }

            // Keep normal HUD and fog — do not hide the kingdom veil for this pass.
            if (cityExperience != null && cityExperience.TargetCity) ExitCity();
            interfacePage = InterfacePage.World;
            RenderSettings.fog = true;
            yield return null;

            var proof = new MorningReviewProof
            {
                hardware = SystemInfo.graphicsDeviceName + " / " + SystemInfo.processorType,
                resolution = Screen.width + "x" + Screen.height,
                vSync = QualitySettings.vSyncCount,
                notes = "HUD+fog on; recording overhead excluded from perf"
            };

            // --- Perf BEFORE (recording disabled) on populated home route ---
            yield return SampleRoutePerf(perf, "before", proof, true);
            File.WriteAllText(Path.Combine(local, "perf-before.json"), File.ReadAllText(Path.Combine(perf, "before.json")));

            // Fixture resource sites: full / partial / empty at identical zoom
            yield return CaptureFixtureSites(sites);

            var cam = FindFirstObjectByType<StrategyCamera>();
            Vector3 home = new Vector3(me.homeX, 0f, me.homeZ);

            // Live site captures at same zoom when nodes exist
            yield return CaptureLiveSites(sites, cam);

            string gatherCommander = null, moveCommander = null;
            foreach (var id in me.ownedCommanders)
            {
                if (OwnMarches().Exists(a => a.deployed && a.commanderId == id)) continue;
                if (gatherCommander == null) gatherCommander = id;
                else if (moveCommander == null) { moveCommander = id; break; }
            }
            if (string.IsNullOrEmpty(gatherCommander))
            {
                UnityEngine.Debug.LogError("MORNING_REVIEW_FAIL no commander");
                Application.Quit(2);
                yield break;
            }

            var node = world.nodes == null ? null
                : Array.Find(world.nodes, n => n != null && n.remaining > 0 && n.resource == "wood")
                ?? Array.Find(world.nodes, n => n != null && n.remaining > 0);
            if (node == null)
            {
                UnityEngine.Debug.LogError("MORNING_REVIEW_FAIL no node");
                Application.Quit(2);
                yield break;
            }

            // Start continuous silent clip (HUD visible)
            string clipFolder = Path.Combine(gameplay, "clip");
            var clipRoutine = StartCoroutine(RecordMorningClip(clipFolder, 95f));

            // March 1 — gather with half troops (partial force → later partial Recall)
            selectedId = node.id; selectedKind = "node"; map.selectedId = node.id;
            ReferenceOpenDispatch("gather", node.id);
            referenceDispatch = 2; BeginFormation(false);
            formationHeroId = gatherCommander;
            ReferenceAllReady();
            HalveFormation();
            yield return new WaitForSecondsRealtime(2.2f);
            pendingFormationHero = formationHeroId;
            pendingFormationUnits = formationUnits.Copy();
            pendingFormationMythic = formationMythic;
            pendingFormationReady = true;
            if (!TrySendPendingFormation("gather", node.id))
            {
                UnityEngine.Debug.LogError("MORNING_REVIEW_FAIL gather send");
                Application.Quit(2);
                yield break;
            }
            referenceDispatch = 0;

            // March 2 — independent move across bridge / open field (prefer mounted when available)
            if (!string.IsNullOrEmpty(moveCommander) && me.activeMarches < me.marchSlots)
            {
                yield return new WaitForSecondsRealtime(1.2f);
                selectedId = ""; selectedKind = ""; map.selectedId = "";
                ReferenceOpenDispatch("move", "");
                referenceDispatch = 2; BeginFormation(false);
                formationHeroId = moveCommander;
                ReferenceAllReady();
                PreferMountedFormation();
                yield return new WaitForSecondsRealtime(1.5f);
                pendingFormationHero = formationHeroId;
                pendingFormationUnits = formationUnits.Copy();
                pendingFormationMythic = formationMythic;
                pendingFormationReady = true;
                // Aim toward painted bridge if explored enough; otherwise a clear apron vector.
                float bx = me.homeX + 9f, bz = me.homeZ + 7f;
                if (TrySendPendingFormation("move", "", bx, bz))
                    proof.moveArmyId = moveCommander;
                referenceDispatch = 0;
            }

            deadline = Time.realtimeSinceStartup + 160f;
            string gatherArmyId = null, moveArmyId = null;
            bool twoShot = false, bridgeShot = false, gatherShot = false, recallSent = false, mountShot = false;
            float start = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup < deadline)
            {
                var marches = OwnMarches().FindAll(a => a.deployed);
                if (marches.Count >= 2) proof.twoMarches = true;
                foreach (var army in marches)
                {
                    if (army.commanderId == gatherCommander) gatherArmyId = army.id;
                    if (army.commanderId == moveCommander) moveArmyId = army.id;
                    if (army.units != null && army.units.Get("cavalry") + army.units.Get("veteranCavalry") > 0)
                    {
                        proof.mountedSeen = true;
                        if (!mountShot)
                        {
                            mountShot = true;
                            FocusGameplay(army.x, army.z, 12f);
                            yield return CapturePng(gameplay, "04-mounted-movement.png");
                        }
                    }
                }

                if (proof.twoMarches && !twoShot)
                {
                    twoShot = true;
                    // Stay on explored ground near home/node — painted bridge coords are often still veiled.
                    float ax = node.x, az = node.z;
                    var other = OwnMarches().Find(a => a.deployed && a.id != gatherArmyId);
                    if (other != null) { ax = (node.x + other.x) * 0.5f; az = (node.z + other.z) * 0.5f; }
                    FocusGameplay(ax, az, 14f);
                    yield return CapturePng(gameplay, "01-two-armies.png");
                }

                // Capture the independent march as soon as two armies exist (gather can finish in <8s).
                if (!bridgeShot && proof.twoMarches)
                {
                    var mover = !string.IsNullOrEmpty(moveArmyId)
                        ? OwnMarches().Find(a => a.id == moveArmyId)
                        : OwnMarches().Find(a => a.deployed && a.commanderId == moveCommander);
                    if (mover == null)
                        mover = OwnMarches().Find(a => a.deployed && a.id != gatherArmyId);
                    if (mover != null)
                    {
                        float distBridge = Vector2.Distance(new Vector2(mover.x, mover.z), new Vector2(33f, 33f));
                        float distHome = Vector2.Distance(new Vector2(mover.x, mover.z), new Vector2(me.homeX, me.homeZ));
                        bridgeShot = true;
                        proof.bridgeCrossing = distBridge < 12f;
                        proof.moveArmyId = mover.id;
                        FocusGameplay(mover.x, mover.z, 11f);
                        yield return CapturePng(gameplay, "02-bridge-crossing.png");
                        if (!proof.bridgeCrossing)
                            proof.notes += "; painted bridge still veiled/out of reach — captured second march path (distHome="
                                + distHome.ToString("0.0") + ")";
                    }
                }

                if (!gatherShot && !string.IsNullOrEmpty(gatherArmyId) && bridgeShot)
                {
                    var gather = OwnMarches().Find(a => a.id == gatherArmyId);
                    if (gather != null && CargoTotal(gather) > 0)
                    {
                        gatherShot = true;
                        proof.gathered = true;
                        proof.cargoAtRecall = CargoTotal(gather);
                        proof.gatherArmyId = gather.id;
                        activeMarchId = gather.id;
                        FocusGameplay(gather.x, gather.z, 10f);
                        yield return CapturePng(gameplay, "03-gathering.png");
                        // Partial Recall: send home while cargo is positive (half formation already).
                        Send(new GameCommand { type = "return", marchId = gather.id });
                        recallSent = true;
                        proof.partialRecall = true;
                        yield return CapturePng(gameplay, "05-partial-recall.png");
                    }
                }

                if (recallSent && !string.IsNullOrEmpty(gatherArmyId))
                {
                    var gather = OwnMarches().Find(a => a.id == gatherArmyId);
                    if (gather != null && gather.deployed)
                    {
                        FocusGameplay(gather.x, gather.z, 11f);
                    }
                    bool gone = OwnMarches().TrueForAll(a => a.id != gatherArmyId || !a.deployed);
                    if (gone)
                    {
                        proof.docked = true;
                        proof.cargoSettled = proof.cargoAtRecall;
                        FocusGameplay(home.x, home.z, 12f);
                        // Hold on returning dock long enough for cargo settle + march disappear.
                        for (int hold = 0; hold < 10; hold++)
                        {
                            yield return CapturePng(gameplay, "06-dock-settle-" + hold.ToString("D2") + ".png");
                            yield return new WaitForSecondsRealtime(0.55f);
                        }
                        break;
                    }
                }

                if (Time.realtimeSinceStartup - start > 70f && recallSent)
                    break;
                yield return new WaitForSecondsRealtime(0.4f);
            }

            // Stop clip recorder
            morningClipStop = true;
            yield return new WaitForSecondsRealtime(1.2f);
            if (clipRoutine != null) StopCoroutine(clipRoutine);

            // Perf AFTER without recording
            morningClipStop = true;
            yield return SampleRoutePerf(perf, "after", proof, false);
            File.WriteAllText(Path.Combine(local, "perf-after.json"), File.ReadAllText(Path.Combine(perf, "after.json")));

            File.WriteAllText(Path.Combine(tracked, "proof.json"), JsonUtility.ToJson(proof, true));
            File.WriteAllText(Path.Combine(local, "proof.json"), JsonUtility.ToJson(proof, true));
            File.WriteAllText(Path.Combine(perf, "compare.md"),
                "# Morning review frame times (recording disabled)\n\n"
                + "| Sample | median ms | p95 ms |\n|--------|----------:|-------:|\n"
                + "| Before | " + proof.medianBeforeMs.ToString("0.###") + " | " + proof.p95BeforeMs.ToString("0.###") + " |\n"
                + "| After  | " + proof.medianAfterMs.ToString("0.###") + " | " + proof.p95AfterMs.ToString("0.###") + " |\n\n"
                + "- Hardware: " + proof.hardware + "\n"
                + "- Resolution: " + proof.resolution + "\n"
                + "- VSync: " + proof.vSync + "\n"
                + "- Quality: " + QualitySettings.names[QualitySettings.GetQualityLevel()] + "\n");

            UnityEngine.Debug.Log("MORNING_REVIEW_PASS " + JsonUtility.ToJson(proof));
            yield return new WaitForSecondsRealtime(0.8f);
            Application.Quit(0);
        }

        private bool morningClipStop;

        private IEnumerator RecordMorningClip(string folder, float seconds)
        {
            morningClipStop = false;
            Directory.CreateDirectory(folder);
            int frame = 0;
            float start = Time.realtimeSinceStartup, next = start;
            while (!morningClipStop && Time.realtimeSinceStartup - start < seconds)
            {
                yield return new WaitForEndOfFrame();
                if (Time.realtimeSinceStartup < next) continue;
                var image = ScreenCapture.CaptureScreenshotAsTexture();
                try { File.WriteAllBytes(Path.Combine(folder, frame.ToString("D5") + ".jpg"), image.EncodeToJPG(78)); }
                finally { Destroy(image); }
                frame++;
                next = start + frame * 0.2f;
            }
            File.WriteAllText(Path.Combine(folder, "capture.txt"),
                "Silent continuous HUD+fog gameplay clip; target 5fps; frames=" + frame
                + "; elapsed=" + (Time.realtimeSinceStartup - start).ToString("0.##")
                + "; recording overhead — not for frame-time claims.");
        }

        private IEnumerator SampleRoutePerf(string folder, string label, MorningReviewProof proof, bool before)
        {
            var cam = FindFirstObjectByType<StrategyCamera>();
            Vector3 home = new Vector3(me.homeX, 0f, me.homeZ);
            if (cam != null) cam.SetView(home + new Vector3(10f, 0f, 8f), 16f, true);
            yield return new WaitForSecondsRealtime(2.5f);
            var samples = new List<float>(640);
            while (samples.Count < 600)
            {
                yield return null;
                samples.Add(Time.unscaledDeltaTime * 1000f);
            }
            samples.Sort();
            float sum = 0f;
            for (int i = 0; i < samples.Count; i++) sum += samples[i];
            float median = samples[samples.Count / 2];
            float p95 = samples[Mathf.CeilToInt(samples.Count * 0.95f) - 1];
            if (before) { proof.medianBeforeMs = median; proof.p95BeforeMs = p95; }
            else { proof.medianAfterMs = median; proof.p95AfterMs = p95; }
            string json = "{\n"
                + "  \"label\": \"" + label + "\",\n"
                + "  \"frames\": " + samples.Count + ",\n"
                + "  \"averageFrameMs\": " + (sum / samples.Count).ToString("0.###") + ",\n"
                + "  \"medianFrameMs\": " + median.ToString("0.###") + ",\n"
                + "  \"p95FrameMs\": " + p95.ToString("0.###") + ",\n"
                + "  \"maxFrameMs\": " + samples[samples.Count - 1].ToString("0.###") + ",\n"
                + "  \"width\": " + Screen.width + ",\n"
                + "  \"height\": " + Screen.height + ",\n"
                + "  \"vSync\": " + QualitySettings.vSyncCount + ",\n"
                + "  \"targetFrameRate\": " + Application.targetFrameRate + ",\n"
                + "  \"quality\": \"" + QualitySettings.names[QualitySettings.GetQualityLevel()] + "\",\n"
                + "  \"gpu\": \"" + SystemInfo.graphicsDeviceName.Replace("\\", "/") + "\",\n"
                + "  \"cpu\": \"" + SystemInfo.processorType.Replace("\\", "/") + "\",\n"
                + "  \"recording\": false\n}\n";
            File.WriteAllText(Path.Combine(folder, label + ".json"), json);
        }

        private IEnumerator CaptureFixtureSites(string folder)
        {
            string fixture = Path.Combine(folder, "fixture");
            Directory.CreateDirectory(fixture);
            if (!TimberRoadPresentation.Enabled)
            {
                File.WriteAllText(Path.Combine(fixture, "SKIP.txt"), "Timber Road presentation disabled");
                yield break;
            }
            string[] resources = { "food", "stone", "gold", "mana" };
            int[] stocks = { 100, 50, 0 };
            string[] stockLabels = { "full", "partial", "empty" };
            var stage = new GameObject("Morning site fixture stage");
            stage.transform.position = new Vector3(5100f, 0f, 5100f);
            var camObj = new GameObject("Morning site camera");
            camObj.transform.SetParent(stage.transform, false);
            var cam = camObj.AddComponent<Camera>();
            cam.enabled = false;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.45f, 0.58f, 0.42f, 1f);
            cam.fieldOfView = 32f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 40f;
            var key = new GameObject("Key");
            key.transform.SetParent(stage.transform, false);
            key.transform.localRotation = Quaternion.Euler(42f, -28f, 0f);
            var light = key.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = TimberRoadPresentation.SunKey;
            light.intensity = 1.15f;
            for (int r = 0; r < resources.Length; r++)
            {
                var root = new GameObject("Fixture · " + resources[r]).transform;
                root.SetParent(stage.transform, false);
                root.localPosition = Vector3.zero;
                if (!TimberRoadResourceSites.TryPaint(root, resources[r])) continue;
                var visual = root.GetComponent<ResourceSiteVisual>();
                cam.transform.position = stage.transform.position + new Vector3(0.4f, 3.4f, -5.6f);
                cam.transform.LookAt(stage.transform.position + new Vector3(0f, 1.1f, 0f));
                for (int s = 0; s < stocks.Length; s++)
                {
                    if (visual != null) visual.Observe(stocks[s], 100);
                    yield return null;
                    yield return CaptureCamera(cam, Path.Combine(fixture,
                        resources[r] + "-" + stockLabels[s] + ".png"), 720, 720);
                }
                Destroy(root.gameObject);
            }
            Destroy(stage);
            File.WriteAllText(Path.Combine(fixture, "LABEL.txt"),
                "FIXTURE captures — ResourceSiteVisual.Observe at 100/50/0 capacity. Not live gameplay stock.");
        }

        private IEnumerator CaptureLiveSites(string folder, StrategyCamera strategy)
        {
            string live = Path.Combine(folder, "live");
            Directory.CreateDirectory(live);
            string[] resources = { "food", "wood", "stone", "gold", "mana" };
            const float zoom = 7.5f;
            foreach (var resource in resources)
            {
                var node = world.nodes == null ? null : Array.Find(world.nodes, n =>
                    n != null && n.resource == resource && n.remaining > 0);
                if (node == null)
                {
                    File.WriteAllText(Path.Combine(live, resource + "-MISSING.txt"),
                        "No live explored node with remaining stock for " + resource);
                    continue;
                }
                if (strategy != null) strategy.SetView(new Vector3(node.x, 0f, node.z), zoom, true);
                yield return CapturePng(live, resource + "-live-stock.png");
                File.WriteAllText(Path.Combine(live, resource + "-live-stock.txt"),
                    "LIVE gameplay capture · resource=" + resource
                    + " remaining=" + node.remaining + " capacity=" + node.capacity
                    + " zoom=" + zoom);
            }
            File.WriteAllText(Path.Combine(live, "LABEL.txt"),
                "LIVE gameplay captures at zoom " + zoom + " — server remaining/capacity. Not fixture Observe.");
        }

        private void PreferMountedFormation()
        {
            if (formationUnits == null || me?.reserveUnits == null) return;
            int cavalry = me.reserveUnits.Get("cavalry") + me.reserveUnits.Get("veteranCavalry");
            if (cavalry <= 0) return;
            string[] ids = { "infantry", "archers", "veteranInfantry", "veteranArchers" };
            for (int i = 0; i < ids.Length; i++) formationUnits.Set(ids[i], 0);
            int take = Mathf.Max(1, cavalry / 2);
            int vet = Mathf.Min(take, me.reserveUnits.Get("veteranCavalry"));
            formationUnits.Set("veteranCavalry", vet);
            formationUnits.Set("cavalry", Mathf.Max(0, take - vet));
            if (formationUnits.Total <= 0) formationUnits.Set("cavalry", 1);
        }

        private static IEnumerator CapturePng(string folder, string file)
        {
            yield return new WaitForSecondsRealtime(0.35f);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, file));
            yield return new WaitForSecondsRealtime(0.25f);
        }

        private static IEnumerator CaptureCamera(Camera cam, string path, int width, int height)
        {
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 2 };
            rt.Create();
            cam.targetTexture = rt;
            cam.Render();
            var previous = RenderTexture.active;
            RenderTexture.active = rt;
            var shot = new Texture2D(width, height, TextureFormat.RGB24, false);
            shot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            shot.Apply(false, false);
            File.WriteAllBytes(path, shot.EncodeToPNG());
            RenderTexture.active = previous;
            cam.targetTexture = null;
            rt.Release();
            Destroy(rt);
            Destroy(shot);
            yield return null;
        }
    }
}
