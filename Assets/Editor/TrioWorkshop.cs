using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        const float park=-8.56f;
        static void Workshop(Transform root){
            Folder("WK   The workshops",root);
            Begin("WK   Print studio",0,park,105,180);
            // Off-centre steel curtain wall turns the corner before it meets the
            // stair tower. Behind the bridge is the lower north-light shed.
            B(13,8.316f,-1,32,16.74f,19,paper,wall);
            B(13,1.63f,8.581f,32,3.31f,.537f,0xa15234,brickwork);
            for(int j=0;j<4;j++){
                float y=4.744f+3.169f*j;
                Pane(13,y,8.87f,31.98f,3.107f,24,3,lead,j==1?0x527386:0x466876,pane,.079f);
                B(-3.159f,y,-.622f,.326f,3.106f,18.926f,0x587984,pane);
                for(int t=0;t<=14;t++)B(-3.385f,y,8.888f-1.352f*t,.124f,3.162f,.077f,lead,rail);
                for(int t=0;t<3;t++)B(-3.393f,y+.992f*(t-1.5f),-.588f,.103f,.076f,19.11f,lead,rail);
            }
            B(13,16.323f,-.682f,33.102f,.657f,20.047f,paper,wall);
            B(13,3.163f,8.857f,32.717f,.274f,.656f,lead,rail);
            B(2.28f,10.231f,9.671f,6.545f,20.527f,2.73f,paper,wall);
            B(2.28f,1.832f,11.139f,5.31f,3.717f,.351f,lead,rail);
            B(2.296f,1.818f,11.365f,2.551f,3.64f,.151f,red,wall);
            B(2.296f,3.871f,12.54f,8.591f,.256f,3.745f,yellow,wall);
            B(2.296f,20.515f,9.74f,6.78f,.152f,2.95f,lead,rail);
            Letters("FORM",At(2.37f,12.371f,11.29f),2.549f,lead,rail,true);
            // North-facing roof lights span the print shed.
            for(int k=0;k<5;k++){
                float z=-9.729f+3.711f*k;
                V p=At(13,16.647f,z),q=p+At(0,1.821f,2.698f),r=p+V.forward*3.711f;
                V end=V.right*15.866f;
                Quad(p-end,p+end,q+end,q-end,0x52606b,rail);
                Quad(q-end,q+end,r+end,r-end,0x567584,pane);
                for(int t=-1;t<=1;t+=2)Face(p+t*end,q+t*end,r+t*end,paper,wall);
                B(13,q.y,q.z,31.874f,.141f,.17f,paper,rail);
                for(int j=-8;j<=8;j++)Edge(q+V.right*(1.948f*j),r+V.right*(1.948f*j),.089f,lead,rail);
            }
            for(int j=0;j<2;j++){
                float x=-31+j*3.5f;
                B(x,21.018f,-3,1.722f,3.51f,2.472f,0x66534b,brickwork);
                B(x,22.828f,-3,1.897f,.321f,2.618f,lead,rail);
            }
            // Bridge and accommodation wing.
            B(-15.9f,6.231f,-3,26.3f,4.515f,7.486f,paper,wall);
            Pane(-15.791f,6.816f,.841f,25.978f,1.848f,16,2,lead,0x3b545c,pane,.076f);
            for(int s=0;s<5;s++)B(-4-s*5.687f,1.941f,-2,.67f,4.41f,.649f,lead,rail);
            B(-31,10.129f,.581f,17.63f,20.298f,15.264f,paper,wall);
            B(-27.24f,20.682f,-3,8.62f,2.779f,4.613f,0xdad8ca,wall);
            B(-22.58f,9.341f,8.312f,.819f,18.795f,.407f,blue,wall);
            for(int j=0;j<6;j++){
                float y=1.831f+3.108f*j;
                for(int i=0;i<4;i++){
                    float x=-25.219f-3.946f*i;
                    Pane(x,y,8.301f,2.076f,2.426f,2,2,lead,0x486774,pane,.076f);
                    B(x,y-1.27f,9.352f,2.864f,.191f,2.397f,paper,wall);
                    for(int a=-1;a<=1;a+=2)B(x+a*1.374f,y-.748f,10.449f,.059f,1.008f,.064f,lead,rail);
                    for(int t=0;t<3;t++)B(x,y-.239f-t*.31f,10.449f,2.824f,.063f,.057f,lead,rail);
                }
            }
            B(-10,2.59f,-22,38,6.1f,12,0x9e4733,brickwork);
            for(int i=0;i<5;i++){
                float x=1-6*i;
                Face(At(x,5.61f,-15.98f),At(x-5.993f,5.61f,-15.98f),At(x,8.329f,-15.98f),paper,wall);
                Span(At(x,8.332f,-22),At(x-6,5.621f,-22),.117f,12.34f,lead,rail);
            }
            Finish(false);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<6;j++){
                    float z=52+18.66f*j;
                    Begin("WK   Social housing "+s+" "+j,(j==0?23:39+j*3)*s,park,z,-s*73);
                    float w=j==0?15.7f:18.471f;
                    B(0,5,-6,w,10.02f,12,0xdbd6c6,wall);
                    for(int i=0;i<3;i++){
                        Pane(0,2.06f+3.071f*i,.045f,w-1.183f,1.578f,13,1,lead,0x577584,pane,.051f);
                        B(5.211f,1.52f+3.07f*i,.286f,2.378f,3.07f,.671f,Pick(red,blue,yellow),wall);
                    }
                    B(0,9.99f,-5.827f,w+.32f,.192f,12.435f,lead,rail);
                    Finish(false);
                }
            }
            Begin("WK   Horizon");
            for(int j=-5;j<=5;j++){
                float x=j*26.47f+6.263f,z=171+Mathf.Abs(j)*2.11f;
                int levels=new[]{6,9,6,5,7,5,8,7,5,9,7}[j+5];
                float y=levels*3.166f;
                B(x,park+y*.5f,z,21,y,11.36f,0xccc9bb,wall);
                for(int f=0;f<levels;f++){
                    B(x,park+f*3.166f+1.592f,z-5.751f,20.117f,1.72f,.187f,0x365267,pane);
                    for(int k=-5;k<=5;k++)B(x+k*1.906f,park+f*3.166f+1.592f,z-5.891f,.117f,1.781f,.121f,lead,rail);
                }
                B(x,park+y,z,21.84f,.377f,12.812f,paper,wall);
                B(x-6.344f,park+y*.5f+1.124f,z-5.821f,3.847f,y+2.53f,2.672f,j%2==0?paper:0xac4d31,wall);
            }
            Finish(false);
            Begin("WK   Playground");
            B(0,park+.011f,70,172,.061f,46,0x769d35,lawn);
            B(2.233f,park+.064f,74,6.4f,.096f,44,0xd2cbb9,path);
            B(0,park+.085f,61.1f,108,.085f,3.16f,0xcdbca8,path);
            B(-.62f,park+.085f,84.333f,96,.083f,3.169f,0xd3c8b4,path);
            B(0,park+.124f,53.63f,83,.081f,3.377f,0xd7cfc2,path);
            B(-8.211f,park+2.41f,54.58f,2.674f,4.82f,5.024f,paper,wall);
            B(-9.494f,grade+.421f,54.58f,.115f,.889f,4.99f,lead,rail);
            B(-8.211f,grade+.483f,57.03f,2.688f,.966f,.074f,blue,wall);
            for(int s=-1;s<=1;s+=2){
                float z=55.891f+1.092f*s;
                Span(At(-6.83f,grade+.914f,z),At(5.41f,park+1.194f,z),.061f,.073f,lead);
                for(int j=0;j<17;j+=2)B(-6.52f+.731f*j,grade+.42f-.272f*j,z,.055f,.99f,.071f,lead,rail);
            }
            for(int j=0;j<17;j++){
                float x=-6.52f+.731f*j;
                B(x,(grade+park)*.5f-.136f*j,55.891f,.737f,4.82f-.272f*j,2.36f,0xebe2cf,wall);
                B(x+.318f,grade+.011f-.272f*j,55.891f,.041f,.029f,2.356f,0x969689,stone);
            }
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<7;j++){
                    float x=(8.6f+4.711f*j)*s;
                    Border(x,park+.015f,56.68f,4.684f,1.186f,1.073f,0x426225);
                    if(j%2==0)LowerTree(new V(x,park,58.42f),R(4,6.247f),0x699133);
                    LowerTree(new V((19.9f+R(-3,4))*s,park,63+4.726f*j),R(4.14f,8.09f),0x5a832c);
                    LowerTree(new V(s*(23.33f+R(-3,4)),park,66+4.726f*j),R(5,9.31f),0x749435);
                }
                for(int i=0;i<5;i++){
                    float x=s<0?-2.724f:7.39f,z=59.36f+i*7.831f;
                    Tube(At(x,park,z),At(x,park+3.609f,z),.052f,lead);
                    Pod(At(x,park+3.813f,z),.241f,.241f,.241f,paper,wall,14);
                    if(i==2||i==0)continue;
                    B(x+.96f*s,park+.479f,z,1.964f,.077f,.53f,s==1?red:yellow,wall);
                    for(int t=-1;t<=1;t+=2)B(x+.96f*s+t*.779f,park+.248f,z,.084f,.467f,.533f,lead,rail);
                }
            }
            for(int i=0;i<38;i++)LowerTree(new V(R(-84,84),park,R(126,151)),R(6.9f,14.71f),Pick(0x788837,0x497029));
            Disc(At(-8.73f,park+.163f,72),5.02f,.34f,0xe8dec1,path,54);
            Disc(At(-8.73f,park+.417f,72),1.54f,.349f,lead,rail,20);
            Finish();
            Begin("WK   Balance",-8.73f,park+.548f,72,14);
            Tube(V.zero,V.up*7.22f,.094f,lead,rail,10);
            Tube(At(-3.84f,5.42f,0),At(3.67f,5.42f,0),.068f,lead);
            Tube(At(-2.82f,3,-.51f),At(2.78f,3,.51f),.061f,lead);
            Disc(V.up*6.794f,.67f,1.264f,blue,wall,32);
            Pod(At(-3.394f,5.42f,0),1.071f,1.071f,1.071f,red,wall,28);
            B(2.619f,5.412f,0,2.341f,1.56f,.42f,yellow,wall);
            Tube(At(2.49f,3,.41f),At(2.49f,3,.64f),1.096f,blue,wall,36,-1,true);
            B(-2.433f,2.962f,-.469f,1.361f,1.367f,.59f,red,wall);
            Finish();
            group.gameObject.AddComponent<Balance>();
        }
    }
}
