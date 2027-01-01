using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static FellGround;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Moor {
            static void Village(){
                Home(1,2.1f,3.38f,9.6f,6.44f,3.27f,14,true);
                Home(-1,-1.32f,3.54f,8.48f,4.42f,2.82f,7,false);
                Home(-1,-9.8f,4.24f,7.71f,6.64f,3.42f,9,true);
                Home(1,-8.21f,4.05f,9.22f,3.34f,3.43f,12,false);
                Home(1,12.18f,4.64f,8.94f,4.92f,3.68f,16,true);
                Home(-1,14.76f,5.08f,7.74f,3.87f,2.69f,5,false);
                Home(-1,22.34f,7.62f,6.445f,3.23f,3.05f,3,false);
                Home(1,7,19.46f,12.15f,6.55f,4.51f,20,true);
                Home(-1,1.99f,21.93f,10.01f,4.27f,3.61f,1,false);
                for(int i=0;i<10;i++)Home(i%2==0?-1:1,-17-i*6.2f,4.56f+R(0,12),R(6,11),R(3.6f,7.2f),R(2.1f,4.27f),25+i,false);
                Start("Garden walls");
                Dyke(-3.12f,3.56f,10.59f,.84f,true);
                Dyke(3.16f,3.15f,10.18f,.73f,true);
                Dyke(-3.77f,11,13.56f,.91f,false);
                Dyke(-3.81f,16.2f,24.25f,.81f,false);
                Dyke(3.67f,14,19,.92f,false);
                for(int k=0;k<5;k++)Lamp(new[]{-2.69f,2.92f,-3.22f,3.16f,-2.91f}[k],new[]{3.11f,9.69f,21.6f,32.76f,41.56f}[k],k);
                Finish();
            }
            static void Dyke(float x,float z0,float z1,float ht,bool iron){
                float len=z1-z0,c=(z1+z0)*.5f;
                V down=Z-Y*.072f;
                Box(A(x,G(c)+ht*.5f-.43f,c),X*.183f,Y*(ht*.5f+.39f),down*(len*.5f),0x807868,rubble);
                int n=CeilToInt(len/.71f);
                for(int j=0;j<n;j++){
                    float z=z0+(j+.5f)*len/n;
                    Box(A(x,G(z)+ht,z),X*.218f,Y*.065f,down*(len*.49f/n),Tone(granite,R(.74f,1.07f)),ashlar);
                }
                if(iron)Rails(x,z0,z1,ht,.76f);
                for(int u=0;u<2;u++)Pier(x,G(u==0?z0:z1),u==0?z0:z1,ht+(iron?.72f:.21f),.437f);
                Hit(x,G(c)+.497f,c,.45f,3.5f,len+.24f);
            }
            static void Pier(float x,float y,float z,float ht,float w){
                B(x,y+ht*.5f-.2f,z,w,ht+.4f,w,stoneGrey,ashlar);
                B(x,y+ht-.091f,z,w*1.09f,.069f,w*1.09f,granite,ashlar);
                B(x,y+ht+.043f,z,w*1.27f,.097f,w*1.27f,granite,ashlar);
                Tube(A(x,y+ht+.084f,z),A(x,y+ht+.2f,z),w*.713f,granite,ashlar,8,w*.389f,true);
            }
            static void Rails(float x,float z0,float z1,float bottom,float ht){
                V a=A(x,G(z0)+bottom,z0),b=A(x,G(z1)+bottom,z1);
                for(int n=0;n<=2;n++)Tube(a+Y*ht*(.132f+n*.35f),b+Y*ht*(.132f+n*.35f),.019f,ink,wrought,7);
                int m=CeilToInt((z1-z0)/.135f);
                for(int j=0;j<m;j++){
                    V p=V.Lerp(a,b,j/(float)m);
                    float h=ht+(j%5==0?.079f:0);
                    Tube(p,p+Y*h,.012f,ink,wrought,6);
                    Tube(p+Y*(h-.044f),p+Y*(h+.073f),.036f,ink,wrought,5,.001f,true);
                    if(j%5==0)Knot(p+Y*(h-.05f),.041f,rustIron,wrought);
                }
            }
            static void Lamp(float x,float z,int id){
                V o=A(x,G(z),z);
                bool on=id!=2;
                V p=o+Y*3.17f;
                Tube(o-Y*.1f,p,.058f,ink,wrought,11,.027f);
                Tube(o,o+Y*.61f,.112f,rustIron,wrought,9,.083f,true);
                foreach(float v in new[]{.19f,.59f,.69f,2.67f,2.79f,3.106f})Tube(o+Y*v,o+Y*(v+.04f),v<1?.124f:.079f,ink,wrought,11,.061f,true);
                Tube(p-Y*.375f-X*.32f,p-Y*.375f+X*.32f,.023f,ink,wrought,7);
                Tube(p-Y*.102f,p,.054f,ink,wrought,6,.19f,true);
                Tube(p,p+Y*.425f,.163f,on?flame:0x536068,on?glow:fenestra,6,.247f,true);
                for(int j=0;j<6;j++){
                    V r=X*Cos(j*tau/6)+Z*Sin(j*tau/6);
                    Tube(p+r*.167f,p+r*.252f+Y*.429f,.014f,ink,wrought,6);
                    Tube(p+r*.231f+Y*.346f,p+(r*.5f+X*Cos((j+1)*tau/6)*.5f+Z*Sin((j+1)*tau/6)*.5f)*.165f+Y*.031f,.006f,ink,wrought,5);
                }
                Tube(p+Y*.42f,p+Y*.46f,.272f,ink,wrought,6,.286f,true);
                Tube(p+Y*.46f,p+Y*.635f,.276f,rustIron,wrought,6,.061f,true);
                Knot(p+Y*.663f,.05f,brassGold,wrought);
                Tube(p+Y*.647f,p+Y*.807f,.021f,ink,wrought,8,.006f);
                Hit(x,o.y+1.45f,z,.17f,3,.17f);
            }
            static void Home(int side,float z,float face,float w,float h,float rise,int no,bool attic){
                float y=Slope(face*side,z);
                Start("Cottage "+no,face*side,y,z,-90*side);
                float d=6.54f;
                int col=Pick(0x918f84,0x7e7768,0x90938e,0x888477,0x88887e);
                B(0,(h-2)*.5f,-d*.5f,w,h+2,d,col,no==3||no==9?rubble:courses);
                B(0,.117f,-d*.5f,w+.126f,.524f,d+.136f,stoneGrey,rubble);
                Hit(0,h*.5f-.83f,-d*.5f+.083f,w+.206f,h+2,d+.175f);
                Roof(0,h,-d*.5f,w,d,rise,col,true);
                for(int s=-1;s<=1;s+=2){
                    for(int j=-1;j<h/.292f;j++){
                        float wid=j%2==0?.441f:.285f;
                        B(s*(w*.5f-wid*.5f+.032f),.14f+j*.292f,.035f,wid,.28f,.118f,Tone(granite,R(.78f,1.19f)),ashlar);
                    }
                    B(s*(w*.5f-1.19f),h+rise*.89f,-d*.5f,.892f,3.48f,.895f,0x70685c,courses);
                    B(s*(w*.5f-1.19f),h+rise*.89f+1.72f,-d*.5f,1.11f,.189f,1.03f,granite,ashlar);
                    for(int k=-1;k<2;k+=2){
                        V basePot=A(s*(w*.5f-1.19f)+k*.196f,h+rise*.89f+1.79f,-d*.5f);
                        Tube(basePot,basePot+Y*.61f,.163f,0x734734,ashlar,11,.141f,true);
                        Tube(basePot+Y*.55f,basePot+Y*.64f,.181f,0x78503f,ashlar,11,.179f,true);
                    }
                    float x=s*(w*.5f-.21f);
                    Tube(A(x,.213f,.145f),A(x,h,.145f),.054f,rustIron,wrought,9);
                    for(int n=0;n<3;n++)B(x,.54f+n*(h-.61f)*.44f,.132f,.14f,.037f,.169f,ink,wrought);
                    if(s>0||no%4==0)Creeper(x-s*.29f,.172f,h*.98f,2.07f,s);
                    if(no<=20){
                        for(int j=0;j<3;j++){
                            V p=A(s*(w*.5f+.036f),1.69f,-1.21f-2*j);
                            B(p.x,p.y,p.z,.078f,1.498f,.89f,ink,fenestra);
                            for(int k=-1;k<2;k+=2)B(p.x,p.y,p.z+k*.47f,.125f,1.56f,.073f,granite,ashlar);
                            B(p.x,p.y,p.z,.13f,.066f,.967f,umber,wood);
                            B(p.x,p.y,p.z,.13f,1.5f,.046f,umber,wood);
                            B(p.x,p.y-.79f,p.z,.246f,.112f,1.159f,granite,ashlar);
                        }
                    }
                }
                Tube(A(-w*.5f,h-.094f,.231f),A(w*.5f,h-.094f,.231f),.078f,ink,wrought,9);
                float door=no==14?.379f:no%3==0?-.45f:0;
                Entrance(door,no);
                for(int sideWindow=-1;sideWindow<=1;sideWindow+=2){
                    float px=sideWindow*w*.309f;
                    Sash(px,1.64f,1.12f,1.57f,(no==7&&sideWindow<0)||(no==16&&sideWindow>0),no%3==0);
                    if(h>4.47f)Sash(px,h-1.134f,.991f,1.417f,no==14&&sideWindow<0,no==14);
                    if(h>5.8f)B(px,3.46f,.042f,1.32f,.098f,.134f,granite,ashlar);
                    if(no==7||no==14)Shutters(px,1.64f);
                }
                if(h>4.45f)Sash(door,h-1.14f,.827f,1.31f,false,attic);
                if(attic){
                    float top=h+.394f;
                    B(door,top,-.34f,1.62f,1.79f,1.46f,stoneGrey,courses);
                    Face(A(door-.81f,top+.893f,.387f),A(door+.81f,top+.893f,.387f),A(door,top+1.96f,.387f),granite,courses);
                    for(int s=-1;s<2;s+=2){
                        V p=A(door,top+2,-.32f),q=A(door+s*.99f,top+.735f,-.32f);
                        V dir=(q-p)*.5f;
                        Box((p+q)*.5f,dir,Z*.966f,V.Cross(dir,Z).normalized*.071f,soot,slate);
                    }
                    B(door,top+.292f,.409f,.62f,.9f,.062f,ink,fenestra);
                    B(door,top+.292f,.446f,.031f,.9f,.044f,granite,wood);
                    B(door,top+.292f,.446f,.62f,.042f,.043f,granite,wood);
                }
                Finish();
            }
            static void Roof(float x,float h,float z,float width,float depth,float rise,int col,bool tileLines){
                float w=width*.5f,d=depth*.5f;
                V p=A(x,h+rise,z);
                for(int s=-1;s<=1;s+=2){
                    V e=A(x,h,z+(d+.242f)*s);
                    V a=(e-p)*.5f,b=X*(w+.217f),c=V.Cross(a,b).normalized*s;
                    Box((e+p)*.5f,b,a,c*.09f,0x494c52,slate);
                    if(tileLines){
                        int count=CeilToInt((e-p).magnitude/.243f);
                        for(int k=0;k<count;k++)Box(V.Lerp(p,e,(k+.98f)/count)+c*.096f,b,a.normalized*.019f,c*.018f,0x494a4c,slate);
                    }
                    foreach(int side in new[]{-1,1}){
                        V dx=X*(w*side);
                        Strut(p+dx,e+dx,.171f,.209f,0x73716b,ashlar);
                    }
                    V off=X*w*s;
                    Face(p+off,A(x,h,z-d)+off,A(x,h,z+d)+off,col,courses);
                }
                Tube(p-X*(w+.151f),p+X*(w+.151f),.126f,0x5e615f,slate,9,-1,true);
            }
            static void Shutters(float x,float y){
                for(int s=-1;s<2;s+=2){
                    float u=x+s*.966f;
                    B(u,y,.088f,.49f,1.637f,.088f,0x454b43,wood);
                    for(int k=-1;k<2;k++)B(u+k*.147f,y,.133f,.012f,1.579f,.019f,0x282d27,wood);
                    for(int k=-1;k<2;k+=2){
                        B(u,y+k*.57f,.153f,.488f,.094f,.058f,0x474635,wood);
                        B(u-s*.098f,y+k*.562f,.196f,.267f,.034f,.017f,ink,wrought);
                    }
                }
            }
            static void Sash(float x,float y,float w,float h,bool lit,bool pointed){
                int tint=lit?0xffb455:0x364147;
                B(x,y,.026f,w+.177f,h+.193f,.078f,0x29261f,wood);
                B(x,y,.08f,w,h,.052f,tint,lit?fire:fenestra);
                foreach(int s in new[]{-1,1}){
                    B(x+s*(w*.5f+.085f),y,.081f,.134f,h+.181f,.198f,granite,ashlar);
                    B(x,y+s*(h*.5f+.08f),.101f,w+.442f,.17f,.261f,s<0?stoneGrey:granite,ashlar);
                }
                for(int i=-2;i<=2;i++)B(x,y+h*i*.245f,.119f,w+.061f,i==0?.073f:.031f,.065f,0x574b38,wood);
                for(int i=-1;i<2;i++)B(x+w*i*.257f,y,.124f,i==0?.067f:.029f,h,.061f,0x5b543f,wood);
                if(pointed)Arch(A(x,y+h*.5f+.04f,.128f),w*.531f,.74f,.119f,.144f,true,lit);
            }
            static void Entrance(float x,int no){
                float y=.323f;
                B(x,1.493f,.12f,1.475f,2.479f,.232f,ink,wood);
                int woodwork=no==14?0x465a52:no==7?0x614134:0x554332;
                for(int k=-4;k<=4;k++)B(x+k*.135f,1.418f,.249f,.13f,2.174f,.061f,woodwork,wood);
                for(int s=-1;s<2;s+=2){
                    for(int j=0;j<7;j++)B(x+.756f*s,.425f+.321f*j,.141f,.223f,.31f,.376f,Tone(granite,R(.87f,1.07f)),ashlar);
                    B(x+s*.564f,1.41f,.295f,.088f,2.16f,.058f,woodwork,wood);
                    B(x,1.412f+s*.937f,.295f,1.122f,.141f,.069f,woodwork,wood);
                    B(x+.268f,1.412f+s*.749f,.351f,.72f,.054f,.034f,ink,wrought);
                    for(int k=0;k<5;k++)Knot(A(x+.552f-.149f*k,1.412f+s*.749f,.371f),.02f,0x817057,wrought);
                }
                B(x-.421f,1.32f,.304f,.083f,.223f,.041f,ink,wrought);
                Knot(A(x-.42f,1.369f,.386f),.056f,brassGold,wrought);
                Knot(A(x,1.927f,.334f),.063f,brassGold,wrought);
                Loop(A(x,1.842f,.379f),X*.079f,Y*.102f,.013f,0x846736,19);
                B(x,1.031f,.289f,.379f,.083f,.045f,brassGold,wrought);
                B(x,1.037f,.317f,.315f,.024f,.024f,ink,wrought);
                Arch(A(x,2.524f,.23f),.668f,.657f,.173f,.222f,true,no==14||no==5);
                for(int i=0;i<3;i++)B(x,y-i*.145f,.47f+i*.162f,1.724f+i*.22f,.148f,.48f,stoneGrey,ashlar);
                Hit(x,.016f,.642f,1.844f,.694f,.762f);
                if(no==14)Number(x-1.162f,1.92f);
            }
            // Cast numeral strokes with serif feet and a recessed enamel face.
            static void Number(float x,float y){
                B(x,y,.153f,.482f,.353f,.065f,0x393834,wrought);
                B(x,y,.191f,.447f,.311f,.028f,0x1d2b2e,wrought);
                for(int s=-1;s<=1;s+=2){
                    B(x+s*.222f,y,.213f,.012f,.328f,.016f,brassGold,wrought);
                    B(x,y+s*.158f,.213f,.451f,.012f,.016f,brassGold,wrought);
                    Knot(A(x+s*.185f,y,.218f),.013f,granite,wrought);
                }
                void Bar(float a,float b,float c,float d,float size){
                    Strut(A(x-a,y+b,.222f),A(x-c,y+d,.222f),size,.032f,0xedd8a3,carving);
                }
                Bar(-.085f,-.104f,-.085f,.109f,.033f);Bar(-.133f,.074f,-.073f,.108f,.021f);
                Bar(-.139f,-.1f,-.034f,-.1f,.019f);
                Bar(.094f,-.106f,.094f,.106f,.032f);Bar(.097f,.1f,-.006f,-.042f,.023f);
                Bar(-.009f,-.039f,.146f,-.039f,.023f);Bar(.052f,-.102f,.134f,-.102f,.016f);
            }
        }
    }
}
