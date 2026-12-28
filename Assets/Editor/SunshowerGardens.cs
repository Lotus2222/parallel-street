using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Sunshower {
            // Kind + U/4 leaves the integer material code intact. V also
            // controls the bend so the base of every bough stays on its twig.
            static void Spray(V p,V dir,V width,int col,int k,float twist=0){
                int i=pts.Count;
                V n=V.Cross(width,dir).normalized;
                if(n.y<0)n=-n;
                n=(n+Y*.48f).normalized;
                void Corner(V a,float u,float v){
                    Pt(a,n,col,k,v);
                    ids[ids.Count-1]=new Vector2(k+u*.25f,v);
                }
                // Give the nearer branches a camber and rolled outer edges.
                // The two sides then respond separately to transmitted light.
                if(Abs(p.x)<8.2f&&p.z<56&&p.z> -18&&dir.sqrMagnitude>.042f){
                    float len=dir.magnitude;
                    var cross=width.normalized;
                    for(int j=0;j<3;j++){
                        float t=.5f*j,curve=j==1?1:0;
                        V centre=p+dir*t+Y*(curve*len*(k==fern?.156f:.086f));
                        V side=width*(1-.21f*t)+Y*(twist*t);
                        for(int h=-1;h<=1;h++){
                            float fold=Abs(h)*width.magnitude*(k==maple?.179f:.227f);
                            V norm=(n+cross*(h*.42f)+dir.normalized*(t-.5f)*.451f).normalized;
                            BotanicalVertex(centre+side*h-Y*fold,norm,Tone(col,.882f+t*.163f),k,(h+1)*.5f,t);
                            if(h<0||j==0)continue;
                            int b=i+j*3+h+1;
                            Joint(b-4,b-3,b,b-1);
                        }
                    }
                    return;
                }
                Corner(p-width,0,0);Corner(p+width,1,0);
                Corner(p+dir+width+Y*twist,1,1);Corner(p+dir-width-Y*twist,0,1);
                Tri(i,i+1,i+2);Tri(i,i+2,i+3);
            }
            static void Leaves(V p,float r,int color,int k,int n){
                for(int j=0;j<n;j++){
                    float t=R(0,tau);
                    V u=Polar(t),w=Polar(t+PI*.5f);
                    V a=p+u*R(-.27f,.35f)*r+Y*r*R(-.322f,.351f);
                    V f=u*R(.57f,1.21f)+Y*R(-.54f,.69f);
                    float span=k==bush&&r>1.4f?.705f:1;
                    Spray(a,f*r*span,w*R(.34f,.72f)*r*span,Tone(color,R(.731f,1.22f)),k,r*R(-.37f,.37f));
                    if(j==0&&Abs(p.x)<4.7f)drops.Add(a+f*r*.82f);
                }
            }
            static void BotanicalVertex(V p,V n,int c,int kind,float u,float v){
                Pt(p,n,c,kind,v);ids[ids.Count-1]=new Vector2(kind+u*.25f,v);
            }
            static void Lamina(V stem,V tip,V side,V mid,int c){
                V n=V.Cross(side,tip-stem).normalized;
                if(n.y<0)n=-n;
                int start=pts.Count;
                for(int j=0;j<=4;j++){
                    float t=j*.25f;
                    V arch=V.Lerp(stem,tip,t)+(mid-(stem+tip)*.5f)*Sin(PI*t);
                    for(int s=-1;s<=1;s++){
                        V pt=arch+side*s-Y*side.magnitude*Abs(s)*.416f;
                        BotanicalVertex(pt,(n+side.normalized*s*.422f).normalized,c,foliage,.5f+s*.5f,t+2);
                        if(j>0&&s>-1){
                            int m=start+3*j+s+1;
                            Joint(m-4,m-3,m,m-1);
                        }
                    }
                }
            }
            static void Hydrangea(V p,float r){
                int flowers=Pick(0x819bfd,0xc3abff,0x648dec,0x8793fa,0xe298c4,0xbcd8fa);
                Leaves(p+Y*(r*.7f),r,0x40652e,bush,26);
                for(int j=0;j<31;j++){
                    var u=Polar(j*2.4f);
                    V a=p+u*R(.02f,.72f)*r+Y*R(.18f,1.1f)*r;
                    V tip=a+(u*R(.25f,.68f)+Y*R(-.194f,.21f))*r;
                    V centre=(a+tip)*.5f+Y*(.072f*r),v=V.Cross(u,Y)*r*R(.118f,.19f);
                    int c=Tone(0x46742e,R(.71f,1.28f));
                    Lamina(a,tip,v,centre,c);
                }
                for(int j=0;j<10;j++){
                    float t=j*2.4f;
                    V a=p+r*(Polar(t)*(.21f+.069f*j)+Y*R(.83f,1.327f));
                    float size=R(.165f,.283f)*r;
                    V fork=p*.39f+a*.61f-Y*.066f;
                    Tube(p,fork,.009f,0x425927,foliage,5,.006f);
                    Tube(fork,a,.007f,0x739444,foliage,5,.004f);
                    for(int s=-1;s<=1;s+=2){
                        V dir=(Polar(t+s*.87f)+Y*.37f)*r*.384f;
                        Lamina(fork,fork+dir,V.Cross(Y,dir)*.378f,fork+dir*.55f+Y*.067f,0x528338);
                    }
                    for(int k=0;k<41;k++){
                        float b=k*2.39996f,h=k*.031f-.26f;
                        V n=Y*h+Polar(b)*Sqrt(1-h*h);
                        V m=a+n*size*R(.887f,1.062f);
                        V r1=V.Cross(n,Z).normalized*size*R(.295f,.407f),r2=V.Cross(r1,n);
                        int c=Tone(flowers,R(.886f,1.13f)*(.786f+h*.265f));
                        int start=pts.Count;
                        BotanicalVertex(m,n,c,blossom,.5f,.5f);
                        float theta=b*.71f+size*21;
                        for(int l=0;l<4;l++){
                            float angle=l*PI*.5f+.25f*PI;
                            V d=r1*Cos(theta+angle)+r2*Sin(theta+angle);
                            V up=(n-d.normalized*.25f).normalized;
                            BotanicalVertex(m+d*1.414f+n*size*(.076f+.061f*Sin(b+angle)),up,c,blossom,
                                Cos(angle)>0?1:0,Sin(angle)>0?1:0);
                            Tri(start,start+l+1,start+(l+1)%4+1);
                        }
                    }
                }
            }
            static void Acer(V p,int side,float size,bool copper){
                int col=copper?0xb2451e:Pick(0x7d9d2e,0x96b937,0x699538);
                V q=p+Y*size*.411f-X*side*.24f;
                Tube(p-Y*.28f,q,.183f,0x4a3929,sugi,10,.113f);
                for(int j=0;j<8;j++){
                    V d=Polar(j*2.4f);
                    V a=q+d*size*.191f+Y*size*R(.112f,.284f);
                    Tube(q,a,.086f,0x493528,sugi,7,.041f);
                    for(int k=-1;k<=1;k++){
                        V b=a+(d*.18f+V.Cross(d,Y)*k*.162f+Y*R(.02f,.301f))*size;
                        Tube(a,b,.043f,0x58422c,sugi,6,.013f);
                        int c=copper&&j%3==1?0xda7022:col;
                        Leaves(b,size*R(.179f,.285f),Tone(c,R(.783f,1.18f)),maple,16);
                    }
                }
            }
            static void Gardens(){
                Begin("Sunshower - maple courtyard");
                Acer(Ground(-3.9f,2.59f),-1,5.913f,false);
                Acer(Ground(3.85f,8.44f),1,5.63f,true);
                Acer(Ground(4.31f,-2.16f),1,5.77f,false);
                Acer(Ground(-5.56f,12.55f),-1,5.469f,false);
                Acer(Ground(4.74f,20.16f),1,6.89f,false);
                Acer(Ground(-4.86f,26.45f),-1,5.75f,true);
                Acer(Ground(4.01f,30.88f),1,5.15f,false);
                Acer(Ground(-4.93f,-10.13f),-1,5.1f,true);
                Acer(Ground(-5.6f,46.61f),-1,5.68f,false);
                Close();
                for(int side=-1;side<=1;side+=2){
                    Begin("Sunshower - ajisai "+side);
                    foreach(float z in side>0?new[]{-5f,.67f,1.47f,6.63f,7.48f,10.4f,19.4f,22.1f,28f,37f,47.96f}:new[]{-3.83f,.39f,1.25f,2.42f,4.15f,8.99f,12.89f,17.21f,19.13f,27.67f,34.8f,47.94f})
                        Hydrangea(Ground(side*R(2.99f,3.31f),z,.02f),R(.51f,.811f));
                    Close();
                    Begin("Sunshower - maidenhair "+side);
                    for(int j=0;j<227;j++){
                        float z=R(-13.43f,51.9f);
                        if(side>0&&z>1.69f&&z<6.09f)continue;
                        V a=Ground(side*R(2.78f,3.85f),z);
                        float sz=R(.22f,.664f);
                        if(j%3==0)Leaves(a+Y*.32f,sz,Pick(0x719623,0x466c31,0x538b38),bush,12);
                        for(int k=0;k<8;k++){
                            V d=Polar(k*2.4f);
                            Spray(a,(d*R(.39f,.92f)+Y*R(.3f,1.24f))*sz,V.Cross(Y,d)*sz*.218f,Tone(0x7eac39,R(.7f,1.282f)),fern,sz*.068f);
                        }
                    }
                    for(int j=0;j<940;j++){
                        V p=Ground(side*R(2.352f,2.94f),R(-13,52),.012f);
                        for(int k=0;k<6;k++){
                            V d=Polar(k*2.399f),h=V.Cross(d,Y)*.012f;
                            Face(p-h,p+h,p+d*R(.019f,.104f)+Y*R(.033f,.223f),Tone(0x729631,R(.74f,1.23f)),foliage);
                        }
                    }
                    for(int j=0;j<402;j++){
                        V p=Ground(side*R(.29f,2.94f),R(-13,52),.019f);
                        V d=Polar(j*2.399f)*R(.032f,.081f);d.y=-d.z*.072f;
                        V w=V.Cross(Y,d)*.52f;w.y=-w.z*.072f;
                        FallenLeaf(p,d,w,Pick(0x9b892b,0x705e24,0xb45419,0x7e923e),j);
                    }
                    Close();
                }
            }
            static void Cedar(V p,float height,float radius,bool near){
                Mass(group.TransformPoint(p+Y*height*.4f),X*radius,Y*height*.4f,Z*radius,sugi);
                int bark=Tone(0x56402f,R(.74f,1.15f));
                V lean=Polar(R(0,tau))*R(.16f,1.17f);
                V Trunk(float t)=>p+Y*(height*t)+lean*t;
                float Width(float t)=>radius*Pow(Max(.025f,1-t),.65f);
                int sections=near?18:7;
                Tube(p-Y*.45f,Trunk(.07f),radius*1.51f,bark,sugi,sections,Width(.07f));
                Tube(Trunk(.07f),Trunk(.52f),Width(.07f),bark,sugi,sections,Width(.52f));
                Tube(Trunk(.52f),Trunk(.978f),Width(.52f),bark,sugi,sections,.06f);
                if(near){
                    for(int i=0;i<11;i++){
                        V d=Polar(i*.5712f);
                        V root=p+d*radius*R(1.6f,2.44f)-Y*.13f;
                        Tube(root,p+d*radius*.72f+Y*R(.61f,2.77f),radius*.38f,Tone(bark,1.15f),sugi,6,radius*.176f);
                        Tube(root,root+d*radius*.93f-Y*.17f,radius*.294f,0x718037,moss,6,.054f);
                    }
                    for(int j=0;j<17;j++){
                        float t=R(.13f,.47f);
                        V v=Polar(j*2.4f)*Width(t);
                        V tip=Trunk(t)+v*R(1.4f,3.31f)+Y*R(-.239f,.49f);
                        V mid=V.Lerp(Trunk(t),tip,.677f)-Y*.085f;
                        Tube(Trunk(t),mid,radius*.142f,bark,sugi,7,.043f);
                        Tube(mid,tip,.043f,bark,sugi,6,.013f);
                        if(j%3!=0){
                            V d=V.Cross(Y,v).normalized;
                            Tube(mid,tip+Y*.19f+d*.28f,.023f,bark,sugi,5,.006f);
                            Spray(mid,tip-mid-Y*.196f+d*.12f,d*.314f,0x537736,cedar,.168f);
                            Spray(mid,tip-mid+Y*.186f+d*.41f,d*.22f,0x56703c,cedar,.217f);
                        }
                    }
                }
                float phase=R(0,tau);
                int boughs=near?39:19;
                for(int i=0;i<boughs;i++){
                    float f=(i+R(0,.69f))/boughs,t=Lerp(near?.37f:.41f,1,f);
                    V a=Trunk(t),d=Polar(i*2.39996f+phase),side=V.Cross(Y,d);
                    float length=Min(3.85f,height*.166f)*R(.57f,1.18f)*Pow(1-f,.574f)+.3f;
                    V v=(d+Y*(-.44f+f*.75f))*length;
                    int c=Tone(Pick(0x305833,0x335f38,0x4b6c2b,0x3c682c),R(.62f,1.17f));
                    if(near)Tube(a,a+v*.9f,.066f,bark,sugi,5,.01f);
                    for(int k=near?-2:-1;k<=(near?2:1);k++){
                        V baseP=a+v*(Abs(k)*.19f);
                        V m=(v+side*(length*.36f*k))*(1-.156f*Abs(k));
                        Spray(baseP,m-Y*R(.17f,.69f),side*length*.43f,c,cedar,R(-.41f,.41f)*length);
                        if(near&&k==0){
                            Spray(baseP,m+Y*.28f,(side*.166f+Y*.47f)*length,Tone(c,1.202f),cedar);
                            if(t<.443f&&Abs((baseP+m).x)<5)drops.Add(baseP+m);
                        }
                    }
                }
            }
            static void OldGrowth(){
                for(int s=-1;s<=1;s+=2){
                    Begin("Sunshower - great cryptomeria "+s);
                    foreach(float z in s<0?new[]{-11.91f,-1.44f,15.83f,28.39f,37.39f,40.14f,44.96f,49.73f,53.21f}:
                                             new[]{-12.1f,-3.72f,9.13f,19.7f,29.44f,36.97f,39.25f,44.11f,48.76f,53.35f}){
                        bool grove=z>35;
                        float x=grove?R(3.93f,5.53f):R(4.44f,5.78f);
                        Cedar(Ground(x*s,z),R(20.5f,34),grove?R(.56f,.96f):R(.44f,.62f),true);
                    }
                    for(int j=0;j<42;j++){
                        V p=Ground(s*R(3.3f,9.8f),R(36.4f,53.1f));
                        Leaves(p+Y*.71f,R(.61f,1.94f),Pick(0x789a32,0x428339,0x567326),bush,16);
                    }
                    Close();
                    Begin("Sunshower - underwood "+s);
                    for(int i=0;i<138;i++){
                        float z=R(-26,62),x=s*R(z>37?6:10.6f,39);
                        float y=G(z)+Abs(x)*.213f-.92f;
                        if(z>50)y-=(z-50)*.593f;
                        Cedar(At(x,y-.43f,z),R(16,37),R(.35f,.82f),false);
                        Leaves(At(x,y+.24f,z),R(1,3),0x437232,bush,6);
                    }
                    for(int i=0;i<20;i++)Cedar(Ground(s*R(2.3f,28),R(-39,-21)),R(21,44),R(.42f,.944f),false);
                    for(int j=-39;j<62;j+=2){
                        V P(float x,float z)=>Ground(s*x,z,Max(0,x-8)*.25f-.41f-Max(0,z-51.9f)*.695f);
                        Quad(P(3,j),P(3,j+2),P(42,j+2),P(42,j),0x415e25,turf,Y);
                    }
                    Close();
                }
                Begin("Sunshower - uphill");
                Gully(0,-23,.061f,63,.52f,14,0x4b692d,turf);
                for(int i=-12;i<=12;i++)if(Abs(i)>1)Block(At(i*1.5f,1,-14.81f),1.486f,2.47f,1.25f,ash,rock);
                Close();
            }
        }
    }
}
