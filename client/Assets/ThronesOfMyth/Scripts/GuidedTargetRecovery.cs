using System;
using System.Collections.Generic;

namespace ThronesOfMyth
{
    /// <summary>
    /// Pure ranking helpers for First Steps / campaign Go. Authority stays on the server
    /// march-preview; this only orders snapshot-known candidates for those checks.
    /// </summary>
    public static class GuidedTargetRecovery
    {
        static float Distance(float fromX, float fromZ, float x, float z)
        {
            float dx = x - fromX, dz = z - fromZ;
            return (float)Math.Sqrt(dx * dx + dz * dz);
        }

        public static List<NodeData> RankGatherNodes(IEnumerable<NodeData> nodes, string resource, float fromX, float fromZ)
        {
            var ranked = new List<NodeData>();
            if (nodes == null || string.IsNullOrEmpty(resource)) return ranked;
            foreach (var node in nodes)
            {
                if (node == null || node.resource != resource) continue;
                // Live remaining stock when visible; remembered nodes may still be gatherable.
                if (!node.lastKnown && node.remaining <= 0) continue;
                ranked.Add(node);
            }
            ranked.Sort((a, b) =>
            {
                float da = Distance(fromX, fromZ, a.x, a.z);
                float db = Distance(fromX, fromZ, b.x, b.z);
                int cmp = da.CompareTo(db);
                if (cmp != 0) return cmp;
                // Prefer currently visible stock over last-survey when distances match.
                int known = (a.lastKnown ? 1 : 0).CompareTo(b.lastKnown ? 1 : 0);
                return known != 0 ? known : string.CompareOrdinal(a.id, b.id);
            });
            return ranked;
        }

        public static List<CampData> RankCombatCamps(IEnumerable<CampData> camps, string targetId, float fromX, float fromZ, bool referenceMap)
        {
            var ranked = new List<CampData>();
            if (camps == null) return ranked;
            bool levelOne = targetId == "opening-level-one";
            foreach (var camp in camps)
            {
                if (camp == null || camp.health <= 0) continue;
                if (!string.IsNullOrEmpty(camp.lockedReason)) continue;
                if (!referenceMap && (camp.x > 40 || camp.z > 40)) continue;
                if (levelOne && camp.level != 1) continue;
                ranked.Add(camp);
            }
            ranked.Sort((a, b) =>
            {
                float da = a.level * 100 + Distance(fromX, fromZ, a.x, a.z);
                float db = b.level * 100 + Distance(fromX, fromZ, b.x, b.z);
                int cmp = da.CompareTo(db);
                return cmp != 0 ? cmp : string.CompareOrdinal(a.id, b.id);
            });
            return ranked;
        }

        public static string BlockedGatherAdvice(string resource, string denial)
        {
            string need = string.IsNullOrEmpty(resource) ? "resource" : resource;
            if (string.IsNullOrEmpty(denial))
                return "No authorized " + need + " site from this march. Scout near home, then Find reachable again.";
            if (denial.IndexOf("gate", StringComparison.OrdinalIgnoreCase) >= 0)
                return denial + " That site is beyond a sealed pass. Find reachable chooses another " + need + " site on an authorized route.";
            return denial + " Find reachable looks for another " + need + " site your march can reach.";
        }

        public static string BlockedCombatAdvice(string denial)
        {
            if (string.IsNullOrEmpty(denial))
                return "No authorized Forsaken from this march. Search for a legal level, or scout near home.";
            if (denial.IndexOf("unavailable", StringComparison.OrdinalIgnoreCase) >= 0
                || denial.IndexOf("behind", StringComparison.OrdinalIgnoreCase) >= 0)
                return denial + " That sighting is stale or blocked. Find reachable searches for a legal Forsaken.";
            return denial + " Find reachable looks for another Forsaken on an authorized route.";
        }

        public static string SelectedGatherStatus(NodeData node)
        {
            if (node == null) return "Gathering site selected.";
            if (node.lastKnown)
                return "Last survey · " + node.name + " · authorized gather route. Stock may have changed since the survey.";
            return node.name + " selected · right-click again to march and gather.";
        }

        public static string SelectedCombatStatus(CampData camp)
        {
            if (camp == null) return "Camp selected.";
            if (camp.lastKnown)
                return "Last survey · " + camp.name + " · authorized attack route. Confirm before marching; the camp may have moved or reformed.";
            return "Camp selected · choose March & attack. Recall after battle to recover and free the march slot.";
        }
    }
}
