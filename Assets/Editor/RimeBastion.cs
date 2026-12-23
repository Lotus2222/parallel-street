using UnityEngine;
using V=UnityEngine.Vector3;


public static partial class BuildLane
{
    static partial class Rime
    {
        // Local -Z faces the valley. The long axis turns away from the street,
        // so that the depth of a web and the light slit behind it read separately.
        static void Bastion(Transform root){
            Folder("RI   The far works",root);
            Begin("RI   North abutment",-3,-14,155,-19);
            const float span=13.2f;
            // Basement and narrow inhabited gallery are continuous below the blades.
            B(0,1,8,164,12,42,0x585c5e,cast);
            B(-5,6.75f,-7,146,1.44f,15,0x999b97,cast);
            B(0,9,2,144,5,19,0x242a2c,cast);
            for(int i=-53;i<=53;i++){
                float x=i*1.29f;
                B(x,9,-8.44f,.21f,3.4f,2.36f,0x666664,cast);
                if(R()<.31f)B(x+.62f,9.34f,-7.66f,.94f,R(.87f,1.7f),.15f,Pick(0xd59351,0xffca7f,0xc19469),lit);
            }
            B(0,11.3f,-5,142,1.69f,13,0xa4a29c,cast);
            B(-3,12.16f,-5.1f,146,.22f,13,0xffffff,snow);
            // A staggered section, with shadow gaps and vertical vents. Nothing is
            // scaled from a house window here. Each of the eight bays is a small hall.
            float[] roof={58,64,62,55,58,51,47,41,34};
            for(int i=0;i<roof.Length;i++){
                float x=(i-4)*span,top=roof[i],bay=top-12;
                int c=Pick(0x979c99,0x93958f,0x858a87,0xaba99f);
                B(x,top*.5f+1.4f,13,span-.26f,top-2.8f,22,0x4d5356,cast);
                B(x,top-.7f,10,span-.32f,1.6f,21.3f,0x80827e,cast);
                B(x,top+.163f,10,span-.32f,.18f,21.3f,0xe4e8ec,snow);
                // Snow collects on the service gantry and on the top of each return.
                B(x,top+.494f,1.13f,span-.49f,.438f,1.624f,0x3a4043,iron);
                B(x,top+.771f,1.13f,span-.442f,.18f,1.653f,0xdce1e2,snow);
                for(int k=-3;k<=3;k++)
                    B(x+k*1.659f,top+1.282f,.404f,.115f,1.124f,.096f,0x464848,iron);
                B(x,top+1.79f,.407f,10.146f,.114f,.099f,0x474c4b,iron);
                if(i==2||i==5||i==8){
                    Tube(new V(x,top,3.4f),new V(x,top+6.8f,3.4f),.133f,0x484b50,iron,8,.069f,true);
                    B(x,top+6.834f,3.4f,.397f,.353f,.398f,0xe84c32,lit);
                }
                for(float y=16;y<top-2;y+=6.341f){
                    B(x,y,-1.527f,9.194f,.438f,.839f,0x414749,iron);
                    B(x,y+.249f,-1.679f,9.204f,.063f,.571f,0xc3cbce,snow);
                }
                // Recesses sunk between the shear walls, with deeper slots within.
                B(x,12+bay*.48f,1,span-.21f,bay*.96f,2.4f,0x161c20,cast);
                for(int j=0;j<6;j++){
                    float u=x+(j-2.5f)*1.42f;
                    B(u,12+bay*.48f,-.7f,.46f,bay*.96f,1.69f,j%2==1?0x353a39:0x454849,fluted);
                    if(j==3||j==4){
                        for(int t=0;t<3;t++){
                            if(R()>.59f)B(u+.72f,15.65f+4.3f*t,-.33f,.59f,1.28f,.16f,0xc28a53,lit);
                        }
                    }
                }
                // An offset, rising buttress. Its west cheek leans inwards in plan.
                float a=x-6.6f;
                float reach=20.6f+.182f*bay;
                float cap=top+1.4f;
                B(a,(cap+6)*.5f,6,3.86f,cap-6,22,0x888983,cast);
                B(a-.5f,top*.5f,1.15f,1.82f,top,11.8f,0xaeb0a8,cast);
                B(a,3.6f,-10,5.44f,8.75f,reach*1.4f,0x777775,cast);
                B(a,8.06f,-10,5.63f,.24f,reach*1.4f,0xd3d9da,snow);
                V foot=new V(a,7.95f,-reach);
                V head=new V(a,cap-1.03f,-4.97f);
                V heel=new V(a,7.96f,-4.93f);
                V f=V.right*2.49f,g=V.right*1.92f;
                Quad(foot-f,foot+f,head+g,head-g,c,cast);
                Face(foot-f,head-g,heel-f,0x535654,cast);
                Face(foot+f,heel+f,head+g,0x303536,cast);
                // Recessed pour joint and a wind-loaded lip on one side of the slope.
                Edge(foot-f*.89f,head-g*.89f,.147f,0x4b4a45,cast,.19f);
                Edge(foot+f*.93f,head+g*.93f,.19f,0xc9cccb,snow,.18f);
                B(a,cap+.04f,6,3.92f,.14f,22,0xd1d3d4,snow);
                if(i==0||i==2||i==5||i==7){
                    for(int j=0;j<3;j++)B(x-2+j*2,top+.96f,6,1,1.96f,2,0x383d3e,cast);
                }
            }
            void Shaft(float x,float z,float w,float top,bool deep){
                B(x,top*.5f,z,w,top,23,deep?0x999893:0x686d6c,cast);
                B(x+w*.389f,top*.5f,z-12,w*.226f,top-1,.99f,0x262c30,cast);
                B(x+w*.47f,top*.5f,z-12.4f,w*.103f,top+1.08f,1.34f,0x8d908b,cast);
                for(float y=12;y<top-1;y+=3.67f){
                    B(x+w*.341f,y,z-12.2f,w*.124f,.71f,.92f,0x626565,cast);
                    if(R()<.23f)B(x+w*.344f,y+1,z-12.48f,.49f,.76f,.14f,0xffb362,lit);
                }
                for(int j=0;j<10;j++)B(x-w*.5f-.17f,top*.5f,z+2*j-9,1.32f,top-.4f,.46f,0x5f6567,fluted);
                B(x-w*.117f,top+.21f,z,w*.85f,.42f,23.5f,0x93948b,cast);
                if(deep){
                    B(x-2,top+1,z+1,5,2.5f,10,0x484f51,cast);
                    Tube(new V(x-3,top+1,z),new V(x-3,top+7,z),.165f,0x444341);
                    B(x-3,top+7,z,.32f,.48f,.32f,0xff4524,lit);
                }
            }
            Shaft(-64.8f,-4,12.27f,65,true);
            Shaft(-41,16,16,76,true);
            Shaft(-12.6f,19,9,65,false);
            Shaft(20,13,11,57,false);
            Shaft(62.4f,4,9.73f,43,true);
            B(-53,57.8f,5,26,4.21f,7,0x717570,cast);
            // Extensions die into the slopes to either side of the principal wall.
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<5;j++){
                    float u=(77+12*j)*s,v=25-3*j;
                    B(u,v*.5f,15,11.87f,v,21,0x636866,cast);
                    B(u,v+.15f,15,12.05f,.33f,21.4f,0xb9bcb8,snow);
                    B(u-4,v*.52f,1,2,v,11,0x96958f,cast);
                }
            }
            Finish(false);
        }
    }
}
