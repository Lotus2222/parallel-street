using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Marsh {
            const float water=Walk.MarshLevel;
            const int cement=210,clay=211,corrosion=212,ironwork=213,timber=214,bottleGlass=215,service=216,
                enamel=217,earth=218,stems=219,turf=220,roofing=221,whitebark=222,splashLine=223,porcelainCap=224,
                chipped=225,tar=226,foliage=227;
            const int dark=0x292c27,oxidised=0x744732,green=0x49523f,lichen=0x93907a,grey=0x85836e,wood=0x584735;
            static readonly V X=V.right,Y=V.up,Z=V.forward;
            static V Dir(float t)=>new V(Cos(t),0,Sin(t));
            static V Grade(float x,float z,float lift=0)=>P(x,z,lift);
            public static void Build(string label){
                Platform(label,0x77796b,cement,water-.67f,0x495239,earth,true);
                StartKerbs();
                // Spacing changes as the dwellings give way to the loading bays, then the water.
                Shed("lamp room",-1,-9.04f,4.28f,10.42f,5.72f,0);
                Shed("stores",1,-8.77f,3.92f,9.91f,6.33f,1);
                Shed("switchgear",-1,2.12f,4.11f,10.63f,7.4f,2);
                Shed("number fourteen",1,4.57f,3.76f,11.73f,6.6f,3);
                Shed("boiler shop",-1,19.38f,5.08f,14.5f,8.28f,4);
                Shed("weigh office",1,21.77f,4.136f,9.24f,4.44f,5);
                Shed("substation",-1,34.55f,5.59f,9.83f,4.82f,6);
                Shed("last workshop",1,36.81f,6.332f,13.41f,7.81f,7);
                Begin("MR   Meadow fences");
                Fence(1,-3.62f,-1.43f,true); Fence(-1,7.59f,12.1f,false);
                Fence(1,10.49f,16.94f,false); Fence(1,26.49f,30.15f,true);
                Fence(-1,26.75f,29.37f,true); Fence(1,30.15f,42.47f,false);
                Fence(-1,39.68f,48.41f,true); Fence(1,45.84f,50.57f,true);
                for(int s=-1;s<=1;s+=2){
                    StreetSide(s,11.65f,-15,51.4f,1.77f,.42f,grey,cement);
                    Edge(P(11.65f*s,-15,1.79f),P(11.65f*s,51.4f,1.79f),.51f,0x767158,cement,.131f);
                }
                Finish();
                Distribution();
                EndKerbs();
                Sidings();
                Verge();
                Cut();
                Landscape();
            }

            static void Fence(int side,float a,float b,bool concrete){
                float x=side*3.313f;
                int count=CeilToInt((b-a)/2.31f);
                if(concrete)StreetSide(side,3.313f,a,b,.77f,.27f,grey,cement);
                for(int i=0;i<=count;i++){
                    float z=Lerp(a,b,(float)i/count),h=concrete?.99f:1.59f;
                    V p=P(x,z),q=p+Y*h+X*R(-.118f,.07f);
                    if(concrete){
                        B(x,p.y+.399f,z,.389f,1.34f,.357f,grey,cement);
                        B(x,p.y+1.11f,z,.424f,.133f,.463f,0x736a57,cement);
                    }else Tube(p-Y*.16f,q,.052f,oxidised,corrosion,9,.044f,true);
                    if(i==count)continue;
                    V v=P(x,Lerp(a,b,(i+1f)/count));
                    if(concrete){
                        Box((p+v)*.5f+.78f*Y,.176f*X,.056f*Y,(v-p)*.5f,0x777363,cement);
                        continue;
                    }
                    for(int r=0;r<4;r++)Wire(p+Y*(.35f+.372f*r),v+Y*(.35f+.372f*r),R(.044f,.149f),.008f,0x3e4335,9);
                    Edge(p+.179f*Y,v+1.477f*Y,.035f,green,ironwork);
                }
            }
            static void Sidings(){
                Begin("MR   Spur sleepers and ballast");
                const float pitch=MarshTrack.Pitch;
                for(int j=-18;j<64;j++){
                    float z=j*pitch,x=MarshTrack.Axis(z);
                    if(!MarshTrack.HasTie(j))continue;
                    V v=P(x,z,.003f);
                    V t=(Z-.072f*Y+X*R(-.09f,.066f)).normalized,u=V.Cross(Y,t);
                    Box(v,u*R(1.024f,1.178f),Y*.031f,t*R(.103f,.128f),Tone(wood,R(.62f,1.17f)),timber);
                    for(int s=-1;s<=1;s+=2){
                        V shoe=P(x+s*MarshTrack.Gauge,z,.038f);
                        Box(shoe,X*.126f,Y*.008f,t*.091f,0x684631,corrosion);
                        for(int k=-1;k<=1;k+=2){
                            V c=shoe+X*(k*.083f);
                            Tube(c,c+.03f*Y,.016f,0x3e3024,corrosion,6,-1,true);
                            B(c.x,c.y+.017f,z,.059f,.016f,.032f,dark,ironwork);
                        }
                    }
                }
                // Chipped ballast is clustered at the dry edges of the sleepers.
                for(int i=0;i<5100;i++){
                    float z=R(-13.5f,48),x=MarshTrack.Axis(z)+(i%2==0?1:-1)*R(.135f,1.413f);
                    if(MarshTrack.Wet(x,z)||Abs(z-5)<.43f||Abs(z-19)<.385f||Abs(z-39)<.449f)continue;
                    V p=P(x,z,.003f);float r=R(.009f,.052f);
                    V v=Dir(R(0,6.28f))*r,u=V.Cross(Y,v)*R(.43f,1.04f);
                    V crown=p+Y*r*R(.31f,.82f)+v*.18f;
                    int c=Tone(Pick(0x4a5045,0x767363,0x463f34,0x999178),R(.75f,1.24f));
                    Face(p-v,p+u,crown,c,cement);Face(p+u,p+v,crown,c,cement);
                    Face(p+v,p-u,crown,c,cement);Face(p-u,p-v,crown,c,cement);
                }
                Finish();
                Begin("MR   Worn narrow gauge");
                for(int s=-1;s<=1;s+=2)for(int i=-28;i<95;i++){
                    if(i==88&&s==1)continue;
                    float z=i*.5f,off=s*MarshTrack.Gauge;
                    V a=P(MarshTrack.Axis(z)+off,z),b=P(MarshTrack.Axis(z+.5f)+off,z+.5f);
                    if(i%21==0){a+=Z*.014f;V joint=a+X*.015f;
                        B(joint.x,a.y+.08f,z,.067f,.041f,.363f,oxidised,corrosion);}
                    V mid=(a+b)*.5f,t=(b-a)*.5f;
                    PlainBox(mid+.05f*Y,X*.058f,Y*.009f,t,0x693c26,corrosion);
                    PlainBox(mid+.081f*Y,X*.012f,Y*.029f,t,0x56341f,corrosion);
                    PlainBox(mid+.114f*Y,X*.032f,Y*.015f,t,0x714931,corrosion);
                    PlainBox(mid+.129f*Y,X*.023f,Y*.0023f,t,0x836450,ironwork);
                }
                Finish();
            }

            static void Distribution(){
                Begin("MR   Telegraph and broken feeders");
                V[] foot={P(-2.749f,-10.31f),P(-2.83f,6.41f),P(-2.658f,21.83f),P(-2.786f,35.142f),P(-3.01f,48.16f)};
                V[] heads={foot[0]+new V(.108f,6.81f,0),foot[1]+new V(.318f,6.82f,.052f),
                    foot[2]+new V(-.252f,6.296f,.608f),foot[3]+new V(.614f,5.787f,-.18f),foot[4]+new V(-.843f,6.804f,.71f)};
                for(int i=0;i<heads.Length;i++){
                    Pole(foot[i],heads[i],i==3?1:2,i==4?.137f:i==2?-.086f:.013f);
                    if(i==0)continue;
                    for(int k=-1;k<=1;k+=2)for(int row=0;row<2;row++){
                        float h=.207f+row*.447f,offset=k*(row==0?.675f:.454f);
                        V Point(int n)=>heads[n]+offset*X-Y*(h-offset*(n==4?.137f:n==2?-.086f:.013f));
                        if(i==3||i==4){
                            if(row==1||k==-1){
                                if(i==3)DropWire(Point(i-1),2.18f+row*1.878f+.59f*k,k*.316f);
                                if(i==4&&row==0)DropWire(Point(i),4.11f,.588f);
                                continue;
                            }
                        }
                        Wire(Point(i-1),Point(i),1.173f+row*.149f+.14f*k+.155f*i,.011f,0x22231c,28);
                    }
                }
                Wire(heads[1]-1.27f*Y,P(3.72f,8.68f,5.211f),.718f,.016f,dark);
                Wire(heads[2]-Y*1.12f,P(4.014f,19.21f,3.84f),.752f,.012f,dark);
                // A capped length of rusted steam main still crosses the alley.
                V a=P(-5.12f,25.131f,4.29f),b=P(4.151f,25.131f,4.29f);
                Tube(a,b,.172f,oxidised,corrosion,20);
                for(int j=0;j<=3;j++)Flange(V.Lerp(a,b,.096f+j*.277f),X,.173f);
                for(int s=-1;s<=1;s+=2){
                    V p=P(s*3.113f,25.131f);
                    B(p.x,p.y+1.995f,p.z,.178f,4.253f,.179f,green,ironwork);
                    B(p.x,p.y+4.058f,p.z,.288f,.137f,.68f,oxidised,corrosion);
                    Edge(p+Y*3.399f,p+Y*4.079f-s*X*.638f,.082f,oxidised,corrosion);
                    B(p.x,p.y+.347f,p.z,.45f,.768f,.5f,grey,cement);
                }
                Finish();
            }
            static void Flange(V p,V axis,float r){
                V u=V.Cross(axis,Y).normalized;
                if(u.sqrMagnitude<.01f)u=X;
                V v=V.Cross(axis,u);
                float t=r*.194f;
                Tube(p-t*axis,p+t*axis,r*1.36f,0x613e2b,corrosion,18,-1,true);
                for(int j=0;j<8;j++){
                    V c=p+(u*Cos(j*PI/4)+v*Sin(j*PI/4))*r*1.196f;
                    Tube(c-1.31f*t*axis,c+1.31f*t*axis,.09f*r,dark,ironwork,6,-1,true);
                }
            }
            static void Pole(V p,V head,int levels,float slope){
                V axis=(head-p).normalized;
                Tube(p-axis*.18f,head,.151f,0x554738,timber,12,.092f,true);
                Tube(p-1.1f*axis,p+axis*1.26f,.186f,0x766b5b,cement,9,.132f,true);
                for(int j=0;j<3;j++)Tube(p+axis*(.32f+j*.365f),p+axis*(.415f+j*.365f),.17f,dark,ironwork,10);
                for(int j=0;j<levels;j++){
                    V mid=head-Y*(.392f+j*.447f),right=X+Y*slope;
                    Box(mid,right*.809f,Y*.047f,Z*.065f,0x594430,timber);
                    for(int s=-1;s<=1;s+=2){
                        Edge(mid-Y*.34f,mid+right*(s*.51f),.036f,dark,ironwork);
                        for(float f=.454f;f<.68f;f+=.221f){
                            V peg=mid+right*s*f;
                            Tube(peg,peg+.21f*Y,.022f,dark,ironwork);
                            Tube(peg+.117f*Y,peg+.223f*Y,.063f,0xbcb79d,porcelainCap,10,.044f,true);
                            Tube(peg+.171f*Y,peg+.193f*Y,.065f,0x9fa797,porcelainCap,10,.053f,true);
                        }
                    }
                }
            }
            static void DropWire(V top,float len,float curl){
                V last=top;
                for(int j=1;j<=22;j++){
                    float t=j/22f;
                    V p=top+t*(Z*curl+X*(.343f*Sin(t*6.7f))+Y*(-len));
                    Tube(last,p,.012f,dark,ironwork,5);last=p;
                }
            }
        }
    }
}
