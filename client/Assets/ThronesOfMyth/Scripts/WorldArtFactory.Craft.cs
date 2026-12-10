using System.Collections.Generic;
using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class WorldArtFactory
    {
        private readonly Dictionary<string,Mesh> craftMeshes=new Dictionary<string,Mesh>();
        private readonly Dictionary<Color,Material> roofMaterials=new Dictionary<Color,Material>();
        private Material RoofMaterial(Color tint)
        {
            if(!roofMaterials.TryGetValue(tint,out var material))
            {
                material=new Material(MaterialFor(tint));material.name="Painted fired tiles";
                var painted=TimberRoadPresentation.Enabled?TimberRoadPresentation.TerracottaRoofMap:null;
                material.mainTexture=painted!=null?painted:Resources.Load<Texture2D>("Art/RoofTiles");
                if(painted!=null)material.mainTextureScale=new Vector2(2.8f,2.8f);
                roofMaterials[tint]=material;
            }
            return material;
        }
        private Transform Craft(Transform parent,string key,CraftGeometry data,Vector3 at,Vector3 scale,Material material)
        {
            if(!craftMeshes.TryGetValue(key,out var mesh))
            {
                var v=new Vector3[data.Vertices.Count];var uv=new Vector2[v.Length];for(int i=0;i<v.Length;i++){var p=data.Vertices[i];v[i]=new Vector3(p.X,p.Y,p.Z);uv[i]=new Vector2(p.U,p.V);}
                mesh=new Mesh{name="Original crafted "+key};mesh.vertices=v;mesh.uv=uv;mesh.SetTriangles(data.Triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();craftMeshes[key]=mesh;authoredMeshes.Add(mesh);
            }
            var obj=new GameObject(mesh.name);obj.transform.SetParent(parent,false);obj.transform.localPosition=at;obj.transform.localScale=scale;obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=material;return obj.transform;
        }
        private Transform CraftedRoof(Transform parent,string culture,Vector3 at,float width,float depth,Color color)
        {string key="roof-"+culture;return Craft(parent,key,craftMeshes.ContainsKey(key)?null:CraftGeometry.Roof(culture),at,new Vector3(width,1,depth),RoofMaterial(color));}
        public void Meadow(Transform parent,Vector3 at,int variant,float scale,Color tint)
        {string key="meadow-"+(variant%4);Craft(parent,key,craftMeshes.ContainsKey(key)?null:CraftGeometry.Meadow(variant%4),at,Vector3.one*scale,MaterialFor(tint));}
        private Transform ArrowVolley(Transform parent,int count)
        {
            var root=new GameObject("Bounded formation volley").transform;root.SetParent(parent,false);
            for(int i=0;i<count;i++)Craft(root,"arrow",craftMeshes.ContainsKey("arrow")?null:CraftGeometry.Arrow(),new Vector3((i-(count-1)*.5f)*.22f,(i%2)*.06f,0),Vector3.one,MaterialFor(bronze));return root;
        }
        private Transform Vessel(Transform parent,Vector3 at,float scale,Color tint)
        {return Craft(parent,"vessel",craftMeshes.ContainsKey("vessel")?null:CraftGeometry.Vessel(),at,Vector3.one*scale,MaterialFor(tint));}
        public void CivicDressing(Transform parent,string culture)
        {
            if(culture=="greek")
            {
                var gateRoot=new GameObject("Greek civic gate").transform;gateRoot.SetParent(parent,false);gateRoot.localPosition=new Vector3(0,0,-7);Imported(gateRoot,"GreekGatehouse",MythInterfaceTheme.Teal);
                foreach(var at in new[]{new Vector3(-5.5f,0,-5.6f),new Vector3(5.5f,0,-5.6f),new Vector3(-5.5f,0,5.6f),new Vector3(5.5f,0,5.6f)})
                {var home=new GameObject("Residential courtyard · scenery").transform;home.SetParent(parent,false);home.localPosition=at;home.localScale=Vector3.one*.68f;Imported(home,"GreekHome",MythInterfaceTheme.Teal);}
            }
            else foreach(var at in new[]{new Vector3(-5.5f,0,-5.6f),new Vector3(5.5f,0,-5.6f),new Vector3(-5.5f,0,5.6f),new Vector3(5.5f,0,5.6f)})
                ResidentialCourt(parent,culture,at);
            for(int side=-1;side<=1;side+=2)
            {
                if(culture!="greek")
                {var gate=new GameObject("Culture gatehouse").transform;gate.SetParent(parent,false);gate.localPosition=new Vector3(side*1.0f,0,-7.0f);
                Box(gate,0,.65f,0,.65f,1.3f,.65f,stone);CraftedRoof(gate,culture,new Vector3(0,1.35f,0),1.0f,.95f,bronze);}
                Vessel(parent,new Vector3(side*1.7f,.05f,-5.5f),.45f,new Color(.58f,.30f,.18f));
                for(int i=0;i<5;i++)Meadow(parent,new Vector3(side*5.8f,.03f,-4.8f+i*1.8f),i,.8f,new Color(.38f,.47f,.25f));
            }
            for(int i=-2;i<=2;i++){var bench=new GameObject("Public stone bench").transform;bench.SetParent(parent,false);bench.localPosition=new Vector3(i*1.1f,.08f,6.25f);Box(bench,0,.22f,0,.65f,.12f,.22f,stone);for(int side=-1;side<=1;side+=2)Box(bench,side*.22f,.10f,0,.12f,.22f,.2f,darkStone);}
        }
        private void WorksiteDressing(Transform root,string resource)
        {
            // Food clearings: one rear-edge wheat sheaf instead of a dense vessel row; keeps the gather pad clear.
            if(resource=="food")
            {
                var sheaf=new GameObject("WheatSheafStack").transform;sheaf.SetParent(root,false);
                sheaf.localPosition=new Vector3(1.12f,0,.98f);sheaf.localRotation=Quaternion.Euler(0,28f,0);
                if(!ImportedPbrCandidate(sheaf,"WheatSheafStack",1.4f))
                {UnityEngine.Object.Destroy(sheaf.gameObject);for(int i=0;i<3;i++)Vessel(root,new Vector3(.70f+i*.24f,0,.95f),.42f,new Color(.66f,.43f,.24f));}
            }
            if(resource=="wood")
            {
                if(TimberRoadPresentation.Enabled)TimberRoadWoodYard(root);
                else{CraftedRoof(root,"norse",new Vector3(.75f,1.1f,.85f),1.0f,.95f,timber);for(int side=-1;side<=1;side+=2)Pillar(root,.75f+side*.35f,.55f,.85f,.08f,1.1f,timber);}
            }
            if(resource=="food"&&TimberRoadPresentation.Enabled)
            {
                Box(root,0,.02f,1.05f,1.6f,.04f,.55f,TimberRoadPresentation.WornEarth);
                for(int i=0;i<3;i++)Vessel(root,new Vector3(-.55f+i*.45f,.02f,1.15f),.38f,new Color(.66f,.43f,.24f));
            }
            if(resource=="stone"&&TimberRoadPresentation.Enabled)
            {
                Box(root,.95f,.55f,-.2f,.08f,1.1f,.08f,timber);Box(root,1.05f,.95f,-.2f,.55f,.08f,.08f,timber);
                var block=Box(root,1.15f,.35f,-.2f,.35f,.18f,.28f,stone);
                var stoneArm=new GameObject("Quarry boom").transform;stoneArm.SetParent(root,false);stoneArm.localPosition=new Vector3(1.05f,.95f,-.2f);
                Box(stoneArm,.2f,0,0,.5f,.06f,.06f,timber);
                var suspended=Box(stoneArm,.4f,-.4f,0,.28f,.16f,.22f,stone);
                var stoneMotion=root.gameObject.GetComponent<ResourceSiteMotion>()??root.gameObject.AddComponent<ResourceSiteMotion>();
                stoneMotion.resource="stone";stoneMotion.hoistArm=stoneArm;stoneMotion.hoistLoad=suspended;stoneMotion.workProps=new[]{block};
            }
            if(resource=="gold"&&TimberRoadPresentation.Enabled)
            {
                Box(root,.9f,.08f,.85f,.7f,.05f,.45f,new Color(.55f,.42f,.24f));
                var ingots=new Transform[3];
                for(int i=0;i<3;i++)ingots[i]=Box(root,.7f+i*.18f,.16f,.85f,.14f,.08f,.14f,new Color(.90f,.68f,.22f));
                var goldMotion=root.gameObject.GetComponent<ResourceSiteMotion>()??root.gameObject.AddComponent<ResourceSiteMotion>();
                goldMotion.resource="gold";goldMotion.workProps=ingots;goldMotion.hoistLoad=ingots[1];
            }
            if(resource=="mana"&&TimberRoadPresentation.Enabled)
            {
                var glow=Ball(root,0,.55f,-1.05f,.28f,.28f,.28f,new Color(.55f,.42f,.90f));
                var pulse=root.gameObject.GetComponent<ResourceSiteMotion>();
                if(pulse==null)pulse=root.gameObject.AddComponent<ResourceSiteMotion>();
                pulse.resource="mana";pulse.hoistLoad=glow;
            }
            if(resource=="stone"||resource=="gold"||resource=="mana")Sculpt(root,"arch",new Vector3(0,.4f,-1.04f),new Vector3(.50f,.62f,.7f),stone);
        }
        private void TimberRoadWoodYard(Transform root)
        {
            // Illustrated mill already paints hoist, blade and log stacks — do not duplicate machinery.
            if (TimberRoadSprites.Available(TimberRoadSprites.TimberMill))
            {
                TimberRoadSprites.Place(root, TimberRoadSprites.TimberMill, Vector3.zero, 3.6f, 0f, 1.5f);
                Box(root, 0f, 0.02f, -1.05f, 2.0f, 0.04f, 0.9f, TimberRoadPresentation.ApronEarth);
                return;
            }
            // Sloping roof, triangular crane, individually readable logs and open loading apron.
            Box(root,0,.02f,-1.15f,2.2f,.04f,1.0f,TimberRoadPresentation.ApronEarth);
            CraftedRoof(root,"greek",new Vector3(.55f,1.35f,.55f),1.55f,1.25f,TimberRoadPresentation.Terracotta);
            for(int side=-1;side<=1;side+=2)Pillar(root,.55f+side*.55f,.7f,.55f,.09f,1.35f,TimberRoadPresentation.TimberYard);
            Box(root,.55f,.55f,.55f,1.1f,.08f,.95f,TimberRoadPresentation.TimberYard);
            var yardLogs=new Transform[6];
            for(int log=0;log<6;log++)
            {
                float row=log/3,col=log%3;
                var at=Pillar(root,-.85f+col*.30f,.18f+row*.26f,-1.05f-row*.08f,.20f+col*.02f,.78f+row*.08f,TimberRoadPresentation.TimberYard);
                at.localRotation=Quaternion.Euler(90,8f+log*11f,0);
                // Bark end rings so each log reads as a separate cut.
                Ball(at,0,1f,0,.55f,.08f,.55f,new Color(.48f,.34f,.18f));
                Ball(at,0,-1f,0,.55f,.08f,.55f,new Color(.42f,.30f,.16f));
                yardLogs[log]=at;
            }
            var crane=new GameObject("Timber yard hoist").transform;crane.SetParent(root,false);crane.localPosition=new Vector3(1.05f,0,-.55f);
            Pillar(crane,0,.85f,0,.1f,1.7f,TimberRoadPresentation.TimberYard);
            Box(crane,.45f,1.55f,0,.95f,.08f,.08f,TimberRoadPresentation.TimberYard);
            Box(crane,.05f,1.55f,0,.08f,.08f,.55f,TimberRoadPresentation.TimberYard);
            var arm=new GameObject("Hoist arm").transform;arm.SetParent(crane,false);arm.localPosition=new Vector3(.55f,1.5f,0);
            Box(arm,.2f,0,0,.55f,.06f,.06f,TimberRoadPresentation.RestrainedBronze);
            var load=Box(arm,.45f,-.55f,0,.28f,.22f,.28f,TimberRoadPresentation.TimberYard);
            Box(root,1.15f,.55f,.15f,.08f,1.0f,.08f,stone);
            var blade=Ball(root,1.15f,.95f,.15f,.42f,.08f,.42f,new Color(.62f,.64f,.68f));blade.localRotation=Quaternion.Euler(90,0,0);
            var motion=root.gameObject.GetComponent<ResourceSiteMotion>()??root.gameObject.AddComponent<ResourceSiteMotion>();
            motion.resource="wood";motion.hoistArm=arm;motion.hoistLoad=load;
            motion.workProps=yardLogs;
            Box(root,1.25f,1.55f,.55f,.04f,.45f,.28f,TimberRoadPresentation.Lapis);
        }
        /// <summary>
        /// Sparse settlement-edge accents. Offset from the hut center so selection rings and click pads stay free.
        /// </summary>
        private void SettlementTradeAccents(Transform root)
        {
            var fence=new GameObject("TimberFencePost").transform;fence.SetParent(root,false);
            fence.localPosition=new Vector3(-1.35f,0,-1.05f);fence.localRotation=Quaternion.Euler(0,12f,0);
            if(!ImportedPbrCandidate(fence,"TimberFencePost",1.2f))UnityEngine.Object.Destroy(fence.gameObject);
            var jars=new GameObject("ClayAmphoraStack").transform;jars.SetParent(root,false);
            jars.localPosition=new Vector3(1.28f,0,-.85f);jars.localRotation=Quaternion.Euler(0,-35f,0);
            if(!ImportedPbrCandidate(jars,"ClayAmphoraStack",1.3f))
            {UnityEngine.Object.Destroy(jars.gameObject);Vessel(root,new Vector3(1.15f,.05f,-.8f),.4f,new Color(.62f,.32f,.18f));}
        }
        private void DisposeCraft(){foreach(var m in foliageMaterials.Values)Object.Destroy(m);foliageMaterials.Clear();foreach(var m in roofMaterials.Values)Object.Destroy(m);roofMaterials.Clear();craftMeshes.Clear();}
    }
}
