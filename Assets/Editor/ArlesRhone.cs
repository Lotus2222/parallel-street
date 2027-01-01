using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Arles {
        const float rhoneLevel=-5.30f,quayLevel=-3.744f;
        const int riverInk=0x0b141c;
        static void Rhone(){
            Begin("AR The Rhone");
            V a=new V(-212,rhoneLevel,53.9f),b=new V(212,rhoneLevel,112f);
            Quad(a,new V(a.x,a.y,b.z),b,new V(b.x,a.y,a.z),0x215896,Water,Y);
            Finish(false);

            Begin("AR Stone embankment");
            Block(new V(0,quayLevel-1.15f,53),423,2.3f,2,0x355398,Trim);
            for(int j=-56;j<56;j++){
                float x=j+.5f;
                Block(new V(x,quayLevel+.046f,53.815f),.993f,.146f,.48f,Shade(0x5977ae,.188f),Trim);
                if(Abs(x)>19)continue;
                for(int k=0;k<4;k++){
                    V p=new V(x+(k%2)*.5f,quayLevel+.008f,52.193f+k*.39f);
                    Block(p,.985f,.021f,.381f,Shade(0x4766a9,.231f),Pave);
                }
            }
            for(int i=-1;i<=1;i+=2){
                for(int j=0;j<6;j++){
                    V foot=new V(i*(2.12f+4.66f*j),quayLevel,53.64f);
                    Tube(foot,foot+Y*.152f,.178f,0x142046,Metal,9,.16f,true);
                    Tube(foot+Y*.151f,foot+Y*.709f,.111f,0x275780,Metal,9,.095f);
                    Tube(foot+Y*.706f,foot+Y*.788f,.142f,0x152348,Metal,9,.123f,true);
                    Tube(foot+Y*.672f,foot+Y*.709f,.108f,0xc68838,Metal,9);
                    for(int k=0;k<4;k++)Tube(foot+Y*(.39f+k*.044f),foot+Y*(.43f+k*.044f),.139f,
                        k==2?0xb5762b:0xe0ab55,Wood,10,.147f);
                }
            }
            RhoneSkiff(-3.1f,61.5f,3.0f,-.21f,0x18393a,-1);
            RhoneSkiff(3.5f,62.6f,3.2f,.43f,0x3a3024,1);
            RhoneSkiff(8.52f,57.2f,2.313f,.153f,0xb24222,2);
            RhoneSkiff(-11.65f,57.51f,2.6f,-.11f,0x315a99,-2);
            RhoneSkiff(23.54f,78.51f,3.97f,.23f,0x122432,0);
            Finish();

            Begin("AR Lamps across the Rhone");
            // The quay turns in the distance. Keep these lights in sync with
            // the rippled columns painted in Arles.shader.
            const float bank=-4.12f;
            float Bend(float x)=>111-Min(27,.0047f*(x-5)*(x-5));
            V Edge(float x)=>new V(x,bank,Bend(x));
            for(int j=-70;j<70;j++){
                V l=Edge(3*j),r=Edge(3*j+3);
                Quad(l,r,r-Y*2,l-Y*2,Shade(0x0d1e25,.18f),Far);
                Quad(l,new V(l.x,bank,171),new V(r.x,bank,171),r,0x0b151c,Far);
                Tube(l,r,.09f,Shade(0x494637,.41f),Far,5);
                for(int k=0;k<3;k++){
                    V t=V.Lerp(l,r,R(.1f,.8f))-Y*R(.24f,1.09f)-Z*.054f;
                    Tube(t,t+(r-l)*R(.06f,.45f),R(.017f,.057f),Pick(0x313b37,0x192d2f,0x39302b),Far,4);
                }
            }
            foreach(float x in new[]{-74,-53,-39,-32,-23,-13,-9,-3,8,13,19,33,39,45,66,82}){
                V p=Edge(x)+Z*.62f,light=p+Y*2.76f;
                HaloPoint(light,-1.23f);
                Tube(p,light,.071f,riverInk,Far,6,.039f);
                Tube(light-Y*.238f,light+Y*.232f,.143f,0xf7b937,Glow,6,.204f,true);
                Tube(light+Y*.225f,light+Y*.431f,.254f,riverInk,Far,6,.028f);
                Oval(light-Z*.159f,X*.073f,Y*.161f,Z*.048f,0xffed96,Glow,7,4);
                for(int j=0;j<6;j++){
                    V t=Edge(x+R(-.73f,.48f))-Y*R(.053f,.76f)-Z*.09f;
                    Tube(t,t+X*R(.114f,.599f),R(.022f,.052f),Pick(0x98753b,0x8d4d1c,0xe4ac46),Far,4);
                }
            }
            RhoneChurch();
            for(int side=-1;side<=1;side+=2){
                float x=side<0?10f:0f;
                while(x<136){
                    float w=R(3.96f,8.52f),a1=side*(x+w*.5f);
                    RhoneHouse(Edge(a1)+Z*R(9.2f,11.4f),w,R(2.68f,5.07f));
                    x+=w+R(.2f,2.8f);
                }
                for(int i=0;i<14;i++){
                    float xx=side*(i*9.17f+R(1.32f,4.8f));
                    RhoneHouse(Edge(xx)+Z*R(20,24.34f),R(5,8.9f),R(3.52f,6.91f));
                }
            }
            foreach(float x in new[]{-115,-88,-71,-49,-37,-35,-31,-29,-21,-18,-17,-15,1,2,4,16,17,27,29,34,47,71,96})
                Cypress(Edge(x)+Z*R(2.18f,4.082f),R(4.65f,11.12f)*(Abs(x)<6?.79f:x==-31||x==27?1.22f:1f),R(.62f,1.53f),false);
            // Broken clumps of leaves make the embankment a single dark mass
            // except where the gas jets illuminate the gaps between trunks.
            foreach(float x in new[]{-86,-68,-41,-34,-25,-16,-2,3,15,26,31,43,67,80}){
                V root=Edge(x)+Z*3;
                V crown=root+Y*R(2.61f,4.087f);
                Tube(root,crown,.203f,0x0a1318,Far,6,.067f);
                for(int i=0;i<7;i++){
                    V branch=crown+Rad(i*2.39996f)*R(.7f,2.049f)+Y*R(-.49f,1.11f);
                    Tube(crown-Y*.999f,branch,.078f,0x0a1318,Far,4,.029f);
                    Oval(branch,X*R(.914f,1.45f),Y*R(.51f,1.112f),Z*.827f,Pick(0x0a1820,0x0d2324,0x0c171f),Far,7,4);
                }
            }
            Finish();
            RhoneBridge();
            Begin("AR The Alpilles");
            for(int j=0;j<3;j++){
                float Peak(float x)=>-.73f+1.647f*j+1.848f*Sin(.055f*x+j)+1.103f*Sin(.138f*x-.8f*j)+.442f*Cos(.377f*x);
                for(int i=-86;i<86;i++){
                    float x=i*5.813f,z=142+26*j;
                    V u=new V(x,Peak(x),z),v=new V(x+5.813f,Peak(x+5.813f),z);
                    int c=j==0?0x0f2035:j==1?0x152b45:0x173456;
                    Quad(new V(x,-7.3f,z-12),u,v,new V(x+5.813f,-7.3f,z-12),Shade(c,.067f),Far);
                }
            }
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<12;j++){
                    float x=s*(116+j*14.61f);
                    Oval(new V(x,-4.6f,97-j*4.097f),X*24,Y*R(4.79f,11.66f),Z*22,0x122d63,Far,9,5);
                }
            }
            Finish(false);
        }

        static void RhoneSkiff(float x,float z,float half,float yaw,int paintColor,int mooring){
            V center=new V(x,rhoneLevel,z),f=Rad(yaw),u=V.Cross(f,Y);
            float Width(float t)=>half*.307f*(.033f+.967f*Pow(Max(0,1-t*t),.716f));
            V P(float t,float y,float side)=>center+f*(t*half)+u*(side*Width(t))+Y*(y+.249f*t*t+.049f*t);
            const int honey=0x9d692d;
            for(int j=-10;j<10;j++){
                float t=j*.1f,r=(j+1)*.1f;
                Quad(P(t,.054f,-.882f),P(t,.054f,.882f),P(r,.054f,.882f),P(r,.054f,-.882f),Shade(0x342a25,.254f),Wood);
                for(int s=-1;s<=1;s+=2){
                    V A(float y,float d)=>P(t,y,s*d);
                    V B(float y,float d)=>P(r,y,s*d);
                    Quad(A(-.284f,.465f),B(-.284f,.465f),B(.127f,.923f),A(.127f,.923f),riverInk,Wood);
                    Quad(A(.127f,.923f),B(.127f,.923f),B(.367f,1),A(.367f,1),Shade(paintColor),Wood);
                    Quad(A(.367f,1),B(.367f,1),B(.441f,1),A(.441f,1),0xc58531,Wood);
                    Quad(A(.441f,1),B(.441f,1),B(.441f,.898f),A(.441f,.898f),honey,Wood);
                    Quad(A(.441f,.898f),B(.441f,.898f),B(.051f,.865f),A(.051f,.865f),0x17242b,Wood);
                    Tube(A(.44f,.945f),B(.44f,.945f),.029f,riverInk,Ink,5);
                    if(j%3==0)Tube(A(.058f,.84f),A(.431f,.893f),.032f,0x876047,Wood,5);
                }
            }
            for(int s=-1;s<=1;s+=2)
                Tube(P(s,-.242f,0),P(s,.546f,0),.058f,0x202549,Wood,6,.041f,true);
            for(int j=-1;j<=1;j++){
                float t=j*.456f;
                PlainBox(P(t,.307f,0),f*.137f,Y*.036f,u*(.935f*Width(t)),0xac7242,Wood);
            }
            if(mooring!=0){
                V rope=new V(Sign(mooring)*(Abs(mooring)==1?2.12f:6.78f),quayLevel+.47f,53.64f);
                V tied=P(mooring<0?1:-1,.429f,0);
                V Sag(float t)=>V.Lerp(rope,tied,t)-Y*(.351f*4*t*(1-t));
                for(int j=0;j<12;j++)Tube(Sag(j/12f),Sag((j+1)/12f),.024f,0xa57542,Wood,5);
                for(int s=-1;s<=1;s+=2){
                    V oar=(f+u*(s*.187f)).normalized,root=center+Y*(.398f+.034f*s)+u*(s*.22f);
                    Tube(root-oar*1.077f,root+oar*.848f,.029f,0xaf7434,Wood,6);
                    PlainBox(root+oar*1.099f,oar*.27f,Y*.018f,V.Cross(oar,Y)*.081f,honey,Wood);
                }
            }
            // Narrow, dark masts carry only the folded canvas. The boats
            // remain tied up for the night, letting the lights show through.
            if(mooring==-1||mooring==0){
                V mast=center+f*.458f;
                float height=mooring==-1?4.526f:3.71f;
                V tip=mast+Y*height;
                Tube(mast,tip,.074f,0x0b171e,Far,7,.027f,true);
                Tube(mast+Y*.986f,tip-X*.025f,.011f,0x845628,Far,4);
                for(int s=-1;s<=1;s+=2){
                    V a=tip-Y*(s<0?.136f:.652f),b=P(s,.491f,0);
                    V Stay(float t)=>V.Lerp(a,b,t)-Y*(.436f*t*(1-t));
                    for(int j=0;j<9;j++)Tube(Stay(j/9f),Stay((j+1)/9f),.012f,0x171815,Far,4);
                }
                V boom=mast+Y*1.063f,clew=boom+Y*.309f-f*2.542f;
                Tube(boom,clew,.04f,0x4e341d,Far,6);
                for(int j=0;j<7;j++){
                    V a=V.Lerp(boom,clew,j/7f),b=V.Lerp(boom,clew,(j+1)/7f);
                    Tube(a+Y*.082f,b+Y*.082f,.071f,Shade(0x766644,.19f),Far,7,.092f);
                    Tube(a+Y*.082f,a+Y*.082f-f*.031f,.102f,0x221d20,Far,7);
                }
            }
            if(Abs(mooring)==1){
                for(int i=0;i<5;i++){
                    float rad=.196f+i*.027f;
                    V Coil(float a)=>P(-.242f,.081f,0)+f*(Cos(a)*rad)+u*(Sin(a)*rad*.68f)+Y*(i*.011f);
                    for(int j=0;j<12;j++)Tube(Coil(j*circle/12),Coil((j+1)*circle/12),.017f,Shade(0x8e6434,.21f),Far,4);
                }
            }
        }

        static void RhoneHouse(V p,float w,float h){
            float d=R(4.16f,6.51f);
            int c=Pick(0x10242e,0x132333,0x152631,0x0e202b,0x203236,0x211e25,0x49392f);
            Block(p+Y*(h*.5f),w,h,d,c,Far);
            V g=p+Y*h,l=g-Z*(d*.5f+.108f),r=g+Z*(d*.5f+.108f),ridge=g+Y*R(.54f,1.162f);
            V side=X*(w*.5f+.059f);
            Quad(l-side,ridge-side,ridge+side,l+side,Pick(0x0a1c21,0x201c24,0x0f1821,0x0e1722),Far);
            Quad(r+side,ridge+side,ridge-side,r-side,riverInk,Far);
            Face(l-side,ridge-side,r-side,c,Far);
            Face(l+side,ridge+side,r+side,c,Far);
            Block(l-Y*.084f,w+.128f,.188f,.186f,riverInk,Far);
            Block(g+Y*.96f+X*(w*R(-.352f,.342f)),.338f,R(1.42f,2.313f),.364f,0x0c1821,Far);
            V bay=p-Z*(d*.5f+.042f);
            int floors=h<4.017f?1:2,columns=RoundToInt(w/1.764f);
            for(int i=0;i<columns;i++)for(int j=0;j<floors;j++){
                V q=bay+X*w*((i+.5f)/columns-.5f)+Y*(h*(.486f+j)/floors);
                Block(q,.736f,1.024f,.161f,riverInk,Far);
                if(R()<.166f){
                    int col=Pick(0xcb7428,0xf5b54c,0xaa5724);
                    Block(q-Z*.109f,.447f,.675f,.093f,col,Far);
                    Block(q-Z*.168f,.049f,.816f,.046f,riverInk,Far);
                }
            }
        }

        static void RhoneChurch(){
            // Just the belfry above the low roofline; the illuminated clock
            // belongs to the uphill square, outside this view.
            V p=new V(-6.35f,-4.12f,120.18f);
            Block(p+Y*2.614f+Z*2.61f,6.82f,5.228f,6.3f,0x0a171f,Far);
            for(int s=-1;s<=1;s+=2){
                V a=p+X*(3.596f*s)+Y*5.219f-Z*.741f,b=p+Y*6.914f-Z*.741f;
                Quad(a,b,b+Z*6.73f,a+Z*6.73f,0x0d141e,Far);
                Face(a,b,p+Y*5.219f-Z*.741f,0x0f1c24,Far);
            }
            p+=X*1.92f-Z*.61f;
            Block(p+Y*3.51f,1.683f,7.02f,2.487f,0x0c2028,Far);
            Block(p+Y*6.883f,1.956f,.234f,2.65f,0x0c151b,Far);
            for(int i=-1;i<=1;i+=2)Block(p+Y*6.213f+X*(i*.336f)-Z*1.257f,.325f,.871f,.118f,i<0?0x090e12:0x72512c,Far);
            Tube(p+Y*6.994f,p+Y*9.321f,1.244f,0x0c121a,Far,6,.047f);
            Tube(p+Y*9.291f,p+Y*9.983f,.039f,0x0a131b,Far,4);
            Tube(p+Y*9.736f-X*.205f,p+Y*9.736f+X*.205f,.046f,0x0a131b,Far,4);
        }

        static void RhoneBridge(){
            Begin("AR The stone bridge");
            const float span=8.6f;
            V L=X*54.8f,Rt=X*59.2f;
            V Deck(float z)=>Z*z+Y*(-3.783f+2.886f*Sin((z-54)*PI/43)+.005f*(z-54));
            for(int i=0;i<5;i++){
                float c=54+(i+.5f)*span;
                V underside=Y*(-4.887f)+Z*c;
                V Arch(float t)=>underside+Z*(3.65f*Sin(t))+Y*((Deck(c).y+3.924f)*Cos(t));
                Block(underside+X*57-Z*4.3f-Y*.485f,4.596f,1.097f,1.548f,0x152935,Far);
                for(int j=0;j<14;j++){
                    V a=j==0?underside-Z*4.3f:Arch((j-7)*PI/12);
                    V b=j==13?underside+Z*4.3f:Arch((j-6)*PI/12);
                    V u=Deck(a.z),v=Deck(b.z);
                    Quad(a+L,b+L,v+L,u+L,0x1b2b39,Far);
                    Quad(a+Rt,u+Rt,v+Rt,b+Rt,0x101b26,Far);
                    Quad(a+L,a+Rt,b+Rt,b+L,riverInk,Far);
                    Quad(u+L,v+L,v+Rt,u+Rt,0x1a212c,Far);
                    if(j>0&&j<13)Quad(a+L-X*.031f,b+L-X*.031f,b+L-X*.031f+Y*.273f,a+L-X*.031f+Y*.273f,
                        Shade(0x2c3440,.13f),Far);
                    Tube(u+L,v+L,.112f,0x424138,Far,5);
                }
            }
            Finish();
        }
    }
}