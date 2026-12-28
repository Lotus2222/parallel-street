using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Spindle(V p,float h,float w){
            Tube(p,p+V.up*(h*.55f),w*.11f,0x513d2c,oak,9,.03f);
            Pod(p+V.up*h*.462f,w*.77f,h*.381f,w*.77f,0x34552f,hedge,13);
            Pod(p+V.up*h*.703f,w*.577f,h*.293f,w*.577f,0x416133,hedge,12);
            for(int i=0;i<14;i++){
                float t=i/14f;
                float r=w*(.857f-.631f*t*t);
                Bush(p+V.up*h*(.137f+.844f*t),new V(r,h*.117f,r),Pick(0x4d662d,0x344b2b,0x2e4c28),87,w*1.21f);
            }
        }
        static void Cupola(V p,float s){
            int verdigris=0x527e76;
            Turn(p,ivoryStone,s,48,7.57f,0,7.446f,.78f,6.85f,.95f,6.85f,4.88f,7.29f,5.05f,7.29f,5.55f,7.673f,5.73f);
            for(int j=0;j<24;j++){
                V dir=Polar(tau*j/24),side=V.Cross(dir,V.up);
                V q=p+6.87f*s*dir;
                Box(q+V.up*2.83f*s,.486f*s*side,V.up*1.63f*s,dir*.106f*s,0x314038,pane);
                V axis=p+Polar(tau*(j+.5f)/24)*6.97f*s;
                Tube(axis+V.up*s,axis+V.up*5.15f*s,.316f*s,pale,stone,9);
            }
            V basePoint=p+V.up*5.717f*s;
            Pod(basePoint,7.255f*s,8.69f*s,7.255f*s,verdigris,bronze,52);
            for(int i=0;i<20;i++){
                V n=Polar(tau*i/20),last=basePoint+n*7.28f*s;
                for(int j=1;j<=14;j++){
                    float a=j*.105f;V v=basePoint+(n*7.28f*Mathf.Cos(a)+V.up*8.716f*Mathf.Sin(a))*s;
                    Tube(last,v,.087f*s,0xbda571,brass,6);last=v;
                }
            }
            Disc(p+V.up*14.297f*s,1.962f*s,.625f*s,pale,stone);
            Disc(p+V.up*15.771f*s,1.39f*s,2.68f*s,0x2b3735,pane);
            for(int i=0;i<10;i++){
                V q=p+Polar(i*tau/10)*1.5f*s;Tube(q+V.up*14.5f*s,q+V.up*17.187f*s,.172f*s,pale,stone);
            }
            Disc(p+V.up*17.17f*s,1.926f*s,.413f*s,pale);
            Pod(p+V.up*17.34f*s,1.784f*s,1.621f*s,1.784f*s,verdigris,bronze,22);
            Tube(p+V.up*18.75f*s,p+V.up*21.18f*s,.233f*s,antique,brass,9,.036f*s);
            Pod(p+V.up*19.477f*s,.472f*s,.465f*s,.472f*s,antique,brass,12);
        }
        static void CourtBay(float x,float f,float w,float top,bool door){
            B(x,(top-4.6f)*.5f,f-5.53f,w+.05f,top+4.6f,10.91f,0xe5b27c,wall);
            if(door){
                B(x,2.118f,f,2.91f,4.29f,.282f,0x3c2922,oak);
                ArchFace(x,4.22f,f+.133f,1.44f,0x23272a,pane);
                Archivolt(x,4.22f,f+.186f,1.542f,.259f,pale);
            }else RomanWindow(x,3.16f,f+.066f,1.796f,3.257f,0,0,false);
            RomanWindow(x,8.357f,f+.056f,1.943f,3.136f,1,0,false);
            if(top>13)RomanWindow(x,12.62f,f+.056f,1.939f,1.551f,0,0,false);
            for(int j=0;j<2;j++){
                B(x,j==0?.411f:5.994f,f,w+.093f,.257f,.471f,ivoryStone,stone);
                B(x,top-.371f+.347f*j,f-4.983f,w+.159f,.316f,10.976f+.617f*j,pale,stone);
            }
            B(x,top+.412f,f-4.94f,w+.107f,.679f,10.33f,0xa8553d,tiles);
            V foot=new V(x-w/2,.26f,f+.329f);
            Turn(foot,pale,1,10,.592f,0,.55f,.678f,.42f,.89f,.34f,top-1.75f,.553f,top-1.61f,.587f,top-1.16f);
            B(foot.x,top-.633f,foot.z,1.27f,.576f,1.33f,ivoryStone,stone);
            Turn(foot+V.up*(top+.184f),pale,1,8,.409f,0,.293f,.418f,.489f,1.09f,.239f,1.392f,.264f,1.566f);
        }
        static void Giardino(Transform root){
            Folder("FO   Cortile d'acqua",root);
            Begin("FO   Piazza");
            Font(new V(0,Walk.PiazzaFloor,Walk.FountainZ),Walk.FountainScale);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<10;i++){
                    V p=new V(s*(13.75f+i*.767f),-9,54.75f+4.896f*i);
                    Spindle(p,R(6.55f,9.91f),R(.82f,1.377f));
                }
                for(int j=0;j<2;j++){
                    float x=s*12.88f,z=60.1f+26.19f*j;
                    B(x,-8.97f,z,17.56f,.131f,8.83f,0x718039,lawn);
                    for(int k=-1;k<=1;k+=2){
                        Border(x,-8.91f,z+k*4.26f,17.663f,.494f,.655f,0x405e29);
                        Border(x+k*8.561f,-8.91f,z,.519f,8.55f,.621f,0x405b2d);
                        V pot=new V(x+s*k*8.568f,-8.73f,z-4.256f);
                        Pod(pot+V.up*.872f,.739f,.736f,.741f,0x547638,hedge,15);
                    }
                    for(int j0=0;j0<29;j0++){
                        float a=tau*j0/29;
                        V v=new V(x+Mathf.Cos(a)*5.429f,-8.66f,z+Mathf.Sin(a)*2.219f);
                        Pod(v,.719f,.429f,.526f,0x46642b,hedge,8);
                        Bush(v,.39f*V.one,0xbd4231,29,.79f);
                    }
                }
                for(int i=0;i<9;i++)LowerTree(new V(s*R(24,36),-9,53.21f+5.93f*i),R(5,9),0x58722a);
            }
            for(int j=0;j<23;j++){
                float h=.188f*(j+1);
                B(0,-9+h*.5f,92+j*.373f,27,h,.381f,ivoryStone,stone);
            }
            B(0,-6.98f,116,137,4.6f,31.3f,sand,stone);
            for(int s=-1;s<=1;s+=2){
                B(31*s,-6.84f,97,35.09f,4.212f,9.413f,0xc7a072,stone);
                for(int j=0;j<8;j++){
                    V v=new V(s*(14+j*3.844f),-4.834f,92.731f);
                    Turn(v,pale,1.37f,12,.453f,0,.287f,.373f,.541f,.616f,.32f,1.25f,.442f,1.307f);
                    Pod(v+V.up*1.906f,.64f,.62f,.64f,0x335628,hedge,12);
                }
            }
            Finish();
            Begin("FO   Palazzo dei Delfini",0,-4.68f,112,180);
            for(int i=-10;i<=10;i++){
                float x=i*4.39f;
                float f=.00453f*x*x;
                CourtBay(x,f,4.39f,Mathf.Abs(i)<3?15:11.71f,Mathf.Abs(i)<=1);
            }
            for(int s=-1;s<=1;s+=2){
                float a=29.48f*s;
                B(a,13.99f,-1,7.963f,6.46f,8.318f,ivoryStone,stone);
                Cupola(new V(a,17.08f,-1),.447f);
                B(a,13.912f,3.267f,2.589f,3.24f,.256f,shadow,oak);
                ArchFace(a,15.525f,3.451f,1.275f,shadow,oak);
                Archivolt(a,15.525f,3.741f,1.419f,.31f,pale);
                for(int b=-1;b<=1;b+=2){
                    B(a+b*1.473f,13.942f,3.671f,.431f,3.34f,.657f,pale,stone);
                    B(a+b*3.419f,14.327f,3.411f,.678f,5.115f,.991f,pale,stone);
                }
                B(a,17.094f,3.58f,8.66f,.37f,1.29f,pale,stone);
                Turn(At(a,13.375f,3.789f),antique,1,18,.713f,0,.81f,.22f,.593f,.4f,.351f,1.441f,.031f,1.594f);
                Face(At(0,20.9f,2.661f),At(12.281f*s,15,2.661f),At(0,15,2.661f),ivoryStone,stone);
                Span(At(0,21.141f,2.683f),At(s*12.654f,15.27f,2.683f),.711f,.781f,pale,stone);
                Scroll(new V(s*3.667f,16.821f,2.789f),1.246f,s,pale);
                for(int j=0;j<3;j++){
                    float x=(2.24f+j*4.41f)*s;
                    Turn(new V(x,0,2.22f),pale,1,16,.876f,0,.851f,.621f,.674f,.937f,.562f,13.166f,.796f,13.433f,.957f,14.12f);
                    B(x,14.34f,2.22f,2.16f,.62f,2.162f,ivoryStone,stone);
                }
            }
            B(0,14.742f,1.81f,25.23f,.559f,3.24f,pale,stone);
            Pod(new V(0,17.276f,2.784f),1.704f,1.949f,.358f,antique,brass);
            Shell(new V(0,16.916f,3.221f),1.278f,pale);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<2;j++){
                    float u=s*(j==0?19.456f:39.532f);
                    Hip(u,11.961f,-4.21f,j==0?5.979f:5.432f,5.212f,2.613f,0x866853);
                    for(int t=-2;t<=2;t++){
                        float dx=u+t*1.934f;
                        Turn(new V(dx,11.846f,1.064f),pale,.781f,12,.415f,0,.371f,.317f,.61f,.832f,.31f,1.324f,.618f,1.457f);
                        Pod(new V(dx,13.161f,1.064f),.196f,.352f,.196f,antique,brass,10);
                    }
                }
            }
            Cupola(new V(0,15.328f,-8.66f),1.35f);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<4;i++){
                    float u=s*(2.18f+i*2.475f);
                    B(u,13.833f,1.26f,1.024f,.711f,2.46f,sand,stone);
                }
                Scroll(new V(s*1.982f,17.692f,3.01f),.813f,-s,pale);
            }
            Finish(false);
            for(int i=-1;i<=1;i+=2){
                Begin("FO   Wing "+i,i*38.3f,-8.94f,75.61f,-i*94);
                for(int j=-7;j<=7;j++)CourtBay(j*4.44f,1,4.44f,15.5f,j%5==0);
                for(int n=-3;n<=3;n++){
                    float u=n*8.941f;
                    B(u,15.773f,-4.131f,8.963f,.477f,9.739f,sand,stone);
                    if(n!=1&&n!=2)Hip(u,16.093f,-4.325f,4.453f,4.294f,1.825f,0x885b46);
                }
                Cupola(new V(12,15.94f,-6),.61f);Finish(false);
            }
        }
    }
}
