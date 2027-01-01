using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            // Opening leaf above the sill. The black reveal stays behind it.
            static void OpenCasement(V p,float w,float h,int c,int count){
                int s=R()<.5f?1:-1;
                V hinge=p+X*(s*w*.5f)-Y*(h*.13f)+Z*.142f;
                float a=R(.65f,1.46f);
                V u=(-X*s*Cos(a)+Z*Sin(a))*(w/count*.48f);
                V n=V.Cross(u,Y).normalized*.019f;
                V v=Y*(h*.352f);
                PlainBox(hinge+u,u,v,n*.48f,0x394c48,paneGlass);
                for(int i=-1;i<=1;i+=2){
                    PlainBox(hinge+u+v*i,u,Y*.021f,n,c,wood);
                    PlainBox(hinge+u*(1+i),u.normalized*.021f,v,n,c,wood);
                }
                PlainBox(hinge+u,u,Y*.018f,n,c,wood);
            }

            // Backs of old curved canvas awnings have the same support ribs as the front.
            // A single double-sided fabric skin. Use the arc parameter for shading
            // so the grain continues round the lip instead of changing projection.
            static void SunBlind(V p,float w,float d,int c){
                const int count=12;
                V half=X*(w*.5f),last=p;
                Slab(p-Z*.052f,w+.036f,.084f,.161f,0x464d49,paint);
                int root=pts.Count;
                V Point(float a)=>p+Z*(d*Sin(a))-Y*(.086f*a+.333f*(1-Cos(a)));
                for(int j=0;j<=count;j++){
                    float a=j*PI/(2*count);
                    V current=Point(a);
                    V n=(Y*(d*Cos(a))+Z*(.086f+.333f*Sin(a))).normalized;
                    Pt(current-half,n,c,1019,a);
                    Pt(current+half,n,c,1019,a);
                    if(j>0){
                        int t=root+2*j;
                        Tri(t-2,t,t+1);Tri(t-2,t+1,t-1);
                    }
                    last=current;
                }
                // Rolled front edge, ribs, and the two side cheeks. Each bracket
                // is tucked into the wall or into the balcony post at its heel.
                Slab(last-Y*.057f,w,.117f,.021f,Tone(c,.81f),1044);
                Slab(last-Y*.115f,w+.032f,.021f,.032f,0x9e9f94,paint);
                for(int s=-1;s<=1;s++){
                    V off=(half-X*.013f)*s;
                    V back=p+off-Y*.472f;
                    for(int j=0;j<count;j++){
                        V a=Point(PI*.5f*j/count)+off;
                        V b=Point(PI*.5f*(j+1)/count)+off;
                        Tube(a,b,.015f,0x7c8886,paint,6);
                        if(s!=0)Face(back,a,b,Tone(c,.786f),1044);
                    }
                    if(s==0)continue;
                    Slab(back-Z*.063f,.043f,.963f,.129f,0x5d605a,steel);
                    Beam(back,last+off,.03f,0x76786e);
                    Beam(back-Y*.426f,last+off-Y*.081f,.023f,pipe);
                }
            }

            // Cloth hanging from two pegs. Pinch the top and give each hem a different weight.
            static void Wash(V a,V u,float w,float h,int c,bool shirt){
                V n=V.Cross(u,Y);
                float phase=R(0,tau);
                V Point(float x,float y){
                    float flare=shirt?(y<.12f?.59f:y<.39f?1.55f:1):1;
                    float dz=.038f*Sin(19*x+phase+y*.67f)+.042f*y*y;
                    return a+u*(x*w*flare)-Y*(y*h+.024f*Sin(x*8+phase)*y+.023f*(1-Abs(2*x)))+n*dz;
                }
                float[] seams={0,.17f,.36f,.39f,1};
                for(int i=0;i<7;i++){
                    float x=i/7f-.5f,t=(i+1)/7f-.5f;
                    for(int j=0;j<4;j++){
                        V q=Point(x,seams[j]),r=Point(t,seams[j]),b=Point(t,seams[j+1]),d=Point(x,seams[j+1]);
                        int shade=Tone(c,.78f+j*.06f);
                        Quad(q,r,b,d,shade,1044);
                    }
                }
                for(int s=-1;s<=1;s+=2)Slab(a+u*(w*.272f*s),.034f,.103f,.063f,0xa7835a,wood);
            }

            static void BalconyWash(V p,float w){
                int n=Clamp(FloorToInt(w/.61f),2,5);
                for(int i=0;i<n;i++){
                    V a=p+X*((i-(n-1)*.5f)*.57f);
                    Wash(a,X,R(.365f,.45f),R(.564f,1.08f),Pick(0xa18e89,0x324356,0xc1b8a5,0x643b34,0x504843,0x547582),i%3!=0);
                }
            }

            // Mortared stone courses, radial voussoirs and a recessed plank gate.
            static void StoneGate(V p,float width){
                float r=.864f,wall=width*.5f;
                V centre=p+Y*1.59f;
                for(int s=-1;s<=1;s+=2){
                    Slab(p+X*(wall+r)*.5f*s+Y*1.203f,wall-r,2.502f,.508f,0x807768,1041);
                    for(int j=0;j<5;j++)
                        Slab(p+X*(r+.128f)*s+Y*(.154f+.318f*j)+Z*.211f,.27f,.312f,.189f,0x9b917a,step,.016f);
                }
                Slab(centre+Y*1.344f,width,.96f,.508f,0x807768,1041);
                for(int i=0;i<17;i++){
                    float a=i*PI/17,b=(i+1)*PI/17;
                    V u=X*Cos(a)+Y*Sin(a),v=X*Cos(b)+Y*Sin(b);
                    V l=centre+u*r,m=centre+v*r;
                    V z=Z*.254f;
                    Quad(l+z,l+z+Y*(r-u.y*r),m+z+Y*(r-v.y*r),m+z,0x807768,1041,Z);
                    Quad(l-z,l+z,m+z,m-z,0x574e46,rough);
                    V k=(u+v).normalized;
                    PlainBox(centre+k*(r+.127f)+Z*.226f,k*.142f,(v-u)*.479f,Z*.105f,Tone(0xb7ac95,R(.78f,.96f)),step);
                }
                Slab(p+Y*1.23f-Z*.173f,1.789f,2.504f,.074f,ink,wood);
                for(int j=-5;j<=5;j++){
                    float h=1.577f+Sqrt(r*r-Pow(j*.158f,2));
                    Slab(p+X*(j*.158f)+Y*(h*.5f)-Z*.092f,.152f,h,.082f,Tone(frame,R(.77f,1.24f)),wood);
                }
                for(int j=0;j<3;j++)
                    Slab(p+Y*(.278f+j*.684f),1.698f,.083f,.13f,0x484237,wood);
                Slab(p+Y*1.04f,.235f,.286f,.128f,pipe,steel);
                Ring(p+Y*.987f+Z*.095f,X*.062f,Y*.077f,.012f,old,steel,12);
            }
        }
    }
}
