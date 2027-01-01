using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Bharata {
        static void Courts(){
            StillLife(-1,2.7f,1);StillLife(1,11.63f,2);StillLife(-1,29.36f,3);
            Begin("BA Lakshmi mandapa",6.86f,G(22.68f),22.68f,-90);
            Block(new V(0,-.591f,.252f),12.486f,2.34f,6.59f,caramel,granite);
            Block(new V(0,.622f,.241f),12.775f,.187f,6.74f,0xe6b77e,granite,.042f);
            Block(new V(0,2.389f,-1.031f),12.022f,4.498f,1.5f,honey,sandstone);
            for(int j=-3;j<=3;j++){
                if(j==0)continue;
                V q=new V(1.942f*j,.711f,3.04f);
                Column(q,3.774f,.299f,Shade(sand));
                Column(q-Z*2.621f,3.774f,.264f,Shade(ocher),0);
                if(Abs(j)==1)ShrineLamp(q-X*Sign(j)*.568f+Z*.111f,.899f);
            }
            Niche(new V(0,.72f,-.129f),1.271f,true);
            for(int s=-1;s<=1;s+=2){
                Niche(new V(s*3.838f,.718f,-.144f),1.194f,true,s);
                if(s>0)for(int n=0;n<3;n++)Block(new V(0,.293f-n*.181f,3.712f+n*.298f),2.97f,.836f,.349f,ocher,granite,.025f);
                Garland(new V(s*5.72f,4.363f,3.521f),new V(s*.052f,4.317f,3.521f),.448f);
            }
            Block(new V(0,4.522f,.776f),12.872f,.318f,6.402f,caramel);
            Block(new V(0,4.756f,.77f),13.029f,.207f,6.696f,sand);
            Course(new V(0,4.841f,.776f),13.451f,.436f,6.98f,.344f,honey);
            for(int i=-4;i<=4;i++)Kudu(new V(i*1.439f,5.03f,4.299f),.296f,sand,true);
            for(int i=-2;i<=2;i++)Rooflet(new V(i*2.69f,5.262f,2.679f),2.254f,i==0?2.127f:1.41f,1.896f,true);
            // Stone incense bowl and offerings resting on the upper tread.
            Turn(new V(0,.719f,2.531f),1,bronze,metalwork,14,0,.19f,.07f,.197f,.12f,.106f,.25f,.104f,.39f,.29f,.445f,.317f);
            Tube(new V(0,1.151f,2.531f),new V(0,1.166f,2.531f),.308f,slate,granite,14,-1,true);
            for(int j=-2;j<=2;j++)Tube(new V(j*.048f,1.165f,2.51f),new V(j*.093f,1.582f+R(-.06f,.06f),2.58f),.008f,walnut,wood,5);
            Basket(new V(-.631f,.722f,2.432f),.286f,.147f,true);
            Finish();
            Begin("BA Twin galleries");
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<3;j++){
                    V a=At(s*4.247f,45.995f+2.709f*j);
                    Block(a+Y*.169f,.968f,.71f,.909f,honey,granite);
                    Column(a+Y*.52f,3.874f+.072f*2.709f*j,.306f,sand);
                    Column(a+X*s*3.645f+Y*.1f,4.294f+.072f*2.709f*j,.306f,sand);
                }
                V beam=At(6.082f*s,45.995f,4.524f)+Z*2.686f;
                Block(beam,4.882f,.31f,8.05f,honey);
                Course(beam+Y*.149f,5.389f,.492f,8.59f,.323f,sand);
                for(int j=-1;j<=1;j++)Kudu(beam+new V(j*1.409f,.36f,4.306f),.306f,sand,true);
                ShrineLamp(At(s*3.48f,49.212f),1.089f);
            }
            Finish();
            Begin("BA Washing stone",-4.08f,G(19.332f),19.332f,90);
            Block(Y*.068f,3.276f,.566f,1.375f,slate,granite,.057f);
            for(int j=-1;j<=1;j+=2){
                Block(Y*.518f+Z*.619f*j,3.297f,.423f,.158f,0xba9471,granite,.027f);
                Block(Y*.518f+X*1.56f*j,.182f,.433f,1.133f,0xba9471,granite,.028f);
            }
            Block(Y*.584f,2.963f,.073f,1.106f,0x418678,waterfall);
            Block(Y*.838f-Z*.804f,.762f,1.899f,.482f,honey,granite,.041f);
            LotusWheel(Y*1.375f-Z*.542f,.32f,12,sand);
            Tube(Y*1.375f-Z*.571f,Y*1.375f-Z*.25f,.067f,bronze,metalwork,9,-1,true);
            V Spout(float t)=>new V(0,1.351f-.759f*t*t,-.241f+.36f*t);
            for(int j=0;j<9;j++)Tube(Spout(j/9f),Spout((j+1)/9f),.025f,0xc8ead5,waterfall,6);
            Pot(new V(2.029f,.087f,0),.299f,.542f,bronze,metalwork);
            Finish();
            GreenStreet();
            RockCourt();
        }
        static void NorthGate(){
            Begin("BA Upper gate",0,G(-14),-14.428f);
            Block(new V(0,-1.11f,-10.91f),59,2.228f,22.93f,caramel,stoneTile);
            for(int s=-1;s<=1;s+=2){
                Block(new V(s*7.34f,1.277f,-1.046f),9.6f,3.387f,1.685f,Shade(ocher),mortar);
                Block(new V(s*7.34f,2.986f,-.964f),9.774f,.235f,1.919f,laterite,terra);
                Column(new V(s*2.44f,-.183f,-.11f),4.317f,.337f,sand);
                Niche(new V(4.052f*s,.046f,-.109f),.935f,false);
            }
            Block(new V(0,4.202f,-1.593f),6.927f,.343f,4.224f,honey);
            Course(new V(0,4.363f,-1.593f),7.266f,.481f,4.645f,.273f,ocher);
            Rooflet(new V(0,4.813f,-1.36f),4.881f,2.064f,3.05f,true);
            for(int j=0;j<6;j++)
                Block(new V(0,j*.19f+.053f,-.012f-j*.461f),4.641f,.231f,.48f,0xdfbb8b,granite,.017f);
            Block(new V(0,.476f,-9.373f),26,1.092f,13.814f,0xc59265,soil);
            for(int i=-3;i<=3;i++)Column(new V(i*2.97f,.976f,-12.116f),4.57f,.325f,sand,0);
            Block(new V(0,5.639f,-13.423f),20.6f,.453f,5.14f,honey);
            Block(new V(0,2.285f,-17.16f),39,6.175f,2.706f,cream,mortar);
            GateInterior();
            Finish();
        }
    }
}
