using UnityEngine;
using V=UnityEngine.Vector3;


public static partial class BuildLane
{
    static partial class Rime
    {
        static void Entrance(int id,int type){
            int paint=id==1?0x794432:Pick(0x4c5757,0x444f4a,0x714334,0x555553);
            B(0,1.37f,.088f,2.471f,2.75f,.29f,0x353a3a,iron);
            B(.015f,1.276f,.255f,1.28f,2.268f,.13f,paint,iron);
            B(0,1.311f,.315f,1.107f,2.047f,.042f,Tone(paint,.76f),iron);
            B(0,.427f,.35f,1.064f,.217f,.028f,0x746b5d,iron);
            B(0,1.81f,.355f,.88f,.702f,.06f,steel,iron);
            bool on=id==1||id==3||id==5||id==8;
            B(0,1.82f,.395f,.768f,.576f,.03f,on?0xf8b46a:0x405061,on?lit:glassPane);
            for(int j=-1;j<=1;j++)B(j*.197f,1.815f,.427f,.017f,.69f,.025f,steel,iron);
            B(-.39f,1.227f,.406f,.038f,.33f,.057f,0xaba293,iron);
            B(-.39f,1.373f,.373f,.042f,.044f,.143f,steel,iron);
            B(-.39f,1.073f,.373f,.042f,.044f,.143f,steel,iron);
            for(int s=-1;s<=1;s+=2){
                B(s*.863f,1.28f,.231f,.317f,2.254f,.072f,on?0xd19553:0x565e60,on?lit:glassPane);
                for(int i=0;i<6;i++)B(s*.865f,.28f+i*.36f,.298f,.338f,.036f,.055f,steel,iron);
                B(s*1.19f,1.148f,.397f,.332f,3.19f,.843f,0x989891,cast);
            }
            B(0,.018f,.616f,2.273f,.289f,1.28f,0x6e706d,cast);
            if(id!=1)B(0,-.261f,.843f,2.48f,.566f,1.646f,ash,cast);
            // Flat concrete hood with an amber bulkhead fitting and a wind lip.
            float d=id==1?1.062f:type==2?1.67f:1.28f;
            B(0,2.694f,d*.5f,3.29f,.274f,d,0x817e74,cast);
            B(0,2.87f,d*.5f,3.34f,.106f,d+.046f,white,snow);
            B(0,2.531f,.597f,.471f,.111f,.247f,steel,iron);
            B(0,2.466f,.604f,.416f,.117f,.221f,on?0xffcf84:0x9fa5a0,on?bulb:glassPane);
            // An older pressed-steel intercom.
            B(-1.173f,1.42f,.876f,.198f,.331f,.148f,0x363832,iron);
            for(int j=0;j<4;j++)B(-1.17f,1.537f-.017f*j,.951f,.116f,.007f,.014f,0x999a93,iron);
            for(int j=0;j<3;j++)for(int t=0;t<4;t++)B(-1.212f+.036f*j,1.437f-.037f*t,.953f,.026f,.024f,.013f,0xb4b1ab,iron);
            if(id==1){
                B(1.22f,1.91f,.842f,.681f,.579f,.08f,0x26343b,iron);
                B(1.22f,2.21f,.846f,.706f,.045f,.118f,white,snow);
                void Mark(float x,float y,float u,float v){
                    Edge(new V(1.22f-x,1.91f+y,.895f),new V(1.22f-u,1.91f+v,.895f),.048f,0xebe9d3,iron,.012f);
                }
                Mark(-.234f,.084f,-.139f,.17f);Mark(-.145f,.18f,-.145f,-.18f);
                Mark(.148f,.171f,.006f,-.058f);Mark(.006f,-.059f,.222f,-.059f);
                Mark(.154f,.18f,.154f,-.179f);
                // Somebody left a red, square-bladed snow shovel beside the box.
                V foot=new V(-1.744f,.27f,.75f),top=new V(-1.545f,1.429f,.293f);
                Tube(foot,top,.024f,0x906941,bark);
                Edge(foot-new V(0,.147f,-.094f),foot+new V(.021f,.154f,-.066f),.437f,0x953b25,iron,.047f);
                B(foot.x,foot.y-.134f,foot.z+.097f,.44f,.026f,.054f,0x5d5952,iron);
                for(int s=-1;s<=1;s+=2)Tube(top,top+new V(.105f*s,.13f,-.043f),.013f,steel);
                B(top.x,top.y+.142f,top.z-.043f,.26f,.039f,.042f,0x8b3922,iron);
            }else if(type!=1){
                for(int j=0;j<3;j++){
                    B(1.19f,1.13f+j*.232f,.958f,.389f,.221f,.197f,Tone(paint,1.12f),iron);
                    B(1.19f,1.178f+j*.232f,1.059f,.274f,.024f,.032f,steel,iron);
                }
            }
        }
    }
}
