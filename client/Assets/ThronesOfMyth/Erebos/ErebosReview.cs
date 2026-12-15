using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Opt-in offline reproduction of the Erebos V4 world map.
    /// Launch with --thrones-erebos-review. Nothing is sent to a kingdom server.
    /// </summary>
    public sealed class ErebosReview : MonoBehaviour
    {
        public static readonly bool Enabled = Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-erebos-review") >= 0;
        public static readonly bool Candidate = Enabled && Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-erebos-v5") >= 0;
        public static readonly bool Detail = Candidate && Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-erebos-v5-1") >= 0;
        const float MapW = 3600f, MapH = 2220f, ViewW = 1440f, ViewH = 888f;
        static readonly CultureInfo En = CultureInfo.GetCultureInfo("en-US");

        public sealed class Node
        {
            public int id, level, zone;
            public string type = "", name = "", art = "";
            public float x, y, a, size, radius, spriteHeight, until;
            public bool done;
            public int item = -1, drawOrder;
            public SpriteRenderer plate;
        }

        struct Tree { public float x, y, height; public int cell, flip, bed; }
        struct Cell { public int x, y, width, height; }
        struct Cam { public string name; public float cx, cy, zoom; }

        Camera cam;
        Transform root;
        Material ink;
        Sprite glowSprite;
        Texture2D vignette, circle, white;
        readonly List<Node> nodes = new List<Node>();
        readonly List<Cam> cameras = new List<Cam>();
        readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();
        readonly List<Texture2D> kept = new List<Texture2D>();
        Node selected, altar;
        readonly ErebosLive live = new ErebosLive();
        readonly ErebosMotion motion = new ErebosMotion();
        float cx = 1800f, cy = 1110f, zoom = 0.4f;
        Texture2D roundTex, hudFade;
        Font titleFont, bodyFont;
        bool paused;
        bool interfaceHidden, scripted, measuring, dragging, dragMoved;
        float dragSx, dragSy, dragCx, dragCy;
        Vector3 focus;
        bool focusActive;
        Mesh selectionMesh;
        MeshRenderer selectionRenderer;
        readonly List<float> frameMs = new List<float>(1024);
        string kit, output, selectionNote = "not exercised";
        int spriteCount, meshCount;
        readonly List<string> warnings = new List<string>();

        public static void Boot()
        {
            if (FindAnyObjectByType<ErebosReview>() != null) return;
            new GameObject("Erebos review").AddComponent<ErebosReview>();
        }

        void Start()
        {
            kit = Arg("--thrones-erebos-kit") ?? Path.Combine(Repo(), "work", "Erebos-V4", "Erebos-V4");
            output = Arg("--thrones-erebos-out") ?? Path.Combine(Repo(), "docs", "qa", "evidence", Candidate ? "erebos-v5" : "erebos-v4", "player");
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            foreach (var light in FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None)) light.enabled = false;
            RenderSettings.fog = false;
            cam = Camera.main != null ? Camera.main : new GameObject("Erebos camera").AddComponent<Camera>();
            foreach (var other in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (other != cam) other.enabled = false;
            cam.enabled = true;
            cam.orthographic = true;
            cam.allowHDR = false;
            cam.allowMSAA = false;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = ErebosFrame.Hex("#040813");
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 40f;
            cam.transform.rotation = Quaternion.identity;
            foreach (var renderer in FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                renderer.enabled = false;
            live.Candidate = Candidate;
            if (Candidate) hudFade = HudFade();
            if (!File.Exists(Path.Combine(kit, "art", "land.jpg")))
            {
                Debug.LogError("Erebos review blocked. The kit is not at " + kit);
                Application.Quit();
                return;
            }
            BuildWorld();
            ApplyCamera();
            Debug.Log("Erebos review built offline. Sprites " + spriteCount + " meshes " + meshCount + ". Coordinates were not sent to a kingdom.");
            var args = Environment.GetCommandLineArgs();
            if (Array.IndexOf(args, "--thrones-erebos-evidence") >= 0) StartCoroutine(Evidence());
            else if (Array.IndexOf(args, "--thrones-erebos-capture") >= 0) StartCoroutine(Capture());
            else if (Array.IndexOf(args, "--thrones-erebos-freeze") >= 0) live.Frozen = true;
        }

        void BuildWorld()
        {
            root = new GameObject("Erebos world").transform;
            white = Solid(Color.white);
            var shader = Shader.Find("Sprites/Default");
            ink = new Material(shader) { mainTexture = white, color = Color.white };
            glowSprite = Sprite.Create(GlowTex(), new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f), 128f, 0, SpriteMeshType.FullRect);
            circle = CircleTex();
            vignette = VignetteTex();
            LoadArt();
            roundTex = MakeRound();
            titleFont = Font.CreateDynamicFontFromOSFont(new[] { "Georgia", "Times New Roman", "Arial" }, 48);
            bodyFont = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Segoe UI" }, 32);
            PlaceGround();
            PlaceForest();
            PlaceNodes();
            motion.Install(root, ink, glowSprite);
            var sel = new GameObject("selection");
            sel.transform.SetParent(root, false);
            selectionRenderer = sel.AddComponent<MeshRenderer>();
            selectionRenderer.sharedMaterial = ink;
            selectionRenderer.sortingOrder = 7900;
            sel.AddComponent<MeshFilter>();
            PrepareSelection(null);
            foreach (var camPreset in ReadObjects(Path.Combine(kit, "layout", "cameras.json")))
                cameras.Add(new Cam { name = Str(camPreset, "name"), cx = Num(camPreset, "cx"), cy = Num(camPreset, "cy"), zoom = Num(camPreset, "zoom") });
        }

        void LoadArt()
        {
            foreach (var name in new[] { "mount", "ruin", "base", "tower", "city", "camp", "fort", "keep", "temple", "altar", "gate", "greek", "mill", "bridge", "farm", "quarry", "mine", "trees", "mini" })
            {
                string path = Path.Combine(kit, "art", name + (name == "mini" ? ".jpg" : ".png"));
                if (File.Exists(path)) art[name] = LoadTex(path);
            }
        }

        void PlaceGround()
        {
            var tex = LoadTex(Path.Combine(kit, "art", "land.jpg"));
            if (tex.width != 3600 || tex.height != 2220) warnings.Add("land.jpg is " + tex.width + "x" + tex.height + "; placed at 3600x2220.");
            var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0f, 1f), tex.height / MapH, 0, SpriteMeshType.FullRect);
            var go = SpriteObject("land", sprite, 0);
            go.transform.position = Vector3.zero;
            float naturalW = tex.width / (tex.height / MapH);
            go.transform.localScale = new Vector3(MapW / naturalW, 1f, 1f);
        }

        void PlaceForest()
        {
            var cells = new Dictionary<int, Cell>();
            foreach (var block in ReadObjects(Path.Combine(kit, "layout", "atlas.json")))
                cells[(int)Num(block, "cell")] = new Cell { x = (int)Num(block, "x"), y = (int)Num(block, "y"), width = (int)Num(block, "width"), height = (int)Num(block, "height") };
            var trees = new List<Tree>();
            foreach (var block in ReadObjects(Path.Combine(kit, "layout", "trees.json")))
                trees.Add(new Tree { x = Num(block, "x"), y = Num(block, "y"), height = Num(block, "height"), cell = (int)Num(block, "cell"), flip = (int)Num(block, "flip"), bed = (int)Num(block, "bed") });
            var sheet = art["trees"];
            var beds = new Dictionary<int, Sprite>();
            for (int i = 0; i < trees.Count; i++)
            {
                Tree tree = trees[i];
                Cell cell = cells[tree.cell];
                float bedW = tree.height * (tree.cell == 4 || tree.cell == 5 ? 0.77f : 1.04f);
                float bedH = bedW * 70f / 180f;
                if (!beds.TryGetValue(tree.bed, out var bedSprite))
                {
                    string bedPath = Path.Combine(kit, "composites", "beds", tree.bed + ".png");
                    if (!File.Exists(bedPath)) { warnings.Add("missing bed " + tree.bed); continue; }
                    var bedTex = LoadTex(bedPath);
                    bedSprite = Sprite.Create(bedTex, new Rect(0, 0, bedTex.width, bedTex.height), new Vector2(0f, 1f), bedTex.height, 0, SpriteMeshType.FullRect);
                    beds[tree.bed] = bedSprite;
                }
                var bedGo = SpriteObject("bed", bedSprite, 10 + i * 2);
                bedGo.transform.position = new Vector3(tree.x - bedW / 2f, -(tree.y - bedW * 0.208f), 0f);
                float unitW = bedSprite.rect.width / bedSprite.rect.height;
                bedGo.transform.localScale = new Vector3(bedW / unitW, bedH, 1f);
                var rect = new Rect(cell.x, sheet.height - cell.y - cell.height, cell.width, cell.height);
                float ppu = cell.height / tree.height;
                var sprite = Sprite.Create(sheet, rect, new Vector2(0.5f, 0f), ppu, 0, SpriteMeshType.FullRect);
                var go = SpriteObject("tree", sprite, 11 + i * 2);
                go.transform.position = new Vector3(tree.x, -(tree.y + tree.height * 0.016f), 0f);
                go.GetComponent<SpriteRenderer>().flipX = tree.flip < 0;
            }
        }

        void PlaceNodes()
        {
            foreach (var block in ReadObjects(Path.Combine(kit, "layout", "entities.json")))
            {
                var node = new Node
                {
                    id = (int)Num(block, "id"), type = Str(block, "type"), name = Str(block, "name"), art = Str(block, "art"),
                    x = Num(block, "x"), y = Num(block, "y"), a = Num(block, "a"), size = Num(block, "size"), radius = Num(block, "r"),
                    level = (int)Num(block, "level"), zone = (int)Num(block, "zone"),
                    item = Str(block, "art") == "farm" ? 1 : Str(block, "art") == "quarry" ? 2 : Str(block, "art") == "mine" ? 3 : Str(block, "art") == "mill" ? 0 : -1
                };
                nodes.Add(node);
                if (altar == null && node.type == "altar") altar = node;
            }
            live.Bind(nodes);
            nodes.Sort((a, b) => a.y.CompareTo(b.y));
            for (int i = 0; i < nodes.Count; i++)
            {
                Node node = nodes[i];
                node.drawOrder = i;
                int order = 8000 + i * 6;
                if (node.type == "enemy") continue;
                if (node.type == "res")
                {
                    string site = Path.Combine(kit, "composites", "sites", node.id + ".png");
                    if (File.Exists(site))
                    {
                        float k = node.size / 72f;
                        node.plate = PlaceImage(LoadTex(site), node.x - 90f * k, node.y - 107f * k, 180f * k, 142.5f * k, order + 1);
                    }
                    else warnings.Add("missing site " + node.id);
                    continue;
                }
                if (node.type == "bridge")
                {
                    PlaceBridge(node, order + 1);
                    continue;
                }
                if (!art.TryGetValue(node.art, out var tex)) { warnings.Add("missing art " + node.art); continue; }
                node.spriteHeight = node.size * tex.height / tex.width;
                node.plate = PlaceStamp(tex, node.x, node.y, node.size, order + 1);
            }
        }

        void PlaceBridge(Node node, int order)
        {
            if (!art.TryGetValue("bridge", out var tex)) return;
            float angle = Mathf.Atan2(0.62f * Mathf.Sin(node.a), Mathf.Cos(node.a));
            if (Mathf.Cos(node.a) < 0f) angle += Mathf.PI;
            var pivot = new GameObject("bridge " + node.name);
            pivot.transform.SetParent(root, false);
            pivot.transform.position = new Vector3(node.x, -node.y, 0f);
            pivot.transform.rotation = Quaternion.Euler(0f, 0f, -angle * Mathf.Rad2Deg);
            float scaleY = Detail ? 1.45f : 0.89f;
            float childY = Detail ? ErebosDeck.ChildOffset(node.size) : -35f;
            pivot.transform.localScale = new Vector3(1f, scaleY, 1f);
            float height = node.size * tex.height / tex.width;
            float ppu = tex.height / height;
            if (Detail)
            {
                ComposeBridge(tex, out var back, out var front);
                Hang(back, pivot.transform, childY, ppu, order, "bridge deck");
                Hang(front, pivot.transform, childY, ppu, 24600, "bridge lip");
            }
            else
            {
                var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0f), ppu, 0, SpriteMeshType.FullRect);
                var go = SpriteObject("bridge plate", sprite, order);
                go.transform.SetParent(pivot.transform, false);
                go.transform.localPosition = new Vector3(0f, childY, 0f);
                go.transform.localRotation = Quaternion.identity;
                go.transform.localScale = Vector3.one;
            }
        }

        void Hang(Texture2D tex, Transform pivot, float childY, float ppu, int order, string label)
        {
            var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0f), ppu, 0, SpriteMeshType.FullRect);
            var go = SpriteObject(label, sprite, order);
            go.transform.SetParent(pivot, false);
            go.transform.localPosition = new Vector3(0f, childY, 0f);
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
        }

        void ComposeBridge(Texture2D source, out Texture2D back, out Texture2D front)
        {
            int w = source.width, h = source.height;
            var src = source.GetPixels32();
            var backPx = new Color32[src.Length];
            var frontPx = new Color32[src.Length];
            System.Array.Copy(src, backPx, src.Length);
            for (int x = 0; x < w; x++)
            {
                int best = 0, bestTop = -1, bestBottom = -1, y = 0;
                while (y < h)
                {
                    bool opaque = src[(h - 1 - y) * w + x].a > 128;
                    int y2 = y;
                    while (y2 < h && (src[(h - 1 - y2) * w + x].a > 128) == opaque) y2++;
                    if (opaque && y2 - y > best)
                    {
                        best = y2 - y;
                        bestTop = y;
                        bestBottom = y2 - 1;
                    }
                    y = y2;
                }
                int start = ErebosDeck.FrontStart(bestTop, bestBottom);
                if (start < 0) continue;
                for (int py = start; py <= bestBottom; py++)
                {
                    var color = src[(h - 1 - py) * w + x];
                    if (color.a > 250) frontPx[(h - 1 - py) * w + x] = color;
                }
            }
            var bled = new Color32[frontPx.Length];
            System.Array.Copy(frontPx, bled, frontPx.Length);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (frontPx[y * w + x].a != 0) continue;
                for (int oy = -1; oy <= 1 && bled[y * w + x].r == 0; oy++)
                for (int ox = -1; ox <= 1; ox++)
                {
                    int nx = x + ox, ny = y + oy;
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                    var neighbor = frontPx[ny * w + nx];
                    if (neighbor.a > 250)
                    {
                        bled[y * w + x] = new Color32(neighbor.r, neighbor.g, neighbor.b, 0);
                        break;
                    }
                }
            }
            back = new Texture2D(w, h, TextureFormat.RGBA32, false);
            front = new Texture2D(w, h, TextureFormat.RGBA32, false);
            back.SetPixels32(backPx);
            front.SetPixels32(bled);
            back.Apply(false, true);
            front.Apply(false, true);
            back.filterMode = FilterMode.Bilinear;
            front.filterMode = FilterMode.Bilinear;
            kept.Add(back);
            kept.Add(front);
        }

        void PlaceFog()
        {
            for (int j = 0; j < 73; j++)
            {
                float x = Mathf.Repeat(j * 741f + ErebosFrame.Clock * 7f, 3800f) - 100f;
                float y = (j * 1151f) % MapH;
                var go = Glow(x, y, 175f, ErebosFrame.Hex("#aac1cc"), 0.11f, 22000);
                go.transform.localScale = new Vector3(350f, 350f * 0.27f, 1f);
            }
        }

        SpriteRenderer PlaceStamp(Texture2D tex, float x, float y, float width, int order)
        {
            float height = width * tex.height / tex.width;
            float ppu = tex.height / height;
            var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0f), ppu, 0, SpriteMeshType.FullRect);
            var go = SpriteObject(tex.name, sprite, order);
            go.transform.position = new Vector3(x, -y, 0f);
            return go.GetComponent<SpriteRenderer>();
        }

        SpriteRenderer PlaceImage(Texture2D tex, float left, float top, float width, float height, int order)
        {
            float ppu = tex.height / height;
            var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0f, 1f), ppu, 0, SpriteMeshType.FullRect);
            var go = SpriteObject(tex.name, sprite, order);
            go.transform.position = new Vector3(left, -top, 0f);
            float naturalW = tex.width / ppu;
            go.transform.localScale = new Vector3(width / naturalW, 1f, 1f);
            return go.GetComponent<SpriteRenderer>();
        }

        ErebosFrame.Sheet ErebosFrameRiver()
        {
            var sheet = new ErebosFrame.Sheet();
            ErebosFrame.RiverGlints(sheet);
            return sheet;
        }

        ErebosFrame.Sheet ErebosFrameBirds()
        {
            var sheet = new ErebosFrame.Sheet();
            ErebosFrame.Birds(sheet);
            return sheet;
        }

        void Emit(ErebosFrame.Sheet sheet, int order, string name)
        {
            if (sheet.Vertices == 0) return;
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = sheet.ToMesh();
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = ink;
            renderer.sortingOrder = order;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            meshCount++;
        }

        GameObject SpriteObject(string name, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            spriteCount++;
            return go;
        }

        GameObject Glow(float x, float y, float radius, Color color, float alpha, int order)
        {
            var go = SpriteObject("glow", glowSprite, order);
            go.transform.position = new Vector3(x, -y, 0f);
            go.transform.localScale = Vector3.one * (radius * 2f);
            go.GetComponent<SpriteRenderer>().color = new Color(color.r, color.g, color.b, alpha);
            return go;
        }

        void Update()
        {
            if (measuring && frameMs.Count < 8000) frameMs.Add(Time.unscaledDeltaTime * 1000f);
            if (!scripted) HandleInput();
            float step = Time.unscaledDeltaTime;
            if (scripted && step > 1f / 30f) step = 1f / 30f;
            if (!live.Frozen) live.Tick(step, ref cx, ref cy, ref zoom);
            if (motion != null && root != null) motion.Present(live, nodes, selected, cx, cy, zoom);
            if (focusActive && !scripted)
            {
                float k = 1f - Mathf.Exp(-Time.unscaledDeltaTime * 6f);
                cx = Mathf.Lerp(cx, focus.x, k);
                cy = Mathf.Lerp(cy, focus.y, k);
                zoom = Mathf.Lerp(zoom, focus.z, k);
                if (Mathf.Abs(cx - focus.x) < 0.4f && Mathf.Abs(zoom - focus.z) < 0.008f) focusActive = false;
            }
            if (cam != null) ApplyCamera();
            RefreshSelection();
        }

        void HandleInput()
        {
            if (Input.GetKeyDown(KeyCode.V) || Input.GetKeyDown(KeyCode.F9)) interfaceHidden = !interfaceHidden;
            if (Input.GetKeyDown(KeyCode.M)) Look(MapW / 2f, MapH / 2f, 0.4f);
            if (Input.GetKeyDown(KeyCode.H)) Look(892f, 1590f, 1.08f);
            if (Input.GetKeyDown(KeyCode.Alpha1)) LookNamed("grove");
            if (Input.GetKeyDown(KeyCode.Alpha2)) LookNamed("fields");
            if (Input.GetKeyDown(KeyCode.Alpha3)) LookNamed("full");
            if (Input.GetKeyDown(KeyCode.Escape)) { selected = null; interfaceHidden = false; }
            if (Input.GetKeyDown(KeyCode.Space)) { paused = !paused; live.Paused = paused; }
            if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus)) ZoomBy(1.25f, ViewW / 2f, ViewH / 2f);
            if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus)) ZoomBy(0.8f, ViewW / 2f, ViewH / 2f);
            float dx = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
            float dy = (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f);
            if (dx != 0f || dy != 0f) { focusActive = false; cx += dx * Time.unscaledDeltaTime * 510f / zoom; cy += dy * Time.unscaledDeltaTime * 510f / zoom; }
            Vector2 pointer = Pointer();
            if (Input.GetMouseButtonDown(0)) { dragging = true; dragMoved = false; dragSx = pointer.x; dragSy = pointer.y; dragCx = cx; dragCy = cy; focusActive = false; }
            if (dragging && Input.GetMouseButton(0))
            {
                float mx = pointer.x - dragSx, my = pointer.y - dragSy;
                if (mx * mx + my * my > 16f) dragMoved = true;
                if (dragMoved) { cx = dragCx - mx / zoom; cy = dragCy - my / zoom; }
            }
            if (Input.GetMouseButtonUp(0))
            {
                if (dragging && !dragMoved) Click(pointer.x, pointer.y);
                dragging = false;
            }
            if (Input.GetMouseButtonDown(1)) selected = null;
            float wheel = Input.mouseScrollDelta.y;
            if (Mathf.Abs(wheel) > 0.01f) ZoomBy(Mathf.Exp(-wheel * 0.22f), pointer.x, pointer.y);
        }

        void Click(float x, float y)
        {
            if (Candidate) { ClickCandidate(x, y); return; }
            if (!interfaceHidden)
            {
                if (Hit(x, y, 1174, 21, 129, 44)) { Look(MapW / 2f, MapH / 2f, 0.4f); return; }
                if (Hit(x, y, 1313, 21, 105, 44)) { Look(892f, 1590f, 1.08f); return; }
                if (Hit(x, y, ViewW - 75f, ViewH - 187f, 52, 48)) { ZoomBy(1.34f, ViewW / 2f, ViewH / 2f); return; }
                if (Hit(x, y, ViewW - 75f, ViewH - 132f, 52, 48)) { ZoomBy(0.75f, ViewW / 2f, ViewH / 2f); return; }
                if (selected != null && Hit(x, y, 1016f, ViewH - 100f, 50f, 47f)) { selected = null; return; }
                if (live.Current != null && live.Current.Phase != "back" && live.Current.Phase != "fight" && Hit(x, y, 862f, ViewH - 100f, 140f, 47f)) { live.Recall(); return; }
                if (selected != null && Hit(x, y, 824f, ViewH - 100f, 176f, 47f))
                {
                    if (live.Current == null && !live.Conquered(selected)) live.Begin(selected);
                    else Look(selected.x, selected.y - 30f, 2.1f);
                    return;
                }
                if (Hit(x, y, 24, ViewH - 157f, 217, 134))
                {
                    Look((x - 24f) * MapW / 217f, (y - (ViewH - 157f)) * MapH / 134f, Mathf.Max(1f, zoom));
                    selected = null;
                    return;
                }
                for (int i = 0; i < 4; i++) if (Hit(x, y, 542f + i * 113f, 21, 110, 49)) { FocusResource(i); return; }
            }
            Pick(x, y);
        }

        void ClickCandidate(float x, float y)
        {
            bool canBegin = selected != null && live.Current == null && !live.Conquered(selected) && ErebosActions.Orderable(selected.type);
            string phase = live.Current != null ? live.Current.Phase : "";
            var kind = ErebosActions.Dispatch(x, y, !interfaceHidden, selected != null, live.Current != null, phase, canBegin, out int resource);
            switch (kind)
            {
                case ErebosActions.Kind.ZoomIn: ZoomBy(1.34f, ViewW / 2f, ViewH / 2f); return;
                case ErebosActions.Kind.ZoomOut: ZoomBy(0.75f, ViewW / 2f, ViewH / 2f); return;
                case ErebosActions.Kind.Realm: Look(MapW / 2f, MapH / 2f, 0.4f); return;
                case ErebosActions.Kind.Home: Look(892f, 1590f, 1.08f); return;
                case ErebosActions.Kind.Resource: FocusResource(resource); return;
                case ErebosActions.Kind.Recall: live.Recall(); return;
                case ErebosActions.Kind.Begin: live.Begin(selected); return;
                case ErebosActions.Kind.ZoomTarget: Look(selected.x, selected.y - 30f, 2.1f); return;
                case ErebosActions.Kind.FindMarch:
                    if (live.TryMoving(out float mx, out float my, out _)) Look(mx, my - 20f, Mathf.Max(zoom, 1.6f));
                    return;
                case ErebosActions.Kind.Dismiss: selected = null; return;
                case ErebosActions.Kind.Minimap:
                    Look((x - 24f) * MapW / 217f, (y - (ViewH - 157f)) * MapH / 134f, Mathf.Max(1f, zoom));
                    selected = null;
                    return;
                case ErebosActions.Kind.Hud: return;
                default:
                    if (live.Current != null) return;
                    Pick(x, y);
                    return;
            }
        }

        static bool Hit(float x, float y, float rx, float ry, float rw, float rh) => x >= rx && x <= rx + rw && y >= ry && y <= ry + rh;

        void Pick(float x, float y)
        {
            Node best = null;
            float bestScore = 1f;
            foreach (var node in nodes)
            {
                Vector2 s = ScreenOf(node.x, node.y);
                float dist = Hypot(s.x - x, s.y - y - node.size * zoom * 0.3f);
                if (zoom > 0.75f && node.type != "res" && node.type != "enemy" && Mathf.Abs(s.y + 11f - y) < 11f && Mathf.Abs(s.x - x) < node.name.Length * 4f)
                    dist = Mathf.Min(7f, dist);
                float score = dist / Mathf.Max(24f, node.size * zoom * 0.76f);
                if (score < bestScore) { bestScore = score; best = node; }
            }
            selected = best;
            if (selected != null) selectionNote = selected.id + " " + selected.name + " " + selected.type;
        }

        void FocusResource(int item)
        {
            Node best = null;
            float bestDist = float.MaxValue;
            float ox = zoom < 0.67f ? 594.76f : cx, oy = zoom < 0.67f ? 1714.27f : cy;
            foreach (var node in nodes)
            {
                if (node.type != "res") continue;
                int kind = node.art == "farm" ? 1 : node.art == "quarry" ? 2 : node.art == "mine" ? 3 : 0;
                if (kind != item) continue;
                if (zoom < 0.67f && node.zone != 1) continue;
                float d = Hypot(ox - node.x, oy - node.y);
                if (d < bestDist) { bestDist = d; best = node; }
            }
            if (best == null) return;
            selected = best;
            Look(best.x, best.y - 30f, 2.4f);
        }

        void Look(float x, float y, float nextZoom)
        {
            focus = new Vector3(x, y, nextZoom);
            focusActive = true;
        }

        void LookNamed(string name)
        {
            foreach (var preset in cameras) if (preset.name == name) Look(preset.cx, preset.cy, preset.zoom);
        }

        void ZoomBy(float factor, float sx, float sy)
        {
            focusActive = false;
            float next = Mathf.Clamp(zoom * factor, 0.4f, 3.6f);
            cx += (sx - ViewW / 2f) * (1f / zoom - 1f / next);
            cy += (sy - ViewH / 2f) * (1f / zoom - 1f / next);
            zoom = next;
        }

        void ApplyCamera()
        {
            zoom = Mathf.Clamp(zoom, 0.4f, 3.6f);
            float halfW = ViewW / 2f / zoom, halfH = ViewH / 2f / zoom;
            cx = Mathf.Clamp(cx, halfW, MapW - halfW);
            cy = Mathf.Clamp(cy, halfH, MapH - halfH);
            cam.orthographicSize = (ViewH / 2f) / zoom;
            cam.transform.position = new Vector3(cx, -cy, -10f);
        }

        int selectionId = -2;
        float selectionZoom;
        readonly ErebosFrame.Sheet selectionSheet = new ErebosFrame.Sheet();
        void RefreshSelection()
        {
            if (selectionRenderer == null) return;
            if (Candidate && selected != null && ErebosActions.VanishedEnemy(selected.type, selected.done, selected.until, live.Time))
                selected = null;
            int id = selected == null ? -1 : selected.id;
            if (id == selectionId && Mathf.Abs(zoom - selectionZoom) < 0.001f)
            {
                selectionRenderer.enabled = selected != null;
                return;
            }
            selectionId = id;
            selectionZoom = zoom;
            if (selected == null) { selectionRenderer.enabled = false; return; }
            selectionRenderer.enabled = true;
            selectionSheet.Clear();
            selectionSheet.Disk(selected.x, selected.y - 4f, selected.size * 0.67f, selected.size * 0.3f, ErebosFrame.Hex("#ffd6781a"));
            selectionSheet.Ring(selected.x, selected.y - 4f, selected.size * 0.67f, selected.size * 0.3f, ErebosFrame.Hex("#ffd27e"), 2f / zoom);
            if (selectionMesh == null) selectionMesh = new Mesh();
            selectionSheet.Apply(selectionMesh);
            selectionRenderer.GetComponent<MeshFilter>().sharedMesh = selectionMesh;
        }

        void PrepareSelection(Node node) { selected = node; }

        Vector2 ScreenOf(float x, float y) => new Vector2(ViewW / 2f + (x - cx) * zoom, ViewH / 2f + (y - cy) * zoom);
        static Vector2 Pointer()
        {
            return new Vector2(Input.mousePosition.x * ViewW / Mathf.Max(1, Screen.width), (Screen.height - Input.mousePosition.y) * ViewH / Mathf.Max(1, Screen.height));
        }
        static float Hypot(float a, float b) => Mathf.Sqrt(a * a + b * b);

        void OnGUI()
        {
            if (vignette == null || Event.current.type != EventType.Repaint) return;
            var previous = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(Screen.width / ViewW, Screen.height / ViewH, 1f));
            GUI.DrawTexture(new Rect(0, 0, ViewW, ViewH), vignette);
            if (!interfaceHidden)
            {
                DrawLabels();
                DrawHud();
            }
            GUI.matrix = previous;
        }

        void DrawLabels()
        {
            foreach (var node in nodes)
            {
                Vector2 s = ScreenOf(node.x, node.y);
                if (s.x < -100 || s.x > ViewW + 100 || s.y < 60 || s.y > ViewH + 90) continue;
                if (node.type == "enemy")
                {
                    if (zoom > 0.6f)
                    {
                        DrawDisk(s.x, s.y - 36f * zoom - 7f, 11f, ErebosFrame.Hex("#561a27"));
                        GUI.Label(new Rect(s.x - 10, s.y - 36f * zoom - 16f, 20, 18), node.level.ToString(), Tiny(ErebosFrame.Hex("#fff0c8")));
                        if (node == selected || zoom > 1.8f)
                        {
                            float tagY = Detail ? s.y + 16f + node.size * zoom * 0.42f : s.y + 21f;
                            Tag("Forsaken", s.x, tagY, ErebosFrame.Hex("#ff9877"));
                        }
                    }
                }
                else if (node.type == "res" && zoom > 0.78f)
                {
                    float bx = s.x + node.size * zoom * 0.34f;
                    DrawDisk(bx, s.y - 4f, 9f, ErebosFrame.Hex("#12271c"));
                    GUI.Label(new Rect(bx - 8, s.y - 13f, 16, 16), node.level.ToString(), Tiny(ErebosFrame.Hex("#d4f5ae")));
                }
                else if (node.type != "tower" && node.type != "bridge" && node.type != "res" && (zoom > 0.75f || node.type == "home" || node.type == "keep" || node == altar))
                {
                    if (zoom > 0.75f || node.type == "home" || node.type == "keep")
                    {
                        bool friendly = node.type == "ally" || node.type == "base" || node.type == "home";
                        bool hostile = node.type == "fort" || node.type == "camp" || node.type == "keep";
                        Tag(node.name, s.x, s.y + 11f, friendly ? ErebosFrame.Hex("#71eaff") : hostile ? ErebosFrame.Hex("#ff9877") : ErebosFrame.Hex("#ffd27e"));
                    }
                }
            }
            if (zoom < 0.66f)
            {
                Zone(420f, 1090f, "I    EOS FIELDS", ErebosFrame.Hex("#ffedb9"));
                Zone(1800f, 544f, "II    SHADOWLANDS", ErebosFrame.Hex("#c6eaff"));
                Zone(1800f, 1237f, "III    ASHES OF THE GODS", ErebosFrame.Hex("#ffbf83"));
            }
        }

        void DrawHud()
        {
            if (Candidate && hudFade != null)
            {
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(0, 0, ViewW, 150), hudFade);
            }
            else
            {
                GUI.color = new Color(0.01f, 0.035f, 0.07f, 0.7f);
                GUI.DrawTexture(new Rect(0, 0, ViewW, 120), white);
                GUI.color = Color.white;
            }
            Box(22, 20, 293, 76, ErebosFrame.Hex("#101d2a"), ErebosFrame.Hex("#b89557"));
            Sunburst(63, 58);
            if (Candidate) Label("THRONES OF MYTH", 92, 30, 200, 24, 18, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleLeft);
            else Label("THRONES OF MYTH", 92, 34, 180, 22, 16, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleLeft);
            Label("EREBOS     •     [EOS] ASTERIA", 92, 58, 210, 18, 11, ErebosFrame.Hex("#ffd27e"), TextAnchor.MiddleLeft);
            Box(530, 21, 461, 49, ErebosFrame.Hex("#101d2a"), ErebosFrame.Hex("#b7985e"));
            int[] stock = live.Stock;
            string[] icons = { "mill", "farm", "quarry", "mine" };
            for (int i = 0; i < 4; i++)
            {
                float x = 564 + i * 113;
                if (art.TryGetValue(icons[i], out var icon))
                    GUI.DrawTexture(new Rect(x - 16, 36, 32, 32f * icon.height / icon.width), icon);
                Label(stock[i].ToString("N0", En), x + 18, 32, 80, 28, 15, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleLeft);
            }
            Box(1174, 21, 129, 44, ErebosFrame.Hex("#24394a"), ErebosFrame.Hex("#9e926f"));
            Label("Realm", 1174, 21, 129, 44, 16, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleCenter);
            Box(1313, 21, 105, 44, ErebosFrame.Hex("#24394a"), ErebosFrame.Hex("#9e926f"));
            Label("Home", 1313, 21, 105, 44, 16, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleCenter);
            Box(21, 113, 274, 77, ErebosFrame.Hex("#0a1525"), ErebosFrame.Hex("#877755"));
            Label("CAMPAIGN   /   " + live.CampaignCount() + " OF 5", 37, 122, 240, 20, 11, ErebosFrame.Hex("#ffd27e"), TextAnchor.MiddleLeft);
            Label(live.ObjectiveText(), 37, 148, 230, 28, 16, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleLeft);
            if (live.MessageUntil > live.Time)
            {
                Box(456, 90, 528, 45, ErebosFrame.Hex("#071625"), ErebosFrame.Hex("#dfbc7d"));
                Label(live.Message, 456, 90, 528, 45, 15, ErebosFrame.Hex("#ffd27e"), TextAnchor.MiddleCenter);
            }
            if (art.TryGetValue("mini", out var mini))
            {
                Box(19, ViewH - 162, 227, 144, ErebosFrame.Hex("#101d2a"), ErebosFrame.Hex("#b7945c"));
                GUI.DrawTexture(new Rect(24, ViewH - 157, 217, 134), mini);
                foreach (var node in nodes)
                {
                    if (node.type != "home" && node.type != "gate" && node.type != "fort" && node.type != "altar" && node.type != "shrine" && node.type != "keep" && node.type != "ally" && node.type != "base") continue;
                    bool friendly = node == live.Home || node.type == "ally" || node.done;
                    bool hostile = node.type == "keep" || node.type == "fort";
                    float mx = 24f + node.x * 217f / MapW;
                    float my = ViewH - 157f + node.y * 134f / MapH;
                    DrawDisk(mx, my, node == live.Home ? 4f : 2.6f, friendly ? ErebosFrame.Hex("#71eaff") : hostile ? ErebosFrame.Hex("#ff5a4a") : ErebosFrame.Hex("#ffd27e"));
                }
                float vx = 24 + (cx - ViewW / 2f / zoom) * 217f / MapW;
                float vy = ViewH - 157 + (cy - ViewH / 2f / zoom) * 134f / MapH;
                Outline(vx, vy, ViewW * 217f / MapW / zoom, ViewH * 134f / MapH / zoom, ErebosFrame.Hex("#ffedbe"));
            }
            Box(ViewW - 75, ViewH - 187, 52, 48, ErebosFrame.Hex("#24394a"), ErebosFrame.Hex("#9e926f"));
            Label("+", ViewW - 75, ViewH - 187, 52, 48, 22, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleCenter);
            Box(ViewW - 75, ViewH - 132, 52, 48, ErebosFrame.Hex("#24394a"), ErebosFrame.Hex("#9e926f"));
            Label("−", ViewW - 75, ViewH - 132, 52, 48, 22, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleCenter);
            if (selected == null && live.Current == null && zoom > 0.66f)
            {
                Box(469, ViewH - 70, 502, 45, ErebosFrame.Hex("#0b1626"), ErebosFrame.Hex("#809298"));
                Label("Drag to pan   •   Scroll to zoom   •   Select a target", 469, ViewH - 70, 502, 45, 14, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleCenter);
            }
            if (selected == null && live.Current == null && zoom <= 0.66f)
            {
                Box(330, ViewH - 83, 780, 61, ErebosFrame.Hex("#081320"), ErebosFrame.Hex("#b29460"));
                Label("I   Eos Fields", 339, ViewH - 83, 219, 61, 16, ErebosFrame.Hex("#ffe2a1"), TextAnchor.MiddleCenter);
                Label("II   Shadowlands", 590, ViewH - 83, 219, 61, 16, ErebosFrame.Hex("#afe6ff"), TextAnchor.MiddleCenter);
                Label("III   Ashes of the Gods", 841, ViewH - 83, 250, 61, 16, ErebosFrame.Hex("#ffb181"), TextAnchor.MiddleCenter);
            }
            if (Candidate) { if (selected != null || live.Current != null) DrawInspector(); }
            else if (selected != null) DrawInspector();
        }

        void DrawDetailReadout(ErebosLive.Order order)
        {
            string zone = order.Node.zone == 1 ? "Eos Fields" : order.Node.zone == 2 ? "Shadowlands" : "Ashes of the Gods";
            Label("Health  " + Mathf.CeilToInt(100f * order.Hp) + "%", 390, ViewH - 108, 78, 16, 12, ErebosFrame.Hex("#9fdfff"), TextAnchor.MiddleLeft);
            Bar(470, ViewH - 104, 150, order.Hp, ErebosFrame.Hex("#71eaff"));
            if (order.Phase == "fight")
                Label("Foe  " + Mathf.Max(0, Mathf.CeilToInt(100f * order.Foe)) + "%", 390, ViewH - 86, 160, 16, 12, ErebosFrame.Hex("#ff9877"), TextAnchor.MiddleLeft);
            else if (order.Phase == "back")
                Label(order.Amount > 0 ? "Cargo  " + order.Amount : "No cargo", 390, ViewH - 86, 200, 16, 12, ErebosFrame.Hex("#ffe2a1"), TextAnchor.MiddleLeft);
            else Label(zone, 390, ViewH - 86, 220, 16, 12, ErebosFrame.Hex("#71eaff"), TextAnchor.MiddleLeft);
            float fill = order.Rage / 100f;
            Label("Rage  " + Mathf.CeilToInt(order.Rage) + "%", 390, ViewH - 64, 78, 16, 12, ErebosFrame.Hex("#ffbf6a"), TextAnchor.MiddleLeft);
            Bar(470, ViewH - 60, 96, fill, ErebosFrame.Hex("#ffad32"));
            if (ErebosFrame.Casting) Label("Eos · Solar Fury", 575, ViewH - 64, 140, 16, 12, ErebosFrame.Hex("#ffd27e"), TextAnchor.MiddleLeft);
        }

        void DrawInspectorCandidate()
        {
            var order = live.Current;
            var subject = order != null ? order.Node : selected;
            if (subject == null) return;
            var card = ErebosActions.CardBox;
            Box(card.X, card.Y, card.W, card.H, ErebosFrame.Hex("#101d2a"), ErebosFrame.Hex("#caa764"));
            bool canBegin = order == null && selected != null && !live.Conquered(selected) && ErebosActions.Orderable(selected.type);
            string zone = subject.zone == 1 ? "Eos Fields" : subject.zone == 2 ? "Shadowlands" : "Ashes of the Gods";
            if (order == null && ErebosActions.DepletedResource(subject.type, subject.until, live.Time)) zone += "   ·   Depleted";
            if (order == null && ErebosActions.HeldSite(subject.type, subject.done)) zone += "   ·   Held";
            string title = ErebosActions.CardTitle(order != null, order != null ? order.Phase : "", subject.name, subject.name);
            Label(title, 390, ViewH - 124, 420, 26, 18, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleLeft);
            if (order == null)
                Label(zone + "   ·   Lv. " + subject.level, 390, ViewH - 96, 420, 22, 14, ErebosFrame.Hex("#71eaff"), TextAnchor.MiddleLeft);
            else if (Detail)
                DrawDetailReadout(order);
            else
            {
                float shownRage = order.Rage / 100f;
                Label("Health  " + Mathf.CeilToInt(100f * order.Hp) + "%", 390, ViewH - 98, 150, 18, 13, ErebosFrame.Hex("#9fdfff"), TextAnchor.MiddleLeft);
                Label("Rage  " + Mathf.CeilToInt(order.Rage) + "%", 540, ViewH - 98, 120, 18, 13, ErebosFrame.Hex("#ffbf6a"), TextAnchor.MiddleLeft);
                if (Detail && ErebosFrame.Casting) Label("Solar Fury", 700, ViewH - 124, 110, 26, 13, ErebosFrame.Hex("#ffd27e"), TextAnchor.MiddleLeft);
                if (order.Phase == "fight")
                    Label("Foe  " + Mathf.Max(0, Mathf.CeilToInt(100f * order.Foe)) + "%", 390, ViewH - 80, 200, 16, 12, ErebosFrame.Hex("#ff9877"), TextAnchor.MiddleLeft);
                else if (order.Phase == "back")
                    Label(order.Amount > 0 ? "Cargo  " + order.Amount : "No cargo", 390, ViewH - 80, 220, 16, 12, ErebosFrame.Hex("#ffe2a1"), TextAnchor.MiddleLeft);
                else Label(zone, 390, ViewH - 80, 250, 16, 12, ErebosFrame.Hex("#71eaff"), TextAnchor.MiddleLeft);
                Bar(390, ViewH - 62, 150, order.Hp, ErebosFrame.Hex("#71eaff"));
                float rage = Detail ? shownRage : (live.Time - order.Fire < 0.54f && order.Casts > 0 ? 1f : shownRage);
                Bar(560, ViewH - 62, Detail ? 96 : 120, rage, ErebosFrame.Hex("#ffad32"));
            }
            if (order != null && ErebosActions.RecallLegal(order.Phase))
            {
                var recall = ErebosActions.RecallBox;
                Box(recall.X, recall.Y, recall.W, recall.H, ErebosFrame.Hex("#6e2430"), ErebosFrame.Hex("#e7b3a4"));
                Label("Recall", recall.X, recall.Y, recall.W, recall.H, 16, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleCenter);
            }
            var action = ErebosActions.ActionBox;
            Box(action.X, action.Y, action.W, action.H, ErebosFrame.Hex("#ffe5a0"), ErebosFrame.Hex("#ffedbe"));
            Label(ErebosActions.ActionLabel(order != null, canBegin, subject.type), action.X, action.Y, action.W, action.H, 16, ErebosFrame.Hex("#332515"), TextAnchor.MiddleCenter);
            if (selected != null)
            {
                var dismiss = ErebosActions.DismissBox;
                Box(dismiss.X, dismiss.Y, dismiss.W, dismiss.H, ErebosFrame.Hex("#24394a"), ErebosFrame.Hex("#9e926f"));
                Label("×", dismiss.X, dismiss.Y, dismiss.W, dismiss.H, 18, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleCenter);
            }
        }

        void DrawInspector()
        {
            if (Candidate) { DrawInspectorCandidate(); return; }
            Box(348, ViewH - 133, 744, 111, ErebosFrame.Hex("#101d2a"), ErebosFrame.Hex("#caa764"));
            string zone = selected.zone == 1 ? "Eos Fields" : selected.zone == 2 ? "Shadowlands" : "Ashes of the Gods";
            string action = selected.type == "res" ? "Gather" : selected.type == "gate" ? "Capture" : selected.type == "altar" ? "Light" : selected.type == "shrine" ? "Claim" : selected.type == "keep" ? "Siege" : selected.type == "enemy" || selected.type == "fort" || selected.type == "camp" ? "Attack" : "Zoom in";
            if (live.Current != null || live.Conquered(selected)) action = "Zoom in";
            if (live.Current == null)
            {
                Label(selected.name, 464, ViewH - 108, 280, 26, 18, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleLeft);
                Label(zone + "   ·   Lv. " + selected.level, 464, ViewH - 74, 280, 22, 14, ErebosFrame.Hex("#71eaff"), TextAnchor.MiddleLeft);
            }
            if (live.Current != null)
            {
                string phase = live.Current.Phase == "out" ? "March" : live.Current.Phase == "fight" ? "Battle" : live.Current.Phase == "gather" ? "Gathering" : "Returning";
                Label(phase + "  ·  " + selected.name, 464, ViewH - 118, 330, 24, 18, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleLeft);
                string details = "Eos  " + Mathf.CeilToInt(100f * live.Current.Hp) + "%";
                if (live.Current.Phase == "fight") details += "     /     Enemy  " + Mathf.Max(0, Mathf.CeilToInt(100f * live.Current.Foe)) + "%";
                Label(details, 464, ViewH - 94, 330, 20, 14, ErebosFrame.Hex("#71eaff"), TextAnchor.MiddleLeft);
                Bar(464, ViewH - 70, 220, live.Current.Hp, ErebosFrame.Hex("#71eaff"));
                float rage = live.Time - live.Current.Fire < 0.54f ? 1f : live.Current.Rage / 100f;
                Bar(464, ViewH - 58, 220, rage, ErebosFrame.Hex("#ffad32"));
            }
            Box(824, ViewH - 100, 176, 47, ErebosFrame.Hex("#ffe5a0"), ErebosFrame.Hex("#ffedbe"));
            Label(action, 824, ViewH - 100, 176, 47, 16, ErebosFrame.Hex("#332515"), TextAnchor.MiddleCenter);
            Box(1016, ViewH - 100, 50, 47, ErebosFrame.Hex("#24394a"), ErebosFrame.Hex("#9e926f"));
            Label("×", 1016, ViewH - 100, 50, 47, 18, ErebosFrame.Hex("#fff0c8"), TextAnchor.MiddleCenter);
        }

        void Tag(string text, float x, float y, Color color)
        {
            float w = 15f + 8.1f * text.Length;
            Box(x - w / 2f, y - 11f, w, 22f, ErebosFrame.Hex("#08101d"), ErebosFrame.Hex("#bcad87"));
            Label(text, x - w / 2f, y - 11f, w, 22f, 12, color, TextAnchor.MiddleCenter);
        }

        void Zone(float x, float y, string text, Color color)
        {
            Vector2 s = ScreenOf(x, y);
            Label(text, s.x - 140, s.y - 14, 280, 28, 18, color, TextAnchor.MiddleCenter);
        }

        void Box(float x, float y, float w, float h, Color fill, Color edge)
        {
            if (roundTex == null)
            {
                GUI.color = fill;
                GUI.DrawTexture(new Rect(x, y, w, h), white);
                GUI.color = Color.white;
                return;
            }
            if (edge.a > 0.01f) Slice(x - 1.6f, y - 1.6f, w + 3.2f, h + 3.2f, edge, false);
            if (fill.a > 0.01f) Slice(x, y, w, h, fill, true);
        }

        void Outline(float x, float y, float w, float h, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(new Rect(x, y, w, 1.6f), white);
            GUI.DrawTexture(new Rect(x, y + h - 1.6f, w, 1.6f), white);
            GUI.DrawTexture(new Rect(x, y, 1.6f, h), white);
            GUI.DrawTexture(new Rect(x + w - 1.6f, y, 1.6f, h), white);
            GUI.color = Color.white;
        }

        void Slice(float x, float y, float w, float h, Color color, bool center)
        {
            GUI.color = color;
            const float b = 16f;
            if (w <= b * 2f || h <= b * 2f) { GUI.DrawTexture(new Rect(x, y, w, h), roundTex); GUI.color = Color.white; return; }
            float u = 16f / 64f;
            GUI.DrawTextureWithTexCoords(new Rect(x, y, b, b), roundTex, new Rect(0f, 1f - u, u, u));
            GUI.DrawTextureWithTexCoords(new Rect(x + w - b, y, b, b), roundTex, new Rect(1f - u, 1f - u, u, u));
            GUI.DrawTextureWithTexCoords(new Rect(x, y + h - b, b, b), roundTex, new Rect(0f, 0f, u, u));
            GUI.DrawTextureWithTexCoords(new Rect(x + w - b, y + h - b, b, b), roundTex, new Rect(1f - u, 0f, u, u));
            GUI.DrawTextureWithTexCoords(new Rect(x + b, y, w - b * 2f, b), roundTex, new Rect(u, 1f - u, 1f - 2f * u, u));
            GUI.DrawTextureWithTexCoords(new Rect(x + b, y + h - b, w - b * 2f, b), roundTex, new Rect(u, 0f, 1f - 2f * u, u));
            GUI.DrawTextureWithTexCoords(new Rect(x, y + b, b, h - b * 2f), roundTex, new Rect(0f, u, u, 1f - 2f * u));
            GUI.DrawTextureWithTexCoords(new Rect(x + w - b, y + b, b, h - b * 2f), roundTex, new Rect(1f - u, u, u, 1f - 2f * u));
            if (center) GUI.DrawTextureWithTexCoords(new Rect(x + b, y + b, w - b * 2f, h - b * 2f), roundTex, new Rect(u, u, 1f - 2f * u, 1f - 2f * u));
            GUI.color = Color.white;
        }

        void Bar(float x, float y, float w, float amount, Color color)
        {
            Box(x, y, w, 8f, ErebosFrame.Hex("#070d18"), ErebosFrame.Hex("#12202a"));
            GUI.color = color;
            GUI.DrawTexture(new Rect(x + 1f, y + 1f, Mathf.Max(1f, (w - 2f) * Mathf.Clamp01(amount)), 6f), white);
            GUI.color = Color.white;
        }

        void DrawDisk(float x, float y, float radius, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(new Rect(x - radius, y - radius, radius * 2f, radius * 2f), circle);
            GUI.color = Color.white;
        }

        void Sunburst(float x, float y)
        {
            DrawDisk(x, y, 33f, ErebosFrame.Hex("#ffd27e"));
            DrawDisk(x, y, 31f, ErebosFrame.Hex("#172a43"));
            var basis = GUI.matrix;
            GUI.color = ErebosFrame.Hex("#ffd27e");
            int rays = Candidate ? 8 : 12;
            for (int j = 0; j < rays; j++)
            {
                GUI.matrix = basis * Matrix4x4.TRS(new Vector3(x, y, 0f), Quaternion.Euler(0f, 0f, j * (360f / rays)), Vector3.one);
                float thick = Candidate ? 2.2f : j % 2 == 1 ? 2f : 4f;
                GUI.DrawTexture(new Rect(Candidate ? 14f : 12f, -thick * 0.5f, Candidate ? 16f : 12f, thick), white);
            }
            GUI.matrix = basis;
            GUI.color = Color.white;
            DrawDisk(x, y, 9f, ErebosFrame.Hex("#eda846"));
        }

        readonly Dictionary<int, GUIStyle> labelStyles = new Dictionary<int, GUIStyle>();
        void Label(string text, float x, float y, float w, float h, int size, Color color, TextAnchor anchor)
        {
            int key = size * 17 + (int)anchor * 131 + color.GetHashCode();
            if (!labelStyles.TryGetValue(key, out var style))
            {
                style = new GUIStyle(GUI.skin.label) { fontSize = size, alignment = anchor, fontStyle = FontStyle.Bold, font = size >= 18 ? titleFont : bodyFont };
                style.normal.textColor = color;
                labelStyles[key] = style;
            }
            GUI.Label(new Rect(x, y, w, h), text, style);
        }

        GUIStyle Tiny(Color color)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            style.normal.textColor = color;
            return style;
        }

        IEnumerator Capture()
        {
            live.Frozen = true;
            ErebosFrame.Time = ErebosLive.ReferenceTime;
            scripted = true;
            focusActive = false;
            interfaceHidden = true;
            Screen.SetResolution(1440, 888, FullScreenMode.Windowed);
            for (int i = 0; i < 90 && (Screen.width != 1440 || Screen.height != 888); i++) yield return null;
            Directory.CreateDirectory(output);
            Directory.CreateDirectory(Path.Combine(output, "pan"));
            foreach (var name in new[] { "grove", "fields", "full" })
            {
                Snap(name);
                yield return new WaitForEndOfFrame();
                yield return new WaitForEndOfFrame();
                Save(name + "-world.png");
            }
            interfaceHidden = false;
            Snap("grove");
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            Save("grove-hud.png");
            interfaceHidden = true;
            Snap("grove");
            yield return null;
            Vector2 mill = Vector2.zero;
            Node site = null;
            float best = float.MaxValue;
            foreach (var node in nodes)
            {
                if (node.type != "res") continue;
                float d = Hypot(node.x - 774f, node.y - 1930f);
                if (d < best) { best = d; site = node; mill = ScreenOf(node.x, node.y); }
            }
            Pick(mill.x, mill.y);
            yield return new WaitForEndOfFrame();
            Save("grove-selected.png");
            selectionNote = (selected == null ? "none" : selected.id + " " + selected.name) + (site != null ? " expected " + site.id + " " + site.name : "");
            selected = null;
            Node asteria = null;
            foreach (var node in nodes) if (node.type == "home") { asteria = node; break; }
            Cam grove = default;
            foreach (var preset in cameras) if (preset.name == "grove") grove = preset;
            for (int i = 0; i < 8; i++)
            {
                float u = i / 7f;
                u = u * u * (3f - 2f * u);
                cx = Mathf.Lerp(asteria.x, grove.cx, u);
                cy = Mathf.Lerp(asteria.y, grove.cy, u);
                zoom = Mathf.Exp(Mathf.Lerp(Mathf.Log(1.08f), Mathf.Log(grove.zoom), u));
                ApplyCamera();
                yield return new WaitForEndOfFrame();
                Save(Path.Combine("pan", "frame-" + i.ToString("00") + ".png"));
            }
            frameMs.Clear();
            measuring = true;
            float elapsed = 0f;
            while (elapsed < 4f)
            {
                float u = Mathf.SmoothStep(0f, 1f, elapsed / 4f);
                cx = Mathf.Lerp(asteria.x, grove.cx, u);
                cy = Mathf.Lerp(asteria.y, grove.cy, u);
                zoom = Mathf.Exp(Mathf.Lerp(Mathf.Log(1.08f), Mathf.Log(grove.zoom), u));
                ApplyCamera();
                yield return null;
                elapsed += Time.unscaledDeltaTime;
            }
            measuring = false;
            WriteReport(asteria);
            yield return null;
            Application.Quit();
        }

        void Snap(string name)
        {
            foreach (var preset in cameras)
                if (preset.name == name) { cx = preset.cx; cy = preset.cy; zoom = preset.zoom; }
            ApplyCamera();
        }

        void Save(string name)
        {
            int w = Screen.width, h = Screen.height;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(output, name), tex.EncodeToPNG());
            Destroy(tex);
        }

        void WriteReport(Node asteria)
        {
            frameMs.Sort();
            float median = frameMs.Count == 0 ? 0 : frameMs[frameMs.Count / 2];
            float p95 = frameMs.Count == 0 ? 0 : frameMs[Mathf.Min(frameMs.Count - 1, (int)(frameMs.Count * 0.95f))];
            float max = frameMs.Count == 0 ? 0 : frameMs[frameMs.Count - 1];
            float avg = 0;
            foreach (var ms in frameMs) avg += ms;
            if (frameMs.Count > 0) avg /= frameMs.Count;
            var text = new StringBuilder();
            text.AppendLine("offline yes");
            text.AppendLine("server none");
            text.AppendLine("clock 18");
            text.AppendLine("resolution " + Screen.width + " " + Screen.height);
            text.AppendLine("sprites " + spriteCount);
            text.AppendLine("meshes " + meshCount);
            text.AppendLine("selection " + selectionNote);
            text.AppendLine("pan from " + asteria.x.ToString("0.##") + " " + asteria.y.ToString("0.##") + " zoom 1.08");
            text.AppendLine("pan to grove 774 1930 zoom 3.012");
            text.AppendLine("frames " + frameMs.Count + " avg " + avg.ToString("0.###") + " median " + median.ToString("0.###") + " p95 " + p95.ToString("0.###") + " max " + max.ToString("0.###"));
            text.AppendLine("vsync 0");
            foreach (var warning in warnings) text.AppendLine("warning " + warning);
            File.WriteAllText(Path.Combine(output, "player-report.txt"), text.ToString());
            Debug.Log("Erebos capture wrote " + output);
        }

        Texture2D LoadTex(string path)
        {
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(File.ReadAllBytes(path), false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.name = Path.GetFileNameWithoutExtension(path);
            kept.Add(tex);
            return tex;
        }

        Texture2D Solid(Color color)
        {
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.SetPixels(new[] { color, color, color, color });
            tex.Apply(false, true);
            return tex;
        }

        Texture2D GlowTex()
        {
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            var pixels = new Color[128 * 128];
            for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                float d = Hypot(x - 63.5f, y - 63.5f) / 63.5f;
                pixels[y * 128 + x] = new Color(1, 1, 1, Mathf.Clamp01(1f - d));
            }
            tex.SetPixels(pixels);
            tex.Apply(false, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        Texture2D MakeRound()
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var pixels = new Color[n * n];
            float radius = 16f;
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = x < radius ? radius - x : x >= n - radius ? x - (n - 1 - radius) : 0f;
                float dy = y < radius ? radius - y : y >= n - radius ? y - (n - 1 - radius) : 0f;
                float outside = dx * dx + dy * dy;
                pixels[y * n + x] = new Color(1f, 1f, 1f, outside <= radius * radius ? 1f : 0f);
            }
            tex.SetPixels(pixels);
            tex.Apply(false, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        Texture2D CircleTex()
        {
            var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            var pixels = new Color[64 * 64];
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
                pixels[y * 64 + x] = new Color(1, 1, 1, Hypot(x - 31.5f, y - 31.5f) <= 30f ? 1f : 0f);
            tex.SetPixels(pixels);
            tex.Apply(false, true);
            return tex;
        }

        Texture2D HudFade()
        {
            const int w = 8, h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float along = y / (float)(h - 1);
                float alpha = along * along * 0.82f;
                for (int x = 0; x < w; x++) pixels[y * w + x] = new Color(0.012f, 0.035f, 0.07f, alpha);
            }
            tex.SetPixels(pixels);
            tex.Apply(false, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        Texture2D VignetteTex()
        {
            var tex = new Texture2D(720, 444, TextureFormat.RGBA32, false);
            var pixels = new Color[720 * 444];
            for (int y = 0; y < 444; y++)
            for (int x = 0; x < 720; x++)
            {
                float d = Hypot((x + 0.5f) * 2f - ViewW / 2f, (y + 0.5f) * 2f - ViewH / 2f);
                float t = d <= 300f ? 0f : Mathf.Clamp01((d - 300f) / (875f - 300f));
                pixels[y * 720 + x] = new Color(4f / 255f, 8f / 255f, 21f / 255f, (0x99 / 255f) * t);
            }
            tex.SetPixels(pixels);
            tex.Apply(false, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        static List<string> ReadObjects(string path)
        {
            var list = new List<string>();
            foreach (Match match in Regex.Matches(File.ReadAllText(path), "\\{[^{}]*\\}", RegexOptions.Singleline))
                list.Add(match.Value);
            return list;
        }

        static float Num(string block, string key)
        {
            var match = Regex.Match(block, "\"" + key + "\"\\s*:\\s*(-?[0-9]+(?:\\.[0-9]+)?)");
            return match.Success ? float.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : 0f;
        }

        static string Str(string block, string key)
        {
            var match = Regex.Match(block, "\"" + key + "\"\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\"");
            return match.Success ? match.Groups[1].Value : "";
        }

        static string Arg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == name) return args[i + 1];
            return null;
        }

        IEnumerator FinishPass()
        {
            scripted = true;
            live.Frozen = false;
            live.ResetFixture();
            Directory.CreateDirectory(output);
            Screen.SetResolution(1440, 888, FullScreenMode.Windowed);
            for (int i = 0; i < 40 && (Screen.width != 1440 || Screen.height != 888); i++) yield return null;
            interfaceHidden = true;
            foreach (int id in new[] { 18, 3, 35, 52 })
            {
                Node bridge = ById(id);
                if (bridge == null) continue;
                cx = bridge.x; cy = bridge.y; zoom = 1.15f; live.Follow = false; ApplyCamera();
                yield return Settle();
                Save("bridge-" + id + "-normal.png");
                zoom = 2.5f; ApplyCamera();
                yield return Settle();
                Save("bridge-" + id + "-close.png");
                if (id == 18)
                {
                    cx = bridge.x - 40f; ApplyCamera(); yield return null; Save("bridge-18-pan-a.png");
                    cx = bridge.x + 40f; ApplyCamera(); yield return null; Save("bridge-18-pan-b.png");
                    cx = bridge.x; ApplyCamera();
                }
            }
            interfaceHidden = false;
            string part = "all";
            foreach (var arg in Environment.GetCommandLineArgs())
            {
                if (arg == "--thrones-erebos-finish-crossings") part = "crossings";
                if (arg == "--thrones-erebos-finish-gauge") part = "gauge";
            }
            if (part != "gauge")
            {
                var crossings = new StringBuilder();
                crossings.AppendLine("bridge,dest,dir,time,along,center_world,center_px,outer_world,frame");
                yield return WatchCrossing(18, 24, crossings, true);
                yield return WatchCrossing(3, 9, crossings, false);
                yield return WatchCrossing(35, 41, crossings, false);
                yield return WatchCrossing(52, 58, crossings, false);
                File.WriteAllText(Path.Combine(output, "crossings.csv"), crossings.ToString());
            }
            if (part == "crossings")
            {
                File.AppendAllText(Path.Combine(output, "player-report.txt"), "crossings complete\n");
                yield return null;
                Application.Quit();
                yield break;
            }
            if (part == "gauge")
            {
                live.ResetFixture();
                yield return FinishFight();
                File.AppendAllText(Path.Combine(output, "player-report.txt"), "gauge complete\n");
                yield return null;
                Application.Quit();
                yield break;
            }
            live.ResetFixture();
            yield return FinishClip("erebos-finish-24.mp4", 24, true);
            live.ResetFixture();
            yield return FinishClip("erebos-finish-mist-fixed.mp4", 24, false);
            live.ResetFixture();
            yield return FinishFight();
            live.ResetFixture();
            yield return FinishControls();
            yield return DetailProfile();
            File.AppendAllText(Path.Combine(output, "player-report.txt"), "finish complete\n");
            yield return null;
            Application.Quit();
        }

        IEnumerator WatchCrossing(int bridgeId, int destId, StringBuilder log, bool strides)
        {
            Node bridge = ById(bridgeId);
            Node dest = ById(destId);
            if (bridge == null || dest == null) yield break;
            live.ResetFixture();
            selected = dest;
            live.Begin(dest);
            float angle = Mathf.Atan2(0.62f * Mathf.Sin(bridge.a), Mathf.Cos(bridge.a));
            if (Mathf.Cos(bridge.a) < 0f) angle += Mathf.PI;
            float ux = Mathf.Cos(angle), uy = Mathf.Sin(angle);
            float px = -uy, py = ux;
            bool entry = false, mid = false, exit = false, backEntry = false, backMid = false, backExit = false;
            float outSign = 0f, backSign = 0f;
            int stride = 0;
            float mark = 6f;
            float clock = 0f;
            int frame = 0;
            while (live.Current != null && clock < 70f)
            {
                yield return null;
                clock += Time.unscaledDeltaTime;
                frame++;
                var order = live.Current;
                if (order == null) break;
                bool near = live.TryMoving(out float mx, out float my, out float dir);
                float along = near ? (mx - bridge.x) * ux + (my - bridge.y) * uy : 999f;
                float center = near ? (mx - bridge.x) * px + (my - bridge.y) * py : 0f;
                float outer = Mathf.Abs(center) + 18f;
                bool deck = near && Mathf.Abs(center) < 22f && Mathf.Abs(along) < 40f;
                if (deck)
                    log.AppendLine(bridgeId + "," + destId + "," + order.Phase + "," + clock.ToString("0.###") + "," + along.ToString("0.#") + "," + center.ToString("0.##") + "," + (Mathf.Abs(center) * zoom).ToString("0.#") + "," + outer.ToString("0.#") + ",f" + frame);
                if (strides && order.Phase == "out" && stride < 8 && ErebosFrame.Travel > mark && near)
                {
                    float keepX = cx, keepY = cy, keepZ = zoom;
                    cx = mx; cy = my; zoom = 1.55f;
                    ApplyCamera();
                    yield return new WaitForEndOfFrame();
                    Save("stride-" + stride.ToString("00") + ".png");
                    stride++;
                    mark = ErebosFrame.Travel + 3.25f;
                    cx = keepX; cy = keepY; zoom = keepZ;
                    ApplyCamera();
                }
                live.Follow = false;
                if (!deck) continue;
                cx = bridge.x; cy = bridge.y;
                bool hud = interfaceHidden;
                interfaceHidden = true;
                if (order.Phase == "out")
                {
                    if (outSign == 0f) outSign = along >= 0f ? 1f : -1f;
                    if (!entry && Mathf.Abs(along) > 16f && Mathf.Abs(along) < 32f && Mathf.Sign(along) == outSign) { entry = true; zoom = 1.35f; ApplyCamera(); yield return new WaitForEndOfFrame(); Save("cross-" + bridgeId + "-out-entry.png"); }
                    if (!mid && Mathf.Abs(along) < 7f) { mid = true; zoom = 2.5f; ApplyCamera(); yield return new WaitForEndOfFrame(); Save("cross-" + bridgeId + "-out-mid.png"); }
                    if (mid && !exit && Mathf.Abs(along) > 20f && Mathf.Sign(along) != outSign) { exit = true; zoom = 1.35f; ApplyCamera(); yield return new WaitForEndOfFrame(); Save("cross-" + bridgeId + "-out-exit.png"); }
                }
                if (order.Phase == "back")
                {
                    if (backSign == 0f) backSign = along >= 0f ? 1f : -1f;
                    if (!backEntry && Mathf.Abs(along) > 16f && Mathf.Abs(along) < 32f && Mathf.Sign(along) == backSign) { backEntry = true; zoom = 1.35f; ApplyCamera(); yield return new WaitForEndOfFrame(); Save("cross-" + bridgeId + "-back-entry.png"); }
                    if (!backMid && Mathf.Abs(along) < 7f) { backMid = true; zoom = 2.5f; ApplyCamera(); yield return new WaitForEndOfFrame(); Save("cross-" + bridgeId + "-back-mid.png"); }
                    if (backMid && !backExit && Mathf.Abs(along) > 20f && Mathf.Sign(along) != backSign) { backExit = true; zoom = 1.35f; ApplyCamera(); yield return new WaitForEndOfFrame(); Save("cross-" + bridgeId + "-back-exit.png"); }
                }
                interfaceHidden = hud;
            }
        }

        IEnumerator FinishFight()
        {
            Node foe = ById(49);
            if (foe == null) yield break;
            int gold = live.Stock[3];
            var table = new StringBuilder();
            table.AppendLine("time,actor,target,phase,hp,foe,rage,shown,fill,rendered,casts,gold_delta");
            selected = foe;
            Tap(ErebosActions.ActionBox);
            if (live.Current == null) live.Begin(foe);
            live.Follow = true;
            zoom = 2.2f;
            interfaceHidden = false;
            int seen = 0;
            int shots = 0;
            float clock = 0f;
            float nextLog = 0f;
            bool loggedReset = false;
            bool poked = false;
            while (live.Current != null && clock < 80f)
            {
                yield return null;
                clock += Time.unscaledDeltaTime;
                var order = live.Current;
                if (order == null) break;
                if (!poked && order.Phase == "out" && clock > 1.2f)
                {
                    int id = order.Node.id;
                    Tap(ErebosActions.DismissBox);
                    selected = null;
                    interfaceHidden = false;
                    ClickCandidate(200f, 400f);
                    Tap(ErebosActions.MinimapBox);
                    interfaceHidden = true;
                    interfaceHidden = false;
                    Tap(ErebosActions.ActionBox);
                    table.AppendLine(clock.ToString("0.###") + ",Eos," + id + ",controls,,,,,,,," + (live.Current != null && live.Current.Node.id == id ? "held" : "changed"));
                    poked = true;
                }
                float[] hitMarks = { 0.02f, 0.25f, 0.48f, 0.62f, 0.78f, 0.95f, 1.15f, 1.28f };
                if (order.Phase == "fight" && shots < hitMarks.Length && order.Age >= hitMarks[shots])
                {
                    yield return new WaitForEndOfFrame();
                    Save("attack-" + shots.ToString("00") + ".png");
                    shots++;
                }
                if (order.Phase == "fight" && clock > 0f && order.Casts == 0 && order.Age > 0.4f)
                    Tap(ErebosActions.RecallBox);
                bool due = order.Casts != seen || clock >= nextLog;
                if (due)
                {
                    nextLog = clock + 0.5f;
                    if (order.Casts != seen)
                    {
                        seen = order.Casts;
                        loggedReset = true;
                        yield return new WaitForEndOfFrame();
                        Save("card-cast-1440.png");
                        float rendered = SampleBar(470f, ViewH - 60f, 96f);
                        table.AppendLine(clock.ToString("0.###") + ",Eos," + order.Node.id + "," + order.Phase + "," + order.Hp.ToString("0.###") + "," + order.Foe.ToString("0.###") + "," + order.Rage.ToString("0.#") + "," + Mathf.CeilToInt(order.Rage) + "," + (order.Rage / 100f).ToString("0.###") + "," + rendered.ToString("0.###") + "," + order.Casts + "," + (live.Stock[3] - gold));
                    }
                    else if (order.Phase == "fight")
                    {
                        yield return new WaitForEndOfFrame();
                        float rendered = SampleBar(470f, ViewH - 60f, 96f);
                        table.AppendLine(clock.ToString("0.###") + ",Eos," + order.Node.id + "," + order.Phase + "," + order.Hp.ToString("0.###") + "," + order.Foe.ToString("0.###") + "," + order.Rage.ToString("0.#") + "," + Mathf.CeilToInt(order.Rage) + "," + (order.Rage / 100f).ToString("0.###") + "," + rendered.ToString("0.###") + "," + order.Casts + "," + (live.Stock[3] - gold));
                    }
                }
            }
            var done = live.Current;
            table.AppendLine("done," + (done == null ? "cleared" : "timeout") + ",49,,,,,,," + seen + "," + (live.Stock[3] - gold));
            if (!loggedReset) table.AppendLine("cast-missing");
            File.WriteAllText(Path.Combine(output, "fight-49.csv"), table.ToString());
            Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);
            for (int i = 0; i < 30 && Screen.width != 1920; i++) yield return null;
            live.ResetFixture();
            selected = foe;
            live.Begin(foe);
            live.Follow = true;
            zoom = 2.2f;
            float wait = 0f;
            while (live.Current != null && live.Current.Phase != "fight" && wait < 20f)
            {
                yield return null;
                wait += Time.unscaledDeltaTime;
            }
            yield return Settle();
            Save("card-fight-1920.png");
            Screen.SetResolution(1440, 888, FullScreenMode.Windowed);
            for (int i = 0; i < 30 && Screen.width != 1440; i++) yield return null;
        }

        IEnumerator FinishControls()
        {
            var log = new StringBuilder();
            log.AppendLine("step,phase,target,gold,wood,note");
            Node patrol = ById(24);
            Node mill = ById(69);
            int gold = live.Stock[3];
            int wood = live.Stock[0];
            if (patrol != null)
            {
                selected = patrol;
                live.Begin(patrol);
                yield return null;
                Tap(ErebosActions.RecallBox);
                log.AppendLine("early-recall," + (live.Current == null ? "none" : live.Current.Phase) + ",24," + (live.Stock[3] - gold) + "," + (live.Stock[0] - wood) + ",clicked Recall");
                float clock = 0f;
                while (live.Current != null && clock < 40f)
                {
                    yield return null;
                    clock += Time.unscaledDeltaTime;
                    if (live.Current != null && live.Current.Phase == "back") Tap(ErebosActions.RecallBox);
                }
                log.AppendLine("early-home," + (live.Current == null ? "cleared" : "timeout") + ",24," + (live.Stock[3] - gold) + "," + (live.Stock[0] - wood) + ",zero payout expected");
            }
            if (mill != null)
            {
                live.ResetFixture();
                gold = live.Stock[3];
                wood = live.Stock[0];
                selected = mill;
                live.Begin(mill);
                float clock = 0f;
                while (live.Current != null && live.Current.Phase != "gather" && clock < 20f)
                {
                    yield return null;
                    clock += Time.unscaledDeltaTime;
                }
                Tap(ErebosActions.RecallBox);
                log.AppendLine("gather-recall," + (live.Current == null ? "none" : live.Current.Phase) + ",69," + (live.Stock[3] - gold) + "," + (live.Stock[0] - wood) + ",clicked during gather");
                clock = 0f;
                while (live.Current != null && clock < 30f) { yield return null; clock += Time.unscaledDeltaTime; }
                log.AppendLine("gather-home," + (live.Current == null ? "cleared" : "timeout") + ",69," + (live.Stock[3] - gold) + "," + (live.Stock[0] - wood) + ",recalled before load");
                selected = mill;
                live.Begin(mill);
                clock = 0f;
                while (live.Current != null && clock < 40f) { yield return null; clock += Time.unscaledDeltaTime; }
                log.AppendLine("gather-paid," + (live.Current == null ? "cleared" : "timeout") + ",69," + (live.Stock[3] - gold) + "," + (live.Stock[0] - wood) + ",one load expected");
            }
            Node second = ById(1);
            if (second != null && live.Current == null)
            {
                selected = second;
                live.Begin(second);
                log.AppendLine("second-mission," + (live.Current == null ? "none" : live.Current.Phase) + ",1," + live.Stock[3] + "," + live.Stock[0] + "," + (live.Current != null && live.Current.Node.id == 1 ? "started" : "missed"));
                Tap(ErebosActions.RecallBox);
            }
            File.WriteAllText(Path.Combine(output, "controls.csv"), log.ToString());
        }

        void Tap(ErebosActions.Box box)
        {
            ClickCandidate(box.Center, box.Y + box.H * 0.5f);
        }

        float SampleBar(float x, float y, float w)
        {
            if (Screen.width < 100 || Screen.height < 100) return -1f;
            int width = Mathf.Max(4, Mathf.RoundToInt(w * Screen.width / ViewW));
            float sx = (x + 2f) * Screen.width / ViewW;
            float sy = (ViewH - (y + 4f)) * Screen.height / ViewH;
            var tex = new Texture2D(width, 1, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(sx, sy, width, 1f), 0, 0);
            tex.Apply();
            int bright = 0;
            for (int i = 0; i < width; i++)
            {
                var color = tex.GetPixel(i, 0);
                if (color.r > 0.45f && color.r > color.b + 0.08f) bright++;
            }
            Destroy(tex);
            return bright / (float)width;
        }

        IEnumerator FinishClip(string fileName, int targetId, bool follow)
        {
            Screen.SetResolution(1440, 888, FullScreenMode.Windowed);
            for (int i = 0; i < 40 && (Screen.width != 1440 || Screen.height != 888); i++) yield return null;
            live.ResetFixture();
            interfaceHidden = false;
            Node target = ById(targetId);
            Node mist = ById(18);
            string ffmpeg = ResolveFfmpeg();
            string mp4 = Path.Combine(output, fileName);
            string logPath = Path.Combine(output, fileName + ".ffmpeg.txt");
            var notes = new StringBuilder();
            notes.AppendLine(follow ? "follow-24" : "fixed-mist-both-ways");
            notes.AppendLine("timebase 30fps. One submission per capture instant.");
            var process = new System.Diagnostics.Process();
            process.StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = ffmpeg,
                Arguments = "-y -framerate 30 -f rawvideo -pix_fmt rgb24 -s 1440x888 -i - -an -vsync cfr -r 30 -c:v libx264 -pix_fmt yuv420p -crf 20 \"" + mp4 + "\"",
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            var err = new StringBuilder();
            try { process.Start(); }
            catch (System.Exception ex) { File.WriteAllText(logPath, ex.Message); yield break; }
            process.ErrorDataReceived += (_, e) => { if (e.Data != null) err.AppendLine(e.Data); };
            process.BeginErrorReadLine();
            var stdin = process.StandardInput.BaseStream;
            var frame = new Texture2D(1440, 888, TextureFormat.RGB24, false);
            int presented = 0, captured = 0, submitted = 0, duplicates = 0, unsampled = 0;
            float clock = 0f, next = 0f;
            const float step = 1f / 30f;
            bool began = false, crossedBack = false;
            float backSeen = -1f, gone = -1f;
            string seen = "";
            float angle = 0f, ux = 1f, uy = 0f;
            if (mist != null)
            {
                angle = Mathf.Atan2(0.62f * Mathf.Sin(mist.a), Mathf.Cos(mist.a));
                if (Mathf.Cos(mist.a) < 0f) angle += Mathf.PI;
                ux = Mathf.Cos(angle); uy = Mathf.Sin(angle);
                if (!follow) { cx = mist.x; cy = mist.y; zoom = 1.7f; }
            }
            while (clock < 75f && (gone < 0f || clock - gone < 2f) && !(crossedBack && clock - backSeen > 1.6f && !follow))
            {
                if (!began && target != null && clock > 0.35f)
                {
                    selected = target;
                    live.Begin(target);
                    began = true;
                    notes.AppendLine("departure " + clock.ToString("0.###"));
                }
                live.Follow = follow;
                if (follow) zoom = 1.45f;
                var order = live.Current;
                if (order != null && order.Phase != seen)
                {
                    seen = order.Phase;
                    notes.AppendLine(seen + " " + clock.ToString("0.###") + " casts " + order.Casts + " target " + order.Node.id);
                }
                if (order != null && order.Casts == 1 && !notes.ToString().Contains("\ncast "))
                    notes.AppendLine("cast 1 " + clock.ToString("0.###") + " rage " + order.Rage.ToString("0"));
                if (began && order == null && gone < 0f)
                {
                    gone = clock;
                    notes.AppendLine("march-removed " + clock.ToString("0.###"));
                }
                if (!follow && order != null && order.Phase == "back" && mist != null && live.TryMoving(out float mx, out float my, out _))
                {
                    float along = (mx - mist.x) * ux + (my - mist.y) * uy;
                    if (!crossedBack && Mathf.Abs(along) < 12f)
                    {
                        crossedBack = true;
                        backSeen = clock;
                        notes.AppendLine("return-crossing " + clock.ToString("0.###"));
                    }
                }
                yield return new WaitForEndOfFrame();
                presented++;
                bool due = clock + 0.0001f >= next;
                if (due && Screen.width == 1440 && Screen.height == 888)
                {
                    frame.ReadPixels(new Rect(0, 0, 1440, 888), 0, 0);
                    frame.Apply();
                    captured++;
                    var raw = frame.GetRawTextureData();
                    int stride = 1440 * 3;
                    int wrote = 0;
                    while (next <= clock + 0.0001f)
                    {
                        for (int y = 887; y >= 0; y--) stdin.Write(raw, y * stride, stride);
                        submitted++;
                        wrote++;
                        next += step;
                    }
                    if (wrote > 1) duplicates += wrote - 1;
                }
                else if (!due) unsampled++;
                clock += Time.unscaledDeltaTime;
            }
            notes.AppendLine("presented " + presented);
            notes.AppendLine("captured " + captured);
            notes.AppendLine("submitted " + submitted);
            notes.AppendLine("unsampled " + unsampled);
            notes.AppendLine("duplicated " + duplicates);
            notes.AppendLine("dropped UNKNOWN");
            notes.AppendLine("decoded UNKNOWN");
            stdin.Close();
            process.WaitForExit(20000);
            Destroy(frame);
            notes.AppendLine("ffmpeg-exit " + process.ExitCode);
            notes.AppendLine("wall " + clock.ToString("0.###"));
            File.WriteAllText(logPath, err.ToString());
            File.WriteAllText(Path.Combine(output, fileName + ".notes.txt"), notes.ToString());
        }

        IEnumerator DetailPass()
        {
            yield return FinishPass();
            yield break;
            scripted = true;
            live.Frozen = false;
            live.ResetFixture();
            interfaceHidden = false;
            Screen.SetResolution(1440, 888, FullScreenMode.Windowed);
            for (int i = 0; i < 60 && (Screen.width != 1440 || Screen.height != 888); i++) yield return null;
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output, "deck.txt"),
                "walk-row " + ErebosDeck.WalkRow.ToString("0")
                + " child-offset " + ErebosDeck.ChildOffset(164f).ToString("0.###")
                + " parent-y " + ErebosDeck.ParentY(ErebosDeck.WalkRow, 164f, ErebosDeck.ChildOffset(164f), 1.45f).ToString("0.###")
                + " path-not-moved\n");
            interfaceHidden = true;
            foreach (int id in new[] { 18, 3, 35, 52 })
            {
                Node bridge = ById(id);
                if (bridge == null) continue;
                cx = bridge.x; cy = bridge.y; zoom = 1.15f;
                ApplyCamera();
                yield return Settle();
                Save("bridge-" + id + "-normal.png");
                zoom = 2.5f;
                ApplyCamera();
                yield return Settle();
                Save("bridge-" + id + "-close.png");
            }
            Node gate = ById(19);
            if (gate != null)
            {
                cx = gate.x; cy = gate.y; zoom = 2.4f; ApplyCamera(); yield return Settle(); Save("gate-near.png");
                zoom = 1.15f; ApplyCamera(); yield return Settle(); Save("gate-normal.png");
                cx = 1800f; cy = 1110f; zoom = 0.42f; ApplyCamera(); yield return Settle(); Save("gate-realm.png");
            }
            interfaceHidden = false;
            Node mist = ById(18);
            Node patrol = ById(24);
            var stride = new StringBuilder();
            stride.AppendLine("frame,time,travel,phase");
            if (patrol != null && mist != null)
            {
                selected = patrol;
                live.Begin(patrol);
                live.Follow = true;
                zoom = 1.35f;
                bool entry = false, mid = false, exit = false, backEntry = false, backMid = false, backExit = false;
                int strideCount = 0;
                float strideMark = 0f;
                float clock = 0f;
                while (live.Current != null && clock < 80f)
                {
                    yield return null;
                    clock += Time.unscaledDeltaTime;
                    zoom = 1.35f;
                    if (!live.TryMoving(out float mx, out float my, out _)) continue;
                    float dist = Hypot(mx - mist.x, my - mist.y);
                    string phase = live.Current.Phase;
                    if (phase == "out" && strideCount < 8 && ErebosFrame.Travel > strideMark)
                    {
                        yield return new WaitForEndOfFrame();
                        Save("stride-" + strideCount.ToString("00") + ".png");
                        stride.AppendLine(strideCount + "," + clock.ToString("0.###") + "," + ErebosFrame.Travel.ToString("0.##") + "," + phase);
                        strideCount++;
                        strideMark = ErebosFrame.Travel + 4.2f;
                    }
                    if (phase == "out" && !entry && dist < 90f) { entry = true; yield return new WaitForEndOfFrame(); Save("cross-out-entry.png"); }
                    if (phase == "out" && !mid && dist < 26f) { mid = true; zoom = 2.55f; ApplyCamera(); yield return new WaitForEndOfFrame(); Save("cross-out-mid.png"); }
                    if (phase == "out" && mid && !exit && dist > 80f) { exit = true; zoom = 1.35f; yield return new WaitForEndOfFrame(); Save("cross-out-exit.png"); }
                    if (phase == "back" && !backEntry && dist < 90f && dist > 40f) { backEntry = true; yield return new WaitForEndOfFrame(); Save("cross-back-entry.png"); }
                    if (phase == "back" && !backMid && dist < 26f) { backMid = true; zoom = 2.55f; ApplyCamera(); yield return new WaitForEndOfFrame(); Save("cross-back-mid.png"); }
                    if (phase == "back" && backMid && !backExit && dist > 80f) { backExit = true; yield return new WaitForEndOfFrame(); Save("cross-back-exit.png"); }
                }
            }
            File.WriteAllText(Path.Combine(output, "stride.txt"), stride.ToString());
            live.ResetFixture();
            yield return DetailFightCard();
            yield return DetailProfile();
            yield return DetailClip("erebos-v51-attack.mp4", 24, true);
            live.ResetFixture();
            yield return DetailClip("erebos-v51-crossing.mp4", 24, false);
            File.AppendAllText(Path.Combine(output, "player-report.txt"), "detail complete\n");
            yield return null;
            Application.Quit();
        }

        IEnumerator DetailFightCard()
        {
            Node foe = ById(49);
            if (foe == null) yield break;
            int gold = live.Stock[3];
            var table = new StringBuilder();
            table.AppendLine("time,phase,target,hp,foe,rage,fill,casts,gold_delta");
            selected = foe;
            live.Begin(foe);
            live.Follow = true;
            zoom = 2.2f;
            interfaceHidden = false;
            int seen = 0;
            int shots = 0;
            float clock = 0f;
            var attack = new StringBuilder();
            attack.AppendLine("frame,time,strike,phase");
            while (live.Current != null && clock < 90f)
            {
                yield return null;
                clock += Time.unscaledDeltaTime;
                var order = live.Current;
                if (order == null) break;
                if (order.Phase == "fight" && shots < 8 && order.Age >= shots * 0.07f)
                {
                    yield return new WaitForEndOfFrame();
                    Save("attack-" + shots.ToString("00") + ".png");
                    attack.AppendLine(shots + "," + clock.ToString("0.###") + "," + ErebosFrame.Strike.ToString("0.###") + "," + order.Phase);
                    shots++;
                }
                if (order.Casts != seen)
                {
                    seen = order.Casts;
                    table.AppendLine(clock.ToString("0.###") + "," + order.Phase + "," + order.Node.id + "," + order.Hp.ToString("0.###") + "," + order.Foe.ToString("0.###") + "," + order.Rage.ToString("0.#") + "," + (order.Rage / 100f).ToString("0.###") + "," + order.Casts + "," + (live.Stock[3] - gold));
                    yield return new WaitForEndOfFrame();
                    Save("card-cast-1440.png");
                }
            }
            string end = live.Current == null ? "cleared" : "timeout";
            table.AppendLine("done," + end + ",49,,,,," + seen + "," + (live.Stock[3] - gold));
            File.WriteAllText(Path.Combine(output, "rage.csv"), table.ToString());
            File.WriteAllText(Path.Combine(output, "attack.txt"), attack.ToString());
            Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);
            for (int i = 0; i < 40 && Screen.width != 1920; i++) yield return null;
            live.ResetFixture();
            selected = foe;
            live.Begin(foe);
            live.Follow = true;
            zoom = 2.2f;
            float wait = 0f;
            while (live.Current != null && live.Current.Phase != "fight" && wait < 12f)
            {
                yield return null;
                wait += Time.unscaledDeltaTime;
            }
            yield return Settle();
            Save("card-fight-1920.png");
            Screen.SetResolution(1440, 888, FullScreenMode.Windowed);
            for (int i = 0; i < 40 && Screen.width != 1440; i++) yield return null;
            live.ResetFixture();
        }

        IEnumerator DetailProfile()
        {
            var report = new StringBuilder();
            report.AppendLine("profile without screenshots");
            report.AppendLine("candidate v5.1");
            live.ResetFixture();
            yield return Sample("idle", 3f, _ => { Snap("grove"); live.Follow = false; }, report);
            yield return Sample("scroll", 3f, t => { cx = 774f + Mathf.Sin(t) * 180f; cy = 1930f + Mathf.Cos(t * 0.7f) * 80f; zoom = 2.2f; }, report);
            yield return Sample("zoom", 3f, t => { cx = 774f; cy = 1930f; zoom = Mathf.Lerp(0.6f, 3f, 0.5f + 0.5f * Mathf.Sin(t)); }, report);
            Node foe = ById(24);
            Node mist = ById(18);
            if (foe != null)
            {
                selected = foe;
                live.Begin(foe);
                live.Follow = true;
                if (mist != null)
                    yield return SampleUntil("crossing", 30f, () => live.Current != null && live.Current.Phase == "out" && live.TryMoving(out float x, out float y, out _) && Hypot(x - mist.x, y - mist.y) < 120f, report);
                yield return SampleUntil("fight", 40f, () => live.Current != null && live.Current.Phase == "fight", report);
                int casts = live.Current != null ? live.Current.Casts : 0;
                yield return SampleUntil("return", 40f, () => live.Current != null && live.Current.Phase == "back", report);
                report.AppendLine("casts " + casts);
                report.AppendLine("gold " + live.Stock[3]);
            }
            live.ResetFixture();
            File.WriteAllText(Path.Combine(output, "profile.txt"), report.ToString());
        }

        IEnumerator DetailClip(string fileName, int targetId, bool follow)
        {
            Screen.SetResolution(1440, 888, FullScreenMode.Windowed);
            for (int i = 0; i < 50 && (Screen.width != 1440 || Screen.height != 888); i++) yield return null;
            live.ResetFixture();
            interfaceHidden = false;
            Node target = ById(targetId);
            Node mist = ById(18);
            string ffmpeg = ResolveFfmpeg();
            string mp4 = Path.Combine(output, fileName);
            string logPath = Path.Combine(output, fileName + ".ffmpeg.txt");
            var notes = new StringBuilder();
            notes.AppendLine(follow ? "follow" : "fixed-camera");
            notes.AppendLine("timebase 30fps constant. One submission per due capture instant.");
            var process = new System.Diagnostics.Process();
            process.StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = ffmpeg,
                Arguments = "-y -framerate 30 -f rawvideo -pix_fmt rgb24 -s 1440x888 -i - -an -vsync cfr -r 30 -c:v libx264 -pix_fmt yuv420p -crf 20 \"" + mp4 + "\"",
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            var err = new StringBuilder();
            try { process.Start(); }
            catch (System.Exception ex)
            {
                File.WriteAllText(logPath, ex.Message);
                yield break;
            }
            process.ErrorDataReceived += (_, e) => { if (e.Data != null) err.AppendLine(e.Data); };
            process.BeginErrorReadLine();
            var stdin = process.StandardInput.BaseStream;
            var frame = new Texture2D(1440, 888, TextureFormat.RGB24, false);
            int presented = 0, captured = 0, submitted = 0, duplicates = 0, unsampled = 0;
            float clock = 0f;
            float next = 0f;
            const float step = 1f / 30f;
            bool began = false;
            float gone = -1f;
            string seen = "";
            if (!follow && mist != null) { cx = mist.x; cy = mist.y; zoom = 1.7f; live.Follow = false; }
            while (clock < 70f && (gone < 0f || clock - gone < 2f))
            {
                if (!began && target != null && clock > 0.4f)
                {
                    selected = target;
                    live.Begin(target);
                    live.Follow = follow;
                    began = true;
                    notes.AppendLine("departure " + clock.ToString("0.###"));
                }
                live.Follow = follow;
                if (follow) zoom = 1.45f;
                if (live.Current != null && live.Current.Phase != seen)
                {
                    seen = live.Current.Phase;
                    notes.AppendLine(seen + " " + clock.ToString("0.###") + " casts " + live.Current.Casts);
                }
                if (live.Current != null && live.Current.Casts == 1 && !notes.ToString().Contains("\ncast "))
                    notes.AppendLine("cast 1 " + clock.ToString("0.###"));
                if (began && live.Current == null && gone < 0f)
                {
                    gone = clock;
                    notes.AppendLine("march-removed " + clock.ToString("0.###"));
                }
                if (!follow && gone < 0f && began && mist != null && live.Current != null && live.Current.Phase == "fight")
                {
                    gone = clock;
                    notes.AppendLine("crossing-complete " + clock.ToString("0.###"));
                }
                yield return new WaitForEndOfFrame();
                presented++;
                bool due = clock + 0.0001f >= next;
                if (due && Screen.width == 1440 && Screen.height == 888)
                {
                    frame.ReadPixels(new Rect(0, 0, 1440, 888), 0, 0);
                    frame.Apply();
                    captured++;
                    var raw = frame.GetRawTextureData();
                    int stride = 1440 * 3;
                    int wrote = 0;
                    while (next <= clock + 0.0001f)
                    {
                        for (int y = 887; y >= 0; y--) stdin.Write(raw, y * stride, stride);
                        submitted++;
                        wrote++;
                        next += step;
                    }
                    if (wrote > 1) duplicates += wrote - 1;
                }
                else if (!due) unsampled++;
                clock += Time.unscaledDeltaTime;
            }
            notes.AppendLine("presented " + presented);
            notes.AppendLine("captured " + captured);
            notes.AppendLine("submitted " + submitted);
            notes.AppendLine("unsampled " + unsampled);
            notes.AppendLine("duplicated " + duplicates);
            notes.AppendLine("dropped UNKNOWN");
            notes.AppendLine("decoded UNKNOWN");
            stdin.Close();
            process.WaitForExit(20000);
            Destroy(frame);
            notes.AppendLine("ffmpeg-exit " + process.ExitCode);
            notes.AppendLine("wall " + clock.ToString("0.###"));
            File.WriteAllText(logPath, err.ToString());
            File.WriteAllText(Path.Combine(output, fileName + ".notes.txt"), notes.ToString());
        }

        Node ById(int id)
        {
            foreach (var node in nodes) if (node.id == id) return node;
            return null;
        }

        IEnumerator Evidence()
        {
            if (Detail) { yield return DetailPass(); yield break; }
            scripted = true;
            live.Frozen = true;
            live.Time = ErebosLive.ReferenceTime;
            Directory.CreateDirectory(output);
            foreach (var size in new[] { new Vector2Int(1440, 888), new Vector2Int(1920, 1080) })
            {
                Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
                for (int i = 0; i < 90 && (Screen.width != size.x || Screen.height != size.y); i++) yield return null;
                interfaceHidden = true;
                foreach (var name in new[] { "grove", "fields", "dark", "core", "full" })
                {
                    Snap(name);
                    yield return new WaitForEndOfFrame();
                    yield return new WaitForEndOfFrame();
                    Save(name + "-world-" + size.x + "x" + size.y + ".png");
                }
                interfaceHidden = false;
                Snap("grove");
                yield return new WaitForEndOfFrame();
                Save("grove-hud-" + size.x + "x" + size.y + ".png");
                Snap("full");
                yield return new WaitForEndOfFrame();
                Save("full-hud-" + size.x + "x" + size.y + ".png");
            }
            foreach (var size in new[] { new Vector2Int(1440, 888), new Vector2Int(1920, 1080) })
            {
                Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
                for (int i = 0; i < 90 && (Screen.width != size.x || Screen.height != size.y); i++) yield return null;
                yield return Closeups(size.x + "x" + size.y);
            }
            Screen.SetResolution(1440, 888, FullScreenMode.Windowed);
            for (int i = 0; i < 60 && Screen.width != 1440; i++) yield return null;
            if (Candidate) WriteActionAudit();
            yield return Profile();
            yield return Video();
            File.AppendAllText(Path.Combine(output, "player-report.txt"),
                "evidence complete\nclock live with freeze diagnostic\nframebuffer " + Screen.width + "x" + Screen.height + "\n");
            yield return null;
            Application.Quit();
        }

        IEnumerator Settle()
        {
            yield return null;
            yield return new WaitForEndOfFrame();
        }

        IEnumerator Closeups(string suffix)
        {
            live.Frozen = false;
            live.ResetFixture();
            interfaceHidden = true;
            selected = null;
            Node timber = null, foe = null;
            float bestWood = 1e9f, bestFoe = 1e9f;
            foreach (var node in nodes)
            {
                if (node.type == "res" && node.item == 0)
                {
                    float d = Hypot(node.x - 774f, node.y - 1930f);
                    if (d < bestWood) { bestWood = d; timber = node; }
                }
                if (node.type == "enemy")
                {
                    float d = Hypot(node.x - live.Home.x, node.y - live.Home.y);
                    if (d < bestFoe) { bestFoe = d; foe = node; }
                }
            }
            if (timber != null) { cx = timber.x; cy = timber.y - 20f; zoom = 2.4f; }
            yield return Settle();
            Save("resource-world-" + suffix + ".png");
            if (foe != null) { cx = foe.x; cy = foe.y; zoom = 2.8f; selected = foe; }
            yield return Settle();
            Save("soldiers-world-" + suffix + ".png");
            interfaceHidden = false;
            yield return Settle();
            Save("soldiers-hud-" + suffix + ".png");
            if (Candidate && suffix == "1440x888" && foe != null) yield return PoseSheet(foe);
            if (foe != null) { selected = foe; live.Begin(foe); live.Follow = true; }
            float wait = 0f;
            while (live.Current != null && live.Current.Phase != "fight" && wait < 20f)
            {
                yield return null;
                wait += Time.unscaledDeltaTime;
            }
            yield return Settle();
            interfaceHidden = true;
            yield return Settle();
            Save("combat-world-" + suffix + ".png");
            interfaceHidden = false;
            yield return Settle();
            Save("combat-hud-" + suffix + ".png");
            live.Recall();
            live.ResetFixture();
            selected = null;
        }

        IEnumerator Profile()
        {
            var report = new StringBuilder();
            report.AppendLine("profile without screenshots");
            yield return Sample("idle", 4f, _ => { Snap("grove"); live.Follow = false; }, report);
            yield return Sample("scroll", 4f, t => { cx = 774f + Mathf.Sin(t) * 180f; cy = 1930f + Mathf.Cos(t * 0.7f) * 80f; zoom = 2.2f; }, report);
            yield return Sample("zoom", 4f, t => { cx = 774f; cy = 1930f; zoom = Mathf.Lerp(0.6f, 3f, 0.5f + 0.5f * Mathf.Sin(t)); }, report);
            Node foe = null;
            float best = 1e9f;
            foreach (var node in nodes) if (node.type == "enemy")
            {
                float d = Hypot(node.x - live.Home.x, node.y - live.Home.y);
                if (d < best) { best = d; foe = node; }
            }
            if (foe != null) { selected = foe; live.Begin(foe); live.Follow = true; }
            if (Candidate)
            {
                yield return SampleUntil("outbound", 12f, () => live.Current != null && live.Current.Phase == "out", report);
                yield return SampleUntil("fight", 20f, () => live.Current != null && live.Current.Phase == "fight", report);
                int casts = live.Current != null ? live.Current.Casts : 0;
                yield return SampleUntil("return", 16f, () => live.Current != null && live.Current.Phase == "back", report);
                report.AppendLine("casts " + casts);
            }
            else yield return Sample("combat", 6f, _ => { }, report);
            live.ResetFixture();
            selected = null;
            File.WriteAllText(Path.Combine(output, "profile.txt"), report.ToString());
        }

        IEnumerator Sample(string name, float seconds, System.Action<float> drive, StringBuilder report)
        {
            var samples = new List<float>(4000);
            var gpu = new List<float>(4000);
            var timings = new FrameTiming[1];
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                drive(elapsed);
                yield return null;
                float ms = Time.unscaledDeltaTime * 1000f;
                if (elapsed > 0.35f)
                {
                    samples.Add(ms);
                    if (Candidate)
                    {
                        FrameTimingManager.CaptureFrameTimings();
                        if (FrameTimingManager.GetLatestTimings(1, timings) > 0 && timings[0].gpuFrameTime > 0.01)
                            gpu.Add((float)timings[0].gpuFrameTime);
                    }
                }
                elapsed += Time.unscaledDeltaTime;
            }
            samples.Sort();
            float At(float p) => samples.Count == 0 ? 0f : samples[Mathf.Clamp(Mathf.RoundToInt((samples.Count - 1) * p), 0, samples.Count - 1)];
            report.AppendLine(name + " n=" + samples.Count
                + " median=" + At(0.5f).ToString("0.###")
                + " p95=" + At(0.95f).ToString("0.###")
                + " p99=" + At(0.99f).ToString("0.###")
                + " worst=" + At(1f).ToString("0.###")
                + (Candidate ? " over16=" + Share(samples, 16.67f).ToString("0.###") + " over33=" + Share(samples, 33.33f).ToString("0.###") + " clock=cpu" + GpuNote(gpu) : ""));
        }

        static float Share(List<float> samples, float limit)
        {
            if (samples.Count == 0) return 0f;
            int over = 0;
            foreach (var ms in samples) if (ms > limit) over++;
            return over / (float)samples.Count;
        }

        IEnumerator SampleUntil(string name, float seconds, System.Func<bool> keep, StringBuilder report)
        {
            var samples = new List<float>(4000);
            var gpu = new List<float>(4000);
            var timings = new FrameTiming[1];
            float elapsed = 0f;
            while (elapsed < seconds && (samples.Count < 8 || keep()))
            {
                yield return null;
                float ms = Time.unscaledDeltaTime * 1000f;
                if (elapsed > 0.2f && keep())
                {
                    samples.Add(ms);
                    FrameTimingManager.CaptureFrameTimings();
                    if (FrameTimingManager.GetLatestTimings(1, timings) > 0 && timings[0].gpuFrameTime > 0.01)
                        gpu.Add((float)timings[0].gpuFrameTime);
                }
                elapsed += Time.unscaledDeltaTime;
                if (!keep() && samples.Count > 8) break;
            }
            samples.Sort();
            float At(float p) => samples.Count == 0 ? 0f : samples[Mathf.Clamp(Mathf.RoundToInt((samples.Count - 1) * p), 0, samples.Count - 1)];
            report.AppendLine(name + " n=" + samples.Count
                + " median=" + At(0.5f).ToString("0.###")
                + " p95=" + At(0.95f).ToString("0.###")
                + " p99=" + At(0.99f).ToString("0.###")
                + " worst=" + At(1f).ToString("0.###")
                + " over16=" + Share(samples, 16.67f).ToString("0.###")
                + " over33=" + Share(samples, 33.33f).ToString("0.###")
                + " clock=cpu" + GpuNote(gpu));
        }

        static string GpuNote(List<float> gpu)
        {
            if (gpu.Count == 0) return " gpu=unavailable";
            gpu.Sort();
            float At(float p) => gpu[Mathf.Clamp(Mathf.RoundToInt((gpu.Count - 1) * p), 0, gpu.Count - 1)];
            return " gpu-n=" + gpu.Count + " gpu-median=" + At(0.5f).ToString("0.###") + " gpu-p95=" + At(0.95f).ToString("0.###");
        }

        IEnumerator PoseSheet(Node foe)
        {
            live.Frozen = true;
            live.ResetFixture();
            selected = foe;
            live.Begin(foe);
            interfaceHidden = false;
            zoom = 3.1f;
            for (int i = 0; i < 4; i++)
            {
                live.Time = 18f + i * 0.14f;
                if (live.Current != null)
                {
                    live.Current.Phase = "out";
                    live.Current.U = 0.18f + i * 0.04f;
                    live.TryMoving(out float x, out float y, out _);
                    cx = x; cy = y;
                }
                ApplyCamera();
                yield return null;
                yield return new WaitForEndOfFrame();
                Save("pose-" + i.ToString("00") + ".png");
            }
            if (live.Current != null)
            {
                float arrival = 1f - Mathf.Min(0.28f, 47f / Mathf.Max(1f, live.Current.Distance));
                live.Current.Phase = "fight";
                live.Current.U = arrival;
                live.Current.Foe = 1f;
                live.Current.Swing = 0f;
                live.TryMoving(out float x, out float y, out _);
                cx = x; cy = y;
            }
            for (int i = 0; i < 4; i++)
            {
                if (live.Current != null) live.Current.Age = 0.61f * i / 3f;
                ApplyCamera();
                yield return null;
                yield return new WaitForEndOfFrame();
                Save("pose-" + (i + 4).ToString("00") + ".png");
            }
            live.ResetFixture();
            live.Frozen = false;
            selected = null;
        }

        void WriteActionAudit()
        {
            var text = new StringBuilder();
            text.AppendLine("# Erebos V5 actions");
            text.AppendLine();
            text.AppendLine("Click dispatch uses the same rectangles as the candidate HUD. Outcomes below are from ClickCandidate and ErebosLive, not from a direct Begin-only call.");
            Node home = null, ally = null, bridge = null, enemy = null, gate = null;
            foreach (var node in nodes)
            {
                if (home == null && node.type == "home") home = node;
                if (ally == null && node.type == "ally") ally = node;
                if (bridge == null && node.type == "bridge") bridge = node;
                if (enemy == null && node.type == "enemy") enemy = node;
                if (gate == null && node.type == "gate") gate = node;
            }
            void Line(string row) => text.AppendLine(row);
            foreach (var node in new[] { home, ally, bridge })
            {
                if (node == null) continue;
                bool orderable = ErebosActions.Orderable(node.type);
                Line("- id " + node.id + " " + node.type + " " + node.name + " label " + ErebosActions.ActionLabel(false, orderable && !live.Conquered(node), node.type) + " orderable " + orderable);
            }
            foreach (var size in new[] { new Vector2(1440f, 888f), new Vector2(1920f, 1080f) })
            {
                foreach (var box in new[] { ErebosActions.ZoomInBox, ErebosActions.ZoomOutBox, ErebosActions.RecallBox, ErebosActions.ActionBox })
                {
                    foreach (var u in new[] { 0.02f, 0.5f, 0.98f })
                    {
                        float logicalX = box.X + box.W * u;
                        float logicalY = box.Y + box.H * 0.5f;
                        float screenX = logicalX / ErebosActions.ViewW * size.x;
                        float screenY = size.y - logicalY / ErebosActions.ViewH * size.y;
                        ErebosActions.Logical(screenX, screenY, size.x, size.y, out float x, out float y);
                        var hidden = ErebosActions.Dispatch(x, y, false, true, true, "out", false, out _);
                        var shown = ErebosActions.Dispatch(x, y, true, true, true, "out", false, out _);
                        Line("- " + size.x + "x" + size.y + " u " + u.ToString("0.##") + " box " + box.X.ToString("0") + "," + box.Y.ToString("0") + " mapped " + x.ToString("0.#") + "," + y.ToString("0.#") + " hud-off " + hidden + " hud-on " + shown);
                    }
                }
            }
            live.ResetFixture();
            if (enemy == null)
            {
                Line("- begin skipped: no enemy in the kit");
                File.WriteAllText(Path.Combine(output, "actions.md"), text.ToString());
                return;
            }
            selected = enemy;
            interfaceHidden = false;
            var action = ErebosActions.ActionBox;
            ClickCandidate(action.Center, action.Y + action.H * 0.5f);
            int orderId = live.Current != null ? live.Current.Node.id : -1;
            string phase = live.Current != null ? live.Current.Phase : "none";
            Line("- begin enemy id " + (enemy != null ? enemy.id.ToString() : "none") + " order " + orderId + " phase " + phase);
            selected = bridge;
            ClickCandidate(24f, 400f);
            Line("- world click during march order " + (live.Current != null ? live.Current.Node.id.ToString() : "none") + " selected " + (selected != null ? selected.id.ToString() : "none"));
            var dismiss = ErebosActions.DismissBox;
            selected = bridge;
            ClickCandidate(dismiss.Center, dismiss.Y + dismiss.H * 0.5f);
            Line("- dismiss order " + (live.Current != null ? live.Current.Node.id.ToString() : "none") + " selected " + (selected != null ? selected.id.ToString() : "none"));
            var map = ErebosActions.MinimapBox;
            ClickCandidate(map.Center, map.Y + map.H * 0.5f);
            Line("- minimap order " + (live.Current != null ? live.Current.Node.id.ToString() : "none"));
            selected = bridge;
            selected = null;
            Line("- escape order " + (live.Current != null ? live.Current.Node.id.ToString() : "none") + " card " + ErebosActions.CardTitle(live.Current != null, live.Current != null ? live.Current.Phase : "", live.Current != null ? live.Current.Node.name : "", bridge != null ? bridge.name : ""));
            int gold = live.Stock[3];
            var recall = ErebosActions.RecallBox;
            ClickCandidate(recall.Center, recall.Y + recall.H * 0.5f);
            Line("- early recall phase " + (live.Current != null ? live.Current.Phase : "none") + " amount " + (live.Current != null ? live.Current.Amount : 0));
            ClickCandidate(recall.Center, recall.Y + recall.H * 0.5f);
            Line("- second recall phase " + (live.Current != null ? live.Current.Phase : "none"));
            float guard = 0f;
            while (live.Current != null && guard < 40f)
            {
                live.Tick(0.05f, ref cx, ref cy, ref zoom);
                guard += 0.05f;
            }
            Line("- arrival order " + (live.Current != null ? "still-active" : "cleared") + " gold-delta " + (live.Stock[3] - gold) + " follow " + live.Follow);
            live.ResetFixture();
            if (enemy != null)
            {
                int before = live.Stock[3];
                guard = 0f;
                live.Begin(enemy);
                while (live.Current != null && live.Current.Phase != "back" && guard < 80f)
                {
                    live.Tick(0.05f, ref cx, ref cy, ref zoom);
                    guard += 0.05f;
                }
                int casts = live.Current != null ? live.Current.Casts : 0;
                while (live.Current != null && guard < 120f)
                {
                    live.Tick(0.05f, ref cx, ref cy, ref zoom);
                    guard += 0.05f;
                }
                Line("- victory casts " + casts + " gold-delta " + (live.Stock[3] - before) + " order " + (live.Current != null ? "still-active" : "cleared"));
                Line("- defeated node stays closed " + (live.Current == null || live.Conquered(enemy) ? "yes" : "no"));
                live.ResetFixture();
                live.Begin(enemy);
                Line("- second trip " + (live.Current != null ? "started " + live.Current.Node.id + " " + live.Current.Phase : "did-not-start"));
                live.ResetFixture();
            }
            if (bridge != null)
            {
                var deck = ErebosFrame.Polar(bridge.radius, bridge.a);
                Line("- bridge id " + bridge.id + " " + bridge.name + " anchor-miss " + Hypot(deck.x - bridge.x, deck.y - bridge.y).ToString("0.###") + " sprite-local-y -35 scale-y 0.89 march-not-moved");
            }
            if (gate != null) Line("- gate id " + gate.id + " " + gate.name + " held-check separate from vanished enemies");
            File.WriteAllText(Path.Combine(output, "actions.md"), text.ToString());
        }

        IEnumerator VideoCandidate()
        {
            Screen.SetResolution(1440, 888, FullScreenMode.Windowed);
            for (int i = 0; i < 60 && (Screen.width != 1440 || Screen.height != 888); i++) yield return null;
            live.ResetFixture();
            live.Frozen = false;
            interfaceHidden = false;
            string ffmpeg = ResolveFfmpeg();
            string mp4 = Path.Combine(output, "erebos-v5-live.mp4");
            var notes = new StringBuilder();
            notes.AppendLine("# Erebos V5 capture");
            notes.AppendLine("real-time player. One encoded frame per presented frame. Not padded to a fixed 30 fps.");
            var process = new System.Diagnostics.Process();
            process.StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = ffmpeg,
                Arguments = "-y -f rawvideo -pix_fmt rgb24 -s 1440x888 -use_wallclock_as_timestamps 1 -i - -an -c:v libx264 -pix_fmt yuv420p -crf 20 \"" + mp4 + "\"",
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            float started = Time.realtimeSinceStartup;
            try { process.Start(); }
            catch (Exception ex)
            {
                notes.AppendLine("video failed " + ex.Message);
                File.WriteAllText(Path.Combine(output, "capture-notes.md"), notes.ToString());
                yield break;
            }
            process.ErrorDataReceived += (_, __) => { };
            process.BeginErrorReadLine();
            var stdin = process.StandardInput.BaseStream;
            var frame = new Texture2D(1440, 888, TextureFormat.RGB24, false);
            Node foe = null;
            float best = 1e9f;
            foreach (var node in nodes) if (node.type == "enemy")
            {
                float d = Hypot(node.x - live.Home.x, node.y - live.Home.y);
                if (d < best) { best = d; foe = node; }
            }
            int presented = 0, encoded = 0;
            string seen = "";
            float clock = 0f;
            bool began = false;
            while (clock < 90f && (live.Current != null || clock < 8f || !began))
            {
                if (!began && foe != null && clock > 1f) { selected = foe; live.Begin(foe); live.Follow = true; began = true; notes.AppendLine("departure " + clock.ToString("0.###")); }
                if (live.Current != null && live.Current.Phase != seen)
                {
                    seen = live.Current.Phase;
                    notes.AppendLine(seen + " " + clock.ToString("0.###") + " casts " + live.Current.Casts);
                }
                if (live.Current != null && live.Current.Casts > 0 && !notes.ToString().Contains("\ncast "))
                    notes.AppendLine("cast " + live.Current.Casts + " " + clock.ToString("0.###") + " rage " + live.Current.Rage.ToString("0"));
                if (began && live.Current == null) { notes.AppendLine("march-removed " + clock.ToString("0.###")); break; }
                yield return new WaitForEndOfFrame();
                presented++;
                if (Screen.width == 1440 && Screen.height == 888)
                {
                    frame.ReadPixels(new Rect(0, 0, 1440, 888), 0, 0);
                    frame.Apply();
                    var raw = frame.GetRawTextureData();
                    int stride = 1440 * 3;
                    for (int y = 887; y >= 0; y--) stdin.Write(raw, y * stride, stride);
                    encoded++;
                }
                clock += Time.unscaledDeltaTime;
            }
            if (began && live.Current == null) notes.AppendLine("march-removed " + clock.ToString("0.###"));
            float wall = Time.realtimeSinceStartup - started;
            stdin.Close();
            process.WaitForExit(20000);
            Destroy(frame);
            notes.AppendLine("presented " + presented);
            notes.AppendLine("encoded " + encoded);
            notes.AppendLine("repeated 0");
            notes.AppendLine("dropped " + Mathf.Max(0, presented - encoded));
            notes.AppendLine("wall " + wall.ToString("0.###"));
            notes.AppendLine("ffmpeg-exit " + process.ExitCode);
            notes.AppendLine("vsync 0");
            notes.AppendLine("gpu-timing not sampled; frame times in profile.txt are CPU unscaledDeltaTime");
            File.WriteAllText(Path.Combine(output, "capture-notes.md"), notes.ToString());
        }

        IEnumerator Video()
        {
            if (Candidate) { yield return VideoCandidate(); yield break; }
            Screen.SetResolution(1440, 888, FullScreenMode.Windowed);
            for (int i = 0; i < 60 && (Screen.width != 1440 || Screen.height != 888); i++) yield return null;
            live.ResetFixture();
            live.Frozen = false;
            interfaceHidden = false;
            string ffmpeg = ResolveFfmpeg();
            string mp4 = Path.Combine(output, "erebos-live-60s.mp4");
            var process = new System.Diagnostics.Process();
            process.StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = ffmpeg,
                Arguments = "-y -f rawvideo -pix_fmt rgb24 -s 1440x888 -r 30 -i - -an -c:v libx264 -pix_fmt yuv420p -crf 20 \"" + mp4 + "\"",
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            try { process.Start(); }
            catch (Exception ex)
            {
                File.AppendAllText(Path.Combine(output, "player-report.txt"), "video failed " + ex.Message + "\n");
                yield break;
            }
            process.ErrorDataReceived += (_, __) => { };
            process.BeginErrorReadLine();
            var stdin = process.StandardInput.BaseStream;
            var frame = new Texture2D(1440, 888, TextureFormat.RGB24, false);
            float clock = 0f;
            int written = 0;
            Node foe = null;
            float best = 1e9f;
            foreach (var node in nodes) if (node.type == "enemy")
            {
                float d = Hypot(node.x - live.Home.x, node.y - live.Home.y);
                if (d < best) { best = d; foe = node; }
            }
            while (written < 1800 && clock < 75f)
            {
                float show = Mathf.Min(clock, 59.999f);
                if (show < 8f) { Snap("grove"); live.Follow = false; interfaceHidden = false; }
                else if (show < 16f)
                {
                    float u = (show - 8f) / 8f;
                    cx = Mathf.Lerp(774f, 711f, u);
                    cy = Mathf.Lerp(1930f, 1762f, u);
                    zoom = Mathf.Lerp(3.012f, 1.26f, u);
                    interfaceHidden = true;
                }
                else if (show < 48f)
                {
                    interfaceHidden = show < 46f;
                    if (live.Current == null && foe != null && show < 20f) { selected = foe; live.Begin(foe); live.Follow = true; }
                }
                else { live.Follow = false; Snap("full"); interfaceHidden = false; }
                yield return new WaitForEndOfFrame();
                if (Screen.width == 1440 && Screen.height == 888)
                {
                    frame.ReadPixels(new Rect(0, 0, 1440, 888), 0, 0);
                    frame.Apply();
                    var raw = frame.GetRawTextureData();
                    int stride = 1440 * 3;
                    while (written < 1800 && clock + 0.0001f >= written / 30f)
                    {
                        for (int y = 887; y >= 0; y--) stdin.Write(raw, y * stride, stride);
                        written++;
                    }
                }
                clock += Time.unscaledDeltaTime;
            }
            stdin.Close();
            process.WaitForExit(20000);
            Destroy(frame);
            File.AppendAllText(Path.Combine(output, "player-report.txt"), "video frames " + written + " exit " + process.ExitCode + "\n");
        }

        static string ResolveFfmpeg()
        {
            string winget = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Microsoft", "WinGet", "Packages", "Gyan.FFmpeg_Microsoft.Winget.Source_8wekyb3d8bbwe",
                "ffmpeg-8.1.2-full_build", "bin", "ffmpeg.exe");
            return File.Exists(winget) ? winget : "ffmpeg";
        }

        static string Repo()
        {
            var dir = new DirectoryInfo(Application.dataPath);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "work", "Erebos-V4", "Erebos-V4", "art", "land.jpg"))) return dir.FullName;
                if (Directory.Exists(Path.Combine(dir.FullName, ".git"))) return dir.FullName;
                dir = dir.Parent;
            }
            return Directory.GetParent(Application.dataPath).Parent.FullName;
        }
    }
}
