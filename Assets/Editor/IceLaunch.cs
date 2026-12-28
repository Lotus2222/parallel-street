using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    // Small refrigerated launch under the market. The mooring lines terminate at
    // existing quay fittings. Like the quay itself it is visible in the canal reflection.
    static void IceLaunch(){
        Begin("Night delivery",-9,-12.23f,85.69f);
        const int navy=0x2b4449, rubber=0x1c252a, hull=0xba5737;
        float[] reach={-5.95f,-5.43f,-4.33f,.47f,3.29f,4.97f,6.38f};
        float[] beam={1.04f,1.64f,1.818f,1.82f,1.699f,1.10f,.048f};
        V Side(int j,int s,float y){
            float u=Mathf.InverseLerp(-.49f,1.21f,y);
            float lift=Mathf.Max(0,reach[j]-3.29f);
            return new V(reach[j]*(.92f+.08f*u),y+lift*.118f*u,beam[j]*(.83f+.17f*u)*s);
        }
        float[] levels={-.49f,.21f,.999f,1.118f,1.237f};
        int[] coat={hull,navy,0xdbb78b,oil};
        for(int j=0;j<reach.Length-1;j++){
            Quad(Side(j,-1,1.237f),Side(j,1,1.237f),Side(j+1,1,1.237f),Side(j+1,-1,1.237f),0x81785f,alloy);
            for(int s=-1;s<=1;s+=2){
                for(int t=0;t<4;t++){
                    V a=Side(j,s,levels[t]),b=Side(j,s,levels[t+1]);
                    V c=Side(j+1,s,levels[t+1]),d=Side(j+1,s,levels[t]);
                    if(s<0)Quad(a,b,c,d,coat[t],alloy);else Quad(d,c,b,a,coat[t],alloy);
                    if(j==0&&s<0)Quad(Side(0,-1,levels[t]),Side(0,1,levels[t]),Side(0,1,levels[t+1]),Side(0,-1,levels[t+1]),coat[t],alloy);
                    if(j==5&&s>0)Quad(Side(6,1,levels[t]),Side(6,-1,levels[t]),Side(6,-1,levels[t+1]),Side(6,1,levels[t+1]),coat[t],alloy);
                }
                V v=Side(j,s,1.218f),w=Side(j+1,s,1.218f);
                Edge(v,w,.142f,rubber,alloy);
                Tube(v,v+V.up*.69f,.039f,alloyGray,alloy);
                Tube(v+V.up*.675f,w+V.up*.675f,.037f,alloyGray,alloy);
            }
        }
        for(int j=0;j<6;j++){
            V p=new V(-4.776f+j*1.629f,.693f,j==5?-1.792f:-1.87f);
            Loop(p,V.right*.287f,V.up*.287f,.109f,rubber,16);
            Tube(p+V.up*.255f,p+new V(0,.584f,.1f),.033f,0xb58a53,alloy);
        }
        Tube(Side(6,1,1.198f),Side(6,1,1.928f),.077f,alloyGray,alloy);
        B(.61f,1.746f,0,3.882f,1.031f,2.764f,0xe4c799,alloy);
        B(.44f,2.767f,0,3.319f,1.073f,2.488f,navy,alloy);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<4;j++){
                float x=-.789f+j*.787f;
                B(x,2.804f,s*1.247f,.688f,.782f,.046f,j==0?0x416264:0xe89e52,j==0?smoked:portLight);
            }
            Tube(new V(1.74f,3.476f,s*1.32f),new V(1.74f,3.669f,s*1.32f),.102f,s<0?0x8fdacb:0xd5624a,tubeLight,9,-1,true);
        }
        for(int j=-1;j<=1;j++){
            B(2.105f,2.79f,j*.767f,.051f,.758f,.677f,0xeeaf6b,portLight);
            B(2.157f,2.79f,j*.767f,.06f,.82f,.048f,oil,alloy);
        }
        B(.439f,3.328f,0,4.071f,.214f,2.991f,0xe1d9b6,alloy);
        B(.439f,3.433f,0,4.19f,.077f,3.054f,navy,alloy);
        Tube(new V(.25f,3.45f,0),new V(.25f,6.02f,0),.084f,0xc0be9e,alloy,8,.038f,true);
        B(.25f,4.91f,0,1.71f,.085f,.099f,alloyGray,alloy);
        B(.25f,5.98f,0,.136f,.171f,.131f,0xff9151,tubeLight);
        Wire(new V(-1.347f,3.477f,0),new V(.25f,5.548f,0),.109f,.019f);
        for(int i=0;i<3;i++){
            B(-4.651f+i*1.077f,1.557f,0,1.044f,.631f,2.38f,i==1?0x537c7d:0x846847,alloy);
            B(-4.651f+i*1.077f,1.89f,0,1.062f,.101f,2.407f,0x778980,alloy);
        }
        for(int s=-1;s<=1;s+=2){
            V moor=Side(s==1?5:1,1,1.23f);
            Tube(moor,moor+V.up*.306f,.092f,oil,alloy,8,-1,true);
            Wire(moor+V.up*.199f,new V(s<0?-7:5,2.13f,2.67f),.237f,.044f,0xa17e52,12);
        }
        Finish(false);
    }
}
