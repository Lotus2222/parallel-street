using UnityEngine;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Meridian {
        static void Panorama(){
            // The far districts are on staggered streets. Give each roof a
            // mechanical crown, stepped stone shoulders or a broadcasting mast.
            Random.InitState(61384);
            for(int row=0;row<3;row++){
                Begin("ME boulevard "+row);solid=false;
                for(int i=-12;i<=12;i++){
                    float x=20.73f*i+R(-3,3)+(row%2)*9.08f;
                    float z=183.5f+37.4f*row+R(-7,7);
                    float h=R(25,59)+row*8f;
                    if(Abs(x)<29)h*=.58f;
                    if(x>9&&x<41)h*=.65f;
                    if(i==-4||i==3)h+=18;
                    HorizonBlock(x,z,h,R(11.8f,17.8f),i+13+row*5,false);
                }
                Finish(false);
            }
            for(int side=-1;side<=1;side+=2){
                Begin("ME bayside "+side);solid=false;
                for(int i=0;i<13;i++){
                    float z=i*14.6f-38;
                    int id=i+(side>0?3:1);
                    HorizonBlock(side*(98+R(-4,4)),z,R(26,64),R(14,22),id,false);
                    HorizonBlock(side*(141+R(-6,6)),z+4.94f,R(18,85),R(17,25),id+3,false);
                    if(i<7)HorizonBlock(side*58,z,R(19,37),R(11,19),id+2,false);
                }
                // Street-facing exhibition fronts line both edges of the fair.
                for(int j=0;j<3;j++){
                    float x=side*(36+11.74f*j),z=60.63f;
                    float roof=10.35f+4.42f*j;
                    B(x,plaza+roof*.5f,z,11.64f,roof,8.38f,0x175a6c,85);
                    for(int k=0;k<=4;k++){
                        float y=plaza+roof*k*.25f;
                        B(x,y,z,11.83f,.381f,9.31f,k==4?oxide:chalk,enamel);
                    }
                    for(int k=-2;k<=2;k++)
                        B(x+2.37f*k,plaza+.5f*roof,z,.243f,roof+1.1f,9.92f,chalk,stone);
                }
                Finish(false);
            }
            Begin("ME terminal district");solid=false;
            for(int i=-8;i<=8;i++){
                HorizonBlock(i*17.38f,-68+R(-7,7),R(32,65),R(12,15),i+9,false);
                HorizonBlock(i*22.13f+7,-101+R(-11,11),R(31,82),R(12,19),i+11,false);
            }
            Finish(false);
            Begin("ME dispatch pinnacle",3.94f,0,-37,3);
            Tube(Y*2,Y*23,3.09f,petrol,85,28,3.51f,true);
            for(int i=0;i<11;i++)Tube(Radius(i*PI*2/11)*3.12f+Y*4,Radius(i*PI*2/11)*3.55f+Y*24,.129f,cream,enamel,8);
            Tube(Y*21,Y*23.81f,4.91f,chalk,enamel,40,9.32f,true);
            Tube(Y*23.7f,Y*26.82f,8.88f,petrol,glazing,40,9.69f,true);
            Tube(Y*26.82f,Y*27.19f,10.491f,oxide,enamel,40,10.12f,true);
            Pod(Y*27.19f,6.72f,2.282f,6.72f,teal,enamel,32);
            Tube(Y*29,Y*38.41f,.292f,brass,steel,10,.036f);
            Finish();
        }
        static void HorizonBlock(float x,float z,float h,float w,int id,bool brick){
            float y=brick?-8.57f:plaza;
            int type=id%5;
            int wall=brick?Pick(0x995439,0xb0a489,0xb17848,0xe0c7a6):Pick(0xe4c79f,0xdbcab6,0xa3bcb8,0x509297,0x986553,0x75979f);
            int window=brick?159:85;
            int facade=brick?render:81;
            int cornice=brick?0x604b3e:0xeae2ce;
            int pane=brick?0x544739:Pick(0x215269,0x314d5e,0x387580,0x365153);
            int decks=type==1?4:type==0?3:type==2?1:2;
            float d=brick?9.82f:R(8.1f,12.94f);
            for(int tier=0;tier<decks;tier++){
                float lift=decks==1?h:tier==0?h*.628f:h*.372f/(decks-1);
                B(x,y+lift*.5f,z,w,lift,d,pane,window);
                int count=type==1?6:type==0?4:2;
                for(int k=0;k<=count;k++){
                    float u=w*(k/(float)count-.5f);
                    B(x+u,y+.5f*lift,z,k==0||k==count?1.095f:.462f,lift+.38f,d+.72f,wall,facade);
                }
                // Wrap windows around the previously blind party walls.
                for(int face=-1;face<=1;face+=2){
                    float edge=x+face*(w*.5f+.565f);
                    float margin=brick?1.44f:1.03f;
                    B(edge,y+lift*.5f,z,.137f,lift-.32f,d-margin,pane,window);
                    for(int mull=-1;mull<=1;mull++)
                        B(edge+face*.061f,y+lift*.5f,z+d*.203f*mull,.174f,lift,.231f,wall,facade);
                }
                int stories=Max(1,RoundToInt(lift/3.62f));
                int section=type==0||type==3?1:type==1?5:3;
                for(int j=0;j<stories;j+=section){
                    B(x,y+lift*j/stories+.54f,z,w+1.52f,type==3?1.23f:.562f,d+.81f,wall,facade);
                }
                y+=lift;
                B(x,y-.229f,z,w+1.65f,.646f,d+.917f,cornice,facade);
                w*=.77f;d*=.8f;
            }
            if(type==1||type==4){
                B(x,y+1.49f,z,w*.57f,3.1f,d*.69f,wall,facade);
                float mast=h*.21f;
                Tube(P3(x,y,z),P3(x,y+mast,z),.415f,cornice,facade,6,.065f);
                if(type==1&&!brick)Pod(P3(x,y+.73f*mast,z),.82f,.952f,.82f,oxide,enamel,10);
            }else if(type==0){
                Tube(P3(x,y,z),P3(x,y+3.82f,z),w*.25f,wall,facade,12,-1,true);
                Tube(P3(x,y+3.77f,z),P3(x,y+4.88f,z),w*.268f,cornice,facade,12,.04f);
            }else{
                for(int j=-1;j<2;j++)B(x+j*w*.24f,y+.924f,z,w*.18f,j==1?3.98f:2.02f,d*.45f,wall,facade);
            }
        }
        static void Airliner(Exhibition flight){
            Begin("ME stratospheric express");solid=false;
            flight.liner=group;
            // Aluminium hull as a sequence of circular sections. The swept
            // stabilisers and low nacelles remain legible against the sky.
            float[] station={-15,-14.6f,-13.7f,-11.9f,-9,-5,1,5,9,13,15,16};
            float[] rad={.08f,1.04f,1.74f,2.43f,2.792f,2.866f,2.71f,2.38f,1.79f,1.05f,.59f,.041f};
            V Ring(int i,int j){
                float a=j*PI/16;
                return X*station[i]+rad[i]*(Y*Cos(a)+Z*Sin(a));
            }
            for(int i=0;i<station.Length-1;i++)for(int j=0;j<32;j++){
                int band=(j>15?31-j:j);
                int c=band==8?oxide:band==7?0x183340:band>10?0x71878b:chalk;
                V l=Ring(i,j),r=Ring(i+1,j),a=Ring(i,j+1),b=Ring(i+1,j+1);
                Quad(l,r,b,a,c,enamel,(l+a-X*(2*station[i])).normalized);
            }
            // The near wing dips as the liner banks. Both engines follow
            // its dihedral. The high tail is visible even at street level.
            for(int s=-1;s<=1;s+=2){
                V Wing(float x,float r)=>P3(x,-.59f+r*(s*.225f+.055f),s*r);
                void Foil(float a,float b,float c,float d,float span,int color){
                    V v0=Wing(a,.87f),v1=Wing(b,.87f),v2=Wing(c,span),v3=Wing(d,span);
                    V step=Y*.182f;
                    Quad(v0,v1,v2,v3,color,enamel);
                    Quad(v3-step,v2-step,v1-step,v0-step,0x9ea7aa,enamel);
                    Quad(v0,v3,v3-step,v0-step,cream,enamel);
                    Quad(v2,v3,v3-step,v2-step,oxide,enamel);
                    Quad(v1,v2,v2-step,v1-step,0x5e6873,enamel);
                }
                Foil(-6.63f,1.844f,8.162f,6.37f,14.966f,chalk);
                Foil(10.814f,14.473f,18.016f,16.534f,6.701f,teal);
                for(int i=0;i<2;i++){
                    float span=5.372f+i*3.271f;
                    V o=Wing(-2.662f+2.884f*i,span)-Y*1.27f;
                    Strut(o+X*.64f,o+X*.98f+Y*1.371f,.298f,0x9ba1a4,enamel);
                    Tube(o-X*2.33f,o+X*2.04f,.821f,cream,enamel,14,.532f,true);
                    Tube(o-X*2.39f,o-X*1.873f,.864f,oxide,enamel,14,-1,true);
                    Tube(o-X*2.405f,o-X*2.388f,.695f,0x193642,enamel,14,-1,true);
                }
                for(int i=-6;i<=6;i++){
                    float r=2.869f-.0032f*(i+2)*(i+2)*(1.52f+i*.108f);
                    Pod(P3(1.345f*i,.315f,s*(r-.021f)),.162f,.248f,.202f,0x102e3e,glazing,8);
                }
            }
            V top=P3(14.114f,7.36f,1.362f);
            Quad(X*7.5f,X*14,top+X*3.357f,top,oxide,enamel);
            Quad(P3(11.812f,4.713f,.807f),P3(16.44f,4.713f,.807f),P3(16.771f,5.47f,.952f),P3(12.492f,5.47f,.952f),chalk,enamel);
            Pod(P3(-12.306f,.672f,0),1.742f,1.011f,2.353f,0x193648,glazing,18);
            Finish(false);
        }
    }
}
