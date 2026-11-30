using System;
using System.Collections.Generic;
using ThronesOfMyth;
static class GuidedTargetContracts
{
    public static int Run()
    {
        int checks = 0;
        Action<bool, string> check = (value, name) => { checks++; if (!value) throw new Exception(name); };

        var retry=GuidedTargetRecovery.RetryTask("gather","food");check(retry.guide=="gather"&&retry.targetId=="food","A denied Food dispatch must not inherit a prior combat objective");var lost=GuidedTargetRecovery.RetryTask("gather",null);check(lost.guide=="gather"&&lost.targetId=="","Missing resource metadata remains gathering recovery, never a combat order");
        var home = new NodeData { id = "blocked-grove", name = "Suncrest Grove", resource = "wood", x = 38, z = 12, remaining = 800 };
        var far = new NodeData { id = "near-home", name = "Ashstand Copse", resource = "wood", x = 8, z = 7, remaining = 500 };
        var empty = new NodeData { id = "spent", name = "Spent Grove", resource = "wood", x = 6, z = 6, remaining = 0 };
        var food = new NodeData { id = "field", name = "Grain Field", resource = "food", x = 5, z = 5, remaining = 400 };
        var remembered = new NodeData { id = "memory", name = "Last Survey Copse", resource = "wood", x = 9, z = 8, remaining = 0, lastKnown = true };

        var ranked = GuidedTargetRecovery.RankGatherNodes(new[] { home, far, empty, food, remembered }, "wood", 5, 5);
        check(ranked.Count == 2, "Only wood candidates with live stock remain; lastKnown ghosts are ignored");
        check(ranked[0].id == "near-home", "Nearest live wood site ranks first");
        check(ranked[1].id == "blocked-grove", "Farther blocked grove ranks last for preview checks");
        check(ranked.TrueForAll(n => !n.lastKnown && n.remaining > 0), "Ranking never keeps empty or lastKnown ghosts");

        var advice = GuidedTargetRecovery.BlockedGatherAdvice("wood", "Sealed gate blocks that route.");
        check(advice.Contains("sealed", StringComparison.OrdinalIgnoreCase) || advice.Contains("gate", StringComparison.OrdinalIgnoreCase), "Gate denial must stay visible");
        check(advice.Contains("Find reachable", StringComparison.OrdinalIgnoreCase), "Gather denial must offer Find reachable");
        check(GuidedTargetRecovery.BlockedGatherAdvice("wood", null).Contains("Scout", StringComparison.OrdinalIgnoreCase), "No candidate must guide scouting near home");

        var camps = GuidedTargetRecovery.RankCombatCamps(new[]
        {
            new CampData { id = "lv4", name = "High Camp", level = 4, health = 100, x = 10, z = 10 },
            new CampData { id = "lv1-far", name = "Far Forsaken", level = 1, health = 40, x = 30, z = 30 },
            new CampData { id = "lv1-near", name = "Near Forsaken", level = 1, health = 40, x = 12, z = 8 },
            new CampData { id = "locked", name = "Locked", level = 1, health = 40, x = 11, z = 7, lockedReason = "Unlock later" },
            new CampData { id = "dead", name = "Dead", level = 1, health = 0, x = 9, z = 9 },
            new CampData { id = "outside", name = "Outside", level = 1, health = 40, x = 50, z = 50 }
        }, "opening-level-one", 5, 5, false);
        check(camps.Count == 2, "Opening combat keeps living unlocked level-1 camps inside the starter map");
        check(camps[0].id == "lv1-near", "Nearer level-1 camp ranks first");
        check(camps[1].id == "lv1-far", "Farther level-1 camp remains for later preview");

        var combatAdvice = GuidedTargetRecovery.BlockedCombatAdvice("That Forsaken is unavailable or behind the fog of war.");
        check(combatAdvice.Contains("Find reachable", StringComparison.OrdinalIgnoreCase), "Combat denial must offer Find reachable");
        check(GuidedTargetRecovery.SelectedGatherStatus(far).Contains("march and gather", StringComparison.OrdinalIgnoreCase), "Live gather status explains the next action");
        check(GuidedTargetRecovery.SelectedCombatStatus(camps[0]).Contains("March", StringComparison.OrdinalIgnoreCase), "Authorized combat selection explains the next action");

        // Ranking never issues an order: contracts only inspect pure helpers.
        check(ranked.TrueForAll(n => n.resource == "wood"), "Ranking must not invent non-wood targets");

        Console.WriteLine("Guided-target contracts: " + checks + " passed.");
        return checks;
    }
}
