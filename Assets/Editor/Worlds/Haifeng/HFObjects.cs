using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Haifeng {
            static void Stool(V p,int color,float ht=.39f){
                for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
                    V q=At(i,0,j);
                    Edge(p+q*.166f,p+Y*ht+q*.119f,.054f,color,painted);
                }
                B(p.x,p.y+ht-.024f,p.z,.354f,.064f,.354f,color,painted);
                B(p.x,p.y+ht+.008f,p.z,.305f,.007f,.305f,Tone(color,1.11f),painted);
                Disc(p+Y*(ht+.014f),.021f,.0021f,ox,rail,12);
                for(int i=-1;i<=1;i+=2){
                    B(p.x,p.y+.126f,p.z+i*.15f,.289f,.028f,.032f,color,painted);
                    B(p.x+i*.15f,p.y+.126f,p.z,.032f,.028f,.289f,color,painted);
                }
            }
            static void WheelHF(V p,float r,bool pedal=false){
                Loop(p,X*r,Y*r,pedal?.023f:.059f,tar,24);
                Loop(p,X*(r-.026f),Y*(r-.026f),pedal?.008f:.022f,alu,20);
                for(int j=0;j<(pedal?18:9);j++){
                    float t=tau*j/(pedal?18:9);
                    Tube(p,p+At(Cos(t),Sin(t),0)*r,pedal?.003f:.009f,alu,rail,5);
                }
                Tube(p-Z*(.061f),p+Z*(.061f),pedal?.031f:.069f,alu,rail,15,-1,true);
            }
            static void Scooter(int c){
                V rear=At(-.57f,.276f,0),front=At(.566f,.276f,0);
                WheelHF(rear,.219f);WheelHF(front,.219f);MotorTrim(c);
                Pod(At(-.441f,.48f,0),.474f,.201f,.209f,c,painted,18);
                Pod(At(-.357f,.689f,0),.43f,.082f,.186f,tar,rail,18);
                Pod(At(.548f,.521f,0),.269f,.055f,.086f,c,painted,14);
                B(.043f,.239f,0,.79f,.073f,.357f,tar,rail);
                B(.036f,.204f,0,.77f,.054f,.362f,c,painted);
                B(-.788f,.648f,0,.086f,.077f,.248f,vermilion,glow);
                B(-.875f,.478f,0,.045f,.111f,.204f,gold,painted);
                Edge(At(.302f,.275f,0),At(.405f,.865f,0),.154f,c,painted,.41f);
                Edge(At(.378f,.276f,0),At(.465f,.729f,0),.088f,c,painted,.374f);
                Tube(At(.401f,.642f,0),At(.312f,1.054f,0),.048f,alu,rail,10);
                Tube(At(.365f,1.038f,0),At(.563f,1.038f,0),.092f,c,painted,14,.077f,true);
                Pod(At(.447f,1.034f,0),.118f,.102f,.24f,c,painted,14);
                Pod(At(.552f,1.051f,0),.028f,.074f,.137f,0xf9deb4,glow,14);
                for(int s=-1;s<=1;s+=2){
                    Tube(front+Z*(.082f*s),At(.401f,.671f,.107f*s),.029f,alu,rail);
                    Tube(At(.385f,1.052f,0),At(.302f,1.052f,s*.346f),.025f,tar);
                    V mirror=At(.383f,1.264f,s*.318f);
                    Tube(At(.354f,1.055f,.213f*s),mirror,.011f,alu,rail);
                    Pod(mirror,.039f,.054f,.076f,dark,rail,10);
                    Pod(mirror-X*.019f,.024f,.039f,.06f,alu,pane,10);
                    Tube(At(-.812f,.301f,s*.138f),At(-.142f,.243f,s*.138f),.055f,ash,rail,10,-1,true);
                    Tube(At(-.866f,.702f,.103f*s),At(-.589f,.719f,.161f*s),.022f,alu,rail);
                }
                for(int i=-1;i<2;i+=2){
                    Tube(At(-.123f,.213f,.114f*i),At(-.235f,.004f,.148f*i),.017f,tar);
                    B(-.232f,.004f,.148f*i,.098f,.015f,.052f,tar,rail);
                }
            }
            static void Pedal(int c){
                V a=At(-.563f,.329f,0),b=At(.565f,.329f,0),crank=At(-.067f,.283f,0),saddle=At(-.236f,.888f,0),f=At(.41f,.836f,0);
                WheelHF(a,.305f,true);WheelHF(b,.305f,true);
                foreach(var edge in new[]{(a,saddle),(a,crank),(crank,saddle),(crank,f),(saddle-Y*.168f,f),(b,f),(f,f+Y*.225f)})
                    Tube(edge.Item1,edge.Item2,.021f,c,painted);
                Pod(saddle,.132f,.045f,.099f,tar,rail);
                Loop(crank,X*.105f,Y*.105f,.013f,alu);
                B(-.591f,.683f,0,.461f,.021f,.216f,alu,rail);
                Tube(f+Y*.214f-Z*.314f,f+Y*.214f+Z*.314f,.021f,alu);
                for(int j=0;j<6;j++)Loop(At(.617f,.714f+j*.039f,0),X*(.148f+j*.009f),Z*(.163f+j*.009f),.008f,dark,12);
                for(int j=0;j<16;j++){
                    V v=Polar(tau*j/16);
                    Tube(At(.617f,.714f,0)+v*.156f,At(.617f,.916f,0)+v*.2f,.006f,dark);
                }
            }
        }
    }
}
