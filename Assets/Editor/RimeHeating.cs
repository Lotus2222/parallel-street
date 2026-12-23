using UnityEngine;
using V=UnityEngine.Vector3;


public static partial class BuildLane
{
    static partial class Rime
    {
        // Sweep a round jacket through each bend. The four tangent arcs connect
        // the level runs and both uprights without exposed circular end caps.
        static void Arch(float r,int color,float radius,params V[] path){
            V a=path[0];
            for(int bend=1;bend<path.Length-1;bend++){
                V corner=path[bend],incoming=(corner-a).normalized,outgoing=(path[bend+1]-corner).normalized;
                V start=corner-incoming*radius,centre=start+outgoing*radius;
                V axis=V.Cross(incoming,outgoing).normalized;
                Mains(a,start,r,color);
                Tube(start-incoming*.092f,start-incoming*.011f,r*1.044f,0x565752,iron,16);
                int first=pts.Count;
                const int slices=16;
                for(int j=0;j<=9;j++){
                    float t=j*Mathf.PI/18;
                    V spoke=Mathf.Sin(t)*incoming-Mathf.Cos(t)*outgoing;
                    for(int i=0;i<slices;i++){
                        float angle=i*Mathf.PI*2/slices;
                        V n=axis*Mathf.Sin(angle)+spoke*Mathf.Cos(angle);
                        Pt(centre+radius*spoke+n*r,n,color,iron);
                        if(j==0)continue;
                        int u=first+j*slices+i,v=first+j*slices+(i+1)%slices;
                        Tri(u-slices,v-slices,u);Tri(u,v-slices,v);
                    }
                }
                a=corner+outgoing*radius;
                Tube(a+outgoing*.012f,a+outgoing*.091f,r*1.044f,0x565752,iron,16);
            }
            Mains(a,path[path.Length-1],r,color);
        }
    }
}
