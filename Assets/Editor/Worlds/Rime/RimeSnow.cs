using UnityEngine;
using V=UnityEngine.Vector3;


public static partial class BuildLane
{
    static partial class Rime
    {
        static void Snowfall(Transform root){
            Folder("RI   Snowfall",root);
            Begin("RI   Boiler house");
            foreach(float x in new[]{54,63}){
                V p=new V(x,floor,126);
                Tube(p,p+V.up*44,2.18f,0x737374,cast,23,1.34f,true);
                for(int j=0;j<3;j++){
                    float t=42-4*j;
                    Tube(p+V.up*t,p+V.up*(t+2),1.4f+.078f*j,0x8d5040,iron,23,1.369f+.078f*j);
                }
            }
            Finish(false);
            Material saved=mat;
            mat=Surface("Vapour");
            Begin("RI   Low steam");
            void Breath(V start,float radius,float rise,float period,byte alpha){
                for(int j=0;j<17;j++){
                    int first=pts.Count;
                    for(int i=0;i<4;i++){
                        Pt(start,new V(radius,rise,period),0xe3e6e7,i,(j+.31f)/17);
                        paint[paint.Count-1]=new Color32(226,230,232,alpha);
                    }
                    Tri(first,first+1,first+2);Tri(first,first+2,first+3);
                }
            }
            Breath(new V(54,floor+44,126),9,16,19,125);
            Breath(new V(63,floor+44,126),7.2f,12,16,124);
            Breath(new V(.321f,floor+5.05f,86.88f),2.05f,5,8.4f,62);
            Breath(P(-2.57f,6.78f,1.17f),.396f,1.8f,3.72f,49);
            Breath(P(2.83f,20.29f,1.13f),.71f,2.57f,4.42f,49);
            Finish(false);
            mat=Surface("Flurry");
            Begin("RI   Falling snow");
            for(int j=0;j<14200;j++){
                float span=j<3900?14:49;
                V p=new V(R(),R(),R())*span;
                float seed=R();
                int first=pts.Count;
                for(int corner=0;corner<4;corner++)Pt(p,V.up,white,corner+ (span>14?4:0),seed);
                Tri(first,first+1,first+2);Tri(first,first+2,first+3);
            }
            // The shader tiles each volume around the player, in world coordinates.
            // Keep it in the frustum at the back wall and the bottom of the hill.
            Pt(new V(-33,-36,-46),V.up,white,0);
            Pt(new V(33,36,84),V.up,white,0);
            Finish(false);mat=saved;
        }
    }
}
