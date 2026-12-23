using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static partial class SteamTown
    {
        static void Canal(){
            float level=Walk.LockLevel;
            Begin("CH still water");
            group.gameObject.layer=29;
            B(0,level-.046f,63,188,.092f,24,0x265457,water);
            Finish(false);
            Begin("CH lower quay");
            B(0,-8.471f,49,156,9.401f,6.56f,0x544331,stock);
            B(0,level-.937f,53.51f,158,3.344f,3.133f,0x744731,stock);
            B(0,level+.779f,53.68f,158,.262f,3.03f,0x77634e,ashlar);
            B(0,level-.904f,83.41f,169,3.729f,25.85f,0x733f2b,stock);
            B(0,level+1.041f,81.556f,169,.297f,22.44f,0x927153,ashlar);
            for(int i=-12;i<=12;i++){
                float x=i*4.31f;
                B(x,level+.307f,70.35f,.52f,1.882f,.478f,0x4d4542,ashlar);
                Tube(new V(x,level+1.13f,70.878f),new V(x,level+1.709f,70.878f),.176f,soot,cast,12,.109f);
                Tube(new V(x,level+1.67f,70.878f),new V(x,level+1.817f,70.878f),.231f,soot,cast,12,-1,true);
                if(i%3!=0)Wire(new V(x,level+1.628f,70.878f),new V(x+4.31f,level+1.628f,70.878f),.361f,.034f,soot,16);
                B(x+.81f,level-.43f,55.086f,.345f,3.22f,.37f,0x4d3928,wood);
                B(x+.81f,level+.927f,55.092f,.382f,.14f,.396f,0x977353,cast);
            }
            for(int s=-1;s<=1;s+=2){
                float x=4.3f*s;
                B(x,level+3.676f,52.427f,.69f,6.18f,.849f,0x5b422f,ashlar);
                Arch(x*1.91f,level+2.467f,52.821f,2.114f,.763f,.317f,0x795333,15);
                Fan(x*1.91f,level+2.467f,52.381f,2.105f,0x1e2527,soot,false);
                B(x*1.91f,level+1.676f,52.389f,4.2f,1.59f,.126f,0x29201a);
                for(int j=0;j<10;j++)B(x*1.91f-1.8f+.404f*j,level+1.718f,52.512f,.056f,1.64f,.054f,soot,cast);
            }
            // Service stair under the iron rail and two lines of dressed coping.
            for(int j=0;j<31;j++){
                float x=3.8f+j*.297f,y=-3.815f-.181f*j;
                B(x,y-.108f,53.39f,.302f,.217f,1.96f,0x897158,ashlar);
                B(x,(y-9.97f)*.5f,53.37f,.301f,y+9.74f,1.867f,0x763d29,stock);
                if(j%3==0)B(x,y+.458f,54.29f,.059f,1.01f,.065f,soot,cast);
            }
            Edge(new V(3.8f,-2.893f,54.29f),new V(12.71f,-8.323f,54.29f),.072f,soot);
            for(int j=-2;j<3;j++){
                V p=new V(j*10.71f-2.921f,level+1.149f,71.671f);
                Tube(p,p+V.up*3.833f,.107f,green,cast,10,.066f);
                Lantern(p+V.up*4.113f,1.463f);
                int stack=j==0?2:j==1?0:j==-1?5:1;
                for(int i=0;i<stack;i++){
                    V a=p+new V((j==0?-1.48f:1.16f)+(i%3)*.961f,i>=3?.871f:0,1.221f);
                    B(a.x,a.y+.45f,a.z,.918f,.89f,.977f,0x774628,wood);
                    for(int s=-1;s<=1;s+=2)B(a.x+s*.334f,a.y+.45f,a.z,.059f,.928f,1.001f,0x483932,cast);
                    Edge(a+new V(-.329f,.086f,-.511f),a+new V(.329f,.82f,-.511f),.078f,0xb58450,wood);
                }
            }
            Finish();
            Landing();
            NarrowBoat(-3.9f,57.35f,0x2b504f,true);
            NarrowBoat(14.9f,67.8f,0x692e1e,false);
            NarrowBoat(-22.01f,67.5f,0x3b4450,false);
        }
        static void Landing(){
            // The copper rotunda sits on an arcaded water intake. Curved steps and
            // a gallery soften the transition from the drum to the rectangular wharf.
            const float cx=-19.89f,cz=88.96f;
            Begin("CH intake drum");
            for(int j=0;j<3;j++){
                V at=new V(cx,-2.097f-j*.193f,cz);
                Tube(at,at+V.up*.218f,j==1?8.984f:8.733f,j==1?0x634734:0x8b6646,ashlar,48,-1,true);
            }
            for(int j=0;j<4;j++){
                V p=new V(cx,-9.451f+.143f*j,cz);
                Tube(p,p+V.up*.185f,8.953f-j*.279f,0x756042,ashlar,46,-1,true);
            }
            foreach(int height in new[]{0,1}){
                V p=new V(cx,-1.914f+height*.95f,cz);
                Loop(p,V.right*8.671f,V.forward*8.671f,.069f,green,54);
            }
            for(int i=0;i<78;i++){
                float a=i*.068f;
                B(cx+8.677f*Mathf.Sin(a),-1.409f,cz-8.677f*Mathf.Cos(a),.052f,1,.059f,soot,cast);
            }
            Finish();
            for(int i=-2;i<=4;i++){
                float angle=i*25f,r=angle*Mathf.Deg2Rad;
                Begin("CH arch "+i,cx+7.163f*Mathf.Sin(r),-8.873f,cz-7.163f*Mathf.Cos(r),180-angle);
                B(0,2.131f,.008f,2.341f,4.527f,.194f,i%3==0?green:0x232c30,wood);
                Fan(0,4.327f,.087f,1.182f,i%2==0?glow:0x57362b,soot,i%2==0);
                Arch(0,4.33f,.36f,1.17f,.43f,.224f,stone,11);
                for(int s=-1;s<=1;s+=2){
                    B(1.437f*s,3.066f,.119f,.298f,6.216f,.422f,0x825034,works);
                    B(1.436f*s,4.316f,.131f,.494f,.326f,.582f,stone,ashlar);
                }
                if(i%3==0){
                    for(int q=-5;q<=5;q++)B(q*.214f,2.167f,.132f,.199f,4.317f,.11f,0x613c2b,wood);
                    Edge(new V(-1.142f,.12f,.207f),new V(1.142f,4.21f,.207f),.173f,soot);
                    Edge(new V(-1.142f,4.21f,.213f),new V(1.142f,.12f,.213f),.173f,soot);
                }else{
                    B(0,2.537f,.126f,2.158f,3.402f,.123f,i%2==0?0xc47b37:0x45515c,i%2==0?lit:glass);
                    for(int q=-2;q<=2;q++)B(q*.409f,2.516f,.236f,.063f,3.482f,.096f,soot,cast);
                    for(int q=-1;q<=1;q++)B(0,2.516f+q*.917f,.242f,2.208f,.088f,.097f,soot,cast);
                }
                Finish();
            }
            Begin("CH iron derrick",-10.21f,-9.41f,74.65f,15);
            B(0,.337f,0,2.28f,.738f,2.166f,0x70563d,ashlar);
            Tube(V.up*.72f,V.up*5.581f,.394f,green,cast,12,.171f,true);
            for(int j=0;j<3;j++)Collar(V.up*(.925f+1.911f*j),V.up,.333f);
            V top=new V(2.735f,4.354f,-.1f);
            Edge(V.up*1.762f,top,.233f,green,cast);
            Edge(V.up*5.335f,top,.099f,soot,cast);
            Loop(top,V.right*.245f,V.up*.245f,.048f,gold);
            Tube(top+V.right*.247f,top+V.right*.247f-V.up*2.988f,.024f,soot);
            B(top.x+.247f,1.322f,top.z,.211f,.411f,.15f,old,brass);
            for(int j=0;j<6;j++){
                V p=new V(-2.187f-.472f*(j%3),0,1.12f+(j/3)*.917f);
                Tube(p,p+V.up*1.164f,.346f,old,wood,12,-1,true);
                for(int k=0;k<3;k++)Tube(p+V.up*(.171f+k*.396f),p+V.up*(.249f+k*.396f),.374f,soot,cast,12);
            }
            Finish();
        }
        static void NarrowBoat(float x,float z,int hue,bool detail){
            Begin("CH lighter "+Mathf.RoundToInt(z*10),x,Walk.LockLevel,z,detail?-2.55f:4.14f);
            V Hull(int j,int side,float y){
                float t=j*.1f;
                float r=1.201f*(1-Mathf.Pow(Mathf.Abs(t),5))*(1+y*.068f);
                return new V(t*6.311f,y+.23f*Mathf.Pow(t,4),side*r);
            }
            for(int i=-10;i<10;i++){
                Quad(Hull(i,-1,.632f),Hull(i,1,.632f),Hull(i+1,1,.632f),Hull(i+1,-1,.632f),0x76543a,wood);
                foreach(int s in new[]{-1,1}){
                    Quad(Hull(i,s,-.461f),Hull(i,s,.677f),Hull(i+1,s,.677f),Hull(i+1,s,-.461f),hue,cast);
                    Edge(Hull(i,s,.671f),Hull(i+1,s,.671f),.079f,0xc1843a,brass);
                }
            }
            B(-.481f,1.273f,0,7.97f,1.406f,1.911f,hue,wood);
            B(-.482f,1.966f,0,8.218f,.163f,2.143f,0x84533c,cast);
            for(int j=-3;j<=2;j++){
                B(j*1.18f,1.415f,-.963f,.783f,.716f,.112f,0x6f4c2d,wood);
                B(j*1.18f,1.415f,-1.027f,.646f,.613f,.069f,j%3==0?glow:0x4a4e4a,j%3==0?lit:glass);
                B(j*1.18f,1.415f,-1.076f,.031f,.617f,.066f,soot,cast);
            }
            for(int i=0;i<3;i++){
                B(1.76f-i*1.335f,2.081f,0,.92f,.137f,1.17f,old,wood);
                B(1.76f-i*1.335f,2.168f,0,.781f,.05f,1.043f,0x5c6d7a,glass);
            }
            Tube(new V(-3.448f,1.92f,.42f),new V(-3.448f,2.935f,.42f),.152f,soot,cast,12);
            B(-3.448f,2.958f,.416f,.541f,.122f,.521f,old,cast);
            Loop(new V(4.35f,.779f,.05f),V.right*.42f,V.forward*.415f,.063f,0xae8043);
            for(int j=-1;j<=1;j+=2){
                Wire(new V(j*5.29f,.836f,detail?-.44f:.44f),new V(j*5.86f,1.027f,detail?-2.72f:3.719f),.325f,.038f,0x957043);
                Loop(new V(j*4.042f,.519f,-1.17f),V.right*.274f,V.up*.26f,.074f,soot,18);
            }
            Finish();
        }
        static void Pump(){
            // The large window lights the moving wheel from behind.
            Begin("CH hydraulic hall");
            B(10.07f,-4.09f,83.94f,26.52f,11.73f,11.78f,0x8d4224,stock);
            B(10.07f,1.84f,83.75f,27.084f,.584f,12.95f,stone,ashlar);
            B(10.07f,-8.998f,76.66f,26.6f,.88f,3.509f,0x754d35,ashlar);
            for(int j=0;j<7;j++){
                float x=-1.204f+j*3.726f;
                B(x,-3.712f,77.992f,3.113f,9.017f,.192f,j%3==0?0xb26434:0xe19043,lit);
                B(x-1.85f,-3.606f,77.783f,.56f,10.57f,.893f,red,stock);
                for(int i=-2;i<=2;i++)B(x+.743f*i,-3.709f,77.819f,.099f,9.138f,.168f,soot,cast);
                for(int i=-4;i<=4;i++)B(x,-3.716f+i*1.07f,77.801f,3.237f,.126f,.148f,soot,cast);
            }
            // Curved glazed roof with standing seams, iron ribs and a lantern vent.
            V Vault(float x,float t)=>new V(x,2.124f+4.631f*Mathf.Sin(t),83.82f-6.327f*Mathf.Cos(t));
            for(int i=0;i<20;i++){
                float a=i*Mathf.PI/20,b=a+Mathf.PI/20;
                V p=Vault(-3.68f,a),q=Vault(23.81f,a),r=Vault(23.81f,b),s=Vault(-3.68f,b);
                Quad(p,q,r,s,i%6==0?0xdf9252:0x506365,i%6==0?lit:glass);
                Edge(p,q,.151f,green,cast);
                Face(p,s,new V(-3.68f,2.124f,83.82f),0x794434,stock);
                Face(q,r,new V(23.81f,2.124f,83.82f),0x794434,stock);
                for(int j=0;j<=14;j++)Edge(Vault(-3.681f+1.963f*j,a),Vault(-3.681f+1.963f*j,b),.143f,soot);
            }
            B(10,6.786f,83.92f,24.398f,1.33f,2.764f,0x84603a,copper);
            B(10,7.53f,83.92f,24.852f,.289f,3.257f,green,cast);
            for(int j=0;j<8;j++)B(-.75f+j*3.094f,6.926f,82.49f,2.617f,.642f,.128f,0xffb050,lit);
            // Guide and cylinder opposite the crank. The slider actually disappears inside the guide.
            Tube(new V(13.94f,-3.752f,74.231f),new V(19.096f,-3.752f,74.231f),1.081f,0x39564d,copper,24,-1,true);
            Collar(new V(14.373f,-3.752f,74.231f),V.right,1.04f);
            Collar(new V(18.672f,-3.752f,74.231f),V.right,1.04f);
            for(int s=-1;s<=1;s+=2){
                B(15.896f+s*1.894f,-6.832f,74.3f,.75f,4.758f,1.819f,soot,cast);
                Edge(new V(3.559f+s*2.131f,-8.875f,75.324f),new V(3.559f,-3.78f,75.324f),.59f,green,cast);
            }
            Tube(new V(3.559f,-3.75f,74.57f),new V(3.559f,-3.75f,77.953f),.449f,soot,cast,18);
            Tube(new V(17.39f,-3.89f,74.14f),new V(17.39f,1.024f,74.14f),.323f,old,copper,14);
            Bend(new V(17.39f,1.024f,75.37f),V.back*1.23f,V.up*1.23f,.323f,old);
            Tube(new V(17.39f,2.254f,75.37f),new V(17.39f,2.254f,80),.323f,old,copper,14);
            Finish();
            Begin("CH flywheel",3.559f,-3.752f,74.6f);
            for(int j=0;j<12;j++){
                float t=j*Mathf.PI/6;
                V r=new V(Mathf.Sin(t),Mathf.Cos(t),0),b=new V(r.y,-r.x,0);
                Edge(V.zero,r*4.584f,.203f,green,cast,.227f);
                Edge(r*3.55f,r*4.413f+b*.49f,.114f,green,cast);
                Edge(r*3.55f,r*4.413f-b*.49f,.114f,green,cast);
                Tube(r*4.626f-V.forward*.244f,r*4.626f-V.forward*.308f,.092f,gold,brass,8,-1,true);
            }
            Loop(V.zero,V.right*4.621f,V.up*4.621f,.264f,soot,64);
            Loop(-V.forward*.248f,V.right*4.615f,V.up*4.615f,.057f,gold,64);
            Tube(V.back*.259f,V.forward*.312f,.723f,old,copper,24,-1,true);
            Tube(V.right*1.85f,V.right*1.85f-V.forward*.54f,.363f,soot,cast,16,-1,true);
            drive.wheel=group;Finish();
            Begin("CH conrod");
            B(3.36f,0,0,6.72f,.326f,.246f,0xba8145,brass);
            B(3.36f,0,-.134f,5.822f,.113f,.062f,0x57361e,cast);
            for(int i=0;i<=1;i++)Tube(new V(6.72f*i,0,-.228f),new V(6.72f*i,0,.184f),.362f,gold,brass,16,-1,true);
            drive.rod=group;Finish();
            Begin("CH piston");
            Tube(V.zero,V.right*6.55f,.182f,0xa6a798,cast,12);
            B(0,0,0,.69f,.826f,.469f,green,cast);
            drive.slide=group;Finish();
        }
    }
}
