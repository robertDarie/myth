using System.Collections.Generic;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Rebuilds the moving Erebos layers into reused meshes. Trees and buildings stay as the original sprites.
    /// </summary>
    public sealed class ErebosMotion
    {
        readonly ErebosFrame.Sheet scratch = new ErebosFrame.Sheet();
        readonly List<SpriteRenderer> glows = new List<SpriteRenderer>(400);
        readonly List<MeshRenderer> meshes = new List<MeshRenderer>(32);
        int glowCursor, meshCursor;
        Transform root;
        Material ink;
        Sprite glowSprite;
        MeshRenderer river, sparks, walkers, embers, birds, route, units, particles;

        public void Install(Transform parent, Material material, Sprite glow)
        {
            root = parent;
            ink = material;
            glowSprite = glow;
            river = Slot("river glints", 2);
            sparks = Slot("polar sparks", 4);
            route = Slot("route", 3500);
            walkers = Slot("walking patrols", 20000);
            embers = Slot("embers", 21100);
            birds = Slot("birds", 23000);
            units = Slot("soldiers", 24000);
            particles = Slot("particles", 25000);
        }

        public void Present(ErebosLive live, List<ErebosReview.Node> nodes, ErebosReview.Node selected, float cx, float cy, float zoom)
        {
            var view = Camera.main;
            ErebosFrame.Zoom = view != null && view.orthographicSize > 1f ? 444f / view.orthographicSize : 1f;
            ErebosFrame.Time = live.Time;
            ErebosFrame.Candidate = live.Candidate;
            ErebosFrame.Detail = ErebosReview.Detail;
            bool fightingNow = live.Current != null && live.Current.Phase == "fight";
            ErebosFrame.Strike = fightingNow ? Mathf.Clamp01((live.Current.Age - live.Current.Swing) / 0.61f) : 0f;
            ErebosFrame.Casting = fightingNow && live.Current.Casts > 0 && live.Time - live.Current.Fire >= 0f && live.Time - live.Current.Fire < 0.76f;
            ErebosFrame.CastAge = ErebosFrame.Casting ? live.Time - live.Current.Fire : -1f;
            ErebosFrame.Travel = 0f;
            if (live.Current != null && live.Current.Distance > 1f)
            {
                float arrival = 1f - Mathf.Min(0.28f, (live.Current.Node.type == "enemy" ? 47f : 50f) / live.Current.Distance);
                float walked = live.Current.Phase == "back" ? (2f * arrival - live.Current.U) : live.Current.U;
                ErebosFrame.Travel = walked * live.Current.Distance;
            }
            glowCursor = 0;
            meshCursor = 0;
            float halfW = 720f / zoom + 220f;
            float halfH = 444f / zoom + 260f;
            bool see(float x, float y) => Mathf.Abs(x - cx) < halfW && Mathf.Abs(y - cy) < halfH;

            if (live.Candidate) Paint(river, () => { ErebosFrame.RiverGlints(scratch); ErebosFigures.Ground(scratch, nodes); });
            else Paint(river, () => ErebosFrame.RiverGlints(scratch));
            Paint(sparks, () => ErebosFrame.PolarFires(scratch, GlowAt(3)));
            foreach (var node in nodes)
            {
                if (node.plate != null)
                {
                    bool faded = node.type == "res" && node.until > live.Time;
                    var color = node.plate.color;
                    color.a = faded ? 0.55f : 1f;
                    node.plate.color = color;
                }
                if (!see(node.x, node.y) && node.type != "home") continue;
                int order = 8000 + node.drawOrder * 6;
                bool fighting = live.Current != null && live.Current.Node == node && live.Current.Phase == "fight";
                if (node.type != "enemy")
                {
                    PaintOrder(order, sheet => ErebosFrame.NodeEffects(sheet, node, node.spriteHeight, GlowAt(order), 0));
                    PaintOrder(order + 2, sheet => ErebosFrame.NodeEffects(sheet, node, node.spriteHeight, GlowAt(order + 2), 1));
                }
                if ((node.type == "enemy" && !live.Conquered(node)) || fighting)
                {
                    if (fighting)
                    {
                        float amount = Mathf.Max(0.05f, live.Current.Foe);
                        PaintOrder(order + 3, sheet => ErebosFrame.Formation(sheet, node.x, node.y, Heading(live) + Mathf.PI, 1, "attack", amount, 1f));
                    }
                    else PaintOrder(order + 3, sheet => ErebosFrame.EnemySquad(sheet, node.x, node.y, node.id));
                }
            }
            Paint(walkers, () => ErebosFrame.WalkingPatrols(scratch));
            if (live.Current != null && live.TryMoving(out float ux, out float uy, out float udir))
            {
                string state = live.Current.Phase == "fight" ? "attack" : live.Current.Phase == "gather" ? "idle" : "walk";
                float health = Mathf.Max(0.05f, live.Current.Hp);
                Paint(units, () => ErebosFrame.Formation(scratch, ux, uy, udir, 0, state, health, 1f));
                bool hideCombatDash = live.Candidate && live.Current.Phase == "fight";
                if (hideCombatDash) Hide(route);
                else Paint(route, () => Dash(scratch, live.Current.Path, new Color(0.44f, 0.92f, 1f, 0.95f), 2f / zoom, 6f / zoom, 6f / zoom, (live.Current.Phase == "back" ? 1f : -1f) * live.Time * 23f / zoom));
            }
            else
            {
                Hide(units);
                if (selected != null && !live.Conquered(selected) && CanMarch(selected))
                    Paint(route, () => Dash(scratch, live.RoadTo(selected), ErebosFrame.Hex("#ffdc87"), 2f / zoom, 7f / zoom, 6f / zoom, -live.Time * 15f / zoom));
                else Hide(route);
            }
            Paint(embers, () => ErebosFrame.Embers(scratch, GlowAt(21000)));
            for (int j = 0; j < 73; j++)
            {
                float x = Mathf.Repeat(j * 741f + live.Time * 7f, 3800f) - 100f;
                float y = (j * 1151f) % 2220f;
                var glow = TakeGlow();
                glow.sortingOrder = 22000;
                glow.transform.position = new Vector3(x, -y, 0f);
                glow.transform.localScale = new Vector3(350f, 350f * 0.27f, 1f);
                glow.color = new Color(0.667f, 0.757f, 0.8f, 0.11f);
            }
            Paint(birds, () => ErebosFrame.Birds(scratch));
            Paint(particles, () =>
            {
                bool crest = ErebosReview.Detail && ErebosFrame.Casting && live.Current != null;
                if (crest)
                {
                    float age = Mathf.Clamp01(ErebosFrame.CastAge / 0.76f);
                    float alpha = 1f - age;
                    var node = live.Current.Node;
                    scratch.Ring(node.x, node.y - 6f, 18f + age * 22f, 4.4f, new Color(1f, 0.84f, 0.38f, 0.9f * alpha), 1.6f);
                    scratch.Disk(node.x, node.y - 8f, 7f, 3.2f, new Color(1f, 0.9f, 0.55f, 0.4f * alpha));
                }
                for (int i = live.Particles.Count - 1; i >= 0; i--)
                {
                    var p = live.Particles[i];
                    float age = live.Time - p.born;
                    if (age > 0.66f) { live.Particles.RemoveAt(i); continue; }
                    if (crest) continue;
                    scratch.Disk(p.x + p.vx * age, p.y + p.vy * age + 88f * age * age, 1.55f, 1.55f, p.color);
                }
            });
            for (int i = glowCursor; i < glows.Count; i++) glows[i].enabled = false;
            for (int i = meshCursor; i < meshes.Count; i++) meshes[i].enabled = false;
        }

        static bool CanMarch(ErebosReview.Node node)
        {
            switch (node.type)
            {
                case "res": case "enemy": case "altar": case "shrine": case "gate": case "fort": case "camp": case "keep":
                    return true;
                default: return false;
            }
        }

        static float Heading(ErebosLive live)
        {
            live.TryMoving(out _, out _, out float dir);
            return dir;
        }

        System.Action<float, float, float, Color, float> GlowAt(int order)
        {
            return (x, y, radius, color, alpha) =>
            {
                var glow = TakeGlow();
                glow.sortingOrder = order;
                glow.transform.position = new Vector3(x, -y, 0f);
                glow.transform.localScale = Vector3.one * (radius * 2f);
                glow.color = new Color(color.r, color.g, color.b, alpha);
            };
        }

        void Paint(MeshRenderer renderer, System.Action fill)
        {
            scratch.Clear();
            fill();
            if (scratch.Vertices == 0) { renderer.enabled = false; return; }
            renderer.enabled = true;
            scratch.Apply(renderer.GetComponent<MeshFilter>().sharedMesh);
        }

        void PaintOrder(int order, System.Action<ErebosFrame.Sheet> fill)
        {
            scratch.Clear();
            fill(scratch);
            if (scratch.Vertices == 0) return;
            var renderer = TakeMesh();
            renderer.sortingOrder = order;
            renderer.enabled = true;
            scratch.Apply(renderer.GetComponent<MeshFilter>().sharedMesh);
        }

        static void Hide(MeshRenderer renderer) { if (renderer != null) renderer.enabled = false; }

        static void Dash(ErebosFrame.Sheet sheet, List<Vector2> path, Color color, float width, float dash, float gap, float offset)
        {
            if (path == null || path.Count < 2) return;
            float period = Mathf.Max(0.5f, dash + gap);
            float cursor = -offset;
            for (int i = 1; i < path.Count; i++)
            {
                Vector2 a = path[i - 1], b = path[i];
                float length = Vector2.Distance(a, b);
                if (length < 0.01f) continue;
                Vector2 step = (b - a) / length;
                float t = 0f;
                int guard = 0;
                while (t < length && guard++ < 8000)
                {
                    float phase = Mathf.Repeat(cursor, period);
                    if (phase >= period - 0.001f) phase = 0f;
                    float room = length - t;
                    float advance = phase < dash ? Mathf.Min(dash - phase, room) : Mathf.Min(period - phase, room);
                    if (advance < 0.05f) advance = Mathf.Min(0.05f, room);
                    if (advance <= 0f) break;
                    if (phase < dash)
                    {
                        Vector2 p = a + step * t;
                        Vector2 q = a + step * (t + Mathf.Min(advance, dash - phase));
                        sheet.Line(p.x, p.y, q.x, q.y, color, width);
                    }
                    t += advance;
                    cursor += advance;
                }
            }
        }

        SpriteRenderer TakeGlow()
        {
            SpriteRenderer glow;
            if (glowCursor < glows.Count) glow = glows[glowCursor];
            else
            {
                var go = new GameObject("glow");
                go.transform.SetParent(root, false);
                glow = go.AddComponent<SpriteRenderer>();
                glow.sprite = glowSprite;
                glow.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                glow.receiveShadows = false;
                glows.Add(glow);
            }
            glow.enabled = true;
            glowCursor++;
            return glow;
        }

        MeshRenderer TakeMesh()
        {
            MeshRenderer renderer;
            if (meshCursor < meshes.Count) renderer = meshes[meshCursor];
            else
            {
                renderer = Slot("effect", 0);
                meshes.Add(renderer);
            }
            meshCursor++;
            return renderer;
        }

        MeshRenderer Slot(string name, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            var filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = new Mesh { name = name };
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = ink;
            renderer.sortingOrder = order;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            return renderer;
        }
    }
}
