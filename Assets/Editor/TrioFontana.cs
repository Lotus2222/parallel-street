using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        // Turned stone: paired radii/heights measured from a common spring line.
        static void Turn(V p,int colour,float scale,int count,params float[] sections){
            for(int j=0;j<sections.Length-2;j+=2){
                Tube(p+V.up*sections[j+1]*scale,p+V.up*sections[j+3]*scale,
                    sections[j]*scale,colour,stone,count,sections[j+2]*scale,true);
            }
        }
        static void Baluster(V p,float h){
            Turn(p,ivoryStone,h,8,.107f,0,.107f,.096f,.068f,.145f,.121f,.34f,.112f,.425f,
                .052f,.64f,.059f,.716f,.09f,.74f,.095f,.808f,.072f,.845f,.112f,.913f,.112f,1);
        }
        // Carved leaping fish. A sweep around the bent spine keeps the head, fins
        // and bifurcated tail in the same plane as their individual water arcs.
        static V Dolphin(V p,V outwards,float size,int c,int k){
            V across=V.Cross(V.up,outwards);
            V Q(float u,float h,float w=0)=>p+size*(u*outwards+h*V.up+w*across);
            V[] spine={
                Q(-.12f,1.48f),Q(-.24f,1.28f),Q(-.28f,.992f),Q(-.229f,.82f),Q(-.125f,.692f),
                Q(.021f,.58f),Q(.129f,.531f),Q(.29f,.511f),Q(.41f,.534f),Q(.522f,.581f),
                Q(.608f,.632f),Q(.694f,.657f),Q(.79f,.68f),Q(.914f,.756f)};
            float[] radii={.054f,.107f,.129f,.156f,.198f,.23f,.256f,.267f,.253f,.235f,.19f,.142f,.11f,.093f};
            for(int i=0;i<spine.Length;i++){
                V t=(spine[Mathf.Min(i+1,spine.Length-1)]-spine[Mathf.Max(0,i-1)]).normalized;
                V b=V.Cross(t,across).normalized;
                int start=pts.Count;
                for(int j=0;j<14;j++){
                    float a=j*tau/14;V normal=across*Mathf.Cos(a)+b*Mathf.Sin(a);
                    Pt(spine[i]+normal*size*radii[i],normal,c,k);
                    if(i==0)continue;
                    int r=start+j,s=start+(j+1)%14;
                    Tri(r-14,s-14,r);Tri(s-14,s,r);
                }
            }
            const int high=0x96815b,age=0x324d45,deep=0x1f2c25;
            // Chase the fins as curved fans with raised ribs. No straight triangle tips.
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<8;i++){
                    float f=i/7f;
                    V fan(float t){
                        float curl=Mathf.Sin(t*3.14159f);
                        return Q(.292f-.423f*t+(.229f*f-.05f)*t,.567f-.092f*curl+t*(.087f-.338f*f),
                            s*(.202f+t*(.221f-.095f*f)+.03f*curl));
                    }
                    for(int j=0;j<5;j++)
                        Tube(fan(j*.2f),fan((j+1)*.2f),size*(.041f-.003f*j),i==0?high:i%2==0?age:c,k,7,size*(.038f-.003f*j),j==4);
                }
                for(int j=0;j<5;j++){
                    float f=j/4f;
                    V a=Q(-.134f,1.424f,.013f*s), b=Q(-.26f+.228f*f,1.6f,.187f*s);
                    Tube(a,b,.051f*size,c,k,9,.073f*size);
                    Tube(b,Q(-.46f+.55f*f,1.86f-.173f*f,.32f*s),.073f*size,c,k,8,.023f*size,true);
                }
                V eye=Q(.527f,.682f,.206f*s);
                Pod(eye,.073f*size,.069f*size,.069f*size,age,k,13);
                Pod(eye+across*(.046f*s*size),.041f*size,.041f*size,.033f*size,high,k,13);
                Pod(eye+across*(.065f*s*size),.029f*size,.032f*size,.024f*size,deep,rail,12);
                for(int j=0;j<8;j++){
                    float a=j*.32f-.23f;
                    V brow(float t)=>Q(.514f+.136f*Mathf.Cos(t),.666f+.11f*Mathf.Sin(t),
                        s*(.201f-.069f*Mathf.Cos(t)-.017f*Mathf.Sin(t)));
                    Tube(brow(a),brow(a+.32f),size*.022f,c,k,6);
                }
                // Fluted gill covers and a short scroll under the snout.
                for(int j=0;j<3;j++){
                    float z=.314f+j*.042f;
                    Tube(Q(z,.712f,s*.182f),Q(z-.072f,.569f,s*.262f),size*.016f,age,k,7,.021f*size);
                    Tube(Q(z-.072f,.569f,s*.262f),Q(z+.028f,.412f,s*.237f),size*.021f,c,k,7,.011f*size);
                }
                Tube(Q(.579f,.587f,s*.199f),Q(.753f,.648f,s*.119f),size*.016f,deep,k,7);
                Tube(Q(.753f,.648f,s*.119f),Q(.909f,.733f,s*.097f),size*.014f,deep,k,7);
            }
            for(int i=0;i<11;i++){
                float t=i/10f;
                V a=Q(-.151f+.564f*t,.793f);
                V b=a+size*new V(0,.197f-.088f*t,0)-outwards*(.084f*size);
                Tube(a,b,.047f*size,i%2==0?age:c,k,9,.024f*size,true);
                Tube(b,b-outwards*.088f*size+V.up*.021f*size,.026f*size,c,k,7,.006f*size,true);
            }
            V mouth=spine[spine.Length-1],dir=(outwards*.538f+V.up*.843f).normalized;
            V lip=mouth+dir*.049f*size;
            Tube(mouth-.057f*size*dir,lip,size*.117f,c,k,20,size*.129f,true);
            Tube(lip,lip+.006f*size*dir,size*.094f,0x171d1e,rail,22,-1,true);
            Loop(lip,across*.104f*size,V.Cross(dir,across)*.104f*size,.019f*size,high,22);
            return lip+dir*.007f*size;
        }
        static void Font(V p,float s){
            var water=new FountainWater();
            Disc(p,6.21f*s,.31f*s,sand,stone,80);p+=V.up*(.199f*s);
            Disc(p,5.88f*s,.218f*s,pale,stone,80);
            Disc(p+V.up*.321f*s,5.43f*s,.511f*s,sand,stone,80);
            Disc(p+V.up*.599f*s,5.58f*s,.2f*s,pale,stone,80);
            // Give the pool a raised coping with a real inner face above the water line.
            Disc(p+V.up*.709f*s,5.244f*s,.064f*s,0x477779,pool,112);
            for(int i=0;i<96;i++){
                V a=Polar(i*tau/96),b=Polar((i+1)*tau/96);
                V EdgeAt(V d,float radius,float height)=>p+(d*radius+V.up*height)*s;
                int colour=(i/4)%3==0?0xe9cc9a:0xe2c291;
                Quad(EdgeAt(a,5.208f,.68f),EdgeAt(b,5.208f,.68f),EdgeAt(b,5.208f,.826f),EdgeAt(a,5.208f,.826f),sand,stone);
                Quad(EdgeAt(a,5.208f,.826f),EdgeAt(b,5.208f,.826f),EdgeAt(b,5.544f,.826f),EdgeAt(a,5.544f,.826f),colour,stone);
                Quad(EdgeAt(a,5.544f,.826f),EdgeAt(b,5.544f,.826f),EdgeAt(b,5.576f,.68f),EdgeAt(a,5.576f,.68f),ivoryStone,stone);
            }
            Loop(p+V.up*.811f*s,V.right*5.54f*s,V.forward*5.54f*s,.041f*s,pale,96);
            Loop(p+V.up*.382f*s,V.right*5.427f*s,V.forward*5.427f*s,.054f*s,ivoryStone,96);
            Turn(p,ivoryStone,s,32,1.49f,.69f,1.41f,.99f,.94f,1.26f,.759f,2.38f,1.17f,2.56f,1.828f,2.87f,1.96f,3.14f,2.145f,3.245f,2.157f,3.414f);
            Disc(p+V.up*s*3.43f,2.148f*s,.046f*s,0x507b78,pool,64);
            Turn(p,sand,s,64,1.306f,.995f,1.477f,1.059f,1.377f,1.174f,1.029f,1.274f);
            for(int k=0;k<24;k++){
                V d=Polar(k*tau/24);
                V bottom=p+(V.up*2.46f+d*.912f)*s,top=p+(V.up*3.135f+d*1.887f)*s;
                Tube(bottom,top,.069f*s,ivoryStone,stone,8,.173f*s);
                Pod(top,.171f*s,.158f*s,.175f*s,pale,stone,9);
            }
            for(int i=0;i<3;i++){
                float y=i==0?3.284f:i==1?2.409f:5.158f;
                float radius=i==0?2.145f:i==1?.843f:1.134f;
                Loop(p+V.up*y*s,V.right*radius*s,V.forward*radius*s,.062f*s,ivoryStone,72);
            }
            Turn(p,pale,s,32,.739f,3.43f,.36f,3.84f,.53f,4.43f,.27f,4.82f,1.11f,5.04f,1.186f,5.274f);
            Disc(p+V.up*5.281f*s,1.138f*s,.034f*s,0x7c9c98,pool,48);
            Tube(p+V.up*5.264f*s,p+V.up*5.532f*s,.286f*s,0x83623a,bronze,24,.132f*s,true);
            // Separate overflows from the mouths. Each falls in a gap between sculptures.
            for(int i=0;i<10;i++){
                V d=Polar(tau*(i+.5f)/10);
                float length=i%2==0?3.53f:3.18f;
                water.Spill(p,d,2.148f,3.453f,.741f,length,i%2==0?.566f:.384f,s);
                water.Spill(p,Polar(tau*i/10),1.176f,5.296f,3.453f,1.833f,.289f,s);
                if(i%2!=0)continue;
                d=Polar(tau*i/10);
                V a=Dolphin(p+(V.up*.72f+d*1.342f)*s,d,1.44f*s,0x48746b,bronze);
                water.Spout(a,p+(V.up*.741f+d*4.821f)*s,.897f*s,.043f*s,s*.736f);
            }
            water.Plume(p,s);
            water.Apply("FO   Cascata",new Bounds(p+V.up*4*s,new V(13,10,13)*s));
        }
        static void Shell(V p,float radius,int c){
            for(int j=0;j<17;j++){
                float t=(j-8)*.159f;
                V a=new V(Mathf.Sin(t),Mathf.Cos(t),.134f*Mathf.Cos(3*t));
                Tube(p,p+a*radius,.016f*radius,c,stone,8,.103f*radius,true);
                Pod(p+a*radius,.104f*radius,.116f*radius,.101f*radius,c,stone,8);
            }
        }
        static void Niche(){
            Begin("FO   Dolphin at the bend",-3.6f,G(3.86f),3.86f,90);
            B(0,1.89f,-.28f,3.719f,4.95f,.63f,ivoryStone,stone);
            B(0,1.569f,.068f,2.485f,2.93f,.124f,0x816e50,stone);
            ArchFace(0,3.031f,.151f,1.239f,0x816e50,stone);
            Archivolt(0,3.03f,.212f,1.32f,.193f,pale);
            for(int s=-1;s<=1;s+=2){
                B(s*1.311f,1.33f,.228f,.214f,3.42f,.317f,pale,stone);
                B(s*1.32f,3.063f,.254f,.44f,.209f,.392f,ivoryStone,stone);
            }
            Shell(new V(0,2.419f,.166f),1.283f,ivoryStone);
            B(0,.314f,.544f,2.53f,.714f,1.245f,sand,stone);
            B(0,.724f,.557f,2.69f,.155f,1.36f,ivoryStone,stone);
            B(0,.806f,.609f,2.408f,.026f,1.007f,0x477f78,pool);
            var water=new FountainWater();
            for(int s=-1;s<=1;s+=2){
                V d=new V(s*.871f,0,.491f);
                V a=Dolphin(new V(.35f*s,1.097f,.333f),d,.803f,0x518273,bronze);
                Scroll(new V(.463f*s,1.376f,.375f),.347f,s,0xb19b75);
                water.Spout(a,new V(1.071f*s,.819f,.932f),.024f,.018f,.212f);
                GlazePot(new V(1.684f*s,.122f*s,.739f),.956f,0x9f5032,true);
            }
            water.Apply("FO   Acqua alla nicchia",new Bounds(new V(0,1.42f,.71f),new V(3,2,2)));
            Hit(0,.46f,.589f,2.65f,1.29f,1.29f);
            Finish();
        }
    }
}
