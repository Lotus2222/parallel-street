using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            static readonly V GripCentre=new V(19.56f,18.93f,4.73f);
            static void Torch(){
                CastGroup("beacon");
                V p=GripCentre;
                V At(float h)=>p+(Y+X*.071f)*h*1.132f;
                Tube(At(-4.445f),At(3.884f),1.037f,patina,oxide,32,1.293f,true);
                Tube(At(-5.26f),At(-4.441f),.212f,patina,oxide,24,1.052f,true);
                for(int i=0;i<3;i++)Ring(At(-4.228f+i*.298f),X*1.122f,Z*1.122f,i==1?.184f:.104f,0x718877,oxide,24);
                for(int i=0;i<17;i++){
                    V f=Rad(i*tau79/17);
                    Tube(At(-3.809f)+f*1.083f,At(3.092f)+f*1.24f,.058f,0x5f8268,oxide,6);
                }
                Tube(At(2.799f),At(5.734f),1.524f,patina,oxide,28,3.345f,true);
                Tube(At(5.731f),At(7.335f),3.285f,0x987849,copper,28,2.979f,true);
                Ring(At(3.033f),X*1.717f,Z*1.717f,.343f,0xac884c,copper);
                Ring(At(5.81f),X*3.373f,Z*3.373f,.281f,patina,oxide);
                Ring(At(7.363f),X*3.151f,Z*3.151f,.283f,patina,oxide);
                for(int i=0;i<22;i++){
                    V a=Rad(i*tau79/22);
                    Tube(At(5.825f)+a*3.243f,At(7.354f)+a*3.047f,.089f,patina,oxide,7);
                    Tube(At(3.277f)+a*1.819f,At(5.804f)+a*3.354f,.156f,patina,oxide,8);
                }
                Ring(At(5.893f),X*3.956f,Z*3.956f,.098f,0xbc8f48,copper,44);
                Ring(At(7.113f),X*3.956f,Z*3.956f,.091f,0x92764b,copper,44);
                for(int i=0;i<36;i++){
                    V d=Rad(tau79*i/36);
                    Tube(At(5.83f)+d*3.231f,At(5.91f)+d*3.957f,.073f,iron,steel,6);
                    Tube(At(5.898f)+d*3.956f,At(7.14f)+d*3.956f,.054f,patina,oxide,6);
                }
                for(int j=0;j<7;j++){
                    float a=j*tau79/6;
                    float h=j==0?7.744f:2.776f+1.874f*Sin(a*3.313f+.47f)+.811f;
                    V d=j==0?V.zero:Rad(a);
                    V Flame(float u,float v){
                        float f=1-v;
                        float r=(j==0?2.113f:.926f)*f*(1+.974f*Sin(v*PI));
                        float t=u*tau79;
                        float w=1+.11f*Cos(t*6+6*v);
                        return At(7.271f+v*h)+X*(Sin(v*PI*1.742f)*v*1.668f-v*v*.516f)
                               +d*(1.918f+.733f*Sin(v*5))+Rad(t+v*1.23f)*Max(.011f,r)*w;
                    }
                    Surface79(Flame,32,21,j%2==0?0xffb02c:0xf38319,971);
                }
                Finish();
            }
            // Cliff settlement. The upper landing runs into the cast sleeve.
            // Stairs link its watch office, boiler house and old road at the base.
            static void Refinery(){
                Begin("Fort - cliff works",2.36f,-7.291f,130.64f,180);
                void Frame(V p,float w,float d,int level){
                    Deck(p,w,d,redOx);
                    for(int k=-1;k<=1;k+=2)for(int s=-1;s<=1;s+=2){
                        V a=p+X*((w*.5f-.27f)*k)+Z*(s*(d*.5f-.257f));
                        Beam(a,a-Y*(p.y+5),.298f);
                        for(int i=0;i<level;i++){
                            float drop=p.y/level;
                            V b=a-Y*(i*drop);
                            Beam(b,b-Y*drop-X*k*(w-.54f),.147f,iron);
                            if(s==1)Beam(b,b-Y*drop-Z*(d-.514f),.148f,redOx);
                            if(k==1)Beam(b,b-X*(w-.54f),.211f,rust);
                        }
                    }
                    Fence(p+Z*(d*.5f-.17f)-X*(w*.5f-.21f),p+Z*(d*.5f-.17f)+X*(w*.5f-.21f),1.147f,yolk,8);
                }
                V shoulder=new V(16.982f,22.203f,5.433f);
                Frame(shoulder,10.161f,6.631f,5);
                Boxcar(shoulder+Y*1.782f+Z*1.409f,8.942f,3.272f,4.447f,redOx);
                Glass(shoulder+Y*1.87f+Z*1.647f,8.024f,1.687f,9,denim);
                Slab(shoulder+Y*3.426f,9.627f,.264f,5.016f,coal);
                Tower(shoulder+Y*3.541f+X*3.087f,5.252f,2.674f,ivory);
                V tank=new V(13.11f,11.236f,10.241f);
                Frame(tank,7.231f,6.156f,3);
                Tank(tank+Y*.164f,2.589f,5.419f,0xc58d36);
                Ladder(shoulder+X*4.581f+Z*3.329f-Y*23,24.171f,.964f);
                Deck(new V(17.153f,17.297f,5.738f),10.487f,6.707f,iron);
                Pipe(shoulder+X*3.61f+Z*3.36f,shoulder+X*3.61f+Z*3.36f-Y*24,.32f,redOx);
                Pipe(tank+Z*3.268f-X*2.475f,tank+Z*3.268f-X*2.475f-Y*15,.244f,china);
                V step=new V(12.271f,17.284f,9.393f);
                Steps(step,1,4.92f,8.402f);
                Steps(new V(20.683f,11.253f,9.467f),-1,6.023f,8.429f);
                Deck(new V(17.172f,11.216f,6.897f),9.697f,6.772f,iron);
                Boxcar(new V(18.842f,13.983f,7.913f),5.479f,5.173f,4.143f,denim);
                Glass(new V(18.352f,14.439f,8.096f),3.193f,1.584f,4);
                V outpost=new V(-11.816f,7.478f,5.136f);
                Frame(outpost,8.279f,6.397f,2);
                Tank(outpost-X*1.114f+Y*.166f,2.242f,5.032f,denim);
                Boxcar(outpost-X*1.018f-Y*1.718f+Z*3.103f,9.248f,2.91f,5.294f,redOx);
                Glass(outpost-X*3.147f-Y*1.45f+Z*3.374f,3.016f,1.293f,3);
                Ladder(outpost-X*3.705f+Z*3.446f-Y*9.825f,11.092f,.914f);
                Pipe(outpost+Z*3.427f+X*1.275f,outpost+Z*3.427f+X*1.275f-Y*10,.28f,redOx);
                Deck(outpost+X*4.181f,8.448f,2.231f,redOx);
                Fence(outpost+X*2.408f+Z*1.065f,outpost+X*8.373f+Z*1.065f,1,iron,6);
                Beam(outpost-Y*3.581f+X*3.772f,outpost+X*7.827f,.273f);
                // Radial braces enter the casting behind the service collar.
                V sleeve=new V(13.524f,25.431f,1.986f);
                for(int i=0;i<=11;i++){
                    float a=(i-5.5f)*.258f;
                    V end=sleeve+Z*Cos(a)*4.417f+X*Sin(a)*4.417f;
                    V next=sleeve+Z*Cos(a+.258f)*4.417f+X*Sin(a+.258f)*4.417f;
                    Beam(end,sleeve,.178f,rust);
                    Beam(end,next,.32f,coal);
                    Beam(end,end+Y*.96f,.088f,yolk);
                    Beam(end+Y*.961f,next+Y*.961f,.083f,yolk);
                    Beam(end,sleeve-Y*2.73f,.157f,iron);
                }
                V pin=new V(14.487f,29.441f,4.324f);
                Wire(pin,shoulder+X*4.584f+Y*3.467f+Z*1.115f,.441f,.107f);
                Wire(pin,tank+X*3.134f+Z*2.214f,1.182f,.081f);
                Tube(pin-Z*1.89f,pin+Z*.283f,.382f,rust,steel,10,-1,true);
                // The salvage crew has used the statue as a mast. A signal hut
                // and hand winch perch on the wrist, reached by a caged ladder.
                V perch=new V(14.574f,46.213f,4.541f);
                Deck(perch,6.297f,3.971f,iron);
                Fence(perch-X*3.065f+Z*1.823f,perch+X*3.097f+Z*1.823f,1.094f,yolk,7);
                Fence(perch+X*3.065f-Z*1.823f,perch+X*3.097f+Z*1.823f,1.094f,yolk,5);
                for(int s=-1;s<=1;s+=2){
                    V anchor=perch-X*2.746f+Z*(s*1.479f);
                    Beam(anchor,anchor-X*2.147f,.211f,rust);
                    Beam(perch+X*2.826f+Z*(s*1.477f),anchor-Y*3.256f,.235f,rust);
                    Beam(perch+X*1.107f+Z*(s*1.477f),anchor-Y*2.816f,.185f,iron);
                }
                Boxcar(perch+X*.406f+Y*1.256f+Z*.664f,2.611f,2.223f,2.218f,0xb5532b);
                Glass(perch+X*.382f+Y*1.514f+Z*.846f,2.084f,1.013f,3);
                Slab(perch+X*.202f+Y*2.419f,3.331f,.205f,2.827f,denim);
                Beam(perch+Y*2.4f,perch+Y*4.875f,.14f);
                for(int i=0;i<3;i++)Beam(perch+Y*(3.622f+.414f*i)-X*.702f,perch+Y*(3.622f+.414f*i)+X*.702f,.066f);
                V foot=new V(15.426f,25.682f,6.783f);
                Ladder(foot,21.443f,1.058f,rust);
                Beam(foot,foot-Z*2.223f,.267f);
                Beam(foot+Y*20.493f,foot+Y*20.493f-Z*2.144f,.193f);
                for(int i=0;i<9;i++){
                    V rail=foot+Y*(2.226f*i+1.229f);
                    Ring(rail,X*.754f,Z*.683f,.065f,iron,steel,14);
                    Beam(rail-Z*.313f,rail-X*(1.127f+.281f*i)-Z*3.222f,.134f,rust);
                }
                V winch=perch+X*2.279f;
                Beam(winch,winch+X*3.174f+Y*2.124f,.241f,yolk);
                Beam(winch-X*1.821f+Y*2.37f,winch+X*3.174f+Y*2.124f,.147f,iron);
                Wire(winch+X*3.174f+Y*2.124f,shoulder+X*4.41f+Y*3.61f,1.442f,.077f);
                Wire(winch-Y*.472f,shoulder-X*.771f+Y*3.471f,.763f,.068f);
                Wire(shoulder-X*.36f+Y*3.435f,perch-X*2.922f,1.773f,.054f);
                // The working face of the lift shaft, open on the north side.
                Boxcar(new V(17.023f,19.349f,7.414f),6.694f,3.951f,3.119f,0x817254);
                Glass(new V(16.147f,19.714f,7.664f),3.877f,1.637f,4);
                Boxcar(new V(19.227f,8.231f,7.514f),5.418f,5.743f,4.725f,0x464d47);
                Slab(new V(19.197f,3.114f,5.496f),5.934f,5.422f,4.083f,0x756451,cast);
                V fan=new V(19.553f,8.117f,7.674f);
                Tube(fan-Z*.251f,fan+Z*.176f,1.857f,coal,darkIron,19,-1,true);
                Ring(fan+Z*.229f,X*1.689f,Y*1.689f,.173f,silver,steel,22);
                for(int j=0;j<9;j++)Beam(fan+Z*.227f,fan+Z*.227f+Arc79(j*tau79/9)*1.644f,.291f,rust);
                Glass(new V(16.252f,22.014f,8.984f),2.663f,1.418f,3,denim);
                // Cantilevered hoist beside the tablet, with pulley, hook and loading stage.
                V dock=new V(-16.264f,7.493f,6.588f);
                V boom=dock-X*6.395f+Y*9.148f;
                Deck(dock,6.324f,3.232f,rust);
                Beam(dock-X*3.041f,dock+X*2.893f-Y*4.439f,.273f);
                for(int t=-1;t<=1;t+=2){
                    V side=Z*t*.864f;
                    Beam(dock+side,boom+side,.243f,yolk,enamel);
                    Beam(dock+side+X*2.477f,boom+side,.271f,yolk,enamel);
                    for(int j=0;j<7;j++){
                        V n=V.Lerp(dock,boom,j/7f);
                        V m=V.Lerp(dock+X*2.477f,boom,(j+1)/7f);
                        Beam(n+side,m+side,.124f,iron);
                    }
                }
                Tube(boom-Z*1.276f,boom+Z*1.276f,.396f,coal,steel,14,-1,true);
                Beam(dock+X*.21f,dock+X*.21f+Y*6.547f,.243f);
                Wire(boom,dock+X*.21f+Y*6.547f,.34f,.076f);
                Wire(dock+X*.21f+Y*6.547f,outpost+X*6.218f,.342f,.093f);
                for(int s=-1;s<=1;s+=2)Tube(boom+X*.254f*s,boom-Y*7.452f,.048f,coal);
                Ring(boom-Y*7.799f,X*.387f,Y*.394f,.105f,yolk,enamel,12);
                // Narrow gallery is carried on tabs riveted to the base of the mantle.
                V gallery=new V(4.817f,8.717f,10.887f);
                Deck(gallery,13.261f,2.186f,rust);
                Fence(gallery-X*6.501f+Z*1.046f,gallery+X*6.506f+Z*1.046f,1.236f,tan,10);
                for(int j=-1;j<=3;j++){
                    V tab=gallery+X*(j*2.488f-2.312f);
                    Beam(tab+Z,tab-Z*5.23f,.235f,iron);
                    Beam(tab+Z,tab-Z*4.432f-Y*2.471f,.151f,rust);
                }
                Pipe(gallery-X*6.57f+Z*.946f-Y*.412f,gallery+X*6.542f+Z*.946f-Y*.412f,.204f,redOx);
                Steps(gallery-Y*2.182f-X*.383f+Z*1.174f,1,2.182f,4.37f);
                // A former road portal, now built into the hem, anchors both
                // sides of the fort. Corrugated roofs step down to the old tarmac.
                for(int s=-1;s<=1;s+=2){
                    V a=new V(s*6.463f,1.771f,12.421f);
                    Slab(a-Y*3.141f,6.631f,10.597f,6.571f,0x977657,cast);
                    Boxcar(a+Y*3.497f+Z*3.038f,6.511f,2.648f,4.938f,s==1?denim:rust);
                    Glass(a+Y*3.583f+Z*3.273f,4.619f,1.224f,5);
                    Deck(a+Y*2.232f+Z*3.658f,6.786f,2.133f);
                    Fence(a+Y*2.386f+Z*4.561f-X*3.176f,a+Y*2.386f+Z*4.561f+X*3.176f,.941f,tan);
                    V b=a+X*6.7f*s;
                    Slab(b-Y*4.741f,7.446f,10.587f,4.822f,0x665246,cast);
                    Boxcar(b+Z*2.093f+Y*1.918f,7.824f,2.574f,4.728f,s==-1?china:redOx);
                    Glass(b+Z*2.277f+Y*1.838f,5.913f,1.183f,5);
                    V mast=b+Y*3.212f;
                    Beam(mast,mast+Y*4.561f,.132f);
                    Wire(mast+Y*4.496f,s==1?shoulder+Z*3.348f:outpost+Y*4.967f,1.683f,.063f);
                }
                Slab(new V(0,.118f,12.894f),6.787f,8.917f,3.187f,ink,darkIron);
                Slab(new V(0,4.698f,13.817f),7.637f,.759f,4.036f,rust);
                Sign(new V(0,4.409f,15.918f),"FREEPORT",7.193f,1.477f,yolk,ink);
                Finish();
            }
        }
    }
}
