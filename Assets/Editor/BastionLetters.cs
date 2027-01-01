using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Unit strokes for hand-lettered shop signs. The negative space in A, P
            // and R is left unpainted, so the welded sheet shows through.
            static string Glyph(char c){
                switch(c){
                    case 'A':return "0902408299 0595";
                    case 'B':return "09007092845405 5484967909";
                    case 'C':return "91201007192998";
                    case 'D':return "09006092866909";
                    case 'E':return "90000999 0575";
                    case 'F':return "900009 0474";
                    case 'G':return "921010071929999545";
                    case 'H':return "0009 9099 0494";
                    case 'I':return "0090 4049 0999";
                    case 'K':return "0009 900559 4499";
                    case 'L':return "000999";
                    case 'M':return "0900459099";
                    case 'N':return "09009990";
                    case 'O':case '0':return "207092978919070220";
                    case 'P':return "09007092947505";
                    case 'R':return "09007092947505 4599";
                    case 'S':case '5':return "90701002038496977909";
                    case 'T':return "0090 5059";
                    case 'U':return "000719799790";
                    case 'V':return "004990";
                    case 'W':return "0019457990";
                    case 'Y':return "004590 4549";
                    case '1':return "125059 2989";
                    case '2':return "02108092960999";
                    case '3':return "00905595997909";
                    case '4':return "7079 700695";
                    case '6':return "80200207197997957405";
                    case '7':return "009029";
                    case '8':return "2070929475140220 15959779190715";
                    case '9':return "098992700002047494";
                    case '+':return "054595 4049";
                    case '-':return "1585";
                    case '/':return "0970";
                }
                return "";
            }
            static void Text79(V p,string line,float h,int col,int k=paintMetal,float width=.61f){
                float w=h*width,t=.116f*h;
                for(int i=0;i<line.Length;i++){
                    V q=p-X*((i-(line.Length-1)*.5f)*(w+.31f*h));
                    foreach(string s in Glyph(line[i]).Split(' ')){
                        V At(int j)=>q-X*((s[j]-'0')/9f-.5f)*w+Y*(.5f-(s[j+1]-'0')/9f)*h;
                        for(int j=2;j<s.Length;j+=2){
                            V a=At(j-2),b=At(j),v=(b-a).normalized;
                            V u=new V(v.y,-v.x,0)*t*.5f;
                            a-=v*t*.38f;b+=v*t*.38f;
                            Quad(a-u,b-u,b+u,a+u,col,k,Z);
                        }
                    }
                }
            }
            static void Sign(V p,string text,float w,float h,int bg,int fg,int k=enamel){
                Slab(p,w,h,.068f,bg,k,.021f);
                V a=p+Z*.038f;
                for(int s=-1;s<=1;s+=2){
                    Slab(a+X*(s*(w*.5f-.049f)),.014f,h-.093f,.005f,fg,k);
                    Slab(a+Y*(s*(h*.5f-.049f)),w-.093f,.014f,.005f,fg,k);
                    for(int j=-1;j<=1;j+=2)Bolt(a+X*(w*.5f-.08f)*s+Y*(h*.5f-.08f)*j,.017f,iron);
                }
                Text79(a+Z*.004f,text,Min((w-.28f)/(.92f*text.Length),.57f*h),fg,k==tagBoard?k:paintMetal);
            }
            static void Blind(V p,float w,float d,int c,bool striped=false){
                int n=Max(14,RoundToInt(w/.11f));
                V F(int i,float v){
                    float t=i/(float)n;
                    return p+X*((t-.5f)*w)+Z*d*v-Y*(.333f*v+.126f*Sin(PI*t)*v+.036f*Sin(4.18f*i)*(.2f+.8f*v));
                }
                for(int i=0;i<n;i++){
                    int color=striped&&((i/4)%2==0)?ivory:c;
                    for(int j=0;j<4;j++)Quad(F(i,.25f*j),F(i+1,.25f*j),F(i+1,.25f*(j+1)),F(i,.25f*(j+1)),color,canvas);
                    V a=F(i,1),b=F(i+1,1);
                    Quad(a,b,b-Y*.169f,a-Y*.158f,color,cloth,V.forward,1);
                }
                for(int side=-1;side<=1;side+=2){
                    V a=p+X*(w*.5f*side),b=a+Z*d-Y*.356f;
                    Tube(a,b,.031f,iron,steel);Tube(a-Y*.835f,b,.025f,coal,steel);
                    Wire(a+Y*.688f,b,.047f,.009f);
                }
            }
            static void Rotor(V hub,float r,int c){
                // The pivot is stored in tangent space (UV0.y, UV0.x fraction, vertex
                // depth). Rotating about the root keeps display and shadow in phase.
                Tube(hub-Z*.44f,hub+Z*.216f,.092f*r,coal,steel,16,-1,true);
                Ring(hub-Z*.052f,X*r*.719f,Y*r*.719f,.023f*r,silver,steel,30);
                int start=pts.Count;
                for(int i=0;i<15;i++){
                    float t=i*tau79/15;
                    V a=Arc79(t)*r,b=Arc79(t+.269f)*r;
                    Tube(hub,hub+a*.747f,.014f*r,iron,blades,5);
                    Quad(hub+a*.307f,hub+b*.338f+Z*.057f,hub+b+Z*.128f,hub+a,i%5==0?c:0xb5b3a5,blades);
                    Quad(hub+a*.883f+Z*.006f,hub+b*.879f+Z*.129f,hub+b+Z*.137f,hub+a+Z*.006f,c,blades);
                }
                for(int i=start;i<pts.Count;i++)ids[i]=new Vector2(blades+.22f+hub.x*.006f,hub.y);
                Tube(hub+Z*.197f,hub+Z*.246f,.138f*r,c,enamel,17,-1,true);
            }
            static void Tower(V p,float h,float r,int c){
                for(int s=-1;s<=1;s+=2){
                    V a=p+X*s*h*.117f;
                    Beam(a,p+Y*h,.087f);
                    Beam(a-Z*.757f,p+Y*h-Z*.205f,.075f);
                    for(int j=0;j<6;j++){
                        float u=j/6f,v=(j+1)/6f;
                        Beam(p+X*(h*.117f*s*(1-u))+Y*h*u,p-X*(h*.117f*s*(1-v))+Y*h*v,.048f,rust);
                    }
                }
                Rotor(p+Y*h+Z*.241f,r,c);
            }
        }
    }
}
