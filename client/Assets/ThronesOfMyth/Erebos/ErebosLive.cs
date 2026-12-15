using System.Collections.Generic;
using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Offline copy of the Erebos V4 march, gathering, and automatic combat loop.
    /// It never talks to a kingdom server.
    /// </summary>
    public sealed class ErebosLive
    {
        public const float ReferenceTime = 18f;
        public float Time = ReferenceTime;
        public bool Frozen;
        public bool Paused;
        public int Wins = 1;
        public bool GateOpen;
        public readonly int[] Stock = { 6820, 4800, 2300, 886 };
        public string Message = "";
        public float MessageUntil;
        public bool Follow;
        public Order Current;
        public ErebosReview.Node Home, Altar, Shrine, Gate, Keep;
        public readonly List<ErebosReview.Node> Gates = new List<ErebosReview.Node>();
        public readonly List<ErebosReview.Node> Bridges = new List<ErebosReview.Node>();
        public readonly List<ErebosReview.Node> Altars = new List<ErebosReview.Node>();
        public readonly List<ErebosReview.Node> Shrines = new List<ErebosReview.Node>();
        public readonly List<Particle> Particles = new List<Particle>(64);
        List<ErebosReview.Node> all = new List<ErebosReview.Node>();
        uint seed = 1209u;

        public struct Particle { public float x, y, vx, vy, born; public Color color; }

        public sealed class Order
        {
            public ErebosReview.Node Node;
            public List<Vector2> Path;
            public float Distance, Seconds, U, Age, Hp = 1f, Foe = 1f, Rage, Swing, Fire = -10f;
            public string Phase = "out";
            public int Loot, Amount, Casts;
            public bool Paid;
        }

        public bool Candidate;

        public void Bind(List<ErebosReview.Node> parsedInOrder)
        {
            all = parsedInOrder;
            Gates.Clear(); Bridges.Clear(); Altars.Clear(); Shrines.Clear();
            Home = Altar = Shrine = Gate = Keep = null;
            foreach (var node in parsedInOrder)
            {
                if (Home == null && node.type == "home") Home = node;
                if (node.type == "keep") Keep = node;
                if (node.type == "gate") Gates.Add(node);
                if (node.type == "bridge") Bridges.Add(node);
                if (node.type == "altar") Altars.Add(node);
                if (node.type == "shrine") Shrines.Add(node);
            }
            if (Altars.Count > 0) Altar = Altars[0];
            if (Shrines.Count > 0) Shrine = Shrines[0];
            if (Gates.Count > 0) Gate = Gates[0];
        }

        public void ResetFixture()
        {
            Time = ReferenceTime;
            Wins = 1;
            GateOpen = false;
            Stock[0] = 6820; Stock[1] = 4800; Stock[2] = 2300; Stock[3] = 886;
            Message = "";
            MessageUntil = 0f;
            Follow = false;
            Current = null;
            Particles.Clear();
            seed = 1209u;
            foreach (var node in all) { node.done = false; node.until = 0f; }
        }

        public bool Conquered(ErebosReview.Node node) => node != null && (node.done || node.until > Time);

        public bool HasAltar() { foreach (var n in Altars) if (n.done) return true; return false; }
        public bool HasShrine() { foreach (var n in Shrines) if (n.done) return true; return false; }

        public ErebosReview.Node Objective()
        {
            if (Wins == 0) return FirstEnemy() ?? Altar;
            if (!HasAltar()) return Altar;
            if (!HasShrine()) return Shrine;
            if (!GateOpen) return Gate;
            if (Keep != null && !Keep.done) return Keep;
            return Home;
        }

        public string ObjectiveText()
        {
            var goal = Objective();
            if (goal == Home) return "Eos prevails";
            if (goal == Altar) return "Light an altar";
            if (goal == Gate) return "Capture a gate";
            if (goal == Shrine) return "Claim a sanctuary";
            if (goal == Keep) return "Siege the citadel";
            return "Defeat a patrol";
        }

        public int CampaignCount()
        {
            int count = 0;
            if (Wins > 0) count++;
            if (HasAltar()) count++;
            if (HasShrine()) count++;
            if (GateOpen) count++;
            if (Keep != null && Keep.done) count++;
            return count;
        }

        public void Tick(float dt, ref float cx, ref float cy, ref float zoom)
        {
            if (Frozen || Paused) return;
            Time += dt;
            var order = Current;
            if (order != null)
            {
                order.Age += dt;
                if (order.Phase == "out")
                {
                    float arrival = 1f - Mathf.Min(0.28f, (order.Node.type == "enemy" ? 47f : 50f) / order.Distance);
                    order.U = Mathf.Min(arrival, order.U + dt / order.Seconds);
                    if (order.U >= arrival)
                    {
                        order.Phase = order.Node.type == "res" || order.Node.type == "shrine" || order.Node.type == "altar" ? "gather" : "fight";
                        order.Age = 0f;
                        order.Rage = 0f;
                    }
                }
                else if (order.Phase == "back")
                {
                    order.U = Mathf.Max(0f, order.U - dt / order.Seconds);
                    if (order.U <= 0f)
                    {
                        if (Candidate) ErebosActions.ApplyOnce(ref order.Paid, order.Amount, order.Loot, Stock);
                        else if (order.Amount > 0) Stock[order.Loot] += order.Amount;
                        Status(order.Amount > 0 ? "Delivered to Asteria   ·   +" + order.Amount : "Army returned to Asteria");
                        Current = null;
                        Follow = false;
                    }
                }
                else if (order.Phase == "fight")
                {
                    if (order.Foe > 0f && order.Age >= order.Swing + 0.61f)
                    {
                        order.Swing = order.Age;
                        order.Foe -= 0.11f / (1f + order.Node.level * 0.08f);
                        GainRage(order);
                        if (order.Foe > 0f) order.Hp -= 0.046f + order.Node.level * 0.007f;
                        Moving(order, out float mx, out float my, out _);
                        Burst((mx + order.Node.x) / 2f, (my + order.Node.y) / 2f - 12f, ErebosFrame.Hex("#ffc075"), 9);
                    }
                    if (order.Foe <= 0f) { if (Time - order.Fire > 0.76f) Award(order); }
                    else if (order.Hp <= 0f) { BeginReturn(); Status("Retreating to Asteria"); }
                }
                else if (order.Age > 3f) Award(order);
            }
            if (Follow && Current != null)
            {
                Moving(Current, out float x, out float y, out _);
                float k = 1f - Mathf.Exp(-dt * 5f);
                cx = Mathf.Lerp(cx, x + 35f, k);
                cy = Mathf.Lerp(cy, y - 20f, k);
            }
        }

        public void Begin(ErebosReview.Node node)
        {
            if (node == null || Current != null || Conquered(node)) return;
            if (Candidate && !ErebosActions.Orderable(node.type)) return;
            if (node.zone > 1 && Wins == 0) { Status("Defeat an outer patrol to unlock the bridges"); return; }
            if ((node.type == "shrine" || node.type == "gate" || node.zone == 3) && !HasAltar()) { Status("Light an altar in the Shadowlands first"); return; }
            if ((node.type == "gate" || node.zone == 3) && !HasShrine()) { Status("Claim a sanctuary before besieging the wall"); return; }
            if (node.zone == 3 && !GateOpen) { Status("Capture a gate to enter Ashes of the Gods"); return; }
            var path = RoadTo(node);
            float distance = 0f;
            for (int i = 1; i < path.Count; i++) distance += Vector2.Distance(path[i - 1], path[i]);
            Current = new Order
            {
                Node = node,
                Path = path,
                Distance = Mathf.Max(1f, distance),
                Seconds = Mathf.Max(2f, distance / 126f),
                Phase = "out"
            };
            Follow = true;
            MessageUntil = 0f;
        }

        public void Recall()
        {
            if (Current == null) return;
            if (Candidate && !ErebosActions.RecallLegal(Current.Phase)) return;
            BeginReturn();
        }

        void BeginReturn()
        {
            if (Current == null || Current.Phase == "back") return;
            Current.Phase = "back";
            Current.Age = 0f;
            Current.Rage = 0f;
            Current.Fire = -10f;
        }

        public bool TryMoving(out float x, out float y, out float dir)
        {
            x = y = dir = 0f;
            if (Current == null) return false;
            Moving(Current, out x, out y, out dir);
            return true;
        }

        public List<Vector2> RoadTo(ErebosReview.Node node)
        {
            const float opening = Mathf.PI - 0.68f;
            var path = new List<Vector2> { new Vector2(Home.x, Home.y) };
            if (node == Home) return path;
            if (node.zone == 1 && node.type != "bridge")
            {
                if (Mathf.Abs(Delta(opening, node.a)) > 0.36f) Arc(path, 1510f, opening, node.a);
            }
            else
            {
                var openGates = new List<ErebosReview.Node>();
                foreach (var g in Gates) if (g.done) openGates.Add(g);
                ErebosReview.Node entry = node.zone == 3
                    ? Nearest(node == Keep ? opening : node.a, openGates.Count > 0 ? openGates : Gates)
                    : node;
                var bridge = Nearest(entry.a, Bridges);
                float angle = bridge.a;
                if (!Mathf.Approximately(angle, opening)) Arc(path, 1510f, opening, angle);
                path.Add(ErebosFrame.Polar(1435f, angle));
                path.Add(ErebosFrame.Polar(bridge.radius + 93f, angle));
                path.Add(ErebosFrame.Polar(bridge.radius, angle));
                path.Add(ErebosFrame.Polar(bridge.radius - 93f, angle));
                path.Add(ErebosFrame.Polar(954f, angle));
                Arc(path, 954f, angle, entry.a);
                if (entry.type == "gate")
                {
                    path.Add(ErebosFrame.Polar(806f, entry.a));
                    if (node.zone == 3)
                    {
                        path.Add(ErebosFrame.Polar(entry.radius, entry.a));
                        path.Add(ErebosFrame.Polar(521f, entry.a));
                        path.Add(ErebosFrame.Polar(392f, entry.a));
                        if (node != Keep) Arc(path, 392f, entry.a, node.a);
                    }
                }
            }
            path.Add(new Vector2(node.x, node.y));
            return path;
        }

        void Award(Order order)
        {
            var node = order.Node;
            if (node.type == "res")
            {
                order.Loot = node.item < 0 ? 0 : node.item;
                order.Amount = 120;
                node.until = Time + 16f;
                Status("Cargo loaded  ·  120 " + node.name.ToLowerInvariant());
            }
            else if (node.type == "enemy" || node.type == "camp")
            {
                order.Loot = 3;
                order.Amount = 36;
                Wins++;
                node.until = Time + 45f;
                Status("Forsaken defeated   •   36 gold on the way");
            }
            else
            {
                node.done = true;
                if (node.type == "gate") GateOpen = true;
                Status(node.name + "   ·   Held by Eos");
            }
            Burst(node.x, node.y - 22f, ErebosFrame.Hex("#ffd27e"), 42);
            BeginReturn();
        }

        void GainRage(Order order)
        {
            if (order.Phase != "fight" || order.Hp <= 0f || order.Foe <= 0f) return;
            order.Rage = Mathf.Min(100f, order.Rage + 20f);
            if (Mathf.Approximately(order.Rage, 100f))
            {
                order.Fire = Time;
                order.Casts++;
                order.Rage = 0f;
                order.Foe -= 0.265f;
                Burst(order.Node.x, order.Node.y - 9f, ErebosFrame.Hex("#ffd27e"), 48);
            }
        }

        void Burst(float x, float y, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float speed = Rand() * 65f;
                float angle = Rand() * Mathf.PI * 2f;
                Particles.Add(new Particle { x = x, y = y, vx = Mathf.Cos(angle) * speed, vy = Mathf.Sin(angle) * speed - 48f, born = Time, color = color });
            }
        }

        void Status(string text) { Message = text; MessageUntil = Time + 3.1f; }

        void Moving(Order order, out float x, out float y, out float dir)
        {
            Vector2 p = Route(order.Path, order.U);
            Vector2 a = Route(order.Path, order.U - 0.005f);
            Vector2 b = Route(order.Path, order.U + 0.005f);
            x = p.x;
            y = p.y;
            dir = Mathf.Atan2(b.y - a.y, b.x - a.x) + (order.Phase == "back" ? Mathf.PI : 0f);
        }

        static Vector2 Route(List<Vector2> path, float u)
        {
            if (path == null || path.Count == 0) return Vector2.zero;
            float total = 0f;
            var length = new float[path.Count];
            for (int i = 1; i < path.Count; i++)
            {
                length[i] = Vector2.Distance(path[i - 1], path[i]);
                total += length[i];
            }
            float left = total * Mathf.Clamp01(u);
            for (int i = 1; i < path.Count; i++)
            {
                if (left <= length[i] && length[i] > 0f) return Vector2.Lerp(path[i - 1], path[i], left / length[i]);
                left -= length[i];
            }
            return path[path.Count - 1];
        }

        static void Arc(List<Vector2> path, float radius, float from, float to)
        {
            float diff = Delta(from, to);
            int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(diff) / 0.09f));
            for (int i = 1; i <= steps; i++) path.Add(ErebosFrame.Polar(radius, from + diff * i / steps));
        }

        static ErebosReview.Node Nearest(float angle, List<ErebosReview.Node> items)
        {
            ErebosReview.Node best = items[0];
            float bestDelta = Mathf.Abs(Delta(angle, best.a));
            for (int i = 1; i < items.Count; i++)
            {
                float gap = Mathf.Abs(Delta(angle, items[i].a));
                if (gap < bestDelta) { bestDelta = gap; best = items[i]; }
            }
            return best;
        }

        static float Delta(float a, float b) => Mathf.Atan2(Mathf.Sin(b - a), Mathf.Cos(b - a));

        ErebosReview.Node FirstEnemy()
        {
            foreach (var node in all) if (node.type == "enemy" && !Conquered(node)) return node;
            return null;
        }

        float Rand()
        {
            seed = unchecked(seed * 1664525u + 1013904223u);
            return seed / 4294967296f;
        }
    }
}
