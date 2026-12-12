using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ThronesOfMyth
{
    public sealed class WorldV2Host : MonoBehaviour
    {
        public static WorldV2Host Instance { get; private set; }
        public static readonly List<float> FrameMs = new List<float>(4096);
        public WorldV2Journey.Span Span;
        public int RendererCount;
        public Texture2D Ground;
        public float TextureBytes;
        private bool built;
        private float minAlong = 99f;
        private float maxAlong = -99f;
        private bool sawInside;
        private bool hasPreviousArmy;
        private Vector2 previousArmy;
        private string logPath;
        private StreamWriter log;

        public static void Present(WorldSnapshot world, string ownId)
        {
            if (!WorldV2Presentation.Enabled || world == null) return;
            if (Instance == null)
            {
                var go = new GameObject("WorldV2");
                Instance = go.AddComponent<WorldV2Host>();
            }
            Instance.Apply(world, ownId);
        }

        private void Update()
        {
            if (FrameMs.Count < 20000) FrameMs.Add(Time.unscaledDeltaTime * 1000f);
        }

        private void OnDestroy()
        {
            log?.Flush();
            log?.Dispose();
            if (Instance == this) Instance = null;
        }

        private void Apply(WorldSnapshot world, string ownId)
        {
            var me = System.Array.Find(world.players, p => p.id == ownId);
            if (me == null) return;
            if (!built)
            {
                Span = WorldV2Journey.Resolve(me.homeX, me.homeZ);
                int size = WorldV2Presentation.GroundResolution;
                var root = new GameObject("WorldV2 valley").transform;
                root.SetParent(transform, false);
                WorldV2World.Build(root, Span, size, out Ground, out RendererCount);
                TextureBytes = WorldV2Art.LastBytes + (Ground != null ? Ground.width * Ground.height * 3f : 0f);
                LightSun();
                SoftenFog();
                logPath = Arg("--thrones-world-v2-log");
                if (!string.IsNullOrEmpty(logPath))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(logPath));
                    log = new StreamWriter(logPath, false);
                    log.WriteLine("home " + me.homeX.ToString("0.###") + " " + me.homeZ.ToString("0.###"));
                    log.WriteLine("wood " + WorldV2Journey.WoodId + " " + Span.wood.x.ToString("0.###") + " " + Span.wood.y.ToString("0.###"));
                    log.WriteLine("length " + Span.length.ToString("0.###") + " reviewMatch " + Span.MatchesReviewSave);
                    log.WriteLine("center " + Span.center.x.ToString("0.###") + " " + Span.center.y.ToString("0.###"));
                    log.WriteLine("half " + WorldV2Journey.HalfLength.ToString("0.###") + " " + WorldV2Journey.HalfWidth.ToString("0.###"));
                    for (int s = -1; s <= 1; s += 2)
                    for (int a = -1; a <= 1; a += 2)
                    {
                        var c = WorldV2Journey.Corner(Span, s, a);
                        log.WriteLine("corner " + c.x.ToString("0.###") + " " + c.y.ToString("0.###"));
                    }
                    log.WriteLine("nearWoodBlocked " + WorldV2Journey.NearWoodId + " distance " + Vector2.Distance(new Vector2(WorldV2Journey.HomeX, WorldV2Journey.HomeZ), new Vector2(WorldV2Journey.NearWoodX, WorldV2Journey.NearWoodZ)).ToString("0.###"));
                    log.Flush();
                }
                var legacyGround = GameObject.Find("Ground");
                if (legacyGround != null)
                {
                    var legacyRenderer = legacyGround.GetComponent<Renderer>();
                    if (legacyRenderer != null) legacyRenderer.enabled = false;
                }
                built = true;
                Debug.Log("WorldV2 valley built. Legacy environment was not used. Ground " + size);
            }
            Quiet("city city-" + ownId);
            if (world.nodes != null)
                foreach (var node in world.nodes)
                    if (node != null && InChunk(node.x, node.z)) Quiet("node " + node.id);
            ObserveArmies(world, ownId);
        }

        private static bool InChunk(float x, float z)
        {
            return x >= WorldV2World.OriginX && x <= WorldV2World.OriginX + WorldV2World.ChunkSize
                && z >= WorldV2World.OriginZ && z <= WorldV2World.OriginZ + WorldV2World.ChunkSize;
        }

        private static void Quiet(string objectName)
        {
            var go = GameObject.Find(objectName);
            if (go == null) return;
            foreach (var renderer in go.GetComponentsInChildren<Renderer>(true))
                if (renderer.GetComponent<WorldV2Marker>() == null) renderer.enabled = false;
        }

        private void ObserveArmies(WorldSnapshot world, string ownId)
        {
            if (world.armies == null || log == null) return;
            foreach (var army in world.armies)
            {
                if (army == null || army.ownerId != ownId || !army.deployed) continue;
                var p = new Vector2(army.x, army.z);
                if (hasPreviousArmy) CoverSegment(previousArmy, p);
                hasPreviousArmy = true;
                previousArmy = p;
                bool inside = WorldV2Journey.Inside(p, Span, 0.35f, 0.25f);
                float along = WorldV2Journey.Along(p, Span);
                if (inside)
                {
                    sawInside = true;
                    minAlong = Mathf.Min(minAlong, along);
                    maxAlong = Mathf.Max(maxAlong, along);
                }
                bool crossed = minAlong < -1.6f && maxAlong > 1.6f;
                log.WriteLine("army " + army.x.ToString("0.###") + " " + army.z.ToString("0.###") + " inside " + inside + " along " + along.ToString("0.###") + " crossedEnds " + crossed);
                log.Flush();
            }
        }

        private void CoverSegment(Vector2 from, Vector2 to)
        {
            float distance = Vector2.Distance(from, to);
            if (distance < 0.02f || distance > 6f)
            {
                log.WriteLine("segment skipped " + distance.ToString("0.###"));
                return;
            }
            // The server moves a same-province march in a straight line. Samples between polls
            // are that line, not a client redirect.
            for (int i = 0; i <= 24; i++)
            {
                var p = Vector2.Lerp(from, to, i / 24f);
                if (!WorldV2Journey.Inside(p, Span, 0.35f, 0.25f)) continue;
                float along = WorldV2Journey.Along(p, Span);
                sawInside = true;
                minAlong = Mathf.Min(minAlong, along);
                maxAlong = Mathf.Max(maxAlong, along);
            }
            log.WriteLine("segment " + from.x.ToString("0.###") + " " + from.y.ToString("0.###") + " -> " + to.x.ToString("0.###") + " " + to.y.ToString("0.###") + " covered " + minAlong.ToString("0.###") + " " + maxAlong.ToString("0.###"));
        }

        public bool CrossedBothEnds => minAlong < -1.6f && maxAlong > 1.6f;
        public bool SawDeck => sawInside;

        public static bool LabelBlocked(Vector2 guiPoint)
        {
            if (Instance == null || Camera.main == null) return false;
            var cam = Camera.main;
            Vector2[] corners =
            {
                WorldV2Journey.Corner(Instance.Span, -1f, -1f),
                WorldV2Journey.Corner(Instance.Span, 1f, -1f),
                WorldV2Journey.Corner(Instance.Span, 1f, 1f),
                WorldV2Journey.Corner(Instance.Span, -1f, 1f)
            };
            var screen = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                var sp = cam.WorldToScreenPoint(new Vector3(corners[i].x, 0.2f, corners[i].y));
                screen[i] = new Vector2(sp.x, Screen.height - sp.y);
            }
            Vector2 mid = (screen[0] + screen[1] + screen[2] + screen[3]) * 0.25f;
            for (int i = 0; i < 4; i++) screen[i] = mid + (screen[i] - mid) * 1.45f;
            if (PointInQuad(guiPoint, screen)) return true;
            if (Near(cam, guiPoint, Instance.Span.center, 110f)) return true;
            if (Near(cam, guiPoint, Instance.Span.home, 150f)) return true;
            if (Near(cam, guiPoint, Instance.Span.wood, 120f)) return true;
            return false;
        }

        private static bool Near(Camera cam, Vector2 gui, Vector2 world, float pixels)
        {
            var sp = cam.WorldToScreenPoint(new Vector3(world.x, 1.5f, world.y));
            var g = new Vector2(sp.x, Screen.height - sp.y);
            return Vector2.Distance(gui, g) < pixels;
        }

        private static bool PointInQuad(Vector2 p, Vector2[] q)
        {
            int sign = 0;
            for (int i = 0; i < 4; i++)
            {
                Vector2 a = q[i];
                Vector2 b = q[(i + 1) % 4];
                float cross = (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
                int s = cross >= 0f ? 1 : -1;
                if (sign == 0) sign = s;
                else if (s != sign) return false;
            }
            return true;
        }

        private static void LightSun()
        {
            var sun = GameObject.Find("Sun");
            Light light = sun != null ? sun.GetComponent<Light>() : null;
            if (light == null)
            {
                var go = new GameObject("Sun");
                light = go.AddComponent<Light>();
                light.type = LightType.Directional;
            }
            light.color = new Color(1f, 0.93f, 0.78f);
            light.intensity = 0.95f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.42f;
            light.transform.rotation = Quaternion.Euler(52f, -42f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.24f, 0.22f, 0.16f);
            RenderSettings.ambientEquatorColor = new Color(0.16f, 0.14f, 0.10f);
            RenderSettings.ambientGroundColor = new Color(0.07f, 0.06f, 0.04f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.62f, 0.72f, 0.70f);
            RenderSettings.fogStartDistance = 140f;
            RenderSettings.fogEndDistance = 220f;
            QualitySettings.shadowDistance = Mathf.Min(QualitySettings.shadowDistance, 120f);
        }

        private static void SoftenFog()
        {
            var veil = GameObject.Find("Unexplored kingdom veil");
            if (veil == null) return;
            var renderer = veil.GetComponent<Renderer>();
            if (renderer == null || renderer.sharedMaterial == null) return;
            var shader = Shader.Find("ThronesOfMyth/WorldV2Veil");
            if (shader == null) return;
            renderer.material.shader = shader;
        }

        public static string Arg(string name)
        {
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == name) return args[i + 1];
            return "";
        }
    }
}
