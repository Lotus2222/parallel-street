using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            const int quayStone=1041, demolition=1042, roomShade=1045;

            static void Wharf(){
                var state=Random.state;
                Random.InitState(72911);
                Begin("Gorge - broken foundations");
                Slip(-1); Slip(1);
                Finish();
                Lot("Gorge - abandoned landing",-1,49.75f,7.46f);
                CutHouse();
                Finish();
                Lot("Gorge - ferry office",1,44.42f,4.39f);
                FerryWindow();
                Finish();
                Random.state=state;
            }

            // Irregular fans of fill. Their inner edges overlap the sloping kerb,
            // outer ones descend under water. Plant and stone positions are
            // barycentric samples of these triangles, including at the waterline.
            static void Slip(int side){
                bool left=side<0;
                float lo=left?37.88f:40.66f;
                const int nx=28, nz=37;
                V[,] grid=new V[nx+1,nz+1];
                float Peak(float x,float z,float a,float b,float c,float d){
                    float u=(x-a)/c,v=(z-b)/d;
                    return Exp(-u*u-v*v);
                }
                for(int i=0;i<=nx;i++)for(int j=0;j<=nz;j++){
                    float x=3.46f+(i+(i==0?0:R(-.33f,.33f)))*.555f;
                    float z=lo+(j+(j==0?0:R(-.33f,.33f)))*.61f;
                    float m=left?
                        1.55f*Peak(x,z,9,43.43f,4,2.71f)+.83f*Peak(x,z,5.8f,49.4f,1.82f,3.3f)
                        +.75f*Peak(x,z,14.4f,50,4.6f,5.11f)+.77f*Peak(x,z,9.5f,53.35f,4,2.9f):
                        .49f*Peak(x,z,9.8f,47,3.9f,3.1f)+.57f*Peak(x,z,6.8f,50.8f,3.1f,2.37f);
                    float k=Clamp01((x-3.55f)*.77f);
                    float h=G(z)+.007f+k*(.052f+m+R(-.148f,.15f)+.112f*Sin(x*2+z*.86f)
                        -.36f*Max(0,x-(left?14:12))-.185f*Max(0,z-(left?53:50))
                        -.47f*Max(0,(left?40.1f:42.7f)-z)*Clamp01((x-10.6f)*.4f));
                    // Carry the fill down to the new lower pool, including the edges
                    // behind the ferry office. Leave the old foundations exposed.
                    h-=.38f*Max(0,z-51.87f)+.72f*Max(0,x-13.64f);
                    h-=.384f*Max(0,z-57.32f);
                    grid[i,j]=new V(side*x,h,z);
                }
                void Patch(V a,V b,V c){
                    if(left)Face(a,b,c,0x8b8171,demolition);
                    else Face(a,c,b,0x8b8171,demolition);
                    if(Max(a.y,Max(b.y,c.y))<level-.14f)return;
                    float u=R(),v=R();
                    if(u+v>1){u=1-u;v=1-v;}
                    V p=a+(b-a)*u+(c-a)*v;
                    float x=Abs(p.x);
                    if(left?x>7.54f&&x<13.3f&&p.z>45.8f&&p.z<54.6f:
                        x>4.3f&&x<10.2f&&p.z<47.7f)return;
                    if(p.y>level+.034f&&R()<.057f){
                        SideWeeds(p-Y*.036f,R(.17f,.66f),R(.13f,.49f));
                    }
                    if(R()>(left?.68f:.41f))return;
                    V t=Rad(R(0,tau)),s=V.Cross(t,Y);
                    float r=Min(x-3.12f,.048f+.344f*Pow(R(),3.5f));
                    if(R()<.42f){
                        PlainBox(p,(t+Y*R(-.74f,.64f))*r,(Y+t*.19f)*(.29f*r),s*r*.56f,
                            Pick(0x8f543a,0x866550,0x724736,0xafa895,0x726959),rough);
                    }else{
                        int col=Pick(0x756d60,0x665e53,0x504f47,0x918571,0xbab5a8,0x79756a);
                        V top=p+(Y*R(.42f,1.17f)+s*.19f)*r;
                        V e=p-t*r,f=p+s*r,g=p+t*r,h=p-s*r;
                        Face(e,f,top,col,rough); Face(f,g,top,col,rough);
                        Face(g,h,top,col,rough); Face(h,e,top,col,rough);
                        V low=p-Y*r*.84f;
                        Face(e,low,f,col,rough); Face(f,low,g,col,rough);
                        Face(g,low,h,col,rough); Face(h,low,e,col,rough);
                    }
                }
                for(int i=0;i<nx;i++)for(int j=0;j<nz;j++){
                    V a=grid[i,j],b=grid[i+1,j],c=grid[i+1,j+1],d=grid[i,j+1];
                    Patch(a,b,c);Patch(c,d,a);
                }
                // Courses of the lost buildings still run through the spoil.
                V foot=P(side*4.51f,left?39.37f:48.63f,.32f);
                for(int i=0;i<(left?12:7);i++){
                    float h=R(.09f,.45f)-.064f*i;
                    Slab(foot+X*side*i*.62f+Y*(h-.95f),.621f,1.9f,.464f,0x756e5c,quayStone);
                }
                for(int i=0;i<4;i++){
                    V p=P(side*(4.32f+i*.913f),left?52.61f:51.04f,.276f-.109f*i);
                    Slab(p-Y*.58f,.89f,1.16f,.55f,0x645d50,quayStone);
                    if(i==0)Rods(p,Y,4);
                }
                for(int i=0;i<88;i++){
                    float z=R(38.31f,52f);
                    V p=P(side*R(3.013f,3.86f),z,.01f);
                    if(Abs(p.x)>3.12f)p+=Y*.061f;
                    V v=Rad(R(0,tau));
                    float r=R(.023f,.115f);
                    PlainBox(p,(v+Y*R(-.28f,.23f))*r,Y*r*.31f,V.Cross(v,Y)*r*.485f,Pick(brickRed,pipe,old,stoneGrey),rough);
                }
            }

            static void Rods(V p,V dir,int count){
                for(int i=0;i<count;i++){
                    V a=p+Rad(tau*i/count)*.102f-dir*.085f;
                    V b=a+dir*R(.21f,.56f);
                    Tube(a,b,.012f,0x583928,steel,5);
                    Tube(b,b+dir*R(.064f,.362f)+Rad(R(0,tau))*R(.02f,.27f),.011f,0x714737,steel,5);
                }
            }

            static void CutHouse(){
                const float floor=.552f, lift=2.968f;
                Slab(new V(-.5f,floor-1.029f,-2.711f),9.19f,2.058f,5.987f,0x6e6959,quayStone);
                Slab(new V(-.38f,floor-.11f,-2.616f),9.45f,.22f,6.4f,stoneGrey,rough);

                // The party wall retains the negative of a dogleg stair. The top
                // flight is almost entirely gone; its sockets are still visible.
                for(int n=0;n<3;n++){
                    float y=floor+n*lift;
                    int sign=n==1?-1:1;
                    V basePt=new V(3.821f,y,-2.766f);
                    Slab(basePt+Y*1.41f,.28f,2.825f,5.445f,0xc8bfa6,limeCoat);
                    for(int j=0;j<17;j++){
                        float z=sign*(j-8)*.271f;
                        V a=basePt+X*.15f+Z*z+Y*(lift/17*(j+1)-.119f);
                        Slab(a,.035f,.307f,.272f,0x584f42,rough);
                        float skirt=Min(.577f,y+2.811f-a.y-.146f);
                        if(skirt>.01f)Slab(a+Y*(.146f+skirt*.5f),.032f,skirt,.271f,0x918874,dado);
                        if(j<(n==0?9:n==1?5:2)||j>(n==0?13:n==1?15:17)){
                            float w=R(.948f,1.112f);
                            Slab(a+X*w*.5f,w,.198f,.273f,0x777162,step);
                            if(j%3==1)Rods(a+X*w,X,2);
                        }else if(R()<.52f)Slab(a+X*.073f,.215f,.104f,.262f,0x736551,rough);
                    }
                    Slab(new V(4.412f,y+lift-.107f,-2.766f+sign*2.392f),1.208f,.214f,.864f,0x756f60,rough);

                    // Dark room behind an actual door opening. The facade has
                    // survived over the far bay, but not over the stair landing.
                    Slab(new V(-.61f,y+1.407f,-5.382f),8.59f,2.82f,.283f,0x423f36,roomShade);
                    Slab(new V(-4.846f,y+1.414f,-2.734f),.262f,2.839f,5.51f,0x938571,limeCoat);
                    Slab(new V(-1.64f,y+1.406f,-2.753f),.257f,2.815f,5.43f,0x7e7967,limeCoat);
                    V room=new V(0,y,-2.726f);
                    Slab(room-X*.717f+Y*1.416f,1.66f,2.842f,.234f,0xa29884);
                    Slab(room+X*2.51f+Y*1.415f,2.39f,2.838f,.23f,0xb2aa97);
                    Slab(room+X*.71f+Y*2.475f,1.242f,.696f,.23f,0x9a8f7d);
                    Slab(room+X*2.515f+Y*.52f+Z*.131f,2.391f,1.037f,.041f,
                        n==0?dirty:0x5b7669,n==0?chinaTile:dado);
                    for(int k=0;k<2;k++)Slab(room+X*(.11f+k*1.201f)+Y*1.079f+Z*.054f,.083f,2.152f,.17f,0x4e3b2d,wood);
                    Slab(room+X*.71f+Y*2.132f+Z*.071f,1.29f,.108f,.147f,0x533e2f,wood);
                    Slab(new V(-3.19f,y+.365f,-.08f),3.166f,.734f,.27f,0x938b73,limeCoat);
                    Slab(new V(-3.16f,y+2.591f,-.084f),3.178f,.445f,.278f,old,rough);
                    Slab(new V(-4.424f,y+1.553f,-.08f),.771f,1.652f,.271f,dirty);
                    Slab(new V(-2.115f,y+1.553f,-.08f),.682f,1.652f,.271f,0x98745f,redBrick);
                    Slab(new V(-3.252f,y+.724f,.053f),1.78f,.074f,.402f,old,rough);
                    if(n!=2){
                        Slab(new V(-3.317f,y+1.548f,-.113f),.063f,1.589f,.116f,frame,wood);
                        Slab(new V(-3.259f,y+1.934f,-.114f),1.61f,.065f,.102f,frame,wood);
                    }
                    // Snapped concrete floor strips, with an irregular sheared lip.
                    float h=y+lift-.089f;
                    Slab(new V(-.561f,h,-3.142f),8.934f,.178f,4.833f,0x746f62,rough);
                    Slab(new V(-3.383f,h,-.297f),3.347f,.187f,.964f,0x766f62,rough);
                    for(int i=0;i<17;i++){
                        float x=-1.544f+i*.33f;
                        float d=Clamp(.941f-.259f*n+.216f*Sin(x*2.61f+n)+R(-.152f,.157f),.11f,1.28f);
                        V edge=new V(x,h,d-.735f);
                        Slab(edge-Z*d*.5f,.331f,R(.162f,.201f),d,Pick(old,0x756c5e,stoneGrey),rough);
                        if(R()<.19f)Rods(edge,Z,2);
                    }
                    // Broken teeth at the remaining return, exposing the bond.
                    for(int i=0;i<31;i++){
                        if(n==2&&i>17)break;
                        float w=R(.073f,.357f)+.164f*Sin(i*.26f)+.13f;
                        Slab(new V(3.818f,y+.046f+i*.091f,w*.5f-.074f),.302f,.088f,w,Pick(0x87614c,0x714839,0x624938,0x95684e),rough);
                    }
                    Debris(new V(.791f,y+.032f,-1.004f),2.164f,34);
                }
                for(int i=0;i<37;i++){
                    float x=-4.845f+i*.236f;
                    int rows=(int)Max(0,2+2.65f*Sin(x*1.73f)+R(-1,2));
                    for(int k=0;k<rows;k++)
                        Slab(new V(x+(k%2)*.091f,floor+lift*3+.041f+k*.09f,-1.163f),.233f,.087f,.266f,Pick(0x926854,0x754e3d,old),rough);
                }
                Rods(new V(3.833f,floor+lift*3,-2.23f),Y,4);
                Rods(new V(-1.64f,floor+lift*3,-.224f),Y,3);
                Wire(new V(3.86f,6.365f,.04f),new V(-1.71f,3.516f,.211f),1.527f,.017f,ink);
                Wire(new V(-1.75f,6.456f,.156f),new V(-4.86f,9.31f,.132f),1.26f,.013f,ink);
                PipeDrop(-4.674f,7.185f,floor,0x695949,.162f);
                PlainBox(new V(1.79f,1.536f,-.24f),X*.522f,(Y-Z*.533f)*1.018f,Z*.073f,0x827966,rough);
            }

            static void FerryWindow(){
                Slab(new V(.16f,-.82f,-2.818f),6.979f,2.22f,5.98f,0x756f60,quayStone);
                Slab(new V(.16f,.279f,-2.73f),7.12f,.194f,6.378f,old,step);
                Slab(new V(-.051f,1.74f,-4.78f),6.643f,2.75f,.291f,0x938675,limeCoat);
                Slab(new V(-.604f,.956f,-4.617f),5.538f,1.185f,.037f,0x756c59,dado);
                Slab(new V(-.638f,2.412f,-4.604f),2.557f,.091f,.121f,frame,wood);
                Slab(new V(2.985f,1.674f,-4.561f),.421f,2.707f,.328f,0x8b7662,rough);
                Slab(new V(3.042f,1.27f,-3.884f),.263f,2.036f,1.192f,0x907666,redBrick);
                PipeDrop(2.724f,3.208f,.421f,0x685e52,-4.469f);
                Slab(new V(-3.169f,1.73f,-2.361f),.321f,2.72f,4.92f,0x96907d);
                Slab(new V(-.371f,.762f,-.065f),5.984f,.772f,.349f,0xb1ad97,chinaTile);
                Slab(new V(-.836f,2.789f,-.063f),5.088f,.616f,.341f,0xbab59e,chinaTile);
                Slab(new V(-2.744f,1.821f,-.06f),1.143f,1.367f,.346f,0xa7a389,chinaTile);
                Slab(new V(.817f,1.821f,-.061f),1.77f,1.376f,.339f,0xb5b49e,chinaTile);
                Slab(new V(-1.125f,1.136f,.219f),2.412f,.118f,.82f,0x85806c,step,.018f);
                for(int m=-8;m<=8;m++){
                    V p=new V(-1.12f+m*.124f,2.487f,.05f);
                    Tube(p,p-Y*(Abs(m)<=1?1.085f:1.32f)+Z*(m==4?.143f:0),.012f,0x43584c,steel,6);
                }
                for(float y=1.461f;y<2.4f;y+=.924f)Slab(new V(-1.124f,y,.075f),2.183f,.042f,.039f,0x405547,steel);
                Board(new V(-1.157f,2.797f,.163f),2.249f,.528f,4,0x2a554b,0xded4b6);
                PipeDrop(-2.971f,3.294f,.389f,0x787466,.177f);
                Slab(new V(-.84f,3.132f,-2.342f),5.343f,.189f,5.55f,0x726e63,rough);
                Slab(new V(-.836f,3.093f,.704f),5.387f,.144f,.644f,0x928770,rough);
                Slab(new V(-.833f,3.029f,.965f),5.37f,.126f,.117f,0x576964,dado);
                for(int i=0;i<12;i++){
                    float x=1.914f+.135f*i;
                    float h=Max(.123f,1.613f-.179f*i+R(-.294f,.175f));
                    Slab(new V(x,.33f+h*.5f,-3.012f),.137f,h,.25f,0x91634c,redBrick);
                }
                for(int i=0;i<17;i++){
                    float h=.085f*i+.398f,w=R(.143f,.39f)+.549f*Clamp01(1-i*.105f);
                    Slab(new V(1.659f+w*.5f,h,-.065f),w,.081f,.331f,Pick(0x824f3c,0x745242,0x93654f),rough);
                }
                V mark=new V(.762f,1.349f,.123f);
                Slab(mark,1.588f,.034f,.015f,0x973e2c,paint);
                Letters(mark+Y*.23f+Z*.012f,-X*1.36f,Y*.362f,10,0x923826);
                Rods(new V(1.758f,3.146f,.37f),X,3);
                Rods(new V(1.767f,3.149f,-1.382f),X,3);
                Wire(new V(1.797f,3.098f,-.282f),new V(1.921f,1.845f,-3.047f),.887f,.012f);
                Debris(new V(2.241f,.389f,-1.132f),1.237f,57);
                PlainBox(new V(2.184f,1.041f,-1.441f),(X-Y*.7f)*.868f,Y*.108f,Z*.463f,0x6c685e,rough);
            }
        }
    }
}
