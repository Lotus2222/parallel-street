using UnityEngine;
using V = UnityEngine.Vector3;

public static partial class BuildLane
{
    const int dark=0x343f48, chalk=0xe1decd;
    static void Window(float x,float y,float z,float w,float h,int frame, bool door=false){
        int glassColor=Pick(0x355162,0x364958,0x1a303d,0x33444e,0x405566);
        int curtain=Pick(0xb4afa0,0xa5a59e,0x8ea9a5,0xb8afa9,0x92897a);
        B(x,y,z+.025f,w+.13f,h+.115f,.09f,0x535657);
        B(x,y,z+.076f,w,h,.027f,glassColor,glass);
        if(R()<.83f){
            float width=R(.09f,.48f)*w;
            for(int s=-1;s<=1;s+=2){
                float cx=x+s*(w-width)*.5f;
                B(cx,y,z+.096f,width,h,.011f,Tone(curtain,.78f),glass);
                if(w>1.4f) for(int j=0;j<5;j++)
                    B(cx-width*.5f+width*(j+.5f)/5,y,z+.104f,.042f,h,.01f,Tone(curtain,.65f),glass);
            }
        }
        for(int j=-1;j<=1;j++)B(x+w*.5f*j,y,z+.14f,j==0?.045f:.067f,h+.05f,.07f,frame,metal);
        for(int j=-1;j<=1;j+=2)B(x,y+j*h*.5f,z+.13f,w+.11f,.066f,.1f,frame,metal);
        if(door || R()<.25f)B(x,y-h*.13f,z+.146f,w,.04f,.048f,frame,metal);
        if(!door)B(x,y-h*.5f-.065f,z+.106f,w+.23f,.085f,.25f,0xb6b3a7);
    }
    static void Rail(float x,float y,float z,float length,float height,int color,float gap=.145f){
        int count=Mathf.Max(2,Mathf.CeilToInt(length/gap));
        B(x,y+height,z,length+.054f,.052f,.07f,color,metal);
        B(x,y+.11f,z,length,.038f,.044f,color,metal);
        for(int j=0;j<=count;j++){
            float a=j%8==0||j==count?.049f:.022f;
            B(x-length*.5f+j*length/count,y+height*.5f,z,a,height,.038f,color,metal);
        }
    }
    static void Cloth(float x,float y,float z,float w,float h,int c){
        V at=new V(x-w*.5f,y,z);
        const int folds=16;
        for(int j=0;j<folds;j++){
            V A(float t)=>at+new V(w*t,-.028f*Mathf.Sin(Mathf.PI*t),.018f*Mathf.Cos(27*t));
            V D(float t)=>A(t)+new V(.014f*Mathf.Sin(t*12),-h+.033f*Mathf.Sin(t*8),.082f+.065f*Mathf.Cos(20*t));
            float a=(float)j/folds,b=(float)(j+1)/folds;
            int n=pts.Count; V normal=V.Cross(D(a)-A(a),A(b)-A(a)).normalized;
            Pt(A(a),normal,c,fabric);Pt(D(a),normal,c,fabric,2);Pt(D(b),normal,c,fabric,2);Pt(A(b),normal,c,fabric);
            Tri(n,n+1,n+2);Tri(n+2,n+3,n);
        }
        for(int i=-1;i<=1;i+=2)B(x+w*.41f*i,y+.014f,z,.042f,.087f,.037f,0x798889);
    }
    static void AC(float x,float y,float z){
        int c=Pick(0xc2bfb1,0xd5cdb5,0xbbbdb5);
        B(x,y,z+.2f,.81f,.54f,.39f,c);
        B(x+.27f,y+.14f,z+.41f,.12f,.049f,.024f,0x577382);
        Tube(new V(x-.091f,y,z+.385f),new V(x-.091f,y,z+.403f),.216f,0x475355,0,26,-1,true);
        for(int j=-5;j<=5;j++)B(x-.091f,y+j*.036f,z+.413f,2*Mathf.Sqrt(.043f-j*j*.001296f),.016f,.013f,0xaaa99f);
        for(int j=-1;j<=1;j+=2)B(x+j*.29f,y-.295f,z+.19f,.046f,.045f,.45f,0x72726d);
        B(x+.403f,y+.25f,z+.083f,.04f,.77f,.063f,0xd0c9b9);
    }
    // A reed shade on the sun-facing side.
    static void Sudare(float x,float y,float z,float w,float length){
        B(x,y-length*.5f,z,w,length,.038f,0xb6986b);
        for(float t=.015f;t<length;t+=.034f)
            B(x,y-t,z+.024f,w,.011f,.015f,Tone(0x946f43,1+.12f*Mathf.Sin(t*37)));
        for(int i=-1;i<=1;i+=2)
            B(x+i*.33f*w,y-length*.5f,z+.03f,.012f,length,.012f,0x6f563c);
        Tube(new V(x-w*.51f,y-length,z),new V(x+w*.51f,y-length,z),.053f,0x9f7c4f,0,10,-1,true);
    }
    static readonly int[] numeral={63,6,91,79,102,109,125,7,127,111};
    static void Address(int id,float x,float y,float z){
        // From the street +X on each facade reads from right to left.
        // The west side takes odd numbers, the east side even numbers.
        int number=id<6?11+id*2:12+(id-6)*2;
        B(x,y,z,.238f,.116f,.027f,0x244761);
        B(x+.075f,y,z+.015f,.052f,.061f,.006f,0x86a9b4);
        for(int i=0;i<2;i++){
            int val=number/(i==0?10:1)%10;
            float u=x-(i==0?-.002f:.067f);
            for(int j=0;j<7;j++){
                if((numeral[val]&(1<<j))==0)continue;
                bool bar=j==0||j==3||j==6;
                float a=bar?0:(j<3?.02f:-.02f);
                float b=bar?(j==0?.034f:j==3?-.034f:0):(j==1||j==5?.017f:-.017f);
                B(u-a,y+b,z+.015f,bar?.042f:.008f,bar?.007f:.035f,.007f,0xf5f1df);
            }
        }
    }
    static void Roof(float w,float d,float y,float z,int style,int body){
        int col=Pick(0x4c555f,0x505967,0x495762,0x6f6962);
        if(style!=1){
            B(0,y,z,w+.46f,.21f,d+.46f,Tone(body,1.04f));
            B(0,y+.22f,z,w,.3f,d,body);
            B(0,y+.395f,z,w+.19f,.07f,d+.19f,0x8e9290,metal);
            B(w*.16f,y+.96f,z-.9f,2.3f,1.36f,2.7f,Tone(body,.9f));
            B(w*.16f,y+1.68f,z-.9f,2.5f,.13f,2.95f,0x93908b);
            if(R()<.6f){
                float a=-w*.29f;
                Tube(new V(a,y,z),new V(a,y+2.53f,z),.023f,dark);
                B(a,y+2.5f,z,1.27f,.029f,.03f,dark);
                for(int i=-2;i<3;i++)B(a+i*.26f,y+2.51f,z,.025f,.024f,.69f+i*.09f,dark);
            }
        }else{
            float rise=1.34f;
            B(0,y-.03f,z,w+.93f,.16f,d+1.08f,0x918578);
            for(int s=-1;s<=1;s+=2){
                Box(new V(0,y+rise*.5f+.08f,z+s*(d+1.14f)*.25f),V.right*(w*.5f+.57f),V.up*.074f,
                    new V(0,-rise*s/2,(d+1.14f)*.25f),col,tile);
                float a=w*.5f*s;
                Face(new V(a,y,z-d*.5f-.15f),new V(a,y+rise,z),new V(a,y,z+d*.5f+.15f),body);
                B(0,y,z+s*(d*.5f+.56f),w+1.11f,.12f,.1f,col,metal);
            }
            B(0,y+rise+.14f,z,w+1.23f,.18f,.23f,col);
        }
    }
    static void Wall(float start,float end,float face,float h,int col,bool rails=false){
        // End the last two garden walls at the inside of the overlook.
        float distance=51.83f-group.position.z;
        if(group.right.z>0)end=Mathf.Min(end,distance);
        else start=Mathf.Max(start,-distance);
        if(end-start<.05f)return;
        float len=end-start,center=(start+end)*.5f;
        int parts=Mathf.CeilToInt(len/2.9f);
        for(int u=0;u<parts;u++){
            float w=len/parts;
            float x=start+w*(u+.5f);
            float y=G(group.TransformPoint(new V(x,0,face)).z)-group.position.y;
            B(x,y+(h-.4f)*.5f,face,w-.008f,h+.4f,.16f,col,brick);
            B(x,y+h,face,w,.072f,.227f,Tone(col,1.06f));
            if(rails)Rail(x,y+h,face,w,.57f,0x596665,.16f);
            if(u>0)B(x-w*.5f,y+h*.5f-.1f,face,.21f,h+.31f,.234f,Tone(col,.93f));
        }
        Hit(center,.68f,face,len,2.4f,.22f);
    }
    static void Side(float w,float d,float baseY,float front,int floors,int frame){
        for(int a=-1;a<=1;a+=2)for(int floor=0;floor<floors;floor++){
            float y=baseY+1.57f+floor*2.91f;
            for(int j=0;j<2;j++){
                float z=front-d*(j==0?.28f:.74f), x=a*(w*.5f+.033f);
                B(x,y,z,.1f,1.29f,1.5f,frame);
                B(x+a*.067f,y,z,.038f,1.17f,1.37f,0x334752,glass);
                B(x+a*.102f,y,z,.042f,1.24f,.049f,frame);
                B(x,y-.68f,z,.33f,.075f,1.64f,0xa9a99f);
            }
        }
    }
    static void Home(int id,int side,float at,float w,float border,float setback,int levels,int style,int body,int frame,int fence,bool laundry,bool hedge=false){
        Begin("House-"+id,side*border,G(at),at,-90*side);
        const float unit=2.91f;
        float front=-setback, d=6.95f,y0=.46f,H=unit*levels+y0,half=w*.5f;
        float gate=-half+1.14f;
        B(0,H*.5f-.55f,front-d*.5f,w,H+1.1f,d,body);
        B(0,-.06f,front+.02f,w+.084f,1.035f,.068f,0x88877e);
        Side(w,d,y0,front,levels,frame);
        Roof(w,d,H,front-d*.5f,style,body);
        int rail=(style==1?frame:Pick(0x486662,0x55676a,0x677882,0xb3b0a5));
        for(int i=0;i<levels;i++){
            float y=y0+unit*i;
            if(i==0){
                // Close any view past the foundations at the back of the plot.
                B(0,.12f,-5.35f,w+1.36f,2.64f,.25f,Tone(fence,.75f),brick);
                B(gate,y+1.087f,front+.063f,1.23f,2.24f,.14f,0x433f3a);
                B(gate,y+1.035f,front+.147f,1.05f,2.06f,.076f,frame);
                B(gate,y+1.44f,front+.2f,.81f,.97f,.04f,0x334147,glass);
                if(id%2==1)for(int k=-3;k<=3;k++)B(gate+.107f*k,y+1.44f,front+.229f,.026f,.989f,.029f,frame);
                B(gate-.06f,y+.746f,front+.197f,.36f,.071f,.055f,0xbebdb4,metal);
                B(gate-.06f,y+.724f,front+.227f,.314f,.021f,.021f,0x313e43);
                B(gate,y+.11f,front+.19f,.98f,.13f,.044f,0x9ca29c,metal);
                B(gate+.37f,y+.97f,front+.247f,.046f,.22f,.066f,0xd6c7a4,metal);
                B(gate,y+2.36f,front+.46f,1.88f,.13f,1.14f,rail);
                B(gate+.74f,y+1.42f,front+.059f,.18f,.335f,.12f,0x807969,metal);
                B(gate+.74f,y+1.5f,front+.129f,.127f,.083f,.032f,0xdcd6bf);
                for(int j=0;j<5;j++)B(gate,y-.48f-j*.125f,front+.365f+j*.25f,1.46f,.87f,.44f,0xaca99d);
            }else Window(gate,y+1.54f,front,1.13f,1.36f,frame);
            int bays=w>8.6f?3:2;
            bool balcony=i>0&&(style==0||style==1&&i==1||style==2&&i%2==0);
            float W=w-2.37f,bay=W/bays;
            for(int j=0;j<bays;j++){
                float cx=half-.12f-bay*(j+.5f);
                Window(cx,y+(balcony?1.14f:1.56f),front,bay*(style==0?.79f:.702f),balcony?2.09f:1.31f,frame,balcony);
                if(i==0 && ((id==1&&j==0)||(id==3&&j!=1)||(id==10&&j==0)))
                    Sudare(cx,y+2.263f,front+.247f,bay*.715f,j==0?.81f:1.28f);
                if(i==0 && j==1 && (id==4||id==8||id==3)){
                    B(cx,y+.98f,front+.305f,bay*.76f,.067f,.302f,Tone(body,.72f));
                    B(cx,y+1.074f,front+.44f,bay*.76f,.163f,.07f,0x96694e);
                    var state=Random.state;
                    for(int v=-2;v<=2;v++) Bush(new V(cx+.136f*bay*v,y+1.18f,front+.298f),new V(.198f,.16f,.115f),0x658b42,23,.6f);
                    Random.state=state;
                }
                if(!balcony && style==1){
                    B(cx,y+2.357f,front+.214f,bay*.9f,.074f,.56f,0x5c6767,metal);
                }
            }
            if(style==0||style==2)B(0,y+.01f,front+.04f,w+.045f,.126f,.115f,Tone(body,.907f));
            if(balcony){
                float span=W-.21f,x=1.076f,z=front+1.07f;
                B(x,y,front+.54f,span+.16f,.172f,1.154f,Tone(body,.96f));
                B(x,y-.058f,z,.5f+span-.34f,.071f,.078f,Tone(body,.71f));
                if(style==0&&id%3==1){
                    B(x,y+.485f,z,span,.835f,.13f,Tone(body,.93f));
                    B(x,y+.954f,z,span,.047f,.158f,rail,metal);
                }else if(id==2||id==5||id==7||id==9||id==11)
                    ScreenRail(x,y+.05f,z,span,1.03f,rail,id==2||id==7);
                else Rail(x,y+.05f,z,span,1.03f,rail);
                for(int a=-1;a<=1;a+=2){
                    float u=x+a*span*.5f;
                    B(u,y+.6f,front+.58f,.06f,.052f,1.02f,rail,metal);
                    B(u,y+1.083f,front+.58f,.06f,.052f,1.02f,rail,metal);
                    if(style==0) B(u,y+1.48f,z-.06f,.11f,unit,.14f,Tone(body,.9f));
                    else B(u,y+.55f,z,.06f,1.04f,.06f,rail,metal);
                }
                if(laundry&&i==1){
                    float yy=y+2.06f;
                    for(int a=-1;a<=1;a+=2)B(x+a*(span*.5f-.18f),yy,front+.47f,.034f,.037f,1.06f,rail);
                    B(x,yy,front+.87f,span,.027f,.026f,0x8b8881,metal);
                    Cloth(x-.52f,yy,front+.88f,1.46f,1.08f,0xf9f6e9);
                    Cloth(x+.61f,yy,front+.88f,.56f,.78f,0x86aabb);
                    Cloth(x+1.22f,yy,front+.88f,.421f,.92f,0xe4e0d4);
                }else if(R()<.52f)AC(x+.5f*span-.56f,y+.401f,front);
            }else if(!balcony && i==0 && style!=0)AC(half-1.4f,y+.45f,front);
        }
        for(int a=-1;a<=1;a+=2){
            float x=a*(half-.154f);
            Tube(new V(x,-.32f,front+.21f),new V(x,H,front+.21f),.059f,Tone(body,.74f));
            for(int j=0;j<levels;j++)B(x,j*unit+1,front+.18f,.147f,.04f,.192f,0x6c7574);
        }
        float wallTop=style==1?1.26f:.61f;
        Wall(-half-.27f,gate-.79f,0,wallTop,fence);
        Wall(gate+.84f,half+.27f,0,wallTop,fence,style==0);
        B(gate+.92f,.485f,.01f,.28f,1.927f,.28f,fence);
        B(gate+.92f,1.456f,.01f,.34f,.082f,.34f,Tone(fence,1.03f));
        Address(id,gate+.92f,1.18f,.168f);
        Hit(0,1,front,w,3,.47f);
        Hit(gate,.5f,front+.75f,1.55f,2,1.45f);
        if(hedge){
            for(float u=gate+1.37f;u<half;u+=.61f)
                Bush(new V(u,.994f,-.832f),new V(.74f,.68f,.56f),0x59813f,58);
        }
        if(id==1||id==4||id==9){
            float x=gate+1.36f;
            B(x,.267f,.126f,.083f,1.56f,.072f,0x5e5c54,metal);
            B(x,.82f,.187f,.415f,.405f,.235f,0xa94731,metal);
            B(x,1.033f,.206f,.46f,.056f,.29f,0xc45438,metal);
            B(x,.951f,.314f,.32f,.043f,.018f,0x482f28);
            B(x,.819f,.314f,.182f,.061f,.016f,0xded7c1);
        }
        Finish();
    }
}
