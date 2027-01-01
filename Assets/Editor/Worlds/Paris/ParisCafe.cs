using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void GarageParis(float w,int c){
            float span=w-.941f;
            B(0,1.413f,.159f,span,3.638f,.321f,c,rail);
            B(0,2.951f,.345f,span+.119f,.523f,.334f,0xb7b4ad,rail);
            SignParis(16,0,2.958f,.516f,span-.099f,.491f);
            B(0,2.637f,.347f,span+.146f,.147f,.432f,c,rail);
            int n=6;
            for(int j=0;j<n;j++){
                float x=span*((j+.5f)/n-.5f),u=span/n;
                B(x,1.137f,.348f,u-.051f,2.784f,.136f,0x55524c,rail);
                Pane(x,1.94f,.451f,u-.132f,.71f,1,2,c,0x252526,pane,.024f);
                for(int f=-2;f<=2;f++)Thin(x+u*f*.173f,.691f,.43f,.028f,1.561f,.045f,0x424242);
                if(j==n/2-1||j==n/2){
                    B(x*.47f,1.024f,.52f,.038f,.281f,.152f,pewter,191);
                    B(x,1.348f,.47f,.465f,.085f,.043f,0x9b978e,rail);
                }
            }
            SignParis(17,0,2.444f,.445f,2.316f,.151f);
        }
        static void Commerce(int side,float w,int shop,int c){
            bool cinema=shop==6, cafe=shop==0;
            float span=w-.86f, half=span*.5f, pitch=(span-1.55f)*.5f;
            B(0,1.43f,.164f,span,3.857f,.286f,c,oak);
            if(shop==4||shop==12){
                float sign=side>0?1:-1;
                float edge=sign*(half-.64f);
                B(edge,3.043f,.828f,.054f,.047f,.811f,soot,rail);
                Tube(At(edge,2.496f,1.269f),At(edge,2.496f,1.211f),.351f,c,rail,24,-1,true);
                Tube(At(edge,2.772f,1.237f),At(edge,3.046f,1.237f),.026f,soot,rail,10);
                for(int k=-1;k<=1;k+=2)Imprint(shop==4?4:12,At(edge,2.503f,k<0?1.201f:1.276f),V.left*(k*.566f),V.up*.12f);
            }
            for(int s=-1;s<=1;s+=2){
                float x=s*(.775f+.5f*pitch),low=G(x*side);
                B(s*(half-.139f),1.453f,.366f,.282f,3.71f,.242f,c,oak);
                B(s*(half-.14f),2.619f,.389f,.384f,.16f,.293f,Tone(c,1.33f),oak);
                B(s*(half-.14f),.347f+low,.39f,.382f,.735f,.291f,Tone(c,1.22f),oak);
                float sw=pitch-.438f;
                B(x,.298f+low,.327f,sw,.72f,.105f,Tone(c,1.295f),oak);
                for(int j=0;j<3;j++)B(x+sw*.315f*(j-1),low+.332f,.387f,sw*.282f,.442f,.037f,c,oak);
                B(x,low+.647f,.418f,pitch-.25f,.093f,.292f,0x89857d,zinc);
                float ht=1.991f-low;
                Pane(x,2.647f-.5f*ht,.339f,sw,ht,cinema?1:2,1,c,cinema?0x272727:0x41403b);
                B(x,2.318f,.417f,sw,.047f,.045f,Tone(c,1.52f),oak);
                if(cinema||shop==4||shop==12){
                    float ph=Min(1.388f-low,sw*.965f);
                    int print=cinema?s<0?28:29:shop==4?s<0?30:35:s<0?35:28;
                    B(x,1.503f+low*.5f,.481f,ph*.793f+.13f,ph+.14f,.093f,0xaaa9a1,zinc);
                    SignParis(print,x,1.503f+low*.5f,.53f,ph*.793f,ph);
                    if(cinema){
                        for(int j=-1;j<=1;j+=2)SignParis(j==-1?8:9,x+j*1.034f,1.415f,.487f,.643f,.146f);
                    }
                }else if(cafe||shop==20){
                    for(int k=0;k<9;k++){
                        float u=x+sw*(k-4)*.091f;
                        if(cafe&&s<0&&Abs(u+1.65f)<.752f)continue;
                        V origin=At(u,low+.698f,.506f);
                        ParisBottle(origin,R(.18f,.328f),Pick(0x27251d,0x535349,0x8d8278));
                    }
                }else if(shop==10||shop==18){
                    SignParis(shop==10?11:19,x,1.745f,.467f,sw*.875f,.258f,0xf4f1e8);
                }
            }
            B(0,1.346f,.367f,1.542f,2.733f,.156f,Tone(c,1.36f),oak);
            Pane(0,1.503f,.452f,1.307f,1.885f,2,1,c,0x383837);
            B(0,.286f,.463f,1.417f,.343f,.052f,c,oak);
            for(int s=-1;s<=1;s+=2){
                B(s*.349f,.18f,.498f,.65f,.145f,.032f,0x8b826e,brass);
                B(s*.092f,1.102f,.576f,.044f,.391f,.058f,0xac9879,brass);
                B(s*.092f,1.19f,.551f,.053f,.094f,.121f,0xac9879,brass);
            }
            B(0,-.063f,.517f,1.661f,.269f,.599f,0x958d82,stone);
            B(0,3.012f,.364f,span+.142f,.639f,.394f,c,oak);
            B(0,3.368f,.418f,span+.192f,.119f,.556f,Tone(c,1.34f),oak);
            B(0,2.687f,.407f,span+.176f,.099f,.507f,Tone(c,1.25f),oak);
            SignParis(shop,0,3.027f,.565f,Min(span*.867f,4.931f),.527f);
            if(cinema){
                B(0,2.983f,1.143f,span-.17f,.429f,1.556f,soot,rail);
                SignParis(7,0,2.982f,1.927f,span*.697f,.376f);
                for(int s=-1;s<=1;s+=2){
                    Edge(At(s*half*.81f,3.56f,.084f),At(s*half*.81f,3.154f,1.832f),.041f,soot);
                    B(0,2.993f+s*.239f,1.15f,span-.097f,.062f,1.686f,0xd1cfc9,zinc);
                }
                for(int j=-11;j<=11;j++)Disc(At(.367f*j,2.706f,1.791f),.048f,.062f,0xf5e9c8,glow,10);
                for(int j=-1;j<=1;j+=2){
                    Disc(At(1.197f*j,.074f,1.155f),.15f,.301f,0x424343,rail,14);
                    Disc(At(1.197f*j,.591f,1.155f),.038f,.897f,pewter,rail,10);
                    Pod(At(1.197f*j,1.057f,1.155f),.077f,.077f,.077f,0xd1cfc4,brass,12);
                }
                Wire(At(-1.197f,.996f,1.155f),At(1.197f,.996f,1.155f),.347f,.032f,0x353334);
                B(.61f,3.466f,1.923f,4.572f,.431f,.192f,soot,rail);
                SignParis(6,.61f,3.466f,2.024f,4.248f,.396f);
                BladeParis(-half+.65f,5.733f,.895f,4.481f,33);
            }else if(cafe||shop==20||shop==14){
                float run=cafe?1.79f:1.183f;
                int n=cafe?39:27;
                float sw=span/n;
                for(int i=0;i<n;i++){
                    float x=sw*(i+.5f)-half;
                    int stripe=i%2==0?milk:c;
                    V a=At(x-sw*.5f,2.672f,.531f),b=a+At(0,-.418f,run-.531f),d=V.right*sw;
                    Quad(a,a+d,b+d,b,stripe,202);
                    Quad(b,b+d,b+d-V.up*.18f,b-V.up*.18f,stripe,202);
                    V m=b+d*.5f-V.up*.179f;
                    for(int j=0;j<8;j++){
                        V Sector(int k)=>m+At(Cos(PI*k/8)*sw*.5f,-Sin(PI*k/8)*.085f,0);
                        Face(m,Sector(j),Sector(j+1),stripe,202);
                    }
                }
                for(int j=0;j<=4;j++){
                    float x=(half-.021f)*(.5f*j-1);
                    Tube(At(x,1.814f,.312f),At(x,2.238f,run),.018f,soot,rail,8);
                    Tube(At(x,2.671f,.529f),At(x,2.24f,run),.023f,pewter,rail,8);
                }
                Tube(At(-half,2.23f,run),At(half,2.23f,run),.027f,pewter,zinc,10);
                if(cafe){
                    BladeParis(-half+.487f,4.638f,.655f,2.339f,32);
                    B(-1.65f,.832f,.667f,.966f,.121f,.722f,c,oak);
                    foreach(float x in new[]{-1.969f,-1.329f})Edge(At(x,.222f,.397f),At(x,.814f,.911f),.039f,soot);
                    ParisRadio(At(-1.65f,.894f,.833f));
                }
            }else if(shop==10)BladeParis(-half+.512f,6.061f,.712f,4.347f,34);
            else if(shop!=18)SignParis(shop+1,0,2.538f,.596f,1.275f,.164f);
        }
        static void BladeParis(float x,float y,float w,float h,int tile){
            float z=tile==32?1.46f:1.61f;
            int ink=tile==34?milk:soot;
            for(int s=-1;s<=1;s+=2){
                float b=y+s*(h*.405f);
                Edge(At(x,b,.076f),At(x,b,z),.067f,soot);
                B(x,b,.1f,.234f,.287f,.214f,0x444441,rail);
                B(x,y+s*h*.5f,z,.292f,.06f,w+.112f,pewter,zinc);
                B(x,y,z+s*w*.5f,.261f,h,.044f,pewter,zinc);
            }
            B(x,y,z,.228f,h,w,ink,rail);
            for(int s=-1;s<=1;s+=2)Imprint(tile,At(x+.118f*s,y,z),V.forward*(s*w*.933f),V.up*(h-.087f));
        }
        static void ParisRadio(V p){
            Box(p+V.up*.186f,V.right*.29f,V.up*.186f,V.forward*.132f,0x483a33,oak);
            Box(p+V.up*.183f+V.forward*.139f,V.right*.263f,V.up*.156f,V.forward*.016f,0xb6a98d,rail);
            for(int j=0;j<12;j++)Edge(p+At(-.243f,.048f+.013f*j,.158f),p+At(.24f,.048f+.013f*j,.158f),.006f,0x594738);
            Box(p+At(0,.259f,.16f),V.right*.161f,V.up*.039f,V.forward*.006f,soot,rail);
            for(int j=-11;j<=11;j++)Edge(p+At(j*.013f,.286f,.168f),p+At(j*.013f,j%3==0?.246f:.266f,.168f),.003f,milk);
            for(int j=-1;j<=1;j+=2)Tube(p+At(j*.208f,.264f,.154f),p+At(j*.208f,.264f,.195f),.034f,milk,rail,12,-1,true);
            Tube(p+At(.216f,.343f,0),p+At(.391f,.806f,0),.004f,0xdcdccc,rail);
        }
        static void ParisBottle(V p,float h,int c){
            Tube(p,p+V.up*(h*.58f),.043f,c,pane,10,-1,true);
            Tube(p+V.up*(h*.58f),p+V.up*(h*.731f),.043f,c,pane,10,.016f);
            Tube(p+V.up*(h*.731f),p+V.up*h,.016f,c,pane,10,-1,true);
            Disc(p+V.up*(h*.35f),.044f,h*.253f,0xded6bf,wall,10);
            Disc(p+V.up*h,.019f,.012f,0xaaa198,rail,10);
        }
        static void TerraceParis(){
            Strip(-4.6f,4.6f,-16.6f,-14.99f,-.014f,0x8b8984,path);
            for(int j=0;j<3;j++){
                V p=P(-2.715f,j==0?-1.69f:j==1?3.807f:5.94f);
                V center=p+V.up*.734f;
                Tube(p-V.up*.043f,p+V.up*.083f,.239f,soot,rail,24,.11f,true);
                Tube(p+V.up*.079f,center,.049f,soot,rail,14);
                Tube(center-V.up*.127f,center,.05f,pewter,rail,16,.207f);
                Disc(center,.365f,.076f,pewter,191);
                Disc(center+V.up*.041f,.354f,.015f,j==2?0x58524c:milk,stone);
                if(j<2){
                    V cup=center+At(.204f,.051f,.064f);
                    Disc(cup,.09f,.014f,milk,stone);
                    Tube(cup+V.up*.006f,cup+V.up*.082f,.036f,milk,stone,18,.054f,true);
                    Loop(cup+At(.056f,.049f,0),V.right*.028f,V.up*.023f,.006f,milk,14);
                    Disc(cup+V.up*.084f,.047f,.003f,0x36251e,oak,16);
                    Tube(cup+At(.06f,.012f,-.054f),cup+At(-.056f,.012f,-.059f),.004f,0xa49f94,191);
                    Pod(cup+At(-.053f,.012f,-.059f),.022f,.004f,.012f,0xb2ada6,191,10);
                    if(j==1){
                        V news=center+At(-.106f,.058f,-.018f);
                        V a=At(.067f,0,-.247f),fold=At(-.336f,0,-.091f);
                        Box(news,a*.5f,V.up*.009f,fold*.5f,0xc8c6b9,wall);
                        Imprint(30,news+V.up*.01f,-a,fold);
                    }else ParisBottle(center+At(-.123f,.049f,.068f),.24f,0x524334);
                }
                for(int s=-1;s<=1;s+=2){
                    if(j==2&&s==-1)continue;
                    V dir=At(j==1&&s==-1?.71f:.26f,0,s).normalized;
                    V a=p+dir*.618f;
                    Bentwood(P(a.x,a.z),dir);
                }
            }
            V top=P(-2.475f,.117f,1.084f),u=At(.91f,0,.415f).normalized,b=V.Cross(u,V.up);
            for(int s=-1;s<=1;s+=2){
                V offset=b*s*.224f;
                V lo=top+offset;
                lo.y=G(lo.z)+.209f;
                Box((top+lo)*.5f,u*.337f,(top-lo)*.5f,b*.025f,0x614a32,oak);
                if(s<0)Imprint(31,(top+lo)*.5f-b*.029f,u*.59f,(top-lo)*.919f);
                for(int k=-1;k<=1;k+=2){
                    V foot=lo+u*k*.342f+b*s*.045f;
                    Edge(P(foot.x,foot.z,-.026f),top+u*k*.342f,.045f,0x453126,oak);
                }
            }
            // Short runs of aerial service cable with wall insulators.
            for(int j=0;j<3;j++){
                float z=j==0?8.034f:j==1?26.751f:44.741f;
                V a=P(j==0?-3.52f:j==1?-4.01f:-3.64f,z,6.811f),b0=P(j==0?3.47f:j==1?3.85f:3.78f,z+1.05f,j<2?7.334f:6.24f);
                Wire(a,b0,.557f,.014f,soot);
                Wire(a+V.up*.128f,b0+V.up*.128f,.59f,.01f,soot);
                foreach(V end in new[]{a,b0}){
                    Tube(end-V.up*.108f,end+V.up*.203f,.051f,soot,rail,8,-1,true);
                    Edge(end,end+V.right*Sign(end.x)*.23f,.069f,soot);
                }
            }
        }
        static void Bentwood(V p,V back){
            V right=V.Cross(back,V.up),seat=p+V.up*.457f;
            int wood=0x593f2f;
            Disc(seat,.213f,.068f,wood,oak,20);
            Disc(seat+V.up*.035f,.189f,.019f,0x9d8764,oak,20);
            Loop(p+V.up*.218f,V.right*.195f,V.forward*.195f,.017f,wood,16);
            for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2){
                V v=back*s+right*k;
                V foot=p+v*.181f;
                Tube(P(foot.x,foot.z,-.019f),seat+v*.132f,.017f,wood,oak,8,.023f);
            }
            for(int j=0;j<2;j++){
                float span=.181f-.077f*j;
                V Arch(float t)=>seat+back*(.146f+.072f*Sin(t))+right*(span*Cos(t))+V.up*((.472f-.095f*j)*Sin(t));
                for(int i=0;i<22;i++)Tube(Arch(i*PI/22),Arch((i+1)*PI/22),.021f-j*.006f,wood,oak,7);
            }
        }
    }
}
