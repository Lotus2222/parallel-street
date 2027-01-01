using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Colonne(V p){
            V a(float y)=>p+V.up*y;
            int c=0x28312c;
            Tube(p,a(.3f),.951f,c,rail,28,.859f,true);
            Tube(a(.3f),a(2.781f),.834f,0xaaa394,wall,32,-1,true);
            foreach(float y in new[]{.34f,.486f,2.636f,2.79f})Disc(a(y),.886f,.077f,c,rail,32);
            for(int j=0;j<6;j++){
                V radial=Polar(PI*j/3+PI*.167f);
                V right=V.Cross(radial,V.up);
                Imprint(new[]{28,29,35,30,28,35}[j],a(1.567f)+radial*.84f,right*.895f,V.up*1.85f);
                Tube(a(.46f)+radial*.828f+right*.462f,a(2.7f)+radial*.828f+right*.462f,.035f,c,rail,8);
            }
            Tube(a(2.8f),a(2.993f),.861f,c,rail,28,1.068f,true);
            Tube(a(2.993f),a(3.517f),1.068f,c,rail,28,.534f,true);
            Tube(a(3.517f),a(3.744f),.534f,c,rail,28,.076f,true);
            Disc(a(3.799f),.138f,.206f,c,rail,16);
        }
        // A single body shell swept through elliptical sections. Leave the fenders
        // proud of the doors, with solid running boards and a divided rear screen.
        static void Berline(int c){
            int chrome=0xcccac1;
            void Coach(float[] xs,float[] width,float[] hi,float floor,int kind,int color){
                V Point(int i,int j){
                    float f=j*PI/12;
                    float ty=Sin(f),tx=Cos(f);
                    return At(xs[i],(hi[i]+floor)*.5f+Sign(ty)*Pow(Abs(ty),.624f)*(hi[i]-floor)*.5f,
                        width[i]*Sign(tx)*Pow(Abs(tx),.611f));
                }
                for(int n=0;n<xs.Length;n++)for(int j=0;j<24;j++){
                    V a=Point(n,j),b=Point(n,j+1);
                    if(n>0)Quad(a,b,Point(n-1,j+1),Point(n-1,j),color,kind);
                    if(n==0||n==xs.Length-1)Face(At(xs[n],(hi[n]+floor)*.5f,0),a,b,color,kind);
                }
            }
            Coach(new[]{-2.08f,-1.969f,-1.52f,-1.06f,.61f,1.57f,1.981f,2.082f},
                new[]{.46f,.657f,.813f,.837f,.826f,.78f,.65f,.491f},
                new[]{.651f,.793f,.915f,.974f,.96f,.844f,.703f,.665f},.308f,190,c);
            Coach(new[]{-1.69f,-1.302f,-1.008f,-.713f,.049f,.339f,.585f},
                new[]{.496f,.676f,.703f,.714f,.712f,.695f,.614f},
                new[]{.907f,1.312f,1.477f,1.546f,1.498f,1.344f,.922f},.827f,pane,0x343737);
            Coach(new[]{-1.106f,-.854f,-.591f,.104f,.326f},new[]{.543f,.704f,.724f,.685f,.596f},
                new[]{1.459f,1.544f,1.604f,1.583f,1.472f},1.432f,190,c);
            Tube(At(-1.651f,.931f,0),At(-1.061f,1.474f,0),.032f,c,190,8);
            Tube(At(.644f,.962f,0),At(1.963f,.775f,0),.026f,chrome,191,8);
            for(int s=-1;s<=1;s+=2){
                Tube(At(-1.573f,.891f,s*.684f),At(-.984f,1.47f,s*.619f),.091f,c,190,8);
                Tube(At(.593f,.921f,s*.671f),At(.207f,1.463f,s*.631f),.05f,c,190,8);
                Tube(At(-.434f,.923f,s*.727f),At(-.414f,1.5f,s*.708f),.042f,c,190,8);
                Thin(-.301f,.913f,.761f*s,2.139f,.034f,.049f,chrome,191);
                Thin(-.066f,.372f,.832f*s,2.169f,.081f,.143f,soot);
                Thin(.075f,.738f,.824f*s,.174f,.031f,.038f,chrome,191);
                Thin(2.068f*s,.383f,0,.157f,.117f,1.472f,chrome,191);
                Tube(At(1.603f,.719f,.627f*s),At(1.984f,.679f,.624f*s),.14f,c,190,12,.114f,true);
                Tube(At(1.975f,.68f,.624f*s),At(2.007f,.679f,.624f*s),.101f,milk,glow,12,-1,true);
                for(int k=-1;k<=1;k+=2){
                    V hub=At(1.284f*k,.329f,.773f*s);
                    Tube(hub-V.forward*.133f*s,hub+V.forward*.129f*s,.328f,0x161518,192,24,-1,true);
                    Tube(hub+V.forward*.129f*s,hub+V.forward*.153f*s,.179f,chrome,191,16,-1,true);
                    Pod(hub+V.forward*.158f*s,.139f,.139f,.038f,0x807d71,191,12);
                    V Wing(int i,int j){
                        float t=PI*i/22;
                        float curve=k*.089f*Sin(t);
                        float angle=PI*j/6;
                        return hub+At(curve+(.537f+.175f*Cos(angle))*Cos(t),(.423f+.128f*Cos(angle))*Sin(t),s*(.003f+.222f*Sin(angle)));
                    }
                    for(int j=0;j<22;j++){
                        for(int t=0;t<12;t++)Quad(Wing(j,t),Wing(j+1,t),Wing(j+1,t+1),Wing(j,t+1),c,190);
                        Tube(Wing(j,4),Wing(j+1,4),.012f,chrome,191,6);
                    }
                    foreach(int edge in new[]{0,22})for(int t=0;t<12;t++)Face(Wing(edge,t),Wing(edge,t+1),(Wing(edge,0)+Wing(edge,6))*.5f,c,190);
                }
            }
            Thin(2.09f,.574f,0,.062f,.267f,.718f,soot);
            for(int i=-5;i<=5;i++)Thin(2.126f,.585f,i*.062f,.03f,.239f,.021f,chrome,191);
            for(int s=-1;s<=1;s+=2)Thin(-.38f,.678f,s*.843f,.02f,.387f,.018f,soot);
        }
    }
}
