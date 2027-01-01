using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            const int tugWhite=0xd3d3bf,tugJade=0x224a40,tugRubber=0x1b201e,tugTrim=0x46574e;

            // Waterline is local y=0. Keep this on the ordinary geometry layer
            // so the reservoir's oblique camera sees both hulls and their superstructure.
            static void Ferries(){
                Begin("Gorge - moored river tug",44,level,166,-8);
                LaunchHull(
                    new[]{-9.27f,-8.92f,-8.28f,-7.24f,-5.71f,-3.3f,3.65f,6.32f,7.9f,8.76f,9f},
                    new[]{.085f,.748f,1.413f,1.944f,2.223f,2.34f,2.34f,2.22f,1.955f,1.594f,1.372f},
                    new[]{2.16f,2.091f,1.976f,1.81f,1.567f,1.343f,1.343f,1.396f,1.484f,1.542f,1.546f},tugJade);
                Slab(new V(.545f,1.435f,0),11.337f,.186f,4.096f,0x46554b,steel);
                Slab(new V(.43f,1.991f,0),8.978f,1.023f,3.791f,0x34574c,paint);
                Slab(new V(-.56f,2.323f,0),7.857f,1.677f,3.39f,tugWhite,paint);
                Slab(new V(-.656f,3.197f,0),8.532f,.206f,4.127f,tugTrim,steel);
                Slab(new V(-.656f,3.251f,0),8.62f,.115f,4.17f,tugWhite,paint);
                Slab(new V(-1.042f,3.769f,0),5.882f,1.015f,3.15f,0xc9caba,paint);
                Slab(new V(-1.094f,4.632f,0),5.937f,.926f,3.216f,tugRubber,paneGlass);
                Slab(new V(-1.126f,5.155f,0),6.389f,.201f,3.74f,tugWhite,paint);
                Slab(new V(-1.139f,5.285f,0),6.57f,.083f,3.81f,tugTrim,steel);
                for(int side=-1;side<=1;side+=2){
                    // Narrow lower ports and the long black wheelhouse ribbon.
                    for(int i=0;i<6;i++){
                        V p=new V(-3.944f+i*1.252f,2.765f,1.71f*side);
                        Slab(p,.871f,.522f,.052f,tugTrim,steel);
                        Slab(p+Z*(.036f*side),.763f,.418f,.046f,0x192829,paneGlass);
                    }
                    for(int i=0;i<=7;i++){
                        V p=new V(-4.013f+i*.842f,4.202f,1.63f*side);
                        Slab(p+Y*.425f,i==5?.196f:.084f,.926f,.092f,tugWhite,paint);
                    }
                    Slab(new V(-1.086f,4.157f,1.598f*side),6.057f,.137f,.165f,tugWhite,paint);
                    Slab(new V(1.304f,3.822f,1.59f*side),.091f,1.119f,.112f,tugTrim,steel);
                    for(int i=0;i<=4;i++)
                        Slab(new V(side<0?-4.059f:1.884f,4.613f,-1.585f+.793f*i),.112f,.925f,.087f,tugWhite,paint);
                    LaunchRail(-4.899f,3.442f,3.32f,1.974f*side,8,.677f,tugWhite);
                    LaunchRail(4.951f,7.886f,1.581f,1.844f*side,4,.713f,tugTrim);
                    LaunchRail(-7.357f,-5.269f,1.815f,1.841f*side,3,.566f,tugTrim);
                    Beam(new V(-6.513f,1.719f,1.799f*side),new V(-4.688f,3.254f,1.799f*side),.092f,tugWhite,steel);
                    for(int i=0;i<8;i++){
                        float x=-6.788f+1.888f*i;
                        float z=(i==0?2.11f:i==7?2.285f:2.404f)*side;
                        V p=new V(x,i==0?1.188f:.857f+.085f*(i%3),z);
                        LaunchTyre(p,side,i==0?.427f:.329f);
                    }
                    // Aft towing bitts and the two short mooring springs.
                    V bitt=new V(7.985f,1.471f,1.069f*side);
                    Tube(bitt,bitt+Y*.612f,.122f,tugRubber,steel,8,-1,true);
                    Slab(bitt+Y*.516f,.492f,.118f,.156f,tugRubber,steel);
                    Wire(bitt+Y*.493f,new V(11.62f,1.54f,side*1.33f+.691f),.47f,.044f,0x705c38,10);
                }

                V funnel=new V(3.653f,2.408f,0);
                V stackDir=new V(.267f,2.394f,0);
                Tube(funnel,funnel+stackDir,.53f,0x363e38,steel,13,.415f,true);
                Tube(funnel+stackDir*.579f,funnel+stackDir*.814f,.487f,0x973b2f,paint,13,.446f);
                Tube(funnel+stackDir*.665f,funnel+stackDir*.724f,.495f,0xc2a470,paint,13,.484f);
                Tube(funnel+stackDir,funnel+stackDir+Y*.166f,.453f,tugRubber,steel,13,-1,true);
                Slab(new V(5.544f,1.817f,0),1.622f,.697f,2.673f,0x5c7163,steel);
                Slab(new V(5.537f,2.191f,0),1.759f,.13f,2.765f,0x475444,steel);
                Tube(new V(-6.585f,1.713f,-.63f),new V(-6.585f,1.713f,.63f),.313f,0x73553c,steel,11,-1,true);

                V mast=new V(-1.814f,5.285f,0);
                Tube(mast,mast+Y*2.648f,.082f,tugWhite,steel,7,.038f);
                Slab(mast+Y*1.418f,.09f,.089f,2.325f,tugTrim,steel);
                Slab(mast+Y*1.953f,1.66f,.141f,.144f,tugWhite,paint);
                for(int s=-1;s<=1;s+=2){
                    Beam(mast+Y*1.07f,mast+X*(s*1.528f),.043f,tugTrim);
                    Beam(mast+Y*2.288f,mast+Y*1.418f+Z*(s*1.026f),.026f,tugTrim);
                }
                Tube(mast+X*2.655f,mast+X*2.822f+Y*2.241f,.027f,pipe,steel,6);
                Tube(mast+X*1.973f,mast+X*2.056f+Y*1.51f,.031f,pipe,steel,6);
                V signal=mast+X*2.773f+Y*1.99f;
                Quad(signal,signal+X*.485f-Y*.114f+Z*.141f,signal+X*.492f-Y*.56f+Z*.137f,signal-Y*.45f,0xa13b28,1044);

                // A low, skewed open lighter, tied astern and slightly to port.
                LaunchHull(new[]{10.74f,11.056f,11.93f,19.23f,20.75f,21.424f},
                    new[]{1.285f,1.841f,2.123f,2.123f,1.677f,1.136f},
                    new[]{1.114f,1.088f,.93f,.931f,1.042f,1.117f},0x3e5044,.691f);
                Slab(new V(15.981f,1.022f,.691f),8.863f,.208f,3.351f,0x302e26,steel);
                for(int s=-1;s<=1;s+=2){
                    float z=.691f+s*1.773f;
                    Slab(new V(15.962f,1.177f,z),8.868f,.512f,.139f,0x6e4d3b,steel);
                    Slab(new V(15.963f,1.463f,z),9.033f,.081f,.186f,0x806451,steel);
                    for(int i=0;i<8;i++)Slab(new V(11.67f+i*1.23f,1.154f,z+s*.087f),.079f,.603f,.107f,0x3a4940,steel);
                    for(int i=0;i<3;i++)LaunchTyre(new V(12.325f+3.425f*i,.68f,.691f+s*2.214f),s,.283f);
                    V tie=new V(11.62f,1.009f,s*1.33f+.691f);
                    Tube(tie,tie+Y*.584f,.104f,tugTrim,steel,8,-1,true);
                }
                for(int s=-1;s<=1;s+=2)Slab(new V(15.982f+4.358f*s,1.178f,.691f),.148f,.506f,3.554f,0x714b34,steel);
                Finish(false);
            }

            // Longitudinal stations. Only the upper strakes flare out, so the dark
            // antifouling stripe crosses the mirror plane even where the bow lifts.
            static void LaunchHull(float[] x,float[] half,float[] sheer,int green,float offset=0){
                V Hull(int i,int s,int j){
                    float r=j==0?.794f:j<3?.918f:j==3?.993f:1;
                    float y=j==0?-.71f:j==1?.072f:j==2?.263f:j==3?sheer[i]-.127f:sheer[i];
                    float inset=i==0?.372f:i==x.Length-1?-.179f:0;
                    return new V(x[i]+(1-r)*inset*4.37f,y,offset+half[i]*s*r);
                }
                for(int i=0;i<x.Length-1;i++){
                    for(int j=0;j<4;j++){
                        int c=j==0?0x372f27:j==1?0x7c4331:j==2?green:0x1e2f2c;
                        Quad(Hull(i,-1,j),Hull(i,-1,j+1),Hull(i+1,-1,j+1),Hull(i+1,-1,j),c,steel);
                        Quad(Hull(i,1,j),Hull(i+1,1,j),Hull(i+1,1,j+1),Hull(i,1,j+1),c,steel);
                    }
                    Quad(Hull(i,-1,4),Hull(i,1,4),Hull(i+1,1,4),Hull(i+1,-1,4),0x5b5949,steel);
                }
                int n=x.Length-1;
                for(int j=0;j<4;j++){
                    int c=j==0?0x372f27:j==1?0x7c4331:green;
                    Quad(Hull(0,-1,j),Hull(0,1,j),Hull(0,1,j+1),Hull(0,-1,j+1),c,steel);
                    Quad(Hull(n,-1,j),Hull(n,-1,j+1),Hull(n,1,j+1),Hull(n,1,j),c,steel);
                }
            }
            static void LaunchRail(float a,float b,float y,float z,int count,float h,int c){
                for(int i=0;i<=count;i++)
                    Slab(new V(Lerp(a,b,i/(float)count),y+h*.5f-.059f,z),.042f,h+.129f,.046f,c,steel);
                for(int i=1;i<=2;i++)
                    Slab(new V((a+b)*.5f,y+h*i*.5f,z),b-a+.054f,.037f,.046f,c,steel);
            }
            static void LaunchTyre(V centre,int side,float r){
                Ring(centre,X*r,Y*r,r*.323f,tugRubber,steel,11);
                for(int s=-1;s<=1;s+=2)
                    Beam(centre+X*(s*r*.694f)+Y*r*.766f,centre-Z*(side*.201f)+X*(s*r*1.127f)+Y*(r+.247f),.043f,tugTrim);
            }
        }
    }
}
