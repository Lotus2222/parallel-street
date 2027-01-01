using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Haifeng {
            static void DistrictHF(){
                int n=0;
                void StreetHouse(float x,float z,float a,float w,int floors,int placard,bool detail){
                    int i=n++;
                    Begin("HF   Far block "+i,x,grade+.078f,z,a);
                    int bg=Pick(0xd8caaa,0xe4d9be,0xbdc7b9,0xcca582,0xd3c7aa,0xd7d3c4);
                    if(detail)Block(w,floors,bg,i+37,i%3!=0);
                    else{
                        B(0,1.747f+floors*1.48f,-4.3f,w,4.079f+floors*2.96f,8.6f,bg,i%2==0?plasterOld:mosaic);
                        B(0,3.8f+floors*2.96f,-4.3f,w+.31f,.187f,9.35f,ash,stone);
                        for(int u=0;u<floors;u++)for(int k=-1;k<=1;k++){
                            B(w*.3f*k,5.29f+u*2.96f,.014f,w*.192f,1.571f,.103f,0x263f42,pane);
                            B(w*.3f*k,4.5f+u*2.96f,.072f,w*.233f,.097f,.494f,ash,stone);
                            B(w*.3f*k,5.29f+u*2.96f,.092f,.073f,1.634f,.107f,0x786e5d,rail);
                            B(w*.3f*k,5.701f+u*2.96f,.093f,w*.19f,.058f,.112f,0x786e5d,rail);
                            if(u%2==0&&k==0)B(0,4.27f+u*2.96f,.191f,.86f,.465f,.381f,0xccc3ad,rail);
                        }
                    }
                    if(placard>=0){
                        Board(placard,0,3.172f,.389f,w-.366f,.928f,ox,.231f);
                        for(int j=-1;j<=1;j++){
                            float x0=j*w*.305f;
                            Shutter(x0,1.487f,.028f,w*.285f,2.421f,j==0?0x424843:0x29383a);
                            B(x0-w*.149f,1.465f,.239f,.15f,2.976f,.371f,bg,mosaic);
                        }
                        if(i%2==1)Awning(0,2.842f,.498f,w-.143f,1.425f,i%3==2?jade:vermilion,milk);
                        if(i%3==0)Flag(i%2==1?29:30,w*.396f,3.669f,1.174f,.728f,2.639f);
                    }
                    Finish();
                }
                int[] shop={45,5,9,43,62,15,10,13,7,8,11,12,14,45,6,9,10};
                for(int j=0;j<8;j++){
                    StreetHouse(12.294f+j*8.02f,65.123f,180,8.023f,j==0?3:(j*7)%4+1,shop[j],j<3);
                    StreetHouse(-25.206f-j*8.02f,64.701f,180,8.024f,(j*5)%4+1,shop[j+5],j<2);
                }
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<5;j++){
                        StreetHouse(s*(10.912f+j*9.05f),49.978f,0,9.084f,(j+2)%4+1,shop[j+9],j<2);
                        StreetHouse(-8.178f+s*2.95f,76.118f+j*7.52f,-s*90,7.533f,(j*3)%3+2,shop[j+1],false);
                    }
                    StreetHouse(s*53.62f,57.144f,-s*90,13.86f,4,45,false);
                }
                for(int j=0;j<13;j++)StreetHouse(j*9.631f-56.48f,117.728f,180,9.651f,Random.Range(2,7),-1,false);
                Begin("HF   Roofscape",0,grade,0);
                for(int i=0;i<127;i++){
                    float x=R(-96,96),h=R(10,26),z=R(80,154);
                    if(Abs(x+8)<11)continue;
                    B(x,h*.5f,z,7.7f,h,9.41f,Pick(0xa3a497,0xcbc4ac,0xd7ccbc),plasterOld);
                    B(x,h+.456f,z,3.1f,1.9f,3.6f,ash,stone);
                    for(int k=0;k<4;k++)B(x,h-1.72f-2.86f*k,z-4.77f,5.455f,1.45f,.101f,0x455350,pane);
                }
                for(int k=-20;k<=20;k++)Pod(At(k*11,4,167+R(-20,12)),R(26,44),R(15,38),R(17,22),0x56736a,hedge,16);
                Finish();
            }
        }
    }
}
