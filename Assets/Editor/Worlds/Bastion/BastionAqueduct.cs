using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Return line, elevated pressure vessels and a single working tap.
            static void PressureTower(V basePoint,float r,float h,int c,int bands){
                V mid=basePoint+Y*h;
                Tube(basePoint-Y*.532f,basePoint,r*.497f,iron,steel,25,r,true);
                Tube(basePoint,mid,r,c,enamel,31,-1,true);
                for(int j=0;j<=bands;j++){
                    V p=basePoint+Y*(h*j/bands);
                    int band=j==bands-1?0xb89667:j==1?rowan:0x473d36;
                    Tube(p-Y*.134f,p+Y*.134f,r+.069f,band,steel,30,-1,true);
                }
                for(int i=0;i<18;i++){
                    V a=Rad(tau79*i/18);
                    Beam(basePoint+a*r,mid+a*r,.064f,0x563c31);
                    if(i%2==0)Tube(mid+a*(r+.085f),mid+a*(r+.085f)+Y*1.031f,.045f,yolk,enamel);
                }
                Tube(mid+Y*.153f,mid+Y*.906f,r,iron,steel,25,r*.544f,true);
                Tube(mid+Y*.906f,mid+Y*1.231f,r*.567f,c,steel,23,-1,true);
                Ring(mid+Y*1.013f,X*(r+.072f),Z*(r+.072f),.047f,yolk,enamel,24);
                Ladder(basePoint+Z*(r+.312f),h+1.145f,.693f,iron);
                for(int i=0;i<h-1.15f;i+=2){
                    V f=basePoint+Z*(r+.421f)+Y*(1.875f+i);
                    Ring(f,X*.578f,Z*.49f,.043f,0x7f492f,steel,14);
                }
            }
            static void Aqueduct(){
                Lot("Fort - pump cathedral",-1,26.07f,5.412f);
                V red=new V(-3.477f,6.448f,-3.407f);
                Deck(red-Y*.219f,11.137f,6.01f,rust);
                PressureTower(red,2.849f,12.646f,0x90422f,6);
                PressureTower(red+X*4.886f-Z*2.412f,1.788f,9.691f,0x747472,4);
                PressureTower(red-X*4.273f+Y*1.126f-Z*.694f,1.437f,9.129f,0x36575c,5);
                V pipe=new V(-2.916f,1.29f,.371f);
                Pipe(pipe,pipe+Y*9.129f,.357f,iron);
                Bend(pipe+Y*9.129f+X*.716f,-X*.716f,Y*.716f,.352f,0xb27038);
                Pipe(pipe+Y*9.845f+X*.719f,pipe+Y*9.845f+X*2.914f,.353f,rust);
                Bend(pipe+Y*9.129f+X*2.912f,Y*.716f,X*.716f,.349f,rust);
                Pipe(pipe+Y*9.129f+X*3.628f,pipe+Y*6.276f+X*3.628f,.357f,ochre);
                for(int s=-1;s<=1;s+=2){
                    V a=red+X*4.062f*s+Z*2.892f;
                    Beam(a-Y*6.941f,a+Y*7.191f,.35f,iron);
                    Beam(a+Y*2.217f,a-X*2.316f*s+Y*6.911f,.246f,rust);
                    Beam(a-Y*4.322f,a-Z*4.87f,.273f,iron);
                    V b=red+X*2.458f*s+Z*2.458f;
                    Pipe(b,b+Y*10.342f,.164f,s==1?iron:ochre);
                    Bend(b+Y*10.341f-Z*.516f,Z*.516f,Y*.516f,.164f,rust);
                    Pipe(b+Y*10.857f-Z*.514f,b+Y*10.857f-Z*2.881f,.165f,iron);
                }
                Deck(red+Y*6.853f+Z*2.953f,9.749f,1.811f,rust);
                Fence(red+Y*6.946f+Z*3.812f-X*4.816f,red+Y*6.946f+Z*3.812f+X*4.826f,1.073f,ochre,9);
                Tower(red+Y*13.869f,4.786f,2.811f,china);
                for(int j=0;j<3;j++){
                    V a=new V(2.807f+j*.574f,.291f,.876f);
                    Barrel(a,j==0?jade:0xbe8053,.853f);
                    Can(a+Z*.413f+X*.238f,j==1?china:ochre);
                }
                V main=new V(2.731f,2.139f,.788f);
                Tube(main-Z*3.587f,main+Z*.261f,.686f,iron,steel,21,-1,true);
                Gear(main+Z*.361f,.927f,rust,21);
                WheelTap(main+Z*.61f,.562f);
                Drop(new V(0,5.699f,1.517f),.604f,linen);
                CageLamp(new V(1.684f,3.064f,1.807f),1.391f);
                Tube(new V(1.684f,3.064f,1.807f),new V(1.684f,3.823f,1.656f),.028f,iron);
                Finish();
            }
            static void LowerEnd(){
                Lot("Fort - radio and charts",1,26.892f,5.318f);
                V hub=new V(.08f,6.574f,-1.366f);
                Deck(hub-Y*.062f,6.811f,4.961f);
                CrowNest(hub,1.995f,4.598f,ochre);
                for(int i=-1;i<=1;i+=2){
                    V q=hub+X*3.147f*i+Z*1.92f;
                    Beam(q,q-X*1.74f*i-Z*.531f+Y*4.306f,.178f,rust);
                    Beam(q,q-Z*1.37f-Y*3.199f,.174f,iron);
                }
                V aerial=hub-X*2.898f+Y*2.647f+Z*1.772f;
                Tube(aerial-Y*2.711f,aerial,.118f,rust);
                // A parabolic reflector pointed up the cut.
                V u=(X*1.246f+Z*.871f).normalized,v=(Y*.91f+X*.23f-Z*.334f).normalized;
                V axis=V.Cross(u,v).normalized;
                V Dish(float a,float t)=>aerial+axis*.731f*t*t+(u*Cos(a)+v*Sin(a))*t*1.727f;
                for(int i=0;i<24;i++){
                    float l=i*tau79/24,r=(i+1)*tau79/24;
                    Face(aerial,Dish(l,.5f),Dish(r,.5f),0x9f957e,steel);
                    Quad(Dish(l,.5f),Dish(l,1),Dish(r,1),Dish(r,.5f),i%6==0?0x93422a:0xa5a28f,steel);
                    Tube(Dish(l,1),Dish(r,1),.063f,iron);
                    if(i%8==0)Beam(Dish(l,1),aerial+axis*1.69f,.049f);
                }
                Tube(aerial+axis*1.36f,aerial+axis*1.81f,.161f,coal,steel,12,.092f,true);
                Pipe(new V(3.962f,-.419f,1.09f),new V(3.962f,3.351f,1.09f),.193f,rust);
                RotorHub(new V(3.557f,1.79f,.389f),.638f,iron);
                Slab(new V(1.364f,.736f,.549f),3.298f,.143f,.959f,timber,plank);
                for(int j=0;j<3;j++){
                    V q=new V(.213f+j*1.207f,.036f,.569f);
                    Slab(q,.153f,1.481f,.616f,iron);
                    if(j!=2)Crate(q+Y*.778f,.996f,.517f,.652f);
                    else Can(q+Y*.769f,denim);
                }
                Finish();

                Lot("Fort - ropemaker",-1,37.92f,5.929f);
                V loft=new V(-1.147f,9.203f,-1.489f);
                Deck(loft,6.592f,4.641f);
                Slab(loft+Y*1.381f,5.996f,2.672f,3.976f,0x724128,plank);
                Glass(loft+Y*1.491f+Z*2.116f,4.74f,1.196f,6,tan);
                Blind(loft+Y*2.514f+Z*2.211f,5.841f,1.451f,jade);
                for(int s=-1;s<=1;s+=2){
                    Beam(loft+X*s*3.056f+Z*2.101f,loft+X*s*3.056f+Z*2.101f-Y*5.676f,.171f);
                    Chimney(loft+X*2.592f*s,5.686f+s*1.113f,.15f);
                    V q=new V(4.416f*s,s*.318f,.916f);
                    Pipe(q,q+Y*5.043f,.143f,rust);
                    Wire(q+Y*5.032f,loft+X*s*3.144f+Z*2.17f,1.785f,.047f);
                }
                V rack=new V(-1.474f,1.951f,1.177f);
                Beam(rack-X*1.931f,rack+X*1.946f,.122f,rust);
                for(int i=-2;i<=2;i++){
                    V q=rack+X*.753f*i;
                    Tube(q-Y*.032f,q+Z*.227f,.033f,iron);
                    for(int j=0;j<4;j++){
                        float h=.383f+.161f*Sin(i*i+1.9f);
                        Ring(q-Y*h+Z*j*.051f,X*.208f,Y*h,.03f,i%2==0?0x966641:soot,canvas,17);
                    }
                    if(Abs(i)==2)Beam(q,q-Y*2.21f,.121f);
                }
                Razor(new V(-3.71f,4.411f,1.798f),new V(3.62f,4.411f,1.798f),.207f,1);
                Finish();
                Lot("Fort - semaphore",1,37.92f,5.929f);
                Tank(new V(2.776f,6.538f,-2.39f),1.422f,4.721f,0x4b6a66);
                Tower(new V(-2.266f,8.68f,-1.361f),4.686f,2.687f,ochre);
                for(int s=-1;s<=1;s+=2){
                    V q=new V(4.175f*s,-.372f,.928f);
                    Beam(q,q+Y*4.83f,.19f,iron);
                    Beam(q+Y*3.081f,q+Y*4.196f-Z*1.312f,.166f,rust);
                    Barrel(q-X*s*.611f+Y*(.372f-.251f*s)+Z*.657f,s==1?rowan:denim);
                    Ring(q+Y*1.96f+Z*.27f,X*.344f,Y*.344f,.123f,soot,tyre,16);
                }
                ClothLine(new V(-4.11f,4.364f,1.221f),new V(4.191f,4.362f,1.049f),11,.41f,4);
                Finish();

                for(int s=-1;s<=1;s+=2){
                    Lot("Fort - outpost "+s,s,47.801f,7.17f);
                    if(s==1){
                        CrowNest(new V(-.97f,6.49f,-1.08f),1.818f,3.389f,redOx);
                        Ladder(new V(-3.294f,3.473f,.611f),3.442f);
                    }else{
                        PressureTower(new V(1.731f,6.481f,-1.888f),1.745f,3.144f,iron,3);
                        Chimney(new V(-2.316f,6.415f,-2.303f),4.24f,.293f);
                    }
                    V p=new V(s*1.073f,.084f,1.961f);
                    Crate(p,2.557f,1.186f,1.303f);
                    Crate(p+X*.413f+Y*1.191f,1.271f,.983f,.959f);
                    Barrel(p-X*1.695f+Y*.141f*s,s==-1?iron:yolk);
                    for(int j=0;j<3;j++)Can(p+X*(.018f+.511f*j)+Z*.911f,j==0?rust:jade);
                    Razor(new V(-3.657f,4.717f,1.219f),new V(2.388f,4.717f,1.219f),.207f,s+6);
                    Finish();
                }
            }
        }
    }
}
