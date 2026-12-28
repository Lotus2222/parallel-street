using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        const int stone=140,wall=141,oak=142,rail=143,pane=144,glow=145,brass=146,slate=147,tiles=148,
            splash=149,pool=150,hedge=151,marble=152,bronze=153,opalGlass=154,lawn=155,path=156,facade=157,brickwork=158,signalRed=159;
        const int pale=0xf5dfae,ivoryStone=0xe8cb9d,sand=0xcba87e,shadow=0x684735,wrought=0x322d28,
            antique=0xc69247,basalt=0x25262b,night=0x24252e,lacquer=0x162329,honey=0xf5bc5e,creamLight=0xffdc98,
            paper=0xedece6,red=0xc63a28,yellow=0xf4b211,blue=0x15559e,lead=0x222933;
        const float grade=-3.744f;

        public static void Create(Transform fontana,Transform luma,Transform werk){
            Random.InitState(1628);Fontana(fontana);
            Random.InitState(1931);Luma(luma);
            Random.InitState(1926);Werk(werk);
        }

        static void Lot(string name,int side,float z,float face){
            Begin(name,side*face,G(z),z,-90*side);
        }
        static void Span(V a,V b,float width,float thick,int c,int k=rail){
            V axis=(b-a)*.5f,perp=V.Cross(axis,V.forward).normalized;
            Box((a+b)*.5f,axis,perp*(width*.5f),V.forward*(thick*.5f),c,k);
        }
        public static void Number14(float x,float y,float z,float size,int c,int k){
            void Line(float a,float b,float u,float v){
                Span(new V(x-a*size,y+b*size,z),new V(x-u*size,y+v*size,z),size*.103f,.018f,c,k);
            }
            Line(-.624f,.21f,-.356f,.485f);Line(-.375f,.503f,-.375f,-.5f);
            Line(.431f,.477f,-.005f,-.156f);Line(-.034f,-.15f,.628f,-.15f);Line(.412f,.5f,.412f,-.49f);
        }
        static void Pane(float x,float y,float z,float w,float h,int count,int rows,int c,int glassColor,int kind=pane,float bar=.047f){
            B(x,y,z,w,h,.077f,glassColor,kind);
            for(int i=0;i<=count;i++)B(x+(i/(float)count-.5f)*w,y,z+.063f,bar,h+.064f,.087f,c,rail);
            for(int j=0;j<=rows;j++)B(x,y+(j/(float)rows-.5f)*h,z+.063f,w+.027f,bar,.088f,c,rail);
        }
        static V At(float x,float y,float z)=>new V(x,y,z);
        static V Polar(float a)=>new V(Mathf.Cos(a),0,Mathf.Sin(a));
        const float tau=Mathf.PI*2;
        static void Disc(V p,float r,float h,int c,int k=stone,int n=32){
            Tube(p-V.up*(h*.5f),p+V.up*(h*.5f),r,c,k,n,-1,true);
        }
        static void GlazePot(V p,float s,int color,bool flowers){
            Tube(p,p+V.up*(s*.409f),s*.165f,color,tiles,13,s*.251f,true);
            Disc(p+V.up*(s*.402f),s*.274f,s*.068f,color,tiles,14);
            Disc(p+V.up*(s*.441f),s*.241f,.027f,0x574233,wall,14);
            V q=p+V.up*s*.6f;
            Bush(q,new V(.254f,.192f,.25f)*s,0x436836,125,s*.71f);
            if(!flowers)return;
            for(int i=0;i<13;i++){
                V bud=q+V.up*s*R(.14f,.242f)+Polar(2.403f*i)*R(.094f,.273f)*s;
                Pod(bud,.061f*s,.058f*s,.057f*s,Pick(0xd54031,0xb63326,0xe3694d),leaf,7);
                Pod(bud+V.up*.053f*s,.026f*s,.019f*s,.023f*s,0xffb154,leaf,6);
            }
        }
        static void Border(float x,float y,float z,float w,float d,float h,int color){
            B(x,y+h*.5f,z,w,h,d,color,hedge);
            int count=Mathf.Min(65,Mathf.CeilToInt(Mathf.Max(w,d)*1.7f));
            for(int j=0;j<count;j++){
                float u=(j+.5f)/count-.5f;
                V p=new V(x+(w>d?u*w:0),y+h,z+(w>d?0:u*d));
                Bush(p,new V(Mathf.Min(w*.45f,.426f),.094f,Mathf.Min(.426f,d*.44f)),color,19,.72f);
            }
        }
        static void LowerTree(V p,float h,int tint){
            Tube(p,p+V.up*(h*.72f),.125f,0x584b34,oak,9,.061f);
            for(int j=0;j<10;j++){
                V direction=Polar(2.399f*j);
                V crown=p+direction*h*(.281f-.0187f*j)+V.up*h*(.554f+.041f*j);
                Tube(p+V.up*(h*.39f),crown,.057f,0x56452e,oak,7,.021f);
                var col=Tone(tint,R(.79f,1.25f));
                Pod(crown,h*.149f,h*.145f,h*.159f,col,hedge,9);
                Bush(crown,V.one*h*.181f,col,138,h*.397f);
            }
        }
        // Tie the ends of the shared street to each world's court. The last stretch
        // narrows into a balcony, with returns that also cover the sideways view.
        static void Platform(string tag,int c,int k,float bottom,int groundColor,int paving,bool inset=false){
            Begin(tag+"   Overlook foundation");
            B(0,bottom-1,73,398,1.996f,348,groundColor,paving);
            B(0,(bottom+grade)*.5f-.068f,16.94f,110,grade-bottom+.028f,70.42f,c,k);
            B(0,grade-.182f,52.09f,110,.34f,.457f,c,k);
            for(int s=-1;s<=1;s+=2){
                Strip(8.97f*s,55.16f*s,-15.1f,52,-.019f,groundColor,paving);
                if(inset)continue;
                for(int j=0;j<7;j++){
                    float z=-9.84f+j*9.81f;
                    B(s*9.04f,G(z)+1.15f,z,2.54f,5.41f,10.12f,c,k);
                    B(s*9.04f,G(z)+3.87f,z,2.69f,.22f,10.23f,c,k);
                }
                B(s*6.113f,G(47.7f)+.204f,47.7f,1.14f,1.593f,8.85f,c,k);
                B(s*6.113f,G(47.7f)+1.03f,47.7f,1.29f,.145f,8.97f,c,k);
            }
            if(!inset){
                B(0,1.61f,-14.064f,27,2.17f,.56f,c,k);
                B(0,2.68f,-14.064f,27,.159f,.635f,c,k);
            }
            Finish();
        }
        static void StreetSide(int s,float x,float z0,float z1,float height,float width,int c,int k){
            V a=P(x*s,z0,height/2-.017f),b=P(x*s,z1,height/2-.017f);
            Box((a+b)/2,V.right*width*.5f,V.up*height*.5f,(b-a)*.5f,c,k);
        }
    }
}
