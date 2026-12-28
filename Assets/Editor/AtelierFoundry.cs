using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void AtelierFoundry(Transform root)=>SteamTown.AtelierWorks(root);

    static partial class SteamTown
    {
        const int enamel=0x23635b, gunmetal=0x343d3d, bronze=0xb36a31, edgeGold=0xe3ab55;

        public static void AtelierWorks(Transform root){
            Folder("56   Shift bell and pumping works",root);
            Row("AT 425 regulator gear",1,24.619f,3.692f);
            ValveBank();
            Finish();
            Begin("CH AT 425 slide bars");
            EngineBed();
            Finish();
            Begin("CH AT 425 inspection gallery");
            InspectionWalk();
            Finish();
            Begin("CH AT 425 shift bell",14.72f,7.6745f,83.92f);
            ShiftBell();
            Finish();
        }

        // In the governor house's own wall coordinates, +z points into the lane.
        // Retain the stems, handles and original pressure dial in front of these castings.
        static void ValveBank(){
            const float plane=.547f;
            for(int j=0;j<3;j++){
                float x=.429f+j*1.108f, pipe=j==1?.245f:.136f, barrel=pipe+.065f;
                V p=new V(x,1.677f,plane);
                int shell=j==1?bronze:enamel;
                Tube(p-V.up*.132f,p+V.up*.132f,barrel,shell,cast,24);
                for(int s=-1;s<=1;s+=2){
                    V v=V.up*s;
                    Tube(p+v*.132f,p+v*.223f,barrel,shell,cast,24,pipe+.022f);
                    Tube(p+v*.223f,p+v*.264f,pipe+.022f,gold,brass,24);
                    Tube(p+v*.264f,p+v*.294f,pipe+.022f,soot,cast,24,pipe-.004f);
                }
                // A packed gland, hexagonal follower and square stem lock.
                V Stem(float z)=>new V(x,p.y,z);
                Tube(Stem(.618f),Stem(.868f),.158f,shell,cast,20,.112f);
                Tube(Stem(.855f),Stem(.889f),.171f,bronze,brass,20,-1,true);
                Tube(Stem(.889f),Stem(.932f),.097f,edgeGold,brass,6,.081f,true);
                for(int i=0;i<6;i++){
                    float t=i*Mathf.PI/3;
                    V a=Stem(.883f)+new V(Mathf.Cos(t),Mathf.Sin(t),0)*.137f;
                    Tube(a,a+V.forward*.025f,.017f,gunmetal,cast,6,-1,true);
                }
                Tube(Stem(.989f),Stem(1.047f),.082f,old,brass,6,.074f,true);
                // A continuous rolled grip around the 22 joints of the old rim.
                int start=pts.Count;
                for(int i=0;i<44;i++){
                    float a=i*Mathf.PI/22;
                    V radial=new V(Mathf.Cos(a),Mathf.Sin(a),0);
                    for(int k=0;k<12;k++){
                        float b=k*Mathf.PI/6;
                        V n=radial*Mathf.Cos(b)+V.forward*Mathf.Sin(b);
                        Pt(Stem(1.014f)+radial*.217f+n*.035f,n,j==1?0xba3c21:0x99522e,brass);
                        int l=start+12*i,r=start+12*((i+1)%44),next=(k+1)%12;
                        Joint(l+k,r+k,r+next,l+next);
                    }
                }

                // Tie the riser back to the green mounting plate on each side of the wheel.
                foreach(float y in new[]{.546f,2.722f}){
                    V a=new V(x,y,plane);
                    B(x,y,.214f,pipe*2+.226f,.206f,.076f,gunmetal,cast);
                    B(x,y,.356f,.122f,.113f,.26f,enamel,cast);
                    Tube(a-V.up*.041f,a+V.up*.041f,pipe+.017f,bronze,brass,24,-1,true);
                    for(int s=-1;s<=1;s+=2){
                        V bolt=new V(x+s*(pipe+.063f),y,.236f);
                        Tube(bolt,bolt+V.forward*.048f,.027f,gold,brass,6,-1,true);
                    }
                }
            }
            V tap=new V(1.537f,2.446f,.768f);
            Tube(tap,tap+V.forward*.118f,.102f,old,copper,16,.139f);
            Tube(tap+V.forward*.042f,tap+V.forward*.074f,.129f,gold,brass,8,-1,true);

            // Armoured sight glass on the small inlet. A narrow enamel scale
            // sits beside the level, leaving the water line visible at an angle.
            const float u=.917f;
            V Level(float y)=>new V(u,y,.727f);
            foreach(float y in new[]{1.199f,2.618f}){
                Tube(new V(.508f,y,plane),new V(u,y,plane),.041f,bronze,copper,12);
                Tube(new V(u,y,.51f),Level(y),.058f,bronze,brass,12,-1,true);
                Tube(Level(y-.084f),Level(y+.084f),.088f,bronze,brass,8,-1,true);
                Tube(Level(y),Level(y)+V.forward*.099f,.041f,gunmetal,cast,6,-1,true);
            }
            B(u+.085f,1.91f,.677f,.177f,1.416f,.036f,cream,brass);
            Tube(Level(1.271f),Level(1.979f),.039f,0x469485,glass,12);
            Tube(Level(1.979f),Level(2.008f),.039f,cream,bulb,12);
            Tube(Level(2.008f),Level(2.552f),.039f,0xa5b6a6,glass,12);
            for(int i=0;i<=20;i++){
                float length=i%5==0?.094f:.052f;
                B(u+.157f-length*.5f,1.356f+.055f*i,.698f,length,.009f,.012f,coal,cast);
            }
            for(int s=-1;s<=1;s+=2){
                V d=new V(.063f*s,0,.041f);
                Tube(Level(1.253f)+d,Level(2.561f)+d,.009f,gold,brass,6);
            }

            // Vent at the existing jet (3.136, G(23.941)+2.844, 23.941).
            V vent=new V(-.678f,2.893f,.556f);
            V bend=vent+new V(.133f,-.138f,0);
            Tube(bend-V.up*.133f,new V(.38f,bend.y-.133f,vent.z),.045f,bronze,copper,14);
            Bend(bend,V.down*.133f,V.left*.133f,.045f,bronze);
            Tube(bend-V.right*.133f,vent,.045f,bronze,copper,14,.071f);
            Tube(vent-V.up*.041f,vent,.082f,gold,brass,14,-1,true);
            Tube(vent-V.up*.002f,vent+V.up*.005f,.055f,coal,cast,14,-1,true);
            V ferrule=new V(.213f,bend.y-.133f,vent.z);
            Tube(ferrule-V.right*.03f,ferrule+V.right*.03f,.073f,soot,cast,8,-1,true);
        }

        // A continuous section, including the return surface of the bore.
        // Used by the rod packing and the flared, hollow skirt of the bell.
        static void TurnCasting(V origin,V axis,int cuts,params (float h,float r,int col,int kind)[] section){
            V a=V.Cross(axis,V.forward),b=V.Cross(axis,a);
            V Ray(int i)=>a*Mathf.Cos(i*(2*Mathf.PI/cuts))+b*Mathf.Sin(i*(2*Mathf.PI/cuts));
            V Point(int i,V direction)=>origin+axis*section[i].h+direction*section[i].r;
            for(int i=0;i<cuts;i++){
                V u=Ray(i),v=Ray((i+1)%cuts);
                for(int j=1;j<section.Length;j++)
                    Quad(Point(j-1,u),Point(j-1,v),Point(j,v),Point(j,u),section[j].col,section[j].kind);
            }
        }

        static void EngineBed(){
            const float y=-3.752f,z=74.231f;
            // SteamTime puts the crosshead centre in [8.429,12.129].
            // A rail starts beyond the rim (8.444), with 12 mm over the shoe.
            for(int s=-1;s<=1;s+=2){
                B(11.172f,y+s*.458f,z,5.266f,.066f,.712f,edgeGold,brass);
                B(11.213f,y+s*.594f,z,5.344f,.214f,.844f,enamel,cast);
                B(11.183f,y+s*.683f,z,5.348f,.068f,.936f,gunmetal,cast);
                for(int j=0;j<5;j++){
                    V bolt=new V(8.796f+j*1.177f,y+s*.569f,z-.407f);
                    Tube(bolt,bolt+V.back*.067f,.064f,gold,brass,6,-1,true);
                }
            }
            foreach(float x in new[]{9.26f,11.341f,13.312f}){
                B(x,y-.993f,z,.268f,.576f,.696f,green,cast);
                B(x,y,74.708f,.171f,1.422f,.193f,gunmetal,cast);
            }
            TurnCasting(new V(0,y,z),V.right,20,
                (13.963f,.214f,soot,cast),(13.264f,.214f,soot,cast),
                (13.264f,.328f,edgeGold,brass),(13.369f,.328f,bronze,brass),
                (13.434f,.281f,gold,brass),(13.632f,.31f,green,cast),
                (13.764f,.468f,enamel,cast),(13.764f,.829f,gunmetal,cast),
                (13.817f,.894f,gold,brass),(13.97f,.894f,green,cast));
            for(int i=0;i<10;i++){
                float a=(i+.5f)*Mathf.PI/5;
                V p=new V(13.698f,y+.704f*Mathf.Sin(a),z+.704f*Mathf.Cos(a));
                Tube(p,p+V.right*.117f,.071f,bronze,brass,6,-1,true);
            }

            // Shoe castings seat the original two columns on the lower quay.
            B(13.944f,-5.306f,z,10.563f,.636f,1.547f,green,cast);
            B(13.944f,-5.513f,z,10.664f,.116f,1.779f,bronze,brass);
            float[] feet={9.26f,14.002f,17.79f};
            B(feet[0],-7.207f,74.3f,.747f,3.474f,1.806f,soot,cast);
            for(int j=0;j<feet.Length;j++){
                float x=feet[j];
                B(x,-9.181f,74.3f,1.654f,.516f,2.49f,0x836b50,ashlar);
                B(x,-8.883f,74.3f,1.387f,.216f,2.194f,gunmetal,cast);
                B(x,-8.676f,74.3f,.963f,.223f,2.045f,green,cast);
                B(x,-7.141f,73.396f,.311f,2.904f,.153f,enamel,cast);
                B(x,-5.768f,74.3f,1.103f,.306f,2.061f,green,cast);
                B(x,-5.947f,74.3f,1.124f,.084f,2.094f,bronze,brass);
                if(j==0)continue;
                // Open spandrels leave the hall's lit windows visible between the piers.
                float centre=(x+feet[j-1])*.5f,r=(x-feet[j-1])*.5f-.355f;
                V ArchPoint(int i,float h=0)=>new V(centre-(r+h)*Mathf.Cos(i*Mathf.PI/24),-7.271f+(1.604f+h)*Mathf.Sin(i*Mathf.PI/24),73.331f);
                V depth=V.forward*.266f;
                for(int k=0;k<=24;k+=24){
                    V foot=ArchPoint(k);
                    B(foot.x,foot.y,73.492f,.363f,.197f,.457f,gunmetal,cast);
                    B(foot.x,foot.y+.062f,73.492f,.389f,.058f,.471f,bronze,brass);
                }
                for(int i=0;i<24;i++){
                    V a=ArchPoint(i,-.109f),b=ArchPoint(i+1,-.109f);
                    V c=ArchPoint(i+1,.109f),d=ArchPoint(i,.109f);
                    Quad(a,d,c,b,enamel,cast);
                    Quad(a+depth,b+depth,c+depth,d+depth,green,cast);
                    Quad(d,d+depth,c+depth,c,enamel,cast);
                    Quad(a,b,b+depth,a+depth,green,cast);
                    if(i==4||i==20)Edge(d,new V(d.x,-5.521f,73.482f),.109f,green,cast);
                }
            }

            // The upper stays share the diagonal bolts, leaving the lower seats free.
            for(int i=1;i<=2;i++){
                float a=(i+.5f)*Mathf.PI*.5f;
                V v=new V(0,y-1.197f*Mathf.Cos(a),z+1.197f*Mathf.Sin(a));
                Tube(v+V.right*14.716f,v+V.right*18.322f,.055f,0x90714c,brass,8);
            }

            // Split pedestal behind the rotating hub. Its front lip clears the rear face at z=74.912.
            B(3.559f,-4.416f,75.465f,1.858f,.283f,.956f,green,cast);
            Tube(new V(3.559f,y,75.016f),new V(3.559f,y,75.873f),.637f,enamel,cast,18,-1,true);
            B(3.559f,y,75.452f,1.774f,.139f,.937f,gold,brass);
            for(int s=-1;s<=1;s+=2){
                float x=3.559f+s*2.131f;
                B(x,-8.483f,75.35f,1.042f,.292f,.871f,green,cast);
                B(x,-8.311f,75.35f,.829f,.124f,.76f,bronze,brass);
            }

            // Continue the exhaust elbow up to its original relief jet.
            V stack=new V(17.39f,0,74.14f);
            foreach(float h in new[]{-1.976f,.817f}){
                V p=stack+V.up*h;
                Tube(p-V.up*.083f,p+V.up*.083f,.437f,bronze,brass,14,-1,true);
                Tube(p-V.up*.021f,p+V.up*.021f,.459f,soot,cast,14,-1,true);
            }
            Tube(stack+V.up*1.079f,stack+V.up*2.217f,.146f,green,cast,14,.105f);
            Tube(stack+V.up*2.146f,stack+V.up*2.309f,.135f,gold,brass,14,.227f,true);
            Tube(stack+V.up*2.305f,stack+V.up*2.327f,.179f,coal,cast,14,-1,true);
        }

        static void InspectionWalk(){
            const float left=-3.386f,right=16.789f,deck=2.047f,front=75.913f;
            float middle=(left+right)*.5f,span=right-left;
            B(middle,deck-.091f,76.621f,span,.182f,1.529f,gunmetal,cast);
            B(middle,deck-.196f,front,span+.064f,.169f,.154f,enamel,cast);
            B(middle,deck-.132f,front-.088f,span+.058f,.047f,.056f,bronze,brass);

            // Each cantilever returns to a brick pier, not the glazing.
            for(int i=0;i<=5;i++){
                float x=-3.054f+i*3.726f;
                B(x,1.148f,77.323f,.312f,1.438f,.23f,gunmetal,cast);
                B(x,1.756f,76.626f,.228f,.236f,1.836f,green,cast);
                Edge(new V(x,.549f,77.29f),new V(x,1.722f,75.991f),.146f,green,cast);
                B(x,1.793f,75.786f,.264f,.295f,.204f,enamel,cast);
                Tube(new V(x,1.787f,75.712f),new V(x,1.787f,75.639f),.078f,gold,brass,8,-1,true);
            }
            void Rail(float x0,float x1,int n){
                for(int j=0;j<=n;j++){
                    float x=Mathf.Lerp(x0,x1,(float)j/n);
                    B(x,deck+.529f,front,.073f,1.103f,.079f,green,cast);
                    B(x,deck+.088f,front,.13f,.195f,.127f,gunmetal,cast);
                }
                B((x0+x1)*.5f,deck+.483f,front,x1-x0,.045f,.051f,enamel,cast);
                B((x0+x1)*.5f,deck+1.062f,front,x1-x0+.088f,.081f,.096f,bronze,brass);
            }
            const float cx=-2.143f,ladder=75.521f;
            Rail(left,cx-.443f,1);
            Rail(cx+.443f,right,12);
            foreach(float x in new[]{left,right}){
                B(x,deck+.483f,76.704f,.053f,.051f,1.634f,green,cast);
                B(x,deck+1.062f,76.704f,.088f,.074f,1.634f,bronze,brass);
                B(x,deck+.536f,77.328f,.073f,1.108f,.079f,green,cast);
            }
            // A caged ladder rises from the stone plinth. Leave a real break in the top rail.
            for(int s=-1;s<=1;s+=2){
                float x=cx+.341f*s;
                B(x,-2.717f,ladder,.065f,11.742f,.091f,gunmetal,cast);
                Edge(new V(x,3.11f,ladder),new V(cx+.443f*s,3.11f,front),.064f,bronze,brass);
            }
            for(int j=0;j<5;j++){
                float y=-7.661f+j*2.31f;
                B(-3.054f,y,76.443f,.124f,.146f,1.929f,green,cast);
                B(-2.426f,y,ladder+.061f,1.352f,.109f,.097f,enamel,cast);
                Edge(new V(-3.054f,y-.569f,77.393f),new V(-3.054f,y,75.571f),.062f,gunmetal,cast);
            }
            for(int j=0;j<35;j++)B(cx,-8.243f+j*.30f,ladder,.682f,.042f,.056f,j%5==4?bronze:gunmetal,cast);
            V Hoop(int i,float y)=>new V(cx+.398f*Mathf.Cos(i*Mathf.PI/10),y,ladder-.706f*Mathf.Sin(i*Mathf.PI/10));
            for(int k=0;k<7;k++){
                float y=-6.014f+k*1.481f;
                for(int i=0;i<10;i++)Edge(Hoop(i,y),Hoop(i+1,y),.059f,green,cast);
            }
            for(int i=1;i<=9;i+=2)Edge(Hoop(i,-6.015f),Hoop(i,2.884f),.033f,green,cast);

            // Exhaust isolation valve within reach of the gallery's eastern end.
            V valve=new V(17.39f,2.254f,76.473f);
            Tube(valve,valve+V.up*.46f,.302f,enamel,cast,14,.167f);
            Tube(valve+V.up*.437f,valve+V.up*.558f,.244f,bronze,brass,14,-1,true);
            V hub=valve+V.up*.841f;
            Tube(valve+V.up*.53f,hub+V.up*.095f,.057f,gold,brass,8,-1,true);
            Loop(hub,V.right*.389f,V.forward*.389f,.048f,0xab4826,20);
            for(int i=0;i<3;i++){
                float a=i*Mathf.PI/3;
                V d=new V(Mathf.Cos(a),0,Mathf.Sin(a))*.383f;
                Edge(hub-d,hub+d,.047f,gunmetal,cast);
            }
        }

        static void ShiftBell(){
            // The monitor roof is 3.257 m deep. Seat both side frames on it.
            for(int s=-1;s<=1;s+=2){
                float x=1.071f*s;
                B(x,.086f,0,.453f,.225f,2.759f,gunmetal,cast);
                B(x,2.456f,0,.276f,.259f,2.285f,green,cast);
                for(int t=-1;t<=1;t+=2){
                    float z=.949f*t;
                    B(x,.295f,z,.326f,.239f,.342f,bronze,brass);
                    B(x,1.46f,z,.168f,2.318f,.191f,enamel,cast);
                    Edge(new V(x,1.996f,z),new V(.533f*s,2.616f,z),.098f,green,cast);
                    Edge(new V(x,1.74f,z),new V(x,2.429f,.27f*t),.113f,green,cast);
                }
            }
            Tube(new V(-1.249f,2.364f,0),new V(1.249f,2.364f,0),.101f,gold,brass,12,-1,true);
            B(0,2.362f,0,1.198f,.263f,.277f,0x714726,wood);
            Tube(V.up*2.024f,V.up*2.266f,.127f,gunmetal,cast,12);
            // Rolled sound bow and a recessed clapper, visible from the quay below.
            TurnCasting(V.zero,V.up,24,
                (1.979f,.062f,coal,cast),(1.861f,.243f,old,cast),
                (1.307f,.371f,old,cast),(1.071f,.552f,old,cast),
                (1.036f,.669f,bronze,brass),(1.129f,.669f,edgeGold,brass),
                (1.214f,.537f,gold,brass),(1.413f,.436f,bronze,brass),
                (1.912f,.343f,bronze,brass),(1.946f,.364f,edgeGold,brass),
                (2.049f,.306f,bronze,brass),(2.102f,.089f,gold,brass));
            Tube(V.up*.769f,V.up*2.041f,.066f,gunmetal,cast,10);
            Tube(V.up*.714f,V.up*.806f,.094f,bronze,brass,10,.156f,true);
            Tube(V.up*.806f,V.up*.931f,.156f,gold,brass,10,.063f);
            B(0,2.634f,0,2.572f,.197f,2.333f,gunmetal,cast);
            B(0,2.776f,0,2.883f,.126f,2.65f,bronze,brass);
            V Hip(int i,float h,float x,float z)=>new V((i==1||i==2?1:-1)*x,h,i<2?-z:z);
            for(int i=0;i<4;i++){
                V a=Hip(i,2.836f,1.445f,1.329f),b=Hip(i,3.069f,.958f,.862f),c=Hip(i,3.907f,.152f,.138f);
                int j=(i+1)%4;
                V d=Hip(j,2.836f,1.445f,1.329f),e=Hip(j,3.069f,.958f,.862f),f=Hip(j,3.907f,.152f,.138f);
                Quad(a,b,e,d,verdigris,copper);
                Quad(b,c,f,e,green,copper);
                Edge(a,b,.067f,old,brass);
                Edge(b,c,.054f,old,brass);
            }
            Tube(V.up*3.841f,V.up*4.031f,.274f,gold,brass,8,.146f,true);
            Tube(V.up*4.012f,V.up*4.517f,.117f,green,copper,8,.019f,true);
        }
    }
}
