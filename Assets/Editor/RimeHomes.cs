using UnityEngine;
using V=UnityEngine.Vector3;


public static partial class BuildLane
{
    static partial class Rime
    {
        static void Buildings(Transform root){
            Folder("RI   Stairwell lights",root);
            // Centre of an entrance is kept between two side bays. The infill and
            // railings vary independently of the structural frame.
            Flat(1,1,4.29f,11.19f,3.94f,4,0,0xb1aea3);
            Flat(2,-1,2.10f,11.65f,4.11f,5,1,0x96958e);
            Flat(3,-1,14.72f,10.78f,4.53f,3,2,0xb2afa7);
            Flat(4,1,17.3f,11.77f,5.12f,6,3,0x8d8983);
            Flat(5,-1,26.98f,11.12f,3.84f,6,3,0x999890);
            Flat(6,1,31.08f,10.31f,3.78f,3,2,0xb7b3a7);
            Flat(7,-1,36.43f,7.45f,5.73f,4,0,0xbcb6aa);
            Flat(8,1,40.64f,8.22f,5.64f,4,1,0x959894);
            Flat(9,-1,-9.85f,10.81f,3.89f,3,2,0xb2b1a8);
            Flat(10,1,-7.83f,11.22f,4.68f,6,3,0x8c8d8e);
            Begin("RI   Upper landing");
            // Finish the party walls in the gaps, then open up the last ten metres.
            for(int s=-1;s<=1;s+=2){
                B(s*8.17f,-1.44f,14,2.18f,9.26f,61,0x696863,cast);
                B(s*8.17f,3.23f,14,2.26f,.17f,61,white,snow);
                for(int i=0;i<12;i++){
                    float z=-12.1f+5*i;
                    B(s*7.08f,G(z)+.56f,z,.37f,5.4f,1.97f,0x655d54,fluted);
                }
            }
            B(0,.95f,-19,25,7,8,0x8f908b,cast);
            B(0,4.48f,-19,25.3f,.18f,8.1f,white,snow);
            for(int j=-3;j<=3;j++)Pane(j*2.72f,3.59f,-14.98f,1.68f,.87f,j==0||j==3,steel);
            Finish();
            Block(80,-1,-42,-4,10,11,0xb6b2a9,174);
            Block(81,20,-32,-5,6,7,0x8a8c85,158);
            Block(82,-24,-35,-5,7,8,0x8b8883,209);
        }
        
        static void Pane(float x,float y,float z,float w,float hgt,bool warm,int trim,int lights=2){
            B(x,y,z+.055f,w+.12f,hgt+.14f,.122f,0x272d2f,iron);
            B(x,y,z+.11f,w,hgt,.052f,trim,iron);
            for(int j=0;j<lights;j++){
                float u=x-w*.5f+w*(j+.5f)/lights;
                bool glow=warm&&(j==0||R()<.79f);
                int c=glow?Pick(0xf1b772,0xffcc89,0xd39a5c,0xf1c699):Pick(0x3b4952,0x293137,0x4e595c,0x364047);
                B(u,y,z+.14f,w/lights-.082f,hgt-.111f,.026f,c,glow?lit:glassPane);
                if(hgt>1.07f&&(j==0||lights>2))B(u,y+hgt*.19f,z+.17f,w/lights-.02f,.044f,.036f,trim,iron);
            }
            B(x,y-hgt*.5f-.064f,z+.127f,w+.24f,.064f,.357f,0x696862,iron);
            B(x,y-hgt*.5f-.013f,z+.226f,w+.24f,.051f,.17f,white,snow);
        }
        
        static void Balcony(float x,float y,float w,int kind,int color){
            B(x,y,.69f,w+.14f,.232f,1.55f,0x82847e,cast);
            B(x,y+.137f,.71f,w+.12f,.079f,1.51f,white,snow);
            foreach(int s in new[]{-1,1}){
                float u=x+s*w*.478f;
                B(u,y+.6f,1.417f,.062f,1.08f,.073f,color,iron);
                B(u,y+.533f,.81f,.108f,.932f,1.157f,kind==1?0x696e70:0x9b9a92,cast);
                B(u,y+1.017f,.82f,.144f,.061f,1.17f,white,snow);
            }
            if(kind==0||kind==3){
                B(x,y+.574f,1.377f,w,.829f,.156f,kind==0?0xa5a39e:0x6d7371,kind==0?cast:fluted);
                B(x,y+1,1.383f,w,.059f,.172f,white,snow);
                B(x,y+1.1f,1.38f,.044f,.18f,.047f,color,iron);
            }else{
                B(x,y+.235f,1.428f,w,.055f,.053f,color,iron);
                for(int j=0;j<=14;j++){
                    float t=x+(j/14f-.5f)*w*.932f;
                    B(t,y+.716f,1.43f,.022f,.877f,.033f,color,iron);
                    if(kind==1&&j%2==1)B(t,y+.667f,1.43f,.118f,.784f,.043f,color,iron);
                }
                if(kind==2){
                    B(x+w*.198f,y+.664f,1.443f,w*.52f,.743f,.036f,Pick(0x7f7563,0x576664,0x8e8980),fluted);
                    B(x,y+.957f,1.43f,w,.032f,.044f,color,iron);
                }
            }
            B(x,y+1.18f,1.428f,w+.14f,.071f,.092f,color,iron);
            B(x,y+1.222f,1.43f,w+.137f,.044f,.097f,white,snow);
        }
        
