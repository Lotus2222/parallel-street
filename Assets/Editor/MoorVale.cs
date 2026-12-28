using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static FellGround;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Moor {
            const int rubble=401, courses=402, ashlar=403, slate=404, wood=405, wrought=406,
                fenestra=407, fire=408, moss=409, turf=410, escarpment=411, gravel=412, setts=413,
                bark=414, twig=415, sedge=416, gorse=417, stream=418, spray=419, glow=420, ivy=421,
                peak=422, carving=423, still=424, flurry=425, ochre=426, tarn=427;
            const int soot=0x393738,granite=0x969183,stoneGrey=0x8b8980,peat=0x514133,ink=0x202525,
                rustIron=0x414442,reed=0x857752,brassGold=0xbda273,flame=0xffc371,umber=0x554536;
            static readonly V X=V.right,Y=V.up,Z=V.forward;
            static V A(float x,float y,float z)=>new V(x,y,z);
            static V Land(float x,float z)=>A(x,Slope(x,z),z);
            static void Start(string s,float x=0,float y=0,float z=0,float yaw=0)=>Begin("Fell   "+s,x,y,z,yaw);
            static float Noise(float x,float z)=>PerlinNoise(x+248,z+188);
            static void Strut(V a,V b,float thick,float wide,int colour,int kind){
                V axis=b-a;
                V right=V.Cross(axis.normalized,Abs(axis.normalized.z)>.98f?X:Z).normalized;
                Box((a+b)*.5f,axis*.5f,right*(thick*.5f),V.Cross(axis.normalized,right)*(wide*.5f),colour,kind);
            }
            static void Knot(V p,float radius,int c,int k)=>Tube(p-Y*radius*.62f,p+Y*radius*.62f,radius,c,k,9,radius*.76f,true);
            static void GroundCollider(){
                group.gameObject.layer=2;
                group.gameObject.AddComponent<MeshCollider>().sharedMesh=group.GetComponent<MeshFilter>().sharedMesh;
            }
            public static void Build(){
                Landscape();
                Hills();
                Scarp();
                Water();
                Crossing();
                Village();
                Church();
                Graveyard();Markers();
                Ruins();
                Border();
                Groves();
                Moorland();
                Weather();
            }
            // Continuous meshes for the eroded banks. The play area uses its actual
            // triangles as the ground. Mirrored cameras skip only the thin path overlay.
            static void Grid(int nx,int nz,System.Func<int,int,V> at,int colour,int k,bool smooth=true){
                int start=pts.Count;
                for(int z=0;z<=nz;z++)for(int x=0;x<=nx;x++){
                    V p=at(x,z);
                    V n=Y;
                    if(smooth){
                        V dx=at(Min(x+1,nx),z)-at(Max(0,x-1),z);
                        V dz=at(x,Min(z+1,nz))-at(x,Max(0,z-1));
                        n=V.Cross(dz,dx).normalized;if(n.y<0)n=-n;
                    }
                    Pt(p,n,colour,k);
                    if(z==0||x==0)continue;
                    int m=start+z*(nx+1)+x;
                    Tri(m-nx-2,m-1,m);Tri(m-nx-2,m,m-nx-1);
                }
            }
            static void Landscape(){
                Start("Fells and banks");
                Grid(192,224,(x,z)=>Land(-48+x*.5f,-16+z*.5f),0x77745c,turf);
                Finish();GroundCollider();
                for(int i=0;i<4;i++){
                    float x0=i==0?-48:i==1?48:i==2?-48:-172;
                    float z0=i==0?-120:i==2?96:-120;
                    float x1=i==1?172:i==3?-48:48,z1=i==0?-16:172;
                    Start("Slopes "+i);
                    Grid((int)(x1-x0),(int)(z1-z0),(x,z)=>Land(x0+x,z0+z)-Y*.12f,0x707359,turf);
                    Finish(false);
                }
                Start("Packhorse road");
                // The last courses are broken blocks modelled with the surviving span.
                Grid(24,129,(u,v)=>{
                    float z=-14+v*.5f;
                    float w=Lerp(2.5f+.19f*Sin(.32f*z)+.15f*Sin(1.41f*z),2.37f,Ease(38,42,z));
                    float x=(u/12f-1)*w;
                    return A(x,Feet(x,z)+.029f,z);
                },0x857e6e,setts);
                group.gameObject.layer=28;Finish(false);
                Start("Bounds");
                // The two shared Hill anchors close the road. Continue the rear
                // wall across the wider church fields, which stop at the river.
                foreach(int side in new[]{-1,1}){
                    Hit(side*25,0,-14,27,22,.35f);
                    Hit(side*38,-1,19,.54f,28,68);
                    for(int i=0;i<36;i++){
                        float x=side*(2.7f+i);
                        Hit(x,-5,Stream(x),1.02f,14,16.66f);
                    }
                }
                Finish(false);
            }
            // Four distinct ridgelines. The lowest saddle is aligned with
            // the scar bearing the keep. Long glacial slopes, short rock ribs.
            static float Ridge(float theta,int j){
                float t=theta*Rad2Deg;
                float Pass(float a,float w){float v=DeltaAngle(a,t)/w;return Exp(-v*v);}
                float valley=Pass(-11+1.7f*j,16.8f);
                float wall=Pass(-51+3*j,21)+.91f*Pass(36+5*j,25);
                float p=Cos(theta),q=Sin(theta);
                float rough=0;
                for(int o=0;o<7;o++){
                    float f=2.72f*Pow(2.09f,o);
                    rough+=(.37f-Abs(Noise(p*f+73*j,q*f)*2-1))*Pow(.491f,o);
                }
                float y=.055f+.047f*j+.107f*wall+.093f*rough+.029f*Sin(3*theta+j*4);
                return Max(.005f,y*(1-.64f*valley)-.031f*valley);
            }
            static void Hills(){
                for(int j=0;j<4;j++){
                    Start("Fold mountains "+j);
                    int count=1080;
                    float radius=173+71*j;
                    V Peak(int i,int l){
                        float t=2*PI*i/count;
                        float u=l/32f;
                        float a=t+.064f*(1-u)*Sin(t*4+j*2);
                        float x=Sin(a),z=Cos(a);
                        float f=Noise(x*5+32*j,z*5);
                        float b=Noise(x*13+2.33f*u,z*13+1.8f*u);
                        float dist=radius*(.455f+.449f*u+.195f*f+.049f*b);
                        float ht=Ridge(t,j);
                        float r=Noise(18*x+u*1.23f,18*z+j*7);
                        float y=radius*(ht-(1-u)*(.251f+.464f*ht)-.126f*(1-u)*(1-u));
                        y+=radius*((r-.48f)*.126f+(b-.51f)*.074f)*Sin(PI*u);
                        y+=radius*(Noise(68*x+u*5,68*z+3*u)-.5f)*.011f;
                        return A(x*dist,y,z*dist+21);
                    }
                    V[,] points=new V[count+1,33];
                    for(int k=0;k<=count;k++)for(int r=0;r<=32;r++)points[k,r]=Peak(k,r);
                    Grid(count,32,(u,v)=>points[u,v],j==0?0x42494b:j==1?0x494f56:0x505765,peak);
                    Finish(false);
                }
                Start("Valley floor");
                B(0,-34,42,600,1,620,0x666f70,tarn);Finish(false);
            }
            // A chipped, layered rock with one uphill shoulder and a slumped foot.
            static void Crag(V centre,V scale,int colour,int kind=escarpment,int sides=8){
                float start=R(0,tau),skew=R(-.33f,.36f);
                V rim=centre+Y*scale.y*R(.88f,1.11f)+X*scale.x*skew;
                V[] lo=new V[sides],hi=new V[sides],mid=new V[sides];
                for(int m=0;m<sides;m++){
                    float a=m*tau/sides+start;
                    V off=A(Cos(a)*scale.x,0,Sin(a)*scale.z);
                    lo[m]=centre+off*R(.76f,1.24f)-Y*scale.y*1.24f;
                    mid[m]=centre+off*R(.83f,1.12f)+Y*scale.y*R(-.19f,.38f);
                    hi[m]=centre+off*R(.45f,.89f)+Y*scale.y*R(.55f,.96f)+X*scale.x*skew;
                }
                for(int i=0;i<sides;i++){
                    int j=(i+1)%sides;
                    Quad(lo[i],mid[i],mid[j],lo[j],colour,kind);
                    Quad(mid[i],hi[i],hi[j],mid[j],colour,kind);
                    Face(hi[i],rim,hi[j],colour,kind);
                }
            }
            static void Scarp(){
                const float cx=-20,cz=164;
                Start("Basalt promontory",cx,0,cz);
                var seed=UnityEngine.Random.state;
                for(int r=0;r<251;r++){
                    float a=R(0,tau),dist=Sqrt(R()),x=dist*Cos(a)*43,z=dist*Sin(a)*26;
                    float h=19-31*Pow(dist,2.29f)+R(-4,3);
                    Crag(A(x,h-19,z),A(R(3,8),21,R(3,8)),Pick(0x45423b,0x494b43,0x41443e));
                }
                for(int s=-1;s<2;s+=2)for(int n=0;n<10;n++){
                    float x=(15.6f+R(-2,3.1f))*s;
                    Crag(A(x,-4f,-12+n*2.48f),A(R(3.6f,5.2f),R(22.2f,25.37f),R(3.4f,4.61f)),0x534e45);
                }
                B(0,0,0,30,34,17,0x494a43,escarpment);
                B(0,17,0,31,2.5f,17,0x555239,turf);
                for(int j=0;j<74;j++){
                    V q=A(R(-15.5f,15.5f),R(17,18),R(-8,8));
                    Crag(q,A(4,R(1.2f,2.88f),3),0x544f3d,turf);
                }
                B(-2,20,0,27,5.1f,12,stoneGrey,rubble);
                int c=0x71695e;
                for(int n=0;n<4;n++){
                    V p=A(n%2==0?-12:9.2f,17,n<2?-5:5);
                    float ht=new float[]{12,9,21,7}[n];
                    Tube(p,p+Y*ht,3.15f,c,courses,13,2.77f,true);
                    for(int m=0;m<12;m++){
                        float t=m*tau/12;
                        V q=p+Z*Cos(t)*2.78f+X*Sin(t)*2.78f;
                        if(m%3==1)B(q.x,ht+15,q.z,.62f,1.7f,.62f,ink,fenestra);
                        if(R()>.38f)B(q.x,ht+17,q.z,.73f,R(.74f,2.12f),.77f,c,ashlar);
                    }
                }
                for(int j=0;j<11;j++){
                    float h=R(4,10)*(j<5?1:.47f);
                    B(j*1.28f-6.8f,20+h*.5f,.5f,1.34f,h,1.3f,c,rubble);
                    if(j%3==0)B(j*1.28f-6.8f,19+h*.5f,-1.1f,1,h,2,c,ashlar);
                }
                B(-7.8f,28.2f,1.83f,4.26f,11.92f,5.18f,c,rubble);
                B(-4.81f,28f,2.3f,1.37f,12.1f,3.7f,c,rubble);
                B(-5.351f,33.7f,2.1f,3.39f,1.5f,2.33f,c,rubble);
                B(3.32f,24.73f,5.31f,1.51f,8.18f,1.17f,c,rubble);
                Arch(A(-.387f,28,5.31f),3.084f,3.415f,.82f,1.084f);
                for(int k=0;k<3;k++)B(-8.2f+1.3f*k,34.42f,2.2f,1.12f,R(1.4f,4),1.8f,c,rubble);
                for(int i=0;i<31;i++){
                    V q=A(R(-17,16),R(16.314f,18.61f),-9.54f+R(-1.5f,1.43f));
                    Crag(q,A(R(1.47f,3.45f),R(2,4),R(2,4)),0x555746);
                }
                UnityEngine.Random.state=seed;
                Finish(false);
            }
        }
    }
}
