using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Haifeng {
            // Edges of old painted iron, powder-coated channels and wooden
            // mounting boards stay independent of the atlas lettering.
            const int signMetal=223;
            static bool Hardware(int id,float width)=>id<=31||id==36||id==42||id==43||
                id==44||id==45||id==47||id==60||id==61&&width>.52f||id==62;

            static Color32 PrintData(V p,float w,float h,int b){
                V c=local.MultiplyPoint3x4(p);
                int seed=Abs(RoundToInt(117*c.x+317*c.y+475*c.z))%251;
                return new Color32((byte)Clamp(RoundToInt(w*18),1,255),
                     (byte)Clamp(RoundToInt(h*80),1,255),(byte)seed,(byte)(255*b));
            }
            static void HardwareAt(int id,V p,V n,V u,V v,float w,float h){
                if(!Hardware(id,w))return;
                float pitch=Clamp(Min(w,h)*.066f,.019f,.052f);
                int bays=w>3.4f?FloorToInt(w/1.32f+.5f):1;
                float radius=Clamp(Min(w,h)*.022f,.0065f,.015f);
                bool flag=id>=16&&id<=31;
                int edge=flag?0x655a45:id==8?0x754334:0x968c76;
                for(int j=0;j<=bays;j++)for(int s=-1;s<=1;s+=2){
                    V q=p+u*((w-2*pitch)*(j/(float)bays-.5f))+s*v*(h*.5f-pitch);
                    int col=(j+s+1+id)%3==0?0x7c4924:0x675849;
                    Tube(q-n*.003f,q+n*.0038f,radius*1.22f,col,signMetal,9,-1,true);
                    Tube(q+n*.0036f,q+n*.008f,radius*.724f,0x8f836f,rail,6,radius*.589f,true);
                    V slot=(u+v*.51f)*radius*.448f;
                    Tube(q+n*.0083f-slot,q+n*.0083f+slot,.0014f,tar,rail,4);
                }
                // Folded return and drip lip above the sign, with two short
                // metal corner patches on the oldest signs.
                if(w>1.1f&&id!=45)Box(p+v*(.5f*h+.012f)+n*.001f,
                    u*(w*.5f+.011f),v*.008f,n*.011f,edge,signMetal);
                if(id==22||id==8||id==17||id==3||id==9||id==4){
                    float a=Min(.117f,.17f*w),b=Min(.103f,h*.169f);
                    for(int s=-1;s<=1;s+=2){
                        V corner=p+u*s*(w*.5f+.006f)-v*(h*.5f+.005f)+n*.005f;
                        Box(corner-u*s*(a*.5f),u*(a*.5f),v*.009f,n*.006f,edge,signMetal);
                        Box(corner+v*(b*.5f),u*.008f,v*(.5f*b),n*.005f,edge,signMetal);
                    }
                }
            }

            // The single point-of-sale sheet is tacked to the timber jamb.
            // Three pins hold it flat. The free corner lifts towards the road.
            static void OrangePoster(V centre,float width){
                float height=width*1.5f;
                V paperPoint(float x,float y){
                    V p=centre-X*((x-.5f)*width)+Y*((y-.5f)*height+.004f*x);
                    return p+Z*(.0031f+.018f*Pow(1-y,8)*Pow(x,6)+.0018f*Sin(x*12)*Sin(PI*y));
                }
                void Pin(float x,float y){
                    V q=paperPoint(x,y);
                    Tube(q-Z*.0035f,q+Z*.0011f,.001f,tar,rail,6);
                    Tube(q+Z*.001f,q+Z*.0035f,.0056f,0xab9978,brass,12,.0047f,true);
                }
                Pin(.019f,.985f);Pin(.974f,.981f);Pin(.022f,.015f);
                var data=PrintData(centre,width,height,0);
                int start=pts.Count;
                const int cols=10,rows=15;
                for(int b=0;b<=rows;b++)for(int a=0;a<=cols;a++){
                    float x=a/(float)cols,y=b/(float)rows;
                    V dx=paperPoint(x+.001f,y)-paperPoint(x-.001f,y);
                    V dy=paperPoint(x,y+.001f)-paperPoint(x,y-.001f);
                    pts.Add(paperPoint(x,y));normals.Add(V.Cross(dy.normalized,dx.normalized).normalized);
                    ids.Add(new Vector2(396,x));
                    data.a=(byte)RoundToInt(y*255);
                    paint.Add(data);
                    int k=start+b*(cols+1)+a;
                    if(a>0&&b>0){Tri(k-cols-2,k,k-cols-1);Tri(k-cols-2,k-1,k);}
                }
            }

            // 500 ml PET. The front sleeve uses the matching part of the
            // printed pack shot, projected around the curved bottle.
            static void OrangeBottle(V p,float rotation){
                const int juice=0xf8a022,lid=0xee5619;
                void Ring(float y,float h,float a,float b,int c){
                    Tube(p+Y*y,p+Y*(y+h),a,c,224,18,b,true);
                }
                Ring(0,.012f,.030f,.033f,0xd88619);
                Ring(.012f,.031f,.033f,.032f,juice);
                Ring(.042f,.096f,.032f,.032f,0xff9c10);
                for(int i=0;i<3;i++){
                    float y=.138f+.009f*i;
                    Ring(y,.005f,.032f,.033f,juice);
                    Ring(y+.005f,.004f,.033f,.032f,0xf5a82e);
                }
                Ring(.165f,.013f,.032f,.028f,juice);
                Ring(.178f,.012f,.028f,.017f,0xffb735);
                Ring(.19f,.009f,.017f,.014f,0xf3d799);
                Ring(.197f,.002f,.018f,.018f,0xf3d6a1);
                Ring(.199f,.004f,.0155f,.0155f,lid);
                Ring(.204f,.015f,.0166f,.016f,lid);
                Sleeve(p+Y*.043f,rotation,.0326f,.093f,397);
            }

            // Both the bottle and the nearby tins use a curved printed label.
            static void Sleeve(V p,float rotation,float radius,float height,int kind){
                int start=pts.Count;
                const int segments=14;
                for(int i=0;i<=segments;i++){
                    float a=(i/(float)segments-.5f)*2.64f;
                    V n=Z*Cos(a+rotation)-X*Sin(a+rotation);
                    for(int j=0;j<2;j++){
                        pts.Add(p+n*radius+Y*(height*j));normals.Add(n);
                        ids.Add(new Vector2(kind,.5f+.515f*Sin(a)));
                        paint.Add(new Color32(255,255,255,(byte)(255*j)));
                    }
                    int e=start+i*2;
                    if(i>0){Tri(e-2,e+1,e);Tri(e-2,e-1,e+1);}
                }
            }
        }
    }
}
