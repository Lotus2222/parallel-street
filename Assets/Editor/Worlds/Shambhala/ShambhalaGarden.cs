using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Shambhala {
            // Fold leaves along the midrib so they catch the sun in alternating bands.
            static void Leaf(V a,V d,float r,int c,int kind=green){
                V u=V.Cross(d,Y).normalized*r,b=a+d*.46f+Y*r*.38f;
                V e=a+d,top=b+Y*r*.43f;
                Quad(a,b-u,e,top,c,kind);
                Quad(a,top,e,b+u,Tone(c,.85f),kind);
            }
            static void Spray(V a,V b,float w,int c,int k){
                V u=V.Cross(b-a,Polar(R(0,tau))).normalized*w;
                V n=(Y+u).normalized;
                int i=pts.Count;
                PointUV(a-u,n,c,k,0,0);PointUV(a+u,n,c,k,1,0);
                PointUV(b+u,n,c,k,1,1);PointUV(b-u,n,c,k,0,1);
                Joint(i,i+1,i+2,i+3);
            }
            static void Bloom(V p,V axis,float r,int dye,int lobes){
                V right=V.Cross(axis,At(.083f,.34f,.821f)).normalized;
                V up=V.Cross(axis,right);
                float phase=R(0,6.28f);
                for(int i=0;i<lobes;i++){
                    float a=phase+tau*i/lobes;
                    V d=(right*Sin(a)+up*Cos(a))*r,u=V.Cross(d,axis)*.448f;
                    V tip=p+d+axis*(r*R(.12f,.39f));
                    V mid=p+.73f*d;
                    Face(p,mid-u,mid+u,Tone(dye,.896f),petal);
                    Face(mid-u,tip,mid+u,dye,petal);
                }
                V t=p+axis*r*.294f;
                Face(t+right*.24f*r,t+up*.28f*r,t-(right+up)*.261f*r,0xffd543,petal);
            }
            static void Heather(V p,float h,int dye,int count){
                for(int i=0;i<count;i++){
                    V d=Polar(i*2.4f),a=p+d*h*R(.02f,.24f);
                    V tip=a+h*(Y*R(.59f,1.14f)+d*R(.1f,.372f));
                    Tube(a,tip,.009f,0x577024,green,4,.005f);
                    for(int j=0;j<7;j++){
                        V q=Polar(i*3+j*2.4f);
                        Leaf(V.Lerp(a,tip,.45f+j*.066f),q*(.147f*h+.077f)+Y*h*R(-.09f,.14f),
                             .018f+h*.031f,Pick(0x445a1b,0x2a612a,0x526c21,0x77a23c));
                    }
                    float r=.023f+h*.037f;
                    for(int j=0;j<7;j++){
                        V q=(Polar(j*2.398f)+Y*(j*.244f)).normalized;
                        Bloom(tip+q*r*.887f,q,r,Tone(dye,R(.822f,1.165f)),5);
                    }
                }
            }
            static void BoxGarden(V p){
                Block(p,1.254f,.224f,.347f,0x93442d,painted,.018f);
                Block(p+Y*.112f,1.346f,.059f,.401f,oak,bark);
                int hue=Pick(0xf0436c,0xea3d2c,0xffd536,0xf67c60);
                for(int i=-1;i<=1;i++)Heather(p+Y*.124f+X*i*.393f,.267f,hue,4);
            }
            static void Iris(V p,float h,int hue){
                for(int j=0;j<8;j++){
                    V d=Polar(2.4f*j);
                    Leaf(p,(d*R(.172f,.48f)+Y*R(.47f,1.17f))*h,.015f,Pick(0x506429,0x86a534,0x36633b),grass);
                }
                V t=p+Y*h;
                Tube(p,t,.006f,0x689137,green,4);
                for(int i=0;i<3;i++){
                    V d=Polar(i*tau/3),v=V.Cross(d,Y);
                    V f=t+d*.058f+Y*.018f;
                    Leaf(t,Y*.094f+d*.036f,.029f,hue,petal);
                    Quad(t,f-v*.034f,f+d*.043f-Y*.058f,f+v*.034f,Tone(hue,1.148f),petal);
                    Face(t+Y*.016f,f+v*.009f+Y*.004f,f-v*.009f+Y*.004f,0xffc538,petal);
                }
            }
            static void Cypress(V p,float h,float w){
                Tube(p-Y*1.68f,p+Y*(h*.932f),w*.223f,0x513b2d,bark,10,.042f);
                int b=Pick(0x325f36,0x38613a,0x1c5535,0x305634);
                for(int i=0;i<129;i++){
                    float t=i/129f;
                    V d=Polar(i*2.398f+R(-.19f,.19f));
                    V a=p+Y*h*(.186f+.789f*t);
                    float r=w*R(.61f,1.18f)*Pow(1-t,.42f);
                    V e=a+d*r+Y*(.071f+h*.053f*t);
                    if(i%2==0)Tube(a,e,.039f,0x463b29,bark,5,.012f);
                    int col=Tone(b,R(.654f,1.43f)+t*.086f);
                    Spray(a-Y*.311f,e+Y*.541f,.7f*r+.151f,col,pine);
                    Spray(e-d*r*.636f-Y*.55f,e+d*.182f+Y*.67f,.624f*r+.106f,col,needles);
                }
            }
            static void Garden(){
                int[] colors={0xec3863,0xe9442f,0xff99a7,0xd9356a,0xf18c69,0xfff5e3};
                for(int s=-1;s<=1;s+=2){
                    Begin("Shambhala - rhododendron "+s);
                    for(float z=-13.52f;z<50;z+=R(.696f,1.16f)){
                        if((s==1&&(z>1.6f&&z<5.9f||z>9.05f&&z<16.25f||z>20.84f&&z<26.43f))||
                           (s==-1&&(Abs(z-3.75f)<1.2f||Abs(z-14.5f)<1.1f))||Abs(z+7.07f)<1.52f||
                           z>30&&(z<37&&Abs(z-34f)<1.79f||z>37.75f&&z<40.37f||z>43&&z<45.4f||z>48.63f))continue;
                        float x=(z>30?R(3.97f,4.75f):R(3.33f,3.68f))*s;
                        V p=Land(x,z,.092f);
                        if(z>30)Tube(p-Y*.142f,p+Y*.312f,.281f,0x904126,painted,13,.412f,true);
                        float high=R(.43f,1.19f);
                        if(s==1&&z>-.88f&&z<1.58f)high=.934f;
                        for(int j=0;j<12;j++){
                            V d=Polar(j*2.397f);
                            Spray(p+Y*(z>30?.22f:0),p+d*R(.331f,.664f)+Y*high*.887f,.337f,Pick(0x3b631e,0x5b7c25,0x1b582b,0x486924),needles);
                        }
                        Heather(p+Y*(z>30?.223f:.01f),high,colors[Random.Range(0,colors.Length)],z>30?6:10);
                        if(z>30)continue;
                        for(int j=0;j<4;j++){
                            V a=Land(s*R(2.813f,3.16f),z+R(-.57f,.57f));
                            Iris(a,R(.301f,.652f),Pick(0x8a60d6,0x6840be,0x415ac1,0xa4a7ff));
                            V t=a+Y*R(.163f,.394f)-s*X*.076f;
                            Tube(t-Y*.393f,t,.003f,0x616836,grass,3);
                            Bloom(t,(Y+Polar(R(0,tau))).normalized,.046f,Pick(0xffc226,0xfff5ca),7);
                        }
                    }
                    Finish();
                    Begin("Shambhala - cypress "+s);
                    foreach(float z in s==1?new[]{-12.74f,-2.18f,8.26f,16.964f,29.39f,40.7f}:new[]{-10.97f,-1.2f,7.792f,19.93f,28.73f,39.573f}){
                        Cypress(Land(s*(z>30?6.03f:z>18?5.25f:4.65f),z),R(6.031f,10.05f),R(.9f,1.538f));
                    }
                    Finish();
                }
            }
        }
    }
}
