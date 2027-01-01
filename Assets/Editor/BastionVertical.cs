using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Composite, telescoping lookout. The intake cage, drum, gallery
            // and flying walkways are made as one supported load, in facade space.
            static void CrowNest(V p,float r,float h,int tint){
                Tube(p,p+Y*h,.449f,iron,steel,13,.31f,true);
                V hutch=p+Y*h;
                Tube(hutch-Y*1.67f,hutch,.64f,rust,steel,18,r,true);
                Tube(hutch,hutch+Y*.82f,r,tint,enamel,20,-1,true);
                Tube(hutch+Y*.813f,hutch+Y*1.897f,r*.964f,0x2e4144,window,20,r*1.11f,true);
                Tube(hutch+Y*1.901f,hutch+Y*2.173f,r*1.22f,coal,steel,20,r*1.14f,true);
                Tube(hutch+Y*2.164f,hutch+Y*2.942f,r*1.226f,rust,steel,20,r*.341f,true);
                for(int j=0;j<20;j++){
                    V v=Rad(j*PI/10);
                    Beam(hutch+v*r*.991f,hutch+Y*1.918f+v*r*1.15f,.103f,iron);
                    if(j%2==0){
                        Beam(hutch+v*r-Y*.01f,p+v*r*1.319f,.153f,iron);
                        Beam(hutch+v*r*.939f,hutch+Y*.854f+v*r*1.512f,.077f);
                    }
                }
                for(int j=0;j<3;j++)Ring(hutch+Y*(.414f*j),X*r*1.478f,Z*r*1.478f,j==0?.086f:.036f,j==0?iron:yolk,steel,20);
                Tube(hutch+Y*2.678f,hutch+Y*6.743f,.061f,iron);
                for(int j=0;j<3;j++)Beam(hutch+Y*(4.831f+j*.713f)-X*.866f,hutch+Y*(4.831f+j*.713f)+X*.866f,.065f);
                MarkerLight(hutch+Y*6.731f,.182f);
            }
            static void HighStreet(){
                // The apartment above number fourteen hangs out over the street.
                // Its principal support is a pair of disused mining head frames.
                Lot("Fort - turbine hostel",1,4.57f,4.821972f);
                for(int s=-1;s<=1;s+=2){
                    V a=new V(4.318f*s,-.346f,.921f);
                    V top=a+Y*17.012f-Z*3.465f;
                    V lip=a+Z*1.838f+Y*6.723f;
                    V joint=a+Y*5.506f;
                    Slab(a+Y*.501f,.841f,1.617f,.769f,iron);
                    for(int j=0;j<3;j++)Slab(a+Y*(.804f+.227f*j),.935f,.129f,.842f,j==0?rust:ochre);
                    Beam(a,joint,.39f,iron);
                    Beam(joint,top,.318f,iron);Beam(joint-Y*1.318f,lip,.276f,rowan);
                    Beam(lip,top,.225f,rust);Beam(lip,lip-Z*7.26f,.327f,coal);
                    for(int j=0;j<5;j++){
                        V b=V.Lerp(lip,top,j*.173f),q=V.Lerp(joint,top,(j+.59f)*.173f);
                        Beam(b,q,.111f);Beam(q,V.Lerp(lip,top,(j+1)*.173f),.099f,rust);
                    }
                    Tube(top-Z*.366f,top+Z*.28f,.79f,iron,steel,20,-1,true);
                    Ring(top+Z*.294f,X*.64f,Y*.64f,.127f,rust,steel,20);
                    for(int j=0;j<2;j++)Wire(top-X*s*.615f*j,lip-X*s*.516f*j,.872f,.053f);
                    ForagePost(a,s);
                }
                Deck(new V(0,6.317f,-.433f),9.481f,6.292f,rust);
                Deck(new V(-.579f,10.522f,-.441f),9.613f,5.688f,coal);
                Fence(new V(-4.458f,6.406f,2.597f),new V(4.596f,6.406f,2.597f),1.077f,iron,11);
                Fence(new V(-5.287f,10.617f,2.315f),new V(4.23f,10.617f,2.315f),.91f,yolk,9);
                V turbine=new V(-1.347f,8.459f,1.924f);
                Tube(turbine-Z*5.806f,turbine,1.969f,0x938570,enamel,34,-1,true);
                for(int i=0;i<4;i++){
                    V q=turbine-Z*(.166f+i*1.246f);
                    Tube(q-Z*.163f,q,2.069f,i%2==0?rust:iron,steel,29,-1,true);
                }
                RotorHub(turbine+Z*.193f,1.785f,ochre);
                for(int j=0;j<5;j++){
                    float h=(j-2)*.411f,d=Sqrt(1.68f*1.68f-h*h);
                    Beam(turbine-X*d+Y*h+Z*.43f,turbine+X*d+Y*h+Z*.43f,.042f,iron);
                }
                Boxcar(new V(2.568f,8.668f,1.306f),3.193f,3.547f,3.611f,0x2e5d63);
                Glass(new V(2.332f,8.793f,1.433f),2.18f,1.528f,3,coal);
                Ladder(new V(3.877f,6.441f,1.764f),4.964f);
                Boxcar(new V(-1.741f,11.881f,.779f),6.841f,2.567f,4.773f,0x75503c,false);
                Glass(new V(-1.942f,12.075f,.919f),5.576f,1.221f,7,tan);
                Blind(new V(-2.237f,13.14f,.887f),5.443f,1.673f,0xab4727);
                Tank(new V(2.99f,10.62f,-.312f),1.239f,4.684f,0x883820);
                CrowNest(new V(-1.09f,13.17f,-1.094f),1.577f,3.819f,china);
                Tube(new V(-4.061f,3.562f,1.351f),new V(-4.061f,5.728f,1.351f),.042f,iron);
                Beam(new V(2.196f,3.588f,1.281f),new V(2.196f,5.728f,1.281f),.086f,iron);
                ClothLine(new V(-4.061f,5.724f,1.351f),new V(2.196f,5.725f,1.281f),8,.46f,4);
                for(int i=0;i<2;i++){
                    V q=new V(-3.204f+1.173f*i,.233f,.614f);
                    Crate(q,.979f,.698f,.764f,i==0?0x88633c:0x714930);
                    Can(q+Y*.697f-X*.226f,i==0?0x9b7336:jade,.839f);
                    Flask(q+Y*.696f+X*.224f,.347f,0x614027);
                }
                Tube(new V(-1.021f,2.427f,.376f),new V(-1.021f,2.427f,.858f),.032f,iron);
                CageLamp(new V(-1.021f,2.346f,.856f),.81f);
                Finish();
            }
            static void ForagePost(V a,int s){
                V q=a+Y*2.118f+Z*.183f;
                Slab(q,.461f,1.092f,.077f,s==1?jade:rowan,enamel,.028f);
                for(int i=0;i<8;i++){
                    V b=q+Y*(i-3.5f)*.113f;
                    if(i==1||i==6){
                        Slab(b+Z*.047f,.512f,.092f,.091f,0x67432c);
                        for(int j=-1;j<=1;j+=2)Bolt(b+X*.169f*j+Z*.093f,.045f);
                    }else Slab(b+Z*.051f,.316f,.039f,.052f,soot);
                }
                for(int j=0;j<3;j++){
                    V p=q+X*(j-1)*.114f;
                    Hose(p+Y*.468f,p+Y*(1.575f+.24f*j)+Z*.421f,p-X*s*(.71f+j*.142f)+Y*1.185f+Z*.289f,p-X*s*(.511f+j*.155f)+Y*.963f-Z*1.488f,.026f,j==1?rust:ink);
                }
            }
            static void BoilerStack(){
                Lot("Fort - distillery heights",-1,3.92f,5.049f);
                // A brick kiln jacketed in salvaged plate, with a resident's hut
                // over the cooling drum and a crooked catwalk around the stack.
                V drum=new V(2.217f,6.287f,-1.579f);
                Tank(drum,2.144f,5.667f,0x81523b,false);
                V end=drum+Y*5.694f;
                Tube(end,end+Y*1.264f,2.173f,iron,steel,22,1.132f,true);
                Tube(end+Y*1.211f,end+Y*8.418f,1.121f,0x8e4331,steel,25,.697f,true);
                for(int j=0;j<4;j++){
                    V p=end+Y*(1.879f+j*2.11f);
                    Tube(p,p+Y*.431f,1.161f-j*.112f,j%2==0?soot:tan,steel,24,-1,true);
                }
                Deck(drum+Y*.147f,4.918f,5.461f,rust);
                Deck(drum+Y*4.167f,5.344f,5.216f,coal);
                Fence(new V(-.358f,10.541f,.962f),new V(4.809f,10.541f,.962f),.873f,tan,6);
                Ladder(new V(4.435f,6.341f,1.196f),4.92f);
                for(int s=-1;s<=1;s+=2){
                    V a=new V(4.817f*s,-.44f,.501f);
                    Beam(a,a+Y*11.115f,.226f,rust);
                    Beam(a+Y*2.397f,a+Y*6.801f-Z*4.495f,.186f);
                    Beam(a+Y*4.527f,a+Y*6.834f+Z*.623f,.187f);
                    Slab(a+Y*.66f,.393f,1.623f,.423f,iron);
                    V q=drum+X*s*1.471f+Z*1.852f;
                    Pipe(q,q+Y*5.136f,.231f,s==1?rust:china);
                    Bend(q+Y*5.103f-Z*.554f,Z*.554f,Y*.554f,.234f,iron);
                }
                Deck(new V(-2.109f,6.315f,-1.089f),5.247f,5.286f,iron);
                Boxcar(new V(-2.41f,7.804f,1.003f),4.761f,2.826f,4.543f,0x995029,false);
                Glass(new V(-2.732f,7.832f,1.139f),3.572f,1.596f,5,soot);
                Deck(new V(-2.361f,9.228f,-.874f),5.238f,5.186f,iron);
                TubeHome(new V(-2.841f,10.846f,-.718f),5.054f,0xada07e,true);
                Tower(new V(-2.667f,12.18f,-.846f),4.469f,2.401f,redOx);
                V a1=new V(4.544f,5.33f,1.19f);
                Beam(a1-Y*1.256f,a1+Y*1.08f,.094f,iron);
                Beam(a1,a1-Z*4.5f,.094f,iron);
                ClothLine(a1,new V(-.25f,6.232f,1.47f),7,.389f,3);
                Finish();
                Begin("Fort - upper pipe bridge");
                for(int i=0;i<3;i++){
                    V p=P(-6.154f,.996f,11.16f+i*.238f),q=P(4.886f,3.5f,12.826f-i*.346f);
                    Wire(p,q,1.817f+i*.959f,i==2?.065f:.041f);
                }
                for(int s=-1;s<=1;s+=2){
                    V p=P(s*4.464f,8.833f,9.233f);
                    V q=P(s*4.226f,16.796f,8.662f);
                    for(int j=0;j<2;j++){
                        V v=X*(j*.873f*s);
                        Beam(p+v,q+v,.213f,iron);
                        Tube(p+v+Y*.974f,q+v+Y*.974f,.041f,yolk,steel,7);
                        for(int l=0;l<=6;l++){
                            V b=V.Lerp(p,q,l/6f)+v;
                            Beam(b,b+Y*.977f,.06f,iron);
                        }
                    }
                    for(int j=0;j<=26;j++){
                        V b=V.Lerp(p,q,j/26f);
                        Slab(b+X*.43f*s,1.287f,.128f,.271f,j%4==0?0x775d40:timber,plank);
                    }
                    Wire(p,q,1.713f,.076f);
                    Wire(p-Y*.304f,q-Y*.447f,2.468f,.052f);
                }
                Finish();
            }
        }
    }
}
