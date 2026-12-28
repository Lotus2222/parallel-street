using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Shambhala {
            // Modelling axes in the hall: positive Z faces the road, positive X is the
            // figure's right. All profiles below are in metres, relative to the seat.
            const int giltSkin=629,robes=630,bronze=631,lapis=632,haloMetal=633,enamel=634,
                      streamer=635,wing=636,bronzeBell=637,clapper=638,burnt=639;
            const int leafGold=0xfcc264,agedGold=0xbb7733,robeRed=0xb43d1b,seal=0x4a1e1b;
            static float BellCurve(float t)=>Exp(-t*t);
            static float Bulge(float x,float y,float cx,float cy,float rx,float ry)=>
                BellCurve((x-cx)/rx)*BellCurve((y-cy)/ry);
            static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
            // Cubic meridian, equally spaced samples. Clamp the end tangents.
            static float Curve(float t,float[] values){
                float u=Clamp01(t)*(values.Length-1);int i=Min(FloorToInt(u),values.Length-2);
                u-=i;
                float a=values[Max(0,i-1)],b=values[i],c=values[i+1],d=values[Min(i+2,values.Length-1)];
                return b+.5f*u*(c-a+u*(2*a-5*b+4*c-d+u*(-a+3*b-3*c+d)));
            }
            // A parametric surface with finite-difference normals, preserving the
            // modelling detail on the lids, lips, fluted petals and edges of the robe.
            static void Skin(int slices,int rows,System.Func<float,float,V> sample,int c,int k,
                             System.Func<float,float,float> shade=null,bool wrap=false){
                int start=pts.Count,stride=slices+1;
                for(int j=0;j<=rows;j++)for(int i=0;i<=slices;i++){
                    float u=(float)i/slices,v=(float)j/rows;
                    Pt(sample(u,v),Y,shade==null?c:Tone(c,shade(u,v)),k);
                    int q=pts.Count-1;
                    if(i*j!=0)Joint(q-stride-1,q-stride,q,q-1);
                }
                for(int j=0;j<=rows;j++)for(int i=0;i<=slices;i++){
                    int q=start+j*stride+i;
                    int lo=i==0?(wrap?slices-1:0):-1,hi=i==slices?(wrap?1-slices:0):1;
                    V u=pts[q+hi]-pts[q+lo],v=pts[q+(j<rows?stride:0)]-pts[q-(j>0?stride:0)];
                    V n=V.Cross(u,v).normalized;
                    normals[q]=n==V.zero?Y:n;
                }
            }
            static V Spline(V a,V b,V c,V d,float t){
                float u=1-t;
                return u*u*u*a+3*t*u*u*b+3*t*t*u*c+t*t*t*d;
            }
            static void Fillet(System.Func<float,V> arc,float r0,float r1,int c,int k,int steps=16,int sides=7,float swell=0){
                // Transport the frame along the curve so a vertical turn doesn't twist a finger.
                V normal=V.zero;
                for(int j=0;j<=steps;j++){
                    float t=(float)j/steps;
                    V p=arc(t),d=(arc(Min(1,t+.002f))-arc(Max(0,t-.002f))).normalized;
                    if(j==0)normal=V.Cross(d,Abs(d.z)>.91f?Y:Z).normalized;
                    V v=V.Cross(d,normal).normalized;
                    normal=V.Cross(v,d).normalized;
                    float r=Lerp(r0,r1,t)+swell*Sin(PI*t);
                    for(int i=0;i<=sides;i++){
                        V axis=normal*Cos(i*tau/sides)+v*Sin(i*tau/sides);
                        Pt(p+r*axis,axis,c,k);
                        int first=pts.Count-1;
                        if(i*j!=0)Joint(first-sides-2,first-sides-1,first,first-1);
                    }
                }
            }
            static void Likeness(V centre){
                Quaternion inclination=Quaternion.Euler(11.2f,0,0);
                V Head(float x,float y,float z)=>centre+inclination*At(x,y,z);
                float[] widths={.011f,.141f,.207f,.255f,.283f,.296f,.298f,.296f,.282f,.247f,.168f,.014f};
                float[] depths={.022f,.145f,.219f,.264f,.285f,.29f,.299f,.299f,.284f,.243f,.151f,.013f};
                float[] centres={.15f,.102f,.057f,.022f,.003f,-.005f,-.015f,-.023f,-.03f,-.027f,-.023f,-.019f};
                float Slice(float y)=>(y+.36f)/.756f;
                float EyeLine(float t)=>-.016f-.024f*Sin(PI*t)+.017f*t;
                float Sculpt(float x,float y){
                    x=Abs(x);
                    float t=Clamp01((x-.047f)/.157f);
                    float eye=EyeLine(t);
                    float e=Bulge(x,y,.129f,.002f,.111f,.072f);
                    float lid=Bulge(x,y,.127f,eye+.016f,.081f,.025f);
                    float cheek=Bulge(x,y,.164f,-.088f,.102f,.084f);
                    float brow=Bulge(x,y,.119f,.079f+.018f*Sin(t*PI),.121f,.043f);
                    float jaw=Bulge(x,y,0,-.276f,.116f,.062f);
                    float z=.019f*cheek+.012f*brow-.027f*e+.024f*lid+.018f*jaw;
                    z+=.061f*Bulge(x,y,0,-.036f,.036f,.123f)+.074f*Bulge(x,y,0,-.111f,.041f,.036f);
                    z+=.035f*Bulge(x,y,.043f,-.123f,.024f,.021f)-.017f*Bulge(x,y,.033f,-.14f,.016f,.009f);
                    float lips=-.203f+.014f*Pow(Clamp01(x/.09f),2);
                    z+=.012f*Bulge(x,y,0,-.178f,.097f,.066f);
                    z+=.018f*Bulge(x,y,.023f,lips+.012f,.05f,.012f)+.019f*Bulge(x,y,0,lips-.013f,.059f,.013f);
                    z-=.008f*Bulge(x,y,.088f,-.186f,.014f,.018f);
                    return z;
                }
                float SurfaceZ(float x,float y){
                    float t=Slice(y),a=x/Max(.001f,Curve(t,widths));
                    return Curve(t,centres)+Curve(t,depths)*Sqrt(Max(0,1-a*a))+Sculpt(x,y);
                }
                V Front(float x,float y,float amount=0)=>Head(x,y,SurfaceZ(x,y)+amount);
                V FacePoint(float u,float t){
                    float a=(u-.5f)*tau,x=Curve(t,widths)*Sin(a),y=-.36f+t*.756f;
                    return Head(x,y,Curve(t,centres)+Cos(a)*Curve(t,depths)+Sculpt(x,y)*Ease(.13f,.56f,Cos(a)));
                }
                float Occlusion(float u,float t){
                    float x=Abs(Curve(t,widths)*Sin((u-.5f)*tau)),y=-.36f+t*.756f;
                    return .968f-.215f*Bulge(x,y,.116f,.014f,.108f,.043f)-.187f*Bulge(x,y,0,-.14f,.077f,.014f)
                           -.15f*Ease(.18f,.29f,y)-.183f*Ease(-.262f,-.36f,y);
                }
                Skin(144,121,FacePoint,leafGold,giltSkin,Occlusion,true);
                for(int s=-1;s<=1;s+=2){
                    // Tapered dark lines sit on the actual eyelid instead of crossing its chord.
                    Fillet(t=>Front(s*(.048f+.156f*t),EyeLine(t),.0023f),.0019f,.0007f,0x331916,enamel,34,6,.0049f);
                    Fillet(t=>Front(s*(.056f+.141f*t),EyeLine(t)+.027f*Sin(t*PI),.0014f),.0007f,.0008f,0x99522b,enamel,29,5,.0014f);
                    Fillet(t=>Front(s*(.029f+.206f*t),.054f+.047f*Sin(PI*Pow(t,.88f))-.014f*t,.0021f),.0062f,.0008f,0x4a2417,enamel,37,7,.0032f);
                    Fillet(t=>Front(s*(.017f+.033f*t),-.14f+.005f*Sin(t*PI),.002f),.002f,.0014f,0x702a16,enamel,13,5,.002f);
                    V Ear(float u,float v){
                        float a=tau*u,y=.015f+.123f*Cos(a)*v-.149f*Pow(Max(0,-Cos(a)*v),2);
                        float x=.306f+.059f*Sin(a)*v+.019f*Cos(a)*v;
                        return Head(s*x,y,.002f+.039f*BellCurve((v-.83f)/.196f)+.021f*v-.036f*(y+.052f));
                    }
                    Skin(39,11,Ear,leafGold,giltSkin,(u,v)=>.64f+.37f*v,true);
                    Fillet(t=>Ear(t,.523f)+Z*.011f,.005f,.009f,agedGold,giltSkin,34);
                    Ovoid(Head(s*.286f,-.17f,.017f),At(.043f,.095f,.046f),agedGold,giltSkin,16,10);
                }
                Skin(38,12,(u,v)=>{
                    float x=(u-.5f)*.174f,m=x/.087f;
                    float y=-.203f+.014f*m*m+(v-.5f)*(.036f*(1-m*m)+.006f*BellCurve((Abs(m)-.29f)/.23f));
                    return Front(x,y,.002f);
                },0xac4928,enamel,(u,v)=>.793f+.27f*v);
                Fillet(t=>Front((t-.5f)*.176f,-.203f+.014f*Pow(2*t-1,2),.0043f),.001f,.001f,0x541914,enamel,32,6,.002f);
                Ovoid(Front(0,.109f,.004f),At(.017f,.017f,.01f),0xffe5a5,haloMetal);
                Ovoid(Front(0,.109f,.014f),At(.009f,.01f,.005f),0xfff1c4,foil,12,6);
                // Low scalloped hairline, tight coiled locks and a raised crown.
                V Cap(float u,float v){
                    float a=u*tau,b=Lerp(-.483f+.651f*Cos(a)+.081f*Cos(2*a)-.139f*BellCurve(Sin(a)/.25f),1.566f,v);
                    return Head(.319f*Sin(a)*Cos(b),.158f+.269f*Sin(b),-.032f+.317f*Cos(a)*Cos(b));
                }
                Skin(66,21,Cap,0x172137,lapis,null,true);
                for(int j=0;j<9;j++){
                    int n=RoundToInt(Lerp(34,9,Pow(j/8f,1.84f)));
                    for(int i=0;i<n;i++){
                        float t=(i+.5f*(j%2))/n;
                        V p=Cap(t,j/9f);
                        Ovoid(p,At(.033f,.033f,.034f),0x20233a,lapis,9,6);
                    }
                }
                V knot=Head(0,.431f,-.035f);
                Ovoid(knot,At(.143f,.147f,.143f),0x20223a,lapis,23,12);
                for(int i=0;i<55;i++){
                    float y=i/55f;
                    Ovoid(knot+Y*.145f*y+Polar(i*2.4f)*(.143f*Sqrt(1-y*y)),At(.031f,.029f,.031f),0x21263c,lapis,8,5);
                }
                Ovoid(knot+Y*.174f,At(.038f,.041f,.038f),0xffc552,haloMetal);
            }
        }
    }
}
