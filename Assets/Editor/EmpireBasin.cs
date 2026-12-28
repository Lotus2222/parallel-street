using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Empire {
            const float surface=Walk.CanalLevel, quay=surface+.806f;
            public static void Basin(){
                // The canal turns behind both banks. Keep it long enough for the side views over the parapet.
                Begin("HL   Canal and towpath");
                B(0,surface-.086f,66.5f,298,.172f,35.32f,0x233338,pool);
                B(0,quay-.671f,151.676f,314,1.342f,140,0x2f432d,lawn);
                B(0,quay-.644f,82.11f,309,1.291f,1.44f,0x706d67,brickwork);
                B(0,quay-.016f,83.616f,301,.086f,4.61f,0x908b79,path);
                for(int j=-43;j<=43;j++){
                    B(j*1.665f,quay+.02f,81.397f,1.654f,.226f,.49f,Tone(stoneBlue,R(.83f,1.15f)),stone);
                    if(j%3==0){
                        V p=new V(j*1.665f+.037f,quay+.066f,81.656f);
                        Disc(p+V.up*.114f,.106f,.249f,iron,metal,10);
                        Disc(p+V.up*.232f,.143f,.065f,iron,metal,10);
                    }
                }
                for(int j=-2;j<=2;j++){
                    B(j*1.252f+.866f,quay+.03f,86.802f,1.24f,.083f,2.62f,0x878478,path);
                }
                for(int l=4;l<Walk.CanalLights.Length;l++)Lamp(l);
                // Outlying lamps stay subordinate when the camera looks across the water.
                for(int q=-1;q<=1;q+=2){
                    B(0,quay-.411f,q<0?55.16f:53.19f,161,.791f,2.561f,0x3c4831,lawn);
                    for(int j=0;j<17;j++){
                        float x=q*(6.62f+j*2.76f);
                        float h=R(.76f,1.61f);
                        B(x,quay+h*.47f,85.974f,2.872f,h,1.72f,0x344731,hedge);
                        for(int i=0;i<3;i++)
                            Bush(new V(x+i*.848f-.914f,quay+h*.852f,85.694f),new V(.886f,h*.455f,.884f),0x36472d,72,1.14f);
                    }
                }
                Finish(false);
                // Ordinary shuttered houses, chimney pots, dormers, very few occupied windows.
                House("the two windows",new V(.76f,quay,88.023f),180,13.22f,8.581f,2,3,29,true);
                House("garden lodge",new V(-10.02f,quay,91.317f),180,7.287f,8.07f,1,2,30,false);
                House("west quay",new V(-20.639f,quay,89.354f),188,10.365f,8.221f,2,4,31,false,true);
                House("east quay",new V(14.365f,quay,89.414f),179,8.114f,9.012f,2,3,32,false,true);
                for(int q=-1;q<=1;q+=2)for(int i=0;i<6;i++){
                    float x=q*(32.36f+12.312f*i),z=R(88.51f,94.72f);
                    House("return "+q+" "+i,new V(x,quay,z),180+R(-6,6),R(8.42f,11.151f),8.73f,i%3==1?3:2,3,35+i+(q+1)*4,false,i%3==0);
                }
                // A handful of deeper roofs visible in the gaps rather than a uniform skyline.
                for(int i=-6;i<=6;i++){
                    if(Abs(i)<2)continue;
                    House("ridge "+i,new V(i*18.46f,quay,121.285f+R(-8,13)),180+R(-19,19),14.61f,9.92f,i%3==0?4:3,4,51+i,false);
                }

                Begin("HL   Lime avenue");
                // One broad, asymmetric crown cuts the sky much higher than the roof.
                Crown(new V(-9.383f,quay,86.948f),23.18f,6.922f,.481f,0x314430,true);
                Crown(new V(9.357f,quay,87.059f),14.498f,3.263f,.207f,0x324533,true);
                Crown(new V(21.581f,quay,88.726f),16.661f,5.381f,.832f,0x273d2a,true);
                Crown(new V(-15.032f,quay,89.004f),14.42f,4.97f,-.63f,0x384930,true);
                Finish(false);
                for(int s=-1;s<=1;s+=2){
                    Begin("HL   Towpath trees "+s);
                    for(int i=0;i<12;i++){
                        float x=s*(22.627f+R(-1,1)+i*6.369f);
                        Crown(new V(x,quay,86.073f+R(.56f,1.58f)),R(8.7f,15.29f),R(1.4f,3.838f),R(-.628f,.6f),0x304132,false);
                    }
                    for(int i=0;i<8;i++){
                        float x=s*(8.716f+i*5.141f);
                        Crown(new V(x,quay,55.363f),R(4.813f,7.84f),R(1.687f,2.957f),s*.435f,0x2b402b,false);
                    }
                    Finish(false);
                }
                Begin("HL   Back gardens");
                for(int i=0;i<29;i++){
                    float x=(i-14)*5.14f,z=R(101.716f,108.61f);
                    Crown(new V(x,quay,z),R(7.48f,15.5f),R(2.85f,5.16f),R(-1,1),0x354632,false);
                }
                Finish(false);
                for(int side=-1;side<=1;side+=2)Bridge(side);
                Begin("HL   Water margin");
                // A few reeds and lily pads gather against the sheltered side of the canal.
                for(int i=0;i<51;i++){
                    float x=R(-24,24),z=R(56.24f,58.06f);
                    float h=R(.331f,1.412f);
                    for(int j=0;j<19;j++){
                        V v=Polar(R(0,tau)),a=new V(x,surface-.062f,z)+v*R(0,.312f);
                        Blade(a,v*R(.108f,.532f)+V.up*R(h*.63f,h),.066f,0x485335,.019f);
                    }
                }
                for(int i=0;i<19;i++){
                    V c=new V(R(-22,22),surface+.008f,i<9?R(76.4f,80.632f):R(58.1f,63.71f));
                    if(Abs(c.x)<3)continue;
                    for(int j=0;j<8;j++){
                        V p=c+Polar(j*2.4f)*R(.13f,1.327f);
                        Disc(p+V.up*.003f*j,R(.087f,.261f),.017f,0x384935,hedge,12);
                    }
                }
                Finish(false);
            }

            // The side views terminate in a low masonry bridge. Its three openings and their
            // stone linings continue through to the other side and into the planar reflection.
            static void Bridge(int side){
                float x=side*49.27f;
                for(int i=0;i<3;i++){
                    int id=72+4*side+i;
                    float at=side*(16.72f+i*10.832f),front=49.6f-i*.372f;
                    House("embankment "+side+" "+i,P(at,front),0,9.677f,8.71f,i==1?3:2,3,id,false,(side<0)==(i==1));
                }
                Begin("HL   Bridge "+side);
                const float width=3.48f,step=8.48f,start=56.25f;
                float Deck(float z)=>grade-.085f*(z-52);
                V Up(float z)=>new V(x,Deck(z),z);
                V dx=V.right*width*.5f;
                // Abutments, piers and stairs down to the towpath.
                B(x,grade-2.88f,54.12f,width,5.39f,4.59f,0x68645a,stone);
                for(int j=0;j<=3;j++){
                    float z=start+j*step;
                    B(x,surface+.345f,z,width+.29f,1.705f,1.16f,0x615949,stone);
                    B(x,surface+1.169f,z,width+.526f,.19f,1.387f,putty,stone);
                }
                for(int j=0;j<3;j++){
                    V Arch(float t,float thick){
                        float z=start+step*(j+.5f)-(step*.5f-.555f+thick)*Cos(t);
                        float rise=Deck(z)-surface-1.822f+thick;
                        return new V(x,surface+1.199f+Sin(t)*rise,z);
                    }
                    for(int k=0;k<23;k++){
                        float a=PI*k/23,b=PI*(k+1)/23;
                        V u=Arch(a,0),v=Arch(b,0);
                        Quad(u-dx,u+dx,v+dx,v-dx,0x696457,stone);
                        for(int sign=-1;sign<=1;sign+=2){
                            V outwards=dx*sign;
                            Quad(u+outwards,v+outwards,Up(v.z)+outwards,Up(u.z)+outwards,0x755447,brickwork);
                            float gap=.004f;
                            V edge=outwards*1.034f;
                            float thick=k==11?.453f:.314f;
                            Quad(Arch(a+gap,0)+edge,Arch(b-gap,0)+edge,
                                 Arch(b-gap,thick)+edge,Arch(a+gap,thick)+edge,k%3==1?0x9e9381:putty,stone);
                        }
                    }
                    for(int s=-1;s<=1;s+=2){
                        V p=Up(start+j*step)+dx*s;
                        B(p.x,p.y-.851f,p.z,.132f,1.69f,1.106f,stoneBlue,stone);
                    }
                }
                for(int i=0;i<=3;i++){
                    V top=Up(start+i*step);
                    float h=top.y-surface-1.17f;
                    Box(top-V.up*h*.5f,dx,V.up*(h*.5f+.025f),new V(0,-.025f,.56f),0x887b6b,stone);
                }
                V a0=Up(51.97f),a1=Up(81.75f);
                Box((a0+a1)*.5f,dx*1.08f,V.up*.133f,(a1-a0)*.5f,putty,stone);
                for(int s=-1;s<=1;s+=2){
                    V edge=dx*s;
                    Tube(a0+V.up+edge,a1+V.up+edge,.054f,iron,metal,8);
                    for(int i=0;i<=91;i++){
                        V v=V.Lerp(a0,a1,i/91f)+edge;
                        B(v.x,v.y+.535f,v.z,.076f,.941f,.058f,iron,metal);
                        if(i%13==0)B(v.x,v.y+.527f,v.z,.334f,1.187f,.344f,stoneBlue,stone);
                    }
                }
                for(int j=0;j<13;j++)B(x,Lerp(Deck(81.75f),quay,(j+.35f)/13)-1.46f,
                    81.92f+j*.347f,width,2.99f,.35f,stoneBlue,stone);
                for(int i=0;i<6;i++)
                    Crown(new V(side*(64+i*3.46f),surface-.4f,54+i*5.382f),R(7,15),R(3,6),side*.73f,0x304833,false);
                Finish(false);
            }

            // Branches split upward with a few low hanging masses, then a broken outer edge of leaf sprays.
            static void Crown(V p,float h,float w,float lean,int leafColour,bool close){
                V fork=p+new V(lean*.42f,h*.286f,0);
                Tube(p-V.up*.21f,fork,.026f*h,0x463a31,oak,12,.017f*h);
                int count=close?27:11;
                for(int j=0;j<count;j++){
                    float f=j/(float)count,t=j*2.39996f;
                    V outwards=Polar(t);
                    V top=p+V.up*(h*(.429f+.449f*f))+V.right*lean+
                        outwards*(w*R(.414f,.839f)*Sqrt(1-f*f)*(.921f+f*.229f));
                    if(close&&h>21){
                        top.x-=2.27f*(f-.56f);
                        top.y+=.616f*Sin(1.37f*j);
                    }
                    V knee=V.Lerp(fork,top,.518f)-V.up*R(.157f,.813f);
                    Tube(fork,knee,h*.01f,0x433a33,oak,7,h*.006f);
                    Tube(knee,top,.0064f*h,0x463b35,oak,7,.0026f*h);
                    int c=Tone(leafColour,R(.76f,1.21f));
                    float radius=w*R(.365f,.542f);
                    V extent=new V(radius,R(.105f,.179f)*h,radius);
                    // Filled interiors are recessed behind the broken outline, never on the silhouette.
                    Orbital.Pod(top,.792f*extent.x,.766f*extent.y,.796f*extent.z,c,leaf,close?10:8);
                    Bush(top,extent,c,close?218:54,Max(1.28f,radius*1.019f));
                    if(close)for(int j2=0;j2<10;j2++){
                        V tip=top+V.Scale(Random.onUnitSphere,extent)*R(.818f,1.14f);
                        Tube(top,tip,h*.0021f,0x39372e,oak,5,.022f);
                        Bush(tip,extent*.316f,Tone(c,R(.735f,1.24f)),37,1.132f);
                    }
                }
            }
        }
    }
}
