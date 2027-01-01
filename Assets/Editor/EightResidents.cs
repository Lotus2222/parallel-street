using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Occupied(int i,int a){
            // Keep the layout random stream independent of the household details.
            var prior=Random.state;
            Random.InitState(79331+i*3121+a);
            switch(i){
                case 0: Tenement(a);break;
                case 1: Baths(a);break;
                case 3: Conduits(a);break;
                case 6: Conservatory(a);break;
                case 7: Forager(a);break;
            }
            Random.state=prior;
        }
        static float Pad(float x)=>G(x*Sign(local.MultiplyVector(V.right).z));
        static void WallLamp(V p,int c,bool round){
            B(p.x,p.y,p.z-.135f,.142f,.232f,.22f,c,rail);
            Disc(p+V.up*.212f,.137f,.052f,c,rail,12);
            Disc(p-V.up*.189f,.116f,.047f,c,rail,12);
            if(round)Pod(p,.157f,.241f,.157f,0xffdea1,glow,14);
            else{
                Disc(p,.101f,.348f,0xffd998,glow,8);
                for(int k=0;k<4;k++){
                    V start=p+Polar(k*PI/2+.785f)*.105f;
                    Tube(start-V.up*.183f,start+V.up*.201f,.011f,c,rail,6);
                }
            }
        }
        static void Newel(V p,float h,int c,int k=rail){
            Tube(p,p+V.up*h,.041f,c,k,10,.034f);
            Disc(p+V.up*.063f,.078f,.122f,c,k,10);
            Disc(p+V.up*(h-.046f),.061f,.088f,c,k,10);
        }
        // Turn the sides back to the wall instead of leaving a floating rail.
        static void ReturnRail(float x,float y,float z,float half,int c,int type){
            for(int s=-1;s<=1;s+=2){
                V p=At(x+s*half,y,z);
                Newel(p,.92f,c);
                for(int l=0;l<2;l++){
                    V end=p+V.up*(l==0?.089f:.923f);
                    Tube(end,end-V.forward*(z-.15f),l==0?.018f:.033f,c,rail);
                }
                for(float a=z-.193f;a>.14f;a-=.195f)
                    B(p.x,y+.491f,a,.026f,.838f,.024f,c,rail);
                V anchor=At(p.x-s*.18f,y-.122f,z-.123f);
                if(type!=3)Tube(anchor,At(anchor.x,y-.529f,.015f),.057f,c,rail,8,.084f);
            }
            B(x,y+.085f,z,2*half,.035f,.043f,c,rail);
        }
        static void Tenement(int a){
            int n=3+a%3;
            float h=n*3.06f;
            // Painted skirting, repair patches and a communal meter box.
            B(0,1.758f,.101f,11.57f,.044f,.052f,0x28534b,rail);
            B(0,h-.36f,.071f,11.66f,.117f,.294f,0xc1a581,stone);
            int iron=a%2==1?0x50605a:0x855042;
            float u=a==1||a==7?3.44f:-3.45f;
            V p=At(u,1.82f,.184f);
            B(u,p.y,.21f,.665f,.793f,.262f,iron,rail);
            for(int k=-1;k<=1;k+=2){
                float v=u+k*.155f;
                B(v,1.822f,.352f,.287f,.743f,.047f,0x95958a,rail);
                B(v,1.948f,.38f,.185f,.177f,.024f,lead,pane);
                B(v,1.968f,.401f,.128f,.04f,.017f,0xd4c595,wall);
                CirclePane(v+.08f,1.779f,.374f,.024f,lead,rail,10);
                for(int l=0;l<5;l++)B(v,1.539f+.031f*l,.383f,.159f,.011f,.016f,lead,rail);
                Tube(At(v,Pad(v),.169f),At(v,2.882f,.169f),.031f,iron,rail);
            }
            for(int j=0;j<2;j++){
                V last=At(u,2.86f,.214f);
                for(int l=1;l<=13;l++){
                    float t=l/13f;
                    V next=At(Lerp(u,Sign(u)*5.43f,t),2.86f+.73f*t-(.29f+j*.086f)*Sin(PI*t),.214f+.17f*Sin(PI*t));
                    Tube(last,next,.014f,0x342e29,rail,5);last=next;
                }
            }
            B(0,2.81f,1.11f,2.79f,.082f,.053f,iron,rail);
            B(0,2.58f,.69f,.628f,.046f,.142f,0xffe7a3,glow);
            if(a%2!=0){
                // A cork noticeboard with pinholes, overlapping sheets and tear-off strips.
                float x=1.55f;
                B(x,1.905f,.345f,.944f,.704f,.122f,0x435149,rail);
                B(x,1.905f,.412f,.87f,.629f,.028f,0x906a4c,oak);
                for(int j=-1;j<=1;j++){
                    float v=x+.251f*j,b=1.937f+R(-.058f,.061f);
                    B(v,b,.439f,.228f,.368f,.013f,j==0?0xe2a973:porcelain,wall);
                    CirclePane(v,b+.151f,.416f,.016f,0xa73327,rail,7);
                    for(int l=0;l<6;l++)B(v,b+.095f-.032f*l,.449f,R(.097f,.191f),.009f,.006f,0x81574b,wall);
                    if(j==1)for(int k=-2;k<=2;k++)B(v+k*.041f,b-.218f,.449f,.033f,.083f,.012f,porcelain,wall);
                }
            }else {
                B(1.56f,1.682f,.342f,.73f,.358f,.113f,0x235365,rail);
                for(int l=0;l<4;l++)B(1.48f,1.768f-.052f*l,.404f,.412f,.014f,.012f,porcelain,wall);
                CirclePane(1.786f,1.691f,.396f,.074f,porcelain,rail,12);
            }
            if(a%3!=2){
                float x=a%2==0?2.316f:-2.316f,y=3.358f;
                B(x,y,1.009f,2.282f,.114f,.929f,0x987961,stone);
                ReturnRail(x,y,1.43f,1.057f,iron,0);
                Tube(At(x-1.06f,y+.916f,1.43f),At(x+1.06f,y+.916f,1.43f),.031f,iron,rail);
                for(int k=-5;k<=5;k++)B(x+.187f*k,y+.48f,1.43f,.022f,.823f,.028f,iron,rail);
                for(int k=0;k<3;k++)GlazePot(At(x-.58f+.534f*k,y+.068f,1.257f),.53f+R(0,.15f),k==1?0x648684:terracotta,true);
            }
            for(int j=-1;j<=1;j+=2){
                float x=4.96f*j;
                if((a+j)%3!=1){
                    B(x,Pad(x)+.26f,.16f,.712f,.306f,.066f,0x353c32,rail);
                    for(int k=-3;k<=3;k++)B(x+k*.087f,Pad(x)+.26f,.206f,.022f,.307f,.047f,iron,rail);
                }
                if(j==1&&a%2==1){
                    V mast=At(x,h,-1);
                    Tube(mast,mast+V.up*2.36f,.027f,lead,rail);
                    B(x,h+2.17f,-1,2.1f,.044f,.06f,lead,rail);
                    for(int k=-4;k<=4;k++)B(x+k*.24f,h+2.17f,-1,.019f,.023f,1.26f-k*.094f,lead,rail);
                }
            }
        }
        static void Baths(int a){
            int c=a%3==0?0x5c9fb1:a%3==1?0xe1878b:0xe4ad59;
            float height=a%3==0?7.67f:4.34f;
            B(0,.072f,.082f,11.592f,1.05f,.108f,0x96d3d9,tiles);
            B(0,.59f,.129f,11.587f,.093f,.056f,paper,tiles);
            B(0,3.338f,1.081f,11.62f,.074f,.064f,c,rail);
            for(int j=-2;j<=2;j++){
                if(j==0)continue;
                float x=j*2.28f;
                // Locker bays replace the whole lower window, including the gasket.
                if(a%2==0||j!=1){
                    BathArch(At(x,2.08f,.297f),.729f,.724f,.047f,.136f,c,rail);
                    for(int side=-1;side<=1;side+=2)B(x+side*.729f,1.69f,.297f,.047f,.78f,.136f,c,rail);
                    BathArch(At(x,1.30f,.297f),.729f,.724f,.047f,.136f,c,rail,-1);
                }
                B(x,3.243f,.671f,1.315f,.065f,.312f,0x637891,rail);
                B(x,3.201f,.671f,1.22f,.044f,.227f,0xdeffff,glow);
                if(height>6){
                    BathRing(At(x,5.54f,.106f),.668f,.076f,paper);
                    B(x,5.54f,.189f,1.302f,.047f,.062f,c,rail);
                }
            }
            if(a%3!=2){
                V o=At(-2.28f,1.47f,.567f);
                BathRing(o,.465f,.123f,a%2==0?0xff8940:0xeb5779,true);
                // Bolted clip from the central mullion, clear of the glazing.
                B(o.x,2.072f,.36f,.111f,.193f,.047f,0x596c89,rail);
                B(o.x,2.076f,.538f,.081f,.043f,.361f,0x596c89,rail);
                B(o.x,1.995f,.707f,.075f,.192f,.049f,0x596c89,rail);
                CirclePane(o.x,1.935f,.706f,.022f,porcelain,rail,10);
                B(o.x,1.015f,.407f,.092f,.087f,.111f,c,rail);
            }else{
                BathClock(At(-2.28f,1.695f,.35f),.606f,1);
            }
            if(a%2!=0){
                // Keep one level top. Skirts extend below the grade at either end.
                for(int j=0;j<3;j++){
                    float x=2.147f+j*.623f;
                    B(x,1.332f,.387f,.61f,1.949f,.746f,paper,tiles);
                    for(int k=0;k<2;k++){
                        float y=.862f+.941f*k;
                        B(x,y,.786f,.579f,.917f,.064f,(k+j+a)%2==0?0x67c2c9:0xf7ba96,rail);
                        for(int l=0;l<4;l++)B(x,y+.206f+l*.042f,.822f,.249f,.018f,.022f,0x864f61,rail);
                        B(x-.097f,y,.824f,.174f,.087f,.02f,porcelain,rail);
                        for(int n=0;n<=j;n++)B(x-.097f+(n-.5f*j)*.039f,y,.839f,.018f,.047f,.012f,lead,rail);
                        CirclePane(x+.18f,y,.808f,.062f,porcelain,rail,14);
                        B(x+.18f,y,.859f,.024f,.087f,.036f,antique,brass);
                        for(int s=-1;s<=1;s+=2)B(x-.259f,y+s*.29f,.821f,.033f,.109f,.049f,c,rail);
                    }
                    B(x,.022f,.393f,.546f,.701f,.589f,c,tiles);
                }
            }else{
                for(int side=-1;side<=1;side+=2){
                    float x=4.39f+side*1.066f;
                    V v=At(x,Pad(x)-.016f,.694f);
                    Tube(v,At(x,1.38f,.694f),.041f,c,rail,10);
                    Disc(v+V.up*.09f,.085f,.172f,c,rail,12);
                    Disc(At(x,1.38f,.694f),.073f,.087f,c,rail,12);
                    Tube(At(x,1.042f,.694f),At(x,1.042f,1.097f),.034f,paper,rail,10,-1,true);
                    Pod(At(x,1.49f,.694f),.097f,.097f,.097f,creamLight,glow,12);
                }
                B(4.39f,.739f,.874f,2.467f,.138f,.531f,c,tiles);
                for(int n=-1;n<=1;n++)B(4.39f,.819f,.938f+n*.125f,2.423f,.029f,.106f,paper,rail);
            }
            if(a%3==0)for(int j=-5;j<=5;j++){
                B(j,4.154f,.134f,.917f,.099f,.263f,paper,rail);
                B(j,4.03f,.134f,.904f,.112f,.241f,0xd2fffb,glow);
            }
        }
        static void Conduits(int a){
            float h=3.22f+2.94f*(3+a%3);
            int accent=a%3==2?0x407e85:0xe28c2c;
            for(int s=-1;s<=1;s+=2){
                float x=s*5.51f;
                for(int k=0;k<3;k++){
                    float v=x-k*s*.125f;
                    Tube(At(v,-.5f,.426f),At(v,3.267f,.426f),.047f,k==0?accent:lead,rail,9);
                    for(int l=0;l<3;l++)Disc(At(v,.25f+l*1.237f,.426f),.059f,.063f,0x8a9291,rail,9);
                }
                B(3.417f*s,2.578f,.163f,3.83f,.119f,.266f,lead,rail);
                for(int k=0;k<3;k++){
                    float u=s*(2.093f+k*1.311f);
                    B(u,.483f,.127f,1.272f,.54f,.183f,0x303738,rail);
                    for(int l=0;l<6;l++)Box(At(u,.29f+.072f*l,.26f),V.right*.616f,At(0,.026f,-.022f),At(0,.006f,.014f),0x768389,rail);
                }
                if(s<0||a%2==0){
                    for(int k=0;k<8;k++){
                        float v=2.191f+k*.036f;
                        Box(At(s*3.411f,v,.297f),V.right*1.901f,At(0,.012f,-.032f),At(0,.011f,.007f),0x9dabad,rail);
                    }
                }
                B(3*s,h+1.653f,-3.47f,2.116f,.384f,2.83f,lead,rail);
                Tube(At(3*s,h,-4.1f),At(3*s,h+2.718f,-4.1f),.269f,0x8e9c9b,rail,10);
                Disc(At(3*s,h+2.71f,-4.1f),.384f,.139f,accent,rail);
            }
            int tint=a%3==0?paper:accent;
            B(0,2.881f,1.295f,3.844f,.158f,.282f,lead,rail);
            B(0,2.789f,1.295f,2.629f,.036f,.142f,0xc8ffef,glow);
            for(int k=-2;k<=2;k++)B(k*.664f,2.81f,.715f,.054f,.09f,1.121f,lead,rail);
            // Enamel directory with punched numerals.
            float u0=1.811f;
            B(u0,1.559f,.342f,.619f,1.088f,.177f,0x222e36,rail);
            B(u0,1.811f,.443f,.488f,.46f,.039f,tint,rail);
            for(int l=0;l<6;l++){
                B(u0,1.147f+.068f*l,.439f,.491f,.036f,.022f,0x9cada6,rail);
                B(u0+.156f,1.147f+.068f*l,.456f,.074f,.018f,.013f,l==a%6?0x99fbbc:lead,l==a%6?glow:rail);
            }
            for(int k=-1;k<=1;k++)if(k!=0||a%2==0)B(u0+k*.111f,1.811f,.478f,.062f,.29f,.038f,lead,rail);
            for(int k=0;k<4;k++){
                float x=(k-1.5f)*2.873f;
                B(x,3.346f,.571f,2.821f,.161f,.172f,lead,rail);
                B(x,3.312f,.661f,.619f,.046f,.021f,tint,rail);
            }
        }
        static void Porthole(V p,int id){
            int c=id%5<2?0x46636c:0xc3bca8;
            for(int k=0;k<2;k++)Loop(p+V.forward*(.061f+k*.038f),V.right*(1.003f-k*.052f),V.up*(1.003f-k*.052f),.019f,k==0?lead:c,32);
            if(id%3!=0){
                for(int j=0;j<3+id%6;j++){
                    float y=.762f-.096f*j;
                    float x=Sqrt(.866f*.866f-y*y);
                    B(p.x,p.y+y,p.z+.106f,2*x,.054f,.017f,c,rail);
                }
            }
            for(int j=-1;j<=1;j+=2){
                V v=p+At(j*.733f,-.661f,.082f);
                B(v.x,v.y,v.z,.11f,.123f,.075f,lead,rail);
            }
        }
    }
}
