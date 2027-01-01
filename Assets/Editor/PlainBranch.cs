using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        static void BankInterior(){
            const int red=0x98242c,border=0x6d7173,light=0xdfdfd7,stone=0xadaaa0;
            foreach(int s in new[]{-1,1}){
                bool atm=s<0;
                float x=5.04f*s,f=atm?.159f:.824f,top=atm?2.641f:3.012f;
                float doorTop=f+2.115f;
                float cy=(top+f)*.5f;
                B(x,f-.57f,-2.273f,4.655f,1.11f,4.98f,stone,Mason);
                B(x,3.129f,-2.215f,4.66f,.18f,4.834f,0xc5c5c2,Mason);
                for(int j=-3;j<=3;j++)for(int k=0;k<7;k++){
                    B(x+j*.649f,f-.011f,-.116f-k*.657f,.645f,.022f,.654f,(k+j)%3==0?0x9c9c96:0xb4b5ac,satin);
                }
                B(x,f+.005f,-.352f,2.16f,.012f,.92f,0x4f3835,Wood);
                B(x,f+.009f,.161f,2.26f,.026f,.157f,border,satin);
                for(int t=-1;t<=1;t+=2){
                    B(x+t*2.264f,1.66f,-2.227f,.105f,3.08f,4.97f,0xabab9e,Mason);
                    B(x+t*2.192f,f+.081f,-2.225f,.052f,.162f,4.79f,border,Steel);
                    B(x+t*2.195f,2.958f,-2.226f,.054f,.158f,4.83f,0xd1cebf,Mason);
                    float r=x+t*2.17f;
                    B(r,f+1.364f,-1.319f,.054f,.923f,.657f,light,satin);
                    B(r-t*.029f,f+1.364f,-1.319f,.016f,.854f,.588f,red,Steel);
                    for(int i=0;i<7;i++)B(r-t*.043f,f+1.52f-.057f*i,-1.32f,.014f,.021f,.381f,light,Ink);
                    B(x+t*.547f,f+.933f,.244f,1.062f,.101f,.015f,red,Steel);
                    Letter("时代银行",new V(x+t*.59f,f+.935f,.255f),Z,.36f,.082f,0xede0bb);
                    B(x+t*1.654f,f+.933f,.244f,1.041f,.104f,.015f,red,Steel);
                    Letter("时代银行",new V(x+t*1.65f,f+.935f,.255f),Z,.36f,.082f,0xede0bb);
                    float handle=x+t*.135f;
                    for(int d=-1;d<=1;d+=2){
                        V a=new V(handle,f+.644f,.219f+d*.119f);
                        Tube(a,a+Y*.846f,.029f,0xc7c4b8,satin,12,-1,true);
                        for(int j=0;j<2;j++)B(handle,f+.722f+.685f*j,.219f+d*.059f,.031f,.029f,.118f,pnChrome,satin);
                    }
                    for(int i=0;i<2;i++){
                        B(x+t*.986f,f+.092f+i*1.944f,.228f,.23f,.109f,.099f,border,satin);
                        B(x+t*.073f,f+.095f+i*1.939f,.228f,.147f,.095f,.084f,border,satin);
                    }
                    B(x+t*1.103f,cy,.214f,.056f,top-f,.138f,0xb0b7b7,satin);
                    B(x+t*2.187f,cy,.216f,.074f,top-f,.136f,0xafb4b5,satin);
                    B(x+t*.012f,f+1.056f,.223f,.012f,2.1f,.031f,0x465557,Steel);
                    B(x+t*.237f,f+1.36f,.235f,.103f,.117f,.016f,red,Steel);
                    Letter("拉",new V(x+t*.237f,f+1.36f,.25f),Z,.076f,.08f,0xf7e8cb);
                }
                foreach(float y in new[]{f+.029f,doorTop,top})B(x,y,.227f,4.432f,.063f,.135f,0xbbc2c2,satin);
                B(x,doorTop-.082f,.139f,2.116f,.087f,.133f,border,satin);
                if(!atm)continue;
                B(x,2.838f,.202f,4.425f,.376f,.321f,0x751925,Steel);
                Letter("24小时自助银行",new V(x,2.839f,.37f),Z,2.323f,.223f,light,WhiteLight);
                B(x,2.63f,.181f,4.48f,.056f,.405f,border,satin);
                B(x,3.018f,-1.427f,2.14f,.053f,.267f,border,satin);
                B(x,2.982f,-1.427f,1.981f,.025f,.19f,light,WhiteLight);
            }
            // Unlit banking hall with two counters, service numbers and an empty queue.
            B(5.04f,1.94f,-4.489f,4.49f,2.39f,.281f,0x949689,Mason);
            B(5.04f,2.68f,-4.293f,4.48f,.402f,.117f,red,Steel);
            for(int j=0;j<2;j++){
                float x=4.057f+1.971f*j;
                B(x,2.174f,-4.276f,1.786f,.625f,.148f,0x253236,Glass);
                B(x,1.282f,-4.067f,1.957f,.916f,.568f,0x7d7770,Mason);
                B(x,1.764f,-4.009f,1.971f,.082f,.814f,0xe1d4bc,satin);
                Letter(j==0?"02":"01",new V(x,2.68f,-4.206f),Z,.42f,.211f,light);
                for(int i=0;i<2;i++){
                    V a=new V(x,.824f,-1.64f-i*1.32f);
                    Tube(a,a+Y*.92f,.027f,pnChrome,satin,12);
                    Tube(a,a+Y*.069f,.161f,border,satin,12,.087f,true);
                    Tube(a+Y*.83f,a+Y*.935f,.058f,pnIron,Steel,12,-1,true);
                }
                B(x,1.71f,-2.301f,.027f,.064f,1.32f,red,Steel);
            }
            // Back wall and privacy partition behind two through-wall machines.
            B(-5.04f,1.58f,-3.485f,4.49f,3.056f,1.88f,0x999d99,Mason);
            B(-5.04f,2.73f,-2.442f,4.46f,.242f,.257f,0x77292e,Steel);
            B(-5.04f,1.21f,-2.12f,.082f,2.12f,.871f,0x859296,satin);
            B(-5.04f,1.236f,-1.671f,.088f,2.167f,.072f,pnChrome,satin);
            for(int j=0;j<2;j++){
                float x=-5.995f+j*1.91f;
                B(x,1.371f,-2.351f,1.362f,2.405f,.413f,0xbac0ba,satin);
                B(x,1.359f,-2.656f+.522f,.923f,2.213f,.165f,0x95a1a6,satin);
                B(x,1.464f,-2.656f+.604f,.718f,.928f,.103f,pnIron,Steel);
                B(x,1.603f,-2.656f+.668f,.439f,.323f,.026f,j==0?0x728e96:0x263844,Glass);
                for(int s=-1;s<=1;s+=2)for(int i=0;i<4;i++)
                    B(x+s*.264f,1.475f+.081f*i,-2.656f+.673f,.043f,.027f,.039f,pnChrome,satin);
                B(x,1.214f,-2.656f+.677f,.384f,.086f,.051f,pnJoint,Steel);
                B(x,.985f,-2.656f+.709f,.813f,.089f,.463f,pnShale,satin);
                for(int i=0;i<3;i++)for(int q=0;q<4;q++)
                    B(x-.1f+.058f*q,1.033f,-2.656f+.774f+.053f*i,.048f,.016f,.044f,q<3?pnJoint:red,Steel);
                B(x,.616f,-2.656f+.623f,.694f,.416f,.029f,0x737980,satin);
                Letter("自助存取款",new V(x,2.171f,-2.656f+.615f),Z,.702f,.133f,pnJoint);
            }

        }
    }
}