using UnityEngine;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Meridian {
        static void Streetcar(Exhibition exhibition){
            Begin("DM electric line",0,campus,76.4f);solid=false;
            B(0,.043f,0,169,.128f,4.292f,0x615a52,140);
            for(int s=-1;s<=1;s+=2){
                B(0,.149f,s*.755f,169,.06f,.116f,soot,iron);
                B(0,.15f,s*2.076f,169,.111f,.262f,creamWhite,render);
            }
            for(int j=-3;j<3;j++){
                V p=P3((j+.5f)*22.66f,.134f,2.326f);
                Tube(p,p+Y*6.569f,.094f,soot,iron,9,.066f);
                Tube(p,p+Y*.864f,.232f,soot,iron,9,.139f,true);
                Strut(p+Y*6.16f,p+Y*6.16f-Z*2.861f,.061f,soot,iron);
                Strut(p+Y*5.23f,p+Y*6.13f-Z*1.782f,.042f,soot,iron);
                Strut(p+Y*6.18f-Z*2.327f,p+Y*5.563f-Z*2.327f,.053f,soot,iron);
                Tube(p+Y*5.729f-Z*2.327f,p+Y*5.89f-Z*2.327f,.128f,0xa3532a,iron,10,-1,true);
            }
            B(0,5.7f,0,169,.043f,.043f,soot,iron);
            Finish(false);
            Begin("DM tram",0,campus+.166f,76.4f);
            exhibition.tram=group;solid=false;
            const int carmine=0xa32411,ivory=0xffe2a5;
            B(0,.719f,0,11.36f,.427f,2.136f,soot,iron);
            B(0,1.239f,0,11.691f,.96f,2.293f,carmine,iron);
            B(0,1.567f,0,11.742f,.086f,2.333f,ochre,iron);
            B(0,2.291f,0,11.686f,1.246f,2.309f,ivory,iron);
            B(0,.941f,0,11.71f,.083f,2.32f,0x4a2718,iron);
            B(0,3.017f,0,12.112f,.239f,2.602f,0x3d3730,iron);
            B(0,3.167f,0,11.786f,.194f,2.384f,0x6f6252,iron);
            B(0,3.317f,0,8.89f,.227f,1.78f,0x867b6d,iron);
            for(int s=-1;s<=1;s+=2){
                B(s*3.421f,.522f,0,2.927f,.48f,2.021f,0x2b251e,iron);
                for(int k=-1;k<=1;k+=2){
                    V p=P3(s*3.421f+k*.894f,.406f,0);
                    Tube(p-Z*.92f,p+Z*.92f,.428f,soot,iron,14,-1,true);
                    for(int i=-1;i<=1;i+=2)Tube(p+Z*(i*.91f),p+Z*(i*1.024f),.241f,0x5d4638,iron,12,-1,true);
                }
                for(int j=-3;j<=3;j++){
                    B(j*1.039f,2.27f,1.171f*s,.92f,1.058f,.067f,0x2a3337,clear);
                    B(j*1.039f,2.564f,1.214f*s,.921f,.052f,.042f,ivory,iron);
                    B(j*1.039f,1.738f,1.22f*s,.959f,.043f,.096f,0x57362a,iron);
                }
                for(int k=-1;k<=1;k+=2){
                    B(4.336f*k,1.662f,1.18f*s,1.293f,2.376f,.086f,0x663d1e,plank);
                    B(4.336f*k,.449f,1.208f*s,1.41f,.11f,.333f,soot,iron);
                    for(int j=-1;j<=1;j+=2){
                        B(4.336f*k+j*.295f,2.224f,1.232f*s,.473f,.944f,.053f,0x1e292c,clear);
                        B(4.336f*k+j*.295f,1.156f,1.235f*s,.433f,.781f,.068f,carmine,iron);
                    }
                    B(5.399f*k,2.29f,1.174f*s,.61f,.981f,.075f,0x1e292c,clear);
                    B(s*5.867f,2.29f,.503f*k,.113f,.981f,.858f,0x30464d,clear);
                }
                V nose=P3(5.881f*s,1.317f,0);
                Tube(nose,nose+X*.12f*s,.248f,soot,iron,16,-1,true);
                Tube(nose+X*.119f*s,nose+X*.152f*s,.17f,0xffdfad,bulb,16,-1,true);
                Tube(nose-Y*.778f,nose-Y*.778f+X*.461f*s,.122f,soot,iron,10,-1,true);
                B(s*5.868f,3.159f,0,.364f,.56f,1.17f,ivory,iron);
                B(s*6.068f,3.159f,0,.091f,.369f,.193f,soot,iron);
                for(int i=-1;i<=1;i+=2){
                    V a=P3(.624f*s,3.417f,i*.537f),b=P3(1.57f*s,4.475f,i*.537f);
                    Strut(a,b,.043f,soot,iron);
                    Strut(b,P3(.198f*s,5.501f,.537f*i),.043f,soot,iron);
                    Strut(b,P3(1.57f*s,4.475f,-i*.537f),.034f,soot,iron);
                }
                B(.198f*s,5.496f,0,.099f,.086f,1.814f,soot,iron);
            }
            Finish(false);
        }
    }
}
