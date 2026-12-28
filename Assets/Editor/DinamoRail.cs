using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Dinamo {
            static void Tracks(){
                for(int line=0;line<3;line++){
                    V p=Ferrovia.Origin(line);float angle=Ferrovia.Angle(line);
                    bool high=line==1;
                    int edge=high?trav:line==0?clay:dull;
                    int side=high?steel:line==0?cobalt:iron;
                    Begin("CN   Ferrovia "+line,p.x,p.y,p.z,angle);
                    float L=Ferrovia.Run;
                    B(0,-.723f,0,2*L,1.101f,4.22f,edge,wall);
                    B(0,-1.256f,0,2*L,.257f,4.632f,side,rail);
                    for(int s=-1;s<=1;s+=2){
                        B(0,-.135f,s*2.133f,2*L,.192f,.247f,side,rail);
                        B(0,-.761f,s*2.136f,2*L,.959f,.087f,side,rail);
                        B(0,-1.176f,s*2.197f,2*L,.125f,.131f,edge,rail);
                        B(0,-.513f,s*2.217f,2*L,.042f,.07f,copper,rail);
                        B(0,-.093f,s*.757f,2*L,.135f,.136f,dull,rail);
                        B(0,-.011f,s*.757f,2*L,.064f,.082f,0xc3c5b4,rail);
                        B(0,.693f,s*2.136f,2*L,.051f,.057f,dull,rail);
                        B(0,.284f,s*2.136f,2*L,.026f,.027f,side,rail);
                        for(int k=-75;k<=75;k++){
                            float t=k*1.81f;
                            B(t,.274f,s*2.14f,.053f,.887f,.056f,side,rail);
                            B(t,-.756f,s*2.2f,.117f,1.042f,.11f,edge,rail);
                            Edge(At(t,-1.164f,s*2.205f),At(t+.889f,-.219f,s*2.205f),.053f,edge,rail);
                            Edge(At(t+1.81f,-1.164f,s*2.205f),At(t+.889f,-.219f,s*2.205f),.053f,edge,rail);
                        }
                        // Hooded portals connect the viaducts to the transfer halls.
                        float mouth=Ferrovia.Mouth(line,s);
                        float mid=s*(mouth+L)*.5f;
                        B(mid,5.652f,0,L-mouth,.481f,7.248f,tan,wall);
                        B(mid,5.935f,0,L-mouth,.191f,7.413f,steel,rail);
                        B(s*(mouth+7.576f),2.51f,0,.432f,5.914f,6.318f,nero,rail);
                        for(int q=-1;q<=1;q+=2){
                            B(mid,2.126f,q*3.216f,L-mouth,6.637f,.61f,iron,rail);
                            B(mid,2.133f,q*3.537f,L-mouth,6.593f,.241f,clay,wall);
                            for(int bay=0;bay<9;bay++){
                                float x=s*(mouth+1.664f+bay*3.48f);
                                B(x,2.026f,q*3.774f,2.462f,4.744f,.428f,cobalt,crystal);
                                B(x,2.733f,q*4.024f,2.827f,.138f,.167f,tan,wall);
                                B(x+1.607f*s,2.298f,q*3.793f,.511f,6.364f,.786f,trav,wall);
                            }
                            V heel=At(s*(mouth-1.67f),-1.68f,q*2.87f);
                            Edge(heel,At(s*mouth,5.886f,q*2.87f),.889f,trav,wall);
                            // The western landing of the red line spans the lower tracks.
                            float support=line==0&&s<0?mouth+12:mouth;
                            B(s*support,(bed-p.y)*.5f-.3f,q*2.93f,2.282f,p.y-bed-.64f,1.793f,tuff,wall);
                            B(s*(mouth+6),-1.535f,q*2.93f,14.5f,.887f,1.73f,tan,wall);
                            Tube(At(s*(mouth-.63f),4.651f,2.49f*q),At(s*(mouth-.86f),4.651f,2.49f*q),.139f,0xffbf42,bulb,12,-1,true);
                        }
                        for(int j=0;j<3;j++){
                            float cut=s*(mouth+j*.627f);
                            B(cut,5.849f,0,.741f,.772f,8.204f,j==0?trav:steel,wall);
                            for(int q=-1;q<=1;q+=2)B(cut,2.34f,q*3.36f,.74f,6.588f,.79f,tan,wall);
                        }
                    }
                    for(int k=-168;k<=168;k++)B(k*.741f,-.182f,0,.22f,.112f,2.62f,tuff,oak);
                    for(int j=-8;j<=7;j++){
                        float x=(j+.5f)*15.6f;
                        V world=p+Ferrovia.Along(line)*x;
                        bool crossing=line<2&&Abs(world.z-(line==0?91-.3f*world.x:74+.44f*world.x))<6.4f;
                        if(line!=0||Abs(world.z-(60-.094f*world.x))>6.2f){
                            if(!crossing||!high){
                                float foot=bed-p.y;
                                B(x,foot*.5f-.55f,0,1.44f,-foot-1.1f,3.86f,edge,wall);
                                B(x,foot*.5f-.55f,-1.96f,.471f,-foot-1.042f,.227f,side,rail);
                                B(x,foot+1.38f,0,2.85f,3.06f,5.26f,tuff,stone);
                                B(x,-1.82f,0,3.128f,.934f,4.543f,edge,wall);
                                for(int s=-1;s<=1;s+=2){
                                    for(int q=-1;q<=1;q+=2)
                                        Edge(At(x,-5.41f,q*1.781f),At(x+s*5.72f,-1.46f,q*1.781f),.468f,edge,wall);
                                }
                            }
                        }
                        V b=At(x,0,1.893f);
                        Edge(b-.77f*Y,b+Y*5.816f,.107f,side,rail);
                        Edge(b+Y*5.3f,b+Y*5.3f-2.54f*Z,.081f,side,rail);
                        Edge(b+Y*4.23f,b+Y*5.3f-1.614f*Z,.088f,side,rail);
                        Tube(At(x,4.816f,0),At(x,5.43f,0),.092f,trav,rail,8,-1,true);
                        Wire(At(x,5.41f,0),At(x+15.6f,5.41f,0),.412f,.021f,steel,12);
                        for(int jx=0;jx<=3;jx++){
                            float u=jx*.25f;
                            Edge(At(x+u*15.6f,4.71f,0),At(x+u*15.6f,5.41f-1.648f*u*(1-u),0),.017f,steel,rail);
                        }
                    }
                    Tube(At(-L,4.721f,0),At(L,4.721f,0),.023f,iron,rail,6);
                    Finish();
                    Begin("CN   Direttissimo "+line,p.x,p.y,p.z,angle);
                    solid=false;
                    int n=Ferrovia.Cars(line);
                    for(int i=0;i<n;i++)Coach((i-(n-1)*.5f)*10.88f,line,i==0||i==n-1);
                    Drive(Traction.Machine.Train,line).Pose(2);
                    Finish();
                }
            }
            static void Coach(float x,int line,bool cab){
                int enamel=line==0?coral:line==1?verde:0xb75a1a;
                B(x,.672f,0,10.287f,.386f,2.349f,nero,rail);
                B(x,1.301f,0,10.33f,.891f,2.563f,enamel,painted);
                B(x,2.394f,0,10.33f,1.346f,2.581f,trav,painted);
                B(x,3.079f,0,10.625f,.157f,2.75f,steel,rail);
                B(x,3.224f,0,10.418f,.183f,2.474f,0x798281,rail);
                B(x,3.398f,0,8.62f,.188f,1.567f,dull,rail);
                for(int j=0;j<8;j++){
                    float a=PI*j/8,b=PI*(j+1)/8;
                    V p=At(x,3.37f,0);
                    V u=p+At(0,.216f*Sin(a),.847f*Cos(a)),v=p+At(0,.216f*Sin(b),.847f*Cos(b));
                    Quad(u-X*4.31f,u+X*4.31f,v+X*4.31f,v-X*4.31f,0x52626a,rail);
                }
                for(int s=-1;s<=1;s+=2){
                    B(x,1.698f,1.308f*s,10.413f,.068f,.088f,gold,brass);
                    B(x,1.042f,1.306f*s,10.316f,.041f,.064f,trav,painted);
                    B(x,2.841f,1.304f*s,10.361f,.184f,.034f,enamel,painted);
                    for(int k=-4;k<=4;k++){
                        float t=x+k*1.108f;
                        B(t,2.266f,s*1.305f,.938f,1.003f,.046f,iron,rail);
                        B(t,2.244f,s*1.337f,.827f,.876f,.049f,k%3==0?0x426369:0x223f4e,crystal);
                        B(t,2.481f,s*1.364f,.887f,.041f,.038f,trav,rail);
                        if(Abs(k)==4){
                            for(int q=-1;q<=1;q+=2)B(t+q*.485f,1.796f,s*1.331f,.049f,2.07f,.064f,steel,rail);
                            B(t,.736f,s*1.296f,1.1f,.091f,.34f,dull,rail);
                        }
                    }
                    Print(10,At(x,1.364f,s*1.33f),2.023f,.369f,s*Z);
                    B(x+s*3.079f,.421f,0,2.348f,.439f,1.997f,iron,rail);
                    for(int b=-1;b<=1;b+=2)for(int q=-1;q<=1;q+=2){
                        V hub=At(x+s*3.079f+b*.74f,.432f,q*.784f);
                        Tube(hub,hub+q*Z*.40f,.438f,nero,rail,14,-1,true);
                        Tube(hub+q*Z*.40f,hub+q*Z*.47f,.237f,dull,rail,12,-1,true);
                    }
                    B(x+s*5.346f,.719f,0,.49f,.18f,.334f,steel,rail);
                    for(int q=-1;q<=1;q+=2){
                        B(x+s*5.177f,2.247f,q*.599f,.063f,.92f,1.042f,nero,crystal);
                        V l=At(x+s*5.196f,1.458f,q*.916f);
                        Tube(l,l+s*.094f*X,.138f,0xffdb91,bulb,10,-1,true);
                        Tube(l-Y*.53f,l-Y*.53f+s*.182f*X,.172f,dull,rail,10,-1,true);
                    }
                    if(cab){
                        V p=At(x+1.33f,3.612f,s*.504f),t=p+Y*1.106f;
                        for(int q=-1;q<=1;q+=2){
                            V m=p+.549f*Y+q*.744f*X;
                            Edge(p,m,.062f,steel,rail);Edge(m,t,.053f,steel,rail);
                        }
                        Edge(t,t-s*Z*.542f,.089f,iron,rail);
                        B(p.x,p.y-.133f,p.z,1.145f,.273f,.145f,steel,rail);
                    }
                }
            }
        }
    }
}
