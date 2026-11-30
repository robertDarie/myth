using System;
using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class PrototypeClient
    {
        private int explorationTab;
        private bool chooseScoutDestination;
        private string redirectScoutId = "";
        private string scoutX = "20", scoutZ = "20";
        private string lastScoutReportId;
        private int seenFindingClaims = -1;
        private void CancelScoutAim() { referenceExplore=false;chooseScoutDestination = false; redirectScoutId = ""; }
        private void ScoutNearbyFrontier()
        {
            if(me==null)return;
            bool legacy=me.homeX<=40&&me.homeZ<=40;
            float bound=legacy?37:(world?.size??ReleaseVersion.WorldSize)-3;
            ScoutAt(Mathf.Min(bound,me.homeX+8),Mathf.Min(bound,me.homeZ+8));
        }
        private void ScoutAt(float x, float z)
        {
            if (!string.IsNullOrEmpty(redirectScoutId)) Send(new GameCommand { type = "scout-redirect", targetId = redirectScoutId, x = x, z = z });
            else Send(new GameCommand { type = "scout-send", x = x, z = z });
            CancelScoutAim();
        }
        private void NoteScoutReports()
        {
            var reports = world?.exploration?.reports;
            string id = reports != null && reports.Length > 0 ? reports[0].id : "";
            if (lastScoutReportId == null) { lastScoutReportId = id; return; }
            if (id.Length > 0 && id != lastScoutReportId)
            {
                var report = reports[0];
                status = "Scout survey complete · " + report.x.ToString("0") + ", " + report.z.ToString("0") + ".";
                toastUntil = Time.unscaledTime + 6f;
            }
            lastScoutReportId = id;
            var journal = world?.exploration?.journal;
            if (journal == null) return;
            if (seenFindingClaims < 0) { seenFindingClaims = journal.claimed; return; }
            if (journal.claimed > seenFindingClaims)
            {
                status = "Ancient gift claimed.";
                toastUntil = Time.unscaledTime + 6f;
            }
            seenFindingClaims = journal.claimed;
        }
        private void FocusFinding(FindingData place)
        {
            if (place == null) return;
            selectedId = place.id; if (map != null) map.selectedId = place.id;
            cameraControl?.Focus(place.x, place.z); ShowKingdomForTarget();
        }
        private void DrawScoutCampPanel(ScoutCampCard camp)
        {
            if (camp == null) return;
            GUILayout.Label("CURRENT SCOUTS", theme.Eyebrow);
            GUILayout.Label(ScoutInterfaceCopy.Line(camp.scouts, camp.speed, camp.radius, camp.surveySeconds, camp.autoSectors), theme.Body);
            if (!camp.hasNext) { GUILayout.Label("The Outlook of the Horizon is fully raised.", theme.Small); return; }
            GUILayout.Space(8);
            GUILayout.Label("NEXT UPGRADE", theme.Eyebrow);
            GUILayout.Label(ScoutInterfaceCopy.Line(camp.nextScouts, camp.nextSpeed, camp.nextRadius, camp.nextSurveySeconds, camp.nextAutoSectors), theme.Body);
            GUILayout.Label(ScoutInterfaceCopy.Delta(camp), theme.Small);
        }
        private void DrawExplorationTabs(float width)
        {
            int nextTab=theme.Tabs(explorationTab,explorationTabs,width);
            if(nextTab!=explorationTab){explorationTab=nextTab;contentScroll=Vector2.zero;}
        }
        private static readonly string[] explorationTabs={"Scouts","Discovery journal","Survey reports"};
        private void DrawExploration()
        {
            var fog = world.exploration;
            GUILayout.Label("THE VEIL OF THE GODS", theme.Eyebrow);
            GUILayout.Label("Scouts & exploration", theme.Heading);
            if (fog == null || fog.explored == null) { GUILayout.Label("Waiting for the kingdom map.", noteStyle); return; }
            if(explorationTab==1){DrawDiscoveryJournal(fog);return;}
            if(explorationTab==2){DrawSurveyArchive(fog);return;}
            int found = fog.explored.Length;
            GUILayout.Label(ScoutInterfaceCopy.ExplorationProgress(found, fog.width), sectionStyle);
            theme.Bar(GUILayoutUtility.GetRect(80, 14, GUILayout.ExpandWidth(true)), ScoutInterfaceCopy.ExplorationFraction(found, fog.width), MythInterfaceTheme.Teal);
            GUILayout.Label("Undiscovered land stays fogged. Once explored, land stays clear permanently and shows the current public map. Private scout reports and recon readings stay in your journal. Enemy marches still need live vision; march routes are unchanged.", noteStyle);
            if (fog.recon != null) GUILayout.Label(ReconCopy.Depth(fog.recon.depth) + " Watch " + fog.recon.seconds + "s once the scout arrives. " + ReconCopy.Stale, noteStyle);
            GUILayout.Label((fog.visible == null ? 0 : fog.visible.Length) + " sectors are in current allied sight.", theme.Small);
            if (fog.scoutCamp != null)
            {
                GUILayout.Space(8);
                DrawScoutCampPanel(fog.scoutCamp);
                if (theme.Action("Open the Outlook", !processing, "Sending your order…")) { selectedBuilding = CitySelection.Find(me.cityBuildings, "scoutcamp", selectedBuilding); OpenInterface(InterfacePage.City); }
            }
            GUILayout.Space(8);
            bool auto = fog.autoExplore;
            if (theme.Action(auto ? "Stop auto explore" : "Auto explore", !processing && pendingOrder == null, pendingOrder != null ? "Confirm your previous order first." : "Sending your order…"))
                Send(new GameCommand { type = "scout-auto", enabled = !auto });
            GUILayout.Label(auto ? "Scouts prefer nearby unexplored land, then continue to the nearest reachable fog until none remains." : "Auto explore sends each free scout toward reachable fog. Nearby sectors come first.", noteStyle);
            GUILayout.Space(10);
            GUILayout.Label("SCOUTS", theme.Eyebrow);
            var scouts = fog.scouts ?? Array.Empty<ScoutData>();
            int shown = 0;
            foreach (var scout in scouts) if (scout.ownerId == playerId)
            {
                shown++;
                GUILayout.BeginVertical(GUI.skin.box);
                string where = scout.phase == "Idle" ? "At the Outlook" : (string.IsNullOrEmpty(scout.reconKind) ? ScoutInterfaceCopy.Phase(scout.phase) : ReconCopy.Kind(scout.reconKind)) + " · " + scout.x.ToString("0") + ", " + scout.z.ToString("0");
                string eta = scout.phase != "Idle" && scout.eta > 0.05f ? " · ETA " + Mathf.CeilToInt(scout.eta) + "s" : "";
                GUILayout.Label("Scout " + shown + " · " + where + eta, sectionStyle);
                if (scout.phase != "Idle") GUILayout.Label("Destination " + scout.targetX.ToString("0") + ", " + scout.targetZ.ToString("0"), noteStyle);
                if (scout.phase == "Exploring")
                {
                    GUILayout.Label((string.IsNullOrEmpty(scout.reconKind) ? "Survey " : "Reading ") + Mathf.RoundToInt(Mathf.Clamp01(scout.progress) * 100f) + "%", theme.Small);
                    theme.Bar(GUILayoutUtility.GetRect(80, 12, GUILayout.ExpandWidth(true)), Mathf.Clamp01(scout.progress), MythInterfaceTheme.Gold);
                }
                if (scout.phase != "Idle" && !scout.id.StartsWith("idle:", StringComparison.Ordinal))
                {
                    GUILayout.BeginHorizontal();
                    if (theme.Action("Recall", !processing && pendingOrder == null, pendingOrder != null ? "Confirm your previous order first." : "")) Send("scout-recall", scout.id);
                    if (theme.Action("Redirect on map", !processing && pendingOrder == null, pendingOrder != null ? "Confirm your previous order first." : ""))
                    {
                        redirectScoutId = scout.id; chooseScoutDestination = true; ShowKingdomForTarget();
                        status = "Left-click a new destination. The scout turns without going home. Esc cancels.";
                    }
                    GUILayout.EndHorizontal();
                }
                GUILayout.EndVertical();
            }
            if (shown == 0) GUILayout.Label("Raise the Outlook of the Horizon to train a scout.", noteStyle);
            GUILayout.Space(8);
            if (Opening?.Guide == "combat" && !Array.Exists(world.camps, c => c.level == 1 && c.health > 0) && theme.Action("Survey the nearby frontier", !processing && pendingOrder == null, "Confirm your pending order first.")) ScoutNearbyFrontier();
            GUILayout.Label("Scouts use no army slot and no troops. Gate corridors are still required.", noteStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label("X", GUILayout.Width(24)); scoutX = GUILayout.TextField(scoutX, 4, GUILayout.Height(36));
            GUILayout.Label("Z", GUILayout.Width(24)); scoutZ = GUILayout.TextField(scoutZ, 4, GUILayout.Height(36));
            GUILayout.EndHorizontal();
            if (theme.Action(string.IsNullOrEmpty(redirectScoutId) ? "Choose destination on the map" : "Choose a new destination on the map", !processing, "Sending your order…"))
            {
                if (string.IsNullOrEmpty(redirectScoutId)) CancelScoutAim();
                ShowKingdomForTarget(); chooseScoutDestination = true;
                status = string.IsNullOrEmpty(redirectScoutId) ? "Left-click a map location to send a free scout. Esc cancels." : "Left-click a new destination. Esc cancels.";
            }
            bool validX = float.TryParse(scoutX, out float x); bool validZ = float.TryParse(scoutZ, out float z);
            if (theme.Action(string.IsNullOrEmpty(redirectScoutId) ? "Send scout to coordinates" : "Redirect scout to coordinates", validX && validZ && !processing && pendingOrder == null, !validX || !validZ ? "Enter coordinates inside the current map." : pendingOrder != null ? "Confirm your previous order first." : "")) ScoutAt(x, z);
        }
        private void DrawSurveyArchive(ExplorationData fog)
        {
            GUILayout.Space(18); GUILayout.Label("Scouting reports", sectionStyle);
            GUILayout.Label("Arrival-time observations, saved privately. Alliance members share current sight, not this history.", noteStyle);
            foreach (var report in fog.reports ?? Array.Empty<ScoutReport>())
            {
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label("Survey " + report.x.ToString("0") + ", " + report.z.ToString("0") + " · " + Mathf.Max(0, Mathf.FloorToInt(world.time - report.time)) + "s ago", sectionStyle);
                GUILayout.Label((report.armies == null ? 0 : report.armies.Length) + " enemy marches · " + (report.camps == null ? 0 : report.camps.Length) + " camps · " + (report.sites == null ? 0 : report.sites.Length) + " sacred sites · " + (report.flags == null ? 0 : report.flags.Length) + " beacons/forts", noteStyle);
                if (report.strongholds != null) foreach (var fort in report.strongholds) GUILayout.Label(fort.name + " · Tier " + fort.tier + " · " + Mathf.CeilToInt(fort.guardHealth) + " defender HP · " + Mathf.CeilToInt(fort.health) + " wall HP" + (fort.respawn > 0 ? " · Defeated when surveyed" : ""), theme.Small);
                if (report.armies != null) foreach (var enemy in report.armies) GUILayout.Label(enemy.name + " · " + enemy.troops + " mortals / " + enemy.mythic + " mythic · " + enemy.health + " HP", new GUIStyle(noteStyle) { richText = false });
                if (report.sites != null) foreach (var site in report.sites) GUILayout.Label(site.name + " · " + AllianceName(site.allianceId) + " · " + Mathf.CeilToInt(site.health) + " structure HP", theme.Small);
                if (report.garrisons != null) foreach (var g in report.garrisons) GUILayout.Label(WarTargetName(g.targetId) + " garrison · " + g.marches + " marches / " + g.troops + " mortals / " + g.mythic + " mythic", theme.Small);
                if (theme.Action("Focus surveyed area", true, "")) { cameraControl?.SetView(new Vector3(report.x, 0, report.z), 10); ShowKingdomForTarget(); }
                GUILayout.EndVertical();
            }
        }
        private void DrawDiscoveryJournal(ExplorationData fog)
        {
            var journal = fog.journal;
            if (journal == null) {GUILayout.Label("Waiting for your discovery journal.",noteStyle);return;}
            GUILayout.Space(18);
            GUILayout.Label("DISCOVERY JOURNAL", theme.Eyebrow);
            GUILayout.Label("Ancient places", theme.Heading);
            var counts = journal.byType;
            GUILayout.Label(journal.discovered + " discovered · " + journal.investigated + " investigated · " + journal.claimed + " claimed · " + journal.unclaimed + " ready to claim", sectionStyle);
            GUILayout.Label((counts == null ? 0 : counts.settlement) + " settlements · " + (counts == null ? 0 : counts.cavern) + " caverns · " + (counts == null ? 0 : counts.ruin) + " ruins · " + journal.remaining + " still beyond the fog", noteStyle);
            if (journal.milestones != null) foreach (var mark in journal.milestones) GUILayout.Label((mark.reached ? "Reached · " : "Ahead · ") + mark.name, theme.Small);
            bool ready = !string.IsNullOrEmpty(journal.nextUnclaimedId);
            if (theme.Action("Next unclaimed discovery", ready && !processing, ready ? "Sending your order…" : "Every revealed gift is already claimed."))
            {
                var next = Array.Find(fog.findings ?? Array.Empty<FindingData>(), place => place.id == journal.nextUnclaimedId);
                if (next != null) FocusFinding(next);
            }
            foreach (var place in fog.findings ?? Array.Empty<FindingData>())
            {
                if (place == null || !place.known) continue;
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label(place.name + " · " + place.category + " · " + place.state, sectionStyle);
                GUILayout.Label(place.description, noteStyle);
                GUILayout.Label(place.preview, theme.Small);
                if (place.state == "investigating")
                {
                    GUILayout.Label("Investigation " + Mathf.RoundToInt(Mathf.Clamp01(place.progress) * 100f) + "%" + (place.eta > 0.05f ? " · ETA " + Mathf.CeilToInt(place.eta) + "s" : ""), theme.Small);
                    theme.Bar(GUILayoutUtility.GetRect(80, 12, GUILayout.ExpandWidth(true)), Mathf.Clamp01(place.progress), MythInterfaceTheme.Gold);
                }
                string reward = DiscoveryJournal.RewardLine(place.reward);
                if (reward.Length > 0) GUILayout.Label(place.claimed ? "Claimed · " + reward : "Ready · " + reward, theme.Small);
                GUILayout.BeginHorizontal();
                if (theme.Action("Show on map", !processing, "")) FocusFinding(place);
                bool claim = place.state == "known" && !place.requiresInvestigation || place.state == "completed";
                if (claim && theme.Action("Claim gift", !processing && pendingOrder == null, pendingOrder != null ? "Confirm your previous order first." : "Sending your order…"))
                    Send(new GameCommand { type = "finding-claim", targetId = place.id });
                if (place.requiresInvestigation && place.state == "known" && theme.Action("Investigate", !processing && pendingOrder == null, pendingOrder != null ? "Confirm your previous order first." : "Sending your order…"))
                    Send(new GameCommand { type = "finding-investigate", targetId = place.id });
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }
        }
    }
}
