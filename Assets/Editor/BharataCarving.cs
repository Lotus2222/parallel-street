using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Bharata {
        const int sandstone=800,granite=801,mortar=802,wood=803,terra=804,painted=805,metalwork=806,
                  canopy=807,vessel=808,reed=809,gold=810,flame=811,bark=812,frond=813,bloom=814,
                  bush=815,rock=816,hill=817,pond=818,waterfall=819,letter=820,soil=821,rice=822,
                  pigment=823,shadow=824,stoneTile=825;
        const int ocher=0xe1af74,sand=0xeabb80,honey=0xd4985c,caramel=0xba7b46,buff=0xf7d49b,
                  rust=0x9a462c,umber=0x74371e,laterite=0xb65833,clay=0xc76a3a,cedar=0x734022,
                  walnut=0x43271a,garnet=0xa42e19,lac=0xbe3920,cream=0xffe4b5,white=0xfff4cc,
                  saffron=0xf7ad27,indigo=0x264671,teal=0x1a7168,lamp=0xffbe41,bronze=0xc78139,
                  brass=0xedb457,copper=0xc16934,silver=0xa3947e,slate=0x71635a,iron=0x4b3830;
        const float circle=2*PI;
        static readonly V X=V.right,Y=V.up,Z=V.forward,D=new V(0,-.072f,1);
        static V At(float x,float z,float h=0)=>new V(x,G(z)+h,z);
        static V Rad(float a)=>Cos(a)*X+Sin(a)*Z;
        static V XY(float a)=>Cos(a)*X+Sin(a)*Y;
        static int Shade(int color,float v=.1f)=>Tone(color,R(1-v,1+v));
        static void Block(V p,float w,float h,float d,int color,int k=sandstone,float bevel=0){
            if(bevel>0)RoundBox(p,X*(w*.5f),Y*(h*.5f),Z*(d*.5f),Min(bevel,Min(w,Min(h,d))*.34f),color,k);
            else B(p.x,p.y,p.z,w,h,d,color,k);
        }
        static void Course(V p,float w,float h,float d,float inset,int c,int k=sandstone){
            V a=X*w*.5f,b=Z*d*.5f,t=p+Y*h,u=a-X*inset,v=b-Z*inset;
            Quad(p-a+b,p+a+b,t+u+v,t-u+v,c,k);
            Quad(p+a+b,p+a-b,t+u-v,t+u+v,c,k);
            Quad(p+a-b,p-a-b,t-u-v,t+u-v,c,k);
            Quad(p-a-b,p-a+b,t-u+v,t-u-v,c,k);
            Quad(t-u+v,t+u+v,t+u-v,t-u-v,c,k,Y);
            Quad(p-a-b,p+a-b,p+a+b,p-a+b,Tone(c,.76f),k,-Y);
        }
        // A turned profile specified in alternating (height, radius) pairs.
        static void Turn(V p,float s,int col,int tag,int sides,params float[] profile){
            for(int j=2;j<profile.Length;j+=2){
                float a=profile[j-2],b=profile[j],r=profile[j-1],t=profile[j+1];
                Tube(p+Y*(s*a),p+Y*(s*b),r*s,Tone(col,(j%4==0?1:.943f)),tag,sides,t*s);
            }
        }
        static void Oval(V p,V u,V v,V w,int c,int tag,int steps=9,int rings=5){
            int start=pts.Count;
            V a=u/Max(.000001f,u.sqrMagnitude),b=v/Max(.000001f,v.sqrMagnitude),d=w/Max(.000001f,w.sqrMagnitude);
            for(int j=0;j<=rings;j++){
                float t=PI*(j/(float)rings-.5f),s=Cos(t);
                for(int i=0;i<steps;i++){
                    float f=circle*i/steps,x=s*Cos(f),y=Sin(t),z=s*Sin(f);
                    Pt(p+x*u+y*v+z*w,(a*x+b*y+d*z).normalized,c,tag);
                    if(j==0)continue;
                    int k=start+(j-1)*steps+i,n=start+(j-1)*steps+(i+1)%steps;
                    if(j>1)Tri(k,k+steps,n);
                    if(j<rings)Tri(n,k+steps,n+steps);
                }
            }
        }
        static void Oval(V p,float a,float b,float d,int c,int tag=sandstone,int n=9,int m=5)=>Oval(p,X*a,Y*b,Z*d,c,tag,n,m);
        static void Ellipse(V p,V u,V v,float r,int c,int k,int n=18,float from=0,float to=circle){
            V F(float a)=>p+u*Cos(a)+v*Sin(a);
            V a=F(from);
            for(int i=1;i<=n;i++){V b=F(Lerp(from,to,i/(float)n));Tube(a,b,r,c,k,5);a=b;}
        }
        static void Petal(V a,V b,V side,V rise,int c,int k){
            V m=V.Lerp(a,b,.61f),l=m-side,r=m+side,crest=m+rise;
            Face(a,l,crest,c,k);Face(a,crest,r,Tone(c,.92f),k);
            Face(l,b,crest,Tone(c,1.065f),k);Face(crest,b,r,c,k);
        }
        static void LotusWheel(V p,float size,int petals,int c,int tag=sandstone){
            for(int j=0;j<petals;j++){
                float a=j*circle/petals;
                Petal(p+XY(a)*size*.14f,p+XY(a)*size,XY(a+PI*.5f)*size*(1.96f/petals),Z*size*.19f,Shade(c,.064f),tag);
            }
            Tube(p,p+Z*size*.21f,size*.21f,c,tag,10,size*.13f,true);
        }
        static void LotusBand(V p,float r,float h,int c,int n=13){
            for(int i=0;i<n;i++){
                float a=i*circle/n;
                V u=Rad(a);
                Petal(p+u*r*.82f,p+Y*h+u*r*1.08f,Rad(a+PI*.5f)*r*(3.21f/n),u*r*.38f,c,sandstone);
            }
        }
        static void Column(V p,float h,float rad,int c,int grade=1){
            float s=rad/.29f;
            Block(p+Y*(.131f*s),.85f*s,.272f*s,.85f*s,caramel);
            Block(p+Y*(.304f*s),.903f*s,.096f*s,.903f*s,c);
            Course(p+Y*(.347f*s),.84f*s,.19f*s,.84f*s,.12f*s,c);
            V top=p+Y*h;
            if(grade>0){
                Turn(p,s,c,sandstone,12,.51f,.307f,.61f,.378f,.7f,.369f,.734f,.294f,.81f,.296f);
                LotusBand(p+Y*.504f*s,.334f*s,s*.19f,buff,11);
            }
            Tube(p+Y*(s*(grade>0?.79f:.51f)),top-Y*.79f*s,rad,c,sandstone,8,rad*.76f);
            V neck=top-Y*(s*.82f);
            Turn(neck,s,c,sandstone,10,0,.236f,.08f,.299f,.11f,.276f,.18f,.268f,.29f,.392f,.43f,.397f,.5f,.271f,.531f,.398f);
            if(grade>0){
                LotusBand(neck+Y*.165f*s,.355f*s,.195f*s,buff,12);
                Tube(neck+Y*.066f*s,neck+Y*.092f*s,.312f*s,caramel,sandstone,12);
                for(int j=0;j<8;j++){
                    var u=Rad(j*PI*.25f);
                    Tube(p+u*rad*.986f+Y*.81f*s,neck+u*rad*.768f,.017f*s,Tone(c,1.1f),sandstone,4);
                }
            }
            Block(top-Y*.253f*s,.928f*s,.151f*s,.928f*s,c);
            Course(top-Y*.191f*s,1.06f*s,.207f*s,1.06f*s,-.153f*s,buff);
            for(int j=-1;j<=1;j+=2)
                Edge(top+X*(s*.77f*j),top-Y*(s*.41f)+X*(s*.36f*j),.177f*s,c,sandstone,.497f*s);
        }
    }
}
