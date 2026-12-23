using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        // Trunks split and narrow towards the light. A spray is connected to its
        // branch; the gaps between sprays let the sky and distant trees show through.
        static void Alder(V origin,float height,int tint,bool near){
            int bark=Pick(0x352727,0x42342b,0x38332c,0x4c392b);
            float size=height/32;
            V lean=Polar(R(0,tau))*height*R(.047f,.135f);
            V Knot(float t)=>origin+V.up*(height*t)+lean*t+At(.62f*Sin(t*8),0,.491f*Sin(t*6))*size;
            V tip=origin;
            for(int j=0;j<9;j++){
                float u=j/9f;
                V end=Knot((j+1)/9f);
                float radius=size*(1.18f-u);
                Tube(tip,end+(end-tip)*.073f,radius*(j==0?1.62f:1.04f),bark,oak,9,radius-.105f);
                tip=end;
            }
            int limbs=near?12:8;
            float a=R(0,tau);
            for(int j=0;j<limbs;j++){
                float k=(float)j/limbs,angle=a+j*2.398f;
                V d=Polar(angle),side=Polar(angle+PI*.5f);
                V basePt=Knot(.343f+.629f*k);
                float span=height*(.267f-.126f*k)*R(.71f,1.25f);
                V elbow=basePt+(d*.46f+V.up*R(.12f,.39f))*span;
                V end=elbow+(d*.481f+side*R(-.26f,.26f)+V.up*R(.23f,.528f))*span;
                float root=size*Lerp(.537f,.155f,k);
                Tube(basePt,elbow,root,bark,oak,7,root*.56f);
                Tube(elbow,end,root*.584f,bark,oak,7,root*.16f);
                if(near&&j%3==0){
                    for(int l=0;l<5;l++){
                        V p=V.Lerp(elbow,end,l*.172f)+V.down*.061f;
                        float len=R(.92f,4.32f)*size;
                        V v=p;
                        for(int n0=1;n0<=9;n0++){
                            V n=p+At(.19f*Sin(n0*.73f),-n0*len/9,.119f*Sin(n0*.96f));
                            Tube(v,n,.037f,0x504725,oak,4,.025f);
                            Blade(n,At(.29f*(n0%2==0?1:-1),-.31f,.16f),.122f,tint);
                            v=n;
                        }
                    }
                }
                for(int l=-1;l<=1;l++){
                    V bud=l==0?end:V.Lerp(elbow,end,R(.16f,.68f))+(side*l*R(.283f,.522f)+V.up*R(.17f,.367f))*span;
                    Tube(l==0?end:elbow,bud+V.up*size*.064f,root*.272f,bark,oak,6,.045f*size);
                    int c=Tone(tint,R(.73f,1.07f)+k*.26f);
                    int count=near?7:5;
                    for(int m=0;m<count;m++){
                        V axis=Polar(angle+m*2.39f);
                        float length=size*R(1.47f,3.679f);
                        V branch=bud+(axis+V.up*R(-.112f,.719f))*length;
                        V across=V.Cross(axis,V.up);
                        V high=V.Lerp(bud,branch,.417f)+V.up*size*.654f;
                        V u=high-across*length*.411f,v=high+across*length*.42f;
                        // A broken shaded underside, outer shoots and a lighter crest.
                        int core=Tone(c,R(.57f,.81f));
                        Face(bud,u,high,core,leaf);Face(high,v,bud,core,leaf);
                        Face(u,branch,high,Tone(c,.78f),leaf);
                        Face(high,branch,v,Tone(c,.92f),leaf);
                        for(int l2=0;l2<(near?21:11);l2++){
                            float t=R(.06f,1);
                            V p=V.Lerp(bud,branch,t)+V.up*(Sin(PI*t)*.62f+R(-.37f,.33f))*size;
                            V reach=across*R(.26f,.68f)*(l2%2==0?1:-1)+axis*R(.21f,.55f);
                            V b=reach*length*(1-.58f*t)+V.up*size*R(-.53f,.44f);
                            int col=Tone(c,R(.72f,1.31f));
                            Blade(p,b,size*R(.26f,.59f),col,.37f);
                            if(near)Blade(p+b*.626f,(reach*1.16f+V.up*R(-.93f,.37f))*size,.266f*size,Tone(col,1.18f),.41f);
                        }
                    }
                }
            }
        }
        static void MillHouse(float x,float z,int floors,float r,int tone){
            V p=At(x,0,z);
            int wood=0x49301f,plaster=Pick(0x98643f,0xb5895b,0x946947,0xc39866);
            int n=10;
            float da=tau/n,h=floors*3.41f+.576f;
            Disc(p+V.up*.55f,r*1.04f,1.107f,0x62513d,stone,n);
            for(int j=0;j<n;j++){
                float a=j*da+PI*1.5f;
                V d=Polar(a),side=Polar(a+PI*.5f);
                V o=p+d*(r*Cos(da*.5f));
                float w=r*Sin(da*.5f);
                Box(o+V.up*(h*.5f+.21f),side*w,V.up*(h*.5f-.213f),d*.119f,plaster,wall);
                V post=o+side*w;
                Tube(post,post+V.up*h,.173f,wood,oak,7,.123f);
                for(int t=0;t<floors;t++){
                    V f=o+V.up*(.64f+3.41f*t)+d*.137f;
                    Box(f,side*(w+.099f),V.up*.137f,d*.175f,wood,oak);
                    for(int s=-1;s<=1;s+=2)
                        Edge(f+side*(s*w)+V.up*2.514f,f+side*(s*(w-.64f))+V.up*3.33f,.128f,wood,oak);
                    if(d.z>.42f||((j+t+floors)%7==0&&j!=0))continue;
                    V u=f+V.up*1.628f;
                    bool door=t==0&&j==0;
                    if(door)Box(f+V.up*1.023f,side*.812f,V.up*1.464f,d*.141f,0x3e4436,oak);
                    float rad=door?.394f:r*.188f;
                    u+=d*(door?.14f:.018f);
                    Tube(u,u+d*.121f,rad,Pick(0xffce69,0xffb44a,0xf1a954,0x634535,0x3a3529,0x352f25),glow,20,-1,true);
                    u+=d*.14f;
                    Loop(u,side*rad,V.up*rad,.092f,wood,16);
                    Box(u,side*rad,V.up*.053f,d*.086f,wood,oak);
                    Box(u,side*.049f,V.up*rad,d*.087f,wood,oak);
                    if(!door){
                        Box(u-V.up*(rad+.091f),side*(rad+.186f),V.up*.084f,d*.252f,wood,oak);
                        if((j+t)%2==0)Bush(u-V.up*rad+d*.324f,At(.618f,.146f,.354f),0x687434,48,1.71f);
                    }
                    if(t==1&&j==0){
                        Box(f,side*(w+.28f),V.up*.105f,d*1.288f,wood,oak);
                        for(int q=-4;q<=4;q++)Tube(f+side*(q*w*.268f)+d*1.195f,f+side*(q*w*.268f)+d*1.195f+V.up*.893f,.045f,wood,oak,6);
                        Box(f+d*1.195f+V.up*.91f,side*(w+.216f),V.up*.069f,d*.089f,wood,oak);
                    }
                }
            }
            // Courses flare out above the timber cornice and sweep up to an off-centre ridge.
            float bend=R(-1.81f,1.63f),rise=r*R(1.19f,1.62f);
            V RoofPoint(float a,float t,float flare){
                float rad=(r+1.293f)*Pow(1-t,1.37f)+.146f+flare;
                return p+Polar(a)*rad+At(bend*t*t,h+.043f+rise*t+.246f*Sin(3*a+x)*(1-t),0);
            }
            Disc(p+V.up*(h-.071f),r+.369f,.446f,wood,oak,18);
            for(int level=0;level<9;level++){
                float t=level/9f,b=(level+1)/9f;
                int pieces=40-level*4;
                for(int m=0;m<pieces;m++){
                    float a=tau*m/pieces,c=tau*(m+1)/pieces;
                    V u=RoofPoint(a,t,.13f),v=RoofPoint(c,t,.13f);
                    V l=RoofPoint(a,b,.022f),k=RoofPoint(c,b,.022f);
                    V e=RoofPoint((a+c)*.5f,t,.176f)-V.up*R(.046f,.222f);
                    int col=Tone(tone,R(.76f,1.21f));
                    Quad(u,v,k,l,col,slate);
                    Face(u,e,v,Tone(col,.89f),slate);
                    Quad(l,k,RoofPoint(c,b,.141f),RoofPoint(a,b,.141f),0x33291c,oak);
                    if(level==0){
                        Edge(u,v,.162f,wood,oak);
                        if(m%3==0)Edge(p+Polar(a)*(r-.31f)+V.up*(h-1.029f),u,.146f,wood,oak);
                        if(R()<.41f)Fall(u,0x789134,R(.39f,1.874f),6);
                    }
                    if(R()<.146f&&level<6)Bush(u,At(.526f,.138f,.422f),0x778035,11,1.98f);
                }
            }
            Tube(RoofPoint(0,1,-.146f)-V.up*.087f,RoofPoint(0,1,-.146f)+V.up*1.12f,.377f,wood,oak,10,.031f,true);
            float y=h+rise*.69f;
            B(x-r*.67f,h+rise*.293f,z,.816f,rise*.797f,.958f,0x784936,brickwork);
            B(x-r*.67f,y+.057f,z,1.027f,.247f,1.124f,wood,stone);
            for(int l=0;l<4;l++)B(x,.588f-.153f*l,z-r-.291f-l*.38f,1.889f,.241f,.925f,0x725036,oak);
        }
        static void Woodland(){
            MillHouse(-6.42f,96,3,3.859f,0x626633);
            MillHouse(6.17f,99,2,3.634f,0x975331);
            MillHouse(2.617f,116,4,4.122f,0x42604e);
            B(0,.046f,102,22,.164f,20,0x71633f,path);
            for(int j=-5;j<=5;j++){
                float x=j*2.084f;
                if(Abs(j)!=1)continue;
                for(int k=0;k<5;k++)Bush(At(x,.319f,95+3.58f*k),At(.91f,.58f,1.396f),0x4b702e,76,2.529f);
            }
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<5;j++){
                    float x=s*(20.174f+j*14.8f);
                    MillHouse(x,94+R(-1,7),Random.Range(2,5),R(3.12f,4.83f),Pick(0x9b5333,0x53602d,0x614636));
                    Alder(At(x-s*6.91f,0,105+R(0,7)),R(21,38),Pick(0x365228,0x3c5b31,0x455434),true);
                }
                Alder(At(s*11.17f,0,118),s==1?38:29,0x526934,true);
                Alder(At(s*26,0,81),22,0x395832,true);
            }
            for(int i=0;i<2;i++)for(int l=-9;l<=9;l++){
                float x=l*(16.7f+i*3.16f)+R(-3,3),z=137+i*44+R(-6,7);
                float h=R(32,58)+i*13-14*Exp(-x*x/460);
                Alder(At(x,0,z),h,Pick(0x25453f,0x2e4732,0x395641,0x484b23),false);
            }
        }
    }
}
