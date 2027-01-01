using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Memory(int a){
            int levels=3+a%3;
            HouseBase(0,levels*3.06f,Pick(0xba7653,0xb08163,0xd6b284,0xc08665),a%3==0?wall:brickwork);
            B(0,1.12f,.053f,11.6f,1.24f,.054f,0x659386,wall);
            for(int f=0;f<levels;f++)for(int j=-2;j<=2;j++){
                float x=2.316f*j,y=f*3.06f+1.64f;
                if(f==0&&j==0)continue;
                bool enclosed=f>0&&Abs(j)==1&&(f==1||(a+f+j+7)%4!=0);
                float d=enclosed?.68f:.123f;
                int c=Pick(0xe2d6b3,0x4a756e,0x794535);
                if(enclosed){
                    B(x,y-.44f,.33f,2.19f,1.66f,.66f,0xbfa989,stone);
                    B(x,y+.87f,.357f,2.32f,.155f,.862f,c,rail);
                    for(int s=-1;s<=1;s+=2)B(x+s*1.054f,y,.339f,.06f,1.66f,.66f,pond,pane);
                }
                bool lit=R()<.18f;
                Pane(x,y,d,enclosed?2.097f:1.61f,1.49f,enclosed?4:3,2,c,lit?0xffd187:Pick(0x4e6868,0x27383b,0x575a4c),lit?glow:pane);
                B(x,y-.814f,d,1.923f,.113f,.322f,0xc3af97,stone);
                if(f==0){
                    if((a+j+2)%3!=1)for(int m=-4;m<=4;m++)B(x+m*.182f,y,d+.142f,.017f,1.59f,.021f,lead,rail);
                    B(x,y,d+.146f,1.64f,.028f,.03f,lead,rail);
                    if((j==1||j==-2)&&(a!=1&&a!=7||j>0))GlazePot(At(x,y-.751f,d+.18f),.66f,terracotta,true);
                }else if(enclosed&&R()<.6f){
                    B(x,y+.64f,1.094f,2.19f,.03f,.04f,c,rail);
                    for(int k=-1;k<=1;k+=2)B(x+k*.897f,y+.64f,.846f,.046f,.051f,.513f,c,rail);
                    for(int n=0;n<3;n++){
                        float h=R(.54f,1.03f);
                        int cloth=Pick(0xefce95,0x487488,0xa34a30,0xf3e9ce);
                        float u=x-.64f+n*.63f;
                        V top=At(u,y+.64f,1.09f);
                        V node(float u0,float t)=>top+At(.51f*u0,-h*t+.014f*Sin(u0*19)*t,.027f*Sin(u0*33)+.059f*t*t);
                        for(int m=-5;m<5;m++){
                            float u0=m*.1f;
                            Quad(node(u0,0),node(u0+.1f,0),node(u0+.1f,1),node(u0,1),cloth,fabric);
                            if(n==0)Quad(node(u0,.82f)+V.forward*.004f,node(u0+.1f,.82f)+V.forward*.004f,node(u0+.1f,.856f)+V.forward*.004f,node(u0,.856f)+V.forward*.004f,porcelain,fabric);
                        }
                        for(int s=-1;s<=1;s+=2)B(u+s*.172f,y+.637f,1.123f,.022f,.071f,.033f,0xd39a53,oak);
                    }
                }else if(!enclosed&&R()<.58f){
                    B(x,y-1,.295f,.91f,.478f,.51f,0xddd7b9,rail);
                    CirclePane(x+.172f,y-1,.55f,.186f,0x48514b,rail,14);
                    for(int l=-3;l<=3;l++)B(x+.17f,y-1+l*.047f,.599f,.381f,.012f,.016f,creamLight,rail);
                }
            }
            Entry(0,a,0,0x366053);
            B(0,2.72f,.39f,2.78f,.22f,1.44f,0x928975,stone);
            for(int j=0;j<6;j++){
                float x=1.22f+j%3*.306f,y=.91f+.341f*(j/3);
                B(x,y,.21f,.293f,.326f,.227f,j==4?0x954533:bottle,rail);
                B(x,y+.053f,.331f,.212f,.024f,.023f,lead,rail);
                B(x,y-.06f,.331f,.128f,.048f,.023f,porcelain,wall);
            }
            Tube(At(-5.46f,-.42f,.193f),At(-5.46f,levels*3.06f,.193f),.081f,0x938e75,rail);
            if(a==1||a==7){
                // A shuttered neighbourhood shop with a striped canvas awning.
                B(-3.42f,1.27f,.33f,3.76f,2.6f,.16f,0x815234,oak);
                Pane(-3.42f,1.48f,.445f,3.48f,1.91f,4,2,creamLight,0x3e473c);
                for(int k=0;k<14;k++){
                    float x=-5.24f+k*.28f;
                    int col=k%2==0?0xbc4734:0xffdfac;
                    Box(At(x,2.77f,.69f),V.right*.14f,V.up*.034f,At(0,-.24f,.646f),col,fabric);
                    B(x,2.43f,1.332f,.278f,.233f,.04f,col,fabric);
                }
                for(int k=0;k<16;k++){
                    float x=-4.91f+.193f*k;
                    int drink=Pick(0xca5022,0xf9ac24,0x42694d);
                    float h=k%5==0?1.09f:1.018f;
                    Tube(At(x,.71f,.614f),At(x,.929f,.614f),.062f,drink,rail,12);
                    Tube(At(x,.929f,.614f),At(x,.964f,.614f),.062f,drink,rail,12,.025f);
                    Tube(At(x,.964f,.614f),At(x,h,.614f),.025f,drink,rail,12);
                    Disc(At(x,.843f,.614f),.063f,.062f,k%3==0?0xe9c36a:paper,wall,12);
                    Disc(At(x,h,.614f),.03f,.021f,red,rail,12);
                }
                B(-3.42f,.65f,.57f,3.53f,.136f,.35f,0x987549,oak);
                for(int l=-1;l<=1;l+=2){
                    float u=-3.42f+1.756f*l;
                    Tube(At(u,2.074f,.313f),At(u,2.501f,1.31f),.021f,lead,rail);
                    Tube(At(u,2.96f,.188f),At(u,2.501f,1.31f),.019f,lead,rail);
                }
            }
        }
        static void Sleep(int a){
            int c=Pick(0xffc4be,0xffedca,0xe0d4ff,0xabdfdb);
            float h=a%3==0?7.67f:4.34f;
            HouseBase(1,h,c,wall);
            for(int j=-2;j<=2;j++){
                float x=j*2.28f;
                if(j==0){Entry(1,a,0,0xf7b887);continue;}
                if(h>6)CirclePane(x,5.54f,.066f,.67f,0x65668b,pane);
                if(a%2!=0&&j==1){
                    B(2.734f,2.662f,.082f,1.965f,.388f,.174f,paper,tiles);
                    for(int l=0;l<4;l++)B(2.734f,2.53f+.086f*l,.175f,1.742f,.038f,.066f,0x42647a,rail);
                    continue;
                }
                // A common spring line, with the lower lip clear of the uphill pavement.
                Orbital.Panel(x,1.69f,.111f,1.72f,2.45f,.264f,.83f,porcelain,wall);
                Orbital.Panel(x,1.69f,.249f,1.43f,2.19f,.115f,.705f,j==1?0xffefa5:0x6375a5,j==1?glow:pane);
                B(x,1.69f,.328f,.051f,2.23f,.062f,paper,rail);
                B(x,1.63f,.337f,1.46f,.052f,.071f,paper,rail);
            }
            B(0,3.4f,.37f,11.73f,.266f,1.43f,paper,wall);
            if(a%3!=2)for(int j=0;j<12;j++){
                V p=At(-4+j*.47f,h+.12f+j*.32f,-1);
                B(p.x,p.y,p.z,.47f,.38f,1.78f,0xfff0cb,wall);
                B(p.x-.204f,p.y+.197f,p.z,.057f,.017f,1.762f,0xf39988,rail);
                B(p.x,p.y+.66f,-.12f,.039f,1.19f,.04f,0xe88081,rail);
                if(j>0)Edge(p+At(-.47f,.93f,.88f),p+At(0,1.25f,.88f),.056f,0xe88081);
            }
            if(a%3!=2){
                B(2.66f,h+3.98f,-1,2.51f,.338f,1.97f,0xfff0cb,wall);
                B(2.66f,h+5.72f,-1,2.11f,3.17f,.205f,paper,wall);
                Orbital.Panel(2.66f,h+5.68f,-.879f,1.79f,2.931f,.063f,.143f,0xffefa9,glow);
                Pod(At(2.04f,h+5.47f,-.761f),.094f,.094f,.096f,antique,brass,9);
                BathClock(At(2.66f,h+6.32f,-.851f),.466f,1);
            }
        }
    }
}
