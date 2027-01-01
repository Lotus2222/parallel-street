using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Arles {
        static void Pendant(V top,float h,bool hanging){
            V p=top-Y*h;
            HaloPoint(group.TransformPoint(p),hanging?-.78f:-.66f);
            if(!hanging){
                Tube(top-Z*.67f,top,.043f,midnight,Metal);
                Tube(top-Z*.67f-Y*.47f,top-Z*.08f,.032f,midnight,Metal);
            }
            Tube(top,p+Y*.315f,.018f,midnight,Metal,6);
            Tube(p+Y*.298f,p+Y*.118f,.055f,0x733613,Metal,12,.314f,true);
            Tube(p+Y*.115f,p+Y*.091f,.32f,0xffff94,Glow,14,.306f,true);
            Oval(p,X*.172f,Y*.217f,Z*.172f,0xffffc2,Glow,13,8);
            Tube(p-Y*.22f,p-Y*.251f,.055f,0x905120,Metal,9,.04f,true);
        }
        // Hand-lettered fascia cut in slender raised strokes.
        static void Lettering(V p,V axis,float h,string title,int col){
            axis=-axis;
            float spacing=.833f*h;
            for(int i=0;i<title.Length;i++){
                V o=p+axis*((i-(title.Length-1)*.5f)*spacing);
                void Pen(params int[] path){
                    V Point(int k)=>o+axis*((k/10-3)*h*.096f)+Y*((k%10-4.5f)*h*.105f);
                    for(int j=1;j<path.Length;j++)Tube(Point(path[j-1]),Point(path[j]),h*.066f,col,Letter,7,-1,true);
                }
                switch(title[i]){
                    case 'C':Pen(68,49,19,8,1,10,50,61); break;
                    case 'A':Pen(0,29,39,60);Pen(13,53);break;
                    case 'F':Pen(0,9,69);Pen(5,45);break;
                    case 'E':case 'É':Pen(69,9,0,60);Pen(5,45);
                        if(title[i]=='É')Tube(o+Y*.641f,o+Y*.791f+axis*.182f,.048f*h,col,Letter,6,-1,true);
                        break;
                }
            }
        }
        static void Cafe(){
            const float width=14.47f,z=3.70f;
            Begin("AR Cafe de nuit",-7.93f,G(z),z,90);
            V m=new V(0,3.67f,-3.75f);
            Block(m,width,9.77f,7.5f,0x658ea1,Wall);
            Mass(group.TransformPoint(m),X*(width*.5f),Y*4.885f,Z*3.75f,Wall);
            Block(Y*2.04f,width,5.38f,.098f,0xffdf63,Wall);
            for(int side=-1;side<=1;side+=2)
                Block(X*(side*width*.5f)+Y*1.92f-Z*1.70f,.044f,5.32f,3.46f,0xefbd49,Wall);
            Block(Y*3.94f,width,.297f,.446f,0xffec73,Trim);
            Block(Y*6.486f,width,.169f,.251f,0x843222,Trim);
            for(int i=-2;i<=2;i++){
                V a=new V(i*2.708f,0,.081f);
                Bay(a+Y*7.353f,0x16454c,false,false);
                if(i==0){
                    Doorway(a+Y*.109f,0x215b4a,false);
                    continue;
                }
                if(i==2)continue;
                float sill=1.03f+i*.151f;
                V b=a+Y*(sill+1.07f);
                Block(b,1.727f,2.397f,.146f,0x834821,Wood);
                Block(b+Z*.086f,1.54f,2.241f,.072f,0x182f2a,Ink);
                Block(b+Z*.136f,1.418f,2.14f,.058f,0xe9a44c,Pane);
                for(int j=-2;j<=2;j++){
                    if(j==0)continue;
                    float h=R(.28f,.62f);
                    V foot=b-Y*1.055f+X*(.248f*j)+Z*.241f;
                    Tube(foot,foot+Y*h,.084f,Pick(0x643d22,0x243824,0x975115),Wood,8,.064f);
                    Tube(foot+Y*h,foot+Y*(h+.129f),.031f,0x283b28,Wood,6,-1,true);
                }
                Block(b+Z*.264f,.059f,2.286f,.069f,0x264139,Wood);
                Block(b+Y*.332f+Z*.257f,1.551f,.074f,.056f,0x4e3421,Wood);
                Block(a+Y*(sill-.047f)+Z*.154f,1.89f,.126f,.48f,0xcb7326,Trim);
            }
            RoofTiles(width,8.56f);
            // A three-step terrace follows the grade. Double rows of real curved-back chairs.
            for(int j=-1;j<=1;j++){
                float y=.224f+.3456f*j;
                V a=new V(4.8f*j,y,0);
                Block(a+Z*2.425f-Y*.718f,4.798f,1.368f,4.95f,0x883524,Wood);
                for(int n=0;n<18;n++){
                    V board=a+Z*(.136f+n*.272f)-Y*.017f;
                    Block(board,4.795f,.034f,.269f,Shade(0xc35d2d,.113f),Wood);
                }
                Block(a+Z*4.918f-Y*.094f,4.798f,.181f,.097f,0x91291d,Wood);
                // Keep a path to the central doorway, with uneven clusters on the two wings.
                if(j<0){
                    Bistro(a+X*-1.220f+Z*3.54f,23,0,new V(-15,0.77f,-11),new V(120,0.64f,13),new V(225,0.6f,8));
                    Bistro(a+X*1.240f+Z*3.99f,68,0,new V(20,0.55f,-13),new V(198,0.79f,-11));
                    Bistro(a+X*0.560f+Z*1.53f,7,1,new V(139,0.8f,-17),new V(36,0.75f,-8));
                }else if(j==0){
                    Bistro(a+X*-1.360f+Z*3.24f,45,0,new V(108,0.73f,12),new V(200,0.59f,4));
                    Bistro(a+X*1.191f+Z*3.842f,9,2,new V(40,0.63f,-14),new V(258,0.78f,-8));
                }else{
                    Bistro(a+X*-0.950f+Z*3.39f,61,0,new V(191,0.85f,12),new V(102,0.61f,7),new V(22,0.56f,-10));
                    Bistro(a+X*1.240f+Z*3.79f,21,0,new V(42,0.65f,-15),new V(157,0.78f,-12));
                    Bistro(a+X*0.350f+Z*1.34f,58,3,new V(170,0.61f,12),new V(7,0.8f,-5));
                }
                Pendant(a+Y*(3.931f-y)+Z*2.761f,.883f,true);
            }
            // Broad, warm sailcloth. Its edge dips slightly between the three spans.
            V CanvasPoint(float t,float f){
                float drape=Sin(PI*(t+7.2f)/4.8f);
                float y=4.993f-1.209f*f-.254f*Sin(f*PI)-.117f*drape*drape*f;
                return new V(t,y,5.08f*f);
            }
            for(int j=0;j<36;j++){
                float a=(j-18)*.4f,b=a+.4f;
                int c=Shade(0xffda53,.034f);
                for(int n=0;n<8;n++){
                    float f=n/8f,g=(n+1)/8f;
                    V p=CanvasPoint(a,f),q=CanvasPoint(a,g);
                    Quad(p,CanvasPoint(b,f),CanvasPoint(b,g),q,c,Cloth);
                    if(j%6==0)Tube(p-Y*.024f,q-Y*.024f,.028f,0xa55528,Wood,6);
                }
                V left=CanvasPoint(a,1),right=CanvasPoint(b,1);
                V bottom=left-Y*(.343f+.023f*Sin(a*3f)),end=right-Y*(.343f+.023f*Sin(b*3f));
                Quad(left,right,end,bottom,0xffbe3d,Cloth);
                Tube(bottom,end,.023f,0xb64c22,Wood,6);
            }
            Block(new V(0,3.931f,2.761f),14.362f,.126f,.073f,0x994321,Wood);
            Block(new V(0,4.967f,.018f),14.421f,.145f,.113f,0xb17932,Wood);
            for(int s=-3;s<=3;s+=2){
                V a=new V(s*2.358f,0,4.676f);
                V p=a+Y*(.224f+Sign(s)*(Abs(s)==3?.3456f:0));
                Tube(p-Y*.36f,a+Y*3.852f,.065f,0x6c3819,Metal,10);
                Tube(p-Y*.24f,p+Y*.236f,.142f,0x475447,Metal,9,.126f,true);
                for(int i=-1;i<=1;i+=2)Tube(a+Y*2.769f,a+X*.61f*i+Y*3.622f,.034f,0x90551b,Metal);
            }
            Block(new V(0,3.66f,4.716f),14.41f,.137f,.156f,0x57231a,Wood);
            // A bracket sign across the approaching line of sight, readable from both ends.
            // At the uphill end the road is 42 cm higher than the café origin.
            // Keep the entire blade above the 2.48 m clearance envelope.
            V pivot=new V(5.814f,3.755f,5.617f);
            Tube(pivot+Y*.54f-Z*.834f,pivot+Y*.54f+Z*.598f,.043f,midnight,Metal);
            Tube(pivot+Y*.54f-Z*.834f,pivot-Z*.834f-Y*.095f,.043f,midnight,Metal);
            for(int side=-1;side<=1;side+=2){
                V chain=pivot+Z*(.473f*side);
                Tube(chain+Y*.465f,chain+Y*.54f,.026f,midnight,Metal);
            }
            Block(pivot,.157f,.936f,1.346f,0x291f26,Metal,.06f);
            for(int n=-1;n<=1;n+=2){
                Block(pivot+X*.088f*n,.033f,.849f,1.242f,0xd69838,Wood);
                Lettering(pivot+X*.121f*n-Y*.052f,-Z*n,.329f,"CAFÉ",0x132347);
            }
            Finish();
            CanalSide();
        }
    }
}