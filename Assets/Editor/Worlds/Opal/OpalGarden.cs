using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        public static partial class Opal
        {
            public static void Garden(){
                Begin("Opal   The first wind cups");
                GardenCup(-7.89f,-1.23f,3.29f,1.13f,.44f);
                GardenHusk(-5.62f,.473f,.61f,-.47f);
                GardenHusk(-5.25f,1.346f,.29f,1.82f);
                Finish();

                Begin("Opal   Shellbacks with their young");
                GardenGrazer(-6.183f,7.324f,1.174f,2.473f,-.253f);
                GardenGrazer(-4.932f,8.436f,.71f,1.926f,.218f);
                GardenHusk(-4.838f,5.819f,.389f,2.061f);
                Finish();

                Begin("Opal   High parasol");
                GardenCup(-6.16f,15.464f,5.23f,1.409f,1.346f,1.93f);
                GardenHusk(-4.822f,16.104f,.423f,2.04f);
                Finish();

                Begin("Opal   Two generations of wind cups");
                GardenCup(8.108f,24.75f,3.945f,1.246f,3.37f);
                GardenCup(6.025f,26.468f,1.955f,.752f,3.961f);
                GardenHusk(4.837f,23.268f,.52f,.25f);
                Finish();

                Begin("Opal   Empty shells");
                GardenHusk(6.951f,37.868f,.764f,4.681f);
                GardenHusk(5.743f,37.394f,.421f,-1.571f);
                GardenHusk(6.631f,38.824f,.268f,-.25f);
                Finish();
            }

            // Use the same tangent plane for bellies, feet and the empty shells.
            static V GardenGround(float x,float z)=>new V(x,G(z),z);
            static V GardenAxis(float angle)=>new V(Sin(angle),-.072f*Cos(angle),Cos(angle)).normalized;

            // A closed sweep with one vertex at either pole. The normals follow
            // the bend as well as the varying width and depth of a section.
            static void GardenShape(V root,V tip,int sides,int rows,System.Func<float,float,V> point,
                    int colour,int kind,float shade,System.Func<float,float,int> paintAt=null){
                int first=pts.Count;
                V axial=(tip-root).normalized;
                Pt(root,-axial,Tone(colour,shade),kind);
                for(int i=1;i<rows;i++){
                    float t=(float)i/rows;
                    int tint=Tone(colour,shade+(1.034f-shade)*t);
                    for(int j=0;j<sides;j++){
                        float a=2*PI*j/sides;
                        V around=(point(t,a+.08f)-point(t,a-.08f)).normalized;
                        V along=(point(t+.012f,a)-point(t-.012f,a)).normalized;
                        Pt(point(t,a),V.Cross(around,along).normalized,paintAt==null?tint:paintAt(t,a),kind);
                    }
                }
                int end=pts.Count;
                Pt(tip,axial,colour,kind);
                for(int j=0;j<sides;j++){
                    int a=first+1+j,b=first+1+(j+1)%sides;
                    Tri(first,b,a);
                    for(int i=2;i<rows;i++){
                        Tri(a,b,b+sides);Tri(a,b+sides,a+sides);
                        a+=sides;b+=sides;
                    }
                    Tri(a,b,end);
                }
            }

            static void GardenOval(V p,V x,V y,V z,int col,int tag,int n=10){
                V Ring(float t,float a)=>p-y*Cos(PI*t)+(x*Cos(a)-z*Sin(a))*Sin(PI*t);
                GardenShape(p-y,p+y,n,n/2,Ring,col,tag,.781f);
            }

            static void GardenLeaf(V foot,V tip,V bend,V wide,float depth,int colour,int tag,int n=8){
                V axis=(tip-foot).normalized;
                V x=wide-axis*V.Dot(wide,axis),z=V.Cross(x,axis).normalized*depth;
                V Ring(float t,float a){
                    V mid=V.Lerp(foot,tip,t)+4*t*(1-t)*bend;
                    return mid+(x*Cos(a)-z*Sin(a))*Sin(t*PI)*(.698f+.67f*t);
                }
                GardenShape(foot,tip,n,n/2+2,Ring,colour,tag,.71f);
            }

            // Hollow the forward face of one ear instead of nesting a second
            // intersecting leaf inside it. The pale veins follow the curl.
            static void GardenEar(V foot,V tip,V bend,V span,V front){
                V axis=(tip-foot).normalized;
                V side=span-axis*V.Dot(span,axis);
                V face=V.Cross(axis,side).normalized;
                if(V.Dot(face,front)<0){side=-side;face=-face;}
                V Ring(float t,float a){
                    float v=Sin(a),s=Cos(a);
                    float hollow=Max(0,v)*SmoothStep(0,1,Clamp01((v-.57f)*3));
                    float lip=.091f*v-hollow*(.037f-.011f*Cos(5*a-PI*.5f));
                    V mid=V.Lerp(foot,tip,t)+4*t*(1-t)*bend;
                    return mid+(side*s+face*(lip*front.magnitude))*Sin(t*PI)*(.698f+.67f*t);
                }
                int Vein(float t,float a){
                    if(t<.16f||t>.9f||Sin(a)<.53f)return 0x327b87;
                    if(Sin(a)<.69f)return 0xffd291;
                    return Abs(Cos(a))<.08f?0xe4ecb8:0x8dd8ba;
                }
                GardenShape(foot,tip,20,12,Ring,0x327b87,403,.8f,Vein);
            }

            // One fluted surface appears as a flower, as armour and as a cast
            // shell. The raised ribs run continuously across the rolled rim.
            static void GardenShell(V p,V x,V y,V z,int ribs,float phase,int style){
                int n=ribs*4;
                float[] widths={0,.644f,.942f,1,.982f,.719f,.32f,.131f,0};
                float[] heights={-.392f,-.336f,-.168f,-.039f,.059f,.484f,.839f,.974f,1};
                int[] top=style==0?new[]{0x509e9d,0x86c6b0,0xa9d6b4}:
                          style==1?new[]{0xc95240,0xf28551,0xffac69}:new[]{0xc34f39,0xe86948,0xf49063};
                V Flute(int row,int j){
                    float a=2*PI*j/n,rad=widths[row];
                    float fold=Cos(a*ribs),wave=Sin(a*3+phase)+.57f*Sin(a*2-phase);
                    float span=rad*(1+.042f*wave+.029f*fold);
                    float lift=heights[row]+rad*(wave*.107f+fold*(row<3?.032f:.098f));
                    return p+span*(x*Cos(a)-z*Sin(a))+lift*y;
                }
                for(int j=0;j<n;j++){
                    int facet=j%4,flank=facet==1?0:facet==2?1:2;
                    Face(Flute(0,j),Flute(1,j+1),Flute(1,j),0x3b666c,401);
                    for(int i=1;i<7;i++){
                        int colour=i==1?0x538682:i==2?0x324f59:i==3?0xffdc96:
                                   i==6?0xffb268:top[flank];
                        int tag=i==1?403:i==2?401:i==3||i==6||style!=0?402:403;
                        Quad(Flute(i,j),Flute(i,j+1),Flute(i+1,j+1),Flute(i+1,j),colour,tag);
                    }
                    Face(Flute(7,j),Flute(7,j+1),Flute(8,j),0xffdb94,402);
                }
            }

            static void GardenGrazer(float x,float z,float scale,float bearing,float turn){
                V foot=GardenGround(x,z),up=new V(0,1,.072f).normalized;
                V near=GardenAxis(bearing),side=V.Cross(up,near);
                V a=side*scale,b=up*scale,c=near*scale;
                V Place(float dx,float dy,float dz)=>foot+a*dx+b*dy+c*dz;
                const int pearl=0xffe9bc,peach=0xffbe87,blue=0x378e93,black=0x203d52;
                bool young=scale<1;
                GardenOval(Place(0,.465f,-.07f),a*.528f,b*.365f,c*.722f,pearl,400,24);
                // Six soft feet, with the middle pair slightly wider than the others.
                for(int s=-1;s<=1;s+=2)for(int j=-1;j<=1;j++){
                    V pad=Place(s*(j==0?.393f:.299f),.137f,-.073f+j*.416f);
                    GardenOval(pad,a*.171f,b*.169f,c*.201f,0xe9b37e,402,16);
                }
                GardenLeaf(Place(0,.472f,-.606f),Place(-.248f,.719f,-1.184f),
                    a*.056f-b*.185f,a*.126f,.057f*scale,blue,403);
                GardenShell(Place(0,.759f,-.252f),a*.678f,b*(young?.334f:.471f),c*.773f,
                    young?7:9,.937f,young?0:1);

                V head=Place(0,.789f,.621f);
                V front=c*Cos(turn)+a*Sin(turn),right=a*Cos(turn)-c*Sin(turn);
                V Q(float u,float y,float w)=>head+right*u+b*y+front*w;
                GardenOval(head,right*.454f,b*.377f,front*.398f,pearl,400,32);
                for(int s=-1;s<=1;s+=2){
                    float lift=young?.707f:.578f+s*.064f;
                    V baseEar=Q(.248f*s,.183f,-.096f),tip=Q(s*.796f,lift,-.46f);
                    V curl=right*(s*.029f)+b*.081f+front*.115f;
                    V span=b*.186f-right*(s*.088f);
                    GardenEar(baseEar,tip,curl,span,front);
                    V gaze=front*.921f+right*(s*.39f),rim=right*.921f-front*(s*.39f);
                    V eye=Q(.196f*s,.039f,.354f);
                    float r=young?.093f:.079f;
                    GardenOval(eye,rim*r,b*(r*1.151f),gaze*.044f,black,401,20);
                    GardenOval(eye-rim*.023f+b*.029f+gaze*.039f,rim*.022f,b*.024f,gaze*.012f,
                        0xfff4cd,404,12);
                    GardenOval(eye+rim*.023f-b*.033f+gaze*.039f,rim*.011f,b*.011f,gaze*.008f,
                        0x81e6de,404,8);
                    GardenOval(Q(.293f*s,-.063f,.298f),rim*.062f,b*.028f,gaze*.017f,peach,402,14);
                    for(int i=0;i<3;i++){
                        float u=s*(.086f+.038f*i),v=.221f-.014f*i*i;
                        float w=.398f*Sqrt(1-u*u/(.454f*.454f)-v*v/(.377f*.377f));
                        float r0=.022f-i*.004f;
                        GardenOval(Q(u,v,w),right*r0,b*r0,front*r0,young?0x388b8d:0xf08c4f,402,10);
                    }
                    // The feelers lean at different angles on the parent and young.
                    V root=Q(s*.124f,.317f,.016f);
                    V end=Q(s*(young?.251f:.202f),young?.641f:.522f,.102f);
                    Tube(root,end,.018f*scale,black,401,7,.012f*scale);
                    GardenOval(end,right*.046f,b*.062f,front*.047f,0xff8050,402,14);
                }
                V Smile(int j){
                    float u=j*.029f,h=-.112f+.00232f*j*j;
                    return Q(u,h,.398f*Sqrt(1-u*u/(.454f*.454f)-h*h/(.377f*.377f))-.002f);
                }
                for(int j=-3;j<3;j++)Tube(Smile(j),Smile(j+1),.011f*scale,black,401,7,-1,j==-3||j==2);
            }

            static void GardenHusk(float x,float z,float size,float bearing){
                V p=GardenGround(x,z),n=new V(0,1,.072f).normalized;
                V along=GardenAxis(bearing),across=V.Cross(n,along);
                GardenShell(p+n*(size*.037f),across*size*.783f,n*size*.268f,along*size,7,bearing,2);
                V centre=p+n*(size*.287f);
                GardenOval(centre,across*(size*.153f),n*(size*.112f),along*(size*.169f),0x40777d,403,8);
            }

            static void GardenCup(float x,float z,float height,float size,float angle,float west=0){
                V foot=GardenGround(x,z);
                V drift=new V(Cos(angle),0,Sin(angle)),across=V.Cross(V.up,drift);
                // The tallest stalk bows away from the distant ring at the street entrance.
                V Stem(float t)=>foot-V.right*(west*t*t*t)+V.up*(height*t-.058f)+size*(drift*(t*.392f-.151f*Sin(t*PI*1.7f))+
                    across*(.078f*Sin(PI*t)));
                // Adjacent sections meet on horizontal rings even at the bend.
                float[] w={.198f,.122f,.079f,.061f,.058f,.063f,.074f,.111f,.244f};
                for(int i=0;i<8;i++){
                    V p=Stem(i/8f),q=Stem((i+1)/8f);
                    int first=pts.Count,col=i==7?0x407279:0x69aba0;
                    for(int j=0;j<10;j++){
                        float a=PI*j/5;
                        V d=drift*Cos(a)+across*Sin(a);
                        V tangent=across*Cos(a)-drift*Sin(a);
                        V wall=V.Cross(tangent,q-p+d*(size*(w[i+1]-w[i]))).normalized;
                        Pt(p+d*(size*w[i]),wall,col,403);
                        Pt(q+d*(size*w[i+1]),wall,col,403);
                        int e=first+2*j,f=first+2*((j+1)%10);
                        Tri(e,f,f+1);Tri(e,f+1,e+1);
                    }
                    if(i==2||i==5||i==7){
                        V collar=(q-p).normalized*.023f*size;
                        Tube(p-collar,p+collar,(w[i]+.019f)*size,0xffc478,402,10,-1,true);
                    }
                }
                for(int j=0;j<4;j++){
                    float a=j*1.571f+.121f;
                    V d=drift*Cos(a)+across*Sin(a);
                    float h=(j%2==0?.773f:.529f)*size;
                    GardenLeaf(foot-V.up*.044f,foot+d*size*.532f+V.up*h,
                        V.up*.131f*size-d*.127f*size,V.Cross(V.up,d)*(.125f*size),size*.064f,
                        j==1?0xee8c63:0x92bfa4,j==1?402:403);
                }
                V normal=(V.up-.217f*drift).normalized,axis=V.Cross(across,normal);
                V crown=Stem(1)+normal*(size*.068f);
                GardenShell(crown,across*size,normal*(size*.397f),axis*size*.861f,10,angle,0);
                GardenOval(crown+normal*(size*.404f),across*(size*.162f),normal*(size*.118f),
                    axis*(size*.162f),0xffdf92,404,10);
                for(int j=0;j<5;j++){
                    float a=2*PI*j/5+angle;
                    V d=across*Cos(a)+axis*Sin(a);
                    V bud=crown+size*(d*.536f-normal*(.294f+.097f*Sin(3*a)));
                    V joint=Stem(.906f)+d*size*.233f;
                    Tube(Stem(.847f),joint,.023f*size,0x396876,401,6);
                    Tube(joint,crown+d*(.623f*size),.021f*size,0x396876,401,6);
                    Tube(crown+d*(.536f*size),bud,.013f*size,0x396876,401,6);
                    GardenOval(bud,across*(size*.051f),V.up*(size*.098f),drift*(size*.051f),
                        j==0?0xffdf8f:0xf47f56,402,8);
                }
            }
        }
    }
}
