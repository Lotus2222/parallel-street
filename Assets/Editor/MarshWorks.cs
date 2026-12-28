using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Marsh {
            static void Cut(){
                // Some of the old gate is still standing behind the loading dock.
                Begin("MR   Vanishing point uphill",0,G(-14.19f),-14.19f);
                B(0,1.39f,-.464f,28,4.2f,.673f,0x7e5137,clay);
                B(0,3.43f,-.44f,28,.19f,.902f,0x95896d,cement);
                for(int s=-1;s<=1;s+=2){
                    B(s*2.499f,2.05f,-.156f,.782f,4.589f,.927f,0x8e785b,chipped);
                    B(s*2.499f,4.37f,-.156f,.947f,.189f,1.117f,grey,cement);
                    B(s*1.088f,1.858f,.02f,2.144f,3.87f,.221f,0x364846,enamel);
                    for(int j=0;j<13;j++)B(s*(.056f+.17f*j),1.864f,.136f,.047f,3.872f,.071f,0x3b493d,enamel);
                    Edge(new V(.094f*s,.116f,.18f),new V(2.074f*s,3.67f,.18f),.097f,0x333631,corrosion);
                    Ivy(new V(4.111f*s,3.423f,.298f),2.511f,1.387f,14);
                }
                Tube(new V(-2.272f,4.067f,-.18f),new V(2.262f,4.067f,-.18f),.086f,dark,ironwork);
                B(0,1.655f,.242f,.62f,.117f,.069f,dark,corrosion);
                Birch(new V(-4.14f,0,-3.47f),10.81f,3.07f,.32f,true);
                Birch(new V(6.177f,0,-2.53f),9.772f,3.81f,-.7f,true);
                Finish();
                Begin("MR   Water intake apron");
                for(int s=-1;s<=1;s+=2){
                    float x=s*3.37f;
                    B(s*28.754f,grade+.135f,52.211f,51.244f,.599f,.849f,0x888472,cement);
                    B(x,grade+.61f,51.66f,.612f,1.611f,1.193f,grey,cement);
                    B(x,grade+1.433f,51.66f,.718f,.117f,1.247f,lichen,cement);
                    B(x,grade+.923f,51.025f,.416f,.432f,.115f,0x413831,corrosion);
                    for(int i=0;i<25;i++){
                        float u=s*(3.83f+i*1.883f);
                        B(u,grade+.646f,52,.131f,1.19f,.12f,green,ironwork);
                    }
                    Tube(new V(x,grade+1.189f,52),new V(s*49,grade+1.189f,52),.046f,green,ironwork);
                }
                for(int j=-2;j<=2;j++){
                    V p=new V(1.479f*j,grade,52.081f);
                    B(p.x,grade-.028f,p.z,1.471f,.449f,.477f,0x827964,cement);
                    Tube(p,p+Y*.889f,.056f,0x674332,corrosion,10,-1,true);
                    Tube(p,p+Y*.327f,.089f,dark,ironwork,9,-1,true);
                }
                Tube(new V(-3.27f,grade+.884f,52.081f),new V(3.27f,grade+.884f,52.081f),.049f,0x545140,corrosion,12);
                Tube(new V(-3.27f,grade+.541f,52.081f),new V(-1.47f,grade+.541f,52.081f),.021f,dark,ironwork);
                Tube(new V(1.45f,grade+.541f,52.081f),new V(3.27f,grade+.541f,52.081f),.021f,dark,ironwork);
                // Flight of service steps just visible under the pool.
                for(int j=0;j<23;j++){
                    float top=grade-.213f*j;
                    B(-4.607f,top-.623f,52.624f+.382f*j,2.351f,1.239f,.399f,0x807e64,cement);
                }
                for(int i=-1;i<=1;i+=2){
                    V a=new V(-4.607f+i*1.07f,grade+.87f,52.61f);
                    for(int j=0;j<=5;j++){
                        V pos=a+4*j*new V(0,-.213f,.382f);
                        Tube(pos-Y*1.08f,pos,.043f,dark,corrosion);
                    }
                    Tube(a,a+new V(0,-4.27f,7.653f),.046f,0x594232,corrosion,10);
                }
                // Twin penstocks, one broken short and flooded.
                for(int j=0;j<2;j++){
                    float x=6.413f+j*1.792f;
                    V a=new V(x,grade-1.63f,51.28f),b=new V(x,water+1.578f,57.913f+j*3.89f);
                    Tube(a,b,.558f,0x694934,corrosion,24);
                    Flange(V.Lerp(a,b,.467f),(b-a).normalized,.558f);
                    Flange(b,(b-a).normalized,.558f);
                    Tube(b,b+.157f*Z,.549f,0x1c1d18,tar,24,-1,true);
                    B(x,water+.059f,b.z-1.31f,1.386f,2.659f,.736f,grey,cement);
                }
                Finish();
            }

            static void Landscape(){
                Begin("MR   Silt and forebay");
                B(0,water-.259f,116,358,.518f,138,0x434e45,pool);
                B(0,water-1.316f,166,362,3.49f,150,0x57603f,earth);
                for(int s=-1;s<=1;s+=2)
                    B(s*129.58f,water-1.591f,74.16f,140,3.713f,55.21f,0x556039,earth);
                Finish(false);
                Station("pump hall",18.683f,87.131f,196,26.58f,10.381f,7,0);
                Station("filters",36.379f,95.4f,197,10.133f,6.712f,3,1);
                Station("west stores",-42.204f,101.468f,162,22.886f,7.136f,6,2);
                Station("roof beyond",8,138,183,38,12.9f,9,2);
                Station("mill beyond",0,-27,0,24,9.3f,6,3);
                for(int s=-1;s<=1;s+=2){
                    Station("canal return "+s,s*25.352f,49.774f,0,21.521f,s==1?7.381f:4.68f,5,3);
                    Station("house "+s,s*58.287f,82.421f,180+s*66,19.282f,8.676f,5,2);
                }
                Begin("MR   Still chimneys");
                Chimney(25.323f,103.825f,32.73f,1.531f);
                Chimney(-56.176f,134.188f,27.524f,1.831f);
                Chimney(41.312f,161.134f,42.81f,1.871f);
                Chimney(-8,-41,25.4f,1.071f);
                for(int j=0;j<3;j++){
                    V c=new V(-29.533f-j*5.926f,water,141.181f);
                    Tube(c,c+Y*16.29f,2.873f,0x878674,cement,22,-1,true);
                    Tube(c+Y*16.28f,c+Y*17.348f,2.882f,green,roofing,22,.67f,true);
                    for(int k=0;k<4;k++)Tube(c+3.95f*(k+1)*Y,c+(3.95f*(k+1)+.19f)*Y,2.91f,green,ironwork,22);
                }
                Finish(false);
                Sluice();
                Trestle();
                MarshBank();
            }

            // Tall factory windows are individual panes in heavy reveals. Moss collects on the parapet and sills.
            static void Station(string name,float x,float z,float angle,float width,float h,int bays,int type){
                bool near=type==0;
                float baseY=type==3?(z<0?1.013f:G(z)-.33f):water+.321f;
                float a=width*.5f,d=near?5.788f:4.717f;
                Begin("MR   "+name,x,baseY,z,angle);
                int color=type==0?0x905637:type==2?0x7f6851:0x87765b;
                int k=type==0||type==2?clay:chipped;
                B(0,h*.5f-.432f,-d,width,h+.916f,d*2,color,k);
                B(0,.178f,-d,width+.46f,2.35f,d*2+.872f,0x766f5d,cement);
                B(0,1.366f,-d,width+.646f,.277f,d*2+.949f,grey,cement);
                B(0,h-.396f,-d,width+.459f,.326f,d*2+.38f,0x938876,cement);
                B(0,-.278f,.96f,width+1.04f,1.359f,1.942f,0x827969,cement);
                float pitch=width/bays;
                for(int j=0;j<=bays;j++){
                    float u=pitch*j-a;
                    B(u,h*.5f,.08f,.508f,h+.06f,.643f,color,k);
                    B(u,.496f,.201f,.861f,2.245f,.842f,0x766b57,cement);
                    B(u,h-.668f,.14f,.685f,.662f,.738f,0x977255,clay);
                    if(j==bays)continue;
                    float f=u+.5f*pitch;
                    if(near&&j==5){
                        B(f,2.94f,.118f,pitch-.816f,5.21f,.248f,0x232822,tar);
                        for(int i=0;i<=8;i++)B(f,.578f+i*.58f,.29f,pitch-.785f,.061f,.184f,0x473e30,corrosion);
                        Fanlight(f,7.4f,2.34f,2.916f,5,5);
                    }else Fanlight(f,h*.52f+.39f,pitch-.981f,h-3.43f,near?5:3,near?10:5);
                    if(near&&j!=4)Ivy(new V(u+.348f,h-.381f,.482f),R(2.16f,5.83f),.756f,7);
                }
                for(int s=-1;s<=1;s+=2){
                    float edge=a*s;
                    for(int j=0;j<4;j++){
                        float at=-2*d*(j+.5f)/4;
                        B(edge+s*.01f,h*.548f,at,.275f,h-3.3f,1.805f,0x414840,bottleGlass);
                        B(edge+s*.15f,h*.548f,at,.097f,h-3.3f,.069f,0x35322a,ironwork);
                        for(int m=-3;m<=3;m++)B(edge+s*.15f,h*.548f+(h-3.3f)*m/8,at,.12f,.059f,1.806f,green,ironwork);
                        B(edge+s*.126f,1.92f,at,.438f,.139f,2.176f,grey,cement);
                    }
                    Tube(new V(edge-s*.35f,-.067f,.51f),new V(edge-s*.35f,h+.12f,.51f),.141f,0x553c2e,corrosion,12);
                    if(near)for(int i=0;i<9;i++){
                        float u=s*(a-.132f);
                        B(u,.057f,i*1.274f-10,.277f,2.64f,.374f,0x5b5850,cement);
                    }
                }
                Ridge(a,d,h,near?2.725f:1.713f,near||type==2,k,color);
                if(near){
                    float g=-a+4.381f;
                    B(g,h*.489f,.861f,4.113f,h+.197f,2.716f,0x826245,chipped);
                    B(g,h+.148f,.865f,4.491f,.49f,2.937f,grey,cement);
                    B(g,h+.58f,.73f,3.573f,.547f,2.579f,0x675940,clay);
                    B(g,h+.866f,.73f,3.948f,.127f,2.725f,0x56584a,roofing);
                    for(int j=0;j<3;j++){
                        B(g+.869f*(j-1),h*.57f,2.24f,.642f,6.414f,.162f,0x233335,bottleGlass);
                        for(int u=0;u<12;u++)B(g+.869f*(j-1),2.863f+u*.536f,2.336f,.743f,.063f,.108f,dark,ironwork);
                    }
                    for(int j=0;j<=13;j++){
                        V p=new V(-a+j*2.006f,.421f,1.873f);
                        Tube(p,p+1.093f*Y,.037f,green,ironwork);
                    }
                    for(int k2=0;k2<2;k2++)Tube(new V(-a,1.01f+.5f*k2,1.873f),new V(a,1.01f+.5f*k2,1.873f),.04f,dark,ironwork);
                }
                Finish(false);
            }
            static void Chimney(float x,float z,float height,float r){
                V start=new V(x,z<0?0:water,z);
                float R0(float t)=>r*(1-.464f*t);
                Tube(start,start+height*Y,r,0x855137,clay,32,R0(1),true);
                B(x,start.y+1.156f,z,3*r,4.318f,r*3,0x766857,chipped);
                for(float v=.144f;v<1;v+=.105f){
                    float rr=R0(v);
                    Tube(start+height*v*Y,start+(height*v+.119f)*Y,rr+.04f,dark,ironwork,28,rr+.04f,true);
                }
                Tube(start+height*.96f*Y,start+height*Y,.627f*r,0x594c38,clay,28,.622f*r,true);
                float y=start.y+.803f*height;
                Loop(new V(x,y,z),X*r*1.06f,Z*r*1.06f,.096f,0x47372a,32);
                Loop(new V(x,y+1.14f,z),X*r*1.06f,Z*r*1.06f,.036f,0x47372a,32);
                for(int i=0;i<14;i++){
                    V u=Dir(i*PI/7)*r*1.06f,p=new V(x,y,z);
                    Tube(p+u*.548f-.492f*Y,p+u,.055f,oxidised,corrosion);
                    Tube(p+u,p+u+Y*1.14f,.038f,dark,ironwork);
                }
                foreach(int s in new[]{-1,1})Tube(start-Z*r+.229f*s*X,start-Z*r*.66f+.229f*s*X+Y*height*.83f,.034f,dark,ironwork);
                for(float v=0;v<.83f;v+=.296f/height)
                    B(x,start.y+height*v,z-r*(1-.34f*v/.83f),.481f,.034f,.046f,dark,ironwork);
            }
        }
    }
}
