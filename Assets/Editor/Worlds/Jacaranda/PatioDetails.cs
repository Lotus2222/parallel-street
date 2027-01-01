using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void MxDoor(float x,float y,float f,float w,float h,int c){
        B(x,y+h/2,f+.041f,w+.105f,h+.084f,.088f,0x32291f,cedar);
        B(x,y+h/2,f+.089f,w,h,.034f,0x1e1917);
        int count=Mathf.RoundToInt(w/.111f);
        for(int j=0;j<count;j++)B(x-w/2+(j+.5f)*w/count,y+h/2,f+.134f,w/count-.0068f,h-.035f,.057f,Tone(c,R(.835f,1.1f)),cedar);
        float lockX=x-w*.37f;
        B(lockX,y+1.06f,f+.169f,.056f,.416f,.016f,0x564133,metal);
        for(int i=0;i<2;i++)B(lockX,y+.965f+.21f*i,f+.206f,.027f,.024f,.086f,bronze,metal);
        Tube(new V(lockX,y+.926f,f+.248f),new V(lockX,y+1.21f,f+.248f),.018f,bronze,metal,9,-1,true);
        B(x,y+.058f,f+.164f,w-.023f,.081f,.012f,Tone(c,.61f),metal);
    }
    static void MxWindow(float x,float y,float f,float w,float h,int bays,int frame,bool drape){
        B(x,y,f+.052f,w+.096f,h+.08f,.125f,frame,metal);
        B(x,y-h/2-.057f,f+.081f,w+.209f,.086f,.347f,0xd6c4a6,stuccoMX);
        float step=w/bays;
        for(int i=0;i<bays;i++){
            float a=x-w/2+step*(i+.5f);
            int shade=Pick(0x253336,0x374746,0x203031,0x453d33);
            B(a,y,f+.125f,step-.037f,h-.047f,.031f,shade,glass);
            if(drape&&(i==0||i==bays-1||R()<.28f)){
                float width=step*R(.45f,.98f);
                float from=a-step*.489f+(i==0?0:step-width);
                int cloth=Pick(0x98896c,0xb0a796,0xd8c8ac);
                for(int j=0;j<11;j++)
                    B(from+width/11*(j+.5f),y,f+.152f,width/11,h-.061f,.011f,Tone(cloth,R(.776f,.93f)),fabric);
            }
            B(a-step/2,y,f+.156f,.038f,h,.084f,frame,metal);
        }
        B(x+w/2,y,f+.156f,.038f,h,.084f,frame,metal);
        B(x,y+h*.258f,f+.167f,w+.02f,.031f,.067f,frame,metal);
        for(int s=-1;s<=1;s+=2)B(x,y+s*h*.498f,f+.17f,w+.035f,.059f,.083f,frame,metal);
    }
    static void LetterSlot(float x,float y,float f){
        B(x,y,f+.028f,.42f,.136f,.067f,0x473832,metal);
        B(x,y,f+.066f,.361f,.055f,.018f,0x1d1815);
        B(x,y+.037f,f+.095f,.395f,.016f,.08f,bronze,metal);
        for(int s=-1;s<=1;s+=2)B(x+.19f*s,y-.021f,f+.063f,.012f,.012f,.01f,bronze);
    }
    static void Sconce(float x,float y,float z){
        B(x,y,z+.025f,.13f,.242f,.064f,iron,metal);
        B(x,y+.081f,z+.135f,.039f,.036f,.204f,iron,metal);
        V p=new V(x,y,z+.215f);
        Tube(p-V.up*.164f,p+V.up*.096f,.074f,0xf6e1ad,0,16,-1,true);
        Tube(p+V.up*.096f,p+V.up*.132f,.119f,iron,metal,16,.083f,true);
        Tube(p-V.up*.174f,p-V.up*.148f,.087f,iron,metal,16,-1,true);
    }
    static void Meter(float x,float y,float f){
        B(x,y,f+.056f,.331f,.393f,.129f,0x8e897c,metal);
        V p=new V(x,y+.04f,f+.114f);
        Tube(p,p+V.forward*.097f,.124f,0x524d40,metal,16,-1,true);
        Tube(p+V.forward*.096f,p+V.forward*.114f,.097f,0xc2b89c,0,16,-1,true);
        B(x,y+.057f,f+.23f,.104f,.034f,.004f,iron);
        for(int i=0;i<4;i++)B(x-.034f+.024f*i,y+.056f,f+.234f,.009f,.016f,.003f,marfil);
        Tube(new V(x,-.39f,f+.041f),new V(x,y-.17f,f+.041f),.024f,0x756b55);
        for(int i=0;i<2;i++)B(x,y-.41f-.68f*i,f+.047f,.095f,.019f,.046f,0x584938,metal);
    }
    // Through-holes, including the inside edges, so the screen can cast patterned light.
    static void Celosia(float x,float y,float z,int nx,int ny,float pitch,int color,bool round){
        float r=pitch*.5f;
        for(int j=0;j<ny;j++)for(int i=0;i<nx;i++){
            V p=new V(x+(i+.5f)*pitch,y+(j+.5f)*pitch,z);
            V depth=V.forward*.093f;
            int col=Tone(color,R(.91f,1.035f));
            // Include the four outside corners even when the opening is a diamond.
            // Otherwise four adjacent blocks meet only at their tips.
            int seg=round?24:8;
            V Unit(int a){
                float th=a*Mathf.PI*2/seg;
                return new V(Mathf.Cos(th),Mathf.Sin(th),0);
            }
            V Outer(V t)=>t*r/Mathf.Max(Mathf.Abs(t.x),Mathf.Abs(t.y));
            V Inner(V t)=>t*r*.794f/(round?1:Mathf.Abs(t.x)+Mathf.Abs(t.y));
            for(int a=0;a<seg;a++){
                V u=Unit(a),v=Unit(a+1);
                V l=p+Outer(u),b=p+Outer(v),c=p+Inner(u),d=p+Inner(v);
                Quad(l+depth,b+depth,d+depth,c+depth,col,stuccoMX);
                Quad(c-depth,d-depth,b-depth,l-depth,col,stuccoMX);
                Quad(c+depth,d+depth,d-depth,c-depth,Tone(col,.856f),stuccoMX);
            }
        }
        B(x+nx*r,y+ny*pitch,z,nx*pitch,.026f,.192f,color,stuccoMX);
        for(int j=0;j<=1;j++)B(x+nx*pitch*j,y+ny*r,z,.024f,ny*pitch,.189f,color,stuccoMX);
    }
    // A low woven lounge chair, its tilted hoop and the cords share four feet.
    static void PatioChair(V origin,float yaw,int c){
        var q=Quaternion.Euler(0,yaw*Mathf.Rad2Deg,0);
        V centre=origin+V.up*.57f;
        V dx=q*V.right*.426f,dy=q*new V(0,.429f,-.365f);
        V baseP=origin+q*new V(0,.31f,.028f);
        Loop(centre,dx,dy,.018f,iron,32);
        for(int i=0;i<32;i++){
            float a=i*Mathf.PI/16;
            Tube(baseP,centre+dx*Mathf.Cos(a)+dy*Mathf.Sin(a),.009f,c,0,5);
        }
        for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2)
            Edge(origin+q*new V(.257f*s,0,.27f*t),baseP,.023f,iron);
    }
    static float PatioPaving(float x,float z){
        V world=local.MultiplyPoint3x4(new V(x,0,z));
        return G(world.z)-.012f-world.y;
    }
    static void AgavePot(float x,float z,float scale,int col){
        // The shared sidewalk slopes in world Z, but the lot can face either way.
        // Sink the foot ring just enough to make contact on the downhill side.
        float y=PatioPaving(x,z);
        V p=new V(x,y,z);
        V At(float h)=>p+V.up*(h*scale);
        V top=At(.533f);
        Tube(At(-.018f),At(.045f),.19f*scale,Tone(col,.74f),stuccoMX,24,.202f*scale);
        Tube(At(.045f),At(.462f),.195f*scale,col,stuccoMX,24,.332f*scale);
        Tube(At(.331f),At(.38f),.292f*scale,0xe8c798,stuccoMX,24,.308f*scale);
        Tube(At(.385f),At(.42f),.31f*scale,0x245c65,stuccoMX,24,.321f*scale);
        Tube(At(.461f),At(.562f),.352f*scale,Tone(col,1.06f),stuccoMX,24,-1,true);
        Tube(At(.56f),At(.568f),.317f*scale,0x4a3926,0,24,-1,true);
        Loop(At(.565f),V.right*(.337f*scale),V.forward*(.337f*scale),.019f*scale,Tone(col,1.19f),24);
        Agave(top,scale*.79f);
        Hit(x,y+.23f*scale,z,.566f*scale,.59f*scale,.562f*scale);
    }
    static void Agave(V p,float size){
        // Folded blades in a spiral. The oldest leaves bend outward in two arcs.
        for(int i=0;i<32;i++){
            float a=i*2.4f,age=(31-i)/32f;
            V dir=new V(Mathf.Sin(a),0,Mathf.Cos(a));
            V perp=new V(dir.z,0,-dir.x)*size*R(.076f,.118f);
            float spread=age*R(.71f,1.03f),rise=R(.84f,1.29f)*(1-age*.54f);
            int col=Tone(Pick(0x568166,0x457361,0x688559,0x5a8473),R(.78f,1.18f));
            V last=p,r=p,l=p;
            for(int j=1;j<=5;j++){
                float t=j*.2f;
                V m=p+size*(dir*(spread*t*t)+V.up*t*(rise-.39f*age*t*t));
                float w=Mathf.Sin(t*3.14159f)*.84f+.31f*(1-t);
                V edge=m+V.up*.056f*w*size;
                V a1=edge-perp*w,b1=edge+perp*w;
                if(j==1){
                    Face(last,a1,m,col);
                    Face(last,m,b1,Tone(col,.827f));
                }else if(j==5){
                    Face(last,l,m,col);
                    Face(last,m,r,Tone(col,.827f));
                }else{
                    Quad(last,l,a1,m,col,0);
                    Quad(last,m,b1,r,Tone(col,.827f),0);
                }
                if(j>1)Tube(r,b1,.0032f*size,0xabb477,0,3);
                last=m;r=b1;l=a1;
            }
        }
    }
    static void Cypress(V p,float h,float w){
        Tube(p,p+V.up*h*.91f,w*.149f,0x54412c,0,9,.036f);
        for(int j=0;j<14;j++){
            float t=j/14f,r=w*(1-t*.783f);
            V centre=p+V.up*h*(.172f+.783f*t)+Random.insideUnitSphere*r*.24f;
            Tube(centre-V.up*h*.089f,centre+V.up*h*.062f,r*.78f,0x264538,5,8,r*.46f);
            Bush(centre,new V(r,h*.099f,r),Pick(0x375034,0x4c652e,0x2f532b),59,.94f);
        }
    }
    static void Vine(float x,float y,float z,float span,int col){
        for(int k=0;k<13;k++){
            V p=new V(x+R(-1,1)*span,y+R(-.18f,.48f),z+R(-.19f,.21f));
            V tip=p+new V(R(-.36f,.36f),-R(.21f,1.31f),.247f);
            Tube(p,tip,.018f,0x59442c,0,6,.004f);
            Bush(p,new V(.52f,.42f,.449f),0x3c661d,64,.874f);
            for(int i=0;i<4;i++){
                V off=V.Lerp(p,tip,i/3f);
                float s=1-i*.18f;
                Bush(off,new V(.35f,.33f,.335f)*s,Pick(0x567118,0x2f561c,0x486416),35,.716f*s);
                Petals(off+V.forward*.143f,new V(.31f,.34f,.307f)*s,col,32,1.072f*s);
            }
        }
    }
}
