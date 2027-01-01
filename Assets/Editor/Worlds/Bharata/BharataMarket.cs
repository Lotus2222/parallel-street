using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Bharata {
        static void Pot(V p,float r,float h,int c,int k){
            float y=h/r;
            Turn(p,r,c,k,14,0,.52f,y*.128f,.68f,y*.356f,.949f,y*.571f,1,
                y*.734f,.88f,y*.868f,.553f,y*.936f,.542f,y*.953f,.68f,y,.679f);
            Tube(p+Y*h,p+Y*h*.977f,r*.652f,caramel,k,14,r*.506f);
            Tube(p+Y*h*.929f,p+Y*h*.959f,r*.531f,Tone(c,.361f),vessel,14,-1,true);
            for(int j=0;j<2;j++)Tube(p+Y*h*(.478f+j*.065f),p+Y*h*(.507f+j*.065f),r*(.991f+j*.015f),j==0?riceColor:umber,painted,16);
        }
        const int riceColor=0xffdda4;
        static void Basket(V p,float r,float h,bool flowers){
            Tube(p,p+Y*h,r*.675f,0xc88a46,reed,17,r,true);
            for(int j=0;j<=4;j++){
                float v=j*.25f;
                Tube(p+Y*(v*h-.012f),p+Y*(h*v+.01f),r*(.68f+.331f*v),0xa76932,reed,17,-1,true);
            }
            for(int j=0;j<17;j++){
                V u=Rad(j*circle/17);
                Tube(p+u*(r*.689f),p+Y*h+u*r,.008f,0xeab266,reed,4);
            }
            if(flowers){
                for(int j=0;j<37;j++){
                    float f=Sqrt(j/37f);
                    V q=p+Rad(j*2.4f)*(f*.847f*r)+Y*(h+.043f+.262f*(1-f)*r);
                    float a=r*.157f;
                    Oval(q,a,a*.87f,a,Pick(0xf8ac15,0xef6d1b,0xc83315,0xffc125),bloom,6,3);
                }
            }else{
                Oval(p+Y*h,r*.915f,.348f*r,r*.915f,0xc78424,reed);
            }
        }
        static void ShrineLamp(V p,float s){
            Turn(p,s,bronze,metalwork,12,0,.293f,.069f,.252f,.11f,.17f,.201f,.083f,.384f,.084f,.431f,.157f,.511f,.112f,.65f,.068f,1.083f,.046f,1.186f,.139f,1.229f,.314f,1.272f,.354f,1.31f,.322f);
            Tube(p+Y*1.274f*s,p+Y*1.293f*s,.326f*s,0x583624,metalwork,14,-1,true);
            Turn(p+Y*1.278f*s,s,brass,gold,10,0,.119f,.069f,.159f,.307f,.064f,.373f,.092f,.543f,.014f);
            for(int j=0;j<5;j++){
                V a=p+(Y*1.327f+Rad(j*circle*.2f)*.314f)*s;
                Oval(a,.067f*s,.022f*s,.067f*s,brass,metalwork,8,4);
                Oval(a+Y*.054f*s,.019f*s,.058f*s,.021f*s,0xffd63d,flame,7,4);
            }
        }
        static void Garland(V a,V b,float sag){
            int count=RoundToInt((a-b).magnitude/.075f);
            for(int i=0;i<=count;i++){
                float f=i/(float)count;
                V p=V.Lerp(a,b,f)-Y*(4*sag*f*(1-f));
                Oval(p,.063f,.063f,.061f,Shade(i%8<2?lac:i%8==3?cream:saffron),bloom,6,4);
                if(i%2==0)Petal(p,p-Y*R(.166f,.308f)-X*R(-.102f,.103f),X*.039f,Z*.034f,Pick(0x738128,0x527129,0x738f3a),frond);
            }
        }
        static void Awning(float w,float x,int c,float h,int side){
            float reach=x-2.56f,span=w*.472f;
            V Cloth(float f,float v){
                return new V(f*span,h+(.59f*(1-v))-.284f*v-.254f*(1-f*f)-.732f*v*(1-v)+.039f*Cos(f*39),.36f+reach*v);
            }
            for(int i=-20;i<20;i++){
                float a=i*.05f,b=(i+1)*.05f;
                int col=(i+20)%10==0?Tone(c,1.09f):c;
                for(int j=0;j<6;j++){
                    float u=j/6f,v=(j+1)/6f;
                    Quad(Cloth(a,u),Cloth(b,u),Cloth(b,v),Cloth(a,v),Shade(col,.032f),canopy);
                }
                V p=Cloth(a,1),q=Cloth(b,1);
                Quad(p,q,q-Y*.192f,p-Y*.192f,col,canopy);
                Quad(p-Y*.161f+Z*.008f,q-Y*.161f+Z*.008f,q-Y*.192f+Z*.008f,p-Y*.192f+Z*.008f,cream,painted);
                Face(p-Y*.192f,q-Y*.192f,(p+q)*.5f-Y*.278f,i%2==0?saffron:col,canopy);
                if(i%2==0)Tube(p-Y*.232f,p-Y*.341f,.009f,cream,reed,4);
            }
            for(int j=-1;j<=1;j+=2){
                V end=Cloth(j,1);
                Tube(new V(end.x,-end.x*side*.072f-.17f,end.z),end+Y*.22f,.055f,0xa27342,wood,8,-1,true);
                Tube(Cloth(j,0),end,.049f,0xb68050,reed,7);
                for(int n=-2;n<=2;n++)Tube(end+Y*(.068f+n*.022f),end+Y*(.086f+n*.022f),.062f,cream,reed,7);
            }
        }
        static void StillLife(int side,float z,int type){
            Begin("BA Stall "+type,side*3.459f,G(z),z,-side*90);
            V shelf=new V(0,.541f,.013f);
            Block(shelf,2.482f,.127f,1.02f,cedar,wood,.024f);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Block(new V(i*1.092f,.166f,j*.364f),.132f,.696f,.132f,walnut,wood,.013f);
            for(int j=-1;j<=1;j+=2)Block(new V(0,.366f,j*.424f),2.326f,.106f,.089f,cedar,wood);
            V a=Y*.609f;
            if(type==1){
                Basket(a-X*.676f,.419f,.222f,true);Basket(a+X*.22f,.382f,.213f,true);
                Pot(a+X*.878f,.237f,.449f,bronze,metalwork);
                Basket(new V(1.683f,-.098f,0),.344f,.335f,false);
            }else if(type==2){
                for(int i=-2;i<=2;i++)Pot(a+X*(i*.471f),.215f,R(.296f,.611f),i%2==0?clay:copper,i%2==0?vessel:metalwork);
                Pot(new V(1.764f,-.164f,0),.438f,.77f,laterite,vessel);
            }else{
                for(int j=0;j<3;j++)for(int i=0;i<5;i++){
                    int tint=Pick(lac,indigo,saffron,teal,cream);
                    Block(a+new V(.749f*(j-1),.05f+.093f*i,R(-.043f,.082f)),.74f,.091f,.833f,tint,canopy,.031f);
                    Block(a+new V(.749f*(j-1)+.227f,.05f+.093f*i,.471f),.025f,.075f,.038f,sand,painted);
                }
            }
            Finish();
        }
    }
}
