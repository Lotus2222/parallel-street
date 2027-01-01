using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void Tinaco(V p,float s,bool close){
        int k=close?metal:district;
        int tank=Pick(0x48453c,0x383736,0x555449);
        for(int j=-1;j<=1;j+=2)B(p.x+s*.33f*j,p.y+s*.202f,p.z,.184f*s,.41f*s,1.08f*s,0x856654,k);
        V at(float t)=>p+V.up*s*t;
        Tube(at(.4f),at(1.52f),s*.507f,tank,k,14,s*.554f,true);
        for(int j=0;j<3;j++)Tube(at(.55f+j*.409f),at(.602f+j*.409f),s*(.54f+j*.016f),tank,k,14);
        Tube(at(1.52f),at(1.755f),s*.554f,tank,k,14,.262f*s,true);
        Tube(at(1.755f),at(1.815f),s*.28f,0x312f2b,k,12,-1,true);
        if(close){
            V stem=p+V.right*s*.74f;
            Tube(stem,stem+V.up*s*1.486f,.026f,0x91836a);
            Tube(stem+V.up*s*1.486f,at(1.486f),.024f,0x91836a);
        }
    }
    static void WalkUp(int side,float z,float width,int id){
        Lot("flats "+id,side,z,3.284f);
        float a=width*.5f;
        int floors=new[]{3,2,2,3,2}[id];
        int c=new[]{0xbe6944,0xe4d4b7,0xded7c5,0xb45134,0xebc790}[id];
        int k=id==3?clayBrick:stuccoMX;
        float front=id==4?-2.064f:-1.426f;
        float y=.162f;
        float roof=3.08f+floors*2.831f;
        // The adjacent lots end at ±a. Key the rear wall into its neighbour
        // and run the stone plinth and drip edges a little farther each time.
        // No two storeys or party walls expose a common end face.
        Panel(-a-.035f,a+.035f,-1,roof,front,6.752f,c,k);
        Panel(-a-.016f,a+.016f,-1,.347f,.01f,1.57f,obsidian,lava);
        float entry=side==1?-a+1.518f:a-1.518f;
        Panel(entry-1.21f,entry+1.21f,.345f,3.21f,-.62f,1.79f,0xbd6c43);
        MxDoor(entry,.347f,-.621f,1.384f,2.359f,id==4?0x365c5d:0x603929);
        Sconce(entry+.982f,2.35f,-.62f);
        Meter(entry-.988f,1.79f,-.624f);
        float mid=1.435f*side;
        MxWindow(mid,1.842f,front,width-3.97f,1.971f,5,iron,true);
        if(id==4||id==1){
            Celosia(mid-3.23f,.338f,-.19f,17,7,.38f,0xc37946,false);
        }else{
            for(int j=0;j<3;j++){
                float x=mid+(j-1)*2.32f;
                Panel(x-1.09f,x+1.09f,.32f,1.159f,-.136f,.66f,marfil);
                for(int b=0;b<3;b++){
                    Bush(new V(x+(b-1)*.644f,1.28f,-.481f),new V(.424f,.288f,.371f),0x678138,79,.91f);
                }
            }
        }
        for(int level=0;level<floors;level++){
            y=3.08f+level*2.831f;
            Panel(-a-.053f,a+.053f,y,y+.19f,.084f,2.231f,marfil);
            Panel(-a+.022f,-a+.223f,y+.168f,y+2.853f,0,2.26f,c,k);
            Panel(a-.223f,a-.022f,y+.168f,y+2.853f,0,2.22f,c,k);
            bool blinds=(id+level)%3==0;
            MxWindow(mid,y+1.482f,front,width-3.968f,2.349f,5,iron,true);
            MxWindow(entry,y+1.62f,front,1.629f,1.556f,2,iron,false);
            Panel(entry+side*1.24f-.087f,entry+side*1.24f+.087f,y+.168f,y+2.853f,-.095f,2.11f,marfil);
            if(blinds)Celosia(entry-1.08f,y+.181f,-.24f,6,7,.36f,id==4?almagre:marfil,id!=1);
            else{
                for(int i=0;i<5;i++)B(entry-.832f+i*.416f,y+1.494f,-.561f,.096f,2.682f,1.07f,marfil,stuccoMX);
            }
            float w=width-3.215f;
            if((level+id)%2==0){
                B(mid,y+.499f,-.073f,w,.68f,.193f,c,k);
                for(int j=-2;j<=2;j++)B(mid+j*w*.226f,y+.989f,-.091f,.033f,.337f,.037f,iron,metal);
            }else{
                for(int i=0;i<36;i++)B(mid-w/2+.101f+i*(w-.202f)/35,y+.649f,-.11f,.024f,.981f,.029f,iron,metal);
                B(mid,y+.303f,-.111f,w,.032f,.042f,iron,metal);
            }
            B(mid,y+1.16f,-.098f,w,.059f,.062f,iron,metal);
            if((id+level)%3==1)Vine(mid+1.91f,y+1.102f,-.146f,.792f,0xc93739);
            if(id==2&&level==0||id==3&&level==1){
                // Anchor both ends to the actual balcony piers. Pin every fold
                // to the same sag curve as the wire, even as the lower edge moves.
                float left=side==1?entry+1.324f:-a+.221f;
                float right=side==1?a-.221f:entry-1.324f;
                V start=new V(left,y+2.33f,-.519f),end=new V(right,y+2.41f,-.506f);
                V Line(float x){
                    float t=(x-left)/(right-left);
                    return V.Lerp(start,end,t)-V.up*(4*t*(1-t)*.132f);
                }
                Wire(start,end,.132f,.008f);
                for(int j=0;j<4;j++){
                    float x=mid-1.862f+j*.838f;
                    float h=R(.688f,1.09f);
                    int cloth=Pick(0xe9e7da,0x8aaeb6,0xdf8856,0x68879e);
                    foreach(float u in new[]{x-.241f,x+.241f}){
                        V clip=Line(u);
                        B(clip.x,clip.y-.009f,clip.z+.011f,.019f,.085f,.028f,0xd09857,cedar);
                    }
                    V Hem(int i)=>Line(x+(i-4)*.08f)+new V(0,-h,.051f+.045f*(i%2));
                    for(int i=0;i<8;i++){
                        V l=Line(x+(i-4)*.08f),r=Line(x+(i-3)*.08f);
                        int first=pts.Count;
                        Quad(l,r,Hem(i+1),Hem(i),cloth,fabric,default,.97f);
                        ids[first]=ids[first+1]=new Vector2(fabric,0);
                    }
                }
            }
        }
        Panel(-a-.081f,a+.081f,roof-.012f,roof+.222f,.215f,8.56f,marfil);
        Panel(-a-.01f,a+.01f,roof+.21f,roof+.62f,-.2f,.224f,c,k);
        Panel(-a+.536f,-a+3.094f,roof+.21f,roof+2.451f,-2.61f,3.06f,c,k);
        Tinaco(new V(a-1.71f,roof+.222f,-1.437f),.88f,true);
        if(id==3)AgavePot(3.21f,.461f,1.023f,0x9f4935);
        Finish();
    }
    static void OpenStair(){
        Lot("exterior stair",1,26.15f);
        Panel(-5.15f,5.15f,-1,7.54f,-2.36f,6.1f,0xd68333);
        Panel(-5.116f,-3.63f,-1,7.68f,-.831f,2.22f,0x1d6093);
        Panel(3.61f,5.116f,-1,4.994f,-.593f,2.61f,marfil);
        Panel(-5.141f,5.141f,-1,-.024f,.028f,2.61f,obsidian,lava);
        Panel(-3.655f,-1.37f,2.99f,3.217f,-.129f,2.6f,marfil);
        MxDoor(-2.55f,3.218f,-2.36f,1.312f,2.48f,0x334642);
        MxDoor(-2.626f,-.024f,-2.36f,1.264f,2.48f,0x844726);
        Sconce(-1.751f,2.08f,-2.36f);
        LetterSlot(-1.751f,1.135f,-2.36f);
        MxWindow(.975f,4.613f,-2.36f,3.224f,1.917f,3,iron,true);
        MxWindow(-.463f,.816f,-2.36f,1.207f,.876f,2,iron,false);
        AgavePot(-.645f,-.481f,.848f,0xa94e31);
        Panel(-3.61f,3.56f,5.899f,6.127f,-.12f,2.39f,marfil);
        for(int j=0;j<18;j++){
            float x=3.427f-j*.274f;
            float y=Mathf.Lerp(-.024f,3.217f,(j+1)/18f);
            B(x,y-.143f,-.935f,.274f,.286f,1.437f,0xdfb090,cantera);
        }
        // A solid red diagonal traces the stair pitch. The gallery has a thin black rail.
        V a=new V(3.56f,.41f,-.221f),b=new V(-1.372f,3.65f,-.221f);
        V height=V.up*.511f,thick=V.forward*.104f;
        Box((a+b)/2,(a-b)/2,height,thick,0xc44029,stuccoMX);
        // A hardwood cap follows the diagonal. A second stringer carries
        // the exposed rear edges of the steps instead of leaving them floating.
        Box((a+b)/2+V.up*.535f,(a-b)/2,V.up*.026f,V.forward*.119f,0x7d452d,cedar);
        Box((a+b)/2+new V(0,-.65f,-1.311f),(a-b)/2,V.up*.136f,V.forward*.096f,marfil,stuccoMX);
        for(int j=0;j<11;j++)B(-3.56f+.217f*j,3.707f,-.196f,.024f,.991f,.024f,iron,metal);
        B(-2.50f,4.219f,-.203f,2.26f,.043f,.051f,iron,metal);
        Panel(3.816f,4.96f,4.99f,6.89f,-.63f,.217f,marfil);
        Panel(3.63f,5.14f,-.66f,.169f,-.132f,.57f,0xa8683b,clayBrick);
        for(int j=0;j<3;j++)Agave(new V(3.95f+j*.442f,.164f,-.383f),.434f);
        Finish();
    }
    static void WaterGarden(){
        Begin("MX garden spring",-5.14f,Walk.BasinLevel,38,90);
        Panel(-5.56f,5.7f,-2,5.52f,0,3.6f,0xe9a129);
        Panel(-5.55f,-3.767f,-2,7.2f,1.34f,4.5f,0xc93758);
        Panel(4.51f,5.675f,-2,6.34f,.84f,3.97f,0xc93758);
        Panel(-3.77f,4.52f,-1.36f,-.31f,2.49f,2.52f,0x187d83,azulejo);
        Panel(-3.81f,4.57f,-1.637f,.083f,2.619f,.239f,obsidian,lava);
        Panel(-3.81f,4.57f,.078f,.145f,2.64f,.284f,0x826a58,cantera);
        for(float x=-3.8f;x<4.55f;x+=8.29f)B(x,-.444f,1.26f,.217f,1.17f,2.61f,0x675542,lava);
        // Set the glazed skirting into the pool, with no air gap below it.
        Panel(-3.77f,4.52f,-.12f,.187f,.213f,.214f,0xab511f,azulejo);
        V sun=new V(0,3.479f,.048f);
        Tube(sun-V.forward*.062f,sun,.939f,0x153969,stuccoMX,64,-1,true);
        Tube(sun,sun+V.forward*.014f,.883f,0xf8e4ba,stuccoMX,64,-1,true);
        MxCompass(sun+V.forward*.018f,.795f,12);
        for(int j=0;j<24;j++){
            float a=j*Mathf.PI/12;
            V rivet=sun+new V(Mathf.Cos(a)*.854f,Mathf.Sin(a)*.854f,.012f);
            Tube(rivet,rivet+V.forward*.014f,.017f,azul,stuccoMX,8,-1,true);
        }
        Panel(-.32f,.32f,1.99f,2.421f,.009f,.22f,obsidian,lava);
        B(0,2.092f,.454f,.381f,.089f,.964f,0x66462a,metal);
        for(int j=-1;j<=1;j+=2)B(.169f*j,2.171f,.456f,.039f,.105f,.954f,bronze,metal);
        Hit(.23f,-.239f,2.33f,8.35f,2.29f,.579f);
        Panel(3.27f,4.48f,-.41f,.298f,1.459f,1.482f,0x7c4728,lava);
        B(3.891f,.32f,.716f,1.03f,.093f,1.22f,0x665137,55);
        Cypress(new V(3.87f,.35f,.67f),6.32f,.593f);
        AgavePot(-4.53f,2.131f,1.124f,0x934f38);
        Finish();
        Begin("MX reflecting basin",-5.14f,Walk.BasinLevel,38,90);
        group.gameObject.layer=29;
        B(.323f,-.071f,1.18f,8.146f,.142f,2.386f,0x217c80,pool);
        B(0,2.156f,.484f,.299f,.045f,.916f,0xe9f3e1,stream);
        for(int i=0;i<17;i++){
            V Sheet(float j,int side){
                float f=j/17f;
                return new V(side*(.1495f-.0935f*f),2.1785f-2.2185f*f*f,.942f+.288f*f);
            }
            Quad(Sheet(i,-1),Sheet(i,1),Sheet(i+1,1),Sheet(i+1,-1),0xacdbc7,stream);
        }
        Finish(false);
    }
    static void Mirador(){
        foreach(int s in new[]{-1,1}){
            Lot("last house "+s,s,47.81f,3.58f);
            int c=s==1?0xcb593c:0xf2ddae;
            Panel(-4.347f,4.347f,-1,4.1f,-3.08f,8,c);
            Panel(-4.343f,4.343f,-1,1.033f,0,.447f,obsidian,lava);
            Panel(-4.343f,4.343f,1.033f,1.177f,.078f,.61f,0xc49269,cantera);
            MxWindow(.671f,2.133f,-3.08f,4.37f,2.28f,4,iron,true);
            for(int j=-3;j<=3;j++)Agave(new V(j*1.16f,1.15f,-.199f),R(.433f,.807f));
            Vine(2.94f*s,1.343f,-.034f,.697f,0xb62c49);
            Cypress(new V(-2.652f*s,.615f,-1.37f),6.25f,.681f);
            Finish();
        }
        Begin("MX low rail",0,G(52),52);
        B(0,-.253f,.079f,7.3f,.684f,.303f,obsidian,lava);
        for(int s=-1;s<=1;s+=2){
            B(s*3.019f,.367f,-.052f,1.29f,1.06f,.426f,s<0?marfil:almagre,stuccoMX);
            B(s*3.019f,.915f,-.06f,1.328f,.091f,.488f,0xab8769,cantera);
        }
        for(int j=-4;j<=4;j++)B(.581f*j,.52f,-.035f,.034f,.949f,.061f,iron,metal);
        B(0,.994f,-.031f,4.852f,.069f,.092f,0x64402b,cedar);
        B(0,.493f,-.031f,4.852f,.019f,.021f,iron,metal);
        Finish();
    }
}
