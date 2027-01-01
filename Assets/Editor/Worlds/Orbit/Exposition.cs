using UnityEngine;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Meridian {
        static void FairSkyline(Exhibition flight){
            // Leave a low saddle over the terminal for the planet. A fan of
            // three axes frames the skyline from the opposite end of the lane.
            Observatory(-16.02f,125.32f,flight);
            Biosphere(-27.56f,103.7f);
            CrescentHotel(47.1f,118,13,32,19,0xca4a2c,1);
            CrescentHotel(-56,85,8,29,-109,0x168686,2);
            Pavilion(44.42f,91.15f);
            TwinSpire(-57,141,52,1);
            TwinSpire(77,95,35,2);
            Steamer(16,140,13,8,3,teal);
            Steamer(-81,114,22,10,4,brass);
            Steamer(-31,-36,15,11,5,teal);
            Steamer(39,-28,21,12,6,oxide);
            Panorama();
            Airliner(flight);
        }
        static void Observatory(float x,float z,Exhibition flight){
            Begin("ME radial pavilion",x,plaza,z,-19);
            for(int i=0;i<3;i++){
                float y=i*2.9f;
                Tube(Y*y,Y*(y+2.89f),12.4f-i,0x164159,glazing,64,12.49f-i,true);
                Tube(Y*(y+2.6f),Y*(y+3.16f),14.2f-i,chalk,enamel,64,14.71f-i,true);
            }
            // Three inclined load-bearing arches taper below the saucer.
            Tube(Y*7,Y*39.55f,3.252f,0x205168,glazing,36,1.844f);
            for(int i=0;i<16;i++){
                V a=Radius(i*PI/8);
                Tube(Y*8.3f+a*3.26f,Y*39.82f+a*1.91f,.092f,brass,steel,6);
            }
            for(int j=0;j<3;j++){
                float a=j*2*PI/3-.46f;
                for(int side=-1;side<=1;side+=2){
                    V Frame(float u){
                        float r=3.49f+7.192f*Pow(1-u,3.62f)+4.65f*Pow(u,6);
                        float rad=a+side*(.071f+.237f*Pow(1-u,3));
                        return r*Radius(rad)+Y*(7.64f+32.1f*u);
                    }
                    for(int i=0;i<23;i++){
                        V p=Frame(i/23f),q=Frame((i+1)/23f);
                        V tangent=Radius(a+PI*.5f);
                        Box((p+q)*.5f,Radius(a)*(.75f+.471f*Abs(1-i/11f)),(q-p)*.536f,tangent*.342f,chalk,enamel);
                        Tube(p+tangent*(side*.342f),q+tangent*(side*.342f),.124f,oxide,enamel,7);
                    }
                }
                for(int jx=0;jx<4;jx++){
                    V p=Y*(13.22f+5.63f*jx);
                    Strut(p,p+Radius(a)*4.096f,.18f,brass,steel);
                }
            }
            Tube(Y*35.67f,Y*38.97f,3.84f,chalk,enamel,60,8.13f,true);
            Tube(Y*38.98f,Y*40.86f,8.9f,petrol,enamel,64,13.81f,true);
            Tube(Y*40.8f,Y*41.43f,13.93f,oxide,enamel,64,14.49f,true);
            Tube(Y*41.44f,Y*41.97f,14.42f,cream,enamel,64,13.47f,true);
            Tube(Y*41.989f,Y*45.49f,10.711f,0x163443,glazing,64,12.849f,true);
            for(int j=0;j<48;j++){
                V v=Radius(j*PI/24);
                Tube(v*10.804f+Y*41.83f,v*12.97f+Y*45.56f,.118f,j%4==0?chalk:brass,enamel,7);
                V w=Radius((j+1)*PI/24);
                Strut(v*13.36f+Y*42,w*13.36f+Y*42,.069f,brass);
                Strut(v*13.36f+Y*42,v*13.36f+Y*42.85f,.047f,brass);
                Strut(v*13.36f+Y*42.85f,w*13.36f+Y*42.85f,.058f,brass);
                if(j%2==0)Strut(v*4.74f+Y*36.06f,v*13.41f+Y*40.92f,.159f,chalk,enamel);
            }
            Tube(Y*45.38f,Y*45.87f,14.811f,cream,enamel,64,14.18f,true);
            Tube(Y*45.88f,Y*46.92f,14.17f,chalk,enamel,64,7.63f,true);
            Pod(Y*46.92f,7.372f,2.92f,7.372f,0x1b8891,enamel,36);
            Tube(Y*48,Y*65.38f,.679f,cream,enamel,18,.083f,true);
            for(int i=0;i<3;i++){
                float y=50+i*2.058f;
                Tube(Y*y,Y*(y+.281f),3.821f-i*.91f,oxide,enamel,36,3.227f-i*.91f,true);
            }
            Pod(Y*57.21f,.666f,.666f,.666f,oxide,enamel);
            Finish();
            Begin("ME beacon",x,plaza+51.7f,z);
            flight.beacon=group;
            V axle=X*7.02f+Y*2.285f;
            Band(V.zero,axle,Z*6.927f,.109f,brass,steel);
            Pod(axle,.823f,.823f,.823f,oxide);
            Pod(-axle,.523f,.523f,.523f,cream);
            Finish(false);
        }
        static void Biosphere(float x,float z){
            Begin("ME hydroponics",x,plaza,z);
            Tube(Y*0,Y*4.19f,13.38f,petrol,glazing,64,13.713f,true);
            for(int j=0;j<2;j++){
                Tube(Y*(.5f+3*j),Y*(1.02f+3*j),14.14f,chalk,enamel,64,14.41f,true);
            }
            // Alternate half a bay at each latitude to get triangular panes
            // with genuinely different normals (and individual reflections).
            const int sectors=24,rows=7;
            V Knot(int i,int j){
                float u=(i+.5f*j)*(2*PI/sectors),v=j*PI/(2*rows);
                return Y*(4.1f+11.28f*Sin(v))+Radius(u)*13.63f*Cos(v);
            }
            for(int j=0;j<rows;j++)for(int i=0;i<sectors;i++){
                V a=Knot(i,j),b=Knot(i+1,j),c=Knot(i,j+1),d=Knot(i+1,j+1);
                int tint=Pick(0x178c9e,0x2dafb7,0x5fb6b4,0x257e90);
                Face(a,c,b,tint,88);
                if(j<rows-1){
                    Face(c,d,b,Tone(tint,R(.66f,1.12f)),88);
                    Strut(b,c,.064f,cream,enamel);
                }
                Strut(a,b,.072f,cream,enamel);Strut(a,c,.082f,chalk,enamel);
                if(i%3==0&&j==0)Strut(a,Y*.13f+Radius(i*2*PI/sectors)*14.2f,.181f,chalk,enamel);
            }
            Tube(Y*15.24f,Y*15.56f,2.697f,chalk,enamel,32,2.61f,true);
            Finish();
        }
        static void Pavilion(float x,float z){
            // A tilted planetarium on a three legged candlestick plinth.
            Begin("ME planetarium",x,plaza,z,28);
            Tube(V.zero,Y*4.11f,7.4f,petrol,glazing,48,8.6f,true);
            Tube(Y*4,Y*4.68f,9.67f,cream,enamel,48,10.421f,true);
            for(int j=0;j<3;j++){
                V v=Radius(j*PI*2/3);
                Tube(v*3+Y*.17f,v*8.71f+Y*10.2f,.97f,chalk,enamel,12,.41f);
            }
            V p=Y*13.15f;
            Pod(p,9.06f,9.06f,9.06f,0xe07628,70,48);
            V t=X*.92f+Y*.392f;
            V up=X*(-.392f)+Y*.92f;
            for(int i=-2;i<=2;i++){
                float r=9.355f+i*.49f;
                Band(p,t*r,Z*r,.118f,i==2?oxide:cream,enamel,56);
            }
            for(int j=-3;j<=3;j++){
                float h=2.123f*j,r=Sqrt(9.11f*9.11f-h*h);
                Band(p+up*h,t*r,Z*r,.052f,0xdaaf59,steel,56);
            }
            Band(p,t*9.481f,up*9.481f,.23f,chalk,enamel,64);
            Tube(p-up*9.8f,p+up*11.6f,.165f,brass,steel,10);
            Pod(p+up*11.57f,.517f,.517f,.517f,oxide);
            Finish();
        }
        static void TwinSpire(float x,float z,float h,int n){
            Begin("ME telegraph "+n,x,plaza,z,x>0?29:-21);
            for(int s=-1;s<=1;s+=2){
                float y=h+(s==-1?13:0);
                V p=X*s*6.81f;
                Tube(p,p+Y*y,6.1f,0x19415a,85,28,5.66f,true);
                for(int i=0;i<16;i++){
                    V v=Radius(i*PI/8);
                    Tube(p+v*6.19f,p+Y*(y+1.41f)+v*5.81f,i%2==0?.29f:.132f,i%2==0?chalk:brass,enamel,6);
                }
                Tube(p+Y*(y-.117f),p+Y*(y+1),6.381f,cream,enamel,32,6.86f,true);
                Tube(p+Y*(y+.893f),p+Y*(y+3.21f),4.42f,teal,glazing,32,4.742f,true);
                Tube(p+Y*(y+3.1f),p+Y*(y+3.49f),5.44f,oxide,enamel,32,5.04f,true);
                Tube(p+Y*(y+3.29f),p+Y*(y+10),.322f,cream,enamel,14,.028f);
            }
            for(int i=0;i<2;i++){
                V p=Y*h*(.39f+i*.48f);
                Tray(0,p.y,0,19.51f,3.213f,5.64f,2,petrol,glazing);
                Tray(0,p.y-1.38f,0,18.42f,.63f,6.23f,1.94f,oxide);
            }
            Finish();
        }
        static void CrescentHotel(float x,float z,int floors,float width,float yaw,int accent,int id){
            Begin("ME arc hotel "+id,x,plaza,z,yaw);
            const int bays=24;
            V Front(int j,float y,float outwards){
                float u=j/(float)bays-.5f;
                return P3(width*u,y,9.613f*u*u*2-6.375f-outwards);
            }
            for(int j=0;j<bays;j++){
                V a=Front(j,0,0),b=Front(j+1,0,0);
                float roof=floors*3.29f;
                Quad(a,a+Y*roof,b+Y*roof,b,Pick(0x224e5f,0x17596c,0x174359),85);
                if(j==0||j==bays-1){
                    V p=j==0?a:b;
                    V q=p+Z*10;
                    Quad(p,q,q+Y*roof,p+Y*roof,cream,enamel);
                    for(int i=0;i<floors;i++)B(p.x,(i+.48f)*3.29f,p.z+4,.283f,1.627f,6.881f,0x174760,glazing);
                }
                for(int i=1;i<=floors;i++){
                    float y=i*3.29f;
                    V u=Front(j,y,.94f),v=Front(j+1,y,.94f);
                    V size=(v-u)*.502f;
                    bool band=i%4==0;
                    Box((u+v)*.5f+Z*1.104f,size,Y*(band?.357f:.216f),Z*1.117f,band?accent:chalk,enamel);
                    if(!band)Strut(u+Y*.727f,v+Y*.727f,.055f,brass,steel);
                    if(j%2==0)Strut(u,v-size*2+Y*.74f,.06f,cream,enamel);
                }
                if(j%3==1){
                    V c=Front(j,0,j==10?1.277f:1.01f);
                    B(c.x,roof*.5f,c.z,j%9==1?.584f:.221f,roof+(j%9==1?3.02f:1.34f),1.78f,chalk,stone);
                }
                if(j%2==0)B((a.x+b.x)*.5f,roof*.49f,(a.z+b.z)*.5f,.083f,roof,.37f,brass,steel);
                Quad(a+Y*roof,a+Y*roof+Z*11,b+Y*roof+Z*11,b+Y*roof,chalk,stone);
            }
            B(0,1.645f*floors,6.29f,width-.448f,3.29f*floors,5,0x1d4653,85);
            Tray(-width*.14f,3.29f*floors+1.428f,1,width*.62f,3.02f,7,2.7f,petrol,glazing);
            Tray(-width*.14f,3.29f*floors+3.1f,1,width*.68f,.64f,8,3,chalk);
            V pole=P3(width*.289f,3.29f*floors,2);
            Tube(pole,pole+Y*12,.291f,brass,steel,12,.03f);
            for(int j=0;j<3;j++)Pod(pole+Y*(4+j*1.29f),1.752f-.35f*j,.31f,1.752f-.35f*j,accent,enamel);
            Finish();
        }
    }
}
