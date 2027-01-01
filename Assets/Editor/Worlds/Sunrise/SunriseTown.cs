using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Sunrise {
        static void Town(){
            House(10,-9.75f,4.65f,4.25f,3,0xb6b09e,0x4b5c61);
            House(12,-3.74f,1.94f,4.43f,2,0xd0b591,0x5d6f67);
            House(14,3.32f,5.09f,4.16f,2,0xc4b89f,0x344e58);
            House(16,12.83f,4.36f,4.55f,3,0xb8a693,0x6a4f45);
            House(18,22.33f,5.10f,4.32f,2,0xa49c92,0x415855);
            House(20,33.80f,3.76f,5.1f,3,0xc4b8a0,0x597171);
            House(22,42.57f,4.96f,4.18f,2,0xb3907d,0x3e494f);
            House(24,49.86f,2.27f,4.38f,2,0xc4b8a7,0x4b5e64);
            Begin("IS Impasse");
            TerraceWall();
            Box(P(16,19,-3.8f),East(8),Up(3.66f),new V(0,-.072f,1)*33,0x969489,stone);
            B(8.48f,G(28.86f)+.56f,28.86f,.43f,1.69f,3.81f,0x989082,stone);
            Finish();
            UpperTown();
            for(int j=0;j<3;j++)Tree(j,j==0?3.53f:j==1?4.67f:3.71f,j==0?-2.09f:j==1?28.54f:37.57f);
        }
        static void House(int number,float z,float half,float x,int floors,int color,int shutter){
            Begin("IS Rue de la Marine "+number,x,G(z),z,-90);
            Frontage(number,half,floors,color,shutter,1,false);
            Finish();
        }
        static void Frontage(int number,float half,int floors,int color,int shutter,int endWall,bool cafe){
            float eave=floors*3.32f+.68f;
            const float depth=8.5f;
            int bays=half>4.8f?5:half>3?3:1;
            B(0,eave*.5f-.47f,-depth*.5f,half*2,eave+.96f,depth,color,stone);
            B(0,-.08f,-depth*.5f,half*2+.088f,1.36f,depth+.187f,Tone(color,.76f),stone);
            B(0,.633f,.066f,half*2,.12f,.223f,cream,stone);
            for(int f=0;f<floors;f++){
                float y=2.03f+3.32f*f;
                B(0,y+1.4f,.062f,2*half,.162f,.245f,cream,stone);
                if(f==0&&cafe)Cafe();
                else for(int j=0;j<bays;j++){
                    float a=(j-(bays-1)*.5f)*(2*half-.53f)/bays;
                    if(j==bays/2&&f==0)Door(number,shutter);
                    else Sash(a,y,shutter,f>0&&(j==bays/2||j%3==0),R()<.18f,number==14&&f==0&&j==1);
                }
                if(endWall==0)continue;
                for(int k=0;k<4;k++){
                    float xx=endWall*(half+.044f),t=-1.27f-k*1.98f;
                    B(xx,y,t,.096f,1.81f,1.03f,0x45505a,glass);
                    B(xx+endWall*.048f,y,t,.11f,1.77f,.053f,cream,timber);
                    B(xx+endWall*.055f,y-.92f,t,.162f,.117f,1.31f,cream,stone);
                    B(xx+endWall*.052f,y+.387f,t,.076f,.062f,1.01f,cream,timber);
                }
            }
            for(int s=-1;s<=1;s+=2){
                for(int k=0;k<eave/.42f;k++){
                    float w=k%2==0?.29f:.193f;
                    B(s*(half-w*.48f),k*.42f+.18f,.083f,w,.407f,.166f,Tone(cream,R(.88f,1.07f)),stone);
                }
                Tube(new V(s*(half-.27f),-.23f,.255f),new V(s*(half-.27f),eave+.18f,.255f),.061f,slate,metal);
            }
            B(0,eave-.128f,.11f,2*half,.31f,.422f,cream,stone);
            B(0,eave+.051f,.17f,2*half,.157f,.481f,chalk,stone);
            for(int s=-1;s<=1;s+=2){
                float front=s<0?-depth-.235f:.235f,back=s<0?-depth+1.13f:-1.13f;
                Quad(new V(-half,eave,front),new V(half,eave,front),new V(half,eave+2.05f,back),new V(-half,eave+2.05f,back),slate,tuiles);
                Quad(new V(-half,eave+2.05f,back),new V(half,eave+2.05f,back),new V(half,eave+2.87f,-4.25f),new V(-half,eave+2.87f,-4.25f),0x687983,tuiles);
                V foot=East(s*half)+Up(eave);
                Quad(foot+North(.18f),foot-North(depth+.16f),foot-North(depth-1.11f)+Up(2.05f),foot-North(1.11f)+Up(2.05f),color,stone);
                Face(foot-North(depth-1.11f)+Up(2.05f),foot-North(1.11f)+Up(2.05f),foot-North(4.25f)+Up(2.87f),color,stone);
            }
            for(int a=-(bays/3);a<=bays/3;a++){
                float u=a*half*.64f;
                B(u,eave+.68f,-.71f,1.16f,1.31f,1.44f,cream,stone);
                B(u,eave+.65f,.049f,.79f,1.07f,.083f,slate,glass);
                B(u,eave+.65f,.123f,.048f,1.08f,.076f,chalk,timber);
                Face(new V(u-.71f,eave+1.32f,.11f),new V(u+.71f,eave+1.32f,.11f),new V(u,eave+1.82f,.11f),chalk,stone);
                for(int s=-1;s<=1;s+=2){
                    V a1=new V(u,eave+1.81f,.22f),a2=new V(u+s*.76f,eave+1.29f,.22f);
                    Quad(a1,a2,a2-North(1.82f),a1-North(1.82f),slate,tuiles);
                }
            }
            float flue=half*.68f;
            B(flue,eave+2.44f,-3.97f,.828f,2.61f,1.81f,0xa67760,stone);
            B(flue,eave+3.78f,-3.97f,.949f,.161f,2,cream,stone);
            for(int i=-1;i<=1;i++)Tube(new V(flue,eave+3.79f,-3.97f+i*.57f),new V(flue,eave+4.41f,-3.97f+i*.57f),.184f,0x935441,stone,10,.137f,true);
        }
        static void Door(int number,int color){
            B(0,1.56f,.111f,1.69f,2.92f,.183f,cream,stone);
            B(0,1.57f,.232f,1.413f,2.68f,.132f,color,timber);
            B(0,2.59f,.308f,1.208f,.423f,.058f,number==14?0xe8b371:0x445661,number==14?lit:timber);
            for(int k=-1;k<=1;k++)B(k*.3f,2.59f,.346f,.051f,.516f,.068f,color,timber);
            for(int s=-1;s<=1;s+=2)for(int k=0;k<2;k++){
                B(s*.315f,.76f+k*.97f,.309f,.55f,.86f,.07f,Tone(color,1.36f),timber);
                B(s*.315f,.76f+k*.97f,.358f,.452f,.756f,.054f,Tone(color,.86f),timber);
            }
            B(.468f,1.23f,.416f,.103f,.258f,.062f,0xe1ad64,metal);
            Tube(new V(.468f,1.23f,.42f),new V(.468f,1.23f,.51f),.069f,0xdeb16c,metal,12,.087f,true);
            for(int j=0;j<2;j++)B(0,.149f-j*.128f,.38f+j*.218f,1.78f+j*.21f,.156f,.71f,cream,stone);
            B(0,3.068f,.236f,2.155f,.152f,.62f,cream,stone);
            if(number!=14)return;
            const float x=-1.29f,y=1.904f;
            B(x,y,.143f,.739f,.52f,.148f,0x2b3b45,painted);
            B(x,y,.233f,.692f,.475f,.041f,0xe9d8ac,painted);
            B(x,y,.264f,.653f,.432f,.034f,0x173447,painted);
            Trio.Number14(x,y,.308f,.302f,0xffefc9,painted);
            for(int s=-1;s<=1;s+=2)Tube(new V(x+s*.288f,y,.281f),new V(x+s*.288f,y,.297f),.017f,chalk,metal);
        }
        static void Sash(float x,float y,int c,bool balcony,bool lamp,bool nextToNumber){
            B(x,y,.075f,1.296f,2.02f,.157f,cream,stone);
            B(x,y,.163f,1.066f,1.824f,.065f,lamp?0xd8a270:Pick(0x39454c,0x345061,0x27343b),glass);
            B(x,y,.23f,.064f,1.93f,.073f,c,timber);
            for(int i=-1;i<=1;i+=2)B(x,y+.304f*i,.235f,1.12f,.061f,.069f,c,timber);
            B(x,y-1.008f,.209f,1.44f,.162f,.398f,chalk,stone);
            B(x,y+1.003f,.151f,1.464f,.176f,.312f,cream,stone);
            for(int s=-1;s<=1;s+=2){
                if(s==1&&nextToNumber)continue;
                var p=new V(x+s*.811f,y,.206f);
                float a=R(.09f,.68f);
                V v=East(Cos(a)*s)+North(Sin(a)),n=North(Cos(a))-East(Sin(a)*s);
                p+=North(.197f*Sin(a));
                Box(p,v*.18f,Up(.908f),n*.042f,c,timber);
                for(int j=-7;j<=7;j++)Box(p+Up(j*.104f)+n*.048f,v*.145f,Up(.034f),n*.017f,Tone(c,1.23f),timber);
            }
            if(!balcony)return;
            B(x,y-.971f,.468f,1.68f,.144f,.891f,cream,stone);
            B(x,y-.11f,.876f,1.6f,.071f,.083f,iron,metal);
            for(int k=-5;k<=5;k++){
                B(x+k*.15f,y-.521f,.876f,.023f,.79f,.029f,iron,metal);
                if(k%2==0)Loop(new V(x+k*.15f,y-.54f,.876f),East(.128f),Up(.256f),.011f,iron,12);
            }
            for(int s=-1;s<=1;s+=2)B(x+s*.761f,y-.11f,.521f,.049f,.063f,.762f,iron,metal);
        }
    }
}
