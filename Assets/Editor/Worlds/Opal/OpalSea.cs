using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Opal {
            const int milk=0xffebc9,china=0xf6dbb1,tea=0x347881,blue=0x334364,
                vermilion=0xe95d40, gold=0xfaa148,water=0x8cddce, sand=0xffbd7d;
            const int shell=400,seam=401,dye=402,glaze=403,lit=404;
            static readonly V I=V.right,J=V.up,K=V.forward;
            public static void Build(){
                var saved=mat;
                mat=studyOnly?new Material(Shader.Find("Lane/Opal")):Surface("Opal");
                Random.InitState(303);
                Sandsea();
                Ridges();
                Meridian();
                Relay();
                Harbour();
                Garden();
                Fleet();
                mat=saved;
            }

            // One continuous surface. Its strip under the shared collision plane has
            // exactly the same slope, even at the two changes of paving.
            static float Dune(float x,float z){
                float b=Max(Abs(x)-11,Max(z-52,-15-z));
                if(b<=0)return G(z);
                float k=SmoothStep(0,1,Clamp01(b/36));
                float u=z+.38f*x+7*Sin(.083f*x)+2.4f*Sin(.104f*z-.017f*x);
                float n=Sin(u*.138f)+.31f*Sin(.276f*u+.64f)+.45f*Sin(.081f*x-.028f*z);
                float h=-10.4f+2.29f*n+1.65f*Sin(.041f*x-.014f*z)+.66f*Cos(.18f*x+.061f*z);
                return Lerp(G(Clamp(z,-15,52)),h,k);
            }
            static void Sandsea(){
                Begin("Opal   Tidelands");
                // A dense centre, wider sampling out at the atmospheric cutoff.
                float Axis(int i,int near){
                    int n=Abs(i)-near;
                    return n<=0?i:Sign(i)*(near+n+n*n*.037f);
                }
                const int cols=235,rows=285;
                for(int j=0;j<rows;j++)for(int i=0;i<cols;i++){
                    float x=Axis(i-117,15),z=19+Axis(j-142,37);
                    V p=new V(x,Dune(x,z),z);
                    V n=new V(Dune(x-.35f,z)-Dune(x+.35f,z),.7f,Dune(x,z-.35f)-Dune(x,z+.35f));
                    Pt(p,n.normalized,sand,420);
                    if(i>0&&j>0){
                        int d=pts.Count-1;
                        Tri(d-cols-1,d-1,d);Tri(d-cols-1,d,d-cols);
                    }
                }
                Finish(false);
                group.GetComponent<MeshRenderer>().receiveShadows=true;

                Begin("Opal   Sounding line");
                // Fine seams are drawn in the material. The raised inlays and
                // broken verge have their own cross-sections, never coplanar.
                foreach(int side in new[]{-1,1}){
                    float x=3.18f*side;
                    for(int j=0;j<23;j++){
                        if((j+side+1)%7==3)continue;
                        float z=-12.5f+2.85f*j;
                        V slope=K-.072f*J;
                        V p=P(x,z);
                        float half=j==0?.995f:j==22?1.324f:1.405f;
                        Box(p+J*.034f,I*.123f,J*.124f,slope*half,china,shell);
                        if(j%3==2){
                            // The enamel sits in a dark shoe let into the kerb.
                            Box(p+.159f*J,I*.096f,.014f*J,slope*.651f,blue,seam);
                            Box(p+.175f*J,I*.081f,.012f*J,slope*.59f,tea,glaze);
                            Box(p+.176f*J+slope*.503f,I*.076f,.016f*J,slope*.036f,gold,dye);
                        }
                    }
                }
                // Both pairs of gauges stand outside the last reachable footfall.
                foreach(float x in new[]{-3.41f,3.41f}){
                    V gauge=P(x,51.956f);
                    Tube(gauge-J*.18f,gauge+J*.82f,.33f,china,shell,20,.16f,true);
                    Disc(gauge+J*.856f,.183f,.082f,blue,seam,24);
                    Disc(gauge+J*.93f,.123f,.073f,water,lit,24);
                    Disc(gauge+J*.707f,.199f,.051f,vermilion,dye,24);
                    for(int i=0;i<5;i++){
                        float h=.178f+.076f*i;
                        V mark=gauge+h*J-(.33f-.17f*(h+.18f))*K;
                        Box(mark,I*(i%2==0?.078f:.047f),J*.011f,K*.016f,blue,seam);
                    }
                    Tube(P(x,-14.14f,-.2f),P(x,-14.14f,1.46f),.512f,china,shell,18,.28f,true);
                }
                Box(P(0,52.097f,.26f),I*3.21f,J*.32f,K*.209f,china,shell);
                B(0,G(52.097f)+.59f,52.097f,6.446f,.072f,.452f,tea,glaze);
                B(0,G(-14.2f)+.646f,-14.2f,6.31f,.09f,.6f,tea,glaze);
                for(int j=-2;j<=2;j++){
                    V p=P(j*1.07f,-13.919f,.341f);
                    Arch(p,I,J,.176f,.046f,.068f,blue,seam,22,.23f,5.93f);
                    Tube(p,p+K*.057f,.058f,gold,dye,12,-1,true);
                }
                Box(P(0,-14.2f,.27f),I*3.1f,J*.34f,K*.27f,china,shell);
                Finish();
            }

            // Flat-topped wind-cut sandstone. Match landmarks on the way back
            // without mirroring the skyline across the travel axis.
            static void Ridges(){
                Begin("Opal   Beyond the sea of sand");
                void Mesa(float x,float z,float radius,float h,int col){
                    const int n=13;
                    V center=new V(x,-15,z);
                    float fall=R(.49f,1.36f);
                    V[] edge=new V[n];
                    for(int i=0;i<n;i++){
                        float t=i*tau/n+R(-.113f,.113f);
                        edge[i]=new V(Cos(t),0,Sin(t)*fall)*R(.832f,1.09f);
                    }
                    float[] y={0,.29f,.42f,.446f,.47f,.88f,.92f,.983f,1};
                    float crest=R(.26f,.86f);
                    float[] size={1.48f,1.07f,.774f,.781f,.683f,crest-.037f,crest+.012f,crest,crest*.89f};
                    V ring(int k,int i)=>center+(J+I*.061f)*(h*y[k])+edge[i%n]*radius*size[k];
                    for(int j=1;j<y.Length;j++)for(int i=0;i<n;i++){
                        int c=j==3||j==6?Tone(col,.75f):j==8?0xffd18c:j==2?Tone(col,.89f):col;
                        Quad(ring(j-1,i),ring(j,i),ring(j,i+1),ring(j-1,i+1),c,421);
                    }
                    for(int i=1;i<n-1;i++)Face(ring(8,0),ring(8,i+1),ring(8,i),0xffdc9a,421);
                }
                for(int k=0;k<37;k++){
                    float t=tau*(k+R(-.25f,.25f))/37,r=R(248,397);
                    if(Cos(t)>.72f&&Sin(t)>-.43f)continue;
                    float h=R(19,53);
                    Mesa(r*Sin(t),r*Cos(t)+27,R(13,63),h,Pick(0xcb8f86,0xffad7a,0xda8974,0xe79575));
                }
                // A low, interrupted blue escarpment behind the salt plain.
                for(int j=0;j<2;j++){
                    V last=default;
                    for(int u=0;u<=256;u++){
                        float t=tau*u/256,r=295+j*91+9*Sin(9*t);
                        float h=4+8*j+6*Sin(11*t)+4*Cos(29*t+.5f*j)+3*Sin(61*t);
                        V at=new V(r*Sin(t),h,27+r*Cos(t));
                        if(u>0)Quad(last,at,at-J*71,last-J*71,j==0?0x9584af:0x827da8,422);
                        last=at;
                    }
                }
                Mesa(105,134,24,25,0xee8964);
                Mesa(89,133,9,22,0xe57f63);
                Mesa(-99,98,29,33,0xe98f65);
                Mesa(-72,105,11,26,0xd37962);
                Mesa(-53,-69,25,48,0xf59361);
                Mesa(64,-44,21,29,0xf29963);
                Mesa(36,-104,6,41,0xd77458);
                Mesa(-104,10,19,22,0xe78464);
                Mesa(105,16,13,35,0xe78464);
                // The talus below the sandstone is broken in runs, with a
                // clean strip on both sides of the walking surface.
                for(int j=0;j<36;j++){
                    float a=(j%2==0?1:-1)*R(12,110),b=R(-54,126);
                    for(int r=0;r<11;r++){
                        float x=a+R(-1.5f,1.5f),z=b+R(-6,6),size=R(.24f,1.65f);
                        V bottom=new V(x,Dune(x,z),z);
                        Tube(bottom-J*size*1.3f,bottom+J*size*.56f+I*size*.18f,size,Pick(0xca7558,0xf59864,0xffb179),421,6,size*.44f,true);
                    }
                }
                Finish(false);
            }

            // A segmented, hollow wheel. Its sections have an actual inner wall
            // and bevel. Slender bands on different depth planes read in profile.
            static void Arch(V p,V x,V y,float radius,float width,float depth,int col,int kind,int count,
                             float a=0,float b=tau,float gap=0){
                V f=V.Cross(x,y).normalized;
                V D(float t)=>x*Cos(t)+y*Sin(t);
                for(int j=0;j<count;j++){
                    V u=D(Lerp(a,b,(j+.5f*gap)/count)),v=D(Lerp(a,b,(j+1-.5f*gap)/count));
                    V i=u*(radius-width),k=v*(radius-width),o=u*radius,l=v*radius,t=f*(depth*.5f);
                    Quad(p+i+t,p+o+t,p+l+t,p+k+t,col,kind);
                    Quad(p+k-t,p+l-t,p+o-t,p+i-t,col,kind);
                    Quad(p+o-t,p+l-t,p+l+t,p+o+t,Tone(col,.936f),kind,(u+v).normalized);
                    Quad(p+k-t,p+i-t,p+i+t,p+k+t,Tone(col,.73f),kind,-(u+v).normalized);
                    if(gap>0||j==0&&b-a<tau)Quad(p+i-t,p+o-t,p+o+t,p+i+t,blue,seam);
                    if(gap>0||j==count-1&&b-a<tau)Quad(p+l-t,p+k-t,p+k+t,p+l+t,blue,seam);
                }
            }
            static void Pearl(V at,float r,int c,int kind){
                const int n=40;
                V D(float y,int i)=>at+r*(J*Sin(y)+Polar(tau*i/n)*Cos(y));
                for(int l=0;l<=24;l++)for(int i=0;i<n;i++){
                    V p=D((l-12)*PI/24,i);
                    Pt(p,(p-at).normalized,c,kind);
                    if(l==0)continue;
                    int b=pts.Count-1,e=b+(i==n-1?1-n:1);
                    if(l!=1)Tri(b-n,b,e-n);
                    if(l!=24)Tri(e-n,b,e);
                }
            }
            static void Meridian(){
                Begin("Opal   The tidal engine",-24,-13,149,153);
                // Piers draw a long diagonal towards a suspended aperture.
                // The only centre of mass in its opening is an unmoored seed.
                V c=J*44;
                V x=I*.985f+J*.173648f,y=J*.985f-I*.173648f;
                for(int s=-1;s<=1;s+=2){
                    V foot=I*(s*19.5f)-J*3.7f;
                    V top=c+x*(s*16.4f)-y*13.7f;
                    V dir=(top-foot).normalized;
                    Tube(foot,top,7.43f,milk,shell,10,3.67f,true);
                    Tube(foot+J*5,top-K*2.4f,4.13f,tea,glaze,12,1.64f,true);
                    for(int i=0;i<7;i++){
                        float f=.38f+i*.056f;
                        V band=V.Lerp(foot,top,f);
                        Tube(band,band+dir*(i==3?1.04f:.23f),Lerp(7.43f,3.67f,f)+.15f,i==3?vermilion:blue,i==3?dye:seam,10);
                    }
                    Tube(foot,foot+J*9,11.22f,china,shell,12,8.5f,true);
                    V m=V.Lerp(foot,top,.782f)+K*4.23f;
                    Tube(m-K*1.22f,m+K*1.5f,2.276f,blue,seam,16,2.18f,true);
                    Tube(m+K*1.48f,m+K*1.83f,1.646f,water,lit,24,1.21f,true);
                    // Tall, recessed spines and a hanging service spine give
                    // the pier a readable scale from street level.
                    for(int i=-1;i<=1;i++){
                        V start=foot+I*(i*.83f)+J*8.9f+K*6.59f;
                        V end=top+I*(i*.66f)-J*1.42f+K*3.79f;
                        Tube(start,end,i==0?.226f:.126f,i==0?vermilion:blue,i==0?dye:seam,8);
                        for(int j=0;j<6;j++){
                            V p=V.Lerp(start,end,.17f+j*.104f);
                            Tube(p-K*.81f,p+K*.162f,.238f,blue,seam,8,.179f,true);
                        }
                    }
                    for(int i=0;i<18;i++){
                        float t=tau*i/18;
                        V dir2=Polar(t),u=Polar(t+PI/2);
                        Box(foot+J*6.56f+dir2*9.31f,u*.893f,J*.742f,dir2*.342f,tea,glaze);
                    }
                    Disc(foot+J*7.56f,9.29f,.37f,gold,dye,18);
                    Disc(foot+J*6.43f,9.53f,.29f,blue,seam,18);
                }
                Arch(c,x,y,22.64f,5.42f,6.38f,tea,glaze,116);
                Arch(c,x,y,23,3.72f,7.28f,milk,shell,52,0,tau,.04f);
                Arch(c+K*3.68f,x,y,22.53f,.37f,.26f,gold,dye,104);
                Arch(c,x,y,19.156f,.86f,7.62f,vermilion,dye,80,0,tau,.056f);
                Arch(c,x,y,16.484f,.513f,1.49f,milk,shell,144);
                for(int j=0;j<14;j++){
                    float t=j*tau/14;
                    V u=x*Cos(t)+y*Sin(t),v=x*(-Sin(t))+y*Cos(t);
                    Box(c+u*16.879f,u*.674f,v*.119f,K*.515f,tea,glaze);
                    if(j%2==0)Box(c+u*22.31f,u*1.301f,v*.638f,K*3.984f,milk,shell);
                }
                // A heavy asymmetric dorsal keel and a fine antenna break the circle.
                V mast=c+x*19.76f;
                Tube(mast+J*(-8),mast+J*19,3.45f,milk,shell,8,1.807f,true);
                Tube(mast+J*18.76f,mast+J*21,1.956f,vermilion,dye,8,1.56f,true);
                Tube(mast+J*21,mast+J*31,.512f,blue,seam,8,.167f);
                for(int j=0;j<5;j++)Disc(mast+J*(13.5f+j*.58f),2.37f,.254f,tea,glaze,12);
                for(int j=0;j<52;j++){
                    float t=(j+.5f)*tau/52;
                    V u=x*Cos(t)+y*Sin(t),v=-x*Sin(t)+y*Cos(t);
                    Box(c+u*20.64f+K*3.659f,u*.516f,v*.089f,K*.071f,tea,glaze);
                    if(j%3==0)Box(c+u*20.63f+K*3.667f+v*.428f,u*.232f,v*.093f,K*.073f,vermilion,dye);
                }
                Arch(c+K*3.795f,x,y,21.6f,.098f,.236f,tea,glaze,130);
                Arch(c+K*3.795f,x,y,19.56f,.097f,.219f,tea,glaze,130);
                Pearl(c,6.86f,0xf68142,402);
                Arch(c,(x+.37f*y).normalized,(K+.16f*y-.06f*x).normalized,9.5f,.765f,.25f,blue,seam,88);
                Arch(c,(x+.37f*y).normalized,(K+.16f*y-.06f*x).normalized,11.74f,.24f,.15f,milk,shell,102);
                for(int j=-1;j<=1;j++)Disc(c+J*(j*.48f),7.03f,.178f,j==0?milk:vermilion,dye,56);
                Finish(false);

                Begin("Opal   Wind wells");
                // Distant instruments with different silhouettes and a few cerulean
                // inhabited strata between unbroken expanses of stone.
                void Well(float a,float b,float h,float r){
                    V p=new V(a,-16,b);
                    Tube(p,p+J*h,r*1.16f,milk,shell,14,r*.44f,true);
                    for(int i=0;i<3;i++){
                        V q=p+J*(h-r*(2.1f-.58f*i));
                        Disc(q,r*(1.49f-i*.272f),r*.38f,i==1?tea:china,i==1?glaze:shell,24);
                        Disc(q+.21f*r*J,r*(1.56f-i*.272f),r*.087f,vermilion,dye,24);
                    }
                    Tube(p+J*h,p+J*(h+r*2),.09f*r,blue,seam,8,.055f*r);
                    Disc(p+J*(h+1.07f*r),r*.425f,.117f*r,gold,dye,16);
                }
                Well(35,178,28,4.3f);Well(45,182,34,3.4f);
                Well(-98,174,55,6.7f);Well(-86,169,35,3.1f);
                Well(-21,-113,44,11);Well(-2,-119,30,6);
                Well(-64,1,33,5);Well(97,-11,50,10);
                for(int i=0;i<27;i++){
                    float a=R(-87,49),b=R(188,229);
                    if(Abs(a)<14)continue;
                    V p=new V(a,-15,b);
                    float h=R(10.6f,19),r=R(2.1f,5.4f);
                    Tube(p,p+J*h,r,milk,shell,12,r*.85f,true);
                    Disc(p+J*(h-.781f),r*.932f,.658f,tea,glaze,12);
                    Tube(p+J*h,p+J*(h+r*.52f),r*.84f,china,shell,12,r*.39f,true);
                    if(i%4==0)Tube(p+J*h,p+J*(h+r*2.1f),.32f,blue,seam,6,.12f,true);
                }
                Finish(false);
            }

            static void Relay(){
                Begin("Opal   Instruments in the sand");
                void Post(float side,float z,float h){
                    // Leave clear sand around the whole foot, including the
                    // downhill edge. The vane rotates to face the approach.
                    V at=P(side*3.81f,z);
                    Tube(at-J*.18f,at+J*.55f,.43f,china,shell,16,.303f,true);
                    Disc(at+J*.489f,.334f,.042f,blue,seam,16);
                    Tube(at+J*.41f,at+J*(h-.057f),.226f,tea,glaze,16,.12f,true);
                    for(int i=0;i<3;i++)Disc(at+J*(.621f+i*.086f),.24f,.045f,milk,shell,14);
                    Disc(at+J*(h-.256f),.29f,.126f,vermilion,dye,20);
                    Disc(at+J*(h-.185f),.242f,.039f,blue,seam,20);
                    V mid=at+J*(h+.31f);
                    V up=(I-K*(side*.54f)).normalized;
                    V normal=V.Cross(up,J);
                    Arch(mid,up,J,.431f,.098f,.176f,milk,shell,44,.16f,tau-.4f);
                    Arch(mid,up,J,.349f,.038f,.129f,tea,glaze,44,.2f,tau-.44f);
                    Arch(mid,up,J,.436f,.112f,.184f,vermilion,dye,5,.95f,1.41f);
                    // Both faces share a spindle and dial with a tapered needle.
                    Tube(mid-.354f*J,mid,.026f,blue,seam,8);
                    Tube(mid-.074f*normal,mid+.074f*normal,.112f,blue,seam,20,-1,true);
                    Tube(mid-.093f*normal,mid+.093f*normal,.085f,water,lit,20,-1,true);
                    float bearing=.39f+.033f*(z+6);
                    Tube(mid+.068f*up,mid+.267f*(up*Cos(bearing)+J*Sin(bearing)),.037f,gold,dye,8,.008f,true);
                    for(int i=0;i<10;i++){
                        float t=1.67f+i*.237f;
                        V ray=up*Cos(t)+J*Sin(t),tangent=J*Cos(t)-up*Sin(t);
                        Box(mid+ray*.382f,ray*(i%3==0?.039f:.022f),tangent*.009f,normal*.095f,blue,seam);
                    }
                }
                Post(-1,-5.61f,2.48f);Post(1,10.82f,1.47f);
                Post(-1,21.56f,2.38f);Post(1,31.72f,1.55f);
                Post(-1,39.42f,1.61f);Post(1,45.84f,2.26f);
                Finish();
                Begin("Opal   Half-submerged archive");
                void Bone(float a,float z,float r,float angle,float tilt){
                    V side=Polar(angle),normal=V.Cross(side,J);
                    V origin=new V(a,Dune(a,z)-r*.184f,z);
                    V up=(J+normal*tilt).normalized;
                    Arch(origin,side,up,r,r*.26f,r*.429f,china,shell,24,-.47f,3.56f,.026f);
                    Arch(origin,side,up,r*.766f,r*.061f,r*.291f,tea,glaze,46,-.51f,3.64f);
                    Arch(origin,side,up,r*1.009f,r*.106f,r*.449f,vermilion,dye,12,.97f,1.52f);
                    for(int i=0;i<12;i++){
                        float t=i*PI/12;
                        V d=side*Cos(t)+up*Sin(t);
                        Tube(origin+d*(r*.66f),origin+d*r*.77f,r*.028f,blue,seam,8,r*.036f,true);
                    }
                }
                Bone(25,82,7.4f,-.65f,-.22f);
                Bone(35,84,5.7f,-.55f,-.07f);
                Bone(44,89,4.1f,-.44f,.27f);
                Bone(-22,61,6.14f,1.09f,.4f);
                Bone(-27,31,9.16f,1.8f,-.18f);
                Bone(30,-20,14,1.18f,.178f);
                Bone(-16,-37,11.9f,-.53f,-.135f);
                Finish();
            }
        }
    }
}
