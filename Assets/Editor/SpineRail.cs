using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        const float railLevel=1.665f;
        static void Viaduct(){
            // The line runs under the side service buildings, with a clear 3.8 m
            // loading gauge on both tracks. No poles or cross braces in the bores.
            B(0,.795f,67,260,1.233f,11.52f,0x85867e,stone);
            for(int s=-1;s<=1;s+=2){
                float z=67+s*3;
                B(0,1.293f,67+5.76f*s,260,.39f,.183f,lead,rail);
                for(int q=-1;q<=1;q+=2){
                    B(0,1.573f,z+q*.83f,260,.184f,.094f,lead,rail);
                    B(0,1.653f,z+q*.83f,260,.025f,.126f,0x969a97,rail);
                    B(0,1.459f,z+q*1.58f,260,.112f,.348f,0x99968a,stone);
                }
                for(int j=-87;j<=87;j++)B(j*.713f,1.445f,z,.243f,.107f,2.58f,0x535654,stone);
                for(int k=-3;k<=3;k++){
                    float x=3.5f+k*15;
                    V post=At(x,0,67+s*6.11f);
                    Tube(post,post+V.up*8.13f,.115f,lead,rail,10);
                    B(x,.706f,post.z,.474f,1.441f,.566f,0x918c7f,stone);
                    Tube(post+V.up*5.91f,post+At(0,7.94f,-1.69f*s),.085f,lead,rail);
                    B(x,7.98f,post.z-3.06f*s,.203f,.228f,6.21f,0x45545a,rail);
                    B(x,7.306f,z,.068f,1.281f,.081f,lead,rail);
                    for(int l=0;l<4;l++)Disc(At(x,7.49f+l*.097f,z),.122f,.061f,0x948770,rail,8);
                    if(k<3)Wire(At(x,7.826f,z),At(x+15,7.826f,z),.93f,.025f,lead,12);
                }
                B(0,6.703f,z,132,.039f,.044f,lead,rail);
                B(s*95,5.294f,67,72,10.583f,1.44f,0x555b5a,stone);
                B(s*95,4.442f,60.71f,72,8.94f,1.87f,0x606d72,stone);
                B(s*95,4.442f,73.29f,72,8.94f,1.87f,0x606d72,stone);
                B(s*95,10.087f,67,72,4.412f,14.43f,0x889592,stone);
                for(int k=0;k<9;k++){
                    float x=s*(60.27f+6.27f*k);
                    B(x,6.17f,59.61f,.702f,12.34f,.727f,0x47555a,rail);
                    B(x+s*3.16f,8.85f,59.73f,5.68f,1.377f,.33f,0x344a52,pane);
                }
                B(s*93.4f,7.583f,59.39f,69,.322f,.71f,terracotta,rail);
                for(int t=-1;t<=1;t+=2){
                    B(s*59.04f,7.746f,67+t*3,.112f,.318f,4.31f,0x333738,rail);
                    B(s*59,7.496f,67+t*3,.162f,.144f,1.22f,creamLight,glow);
                }
            }
            for(int k=-25;k<=25;k++){
                B(2.281f*k,.686f,61.16f,.221f,1.243f,.343f,0x404648,rail);
                B(2.281f*k,1.129f,60.976f,.153f,.087f,.086f,0xf0a232,glow);
            }
            B(0,.342f,59.95f,116,.471f,.338f,0x666963,stone);
            for(int i=0;i<4;i++)B(0,.272f+i*.112f,59.73f,116,.071f,.171f,i==1?terracotta:lead,rail);
        }
        static void Commuters(){
            for(int track=0;track<2;track++){
                bool back=track==1;
                Begin("Service spine "+(back?"inbound":"outbound"),0,court+railLevel,back?70:64);
                int stripe=back?0x2f7e84:0xc4552c;
                for(int k=-2;k<=2;k++){
                    float x=k*12.15f;
                    bool cab=Abs(k)==2;
                    int dir=k<0?-1:1;
                    Orbital.Panel(x,1.94f,0,11.78f,2.856f,3.12f,.444f,0xdde0d9,rail,.084f);
                    B(x,.55f,0,11.31f,.28f,2.931f,0x55616a,rail);
                    B(x,.379f,0,4.771f,.386f,2.161f,lead,rail);
                    for(int s=-1;s<=1;s+=2){
                        B(x+s*3.823f,.343f,0,2.312f,.271f,2.296f,0x3d4343,rail);
                        for(int t=-1;t<=1;t+=2){
                            float axle=x+s*3.823f+t*.789f;
                            Tube(At(axle,.333f,-.932f),At(axle,.333f,.932f),.091f,lead,rail);
                            for(int w=-1;w<=1;w+=2){
                                Tube(At(axle,.333f,w*.72f),At(axle,.333f,w*.946f),.333f,0x282d2d,rail,16,-1,true);
                                Tube(At(axle,.333f,w*1.12f),At(axle,.333f,w*1.186f),.152f,0x777b7b,rail,10,-1,true);
                            }
                        }
                        float d=x+s*2.297f;
                        B(d,1.806f,-1.58f,1.632f,2.482f,.089f,0x465053,rail);
                        for(int t=-1;t<=1;t+=2){
                            float u=d+t*.392f;
                            B(u,1.809f,-1.626f,.746f,2.421f,.033f,0xadb6b1,rail);
                            Orbital.Panel(u,2.204f,-1.659f,.534f,.981f,.054f,.109f,lead,pane,.017f);
                            B(u,1.303f,-1.666f,.746f,.259f,.031f,stripe,rail);
                        }
                        bool end=cab&&s==dir;
                        float m=x+s*(end?4.122f:4.34f);
                        Orbital.Panel(m,2.181f,-1.581f,end?1.749f:2.129f,1.093f,.108f,.119f,lead,rail);
                        B(m,2.189f,-1.651f,end?1.612f:1.987f,.957f,.038f,0x2f4853,pane);
                        B(m,2.178f,-1.682f,.043f,.997f,.047f,lead,rail);
                        B(m,2.556f,-1.675f,end?1.58f:1.94f,.062f,.019f,0xefd692,glow);
                        B(x+s*4.32f,1.303f,-1.585f,2.41f,.259f,.078f,stripe,rail);
                        B(x+s*2.3f,3.48f,0,2.921f,.238f,1.75f,0x868e8e,rail);
                        for(int m2=-4;m2<=4;m2++)B(x+s*2.3f+m2*.263f,3.613f,0,.137f,.078f,1.456f,0x525e63,rail);
                    }
                    for(int m=-1;m<=1;m+=2){
                        Orbital.Panel(x+m*.68f,2.187f,-1.578f,1.219f,1.079f,.097f,.128f,lead,rail);
                        B(x+m*.68f,2.187f,-1.638f,1.072f,.928f,.031f,0x284454,pane);
                        B(x+m*.68f,2.57f,-1.661f,1.078f,.068f,.022f,honey,glow);
                    }
                    B(x,1.303f,-1.59f,2.967f,.259f,.081f,stripe,rail);
                    B(x,.855f,-1.581f,11.31f,.071f,.068f,0x728182,rail);
                    B(x,3.165f,-1.583f,11.261f,.126f,.079f,stripe,rail);
                    if(k<2){
                        B(x+6.075f,1.911f,0,.502f,2.378f,2.724f,lead,rail);
                        for(int u=-1;u<=1;u++)B(x+6.075f+.111f*u,1.911f,-1.39f,.058f,2.453f,.096f,0x4d5958,rail);
                    }
                    if(cab){
                        V tip=At(x+dir*5.882f,2.178f,0);
                        B(tip.x,2.166f,0,.123f,1.417f,2.862f,lead,pane);
                        B(tip.x,1.296f,0,.111f,.263f,2.897f,stripe,rail);
                        int light=(dir>0)!=back?0xfff7cb:0xd43e19;
                        for(int m=-1;m<=1;m+=2)B(tip.x+.07f*dir,1.011f,m*1.029f,.116f,.203f,.52f,light,glow);
                        B(x+dir*5.43f,2.23f,-1.604f,.663f,1.156f,.104f,0x253842,pane);
                        B(x+dir*5.307f,1.341f,-1.656f,.61f,.209f,.074f,light,glow);
                        B(tip.x+.082f*dir,2.614f,0,.091f,.177f,1.069f,honey,glow);
                    }
                    if(Abs(k)==1){
                        for(int side=-1;side<=1;side+=2){
                            V basePt=At(x-1.036f,3.373f,side*.46f);
                            V elbow=At(x+.799f,4.254f,side*.46f);
                            Edge(basePt,elbow,.068f,lead);
                            Edge(elbow,At(x-.917f,4.959f,side*.46f),.063f,lead);
                        }
                        B(x-.917f,5.004f,0,.264f,.068f,2.006f,lead,rail);
                    }
                }
                Finish();
                group.gameObject.AddComponent<SpineLocal>().returning=back;
            }
        }
    }
}
