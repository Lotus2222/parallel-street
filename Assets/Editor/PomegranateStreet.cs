using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Nar {
            const int tuff=900,rock=901,slate=902,paving=903,wood=904,clay=905,rind=906,bronze=907,seed=908,night=909,
                leaf=910,wick=911,yarn=913,silk=914,cliff=915,range=916,hills=917,apse=918,carved=919,
                carpet=920,linen=923,shingle=924,bark=925,glass=16;
            const int ivory=0xe0c8a4,ash=0x887267,cream=0xf3dfb9,black=0x21191b,iron=0x3c2c29,oak=0x59362b,
                blood=0xa10e21,ruby=0xc21826,umber=0x714537,tile=0x583932,gilt=0xd8a057,plum=0x57151c;
            static readonly V X=V.right,Y=V.up,Z=V.forward,D=new V(0,-.072f,1),N=new V(0,1,.072f).normalized;
            public static bool Soft(int k)=>k>=leaf&&k<=silk;
            static V P(float x,float z,float y=0)=>new V(x,G(z)+y,z);
            static void Stone(V p,float w,float h,float d,int c,int k=tuff,float bevel=.015f){
                if(bevel>0)RoundBox(p,X*(w*.5f),Y*(h*.5f),Z*(d*.5f),Min(bevel,Min(w,Min(h,d))*.3f),c,k);
                else PlainBox(p,X*(w*.5f),Y*(h*.5f),Z*(d*.5f),c,k);
            }
            static void UV(V p,V n,int c,int k,float u,float v){
                Pt(p,n,c,k,v);ids[ids.Count-1]=new Vector2(k+.25f*u,v);
            }
            static void Card(V p,V a,V b,int c,int k){
                int i=pts.Count;V n=V.Cross(a,b).normalized;
                UV(p-a-b,n,c,k,0,0);UV(p+a-b,n,c,k,1,0);UV(p+a+b,n,c,k,1,1);UV(p-a+b,n,c,k,0,1);
                Joint(i,i+1,i+2,i+3);
            }
            public static void Build(){
                var save=mat;mat=Surface("Pomegranate");
                try{
                    Random.InitState(1969);
                    Stones();
                    StartKerbs();
                    Home(1,3.75f,4.62f,9.62f,6.37f,0);
                    Vespers();
                    Home(-1,-7.76f,4.93f,10.32f,5.12f,2);
                    Home(1,-8.24f,5.11f,11.14f,8.34f,3);
                    Home(-1,13.67f,5.37f,9.3f,5.91f,4);
                    Home(1,13.39f,4.91f,8.36f,7.32f,5);
                    Home(-1,23.93f,5.32f,9.65f,6.3f,6);
                    Home(1,33.41f,5.61f,9.48f,5.73f,7);
                    Home(-1,34.08f,4.84f,8.35f,7.8f,8);
                    Home(-1,44.07f,6.55f,8.35f,5.72f,9);
                    Thresholds();
                    Vines();
                    Scriptorium();
                    Overlook();
                    Garden();
                    EndKerbs();
                    Highlands();
                }finally{mat=save;}
            }
            // Build courses on the original grade. Each block has clipped corners,
            // an uneven chamfer and a slightly tilted top, including the gutter stones.
            static void Flag(V p,float w,float d,int col){
                float cut=R(.035f,.126f),a=w*.5f,b=d*.5f;
                float tx=R(-.009f,.009f),tz=R(-.012f,.012f);
                V Corner(float x,float z)=>p+X*x+D*z+Y*(tx*x+tz*z+R(-.003f,.003f));
                V[] ring={Corner(-a+cut,-b),Corner(a-R(.018f,.13f),-b),Corner(a,-b+cut),Corner(a,b-R(.028f,.117f)),
                          Corner(a-R(.04f,.14f),b),Corner(-a+cut,b),Corner(-a,b-R(.026f,.117f)),Corner(-a,-b+R(.025f,.08f))};
                int l=pts.Count;
                foreach(V u in ring){
                    Pt(V.Lerp(u,p,.041f),N,col,paving);
                    Pt(u-Y*.018f,N,Tone(col,.79f),paving);
                    Pt(u-Y*.073f,N,Tone(col,.37f),paving);
                }
                for(int i=0;i<8;i++){
                    int u=l+i*3,v=l+(i+1)%8*3;
                    if(i>0&&i<7)Tri(l,v,u);
                    Joint(u,v,v+1,u+1);Joint(u+1,v+1,v+2,u+2);
                }
            }
            static void Stones(){
                Begin("Nar - basalt and travertine");
                PlainBox(P(0,18,-.156f),X*10.5f,Y*.101f,D*34.8f,0x594234,rock);
                for(float z=-16;z<52.25f;){
                    float d=R(.341f,.737f);
                    for(float x=-3.036f;x<3.02f;){
                        float w=R(.44f,1.163f);
                        if(x+w>2.67f)w=3.036f-x;
                        Flag(P(x+.5f*w,z+d*.5f,R(-.009f,.005f)),w-.008f,d-.009f,Tone(Pick(0xb69c85,0xa98772,0xd4b896,0x90776b,0xc6ac95,0xc2a789),R(.88f,1.06f)));
                        x+=w;
                    }
                    z+=d;
                }
                for(int s=-1;s<=1;s+=2){
                    for(float z=-16;z<52;z+=.64f){
                        Flag(P(s*3.22f,z,.034f),.33f,.632f,0x806651);
                        PlainBox(P(s*5.84f,z,-.068f),X*2.462f,Y*.072f,D*.319f,Tone(0x997b62,R(.84f,1.1f)),rock);
                        if(z>38||R()<.13f)for(int j=0;j<8;j++){
                            V p=P(s*R(2.29f,3.03f),z+R(0,.56f),.013f);
                            V u=Polar(R(0,6.28f))*R(.018f,.044f),v=V.Cross(N,u)*.49f;
                            Face(p-u,p+v,p+u,Pick(0xaa3022,0x95361c,0x573326,0x99662a),rind);
                        }
                    }
                }
                foreach(V lid in new[]{new V(-.63f,.32f,5),new V(.76f,.279f,19),new V(-.4f,.314f,39)}){
                    V p=P(lid.x,lid.z,.024f);
                    Tube(p-N*.082f,p,lid.y,0x4b3330,bronze,40,-1,true);
                    for(int m=1;m<=3;m++)Loop(p+N*.003f,X*(m*.3f*lid.y),D*(m*.3f*lid.y),.006f,0x9b7251,32);
                    for(int m=0;m<12;m++){
                        V v=(X*Cos(PI*m/6)+D*Sin(PI*m/6))*lid.y;
                        Tube(p+v*.34f,p+v*.85f,.008f,0x936341,bronze,5);
                    }
                }
                Finish();
            }
            static void Home(int side,float z,float x,float w,float h,int id){
                Lot("Nar house "+id,side,z,x);
                int stone=Pick(0xb9957b,0xdac0a2,0xdac3a5,0xc39577,0xb8886e);
                if(id==0||id==1)stone=id==0?0xeed3af:0xcead8d;
                Stone(new V(0,h*.5f-.41f,-3.43f),w,h+.82f,6.86f,stone,tuff,0);
                for(int i=0;i<3;i++)Stone(new V(0,h-.38f+.21f*i,-3.4f),w+.11f+i*.143f,.202f,7+i*.185f,i==0?ash:stone,tuff,.022f);
                Stone(new V(0,h+.19f,-3.4f),w+.65f,.158f,7.58f,iron,wood);
                if(id%3!=1){
                    Gable(new V(0,h+.26f,-3.4f),X*(w*.5f+.362f),Z*3.79f,1.45f,id==0?tile:0x453836);
                }else{
                    for(int j=-5;j<=5;j++)Stone(new V(j*w/11,h+.478f,.22f),w/11-.008f,.47f,.36f,stone);
                    Stone(new V(-1.8f,h+.94f,-3.27f),1.08f,2.2f,.85f,stone);
                }
                for(int s=-1;s<=1;s+=2){
                    for(float y=-.24f;y<h-.55f;y+=.457f){
                        float width=R(.424f,.773f);
                        Stone(new V(s*(w*.5f-width*.5f+.061f),y,.044f),width,.447f,.278f,Tone(stone,R(.79f,1.12f)),rock,.022f);
                    }
                    Window(s*w*.321f,1.79f,1.04f,1.48f,id==0&&s<0?1:id);
                }
                float row=h>5.75f?4.37f:3.815f;
                if(id==9)row=4.03f;
                for(int i=-1;i<=1;i++)Window(w*.318f*i,row,1.02f,1.32f,id+1);
                Door(V.zero,id==0?1.11f:.92f,id==0?2.04f:1.84f,id);
                if(id==0){
                    Stone(new V(-1.887f,1.821f,.17f),.597f,.713f,.34f,ash);
                    V a=new V(-1.887f,1.821f,.363f);
                    Stone(a,.704f,.785f,.136f,0xcc9c71,carved,.039f);
                    Stone(a+.083f*Z,.549f,.614f,.053f,0x372526,wood);
                    Number14(a.x,a.y,.492f,.316f,cream,bronze);
                    for(int s=-1;s<=1;s+=2){
                        V u=a+Z*.116f;
                        Stone(u+X*s*.255f,.012f,.56f,.012f,0xc18b4e,bronze,0);
                        Stone(u+Y*s*.28f,.522f,.012f,.012f,0xc18b4e,bronze,0);
                        Rosette(u+Y*s*.232f,.034f,bronze,gilt,8);
                    }
                    foreach(int s in new[]{-1,1})foreach(int t in new[]{-1,1})
                        Tube(a+new V(.218f*s,.246f*t,.098f),a+new V(.218f*s,.246f*t,.132f),.022f,gilt,bronze,8,-1,true);
                    Table(new V(-2.084f,.171f,1.125f));
                }else{
                    for(int j=0;j<((id==4||id==7||id==2)?2:0);j++){
                        float u=(id%2==1?-1:1)*(1.77f+j*.58f);
                        Vessel(new V(u,-u*.072f*side,.83f+R(-.29f,.29f)),R(.39f,.95f),j);
                    }
                }
                if(id==7||id==2){
                    Balcony(w*.815f,3.32f);
                    Hanging(new V(id==7?-.44f:1.67f,4.235f,1.269f),X,1.37f,1.78f,id==7?0:2);
                }else if(id==6||id==9){
                    Hanging(new V(2.01f,h-.54f,.526f),X,1.521f,2.67f,id==6?3:1);
                }
                Finish();
            }
            static void Balcony(float width,float y){
                Stone(new V(0,y,.584f),width,.17f,1.19f,iron,wood);
                for(int i=-5;i<=5;i++){
                    float u=i*width*.098f;
                    Edge(new V(u,y-.82f,.02f),new V(u,y-.072f,1.057f),.142f,oak,wood);
                    Stone(new V(u,y+.46f,1.08f),.095f,.94f,.093f,iron,wood);
                    for(int j=1;j<=3&&i!=5;j++){
                        float t=u+width*.0245f*j;
                        Tube(new V(t,y+.13f,1.085f),new V(t,y+.87f,1.085f),.028f,oak,wood,8);
                        Tube(new V(t,y+.36f,1.085f),new V(t,y+.59f,1.085f),.069f,oak,wood,8,.036f);
                    }
                }
                Stone(new V(0,y+.908f,1.08f),width+.18f,.098f,.17f,oak,wood);
            }
            static void Gable(V p,V a,V b,float lift,int col){
                V peak=p+Y*lift;
                foreach(int s in new[]{-1,1}){
                    V v=b*s;
                    Face(p-a*s-v,p-a*s+v,peak-a*s,ivory,tuff);
                    Quad(p-a+v,p+a+v,peak+a,peak-a,col,shingle);
                    Edge(p-a+v,peak-a,.116f,iron,slate);
                    Edge(p+a+v,peak+a,.116f,iron,slate);
                }
                Tube(peak-a,peak+a,.126f,col,slate,10,-1,true);
            }
        }
    }
}
