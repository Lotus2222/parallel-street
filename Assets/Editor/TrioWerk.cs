using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        public static void Werk(Transform root)=>Meridian.Campus(root);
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
