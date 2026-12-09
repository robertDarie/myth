using System;
using System.Collections.Generic;
using UnityEngine;
namespace ThronesOfMyth
{
    public sealed class CityDiorama : IDisposable
    {
        private readonly GameObject stage;
        private readonly Transform content;
        private readonly Camera camera;
        private RenderTexture texture;
        private int renderSampleRequest;
        private readonly AudioSource ambient;
        private readonly WorldArtFactory art=new WorldArtFactory();
        private readonly Dictionary<string,Transform> districts=new Dictionary<string,Transform>(),cranes=new Dictionary<string,Transform>();
        private readonly Dictionary<string,Transform> hoistLoads=new Dictionary<string,Transform>();
        private Transform[] guards;
        private readonly Dictionary<string,GameObject> plotSeals=new Dictionary<string,GameObject>();
        private readonly Dictionary<string,LineRenderer> districtRings=new Dictionary<string,LineRenderer>();
        private readonly List<Vector3> framingPoints=new List<Vector3>();
        private string hoveredDistrict="";
        private float fittedAspect=-1,fittedYaw=-999;
        private string signature;
        private ArmyData appearanceObserved;
        private readonly List<BuildingCard> labelOrder=new List<BuildingCard>();
        private WorldActorAnimation[] guardActors;
        private float renderedAt=-1,yaw;
        private readonly CityViewMotion motion=new CityViewMotion();
        private float frameTime=-1;
        private float fitSize=8;
        private Vector3 cameraCenter;
        private int physicsFrame=-1;
        private void SyncPicking(){if(physicsFrame==Time.frameCount)return;Physics.SyncTransforms();physicsFrame=Time.frameCount;}
        public Vector2 ActionAnchor(Rect rect,string id)
        {if(!districts.TryGetValue(id,out var t))return rect.center;var p=camera.WorldToViewportPoint(t.position);return new Vector2(rect.x+p.x*rect.width,rect.y+(1-p.y)*rect.height);}
        public void Rotate(float degrees)=>motion.Rotate(degrees);
        public void Zoom(float delta)=>motion.Magnify(delta);
        public void ResetView()=>motion.Reset();
        private bool showDistrictNames;
        private readonly List<Rect> labelBounds = new List<Rect>();
        private static Vector3 DistrictPosition(string id)
        {
            // Stable functional districts, independent of array order and culture art.
            switch (id)
            {
                case "oracle": return new Vector3(-2.8f,0,2.8f);
                case "academy": return new Vector3(2.8f,0,2.8f);
                case "barracks": return new Vector3(-2.8f,0,-2.8f);
                case "menagerie": return new Vector3(2.8f,0,-2.8f);
                case "farm": return new Vector3(-5.5f,0,-2.3f);
                case "lumber": return new Vector3(-5.5f,0,.3f);
                case "quarry": return new Vector3(5.5f,0,-2.3f);
                case "mint": return new Vector3(5.5f,0,.3f);
                case "well": return new Vector3(-2.8f,0,5.5f);
                case "infirmary": return new Vector3(-2.8f,0,-5.5f);
                case "vault": return new Vector3(2.8f,0,-5.5f);
                case "market": return new Vector3(0,0,5.5f);
                case "oathhall": return new Vector3(2.8f,0,5.5f);
                case "forge": return new Vector3(5.5f,0,3.8f);
                case "builders": return new Vector3(-5.5f,0,3.8f);
                case "scoutcamp": return new Vector3(0,0,-5.5f);
                default: return Vector3.zero;
            }
        }
        private void Street(Vector3 from,Vector3 to,float width=.72f)
        {
            var direction=to-from;if(direction.sqrMagnitude<.01f)return;
            var road=art.Shape(content,PrimitiveType.Cube,(from+to)*.5f+Vector3.up*.018f,new Vector3(width,.04f,direction.magnitude),new Color(.65f,.59f,.46f));
            road.localRotation=Quaternion.LookRotation(direction);
            // A few long edging strips, rather than hundreds of individual paving stones.
            foreach(int side in new[]{-1,1})art.Shape(road,PrimitiveType.Cube,new Vector3(side*.53f,.65f,0),new Vector3(.06f,.45f,1),new Color(.77f,.72f,.59f));
        }
        private void Boulevard(Vector3 destination)
        {
            if(destination.sqrMagnitude<.01f)return;
            float lane=destination.z>1?destination.z<4?1.4f:4.2f:destination.z< -4?-4.2f:-1.4f;
            Street(new Vector3(destination.x,0,lane),destination,.48f);
        }
        public CityDiorama()
        {
            stage=new GameObject("Living city overview"){hideFlags=HideFlags.HideAndDontSave};stage.transform.position=new Vector3(3200,0,3200);
            content=new GameObject("City districts").transform;content.SetParent(stage.transform,false);
            var cameraObject=new GameObject("City overview camera");cameraObject.transform.SetParent(stage.transform,false);camera=cameraObject.AddComponent<Camera>();camera.enabled=false;camera.cullingMask=1<<30;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.10f,.17f,.21f);camera.orthographic=true;camera.orthographicSize=8.4f;camera.nearClipPlane=.1f;camera.farClipPlane=80;camera.transform.localPosition=new Vector3(11,15,-17);camera.transform.LookAt(stage.transform.position+Vector3.up*.3f);
            bool legacyLighting=WorldArtFactory.UseLegacyLighting;
            bool timberRoad=TimberRoadPresentation.Enabled;
            var lightObject=new GameObject("City light");lightObject.transform.SetParent(stage.transform,false);var light=lightObject.AddComponent<Light>();light.type=LightType.Directional;light.cullingMask=1<<30;light.intensity=legacyLighting?1.1f:timberRoad?1.02f:.92f;light.shadows=LightShadows.Soft;light.shadowStrength=timberRoad?.48f:.5f;light.color=legacyLighting?new Color(1,.91f,.75f):timberRoad?TimberRoadPresentation.SunKey:new Color(1,.94f,.84f);lightObject.transform.localRotation=Quaternion.Euler(timberRoad?48f:45f,timberRoad?-32f:-25f,0);
            var fillObject=new GameObject("City sky fill");fillObject.transform.SetParent(stage.transform,false);var fill=fillObject.AddComponent<Light>();fill.type=LightType.Directional;fill.cullingMask=1<<30;fill.intensity=legacyLighting?.32f:timberRoad?.22f:.18f;fill.color=timberRoad?TimberRoadPresentation.SkyFill:new Color(.64f,.79f,1);fillObject.transform.localRotation=Quaternion.Euler(35,145,0);
            TimberRoadPresentation.ApplyCityLights(light,fill);
            ambient=stage.AddComponent<AudioSource>();ambient.playOnAwake=false;ambient.loop=true;ambient.spatialBlend=0;ambient.clip=Resources.Load<AudioClip>("Audio/CityAmbience");
        }
        private static void Layer(Transform root){root.gameObject.layer=30;foreach(Transform child in root)Layer(child);}
        public void SetVisible(bool visible,float blend=1)
        {
            if(stage==null)return;
            if(stage.activeSelf!=visible)stage.SetActive(visible);
            bool audio=Application.isPlaying&&visible&&BattlefieldAudio.Volume>0&&PlayerPrefs.GetInt("ThronesOfMyth.cityAmbience",1)==1&&ambient.clip!=null;
            ambient.volume=BattlefieldAudio.Volume*.22f*Mathf.Clamp01(blend);if(audio&&!ambient.isPlaying)ambient.Play();if(!audio&&ambient.isPlaying)ambient.Stop();
        }
        public void Prepare(ArmyData city){if(city?.cityBuildings==null)return;Sync(city);SetVisible(false);}
        private QueueJob Job(ArmyData city,string id) => CityPresentationData.Job(city,id);
        private void Sync(ArmyData city)
        {
            if(ReferenceEquals(appearanceObserved,city))return;appearanceObserved=city;
            string key=city.civilization;foreach(var b in city.cityBuildings)key+="|"+b.id+":"+b.level;
            if(signature==key)return;signature=key;foreach(Transform child in content){child.gameObject.SetActive(false);UnityEngine.Object.Destroy(child.gameObject);}districts.Clear();cranes.Clear();hoistLoads.Clear();plotSeals.Clear();districtRings.Clear();framingPoints.Clear();fittedAspect=-1;
            // Designed city hinterland fills the viewport at every supported aspect.
            bool timberRoad=TimberRoadPresentation.Enabled;
            art.Shape(content,PrimitiveType.Cube,new Vector3(0,-.5f,0),new Vector3(128,.2f,128),timberRoad?TimberRoadPresentation.MeadowSun:new Color(.27f,.36f,.26f));
            for(int i=0;i<24;i++){float angle=i*Mathf.PI*2/24;float radius=10.8f+Mathf.Sin(i*2.3f)*1.4f;var at=new Vector3(Mathf.Sin(angle)*radius,0,Mathf.Cos(angle)*radius);art.EnvironmentModel(content,city.civilization=="norse"?"PineTree":timberRoad&&i%3==0?"CypressGrove":"OakTree",at,.65f,timberRoad?(i%3==0?TimberRoadPresentation.Cypress:TimberRoadPresentation.OliveCrown):new Color(.28f,.43f,.24f),i*37);}
            art.Shape(content,PrimitiveType.Cube,new Vector3(0,-.35f,-12),new Vector3(1.2f,.12f,12),timberRoad?TimberRoadPresentation.WornEarth:new Color(.60f,.54f,.40f));
            art.CityTerrace(content,new Vector3(0,-.45f,0),new Vector3(7.8f,.28f,7.8f),timberRoad?new Color(.40f,.48f,.30f):new Color(.36f,.42f,.29f));
            art.CityTerrace(content,new Vector3(0,-.17f,0),new Vector3(7.5f,.17f,7.5f),timberRoad?new Color(.48f,.56f,.34f):new Color(.43f,.51f,.32f));
            art.CivicDressing(content,city.civilization);
            if(timberRoad)
            {
                art.Shape(content,PrimitiveType.Cube,new Vector3(0,.02f,-7.2f),new Vector3(2.4f,.08f,1.1f),TimberRoadPresentation.Ivory);
                art.Shape(content,PrimitiveType.Cube,new Vector3(0,.55f,-7.55f),new Vector3(1.1f,1.1f,.12f),TimberRoadPresentation.DarkEntrance);
                for(int side=-1;side<=1;side+=2)art.Shape(content,PrimitiveType.Cube,new Vector3(side*1.35f,1.35f,-6.8f),new Vector3(.08f,.7f,.28f),TimberRoadPresentation.Lapis);
            }
            // Cross streets occupy the gaps between institutions, preserving each district.
            foreach(float z in new[]{-4.2f,-1.4f,1.4f,4.2f})Street(new Vector3(-6.2f,0,z),new Vector3(6.2f,0,z));
            foreach(float x in new[]{-4.2f,4.2f})Street(new Vector3(x,0,-6.2f),new Vector3(x,0,6.2f));
            Street(new Vector3(0,0,-7.6f),new Vector3(0,0,-1.4f),.95f);
            Street(new Vector3(0,0,1.4f),new Vector3(0,0,5.5f),.95f);
            foreach (var building in city.cityBuildings) Boulevard(DistrictPosition(building.id));
            // Repeated pavers and roadside gardens establish human scale without labels.
            for(int side=-1;side<=1;side+=2)for(int i=-6;i<=6;i++)
            {art.Shape(content,PrimitiveType.Cube,new Vector3(side*.46f,.045f,i),new Vector3(.12f,.07f,.84f),new Color(.73f,.68f,.53f));}
            for(int side=-1;side<=1;side+=2)for(int row=0;row<3;row++)
            {var at=new Vector3(side*6.4f,0,-4+row*2.2f);art.EnvironmentModel(content,"OakTree",at,.26f,new Color(.40f,.52f,.28f),row*57);art.Shape(content,PrimitiveType.Cube,at+new Vector3(0,.03f,0),new Vector3(.8f,.1f,.8f),new Color(.61f,.59f,.45f));}
            art.CityTerrace(content,new Vector3(0,.005f,0),new Vector3(2.2f,.05f,2.2f),new Color(.75f,.69f,.55f));
            // Civic edge and open southern gate are presentation, not city defenses.
            for(int side=0;side<4;side++)for(int segment=-3;segment<=3;segment++)
            {
                if(side==2&&segment==0)continue;
                Vector3 at=Quaternion.Euler(0,side*90,0)*new Vector3(segment*1.8f,.30f,7.05f);
                var wall=art.Shape(content,PrimitiveType.Cube,at,new Vector3(1.68f,.55f,.30f),new Color(.66f,.62f,.51f));wall.localRotation=Quaternion.Euler(0,side*90,0);
                for(int cap=-1;cap<=1;cap+=2)art.Shape(wall,PrimitiveType.Cube,new Vector3(cap*.38f,.65f,0),new Vector3(.16f,.3f,1.2f),new Color(.74f,.69f,.57f));
            }
            foreach(var at in new[]{new Vector3(-4,0,-.6f),new Vector3(4,0,-.6f),new Vector3(-.8f,0,4),new Vector3(.8f,0,-4)})
                art.EnvironmentModel(content,city.civilization=="norse"?"PineTree":"OakTree",at,.42f,new Color(.30f,.47f,.25f),35);
            art.Shape(content,PrimitiveType.Cylinder,new Vector3(0,.10f,-3.2f),new Vector3(.9f,.12f,.9f),new Color(.71f,.68f,.58f));
            art.Shape(content,PrimitiveType.Cylinder,new Vector3(0,.25f,-3.2f),new Vector3(.64f,.04f,.64f),new Color(.24f,.52f,.58f));
            for(int i=0;i<city.cityBuildings.Length;i++)
            {
                var b=city.cityBuildings[i];var district=art.Institution(content,b.id,city.civilization,b.level,MythInterfaceTheme.Teal);district.localPosition=DistrictPosition(b.id);
                if(b.level==0)
                {
                    var seal=new GameObject("Unavailable foundation seal");seal.transform.SetParent(district,false);
                    for(int sign=-1;sign<=1;sign+=2){var beam=art.Shape(seal.transform,PrimitiveType.Cube,new Vector3(0,.14f,0),new Vector3(1.25f,.10f,.10f),new Color(.42f,.37f,.27f));beam.localRotation=Quaternion.Euler(0,sign*40,0);}plotSeals[b.id]=seal;
                }
                var marker=district.gameObject.AddComponent<CityBuildingMarker>();marker.id=b.id;var collider=district.gameObject.AddComponent<BoxCollider>();collider.center=new Vector3(0,.7f,0);collider.size=b.id=="citadel"?new Vector3(3.3f,2.5f,3):new Vector3(1.6f,1.8f,1.5f);districts[b.id]=district;
                var pickBounds=new Bounds(Vector3.up*.3f,new Vector3(1.4f,.6f,1.3f));
                foreach(var renderer in district.GetComponentsInChildren<Renderer>())
                {
                    var local=renderer.localBounds;
                    for(int corner=0;corner<8;corner++)pickBounds.Encapsulate(district.InverseTransformPoint(renderer.transform.TransformPoint(local.center+Vector3.Scale(local.extents,new Vector3((corner&1)==0?-1:1,(corner&2)==0?-1:1,(corner&4)==0?-1:1)))));
                }
                collider.center=pickBounds.center;collider.size=pickBounds.size+Vector3.one*.08f;
                // Capture visual bounds before adding status rings and scaffold overlays.
                foreach(var renderer in district.GetComponentsInChildren<Renderer>())
                {
                    var bounds=renderer.localBounds;
                    for(int corner=0;corner<8;corner++)framingPoints.Add(content.InverseTransformPoint(renderer.transform.TransformPoint(bounds.center+Vector3.Scale(bounds.extents,new Vector3((corner&1)==0?-1:1,(corner&2)==0?-1:1,(corner&4)==0?-1:1)))));
                }
                var ring=art.Ring(district,(b.id=="citadel"?1.8f:1.02f)/district.localScale.x,MythInterfaceTheme.Gold,.04f);districtRings[b.id]=ring;
                var crane=new GameObject("Active construction scaffold").transform;crane.SetParent(district,false);
                // The hoist must clear the actual roof, including fitted PBR districts.
                crane.localScale=new Vector3(1,Mathf.Max(1,(pickBounds.max.y+.4f)/1.55f),1);
                art.Shape(crane,PrimitiveType.Cube,new Vector3(-.7f,.8f,.3f),new Vector3(.07f,1.6f,.07f),new Color(.49f,.34f,.18f));art.Shape(crane,PrimitiveType.Cube,new Vector3(-.20f,1.55f,.3f),new Vector3(1.1f,.06f,.06f),new Color(.49f,.34f,.18f));cranes[b.id]=crane;
                for(int stack=0;stack<3;stack++)art.Shape(crane,PrimitiveType.Cube,new Vector3(.65f,.08f+stack*.10f,.42f),new Vector3(.5f,.08f,.24f),new Color(.62f,.54f,.39f));
                hoistLoads[b.id]=art.Shape(crane,PrimitiveType.Cube,new Vector3(.25f,.65f,.3f),new Vector3(.26f,.18f,.24f),new Color(.60f,.53f,.40f));
                art.Shape(crane,PrimitiveType.Cube,new Vector3(.25f,1.15f,.3f),new Vector3(.018f,.7f,.018f),new Color(.27f,.22f,.15f));
            }
            for(int edge=0;edge<32;edge++){float angle=edge*Mathf.PI*2/32;framingPoints.Add(new Vector3(Mathf.Sin(angle)*8,-.45f,Mathf.Cos(angle)*8));}
            guards=new[]{art.CityGuard(content,city.civilization),art.CityGuard(content,city.civilization),art.CityGuard(content,city.civilization),art.CityGuard(content,city.civilization)};guardActors=new WorldActorAnimation[guards.Length];for(int i=0;i<guards.Length;i++)guardActors[i]=guards[i].GetComponent<WorldActorAnimation>();Layer(content);renderedAt=-1;
        }
        private void FitCity(float aspect)
        {
            if(Mathf.Abs(fittedAspect-aspect)<.001f&&fittedYaw==yaw)return;
            fittedAspect=aspect;fittedYaw=yaw;
            var center=stage.transform.position+Vector3.up*.4f;
            float halfHeight=0,halfWidth=0;
            foreach(var point in framingPoints)
            {
                var relative=content.TransformPoint(point)-center;
                halfHeight=Mathf.Max(halfHeight,Mathf.Abs(Vector3.Dot(relative,camera.transform.up)));
                halfWidth=Mathf.Max(halfWidth,Mathf.Abs(Vector3.Dot(relative,camera.transform.right)));
            }
            fitSize=Mathf.Max(halfHeight,halfWidth/Mathf.Max(.1f,aspect))*1.08f;
            renderedAt=-1;
        }
        private int DistrictLabelPriority(ArmyData city,BuildingCard building,string selectedId)
        {
            if(building.id==selectedId)return 0;
            var job=Job(city,building.id);
            return job!=null&&!string.IsNullOrEmpty(job.id)?1:building.level>0?2:3;
        }
        public int Draw(Rect rect,ArmyData city,int selected,MythInterfaceTheme theme,bool reducedMotion,CityProgressFeedback progress=null,bool immersive=false,bool interactive=true,float entryBlend=1)
        {
            SetVisible(true,entryBlend);Sync(city);selected=Mathf.Clamp(selected,0,city.cityBuildings.Length-1);
            bool repaint=Event.current.type==EventType.Repaint;
            if(repaint&&frameTime!=Time.unscaledTime){motion.Advance(Time.unscaledDeltaTime,reducedMotion);frameTime=Time.unscaledTime;}
            content.localRotation=Quaternion.identity;
            foreach(var b in city.cityBuildings)
            {
                var job=Job(city,b.id);bool active=job!=null&&!string.IsNullOrEmpty(job.id);
                bool construction=active&&(job.type=="building"||job.type=="upgrade");cranes[b.id].gameObject.SetActive(construction);
                if(plotSeals.TryGetValue(b.id,out var seal))seal.SetActive(!b.canUpgrade&&!construction);
                var ring=districtRings[b.id];bool chosen=b.id==city.cityBuildings[selected].id;
                bool completed=progress!=null&&progress.IsRecent(b.id,Time.unscaledTime);
                Color status=completed?MythInterfaceTheme.Cream:chosen?MythInterfaceTheme.Gold:active?MythInterfaceTheme.Teal:b.canUpgrade?new Color(.62f,.55f,.31f):new Color(.32f,.38f,.39f);
                ring.sharedMaterial=art.MaterialFor(status);ring.widthMultiplier=completed ? (reducedMotion?.12f:.12f+Mathf.Sin(Time.unscaledTime*6)*.025f):chosen ? .10f:b.id==hoveredDistrict ? .075f:.035f;
                // Construction stays readable with motion disabled; only the crane's idle sway stops.
                cranes[b.id].localRotation=Quaternion.Euler(0,reducedMotion?0:Mathf.Sin(Time.unscaledTime*.8f)*5,0);
                if(construction)hoistLoads[b.id].localPosition=new Vector3(.25f,reducedMotion?.65f:.5f+Mathf.PingPong(Time.unscaledTime*.28f,1)*.7f,.3f);
            }
            for(int i=0;i<guards.Length;i++)
            {
                float t=reducedMotion?i*Mathf.PI:Time.unscaledTime*.16f+i*Mathf.PI;
                if(i<2){guards[i].localPosition=new Vector3(Mathf.Cos(t)*6.5f,0,Mathf.Sin(t)*6.5f);guards[i].localRotation=Quaternion.Euler(0,-t*Mathf.Rad2Deg,0);}
                else{float phase=reducedMotion?.25f:Mathf.PingPong(Time.unscaledTime*.10f+(i-2),1);guards[i].localPosition=new Vector3((i==2?-1:1)*.25f,0,Mathf.Lerp(-6.2f,-3.5f,phase));bool outward=Mathf.Repeat(Time.unscaledTime*.10f+(i-2),2)>1;guards[i].localRotation=Quaternion.Euler(0,outward?180:0,0);}
                guardActors[i].reducedMotion=reducedMotion;
            }
            var image=immersive?rect:new Rect(rect.x+5,rect.y+5,rect.width-10,rect.height-45);
            // Match render density to UI scale, capped to keep this inset inexpensive.
            CityViewportPolicy.RenderSize(image.width*Mathf.Abs(GUI.matrix.m00),image.height*Mathf.Abs(GUI.matrix.m11),immersive,out int width,out int height);
            int requestedSamples=QualitySettings.antiAliasing>=2?2:1;
            if(texture==null||texture.width!=width||texture.height!=height||renderSampleRequest!=requestedSamples)
            {
                camera.targetTexture=null;if(texture!=null){texture.Release();UnityEngine.Object.Destroy(texture);}
                var descriptor=new RenderTextureDescriptor(width,height,RenderTextureFormat.ARGB32,16){msaaSamples=requestedSamples,useMipMap=false,autoGenerateMips=false};
                descriptor.msaaSamples=Mathf.Clamp(SystemInfo.GetRenderTextureSupportedMSAASampleCount(descriptor),1,requestedSamples);
                texture=new RenderTexture(descriptor){name="City overview render",filterMode=FilterMode.Bilinear};texture.Create();camera.targetTexture=texture;renderedAt=-1;
                // Keep the request separately: unsupported 2x must not recreate a 1x target every repaint.
                renderSampleRequest=requestedSamples;
            }
            if(repaint){
                float oldSize=camera.orthographicSize;var oldPosition=camera.transform.position;
                yaw=motion.Yaw;
                var destination=Vector3.ClampMagnitude(DistrictPosition(city.cityBuildings[selected].id)*Mathf.Clamp01((motion.Zoom-1)/.45f)*.45f,3.2f);
                if((cameraCenter-destination).sqrMagnitude<.000001f)cameraCenter=destination;
                cameraCenter=Vector3.Lerp(cameraCenter,destination,reducedMotion?1:1-Mathf.Exp(-12*Time.unscaledDeltaTime));
                var center=stage.transform.position+cameraCenter+Vector3.up*.4f;
                camera.transform.position=center+Quaternion.Euler(0,yaw,0)*new Vector3(11,15,-17);camera.transform.LookAt(center);
                camera.aspect=image.width/Mathf.Max(1,image.height);FitCity(camera.aspect);
                camera.orthographicSize=fitSize/motion.Zoom*(1+.22f*(1-Mathf.Clamp01(entryBlend)));
                if(oldSize!=camera.orthographicSize||oldPosition!=camera.transform.position)renderedAt=-1;
            }
            hoveredDistrict="";
            if(interactive&&image.Contains(Event.current.mousePosition))
            {
                var pointer=Event.current.mousePosition;
                var hoverRay=camera.ViewportPointToRay(new Vector3((pointer.x-image.x)/image.width,1-(pointer.y-image.y)/image.height,0));
                SyncPicking();if(Physics.Raycast(hoverRay,out var hoverHit,40,1<<30))hoveredDistrict=hoverHit.collider.GetComponentInParent<CityBuildingMarker>()?.id??"";
            }
            if(Event.current.type==EventType.Repaint&&(renderedAt<0||Time.unscaledTime-renderedAt>=1/(immersive?30f:20f))){camera.Render();renderedAt=Time.unscaledTime;}
            GUI.DrawTexture(image,texture,ScaleMode.StretchToFill,false);
            foreach(var building in city.cityBuildings)
            {
                if(immersive&&entryBlend<.98f)continue;
                var job=Job(city,building.id);bool active=job!=null&&!string.IsNullOrEmpty(job.id);
                bool complete=progress!=null&&progress.IsRecent(building.id,Time.unscaledTime);
                if(!active&&!complete&&!building.canUpgrade&&building.level>0)continue;
                var point=camera.WorldToViewportPoint(districts[building.id].position+Vector3.back*.8f+Vector3.up*.12f);
                var badge=new Rect(image.x+point.x*image.width-9,image.y+(1-point.y)*image.height-9,18,18);
                if(!image.Contains(badge.min)||!image.Contains(badge.max))continue;
                theme.Circle(badge,new Color(.045f,.09f,.11f,.95f));
                if(complete)theme.Text(new Rect(badge.x-24,badge.y-2,66,22),"Ready",theme.Eyebrow);
                else if(active||!building.canUpgrade)theme.Icon(new Rect(badge.x+3,badge.y+3,12,12),active?"builders":"lock",active?MythInterfaceTheme.Teal:MythInterfaceTheme.Muted);
                else {MythInterfaceTheme.Line(new Vector2(badge.center.x,badge.y+4),new Vector2(badge.center.x,badge.yMax-4),2,MythInterfaceTheme.Gold);MythInterfaceTheme.Line(new Vector2(badge.x+4,badge.center.y),new Vector2(badge.xMax-4,badge.center.y),2,MythInterfaceTheme.Gold);}
                theme.Hint(badge,building.name+" · "+(active?"Working":building.canUpgrade?building.level>0?"Upgrade available":"Ready to build":building.lockedReason));GUI.Label(badge,new GUIContent("",building.name+" · "+(active?"Working":building.canUpgrade?building.level>0?"Upgrade available":"Ready to build":building.lockedReason)),GUIStyle.none);
            }
            labelBounds.Clear();
            // Selected and working districts get labels first. Unbuilt plots stay quiet
            // until selected; the district list always exposes every institution.
            labelOrder.Clear();labelOrder.AddRange(city.cityBuildings);
            string selectedId=city.cityBuildings[selected].id;
            labelOrder.Sort((a,b)=>DistrictLabelPriority(city,a,selectedId).CompareTo(DistrictLabelPriority(city,b,selectedId)));
            foreach(var b in labelOrder)
            {
                if(immersive&&entryBlend<.98f)continue;
                var job=Job(city,b.id);bool active=job!=null&&!string.IsNullOrEmpty(job.id);bool chosen=b.id==selectedId;
                // The immersive HUD owns the selected name, level, status and progress.
                // Keep the scene labels for other working/hovered districts only.
                if(immersive&&chosen)continue;
                bool completed=progress!=null&&progress.IsRecent(b.id,Time.unscaledTime);
                if(!chosen&&!active&&!completed&&b.id!=hoveredDistrict&&!showDistrictNames)continue;
                var point=camera.WorldToViewportPoint(districts[b.id].position+Vector3.up*1.55f);if(point.z<=0)continue;
                var at=new Vector2(image.x+point.x*image.width,image.y+(1-point.y)*image.height);
                var label=new Rect(at.x-90,at.y-22,180,42);
                bool free=true;foreach(var occupied in labelBounds)if(occupied.Overlaps(label)){free=false;break;}
                if(!free||label.xMin<image.xMin||label.xMax>image.xMax||label.yMin<image.yMin||label.yMax>image.yMax)continue;
                labelBounds.Add(label);MythInterfaceTheme.Fill(label,new Color(.035f,.075f,.085f,.90f));
                theme.OneLine(new Rect(label.x+7,label.y+2,label.width-14,19),b.name,chosen?theme.Eyebrow:theme.Small);
                string detail=completed?"Completed · Level "+b.level:(b.level>0?"Level "+b.level:"Foundation")+" · "+(active?"Working "+Mathf.CeilToInt(job.remaining)+"s":b.canUpgrade?b.level>0?"Upgrade ready":"Build ready":b.level>=b.maxLevel?"Complete":b.level==0?"Not yet buildable":"Upgrade unavailable");
                theme.OneLine(new Rect(label.x+7,label.y+20,label.width-14,19),detail,theme.Small);
                if(active&&job.duration>0)theme.Bar(new Rect(label.x+7,label.yMax-3,label.width-14,3),1-job.remaining/job.duration,MythInterfaceTheme.Teal);
            }
            if(interactive&&Event.current.type==EventType.MouseDown&&Event.current.button==0&&image.Contains(Event.current.mousePosition))
            {
                GUIUtility.keyboardControl=0;var p=Event.current.mousePosition;var ray=camera.ViewportPointToRay(new Vector3((p.x-image.x)/image.width,1-(p.y-image.y)/image.height,0));
                SyncPicking();if(Physics.Raycast(ray,out var hit,40,1<<30)){var marker=hit.collider.GetComponentInParent<CityBuildingMarker>();if(marker!=null)selected=CitySelection.Find(city.cityBuildings,marker.id,selected);}Event.current.Use();
            }
            if(immersive){
                if(interactive&&image.Contains(Event.current.mousePosition)&&Event.current.type==EventType.ScrollWheel){motion.Magnify(-Event.current.delta.y*.06f);Event.current.Use();}
                return selected;
            }
            if(theme.Button(new Rect(rect.x+10,rect.yMax-34,70,26),"Rotate ↶"))motion.Rotate(-30);
            if(theme.Button(new Rect(rect.x+86,rect.yMax-34,70,26),"Rotate ↷"))motion.Rotate(30);
            if(theme.Button(new Rect(rect.x+162,rect.yMax-34,120,26),showDistrictNames?"Hide names":"District names"))showDistrictNames=!showDistrictNames;
            theme.OneLine(new Rect(rect.x+294,rect.yMax-33,rect.width-304,27),"Select a building · live queues",theme.Small);return selected;
        }
        public void Dispose()
        {
            if(ambient!=null)ambient.Stop();if(camera!=null)camera.targetTexture=null;
            if(texture!=null){texture.Release();if(Application.isPlaying)UnityEngine.Object.Destroy(texture);else UnityEngine.Object.DestroyImmediate(texture);}
            if(stage!=null){if(Application.isPlaying)UnityEngine.Object.Destroy(stage);else UnityEngine.Object.DestroyImmediate(stage);}
            art.Dispose();
        }
    }
}
