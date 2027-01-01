using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            static void Residence(){
                Lot("Fort - house 14",1,4.57f,4.821972f);
                Slab(new V(.034f,1.271f,-2.47f),9.089f,4.073f,4.936f,0xc9ab86,cast,.061f);
                // Retain the surveyed post and the printed centre of number 14.
                V post=new V(-1.315f,1.85f,.697f);
                Slab(post-Z*.334f,.106f,.131f,.679f,iron);
                Slab(post,.579f,.472f,.091f,0x193746,paintMetal,.03f);
                for(int i=-1;i<=1;i+=2){
                    Slab(post+Z*.05f+Y*i*.202f,.519f,.01f,.006f,ivory);
                    Slab(post+Z*.05f+X*i*.259f,.01f,.412f,.006f,ivory);
                    for(int s=-1;s<=1;s+=2)Bolt(post+Z*.056f+X*i*.216f+Y*s*.164f,.016f);
                }
                Number14(post.x,post.y,.759f,.284f,ivory,paintMetal);
                Slab(new V(0,1.275f,.056f),2.016f,2.711f,.281f,coal,steel,.023f);
                Slab(new V(0,1.253f,.216f),1.825f,2.486f,.072f,denim,enamel);
                for(int j=0;j<7;j++){
                    float f=j*.355f;
                    Slab(new V(j%2==0?-.273f:.257f,f+.192f,.261f),1.191f,.34f,.027f,Pick(denim,china,iron,0x63838a),enamel);
                    for(int s=-1;s<=1;s+=2)Bolt(new V(.824f*s,.266f+f,.284f));
                }
                Glass(new V(.0f,1.953f,.308f),1.336f,.523f,3,iron);
                Slab(new V(-.56f,1.018f,.295f),.286f,.419f,.067f,rust);
                Tube(new V(-.73f,1.16f,.391f),new V(-.471f,1.16f,.391f),.031f,silver,steel,10,-1,true);
                Slab(new V(0,.044f,.439f),2.295f,.151f,1.072f,0xb99b72,cast,.026f);
                for(int s=-1;s<=1;s+=2){
                    Glass(new V(s*2.946f,1.69f,.142f),1.645f,1.167f,3,denim);
                    for(int i=-2;i<=2;i++)Slab(new V(s*2.946f+i*.361f,1.69f,.234f),.02f,1.39f,.032f,iron);
                    Pipe(new V(s*4.064f,-.361f,.174f),new V(s*4.064f,3.85f,.174f),.072f,rust);
                }
                V meter=new V(1.395f,1.436f,.154f);
                Slab(meter,.584f,.903f,.262f,0x926c4c,enamel,.039f);
                for(int i=0;i<3;i++){
                    V p=meter+X*(i-1)*.173f;
                    Pipe(p-Y*1.661f,p-Y*.411f,.029f,coal);
                    Tube(p-Y*.193f+Z*.142f,p-Y*.193f+Z*.221f,.047f,i==0?redOx:ink,steel,8,-1,true);
                    Bolt(p+Y*.384f+Z*.144f);
                }
                Dial(meter+Y*.107f+Z*.162f,.167f);
                Blind(new V(0,2.983f,.148f),3.903f,1.357f,0xba6126);
                Boxcar(new V(-.943f,4.735f,.324f),7.294f,2.802f,3.135f,0xb45229);
                Glass(new V(-.84f,4.73f,.535f),2.365f,1.154f,4,coal);
                Text79(new V(-3.527f,5.273f,.412f),"R 14",.263f,ivory);
                Deck(new V(-1.081f,3.382f,.642f),6.691f,1.237f);
                Fence(new V(-4.391f,3.437f,1.194f),new V(2.256f,3.437f,1.194f),.98f,0xc9c2a5,6);
                Ladder(new V(2.956f,-.221f,.463f),4.545f);

                for(int j=0;j<5;j++){
                    V b=new V(3.46f+.257f*j,3.273f,-.24f);
                    Beam(b,b+Y*R(.276f,1.585f),.037f,rust);
                    Slab(b,.266f,.263f,.64f,tan,cast,.057f);
                }
                Finish();
            }
            static void Dial(V p,float r){
                Tube(p-Z*.058f,p+Z*.029f,r,coal,steel,28,-1,true);
                Tube(p+Z*.028f,p+Z*.036f,r*.819f,0xe4d6ab,paintMetal,28,-1,true);
                for(int i=0;i<=12;i++){
                    V a=Arc79((i-2)*PI/8);
                    Tube(p+Z*.041f+a*r*.602f,p+Z*.041f+a*r*.757f,r*.021f,i<3?redOx:ink,steel,5);
                }
                Tube(p+Z*.048f,p+Z*.048f+Arc79(2.236f)*r*.659f,r*.046f,redOx,steel,7);
            }
            static void Wheel(V p,float r){
                Ring(p,X*r*.73f,Y*r*.73f,r*.269f,0x292524,tyre);
                Ring(p-Z*r*.171f,X*r*.72f,Y*r*.72f,r*.19f,ink,tyre);
                Tube(p-Z*.094f,p+Z*.083f,r*.477f,silver,steel,20,-1,true);
                Tube(p+Z*.08f,p+Z*.107f,r*.306f,iron,steel,20,-1,true);
                for(int i=0;i<8;i++)Bolt(p+Arc79(i*PI/4)*r*.226f+Z*.11f,.025f);
                for(int j=0;j<34;j++){
                    V v=Arc79(j*PI/17);
                    PlainBox(p+v*r*.988f,v*r*.018f,Arc79(j*PI/17+PI*.5f)*r*.064f,Z*r*.182f,0x231e1d,tyre);
                }
            }
            static void Seat(V p,int c){
                for(int i=-1;i<=1;i+=2){
                    for(int s=-1;s<=1;s+=2){
                        V a=X*i+Z*s;
                        Tube(p+a*.223f,p+a*.181f+Y*.465f,.016f,iron);
                    }
                    Tube(p+X*.19f*i-Y*.024f+Z*.212f,p+X*.19f*i+Y*.912f+Z*.262f,.017f,iron);
                }
                Slab(p+Y*.453f,.461f,.064f,.432f,c,enamel,.021f);
                Slab(p+Y*.829f+Z*.262f,.468f,.186f,.035f,c,enamel,.016f);
            }
            static void Coach(){
                Lot("Fort - bus cafe",-1,3.92f,5.049f);
                Slab(new V(0,.409f,-1.31f),8.994f,.696f,2.683f,coal,steel,.121f);
                Slab(new V(0,1.029f,-1.24f),9.222f,.894f,2.662f,0x287877,enamel,.176f);
                Slab(new V(0,2.794f,-1.24f),9.262f,.423f,2.703f,ivory,enamel,.129f);
                Slab(new V(0,3.016f,-1.279f),8.964f,.224f,2.536f,silver,steel,.097f);
                Slab(new V(0,1.972f,-2.488f),8.987f,1.362f,.127f,0x2a2521,plank);
                for(int s=-1;s<=1;s+=2){
                    Wheel(new V(s*2.992f,.537f+s*.195f,.147f),.511f);
                    for(int i=0;i<2;i++){
                        V a=new V((2.107f+i*1.139f)*s,2.033f,-.019f);
                        Glass(a+Z*.105f,1.024f,1.047f,1,ivory);
                    }
                    for(int i=0;i<3;i++){
                        V p=new V(s*(1.628f+1.152f*i),2.018f,0);
                        Slab(p,.087f,1.32f,.214f,ivory,enamel);
                    }
                    Slab(new V(s*4.371f,2.068f,-1.26f),.103f,1.133f,2.436f,0x253538,window);
                    for(int i=-1;i<=1;i++)Slab(new V(s*4.462f,2.038f,-1.248f+i*1.189f),.134f,1.228f,.104f,ivory);
                    Slab(new V(s*4.68f,.693f,-1.214f),.211f,.172f,2.759f,silver,steel,.038f);
                    for(int t=-1;t<=1;t+=2){
                        V a=new V(s*4.608f,1.089f,-1.218f+t*.969f);
                        Tube(a,a+X*.081f*s,.164f,coal,steel,16,-1,true);
                        Tube(a+X*.086f*s,a+X*.092f*s,.124f,ivory,paintMetal,16,-1,true);
                    }
                    for(int j=0;j<5;j++)Slab(new V(s*4.619f,.868f+j*.091f,-1.307f),.036f,.048f,1.151f,j%2==0?ink:iron);
                    Slab(new V(0,1.328f+s*.073f,.101f),8.973f,.047f,.02f,s==1?ivory:yolk,enamel);
                    for(int i=0;i<5;i++){
                        float u=i*.88f*s;
                        Slab(new V(u,-.081f+.072f*u,-.052f),.137f,.963f,.164f,iron);
                        Slab(new V(u,.072f*u+.043f,.037f),.313f,.106f,.456f,tan,cast);
                    }
                }
                // Interior coffee counter, steel urn, stacked cream cups and a chalk board.
                Slab(new V(0,1.204f,-1.137f),3.212f,.184f,2.34f,timber,plank);
                for(int j=0;j<3;j++)Slab(new V(0,1.468f+.449f*j,-2.157f),3.316f,.053f,.417f,timber,plank);
                for(int j=0;j<26;j++){
                    V p=new V((j%9-4)*.331f,1.51f+(j/9)*.449f,-2.123f);
                    Tube(p,p+Y*R(.098f,.24f),.076f,Pick(ivory,rust,china,lime,redOx),enamel,9,-1,true);
                }
                Slab(new V(0,1.402f,.309f),3.759f,.102f,.688f,0xb47c47,plank,.027f);
                for(int i=0;i<2;i++){
                    V p=new V(-1.227f+i*.433f,1.458f,.328f);
                    Tube(p,p+Y*.528f,.184f,i==0?silver:redOx,steel,20,-1,true);
                    Ring(p+Y*.466f,X*.187f,Z*.187f,.017f,ink);
                    Tube(p+Y*.519f,p+Y*.607f,.184f,coal,steel,19,.033f,true);
                    Pipe(p+Y*.141f,p+Y*.141f+Z*.26f,.021f,coal);
                }
                for(int i=0;i<7;i++){
                    V p=new V(.414f+.241f*(i%4),1.455f+.133f*(i/4),.319f);
                    Tube(p,p+Y*.14f,.06f,ivory,enamel,16,.084f,true);
                    Tube(p+Y*.141f,p+Y*.145f,.072f,ink,tyre,16,-1,true);
                    Ring(p+Y*.076f+X*.084f,X*.033f,Y*.037f,.009f,ivory,enamel,10);
                }
                Blind(new V(0,2.767f,.068f),4.303f,1.107f,0xb93623,true);
                Sign(new V(0,3.417f,.119f),"   CAFE",4.319f,.997f,0x742820,ivory);
                V cup=new V(1.167f,3.303f,.171f);
                Quad(cup-X*.18f-Y*.17f,cup+X*.18f-Y*.17f,cup+X*.241f+Y*.131f,cup-X*.241f+Y*.131f,ivory,paintMetal);
                Ring(cup-X*.23f,X*.123f,Y*.091f,.023f,ivory,paintMetal,12);
                Slab(cup-Y*.211f,.628f,.047f,.01f,ivory,paintMetal);
                for(int j=-1;j<=1;j++){
                    V tip=cup+X*.133f*j+Y*.187f;
                    Hose(tip,tip+X*.116f+Y*.089f,tip-X*.127f+Y*.178f,tip+Y*.281f,.021f,ivory,paintMetal,7);
                }
                for(int s=-1;s<=1;s+=2){
                    Beam(new V(s*1.417f,3.969f,.036f),new V(s*1.417f,2.978f,-.661f),.072f);
                    V p=new V(2.47f*s,.187f*s,1.183f);
                    Tube(p,p+Y*.092f,.293f,iron,steel,14,.122f,true);
                    Tube(p,p+Y*.739f,.064f,denim,steel,10);
                    Tube(p+Y*.73f,p+Y*.808f,.46f,ivory,enamel,26,-1,true);
                    Seat(p+X*.717f+Y*.052f,redOx);Seat(p-X*.71f-Y*.052f,china);
                }
                Beam(new V(-2.533f,3.119f,-.062f),new V(-2.533f,3.119f,1.566f),.074f);
                V mark=new V(-2.533f,2.59f,1.357f);
                for(int s=-1;s<=1;s+=2)Tube(mark+X*s*.402f+Y*.243f,mark+X*s*.402f+Y*.522f,.013f,iron);
                int begin=pts.Count;
                Sign(mark,"OPEN",1.257f,.658f,yolk,coal,tagBoard);
                for(int i=begin;i<pts.Count;i++)ids[i]=new Vector2(tagBoard,mark.y+.512f);
                Boxcar(new V(-.182f,4.347f,-3.176f),8.63f,3.624f,3.11f,denim);
                Glass(new V(1.426f,4.79f,-2.964f),2.591f,1.113f,5,iron);

                Finish();
            }
        }
    }
}