        static void Flat(int id,int side,float z,float w,float face,int floors,int type,int color){
            Begin("RI   Landing "+id,side*face,G(z),z,-90*side);
            const float level=2.94f;
            float top=floors*level+.58f,bay=w/3;
            int frame=Pick(0x454b49,0x5f6056,0x958e7e,0x5c625e);
            B(0,top*.5f-.66f,-5.54f,w,top+1.32f,11.06f,color,cast);
            B(0,-.39f,-5.4f,w+.112f,1.79f,11.04f,0x626462,cast);
            B(0,top-.07f,-5.27f,w+.33f,.4f,11.97f,ash,cast);
            B(0,top+.212f,-5.27f,w+.338f,.184f,11.99f,white,snow);
            B(w*.106f,top+.67f,-1.87f,2.1f,1.47f,2.9f,0x72726d,cast);
            B(w*.106f,top+1.427f,-1.87f,2.2f,.157f,3.04f,white,snow);
            for(int j=0;j<floors;j++){
                float y=j*level;
                for(int b=-1;b<=1;b++){
                    if(j==0&&b==0)continue;
                    float x=b*bay;
                    bool balcony=b!=0&&j>0&&(type==0?b==1:type==1?b==-1:type==2?j==1:b==(id==4?1:-1));
                    if(b==0){
                        B(0,y+1.48f,.104f,bay*.65f,level-.012f,.256f,0x505258,fluted);
                        Pane(0,y+1.28f,.236f,type==1?.58f:bay*.453f,1.87f,R()<.37f,steel,type==1?1:2);
                    }else{
                        Pane(x,y+1.614f,.018f,bay*.626f,1.397f,(id==2&&j==0&&b==-1)||R()<.21f,frame,j%3==1?3:2);
                        if(balcony)Balcony(x,y+.1f,bay*.9f,(id+j*j+j/2)%4,Pick(steel,0x773f31,0x516462));
                        else if(type==1||type==3){
                            B(x,y+.746f,.15f,bay*.871f,.187f,.48f,0x696a68,cast);
                            B(x,y+.847f,.287f,bay*.872f,.068f,.217f,white,snow);
                        }
                    }
                }
                if(j>0){
                    B(0,y-.116f,.113f,w,.243f,.34f,Tone(color,.81f),cast);
                    B(0,y+.035f,.199f,w,.066f,.19f,white,snow);
                }
                for(int s=-1;s<=1;s+=2){
                    // The gable is mostly blind, with one offset row of kitchen windows.
                    for(int k=0;k<2;k++){
                        float back=-2.09f-1.74f*k;
                        B(s*w*.5f,y+1.458f,back,.084f,1.62f,1.112f,steel,iron);
                        bool glow=R()<.164f;
                        B(s*(w*.5f+.057f),y+1.458f,back,.059f,1.46f,.945f,glow?0xffc479:0x363c40,glow?lit:glassPane);
                        B(s*(w*.5f+.114f),y+1.46f,back,.058f,1.5f,.049f,frame,iron);
                        B(s*(w*.5f+.086f),y+.68f,back,.288f,.095f,1.21f,white,snow);
                    }
                }
            }
            for(int s=-1;s<=1;s+=2){
                float u=s*bay*.43f;
                if(type==1||type==3){
                    B(u,top*.5f,.422f,.412f,top,1.062f,0x8b8a83,cast);
                    // Downward kick at the base repeats the distant structural section.
                    Edge(new V(u,3.74f,.74f),new V(u,-.57f,1.87f),.431f,0x888880,cast,.53f);
                    B(u,.02f,1.58f,.76f,1.21f,1.26f,ash,cast);
                }else B(u,top*.5f,.16f,.271f,top,.602f,0x95948c,fluted);
                B(s*(w*.5f-.13f),top*.5f,.224f,.313f,top,.599f,Tone(color,.943f),cast);
            }
            if(id==2){
                // District heating intake behind a steel grille.
                B(0,1.59f,.16f,2.36f,2.21f,.337f,0x24272b,iron);
                for(int j=0;j<18;j++)B(0,.61f+j*.115f,.389f,2.31f,.051f,.159f,0x565b59,iron);
                for(int j=-1;j<=1;j++)B(j*1.11f,1.59f,.413f,.051f,2.11f,.124f,steel,iron);
            }else Entrance(id,type);
            if(type==1||type==3){
                for(int s=-1;s<=1;s+=2)Hit(s*bay*.43f,.52f,1.37f,.79f,2.38f,1.716f);
            }
            if(face<4.2f&&id!=2)Hit(0,.171f,.64f,2.62f,1.29f,1.35f);
            float down=w*.5f-.54f;
            Tube(new V(down,.12f,.236f),new V(down,top,.236f),.077f,ash,iron,10);
            for(float h=.8f;h<top;h+=level)B(down,h,.131f,.2f,.045f,.39f,steel,iron);
            Tube(new V(down,.43f,.236f),new V(down,.244f,.534f),.086f,steel,iron,9);
            Finish();
        }
    }
}
