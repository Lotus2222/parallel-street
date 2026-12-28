using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void SolarRoof(V p,float width,float reach,int n){
            V side=V.right*(width/n),slope=At(0,-.29f,1)*reach;
            for(int j=0;j<n;j++){
                V centre=p+side*(j-(n-1)*.5f);
                V normal=At(0,1,.29f).normalized;
                Box(centre,side*.488f,normal*.036f,slope*.5f,0x215069,pvGlass);
                for(int h=-1;h<=1;h+=2){
                    V m=centre+slope*(.5f*h);
                    Edge(m-side*.5f,m+side*.5f,.087f,0x598688,rail);
                }
                V post=centre-side*.5f;
                Edge(post-slope*.5f,post+slope*.5f,.083f,paper,rail);
                if(j==n-1)Edge(post+side-slope*.5f,post+side+slope*.5f,.083f,paper,rail);
            }
        }
        static void CoOp(int a){
            int n=a%2==0?2:3;
            HouseBase(6,3.15f*n,0xf4e7c3,wall);
            Entry(6,a,0,0xb17543);
            for(int s=-1;s<=1;s+=2){
                Pane(3.14f*s,1.547f,.089f,3.81f,2.254f,4,1,0x9b6337,pond);
                for(int j=0;j<10;j++){
                    float x=s*(1.49f+.361f*j);
                    if(ExchangeBay(a,s)||(a%3!=0&&j>=3&&j<=6))continue;
                    Box(At(x,1.567f,.293f),At(.074f,0,.129f*s),V.up*1.169f,At(-.022f*s,0,.014f),0xbf8849,oak);
                }
                if(s<0){
                    Disc(At(-5.14f,.81f,.711f),.512f,1.72f,0x669486,rail);
                    for(int j=0;j<6;j++)Disc(At(-5.14f,.14f+.278f*j,.711f),.531f,.045f,bottle,rail);
                }
            }
            for(int f=1;f<=n;f++){
                float y=f*3.15f;
                Tray(0,y,.264f,11.64f,.254f,2.797f,1.18f,paper,wall);
                if(f<n)Pane(0,y+1.521f,.132f,10.171f,2.497f,9,1,0x956039,pond);
                for(int j=-2;j<=2;j++){
                    float x=j*1.963f;
                    B(x,y+.339f,1.223f,1.881f,.507f,.524f,0xb47a43,oak);
                    Bush(At(x,y+.642f,1.268f),At(.791f,.347f,.371f),Pick(0x6b922d,0x437633,0x799741),75,1.52f);
                    if((a+j+f)%3!=0){
                        var state=Random.state;
                        float length=.55f+1.43f*Repeat(.417f*a+.181f*j+.628f*f,1);
                        Fall(At(x,y+.707f,1.567f),(j+a)%2==0?0x558527:0x427345,length,8+(j+2)%3);
                        Random.state=state;
                    }
                    if(j%2==0){
                        int fruit=(a+f+j+2)%4;
                        for(int k=0;k<7;k++)Pod(At(x+R(-.77f,.77f),y+R(.58f,.951f),1.592f),.068f,.083f,.065f,
                            fruit==0?0xffce54:fruit==1?0xb23622:fruit==2?0x567d36:0xe87d22,leaf,6);
                    }
                }
            }
            for(int j=-1;j<=1;j++){
                float x=j*4.79f;
                Tube(At(x,3,.89f),At(x,3.15f*n+1.791f,.89f),.103f,0xa67443,oak);
                if(j!=0)Tube(At(x,-.37f,.89f),At(x,3,.89f),.149f,0xa67443,oak);
            }
            SolarRoof(At(0,3.15f*n+2.02f,.265f),11.45f,3.96f,9);
            SolarRoof(At(0,2.811f,.867f),4.14f,1.706f,4);
        }
        static void Fungus(V p,float h,int c){
            V q=p+At(.081f,.692f,0)*h;
            float phase=Repeat(p.x*37.143f+p.z*28.77f,tau);
            float spread=.478f+.081f*Sin(phase);
            Tube(p,q,.133f*h,0xd7bd92,fabric,10,.071f*h);
            Tube(q-V.up*.19f*h,q-V.up*.121f*h,.153f*h,0xc6aa72,fabric,10,.077f*h,true);
            Pod(q,.463f*h,.083f*h,.46f*h,0xe6c48c,fabric,13);
            V Cap(float a,float t){
                float ripple=1+.037f*Sin(a*5+phase)*t+.059f*Cos(a*3+phase)*t;
                return q+h*(Polar(a)*(spread*Sin(t)*ripple)+V.up*(.046f+.304f*Cos(t)+.032f*Sin(3*a+phase)*Sin(t)));
            }
            const int seg=17;
            int start=pts.Count;
            for(int r=0;r<=6;r++){
                float t=r*1.667f/6;
                for(int j=0;j<seg;j++){
                    float a=j*tau/seg;
                    V v=Cap(a,t);
                    V normal=(Polar(a)*Sin(t)+V.up*(1.27f*Cos(t))).normalized;
                    Pt(v,normal,Tone(c,.806f+.23f*Cos(t)+.084f*Sin(phase+a*4)),fabric);
                    int b=start+r*seg+j,d=start+r*seg+(j+1)%seg;
                    if(r>0)Joint(b-seg,d-seg,d,b);
                }
            }
            for(int j=0;j<8;j++){
                float a=phase+j*2.394f;
                float t=.219f+.12f*j;
                V v=Cap(a,t);
                float radius=h*(.023f+.018f*(.5f+.5f*Sin(phase+j*2)));
                Pod(v,radius,radius*.56f,radius,0xffe6ba,fabric,6);
            }
        }
        static void Burrow(int a){
            float h=a%3==0?5.94f:3.18f;
            HouseBase(7,h,Pick(0x876448,0x754928,0x9b7853),oak);
            int wood=0x4c321f;
            for(int s=-1;s<=1;s+=2){
                V peak=At(0,h+3.08f,-3),beam=At(2.868f*s,-1.563f,0);
                Box(peak+beam,beam,At(.107f*s,.209f,0),V.forward*4.31f,0x4d5d28,lawn);
                V eave=peak+2*beam;
                for(int side=-1;side<=1;side+=2){
                    float f=side>0?.026f:-7.01f;
                    Face(peak+V.forward*(3+f),eave+V.forward*(3+f),At(0,h,f),0x88603b,oak);
                }
                for(int j=0;j<=8;j++){
                    V batten=peak+beam*(j*.25f)+V.forward*4.13f;
                    B(batten.x,batten.y-.227f,-2.92f,.147f,.21f,8.186f,wood,oak);
                }
                Edge(peak+V.forward*3.11f,eave+V.forward*3.11f,.157f,wood,oak);
                B(s*5.73f,h-.098f,-3,.226f,.299f,8.67f,wood,oak);
                Edge(peak+V.forward*4.286f,eave+V.forward*4.286f,.256f,wood,oak);
                B(s*5.331f,h*.5f,.123f,.292f,h+.69f,.37f,wood,oak);
                for(int k=0;k<12;k++){
                    V p=peak+beam*R(.18f,1.94f)+At(0,.231f,R(2.18f,4.22f));
                    Bush(p,At(.521f,.244f,.51f),0x637a2b,41,1.29f);
                    if(k%3==0)Fall(p+V.forward*(1.337f-p.z),0x798d31,R(.79f,2.32f),7);
                }
                float x=s*3.486f;
                CirclePane(x,1.66f,.15f,1.129f,wood,oak);
                CirclePane(x,1.66f,.217f,.933f,a%3==1?honey:0xc38339,glow);
                Loop(At(x,1.66f,.299f),V.right*.978f,V.up*.978f,.069f,antique);
                B(x,1.66f,.28f,.072f,1.91f,.107f,wood,oak);
                B(x,1.66f,.28f,1.91f,.072f,.107f,wood,oak);
                B(x,.632f,.414f,2.54f,.171f,.81f,wood,oak);
                for(int j=0;j<5;j++){
                    if((j+a+s+5)%3==0)continue;
                    float u=x-1+j*.521f;
                    if(j%2==0)Fungus(At(u,.72f,.654f),R(.24f,.413f),terracotta);
                    else{
                        Disc(At(u,.914f,.61f),.136f,.37f,Pick(0x518577,0xa36732,0x659233),pane,12);
                        Disc(At(u,1.118f,.61f),.113f,.067f,antique,brass,12);
                    }
                }
                if(h>4)Pane(x,4.59f,.174f,1.61f,1.506f,2,2,wood,honey,glow);
            }
            CirclePane(0,h+1.184f,.102f,.739f,0xffb352,glow);
            Loop(At(0,h+1.184f,.171f),V.right*.766f,V.up*.766f,.116f,wood);
            Entry(7,a,0,0x446044);
            ArcBand(At(0,1.79f,.292f),1.017f,1.26f,.231f,.37f,wood,oak);
            B(4.31f,h+.68f,-1.05f,.89f,4.73f,.964f,0x865236,brickwork);
            for(int j=0;j<10;j++){
                float x=(j%2==0?1:-1)*(1.799f+j/2*.799f+R(-.046f,.046f));
                float y=-x*(a>=5?-.072f:.072f);
                Pod(At(x,y,.699f),.64f,.291f,.551f,0x576922,lawn,8);
                Fungus(At(x,y+.163f,.875f),R(.223f,.635f),Pick(0xd7872c,0xc34d24,0x89451d));
            }
        }
    }
}
