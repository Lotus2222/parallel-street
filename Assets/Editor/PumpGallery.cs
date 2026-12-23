using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Strainer(V o,float r){
            Tube(o-V.forward*.268f,o,r,pitchBlack,blackout,46,-1,true);
            Loop(o,V.right*r,V.up*r,r*.084f,0x63584c,48);
            Loop(o+V.forward*r*.047f,V.right*r*.949f,V.up*r*.949f,r*.025f,ochre,48);
            for(int k=0;k<32;k++){
                float t=k*PI/16;
                Rivet(o+At(r*Cos(t),r*Sin(t),r*.091f),V.forward,r*.023f);
            }
            for(int i=-8;i<=8;i++){
                float f=i*.105f,d=Sqrt(.89f-f*f);
                V p=o+At(f*r,0,r*.152f);
                Tube(p-V.up*r*d,p+V.up*r*d,.012f*r,0x413d34,ferrous,6);
            }
            for(int i=-3;i<=3;i++){
                float f=i*.237f,d=Sqrt(.9f-f*f);
                V p=o+At(0,f*r,r*.156f);
                Tube(p-V.right*r*d,p+V.right*r*d,.014f*r,0x696156,ferrous,6);
            }
        }
        static void Turbine(float r){
            V o=V.forward*r*.037f;
            for(int i=0;i<9;i++){
                V Pnt(float t,float u,float h){
                    float a=tau*i/9+.49f*t+u;
                    return o+r*At(t*Cos(a),t*Sin(a),h);
                }
                for(int j=0;j<6;j++){
                    float t=.164f+.136f*j;
                    Quad(Pnt(t,0,0),Pnt(t+.136f,0,0),Pnt(t+.136f,.361f,.069f),Pnt(t,.361f,.069f),0x898573,ferrous);
                }
            }
            Tube(o-V.forward*.1f,o+V.forward*r*.124f,.231f*r,0x6c604c,coat,24,r*.158f,true);
        }
        static void ValveGallery(){
            for(int i=0;i<6;i++){
                float z=-9.5f+i*9.138f;
                Box(P(0,z,7.008f),V.right*4.2f,V.up*.45f,At(0,G(5.01f),5.01f),0x45423c,cement);
            }
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<3;i++){
                    float x=s*(2.028f+.769f*i),h=5.886f+.067f*i;
                    Riser(P(x,-14.63f,h),P(x,40.398f,h),.177f+.064f*i,i==2?0x705948:i==1?steelBlue:oldRed,4.231f,i==2);
                }
                for(int j=0;j<6;j++){
                    float z=-14.15f+j*10.832f;
                    V a=P(1.563f*s,z,5.421f);
                    Edge(a,P(4.221f*s,z,5.421f),.162f,steelBlue);
                    Edge(a,a+V.up*1.404f,.103f,steelBlue);
                    Tube(a,a+V.forward*.162f,.139f,bunker,ferrous,8,-1,true);
                    if(j==5)continue;
                    for(int f=0;f<5;f++){
                        float x=s*(1.557f+f*.08f);
                        Wire(P(x,z,5.255f),P(x,z+10.832f,5.255f),.229f+R(.074f,.489f),.028f+.008f*(f%3),0x24211f,21);
                        Edge(P(x,z,5.255f),P(x,z,5.436f),.057f,wireBlack);
                    }
                }
            }
            for(int j=-1;j<=3;j++){
                float z=4+11*j;
                V p=P(0,z,4.47f);
                B(0,p.y+1.788f,z,8.665f,.251f,.222f,steelBlue,ferrous);
                Tube(p,p+V.up*1.82f,.038f,wireBlack,rope,9);
                Tube(p+V.up*.48f,p+V.up*.14f,.155f,0x525046,coat,22,.547f,true);
                Loop(p+V.up*.136f,V.right*.537f,V.forward*.537f,.045f,steelBlue,20);
                GuardLamp(p,.528f,hotLamp);
                Wire(p+V.up*.461f,p+At(-1.61f,1.803f,0),.547f,.019f,wireBlack);
                float cross=z-2.608f;
                for(int n=0;n<2;n++){
                    float y=G(cross)+4.637f+.518f*n;
                    Riser(At(-4.265f,y,cross),At(4.265f,y,cross),.164f+n*.081f,n==0?steelBlue:0x94634c,3.385f,n>0);
                }
                for(int n=0;n<3;n++)Wire(P(-3.965f,cross+.292f*n,4.581f),P(3.938f,cross+.239f*n,4.414f),.468f+n*.21f,.021f,wireBlack);
                if(j!=3){
                    float next=z+3;
                    B(0,G(next)+4.749f,next,8.516f,.212f,1.145f,0x504e45,corroded);
                    for(int s=-1;s<=1;s+=2){
                        V a=P(s*4.15f,next,3.371f);
                        Edge(a,P(2.89f*s,next,4.676f),.219f,0x736451);
                    }
                    for(int n=-12;n<=12;n++)Thin(n*.296f,G(next)+5.247f,next-.547f,.029f,.82f,.037f,steelBlue);
                    Thin(0,G(next)+5.626f,next-.547f,8.04f,.064f,.072f,steelBlue);
                }
            }
            for(int j=-1;j<=1;j++){
                V p=P(-1.652f,9+22*j,5.65f);
                B(p.x,p.y+.1f,p.z,.648f,.22f,2.682f,0x45433e,ferrous);
                for(int s=-1;s<=1;s+=2){
                    Tube(p+At(.139f*s,-.056f,-1.26f),p+At(.139f*s,-.056f,1.26f),.067f,iceLamp,filament,10);
                    Edge(p+At(0,.12f,1.16f*s),p+At(0,1.893f,1.16f*s),.073f,steelBlue);
                }
            }
            // Gate at the break in the vault.
            float end=39.888f;
            B(0,G(end)+7.282f,end,21,.993f,2.372f,0x57554e,cement);
            for(int s=-1;s<=1;s+=2){
                V a=P(3.82f*s,end,-.76f);
                B(a.x,a.y+3.661f,end,.823f,7.531f,1.879f,0x736d62,cement);
                Edge(a+V.up*4.114f,P(1.486f*s,end,5.748f),.551f,0x514e40,ferrous,1.28f);
                B(a.x,a.y+2.065f,end-1.018f,.964f,2.166f,.222f,0x976b2a,coat);
                for(int j=0;j<6;j++){
                    float h=G(end)+.431f+j*.323f;
                    Span(At(a.x-.452f,h,end-1.141f),At(a.x+.452f,h+.224f,end-1.141f),.149f,.047f,0x35322b);
                }
                Riser(P(4.446f*s,end+.7f,-24),P(4.446f*s,end+.7f,47),.38f,0x624737,4.46f);
            }
            B(0,G(end)+5.691f,end,7.33f,.483f,1.463f,0x4d504b,ferrous);
            B(0,G(end)+6.131f,end-1.09f,7.596f,1.577f,.241f,0x3d4643,coat);
            Mark(6,P(0,end,6.043f)-V.forward*1.219f,V.right*2.791f,V.up*1.224f);
            for(int s=-1;s<=1;s+=2)GuardLamp(P(2.555f*s,end,6.133f)-V.forward*1.36f,.545f,hotLamp);
        }
        static void BraceRail(V a,V b,float h,float spacing,int paintwork,bool mesh=false){
            int count=CeilToInt((b-a).magnitude/spacing);
            for(int j=0;j<=count;j++){
                V u=V.Lerp(a,b,j/(float)count);
                Tube(u-V.up*.088f,u+V.up*h,mesh?.038f:.054f,paintwork,coat,10);
                Disc(u+V.up*.07f,.091f,.146f,0x483f35,ferrous,8);
                if(mesh&&j<count){
                    V v=V.Lerp(a,b,(j+1f)/count);
                    for(int i=0;i<=8;i++){
                        float f=i/8f;
                        V m=V.Lerp(u,v,f);
                        for(int s=-1;s<=1;s+=2){
                            float z=Clamp01(f+s*3f/8);
                            float t=Abs(z-f)/.375f;
                            if(t>.02f)Tube(m+V.up*.164f,V.Lerp(u,v,z)+V.up*(.164f+h*.534f*t),.008f,wireBlack,rope,4);
                            if(t>0&&t<1)Tube(m+V.up*(.164f+h*.534f),V.Lerp(u,v,z)+V.up*(.164f+h*.534f*(1-t)),.008f,wireBlack,rope,4);
                        }
                    }
                }
            }
            for(int j=0;j<3;j++){
                float f=j==2?h:j==1?.695f*h:.162f;
                float r=mesh?(j==2?.034f:.022f):(j==2?.066f:.033f);
                Tube(a+V.up*f,b+V.up*f,r,j==2?paintwork:0x524c40,ferrous,10,-1,true);
            }
        }
        static void CatwalkSeven(){
            // Squared-off landing over an open void. The old slope is the walkable deck.
            B(0,grade-.235f,51.81f,18.21f,.461f,.483f,0x525248,ferrous);
            B(0,grade-.646f,50.72f,17.984f,.592f,2.528f,0x574f41,corroded);
            BraceRail(At(-3.104f,grade,52),At(3.104f,grade,52),1.019f,1.586f,0x93643a,true);
            // Rubber sleeves on the rail where workers lean over the shaft.
            for(int j=0;j<4;j++){
                V grip=At((j-1.5f)*1.552f,grade+1.019f,52);
                Tube(grip-V.right*.477f,grip+V.right*.477f,.041f,0x44382c,rope,14,-1,true);
                for(int sign=-1;sign<=1;sign+=2)
                    Tube(grip+V.right*(sign*.471f),grip+V.right*(sign*.493f),.042f,0x725337,ferrous,14,-1,true);
            }
            for(int s=-1;s<=1;s+=2){
                V a=P(3.109f*s,40),b=P(3.109f*s,51.99f);
                BraceRail(a,b,1.057f,1.957f,0x6c6555);
                StreetSide(s,3.096f,40,52,.217f,.233f,0x55483c,corroded);
                StreetSide(s,6.032f,39.1f,52,.115f,5.825f,0x4b5048,ferrous);
                V lamp=P(3.104f*s,50.65f,1.928f);
                Tube(lamp-V.up*2,lamp+V.up*.117f,.089f,steelBlue,ferrous,12);
                GuardLamp(lamp,.639f,hotLamp);
                for(int i=0;i<3;i++){
                    float x=s*(5.313f+i*1.428f),r=.503f+i*.093f,z=45.812f+i*2.175f;
                    V turn=P(x,z,1.397f+.579f*i);
                    Riser(At(x,turn.y,39.76f),turn-V.forward*.952f,r,0x845740,2.91f,true);
                    Elbow(turn,V.forward,V.down,.952f,r,0x845740);
                    Riser(turn-V.up*.952f,At(x,-93,z),r,0x845740,5.359f);
                }
                for(int i=0;i<4;i++){
                    V p=P(s*3.461f,41.846f+i*2.532f);
                    Tube(p,p+V.up*1.079f,.118f,steelBlue,ferrous,10);
                    Wire(p+V.up*.61f,p+At(1.151f*s,1.241f,.19f),.183f,.038f,wireBlack);
                    B(p.x+1.257f*s,p.y+.716f,p.z+.188f,.444f,1.449f,.43f,0x84715c,ferrous);
                }
            }
        }
    }
}
