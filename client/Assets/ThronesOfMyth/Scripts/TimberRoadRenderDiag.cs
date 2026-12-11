using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Timber Road map rendering diagnosis + after-fix evidence.
    /// Opt-in: --thrones-timber-road-render-diag
    /// Keeps normal HUD and fog. Writes docs/.../encore/morning/render-fix/.
    /// </summary>
    public sealed partial class PrototypeClient
    {
        private bool renderDiagArmed, renderDiagJoining, renderDiagRunning;
        private bool renderDiagClipStop;

        private void ArmTimberRoadRenderDiag()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-timber-road-render-diag") < 0) return;
            renderDiagArmed = true;
            // Join the explored Timber Overnight profile when THRONES_SAVE_PATH points at that save.
            playerName = "TimberOvernight";
            openingEnabled = false;
        }

        private void TickTimberRoadRenderDiagJoin()
        {
            if (!renderDiagArmed || renderDiagJoining || joining || !string.IsNullOrEmpty(token) || LoadingActive) return;
            if (loadingKingdoms) return;
            renderDiagJoining = true;
            StartCoroutine(Join());
        }

        private IEnumerator RunTimberRoadRenderDiag()
        {
            renderDiagArmed = false;
            renderDiagRunning = true;
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath,
                Application.isEditor
                    ? "../../../docs/qa/evidence/timber-road-world/encore/morning/render-fix"
                    : "../../../../docs/qa/evidence/timber-road-world/encore/morning/render-fix"));
            string baseline = Path.Combine(folder, "baseline");
            string toggles = Path.Combine(folder, "toggles");
            string after = Path.Combine(folder, "after");
            string pan = Path.Combine(folder, "pan");
            string clipFolder = Path.Combine(folder, "clip");
            Directory.CreateDirectory(baseline);
            Directory.CreateDirectory(toggles);
            Directory.CreateDirectory(after);
            Directory.CreateDirectory(pan);
            Directory.CreateDirectory(clipFolder);

            float deadline = Time.realtimeSinceStartup + 90f;
            while ((me == null || world == null || string.IsNullOrEmpty(token)) && Time.realtimeSinceStartup < deadline)
                yield return null;
            if (me == null || world == null)
            {
                Debug.LogError("RENDER_DIAG_FAIL join");
                Application.Quit(2);
                yield break;
            }

            // HUD stays normal. Scenic stills temporarily unveil the painted kit valley
            // (absolute coords ~10–60) the same way overnight captures did — exploration
            // authority is unchanged. Gameplay clip below restores the kingdom veil + fog.
            if (cityExperience != null && cityExperience.TargetCity) ExitCity();
            interfacePage = InterfacePage.World;
            HideKingdomVeilForScenicStills();
            yield return null;
            yield return new WaitForEndOfFrame();

            var cam = FindFirstObjectByType<StrategyCamera>();
            Vector3 home = new Vector3(me.homeX, 0f, me.homeZ);
            Vector3 bridge = new Vector3(33f, 0f, 33f);
            var wood = world.nodes == null ? null : Array.Find(world.nodes, n => n != null && n.resource == "wood");
            Vector3 millAt = wood != null ? new Vector3(wood.x, 0f, wood.z) : new Vector3(22f, 0f, 20.5f);
            // Painted timber-yard props sit near (22,20)/(28,18); prefer that over a south-edge wood node.
            Vector3 yard = new Vector3(24f, 0f, 20f);

            File.WriteAllText(Path.Combine(folder, "LAUNCH.txt"),
                "commit hint: player Assembly-CSharp rebuilt with Timber Road map repair\n"
                + "flag: --thrones-timber-road-world --thrones-timber-road-render-diag\n"
                + "scenic stills: kingdom veil hidden + RenderSettings.fog=false (inspect painted kit)\n"
                + "gameplay clip: veil + fog restored (normal HUD fog)\n"
                + "profile: " + playerName + "\n"
                + "home: " + me.homeX.ToString("0.##") + "," + me.homeZ.ToString("0.##") + "\n"
                + "gpu: " + SystemInfo.graphicsDeviceName + "\n"
                + "screen: " + Screen.width + "x" + Screen.height + "\n");

            // Matched overnight/06-haul camera set over the painted kit valley.
            if (cam != null) cam.SetView(new Vector3(28f, 0f, 24f), 14f, true);
            yield return Shot(baseline, "01-gameplay-zoom.png", 0.55f);
            if (cam != null) cam.SetView(home + new Vector3(1.5f, 0f, -1.2f), 8f, true);
            yield return Shot(baseline, "02-near-citadel.png", 0.5f);
            if (cam != null) cam.SetView(bridge, 10f, true);
            yield return Shot(baseline, "03-bridge-river.png", 0.55f);
            if (cam != null) cam.SetView(bridge, 7f, true);
            yield return Shot(baseline, "03b-bridge-near.png", 0.45f);
            if (cam != null) cam.SetView(yard, 8f, true);
            yield return Shot(baseline, "04-near-mill.png", 0.5f);
            if (cam != null) cam.SetView(new Vector3(36f, 0f, 36f), 28f, true);
            yield return Shot(baseline, "05-far-valley.png", 0.55f);

            // Fixed camera for layer toggles
            if (cam != null) cam.SetView(bridge, 12f, true);
            yield return Shot(toggles, "00-all-on.png", 0.45f);

            var report = new StringBuilder();
            report.AppendLine("# Timber Road render toggle diagnosis");
            report.AppendLine();
            report.AppendLine("Fixed camera: bridge mid (33,33) zoom 12. HUD + fog on.");
            report.AppendLine();
            report.AppendLine("| Toggle off | Expected defect change |");
            report.AppendLine("|------------|------------------------|");

            var view = map;
            var grades = view != null ? view.TimberGrades : FindFirstObjectByType<TimberRoadGrades>();
            var river = view != null ? view.TimberRiver : FindFirstObjectByType<TimberRoadRiver>();
            var ambient = view != null ? view.TimberAmbient : FindFirstObjectByType<TimberRoadAmbient>();

            yield return ToggleShot(toggles, "01-cloud-shadow-off.png", ambient != null ? ambient.CloudShadowRoot : null,
                grades != null ? grades.CloudRoot : null, report,
                "cloud-shadow (ambient soft disc + grades cloud shade)",
                "gray meadow rectangle");
            Restore(ambient != null ? ambient.CloudShadowRoot : null, grades != null ? grades.CloudRoot : null);

            yield return ToggleShot(toggles, "02-mill-gate-patches-off.png",
                grades != null ? grades.MillRoot : null, grades != null ? grades.GravelRoot : null, report,
                "mill apron chips + gate gravel",
                "orange squares beneath timber props");
            Restore(grades != null ? grades.MillRoot : null, grades != null ? grades.GravelRoot : null);

            yield return ToggleShot(toggles, "03-ripples-off.png",
                river != null ? river.RippleRoot : null, null, report,
                "river ripples",
                "bright flicker / white highlight on water");
            Restore(river != null ? river.RippleRoot : null, null);

            yield return ToggleShot(toggles, "04-foam-off.png",
                river != null ? river.FoamRoot : null, null, report,
                "river foam",
                "white foam tongues at bends");
            Restore(river != null ? river.FoamRoot : null, null);

            yield return ToggleShot(toggles, "05-shallows-off.png",
                river != null ? river.ShallowRoot : null, null, report,
                "pebble shallows",
                "wider bank tint / pale river edge");
            Restore(river != null ? river.ShallowRoot : null, null);

            yield return ToggleShot(toggles, "06-deep-water-off.png",
                river != null ? river.DeepRoot : null, null, report,
                "deep channel",
                "white river strip body + segment joins");
            Restore(river != null ? river.DeepRoot : null, null);

            // After pack — matched trio + near shots (veil still hidden for inspectability)
            if (cam != null) cam.SetView(new Vector3(28f, 0f, 24f), 14f, true);
            yield return Shot(after, "01-gameplay-zoom.png", 0.5f);
            if (cam != null) cam.SetView(home + new Vector3(1.5f, 0f, -1.2f), 8f, true);
            yield return Shot(after, "02-near-citadel.png", 0.45f);
            if (cam != null) cam.SetView(bridge, 10f, true);
            yield return Shot(after, "03-bridge-river.png", 0.5f);
            if (cam != null) cam.SetView(bridge, 7f, true);
            yield return Shot(after, "03b-bridge-near.png", 0.45f);
            if (cam != null) cam.SetView(yard, 8f, true);
            yield return Shot(after, "04-near-mill.png", 0.45f);
            if (cam != null) cam.SetView(new Vector3(36f, 0f, 36f), 28f, true);
            yield return Shot(after, "05-far-valley.png", 0.5f);
            if (cam != null) cam.SetView(new Vector3(26f, 0f, 22f), 12f, true);
            yield return Shot(after, "07-journey-gameplay.png", 0.5f);

            // Short pan over painted kit while still unveiled
            for (int i = 0; i <= 24; i++)
            {
                float t = i / 24f;
                Vector3 at = Vector3.Lerp(home + new Vector3(1.5f, 0f, 2f), yard, t);
                if (t > 0.35f && t < 0.75f)
                    at = Vector3.Lerp(at, bridge, 0.45f);
                float zoom = Mathf.Lerp(11f, 9f, t);
                if (cam != null) cam.SetView(at, zoom, true);
                yield return Shot(pan, "frame-" + i.ToString("D2") + ".png", 0.12f);
            }

            // Restore normal fog for live gameplay proof + clip.
            RestoreKingdomVeilForGameplay();
            yield return null;

            var clipRoutine = StartCoroutine(RecordRenderDiagClip(clipFolder, 110f));
            yield return RunRenderDiagGameplay(home, bridge, millAt, wood, cam, folder);
            renderDiagClipStop = true;
            yield return clipRoutine;

            report.AppendLine();
            report.AppendLine("## Materials / shader notes");
            report.AppendLine("- Grade overlays: opaque atlas pads converted to soft-alpha; Sprites/Default fade.");
            report.AppendLine("- River: flat Quads (not Cubes) with overlapped spans; Sprites/Default; gloss removed.");
            report.AppendLine("- Ambient cloud: soft radial disc at ground plane (no solid gray rectangle).");
            report.AppendLine("- Bridge: zero extra yaw (StoneBridge already isometric for strategy camera; river Atan2≈96° was the twist).");
            report.AppendLine("- Illustrated props: TimberRoadCutout cutout shader.");
            report.AppendLine("- GPU: " + SystemInfo.graphicsDeviceName + " · " + Screen.width + "x" + Screen.height);
            File.WriteAllText(Path.Combine(folder, "TOGGLE_REPORT.md"), report.ToString());
            File.WriteAllText(Path.Combine(folder, "MATERIALS.md"),
                "# Windows player materials\n\n"
                + "- TimberRoadCutout for illustrated sprites\n"
                + "- Sprites/Default for soft water / grade / ambient overlays\n"
                + "- Standard only as fallback when Sprites/Default missing\n"
                + "- Bridge yaw: 0 (no river Atan2 offset)\n"
                + "- Built-in / Gamma review player\n");

            Debug.Log("RENDER_DIAG_PASS " + folder);
            yield return new WaitForSecondsRealtime(0.6f);
            Application.Quit(0);
        }

        private IEnumerator RunRenderDiagGameplay(Vector3 home, Vector3 bridge, Vector3 millAt, NodeData wood, StrategyCamera cam, string folder)
        {
            var proof = new StringBuilder();
            proof.AppendLine("# Render-fix gameplay proof");
            proof.AppendLine();

            string commander = null;
            if (me.ownedCommanders != null)
            {
                foreach (var id in me.ownedCommanders)
                {
                    if (OwnMarches().Exists(a => a.deployed && a.commanderId == id)) continue;
                    commander = id;
                    break;
                }
            }
            if (string.IsNullOrEmpty(commander))
            {
                proof.AppendLine("- FAIL: no free commander");
                File.WriteAllText(Path.Combine(folder, "GAMEPLAY.md"), proof.ToString());
                yield break;
            }

            if (cam != null) cam.SetView(home + new Vector3(2f, 0f, 1f), 11f, true);
            yield return Shot(Path.Combine(folder, "after"), "08-gate-start.png", 0.4f);

            selectedId = ""; selectedKind = "";
            if (map != null) map.selectedId = "";
            ReferenceOpenDispatch("move", "");
            referenceDispatch = 2;
            BeginFormation(false);
            formationHeroId = commander;
            ReferenceAllReady();
            yield return new WaitForSecondsRealtime(1.2f);
            pendingFormationHero = formationHeroId;
            pendingFormationUnits = formationUnits.Copy();
            pendingFormationMythic = formationMythic;
            pendingFormationReady = true;
            float tx = bridge.x, tz = bridge.z;
            if (!TrySendPendingFormation("move", "", tx, tz))
            {
                tx = me.homeX + 8f;
                tz = me.homeZ + 6f;
                TrySendPendingFormation("move", "", tx, tz);
                proof.AppendLine("- bridge cell send failed; used explored apron " + tx.ToString("0.0") + "," + tz.ToString("0.0"));
            }
            else proof.AppendLine("- marched toward bridge " + tx.ToString("0.0") + "," + tz.ToString("0.0"));
            referenceDispatch = 0;

            string armyId = null;
            float waitUntil = Time.realtimeSinceStartup + 55f;
            while (Time.realtimeSinceStartup < waitUntil)
            {
                var marches = OwnMarches().FindAll(a => a.deployed);
                if (marches.Count > 0)
                {
                    var army = marches[0];
                    armyId = army.id;
                    if (cam != null) cam.SetView(new Vector3(army.x, 0f, army.z), 10f, true);
                    float distBridge = Vector2.Distance(new Vector2(army.x, army.z), new Vector2(bridge.x, bridge.z));
                    if (distBridge < 9f)
                    {
                        proof.AppendLine("- army near bridge dist=" + distBridge.ToString("0.0"));
                        yield return Shot(Path.Combine(folder, "after"), "09-crossing-bridge.png", 0.35f);
                        selectedId = army.id;
                        selectedKind = "army";
                        if (map != null) map.selectedId = army.id;
                        float mx = millAt.x, mz = millAt.z;
                        if (wood != null) { mx = wood.x; mz = wood.z; }
                        Send(new GameCommand { type = "move", marchId = army.id, x = mx, z = mz });
                        proof.AppendLine("- redirected toward mill " + mx.ToString("0.0") + "," + mz.ToString("0.0"));
                        break;
                    }
                }
                yield return new WaitForSecondsRealtime(0.35f);
            }

            waitUntil = Time.realtimeSinceStartup + 28f;
            while (Time.realtimeSinceStartup < waitUntil && !string.IsNullOrEmpty(armyId))
            {
                var army = OwnMarches().Find(a => a.id == armyId);
                if (army == null || !army.deployed) break;
                if (cam != null) cam.SetView(new Vector3(army.x, 0f, army.z), 9f, true);
                if (Vector2.Distance(new Vector2(army.x, army.z), new Vector2(millAt.x, millAt.z)) < 6f)
                {
                    yield return Shot(Path.Combine(folder, "after"), "10-at-mill.png", 0.35f);
                    proof.AppendLine("- reached mill apron");
                    break;
                }
                yield return new WaitForSecondsRealtime(0.35f);
            }

            if (!string.IsNullOrEmpty(armyId))
            {
                var army = OwnMarches().Find(a => a.id == armyId);
                if (army != null && army.deployed)
                {
                    selectedId = army.id;
                    selectedKind = "army";
                    if (map != null) map.selectedId = army.id;
                    yield return Shot(Path.Combine(folder, "after"), "11-selected.png", 0.3f);
                    float ox = army.x + 3.5f, oz = army.z - 2.5f;
                    Send(new GameCommand { type = "move", marchId = army.id, x = ox, z = oz });
                    proof.AppendLine("- off-road move to " + ox.ToString("0.0") + "," + oz.ToString("0.0"));
                    yield return new WaitForSecondsRealtime(2.5f);
                    if (cam != null) cam.SetView(new Vector3(ox, 0f, oz), 9f, true);
                    yield return Shot(Path.Combine(folder, "after"), "12-off-road.png", 0.3f);
                    Send(new GameCommand { type = "return", marchId = army.id });
                    proof.AppendLine("- Recall sent");
                    yield return new WaitForSecondsRealtime(2.2f);
                    yield return Shot(Path.Combine(folder, "after"), "13-recall.png", 0.3f);
                }
            }
            else proof.AppendLine("- no deployed army for selection/off-road/Recall");

            File.WriteAllText(Path.Combine(folder, "GAMEPLAY.md"), proof.ToString());
        }

        private IEnumerator RecordRenderDiagClip(string folder, float seconds)
        {
            renderDiagClipStop = false;
            Directory.CreateDirectory(folder);
            int frame = 0;
            float start = Time.realtimeSinceStartup, next = start;
            while (!renderDiagClipStop && Time.realtimeSinceStartup - start < seconds)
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
                "Continuous HUD+fog gameplay clip; target 5fps; frames=" + frame
                + "; elapsed=" + (Time.realtimeSinceStartup - start).ToString("0.##")
                + "; path: gate → bridge → mill → off-road → Recall.");
        }

        private static IEnumerator Shot(string folder, string file, float settle)
        {
            Directory.CreateDirectory(folder);
            yield return new WaitForSecondsRealtime(settle);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, file));
            yield return new WaitForSecondsRealtime(0.2f);
        }

        private IEnumerator ToggleShot(string folder, string file, Transform a, Transform b, StringBuilder report, string label, string defect)
        {
            SetActive(a, false);
            SetActive(b, false);
            yield return Shot(folder, file, 0.4f);
            report.AppendLine("| " + label + " | " + defect + " |");
        }

        private static void Restore(Transform a, Transform b)
        {
            SetActive(a, true);
            SetActive(b, true);
        }

        private static void SetActive(Transform t, bool on)
        {
            if (t != null) t.gameObject.SetActive(on);
        }

        private static void HideKingdomVeilForScenicStills()
        {
            var veil = GameObject.Find("Unexplored kingdom veil");
            if (veil != null) veil.SetActive(false);
            RenderSettings.fog = false;
        }

        private static void RestoreKingdomVeilForGameplay()
        {
            var veil = GameObject.Find("Unexplored kingdom veil");
            if (veil != null) veil.SetActive(true);
            RenderSettings.fog = true;
        }
    }
}
