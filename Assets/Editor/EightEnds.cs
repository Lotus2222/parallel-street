using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void UpperCourt(int i){
            // The player turns around here. Frame the road with a working-width
            // garden gate, then carry the local window proportions around the bend.
            var before=Random.state;
            Random.InitState(71241+i);
            int c=trim[i],edge=i==7?0x573a26:i==1?paper:c;
            for(int f=0;f<2;f++)for(int j=-4;j<=4;j++){
                float x=j*2.81f,y=3.943f+3.179f*f;
                if(i==7||i==1&&j%2==0){
                    CirclePane(x,y,.063f,1.094f,c,rail,28);
                    CirclePane(x,y,.127f,.876f,i==7?0xf8ae47:0x6590a7,i==7?glow:pane,28);
                    Loop(At(x,y,.172f),V.right*.96f,V.up*.96f,.073f,edge,24);
                    B(x,y,.212f,1.791f,.077f,.091f,edge,rail);
                    B(x,y,.219f,.071f,1.816f,.081f,edge,rail);
                }else if(i==3){
                    B(x,y,.114f,2.67f,2.723f,.183f,0x61686b,rail);
                    for(int k=-2;k<=2;k++)B(x,y+.391f*k,.269f,2.32f,.205f,.256f,k==0&&j==0?0xfab037:lead,rail);
                    B(x,2.418f+f*3.179f,.228f,2.799f,.293f,.484f,c,rail);
                }else{
                    float h=1.914f;
                    B(x,y,.031f,2.387f,h+.283f,.193f,i==0?0xaf8b6c:porcelain,stone);
                    Pane(x,y,.175f,2.016f,h,i==6?4:3,2,c,j==0?0xffcc8d:pond,j==0?glow:pane);
                    B(x,y-.52f*h,.296f,2.381f,.146f,.657f,edge,stone);
                }
            }
            int masonry=i==7?oak:i==0?brickwork:i==1?tiles:stone;
            B(0,.856f,.584f,22,2.138f,1.176f,render[i],masonry);
            B(0,1.978f,.58f,22,.156f,1.362f,edge,rail);
            B(0,.072f,1.169f,22,.47f,.197f,Tone(c,.81f),masonry);
            for(int j=-1;j<=1;j+=2){
                float u=j*1.464f;
                B(u,1.113f,1.342f,.387f,2.737f,.491f,edge,masonry);
                B(u,2.441f,1.366f,.57f,.175f,.61f,edge,stone);
                WallLamp(At(u,1.873f,1.78f),edge,i==7);
                B(j*.628f,1.03f,1.25f,1.236f,2.479f,.12f,c,rail);
                for(int t=0;t<7;t++){
                    float x=j*(.109f+.174f*t);
                    B(x,1,1.347f,.151f,2.376f,.067f,i==0||i==7?Tone(0x895731,R(.8f,1.098f)):Tone(c,R(.92f,1.12f)),i==0||i==7?oak:rail);
                }
                B(.112f*j,.918f,1.424f,.058f,.383f,.077f,antique,brass);
                for(int t=0;t<2;t++)B(j*.629f,.237f+1.582f*t,1.391f,1.209f,.127f,.067f,edge,rail);
                if(i==6||i==7){
                    B(j*2.766f,.377f,1.351f,1.798f,.858f,.579f,i==7?0x55412a:terracotta,oak);
                    Bush(At(j*2.766f,.861f,1.343f),At(.851f,.421f,.314f),0x507234,165,1.342f);
                }else{
                    B(j*2.812f,1.087f,1.224f,1.716f,1.191f,.177f,c,rail);
                    for(int k=0;k<7;k++)B(j*2.812f,.668f+.136f*k,1.33f,1.574f,.065f,.131f,render[i],rail);
                }
            }
            B(0,2.333f,1.116f,2.978f,.137f,1.391f,edge,rail);
            Random.state=before;
        }
        static void OrchardEdges(int i){
            for(int s=-1;s<=1;s+=2){
                if(i==7){
                    for(int j=0;j<10;j++){
                        float x=s*(38+j*9+R(-2,2)),z=R(63,82);
                        Alder(At(x,0,z),R(16,28),Pick(0x3b5726,0x374b26,0x435634),false);
                    }
                    continue;
                }
                for(int j=0;j<3;j++){
                    float x=s*(45.196f+22.73f*j),z=76.526f+2.136f*j;
                    int n=j==0?3:5;
                    B(x,1.523f*n,z,18.371f,3.047f*n,11,0xf4e4c3,wall);
                    for(int t=0;t<n;t++){
                        float y=3.047f*t+.134f;
                        B(x,y,z,20.492f,.266f,13.481f,paper,wall);
                        B(x-9.187f*s,y+1.387f,z,.15f,2.302f,9.794f,0x466f76,pane);
                        B(x,y+1.387f,z-5.511f,16.93f,2.302f,.219f,0x486c73,pane);
                        for(int k=-4;k<=4;k++){
                            B(x+1.885f*k,y+1.39f,z-5.691f,.159f,2.369f,.227f,bottle,rail);
                            B(x-9.307f*s,y+1.39f,z+1.041f*k,.221f,2.369f,.124f,0x93653b,oak);
                        }
                        for(int k=-2;k<=2;k++)Bush(At(x-9.732f*s,y+.479f,z+k*2.197f),At(.37f,.401f,.95f),0x477134,39,1.827f);
                    }
                    B(x,3.047f*n,z,20.491f,.409f,13.378f,bottle,rail);
                    for(int k=-3;k<=3;k++)LowerTree(At(x+k*2.582f,3.047f*n,z),R(2.9f,4.27f),0x688b36);
                }
                for(int k=1;k<=8;k++)LowerTree(At((32+7.08f*k)*s,0,62.14f+R(-1.12f,1.12f)),R(6,8.4f),0x5b853c);
            }
        }
    }
}
