using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public static partial class BuildLane {
    static partial class Expressionism {
        static void Diamond(V p,float w,float h,int c,int k){
            Quad(p-X(w),p-Y(h),p+X(w),p+Y(h),c,k);
        }
        static void SolidDiamond(V p,float w,float h,float depth,int c){
            Diamond(p,w,h,c,wood);
            Diamond(p-Z(depth),w,h,c,wood);
            V[] v={p-X(w),p-Y(h),p+X(w),p+Y(h)};
            for(int i=0;i<4;i++){
                V a=v[i],b=v[(i+1)%4];
                Quad(a,b,b-Z(depth),a-Z(depth),c,wood);
            }
        }
        static void Window(System.Func<float,float,float,V> front,float x,float y,float width,float height,int s,bool ground,bool lit){
            V At(float u,float v,float d)=>front(x+u*width,y+v*height,d);
            V a=At(-.58f,-.51f,.097f),b=At(.52f,-.62f,.097f),
                c=At(.43f+.187f*s,.58f,.097f),d=At(-.47f+.187f*s,.46f,.097f);
            Face(d-Z(.021f),a-Z(.021f),At(-.94f*s,-.68f,.067f),pitch,brush);
            Face(b-Z(.012f),c-Z(.012f),At(.85f*s,-.71f,.076f),lead,brush);
            Quad(a,b,c,d,soot,wood);
            int tint=lit?Pick(0xf9ca79,0xfad995,0xf6d69a):Pick(0x394256,0x222434,0x383346);
            V l=V.Lerp(a,d,.063f)+Z(.027f),r=V.Lerp(b,c,.07f)+Z(.027f);
            V h=V.Lerp(c,b,.103f)+Z(.027f),g=V.Lerp(d,a,.094f)+Z(.027f);
            Quad(l,r,h,g,tint,glow);
            if(ground){
                // This central rectangle is actual glass. Its outer wings
                // and frame continue into the skewed opening.
                float half=Max(.35f,width*.30f),low=y-.39f*height,top=y+.359f*height;
                Quad(new V(x-half,low,.137f),new V(x+half,low,.137f),
                     new V(x+half,top,.137f),new V(x-half,top,.137f),tint,glass);
            }
            void Frame(V u,V v,float w,int color){
                Bar(u+Z(.094f),v+Z(.094f),w,.109f,color);
            }
            Frame(a,b,.154f,pitch);Frame(b,c,.117f,pitch);Frame(d,c,.17f,pitch);Frame(a,d,.128f,soot);
            Frame(V.Lerp(a,b,.53f),V.Lerp(d,c,.39f),.081f,soot);
            Frame(V.Lerp(a,d,.64f),V.Lerp(b,c,.72f),.069f,pitch);
            V left=V.LerpUnclamped(a,b,-.15f),right=V.LerpUnclamped(a,b,1.14f);
            Bar(left+Z(.171f),right+Z(.171f),.136f,.453f,carbon);
            Bar(left+Z(.394f),right+Z(.394f),.035f,.025f,pearl);
            Face(d+Z(.172f),c+Z(.172f),V.Lerp(c,d,.17f)+Z(.18f)+Y(.216f),pitch,brush);
            for(int j=0;j<5;j++){
                float t=j*.157f+.09f;
                V v=V.Lerp(l,r,t)+Z(.024f);
                Face(v,v+X(.034f),V.Lerp(v,V.Lerp(g,h,t+.078f),R(.19f,.82f)),lit?pearl:0x576070,brush);
            }
            if(!ground&&R()<.53f){
                V p=left+Z(.34f),q=right+Z(.34f);
                V e=p+Y(.8f)+X(.085f),f=q+Y(1.03f)+X(-.124f);
                Bar(p,q,.132f,.53f,soot);Bar(e,f,.083f,.106f,pitch);
                for(int j=0;j<=8;j++){
                    float t=j/8f;
                    Bar(V.Lerp(p,q,t),V.Lerp(e,f,t),.038f,.049f,soot);
                }
            }
        }
        static void Door(float x,int side,float z,int s,bool home){
            float baseY=G(z+side*x)-G(z);
            V p=new V(x,baseY,.183f);
            V a=p-X(.92f)-Y(.175f),b=p+X(.941f)-Y(.175f);
            V c=p+X(.75f+s*.27f)+Y(2.516f),d=p+X(-.82f+s*.27f)+Y(2.18f);
            V tip=p+X(s*.44f)+Y(3.07f);
            Face(d-Z(.096f),a-Z(.096f),p-X(s*1.93f)+Y(2.95f)-Z(.096f),soot,brush);
            Quad(a,b,c,d,home?0x49373a:0x2c2935,wood);
            Face(c,d,tip,home?lamp:lead,glow);
            for(int j=1;j<6;j++){
                float t=j/6f;
                V lo=V.Lerp(a,b,t),hi=V.Lerp(d,c,t);
                Face(lo,hi+Z(.022f),hi+Z(.022f)+X(.036f),pitch,brush);
                if(j%2==1)Bar(V.Lerp(d,c,t)+Z(.052f),tip+Z(.052f),.044f,.042f,soot);
            }
            V[] edges={a,d,tip,c,b};
            for(int j=0;j<4;j++){
                V l=edges[j],r=edges[j+1];
                Bar(l,r,.218f,.261f,pitch);
                Bar(l+Z(.122f),r+Z(.122f),.089f,.046f,pewter);
                Face(l+Z(.154f),r+Z(.154f),r+Z(.154f)+X(.063f),pearl,brush);
            }
            Bar(d+Z(.076f),c+Z(.076f),.149f,.128f,soot);
            Diamond(p+Y(1.5f)+X(.125f*s)+Z(.041f),.39f,.522f,soot,wood);
            Diamond(p+Y(1.5f)+X(.125f*s)+Z(.055f),.277f,.41f,home?butter:slate,glow);
            V lockAt=p+Y(.963f)+X(.553f+s*.091f)+Z(.043f);
            Diamond(lockAt,.109f,.201f,pewter,wrought);
            Tube(lockAt,lockAt+Z(.132f),.067f,0xac8448,wrought,8,.094f,true);
            for(int j=0;j<2;j++)B(x,baseY+.048f-j*.143f,.268f+j*.199f,2.03f+j*.39f,.189f,.65f,j==0?pewter:lead,stucco);
            if(!home)return;
            V label=p+X(1.614f)+Y(1.861f)+Z(.036f);
            SolidDiamond(label,.623f,.554f,.24f,pitch);
            Diamond(label+Z(.011f),.583f,.511f,pearl,type);
            Diamond(label+Z(.022f),.529f,.456f,carbon,type);
            Trio.Number14(label.x,label.y,label.z+.057f,.326f,0xffedac,type);
        }
    }
}
