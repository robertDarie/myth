using UnityEngine;
namespace ThronesOfMyth
{
    public sealed partial class WorldView
    {
        private Mesh realmMesh;
        private float TerrainHeight(Vector2 p)
        {
            float edge=Mathf.Min(p.x,p.y,ReleaseVersion.WorldSize-p.x,ReleaseVersion.WorldSize-p.y);
            if(edge<1.5f||SceneryClearing(p))return 0;
            // Restrained cosmetic relief; authoritative movement/picking stays y=0.
            // Broad shallow basins plus deeper pit pockets; keep the highest surface at logical y=0.
            float broad=Mathf.PerlinNoise(p.x*.085f+19,p.y*.085f+7);
            float pit=Mathf.PerlinNoise(p.x*.21f+3,p.y*.21f+11);
            float pocket=Mathf.SmoothStep(.64f,.90f,pit);
            return -(.10f+.38f*broad+.52f*pocket*pocket)*Mathf.SmoothStep(0,1,(edge-1.5f)/2);
        }
        private void BuildRelief(Material material)
        {
            const int steps=128;int side=steps+1;
            var vertices=new Vector3[side*side];var uv=new Vector2[vertices.Length];var triangles=new int[steps*steps*6];
            for(int z=0;z<=steps;z++)for(int x=0;x<=steps;x++)
            {
                var p=new Vector2(x*(float)ReleaseVersion.WorldSize/steps,z*(float)ReleaseVersion.WorldSize/steps);int i=z*side+x;
                vertices[i]=new Vector3(p.x,TerrainHeight(p),p.y);uv[i]=new Vector2(x/(float)steps,z/(float)steps);
                if(x==steps||z==steps)continue;int t=(z*steps+x)*6;
                triangles[t]=i;triangles[t+1]=i+side;triangles[t+2]=i+side+1;triangles[t+3]=i;triangles[t+4]=i+side+1;triangles[t+5]=i+1;
            }
            realmMesh=new Mesh{name="Realm ground · sculpted surface"};realmMesh.vertices=vertices;realmMesh.uv=uv;realmMesh.triangles=triangles;realmMesh.RecalculateNormals();realmMesh.RecalculateBounds();
            var obj=new GameObject("Realm surface · logical collider remains on Ground");obj.transform.SetParent(transform,false);obj.AddComponent<MeshFilter>().sharedMesh=realmMesh;obj.AddComponent<MeshRenderer>().sharedMaterial=material;
        }
        private void BuildRealmDressing()
        {
            // Visible stone edge belongs inside the kingdom, not a second playable map.
            var rim=new Color(.38f,.42f,.34f);
            foreach(var at in new[]{new Vector3(ReleaseVersion.WorldSize/2f,.035f,.32f),new Vector3(ReleaseVersion.WorldSize/2f,.035f,ReleaseVersion.WorldSize-.32f)})art.Shape(scenery,PrimitiveType.Cube,at,new Vector3(ReleaseVersion.WorldSize-.5f,.07f,.22f),rim);
            foreach(var at in new[]{new Vector3(.32f,.035f,ReleaseVersion.WorldSize/2f),new Vector3(ReleaseVersion.WorldSize-.32f,.035f,ReleaseVersion.WorldSize/2f)})art.Shape(scenery,PrimitiveType.Cube,at,new Vector3(.22f,.07f,ReleaseVersion.WorldSize-.5f),rim);
            foreach(var center in new[]{new Vector2(10,24),new Vector2(32,58),new Vector2(57,12),new Vector2(70,49)})
            {
                float y=TerrainHeight(center);
                for(int i=0;i<3;i++)
                {
                    var at=new Vector3(center.x+(i-1)*.8f,y,center.y+.4f*(i%2));
                    art.Shape(scenery,PrimitiveType.Cylinder,at+Vector3.up*.16f,new Vector3(.9f,.16f,.9f),new Color(.60f,.59f,.46f));
                    art.Shape(scenery,PrimitiveType.Cylinder,at+Vector3.up*(.8f+i*.2f),new Vector3(.30f,.7f+i*.2f,.30f),new Color(.67f,.65f,.52f));
                }
                // Ruin lintels, all below the fog plane; no collectible or objective implied.
                art.Shape(scenery,PrimitiveType.Cube,new Vector3(center.x,y+2.1f,center.y),new Vector3(2.2f,.24f,.45f),new Color(.63f,.61f,.49f));
            }
            var random=new System.Random(919);
            for(int i=0;i<140;i++)
            {
                var p=new Vector2(2+(float)random.NextDouble()*(ReleaseVersion.WorldSize-4),2+(float)random.NextDouble()*(ReleaseVersion.WorldSize-4));
                if(SceneryClearing(p))continue;
                // Cooler limestone reading so rocks separate from meadow greens under the tuned sun.
                // Plant on sculpted height so bases follow slopes and pit rims instead of floating at y=0.
                art.EnvironmentModel(scenery,"BorderRock",new Vector3(p.x,TerrainHeight(p),p.y),.18f+(float)random.NextDouble()*.35f,new Color(.58f,.56f,.48f),(float)random.NextDouble()*360);
            }
            // Extra rim stones on the deepest pit pockets so sides read against the darker basin floor.
            for(int i=0;i<36;i++)
            {
                var p=new Vector2(4+(float)random.NextDouble()*(ReleaseVersion.WorldSize-8),4+(float)random.NextDouble()*(ReleaseVersion.WorldSize-8));
                if(SceneryClearing(p)||TerrainHeight(p)>-.42f)continue;
                float y=TerrainHeight(p);
                // Sparse Meshy pit ledges; keep count low so crowded-field tris stay near the sculpt baseline.
                art.EnvironmentModel(scenery,"PitLedge",new Vector3(p.x+.35f,y,p.y), .28f+(float)random.NextDouble()*.22f,new Color(.52f,.50f,.42f),(float)random.NextDouble()*360);
                art.EnvironmentModel(scenery,"PitFloor",new Vector3(p.x,y+.02f,p.y),.32f+(float)random.NextDouble()*.18f,new Color(.48f,.47f,.40f),(float)random.NextDouble()*360);
                art.EnvironmentModel(scenery,"BorderRock",new Vector3(p.x-.3f,y,p.y+.25f),.22f+(float)random.NextDouble()*.2f,new Color(.50f,.48f,.40f),(float)random.NextDouble()*360);
            }
            // Distinct scree boulders break repeated BorderRock silhouettes without enabling mass limestone kits.
            for(int i=0;i<28;i++)
            {
                var p=new Vector2(3+(float)random.NextDouble()*(ReleaseVersion.WorldSize-6),3+(float)random.NextDouble()*(ReleaseVersion.WorldSize-6));
                if(SceneryClearing(p))continue;
                art.EnvironmentModel(scenery,"ScreeBoulder",new Vector3(p.x,TerrainHeight(p),p.y),.22f+(float)random.NextDouble()*.28f,new Color(.56f,.54f,.46f),(float)random.NextDouble()*360);
            }
        }
    }
}
