using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Sunshower {
            // Cross sections from the back of the skull to the tip of the muzzle.
            static void FoxHead(V p,int side){
                V A(float x,float y,float z)=>p+X*x*side+Y*y+Z*z;
                float[] z={-.107f,-.082f,-.032f,.042f,.114f,.171f,.215f,.246f,.308f};
                float[] y={1.213f,1.222f,1.228f,1.231f,1.224f,1.205f,1.183f,1.177f,1.186f};
                float[] w={.016f,.097f,.147f,.174f,.159f,.132f,.09f,.064f,.034f};
                float[] h={.021f,.092f,.119f,.141f,.134f,.109f,.08f,.056f,.027f};
                const int n=32;
                int count=z.Length,start=pts.Count;
                V Point(int k,float a)=>A(w[k]*Cos(a),y[k]+h[k]*Sin(a),z[k]);
                for(int k=0;k<count;k++)for(int j=0;j<n;j++){
                    float a=j*tau/n;
                    V tangent=Point(Min(k+1,count-1),a)-Point(Max(0,k-1),a);
                    V normal=V.Cross(Point(k,a+.01f)-Point(k,a-.01f),tangent).normalized*side;
                    Pt(Point(k,a),normal,Sin(a)<-.13f?0xb8b4a4:0x9e9c89,granite);
                    if(k==0)continue;
                    int f=start+k*n+j,g=start+k*n+(j+1)%n;
                    Joint(f,g,g-n,f-n);
                }
                for(int s=-1;s<=1;s+=2){
                    V l=A(s*.033f,1.313f,.116f),r=A(s*.164f,1.256f,.072f);
                    V tip=A(s*.147f,1.506f,.029f),back=A(s*.107f,1.312f,-.066f);
                    Face(l,r,tip,0xb9b39a,granite);
                    Face(l,tip,back,0x9d9680,granite);
                    Face(r,tip,back,0x75786c,granite);
                    V c=(l+r+tip)/3+Z*.004f;
                    Face(V.Lerp(c,l,.68f),V.Lerp(c,r,.68f),V.Lerp(c,tip,.77f),0x544634,granite);
                    Tube(l,tip,.012f,0xb4ad92,granite,8,.003f);
                    Tube(r,tip,.012f,0xb4ad92,granite,8,.003f);
                    // Carve the eyes along the slope of the cheek.
                    V Eye(float t)=>A(s*(.042f+.107f*t),1.226f+.056f*t+.005f*Sin(t*PI),.244f-.122f*t+.008f*Sin(t*PI));
                    for(int j=0;j<8;j++){
                        float u=j/8f,v=(j+1)/8f;
                        Tube(Eye(u),Eye(v),.0037f+.009f*Sin(u*PI),0x241d1c,granite,9,.0037f+.009f*Sin(v*PI));
                        Tube(Eye(u)+Y*.018f-Z*.012f,Eye(v)+Y*.018f-Z*.012f,.01f,0xb6b09a,granite,7,.009f);
                    }
                    Tube(A(s*.022f,1.164f,.304f),A(s*.064f,1.161f,.242f),.0036f,0x403a2d,granite,7,.002f);
                }
                Tube(A(0,1.19f,.291f),A(0,1.192f,.324f),.036f,0x27231f,granite,14,.019f,true);
            }
            static void Offerings(V floor,float s){
                V T(float x,float y,float z)=>floor+new V(x,y,z)*s;
                void BoxAt(float x,float y,float z,float w,float h,float d,int col,int kind=timber)=>
                    Block(T(x,y,z),w*s,h*s,d*s,col,kind);
                for(int j=-1;j<=1;j+=2){
                    BoxAt(j*.53f,1.547f,.204f,.883f,1.861f,.061f,0x663a22);
                    for(int k=-2;k<=2;k++)BoxAt(j*.53f+k*.16f,1.547f,.244f,.022f,1.853f,.019f,0x392114);
                    for(int k=0;k<3;k++){
                        float u=.727f+.801f*k;
                        BoxAt(j*.53f,u,.256f,.964f,.077f,.043f,0x4a2315);
                        BoxAt(j*.898f,u,.287f,.26f,.068f,.031f,0xcb984e,crest);
                    }
                    BoxAt(j*.103f,1.54f,.284f,.11f,.41f,.055f,0x352d24,bronze);
                    Loop(T(j*.104f,1.54f,.349f),X*.053f*s,Y*.068f*s,.015f*s,0xd8a252,16);
                    for(int k=0;k<3;k++)BoxAt(j*1.638f,2.413f+k*.151f,.54f,.354f+k*.187f,.123f,.55f,0x8d240d,red);
                    BoxAt(j*1.247f,.644f,.762f,.062f,.632f,.07f,vermilion,red);
                    BoxAt(j*1.356f,.966f,.762f,.655f,.094f,.13f,0x2e2921);
                    for(int k=0;k<4;k++)BoxAt(j*(1.106f+k*.142f),.631f,.762f,.04f,.576f,.039f,vermilion,red);
                }
                BoxAt(0,2.79f,.787f,3.81f,.074f,.13f,0x452812);
                // Bell, braided bell pull and the slatted offertory box.
                Tube(T(0,2.79f,.839f),T(0,2.53f,.839f),.012f*s,0xc08942,bronze,9);
                Tube(T(0,2.55f,.839f),T(0,2.391f,.839f),.048f*s,0xc99747,crest,16,.129f*s,true);
                Tube(T(0,2.391f,.839f),T(0,2.351f,.839f),.131f*s,0x93632c,bronze,16,-1,true);
                for(int j=0;j<3;j++){
                    V Point(float f)=>T(0,2.35f-1.157f*f,.834f+.117f*f)+Polar(f*tau*6+j*tau/3)*.022f*s;
                    for(int k=0;k<54;k++)Tube(Point(k/54f),Point((k+1)/54f),.021f*s,j==0?0xa4270e:0xe3c685,straw,5);
                }
                Tassel(T(0,1.196f,.951f),.222f*s);
                BoxAt(0,.576f,.87f,1.154f,.413f,.442f,0x8e552f);
                for(int j=0;j<2;j++)BoxAt(0,.418f+j*.365f,.87f,1.225f,.066f,.528f,0x482418);
                for(int j=-4;j<=4;j++)BoxAt(j*.126f,.84f,.87f,.061f,.055f,.471f,0x976540);
                Tube(T(0,.619f,1.086f),T(0,.619f,1.103f),.091f*s,0xedb859,crest,24,-1,true);
                for(int j=-1;j<=1;j+=2)BoxAt(.477f*j,.604f,1.112f,.074f,.365f,.052f,0x493e2b,bronze);
            }
        }
    }
}
