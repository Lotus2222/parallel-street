using UnityEngine;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public static partial class BuildLane {
    // Triangle visibility check for depth ties. Only the first two surfaces
    // along a sampled ray are relevant. Ignore near-perpendicular crossings.
    sealed class SkinAudit {
        const int W=536,H=330;
        struct Fragment { public float z; public int id; }
        struct Mark {public string mesh;public V normal;public int kind;public Color32 color;public V centre;}
        Fragment[] front=new Fragment[W*H],back=new Fragment[W*H];
        List<Mark> items=new List<Mark>();
        Dictionary<string,int> areas=new Dictionary<string,int>();
        Dictionary<string,V> locations=new Dictionary<string,V>();
        sealed class Batch{
            public V[] p,cam;public int[] index;public Vector2[] type;public Color32[] tint;public Bounds bounds;public string mesh;
        }
        List<Batch> parts=new List<Batch>();
        void Draw(V a,V b,V c,int id){
            int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(W-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
            int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(H-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
            if(x0>x1||y0>y1)return;
            V h=b-a,g=c-a;float f=h.x*g.y-h.y*g.x;
            if(Abs(f)<.00001f)return;
            for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                float u=((x-a.x)*g.y-(y-a.y)*g.x)/f;
                float v=((y-a.y)*h.x-(x-a.x)*h.y)/f;
                if(u<.00001f||v<.00001f||u+v>.99999f)continue;
                float z=a.z+h.z*u+g.z*v;int i=x+W*y;
                if(z<=back[i].z)continue;
                Fragment next=new Fragment{z=z,id=id};
                if(z>=front[i].z){back[i]=front[i];front[i]=next;}
                else back[i]=next;
            }
        }
        void View(V eye,float yaw,float pitch){
            System.Array.Clear(front,0,front.Length);System.Array.Clear(back,0,back.Length);
            items.Clear();var q=Quaternion.Euler(pitch,yaw,0);var inv=Quaternion.Inverse(q);
            foreach(var batch in parts){
                V[] raw=batch.p,p=batch.cam;int[] indices=batch.index;
                if(V.Dot(q*V.forward,batch.bounds.center-eye)<-batch.bounds.extents.magnitude)continue;
                for(int j=0;j<raw.Length;j++){V c=inv*(raw[j]-eye);p[j]=new V(W*.5f+269*c.x/c.z,H*.5f+269*c.y/c.z,1/c.z);}
                for(int j=0;j<indices.Length;j+=3){
                    int a=indices[j],b=indices[j+1],c=indices[j+2];
                    V u=p[a],v=p[b],w=p[c];
                    if(u.z<=0||v.z<=0||w.z<=0||u.z>19||v.z>19||w.z>19)continue;
                    if((u.x<0&&v.x<0&&w.x<0)||(u.x>=W&&v.x>=W&&w.x>=W)||(u.y<0&&v.y<0&&w.y<0)||(u.y>=H&&v.y>=H&&w.y>=H))continue;
                    Draw(u,v,w,items.Count);
                    items.Add(new Mark{mesh=batch.mesh,kind=RoundToInt(batch.type[a].x),color=batch.tint[a],normal=V.Cross(raw[b]-raw[a],raw[c]-raw[a]).normalized,centre=(raw[a]+raw[b]+raw[c])/3});
                }
            }
            for(int i=0;i<W*H;i++){
                Fragment a=front[i],b=back[i];
                if(b.z==0||a.z-b.z>Max(.00000055f,.00032f*a.z*b.z))continue;
                Mark u=items[a.id],v=items[b.id];
                if(Abs(V.Dot(u.normal,v.normal))<.99994f)continue;
                if(u.mesh==v.mesh&&u.kind==v.kind&&u.color.Equals(v.color))continue;
                string A=u.mesh+"."+u.kind,B=v.mesh+"."+v.kind;
                V n=u.normal;string plane=Abs(n.x)>.98f?"X":Abs(n.z)>.98f?"Z":Abs(n.y)>.98f?"Y":"D";
                string key=(string.CompareOrdinal(A,B)<0?A+" / "+B:B+" / "+A)+" "+plane;
                areas.TryGetValue(key,out int hits);areas[key]=hits+1;
                if(hits==0)locations[key]=eye+q*new V(((i%W)-W*.5f)/269,((i/W)-H*.5f)/269,1)/a.z;
            }
        }
        public void Check(Walk walker,int world){
            var root=walker.BakeRoot(world-1);
            var objects=root.GetComponentsInChildren<MeshFilter>(true).ToList();
            foreach(var r in walker.sharedStreet){
                if(world==StreetIndex.Futuro&&r==walker.streetPaving)continue;
                if(world>=StreetIndex.FirstExtra&&r==walker.hillWall)continue;
                if(r.TryGetComponent<MeshFilter>(out var m))objects.Add(m);
            }
            foreach(var m in objects){
                var data=m.sharedMesh;if(!data||!data.isReadable)continue;
                var p=data.vertices;var matrix=m.transform.localToWorldMatrix;
                for(int i=0;i<p.Length;i++)p[i]=matrix.MultiplyPoint3x4(p[i]);
                if(data.uv.Length!=p.Length||data.colors32.Length!=p.Length)continue;
                parts.Add(new Batch{mesh=m.name,p=p,cam=new V[p.Length],index=data.triangles,type=data.uv,tint=data.colors32,bounds=m.GetComponent<Renderer>().bounds});
            }
            foreach(float z in new[]{-10f,-2,1,4.5f,9,16,20,24,30,37,44,49,51.4f}){
                foreach(float yaw in new[]{-63,0,63,172}){
                    View(new V(yaw<0?-.76f:.33f,G(z)+1.61f,z),yaw,z>48?4:-3);
                }
            }
            Debug.Log("SKIN "+world+" ties "+areas.Values.Sum()+" across "+areas.Count+" pairs");
            foreach(var pair in areas.OrderByDescending(x=>x.Value).Take(42))
                Debug.Log($"SURFACE {world} {pair.Value} {pair.Key} {locations[pair.Key].ToString("F3")}");
        }
    }
    public static void SurveyJoins(){
        EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        new SkinAudit().Check(walk,30);
    }
}
