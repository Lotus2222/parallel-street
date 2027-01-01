using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Sunshower {
            static void Pine(V p,float h,int c){
                // Keep a clear strip on both sides of the mountain stairway.
                if(p.z<114&&p.z>79){
                    float centre=StairX((112.28f-p.z)/.497f);
                    if(Abs(p.x-centre)<2.77f)p.x=centre+(p.x>=centre?1:-1)*(2.77f+.58f*Abs(p.x-centre));
                }
                V lean=Polar(R(0,tau))*h*.061f;
                Tube(p-Y*h*.14f,p+Y*h*.92f+lean,h*.023f,0x382e21,ridge,5,h*.006f);
                for(int j=0;j<16;j++){
                    float t=j/16f;
                    V u=Polar(j*2.39996f),v=V.Cross(Y,u);
                    float len=h*(.225f-.166f*t)*R(.8f,1.27f);
                    V baseP=p+(Y*h+lean)*(.237f+.711f*t);
                    Spray(baseP,(u+Y*(t-.48f))*len,(v+Y*R(-1.04f,1.04f))*len*.813f,Tone(c,R(.718f,1.26f)),cedar,len*.377f);
                    if(j%2==1)Spray(baseP-Y*h*.087f,Y*len*1.377f+u*len*.285f,v*len,Tone(c,1.06f),cedar);
                }
            }
            static float StairX(float i)=>11.63f-.082f*i-.617f*Sin(i*.137f)-.025f*Pow(Max(0,i-39),2);
            static void Valley(){
                Begin("Sunshower - terraced paddies");
                // The lips curve in plan and every flooded plot has a level water line.
                for(int j=0;j<15;j++){
                    float y=-7.2f-j*1.37f;
                    V Point(float x,int k)=>At(x,y,52.12f+k*(3.65f+.88f*Sin(x*.07f))+k*k*.17f+Min(k,3)*.96f*Sin(x*.13f+.57f*k)+
                        Min(1,k)*1.22f*(PerlinNoise(x*.21f+18,k*1.64f)-.5f));
                    for(int i=-72;i<72;i++){
                        V a=Point(i,j),b=Point(i+1,j),c=Point(i+1,j+1),d=Point(i,j+1);
                        Quad(a,b,c,d,0x90b485,paddy,Y);
                        Quad(a,b,b+Y*(j==0?3.494f:1.45f),a+Y*(j==0?3.49f:1.45f),0x34472b,turf);
                        Quad(c+Y*.087f,d+Y*.087f,d-Z*.49f+Y*.081f,c-Z*.49f+Y*.081f,0x66742f,turf,Y);
                        int blades=j<8?8:3;
                        for(int m=0;m<blades;m++){
                            float f=.14f+.68f*m/blades;
                            float height=.08f+.19f*PerlinNoise(i*.32f+17.4f,j*2.46f+f*.19f);
                            Quad(V.Lerp(a,d,f),V.Lerp(b,c,f),V.Lerp(b,c,f)+Y*height,V.Lerp(a,d,f)+Y*height,0x749441,turf);
                        }
                        if(j<11&&i%19==j%5){
                            V edge=V.Lerp(a,b,.42f)+Y*.187f,far=V.Lerp(d,c,.42f)+Y*.187f;
                            Quad(edge-X*.191f,far-X*.17f,far+X*.17f,edge+X*.191f,0x65572a,turf,Y);
                        }
                        if(Abs(i)>11&&R()<.014f)Pine(d,R(3,8),0x315232);
                    }
                }
                Close(0,false);
                Begin("Sunshower - island of cedars");
                // A promontory rises out of the white valley. Red sanctuary at the lip.
                V crown=At(12.7f,-6.81f,117);
                Mass(crown-Y*9,X*15,Y*9,Z*14,rock);
                float Hill(float a)=>13.74f+1.62f*Sin(a*5)+.77f*Cos(a*8);
                for(int j=0;j<96;j++){
                    float a=j*tau/96,b=(j+1)*tau/96;
                    V Vtx(float t,int layer){
                        V pt=crown+Polar(t)*Hill(t)*(1+layer*.499f)-Y*(layer*5.413f+(.58f+layer*.74f)*Sin(t*7)+layer*.77f*Cos(t*17));
                        float i=(112.28f-pt.z)/.497f;
                        if(i>0&&Abs(pt.x-StairX(i))<4.25f)
                            pt.y=Min(pt.y,crown.y-1.13f-.018f*i-.286f*Max(0,i-13));
                        return pt;
                    }
                    Face(crown,Vtx(a,0),Vtx(b,0),0x3a5b2b,turf);
                    for(int k=0;k<5;k++)Quad(Vtx(a,k),Vtx(a,k+1),Vtx(b,k+1),Vtx(b,k),k==0?0x355627:0x394f40,k<2?turf:rock);
                    if(Sin(a)>.12f||Abs(Cos(a))>.62f)Pine(Vtx(a,0),R(3f,12f),0x2e5938);
                    for(int k=1;k<4;k++){
                        V p=V.Lerp(Vtx(a,k),Vtx(a,k-1),R(.04f,.96f));
                        if(j%3==1||k==1)Pine(p,R(2.17f,7.9f),0x325331);
                        if(p.z<114&&Abs(p.x-StairX((112.28f-p.z)/.497f))<2.83f)
                            p.x+=p.x>StairX((112.28f-p.z)/.497f)?2.65f:-2.65f;
                        Leaves(p,R(1.89f,3.98f),Pick(0x476835,0x214227,0x4e632f),bush,11);
                    }
                }
                for(int j=0;j<64;j++){
                    float x=R(-12,12);
                    Pine(crown+X*x+Z*R(3,9),R(7.7f,14.5f),0x284e34);
                }
                for(int j=0;j<3;j++)Block(crown-Y*.485f+X*(j-1)*3.2f,3.28f,1.2f,10,0x5c6150,rock);
                V Step(int i)=>At(StairX(i),crown.y+.19f-.018f*i-Max(0,i-13)*.286f,112.28f-.497f*i);
                var old=Random.state;
                Random.InitState(1442);
                for(int i=0;i<63;i++){
                    V q=Step(i);
                    Block(q,2.72f,.36f,.591f,0x77776a,granite);
                    Block(q-Y*6.59f,3.16f,13.18f,.609f,0x484738,rock);
                    for(int k=-1;k<=1;k+=2){
                        V a=q+X*k*1.338f;
                        if(i%3==0)Block(a+Y*.377f,.113f,1.13f,.124f,0x9a2a12,red);
                        Edge(a+Y*.826f,Step(i+1)+X*k*1.338f+Y*.826f,.107f,0xc4401e,red);
                        if(i%2==0){
                            V bank=q+X*(k*R(2.56f,3.92f));
                            Tube(bank-Y*7.2f,bank+Y*R(-.41f,.43f),3.51f,0x455532,rock,7,1.46f,true);
                            Leaves(bank,R(1.57f,2.65f),Pick(0x355d21,0x607636,0x447035),bush,14);
                        }
                    }
                }
                Random.state=old;
                Close(0,false);
                Shrine(crown.x,crown.z,crown.y,192,5,1.746f);
                Begin("Sunshower - ridge folds");
                for(int j=0;j<5;j++){
                    float z=150+j*63,h=z-51;
                    V Summit(float x){
                        float k=x/h;
                        float up=.013f+j*.037f+.065f*Sin(k*3.39f+3.41f*j)+.101f*Min(1,Abs(k+.16f))
                            +.138f*(PerlinNoise(k*3.253f+23,91.72f+j*4.127f)-.5f)
                            +.062f*(PerlinNoise(k*14.12f+70,7.3f+j*4)-.5f)
                            +.022f*(PerlinNoise(k*61.8f+41,67.3f+j*5)-.5f)+.0034f*Sin(387*k+j);
                        return At(x,up*h,z+Sin(.038f*x+2*j)*10);
                    }
                    for(int k=-331;k<331;k++){
                        float x=k*1.37f;
                        V a=Summit(x),b=Summit(x+1.37f);
                        V Base(V u)=>u-Y*(u.y+47)-Z*20;
                        int c=Tone(0x183e38,1-j*.036f);
                        Quad(a,b,Base(b),Base(a),c,ridge);
                        if(j<3){
                            for(int q=0;q<3;q++){
                                V p=V.Lerp(a,Base(a),q==0?0:R(0,.34f))-Z*.71f;
                                V u=Y*R(1.2f,4.8f);
                                Spray(p-Y*1.41f,u+Y*1.8f,X*R(.57f,1.63f),Tone(c,R(.81f,1.29f)),cedar);
                            }
                        }
                    }
                }
                for(int side=-1;side<=1;side+=2)for(int j=0;j<59;j++){
                    float z=62+j*2;
                    V A(float u)=>At(side*(32+.454f*(u-60)+4*Sin(u*.139f)),-2.5f+.117f*(u-62)+3*Cos(u*.14f),u);
                    V a=A(z),b=A(z+2);
                    Quad(a,b,b-Y*86-X*21*side,a-Y*86-X*21*side,0x254231,ridge);
                    Pine(a,R(4,12),0x25452f);
                }
                Close(0,false);
            }
            static void Shower(){
                mat=Surface("SunshowerRain");
                Begin("Sunshower - rain through leaves");
                // Quad corner index plus a stable phase. The GPU integrates the fall;
                // water from eaves and twigs stays attached to its emitter.
                void Particle(V p,int kind,float u){
                    int k=pts.Count;
                    for(int j=0;j<4;j++)Pt(p,Y,0xffffff,kind*4+j,u);
                    Tri(k,k+1,k+2);Tri(k,k+2,k+3);
                }
                for(int i=0;i<29500;i++)Particle(At(R(0,1),R(0,1),R(0,1)),0,R());
                foreach(V p in streams)if(p.y>G(p.z)+1)Particle(p,1,R());
                foreach(V p in drops)Particle(p,2,R());
                for(int j=0;j<3570;j++)Particle(Ground(R(-2.69f,2.69f),R(-13.8f,52),.016f),3,R());
                Close(29,false);
                group.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(At(0,6,20),new V(142,85,175));
            }
        }
    }
}

