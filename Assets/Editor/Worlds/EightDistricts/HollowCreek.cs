using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Creek(){
            // A narrower shaded brook. All bank plants are rooted on the same
            // continuous surface; the channel stays open underneath the bridge.
            B(0,.191f,75,22,.131f,34.4f,0x39706d,180);
            float Flow(float z)=>1.155f*Sin((z-69)*.236f);
            float EdgeX(float z,int side)=>Flow(z)+side*(2.39f+.327f*Sin(z*.717f+side));
            V Ground(int s,float z,float d){
                float rise=(1-Exp(-d*.93f))*Exp(-Max(d-6,0)*.136f);
                float y=.253f+rise*(.753f+.327f*Sin(.471f*z+d)+.641f*PerlinNoise(z,d*.571f))-.48f*Max(0,d-9.51f);
                return At(EdgeX(z,s)+s*d,y,z);
            }
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<69;i++){
                    float z=57.67f+.5f*i;
                    for(int a=0;a<23;a++){
                        float d=a*.5f;
                        V u=Ground(s,z,d),v=Ground(s,z+.5f,d),w=Ground(s,z+.5f,d+.5f),q=Ground(s,z,d+.5f);
                        int c=Tone(0x506425,.878f+.224f*Sin(d*1.84f+z*.42f));
                        Quad(u,v,w,q,c,lawn,s*V.Cross(v-u,q-u).normalized);
                    }
                    if(i%3!=0)continue;
                    V p=Ground(s,z,R(.23f,1.367f));
                    Pod(p,R(.37f,.73f),R(.25f,.624f),.716f,Pick(0x948162,0x62664a,0x6f7547),stone,9);
                    for(int j=0;j<4;j++){
                        V green=Ground(s,z+R(-.47f,.47f),R(1.836f,6.554f));
                        if(Abs(green.z-69)<1.551f||green.z>89)continue;
                        Bush(green,At(.928f,.487f,.81f),Pick(0x71842f,0x536c34,0x547c32),74,2.31f);
                    }
                    if(i%12==3&&Abs(z-69)>2.72f&&z<88){
                        // Offset the largest caps towards the outside of the bend.
                        float span=R(2.64f,4.1f);
                        Fungus(Ground(s,z,span)-V.up*.11f,R(1.71f,2.54f),s==1?0xbd522c:0xa8481f);
                        Fungus(Ground(s,z+.87f,span+1.681f)-V.up*.063f,R(.844f,1.37f),0xd58930);
                        Fungus(Ground(s,z-1.37f,span-1.041f)-V.up*.092f,R(.71f,.949f),0xb95b22);
                    }
                    if(i%15==6&&z<87)LowerTree(Ground(s,z,7.954f)-V.up*.386f,R(5.36f,7.71f),0x426336);
                }
                for(int i=0;i<12;i++){
                    float z=58.9f+2.436f*i+R(-.511f,.501f);
                    V p=At(Flow(z)+s*R(1.27f,1.898f),.278f,z);
                    Disc(p,R(.158f,.398f),.028f,0x739143,lawn,10);
                    if(i%3==0)Pod(p+V.up*.124f,.132f,.126f,.129f,0xffdba4,wall,9);
                }
            }
            for(int k=0;k<27;k++){
                float z=58.52f+1.193f*k;
                if(Abs(z-69)<1.58f)continue;
                Disc(At(Flow(z)+.456f*Sin(k*.846f),.316f,z),R(.462f,.584f),.29f,0x807653,stone,9);
            }
            V Arch(float t,float v)=>At((t-.5f)*11.7f,1.397f+.612f*Sin(t*PI),69+v);
            for(int i=0;i<24;i++){
                V a=Arch(i/24f,0),b=Arch((i+1)/24f,0);
                Box((a+b)*.5f,(b-a)*.487f,V.up*.096f,V.forward*1.088f,Pick(0x724522,0x7b542e,0x815632),oak);
                for(int s=-1;s<=1;s+=2)Edge(a+At(0,-.181f,.876f*s),b+At(0,-.181f,.876f*s),.187f,0x56341d,oak);
            }
            for(int s=-1;s<=1;s+=2)for(int k=0;k<=6;k++){
                V p=Arch(k/6f,.99f*s);
                Tube(p-V.up*(k%2==1?1.976f:.247f),p+V.up*1.081f,.081f,0x552a19,oak,8,-1,true);
                if(k%2==1){
                    Disc(p+V.up*1.214f,.165f,.363f,0xffbc4e,glow,8);
                    Tube(p+V.up*1.373f,p+V.up*1.554f,.238f,0x512f1b,oak,7,.058f,true);
                }
                if(k==6)continue;
                V a=p+V.up*.921f,b=Arch((k+1)/6f,s*.99f)+V.up*.921f;
                Wire(a,b,.217f,.038f,0x936532,9);
            }
        }
    }
}
