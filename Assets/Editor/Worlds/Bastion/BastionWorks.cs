using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            static void Barrel(V p,int c,float size=1){
                float r=.319f*size,h=.925f*size;
                Tube(p,p+Y*h,r,c,enamel,18,-1,true);
                for(int j=0;j<4;j++){
                    V a=p+Y*(h*(.019f+j*.317f));
                    Tube(a,a+Y*.028f,r*.1f+r,iron,steel,18,-1,true);
                }
                Tube(p+Y*h+X*.179f,p+Y*(h+.038f)+X*.179f,.039f,ink,steel,9,-1,true);
            }
            static void Repair(){
                Lot("Fort - rewound motors",1,15.88f,5.399f);
                Slab(new V(0,1.843f,-2.696f),9.965f,4.946f,1.316f,0x825639,cast);
                for(int s=-1;s<=1;s+=2){
                    Boxcar(new V(3.866f*s,1.505f,.038f),2.421f,4.171f,3.449f,s==1?denim:rust);
                    Glass(new V(3.991f*s,1.895f,.234f),1.53f,1.264f,2,iron);
                    for(int j=0;j<2;j++){
                        V a=new V(2.628f*s,-.296f,1.351f-j*3.193f);
                        Beam(a,a+Y*4.735f,.189f);
                        Beam(a+Y*3.369f,a+Y*4.302f-X*s*.874f,.129f,redOx);
                        Slab(a+Y*.294f,.321f,.671f,.349f,iron);
                    }
                }
                Deck(new V(0,4.114f,-.563f),10.621f,4.656f,redOx);
                Fence(new V(-4.969f,4.206f,1.586f),new V(4.999f,4.206f,1.586f),.994f,silver,9);
                Sign(new V(-.193f,3.608f,1.491f),"REPAIR",4.363f,.924f,yolk,0x252c32);
                Boxcar(new V(.527f,5.623f,-2.778f),7.238f,2.794f,3.095f,0x536763);
                Slab(new V(3.751f,5.249f,-1.484f),2.295f,2.274f,2.611f,rust);
                V bench=new V(.804f,.807f,-.986f);
                Slab(bench,3.157f,.161f,.8f,timber,plank);
                for(int s=-1;s<=1;s+=2)Slab(bench+X*s*1.413f-Y*.494f,.157f,.991f,.678f,rust);
                for(int j=0;j<12;j++){
                    V p=new V(.324f+j*.166f,1.973f,-1.926f);
                    float a=R(.182f,.526f);
                    Ring(p,X*.054f,Y*.054f,.014f,silver,steel,10);
                    Beam(p-Y*.037f,p-Y*a,.039f,silver);
                    Tube(p-Y*(a+.096f),p-Y*a,.048f,j%2==0?redOx:denim,enamel);
                }
                Slab(new V(1.812f,.496f,.738f),1.027f,1.198f,.713f,0x962516,enamel,.029f);
                for(int j=0;j<6;j++){
                    V a=new V(1.812f,.096f+j*.175f,1.119f);
                    Slab(a,.923f,.155f,.073f,redOx,enamel);
                    Slab(a+Z*.051f,.36f,.032f,.041f,silver);
                }
                for(int j=0;j<3;j++){
                    float x=j*1.043f-.956f;
                    V a=new V(x,2.316f-.147f*j,-.12f);
                    Wire(a,new V(x,3.974f,-.12f),.107f,.013f);
                    Ring(a-Y*.329f,X*.344f,Y*.344f,.093f,ink,tyre,20);
                }
                for(int i=0;i<3;i++)Ring(new V(-3.757f,.422f+i*.281f,1.063f),X*.414f,Z*.414f,.153f,ink,tyre,24);
                V p0=new V(-.708f,.677f,1.079f);
                Slab(p0-Y*.468f,2.557f,.193f,1.043f,iron);
                for(int s=-1;s<=1;s+=2)Slab(p0-Y*.532f+X*1.003f*s,.288f,.392f,.821f,coal);
                Slab(p0-X*.619f+Y*.148f,1.196f,1.038f,.947f,yolk,enamel,.084f);
                for(int j=-3;j<=3;j++)Slab(p0-X*.615f+Z*.484f+Y*(.131f+.085f*j),.809f,.048f,.024f,ink);
                Tube(p0,p0+X*1.159f,.408f,lime,steel,24,-1,true);
                for(int i=0;i<16;i++)Tube(p0+X*.062f*i,p0+X*(.062f*i+.021f),.446f,coal,steel,19,-1,true);
                Pipe(p0+X*.497f+Z*.456f,p0+X*.497f+Y*.803f+Z*.456f,.047f,rust);
                Dial(p0+X*.498f+Y*.751f+Z*.457f,.176f);
                Pipe(p0-X*.472f+Y*.551f,p0-X*.472f+Y*1.066f,.097f,coal);
                for(int j=0;j<3;j++)Barrel(new V(3.117f+j*.771f,-.219f-j*.055f,.818f),j==1?redOx:china,.963f);
                Finish();
            }
            static void Tank(V p,float r,float h,int c,bool railings=true){
                Tube(p,p+Y*h,r,c,enamel,32,-1,true);
                for(int j=0;j<=4;j++){
                    V a=p+Y*(j*.25f*h);
                    Tube(a-Y*.038f,a+Y*.041f,r+.044f,j==2?ivory:iron,steel,32,-1,true);
                }
                for(int j=0;j<16;j++){
                    V a=p+Rad(PI*j/8)*r;
                    Tube(a,a+Y*h,.018f,Tone(c,.646f),steel,6);
                    if(railings&&j%2==0)Tube(a+Y*h,a+Y*(h+.76f),.023f,yolk,enamel);
                }
                if(railings)Ring(p+Y*(h+.76f),X*r,Z*r,.025f,yolk,enamel,32);
                Tube(p+Y*h,p+Y*(h+.131f),r*.295f,coal,steel,20,-1,true);
                Pipe(p+Y*(h+.11f),p+Y*(h+.406f),.088f,iron);
            }
            static void WheelTap(V p,float r){
                Tube(p-Z*.244f,p+Z*.032f,.044f,coal,steel,10,-1,true);
                Ring(p,X*r,Y*r,.026f,redOx,enamel,24);
                for(int j=0;j<5;j++)Tube(p,p+Arc79(j*tau79/5)*r,.015f,redOx,enamel,7);
                Bolt(p+Z*.052f,.037f);
            }
            static void Water(){
                Lot("Fort - header tank",-1,26.07f,5.412f);
                Slab(new V(.671f,2.489f,-3.981f),9.82f,6.718f,3.849f,0xb6966e,cast);
                for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2){
                    V p=new V(s*1.95f,-.278f,t*1.497f-.816f);
                    Slab(p+Y*.361f,.42f,.974f,.42f,iron);
                    Beam(p,p+Y*4.28f,.183f,rust);
                    Beam(p+Y*.869f,p-X*s*3.879f+Y*4.079f,.087f,iron);
                    Beam(p+Y*.869f,p-Z*t*3.002f+Y*4.079f,.089f,iron);
                }
                Deck(new V(0,3.878f,-.62f),5.669f,4.765f);
                Tank(new V(0,4.002f,-.682f),2.164f,3.758f,0x437888);
                Sign(new V(0,6.731f,1.571f),"WATER",3.356f,1.03f,ivory,denim);
                Text79(new V(0,4.864f,1.493f),"03",.783f,ivory);
                Ladder(new V(-2.364f,.028f,1.961f),4.692f,.603f);
                Fence(new V(-2.013f,3.976f,1.647f),new V(2.732f,3.976f,1.647f),.968f,redOx,5);
                Pipe(new V(1.364f,4.533f,.16f),new V(1.364f,4.533f,1.666f),.142f,rust);
                Pipe(new V(1.364f,4.537f,1.666f),new V(1.364f,1.963f,1.666f),.142f,rust);
                Bend(new V(1.034f,1.963f,1.666f),X*.33f,-Y*.33f,.142f,rust);
                Pipe(new V(1.036f,1.633f,1.666f),new V(-1.606f,1.633f,1.666f),.143f,china);
                WheelTap(new V(1.365f,2.428f,1.963f),.341f);
                Dial(new V(.744f,1.94f,1.881f),.198f);
                Pipe(new V(.744f,1.598f,1.68f),new V(.744f,1.916f,1.781f),.038f,iron);
                Slab(new V(-.321f,.197f,1.816f),2.654f,.619f,.719f,0xb19471,cast,.039f);
                Slab(new V(-.321f,.518f,1.816f),2.46f,.035f,.548f,0x47463d,steel);
                for(int j=0;j<3;j++){
                    V a=new V(-1.217f+j*.842f,1.631f,1.684f);
                    Pipe(a,a+Z*.31f,.053f,iron);
                    Pipe(a+Z*.315f,a+Z*.315f-Y*.288f,.048f,iron);
                    WheelTap(a+Z*.414f,.111f);
                    V bucket=a-Y*1.097f+Z*.313f;
                    Tube(bucket,bucket+Y*.325f,.158f,j==1?redOx:silver,steel,19,.208f,true);
                    Tube(bucket+Y*.323f,bucket+Y*.329f,.194f,ink,steel,19,-1,true);
                    if(j==1){
                        V outlet=a+Z*.315f-Y*.294f;
                        for(int k=0;k<4;k++){
                            int start=pts.Count;
                            float radius=k==0?.006f:k==1?.012f:.009f;
                            V dropTop=outlet+Y*radius*1.997f;
                            Tube(outlet-Y*radius*1.269f,outlet-Y*radius*.677f,radius*.077f,0xaeecf2,974,8,radius*.873f);
                            Tube(outlet-Y*radius*.677f,outlet+Y*radius*.102f,radius*.873f,0xaeecf2,974,8,radius);
                            Tube(outlet+Y*radius*.102f,dropTop,radius,0xaeecf2,974,8,radius*.019f);
                            for(int i=start;i<pts.Count;i++)ids[i]=new Vector2(974,k*.251f+.064f*Sin(14*k));
                        }
                        Tube(bucket+Y*.331f,bucket+Y*.337f,.187f,0x34545d,window,21,-1,true);
                        Ring(bucket+Y*.339f,X*.086f,Z*.086f,.003f,0x92a6a4,975,21);
                    }
                    Bend(bucket+Y*.288f,X*.205f,Y*.231f,.009f,iron);
                    Bend(bucket+Y*.288f,-X*.205f,Y*.231f,.009f,iron);
                }
                Tower(new V(3.234f,5.84f,-3.621f),4.674f,2.021f,yolk);
                Finish();
            }
        }
    }
}
