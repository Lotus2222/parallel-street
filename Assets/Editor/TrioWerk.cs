using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Werk(Transform root){
            Folder("WK   Gartenstrasse",root);
            Platform("WK",paper,wall,-8.56f,0xb7b0a0,path);
            Gallery(-1,3.22f,5.494f,3,blue,0);
            Gallery(1,4.13f,3.93f,2,red,1);
            Gallery(1,17.224f,4.483f,3,yellow,2);
            Gallery(-1,16.43f,4.352f,2,red,3);
            Gallery(-1,29.53f,4.09f,4,yellow,4);
            Gallery(1,29.814f,3.81f,2,blue,5);
            Gallery(1,40.053f,5.196f,3,red,6);
            Gallery(-1,40.343f,5.33f,2,blue,7);
            Gallery(-1,-8.972f,4.31f,2,red,8);
            Gallery(1,-8.721f,4.091f,3,blue,9);
            StairLight(-1,3.16f,red,1);
            Begin("WK   Back court",0,G(-17),-17);
            B(0,3.89f,-4,32,9.22f,7.95f,0xeadfc9,wall);
            for(int j=0;j<2;j++)Pane(0,3.1f+j*3.19f,.015f,17,1.67f,16,2,lead,0x526c77);
            B(-4,4.43f,.22f,3.19f,9.26f,1.67f,red,wall);
            for(int j=0;j<3;j++)B(-4,j*2.99f+1.18f,1.088f,1.799f,1.04f,.124f,0x3e5761,pane);
            Finish();
            Begin("WK   Sun terrace");
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<19;j++){
                    float z=-12.53f+3.486f*j;
                    V c=P(s*3.652f,z);
                    if(s==-1&&Mathf.Abs(z-7.3f)<2.89f)continue;
                    if(Mathf.Abs(z-4)<2.65f||Mathf.Abs(z-17)<1.97f||Mathf.Abs(z-29)<2.13f)continue;
                    if(j%4==2||z>43){
                        B(c.x,c.y+.102f,z,2.51f,.48f,3.127f,paper,wall);
                        B(c.x,c.y+.359f,z,2.286f,.088f,2.891f,0x66813a,lawn);
                        if(z<44)Border(c.x,c.y+.381f,z,1.95f,2.47f,.621f,0x44692d);
                        for(int i=0;i<11;i++){
                            V v=c+new V(R(-.99f,.99f),.559f,R(-1.41f,1.41f));
                            Bush(v,new V(.29f,.26f,.236f),0x588339,36,.921f);
                            Pod(v+V.up*.253f,.074f,.061f,.062f,Pick(0xe4ca39,0xfcf1c6),leaf,7);
                        }
                    }
                }
                StreetSide(s,2.089f,-13.971f,51.902f,.066f,.218f,0xccc8b9,stone);
                B(13*s,grade+.106f,52.073f,26,.23f,.493f,paper,wall);
                for(int j=0;j<3;j++){
                    float y=grade+.354f+j*.321f;
                    Tube(At(0,y,52),At(s<0?-6.7f:26,y,52),j==2?.039f:.021f,j==2?lead:0x535654,rail,10);
                    if(s<0)Tube(At(-9.12f,y,52),At(-26,y,52),j==2?.039f:.021f,lead,rail,10);
                }
                for(int i=0;i<14;i++){
                    float x=(1.069f+i*1.876f)*s;
                    if(x< -6.72f&&x> -9.13f)continue;
                    B(x,grade+.581f,52,.068f,.884f,.074f,lead,rail);
                    if(i%3==2)B(x,grade+.656f,52.038f,1.834f,.591f,.061f,i%2==0?red:blue,wall);
                }
            }
            Finish();
            Tree(1201,3.322f,10.17f,6.238f,-.739f,0x729637);
            Tree(1202,-3.93f,19.992f,5.568f,-.65f,0x4e7931);
            Tree(1203,3.577f,34.670f,5.74f,-.644f,0x728a35);
            Tree(1204,-4.74f,45.318f,5.726f,-.67f,0x658d2e);
            Workshop(root);
        }
        static void Gallery(int side,float z,float face,int levels,int accent,int id){
            Lot("WK   Terrace "+id,side,z,face);
            float h=levels*3.11f+.67f,w=id==6||id==7?7.257f:11.868f;
            int c=id==2||id==7?0x9b5235:paper;
            int k=c==paper?wall:brickwork;
            B(0,h*.5f-.522f,-5.083f,w,h+1.044f,10.121f,c,k);
            B(0,-.379f,-5,w+.144f,1.458f,10.186f,0x77746a,stone);
            B(0,h-.054f,-5.026f,w+.167f,.129f,10.44f,lead,rail);
            B(w*.194f,h+.604f,-3.461f,3.74f,1.434f,4.49f,0xe1dfcf,wall);
            B(-w*.261f,h+.631f,-2.43f,.417f,1.431f,.513f,lead,rail);
            bool shortWing=w<8;
            float dx=id==1?.126f:shortWing?1.846f:id==0?4.54f:-2.83f;
            if(id!=0){
                B(dx,1.506f,.042f,2.188f,3.037f,.319f,accent,wall);
                B(dx,1.326f,.267f,1.606f,2.506f,.186f,lead,rail);
                B(dx+.263f,1.339f,.373f,.954f,2.316f,.081f,accent,wall);
                B(dx-.514f,1.353f,.412f,.427f,2.282f,.069f,0x536470,pane);
                for(int j=0;j<5;j++)B(dx-.509f,.514f+.436f*j,.463f,.464f,.031f,.042f,lead,rail);
                B(dx-.107f,1.208f,.511f,.032f,.411f,.05f,0xbcbcb4,rail);
                B(dx,2.772f,.76f,3.116f,.146f,1.622f,paper,wall);
                B(dx,.012f,.408f,2.23f,.26f,.873f,0x867f6e,stone);
                B(dx+1.368f,1.251f,.19f,.493f,.348f,.389f,id==1?yellow:lead,rail);
                B(dx+1.367f,1.31f,.389f,.371f,.029f,.026f,lead,rail);
                if(id==1){
                    Number14(dx+1.545f,1.972f,.205f,.425f,lead,rail);
                    Pod(new V(dx-.715f,2.184f,.548f),.166f,.166f,.172f,0xf7f5db,stone,16);
                    GlazePot(new V(-1.441f,.091f,.589f),1.025f,0xa64f2f,true);
                }
                if(id==1)Pane(-3.52f,1.641f,.094f,3.906f,1.406f,4,2,lead,0x415862);
                else Pane(shortWing?-1.43f:1.942f,1.601f,.117f,shortWing?3.116f:6.124f,1.607f,shortWing?3:5,2,lead,0x425866);
                if(id==1)Pane(3.735f,1.65f,.134f,3.217f,1.45f,4,1,lead,0x506b72);
            }
            for(int j=id==0?0:1;j<levels;j++){
                float y=3.11f*j;
                Pane(0,y+1.659f,.084f,w-.828f,1.529f,shortWing?6:10,j%2==1?1:2,lead,Pick(0x385668,0x426378,0x718387));
                B(0,y+.837f,.134f,w-.732f,.089f,.434f,0xcfcfc2,stone);
                if(id%3==2||id==1){
                    float length=id==1?6.42f:w-.358f;
                    float x=id==1?2.03f:0;
                    B(x,y+.098f,.784f,length,.189f,1.64f,0xe9e7df,wall);
                    B(x-length*.26f,y+1.42f,.122f,1.094f,2.453f,.198f,accent,wall);
                    for(int t=0;t<3;t++){
                        float h0=y+.413f+t*.353f;
                        Tube(At(x-length*.5f,h0,1.52f),At(x+length*.5f,h0,1.52f),.026f,lead);
                        for(int s=-1;s<=1;s+=2)Tube(At(x+s*length*.5f,h0,.073f),At(x+s*length*.5f,h0,1.52f),.024f,lead);
                    }
                    for(int t=-3;t<=3;t++)B(x+t*length/6,y+.635f,1.52f,.043f,.982f,.046f,lead,rail);
                    if(id==1)B(x+2,y+.62f,1.554f,2.022f,.693f,.043f,blue,wall);
                    GlazePot(new V(x+.683f,y+.206f,.869f),1.164f,0xa55332,false);
                }else if(id!=0){
                    B(w*.371f,y+1.522f,.275f,1.33f,3.106f,.649f,accent,wall);
                }
            }
            for(int a=-1;a<=1;a+=2){
                for(int j=0;j<levels;j++){
                    float y=j*3.11f+1.622f;
                    B(a*w*.5f,y,-3.125f,.106f,1.41f,5.615f,0x3a5863,pane);
                    for(int t=0;t<6;t++)B(a*(w*.5f+.073f),y,-.325f-t*1.113f,.098f,1.47f,.058f,lead,rail);
                }
            }
            Finish();
        }
    }
}
