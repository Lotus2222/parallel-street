using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Haifeng {
            const int mosaic=212,squares=213,tarmac=214,canvas=215,plasterOld=216,roller=217,cloth=218,painted=220;
            const int milk=0xfff3d9, bisque=0xe3c696, mint=0xa8c8bc, china=0xe5ebdf, ox=0x9d3828,
                dark=0x1b2525, tar=0x222426, trim=0x457f78, jade=0x126f60, leafGreen=0x477538,
                teal=0x176276, ash=0x847d6f, tileRed=0xba5936, lacquerRed=0xde3420, oily=0x393e3c,
                oxide=0x834938, alu=0xadb4ae, gold=0xf9bd44, canvasBlue=0x216894, vermilion=0xde422b, mahogany=0x593526;
            static readonly V X=V.right,Y=V.up,Z=V.forward;
            static void Print(int tile,V p,float w,float h,V normal,V right=default){
                V u=right==V.zero?V.Cross(normal,Y).normalized:right;
                V v=V.Cross(u,normal).normalized;
                int start=pts.Count;
                for(int j=0;j<4;j++){
                    int a=j==1||j==2?1:0,b=j>1?1:0;
                    pts.Add(p+u*((a-.5f)*w)+v*((b-.5f)*h));
                    normals.Add(normal);ids.Add(new Vector2(300+tile,a));
                    paint.Add(PrintData(p,w,h,b));
                }
                Tri(start,start+2,start+1);Tri(start,start+3,start+2);
                HardwareAt(tile,p,normal,u,v,w,h);
            }
            static void Board(int id,float x,float y,float z,float w,float h,int c=alu,float d=.101f){
                B(x,y,z,w+.047f,h+.056f,d,c,Hardware(id,w)?signMetal:rail);
                Print(id,At(x,y,z+d*.5f+.006f),w,h,Z);
            }
            static void Flag(int tile,float x,float y,float z,float w,float h,int c=dark){
                B(x,y,z,.123f,h+.057f,w+.049f,c,signMetal);
                for(int s=-1;s<=1;s+=2)Print(tile,At(x+s*.068f,y,z),w,h,X*s);
                for(int k=-1;k<=1;k+=2){
                    float start=k==1?.874f:.272f;
                    if(tile==3)start=.112f;
                    B(x,y+.41f*h*k,(z+start)*.5f,.049f,.056f,z-start,c,signMetal);
                }
            }
            static void Foot(float x,float y,float z,float w,float h,float deep,int c,int k=rail){
                B(x,y+h*.5f,z,w,h,deep,c,k);
            }
            public static void Build(string label){
                StartKerbs();
                int[] left={15,9,10,6,8,14,12,11,16};
                int[] right={13,4,5,7,9,15,44,62,20};
                float[] facades={3.96f,3.64f,3.72f,4.41f,3.84f,4.58f,3.93f,3.89f,4.58f};
                for(int i=0;i<9;i++){
                    float z=-10.66f+6.91f*i;
                    Front(-1,z,facades[i],6.91f,left[i],i);
                    Front(1,z+.27f,facades[(i+2)%9],6.91f,right[i],i+9);
                }
                Begin("HF   Uphill courtyard",0,G(-14.796f),-14.796f);
                Block(16,3,0xe9d4ab,26,false);
                Shutter(-3.42f,1.36f,.033f,3.36f,2.96f,trim);
                Shutter(4.2f,1.36f,.033f,4.6f,2.96f,0x825843);
                Board(36,0,3.15f,.24f,7.212f,.619f,ox);
                B(0,1.2f,.18f,3.22f,2.82f,.29f,mahogany,oak);
                for(int k=-8;k<=8;k++)B(k*.175f,1.18f,.37f,.16f,2.81f,.088f,0x5e4036,oak);
                Board(34,.77f,1.45f,.42f,.38f,.48f,milk,.015f);
                Finish();
                LaneProps();Wires();Market();KerbTrace();
                SmoothKerbs();
                Crossroad();
            }
            static void Front(int s,float z,float x,float w,int shop,int i){
                Lot("HF   Lane "+i,s,z,x);
                int[] paintwork={0xefdfc2,0xbab3a1,0xfff1cf,0xe8dbbb,0xd6e0d1,0xb9d1c0,0xe6c68c,0xb1bcbd,0xc7c6b3,0xc7b790,0xe5e6d7,0xf3edcf,0xb6cbcc,0xb5b5ad,0xe6d1af,0xf7dfb1,0xf4efda,0xc1d0be};
                int[] levels={2,3,2,1,0,2,3,1,1,1,3,2,2,1,3,2,1,3};
                int bg=paintwork[i];
                Block(w,levels[i],bg,i,true);
                if(i==10)Home14();
                else Shop(w,i,shop);
                Finish();
            }
            static void Block(float w,int floors,int col,int i,bool balcony){
                float top=3.87f+floors*3.07f,d=6.88f;
                int k=i%4==0?plasterOld:i%3==0?mosaic:squares;
                B(0,1.32f,-d*.5f-.877f,w,4.76f,d-1.76f,dark,wall);
                B(0,3.315f,-d*.5f,w,.99f,d,col,k);
                B(0,.015f,-.914f,w,.83f,2.53f,0x878a7a,stone);
                B(0,.017f,.287f,w,.816f,.713f,0x98988c,stone);
                B(0,.404f,.574f,w-.022f,.052f,.154f,0xb4ac99,stone);
                B(0,-.087f,.624f,w,.638f,.546f,0x958e81,stone);
                B(0,.213f,.815f,w-.021f,.058f,.186f,0xb2a996,stone);
                if(i<18)Utilities(i,w);
                for(int s=-1;s<=1;s+=2){
                    float x=s*(w*.5f-.21f);
                    B(x,1.416f,-.811f,.417f,4.168f,2.057f,col,k);
                    B(x,.425f,.089f,.475f,1.737f,.335f,i%2==0?trim:0x807e74,squares);
                    B(x,1.304f,.088f,.49f,.066f,.382f,china,stone);
                }
                if(floors>0)B(0,3.743f+1.535f*floors,-d*.5f,w-.018f,floors*3.07f,d,col,k);
                B(0,3.678f,.332f,w,.205f,1.37f,0xc9c4ad,stone);
                for(int j=0;j<floors;j++){
                    float a=3.782f+j*3.07f;
                    bool railings=balcony&&(i+j*3)%4!=0;
                    int edge=i%3==0?oxide:i%2==1?trim:0x555f60;
                    int bays=Max(2,RoundToInt(w/2.92f));
                    for(int n=0;n<bays;n++){
                        float px=-w*.5f+(n+.5f)*w/bays;
                        float wid=w/bays*(i%3==2?.842f:.72f);
                        WindowHF(px,a,wid,edge,(j==0&&n==1&&railings),(!railings||i%3==1),i+j+n);
                    }
                    if(railings){
                        float wid=w-(i%3==0?1.3f:.39f);
                        B(0,a,.464f,wid+.14f,.182f,1.075f,ash,stone);
                        B(0,a,.998f,wid+.182f,.226f,.136f,col,mosaic);
                        B(0,a+.214f,.946f,wid,.34f,.12f,col,k);
                        B(0,a+.39f,.94f,wid+.148f,.093f,.206f,edge,rail);
                        for(int r=0;r<=CeilToInt(wid/.15f);r++){
                            float t=r/(float)CeilToInt(wid/.15f);
                            B((t-.5f)*wid,a+.679f,.951f,.026f,.651f,.024f,edge,rail);
                        }
                        for(int l=-1;l<=1;l+=2){
                            B(l*wid*.49f,a+.512f,.58f,.102f,1.024f,.786f,col,stone);
                            B(0,a+.833f+l*.171f,.957f,wid,.043f,.04f,edge,rail);
                        }
                        if(j==0&&i%3!=2)Laundry(a,wid,i);
                        if((i+j)%3==0)GlazePot(At(wid*.34f,a+.107f,.613f),1.19f,oxide,true);
                    }
                    if((i+j)%3==2)AC(w*.5f-.96f,a+.522f,.299f);
                }
                B(0,top-.1f,0,w+.125f,.22f,1.19f,0xd0c6ae,stone);
                if(floors>0){
                    B(0,top+.293f,-.12f,w,.684f,.212f,col,k);
                    B(0,top+.65f,-.12f,w+.16f,.103f,.386f,ash,stone);
                    B(0,top+.82f,-4.8f,w*.58f,1.98f,3.73f,i%2==0?0xb5aa95:tileRed,i%2==0?plasterOld:brickwork);
                    B(0,top+1.87f,-4.81f,w*.6f,.162f,4.29f,ash,stone);
                    if(i%2==0){
                        V p=At(-w*.245f,top+2.71f,-2.6f);
                        Disc(p,.73f,1.38f,alu,rail);
                        for(int u=-2;u<=2;u++)Disc(p+Y*(u*.309f),.766f,.041f,chinasteel,brass);
                        Disc(p+Y*.72f,.36f,.11f,dark,rail);
                    }
                    V ant=At(w*.38f,top,-.79f);
                    Tube(ant,ant+Y*3.65f,.029f,ash,rail);
                    for(int m=0;m<6;m++){
                        V pt=ant+Y*(3.6f-.146f*m);
                        Tube(pt-X*(.67f-.055f*m),pt+X*(.67f-.055f*m),.012f,dark);
                    }
                }else{
                    for(int m=0;m<66;m++){
                        V baseP=At((m/65f-.5f)*w,top,.565f);
                        Tube(baseP,baseP+At(0,.85f,-3.5f),w/115,Pick(0x827664,0x625548,0x494e47),slate,7,-1,true);
                    }
                }
                V pipe=At(w*.5f-.125f,0,.327f);
                Tube(pipe-Y*.32f,pipe+Y*top,.071f,i%2==1?alu:0xc7b79e,rail,12);
                for(float m=.72f;m<top;m+=2.11f){
                    Disc(pipe+Y*m,.086f,.082f,ash,rail,12);
                    B(pipe.x,m,.095f,.109f,.07f,.397f,0x7c735f,rail);
                }
                Tube(pipe+Y*.501f,pipe+Y*.421f+Z*.18f,.064f,ash,rail,12);
                Tube(pipe+Y*.422f+Z*.18f,pipe+Y*.421f+Z*.2f,.055f,dark,rail,12,-1,true);
            }
            const int chinasteel=0x949b95;
            static void WindowHF(float x,float a,float w,int edge,bool door,bool cage,int id){
                float h=door?2.36f:1.57f,y=a+2.49f-h*.5f;
                B(x,y,.026f,w+.168f,h+.145f,.083f,0x605b4d,stone);
                FrontGlass(x,y,.109f,w,h,4,2,edge,Pick(0x14272b,0x32433d,0x253434,0x304e54),pane,.043f);
                if(id%4==1){
                    B(x-w*.316f,y,.169f,w*.34f,h-.08f,.03f,0x847361,canvas);
                    for(int l=-3;l<=3;l++)B(x-w*.316f+l*w*.042f,y,.198f,.037f,h-.078f,.022f,0x605344,canvas);
                }
                B(x,y-h*.5f-.048f,.192f,w+.37f,.119f,.51f,ash,stone);
                if(!cage)return;
                for(int h1=-1;h1<=1;h1+=2){
                    B(x,y+h*.485f*h1,.329f,w+.115f,.06f,.411f,edge,rail);
                    B(x,y+h*.232f*h1,.503f,w+.038f,.022f,.034f,edge,rail);
                }
                int count=CeilToInt(w/.133f);
                for(int j=0;j<=count;j++)B(x+w*(j/(float)count-.5f),y,.492f,.018f,h,.017f,edge,rail);
                if(id%2==0){
                    B(x,y+h*.5f+.026f,.339f,w+.26f,.076f,.744f,trim,rail);
                    B(x,y+h*.5f-.028f,.703f,w+.25f,.117f,.035f,trim,rail);
                }
            }
            static void AC(float x,float y,float z){
                B(x,y,z,1.057f,.672f,.434f,0xd6d4c3,rail);
                V f=At(x-.13f,y,z+.236f);
                Tube(f,f+Z*.032f,.264f,dark,rail,24,-1,true);
                for(int i=1;i<=8;i++)Loop(f+Z*.04f,X*i*.032f,Y*i*.032f,.008f,alu,16);
                for(int u=-1;u<=1;u+=2){
                    B(x+.394f*u,y-.351f,z,.041f,.044f,.592f,oxide,rail);
                    Tube(At(x+.394f*u,y-.516f,.005f),At(x+.394f*u,y-.354f,z+.159f),.016f,oxide);
                    Tube(f+At(-.181f,.182f*u,.045f),f+At(.181f,-.182f*u,.045f),.008f,alu);
                }
                Tube(f+Z*.044f,f+Z*.064f,.061f,alu,rail,14,-1,true);
                B(x+.321f,y+.12f,z+.234f,.258f,.094f,.035f,blue,rail);
                for(int j=0;j<5;j++)B(x+.318f,y-j*.046f,z+.248f,.248f,.017f,.025f,ash,rail);
                Wire(f+X*.67f,At(x+.86f,y-.18f,-.029f),.51f,.047f,milk);
            }
            static void Laundry(float a,float wid,int i){
                V l=At(-wid*.49f,a+2.28f,1.144f),r=l+X*(wid*.98f);
                Wire(l,r,.163f,.011f);
                for(int k=0;k<5;k++){
                    float t=.168f+k*.152f;
                    V p=V.Lerp(l,r,t)-Y*(.652f*t*(1-t));
                    int c=Pick(0xfff8e8,0xcf7c67,0x47516e,0xf1d4b2,0x548395);
                    float len=R(.54f,.91f);
                    for(int j=0;j<5;j++){
                        V u=p+X*(j*.086f-.211f);
                        Quad(u,u+X*.088f,u+X*.092f-Y*len+Z*.08f,u-Y*len+Z*.08f,c,cloth,Z,.87f);
                    }
                    if(k%2==0)for(int s=-1;s<=1;s+=2)Quad(p+X*s*.204f,p+X*s*.366f-Y*.076f,p+X*s*.31f-Y*.287f,p+X*s*.183f-Y*.26f,c,cloth,Z,1);
                    B(p.x,p.y,p.z,.066f,.105f,.045f,vermilion);
                }
            }
        }
    }
}
