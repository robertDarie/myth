using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ThronesOfMyth
{
    public sealed partial class PrototypeClient
    {
        private bool worldV2CaptureArmed;
        private bool worldV2JoinStarted;
        private bool worldV2LegacyArmed;

        private void LateUpdate()
        {
            if (WorldV2Presentation.Enabled)
            {
                if (Input.GetKeyDown(KeyCode.F9)) WorldV2Presentation.ToggleHud();
                if (map != null)
                    map.occluded = point => InterfaceBlocksPoint(new Vector3(point.x, Screen.height - point.y, 0)) || WorldV2Host.LabelBlocked(point);
                if (Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-world-v2-capture") >= 0)
                    ArmWorldV2Capture();
            }
            else if (!worldV2LegacyArmed && HasLaunchFlag("--thrones-legacy-perf"))
            {
                worldV2LegacyArmed = true;
                StartCoroutine(LegacyPerf());
            }
            else if (!worldV2LegacyArmed && Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-legacy-compare") >= 0)
            {
                worldV2LegacyArmed = true;
                StartCoroutine(LegacyCompareShot());
            }
        }

        private void ArmWorldV2Capture()
        {
            if (worldV2CaptureArmed || joining || loadingKingdoms || LoadingActive) return;
            if (string.IsNullOrEmpty(token))
            {
                if (worldV2JoinStarted) return;
                string path = WorldV2Host.Arg("--thrones-world-v2-resume");
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    var resume = JsonUtility.FromJson<WorldV2Resume>(File.ReadAllText(path));
                    if (resume != null && !string.IsNullOrEmpty(resume.token))
                    {
                        if (!string.IsNullOrEmpty(resume.name)) playerName = resume.name;
                        PlayerPrefs.SetString(SessionKey, resume.token);
                        PlayerPrefs.SetString("ThronesOfMyth.name", playerName);
                        PlayerPrefs.Save();
                    }
                }
                worldV2JoinStarted = true;
                StartCoroutine(Join());
                return;
            }
            worldV2CaptureArmed = true;
            StartCoroutine(WorldV2Capture());
        }

        [System.Serializable] private sealed class WorldV2Resume { public string name; public string token; }

        private IEnumerator LegacyCompareShot()
        {
            if (string.IsNullOrEmpty(token))
            {
                string path = WorldV2Host.Arg("--thrones-world-v2-resume");
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    var resume = JsonUtility.FromJson<WorldV2Resume>(File.ReadAllText(path));
                    if (resume != null && !string.IsNullOrEmpty(resume.token))
                    {
                        if (!string.IsNullOrEmpty(resume.name)) playerName = resume.name;
                        PlayerPrefs.SetString(SessionKey, resume.token);
                        PlayerPrefs.SetString("ThronesOfMyth.name", playerName);
                        PlayerPrefs.Save();
                    }
                }
                StartCoroutine(Join());
            }
            float deadline = Time.realtimeSinceStartup + 40f;
            while ((me == null || world == null) && Time.realtimeSinceStartup < deadline) yield return null;
            if (me == null) { Debug.LogError("WorldV2 legacy compare failed to join"); Application.Quit(2); yield break; }
            yield return new WaitForSecondsRealtime(2f);
            FocusGameplay(me.homeX, me.homeZ, 14f);
            yield return new WaitForSecondsRealtime(1f);
            string root = WorldV2Host.Arg("--thrones-world-v2-out");
            if (string.IsNullOrEmpty(root)) root = Path.Combine(Application.persistentDataPath, "world-v2");
            Directory.CreateDirectory(Path.Combine(root, "02-legacy-comparison"));
            yield return SavePng(Path.Combine(root, "02-legacy-comparison", "legacy-normal-1600x900.png"));
            Debug.Log("WorldV2 legacy compare saved");
            Application.Quit(0);
        }

        private IEnumerator WorldV2Capture()
        {
            string root = WorldV2Host.Arg("--thrones-world-v2-out");
            if (string.IsNullOrEmpty(root)) root = Path.Combine(Application.persistentDataPath, "world-v2");
            foreach (var folder in new[] { "01-road", "01-river-diagnostics", "02-material-slots", "03-terrain", "04-road-and-river", "05-bridge", "06-buildings", "07-vegetation", "08-normal-gameplay", "09-hud-off", "10-near-normal-far", "11-gameplay-frames", "12-performance", "13-remaining-defects", "layout" })
                Directory.CreateDirectory(Path.Combine(root, folder));
            float deadline = Time.realtimeSinceStartup + 45f;
            while ((me == null || world == null || WorldV2Host.Instance == null) && Time.realtimeSinceStartup < deadline) yield return null;
            if (me == null || WorldV2Host.Instance == null)
            {
                Debug.LogError("WorldV2 capture failed to join");
                Application.Quit(2);
                yield break;
            }
            float readyAt = Time.realtimeSinceStartup;
            if (HasLaunchFlag("--thrones-world-v2-perf"))
            {
                yield return new WaitForSecondsRealtime(1.5f);
                var idle = new List<float>();
                float sampleEnd = Time.realtimeSinceStartup + 6f;
                while (Time.realtimeSinceStartup < sampleEnd)
                {
                    yield return null;
                    idle.Add(Time.unscaledDeltaTime * 1000f);
                }
                WritePerf(Path.Combine(root, "12-performance", "v2-idle.json"), readyAt, false, idle);
                Debug.Log("WorldV2 idle perf buildMs " + WorldV2World.BuildMs.ToString("0"));
                Application.Quit(0);
                yield break;
            }
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-world-v2-stills") >= 0)
            {
                int ground = WorldV2Presentation.GroundResolution;
                FocusGameplay(WorldV2Host.Instance.Span.center.x, WorldV2Host.Instance.Span.center.y, 14f);
                yield return new WaitForSecondsRealtime(0.8f);
                yield return SavePng(Path.Combine(root, "03-terrain", "ground-" + ground + "-1600x900.png"));
                FocusGameplay(WorldV2Host.Instance.Span.center.x, WorldV2Host.Instance.Span.center.y, 6f);
                yield return new WaitForSecondsRealtime(0.4f);
                yield return SavePng(Path.Combine(root, "03-terrain", "ground-" + ground + "-near-1600x900.png"));
                Debug.Log("WorldV2 stills " + ground);
                Application.Quit(0);
                yield break;
            }
            yield return new WaitForSecondsRealtime(0.4f);
            var span = WorldV2Host.Instance.Span;
            Vector3 bridge = new Vector3(span.center.x, 0f, span.center.y);
            FocusGameplay(bridge.x, bridge.z, 14f);
            yield return new WaitForSecondsRealtime(0.8f);
            yield return SavePng(Path.Combine(root, "08-normal-gameplay", "G-normal-1600x900-hud-on.png"));
            yield return SavePng(Path.Combine(root, "10-near-normal-far", "G-normal-1600x900.png"));
            WorldV2Presentation.SetHud(true);
            yield return null;
            yield return SavePng(Path.Combine(root, "09-hud-off", "G-hudless-1600x900.png"));
            WorldV2Presentation.SetHud(false);
            yield return null;
            FocusGameplay(bridge.x, bridge.z, 6f);
            yield return new WaitForSecondsRealtime(0.4f);
            yield return SavePng(Path.Combine(root, "10-near-normal-far", "G-near-1600x900.png"));
            FocusGameplay(bridge.x, bridge.z, 24f);
            yield return new WaitForSecondsRealtime(0.4f);
            yield return SavePng(Path.Combine(root, "10-near-normal-far", "G-far-1600x900.png"));
            FocusGameplay(me.homeX, me.homeZ, 14f);
            yield return new WaitForSecondsRealtime(0.4f);
            yield return SavePng(Path.Combine(root, "06-buildings", "citadel-1600x900.png"));
            yield return SavePng(Path.Combine(root, "03-terrain", "meadow-normal-1600x900.png"));
            FocusGameplay(bridge.x, bridge.z, 14f);
            yield return new WaitForSecondsRealtime(0.3f);
            yield return SavePng(Path.Combine(root, "04-road-and-river", "road-river-before-reveal.png"));
            yield return SavePng(Path.Combine(root, "08-normal-gameplay", "fog-before-scout.png"));

            Send(new GameCommand { type = "scout-send", x = WorldV2Journey.WoodX, z = WorldV2Journey.WoodZ });
            deadline = Time.realtimeSinceStartup + 150f;
            bool revealed = false;
            while (Time.realtimeSinceStartup < deadline)
            {
                if (world.nodes != null && Array.Find(world.nodes, n => n != null && n.id == WorldV2Journey.WoodId && n.remaining > 0) != null)
                {
                    revealed = true;
                    break;
                }
                yield return new WaitForSecondsRealtime(0.5f);
            }
            File.WriteAllText(Path.Combine(root, "13-remaining-defects", "scout-reveal.txt"), revealed ? "West wood revealed by scout-send. Gather is legal." : "BLOCKED: scout did not reveal " + WorldV2Journey.WoodId + " within 150s. Status " + status);
            if (!revealed)
            {
                Debug.LogError("WorldV2 wood stayed concealed");
                Application.Quit(2);
                yield break;
            }
            FocusGameplay(span.wood.x, span.wood.y, 14f);
            yield return new WaitForSecondsRealtime(0.5f);
            yield return SavePng(Path.Combine(root, "06-buildings", "timber-mill-1600x900.png"));
            yield return SavePng(Path.Combine(root, "07-vegetation", "valley-dressing-1600x900.png"));
            FocusGameplay(bridge.x, bridge.z, 14f);
            yield return new WaitForSecondsRealtime(0.4f);
            yield return SavePng(Path.Combine(root, "04-road-and-river", "road-river-explored.png"));
            yield return SavePng(Path.Combine(root, "05-bridge", "deck-before-army.png"));
            yield return SavePng(Path.Combine(root, "08-normal-gameplay", "G-clear-explored-1600x900.png"));
            WorldV2Presentation.SetHud(true);
            yield return null;
            yield return SavePng(Path.Combine(root, "09-hud-off", "explored-hud-off.png"));
            WorldV2Presentation.SetHud(false);
            yield return null;
            yield return RoadDiagnostics(root, span);
            yield return RiverDiagnostics(root, span);

            WorldV2Host.FrameMs.Clear();
            yield return new WaitForSecondsRealtime(3f);
            WritePerf(Path.Combine(root, "12-performance", "frame-sample.json"), readyAt, false, null);

            string commander = null;
            foreach (var id in me.ownedCommanders)
                if (!OwnMarches().Exists(a => a.deployed && a.commanderId == id)) { commander = id; break; }
            if (string.IsNullOrEmpty(commander))
            {
                Debug.LogError("WorldV2 no commander");
                Application.Quit(2);
                yield break;
            }
            int beforeWood = me.wood;
            var baseline = new HashSet<string>();
            if (me.reports != null) foreach (var report in me.reports) if (report != null && !string.IsNullOrEmpty(report.id)) baseline.Add(report.id);
            selectedId = WorldV2Journey.WoodId;
            selectedKind = "node";
            map.selectedId = selectedId;
            BeginFormation(false);
            formationHeroId = commander;
            ReferenceAllReady();
            yield return null;
            pendingFormationHero = formationHeroId;
            pendingFormationUnits = formationUnits.Copy();
            pendingFormationMythic = formationMythic;
            pendingFormationReady = true;
            if (!TrySendPendingFormation("gather", WorldV2Journey.WoodId))
            {
                File.WriteAllText(Path.Combine(root, "13-remaining-defects", "gather-send.txt"), "BLOCKED send: " + status);
                Debug.LogError("WorldV2 gather send failed " + status);
                Application.Quit(2);
                yield break;
            }
            referenceDispatch = 0;
            interfacePage = InterfacePage.World;
            bool recording = false;
            if (HasLaunchFlag("--thrones-world-v2-record"))
            {
                string videoDir = Path.Combine(root, "_video-frames");
                Directory.CreateDirectory(videoDir);
                recording = true;
                StartCoroutine(RecordJourney(videoDir, () => recording));
            }
            string armyId = null;
            bool entered = false, left = false, recalled = false;
            deadline = Time.realtimeSinceStartup + 180f;
            float clipStart = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup < deadline)
            {
                var army = OwnMarches().Find(a => a.deployed && a.commanderId == commander);
                if (army != null)
                {
                    armyId = army.id;
                    activeMarchId = army.id;
                    FocusGameplay(army.x, army.z, 14f);
                    var point = new Vector2(army.x, army.z);
                    bool inside = WorldV2Journey.Inside(point, span, 0.35f, 0.25f);
                    if (inside && !entered)
                    {
                        entered = true;
                        yield return SavePng(Path.Combine(root, "05-bridge", "army-on-deck.png"));
                        FocusGameplay(army.x, army.z, 6f);
                        yield return new WaitForSecondsRealtime(0.15f);
                        yield return SavePng(Path.Combine(root, "05-bridge", "army-on-deck-close.png"));
                        FocusGameplay(army.x, army.z, 14f);
                    }
                    if (entered && !inside && WorldV2Journey.Along(point, span) > 1.6f && !left)
                    {
                        left = true;
                        yield return SavePng(Path.Combine(root, "05-bridge", "army-exited-toward-mill.png"));
                    }
                    if (CargoTotal(army) > 0 && !recalled)
                    {
                        recalled = true;
                        yield return SavePng(Path.Combine(root, "08-normal-gameplay", "gathering.png"));
                        Send(new GameCommand { type = "return", marchId = army.id });
                    }
                }
                bool home = armyId != null && OwnMarches().TrueForAll(a => a.id != armyId || !a.deployed);
                var delivered = me.reports == null ? null : Array.Find(me.reports, r => r != null && !baseline.Contains(r.id) && r.armyId == armyId && r.outcome == "Delivered");
                if (recalled && home && delivered != null) break;
                yield return new WaitForSecondsRealtime(0.25f);
            }
            recording = false;
            yield return new WaitForSecondsRealtime(0.5f);
            FocusGameplay(me.homeX, me.homeZ, 14f);
            yield return new WaitForSecondsRealtime(0.6f);
            yield return SavePng(Path.Combine(root, "08-normal-gameplay", "returned-home.png"));
            bool crossed = WorldV2Host.Instance != null && WorldV2Host.Instance.CrossedBothEnds;
            File.WriteAllText(Path.Combine(root, "05-bridge", "crossing-verdict.txt"),
                "enteredShot " + entered + "\nexitedShot " + left + "\nrecalled " + recalled + "\ncrossedBothEnds " + crossed
                + "\nwoodBefore " + beforeWood + "\nwoodAfter " + me.wood
                + "\nclipSeconds " + (Time.realtimeSinceStartup - clipStart).ToString("0.0")
                + "\nNo client redirect. Positions are server army.x/z.");
            WritePerf(Path.Combine(root, "12-performance", "after-march.json"), readyAt, true, null);

            Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);
            yield return new WaitForSecondsRealtime(1f);
            FocusGameplay(bridge.x, bridge.z, 14f);
            yield return new WaitForSecondsRealtime(0.5f);
            yield return SavePng(Path.Combine(root, "10-near-normal-far", "G-normal-1920x1080.png"));
            yield return SavePng(Path.Combine(root, "08-normal-gameplay", "G-normal-1920x1080-hud-on.png"));
            FocusGameplay(bridge.x, bridge.z, 6f);
            yield return new WaitForSecondsRealtime(0.3f);
            yield return SavePng(Path.Combine(root, "10-near-normal-far", "G-near-1920x1080.png"));
            FocusGameplay(bridge.x, bridge.z, 24f);
            yield return new WaitForSecondsRealtime(0.3f);
            yield return SavePng(Path.Combine(root, "10-near-normal-far", "G-far-1920x1080.png"));
            Debug.Log("WorldV2 capture complete crossed=" + crossed);
            Application.Quit(crossed ? 0 : 3);
        }

        private IEnumerator RecordJourney(string folder, System.Func<bool> recording)
        {
            int frame = 0;
            float start = Time.realtimeSinceStartup;
            float next = start;
            int dropped = 0;
            while (recording())
            {
                yield return new WaitForEndOfFrame();
                if (Time.realtimeSinceStartup + 0.001f < next) continue;
                if (Time.realtimeSinceStartup > next + (1f / 30f)) dropped++;
                var image = ScreenCapture.CaptureScreenshotAsTexture();
                try { File.WriteAllBytes(Path.Combine(folder, frame.ToString("D5") + ".jpg"), image.EncodeToJPG(85)); }
                finally { Destroy(image); }
                frame++;
                next = start + frame * (1f / 30f);
            }
            float elapsed = Mathf.Max(0.001f, Time.realtimeSinceStartup - start);
            File.WriteAllText(Path.Combine(folder, "capture.txt"),
                "frames " + frame + "\nelapsed " + elapsed.ToString("0.00")
                + "\nactualFps " + (frame / elapsed).ToString("0.00")
                + "\nlateFrames " + dropped
                + "\nCadence is real captured frames. Frames were not duplicated to invent 30 fps.");
        }

        private IEnumerator SavePng(string path)
        {
            yield return new WaitForEndOfFrame();
            var image = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(path, image.EncodeToPNG()); }
            finally { Destroy(image); }
            yield return null;
        }

        private static bool HasLaunchFlag(string name)
        {
            return Array.IndexOf(Environment.GetCommandLineArgs(), name) >= 0;
        }

        private IEnumerator LegacyPerf()
        {
            if (string.IsNullOrEmpty(token))
            {
                string path = WorldV2Host.Arg("--thrones-world-v2-resume");
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    var resume = JsonUtility.FromJson<WorldV2Resume>(File.ReadAllText(path));
                    if (resume != null && !string.IsNullOrEmpty(resume.token))
                    {
                        if (!string.IsNullOrEmpty(resume.name)) playerName = resume.name;
                        PlayerPrefs.SetString(SessionKey, resume.token);
                        PlayerPrefs.SetString("ThronesOfMyth.name", playerName);
                        PlayerPrefs.Save();
                    }
                }
                StartCoroutine(Join());
            }
            float deadline = Time.realtimeSinceStartup + 40f;
            while ((me == null || world == null) && Time.realtimeSinceStartup < deadline) yield return null;
            if (me == null) { Debug.LogError("WorldV2 legacy perf failed to join"); Application.Quit(2); yield break; }
            float readyAt = Time.realtimeSinceStartup;
            FocusGameplay(me.homeX, me.homeZ, 14f);
            yield return new WaitForSecondsRealtime(1.5f);
            var idle = new List<float>();
            float sampleEnd = Time.realtimeSinceStartup + 6f;
            while (Time.realtimeSinceStartup < sampleEnd)
            {
                yield return null;
                idle.Add(Time.unscaledDeltaTime * 1000f);
            }
            string root = WorldV2Host.Arg("--thrones-world-v2-out");
            if (string.IsNullOrEmpty(root)) root = Path.Combine(Application.persistentDataPath, "world-v2");
            Directory.CreateDirectory(Path.Combine(root, "12-performance"));
            WritePerf(Path.Combine(root, "12-performance", "legacy-idle.json"), readyAt, false, idle);
            Debug.Log("WorldV2 legacy idle perf");
            Application.Quit(0);
        }

        private IEnumerator RoadDiagnostics(string root, WorldV2Journey.Span span)
        {
            string folder = Path.Combine(root, "01-road");
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "road-normals.txt"), WorldV2World.RoadFacingText);
            WorldV2Art.WriteRuntimeMatrix(Path.Combine(root, "02-material-slots", "runtime-matrix.json"), span);
            WorldV2World.WriteBlendMasks(Path.Combine(root, "02-material-slots"), span);
            var road = WorldV2World.ValleyRoot != null ? WorldV2World.ValleyRoot.Find("Valley road") : null;
            var renderer = road != null ? road.GetComponent<Renderer>() : null;
            if (renderer == null)
            {
                Debug.LogError("WorldV2 road renderer missing");
                yield break;
            }
            var original = renderer.sharedMaterial;
            var ground = Shader.Find("ThronesOfMyth/WorldV2Ground");
            FocusGameplay(span.center.x, span.center.y, 14f);
            WorldV2World.SetVisible(name => name == "Valley road" || name == "WorldV2 distant plain");
            if (ground != null)
            {
                var solid = new Material(ground);
                solid.SetFloat("_Splat", 0f);
                solid.mainTexture = Texture2D.whiteTexture;
                solid.color = new Color(0.82f, 0.46f, 0.12f, 1f);
                renderer.sharedMaterial = solid;
                yield return new WaitForSecondsRealtime(0.35f);
                yield return SavePng(Path.Combine(folder, "road-only-solid.png"));
            }
            renderer.sharedMaterial = original;
            yield return new WaitForSecondsRealtime(0.25f);
            yield return SavePng(Path.Combine(folder, "road-only.png"));
            FocusGameplay(span.center.x, span.center.y, 24f);
            yield return new WaitForSecondsRealtime(0.25f);
            yield return SavePng(Path.Combine(folder, "road-route.png"));
            var marked = new Material(original);
            marked.SetFloat("_DebugNormals", 1f);
            renderer.sharedMaterial = marked;
            FocusGameplay(span.center.x, span.center.y, 14f);
            yield return new WaitForSecondsRealtime(0.25f);
            yield return SavePng(Path.Combine(folder, "road-normals.png"));
            renderer.sharedMaterial = original;
            WorldV2World.SetVisible(name => true);
            FocusGameplay(span.center.x, span.center.y, 14f);
            yield return null;
        }

        private IEnumerator RiverDiagnostics(string root, WorldV2Journey.Span span)
        {
            string folder = Path.Combine(root, "01-river-diagnostics");
            Directory.CreateDirectory(folder);
            string survey = WorldV2Channel.Survey(span, out _, out _);
            File.WriteAllText(Path.Combine(folder, "clearance.txt"), survey);
            var section = WorldV2Channel.CrossSection(span);
            try { File.WriteAllBytes(Path.Combine(folder, "cross-section.png"), section.EncodeToPNG()); }
            finally { Destroy(section); }
            WorldV2Channel.WriteRuntimeLayout(Path.Combine(root, "layout", "valley-runtime.json"), span);
            FocusGameplay(span.center.x, span.center.y, 14f);
            WorldV2World.SetVisible(name => name == "Valley terrain" || name == "WorldV2 distant plain");
            yield return new WaitForSecondsRealtime(0.45f);
            yield return SavePng(Path.Combine(folder, "terrain-only.png"));
            WorldV2World.SetVisible(name => name == "Valley river" || name == "WorldV2 distant plain");
            yield return new WaitForSecondsRealtime(0.3f);
            yield return SavePng(Path.Combine(folder, "water-only.png"));
            WorldV2World.SetVisible(name => name == "Valley terrain" || name == "Valley river" || name == "WorldV2 distant plain");
            yield return new WaitForSecondsRealtime(0.3f);
            yield return SavePng(Path.Combine(folder, "terrain-and-water.png"));
            WorldV2World.SetVisible(name => true);
            float falls = (WorldV2Channel.FallsLip + WorldV2Channel.FallsPool) * 0.5f;
            Vector2 at = WorldV2Channel.RiverPoint(span, falls, 0f);
            FocusGameplay(at.x, at.y, 8f);
            yield return new WaitForSecondsRealtime(0.35f);
            yield return SavePng(Path.Combine(folder, "waterfall.png"));
            FocusGameplay(span.center.x, span.center.y, 14f);
            yield return new WaitForSecondsRealtime(0.25f);
            yield return SavePng(Path.Combine(folder, "gameplay.png"));
        }

        private void WritePerf(string path, float readyAt, bool after, List<float> samples)
        {
            if (samples == null) samples = WorldV2Host.FrameMs;
            float median = 0f, p95 = 0f;
            if (samples.Count > 8)
            {
                var copy = new List<float>(samples);
                copy.Sort();
                median = copy[copy.Count / 2];
                p95 = copy[Mathf.Clamp(Mathf.RoundToInt((copy.Count - 1) * 0.95f), 0, copy.Count - 1)];
            }
            long managed = GC.GetTotalMemory(false);
            long unity = 0;
            try { unity = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(); } catch (Exception) { unity = 0; }
            var host = WorldV2Host.Instance;
            File.WriteAllText(path,
                "{\n"
                + "  \"medianMs\": " + median.ToString("0.00") + ",\n"
                + "  \"p95Ms\": " + p95.ToString("0.00") + ",\n"
                + "  \"samples\": " + samples.Count + ",\n"
                + "  \"gpu\": \"" + SystemInfo.graphicsDeviceName + "\",\n"
                + "  \"api\": \"" + SystemInfo.graphicsDeviceVersion + "\",\n"
                + "  \"vSync\": " + QualitySettings.vSyncCount + ",\n"
                + "  \"valleyRenderers\": " + (host != null ? host.RendererCount : 0) + ",\n"
                + "  \"groundTextureBytes\": " + (host != null ? host.TextureBytes.ToString("0") : "0") + ",\n"
                + "  \"managedBytes\": " + managed + ",\n"
                + "  \"profilerAllocatedBytes\": " + unity + ",\n"
                + "  \"loadingSeconds\": " + readyAt.ToString("0.00") + ",\n"
                + "  \"buildMs\": " + WorldV2World.BuildMs.ToString("0.00") + ",\n"
                + "  \"materialMode\": \"" + WorldV2Art.LastMode.Replace("\\", "/").Replace("\"", "'") + "\",\n"
                + "  \"resolution\": \"" + Screen.width + "x" + Screen.height + "\",\n"
                + "  \"afterMarch\": " + (after ? "true" : "false") + ",\n"
                + "  \"drawCallNote\": \"Valley renderer count is the World V2 object count. Engine draw-call totals are not exposed on this player.\"\n"
                + "}\n");
        }
    }
}
