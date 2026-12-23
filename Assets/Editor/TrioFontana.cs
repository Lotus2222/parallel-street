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
        static void ArcJet(V a,V b,float rise,float width){
            V last=a;int n=19;
            for(int i=1;i<=n;i++){
                float t=i/(float)n;
                V q=V.Lerp(a,b,t)+V.up*rise*4*t*(1-t);
                Tube(last,q,width*(1-.28f*t),0xa5dfdf,splash,7);
                if(i>n/2)Pod(q+Random.insideUnitSphere*width*1.56f,width*.43f,width*1.28f,width*.43f,0xe1ffff,splash,6);
                last=q;
            }
            for(int i=0;i<9;i++)Pod(b+Random.insideUnitSphere*width*3.14f,width*.896f,width*R(.23f,2.55f),width*.838f,0xdbfbf4,splash,6);
        }
        // Carved leaping fish. A sweep around the bent spine keeps the head, fins
        // and bifurcated tail in the same plane as their individual water arcs.
        static V Dolphin(V p,V outwards,float size,int c,int k){
            V across=V.Cross(V.up,outwards);
            V Q(float u,float h,float w=0)=>p+size*(u*outwards+h*V.up+w*across);
            V[] spine={Q(-.12f,1.48f),Q(-.24f,1.28f),Q(-.28f,.992f),Q(-.125f,.692f),Q(.129f,.531f),Q(.41f,.503f),Q(.608f,.632f),Q(.79f,.68f),Q(.914f,.756f)};
            float[] radii={.054f,.107f,.129f,.197f,.255f,.24f,.181f,.106f,.086f};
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
            for(int s=-1;s<=1;s+=2){
                Face(Q(-.12f,1.46f),Q(-.48f,1.82f,.35f*s),Q(.14f,1.58f,s*.27f),c,k);
                Face(Q(.13f,.614f,s*.164f),Q(-.31f,.584f,s*.498f),Q(.29f,.32f,s*.182f),c,k);
                Tube(Q(.13f,.614f,s*.164f),Q(-.31f,.584f,s*.498f),size*.046f,c,k,7,.012f*size);
                Pod(Q(.56f,.696f,s*.175f),.074f*size,.069f*size,.074f*size,c,k,11);
                Pod(Q(.56f,.701f,s*.216f),.038f*size,.038f*size,.038f*size,wrought,rail,11);
                for(int j=0;j<6;j++){
                    V a=Q(.042f*j-.074f,.696f+s*.024f,.121f*s);
                    Tube(a,a+V.up*(.29f-j*.025f)*size,.042f*size,c,k,6,.011f*size);
                }
            }
            V mouth=spine[8];Tube(spine[7],mouth,.107f*size,c,k,12,.121f*size,true);
            return mouth;
        }
        static void Font(V p,float s){
            Disc(p,6.21f*s,.31f*s,sand,stone,80);p+=V.up*(.199f*s);
            Disc(p,5.88f*s,.218f*s,pale,stone,80);
            Disc(p+V.up*.321f*s,5.43f*s,.511f*s,sand,stone,80);
            Disc(p+V.up*.599f*s,5.58f*s,.2f*s,pale,stone,80);
            Disc(p+V.up*.709f*s,5.24f*s,.064f*s,0x4a9d96,pool,80);
            Turn(p,ivoryStone,s,32,1.49f,.69f,1.41f,.99f,.94f,1.26f,.759f,2.38f,1.17f,2.56f,1.828f,2.87f,1.96f,3.14f,2.145f,3.245f,2.157f,3.414f);
            Disc(p+V.up*s*3.43f,2.03f*s,.046f*s,0x56a698,pool,52);
            Turn(p,pale,s,32,.739f,3.43f,.36f,3.84f,.53f,4.43f,.27f,4.82f,1.11f,5.04f,1.186f,5.274f);
            for(int i=0;i<10;i++){
                V d=Polar(tau*i/10);
                ArcJet(p+(V.up*3.365f+d*2.12f)*s,p+(V.up*.74f+d*3.63f)*s,.29f*s,.043f*s);
                ArcJet(p+(V.up*5.27f+d*1.15f)*s,p+(V.up*3.45f+d*1.8f)*s,.083f*s,.038f*s);
                if(i%2==0){
                    V a=Dolphin(p+(V.up*.72f+d*1.342f)*s,d,1.44f*s,0x48746b,bronze);
                    ArcJet(a,p+(V.up*.74f+d*4.94f)*s,1.374f*s,.056f*s);
                }
            }
            for(int j=0;j<6;j++)ArcJet(p+V.up*5.26f*s,p+(V.up*5.275f+Polar(tau*j/6)*.83f)*s,1.29f*s,s*.044f);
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
            B(0,.806f,.609f,2.408f,.026f,1.007f,0x55a59c,pool);
            for(int s=-1;s<=1;s+=2){
                V d=new V(s*.871f,0,.491f);
                V a=Dolphin(new V(.35f*s,1.097f,.333f),d,.803f,0x518273,bronze);
                Scroll(new V(.463f*s,1.376f,.375f),.347f,s,0xb19b75);
                ArcJet(a,new V(1.071f*s,.833f,1.014f),.114f,.022f);
                GlazePot(new V(1.684f*s,.122f*s,.739f),.956f,0x9f5032,true);
            }
            Hit(0,.46f,.589f,2.65f,1.29f,1.29f);
            Finish();
        }
    }
}
