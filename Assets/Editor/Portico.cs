using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Portico {
            const int stucco=260, cut=261, woodwork=262, reveal=263, black=264, sandBed=265, ochre=266,
                remote=267, ink=268, rolling=269, vapour=270, high=271, mould=272, foliage=273, polished=274, silhouette=275;
            const int bone=0xffe2a3, chalk=0xffedbe, earth=0xda8c35, burnt=0xbc572d, cinnabar=0xcb3620,
                green=0x1d5344, nightBlue=0x111d20, umber=0x482a1f, shade=0x202224, honeyGold=0xe3a34e;
            const float square=-10.15f;
            static readonly V X=V.right,Y=V.up,Z=V.forward;
            public static void Build(string label){
                var saved=mat;
                mat=Surface("Tempera");
                Platform(label,0xbb6a35,stucco,square,earth,sandBed,true);
                StartKerbs();
                Walkway(-1,-14,9,4.52f,3.55f,3.08f,7.12f,bone,"porch of the afternoon");
                Walkway(-1,29.8f,5,3.38f,4.33f,2.53f,5.33f,0xffda87,"lower loggia");
                Walkway(1,23.42f,4,5.22f,4.66f,3.67f,7.36f,0xc86337,"court in shade");
                House();
                Hilltop();
                Waiting();
                TerraceEdge();
                EndKerbs();
                Piazza();
                Freight();
                mat=saved;
            }

            // Arch planes face +Z. Negative Z is the deep soffit. The intrados
            // is built as a continuous half cylinder with actual open ends.
            static void Arc(float center,float foot,float spring,float roof,float span,float r,float thickness,int color,int kind,bool dress){
                float h=foot+spring,t=foot+roof;
                float half=span*.5f;
                int deep=0x392725;
                for(int s=-1;s<=1;s+=2){
                    float e=center+s*(half+r)*.5f;
                    B(e,foot+(spring-.76f)*.5f,-thickness*.5f,half-r,spring+.76f,thickness,color,kind);
                    B(e,(t+h)*.5f,-thickness*.5f,half-r,t-h,thickness,color,kind);
                    if(dress){
                        B(e,h-.034f,-thickness*.5f,half-r+.066f,.088f,thickness+.076f,Tone(color,.95f),kind);
                        B(e,foot+.007f,-thickness*.5f,half-r+.069f,.4f,thickness+.088f,Tone(color,.82f),kind);
                    }
                }
                int seg=dress?36:24;
                for(int j=0;j<seg;j++){
                    V Unit(int i)=>X*Cos(i*PI/seg)+Y*Sin(i*PI/seg);
                    V m=new V(center,h,0),u=Unit(j),v=Unit(j+1),a=m+u*r,b=m+v*r;
                    V c=new V(b.x,t,0),d=new V(a.x,t,0),z=Z*thickness;
                    Quad(b,a,d,c,color,kind);
                    Quad(a-z,b-z,c-z,d-z,deep,reveal);
                    Quad(a,b,b-z,a-z,Tone(color,.8f),kind,-(u+v).normalized);
                    if(!dress)continue;
                    V edge=Z*.034f;
                    V f=a+edge,g=b+edge,j1=g+v*.106f,j0=f+u*.106f;
                    Quad(g,f,j0,j1,Tone(color,.942f),kind);
                    Quad(a,b,g,f,Tone(color,.78f),kind);
                    Quad(j0,j1,j1-edge,j0-edge,Tone(color,.91f),kind);
                }
            }
            static void Walkway(int side,float from,int bays,float span,float x,float spring,float roof,int color,string name){
                float mid=from+span*bays*.5f,len=span*bays;
                Lot("MF   "+name,side,mid,x);
                // Each pier is plumb. The cornice drops in steps independently of the road.
                for(int j=0;j<bays;j++){
                    float u=(j+.5f)*span-len*.5f,v=G(side*u);
                    float f=v-.195f, top=roof-.84f*Floor((j+(side<0?0:1))/3f)*side;
                    Arc(u,f,spring+.195f,top-f,span,span*.378f,.73f,color,stucco,true);
                    B(u,top-.084f,-2.424f,span,.168f,5.16f,Tone(color,.87f),cut);
                    B(u,top+.058f,-2.4f,span,.14f,5.27f,color,cut);
                    B(u,top-.25f,-2.4f,span,.094f,4.97f,Tone(color,.925f),cut);
                    B(u,top*.5f-1,-4.31f,span,top+1.991f,.33f,0x141b1f,black);
                    B(u,v+1.13f,-4.118f,1.27f,2.84f,.12f,0x0b1115,black);
                    B(u,v+.251f,-4.024f,span,.878f,.166f,0x292423,reveal);
                    B(u,top-.24f,-2.47f,span+.002f,.47f,3.56f,0x382923,reveal);
                    B(u,top*.5f-1,-4.54f,span+.012f,top+1.9f,.177f,0x101b1a,black);
                    B(u,top-.214f,-2.697f,span+.009f,.386f,3.927f,0x261917,black);
                    if(j!=0&&((j+(side>0?1:0))%3==0)){
                        B(u-span*.5f,top+.42f*side,-2.39f,.169f,.899f,4.76f,Tone(color,.79f),stucco);
                        B(u-span*.5f,top*.5f-.52f,-2.463f,.17f,top+.98f,4.86f,Tone(color,.88f),stucco);
                    }
                    if(j==0||j==bays-1){
                        float end=u+(j==0?-1:1)*(span*.5f-.096f);
                        B(end,top*.5f-1,-2.21f,.197f,top+2,4.38f,color,stucco);
                    }
                    // Narrow shaft of light under an otherwise unbroken vault.
                    if(j%3==1)B(u+.214f,v+1.27f,-4.016f,.056f,2.69f,.028f,0xae612b,ink);
                }
                Finish();
            }
            static void House(){
                const float z=4.57f;
                Lot("MF   14 Via delle Ore",1,z,3.348f);
                B(-4.26f,3.725f,-3.004f,12.76f,9.65f,6,0xcf6636,stucco);
                B(-4.26f,8.61f,-2.95f,12.97f,.261f,6.38f,0xec9254,stucco);
                B(-4.26f,8.375f,-2.95f,12.887f,.095f,6.21f,0x99391e,stucco);
                Box(new V(-4.26f,.371f,.027f),new V(6.37f,-.45864f,0),Y*.245f,Z*.045f,0x963e20,stucco);
                for(int i=0;i<4;i++){
                    float u=.455f-i*3.19f;
                    B(u,5.97f,.025f,1.053f,2.178f,.135f,0x2a2120,black);
                    B(u,5.91f,.092f,.874f,2.034f,.082f,0x0e1719,black);
                    B(u,4.844f,.057f,1.262f,.104f,.281f,0xd99354,cut);
                    if(i!=1)continue;
                    B(u-1.073f,5.96f,.083f,.973f,2.152f,.104f,0x254b38,woodwork);
                    for(int j=0;j<18;j++)B(u-1.073f,5.04f+.106f*j,.145f,.813f,.054f,.066f,0x102c26,woodwork);
                }
                B(0,.043f,.31f,2.29f,.189f,.86f,0xe6bb77,cut);
                B(0,1.691f,.131f,1.877f,3.133f,.182f,0x2b1916,black);
                B(0,1.727f,.229f,1.635f,3.127f,.077f,green,woodwork);
                for(int s=-1;s<=1;s+=2){
                    float a=s*.409f;
                    B(s*.97f,1.734f,.14f,.225f,3.26f,.37f,bone,cut);
                    B(s*.971f,.287f,.189f,.278f,.388f,.385f,0xd7a55d,cut);
                    for(int j=0;j<2;j++){
                        float yc=j==0?.704f:2.074f,h=j==0?.706f:1.657f;
                        B(a,yc,.272f,.592f,h,.033f,0x102723,woodwork);
                        B(a,yc,.297f,.473f,h-.135f,.05f,0x284e3e,woodwork);
                        for(int e=-1;e<=1;e+=2){
                            B(a+e*.307f,yc,.309f,.042f,h+.067f,.052f,0x3f5a3a,woodwork);
                            B(a,yc+e*(h*.5f+.012f),.312f,.635f,.044f,.06f,0x465837,woodwork);
                        }
                    }
                }
                B(0,1.638f,.326f,.062f,3.017f,.076f,0x19332a,woodwork);
                B(0,3.298f,.139f,2.18f,.172f,.409f,bone,cut);
                B(0,3.445f,.164f,2.382f,.125f,.55f,0xe8ae67,cut);
                B(.14f,1.249f,.346f,.133f,.311f,.067f,0x9e602f,polished);
                Tube(new V(.14f,1.296f,.34f),new V(.14f,1.296f,.484f),.032f,honeyGold,polished,12,.06f,true);
                B(-.411f,1.306f,.362f,.474f,.107f,.047f,0xc58b37,polished);
                B(-.411f,1.309f,.39f,.411f,.056f,.018f,nightBlue,black);
                B(-1.58f,1.945f,.078f,.651f,.53f,.147f,0xffe4a3,cut);
                B(-1.58f,1.945f,.157f,.576f,.45f,.028f,0x21332e,ink);
                Number14(-1.58f,1.945f,.185f,.319f,chalk,ink);
                for(int s=-1;s<=1;s+=2)Tube(new V(-1.58f+s*.26f,1.945f,.152f),new V(-1.58f+s*.26f,1.945f,.186f),.012f,honeyGold,polished,8,-1,true);
                Finish();
            }
            static void Hilltop(){
                Begin("MF   Return arch",0,G(-14),-14.23f);
                Arc(0,0,4.6f,10,10,3.65f,2.43f,0xc6572e,stucco,true);
                for(int s=-1;s<=1;s+=2){
                    B(s*11,3,-3.22f,12.1f,10.34f,6.38f,0xde863b,stucco);
                    B(s*11,8.154f,-3.22f,12.35f,.239f,6.52f,bone,cut);
                    B(s*3.48f,2.2f,-6.89f,.44f,6.54f,10,0x1d1d20,black);
                    B(s*10,6.2f,-14,15.56f,15.6f,4.76f,0xe6aa53,stucco);
                }
                B(0,10.04f,-1.25f,10.37f,.28f,2.99f,bone,cut);
                B(0,-.224f,-16,36,.46f,32,earth,sandBed);
                B(0,.34f,-.04f,7.32f,.663f,.551f,0x8e4525,stucco);
                B(-1.22f,2.812f,-25,2.03f,5.977f,3.647f,0xe8bd72,stucco);
                Tube(new V(-1.22f,5.8f,-25),new V(-1.22f,13.5f,-25),.53f,burnt,stucco,24,.35f,true);
                Finish();
            }
            static void TerraceEdge(){
                Begin("MF   Travertine parapet");
                B(0,grade+.261f,52.086f,77,.628f,.513f,0xbf7038,stucco);
                B(0,grade+.634f,52.07f,77,.122f,.586f,0xf3bd6a,cut);
                for(int s=-1;s<=1;s+=2){
                    StreetSide(s,3.308f,43.55f,52.14f,.676f,.365f,0xbc602a,stucco);
                    V a=P(s*3.308f,43.55f,.681f),b=P(s*3.308f,52.14f,.681f);
                    Box((a+b)*.5f,X*.229f,Y*.063f,(b-a)*.5f,bone,cut);
                    B(3.314f*s,grade+.38f,51.998f,.614f,.849f,.682f,0xe8ac5a,stucco);
                    B(3.314f*s,grade+.882f,51.998f,.753f,.156f,.775f,bone,cut);
                }
                Finish();
            }
        }
    }
}
