using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Aero
    {
        static void Spray(V p,V dir,float width,int c,float motionScale=.47f){
            V w=V.Cross(dir,V.up).normalized*width;
            if(w.sqrMagnitude<.000001f)w=V.forward*width;
            V mid=p+dir*.457f+V.up*width*.733f;
            V n=(V.up+.421f*dir.normalized).normalized;
            for(int s=-1;s<=1;s+=2){
                V f=w*s;
                Quad(p,mid+f,p+dir*.81f+f*.609f,p+dir,Tone(c,s==1?.928f:1.067f),leaf,n,motionScale);
                Face(p,mid,p+dir,c,leaf);
            }
        }
        static void Ivy(V p,float w,float fall){
            Tray(p.x,p.y+.094f,p.z-.212f,w,.215f,.551f,.139f,white);
            for(float dx=-.47f*w;dx<w*.49f;dx+=R(.083f,.193f)){
                V a=p+new V(dx,.265f,.089f);
                float length=fall*R(.057f,1.006f),freq=R(1.65f,5.99f);
                int steps=Mathf.Max(3,(int)(length/.084f));
                for(int j=0;j<steps;j++){
                    float t=(j+1f)/steps;
                    V b=p+new V(dx+.079f*Mathf.Sin(t*freq),.214f-t*length,.106f+.084f*Mathf.Sin(t*2.78f));
                    Tube(a,b,.007f,0x408232,0,4);
                    float s=(j%2==0?1:-1),r=R(.073f,.133f);
                    V l=b+new V(s*.672f,-.493f,.279f)*r,tip=b+new V(s*1.432f,-1.192f,.64f)*r;
                    V x=new V(.599f,s*.581f,.141f)*r;
                    int c=Pick(0x3f9f1a,0x72c716,0x9ed425,0x4b901b);
                    for(int m=-1;m<=1;m+=2){
                        V d=(tip-b),curl=V.forward*r*.094f;
                        V q=b+x*m*.821f-d*.067f;
                        V e=b+x*m*1.097f+d*.269f-curl;
                        V f=b+x*m*.708f+d*.621f;
                        V n=new V(.218f*m,.371f,.901f);
                        int tone=Tone(c,m<0?.82f:1.117f);
                        Quad(b,q,e,l+curl,tone,leaf,n,.142f);
                        Quad(l+curl,e,f,tip,tone,leaf,n,.142f);
                        Face(b,l+curl,tip,tone,leaf);
                    }
                    a=b;
                }
            }
        }
        static void Flower(V a,float r,int col,bool big=true){
            V up=new V(R(-.739f,.73f),1,R(-.883f,.594f)).normalized;
            V p=a+up*r*.435f;
            V u=V.Cross(up,V.forward).normalized,v=V.Cross(u,up);
            int n=big?10:6;
            for(int j=0;j<n;j++){
                float t=j*Mathf.PI*2/n;
                V dir=u*Mathf.Sin(t)+v*Mathf.Cos(t),w=V.Cross(dir,up).normalized;
                V tip=p+dir*r+up*r*.156f;
                Quad(p,tip-w*r*.197f,tip+dir*.193f*r,tip+w*r*.197f,col,daisy,up);
            }
            if(big)Pod(p,r*.31f,r*.195f,r*.31f,0xffb706,daisy,7);
            else Face(p+v*.33f*r,p+u*r*.31f,p-v*r*.32f,0xffc32b,daisy);
        }
        static void Pot(V p,float s,int c,bool tall){
            V soil=p+V.up*(.421f*s);
            Tube(p-V.up*.037f,soil,.209f*s,c,ceramic,18,.29f*s,true);
            Loop(soil,V.right*.291f*s,V.forward*.291f*s,.021f*s,white,16);
            Tube(soil,soil+V.up*.009f,.268f*s,0x5a4831,0,16,-1,true);
            for(int k=0;k<32;k++){
                float a=k*2.39996f;
                V dir=new V(Mathf.Cos(a),0,Mathf.Sin(a));
                V v=dir*R(.154f,.492f)+V.up*R(.173f,tall?1.114f:.524f);
                Spray(soil,v*s,s*R(.048f,.094f),Pick(0x60ad21,0x24872e,0x95cf25),.23f);
                if(!tall&&k%3==0)Flower(soil+s*v,.069f*s,white);
            }
        }
        static void WallGarden(float x,float y,float z,float w,int colour){
            Tray(x,y+.128f,z,w,.267f,.474f,.169f,white);
            Tray(x,y+.264f,z,w-.093f,.032f,.395f,.128f,0x446331);
            for(int j=-1;j<=1;j+=2)B(x+j*w*.38f,y-.018f,z-.184f,.057f,.139f,.551f,steel,metal);
            for(float q=-w*.5f+.131f;q<w*.5f;q+=.302f){
                V m=new V(x+q,y+.329f,z);
                Bush(m,new V(.252f,.247f,.269f),Pick(0x4e9224,0x68b427,0x2d8c45),34,.497f);
                for(int j=0;j<9;j++)Flower(m+new V(R(-.136f,.157f),R(.156f,.314f),R(-.162f,.228f)),R(.032f,.068f),colour,j%2==0);
            }
        }
        static void Hem(V p,float radius,int count,float height){
            for(int j=0;j<count;j++){
                float a=R(0,6.28f);
                V foot=p+new V(Mathf.Sin(a),0,Mathf.Cos(a))*R(0,radius);
                V tip=foot+new V(R(-.163f,.163f),R(height*.41f,height),R(-.162f,.166f));
                int c=Pick(0x73b628,0x63a019,0x92cd17,0xa1da2d);
                V span=new V(R(.007f,.023f),0,R(-.017f,.021f));
                int ptr=pts.Count;
                Pt(foot-span,V.up,Tone(c,.637f),grassBlade);Pt(foot+span,V.up,Tone(c,.63f),grassBlade);
                Pt(tip,V.up,Tone(c,1.121f),grassBlade,height*1.56f);
                Tri(ptr,ptr+1,ptr+2);
            }
        }
        static void Birch(V p,float h,int c,bool distant=false){
            V trunk=p+new V(.029f*h,.856f*h,-.041f*h);
            Tube(p-V.up*.394f,trunk,h*.027f,0xa19a71,0,9,h*.009f);
            for(int j=0;j<16;j++){
                float a=j*2.4f,t=j/16f;
                V dir=new V(Mathf.Cos(a),0,Mathf.Sin(a));
                V b=p+(dir*(.214f-.135f*t)+V.up*(.52f+.396f*t+R(-.079f,.084f)))*h;
                V start=V.Lerp(p,trunk,.334f+.466f*t);
                V mid=V.Lerp(start,b,.541f)-V.up*h*.041f;
                Tube(start,mid,h*.012f,0x786945,0,6,h*.006f);Tube(mid,b,h*.006f,0x83764a,0,5,.016f);
                float r=R(.154f,.213f)*h;
                int tone=Tone(c,.806f+.308f*t);
                if(distant)Pod(b,r*.683f,r*.664f,r*.699f,Tone(tone,.75f),lawn,8);
                Bush(b,new V(r,r*.886f,r),tone,distant?128:231,h*(distant?.524f:.236f));
            }
        }
        static void FrontPath(int s,float z,float x){
            int n=Mathf.Max(1,Mathf.RoundToInt((x-2.326f)/.537f));
            float step=(x-2.326f)/n;
            for(int i=0;i<n;i++){
                V a=P((2.344f+step*(i+.48f))*s,z,.044f);
                Box(a,V.right*(step*.478f),V.up*.04f,new V(0,-.0576f,.8f),i%3==0?0xbacdbd:pearl,stucco);
            }
        }
        static void Gardens(){
            Begin("AQ front gardens");
            for(int s=-1;s<=1;s+=2){
                float[] doors=s>0?new[]{-12.45f,6.864f,20.65f,24.75f,39.41f}:new[]{-12.45f,8.287f,12.25f,41.22f};
                float[] walls=s>0?new[]{4.09f,3.43f,4.913f,4.108f,5.763f}:new[]{4.432f,3.614f,5.488f,4.72f};
                for(int i=0;i<doors.Length;i++)FrontPath(s,doors[i],walls[i]);
                for(int j=-7;j<25;j++){
                    float z=j*2+1;
                    if(z>42||s==-1&&z>20&&z<33||s==1&&z>3&&z<9||s==-1&&z>4&&z<11)continue;
                    bool high=z>10;
                    float x=high?3.11f:2.964f;
                    if(high)Strip(2.68f*s,5.919f*s,z-1,z+1,.038f,0x86c328,lawn);
                    bool path=false;
                    foreach(float pos in doors)path|=Mathf.Abs(z-pos)<1.691f;
                    if(path||(j+s)%4==0)continue;
                    V centre=P(s*x,z,.172f);
                    Bush(centre,new V(.43f,.31f,.876f),Pick(0x5da015,0x64ae24,0x338828),105,.866f);
                    for(int a=0;a<15;a++){
                        V t=P(s*R(2.551f,3.161f),z+R(-.871f,.886f),R(.183f,.537f));
                        Tube(t-V.up*.52f,t,.005f,0x6b9a21,0,4);
                        Flower(t,R(.048f,.083f),a%4==0?0x7da9ff:white);
                    }
                    Hem(P(s*(x-.355f),z,.016f),.449f,117,.294f);
                }
            }
            foreach(var tree in new[]{new V(-2.878f,5.21f,-6.81f),new V(3.727f,6.318f,13.69f),new V(-3.853f,6.891f,14.72f),
                new V(3.074f,5.64f,29.43f),new V(-3.576f,6.527f,36.84f),new V(4.118f,6.52f,36.45f)}){
                Birch(P(tree.x,tree.z),tree.y,Pick(0x63ad15,0x76b828,0x54a636));
                Hit(tree.x,G(tree.z)+1,tree.z,.368f,2.83f,.369f);
            }
            Done();
            foreach(var p in new[]{P(-2.58f,9.529f),P(2.652f,17.692f),P(-2.613f,32.333f),P(2.638f,42.236f)}){
                Begin("AQ sprout "+(int)p.z,p.x,p.y,p.z);
                V start=V.zero;
                float s=-Mathf.Sign(p.x);
                for(int j=1;j<=15;j++){
                    float t=j/15f;
                    V b=new V(s*.649f*t*t*t*t,3.744f*(t-.172f*t*t*t),0);
                    Tube(start,b,.071f-.039f*t,white,ceramic,10);
                    start=b;
                }
                Pod(start,.333f,.156f,.191f,sky,gloss);
                Pod(start-V.up*.083f,.315f,.112f,.178f,0xe1fcff,lit);
                Tube(-V.up*.08f,V.up*.417f,.161f,steel,metal,14,.112f,true);
                Hit(0,1.026f,0,.199f,2.841f,.199f);
                Done();
            }
        }
    }
}
