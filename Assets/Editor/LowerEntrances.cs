using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    // In the local frames of the five-storey end blocks. A covered entrance
    // occupies the full bay of the last floor instead of sharing its window.
    static void LowerPortals(float w,float top){
        const float y=courtLevel;
        B(0,y+.387f,0,w+.18f,.977f,11.86f,0x655f68,microdistrict);
        B(0,y+.039f,0,w+3.34f,.15f,17.95f,0x868184,flagstone);
        for(int sign=-1;sign<=1;sign+=2){
            float x=sign*(w*.5f-5.115f);
            B(x,y+1.53f,-6.22f,2.96f,3.03f,.803f,0x4b4957,microdistrict);
            B(x,y+1.45f,-6.65f,1.862f,2.45f,.135f,0x2d4447,microdistrict);
            B(x+.477f,y+1.693f,-6.735f,.638f,1.284f,.093f,0xeca253,lighted);
            B(x-.447f,y+1.693f,-6.735f,.577f,1.285f,.093f,0xc57549,lighted);
            B(x,y+2.454f,-6.79f,1.75f,.185f,.176f,0xffcf79,luminous);
            B(x,y+3.04f,-6.91f,4.39f,.292f,2.631f,sign==1?0x9b817a:0xa29b95,retainingStone);
            for(int i=0;i<3;i++)B(x,y+.149f+.075f*i,-8.06f+i*.29f,3.94f,.149f,1.57f,0xb1a590,flagstone);
            B(x-1.635f,y+1.518f,-7.883f,.194f,2.96f,.19f,0x777370,microdistrict);
            float side=sign*(w*.5f+.074f);
            Tube(new V(side,y+.26f,-4.678f),new V(side,top,-4.678f),.143f,0x766269,microdistrict,8);
            for(int j=0;j<3;j++){
                float z=-3.62f+j*3.53f;
                B(side,y+.494f,z,.14f,.388f,1.52f,0x342e3b,microdistrict);
                B(side,y+.694f,z,.267f,.098f,1.682f,0x978884,microdistrict);
            }
            for(float a=top-3.18f;a>y+1;a-=2.998f)
                B(side,a,0,.055f,.037f,11.6f,0x927a7d,microdistrict);
        }
    }

    // Local heights relative to the cinema. Its threshold is 4.09m above
    // the paving. The two intermediate landings run through both flights.
    static void CinemaApproach(){
        const float baseY=courtLevel-.5f, plaza=baseY+.156f, lobby=-11.913f;
        const float rise=(lobby-plaza)/24;
        B(0,plaza-.151f,-18.84f,50.6f,.302f,15.12f,0xa59b96,flagstone);
        B(0,(lobby+baseY)*.5f-.218f,-13.478f,46.41f,lobby-baseY-.406f,3.031f,0x676372,retainingStone);
        B(0,lobby-.011f,-14.124f,46.92f,.057f,1.84f,0xbab1ab,flagstone);
        // Wide centre flight, side parapets and a single oxidised handrail.
        float nose=-15.035f;
        for(int i=0;i<24;i++){
            float run=i==7||i==15?1.69f:.332f;
            float y=lobby-i*rise;
            B(0,(y+baseY)*.5f,nose-run*.5f,17.94f,y-baseY,run+.014f,0xb6a89e,flagstone);
            for(int s=-1;s<=1;s+=2){
                B(s*9.23f,(y+baseY)*.5f+.232f,nose-run*.5f,.574f,y-baseY+.464f,run+.014f,0x817878,retainingStone);
                B(s*9.23f,y+.53f,nose-run*.5f,.617f,.134f,run+.014f,0xb7a99c,flagstone);
            }
            V a=new V(0,y+.941f,nose);
            V b=new V(0,y+.941f-rise,nose-run);
            Tube(a,b,.055f,0x785244,metal,7);
            if(i%3==0||i==23)Tube(a,a-V.up*.951f,.043f,0x483d4a,metal,6);
            nose-=run;
        }
        // Recessed doors, transom panes, a thin awning and fluorescent strip.
        B(0,-9.616f,-14.11f,15.68f,.225f,1.92f,0x756a72,retainingStone);
        B(0,-9.698f,-15.08f,14.87f,.095f,.086f,0xffd79b,lighted);
        for(int j=-2;j<=2;j++){
            float x=j*2.606f;
            B(x,-10.804f,-13.834f,2.435f,2.219f,.272f,0x413d4a,microdistrict);
            for(int s=-1;s<=1;s+=2){
                B(x+s*.557f,-10.712f,-14.003f,.931f,1.759f,.105f,j==-2?0xb86c42:0xffbc68,lighted);
                B(x+s*.132f,-10.941f,-14.079f,.064f,.601f,.092f,0x594352,microdistrict);
            }
        }
        for(int s=-1;s<=1;s+=2){
            // Long low box beds and a small shelter projecting from each wing.
            float x=s*16.31f;
            B(x,plaza+.498f,-17.41f,11.24f,.996f,4.744f,0x847b76,retainingStone);
            B(x,plaza+1.026f,-17.41f,11.58f,.174f,4.98f,0xb8a18d,flagstone);
            B(x,plaza+1.109f,-17.41f,10.97f,.122f,4.47f,0x586344,turf);
            B(x,plaza+3.13f,-15.36f,9.33f,.18f,1.091f,0x968481,retainingStone);
            if(s<0){
                B(x,plaza+2.124f,-15.418f,8.922f,1.973f,.29f,0x343843,metal);
                for(int m=-2;m<=2;m++){
                    float u=x+1.69f*m;
                    B(u,plaza+2.13f,-15.61f,1.602f,1.796f,.109f,0xecdab7,indoor);
                    PrintFace(new V(u,plaza+2.13f,-15.68f),V.back,1.48f,1.712f,m%2==0?1:2,true);
                }
            }else{
                B(x,plaza+2.14f,-15.436f,8.37f,2.014f,.296f,0x6a4b36,metal);
                PrintFace(new V(x,plaza+2.14f,-15.61f),V.back,7.98f,1.924f,14,true);
            }
            for(int i=0;i<8;i++){
                float u=x-4.46f+1.248f*i;
                Bush(new V(u,plaza+1.25f,-18.79f),new V(.962f,i%3==0?.69f:.473f,.71f),
                    i%2==0?0x486448:0x797d3e,37,1.91f);
            }
            for(int j=0;j<2;j++){
                float u=s*(9.25f+j*12.49f);
                float y=j==0?lobby:plaza;
                float z=j==0?-15.37f:-21.11f;
                Tube(new V(u,y,z),new V(u,y+2.536f,z),.076f,0x4c4950,metal,8);
                Tube(new V(u,y+2.42f,z),new V(u,y+3.008f,z),.163f,0xffcb7b,luminous,12,.36f,true);
                B(u,y+3.026f,z,.754f,.099f,.722f,0x584b53,metal);
            }
            Bench(x+s,plaza,-20.652f);
        }
    }
}
