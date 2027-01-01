using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static FellGround;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Moor {
            static void Weather(){
                var fog=Surface("FellVeil");
                Start("Rain and leaf litter");
                void Panel(V p,int k,float t){
                    int b=pts.Count;
                    Pt(p,A(-1,-1,0),0xffffff,k,t);Pt(p,A(1,-1,0),0xffffff,k,t);
                    Pt(p,A(1,1,0),0xffffff,k,t);Pt(p,A(-1,1,0),0xffffff,k,t);
                    Tri(b,b+1,b+2);Tri(b,b+2,b+3);
                }
                for(int k=0;k<10198;k++)Panel(A(R(-14,14),R(-8,9),R(-14,14)),1,R(0,10));
                for(int k=0;k<277;k++){
                    float z=R(-14.4f,89),x=R(-16,16);
                    Panel(A(x,Feet(x,z)+.099f,z),2,R(0,12));
                }
                group.gameObject.layer=29;Finish(false);
                var m=group.GetComponent<MeshRenderer>();
                m.sharedMaterial=fog;
                group.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(Z*37,V.one*394);
                for(int n=0;n<3;n++){
                    Start("Stratus "+n);
                    for(int i=0;i<33;i++){
                        float z=i<14?R(65,241):i<23?R(25,60):R(-81,79);
                        float x=i<14?R(-94,96):R(35,111)*(i%2==0?-1:1);
                        float y=i<14?R(-8,23)+n*4:R(-4,16);
                        Panel(A(x,y,z),3,R(0,61));
                    }
                    for(int j=0;j<11;j++){
                        float a=j*.592f+.17f*n;
                        Panel(A(Cos(a)*(75+n*62),26,Sin(a)*(75+n*62)+39),4,R(0,70));
                    }
                    for(int j=-6;j<=6;j++){
                        float x=j*17.8f;
                        Panel(A(x,-6.7f+R(-.51f,.591f),Stream(x)+R(-3,3)),5,R(1,90));
                    }
                    group.gameObject.layer=29;
                    Finish(false);group.GetComponent<MeshRenderer>().sharedMaterial=fog;
                    group.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(Z*35,V.one*540);
                }
            }
        }
    }
}
