using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Portico {
            static void Piazza(){
                // The two colonnades have different vanishing directions.
                Gallery("west",-15.2f,80,84,8,5.84f,4.61f,9.95f,bone);
                Gallery("east",24.17f,72.32f,-82,5,6.37f,4.126f,8.24f,0xb8542c);
                Begin("MF   West wing",-28.22f,square,65.4f,17);
                B(0,5,-6,23,11.46f,14,0xe09037,stucco);
                B(0,10.72f,-6,23.58f,.377f,14.67f,burnt,cut);
                for(int j=-2;j<=2;j++){
                    B(j*4.138f,7.98f,1.04f,1.23f,2.472f,.07f,0x241c1a,black);
                    B(j*4.138f,6.739f,1.177f,1.491f,.176f,.528f,0xefa14c,cut);
                }
                Finish();
                Begin("MF   The red wing",49.48f,square,65,154);
                B(0,3.66f,-8,29.4f,8.16f,17,0xd78847,stucco);
                B(0,7.763f,-8,29.7f,.366f,17.45f,0x733825,stucco);
                for(int j=-2;j<=2;j++)B(4.917f*j,2.79f,.566f,2.319f,5.832f,.176f,nightBlue,black);
                Finish();
                Begin("MF   Viale",0,square,0);
                B(0,1.809f,111,260,3.81f,2.47f,0xb95428,remote);
                B(0,3.716f,111,260,.225f,2.93f,0xe18441,remote);
                B(0,.329f,109.682f,260,.745f,.53f,0x8e3922,remote);
                B(0,3.53f,109.735f,260,.124f,.289f,0x602d22,remote);
                B(0,1.51f,118,205,3.25f,12,umber,black);
                B(0,3.20f,118,208,.19f,8.61f,0x31231b,remote);
                for(int s=-1;s<=1;s+=2){
                    B(69*s,3.847f,86,59,7.89f,8.31f,0xbd6939,remote);
                    B(53*s,4.49f,109,19,9.23f,13.48f,0xd59853,remote);
                    for(int j=0;j<6;j++)
                        {
                            float h=j==1?10.644f:j==3?12.322f:9.072f;
                            B(s*(42+.26f*j),h*.5f,57+j*8,7,h,8.18f,0xc66d32,remote);
                            B(s*(42+.26f*j),h,57+j*8,7.21f,.25f,8.33f,0xe7a14f,remote);
                            if(j==3)for(int k=-1;k<=1;k++)B(s*39.2f,h-1.465f,57+j*8+k*2.12f,.32f,1.79f,.73f,0x362720,black);
                        }
                }
                Finish(false);
                Begin("MF   Four minutes before two",27.24f,square,99.1f,195);
                B(0,7.437f,-3,10.43f,15.1f,6,0xdc8139,high);
                B(0,15.03f,-3,10.82f,.357f,6.46f,0xffdc93,high);
                B(0,16.27f,-3,7.14f,2.313f,5,0xbc512b,high);
                B(0,17.448f,-3,7.397f,.328f,5.31f,0xe89545,high);
                for(int s=-1;s<=1;s+=2){
                    B(s*7.437f,4.78f,-4.534f,4.65f,9.89f,8.95f,0xe5ab5d,high);
                    B(s*7.437f,9.772f,-4.534f,4.86f,.283f,9.28f,bone,high);
                }
                B(0,7.926f,.068f,19.61f,.18f,.407f,0xfbba65,high);
                B(0,7.703f,.037f,19.48f,.214f,.252f,0x87381b,high);
                B(0,14.593f,.087f,10.51f,.234f,.27f,0x963c1c,high);
                Clock(new V(0,10.98f,.11f),2.759f);
                for(int j=-2;j<=2;j++){
                    B(j*3.81f,2.72f,.054f,2.438f,5.752f,.122f,0x1a1513,black);
                    B(j*3.81f,6.867f,.027f,.886f,.946f,.144f,0x201a18,black);
                }
                Finish(false);
                Rotunda(-14.25f,105.85f);
                Begin("MF   Afternoon beyond the wall",0,square,0);
                Palm(15.52f,113.88f,13.17f,-.059f);
                Palm(17.92f,114.73f,10.6f,.096f);
                for(int j=0;j<2;j++){
                    V a=new V(-42.2f-j*4.93f,0,134+j*14);
                    V b=a+Y*(29.4f-j*7.78f);
                    Tube(a,b,1.784f,0x9c4626,high,30,.891f,true);
                    Tube(b-.65f*Y,b,.995f,0x673621,remote,30,-1,true);
                    Tube(b-Y*1.67f,b-Y*1.41f,.982f,0xd68c43,remote,30);
                }
                for(int j=0;j<39;j++){
                    float x=-142+j*7.66f,h=R(3.87f,9.22f);
                    if(Abs(x)<27)h*=.48f;
                    B(x,h*.5f,159+R(-7,7),R(7.9f,14.6f),h,R(8,13),Pick(0xc77b42,0xd8a658,0xae7246),remote);
                }
                Ridge(202,12,0x9e713b,.23f);
                Ridge(237,19,0xcf9953,1.76f);
                Finish(false);
                // Continue the station and tower shadows past the camera shadow distance.
                Begin("MF   Station shade",0,square+.012f,0);
                void Shade(float x,float z,float len,float reach){
                    V a=new V(x,0,z),b=a+X*len,c=new V(-reach,0,-reach*.495f);
                    Quad(a,b,b+c,a+c,earth,silhouette);
                }
                Shade(18.21f,98.26f,18.475f,8.95f);
                Shade(22.66f,100.61f,10.41f,14.5f);
                Shade(-18.53f,104.48f,7.928f,30.6f);
                Finish(false);
                Monument();
            }
            static void Ridge(float depth,float scale,int c,float offset){
                V Last(int j){
                    float u=j*7.34f;
                    float y=scale*(.33f+.18f*Sin(u*.07f+offset)+.21f*PerlinNoise(u*.051f,offset)+R(-.04f,.042f));
                    return new V(u,y,depth);
                }
                V a=Last(-44);
                for(int j=-43;j<=44;j++){
                    V b=Last(j);
                    Quad(a,b,b-42*Y,a-42*Y,c,remote);
                    a=b;
                }
            }
            static void Gallery(string name,float x,float z,float yaw,int count,float width,float rise,float top,int col){
                Begin("MF   Galleria "+name,x,square,z,yaw);
                float len=width*count;
                for(int i=0;i<count;i++){
                    float u=(i+.5f-count*.5f)*width;
                    Arc(u,0,rise,top,width,width*.388f,1.09f,col,stucco,false);
                    B(u,top*.5f-.41f,-5.27f,width,top+.71f,.28f,0x141916,black);
                    B(u,rise*.5f,-4.96f,width*.376f,rise,.256f,0x0b1111,black);
                    B(u,top-.62f,-3.05f,width,1.21f,5.47f,0x251a18,black);
                    if(i%2==0)B(u+width*.5f,rise*.79f,-3,.416f,top,4.31f,0x322120,reveal);
                }
                for(int e=-1;e<=1;e+=2)B(e*(len*.5f-.24f),top*.5f-.05f,-3,.48f,top+.1f,5.95f,col,stucco);
                B(0,top,-2.878f,len+.348f,.28f,6.336f,Tone(col,.89f),cut);
                B(0,top+.211f,-2.871f,len+.458f,.218f,6.52f,Tone(col,1.05f),cut);
                B(0,.089f,-2.55f,len+.33f,.19f,5.824f,Tone(col,.78f),cut);
                Finish();
            }
            static void Clock(V center,float r){
                void Disk(float d,float radius,int c){
                    Tube(center+Z*r*d,center+Z*r*(d+.057f),radius*r,c,ink,80,-1,true);
                }
                Disk(0,1,0x45231a);Disk(.058f,.929f,0xb77934);Disk(.117f,.868f,0xffe4aa);
                for(int i=0;i<60;i++){
                    V d=X*Sin(i*PI/30)+Y*Cos(i*PI/30);
                    V p=center+Z*.186f*r;
                    Edge(p+d*(i%5==0?.621f:.758f)*r,p+d*.806f*r,(i%5==0?.063f:.0123f)*r,0x292017,ink,.012f);
                }
                void Hand(float t,float l,float w){
                    V d=Y*Cos(t)-X*Sin(t),side=new V(-d.y,d.x,0);
                    V p=center+Z*.199f*r;
                    Quad(p-r*(.158f*d+w*side),p+r*(l*d-w*side*.29f),p+r*(l*d+w*side*.29f),p+r*(-.158f*d+w*side),nightBlue,ink);
                }
                Hand((1+56f/60)*PI/6,.549f,.065f);Hand(56*PI/30,.762f,.042f);Disk(.214f,.086f,0x242022);
            }
            static void Rotunda(float x,float z){
                Begin("MF   Il torrione",x,square,z);
                Tube(-Y*.35f,Y*17.11f,5.63f,0xc65024,high,88,5.557f,true);
                for(int j=0;j<18;j++){
                    float t=j*tau/18;
                    V u=Polar(t),v=Polar(t-PI*.5f);
                    Box(u*5.625f+Y*12.68f,v*.376f,Y*1.477f,u*.09f,0x221817,black);
                    Box(u*5.633f+Y*5.578f,v*.15f,Y*.782f,u*.08f,0x321c12,black);
                    Box(u*5.426f+Y*19.347f,v*.246f,Y*1.72f,u*.319f,0xffdda3,high);
                }
                Disc(Y*16.723f,5.762f,.27f,0x8b391e,high,72);
                Disc(Y*17.289f,5.91f,.813f,0xffc476,high,80);
                Disc(Y*19.265f,4.765f,3.43f,0x291c19,black,76);
                Disc(Y*21.177f,5.947f,.592f,bone,high,80);
                Disc(Y*21.56f,5.787f,.261f,burnt,high,80);
                Disc(Y*22.95f,3.993f,2.579f,0xcb522a,high,60);
                Disc(Y*24.214f,4.15f,.244f,0xf8c477,high,68);
                Tube(Y*24,Y*28.62f,.087f,0x302421,ink,12,.066f,true);
                Quad(Y*28.56f,Y*27.01f,new V(-2.48f,26.687f,.128f),new V(-2.51f,28.44f,.128f),0xd82c16,ink);
                Quad(new V(-2.51f,28.44f,.128f),new V(-2.48f,26.687f,.128f),new V(-4.76f,27.13f,-.56f),new V(-4.72f,28.488f,-.56f),0xaa2419,ink);
                Finish(false);
            }
            static void Palm(float x,float z,float size,float slope){
                V a=new V(x,0,z),top=a+Y*size+X*size*slope;
                Tube(a,top,.401f,0x3f3121,foliage,12,.21f,true);
                Oval(top-Y*.313f,X*.579f,Y*.927f,Z*.572f,0x292719,foliage);
                for(int j=0;j<23;j++){
                    V dir=Polar(j*2.4f),w=V.Cross(dir,Y),start=top;
                    float reach=R(.21f,.32f)*size, drop=R(.24f,.46f)*size,rise=(.31f-j*.0076f)*size;
                    int col=Pick(0x1b291c,0x373a19,0x454322,0x212e1d);
                    for(int k=1;k<=19;k++){
                        float t=k/19f;
                        V tip=top+dir*(reach*t)+Y*(rise*t-drop*t*t);
                        Tube(start,tip,.055f*(1.01f-t)+.013f,col,foliage,5);
                        if(k>=3)for(int s=-1;s<=1;s+=2){
                            float d=Sin(t*PI)*R(.54f,.96f);
                            V point=tip+w*d*.64f*s+dir*d*.372f-Y*d*(.3f+t*.625f);
                            Face(start-(tip-start)*.15f,tip,point,col,foliage);
                        }
                        start=tip;
                    }
                }
            }
        }
    }
}
