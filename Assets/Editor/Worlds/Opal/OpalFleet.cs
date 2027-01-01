using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Opal {
            public static void Fleet(){
                // Local -X points towards the towers. Keep a broadside view from the overlook.
                Begin("Opal   Lateen carrier",28,10,95,29.5f);
                FleetVessel(1);
                Finish(false);
                Begin("Opal   Pilot",17.7f,17.2f,118,18);
                FleetVessel(.36f);
                Finish(false);
                Begin("Opal   Tender",49.3f,7.36f,107.36f,36);
                FleetVessel(.45f);
                Finish(false);
            }

            // Smooth closed sections. Split vertices at paint boundaries but use the
            // same neighbourhood on both sides when computing their surface normals.
            static void FleetLoft(float scale,int n,int sides,System.Func<float,float,V> shape,
                System.Func<float,float,(int colour,int tag)> finish,bool loop=false){
                int rows=loop?n:n+1;
                V[,] p=new V[rows,sides],normal=new V[rows,sides];
                for(int i=0;i<rows;i++)for(int j=0;j<sides;j++)
                    p[i,j]=shape(i/(float)n,j/(float)sides)*scale;
                for(int i=0;i<rows;i++)for(int j=0;j<sides;j++){
                    int a=loop?(i+rows-1)%rows:Max(i-1,0),b=loop?(i+1)%rows:Min(i+1,n);
                    V along=p[b,j]-p[a,j],around=p[i,(j+1)%sides]-p[i,(j+sides-1)%sides];
                    normal[i,j]=V.Cross(along.normalized,around.normalized).normalized;
                }
                for(int i=0;i<n;i++)for(int j=0;j<sides;j++){
                    int next=(i+1)%rows,k=(j+1)%sides,start=pts.Count;
                    var paint=finish((i+.5f)/n,(j+.5f)/sides);
                    Pt(p[i,j],normal[i,j],paint.colour,paint.tag);
                    Pt(p[next,j],normal[next,j],paint.colour,paint.tag);
                    Pt(p[next,k],normal[next,k],paint.colour,paint.tag);
                    Pt(p[i,k],normal[i,k],paint.colour,paint.tag);
                    Tri(start,start+1,start+2);
                    Tri(start,start+2,start+3);
                }
                if(loop)return;
                for(int end=0;end<=n;end+=n){
                    V centre=V.zero;
                    for(int j=0;j<sides;j++)centre+=p[end,j];
                    centre/=sides;
                    var cap=finish(end/(float)n,0);
                    for(int j=0;j<sides;j++){
                        int k=(j+1)%sides;
                        Face(centre,p[end,end==0?j:k],p[end,end==0?k:j],cap.colour,cap.tag);
                    }
                }
            }

            static void FleetVessel(float scale){
                const float turn=2*PI;
                bool close=scale>.7f;
                var ivory=(0xfff1d3,410);
                var porcelain=(0xfff9e6,410);
                var ochre=(0xdcb683,410);
                var dark=(0x163c42,411);
                var teal=(0x246063,411);
                var vermilion=(0xdb5237,412);
                var saffron=(0xffb846,412);
                var vitreous=(0x268d9d,413);
                var celadon=(0x69cbbc,413);
                var pearl=(0xffdf91,414);
                V Bend(V a,V b,V c,V d,float t){
                    float q=1-t;
                    return (q*q*q)*a+(3*q*q*t)*b+(3*q*t*t)*c+(t*t*t)*d;
                }
                void Pin(V a,V b,float radius,(int c,int k) tint,float tip=-1,int sides=8){
                    Tube(a*scale,b*scale,radius*scale,tint.c,tint.k,sides,
                        (tip<0?radius:tip)*scale,true);
                }
                void Rib(System.Func<float,V> path,float root,float end,(int c,int k) tint,int steps=15){
                    V Point(float t,float v){
                        V tangent=(path(Min(1,t+.01f))-path(Max(0,t-.01f))).normalized;
                        V across=V.Cross(V.forward,tangent).normalized;
                        V side=V.Cross(across,tangent);
                        return path(t)+Lerp(root,end,t)*(Cos(turn*v)*across+Sin(turn*v)*side);
                    }
                    FleetLoft(scale,close?steps:Max(5,steps/2),6,Point,(t,v)=>tint);
                }

                // A single ceramic shell around a long, pinched strip of glazing.
                // Vary the latitude of the strip instead of layering it over the hull.
                V Cabin(float t,float v){
                    float wave=Sin(PI*t),u=Min(v,1-v)*2;
                    float f=.429f-.071f*wave;
                    float glass=.027f+.109f*Pow(Max(0,Sin(PI*Clamp01((t-.118f)/.603f))),.67f);
                    float a=u<.3f?Lerp(0,f-glass,u/.3f):
                        u<.5f?Lerp(f-glass,f+glass,(u-.3f)/.2f):
                        u<.6f?f+glass+(u-.5f)*.384f:
                        Lerp(f+glass+.0384f,1,(u-.6f)/.4f);
                    float r=.083f+(.57f+.362f*t)*wave+.238f*t;
                    float y=.446f*Pow(1-t,3)+.226f*t-.230f*wave;
                    return new V(-6.51f+6.472f*t,y+r*Cos(a*PI),
                        (v>.5f?1:-1)*1.21f*r*Sin(a*PI));
                }
                (int,int) CabinPaint(float t,float v){
                    float u=Min(v,1-v)*2;
                    if(t<.065f)return vermilion;
                    if(t>.935f)return dark;
                    if(u>=.5f&&u<.6f)return dark;
                    if(u>.285f&&u<.5f){
                        if(t<.121f||t>.725f||close&&(Abs(t-.36f)<.016f||Abs(t-.625f)<.016f))return teal;
                        return u<.411f?celadon:vitreous;
                    }
                    if(t>.785f&&t<.851f&&u<.82f)return vermilion;
                    if(u>.894f)return ochre;
                    return u<.3f?porcelain:ivory;
                }
                FleetLoft(scale,close?36:14,close?20:10,Cabin,CabinPaint);

                // An annular bearing carries both the sail stay and the steering fins.
                // The axis remains open to the sky, even when seen from the foot of the lane.
                V hub=new V(1.094f,-.012f,0);
                V Radial(float u)=>new V(Cos(turn*u),Sin(turn*u),0);
                V Bearing(float u,float v){
                    float shell=.19f+.032f*Cos(turn*4*u);
                    return hub+Radial(u)*(1.138f+shell*Cos(turn*v))+V.forward*(.463f*Sin(turn*v));
                }
                (int,int) RingPaint(float u,float v){
                    float r=Min(v,1-v);
                    if(r>.354f)return dark;
                    if(r>.283f)return vitreous;
                    if(r>.221f)return u>.596f&&u<.813f?saffron:teal;
                    if(Abs(Sin(turn*2*u))<.19f)return dark;
                    return u>.067f&&u<.168f?vermilion:ivory;
                }
                FleetLoft(scale,close?48:24,close?16:8,Bearing,RingPaint,true);

                // Both edges of the main sail sweep aft. Its middle bows in depth, like
                // a folded leaf, with a slim return surface all the way around the leech.
                V Luff(float t)=>Bend(new V(-1.838f,1.103f,0),new V(-1.727f,3.404f,.081f),
                    new V(.71f,4.505f,-.477f),new V(4.217f,4.604f,-.774f),t);
                V Leech(float t)=>Bend(new V(-1.186f,1.041f,.038f),new V(.163f,2.892f,.496f),
                    new V(2.331f,2.605f,.176f),new V(4.316f,4.546f,-.737f),t);
                V Wing(float t,float v){
                    float chord=.5f+.5f*Cos(turn*v);
                    V p=V.Lerp(Luff(t),Leech(t),chord);
                    return p+V.forward*(.33f*Sin(t*PI)*Sin(chord*PI)+(.041f+.055f*Sin(PI*t))*Sin(turn*v));
                }
                (int,int) WingPaint(float t,float v){
                    float u=Min(v,1-v)*2;
                    if(t<.084f)return dark;
                    if(t>.913f)return saffron;
                    if(t>.677f&&t<.775f)return vermilion;
                    if(u>.91f)return teal;
                    if(u<.15f)return ochre;
                    return t<.35f?ivory:porcelain;
                }
                // Concentrate the samples at the two tight turns in the sail section.
                FleetLoft(scale,close?28:12,close?20:12,
                    (t,v)=>Wing(t,v-.052f*Sin(2*turn*v)),WingPaint);
                Rib(Luff,.098f,.039f,teal,20);
                Pin(new V(-1.724f,.333f,0),new V(-1.702f,1.271f,0),.273f,teal,.143f,10);
                Pin(new V(-1.724f,.839f,0),new V(-1.714f,1.012f,0),.266f,saffron,.247f,10);
                Rib(t=>Bend(hub+Radial(.194f)*1.129f,new V(1.386f,1.736f,.136f),
                    new V(1.702f,2.453f,.273f),Leech(.708f),t),.092f,.047f,dark);

                // Long, bifurcated stern. The lower spars enclose a second opening.
                V Tail(float t,float v){
                    float r=.218f+.122f*Sin(t*PI)-.191f*t;
                    return new V(2.108f+5.191f*t,.335f+.719f*t+.757f*t*t*t+r*Cos(turn*v),
                        -.285f*t-1.307f*r*Sin(turn*v));
                }
                FleetLoft(scale,close?22:10,close?12:8,Tail,(t,v)=>
                    t<.121f?dark:t>.806f?vermilion:Min(v,1-v)>.346f?teal:ivory);
                for(int sign=-1;sign<=1;sign+=2){
                    float s=sign;
                    Rib(t=>Bend(new V(2.09f,-.476f,s*.214f),new V(3.916f,-1.39f,s*.556f),
                        new V(5.394f,.007f,s*.365f-.225f),new V(6.541f,1.336f,-.232f),t),.137f,.043f,teal);
                    // Twin keel pipes run under the cargo pods to the bearing shoes.
                    Rib(t=>Bend(new V(-5.484f,.087f,s*.162f),new V(-4.34f,-1.667f,s*.971f),
                        new V(-.956f,-1.914f,s*.602f),new V(.853f,-1.096f,s*.282f),t),.102f,.133f,dark,22);
                }
                Pin(new V(-6.435f,.421f,0),new V(-7.617f,.611f,0),.089f,teal,.023f);
                if(!close)return;

                // Batten ends and a second, finer return pipe below the stern.
                foreach(float u in new[]{.239f,.467f,.665f,.789f}){
                    Rib(t=>Wing(u,.512f+.477f*t),.024f,.019f,u>.68f?ochre:ivory,12);
                    Pin(Luff(u)-V.forward*.084f,Luff(u)+V.forward*.084f,.064f,dark,.061f);
                }
                Rib(t=>Bend(new V(3.14f,-.761f,-.301f),new V(5.234f,-.891f,-.376f),
                    new V(6.992f,.941f,-.265f),new V(7.686f,.984f,-.211f),t),.053f,.012f,teal);
                Pin(new V(-7.604f,.61f,0),new V(-7.687f,.626f,0),.068f,pearl,.032f);
                for(int j=0;j<3;j++){
                    float x=-3.536f+.664f*j;
                    V a=new V(x,-.68f,0),b=new V(x,-1.395f,0);
                    Pin(a,b,.301f,j==2?vermilion:ochre,.281f,12);
                    Pin(b+V.up*.094f,b-V.up*.023f,.322f,dark,.298f,12);
                    Pin(b,b-V.up*.182f,.278f,ivory,.156f,12);
                }
                for(int side=-1;side<=1;side+=2){
                    float s=side;
                    V outwards=V.forward*s;
                    // Three small inspection bosses are set into each face of the ring.
                    foreach(float angle in new[]{.191f,.486f,.728f}){
                        V p=hub+1.138f*Radial(angle);
                        Pin(p+.402f*outwards,p+.509f*outwards,.15f,dark,.136f,12);
                        Pin(p+.507f*outwards,p+.54f*outwards,.107f,ochre,.101f,12);
                        Pin(p+.535f*outwards,p+.558f*outwards,.068f,pearl,.057f,10);
                    }
                    Rib(t=>Bend(new V(-4.942f,-.155f,s*.518f),new V(-3.832f,-1.518f,s*1.021f),
                        new V(-1.006f,-1.572f,s*.982f),new V(.347f,-.834f,s*.286f),t),.04f,.064f,teal,18);
                    Pin(new V(-1.753f,.851f,0),new V(-1.715f,.857f,s*.367f),.137f,dark,.119f,10);
                    Pin(new V(-1.715f,.857f,s*.356f),new V(-1.715f,.857f,s*.393f),.076f,pearl,.06f,10);
                }
            }
        }
    }
}
