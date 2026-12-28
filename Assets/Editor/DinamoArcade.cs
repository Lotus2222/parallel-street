using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Dinamo {
            static void Door14(){
                B(0,1.489f,.144f,2.29f,3.059f,.299f,steel,rail);
                for(int s=-1;s<=1;s+=2){
                    B(s*1.126f,1.477f,.267f,.192f,3.21f,.423f,tan,stone);
                    B(s*.475f,1.383f,.352f,.922f,2.637f,.184f,rosso,painted);
                    B(s*.475f,.64f,.458f,.721f,.864f,.065f,coral,painted);
                    Grille(s*.474f,1.921f,.477f,.712f,1.368f,3,3);
                    B(s*.086f,1.231f,.505f,.081f,.63f,.065f,copper,brass);
                    Tube(At(s*.091f,1.117f,.587f),At(s*.091f,1.412f,.587f),.026f,antique,brass,12,-1,true);
                    for(int k=0;k<2;k++)Edge(At(s*.091f,1.113f+.284f*k,.512f),At(s*.091f,1.12f+.284f*k,.589f),.041f,gold,brass);
                    Grille(s*3.541f,1.903f,.092f,3.23f,2.136f,5,3,verde);
                    for(int j=0;j<6;j++)B(s*3.544f,2.951f-.076f*j,.219f,3.25f,.079f,.055f,0xb78344,oak);
                    for(int k=-1;k<=1;k+=2){
                        float a=s*3.545f+k*1.705f;
                        B(a,1.76f,.319f,.131f,4.194f,.679f,verde,rail);
                        Edge(At(a,2.431f,.249f),At(a,3.239f,1.371f),.089f,steel,rail);
                    }
                }
                B(0,.031f,.454f,2.43f,.195f,1.038f,trav,stone);
                B(0,.162f,.492f,2.233f,.12f,.646f,tan,stone);
                B(0,3.257f,.659f,10.7f,.171f,1.495f,verde,rail);
                B(0,3.255f,1.407f,10.72f,.049f,.08f,copper,brass);
                Board(4,-1.426f,1.91f,.415f,.462f,.392f);
                Board(3,-.012f,2.929f,.337f,1.775f,.306f);
                B(-1.437f,1.271f,.331f,.401f,.622f,.359f,verde,rail);
                B(-1.437f,1.364f,.521f,.284f,.048f,.061f,nero,rail);
                B(-1.437f,1.288f,.538f,.316f,.066f,.029f,copper,brass);
                for(int j=0;j<2;j++)Tube(At(-1.439f,1.032f+.143f*j,.49f),At(-1.439f,1.032f+.143f*j,.546f),.038f,antique,brass,12,-1,true);
                Board(9,4.034f,1.94f,.298f,1.122f,1.707f);
                for(int k=0;k<2;k++){
                    V v=At(1.235f,3.562f+k*.374f,.252f);
                    Edge(v,v+Z*1.931f,.068f,steel,rail);
                }
                Edge(At(1.235f,3.933f,2.182f),At(1.235f,3.24f,2.182f),.063f,steel,rail);
                B(1.235f,3.574f,2.118f,.17f,1.202f,.154f,steel,rail);
                V p=At(1.235f,3.097f,2.102f);
                for(int s=-1;s<=1;s+=2)Dial(p+.105f*X*s,X*s,.53f);
            }
            const int gold=0xe2a04d;
            static void Tickets(){
                B(.314f,1.8f,.148f,6.387f,3.421f,.397f,verde,rail);
                B(.314f,.627f,.421f,6.43f,.901f,.353f,cobalt,rail);
                for(int j=0;j<30;j++)B(-2.738f+j*.211f,.472f,.623f,.057f,1.112f,.082f,verde,rail);
                Grille(.21f,1.94f,.374f,5.96f,1.754f,11,3,steel);
                Board(2,.316f,2.96f,.552f,4.728f,.535f);
                B(.315f,3.387f,.965f,7.522f,.143f,2.24f,steel,rail);
                B(.315f,3.411f,2.052f,7.57f,.224f,.137f,coral,painted);
                for(int k=-3;k<=3;k++){
                    float x=.318f+k*1.114f;
                    Edge(At(x,3.327f,2.02f),At(x,4.332f,.368f),.039f,steel,rail);
                    B(x,3.236f,1.03f,.069f,.181f,2.057f,verde,rail);
                    B(x,3.282f,1.073f,1.039f,.048f,1.94f,0xb4c0ae,dome);
                }
                for(int s=-1;s<=1;s+=2){
                    B(.32f+s*3.18f,1.532f,.684f,.18f,3.735f,.41f,copper,brass);
                    for(int j=0;j<=9;j++)B(.32f+s*3.18f,j*.333f,.905f,.131f,.045f,.045f,steel,rail);
                }
                Board(0,2.391f,1.917f,.679f,1.051f,1.644f);
                Board(1,-1.741f,1.969f,.676f,1.222f,1.553f);
                Board(9,-4.345f,1.736f,.167f,1.431f,2.187f);
                Grille(4.511f,1.896f,.084f,1.58f,2.27f,4,3);
                B(.358f,1.011f,.818f,4.946f,.134f,.822f,antique,brass);
                B(.358f,.917f,.713f,4.726f,.111f,.632f,greenTint,rail);
                for(int k=0;k<3;k++){
                    float x=.225f+k*.246f;
                    B(x,1.109f,.932f,.231f,.062f,.129f,lime,stone);
                    Print(15,At(x,1.142f,.932f),.231f,.129f,Y,X);
                }
                B(.358f,1.386f,.548f,.927f,.542f,.115f,nero,rail);
                Tube(At(-.757f,1.09f,.916f),At(-.757f,1.143f,.916f),.168f,steel,rail,24,-1,true);
                Tube(At(-.757f,1.128f,.916f),At(-.757f,1.239f,.916f),.134f,gold,brass,24,.077f,true);
                Disc(At(-.757f,1.267f,.916f),.049f,.077f,steel,rail,18);
                for(int j=0;j<4;j++)Disc(At(1.064f+.092f*j,1.092f,.786f+j%2*.041f),.047f,.018f,copper,brass,16);
                for(int j=0;j<3;j++)Edge(At(.061f+.247f*j,1.104f,.607f),At(.061f+.247f*j,1.614f,.607f),.025f,copper,brass);
                for(int s=-1;s<=1;s+=2){
                    V a=At(.32f+s*1.688f,.401f,1.103f);
                    Tube(a-Y*.64f,a+Y*.46f,.042f,steel,rail,14,-1,true);
                    Tube(a+Y*.43f,a+Y*.578f,.067f,copper,brass,14,-1,true);
                }
                V sign=At(-2.32f,2.634f,1.622f);
                B(sign.x,sign.y,sign.z,.14f,1.037f,1.037f,copper,brass);
                for(int s=-1;s<=1;s+=2)Print(8,sign+s*.073f*X,.976f,.976f,X*s);
                Edge(sign+Y*.52f,sign+Y*.75f,.064f,steel,rail);
            }
            const int greenTint=0x253f3a;
            static void LaneFittings(){
                Begin("CN   Sky walks and porcelain insulators");
                // A passage pitched across the slope leaves a long slot of sky above the main clock.
                V a=P(-6.2f,12.09f,10.258f),b=P(5.44f,15.74f,10.536f);
                Box((a+b)*.5f,(b-a)*.5f,Y*.143f,Z*.963f,steel,rail);
                foreach(int s in new[]{-1,1}){
                    V o=Z*(s*.938f);
                    for(int j=0;j<=16;j++){
                        V p=V.Lerp(a,b,j/16f)+o;
                        Edge(p,p+1.077f*Y,.041f,steel,rail);
                        if(j<16)Edge(p+.2f*Y,V.Lerp(a,b,(j+1)/16f)+o+Y,.035f,copper,brass);
                    }
                    foreach(float f in new[]{-.1f,.233f,1.08f})Edge(a+o+Y*f,b+o+Y*f,.097f,f<0?coral:steel,rail);
                }
                for(int j=0;j<=10;j++){
                    V p=V.Lerp(a,b,j/10f)-Y*.207f;
                    Edge(p-Z,p+Z,.108f,dull,rail);
                }
                for(int j=0;j<3;j++){
                    V p=P(-4.21f,3.94f+j*.323f,6.723f),q=P(3.78f,10.41f+j*.244f,5.497f);
                    Wire(p,q,.557f+j*.069f,.012f,steel);
                    for(int s=0;s<2;s++){
                        V r=s==0?p:q;V dir=s==0?X:-X;
                        for(int k=0;k<3;k++)Tube(r+dir*k*.063f,r+dir*(k+.62f)*.063f,.097f,trav,stone,10,-1,true);
                    }
                }
                // Arc lamps. Three different hook heights echo the traction poles.
                for(int j=0;j<6;j++){
                    int s=j%2==0?-1:1;
                    V p=P(2.893f*s,new[]{-5.61f,10.39f,21.56f,31.723f,39.42f,45.844f}[j]);
                    V h=p+4.673f*Y;
                    Tube(p,h,.093f,verde,rail,14,.055f,true);
                    Tube(p,p+Y*.791f,.176f,steel,rail,14,.106f,true);
                    foreach(float y in new[]{.088f,.76f,.89f,3.43f,4.28f,4.65f})Tube(p+Y*y,p+Y*(y+.04f),y<1?.144f:.087f,copper,brass,12,-1,true);
                    V r=h-X*(s*1.029f)-Y*.076f;
                    Edge(h,r,.082f,verde,rail);
                    Edge(h-Y*.966f,r+X*s*.212f,.036f,verde,rail);
                    Edge(r,r-Y*.236f,.057f,steel,rail);
                    Tube(r-Y*.278f,r-Y*.163f,.292f,verde,rail,24,.093f,true);
                    Tube(r-Y*.46f,r-Y*.263f,.116f,0xffecb5,bulb,18,.176f,true);
                    if(j==4){
                        B(p.x+.215f,p.y+3.156f,p.z,2.034f,.49f,.117f,steel,rail);
                        Print(11,p+At(.215f,3.156f,-.064f),1.965f,.432f,-Z);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    StreetSide(s,3.65f,43.93f,52,.847f,.42f,lime,wall);
                    Edge(P(s*3.65f,43.94f,.93f),P(s*3.65f,51.99f,.93f),.132f,rosso,rail);
                    StreetSide(s,12.44f,-15,51.97f,3.887f,1.23f,clay,brickwork);
                    for(int j=0;j<3;j++){
                        float z=40+j*4.897f;
                        V u=P(s*(j==0?3.665f:4.196f),z);float hh=7.99f-j*.79f;
                        Tube(u,u+Y*hh,.076f,steel,rail,12,.042f,true);
                        Tube(u+Y*hh,u+Y*(hh+.18f),.107f,copper,brass,12,-1,true);
                        V p=u+Y*(hh-.107f);
                        for(int v=0;v<10;v++){
                            int t=pts.Count;
                            for(int k=0;k<4;k++){
                                float f=(v+(k==1||k==2?1:0))*.1f;
                                V at=p+At(s*f*2.83f,-f*.557f-(k>1?1-f*.58f:0),.27f*Sin(f*7.1f));
                                Pt(at,-Z,v<3?verde:v<6?trav:coral,bunting,f);
                            }
                            Tri(t,t+1,t+2);Tri(t,t+2,t+3);
                        }
                    }
                }
                Finish();
                Begin("CN   Iron belvedere");
                for(int j=0;j<11;j++){
                    float z=46.75f+j*.5f;
                    Box(P(0,z,.008f),X*3.65f,Y*.012f,At(0,-.01795f,.249f),dull,grate);
                    for(int k=-3;k<=3;k++){
                        Box(P(k,z,.025f),X*.019f,Y*.005f,At(0,-.01794f,.249f),steel,rail);
                        for(int s=-1;s<=1;s+=2)Disc(P(k,z+s*.201f,.036f),.017f,.012f,antique,brass,8);
                    }
                }
                B(0,grade+.104f,52,28,.221f,.443f,tan,stone);
                for(int i=-10;i<=10;i++){
                    float x=i*1.488f+.744f;
                    B(x,grade+.568f,51.951f,.086f,.877f,.105f,steel,rail);
                    B(x,grade+.323f,51.951f,.155f,.32f,.138f,steel,rail);
                    for(float y=.34f;y<=1;y+=.292f)B(x+.744f,grade+y,51.951f,1.493f,.032f,.038f,dull,rail);
                    for(int j=-1;j<=1;j+=2){
                        Edge(At(x+.744f,grade+.302f,51.96f),At(x+.744f+.69f*j,grade+.938f,51.96f),.038f,steel,rail);
                        Tube(At(x,grade+.661f+.235f*j,51.874f),At(x,grade+.661f+.235f*j,51.91f),.027f,antique,brass,8,-1,true);
                    }
                }
                Tube(At(-15,grade+1.031f,51.907f),At(15,grade+1.031f,51.907f),.054f,rosso,painted,16);
                Finish();
            }
        }
    }
}
