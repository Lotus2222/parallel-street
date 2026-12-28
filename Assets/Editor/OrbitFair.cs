using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Orbital {
        const int marine=0x194861, lacquer=0xc74629, travertine=0xf3e6c9;

        // The Helio observatory sits in a block of older masonry buildings.
        // Sky lobby and lower hall each fan out from the same core. The fins
        // are curved in section; both their inner and outer faces have depth.
        static void Helio(){
            Begin("OR Helio Hall",-4.3f,0,148,-16);
            Tray(0,-5,0,27.6f,20,18.04f,3.85f,0x285263,city);
            Tray(0,5.17f,0,29.88f,1.04f,19.91f,4.41f,travertine,city);
            // Blue brushed-metal bands, fine silver transoms, dark bronze glass.
            float Radius(float y){
                float lower=Clamp01((23-y)/17f),upper=Clamp01((y-31)/20f);
                return 6.49f+5.13f*lower*lower+2.46f*upper*upper;
            }
            for(int j=0;j<15;j++){
                float y=5.55f+3.04f*j;
                float a=Radius(y),b=Radius(y+2.89f);
                Tube(V.up*y,V.up*(y+2.97f),a,j%4==0?0x284657:0x194762,city,48,b,true);
                Tube(V.up*(y+2.768f),V.up*(y+3.174f),b+.52f,pearl,city,48,Radius(y+3.174f)+.31f,true);
                Tube(V.up*(y+.46f),V.up*(y+.62f),Radius(y+.53f)+.075f,0x7d9696,city,48);
            }
            for(int j=0;j<16;j++){
                float angle=(2*j+.32f)*PI/16;
                V dir=new V(Sin(angle),0,Cos(angle)),axis=new V(dir.z,0,-dir.x);
                V Blade(float y,float side,float outside){
                    float flare=Pow(Clamp01((21-y)/15),2)+Pow(Clamp01((y-37)/16),2);
                    float r=Radius(y)-.155f+outside*(1.23f+flare*2.64f);
                    return dir*r+V.up*y+axis*side*(.248f+.251f*flare);
                }
                for(int k=0;k<32;k++){
                    float a=5.54f+k*1.474f,b=a+1.474f;
                    V l=Blade(a,-1,1),r=Blade(a,1,1),u=Blade(b,-1,1),v=Blade(b,1,1);
                    Quad(l,r,v,u,travertine,city);
                    Quad(r,Blade(a,1,0),Blade(b,1,0),v,almond,city);
                    Quad(l,u,Blade(b,-1,0),Blade(a,-1,0),pearl,city);
                }
            }
            Tube(V.up*50.79f,V.up*52.72f,9.71f,pearl,city,48,13.27f,true);
            Tube(V.up*52.69f,V.up*53.19f,13.34f,0xc48043,city,48,13.34f,true);
            Tube(V.up*53.11f,V.up*56.28f,11.53f,marine,city,48,12.31f,true);
            for(int i=0;i<48;i++){
                V d=new V(Cos(i*PI/24),0,Sin(i*PI/24));
                Edge(d*11.55f+V.up*53.14f,d*12.32f+V.up*56.36f,.152f,0xf7d18f,city);
            }
            Tube(V.up*56.26f,V.up*57.02f,13.56f,travertine,city,56,13.96f,true);
            Tube(V.up*57,V.up*58.64f,13.96f,pearl,city,56,6.26f,true);
            Pod(V.up*58.17f,5.883f,2.79f,5.881f,0x4a8895,city,32);
            Tube(V.up*60,V.up*69,.658f,travertine,city,14,.089f,true);
            Pod(V.up*63.3f,2.01f,.27f,2.01f,0xdd6733,city,24);
            Finish(false);
        }

        // Setbacks leave room for copper plant rooms and framed roof gardens.
        static void OldTown(int id,float x,float z,int floors,float w,float yaw){
            Begin("OR masonry hotel "+id,x,0,z,yaw);
            const float depth=12.85f;
            int colour=id==0?0xa36243:id==1?0xc99861:0x8b6754;
            for(int f=0;f<floors;f++){
                int setback=f>=floors-2?2:f>=floors-5?1:0;
                float r=w-3.34f*setback,d=depth-2.98f*setback,y=f*3.31f-12;
                B(0,y+1.655f,0,r,3.31f,d,colour,city);
                if(f==floors-1||f==floors-3||f==floors-6){
                    B(0,y+3.19f,0,r+.71f,.292f,d+.76f,travertine,city);
                    B(0,y+2.897f,0,r+.32f,.181f,d+.36f,0x794e36,city);
                }
                for(int sign=-1;sign<=1;sign+=2){
                    int cols=RoundToInt(r/2.43f);
                    for(int i=0;i<cols;i++){
                        float u=(i+.5f-cols*.5f)*r/cols;
                        int glass=(i+3*f+id)%9==0?0x748884:0x293942;
                        B(u,y+1.65f,d*.5f*sign,1.427f,2.116f,.147f,glass,city);
                        B(u,y+2.17f,(d*.5f+.097f)*sign,1.54f,.113f,.108f,0xb68963,city);
                        B(u,y+.587f,(d*.5f+.092f)*sign,1.641f,.151f,.25f,0xe0be8c,city);
                    }
                    for(int i=-1;i<=1;i++)B(sign*r*.5f,y+1.657f,i*d*.297f,.16f,2.08f,1.436f,0x283d47,city);
                }
            }
            float h=floors*3.31f-12;
            B(0,h+.963f,0,4.727f,1.928f,3.612f,0x79604b,city);
            B(0,h+1.96f,0,5.161f,.208f,3.878f,travertine,city);
            Finish(false);
        }

        static void StreetClock(){
            // Bracket clock over the covered entrance. The dial is readable from either end.
            Begin("OR starburst clock",2.019f,G(8.42f)+3.85f,8.42f);
            Tube(new V(.234f,0,0),new V(1.774f,0,0),.071f,marine,gel,12);
            Tube(new V(.766f,0,0),new V(1.628f,-.659f,0),.046f,silver,chrome);
            B(1.574f,-.254f,0,.201f,.982f,.335f,marine,gel);
            for(int j=0;j<12;j++){
                V d=new V(Sin(PI*j/6),Cos(PI*j/6),0);
                Tube(d*.37f,d*(j%3==0?.776f:.566f),.066f,j%3==0?lacquer:0xb97929,gel,8,.009f);
            }
            Tube(V.back*.121f,V.forward*.121f,.451f,marine,gel,48,-1,true);
            for(int side=-1;side<=1;side+=2){
                V p=V.forward*(side*.134f);
                Tube(p*.82f,p,.408f,travertine,opal,48,-1,true);
                Loop(p,V.right*.407f,V.up*.407f,.02f,0xc98c4f,48);
                for(int j=0;j<12;j++){
                    V d=new V(Sin(PI*j/6),Cos(PI*j/6),0);
                    Edge(p*1.08f+d*.304f,p*1.08f+d*.381f,.021f,marine,gel);
                }
                V c=p*1.17f;
                Edge(c,c+new V(side*.189f,.113f,0),.043f,marine,gel);
                Edge(c,c+new V(-side*.251f,.159f,0),.034f,marine,gel);
                Pod(c,.042f,.042f,.031f,lacquer);
            }
            Finish();
        }

        static void TicketWindow(){
            // A railway ticket office refitted into a ground-floor apartment.
            for(int j=-1;j<=1;j+=2){
                B(-1.69f+j*1.29f,2.651f,.241f,.15f,.34f,.421f,marine,gel);
                B(-1.69f+j*2.076f,1.46f,.379f,.352f,1.031f,.163f,marine,gel);
            }
            Panel(-1.69f,2.596f,.512f,3.726f,.777f,.183f,.174f,0xc28c4e);
            PrintFace(new V(-1.69f,2.596f,.61f),V.forward,3.462f,.682f,9);
            Panel(-3.757f,1.453f,.53f,.878f,1.346f,.171f,.104f,travertine);
            PrintFace(new V(-3.757f,1.453f,.628f),V.forward,.779f,1.227f,8);
            Panel(.397f,1.49f,.521f,.793f,1.41f,.179f,.105f,silver,chrome);
            PrintFace(new V(.397f,1.49f,.62f),V.forward,.707f,1.329f,10);
            Tray(-1.688f,1.218f,.638f,2.963f,.108f,.583f,.141f,walnut,veneer);
            Panel(-1.685f,1.388f,.464f,.57f,.283f,.217f,.081f,marine);
            Panel(-1.678f,1.394f,.581f,.46f,.062f,.032f,.021f,0x111615);
            for(int j=-1;j<=1;j+=2)Edge(new V(-1.682f+j,1.212f,.806f),new V(-1.682f+j,.916f,.478f),.056f,0xb28c43,chrome);
        }
    }
}
