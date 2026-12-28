using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Haifeng {
            static void Home14(){
                B(0,1.57f,-.17f,6.29f,2.65f,.32f,china,mosaic);
                FrontGlass(-1.68f,1.86f,.088f,2.33f,1.446f,4,2,trim,0x192627);
                for(int l=-8;l<=8;l++)B(-1.68f+l*.139f,1.86f,.224f,.024f,1.52f,.044f,tar,rail);
                B(1.04f,1.546f,.023f,1.78f,2.467f,.116f,dark);
                for(int i=0;i<14;i++){
                    float x=.249f+.123f*i;
                    B(x,1.544f,.12f,.117f,2.29f,.096f,Tone(trim,R(.72f,1)),oak);
                    if(i%2==1)B(x,1.554f,.18f,.043f,2.36f,.047f,0x234e4f,rail);
                }
                for(int s=-1;s<=1;s+=2){
                    B(1.04f+s*.941f,1.55f,.174f,.142f,2.442f,.16f,ox,canvas);
                    Tube(At(1.04f+s*.102f,1.38f,.221f),At(1.04f+s*.102f,1.38f,.311f),.052f,antique,brass,16,-1,true);
                    Loop(At(1.04f+s*.102f,1.318f,.314f),X*.063f,Y*.067f,.012f,antique);
                }
                B(1.04f,2.739f,.183f,1.815f,.194f,.112f,ox,rail);
                Board(4,.029f,2.19f,.274f,.416f,.298f,china,.022f);
                Board(34,2.361f,1.637f,.071f,.413f,.61f,bisque,.018f);
                B(1.05f,2.935f,.45f,2.58f,.177f,1.073f,ash,stone);
                B(1.05f,2.83f,.771f,.51f,.037f,.09f,milk,glow);
                Flag(3,2.574f,3.211f,1.111f,1.541f,.511f,china);
                B(-1.68f,1.094f,.277f,2.69f,.119f,.748f,ash,stone);
                for(int t=0;t<3;t++)GlazePot(At(-2.48f+t*.582f,1.153f,.452f),.56f+t*.127f,t%2==0?tileRed:trim,t!=1);
            }
            static void Shutter(float x,float y,float z,float w,float h,int color){
                B(x,y,z,w,h,.144f,color,roller);
                B(x,y-h*.5f+.062f,z+.086f,w,.104f,.06f,oily,rail);
                for(int u=-1;u<=1;u+=2)B(x+u*w*.5f,y,z+.036f,.086f,h,.14f,alu,rail);
                if(h>1.2f){
                    B(x,y-h*.5f+.258f,z+.112f,.22f,.043f,.1f,alu,rail);
                    for(int i=-1;i<=1;i+=2){
                        B(x+w*.32f*i,y-h*.5f+.172f,z+.135f,.096f,.179f,.037f,tar,rail);
                        B(x+w*.32f*i,y-h*.5f+.165f,z+.162f,.072f,.081f,.034f,antique,brass);
                        Loop(At(x+w*.32f*i,y-h*.5f+.217f,z+.164f),X*.026f,Y*.039f,.007f,alu,10);
                    }
                }
            }
            static void Awning(float x,float y,float z,float w,float reach,int c,int c2){
                int slices=Max(7,RoundToInt(w/.212f));
                for(int t=0;t<slices;t++){
                    V p=At(x-w*.5f+t*w/slices,y,z),q=p+At(0,-.365f,reach),d=X*(w/slices);
                    int col=t%2==0?c:c2;
                    if(t%8==2)Drip(q+d*.5f-Y*.284f);
                    V a=V.Lerp(p,q,.43f)-Y*.052f;
                    Quad(p,a,a+d,p+d,col,canvas);
                    Quad(a,q,q+d,a+d,col,canvas);
                    if(t%3==0){
                        Tube(p,a,.005f,0xab987e,canvas,5);
                        Tube(a,q,.005f,0xab987e,canvas,5);
                    }
                    Quad(q,q+d,q+d-Y*.223f,q-Y*.223f,col,canvas);
                    for(int m=0;m<6;m++){
                        V v=q+d*(m/6f)-Y*(.216f+.046f*Sin(PI*m/6f));
                        V b=q+d*((m+1)/6f)-Y*(.216f+.046f*Sin(PI*(m+1)/6f));
                        Face(q+d*.5f-Y*.203f,v,b,col,canvas);
                        Tube(v,b,.004f,Tone(col,.72f),canvas,4);
                    }
                }
                for(int t=-1;t<=1;t+=2){
                    V p=At(x+t*w*.482f,y-.64f,z),q=At(p.x,y-.389f,z+reach-.035f);
                    B(p.x,p.y,.126f,.086f,.193f,.221f,ash,rail);
                    Tube(p,q,.024f,alu);Tube(p+Y*.09f,p+Y*.662f,.013f,ash);
                    Tube(At(p.x,y,z),q,.012f,ash);Tube(q,q-X*(w*.482f*t),.022f,alu);
                }
            }
            static void Shop(float w,int i,int id){
                bool store=id==10||id==7||id==6||id==16||id==20||id==44;
                int col=id==6||id==8||id==20?ox:i%2==0?trim:canvasBlue;
                int fascia=id==16?15:id==20?47:id;
                float height=i%4==1?.782f:.829f;
                Board(fascia,0,3.148f,.255f,w-.54f,height,col,.195f);
                B(0,3.156f+height*.5f,.361f,w-.47f,.039f,.144f,Tone(col,.71f),signMetal);
                int tag=id==7?18:id==6||id==16?16:id==8?17:id==10?22:id==5?21:id==9?23:id==12?29:id==11?27:id==14?27:id==20?20:id==44?25:id==13?27:id==62?25:28;
                bool clothRoof=i!=4&&i!=13&&i!=8&&i!=17&&i!=1;
                float projection=clothRoof?(i==2?2.038f:1.905f):1.437f;
                float fx=i<=8?-2.59f:2.641f,ht=i%3==0?1.473f:1.596f;
                if(i!=1&&i!=9&&i!=14&&i!=7&&i!=16){
                    Flag(tag,fx,3.497f,projection,ht*.372f,ht);
                    for(int s=-1;s<2;s+=2){
                        V pin=At(fx,3.497f+.41f*ht*s,s>0?1.02f:.384f);
                        B(pin.x,pin.y,pin.z,.16f,.171f,.049f,0x645348,signMetal);
                        Tube(pin+Z*.03f,pin+Z*.063f,.02f,alu,rail,7,-1,true);
                    }
                    Tube(At(fx,4.202f,projection-.164f),At(fx,3.819f,.978f),.016f,tar);
                    Wire(At(fx,3.786f,.98f),At(fx,3.829f,projection-.194f),.21f,.009f,dark);
                }
                if(clothRoof)
                    Awning(0,2.692f,.221f,w-.757f,i==2?1.425f:1.302f,i==12?0x927048:i%2==0?canvasBlue:vermilion,i%4==1?ox:i==12?0xdeba7d:i==3?0xc7462b:milk);
                if(i==1||i==14||i==7||i==16){
                    Shutter(0,1.59f,.012f,w-.8f,2.414f,i==1?0x59897f:0x8b938c);
                    Board(34,1.224f,1.585f,.154f,.489f,.593f,china,.023f);
                    Board(35,-.824f,1.497f,.154f,.467f,.505f,milk,.023f);
                    return;
                }
                B(0,1.72f,-1.699f,w-.69f,2.81f,.154f,0x5c5740,wall);
                Soffit(w,i,id);
                if(!store)for(int u=-1;u<=1;u+=2)B(u*1.37f,1.514f,-.032f,.098f,2.32f,.136f,alu,rail);
                Shutter(0,2.621f,.041f,w-.728f,.314f,ash);
                if(!store){
                    FrontGlass(-1.866f,1.58f,.022f,2.26f,2.26f,3,2,alu,0x253738);
                    FrontGlass(2.089f,1.58f,.022f,1.668f,2.26f,2,2,alu,0x2c4643);
                    if(id!=8&&id!=5)Board(35,1.981f,1.597f,.169f,.461f,.612f,milk,.023f);
                    if(id!=5&&id!=8)Board(34,-.59f,1.92f,-1.591f,.464f,.554f,china,.016f);
                    if(id==5){
                        Studio();
                    }
                    if(id==8){
                        for(int n=0;n<21;n++)Disc(At(-.8f,.945f+n*.065f,.3f),.097f,.066f,n%3==0?red:n%3==1?milk:canvasBlue,painted);
                        Disc(At(-.8f,2.31f,.3f),.117f,.092f,alu,rail);
                        BarberChair();
                        B(.016f,1.014f,-1.482f,1.246f,.605f,.209f,0x62452b,oak);
                        B(.119f,1.927f,-1.551f,.873f,1.106f,.071f,alu,rail);
                        B(.119f,1.927f,-1.498f,.809f,1.012f,.045f,0x6c8781,pane);
                        B(0,1.341f,-1.293f,1.284f,.082f,.406f,bisque,oak);
                        BottleRow(At(-.414f,1.379f,-1.189f),4);
                    }
                    return;
                }
                if(id==7){
                    for(int k=-1;k<=1;k+=2){
                        B(k*1.257f,1.645f,-.63f,.064f,1.388f,.367f,mahogany,oak);
                        B(k*2.286f,1.386f,-.759f,1.926f,1.931f,.188f,0x4c3726,oak);
                        for(int j=0;j<3;j++)B(k*2.286f,1.193f+.391f*j,-.56f,1.966f,.042f,.302f,ash,oak);
                    }
                    Board(33,-1.736f,1.865f,-.334f,.788f,.786f,gold);
                    Board(84,1.796f,1.875f,-.345f,.74f,.746f,tar);
                    B(.16f,.712f,.276f,5.142f,.734f,.59f,mahogany,oak);
                    B(.08f,1.114f,.276f,5.369f,.103f,.711f,bisque,oak);
                    for(int col1=0;col1<3;col1++)for(int k=0;k<9;k++){
                        float px=.036f+(k-4)*.265f,y=1.413f+col1*.352f;
                        if(k==0)B(.056f,y-.163f,-.63f,2.53f,.045f,.338f,ash,oak);
                        Board(k%2==0?48+(col1*11+k)%8:82+(col1*7+k)%6,px,y-.033f,-.592f,.206f,.211f,dark,.052f);
                    }
                    for(int m=-2;m<=2;m++){
                        B(.701f*m,1.248f,.287f,.648f,.112f,.423f,0xa48a58,oak);
                        for(int t=0;t<3;t++)for(int k=0;k<10;k++){
                            float x=.701f*m+(t-1)*.192f;
                            B(x,1.342f,k*.036f+.115f,.183f,.181f,.032f,Pick(tar,blue,milk,alu,teal),rail);
                            if(k==9)Print(t==1?82+(m+2)%6:48+(m+2+t)%8,At(x,1.343f,.462f),.172f,.17f,Z);
                        }
                    }
                    for(int s=-1;s<=1;s+=2){
                        B(s*2.402f,1.586f,.331f,.416f,.847f,.417f,tar,oak);
                        for(int h=0;h<2;h++){
                            V p=At(s*2.402f,1.376f+h*.398f,.571f);
                            Tube(p,p+Z*.017f,.166f,0x636668,rail,19,.159f,true);
                            Tube(p+Z*.019f,p+Z*.05f,.091f,dark,rail,19,.056f,true);
                        }
                    }
                    return;
                }
                if(id==6||id==16||id==44){
                    B(0,.708f,.051f,4.49f,.753f,.617f,0x96bfb3,squares);
                    B(0,1.125f,.066f,4.817f,.105f,.76f,milk,squares);
                    Board(32,-1.55f,1.83f,-.205f,1.184f,1.131f,mahogany);
                    Steamer(At(.243f,1.183f,.168f));Sauce(At(1.09f,1.183f,.21f));
                    for(int n=0;n<6;n++){
                        V p=At(1.773f,1.178f+n*.027f,.226f);
                        Tube(p,p+Y*.078f,.076f,china,painted,18,.139f,true);
                        Disc(p+Y*.079f,.137f,.007f,0xd2cab2,painted,18);
                        Loop(p+Y*.084f,X*.136f,Z*.136f,.005f,teal,18);
                    }
                    for(int k=0;k<4;k++)B(-.42f+k*.879f,1.841f,-1.546f,.074f,1.31f,.09f,mahogany,oak);
                    return;
                }
                B(0,.778f,.137f,4.89f,.681f,.627f,trim,rail);
                B(0,1.145f,.153f,4.983f,.075f,.642f,milk,stone);
                Board(id==10?61:60,0,.791f,.47f,3.63f,.446f,china,.028f);
                for(int n=0;n<5;n++){
                    B(.27f,.56f+n*.398f,-1.29f,5.55f,.047f,.44f,alu,rail);
                    for(int k=-12;k<=12;k++){
                        float x=.21f*k;
                        int hue=Pick(milk,vermilion,ox,gold,jade,trim,canvasBlue);
                        if((k+16*n)%23==7)continue;
                        if(n==3||k%5==1){
                            int label=76+((k+12)/3+n)%6;
                            float turn=.19f*Sin(k*14.68f+n*3.1f);
                            V b=At(x,.584f+n*.398f,-1.205f+.045f*Cos(k*1.731f+n));
                            float h=.211f+.016f*(label%3);
                            Disc(b+Y*(h*.5f),.074f,h,hue,painted,16);
                            Disc(b+Y*h,.076f,.009f,alu,rail,16);
                            Disc(b+Y*.004f,.076f,.008f,alu,rail,16);
                            Disc(b+Y*(h*.5f),.075f,h-.036f,china,canvas,16);
                            Sleeve(b+Y*.017f,turn,.076f,h-.034f,300+label);
                            continue;
                        }
                        int packet=70+((k+12)/3+n*2+(k>4?1:0))%6;
                        float front=-1.074f+.036f*Sin(k*1.592f+2.21f*n);
                        float tall=.228f+.029f*(packet%4);
                        float mid=.584f+n*.398f+tall*.5f;
                        B(x,mid,front-.155f,.193f,tall,.31f,hue,canvas);
                        Print(packet,At(x,mid,front+.002f),.185f,tall-.008f,Z);
                    }
                }
                if(id==10){
                    B(-2.556f,1.46f,.004f,.762f,2.07f,.166f,0x685338,oak);
                    OrangePoster(At(-2.539f,1.766f,.087f),.665f);
                    OrangeBottle(At(-2.045f,1.183f,.248f),.186f);
                    OrangeBottle(At(-1.932f,1.183f,.288f),-.115f);
                    OrangeBottle(At(-2.121f,1.183f,.36f),-.378f);
                }else{
                    Board(94,-2.656f,1.763f,-.423f,.512f,.731f,mahogany,.052f);
                    B(-2.656f,1.766f,-.521f,.544f,1.992f,.166f,0x655333,oak);
                }
                CounterExtra();
                Board(id==10?56:35,1.847f,1.952f,-.117f,.437f,.564f,milk,.025f);
                BottleRow(At(-1.682f,1.183f,.284f),9);
                B(1.28f,1.258f,.148f,.312f,.151f,.294f,vermilion,painted);
                B(1.28f,1.362f,.143f,.374f,.073f,.081f,red,painted);
                Wire(At(1.46f,1.358f,.143f),At(1.394f,1.238f,.208f),.298f,.012f,dark);
            }
            static void BottleRow(V o,int count){
                for(int j=0;j<count;j++){
                    V p=o+X*(j*.112f);
                    int c=Pick(0x205432,0x265153,0x5e3423);
                    Tube(p,p+Y*.198f,.042f,c,painted,10);
                    Tube(p+Y*.198f,p+Y*.251f,.042f,c,painted,10,.021f);
                    Disc(p+Y*.28f,.022f,.067f,c,painted,10);
                    Disc(p+Y*.312f,.025f,.016f,red,painted,10);
                    Disc(p+Y*.108f,.043f,.077f,j%2==0?milk:red,canvas,10);
                    Disc(p+Y*.119f,.044f,.022f,j%2==1?milk:ox,canvas,10);
                    Disc(p+Y*.278f,.024f,.018f,j%2==1?gold:china,canvas,10);
                }
            }
            static void Steamer(V p){
                for(int k=0;k<3;k++){
                    Disc(p+Y*(.069f+k*.137f),.328f,.134f,0xc99456,oak,28);
                    Disc(p+Y*(.024f+k*.137f),.33f,.016f,0x81522a,oak,28);
                    Disc(p+Y*(.117f+k*.137f),.33f,.009f,bisque,oak,28);
                }
                Disc(p+Y*.408f,.302f,.019f,0x97693b,oak);
                Loop(p+Y*.42f,X*.317f,Z*.317f,.012f,bisque,36);
                for(int j=0;j<18;j++){
                    V stitch=Polar(j*tau/18)*.329f;
                    Tube(p+stitch+Y*.025f,p+stitch+Y*.396f,.004f,0x76461c,oak,5);
                    float z=(j-8.5f)*.031f,x=Sqrt(.087f-z*z);
                    B(p.x,p.y+.417f,p.z+z,2*x,.009f,.026f,0xd7b274,oak);
                }
                for(int k=0;k<24;k++){
                    V q=p+Polar(k*2.4f)*Sqrt(k)*.053f+Y*.446f;
                    Tube(q-Y*.026f,q+Y*.029f,.033f,0xffdb80,canvas,8,.039f,true);
                    for(int l=0;l<6;l++){
                        V rim=q+Polar(l*tau/6)*.029f;
                        Pod(rim+Y*(.019f+.004f*Sin(k*3+l)),.012f,.024f,.013f,0xf2b84e,canvas,6);
                    }
                    Pod(q+Y*.029f,.025f,.013f,.026f,0xc88750,canvas,7);
                    Pod(q+Y*.039f,.01f,.007f,.009f,0xe48f32,canvas,6);
                }
            }
            static void Sauce(V p){
                for(int k=0;k<2;k++){
                    V q=p+X*k*.241f;
                    Tube(q+Y*.007f,q+Y*.157f,.073f,milk,painted,22,.095f,true);
                    Disc(q+Y*.013f,.065f,.023f,teal,painted,18);
                    Loop(q+Y*.157f,X*.092f,Z*.092f,.005f,canvasBlue,24);
                    for(int l=0;l<10;l++){
                        float a=tau*l/10;
                        V pip=q+Y*.103f+Polar(a)*.086f;
                        Pod(pip,.007f,.012f,.007f,teal,painted,6);
                    }
                    Disc(q+Y*.161f,.087f,.009f,k==0?0xad2d12:0x472710,painted);
                    for(int l=0;l<19;l++){
                        V oil=q+Y*.166f+Polar(l*2.403f)*(.017f*Sqrt(l));
                        Pod(oil,.004f,.002f,.003f,k==0?(l%3==0?0xfbb747:0x8f220d):0x573325,painted,5);
                    }
                    Tube(q+Y*.162f,q+At(-.153f,.302f,.027f),.007f,0x6d4621,oak,9,.011f,true);
                }
            }
        }
    }
}
