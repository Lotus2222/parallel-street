using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // The original tilted portrait. The horizontal sections, orbital sockets,
            // brows, nose, philtrum and lips are one continuous cast, not a decal.
            static float Bell(float u)=>Exp(-u*u);
            static float Jaw(float y)=>9.186f*Pow(Max(.0001f,1-Pow((y-1.117f)/14.326f,2)),.431f)*
                (.882f+.118f*SmoothStep(0,1,InverseLerp(-12,.7f,y)));
            static float Profile(float x,float y){
                float u=Abs(x);
                float t=Bell(x/6.872f);
                float z=1.16f*t*Bell((y+5.263f)/7.121f)+2.096f*Bell(x/4.038f)*Bell((y+10.274f)/2.639f);
                z+=.947f*Bell((u-4.496f)/2.594f)*Bell((y+2.016f)/2.793f);
                z+=1.829f*Bell((y-2.431f+.095f*Pow(u-3.114f,2))/1.079f)*Bell((u-3.182f)/3.971f);
                z-=1.274f*Bell((u-3.357f)/2.465f)*Bell((y-.411f)/1.432f);
                float lid=Bell((u-3.424f)/1.689f);
                z+=1.116f*lid*Bell((y-.316f)/.87f);
                float roll=1-Clamp01(Pow((u-3.47f)/2.237f,2));
                z+=roll*(.573f*Bell((y-.142f-1.072f*roll)/.344f)+.28f*Bell((y+.473f*roll)/.278f));
                z-=.227f*Bell((y-.173f-1.404f*roll)/.198f)*roll;
                float bridge=1.099f+.393f*Bell((y+3.272f)/1.932f);
                float plane=Clamp01(1-Max(0,u/bridge-.491f)*.672f);
                z+=3.263f*plane*plane*Bell((y+1.683f)/4.231f);
                z+=1.458f*Bell(x/1.291f)*Bell((y+3.316f)/.987f);
                z+=1.416f*Bell((u-1.312f)/.879f)*Bell((y+3.58f)/.687f);
                z-=.582f*Bell((u-.962f)/.471f)*Bell((y+3.943f)/.255f);
                z-=.21f*Bell(x/.266f)*Bell((y+5.177f)/.84f);
                float line=-6.791f+.133f*Bell((u-.848f)/.58f)-.021f*u;
                z+=Bell(x/2.576f)*(1.278f*Bell((y-line-.437f)/.529f)+1.194f*Bell((y-line+.54f)/.553f)-.564f*Bell((y-line)/.136f));
                z+=.863f*Bell(x/3.821f)*Bell((y+6.389f)/2.114f);
                return z;
            }
            static float Shell(float y)=>8.741f*Sqrt(Max(.0001f,1-Pow((y-1.117f)/14.326f,2)));
            static V Cast(float t,float y){
                float x=Sin(t)*Jaw(y);
                return new V(x,y,Cos(t)*Shell(y)+Profile(x,y)*SmoothStep(0,1,InverseLerp(.039f,.548f,Cos(t))));
            }
            static V On(float x,float y,float lift=.071f)=>Cast(Asin(Clamp(x/Jaw(y),-.998f,.998f)),y)+Z*lift;
            static void Feature(System.Func<float,V> point,float width,int c,int k,int parts=24){
                V a=point(0);
                for(int t=1;t<=parts;t++){
                    float u=t/(float)parts;
                    V b=point(u);
                    Tube(a,b,width*(.196f+.804f*Sin(PI*(t-1)/parts)),c,k,9,width*(.196f+.804f*Sin(PI*u)));
                    a=b;
                }
            }
            // Bake soft cavity shading into the cast at distances beyond Unity's
            // shadow cascades. The blank marble eyes sit behind both folded lids.
            static float Recess(float x,float y){
                float u=Abs(x);
                float orbit=Bell((u-3.396f)/2.229f);
                float arch=2.192f-.094f*Pow(u-3.3f,2);
                float cavity=.468f*orbit*Bell((y-arch+1.053f)/.924f);
                cavity+=.234f*Bell((u-1.47f)/.454f)*Bell((y+.4f)/1.971f);
                cavity+=.468f*Bell((u-1.033f)/1.144f)*Bell((y+4.226f)/.456f);
                cavity+=.383f*Bell(u/2.647f)*Bell((y+6.787f)/.221f);
                cavity+=.282f*Bell(u/2.666f)*Bell((y+8.055f)/.462f);
                cavity+=.24f*Bell((u-6.649f)/1.391f)*Bell((y+.487f)/5.116f);
                cavity+=.341f*SmoothStep(0,1,InverseLerp(3.62f-.069f*u*u,5.373f-.069f*u*u,y));
                return Clamp(cavity,.012f,.736f);
            }
            static void Monument(){
                CastGroup("liberty",true);
                const int n=176,m=157;
                for(int j=0;j<=m;j++)for(int i=0;i<=n;i++){
                    // Concentrate samples along the front and in the lower face.
                    float u=(2f*i/n-1),t=PI*(.533f*u+.467f*u*u*u),y=-13.196f+28.604f*j/m;
                    V a=Cast(t,y),dx=Cast(t+.003f,y)-Cast(t-.003f,y),dy=Cast(t,y+.016f)-Cast(t,y-.016f);
                    V normal=V.Cross(dx,dy).normalized;
                    Pt(a,normal,patina,oxide,-Recess(a.x,y));
                    int e=pts.Count-1;
                    if(i*j>0)Joint(e-n-2,e-n-1,e,e-1);
                }
                for(int s=-1;s<=1;s+=2){
                    for(int line=0;line<3;line++){
                        float dir=line;
                        Feature(t=>{
                            float x=1.329f+4.485f*t;
                            float y=.032f+.298f*t-.286f*Sin(PI*t);
                            if(dir==1)y+=1.117f*Sin(PI*t);
                            if(dir==2)y+=.043f-.376f*Sin(PI*t);
                            if(dir==0)y-=.123f*Sin(PI*t);
                            return On(x*s,y,.042f);
                        },line==0?.057f:line==1?.153f:.107f,line==0?0x5b8276:line==1?0x37504b:0x6a9682,oxide);
                    }
                    Feature(t=>On(s*(.533f+t*.949f),-3.849f-.102f*Sin(t*PI),.063f),.121f,0x243634,darkIron);
                    Feature(t=>On(s*t*2.946f,-6.791f+.133f*Bell((t*2.946f-.848f)/.58f)-.062f*t,.137f),.072f,0x364639,oxide);
                }
                Diadem(); Finish();
                Statue();Torch();Refinery();
            }
        }
    }
}
