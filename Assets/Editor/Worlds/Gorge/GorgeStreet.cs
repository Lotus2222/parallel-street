using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            const int wardTile=1046,wardBlue=0x628ba3,wardIvory=0xc9c9bc;

            static void BalconyDistrict(){
                var saved=Random.state;
                Random.InitState(290718);
                // Each stack has its own landing datum. The outer gallery steps back
                // in the middle, then turns round the downstream end of the block.
                WardStack(-1,9.02f,15.67f,4.78f,8,2,0);
                WardStack(-1,15.67f,24.49f,4.42f,7,3,1);
                WardStack(-1,24.49f,30.72f,5.66f,6,2,2);
                WardStack(-1,31.94f,35.99f,3.93f,5,1,3);
                WardCorner();
                WardStack(1,10.02f,15.19f,4.17f,7,2,4);
                WardStack(1,15.19f,25.01f,11.28f,6,3,5);
                WardLanding();
                WardWatch();
                WashHouse();
                Random.state=saved;
            }

            // Local Z projects out of the wall. Local X points upriver on the left.
            static void WardStack(int side,float lo,float hi,float setback,int floors,int bays,int block){
                float w=hi-lo,pitch=w/bays;
                float lift=block==5?3.217f+G(20.45f)-G(lo):4.045f;
                float storey=block==4?3.055f:2.934f;
                float h=lift+storey*(floors-1);
                int skin=block<4?wardTile:limeCoat;
                int wall=block<4?Pick(0xbac4c4,0xd0cec0,0xbbbcb8):block==4?0x997b64:0x978f7e;
                Begin("Gorge - gallery "+block,side*setback,G(lo),(lo+hi)*.5f,-90*side);
                Slab(new V(0,h*.5f-.55f,-5.125f),w+.04f,h+1.1f,8.45f,wall,skin);
                Slab(new V(0,(h+lift)*.5f,-.445f),w-.012f,h-lift,.902f,wall,skin);
                Slab(new V(0,lift*.5f-1,-.39f),w-.012f,lift+2,.88f,block==4?0x785647:0x88867d,block==4?redBrick:1041);
                if(block!=5)WardArcade(w,pitch,bays,block,.074f,setback,side);
                else{
                    WardWindow(new V(.22f,1.95f,.064f),1.9f,1.21f,3,0x464338,false);
                }
                float origin=-w*.5f;
                for(int j=1;j<floors;j++){
                    float y=lift+storey*(j-1);
                    float depth=block==0?1.868f:block==1?1.76f:block==2?1.392f:block==3?1.365f:block==4?1.143f:1.08f;
                    if(j==floors-1)depth-=.26f;
                    Slab(new V(0,y,.5f*depth),w-.012f,.167f,depth+.015f,0x878781,rough);
                    Slab(new V(0,y-.12f,depth-.086f),w-.021f,.195f,.192f,wall,skin);
                    for(int i=0;i<bays;i++){
                        float x=origin+pitch*(i+.5f);
                        if(block==5&&i==1&&j==1)continue; // The stairhead opens here.
                        bool bayWindow=(block==1&&i==1)||(block==4&&i==0)||(block==2&&i==0&&j>2);
                        V floor=new V(x,y,0);
                        int colour=Pick(0x687877,0x62574c,0x888b81,0x8d8a7d,0x485359);
                        if(bayWindow){
                            Slab(floor+Y*1.484f+Z*.41f,pitch-.042f,2.817f,.87f,wall,skin);
                            Slab(floor+Y*.395f+Z*.859f,pitch-.03f,.582f,.049f,block<3?wardBlue:old,skin);
                            WardWindow(floor+Y*1.657f+Z*.875f,pitch-.399f,1.725f,4,colour,j%3!=0);
                            WardAwning(floor+Z*.867f+Y*2.627f,pitch-.243f,.925f,j%3==0);
                            if(j<4||R()<.55f)Cooler(floor+Z*1.204f+Y*.421f-X*(pitch*.23f),j==1);
                            continue;
                        }
                        bool glass=block==3?j%2==0:R()<.265f;
                        WardWindow(floor+Y*1.329f+Z*.052f,pitch-.355f,2.409f,3,colour,false);
                        V lip=floor+Z*depth;
                        for(int s=-1;s<=1;s+=2){
                            if(s==-1&&i!=0)continue;
                            if(block==3&&s>0)continue;
                            V f=lip+X*(pitch*.5f*s);
                            Slab(f+Y*1.458f-Z*.167f,.17f,2.88f,.342f,wall,skin);
                            Slab(f+Y*.556f-Z*(depth+.108f)*.5f,.115f,1.017f,depth-.108f,wall,skin);
                            Slab(f-Y*.28f-Z*depth*.56f,.188f,.374f,depth*.87f,0x847f71,rough);
                        }
                        if(glass){
                            Slab(lip+Y*.519f-Z*.054f,pitch-.115f,.838f,.133f,wall,skin);
                            WardWindow(lip+Y*1.839f-Z*.085f,pitch-.193f,1.704f,5,0x99a299,j%2==1);
                        }else{
                            WardRail(lip,pitch-.11f,wall,skin,block<3||j%2==1);
                            if(block!=5&&(j<=3||R()<.66f))WardLaundry(lip,pitch);
                            if(R()<.78f)WardPot(lip+X*(.34f*pitch)-Z*.111f+Y*1.052f);
                        }
                        if(j<4||R()<.66f)
                            WardAwning(lip+Y*2.749f-Z*.057f,pitch-.119f,block==3?.65f:.866f,block==4||R()<.27f);
                        if((i+j)%3==0&&block!=3)
                            Cooler(lip-X*(pitch*.263f)+Y*.514f+Z*.268f,j<3);
                    }
                    for(int s=-1;s<=1;s+=2){
                        if(block==3&&s>0)continue;
                        for(int k=0;k<3;k++){
                            V q=new V(s*w*.5f,y+1.512f,-1.638f-2.627f*k);
                            Slab(q,.06f,1.506f,1.775f,Pick(0x293532,0x354344,0x4e5550),paneGlass);
                            Slab(q+Y*.323f,.094f,.058f,1.843f,0x887f70,steel);
                            Slab(q-Y*.803f,.34f,.116f,1.958f,old,rough);
                            for(int m=-1;m<=1;m++)Slab(q+Z*(m*.86f),.095f,1.54f,.05f,pipe,steel);
                        }
                    }
                }
                Slab(new V(0,h,-3.92f),w+.113f,.227f,10.83f,0x8e8b7e,rough);
                Slab(new V(0,h+.355f,1.26f),w,.634f,.18f,wall,skin);
                Slab(new V(.24f*w,h+.985f,-2.55f),w*.39f,1.875f,3.24f,0x9c9383,limeCoat);
                Slab(new V(.24f*w,h+1.931f,-2.55f),w*.39f+.416f,.137f,3.779f,0x514f47,roof);
                for(int s=-1;s<=1;s+=2){
                    float x=s*(w*.5f-.133f);
                    V p=new V(x,.21f,.205f);
                    Tube(p,p+Y*h,.064f,0xa7a393,paint,9);
                    Tube(p+X*.132f*s,p+X*.132f*s+Y*(h-.31f),.028f,0x575749,steel,6);
                    for(float y=.79f;y<h;y+=1.477f)
                        Slab(p+Y*y-Z*.07f,.204f,.045f,.324f,0x6c655b,steel);
                }
                Finish();
            }

            static void WardWindow(V p,float w,float h,int count,int frameCol,bool cage){
                float pane=w/count;
                Slab(p,w+.087f,h+.087f,.096f,0x343633,wood);
                int tint=Pick(0x546462,0x57676d,0x303d41,0x34464d,0x536365);
                for(int i=0;i<count;i++){
                    V q=p+X*(pane*(i+.5f)-w*.5f)+Z*(.065f+.029f*(i%2));
                    Slab(q,pane-.032f,h,.039f,Tone(tint,R(.62f,1.16f)),paneGlass);
                    Slab(q-X*pane*.5f,.045f,h+.046f,.099f,frameCol,paint);
                    Slab(q+Y*(.287f*h),pane,.044f,.078f,frameCol,paint);
                    if(R()<.38f)Slab(q+X*(pane*.379f)+Z*.036f-Y*.074f,.023f,.156f,.041f,pipe,steel);
                }
                for(int s=-1;s<=1;s+=2)Slab(p+Y*(h*.5f*s)+Z*.076f,w+.058f,.056f,.144f,frameCol,paint);
                Slab(p+X*(w*.5f)+Z*.081f,.048f,h+.04f,.109f,frameCol,paint);
                if(!cage)return;
                V f=p+Z*.357f;
                int n=CeilToInt(w/.147f);
                for(int j=0;j<=n;j++)Slab(f+X*(w*(j/(float)n-.5f)),.017f,h+.13f,.018f,0x777971,steel);
                for(int j=-1;j<=1;j++)
                    Slab(f+Y*(j*h*.488f),w+.057f,.021f,.025f,0x6e7977,steel);
                for(int j=-1;j<=1;j+=2)
                    Slab(f+Y*j*(h*.5f+.04f)-Z*.149f,w+.092f,.064f,.396f,0x848782,steel);
            }

            static void WardRail(V p,float w,int c,int k,bool solid){
                if(solid){
                    Slab(p+Y*.496f-Z*.05f,w,.84f,.143f,c,k);
                    Slab(p+X*(w*.331f)+Y*.502f+Z*.031f,.248f,.829f,.026f,wardBlue,wardTile);
                }else{
                    for(int i=0;i<=15;i++)Slab(p+X*(w*(i/15f-.5f))+Y*.519f,.022f,.89f,.03f,0x5b6563,steel);
                    Slab(p+Y*.682f,w,.033f,.048f,pipe,steel);
                }
                Slab(p+Y*.962f-Z*.045f,w,.093f,.241f,0xb3b3a8,rough);
                Slab(p+Y*1.031f-Z*.116f,w,.044f,.297f,0x979584,step);
            }
            static void WardPot(V p){
                float r=R(.102f,.146f);
                Tube(p,p+Y*.196f,r*.73f,Pick(0x95543b,0x674b36,0x979780),rough,9,r,true);
                Tube(p+Y*.146f,p+Y*.198f,r+.011f,0x805745,rough,9);
                SideWeeds(p+Y*.19f,r*3.48f,r*3.997f);
            }
            static void WardLaundry(V p,float w){
                float width=w-.489f;
                V q=p+Y*2.318f-Z*.263f;
                Tube(q-X*width*.51f,q+X*width*.51f,.018f,0x997755,wood,7);
                for(int i=-1;i<=1;i+=2)Beam(q+X*(width*.49f*i),q+X*((w*.5f-.05f)*i)+Y*.42f,.018f);
                int n=Min(6,FloorToInt(width/.539f));
                for(int i=0;i<n;i++){
                    if(i>1&&R()<.19f)continue;
                    V a=q+X*((i+.5f)/n-.5f)*width;
                    bool shirt=R()<.685f;
                    if(shirt){
                        Beam(a,a+Y*(-.205f)+X*.187f,.013f,dirty);
                        Beam(a,a+Y*(-.205f)-X*.187f,.013f,dirty);
                        a-=Y*.125f;
                    }
                    Wash(a,X,R(.343f,.401f),R(.613f,1.109f),Pick(0xe4d6bb,0x6c3f4c,0x273743,0x516880,0x8f4854,0x514843,0x415058),shirt);
                }
            }
            static void WardAwning(V p,float w,float reach,bool faded){
                int c=faded?Pick(0x788c99,0xa6a38e,0x61787d):Pick(0x426d90,0x3f7295,0x446996,0x578199);
                SunBlind(p,w,reach,c);
            }

            static void WardArcade(float w,float pitch,int bays,int block,float y,float setback,int side){
                float d=Min(setback-2.794f,1.509f);
                Slab(new V(0,3.876f,d*.493f),w,.223f,d+.074f,0x938e7d,rough);
                Slab(new V(0,3.291f,d-.116f),w,.984f,.249f,block==4?0x90806b:0xafb1a8,block==4?limeCoat:wardTile);
                Slab(new V(0,2.794f,d-.097f),w+.025f,.085f,.326f,0x606961,steel);
                for(int i=0;i<=bays;i++){
                    float x=-w*.5f+i*pitch;
                    V q=new V(x+(i==0?.139f:i==bays?-.139f:0),y,d-.228f);
                    Slab(q+Y*1.485f,.29f,3.053f,.41f,0x969787,rough);
                    Slab(q+Y*.012f,.326f,1.707f,.435f,0x536766,dado);
                    if(i==bays)continue;
                    V a=new V(x+pitch*.5f,y,.104f);
                    float drop=y+G(0)-G(pitch*(side<0?bays-i:i+1));
                    int n=CeilToInt(drop/.16f);
                    for(int t=0;t<n;t++){
                        float depth=d-.152f-.217f*(n-1-t);
                        Slab(a+Z*(depth*.5f)-Y*(.137f+.16f*t),pitch-.018f,.268f,depth,0x7f7b6c,step,.016f);
                    }
                    bool grocery=block==1&&i==1;
                    if(grocery){
                        V sign=new V(a.x,3.322f,d+.052f);
                        Slab(sign,pitch+.34f,.792f,.089f,0x304e5b,steel);
                        Poster(sign+Z*.052f,-X*(pitch+.254f),Y*.714f,5);
                        WardWindow(a+Y*1.614f+Z*.041f,pitch-.392f,1.608f,4,0x647674,false);
                        Slab(a+Y*.441f+Z*.37f,pitch-.69f,.872f,.753f,0x776a53,wood);
                        Slab(a+Y*.899f+Z*.37f,pitch-.573f,.081f,.886f,0xa89f86,wood);
                        for(int k=-5;k<=5;k++){
                            V bottle=a+X*k*.145f+Y*.949f+Z*R(.27f,.53f);
                            float h=R(.182f,.266f);
                            int hue=Pick(0x684537,0x396054,0x905c38,0x777b55);
                            Tube(bottle,bottle+Y*h,.052f,hue,paint,8,.049f,true);
                            Tube(bottle+Y*h,bottle+Y*(h+.071f),.022f,hue,paint,7,-1,true);
                            Tube(bottle+Y*.043f,bottle+Y*.121f,.055f,0xcebf9c,paint,8);
                        }
                    }else if((i+block)%3==0||block==3){
                        V b=a+Y*1.254f;
                        Slab(b+Z*.037f,pitch-.398f,2.514f,.118f,0x202424,wood);
                        WardWindow(a+Y*2.319f+Z*.147f,pitch-.517f,.322f,4,0x756a55,false);
                        float gate=(pitch-.663f)*.51f;
                        for(int t=-1;t<=1;t+=2){
                            V hinge=a+X*gate*t+Y*1.046f+Z*.144f;
                            V v=-X*t*(gate*.439f)+Z*(t==1?.154f:.048f);
                            V normal=V.Cross(v,Y).normalized;
                            PlainBox(hinge+v,v,Y*1.045f,normal*.031f,0x534837,wood);
                            PlainBox(hinge+v+Y*.315f+normal*(-t*.038f),v*.894f,Y*.623f,normal*.013f,0x273433,paneGlass);
                            for(int m=0;m<4;m++)
                                PlainBox(hinge+v+Y*(.832f-.319f*m)+normal*(-t*.056f),v*.961f,Y*.012f,normal*.012f,0x8b816a,wood);
                            V grip=hinge+v*1.894f+Z*.061f;
                            Tube(grip-Y*.171f,grip+Y*.131f,.022f,old,steel,7);
                        }
                    }else{
                        int colour=Pick(0x526861,0x536673,0x7d766b,0x707978);
                        float width=pitch-.468f;
                        Slab(a+Y*1.244f+Z*.04f,width,2.474f,.113f,colour,roller);
                        Slab(a+Y*2.516f+Z*.139f,width+.112f,.248f,.348f,0x58625c,steel,.031f);
                        for(int t=-1;t<=1;t+=2)Slab(a+X*(t*width*.5f)+Y*1.246f+Z*.071f,.074f,2.475f,.158f,0x494f4e,steel);
                        Slab(a+Y*.085f+Z*.116f,width,.109f,.058f,pipe,steel);
                        Slab(a+Y*.18f+Z*.143f,.36f,.044f,.097f,old,steel);
                    }
                }
            }

            // The downstream end of the tiled block is seen again from the rubble.
            static void WashHouse(){
                Begin("Gorge - laundry return",-8.14f,G(31.94f),35.99f);
                Slab(new V(0,1.384f,.052f),8.391f,4.819f,.157f,0x9a937d,limeCoat);
                Slab(new V(0,.206f,.15f),8.361f,1.935f,.077f,0x657368,dado);
                Slab(new V(0,3.792f,.184f),8.565f,.168f,.389f,0x827b6d,rough);
                WardWindow(new V(2.386f,1.87f,.194f),1.947f,1.325f,3,0x484740,true);
                WardWindow(new V(-2.701f,1.87f,.194f),1.428f,1.325f,2,0x434a42,false);
                Slab(new V(-.235f,1.101f,.205f),1.725f,2.47f,.126f,0x443e31,wood);
                for(int i=-3;i<=3;i++)Slab(new V(-.235f+i*.225f,1.035f,.278f),.217f,2.418f,.065f,0x517269,paint);
                WardAwning(new V(-.191f,2.759f,.192f),2.581f,1.453f,true);
                Poster(new V(1.002f,1.534f,.159f),-X*.543f,Y*.824f,3,0xbab198);
                for(int j=0;j<4;j++){
                    V pipeFoot=new V(1.214f,4.045f+2.934f*j,.144f);
                    if(j%2==0)Cooler(pipeFoot+Y*.641f+Z*.245f,true);
                    V p=pipeFoot+X*1.357f;
                    for(int s=-1;s<=1;s+=2){
                        V a=p+X*.98f*s+Y*1.942f-Z*.172f;
                        Tube(a,a+Z*.996f,.024f,pipe);
                        Beam(a-Y*.415f,a+Z*.786f,.031f);
                    }
                    V pole=p+Y*1.922f+Z*.777f;
                    Tube(pole-X*1.438f,pole+X*1.364f,.026f,pipe);
                    if(j==1||j==3)WardAwning(p+Y*2.489f,2.31f,.732f,true);
                }
                for(int i=0;i<2;i++){
                    V a=new V(i==0?3.851f:-1.783f,-.237f,.269f);
                    Tube(a,a+Y*16.077f,.073f,0x858276,paint,9);
                    for(int j=0;j<10;j++)Tube(a+Y*j*1.559f,a+Y*(j*1.559f+.112f),.088f,pipe,steel,8);
                }
                Wire(new V(-4.099f,4.169f,.169f),new V(3.93f,4.489f,.355f),1.106f,.021f,ink);
                for(int i=0;i<4;i++)Jar(new V(1.194f+i*.62f,-.008f,.627f),R(.157f,.28f),brickRed,true);
                Finish();
            }
            static void WardCorner(){
                Begin("Gorge - returned galleries",-5.93f,G(31.94f),31.94f,180);
                Slab(new V(4.628f,7.41f,.604f),5.213f,16.982f,1.221f,0x8f897c,rough);
                Slab(new V(.11f,1.65f,.403f),4.062f,4.281f,.969f,0x817969,1041);
                WardWindow(new V(-.317f,1.358f,.904f),2.083f,1.547f,3,0x526562,true);
                for(int j=0;j<4;j++){
                    float y=4.045f+2.934f*j;
                    V p=new V(-.711f,y,1.153f);
                    Slab(p-Z*.572f,5.264f,.166f,1.15f,0x979486,rough);
                    Slab(p+X*2.549f+Y*1.384f-Z*.467f,.153f,2.811f,.982f,wardIvory,wardTile);
                    WardWindow(new V(.077f,y+1.37f,.054f),3.446f,2.22f,4,0x6f7168,false);
                    WardRail(p,5.282f,wardIvory,wardTile,true);
                    Slab(p-X*2.55f+Y*1.432f,.163f,2.853f,.176f,wardBlue,wardTile);
                    Slab(p-X*2.574f+Y*.514f-Z*.62f,.13f,.95f,1.159f,wardIvory,wardTile);
                    for(int k=-1;k<=1;k++)WardPot(p+Y*1.053f-X*(1.535f+k*.354f)-Z*.115f);
                    if(j!=1)WardLaundry(p+X*.538f,3.11f);
                }
                Finish();
            }

            static void WardLanding(){
                // Retaining walls terminate either side of a flight across the contour.
                Begin("Gorge - upper court",0,G(20.45f),20.45f);
                Slab(new V(7.283f,-.585f,0),8.07f,1.187f,9.713f,0x817e72,1041);
                for(int i=0;i<20;i++){
                    float h=(i+1)*.165f;
                    for(int t=-1;t<=1;t+=2){
                        Slab(new V(4.178f+i*.302f,h-.14f,t*.731f),R(.311f,.331f),.277f,1.454f,
                            Tone(0x888474,R(.73f,1.074f)),step,.023f);
                    }
                }
                Slab(new V(10.109f,1.442f,0),.198f,3.713f,3.291f,0x857d6b,1041);
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<6;i++){
                        V p=new V(4.203f+i*1.191f,.095f+i*.646f,1.364f*s);
                        Tube(p,p+Y*.949f,.029f,0x6b5443,steel,8);
                        if(i<5)Tube(p+Y*.944f,p+X*1.191f+Y*1.59f,.036f,0x456056,paint,9);
                    }
                    float x=s>0?7.49f:8.112f;
                    float z=s>0?3.126f:-3.311f;
                    float h=s>0?8.531f:11.56f;
                    Slab(new V((x+11.36f)*.5f,h*.5f-.528f,z),11.36f-x,h+1.141f,3.093f,0x866c57,s>0?redBrick:1041);
                    Slab(new V((x+11.36f)*.5f,h+.083f,z),11.87f-x,.19f,3.352f,0x747061,rough);
                    for(float y=1.64f;y<h-.49f;y+=2.957f){
                        V q=new V(x-.042f,y,z);
                        Slab(q,.121f,1.559f,1.632f,0x323836,paneGlass);
                        for(int i=-2;i<=2;i++)
                            Slab(q-X*.079f+Z*i*.409f,.102f,1.639f,.037f,0x676152,wood);
                        Slab(q-X*.122f-Y*.78f,.344f,.096f,1.913f,0x938772,rough);
                    }
                    V a=new V(x-.127f,.057f,z+s*1.271f);
                    Tube(a,a+Y*h,.071f,0x666859,paint,10);
                }
                V pit=new V(4.089f,.173f,-2.836f);
                Slab(pit,1.822f,.714f,2.336f,0x847965,1041);
                Slab(pit+Y*.364f,1.934f,.115f,2.494f,0x948978,step,.025f);
                Slab(pit+Y*.431f,1.603f,.031f,2.203f,0x4b4031,rough);
                Fig(pit+Y*.454f,6.414f,1);
                for(int i=0;i<11;i++)
                    SideWeeds(pit+Y*.444f+X*R(-.681f,.66f)+Z*R(-.94f,.94f),R(.34f,.817f),R(.27f,.681f));
                Finish();
                Begin("Gorge - stairhead",11.28f,G(20.45f),20.45f,-90);
                WardWindow(new V(0,4.519f,.128f),2.26f,2.366f,3,0x726951,false);
                WardAwning(new V(0,5.917f,.156f),2.916f,1.167f,true);
                Finish();
            }

            static void WardWatch(){
                Begin("Gorge - community gate",4.63f,G(25.01f),28,-90);
                Slab(new V(0,2.662f,-6.36f),5.93f,7.326f,7.43f,0x8f876f,1041);
                Slab(new V(0,-.371f,-.761f),5.952f,1.228f,4.019f,0x837864,1041);
                for(int i=0;i<4;i++)
                    Slab(new V(.09f,-.26f+.138f*i,1.565f-i*.177f),5.778f,.17f,.486f,Tone(0x847e71,R(.83f,1.07f)),step,.019f);
                V news=new V(-1.36f,1.929f,.495f);
                for(int t=-1;t<=1;t+=2){
                    V leg=news+X*t*1.19f;
                    Slab(leg-Y*.29f,.087f,2.911f,.092f,0x416260,steel);
                    Slab(leg+Y*.793f,.076f,.487f,.163f,0x8b897e,steel);
                }
                Slab(news,2.735f,1.389f,.111f,0x374c4e,steel);
                Poster(news+Z*.062f,-X*2.611f,Y*1.301f,6);
                Slab(news+Y*.887f,2.926f,.094f,.764f,0x334d50,steel);
                Slab(news+Y*.814f+Z*.296f,1.114f,.054f,.047f,0xffefd0,1047);
                V hut=new V(1.517f,.256f,.157f);
                Slab(hut+Y*1.495f-Z*1.448f,2.629f,2.977f,2.866f,0xacab99,limeCoat);
                Slab(hut+Y*.437f-Z*1.462f,2.688f,.887f,2.968f,0x596e68,dado);
                Slab(hut+Y*2.985f-Z*1.213f,2.846f,.177f,3.88f,0x8f9185,rough);
                WardWindow(hut-X*.464f+Y*1.636f+Z*.029f,1.346f,1.242f,3,0x545d52,false);
                Slab(hut-X*.465f+Y*1.019f+Z*.192f,1.629f,.101f,.496f,0x796d59,wood);
                Slab(hut+X*.772f+Y*1.089f+Z*.056f,.909f,2.172f,.117f,0x454d46,wood);
                Slab(hut+X*.776f+Y*1.528f+Z*.129f,.717f,.972f,.027f,0x373b36,paneGlass);
                Slab(hut+X*.501f+Y*.964f+Z*.154f,.039f,.202f,.093f,0xb1ad8e,steel);
                V plaque=hut+Y*2.517f+Z*.153f;
                Slab(plaque,1.28f,.432f,.188f,0x4b5852,paint);
                Slab(plaque+Z*.098f,1.212f,.396f,.026f,0xfceac3,1047);
                Poster(plaque+Z*.119f,-X*1.167f,Y*.369f,7);
                Slab(hut+Y*2.841f+Z*.417f,1.23f,.079f,.094f,0xffdf9c,1047);
                for(int i=0;i<4;i++)WardPot(new V(-2.61f+i*.334f,.243f,.773f));
                Finish();
            }
        }
    }
}
