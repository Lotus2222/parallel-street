using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Conservatory(int a){
            int n=a%2==0?2:3;
            // Fascia gutter feeds a tank, then an irrigation line under the planter.
            float roof=n*3.15f+1.424f;
            Tube(At(-5.761f,roof,2.203f),At(5.761f,roof,2.203f),.073f,bottle,rail);
            Tube(At(-5.19f,roof,2.197f),At(-5.19f,roof-.41f,.43f),.078f,bottle,rail);
            Tube(At(-5.19f,roof-.41f,.43f),At(-5.19f,1.69f,.43f),.078f,bottle,rail);
            for(int s=-1;s<=1;s+=2){
                V top=At(s*1.178f,2.345f,1.66f);
                Tube(At(s*1.178f,1.93f,.162f),top,.048f,0x926238,oak);
                Tube(top,top+V.up*.246f,.049f,0x926238,oak);
                B(s*1.178f,2.251f,.137f,.104f,.721f,.284f,bottle,rail);
            }
            for(int j=1;j<=n;j++){
                float y=3.15f*j;
                B(0,y-.113f,1.578f,10.124f,.102f,.124f,0x346452,rail);
                for(int k=-2;k<=2;k++){
                    float x=k*1.963f;
                    B(x,y+.58f,1.469f,1.96f,.063f,.221f,0xd09655,oak);
                    for(int u=-1;u<=1;u+=2){
                        V p=At(x+u*.834f,y+.323f,1.514f);
                        B(p.x,p.y,p.z,.085f,.522f,.055f,0x457b66,rail);
                        CirclePane(p.x,p.y+.112f,p.z+.029f,.024f,porcelain,brass,8);
                    }
                }
                for(int k=-4;k<=4;k++){
                    V p=At(k*1.211f,y+.223f,1.331f);
                    Tube(p,p+V.up*.843f,.033f,bottle,rail);
                }
                Tube(At(-4.886f,y+1.066f,1.331f),At(4.886f,y+1.066f,1.331f),.041f,bottle,rail);
            }
            if(a%3!=0){
                // Sliding lattice reveals the home rather than closing every bay.
                for(int s=-1;s<=1;s+=2){
                    if(ExchangeBay(a,s))continue;
                    float c=s*3.566f;
                    B(c,.978f,.618f,2.012f,.139f,1.031f,0xb27642,oak);
                    for(int j=-1;j<=1;j+=2)
                        B(c+j*.796f,.288f,.734f,.119f,1.319f,.131f,bottle,rail);
                    for(int j=-2;j<=2;j++){
                        V v=At(c+j*.364f,1.061f,.73f);
                        Disc(v+V.up*.137f,.161f,.291f,j==1?0x44848e:terracotta,tiles,12);
                        Bush(v+V.up*.427f,At(.179f,R(.15f,.41f),.217f),j%2==0?0x558452:0x7c9322,69,.86f);
                    }
                }
            }
            KitchenGarden(a);
            V valve=At(-5.09f,.71f,1.347f);
            Tube(valve-V.forward*.29f,valve,.036f,bottle,rail);
            Loop(valve,V.right*.138f,V.up*.138f,.023f,terracotta,18);
            for(int k=0;k<3;k++){
                float t=k*PI/3;
                V d=At(.139f*Cos(t),.139f*Sin(t),0);
                Tube(valve-d,valve+d,.014f,antique,rail,7);
            }
            WallLamp(At(1.039f,1.979f,.344f),bottle,false);
            B(1.039f,1.979f,.089f,.148f,.336f,.224f,bottle,rail);
        }
        static void Forager(int a){
            int brown=0x4f2e18;
            float h=a%3==0?5.94f:3.18f;
            // Crooked timber frame, overlapping butt ends and individual split shingles.
            for(int s=-1;s<=1;s+=2){
                float u=s*1.339f;
                B(u,1.287f,.211f,.169f,3.072f,.29f,brown,oak);
                Span(At(u,2.08f,.187f),At(2.36f*s,3.104f,.187f),.144f,.22f,brown,oak);
                B(s*3.199f,3.038f,.239f,4.712f,.194f,.26f,brown,oak);
                for(int j=0;j<14;j++){
                    float x=(j+.5f)*.407f;
                    V t=At(s*x,h+3.329f-.545f*x,1.29f+R(0,.147f));
                    Box(t,At(s*.201f,-.11f,0),At(s*.021f,.054f,0),V.forward*.36f,Pick(0x6c4926,0x7c5937,0x56391d),oak);
                }
                float v=s*3.486f;
                for(int k=0;k<8;k++){
                    float t=k*tau/8;
                    V dir=At(Cos(t),Sin(t),0);
                    Tube(At(v,1.66f,.323f)+dir*.401f,At(v,1.66f,.323f)+dir*.952f,.028f,brown,oak);
                }
                Loop(At(v,1.66f,.349f),V.right*.41f,V.up*.41f,.043f,brown,22);
                B(v,1.66f,.327f,.078f,1.902f,.093f,brown,oak);
                B(v,1.66f,.327f,1.904f,.084f,.093f,brown,oak);
                if((a+s)%3!=1){
                    V arm=At(u,2.497f,.937f);
                    Tube(arm-V.forward*.74f,arm,.046f,brown,oak);
                    Tube(arm,arm-V.up*.284f,.013f,lead,rail);
                    WallLamp(arm-V.up*.5f,0x523c26,true);
                }
                for(int k=0;k<4;k++){
                    V p=At(s*R(1.282f,4.53f),0,R(.84f,1.342f));
                    p.y=Pad(p.x);
                    Pod(p,R(.133f,.391f),.148f,.211f,0x6f6e48,stone,8);
                }
            }
            Loop(At(0,h+1.184f,.224f),V.right*.513f,V.up*.513f,.036f,antique,24);
            for(int j=0;j<4;j++){
                V r=At(.714f*Cos(j*PI/4),.714f*Sin(j*PI/4),0);
                Tube(At(0,h+1.184f,.214f)-r,At(0,h+1.184f,.214f)+r,.031f,brown,oak);
            }
            B(4.31f,h+3.058f,-1.05f,1.166f,.172f,1.149f,brown,stone);
            for(int j=-1;j<=1;j+=2){
                V p=At(4.31f+j*.233f,h+3.42f,-1.05f);
                Disc(p,.203f,.679f,terracotta,brickwork,11);
                Disc(p+V.up*.331f,.231f,.12f,0x693a21,stone,11);
            }
        }
    }
}
