using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    const int turf=26, flagstone=27, laneSurface=28, retainingStone=29;
    const float bankEnd=68, courtLevel=-15.66f;

    // The verge, the roots and the top of the abutment sample the same grade.
    static float BankHeight(float x,float z){
        float t=Mathf.Clamp01((z-52)/16);
        float swell=.63f*Mathf.Sin(.36f*x+.24f*z)+.35f*Mathf.Cos(.71f*x-.36f*z)+
            .25f*(Mathf.PerlinNoise(60+x*.4f,z*.39f)-.5f);
        return G(52)-9.69f*t-1.13f*t*(1-t)+swell*(4*t*(1-t));
    }
    static V BankPoint(float x,float z)=>new V(x,BankHeight(x,z),z);
    static void HillsidePlanting(){
        Random.InitState(951237);
        // Leave sight lines through the two groups from the rail. Heights
        // are from the soil at each tree, including on the cross-slope.
        V[] stems={
            new V(-31,6,62),new V(-23,5.4f,58),new V(-18,5.5f,65),
            new V(-14,4.3f,59.5f),new V(-10.6f,4.58f,64.3f),
            new V(-8.67f,4.71f,61.67f),new V(-5.86f,2.56f,62.73f),
            new V(-11.74f,3.88f,59.33f),new V(6.42f,4.02f,63.59f),
            new V(7.28f,3.04f,60.2f),new V(9.85f,3.96f,62.59f),
            new V(12.7f,5,65),new V(15.46f,4.54f,59.6f),new V(19.8f,5.63f,64.79f),
            new V(25.7f,5.3f,61.68f),new V(32,6.01f,66)
        };
        Begin("Wild bank");
        // Smoothed normals and soft contact under the trees are shared at
        // grid vertices. No disconnected shelf below the hedge.
        int start=pts.Count;
        const int across=288, rows=40;
        for(int j=0;j<=rows;j++)for(int i=0;i<=across;i++){
            float x=.5f*(i-across/2), z=52+j*.4f;
            V p=BankPoint(x,z);
            var dx=BankPoint(x+.16f,z)-BankPoint(x-.16f,z);
            var dz=BankPoint(x,z+.16f)-BankPoint(x,z-.16f);
            float shade=1;
            foreach(var s in stems){
                float rr=(s.x-x)*(s.x-x)+(s.z-z)*(s.z-z);
                shade=Mathf.Min(shade,1-.28f*Mathf.Exp(-.45f*rr)-.46f*Mathf.Exp(-4*rr));
            }
            Pt(p,V.Cross(dz,dx).normalized,Tone(0x677b47,shade),turf);
            if(i==0||j==0)continue;
            int c=start+j*(across+1)+i, a=c-across-2;
            Tri(a,c-1,c); Tri(a,c,a+1);
        }
        Finish();
        Begin("Spill over the wall");
        for(int j=0;j<134;j++){
            float x=R(-15,15),z=R(53.92f,57.4f);
            float h=.65f+.19f*Mathf.Sin(x*1.82f+z*.51f);
            Bush(BankPoint(x,z)+V.up*.18f,new V(1.08f,h,.89f),
                 Pick(0x557438,0x708641,0x557c41,0x446044),118,.79f);
        }
        for(int i=0;i<117;i++){
            float x=R(-24,24),z=R(57.5f,67.3f), r=R(.35f,1.18f);
            Bush(BankPoint(x,z)+V.up*.25f,new V(1.24f,.69f,.81f)*r,
                Pick(0x667636,0x767b3b,0x425e37,0x475f44),46,1.46f);
        }
        for(int j=0;j<990;j++){
            V p=BankPoint(R(-18,18),R(55.7f,67.99f))-V.up*.044f;
            int c=Pick(0x87984f,0x8a8837,0x5d7345,0x4e6c48,0x937f47);
            for(int i=0;i<7;i++){
                V b=p+new V(R(-.19f,.19f),0,.04f);
                V top=b+new V(R(-.17f,.17f),R(.15f,.36f),R(-.04f,.25f));
                Face(b-V.right*.036f,b+V.right*.036f,top,Tone(c,R(.81f,1.1f)),leaf);
            }
        }
        Finish();
        for(int i=0;i<stems.Length;i++){
            var s=stems[i];
            Tree(101+i,s.x,s.z,s.y,R(-.65f,.72f),Pick(0x708749,0x526841,0x638047,0x496e55),false);
        }
    }

    // On the daytime slopes a service walk follows the contour above the
    // lower roofs. The second world retains the path on a concrete deck.
    static void DayBank(Transform root,bool concrete){
        Folder("Valley walk",root);
        Random.InitState(concrete?4907:7861);
        Begin(concrete?"Terrace walk":"Orchard walk");
        int edge=concrete?0xb6b1a2:0x8d867a;
        float level=BankHeight(0,bankEnd);
        B(0,level-.28f,69.38f,144,.553f,2.79f,concrete?0xb7b09f:0x948776,flagstone);
        B(0,level-5.77f,70.92f,144,12.32f,.391f,edge,retainingStone);
        B(0,level+.391f,70.92f,144,.097f,.477f,concrete?0xe3d8c5:0xb6a593,flagstone);
        for(int i=-9;i<=9;i++){
            float x=i*3.39f;
            B(x,level+.67f,70.93f,.078f,.74f,.078f,0x464c51,metal);
            if(concrete&&i%3==1)B(x,level-.23f,70.53f,2.3f,1.59f,.79f,edge,retainingStone);
        }
        B(0,level+.99f,70.93f,73,.064f,.065f,concrete?0xa24730:0x44494a,metal);
        for(int j=0;j<2;j++){
            float z=concrete?76+j*6:74+j*3.5f;
            B(0,level-.63f-j*1.86f,z,141,.53f,concrete?6:4,0x5c7942,turf);
            for(int i=-16;i<=16;i++){
                float x=i*2.49f+R(-.92f,.92f),h=R(1.19f,3.27f);
                if(concrete){x=i*3.81f;h*=.74f;}
                V p=new V(x,level-.63f-j*1.86f,z+R(-1,1));
                Tube(p,p+V.up*h,.119f,0x4d473a,metal,6,.049f);
                Bush(p+V.up*h,new V(1.38f,1.33f,1.44f),Pick(0x58743c,0x6d8b41,0x456045),145,2.36f);
            }
        }
        Finish();
    }
}
