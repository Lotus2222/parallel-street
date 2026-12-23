using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static partial class Orbital
    {
        public static void Create(Transform root){
            Random.InitState(196508);
            Folder("61   Living tomorrow",root);
            Breakfast();
            HouseFourteen();
            EndWall();
            Flats(-1,-15,-1.6f,0);
            Flats(1,-15,-1.6f,1);
            Flats(-1,9.1f,19.4f,2);
            Flats(1,9.76f,20.77f,3);
            SodaBar();
            Flats(1,20.77f,31.953f,4);
            Flats(-1,30.664f,41.19f,5);
            Flats(1,31.953f,43.32f,6);
            RoofGarden(-1,41.19f);
            RoofGarden(1,43.32f);
            Folder("62   Garden lane",root);
            Outlook();
            SaucerLamp(2.565f,10.659f,1);
            SaucerLamp(-2.633f,17.668f,-1);
            SaucerLamp(2.547f,28.747f,1);
            SaucerLamp(-2.512f,38.699f,-1);
            SaucerLamp(2.759f,46.873f,1);
            Palm(-2.136f,7.983f,8.196f,.267f,0);
            Palm(2.294f,19.279f,7.55f,-.213f,1);
            Palm(-2.114f,32.123f,6.181f,.375f,2);
            Palm(2.184f,44.262f,7.013f,-.314f,3);
            Palm(-5.341f,47.42f,5.976f,1.21f,4);
            Folder("63   Constellation Gardens",root);
            Parkway();
            Guideway(root);
            Folder("64   City of the fair",root);
            Horizon();
            root.GetComponent<Skyrail>().Pose(0);
        }
        static void Lot(string label,int side,float z,float x=3.324f){
            Begin("OR "+label,side*x,G(z),z,-90*side);
        }
        static void Entrance(float x,float y,float z,int col,bool principal=false){
            Panel(x,y+1.271f,z+.051f,1.686f,2.69f,.278f,.316f,principal?ivory:almond);
            Panel(x,y+1.223f,z+.212f,1.473f,2.525f,.14f,.237f,ink);
            Panel(x,y+1.22f,z+.294f,1.358f,2.443f,.071f,.207f,col);
            if(principal){
                foreach(int i in new[]{0,1,2}){
                    float h=y+1.125f+i*.405f;
                    Tube(new V(x+.249f,h,z+.332f),new V(x+.249f,h,z+.372f),.161f,silver,chrome,24,-1,true);
                    Tube(new V(x+.249f,h,z+.377f),new V(x+.249f,h,z+.39f),.123f,ink,tint,24,-1,true);
                }
                Panel(x-.191f,y+.673f,z+.351f,.482f,.093f,.082f,.042f,silver,chrome);
                Panel(x-.191f,y+.671f,z+.396f,.413f,.037f,.026f,.014f,ink);
            }else{
                Panel(x,y+1.78f,z+.346f,.983f,.603f,.038f,.233f,silver,chrome);
                Panel(x,y+1.78f,z+.378f,.884f,.517f,.042f,.214f,ink,tint);
            }
            Panel(x-.456f,y+1.117f,z+.423f,.051f,.584f,.062f,.024f,silver,chrome);
            for(int i=-1;i<=1;i+=2)B(x-.456f,y+1.117f+i*.212f,z+.37f,.043f,.042f,.122f,silver,chrome);
            Tray(x,y-.122f,z+.307f,2.015f,.244f,1.06f,.321f,0xb69b78,terrazzo);
            Tray(x,y-.317f,z+.454f,2.298f,.201f,1.351f,.438f,0xc5b191,terrazzo);
            Hit(x,y+.183f,z+.415f,1.922f,1.51f,.896f);
        }
        static void HouseFourteen(){
            Lot("porch fourteen",1,4.08f,3.694f);
            B(0,1.053f,-3.68f,11.36f,4.216f,7.36f,0xe6ce9c,terrazzo);
            B(0,-.344f,-.025f,11.319f,.907f,.209f,0xb08d68,terrazzo);
            B(-1.955f,1.543f,.071f,5.937f,2.837f,.153f,mint,ceramic);
            B(-1.642f,1.463f,.214f,5.248f,2.931f,.204f,0x86beb4);
            // Glazed brick fins and a vented service locker next to the hall.
            for(int i=0;i<12;i++){
                float u=-3.755f+.238f*i;
                Panel(u,1.739f,.361f,.169f,2.299f,.253f,.072f,ivory);
            }
            Panel(-.334f,2.255f,.363f,1.102f,.464f,.118f,.219f,ivory);
            for(int j=0;j<4;j++)Panel(-.339f,2.145f+.073f*j,.434f,.838f,.028f,.037f,.013f,ink);
            B(2.921f,1.424f,.012f,3.53f,3.151f,.068f,0x814d31,veneer);
            Entrance(2.524f,.135f,.031f,cherry,true);
            // The bicycle remains separate from the household fittings.
            Panel(1.091f,1.659f,.364f,.693f,.517f,.118f,.186f,ivory);
            Panel(1.091f,1.659f,.436f,.619f,.438f,.039f,.148f,ink);
            void Number(float x,float y,float u,float v)=>Edge(new V(1.091f-x,1.659f+y,.47f),new V(1.091f-u,1.659f+v,.47f),.028f,cream,signal);
            Number(-.18f,.067f,-.102f,.131f);Number(-.111f,.137f,-.111f,-.142f);
            Number(.132f,.137f,.132f,-.139f);Number(.115f,.128f,-.021f,-.048f);Number(-.03f,-.041f,.19f,-.041f);
            Panel(1.09f,1.034f,.344f,.284f,.429f,.168f,.097f,ivory);
            for(int i=0;i<4;i++)B(1.09f,1.074f+i*.033f,.438f,.153f,.013f,.011f,ink);
            Pod(new V(1.09f,.938f,.445f),.048f,.048f,.023f,cherry);
            Tray(2.789f,2.839f,.15f,4.916f,.148f,2.163f,.872f,ivory);
            Tray(2.789f,2.78f,.146f,4.728f,.101f,2.079f,.838f,sea);
            Pod(new V(2.524f,2.72f,.764f),.251f,.04f,.251f,cream,opal);
            Panel(4.718f,1.354f,.062f,1.027f,2.37f,.249f,.389f,pearl);
            Panel(4.718f,1.354f,.203f,.865f,2.159f,.118f,.343f,blue,tint);
            Vase(new V(4.456f,-.306f,.576f),1.14f,sea,true);
            Hit(4.456f,.017f,.576f,.587f,.966f,.587f);
            B(-.015f,4.805f,-3.23f,10.722f,3.454f,4.011f,ivory);
            Tray(0,3.148f,-2.265f,11.77f,.392f,6.73f,1.38f,ivory,gel,.172f);
            Tray(0,3.377f,-2.265f,11.583f,.125f,6.59f,1.392f,cherry);
            Tray(0,3.79f,-2.456f,11.428f,.804f,6.717f,1.277f,ivory,gel,.178f);
            Ribbon(0,4.996f,.831f,11.12f,1.686f,1.132f,0x1d5e65,9);
            Tray(0,6.083f,-2.352f,11.664f,.594f,6.53f,1.38f,ivory,gel,.234f);
            Tray(0,6.394f,-2.364f,11.21f,.114f,6.32f,1.22f,sea);
            Planter(-1.127f,3.536f,1.029f,3.228f,ivory,0xe44923);
            for(int j=-1;j<=1;j+=2)Edge(new V(-4.524f,-.438f,.535f),new V(-4.524f+j*.993f,3.073f,.554f),.142f,ink,gel);
            Finish();
        }
        static void Breakfast(){
            Lot("breakfast nook",-1,3.75f,3.479f);
            B(0,1.212f,-5.06f,10.702f,4.211f,4.16f,0xb87c4d,veneer);
            B(-3.536f,1.224f,-1.663f,3.622f,4.257f,3.334f,0x55aaa3,ceramic);
            B(4.587f,1.185f,-1.479f,1.527f,4.29f,3.18f,ivory);
            B(1.212f,-.256f,-.889f,6.646f,1.526f,2.538f,0xab6846,tapestry);
            Tray(1.107f,.587f,-1.431f,6.395f,.263f,4.21f,.969f,ivory);
            Tray(1.107f,.735f,-1.424f,6.326f,.086f,4.097f,.95f,sea);
            Tray(1.107f,.786f,-1.423f,6.428f,.054f,4.12f,.965f,silver,chrome);
            Tray(1.107f,.818f,-1.453f,6.271f,.024f,3.988f,.989f,0xe4b675,linoleum,.007f);
            Tray(1.107f,2.745f,-1.418f,6.422f,.14f,4.113f,.96f,sea);
            Tray(.09f,3.117f,-1.855f,10.994f,.603f,5.774f,1.216f,ivory,gel,.212f);
            Tray(.064f,3.066f,-1.881f,11.065f,.088f,5.875f,1.255f,cherry);
            for(int i=-2;i<=2;i++)B(1.107f+i*1.114f,1.753f,.594f,.046f,1.899f,.082f,ink,gel);
            for(int s=-1;s<=1;s+=2)B(1.107f+s*3.179f,1.753f,-.355f,.064f,1.899f,.054f,ink);
            // An actual furnished alcove behind the curved glass.
            B(.913f,.973f,-2.478f,5.203f,.895f,1.14f,almond);
            Tray(.913f,1.463f,-2.466f,5.337f,.129f,1.216f,.117f,ivory);
            for(int j=0;j<5;j++){
                float x=-1.117f+j*1.01f;
                Panel(x,2.396f,-2.753f,.993f,.679f,.479f,.092f,j==0?mango:ivory);
                Panel(x+.304f,2.153f,-2.488f,.197f,.034f,.056f,.016f,silver,chrome);
                Panel(x,1.183f,-1.897f,.984f,.409f,.039f,.036f,j==4?mango:ivory);
                Panel(x,1.261f,-1.856f,.207f,.042f,.039f,.021f,sea);
            }
            for(int j=0;j<6;j++){
                float x=2.4f+j*.143f;
                B(x,1.729f,-2.272f,.122f,.484f,.383f,Pick(0x5e3928,ink,ivory,0xb38034),veneer);
            }
            Radio(-.079f,1.532f,-2.261f);
            V table=new V(1.44f,.829f,-.37f);
            Pedestal(table,1.016f,.328f);
            Tube(table+V.up*.958f,table+V.up*1.055f,.692f,ivory,gel,36,-1,true);
            Pod(table+V.up*.952f,.679f,.092f,.683f,ivory);
            for(int s=-1;s<=1;s+=2){
                V foot=table+new V(s*1.229f,0,-.192f);
                Chair(foot,s,0xe95d28);
                V cup=table+new V(s*.333f,1.055f,.123f);
                Pod(cup,.135f,.019f,.135f,ivory);
                Tube(cup,cup+V.up*.15f,.056f,s<0?sea:cream,gel,16,.078f,true);
                Tube(cup+V.up*.15f,cup+V.up*.152f,.064f,0x482b19,0,16,-1,true);
                Loop(cup+new V(.074f,.087f,0),V.right*.043f,V.up*.046f,.011f,ivory,14);
            }
            Pod(table+new V(.09f,1.213f,-.166f),.136f,.158f,.136f,cherry);
            Tube(table+new V(.09f,1.339f,-.166f),table+new V(.09f,1.379f,-.166f),.084f,silver,chrome,16,-1,true);
            V light=new V(1.46f,2.507f,-.534f);
            Tube(light,light+V.up*.761f,.012f,ink);
            Pod(light,.482f,.162f,.482f,mango);
            Pod(light-V.up*.104f,.366f,.091f,.367f,0xffe9a5,signal);
            Vase(new V(-1.477f,.834f,-.12f),.816f,cream,true);
            Entrance(-3.211f,-.041f,0,0xf19626);
            Mail(-1.956f,-.144f,.689f);
            B(.018f,4.728f,-3.291f,9.989f,3.096f,4.053f,0xb87347,veneer);
            Ribbon(.02f,4.898f,-.96f,9.765f,2.171f,.973f,ink,7);
            Planter(2.53f,3.473f,.081f,3.38f,ivory,0xd05437);
            Tray(.034f,6.272f,-2.773f,10.54f,.633f,5.906f,1.093f,ivory,gel,.251f);
            for(int k=-1;k<=1;k+=2){
                V p=new V(k*4.343f,.151f,.34f);
                Edge(p-V.up*.598f,p+V.up*2.784f,.148f,sea,gel);
            }
            Balcony(-3.832f,4.336f,3.443f,.555f,0);
            Hit(1.094f,1.151f,.199f,6.2f,3.11f,.892f);
            Finish();
            // A separate transparent mesh keeps the painted shell opaque.
            Material oldMat=mat;
            mat=Surface("Acrylic");
            Lot("corner glass",-1,3.75f,3.479f);
            Ribbon(1.107f,1.742f,.586f,6.348f,1.887f,.947f,sea,4,false);
            Finish(false);mat=oldMat;
        }
        static void Mail(float x,float y,float z){
            V baseP=new V(x,y,z);
            Tube(baseP,baseP+V.up*1.233f,.103f,silver,chrome,16);
            Tray(x,y+.057f,z,.572f,.124f,.508f,.226f,ink);
            Panel(x,y+1.365f,z,.728f,.948f,.53f,.273f,cherry);
            Panel(x,y+1.418f,z+.192f,.763f,.576f,.296f,.186f,ivory);
            Panel(x,y+1.455f,z+.349f,.546f,.14f,.053f,.068f,silver,chrome);
            Panel(x,y+1.443f,z+.377f,.46f,.073f,.021f,.036f,ink);
            Panel(x,y+1.595f,z+.368f,.556f,.024f,.071f,.011f,cherry);
            Tube(baseP+V.up*1.76f,baseP+V.up*3.026f,.104f,silver,chrome,16);
            for(int j=0;j<=4;j++)Tube(baseP+V.up*(1.855f+.202f*j),baseP+V.up*(1.888f+.202f*j),.143f,sea,gel,16);
            Insignia(new V(x,y+1.267f,z+.384f),.14f,sea,cherry);
            Hit(x,y+.914f,z,.736f,1.769f,.553f);
        }
        static void Radio(float x,float y,float z){
            Panel(x,y+.264f,z,.876f,.542f,.374f,.109f,sea);
            Panel(x-.133f,y+.297f,z+.195f,.476f,.326f,.055f,.106f,ink);
            for(int i=0;i<7;i++)B(x-.133f,y+.188f+.035f*i,z+.227f,.417f,.016f,.019f,cream);
            for(int i=0;i<2;i++)Tube(new V(x+.248f,y+.188f+i*.195f,z+.167f),new V(x+.248f,y+.188f+i*.195f,z+.251f),.076f,silver,chrome,12,-1,true);
            Edge(new V(x-.261f,y+.53f,z),new V(x-.592f,y+1.135f,z),.014f,silver,chrome);
        }
        static void Pedestal(V p,float h,float r){
            Tube(p,p+V.up*.107f,r,pearl,gel,18,.111f,true);
            Tube(p+V.up*.102f,p+V.up*h,.071f,ivory,gel,16,.05f);
        }
        static void Chair(V p,int side,int c){
            Pedestal(p,.478f,.321f);
            Pod(p+V.up*.459f,.41f,.097f,.421f,ivory);
            Pod(p+V.up*.528f,.368f,.088f,.356f,c);
            Pod(p+new V(side*.309f,.714f,0),.104f,.439f,.413f,c);
        }
    }
}
