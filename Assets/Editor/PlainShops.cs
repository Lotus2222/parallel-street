using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        const int redTube=973,satin=974,galvanized=975;

        static void PnBank(){
            Begin("PN Times Bank",-5.35f,G(-2),-2,90);
            const int stone=0xaaa699,frame=0x454344,cream=0xdad4c3,red=0x9f1825,neon=0xff4f44;
            // Split the podium so the two street doors open visually onto real rooms.
            B(0,7.195f,-5.54f,15.96f,8.09f,11.08f,stone,Mason);
            B(0,1.075f,-7.89f,15.96f,4.15f,6.38f,stone,Mason);
            B(0,1.075f,-2.35f,5.18f,4.15f,4.7f,stone,Mason);
            B(0,.027f,.054f,5.15f,1.035f,.161f,0x53555a,Mason);
            for(int s=-1;s<=1;s+=2)B(s*7.654f,1.075f,-2.35f,.652f,4.15f,4.7f,stone,Mason);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<3;j++)for(int f=0;f<3;f++){
                    float y=2.244f+f*3.201f,z=-1.87f-3.52f*j;
                    B(8*s,y,z,.071f,1.845f,2.405f,0x323844,Glass);
                    for(int i=-1;i<=1;i++)B(8.063f*s,y,z+1.2f*i,.093f,1.918f,.064f,frame,Steel);
                    B(8.065f*s,y+.412f,z,.088f,.053f,2.439f,frame,Steel);
                    B(8.106f*s,y-.924f,z,.34f,.119f,2.69f,stone,Mason);
                }
                B(7.97f*s,6.715f,-5.43f,.25f,1.15f,11.14f,0x52433d,Steel);
                B(7.97f*s,6.14f,-5.43f,.28f,.047f,11.14f,stone,Mason);
                B(7.97f*s,7.29f,-5.43f,.28f,.056f,11.14f,stone,Mason);
            }
            B(0,11.106f,-5.421f,16.254f,.176f,11.41f,0x958d84,Mason);
            B(0,11.264f,-5.412f,16.43f,.143f,11.54f,pnCream,Mason);
            B(-3.16f,12.002f,-2.96f,4.59f,1.57f,3.2f,stone,Mason);
            B(-3.16f,12.81f,-2.96f,4.86f,.123f,3.51f,pnCream,Mason);
            for(int j=0;j<6;j++)B(-3.1f,11.74f+j*.112f,-1.329f,2.664f,.067f,.102f,pnShale,Steel);
            for(int j=0;j<6;j++){
                float x=(j-2.5f)*2.554f;
                PnWindow(x,8.968f,.097f,2.08f,2.312f,2,frame);
                B(x,7.78f,.082f,2.293f,.106f,.246f,stone,Mason);
                B(x,10.207f,.118f,2.224f,.13f,.276f,cream,Mason);
                for(int i=0;i<6;i++)B(x,7.88f+i*.119f,.278f,2.074f,.021f,.028f,pnShale,Steel);
                for(int s=-1;s<=1;s+=2)B(x+s*1.024f,8.187f,.228f,.031f,.683f,.149f,pnIron,Steel);
            }
            B(0,7.56f,.187f,16.076f,.152f,.512f,cream,Mason);
            B(0,7.381f,.151f,16.04f,.174f,.464f,stone,Mason);

            // The brushed metal wraps separate rings with open shadow joints.
            for(int i=0;i<=3;i++){
                float x=(i-1.5f)*5.04f;
                if(i==0||i==3){
                    for(int j=0;j<12;j++)B(x,5.764f-.531f*j,.227f,.819f,.524f,.514f,stone,Mason);
                    B(x,.117f,.226f,.838f,1.157f,.557f,0x6a6967,Mason);
                }else{
                    V foot=new V(x,-.26f,.225f);
                    Tube(foot,foot+Y*6.54f,.313f,pnJoint,Steel,32);
                    for(int j=0;j<8;j++){
                        V a=foot+Y*(.817f*j);
                        Tube(a,a+.804f*Y,.326f,j==0?0x82827d:0xb2b1a9,satin,32,-1,true);
                    }
                }
            }
            void LightsOff(float x,float floor,float top,bool blinds){
                float h=top-floor,cy=(floor+top)*.5f,w=4.64f;
                V o=new V(x,cy,.087f),u=X*(w*.5f),v=Y*(h*.5f);
                Quad(o-u-v,o+u-v,o+u+v,o-u+v,blinds?0x323e41:0x394448,3,Z);
                // Opaque privacy film on the street panes, horizontal sun louvres above.
                if(blinds){
                    for(int j=1;j<22;j++){
                        float y=floor+j*h/22;
                        B(x,y,.154f,w,.019f,.067f,j%3==1?0x705e51:0x635f55,Steel);
                    }
                }else{
                    for(int j=0;j<5;j++){
                        float y=floor+(j+.5f)*h/5;
                        for(int q=0;q<4;q++)
                            B(x,y+(q-1.5f)*.106f,.106f,w,.088f,.021f,q==3?0x667378:0x798285,Glass);
                        B(x,y+h*.1f,.156f,w,.048f,.085f,0xabb4b6,satin);
                    }
                    B(x,floor+1.014f,.178f,w,.114f,.026f,0x303337,Steel);
                    for(int j=-2;j<=2;j++)
                        Letter("时代银行",new V(x+j*.915f,floor+1.013f,.197f),Z,.321f,.081f,0xd7c095);
                }
                int finish=blinds?Steel:satin,col=blinds?frame:0xb0b7b7;
                for(int q=-2;q<=2;q++)B(x+q*w*.25f,cy,.212f,q==0?.107f:.077f,h,.149f,col,finish);
                for(int s=-1;s<=1;s+=2)B(x,cy+s*h*.5f,.222f,w,.086f,.158f,col,finish);
                if(blinds)B(x,top-.66f,.208f,w,.058f,.138f,frame,Steel);
                else B(x,floor-.059f,.22f,w+.06f,.11f,.431f,stone,Mason);
            }
            for(int j=-1;j<=1;j++)LightsOff(5.04f*j,3.675f,6.169f,true);
            LightsOff(0,.607f,2.996f,false);
            BankInterior();

            // Glass doors, matching security strips, branch hours and door pulls.
            PnStairs(5.04f,.824f,4.44f,1.651f,4,.145f);
            PnStairs(0,.438f,5.147f,.634f,2,.134f);
            PnStairs(-5.04f,.159f,4.608f,.986f,3,.174f);
            for(int s=-1;s<=1;s+=2){
                float x=5.04f+s*1.743f;
                for(int i=0;i<4;i++){
                    V a=new V(x,.829f-i*.145f,.365f+i*.409f);
                    Tube(a,a+Y*.858f,.025f,pnChrome,satin,10);
                    Tube(a,a+Y*.067f,.069f,frame,Steel,10,-1,true);
                }
                for(int j=0;j<3;j++){
                    V a=new V(x,1.685f-j*.257f,.365f);
                    Tube(a,a+Z*1.227f-Y*.435f,j==0?.035f:.016f,pnChrome,satin,12,-1,true);
                }
            }
            B(3.475f,2.645f,.298f,.608f,.604f,.05f,red,Steel);
            Letter("工会驿站",new V(3.475f,2.593f,.331f),Z,.526f,.129f,cream);
            for(int i=0;i<4;i++){
                float y=2.223f-i*.22f;
                B(2.52f,y,.56f,.397f,.207f,.045f,i%2==0?cream:i==1?red:pnTeal,Steel);
                Letter(new[]{"营业时间","9时 17时","存款保险","时代银行"}[i],new V(2.52f,y,.592f),Z,.348f,.077f,i%2==0?pnJoint:cream);
            }

            // Canopy soffit seams, recessed downlights and two swivel cameras.
            B(0,3.367f,.163f,15.982f,.664f,.394f,pnJoint,Steel);
            for(int i=0;i<20;i++)B(-7.6f+.8f*i,3.314f,.362f,.792f,.532f,.27f,cream,Mason);
            B(0,3.522f,.518f,16.016f,.124f,1.112f,frame,Steel);
            for(int i=0;i<10;i++){
                V q=new V(-7.2f+1.6f*i,3.417f,.78f);
                B(q.x,3.447f,.613f,1.586f,.044f,.842f,0xbfbfba,satin);
                Tube(q,q-Y*.017f,.092f,pnIron,Steel,12,-1,true);
                Tube(q-.017f*Y,q-.031f*Y,.065f,pnWhite,WhiteLight,12,-1,true);
            }
            for(int s=-1;s<=1;s+=2){
                V q=new V(7.613f*s,3.381f,.878f);
                Tube(q,q-Y*.093f,.102f,stone,Steel,12,-1,true);
                Tube(q-Y*.087f,q-Y*.172f,.086f,pnJoint,Glass,12,.043f,true);
            }
            // Dark, raised channel letters. A fine red line runs under the sign.
            B(0,6.715f,.373f,16.017f,1.15f,.746f,0x362124,Steel);
            for(int i=0;i<10;i++)B(-7.2f+1.6f*i,6.715f,.74f,1.596f,1.144f,.04f,0x583436,Steel);
            B(0,7.306f,.425f,16.069f,.052f,.837f,0x463839,Steel);
            B(0,6.138f,.412f,16.068f,.06f,.838f,0x563235,Steel);
            B(0,6.166f,.813f,15.986f,.028f,.067f,neon,redTube);
            Letter("时代银行",new V(3.042f,6.714f,.773f),Z,4.406f,.834f,neon,1005);
            Letter("BANK OF TIMES",new V(-2.91f,6.677f,.772f),Z,6.62f,.489f,neon,1002);
            V logo=new V(6.107f,6.724f,.811f);
            for(int i=0;i<48;i++){
                float a=PI*i/24,b=PI*(i+1)/24;
                Tube(logo+.363f*(X*Cos(a)+Y*Sin(a)),logo+.363f*(X*Cos(b)+Y*Sin(b)),.042f,neon,redTube,8);
            }
            foreach(int s in new[]{1,-1}){
                V a=logo+Y*(s*.184f);
                Edge(a-X*.194f,a+X*.194f,.052f,neon,redTube);
                Edge(a-X*.179f,logo,.052f,neon,redTube);
                Edge(a+X*.179f,logo,.052f,neon,redTube);
            }
            Finish();
            var facade=mat;
            try {
                mat=Surface("PlainPane");
                Begin("PN Entrance glazing",-5.35f,G(-2),-2,90);
                foreach(int s in new[]{1,-1}){
                    float floor=s>0?.824f:.159f;
                    float top=s>0?3.012f:2.641f;
                    V origin=new V(s*5.04f,floor,.219f),u=X*1.106f,v=Y*(top-floor);
                    for(int j=-2;j<2;j++){
                        V a=origin+u*j;
                        Quad(a,a+u,a+u+v,a+v,0xffffff,976,Z);
                    }
                }
                Finish(false);
            }finally{mat=facade;}
        }
        static void PnHardware(){
            var saved=Random.state;
            Random.InitState(13577);
            Begin("PN Hardware",-5.08f,G(10.5f),10.5f,90);
            const int plaster=0xb2a491,painted=0x104337,tea=0x1c4239,rust=0x6b4330,dust=0xd1c1a5;
            B(0,3.021f,-3.893f,8.893f,7.626f,7.786f,plaster,Tile);
            B(0,6.837f,-3.829f,9.014f,.163f,8.067f,0x88786a,Mason);
            B(0,6.954f,-3.829f,9.083f,.101f,8.236f,pnShale,Mason);
            for(int i=-1;i<=1;i++){
                float x=i*2.742f;
                PnWindow(x,5.511f,.087f,2.127f,1.681f,i==0?3:2,i>0?0x786047:pnChrome,false,true);
                B(x,4.658f,.113f,2.307f,.119f,.34f,0x756e5b,Mason);
                B(x,6.402f,.147f,2.374f,.092f,.65f,pnShale,Steel);
                for(int j=-1;j<=1;j+=2){
                    V a=new V(x+.906f*j,6.378f,.418f);
                    Edge(a,a+Y*.317f-Z*.364f,.027f,pnIron,Steel);
                }
            }
            for(int i=0;i<=18;i++){
                float x=-4.215f+i*.468f;
                Edge(new V(x,4.237f,.093f),new V(x,4.237f,.74f),.05f,i%3==0?pnIron:rust,Steel);
                B(x,4.583f,.721f,.029f,.734f,.028f,i%4==0?rust:pnIron,Steel);
                if(i%2==0)Edge(new V(x,4.212f,.704f),new V(x,4.939f,.077f),.032f,rust,Steel);
            }
            B(0,4.968f,.714f,8.565f,.054f,.046f,pnIron,Steel);
            B(0,4.57f,.715f,8.556f,.024f,.025f,rust,Steel);
            for(int i=0;i<4;i++){
                V a=new V(4.334f,5.079f+i*.174f,.475f);
                V mid=a-X*4.436f-Y*.277f-Z*.076f;
                PnCable(a,mid,.214f+.064f*i,.012f);
                PnCable(mid,a-X*8.72f,.407f-.04f*i,.016f);
            }
            Tube(new V(-4.29f,-.37f,.128f),new V(-4.29f,6.845f,.128f),.062f,0x988267,Steel,10);
            for(int i=0;i<6;i++)B(-4.288f,.091f+i*1.231f,.112f,.169f,.063f,.204f,pnIron,Steel);

            // Stamped interlocking galvanized slats. The folded hem is visible close up.
            void Shutter(float x,float w,float bottom,int count,int color,bool main){
                float top=2.895f,h=top-bottom,cy=(top+bottom)*.5f;
                PnStairs(x,bottom,w+.286f,.664f,2,.171f);
                B(x,cy,.037f,w+.161f,h,.106f,0x252520,Steel);
                for(int i=0;i<count;i++){
                    float y=bottom+i*h/count;
                    int tint=Tone(color,R(.898f,1.037f)*(1-.28f*Pow(i/(float)count,8)));
                    V t=new V(x,y,.165f),u=X*(w*.5f),v=Y*h/count;
                    V a=t-Z*.019f,b=t+v*.124f+Z*.009f,c=t+v*.217f,d=t+v*.861f,e=t+v-Z*.019f;
                    Quad(a-u,a+u,b+u,b-u,Tone(tint,.64f),galvanized);
                    Quad(b-u,b+u,c+u,c-u,Tone(tint,1.1f),galvanized);
                    Quad(c-u,c+u,d+u,d-u,tint,galvanized);
                    Quad(d-u,d+u,e+u,e-u,Tone(tint,.82f),galvanized);
                    for(int j=0;j<2;j++){
                        float at=x+R(-.45f,.45f)*w;
                        V p=t+X*(at-x)+v*R(.28f,.79f)+Z*.003f;
                        V cut=X*R(.017f,.144f)+Y*R(-.008f,.008f);
                        Face(p-cut,p+cut,p+Y*R(.003f,.012f),i%2==0?rust:0xa69e8e,Steel);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    float q=x+s*.5f*w;
                    B(q,cy,.143f,.102f,h,.189f,0x484c4a,Steel);
                    B(q+s*.031f,cy,.238f,.047f,h,.037f,0x757776,Steel);
                    for(int i=0;i<5;i++){
                        V nut=new V(q+s*.031f,bottom+.209f+i*.487f,.257f);
                        Tube(nut,nut+Z*.012f,.014f,rust,Steel,6,-1,true);
                    }
                    B(q-s*.246f,bottom+.062f,.222f,.196f,.093f,.092f,0x494742,Steel);
                    V a=new V(q-s*.236f,bottom+.134f,.264f);
                    PnLoop(a,.034f*X,.058f*Y,.009f,0x393935,12);
                    B(a.x,a.y-.075f,a.z,.087f,.073f,.065f,0x887243,Steel);
                }
                B(x,bottom+.058f,.164f,w,.097f,.096f,0x565b57,Steel);
                for(int i=-1;i<=1;i+=2){
                    V p=new V(x+w*.259f*i,bottom+.311f,.191f);
                    for(int s=-1;s<=1;s+=2)B(p.x+s*.086f,p.y,p.z,.027f,.052f,.091f,pnIron,Steel);
                    Tube(p-X*.091f+Z*.044f,p+X*.091f+Z*.044f,.015f,pnIron,Steel,8,-1,true);
                }
                B(x,2.895f,.173f,w+.127f,.201f,.491f,0x575450,Steel);
                B(x,2.799f,.416f,w+.161f,.032f,.107f,rust,Steel);
                // There are only fragments of old locksmiths' and drain fitters' phone numbers left.
                string[] ads={"疏通 5236 11","开锁 528 57","修卷帘门 8816","通下水 531 89","换锁 6988","打孔 56 76","修水管 6886"};
                for(int i=0;i<count-6;i++){
                    float f=i/(float)count;
                    if(R()<f*.4f+.07f)continue;
                    float wAd=R(.453f,.835f),dx=(w-wAd-.152f)*(.465f-R()*.93f);
                    if(main&&Abs(dx)<.409f+wAd*.5f&&i>9)dx=Sign(dx)*(.504f+wAd*.5f);
                    V p=new V(x+dx,bottom+(i+2.55f)*h/count,.177f);
                    V a=X*(.5f*wAd),b=Y*.028f;
                    Quad(p-a-b,p+a-b+Y*.009f,p+a+b,p-a+b-Y*.008f,Pick(0xcca986,0xb5afa4,0xa19f90,0x87816c),Wood,Z);
                    Letter(ads[i%ads.Length],p+Z*.003f,Z,wAd*.91f,.054f,Pick(0x353831,0x662b25,0x2f3c44),1003);
                }
            }
            Shutter(1.855f,4.25f,.48f,32,0xb9bbb8,true);
            Shutter(-2.455f,3.31f,.118f,36,0x648185,false);

            // Red paper couplets, missing pieces and a half-detached notice.
            for(int s=-1;s<=1;s+=2){
                V p=new V(1.862f+s*.449f,1.854f,.196f);
                string verse=s>0?"花香鸟语迎新岁":"日丽风和贺早春";
                B(p.x,p.y,p.z,.247f,1.568f,.011f,s>0?0x962421:0x8a221e,Wood);
                for(int j=0;j<7;j++)
                    Letter(verse.Substring(j,1),p+Y*(.643f-j*.212f)+Z*.011f,Z,.162f,.169f,0xf4c47d,1003);
                for(int i=-1;i<=1;i+=2)
                    B(p.x+i*.109f,p.y,p.z+.006f,.004f,1.55f,.006f,0xc89859,Wood);
                for(int i=0;i<8;i++){
                    V a=p-X*.123f+Y*R(-.779f,.75f)+Z*.015f;
                    Face(a,a+R(.023f,.088f)*X,a+Y*.03f,0xaa9e8e,Steel);
                }
            }
            B(1.862f,2.521f,.194f,.57f,.211f,.013f,0x812421,Wood);
            Letter("大吉大利",new V(1.862f,2.524f,.208f),Z,.513f,.148f,0xe5c58a,1003);
            V paper=new V(.889f,1.368f,.189f);
            Quad(paper,paper+X*.216f,paper+X*.202f-Y*.174f+Z*.028f,paper-Y*.138f+Z*.026f,dust,Wood);
            Face(paper-Y*.138f+Z*.026f,paper+X*.202f-Y*.174f+Z*.028f,paper-Y*.336f+Z*.123f,0xc6b18d,Wood);
            B(-2.132f,1.744f,.19f,.566f,.411f,.013f,0xbaad8c,Wood);
            Letter("转让",new V(-2.132f,1.793f,.202f),Z,.458f,.208f,0x73261e,1003);
            Letter("电话 562 89",new V(-2.132f,1.642f,.202f),Z,.384f,.051f,0x4d3f2c,1003);
            for(int j=0;j<2;j++){
                float x=j==0?4.211f:-.543f;
                B(x,1.453f,.136f,.297f,3.077f,.288f,0x877f75,Tile);
                B(x,.334f,.151f,.331f,.799f,.322f,0x50524c,Mason);
            }
            B(-.541f,1.938f,.318f,.363f,1.466f,.063f,0x827447,Steel);
            B(-.54f,1.938f,.349f,.318f,1.398f,.014f,0xc1af78,Steel);
            for(int i=0;i<6;i++)Letter("丰源装饰公司".Substring(i,1),new V(-.54f,2.495f-i*.222f,.366f),Z,.196f,.197f,pnJoint,1003);

            // Slatted aluminium sign box, separate channel letters and a faded service strip.
            B(1.855f,3.573f,.257f,5.169f,1.243f,.497f,pnIron,Steel);
            for(int j=0;j<10;j++){
                float y=3.031f+.121f*j;
                B(1.855f,y,.522f,5.121f,.115f,.067f,Tone(j<3?0xe8d9be:painted,R(.90f,1.036f)),Steel);
            }
            for(int i=-1;i<=1;i+=2){
                B(1.855f+i*2.571f,3.573f,.548f,.044f,1.24f,.109f,0x5a4934,Steel);
                B(1.855f,3.575f+i*.621f,.326f,5.164f,.043f,.664f,0x826851,Steel);
            }
            Letter("伟星管",new V(3.55f,3.741f,.567f),Z,1.453f,.414f,0xe2d9cc,1004);
            Letter("丰源五金",new V(1.097f,3.746f,.567f),Z,3.187f,.809f,0xf2e7d0,1004);
            Letter("丰源五金油漆建材经营",new V(1.855f,3.149f,.569f),Z,4.844f,.294f,tea,1003);
            B(-2.617f,3.528f,.183f,3.692f,1.234f,.421f,0x6b3121,Steel);
            B(-2.617f,3.526f,.399f,3.574f,1.122f,.044f,0xb37c39,Steel);
            Letter("永顺维修",new V(-2.617f,3.662f,.435f),Z,3.189f,.678f,0x711612,1004);
            Letter("电机 水泵 电焊机",new V(-2.617f,3.126f,.432f),Z,3.177f,.195f,0x382b28,1003);
            B(-2.617f,3.305f,.433f,3.333f,.026f,.023f,0x7b3122,Steel);
            PnCable(new V(-4.308f,4.742f,.229f),new V(-3.688f,4.204f,.301f),.38f,.013f);
            PnLoop(new V(-4.208f,4.482f,.458f),X*.171f,Y*.236f,.022f,pnJoint);

            // A discarded steel sink with a folded edge and an exposed drain.
            for(int i=-1;i<=1;i+=2){
                for(int j=-1;j<=1;j+=2){
                    float x=-.554f+i*.32f,z=.869f+j*.19f;
                    B(x,x*.072f+.478f,z,.029f,.796f,.031f,0x5c5a4d,Steel);
                }
                B(-.554f+i*.34f,.819f,.869f,.029f,.241f,.423f,0x8f9187,satin);
                B(-.554f,.819f,.869f+i*.212f,.682f,.241f,.029f,pnShale,satin);
                B(-.554f+i*.35f,.946f,.869f,.051f,.023f,.486f,pnChrome,satin);
                B(-.554f,.946f,.869f+i*.23f,.751f,.023f,.042f,pnChrome,satin);
            }
            B(-.554f,.706f,.869f,.669f,.032f,.423f,pnShale,satin);
            Tube(new V(-.6f,.343f,.868f),new V(-.6f,.728f,.868f),.045f,dust,Steel,10);
            Tube(new V(-.6f,.726f,.868f),new V(-.6f,.731f,.868f),.037f,pnJoint,Steel,10,-1,true);
            for(int j=0;j<2;j++){
                float x=-3.543f+j*2.06f;
                float foot=x*.072f+.065f;
                B(x,(.184f+foot)*.5f,.979f,.152f,.184f-foot,.808f,0x856648,Wood);
                for(int i=-1;i<=1;i+=2)B(x,.242f,.979f+i*.391f,.028f,.428f,.039f,rust,Steel);
            }
            for(int j=0;j<3;j++)for(int i=0;i<6-j;i++){
                V p=new V(-2.592f+R(-.112f,.113f),.241f+j*.112f,.664f+.121f*i+j*.06f);
                float r=.059f,l=R(1.265f,1.499f);
                Tube(p-X*l,p+X*l,r,j==2?0x739789:0xbdb9a8,Steel,12);
                Tube(p-X*l,p+X*l,r-.008f,0x454640,Steel,12);
                for(int s=-1;s<=1;s+=2)Tube(p+X*l*s,p+X*(l-.009f)*s,r,dust,Steel,12,r-.008f);
            }
            for(int j=0;j<4;j++){
                V a=new V(4.127f-.094f*j,.492f,.532f+.059f*j),b=a-X*(.182f+.078f*j)+Y*(1.984f-j*.173f)-Z*.271f;
                Tube(a,b,.038f,j==0?rust:pnShale,Steel,8);
            }
            Finish();
            Random.state=saved;
        }
    }
}