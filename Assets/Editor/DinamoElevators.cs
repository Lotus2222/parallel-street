using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Dinamo {
            static Traction Drive(Traction.Machine kind,int index){
                var v=group.gameObject.AddComponent<Traction>();
                v.kind=kind;v.index=index;v.anchor=group.localPosition;
                return v;
            }
            static void Lift(string id,V at,float yaw,float scale,int stops,float rise,float phase,int index){
                float w=scale,high=stops*rise+2.99f*w;
                Begin("CN   Gabbia "+id,at.x,at.y,at.z,yaw);
                // Two walls taper out at the heel in front of the three-dimensional guide cage.
                float back=index<2?1.45f:1.96f*w;
                B(0,high*.5f,-back,2.61f*w,high+.22f,.596f*w,iron,rail);
                B(0,-.24f,0,2.94f*w,.612f,2.84f*w,tuff,stone);
                B(0,high+.13f,0,3.224f*w,.46f*w,3.431f*w,trav,wall);
                B(0,high+.51f,0,2.68f*w,.445f*w,3.137f*w,rosso,rail);
                B(0,high+.96f,-.219f*w,2.134f*w,.512f*w,2.248f*w,steel,rail);
                for(int s=-1;s<=1;s+=2){
                    B(s*1.28f*w,high*.5f,0,.387f*w,high,2.614f*w,trav,wall);
                    B(s*1.28f*w,high*.5f,1.316f*w,.21f*w,high,.067f*w,tan,wall);
                    B(s*1.011f*w,high*.5f,1.124f*w,.117f*w,high,.271f*w,steel,rail);
                    B(s*.957f*w,high*.5f,-.739f*w,.092f*w,high,.138f*w,dull,rail);
                    Tube(At(s*.651f*w,0,.804f*w),At(s*.651f*w,high,.804f*w),.031f*w,dull,rail,8);
                    Tube(At(s*.781f*w,0,.804f*w),At(s*.781f*w,high,.804f*w),.023f*w,copper,rail,8);
                    Tube(At(s*.83f*w,high+.998f*w,0),At(s*1.29f*w,high+.998f*w,0),.495f*w,dull,rail,24,-1,true);
                    for(int j=0;j<=stops;j++){
                        float y=j*rise;
                        B(s*1.28f*w,y+.09f,0,.49f*w,.214f,2.794f*w,clay,rail);
                        B(s*1.28f*w,y+2.37f*w,1.39f*w,.226f*w,.134f*w,.098f*w,copper,brass);
                    }
                    if(index<2){
                        Edge(At(s*1.314f,.18f,1.78f),At(1.314f*s,5.14f,1.28f),.277f,trav,wall);
                    }else{
                        Edge(At(s*1.34f*w,.05f,4.15f*w),At(s*1.34f*w,high*.52f,1.167f*w),.77f*w,tan,wall);
                    }
                }
                for(int j=0;j<=stops;j++){
                    float y=j*rise;
                    B(0,y+.08f,-1.198f*w,2.46f*w,.183f*w,.361f*w,steel,rail);
                    B(0,y+.245f*w,1.332f*w,2.11f*w,.047f*w,.084f*w,copper,brass);
                    B(0,y+1.36f*w,-back+.305f*w,1.78f*w,2.287f*w,.09f*w,dull,rail);
                    B(0,y+2.469f*w,-back+.38f*w,1.71f*w,.108f*w,.079f*w,copper,brass);
                    for(int k=-3;k<=3;k++)B(k*.256f*w,y+1.36f*w,-back+.354f*w,.054f*w,2.132f*w,.151f*w,steel,rail);
                }
                if(index<2){
                    B(0,1.242f,1.271f,2.134f,2.432f,.073f,steel,crystal);
                    for(int j=-6;j<=6;j++)for(int s=-1;s<=1;s+=2)
                        Edge(At(j*.142f-s*.119f,.134f,1.352f),At(j*.142f+s*.119f,2.302f,1.352f),.024f,iron,rail);
                    Board(5,0,2.745f,1.341f,2.081f,.374f);
                    B(0,3.117f,1.346f,2.86f,.116f,1.067f,steel,rail);
                }else Board(8,0,high-1.064f*w,1.346f*w,1.98f*w,1.98f*w);
                Finish();
                Begin("CN   Ascensore "+id,at.x,at.y,at.z,yaw);
                solid=false;
                B(0,1.398f*w,0,1.783f*w,2.538f*w,1.89f*w,coral,painted);
                for(int s=-1;s<=1;s+=2){
                    B(0,1.551f*w,s*.968f*w,1.62f*w,1.581f*w,.079f*w,0x7fa3a4,dome);
                    B(0,2.594f*w,s*.977f*w,1.872f*w,.119f*w,.133f*w,gold,brass);
                    for(int k=-2;k<=2;k++)
                        B(k*.405f*w,1.552f*w,s*1.027f*w,.046f*w,1.66f*w,.06f*w,k==0?coral:steel,rail);
                    B(0,.619f*w,s*.955f*w,1.761f*w,.086f*w,.109f*w,trav,painted);
                    B(0,1.781f*w,s*1.036f*w,1.71f*w,.051f*w,.055f*w,steel,rail);
                    for(int k=-1;k<=1;k++)
                        B(k*.411f*w,2.424f*w,s*.958f*w,.256f*w,.084f*w,.063f*w,0xffd47e,bulb);
                }
                var v=Drive(Traction.Machine.Lift,index);
                v.stops=stops;v.rise=rise;v.Pose(phase);
                Finish();
            }
        }
    }
}
