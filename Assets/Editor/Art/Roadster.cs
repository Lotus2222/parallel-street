using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static class Roadster {
        const int enamel=190,chrome=191,rubber=192,leather=193,lens=194;
        const int green=0x386f61,ring=0xb2bfbd,iron=0x414746,tire=0x202329,hide=0x794532,gold=0xd5a15d;
        static V X=>V.right;
        static V Y=>V.up;
        static V Z=>V.forward;
        static V Rad(float a)=>X*Cos(a)+Y*Sin(a);
        static void Pin(V p,float r,int color=ring,int k=chrome){
            Tube(p-Z*r*.57f,p+Z*r*.56f,r,color,k,8,-1,true);
        }
        static void Cable(V a,V b,V c,V d,float r,int col,int k=chrome,int steps=16){
            V last=a;
            for(int j=1;j<=steps;j++){
                float u=(float)j/steps,v=1-u;
                V p=a*(v*v*v)+3*b*(v*v*u)+3*c*(v*u*u)+d*(u*u*u);
                Tube(last,p,r,col,k,8);
                last=p;
            }
        }
        static void Tyre(V hub,float r,float width,int c,int k){
            int start=pts.Count;
            for(int i=0;i<80;i++){
                V radial=Rad(i*PI/40);
                for(int j=0;j<12;j++){
                    float a=j*PI/6;
                    V n=Cos(a)*radial+Sin(a)*Z;
                    Pt(hub+radial*r+n*width,n,c,k);
                }
            }
            for(int i=0;i<80;i++)for(int j=0;j<12;j++){
                int a=start+12*i,b=start+12*((i+1)%80),q=(j+1)%12;
                Joint(a+j,b+j,b+q,a+q);
            }
        }
        static void Wheel(V hub,bool front){
            Tyre(hub,.313f,.024f,tire,rubber);
            Tyre(hub,.289f,.012f,ring,chrome);
            for(int side=-1;side<=1;side+=2){
                V a=hub+Z*(side*.023f);
                Loop(a,X*.311f,Y*.311f,.0023f,0x95876a,64);
                Loop(hub+Z*(side*.011f),X*.297f,Y*.297f,.0028f,iron,64);
                Pin(hub+Z*(side*.073f),.017f);
                Pin(hub+Z*(side*.041f),.026f);
                for(int j=0;j<18;j++){
                    float angle=(2*j+(side>0?1:0))*PI/18;
                    V spoke=hub+Rad(angle)*.282f+Z*(side*.003f);
                    Tube(hub+Rad(angle+(j%2==0?.76f:-.76f))*.023f+Z*(side*.044f),spoke,.00157f,0x949f9c,chrome,5);
                    Tube(spoke,spoke-Rad(angle)*.014f,.0036f,iron,chrome,5);
                }
            }
            for(int j=0;j<72;j++){
                V d=Rad(j*PI/36),t=Rad((j+18)*PI/36);
                V p=hub+d*.337f;
                for(int s=-1;s<=1;s+=2)Edge(p,p+s*.014f*Z+t*.007f-d*.0038f,.0031f,0x323338,rubber);
            }
            Tube(hub-Z*.066f,hub+Z*.066f,.018f,ring,chrome,16,-1,true);
            Tube(hub+Y*.249f,hub+Y*.291f,.004f,iron,rubber);
            // Rolled edges and a thin ivory pinstripe run along both mudguards.
            float begin=front?.39f:-.014f,end=front?3.18f:2.87f;
            V Point(float a,float t)=>hub+Rad(a)*(.367f-.012f*t*t)+Z*t*.035f;
            for(int j=0;j<46;j++){
                float a=Lerp(begin,end,j/46f),b=Lerp(begin,end,(j+1)/46f);
                for(int l=-2;l<2;l++){
                    float t=l*.5f;
                    Quad(Point(a,t),Point(b,t),Point(b,t+.5f),Point(a,t+.5f),green,enamel,Rad((a+b)*.5f));
                }
                for(int s=-1;s<=1;s+=2){
                    Tube(Point(a,s),Point(b,s),.0029f,iron,chrome,5);
                    Tube(Point(a,s*.73f),Point(b,s*.73f),.00165f,gold,enamel,5);
                }
            }
            for(int s=-1;s<=1;s+=2){
                V bolt=Point(front?.56f:2.69f,s);
                Tube(hub+Z*(s*.054f),bolt,.0045f,ring,chrome);
                Pin(bolt,.008f);
            }
            V cat=hub+Rad(front?1.36f:2.474f)*.219f;
            B(cat.x,cat.y,.003f,.046f,.025f,.011f,0xffab30,lens);
        }
        static void Drive(V rear,V spindle){
            V c=spindle+Z*.068f,b=rear+Z*.068f;
            Pin(spindle,.034f,green,enamel);
            Pin(b,.046f,iron);
            Tyre(c,.093f,.008f,iron,chrome);
            for(int j=0;j<5;j++){
                V end=c+Rad(2*PI*j/5)*.092f;
                Edge(c,end,.013f,ring,chrome);
                Pin(end,.0076f);
            }
            for(int s=-1;s<=1;s+=2){
                V u=c+Y*(s*.101f),v=b+Y*(s*.049f);
                Edge(u,v,.011f,iron,chrome);
                for(int j=0;j<25;j++)Pin(V.Lerp(u,v,j/25f)+Z*.0057f,.0036f,0x9a8e78);
                V start=spindle+Z*(s*.088f),end=start+(X*.123f+Y*.112f)*s;
                Edge(start,end,.024f,ring,chrome);
                Pin(start,.017f);Pin(end,.013f);
                V mid=end+Z*(s*.065f);
                B(mid.x,mid.y,mid.z,.071f,.021f,.119f,tire,rubber);
                for(int j=-2;j<=2;j++)B(mid.x+j*.014f,mid.y+.01f,mid.z,.005f,.005f,.115f,iron,chrome);
                B(mid.x,mid.y,mid.z+s*.061f,.049f,.013f,.005f,0xff973d,lens);
            }
        }
        static float Width(float t)=>(.021f+.071f*(1-SmoothStep(0,1,(t-.19f)/.563f)))*Sqrt(Clamp01(1-Pow(Abs(t*2-1),7)));
        static V Mid(V post,float t)=>post+new V(-.155f+.308f*t,.081f-.021f*Sin(t*PI),0);
        public static void Frost(int white,int snow){
            V post=new V(-.27f,.913f,0);
            int index=pts.Count;
            for(int j=0;j<=30;j++){
                float t=j/30f;
                V m=Mid(post,t);
                for(int k=0;k<=12;k++){
                    float a=(k-6)*.253f;
                    float cap=(.016f+.004f*Sin(13*t+a))*Sin(PI*t)*Cos(a);
                    V n=new V(-.22f*Cos(t*PI),Cos(a),Sin(a)*.67f).normalized;
                    Pt(m+Z*(Width(t)*Sin(a))+Y*(.029f*Cos(a)+cap-.001f),n,white,snow);
                    if(k==0||j==0)continue;
                    int p=index+13*j+k;
                    Joint(p-14,p-13,p,p-1);
                }
            }
        }
        static void Seat(V post){
            for(int s=-1;s<=1;s+=2){
                V spring=post+new V(-.084f,.026f,s*.057f);
                Tube(post,spring,.0065f,ring,chrome);
                Tube(post,post+new V(.126f,.042f,s*.017f),.0065f,ring,chrome);
                V last=spring+X*.02f;
                for(int l=1;l<=48;l++){
                    float a=l*PI/6;
                    V t=spring+new V(Cos(a)*.02f,l*.0011f,Sin(a)*.02f);
                    Tube(last,t,.0038f,iron,chrome,6);last=t;
                }
            }
            int first=pts.Count;
            for(int j=0;j<=30;j++){
                float t=j/30f;
                float w=Width(t);
                V m=Mid(post,t);
                for(int k=0;k<20;k++){
                    float a=k*PI*.1f;
                    V n=new V(.67f*Pow(t,12)-.67f*Pow(1-t,12),Cos(a),Sin(a)*.66f).normalized;
                    Pt(m+Z*w*Sin(a)+Y*(.029f*Cos(a)),n,k>=6&&k<14?0x402d23:hide,leather);
                    if(j>0){
                        int b=first+20*j,q=(k+1)%20;
                        Joint(b+k,b+q,b+q-20,b+k-20);
                    }
                }
                // Emit the rivets after all rings so they cannot break the strip indices.
            }
            for(int j=1;j<19;j+=3){
                V l=pts[first+j*20+5],r=pts[first+j*20+15];
                Pin(l,.0038f,gold);Pin(r,.0038f,gold);
            }
        }
        static void Basket(V front){
            V p=new V(.641f,.746f,0);
            for(int j=0;j<4;j++){
                V t=p+Y*(j*.076f);
                float r=.139f+.015f*j;
                for(int s=-1;s<=1;s+=2){
                    Tube(t+X*(s*r)-Z*r,t+X*(s*r)+Z*r,j==3?.006f:.0029f,iron,chrome);
                    Tube(t+Z*(s*r)-X*r,t+Z*(s*r)+X*r,j==3?.006f:.0029f,iron,chrome);
                }
            }
            for(int s=-1;s<=1;s+=2){
                Tube(front+Z*s*.061f,p+Z*s*.118f,.006f,iron,chrome);
                Tube(p-X*.139f+Z*s*.082f,new V(.413f,.884f,0),.005f,iron,chrome);
                for(int j=-7;j<=7;j++){
                    V a=X*(s*.139f)+Z*(j*.0198f);
                    V b=Z*(s*.139f)+X*(j*.0198f);
                    Tube(p+a,p+a*1.324f+Y*.228f,.0022f,iron,chrome,5);
                    Tube(p+b,p+b*1.324f+Y*.228f,.0022f,iron,chrome,5);
                    if(s==1)Tube(p+a,p+a-X*.278f,.002f,iron,chrome,4);
                }
            }
            V lamp=p+new V(.163f,-.054f,0);
            Tube(lamp-X*.096f,lamp+X*.053f,.028f,iron,chrome,18,.055f,true);
            Tube(lamp+X*.051f,lamp+X*.068f,.057f,ring,chrome,24,-1,true);
            Orbital.Pod(lamp+X*.064f,.017f,.046f,.046f,0xeee8cc,lens,20);
        }
        public static void Build(int side){
            V rear=new V(-.565f,.326f+.565f*.072f*side,0),front=new V(.565f,.326f-.565f*.072f*side,0);
            V seat=new V(-.27f,.913f,0),axle=new V(-.116f,.319f,0),head=new V(.415f,.879f,0);
            Wheel(rear,false);Wheel(front,true);Drive(rear,axle);
            Tube(seat,axle,.021f,green,enamel,16);
            Tube(head-Y*.115f,axle,.026f,green,enamel,18);
            Tube(head,head-Y*.16f+X*.042f,.026f,green,enamel,16);
            Tube(head-Y*.056f,seat-Y*.135f,.018f,green,enamel,16);
            Tube(head-Y*.044f+Z*.013f,seat-Y*.123f+Z*.013f,.0022f,gold,enamel);
            for(int j=1;j<=2;j++){
                V f=V.Lerp(head-Y*.056f,seat-Y*.135f,.13f+.029f*j);
                Tube(f,f-X*.006f-Y*.00068f,.0186f,gold,chrome,14);
            }
            Tube(head-Y*.134f,head-Y*.141f,.035f,ring,chrome,14);
            Cable(head-Y*.076f,head-Y*.03f-X*.4f,seat-Y*.317f,rear+Y*.25f,.0034f,iron,rubber);
            V stop=seat-Y*.132f-X*.061f;
            Tube(stop-Z*.069f,stop+Z*.069f,.009f,ring,chrome,12,-1,true);
            for(int s=-1;s<=1;s+=2)Tube(stop+Z*(.069f*s),rear+Y*.274f+Z*(.038f*s),.0071f,ring,chrome);
            for(int s=-1;s<=1;s+=2){
                V r=rear+Z*(s*.056f),f=front+Z*(s*.055f);
                Tube(r,seat-Y*.125f,.012f,green,enamel,12);
                Tube(r,axle+Z*(s*.043f),.013f,green,enamel,12);
                Cable(f,f-X*.047f+Y*.062f,head+X*.062f-Y*.21f+Z*s*.065f,head+X*.041f-Y*.139f+Z*s*.041f,.014f,green,enamel);
                V rack=new V(-.616f,.783f,s*.064f);
                Tube(r,rack-X*.161f,.007f,ring,chrome);Tube(r,rack+X*.119f,.006f,ring,chrome);
                Tube(rack-X*.188f,seat-Y*.114f+Z*s*.041f,.008f,ring,chrome);
            }
            for(int j=0;j<6;j++)Tube(new V(-.8f+j*.073f,.788f,-.062f),new V(-.8f+j*.073f,.788f,.062f),.005f,ring,chrome);
            Orbital.Pod(new V(-.801f,.756f,0),.019f,.029f,.044f,0xd83720,lens,16);
            Tube(seat-Y*.083f,seat,.014f,ring,chrome);
            Tube(seat-Y*.118f,seat-Y*.085f,.025f,ring,chrome,16);
            Seat(seat);
            V bars=head+new V(-.028f,.186f,0);
            Tube(head,bars,.017f,ring,chrome,16);
            Tube(head-Y*.039f,head+Y*.014f,.026f,gold,chrome,18);
            for(int s=-1;s<=1;s+=2){
                V elbow=bars+new V(-.032f,.033f,.228f*s),grip=elbow+new V(-.147f,0,s*.043f);
                Cable(bars,bars+Z*(s*.146f),elbow+X*.104f,elbow,.014f,ring);
                Tube(elbow,grip,.021f,hide,leather,16,-1,true);
                for(int j=1;j<=9;j++){
                    V point=V.Lerp(elbow,grip,j*.098f);
                    Tube(point,point+X*.004f,.022f,0x48291c,leather,12);
                }
                Tube(elbow-Y*.058f,grip+X*.023f-Y*.04f,.007f,ring,chrome);
                Tube(elbow,elbow-Y*.061f,.011f,iron,chrome);
                Cable(elbow-Y*.047f,head+X*.391f+Z*(s*.061f),head-X*.032f-Y*.126f+Z*s*.133f,head-Y*.135f,.0041f,tire,rubber,23);
            }
            V bell=bars+new V(0,.05f,.132f);
            Tube(bell-Y*.064f,bell,.014f,ring,chrome);
            Orbital.Pod(bell,.034f,.024f,.034f,gold,chrome,18);
            Basket(front);
            Tube(axle,new V(.018f,.066f,.173f),.009f,iron,chrome);
            Tube(new V(.018f,.066f,.173f),new V(.023f,.012f,.179f),.012f,tire,rubber,10,.015f,true);
        }
    }
}