using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Haifeng {
            // Glazing inset in a timber or aluminium rebate, with a separate interior for every pane.
            static void FrontGlass(float x,float y,float z,float w,float h,int columns,int rows,int frame,int tint,int kind=pane,float bar=.046f){
                V back=At(x,y,z);
                B(x,y,z-.066f,w+.057f,h+.064f,.092f,0x17211e,oak);
                float dx=w/columns,dy=h/rows;
                for(int r=0;r<rows;r++)for(int col=0;col<columns;col++){
                    V p=back+At((col+.5f)*dx-w*.5f,(r+.5f)*dy-h*.5f,.038f);
                    int seed=Abs(RoundToInt(11*x+59*y+79*group.position.z))+col+r*columns;
                    int u=3+seed%387*2,idx0=pts.Count;
                    for(int a=0;a<4;a++){
                        int j=(a==1||a==2)?1:0,b=a>1?1:0;
                        pts.Add(p+X*((j-.5f)*dx)+Y*((b-.5f)*dy));
                        normals.Add(Z);ids.Add(new Vector2(kind,u+j));
                        Color32 shade=ColorFor(Tone(tint,.946f+.07f*(seed%4)));
                        shade.a=(byte)(255*b);paint.Add(shade);
                    }
                    Tri(idx0,idx0+1,idx0+2);Tri(idx0,idx0+2,idx0+3);
                }
                for(int i=0;i<=columns;i++){
                    float a=x-w*.5f+dx*i;
                    B(a,y,z+.051f,bar+.028f,h+.031f,.052f,dark,rail);
                    B(a,y,z+.065f,bar,h+.034f,.086f,frame,rail);
                }
                for(int i=0;i<=rows;i++)B(x,y-h*.5f+dy*i,z+.068f,w+.067f,bar,.09f,frame,rail);
            }
            static void Studio(){
                // A small portrait studio. The paper sweep runs from the back wall to the floor.
                B(.231f,1.546f,-1.55f,1.896f,2.215f,.022f,0x613029,canvas);
                for(int i=-5;i<=5;i++){
                    B(.23f+.167f*i,1.531f,-1.532f,.062f,2.167f,.032f,0x69352b,canvas);
                }
                Tube(At(-.793f,2.557f,-1.458f),At(1.166f,2.557f,-1.458f),.057f,0x988362,oak,12,-1,true);
                V cam=At(-.427f,1.719f,-.127f);
                Tube(cam-Y*.291f,cam,.022f,tar,rail,12);
                for(int k=0;k<3;k++){
                    V leg=Polar(k*tau/3+.741f)*.333f;
                    V foot=cam-Y*1.279f+leg;
                    Tube(foot,cam-Y*.231f,.016f,chinasteel,brass);
                    Tube(foot,foot+Y*.073f,.022f,tar);
                    Tube(foot+Y*.66f-leg*.633f,cam-Y*.528f,.009f,dark,rail,6);
                }
                B(cam.x,cam.y,cam.z,.287f,.176f,.174f,tar,rail);
                B(cam.x,cam.y,cam.z+.069f,.216f,.136f,.052f,0x4a4640,rail);
                B(cam.x,cam.y+.115f,cam.z,.139f,.066f,.067f,ash,rail);
                Tube(cam-Z*.047f,cam-Z*.267f,.077f,dark,rail,16,.096f,true);
                B(cam.x,cam.y,cam.z+.105f,.113f,.067f,.014f,0x263b3e,pane);
                Wire(cam+X*.129f,cam-X*.129f,.376f,.011f,dark);
                Tube(At(.313f,.446f,-1.242f),At(.313f,.824f,-1.242f),.051f,ash,rail);
                Disc(At(.313f,.468f,-1.242f),.151f,.059f,tar,rail);
                Disc(At(.313f,.871f,-1.242f),.221f,.092f,0x7c2c1c,painted);
                Board(89,1.839f,1.679f,.144f,.543f,.747f,mahogany,.029f);
                for(int k=0;k<4;k++)
                    Board(64+k,-2.637f+k*.497f,1.417f,.157f,.401f,.498f,0x5b3a24,.028f);
                for(int k=0;k<2;k++)Board(68+k,2.529f,1.382f+.509f*k,.153f,.36f,.436f,mahogany,.026f);
                V lamp=At(.802f,2.059f,-.362f);
                Tube(lamp-Y*1.608f,lamp,.016f,alu);
                Disc(lamp-Y*1.598f,.186f,.048f,tar,rail);
                Tube(lamp+Z*.126f,lamp-Z*.143f,.067f,0xb29f7a,rail,16,.263f,true);
                Tube(lamp-Z*.145f,lamp-Z*.16f,.242f,china,glow,16,-1,true);
            }
            static void BarberChair(){
                V p=At(.158f,.432f,-.466f);
                Disc(p+Y*.032f,.289f,.052f,0x41403b,rail,24);
                Disc(p+Y*.069f,.233f,.042f,alu,brass,22);
                Tube(p+Y*.085f,p+Y*.404f,.083f,alu,brass,16,.053f,true);
                B(p.x,p.y+.424f,p.z,.494f,.111f,.481f,0x662f23,painted);
                B(p.x,p.y+.468f,p.z,.474f,.082f,.456f,0x8c422c,painted);
                V r=p+At(0,.858f,-.203f);
                B(r.x,r.y,r.z,.462f,.522f,.128f,0x753123,painted);
                for(int m=-2;m<3;m++)B(r.x+m*.088f,r.y,r.z+.051f,.079f,.451f,.063f,0x814331,painted);
                Tube(r+Y*.172f,r+Y*.38f,.022f,alu,brass);
                Pod(r+Y*.391f,.152f,.077f,.082f,0x783426,painted,12);
                for(int s=-1;s<2;s+=2){
                    V q=p+X*(s*.259f)+Y*.451f;
                    Tube(q,q+Y*.21f,.021f,alu,brass);
                    B(q.x,q.y+.212f,q.z,.089f,.046f,.469f,mahogany,oak);
                    Tube(q+Z*.174f,q+Z*.468f-Y*.254f,.017f,alu,brass);
                }
                B(p.x,p.y+.187f,p.z+.49f,.552f,.032f,.154f,tar,rail);
                Board(88,1.723f,1.697f,.164f,.557f,.782f,0x744724,.023f);
                Board(95,-1.53f,1.463f,.163f,.478f,.667f,trim,.02f);
                for(int s=-1;s<2;s+=2){
                    V q=At(-.835f,1.611f+s*.615f,.296f);
                    Tube(q,q-Z*.246f,.026f,alu,rail,9);
                    Disc(q,.117f,.067f,alu,rail);
                }
            }
            static void CounterExtra(){
                // Corded push-button telephone. The back of the handset sits in two separate cups.
                B(1.283f,1.346f,.237f,.207f,.037f,.102f,0x3e3930,rail);
                for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++)
                    B(1.283f+.053f*j,1.371f,.234f+.024f*i,.037f,.013f,.015f,china,rail);
                for(int s=-1;s<=1;s+=2)Pod(At(1.28f+.153f*s,1.352f,.143f),.069f,.053f,.058f,red,painted,10);
                for(int m=0;m<18;m++){
                    float f=m/18f;
                    V a=At(1.446f+.021f*Cos(f*7*tau),1.353f-.13f*f,.152f+.021f*Sin(f*7*tau));
                    V b=At(1.446f+.021f*Cos((f+.05556f)*7*tau),1.353f-.13f*(f+.05556f),.152f+.021f*Sin((f+.05556f)*7*tau));
                    Tube(a,b,.004f,tar,rail,5);
                }
                for(int s=-1;s<2;s+=2)B(1.847f+.154f*s,2.246f,-.137f,.007f,.541f,.007f,tar,rail);
                B(1.847f,2.23f,-.117f,.473f,.023f,.049f,oxide,oak);
                for(int n=0;n<3;n++){
                    V b=At(-.446f+.243f*n,1.186f,.118f);
                    Disc(b+Y*.151f,.102f,.3f,0xb99362,pane,20);
                    Disc(b+Y*.31f,.106f,.033f,n==1?trim:ox,painted,20);
                    Disc(b+Y*.153f,.103f,.11f,0xecc381,canvas,20);
                    Print(76+n,b+Y*.152f+Z*.105f,.124f,.109f,Z);
                }
            }

            static void Utilities(int i,float w){
                float x=-w*.5f+.197f;
                V anchor=At(x,1.893f,.266f);
                int tint=i%3==0?0x688987:i%3==1?0x909080:0xa99172;
                B(x,anchor.y,.281f,.296f,.407f,.139f,tint,rail);
                B(x,anchor.y,.355f,.266f,.361f,.018f,0x43453d,rail);
                B(x,anchor.y,.365f,.244f,.341f,.016f,tint,rail);
                B(x,anchor.y+.051f,.379f,.187f,.162f,.029f,tar,rail);
                B(x,anchor.y+.069f,.396f,.166f,.074f,.01f,0xb8bfa3,pane);
                for(int j=0;j<5;j++)B(x-.057f+.028f*j,anchor.y+.068f,.403f,.019f,.032f,.004f,j==4?ox:dark,rail);
                for(int j=0;j<3;j++)B(x,anchor.y-.086f-.022f*j,.38f,.138f,.008f,.009f,tar,rail);
                for(int s=-1;s<2;s+=2){
                    Tube(anchor+X*(.05f*s)+Y*.185f,At(x+.05f*s,2.655f,.276f),.014f,s>0?dark:0x827b64,rail,6);
                    Wire(At(x+.05f*s,2.644f,.275f),At(x+.24f,2.417f,-.21f),.081f,.012f,tar);
                    Tube(At(x+.109f*s,anchor.y+.146f,.372f),At(x+.109f*s,anchor.y+.146f,.391f),.008f,alu,rail,7,-1,true);
                }
                B(x,2.307f,.28f,.16f,.022f,.067f,ash,rail);
                Wire(At(x,.08f+anchor.y-.287f,.29f),At(x+.264f,1.72f,-.127f),.341f,.012f,tar);
                if(i%3==1)return;
                for(int t=0;t<3;t++){
                    float yy=.739f+.157f*t;
                    float a=x+.051f*Sin(i+t*2.6f);
                    B(a,yy,.263f,.164f,.119f,.01f,t==2?0xf9c4a3:0xdbcb9e,canvas);
                    B(a,yy+.046f,.271f,.121f,.009f,.008f,t==2?ox:trim,canvas);
                    for(int l=0;l<4;l++)B(a,yy+.018f-.014f*l,.271f,.088f+Sin(l)*.027f,.005f,.007f,dark,canvas);
                    B(a-.023f,yy+.057f,.274f,.061f,.022f,.007f,0xd4b36c,canvas);
                }
            }
            static void Soffit(float w,int i,int id){
                // The light and guide rails are hung from the shop ceiling.
                for(int s=-1;s<=1;s+=2){
                    B(s*(w*.5f-.46f),1.591f,.093f,.083f,2.315f,.151f,0x655b4c,rail);
                    B(s*(w*.5f-.431f),1.591f,.18f,.026f,2.315f,.026f,alu,rail);
                    B(.39f*s,2.74f,-.719f,.02f,.171f,.02f,tar,rail);
                }
                B(0,2.682f,-.719f,1.217f,.073f,.175f,0xa29d84,rail);
                for(int s=-1;s<2;s+=2)Tube(At(-.58f,2.635f,-.719f+.049f*s),At(.58f,2.635f,-.719f+.049f*s),.022f,0xffffde,glow,10);
                B(0,2.417f,-1.456f,w-.91f,.058f,.334f,0x998766,oak);
                if(id!=6&&id!=16&&id!=44)return;
                B(2.037f,1.004f,-1.316f,1.646f,1.206f,.519f,0x77715a,oak);
                for(int m=0;m<3;m++){
                    B(2.037f,1.764f+m*.252f,-1.364f,1.68f,.029f,.395f,0xa5997c,oak);
                    for(int k=0;k<9;k++){
                        float x=1.366f+.169f*k,y=1.784f+m*.252f;
                        int c=(k+m)%4==0?ox:(k+m)%4==1?bisque:(k+m)%4==2?0x264d42:0x8d782c;
                        float ht=.142f+.039f*Sin(k*1.635f+i);
                        Disc(At(x,y+ht*.5f,-1.288f),.065f,ht,c,painted,9);
                        Disc(At(x,y+ht,-1.288f),.066f,.016f,alu,rail,9);
                        Disc(At(x,y+ht*.545f,-1.288f),.0665f,.061f,milk,canvas,9);
                    }
                }
                if(id==6||id==16||id==44){
                    for(int k=0;k<2;k++){
                        float x=-2.518f+.44f*k;
                        B(x,1.408f,-1.103f,.423f,1.919f,.86f,0x59605d,rail);
                        FrontGlass(x,1.613f,-.688f,.361f,1.287f,1,2,alu,0x58736c);
                        B(x+.121f,1.511f,-.51f,.025f,.282f,.068f,china,rail);
                    }
                    B(-1.56f,2.438f,-.214f,1.284f,.054f,.059f,0x67492a,oak);
                    for(int s=-1;s<=1;s+=2)Tube(At(-1.56f+.507f*s,2.389f,-.21f),At(-1.56f+.507f*s,2.878f,-.21f),.009f,tar);
                    B(.117f,.961f,-1.251f,2.92f,1.135f,.651f,0xb2b6a5,squares);
                    B(.117f,1.534f,-1.251f,3.014f,.049f,.716f,ash,rail);
                    for(int m=0;m<2;m++){
                        V p=At(-.837f+m*.652f,1.576f,-1.299f);
                        Disc(p+Y*.163f,.24f,.317f,alu,rail,20);
                        Disc(p+Y*.325f,.251f,.023f,china,rail,20);
                        Disc(p+Y*.349f,.058f,.041f,tar,rail,11);
                        for(int s=-1;s<2;s+=2)B(p.x+.253f*s,p.y+.244f,p.z,.12f,.031f,.089f,tar,rail);
                    }
                }
            }
            static void MotorTrim(int c){
                // Enamel side covers, seat welting, front shield and rear carrier.
                for(int s=-1;s<2;s+=2){
                    V last=At(-.794f,.57f,.119f*s);
                    for(int k=0;k<=14;k++){
                        float t=k/14f,xx=-.81f+t*.792f;
                        float width=.08f+.116f*Pow(Sin(t*PI),.484f);
                        V top=At(xx,.638f-.041f*t+.01f*Sin(5*t),width*s);
                        V belt=top-Y*(.102f+.018f*t)+Z*.016f*s;
                        V basePt=belt-Y*(.125f+.024f*Sin(t*PI))+X*(.07f-.11f*t);
                        if(k>0){
                            V d=top-last;
                            Quad(last,top,belt,belt-d,Tone(c,.881f),painted);
                            Quad(belt-d,belt,basePt,basePt-d,c,painted);
                            Tube(last,top,.009f,tar,rail,6);
                            Tube(belt-d,belt,.006f,alu,rail,6);
                        }
                        last=top;
                    }
                    V a=At(-.595f,.45f,s*.214f);
                    for(int j=0;j<4;j++){
                        V p=a+X*(j*.034f);
                        Edge(p,p+At(.027f,.051f,0),.014f,oily,rail);
                    }
                    Tube(At(-.79f,.29f,s*.152f),At(-.323f,.267f,s*.155f),.069f,tar,rail,12,-1,true);
                    Tube(At(-.788f,.305f,s*.174f),At(-.372f,.286f,s*.181f),.043f,chinasteel,brass,12,-1,true);
                    Tube(At(-.817f,.288f,s*.138f),At(-.752f,.288f,s*.138f),.03f,dark,rail,10,-1,true);
                    for(int n=0;n<6;n++)B(.134f,.278f,(.035f+.021f*n)*s,.305f,.011f,.009f,0x454746,rail);
                    V grip=At(.305f,1.052f,.347f*s);
                    Tube(grip,grip+At(.025f,0,-.109f*s),.035f,0x191e1b,rail,10,-1,true);
                    Tube(grip+At(.021f,0,-.109f*s),grip+At(.065f,-.012f,.005f*s),.009f,alu,rail,8);
                    Pod(grip+At(.065f,-.012f,.005f*s),.012f,.013f,.012f,alu,rail,6);
                    Pod(At(.52f,.992f,.168f*s),.034f,.028f,.045f,0xff921a,painted,9);
                    Pod(At(-.812f,.594f,.134f*s),.044f,.027f,.033f,0xf69626,painted,9);
                    V fork=At(.565f,.276f,s*.079f);
                    Tube(fork,fork-X*.091f+Y*.259f,.037f,0x555a58,rail,10,.024f,true);
                    V disc=At(.566f,.276f,.064f*s);
                    Tube(disc,disc+Z*.013f*s,.104f,chinasteel,rail,18,-1,true);
                    Tube(disc,disc+Z*.031f*s,.038f,alu,rail,10,-1,true);
                    for(int k=0;k<7;k++){
                        V b=disc+At(Sin(tau*k/7)*.077f,Cos(tau*k/7)*.077f,s*.013f);
                        Tube(b,b+Z*.004f*s,.009f,tar,rail,6,-1,true);
                    }
                    Tube(At(-.921f,.708f,.125f*s),At(-.613f,.692f,.192f*s),.014f,alu,rail);
                }
                for(int k=0;k<4;k++){
                    V q=At(-.921f+k*.052f,.708f,-.126f);
                    Tube(q,q+Z*.252f,.009f,alu,rail,7);
                }
                for(int k=0;k<5;k++)B(-.238f,.644f+.031f*k,0,.086f,.009f,.305f,tar,rail);
                B(-.895f,.468f,0,.046f,.12f,.214f,0xcb9a33,rail);
                for(int k=-3;k<=3;k++)B(-.921f,.462f,.023f*k,.008f,.047f,.012f,dark,rail);
            }
            static void Crate(V p,int c){
                B(p.x,p.y+.027f,p.z,.47f,.048f,.48f,c,painted);
                for(int i=0;i<=2;i++){
                    float y=p.y+.07f+.083f*i;
                    for(int s=-1;s<2;s+=2){
                        B(p.x+s*.23f,y,p.z,.021f,.036f,.496f,c,painted);
                        B(p.x,y,p.z+s*.238f,.466f,.036f,.021f,c,painted);
                    }
                }
                for(int s=-1;s<2;s+=2)for(int j=-3;j<=3;j++){
                    float a=j*.076f;
                    B(p.x+s*.23f,p.y+.135f,p.z+a,.023f,.217f,.021f,c,painted);
                    B(p.x+a,p.y+.135f,p.z+s*.238f,.022f,.217f,.024f,c,painted);
                }
                B(p.x+.244f,p.y+.135f,p.z,.012f,.097f,.278f,c,painted);
                Print(61,p+At(.254f,.135f,0),.268f,.071f,X);
            }
            static void KerbTrace(){
                Begin("HF   Rain channel and leaf litter");
                var original=Random.state;Random.InitState(71609);
                for(int s=-1;s<=1;s+=2){
                    for(int k=0;k<16;k++){
                        float z=-11.45f+k*4.037f+.177f*s;
                        V p=At(s*1.949f,G(z)+.008f,z);
                        V along=At(0,-.072f,1);
                        if(k%3==0){
                            Box(p,X*.127f,Y*.007f,along*.279f,0x373735,rail);
                            for(int j=-5;j<=5;j++)Box(p+Y*.009f+along*(j*.048f),X*.128f,Y*.003f,along*.012f,0x7a7160,rail);
                            for(int v=-1;v<=1;v++)Box(p+Y*.012f+X*(.112f*v),X*.009f,Y*.003f,along*.267f,0x746555,rail);
                        }
                        for(int i=0;i<8;i++){
                            float l=R(.038f,.085f);
                            V q=p+along*R(-1.068f,.923f)+X*R(-.363f,.137f);
                            V u=Polar(R(0,tau))*l;
                            V b=V.Cross(u,Y)*R(.26f,.478f);
                            u.y=-u.z*.072f;b.y=-b.z*.072f;
                            int c=Pick(0x8e732d,0x9c713c,0x9b9237,0x746037,0x9a8732);
                            V tip=q+u*.98f+Y*.008f,stem=q-u*.74f+Y*.004f;
                            Face(tip,stem,q+b,c,canvas);
                            Face(stem,tip,q-b,Tone(c,.85f),canvas);
                            Tube(tip,stem-u*.26f,.0011f,0x654428,oak,4);
                        }
                    }
                }
                Random.state=original;Finish();
            }
        }
    }
}
