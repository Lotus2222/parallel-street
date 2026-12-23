using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Fontana(Transform root){
            Folder("FO   Vicolo della Fonte",root);
            Platform("FO",sand,stone,-9,0xd7bc92,path);
            Niche();
            for(int side=-1;side<=1;side+=2){
                for(int j=0;j<5;j++){
                    int id=side==1?j:j+5;
                    float z=-8.65f+11.76f*j+(side==1?.48f:0),w=11.55f;
                    float face=id==1?3.73f:id==6?4.06f:R(3.42f,4.36f);
                    int col=Pick(0xd69161,0xcf9a68,0xe3b381,0xce8559,0xe9b889);
                    int shade=Pick(0x426554,0x5f714a,0x355047,0x4c5b50);
                    int floors=id==6||j==4?2:Random.Range(3,5);
                    float h=3.76f*floors;
                    Lot("FO   Stucco "+id,side,z,face);
                    B(0,h*.5f-.62f,-5.04f,w,h+1.24f,10,col,wall);
                    B(0,-.121f,-4.99f,w+.135f,1.525f,10.27f,sand,stone);
                    for(int b=-1;b<=1;b++){
                        if(b==0){
                        if(id!=6)PalazzoDoor(id,0);
                        if(id!=6&&id%3==0){
                            for(int s=-1;s<=1;s+=2){
                                Turn(new V(1.416f*s,-.154f,.419f),ivoryStone,1,12,.229f,0,.198f,.236f,.138f,2.291f,.217f,2.412f,.218f,2.553f);
                                Scroll(At(s*1.431f,2.625f,.46f),.219f,s,ivoryStone);
                            }
                        }
                        continue;
                    }
                        RomanWindow(b*3.47f,1.877f,0,1.334f,1.852f,0,shade,true);
                        if((b==side&&id%3!=1)||id==1&&b<0)GlazePot(new V(b*2.55f,-.072f*side*b*2.55f,.508f),R(.92f,1.528f),0xa35230,true);
                        for(int i=0;i<Mathf.CeilToInt(h/.496f);i++)
                            B(b*5.493f,.235f+.495f*i,-.063f,i%2==0?.718f:.524f,.458f,.417f,ivoryStone,stone);
                    }
                    for(int j0=1;j0<floors;j0++){
                        float level=j0*3.76f;
                        B(0,level-.03f,0,w,.174f,.467f,ivoryStone,stone);
                        for(int b=-1;b<=1;b++){
                            float x=b*3.467f;
                            bool balcony=j0==1&&b==0&&id%3!=0;
                            RomanWindow(x,level+(balcony?1.382f:1.65f),0,1.367f,balcony?2.39f:1.913f,j0==1?1+id%2:0,b==0?0:shade,true);
                            if(balcony){
                                B(x,level+.074f,.58f,2.949f,.223f,1.337f,pale,stone);
                                B(x,level+1.147f,1.145f,2.946f,.093f,.123f,wrought,rail);
                                for(int i=-6;i<=6;i++){
                                    B(x+.227f*i,level+.66f,1.145f,.028f,1,.033f,wrought,rail);
                                    if(i!=6)Scroll(new V(x+.227f*i+.108f,level+.69f,1.145f),.097f,1,wrought,rail);
                                }
                                for(int j1=-1;j1<=1;j1+=2){
                                    float u=x+1.37f*j1;
                                    B(u,level+1.144f,.579f,.068f,.086f,1.18f,wrought,rail);
                                    for(int a=1;a<5;a++)B(u,level+.679f,a*.23f,.029f,.989f,.03f,wrought,rail);
                                }
                                GlazePot(new V(x+.96f,level+.181f,.639f),1,0x954028,true);
                            }
                            if(j0==1&&b==-1&&id%2==1)Vine(x,level+.664f,.447f,1.8f,0xb84435);
                        }
                    }
                    for(int j1=0;j1<3;j1++)B(0,h-.299f+.154f*j1,-4.972f,11.815f+.16f*j1,.141f,10.56f+.294f*j1,ivoryStone,stone);
                    B(0,h+.152f,-4.9f,12.059f,.263f,11.09f,0xa14b32,tiles);
                    for(int i=0;i<34;i++)B(i*.343f-5.67f,h-.45f,.297f,.145f,.246f,.353f,pale,stone);
                    for(int i=-1;i<=1;i+=2)B(i*3.75f,h+.567f,-1.12f,.581f,1.45f,.686f,0x9f644b,brickwork);
                    Tube(new V(5.01f,-.31f,.189f),new V(5.01f,h,.189f),.063f,0x795441,bronze,9);
                    Finish();
                }
            }
            Begin("FO   Salita",0,G(-18.4f),-18.4f);
            B(0,3,-5,28,13,10,0xc68e6c,wall);
            for(int j=0;j<2;j++)for(int i=-3;i<4;i++)RomanWindow(i*3.57f,3.776f*j+3.481f,0,1.445f,2.013f,j+1,0x375649,true);
            B(0,9.5f,-5,29,.459f,11,pale,stone);Finish();
            Begin("FO   Paving and rail");
            for(int s=-1;s<=1;s+=2){
                StreetSide(s,2.171f,-13.99f,51.93f,.06f,.22f,sand,stone);
                for(int k=0;k<3;k++)Spindle(P(4.56f*s,45.85f+k*1.78f),R(3.4f,5.8f),.663f);
                for(int j=0;j<4;j++){
                    float x=s*(2.391f+j*4.78f);
                    B(x,grade+.074f,52,4.73f,.187f,.507f,sand,stone);
                    B(x,grade+.949f,52,4.86f,.134f,.45f,pale,stone);
                    for(int i=-6;i<=6;i++)Baluster(At(x+.346f*i,grade+.151f,52),.763f);
                    B(x+s*2.336f,grade+.567f,52,.498f,1.253f,.67f,ivoryStone,stone);
                    Pod(At(x+s*2.336f,grade+1.441f,52),.278f,.296f,.278f,pale,stone);
                }
            }
            Finish();
            Tree(1001,-3.163f,10.522f,5.349f,-.012f,0x76802f);
            Tree(1002,3.713f,22.91f,4.623f,-.08f,0x618334);
            Tree(1003,-3.866f,33.78f,5.32f,-.09f,0x486c32);
            Giardino(root);
        }
    }
}
