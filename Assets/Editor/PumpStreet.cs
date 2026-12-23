using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        const int ferrous=212, corroded=213, cement=214, coat=215, tin=216, rope=217,
                  filament=218,litPane=219,inkwork=220,blackout=221;
        const int pitchBlack=0x181615,wireBlack=0x272422,steelBlue=0x455155, fadedGreen=0x506c63,
                  ochre=0xbd803b, rustBrown=0x8b5036,oldRed=0x984033,bunker=0x837f70,
                  hotLamp=0xffbb6a,iceLamp=0x92caca,pulp=0xcbbda1;
        static void PumpStreet(string tag){
            StartKerbs();
            for(int side=-1;side<=1;side+=2)for(int j=-1;j<=3;j++){
                Lot(tag+" quarters "+side+" "+j,side,1.5f+11*j,4.147f);
                PumpHouse(side,j);
                Finish();
            }
            Begin(tag+" overhead");
            ValveGallery();
            Finish();
            Begin(tag+" service bridge");
            CatwalkSeven();
            Finish();
            EndKerbs();
            Begin(tag+" bulkhead",0,G(-14.62f),-14.62f);
            B(0,3.78f,-.53f,21.75f,10,1.06f,0x6c6354,cement);
            B(0,.09f,.13f,9.94f,.313f,.409f,0x423d34,ferrous);
            Strainer(At(0,3.413f,.218f),2.976f);
            for(int s=-1;s<=1;s+=2){
                V a=At(s*3.54f,-.45f,.31f);
                Riser(a,a+V.up*8,.248f,steelBlue,.978f,true);
            }
            Finish();
            Begin(tag+" extractor",0,G(-14.62f)+3.413f,-14.389f);
            Turbine(2.64f);
            group.gameObject.AddComponent<ShaftMachine>().rotor=true;
            Finish();
            PumpCity(tag);
        }
        static void Rivet(V p,V dir,float r=.028f){
            Tube(p-dir*r*.4f,p+dir*r*.47f,r,0x868075,ferrous,6,-1,true);
        }
        static void Mark(int tile,V p,V right,V up){
            float x=512*(tile%4),y=tile<16?256*(tile/4):1024+512*((tile-16)/4);
            float a=220+.75f*(x+4)/2048,b=220+.75f*(x+508)/2048;
            float t=1-(y+4)/2048,u=1-(y+(tile<16?252:508))/2048;
            int j=pts.Count;
            right*=.5f;up*=.5f;
            Quad(p-right+up,p+right+up,p+right-up,p-right-up,0xffffff,inkwork);
            ids[j]=new Vector2(a,t);ids[j+1]=new Vector2(b,t);
            ids[j+2]=new Vector2(b,u);ids[j+3]=new Vector2(a,u);
        }
        static void Plaque(int tile,float x,float y,float z,float w,float h){
            B(x,y,z,w+.026f,h+.026f,.052f,wireBlack,ferrous);
            Mark(tile,At(x,y,z+.03f),V.left*w,V.up*h);
        }
        static void Flange(V p,V dir,float r,int color,bool studs=true){
            float w=.024f+.091f*r;
            Tube(p-dir*w,p+dir*w,1.294f*r,color,ferrous,16,-1,true);
            Tube(p-dir*w*.15f,p+dir*w*.15f,1.304f*r,0x29211c,rope,16);
            if(!studs)return;
            V a=V.Cross(dir,Abs(dir.y)<.87f?V.up:V.forward).normalized,b=V.Cross(dir,a);
            for(int j=0;j<8;j++){
                V u=p+(Cos(j*PI/4)*a+Sin(j*PI/4)*b)*r*1.127f;
                Tube(u-dir*w*1.34f,u+dir*w*1.34f,.097f*r,0x918371,ferrous,6,-1,true);
            }
        }
        static void Riser(V a,V b,float r,int c,float gap,bool studs=false){
            V dir=(b-a).normalized;
            float length=(b-a).magnitude;
            Tube(a,b,r,c,coat,r>.23f?18:12,-1,true);
            for(float t=gap*.376f;t<length-r*.34f;t+=gap)Flange(a+dir*t,dir,r,Tone(c,.77f),studs);
        }
        // Sweep a round elbow with shared tangents instead of crossing cylinders.
        static void Elbow(V corner,V incoming,V outgoing,float bend,float radius,int tint,int count=10){
            V axis=V.Cross(incoming,outgoing).normalized;
            V origin=corner-incoming*bend+outgoing*bend;
            int k=pts.Count;
            for(int j=0;j<=count;j++){
                float t=.5f*PI*j/count;
                V sweep=incoming*Sin(t)-outgoing*Cos(t);
                for(int m=0;m<=14;m++){
                    V normal=sweep*Cos(m*tau/14)+axis*Sin(m*tau/14);
                    int v=k+j*15+m;
                    Pt(origin+sweep*bend+normal*radius,normal,tint,coat);
                    if(m>0&&j>0){Tri(v-16,v-1,v);Tri(v-16,v,v-15);}
                }
            }
        }
        static void Handwheel(V p,float r,int c,int arms=6){
            Tube(p-V.forward*r*.811f,p+V.forward*.03f,r*.167f,steelBlue,ferrous,12,-1,true);
            Loop(p,V.right*r,V.up*r,r*.084f,c,28);
            for(int j=0;j<arms;j++){
                float t=tau*j/arms;
                Tube(p,p+r*At(Cos(t),Sin(t),0),r*.047f,c,coat,7);
            }
            Rivet(p+V.forward*.038f,V.forward,r*.094f);
        }
        static void Manometer(V p,float r,int tile=16){
            Tube(p-V.forward*r*.395f,p,r,0x393631,ferrous,32,-1,true);
            Loop(p,V.right*r*.91f,V.up*r*.91f,r*.103f,0x9b8457,28);
            int j=pts.Count;
            void Vertex(float x,float y){
                Pt(p+At(x*r*.872f,y*r*.872f,r*.024f),V.forward,0xffffff,inkwork);
                ids[pts.Count-1]=new Vector2(220+.75f*((tile-16)*.25f+.125f-.124f*x),.375f+.124f*y);
            }
            Vertex(0,0);
            for(int i=0;i<=32;i++){Vertex(Cos(i*tau/32),Sin(i*tau/32));if(i>0)Tri(j,j+i,j+i+1);}
        }
        static void GuardLamp(V p,float size,int tint){
            V d=V.up*size;
            Tube(p-d*.519f,p+d*.519f,.263f*size,tint,filament,12,-1,true);
            for(int s=-1;s<=1;s+=2){
                Disc(p+d*.571f*s,.355f*size,.124f*size,wireBlack,ferrous,12);
                Loop(p+d*.235f*s,V.right*size*.326f,V.forward*size*.326f,.019f*size,wireBlack,12);
            }
            for(int j=0;j<6;j++){
                V u=p+Polar(tau*j/6)*.31f*size;
                Tube(u-d*.541f,u+d*.541f,.027f*size,0x474035,ferrous,5);
            }
        }
        static void PumpHouse(int side,int j){
            bool home=side==1&&j==0;
            int index=side>0?j+1:j+6;
            int paintwork=new[]{oldRed,fadedGreen,ochre,steelBlue,0x78685c,0x556b6b,0xae8437,0x874530,0x677967,0x6a6253}[index];
            float x=side>0?1.95f:.6f,y=G(x*side);
            B(0,3.041f,-1.68f,11,9.981f,3.36f,Tone(bunker,R(.76f,1.12f)),cement);
            B(0,.019f,.064f,10.97f,1.342f,.144f,0x565045,corroded);
            for(int s=-1;s<=1;s+=2){
                B(5.354f*s,3.594f,.139f,.292f,8.87f,.313f,0x524d45,ferrous);
                for(float h=.68f;h<7.5f;h+=1.216f){
                    B(5.355f*s,h,.298f,.241f,.294f,.067f,0x736456,corroded);
                    Rivet(At(5.355f*s,h,.337f),V.forward,.045f);
                }
            }
            // A half-storey of inhabited niches under the pipe rack.
            float ledge=3.52f+index%3*.224f;
            B(0,ledge,.263f,10.934f,.171f,.817f,0x4f4941,ferrous);
            for(int t=-2;t<=2;t++){
                float u=2.037f*t;
                Edge(At(u,ledge-.48f,.055f),At(u,ledge,.566f),.106f,0x463f34,corroded);
                int c=Pick(0x282627,0x151b19,0x5a4934,0x896043,0x443e37);
                if((index+t)%4==1){
                    for(int n=0;n<12;n++)Thin(u,ledge+.39f+n*.108f,.118f,1.746f,.077f,.171f,steelBlue,ferrous);
                }else{
                    B(u,ledge+1,.061f,1.767f,1.397f,.139f,paintwork,coat);
                    B(u,ledge+1,.158f,1.533f,1.106f,.068f,c,litPane);
                    for(int n=-2;n<=2;n++)Thin(u+n*.361f,ledge+1,.211f,.044f,1.149f,.069f,wireBlack);
                    Thin(u,ledge+1.165f,.214f,1.549f,.037f,.07f,wireBlack);
                }
            }
            V l=At(x,y+2.61f,.977f);
            Edge(l+V.up*.281f,l+At(0,.281f,-1),.072f,wireBlack);
            Edge(l+At(0,.681f,-.924f),l+At(0,.28f,-.127f),.045f,wireBlack);
            GuardLamp(l,.423f,side>0?hotLamp:0xffab55);
            Tube(l+V.up*.313f,l+V.up*.231f,.126f,paintwork,coat,16,.315f,true);
            PumpDoor(x,y,paintwork,home,index);
            float bay=x-2.988f;
            float level=G(bay*side);
            if(index==6||index==3||index==8||index==0)ServiceWindow(bay,level,paintwork,index);
            else ValveBench(bay,level,paintwork,index);
            float riser=x+1.563f;
            for(int k=0;k<(x<1?4:2);k++){
                float m=riser+.468f*k;
                float radius=(k==0?.187f:k==2?.224f:.121f);
                int c=k==1?0x756457:k==2?oldRed:paintwork;
                Riser(At(m,-.63f,.588f),At(m,7.56f,.588f),radius,c,1.612f,k==0);
                for(int n=0;n<4;n++)Thin(m,.581f+2*n,.265f,.124f,.118f,.588f,0x514535,ferrous);
                if(k==0){
                    B(m,1.156f,.685f,.482f,.407f,.317f,c,coat);
                    Handwheel(At(m,1.156f,.969f),.217f,oldRed,5);
                }
            }
            int sign=home?0:index==6?3:index==3?4:index==8?14:index==0?15:index%2==0?12:13;
            if(home)Plaque(0,x-.127f,y+.905f,.507f,.647f,.338f);
            else Plaque(sign,x+(index%3==0?-.25f:-.137f),y+.838f,.508f,.491f,.249f);
            if(x<1){
                float right=x+3.948f;
                B(right,1.553f,.183f,1.16f,2.835f,.384f,0x4f514b,coat);
                Plaque(index%2==1?19:18,right,1.98f,.414f,.952f,.952f);
                for(int m=0;m<8;m++)Thin(right,.558f+.091f*m,.409f,.91f,.041f,.072f,wireBlack,rope);
            }else{
                float u=-4.222f;
                B(u,1.61f,.165f,1.802f,3.385f,.336f,0x473e33,corroded);
                for(int n=-5;n<=5;n++)Thin(u+n*.152f,1.575f,.363f,.057f,3.348f,.063f,0x76746a,coat);
                for(int s=-1;s<=1;s+=2)Thin(u,1.437f+s*.93f,.405f,1.818f,.091f,.076f,0x41372e);
                Plaque(index==1?5:7,u,1.859f,.42f,1.189f,.479f);
            }
            for(int n=0;n<4;n++){
                float h=ledge-.237f-.056f*n,d=.77f+n*.037f;
                V a=At(-5.35f,h,d),b=At(-2.519f,h-.075f,d),c=At(2.978f,h,d),f=At(5.35f,h,d);
                Wire(a,b,.17f+.084f*n,.016f,wireBlack);Wire(b,c,.11f+.036f*n,.017f,wireBlack);
                Wire(c,f,.176f+n*.061f,.016f,wireBlack);
                if(n==0)foreach(V p in new[]{a,b,c,f}){
                    B(p.x,p.y-.067f,.415f,.167f,.287f,1.067f,0x665947,ferrous);
                    Tube(p-V.up*.264f,p+V.up*.076f,.047f,0x514136,ferrous,8,-1,true);
                }
            }
            if(j>=0&&side<0)PipeGarden(At(-3.876f,G(3.876f),.871f),index);
        }
        static void PumpDoor(float x,float y,int color,bool home,int index){
            // Welded steel door, cast rubber seal, dog hinges and a small lit port.
            int frame=index%3==0?0x764d35:0x3f413c;
            B(x,y+1.157f,.158f,1.829f,2.597f,.326f,frame,corroded);
            B(x,y+1.153f,.343f,1.529f,2.379f,.139f,pitchBlack,rope);
            B(x,y+1.153f,.435f,1.431f,2.24f,.091f,color,coat);
            for(int s=-1;s<=1;s+=2){
                B(x+s*.835f,y+1.122f,.363f,.178f,2.437f,.124f,Tone(frame,.85f),ferrous);
                for(int j=0;j<9;j++)Rivet(At(x+s*.833f,y+.134f+.269f*j,.427f),V.forward);
                B(x-.656f,y+1.153f+.686f*s,.53f,.394f,.116f,.105f,0x393838,ferrous);
                Tube(At(x-.71f,y+1.043f+.686f*s,.557f),At(x-.71f,y+1.289f+.686f*s,.557f),.06f,0x897865,ferrous,12,-1,true);
            }
            V p=At(x,y+1.673f,.55f);
            Tube(p-V.forward*.107f,p+V.forward*.047f,.358f,0x393630,ferrous,30,-1,true);
            Tube(p+V.forward*.046f,p+V.forward*.059f,.25f,index%3==0?0x453d34:0xe1ab62,litPane,28,-1,true);
            Loop(p+V.forward*.055f,V.right*.268f,V.up*.268f,.024f,0x8a7353,28);
            for(int k=0;k<12;k++)Rivet(p+At(.318f*Cos(k*PI/6),.318f*Sin(k*PI/6),.053f),V.forward,.019f);
            for(int t=-1;t<=1;t++){
                if(index%2==0)B(x+.129f*t,p.y,.631f,.023f,t==0?.504f:.436f,.032f,0x403831,ferrous);
                else B(x,p.y+t*.129f,.631f,t==0?.51f:.449f,.021f,.031f,wireBlack,ferrous);
                B(x,y+.305f+.102f*t,.506f,.982f,.051f,.061f,0x444038,corroded);
            }
            if(index%3==0)Handwheel(At(x+.331f,y+.937f,.643f),.221f,steelBlue,4);
            else{
                B(x+.489f,y+.989f,.505f,.157f,.395f,.087f,0x444038,ferrous);
                Tube(At(x+.48f,y+1.038f,.525f),At(x+.48f,y+1.038f,.641f),.051f,wireBlack,ferrous,10);
                Tube(At(x+.48f,y+1.038f,.641f),At(x+.182f,y+1.038f,.641f),.037f,0x95846a,ferrous,12,-1,true);
            }
            B(x,y-.046f,.387f,1.948f,.262f,.934f,0x666157,cement);
            B(x,y+.101f,.613f,1.606f,.042f,.412f,wireBlack,ferrous);
            for(int j=-6;j<=6;j++)Thin(x+.114f*j,y+.128f,.618f,.028f,.028f,.384f,0x928470);
            B(x+1.089f,y+1.366f,.216f,.215f,.371f,.188f,steelBlue,coat);
            for(int k=-1;k<=1;k++)Rivet(At(x+1.097f,y+1.355f+k*.098f,.337f),V.forward,.042f);
            if(home){
                B(x-.039f,y+2.338f,.443f,1.601f,.117f,.626f,fadedGreen,ferrous);
                B(x-1.161f,y+1.324f,.264f,.388f,.621f,.259f,oldRed,coat);
                B(x-1.161f,y+1.447f,.409f,.327f,.061f,.035f,pitchBlack,blackout);
                B(x-1.161f,y+1.274f,.405f,.234f,.077f,.031f,pulp,tin);
            }
        }
        static void ValveBench(float x,float y,int c,int id){
            B(x,y+1.655f,.161f,2.617f,2.71f,.321f,0x393732,corroded);
            for(int n=0;n<3;n++){
                float u=x-.926f+n*.314f;
                Riser(At(u,-.57f,.576f),At(u,3.311f,.576f),.114f,n==0?c:0x8d6c51,1.19f);
                B(u,y+1.242f,.62f,.269f,.326f,.262f,0x665a44,ferrous);
                Handwheel(At(u,y+1.242f,.84f),.127f,oldRed,4);
                Manometer(At(u,y+1.696f,.722f),.141f,n==1?17:16);
                if(n==1){
                    V pin=At(u,y+1.696f,.728f);
                    float angle=(127+8*id)*Deg2Rad;
                    Edge(pin,pin+At(.091f*Cos(angle),.091f*Sin(angle),0),.006f,oldRed,coat);
                }
            }
            B(x+.633f,y+1.435f,.425f,1.221f,1.773f,.346f,c,coat);
            Plaque(id%2==0?18:19,x+.621f,y+1.727f,.608f,.948f,.961f);
            for(int n=0;n<6;n++){
                float u=x+.239f+.156f*n;
                B(u,y+.837f,.619f,.084f,.417f,.077f,wireBlack,blackout);
                B(u,y+.818f+R(-.105f,.105f),.67f,.117f,.051f,.093f,0x9d8a72,ferrous);
                Disc(At(u,y+1.128f,.633f),.034f,.042f,n%3==1?0xd15a32:0x775828,filament,8);
            }
            V elbow=At(x+.237f,y+2.607f,.662f);
            Riser(elbow+V.up*.29f,At(elbow.x,3.573f,elbow.z),.124f,0x866544,.86f);
            Elbow(elbow,V.down,V.right,.29f,.124f,0x866544);
            V turn=elbow+V.right*1.204f;
            Riser(elbow+V.right*.29f,turn-V.right*.267f,.124f,0x866544,.84f);
            Elbow(turn,V.right,V.back,.267f,.124f,0x866544);
            Riser(turn-V.forward*.267f,turn-V.forward*.71f,.124f,0x866544,.253f);
        }
        static void ServiceWindow(float x,float y,int c,int id){
            B(x,y+1.685f,.166f,3.266f,3.56f,.346f,c,coat);
            B(x,y+1.591f,.354f,2.953f,1.598f,.082f,wireBlack,ferrous);
            for(int n=-2;n<=2;n++){
                float u=x+.558f*n;
                B(u,y+1.683f,.427f,.506f,1.286f,.069f,Tone(0xcb9456,R(.58f,1)),litPane);
                B(u,y+1.975f,.484f,.505f,.044f,.064f,wireBlack,ferrous);
                for(int m=0;m<4;m++)Thin(u,y+2.263f-.105f*m,.51f,.536f,.069f,.078f,0x635641,ferrous);
            }
            B(x,y+1.033f,.625f,3.13f,.124f,.67f,0x655440,corroded);
            for(int s=-1;s<=1;s+=2)Edge(At(x+s*1.219f,y+.374f,.314f),At(x+s*1.219f,y+1,.876f),.09f,steelBlue);
            if(id==0||id==3)MachineShop(x,y);
            else BeverageStand(x,y,id);
            Plaque(id==6?3:id==8?14:id==0?15:4,x,y+2.771f,.426f,1.659f,.505f);
            B(x,y+3.086f,.612f,3.269f,.115f,1.083f,0x544835,corroded);
            for(int j=-8;j<=8;j++)Thin(x+j*.181f,y+3.152f,.609f,.042f,.034f,1.082f,c,ferrous);
            for(int j=-4;j<=4;j++)Thin(x+j*.322f,y+.306f,.451f,.27f,.901f,.124f,Tone(c,R(.71f,1.21f)),coat);
        }
        static void MachineShop(float x,float y){
            // Toolboard, offset cylinders and gear stock behind a bench vise.
            B(x,y+1.663f,.568f,2.814f,1.136f,.111f,0x394441,ferrous);
            for(int j=-10;j<=10;j++)for(int i=0;i<7;i++)
                Thin(x+j*.123f,y+1.269f+i*.134f,.629f,.021f,.021f,.009f,wireBlack);
            Thin(x,y+2.136f,.664f,2.781f,.059f,.058f,0x493f35);
            for(int i=0;i<7;i++){
                V start=At(x-.187f+.208f*i,y+2.05f,.695f);
                float r=.079f-i*.004f;
                Tube(start-V.forward*.092f,start+V.forward*.035f,.023f,steelBlue,ferrous,8,-1,true);
                Loop(start,V.right*r*.78f,V.up*r*.78f,.017f,pulp,12);
                V end=start+At(.04f,-.593f+i*.045f,0);
                Edge(start-V.up*r*.72f,end,.039f,pulp,ferrous,.024f);
                V a=end-V.right*r*.67f,b=end+V.right*r*.67f;
                Edge(a,b,.031f,pulp);
                Edge(a,a-V.up*r,.028f,pulp);Edge(b,b-V.up*r,.028f,pulp);
            }
            B(x-.938f,y+1.182f,.794f,.636f,.176f,.316f,oldRed,coat);
            for(int s=-1;s<=1;s+=2){
                B(x-.938f+.177f*s,y+1.324f,.794f,.126f,.228f,.228f,oldRed,coat);
                B(x-.938f+.136f*s,y+1.427f,.794f,.092f,.081f,.275f,0x998c7c,ferrous);
            }
            V p=At(x-.523f,y+1.27f,.803f);
            Tube(p-V.right*.487f,p,.037f,0x938878,ferrous,10,-1,true);
            Tube(p-V.up*.145f,p+V.up*.07f,.016f,pulp,ferrous,8);
            for(int i=0;i<5;i++){
                V a=At(x+.097f+i*.268f,y+1.096f,.817f);
                for(int k=0;k<1+i%3;k++)Flange(a+V.up*(.04f+.073f*k),V.up,.091f,0x866846,false);
            }
        }
        static void BeverageStand(float x,float y,int id){
            if(id==6){
                V elbow=At(x+1.306f,y+1.749f,.723f);
                Riser(elbow-V.up*.662f,elbow-V.up*.15f,.036f,0x98764c,.376f);
                Elbow(elbow,V.up,V.left,.15f,.036f,0x98764c);
                Riser(elbow-V.right*.15f,elbow-V.right*.391f,.036f,0x98764c,.24f);
                Elbow(elbow-V.right*.464f,V.left,V.down,.073f,.036f,0x98764c);
                Tube(elbow+At(-.464f,-.073f,0),elbow+At(-.464f,-.184f,0),.046f,0x604737,ferrous,10,-1,true);
                Handwheel(elbow+At(-.197f,0,.068f),.081f,oldRed,5);
            }else{
                Thin(x,y+2.328f,.689f,3.073f,.059f,.058f,rustBrown);
                for(int j=-2;j<=2;j++){
                    float h=.79f-.065f*Abs(j+1);
                    Thin(x+j*.578f,y+2.323f-.5f*h,.691f,.564f,h,.036f,0x34485b,tin);
                    Thin(x+j*.578f,y+2.398f-h,.719f,.543f,.033f,.025f,pulp);
                }
                Mark(14,At(x,y+1.979f,.725f),V.left*.498f,V.up*.362f);
            }
            for(int n=0;n<10;n++){
                V p=At(x-1.301f+n*.17f,y+1.097f,.718f);
                float h=R(.177f,.39f);
                Tube(p,p+V.up*h,.069f,Pick(0x463c32,0xa7916d,0x72785a),tin,9,.067f,true);
                Disc(p+V.up*h,.079f,.046f,0x322920,ferrous,10);
                Disc(p+V.up*h*.55f,.071f,h*.316f,0xcbb795,tin,10);
            }
            for(int i=0;i<2;i++){
                V p=At(x+.799f+.187f*i,y+1.141f,.705f);
                Tube(p-V.up*.044f,p+V.up*.071f,.059f,pulp,tin,12,.076f,true);
                Disc(p+V.up*.071f,.068f,.005f,0x312b26,blackout,14);
                Loop(p+V.right*.082f,V.right*.031f,V.up*.042f,.008f,pulp,10);
            }
        }
        static void PipeGarden(V p,int id){
            // An improvised culture tray, with caps growing at different angles.
            B(p.x,p.y+.192f,p.z,1.587f,.531f,.669f,0x45594d,coat);
            B(p.x,p.y+.468f,p.z,1.451f,.046f,.599f,0x3f3023,cement);
            for(int k=-1;k<=1;k++)Thin(p.x+k*.611f,p.y+.208f,p.z+.34f,.066f,.529f,.043f,0x7f5636);
            for(int i=0;i<19;i++){
                float h=R(.103f,.58f);
                V a=p+At(-.61f+.209f*(i%7)+R(-.053f,.053f),.47f,-.207f+.196f*(i/7)),b=a+At(R(-.098f,.099f),h,R(-.045f,.045f));
                Tube(a,b,.019f,0xc3a474,tin,8,.032f);
                float r=R(.063f,.117f);
                Pod(b,r,.64f*r,r,Pick(0xb78a60,0xcfa47e,0x906442),tin,10);
                Disc(b-V.up*.027f,.787f*r,.018f,0xd7ba8b,tin,10);
            }
        }
    }
}
