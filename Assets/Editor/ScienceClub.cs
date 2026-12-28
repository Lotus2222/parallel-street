using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    // The film advertised by the entrance is also on the stand and at the cinema.
    static void DoorFourteen(float x,float y){
        float u=x-1.663f;
        B(u,y+1.871f,.143f,1.151f,.332f,.098f,0x243647,worn);
        PrintFace(new V(u,y+1.871f,.199f),V.forward,1.108f,.305f,10);
        B(u-.092f,y+1.131f,.259f,.542f,.791f,.331f,0x305370,worn);
        B(u-.092f,y+1.52f,.302f,.596f,.081f,.374f,0x264561,worn);
        PrintFace(new V(u-.092f,y+1.042f,.432f),V.forward,.436f,.457f,11);
        B(u-.092f,y+1.349f,.435f,.414f,.059f,.027f,0x19283c,metal);
        B(u-.092f,y+1.406f,.469f,.457f,.036f,.11f,0x80909a,worn);
        B(x+1.701f,y+1.457f,.365f,.343f,.522f,.036f,0x39323e,metal);
        PrintFace(new V(x+1.701f,y+1.457f,.388f),V.forward,.315f,.496f,1);
        for(int i=-1;i<=1;i+=2)Tube(new V(x+1.701f+i*.113f,y+1.704f,.391f),new V(x+1.701f+i*.113f,y+1.704f,.401f),.011f,0xa9a291,metal,7,-1,true);
        // Slender steel stays for the entrance canopy.
        for(int i=-1;i<=1;i+=2)Edge(new V(x+.971f*i,y+2.66f,.14f),new V(x+.971f*i,y+2.523f,1.382f),.042f,0x4a5654,worn);
    }

    static void BalconyAntenna(float u,float y){
        V foot=new V(u+.997f,y+.367f,1.448f),stem=foot+V.up*1.184f;
        Tube(foot,stem,.026f,0x535862,worn);
        for(int j=0;j<2;j++)Tube(foot+V.up*j*.614f,foot+V.up*j*.614f-V.forward*.235f,.032f,0x745752,worn);
        V far=stem+new V(-.326f,.068f,.896f);
        Edge(stem-V.forward*.147f,far,.025f,0x8c8480,metal);
        for(int j=0;j<5;j++){
            V across=new V(1,0,.363f)*(.476f-.062f*j),p=V.Lerp(stem,far,j*.241f);
            Tube(p-across,p+across,.014f,0x9a9291,metal,6);
        }
        Wire(foot+V.up*.798f,new V(u+.846f,y+.274f,1.328f),.134f,.012f);
    }

    static void ScienceClub(Transform root){
        Folder("23a   Before the first screening",root);
        const int enamel=0x437787,night=0x263d53,cream=0xecdcb3,tea=0x6c4834;
        Begin("Soyuzpechat",6.342f,G(15.236f),15.236f,-113);
        B(0,-.131f,0,4.129f,.581f,2.468f,0x827c72,panel);
        B(0,.635f,0,3.923f,.965f,2.287f,enamel,worn);
        B(0,1.811f,-.083f,3.784f,1.551f,2.017f,night,worn);
        B(0,2.539f,-.027f,4.142f,.189f,2.416f,cream,worn);
        B(0,2.827f,-.084f,4.179f,.477f,2.443f,enamel,worn);
        B(0,3.123f,-.047f,4.679f,.154f,2.951f,0x537079,metal);
        B(0,3.196f,-.047f,4.702f,.054f,2.972f,night,worn);
        B(0,2.817f,1.186f,3.977f,.479f,.106f,night,metal);
        PrintFace(new V(0,2.817f,1.249f),V.forward,3.85f,.443f,4,true);
        for(int j=-15;j<=15;j++)
            B(.124f*j,.627f,1.145f,.037f,.826f,.052f,0x5b8791,worn);
        B(0,.219f,1.151f,3.952f,.123f,.092f,night,worn);
        B(0,1.068f,1.239f,4.018f,.099f,.449f,0xb28d6c,worn);
        for(int side=-1;side<=1;side+=2){
            B(side*1.903f,1.814f,1.026f,.106f,1.45f,.197f,cream,worn);
            B(side*.611f,1.813f,1.087f,.067f,1.364f,.153f,cream,worn);
            B(side*1.925f,1.784f,0,.083f,1.394f,2.017f,0xc0a277,worn);
            B(side*1.989f,1.813f,.035f,.054f,1.249f,1.876f,night,metal);
            for(int j=0;j<2;j++)
                PrintFace(new V(side*2.025f,1.824f,-.409f+.891f*j),V.right*side,.783f,1.114f,j==0?2:1,true);
            B(side*1.244f,1.818f,.978f,1.171f,1.339f,.069f,tea,worn);
            void Display(float x,float foot,float w,float h,int tile){
                float cy=foot+h*.5f;
                B(x,cy,1.062f,w,h,.078f,cream,worn);
                PrintFace(new V(x,cy,1.107f),V.forward,w-.011f,h-.012f,tile,true);
            }
            for(int r=0;r<3;r++){
                float y=1.141f+.417f*r;
                if(side>0&&r==2)continue;
                B(side*1.247f,y,1.105f,1.186f,.041f,.204f,cream,worn);
                if(side>0&&r==1){
                    Display(.924f,y+.021f,.461f,.679f,2);
                    Display(1.49f,y+.023f,.586f,.795f,1);
                }else if(side<0&&r==2){
                    Display(-1.496f,y+.024f,.524f,.37f,7);
                    Display(-.946f,y+.024f,.488f,.349f,8);
                }else if(side<0&&r==0){
                    Display(-1.627f,y+.021f,.322f,.348f,9);
                    for(int i=0;i<7;i++){
                        B(-1.046f-.018f*Cos(i*2),y+.042f+i*.039f,1.072f,.666f,.037f,.138f,i%2==0?0xceb991:0xe0cdab,panel);
                    }
                    B(-1.051f,y+.164f,1.152f,.031f,.271f,.017f,0x705645,metal);
                }else{
                    for(int j=-1;j<=1;j++){
                        float x=side*1.244f+j*.375f;
                        Display(x,y+.024f,.327f+.013f*j,.357f-.031f*j,side<0?6+j:7-j);
                    }
                }
                B(side*1.244f,y+.067f,1.162f,1.167f,.024f,.032f,0xa16f48,metal);
            }
            B(side*1.041f,2.438f,1.121f,1.273f,.067f,.166f,0xffce7f,luminous);
        }
        B(0,1.761f,.963f,1.147f,1.404f,.072f,0x26526b,reflecting);
        B(0,1.526f,1.075f,1.071f,.632f,.125f,0x212a3b,metal);
        B(0,1.526f,1.157f,.975f,.545f,.071f,0x65493b,reflecting);
        B(0,1.184f,1.244f,1.237f,.064f,.553f,0xd2ac82,worn);
        B(0,2.117f,1.017f,.494f,.577f,.043f,0x724022,worn);
        PrintFace(new V(0,2.117f,1.048f),V.forward,.464f,.551f,3,true);
        for(int j=0;j<4;j++)B(.279f,1.226f+.033f*j,1.344f,.396f,.031f,.269f,j==3?0xc79951:0xe7c88d,worn);
        // A leatherette portable with its scale, tuning needle, dials and telescopic aerial.
        B(-.272f,1.349f,1.343f,.449f,.264f,.183f,0x85432f,worn);
        B(-.272f,1.349f,1.449f,.404f,.224f,.033f,0xe8c583,metal);
        B(-.231f,1.317f,1.47f,.279f,.143f,.017f,night,metal);
        for(int i=-5;i<=5;i++)B(-.231f,1.317f+i*.012f,1.483f,.258f,.005f,.007f,0xd09e58,metal);
        B(-.271f,1.417f,1.472f,.379f,.044f,.026f,0x2b3846,metal);
        PrintFace(new V(-.175f,1.417f,1.488f),V.forward,.147f,.036f,15,true);
        for(int j=0;j<18;j++)
            B(-.452f+.011f*j,1.423f,1.49f,.003f,j%3==0?.022f:.012f,.006f,cream,metal);
        B(-.374f,1.419f,1.492f,.006f,.034f,.007f,0xff6a3f,luminous);
        for(int j=0;j<2;j++){
            V a=new V(-.422f,1.278f+j*.074f,1.464f);
            Tube(a,a+V.forward*.043f,.032f,tea,metal,15,-1,true);
            Tube(a+V.forward*.043f,a+V.forward*.049f,.022f,cream,metal,14,-1,true);
        }
        Tube(new V(-.129f,1.464f,1.352f),new V(-.358f,2.039f,1.261f),.008f,0xe6dbc5,metal,7,.004f,true);
        Finish();
        // A short branch in the paving reaches the newsstand from the opening in the fence.
        Begin("Pavement by the kiosk");
        for(int j=0;j<4;j++)for(int i=0;i<5;i++){
            float z=13.465f+j*.734f+.096f*i,x=2.91f+.621f*i;
            V p=P(x,z,.028f);
            Box(p,V.right*.312f,V.up*.032f,new V(0,-.026f,.364f),j%2==0?0x958583:0xa39b8e,panel);
        }
        Finish();
        // Tubular steel playground rocket on a worn circle in the old courtyard.
        float floor=G(7.212f);
        Begin("Backyard cosmonauts",-10.531f,floor,7.212f);
        const int lacquer=0xbf5237,painted=0x398186;
        Tube(V.down*.23f,V.up*.107f,2.063f,0x97846d,panel,48,-1,true);
        Tube(V.up*.104f,V.up*.134f,1.947f,0xcaac72,25,48,-1,true);
        for(int i=0;i<6;i++){
            float a=PI*i/3;
            V r=new V(Cos(a),0,Sin(a)),s=V.Cross(r,V.up);
            V foot=r*.687f+V.up*.106f,tip=r*.687f+V.up*2.75f;
            Tube(foot,tip,.039f,cream,worn);
            Tube(tip,V.up*3.907f,.042f,lacquer,worn);
            if(i%2==1){
                V wing=r*1.354f+V.up*.136f;
                Tube(wing,foot+V.up*1.318f,.046f,painted,worn);
                Tube(wing,foot,.046f,painted,worn);
                Tube(wing,wing+V.up*.653f,.038f,painted,worn);
                Tube(wing+V.up*.653f,foot+V.up*1.318f,.039f,painted,worn);
            }else{
                for(int k=0;k<7;k++){
                    V p=foot+V.up*(.291f+k*.291f);
                    Tube(p,p-.3435f*r+.595f*s,.031f,k%2==0?painted:cream,worn);
                }
            }
        }
        foreach(float y in new[]{.21f,1.865f,2.74f})
            Loop(V.up*y,V.right*.688f,V.forward*.688f,.052f,lacquer,32);
        Tube(V.up*3.226f,V.up*3.967f,.431f,lacquer,worn,18,.033f,true);
        Tube(V.up*3.928f,V.up*4.46f,.027f,cream,metal,9);
        Finish();
    }
}
