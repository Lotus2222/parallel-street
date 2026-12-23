using UnityEngine;
using V=UnityEngine.Vector3;


public static partial class BuildLane
{
    static partial class Rime
    {
        const int cast=120,fluted=121,snow=122,lit=123,iron=124,ice=125,traffic=126,tundra=127,bark=128,glassPane=129,bulb=130;
        const int steel=0x424947,rust=0x914831,ash=0x838887,white=0xf0f2f6;
        
        public static void Create(Transform root){
            Random.InitState(561182);
            Bastion(root);
            Basin(root);
            Buildings(root);
            Folder("RI   Heat and snow",root);
            Begin("RI   Scoured kerbs");
            Banks();
            Finish();
            Begin("RI   The bicycle in February",2.453f,G(4.57f),4.57f,-90);
            Roadster.Frost(white,snow);
            Drift(new V(-.636f,.796f,0),.149f,.014f,.056f);
            B(.641f,.762f,0,.274f,.024f,.274f,white,snow);
            Drift(new V(.641f,.775f,0),.146f,.054f,.142f);
            for(int i=-1;i<=1;i+=2){
                Tube(new V(.377f,1.103f,.24f*i),new V(.238f,1.105f,.275f*i),.016f,white,snow);
                B(.641f,.981f,.184f*i,.368f,.007f,.012f,white,snow);
                B(.641f+.184f*i,.981f,0,.012f,.007f,.368f,white,snow);
            }
            Finish();
            Begin("RI   Poplars");
            TreeAt(P(-3.32f,8.75f),6.6f,.26f);
            TreeAt(P(4.16f,24.3f),5.65f,-.69f);
            TreeAt(P(-3.65f,41.3f),5.33f,-.31f);
            Finish();
            Utilities();
            Snowfall(root);
        }
        
        // Smooth snow collars for both horizontal roofs and the graded street.
        static void Drift(V o,float a,float height,float b,bool slope=false,int count=13){
            int first=pts.Count;
            for(int r=0;r<4;r++){
                float t=r*.437f+.187f,rad=1-.317f*r,up=Mathf.Sin(t);
                for(int i=0;i<count;i++){
                    float p=i*2*Mathf.PI/count,ripple=R(.89f,1.106f);
                    float x=Mathf.Sin(p)*rad,z=Mathf.Cos(p)*rad;
                    float y=(1-rad*rad)*(1-rad*rad);
                    V v=new V(x*a*ripple,y*height*R(.87f,1.06f),z*b*ripple);
                    if(r==0)v.y=-.01f;
                    if(slope)v.y-=.072f*v.z;
                    V n=new V(4*x*(1-rad*rad)/a,1/height,4*z*(1-rad*rad)/b).normalized;
                    Pt(o+v,n,Tone(white,.84f+.16f*up),snow);
                    if(r==0)continue;
                    int j=first+r*count+i,k=first+r*count+(i+1)%count;
                    Tri(j-count,k-count,j);Tri(j,k-count,k);
                    if(r==3&&i>0&&i<count-1)Tri(first+r*count,j,k);
                }
            }
        }
        
        static void TreeAt(V o,float height,float lean){
            void Branch(V p,V v,float rad,int depth){
                V mid=p+v*.48f+new V(R(-.08f,.08f),0,R(-.084f,.084f))*v.magnitude;
                V tip=p+v;
                Tube(p,mid,rad,0x403c37,bark,depth>2?7:4,rad*.78f);
                Tube(mid,tip,rad*.78f,0x4a4641,bark,depth>2?7:4,rad*.47f);
                if(v.y<v.magnitude*.86f&&depth>=1)Tube(p+V.up*rad,mid+V.up*rad*.87f,rad*.48f,white,snow,5,rad*.28f);
                if(depth<=0)return;
                float a=R(0,6.28f);
                for(int i=0;i<3;i++){
                    float angle=a+2.1f*i;
                    V dir=new V(Mathf.Sin(angle),R(.14f,.82f),Mathf.Cos(angle));
                    V reach=(dir.normalized*R(.5f,1.05f)+v.normalized*.86f).normalized;
                    Branch(i==2?mid:tip,reach*R(.48f,.81f)*v.magnitude,rad*R(.38f,.62f),depth-1);
                }
            }
            V foot=o-V.up*.23f;
            V point=o+new V(lean*.35f,height*.317f,.12f);
            Tube(foot,point,height*.022f,0x484139,bark,9,height*.017f);
            Branch(point,new V(lean,.33f*height,-.17f),height*.0177f,4);
            for(int j=0;j<7;j++){
                float a=j*2.4f;
                Branch(V.Lerp(foot,point,.68f+.051f*j),height*new V(Mathf.Sin(a)*.163f,R(.105f,.25f),.128f*Mathf.Cos(a)),height*R(.004f,.009f),3);
            }
            Drift(o,.67f,.56f,.79f);
        }
        
