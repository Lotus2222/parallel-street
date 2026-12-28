using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static partial class Orbital
    {
        static void EndWall(){
            Begin("OR turnaround",0,G(-14),-14);
            Tray(0,1.014f,-.518f,17,2.78f,1.517f,.71f,ivory,terrazzo);
            Panel(.673f,1.134f,.247f,4.173f,2.445f,.224f,.289f,sea);
            for(int i=-6;i<=6;i++)B(.673f+i*.29f,1.116f,.376f,.052f,2.237f,.058f,0x286565,gel);
            Tray(-1,2.622f,-3.263f,17.76f,.469f,7.71f,1.413f,ivory,gel,.199f);
            Ribbon(-1,4.176f,.006f,16.457f,2.674f,1.269f,lagoon,12);
            Tray(-1,5.618f,-3.216f,17.62f,.467f,7.459f,1.635f,ivory,gel,.147f);
            Planter(-3.72f,2.863f,.322f,4.16f,ivory,0xe25a1f);
            Insignia(new V(-2.834f,1.349f,.311f),.716f,cherry,mango);
            Pod(new V(2.961f,5.677f,-2.881f),2.211f,1.539f,2.244f,mint,tint);
            Finish();
        }
        static void Balcony(float l,float r,float y,float z,int style){
            float x=.5f*(l+r),w=r-l;
            int n=Mathf.CeilToInt(w/.232f);
            if(style==0){
                Tray(x,y+.276f,z,w,.551f,.153f,.073f,pearl);
                for(int j=0;j<6;j++)B(l+.061f+j*(w-.122f)/5,y+.763f,z,.035f,.473f,.035f,silver,chrome);
                Tray(x,y+.992f,z,w,.057f,.078f,.034f,sea);
            }else if(style==1){
                for(int j=0;j<=n;j++)Edge(new V(l+j*w/n,y,z-.112f),new V(l+j*w/n,y+.978f,z),.026f,ink,gel);
                for(int j=0;j<3;j++)B(x,y+.191f+.393f*j,z-(2-j)*.047f,w,.036f,.033f,ink,gel);
                B(x,y+1.013f,z,w+.08f,.065f,.074f,walnut,veneer);
            }else{
                int count=Mathf.Max(3,Mathf.RoundToInt(w/.732f));
                for(int j=0;j<count;j++)Panel(l+(j+.5f)*w/count,y+.394f,z,w/count-.021f,.756f,.117f,.106f,j%4==0?mint:ivory);
                for(int j=0;j<=count;j++)B(l+j*w/count,y+.906f,z,.026f,.31f,.042f,silver,chrome);
                Tray(x,y+1.072f,z,w+.06f,.063f,.096f,.046f,silver,chrome);
            }
        }
        static void Flats(int s,float a,float b,int id){
            float z=(a+b)*.5f,w=b-a;
            float face=id==3?4.091f:id==5?3.5f:3.756f;
            Lot("flats "+id,s,z,face);
            int shell=new[]{0xe9c895,pearl,ivory,0xf1c78d,ivory,mint,pearl}[id];
            int accent=new[]{sea,mango,0x427978,0xee7924,sea,cherry,0xd68427}[id];
            int floors=new[]{2,1,1,1,2,2,1}[id];
            int side=id%2==0?1:-1;
            float door=side*(w*.5f-1.943f),mid=-side*1.696f;
            float landing=-.072f*s*door+.239f;
            float first=3.166f+landing*.292f;
            float top=first+floors*2.97f;
            B(0,1.033f,-3.474f,w,4.23f,6.934f,shell,terrazzo);
            B(0,-.194f,-.064f,w-.038f,1.011f,.264f,0xb37a52,tapestry);
            B(door,1.582f,.031f,3.176f,3.827f,.181f,id==3||id==4?sea:walnut,id==3||id==4?ceramic:veneer);
            Entrance(door,landing,.138f,accent);
            float span=w-4.122f;
            if(id==2||id==4){
                Panel(mid,1.774f,.084f,span,2.001f,.237f,.531f,accent);
                Panel(mid,1.774f,.227f,span-.239f,1.798f,.137f,.417f,ink);
                Panel(mid,1.774f,.319f,span-.441f,1.564f,.094f,.335f,blue,tint);
                for(int j=-1;j<=1;j++)B(mid+j*span*.236f,1.735f,.378f,.058f,1.656f,.05f,silver,chrome);
                for(int j=0;j<6;j++)B(mid,2.005f+j*.083f,.396f,span-.673f-j*.022f,.033f,.131f,almond);
            }else{
                int count=id==5?3:2;
                for(int j=0;j<count;j++){
                    float x=mid+span*((j+.5f)/count-.5f),unit=span/count;
                    Panel(x,1.647f,.125f,unit-.059f,2.126f,.263f,.311f,ivory);
                    Panel(x,1.647f,.271f,unit-.308f,1.887f,.108f,.249f,ink,tint);
                    B(x,1.649f,.351f,.034f,1.903f,.074f,ivory);
                    B(x,2.126f,.356f,unit-.312f,.046f,.053f,ivory);
                }
            }
            if(id==2)TicketWindow();
            float ledge=.311f-.072f*s*mid;
            if(id==4||id==5){
                // Two households have taken down the long window box and kept the sill.
                Tray(mid,ledge+.016f,.361f,span-.041f,.154f,.831f,.226f,ivory);
                for(int j=-1;j<=1;j++){
                    float at=mid+span*(.267f*j+.048f);
                    Vase(new V(at,ledge+.103f,.53f),j==-1?.934f:.69f,j==1?mango:sea,j==0);
                }
            }else if(id==2){
                // The queue faces a span of solid tiled wall below the ticket counter.
                for(int u=-1;u<=1;u+=2)Planter(mid+u*(span*.5f-.692f),ledge,.513f,1.278f,sea,0xffab29);
                Panel(mid,.616f,.293f,3.42f,.928f,.442f,.169f,sea,ceramic);
                for(int k=-6;k<=6;k++)B(mid+.227f*k,.628f,.522f,.041f,.789f,.04f,0x8ebeba,gel);
                B(mid,1.059f,.472f,3.466f,.092f,.144f,0xc78a44,chrome);
            }else{
                Planter(mid,ledge,.513f,span-.081f,id==6?sea:ivory,id==3?0xe83e21:id==6?0xda5d49:0xffab29);
            }
            B(mid,ledge-.422f,.352f,span-.12f,.843f,.669f,0xa87953,tapestry);
            Hit(mid,.408f,.321f,span,1.466f,.789f);
            if(id%3==0)Vase(new V(door-side*1.478f,-.072f*s*(door-side*1.478f),.594f),.883f,sea,true);
            for(int i=0;i<floors;i++){
                float y=first+i*2.971f;
                bool open=(id+i)%3!=0;
                float curve=open?.792f:1.246f;
                float reach=id==3?1.364f:.919f;
                Tray(0,y,-2.297f,w+.063f,.374f,4.592f+2*reach,curve,ivory,gel,.138f);
                Tray(0,y+.143f,-2.297f,w-.026f,.066f,4.492f+2*reach,curve,accent);
                B(0,y+1.566f,-3.746f,w-.407f,2.942f,5.824f,shell);
                if(!open){
                    Ribbon(.022f,y+1.594f,reach-.248f,w-.603f,1.662f,1.162f,0x315d62,7);
                    Tray(0,y+.48f,-1.74f,w-.281f,.735f,3.224f+2*reach,curve,shell,gel,.15f);
                    Tray(0,y+2.673f,-1.74f,w-.281f,.645f,3.224f+2*reach,curve,shell,gel,.15f);
                }else{
                    Ribbon(0,y+1.526f,-.628f,w-.98f,2.751f,.459f,blue,7);
                    Tray(-w*.5f+.461f,y+1.484f,-.29f,.329f,2.845f,1.816f,.16f,shell);
                    Tray(w*.5f-.46f,y+1.484f,-.29f,.329f,2.845f,1.816f,.16f,shell);
                    Balcony(-w*.5f+.39f,w*.5f-.391f,y+.188f,reach-.181f,(i+id)%3);
                    if(i==0&&id==2||id==5&&i==1)Drying(mid,y+.233f);
                    else{
                        Planter(door,y+.489f,reach-.18f,2.61f,ivory,id==1?0xef7225:0xc53258);
                        Vase(new V(mid,y+.184f,.024f),1.054f,accent,true);
                    }
                    if(id==4||id==6)for(int j=-3;j<=3;j++){
                        V p=new V(door+j*.398f,y+1.504f,.314f);
                        Box(p,new V(.091f,0,.198f),V.up*1.356f,new V(-.063f,0,.029f),accent,gel);
                    }
                }
            }
            Tray(0,top,-2.703f,w+.143f,.519f,7.767f,1.099f,ivory,gel,.224f);
            Tray(0,top+.292f,-2.771f,w-.323f,.143f,7.432f,1.874f,accent);
            if(id%2==1){
                Pod(new V(door,top+.254f,-1.961f),1.668f,1.111f,1.739f,0x3f8b91,tint);
                Loop(new V(door,top+.45f,-1.961f),V.right*1.714f,V.forward*1.738f,.082f,ivory);
            }else{
                Tray(1.668f,top+.929f,-3.831f,4.261f,1.601f,3.269f,.834f,shell);
                Tube(new V(0,top,-2.478f),new V(0,top+3.02f,-2.478f),.034f,silver,chrome,8,.014f);
                Pod(new V(0,top+2.252f,-2.478f),.478f,.087f,.478f,accent);
            }
            Finish();
        }
        static void Drying(float x,float y){
            for(int s=-1;s<=1;s+=2)Edge(new V(x+s*1.62f,y,-.357f),new V(x+s*1.62f,y+2.217f,.267f),.038f,silver,chrome);
            Wire(new V(x-1.62f,y+2.213f,.267f),new V(x+1.62f,y+2.213f,.267f),.081f,.008f,silver);
            for(int i=0;i<4;i++){
                int cloth=new[]{0xf0dbaf,0xda753f,0x65b7ac,0xf0dfc1}[i];
                float u=x+(i-1.5f)*.671f,top=y+2.129f+.031f*(u-x)*(u-x);
                for(int j=0;j<8;j++){
                    float a=u+(j-4)*.07f;
                    V Corner(int q,bool upper)=>new V(a+q*.07f,upper?top:top-.713f-i*.088f,upper?.267f:.28f+((j+q)%2)*.037f);
                    Quad(Corner(0,true),Corner(1,true),Corner(1,false),Corner(0,false),cloth,fabric,default,1);
                }
            }
        }
        static void SodaBar(){
            Lot("milk counter",-1,25.032f,3.88f);
            B(0,.512f,-5.595f,11.264f,4.07f,6.411f,0x91cfc6,ceramic);
            B(-3.671f,1.571f,-1.52f,3.882f,5.76f,3.488f,sea,ceramic);
            B(-4.78f,2.517f,-1.131f,.948f,6.41f,2.781f,mango,gel);
            B(4.302f,1.111f,-1.757f,2.652f,4.879f,3.767f,ivory,terrazzo);
            Tray(.16f,-.341f,-1.334f,10.972f,1.069f,4.321f,.592f,0xd0ba98,terrazzo);
            // Upturned, asymmetric roof planes tuck beneath the vertical fin.
            V v=new V(4.136f,.766f,0),w=new V(0,.312f,2.936f),u=new V(-1.13f,3.168f,-1.256f);
            Box(u+v*.5f,v*.5f,V.up*.147f,w,ivory,gel);
            Box(u+v*.5f+V.up*.174f,v*.5f,V.up*.044f,w,cherry,gel);
            v=new V(-4.64f,1.729f,0);
            Box(u+v*.5f,-v*.5f,V.up*.147f,w,ivory,gel);
            Box(u+v*.5f+V.up*.174f,-v*.5f,V.up*.044f,w,cherry,gel);
            Tray(4.331f,3.81f,-1.541f,3.211f,.261f,5.176f,.911f,ivory);
            for(int s=-1;s<=1;s+=2){
                V at=new V(2.374f,.136f,.811f);
                Tube(at,at+new V(s*.743f,3.815f+s*.118f,0),.068f,sea,gel,12,.096f);
            }
            Tray(.707f,.689f,-.556f,4.586f,1.116f,1.331f,.324f,sea);
            Tray(.707f,1.197f,-.521f,4.81f,.137f,1.49f,.425f,ivory,terrazzo);
            for(int j=0;j<3;j++){
                float x=.712f+(j-1)*1.028f;
                V p=new V(x,.188f,.474f);
                Pedestal(p,.708f,.266f);
                Pod(p+V.up*.714f,.299f,.098f,.289f,j==1?mango:cherry);
                Loop(p+V.up*.381f,V.right*.219f,V.forward*.219f,.018f,silver);
                float end=3.168f+.766f*(x+1.13f)/4.136f+.312f*.957f/2.936f;
                Tube(new V(x,2.694f,-.299f),new V(x,end,-.299f),.012f,ink);
                Tube(new V(x,end-.188f,-.299f),new V(x,end-.08f,-.299f),.096f,sea,gel,12,-1,true);
                Pod(new V(x,2.633f,-.299f),.174f,.206f,.179f,cream,opal);
            }
            for(int j=0;j<2;j++){
                float x=-2.621f-j*1.123f;
                Panel(x,1.256f,.487f,1.021f,2.109f,.694f,.184f,j==0?cherry:ivory);
                Panel(x,1.564f,.856f,.83f,1.224f,.096f,.123f,ink);
                for(int i=0;i<3;i++)for(int k=0;k<4;k++){
                    float px=x+.176f*(k-1.5f);
                    Tube(new V(px,1.087f+.34f*i,.926f),new V(px,1.305f+.34f*i,.926f),.066f,Pick(cream,sea,mango,cherry),gel,10,-1,true);
                    B(px,1.171f+.341f*i,.981f,.127f,.083f,.026f,cream);
                }
                Panel(x,.652f,.861f,.639f,.261f,.094f,.084f,gasket);
            }
            B(.536f,1.706f,-2.269f,4.742f,2.079f,.232f,ink,tint);
            for(int j=0;j<3;j++)B(.671f,1.338f+j*.438f,-1.952f,4.224f,.076f,.597f,ivory);
            for(int j=0;j<18;j++){
                V p=new V(R(-1.36f,2.569f),1.376f+.438f*(j%3),-1.891f);
                Tube(p,p+V.up*.241f,.07f,Pick(0xe3a52e,0xca4527,0xe4c094,sea),gel,8,.06f,true);
                Tube(p+V.up*.24f,p+V.up*.34f,.032f,ivory,gel,8,-1,true);
            }
            Panel(.538f,2.941f,-2.088f,3.143f,.681f,.176f,.156f,ivory);
            PrintFace(new V(.538f,2.941f,-1.989f),V.forward,2.964f,.538f,11);
            Vase(new V(3.89f,.296f,.491f),1.355f,ivory,true);
            Hit(-3.032f,1.159f,.657f,2.468f,2.609f,.672f);
            Hit(.747f,.528f,.493f,2.791f,1.151f,.681f);
            Finish();
            Begin("OR star sign",-2.832f,G(25.032f)+4.995f,22.76f,180);
            Tube(V.down*.982f,V.up*.731f,.045f,silver,chrome);
            Tube(V.down*.993f,V.down*.576f,.168f,sea,gel,16,.103f,true);
            Pod(V.zero,.549f,.549f,.132f,sea);
            Loop(V.forward*.054f,V.right*.532f,V.up*.532f,.039f,ivory);
            Star(V.forward*.149f,.444f,cream);
            Star(-V.forward*.149f,.444f,cream);
            Finish();
        }
        static void RoofGarden(int s,float start){
            float w=52.23f-start;
            Lot("winter garden "+s,s,start+w*.5f,3.381f);
            B(-s*.865f,-.316f,-2.168f,w-1.73f,1.917f,4.472f,0xae7553,tapestry);
            Tray(-s*.865f,.644f,-2.111f,w-1.697f,.211f,4.914f,.512f,ivory);
            B(0,1.215f,-7.11f,w,5.157f,6.871f,s==1?sea:almond,ceramic);
            Ribbon(0,2.172f,-3.209f,w-.146f,2.6f,.663f,lagoon,6);
            Tray(0,3.643f,-4.487f,w,.458f,4.137f,.663f,ivory);
            Tray(0,3.781f,-4.386f,w,.134f,4.331f,.744f,mango);
            Pod(new V(-1,3.914f,-4.451f),1.661f,.76f,1.917f,blue,tint);
            Planter(-s*.913f,.727f,-.293f,w-2.569f,ivory,s==1?0xf07232:0xe64635);
            for(int j=-1;j<2;j++)if(j!=0||s==1)Vase(new V(j*1.913f,.76f,-1.494f),1.215f,sea,true);
            Finish();
        }
        static void SaucerLamp(float x,float z,int s){
            Begin("OR lantern "+(int)z,x,G(z),z);
            Tube(V.down*.152f,V.up*.394f,.149f,ink,gel,14,.096f,true);
            Tube(V.up*.336f,V.up*2.71f,.063f,silver,chrome,12,.039f);
            V a=V.up*2.576f,b=new V(-s*.417f,3.226f,0);
            Tube(a,b,.056f,ink,gel,12,.038f);
            Pod(b,.324f,.288f,.324f,0xffe8bb,opal);
            Saucer(b+V.up*.101f,.586f,.111f,sea);
            Pod(b+V.up*.247f,.066f,.135f,.066f,mango);
            Hit(0,1,0,.257f,2.68f,.257f);
            Finish();
        }
        static void Outlook(){
            Begin("OR panorama",0,G(52),52);
            Tray(0,-.371f,.212f,14.93f,.794f,1.099f,.511f,pearl,terrazzo);
            for(int j=-6;j<=6;j++)B(1.051f*j,.516f,0,.046f,.947f,.117f,ink,gel);
            for(int j=1;j<=3;j++)Tube(new V(-7.13f,j*.229f,.016f),new V(7.13f,j*.229f,.016f),.015f,silver,chrome,8);
            Tray(0,1.015f,0,14.34f,.087f,.176f,.084f,cherry);
            for(int s=-1;s<=1;s+=2){
                Tray(s*5.283f,-.252f,-.823f,4.516f,.609f,1.56f,.291f,almond,terrazzo);
                Panel(s*4.173f,.491f,.023f,.624f,.944f,.36f,.157f,ivory);
                Star(new V(s*4.173f,.529f,-.184f),.231f,sea);
                B(s*4.173f,.931f,.021f,.17f,.147f,.127f,ink);
                for(int j=0;j<4;j++)Tray(5.62f*s,.321f,-1.403f+j*.144f,2.198f,.066f,.128f,.058f,walnut,veneer);
                for(int j=-1;j<=1;j+=2)Tray(5.62f*s+j*.782f,.178f,-1.199f,.157f,.271f,.479f,.064f,sea);
            }
            Finish();
        }
    }
}
