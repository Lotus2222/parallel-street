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
        static void Aquarium(){
            V p=new V(-3.331f,G(4.45f)+.762f,3.934f);
            Begin("AQ deep sleep",p.x,p.y,p.z,123);
            Transform machine=group;
            // Flared translucent shell, an inset display and a split ring stand.
            Tray(0,.072f,-.061f,1.074f,.131f,.869f,.367f,white);
            Pod(new V(0,.164f,-.136f),.482f,.166f,.372f,0x8281ba,gloss);
            Panel(0,.821f,-.351f,1.736f,1.324f,.829f,.294f,0xde68a8,gloss,.278f);
            Panel(0,.806f,-.082f,1.789f,1.389f,.48f,.241f,0xfce6ef,ceramic,.143f);
            Panel(0,.858f,.11f,1.534f,1.089f,.102f,.137f,0xb07399,ceramic);
            Panel(0,.873f,.143f,1.482f,1.017f,.072f,.124f,0x7897ac);
            Panel(0,.873f,.178f,1.421f,.969f,.071f,.109f,0x058bc8,tank);
            for(int j=-1;j<=1;j+=2){
                Panel(j*.655f,.262f,.173f,.228f,.139f,.078f,.058f,0xd64291,gloss);
                for(int k=0;k<5;k++)B(j*.655f+(k-2)*.031f,.262f,.216f,.011f,.076f,.017f,0x6e4778);
                for(int k=0;k<11;k++)B(j*.858f,.421f+k*.076f,-.369f,.028f,.016f,.208f,0x6d587b);
            }
            Panel(-.029f,.296f,.179f,.551f,.041f,.039f,.018f,ink);
            Pod(new V(.371f,.264f,.197f),.053f,.053f,.035f,lime,button);
            LeafMark(new V(0,1.413f,.128f),.038f,sky);
            for(int i=0;i<42;i++){
                float u=R(-.619f,.628f);
                Spray(new V(u,.412f,.229f),new V(.048f,R(.034f,.121f)+Mathf.Abs(u*u)*.293f,.039f),.017f,Pick(teal,0x26d779,0xb6e834));
            }
            for(int i=0;i<21;i++){
                float r=R(.005f,.019f);
                Pod(new V(R(-.654f,.647f),R(.52f,1.292f),.231f),r,r,r,0x8bf3ff,lit,7);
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
            Fish(machine,new V(-.184f,.893f,.289f),.342f,.263f,0);
            Fish(machine,new V(.207f,1.151f,.274f),.217f,.168f,1);
            Fish(machine,new V(.266f,.686f,.291f),.259f,.243f,2);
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
