using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Aero
    {
        // In an aquarium's frame the fish points along local +x. Each successive
        // section narrows toward the snout and carries a different tail amplitude.
        static void Fish(Transform frame,V at,float length,float travel,int id){
            Begin("AQ bannerfish "+id);
            group.SetParent(frame,false);group.localPosition=at;
            motion.Swim(group,travel);
            V F(float x,float y,float z)=>new V(x,y,z)*length;
            int start=pts.Count;
            int lemon=id%4==2?0xff8d0b:0xffdc24;
            for(int k=0;k<28;k++){
                float x=k/28f;
                V Body(int i,int j){
                    float s=(i+.012f)/28.024f,t=j*Mathf.PI/10;
                    float r=Mathf.Sqrt(4*s*(1-s))*(.811f+.194f*Mathf.Sin(s*3.14159f));
                    return F(-.272f+s*.788f,.021f-.051f*s+.292f*r*Mathf.Cos(t),.109f*r*Mathf.Sin(t));
                }
                for(int j=0;j<20;j++){
                    float a=x+.058f*Mathf.Cos((j+.5f)*Mathf.PI/10);
                    int c=a<.105f||a>.781f&&a<.878f||a>.356f&&a<.484f?0x122132:a<.472f?lemon:0xfffceb;
                    Quad(Body(k,j),Body(k+1,j),Body(k+1,j+1),Body(k,j+1),c,scales);
                }
            }
            Quad(F(-.188f,.008f,0),F(-.497f,.167f,0),F(-.465f,-.002f,0),F(-.512f,-.177f,0),lemon,scales);
            Face(F(.218f,.144f,0),F(-.243f,.449f,0),F(-.174f,.159f,0),lemon,scales);
            Face(F(-.114f,.299f,0),F(-.446f,.548f,0),F(-.249f,.405f,0),white,scales);
            Face(F(.062f,-.224f,0),F(-.205f,-.346f,0),F(-.185f,-.105f,0),lemon,scales);
            for(int s=-1;s<=1;s+=2){
                Face(F(.216f,.013f,s*.117f),F(.068f,-.041f,s*.188f),F(.162f,-.11f,s*.159f),lemon,scales);
                V iris=F(.391f,.026f,.074f*s);
                Pod(iris,.044f*length,.044f*length,.02f*length,lemon,scales,10);
                Pod(iris+F(0,0,.012f*s),.033f*length,.033f*length,.022f*length,0x041122,scales,10);
                Pod(iris+F(.007f,.012f,.033f*s),.01f*length,.01f*length,.006f*length,white,lit,7);
            }
            for(int i=start;i<pts.Count;i++){
                float tail=Mathf.Max(0f,.193f-pts[i].x/length);
                ids[i]=new Vector2(ids[i].x,.297f*length*tail*tail);
            }
            Done(false);
        }
        // A continuous rolled section runs from the back of the case over
        // the lip, into the glass pocket. All rings share the same corner arcs.
        static void Cabinet(){
            const int n=12;
            V[] last=null;
            void Ring(float w,float h,float r,float depth,int colour){
                V[] next=new V[4*(n+1)];
                for(int i=0;i<4;i++){
                    V center=new V((i==0||i==3?1:-1)*(w*.5f-r),.879f+(i<2?1:-1)*(h*.5f-r),depth);
                    for(int j=0;j<=n;j++){
                        float a=(i+(float)j/n)*Mathf.PI*.5f;
                        next[i*(n+1)+j]=center+new V(Mathf.Cos(a),Mathf.Sin(a),0)*r;
                    }
                }
                if(last!=null)for(int i=0;i<next.Length;i++){
                    int j=(i+1)%next.Length;
                    Quad(last[i],last[j],next[j],next[i],colour,ceramic);
                }else for(int i=0;i<next.Length;i++)Face(new V(0,.879f,depth),next[(i+1)%next.Length],next[i],colour,ceramic);
                last=next;
            }
            Ring(1.15f,.94f,.19f,-.742f,0x956587);
            Ring(1.24f,1.01f,.21f,-.718f,0xb37597);
            Ring(1.66f,1.305f,.238f,-.18f,0xe19bb3);
            Ring(1.734f,1.355f,.236f,.214f,0xffdae1);
            Ring(1.728f,1.346f,.227f,.312f,0xffe6e6);
            Ring(1.688f,1.31f,.21f,.368f,0xffedec);
            Ring(1.654f,1.29f,.198f,.392f,0xffe7e8);
            Ring(1.479f,1.025f,.158f,.394f,0xfce4e8);
            Ring(1.446f,.996f,.147f,.382f,0xe6bdd1);
            Ring(1.412f,.964f,.129f,.369f,0x92698b);
            Ring(1.388f,.946f,.119f,.344f,0x383751);
            Ring(1.386f,.944f,.118f,.299f,0x113147);
        }
        static void Aquarium(){
            V p=new V(-3.331f,G(4.45f)+.762f,3.934f);
            Begin("AQ deep sleep",p.x,p.y,p.z,123);
            Transform machine=group;
            // Flared translucent shell, an inset display and a split ring stand.
            Tray(0,.072f,-.061f,1.074f,.131f,.869f,.367f,white);
            Pod(new V(0,.164f,-.136f),.482f,.166f,.372f,0x8281ba,gloss);
            Cabinet();
            Panel(0,.879f,.28f,1.417f,.974f,.04f,.12f,0x058bc8,tank);
            for(int j=-1;j<=1;j+=2){
                Panel(j*.608f,.299f,.393f,.211f,.081f,.022f,.058f,0xd64291,gloss);
                for(int k=0;k<5;k++)B(j*.608f+(k-2)*.031f,.299f,.408f,.011f,.051f,.014f,0x6e4778);
                for(int k=0;k<11;k++)B(j*.805f,.475f+k*.076f,-.19f,.028f,.016f,.208f,0x6d587b);
            }
            Panel(-.029f,.302f,.395f,.551f,.041f,.039f,.018f,ink);
            Pod(new V(.371f,.298f,.393f),.053f,.053f,.035f,lime,button);
            LeafMark(new V(0,1.479f,.396f),.038f,sky);
            for(int i=0;i<42;i++){
                float u=R(-.619f,.628f);
                Spray(new V(u,.411f,.305f),new V(.048f,R(.034f,.121f)+Mathf.Abs(u*u)*.293f,.039f),.017f,Pick(teal,0x26d779,0xb6e834));
            }
            for(int i=0;i<21;i++){
                float r=R(.005f,.019f);
                Pod(new V(R(-.654f,.647f),R(.52f,1.292f),.305f),r,r,r,0x8bf3ff,lit,7);
            }
            Tray(.001f,.048f,.557f,1.135f,.094f,.369f,.073f,pearl);
            for(int i=0;i<14;i++)for(int j=0;j<4;j++){
                if(j==3&&i>=3&&i<=9)continue;
                B((i-6.5f)*.077f,.103f,.44f+j*.077f,.067f,.039f,.067f,i>11?0x90a4d9:white,ceramic);
            }
            Tray(-.038f,.105f,.671f,.519f,.039f,.074f,.018f,white);
            Pod(new V(-.774f,.069f,.517f),.101f,.073f,.172f,0xb7d1da);
            Pod(new V(-.774f,.094f,.519f),.089f,.056f,.146f,0x60bfea,gloss);
            Wire(new V(-.772f,.064f,.36f),new V(-.728f,.467f,-.369f),.119f,.011f,ink);
            Done();
            Transparent("liquid crystal",p,123);
            Panel(0,.879f,.357f,1.407f,.96f,.02f,.127f,0x1e99d8,acrylic);
            Gleam(new V(-.543f,1.252f,.383f),.076f);
            Done();
            // Flatten only the three images inside the tube. The air bubbles
            // keep full-depth fish, and the whole PC can be viewed side-on.
            var phosphor=new GameObject("AQ phosphor depth").transform;
            phosphor.SetParent(machine,false);
            phosphor.localPosition=new V(0,0,.316f);
            phosphor.localScale=new V(1,1,.05f);
            Fish(phosphor,new V(-.184f,.893f,.289f),.342f,.263f,0);
            Fish(phosphor,new V(.207f,1.151f,.274f),.217f,.168f,1);
            Fish(phosphor,new V(.266f,.686f,.291f),.259f,.243f,2);
        }
        static void Orb(V p,float radius,int index,bool populated=false,float sway=1f){
            Transparent("dew "+index,p);
            Transform sphere=group;
            Bubble(V.zero,radius,radius>.089f);
            Done();
            motion.Float(sphere,radius*sway);
            if(populated){
                Begin("AQ schooling "+index);
                group.SetParent(sphere,false);group.localPosition=V.zero;group.localRotation=Quaternion.Euler(0,index==1?145:181,0);
                Transform frame=group;
                Fish(frame,new V(0,.018f,0)*radius,radius*1.029f,radius*.312f,10+index*2);
                if(radius>.549f)Fish(frame,new V(.25f,-.372f,.08f)*radius,radius*.424f,radius*.351f,11+index*2);
            }
        }
        static void Air(){
            Random.InitState(9254);
            Orb(new V(-2.373f,1.929f,4.835f),.338f,1,true,.643f);
            Orb(new V(-2.465f,1.57f,4.123f),.108f,2);
            Orb(new V(-2.119f,2.558f,5.479f),.139f,3);
            Orb(new V(-1.529f,2.861f,6.619f),.214f,4);
            Orb(new V(-.483f,3.416f,9.276f),.118f,5);
            Orb(new V(1.617f,3.581f,13.981f),.466f,6);
            Orb(new V(1.316f,2.887f,12.616f),.122f,7);
            Orb(new V(-2.246f,.112f,27.713f),.343f,8,false,1.25f);
            Orb(new V(-1.836f,.757f,28.367f),.172f,9);
            Orb(new V(-1.384f,2.242f,30.367f),.224f,10);
            Orb(new V(-3.857f,-1.522f,59.453f),.747f,11,true,.709f);
            Orb(new V(-3.351f,-.334f,60.158f),.185f,12);
            Orb(new V(2.18f,-2.489f,61.42f),.385f,13);
            Orb(new V(1.511f,-1.805f,61.19f),.118f,14);
            Orb(new V(10.261f,-1.297f,71.57f),.519f,15);
            Orb(new V(8.212f,4.721f,87.52f),.566f,16);
            Swallowtail(new V(-3.468f,1.938f,3.551f),0,1.02f);
            Swallowtail(P(-2.66f,16.863f,.663f),1,.928f);
            Swallowtail(P(2.86f,45.46f,.673f),2,.982f);
        }
    }
}