        static void Mains(V a,V b,float r,int c,bool rings=true){
            Tube(a,b,r,c,iron,14,-1,true);
            if(Mathf.Abs(a.y-b.y)<Mathf.Abs(a.z-b.z)+Mathf.Abs(a.x-b.x))Tube(a+V.up*(r*.84f),b+V.up*(r*.84f),r*.496f,white,snow,9,-1,true);
            if(!rings)return;
            V axis=(b-a).normalized;
            for(float t=.7f;t<V.Distance(a,b)-.34f;t+=2.37f)
                Tube(a+t*axis,a+(t+.063f)*axis,r*1.044f,0x565450,iron,12);
        }
        
        static void Utilities(){
            Begin("RI   District heat loop");
            foreach(float level in new[]{.59f,.977f}){
                V low=P(-2.63f,-7.26f,level),bend=P(-2.63f,7.16f,level);
                Mains(low,bend,.168f,0x86857e);
                Mains(low,low-V.right*2.41f,.168f,0x7a756d);
                Mains(bend,bend-V.right*1.42f,.168f,0x8e867b);
                V next=P(2.83f,12.3f,level),end=P(2.83f,26.29f,level);
                V left=P(2.83f,15.57f,level),right=P(2.83f,19.03f,level);
                // Two insulated risers at either side of the yard entrance.
                float delta=level>.7f?-.203f:.203f;
                left.z+=delta;right.z-=delta;
                V a=new V(left.x,G(17.3f)+level+2.59f,left.z),b=new V(right.x,a.y,right.z);
                Arch(.156f,0xa49b88,.406f,next,left,a,b,right,end);
                Mains(next,next+V.right*2.56f,.156f,ash);
                Mains(end,end+V.right*4.54f,.156f,ash);
            }
            for(int s=-1;s<=1;s+=2){
                for(float z=s<0?-7.18f:12.64f;z<(s<0?7.2f:26.4f);z+=3.9f){
                    if(s>0&&z>15&&z<19.38f)continue;
                    V t=P(s<0?-2.63f:2.83f,z,.54f);
                    B(t.x,t.y-.42f,z,.62f,.61f,.46f,ash,cast);
                    B(t.x,t.y+.093f,z,.068f,.81f,.18f,steel,iron);
                    for(int j=0;j<2;j++){
                        B(t.x,t.y-.133f+.39f*j,z,.48f,.052f,.24f,rust,iron);
                        B(t.x,t.y+.022f+.39f*j,z,.362f,.255f,.094f,steel,iron);
                    }
                }
            }
            Hit(-2.75f,.69f,-.05f,.63f,2.2f,14.89f);
            Hit(2.84f,-.69f,13.98f,.45f,2.47f,3.97f);
            Hit(2.84f,-.69f,22.56f,.45f,2.97f,7.78f);
            // A pair of cloth-wrapped service cables between the houses.
            for(int i=0;i<3;i++){
                float z=8.26f+i*.121f;
                Wire(P(-4.56f,z,7.87f),P(4.37f,z-2.37f,6.45f),1.34f+.314f*i,i==0?.023f:.012f,0x313538);
            }
            Wire(P(4.95f,31.4f,6.83f),P(-5.61f,37.2f,6.43f),1.17f,.021f);
            Wire(P(4.95f,31.4f,6.72f),P(-5.61f,37.2f,6.27f),1.46f,.012f);
            Finish();
        }
    }
}
