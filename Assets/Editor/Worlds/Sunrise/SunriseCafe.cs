using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Sunrise {
        static void Cafe(){
            const int teal=0x254444,brass=0xe6c48b;
            B(0,1.65f,.191f,6.06f,3.33f,.341f,teal,timber);
            B(0,3.01f,.337f,6.19f,.649f,.27f,0x253c3c,timber);
            foreach(float y in new[]{2.74f,3.301f}){
                B(0,y,.484f,6.28f,.102f,.225f,0x456563,timber);
                B(0,y,.602f,6.22f,.019f,.012f,brass,painted);
            }
            // Four raised brass capitals, read from +Z.
            void Stroke(float x,params float[] xy){
                V Point(int i)=>new V(x-.36f*xy[i],2.84f+.36f*xy[i+1],.492f);
                for(int i=0;i+2<xy.Length;i+=2)Edge(Point(i),Point(i+2),.036f,brass,painted);
            }
            Stroke(.831f,.33f,.81f,.19f,1,-.19f,1,-.36f,.79f,-.36f,.22f,-.19f,0,.19f,0,.33f,.18f);
            Stroke(.277f,-.38f,0,0,1,.38f,0);Stroke(.277f,-.24f,.34f,.24f,.34f);
            Stroke(-.277f,-.31f,0,-.31f,1,.34f,1);Stroke(-.277f,-.31f,.53f,.24f,.53f);
            Stroke(-.831f,.37f,0,-.3f,0,-.3f,1,.37f,1);Stroke(-.831f,-.3f,.52f,.26f,.52f);
            Stroke(-.831f,-.052f,1.09f,.132f,1.24f);
            for(int s=-1;s<=1;s+=2){
                B(s*1.98f,3.021f,.487f,1.36f,.019f,.021f,brass,painted);
                B(s*1.83f,1.539f,.38f,1.931f,1.94f,.053f,0x344954,glass);
                B(s*.375f,1.491f,.397f,.621f,2.08f,.068f,0x273d45,glass);
                B(s*.127f,1.04f,.49f,.046f,.29f,.079f,brass,metal);
                B(s*1.81f,.561f,.45f,2.008f,.114f,.226f,teal,timber);
                for(int j=0;j<3;j++)
                    B(s*(1.195f+j*.63f),.284f,.394f,.554f,.35f,.073f,0x40605a,timber);
                for(int j=0;j<4;j++){
                    float x=s*(.86f+j*.627f);
                    B(x,1.54f,.426f,.047f,1.974f,.056f,teal,timber);
                    if(j<3)B(x+s*.31f,2.279f,.426f,.548f,.32f,.02f,0xcd9550,lit);
                }
                B(s*1.47f,2.067f,.449f,2.82f,.087f,.068f,teal,timber);
                Tube(new V(s*2.84f,1.67f,.4f),new V(s*2.84f,2.29f,2.29f),.028f,iron,metal);
            }
            const float stripe=.32f;
            for(int j=-9;j<=9;j++){
                int c=j%2==0?0xa24839:0xe1cda4;
                float x=j*stripe;
                V tip=new V(x,2.294f,2.29f),u=East(stripe*.5f),root=new V(x,2.706f,.45f);
                Quad(root-u,root+u,tip+u,tip-u,c,linen);
                Quad(tip-u,tip+u,tip+u-Up(.13f),tip-u-Up(.13f),c,linen);
                for(int k=0;k<6;k++){
                    V Hem(float a)=>tip-Up(.13f)+u*Cos(a)-Up(.099f*Sin(a));
                    Face(tip-Up(.13f),Hem(k*PI/6),Hem((k+1)*PI/6),c,linen);
                }
            }
        }
        static void Bistro(V p){
            Tube(p,p+Up(.121f),.23f,iron,metal,12,.059f);
            Tube(p+Up(.118f),p+Up(.72f),.034f,iron,metal);
            Tube(p+Up(.71f),p+Up(.748f),.386f,0x775539,timber,22,-1,true);
            Tube(p+Up(.744f),p+Up(.759f),.373f,chalk,stone,22,-1,true);
            for(int s=-1;s<=1;s+=2){
                V cup=p+Up(.759f)+East(.175f*s);
                Tube(cup,cup+Up(.015f),.089f,chalk,stone,10,-1,true);
                Tube(cup+Up(.01f),cup+Up(.096f),.037f,chalk,stone,10,.057f,true);
                Loop(cup+East(.058f)+Up(.06f),East(.022f),Up(.027f),.007f,chalk,9);
                V q=p+East(.694f*s)-North(.047f*s);
                Tube(q+Up(.416f),q+Up(.466f),.204f,pine,timber,14,-1,true);
                for(int k=0;k<4;k++){
                    V v=Polar(k*PI*.5f+PI*.25f);
                    Tube(q+v*.239f,q+v*.165f+Up(.436f),.018f,pine,timber,6);
                }
                Loop(q+Up(.692f)+East(s*.186f),North(.17f),Up(.254f),.019f,pine,16);
                Loop(q+Up(.669f)+East(s*.19f),North(.104f),Up(.167f),.013f,pine,12);
            }
        }
    }
}
