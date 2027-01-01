using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Nar {
            // The gavit projects in front of the nave. A single open black aperture
            // gives the long view down the street a dark centre surrounded by relief.
            static void SanctuaryFront(){
                V q=new V(-.83f,-5.28f,91.82f);
                V At(float x,float y,float z)=>q+new V(x,y,-z);
                void Mirror(System.Action make,V p){
                    int i=pts.Count;make();
                    for(;i<pts.Count;i++){
                        var v=pts[i];v.z=2*p.z-v.z;pts[i]=v;
                        var n=normals[i];n.z=-n.z;normals[i]=n;
                    }
                }
                void Flower(V p,float r,int k,int col,int n)=>Mirror(()=>Rosette(p,r,k,col,n),p);
                int c=0xd7af82;
                Stone(At(0,3.417f,1.329f),9.12f,6.864f,3.72f,0xaa7857);
                Gable(At(0,6.85f,1.327f),Z*2.123f,X*4.923f,1.699f,0x412924);
                Stone(At(0,1.868f,3.198f),3.284f,3.978f,.246f,0x130e10,night);
                Disc(At(0,3.824f,3.329f),1.653f,black,night);
                Mirror(()=>Arch(At(0,3.82f,4.068f),1.658f,1.649f,.571f,.807f,c),At(0,0,4.068f));
                Mirror(()=>Arch(At(0,3.82f,3.844f),2.215f,2.202f,.307f,.647f,ash),At(0,0,3.844f));
                Flower(At(0,7.47f,3.472f),.636f,carved,ivory,12);
                for(int j=-9;j<=9;j++)Flower(At(j*.464f,6.539f,3.282f),.218f,carved,ivory,7);
                for(int s=-1;s<=1;s+=2){
                    Column(At(s*1.943f,0,3.834f),3.819f,.256f,c);
                    Column(At(s*2.36f,0,3.52f),3.823f,.145f,ash);
                    Column(At(s*4.23f,0,3.539f),6.429f,.292f,c);
                    V stela=At(s*3.29f,.211f,3.39f);
                    Mirror(()=>CrossStone(stela,1.113f),stela);
                    Flower(At(3.26f*s,4.929f,3.269f),.592f,carved,ivory,12);
                    for(int j=0;j<2;j++){
                        float x=(5.29f+j*1.625f)*s;
                        Stone(At(x,5.93f,.051f),.61f,4.79f,.348f,black,night);
                        Arch(At(x,8.23f,.396f),.349f,.521f,.244f,.389f,c);
                        Column(At(x-.537f,0,.253f),8.261f,.142f,c);
                        Column(At(x+.537f,0,.253f),8.261f,.142f,c);
                    }
                    Rosette(At(2.981f*s,10.267f,.556f),.601f,carved,ivory,9);
                }
                for(int j=0;j<5;j++)Stone(At(0,.212f-j*.061f,4.424f+j*.673f),7.3f+.43f*j,.241f,.713f,ivory);
                Flower(At(0,12.551f,.542f),1.146f,carved,c,18);
                V top=At(0,10.366f,.344f);
                Tube(top-Y*1.29f,top+Y*1.214f,.154f,0x543527,carved,8);
                Tube(top-X*.951f+Y*.352f,top+X*.951f+Y*.352f,.15f,0x543527,carved,8);
            }
            static void Well(){
                V p=new V(-.83f,-8.337f,66.31f);
                Tube(p,p+Y*.137f,5.47f,0xb69371,rock,24,-1,true);
                for(int m=0;m<96;m++){
                    V A(float r)=>p+Polar(PI*m/48)*r;
                    V B(float r)=>p+Polar(PI*(m+1)/48)*r;
                    float a=3.86f+.818f*Cos(PI*m*.25f),b=3.86f+.818f*Cos(PI*(m+1)*.25f);
                    V y=Y*.149f;
                    void Band(float lo,float hi,int col)=>Quad(A(lo)+y,B(lo)+y,B(hi)+y,A(hi)+y,col,rock,Y);
                    Band(1.37f,4.79f,0x514035);
                    y+=Y*.012f;
                    Quad(A(1.519f)+y,B(1.519f)+y,B(b)+y,A(a)+y,m%8<4?0x754643:0x874c4b,rock,Y);
                    Quad(A(a)+y,B(b)+y,B(b+.099f)+y,A(a+.099f)+y,ivory,rock,Y);
                    Band(4.81f,5.19f,m%2==1?ivory:0x3c2522);
                }
                Tube(p+Y*.17f,p+Y*.61f,1.93f,0x604539,rock,12,2.107f,true);
                Tube(p+Y*.621f,p+Y*.64f,1.91f,0x392e2a,bronze,28,-1,true);
                for(int i=0;i<24;i++){
                    V u=Polar(PI*i/12),v=V.Cross(u,Y);
                    PlainBox(p+u*2.037f+Y*.64f,u*.173f,Y*.119f,v*.263f,ivory,rock);
                }
                Tube(p+Y*.63f,p+Y*1.53f,.59f,ash,carved,14,.347f,true);
                Throw(p+Y*1.261f,Y,X,1.227f,.538f,bowl,0xc69065,rock,36);
                Vessel(p+Y*1.46f,1.017f,0);
                for(int s=-1;s<=1;s+=2)for(int i=0;i<4;i++){
                    V q=new V(s*(7.92f+i*.318f),-8.35f,56.921f+i*5.407f);
                    if((s==1&&i==2)||(s==-1&&i==1))continue;
                    int first=pts.Count;CrossStone(q,i%3==1?1.096f:i==0?.859f:1.27f);
                    for(int j=first;j<pts.Count;j++){
                        var pt=pts[j];pt.z=2*q.z-pt.z;pts[j]=pt;
                        var nn=normals[j];nn.z=-nn.z;normals[j]=nn;
                    }
                    if(s==1&&i==0||s==-1&&i==2){
                        Vessel(q-Z*1.294f-X*.773f,1.266f,1);
                        Vessel(q-Z*1.664f,.583f,2);
                    }
                }
            }
            static void Vines(){
                var state=Random.state;
                Random.InitState(1704);
                Begin("Nar - vine arbour");
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<5;i++){
                        if(s==-1&&i==0)continue;
                        float z=i==0?-.53f:i==1?9.41f:i==2?17.71f:i==3?29.83f:38.62f;
                        V p=P(s*3.367f,z);
                        int c=0x37221b;
                        V top=p+Y*R(3.41f,4.23f);
                        Tube(p-Y*.12f,top,.091f,c,bark,8,.057f);
                        Tube(top-X*.43f*s,top+X*2.647f*s,.078f,oak,wood,9,-1,true);
                        for(int j=0;j<9;j++){
                            V a=top+X*s*R(-.29f,1.79f);
                            V b=a+new V(R(-.733f,.359f)*s,R(-.407f,.92f),R(-1.756f,1.945f));
                            Tube(a,b,.021f,oak,bark,6,.008f);
                            for(int l=0;l<13;l++){
                                V m=V.Lerp(a,b,R())+Polar(R(0,6.28f))*R(.04f,.37f);
                                V u=Polar(R(0,6.27f));
                                int col=Pick(0x39351b,0x4a4724,0x6b592b,0x413b1c);
                                for(int k=-1;k<=1;k++){
                                    V v=(u+V.Cross(u,Y)*.47f*k)*R(.093f,.264f)-Y*R(.07f,.209f);
                                    V w=V.Cross(v,Y)*.37f;
                                    Quad(m,m+v*.56f-w,m+v,m+v*.57f+w,col,rock);
                                }
                            }
                            if(j%3==0)for(int g=0;g<23;g++){
                                V q=b+Polar(2.43f*g)*(.086f-g*.00336f)-Y*.0137f*g;
                                Throw(q,Y,X,.034f,.043f,jewel,Pick(0x452633,0x291527,0x5f2d33),clay,6);
                            }
                        }
                        for(int j=0;j<9;j++){
                            V q=p+D*R(-1.526f,1.316f)+X*s*R(-.187f,.16f);
                            for(int l=0;l<9;l++){
                                V u=Polar(l*2.47f)*R(.069f,.163f);
                                V v=q+Y*R(.097f,.316f)+u,w=V.Cross(Y,u)*.246f;
                                Face(q,v+w,v-w,Pick(0x4a4826,0x6f5c2b),rock);
                            }
                            if(j%2==0){
                                V v=q+Y*R(.255f,.483f);
                                Tube(q,v,.006f,0x50421a,wood,4);
                                for(int l=0;l<6;l++){
                                    V a=Polar(l*PI/3)*.056f;
                                    Face(v,v+a+Y*.04f,v+V.Cross(Y,a)+Y*.06f,blood,clay);
                                }
                            }
                        }
                    }
                }
                Finish();Random.state=state;
            }
        }
    }
}
