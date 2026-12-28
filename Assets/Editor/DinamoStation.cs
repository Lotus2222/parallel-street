using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Dinamo {
            static void Terminal(){
                Begin("CN   Terminale aerotreni");
                // The building is a single threshold from the lower concourse to a flight deck.
                // Its upper shed takes the oblique track, leaving the clock free above the trusses.
                B(0,-8.2f,118,54,23.4f,20,tuff,wall);
                B(0,4.37f,114,52,2.21f,18.56f,trav,wall);
                B(0,5.818f,109,52,.735f,13.67f,steel,rail);
                for(int j=-10;j<=10;j++){
                    float x=2.473f*j;
                    B(x,-4.81f,107.443f,1.954f,15.8f,1.155f,nero,crystal);
                    B(x,-3,106.705f,.229f,10.875f,1.027f,tan,wall);
                    for(int l=0;l<3;l++)B(x,-1.34f-l*3.094f,106.743f,2.443f,.22f,.75f,dull,rail);
                }
                // Ribbed roof over the departure floor. The ribs follow an ellipse.
                V Roof(float a,float z)=>At(20.264f*Cos(a),6.164f+11.77f*Sin(a),z);
                for(int j=0;j<32;j++){
                    float a=PI*j/32,b=PI*(j+1)/32;
                    V p=Roof(a,102.28f),q=Roof(b,102.28f);
                    Quad(p,q,Roof(b,125),Roof(a,125),j%4==2?0x557481:0x397488,dome);
                    for(int v=0;v<=4;v++)
                        Edge(Roof(a,102.118f+v*3.57f),Roof(b,102.118f+v*3.57f),v==0?.427f:.136f,v==0?trav:steel,rail);
                    Edge(p,Roof(a,121),.158f,steel,rail);
                    Edge(p,At(p.x,6.161f,p.z),.112f,steel,rail);
                    Face(At(0,6.16f,102.418f),p+Z*.155f,q+Z*.155f,cobalt,crystal);
                    if(j%2==0)Edge(At(0,6.164f,101.99f),p-Z*.25f,.187f,tan,rail);
                }

                for(int s=-1;s<=1;s+=2){
                    float x=s*21.76f;
                    B(x,8,112,4.186f,18.42f,19.93f,tan,wall);
                    for(int j=0;j<4;j++){
                        float u=x+s*(j*2.51f+1.679f),h=17.18f-j*2.35f;
                        B(u,(h-13)*.5f,114,2.46f,h+13,19,trav,wall);
                        B(u,h-7,104.41f,1.209f,12,.491f,steel,crystal);
                        B(u,h-1.093f,104.04f,2.578f,.631f,1.751f,clay,wall);
                    }
                    for(int j=0;j<4;j++){
                        // Splayed supports reach out over the lower platforms.
                        float x0=s*(21.45f+j*2.27f),z0=101.6f+j*1.13f;
                        V u=At(x0,16.87f-j*1.4f,z0),v=At(x0+s*9,-16,z0-10.64f);
                        Edge(u,v,1.063f,trav,wall,2.38f);
                    }
                }
                Finish();
                Begin("CN   Torre dell ora elettrica",1.8f,0,121.3f,-11);
                B(0,19.55f,0,11.86f,41.336f,11.99f,clay,wall);
                B(0,32.47f,-6.228f,11.451f,16.26f,.634f,trav,wall);
                for(int j=-4;j<=4;j++){
                    float x=j*1.198f;
                    B(x,24.45f,-6.726f,.766f,13.581f,.491f,cobalt,crystal);
                    B(x+.499f,24.76f,-7.017f,.189f,14.591f,.738f,trav,wall);
                    for(int k=0;k<3;k++)B(x,21.727f+k*3.157f,-6.966f,1.043f,.24f,.241f,steel,rail);
                }
                for(int s=-1;s<=1;s+=2){
                    B(s*5.761f,29.75f,-2,1.154f,24,10.723f,tan,wall);
                    for(int j=0;j<3;j++){
                        float x=s*(6.65f+j*1.77f),h=36.33f-j*4.44f;
                        B(x,(h+8)*.5f,1+j,1.83f,h-8,10.61f,trav,wall);
                        B(x,h-8.2f,-4.398f+j,1.017f,15.08f,.588f,steel,crystal);
                    }
                    for(int j=0;j<5;j++){
                        float x=s*(10.65f+1.938f*j),y=31.551f-2.288f*j;
                        B(x,(y+4)*.5f,5,2.243f,y-4,12.3f,tan,wall);
                        B(x,y,-2.218f,2.732f,.519f,5.627f,trav,wall);
                        B(x,y-1.554f,-1.357f,2.199f,2.559f,1.031f,verde,crystal);
                        Edge(At(x,y-1,-3.17f),At(x+s*6,9.78f,-14.5f),.997f,trav,wall);
                    }
                }
                Dial(At(0,34.935f,-7.575f),-Z,4.156f);
                Disc(At(0,40.567f,-.774f),9.178f,.944f,nero,rail,56);
                Disc(At(0,41.086f,-.774f),9.447f,.382f,coral,painted,56);
                Disc(At(0,42.81f,-.774f),7.204f,3.211f,cobalt,dome,56);
                Disc(At(0,44.605f,-.774f),8.606f,.558f,trav,wall,56);
                for(int j=0;j<28;j++){
                    V p=At(0,41.17f,-.774f)+Polar(tau*j/28)*7.27f;
                    Edge(p,p+Y*3.297f,.229f,steel,rail);
                }
                for(int j=-1;j<=1;j++){
                    V p=At(j*3.54f,44.67f,-.677f);
                    Tube(p,p+Y*(j==0?10.773f:5.62f),.233f,steel,rail,10,.079f,true);
                    Disc(p+Y*1.3f,.51f,2.64f,rosso,rail);
                    if(j!=0)Wire(p+Y*5.51f,At(0,55.17f,-.67f),.722f,.049f,iron,12);
                }
                Finish();
                // Bridge the daylight gap between the cores and the distribution tower.
                for(int s=-1;s<=1;s+=2){
                    float x=s<0?-12.67f:15.49f,z=s<0?100.06f:99.17f;
                    int stops=s<0?9:7;
                    float pitch=4.71f;
                    Lift(s<0?"Ponente":"Levante",At(x,-13,z),180,1.87f,stops,pitch,2,s<0?2:3);
                    Begin("CN   Passerelle "+s);
                    for(int j=6;j<=stops;j++){
                        V u=At(x,-12.94f+j*pitch,z+1.78f),v=At(s*6.57f,u.y,118);
                        V w=V.Cross(Y,v-u).normalized;
                        Box((u+v)*.5f,w*1.676f,Y*.26f,(v-u)*.5f,steel,rail);
                        for(int q=-1;q<=1;q+=2){
                            V a=u+w*(q*1.54f),b=v+w*(q*1.54f);
                            Edge(a+1.3f*Y,b+1.3f*Y,.149f,clay,rail);
                            for(int k=0;k<=11;k++){
                                V p=V.Lerp(a,b,k/11f);
                                Edge(p,p+1.3f*Y,.069f,steel,rail);
                            }
                        }
                    }
                    Finish();
                }
                Begin("CN   Pensilina",0,6.3f,91,Ferrovia.Angle(1));
                B(0,-.56f,4.637f,35.2f,1.32f,4.99f,lime,wall);
                for(int j=-3;j<=3;j++){
                    float x=j*5.642f;
                    B(x,2.82f,3.423f,.251f,5.833f,.279f,iron,rail);
                    Edge(At(x,4.08f,3.423f),At(x,5.83f,1.671f),.107f,dull,rail);
                }
                B(0,5.982f,4.084f,37,.231f,5.9f,lime,wall);
                B(0,5.971f,1.19f,37.13f,.274f,.285f,rosso,painted);
                // At this oblique angle the fascia must face the rails, clear of the trusses.
                B(0,6.934f,1.328f,12.742f,1.903f,.551f,steel,rail);
                Print(6,At(0,6.947f,1.026f),12.429f,1.655f,-Z);
                B(0,7.963f,1.401f,13.16f,.196f,.926f,trav,wall);
                for(int s=-1;s<=1;s+=2)
                    Edge(At(s*5.81f,7.874f,1.569f),At(s*5.81f,6.13f,3.4f),.145f,steel,rail);
                for(int k=-8;k<=8;k++){
                    float x=k*2.147f;
                    B(x,5.758f,4.072f,.088f,.21f,5.941f,steel,rail);
                    float length=6.61f+x*.30f;
                    if(length>0)B(x,0,6.89f+length*.5f,2.159f,.523f,length+.2f,steel,rail);
                }
                Finish();
            }
        }
    }
}
