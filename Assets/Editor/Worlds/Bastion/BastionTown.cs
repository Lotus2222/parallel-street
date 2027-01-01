using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            static void Tenements(){
                for(int s=-1;s<=1;s+=2)for(int i=-1;i<=4;i++){
                    if(i==0||i==1&&s==1||i==2&&s==-1)continue;
                    float z=i==-1?-8.54f:i==1?15.0f:i==2?26.892f:i==3?37.92f:47.801f;
                    float w=i==-1?11.268f:i==4?8.6f:9.816f;
                    float x=i==4?7.17f:i==3?5.929f:5.318f;
                    int c=Pick(redOx,denim,china,0xaf7736,0x747359);
                    Lot("Fort - yard "+s+" "+i,s,z,x);
                    Slab(new V(0,1.393f,-2.861f),w,4.161f,5.702f,i%2==0?0xbd9674:0xd1b586,cast,.046f);
                    Deck(new V(.0f,3.432f,-.114f),w+.21f,2.739f,c);
                    int flip=(s==1?1:-1)*(i%2==0?-1:1);
                    Slab(new V(1.888f*flip,1.22f,.056f),2.198f,2.819f,.173f,coal);
                    Flute(new V(1.888f*flip,1.217f,.151f),1.914f,2.641f,c);
                    Slab(new V(1.499f*flip,1.16f,.261f),.068f,.481f,.077f,iron);
                    Glass(new V(-1.487f*flip,1.801f,.127f),2.402f,1.371f,3,iron);
                    Blind(new V(-1.488f*flip,2.768f,.191f),3.176f,1.164f,i==1?redOx:tan,i==4);
                    for(int j=-1;j<=1;j+=2){
                        V a=new V(j*w*.444f,-.357f,.699f);
                        Beam(a,a+Y*3.869f,.158f);
                        Beam(a+Y*2.696f,a+Y*3.682f-X*j*.984f,.099f);
                        Beam(a+Y*1.939f,a+Y*1.939f-Z*.75f,.103f);
                    }
                    bool hull=i==2||i==3&&s==-1;
                    if(hull)TubeHome(new V(.0f,4.993f,-.469f),i==3?7.67f:7.36f,i==3?0x809486:0xc3b492,i==3);
                    else{
                        Boxcar(new V(.457f*flip,4.912f,.215f),w*.823f,2.806f,3.41f,c);
                        Glass(new V(-.974f*flip,4.856f,.373f),2.897f,1.208f,4,iron);
                        Text79(new V(2.559f*flip,5.682f,.295f),"0"+(i+2),.399f,ivory);
                    }
                    if(i==3&&s==1||i==-1&&s==-1){
                        Steps(new V(-flip*2.355f,.043f,1.866f),flip,3.445f,4.923f);
                        Deck(new V(3.264f*flip,3.437f,1.617f),1.452f,1.385f);
                    }else{
                        Ladder(new V(3.379f,-.233f,1.523f),4.196f);
                        Barrel(new V(-3.618f,.262f*s,.68f),c);
                        Barrel(new V(-2.891f,.209f*s,.704f),ivory,.757f);
                    }
                    if(!hull)Fence(new V(-3.624f,3.537f,1.176f),new V(2.36f,3.537f,1.176f),.93f,i%2==0?silver:yolk,6);
                    if(i!=4&&i!=2){
                        if(s==1||i==1){
                            Boxcar(new V(-1.157f,7.467f,-1.291f),5.973f,2.309f,3.232f,0x736255);
                            Glass(new V(-1.173f,7.613f,-1.117f),3.502f,1.005f,5);
                            Pipe(new V(2.752f,6.21f,-1.317f),new V(2.752f,9.49f,-1.317f),.117f,rust);
                        }else Tank(new V(-.81f,6.335f,-1.683f),1.387f,2.617f,0xaeaa92);
                    }
                    Finish();
                }
            }
            static void Utility(){
                Begin("Fort - welded crossings");
                float z=20.738f;V mid=P(0,z,6.809f);
                Deck(mid,13.866f,1.87f,rust);
                for(int s=-1;s<=1;s+=2){
                    V a=P(3.522f*s,z);
                    for(int t=-1;t<=1;t+=2){
                        V b=a+Z*.834f*t;
                        Beam(b-Y*.291f,b+Y*6.824f,.222f,iron);
                        Beam(b+Y*5.404f,b+Y*6.763f-X*s*1.43f,.157f,rust);
                        Slab(b+Y*.572f,.326f,1.484f,.436f,yolk,enamel);
                    }
                    Fence(mid-X*6.537f+Z*.847f*s+Y*.127f,mid+X*6.537f+Z*.847f*s+Y*.127f,1.029f,yolk,13);
                    Pipe(mid-X*7.32f+Z*.766f*s-Y*.342f,mid+X*7.32f+Z*.766f*s-Y*.342f,.131f,s==1?denim:rust);
                    for(int j=0;j<5;j++){
                        float k=9.215f+j*9.307f; V p=P(s*(3.461f+.216f*j),k);
                        float h=5.664f+j*.19f;
                        Tube(p-Y*.261f,p+Y*h,.104f,timber,plank,9,.069f);
                        Beam(p+Y*(h-.411f)-X*.68f,p+Y*(h-.411f)+X*.68f,.094f);
                        for(int m=-1;m<=1;m++){
                            V t=p+Y*(h-.238f)+X*m*.519f;
                            Tube(t-Y*.214f,t,.069f,ivory,enamel);
                            if(j<4)Wire(t,t+X*(s*.216f)+D*9.307f+Y*.19f,R(.514f,1.498f),.012f);
                            if(m==0&&s==-1&&j%2==0)Wire(t,t+X*(6.922f+.432f*j),R(.483f,.981f),.021f);
                        }
                        if(j<4){
                            V low=p+X*.257f*s+Y*.34f;
                            V rise=low+D*9.307f+X*.216f*s;
                            if((s==1&&j==0)||(s==-1&&j==2)){
                                Pipe(low,rise,.146f,redOx);
                                WheelTap(low+Y*.204f,.165f);
                            }else{
                                V foot=low-Y*.249f,b=rise-Y*.249f;
                                Hose(foot,foot+D*3.1f-X*.651f*s,b-D*4.7f+X*.727f*s,b,.065f,soot);
                                Hose(foot-X*s*.108f,foot+D*2.87f-X*.837f*s,b-D*5.4f+X*.57f*s,b-X*.108f*s,.043f,iron);
                            }
                        }
                    }
                }
                for(int i=0;i<8;i++){
                    V a=mid-X*3.079f+X*i*.831f-Z*.967f+Y*.137f;
                    Beam(a,a+Y*.926f+X*.8f,.04f,iron);
                }
                Finish();
                Begin("Fort - salvage gate",0,G(-15.592f),-15.592f);
                Slab(new V(0,3.02f,-2.14f),19,6.827f,4.223f,0xb18e6f,cast);
                Boxcar(new V(0,2.29f,.297f),7.831f,4.736f,.541f,denim);
                for(int s=-1;s<=1;s+=2){
                    Beam(new V(0,0,.377f),new V(3.814f*s,4.536f,.377f),.168f,rust);
                    Beam(new V(3.814f*s,0,.386f),new V(0,4.531f,.386f),.165f,rust);
                    Glass(new V(s*5.992f,3.116f,.22f),2.477f,1.362f,3);
                }
                Deck(new V(0,4.947f,.727f),12.217f,1.472f);
                Fence(new V(-5.951f,5.043f,1.393f),new V(5.95f,5.043f,1.393f),.886f,tan,11);
                Sign(new V(-.237f,5.566f,1.489f),"DRY DOCK",6.477f,1.193f,redOx,ivory);
                Tower(new V(5.748f,6.251f,-1.7f),4.61f,2.186f,redOx);
                Finish();
                Begin("Fort - ridge ledge");
                for(int j=-3;j<=3;j++){
                    V p=P(j*1.644f,52.589f,.207f);
                    Slab(p,1.617f,.591f,.557f,j%3==0?0x977c58:tan,cast,.058f);
                    Slab(p+Y*.307f,1.564f,.049f,.562f,rust);
                }
                Fence(P(-5.651f,52.423f,.507f),P(5.651f,52.423f,.507f),.467f,iron,9);
                Finish();
            }
        }
    }
}
