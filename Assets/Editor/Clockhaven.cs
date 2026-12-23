using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void Clockhaven(Transform root)=>SteamTown.Build(root);

    static partial class SteamTown
    {
        const int stock=56,ashlar=57,cast=58,copper=59,brass=60,roof=61,wood=62,lit=63,bulb=64,water=65,town=66,works=67,silk=68;
        const int soot=0x2f3030, green=0x215650, gold=0xce8739,verdigris=0x46756c,red=0x994a30,
            old=0x964d29,stone=0xbba482,cream=0xe9cd96, coal=0x252429, slate=0x344250, glow=0xffc46d;
        static SteamTime drive;
        public static void Build(Transform root){
            Random.InitState(230741);
            drive=root.gameObject.AddComponent<SteamTime>();
            Folder("51   Trades and lodgings",root);
            BackLane();
            for(int s=-1;s<=1;s+=2){
                float[] sites=s<0?new[]{-15,-7.91f,-1.21f,8.92f,15.74f,21.88f,28.31f,34.09f,41.86f,47.13f,52.45f}
                    :new[]{-15,-8.03f,-1.21f,3.71f,9.66f,15.7f,20.81f,28.428f,34.91f,40.55f,46.34f,52.45f};
                for(int j=0;j<sites.Length-1;j++){
                    if(s<0&&j==2){Clockmaker();continue;}
                    if(s>0&&j==6){BoilerRoom();continue;}
                    House(s,j,sites[j],sites[j+1]);
                }
            }
            Folder("52   Heat main and lamps",root);
            HeatMain();
            LampPost(-2.34f,8.25f);LampPost(2.37f,15.61f);
            LampPost(-2.34f,25.48f);LampPost(2.37f,34.28f);LampPost(-2.34f,45.77f);
            Railing();
            Folder("53   Towing path and flywheel",root);
            Canal();
            Pump();
            Folder("54   Roofscape and dirigible",root);
            City();
            Zeppelin();
            Folder("55   Boiler exhaust",root);
            Steam();
            drive.SetTime(0);
        }
        static void Row(string name,int s,float z,float x){
            Begin("CH "+name,s*x,G(z),z,-s*90);
        }
        static void BackLane(){
            Begin("CH carriage yard",0,G(-14),-14);
            B(0,.86f,.156f,21,2.1f,.11f,old,stock);
            B(0,1.938f,.139f,21,.141f,.24f,stone,ashlar);
            B(0,3.915f,-4.762f,18,9.1f,6.77f,0xa4573b,stock);
            for(int i=-2;i<=2;i++){
                Sash(i*3.32f,4.26f,-1.36f,1.644f,2.026f,i==0||i==2,true);
                Sash(i*3.32f,7.26f,-1.36f,1.542f,1.63f,false,false);
            }
            B(0,8.557f,-4.65f,18.6f,.296f,7.29f,slate,roof);
            for(int s=-1;s<=1;s+=2){
                B(1.852f*s,1.69f,.023f,.552f,3.78f,1,red,stock);
                B(1.852f*s,3.63f,.062f,.691f,.194f,1.16f,stone,ashlar);
                Stack(4.821f*s,8.51f,-2.72f,3,1.185f);
            }
            for(int j=-9;j<=9;j++)B(j*.171f,1.429f,.23f,.162f,3.119f,.049f,0x4b3025,wood);
            B(0,2.962f,.184f,3.47f,.183f,.28f,coal,cast);
            for(int i=0;i<8;i++)B(0,1.18f+.209f*i,.267f,3.31f,.031f,.063f,soot,cast);
            Finish();
        }
        static void House(int s,int j,float a,float b){
            bool fourteen=s>0&&j==3;
            float z=(a+b)*.5f,w=b-a;
            int type=(j+(s==1?2:0))%4;
            int storeys=(j==1||j==5||j==8||s<0&&j==4)?3:2;
            float front=fourteen?3.39f:3.48f+type*.127f;
            Row("row "+s+" "+j,s,z,front);
            int paint=Pick(0xa05b3e,0x904c32,0x97462f,0x7e4a39,0xb47147,0x934836);
            int door=fourteen?green:Pick(0x2d5156,0x843834,0x365041,0x363e51);
            float dx=fourteen?-.336f:w*.249f*(type==0||type==1?1:-1);
            float wx=fourteen?1.723f:-dx*.852f;
            float sill=-dx*s*.072f+.338f;
            float top=sill+storeys*3.094f+.063f;
            B(0,(top-1)*.5f,-3.522f,w,top+1,7.044f,paint,stock);
            B(0,sill-.485f,-.065f,w-.018f,1.12f,.298f,0x63503e,ashlar);
            B(0,sill+.082f,.078f,w-.01f,.133f,.148f,stone,ashlar);
            for(int u=1;u<storeys;u++){
                float y=sill+3.094f*u;
                B(0,y+.068f,.043f,w,.171f,.164f,type==0?old:stone,ashlar);
                for(int k=-1;k<=1;k+=2){
                    float x=k*w*.236f;
                    bool light=R()<(u==1?.326f:.21f);
                    Sash(x,y+1.547f,0,type==2?1.423f:1.164f,1.845f,light,type==0&&u==1);
                    if(u==1&&(type==3||j==8))WindowBox(x,y+.556f,.256f);
                }
            }
            int pattern=fourteen?0:(j+(s==1?2:1))%3;
            if(pattern==2)door=s==1?0x663126:0x5b3e27;
            Door(dx,sill,door,fourteen,pattern);
            if((type==2||type==0)&&j!=0&&!fourteen){
                Sash(wx,sill+1.542f,0,1.762f,1.983f,j%3!=0,false);
                B(wx,sill+2.792f,.248f,2.412f,.15f,.73f,0x62503d,ashlar);
                for(int i=-1;i<=1;i+=2){
                    B(wx+.936f*i,sill+2.562f,.155f,.146f,.368f,.36f,stone,ashlar);
                    Edge(new V(wx+.936f*i,sill+2.348f,.186f),new V(wx+.936f*i,sill+2.704f,.538f),.113f,stone,ashlar);
                }
            }else Sash(wx,sill+1.481f,0,fourteen?1.491f:1.636f,1.741f,j%3!=0||fourteen,true);
            if(!fourteen&&type==1){
                B(dx,sill+3.145f,.218f,1.932f,.082f,.933f,green,cast);
                for(int i=-1;i<=1;i+=2){
                    Edge(new V(dx+i*.852f,sill+2.66f,.07f),new V(dx+i*.852f,sill+3.12f,.616f),.039f,soot,cast);
                    B(dx+i*.852f,sill+3.124f,.364f,.051f,.16f,.721f,old,cast);
                }
            }
            if(type==2||j==6)WindowBox(wx,sill+.587f,.29f);
            // Varied area rails protect the basement lights. Keep the bicycle clear.
            if(!fourteen){
                float y=-wx*s*.072f;
                B(wx,y+.197f,.125f,1.326f,.318f,.136f,0x1c2628);
                for(int n=-4;n<=4;n++)B(wx+n*.143f,y+.2f,.208f,.027f,.348f,.047f,soot,cast);
                if(j%3!=1)AreaRail(wx,y,front-2.866f,type);
                else Fern(new V(wx,y,.399f),.785f);
            }else{
                No14();
            }
            Gutter(-w/2+.193f,top,s);
            Roof(w,top,type,paint);
            Finish();
        }
        static void Roof(float w,float y,int type,int c){
            float rise=type==2?2.43f:1.849f;
            B(0,y,-.146f,w+.02f,.26f,.742f,stone,ashlar);
            B(0,y-.201f,.088f,w,.13f,.267f,c,stock);
            for(int i=0;i<10;i++)B(-w*.45f+i*w*.1f,y-.346f,.11f,.121f,.288f,.256f,Tone(stone,.82f),ashlar);
            float peak=y+rise;
            for(int s=-1;s<=1;s+=2){
                Box(new V(0,y+rise*.5f,-3.35f+s*1.879f),V.right*w*.504f,V.up*.084f,new V(0,-rise*.5f,s*1.88f),slate,roof);
                Face(new V(w*.5f*s,y,-7.13f),new V(w*.5f*s,y,.404f),new V(w*.5f*s,peak,-3.35f),c,stock);
            }
            Tube(new V(-w/2,y,.414f),new V(w/2,y,.414f),.084f,soot,cast);
            B(0,peak,-3.35f,w,.206f,.246f,soot,cast);
            Stack(-w*.354f,peak-.948f,-2.59f,2+type%2,R(1.84f,3.21f));
            if(type==1||type==3){
                B(.83f,y+.644f,-1.439f,1.692f,1.896f,2.18f,c,stock);
                B(.83f,y+1.62f,-1.465f,1.966f,.163f,2.52f,slate,roof);
                Sash(.83f,y+.916f,-.344f,.941f,.937f,type==1,false);
            }
        }
        static void Stack(float x,float y,float z,int count,float h){
            B(x,y+h*.5f,z,.44f*count,h,.745f,0x874130,stock);
            B(x,y+h,z,.44f*count+.174f,.27f,.908f,0x5f3929,stock);
            for(int j=0;j<count;j++){
                V p=new V(x+(j-(count-1)*.5f)*.44f,y+h,z);
                Tube(p,p+V.up*.826f,.152f,0x9d5738,wood,10,.124f,true);
                Tube(p+V.up*.745f,p+V.up*.887f,.164f,0x743d29,wood,10,-1,true);
            }
        }
        static void Gutter(float x,float y,int s){
            V p=new V(x,-s*x*.072f,.234f);
            Tube(p,new V(x,y-.537f,.234f),.057f,0x363331,cast,10);
            Tube(new V(x,y-.537f,.234f),new V(x,y,.421f),.062f,soot,cast);
            for(float h=.32f;h<y-.511f;h+=1.57f){
                Tube(p+V.up*h,p+V.up*(h+.096f),.078f,soot,cast,10);
                B(x,p.y+h+.05f,.104f,.215f,.066f,.22f,soot,cast);
            }
        }
        static void Arch(float x,float y,float f,float r,float depth,float thick,int c,int pieces){
            V p=new V(x,y,f);
            V Dir(float n)=>new V(Mathf.Cos(n),Mathf.Sin(n),0);
            for(int i=0;i<pieces;i++){
                float step=Mathf.PI/pieces;
                V l=Dir(step*(i+.024f)),b=Dir(step*(i+.976f));
                float wide=i*2==pieces-1?thick*1.38f:thick;
                V a=p+l*r,u=p+b*r,v=p+b*(r+wide),w=p+l*(r+wide),d=V.forward*depth;
                int col=Tone(c,i%2==0?1.017f:.969f);
                Quad(a,u,v,w,col,ashlar);Quad(a,a-d,u-d,u,col,ashlar);Quad(w,v,v-d,w-d,col,ashlar);
                Quad(a,w,w-d,a-d,col,ashlar);Quad(u,v,v-d,u-d,col,ashlar);
            }
        }
        static void Fan(float x,float y,float f,float radius,int c,int frame,bool warm){
            V p=new V(x,y,f);
            for(int i=0;i<20;i++){
                V Ray(int a)=>new V(Mathf.Cos(a*Mathf.PI/20),Mathf.Sin(a*Mathf.PI/20),0)*radius;
                Face(p,p+Ray(i),p+Ray(i+1),c,warm?lit:glass);
                if(i%4==0&&i>0)Tube(p+V.forward*.028f,p+Ray(i)+V.forward*.028f,.022f,frame,cast,6);
            }
        }
        static void Sash(float x,float y,float f,float w,float h,bool warm,bool arch){
            int c=warm?Pick(0xffb45b,0xffd598,0xe79649,0xe58a3e):Pick(0x344856,0x1d313b,0x192528);
            int frame=Pick(0x594132,0x453c31,0x3f413d);
            float spring=y+h*.5f;
            B(x,y,f+.061f,w+.234f,h+.176f,.137f,0x2b2420,wood);
            B(x,y,f+.139f,w,h,.044f,c,warm?lit:glass);
            if(arch){
                Fan(x,spring,f+.144f,w*.513f,Tone(c,.86f),frame,warm);
                Arch(x,spring,f+.237f,w*.523f,.243f,.169f,stone,11);
            }else B(x,spring+.093f,f+.102f,w+.42f,.215f,.248f,stone,ashlar);
            for(int a=-1;a<=1;a+=2){
                B(x+a*(w*.5f+.098f),y,f+.122f,.16f,h,.217f,0x967656,ashlar);
                B(x+a*w*.5f,y,f+.186f,.077f,h+.063f,.107f,frame,wood);
                if(warm||R()<.427f){
                    float width=w*R(.094f,.324f);
                    for(int i=0;i<5;i++){
                        float cx=x+a*(w*.5f-width*(i+.5f)/5);
                        B(cx,y,f+.167f,width*.201f,h,.011f,Tone(c,R(.459f,.721f)),warm?lit:glass);
                    }
                }
            }
            for(int a=-1;a<=1;a++)B(x+a*w*.241f,y,f+.197f,.032f,h,.057f,frame,wood);
            for(int a=-2;a<=2;a++)B(x,y+a*h*.249f,f+.207f,w+.089f,a==0?.067f:.031f,.063f,frame,wood);
            B(x,y-h/2-.078f,f+.146f,w+.427f,.152f,.411f,stone,ashlar);
        }
        static void Door(float x,float y,int c,bool main,int pattern=0){
            B(x,y+1.199f,.07f,1.321f,2.4f,.15f,soot);
            B(x,y+1.16f,.155f,1.056f,2.316f,.055f,c,wood);
            for(int a=-1;a<=1;a+=2){
                float dx=x+a*.619f;
                B(dx,y+1.134f,.132f,.19f,2.318f,.36f,stone,ashlar);
                B(dx,y+2.32f,.144f,.329f,.169f,.41f,stone,ashlar);
                B(dx,y+.155f,.144f,.263f,.291f,.38f,stone,ashlar);
                for(int i=0;i<3;i++){
                    if(pattern==2||pattern==1&&i>=1)continue;
                    float u=x+.237f*a,v=y+.482f+i*.712f;
                    B(u,v,.191f,.409f,.593f,.034f,Tone(c,1.414f),wood);
                    B(u,v,.208f,.342f,.522f,.016f,Tone(c,.815f),wood);
                }
            }
            if(pattern==1){
                B(x,y+1.595f,.193f,.894f,1.214f,.042f,0x8a6641,brass);
                B(x,y+1.593f,.224f,.814f,1.145f,.035f,0xc58448,lit);
                for(int i=-1;i<=1;i++){
                    B(x+.211f*i,y+1.589f,.252f,.034f,1.163f,.04f,c,wood);
                    B(x,y+1.591f+.292f*i,.258f,.846f,.036f,.055f,c,wood);
                }
            }
            if(pattern==2){
                for(int i=-4;i<=4;i++)B(x+i*.111f,y+1.188f,.199f,.107f,2.244f,.026f,Tone(c,.91f+(i%3)*.038f),wood);
                for(int j=0;j<2;j++)B(x,y+.263f+1.698f*j,.226f,.966f,.081f,.029f,soot,cast);
                B(x,y+2.581f,.112f,1.271f,.487f,.159f,0x313b3c,glass);
                for(int i=-2;i<=2;i++)B(x+.263f*i,y+2.566f,.198f,.033f,.482f,.057f,soot,cast);
                B(x,y+2.919f,.171f,1.868f,.24f,.561f,stone,ashlar);
                B(x,y+3.071f,.224f,2.001f,.106f,.736f,0x665242,ashlar);
            }else{
                Fan(x,y+2.359f,.121f,.552f,main?0xffcc78:0xb58658,soot,pattern==0);
                Arch(x,y+2.359f,.351f,.571f,.371f,.185f,stone,13);
            }
            B(x,y+2.346f,.186f,1.158f,.093f,.124f,soot,cast);
            B(x,y+.783f,.239f,.417f,.103f,.06f,gold,brass);
            B(x,y+.795f,.272f,.348f,.031f,.024f,coal);
            V p=new V(x-.399f,y+1.084f,.244f);
            Tube(p,p+V.forward*.068f,.053f,gold,brass,12,-1,true);
            if(pattern!=1){
                Loop(new V(x,y+1.435f,.268f),V.right*.074f,V.up*.093f,.014f,gold);
                B(x,y+1.521f,.229f,.067f,.079f,.105f,gold,brass);
            }
            B(x,y-.144f,.359f,1.61f,.289f,.741f,0x8b7660,ashlar);
            B(x,y-.312f,.824f,1.737f,.296f,.259f,0x816c56,ashlar);
            Hit(x,y+.21f,.232f,1.52f,1.59f,.84f);
        }
        static void No14(){
            float x=-1.773f,y=1.651f;
            B(x,y,.081f,.536f,.407f,.079f,gold,brass);
            B(x,y,.129f,.499f,.366f,.021f,0x142629,cast);
            void Mark(float a,float b,float c,float d)=>Edge(new V(x-a,y+b,.157f),new V(x-c,y+d,.157f),.024f,cream,brass);
            Mark(-.167f,.052f,-.104f,.111f);Mark(-.112f,.12f,-.112f,-.111f);Mark(-.168f,-.109f,-.062f,-.109f);
            Mark(.116f,.119f,.116f,-.121f);Mark(.109f,.115f,-.013f,-.032f);Mark(-.023f,-.032f,.169f,-.032f);
            B(-2.318f,2.794f,.558f,.061f,.073f,1.13f,soot,cast);
            Edge(new V(-2.318f,2.196f,0),new V(-2.318f,2.778f,.87f),.042f,soot);
            B(-2.318f,2.552f,.061f,.196f,.776f,.106f,soot,cast);
            Lantern(new V(-2.318f,2.878f,1.068f),.859f);
        }
        static void AreaRail(float x,float y,float f,int type){
            int color=type==0?green:soot;
            float width=1.101f;
            for(int side=-1;side<=1;side+=2){
                float u=x+side*width;
                B(u,y+.41f,f,.062f,1.191f,.073f,color,cast);
                B(u,y+.948f,f*.5f,.064f,.057f,f,color,cast);
                B(u,y+1.031f,f,.105f,.087f,.104f,old,brass);
            }
            B(x,y+.949f,f,width*2,.067f,.073f,color,cast);
            B(x,y+.155f,f,width*2,.033f,.044f,color,cast);
            for(int i=-6;i<=6;i++)B(x+i*.164f,y+.551f,f,.021f,.786f,.028f,color,cast);
            if(type==0)for(int i=-3;i<=2;i++)Loop(new V(x+(i+.5f)*.327f,y+.66f,f),V.right*.158f,V.up*.234f,.016f,old,16);
            Hit(x,y+.37f,f*.5f,2.26f,1.181f,f+.11f);
        }
        static void Fern(V p,float scale){
            V top=p+V.up*.473f*scale;
            Tube(p-V.up*.042f,top,.169f*scale,old,stock,14,.301f*scale,true);
            Tube(top-V.up*.068f,top+V.up*.026f,.329f*scale,0x9b5330,wood,14);
            Bush(top+V.up*.263f*scale,new V(.36f,.432f,.39f)*scale,0x507548,125,.66f);
            Hit(p.x,p.y+.211f,p.z,.534f*scale,.759f*scale,.549f*scale);
        }
        static void WindowBox(float x,float y,float z){
            B(x,y+.031f,z,1.528f,.23f,.381f,green,wood);
            for(int j=-1;j<=1;j++){
                Bush(new V(x+.453f*j,y+.221f,z+.05f),new V(.364f,.239f,.237f),0x426035,61,.569f);
                Petals(new V(x+.433f*j,y+.318f,z+.129f),new V(.337f,.17f,.222f),0xa84033,20,.688f);
            }
        }
    }
}
