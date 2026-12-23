using UnityEngine;
using V=UnityEngine.Vector3;


public static partial class BuildLane
{
    static partial class Rime
    {
        const float floor=-11.86f;
        static float Bend(float x)=>73.66f+3.71f*Mathf.Sin(x*.064f+.17f)+.051f*x;
        static void Basin(Transform root){
            Folder("RI   Valley beyond the railing",root);
            Begin("RI   Valley floor");
            B(0,floor-.64f,70,570,1.27f,513,0xc6ccd2,snow);
            // Upper embankment, graded all the way down to both returns.
            float lip=G(52);
            B(0,lip-5,16,100,9.92f,72.88f,0x777974,cast);
            for(int s=-1;s<=1;s+=2)Strip(s*8.96f,s*50.06f,-15.2f,52.08f,-.021f,0xe7ebec,snow);
            B(0,lip-.108f,52.31f,100,.259f,.552f,0x76756e,cast);
            B(0,lip+.024f,52.21f,100,.083f,.427f,white,snow);
            for(int i=-10;i<=10;i++){
                float x=4.5f*i;
                B(x,lip-.388f,52.546f,.43f,1.02f,.35f,ash,cast);
                if(i==0){
                    // The low bar runs uninterrupted across the view and the posts
                    // flank the camera. Leave room to see and look down between them.
                    B(0,lip+.109f,52.07f,4.51f,.282f,.42f,0x686962,cast);
                    B(0,lip+.265f,52.07f,4.51f,.066f,.395f,white,snow);
                    for(int s=-1;s<=1;s+=2){
                        B(s*1.99f,lip+.551f,52,.087f,.977f,.11f,steel,iron);
                        Edge(new V(1.97f*s,lip+.349f,52),new V(1.38f*s,lip+.89f,52),.036f,steel);
                    }
                    B(0,lip+.91f,52,4.52f,.078f,.11f,rust,iron);
                    B(0,lip+.97f,52,4.53f,.051f,.112f,white,snow);
                    B(0,lip+.467f,52,4.421f,.044f,.065f,steel,iron);
                }else{
                    B(x,lip+.271f,52.07f,4.47f,.658f,.6f,0x767671,cast);
                    B(x,lip+.654f,52.07f,4.47f,.124f,.64f,white,snow);
                    B(x,lip+.72f,52,.092f,.582f,.075f,steel,iron);
                    B(x,lip+1.02f,52,4.51f,.062f,.078f,steel,iron);
                    B(x,lip+1.072f,52,4.5f,.066f,.08f,white,snow);
                }
                if(i!=0)Drift(new V(x,lip,51.91f),3.17f,R(.19f,.71f),R(.64f,1.88f));
            }
            ValleySnow();
            // Walkway below the parapet. The lower return meets the yard via stairs.
            B(0,-8.66f,54.1f,92,5.54f,3.75f,0x626461,cast);
            B(0,-5.853f,54.1f,92,.12f,3.78f,0xdadfe3,snow);
            for(int i=-16;i<=16;i++){
                float x=i*2.7f;
                if(i==-5){
                    B(x-1.35f,-5.393f,55.838f,.084f,1.02f,.085f,steel,iron);
                    B(x+1.35f,-5.393f,55.838f,.084f,1.02f,.085f,steel,iron);
                    continue;
                }
                B(x,-5.446f,55.838f,.075f,.96f,.085f,steel,iron);
                B(x,-5.014f,55.838f,2.71f,.061f,.079f,0x784434,iron);
                B(x,-4.971f,55.838f,2.7f,.047f,.079f,white,snow);
                B(x,-5.47f,55.838f,2.7f,.041f,.047f,steel,iron);
                if(i%3!=0)for(int j=-3;j<=3;j++){
                    if(j==0)continue;
                    B(x+.358f*j,-5.459f,55.838f,.03f,.864f,.037f,steel,iron);
                }
                B(x,-5.721f,55.838f,.227f,.132f,.237f,ash,cast);
                Drift(new V(x,-5.791f,52.834f),R(1.45f,3.68f),R(.23f,.77f),R(.48f,1.81f));
            }
            for(int i=0;i<34;i++){
                float x=-10.8f+i*.356f,y=-5.81f-(i+1)*.176f;
                B(x,(y+floor)*.5f,57.57f,.357f,y-floor,3.18f,0x818686,cast);
                B(x,y,57.57f,.357f,.071f,3.18f,0xc7ccd1,snow);
                if(i%4==0)B(x,y+.396f,59,.053f,.96f,.057f,steel,iron);
            }
            B(-13.32f,-8.862f,57.57f,4.74f,6.1f,3.19f,ash,cast);
            B(-13.32f,-5.79f,57.57f,4.74f,.077f,3.19f,white,snow);
            Edge(new V(-11,-4.974f,59),new V(1.09f,-10.994f,59),.073f,0x764634);
            B(-13.27f,-4.946f,59,4.72f,.083f,.088f,rust,iron);
            B(-15.63f,-4.946f,57.41f,.089f,.081f,3.23f,rust,iron);
            for(int j=0;j<3;j++)B(-15.60f+1.56f*j,-5.41f,59,.07f,.97f,.07f,steel,iron);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<24;i++){
                    float x=s*R(1,44),z=R(56.4f,59.2f);
                    if(s<0&&x>-15.7f||s>0&&x<7.78f)continue;
                    Drift(new V(x,floor-.03f,z),R(2.7f,6.97f),R(2.62f,5.35f),R(3.07f,6.17f));
                }
            }
            // Snow is pushed into long banks beside a rutted, curving service lane.
            for(int i=-54;i<54;i++){
                float x=i*1.7f;
                V v=new V(x,floor+.015f,Bend(x)),u=new V(x+1.7f,floor+.015f,Bend(x+1.7f));
                Quad(v-V.forward*4,v+V.forward*4,u+V.forward*4,u-V.forward*4,0xb3b6b8,traffic);
            }
            // The little substation is dwarfed by the recessed lights on the works.
            for(int j=0;j<8;j++){
                float x=-10.23f+3.26f*j,z=87.89f;
                B(x,floor+1.74f,z,3.25f,3.96f,8,0x777875,cast);
                B(x,floor+1.46f,z-4.1f,2.88f,2.95f,.27f,0x393d3b,iron);
                int c=Pick(0x735144,0x64574d,0x515960,0x495558,0x53605a);
                for(int s=-1;s<=1;s+=2){
                    B(x+.681f*s,floor+1.36f,z-4.24f,1.328f,2.59f,.17f,c,fluted);
                    B(x+.144f*s,floor+1.1f,z-4.336f,.079f,.371f,.057f,steel,iron);
                }
                B(x,floor+3.24f,z-4.183f,2.74f,.52f,.21f,j==2||j==4?0xedac63:0x262e34,j==2||j==4?lit:glassPane);
                for(int k=-2;k<=2;k++)B(x+.51f*k,floor+3.26f,z-4.325f,.047f,.537f,.127f,steel,iron);
                B(x,floor+3.673f,z,3.26f,.249f,9.18f,0x54585a,iron);
                B(x,floor+3.84f,z,3.26f,.237f,9.23f,white,snow);
                Drift(new V(x+.771f,floor+3.91f,z+2),R(2,4),R(.21f,.59f),1.93f);
                Drift(new V(x+1.62f,floor,83.2f),R(.43f,1.21f),R(.08f,.291f),R(.71f,1.59f));
                if(j==3||j==6){
                    B(x,floor+4.24f,z-1,.903f,1.44f,.92f,0x6a635a,cast);
                    B(x,floor+5,z-1,1.15f,.19f,1.12f,white,snow);
                }
            }
            Finish();
            Yard();
            District();
        }
    }
}
