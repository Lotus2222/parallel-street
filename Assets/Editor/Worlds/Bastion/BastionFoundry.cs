using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Everything in this yard is assembled in facade space. A retired long-haul
            // tractor became the mechanic's office. Its frame doubles as the hoist beam.
            static void MarkerLight(V p,float r,bool on=true){
                Tube(p-Z*r*.44f,p+Z*r*.216f,r,ink,tyre,12,-1,true);
                Tube(p+Z*r*.209f,p+Z*r*.242f,r*.83f,on?0xffc879:0x777057,on?bulb:steel,12,-1,true);
                for(int i=-1;i<=1;i++){
                    V a=p+X*i*r*.457f+Z*r*.34f;
                    Tube(a-Y*r*.834f,a+Y*r*.835f,r*.071f,iron,steel,5);
                }
                Tube(p-X*r*.921f+Z*r*.353f,p+X*r*.921f+Z*r*.353f,r*.074f,iron,steel,6);
            }
            static void RotorHub(V p,float r,int col){
                Tube(p-Z*.139f,p+Z*.021f,r*.989f,soot,darkIron,28,-1,true);
                Ring(p+Z*.033f,X*r,Y*r,r*.079f,col,steel,24);
                int start=pts.Count;
                for(int i=0;i<7;i++){
                    float a=tau79*i/7;
                    V x=Arc79(a),y=Arc79(a+.523f);
                    Quad(p+x*r*.123f+Z*.042f,p+y*r*.322f+Z*.091f,p+y*r*.883f+Z*.113f,p+x*r*.906f+Z*.039f,0x777466,blades);
                }
                for(int i=start;i<pts.Count;i++)ids[i]=new Vector2(blades+.22f+p.x*.006f,p.y);
                Tube(p,p+Z*.208f,r*.162f,col,steel,12,-1,true);
                for(int i=-3;i<=3;i++){
                    V a=p+X*i*r*.242f+Z*.188f;
                    float h=Sqrt(1-i*i*.242f*.242f)*r;
                    Tube(a+Y*h,a-Y*h,.014f,iron,steel,5);
                }
            }
            static void Chimney(V a,float h,float r){
                Tube(a,a+Y*h,r,soot,steel,13,-1,true);
                Tube(a+Y*h*.134f,a+Y*h*.631f,r*1.44f,rust,steel,13,-1,true);
                for(int j=0;j<5;j++){
                    V p=a+Y*(h*(.127f+.127f*j));
                    Tube(p,p+Y*.077f,r*1.57f,iron,steel,12,-1,true);
                }
                V end=a+Y*h;
                Tube(end-Y*.159f,end,r*1.17f,coal,steel,14);
                Tube(end,end+Y*.012f,r*.896f,ink,tyre,14,-1,true);
            }
            static void Chain(V top,float length,float r=.04f){
                int n=RoundToInt(length/(2.54f*r));
                for(int j=0;j<n;j++){
                    V x=(j%2==0?X:Z)*r;
                    V a=top-Y*((j+.5f)*length/n);
                    Ring(a,x,Y*r*1.663f,.292f*r,iron,steel,7);
                }
            }
            static void Gear(V p,float r,int col,int teeth=17){
                Ring(p,X*(r*.831f),Y*(r*.831f),r*.097f,col,steel,teeth);
                for(int i=0;i<teeth;i++){
                    V d=Arc79(i*tau79/teeth);
                    PlainBox(p+d*r*.928f,d*r*.116f,V.Cross(d,Z)*r*1.399f/teeth,Z*.063f,col,steel);
                }
                for(int i=0;i<6;i++)Beam(p,p+Arc79(i*PI/3)*r*.782f,r*.132f,col);
                Tube(p-Z*.099f,p+Z*.119f,r*.243f,col,steel,14,-1,true);
                Bolt(p+Z*.123f,r*.117f,coal);
            }
            static void Foundry(){
                Lot("Fort - cab of the carrier",1,15.88f,5.399f);
                V baseRail=new V(.226f,4.641f,-.927f);
                V A(float x,float y,float z)=>baseRail+new V(x,y,z);
                // Raked windscreen, rolled steel visor and a grille pieced from leaf springs.
                Slab(A(0,1.319f,-.381f),3.822f,2.503f,2.744f,0x7d3522,enamel,.126f);
                Slab(A(0,.771f,1.341f),2.291f,1.275f,3.046f,0x914529,enamel,.087f);
                Slab(A(0,.669f,2.908f),1.937f,1.483f,.16f,0x251d19,darkIron,.048f);
                for(int j=0;j<18;j++)Slab(A(-.889f+.105f*j,.649f,3.024f),.037f,1.313f,.099f,j%3==0?iron:silver);
                Slab(A(0,-.136f,3.124f),4.37f,.358f,.318f,iron,steel,.046f);
                Slab(A(0,.555f,3.149f),2.28f,.159f,.181f,rust);
                Slab(A(0,2.622f,.388f),4.277f,.179f,2.71f,0xb55b32,enamel,.065f);
                Slab(A(0,2.791f,-.433f),3.453f,.253f,1.886f,iron,steel,.078f);
                for(int s=-1;s<=1;s+=2){
                    V pivot=A(.924f*s,1.981f,1.128f);
                    PlainBox(pivot,X*.862f,Y*.546f-Z*.168f,Z*.055f,0x19262a,window);
                    for(int j=0;j<4;j++){
                        V p=pivot+Y*(j*.252f-.391f)+Z*(.369f-j*.073f);
                        PlainBox(p,X*.892f,Y*.046f-Z*.042f,Z*.064f,j==1?rust:iron,steel);
                    }
                    Beam(A(1.77f*s,1.37f,1.364f),A(1.77f*s,2.575f,1.062f),.114f,coal);
                    V fender=A(s*1.586f,.547f,2.236f);
                    Slab(fender,1.006f,.789f,1.178f,redOx,enamel,.153f);
                    for(int t=-1;t<=1;t+=2)MarkerLight(fender+X*t*.199f+Z*.613f,.177f,t==1);
                    V rail=A(s*1.154f,-.312f,.77f);
                    Beam(rail-Z*2.917f,rail+Z*2.493f,.236f,iron);
                    Beam(rail+Z*2.427f,rail-Z*.663f-Y*.778f,.135f,rust);
                    Beam(rail+Z*2.264f,rail+Z*2.264f+Y*1.817f,.154f,iron);
                    Beam(A(s*1.911f,-.116f,3.321f),A(s*.913f,.711f,3.318f),.127f,iron);
                    Chimney(A(s*2.123f,0,-.439f),s<0?4.976f:4.326f,.178f);
                    Slab(A(s*2.426f,1.965f,1.112f),.464f,.622f,.107f,coal,steel,.036f);
                    Beam(A(s*2.426f,2.153f,1.122f),A(s*1.872f,2.453f,.931f),.036f);
                    Beam(A(s*2.426f,1.749f,1.122f),A(s*1.872f,1.564f,.891f),.036f);
                    Tube(A(s*.513f,1.42f,1.52f),A(s*.513f,1.42f,1.82f),.341f,ink,tyre,14);
                    Tube(A(s*.513f,1.419f,1.823f),A(s*.513f,1.419f,2.126f),.338f,iron,steel,16,.477f,true);
                    Tube(A(s*.513f,1.421f,2.129f),A(s*.513f,1.421f,2.137f),.391f,soot,darkIron,16,-1,true);
                    for(int i=0;i<5;i++){
                        V p=A(s*(.37f+i*.364f),-.109f,3.333f);
                        Bolt(p,.046f,tan);
                        PlainBox(p+Y*.025f,X*.051f+Y*.028f,Y*.106f+X*.081f,Z*.012f,i%2==0?ochre:coal,enamel);
                    }
                }
                for(int i=-3;i<=3;i++)MarkerLight(A(i*.518f,2.958f,1.092f),.139f,i%3!=0);
                Beam(A(-1.69f,2.9f,1.036f),A(1.69f,2.9f,1.036f),.126f);
                Slab(A(0,.586f,3.278f),.611f,.536f,.079f,0x25575b,paintMetal);
                Drop(A(0,.591f,3.323f),.373f,linen);
                Slab(A(0,-.331f,3.291f),.966f,.213f,.085f,iron);
                Text79(A(0,-.323f,3.339f),"NO 8",.162f,linen);
                // Counterweight jib above a suspended engine block at the open end of the bay.
                V foot=new V(-3.667f,.22f,1.211f),boom=foot+Y*5.338f+Z*2.782f;
                Beam(foot,foot+Y*6.633f,.196f);
                Beam(foot+Y*4.294f,boom,.173f,ochre);
                Beam(foot+Y*5.742f,boom,.124f,rust);
                Beam(foot+Y*6.523f,boom,.083f,iron);
                V end=boom-Z*.141f;
                Tube(end-X*.136f,end+X*.136f,.239f,iron,steel,14,-1,true);
                Tube(end,end-Y*1.889f,.028f,ink);
                Tube(end+Z*.088f,end-Y*1.889f+Z*.088f,.023f,ink);
                Ring(end-Y*1.98f,X*.103f,Y*.181f,.036f,ochre,steel,12);
                V load=end-Y*2.647f;
                Slab(load,.992f,.46f,.592f,iron,steel,.048f);
                for(int s=-1;s<=1;s+=2){
                    Strap(end-Y*2.031f,load+X*.422f*s,.019f,iron);
                    for(int i=-1;i<=1;i++){
                        V p=load+X*.269f*i+Z*.17f*s;
                        Tube(p,p+Y*.431f+Z*.166f*s,.106f,silver,steel,10,.118f,true);
                    }
                    Beam(load+X*.448f-Y*.01f+Z*s*.277f,load-X*.448f-Y*.01f+Z*s*.277f,.081f,coal);
                }
                RotorHub(new V(3.74f,5.397f,.017f),1.036f,rust);
                Gear(new V(3.779f,2.969f,.52f),.677f,iron,19);
                Gear(new V(2.747f,2.852f,.529f),.359f,rust,11);
                Hose(new V(1.359f,.693f,1.317f),new V(1.006f,.027f,2.441f),new V(.319f,-.092f,1.738f),new V(-.228f,.712f,1.23f),.052f,ink);
                for(int i=0;i<4;i++){
                    V p=new V(-2.196f+.177f*i,3.989f,.923f);
                    Wire(p,p-X*(.283f+.17f*i)-Y*.972f-Z*.286f,1.447f-i*.191f,.023f,i==0?ochre:ink,17);
                }
                Finish();
            }
        }
    }
}
