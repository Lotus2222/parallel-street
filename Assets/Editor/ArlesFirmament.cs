using UnityEngine;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    partial class ArlesFirmament {
        // Viewing angles in radians, relative to the downhill direction. The bright
        // strokes follow the meeting of neighbouring streams, including at ±pi.
        static float Crest(float a)=>.283f+.083f*Sin(3*a+.6f)+.052f*Sin(6*a-1.15f)+.026f*Cos(10*a+.14f);
        static float Rise(float a)=>.249f*Cos(3*a+.6f)+.312f*Cos(6*a-1.15f)-.26f*Sin(10*a+.14f);
        static int Blue(float a,float y){
            float d=y-Crest(a);
            float band=Exp(-d*d*44);
            int low=Mix(0x152052,0x19419a,.51f+.47f*Cos(3*a-.48f));
            int high=Mix(0x0e1835,0x122962,.51f+.47f*Sin(4*a+3*y));
            int value=Mix(low,high,SmoothStep(0,1,y*1.52f));
            float dye=.48f*Sin(6*a+y*6)+.38f*Sin(13*a-11*y)+.28f*Sin(8*a+36*y);
            int tide=Mix(0x20358a,0x17639e,.51f+dye*.58f);
            return Mix(value,tide,.16f+band*.69f+.13f*dye);
        }
        void Star(float a,float y,float size,int rim){
            float x=(PI+a)*px,h=y*px;
            float ratio=1f/Max(.55f,Cos(y));
            float phase=Rnd(0,PI);
            int core=One(new[]{0xffe790,0xffedac,0xffd57c,0xffffd7,0xffcc75});
            // Interleaved aureoles. Warm grains on the inside cool off into
            // interrupted green and turquoise arcs; no identical radial rays.
            int ground=Blue(a,y);
            float spin=roll.Next(2)==0?1:-1;
            Orbit(a,y,2.05f*size*ratio/px,1/ratio,spin);
            int[] ring={0x4774ab,0x6c8dad,0x3a628e,0x66989b,0x7a9b94};
            for(int j=6;j>=0;j--){
                float radius=(.34f+.235f*j)*size;
                int pigment=j>3?Mix(ground,One(ring),Rnd(.37f,.9f)):
                    j==3?Mix(rim,One(ring),.52f):j==2?rim:Mix(rim,core,.64f);
                float h0=Rnd(0,PI);
                for(float t=0;t<PI*2;t+=Rnd(.162f,.305f)){
                    float b=t*spin+h0;
                    float d=radius*(.98f+.058f*Cos(2*b+phase)+Rnd(-.064f,.067f))+.035f*size*(t-PI);
                    float aa=b+1.57f+Rnd(-.21f,.21f);
                    float strength=(.79f+.21f*Sin(t*2+phase))*(j==6?.29f:j==5?.64f:1f);
                    Load(x+Cos(b)*d*ratio,h+Sin(b)*d,aa,Rnd(.16f,.34f)*d+.7f,Max(1.1f,Rnd(.082f,.225f)*size),pigment,strength,.36f,1.51f);
                }
            }
            for(int j=0;j<8;j++){
                float t=Rnd(0,2*PI),r=Rnd(.31f,.64f)*size;
                Load(x+Cos(t)*r*ratio,h+Sin(t)*r,t+Rnd(-1,1),size*Rnd(.13f,.34f),size*Rnd(.061f,.14f),core,.83f,0,1.44f);
            }
            for(int i=0;i<8;i++){
                float t=Rnd(0,2*PI);
                Load(x+size*Rnd(-.155f,.155f),h+size*Rnd(-.14f,.14f),t,size*Rnd(.23f,.46f),size*Rnd(.082f,.213f),i<4?core:0xffffcc,1,.35f,1.71f);
            }
        }
        void Crescent(float x,float y){
            int[] amber={0xfbc62d,0xfacc32,0xd99113,0xffe161,0xf7ae1b};
            int[] ivory={0xfff3a3,0xfff07a,0xf8da54,0xffee70};
            int[] mint={0x9dbfaa,0x92ae86,0xc9cd79,0xfaf09d,0x7497a8};
            int[] haze={0x316497,0x4f7ba7,0x3e6495,0x518ba6,0x517fa8};
            float u=(PI+x)*px,v=y*px,skew=1/Cos(y);
            for(int layer=38;layer>=0;layer--){
                float r=layer*2.28f;
                for(float a=Rnd(0,.2f);a<PI*2;a+=Rnd(.072f,.16f)){
                    float d=r*(1+.044f*Sin(3*a+layer*.16f))+Rnd(-2.45f,2.45f);
                    float facing=Cos(a+.42f);
                    int col=One(layer>=31?haze:layer>=24?mint:layer>19&&facing>-.46f?ivory:haze);
                    Load(u+Cos(a)*d*skew,v+Sin(a)*d,a+1.57f+Rnd(-.27f,.27f),Rnd(5,12),Rnd(1.56f,3.93f),col,
                        Min(1,(39-layer)*.104f)*(layer>22&&facing<-.47f?.58f:1f),Rnd(.17f,.67f),1.39f);
                }
            }
            // Keep the lunar sickle fixed, turning the high clouds behind it.
            for(int j=0;j<630;j++){
                float a=Rnd(-2.42f,1.5f),r=Rnd(13,52);
                float f=Cos(a)*r,g=Sin(a)*r;
                if((f+18)*(f+18)+(g-9)*(g-9)<1710)continue;
                Load(u+f*skew,v+g,a+1.57f,Rnd(4.5f,10),Rnd(1.84f,3.58f),One(r>48?ivory:amber),.99f,.48f,1.45f);
            }
        }
        // Link the eddies with long, branching currents. Broken strokes follow
        // the tangent of a cubic path and thin as they leave the loaded centre.
        void Stream(float x,float y,float x1,float y1,float x2,float y2,float x3,float y3,float width,float opacity=1){
            int[] cobalt={0x133975,0x1d5194,0x224988,0x2f679d,0x4167a6};
            int[] green={0x598fa4,0x7db1b0,0x4489b5,0x6da7c7,0x4e93c7};
            int[] silver={0xc2d8b4,0x96bcad,0x76b8c7,0x80b9cf};
            for(int j=0;j<63;j++){
                float lane=Rnd(-1,1),phase=Rnd(0,PI*2);
                float a0=Rnd(-.22f,.52f),end=Rnd(.55f,1.15f);
                for(float t=Max(0,a0);t<Min(1,end);){
                    float a=1-t,b=a*a,c=t*t;
                    float u=b*a*x+3*b*t*x1+3*a*c*x2+c*t*x3;
                    float v=b*a*y+3*b*t*y1+3*a*c*y2+c*t*y3;
                    float dx=3*b*(x1-x)+6*a*t*(x2-x1)+3*c*(x3-x2);
                    float dy=3*b*(y1-y)+6*a*t*(y2-y1)+3*c*(y3-y2);
                    float f=Sin(t*PI),w=width*(lane+.058f*Sin(17*t+phase))*(.35f+.72f*f);
                    float tilt=Atan2(dy,dx);
                    float val=1-Abs(lane-.19f*Cos(6*t))+.22f*Sin(17*lane+t*5)+Rnd(-.24f,.18f);
                    int col=One(val>.991f?silver:val>.59f?green:cobalt);
                    float len=Rnd(7,23);
                    // Let long ribbons touch the outside of a vortex, never
                    // carry a straight stroke through its turning centre.
                    float eye=Min(Pow((u+.238f)/.30f,2)+Pow((v-.308f)/.17f,2),
                                  Pow((u-.278f)/.175f,2)+Pow((v-.237f)/.119f,2));
                    float rim=SmoothStep(0,1,(eye-.36f)*1.74f);
                    Load((PI+u-Sin(tilt)*w)*px,(v+Cos(tilt)*w)*px,tilt+Rnd(-.08f,.08f),
                         len,Rnd(1.35f,3.87f),col,rim*opacity*Clamp01(f*2.1f)*Clamp01((end-t)*12),Rnd(-.23f,.23f),1.4f);
                    t+=len*Rnd(.96f,1.86f)/(px*Sqrt(dx*dx+dy*dy)+3);
                }
            }
        }
        Texture2D Paint(){
            int[] streaks={0x2f5b93,0x3663a9,0x2c70a4,0x2d5291,0x3453a4,0x193586,0x426392,0x4283a8,0x495395};
            for(int i=0;i<W;i++)for(int j=0;j<H;j+=4){
                var c=Tint(Blue(i/px-PI,j/px));
                for(int l=0;l<4;l++)pixels[(j+l)*W+i]=c;
            }
            for(int layer=0;layer<3;layer++){
                int n=layer==0?6400:layer==1?17800:23500;
                for(int j=0;j<n;j++){
                    float a=Rnd(-PI,PI),y=Rnd(-.03f,1.61f),d=y-Crest(a);
                    float wind=Exp(-d*d*28);
                    int c=Blue(a,y);
                    float energy=Sin(63*d+2*Sin(6*a+y*5))*.48f+.32f*Sin(43*d-11*a)+.44f*Sin(29*a+13*y);
                    float lum=Rnd(-.45f,.45f)+energy*.45f;
                    float lean=Rise(a)*wind+.21f*Sin(6*a-12*y)+.1f*Cos(9*a+8*y);
                    float tilt=Atan(lean)+Rnd(-.25f,.25f);
                    if(roll.Next(8)==0)tilt+=1.4f;
                    int pigment=Mix(c,lum>0?One(streaks):0x060f24,Abs(lum)*.91f);
                    float s=layer==0?2.58f:layer==1?1:.44f;
                    Load((a+PI)*px,y*px,tilt,Rnd(12,36)*s,Rnd(3,9)*s,pigment,layer==2?.59f:.95f,Rnd(-.35f,.35f));
                }
            }
            // A fold of cobalt turns back on itself. The strokes loosen at both
            // ends and disperse into the adjacent field rather than forming rings.
            for(int j=0;j<238;j++){
                float a=Rnd(-PI,PI),off=Rnd(-.26f,.25f);
                float span=Rnd(.122f,.78f),phase=Rnd(-PI,PI);
                int bright=One(streaks);
                for(float t=0;t<span;t+=Rnd(.018f,.059f)){
                    float x=a+t;
                    float yy=Crest(x)+off+.028f*Sin(7*x+phase);
                    float angle=Atan(Rise(x)+.196f*Cos(7*x+phase));
                    float mask=Sin(PI*t/span);
                    int c=Mix(Blue(x,yy),bright,Rnd(.31f,.87f));
                    if(roll.Next(23)==0)c=0x5f8fa6;
                    Load((x+PI)*px,yy*px,angle+Rnd(-.118f,.118f),Rnd(8,27),Rnd(1.7f,4.1f),c,mask*.83f,.22f,1.3f);
                }
            }
            Eddy(-.238f,.308f,.301f,.573f,1,.28f);
            Eddy(.278f,.237f,.175f,.68f,-1,2.63f);
            Eddy(.828f,.642f,.277f,.695f,1,1.4f);
            Eddy(-.937f,.623f,.238f,.52f,-1,2.74f);
            Eddy(1.27f,.24f,.241f,.661f,-1,3.14f);
            Eddy(1.872f,.421f,.386f,.625f,1,2.63f);
            Eddy(2.501f,.284f,.195f,.547f,-1,.82f);
            Eddy(3.076f,.417f,.323f,.578f,1,.46f);
            Eddy(-2.651f,.277f,.173f,.82f,-1,3.087f);
            Eddy(-2.327f,.639f,.291f,.68f,1,1.51f);
            Eddy(-1.659f,.32f,.302f,.53f,1,.9f);
            Eddy(-1.188f,.185f,.184f,.63f,-1,1.94f);
            Eddy(-.085f,.856f,.39f,.511f,-1,.7f);
            Eddy(1.19f,.896f,.348f,.47f,1,1.74f);
            Eddy(-1.508f,.854f,.45f,.444f,-1,2.38f);
            Stream(-1.31f,.48f,-.95f,.208f,-.59f,.568f,-.265f,.445f,.066f);
            Stream(-.558f,.408f,-.27f,.623f,.079f,.194f,.251f,.164f,.047f,.56f);
            Stream(-.182f,.19f,.102f,.17f,.116f,.441f,.375f,.294f,.049f);
            Stream(.352f,.139f,.614f,.249f,.804f,.086f,1.28f,.351f,.058f,.94f);
            Stream(-1.85f,.53f,-1.45f,.456f,-1.18f,.784f,-.624f,.516f,.059f,.78f);
            Stream(.739f,.37f,.976f,.607f,1.27f,.213f,1.775f,.538f,.075f,.81f);
            Stream(1.692f,.583f,2.346f,.734f,2.73f,.153f,3.154f,.279f,.085f,.85f);
            Stream(3.15f,.536f,3.49f,.561f,3.85f,.076f,4.486f,.47f,.071f,.78f);
            return Varnish("ArlesNight",true);
        }
        Texture2D Starlight(){
            System.Array.Clear(pixels,0,pixels.Length);
            System.Array.Clear(relief,0,relief.Length);
            stars=true;
            int[] arm={0xe0b448,0xd6bf44,0x8da472,0x87a394,0xb1b282,0xf5bc60};
            int[] flecks={0xbaab68,0x72a5a4,0xacc2a4,0x9a8761,0x84aaae,0x8b9ab7};
            for(int j=0;j<340;j++){
                float a=Rnd(-PI,PI),y=Rnd(.085f,1.27f);
                float size=Rnd(1.2f,4.5f);
                Load((PI+a)*px,y*px,Rnd(-1,2),size,size*.66f,One(flecks),.82f,0,1.56f);
            }
            for(int i=0;i<89;i++){
                float a=Rnd(-PI,PI),y=Rnd(.104f,1.22f);
                if(Abs(a)<.94f&&y<.645f)continue;
                Star(a,y,Rnd(5,14),One(arm));
            }
            // A loose seven-star arc reflected in the Rhône, pale green at its bend.
            Star(-.598f,.312f,16,0xd6b953);Star(-.288f,.523f,23,0xd9bb4f);
            Star(-.082f,.523f,11,0x94b192);Star(.097f,.45f,16,0xb2b77a);
            Star(.282f,.433f,19,0xd6b953);
            Star(.061f,.131f,10,0xc1977a);
            Star(-.544f,.222f,9,0x8ab698); Star(-.404f,.127f,17,0xef9d56);
            Star(-.69f,.434f,12,0xcbb169);Crescent(.508f,.421f);
            Star(.708f,.236f,11,0xcbab52);Star(.42f,.131f,8,0xb48f69);
            Star(.174f,.594f,11,0xa7a3ad);
            Star(-.037f,.64f,14,0xc8b38c);Star(.691f,.586f,19,0x99ae7c);
            return Varnish("ArlesStars",true);
        }
        // Follow both sides of each spiral with a cluster of broken filaments.
        // Spacing varies continuously, tight at the eye and broader in the tail.
        void Eddy(float x,float y,float size,float oval,float sign,float phase){
            Orbit(x,y,size,oval,sign);
            int[] dark={0x0d224b,0x0b285a,0x112f70,0x16367c,0x18497f};
            int[] mid={0x205286,0x254fa0,0x2863a7,0x3459a7,0x386da0,0x2c629d};
            int[] surf={0x508bac,0x569abc,0x598fb3,0x72acbb,0x4e80bd,0x4699ba,0x6b9ebb};
            int[] milk={0x9fc7bc,0x91bbcb,0x6db0c0,0x6998ba,0x9ab9ba};
            const float turns=14.35f;
            for(int layer=0;layer<3;layer++){
                int n=layer==0?14:layer==1?63:39;
                for(int j=0;j<n;j++){
                    float lane=layer==0?(j/(float)n-.5f):Rnd(-.5f,.5f);
                    float from=Rnd(-.08f,layer==2?.76f:.16f),to=layer==2?Min(from+Rnd(.066f,.38f),1):Rnd(.88f,1.09f);
                    float eccentric=Rnd(-.18f,.18f);
                    float alpha=layer==0?.86f:layer==1?.91f:.82f;
                    float wave=Rnd(0,2*PI);
                    for(float f=Max(.007f,from);f<to;){
                        float a=turns*f+phase;
                        float bend=Sin(3*a+phase)*.042f+.052f*Sin(2*a+3*y);
                        float spread=Clamp01(f*5f);
                        float off=(lane*.43f+.014f*Sin(1.29f*a+wave))*spread;
                        float r=size*Max(.027f,.031f+f*.891f+off)*(1+bend);
                        float cx=x+sign*r*Cos(a),cy=y+r*Sin(a)*oval+.031f*r*Cos(3*a);
                        float lean=.88f*size/turns;
                        float angle=Atan2(oval*(r*Cos(a)+lean*Sin(a))-.093f*r*Sin(3*a),sign*(-r*Sin(a)+lean*Cos(a)));
                        float band=.57f-.92f*Abs(lane+.078f*Sin(a*.76f))*
                            2+.14f*Sin(lane*45+Sin(a))+.135f*Cos(1.3f*a)+eccentric;
                        int colour=One(band<-.069f?dark:band<.34f?mid:band<.707f?surf:milk);
                        float fade=Clamp01((to-f)*6)*Clamp01((f-from)*26);
                        float width=layer==0?Rnd(4.5f,8.7f):layer==1?Rnd(1.4f,3.45f):Rnd(.77f,1.78f);
                        float length=Min(Rnd(7,19),Max(2.6f,r*px*.226f));
                        if(layer==2)length*=.82f;
                        Load((cx+PI)*px,cy*px,angle+Rnd(-.085f,.085f),length,width,colour,fade*alpha,
                            sign*Min(.7f,.5f*length*length/(width*(r*px+1))),layer==2?1.65f:1.22f);
                        f+=Rnd(.88f,1.69f)*length/(turns*(.67f*r*px+6));
                    }
                }
            }
        }
    }
}
