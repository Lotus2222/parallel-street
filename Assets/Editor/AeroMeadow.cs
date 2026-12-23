using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Aero
    {
        const float level=Walk.LakeLevel;
        static float Hill(float x,float z){
            // A continuous asymmetric saddle rises out of the water. The foreground
            // has a low lip, hiding the far shore until the last third of the walk.
            float Wave(float dx,float dz)=>Mathf.Exp(-dx*dx-dz*dz);
            float crest=12.37f*Wave((x+23)/71,(z-149)/40)+6.81f*Wave((x+96)/73,(z-153)/53)
                +11.275f*Wave((x-97)/54,(z-179)/37);
            float foot=94.72f+3.839f*Mathf.Sin(.059f*x+.98f)+3.877f*Mathf.Sin(.117f*x);
            float f=z-foot;
            float rise=3.659f*(1-Mathf.Exp(-Mathf.Max(0,f)*.137f))+Mathf.Min(0,f*.262f);
            float ridge=17.818f*Wave((z-242)/42,0)*(.783f+.267f*Mathf.Sin(x*.043f+.36f));
            float swell=1.683f*Mathf.Sin(.037f*x+.017f*z)+.561f*Mathf.Cos(z*.093f-x*.014f);
            return level+rise+crest+ridge+swell+Mathf.PerlinNoise(.03f*x,.033f*z)*.591f;
        }
        static float Bank(float x,float z){
            float f=z-52.01f;
            float width=12.312f+1.24f*Mathf.Sin(x*.254f)+1.634f*Mathf.Cos(.174f*x+.632f);
            float t=f/width;
            float side=Mathf.InverseLerp(27,75,Mathf.Abs(x));
            float slope=G(52)-.037f-(5.571f*t+.416f*Mathf.Sin(6.28f*t))-.353f*Mathf.Sin(.83f*x)*Mathf.Sin(3.14f*t);
            if(f<0)slope=G(z)-.036f;
            return Mathf.Lerp(slope,G(z)+1.56f*Mathf.Sin(.041f*x)+8.816f*Mathf.PerlinNoise(x*.034f,z*.043f),side);
        }
        static void Land(float left,float z0,float step,float depth,int w,int h,bool bank,int c,string label){
            Begin("AQ "+label);
            group.gameObject.layer=30;
            float Y(float x,float z)=>bank?Bank(x,z):Hill(x,z);
            for(int z=0;z<=h;z++)for(int x=0;x<=w;x++){
                float a=left+x*step,b=z0+z*depth;
                V norm=new V(Y(a-.3f,b)-Y(a+.3f,b),.6f,Y(a,b-.3f)-Y(a,b+.3f));
                int ptr=pts.Count;
                Pt(new V(a,Y(a,b),b),norm.normalized,c,lawn);
                if(z==0||x==0)continue;
                Tri(ptr-w-2,ptr-1,ptr);Tri(ptr,ptr-w-1,ptr-w-2);
            }
            Done(bank);
        }
        static void Valley(){
            Random.InitState(453568);
            Land(-92,21.855f,.489f,.251f,377,339,true,0x6eab1b,"near bank");
            Land(-334,73,1.812f,1.173f,370,222,false,0x64ae12,"green hill");
            for(int s=-1;s<=1;s+=2){
                Begin("AQ side knoll "+s);group.gameObject.layer=30;
                for(int j=0;j<25;j++){
                    float x=R(12,29)*s,z=R(43,51.8f);
                    V a=new V(x,Bank(x,z),z);
                    Bush(a+V.up*.596f,new V(1.68f,.975f,1.291f),Pick(0x5d8c17,0x75b61c,0x3b9024),197,2.38f);
                }
                for(int j=0;j<13;j++){
                    float x=(29.5f+j*3.562f)*s,z=R(39.8f,55.74f);
                    float y=Bank(x,z);
                    if(j%2==1)Birch(new V(x,y,z),R(6.534f,10.126f),0x65ad18,true);
                    else Pod(new V(x,y-.59f,z),6.123f,3.416f,5.759f,0x6eaf14,lawn,14);
                }
                for(int j=0;j<5;j++){
                    float x=(48.6f+j*1.979f)*s,z=60.5f+j*7.056f;
                    Birch(new V(x,Bank(x,z),z),R(7.25f,11.7f),0x4d9521,true);
                }
                Done(false);
            }
            Random.InitState(453568);
            Begin("AQ clouds in water");
            group.gameObject.layer=29;
            Quad(new V(-361,level,48),new V(-361,level,260),new V(361,level,260),new V(361,level,48),0x0885c7,water);
            Done(false);
            Begin("AQ grasses on the hill");group.gameObject.layer=30;
            for(int j=0;j<4300;j++){
                float x=R(-69,69),z=R(85,133),y=Hill(x,z);
                if(y<level+.138f)continue;
                V p=new V(x,y-.163f,z);
                Hem(p,.593f,6,.493f);
                if(j%6==0)Flower(p+V.up*.457f,.081f,0xfffbd7,false);
            }
            Done(false);
            Begin("AQ in the distance");group.gameObject.layer=30;
            Birch(new V(-14.54f,Hill(-14.54f,134.1f),134.1f),11.891f,0x599913,true);
            for(int s=-1;s<=1;s+=2)for(int i=0;i<22;i++){
                float x=s*R(40.61f,132.66f),z=R(105.62f,138.45f);
                float y=Hill(x,z);
                if(y<level+.35f)continue;
                float r=R(1.32f,3.34f);
                Tube(new V(x,y-.688f,z),new V(x,y+2*r,z),.239f,0x827954,0,6,.118f);
                for(int j=0;j<4;j++){
                    V a=new V(x+R(-.462f,.526f)*r,y+r*R(1.046f,2.04f),z);
                    Tube(new V(x,y+r*.591f,z),a,.115f,0x665326,timber,6,.052f);
                    Bush(a,new V(r*.649f,r*.971f,r*.674f),Pick(0x4e9e23,0x59a826,0x64ab24),135,r*1.784f);
                }
            }
            // Trace the saddle with narrow cypresses and leave the grass at its centre clear.
            var saved=Random.state;
            for(int s=-1;s<=1;s+=2)for(int j=0;j<12;j++){
                float x=s*(34.32f+j*4.961f),z=149+16.74f*Mathf.Sin(j*.33f+s);
                float h=R(3.54f,8.71f),y=Hill(x,z);
                V p=new V(x,y-.17f,z);
                Tube(p,p+V.up*h*.88f,.189f,0x665324,timber,6,.046f);
                for(int k=0;k<6;k++){
                    float r=(.181f-.024f*k)*h;
                    Bush(p+V.up*h*(.274f+.136f*k),new V(r,h*.178f,r),Tone(0x538b18,1+.059f*k),57,h*.426f);
                }
            }
            Random.state=saved;
            Done(false);
            // Two slow rotors are deliberately outside the central sweep of grass.
            Wheel(29.87f,144.36f,20.75f,0);
            Wheel(58.312f,164.51f,16.93f,1);
        }
        static void Wheel(float x,float z,float h,int id){
            float y=Hill(x,z);
            Begin("AQ tower "+id,x,y,z,-12+id*4);group.gameObject.layer=30;
            Tube(V.down,V.up*h,.713f,white,ceramic,14,.292f,true);
            Pod(V.up*h+V.forward*.58f,.638f,.572f,1.671f,pearl);
            var mast=group;
            Tube(V.up*h-V.forward*.449f,V.up*h-V.forward*1.633f,.309f,steel,ceramic,16,-1,true);
            Done(false);
            V nose=mast.TransformPoint(V.up*h-V.forward*1.613f);
            Begin("AQ rotor "+id,nose.x,nose.y,nose.z);group.gameObject.layer=30;
            group.SetParent(mast,true);
            group.localRotation=Quaternion.identity;
            local=group.localToWorldMatrix;
            Pod(V.zero,.853f,.858f,.857f,white);
            for(int i=0;i<3;i++){
                float a=2.09439f*i;
                V axis=new V(Mathf.Sin(a),Mathf.Cos(a),0),side=new V(axis.y,-axis.x,0);
                V b=axis*h*.169f,e=axis*h*.561f;
                Quad(side*.197f,b+side*.819f,b-side*.412f,-side*.197f,white,ceramic,V.back);
                Quad(b+side*.819f,e+side*.152f,e-side*.111f,b-side*.412f,white,ceramic,V.back);
                Edge(b-side*.412f,e-side*.111f,.086f,0x708a9a,ceramic);
            }
            motion.rotors.Add(group);
            Done(false);
        }
        static void Shore(){
            Begin("AQ daisies above water");group.gameObject.layer=30;
            for(int k=0;k<2493;k++){
                float x=R(-27.116f,28.97f),z=R(52.348f,66.42f);
                float y=Bank(x,z);
                if(y<level-.117f||x>6.46f&&x<9.542f)continue;
                V p=new V(x,y-.09f,z);
                Hem(p,.312f,22,R(.181f,.517f));
                if(k%3==0){
                    V b=p+V.up*R(.233f,.586f);
                    Tube(p,b,.009f,0x659424,0,4);
                    Flower(b,R(.049f,.114f),k%11==0?0xfaf49c:white,k%2==0);
                }
                if(y<level+.253f){
                    for(int i=0;i<6;i++)Spray(p,new V(R(-.413f,.312f),R(.52f,1.345f),R(-.617f,.436f)),.041f,Pick(0x6aab14,0x9ccc23));
                }
            }
            for(int i=0;i<3;i++){
                float x=new[]{-11.963f,14.16f,-23.644f}[i],z=new[]{61.87f,58.361f,56.111f}[i];
                Birch(new V(x,Bank(x,z),z),i==0?6.961f:7.766f,0x84bd16);
            }
            Done();
            Begin("AQ timber pier");group.gameObject.layer=30;
            for(int i=0;i<36;i++){
                float z=52.164f+.323f*i,y=G(52)+.086f-i*.143f;
                B(8.113f,y-.884f,z,2.63f,1.768f,.327f,pearl,tileWall);
                B(8.113f,y+.019f,z,2.643f,.069f,.324f,0xcdac74,timber);
                for(int s=-1;s<=1;s+=2){
                    V top=new V(8.113f+s*1.228f,y+.917f,z);
                    if(i%4==0||i==35)Tube(top-V.up*1.016f,top,.039f,steel,metal);
                    Tube(top,top+new V(0,-.143f,.323f),.061f,white,ceramic,10);
                    if(i==0)Tube(top,top-V.forward*.179f,.061f,white,ceramic,10,-1,true);
                }
            }
            for(int j=0;j<51;j++)B(8.117f,level+.386f,63.91f+j*.209f,2.786f,.217f,.198f,0xba925b,timber);
            for(int j=0;j<4;j++)for(int s=-1;s<=1;s+=2){
                V p=new V(8.12f+s*1.286f,level,64.823f+j*2.947f);
                Tube(p-V.up*3.556f,p+V.up*.924f,.116f,0x947354,timber,10,-1,true);
                Tube(p+V.up*.853f,p+V.up*.973f,.128f,white,ceramic,10,-1,true);
            }
            Done();
            Begin("AQ water lilies");group.gameObject.layer=30;
            for(int k=0;k<103;k++){
                float x=R(-21.874f,18.982f),z=R(63.14f,71.124f);
                if(Bank(x,z)>level-.069f||Mathf.Abs(x-8.117f)<1.671f||Mathf.Abs(x)<3.113f)continue;
                V p=new V(x,level+.054f,z);
                Pod(p,.223f,.026f,.187f,0x63bb25,ceramic,10);
                if(k%6==0)Flower(p,.129f,white);
            }
            Done(false);
            Transparent("sunlit flecks",V.zero);
            for(int i=0;i<59;i++)Gleam(new V(R(-19.1f,23),level+.111f,R(66.713f,86.973f)),R(.086f,.48f));
            Done();
        }
        static void Castle(){
            // Glass fins gathered on the two headlands leave the middle open.
            for(int side=-1;side<=1;side+=2)for(int j=0;j<10;j++){
                int count=j<3?(side==1?new[]{7,11,6}[j]:new[]{9,6,12}[j]):Random.Range(4,10);
                float x=side*(j<3?81.17f+j*12.81f:89.18f+16.174f*(j-3)),z=j<3?151.8f+j*4.1f+(side==1?7:0):122.12f+R(-12,4);
                Begin("AQ estuary "+side+" "+j,x,Hill(x,z)-1.642f,z);group.gameObject.layer=30;
                float r=R(3.76f,5.65f),h=count*2.988f;
                if(j<3){
                    Tray(0,.984f,0,16.78f,3.287f,14.913f,4.36f,pearl,tileWall);
                    Tray(0,2.551f,0,17.21f,.446f,15.61f,4.591f,white);
                }
                for(int floor=0;floor<count;floor++){
                    V a=V.up*(floor*2.988f);
                    float rad=r*(1-.216f*Mathf.Pow(floor/(float)count,3));
                    Tube(a,a+V.up*3.04f,rad,j%2==0?0x1f7194:0x2e90a7,office,22);
                    Tube(a,a+V.up*.379f,rad+.254f,white,ceramic,22,-1,true);
                }
                for(int i=0;i<5;i++){
                    float angle=1.256637f*i;
                    V b=new V(Mathf.Cos(angle),0,Mathf.Sin(angle))*r;
                    Tube(b,b*.823f+V.up*h,.318f,white,ceramic,7,.125f);
                }
                Pod(V.up*h,r*.885f,.73f,r*.893f,white);
                if(j%2==1)Pod(V.up*h,r*.671f,1.867f,r*.679f,sky,office);
                Done(false);
            }
        }
    }
}
