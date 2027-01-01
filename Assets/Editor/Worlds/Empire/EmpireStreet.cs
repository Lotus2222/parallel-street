using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static void EmpireStreet(string label){
            Platform(label,0x6c6b63,stone,Walk.CanalLevel-.34f,0x363e35,lawn,true);
            StartKerbs();
            Empire.LaneFronts();
            EndKerbs();
            Empire.Basin();
        }
        static partial class Empire {
            public static void LaneFronts(){
                void Home(int no,int side,float z,float width,float offset,int floors,int bays,bool gable=false){
                    House("rue "+no,P(side*offset,z),-side*90,width,7.15f,floors,bays,no,true,gable);
                }
                Home(2,-1,-10,11.86f,4.72f,2,4);
                Home(3,1,-10.3f,11.22f,4.08f,2,3,true);
                Home(14,1,4.57f,9.184f,3.98f,2,3);
                Home(5,-1,4.861f,10.34f,7.66f,2,3,true);
                Home(6,-1,18.11f,8.615f,4.173f,2,3);
                Home(7,-1,27.925f,10.927f,4.476f,2,4);
                Home(8,1,19.52f,9.983f,6.616f,2,3,true);
                Home(9,1,29.096f,9.047f,4.035f,2,3);
                Home(10,1,39.41f,11.494f,4.412f,2,4);
                Home(11,-1,40.991f,8.973f,6.77f,1,3,true);
                House("uphill",P(0,-17.2f),0,13.42f,7.92f,2,5,12);
                Begin("HL   Stone steps and wrought iron");
                Fence(-1,-3.986f,3.816f,true);
                Fence(-1,5.877f,13.74f,true);
                Fence(-1,33.51f,39.866f,false);
                Fence(-1,42.14f,50.89f,true);
                Fence(1,-4.647f,-.131f,false);
                Fence(1,9.206f,18.452f,true);
                Fence(1,20.601f,24.504f,false);
                Fence(1,45.217f,50.908f,true);
                // Entering each gate from the public pavement, the garden path rises with the grade.
                foreach(V gate in new[]{new V(-7.66f,0,4.86f),new V(-6.77f,0,40.99f),new V(6.616f,0,19.52f)}){
                    int side=gate.x>0?1:-1;
                    for(int i=-2;i<=2;i++)Strip(side*2.41f,gate.x,gate.z+.382f*i-.183f,gate.z+.382f*i+.183f,.015f,0x86807a,stone);
                    for(int i=-1;i<=1;i+=2){
                        V p=P(3.278f*side,gate.z+i*1.034f);
                        B(p.x,p.y+.64f,p.z,.419f,1.437f,.426f,0x927258,brickwork);
                        B(p.x,p.y+1.391f,p.z,.55f,.124f,.554f,putty,stone);
                        Disc(p+V.up*1.52f,.133f,.228f,stoneBlue,stone,14);
                    }
                }
                for(int side=-1;side<=1;side+=2){
                    StreetSide(side,10.32f,-15,50.81f,2.122f,.418f,0x6d5143,brickwork);
                    Cap(side*10.32f,-15,50.81f,2.114f,.527f);
                    StreetSide(side,3.18f,50.88f,52.18f,.84f,.358f,0x767472,stone);
                    Tube(P(3.18f*side,50.801f,.868f),P(3.18f*side,52.14f,.868f),.076f,iron,metal);
                }
                // Low parapet keeps the waterline visible at normal standing height.
                B(0,grade+.107f,52.158f,109,.328f,.493f,0x787771,stone);
                B(0,grade+.271f,52.128f,109,.091f,.551f,0xa59d8b,stone);
                for(int j=-30;j<=30;j++){
                    float x=1.733f*j+.704f;
                    B(x,grade+.568f,52.085f,.083f,.69f,.083f,iron,rail);
                    B(x,grade+.332f,52.085f,.152f,.163f,.156f,stoneBlue,metal);
                    for(int k=1;k<10;k++){
                        B(x+.1733f*k,grade+.582f,52.085f,.025f,.519f,.025f,0x263333,rail);
                    }
                }
                Tube(new V(-54,grade+.894f,52.085f),new V(54,grade+.894f,52.085f),.041f,copper,metal,12);
                B(0,grade+.782f,52.085f,108,.027f,.027f,iron,rail);
                for(int i=0;i<4;i++)Lamp(i);
                Finish();
                // Clear negative space down the centre, occasional crowns above the gutters.
                Tree(361,-5.682f,1.794f,8.42f,.54f,0x354930);
                Tree(362,-5.189f,11.782f,9.37f,.47f,0x32462e);
                Tree(363,5.51f,12.779f,8.89f,-.468f,0x465835);
                Tree(364,-4.837f,35.12f,8.394f,-.204f,0x364533);
                Tree(365,6.66f,48.99f,9.688f,.18f,0x42582c);
                Tree(366,-7.3f,49.746f,7.13f,-.56f,0x384337);
            }

            static void Cap(float x,float a,float b,float h,float w){
                V m=P(x,a,h),n=P(x,b,h);
                Box((m+n)*.5f,V.right*w*.5f,V.up*.047f,(n-m)*.5f,putty,stone);
            }

            static void Fence(int side,float a,float b,bool privet){
                int count=CeilToInt((b-a)/1.844f);
                float x=side*3.281f;
                StreetSide(side,3.281f,a,b,.379f,.259f,0x776652,brickwork);
                Cap(side*3.281f,a,b,.409f,.319f);
                Tube(P(x,a,.993f),P(x,b,.993f),.027f,iron,metal);
                Tube(P(x,a,.53f),P(x,b,.53f),.021f,copper,metal);
                for(int j=0;j<=count*10;j++){
                    float z=Lerp(a,b,j/(count*10f));
                    bool post=j%10==0;
                    V v=P(x,z,.385f),tip=P(x,z,post?1.203f:1.083f);
                    Tube(v,tip,post?.037f:.014f,iron,rail,7);
                    Tube(tip,tip+V.up*.11f,post?.052f:.033f,copper,rail,7,.006f,true);
                    if(j==count*10||j%2!=0)continue;
                    if(!privet&&j%10!=0)Loop(P(x,z,.773f),V.up*.14f,V.forward*.073f,.013f,iron,12);
                    if(privet)Bush(P(x+side*.667f,z,.65f),new V(.529f,R(.483f,.861f),.563f),Pick(0x384326,0x4d5b34,0x394c2a),112,.847f);
                }
            }

            static void Lamp(int index){
                V p=(V)Walk.CanalLights[index]-V.up*4f;
                // Bowl, cast column, square lantern with a warm opaline core.
                const int ironwork=0x333831;
                void Shaft(float a,float b,float r,float top){
                    Tube(p+V.up*a,p+V.up*b,r,ironwork,metal,16,top,true);
                }
                Shaft(-.179f,.18f,.222f,.207f);
                Shaft(.174f,.781f,.163f,.136f);
                Shaft(.752f,.954f,.156f,.083f);
                Shaft(.879f,3.621f,.086f,.057f);
                for(int i=0;i<5;i++){
                    float h=i==0?.265f:i==1?.718f:i==2?.947f:3.12f+(i-3)*.35f;
                    float r=i<2?.174f:.104f;
                    Shaft(h,h+.055f,r,r);
                }
                V bracket=p+V.up*3.311f;
                Tube(bracket-V.right*.408f,bracket+V.right*.408f,.034f,ironwork,metal,9,-1,true);
                for(int s=-1;s<=1;s+=2){
                    Tube(bracket+V.right*(s*.225f),bracket-V.up*.243f,.017f,ironwork,metal,6);
                    Tube(bracket+V.right*(s*.38f),bracket+V.right*(s*.436f),.049f,copper,brass,10,-1,true);
                }
                Shaft(3.561f,3.732f,.078f,.245f);
                V seat=p+V.up*3.719f;
                B(p.x,p.y+3.729f,p.z,.467f,.047f,.466f,ironwork,rail);
                for(int j=0;j<4;j++){
                    V radial=Polar(j*PI/2),across=V.Cross(V.up,radial);
                    V lo=seat+.182f*radial, hi=seat+V.up*.566f+.248f*radial;
                    Quad(lo-.18f*across,lo+.18f*across,hi+.246f*across,hi-.246f*across,0xffedad,mantle);
                    Tube(lo-.183f*across,hi-.251f*across,.019f,ironwork,metal,8);
                    Face(hi-.292f*across+.05f*radial,hi+.292f*across+.05f*radial,p+V.up*4.533f,ironwork,slate);
                }
                B(p.x,p.y+4.299f,p.z,.598f,.067f,.588f,ironwork,rail);
                Shaft(4.484f,4.621f,.061f,.028f);
                Shaft(4.605f,4.688f,.059f,.008f);
            }
        }
    }
}
