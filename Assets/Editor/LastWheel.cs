using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Portico {
            static void Monument(){
                Begin("MF   The last wheel",5.46f,square,80.84f,24);
                B(0,.113f,0,7.73f,.274f,3.979f,0xba7139,stucco);
                B(0,.359f,0,7.12f,.246f,3.47f,bone,cut);
                B(0,.93f,0,6.79f,.912f,3.19f,0xe9b66d,stucco);
                B(0,1.453f,0,7.156f,.24f,3.562f,chalk,cut);
                B(0,1.026f,-1.618f,1.43f,.493f,.076f,0x673c23,woodwork);
                for(int i=-1;i<=1;i+=2)Tube(new V(.593f*i,.983f,-1.63f),new V(.593f*i,.983f,-1.687f),.047f,0xd79e4d,polished,10,-1,true);
                V hub=new V(-.23f,4.202f,0);
                // The wheel is an eightfold enlargement. Two dished sets of crossed
                // spokes keep their separation in both the object and its shadow.
                void Ring(float radius,float wire,int color,int kind,float dz){
                    V v=hub+X*radius+Z*dz;
                    for(int j=1;j<=120;j++){
                        float t=tau*j/120;
                        V u=hub+radius*(X*Cos(t)+Y*Sin(t))+Z*dz;
                        Tube(v,u,wire,color,kind,12); v=u;
                    }
                }
                Ring(2.49f,.152f,0x193d32,polished,0);
                Ring(2.344f,.072f,0xc19756,polished,0);
                for(int s=-1;s<=1;s+=2){
                    Ring(2.446f,.019f,0x609073,polished,s*.147f);
                    V h=hub+s*Z*.217f;
                    Tube(h,h+s*.137f*Z,.442f,0x356e56,polished,48,-1,true);
                    Tube(h+s*.13f*Z,h+s*.203f*Z,.273f,0xd2a457,polished,40,-1,true);
                    Tube(h+s*.199f*Z,h+s*.343f*Z,.149f,0x64431b,polished,8,-1,true);
                    for(int i=0;i<18;i++){
                        float t=(i+(s>0?.5f:0))*PI/9,u=t+(i%2==0?.493f:-.493f);
                        V a=hub+Z*s*.293f+.413f*(X*Cos(u)+Y*Sin(u));
                        V b=hub+Z*s*.04f+2.346f*(X*Cos(t)+Y*Sin(t));
                        Tube(a,b,.031f,0x225343,polished,7);
                        Tube(V.Lerp(a,b,.939f),b,.05f,0xc28c3f,polished,8);
                    }
                }
                Tube(hub-Z*.243f,hub+Z*.243f,.236f,0x214737,polished,32,-1,true);
                // Thread trails down the empty side of the plinth to the luggage.
                V p=hub-Z*.54f;
                for(int j=1;j<=32;j++){
                    float t=j/32f;
                    V q=hub-Z*.54f+X*(1.1f*t)+Y*(-2.6f*t-.92f*t*(1-t))-Z*(.823f*t*t);
                    Tube(p,q,.044f,cinnabar,ink,8);p=q;
                }
                V edge=new V(1.803f,1.603f,-1.833f);
                Tube(p,edge,.044f,cinnabar,ink,8);
                Tube(edge,new V(1.855f,.13f,-2.152f),.048f,cinnabar,ink,9);
                Tube(new V(1.855f,.13f,-2.152f),new V(2.59f,.049f,-2.43f),.044f,cinnabar,ink,8);
                Case(3.319f,.005f,-2.455f,1.552f);
                float yaw=group.eulerAngles.y;
                V origin=group.position;
                Finish();
                WheelSilhouette(origin,yaw,hub);
            }
            // All spokes are static. Project the same two sets into the receiver plane
            // at build time so that thin rods survive the distance between cascades.
            static void WheelSilhouette(V origin,float yaw,V hub){
                Begin("MF   Wheel shadow");
                Quaternion rot=Quaternion.Euler(0,yaw,0);
                V dir=Walk.SunAngle(StreetIndex.Portico)*Z;
                V Project(V point){
                    V q=rot*point;
                    return origin+q-dir*(q.y/dir.y)+.014f*Y;
                }
                V OnWheel(float t,float r,float z=0)=>Project(hub+r*(Cos(t)*X+Sin(t)*Y)+Z*z);
                void Line(V a,V b,float width){
                    V u=V.Cross(b-a,Y).normalized*width;
                    Quad(a+u,b+u,b-u,a-u,earth,silhouette);
                }
                for(int j=0;j<160;j++){
                    float a=tau*j/160,b=tau*(j+1)/160;
                    Quad(OnWheel(a,2.295f),OnWheel(a,2.66f),OnWheel(b,2.66f),OnWheel(b,2.295f),earth,silhouette);
                    Face(Project(hub),OnWheel(a,.466f),OnWheel(b,.466f),earth,silhouette);
                }
                for(int s=-1;s<=1;s+=2)for(int j=0;j<18;j++){
                    float t=(j+(s>0?.5f:0))*PI/9,u=t+(j%2==0?.493f:-.493f);
                    Line(OnWheel(u,.4f,s*.23f),OnWheel(t,2.35f,s*.04f),.025f);
                }
                Finish(false);
            }
            static void Freight(){
                const int iron=0x15191a, coal=0x151512,redOx=0x9c3020, rust=0x5a2c1f;
                Begin("MF   Locomotive and carriages");
                var engine=group;
                var train=parent.gameObject.AddComponent<PorticoTrain>();
                train.engine=engine;
                B(-4.95f,1.123f,0,10.485f,.417f,2.871f,iron,rolling);
                B(-5,.882f,0,10.61f,.188f,2.927f,redOx,rolling);
                Tube(-7.4f*X+Y*2.335f,-.319f*X+Y*2.335f,1.143f,0x242825,rolling,36,-1,true);
                for(int j=0;j<5;j++){
                    V a=X*(-.65f-j*1.44f)+Y*2.335f;
                    Tube(a,a+X*.109f,1.17f,iron,rolling,36);
                }
                B(-8.627f,2.581f,0,2.989f,2.89f,2.933f,iron,rolling);
                B(-8.626f,4.112f,0,3.54f,.225f,3.396f,coal,rolling);
                for(int s=-1;s<=1;s+=2){
                    B(-8.512f,3.1f,s*1.497f,1.593f,1.39f,.12f,0xb97c39,rolling);
                    B(-8.515f,3.1f,s*1.598f,.126f,1.45f,.069f,iron,rolling);
                }
                V stack=new V(-1.44f,3.11f,0);
                Tube(stack,stack+Y*1.878f,.341f,iron,rolling,22,.48f,true);
                Tube(stack+Y*1.249f,stack+Y*1.938f,.33f,iron,rolling,22,.727f,true);
                Disc(stack+Y*1.981f,.765f,.143f,coal,rolling);
                for(int i=0;i<2;i++){
                    V cap=X*(-4.1f-i*1.821f)+Y*3.761f;
                    Disc(cap-.199f*Y,.482f,.74f,iron,rolling);
                    Oval(cap+.15f*Y,.48f*X,.292f*Y,.482f*Z,iron,rolling);
                }
                Tube(new V(-.392f,3.235f,0),new V(.119f,3.235f,0),.272f,0xc19a51,rolling,12,-1,true);
                B(-12.94f,1.846f,0,4.853f,1.873f,2.768f,0x242522,rolling);
                for(int j=0;j<33;j++){
                    V p=new V(R(-14.75f,-11),R(2.4f,2.94f),R(-.779f,.779f));
                    Oval(p,X*.519f,Y*.413f,Z*.46f,coal,rolling,8,5);
                }
                for(int i=0;i<2;i++){
                    float x=-21.475f-i*11.92f;
                    B(x,2.174f,0,11.026f,2.608f,3.08f,i==0?rust:0x40382d,rolling);
                    B(x,3.69f,0,11.52f,.398f,3.41f,iron,rolling);
                    B(x,3.94f,0,10.319f,.258f,2.712f,0x24241f,rolling);
                    B(x,.846f,0,11.976f,.396f,2.71f,coal,rolling);
                    for(int j=0;j<9;j++){
                        float a=x+(j-4)*1.133f;
                        B(a,2.526f,-1.576f,.776f,1.201f,.097f,j%5==0?0x2d2119:0xe59d4b,rolling);
                        B(a,2.651f,-1.649f,.811f,.062f,.047f,iron,rolling);
                    }
                    B(x,1.679f,-1.55f,10.954f,.107f,.113f,0xbe7c40,rolling);
                }
                for(int j=0;j<14;j++){
                    float x=j<6?-1.08f-1.698f*j:j<8?-11.49f-(j-6)*2.79f:-17.86f-(j-8)/3*11.92f-((j-8)%3)*3.54f;
                    float r=j<=1||j>5?.596f:.836f;
                    for(int s=-1;s<=1;s+=2){
                        V wheel=new V(x,r,s*1.305f);
                        Tube(wheel,wheel+s*Z*.175f,r,coal,rolling,22,-1,true);
                        Tube(wheel+s*Z*.18f,wheel+s*Z*.215f,r*.715f,j>=2&&j<6?redOx:iron,rolling,22,-1,true);
                    }
                }
                Finish(false);
                Begin("MF   Coupling rod");
                train.rod=group;
                B(-6.991f,.838f,-1.569f,5.463f,.149f,.103f,0xc59660,rolling);
                for(int i=2;i<6;i++){
                    V pin=new V(-1.08f-i*1.698f,.835f,-1.66f);
                    Tube(pin,pin+Z*.192f,.168f,0xc49962,rolling,12,-1,true);
                }
                Finish(false);
                train.steam=new Transform[26];
                for(int i=0;i<train.steam.Length;i++){
                    Begin("MF   Exhaust "+i.ToString("00"));
                    train.steam[i]=group;
                    for(int j=0;j<9;j++){
                        V p=j==0?V.zero:new V(R(-.64f,.66f),R(-.48f,.494f),R(-.395f,.4f));
                        float a=j==0?.815f:R(.296f,.62f);
                        int c=p.y>.052f?0xfff0c6:j==0?0xeddab2:0xdabe96;
                        Oval(p,X*a,Y*a*R(.76f,1.04f),Z*a*.9f,c,vapour,12,8);
                    }
                    Finish(false);
                }
                train.Pose(0);
            }
        }
    }
}
