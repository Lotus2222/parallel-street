using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    // Under the same viewpoint the three neighbourhoods meet the drop
    // differently. The shared physical stop is part of Hill anchors.
    static void Overlook(Transform root,int world){
        Folder("Overlook",root);
        Begin("Valley rail-"+world,0,G(52),52);
        if(world==1){
            B(0,-.77f,0,15.9f,2.11f,.376f,0xbfb6a5,brick);
            B(0,.296f,0,15.9f,.103f,.447f,0xd6ceba);
            for(int i=-4;i<=4;i++){
                int tint=i==-2?0x507676:0x6b8788;
                Rail(i*1.75f,.35f,0,1.674f,.785f,tint,.135f);
                B(i*1.75f+.874f,.736f,0,.092f,.876f,.12f,tint,metal);
                B(i*1.75f+.874f,.381f,0,.144f,.095f,.161f,dark,metal);
            }
            B(0,1.172f,0,15.86f,.067f,.102f,0x7f5e46);
        }else if(world==2){
            B(0,-.78f,0,16.2f,2.68f,.369f,ash,form);
            B(0,.58f,0,16.24f,.103f,.437f,pale,cast);
            for(int i=-4;i<=4;i++){
                float x=i*1.8f;
                B(x,.724f,.013f,.166f,.697f,.322f,ash,cast);
                B(x,1.043f,0,.075f,.271f,.077f,steel,metal);
                B(x,.664f,-.12f,.24f,.063f,.146f,steel,metal);
            }
            for(int i=0;i<3;i++)Tube(new V(-8,.73f+i*.119f,0),new V(8,.73f+i*.119f,0),.024f,steel);
            Tube(new V(-8,1.141f,0),new V(8,1.141f,0),.044f,0xac4a2a,metal,12);
        }else{
            // A section replaced in plain stock. Remnants of earlier paint
            // show through the roundels on the older sections.
            B(0,-.867f,0,16.25f,2.206f,.355f,0xb0a7a1,brick);
            B(0,.232f,0,16.3f,.078f,.42f,0xcec0af);
            const int blue=0x518e91;
            for(int i=-5;i<=5;i++){
                float x=i*1.51f;
                int col=i==-2?0x545b68:i==3?0x789b9d:blue;
                for(int sign=-1;sign<=1;sign+=2){
                    float p=x+.752f*sign;
                    B(p,.68f,0,.057f,.824f,.075f,col,worn);
                    B(p,.343f,0,.098f,.137f,.099f,0x564443,worn);
                    B(p,1.104f,0,.092f,.04f,.105f,0xa6aca6,worn);
                }
                if(i==-2){Rail(x,.25f,0,1.45f,.852f,col,.17f);continue;}
                B(x,.358f,0,1.48f,.042f,.054f,col,worn);
                B(x,.991f,0,1.48f,.028f,.049f,col,worn);
                B(x,1.071f,0,1.528f,.051f,.082f,0x8ca4a0,worn);
                for(int j=-1;j<=1;j++){
                    V c=new V(x+.477f*j,.68f,-.012f);
                    Loop(c,V.right*.213f,V.up*.215f,.017f,i==0?0xd2b875:col,20);
                    B(c.x,.678f,.008f,.028f,.653f,.036f,col,worn);
                    B(c.x-.236f,.678f,.008f,.022f,.638f,.034f,col,worn);
                    if(i==0&&j==0)Loop(c,V.right*.128f,V.up*.12f,.015f,0x9b6642);
                }
            }
        }
        Finish();
    }

    static void ScreenRail(float x,float y,float z,float width,float height,int color,bool blades){
        int panels=Mathf.CeilToInt(width/1.04f);
        for(int j=0;j<=panels;j++){
            float a=x-width*.5f+width*j/panels;
            B(a,y+height*.5f,z,.053f,height,.08f,color,metal);
            B(a,y+.067f,z,.083f,.078f,.12f,0x414a4b);
        }
        if(blades){
            for(int j=0;j<6;j++)
                B(x,y+.139f+j*.133f,z,width,.081f,.06f,color,metal);
        }else{
            for(int j=0;j<panels;j++)
                B(x-width*.5f+width*(j+.5f)/panels,y+height*.46f,z,width/panels-.075f,height*.76f,.041f,
                    j==1?0x839493:0x91a19b,glass);
        }
        B(x,y+height,z,width+.05f,.061f,.096f,color,metal);
    }
}
