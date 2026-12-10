using System.Collections.Generic;
using UnityEngine;

namespace ThronesOfMyth
{
    // Shared materials and inexpensive, original strategy-scale silhouettes.
    // Authored rigs and original modular architecture share a restrained painted palette.
    public sealed partial class WorldArtFactory
    {
        // Same-build comparison for native review; never changes gameplay or art selection.
        internal static readonly bool UseLegacyLighting = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "--thrones-legacy-lighting") >= 0;
        private Texture2D brushwork;
        private readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();
        private readonly Color stone = new Color(0.72f, 0.69f, 0.57f), darkStone = new Color(0.35f, 0.39f, 0.36f), bronze = new Color(0.64f, 0.43f, 0.19f), timber = new Color(0.29f, 0.18f, 0.10f);
        public Material MaterialFor(Color color)
        {
            if (!materials.TryGetValue(color, out var material))
            {
                material = new Material(Shader.Find("Standard")) { color = color };
                // Only canonical authored palette entries receive a surface response.
                // Team colors, effects and other painted accents keep their existing finish.
                bool bronzeSurface = color.Equals(bronze), timberSurface = color.Equals(timber);
                bool stoneSurface = color.Equals(stone) || color.Equals(darkStone);
                material.name = bronzeSurface ? "Painted bronze" : timberSurface ? "Painted timber" : stoneSurface ? "Painted stone" : "Painted pigment";
                material.SetFloat("_Metallic", bronzeSurface ? 0.30f : 0f);
                material.SetFloat("_Glossiness", bronzeSurface ? 0.26f : timberSurface ? 0.045f : stoneSurface ? 0.025f : 0.06f);
                var painted = TimberRoadPresentation.SurfaceMapFor(color);
                material.mainTexture = painted != null ? painted : (brushwork ?? (brushwork = Resources.Load<Texture2D>("Art/MythBrushwork")));
                if (painted != null) material.mainTextureScale = new Vector2(painted == TimberRoadPresentation.TerracottaRoofMap ? 2.4f : 1.6f, painted == TimberRoadPresentation.TerracottaRoofMap ? 2.4f : 1.6f);
                material.enableInstancing=true; materials.Add(color, material);
            }
            return material;
        }
        public Transform Shape(Transform parent, PrimitiveType type, Vector3 at, Vector3 scale, Color color)
        {
            var obj = GameObject.CreatePrimitive(type); obj.transform.SetParent(parent, false);
            obj.transform.localPosition = at; obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = MaterialFor(color);
            Object.Destroy(obj.GetComponent<Collider>()); return obj.transform;
        }
        private Transform Box(Transform p, float x, float y, float z, float w, float h, float d, Color c) => Shape(p, PrimitiveType.Cube, new Vector3(x, y, z), new Vector3(w, h, d), c);
        private Transform Ball(Transform p, float x, float y, float z, float w, float h, float d, Color c) => Shape(p, PrimitiveType.Sphere, new Vector3(x, y, z), new Vector3(w, h, d), c);
        private Transform Pillar(Transform p, float x, float y, float z, float width, float height, Color c) => Shape(p, PrimitiveType.Cylinder, new Vector3(x, y, z), new Vector3(width, height / 2, width), c);
        public LineRenderer Ring(Transform parent, float radius, Color color, float width = 0.07f)
        {
            var line = new GameObject("Engraved boundary").AddComponent<LineRenderer>(); line.transform.SetParent(parent, false);
            line.useWorldSpace = false; line.loop = true; line.positionCount = 48; line.widthMultiplier = width;
            line.sharedMaterial = MaterialFor(color); line.startColor = line.endColor = Color.white;
            for (int i = 0; i < 48; i++) { float a = i * Mathf.PI * 2 / 48; line.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, 0.09f, Mathf.Sin(a) * radius)); }
            return line;
        }
        private void Roof(Transform p, float y, float width, float depth, Color c)
        {
            CraftedRoof(p,"greek",new Vector3(0,y,0),width,depth,c);
        }
        private void Temple(Transform p, Color team, bool grand)
        {
            Color body = TimberRoadPresentation.Enabled ? TimberRoadPresentation.Ivory : stone;
            Color baseTone = TimberRoadPresentation.Enabled ? TimberRoadPresentation.Ivory * 0.88f : darkStone;
            Color roofTone = TimberRoadPresentation.Enabled ? TimberRoadPresentation.Terracotta : bronze;
            Color cloth = TimberRoadPresentation.Enabled ? TimberRoadPresentation.GreekBanner(team) : team * 0.5f;
            Color trim = TimberRoadPresentation.Enabled ? TimberRoadPresentation.RestrainedBronze : bronze;
            Box(p, 0, 0.15f, 0, 4, 0.3f, 3.5f, baseTone);
            Box(p, 0, 0.38f, 0, 3.6f, 0.18f, 3.1f, body);
            if (TimberRoadPresentation.Enabled)
            {
                Box(p, 0, 0.08f, -1.55f, 2.2f, 0.16f, 0.55f, baseTone);
                Box(p, 0, 0.22f, -1.35f, 1.7f, 0.14f, 0.4f, body);
                Box(p, 0, 0.95f, -1.05f, 0.85f, 1.55f, 0.12f, TimberRoadPresentation.DarkEntrance);
            }
            for (int x = -1; x <= 1; x += 2) for (int z = -1; z <= 1; z++)
            {
                Pillar(p, x * 1.35f, 1.45f, z * 1.1f, 0.32f, 2, body);
                Box(p, x * 1.35f, 2.46f, z * 1.1f, 0.51f, 0.17f, 0.51f, trim);
            }
            Box(p, 0, 1.25f, 0.15f, 1.7f, 1.8f, 1.6f, body);
            Box(p, 0, 1.1f, -0.68f, 0.7f, 1.3f, 0.06f, cloth);
            Roof(p, 2.9f, 3.6f, 3.4f, roofTone);
            Sculpt(p,"arch",new Vector3(0,.75f,-1.04f),new Vector3(.65f,.85f,.55f),trim);
            if (grand) { Pillar(p, 0, 3.6f, 0, 0.5f, 0.8f, trim); Ball(p, 0, 4.1f, 0, 0.7f, 0.7f, 0.7f, team); }
        }
        public WorldActorAnimation Build(Transform parent, string kind, string variant, Color team, int mythic = 0, UnitCounts units = null, string commanderId = "")
        {
            var root = new GameObject("Artwork · " + variant).transform; root.SetParent(parent, false);
            var actor = root.gameObject.AddComponent<WorldActorAnimation>(); actor.artwork = root;
            if (kind == "army")
            {
                units = units ?? new UnitCounts { infantry = 3 };
                Formation(root,variant,team,units,commanderId,mythic,actor);
                actor.projectile = ArrowVolley(root,Mathf.Clamp(units.Archers,1,3)); actor.projectile.name = "Arrow visual"; actor.projectile.gameObject.SetActive(false);
                actor.selection = Ring(root, 2.2f, team, 0.08f).gameObject; actor.selection.SetActive(false);
                actor.skillLine = Ring(root, 1.7f, new Color(1, 0.72f, 0.3f), 0.15f); actor.skill = actor.skillLine.gameObject; actor.skill.SetActive(false);
                actor.damageMaterial = actor.skillLine.sharedMaterial; actor.healMaterial = MaterialFor(new Color(0.4f, 0.9f, 0.65f)); actor.shieldMaterial = MaterialFor(new Color(0.5f, 0.8f, 1));
                actor.impact = Ring(root, 0.5f, new Color(1, 0.78f, 0.4f), 0.09f).transform; actor.impact.gameObject.SetActive(false);
                actor.shield = Ring(root, 1.9f, new Color(0.45f, 0.72f, 0.93f), 0.10f).gameObject; actor.shield.SetActive(false);
            }
            else if (kind == "scout") { Soldier(root, Vector3.zero, team, "greek", actor, "cavalry"); actor.selection = Ring(root, 1.1f, team).gameObject; actor.selection.SetActive(false); }
            else if (kind == "city") City(root, variant, team);
            else if (kind == "node") Resource(root, variant, team);
            else if (kind == "marker") { Pillar(root, 0, 1, 0, 0.1f, 2, bronze); Ball(root, 0, 2.1f, 0, 0.5f, 0.5f, 0.5f, team); Ring(root, 0.6f, team); }
            else if (kind == "finding") Finding(root, variant, team);
            else if (kind == "flag")
            {
                // Live path: WorldView Put kind=flag, variant=(fort-)? + connected|inactive.
                bool fort = variant.StartsWith("fort-");
                bool connected = variant == "connected" || variant == "fort-connected";
                bool inactive = variant.EndsWith("inactive");
                // Inactive beacons stay slim so nearby Forsaken camps and selection rings do not stack into one blob.
                // AllianceSignal is the dedicated non-fort landmark; SupplyBeacon remains the fallback kit.
                bool meshy = UseMeshyMapLandmarks && (fort
                    ? ImportedPbrCandidate(root, "FrontierFort")
                    : ImportedPbrCandidate(root, "AllianceSignal", inactive ? 1.55f : 2.2f)
                        || ImportedPbrCandidate(root, "WatchfireBeacon", inactive ? 1.55f : 2.0f)
                        || ImportedPbrCandidate(root, "SupplyBeacon", inactive ? 1.55f : 2.0f));
                if (!meshy)
                {
                    Color pole = TimberRoadPresentation.Enabled ? TimberRoadPresentation.RestrainedBronze : bronze;
                    Color cloth = TimberRoadPresentation.Enabled ? TimberRoadPresentation.GreekBanner(team) : team;
                    Color keep = TimberRoadPresentation.Enabled ? TimberRoadPresentation.Ivory : stone;
                    Color keepDark = TimberRoadPresentation.Enabled ? TimberRoadPresentation.Ivory * 0.82f : darkStone;
                    Pillar(root, 0, inactive ? 1.35f : 1.75f, 0, inactive ? 0.10f : 0.13f, inactive ? 2.7f : 3.5f, pole);
                    actor.banner = Box(root, inactive ? 0.45f : 0.65f, inactive ? 2.2f : 2.9f, 0, inactive ? 0.9f : 1.3f, inactive ? 0.65f : 0.9f, 0.07f, cloth);
                    Ball(root, 0, inactive ? 2.85f : 3.65f, 0, 0.23f, 0.23f, 0.23f, pole);
                    if (fort)
                    {
                        Box(root, 0, 0.35f, 0, 3.2f, 0.7f, 3, keepDark);
                        for (int i = 0; i < 4; i++) { float x = i % 2 == 0 ? -1.3f : 1.3f, z = i < 2 ? -1.2f : 1.2f; Box(root, x, 1.15f, z, 0.6f, 1.6f, 0.6f, keep); }
                        if (TimberRoadPresentation.Enabled) CraftedRoof(root, "greek", new Vector3(0, 2.05f, 0), 3.4f, 3.1f, TimberRoadPresentation.Terracotta);
                    }
                    else if (!inactive)
                    {
                        Box(root, 0, 0.08f, 0, 1.1f, 0.16f, 1.1f, keepDark);
                        if (TimberRoadPresentation.Enabled) Ball(root, 0, 3.9f, 0, 0.34f, 0.16f, 0.34f, new Color(1f, 0.55f, 0.18f));
                    }
                }
                else
                {
                    // Keep alliance tint on a free banner; Meshy mesh stays PBR (no role-tint).
                    // Fort keeps a wide cloth; beacon stays a slim pennant so camps remain readable beside it.
                    actor.banner = Box(root, fort ? 1.05f : inactive ? 0.35f : 0.45f, fort ? 2.55f : inactive ? 1.85f : 2.15f, 0, fort ? 1.1f : inactive ? 0.7f : 0.85f, fort ? 0.75f : 0.55f, 0.07f, team);
                    if (fort)
                    {
                        // Compact corner posts so alliance fort silhouette stays a short keep, not a Godbreaker bailey.
                        for (int i = 0; i < 4; i++)
                        {
                            float x = i % 2 == 0 ? -1.45f : 1.45f, z = i < 2 ? -1.35f : 1.35f;
                            Box(root, x, 0.55f, z, 0.45f, 1.1f, 0.45f, stone);
                        }
                    }
                }
                // Artwork supply cue only when connected; TerritoryReach overlay is separate.
                // Supply reach is drawn only by WorldView.DrawSupply, so its toggle owns every reach ring.
            }
            else if (kind == "site")
            {
                if (variant.StartsWith("gate"))
                {
                    // Live path: WorldView Put kind=site, variant=gate-*. Dedicated Meshy gateway first.
                    bool meshy = UseMeshyMapLandmarks && ImportedPbrCandidate(root, "PassGateway", 3.4f);
                    if (!meshy)
                    {
                        // Modular towers + lintel; sealed plugs the arch, open keeps a clear march lane.
                        Box(root, -1.55f, 1.7f, 0, 1, 3.4f, 1.6f, stone); Box(root, 1.55f, 1.7f, 0, 1, 3.4f, 1.6f, stone);
                        Box(root, 0, 3.45f, 0, 4.2f, 0.6f, 1.8f, darkStone);
                        for (int i = -1; i <= 1; i += 2) Box(root, i * 1.55f, 2.25f, -0.83f, 0.4f, 1.2f, 0.06f, team);
                        // Wall-end stubs that meet the province ridge corridor gap.
                        for (int side = -1; side <= 1; side += 2)
                        {
                            Box(root, side * 2.55f, 0.55f, 0, 1.1f, 1.1f, 2.4f, darkStone);
                            Box(root, side * 2.55f, 1.2f, 0, 0.85f, 0.35f, 2.0f, stone);
                        }
                        if (variant.Contains("sealed"))
                        {
                            Box(root, 0, 1.55f, 0, 2.0f, 3.0f, 0.35f, darkStone);
                            for (int bar = 0; bar < 5; bar++) Box(root, -0.8f + bar * 0.4f, 1.55f, -0.22f, 0.12f, 2.8f, 0.12f, bronze);
                            Box(root, 0, 0.12f, 0, 2.2f, 0.24f, 1.4f, new Color(0.28f, 0.27f, 0.22f));
                        }
                        else
                        {
                            // Open / contested: clear ground lane under the lintel, bronze threshold only.
                            Box(root, 0, 0.06f, 0, 2.0f, 0.12f, 2.2f, new Color(0.45f, 0.40f, 0.28f));
                            if (variant.Contains("contested")) Box(root, 0, 2.4f, -0.9f, 1.6f, 0.35f, 0.12f, team);
                        }
                    }
                    else if (variant.Contains("sealed")) ImportedPbrCandidate(root, "PassSeal", 3.4f);
                    else if (variant.Contains("contested")) Box(root, 0, 2.4f, -0.9f, 1.6f, 0.35f, 0.12f, team);
                    Ring(root, 2.5f, team);
                }
                else Temple(root, team, variant != "shrine");
                Box(root,0,.025f,-2.25f,2.1f,.05f,1.5f,new Color(.56f,.54f,.41f));
                for(int side=-1;side<=1;side+=2){Pillar(root,side*1.3f,.35f,-2.5f,.32f,.65f,stone);Box(root,side*1.3f,.72f,-2.5f,.45f,.10f,.45f,bronze);}
            }
            else if (kind == "stronghold")
            {
                // Live path: WorldView Put kind=stronghold (Godbreaker). Dedicated Meshy keep first; FrontierFort+bailey is fallback only.
                bool meshy = UseMeshyMapLandmarks && (ImportedPbrCandidate(root, "GodbreakerStronghold", 6.2f) || ImportedPbrCandidate(root, "FrontierFort", 5.8f));
                bool dedicated = meshy && root.Find("GodbreakerStronghold · PBR candidate") != null;
                if (!meshy)
                {
                    Box(root, 0, 0.3f, 0, 5.8f, 0.6f, 5, darkStone);
                    for (int i = 0; i < 4; i++)
                    {
                        float x = i % 2 == 0 ? -2.3f : 2.3f, z = i < 2 ? -1.8f : 1.8f;
                        Box(root, x, 1.8f, z, 1.1f, 3.6f, 1.1f, darkStone);
                        Box(root, x, 3.7f, z, 1.4f, 0.35f, 1.4f, bronze);
                        Ball(root, x, 4, z, 0.35f, 0.5f, 0.35f, team);
                    }
                    Box(root, 0, 1.4f, 1.8f, 3.8f, 2.5f, 0.55f, darkStone);
                    Box(root, -1.3f, 1.4f, -1.8f, 1.4f, 2.5f, 0.55f, darkStone);
                    Box(root, 1.3f, 1.4f, -1.8f, 1.4f, 2.5f, 0.55f, darkStone);
                    Box(root, 0, 2.8f, -1.8f, 3.8f, 0.45f, 0.65f, bronze);
                    Pillar(root, 0, 2, 0.5f, 0.14f, 4, bronze);
                    for (int i = -1; i <= 1; i += 2) Soldier(root, new Vector3(i * 1.2f, 0, -2.9f), team, "greek", actor, "infantry");
                }
                else if (!dedicated)
                {
                    // Outer bailey only when reusing the alliance fort mesh.
                    for (int i = 0; i < 4; i++)
                    {
                        float x = i % 2 == 0 ? -2.85f : 2.85f, z = i < 2 ? -2.35f : 2.35f;
                        Box(root, x, 1.15f, z, 1.35f, 2.3f, 1.35f, darkStone);
                        Box(root, x, 2.45f, z, 1.55f, 0.35f, 1.55f, bronze);
                        Ball(root, x, 2.85f, z, 0.32f, 0.42f, 0.32f, team);
                    }
                    Box(root, 0, 0.22f, 0, 6.4f, 0.44f, 5.4f, darkStone);
                    Pillar(root, 0, 3.2f, 0, 0.18f, 2.4f, bronze);
                    Ball(root, 0, 4.55f, 0, 0.45f, 0.55f, 0.45f, team);
                }
                // Dual banners above the keep; alliance fort keeps a single cloth.
                float bannerY = dedicated ? 4.85f : meshy ? 5.35f : 3.3f;
                actor.banner = Box(root, 0.75f, bannerY, 0.55f, 1.2f, 0.95f, 0.08f, team);
                Box(root, -0.85f, bannerY - 0.25f, -0.45f, 1.0f, 0.75f, 0.07f, team);
                Ring(root, 3.6f, team, 0.14f);
            }
            else if (kind == "camp")
            {
                // Live path: WorldView Put kind=camp, variant=forsaken-tier-N-(station|patrol).
                // Stationary camps get ForsakenCampStation architecture; roaming patrols stay troop silhouettes.
                // ForsakenShelter remains opt-in and off by default (travels/turns badly on patrols).
                int tier = 1;
                if (variant.StartsWith("forsaken-tier-", System.StringComparison.Ordinal))
                {
                    string rest = variant.Substring(14);
                    int dash = rest.IndexOf('-');
                    int.TryParse(dash >= 0 ? rest.Substring(0, dash) : rest, out tier);
                }
                tier = Mathf.Clamp(tier, 1, 5);
                Color cloth = Color.Lerp(new Color(0.38f, 0.18f, 0.16f), new Color(0.19f, 0.20f, 0.24f), (tier - 1) / 4f);
                bool stationary = variant.EndsWith("-station");
                bool meshyStation = UseMeshyMapLandmarks && stationary && ImportedPbrCandidate(root, "ForsakenCampStation", 2.4f);
                bool meshyShelter = !meshyStation && UseMeshyMapLandmarks && UseMeshyForsakenShelter && ImportedPbrCandidate(root, "ForsakenShelter");
                bool meshy = meshyStation || meshyShelter;
                int soldiers = meshyStation ? Mathf.Min(1, tier) : meshyShelter ? Mathf.Min(2, 1 + tier / 2) : Mathf.Min(5, 2 + tier);
                for (int i = 0; i < soldiers; i++)
                {
                    // Tight cluster so stationary camps beside beacons do not swallow the beacon mesh.
                    var at = meshy ? new Vector3((i - .5f) * .7f, 0, -0.85f) : new Vector3((i % 3 - 1) * .55f, 0, (i / 3) * .55f);
                    var rig = Soldier(root, at, cloth, "forsaken", actor, i == soldiers - 1 && !meshy ? "archers" : "infantry");
                    rig.root.name = "Forsaken mortal · Tier " + tier;
                    if (tier >= 3) Ball(rig.body, 0, 1.5f, 0, .43f, .24f, .43f, darkStone);
                }
                if (meshyStation) Ring(root, 1.7f, cloth, 0.08f);
            }
            if (actor.selection == null)
            {
                actor.selection = Ring(root, kind == "node" ? 1.5f : 2.6f, team, 0.09f).gameObject;
                actor.selection.SetActive(false);
            }
            actor.ConfigureFootprint();return actor;
        }
        private static Color CultureRoof(string culture) => culture == "japanese" ? new Color(.23f, .31f, .47f) : culture == "chinese" ? new Color(.22f, .46f, .35f) : culture == "norse" ? new Color(.24f, .31f, .29f) : culture == "egyptian" ? new Color(.72f, .58f, .28f) : new Color(.62f, .28f, .18f);
        private void Finding(Transform root, string variant, Color team)
        {
            string[] parts = (variant ?? "settlement-greek").Split('-');
            string category = parts[0], culture = parts.Length > 1 ? parts[1] : "greek";
            Color roof = CultureRoof(culture);
            if (category == "cavern" && UseMeshyMapLandmarks && ImportedPbrCandidate(root, "CavernMouth", 2.8f)) return;
            if (category == "ruin" && UseMeshyMapLandmarks
                && (ImportedPbrCandidate(root, "RuinColumnPair", 2.4f) || ImportedPbrCandidate(root, "BrokenArchFragment", 2.2f))) return;
            if (category != "cavern" && category != "ruin")
            {
                bool hut = UseMeshyMapLandmarks && ImportedPbrCandidate(root, "SettlementHut", 2.2f);
                if (!hut)
                {
                    Box(root, 0, 0.45f, 0, 1.8f, 0.9f, 1.4f, new Color(.45f, .32f, .18f));
                    Box(root, 0, 1.05f, 0, 2.2f, 0.28f, 1.7f, roof);
                    Box(root, 0, 0.4f, 0.72f, 0.35f, 0.55f, 0.08f, darkStone);
                    Pillar(root, 0.7f, 1.15f, 0, 0.06f, 0.7f, bronze);
                    Ball(root, 0.7f, 1.55f, 0, 0.12f, 0.12f, 0.12f, team);
                }
                // Fence + trade jars on the hut rim only — not the clickable center.
                SettlementTradeAccents(root);
                return;
            }
            if (category == "cavern")
            {
                Box(root, 0, 0.7f, 0, 2.4f, 1.4f, 1.6f, darkStone);
                Box(root, 0, 0.55f, 0.35f, 0.9f, 0.8f, 0.4f, new Color(.05f, .06f, .08f));
                Pillar(root, -0.7f, 0.8f, 0.7f, 0.18f, 1.6f, stone);
                Pillar(root, 0.7f, 0.8f, 0.7f, 0.18f, 1.6f, stone);
                Ball(root, 0.9f, 1.3f, 0.8f, 0.16f, 0.16f, 0.16f, bronze);
            }
            else if (category == "ruin")
            {
                Box(root, 0, 0.12f, 0, 2.8f, 0.24f, 2.2f, stone);
                Pillar(root, -0.8f, 0.9f, 0.4f, 0.28f, 1.5f, stone);
                Pillar(root, 0.7f, 0.55f, -0.3f, 0.24f, 0.8f, darkStone);
                Box(root, 0.2f, 0.2f, 0.8f, 1.4f, 0.18f, 0.4f, roof);
                Ball(root, -0.8f, 1.75f, 0.4f, 0.18f, 0.12f, 0.18f, bronze);
            }
        }
        /// <summary>
        /// When true, Greek world-map cities load the Meshy GreekWorldMapCity PBR candidate
        /// instead of GreekCitadel1. Live gameplay keeps the Citadel marker unless a review
        /// build sets this flag.
        /// </summary>
        public static bool ReviewGreekWorldMapCity;
        /// <summary>
        /// When true (default), map camp/fort/beacon landmarks prefer staged Meshy PBR kits
        /// and fall back to procedural art. Review captures toggle this for before/after.
        /// </summary>
        public static bool UseMeshyMapLandmarks = true;
        // Forsaken are mobile patrols. A rigid shelter rotated and travelled with the
        // unit animation and crowded nearby beacons; keep the original troop visual.
        public static bool UseMeshyForsakenShelter = false;
        public static bool UseMeshyResourceNodes = true;
        /// <summary>TwistingOak through EnvironmentModel OakTree (before RealmOak). Review may disable on clipping/perf regression.</summary>
        public static bool UseMeshyTwistingOak = true;
        /// <summary>LimestoneRockCluster through EnvironmentModel BorderRock (before Sculpt). Default off after scenery review rock-only tris ~1.82× fallback field.</summary>
        public static bool UseMeshyLimestoneRocks = false;
        private void City(Transform root, string culture, Color team)
        {
            string title = string.IsNullOrEmpty(culture) ? "Greek" : char.ToUpperInvariant(culture[0]) + culture.Substring(1);
            if (culture == "greek" && ReviewGreekWorldMapCity && ImportedPbrCandidate(root, "GreekWorldMapCity"))
            { ShowcaseDistrict(root, "citadel", culture, 1, team); return; }
            if (Imported(root, culture=="greek"?"GreekCitadel1":"City" + title, team, culture)) {ShowcaseDistrict(root,"citadel",culture,1,team);return;}
            // Timber Road illustrated citadel replaces procedural Temple geometry for Greek cities.
            // Skip ShowcaseDistrict so painted stairs/gate are not covered by procedural porticos.
            if (TimberRoadPresentation.Enabled && (culture == "greek" || string.IsNullOrEmpty(culture))
                && TimberRoadSprites.Available(TimberRoadSprites.GreekCitadel))
            {
                TimberRoadSprites.Place(root, TimberRoadSprites.GreekCitadel, Vector3.zero, 7.4f, 0f, 2.4f);
                // Thin apron so selection rings still read against meadow.
                Box(root, 0f, 0.02f, -1.6f, 2.6f, 0.04f, 1.1f, TimberRoadPresentation.ApronEarth);
                return;
            }
            if (culture == "greek" || string.IsNullOrEmpty(culture)) { Temple(root, team, false); return; }
            Box(root, 0, 0.12f, 0, 4, 0.24f, 3.5f, darkStone);
            if (culture == "egyptian")
            {
                for (int i = 0; i < 5; i++) Box(root, 0.6f, 0.35f + i * 0.42f, 0.45f, 2.7f - i * 0.48f, 0.42f, 2.7f - i * 0.48f, stone);
                for (int side = -1; side <= 1; side += 2) { Box(root, side * 1.15f, 1, -1, 0.8f, 1.8f, 0.7f, stone); Box(root, side * 1.15f, 1, -1.38f, 0.25f, 1.3f, 0.05f, team); }
            }
            else if (culture == "norse")
            {
                Box(root, 0, 0.95f, 0, 2.7f, 1.6f, 2.5f, timber); Roof(root, 2.1f, 3.5f, 3.2f, darkStone);
                for (int i = -1; i <= 1; i += 2) { Pillar(root, i * 1.35f, 1.1f, -1.25f, 0.25f, 2, bronze); Box(root, i * 0.8f, 1.2f, -1.28f, 0.45f, 0.9f, 0.08f, team); }
            }
            else
            {
                int tiers = culture == "japanese" ? 3 : 2;
                for (int i = 0; i < tiers; i++)
                {
                    float width = 3.3f - i * 0.65f, y = 0.8f + i * 0.95f;
                    Box(root, 0, y, 0, width - 0.5f, 0.95f, width - 0.5f, culture == "japanese" ? stone : new Color(0.47f, 0.16f, 0.13f));
                    Roof(root, y + 0.68f, width + 0.35f, width + 0.2f, culture == "japanese" ? darkStone : bronze);
                    Box(root, 0, y, -width / 2 + 0.23f, 0.6f, 0.7f, 0.05f, team);
                }
            }
        }
        private Transform Pivot(Transform parent, string name, Vector3 at)
        {
            var pivot = new GameObject(name).transform; pivot.SetParent(parent, false); pivot.localPosition = at; return pivot;
        }
        private WorldActorAnimation.Rig Soldier(Transform root, Vector3 offset, Color team, string culture, WorldActorAnimation actor, string type, bool commander = false)
        {
            var unit = Pivot(root, commander ? "Commander" : type + " formation proxy", offset);
            var rig = new WorldActorAnimation.Rig { root = unit, formationRole=type=="archers"?"Archer":type=="cavalry"?"Cavalry":"Infantry", ranged = type == "archers", mounted = type == "cavalry", commander = commander };
            actor.rigs.Add(rig); if (!commander) actor.soldiers.Add(unit.gameObject);
            rig.bodyRest = Vector3.up * (rig.mounted ? 0.65f : 0);
            rig.body = Pivot(unit, "Breathing torso", rig.bodyRest);
            Box(rig.body, 0, 0.88f, 0, 0.42f, 0.55f, 0.32f, team);
            Ball(rig.body, 0, 1.38f, 0, 0.39f, 0.42f, 0.38f, stone);
            Ball(rig.body, 0, 1.55f, 0, 0.43f, 0.22f, 0.42f, type == "archers" ? team * 0.5f : culture == "norse" ? darkStone : bronze);
            Box(rig.body, 0, 1.33f, 0.18f, 0.22f, 0.07f, 0.05f, timber);
            rig.leftLeg = Pivot(rig.body, "Left hip", new Vector3(-0.13f, 0.62f, 0));
            rig.rightLeg = Pivot(rig.body, "Right hip", new Vector3(0.13f, 0.62f, 0));
            Box(rig.leftLeg, 0, -0.29f, 0, 0.15f, 0.58f, 0.17f, darkStone);
            Box(rig.rightLeg, 0, -0.29f, 0, 0.15f, 0.58f, 0.17f, darkStone);
            rig.weapon = Pivot(rig.body, "Weapon shoulder", new Vector3(0.3f, 1.08f, 0));
            rig.offhand = Pivot(rig.body, "Offhand shoulder", new Vector3(-0.3f, 1.08f, 0));
            Box(rig.weapon, 0, -0.22f, 0, 0.15f, 0.45f, 0.17f, bronze);
            Box(rig.offhand, 0, -0.22f, 0, 0.15f, 0.45f, 0.17f, bronze);
            if (rig.ranged)
            {
                var bow = Pivot(rig.offhand, "Bow", new Vector3(0, -0.3f, 0.24f));
                for (int i = -1; i <= 1; i += 2)
                { var limb = Box(bow, 0, i * 0.24f, 0, 0.06f, 0.55f, 0.06f, timber); limb.localRotation = Quaternion.Euler(i * 25, 0, 0); }
                Box(bow, 0, 0, -0.11f, 0.025f, 0.95f, 0.025f, stone);
                Box(rig.body, 0.15f, 0.95f, -0.23f, 0.22f, 0.6f, 0.2f, timber);
            }
            else
            {
                Box(rig.weapon, 0, 0.15f, 0.16f, 0.06f, 1.5f, 0.06f, timber);
                Box(rig.weapon, 0, 0.94f, 0.16f, 0.11f, 0.27f, 0.08f, stone);
                if (culture == "greek") GreekShield(rig.offhand);
                else { var shield = Pillar(rig.offhand, 0, -0.13f, 0.11f, 0.51f, 0.12f, bronze); shield.localRotation = Quaternion.Euler(90, 0, 0); }
            }
            if (culture == "greek") GreekKit(rig, type);
            if (commander)
            {
                unit.localScale = Vector3.one * 1.25f;
                rig.cloak = Pivot(rig.body, "Commander's cloak", new Vector3(0, 1.14f, -0.2f));
                Box(rig.cloak, 0, -0.38f, -0.05f, 0.66f, 0.8f, 0.07f, team * 0.6f);
            }
            if (rig.mounted)
            {
                Ball(unit, 0, 0.8f, 0, 0.6f, 0.65f, 1.3f, timber);
                Ball(unit, 0, 1.18f, 0.55f, 0.35f, 0.7f, 0.45f, timber);
                Ball(unit, 0, 1.5f, 0.75f, 0.38f, 0.34f, 0.7f, timber);
                for (int i = 0; i < 4; i++)
                {
                    var hip = Pivot(unit, "Horse hip", new Vector3(i % 2 == 0 ? -0.23f : 0.23f, 0.65f, i < 2 ? -0.42f : 0.42f));
                    Box(hip, 0, -0.32f, 0, 0.13f, 0.65f, 0.14f, timber); rig.horseLegs.Add(hip);
                }
            }
            return rig;
        }
        private void Commander(Transform root, string id, Color team, WorldActorAnimation actor)
        {
            bool bow = id == "scout" || id == "atalanta";
            Color cloth = id == "rune-seer" ? new Color(0.4f, 0.63f, 0.78f) : id == "warden" || bow ? new Color(0.25f, 0.42f, 0.25f) : id == "mulan" || id == "tomoe" || id == "wukong" ? new Color(0.6f, 0.16f, 0.12f) : team;
            string culture = id == "mulan" || id == "wukong" ? "chinese" : id == "tomoe" ? "japanese" : id == "rune-seer" || id == "sigurd" ? "norse" : id == "horus-champion" ? "egyptian" : "greek";
            var rig = Soldier(root, new Vector3(0, 0, 0.9f), cloth, culture, actor, bow ? "archers" : "infantry", true);
            rig.root.name = "Commander · " + id;
            if (id == "rune-seer" || id == "horus-champion")
                Ball(rig.weapon, 0, 1.18f, 0.16f, 0.26f, 0.26f, 0.26f, new Color(0.5f, 0.85f, 1));
            if (id == "heracles" || id == "sigurd")
            {
                Ball(rig.body, -0.27f, 1.14f, 0, 0.42f, 0.35f, 0.45f, id == "heracles" ? bronze : stone);
                Ball(rig.body, 0.27f, 1.14f, 0, 0.42f, 0.35f, 0.45f, id == "heracles" ? bronze : stone);
                Box(rig.weapon, 0, 0.8f, 0.16f, id == "heracles" ? 0.3f : 0.17f, 0.55f, 0.15f, id == "heracles" ? timber : stone);
            }
            if (id == "horus-champion")
                for (int side = -1; side <= 1; side += 2) Box(rig.body, side * 0.26f, 1.49f, -0.02f, 0.16f, 0.6f, 0.2f, bronze);
            if (id == "wukong")
            {
                Ball(rig.body, -0.24f, 1.4f, 0, 0.16f, 0.2f, 0.16f, bronze); Ball(rig.body, 0.24f, 1.4f, 0, 0.16f, 0.2f, 0.16f, bronze);
                var tail = Box(rig.body, 0.23f, 0.55f, -0.5f, 0.1f, 0.1f, 0.7f, bronze); tail.localRotation = Quaternion.Euler(-25, 25, 0);
                Box(rig.weapon, 0, 0.3f, 0.16f, 0.09f, 2.1f, 0.09f, bronze);
            }
            if (id == "captain" || id == "mulan" || id == "tomoe") Box(rig.body, 0, 1.77f, -0.04f, 0.14f, 0.34f, 0.4f, cloth);
        }
        private void Beast(Transform root, Vector3 offset, string culture, Color team, WorldActorAnimation actor = null)
        {
            var beast = new GameObject("Mythic · " + culture).transform; beast.SetParent(root, false); beast.localPosition = offset;
            var bodyRoot = Pivot(beast, "Creature torso", Vector3.zero);
            var rig = new WorldActorAnimation.Rig { root = beast, body = bodyRoot, bodyRest = Vector3.zero, formationRole="Mythic" };
            if (actor != null){actor.rigs.Add(rig);actor.soldiers.Add(beast.gameObject);}
            bool quadruped = culture == "egyptian" || culture == "chinese";
            Color body = culture == "norse" ? new Color(0.52f, 0.73f, 0.79f) : culture == "chinese" ? new Color(0.26f, 0.59f, 0.49f) : culture == "japanese" ? new Color(0.28f, 0.29f, 0.37f) : new Color(0.52f, 0.35f, 0.22f);
            Ball(bodyRoot, 0, 1, 0, 0.95f, quadruped ? 0.85f : 1.5f, quadruped ? 1.65f : 0.85f, body);
            Ball(bodyRoot, 0, quadruped ? 1.55f : 2, quadruped ? 0.65f : 0, 0.7f, 0.7f, 0.7f, body);
            for (int i = -1; i <= 1; i += 2)
            {
                var hip = Pivot(beast, "Creature hip", new Vector3(i * 0.32f, 0.7f, quadruped ? 0.5f : 0));
                Box(hip, 0, -0.35f, 0, 0.25f, 0.7f, 0.28f, body);
                if (quadruped)
                {
                    rig.horseLegs.Add(hip);
                    var back = Pivot(beast, "Creature rear hip", new Vector3(i * 0.32f, 0.7f, -0.5f));
                    Box(back, 0, -0.35f, 0, 0.25f, 0.7f, 0.28f, body); rig.horseLegs.Add(back);
                }
                else if (i < 0) rig.leftLeg = hip; else rig.rightLeg = hip;
                if (culture == "chinese") { var horn = Box(bodyRoot, i * 0.42f, quadruped ? 2 : 2.4f, quadruped ? 0.65f : 0, 0.15f, 0.65f, 0.15f, bronze); horn.localRotation = Quaternion.Euler(0, 0, -i * 28); }
                if (culture == "japanese" || culture == "egyptian") { var wing = Box(bodyRoot, i * 0.75f, 1.55f, -0.15f, 1.15f, 0.14f, 0.85f, team); wing.localRotation = Quaternion.Euler(0, i * 18, i * 30); rig.wings.Add(wing); rig.wingRest.Add(wing.localRotation); }
            }
            if (culture == "norse") { rig.weapon = Pivot(bodyRoot, "Giant club shoulder", new Vector3(0.72f, 1.4f, 0)); Box(rig.weapon, 0, -0.2f, 0, 0.2f, 2, 0.2f, timber); Ball(rig.weapon, 0, 0.7f, 0, 0.7f, 0.7f, 0.7f, darkStone); }
            if (culture == "greek") MinotaurKit(bodyRoot, rig);
            if (culture == "egyptian") Box(bodyRoot, 0, 1.95f, 0.65f, 0.85f, 0.25f, 0.65f, bronze);
        }
        public void Dispose() { foreach (var mesh in authoredMeshes) Object.Destroy(mesh); authoredMeshes.Clear(); equipmentMeshes.Clear();showcaseMeshes.Clear();DisposeCraft(); foreach (var material in materials.Values) Object.Destroy(material); materials.Clear(); foreach (var material in pbrCandidateMaterials.Values) Object.Destroy(material); pbrCandidateMaterials.Clear(); }
    }
}
