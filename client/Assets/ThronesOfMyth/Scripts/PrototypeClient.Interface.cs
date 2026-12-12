using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThronesOfMyth
{
    public sealed partial class PrototypeClient
    {
        private InterfacePage interfacePage;
        private MythInterfaceTheme theme;
        private float interfaceScalePreference = 1, toastUntil, lastSnapshotAt;
        private bool compactHud, labelsEnabled = true, advancedConnection, reducedMotion, selectionDockCollapsed;
        private string previousToast = "";
        private Vector2 contentScroll, rosterScroll, kingdomEntryScroll;
        private int heroFilter;
        private bool onlyOwnedHeroes;
        private string heroSearch = "";
        private float InterfaceScale => ReferenceHudLayout.Scale(Screen.width,Screen.height)*interfaceScalePreference;
        private float ViewWidth => Screen.width / Mathf.Max(0.01f, InterfaceScale);
        private float ViewHeight => Screen.height / Mathf.Max(0.01f, InterfaceScale);
        private float SafeL{get{HudSafeArea.Insets(InterfaceScale,out var l,out _,out _,out _);return l;}}
        private float SafeR{get{HudSafeArea.Insets(InterfaceScale,out _,out var r,out _,out _);return r;}}
        private float SafeT{get{HudSafeArea.Insets(InterfaceScale,out _,out _,out var t,out _);return t;}}
        private float SafeB{get{HudSafeArea.Insets(InterfaceScale,out _,out _,out _,out var b);return b;}}
        private float ContentLeft=>SafeL+8;
        private float ContentRight=>ViewWidth-SafeR-8;
        private float ContentTop=>SafeT+8;
        private float ContentBottom=>ViewHeight-SafeB-8;
        private Rect WindowRect => new Rect((ViewWidth - Mathf.Min(1320, ViewWidth - 72)) / 2, 112, Mathf.Min(1320, ViewWidth - 72), ViewHeight - 204);
        private Rect U(UiRect r)=>new Rect(r.X,r.Y,r.W,r.H);
        private Rect MinimapRect => U(InterfaceLayout.Minimap(ViewWidth,ViewHeight));
        private bool PassContext => world!=null&&!string.IsNullOrEmpty(selectedId)&&KnownSite(selectedId)?.kind=="gate";
        private bool MarchDeployed => ActiveArmy!=null&&ActiveArmy.deployed;
        private bool SelectionForcedClosed => !InterfaceLayout.SelectionFits(ViewWidth,ViewHeight,PassContext,false,MarchDeployed);
        private bool SelectionCollapsed => selectionDockCollapsed||SelectionForcedClosed;
        private void SelectionChrome(out Rect selection,out Rect orders)
        {
            InterfaceLayout.Dock(ViewWidth,ViewHeight,PassContext,SelectionCollapsed,MarchDeployed,out var card,out var bar);
            selection=new Rect(card.X,card.Y,card.W,card.H);orders=new Rect(bar.X,bar.Y,bar.W,bar.H);
            // Keep selection/orders clear of the camera cutout and above the thumb City/Search cluster.
            selection.x=Mathf.Min(ContentRight-selection.width,ViewWidth-selection.width-100-SafeR);
            selection.x=Mathf.Max(ContentLeft,selection.x);
            selection.y=Mathf.Min(ContentBottom-selection.height-100,ViewHeight-selection.height-118-SafeB);
            selection.y=Mathf.Max(ContentTop,selection.y);
            orders.x=selection.x;orders.y=Mathf.Max(ContentTop,selection.y-orders.height-6);
        }
        private Rect ContextRect { get { SelectionChrome(out var selection,out _); return selection; } }
        private bool QuestTall
        {
            get
            {
                var task=NextTask(CurrentChapter);
                return Opening!=null||FirstSessionGuide.ShowCampaignHandoff(me)||task?.guide=="gather"||task?.canClaim==true;
            }
        }
        private Rect QuestRect => U(InterfaceLayout.QuestCard(QuestTall));
        private Rect ActivityRect => U(InterfaceLayout.ActivityRect);
        private Rect CityShortcutRect => new Rect(InterfaceLayout.ChromeX,ViewHeight-InterfaceLayout.FloorControlsH+4,124,44);
        private Rect ZoomControlsRect => new Rect(CityShortcutRect.xMax+8,CityShortcutRect.y,92,44);
        private Rect NotificationRect => interfacePage==InterfacePage.World||LoadingActive||pendingOrder!=null?new Rect(Mathf.Max(ContentLeft,(ViewWidth-520)/2),Mathf.Max(ContentTop,InterfaceLayout.HudHeight+4+SafeT),Mathf.Min(520,ContentRight-ContentLeft),72):new Rect(WindowRect.x+24,WindowRect.yMax-42,Mathf.Min(640,WindowRect.width-48),34);
        private int VisibleMarchRows => InterfaceLayout.VisibleMarchRows(me?.marchSlots??0,OwnMarches().Count);
        private bool ShowLockedMarchSummary => InterfaceLayout.ShowLockedSummary(me?.marchSlots??0);
        private float WorldToolTop => InterfaceLayout.ToolTop(ViewWidth,VisibleMarchRows,ShowLockedMarchSummary);
        private Rect MarchRail => U(InterfaceLayout.RightRail(ViewWidth,ViewHeight));
        private Rect WorldToolTabsRect => U(InterfaceLayout.ToolTabs(ViewWidth,WorldToolTop));
        private Rect WorldToolBodyRect => U(InterfaceLayout.ToolBody(ViewWidth,ViewHeight,WorldToolTop));
        private Rect ForsakenSearchRect => WorldToolBodyRect;
        private int worldToolTab; // 0 Sites · 1 Forsaken
        private int seenForsakenSearch = -1;
        private string hoveredTooltip="";
        private readonly TooltipSession tooltips=new TooltipSession();
        private bool NotificationVisible => processing||(!string.IsNullOrEmpty(status)&&status!=previousToast)||pendingOrder!=null||Time.unscaledTime<toastUntil||Time.unscaledTime-lastSnapshotAt>6||!string.IsNullOrEmpty(world?.persistence?.error)||placeBeacon;
        private List<ArmyData> OwnMarches()
        {
            var list = new List<ArmyData>();
            if (world != null) foreach (var march in world.armies) if (march.ownerId == playerId) list.Add(march);
            return list;
        }
        private void InitializeInterface()
        {
            interfaceScalePreference = Mathf.Clamp(PlayerPrefs.GetFloat("ThronesOfMyth.uiScale", 1), 0.85f, 1.15f);
            reducedMotion = PlayerPrefs.GetInt("ThronesOfMyth.reducedMotion", 0) == 1;
            labelsEnabled = PlayerPrefs.GetInt("ThronesOfMyth.labels", 1) == 1;
            openingEnabled=PlayerPrefs.GetInt("ThronesOfMyth.openingGuidance",1)==1;
        }
        private void OpenInterface(InterfacePage page)
        {
            hoveredTooltip="";tooltips.Reset();placeBeacon = false; CancelScoutAim();
            if(page==InterfacePage.City){if(interfacePage==InterfacePage.City&&cityExperience.TargetCity)ExitCity();else BeginCity();}
            else if(page==InterfacePage.World){if(cityExperience.BlocksWorld)ExitCity();else interfacePage=InterfacePage.World;}
            else interfacePage=interfacePage==page?(cityExperience.TargetCity?InterfacePage.City:InterfacePage.World):page;
            pageOpenedAt=Time.unscaledTime;
            contentScroll = Vector2.zero; rosterScroll = Vector2.zero;
            GUIUtility.keyboardControl = 0;
            if (interfacePage == InterfacePage.World) PlayerPrefs.Save();
        }
        private void CloseInterface()
        {
            if(ReferenceBack())return;
            if(referenceSearchOpen){referenceSearchOpen=false;return;}
            if(referenceMenu){referenceMenu=false;return;}
            if(referenceMapList){referenceMapList=false;return;}
            if(referenceResources){referenceResources=false;return;}
            if(referenceCityDetails){referenceCityDetails=false;return;}
            hoveredTooltip="";tooltips.Reset();GUIUtility.keyboardControl = 0; CancelScoutAim();
            if(cityExperience.BlocksWorld){if(cityExperience.CloseDestination(interfacePage,!cityModelView)==InterfacePage.City){interfacePage=InterfacePage.City;cityModelView=true;}else ExitCity();return;}
            if (interfacePage != InterfacePage.World) { interfacePage = InterfacePage.World; PlayerPrefs.Save(); }
            else if (placeBeacon) placeBeacon = false;
            else { selectedId = ""; map.selectedId = ""; }
        }
        private bool InterfaceBlocksPoint(Vector3 screenPoint)
        {
            if (LoadingActive || cityExperience.BlocksWorld || string.IsNullOrEmpty(token) || interfacePage != InterfacePage.World) return true;
            var p = new Vector2(screenPoint.x / InterfaceScale, (Screen.height - screenPoint.y) / InterfaceScale);
            if(referenceDispatch!=0)return true;
            if(referenceExplore&&ReferenceExploreRect.Contains(p))return true;
            if(ReferenceHudHit(p))return true;
            if(ReferenceTarget&&ReferenceTargetRect.Contains(p))return true;
            if(NotificationVisible&&NotificationRect.Contains(p))return true;
            if(!string.IsNullOrEmpty(selectedId)&&ContextRect.Contains(p))return true;
            return ActiveArmy!=null&&ActiveArmy.deployed&&MarchOrdersRect.Contains(p);
        }
        private bool HandleInterfaceKeys()
        {
            if (interfacePage != InterfacePage.World) return false;
            if (Input.GetKeyDown(KeyCode.C)) { OpenInterface(InterfacePage.City); return true; }
            if (Input.GetKeyDown(KeyCode.K)) { OpenInterface(InterfacePage.Heroes); return true; }
            if (Input.GetKeyDown(KeyCode.L)) { OpenInterface(InterfacePage.Alliance); return true; }
            var own = OwnMarches();
            for (int i = 0; i < own.Count; i++)
                if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)))
                { activeMarchId = own[i].id; Select(own[i].id, "army"); cameraControl?.Focus(own[i].x, own[i].z); return true; }
            return false;
        }
        private bool HandleCommanderKeys()
        {
            if (interfacePage != InterfacePage.Heroes || GUI.GetNameOfFocusedControl() == "CommanderSearch") return false;
            if (Input.GetKeyDown(KeyCode.UpArrow)) { CycleCommander(-1); return true; }
            if (Input.GetKeyDown(KeyCode.DownArrow)) { CycleCommander(1); return true; }
            if (Input.GetKeyDown(KeyCode.LeftArrow)) { heroDetailTab = (heroDetailTab + 2) % 3; return true; }
            if (Input.GetKeyDown(KeyCode.RightArrow)) { heroDetailTab = (heroDetailTab + 1) % 3; return true; }
            return false;
        }
        private string OrderFeedback(GameCommand command)
        {
            switch (command.type)
            {
                case "scout-send": return "A scout is traveling. Surveyed ground stays on your map after the survey.";
                case "scout-redirect": return "Scout redirected. It does not need to return home first.";
                case "scout-recall": return "Scout recalled. It will return through the gate corridors.";
                case "scout-auto": return "Auto explore updated. Free scouts continue through reachable fog.";
                case "move": return "Your march is on its way.";
                case "rally-create": return "Rally assembly has begun. Allies can contribute a prepared march.";
                case "rally-join": return "Your march is moving to the rally assembly point.";
                case "rally-leave": case "garrison-leave": case "campaign-recall": return "Alliance assignment ended; surviving troops return in their own march.";
                case "garrison-join": return "Your march is on its way to reinforce the structure.";
                case "beacon-dismantle": return "The structure was dismantled. Check your territory connections.";
                case "attack-player": return "Your march is approaching the opposing army.";
                case "hospital-heal": return "The House of Renewal has begun treatment.";
                case "hospital-cancel": return "Treatment canceled; wounded units and resources returned.";
                case "chat-send": return "Message sent.";
                case "marker-place": case "marker-remove": return "Alliance marker updated.";
                case "alliance-leave": case "alliance-kick": case "alliance-promote": case "alliance-demote": case "alliance-transfer": return "Alliance membership updated.";
                case "attack": return "Your march advances into battle.";
                case "gather": return "Your march is heading to gather resources.";
                case "return": return "Your march is returning home.";
                case "stop": return "Your march awaits new orders.";
                case "building-upgrade": case "upgrade": return "Your builders have begun their work.";
                case "train": case "recruit": return "Recruitment has begun. New units will await you in city reserves.";
                case "cancel-job": return "Work canceled. Resources returned to your treasury.";
                case "reinforce": return "Your march has received its reinforcements.";
                case "configure-march": return "Your formation is ready. Select a destination on the map.";
                case "deploy-march": return "March assembled. Select a deposit or destination to depart.";
                case "form-and-send": return "March formed and departing.";
                case "disband-march": return "Your troops have returned to city reserves.";
                case "research": return "The Athenaeum has begun its studies.";
                case "summon": return "The Oracle has heard your invocation.";
                case "temple-offering": return "The Temple has granted your offering.";
                case "premium-sigil": return "An Oracle Sigil has been added to your collection.";
                case "resource-transfer": return "Alliance delivery confirmed. Details are in Reports.";
                case "recruit-shards": return HeroName(command.targetId) + " has joined your cause.";
                case "commander": return "Your commander is ready to lead the selected march.";
                case "mentor-commander": return "Your commander has gained experience.";
                case "promote-commander": return "Your commander has earned a new star.";
                case "upgrade-skill": return "Your commander's skill has grown stronger.";
                case "talent-raise": return "The talent has been learned.";
                case "talent-respec": return "Talents cleared. Mana was spent and the points returned.";
                case "upgrade-commander": return "Your commander has ascended.";
                case "kingdom-claim": return "Kingdom milestone reward claimed.";
                case "daily-claim": return "Daily task reward claimed. Your activity points have increased.";
                case "activity-chest": return "Activity chest opened. Its rewards are now in your city.";
                case "alliance-goal-claim": return "Your weekly alliance reward has been claimed.";
                case "event-claim": return "Event reward claimed.";
                case "journey-claim": return "Objective reward claimed. Your campaign progress is saved.";
                case "chapter-claim": return "Chapter reward claimed. Your chronicle has advanced.";
                case "quest": return "Chapter rewards have been claimed.";
                case "craft": return "The Forge of Dawn has begun its work.";
                case "equip-relic": case "unequip-relic": return "Your march's relic loadout has been updated.";
                case "alliance-create": case "alliance-join": return "Your oath has been sworn.";
                case "alliance-invite": return "Invitation sent.";
                case "alliance-revoke-invite": return "Invitation withdrawn.";
                case "alliance-help": return "Your aid has reached your ally.";
                case "diplomacy-propose": return "Non-aggression proposal sent.";
                case "diplomacy-accept": return "Non-aggression pact is now active.";
                case "diplomacy-decline": return "The proposal was declined.";
                case "diplomacy-withdraw": return "The proposal was withdrawn.";
                case "diplomacy-terminate": return "The non-aggression pact has ended.";
                case "coalition-create": return "Coalition founded.";
                case "coalition-invite": return "Coalition invitation sent.";
                case "coalition-accept": return "Your alliance joined the coalition.";
                case "coalition-decline": return "The coalition invitation was declined.";
                case "coalition-withdraw": return "The coalition invitation was withdrawn.";
                case "coalition-leave": return "Your alliance left the coalition.";
                case "coalition-disband": return "The coalition has been disbanded.";
                case "season-milestone": return "Season milestone claimed.";
                case "season-reward": return "Season reward claimed.";
                case "flag": return "An Oath Beacon extends your alliance's reach.";
                case "capture": return "Your march advances to hold the sacred site.";
                case "trade": return "The exchange is complete.";
                case "promote": return "Your reserves have begun veteran training.";
                case "inventory-supplies": return "Founding supplies added to your inventory.";
                case "inventory-use": return "Your selected supplies have been used.";
                case "forsaken-search": return "Forsaken search updated.";
                default: return "Your orders have been received.";
            }
        }
        private readonly MarchJourneyCache marchStatus=new MarchJourneyCache();
        private void RenderStrategyInterface()
        {
            if (theme == null)
            {
                theme = new MythInterfaceTheme(GUI.skin);
                titleStyle = theme.Title; sectionStyle = theme.Heading; noteStyle = theme.Body;
            }
            var skinBefore = GUI.skin; var matrixBefore = GUI.matrix; var colorBefore = GUI.color;
            GUI.skin = theme.Skin;
            marchStatus.Begin(world);theme.BeginTooltips();theme.ReducedMotion = reducedMotion;theme.ApplyScale(InterfaceScale);
            cityDiorama?.SetVisible(cityExperience.BlocksWorld && !LoadingActive && me!=null,cityExperience.Blend);
            commanderPreview?.SetVisible(interfacePage == InterfacePage.Heroes && !LoadingActive && showCommanderModel);
            if(captainPresentation!=null)
            {
                var heroes=world?.commanders;
                var selected=heroes!=null&&heroes.Length>0?Array.Find(heroes,hero=>hero.id==inspectedHeroId)??heroes[0]:null;
                captainPresentation.SetVisible(interfacePage==InterfacePage.Heroes&&!LoadingActive&&!showCommanderModel&&!preferCaptainStudy&&selected?.id=="captain");
            }
            if (map != null) map.reducedMotion = reducedMotion;
            if(cameraControl!=null)cameraControl.reducedMotion=reducedMotion;
            if (WorldV2Presentation.Enabled && WorldV2Presentation.HudHidden && !LoadingActive && !string.IsNullOrEmpty(token))
            {
                GUI.color = colorBefore; GUI.matrix = matrixBefore; GUI.skin = skinBefore;
                return;
            }
            if (!LoadingActive && world != null && interfacePage == InterfacePage.World && !cityExperience.BlocksWorld) { DrawMarchRoute(); map.labelScale = InterfaceScale; if (labelsEnabled) map.DrawLabels(Camera.main,theme); }
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(InterfaceScale, InterfaceScale, 1));
            GUI.color = Color.white;
            if (LoadingActive) RenderLoadingScreen();
            else if (string.IsNullOrEmpty(token)) { if(accountEntryOpen) RenderAccountEntry(); else RenderKingdomEntry(); }
            else
            {
                DrawCityScene();
                DrawReferenceTop();
                if (me != null)
                {
                    if (interfacePage == InterfacePage.City && cityModelView && !me.IsReferenceQa) DrawReferenceCityActions();
                    else if (interfacePage == InterfacePage.World && !cityExperience.BlocksWorld)
                    {
                        if(referenceDispatch==0&&!referenceSearchOpen&&!chooseScoutDestination){if(ReferenceTarget)DrawReferenceTarget();else DrawContextActions();DrawMarchOrders();}
                    }
                    else if(interfacePage==InterfacePage.Formation&&referenceDispatch==2)DrawReferenceFormation();
                    else if(interfacePage==InterfacePage.Campaign)DrawReferenceQuestWindow();
                    else if(interfacePage!=InterfacePage.World)DrawInterfaceWindow();
                    if(referenceDispatch==1)DrawReferenceDispatch();
                    else if(referenceDispatch==0&&!referenceExplore&&(interfacePage==InterfacePage.World||interfacePage==InterfacePage.City)){if(!referenceSearchOpen)DrawReferenceQuests();DrawReferenceUtilities();}
                    if(referenceExplore&&interfacePage==InterfacePage.World)DrawReferenceExplore();
                    DrawReferenceResourcePanel();
                    DrawInterfaceToast();
                    if(me.IsReferenceQa)theme.OneLine(new Rect(270,84,ViewWidth-290,26),"EXPERIMENTAL / TEST DATA · City QA only · Military interoperability BLOCKED",theme.Eyebrow);
                }
                else theme.Text(new Rect(ViewWidth / 2 - 180, ViewHeight / 2, 360, 50), "Entering your kingdom…", theme.Center);
            }
            if(Event.current.type==EventType.Repaint)hoveredTooltip=tooltips.Observe((int)interfacePage+(cityExperience.TargetCity?100:0),theme.TooltipCandidate,Time.unscaledTime);
            if (!string.IsNullOrEmpty(hoveredTooltip))
            {
                var point = Event.current.mousePosition;
                float tipHeight = Mathf.Clamp(theme.Small.CalcHeight(new GUIContent(hoveredTooltip), 274) + 18, 42, Mathf.Min(320,ViewHeight*.4f));
                var tip = new Rect(Mathf.Clamp(point.x + 16, 8, ViewWidth - 306), Mathf.Clamp(point.y + 18, 8, ViewHeight - tipHeight - 8), 298, tipHeight);
                theme.Panel(tip); theme.Text(new Rect(tip.x + 12, tip.y + 8, tip.width - 24, tip.height - 16), hoveredTooltip, theme.Small);
            }
            GUI.color = colorBefore; GUI.matrix = matrixBefore; GUI.skin = skinBefore;
        }
        private void RenderKingdomEntry()
        {
            theme.Backdrop(new Rect(0, 0, ViewWidth, ViewHeight));
            MythInterfaceTheme.Fill(new Rect(0, 0, ViewWidth, ViewHeight), new Color(0.025f, 0.06f, 0.09f, 0.48f));
            float centerY = ViewHeight / 2;
            theme.Icon(new Rect(120, centerY - 245, 180, 180), "temple", MythInterfaceTheme.Gold);
            theme.Text(new Rect(120, centerY - 30, 620, 38), "THE GODS HAVE FALLEN SILENT", theme.Eyebrow);
            var brand = new GUIStyle(theme.Title) { fontSize = 58 };
            theme.Text(new Rect(116, centerY + 8, 650, 140), "THRONES\nOF MYTH", brand);
            theme.Text(new Rect(120, centerY + 170, 480, 100), "Raise a civilization. Command heroes and beasts.\nReclaim the thrones of the gods.", theme.Heading);
            float panelHeight=Mathf.Min(780,ViewHeight-SafeT-SafeB-48);
            var panel = new Rect(ViewWidth-SafeR-594, Mathf.Max(SafeT+24,centerY-panelHeight*.5f),514,panelHeight);
            theme.Panel(panel);
            GUILayout.BeginArea(new Rect(panel.x + 30, panel.y + 24, panel.width - 60, panel.height - 48));
            kingdomEntryScroll=GUILayout.BeginScrollView(kingdomEntryScroll);
            GUILayout.Label("YOUR LEGEND BEGINS", theme.Eyebrow);
            GUILayout.Label("Enter your kingdom", theme.Title);
            GUILayout.Space(12); GUILayout.Label("KINGDOM", theme.Eyebrow);
            if (kingdoms != null && kingdoms.Length > 0)
            {
                var names = new string[kingdoms.Length];
                for (int i = 0; i < kingdoms.Length; i++) names[i] = kingdoms[i].name;
                int next = GUILayout.SelectionGrid(kingdomIndex, names, 1, GUILayout.Height(Mathf.Min(120, 32 * kingdoms.Length)));
                if (next != kingdomIndex) ApplyKingdom(next);
                var card = kingdoms[kingdomIndex];
                GUILayout.Label(card.players + " / " + card.capacity + " cities · " + (card.join == "open" ? "Open for a new city" : "Closed to new cities") + " · " + (card.status == "ok" ? "Available" : "Degraded"), theme.Heading);
                if (!string.IsNullOrEmpty(card.description)) GUILayout.Label(card.description, theme.Small);
            }
            else GUILayout.Label(loadingKingdoms ? "Asking the server which kingdoms are open." : "This server did not publish a kingdom list. Entry uses the local kingdom.", theme.Small);
            if (GUILayout.Button(loadingKingdoms ? "Checking kingdoms…" : "Refresh kingdoms", theme.Tab, GUILayout.Height(28)) && !loadingKingdoms) StartCoroutine(LoadKingdoms());
            GUILayout.Space(12); GUILayout.Label("Commander name", theme.Small);
            playerName = GUILayout.TextField(playerName, 24, GUILayout.Height(44));
            GUILayout.Space(16); GUILayout.Label("CHOOSE YOUR CIVILIZATION", theme.Eyebrow);
            civilization = GUILayout.SelectionGrid(civilization, civilizationNames, 3, GUILayout.Height(90));
            if (!advancedConnection)
            {
                GUILayout.Space(10); GUILayout.Label(specialties[civilization], theme.Heading);
                GUILayout.Label("Civilizations share the same world and can join the same alliance.", theme.Body);
            }
            bool kingdomClosed = kingdoms != null && kingdoms.Length > kingdomIndex && kingdoms[kingdomIndex].join == "closed";
            GUILayout.Space(16); GUI.enabled = !joining && !loadingKingdoms && !string.IsNullOrWhiteSpace(playerName) && (!kingdomClosed || !string.IsNullOrEmpty(SavedSession()));
            if (GUILayout.Button(joining ? "Opening the gates…" : "Enter your kingdom", theme.Primary, GUILayout.Height(54))) StartCoroutine(Join());
            GUI.enabled = true;
            GUILayout.Label("This device resumes your city using its saved session.", theme.Small);
            if(GUILayout.Button("Sign in to a protected account",theme.Tab,GUILayout.Height(28))) { accountEntryOpen=true;accountRegistered=false; }
            GUILayout.Space(18); advancedConnection = GUILayout.Toggle(advancedConnection, "Connection settings");
            if (advancedConnection) { GUILayout.Label("Server address", theme.Small); serverUrl = GUILayout.TextField(serverUrl, 160, GUILayout.Height(30)); GUILayout.Label("Kingdom invitation code (private tests)", theme.Small); kingdomJoinCode = GUILayout.PasswordField(kingdomJoinCode, '*', 128, GUILayout.Height(30)); }
            if (status != previousToast || !string.IsNullOrEmpty(status)) GUILayout.Label(status, theme.Small);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            theme.Text(new Rect(120, ViewHeight - 55, 600, 25), "THRONES OF MYTH  ·  "+ReleaseIdentity.Label, theme.Eyebrow);
        }
        private static string ShortNumber(int value) => value >= 1000000 ? (value / 1000000f).ToString("0.##") + "M" : value >= 10000 ? (value / 1000f).ToString("0.#") + "K" : value.ToString("N0");
        private void DrawTopHud()
        {
            MythInterfaceTheme.Fill(new Rect(0,0,ViewWidth,InterfaceLayout.HudHeight),new Color(.025f,.055f,.075f,.78f));
            var profile=U(InterfaceLayout.ProfileRect);theme.Panel(profile);
            theme.Circle(new Rect(profile.x+8,profile.y+6,36,36),MythInterfaceTheme.Gold);theme.Circle(new Rect(profile.x+10,profile.y+8,32,32),new Color(.09f,.17f,.20f));theme.Icon(new Rect(profile.x+16,profile.y+14,20,20),"citadel",MythInterfaceTheme.Cream);
            theme.OneLine(new Rect(profile.x+52,profile.y+6,profile.width-60,20),me==null?"THRONES OF MYTH":me.name,theme.Heading);
            theme.OneLine(new Rect(profile.x+52,profile.y+26,profile.width-60,16),me==null?"Age of Fallen Gods":me.ageName+" · Citadel "+me.cityLevel,theme.Small);
            if(me!=null)
            {
                var strip=U(InterfaceLayout.ResourceStrip(ViewWidth));
                float cell=strip.width/resourceIds.Length;
                for(int i=0;i<resourceIds.Length;i++)
                {
                    var rect=new Rect(strip.x+i*cell,strip.y,cell-2,strip.height);
                    theme.Icon(new Rect(rect.x+2,rect.y+5,14,16),resourceIds[i],i==4?new Color(.70f,.60f,.95f):MythInterfaceTheme.Gold);
                    theme.OneLine(new Rect(rect.x+18,rect.y+4,rect.width-20,20),ShortNumber(ResourceValue(resourceIds[i])),theme.Number);
                    theme.Hint(rect,ResourceValue(resourceIds[i]).ToString("N0")+" "+resourceNames[i].ToLowerInvariant()+"\n"+InterfaceLayout.ResourceHint(resourceIds[i]));
                    if(GUI.Button(rect,GUIContent.none,GUIStyle.none))OpenInterface(i>=5?InterfacePage.Temple:InterfacePage.Market);
                }
            }
            DrawEnergyRibbon();
            bool stale=Time.unscaledTime-lastSnapshotAt>6;theme.Circle(new Rect(ViewWidth-132,26,7,7),stale?MythInterfaceTheme.Red:MythInterfaceTheme.Teal);
            theme.OneLine(new Rect(ViewWidth-120,18,72,22),stale?"Reconnecting":"Connected",theme.Small);
            if(theme.Button(new Rect(ViewWidth-42,16,28,30),"•••"))OpenInterface(InterfacePage.Settings);
        }
        private void DrawQuestHud()
        {
            if(theme.Button(new Rect(ActivityRect.x,ActivityRect.y,112,26),compactHud?"Activity +":"Activity −"))compactHud=!compactHud;
            var daily=world.activity?.daily;bool readyDaily=daily!=null&&(Array.Exists(daily.chests,c=>c.canClaim)||Array.Exists(daily.tasks,t=>t.canClaim));
            bool readyLogin=world.activity?.login?.canClaim==true;
            if(theme.Button(new Rect(ActivityRect.x+116,ActivityRect.y,ActivityRect.width-116,26),readyDaily?"Daily · Claim":readyLogin?"Login · Claim":"Daily · "+(daily==null?0:Mathf.Min(100,daily.points))+"/100",readyDaily||readyLogin)){if(!readyDaily&&readyLogin){activityTab=2;GuidePage(InterfacePage.Activity);}else OpenActivity();}
            if(compactHud)return;
            var r=QuestRect;theme.Panel(r);var chapter=CurrentChapter;var task=NextTask(chapter);
            bool ready=chapter!=null&&(chapter.canClaim||task!=null&&task.canClaim);var intro=ready?null:Opening;
            theme.OneLine(new Rect(r.x+10,r.y+6,r.width-20,16),intro!=null?"FIRST STEPS · "+intro.Number+" / 8":chapter==null?"CAMPAIGN COMPLETE":chapter.title,theme.Eyebrow);
            theme.OneLine(new Rect(r.x+10,r.y+24,r.width-20,22),intro!=null?intro.Title:task==null?chapter==null?"Write the next legend.":"Your chapter reward awaits.":task.title,theme.Heading);
            string hint=intro!=null?OpeningHint(intro):FirstSessionGuide.CampaignContinueHint(task,OwnMarches(),me?.reports);
            if(!string.IsNullOrEmpty(hint))theme.OneLine(new Rect(r.x+10,r.y+46,r.width-20,16),hint,theme.Small);
            var delivery=intro==null?FirstSessionGuide.DeliveryMarch(task,OwnMarches()):null;
            string action=ready?"Claim":intro!=null?OpeningQuestAction(intro):delivery!=null?(delivery.state=="Returning"?"Returning":"Recall"):task==null?"View":"Go";
            if(intro==null&&task!=null)theme.Bar(new Rect(r.x+10,r.yMax-44,r.width-20,4),task.progress/(float)Mathf.Max(1,task.goal),MythInterfaceTheme.Gold);
            if(theme.Button(new Rect(r.x+10,r.yMax-36,r.width-20,28),intro!=null?OpeningAction(intro):action,ready||intro!=null))
            {
                if(chapter!=null&&chapter.canClaim)Send("chapter-claim",chapter.id);
                else if(task!=null&&task.canClaim)Send("journey-claim",task.id);
                else if(intro!=null)GuideOpening(intro);else if(task!=null)GuideObjective(task);else GuidePage(InterfacePage.Campaign);
            }
            float y=r.yMax+8;
            foreach(var job in new[]{me.construction,me.secondConstruction,me.research})
            {
                if(!HasJob(job))continue;
                var row=new Rect(InterfaceLayout.ChromeX,y,InterfaceLayout.QuestWidth,40);theme.Panel(row,false,true);theme.Icon(new Rect(row.x+8,row.y+8,18,22),job.type=="research"?"research":"builders",MythInterfaceTheme.Gold);
                theme.OneLine(new Rect(row.x+34,row.y+4,row.width-80,16),JobName(job),theme.Small);
                theme.OneLine(new Rect(row.xMax-42,row.y+4,34,16),Mathf.CeilToInt(job.remaining)+"s",theme.Small);
                theme.Bar(new Rect(row.x+34,row.y+28,row.width-44,4),1-job.remaining/job.duration,MythInterfaceTheme.Teal);
                if(GUI.Button(row,GUIContent.none,GUIStyle.none))OpenInterface(job.type=="research"?InterfacePage.Research:InterfacePage.City);y+=44;
            }
        }
        private void DrawMarchHud()
        {
            var own=OwnMarches();
            var header=U(InterfaceLayout.MarchHeader(ViewWidth));
            theme.OneLine(header,MarchCopy.HudHeader(me.activeMarches,me.marchSlots),theme.Eyebrow);
            int rows=VisibleMarchRows;
            for(int i=0;i<rows;i++)
            {
                var r=U(InterfaceLayout.MarchSlot(ViewWidth,i));
                if(i<own.Count)
                {
                    var army=own[i];theme.Panel(r,army.id==ActiveArmy?.id);
                    var definition=Array.Find(world.commanders,h=>h.id==army.commanderId);
                    theme.Portrait(new Rect(r.x+6,r.y+8,30,30),army.commanderId,RarityColor(definition!=null?definition.color:""));
                    theme.OneLine(new Rect(r.x+42,r.y+4,r.width-50,16),HeroName(army.commanderId),theme.Small);
                    theme.OneLine(new Rect(r.x+42,r.y+20,r.width-50,14),army.deployed?ArmyPresentationState.Label(army):"Home formation",theme.Small);
                    theme.Bar(new Rect(r.x+42,r.yMax-10,r.width-50,3),(float)army.health/Mathf.Max(1,army.maxHealth),MythInterfaceTheme.Teal);
                    theme.Hint(r,marchStatus.Status(army)+"\nHP "+army.health+" / "+army.maxHealth);
                    if(GUI.Button(r,new GUIContent("","Select and focus "+HeroName(army.commanderId)),GUIStyle.none)){activeMarchId=army.id;if(!army.deployed)BeginFormation(true);else{Select(army.id,"army");FocusGameplay(army.x,army.z);}}
                }
                else
                {
                    theme.Panel(r,false,true);
                    theme.Icon(new Rect(r.x+10,r.y+12,18,20),"army",MythInterfaceTheme.Gold);
                    theme.OneLine(new Rect(r.x+38,r.y+8,r.width-46,16),"+ Form march",theme.Small);
                    theme.OneLine(new Rect(r.x+38,r.y+26,r.width-46,14),"Fresh formation",theme.Small);
                    if(GUI.Button(r,GUIContent.none,GUIStyle.none))BeginFormation(false);
                }
            }
            if(ShowLockedMarchSummary)
            {
                int locked=5-me.marchSlots;
                var summary=U(InterfaceLayout.LockedSummary(ViewWidth,rows));
                theme.Panel(summary,false,true);
                theme.Icon(new Rect(summary.x+10,summary.y+8,16,18),"lock",MythInterfaceTheme.Muted);
                theme.OneLine(new Rect(summary.x+34,summary.y+8,summary.width-42,20),locked+" locked · Age "+(me.marchSlots+1)+"+",theme.Small);
                if(GUI.Button(summary,GUIContent.none,GUIStyle.none))OpenInterface(InterfacePage.City);
            }
        }
        private void DrawWorldToolRail()
        {
            var tabs=WorldToolTabsRect;float half=(tabs.width-6)*.5f;
            if(theme.Button(new Rect(tabs.x,tabs.y,half,tabs.height),"Sites",worldToolTab==0))worldToolTab=0;
            if(theme.Button(new Rect(tabs.x+half+6,tabs.y,half,tabs.height),"Forsaken",worldToolTab==1))worldToolTab=1;
            if(worldToolTab==0)DrawKingdomSearch();
            else DrawForsakenSearch();
        }
        private void DrawForsakenSearch()
        {
            var card = me.forsaken;
            var r = WorldToolBodyRect;
            theme.Panel(r);
            if (card == null || card.version != 1)
            {
                theme.Text(new Rect(r.x+8,r.y+8,r.width-16,r.height-16),"Forsaken search unlocks with your first age.",theme.Small);
                return;
            }
            theme.OneLine(new Rect(r.x+8,r.y+6,r.width-16,16),"Lv "+card.unlocked+" unlocked",theme.Eyebrow);
            forsakenSearchLevel = GUI.TextField(new Rect(r.x+8,r.y+28,42,26),forsakenSearchLevel??"1",2);
            bool parsed = int.TryParse(forsakenSearchLevel,out int forsakenLevel);
            bool wait = card.searchReadySeconds>0||processing||!parsed;
            string label = card.searchReadySeconds>0?"Wait "+card.searchReadySeconds+"s":"Search";
            string searchReason = processing?"Waiting for the kingdom server…":card.searchReadySeconds>0?"Wait "+card.searchReadySeconds+"s before searching again.":!parsed?"Enter a whole Forsaken level.":"";
            if(theme.Button(new Rect(r.x+56,r.y+28,r.width-64,26),label,true,!wait,searchReason))
                Send(new GameCommand{type="forsaken-search",count=forsakenLevel});
            string message = card.searchResult!=null?card.searchResult.message:"Search an unlocked level. Godbreakers stay rally-only.";
            theme.Text(new Rect(r.x+8,r.y+62,r.width-16,Mathf.Max(28,r.height-70)),message??"",theme.Small);
        }
        private void NoteForsakenSearch()
        {
            var result = me?.forsaken?.searchResult;
            if (result == null || string.IsNullOrEmpty(result.status) || result.sequence == seenForsakenSearch) return;
            seenForsakenSearch = result.sequence;
            status = result.message ?? "Forsaken search updated.";
            toastUntil = Time.unscaledTime + 6f;
            if (result.status != "found") return;
            var camp = world?.camps == null ? null : Array.Find(world.camps, item => item.id == result.id);
            float x = camp != null ? camp.x : result.x, z = camp != null ? camp.z : result.z;
            if (camp != null) Select(camp.id, "camp");
            FocusGameplay(x, z);
        }
        private string forsakenSearchLevel = "1";
        private void DrawKingdomMinimap()
        {
            var r = MinimapRect; theme.Panel(r);
            if (theme.Button(new Rect(r.x + 10, r.y + 5, r.width - 20, 25), "Chronicle")) GuidePage(InterfacePage.Kingdom);
            float mapSize=Mathf.Min(r.width-24,r.height-40);var mapArea=new Rect(r.center.x-mapSize*.5f,r.y+33,mapSize,mapSize);
            MythInterfaceTheme.Fill(mapArea,new Color(.07f,.12f,.17f));if(map.MinimapTerrain!=null)GUI.DrawTexture(mapArea,map.MinimapTerrain);
            theme.Hint(mapArea,"Kingdom overview · dark: unexplored · green: permanently explored. Click to focus.");
            if(world.provinces!=null&&world.size>0)foreach(var province in world.provinces)
            {
                float left=mapArea.x+province.minX/world.size*mapArea.width,right=mapArea.x+province.maxX/world.size*mapArea.width;
                float top=mapArea.y+(1-province.maxZ/world.size)*mapArea.height,bottom=mapArea.y+(1-province.minZ/world.size)*mapArea.height;
                var edge=new Color(.7f,.6f,.35f,.55f);
                MythInterfaceTheme.Line(new Vector2(left,top),new Vector2(right,top),1,edge);MythInterfaceTheme.Line(new Vector2(left,bottom),new Vector2(right,bottom),1,edge);
                MythInterfaceTheme.Line(new Vector2(left,top),new Vector2(left,bottom),1,edge);MythInterfaceTheme.Line(new Vector2(right,top),new Vector2(right,bottom),1,edge);
            }
            if (world.exploration != null)
            {
                // MinimapTerrain already caches the authoritative explored grid.
                // A second legacy20-column mask covered the wrong64-column cells.
                foreach (var scout in world.exploration.scouts) if (scout.phase != "Idle") { Dot(mapArea, scout.x, scout.z, Color.cyan, 4); Dot(mapArea, scout.targetX, scout.targetZ, MythInterfaceTheme.Gold, 3); }
                if (world.exploration.findings != null) foreach (var place in world.exploration.findings) Dot(mapArea, place.x, place.z, place.category == "cavern" ? new Color(.25f, .55f, .62f) : place.category == "ruin" ? new Color(.72f, .58f, .28f) : MythInterfaceTheme.Gold, 4);
            }
            foreach (var boss in world.strongholds) Dot(mapArea, boss.x, boss.z, MythInterfaceTheme.Red, 6);
            foreach (var site in world.sites) Dot(mapArea, site.x, site.z, site.kind=="gate"?MythInterfaceTheme.Gold:new Color(0.85f, 0.72f, 0.95f), site.kind=="gate"?7:5);
            foreach(var pass in world.passes??Array.Empty<SiteData>())Dot(mapArea,pass.x,pass.z,pass.locked?Color.gray:pass.militaryAccess?MythInterfaceTheme.Teal:MythInterfaceTheme.Red,7);
            foreach (var army in world.armies) Dot(mapArea, army.x, army.z, army.ownerId==playerId?MythInterfaceTheme.Teal:!string.IsNullOrEmpty(me.allianceId)&&army.allianceId==me.allianceId?new Color(.4f,.85f,.6f):MythInterfaceTheme.Red, army.id == ActiveArmy.id ? 6 : 3);
            Dot(mapArea, me.homeX, me.homeZ, Color.white, 5);
            if(cameraControl!=null)Dot(mapArea,cameraControl.FocusPoint.x,cameraControl.FocusPoint.z,MythInterfaceTheme.Gold,3);
            if (Event.current.type == EventType.MouseDown && mapArea.Contains(Event.current.mousePosition))
            {
                float x=(Event.current.mousePosition.x-mapArea.x)/mapArea.width*world.size,z=(1-(Event.current.mousePosition.y-mapArea.y)/mapArea.height)*world.size;cameraControl?.Focus(x,z);selectedId="";map.selectedId="";
                int sector=MinimapGeometry.CellIndex(x,z,world.size,world.exploration?.width??0);
                if(world.exploration!=null&&Array.IndexOf(world.exploration.explored,sector)<0){status="Unexplored frontier · Send a scout to reveal this region, or press H to return home.";toastUntil=Time.unscaledTime+5;}
                Event.current.Use();
            }
        }
        private bool SupplyReachShown() => PlayerPrefs.GetInt("ThronesOfMyth.supplyReach", 1) == 1;
        private void ApplySupplyReach()
        {
            if (map == null || world == null || me == null) return;
            map.showSupply = SupplyReachShown();
            map.Sync(world, playerId, me.allianceId);
        }
        private void DrawBottomNavigation()
        {
            float width=140,start=(ViewWidth-(width*5+20))/2;
            for(int i=0;i<PrimaryPages.Length;i++)
            {
                var rect=new Rect(start+i*(width+5),ViewHeight-InterfaceLayout.BottomNavH+14,width,44);
                if(theme.NavigationButton(rect,PrimaryTitles[i],PrimaryIcons[i],interfacePage==PrimaryPages[i],i==4?"Every screen and action":"Open "+PrimaryTitles[i]))
                {if(interfacePage!=PrimaryPages[i])Navigate(PrimaryPages[i]);else CloseInterface();}
            }
            if(interfacePage==InterfacePage.World){
                var zoom=ZoomControlsRect;
                if(theme.Button(new Rect(zoom.x,zoom.y,44,44),"−"))cameraControl?.ZoomBy(-1,new Vector2(.5f,.5f));
                if(theme.Button(new Rect(zoom.x+48,zoom.y,44,44),"+"))cameraControl?.ZoomBy(1,new Vector2(.5f,.5f));
                float floor=ViewHeight-InterfaceLayout.FloorControlsH;
                if(theme.Button(new Rect(InterfaceLayout.ChromeX,floor+52,166,24),SupplyReachShown()?"Hide supply reach":"Show supply reach")){PlayerPrefs.SetInt("ThronesOfMyth.supplyReach",SupplyReachShown()?0:1);ApplySupplyReach();}
                if(theme.Button(new Rect(InterfaceLayout.ChromeX,ViewHeight-52,166,24),"Home [H]"))cameraControl?.SetView(new Vector3(me.homeX,0,me.homeZ),10);
                if(theme.Button(new Rect(InterfaceLayout.ChromeX,ViewHeight-26,166,22),"Controls & shortcuts"))OpenInterface(InterfacePage.Settings);
            }
        }
        private void DrawInterfaceToast()
        {
            if (status != previousToast) { previousToast = status; toastUntil = Time.unscaledTime + 5; }
            string message = processing?"Waiting for the kingdom server…":pendingOrder!=null ? string.IsNullOrEmpty(pendingOrder.key)?"Check your last order, then open Settings to clear its unreadable record.":"Confirm your last order before sending another." : world.persistence != null && !string.IsNullOrEmpty(world.persistence.error) ? world.persistence.error
                : Time.unscaledTime - lastSnapshotAt > 6 ? "Connection interrupted. Retrying your kingdom server…"
                : placeBeacon ? "PLACE BEACON · Click near the selected march. Esc cancels." : Time.unscaledTime < toastUntil ? status : "";
            if (string.IsNullOrEmpty(message)) return;
            var r=NotificationRect;
            bool interrupted=Time.unscaledTime-lastSnapshotAt>6;
            bool persistenceError=world.persistence!=null&&!string.IsNullOrEmpty(world.persistence.error);
            string heading=processing?"ORDER PENDING":pendingOrder!=null?"CONFIRM YOUR ORDER":interrupted?"RECONNECTING":persistenceError||lastOrderFailed&&Time.unscaledTime-orderNoticeAt<6?"ACTION NEEDS ATTENTION":placeBeacon?"PLACE ALLIANCE BEACON":Time.unscaledTime-orderNoticeAt<6?"ORDER ACCEPTED":"KINGDOM UPDATE";
            var accent=processing&&!interrupted&&!persistenceError?MythInterfaceTheme.Gold:interrupted||persistenceError||lastOrderFailed&&Time.unscaledTime-orderNoticeAt<6?MythInterfaceTheme.Red:pendingOrder!=null?MythInterfaceTheme.Gold:MythInterfaceTheme.Teal;
            if(pendingOrder!=null)
            {
                theme.Panel(r);MythInterfaceTheme.Fill(new Rect(r.x,r.y+5,3,r.height-10),accent);
                theme.OneLine(new Rect(r.x+14,r.y+4,r.width-28,22),heading,theme.Eyebrow);
                theme.OneLine(new Rect(r.x+14,r.y+30,r.width-138,32),message,theme.Small);
                if(theme.Button(new Rect(r.xMax-116,r.y+29,102,36),processing?"Confirming…":"Retry order",true,!processing&&!accountBusy&&!string.IsNullOrEmpty(pendingOrder.key)))StartCoroutine(RetryPendingOrder());
            }
            else if(r.height<48){theme.Panel(r);theme.OneLine(new Rect(r.x+12,r.y+6,r.width-24,22),heading+" · "+message,theme.Small);}
            else theme.Notice(r,heading,message,accent,Time.unscaledTime-orderNoticeAt);
        }
        private void DrawInterfaceWindow()
        {
            MythInterfaceTheme.Fill(new Rect(0, 88, ViewWidth, ViewHeight - 172), new Color(0.015f, 0.03f, 0.045f, 0.72f));
            var r = WindowRect; theme.Panel(r);
            string title=interfacePage==InterfacePage.City?"Your civilization":interfacePage==InterfacePage.Heroes?"Hall of Commanders":interfacePage==InterfacePage.Formation?"Assemble your march":GameNavigation.Title(interfacePage);
            theme.OneLine(new Rect(r.x+25,r.y+16,320,38),title,theme.Title);
            if(interfacePage!=InterfacePage.Menu&&theme.Button(new Rect(r.xMax-152,r.y+16,84,34),"Menu"))OpenInterface(InterfacePage.Menu);
            if(cityExperience.TargetCity){if(theme.Button(new Rect(r.x+350,r.y+16,100,34),"Kingdom")){ExitCity();return;}theme.OneLine(new Rect(r.x+465,r.y+21,280,25),"× / Esc returns to your city",theme.Small);}
            if (theme.Button(new Rect(r.xMax - 57, r.y + 14, 38, 38), "×")) { CloseInterface(); return; }
            var inner = new Rect(r.x + 20, r.y + 70, r.width - 40, r.height - 90);
            if(OpeningPanelGuide&&interfacePage!=InterfacePage.City)
            {
                DrawOpeningPanelGuide(new Rect(inner.x,inner.y,inner.width,56));
                inner.y+=64;inner.height-=64;
            }
            var before=GUI.color;
            if(!reducedMotion){float alpha=Mathf.Clamp01((Time.unscaledTime-pageOpenedAt)/.13f);GUI.color=new Color(before.r,before.g,before.b,before.a*(.70f+.30f*alpha));}
            // City and Captain First Steps advance only from the explicit guide action so the player gets one clear click and a completion toast.
            if(interfacePage==InterfacePage.Reports)opening.OutcomeViewed=true;
            if(me.IsReferenceQa&&(interfacePage==InterfacePage.City||interfacePage==InterfacePage.Training||interfacePage==InterfacePage.Research||interfacePage==InterfacePage.Market))RenderReferenceCityQa(inner);
            else if(interfacePage==InterfacePage.Menu)DrawMenuWindow(inner);
            else if (interfacePage == InterfacePage.Formation) RenderFormationWindow(inner);
            else if (interfacePage == InterfacePage.City) RenderCityWindow(inner);
            else if (interfacePage == InterfacePage.Heroes) RenderHeroesWindow(inner);
            else if (interfacePage == InterfacePage.Temple) RenderTempleWindow(inner);
            else if (interfacePage == InterfacePage.Research) RenderResearchWindow(inner);
            else if (interfacePage == InterfacePage.Settings) RenderSettingsWindow(inner);
            else if (interfacePage == InterfacePage.Account) RenderAccountWindow(inner);
            else if (interfacePage == InterfacePage.Inventory) RenderInventoryWindow(inner);
            else if (interfacePage == InterfacePage.Rankings) RenderRankingsWindow(inner);
            else RenderActivityWindow(inner);
            GUI.color=before;
            if (placeBeacon) interfacePage = InterfacePage.World;
        }
        private void RenderActivityWindow(Rect r)
        {
            var left = new Rect(r.x, r.y, 202, r.height);
            var main = new Rect(r.x + 222, r.y, r.width - 222, r.height);
            theme.Panel(left, false, true);
            int group=0,count=0;
            foreach(var entry in GameNavigation.Entries)if(entry.Page==interfacePage){group=entry.Group;break;}
            foreach(var entry in GameNavigation.Entries)if(entry.Group==group)count++;
            var navigation=new Rect(left.x+12,left.y+12,left.width-24,left.height-24);
            activityNavScroll=GUI.BeginScrollView(navigation,activityNavScroll,new Rect(0,0,navigation.width-16,(count+1)*42));
            int row=0;
            foreach(var entry in GameNavigation.Entries)
            {
                if(entry.Group!=group)continue;
                if(theme.NavigationButton(new Rect(0,row++*42,navigation.width-16,36),entry.Title,"",interfacePage==entry.Page,entry.Hint)&&interfacePage!=entry.Page)Navigate(entry.Page);
            }
            if(theme.NavigationButton(new Rect(0,row*42,navigation.width-16,36),"All activities","",false,"Open the kingdom menu"))OpenInterface(InterfacePage.Menu);
            GUI.EndScrollView();
            theme.Panel(main, false, true);
            float fixedHeader=interfacePage==InterfacePage.Exploration?36*Mathf.CeilToInt(explorationTabs.Length/(float)InterfaceLayout.TabColumns(main.width-40,explorationTabs.Length))+8:0;
            if(fixedHeader>0){GUILayout.BeginArea(new Rect(main.x+20,main.y+12,main.width-40,fixedHeader));DrawExplorationTabs(main.width-40);GUILayout.EndArea();}
            GUILayout.BeginArea(new Rect(main.x + 20, main.y + 12+fixedHeader, main.width - 40, main.height - 24-fixedHeader));
            contentScroll = GUILayout.BeginScrollView(contentScroll);
            if (interfacePage == InterfacePage.Marches) DrawArmy();
            if (interfacePage == InterfacePage.Training) DrawTraining();
            if (interfacePage == InterfacePage.Hospital) DrawHospital();
            if (interfacePage == InterfacePage.Reports) DrawUnifiedReports();
            if (interfacePage == InterfacePage.Chat) DrawChat();
            if (interfacePage == InterfacePage.Warfare) DrawWarfare();
            if (interfacePage == InterfacePage.Exploration) DrawExploration();
            if (interfacePage == InterfacePage.Campaign) DrawCampaign();
            if (interfacePage == InterfacePage.Activity) DrawActivity(main.width - 40);
            if (interfacePage == InterfacePage.Season) DrawSeason();
            if (interfacePage == InterfacePage.Kingdom) DrawKingdomStages();
            if (interfacePage == InterfacePage.Forge) DrawForge();
            if (interfacePage == InterfacePage.Market) DrawMarket();
            if (interfacePage == InterfacePage.Alliance) DrawAlliance();
            if (interfacePage == InterfacePage.Chronicle) DrawJournal();
            GUILayout.EndScrollView(); GUILayout.EndArea();
        }
        private int routeDashBudget;
        private ArmyData drawnRouteArmy;private RoutePoint[] drawnRoute;
        private void DrawMarchRoute()
        {
            if (ActiveArmy == null || Camera.main == null) return;
            if (!ActiveArmy.hasOrder) { DrawPreviewRoute(); return; }
            routeDashBudget=160;
            if(!ReferenceEquals(drawnRouteArmy,ActiveArmy)){drawnRouteArmy=ActiveArmy;drawnRoute=MarchJourney.DisplayRoute(ActiveArmy);}
            var points = drawnRoute;
            var start = new Vector3(ActiveArmy.x, 0.3f, ActiveArmy.z);
            if(points!=null&&points.Length>0)for(int index=0;index<points.Length;index++)
            {
                var point=points[index];var end=new Vector3(point.x,.3f,point.z);DrawRouteSegment(start,end,index==points.Length-1);start=end;
            }
            else DrawRouteSegment(start,new Vector3(ActiveArmy.targetX,.3f,ActiveArmy.targetZ),true);
        }
        private void DrawRouteSegment(Vector3 origin, Vector3 destination,bool endpoint)
        {
            var from = Camera.main.WorldToScreenPoint(origin);
            var to = Camera.main.WorldToScreenPoint(destination);
            if (from.z <= 0 || to.z <= 0 || Vector2.Distance(new Vector2(from.x, from.y), new Vector2(to.x, to.y)) < 4) return;
            var start = new Vector2(from.x, Screen.height - from.y); var end = new Vector2(to.x, Screen.height - to.y);
            var direction = (end - start).normalized; float distance = Vector2.Distance(start, end);
            Color color = (ActiveArmy.state == "Attacking" || ActiveArmy.state == "Siege fighting") ? MythInterfaceTheme.Red : ActiveArmy.state == "Gathering" ? MythInterfaceTheme.Teal : ActiveArmy.state == "Returning" ? new Color(0.5f, 0.8f, 1) : MythInterfaceTheme.Gold;
            float offset = reducedMotion ? 0 : Time.unscaledTime * 12 % 24;
            for (float d = offset; d < distance&&routeDashBudget>0; d += 24)
            {
                var a = start + direction * d; var b = start + direction * Mathf.Min(distance, d + 12); var middle = (a + b) / 2;
                if(!InterfaceBlocksPoint(new Vector3(middle.x,Screen.height-middle.y,0))){MythInterfaceTheme.Line(a,b,2,color);routeDashBudget--;}
            }
            if (endpoint&&!InterfaceBlocksPoint(new Vector3(end.x, Screen.height - end.y, 0)))
            {
                var across = new Vector2(-direction.y, direction.x);
                MythInterfaceTheme.Line(end, end - direction * 12 + across * 6, 2, color);
                MythInterfaceTheme.Line(end, end - direction * 12 - across * 6, 2, color);
            }
        }
    }
}
