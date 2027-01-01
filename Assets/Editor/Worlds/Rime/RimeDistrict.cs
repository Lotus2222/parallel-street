using UnityEngine;
using V=UnityEngine.Vector3;


public static partial class BuildLane
{
    static partial class Rime
    {
        static void Yard(){
            Begin("RI   Yard and connection");
            // Dog-leg across the strip, with brackets at every change of direction.
            foreach(float h in new[]{.88f,1.72f}){
                V p=new V(-45,floor+h,62.14f);
                foreach(float x in new[]{-12f,-10.1f,-5.6f,-3.7f,23f,27f,51f}){
                    V q=new V(x,p.y,x==-10.1f||x==-5.6f?65.18f:x>=27?66.71f:62.14f);
                    if(x==23){
                        float offset=h>1?.49f:-.49f;
                        V start=new V(.98f-offset,p.y,p.z),finish=new V(5.2f+offset,p.y,p.z);
                        V up=V.up*3.33f;
                        Arch(.351f,ash,.81f,p,start,start+up,finish+up,finish,q);
                    }else Mains(p,q,.351f,0x8c877e);
                    p=q;
                }
            }
            foreach(float x in new[]{-26,-19,-12,-10.1f,-5.6f,-3.7f,.42f,6.29f,13,18,23,27,34,41}){
                float z=x==-10.1f||x==-5.6f?65.18f:x>=27?66.71f:62.14f;
                B(x,floor+.188f,z,1.06f,.63f,1.42f,ash,cast);
                for(int j=-1;j<=1;j+=2)B(x,floor+1.1f,z+.48f*j,.116f,1.879f,.116f,rust,iron);
                B(x,floor+1.351f,z,.176f,.083f,1.11f,rust,iron);
                Drift(new V(x,floor,z-.46f),1.17f,.58f,1.4f);
            }
            for(int i=0;i<7;i++){
                float x=-50.8f+16*i;
                float z=Bend(x)-4.3f;
                V p=new V(x,floor,z);
                Tube(p,p+V.up*6.55f,.129f,0x575a58,iron,10,.075f);
                Tube(p+V.up*5.44f,p+new V(0,6.44f,1.21f),.043f,steel);
                Tube(p+V.up*6.43f,p+new V(0,6.489f,1.76f),.052f,steel);
                B(x,floor+6.418f,z+1.914f,.47f,.19f,.946f,steel,iron);
                B(x,floor+6.283f,z+1.914f,.44f,.19f,.908f,0xffb364,bulb);
                B(x,floor+6.556f,z+1.914f,.48f,.119f,.967f,white,snow);
                if(i>0)Wire(p+V.up*5.18f,new V(x-16,floor+5.18f,Bend(x-16)-4.3f),.918f,.022f);
            }
            foreach(float x in new[]{-41,-33,-23.5f,-18.27f,11.5f,16.53f,29,32}){
                TreeAt(new V(x,floor,Bend(x)-6.47f),R(3.5f,7.06f),R(-1,1));
            }
            // Concrete plinths, railway embankment and the lower edge of the talus.
            B(0,floor+1.45f,99,164,3.47f,7,0x666762,cast);
            B(0,floor+3.24f,99,164,.26f,7.2f,white,snow);
            for(int i=-28;i<=28;i++){
                float x=i*2.81f;
                Drift(new V(x,floor,95.45f),R(1.36f,4.7f),R(.65f,2.3f),R(1.35f,3.94f));
                B(x,floor+1.97f,95.435f,.33f,3.39f,.51f,0x848981,cast);
            }
            Finish();
        }
        
