using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Joinery(int i,int a,float x,int edge,int c){
            int finish=i==3||i==1||i==0?0x939791:antique;
            int iron=i==7?0x392d1e:lead;
            // Mortised hinge leaves and a physical pull with two rose plates.
            for(int u=0;u<3;u++){
                float y=.38f+u*.851f;
                B(x+.738f,y,.289f,.111f,.119f,.031f,iron,rail);
                Tube(At(x+.742f,y-.087f,.312f),At(x+.742f,y+.087f,.312f),.018f,finish,brass,9,-1,true);
            }
            B(x-.547f,1.025f,.301f,.101f,.368f,.053f,iron,rail);
            float front=.417f;
            for(int j=-1;j<=1;j+=2){
                float y=1.081f+j*.098f;
                CirclePane(x-.545f,y,.318f,.042f,finish,brass,12);
                Tube(At(x-.545f,y,.313f),At(x-.545f,y,front),.017f,finish,brass);
            }
            Tube(At(x-.545f,.956f,front),At(x-.545f,1.211f,front),.022f,finish,brass,12,-1,true);
            CirclePane(x-.545f,.889f,.317f,.024f,finish,brass,12);
            B(x-.545f,.889f,.36f,.003f,.025f,.009f,lead,rail);
            if(i!=3){
                B(x,.73f,.296f,.441f,.109f,.041f,finish,brass);
                B(x,.727f,.32f,.385f,.051f,.014f,iron,rail);
                B(x,.759f,.337f,.415f,.032f,.033f,finish,brass);
                if(i==6||a%3==0)B(x+.07f,.727f,.333f,.208f,.014f,.06f,paper,wall);
            }
            B(x,.162f,.29f,1.441f,.109f,.031f,Tone(finish,.73f),rail);
            B(x,.103f,.394f,1.53f,.024f,.212f,Tone(edge,.81f),rail);
            if(i==0||i==6||i==7){
                B(x,.112f,.554f,1.161f,.023f,.264f,i==0?0x713832:0x755438,oak);
                for(int j=0;j<18;j++)B(x-.531f+j*.0624f,.125f,.556f,.023f,.008f,.212f,0x9b784e,oak);
            }
            if(i==1){
                for(int j=0;j<12;j++){
                    float t=j*tau/12,r=.364f;
                    CirclePane(x+r*Cos(t),1.72f+r*Sin(t),.387f,.014f,antique,brass,8);
                }
            }
            if(i==0||i==3||i==6){
                float u=x-.809f;
                B(u,1.397f,.284f,.13f,.369f,.113f,iron,rail);
                for(int j=0;j<5;j++)B(u,1.448f+j*.016f,.345f,.079f,.008f,.017f,finish,rail);
                B(u,1.389f,.344f,.084f,.041f,.022f,i==3?0x8cd6bc:porcelain,glow);
                CirclePane(u,1.293f,.331f,.034f,finish,brass,10);
            }
        }
        static void FacadeServices(int i,float h){
            // A seam is also where the panel assembly, downpipe or lattice ends.
            for(int s=-1;s<=1;s+=2){
                float x=5.678f*s;
                if(i==3){
                    B(x,1.4f,.111f,.112f,3.741f,.276f,lead,rail);
                    for(int l=0;l<5;l++)B(x,.41f+l*.54f,.263f,.079f,.072f,.067f,0xe1ac52,rail);
                }
            }
            if(i==1||i==3||i==7)return;
            float line=i==0?5.49f:5.366f;
            int material=i==0?0xa39e8a:trim[i];
            float baseLevel=G(line*Sign(local.MultiplyVector(V.right).z));
            V start=At(line,baseLevel+.222f,.335f);
            Tube(start,At(line,h-.21f,.335f),.071f,material,rail,12);
            Tube(At(line,h-.21f,.335f),At(line,h,.257f),.073f,material,rail,14,.169f,true);
            Tube(start,start+At(0,-.136f,.143f),.074f,material,rail,12);
            for(float y=baseLevel+.46f;y<h-.4f;y+=2.438f){
                Disc(At(line,y,.335f),.091f,.093f,material,rail,14);
                B(line,y,.161f,.046f,.076f,.332f,lead,rail);
                Disc(At(line,y+.058f,.335f),.084f,.014f,Tone(material,1.28f),rail,12);
            }
        }
        static void Landing(int i,float x,float z,int finish){
            // Recess suggestion at street level and a separate projecting canopy.
            B(x,1.822f,z-.31f,2.72f,3.64f,.414f,finish,stone);
            B(x,1.36f,z-.57f,2.19f,2.72f,.157f,lead,rail);
            B(x,1.633f,z-.693f,1.911f,1.847f,.151f,0x426165,pane);
            B(x,1.36f,z-.787f,.088f,2.72f,.096f,finish,rail);
            B(x,3.003f,z-1.23f,3.62f,.244f,2.47f,finish,stone);
            for(int j=0;j<3;j++)B(x,.311f-j*.109f,z-.842f-j*.452f,3.11f,.222f,.57f,render[i],stone);
            for(int j=-1;j<=1;j+=2){
                B(x+j*1.389f,1.419f,z-2.131f,.168f,2.89f,.158f,finish,stone);
                B(x+j*1.075f,2.719f,z-.721f,.222f,.361f,.184f,creamLight,glow);
            }
        }
    }
}
