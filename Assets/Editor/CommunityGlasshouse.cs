using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        // One family of bent timbers, leaning towards the orchard. Each bay is
        // higher and reaches further forward over the canal as it opens out.
        static V Vault(float a,float t){
            float h=Sin(a);
            float peak=13.8f+3.834f*Sin(.39f+2.78f*t);
            return At(-10.48f*Cos(a)+2.71f*h*h,3.66f+h*peak,
                98.7f+18.4f*t-4.82f*h*h*(1-t));
        }
        static void Commons(){
            const int ribs=7, spans=26;
            for(int i=0;i<=ribs;i++){
                float t=(float)i/ribs;
                for(int j=0;j<spans;j++){
                    float a=j*PI/spans,b=(j+1)*PI/spans;
                    V u=Vault(a,t),v=Vault(b,t);
                    bool lip=i==0||i==ribs;
                    Edge(u,v,lip?.434f:.242f,lip?0xf0d598:0xb77b42,oak);
                    if(i==0)Edge(u+V.back*.239f,v+V.back*.239f,.113f,bottle,rail);
                    if(i==ribs)continue;
                    V w=Vault(b,(i+1f)/ribs),q=Vault(a,(i+1f)/ribs);
                    Edge(u,q,.088f,porcelain,rail);
                    if(j==spans-1)Edge(v,w,.088f,porcelain,rail);
                    if(j%4==0)Edge(v,q,.047f,paper,rail);
                    // An open ventilated porch before the first glazed bay.
                    if(i==0&&j>3&&j<22)continue;
                    bool solar=j>7&&j<16&&(j+i)%4==0;
                    int tint=solar?0x245376:(j+i)%3==0?0x4f9e9e:0x5d919a;
                    int kind=solar?pvGlass:roofGlass;
                    Quad(u,q,w,v,tint,kind);
                    Quad(v,w,q,u,tint,kind);
                }
                for(int side=-1;side<=1;side+=2){
                    V u=Vault(side<0?0:PI,t);
                    Edge(u,At(u.x,0,u.z),.389f,0xb4773e,oak);
                }
            }

            // Shaded public terrace around the header pool, with an open double-height atrium.
            Tray(0,1.014f,105.1f,20.31f,2.028f,15.766f,1.91f,0xdbbd86,stone);
            Tray(0,2.045f,105.1f,20.62f,.213f,15.91f,1.718f,porcelain,wall);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<12;i++){
                    float rise=.17f*(i+1);
                    B(s*3.549f,rise*.5f+.095f,92.75f+.382f*i,3.535f,rise,.389f,i%2==0?0xd2bd87:0xe7ce9e,stone);
                }
                for(int k=-1;k<=1;k+=2){
                    float x=3.549f*s+k*1.651f;
                    for(int j=0;j<=4;j++)
                        B(x,.68f+.51f*j,92.81f+j*1.142f,.083f,1.048f,.083f,bottle,rail);
                    Edge(At(x,1.201f,92.81f),At(x,3.241f,97.378f),.098f,0xa06831,oak);
                }
                for(int j=0;j<3;j++){
                    V p=At(s*(6.657f+1.331f*j),0,93.27f+1.226f*j);
                    Disc(p+V.up*.483f,1.31f,.958f,0x9a603a,oak,16);
                    Bush(p+V.up*1.01f,At(1.19f,.584f,1.21f),0x718c29,172,2.7f);
                    if(j!=1)LowerTree(p+V.up*.944f,j==0?4.764f:7.06f,0x4d7836);
                }
                for(int f=0;f<2;f++){
                    float y=2.16f+4.614f*f;
                    float x=s*(7.243f+.677f*f);
                    B(x,y+2.271f,107.278f,4.493f,4.599f,10.38f,0x346a70,pane);
                    for(int m=-2;m<=2;m++)B(x+m*.991f,y+2.239f,102.04f,.118f,4.594f,.256f,0xd4945f,oak);
                    Tray(x,y+4.516f,106.422f,6.702f,.417f,14.756f,2.758f,porcelain,stone);
                    Tray(x,y+4.891f,106.422f,6.56f,.483f,14.637f,2.686f,bottle,rail);
                    for(int m=-2;m<=2;m++){
                        V p=At(x+m*1.152f,y+5.21f,100.18f+.227f*m*m);
                        Bush(p,At(1.127f,.493f,.921f),Pick(0x65873e,0x6c9d2d,0x43853c),113,2.31f);
                        if(Abs(m)==1)LowerTree(p,2.369f,0x60914e);
                        if(m%2==0)Fall(p+V.back*.941f,0x42802b,2.472f,11);
                    }
                }
            }
            // A raised cistern overflows down the steps and into the same reflective
            // surface seen through the bridge. The apron masks the far end of the channel.
            for(int i=0;i<5;i++){
                float y=.168f+(i+1)*.409f,z=92.96f+i*.95f;
                B(0,y*.487f,z,3.29f,y*.974f,1.034f,0x34646c,stone);
                B(0,y,z,2.816f,.136f,1.093f,0x418693,180);
                B(0,y-.17f,z-.567f,2.83f,.486f,.077f,0x8fcbd1,spillway);
                for(int s=-1;s<=1;s+=2)
                    B(s*1.592f,y*.5f+.156f,z,.376f,y+.32f,.973f,0xe1c689,stone);
            }
            // Nursery benches behind the trees make the raised garden read in depth.
            B(0,4.12f,112.84f,16.48f,4.133f,.284f,0x295456,pane);
            B(0,6.292f,112.588f,17.057f,.299f,2.607f,porcelain,wall);
            for(int j=-5;j<=5;j++){
                float x=1.474f*j;
                B(x,4.086f,112.57f,.146f,4.177f,.176f,0x976437,oak);
                B(x,2.566f,111.837f,1.455f,.834f,.838f,0xb88452,oak);
                Bush(At(x,3.121f,111.855f),At(.66f,.57f,.583f),0x458242,112,1.76f);
                if(j%2==0)LowerTree(At(x,6.427f,112.432f),R(3.14f,5.218f),0x3e7f46);
            }
            for(int j=-2;j<=2;j++){
                V p=At(j*1.925f,2.116f,109.4f+Cos(j*2.43f)*1.97f);
                LowerTree(p,j==0?12.212f:R(5.61f,9.67f),Pick(0x567e2c,0x467034,0x7d9e34));
            }
            Tray(0,2.534f,107.15f,10.143f,.856f,3.524f,1.712f,bottle,rail);
            for(int j=-3;j<=3;j++){
                float x=j*1.312f;
                Bush(At(x,3.185f,106.792f),At(.921f,1.05f,.834f),j%2==0?0x4d7733:0x7b9b45,167,2.284f);
            }
            for(int s=-1;s<=1;s+=2){
                float x=3.97f*s;
                V p=At(x,2.126f,100.125f);
                Tube(p,p+V.up*4.387f,.218f,0xa56e36,oak,14,.151f);
                for(int j=-1;j<=1;j+=2)
                    Edge(p+V.up*2.643f,p+At(j*1.451f,4.376f,0),.251f,0x96603b,oak);
            }
            // A narrow public gallery links the upper gardens across the full void.
            B(0,6.554f,101,11.968f,.362f,2.591f,bottle,rail);
            for(int i=-7;i<=7;i++)B(i*.729f,7.181f,99.746f,.084f,1.097f,.086f,bottle,rail);
            B(0,7.712f,99.746f,10.668f,.089f,.139f,0xb68653,oak);
            B(0,6.387f,99.598f,6.373f,1.476f,.224f,bottle,rail);
            PrintFace(At(0,6.387f,99.452f),V.back,6.194f,1.365f,15);
        }
    }
}
