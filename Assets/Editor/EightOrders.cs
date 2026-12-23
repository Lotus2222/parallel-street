using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Capsule(V p,bool near,int id){
            int c=id%4==1?0xc8c2ac:id%4==2?0x96a7ad:0xe6e6d7;
            if(near)Orbital.Panel(p.x,p.y,p.z-1.88f,2.67f,2.69f,3.76f,.096f,c,wall);
            else B(p.x,p.y,p.z+1.85f,2.67f,2.69f,3.7f,c,wall);
            if(!near){
                CirclePane(p.x,p.y,p.z-.071f,1.081f,0x15222a,rail,14);
                CirclePane(p.x,p.y,p.z-.137f,.91f,id%7==3?0xffc76e:0x264254,id%7==3?glow:pane,14);
                B(p.x-.802f,p.y-1.14f,p.z-.084f,.736f,.094f,.118f,lead,rail);
                return;
            }
            V o=p+At(.13f,.09f,.01f);
            CirclePane(o.x,o.y,o.z,.997f,0x343e46,rail,near?32:12);
            CirclePane(o.x,o.y,o.z+.056f,.883f,id%7==3?0xffce83:0x20353e,id%7==3?glow:pane,near?32:12);
            if(near){
                Porthole(o,id);
                Loop(o+V.forward*.1f,V.right*.898f,V.up*.898f,.049f,0x849396,32);
                for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2)
                    CirclePane(p.x+s*1.138f,p.y+t*1.172f,p.z,.049f,lead,rail,8);
                for(int k=0;k<5;k++)B(p.x-.83f,p.y-1.18f+.042f*k,p.z+.021f,.711f,.019f,.036f,lead,rail);
                B(p.x+1.126f,p.y-1.117f,p.z+.016f,.224f,.144f,.04f,terracotta,rail);
            }
        }
        static void FrameHouse(int a){
            int levels=3+a%3;
            HouseBase(3,3.22f,0x888a83,stone);
            Entry(3,a,0,a%3==0?0x879ea3:0xe37924);
            B(.68f,1.63f,.369f,.11f,.46f,.115f,lead,rail);
            B(.68f,1.7f,.438f,.079f,.12f,.05f,0x84deac,glow);
            for(int s=-1;s<=1;s+=2){
                Pane(3.39f*s,1.49f,.16f,3.87f,1.64f,5,1,lead,0x354956);
                B(3*s,levels*1.47f+2.36f,-4.71f,3.682f,levels*2.94f+4.7f,4.18f,0x838788,stone);
                for(int j=0;j<levels+1;j++)B(3*s,3.71f+j*2.94f,-2.561f,2.56f,.35f,.112f,lead,pane);
                Tube(At(s*1.182f,0,.225f),At(s*1.182f,3.19f,.225f),.093f,0xe67520,rail);
            }
            for(int j=0;j<levels;j++)for(int l=0;l<4;l++){
                float x=(l-1.5f)*2.873f,y=4.79f+j*2.94f;
                B(x,y-1.41f,-1.46f,2.834f,.118f,3.98f,lead,rail);
                B(x-1.409f,y,-1.21f,.092f,2.91f,3.32f,lead,rail);
                bool bridge=j==1&&a%5>=1&&a%5<=3&&l==(a>=5?1:2);
                if(bridge){
                    B(x,y,-2.01f,2.674f,2.826f,.189f,lead,rail);
                    B(x,y-.092f,-1.869f,2.333f,2.566f,.157f,0x78848a,rail);
                    for(int s=-1;s<=1;s+=2)B(x+s*.503f,y+.118f,-1.749f,.698f,1.123f,.118f,0x264451,pane);
                    B(x,y,-1.749f,.056f,2.67f,.088f,lead,rail);
                    B(x,y+1.26f,-1.728f,2.211f,.081f,.124f,creamLight,glow);
                }else if((a+2*l+3*j)%9==0){
                    for(int t=-1;t<=1;t+=2)Edge(At(x-1.32f,y-1.37f*t,-2.18f),At(x+1.32f,y+1.37f*t,-2.18f),.12f,terracotta);
                }else Capsule(At(x,y,R(.29f,1.01f)),true,a+3*l+7*j);
            }
            B(0,2.96f,.66f,3.84f,.152f,1.42f,a%2==1?0xdda636:0x7d9497,rail);
        }
    }
}
