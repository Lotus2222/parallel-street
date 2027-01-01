using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        // Hipped shell on a rectangular bearing, including the two end pitches.
        static void Hip(float x,float y,float z,float rx,float rz,float rise,int color){
            V o=At(x,y,z);
            float r=Max(.25f,rx-rz*.893f);
            B(x,y-.066f,z,2*rx,.168f,2*rz,Tone(color,.73f),slate);
            Tube(o+At(-r,rise,0),o+At(r,rise,0),.102f,Tone(color,1.22f),rail,10,-1,true);
            for(int s=-1;s<=1;s+=2){
                V a=o+At(-rx,0,s*rz),b=o+At(rx,0,s*rz);
                V u=o+At(-r,rise,0),v=o+At(r,rise,0);
                V hip=s==1?v:u;
                Quad(a,b,v,u,color,slate,At(0,rz,s*rise).normalized);
                V near=o+At(rx*s,0,rz),back=o+At(rx*s,0,-rz);
                if(s>0)Face(near,back,hip,Tone(color,.89f),slate);
                else Face(back,near,hip,Tone(color,.89f),slate);
                Edge(near,hip,.144f,Tone(color,1.13f),rail);
                Edge(back,hip,.144f,Tone(color,1.13f),rail);
                int n=CeilToInt(rx*2/.545f);
                for(int k=1;k<n;k++){
                    float dx=rx*(k*2f/n-1);
                    float t=Min(1,(rx-Abs(dx))/(rx-r));
                    V p=o+At(dx,.017f,s*rz);
                    Edge(p,p+At(0,rise*t,-s*rz*t),.035f,Tone(color,1.41f),rail);
                }
                for(int j=1;j<=6;j++){
                    float t=j/7f;
                    Edge(V.Lerp(near,hip,t),V.Lerp(back,hip,t),.036f,Tone(color,.77f),rail);
                }
                Tube(a,b,.081f,Tone(color,.81f),rail,8,-1,true);
            }
        }
        static void RoofLine(int i,int a){
            var seed=Random.state;
            Random.InitState(567331+i*110+a);
            float h=i==0?(3+a%3)*3.06f:i==1?(a%3==0?7.67f:4.34f):
                i==3?3.22f+2.94f*(3+a%3):
                i==6?(a%2==0?2:3)*3.15f:(a%3==0?5.94f:3.18f);
            if(i==0){
                int tint=Pick(0x735455,0x7b493a,0x514d47);
                float rise=1.42f;
                Hip(0,h+.233f,-3.49f,5.864f,3.966f,rise,tint);
                float u=a%2==0?-3.41f:2.679f;
                B(u,h+rise*.699f,-3.29f,.762f,rise*1.413f,.986f,0x8c4f37,brickwork);
                B(u,h+rise*1.412f,-3.29f,.913f,.169f,1.15f,trim[i],stone);
            }else if(i==6){
                for(int j=-1;j<=1;j++){
                    float x=4.79f*j;
                    V rear=At(x,h+2.518f,-1.71f),front=At(x,h+1.375f,2.227f);
                    Edge(rear,front,.128f,bottle,rail);
                    Tube(At(x,h,-1.671f),rear,.079f,bottle,rail);
                    Edge(At(x,h+.17f,.87f),front,.093f,bottle,rail);
                    if(j!=0)Edge(At(x,h+.31f,-1.678f),At(x,h+1.631f,.89f),.078f,bottle,rail);
                }
                for(int j=0;j<4;j++)B(0,h+2.446f-j*.348f,-1.642f+1.182f*j,11.31f,.106f,.132f,bottle,rail);
            }else if(i==3){
                B(0,h+.119f,-1.31f,11.637f,.224f,5.046f,lead,rail);
                B(0,h+.231f,1.137f,11.641f,.189f,.152f,0xa6afae,rail);
                for(int j=-4;j<=4;j++)
                    B(1.337f*j,h+.588f,1.134f,.056f,.75f,.054f,lead,rail);
                B(0,h+.95f,1.133f,10.763f,.064f,.061f,lead,rail);
                for(int s=-1;s<=1;s+=2)B(s*3,h+1.524f,-4.71f,3.862f,.216f,4.319f,0x6e787c,rail);
            }else if(i==7){
                Tube(At(0,h+3.323f,-7.38f),At(0,h+3.323f,1.621f),.193f,0x503a22,oak,10,-1,true);
                for(int k=-2;k<=2;k++){
                    if(k==0)continue;
                    float a0=k*1.27f;
                    float v=2.841f-Abs(a0)*.544f;
                    B(a0,h+v*.5f,.101f,.119f,v,.193f,0x503720,oak);
                }
            }else{
                for(int s=-1;s<=1;s+=2){
                    B(s*5.741f,h+.296f,-3.49f,.206f,.372f,7.316f,trim[i],wall);
                    B(0,h+.281f,-3.49f+s*3.581f,11.621f,.369f,.167f,render[i],wall);
                    B(0,h+.486f,-3.49f+s*3.581f,11.668f,.091f,.279f,trim[i],rail);
                }
            }
            Random.state=seed;
        }
    }
}
