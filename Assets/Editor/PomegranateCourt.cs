using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Nar {
            static void Thresholds(){
                // The uphill gate is fully recessed. No second wall shares a door plane.
                Begin("Nar - high gate",0,G(-15.91f),-15.91f);
                Stone(new V(0,4.46f,-2.73f),32,10.13f,5.45f,0xb8987e);
                Door(V.zero,1.443f,2.43f,0);
                foreach(int s in new[]{-1,1}){
                    CrossStone(new V(s*2.783f,.013f,.316f),1.21f);
                    Column(new V(1.908f*s,0,.421f),4.62f,.183f,ash);
                    Window(s*4.44f,5.2f,1.13f,1.74f,1);
                    if(s==-1)Hanging(new V(s*2.8f,8.1f,.549f),X,1.33f,3.83f,3);
                }
                Stone(new V(0,4.72f,.132f),9.16f,.23f,1.38f,ivory);
                Rosette(new V(0,6.28f,.051f),.947f,carved,ivory,22);
                Finish();
                foreach(float z in new[]{14.33f,33.82f}){
                    Begin("Nar - passage "+(int)z,0,G(z),z,180);
                    float r=z<20?3.27f:3.59f,h=z<20?2.88f:3.18f;
                    int col=z<20?0xd0ae8d:0x9e715c;
                    Arch(new V(0,h,.869f),r,2.16f,.541f,1.686f,col,true);
                    for(int s=-1;s<=1;s+=2){
                        Stone(new V((r+1.45f)*s,2.98f,0),2.89f,6.548f,1.542f,col,tuff);
                        Column(new V(s*(r+.178f),0,.791f),h,.205f,ivory);
                        Column(new V(s*(r+.178f),0,-.806f),h,.205f,ivory);
                        Stone(new V((r+1.495f)*s,h+.902f,.831f),2.05f,1.835f,.138f,col);
                    }
                    float y=h+3.031f;
                    Stone(new V(0,y+.32f,0),11.036f,.845f,1.678f,col);
                    Stone(new V(0,y+.795f,0),11.54f,.188f,2.024f,iron,slate);
                    for(int i=-3;i<=3;i++)Stone(new V(i*1.589f,y+.964f,.089f),1.564f,.246f,1.55f,ash);
                    if(z<20){
                        Hanging(new V(-1.794f,y+.721f,1.13f),X,1.468f,2.965f,2);
                    }else Rosette(new V(0,5.96f,.936f),.313f,carved,ivory,24);
                    Finish();
                }
                Begin("Nar - shaded alleys");
                for(int s=-1;s<=1;s+=2)for(int i=0;i<15;i++){
                    float z=-14.3f+i*4.55f;
                    Stone(P(s*10.6f,z,1.75f),4.65f,R(6,10),4.86f,Tone(ash,R(.8f,1.36f)),tuff,0);
                }
                Finish();
            }
            static void Lamp(V p,float h){
                Tube(p,p+Y*h,.032f,cream,clay,9,-1,true);
                Tube(p+Y*h,p+Y*(h+.077f),.021f,cream,wick,8,.002f);
            }
            static void Scriptorium(){
                Lot("Nar - chapel of the book",1,23,5.605f);
                // Open nave and a dark semicircular recess behind the folio.
                Stone(new V(0,-.079f,-1.032f),10.68f,.663f,5.31f,ash,rock);
                Stone(new V(0,3.32f,-3.44f),11.1f,7.9f,.741f,0x45302b,apse);
                Stone(new V(0,5.974f,-1.43f),10.64f,1.39f,3.81f,0x725141);
                Arch(new V(0,2.956f,.413f),2.193f,2.004f,.512f,1.481f,ivory,true);
                foreach(int s in new[]{-1,1}){
                    Stone(new V(s*3.81f,3.018f,-1.29f),3.242f,7.166f,3.064f,0xa5755d);
                    Column(new V(s*2.46f,.164f,.321f),2.803f,.21f,ivory);
                    CrossStone(new V(s*3.49f,.169f,.644f),1.172f);
                    Window(3.935f*s,4.706f,1.12f,1.416f,1);
                    Hanging(new V(1.572f*s,4.246f,-1.45f),X,1.237f,3.367f,3);
                    Vessel(new V(2.02f*s,.28f,.367f),1.313f,s==1?1:0);
                }
                Gable(new V(0,6.542f,-1.346f),Z*2.478f,X*5.724f,2.415f,0x3c2b2a);
                Drum(new V(0,7.47f,-2.78f),2.373f,0xc4997c,true);
                Stone(new V(0,.157f,1.765f),7.3f,.23f,.628f,0xad8c74);
                Stone(new V(0,.038f,2.151f),7.85f,.183f,.48f,ash);
                CrossStone(new V(0,.247f,-2.66f),1.534f);
                Stone(new V(0,.687f,-.333f),2.949f,.861f,.791f,iron,wood);
                Stone(new V(0,1.156f,-.333f),3.172f,.123f,.938f,0x9a251e,rock);
                Hanging(new V(0,1.204f,.161f),X,3.058f,.813f,7,false);
                for(int s=-1;s<=1;s+=2){
                    V a=new V(0,1.264f,.03f);
                    V u=X*.364f+Y*.066f*s,v=Y*.421f-Z*.238f;
                    V m=a+u*s+v;
                    Card(m-Z*.058f,u*1.112f,v*1.09f,0x52171a,wood);
                    Card(m-Z*.026f,u*1.049f,v*1.045f,ivory,rock);
                    Card(m,u,v,0xffffff,926);
                    for(int i=0;i<16;i++)Lamp(new V(R(.865f,1.47f)*s,1.224f,R(-.566f,.06f)),R(.16f,.731f));
                    for(int i=0;i<8;i++)Lamp(new V(R(1.22f,1.69f)*s,.264f,R(.584f,1.281f)),R(.114f,.43f));
                    Fruit(a+X*1.08f*s+Y*.089f,.11f);
                }
                Finish();
            }
            static void Overlook(){
                Begin("Nar - long parapet");
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<11;j++){
                        V p=P(3.39f*s,39.212f+j*1.19f,.28f);
                        Stone(p,.492f,.799f,1.171f,Tone(0xbb937b,R(.74f,1.12f)));
                        Stone(p+Y*.426f,.577f,.117f,1.192f,ivory,slate);
                    }
                }
                for(int j=-9;j<=9;j++){
                    V p=P(j*.906f,52.54f,.216f);
                    Stone(p,.888f,.882f,.667f,Tone(ash,R(.8f,1.16f)),rock);
                    Stone(p+Y*.491f,.9f,.117f,.771f,0xc59b7b);
                }
                Fruit(P(-1.78f,52.343f,.85f),.097f);
                Finish();
                Lot("Nar - carver",1,41,3.864f);
                CrossStone(V.zero,1.068f);
                CrossStone(new V(2.34f,-.139f,-.721f),.82f);
                CrossStone(new V(4.177f,-.24f,-.551f),1.33f);
                Finish();
                Begin("Nar - lower court");
                Stone(new V(0,-9.34f,68),43,1.98f,33,0xa28167,rock,0);
                Stone(new V(0,-8.29f,51.55f),29,8.83f,1.59f,0x674838);
                for(int i=0;i<17;i++){
                    V q=new V(-.83f,-8.32f+i*.183f,75.37f+i*.416f);
                    Stone(q,5.65f,.287f,.448f,ivory,rock);
                }
                Well();
                for(int s=-1;s<=1;s+=2){
                    V a=new V(s*13.55f,-8.35f,70.167f);
                    Stone(a+Y*2.83f+X*s*3.54f,5.92f,6.54f,28,ash,tuff,0);
                    for(int j=-3;j<=3;j++){
                        float z=a.z+j*3.291f;
                        Column(new V(a.x,-8.42f,z),3.813f,.267f,ivory);
                        if(j<3)Tube(new V(a.x,-4.62f,z),new V(a.x,-4.62f,z+3.291f),.237f,oak,wood,7);
                        if(j==1&&s==1)Hanging(new V(a.x,-4.64f,z+1.39f),Z,2.308f,R(2.24f,3.36f),Abs(j)%3);
                    }
                    Gable(a+Y*4.127f+X*s*1.497f,Z*12.61f,X*2.537f,1.3f,tile);
                }
                Finish();
            }
        }
    }
}
