using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Matera {
        static readonly V X=V.right,Y=V.up,Z=V.forward;
        const int chalk=0xe6d4b4, cream=0xffedcc, umber=0xae8965, basalt=0x514947,
            rust=0x80402e, wrought=0x342c2c, pine=0x305754, shadow=0x211d29;
        static void Cut(V p,float w,float h,float d,int color,int kind=Limestone,float round=.018f){
            RoundBox(p,X*(w*.5f),Y*(h*.5f),Z*(d*.5f),Min(round,Min(w,Min(h,d))*.4f),color,kind);
        }
        // Only solid masonry enters the ambient volume. Arch openings, rails
        // and vegetation must not paint a fictitious wall over the light.
        static void Stone(V p,float w,float h,float d,int color,int kind=Limestone){
            B(p.x,p.y,p.z,w,h,d,color,kind);
            Mass(group.TransformPoint(p),X*(w*.5f),Y*(h*.5f),Z*(d*.5f),kind);
        }
        static V Arc(float a)=>new V(Cos(a),Sin(a),0);
        // Each voussoir has its own tapered bed, recessed mortar and dressed
        // front. The centre stone projects a little farther than the others.
        static void Moulding(V p,float r,float band,int c,int pieces){
            for(int j=0;j<pieces;j++){
                float a=PI*j/pieces,b=PI*(j+1)/pieces;
                float inner=r-.018f,outer=r+band+R(-.012f,.014f);
                bool key=j==pieces/2;
                if(key){inner-=.046f;outer+=band*.35f;}
                V A=p+Arc(a+.005f)*inner,B=p+Arc(b-.005f)*inner;
                V C=p+Arc(b-.004f)*outer,D=p+Arc(a+.004f)*outer;
                V outcrop=Z*(R(.071f,.108f)+(key?.072f:0));
                int col=Tone(c,R(.86f,1.06f));
                Quad(A+outcrop,D+outcrop,C+outcrop,B+outcrop,col,Stucco);
                Quad(A,A+outcrop,B+outcrop,B,Tone(col,.76f),Stucco);
                Quad(C,C+outcrop,D+outcrop,D,col,Stucco);
                Quad(B,B+outcrop,C+outcrop,C,col,Stucco);
                Quad(D,D+outcrop,A+outcrop,A,col,Stucco);
            }
        }
        // A barrel cut through a rectangular mass. A back wall is optional,
        // so the same construction can carry a room right across the lane.
        static void Vault(V bottom,float width,float r,float spring,float top,float depth,int color,bool through=false){
            V p=bottom+Y*spring;
            float pier=width*.5f-r;
            for(int s=-1;s<=1;s+=2){
                Stone(bottom+X*s*(r+pier*.5f)+Y*((top-.73f)*.5f)-Z*(depth*.5f),pier,top+.73f,depth,color);
                for(int j=0;j<6;j++){
                    float h=spring/6;
                    Cut(bottom+X*s*(r+.116f)+Y*(h*(j+.5f))+Z*.027f,.266f,h-.007f,R(.118f,.157f),Tone(chalk,R(.84f,1.06f)),Stucco);
                }
                Cut(p+X*s*(r+.152f),.43f,.123f,.357f,cream);
            }
            const int n=26;
            for(int j=0;j<n;j++){
                V a=p+Arc(PI*j/n)*r,b=p+Arc(PI*(j+1)/n)*r;
                V u=a,v=b;u.y=v.y=bottom.y+top;
                V back=Z*depth;
                Quad(b,a,u,v,color,Limestone);
                Quad(a,b,b-back,a-back,Tone(color,.76f),Tufa);
                if(through)Quad(a-back,b-back,v-back,u-back,color,Limestone);
            }
            if(!through)Stone(bottom+Y*((top-.82f)*.5f)-Z*(depth+.245f),width,top+.82f,.49f,Tone(color,.68f),Tufa);
            Stone(bottom+Y*(top-.036f)-Z*depth*.5f,width,.072f,depth,color,Limestone);
            Moulding(p,r,.244f,chalk,r>2?23:15);
        }
        static void Door(V p,float w,float h,int tint,bool special=false){
            // Timber panels and a semicircular iron fanlight recessed behind the arch.
            V up=p+Y*h;
            Cut(p+Y*h*.49f,w+.092f,h*1.02f,.108f,0x1c1820,Timber);
            for(int i=0;i<12;i++){
                float x=((i+.5f)/12-.5f)*w;
                Cut(p+X*x+Y*h*.5f+Z*.066f,w/12-.005f,h,.067f,Tone(tint,R(.82f,1.12f)),Timber,.008f);
            }
            for(int s=-1;s<=1;s+=2){
                V centre=p+X*s*w*.25f+Z*.121f;
                for(int l=-1;l<=1;l+=2)Cut(centre+X*l*(w*.25f-.048f)+Y*h*.5f,.088f,h,.071f,tint,Timber,.009f);
                foreach(float f in new[]{.062f,.432f,.953f})Cut(centre+Y*h*f,w*.5f-.025f,.133f,.084f,tint,Timber);
                for(int j=0;j<2;j++){
                    V panel=centre+Y*h*(j==0?.247f:.69f);
                    Cut(panel,w*.5f-.24f,h*(j==0?.26f:.41f),.046f,Tone(tint,1.11f),Timber);
                    for(int v=-1;v<=1;v+=2)Cut(panel+X*v*(w*.25f-.127f),.029f,h*(j==0?.26f:.41f),.067f,Tone(tint,1.32f),Timber);
                }
                V ring=p+X*s*.131f+Y*1.036f+Z*.191f;
                Tube(ring-Z*.044f,ring,.063f,0xb88946,Gold,12,-1,true);
                Cut(p+X*s*(w*.5f+.087f)+Y*h*.5f,.179f,h,.298f,chalk);
            }
            float r=w*.5f;
            for(int i=0;i<20;i++)Face(up+Z*.034f,up+Arc(PI*i/20)*r+Z*.034f,up+Arc(PI*(i+1)/20)*r+Z*.034f,
                special?0xffc36c:0x4b4640,special?Lit:Timber);
            for(int i=0;i<=8;i++)Edge(up+Z*.084f,up+Arc(PI*i/8)*r+Z*.084f,.036f,wrought,Iron);
            Cut(up+Z*.102f,w+.22f,.116f,.197f,wrought,Timber);
            Moulding(up+Z*.081f,r,.169f,chalk,13);
            Cut(p+Z*.16f,w+.527f,.101f,.449f,cream,Stucco);
            DoorDetail(p,w,h,tint,special);
        }
        static void Aperture(V p,bool warm,bool shutters=true,float w=.94f,float h=1.322f){
            Cut(p,w+.217f,h+.198f,.147f,0x453735);
            V a=p+Z*.091f;
            // A single unobstructed pane gives the existing observer a real sill and width.
            Quad(a-X*w*.5f-Y*h*.5f,a+X*w*.5f-Y*h*.5f,a+X*w*.5f+Y*h*.5f,a-X*w*.5f+Y*h*.5f,
                warm?Pick(0xfcb060,0xf5cb85,0xffce81,0xe79242):0x312d35,warm?145:144);
            int shutter=Pick(0x344d46,0x6a4736,0x365151,0x525841);
            for(int s=-1;s<=1;s+=2){
                Cut(p+X*s*(w*.5f+.083f)+Z*.079f,.13f,h+.296f,.197f,chalk);
                Cut(p+Y*s*(h*.5f+.092f)+Z*.087f,w+.424f,.143f,s<0?.415f:.266f,cream);
                Cut(a+X*s*(w*.5f-.033f)+Z*.041f,.068f,h,.092f,wrought,Timber);
                if(!shutters)continue;
                V b=p+X*s*(w*.729f+.14f)+Z*.15f;
                Cut(b,w*.462f,h+.034f,.068f,shutter,Timber);
                for(int j=0;j<12;j++){
                    V c=b+Y*((j-5.5f)*h*.073f)+Z*.049f;
                    Box(c,X*(w*.183f),new V(0,.029f,-.019f),new V(0,.008f,.014f),Tone(shutter,R(.95f,1.26f)),Timber);
                }
                for(int j=-1;j<=1;j+=2)Cut(b+Y*j*h*.448f+Z*.044f,w*.46f,.058f,.027f,wrought,Iron);
            }
            Cut(a+Z*.043f,.051f,h,.091f,wrought,Timber);
            Cut(a+Y*h*.164f+Z*.047f,w,.057f,.093f,wrought,Timber);
            WindowDetail(p,w,h,shutters,shutter);
        }
        static void Rail(V a,V b,float h){
            int count=CeilToInt((b-a).magnitude/.135f);
            foreach(float y in new[]{.085f,h-.152f,h})Edge(a+Y*y,b+Y*y,y==h?.052f:.029f,wrought,Iron);
            for(int i=0;i<=count;i++){
                V p=V.Lerp(a,b,(float)i/count);
                Edge(p,p+Y*h,i%6==0?.051f:.023f,wrought,Iron);
                if(i%2==0)Tube(p+Y*.392f,p+Y*.493f,.043f,0x634f3b,Iron,6,.023f);
            }
        }
        static void Balcony(V p,float w,bool flowers){
            Cut(p+Z*.43f,w,.164f,.928f,chalk);
            Cut(p+Z*.45f-Y*.117f,w-.103f,.089f,.812f,umber);
            Rail(p-X*(w*.5f-.08f)+Z*.819f,p+X*(w*.5f-.08f)+Z*.819f,.954f);
            for(int s=-1;s<=1;s+=2){
                V end=p+X*(w*.5f-.08f)*s;
                Rail(end,end+Z*.819f,.954f);
                for(int j=0;j<4;j++)Cut(end-X*s*.238f-Y*(.223f+.094f*j)+Z*.211f,.173f,.176f,.817f-.135f*j,chalk);
                if(flowers)Geranium(end-X*s*.253f+Z*.527f+Y*.084f,1);
            }
        }
    }
}
