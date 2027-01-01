using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // The gallery is pitched forward, with rounded reveals and a deep black
            // interior under the cap. Each ray is a folded sheet with a raised spine.
            static void Diadem(){
                const int green=0x618273,edge=0x8aab94,shade=0x131f20;
                V Crown(float a,float v,float r=0){
                    float c=Cos(a),s=Sin(a);
                    float front=Max(0,c);
                    return new V(s*(12.619f+.477f*v+r),
                       .047f+8.513f*front-1.94f*Min(0,c)+4.718f*v,
                       (9.098f-v*1.779f+r)*c+.512f+1.268f*front);
                }
                Surface79((u,v)=>Crown(tau79*u,v,-.613f),137,5,shade,darkIron);
                Surface79((u,v)=>{
                    float a=tau79*u,theta=v*PI*.5f;
                    V p=Crown(a,1);
                    V pole=new V(0,16.41f,-1.996f);
                    float ridge=.067f*Fold(39*a+theta);
                    return new V(p.x*Cos(theta),Lerp(p.y,pole.y,Sin(theta)),Lerp(pole.z,p.z,Cos(theta)))+Rad(PI*.5f-a)*ridge*Cos(theta);
                },112,17,0x516f64);
                for(int i=0;i<3;i++)Mould(t=>Crown(t*tau79,i==0?.013f:i==1?.965f:1.126f),i==1?.26f:.144f,i==0?green:edge,oxide,104);
                for(int i=-12;i<=12;i++){
                    // Shaped openings with a curved lintel and a narrower sill.
                    float mid=i*.1766f;
                    V Gallery(float q,float v,float r=0)=>Crown(mid+q*.0883f,v,r);
                    float Arch(float q)=>.62f+.26f*Sqrt(Max(0,1-q*q));
                    for(int j=0;j<10;j++){
                        float a=j*.2f-1,b=a+.2f,ha=Arch(a),hb=Arch(b);
                        Quad(Gallery(a*.787f,ha),Gallery(b*.787f,hb),Gallery(b*.787f,1.124f),Gallery(a*.787f,1.124f),green,oxide);
                        Quad(Gallery(a*.787f,ha),Gallery(b*.787f,hb),Gallery(b*.787f,hb,-.711f),Gallery(a*.787f,ha,-.711f),shade,oxide);
                        Quad(Gallery(a*.787f,.014f),Gallery(b*.787f,.014f),Gallery(b*.787f,.014f,-.627f),Gallery(a*.787f,.014f,-.627f),green,oxide);
                    }
                    for(int side=-1;side<=1;side+=2){
                        float e=.787f*side;
                        Quad(Gallery(.56f*side,0),Gallery(side,0),Gallery(side,1.126f),Gallery(e,1.126f),green,oxide);
                        Quad(Gallery(.56f*side,0),Gallery(e,.699f),Gallery(e,.699f,-.697f),Gallery(.56f*side,0,-.697f),shade,oxide);
                    }
                }
                Surface79((u,v)=>Crown(2.206f+u*(tau79-4.412f),v),48,9,green);
                for(int i=-3;i<=3;i++){
                    float t=i*.596f;
                    V u=X*Cos(t)-Y*Sin(t),f=X*Sin(t)+Y*Cos(t);
                    V a=Crown(t,1.076f)-Z*.749f-Y*.652f;
                    V b=a+f*(i==-2?10.44f:13.165f-Abs(i)*.162f)-Z*(2.73f+.383f*Abs(i));
                    V ridge=a+Z*1.64f;
                    V l=a-u*1.632f,r=a+u*1.632f;
                    Face(l,b,ridge,green,oxide);
                    Face(r,ridge,b,0x4c7162,oxide);
                    Face(l,r,b,0x324f46,oxide);
                    Tube(l,b,.098f,green,oxide,6,.029f);
                    Tube(r,b,.098f,green,oxide,6,.029f);
                    Tube(ridge,b,.126f,edge,oxide,6,.035f);
                    Tube(a-Z*.646f,ridge,.457f,green,oxide);
                    Tube(V.Lerp(l,b,.179f),V.Lerp(ridge,b,.179f),.067f,0x56776c,oxide,6);
                    Tube(V.Lerp(r,b,.179f),V.Lerp(ridge,b,.179f),.067f,0x56776c,oxide,6);
                }
                Coiffure();
            }
            // The two rolled sections part in a V above the bridge of the nose.
            // Fine channels follow the roll. Wider flutes carry the silhouette at
            // street distance. Ear, hair behind it and the long ties are separate.
            static void Coiffure(){
                const int dark=0x344c43,hair=0x598275,crest=0x759a82;
                V Direction(float a)=>X*Sin(a)+Z*Cos(a);
                for(int s=-1;s<=1;s+=2){
                    V Wave(float u,float v){
                        float t=u*tau79;
                        float a=s*(-.027f+1.614f*v+.067f*Sin(t+.568f)*Sin(PI*v)+.047f*Sin(t)*Cos(v*4));
                        float fall=5.148f*v+.268f*Sin(PI*1.566f*v)-.182f*Sin(PI*2.7f*v);
                        float f=Max(.016f,Sqrt(Max(0,1-Pow(Clamp01(1-v/.087f),2))));
                        float furrow=v*121.721f+2.813f*Sin(t+.741f)+2.966f*Sin(25*v)+.571f*s+1.88f*Cos(13*v+2*t);
                        float flutes=.124f*Sin(18.141f*v+1.014f*Sin(t))+.041f*Fold(furrow)+.014f*Sin(1.73f*furrow);
                        float depth=(1.571f+.412f*Sin(v*PI)+flutes)*f;
                        float h=(1.81f+.161f*Cos(PI*v)+flutes)*f;
                        V line=new V(9.449f*Sin(a),6.786f-fall+.073f*s,9.247f*Cos(a)+.47f);
                        return line+Direction(a)*depth*Cos(t)+(Y+X*s*.116f)*Sin(t)*h;
                    }
                    Surface79(Wave,32,151,hair);
                    // Incisions, darker near the centre part.
                    for(int j=0;j<16;j++){
                        float f=.048f+j*.057f+.013f*Sin(j*3.814f);
                        Mould(t=>Wave(t*.534f-.262f,f+.019f*Sin(t*4.873f+.142f*j)),j%4==0?.048f:.039f,j%3==0?crest:hair,oxide,15);
                    }
                    // Temple rolls turn outward above the pinna, then sweep back.
                    V Temple(float u,float v){
                        float a=u*tau79;
                        float wave=.044f*Fold(56.63f*v+.946f*Sin(2*a))+.102f*Sin(15*v+Cos(a));
                        float width=(1.23f+.364f*Sin(PI*v)+wave);
                        V p=new V(s*(8.221f+2.442f*Sin(2.178f*v)),2.048f-4.246f*v+.361f*Sin(5*v),5.546f-7.876f*v);
                        return p+(X*s*Cos(a)+new V(0,.793f,-.612f)*Sin(a))*width;
                    }
                    Surface79(Temple,29,61,0x638975);
                    CastForm(Temple(0,1)-s*X*1.156f,X*1.384f,Y*1.332f,Z*1.191f,hair,17);
                    V ear=new V(8.776f*s,-2.829f,1.676f);
                    CastForm(ear,X*1.116f,Y*2.323f,Z*1.496f,0x557964);
                    Mould(t=>ear+X*s*.849f+Y*1.854f*Cos(t*tau79)+Z*1.191f*Sin(t*tau79),.199f,crest);
                    Mould(t=>ear+X*s*1.09f+Y*1.18f*Cos(t*PI)+Z*.714f*Sin(t*PI),.167f,dark);
                    V Tress(float u,float v){
                        float a=tau79*u;
                        float off=.06f*Cos(12*a+3.041f*v)+.14f*Sin(4*a-2*v);
                        float r=(1.883f-.68f*v+.52f*Bell((v-.83f)/.176f)+off);
                        V p=new V(s*(8.956f-.724f*Sin(PI*v)+.998f*v*v),-1.012f-10.986f*v,-2.763f+.217f*Sin(v*PI)+1.433f*v);
                        return p+r*Rad(a)+Y*.253f*Sin(3*a)*v;
                    }
                    Surface79(Tress,49,27,hair);
                    Mould(t=>Tress(t,.708f),.144f,0x5e7661);
                    CastForm(new V(9.962f*s,-11.889f,-1.446f),X*1.457f,Y*.631f,Z*1.466f,dark);
                    V veil=new V(7.263f*s,-10.847f,-3.17f);
                    Surface79((u,v)=>{
                        float w=4.725f+1.688f*v;
                        float crease=.138f*Fold(17*u-1.812f*v);
                        return veil+X*(w*s*(u-.5f)+.851f*s*v)+Y*(7.19f-14.8f*v)+Z*(crease+v*v*3.773f);
                    },38,21,0x3b6354);
                }
                CastForm(new V(0,-4.817f,-7.21f),X*9.262f,Y*6.192f,Z*5.729f,hair,34);
                for(int j=-5;j<=5;j++){
                    float a=j*.219f;
                    Mould(t=>new V(9.248f*Sin(a)*Sin(PI*t),-4.803f+6.181f*Cos(PI*t),-7.213f-5.711f*Sin(PI*t)*Cos(a)),.282f,crest,oxide,21);
                }
            }
            static void CastForm(V p,V x,V y,V z,int c,int n=24){
                for(int j=0;j<=14;j++)for(int i=0;i<=n;i++){
                    float a=i*tau79/n,b=(j/14f-.5f)*PI*.999f;
                    V v=x*Cos(a)*Cos(b)+y*Sin(b)+z*Sin(a)*Cos(b);
                    V normal=Cos(b)*(x*(Cos(a)/x.sqrMagnitude)+z*(Sin(a)/z.sqrMagnitude))+y*(Sin(b)/y.sqrMagnitude);
                    Pt(p+v,normal.normalized,c,oxide);
                    int e=pts.Count-1;
                    if(i*j!=0)Joint(e-n-2,e-n-1,e,e-1);
                }
            }
            // World scale stays fixed between the face, the two arms and the torch.
            // This offset raises the collar clear of the old waterworks.
            static void CastGroup(string label,bool portrait=false){
                Begin("Fort - "+label,2.36f,19.72f,130.64f,180);
                group.localRotation*=portrait?Quaternion.Euler(-3.25f,-8,24.8f):Quaternion.Euler(-2,-7,20);
                if(portrait)group.localScale=V.one*.534f;
            }
            static void Surface79(System.Func<float,float,V> point,int width,int rows,int colour,int kind=oxide){
                // Differentiate the actual creases. Thin ridges and the hollow folds on
                // their underside then shade coherently as the player approaches.
                for(int j=0;j<=rows;j++)for(int i=0;i<=width;i++){
                    float u=i/(float)width,v=j/(float)rows;
                    V du=point(u+.0007f,v)-point(u-.0007f,v);
                    V dv=point(u,v+.0007f)-point(u,v-.0007f);
                    Pt(point(u,v),V.Cross(du*100,dv*100).normalized,colour,kind);
                    int e=pts.Count-1;
                    if(i*j!=0)Joint(e-width-2,e-width-1,e,e-1);
                }
            }
            static void Mould(System.Func<float,V> path,float radius,int col,int k=oxide,int count=48){
                V p=path(0);
                for(int i=1;i<=count;i++){
                    V q=path(i/(float)count);
                    Tube(p,q+(q-p)*.052f,radius,col,k,7);
                    p=q;
                }
            }
            static float Fold(float t)=>Cos(t)-.336f*Cos(2*t+.48f)+.187f*Sin(3*t);
            static void Statue(){
                CastGroup("draped bronze");
                // The throat widens into the shoulders, with a pair of long tendons
                // running from behind the jaw to the notch above the sternum.
                V Neck(float u,float v){
                    float a=u*tau79;
                    float l=Pow(1-v,3);
                    float h=-11.73f+9.52f*v;
                    float delta=Abs(Sin(a))-(.047f+.842f*v);
                    float tendon=.32f*Bell(delta/.173f)*Max(0,Cos(a));
                    float width=2.847f+5.91f*l+.662f*v*v+tendon;
                    return new V(width*Sin(a),h,(2.809f+2.39f*l+.26f*v+tendon)*Cos(a)-.643f);
                }
                Surface79(Neck,80,24,patina);
                CastForm(new V(0,-11.11f,-1.17f),X*10.92f,Y*3.431f,Z*4.856f,patina,42);
                // The collar dips at the centre. Crosswise folds are shallow near
                // the nape and fan out into deep, offset pleats below the bust.
                V Tunic(float u,float v){
                    float a=u*tau79,side=Sin(a),front=Cos(a);
                    float drop=1.51f*front-.951f*side-1.83f*side*side;
                    float h=-8.032f-drop-24.26f*v+.82f*v*Sin(2*a+v*4);
                    float t=SmoothStep(0,1,v/.116f);
                    float waist=Bell((v-.57f)/.182f);
                    float phase=18*a+1.891f*Sin(v*4.66f)-.81f*Sin(5*a+2*v);
                    float pleat=Fold(phase)*(.16f+.237f*Sin(1.6f+7*a+2*v))+.132f*Sin(32*a+4*v);
                    float drape=Fold(v*54.93f+1.98f*Sin(3*a+v*4)+v*11*side);
                    float step=SmoothStep(0,1,(v-.37f)*3.21f);
                    float crest=.39f*Bell((v-.035f)/.018f)+.21f*Bell((v-.095f)/.02f);
                    float wrinkle=crest+(pleat*(.368f+step)+drape*(.397f-.31f*step))*t;
                    float w=4.41f+5.83f*t-2.45f*waist+.311f*Sin(3*a)*t;
                    float chest=1.331f*Bell((v-.235f)/.119f)*Bell((Abs(side)-.352f)/.351f)*Max(0,front);
                    float depth=3.887f+t*1.913f+chest-.961f*waist;
                    return new V((w+wrinkle)*side,h,(depth+wrinkle)*front-.923f);
                }
                Surface79(Tunic,160,97,0x75927f);
                Mould(t=>Tunic(t,.006f),.179f,0x547466,oxide,105);
                Mould(t=>Tunic(t,.026f),.109f,0xac895b,copper,105);
                // A mantle caught on the low shoulder crosses the ribcage, then
                // disappears beneath the opposite arm. Hem thickness is modelled.
                V Mantle(float u,float v){
                    float s=1.98f*u-1;
                    float x=s*(10.676f-v*.549f);
                    float f=Sqrt(Max(0,1-s*s));
                    float y=-11.038f-5.71f*s-f*1.989f-v*(4.277f+3.144f*f)+1.713f*Sin(u*4+v*3);
                    float a=22.311f*v+1.734f*Sin(v*3+u*6)+u*4.34f+.44f*Cos(6*v+u*14);
                    float fold=(.397f*Fold(a)+.227f*Cos(9*v+5*u)+.148f*Sin(18*u+v*13))*(.544f+.492f*f);
                    float z=-.649f+f*(7.31f+fold+.447f*Cos(u*5.28f+v*2.74f))-.377f*v;
                    return new V(x,y,z);
                }
                Surface79(Mantle,71,52,0x618577);
                Mould(t=>Mantle(t,0),.173f,0x799384);
                Mould(t=>Mantle(t,.031f),.077f,0x9e8151,copper);
                Mould(t=>Mantle(t,1),.136f,patina);
                Finish();
                Sleeves();
                Tablet();
                RaisedHand();
            }
            static readonly V Elbow=new V(15.193f,1.342f,2.196f);
            static void Sleeves(){
                CastGroup("folded sleeves");
                V arm=Elbow,shoulder=new V(9.376f,-9.056f,-.153f);
                Tube(shoulder,arm,3.834f,patina,oxide,32,2.612f);
                CastForm(arm,X*2.585f,Y*2.656f,Z*2.448f,patina);
                V shoulderAxis=(arm-shoulder).normalized,lateral=V.Cross(shoulderAxis,Z).normalized;
                V Sleeve(float u,float v){
                    float a=u*tau79;
                    float f=8*a+.863f*v+1.23f*Sin(3*a+v*2.421f)+.476f*Cos(5*a-2*v);
                    float crease=Fold(f);
                    float r=2.782f+1.916f*Sin(v*1.926f)+.374f*crease+.145f*Sin(18*a+v*1.481f);
                    r+=.435f*Bell((v-.054f)/.041f)+.198f*Bell((v-.138f)/.027f);
                    V pivot=V.Lerp(arm-Y*1.619f,new V(9.688f,-14.614f,-.394f),v);
                    float drop=-(1-v)*2.139f*Cos(a)+v*v*(-1.918f*Cos(a)+1.733f*Sin(a)+.548f*Cos(4*a)+.217f*Sin(7*a));
                    return pivot+V.Lerp(lateral,X,v)*Cos(a)*r+Z*Sin(a)*r+Y*(drop+.381f*Sin(3*a+1.86f*v));
                }
                Surface79(Sleeve,110,46,patina);
                Surface79((u,v)=>V.Lerp(Sleeve(u,1),new V(9.688f,-11.2f,-.34f),v),110,2,0x30483f);
                Surface79((u,v)=>V.Lerp(Sleeve(u,0),arm-Y*1.423f,v),110,2,0x385949);
                Mould(t=>Sleeve(t,.009f),.207f,0x76917f,oxide,76);
                Mould(t=>Sleeve(t,.067f),.127f,0x638476,oxide,78);
                Mould(t=>Sleeve(t,1),.159f,0x597264,oxide,88);
                V low=new V(-11.494f,-15.413f,1.898f);
                CastForm(low,X*2.837f,Y*2.331f,Z*2.841f,patina);
                V Drape(float u,float v){
                    float a=u*tau79;
                    V mid=V.Lerp(new V(-7.34f,-8.737f,-1.711f),low,v);
                    float r=2.462f+1.713f*Sin(v*PI*.887f)+.296f*Fold(8*a+3.4f*v+Sin(3*a));
                    return mid+r*Rad(a)+Y*(1.433f*Cos(a)-.514f*Sin(3*a+2*v));
                }
                Surface79(Drape,73,31,0x658775);
                Mould(t=>Drape(t,.943f),.126f,0xb99052,copper,64);
                Mould(t=>Drape(t,1),.142f,patina,oxide,64);
                Finish();
            }
        }
    }
}
