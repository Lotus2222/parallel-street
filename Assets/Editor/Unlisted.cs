using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Unlisted
    {
        const int render=160, enamel=161, timber=162, ceramic=163, light=164, night=165,
            grass=166, cloth=167, latex=168, screen=169, steel=170, paving=171, paper=172, voidGlass=173;
        const int wine=0xb51924, red=0xed1a27, white=0xfef5dc, grey=0x999184, coal=0x221f28,
            brass=0xc08a35, jade=0x337869, blue=0x204a7b, green=0x73aa20, black=0x191727;
        const float tau=Mathf.PI*2;
        static V A(float x,float y,float z)=>new V(x,y,z);
        static void Rod(V a,V b,float r,int c,int m=steel)=>Tube(a,b,r,c,m,10,-1,true);
        static void Bar(V a,V b,float w,float d,int c,int m=enamel){
            V axis=(b-a)*.5f;
            Box((a+b)*.5f,axis,V.Cross(axis,V.forward).normalized*w*.5f,V.forward*d*.5f,c,m);
        }
        static void Fourteen(float x,float y,float z,float s,int c){
            void Stroke(float a,float b,float u,float v){
                Bar(A(x-a*s,y+b*s,z),A(x-u*s,y+v*s,z),s*.126f,s*.073f,c,steel);
            }
            Stroke(-.583f,.29f,-.342f,.491f);Stroke(-.372f,.522f,-.372f,-.5f);
            Stroke(.406f,.49f,-.014f,-.165f);Stroke(-.047f,-.159f,.595f,-.159f);Stroke(.388f,.504f,.388f,-.49f);
        }

        public static void Create(Transform root){
            Random.InitState(141014);
            Folder("UT   Same floor",root);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<6;j++){
                    int id=j+(s<0?6:0);
                    float z=-9.78f+j*10.61f+(s>0?2.09f:0);
                    float depth=id==1?3.57f:id==7?4.19f:R(3.65f,4.94f);
                    float w=id==8||id==3?6.02f:R(8.72f,9.85f);
                    Block(id,s,z,depth,w);
                }
            }
            Begin("UT   A wall behind the houses");
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<14;j++){
                    float z=-12.75f+4.61f*j;
                    B(s*6.63f,G(z)+.55f,z,.36f,2.05f,4.62f,0xf6e3bf,render);
                    B(s*6.63f,G(z)+1.62f,z,.53f,.115f,4.62f,jade,ceramic);
                }
                Strip(s*8.45f,s*76,-16,51.99f,-.034f,green,grass);
                Strip(s*4.32f,s*76,47.1f,51.983f,.018f,0xcdb8a2,render);
                // A low run of back yards closes off the side views beyond
                // the last balcony, with a second identical door on each hand.
                for(int i=0;i<5;i++){
                    float x=s*(8.04f+i*7.32f),z=47.2f-.627f*(i%2);
                    B(x,G(z)+.6f,z,7.325f,2.997f,.34f,0xe3d3b7,render);
                    B(x,G(z)+.41f,z+.134f,7.323f,1.471f,.166f,jade,ceramic);
                    B(x,G(z)+2.112f,z,7.391f,.156f,.43f,white,render);
                }
                B(s*16.724f,-2.822f,49.345f,.356f,2.319f,5.442f,jade,ceramic);
                B(s*16.724f,-1.617f,49.345f,.456f,.133f,5.492f,white,render);
            }
            B(0,-4.73f,18,160,1.94f,68,0xe1cfb7,render);
            B(0,2,-14.17f,35,2.06f,.65f,0xe0b48e,render);
            B(.36f,3.255f,-14.14f,1.721f,.8f,.728f,0xe0b48e,render);
            B(0,3.058f,-14.17f,35,.11f,.7f,jade,ceramic);
            Finish();
            Begin("UT   Front door behind you",.36f,G(-14),-13.78f);
            Door(0,.035f,0);
            Finish();
            Begin("UT   Aerials and indoor lights");
            for(int j=0;j<3;j++){
                float z=9.86f+j*14.21f, y=G(z)+5.08f+j*.32f;
                Wire(A(-7,y,z-.93f),A(7,y,z+.93f),.93f,.023f,black);
                Wire(A(-7,y+.42f,z-.67f),A(7,y+.56f,z+1.25f),.47f,.011f,grey);
                Rod(A(0,y-.918f,z),A(0,y-1.49f,z),.017f,black);
                Rod(A(0,y-1.34f,z),A(0,y-1.49f,z),.075f,white);
                Tube(A(0,y-1.52f,z),A(0,y-1.412f,z),.312f,jade,enamel,24,.073f,true);
                Tube(A(0,y-1.52f,z),A(0,y-1.54f,z),.31f,white,enamel,24,-1,true);
                Pod(A(0,y-1.58f,z),.087f,.105f,.087f,0xfff2b0,light);
            }
            Finish();
            for(int s=-1;s<=1;s+=2){
                Begin("UT   One more entrance "+s,s*8.27f,G(47.2f),47.36f);
                Door(0,.046f,1);Finish();
                Begin("UT   Little flowers "+s);
                for(int j=0;j<96;j++){
                    float along=R(-13,46);
                    if(s==1&&Mathf.Abs(along-4)<2.8f||s<0&&Mathf.Abs(along-3)<1.94f)continue;
                    float x=R(2.418f,2.995f);
                    float r=R(.023f,.048f);
                    Daisy(P(x*s,along),r*R(1.92f,3.8f),r);
                }
                // A second set of lamps receding along the parapet.
                for(int j=0;j<2;j++){
                    V pole=A(s*(6.5f+j*7.74f),-3.74f,51.635f);
                    Rod(pole,pole+V.up*3.02f,.051f,jade);
                    Pod(pole+V.up*3.09f,.225f,.225f,.225f,0xffe8cb,light);
                }
                Finish();
            }
            Receiver();
            Begin("UT   The only one tied down");
            Balloon(A(2.286f,G(4.57f)+.988f,5.18f),A(1.95f,G(4.57f)+1.99f,5.08f),.213f);
            Finish();
            Random.InitState(7421);
            LowerYard(root);
        }

        static void Block(int id,int s,float z,float depth,float w){
            Begin("UT   Landing "+id,s*depth,G(z),z,-90*s);
            int wall=Pick(0xf4deb1,0xf4ddc9,0xf4e5c1,0xe2d2a2,0xfdebc8);
            int basecoat=id==1?jade:id==7?0x65a597:Pick(0x669677,0x63978f,0x77a6a4,0x84a16e,0x528778);
            int floors=id==1||id==7?2:Random.Range(2,4);
            float roof=floors*2.92f+.21f;
            B(0,roof*.5f-.5f,-4.726f,w,roof+1,9.4f,wall,id==7||id==2||id==10?paper:render);
            B(0,.239f,-4.65f,w+.03f,1.999f,9.413f,basecoat,ceramic);
            B(0,1.26f,.025f,w+.08f,.078f,.178f,Tone(basecoat,.57f),enamel);
            B(0,roof,-4.71f,w+.39f,.25f,9.94f,0x888b78,render);
            B(0,roof+.174f,-4.69f,w+.445f,.125f,9.99f,white,render);
            B(0,roof+.38f,-.054f,w,.29f,.18f,wall,render);
            for(int a=-1;a<=1;a+=2){
                float x=a*(w*.5f-.17f);
                Rod(A(x,-.5f,.11f),A(x,roof,.11f),.061f,0xb4baab);
                for(float y=.47f;y<roof;y+=2.56f)Rod(A(x,y,.11f),A(x,y+.065f,.11f),.076f,0x7d7165);
            }
            float mid=id==1?1.75f:id==7?1.62f:0;
            Door(mid,-mid*.072f*s+.061f,id);
            for(int f=0;f<floors;f++){
                float y=f*2.92f+1.75f;
                int count=w<7?2:3;
                for(int a=0;a<count;a++){
                    float x=(a-(count-1)*.5f)*w/count;
                    if(f==0&&Mathf.Abs(x-mid)<1.486f)continue;
                    if(f==0&&count==2)continue;
                    if(f==0&&id==7&&x<0)continue;
                    if(f==0&&id==1&&x<0)x+=.275f;
                    Window(x,y,1.89f,f==0?1.27f:1.63f,id*11+f*3+a,f==0);
                }
                if(f>0&&(f+id)%3!=1){
                    float bx=(id%3-1)*w*.21f;
                    Balcony(bx,y-.989f,w*.429f+1.14f,(id+f)%3,basecoat);
                }
            }
            if(id%2==0||id==1){
                float a=(id==1?-1:1)*(w*.5f-.9f);
                B(a,2.705f,.23f,1.08f,.54f,.439f,0xd6d4b8,enamel);
                for(int m=0;m<10;m++)B(a-.25f,2.52f+.04f*m,.46f,.463f,.022f,.015f,0x565855,steel);
                V hub=A(a+.228f,2.705f,.453f);
                Tube(hub,hub+V.forward*.031f,.224f,0x373c42,steel,24,-1,true);
                for(int n=0;n<4;n++)Loop(hub+V.forward*.038f,V.right*(.07f+.04f*n),V.up*(.07f+.04f*n),.008f,0xbdb995);
            }
            if(id==7||id==3||id==5||id==0){
                float x=id==7?-1.875f:-1.11f;
                B(x,1.61f,.162f,.64f,.91f,.162f,0x435446,enamel);
                for(int n=0;n<4;n++){
                    B(x,1.289f+.214f*n,.265f,.607f,.197f,.058f,0x779086,enamel);
                    B(x,1.324f+.214f*n,.301f,.406f,.039f,.025f,coal);
                    B(x-.233f,1.263f+.214f*n,.305f,.058f,.02f,.024f,brass,steel);
                }
            }
            if(id%3==1){
                V mast=A(-w*.31f,roof+2.52f,-.66f);
                Rod(mast-V.up*2.56f,mast,.029f,coal);
                Rod(mast-V.right*.86f,mast+V.right*.55f,.019f,coal);
                for(int i=0;i<5;i++){
                    V p=mast+V.right*(-.78f+.316f*i);
                    Rod(p-V.forward*.37f,p+V.forward*.37f,.013f,coal);
                }
            }
            Finish();
        }
        static void Door(float x,float y,int id){
            B(x,y+1.137f,.117f,1.416f,2.399f,.218f,white,render);
            B(x,y+1.11f,.229f,1.288f,2.271f,.059f,0x391f20,timber);
            B(x,y+1.091f,.266f,1.136f,2.192f,.076f,wine,timber);
            for(int j=0;j<2;j++){
                float py=y+(j==1?1.358f:.403f),h=j==1?1.102f:.438f;
                B(x,py,.316f,.901f,h,.03f,0x94141a,timber);
                B(x,py,.337f,.832f,h-.074f,.035f,0xcc1b22,timber);
            }
            Fourteen(x,y+1.625f,.383f,.242f,0xfcd488);
            Rod(A(x,y+1.384f,.336f),A(x,y+1.384f,.398f),.034f,brass);
            B(x,y+.687f,.374f,.394f,.086f,.049f,brass,steel);
            B(x,y+.692f,.409f,.338f,.022f,.025f,black);
            B(x-.445f,y+1.021f,.356f,.113f,.291f,.038f,brass,steel);
            Rod(A(x-.445f,y+1.069f,.35f),A(x-.445f,y+1.069f,.467f),.034f,brass);
            Pod(A(x-.445f,y+1.069f,.482f),.072f,.073f,.064f,0xe4b859,steel);
            B(x,y-.115f,.331f,1.635f,.238f,.9f,0xa79985,render);
            B(x,y+.014f,.528f,.831f,.022f,.43f,0x753a2b,cloth);
            B(x,y+2.486f,.164f,.46f,.12f,.18f,0x394b46);
            Pod(A(x,y+2.501f,.25f),.183f,.066f,.076f,0xffe48c,light);
            if(id%3!=2){
                B(x-.9f,y+1.431f,.144f,.124f,.316f,.112f,0xe8d7b7,enamel);
                Rod(A(x-.9f,y+1.37f,.204f),A(x-.9f,y+1.37f,.221f),.036f,wine);
                for(int i=0;i<4;i++)B(x-.9f,y+1.466f+i*.021f,.201f,.078f,.009f,.007f,coal);
            }
        }
        static void Window(float x,float y,float w,float h,int seed,bool bars){
            int frame=seed%3==1?0x754e3a:seed%3==2?0xded5bf:0x47685e;
            B(x,y,.07f,w+.159f,h+.156f,.106f,0x574f43,steel);
            B(x,y,.132f,w,h,.018f,seed%2==1?0x222751:0x142048,night);
            B(x,y-h*.5f-.081f,.152f,w+.251f,.094f,.428f,0xb0aba0,render);
            for(int i=-1;i<=1;i++){
                B(x+i*w*.5f,y,.179f,.057f,h+.081f,.081f,frame,enamel);
                B(x,y+(i==0?.227f:i*.5f)*h,.18f,w+.069f,.048f,.084f,frame,enamel);
            }
            if(seed%4!=0){
                for(int s=-1;s<=1;s+=2){
                    float size=(seed%5==1?.49f:R(.08f,.297f))*w;
                    B(x+s*(w-size)*.5f,y-.128f*h,.154f,size,h*.699f,.014f,seed%5==3?0xdaa88c:white,cloth);
                }
            }
            if(!bars)return;
            for(int j=0;j<=9;j++){
                float px=x+(j/9f-.5f)*w;
                B(px,y,.271f,.019f,h+.106f,.026f,0x393c35,steel);
                if(j%2==1&&j<9&&seed%2==0)Loop(A(px+w/18,y-.204f,.28f),V.right*.096f,V.up*.196f,.011f,0x443a2c);
            }
            for(int i=-1;i<=1;i++)B(x,y+i*h*.393f,.286f,w+.084f,.025f,.034f,0x363d3a,steel);
        }
        static void Balcony(float x,float y,float w,int style,int c){
            B(x,y-.094f,.53f,w+.162f,.211f,1.123f,0xd2cab6,render);
            B(x,y-.116f,1.095f,w+.168f,.1f,.044f,c,ceramic);
            for(int s=-1;s<=1;s+=2){
                B(x+s*w/2,y+.457f,.533f,.109f,.947f,1.067f,c,ceramic);
                B(x+s*w/2,y+.97f,.539f,.143f,.074f,1.17f,white,render);
            }
            B(x,y+.963f,1.047f,w,.078f,.069f,0x3f4c48,steel);
            if(style==1){B(x,y+.426f,1.026f,w,.81f,.093f,c,ceramic);return;}
            for(int i=0;i<=18;i++){
                float px=x+(i/18f-.5f)*w;
                B(px,y+.466f,1.047f,.025f,.932f,.025f,0x333a39,steel);
                if(style==2&&i<18)Bar(A(px,y+.06f,1.05f),A(px+w/18,y+.886f,1.05f),.022f,.023f,0x394038);
            }
            B(x,y+.18f,1.047f,w,.05f,.049f,0x3f4c48,steel);
            if(style==0)B(x-.56f,y+.64f,1.101f,1.16f,.747f,.074f,0xfaf1da,cloth);
        }
    }
}
