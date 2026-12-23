using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void EndWindows(int i,int a,int side){
            int floors=i==0?3+a%3:i==3?1:2;
            float x=5.79f*side;
            int color=i==7?0x453121:trim[i];
            for(int j=0;j<floors;j++){
                if(j==1&&(i==1||i==7))continue;
                float y=1.556f+(i==0?3.06f:i==3?2.941f:i==6?3.15f:3.258f)*j;
                for(int m=0;m<2;m++){
                    float z=-1.621f-m*3.076f;
                    bool lamp=(m+a+j)%5==0;
                    B(x,y,z,.091f,1.611f,1.831f,color,rail);
                    B(x+side*.052f,y,z,.057f,1.401f,1.617f,lamp?0xf7bd71:0x384c58,lamp?glow:pane);
                    B(x+side*.106f,y,z,.079f,1.418f,.066f,color,rail);
                    B(x+side*.109f,y+.328f,z,.084f,.061f,1.812f,color,rail);
                    B(x+side*.089f,y-.886f,z,.416f,.133f,2.112f,i==7?color:render[i],stone);
                    if(i==0||i==6){
                        for(int k=-3;k<=3;k++)B(x+side*.261f,y-.529f,z+.239f*k,.041f,.625f,.031f,color,rail);
                        B(x+side*.263f,y-.21f,z,.056f,.062f,1.714f,color,rail);
                    }
                }
            }
        }
        static void Loggias(int i){
            var saved=Random.state;
            Random.InitState(43320+i);
            int c=trim[i],k=i==7?oak:i==6?rail:i==0?brickwork:i==1?tiles:stone;
            // Two short shelters beyond the last house, each entirely on the
            // upper pavement. Keep the edge clear from the final gable.
            for(int s=-1;s<=1;s+=2){
                float y=G(49),z=49.232f;
                int post=i==0?0x526462:c;
                B(s*6.223f,y+.034f,z,5.61f,.395f,5.384f,render[i],k);
                B(s*7.351f,y+1.761f,z,.357f,3.446f,5.553f,i==6?0xb08c52:render[i],k);
                B(s*7.562f,y+1.019f,z,.211f,2.213f,5.633f,c,rail);
                B(s*5.761f,y+3.424f,z,4.131f,.259f,5.647f,c,k);
                for(int a=-1;a<=1;a+=2){
                    V basePt=At(s*4.281f,y+.236f,z+a*2.243f);
                    Tube(basePt,basePt+V.up*3.101f,.127f,post,k,12,.101f);
                    Disc(basePt+V.up*.097f,.209f,.353f,post,k,12);
                    for(int t=-1;t<=1;t+=2){
                        V d=t==1?V.right*s:V.forward*(-a);
                        Edge(basePt+V.up*2.379f,basePt+V.up*3.136f+d*.896f,.084f,post,k);
                    }
                    B(s*6.141f,y+.463f,z+a*1.29f,.146f,.571f,.189f,c,rail);
                }
                for(int n=-2;n<=2;n++)B(s*6.15f+s*.119f*n,y+.733f,z,.108f,.092f,3.421f,0x945836,oak);
                for(int n=0;n<3;n++)B(s*(6.441f+n*.044f),y+.938f+n*.182f,z,.085f,.149f,3.362f,0x8c5634,oak);
                B(s*6.989f,y+2.042f,z,.271f,1.642f,3.747f,c,rail);
                if(i==0){
                    B(s*6.832f,y+2.041f,z,.104f,1.452f,3.488f,0x37524a,wall);
                    for(int m=-3;m<=3;m++){
                        V p=At(s*6.758f,y+2.314f+R(-.38f,.042f),z+.444f*m);
                        B(p.x,p.y,p.z,.027f,.561f,.377f,Pick(0xdecd9e,0xaecdbe,0xfab473),wall);
                        for(int n=0;n<5;n++)B(p.x-.026f*s,p.y+.136f-.074f*n,p.z,.023f,.021f,n==0?.288f:R(.149f,.23f),0x574446,wall);
                    }
                }else if(i==7||i==6){
                    B(s*6.79f,y+2.047f,z,.213f,1.392f,3.511f,i==7?0xa27136:0x629698,pane);
                    for(int l=-4;l<=4;l++){
                        float dz=z+l*.39f;
                        B(s*6.63f,y+2.05f,dz,.077f,1.419f,.051f,c,rail);
                    }
                    for(int l=-3;l<=3;l++)Fall(At(s*3.827f,y+3.531f,z+.679f*l),i==7?0x68802a:0x58913d,R(.442f,1.446f),6);
                }else if(i==3){
                    for(int l=-6;l<=6;l++){
                        float u=z+l*.261f;
                        B(6.813f*s,y+2.047f,u,.228f,1.311f,.223f,l==0?0xe48131:0x829496,rail);
                        B(6.681f*s,y+2.47f,u,.064f,.141f,.177f,lead,rail);
                        B(6.642f*s,y+2.47f,u,.019f,.071f,.097f,creamLight,glow);
                    }
                }else{
                    B(6.783f*s,y+2.047f,z,.218f,1.411f,3.543f,porcelain,wall);
                    for(int l=-2;l<=2;l++){
                        float u=z+l*.622f;
                        int col=0x78cacc;
                        Loop(At(6.648f*s,y+2.036f,u),V.up*.566f,V.forward*.269f,.053f,col,16);
                        B(6.649f*s,y+2.038f,u,.094f,.693f,.089f,col,rail);
                    }
                }
                if(i==7||i==0)Hip(5.761f*s,y+3.592f,z,2.112f,2.806f,i==7?1.491f:.763f,i==7?0x46522c:0x655355);
                else{
                    B(5.737f*s,y+3.58f,z,4.16f,.143f,5.782f,i==3?0xdf8c37:paper,rail);
                    if(i==6){
                        for(int t=-1;t<=1;t++)Edge(At(5.737f*s+t*1.38f,y+3.587f,z),At(5.737f*s+t*1.38f,y+4.74f,z-1.957f),.093f,c,rail);
                        SolarRoof(At(5.737f*s,y+4.281f,z),3.98f,4.3f,5);
                    }
                }
                for(int n=-2;n<=2;n++)B(s*5.816f,y+3.273f,z+1.122f*n,3.867f,.166f,.121f,post,k);
                for(int t=-1;t<=1;t+=2)B(s*4.257f,y+3.139f,z+t*1.19f,.229f,.084f,1.876f,creamLight,glow);
            }
            Random.state=saved;
        }
    }
}
