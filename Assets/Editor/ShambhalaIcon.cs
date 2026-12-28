using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Shambhala {
            static void LotusSeat(V seat){
                float[] profile={.89f,1.033f,1.08f,1.143f,1.087f,1.015f,.969f,.996f,1.067f,1.14f,1.091f,.98f};
                Skin(100,37,(u,t)=>{
                    float r=Curve(t,profile);
                    return seat+At(r*Sin(tau*u),-.741f+.849f*t,.633f*r*Cos(tau*u));
                },0x8a3921,bronze,null,true);
                for(int i=0;i<32;i++){
                    float phi=tau*i/32;
                    for(int row=-1;row<=1;row+=2){
                        V Petal(float u,float t){
                            float s=2*u-1;
                            float a=phi+.098f*s*(1-.92f*t*t);
                            float r=.971f+.176f*Sin(t*PI*.76f)+.069f*Sin(PI*t)*(1-s*s);
                            return seat+At(r*Sin(a),-.317f+row*(.062f+t*.315f),.635f*r*Cos(a));
                        }
                        Skin(9,9,Petal,row>0?0xe79942:0xc57a36,haloMetal,(u,t)=>.622f+.37f*Sin(u*PI));
                        Fillet(t=>Petal(.5f,t),.007f,.002f,leafGold,haloMetal,9,5);
                    }
                }
                foreach(float y in new[]{-.724f,-.37f,-.296f,.054f}){
                    float r=y<-.67f?1.06f:y>0?1.093f:1.026f;
                    Fillet(t=>seat+At(r*Cos(t*tau),y,r*.638f*Sin(t*tau)),.021f,.021f,agedGold,haloMetal,76,9);
                }
            }
            static void Nimbus(V p){
                // Recessed, gilt and enamelled rings behind the head. The outer flames
                // have a twisted ridge down the centre, so their edges catch side light.
                void Ring(float r,float z,float w,int c){
                    Fillet(t=>p+At(r*Cos(t*tau),r*Sin(t*tau),z),w,w,c,haloMetal,92,8);
                }
                Tube(p-Z*.064f,p,.824f,0x5c211b,enamel,84,-1,true);
                Tube(p,p+Z*.024f,.69f,0x164746,enamel,84,-1,true);
                Tube(p+Z*.022f,p+Z*.036f,.598f,0x892512,enamel,84,-1,true);
                Ring(.827f,.017f,.029f,agedGold);Ring(.784f,.022f,.012f,leafGold);
                Ring(.694f,.034f,.021f,leafGold);Ring(.651f,.039f,.009f,agedGold);Ring(.594f,.048f,.017f,leafGold);
                for(int j=0;j<60;j++){
                    float a=tau*j/60;
                    V v=X*Cos(a)+Y*Sin(a),w=V.Cross(Z,v);
                    V b=p+v*.742f+Z*.034f;
                    Ovoid(b,At(.02f,.02f,.011f),j%3==0?0x2b8d7a:0xffc85e,haloMetal,9,5);
                    if(j%2==1)continue;
                    float l=.19f+.082f*Sin(a*2+.5f);
                    if(v.y>.56f)l*=.53f;
                    Skin(7,10,(u,t)=>{
                        float f=u*2-1;
                        return p+v*(.813f+t*l)+w*(.089f*f*Pow(1-t,.65f)+.045f*Sin(t*5.72f)*t)+
                            Z*(.024f+.063f*Sin(PI*t)*(.97f-f*f));
                    },0xe49339,haloMetal,(u,t)=>.73f+.26f*Sin(PI*u));
                }
            }
            static void Seated(V seat){
                LotusSeat(seat);
                V face=seat+At(0,1.714f,.027f);
                Nimbus(face-Z*.569f-Y*.07f);
                Likeness(face);
                float[] widths={.584f,.55f,.462f,.431f,.462f,.517f,.572f,.59f,.501f,.244f,.183f,.161f};
                float[] lengths={.337f,.371f,.354f,.3f,.308f,.34f,.348f,.287f,.218f,.181f,.189f,.183f};
                V Body(float a,float y,float offset){
                    float t=InverseLerp(.084f,1.548f,y);
                    return seat+At((Curve(t,widths)+offset)*Sin(a),y,(Curve(t,lengths)+offset)*Cos(a)-.006f);
                }
                Skin(64,48,(u,v)=>Body(tau*u,.085f+1.458f*v,0),leafGold,giltSkin,
                    (u,v)=>.798f+.186f*Sin(PI*v)-.19f*Ease(.847f,.98f,v),true);
                for(int n=0;n<3;n++){
                    float y=1.31f+n*.046f;
                    Fillet(t=>Body(-1.41f+t*2.82f,y-.019f*Sin(t*PI),.002f),.007f,.007f,0xc88236,giltSkin,22,5);
                }
                // One shoulder lies bare. The seam traverses the chest, with slack
                // increasing towards the lap and a narrow doubled gilt selvedge.
                V Pleat(float u,float v){
                    float a=(u-.5f)*PI*1.281f;
                    float top=.877f-.334f*Sin(a*.966f)-.051f*Sin(2*a+.314f);
                    float y=Lerp(.227f,top,v);
                    float f=v*5.22f+.47f*Sin(.917f*a+2.84f*v)+.48f*a;
                    float h=.027f+.021f*Cos(f*tau)+.008f*Cos(2*f*tau+.32f);
                    return Body(a,y,.011f+h*(1-.391f*Ease(1.031f,1.303f,y)));
                }
                Skin(87,76,Pleat,0xc4481f,robes,(u,v)=>.623f+.314f*v);
                foreach(float v in new[]{.959f,1f})
                    Fillet(t=>Pleat(t,v)+Z*.009f,.01f,.011f,leafGold,haloMetal,61,7);
                for(int s=-1;s<=1;s+=2){
                    // Lower legs lie diagonally across the opposite thigh.
                    V knee=seat+At(.891f*s,.248f,.201f);
                    Ovoid(knee,At(.333f,.226f,.409f),robeRed,robes,32,14);
                    Ovoid(seat+At(.49f*s,.213f,.021f),At(.624f,.262f,.42f),robeRed,robes,32,14);
                    V Ankle(float t)=>Spline(knee,seat+At(.671f*s,.171f,.66f),
                        seat+At(.116f*s,.25f,.635f+.115f*s),seat+At(-.376f*s,.421f+.052f*s,.437f),t);
                    Fillet(Ankle,.227f,.109f,0xbf4018,robes,36,24,.032f);
                    for(int j=0;j<3;j++){
                        int row=j;
                        Fillet(t=>Ankle(t)+Z*(Lerp(.217f,.106f,t)+.035f*Sin(t*PI))+
                            Y*(row-1)*.037f,.011f,.007f,j==0?0xf5b356:0x963016,j==0?haloMetal:robes,32,6);
                    }
                    V foot=Ankle(1);
                    Ovoid(foot,At(.193f,.089f,.117f),0xdf893c,giltSkin,21,9);
                    for(int i=0;i<5;i++){
                        V a=foot-X*s*(.144f-i*.012f)+Z*(.072f-i*.036f)+Y*.027f;
                        Ovoid(a,At(.064f-i*.004f,.027f-.001f*i,.022f),0xef9b3b,giltSkin,10,6);
                    }
                    V shoulder=seat+At(s*.489f,1.064f,-.011f);
                    V elbow=seat+At(s*.682f,.713f,.166f);
                    V wrist=seat+(s>0?At(.826f,.479f,.587f):At(-.202f,.598f,.506f));
                    V end=wrist+(s>0?At(.012f,-.087f,.036f):At(.083f,.009f,.009f));
                    V mid=s>0?At(.039f,-.093f,.117f):At(.073f,-.081f,.115f);
                    V Path(float t)=>t<.5f?Spline(shoulder-X*s*.176f+Y*.009f,shoulder+At(.184f*s,.033f,-.016f),elbow-mid,elbow,t*2)
                        :Spline(elbow,elbow+mid,end+(s>0?At(-.02f,.206f,-.078f):At(-.266f,.013f,-.007f)),end,2*t-1);
                    float[] section={.121f,.161f,.159f,.139f,.127f,.118f,.125f,.113f,.089f,.069f,.054f};
                    Skin(29,54,(u,v)=>{
                        float t=s<0?.44f+.56f*v:v;
                        V d=(Path(Min(1,t+.004f))-Path(Max(0,t-.004f))).normalized;
                        V normal=V.Cross(d,s>0?X:Y).normalized;
                        V b=V.Cross(d,normal);
                        return Path(t)+Curve(t,section)*(normal*Cos(tau*u)+b*Sin(tau*u));
                    },leafGold,giltSkin,(u,v)=>.822f+.16f*Sin(v*PI),true);
                    if(s<0){
                        V Sleeve(float u,float t){
                            float a=-1.16f+u*4.51f,r=.188f+.047f*t+.016f*Sin(u*37+t*5);
                            V q=V.Lerp(shoulder,elbow,t)+At(-r*Sin(a),.127f*(1-t)-.119f*t,r*Cos(a));
                            return q+Y*(.069f*Sin(a)*Sin(t*PI));
                        }
                        Ovoid(shoulder+Y*.013f,At(.182f,.157f,.171f),robeRed,robes,24,14);
                        Ovoid(V.Lerp(shoulder,elbow,.59f),At(.192f,.259f,.173f),robeRed,robes,24,14);
                        Skin(47,32,Sleeve,0xb23d19,robes);
                        Fillet(t=>Sleeve(t,.94f),.009f,.009f,agedGold,haloMetal,48);
                        Fillet(t=>Sleeve(t,.853f),.006f,.006f,agedGold,haloMetal,48);
                    }
                    Hands(wrist,s>0);
                }
            }
            static void Hands(V wrist,bool earth){
                V d=earth?At(.091f,-.925f,.34f).normalized:At(.981f,.027f,.096f).normalized;
                V w=earth?X:Z;
                V n=V.Cross(d,w).normalized*(earth?1:-1);
                V centre=wrist+d*.083f;
                Skin(32,17,(u,v)=>{
                    float a=u*tau,r=Pow(Max(.0001f,Sin(v*PI)),.473f);
                    return centre+d*(v-.5f)*.235f+r*(w*.088f*Sin(a)+n*.056f*Cos(a));
                },leafGold,giltSkin,null,true);
                for(int i=0;i<4;i++){
                    V a=centre+d*.054f+(i-1.5f)*.037f*w;
                    V b=a+d*(i==1?.197f:i==3?.136f:.176f)+w*(i-1.5f)*.01f+(earth?-.026f:.039f)*n;
                    Fillet(t=>Spline(a,a+d*.071f+n*.019f,b-d*.043f+(earth?.023f:-.031f)*n,b,t),
                        .0234f,.0158f,leafGold,giltSkin,14,9);
                    Ovoid(b,At(.016f,.016f,.016f),leafGold,giltSkin,9,6);
                }
                V thumb=centre-w*.056f-d*.035f,tip=centre+d*.111f-w*.113f+.049f*n;
                Fillet(t=>Spline(thumb,thumb-w*.079f,tip-d*.076f+n*.027f,tip,t),.038f,.019f,0xfcb358,giltSkin);
                Ovoid(tip,At(.022f,.021f,.022f),leafGold,giltSkin,9,6);
                if(!earth){
                    // Small metal alms bowl in the upturned palm.
                    V p=centre+Y*.051f+X*.048f;
                    Skin(36,13,(u,t)=>p+Polar(u*tau)*(.077f+.066f*Sin(t*2.333f))+t*.126f*Y,0x56382a,bronze,null,true);
                    Fillet(t=>p+Polar(t*tau)*.129f+Y*.126f,.01f,.01f,leafGold,brass,38,6);
                }
            }
        }
    }
}
