using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        const int pvGlass=233,roofGlass=234,spillway=235;
        static bool ExchangeBay(int a,int side)=>a==6&&side<0||a==2&&side>0||a==8&&side>0;
        static void KitchenGarden(int a){
            // The tank is piped from the fascia. Keep the level gauge clear of the valve.
            V gauge=At(-5.14f,1.209f,1.245f);
            Orbital.Panel(gauge.x,gauge.y,gauge.z,.382f,.36f,.087f,.04f,bottle,rail,.014f);
            PrintFace(gauge+V.forward*.049f,V.forward,.34f,.325f,14);
            Disc(At(-5.14f,1.661f,.711f),.543f,.083f,bottle,rail);
            if(a==1||a==4||a==9){
                // Light timber brise-soleil under the vegetable boxes.
                float x=a==4?-3.17f:3.17f;
                for(int j=-1;j<=1;j++){
                    V v=At(x+j*1.328f,2.677f,1.414f);
                    Edge(v,At(v.x,2.921f,.146f),.1f,bottle,rail);
                    Edge(v,At(v.x,2.197f,.366f),.042f,bottle,rail);
                }
                for(int j=0;j<9;j++)
                    B(x,2.959f-j*.027f,.245f+j*.144f,3.29f,.067f,.096f,0xc9924d,oak);
            }
            for(int s=-1;s<=1;s+=2){
                if(!ExchangeBay(a,s))continue;
                float x=s*3.243f;
                bool seeds=a==6;
                int fabric=seeds?0xea9a31:a==2?0xc7502e:0x257a65;
                // The counter is below the sliding sash. Its feet reach the low end of the slope.
                B(x,.331f,.614f,2.699f,1.222f,.89f,bottle,oak);
                B(x,.968f,.684f,2.817f,.102f,1.239f,0x996433,oak);
                for(int u=-1;u<=1;u+=2){
                    float front=x+u*1.338f;
                    Tube(At(front,.82f,.541f),At(front,2.856f,.541f),.048f,bottle,rail);
                    Edge(At(front,1.946f,.544f),At(front,2.486f,1.708f),.055f,bottle,rail);
                    Edge(At(front,2.878f,.171f),At(front,2.486f,1.708f),.073f,0x724821,oak);
                }
                for(int j=-5;j<=5;j++){
                    int color=Abs(j)==4?porcelain:fabric;
                    V m=At(x+j*.278f,2.745f,.95f);
                    Box(m,V.right*.139f,At(0,.024f,.006f),At(0,-.199f,.797f),color,wall);
                    B(m.x,2.445f,1.744f,.278f,.221f,.035f,color,wall);
                }
                B(x,2.337f,1.747f,3.072f,.045f,.056f,porcelain,rail);
                if(seeds){
                    // Swapped seed envelopes, a potting shelf and a projecting two-sided sign.
                    float cx=x+.72f;
                    B(cx,1.982f,.328f,.997f,.719f,.455f,bottle,rail);
                    for(int shelf=0;shelf<3;shelf++){
                        float y=1.648f+.224f*shelf;
                        B(cx,y,.548f,1.042f,.052f,.421f,0xd49d59,oak);
                        for(int k=-3;k<=3;k++){
                            float xx=cx+k*.134f;
                            B(xx,y+.111f,.624f,.12f,.177f,.102f,porcelain,wall);
                            B(xx,y+.149f,.681f,.116f,.052f,.014f,
                                k%3==0?fabric:shelf%2==0?bottle:terracotta,wall);
                        }
                    }
                    float u=x+1.103f;
                    Edge(At(u,2.909f,.139f),At(u,2.909f,2.478f),.059f,bottle,rail);
                    for(int i=-1;i<=1;i+=2)
                        Tube(At(u,2.78f,2.128f+i*.197f),At(u,2.917f,2.128f+i*.197f),.014f,antique,brass);
                    B(u,2.343f,2.128f,.103f,.866f,.56f,bottle,rail);
                    for(int i=-1;i<=1;i+=2)PrintFace(At(u+i*.058f,2.343f,2.128f),V.right*i,.511f,.802f,12);
                    for(int j=0;j<2;j++){
                        float bx=x-.891f+.731f*j;
                        B(bx,1.123f,1.004f,.693f,.215f,.463f,0xbd793b,oak);
                        for(int k=-2;k<=2;k++){
                            var pack=At(bx+.121f*k,1.249f+R(0,.046f),1.11f);
                            B(pack.x,pack.y,pack.z,.11f,.197f,.077f,porcelain,wall);
                            B(pack.x,pack.y+.046f,pack.z+.042f,.105f,.048f,.011f,
                                Pick(fabric,bottle,terracotta),wall);
                        }
                    }
                    for(int i=0;i<3;i++)GlazePot(At(x+.131f+i*.423f,1.019f,1.02f),R(.41f,.82f),i==2?bottle:terracotta,false);
                }else{
                    B(x,2.082f,.608f,2.427f,.641f,.089f,bottle,rail);
                    PrintFace(At(x,2.082f,.663f),V.forward,2.342f,.595f,13);
                    for(int j=-1;j<=1;j++){
                        float bx=x+.846f*j;
                        B(bx,1.094f,.863f,.806f,.164f,.724f,0xc48d4d,oak);
                        for(int h=0;h<2;h++)for(int r=-1;r<=1;r+=2)
                            B(bx,1.153f+.095f*h,.863f+r*.353f,.802f,.068f,.037f,0xe2b366,oak);
                        for(int k=-2;k<=2;k++)for(int t=-1;t<=1;t++)
                            Pod(At(bx+k*.147f,1.242f+R(0,.077f),.86f+t*.192f),.079f,.087f,.087f,
                                Tone(j==1?0xf1982b:j==0?0xb3c83d:0xe14b29,R(.8f,1.13f)),leaf,7);
                    }
                }
            }
        }
    }
}
