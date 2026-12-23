using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static partial class SteamTown
    {
        static void Collar(V p,V along,float r,int c=old){
            V normal=along.normalized;
            V a=V.Cross(normal,Mathf.Abs(normal.y)>.86f?V.right:V.up).normalized,b=V.Cross(normal,a);
            Tube(p-normal*r*.285f,p+normal*r*.285f,r*1.347f,c,brass,16,-1,true);
            Tube(p-normal*r*.037f,p+normal*r*.037f,r*1.387f,soot,cast,16,-1,true);
            for(int j=0;j<8;j++){
                float t=j*Mathf.PI/4;
                V bolt=p+r*1.151f*(Mathf.Sin(t)*a+Mathf.Cos(t)*b);
                Tube(bolt-normal*r*.375f,bolt+normal*r*.375f,r*.102f,gold,brass,6,-1,true);
            }
        }
        // A continuous rolled tube around a quarter bend.
        static void Bend(V centre,V arm,V end,float radius,int col){
            V cross=V.Cross(arm,end).normalized*radius;
            V Point(int u,int i){
                float angle=Mathf.PI*u/20f,v=Mathf.PI*i/7f;
                V dir=arm*Mathf.Cos(angle)+end*Mathf.Sin(angle);
                return centre+dir+cross*Mathf.Sin(v)+dir.normalized*radius*Mathf.Cos(v);
            }
            for(int u=0;u<10;u++)for(int i=0;i<14;i++)
                Quad(Point(u,i),Point(u+1,i),Point(u+1,i+1),Point(u,i+1),col,copper);
        }
        static void HeatMain(){
            Begin("CH service arch",0,G(11.81f),11.81f);
            for(int sign=-1;sign<=1;sign+=2){
                float x=sign*2.93f;
                V a=new V(x,6.63f,0);
                Tube(new V(x,.392f,0),a,.164f,old,copper,16);
                Bend(a-V.right*sign*.632f,V.right*sign*.632f,V.up*.632f,.164f,old);
                foreach(float y in new[]{1.32f,3.15f,5.959f})Collar(new V(x,y,0),V.up,.164f);
                V foot=new V(x,.404f,0);
                Bend(foot+V.right*sign*.437f,V.left*sign*.437f,V.down*.437f,.164f,old);
                Tube(new V(sign*3.367f,-.033f,0),new V(sign*4.3f,-.033f,0),.164f,old,copper,12);
                B(sign*3.174f,3.55f,0,.246f,7.15f,.474f,green,cast);
                for(int j=0;j<4;j++)B(sign*3.517f,1.716f*j+.53f,0,.934f,.15f,.233f,green,cast);
                B(sign*3.167f,.466f,0,.538f,1.348f,.611f,0x4f4540,ashlar);
                Hit(x,2,0,.491f,4.734f,.521f);
            }
            Tube(new V(-2.31f,7.262f,0),new V(2.31f,7.262f,0),.164f,old,copper,18);
            for(int j=-1;j<=1;j++)Collar(new V(j*1.79f,7.262f,0),V.right,.164f,gold);
            for(int k=0;k<2;k++){
                float z=k==0?-.274f:.274f;
                B(0,7.02f,z,6.66f,.153f,.116f,green,cast);
                V ArchPoint(float t)=>new V(t,6.723f-.165f*t*t,z);
                for(int i=-12;i<12;i++){
                    float x=i*.253f;
                    V l=ArchPoint(x),r=ArchPoint(x+.253f);
                    Edge(l,r,.126f,green,cast);
                    Edge(l-V.up*.12f,r-V.up*.12f,.026f,old,brass);
                    if(i%2==0)Edge(l,new V(x,7,z),.053f,green,cast);
                }
                for(int i=-5;i<=5;i++){
                    V a=ArchPoint(i*.535f);
                    float r=.063f+(a.x*a.x)*.051f;
                    Loop(a+V.up*(r+.078f),V.right*.189f,V.up*r,.023f,old,16);
                }
            }
            for(int i=-4;i<=4;i++)B(i*.731f,7.01f,0,.071f,.108f,.66f,green,cast);
            Finish();
            Begin("CH distribution");
            // The main descends with the street. It enters the pump room through the party wall.
            V Feed(float z)=>P(3.039f,z,3.884f);
            Tube(Feed(-1.25f),Feed(24.885f),.128f,old,copper,14);
            Tube(Feed(-1.25f),Feed(-1.25f)+V.right*1.06f,.128f,old,copper,14);
            for(int i=0;i<=11;i++){
                V p=Feed(-1.17f+2.356f*i);
                Collar(p,V.forward,.128f);
                B(p.x+.414f,p.y-.149f,p.z,.984f,.071f,.119f,soot,cast);
                Edge(p+V.right*.647f-V.up*.48f,p-V.up*.18f,.046f,soot);
            }
            Tube(Feed(24.867f),Feed(24.867f)+V.right*1.113f,.128f,old,copper,14);
            // A smaller run near the eaves of the wheel house.
            V pipe(float z)=>P(-3.13f,z,3.987f);
            Tube(pipe(29.27f),pipe(49.3f),.089f,verdigris,copper,12);
            for(int j=0;j<=5;j++){
                V p=pipe(29.27f+j*4.006f);
                Collar(p,V.forward,.089f);
                Tube(p,p+V.left*.822f,.074f,old,copper,10);
            }
            Finish();
        }
        static void BoilerRoom(){
            Row("governor house",1,24.619f,3.692f);
            B(0,5.16f,-3.71f,7.618f,12.19f,7.467f,0x7e4730,stock);
            B(0,.031f,-.13f,7.618f,1.371f,.698f,0x594e41,ashlar);
            B(0,6.393f,.146f,7.623f,.21f,.448f,stone,ashlar);
            B(0,11.31f,-3.72f,7.834f,.36f,8.27f,0x38362e,cast);
            Stack(1.95f,11.26f,-2.264f,3,3.17f);
            for(int j=-1;j<=1;j++){
                Sash(2.374f*j,8.41f,.051f,1.461f,2.818f,j==0,true);
                B(j*2.375f-1.194f,4.669f,.136f,.194f,8.66f,.329f,0x6d3629,stock);
            }
            Sash(-1.717f,2.595f,.096f,2.934f,3.543f,true,true);
            for(int i=0;i<8;i++)B(-3.102f+i*.394f,2.618f,.389f,.038f,3.58f,.054f,green,cast);
            B(1.711f,2.792f,.064f,3.419f,4.788f,.262f,green,cast);
            for(int i=0;i<12;i++)B(1.739f,4.101f+i*.074f,.243f,2.634f,.047f,.085f,soot,cast);
            for(int i=0;i<3;i++){
                float x=.429f+1.108f*i;
                float r=i==1?.245f:.136f;
                int finish=i==1?old:verdigris;
                Tube(new V(x,-.421f,.547f),new V(x,3.141f,.547f),r,finish,copper,18);
                Bend(new V(x,3.141f,.196f),V.forward*.351f,V.up*.351f,r,finish);
                Tube(new V(x,3.492f,.196f),new V(x,3.492f,-.059f),r,finish,copper,14);
                Collar(new V(x,.961f,.547f),V.up,r);
                Collar(new V(x,2.991f,.547f),V.up,r);
                V c=new V(x,1.677f,1.014f);
                Tube(c-V.forward*.579f,c+V.forward*.047f,.061f,gold,brass,12,-1,true);
                Loop(c,V.right*.217f,V.up*.217f,.029f,i==1?0xb34425:old,22);
                for(int a=0;a<5;a++){
                    float t=a*2*Mathf.PI/5;
                    Edge(c,c+new V(Mathf.Sin(t),Mathf.Cos(t),0)*.217f,.022f,soot);
                }
            }
            Hit(1.707f,1.74f,.592f,3.275f,4.98f,.936f);
            Finish();
            Begin("CH pressure dial",2.753f,G(24.619f)+2.446f,26.156f,90);
            Dial(new V(0,0,0),.312f,coal,false);Finish();
        }
        static void Railing(){
            Begin("CH iron overlook",0,G(52),52);
            B(0,-.34f,.122f,8.11f,.756f,.496f,0x59463e,ashlar);
            for(int j=-2;j<=2;j++){
                float x=j*1.44f;
                B(x,.509f,.01f,.092f,1.076f,.109f,green,cast);
                B(x,.134f,.004f,.149f,.289f,.164f,green,cast);
                Tube(new V(x,.959f,.016f),new V(x,1.083f,.016f),.079f,old,brass,10,.052f,true);
            }
            for(int j=-2;j<2;j++){
                for(int n=0;n<3;n++){
                    V c=new V(j*1.44f+(n+.5f)*.48f,.549f,0);
                    Loop(c,V.right*.223f,V.up*.328f,.019f,green,20);
                    Edge(c-V.up*.433f,c+V.up*.451f,.019f,green);
                    Loop(c+V.up*.118f,V.right*.068f,V.up*.068f,.011f,gold,14);
                }
            }
            B(0,.985f,0,7.17f,.063f,.084f,0x62412a,wood);
            B(0,.15f,0,7.17f,.066f,.059f,green,cast);
            for(int s=-1;s<=1;s+=2){
                B(s*3.375f,.438f,.072f,.856f,1.356f,.681f,red,stock);
                B(s*3.375f,1.116f,.082f,.958f,.189f,.776f,stone,ashlar);
                B(s*3.375f,1.291f,.072f,.366f,.172f,.424f,green,cast);
            }
            Finish();
        }
    }
}
