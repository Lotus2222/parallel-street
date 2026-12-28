using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Dinamo {
            static void LowerDecks(){
                Begin("CN   Binari di servizio e passaggi coperti");
                // A paved lower service road makes the differences in height legible next to the piers.
                B(0,bed+.062f,75.41f,147,.12f,22.71f,0x4a5153,stone);
                for(int j=-1;j<=1;j+=2){
                    float z=75.41f+6.06f*j;
                    B(0,bed+.17f,z,136,.124f,2.772f,tuff,stone);
                    for(int k=0;k<2;k++){
                        B(0,bed+.241f,z-.69f+1.38f*k,136,.072f,.098f,steel,rail);
                        B(0,bed+.279f,z-.69f+1.38f*k,136,.027f,.053f,lime,brass);
                    }
                    B(0,bed+.31f,z+j*2.356f,136,.44f,1.271f,clay,brickwork);
                    B(0,bed+.56f,z+j*2.356f,136,.148f,1.396f,trav,wall);
                    for(int k=-35;k<=35;k++){
                        B(k*1.15f,bed+.214f,z,.203f,.082f,2.094f,0x675349,oak);
                        if(k%3==0)B(k*1.42f,bed+.141f,z-3.24f*j,1.976f,.028f,.116f,trav,rail);
                    }
                }
                for(int k=-4;k<=4;k++){
                    float x=k*9.04f+2.6f;
                    V p=At(x,bed+.612f,83.852f);
                    Tube(p,p+Y*4.353f,.069f,steel,rail);
                    Tube(p+4.337f*Y,p+4.757f*Y,.249f,0xffd285,bulb,12,.182f,true);
                    Disc(p+4.788f*Y,.396f,.109f,steel,rail,14);
                }
                // Conduits enter the substation through separate collars and follow the bank.
                foreach(int side in new[]{-1,1}){
                    float x=side*39.1f;
                    for(int i=0;i<13;i++){
                        float u=x+i*4.374f*side;
                        B(u,-10.522f,89,3.751f,15.391f,14.417f,steel,crystal);
                        B(u,-5.372f,81.338f,4.39f,.487f,1.759f,lime,wall);
                        B(u,-11.031f,81.538f,.726f,17.406f,1.348f,tan,wall);
                        for(int q=0;q<5;q++)
                            B(u,-6.136f-q*2.428f,81.479f,4.382f,.136f,.549f,iron,rail);
                    }
                    for(int i=0;i<3;i++){
                        float z=81.936f-i*.84f,y=bed+2.16f;
                        Tube(At(20*side,y,z),At(70*side,y,z),.34f,rosso,painted,14,-1,true);
                        for(int k=5;k<=15;k++){
                            V p=At((k*4.258f+1.045f)*side,y,z);
                            Tube(p,p+X*.174f,.41f,copper,rail,12,-1,true);
                        }
                    }
                }
                for(int k=0;k<3;k++){
                    float y=-12.32f+k*5.341f;
                    B(0,y,104.25f,49,.631f,4.862f,trav,wall);
                    B(0,y-.48f,102.023f,49,.436f,.551f,rosso,painted);
                    for(int j=-10;j<=10;j++){
                        float x=2.38f*j;
                        B(x,y+1,102.063f,.081f,1.328f,.082f,steel,rail);
                        B(x,y-.633f,103.754f,.224f,1.777f,2.624f,tan,wall);
                        if(j%2==0)B(x,y+3.732f,105.993f,1.973f,.38f,.212f,0xffc263,bulb);
                    }
                    for(int j=0;j<3;j++)B(0,y+.677f+j*.423f,102.063f,49,.071f,.093f,steel,rail);
                }
                // The sloping reveals frame a second, lower hall behind the steel viaduct.
                for(int s=-1;s<=1;s+=2){
                    V a=At(5.2f*s,5.66f,104),b=At(16.54f*s,bed,93.68f);
                    for(int k=0;k<=2;k++)Edge(a-X*(s*k*1.37f),b-X*(s*k*1.37f),.764f,k==1?clay:trav,wall,1.369f);
                    B(s*20.446f,-6.141f,100.76f,4.262f,23.842f,7.443f,tuff,wall);
                }
                Finish();
                V at=Ferrovia.Origin(2);
                Begin("CN   Banchine della linea bassa",at.x,at.y,at.z,Ferrovia.Angle(2));
                B(0,.23f,4.284f,49.79f,.68f,3.94f,trav,wall);
                B(0,.623f,2.575f,49.79f,.123f,.35f,copper,painted);
                B(0,-.292f,4.094f,49.79f,.417f,4.268f,steel,rail);
                for(int j=-7;j<=7;j++){
                    float x=3.374f*j;
                    B(x,-3.453f,4.45f,.477f,6.579f,.651f,tan,wall);
                    Edge(At(x,-2.84f,4.42f),At(x+2.896f,-.418f,4.42f),.177f,iron,rail);
                    B(x,1.156f,6.013f,.066f,1.118f,.068f,steel,rail);
                    if(j%3!=0)continue;
                    B(x,2.06f,4.737f,.143f,3.142f,.143f,steel,rail);
                    Edge(At(x,3.066f,4.737f),At(x,3.75f,3.772f),.105f,steel,rail);
                    B(x,3.724f,4.247f,.227f,.214f,2.267f,steel,rail);
                    B(x,3.586f,3.219f,.321f,.16f,.472f,0xffdc8e,bulb);
                    if(j==0)continue;
                    B(x,1.96f,4.605f,2.514f,.77f,.143f,iron,rail);
                    Print(10,At(x,1.963f,4.52f),2.328f,.582f,-Z);
                }
                B(0,1.654f,6.013f,49.79f,.09f,.09f,rosso,rail);
                B(0,1.075f,6.013f,49.79f,.045f,.06f,steel,rail);
                Finish();
                Begin("CN   Relay balconies");
                // Side wings at both ends of the balustrade face the observer, too.
                for(int s=-1;s<=1;s+=2){
                    float x=s*12.214f;
                    B(x,1.169f,48.165f,2.177f,11.681f,6.796f,clay,brickwork);
                    B(x,3.688f,48.241f,2.231f,5.081f,5.842f,cobalt,crystal);
                    B(x,6.627f,48.172f,2.651f,.41f,7.03f,trav,wall);
                    for(int j=0;j<6;j++){
                        float z=45.58f+j*1.082f;
                        B(s*11.045f,1.348f,z,.416f,10.61f,.178f,trav,wall);
                        B(s*10.884f,3.644f,z,.23f,4.415f,.08f,clay,wall);
                    }
                    B(s*9.501f,-1.72f,48.45f,2.833f,4.327f,6.672f,steel,crystal);
                    B(s*9.556f,.54f,48.45f,3.583f,.384f,7.456f,trav,wall);
                    for(int j=0;j<6;j++)B(s*8.014f,-1.69f,45.35f+j*1.236f,.181f,4.263f,.143f,copper,rail);
                    for(int k=0;k<4;k++){
                        // The insulated headers turn down into the cable trench.
                        V a=At(s*8.213f,grade+1.24f+k*.56f,48.143f+.47f*k);
                        V b=a-X*s*(3.02f-.41f*k);
                        Tube(a,b,.121f,rosso,painted,14,-1,true);
                        V prev=b;
                        for(int j=1;j<=8;j++){
                            float t=j*PI/16;
                            V cur=b-.272f*s*X*Sin(t)-Y*.272f*(1-Cos(t));
                            Tube(prev,cur,.122f,rosso,painted,14);prev=cur;
                        }
                        Tube(prev,At(prev.x,grade,prev.z),.121f,rosso,painted,14,-1,true);
                        Disc(At(prev.x,G(prev.z)+.203f,prev.z),.182f,.317f,steel,rail,14);
                        for(int n=0;n<3;n++){
                            V c=a-X*s*(.491f+.416f*n);
                            Tube(c,c-s*.086f*X,.163f,steel,rail,16,-1,true);
                        }
                    }
                }
                Finish();
            }
        }
    }
}
