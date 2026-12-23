using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static partial class SteamTown
    {
        // Dials face the approaching pedestrian (-Z). The shop sign has a second face uphill.
        static void Dial(V p,float r,int ink,bool roman){
            Tube(p+V.forward*(r*.206f),p-V.forward*r*.041f,r,soot,cast,42,-1,true);
            Tube(p,p-V.forward*r*.081f,r*.952f,gold,brass,48,-1,true);
            Tube(p-V.forward*r*.081f,p-V.forward*r*.103f,r*.858f,0xffd88c,lit,48,-1,true);
            V c=p-V.forward*r*.123f;
            Loop(c,V.right*r*.895f,V.up*r*.895f,.026f*r,gold,48);
            Loop(c,V.right*r*.571f,V.up*r*.571f,.009f*r,ink,48);
            for(int j=0;j<60;j++){
                float a=j*Mathf.PI/30;
                V v=new V(Mathf.Sin(a),Mathf.Cos(a),0);
                Edge(c+r*.824f*v,c+r*(j%5==0?.764f:.794f)*v,r*(j%5==0?.022f:.009f),ink,wood);
                if(j%5!=0)continue;
                V side=new V(v.y,-v.x,0);
                if(!roman){Edge(c+r*.728f*v,c+r*.611f*v,r*.049f,ink,wood);continue;}
                string face=new[]{"XII","I","II","III","IV","V","VI","VII","VIII","IX","X","XI"}[j/5];
                for(int i=0;i<face.Length;i++){
                    V o=c+v*r*.669f+(i-(face.Length-1)*.5f)*side*.08f*r;
                    V u=v*.071f*r,d=side*.032f*r;
                    if(face[i]=='I')Edge(o-u,o+u,.016f*r,ink,wood);
                    else{
                        Edge(o+u-d,o-u+(face[i]=='V'?V.zero:d),.014f*r,ink,wood);
                        Edge(o+u+d,o-u-(face[i]=='V'?V.zero:d),.025f*r,ink,wood);
                    }
                }
            }
            c-=V.forward*r*.022f;
            void Hand(float a,float l,float width){
                V dir=new V(Mathf.Sin(a),Mathf.Cos(a),0);
                V side=new V(dir.y,-dir.x,0);
                Quad(c-dir*.144f*r,c+dir*r*.264f-side*width*r,c+dir*l*r,c+dir*r*.264f+side*width*r,ink,wood);
                Edge(c-dir*.146f*r,c+dir*l*.825f*r,width*r*.62f,ink,wood);
            }
            Hand(-2.746f,.523f,.054f);Hand(-1.34f,.733f,.035f);
            Tube(c,c-V.forward*.067f*r,.068f*r,ink,wood,12,-1,true);
        }
        static void Gear(float radius,int teeth,int c){
            Loop(V.zero,V.right*radius,V.up*radius,radius*.078f,c,teeth*2);
            for(int j=0;j<teeth;j++){
                float a=j*Mathf.PI*2/teeth;
                V dir=new V(Mathf.Cos(a),Mathf.Sin(a),0);
                Edge(dir*radius,dir*(radius*1.163f),radius*.131f,c,brass);
                if(j%4==0)Edge(V.zero,dir*radius,.078f*radius,c,brass);
            }
            Tube(-V.forward*radius*.144f,V.forward*radius*.192f,radius*.19f,c,brass,12,-1,true);
        }
        static void Display(float x,float baseY,int item){
            if(item==2){
                for(int i=0;i<3;i++){
                    float u=x+.243f*(i-1);
                    B(u,baseY+.041f,.312f,.181f,.101f,.178f,0x493224,wood);
                    B(u,baseY+.288f,.297f,.019f,.521f,.026f,gold,brass);
                    Loop(new V(u,baseY+.476f,.37f),V.right*.038f,V.up*.056f,.011f,gold,16);
                    Tube(new V(u,baseY+.336f,.292f),new V(u,baseY+.336f,.409f),.101f,gold,brass,18,-1,true);
                    Tube(new V(u,baseY+.336f,.409f),new V(u,baseY+.336f,.423f),.077f,cream,lit,18,-1,true);
                }
                return;
            }
            float r=item==1?.29f:item==3?.219f:.196f;
            float cy=baseY+r+(item==3?.411f:.173f);
            int finish=item==1?0x3b3731:0x70371b;
            B(x,baseY+.072f,.324f,r*2.913f,.136f,.331f,finish,wood);
            B(x,baseY+.135f,.338f,r*2.73f,.039f,.353f,gold,brass);
            B(x,(baseY+cy)/2,.309f,r*1.78f,cy-baseY,.234f,finish,wood);
            for(int s=-1;s<=1;s+=2){
                float a=x+r*s;
                Tube(new V(a,baseY+.094f,.334f),new V(a,cy,.334f),r*.138f,gold,brass,8);
            }
            V p=new V(x,cy,.423f);
            Tube(p-V.forward*.202f,p,r*1.112f,finish,wood,28,-1,true);
            Tube(p,p+V.forward*.018f,r*.971f,gold,brass,28,-1,true);
            Tube(p+V.forward*.018f,p+V.forward*.032f,r*.869f,0xdfbd7a,lit,26,-1,true);
            V dir(float a)=>new V(Mathf.Cos(a),Mathf.Sin(a),0)*r;
            p+=V.forward*.044f;
            for(int i=0;i<12;i++){
                V d=dir(i*Mathf.PI/6);
                Edge(p+d*.64f,p+d*.811f,.012f,coal,wood);
            }
            Edge(p,p+dir(.485f+item*1.74f)*.718f,.014f,soot,wood);
            Edge(p,p+dir(2.169f+item*.253f)*.531f,.019f,soot,wood);
        }
        static void Clockmaker(){
            const float z=3.855f;
            Row("watch repair",-1,z,3.313f);
            B(0,3.391f,-3.61f,10.13f,8.77f,7.221f,0x7b432c,stock);
            Roof(10.13f,7.774f,3,old);
            for(int j=0;j<4;j++){
                float x=(j-1.5f)*2.447f;
                Sash(x,5.748f,.019f,1.504f,1.919f,j==1,true);
                if(j==2)WindowBox(x,4.729f,.262f);
            }
            B(0,4.221f,.181f,10.161f,.232f,.63f,stone,ashlar);
            B(0,3.733f,.172f,10.082f,.749f,.544f,0x163734,wood);
            B(0,3.365f,.271f,10.144f,.105f,.721f,gold,brass);
            B(0,4.014f,.186f,10.261f,.086f,.79f,0x796235,brass);
            B(0,3.712f,.468f,9.757f,.47f,.094f,0x356052,wood);
            for(int i=-4;i<=4;i++){
                float x=i*1.041f;
                B(x,3.781f,.53f,.054f,.563f,.166f,soot,cast);
                Edge(new V(x,3.551f,.55f),new V(x,4.012f,.779f),.061f,green,cast);
            }
            Box(new V(0,4.144f,.381f),V.right*5.241f,V.up*.048f,new V(0,-.146f,.43f),verdigris,copper);
            Gutter(-4.871f,7.77f,-1);
            for(int i=0;i<2;i++){
                float x=i==0?3.173f:-.138f;
                float bottom=i==0?.935f:.709f;
                B(x,bottom-.745f,.209f,3.266f,1.503f,.565f,0x1d4942,wood);
                B(x,bottom,.295f,3.358f,.157f,.746f,0x744725,wood);
                B(x,bottom+.096f,.319f,3.38f,.034f,.727f,gold,brass);
                for(int j=-1;j<=1;j++){
                    float u=x+j*1.061f;
                    B(u,bottom/2+1.558f,.068f,1.049f,3.128f-bottom,.138f,Pick(0xe48a3f,0xffb352,0xf49b3a),lit);
                    B(u,bottom-.368f,.503f,.96f,.574f,.055f,0x122e2c,wood);
                    B(u,bottom-.367f,.539f,.903f,.506f,.064f,0x23544a,wood);
                    B(u-.537f,2.066f,.42f,.073f,2.61f,.145f,green,wood);
                    for(int t=-1;t<=1;t++)B(u+.354f*t,2.889f,.416f,.021f,.617f,.062f,soot,cast);
                    if(j!=0||i==0)Display(u,bottom+.117f,i*3+j+1);
                }
                B(x,2.615f,.432f,3.32f,.063f,.133f,green,cast);
                B(x,3.213f,.407f,3.34f,.245f,.303f,green,wood);
                B(x,1.754f,.278f,3.286f,.064f,.282f,old,wood);
            }
            foreach(float x in new[]{-4.64f,-1.853f,1.542f,4.808f}){
                B(x,1.5f,.272f,.224f,3.834f,.576f,green,wood);
                B(x,1.49f,.574f,.126f,2.718f,.083f,0x2b5c4d,wood);
                B(x,3.187f,.32f,.36f,.184f,.633f,gold,brass);
            }
            Door(-3.12f,.029f,0x45362a,false);
            Fern(new V(-4.38f,-.31f,.576f),.981f);
            Hit(1.621f,1,.337f,6.94f,3.1f,.663f);
            Finish();
            // The bracket is anchored to the heavy corner mullion.
            Begin("CH guild clock",-1.713f,3.175f,3.716f);
            Dial(V.zero,.682f,0x312315,true);
            B(-.611f,.867f,.051f,2.107f,.087f,.142f,soot,cast);
            Tube(new V(.414f,.866f,.051f),new V(.501f,.866f,.051f),.088f,gold,brass,10,.052f,true);
            B(-1.126f,.03f,0,.984f,.096f,.158f,soot,cast);
            for(int j=-1;j<=1;j+=2)B(j*.294f,.725f,.059f,.054f,.339f,.072f,gold,brass);
            Loop(new V(-.895f,.547f,.044f),V.right*.231f,V.up*.302f,.027f,old);
            Tube(new V(0,-.632f,.033f),new V(0,-.851f,.033f),.079f,gold,brass,10,.021f,true);
            for(int j=-1;j<=1;j+=2)Tube(new V(0,j*.682f,.018f),new V(0,j*.739f,.018f),.104f,gold,brass,12,-1,true);
            Finish();
            Begin("CH second hand",-1.713f,3.175f,3.581f);
            B(0,.186f,0,.013f,.643f,.016f,0x8b2c19,wood);
            drive.clockHand=group;Finish();
            Begin("CH pendulum",-2.79f,G(z)+2.456f,z+.143f,90);
            Edge(V.zero,V.down*1.314f,.028f,gold,brass);
            Tube(V.down*1.3f,V.down*1.3f+V.forward*.092f,.16f,gold,brass,24,-1,true);
            drive.pendulum=group;Finish();
            Begin("CH escapement",-2.846f,G(z)+2.027f,z+.143f,90);
            Gear(.376f,20,0x92571f);
            drive.winding=group;Finish();
        }
        static void Lantern(V p,float s){
            V at(float a)=>p+V.up*s*a;
            Tube(at(-.393f),at(-.261f),.151f*s,soot,cast,8,.119f*s,true);
            Tube(at(-.26f),at(.25f),.127f*s,0xffdc81,bulb,6,.204f*s,true);
            Tube(at(.25f),at(.277f),.273f*s,gold,brass,12,-1,true);
            Tube(at(.277f),at(.441f),.274f*s,green,cast,8,.071f*s,true);
            Tube(at(.428f),at(.567f),.07f*s,gold,brass,8,.027f*s,true);
            for(int j=0;j<6;j++){
                float a=j*Mathf.PI/3;
                V direction=new V(Mathf.Cos(a),0,Mathf.Sin(a))*s;
                Edge(at(-.29f)+direction*.121f,at(.26f)+direction*.221f,.022f*s,soot);
            }
        }
        static void LampPost(float x,float z){
            Begin("CH lamp "+Mathf.RoundToInt(z),x,G(z),z);
            Tube(V.down*.094f,V.up*.613f,.166f,soot,cast,12,.144f,true);
            Tube(V.up*.576f,V.up*3.127f,.089f,green,cast,10,.052f);
            for(int i=0;i<5;i++){
                float y=new[]{.127f,.596f,.71f,2.78f,2.97f}[i];
                Tube(V.up*y,V.up*(y+.082f),i<2?.184f:.108f,i%2==0?old:soot,cast,12,-1,true);
            }
            B(0,2.811f,0,.793f,.053f,.073f,soot,cast);
            Lantern(V.up*3.44f,1.16f);
            Hit(0,1,0,.336f,2.65f,.336f);
            Finish();
        }
    }
}
