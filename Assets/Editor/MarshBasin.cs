using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Marsh {
            static void Sluice(){
                // Restrained overflow from the abandoned header tank. A single trickle still finds the pool.
                Begin("MR   Spillway",-4.72f,water,87.11f,167);
                B(0,1.87f,-3.54f,19.427f,5.061f,5.097f,0x6f6456,cement);
                B(0,3.333f,-.27f,20.232f,1.213f,2.876f,0x938670,cement);
                B(0,4.13f,0,20.686f,.517f,3.497f,0x6f6855,cement);
                for(int j=-2;j<=2;j++){
                    float x=j*3.791f;
                    B(x,.987f,.072f,3.746f,3.613f,.211f,0x282d29,tar);
                    B(x,2.11f,.201f,3.413f,1.329f,.282f,0x644832,corrosion);
                    for(int k=0;k<4;k++)
                        B(x,1.557f+k*.349f,.416f,3.332f,.12f,.171f,0x504634,ironwork);
                    for(int k=-4;k<=4;k++)B(x+k*.34f,1.338f,.531f,.073f,3.013f,.088f,0x433729,ironwork);
                    if(j==1){
                        for(int i=-7;i<=7;i++){
                            V o=new V(x+i*.102f,1.164f+R(-.095f,.095f),.612f);
                            for(int k=0;k<7;k++){
                                float u=k/7f,v=(k+1)/7f;
                                V a=o+.97f*Z*u-Y*1.318f*u*u,b=o+.97f*Z*v-Y*1.318f*v*v;
                                Quad(a-X*.048f,a+X*.052f,b+X*.043f,b-X*.049f,0x868c79,splashLine);
                            }
                        }
                    }
                    if(j!=2){
                        V foot=new V(x,4.37f,.24f);
                        Tube(foot,foot+1.736f*Y,.061f,0x554531,corrosion);
                        B(x,5.13f,.241f,1.31f,.271f,.641f,green,enamel);
                        Loop(foot+1.677f*Y,.471f*X,.471f*Z,.046f,oxidised,16);
                        for(int i=0;i<4;i++)Tube(foot+Y*1.677f,foot+Y*1.677f+Dir(i*1.57f)*.469f,.021f,dark,ironwork);
                    }
                }
                for(int j=0;j<=5;j++){
                    float x=(j-2.5f)*3.791f,h=j==1?6.473f:4.407f;
                    B(x,1.179f,.729f,.814f,3.843f,2.381f,grey,cement);
                    B(x,h/2-.31f,.029f,1.158f,h+.616f,2.542f,grey,cement);
                    B(x,h+.058f,.036f,1.378f,.183f,2.727f,0x6e6c5a,cement);
                    V v=new V(x,1.411f,1.441f);
                    Box(v,.484f*X,.506f*(Y+Z),1.609f*(Z-Y),grey,cement);
                    if(j!=2)Ivy(new V(x,4.41f,1.813f),3.36f,1.559f,17);
                }
                for(int j=0;j<=20;j++){
                    float x=j-10;
                    if(j>=13&&j<16)continue;
                    Tube(new V(x,4.37f,1.593f),new V(x,5.483f,1.593f),.036f,dark,corrosion);
                }
                for(int i=0;i<2;i++){
                    float y=5.481f-i*.533f;
                    Tube(new V(-10,y,1.593f),new V(2,y,1.593f),.036f,dark,corrosion);
                    Tube(new V(2,y,1.593f),new V(4.4f,y-.692f,1.833f),.036f,dark,corrosion);
                    Tube(new V(6,y,1.593f),new V(10,y,1.593f),.036f,dark,corrosion);
                }
                // Crane track is continuous and carried on its own concrete frames.
                for(int i=-1;i<=1;i+=2){
                    B(i*7.59f,5.924f,-1.323f,.59f,4.879f,.724f,grey,cement);
                    Edge(new V(i*7.59f,6.343f,-1.323f),new V(i*5.868f,8.213f,-1.323f),.192f,oxidised,corrosion);
                }
                B(0,8.442f,-1.323f,16.142f,.417f,.247f,0x5b4533,corrosion);
                B(0,8.183f,-1.323f,16.298f,.108f,.518f,0x464033,ironwork);
                B(-5.49f,7.92f,-1.322f,1.58f,.443f,.822f,green,ironwork);
                Tube(new V(-5.49f,7.9f,-1.322f),new V(-5.49f,6.49f,-1.322f),.027f,dark,ironwork);
                B(-5.49f,6.356f,-1.322f,.413f,.327f,.291f,oxidised,corrosion);
                Finish(false);
            }
            static void Trestle(){
                Begin("MR   Approach viaduct",-10.56f,water,55.71f,-23);
                for(int i=0;i<7;i++){
                    float z=7.42f*i,baseY=2.74f;
                    B(0,1.112f,z,4.04f,2.913f,1.448f,grey,cement);
                    B(0,2.384f,z,4.439f,.447f,1.842f,0x706757,cement);
                    if(i==6){
                        for(int s=-1;s<=1;s+=2)
                            B(s*1.913f,3.785f,z,.087f,1.283f,.087f,dark,ironwork);
                        continue;
                    }
                    for(int s=-1;s<=1;s+=2){
                        float x=s*1.913f;
                        B(x,baseY,z+3.71f,.273f,.626f,7.431f,oxidised,corrosion);
                        V a=new V(x,3.147f,z);
                        for(int j=0;j<4;j++){
                            V v=a+1.855f*j*Z;
                            Edge(v,v+Y*1.276f,.084f,dark,ironwork);
                            Edge(v,v+Y*1.276f+Z*1.855f,.083f,oxidised,corrosion);
                            Edge(v+Y*1.276f,v+1.855f*Z,.071f,oxidised,corrosion);
                        }
                        B(x,4.428f,z+3.71f,.167f,.137f,7.437f,dark,ironwork);
                        B(s*.658f,3.218f,z+3.71f,.091f,.153f,7.423f,oxidised,corrosion);
                    }
                    for(int j=0;j<12;j++)if(R()>.087f)B(0,3.095f,z+j*.6183f,4.229f,.121f,.338f,wood,timber);
                }
                Finish(false);
                Begin("MR   Line to the paper mill");
                V[] line={new V(-5.18f,water+.12f,60.16f),new V(-12.326f,water+.28f,74.027f),
                    new V(-17.539f,water+.331f,91),new V(-19.56f,water+.196f,115),new V(-25.63f,water+.194f,137)};
                V prev=V.zero;
                for(int i=0;i<line.Length;i++){
                    V p=line[i],head=p+Y*(i==0?5.714f:i==1?8.451f:7.686f)+X*(i==0?1.126f:i==1?-1.617f:.489f);
                    Pole(p,head,i==0?1:2,i==1?.31f:.046f);
                    if(i>0)for(int s=-1;s<=1;s+=2){
                        V Peg(int n)=>X*(s*.675f)-Y*(.207f-s*.675f*(n==1?.31f:.046f));
                        Wire(prev+Peg(i-1),head+Peg(i),1.512f+.449f*i+s*.349f,.019f,dark);
                    }
                    prev=head;
                }
                DropWire(line[0]+new V(.53f,5.494f,0),4.7f,1.21f);
                // Distant transmission masts, behind the ribbon of alders.
                V last=V.zero;
                for(int i=0;i<4;i++){
                    V p=new V(-69+i*42,water+.28f,113+i*11);
                    for(int j=0;j<8;j++){
                        float a=2.441f-.241f*j,b=a-.241f;
                        V c=p+Y*2.876f*j;
                        for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2){
                            V v=c+new V(s*a,0,t*a),u=c+new V(s*b,2.876f,t*b);
                            Edge(v,u,.153f,0x4d4b40,ironwork);
                            Edge(v,c+new V(-s*b,2.876f,t*b),.066f,0x494b41,ironwork);
                            Edge(v,c+new V(s*b,2.876f,-t*b),.057f,0x4b4d42,ironwork);
                        }
                    }
                    V h=p+23*Y;
                    for(int s=-1;s<=1;s+=2)for(int j=0;j<2;j++){
                        float r=3.671f+j*1.367f;
                        V c=h-Y*(j*3.357f+.818f),tip=c+s*X*r;
                        Edge(c,tip,.206f,dark,ironwork);Edge(c+Y*1.286f,tip,.135f,dark,ironwork);
                        Tube(tip,tip-Y*.751f,.103f,grey,ironwork);
                        if(i>0&&!(i==2&&j==1))Wire(last+tip-p-Y*.751f,tip-Y*.751f,3.383f+s*.259f,.026f,dark,31);
                    }
                    last=p;
                }
                Finish(false);
            }
            static void MarshBank(){
                // Rounded shelves of silt. Vegetation, stones and roots are placed on the same surface.
                void Bar(float x,float z,float w,float d,float h,bool near,int trees=0){
                    const int n=33;
                    V center=new V(x,water+h,z);
                    V Point(float t,float r){
                        float m=1+.097f*Sin(3*t+z)+.076f*Sin(8*t+x);
                        return center+new V(Cos(t)*r*w*m,-(h+.239f)*Pow(r,2.6f),Sin(t)*r*d*m);
                    }
                    for(int i=0;i<n;i++){
                        float a=i*2*PI/n,b=(i+1)*2*PI/n;
                        for(int j=0;j<4;j++){
                            float r=j*.25f;
                            if(j==0)Face(center,Point(a,.25f),Point(b,.25f),0x677342,earth);
                            else Quad(Point(a,r),Point(a,r+.25f),Point(b,r+.25f),Point(b,r),j<3?0x596535:0x55563a,earth);
                        }
                    }
                    for(int i=0;i<Min(390,(int)(w*d*3.7f+28));i++){
                        V p=Point(R(0,6.28f),Sqrt(R(0,.955f)));
                        Grass(p,.282f,R(.426f,near?1.212f:1.546f),near?14:10,true);
                        if(i%9==1&&p.y>water+.16f)Bush(p+Y*.22f,new V(.867f,.57f,.79f),0x45532c,53,1.38f);
                    }
                    for(int j=0;j<trees;j++){
                        V p=Point(j*2.398f,R(.1f,.66f));
                        Birch(p,near?R(4.79f,7.816f):R(6.107f,13.7f),R(1.78f,3.213f),R(-1.47f,1.18f),near);
                    }
                }
                Begin("MR   Reeds by the steps");
                Bar(-12.4f,55.731f,7.46f,5.67f,1.837f,true,1);
                Bar(12.562f,55.348f,8.758f,4.42f,1.496f,true,1);
                Bar(-6.288f,61.587f,2.642f,2.883f,.531f,true);
                Bar(5.669f,61.362f,2.206f,1.597f,.344f,true);
                Bar(-1.817f,53.814f,3.131f,1.826f,.32f,true);
                for(int i=0;i<109;i++){
                    float x=R(-5,6.2f),z=R(55.41f,61.617f);
                    if(i%4==1)Grass(new V(x,water-.09f,z),.184f,R(.491f,.948f),9,true);
                    if(Abs(x)<1.47f)continue;
                    V p=new V(x,water+.019f,z);
                    float r=R(.063f,.217f);
                    for(int j=0;j<11;j++)Face(p,p+Dir(j*.549f)*r,p+Dir((j+1)*.549f)*r,0x48552e,foliage);
                }
                Finish();
                Begin("MR   Passing meadows");
                Bar(-19.227f,76.887f,6.134f,15.302f,1.157f,false,2);
                Bar(-29.311f,81.057f,10.182f,14.571f,1.78f,false,4);
                Bar(34.618f,73.327f,17.18f,8.471f,1.144f,false,4);
                Bar(8.174f,82.28f,4.78f,3.18f,.775f,false,1);
                // Keep open water in front of the one sluice that still leaks.
                Bar(-12.91f,81.981f,4.35f,5.14f,.483f,false);
                Bar(-14.17f,95.94f,17.32f,5.84f,.803f,false,4);
                Bar(42.814f,90.977f,18.39f,9.711f,1.863f,false,5);
                Bar(-48.371f,79.865f,14.5f,17.48f,1.641f,false,6);
                Finish(false);
                for(int s=-1;s<=1;s+=2){
                    Begin("MR   Canalside "+s);
                    for(int j=0;j<6;j++){
                        Bar(s*(20.63f+j*8.04f),54.127f,7.47f,R(3.92f,7.17f),R(.641f,2.14f),false,2);
                        Birch(P(s*(10.38f+j*7.46f),50.51f),R(7.323f,12.94f),R(1.42f,3.55f),R(-1.17f,1.77f),false);
                    }
                    Finish(false);
                    Begin("MR   Mill side "+s);
                    for(int i=0;i<13;i++)Birch(P(s*R(12,20),-14.7f+i*4.67f),R(9.831f,17.781f),R(2.816f,4.112f),R(-1.74f,1.94f),false);
                    Finish(false);
                }
                Begin("MR   River forest");
                for(int i=-16;i<=16;i++)
                    Birch(new V(i*4.29f,water+.38f,R(105,121)),R(10.88f,19.825f),R(2.746f,4.94f),R(-2,2),false);
                // Irregular ridges behind the treeline extend around all viewing angles.
                for(int ring=0;ring<3;ring++){
                    float r=122+ring*42;
                    V Horizon(int i){
                        float t=i*PI/316;
                        float h=10+ring*7.3f+6.138f*Sin(3*t+ring)+4.21f*Cos(7*t+ring*2)+3.98f*Sin(12*t+.821f*ring)+1.97f*Sin(36*t);
                        return new V(r*1.42f*Cos(t),h,32+r*Sin(t));
                    }
                    for(int i=0;i<632;i++){
                        V a=Horizon(i),b=Horizon(i+1);
                        Quad(a,b,b-Y*64,a-Y*64,0x3b4933,earth);
                        for(int j=0;j<7;j++){
                            V p=V.Lerp(a,b,j/7f);
                            Face(p-(b-a)*.477f-Y*.87f,p+Y*R(.13f,2.68f),p+(b-a)*.411f-Y*.88f,0x384835,foliage);
                        }
                    }
                }
                Finish(false);
            }
        }
    }
}
