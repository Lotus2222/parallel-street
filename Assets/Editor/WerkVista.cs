using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane {
    static partial class Meridian {
        static void CampusStreet(){
            Begin("DM grove");
            for(int j=0;j<6;j++){
                V a=j==0?P(-3.21f,-5):j==1?P(3.479f,9.46f):j==2?P(-3.63f,17.322f):j==3?P(3.29f,34.442f):j==4?P(-3.813f,43.67f):P(4.141f,49.02f);
                B(a.x,a.y+.106f,a.z,1.294f,.241f,1.453f,0x52463a,140);
                B(a.x,a.y+.263f,a.z,1.19f,.089f,1.341f,0x364431,grass);
                Grove(a+Y*.216f,5.452f+(j%3)*1.471f,j%3==1,Pick(0x607834,0x887d39,0x8e963d));
                Hit(a.x,a.y+.557f,a.z,1.25f,1.348f,1.43f);
            }
            for(int i=0;i<6;i++){
                V ground=P((i%2==0?-1:1)*2.916f,-8.321f+i*10.014f);
                Tube(ground,ground+Y*3.132f,.047f,soot,iron,10);
                Tube(ground,ground+Y*.292f,.116f,soot,iron,14,.087f,true);
                Tube(ground+Y*2.966f,ground+Y*3.064f,.138f,soot,iron,14,-1,true);
                Pod(ground+Y*3.246f,.219f,.219f,.219f,0xffedc4,bulb,18);
                Hit(ground.x,ground.y+1,ground.z,.194f,2.341f,.194f);
            }
            Finish();
            for(int j=0;j<3;j++){
                int s=j==0?1:-1;
                float z=j==0?13.674f:j==1?33.615f:45.766f;
                Begin("DM bench "+j,s*3.386f,G(z),z,-s*90);
                for(int i=-1;i<=1;i++){
                    B(0,.461f,.05f+i*.165f,2.21f,.047f,.146f,j==0?oxideRed:0xad7a44,plank);
                    B(0,.773f+.134f*i,-.197f,.024f+2.171f,.123f,.062f,j==0?oxideRed:0xad7a44,plank);
                }
                for(int k=-1;k<=1;k+=2){
                    V leg=X*.752f*k;
                    V[] tube={P3(0,.953f,-.27f),P3(0,.478f,-.27f),P3(0,.406f,-.173f),P3(0,.406f,.246f),
                        P3(0,.34f,.292f),P3(0,.104f,.292f),P3(0,.038f,.23f),P3(0,.038f,-.29f)};
                    for(int i=1;i<tube.Length;i++)Strut(leg+tube[i-1],leg+tube[i],.027f,soot,iron);
                }
                Hit(0,.433f,0,2.19f,1.017f,.552f);Finish();
            }
            // Letterpress sheets, each a separately framed relief on the board.
            Begin("DM exhibition",-3.413f,G(12.681f),12.681f,90);
            for(int j=-1;j<=1;j++){
                float x=j*.985f;
                B(x,1.359f,0,.958f,1.456f,.051f,soot,iron);
                B(x,1.359f,.032f,.913f,1.396f,.026f,j==0?ochre:creamWhite,render);
                B(x,.25f,-.022f,.045f,1.453f,.051f,soot,iron);
                V p=P3(x,1.517f,.055f);
                Tube(p,p+Z*.012f,.321f,j==1?oxideRed:soot,iron,48,-1,true);
                for(int k=0;k<4;k++)B(x-.096f+.104f*k,1.34f,.081f,.073f,.526f,.017f,j==0?creamWhite:j==1?soot:ultra,iron);
                Letters(j==0?"1926":j==-1?"DRUCK":"KURS",P3(x,.918f,.071f),.119f,jet,iron,1.28f);
            }
            Hit(0,1,0,2.9f,2.186f,.155f);Finish();
        }
        const float campus=-8.561f;
        static void Grounds(Exhibition exhibition){
            const float floor=campus;
            CampusGarden(exhibition);
            WorkshopDistrict();
            Streetcar(exhibition);
            Begin("DM weaving wing",-15.44f,floor,89.3f,166);
            B(0,.887f,-4.2f,29.678f,1.829f,10,0x914631,brickwork);
            B(0,7.914f,-9.066f,29.691f,12.706f,.613f,0xbeb4a1,render);
            for(int j=0;j<3;j++){
                float y=1.864f+j*4.065f;
                B(0,y,-4.7f,29.453f,.281f,8.6f,creamWhite,render);
                Joinery(29.86f,y,4.064f,22,soot,iron);
                B(0,y+1.44f,0,29.86f,.056f,.104f,soot,iron);
                for(int k=-3;k<=3;k++){
                    B(k*4.303f,y+2.02f,-1.945f,.364f,4.117f,.478f,creamWhite,render);
                    B(k*4.303f,y+3.442f,-3.572f,3.06f,.142f,.382f,0xffe1a7,bulb);
                }
            }
            for(int s=-1;s<=1;s+=2){
                B(s*14.901f,7.812f,-4.32f,.04f,12.084f,8.6f,0x314956,clear);
                for(int k=0;k<9;k++)B(s*14.974f,7.823f,-.04f-k*1.044f,.117f,12.16f,.081f,soot,iron);
            }
            B(0,14.202f,-4.379f,30.39f,.516f,9.634f,creamWhite,render);
            B(0,14.496f,-4.381f,30.53f,.115f,9.678f,soot,iron);
            WeavingHall();
            Finish();
            Glaze("DM weaving wing",-15.44f,floor,89.3f,166,22,29.86f,4.026f,3,4.065f,true,1.881f);
            Begin("DM typography tower",1.417f,floor,91.03f,180);
            B(0,9.755f,-2.82f,4.245f,19.54f,9,creamWhite,render);
            B(0,19.633f,-2.82f,4.357f,.168f,9.116f,soot,iron);
            B(0,1.84f,1.732f,3.22f,3.832f,.271f,oxideRed,iron);
            B(0,3.75f,2.67f,7.129f,.354f,3.061f,soot,iron);
            Letters("ATELIER",P3(.62f,11.659f,1.811f),1.427f,soot,iron,1.241f,true);
            DoorLanding();
            Finish();
            Begin("DM office bridge",13.24f,floor,94.61f,180);
            B(0,7.104f,-3.55f,20.491f,6.639f,7.213f,creamWhite,render);
            for(int j=0;j<2;j++)WindowStrip(19.362f,5.564f+j*2.922f,.093f,18,1.816f);
            for(int s=-1;s<=1;s+=2)B(7.77f*s,1.97f,-3.46f,.596f,4.22f,4.444f,soot,iron);
            Finish();
            Begin("DM ateliers",24.29f,floor,85.76f,197);
            B(0,9.682f,-5,16.94f,19.42f,10,creamWhite,render);
            for(int j=0;j<5;j++)for(int k=-2;k<=2;k++){
                float x=k*3.122f,y=3.013f+j*3.215f;
                B(x,y+1.242f,.034f,1.412f,2.569f,.132f,0x2f4347,clear);
                B(x,y+1.33f,.122f,.067f,2.491f,.113f,soot,iron);
                Balustrade(x,y,.042f,2.071f,1.422f);
            }
            AtelierRoof();
            Finish();
        }
        static void WeavingHall(){
            // Lift the shadows behind the glazed corner with a separate set
            // of stair flights, loom benches and suspended samples.
            for(int j=0;j<3;j++){
                float y=1.864f+j*4.065f;
                B(0,y+.167f,-.34f,29.74f,.342f,.25f,soot,iron);
                for(int i=-4;i<=4;i++){
                    float x=i*3.031f;
                    if(i<2){
                        B(x,y+1.2f,-1.36f,2.29f,.136f,1.12f,0xb67c45,plank);
                        for(int k=-1;k<=1;k+=2)B(x+k*.912f,y+.6f,-1.34f,.116f,1.21f,.902f,soot,iron);
                        if((i+j)%3==0){
                            V a=P3(x-.892f,y+1.23f,-1.02f);
                            Box(a+X*.791f+Y*.48f-Z*.144f,X*.804f,Y*.503f-Z*.164f,Z*.052f,creamWhite,render);
                            B(x+.58f,y+1.82f,-1.039f,.141f,1.13f,.14f,soot,iron);
                        }else{
                            V p=P3(x+.273f,y+1.27f,-1.14f);
                            for(int l=-1;l<=1;l++)Tube(p+X*.43f*l,p+X*.43f*l+Y*.696f,.184f,l==0?0xf4d08d:0x675a46,plank,8,-1,true);
                        }
                    }
                    if(i==0||i==2+j%2||i==-4+j%2){
                        int hue=(i+j)%2==0?oxideRed:j==0?ultra:ochre;
                        B(x,y+2.42f,-2.39f,1.211f,2.764f,.072f,hue,render);
                        for(int k=0;k<4;k++)B(x,y+1.34f+k*.26f,-2.32f,1.216f,.102f,.051f,k==0?soot:creamWhite,render);
                    }
                }
                int s=j==1?-1:1;
                for(int k=0;k<20;k++){
                    float x=10.285f+(k-9.5f)*.323f*s;
                    B(x,y+.16f+.203f*k,-1.67f,.338f,.194f,1.45f,oxideRed,iron);
                    if(k%3==0)B(x,y+.65f+.203f*k,-.957f,.061f,1.083f,.062f,soot,iron);
                }
                Strut(P3(10.285f-s*3.12f,y+1.15f,-.961f),P3(10.285f+s*3.12f,y+5.025f,-.961f),.061f,soot,iron);
                for(int t=-10;t<=10;t++){
                    float x=t*1.36f;
                    int pattern=(j*13+t*17+49)%9;
                    if(pattern>2)continue;
                    float drop=pattern==0?1.48f:.816f;
                    B(x,y+4.014f-drop*.5f,-.317f,1.286f,drop,.057f,0xdac5a1,render);
                    B(x,y+3.991f-drop,-.274f,1.301f,.046f,.078f,soot,iron);
                }
            }
            B(-4.7f,15.901f,-6.02f,16.246f,2.942f,4.81f,creamWhite,render);
            B(-4.7f,15.99f,-3.589f,11,1.41f,.14f,0x263d40,159);
            for(int k=-5;k<=5;k++)B(k-4.7f,15.99f,-3.487f,.081f,1.41f,.092f,soot,iron);
            B(-4.7f,17.471f,-6.02f,16.74f,.241f,5.467f,soot,iron);
            for(int i=-8;i<=8;i++)B(i*1.778f,15.051f,-.44f,.058f,1.149f,.058f,soot,iron);
            B(0,15.58f,-.44f,28.62f,.083f,.082f,soot,iron);
            // Hopper windows in the clinker plinth.
            for(int k=-6;k<=6;k++)B(k*2.172f,.985f,.884f,1.844f,.639f,.192f,0x303d41,159);
        }
        static void DoorLanding(){
            B(0,1.958f,1.96f,3.089f,3.224f,.184f,soot,iron);
            for(int i=-1;i<=1;i+=2){
                B(i*.736f,1.946f,2.077f,1.42f,3.044f,.114f,oxideRed,iron);
                B(i*.736f,2.322f,2.162f,1.132f,1.792f,.11f,0x223540,159);
                B(i*.169f,1.58f,2.252f,.062f,.83f,.095f,0xdebf87,iron);
                Pod(P3(i*1.974f,2.834f,2.047f),.225f,.225f,.225f,0xffdcaa,bulb,12);
                for(int j=0;j<3;j++)B(i*1.864f,7.2f+j*4.1f,1.692f,.344f,2.24f,.073f,0x4c5254,159);
            }
            for(int i=0;i<5;i++)B(0,.327f-i*.091f,i==0?2.91f:3.84f+i*.426f,6.532f,.171f,i==0?1.956f:.477f,0xafa695,140);
            B(0,3.597f,4.09f,7.162f,.188f,.173f,oxideRed,iron);
            for(int s=-1;s<=1;s+=2)Strut(P3(s*2.93f,.327f,3.911f),P3(s*2.93f,3.6f,3.911f),.081f,soot,iron);
        }
        static void AtelierRoof(){
            B(0,19.523f,-5,17.182f,.278f,10.25f,soot,iron);
            B(0,20.846f,-6,13.41f,2.431f,4.241f,creamWhite,render);
            WindowStrip(11.93f,20.827f,-3.839f,9,1.283f);
            B(0,22.141f,-6,14.29f,.258f,4.946f,soot,iron);
            for(int i=-5;i<=5;i++){
                B(i*1.531f,20.119f,-.44f,.074f,1.12f,.074f,soot,iron);
                B(i*1.383f,1.647f,.028f,1.18f,2.21f,.124f,0x1f3335,159);
            }
            B(0,20.656f,-.44f,15.39f,.072f,.081f,soot,iron);
            B(0,.314f,.039f,16.84f,.672f,.224f,0x743426,brickwork);
            for(int s=-1;s<=1;s+=2){
                float x=8.5f*s;
                B(x,9.26f,-7.48f,.13f,17.526f,2.637f,0x183c48,159);
                for(int j=0;j<6;j++){
                    B(x,1.25f+3.219f*j,-3.229f,.116f,1.495f,3.846f,0x324047,159);
                    B(x+s*.157f,.521f+3.219f*j,-3.21f,.268f,.113f,4.114f,creamWhite,render);
                    B(x+s*.118f,3.165f+3.219f*j,-7.48f,.148f,.146f,2.7f,creamWhite,render);
                }
            }
            for(int f=0;f<5;f++)for(int i=-2;i<=2;i++){
                int pick=(f*7+i*19+43)%11;
                if(pick>3)continue;
                float x=i*3.122f,y=3.013f+f*3.215f;
                Box(P3(x,y+2.271f,.743f),X*.99f,Y*.065f,Y*(-.279f)+Z*.74f,pick==0?ochre:pick==2?ultra:oxideRed,render);
                B(x,y+1.849f,1.472f,2.021f,.29f,.054f,pick==0?ochre:pick==2?ultra:oxideRed,render);
            }
        }
    }
}
