using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void OrbitLane(Transform root)=>Orbital.Create(root);
    // One continuous outline, including both rolled lips. The normals blend along the
    // shoulders of the moulding, and remain constant across the broad faces.
    internal static partial class Orbital
    {
        const int gel=70,chrome=71,tint=72,opal=73,signal=74,terrazzo=75,ceramic=76,veneer=77,
            paving=78,grass=79,tapestry=80,city=81,blossom=82,linoleum=83;
        const int ivory=0xf0e3c8,pearl=0xe3dfce,almond=0xd3b58c,sea=0x339c9a,ink=0x1a4148,
            lagoon=0x135260,cherry=0xd83c22,mango=0xf3901b,walnut=0x955433,mint=0x87c8b6,
            blue=0x206979,silver=0x9baca9,gasket=0x273737,cream=0xffdfa1;
        static void JoinStrips(int a,int b,int count){
            for(int j=0;j<count;j++){
                int n=(j+1)%count;
                Tri(a+j,a+n,b+n);Tri(a+j,b+n,b+j);
            }
        }
        internal static void Mould(V p,V x,V y,float w,float h,float d,float r,float bevel,int col,int k){
            V z=V.Cross(x,y);
            if(solid)Mass(local.MultiplyPoint3x4(p),x*(w*.5f),y*(h*.5f),z*(d*.5f),k);
            r=Mathf.Clamp(r,.006f,.499f*Mathf.Min(w,h));
            float b=Mathf.Min(bevel,.491f*d,r*.991f);
            int res=r>.64f?9:r>.21f?6:r>.069f?4:2;
            int count=4*(res+1);
            int Ring(float at,float inset,float radial,float axial){
                int start=pts.Count;
                for(int i=0;i<4;i++){
                    V c=x*((i==1||i==2?-1:1)*(w*.5f-r))+y*((i<2?1:-1)*(h*.5f-r));
                    for(int j=0;j<=res;j++){
                        float angle=(i+(float)j/res)*1.57079633f;
                        V n=x*Mathf.Cos(angle)+y*Mathf.Sin(angle);
                        Pt(p+c+n*(r-inset)+z*at,radial*n+z*axial,col,k);
                    }
                }
                return start;
            }
            int last=Ring(-d*.5f,b,0,-1);
            for(int j=1;j<count-1;j++)Tri(last,last+j+1,last+j);
            void Layer(float side,float a){
                float c=Mathf.Cos(a),s=Mathf.Sin(a);
                int next=Ring(side*(d*.5f-b+b*s),b*(1-c),c,side*s);
                JoinStrips(last,next,count);last=next;
            }
            if(b>.029f)Layer(-1,.7853982f);
            Layer(-1,0);Layer(1,0);
            if(b>.029f)Layer(1,.7853982f);
            Layer(1,1.57079633f);
            for(int j=1;j<count-1;j++)Tri(last,last+j,last+j+1);
        }
        internal static void Tray(float x,float y,float z,float w,float h,float d,float r,int c,int k=gel,float b=.08f)
            =>Mould(new V(x,y,z),V.right,V.back,w,d,h,r,b,c,k);
        internal static void Panel(float x,float y,float z,float w,float h,float d,float r,int c,int k=gel,float b=.044f)
            =>Mould(new V(x,y,z),V.right,V.up,w,h,d,r,b,c,k);
        internal static void Pod(V p,float rx,float ry,float rz,int c,int k=gel,int n=20){
            if(solid&&rx*ry*rz>.003f)Mass(local.MultiplyPoint3x4(p),V.right*rx*.86f,V.up*ry*.86f,V.forward*rz*.86f,k);
            if(solid&&rx>.058f&&n>=7&&n<16){
                V site=local.MultiplyPoint3x4(p);
                if(Mathf.Abs(site.x)<6.8f&&site.z<54&&site.y<9)n=rx>.26f?16:12;
            }
            int rows=Mathf.Max(6,n/2),prev=-1;
            for(int j=0;j<=rows;j++){
                float a=Mathf.PI*(j/(float)rows-.5f);
                float y=Mathf.Sin(a),r=Mathf.Max(.0001f,Mathf.Cos(a));
                int first=pts.Count;
                for(int i=0;i<n;i++){
                    float u=i*2*Mathf.PI/n;
                    float x=r*Mathf.Cos(u),z=-r*Mathf.Sin(u);
                    V normal=new V(x/rx,y/ry,z/rz);
                    Pt(p+new V(rx*x,ry*y,rz*z),normal.normalized,c,k);
                }
                if(prev>=0)JoinStrips(prev,first,n);
                prev=first;
            }
        }
        static void Saucer(V p,float r,float height,int c,int k=gel,int segments=32){
            Pod(p,r,height,r,c,k,segments);
            Loop(p,V.right*r,V.forward*r,Mathf.Min(height*.192f,.055f),silver,segments);
        }
        // Frontal section of a round-cornered curtain wall, with genuine returns
        // into the building on both ends. The mullions follow the glass bend.
        static void Ribbon(float x,float y,float front,float w,float h,float r,int pane,int bays,bool ribs=true){
            float span=w-2*r;
            int col=0x314744;
            for(int s=-1;s<=1;s+=2){
                V centre=new V(x+(w*.5f-r)*s,y,front-r);
                V up=V.up*h*.5f;
                for(int i=0;i<12;i++){
                    V Dir(int j)=>new V(s*Mathf.Sin(j*Mathf.PI/24),0,Mathf.Cos(j*Mathf.PI/24));
                    V a=centre+r*Dir(i),b=centre+r*Dir(i+1);
                    int start=pts.Count;
                    Pt(a-up,Dir(i),pane,tint);Pt(b-up,Dir(i+1),pane,tint);
                    Pt(b+up,Dir(i+1),pane,tint);Pt(a+up,Dir(i),pane,tint);
                    Tri(start,start+1,start+2);Tri(start,start+2,start+3);
                    if(i%6==0&&ribs)Tube(a-up,a+up,.023f,col,chrome,6);
                }
                B(x+s*w*.5f,y,front-r-.967f,.04f,h,1.967f,pane,tint);
            }
            for(int j=0;j<bays;j++){
                float dx=x-span*.5f+span*(j+.5f)/bays;
                int tone=Tone(pane,.88f+.056f*((3*j+1)%5));
                B(dx,y,front-.023f,span/bays,h,.046f,tone,tint);
                if(ribs)B(dx-span*.5f/bays,y,front+.016f,.044f,h,.047f,col,chrome);
            }
        }
        static void Insignia(V p,float r,int ca,int cb){
            V right=new V(.929f,.37f,0),up=new V(-.37f,.929f,0);
            Pod(p,.628f*r,.628f*r,.34f*r,ca);
            Loop(p,right*1.26f*r,(up*.204f+V.forward*.369f)*r,r*.062f,cb,32);
            Pod(p+right*r*.91f+up*r*.154f,.119f*r,.119f*r,.119f*r,cb);
        }
        static void Star(V p,float size,int c){
            for(int j=0;j<8;j++){
                float a=j*Mathf.PI/4;
                V d=new V(Mathf.Sin(a),Mathf.Cos(a),0),w=new V(-d.y,d.x,0);
                V end=p+d*size*(j%2==0?1:.55f);
                Quad(p-d*size*.08f,p+w*size*.064f,end,p-w*size*.064f,c,gel);
            }
            Pod(p,.183f*size,.183f*size,.145f*size,mango);
        }
        static void Vase(V p,float s,int col,bool tall=false){
            V top=p+V.up*(s*.512f);
            Tube(p-V.up*.028f,top,s*.183f,col,gel,18,.324f*s,true);
            Loop(top,V.right*.313f*s,V.forward*.313f*s,.031f*s,col,18);
            Tube(top,top+V.up*.01f,s*.306f,0x49372d,0,16,-1,true);
            if(!tall){Bush(top+V.up*.171f*s,new V(.386f,.414f,.387f)*s,0x527535,86,s*.657f);return;}
            for(int i=0;i<17;i++){
                float a=R(0,6.28f);
                V dir=new V(Mathf.Sin(a),0,Mathf.Cos(a));
                V v=V.up*s*R(.51f,1.21f)+dir*s*R(.153f,.698f);
                V rib=V.Cross(dir,V.up)*s*R(.056f,.13f);
                V m=top+.552f*v+V.up*s*.122f;
                int leafColor=Pick(0x34744a,0x6d8a37,0x46813d,0x266043);
                Quad(top,m+rib,top+v,m-rib,leafColor,leaf,(dir+V.up).normalized,.531f);
                Tube(top,top+v,.004f*s,0x96a843,0,3);
            }
        }
        static void Planter(float x,float y,float z,float w,int col,int bloomColor=0){
            Tray(x,y+.174f,z,w,.346f,.548f,.241f,col);
            Tray(x,y+.35f,z,w-.131f,.037f,.441f,.203f,0x4d3925,0);
            for(float dx=-w/2+.236f;dx<w*.5f;dx+=.357f){
                V p=new V(x+dx,y+R(.413f,.581f),z);
                Bush(p,new V(.364f,.282f,.343f),Pick(0x467837,0x34683d,0x729839,0x587d32),47,.614f);
                if(bloomColor!=0){
                    for(int j=0;j<8;j++){
                        V tip=p+new V(R(-.294f,.226f),R(.092f,.299f),R(-.273f,.269f));
                        Tube(p,tip,.006f,0x577933,0,4);
                        Pod(tip,.054f,.046f,.057f,Tone(bloomColor,R(.869f,1.18f)),blossom,7);
                    }
                }
            }
        }
    }
}
