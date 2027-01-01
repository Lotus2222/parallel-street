using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        // A village between two shrines. Heights along the public path remain
        // on the common 7.2% grade, including the three iron utility covers.
        public static partial class Sunshower {
            const int rock=500, timber=501, kawara=502, sugi=503, plasterWall=504, turf=505,
                      cedar=506, maple=507, fern=508, bush=509, foliage=510, blossom=511,
                      lamp=512, red=513, bronze=514, straw=515, silk=516, slabs=517,
                      brook=518, ridge=519, paddy=520, moss=521, litter=522, joint=523, shoji=16;
            public static bool SoftPlant(int code)=>code>=cedar&&code<=blossom;
            static readonly V Y=V.up,X=V.right,Z=V.forward,D=new V(0,-.072f,1);
            const int kiri=0x513020, dark=0x311f19, ash=0x797e70, ink=0x273232, vermilion=0xdb3915;
            static readonly List<V> drops=new List<V>();
            static readonly List<V> streams=new List<V>();
            static V Ground(float x,float z,float lift=0)=>new V(x,G(z)+lift,z);
            const int crest=524, curtain=525, keyaki=526, bambooCane=527, porcelain=528, granite=529, chime=530, foxCloth=531;
            static void Block(V p,float w,float h,float d,int col,int k=timber){
                float edge=Min(w,Min(h,d));
                if(edge>.064f&&k!=shoji)RoundBox(p,X*(w*.5f),Y*(h*.5f),Z*(d*.5f),Min(.016f,edge*.122f),col,k);
                else B(p.x,p.y,p.z,w,h,d,col,k);
            }
            static void Gully(float x,float z,float y,float w,float h,float len,int c,int kind){
                Box(Ground(x,z,y),X*(.5f*w),Y*(.5f*h),D*(.5f*len),c,kind);
            }
            static void Close(int layer=0,bool shadow=true){
                group.gameObject.layer=layer;
                Finish(shadow);
            }
            public static void Build(GameObject root){
                var original=mat;
                drops.Clear();streams.Clear();
                mat=Surface("Sunshower");
                try{
                    Path();
                    StartKerbs();
                    // The entry bay is one metre uphill from the green bicycle.
                    House(1,3.36f,4.36f,9.2f,1,true);
                    House(-1,6.8f,5.86f,8.35f,2);
                    House(-1,-6.6f,6.26f,8.82f,1);
                    House(1,-8.6f,5.51f,7.5f,2);
                    House(1,14.1f,5.91f,7.6f,2);
                    House(-1,21.4f,5.24f,8.6f,1);
                    House(1,24.7f,5.53f,7.51f,1);
                    House(-1,32.1f,6.54f,7.08f,1);
                    Fences();
                    Sacred();
                    Gardens();
                    EndKerbs();
                    OldGrowth();
                    Valley();
                    Shower();
                }finally{mat=original;drops.Clear();streams.Clear();}
            }
            static void Path(){
                Begin("Sunshower - paving and millrace");
                Gully(0,19,-.134f,4.04f,.23f,68,0x43412e,joint);
                for(int side=-1;side<=1;side+=2){
                    Gully(side*2.175f,19,-.14f,.37f,.08f,68,0x344033,rock);
                    Gully(side*2.175f,19,-.064f,.37f,.031f,68,0x33665b,brook);
                    Gully(side*2.847f,19,-.114f,1.05f,.19f,68,0x6c735b,rock);
                    Gully(side*6.9f,19,-.4f,7.2f,.65f,68,0x475c23,turf);
                    for(float z=-15;z<52;z+=.65f){
                        Coping(side*1.947f,z,.001f,.13f,.064f,Tone(0x85887b,R(.72f,1.06f)));
                        Coping(side*2.405f,z,-.012f,.15f,.067f,Tone(ash,R(.7f,1)));
                        Gully(side*2.885f,z,-.03f,.8f,.063f,.64f,Tone(ash,R(.72f,1.03f)),rock);
                        for(int j=0;j<6;j++){
                            float zz=z+R(-.31f,.31f);
                            V p=Ground(side*R(2.03f,2.32f),zz,R(-.13f,-.075f));
                            Tube(p,p+Y*R(.02f,.06f),R(.024f,.079f),Pick(0x4f6553,0x6e755e,0x414840),rock,5,.018f,true);
                        }
                    }
                    foreach(float z in side>0?new[]{-8f,3.85f,14.1f,24.7f,33.4f}:new[]{-6.6f,6.8f,21.4f,32.1f}){
                        for(int i=-1;i<=1;i++)Gully(side*2.18f,z+i*.475f,.018f,.69f,.065f,.46f,0x96947e,rock);
                    }
                }
                Flagstones();
                foreach(var lid in new[]{new V(-.63f,.326f,5),new V(.76f,.28f,19),new V(-.4f,.336f,39)}){
                    V p=Ground(lid.x,lid.z,.025f),N=new V(0,1,.072f).normalized;
                    Tube(p-N*.03f,p,lid.y,0x343d38,bronze,36,-1,true);
                    for(int j=1;j<=5;j++)Loop(p+N*.002f,X*(lid.y*.182f*j),D*(lid.y*.182f*j),.0065f,0x63594a,32);
                    for(int j=0;j<16;j++)Tube(p+(X*Cos(j*.393f)+D*Sin(j*.393f))*.055f,p+(X*Cos(j*.393f)+D*Sin(j*.393f))*(lid.y*.9f),.0053f,0x57584b,bronze,4);
                }
                Close(28);
            }
            static float Lift(float t)=>Pow(Abs(t),5)*.17f;
            // Ridged ceramic tiles follow the curved eaves and the slightly concave roof slope.
            static void Roof(V p,float w,float d,float rise,float scale,bool detail=true,int tileCol=0x384449){
                int n=detail?CeilToInt(w*2/(.215f*scale)):10;
                V S(float u,float t,int side)=>p+new V(w*u,Lift(u)*scale+rise*(t*.68f+.32f*t*t),side*d*(1-t));
                for(int side=-1;side<=1;side+=2){
                    for(int i=0;i<n;i++){
                        float u=i*2f/n-1,v=(i+1)*2f/n-1;
                        V a=S(u,0,side),b=S(v,0,side);
                        int c=Tone(tileCol,R(.85f,1.1f));
                        for(int j=0;j<3;j++){
                            float t=j/3f,t1=(j+1)/3f;
                            V l=S(u,t,side),r=S(v,t,side),h=S(u,t1,side),g=S(v,t1,side);
                            Quad(l,r,g,h,c,kawara,new V(0,d,side*rise*(.68f+.64f*t)).normalized);
                            if(detail)Tube(l+Y*.011f,h+Y*.011f,.046f*scale,Tone(c,1.23f),kawara,6);
                        }
                        if(detail){
                            Tube(a+Y*.012f,a+Y*.012f+Z*(side*.067f*scale),.069f*scale,c,kawara,10,-1,true);
                            Tube(a+Y*.012f+Z*(side*.066f*scale),a+Y*.012f+Z*(side*.074f*scale),.046f*scale,Tone(c,1.55f),kawara,9,-1,true);
                            if(side==1){
                                for(int t=0;t<3;t++)streams.Add(group.TransformPoint(V.Lerp(a,b,(t+.16f)/3f)-Y*.05f+Z*.082f));
                            }
                            Edge(a-Y*.14f-Z*(side*.13f),S(u,1,side)-Y*.17f,.081f*scale,0x604031,timber);
                        }
                        Edge(a-Y*.078f*scale,b-Y*.078f*scale,.18f*scale,dark,timber);
                        if(i%3==0&&detail)Edge(a-Y*.193f*scale-Z*(side*.01f),a-Y*.193f*scale-Z*(side*Min(1.8f,d)),.11f*scale,kiri,timber);
                    }
                    foreach(int i in new[]{-1,1}){
                        var e=S(i,0,side);var tip=S(i,1,side);
                        Edge(e-Y*.077f,tip-Y*.077f,.198f*scale,kiri,timber);
                        Edge(e,tip,.099f*scale,tileCol,kawara);
                    }
                }
                V top=p+Y*(rise+.11f*scale);
                Block(top,w*2+.21f*scale,.26f*scale,.34f*scale,tileCol,kawara);
                Tube(top-X*(w+.16f*scale)+Y*.15f*scale,top+X*(w+.16f*scale)+Y*.15f*scale,.116f*scale,ink,kawara,12,-1,true);
                for(int s=-1;s<=1;s+=2){
                    V fin=top+X*s*(w+.1f*scale);
                    Block(fin+Y*.13f*scale,.143f*scale,.521f*scale,.39f*scale,ink,kawara);
                    Tube(fin+Y*.36f*scale,fin+Y*.51f*scale,.196f*scale,ink,kawara,8,.08f*scale,true);
                }
            }
            static void House(int side,float z,float face,float width,int floors,bool home=false){
                Lot("Sunshower - "+(home?"Fourteen":(side<0?"west ":"east ")+z.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)),side,z,face);
                float top=floors==2?5.61f:3.25f;
                Mass(group.TransformPoint(new V(0,top*.5f,-3)),X*(width*.5f),Y*(top*.5f),Z*3,timber);
                Mass(group.TransformPoint(new V(0,top,-3)),X*(width*.5f+.4f),Y*.14f,Z*4.21f,kawara);
                int wood=Pick(0x593626,0x663b28,0x50312a,0x4a3026);
                B(0,.03f,-2.96f,width+.24f,.92f,6.32f,0x71796d,rock);
                B(0,top*.5f,-3,width,top,6,wood,timber);
                B(0,.375f,.371f,width+.08f,.196f,.93f,dark,timber);
                for(float x=-width/2;x<width/2;x+=.164f)B(x,.486f,.42f,.157f,.055f,.96f,Tone(wood,R(.93f,1.32f)),timber);
                for(int j=0;j<3;j++)Block(At(0,.109f+j*.146f,1.464f-j*.29f),2.17f-.18f*j,.17f,.43f,ash,rock);
                int bays=5;
                float bw=width/bays;
                for(int fl=0;fl<floors;fl++){
                    float y=.59f+fl*2.59f;
                    B(0,y+2.25f,.024f,width,.47f,.055f,0xccb994,plasterWall);
                    B(0,y+2.02f,.074f,width,.165f,.175f,dark,timber);
                    for(int j=-2;j<=2;j++){
                        bool door=j==0&&fl==0;
                        float x=j*bw,sy=y+(door?-.065f:.42f),h=door?2.05f:1.53f;
                        bool blind=Abs(j)==2&&(fl!=0||!home||j>0);
                        V p=At(x,sy+h*.5f,.084f);
                        Block(p,bw-.117f,h,.047f,blind?wood:Pick(0xeab975,0xe5d7ad,0xf6ce87,0xffda93),blind?timber:shoji);
                        Block(p-Y*(h*.5f),bw,.086f,.216f,dark);
                        Block(p+Y*(h*.5f),bw,.088f,.18f,dark);
                        int count=door?16:blind?13:7;
                        for(int k=0;k<count;k++)
                            Block(p+X*((k+.5f)/count-.5f)*(bw-.1f)+Z*.074f,door?.045f:.031f,h,.045f,blind?Tone(wood,.74f):dark);
                        for(int k=1;k<=(door?2:4);k++)Block(p+Y*((k/(door?3f:5f)-.5f)*h)+Z*.056f,bw,door?.056f:.032f,.035f,kiri);
                        if(door){
                            Block(p+Z*.107f,.09f,h,.059f,dark);
                            DoorPulls(p,bw,h);
                        }
                        if(fl>0)for(int k=0;k<10;k++)B(x-bw*.46f+k*bw*.1f,y+.44f,.46f,.041f,.81f,.055f,dark,timber);
                    }
                    if(fl>0){
                        B(0,y+.83f,.46f,width,.1f,.106f,wood,timber);
                        B(0,y+.038f,.317f,width,.11f,.65f,wood,timber);
                    }
                }
                for(int i=0;i<=5;i++){
                    float x=(i-2.5f)*bw;
                    B(x,top*.5f,.133f,.162f,top+.22f,.24f,dark,timber);
                    Block(At(x,.45f,.79f),.2f,.89f,.21f,ash,rock);
                    Block(At(x,1.82f,.79f),.153f,2.3f,.15f,wood,timber);
                    Block(At(x,.91f,.79f),.18f,.085f,.18f,0x2a302b,bronze);
                    Block(At(x,2.681f,.79f),.28f,.105f,.329f,0x6f4526);
                    Block(At(x,2.756f,.79f),.419f,.102f,.377f,dark);
                    Edge(At(x,2.31f,.79f),At(x,2.71f,1.31f),.107f,wood,timber);
                }
                for(int s=-1;s<=1;s+=2){
                    // Exposed gables and the shadowed sides of the house.
                    float u=s*(width*.5f+.025f);
                    Face(At(u,top,-6),At(u,top,0),At(u,top+1.87f,-3),0xe1cda4,plasterWall);
                    B(u,top,-3,.18f,.19f,6.29f,dark,timber);
                    for(int j=-4;j<=4;j++){
                        float h=1.84f-Abs(j)*.36f;
                        B(u,top+h*.5f,-3+j*.6f,.123f,h,.103f,kiri,timber);
                    }
                    for(int j=0;j<=30;j++)B(u,top*.5f,-.194f*j,.07f,top,.174f,Tone(wood,R(.73f,1)),timber);
                }
                Roof(At(0,top+.07f,-3),width*.5f+.56f,4.25f,2.01f,1);
                if(floors>1)Roof(At(0,2.892f,.15f),width*.5f+.22f,1.37f,.483f,.84f);
                B(0,2.782f,1.02f,width+.38f,.121f,.205f,wood,timber);
                if(home){
                    Plaque(At(-1.203f,1.956f,.94f));
                    Noren();
                    Bell(At(1.68f,2.74f,1.27f));
                }
                if(home||side<0)PaperLantern(At(1.09f,2.77f,1.18f));
                if(z>20)Bell(At(-.88f,2.73f,1.14f));
                if(home||side<0)RainChain(At(home?-2.41f:2.142f,floors>1?2.83f:3.233f,floors>1?1.54f:1.297f));
                Close();
            }
            static void Bell(V p){
                Tube(p,p-Y*.177f,.006f,dark,straw,5);
                Tube(p-Y*.166f,p-Y*.311f,.036f,0x648778,bronze,12,.092f,true);
                Loop(p-Y*.311f,X*.094f,Z*.094f,.009f,0x978751);
                Tube(p-Y*.3f,p-Y*.49f,.0038f,dark,straw,5);
                Tube(p-Y*.231f,p-Y*.247f,.067f,0xb7924c,bronze,16,.072f);
                for(int j=0;j<9;j++){
                    V A(float t,float u)=>p-Y*(.48f+.27f*t)+X*(.027f*t+u)+Z*(t*.052f);
                    float s=j/9f,t=(j+1)/9f;
                    Quad(A(s,-.041f),A(s,.041f),A(t,.041f),A(t,-.041f),j==1||j==7?0x336480:0xe0e7cb,chime);
                    for(int k=0;k<4;k++)ids[ids.Count-4+k]=new Vector2(chime,k<2?s:t);
                }
            }
            static void PaperLantern(V p){
                Tube(p,p-Y*.34f,.008f,dark,straw,5);
                p-=Y*.472f;
                for(int j=-5;j<5;j++){
                    float radius(int i)=>.182f*Pow(1.14f-Pow(i*.193f,2),.326f);
                    Tube(p+Y*(j*.055f),p+Y*((j+1)*.055f),radius(j),0xffa349,lamp,32,radius(j+1));
                }
                foreach(int s in new[]{-1,1}){
                    Tube(p+Y*(s*.27f),p+Y*(s*.327f),.122f,ink,timber,24,-1,true);
                    Tube(p+Y*(s*.278f),p+Y*(s*.292f),.126f,0xae341a,red,24,-1,true);
                    Tube(p+Y*(s*.31f),p+Y*(s*.315f),.125f,0xbe8d45,crest,24);
                }
                for(int j=0;j<6;j++){
                    V d=Polar(j*PI/3);
                    V EdgePt(float u)=>p+Y*u*.27f+d*(.183f*Pow(1.14f-u*u*.932f,.326f));
                    for(int i=-5;i<5;i++)Tube(EdgePt(i*.2f),EdgePt((i+1)*.2f),.0029f,0x994820,straw,4);
                }
                Tassel(p-Y*.319f,.164f);
            }
        }
    }
}
