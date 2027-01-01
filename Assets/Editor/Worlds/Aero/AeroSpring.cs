using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Aero
    {
        static void Spring(){
            const float z=27.11f;
            Lot("water court",-1,4.62f,z);
            B(0,1.828f,-5.36f,12.562f,6.51f,6.711f,0x87d5e8,mosaic);
            for(int j=-1;j<=1;j+=2){
                B(j*5.258f,1.498f,-1.016f,1.016f,4.876f,2.784f,white,tileWall);
                Window(j*3.139f,2.314f,-1.969f,2.619f,3.064f,3,false);
            }
            B(0,1.734f,-1.792f,3.227f,4.831f,.514f,0x117eac,mosaic);
            LeafMark(new V(.072f,3.168f,-1.508f),.557f,0xa5f043);
            Tray(0,.019f,-1.124f,10.17f,1.521f,5.212f,1.617f,pearl,tileWall);
            Tray(0,.848f,-1.124f,10.29f,.173f,5.312f,1.627f,white);
            Tray(0,.938f,-1.12f,9.87f,.073f,4.948f,1.599f,0x0dbeed,tank);
            for(int j=-2;j<=2;j++){
                V centre=new V(j*1.486f,.963f,j%2==0?-.312f:.224f);
                float h=j==0?1.706f:Mathf.Abs(j)==1?1.122f:.752f;
                Tube(centre,centre+V.up*h,.078f,steel,metal,14,.048f);
                Pod(centre+V.up*h,.474f,.084f,.487f,0x84d529,gloss);
                Pod(centre+V.up*(h+.103f),.132f,.126f,.131f,0x24c8ec,gloss);
                for(int r=0;r<3;r++)Loop(centre+V.up*.024f,V.right*(.651f+.163f*r),V.forward*(.661f+.176f*r),.009f,white,32);
            }
            for(int j=0;j<37;j++){
                float x=R(-4.381f,4.381f);
                V p=new V(x,.99f,R(-1.339f,.877f));
                Pod(p,.161f,.016f,.178f,0x5aaf2f,ceramic,10);
                if(j%4==0)Flower(p,.123f,white);
            }
            Tray(0,4.827f,-3.139f,12.13f,.492f,5.988f,.468f,white);
            Ivy(new V(0,4.736f,-.109f),9.447f,1.231f);
            Done();
            Lot("rills",-1,4.62f,z,true);
            for(int j=-2;j<=2;j++){
                V c=new V(j*1.486f,.962f,j%2==0?-.312f:.224f);
                float h=j==0?1.706f:Mathf.Abs(j)==1?1.122f:.752f;
                for(int k=0;k<36;k++){
                    V rim=new V(Mathf.Cos(k*Mathf.PI/18),0,Mathf.Sin(k*Mathf.PI/18));
                    V a=c+V.up*h+rim*.451f;
                    for(int i=1;i<=7;i++){
                        float f=i/7f;
                        V b=c+V.up*h*(1-f*f)+rim*(.451f+.265f*f);
                        Tube(a,b,.017f,0x91f9fc,acrylic,5,.014f);
                        a=b;
                    }
                    if(k%3==0)Gleam(a,.124f);
                }
                Gleam(c+V.up*(h+.191f)-V.right*.05f+V.forward*.093f,.199f);
            }
            Done();
        }
        static void Verge(int side,float from){
            Begin("AQ slope "+side);
            for(int j=0;j<16;j++){
                float z=from+(52-from)*j/16;
                Strip(2.433f*side,29*side,z,z+(52-from)/16,.068f,0x73bc19,lawn);
                V a=P(2.473f*side,z,.071f),b=P(2.473f*side,z+(52-from)/16,.071f);
                Edge(a,b,.143f,white,ceramic);
                for(int k=0;k<4;k++){
                    float x=R(2.684f,7.816f);
                    V foot=P(x*side,(side>0&&z>49.632f)?z-2.264f:z,.061f);
                    Hem(foot,.566f,76,.35f);
                    V p=foot+V.up*R(.196f,.492f);
                    Tube(foot,p,.006f,0x629428,0,4);Flower(p,.091f,white);
                }
            }
            Birch(P(6.914f*side,44.934f),side==1?6.61f:5.91f,0x71c123);
            for(int j=0;j<14;j++){
                float z=R(from,50.71f);
                if(side==1)z=Mathf.Min(49.04f,z);
                V p=P(R(4.046f,10)*side,z,.613f);
                Bush(p,new V(.89f,.69f,1.03f),Pick(0x52a927,0x60af32,0x5b9c16),166,1.271f);
            }
            Done();
        }
        static void Promenade(){
            Begin("AQ outlook",0,G(52),52);
            Tray(0,-.211f,-.047f,6.119f,.462f,1.258f,.454f,0xd2dacc,tileWall);
            for(int j=-6;j<=4;j++){
                float x=j*1.534f;
                Tube(new V(x,.012f,0),new V(x,1.024f,0),.037f,steel,metal,12,.026f);
                Tube(new V(x,-.059f,0),new V(x,.113f,0),.086f,white,ceramic,12,.079f,true);
                for(int s=-1;s<=1;s+=2)B(x,.428f+.237f*s,.007f,.147f,.062f,.081f,steel,metal);
            }
            Tube(new V(-9.757f,1.006f,0),new V(6.884f,1.006f,0),.053f,white,ceramic,14,-1,true);
            Tube(new V(9.34f,1.006f,0),new V(12.84f,1.006f,0),.053f,white,ceramic,14,-1,true);
            for(int j=0;j<4;j++){
                V at=new V(9.34f+1.157f*j,1.006f,0);
                Tube(at-V.up*1.134f,at,.054f,steel);
            }
            for(int j=0;j<10;j++){
                V a=new V(2.427f+.718f*j,.119f,-.853f);
                V span=new V(0,-.064f,.872f);
                Box(a,V.right*.349f,V.up*.048f,span,pearl,tileWall);
            }
            for(int j=-1;j<=1;j+=2){
                Pod(new V(j*3.068f,1.049f,0),.118f,.117f,.118f,0x12bfc8,gloss);
                if(j==-1)Tray(-6.628f,-.041f,.072f,7.187f,.268f,.589f,.276f,pearl);
                else Tray(4.956f,-.041f,.072f,3.973f,.268f,.589f,.276f,pearl);
            }
            Done();
            Transparent("edge",P(0,52));
            for(int j=-6;j<4;j++){
                float x=j*1.534f;
                Quad(new V(x+.051f,.156f,.013f),new V(x+1.481f,.156f,.013f),new V(x+1.481f,.919f,.013f),new V(x+.051f,.919f,.013f),0x43cbef,acrylic);
            }
            Done();
        }
    }
}
