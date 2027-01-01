using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        // Bake the actual street-facing silhouette in short runs. Local home axes
        // are mirrored, the slope isn't. Do this before combining or clearing meshes.
        const float stepZ=.1875f, startZ=-14, wallEdge=3.045f;
        const int columns=352;
        static float[,] edge;
        public static void StartKerbs(){
            edge=new float[2,columns];
            for(int s=0;s<2;s++)for(int k=0;k<columns;k++)edge[s,k]=wallEdge;
        }
        public static void CollectKerbs(){
            if(edge==null)return;
            var world=new V[pts.Count];
            for(int j=0;j<pts.Count;j++){
                V p=local.MultiplyPoint3x4(pts[j]);
                p.y-=G(p.z);
                world[j]=p;
            }
            // Clip each intersecting triangle to controller height rather than
            // projecting a high limb or an awning down to the pavement.
            const float top=2.48f,foot=.136f;
            V[] work=new V[8],polygon=new V[8];
            int Cut(V[] src,int n,V[] dst,float y,bool above){
                int count=0;
                for(int i=0;i<n;i++){
                    V u=src[(i+n-1)%n],v=src[i];
                    bool a=above?u.y>=y:u.y<=y,b=above?v.y>=y:v.y<=y;
                    if(a!=b)dst[count++]=V.Lerp(u,v,(y-u.y)/(v.y-u.y));
                    if(b)dst[count++]=v;
                }
                return count;
            }
            bool nar=mat&&mat.name=="Pomegranate";
            bool ridge=mat&&mat.name=="Shambhala";
            bool arles=mat&&mat.shader.name=="Lane/Arles";
            bool softLeaves=mat&&mat.name=="Sunshower";
            for(int j=0;j<idx.Count;j+=3){
                // A spray's transparent corners can extend a metre beyond
                // the twigs. The branches, rocks and wood still block travel.
                if(nar&&Nar.Soft((int)ids[idx[j]].x))continue;
                if(ridge&&Shambhala.Soft((int)ids[idx[j]].x))continue;
                if(arles&&Walk.ArlesDetail((int)ids[idx[j]].x))continue;
                if(softLeaves&&Sunshower.SoftPlant((int)ids[idx[j]].x))continue;
                V a=world[idx[j]],b=world[idx[j+1]],c=world[idx[j+2]];
                V lo=V.Min(a,V.Min(b,c)),hi=V.Max(a,V.Max(b,c));
                if(lo.y>top||hi.y<foot||lo.z>=52||hi.z<startZ||lo.x>=wallEdge||hi.x<=-wallEdge)continue;
                if(hi.y>top||lo.y<foot){
                    polygon[0]=a;polygon[1]=b;polygon[2]=c;
                    int n=Cut(polygon,3,work,top,false);
                    n=Cut(work,n,polygon,foot,true);
                    if(n==0)continue;
                    lo=hi=polygon[0];
                    for(int i=1;i<n;i++){lo=V.Min(lo,polygon[i]);hi=V.Max(hi,polygon[i]);}
                }
                // Perimeter walls and the centre-line ball have separate limits.
                float dist=lo.x>=0?lo.x:-hi.x;
                if(dist<1.32f)continue;
                int s=lo.x>=0?1:0;
                int a0=Max(0,FloorToInt((lo.z-startZ)/stepZ)),b0=Min(columns-1,FloorToInt((hi.z-startZ)/stepZ));
                for(int k=a0;k<=b0;k++)edge[s,k]=Min(edge[s,k],Floor((dist-.0375f)*20)*.05f);
            }
        }
        public static void EndKerbs(){
            var t=new GameObject("Street clearance").transform;
            t.SetParent(parent,false);
            for(int s=0;s<2;s++){
                for(int a=0;a<columns;){
                    float depth=edge[s,a];
                    int b=a+1;
                    while(b<columns&&Abs(depth-edge[s,b])<.074f){depth=Min(depth,edge[s,b]);b++;}
                    if(depth<wallEdge){
                        float z=startZ+(a+b)*.5f*stepZ;
                        var box=t.gameObject.AddComponent<BoxCollider>();
                        box.center=At((s==0?-1:1)*(depth+3.14f)*.5f,G(z)+1.12f,z);
                        box.size=At(3.14f-depth,3.4f+(b-a)*stepZ*.072f,(b-a)*stepZ+.012f);
                    }
                    a=b;
                }
            }
            edge=null;
        }
    }
}
