using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public static partial class BuildLane {
    static partial class Sunrise {
        static void Quay(){
            Begin("IS Quai des brumes");
            Strip(2.33f,5.32f,-14,51.93f,-.003f,0xb5ada0,601);
            Box(P(-3.024f,19,-.12f),East(.254f),Up(.25f),new V(0,-.072f,1)*33,0xb8ae99,stone);
            Box(P(-2.916f,19,-3.812f),East(.342f),Up(3.74f),new V(0,-.072f,1)*33,0x645e57,stone);
            for(int k=0;k<66;k++){
                float z=-13.5f+k;
                V axis=new V(0,-.072f,1);
                Box(P(-3.034f,z,.106f),East(.321f),Up(.092f),axis*.497f,Tone(0xb4b0a2,R(.86f,1.16f)),stone);
                Box(P(-3.102f,z,-3.56f),East(.193f),Up(3.53f),axis*.501f,0x827972,stone);
            }
            B(5.41f,G(52)-1.51f,51.86f,17.31f,3.32f,.437f,0xa39a85,stone);
            for(int i=-3;i<14;i++)B(i+.26f,G(52)+.156f,51.86f,.992f,.188f,.602f,Tone(0xc8c4ad,R(.76f,1.09f)),stone);
            B(17,-5.08f,19,16,3.07f,66,0x70675d,stone);
            void Moor(V p,float h){
                Tube(p,p+Up(.138f),.173f,iron,metal,16,.154f,true);
                Tube(p+Up(.11f),p+Up(h),.108f,0x30434c,metal,16,.078f,true);
                Tube(p+Up(h-.109f),p+Up(h),.096f,0xa58158,metal,16,.083f,true);
                Tube(p+Up(h),p+Up(h+.075f),.132f,iron,metal,16,.089f,true);
                Tube(p+Up(h+.068f),p+Up(h+.116f),.091f,0x56656a,metal,16,.023f,true);
            }
            void Line(V a,V b,float sag){
                V last=a;
                for(int j=1;j<=20;j++){
                    float t=j/20f;
                    V p=V.Lerp(a,b,t)-Up(4*sag*t*(1-t));
                    Tube(last,p,.021f,iron,metal,6);
                    if(j%2==1)Tube(last,p,.027f,0x555348,metal,6,.021f);
                    last=p;
                }
            }
            for(int i=0;i<=22;i++){
                float z=i*2.98f-13.82f;
                V p=P(-3.066f,z,.191f);Moor(p,.707f);
                if(i>0&&i!=6&&i!=13&&i!=20)Line(p+Up(.647f),P(-3.066f,z-2.98f,.838f),.336f);
            }
            foreach(float z in new[]{-7.86f,6.42f,20.33f,35.31f,48.84f})Lamp(P(-2.607f,z));
            foreach(float z in new[]{-6.63f,8.77f,19.01f,30.41f,46.91f})Lamp(P(3.38f,z));
            Moor(P(-2.78f,51.86f,.23f),.42f);Moor(P(2.77f,51.86f,.23f),.42f);
            Finish();
            Begin("IS Fish market");
            foreach(float z in new[]{-3.96f,8.81f,18.01f,27.32f,39.81f,49.41f}){
                V p=P(3.332f,z);
                for(int k=0;k<3;k++){
                    V q=p+North((k%2)*.729f)+Up(k==2?.53f:0);
                    Box(q+Up(.24f),East(.428f),Up(.231f),North(.323f),0x614936,timber);
                    for(int j=0;j<4;j++)Box(q+Up(.083f+j*.132f),East(.462f),Up(.057f),North(.355f),Tone(0x976e46,R(.88f,1.23f)),timber);
                    for(int s=-1;s<=1;s+=2)B(q.x-.464f,q.y+.269f,q.z+s*.314f,.051f,.538f,.057f,pine,timber);
                }
                V c=p-North(.713f);
                Tube(c,c+Up(.421f),.303f,0x80563a,timber,20,.361f,true);
                Tube(c+Up(.42f),c+Up(.87f),.361f,0x936641,timber,20,.307f,true);
                foreach(float h in new[]{.052f,.257f,.678f,.819f})
                    Tube(c+Up(h),c+Up(h+.044f),.377f-Abs(.42f-h)*.129f,iron,metal,20);
            }
            Finish();
        }
        static void Lamp(V p){
            void Turn(float y,float h,float r,float end,int c,int kind=metal,int sides=12)=>Tube(p+Up(y),p+Up(y+h),r,c,kind,sides,end,true);
            Turn(-.084f,.25f,.214f,.175f,iron);Turn(.144f,.544f,.157f,.117f,iron);
            Turn(.663f,.109f,.158f,.093f,slate);Turn(.752f,2.24f,.072f,.043f,iron);
            for(int j=0;j<5;j++)Turn(2.71f+j*.064f,.037f,.078f,.078f,j%2==1?0xad8a5c:iron);
            Turn(2.98f,.142f,.068f,.205f,iron,metal,6);Turn(3.103f,.451f,.166f,.224f,0xefc891,lit,6);
            for(int i=0;i<6;i++){
                V v=Polar(i*PI/3);
                Tube(p+Up(3.081f)+v*.167f,p+Up(3.55f)+v*.225f,.014f,iron,metal,5);
            }
            Turn(3.548f,.073f,.267f,.25f,iron,metal,6);Turn(3.61f,.21f,.25f,.053f,slate,metal,6);
            Turn(3.81f,.158f,.041f,.012f,iron);
        }
        static void Tree(int id,float x,float z){
            Begin("IS Poplar "+id,x,G(z),z);
            float h=R(7.8f,10.8f);
            Tube(Up(-.166f),Up(.92f*h),.229f,0x514637,602,14,.063f,true);
            for(int i=0;i<34;i++){
                float angle=i*2.4f;
                V p=Up(h*(.31f+.019f*i));
                V end=p+Polar(angle)*R(.27f,1.26f)+Up(R(.44f,1.21f));
                Tube(p,end,.058f,0x514435,timber,6,.023f);
                for(int j=0;j<21;j++){
                    V a=Polar(R(0,6.28f)),b=Polar(R(0,6.28f));
                    V mid=end+a*R(.08f,.72f)+Up(R(-.29f,.72f));
                    V u=b*R(.123f,.398f),v=Up(R(.144f,.55f))+a*.14f;
                    int col=Pick(0x455e58,0x867e47,0x657253,0x535e42,0x756849,0x9b8854,0x415651);
                    V low=mid-u*.58f,high=mid+v*.94f+u*.43f;
                    int tone=Tone(col,R(.78f,1.16f));
                    Quad(low,mid+v*.61f-u*.81f,high,mid+u*.87f+v*.25f,tone,leaves);
                    Face(mid-u*.38f,mid+v*1.21f+u*.19f,mid+u*.34f,Tone(tone,1.23f),leaves);
                }
            }
            Finish();
        }
    }
}
