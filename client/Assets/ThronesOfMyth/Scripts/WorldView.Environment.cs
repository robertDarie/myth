using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class WorldView
    {
        private Material terrainMaterial;
        private static readonly Vector2[] RoadPoints = { new Vector2(5,5), new Vector2(20,20), new Vector2(40,20), new Vector2(60,20), new Vector2(60,40), new Vector2(65,65), new Vector2(20,20), new Vector2(20,40), new Vector2(20,60), new Vector2(40,60), new Vector2(65,65) };
        private float SegmentDistance(Vector2 point, Vector2 a, Vector2 b) { var d = b - a; return Vector2.Distance(point, a + d * Mathf.Clamp01(Vector2.Dot(point - a, d) / Mathf.Max(0.001f, d.sqrMagnitude))); }
        private float RoadDistance(Vector2 point)
        {
            float distance = 100;
            for (int i = 0; i < RoadPoints.Length - 1; i++) { if (i == 5) continue; distance = Mathf.Min(distance, SegmentDistance(point, RoadPoints[i], RoadPoints[i + 1])); }
            distance=Mathf.Min(distance,SegmentDistance(point,new Vector2(15,15),new Vector2(19,15)));
            return distance;
        }
        /// <summary>
        /// Closest road frame: distance along the traveled polyline and signed lateral offset.
        /// Used so painted road UVs follow curves instead of stretching in world XY.
        /// </summary>
        private void RoadFrame(Vector2 point, out float along, out float lateral, out float distance)
        {
            along = 0f; lateral = 0f; distance = 100f;
            float bestAlong = 0f, traveled = 0f;
            for (int i = 0; i < RoadPoints.Length - 1; i++)
            {
                if (i == 5) continue;
                ConsiderRoadSegment(point, RoadPoints[i], RoadPoints[i + 1], ref traveled, ref bestAlong, ref lateral, ref distance);
            }
            ConsiderRoadSegment(point, new Vector2(15, 15), new Vector2(19, 15), ref traveled, ref bestAlong, ref lateral, ref distance);
            along = bestAlong;
        }
        private static void ConsiderRoadSegment(Vector2 point, Vector2 a, Vector2 b, ref float traveled, ref float bestAlong, ref float lateral, ref float distance)
        {
            var d = b - a;
            float len = d.magnitude;
            if (len < 0.001f) return;
            float t = Mathf.Clamp01(Vector2.Dot(point - a, d) / (len * len));
            var closest = a + d * t;
            float dist = Vector2.Distance(point, closest);
            if (dist < distance)
            {
                distance = dist;
                bestAlong = traveled + t * len;
                var dir = d / len;
                var n = new Vector2(dir.y, -dir.x);
                lateral = Vector2.Dot(point - closest, n);
            }
            traveled += len;
        }
        private static readonly Vector2[] Clearings = { new Vector2(20,23), new Vector2(50,52), new Vector2(65,65), new Vector2(27,20), new Vector2(14,32), new Vector2(53,24), new Vector2(24,53), new Vector2(62,61), new Vector2(19,15), new Vector2(14,28), new Vector2(31,15), new Vector2(26,36), new Vector2(50,25), new Vector2(25,52), new Vector2(60,58), new Vector2(10,36), new Vector2(30,10), new Vector2(50,42), new Vector2(62,32), new Vector2(33,32), new Vector2(54,58) };
        private bool SceneryClearing(Vector2 p)
        {
            if (p.x < 32 && p.y < 12.8f || RoadDistance(p) < 2.3f || Mathf.Abs(p.x - 40) < 3 || Mathf.Abs(p.y - 40) < 3) return true;
            foreach (var at in Clearings) if (Vector2.Distance(p, at) < 3.4f) return true;
            for (int i = 0; i < 12; i++) if (Vector2.Distance(p, new Vector2(8 + i % 4 * 8, 18 + i / 4 * 8)) < 2.7f) return true;
            return false;
        }
        // One deterministic woodland field drives both canopy placement and soil color.
        private float Woodland(Vector2 p) => Mathf.SmoothStep(.36f,.72f,Mathf.PerlinNoise(p.x*.16f+8,p.y*.16f+31));
        private void BuildKingdomEnvironment()
        {
            bool timberRoad=TimberRoadPresentation.Enabled;
            scenery = new GameObject("Painted realm scenery").transform;
            var ground = GameObject.Find("Ground"); if (ground == null) { ground = GameObject.CreatePrimitive(PrimitiveType.Cube); ground.name = "Ground"; }
            ground.transform.position = new Vector3(ReleaseVersion.WorldSize/2f, -0.3f, ReleaseVersion.WorldSize/2f); ground.transform.localScale = new Vector3(ReleaseVersion.WorldSize, 0.6f, ReleaseVersion.WorldSize);
            terrainMaterial = new Material(MaterialFor(Color.white)); var material = terrainMaterial;
            int atlas = timberRoad ? 1024 : 512;
            groundTexture = new Texture2D(atlas, atlas, TextureFormat.RGB24, true) { name = "Painted province grass, earth and paths", wrapMode = TextureWrapMode.Clamp, anisoLevel = timberRoad ? 8 : 4, filterMode = FilterMode.Bilinear };
            Texture2D meadowReadable = null, wildflowerReadable = null, roadReadable = null, roadsideReadable = null;
            if (timberRoad)
            {
                meadowReadable = TimberRoadPresentation.ReadableCopy(TimberRoadPresentation.SunlitMeadowMap);
                wildflowerReadable = TimberRoadPresentation.ReadableCopy(TimberRoadPresentation.WildflowerMeadowMap);
                roadReadable = TimberRoadPresentation.ReadableCopy(TimberRoadPresentation.GoldenDirtRoadMap);
                roadsideReadable = TimberRoadPresentation.ReadableCopy(TimberRoadPresentation.RockyRoadsideMap);
            }
            var pixels = new Color[atlas * atlas];
            float denom = atlas - 1f;
            for (int y = 0; y < atlas; y++) for (int x = 0; x < atlas; x++)
            {
                var p = new Vector2(x / denom * ReleaseVersion.WorldSize, y / denom * ReleaseVersion.WorldSize); float patch = Mathf.PerlinNoise(p.x * 0.12f + 43, p.y * 0.12f + 17), grain = Mathf.PerlinNoise(p.x * 2.1f, p.y * 2.1f);
                // Broader south/north meadow range so pan/zoom reads as fields, not one midtone carpet.
                var south = Color.Lerp(timberRoad?new Color(.38f,.72f,.28f):new Color(.30f,.52f,.24f),timberRoad?new Color(.78f,.64f,.30f):new Color(.74f,.60f,.28f), Mathf.SmoothStep(0,1,(p.x-34)/30));
                var north = Color.Lerp(timberRoad?new Color(.22f,.48f,.32f):new Color(.20f,.42f,.34f),timberRoad?new Color(.36f,.58f,.30f):new Color(.42f,.58f,.33f), p.x/ReleaseVersion.WorldSize);
                var meadow = Color.Lerp(south, north, Mathf.SmoothStep(0,1,(p.y-34)/22)); float brush=Mathf.PerlinNoise(p.x*.57f+patch*3,p.y*.63f)*.10f;
                meadow *= 0.80f + patch * 0.32f + grain * 0.07f+brush;
                meadow=Color.Lerp(meadow,timberRoad?new Color(.62f,.64f,.30f):new Color(.58f,.60f,.28f),Mathf.Clamp01((patch-.58f)*2.2f)*.28f);
                float vein=Mathf.Abs(Mathf.PerlinNoise(p.x*.05f+12,p.y*.08f+21)-.5f);
                meadow=Color.Lerp(meadow,timberRoad?new Color(.28f,.34f,.22f):new Color(.32f,.36f,.24f),Mathf.Clamp01((.07f-vein)*5)*.34f);
                if (meadowReadable != null)
                {
                    // Dual-frequency sampling breaks obvious tile periodicity without upscaling art.
                    var paintedA = TimberRoadPresentation.Sample(meadowReadable, p.x * 0.92f, p.y * 0.92f);
                    var paintedB = TimberRoadPresentation.Sample(meadowReadable, p.x * 1.37f + 17.3f, p.y * 1.37f + 9.1f);
                    float macro = Mathf.PerlinNoise(p.x * 0.045f + 3.1f, p.y * 0.045f + 8.7f);
                    var painted = Color.Lerp(paintedA, paintedB, 0.28f + macro * 0.22f);
                    // Large-scale warmth variation across the valley.
                    painted *= 0.92f + macro * 0.14f + Mathf.PerlinNoise(p.x * 0.02f + 50f, p.y * 0.02f) * 0.06f;
                    meadow = Color.Lerp(meadow, painted, 0.90f);
                    if (wildflowerReadable != null)
                    {
                        // Irregular wildflower patches — never a checker; soft blotches via layered noise.
                        float blotch = Mathf.PerlinNoise(p.x * 0.085f + 21f, p.y * 0.085f + 44f);
                        float detail = Mathf.PerlinNoise(p.x * 0.31f + 7f, p.y * 0.29f + 13f);
                        float flowers = Mathf.SmoothStep(0.55f, 0.78f, blotch) * Mathf.SmoothStep(0.35f, 0.75f, detail);
                        // Keep march corridors readable: suppress blooms near road centerlines.
                        float roadDistanceEarly = RoadDistance(p);
                        flowers *= Mathf.SmoothStep(0.9f, 1.8f, roadDistanceEarly);
                        if (flowers > 0.02f)
                        {
                            var wild = TimberRoadPresentation.Sample(wildflowerReadable, p.x * 1.05f + 4.2f, p.y * 1.05f + 2.8f);
                            meadow = Color.Lerp(meadow, wild, flowers * 0.72f);
                        }
                    }
                }
                float woods=SceneryClearing(p)?0:Woodland(p);
                meadow=Color.Lerp(meadow,timberRoad?new Color(.16f,.28f,.16f):new Color(.18f,.30f,.18f),woods*.55f);
                // Stronger traveled earth: roads, shoulders, and occupation beds under clearings.
                float roadAlong = 0f, roadLateral = 0f, roadDistance;
                if (timberRoad) RoadFrame(p, out roadAlong, out roadLateral, out roadDistance);
                else roadDistance = RoadDistance(p);
                // Irregular sandy shoulders: wobble the traveled band so roads are not ruler-straight ribbons.
                float edgeWobble=timberRoad?(Mathf.PerlinNoise(p.x*1.7f+9f,p.y*1.7f)-.5f)*.72f:0f;
                float edgeWobble2=timberRoad?(Mathf.PerlinNoise(p.x*0.55f+2f,p.y*0.55f+19f)-.5f)*.35f:0f;
                float road = 1 - Mathf.SmoothStep(0.48f+edgeWobble+edgeWobble2, timberRoad?2.15f:1.75f, roadDistance);
                var earth = Color.Lerp(timberRoad?TimberRoadPresentation.WornEarth:new Color(0.58f,0.48f,0.30f), timberRoad?new Color(0.88f,0.74f,0.48f):new Color(0.84f,0.70f,0.44f), patch);
                if (roadReadable != null)
                {
                    // Distance-based U: follows the road tangent; V uses lateral offset across the bed.
                    float u = roadAlong * 0.22f;
                    float v = roadLateral * 0.55f + 0.5f;
                    var sand = TimberRoadPresentation.Sample(roadReadable, u, v);
                    var sandB = TimberRoadPresentation.Sample(roadReadable, u * 1.15f + 0.37f, v * 0.9f + 0.11f);
                    earth = Color.Lerp(earth, Color.Lerp(sand, sandB, 0.35f), 0.92f);
                }
                // Rocky roadside along organic shoulders (outside the packed dirt core).
                float shoulderCenter = 1.28f + edgeWobble + edgeWobble2 * 0.5f;
                float shoulder = Mathf.Clamp01(1f - Mathf.Abs(roadDistance - shoulderCenter) * (timberRoad ? 1.55f : 1.8f)) * (timberRoad ? 0.55f : 0.34f);
                if (roadsideReadable != null && timberRoad && shoulder > 0.02f)
                {
                    float ru = roadAlong * 0.18f + 0.2f;
                    float rv = Mathf.Abs(roadLateral) * 0.65f;
                    var rock = TimberRoadPresentation.Sample(roadsideReadable, ru, rv);
                    meadow = Color.Lerp(meadow, rock, shoulder * 0.85f);
                    earth = Color.Lerp(earth, rock, shoulder * 0.35f);
                }
                else
                    meadow=Color.Lerp(meadow,timberRoad?new Color(.48f,.40f,.26f):new Color(.40f,.38f,.24f),shoulder);
                // Soft grass→dirt transition just outside the road so edges do not float.
                if (timberRoad)
                {
                    float verge = Mathf.Clamp01(1f - Mathf.Abs(roadDistance - (1.85f + edgeWobble)) * 2.2f) * 0.38f;
                    meadow = Color.Lerp(meadow, earth, verge);
                }
                float bed=0;foreach(var at in Clearings)bed=Mathf.Max(bed,1-Mathf.SmoothStep(1.6f,3.2f,Vector2.Distance(p,at)));
                meadow=Color.Lerp(meadow,timberRoad?new Color(.58f,.48f,.32f):new Color(.50f,.44f,.30f),bed*.38f);
                // Pit floors and basin sides: darker soil so depth reads under the same sun as Prompt 1.
                float depth=-TerrainHeight(p);meadow=Color.Lerp(meadow,new Color(.22f,.20f,.14f),Mathf.Clamp01(depth*1.55f)*.52f);
                earth*=.94f+Mathf.Sin(roadDistance*6)*.05f;
                pixels[y * atlas + x] = Color.Lerp(meadow, earth, Mathf.Clamp01(road * 0.92f + bed * 0.22f));
            }
            if (meadowReadable != null) UnityEngine.Object.Destroy(meadowReadable);
            if (wildflowerReadable != null) UnityEngine.Object.Destroy(wildflowerReadable);
            if (roadReadable != null) UnityEngine.Object.Destroy(roadReadable);
            if (roadsideReadable != null) UnityEngine.Object.Destroy(roadsideReadable);
            groundTexture.SetPixels(pixels); groundTexture.Apply(true, true); material.mainTexture = groundTexture; material.color = Color.white;
            var meadowDetail = timberRoad && TimberRoadPresentation.WildflowerMeadowMap != null
                ? TimberRoadPresentation.WildflowerMeadowMap
                : (timberRoad && TimberRoadPresentation.SunlitMeadowMap != null
                    ? TimberRoadPresentation.SunlitMeadowMap
                    : Resources.Load<Texture2D>("Art/MeadowDetail"));
            material.SetTexture("_DetailAlbedoMap", meadowDetail);
            // Lower detail tiling reduces obvious repeats at gameplay zoom while Clamp atlas stays pan-stable.
            material.SetTextureScale("_DetailAlbedoMap", timberRoad ? new Vector2(36, 36) : new Vector2(22, 22));
            material.EnableKeyword("_DETAIL_MULX2");
            material.SetFloat("_Glossiness", timberRoad ? 0.045f : 0.03f); material.SetFloat("_Metallic", 0f);
            ground.GetComponent<Renderer>().enabled=false;BuildRelief(material);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
            // Leave room for warm direct light on pale stone instead of adding a second
            // bright wash over it. The comparison flag restores the exact former light rig.
            bool legacyLighting=WorldArtFactory.UseLegacyLighting;
            RenderSettings.ambientSkyColor=legacyLighting?new Color(.56f,.64f,.70f):timberRoad?TimberRoadPresentation.SkyFill:new Color(.40f,.48f,.56f);
            RenderSettings.ambientEquatorColor=legacyLighting?new Color(.40f,.46f,.40f):timberRoad?new Color(.34f,.40f,.34f):new Color(.28f,.33f,.31f);
            RenderSettings.ambientGroundColor=legacyLighting?new Color(.24f,.22f,.16f):timberRoad?new Color(.18f,.16f,.12f):new Color(.16f,.15f,.13f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = timberRoad?new Color(.42f,.52f,.48f):new Color(.34f,.44f,.45f); RenderSettings.fogStartDistance = 105; RenderSettings.fogEndDistance = 185;
            var sun = GameObject.Find("Sun"); if (sun != null) { var light = sun.GetComponent<Light>(); if (light != null) { light.cullingMask &= ~((1 << 29) | (1 << 30) | (1 << 31)); light.color = legacyLighting?new Color(1f,.93f,.76f):timberRoad?TimberRoadPresentation.SunKey:new Color(1f,.95f,.85f); light.intensity = legacyLighting?1.22f:timberRoad?1.12f:1.05f; light.shadows = LightShadows.Soft; light.shadowStrength = timberRoad?0.58f:0.64f; sun.transform.rotation = Quaternion.Euler(timberRoad?52f:48f,timberRoad?-42f:-38f,0f); } }
            if(timberRoad)TimberRoadPresentation.ApplyKingdomAmbient();
            // Cap the desktop range without expanding low/mobile quality's smaller budget.
            QualitySettings.shadowDistance = Mathf.Min(QualitySettings.shadowDistance,120f);
            // Opt-in diagnostic only: compare the same view with shadows disabled.
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--thrones-no-shadows")>=0)
            {QualitySettings.shadows=ShadowQuality.Disable;Debug.Log("Shadow diagnostic active · "+SystemInfo.graphicsDeviceName+" · "+SystemInfo.graphicsDeviceVersion);}

            var random = new System.Random(431);
            for (int cluster = 0; cluster < 125; cluster++)
            {
                var center = new Vector2(3 + (float)random.NextDouble()*(ReleaseVersion.WorldSize-6), 3 + (float)random.NextDouble()*(ReleaseVersion.WorldSize-6));
                int density=Mathf.RoundToInt(Mathf.Lerp(1,center.y>44?7:center.x>42?3:6,Woodland(center)));
                for (int tree = 0; tree < density; tree++)
                {
                    var p = center + new Vector2((float)random.NextDouble()*5-2.5f,(float)random.NextDouble()*5-2.5f); if (SceneryClearing(p)||Woodland(p)<.26f) continue;
                    bool pine = p.y > 40; var tint = pine ? (TimberRoadPresentation.Enabled?TimberRoadPresentation.Cypress:new Color(0.24f,0.41f,0.34f)) : p.x > 40 ? (TimberRoadPresentation.Enabled?TimberRoadPresentation.OliveCrown:new Color(0.46f,0.52f,0.28f)) : (TimberRoadPresentation.Enabled?new Color(0.32f,0.52f,0.26f):new Color(0.28f,0.48f,0.24f));
                    tint=Color.Lerp(tint,new Color(.56f,.59f,.30f),(cluster%4)/12f);
                    art.EnvironmentModel(scenery, pine ? "PineTree" : "OakTree", new Vector3(p.x,TerrainHeight(p),p.y), 0.75f + (float)random.NextDouble()*0.40f, tint, (float)random.NextDouble()*360);
                }
            }
            // Strategic mountain boundaries are built from the server zone graph
            // after the first snapshot, not from the obsolete 80-unit map.
            // Low vegetation punctuates meadows, without filling paths or site clearings.
            for(int i=0;i<480;i++)
            {
                var p=new Vector2(2+(float)random.NextDouble()*(ReleaseVersion.WorldSize-4),2+(float)random.NextDouble()*(ReleaseVersion.WorldSize-4));
                if(SceneryClearing(p)||p.x>44&&p.y<40)continue;
                // Sparse Meshy olive clumps every ~12 meadows; keep procedural Meadow as the density fill.
                if(i%12==0)art.EnvironmentModel(scenery,"OliveBrush",new Vector3(p.x,TerrainHeight(p),p.y),.85f+(i%3)*.12f,Color.Lerp(new Color(.33f,.45f,.23f),new Color(.58f,.57f,.30f),(i%4)/4f),(float)(i*17%360));
                else if(i%19==0&&p.y>38)art.EnvironmentModel(scenery,"HeatherBrush",new Vector3(p.x,TerrainHeight(p),p.y),.8f+(i%3)*.1f,new Color(.42f,.36f,.48f),(float)(i*29%360));
                else if(i%7==0)art.EnvironmentModel(scenery,"DryGrass",new Vector3(p.x,TerrainHeight(p),p.y),.7f+(i%3)*.1f,Color.Lerp(new Color(.48f,.52f,.30f),new Color(.62f,.58f,.34f),(i%4)/4f),(float)(i*23%360));
                else art.Meadow(scenery,new Vector3(p.x,TerrainHeight(p),p.y),i,.75f+(i%3)*.15f,Color.Lerp(new Color(.33f,.45f,.23f),new Color(.58f,.57f,.30f),(i%4)/4f));
            }
            // Sparse rocky transition pads near northern ridges.
            for(int i=0;i<14;i++)
            {
                var p=new Vector2(4+(float)random.NextDouble()*(ReleaseVersion.WorldSize-8),36+(float)random.NextDouble()*(ReleaseVersion.WorldSize-40));
                if(SceneryClearing(p))continue;
                art.EnvironmentModel(scenery,"StonePlateau",new Vector3(p.x,TerrainHeight(p),p.y),.85f+(float)random.NextDouble()*.2f,new Color(.58f,.56f,.48f),(float)random.NextDouble()*360);
            }
            // Sparse coastal rock stacks along the eastern shore band.
            for(int i=0;i<12;i++)
            {
                var p=new Vector2(42+(float)random.NextDouble()*(ReleaseVersion.WorldSize-46),4+(float)random.NextDouble()*(ReleaseVersion.WorldSize-8));
                if(SceneryClearing(p))continue;
                art.EnvironmentModel(scenery,"CoastalRock",new Vector3(p.x,TerrainHeight(p),p.y),.8f+(float)random.NextDouble()*.25f,new Color(.52f,.54f,.55f),(float)random.NextDouble()*360);
            }
            // Sparse pale marble pairs inland from the shore band.
            for(int i=0;i<10;i++)
            {
                var p=new Vector2(30+(float)random.NextDouble()*18,8+(float)random.NextDouble()*(ReleaseVersion.WorldSize-16));
                if(SceneryClearing(p))continue;
                art.EnvironmentModel(scenery,"MarbleBoulder",new Vector3(p.x,TerrainHeight(p),p.y),.75f+(float)random.NextDouble()*.2f,new Color(.78f,.78f,.74f),(float)random.NextDouble()*360);
            }
            // Tall cypress clumps for southern/woodland edges; sparse so TwistingOak/pine remain primary.
            for(int i=0;i<18;i++)
            {
                var p=new Vector2(4+(float)random.NextDouble()*(ReleaseVersion.WorldSize-8),4+(float)random.NextDouble()*(ReleaseVersion.WorldSize-8));
                if(SceneryClearing(p)||Woodland(p)<.35f)continue;
                art.EnvironmentModel(scenery,"CypressGrove",new Vector3(p.x,TerrainHeight(p),p.y),.7f+(float)random.NextDouble()*.25f,new Color(.24f,.40f,.32f),(float)random.NextDouble()*360);
            }
            PlaceSparseAccentProps();
            BuildRealmDressing();
            if(TimberRoadPresentation.Enabled)
            {
                // When illustrated olive/forest sprites dress the map, keep only sparse procedural accents.
                bool illustratedFlora = TimberRoadSprites.Available(TimberRoadSprites.OliveCypress);
                int oliveCount = illustratedFlora ? 8 : 28;
                for(int i=0;i<oliveCount;i++)
                {
                    var at=Clearings[i%Clearings.Length]+new Vector2((i%5-2)*.55f,(i/5%3-1)*.55f);
                    if(RoadDistance(at)<1.6f)continue;
                    art.EnvironmentModel(scenery,i%3==0?"CypressGrove":"OliveBrush",new Vector3(at.x,TerrainHeight(at),at.y),.7f+(i%4)*.08f,i%3==0?TimberRoadPresentation.Cypress:TimberRoadPresentation.OliveCrown,i*19f);
                    TimberRoadPresentation.PlaceContactShadow(scenery,new Vector3(at.x,TerrainHeight(at)+0.02f,at.y),0.55f+(i%3)*0.08f);
                }
                for(int i=0;i<36;i++)
                {
                    var p=new Vector2(4+(float)random.NextDouble()*(ReleaseVersion.WorldSize-8),4+(float)random.NextDouble()*(ReleaseVersion.WorldSize-8));
                    if(SceneryClearing(p)||RoadDistance(p)<1.4f)continue;
                    art.EnvironmentModel(scenery,i%5==0?"HeatherBrush":"DryGrass",new Vector3(p.x,TerrainHeight(p),p.y),.65f+(i%4)*.08f,i%5==0?new Color(.62f,.36f,.52f):new Color(.48f,.58f,.30f),(float)(i*31%360));
                }
                // Atlas 03 flowing river (deep/shallow/ripples/foam); shallow ribbon is fallback only.
                timberRiver = TimberRoadRiver.Place(scenery, art);
                if (timberRiver == null)
                    TimberRoadPresentation.PlaceShallowRiver(scenery, art);
                TimberRoadSprites.DressScenery(scenery, random);
                timberGrades = TimberRoadGrades.Place(scenery, art);
                timberAmbient=TimberRoadAmbient.Attach(scenery,art);
            }
            art.BatchEnvironment(scenery);
        }
        /// <summary>
        /// Fixed, sparse Meshy accents on a normally populated map. Rims only — never road centerlines
        /// or clearing centers — so routes, picks, and selection rings stay readable.
        /// Findable QA spots: wheat (21.5, 21.2), fence (18.4, 16.8), amphora (63.6, 63.2).
        /// </summary>
        private void PlaceSparseAccentProps()
        {
            foreach (var at in new[]
            {
                new Vector3(21.5f, 0, 21.2f), new Vector3(28.4f, 0, 18.6f), new Vector3(32.2f, 0, 13.7f),
                new Vector3(51.6f, 0, 23.4f), new Vector3(25.7f, 0, 50.8f), new Vector3(11.8f, 0, 34.6f)
            })
            {
                var p = new Vector2(at.x, at.z);
                if (RoadDistance(p) < 1.2f) continue;
                art.EnvironmentModel(scenery, "WheatSheafStack", new Vector3(at.x, TerrainHeight(p), at.z), .9f, new Color(.86f, .72f, .34f), at.x * 17f);
            }
            foreach (var at in new[]
            {
                new Vector3(18.4f, 0, 16.8f), new Vector3(21.8f, 0, 18.9f), new Vector3(38.6f, 0, 21.7f),
                new Vector3(58.7f, 0, 21.4f), new Vector3(19.6f, 0, 38.4f), new Vector3(41.2f, 0, 58.6f),
                new Vector3(62.4f, 0, 42.2f), new Vector3(14.2f, 0, 29.6f)
            })
            {
                var p = new Vector2(at.x, at.z);
                float road = RoadDistance(p);
                if (road < 1.15f || road > 2.05f) continue;
                art.EnvironmentModel(scenery, "TimberFencePost", new Vector3(at.x, TerrainHeight(p), at.z), .85f, new Color(.42f, .30f, .18f), at.z * 23f);
            }
            foreach (var at in new[]
            {
                new Vector3(63.6f, 0, 63.2f), new Vector3(20.6f, 0, 14.2f), new Vector3(48.7f, 0, 50.4f),
                new Vector3(61.2f, 0, 56.4f), new Vector3(33.8f, 0, 30.6f)
            })
            {
                var p = new Vector2(at.x, at.z);
                if (RoadDistance(p) < 1.2f) continue;
                art.EnvironmentModel(scenery, "ClayAmphoraStack", new Vector3(at.x, TerrainHeight(p), at.z), .9f, new Color(.62f, .36f, .22f), at.x * -19f);
            }
        }
    }
}
