using UnityEngine;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Meridian {
        public static void Tomorrow(Transform root){
            Random.InitState(38642);
            lens=Surface("MeridianGlass");
            Folder("61   Meridian Avenue",root);
            Begin("ME promenade");
            for(int s=-1;s<=1;s+=2){
                Verge(s,25,0xba9a7d,78);
                Box(P(s*2.61f,18.5f,.012f),X*.036f,Y*.017f,P(0,33.47f),brass,steel);
            }
            B(0,-9.01f,17,59,10.3f,70,0x956e4a,stone);
            Fence(false);Finish();
            // The narrow street alternates deep showrooms with vertical cores.
            float[] edges={-14.8f,-1.02f,9.76f,20.61f,30.78f,41.22f,49.03f};
            for(int side=-1;side<=1;side+=2)for(int j=0;j<6;j++){
                int id=j+(side==1?6:0);
                string[] shop={"COMET","ASTRA","JET","LUNA","SCOPE","METRO","PLAZA","14","ATLAS","SOL","ORBIT","AIR"};
                int[] accent={oxide,teal,petrol,oxide,brass,teal,petrol,oxide,0x236d96,brass,teal,oxide};
                float x=new float[]{4.62f,4.14f,4.66f,4.07f,4.85f,5.89f,4.3f,4.34f,4.07f,4.96f,4.48f,5.61f}[id];
                Arcade(side,id,shop[id],x,(edges[j]+edges[j+1])*.5f,edges[j+1]-edges[j]-.081f,accent[id]);
            }
            Begin("ME dispatch hall",0,G(-15),-15);
            Tray(0,3,-5,34,9,10,1.9f,0x42828b,glazing);
            for(int i=-14;i<=14;i++)B(i,3.53f,.022f,.094f,8.68f,.284f,chalk,enamel);
            Tray(0,3.32f,-3.5f,32,.39f,10,2,chalk);
            Tray(0,7.51f,-3.5f,36,.47f,9,1.34f,chalk);
            Letters("CENTRAL",P3(0,4.65f,.28f),1.25f,cream,lit);
            Finish();
            Folder("62   Concourse",root);
            foreach(float z in new[]{8.04f,18.83f,32.26f,43.91f}){
                float x=z<10||z>30&&z<40?-2.86f:2.86f;
                Beacon(x,z);
            }
            CityOfTomorrow(root);
        }
        static void Arcade(int s,int id,string name,float x,float z,float w,int tint){
            string tag="ME "+name;
            float y=G(z),width=w-.68f;
            int bays=id==7?6:Max(4,RoundToInt(width/1.36f));
            bool fin=id==0||id==3||id==8||id==10;
            bool wings=id==2||id==4||id==7||id==9;
            Begin(tag,s*x,y,z,-90*s);
            B(0,.064f,-2.64f,w-.048f,.944f,6.87f,0x997a65,stone);
            Tray(0,.49f,-2.31f,w-.026f,.151f,6.4f,.41f,chalk,stone);
            B(0,2,-5.5f,w-.116f,6.8f,2.02f,tint,facing);
            B(0,1.74f,-4.402f,w-.29f,3.7f,.16f,0x71472b,wood);
            for(int sign=-1;sign<=1;sign+=2){
                B(sign*(w*.5f-.168f),1.42f,-2.06f,.318f,5.01f,4.88f,sign<0?cocoa:chalk,sign<0?wood:stone);
                Tube(P3(sign*width*.48f,.24f,.349f),P3(sign*width*.48f,3.64f,.349f),.109f,brass,steel,20,.167f,true);
            }
            // Three tiers of ribbed canopy, its luminous edge and the soffit bulbs.
            Tray(0,3.74f,-1.9f,w-.02f,.27f,6.6f,1.161f,chalk);
            Tray(0,3.896f,-1.91f,w-.029f,.065f,6.68f,1.171f,tint);
            Tray(0,3.588f,-1.77f,w-.05f,.104f,6.12f,1.112f,0x764436,wood);
            for(int j=0;j<bays;j++){
                float u=width*((j+.5f)/bays-.5f);
                Pod(P3(u,3.528f,.782f),.105f,.043f,.105f,light,burn,10);
                B(u,3.516f,-.44f,.041f,.061f,2.93f,brass,steel);
            }
            B(0,.77f,.025f,width,.434f,.18f,tint,facing);
            Joinery(width,.996f,2.467f,bays,ink,steel);
            float door=id==7?1.728f:(id%2==0?-1:1)*width*(.5f-1.5f/bays);
            float dw=width/bays;
            Orbital.Panel(door,2.01f,.143f,dw+.054f,2.94f,.168f,.151f,brass,steel);
            Orbital.Panel(door,2.018f,.226f,dw-.06f,2.85f,.121f,.121f,id==7?oxide:petrol,enamel);
            Orbital.Panel(door,2.23f,.293f,dw-.21f,1.875f,.077f,.187f,0x163d4a,glazing);
            Strut(P3(door-.318f,1.49f,.396f),P3(door-.318f,2.062f,.396f),.033f,brass);
            Orbital.Panel(door,1.012f,.31f,dw-.22f,.306f,.05f,.042f,0xbd9650,steel);
            float steps=Min(x-3.02f,1.23f);
            for(int j=0;j<3;j++){
                float length=steps*(1-j*.224f);
                Tray(door,.468f-.174f*(2-j),length*.5f,dw+.61f-.121f*j,.173f,length,.125f,0xc8996a,stone);
            }
            if(id==1||id==9){
            B(-.67f,1.018f,-2.382f,width*.615f,.889f,.767f,tint,facing);
            Tray(-.67f,1.51f,-2.382f,width*.639f,.154f,1.002f,.325f,chalk);
            for(int i=-2;i<=2;i++){
                float u=i*width*.13f-.65f;
                Tube(P3(u,.568f,-1.41f),P3(u,1.193f,-1.41f),.048f,ink,steel);
                Pod(P3(u,1.242f,-1.41f),.271f,.106f,.271f,i%2==0?oxide:cream,enamel,12);
                Pendant(P3(u,3.49f,-2.62f),.39f+.069f*Abs(i),false);
                for(int a=0;a<3;a++){
                    float v=u+.223f*a;
                    Tube(P3(v,1.59f,-2.4f),P3(v,1.714f,-2.4f),.075f,cream,enamel,12,.087f,true);
                }
            }
            }else Display(id,width,tint);
            if(id!=7)Letters(name,P3(-.35f,2.546f,-4.271f),.46f,light,lit);
            int floors=new[]{2,3,4,2,6,2,5,2,3,5,2,2}[id];
            float depth=fin?.719f:wings?1.493f:1.973f;
            if(fin){
                for(int n=0;n<=bays;n++){
                    float t=n/(float)bays-.5f,u=t*(w-.693f);
                    float top=4.17f+floors*2.872f+.481f*Cos(t*PI);
                    PanelFin(u,4.103f,top,depth,tint,n%3==0);
                }
            }
            for(int j=0;j<floors;j++){
                float baseY=4.084f+j*2.872f;
                float recess=fin?0:wings?.41f*j:.083f*j;
                float edge=depth-recess;
                float span=w-.22f-(fin?0:.116f*j);
                float back=-6.49f;
                float mid=(back+edge)*.5f;
                Tray(0,baseY+.151f,mid,span,.522f,edge-back,fin?.25f:1.568f,fin?petrol:chalk,stone);
                Tray(0,baseY+1.399f,mid-.029f,span-.39f,2.056f,edge-back-.39f,fin?.26f:1.513f,0x254354,glazing);
                Tray(0,baseY+2.602f,mid,span-.154f,.61f,edge-back-.07f,fin?.226f:1.433f,fin?ink:chalk,enamel);
                Tray(0,baseY+2.767f,mid,span,.081f,edge-back+.185f,1.614f,tint,enamel);
                int count=Max(3,bays-1);
                for(int k=0;k<=count;k++){
                    float u=(span-3.02f)*(k/(float)count-.5f);
                    B(u,baseY+1.432f,edge-.196f,.069f,2.12f,.112f,brass,steel);
                    if(id%3==2&&k%2==1)Orbital.Panel(u,baseY+1.395f,edge,.115f,2.311f,.61f,.052f,chalk);
                }
                if(wings){
                    Tray(0,baseY+.34f,mid+.22f,span+.014f,.086f,edge-back+.52f,1.41f,brass,steel);
                    for(int k=-2;k<=2;k++){
                        float v=k*(span-2.37f)*.24f;
                        Strut(P3(v,baseY+.376f,edge+.311f),P3(v,baseY+1.113f,edge+.311f),.022f,petrol);
                    }
                    Strut(P3(1.06f-span*.5f,baseY+1.1f,edge+.31f),P3(span*.5f-1.06f,baseY+1.1f,edge+.31f),.032f,brass);
                }
                if(id%3==1)for(int k=-1;k<=1;k++)B(k*span*.281f,baseY+1.091f,edge-.092f,.044f,1.51f,.142f,chalk,enamel);
                B(0,baseY+1.98f,edge-.202f,span-3.07f,.055f,.087f,0x93a8af,steel);
            }
            // Cantilevered lettering faces the incoming pedestrian.
            if(id==2||id==5||id==10||id==9){
                float u=s*(w*.5f-.88f);
                int len=name.Length;
                Orbital.Panel(u,5.71f,depth+.162f,1.09f,3.92f,.239f,.368f,tint);
                Strut(P3(u,4.43f,depth+.28f),P3(u,4.43f,depth+.97f),.051f,brass);
                Strut(P3(u,6.84f,depth+.28f),P3(u,6.84f,depth+.97f),.051f,brass);
                Letters(name,P3(u,5.71f,depth+.301f),Min(.81f,2.82f/len),cream,lit,1.21f,true);
            }
            if(id==7)Letters("14",P3(door,2.36f,.361f),.638f,chalk,lit);
            if(id==1||id==6||id==4){
                Tray(0,4.084f,.27f,Min(w-1,7.34f),.51f,2.726f,.994f,tint);
                Letters(name,P3(0,4.091f,1.656f),.375f,cream,lit,1.3f);
            }
            if(id==7){
                for(int j=0;j<6;j++){
                    float u=-width*.5f+.31f+.282f*j;
                    Orbital.Panel(u,1.974f,.231f,.133f,2.911f,.573f,.057f,chalk,stone);
                }
                Orbital.Panel(.531f,1.47f,.161f,.347f,.543f,.121f,.046f,brass,steel);
                for(int j=0;j<4;j++)B(.531f,1.546f+j*.041f,.232f,.218f,.019f,.017f,jet,steel);
                Pod(P3(.531f,1.376f,.241f),.054f,.054f,.022f,oxide,enamel,12);
            }
            if(id==7||id==11||id==5||id==3||id==8){
                float u=width*(id%2==0||id==7?.373f:-.34f);
                Tray(u,.648f,.657f,1.852f,.468f,.678f,.284f,tint);
                Tray(u,.881f,.657f,1.726f,.047f,.586f,.251f,cocoa,wood);
                for(int k=0;k<12;k++){
                    V t=P3(u+R(-.664f,.664f),.961f,.657f+R(-.163f,.163f));
                    Bush(t,P3(.31f,R(.218f,.491f),.218f),Pick(0x528030,0x337458,0x537451),28,.61f);
                    if(k%3==1)Bush(t+Y*.26f,P3(.218f,.117f,.17f),Pick(oxide,cream,brass),22,.45f);
                }
            }
            Hit(0,1.01f,-.65f,w,4.32f,1.79f);
            Finish();
            Glaze(tag,s*x,y,z,-90*s,bays,width,2.453f,1,0,false,1.0f);
        }
        static void Beacon(float x,float z){
            Begin("ME starclock "+RoundToInt(z),x,G(z),z);
            float d=-Sign(x);
            Tube(V.zero,Y*3.661f,.074f,petrol,steel,14,.05f);
            Tube(-Y*.033f,Y*.36f,.154f,oxide,enamel,18,.093f,true);
            Strut(Y*3.17f,Y*3.75f+X*(d*1.086f),.04f,brass);
            Pod(Y*3.76f+X*d, .441f,.093f,.281f,light,burn);
            Pod(Y*3.857f+X*d,.492f,.081f,.324f,teal);
            V p=Y*2.623f-Z*.096f;
            Tube(p,p-Z*.158f,.398f,cream,steel,40,-1,true);
            Hoop(p-Z*.169f,.389f,.027f,oxide,enamel);
            for(int j=0;j<12;j++)Strut(p+At(j*PI/6)*.307f-Z*.162f,p+At(j*PI/6)*.355f-Z*.162f,.01f,ink);
            Strut(p-Z*.183f,p-Z*.183f+P3(.125f,.156f,0),.021f,teal);
            Strut(p-Z*.191f,p-Z*.191f+P3(-.211f,.046f,0),.016f,teal);
            Hit(0,1.2f,0,.28f,2.47f,.28f);
            Finish();
        }
    }
}
