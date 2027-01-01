using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Sand banks cross the surface of a subsided two-lane highway.
            static float Grade79(float z)=>-6.36f-.69f*SmoothStep(0,1,InverseLerp(64,106,z))+.146f*Sin(z*.371f);
            static float Spine(float z)=>.041f*(z-67)+2.44f*Sin((z-57)*.095f);
            static V Dune(float x,float z){
                float roadEdge=Abs(x-Spine(z));
                float h=-7.414f+1.053f*Sin(.213f*x+.186f*z)+.487f*Cos(x*.376f-.168f*z);
                h+=(3.246f*Sin(.071f*x-.139f*z)+.72f*Sin(x*.157f+z*.312f))*SmoothStep(0,1,InverseLerp(54,87,z));
                float mask=SmoothStep(0,1,InverseLerp(2.55f,13,roadEdge));
                float bank=Grade79(z)-.374f+.45f*Sin(z*.597f+x*.47f)+.159f*Cos(x*1.376f-z*.21f)+.041f*roadEdge;
                float elevation=Lerp(bank,h,Max(mask,InverseLerp(110,123,z)));
                return new V(x,elevation+.064f*Sin(x*2.12f+z*1.41f),z);
            }
            static void Desert(){
                Begin("Fort - salt basin");
                // Concentrate surface samples where silhouettes meet the road.
                V Surface(float u,float v){
                    float t=u*2-1;
                    return Dune(t*(45+126*t*t),51.763f+v*(59+89*v));
                }
                Surface79(Surface,184,107,0xd2aa6d,sandBed);
                Slab(new V(0,-7.492f,51.944f),34,7.279f,1.267f,0x8c7054,cast);
                for(int j=0;j<45;j++){
                    float z=54.31f+j*1.34f;
                    V Lane(float x,float d)=>new V(Spine(z+d)+x,Grade79(z+d)-x*.021f,z+d);
                    float l=R(-3.971f,-3.191f),r=R(3.412f,3.983f);
                    Quad(Lane(l,0),Lane(r,0),Lane(r,1.34f),Lane(l,1.34f),0x52463a,cast);
                    if(j%4!=0)for(int m=-1;m<=1;m+=2){
                        float k=.104f*m;
                        Quad(Lane(k-.049f,0)+Y*.018f,Lane(k+.049f,0)+Y*.018f,Lane(k+.049f,1.34f)+Y*.018f,Lane(k-.049f,1.34f)+Y*.018f,0xc18a43,paintMetal);
                    }
                    if(j%3==0)for(int m=-1;m<=1;m+=2){
                        V p=Lane(m*4.224f,0);
                        // Leave breaches wherever the wrecks broke through the rail.
                        if(m<0&&j>=6&&j<=15||m>0&&j>=9&&j<=12||j>=18&&j<=24)continue;
                        Beam(p-Y*1.817f,p+Y*.827f,.139f,iron);
                        V end=Lane(m*4.224f,4.027f);
                        if(j<42&&j!=15&&!(m<0&&j==3)&&!(m>0&&j==6)){
                            Beam(p+Y*.714f,end+Y*.714f,.159f,lime);
                            Beam(p+Y*.434f,end+Y*.434f,.073f,iron);
                        }
                        Slab(p+Y*.86f,.174f,.131f,.128f,redOx,paintMetal);
                    }
                }
                // Discrete heaps of torn sheet metal, concrete and exposed rock.
                for(int i=0;i<426;i++){
                    float z=R(55,122),x=Spine(z)+Pick(-1,1)*R(4.683f,29);
                    V p=Dune(x,z);
                    float w=R(.074f,1.52f);
                    if(Abs(x)<9)w*=.32f;
                    float h=R(.233f,.71f)*w,rot=R(0,tau79);
                    int col=Pick(0x947450,0x825e40,0xad895c,0xc19762,0xb5875d);
                    V peak=p+Y*h+Rad(rot)*w*.213f;
                    V start=Rad(rot)*w;
                    V prev=start;
                    for(int k=1;k<=7;k++){
                        V q=k==7?start:Rad(rot+tau79*k/7)*w*R(.632f,1.09f);
                        V l=p+prev-Y*.444f,r=p+q-Y*.444f;
                        V a=peak+prev*.522f-Y*h*.23f,b=peak+q*.522f-Y*h*.23f;
                        Quad(l,r,b,a,col,cast);Face(a,b,peak,col,cast);
                        prev=q;
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    V tap=new V(s*16.843f,-4.936f,92.247f);
                    Pipe(new V(s*5.317f,-5.167f,52.173f),tap,.362f,rust);
                    Pipe(tap,tap-Y*8,.362f,rust);
                    for(int i=0;i<=8;i++){
                        V p=V.Lerp(new V(s*5.317f,-5.167f,52.173f),tap,i/8f);
                        Beam(p,p-Y*7.19f,.342f);
                        Tube(p-Z*.09f,p+Z*.09f,.428f,iron,steel,12,-1,true);
                    }
                    for(int j=0;j<2;j++){
                        V p=new V(s*(29+j*31.22f),-11.4f,91+j*28.1f+s*9.11f);
                        bool fallen=s>0&&j==0;
                        float h=fallen?14:s<0&&j==0?23:18+j*2;
                        V axis=Y*h+X*(fallen?14.41f:s<0?-1.82f:.912f);
                        V B(float t,int sign)=>p+X*(2.28f*sign*(1-t))+axis*t;
                        for(int k=-1;k<=1;k+=2){
                            Beam(B(0,k),B(1,k),.181f);
                            for(int l=0;l<10;l++)Beam(B(l*.1f,k),B(l*.1f+.1f,-k),.081f);
                            Wire(p+axis,p+X*k*6,.771f,.043f);
                        }
                        for(int l=0;l<3;l++){
                            V a=p+axis*(1-l*2.12f/h),b=(X-Y*(axis.x/h))*2.023f;
                            Beam(a-b,a+b,.156f,redOx);
                            for(int k=-1;k<=1;k+=2)Tube(a+b*k,a+b*k+Y*.333f,.119f,ivory,steel,7);
                            if(s<0&&j==0&&l<2)Wire(a+b+Y*.331f,a-X*51.326f-Y*8+Z*29.66f,9.8f,.044f);
                        }
                    }
                }
                Finish();
                Wrecks();
                Begin("Fort - buried city");
                // Only the broken steel carcasses of two distant hotels remain.
                for(int s=-1;s<=1;s+=2){
                    V p=new V(s*87.46f,-14.7f,142.67f+s*9);
                    V rise=(Y-X*s*.236f).normalized,run=V.Cross(rise,Z);
                    int count=s==1?8:6;
                    for(int k=0;k<count;k++){
                        V f=p+rise*(3.379f*k);
                        float w=k==count-1?5.1f:8.34f;
                        PlainBox(f,run*w,rise*.226f,Z*5.32f,0x665c50,cast);
                        for(int i=-2;i<=2;i++)for(int b=-1;b<=1;b+=2){
                            V n=f+run*i*3.624f+Z*b*4.758f;
                            Beam(n,n+rise*(k==count-1?R(.31f,3.862f):3.382f),.431f);
                            if(i<2&&R(0,1)>.661f)PlainBox(n+rise*1.572f+run*1.76f,run*1.866f,rise*1.75f,Z*.383f,0x746556,cast);
                        }
                    }
                }
                // Basalt ribs along the edges of eroded mesas silhouette against the sky.
                for(int j=0;j<47;j++){
                    float a=j*tau79/47;
                    V p=Rad(a)*R(152,202)+Z*21-Y*17.36f;
                    float w=R(20,44),height=R(39,71)*(Abs(p.x)<42?.322f:Abs(p.x)<81?.562f:.86f);
                    V Mesa(float u,float v){
                        float t=tau79*u;
                        float shelf=SmoothStep(0,1,(v-.279f)/.337f);
                        float edges=.091f*Sin(3*t+j)+.077f*Cos(6*t-j)+.03f*Sin(13*t+v*2);
                        float ridges=.052f*Sin(v*22.743f+j)+.04f*Cos(34*v+1.268f*Sin(t*4));
                        float r=1-.221f*v-.31f*shelf+edges+ridges;
                        float h=height*(1+.062f*Sin(t+j)+.034f*Cos(t*5+j));
                        return p+Rad(t)*(w*r)+Y*v*h;
                    }
                    Surface79(Mesa,34,13,j%2==0?0x975334:0xae6644,cliffs);
                    for(int k=0;k<34;k++)Face(Mesa(k/34f,1),Mesa((k+1)/34f,1),p+Y*height,0xb37e56,cliffs);
                }
                Finish(false);
                Begin("Fort - wind drift");
                for(int i=0;i<311;i++){
                    V p=P(R(-8,2),R(-11,51),R(.127f,2.89f));
                    float w=R(.004f,.017f);
                    Quad(p-X*w*.713f,p-Y*w*.416f,p+X*w*.712f,p+Y*w*.32f,0xe6cb91,grit,Z,i*.513f);
                }
                Finish(false);
                group.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(new V(2,-.07f,20),new V(21,10,64));
            }
        }
    }
}
