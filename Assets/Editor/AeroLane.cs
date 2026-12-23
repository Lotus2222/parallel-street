using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Aero
    {
        const int white=0xe9f5ef,pearl=0xd3e8ef,ink=0x134663,sky=0x0a9ad8,deep=0x0960b9,lime=0x89ce19,teal=0x12bead,steel=0xa0c2d3;
        const int ceramic=70,stucco=90,pane=91,gloss=92,mosaic=93,tileWall=94,lawn=95,water=96,daisy=97,button=98,
            tank=99,lit=100,timber=101,grassBlade=102,scales=103,office=105,acrylic=110,drop=111,spark=113;
        static Material dry,dew;
        static void Panel(float x,float y,float z,float w,float h,float d,float r,int c,int k=ceramic,float b=.044f)
            =>Orbital.Panel(x,y,z,w,h,d,r,c,k,b);
        static Brook motion;
        public static void Create(Transform root){
            Random.InitState(200205);
            dry=mat;dew=Surface("Dew");
            motion=root.gameObject.AddComponent<Brook>();
            Folder("71   Clear morning",root);
            Entry();
            Study();
            Apartment(-1,-14.5f,-1.3f,0);
            Apartment(1,-14.5f,-1.3f,1);
            Apartment(1,10.9f,22.7f,2);
            Apartment(-1,10.2f,21.4f,3);
            Apartment(1,22.7f,34.26f,4);
            Apartment(-1,32.82f,43.27f,5);
            Apartment(1,34.26f,41.461f,6);
            Spring();
            BackGate();
            Folder("72   Rain gardens",root);
            Verge(-1,43.27f);Verge(1,41.461f);
            Gardens();
            Promenade();
            Folder("73   Screensaver",root);
            Aquarium();
            Folder("74   Open water",root);
            Valley();
            Shore();
            Castle();
            Folder("75   Air and water",root);
            Air();
            motion.SetTime(0);
            mat=dry;
        }
        static void Lot(string label,int s,float x,float z,bool clear=false){
            mat=clear?dew:dry;
            Begin("AQ "+label,x*s,G(z),z,-90*s);
        }
        static void Transparent(string label,V p,float angle=0){
            mat=dew;Begin("AQ "+label,p.x,p.y,p.z,angle);
        }
        static void Done(bool shadow=true){
            Finish(shadow&&mat!=dew);
            mat=dry;
        }
        static void Gleam(V p,float r){
            int n=pts.Count;
            int hue=Random.Range(0,255)<<16;
            Pt(p,new V(-1,1,1),hue,spark,r);Pt(p,new V(-1,-1,1),hue,spark,r);
            Pt(p,new V(1,-1,1),hue,spark,r);Pt(p,new V(1,1,1),hue,spark,r);
            Tri(n,n+1,n+2);Tri(n,n+2,n+3);
        }
        static void Bubble(V p,float r,bool bright=true){
            Pod(p,r,r,r,0x40d7fd,drop,r>.26f?36:20);
            if(bright)Gleam(p+new V(-.49f,.67f,-.565f)*r,r*.657f);
        }
        // Concave edges of the porch canopy meet the two short steel stays.
        static void Shell(float x,float y,float z,float w,float d,float arch,int colour,bool glaze){
            V A(int i,float v){
                float t=i/12f;
                return new V(x+t*w*.5f,y+arch*(1-t*t)-.079f*v,z+v*(d-.158f*t*t));
            }
            for(int j=-12;j<12;j++){
                if(glaze)Quad(A(j,0),A(j,1),A(j+1,1),A(j+1,0),colour,acrylic);
                else{
                    for(int k=0;k<2;k++)Tube(A(j,k),A(j+1,k),.044f,k==1?white:steel,k==1?ceramic:metal,8);
                    if(j%6==0)Tube(A(j,0),A(j,1),.034f,steel,metal,8);
                }
            }
            if(!glaze)Tube(A(12,0),A(12,1),.034f,steel,metal,8);
        }
        static void LeafMark(V p,float size,int colour){
            for(int s=-1;s<=1;s+=2){
                V tip=p+new V(s*.873f,s==1?.658f:1.283f,.009f)*size;
                V w=new V(-.24f,.25f*s,0)*size;
                V last=p;
                for(int j=0;j<12;j++){
                    float t=(j+1)/12f;
                    V a=V.Lerp(p,tip,t),b=V.Lerp(p,tip,j/12f);
                    V l=Mathf.Sin(t*Mathf.PI)*w,m=Mathf.Sin(j/12f*Mathf.PI)*w;
                    Quad(a-l,a+l,b+m,b-m,colour,lit);
                    last=a;
                }
            }
        }
        static void Entry(){
            Lot("14",1,3.85f,4.8f);
            B(0,1.041f,-3.494f,12.2f,4.48f,6.98f,white,stucco);
            B(-1.242f,1.235f,.021f,4.565f,3.692f,.125f,0x85cdda,mosaic);
            B(2.049f,1.442f,-.036f,2.346f,3.378f,.337f,0x449ed0,tileWall);
            B(-1.151f,.017f,.106f,4.224f,.284f,.091f,pearl);
            // Frosted blue door, wired intercom and the backlit number.
            Panel(2.064f,1.297f,.186f,1.887f,2.897f,.211f,.156f,white);
            Panel(2.064f,1.282f,.287f,1.682f,2.619f,.079f,.108f,ink);
            Panel(2.064f,1.287f,.347f,1.619f,2.547f,.083f,.107f,deep);
            for(int j=0;j<3;j++){
                Panel(2.233f,1.265f+j*.425f,.397f,.958f,.332f,.038f,.078f,pearl);
                Panel(2.233f,1.265f+j*.425f,.419f,.865f,.268f,.022f,.057f,0x1391ce,pane);
            }
            Tube(new V(1.466f,.85f,.529f),new V(1.466f,1.51f,.529f),.034f,steel,metal,12,-1,true);
            for(int i=0;i<2;i++)B(1.466f,.928f+i*.494f,.456f,.069f,.056f,.158f,steel,metal);
            Tray(2.074f,-.107f,.438f,2.326f,.221f,1.285f,.231f,pearl,tileWall);
            Tray(2.074f,-.297f,.452f,2.572f,.216f,1.411f,.129f,white,tileWall);
            Hit(2.074f,.72f,.493f,2.282f,2.672f,1.146f);
            B(.511f,1.44f,.133f,.887f,3.272f,.184f,white,stucco);
            Panel(.494f,1.576f,.265f,.741f,.584f,.126f,.216f,steel,metal);
            Panel(.494f,1.576f,.346f,.684f,.527f,.094f,.189f,deep,gloss);
            void Digit(float a,float b,float c,float d)=>Edge(new V(.492f-a,1.578f+b,.407f),new V(.492f-c,1.578f+d,.407f),.029f,0xfcffff,lit);
            Digit(-.203f,.064f,-.129f,.137f);Digit(-.137f,.139f,-.137f,-.143f);
            Digit(.118f,.149f,-.029f,-.051f);Digit(-.033f,-.049f,.193f,-.049f);Digit(.119f,.149f,.119f,-.138f);
            Panel(.501f,1.051f,.286f,.293f,.413f,.151f,.107f,white);
            for(int i=0;i<5;i++)B(.5f,1.071f+i*.031f,.371f,.177f,.012f,.02f,ink);
            Pod(new V(.497f,.972f,.377f),.069f,.047f,.044f,lime,button);
            B(-1.9f,2.411f,.093f,2.185f,.685f,.134f,pearl);
            for(int i=0;i<7;i++)B(-2.786f+i*.291f,2.411f,.174f,.266f,.535f,.095f,0x3397b4,pane);
            Window(4.526f,1.363f,.028f,2.475f,1.857f,2,true);
            Window(-4.676f,1.682f,.017f,2.336f,1.706f,3,false);
            Shell(1.52f,2.766f,.251f,3.694f,1.569f,.281f,sky,false);
            for(int s=-1;s<=1;s+=2)Tube(new V(1.52f+s*1.726f,2.16f,.151f),new V(1.52f+s*1.726f,2.737f,1.527f),.029f,steel,metal);
            WallGarden(-4.656f,.372f,.482f,2.383f,0x9bcafe);
            Upper(12.2f,3.143f,1,0);
            Done();
            Lot("14 blue awning",1,3.85f,4.8f,true);
            Shell(1.52f,2.766f,.251f,3.694f,1.569f,.281f,0x27c9fc,true);
            Done();
        }
        static void Study(){
            Lot("garden window",-1,4.08f,4.45f);
            B(0,1.21f,-4.38f,11.5f,4.852f,7.164f,white,stucco);
            B(-3.845f,1.216f,-.48f,3.809f,4.479f,1.048f,white,stucco);
            B(4.421f,1.216f,-.48f,2.647f,4.479f,1.048f,white,stucco);
            B(.555f,1.635f,-.727f,5.096f,3.43f,.189f,0x66bec6,mosaic);
            Window(.589f,1.901f,-.571f,4.639f,2.358f,4,false);
            Window(4.124f,1.948f,.052f,2.432f,2.047f,2,true);
            Door(-3.837f,.037f,.109f,teal,2);
            Tray(.18f,.664f,.529f,4.933f,.169f,2.453f,.204f,white);
            B(.197f,-.147f,.428f,4.797f,1.477f,2.227f,0x92bac0,tileWall);
            Hit(.198f,.416f,.846f,4.83f,1.32f,1.792f);
            Hit(.525f,1.44f,1.123f,2.414f,1.855f,1.289f);
            for(int j=0;j<4;j++)B(.161f,.171f+j*.081f,1.567f,4.73f,.034f,.029f,steel);
            Tray(.149f,3.343f,-1.127f,11.56f,.339f,5.629f,.441f,white);
            Tray(.149f,3.148f,.796f,5.47f,.091f,1.464f,.328f,teal);
            for(int j=-1;j<=1;j+=2)Tube(new V(.093f+j*2.505f,-.32f,.984f),new V(.093f+j*2.505f,3.35f,.984f),.065f,steel,metal);
            Ivy(new V(.277f,3.175f,1.503f),4.967f,.915f);
            Pot(new V(2.149f,.761f,.829f),.718f,white,true);
            Pot(new V(-1.62f,.761f,.634f),.827f,sky,false);
            Upper(11.5f,3.417f,1,1);
            Done();
        }
    }
}
