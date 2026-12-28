using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Haifeng {
            static void Crossroad(){
                Begin("HF   Asphalt and zebra",0,grade,0);
                B(0,-.154f,79,332,.269f,163,0x565854,tarmac);
                B(0,-.169f,52.327f,182,.31f,.723f,0x9d9785,stone);
                B(0,-.211f,57.216f,164,.391f,9.16f,0x64625e,tarmac);
                for(int i=0;i<11;i++)
                    B(.077f,-.013f,53.046f+i*.823f,4.504f,.009f,.417f,Tone(0xe6e0cc,R(.899f,1.021f)),tarmac);
                for(int s=-1;s<=1;s+=2){
                    B(2.748f*s,-.009f,57.164f,.111f,.009f,8.95f,0xaba58c,tarmac);
                    for(int j=0;j<21;j++){
                        float x=s*(7.75f+j*3.73f);
                        B(x,-.008f,57.21f,1.911f,.009f,.102f,0xd4ae58,tarmac);
                        B(x,-.011f,52.964f,3.681f,.008f,.076f,0xccbf9f,tarmac);
                    }
                    B(s*42.375f,-.051f,50.915f,77,.103f,3.421f,0xafa897,stone);
                    for(int n=0;n<25;n++){
                        float x=s*(4.094f+n*1.138f);
                        B(x,.038f,52.482f,1.127f,.119f,.232f,ash,stone);
                    }
                }
                for(int j=0;j<2;j++){
                    float x=j==0?32.93f:-42.61f;
                    B(x,.021f,79.453f,77,.144f,35.111f,0xbdb5a3,stone);
                    B(x,.068f,61.91f,77,.092f,.187f,0xc9c7bb,stone);
                }
                for(int j=0;j<6;j++)B(-9.56f+j*.811f,-.011f,63.755f,.404f,.008f,2.921f,0xc2bfae,tarmac);
                Disc(At(.956f,-.01f,53.383f),.283f,.016f,tar,rail,24);
                for(int k=1;k<5;k++)Loop(At(.956f,.001f,53.383f),X*k*.061f,Z*k*.061f,.007f,ash,18);
                Finish();
                PostOffice();
                ArcCorner();
                Begin("HF   Pavement trees and lamps",0,grade,0);
                foreach(float x in new[]{-26.44f,-15.37f,8.744f,18.415f,34.26f})
                    Canopy(At(x,.1f,62.593f),R(5.63f,7.22f),R(3.217f,4.12f));
                for(int s=-1;s<=1;s+=2){
                    Canopy(At(s*9.91f,.012f,51.392f),7.431f,4.035f);
                    Canopy(At(s*24.168f,.012f,51.039f),7.431f,4.035f);
                }
                for(int s=-1;s<=1;s+=2)for(int i=0;i<3;i++){
                    V p=At(s*(i*20.63f+4.431f),.076f,62.077f);
                    Tube(p,p+Y*4.586f,.097f,0xae6f24,rail,10,.041f);
                    Disc(p+Y*.341f,.176f,.634f,jade,rail,10);
                    for(int j=0;j<4;j++){
                        V q=p+Y*4.071f,arm=Polar(j*tau/4)*.446f;
                        Tube(q,q+arm,.031f,0xc18c35,rail,9);Tube(q+arm,q+arm+Y*.249f,.034f,0xc18c35,rail,9);
                        Pod(q+arm+Y*.354f,.157f,.162f,.157f,0xffce75,glow,13);
                    }
                    Pod(p+Y*4.763f,.187f,.196f,.187f,0xffd981,glow,13);
                }
                for(int n=0;n<4;n++)Wire(At(-45,9.217f+n*.148f,62.23f),At(45,8.68f+n*.075f,62.73f),2.945f+n*.097f,.012f,tar,48);
                Finish();
                for(int j=0;j<11;j++){
                    float x=new[]{-18.64f,-13.98f,-11.678f,-3.97f,-2.837f,3.482f,6.61f,10.56f,12.36f,14.2f,17.32f}[j];
                    Begin("HF   Post office parking "+j,x,grade+.113f,62.67f+R(.071f,.431f),R(-18,23)+(j%3==0?180:0));
                    if(j%3==0)Pedal(dark);else Scooter(Pick(ox,jade,tar,tar,china));
                    Finish();
                }
                Begin("HF   News stalls",0,grade+.104f,63.25f);
                Shade(At(-2.16f,0,.26f),1.578f,vermilion,2.789f);
                Shade(At(6.525f,0,.574f),1.662f,0xcf4431,2.81f);
                Counter(At(-1.78f,0,-.166f),1.35f,.54f,.718f,0x9e8460);
                Counter(At(2.58f,0,-.383f),1.241f,.615f,.615f,trim);
                Stool(At(1.698f,0,-.352f),vermilion);
                Stool(At(-1.271f,0,.542f),jade);
                Stool(At(2.421f,0,.162f),red);
                Stool(At(8.786f,0,.527f),jade);
                Stool(At(-.501f,0,.043f),vermilion);
                for(int i=0;i<3;i++){
                    B(-2.244f+i*.427f,.792f,-.158f,.378f,.155f,.29f,milk,canvas);
                    Print(57,At(-2.244f+i*.427f,.878f,-.158f),.363f,.284f,Y,X);
                }
                for(int n=0;n<28;n++)Pod(At(6.55f+R(-.523f,.568f),.768f+R(0,.14f),.084f+R(-.16f,.181f)),.096f,.087f,.087f,Pick(gold,vermilion,0xcc6a29),canvas,8);
                B(6.515f,.433f,.158f,1.363f,.67f,.711f,oxide,oak);
                Finish();
                DistrictHF();
            }
            static void PostOffice(){
                Begin("HF   Dongmen post office",1.552f,grade+.092f,65.115f,180);
                B(0,4.07f,-5.24f,13.44f,8.744f,9.755f,0xe8c783,plasterOld);
                B(0,1.529f,-.372f,13.45f,3.374f,.21f,0x88775c,stone);
                B(0,3.637f,-.168f,13.48f,.536f,.799f,bisque,stone);
                for(int k=0;k<5;k++){
                    float x=(k-2)*2.632f;
                    B(x,1.439f,-.115f,2.613f,2.888f,.11f,dark,wall);
                    FrontGlass(x,1.48f,.012f,2.435f,2.619f,3,2,alu,0x244844);
                    B(x,1.387f,.127f,2.331f,.169f,.021f,red,canvas);
                    if(k!=2)B(x,.503f,.153f,2.462f,.993f,.274f,iGreen,squares);
                    if(k==1||k==4)Board(37,x,1.906f,.171f,.91f,.793f,china);
                }
                for(int m=0;m<=5;m++){
                    float x=(m-2.5f)*2.632f;
                    B(x,1.462f,.149f,.32f,3.54f,.711f,0xe0d5b4,squares);
                    B(x,.173f,.171f,.395f,.519f,.823f,0x756952,stone);
                }
                B(0,.079f,.377f,13.581f,.169f,1.116f,0xae9e86,stone);
                B(0,3.614f,.512f,13.792f,1.064f,1.452f,iGreen,signMetal);
                B(0,4.213f,.541f,13.879f,.112f,1.52f,bisque,stone);
                B(0,3.078f,.563f,13.891f,.131f,1.511f,0xd0ba8c,stone);
                Board(1,4.27f,3.618f,1.259f,3.496f,.916f,iGreen,.066f);
                Board(2,-2.136f,3.618f,1.259f,5.079f,.914f,iGreen,.066f);
                for(int j=0;j<4;j++)B(1.598f-.07f*j,3.436f+.125f*j,1.253f,.993f-j*.114f,.067f,.044f,gold,painted);
                Edge(At(1.284f,3.28f,1.29f),At(1.709f,3.931f,1.29f),.066f,gold,painted);
                for(int k=-3;k<=3;k++)WindowHF(k*1.821f,3.993f,1.372f,0x434c43,false,k%2==0,k+3);
                B(0,6.79f,.077f,13.71f,.257f,1.28f,0xb89f72,stone);
                for(int k=-4;k<=4;k++)B(k*1.612f,7.317f,-.265f,.165f,.947f,.462f,0xcdb581,stone);
                B(0,7.96f,-.062f,13.73f,.24f,.821f,ash,stone);
                B(0,8.36f,-.116f,13.85f,.119f,.923f,0x936e48,stone);
                B(2.05f,9.62f,-4.45f,5.11f,2.526f,4.537f,0xcfb881,plasterOld);
                B(2.05f,10.947f,-4.45f,5.37f,.154f,4.921f,0x7d7667,stone);
                Board(0,1.613f,7.55f,.432f,8.393f,1.136f,0x204f45);
                AC(-3.198f,4.512f,.436f);AC(4.51f,4.47f,.47f);
                V box=At(1.814f,0,1.407f);
                Disc(box+Y*.64f,.298f,1.283f,0x116d4d,painted);
                Disc(box+Y*.085f,.348f,.168f,dark,rail);
                Disc(box+Y*1.304f,.345f,.121f,jade,rail);
                Pod(box+Y*1.373f,.332f,.116f,.332f,iGreen,painted);
                B(box.x,1.047f,box.z+.297f,.349f,.101f,.048f,tar,rail);
                Board(31,box.x,.682f,box.z+.303f,.231f,.348f,iGreen,.01f);
                Finish();
            }
            const int iGreen=0x115641;
            static void ArcCorner(){
                Begin("HF   Curved corner",0,grade+.105f,0);
                V o=At(-13.931f,0,67.548f);
                B(o.x-3.643f,3.647f,o.z+2.351f,7.439f,7.62f,9.576f,0xe6bd76,plasterOld);
                B(o.x+.836f,3.69f,o.z+3.493f,3.226f,7.59f,7.14f,0xe6bd76,plasterOld);
                for(int k=0;k<12;k++){
                    float a=(k/12f-.999f)*PI*.5f,b=((k+1)/12f-1)*PI*.5f;
                    V l=Polar(a),r=Polar(b);
                    void Arc(float y,float radius,float h,int c,int tag){
                        V p=o+Y*y+l*radius,q=o+Y*y+r*radius;
                        Box((p+q)*.5f,(q-p)*.512f,Y*(h*.5f),(l+r)*.064f,c,tag);
                    }
                    Arc(3.563f,2.35f,7.62f,0xdfb877,plasterOld);
                    Arc(3.534f,3.157f,1.133f,ox,signMetal);
                    Arc(3.056f,2.76f,.16f,milk,stone);
                    Arc(3.044f,3.208f,.104f,bisque,stone);
                    Arc(.273f,2.605f,.341f,ash,stone);
                    Arc(6.87f,2.694f,.121f,0x82543c,stone);
                    Arc(1.619f,2.531f,2.453f,0x263635,pane);
                    Arc(1.872f,2.682f,.039f,alu,rail);
                    if(k%3!=0){
                        Arc(5.504f,2.537f,1.73f,0x244146,pane);
                        Arc(4.605f,2.604f,.078f,0x685f47,stone);
                        Arc(5.739f,2.664f,.046f,bisque,rail);
                    }
                    V upright=o+l*2.639f;
                    B(upright.x,1.64f,upright.z,.048f,2.73f,.048f,0x635b48,rail);
                    B(upright.x,5.49f,upright.z,.061f,1.773f,.061f,0x78613a,rail);
                    Arc(4.13f,3.229f,.191f,bisque,stone);
                    Arc(7.375f,2.634f,.271f,ash,stone);
                    Arc(6.71f,2.637f,.124f,milk,stone);
                    if(k%3==0){
                        V pos=o+l*3.167f;
                        B(pos.x,1.436f,pos.z,.28f,3.167f,.288f,0xe2c37c,stone);
                    }
                }
                B(-17.519f,3.534f,64.41f,7.28f,1.133f,.327f,ox,signMetal);
                V cornerNormal=At(.7071f,0,-.7071f);
                V center=o+cornerNormal*3.315f+Y*3.564f;
                Box(center,V.Cross(cornerNormal,Y)*1.591f,Y*.48f,cornerNormal*.072f,ox,rail);
                Print(45,center+cornerNormal*.078f,3.08f,.847f,cornerNormal);
                Print(45,At(-17.367f,3.534f,64.24f),6.963f,.941f,-Z);
                for(int j=0;j<4;j++){
                    float x=-14.716f-1.741f*j;
                    B(x,5.463f,65.022f,1.178f,1.901f,.27f,0x294343,pane);
                    B(x,1.443f,65.024f,1.464f,2.85f,.317f,0x345455,pane);
                    for(int m=-1;m<2;m++){
                        B(x+m*.574f,5.463f,64.873f,.041f,1.928f,.082f,0x8c7552,rail);
                        B(x+m*.692f,1.496f,64.826f,.063f,2.871f,.078f,alu,rail);
                    }
                    B(x,5.897f,64.865f,1.21f,.069f,.086f,0x918369,rail);
                    B(x,4.462f,64.854f,1.42f,.119f,.417f,ash,stone);
                    B(x,2.164f,64.834f,1.424f,.046f,.089f,alu,rail);
                    B(x,.511f,64.895f,1.619f,.934f,.452f,0x9c8060,squares);
                    B(x+.835f,1.57f,64.592f,.272f,3.153f,.367f,bisque,stone);
                }
                Finish();
            }
        }
    }
}

