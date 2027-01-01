using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Behind the ladder: the winding wheel and the counterweight pit sit
            // on the same sight line as the service door, one block farther back.
            static void WindingHouse(){
                Lot("Fort - eastern headframe",1,32.41f,23.781f);
                Slab(new V(0,4.842f,-5.279f),18.841f,17.757f,10.152f,0x95694b,cast);
                Slab(new V(.619f,17.624f,-6.36f),10.732f,16.608f,10.516f,0x613522,tin);
                Slab(new V(0,13.641f,-.355f),7.918f,9.678f,.694f,0x302825,darkIron);
                for(int j=-4;j<=4;j++)Slab(new V(j*.907f,13.891f,.006f),.158f,9.18f,.332f,0x53392e);
                for(int i=-1;i<=1;i+=2){
                    V shoe=new V(i*4.879f,.263f,.437f);
                    V top=new V(i*2.831f,32.694f,-.443f);
                    Slab(shoe+Y*4.246f,2.612f,12.284f,2.388f,0x704637,cast);
                    Beam(shoe,top,1.127f,iron);
                    Beam(shoe+X*i*2.92f-Z*1.317f,top,.779f,0xa84f30);
                    for(int j=0;j<6;j++){
                        float t=.247f+j*.122f;
                        V a=V.Lerp(shoe,top,t);
                        V b=V.Lerp(shoe+X*i*2.92f-Z*1.317f,top,t+.099f);
                        Slab(a+Z*.12f,1.236f,.392f,1.172f,j%3==0?0xb3884b:0x613126);
                        Beam(a,b,.317f,rust);
                    }
                    Slab(new V(i*4.151f,14.197f,.761f),.528f,12.252f,1.102f,0x8d462b);
                    Pipe(new V(i*3.438f,4.802f,.899f),new V(i*3.438f,20.246f,.899f),.158f,0xb07531);
                    V bearing=new V(i*1.518f,31.813f,.189f);
                    Tube(bearing-Z*3.157f,bearing,1.609f,0x5e3c2c,steel,16,-1,true);
                    Ring(bearing+Z*.333f,X*1.283f,Y*1.283f,.245f,0xb98039,steel,18);
                    V tie=new V(8.627f*i,13.94f,-1.41f);
                    Slab(tie-Y*.214f,1.116f,1.107f,1.157f,rust);
                    Wire(bearing+Y*1.329f+Z*.228f,tie,1.414f,.116f);
                    Pipe(bearing+X*i*1.464f,bearing+X*i*1.464f-Y*14.949f,.057f,ink);
                    Beam(top,top+Y*.806f,.133f,iron);
                    MarkerLight(top+Y*.806f,.246f);
                }
                for(int j=0;j<2;j++){
                    V deck=new V(0,10.098f+j*7.761f,1.194f);
                    Deck(deck,12.153f,3.562f,0x843f28);
                    Fence(deck-X*6.031f+Z*1.69f+Y*.138f,deck+X*6.031f+Z*1.69f+Y*.138f,1.146f,0xd6a450,10);
                    Pipe(deck-X*6.136f+Z*1.838f-Y*.457f,deck+X*6.136f+Z*1.838f-Y*.457f,.213f,j==1?iron:0x346065);
                }
                V winch=new V(0,13.926f,.916f);
                Tube(winch-Z*.81f,winch,3.261f,0x252121,steel,36,-1,true);
                Ring(winch+Z*.188f,X*3.174f,Y*3.174f,.207f,0xb68e57,steel,32);
                RotorHub(winch+Z*.183f,2.937f,0xa5582c);
                Gear(winch+Z*.591f,1.027f,0xb99861,18);
                Slab(new V(0,22.464f,-.791f),7.178f,7.607f,1.176f,0x675a49,cast);
                for(int j=-1;j<=1;j++)Spillway(new V(j*2.134f,20.224f,-.12f),1.62f,4.452f,0xb59169);
                Deck(new V(0,26.219f,-1.198f),9.531f,5.273f,0x6a3929);
                Slab(new V(0,28.098f,-1.414f),6.973f,3.586f,3.108f,0x487272,enamel);
                Glass(new V(.058f,28.392f,.228f),6.433f,1.894f,6,coal);
                Slab(new V(0,29.942f,-1.146f),7.795f,.31f,3.843f,rust);
                Slab(new V(0,31.636f,-1.179f),6.784f,.662f,1.614f,iron);
                Chimney(new V(-4.167f,25.536f,-3.416f),8.953f,.373f);
                Finish();
            }
            // The old western concrete shell was subdivided over time. The lower
            // galleries are sealed with sheet metal; the upper ones are still open.
            static void GalleryStack(){
                Lot("Fort - cliff tenements",-1,35.284f,25.26f);
                Slab(new V(0,8.347f,-6.181f),25.362f,23.886f,12.307f,0x7e6454,cliffs);
                for(int j=0;j<4;j++){
                    float h=15.317f+4.871f*j,w=22.13f-j*3.988f;
                    V mid=new V(-.473f+j*.747f,h,-.521f-j*1.67f);
                    Slab(mid-Z*4.139f,w,5.347f,8.218f,j%2==0?0x946b4d:0xb59168,cast);
                    V row=mid+Z*.093f;
                    if(j==0){
                        for(int l=-3;l<=3;l++)Spillway(row+X*l*2.868f-Y*1.763f,1.938f,3.794f,0xbe9365);
                    }else{
                        Slab(row,w-1.023f,3.796f,.23f,0x292729,darkIron);
                        int rooms=j==1?7:j==2?5:4;
                        for(int i=0;i<=rooms;i++){
                            float segment=(w-1.081f)/rooms;
                            V bay=row+X*((i-rooms*.5f)*segment);
                            Slab(bay+Z*.426f,.399f,4.538f,1.177f,0x8d684d,cast);
                            if(i<rooms&&(j*3+i)%4<2){
                                V boarding=bay+X*(segment*.5f)+Z*.231f;
                                Flute(boarding-Y*.563f,segment-.392f,2.595f,(i+j)%3==0?0x356466:0x894131);
                            }
                        }
                    }
                    V deck=row-Y*2.187f+Z*.759f;
                    Deck(deck,w+.816f,2.411f,iron);
                    Fence(deck-X*(w*.5f)+Z*1.127f+Y*.124f,deck+X*(w*.5f)+Z*1.127f+Y*.124f,1.136f,j==2?ochre:rust,7);
                }
                V cap=new V(1.651f,32.462f,-7.221f);
                Tank(cap,2.83f,4.619f,0x76422c);
                Chimney(cap+X*3.851f,7.33f,.296f);
                for(int j=0;j<3;j++){
                    V foot=new V(6.514f+j*.817f,4.013f,.274f);
                    Pipe(foot,foot+Y*(16.333f-j*.924f),.267f,j==2?rust:iron);
                }
                Wire(cap+Y*4.932f,cap-X*13.064f-Y*12.741f+Z*5.977f,2.5f,.088f);
                Finish();

                // A bank of refinery silos glimpsed above the first pair of stairs.
                Lot("Fort - tar separator",1,1.51f,25.431f);
                Slab(new V(-.347f,6.318f,-4.773f),25.993f,20.176f,12.331f,0x674735,cast);
                for(int j=-1;j<=1;j++){
                    float h=j==0?20.616f:j<0?13.561f:8.676f;
                    V p=new V(j*7.788f,15.986f,j==0?-5.218f:-2.876f);
                    Tube(p,p+Y*h,3.876f,j==0?0x7b4329:0x5e6560,steel,24,3.317f,true);
                    for(int i=0;i<=4;i++){
                        V band=p+Y*(i*h*.25f);
                        Tube(band,band+Y*.243f,4.032f-.148f*i,i==3?0xb49568:iron,steel,23,-1,true);
                    }
                    Tube(p+Y*h,p+Y*(h+2.353f),3.326f,rust,steel,24,.973f,true);
                    Chimney(p+Y*(h+2.16f),j==1?6.233f:4.017f,.401f);
                }
                Deck(new V(.05f,14.024f,1.812f),25.937f,2.248f,iron);
                Pipe(new V(-12.8f,13.219f,2.57f),new V(12.773f,13.219f,2.57f),.417f,0x8a4931);
                Finish();
            }
            // Offset the distant gables from the near workshops so they only
            // occupy the side views, never the view across the ravine to the statue.
            static void UpperWorks(){
                WindingHouse();GalleryStack();
                Lot("Fort - cable exchange",-1,2.627f,26.948f);
                Slab(new V(0,8.231f,-6.631f),28.16f,21.618f,13.1f,0x8d6c4d,cliffs);
                Slab(new V(-3.119f,19.117f,-7.037f),13.169f,16.136f,10.482f,0x705847,cast);
                for(int j=-2;j<=2;j++){
                    V dock=new V(-3.118f+j*2.483f,18.319f,-1.72f);
                    Spillway(dock,1.721f,6.362f,0xa37952);
                }
                Slab(new V(-3.226f,26.712f,-5.367f),14.586f,.672f,11.267f,iron);
                CrowNest(new V(-5.713f,26.99f,-2.59f),2.017f,6.328f,0x8e3923);
                Chimney(new V(.841f,26.891f,-3.172f),6.683f,.561f);
                Tank(new V(7.082f,19.093f,-3.817f),3.297f,4.169f,0x42585d);
                Finish();
                // A higher, offset silhouette at the far end of the tenements.
                Lot("Fort - dockside grain bins",1,44.717f,27.667f);
                for(int j=0;j<2;j++){
                    V basePoint=new V(j*7.133f-2.491f,-4.659f,-4.574f*j);
                    V cap=basePoint+Y*(27.514f+j*6.716f);
                    Tube(basePoint,cap,4.81f,0x8f7453,cast,18,4.148f,true);
                    Tube(cap,cap+Y*2.817f,4.361f,0x683726,steel,18,1.674f,true);
                    for(int i=0;i<3;i++){
                        V a=cap-Y*i*2.85f;
                        Tube(a-Y*.155f,a+Y*.155f,4.414f,iron,steel,18,-1,true);
                    }
                    Pipe(basePoint+Z*4.765f,cap+Z*4.317f,.236f,rust);
                }
                Finish();
                Begin("Fort - high lines");
                for(int s=-1;s<=1;s+=2){
                    V start=P(s*26.117f,2.75f,s==1?26.7f:24.18f);
                    V end=P(s*25.143f,31.089f,s==1?31.856f:27.946f);
                    for(int j=0;j<3;j++){
                        V v=Y*(.714f*j);
                        Wire(start-v,end-v,4.052f+j*1.248f,.065f);
                    }
                    V upper=P(s*25.253f,-.209f,21.74f);
                    V lower=P(s*4.821f,-15.873f,6.207f);
                    Beam(lower-Y*1.164f,lower+Y*.173f,.156f,iron);
                    Slab(lower-Y*.926f,.414f,.326f,.642f,0x793d29);
                    Tube(lower-Y*.129f,lower+Y*.09f,.166f,ivory,enamel,9);
                    Wire(upper,lower,3.148f,.069f);
                }
                Finish();
            }
        }
    }
}
