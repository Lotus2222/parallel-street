using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static partial class Orbital
    {
        internal static void Palm(float x,float z,float h,float lean,int id,float terrain=100){
            bool close=terrain>50;
            Begin("OR wind palm "+id,x,close?G(z):terrain,z);
            V Foot(float t)=>new V(lean*t*t,h*t,.253f*Mathf.Sin(t*4.32f));
            float r=R(.129f,.186f);
            for(int j=0;j<17;j++){
                float t=j/17f;
                V a=Foot(t),b=Foot(t+.061f);
                Tube(a-V.up*(j==0?.134f:.031f),b,r*(1.26f-t*.425f),0x85603c,0,10,r*(1.03f-t*.382f));
                Tube(b-V.up*.039f,b+V.up*.004f,r*(1.018f-t*.39f),0x503e26,0,10);
            }
            V head=Foot(1);
            int count=close?21:15;
            for(int i=0;i<count;i++){
                float t=(i+.5f)/count;
                float angle=i*2.3996f+id*.973f;
                V dir=new V(Mathf.Cos(angle),0,Mathf.Sin(angle)),side=V.Cross(dir,V.up);
                float length=R(2.05f,2.998f)*(1-t*.53f),rise=-1.617f+3.738f*t+R(-.282f,.17f);
                float curve=R(.574f,.887f);
                V Rib(float f)=>head+dir*(length*f)+V.up*(rise*f+4*f*(1-f)*curve);
                int density=close?28:17;
                int col=Tone(Pick(0x276638,0x467f32,0x678a36,0x438357),.71f+.39f*t);
                for(int j=0;j<density;j++){
                    float f=(float)j/density;
                    V a=Rib(f),b=Rib((j+1f)/density);
                    if(j%4==0)Tube(a,Rib(Mathf.Min(1,f+4f/density)),.026f*(1-.75f*f),0x777932,0,4);
                    for(int s=-1;s<=1;s+=2){
                        float width=Mathf.Sin(f*2.91f+.233f)*R(.371f,.633f);
                        V v=width*(s*side+dir*.395f-V.up*R(.446f,1.154f));
                        V mid=a+v*.627f+V.up*width*.136f;
                        V n=(V.up+dir*.27f+side*s*.624f).normalized;
                        Quad(a,mid,a+v,b,Tone(col,R(.857f,1.108f)),leaf,n,.739f);
                    }
                }
            }
            if(close&&id!=4){
                Hit(0,1,0,.432f,2.562f,.436f);
                V slope=new V(0,-.0231f,.321f);
                Loop(V.up*.028f,V.right*.321f,slope,.029f,ink,24);
                for(int j=0;j<24;j++){
                    V Rad(int i)=>V.right*(.321f*Mathf.Cos(i*Mathf.PI/12))+slope*Mathf.Sin(i*Mathf.PI/12);
                    Face(V.up*.019f,V.up*.019f+Rad(j),V.up*.019f+Rad(j+1),0x5e482f,0);
                    Edge(V.up*.024f+.58f*Rad(j),V.up*.024f+Rad(j),.013f,ink);
                }
            }else if(!close){
                Tube(V.down*.115f,V.up*.123f,.781f,ivory,gel,16,.677f,true);
                Tube(V.up*.12f,V.up*.144f,.565f,0x6a482c,0,16,-1,true);
            }
            Finish();
        }
        static void IndigoTree(V foot,float h,int col){
            Tube(foot-V.up*.343f,foot+V.up*h*.817f,.219f,0x654927,0,8,.132f);
            for(int i=0;i<7;i++){
                float a=i*2.4f;
                V p=foot+new V(Mathf.Sin(a)*.226f,.764f+R(-.166f,.146f),Mathf.Cos(a)*.221f)*h;
                Tube(foot+V.up*.494f*h,p,.098f,0x72573b,0,7,.064f);
                float r=R(.201f,.297f)*h;
                Pod(p,r*.624f,r*.524f,r*.662f,Tone(col,.688f),grass,9);
                Bush(p,new V(r*.91f,r*.707f,r*.897f),Tone(col,R(.866f,1.132f)),356,2.182f);
            }
        }
        static void Parkway(){
            Random.InitState(92971);
            Begin("OR terraced walks");
            B(0,-13.314f,103,269,1.727f,106,0x669057,grass);
            B(0,-8.605f,52.093f,66.23f,9.706f,.409f,pearl,terrazzo);
            // Offset planters beside a broad public stair continue the slope below the rail.
            for(int level=0;level<4;level++){
                float y=-3.786f-level*2.138f,z=52.22f+level*3.687f;
                for(int j=0;j<12;j++){
                    float t=y-(j+1)*.1782f;
                    B(4.816f,t-.468f,z+.135f+j*.272f,4.02f,.937f,.276f,0xc1b18b,paving);
                }
                B(4.816f,y-2.387f,z+3.471f,4.014f,.53f,.437f,pearl,paving);
                for(int s=-1;s<=1;s+=2){
                    V a=new V(4.817f+s*1.841f,y+.763f,z+.072f),b=a+new V(0,-2.137f,3.27f);
                    Edge(a,b,.062f,sea);Edge(b,b+V.forward*.464f,.062f,sea);
                    for(int n=0;n<3;n++){
                        V p=V.Lerp(a,b,.5f*n);
                        Edge(p,p-V.up*1.04f,.037f,ink);
                    }
                    float x=s==-1?-16.16f:25.771f;
                    float toe=y-1.469f;
                    Tray(x,toe-1.63f,z+1.868f,37.962f,3.162f,3.766f,.431f,ivory,terrazzo);
                    Tray(x,toe-.059f,z+1.868f,37.616f,.126f,3.422f,.368f,0x678b41,grass);
                    for(int j=0;j<44;j++){
                        V p=new V(x+R(-18.493f,18.493f),toe+.117f,z+R(.55f,3.159f));
                        Bush(p,new V(.854f,.689f,.894f),Pick(0x518337,0x758f29,0x356435,0x7c982c),61,1.163f);
                        if(j%5==0)Bush(p+V.up*.441f,new V(.849f,.268f,.687f),Pick(0xcf4c24,0xd6533f,0xe8a22e),41,.743f);
                    }
                }
            }
            // Continuous shallow bends rather than paths ending at the edge of the view.
            float Line(float x)=>72.8f+4.13f*Mathf.Sin(x*.113f+.35f);
            for(int j=-100;j<100;j++){
                V Pt(int x,float h)=>new V(x,-12.362f,Line(x)+h);
                Quad(Pt(j,-2.16f),Pt(j,2.16f),Pt(j+1,2.16f),Pt(j+1,-2.16f),0xdfc697,paving);
                for(int s=-1;s<=1;s+=2)Edge(Pt(j,2.161f*s),Pt(j+1,2.161f*s),.14f,ivory,gel);
            }
            Tray(4.891f,-12.496f,70.728f,4.192f,.322f,11.216f,1.069f,0xdac8a4,paving);
            Tray(0,-12.374f,99.21f,166,.202f,25.3f,6.781f,0xd7b991,paving);
            // A recessed public garden with benches, clipped turf and flower beds.
            for(int j=-4;j<=4;j++){
                float x=j*9.6f;
                if(j!=0){
                    V p=new V(x,-12.288f,Line(x)-3.97f);
                    Tray(p.x,p.y+.169f,p.z,5.481f,.454f,2.048f,1.02f,ivory);
                    Tray(p.x,p.y+.395f,p.z,4.961f,.116f,1.52f,.722f,0x638b38,grass);
                    for(int i=-4;i<=4;i++)Bush(p+new V(i*.491f,.713f,0),new V(.587f,.454f,.541f),Pick(0x41863c,0x667f2c,0x669527),51,1.3f);
                }
                V seat=new V(x,-12.364f,Line(x)+1.572f);
                for(int i=-1;i<=1;i+=2)B(x+.972f*i,seat.y+.278f,seat.z,.19f,.564f,.412f,sea,gel);
                Tray(x,seat.y+.516f,seat.z,2.639f,.153f,.562f,.247f,j%3==0?cherry:ivory);
                Panel(x,seat.y+.891f,seat.z+.218f,2.562f,.468f,.138f,.211f,j%3==0?cherry:ivory);
            }
            for(int j=-6;j<=6;j++){
                float x=8.693f*j+3.1f;
                V baseP=new V(x,-12.471f,Line(x)+2.733f);
                Tube(baseP,baseP+V.up*3.11f,.078f,ink,gel,9,.053f);
                Pod(baseP+V.up*3.29f,.381f,.37f,.387f,0xffde9d,opal,12);
            }
            for(int j=-7;j<=7;j++){
                if(j==0||j==1||j==-1)continue;
                float x=j*5.933f;
                IndigoTree(new V(x,-12.476f,Line(x)+(j%2==0?5.074f:-5.181f)),R(4.2f,6.61f),Pick(0x408359,0x658731,0x4c8b54));
            }
            Finish();
            Palm(-6.81f,65.4f,6.17f,1.214f,5,-11.669f);
            Palm(11.21f,69.55f,8.839f,-1.12f,6,-12.45f);
            Palm(14.342f,64.8f,7.81f,-.723f,7,-11.669f);
            Palm(-16.58f,72.71f,8.47f,1.45f,8,-12.45f);
            Mobile();
        }
        internal static void Mobile(){
            Begin("OR orbital mobile");
            V centre=new V(-2.136f,-9.754f,78.884f);
            Tube(centre-V.up*2.731f,centre,.354f,ivory,gel,20,.149f);
            Tube(centre-V.up*2.732f,centre-V.up*2.291f,2.661f,ivory,gel,44,2.251f,true);
            Pod(centre,.838f,.838f,.838f,cherry);
            V a1=new V(2.26f,1.157f,0),b1=new V(-.461f,.714f,2.14f);
            Loop(centre,a1,b1,.103f,mango,52);
            Loop(centre,new V(2.092f,-1.478f,0),new V(.316f,.467f,2.434f),.07f,sea,52);
            Pod(centre+a1,.326f,.326f,.326f,mango);
            Pod(centre-b1,.287f,.287f,.287f,blue);
            Finish();
        }
    }
}
