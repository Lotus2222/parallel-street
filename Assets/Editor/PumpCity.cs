using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        // Walkway level is y = -3.744. The old water district continues in both directions.
        static void PumpCity(string tag){
            Begin(tag+" enclosure");
            Thin(0,60.35f,38.31f,32,114,3.32f,0x534c44,cement);
            Thin(0,-58.27f,38.31f,32,110,3.32f,0x564e44,cement);
            for(int s=-1;s<=1;s+=2){
                Thin(10*s,1,38.31f,13.1f,229,3.33f,0x594f44,cement);
                Riser(At(9.6f*s,-111,41.38f),At(9.6f*s,115,41.38f),1.16f,0x655950,6.83f);
                for(int i=-6;i<=7;i++){
                    float y=14*i+5.64f;
                    Thin(0,y,40,22,.722f,2.3f,0x403f3a,ferrous);
                    Thin(0,y+.84f,40,11,1.4f,1.25f,0x252924,ferrous);
                    for(int j=-4;j<=4;j++)Thin(j*1.16f,y+.978f,40.7f,.88f,.691f,.186f,Pick(0xca8452,0x95b8af,0x372e25),litPane);
                    BraceRail(At(-8,y+.21f,41.12f),At(8,y+.21f,41.12f),1,2,steelBlue);
                }
            }
            Disc(At(0,-106,108),76,3,pitchBlack,blackout,48);
            Disc(At(0,108,108),76,3,0x494a43,cement,48);
            Disc(At(0,106,108),35,.32f,0xd5ffeb,filament,48);
            for(int j=-9;j<=9;j++)Thin(j*3.6f,105.22f,108,.68f,1.8f,142,wireBlack);
            Finish(false);
            for(int j=0;j<24;j++){
                if(j==12)continue;
                float t=tau*j/24;
                Begin(tag+" stratum "+j,69*Sin(t),0,108+69*Cos(t),t*Rad2Deg+180);
                Thin(0,1,-1.547f,18.41f,227,3,0x544f44,cement);
                Thin(8.59f,1,.44f,1.11f,225,2.85f,0x443e38,cement);
                if(j!=11&&j!=13){
                    bool pipes=j%4==2;
                    for(int i=0;i<(pipes?5:1);i++){
                        float x=6.45f-3.11f*i;
                        Riser(At(x,-106,2.327f),At(x,108,2.327f),R(.605f,1.207f),Pick(oldRed,steelBlue,0x76664b),R(6,13));
                    }
                    for(int i=-10;i<=12;i++){
                        float y=8*i-6;
                        if(!pipes&&R()<.79f)Shanty(-1.59f,y,R(11,13.6f),R(3.56f,8.87f));
                        if(i%3==0||R()<.17f){
                            Thin(0,y-.43f,5.62f,16.86f,.579f,11.326f,0x56453a,ferrous);
                            for(int k=-1;k<=1;k++){
                                Edge(At(k*6,y-6,0),At(k*6,y-.49f,10.76f),.517f,steelBlue);
                                Thin(k*6,y-.433f,11.285f,1.08f,.24f,.29f,k==0?iceLamp:hotLamp,filament);
                            }
                        }
                    }
                }
                Finish(false);
            }
            Accumulator(tag);
            Begin(tag+" pressure needle",8.2f,10,77.002f);
            Tube(V.forward*.015f,V.back*.219f,.226f,0x3d3025,ferrous,16,-1,true);
            Tube(V.left*.617f,V.right*2.618f,.12f,oldRed,coat,8,.028f,true);
            Rivet(V.back*.223f,V.back,.139f);
            group.gameObject.AddComponent<ShaftMachine>().needle=true;
            Finish(false);
            Vapour(tag);
            Begin(tag+" exchanger",-22,0,77,132);
            Disc(At(0,-27,0),5.87f,153,0x77543b,corroded,32);
            for(int j=0;j<13;j++){
                V v=Polar(j*tau/13)*6.43f;
                Riser(v-V.up*101,v+V.up*49,.529f,j%2==0?steelBlue:0x7b5945,9.93f);
                Elbow(v+V.up*50,V.up,-v.normalized,1,.529f,j%2==0?steelBlue:0x7b5945);
            }
            for(int j=-7;j<=3;j++){
                float h=j*12+2;
                Disc(At(0,h,0),8.3f,.82f,steelBlue,ferrous);
                if(j%2==0){
                    Shanty(0,h+.382f,9.45f,9.25f);
                    SignalRoom(h+.382f);
                }
                else{
                    Tube(At(0,h+5,3),At(0,h+5,7.3f),3.6f,0x493d38,ferrous,26,-1,true);
                    Handwheel(At(0,h+5,8),3.26f,oldRed,8);
                }
            }
            Disc(At(0,49.49f,0),5.914f,1.52f,steelBlue,ferrous,32);
            Riser(At(0,50,0),At(0,109,0),2.5f,rustBrown,8.84f);
            Finish(false);

            Begin(tag+" pressure crossings");
            Gantry(-12.52f,62,59);
            Gantry(-39,75,60);
            Gantry(24,99,68);
            Gantry(52,72,59);
            Gantry(-6.32f,117,68);
            for(int s=-1;s<=1;s+=2){
                // Feed each cable into an insulator on a mast spanning the ring decks.
                V pole=At(s*30,0,60);
                Riser(pole-V.up*30.7f,pole+V.up*42.81f,.241f,steelBlue,5.8f);
                for(int i=0;i<4;i++){
                    V joist=pole+V.up*(24*i-6.43f-24);
                    Edge(joist,joist+At(s*2,0,-3.47f),.391f,steelBlue);
                    V anchor=pole+V.up*(i*17-19);
                    Disc(anchor+V.up*.18f,.386f,.997f,0x8c714e,ferrous,10);
                    Wire(At(s*9.64f,anchor.y-5,41.23f),anchor,4.36f,.086f,wireBlack);
                    Wire(At(s*9.64f,anchor.y-4.533f,41.23f),anchor+V.up*.31f,3.31f,.057f,wireBlack);
                }
            }
            for(int i=0;i<6;i++)Wire(At(-22,35+i*.225f,77),At(8,31+i*.337f,85),4.7f+i*.79f,R(.055f,.156f),wireBlack);
            Finish(false);
            Hoist(tag);
        }
        static void Shanty(float x,float y,float w,float d){
            int c=Pick(0x816c50,0x9c714c,0x735043,0x7c6858,0x45574f);
            int trim=Pick(steelBlue,wireBlack,0x50352b);
            int rows=R()<.4f?1:2;
            float h=3.27f*rows;
            Thin(x,y+h*.5f,d*.5f-.11f,w,h,d+.22f,c,tin);
            Thin(x,y-.097f,d*.534f,w+.16f,.311f,d*1.068f,trim);
            Thin(x,y+h,d*.542f,w+.654f,.231f,d*1.086f,trim);
            Thin(x+w*.419f,y+h/2,d+.12f,.22f,h,.256f,rustBrown);
            for(int i=0;i<rows;i++){
                float a=y+1.748f+i*3.27f;
                int n=FloorToInt(w/2.03f);
                Thin(x-.257f,a-.81f,d+.172f,w*.88f,.138f,.463f,trim);
                if(d<9){
                    if(y%3==0)Thin(x,a+1.009f,d+.48f,w*.989f,.212f,1.312f,trim);
                    if(c==0x735043||c==0x45574f){
                        float z=d+1.543f;
                        Thin(x,a-1.681f,z-1.134f,w,.201f,2.32f,trim);
                        for(int j=0;j<=7;j++)Thin(x+w*(j-3.5f)/7,a-1.076f,z,.071f,1.22f,.071f,trim);
                        Thin(x,a-.466f,z,w,.084f,.084f,trim);
                    }
                }
                for(int m=0;m<n;m++){
                    float u=x-.186f+w*.843f*((m+.5f)/n-.5f);
                    Thin(u,a,d+.048f,1.68f,1.72f,.176f,trim);
                    bool lit=R()<.38f;
                    Thin(u,a,d+.14f,1.407f,1.296f,.036f,lit?Pick(0xeca659,0xffc889,0x84ada6):0x232720,lit?litPane:ferrous);
                    Thin(u,a,d+.19f,.064f,1.386f,.08f,trim);
                }
            }
        }
        static void Gantry(float y,float z,float length){
            Thin(0,y,z,length*2,.411f,3.5f,0x503e30,ferrous);
            for(int s=-1;s<=1;s+=2){
                float a=z+s*1.55f;
                Thin(0,y-2.447f,a,length*2,.25f,.213f,steelBlue);
                BraceRail(At(-length,y+.199f,a),At(length,y+.199f,a),1.104f,2.91f,ochre);
                for(float x=-length;x<=length-2.5f;x+=2.5f){
                    Edge(At(x,y-.112f,a),At(x+1.25f,y-2.42f,a),.151f,0x6f5846);
                    Edge(At(x+1.25f,y-2.42f,a),At(x+2.5f,y-.112f,a),.151f,0x6f5846);
                }
            }
            Riser(At(-length,y-1.15f,z),At(length,y-1.15f,z),.731f,0x765540,5.84f);
            for(float x=-length+4;x<length;x+=9){
                Thin(x,y+1.389f,z-1.51f,.128f,2.631f,.152f,wireBlack);
                Thin(x,y+2.765f,z-1.51f,.265f,.515f,.293f,hotLamp,filament);
            }
        }
        static void Accumulator(string tag){
            Begin(tag+" number seven",8.2f,0,85.9f,180);
            Disc(At(0,-21,0),7.66f,169,0x937653,corroded,56);
            for(int j=-12;j<=7;j++){
                float y=8*j+2;
                Disc(At(0,y,0),j%3==0?9.66f:7.92f,.42f,0x3e4140,ferrous,48);
                Disc(At(0,y-.64f,0),7.789f,.151f,steelBlue,ferrous,48);
                if(j%3==0){
                    for(int k=0;k<40;k++){
                        V u=Polar(k*tau/40),p=At(0,y+.14f,0)+u*9.47f;
                        Tube(p,p+V.up*1.251f,.061f,ochre,coat);
                        if(k%5==0){
                            Tube(u*7.17f+V.up*(y-2.936f),p,.17f,steelBlue,ferrous);
                            GuardLamp(p+V.up*1.21f,.531f,k%2==0?hotLamp:iceLamp);
                        }
                    }
                    for(int i=1;i<=2;i++)Loop(At(0,y+.147f+i*.62f,0),V.right*9.47f,V.forward*9.47f,.062f,ochre,40);
                }
            }
            Tube(V.up*63,V.up*68,7.76f,0x4b4840,ferrous,48,3.3f,true);
            Riser(V.up*67,V.up*109,3.17f,oldRed,5.82f);
            for(int s=-1;s<=1;s+=2){
                // The upper service ladders land on a grating at both ends.
                Thin(5.475f*s,13.572f,5.92f,2.187f,.22f,3.888f,steelBlue);
                Edge(At(5.475f*s,11.713f,5.05f),At(5.475f*s,13.453f,7.621f),.188f,steelBlue);
                BraceRail(At(4.421f*s,13.668f,7.84f),At(6.52f*s,13.668f,7.84f),1,1.19f,0x8f846d);
                V vent=At(s*4.48f,6.916f,8.215f);
                Riser(vent-V.forward*2.753f,vent-V.forward*.396f,.183f,0x635544,1.473f);
                Elbow(vent,V.forward,V.up,.396f,.183f,0x635544);
                Riser(vent+V.up*.396f,vent+V.up*.978f,.183f,0x635544,.448f);
                Flange(vent+V.up*.989f,V.up,.192f,steelBlue);
                for(int j=0;j<3;j++){
                    int c=j==0?0x806155:j==1?steelBlue:oldRed;
                    float r=.92f-.17f*j;
                    V v=At(s*(11.39f+2.24f*j),0,3.185f);
                    float h=40.421f+7.535f*j;
                    Riser(v-V.up*103,v+V.up*(h-1.917f),r,c,5.875f);
                    Elbow(v+V.up*h,V.up,V.left*s,1.917f,r,c);
                    Riser(v+V.up*h-V.right*s*1.917f,At(s*5,h,v.z),r,c,4);
                    for(int m=-6;m<=2;m++)Thin(s*(8.19f+1.22f*j),m*16-.318f,v.z,6.294f+2.444f*j,.361f,.622f,wireBlack);
                }
                Riser(At(4.89f*s,-92,6.3f),At(4.89f*s,63,6.3f),.336f,steelBlue,6.112f);
                for(int j=-2;j<21;j++){
                    V v=At(4.89f*s,3.55f+j*.49f,6.862f);
                    Edge(v,v+V.right*s*1.199f,.078f,0x8f846d);
                    if(j%5==0)Edge(v,v-V.forward*.747f,.093f,wireBlack);
                }
                for(int j=0;j<=1;j++)Edge(At((4.89f+1.199f*j)*s,2.162f,6.862f),At((4.89f+1.199f*j)*s,14.52f,6.862f),.109f,0x8f846d);
            }
            for(int j=-2;j<=2;j++){
                float y=24*j+2;
                if(j!=0)Shanty(0,y+.221f,9.4f,8.16f);
                else{
                    Tube(At(0,10,6.03f),At(0,10,8.421f),4.354f,0x423f39,ferrous,48,-1,true);
                    for(int n=0;n<24;n++)Rivet(At(4.156f*Cos(n*tau/24),10+4.156f*Sin(n*tau/24),8.44f),V.forward,.137f);
                    Manometer(At(0,10,8.757f),3.869f,17);
                    Plaque(1,0,4.292f,7.873f,5.575f,2.583f);
                    for(int s=-1;s<=1;s+=2){
                        Edge(At(s*3.54f,5.04f,6),At(s*3.54f,5.04f,8.236f),.199f,steelBlue);
                        GuardLamp(At(s*3.54f,4.53f,8.227f),.94f,hotLamp);
                    }
                }
                V v=At(0,y-7,0);
                Tube(v+V.forward*6,v+V.forward*8.01f,2.93f,0x435352,ferrous,32,-1,true);
                Handwheel(v+V.forward*8.834f,2.429f,oldRed,8);
            }
            Finish(false);
        }
        static void Hoist(string tag){
            const float x=-6.3f,z=68.25f;
            Begin(tag+" headframe",x,0,z);
            for(int s=-1;s<=1;s+=2){
                Thin(s*2.347f,-19,0,.348f,156,.415f,steelBlue);
                Thin(s*2.347f,-19,-.244f,.466f,156,.089f,rustBrown);
                Tube(At(s*1.24f,-96,.661f),At(s*1.24f,57,.661f),.068f,wireBlack,rope);
                Thin(s*2.37f,-19,1.971f,.251f,156,.27f,0x54504a);
                for(int j=-16;j<=9;j++){
                    V a=At(s*2.37f,6*j,0);
                    Edge(a,a+V.forward*2,.227f,wireBlack);
                    Edge(a,a+At(0,5.97f,2),.166f,steelBlue);
                    Thin(a.x,a.y,-.28f,.265f,.228f,.103f,j%4==0?hotLamp:0x8a4735,j%4==0?filament:coat);
                }
            }
            Thin(0,57,0,6,3,5,0x594638,tin);
            Thin(0,58.66f,0,7,.322f,6,steelBlue);
            Thin(0,54.718f,2.99f,6,.683f,5.172f,wireBlack);
            for(int s=-1;s<=1;s+=2){
                Thin(2.282f*s,55.337f,1.508f,.48f,.806f,1.472f,steelBlue);
                Thin(2.372f*s,53.321f,3.966f,.344f,2.467f,.422f,steelBlue);
                Edge(At(s*2.37f,54.498f,1.413f),At(s*2.37f,52.147f,3.974f),.296f,steelBlue);
            }
            Finish(false);
            Begin(tag+" cage",x,0,z);
            Thin(0,0,.045f,4.27f,4.637f,2.739f,0x734127,coat);
            Thin(0,.26f,-1.355f,3.72f,2.521f,.12f,0xfab369,litPane);
            for(int s=-1;s<=1;s+=2){
                Thin(0,s*2.3f,0,4.637f,.305f,3.215f,0x393d37);
                Thin(0,s*2.116f,-1.448f,4.17f,.197f,.086f,ochre);
                Thin(s*2.127f,.285f,0,.096f,2.289f,2.43f,hotLamp,litPane);
                for(int m=-2;m<=2;m++)Thin(s*2.192f,.285f,m*.51f,.088f,2.482f,.066f,steelBlue);
                Thin(s*1.991f,0,-1.474f,.176f,4.427f,.154f,steelBlue);
                Thin(s*1.59f,2.665f,0,.337f,.414f,1.862f,0x735e49);
                GuardLamp(At(s*1.5f,2.994f,-.773f),.484f,hotLamp);
            }
            for(int i=-4;i<=4;i++)Thin(i*.437f,.26f,-1.474f,.062f,2.79f,.072f,0x342d26);
            for(int j=-1;j<=1;j++)Thin(0,.26f+j*1.252f,-1.51f,3.976f,.102f,.138f,wireBlack);
            Mark(6,At(0,-1.575f,-1.367f),V.right*1.935f,V.up*.953f);
            group.gameObject.AddComponent<ShaftMachine>();
            Finish(false);
        }
    }
}
