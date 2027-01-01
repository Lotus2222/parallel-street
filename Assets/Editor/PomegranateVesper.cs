using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Nar {
            // The empty dyer's yard faces the street along local +Z.
            const int wool=930, flax=931, earth=934, grass=935, fresco=937;
            const int lace=0xf9edcc;
            static void Drape(int nu,int nv,System.Func<float,float,V> surface,int c,int tag,bool closed=false){
                int start=pts.Count,w=nu+1;
                V[] grid=new V[w*(nv+1)];
                for(int j=0;j<=nv;j++)for(int i=0;i<=nu;i++)
                    grid[j*w+i]=surface(i/(float)nu,j/(float)nv);
                for(int j=0;j<=nv;j++)for(int i=0;i<=nu;i++){
                    int a=j*w+i;
                    V dx=grid[i==nu?(closed?a-nu+1:a):a+1]-grid[i==0?(closed?a+nu-1:a):a-1];
                    V dy=grid[j==nv?a:a+w]-grid[j==0?a:a-w];
                    V n=V.Cross(dx,dy).normalized;
                    Pt(grid[a],n.sqrMagnitude>.1f?n:Y,c,tag);
                    if(i>0&&j>0)Joint(start+a-w-1,start+a-w,start+a,start+a-1);
                }
            }
            static void Oval(V p,V x,V y,V z,int c,int tag,int n=16){
                Drape(n,n/2,(u,v)=>{
                    float a=2*PI*u,h=PI*(v-.5f)*.998f;
                    return p+(x*Sin(a)+z*Cos(a))*Cos(h)+y*Sin(h);
                },c,tag,true);
            }
            static void Cord(V a,V b,V c,float r,int col,int k,int count=12,float taper=1){
                V from=a;
                for(int i=1;i<=count;i++){
                    float t=i/(float)count;
                    V to=V.Lerp(V.Lerp(a,b,t),V.Lerp(b,c,t),t);
                    Tube(from,to,r*Lerp(1,taper,(i-1)/(float)count),col,k,7,r*Lerp(1,taper,t));
                    from=to;
                }
            }
            static void Lacework(float x,float y,int rows){
                // Deeply cut, interlocking octagons. Crosses and slits between courses
                // reveal the dark recessed stone, with alternating underpasses.
                float d=.204f;
                Stone(new V(x,y+rows*d*.5f,.074f),.739f,d*rows,.098f,0x514f47,carved);
                for(int j=0;j<rows;j++)for(int i=-1;i<=1;i++){
                    V a=new V(x+i*d,y+(j+.5f)*d,.143f+R(-.003f,.003f));
                    int c=Tone(0xc4b79d,R(.79f,1.13f));
                    for(int m=0;m<8;m++){
                        float t=(m+.5f)*PI/4;
                        V b=a+Arc(t,.091f,.091f),e=a+Arc(t+PI/4,.091f,.091f);
                        Tube(b,e,.021f,c,carved,6);
                        if(m%2==1){
                            V r=Arc(t+PI/8,.089f,.089f);
                            Tube(a+r*.383f,a+r*1.21f+Z*.019f,.017f,c,carved,6);
                        }
                    }
                    if(i!=1&&j!=rows-1){
                        V b=a+(X+Y)*(.5f*d);
                        for(int m=0;m<4;m++){
                            V v=Arc(m*PI*.5f+.78f,.078f,.078f);
                            Tube(b+Z*.034f,b+v,.035f,c,carved,5,.011f);
                        }
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    V a=new V(x+s*.362f,y,.137f);
                    Tube(a,a+Y*(rows*d),.056f,0xb4a78f,carved,11);
                }
            }
            static void WoolFrame(V p){
                for(int s=-1;s<=1;s+=2){
                    V knot=p+X*(s*.754f)+Y*(.979f-s*.084f)+Z*.40f;
                    for(int d=-1;d<=1;d+=2){
                        V a=p+X*(s*(.78f+.143f*d))+Y*(s*.055f)+Z*(.392f+.322f*d);
                        V b=V.LerpUnclamped(a,knot,1.248f+.087f*d);
                        Tube(a,b,.019f,0x734732,wood,8,.011f,true);
                        Tube(V.Lerp(a,b,.813f),b+X*(.066f*d)-Y*.156f,.008f,oak,wood,6,.003f);
                    }
                    for(int j=-1;j<=1;j++)
                        Tube(knot+Y*(.014f*j-.006f),knot+Y*(.014f*j+.006f),.034f,0xb08e65,flax,12);
                }
                V Point(float u,float v){
                    float a=2*u-1;
                    float r=.404f+.032f*Sin(23*u+1.38f*v)*v+.021f*Cos(18*u+7*v)+.51f*Pow(v,7);
                    float top=.983f-.089f*a-.034f*Sin(PI*u);
                    return p+Z*r+X*(a*(.589f+.08f*v)+.024f*v*v)+Y*Lerp(top,.049f*a+.039f+.005f*Cos(44*u),1-Pow(1-v,1.32f));
                }
                for(int j=0;j<36;j++)Tube(Point(j/36f,0),Point((j+1)/36f,0),.008f,0x976340,wood,7);
                for(int s=-1;s<=1;s+=2)Tube(Point(.5f+.5f*s,0),p+X*(s*.754f)+Y*(.979f-s*.084f)+Z*.4f,.009f,oak,wood,7);
                Drape(74,32,Point,lace,flax);
                // A figured crimson panel sewn into unbleached linen.
                for(int j=0;j<=25;j++)for(int i=0;i<=30;i++){
                    float u=i/30f,v=j/25f;
                    UV(Point(.255f+.49f*u,.203f+.613f*v)+Z*.007f+Y*.002f,Z,0xdbc4b7,936,u,v);
                    int n=pts.Count-1;
                    if(i*j>0)Joint(n-32,n-31,n,n-1);
                }
                foreach(float t in new[]{.049f,.076f,.924f,.951f,.246f,.754f})
                    Drape(2,45,(u,v)=>Point(t+.009f*(u-.5f),v)+Z*.006f+Y*.003f,plum,flax);
                for(int i=0;i<76;i++){
                    V a=Point(i/75f,.998f);
                    Tube(a,a+Z*R(.048f,.141f)-Y*.009f,.004f,cream,flax,5,.002f);
                }
            }
            // A shaft with a dark inner reveal, and one chain lamp. The opposite
            // opening recedes all the way into shade.
            static void Recess(V p,int s){
                for(int j=0;j<34;j++){
                    float t=PI*j/34,dt=PI/34;
                    V Q(float a,float r)=>p+Arc(a,r,r*.961f)-Z*.242f;
                    V a=Q(t,.898f),b=Q(t+dt,.898f),c=Q(t+dt,.787f),d=Q(t,.787f);
                    Quad(a,b,c,d,j%3==0?0x30251e:0x392b23,wood);
                    Quad(c,d,d-Z*.314f,c-Z*.314f,0x150f10,wood);
                }
                if(s<0)return;
                V v=p+Y*.227f-Z*.115f;
                for(int i=0;i<3;i++){
                    V radial=Polar(PI*2*i/3);
                    Cord(v+radial*.152f,p+Y*.492f+radial*.045f-Z*.115f,p+Y*.647f-Z*.115f,.006f,0xab8558,bronze);
                }
                Tube(p+Y*.641f-Z*.115f,p+Y*.899f-Z*.115f,.009f,iron,bronze);
                Throw(v-Y*.091f,Y,X,.169f,.103f,bowl,0xc59854,bronze,28);
                Loop(v+Y*.016f,X*.17f,Z*.17f,.009f,gilt,24);
                Oval(v-Y*.114f,X*.044f,Y*.066f,Z*.044f,gilt,bronze);
                Lamp(v,.052f);
            }
            static void Spindle(V p,V frame){
                // Worn bench on four splayed legs.
                Stone(p+Y*.403f,1.715f,.098f,.564f,0x392623,wood,.018f);
                for(int s=-1;s<=1;s+=2){
                    for(int j=-1;j<=1;j+=2){
                        V a=p+X*(s*.702f)+Z*(j*.218f);
                        Tube(a+X*s*.055f+Y*(s*.049f-.019f),a+Y*.404f,.037f,iron,wood,8,.058f,true);
                    }
                    Stone(p+Z*.184f*s+Y*.293f,1.398f,.121f,.073f,oak,wood);
                }
                // Folded black wool spills off one end without a body-shaped outline.
                V Fold(float u,float v){
                    float f=Sin(26*u+v)*.029f+.019f*Cos(u*11-v*3)+.009f*Cos(44*u);
                    float t=Clamp01((v-.414f)*2.381f);
                    float x=.496f+.832f*(u-.5f)+.061f*Sin(7*v+u)*v;
                    float y=Lerp(.541f,.072f+.058f*x,t)+f*(1-.86f*t);
                    float z=-.296f+1.539f*Min(.414f,v)+.091f*t+.467f*Max(0,v-.819f)*3.74f;
                    return p+X*x+Y*y+Z*(z+t*f);
                }
                Drape(47,31,Fold,0x191a22,wool);
                for(int j=0;j<5;j++){
                    float v0=.851f+j*.019f;
                    Drape(46,2,(u,v)=>Fold(u,v0+v*.006f)+Y*.005f+Z*.003f,j%2==0?plum:ash,flax);
                }
                for(int i=0;i<78;i++){
                    V a=Fold((i+.5f)/78,1);
                    Tube(a,a+Z*R(.035f,.099f)-Y*.045f,.004f,black,wool,5,.002f);
                }
                V hub=p+Y*.957f-X*.314f;
                for(int s=-1;s<=1;s+=2){
                    V a=hub+Z*.193f*s;
                    Tube(a-Y*.54f,a+Y*.076f,.048f,oak,wood,10,.03f,true);
                    Oval(a+Y*.071f,X*.046f,Y*.059f,Z*.046f,0x613626,wood);
                    Tube(hub+Z*s*.01f,hub+Z*s*.257f,.036f,iron,wood,12,.033f,true);
                    Loop(hub+Z*s*.038f,X*.443f,Y*.443f,.031f,0x3a2723,68);
                    Loop(hub+Z*s*.047f,X*.445f,Y*.445f,.009f,0xa87542,68);
                }
                Tube(hub-Z*.107f,hub+Z*.115f,.094f,0x53281a,wood,24,.086f,true);
                for(int j=0;j<16;j++){
                    V v=Arc(PI*j/8,1,1);
                    Tube(hub+v*.069f,hub+v*.438f,.017f,0x291d19,wood,9,.012f);
                    Tube(hub+v*.157f,hub+v*.326f,.029f,0x573a26,wood,9,.017f);
                    Tube(hub+v*.414f-Z*.053f,hub+v*.414f+Z*.053f,.021f,0x69432b,wood,7,-1,true);
                }
                V peg=hub+X*.114f+Z*.253f;
                Tube(hub+Z*.244f,peg,.022f,oak,wood,9);
                Tube(peg,peg+Z*.078f,.025f,0x906247,wood,10,-1,true);
                // A loose thread links the wheel to the loom, low in the composition.
                V hank=p+X*.409f+Y*.658f+Z*.049f;
                Oval(hank,X*.172f,Y*.137f,Z*.138f,0x771827,wool,22);
                for(int j=0;j<20;j++){
                    float a=j*2.437f;
                    V v=X*Cos(a)+Z*Sin(a);
                    Loop(hank,v*(.147f+.014f*Cos(a)),Y*.14f+v*.027f,.005f,0x881021,29);
                }
                V knot=frame+X*.754f+Y*.895f+Z*.4f;
                for(int i=0;i<5;i++)Loop(hub,X*(.464f+i*.003f),Y*(.464f+i*.003f)+Z*.009f*i,.004f,blood,61);
                Cord(hank,hub+X+Y*.108f,hub+X*.343f+Y*.322f,.006f,blood,wool,20);
                Cord(hub-X*.457f+Y*.117f,hub-X*1.269f-Y*.735f,knot,.007f,0xae1329,wool,32);
            }
            static void Vespers(){
                Lot("Nar - house of the dyers",-1,3.15f,5.82f);
                const int c=0xd5c6a9;
                Stone(new V(0,3.07f,-3.604f),9.29f,7.74f,6.03f,c,tuff);
                Stone(new V(0,1.13f,-.348f),9.29f,3.697f,.69f,c,tuff);
                Stone(new V(0,5.801f,-.376f),9.29f,2.268f,.692f,c,tuff);
                Stone(new V(0,3.811f,-.362f),.896f,1.72f,.61f,c,tuff);
                for(int j=0;j<4;j++){
                    Stone(new V(0,2.697f+j*.088f,.025f),6.01f,.094f,.13f+j*.143f,j%2==0?ash:c,rock,.026f);
                    Stone(new V(0,6.412f+j*.182f,-3.21f),9.41f+.061f*j,.179f,6.574f+.184f*j,j==3?iron:c,rock);
                }
                for(int s=-1;s<=1;s+=2){
                    float x=1.354f*s;
                    Stone(new V(s*3.433f,3.811f,-.352f),2.42f,1.72f,.596f,c,tuff);
                    V a=new V(x,3.042f,.087f);
                    Arch(a,.892f,.863f,.378f,.647f,0xb8af9c,true);
                    for(int j=0;j<23;j++){
                        float t=PI*j/23,dt=PI/23;
                        V B(float u,float r)=>a+Arc(u,r,r*.965f);
                        Tube(B(t,1.291f),B(t+dt,1.291f),.057f,c,carved,9);
                        Tube(B(t,.887f),B(t+dt,.887f),.036f,ash,carved,9);
                    }
                    Stone(a+Y*.403f-Z*.676f,1.89f,1.164f,.059f,0x704326,fresco);
                    Stone(a+Y*.156f-Z*.649f,1.852f,.326f,.068f,0x4c2b22,fresco);
                    V sill=new V(x,3.049f,.326f);
                    Hanging(sill,X,s>0?1.253f:1.294f,s>0?.903f:.838f,s>0?1:2,false);
                    Quad(sill-X*.602f,sill+X*.602f,sill+X*.602f-Z*.483f,sill-X*.602f-Z*.483f,plum,flax);
                    Recess(a,s);
                    Lacework(3.317f*s,-.016f+.224f*s,30);
                    for(int j=0;j<3;j++){
                        float f=2.718f+j*.082f;
                        Tube(new V(s*f,-.35f,.069f),new V(s*f,2.69f,.069f),.074f,c,carved,10);
                        Stone(new V(s*2.798f,2.554f+.172f*j,.176f),.333f+.087f*j,.172f,.424f,ash,rock);
                        Stone(new V(s*2.798f,.225f*s+.064f+.087f*j,.174f),.516f-.059f*j,.087f,.485f,ash,rock);
                    }
                    for(int j=0;j<18;j++){
                        V b=new V(2.792f*s,.26f*s+.33f+.116f*j,.143f);
                        for(int k=0;k<10;k++){
                            float m=k*PI/5;
                            Tube(b+Arc(m,.047f,.07f),b+Arc(m+PI/5,.047f,.07f),.012f,ivory,carved,5);
                        }
                    }
                }
                for(int i=-5;i<=5;i++)Rosette(new V(.71f*i,5.592f,.024f),i==0?.364f:.078f,carved,c,10);
                Finish();
                Lot("Nar - the red thread",-1,3.15f,5.82f);
                V frame=new V(-1.27f,-.069f,1.303f);
                WoolFrame(frame);
                Spindle(new V(1.291f,.119f,1.174f),frame);
                V Bank(float x,float z)=>new V(x,.023f+.072f*x,z);
                Quad(Bank(-4.36f,.0f),Bank(-4.36f,2.439f),Bank(4.444f,2.439f),Bank(4.444f,0),ash,earth);
                for(int i=0;i<1152;i++){
                    V b=Bank(R(-4.28f,4.34f),R(.03f,2.413f));
                    float h=R(.016f,.098f)*(.656f+.385f*Cos(5*b.x+3*Sin(3*b.z)));
                    if(b.z<.34f)h*=2.83f;
                    if(b.z>1.48f&&b.z<2.39f&&Abs(b.x-frame.x)<.724f)continue;
                    for(int j=0;j<4;j++){
                        V a=b+Polar(R(0,PI*2))*R(.015f,.045f);
                        Face(a,a+X*.013f+Z*.008f,a+Y*h*R(.53f,1.23f)+Polar(j)*h*.469f,Pick(0xcdbb89,0xc4c3a4,0x899f94),grass);
                    }
                }
                Finish();
            }
        }
    }
}