        static void Block(int id,float x,float z,float baseY,int levels,int bays,int c,float turn){
            Begin("RI   Housing "+id,x,baseY,z,turn);
            float top=levels*2.93f+.82f,w=bays*3.02f;
            B(0,top*.5f-.6f,0,w,top+1.2f,11,c,cast);
            B(0,top-.08f,0,w+.46f,.37f,11.62f,steel,iron);
            B(0,top+.167f,0,w+.49f,.21f,11.66f,white,snow);
            B(w*.21f,top+.65f,1.15f,4.16f,1.39f,4.29f,ash,cast);
            B(w*.21f,top+1.434f,1.15f,4.37f,.25f,4.39f,white,snow);
            for(int j=0;j<levels;j++){
                float y=j*2.93f+1.8f;
                void WindowAt(float u,float v,bool side,bool lodge){
                    bool warm=R()<.17f;
                    int tint=warm?Pick(0xf1c489,0xcc8952,0xe4ab76):Pick(0x30363b,0x434748,0x292d31);
                    if((id==3||id==4)&&j<3)return;
                    float width=lodge?2.49f:1.68f;
                    if(id<9||id>=80){
                        int trim=(j+id)%4==1?0x767269:0x4d5353;
                        B(u,y,v,side?.091f:width+.23f,1.58f,side?width+.23f:.091f,trim,iron);
                        B(u,y-.79f,v,side?.49f:width+.26f,.116f,side?width+.26f:.49f,0xa1a29b,cast);
                        B(u,y-.71f,v,side?.51f:width+.26f,.067f,side?width+.26f:.51f,white,snow);
                        if(!side)B(u,y+.199f,v-.099f,width,.061f,.064f,trim,iron);
                        if(lodge){
                            B(u,y-.994f,v-.33f,2.93f,.189f,1.24f,0x5c6264,cast);
                            for(int s=-1;s<=1;s+=2)B(u+1.33f*s,y+.27f,v-.393f,.139f,2.64f,.87f,0x737678,cast);
                        }
                    }
                    B(u,y,v,side?.137f:width,1.36f,side?width:.137f,tint,warm?lit:glassPane);
                    if(lodge){
                        B(u,y-.671f,v-.31f,2.7f,.936f,.92f,0x656a68,fluted);
                        B(u,y-.132f,v-.669f,2.72f,.12f,.19f,white,snow);
                    }
                    if(id<9||id>=80)B(side?u+Mathf.Sign(u)*.113f:u,y,side?v:v-.105f,.081f,1.4f,.081f,0x727675,iron);
                }
                for(int i=0;i<bays;i++)WindowAt((i+.5f)*3.02f-w*.5f,-5.53f,false,i%4==1&&j>0);
                for(int s=-1;s<=1;s+=2)WindowAt(s*(w*.5f+.017f),-.78f,true,false);
            }
            if(id<7){
                float y=id==3||id==4?8.83f:0;
                B(0,.5f*y-.33f,0,w+.21f,y+1.46f,11.19f,0x696a67,cast);
                float doorX=1.51f-w*.5f;
                B(doorX,y+1.12f,-5.68f,1.813f,2.42f,.35f,0x383b3c,iron);
                B(doorX,y+1.09f,-5.89f,1.27f,2.12f,.173f,0x735145,iron);
                B(doorX,y+2.416f,-6.09f,3.67f,.19f,1.59f,0x696862,cast);
                B(doorX,y+2.55f,-6.09f,3.8f,.159f,1.67f,white,snow);
                B(doorX,y+2.28f,-6.01f,.69f,.21f,.39f,0xffb85f,bulb);
                for(int j=0;j<3;j++)B(doorX,y+.04f-.076f*j,-6.13f-.36f*j,2.8f,.19f,.45f,ash,cast);
            }
            for(int i=1;i<bays;i+=4)B((i+.5f)*3.02f-w*.5f,top*.5f,-5.525f,2.92f,top,.034f,0x73716c,fluted);
            Finish(false);
        }
        
        static void District(){
            Block(1,-32.73f,81.66f,floor,5,7,0xa69e90,-19);
            Block(2,35.11f,92.35f,floor,6,9,0x87867e,17);
            Block(3,-26.4f,53.07f,-13,6,8,0xb6afa5,-46);
            Block(4,24.53f,52.74f,-13,7,7,0x898b86,53);
            Block(5,-47.4f,95.8f,floor,7,7,0x8a8e8b,24);
            Block(6,58,105,floor,4,8,0xb2aba2,33);
            for(int i=0;i<19;i++){
                int side=i%2==0?-1:1;
                Block(i+9,side*R(66,91),32+14.5f*i,floor,Random.Range(5,12),Random.Range(6,10),Pick(0x717473,0x9d978f,0x79736e),side*R(52,114));
            }
            Begin("RI   Layers of the basin");
            for(int ring=0;ring<3;ring++){
                const int n=220;
                int first=pts.Count;
                for(int j=0;j<5;j++)for(int i=0;i<n;i++){
                    float p=i*2*Mathf.PI/n;
                    float m=23+ring*16+8*Mathf.Sin(p*8.66f+ring*7)+4*Mathf.Cos(p*16+ring*9)+2*Mathf.Sin(31*p)+9*Mathf.Sin(4*p+ring);
                    float r=143+ring*67+j*19+R(-7,7);
                    V v=new V(r*Mathf.Sin(p),-16+(j/4f)*m+R(-1.2f,1.7f),r*Mathf.Cos(p)+53);
                    Pt(v,new V(-v.x,198,53-v.z).normalized,Tone(ring==0?0x7c8588:0x929c9d,R(.86f,1.11f)),tundra);
                    if(j==0)continue;
                    int a=first+j*n+i,b=first+j*n+(i+1)%n;
                    Tri(a-n,a,b);Tri(a-n,b,b-n);
                }
            }
            Finish(false);
        }
    }
}
