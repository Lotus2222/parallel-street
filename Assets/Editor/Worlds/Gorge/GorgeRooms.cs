using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            static void Tuft(V p,float size,int n){
                SideWeeds(p,size*1.13f,size);
            }
            static void Debris(V p,float radius,int count){
                for(int j=0;j<count;j++){
                    float angle=R(0,tau),size=R(.024f,.164f);
                    V u=Rad(angle),v=V.Cross(u,Y);
                    V q=p+X*R(-radius,radius)+Z*R(-.325f,.325f);
                    PlainBox(q+Y*size*.156f,u*size*.78f,Y*size*R(.19f,.36f),v*size*.39f,Pick(brickRed,0x925841,stoneGrey,0x796556,dirty),rough);
                }
            }
            // Local x follows the lot, +z points to the street. Both lots pivot at z=0.
            static void InnCourt(){
                Lot("Gorge - Tangren guest house",-1,0,4.12f);
                InnLeft();
                Finish();
                Lot("Gorge - Number 14 alley",1,0,4.82f);
                InnRight();
                Finish();
                Begin("Gorge - covered upper crossing");
                InnBridge();
                Finish();
            }

            static void InnWall(float l,float r,float floor,float top,float front,int c,int tag=limeCoat,float back=-6.98f){
                Slab(new V((l+r)*.5f,(floor+top)*.5f,(back+front)*.5f),r-l,top-floor,front-back,c,tag);
            }
            static void InnBulb(V p,float ceiling){
                Tube(p+Y*.078f,p+Y*(ceiling-p.y),.008f,ink,steel,6);
                Tube(p+Y*.054f,p+Y*.123f,.027f,0x49352a,wood,10,.023f,true);
                Tube(p+Y*.036f,p+Y*.073f,.031f,0xffdaa5,1047,12,.019f,true);
                Tube(p,p+Y*.037f,.057f,0xffdb9c,1047,12,.031f,true);
                Tube(p-Y*.039f,p,.039f,0xffdb9c,1047,12,.057f,true);
                Tube(p-Y*.049f,p-Y*.039f,.008f,0xffdb9c,1047,12,.039f,true);
            }

            // The short face looks into the street. The broad uphill face also
            // has a return on the other side, visible walking back from the bank.
            static void GuestBlade(){
                V p=new V(.96f,2.13f,.94f);
                const int metal=0x60402e;
                Slab(p,.419f,2.413f,.634f,0xffebbb,1047);
                Poster(p+Z*.322f,-X*.404f,Y*2.399f,1);
                for(int s=-1;s<=1;s+=2){
                    Poster(p+X*.214f*s,Z*(s*.631f),Y*2.403f,0);
                    V a=p+Y*(1.215f*s);
                    Slab(a,.465f,.046f,.685f,metal,steel,.008f);
                    Slab(a-Z*.596f,.065f,.049f,.789f,metal,steel);
                    Slab(a-Z*.897f,.169f,.226f,.051f,pipe,steel);
                    Beam(a-Z*.35f,a-Y*.253f*s-Z*.899f,.032f,metal);
                    for(int t=-1;t<=1;t+=2){
                        V stile=p+X*(s*.214f)+Z*(t*.322f);
                        Slab(stile,.026f,2.421f,.026f,metal,steel);
                        for(int j=-1;j<2;j++){
                            V bolt=stile+Y*(j*1.139f);
                            Tube(bolt,bolt+X*.018f*s,.008f,old,steel,7,-1,true);
                        }
                    }
                }
                Wire(p+Y*1.23f-Z*.252f,new V(2.238f,3.558f,.141f),.389f,.009f,ink);
            }

            static void InnLeaf(V hinge,float width,float angle,int c){
                V u=Rad(angle),n=V.Cross(u,Y);
                V centre=hinge+u*(width*.5f);
                foreach(float y in new[]{.104f,.925f,1.915f,2.178f})
                    PlainBox(centre+Y*y,u*(width*.5f-.11f),Y*.055f,n*.037f,c,wood);
                for(int i=0;i<7;i++){
                    V a=hinge+u*(width*(i+.5f)/7);
                    PlainBox(a+Y*1.124f,u*(width*.07f),Y*1.123f,n*.019f,Tone(c,R(.87f,1.08f)),wood);
                }
                for(int s=-1;s<=1;s+=2){
                    V a=centre+u*(s*(width*.5f-.057f));
                    PlainBox(a+Y*1.124f,u*.054f,Y*1.121f,n*.039f,c,wood);
                    V latch=hinge+u*(width-.105f)+Y*1.038f+n*(.047f*s);
                    Tube(latch-Y*.069f,latch+Y*.073f,.016f,pipe,steel,7,-1,true);
                    Ring(latch-Y*.053f+n*(.019f*s),u*.034f,Y*.046f,.006f,rust,steel,10);
                }
            }

            // Stone steps rise beyond the door to a dog-leg. The landing and
            // neighbouring walls remain visible through the gap between the leaves.
            static void InnStair(float x,float floor,float front,float width){
                float half=width*.5f;
                InnWall(x-half,x+half,floor-.82f,floor,front,0x675e4f,step);
                InnWall(x-half,x+half,floor,3.98f,-6.03f,0x26211a,1045);
                for(int s=-1;s<=1;s+=2){
                    float edge=x+half*s;
                    Slab(new V(edge,floor+.573f,-2.743f),.043f,1.147f,6.07f,0x383c28,dado);
                    Slab(new V(edge,floor+1.169f,-2.743f),.053f,.036f,6.07f,frame,wood);
                    Slab(new V(edge,floor+1.149f,front-.478f),.114f,2.301f,.179f,frame,wood);
                }
                for(int i=0;i<11;i++){
                    V p=new V(x,floor+.151f*(i+.5f),-1.905f-i*.279f);
                    Slab(p,width-.04f,.154f,.286f,0x51493b,step,.009f);
                    Slab(p+Y*.048f+Z*.146f,width-.062f,.029f,.029f,0x756647,rough);
                    if(i%5==0)Tube(p+X*(half-.123f),p+X*(half-.123f)+Y*.951f,.022f,pipe,steel,7);
                }
                Beam(new V(x+half-.123f,floor+.954f,-1.779f),new V(x+half-.123f,floor+2.583f,-4.818f),.061f,0x553624,wood);
                InnWall(x-half,x+half,floor,1.661f+floor,-4.695f,0x483e2f,step);
                Slab(new V(x,floor+2.308f,front-.478f),width+.114f,.112f,.174f,frame,wood);
            }

            static void InnLeft(){
                // The downhill kitchen, reception and uphill wall sit on separate foundations.
                InnWall(-9,-3.46f,-1.4f,-.169f,.528f,0x766652,1041);
                InnWall(-9,-3.46f,-.169f,3.59f,.298f,0x725d39);
                // The stair owns the whole strip under the door. No stone plinth
                // continues through the landing or into the interior.
                InnWall(-3.46f,-2.31f,-.93f,.385f,.475f,0x6b5b44,1041);
                InnWall(.11f,3.78f,-.93f,.385f,.475f,0x6b5b44,1041);
                InnWall(-3.46f,-2.31f,.385f,3.58f,.135f,0x887040);
                InnWall(.11f,3.78f,.385f,3.58f,.03f,0xab8c55);
                InnWall(3.78f,9.8f,-.21f,.842f,.232f,0x6c5a43,1041);
                InnWall(3.78f,9.8f,.842f,3.58f,-.229f,0x875e3a);
                InnWall(-2.31f,.11f,2.793f,3.581f,.128f,0x765330,limeCoat,-.242f);
                InnStair(-1.1f,.385f,.475f,2.42f);
                Slab(new V(-1.1f,.397f,.103f),2.367f,.054f,.197f,0x886f52,step,.013f);
                InnLeaf(new V(.032f,.389f,-.059f),1.071f,PI+.38f,0x5c3922);
                InnLeaf(new V(-2.234f,.389f,-.041f),1.063f,-1.46f,0x50371f);
                InnBulb(new V(-1.12f,2.35f,-.76f),3.565f);
                GuestBlade();
                PipeDrop(2.4f,9.3f,.388f,0xaf9e73,.172f);
                PipeDrop(-3.541f,6.1f,-.166f,0x645338,.431f);
                for(int i=0;i<3;i++)
                    Slab(new V(-1.133f,.294f-.146f*i,.609f+.267f*i),2.861f,.175f,.268f,0x9e8c68,step,.018f);
                PaneFrame(new V(-6.25f,1.422f,.326f),3.19f,1.513f,0x563f29,5,true);
                Canopy(new V(-6.39f,2.59f,.333f),3.488f,.96f,0x71644f);
                PaneFrame(new V(6.69f,2.115f,-.201f),3.72f,1.61f,0x473a26,6,true);
                SunBlind(new V(6.72f,3.22f,-.19f),4.26f,1.396f,0x64583d);
                Notice(new V(3.08f,2.019f,.039f));
                Cooler(new V(-4.131f,2.167f,.631f));
                InnWall(-9,9.8f,3.58f,3.837f,1.351f,0x554938,rough);
                InnWall(-9,9.8f,3.837f,12.78f,.63f,0xa18559);
                for(int i=0;i<23;i++){
                    V a=new V(-8.71f+i*.811f,3.494f,.429f);
                    Slab(a,.109f,.193f,2.128f,0x453222,wood);
                    if(i%3==0&&i!=12)Beam(a+Z*.746f-Y*.095f,a-Z*.694f-Y*.762f,.107f,0x4c3420,wood);
                }
                InnGuestGallery();
            }
            static void InnRight(){
                InnWall(-10.6f,-5.99f,-.11f,.844f,1.02f,0x635236,1041);
                InnWall(-10.6f,-5.99f,.844f,3.99f,.782f,0x684b33,redBrick);
                PaneFrame(new V(-8.369f,2.46f,.801f),2.66f,1.453f,0x463829,4,true);
                Canopy(new V(-8.329f,3.502f,.793f),3.721f,.973f,0x62654e);
                InnWall(-3.07f,2.883f,-.831f,.344f,.864f,0x72624b,1041);
                InnWall(-3.07f,2.883f,.344f,3.99f,.492f,0x988869);
                PaneFrame(new V(-.188f,1.962f,.514f),3.039f,1.443f,0x4d5038,4,true);
                PipeDrop(2.577f,6.013f,.344f,0x665941,.641f);
                SunBlind(new V(-.16f,3.177f,.524f),3.69f,1.153f,0x5c6154);
                InnWall(-5.99f,-3.07f,3.179f,3.99f,.464f,0x473629,limeCoat,-.178f);
                InnStair(-4.53f,.534f,.823f,2.92f);
                InnBulb(new V(-4.55f,2.73f,.39f),3.17f);
                Wire(new V(-5.99f,3.063f,-1.451f),new V(-3.07f,2.978f,-1.451f),.14f,.012f,pipe);
                BalconyWash(new V(-4.53f,2.889f,-1.451f),2.663f);
                InnWall(2.883f,3.619f,-1.47f,-.079f,.942f,0x655942,1041);
                InnWall(5.747f,10,-1.47f,-.079f,.942f,0x655942,1041);
                InnWall(2.883f,3.619f,-.079f,3.99f,.665f,0x9d8661);
                InnWall(5.747f,10,-.079f,3.99f,.346f,0x8b815f);
                InnWall(3.619f,5.747f,2.648f,3.99f,.559f,0x745c39,limeCoat,.138f);
                InnStair(4.683f,-.079f,.942f,2.128f);
                InnLeaf(new V(3.696f,-.071f,.43f),.977f,-1.17f,0x4e582b);
                InnLeaf(new V(5.676f,-.071f,.43f),.971f,PI+.32f,0x46562a);
                InnBulb(new V(4.55f,2.35f,-.3f),3.98f);
                Canopy(new V(4.706f,2.836f,.56f),3.477f,.87f,0x676444);
                PaneFrame(new V(7.989f,1.662f,.377f),2.54f,1.638f,0x314337,4,true);
                V post=new V(3.26f,1.85f,.697f);
                Slab(post,.59f,.436f,.064f,0x254e72,paint,.015f);
                Slab(post+Z*.035f,.552f,.406f,.011f,cream,paint);
                Slab(post+Z*.044f,.528f,.382f,.009f,0x244e75,paint);
                Number14(post.x,post.y,.759f,.284f,cream,paint);
                for(int s=-1;s<=1;s+=2)Tube(post+X*s*.233f+Z*.048f,post+X*s*.233f+Z*.062f,.011f,dirty,steel,8,-1,true);
                Notice(new V(6.29f,1.631f,.356f));
                InnWall(-10.6f,10,3.99f,4.174f,1.226f,0x675748,rough);
                InnWall(-10.6f,10,4.174f,14.892f,.654f,0x887f69);
                InnHousehold();
            }
            static void InnBridge(){
                // A short gallery between the first-floor landings. The open sides
                // admit light between the eaves, above a clear 5.55 m water view.
                V p=new V(.11f,5.933f,6.61f);
                Slab(p,7.779f,.198f,1.946f,0x493726,wood);
                for(int i=-7;i<=7;i++){
                    V q=p+X*(i*.513f);
                    Slab(q-Y*.142f,.084f,.139f,2.126f,0x4f3a28,wood);
                    Slab(q+Y*2.479f,.077f,.096f,2.514f,0x4d3926,wood);
                }
                for(int s=-1;s<=1;s+=2){
                    V e=p+Z*(s*.91f);
                    Slab(e-Y*.198f,7.89f,.327f,.167f,0x533d2d,wood);
                    Slab(e+Y*2.359f,7.926f,.2f,.155f,0x533d2d,wood);
                    Slab(e+Y*1.033f,7.59f,.068f,.097f,0x58412d,wood);
                    Slab(e+Y*.219f,7.59f,.087f,.078f,0x53412f,wood);
                    for(int i=-16;i<=16;i++){
                        V t=e+X*(i*.229f);
                        if(i%6==0){
                            Slab(t+Y*1.179f,.127f,2.322f,.129f,0x473524,wood);
                            for(int b=-1;b<=1;b+=2)
                                Beam(t+Y*1.781f,t+X*(b*.521f)+Y*2.295f,.091f,0x493625,wood);
                        }else Slab(t+Y*.607f,.032f,.798f,.04f,0x374036,wood);
                    }
                    V fall=Z*.707f-Y*(s*.169f);
                    PlainBox(p+Y*2.697f+Z*(s*.698f),X*3.951f,Y*.058f,fall,0x41443a,roof);
                    Slab(p+Y*2.519f+Z*(s*1.418f),7.894f,.112f,.08f,0x39332c,wood);
                }
                Tube(p-X*3.875f+Y*2.876f,p+X*3.875f+Y*2.876f,.093f,0x4a4a3f,rough,10,-1,true);
                for(int i=0;i<4;i++)
                    Wire(p-X*3.8f+Z*(.59f+i*.094f)-Y*.16f,p+X*3.86f+Z*(.697f+i*.061f)-Y*.183f,.447f+.043f*i,.012f,ink);
                Wash(p-X*2.26f-Z*.978f+Y*1.063f,X,.476f,.77f,0x927357,false);
                Wash(p-X*1.65f-Z*.978f+Y*1.069f,X,.618f,.88f,0x47493b,false);
            }
            static void InnGuestGallery(){
                // Shared timber verandas on the river side. Some were later
                // enclosed by their tenants with mismatched leaves and panels.
                foreach(float y in new[]{3.84f,6.831f,9.81f}){
                    bool near=y<5;
                    const float edge=1.789f;
                    Slab(new V(-1.938f,y-.088f,1.205f),14.036f,.163f,1.266f,0x50432e,wood);
                    Slab(new V(-1.938f,y-.128f,edge),14.193f,.245f,.123f,0x4a3526,wood);
                    float[] split={-8.79f,-5.75f,-2.273f,.883f,2.883f,5.026f};
                    for(int i=0;i<split.Length;i++){
                        V a=new V(split[i],y,edge);
                        Slab(a+Y*1.478f,.128f,2.99f,.141f,0x54442f,wood);
                        Slab(a+Y*.156f,.169f,.311f,.175f,0x50483d,rough);
                        Slab(a+Y*2.712f,.263f,.125f,.211f,0x473421,wood);
                        if(i==0)continue;
                        float width=split[i]-split[i-1];
                        V b=a-X*(width*.5f);
                        V win=b-Z*1.116f+Y*1.498f;
                        bool enclosed=i==4||i==5&&y>7||i==2&&y>9;
                        int shade=enclosed?0x74613f:0x463728;
                        if(enclosed){
                            Slab(b-Z*.12f+Y*1.431f,width-.107f,2.856f,.136f,0x6c573b,wood);
                            win+=Z*1.071f;
                            for(int j=1;j<7;j++)
                                Slab(b+X*(width*(j/7f-.5f))+Y*.411f-Z*.036f,.046f,.822f,.047f,frame,wood);
                        }else{
                            Slab(b+Y*.946f,width,.082f,.092f,shade,wood);
                            Slab(b+Y*.193f,width,.077f,.073f,shade,wood);
                            int n=CeilToInt(width/.182f);
                            for(int j=1;j<n;j++){
                                V r=b+X*(width*(j/(float)n-.5f));
                                Slab(r+Y*.586f,.046f,.753f,.046f,0x4b3d2f,wood);
                                if(near)Slab(r+Y*.745f,.073f,.136f,.064f,0x5c4b32,wood);
                            }
                        }
                        PaneFrame(win,width-.496f,1.396f,shade,4,false,true,(i==2||i==4)&&y<9);
                        if((i==2||i==4)&&y<9)
                            OpenCasement(win,width-.496f,1.396f,shade,4);
                        if(!enclosed&&((near&&i==2)||(!near&&i==3))){
                            Tube(b-X*(width*.49f)+Y*2.348f+Z*.076f,b+X*(width*.49f)+Y*2.348f+Z*.076f,.015f,frame,wood,8);
                            BalconyWash(b+Y*2.347f+Z*.076f,width-.374f);
                        }
                    }
                    PaneFrame(new V(7.44f,y+1.48f,.685f),2.77f,1.414f,0x483d2c,4,near);
                    if(y<9)Canopy(new V(7.418f,y+2.318f,.654f),3.372f,1.441f,0x695c45);
                }
                // The two upturned ends lift outside the double purlins.
                Slab(new V(.4f,12.705f,1.27f),19.034f,.239f,1.782f,0x493222,wood);
                for(int i=0;i<49;i++){
                    float x=-9.12f+i*.395f;
                    float lift=.63f*Pow(Abs((x-.4f)/9.59f),10);
                    V e=new V(x,12.806f+lift,2.575f),f=new V(x,13.973f,-2.383f);
                    V d=f-e;
                    PlainBox((f+e)*.5f,X*.1975f,Y*.068f,-d*.5f,0x504d43,roof);
                    Tube(e+Y*.077f,f+Y*.077f,.049f,0x3f3c32,rough,7,-1,true);
                    Beam(e-Y*.126f,e+Y*.281f-Z*1.995f,.081f,0x402f1f,wood);
                }
                PipeDrop(5.492f,12.68f,3.634f,0x5c5947,.778f);
                // Power sockets, the inn's meter and a diagonal supply casting
                // across the bare ochre entrance wall behind the light box.
                Slab(new V(1.877f,2.738f,.129f),.373f,.461f,.162f,0x68624d,paint,.014f);
                Slab(new V(1.877f,2.814f,.212f),.252f,.143f,.019f,0x171c17,paneGlass);
                Tube(new V(1.906f,2.968f,.104f),new V(1.906f,3.794f,.104f),.023f,pipe,steel,8);
                Wire(new V(4.81f,3.579f,.046f),new V(1.727f,2.712f,.158f),.257f,.014f,ink);
                Wire(new V(1.714f,2.519f,.144f),new V(-3.541f,3.135f,.41f),.239f,.009f,ink);
                Wire(new V(-3.54f,3.02f,.423f),new V(-8.569f,2.837f,.302f),.278f,.016f,ink);
                for(int i=0;i<3;i++){
                    V a=new V(-3.037f+i*.214f,1.861f,.191f);
                    Slab(a,.197f,.271f,.119f,0x716649,paint,.016f);
                    Slab(a+Z*.063f+Y*.055f,.125f,.084f,.016f,0x272522,paneGlass);
                    Wire(a+Y*.12f,a+X*.267f+Y*1.618f,.086f,.012f,ink,10);
                }
            }
            static void InnHousehold(){
                // A later brick addition has closed one bay of the concrete
                // stairwell, leaving a damp slot down to the laundry passage.
                InnWall(-10.57f,-6.031f,4.174f,13.653f,1.374f,0x76523a,redBrick,.63f);
                InnWall(2.476f,6.213f,4.174f,14.03f,1.156f,0x998966,chinaTile,.611f);
                for(int k=0;k<4;k++){
                    float y=4.177f+k*2.677f;
                    PaneFrame(new V(4.381f,y+1.233f,1.167f),2.291f,1.27f,0x545944,3,k==0);
                    if(k>0)SunBlind(new V(4.327f,y+2.039f,1.163f),2.806f,.933f,k==1?0x526577:0x747667);
                    PaneFrame(new V(8.284f,y+1.41f,.698f),2.448f,1.419f,0x574433,4,false,true,k==1||k==3);
                    if(k==1||k==3)OpenCasement(new V(8.284f,y+1.41f,.698f),2.448f,1.419f,0x574433,4);
                    if(k<3){
                        PaneFrame(new V(-8.27f,y+1.269f,1.405f),2.633f,1.38f,0x465742,4,false,true,true);
                        OpenCasement(new V(-8.27f,y+1.269f,1.405f),2.633f,1.38f,0x465742,4);
                    }
                    V p=new V(-1.783f,y,1.227f);
                    Slab(p-Y*.067f,8.414f,.156f,1.398f,0x776044,rough);
                    Slab(p+Z*.643f+Y*.356f,8.492f,.762f,.166f,0x8a7961,chinaTile);
                    Slab(p+Z*.655f+Y*.789f,8.542f,.108f,.242f,0x645843,rough);
                    for(int i=-1;i<=1;i++){
                        V b=p+X*(i*2.741f);
                        PaneFrame(b-Z*.536f+Y*1.236f,1.945f,1.454f,0x474535,3);
                        Slab(b+X*1.329f+Z*.638f+Y*1.698f,.093f,1.973f,.092f,0x655739,wood);
                        Slab(b+Y*2.35f+Z*.72f,2.756f,.053f,.052f,0x514632,wood);
                        if((i+k)%3==0)BalconyWash(b+Y*2.337f+Z*.72f,2.13f);
                        else if(i==1&&k<3)Cooler(b+Y*1.197f+Z*.915f,false);
                        if(k<2&&i<=0)SunBlind(b+Y*2.543f+Z*.679f,2.68f,1.098f,0x595d51);
                    }
                }
                Slab(new V(-.298f,14.997f,.568f),20.97f,.273f,3.28f,0x60513e,rough);
                PipeDrop(6.511f,14.822f,-.08f,0x635643,.786f);
                Cooler(new V(8.242f,3.153f,.706f));
                Wire(new V(8.669f,3.201f,.818f),new V(5.118f,3.841f,.612f),.751f,.017f,ink);
                for(int i=0;i<4;i++){
                    V a=new V(5.85f+i*.056f,3.975f,.668f);
                    V b=new V(5.94f+i*.054f,2.517f,.574f);
                    Tube(a,b,.014f,i==0?old:ink,steel,6);
                    Wire(b,new V(6.511f,2.4f,.778f),.167f+i*.03f,.01f,ink);
                }
                Tube(new V(3.634f,2.434f,.471f),new V(5.726f,2.434f,.471f),.017f,frame,wood);
                for(int i=0;i<3;i++){
                    V q=new V(7.169f+i*.41f,-.068f,.725f);
                    Tube(q,q+Y*.272f,.118f,i==1?0x624329:0x8e5636,rough,13,.179f,true);
                    Tube(q+Y*.266f,q+Y*.302f,.187f,0x73412c,rough,14,-1,true);
                    Tube(q+Y*.302f,q+Y*.306f,.168f,0x362b1d,rough,14,-1,true);
                    Tuft(q+Y*.305f,i==0?.527f:.384f,12);
                }
                // Another line of clothes, receding into the unmanned stair.
                Tube(new V(3.62f,3.036f,-3.517f),new V(5.74f,3.036f,-3.517f),.018f,pipe,steel);
                Wash(new V(4.003f,3.036f,-3.516f),X,.43f,.694f,0x866048,false);
                Wash(new V(4.578f,3.036f,-3.516f),X,.397f,.827f,0x6c6955,true);
            }
        }
    }
}
