using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Colonnades cut into the reinforced reservoir walls. Leave deep
            // black throats behind the projecting keystones and inspection rails.
            static void Spillway(V p,float w,float h,int c){
                float r=w*.5f;V hub=p+Y*(h-r);
                Slab((p+hub)*.5f,w,h-r,.164f,0x201d1c,darkIron);
                for(int i=0;i<9;i++){
                    V a=Arc79(PI*i/9),b=Arc79(PI*(i+1)/9);
                    Face(hub+Z*.086f,hub+a*r+Z*.086f,hub+b*r+Z*.086f,0x231f1e,darkIron);
                    V f=hub+a*r+Z*.613f,g=hub+b*r+Z*.613f;
                    Quad(f,g,g-Z*.671f,f-Z*.671f,0x56402d,cast);
                    float lip=(i==4?.38f:.266f)*r;
                    Quad(f,g,g+b*lip,f+a*lip,i==4?tan:c,cast);
                    Quad(f+a*lip,g+b*lip,g+b*lip-Z*.709f,f+a*lip-Z*.709f,c,cast);
                }
                for(int s=-1;s<=1;s+=2){
                    Slab((p+hub)*.5f+X*s*r*1.129f+Z*.259f,r*.259f,h-r,.696f,c,cast);
                    Slab(hub+X*s*r*1.129f+Z*.37f,r*.481f,.34f,1.098f,0x725043,steel);
                }
                for(int i=-1;i<=1;i++)Beam(p+X*i*w*.233f+Z*.127f,hub+X*i*w*.233f+Z*.127f+Y*r*.731f,.103f,0x514033);
                Slab(p+Y*.468f+Z*.627f,w+.326f,.134f,.146f,0x9b5f31);
            }
            static void FurnaceStandard(V p,float width,float length,int seed){
                // The forked cloth is suspended from a spar on the refinery wall.
                Beam(p-X*.663f*width,p+X*.663f*width,.269f,iron);
                for(int s=-1;s<=1;s+=2)Beam(p+X*width*.532f*s,p+X*width*.532f*s-Z*2.708f+Y*1.611f,.209f,rust);
                V F(float u,float v){
                    float t=u-.5f;
                    float tail=length*(1-.271f*Abs(t))+.439f*Sin(37*u+seed)-.896f*Cos(18*u);
                    return p+X*(t*width+.293f*Sin(9*v)*v)-Y*(tail*v+.157f*Sin(u*PI))+
                           Z*(.377f*Sin(19*u+v*7+seed)+.593f*Sin(v*6)*v+.156f*Cos(51*u+1.5f*v))*(.12f+v);
                }
                const int n=18;
                for(int i=0;i<n;i++)for(int j=0;j<21;j++){
                    if(j>=18&&((i+seed)%7==0||i==4&&j>19))continue;
                    float u=i/(float)n,v=j/21f;
                    bool edge=i==1||i==n-2;
                    int stroke=Abs(2*i+1-n);
                    bool mark=(j==6+stroke/2||j==9+stroke/2)&&stroke<12;
                    int c=edge?0xd08033:mark?0xdabe81:0x9b2815;
                    int first=pts.Count;
                    Quad(F(u,v),F(u+1f/n,v),F(u+1f/n,v+1f/21),F(u,v+1f/21),c,cloth);
                    for(int k=0;k<4;k++)ids[first+k]=new Vector2(cloth,(v+(k<2?0:1f/21))*6.26f);
                }
            }
            static void HighKeep(){
                Begin("Fort - foundry palace");
                // Wide lower vaults, a central bell of riveted plate and a
                // stepped upper exchange. All setbacks face the dry dock.
                Slab(new V(0,6.58f,-66),98,22,27,0x916a4b,cliffs);
                Slab(new V(0,21.535f,-64),53,40.867f,20.798f,0x79513b,cast);
                Slab(new V(0,23.45f,-53.612f),22.51f,37.181f,7.36f,0x513931,tin);
                Slab(new V(0,42.86f,-61.8f),21.866f,9.298f,12.732f,0x76513d,cast);
                Slab(new V(0,47.94f,-62.179f),12.363f,7.512f,10.672f,0x63493a,cast);
                for(int j=-4;j<=4;j++){
                    float x=j*2.236f;
                    V p=new V(x,41.314f,-55.421f);
                    Slab(p+Y*2.293f,1.683f,4.71f,.242f,0x221e1c);
                    Beam(p-X*1.101f,p-X*1.101f+Y*6.941f,.497f,0x966843,cast);
                }
                for(int j=-3;j<=3;j++){
                    float h=10.132f-1.425f*Abs(j);
                    V p=new V(1.576f*j,50.691f,-61.179f);
                    Tube(p,p+Y*h,.68f,j%2==0?iron:rust,steel,14,.523f,true);
                    Tube(p+Y*(h-.946f),p+Y*h,.65f,0xb48d5e,tin,14,-1,true);
                    Slab(p+Y*(h*.34f),1.346f,.67f,1.473f,iron);
                }
                for(int j=0;j<2;j++){
                    V p=new V(0,47.291f+4.597f*j,-54.831f-j*.863f);
                    Slab(p,23.74f-j*9.184f,.634f,3.521f,0x422f26);
                    Slab(p+Y*.32f+Z*1.37f,24.312f-j*9.108f,.169f,.911f,ochre);
                }
                for(int j=-7;j<=7;j++){
                    V p=new V(j*5.71f,9.215f,-52.341f);
                    Spillway(p,3.713f,7.034f,0xaf8558);
                    if(j%2==0)Slab(p-X*2.816f+Y*2.831f,1.162f,10.397f,2.325f,0x695247,cast);
                }
                Slab(new V(0,17.656f,-51.518f),88.412f,.856f,4.417f,0x5c3525);
                Fence(new V(-41,18.097f,-49.449f),new V(41,18.097f,-49.449f),1.281f,tan,43);
                for(int s=-1;s<=1;s+=2){
                    V buttress=new V(11.475f*s,7.827f,-49.21f);
                    Beam(buttress,buttress+Y*31.331f-Z*2.547f,2.817f,0x785041,cast);
                    Beam(buttress-X*s*2.993f,buttress+Y*24.32f-Z*1.171f,1.497f,iron);
                    V end=new V(s*13.627f,25.9f,-47.87f);
                    Pipe(end,end+Y*17.284f,.661f,0xa0542d);
                    Bend(end+Y*17.284f+X*s*2.392f,-X*s*2.392f,Y*2.392f,.664f,rust);
                    Pipe(end+Y*19.676f+X*s*2.388f,end+Y*19.676f+X*s*7.126f,.659f,iron);
                    // Counterweights and sloping braces take the weight of the mask.
                    Beam(end-Y*1.858f,end-X*6.931f*s+Y*6.413f,.987f,iron);
                    Beam(end+Y*16.151f,end-X*5.589f*s+Y*13.043f+Z*1.144f,1.211f,iron);
                    for(int i=0;i<3;i++){
                        V q=new V((7.974f+i*1.517f)*s,40.658f,-54.77f);
                        Pipe(q,q+Y*(6.693f+2.826f*i),.467f,i==1?rust:iron);
                    }
                    FurnaceStandard(new V(15.79f*s,39.556f,-46.094f),3.986f,19.651f,s+2);
                }
                Finish();
            }
            // Battered octagonal boiler towers with narrow open galleries.
            static void Bastions(){
                Begin("Fort - boiler court");
                for(int s=-1;s<=1;s+=2){
                    V basePoint=new V(22.717f*s,-4.6f,-54.519f);
                    V crown=basePoint+Y*(s==1?49.655f:47.713f);
                    Tube(basePoint,crown,9.469f,0x906846,cast,12,6.34f,true);
                    for(int i=0;i<12;i++){
                        V n=Rad(i*PI/6);
                        Beam(basePoint+n*9.52f,crown+n*6.341f,.791f,0x604032,steel);
                        V a=crown+n*6.379f;
                        Beam(a-Y*.325f,a+Y*4.772f,.456f,0x896147,cast);
                        if(i%3==0)Beam(a-Y*5.4f,a+n*1.627f,.467f,rust);
                    }
                    Tube(crown,crown+Y*4.729f,5.793f,0x241e1b,darkIron,12,-1,true);
                    for(int j=0;j<4;j++){
                        float r=j<2?7.645f:6.83f;
                        V p=crown+Y*(j==0?-11.123f:j==1?-.47f:j==2?4.329f:5.451f);
                        Tube(p-Y*.348f,p+Y*.361f,r,j==3?0xaa8959:iron,steel,12,r+.293f,true);
                        if(j==0||j==2)Ring(p+Y*.401f,X*r,Z*r,.128f,ochre,steel,12);
                    }
                    Tube(crown+Y*4.481f,crown+Y*6.349f,6.47f,0xa24a2d,tin,12,5.269f,true);
                    for(int j=0;j<4;j++){
                        V p=crown+Rad(j*PI*.5f)*3.946f+Y*6.128f;
                        Chimney(p,4.71f+.877f*j+(j%2==1?s*1.428f:0),.437f);
                    }
                    Tube(crown+Y*5.361f,crown+Y*9.746f,2.074f,0x675242,steel,10,1.724f,true);
                    V top=crown+Y*9.697f;
                    Tube(top,top+Y*7.989f,.197f,iron,steel,9,.071f);
                    Beam(top-X*2.348f+Y*3.047f,top+X*2.348f+Y*3.047f,.169f,iron);
                    for(int i=0;i<3;i++){
                        Wire(top+Y*(6.896f-i*.583f),new V(s*4.337f,51.498f,-56.49f),2.54f+i*1.247f,.053f);
                        Wire(top+Y*(4.1f+i*.82f),new V(s*39.667f,33.841f,-46.5f),3.66f+.84f*i,.083f);
                    }
                    V p0=new V(s*36.946f,10.54f,-50.47f);
                    Slab(p0,15.67f,31.27f,16.06f,0x856454,cast);
                    for(int j=0;j<3;j++)Spillway(p0+X*(j-1)*4.814f+Z*8.097f+Y*6.735f,3.106f,7.058f,0xa78158);
                    Deck(p0+Y*15.834f+Z*7.993f,16.79f,3.337f,rust);
                    Fence(p0-X*8.172f+Y*15.951f+Z*9.571f,p0+X*8.184f+Y*15.951f+Z*9.571f,1.56f,tan,12);
                    Tank(p0+Y*15.803f+X*s*2,4.146f,8.618f,s<0?0x8e4f37:0x415657);
                    V end=new V(s*34.12f,15.09f,-40.28f);
                    Pipe(end,end+Y*11.994f,.622f,iron);
                    Bend(end+Y*11.994f-X*1.944f*s,X*1.944f*s,Y*1.944f,.618f,rust);
                    Pipe(end+Y*13.938f-X*1.943f*s,crown+Z*6.283f-Y*14.764f,.614f,rust);
                    for(int i=0;i<3;i++){
                        V q=new V(s*(31.156f+i*4.823f),s<0?31:26.2f,-68.134f);
                        Slab(q-Y*17.49f,5.374f,42.79f,17.483f,i==0?0x754e38:0x896043,cliffs);
                        Chimney(q+Y*3.166f,9.399f+5*Sin(s+i*4.71f),1.059f);
                    }
                }
                Finish();
            }
            // The alarm gallery rises above the drive wheel. Counterweighted
            // service cages and a walking beam connect both side drums.
            static void SignalHall(){
                Begin("Fort - upper galleries");
                Slab(new V(0,48.204f,-71.284f),33.261f,29.568f,12.366f,0x683a29,cast);
                Slab(new V(0,53.714f,-66.416f),24.482f,25.416f,9.579f,0x704832,tin);
                for(int i=-3;i<=3;i++){
                    V p=new V(i*3.11f,55.572f,-61.356f);
                    Spillway(p,2.146f,8.863f,0xb08959);
                    Beam(p+X*1.541f-Y*1.57f,p+X*1.541f+Y*10.281f,.327f,iron);
                    Slab(p+Y*1.934f+Z*.172f,1.656f,.202f,.156f,i%3==0?0xb87437:0x684329,enamel);
                }
                for(int j=0;j<2;j++){
                    float y=54.662f+j*11.014f;
                    Slab(new V(0,y,-63.949f),26.028f,.982f,10.978f,iron);
                    Slab(new V(0,y+.399f,-58.463f),26.478f,.257f,.613f,0xb3753f);
                    Fence(new V(-12.79f,y+.51f,-58.53f),new V(12.79f,y+.51f,-58.53f),1.111f,0xb69566,15);
                }
                for(int k=-2;k<=2;k++){
                    V u=new V(k*3.617f,66.118f,-65.984f);
                    float h=9.362f-Abs(k)*2.362f;
                    Slab(u+Y*h*.5f,3.487f,h,6.971f,0x957351,cast);
                    Slab(u+Y*h*.51f+Z*3.492f,2.148f,h*.818f,.252f,0x352825,darkIron);
                    Slab(u+Y*h,3.668f,.578f,7.737f,rust);
                    Pipe(u+Z*3.918f,u+Y*h*.924f+Z*3.918f,.258f,0xb26d3e);
                    MarkerLight(u+Y*(h+.524f)+Z*3.615f,.246f);
                }
                Tube(new V(0,74.878f,-66),new V(0,82.32f,-66),.213f,iron,steel,9,.099f,true);
                for(int s=-1;s<=1;s+=2){
                    Wire(new V(0,81.727f,-66),new V(s*11.517f,66.574f,-62.486f),1.461f,.084f);
                    V post=new V(15.477f*s,41.325f,-61.229f);
                    Pipe(post,post+Y*22.137f,.767f,rust);
                    Bend(post+Y*22.132f+X*2.346f*s,-X*2.346f*s,Y*2.346f,.783f,iron);
                    Pipe(post+Y*24.478f+X*2.346f*s,post+Y*24.478f+X*4.739f*s,.771f,rust);
                    Chimney(post+X*4.368f*s,27.352f+s*3.581f,1.043f);
                    for(int j=0;j<4;j++){
                        V a=post+Y*(4.491f*j+3.92f);
                        Beam(a-X*3.77f*s,a+X*4.94f*s,.488f,iron);
                        Beam(a-X*3.77f*s,a+X*4.94f*s+Y*4.491f,.316f,0x55412e);
                    }
                    for(int j=0;j<3;j++){
                        V a=new V(s*(9.731f+j*.497f),66.216f,-58.897f);
                        V b=new V(s*22.613f,50.1f,-52.263f);
                        Wire(a,b,3.216f+.871f*j,.101f,soot);
                    }
                    // Pressure takeoffs along the outside of each boiler.
                    V tap=new V(s*24.512f,12.372f,-45.168f);
                    for(int j=0;j<3;j++){
                        V p=tap+X*s*1.174f*j;
                        V a=p+Y*(23.146f-j*2.439f);
                        Pipe(p,a,.366f,j==1?ochre:iron);
                        Bend(a-Z*1.366f,Z*1.366f,Y*1.366f,.369f,rust);
                        Pipe(a+Y*1.366f-Z*1.366f,a+Y*1.366f-Z*6.981f,.367f,rust);
                    }
                    for(int j=0;j<2;j++){
                        float y=25.714f+11.416f*j+s*.431f;
                        V a=new V(22.746f*s,y,-54.569f);
                        for(int i=0;i<12;i++){
                            V l=Rad(i*PI/6),r=Rad((i+1)*PI/6);
                            Quad(a+l*7.219f,a+r*7.219f,a+r*9.238f,a+l*9.238f,iron,grate);
                            Beam(a+l*9.192f,a+r*9.192f,.352f,0x5e3524);
                            Fence(a+l*9.14f,a+r*9.14f,1.115f,0xd19543,3);
                            Beam(a+l*9.133f,a+l*6.677f-Y*2.748f,.314f,iron);
                        }
                    }
                    V baseDeck=new V(8.41f*s,21.623f,-46.29f);
                    Slab(baseDeck-Y*1.749f,6.557f,3.457f,9.163f,0x754329,steel);
                    Glass(baseDeck-Y*1.468f+Z*4.68f,5.483f,1.686f,5,0x593925);
                    V cabin=new V(10.723f*s,31.028f,-46.913f);
                    for(int j=0;j<=3;j++){
                        V pin=cabin+Y*(-8.286f+4.381f*j)-Z*.291f;
                        Beam(pin,pin-Z*4.826f,.207f,iron);
                        Slab(pin,1.241f,.278f,.261f,rust);
                    }
                    Ladder(cabin-Y*9.233f,15.549f,1.015f,0xaf7134);
                    for(int j=0;j<3;j++)Ring(cabin-Y*(2.187f*j+1.628f),X*.747f,Z*.74f,.068f,iron,steel,12);
                }
                V level=new V(0,22.143f,-45.423f);
                Deck(level,27.586f,6.483f,iron);
                Fence(level-X*13.64f+Y*.196f+Z*3.114f,level+X*13.64f+Y*.196f+Z*3.114f,1.19f,ochre,20);
                for(int i=-6;i<=6;i++){
                    V a=level+X*i*2.119f;
                    Beam(a+Z*3.137f,a-Z*3.276f-Y*3.387f,.296f,rust);
                    if(i%2==0)MarkerLight(a+Z*3.35f+Y*.685f,.186f);
                }
                Finish();
            }
        }
    }
}
