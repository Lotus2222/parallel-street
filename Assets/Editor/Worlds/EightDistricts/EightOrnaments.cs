using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void MillTank(){
            V p=At(1,0,117);
            Disc(p+V.up*.379f,2.711f,.88f,0x654d37,brickwork);
            for(int k=0;k<9;k++)Disc(p+V.up*(1.172f+2.347f*k),1.824f,.133f,0x8d6e4f,stone);
            for(int k=0;k<22;k++){
                V u=Polar(k*tau/22),v=V.Cross(u,V.up);
                V a=p+u*5.262f+V.up*25;
                Box(a,v*.354f,V.up*.738f,u*.077f,0x5c4839,rail);
                Box(a+u*.093f,v*.241f,V.up*.593f,u*.037f,0x526271,pane);
            }
            Tube(p+V.up*26.52f,p+V.up*27.439f,4.913f,0x7d7963,rail,32,.634f,true);
            Disc(p+V.up*27.828f,.434f,.896f,0x4d4b3e,rail,12);
            V u0=At(-1.093f,0,116.521f);
            Tube(u0,u0+V.up*25,.174f,0x584337,rail,10);
            for(int j=0;j<8;j++)B(-.962f,2.38f+j*2.43f,116.521f,.934f,.183f,.452f,0x675144,rail);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<2;j++){
                    V tip=At(s*(6.389f+4.14f*j),4.29f,104.534f);
                    B(tip.x,tip.y+.332f,tip.z,1.521f,.678f,2.146f,0x8a7960,stone);
                    B(tip.x,tip.y+.713f,tip.z,1.724f,.167f,2.37f,0x504335,rail);
                }
            }
        }
        static void ServiceYard(){
            B(0,.037f,84,173,.169f,14,0x525858,path);
            for(int j=-12;j<=12;j++){
                float x=j*6.701f;
                B(x,.142f,83,3.21f,.022f,.21f,0xe5c584,wall);
                B(x,.489f,89.169f,6.708f,.87f,.389f,0x747d7a,stone);
                B(x,.932f,89.169f,6.717f,.072f,.492f,0x313937,rail);
                if(j%2==0){
                    V a=At(x,0,87.13f);
                    Tube(a,a+V.up*5.88f,.098f,0x363e42,rail,8,.059f);
                    B(x,5.868f,86.754f,.258f,.177f,1.121f,lead,rail);
                    B(x,5.729f,86.493f,.231f,.096f,.616f,creamLight,glow);
                }
            }
            for(int j=-5;j<=5;j++){
                float x=j*19.4f;
                for(int f=0;f<2;f++){
                    float y=1.732f+f*3.14f;
                    B(x,y,94.39f,10.341f,2.896f,2.766f,0x656c69,rail);
                    B(x,y,92.946f,9.97f,2.162f,.224f,0x34444b,pane);
                    for(int k=-4;k<=4;k++)B(x+k*1.114f,y,92.791f,.104f,2.272f,.233f,0xb2b6b0,rail);
                    B(x,y+.961f,92.721f,10.11f,.259f,.406f,0xd59139,rail);
                }
                for(int s=-1;s<=1;s+=2){
                    B(x+s*4.974f,3.187f,92.704f,.677f,6.317f,.989f,0x939792,stone);
                    B(x+s*4.974f,2.173f,92.179f,.28f,.529f,.221f,creamLight,glow);
                }
            }
        }
    }
}
