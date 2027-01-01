using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Arles {
        // A folded blade with a pale, off-centre ridge. The two edges
        // turn independently so the contour works even in profile.
        static void GardenBlade(V root,V mid,V tip,V across,V curl,int color,int kind){
            V m=mid+curl,b=V.Lerp(mid,tip,.55f)+curl*.78f;
            V l=mid-across,r=mid+across;
            V u=b-across*.54f-curl*.65f,v=b+across*.66f-curl*.36f;
            Face(root,l,m,Tone(color,.76f),kind);
            Face(root,m,r,Tone(color,.94f),kind);
            Quad(l,u,b,m,color,kind);
            Quad(m,b,v,r,Tone(color,1.16f),kind);
            Face(u,tip,b,Tone(color,1.08f),kind);
            Face(b,tip,v,Tone(color,1.28f),kind);
        }

        // The axis points out of the seed disk. Both whorls attach to
        // the green receptacle behind the disk, at different depths.
        static void SunHead(V center,V normal,float radius){
            V n=normal.normalized;
            V x=V.Cross(n,Abs(n.z)>.9f?X:Z).normalized,y=V.Cross(n,x);
            V Axis(float a)=>x*Cos(a)+y*Sin(a);
            V P(float t)=>center+n*(radius*t);
            float disk=radius*R(.365f,.435f);
            Tube(P(-.284f),P(-.051f),radius*.069f,0x356233,Leaf,16,disk);
            Tube(P(-.051f),P(.074f),disk,0x74341a,Petal,16,disk*1.04f);
            Tube(P(.074f),P(.149f),disk*1.04f,0xad5319,Petal,16,disk*.889f);
            Tube(P(.149f),P(.165f),disk*.889f,0x643124,Petal,16,disk*.615f);
            int heart=Pick(0x3a1b2b,0x58231b,0x60311f);
            for(int i=0;i<16;i++){
                float a=i*PI/8;
                Face(P(.183f),P(.165f)+Axis(a)*disk*.615f,P(.165f)+Axis(a+PI/8)*disk*.615f,heart,Petal);
                if(i%2==0)Face(P(-.213f),P(-.106f)+Axis(a+.32f)*radius*.538f,
                    P(-.072f)+Axis(a)*radius*.377f,0x527232,Leaf);
            }
            int gold=Pick(0xffb41a,0xffce25,0xffd432,0xf59b12);
            for(int layer=0;layer<2;layer++){
                int count=layer==0?14:19;
                for(int j=0;j<count;j++){
                    float a=(j+R(-.135f,.135f)+layer*.42f)*2*PI/count;
                    V outwards=Axis(a)*radius,tangent=Axis(a+PI*.5f)*radius;
                    bool rear=layer==0;
                    V stem=P(rear?-.044f:.016f)+outwards*.307f;
                    V mid=P(rear?-.072f:.038f)+outwards*R(.546f,.69f)+tangent*R(-.044f,.044f);
                    V tip=P(rear?R(-.317f,-.054f):R(-.051f,.268f))
                        +outwards*(rear?R(.74f,.979f):R(.846f,1.055f))+tangent*R(-.126f,.115f);
                    int c=rear?Pick(0xe97509,0xf3980d,0xffbc12):Shade(gold,.109f);
                    GardenBlade(stem,mid,tip,tangent*R(.079f,.129f),n*radius*R(.045f,.081f),c,Petal);
                }
            }
            // Raised triangular dabs follow a golden-angle seed spiral.
            for(int j=0;j<49;j++){
                float a=2.399963f*j,t=.963f*Sqrt((j+.5f)/49f);
                V q=P(.182f-.038f*t*t)+Axis(a)*disk*t;
                V u=Axis(a)*(.045f*radius),v=Axis(a+PI*.5f)*(.031f*radius);
                int c=t>.77f?0xffbf25:t>.42f?0xca671a:0x884227;
                V l=q-u-n*.029f*radius,r=q+u-n*.038f*radius,w=q+n*.045f*radius;
                Face(l,q-v,w,Tone(c,.76f),Petal);
                Face(q-v,r,w,c,Petal);
                Face(r,q+v,w,Tone(c,1.15f),Petal);
                Face(q+v,l,w,c,Petal);
            }
        }

        static void GardenJug(V p,float h){
            bool blue=R()<.55f;
            int glaze=blue?0x28499a:0xca5423;
            int stripe=blue?0x40b4b2:0xf9a52d;
            const int rim=0xffd673,shadow=0x191836,panels=16;
            V Ring(float angle,float level,float r)=>p+(Y*level+Rad(angle)*r)*h;
            for(int j=0;j<panels;j++){
                float a=j*(2*PI/panels),b=(j+1)*(2*PI/panels);
                int enamel=Shade(glaze,.148f);
                V u=Ring(a,0,.078f),v=Ring(b,0,.078f);
                void Band(float y,float radius,int c){
                    V i=Ring(a,y,radius),k=Ring(b,y,radius);
                    Quad(u,i,k,v,c,Ceramic);
                    u=i;v=k;
                }
                Band(.018f,.084f,shadow);
                Band(.027f,.082f,rim);
                Band(.091f,.118f,enamel);
                Band(.14f,.13f,enamel);
                Band(.15f,.13f,stripe);
                // Slip-painted chevrons are part of the vessel wall.
                V high=Ring(a,.214f,.126f),next=Ring(b,.214f,.126f);
                int motif=j%2==0?rim:stripe;
                V dip=Ring(a,(j%2==0?.159f:.192f),.13f),rise=Ring(b,(j%2==0?.192f:.159f),.13f);
                Quad(u,dip,rise,v,enamel,Ceramic);
                Quad(dip,dip+Y*h*.014f,rise+Y*h*.014f,rise,motif,Ceramic);
                Quad(dip+Y*h*.014f,high,next,rise+Y*h*.014f,enamel,Ceramic);
                u=high;v=next;
                Band(.222f,.124f,rim);
                Band(.269f,.101f,enamel);
                Band(.308f,.066f,Tone(enamel,1.21f));
                Band(.349f,.068f,enamel);
                Band(.355f,.079f,shadow);
                Band(.374f,.081f,stripe);
                Band(.381f,.062f,rim);
                Band(.344f,.058f,shadow);
                Face(p+Y*(.344f*h),v,u,0x16162e,Ink);
            }
        }

        // Local metres. The vase sits at p and the foremost bloom faces
        // Rad(faceAngle). Stagger stems so small heads sit in front.
        static void Sunflowers(V p,int count,float h,float faceAngle){
            GardenJug(p,h);
            V front=Rad(faceAngle),side=V.Cross(Y,front);
            void Stem(int index,float x,float y,float depth,float radius){
                if(index>=count)return;
                V n=(front+Y*R(-.12f,.385f)+side*(x*1.61f+R(-.18f,.18f))).normalized;
                V c=p+h*(Y*y+front*depth+side*(x+R(-.012f,.012f)));
                V top=c-n*(h*radius*.26f),basePoint=p+h*(Y*.34f+side*x*.094f+front*depth*.098f);
                V knee=V.Lerp(basePoint,top,.585f)+h*(Y*.043f-front*.022f);
                int green=Pick(0x4f7832,0x78932e,0x57783b);
                Tube(basePoint,knee,h*.009f,green,Leaf,5,h*.007f);
                Tube(knee,top,h*.007f,green,Leaf,5,h*.009f);
                for(int j=0;j<(index==0?3:2);j++){
                    V start=V.Lerp(basePoint,knee,.342f+.31f*j);
                    V d=(side*((j+index)%2==0?1:-1)+front*R(-.69f,.83f)).normalized;
                    float size=h*R(.108f,.212f);
                    V mid=start+size*(d*.486f+Y*.176f);
                    V tip=start+size*(d-Y*R(.02f,.569f));
                    GardenBlade(start,mid,tip,V.Cross(Y,d)*size*.256f,Y*size*.136f,
                        Pick(0x549140,0x278054,0x6d9a36,0x337750),Leaf);
                }
                SunHead(c,n,radius*h);
            }
            Stem(0,-.012f,.849f,-.033f,.149f);
            Stem(1,-.246f,.697f,.004f,.118f);
            Stem(2,.238f,.748f,.051f,.119f);
            Stem(3,.011f,.594f,.164f,.11f);
            Stem(4,-.176f,.505f,.108f,.083f);
            Stem(5,.237f,.524f,.128f,.091f);
        }

        // Each branch is a tapering, fluted solid. Ridges spiral towards
        // the tip and carry the same colour all the way up the branch.
        static void Cypress(V p,float height,float radius,bool near){
            Tube(p-Y*.066f,p+Y*(height*.41f),radius*.172f,0x28202b,Wood,near?9:5,radius*.081f);
            V lean=Rad(R(0,2*PI)),bend=V.Cross(lean,Y);
            void Spire(V foot,V tip,V bow,float r,int flutes,int steps){
                float phase=R(0,2*PI);
                int first=pts.Count;
                for(int j=0;j<=steps;j++){
                    float t=j/(float)steps;
                    V center=V.Lerp(foot,tip,t)+bow*(Sin(t*PI)+.52f*Sin(t*PI*3));
                    float width=r*Pow(Max(0,Sin(PI*Pow(t,.713f))),.737f)*(1.32f-.824f*t);
                    float spin=phase+t*1.33f+Sin(phase+7*t)*.335f;
                    for(int k=0;k<flutes;k++){
                        V d=Rad(spin+k*2*PI/flutes);
                        int col=k%5==2?0x285f51:k%3==0?0x154143:k%2==0?0x10293e:0x091937;
                        V pos=center+d*(width*(.853f+.165f*Sin(phase+k*4.413f+t*5.7f)));
                        Pt(pos,(d+Y*(t-.34f)*.71f).normalized,Tone(col,.77f+.43f*t),Leaf);
                        if(j==0)continue;
                        int a=first+j*flutes+k,b=first+j*flutes+(k+1)%flutes;
                        if(j<steps)Tri(a-flutes,a,b);
                        if(j>1)Tri(a-flutes,b,b-flutes);
                    }
                }
            }
            V crown=p+Y*height+lean*(radius*.395f);
            Spire(p+Y*(height*.086f),crown,bend*(radius*.227f),radius,near?15:9,near?13:8);
            int count=near?11:3;
            float phaseOffset=R(0,2*PI);
            for(int i=0;i<count;i++){
                float t=i/(float)count;
                V ray=Rad(2.399963f*i+phaseOffset);
                V foot=p+Y*(height*(.087f+.51f*t))+ray*(radius*.417f);
                V tip=V.Lerp(p,crown,Min(.959f,.457f+.479f*t+R(-.052f,.117f)))+ray*(radius*(.958f-.525f*t));
                Spire(foot,tip,ray*(radius*.223f),radius*(.536f-.233f*t),near?7:5,near?8:5);
            }
        }
    }
}
