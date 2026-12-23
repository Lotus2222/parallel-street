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
            CinemaBills(x,plaza+2.138f,s==1);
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
    // The east case has the programme. Three different cut-paper prints
    // occupy the west one, large enough to read as shapes from the ridge.
    static void CinemaBills(float x,float y,bool programme){
        const float z=-15.421f;
        void Dot(float a,float b,float radius,int color){
            var p=new V(x+a,y+b,z);
            Tube(p,p-V.forward*.021f,radius,color,lighted,20,-1,true);
        }
        B(x,y,z+.306f,8.23f,1.939f,.354f,0x423c50,metal);
        if(programme){
            B(x,y,z+.087f,7.94f,1.686f,.118f,0x5c3c4a,lighted);
            Dot(-2.73f,0,.623f,0xf48348);
            for(int j=0;j<6;j++){
                float a=j*Mathf.PI/3;
                Edge(new V(x-2.73f,y,z-.06f),new V(x-2.73f+.55f*Mathf.Cos(a),y+.55f*Mathf.Sin(a),z-.06f),
                    .101f,0xffdc91,lighted);
            }
            for(int j=0;j<4;j++){
                float v=y+.512f-j*.342f;
                float w=j==1?2.98f:j==2?3.92f:3.5f;
                B(x-1.375f+w*.5f,v,z,w,.127f,.078f,0xefaa76,lighted);
                B(x+3.282f,v,z,.645f,.168f,.078f,j==2?0x9d5d4b:0xffcc76,lighted);
            }
        }else{
            for(int i=-1;i<=1;i++){
                float u=x+2.495f*i;
                B(u,y,z+.086f,1.772f,1.773f,.138f,i==0?0x386273:i==1?0xb94c3c:0xf39d55,lighted);
            }
            Dot(-2.193f,.256f,.392f,0xb23832);
            Face(new V(x-3.32f,y-.46f,z-.057f),new V(x-2.76f,y+.34f,z-.057f),
                 new V(x-1.64f,y-.46f,z-.057f),0x47384d,lighted);
            Dot(.15f,.058f,.517f,0xffbc69);
            Edge(new V(x-.758f,y-.338f,z-.113f),new V(x+.797f,y+.548f,z-.113f),.096f,0xffdfac,lighted);
            Face(new V(x+1.68f,y-.446f,z),new V(x+3.216f,y-.446f,z),
                 new V(x+2.83f,y+.715f,z),0xffce89,lighted);
            Dot(2.062f,.382f,.191f,0x49334a);
            for(int i=-1;i<=1;i++)B(x+i*2.495f,y-.654f,z,1.35f,.097f,.087f,0xf6d39c,lighted);
        }
    }
}
