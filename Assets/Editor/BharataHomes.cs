using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Bharata {
        static void LaneHouses(){
            Begin("BA Red earth");
            for(int side=-1;side<=1;side+=2){
                Box(At(side*16.52f,18.62f,-1.21f),X*13.55f,Y*1.184f,D*33.37f,0xac633c,soil);
                Box(At(side*3.895f,18.52f,-.226f),X*.931f,Y*.203f,D*33.39f,0xc67b4a,soil);
                Box(At(side*13.69f,17.8f,.33f),X*.268f,Y*1.6f,D*34,0xb2784b,mortar);
                for(int i=0;i<8;i++){
                    float z=-11.31f+i*8.69f;
                    V p=At(side*18.655f,z);
                    float h=R(3,6);
                    Block(p+Y*(h*.5f-.656f),8,h+1.31f,7.32f,Pick(cream,clay,ocher),mortar);
                    Course(p+Y*h,8.78f,1.68f,8.024f,2.96f,Pick(rust,laterite,umber),terra);
                }
            }
            Finish();
            // side, centre along the slope, setback, frontage, eaves, wall, sunshade
            House(1,-8.26f,5.37f,8.6f,4.58f,0xe4bb86,indigo);
            House(1,3.49f,4.44f,8.28f,3.69f,0xffe7bc,0,true);
            House(1,12.23f,5.42f,6.34f,4.87f,0xd38a4e,lac);
            House(1,32.85f,5.82f,7.01f,3.54f,0xd98c62,saffron);
            House(1,41.06f,6.31f,6.31f,4.63f,0xffebc9,indigo);
            House(-1,-9.38f,4.89f,7.98f,3.8f,0xf0c68d,0);
            House(-1,.98f,5.07f,8.13f,4.37f,0xf3d0a2,lac);
            House(-1,10.21f,4.79f,7.46f,3.61f,0xe09b62,0);
            House(-1,20.62f,7.65f,8.26f,3.78f,0xffe4b4,saffron);
            House(-1,30.51f,5.62f,7.26f,4.21f,0xf4d9ae,indigo);
            House(-1,41.17f,7.13f,7.83f,4.18f,0xc57a4a,0);
        }
        static void House(int s,float z,float x,float w,float h,int c,int shade,bool home=false){
            Begin(home?"BA Fourteen":"BA House "+s+" "+RoundToInt(z*100),x*s,G(z),z,-90*s);
            V wall=new V(0,(h-1.346f)*.5f,-3.19f);
            Block(wall,w,h+1.346f,6.38f,c,mortar,.041f);
            Mass(group.TransformPoint(wall),X*(w*.5f),Y*((h+1.35f)*.5f),Z*3.19f,mortar);
            float por=Min(1.865f,x-3.15f);
            Block(new V(0,-.42f,por*.449f),w+.08f,1.535f,por+ .126f,0xa36039,granite);
            Block(new V(0,.349f,por*.46f),w+.178f,.132f,por+.146f,0xe5b580,granite,.028f);
            for(int i=0;i<2;i++)Block(new V(0,.074f-.177f*i,por+.078f+i*.272f),2.1f+.31f*i,.616f,.314f,0xc8905e,granite,.017f);
            // Four independent mouldings, not two paints on coincident faces.
            Block(new V(0,.654f,.019f),w-.016f,.47f,.074f,rust,painted,.009f);
            Block(new V(0,.939f,.037f),w+.036f,.122f,.102f,cream,painted,.012f);
            Block(new V(0,1.018f,.027f),w-.012f,.037f,.087f,rust,painted,.006f);
            Block(new V(0,h-.413f,.022f),w-.015f,.124f,.088f,cream,painted,.009f);
            PlankDoor(home);
            for(int i=-1;i<=1;i+=2){
                WindowBay(new V(w*.321f*i,1.92f,.038f),i,home);
                V post=new V(i*(w*.5f-.252f),.371f,por-.21f);
                Timber(post,h-.554f);
                if(!home&&h>4.02f&&shade>0)Timber(new V(i*1.342f,.391f,por-.212f),h-.573f);
            }
            Block(new V(0,h-.228f,por-.197f),w+.51f,.256f,.25f,walnut,wood,.027f);
            Block(new V(0,h-.112f,por-.055f),w+.58f,.077f,.224f,Shade(rust),painted);
            TiledRoof(w,h,por);
            if(!home){
                for(int j=-1;j<=1;j+=2){
                    float f=w*.489f*j;
                    Block(new V(f,h*.55f,.028f),.166f,h*.86f,.116f,0xc3753f,painted);
                    for(int i=0;i<4;i++)LotusWheel(new V(f,1.311f+.42f*i,.112f),.075f,6,white,painted);
                }
            }
            if(shade!=0)Awning(w,x,shade,Max(3.022f,h-.702f),s);
            for(int j=-1;j<=1;j+=2){
                if(j==1&&home)continue;
                V shelf=new V((w*.5f-.793f)*j,.419f,.524f);
                Pot(shelf,.284f,.538f,j>0?copper:clay,j>0?metalwork:vessel);
                Pot(shelf-X*j*.522f+Z*.193f,.204f,.316f,Shade(rust),vessel);
            }
            if(home){
                V l=new V(1.444f,2.027f,.131f);
                Block(l,.821f,.658f,.09f,brass,metalwork,.031f);
                Block(l+Z*.056f,.754f,.591f,.056f,0x203d44,painted,.019f);
                Trio.Number14(l.x,l.y,l.z+.105f,.388f,white,letter);
                for(int i=-1;i<=1;i+=2)ShrineLamp(new V(i*1.026f,.404f,.679f),.624f);
                Garland(new V(-1.44f,3.112f,.273f),new V(1.44f,3.112f,.273f),.35f);
                Garland(new V(-3.74f,3.303f,por-.051f),new V(-.04f,3.303f,por-.051f),.412f);
                Garland(new V(.04f,3.303f,por-.051f),new V(3.74f,3.303f,por-.051f),.412f);
            }
            Finish();
        }
        static void Timber(V p,float h){
            Block(p+Y*.142f,.364f,.315f,.364f,caramel,granite,.039f);
            Block(p+Y*.432f,.257f,.303f,.257f,cedar,wood,.014f);
            Tube(p+Y*.546f,p+Y*(h-.404f),.119f,walnut,wood,10,.085f);
            for(int i=0;i<2;i++){
                V q=p+Y*(i==0?.534f:h-.507f);
                Turn(q,1,cedar,wood,10,0,.163f,.067f,.16f,.096f,.116f,.164f,.109f);
                Tube(q+Y*.028f,q+Y*.048f,.164f,saffron,painted,10);
            }
            Block(p+Y*(h-.232f),.237f,.479f,.238f,cedar,wood,.018f);
            for(int t=-1;t<=1;t+=2)Edge(p+Y*(h-.59f),p+Y*(h-.04f)+X*t*.521f,.115f,walnut,wood,.187f);
            Block(p+Y*(h-.09f),.691f,.166f,.384f,walnut,wood,.016f);
        }
        static void PlankDoor(bool home){
            int c=home?0x286456:Pick(cedar,0x285551,0x80442d,0x553626);
            Block(new V(0,1.61f,.051f),1.856f,2.438f,.126f,walnut,wood,.025f);
            for(int j=0;j<8;j++)Block(new V((j-3.5f)*.18f,1.5f,.14f),.174f,2.17f,.091f,Shade(c),wood,.007f);
            for(int i=-1;i<=1;i+=2){
                Block(new V(.825f*i,1.543f,.185f),.186f,2.271f,.21f,cedar,wood,.025f);
                Block(new V(.729f*i,1.538f,.252f),.038f,2.262f,.121f,ocher,painted);
                for(int j=0;j<4;j++){
                    V p=new V(i*.358f,.532f+.642f*j,.194f);
                    Block(p,.677f,.1f,.064f,Tone(c,.774f),wood,.011f);
                    for(int t=-1;t<=1;t+=2)Tube(p+X*t*.241f,p+X*t*.241f+Z*.054f,.026f,brass,metalwork,7,.018f,true);
                }
                V pull=new V(i*.151f,1.602f,.247f);
                Tube(pull-Z*.069f,pull,.067f,brass,metalwork,11,-1,true);
                Ellipse(pull+Z*.017f-Y*.067f,X*.049f,Y*.073f,.011f,brass,metalwork,13);
            }
            Block(new V(0,2.684f,.15f),2.004f,.284f,.329f,cedar,wood,.019f);
            for(int j=-3;j<=3;j++)LotusWheel(new V(j*.265f,2.687f,.321f),.103f,8,home?brass:ocher,painted);
            Block(new V(0,2.874f,.139f),2.221f,.098f,.388f,walnut,wood,.017f);
        }
        static void WindowBay(V p,int s,bool home){
            Block(p,1.432f,1.58f,.12f,walnut,wood,.034f);
            V u=X*.602f,v=Y*.656f,q=p+Z*.087f;
            Quad(q-u-v,q+u-v,q+u+v,q-u+v,0x302321,glass);
            int color=home?teal:Pick(0x934625,0x445f4c,0x2e5552);
            for(int j=-1;j<=1;j+=2){
                Block(p+X*.663f*j+Z*.124f,.125f,1.478f,.187f,cedar,wood,.018f);
                Block(p+Y*.733f*j+Z*.107f,1.621f,.135f,.322f,cedar,wood,.024f);
            }
            for(int j=-2;j<=2;j++)Tube(p+X*j*.219f-Y*.62f+Z*.124f,p+X*j*.219f+Y*.627f+Z*.124f,.022f,cedar,wood,7);
            Block(p+Y*.329f+Z*.14f,1.258f,.047f,.114f,cedar,wood);
            for(int k=0;k<5;k++)Block(p+X*s*(.779f+.11f*k)+Z*.097f,.103f,1.364f,.086f,Shade(color),wood,.006f);
            for(int j=-1;j<=1;j+=2)Block(p+X*s*.999f+Y*j*.481f+Z*.146f,.565f,.083f,.06f,walnut,wood);
            Block(p-Y*.828f+Z*.154f,1.809f,.094f,.446f,sand,granite,.018f);
        }
        static void TiledRoof(float w,float h,float por){
            float z=(por-6.23f)*.5f,span=por-z+.513f,rise=1.647f,half=w*.5f+.34f;
            V top=new V(0,h+rise,z);
            for(int side=-1;side<=1;side+=2){
                V v=new V(0,-rise,span*side),n=new V(0,span,rise*side).normalized;
                Box(top+v*.5f-n*.083f,X*half,n*.078f,v*.5f,umber,wood);
                int rows=CeilToInt(v.magnitude/.412f),nTiles=CeilToInt(half*2/.213f);
                for(int j=0;j<rows;j++){
                    V a=top+v*(j/(float)rows)+n*.046f;
                    Box(a+v*(.53f/rows),X*half,n*.036f,v*(.537f/rows)+n*.012f,Pick(0xaf4d2c,0xaf4c26,0xc76136),terra);
                }
                for(int i=0;i<=nTiles;i++){
                    V a=top+X*half*(2f*i/nTiles-1)+n*.066f;
                    Tube(a,a+v*1.012f,.068f,Shade(clay,.216f),terra,7,.08f,true);
                    if(i%3==0)Edge(a-n*.233f+v*.603f,a-n*.233f+v*.988f,.1f,walnut,wood,.146f);
                }
                Face(top+X*side*(half-.45f),new V(side*(half-.45f),h,z-span),new V(side*(half-.45f),h,z+span),rust,terra);
            }
            Tube(top-X*(half+.12f),top+X*(half+.12f),.164f,laterite,terra,11,-1,true);
        }
    }
}
