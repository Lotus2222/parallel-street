using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Shambhala {
            static void VotiveScarf(V knot,float length,float width,int color,float phase){
                // Bound to the timber at the top. The loose ends keep a slight twist.
                Ovoid(knot,At(.174f,.089f,.152f),color,cloth,12,6);
                for(int i=0;i<=34;i++){
                    float v=i/34f;
                    V mid=knot+length*v*At(.519f+.167f*v,-.804f+.116f*v,.282f);
                    float curl=phase+v*4.13f;
                    V u=At(Cos(curl),.428f*Cos(curl),Sin(curl))*width;
                    for(int j=0;j<5;j++){
                        float t=j*.25f;
                        V p=mid+(t-.5f)*u+Z*(.025f*Sin(t*6.81f+v*8));
                        if(i==34)p.y+=.073f*Sin(j*4.87f+phase);
                        PointUV(p,Z,i==30||i==27?0xd79831:color,streamer,t,v);
                        int a=pts.Count-1;if(i*j>0)Joint(a-6,a-5,a,a-1);
                    }
                }
            }
            static void Belfry(){
                Begin("Shambhala - bell at the precipice",-4.746f,G(50.516f),50.516f);
                for(int s=-1;s<=1;s+=2){
                    V p=X*s*1.426f;
                    Batter(p-Y*.294f,1.017f,1.248f,1.129f,.156f,0x826d54,masonry);
                    Block(p+Y*.92f,.933f,.182f,.984f,0x4b3625,masonry,.026f);
                    Block(p+Y*2.401f,.379f,3.086f,.456f,0x60231b,bark,.036f);
                    for(int j=0;j<5;j++){
                        float y=1.107f+.074f*j;
                        Block(p+Y*y,.443f,.062f,.506f,j==2?0xad6229:0x4a3323,bronze);
                    }
                    for(int k=-1;k<=1;k+=2){
                        Edge(p+Y*2.901f+Z*k*.166f,p-X*s*.741f+Y*3.752f+Z*k*.166f,.166f,0x462415,bark);
                        Panel(p+Y*2.575f+Z*k*.235f,X*k*.139f,Y*.151f,5);
                    }
                    Block(p+Y*3.729f,.537f,.189f,.672f,blue);
                    Block(p+Y*3.836f,.704f,.098f,.739f,0xb37a38,painted);
                    for(int k=0;k<4;k++){
                        V a=p+Y*(1.738f+.073f*k);
                        Fillet(t=>a+At(.29f*Cos(t*tau),.022f*Sin(t*12),.339f*Sin(t*tau)),.034f,.034f,
                            k==1?0xb9985e:k==3?0x893516:0x945831,bark,32,7);
                    }
                    VotiveScarf(p-Z*.327f+Y*1.973f,s>0?1.6f:1.044f,.249f,s>0?0xb32c17:0xffe3a7,s);
                }
                Block(At(0,4.076f,0),4.206f,.401f,.604f,0x4b2c1b,bark,.042f);
                Block(At(0,4.302f,0),4.427f,.092f,.839f,0x7d2516,painted,.018f);
                Block(At(0,4.392f,0),4.597f,.119f,.942f,0x32251e,bark,.022f);
                for(int i=-7;i<=7;i++){
                    V a=At(i*.263f,4.037f,-.345f);
                    Block(a,.194f,.194f,.135f,0x822718,bark,.015f);
                    Panel(a-Z*.071f,-X*.077f,Y*.081f,10);
                }
                for(int i=-2;i<=2;i++)Loop(At(i*.083f,4.057f,0),Y*.443f,Z*.492f,.044f,0x4f361c,21);
                Loop(At(0,3.473f,0),X*.193f,Y*.263f,.064f,0x513423,30);
                Tube(At(0,3.31f,0),At(0,3.021f,0),.146f,0x996230,bronzeBell,24,.246f,true);
                float[] profile={.873f,.881f,.797f,.732f,.712f,.705f,.689f,.666f,.641f,.621f,.586f,.521f,.406f,.173f,.02f};
                V bell=Y*1.192f;
                V Shell(float u,float v,float offset=0)=>bell+Y*v*1.944f+Polar(u*tau)*(Curve(v,profile)+offset);
                Skin(78,50,(u,v)=>Shell(u,v),0x926137,bronzeBell,(u,v)=>.793f+.179f*Sin(PI*v),true);
                Skin(68,24,(u,v)=>Shell(u,v,-.068f),0x302220,bronzeBell,null,true);
                Skin(74,3,(u,v)=>Shell(u,0,-v*.068f),0x583f26,bronzeBell,null,true);
                foreach(float h in new[]{.019f,.078f,.222f,.257f,.661f,.691f,.718f,.898f})
                    Fillet(t=>Shell(t,h,.008f),.022f,.022f,0xb78241,bronzeBell,68,7);
                for(int i=0;i<16;i++){
                    float u=i/16f;
                    V normal=Polar(u*tau);
                    Panel(Shell(u,.469f,.011f),V.Cross(Y,normal)*.124f,Y*.279f,11,0xb17b31);
                    for(int j=0;j<3;j++)Ovoid(Shell(u,.758f+.045f*j,.014f),At(.039f,.038f,.038f),0xc89146,bronzeBell,9,5);
                    for(int side=-1;side<=1;side+=2)
                        Fillet(t=>Shell(u+side*.031f*t,.109f+.086f*Sin(t*PI*.5f),.006f),.011f,.014f,0xc4823a,bronzeBell,9,6);
                }
                Tube(bell+Y*.711f,bell-Y*.201f,.046f,0x48291e,clapper,10);
                Ovoid(bell-Y*.206f,At(.119f,.178f,.119f),0x563a26,clapper,16,10);
                VotiveScarf(At(-1.981f,3.956f,-.347f),1.401f,.189f,0xb3361b,2.329f);
                VotiveScarf(At(-1.974f,3.897f,-.346f),1.31f,.168f,0xf3af32,.3f);
                Finish();
            }
            static void Choughs(){
                Begin("Shambhala - thermal over the gorge",0,3,79);
                for(int bird=0;bird<12;bird++){
                    void Feather(V a,V b,V c,V d,int dye){
                        int i=pts.Count;
                        void Corner(V v)=>PointUV(v,Y,dye,wing,Clamp01((Abs(v.x)-.049f)*1.54f),bird);
                        Corner(a);Corner(b);Corner(c);Corner(d);Joint(i,i+1,i+2,i+3);
                    }
                    Feather(At(-.08f,0,.01f),At(0,.058f,.279f),At(.08f,0,.01f),At(0,-.083f,-.178f),0x18151a);
                    Feather(At(-.038f,0,.191f),At(0,.012f,.321f),At(.038f,0,.191f),At(0,-.061f,.117f),0x211c1c);
                    Feather(At(-.053f,0,-.083f),At(.053f,0,-.083f),At(.122f,.011f,-.337f),At(-.122f,.011f,-.337f),0x21181a);
                    for(int s=-1;s<=1;s+=2){
                        Feather(At(.027f*s,-.021f,-.123f),At(.029f*s,.018f,.161f),
                            At(.356f*s,.086f,.121f),At(.394f*s,.038f,-.097f),0x2d272a);
                        for(int i=0;i<7;i++){
                            float v=i/6f,z=.121f-.219f*v;
                            V baseFeather=At(s*(.335f+.035f*v),.071f-.032f*v,z);
                            V end=At((.626f+.049f*Sin(v*PI)-.129f*v)*s,.037f,z-.023f-v*.107f);
                            Feather(baseFeather,baseFeather-Z*.062f,end-Z*.031f,end,0x171821);
                        }
                    }
                }
                Finish(false);
                // Vertex motion covers the whole thermal, including the far side of the arc.
                group.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(V.zero,At(88,52,59));
            }
        }
    }
}
