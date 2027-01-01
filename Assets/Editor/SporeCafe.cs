using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public static partial class BuildLane {
  static partial class Trio {
    public static partial class Spore {
        public static void CafeProps(){
            CoffeeHouse.Pair(-2.05f,.81f,true);
            CoffeeHouse.Pair(2.1f,.89f,false);
        }

        static class CoffeeHouse {
            const int steel=1162,timber=1163,cloth=1165,china=1113,gold=1123;
            const int iron=0x2b3839,walnut=0x78402a,honey=0xb67039,rim=0xc8974d,cream=0xffedc3;
            static readonly V x=V.right,y=V.up,z=V.forward;
            static void Band(V p,V u,V v,float radius,int tint,int tag,int n=20){
                V a=p+u;
                for(int j=1;j<=n;j++){
                    float angle=j*2*PI/n;
                    V b=p+u*Cos(angle)+v*Sin(angle);
                    Tube(a,b,radius,tint,tag,5);a=b;
                }
            }
            static void Disk(V p,float r,float h,int tint,int tag,int seg=20,float top=-1){
                Tube(p,p+y*h,r,tint,tag,seg,top,true);
            }
            static void Bentwood(V basePoint,float turn,int stain){
                Q q=Q.Euler(0,turn,0);
                V P(float a,float b,float c)=>basePoint+q*new V(a,b,c);
                Disk(P(0,.414f,0),.211f,.039f,stain,timber,28,.218f);
                Disk(P(0,.453f,0),.189f,.009f,0xd7a768,cloth,28);
                // Steam-bent back, inner hairpin and a round stretcher.
                for(int side=-1;side<=1;side+=2){
                    V left=P(.151f*side,.426f,-.11f),foot=P(.184f*side,.012f,-.155f);
                    Tube(foot,left,.012f,stain,timber,7,.021f);
                    Tube(P(.164f*side,.006f,.15f),P(.137f*side,.431f,.126f),.011f,stain,timber,7,.019f);
                    Tube(left,P(.187f*side,.733f,-.178f),.021f,stain,timber,8,.016f);
                    Tube(P(.082f*side,.451f,-.157f),P(.098f*side,.667f,-.182f),.011f,honey,timber,6);
                    Disk(foot-y*.012f,.015f,.022f,rim,gold,8);
                }
                for(int row=0;row<2;row++){
                    float w=row==0?.187f:.098f,h=row==0?.733f:.667f;
                    V Top(float a)=>P(w*Cos(a),h+w*.86f*Sin(a),-.178f-.041f*Sin(a));
                    for(int j=0;j<14;j++)Tube(Top(PI*j/14),Top(PI*(j+1)/14),row==0?.017f:.011f,
                        row==0?stain:honey,timber,7);
                }
                Band(basePoint+y*.21f,x*.207f,z*.207f,.011f,stain,timber);
            }
            static void Espresso(V p,int s){
                Disk(p,.057f,.011f,cream,china,22,.078f);
                Disk(p+y*.011f,.074f,.003f,0x397975,china);
                Disk(p+y*.014f,.07f,.003f,cream,china);
                Disk(p+y*.017f,.027f,.064f,cream,china,22,.044f);
                Disk(p+y*.081f,.0438f,.003f,0x246569,china);
                Disk(p+y*.084f,.039f,.0018f,0x9e5024,timber);
                Disk(p+y*.0858f,.036f,.001f,0x3c221b,timber);
                Band(p+x*s*.044f+y*.052f,x*.019f,y*.021f,.0047f,cream,china,12);
                Tube(p-x*.041f+z*.053f+y*.019f,p+x*.089f+z*.052f+y*.022f,.0022f,rim,gold,5);
                Disk(p-x*.041f+z*.053f+y*.018f,.01f,.0035f,rim,gold,8);
            }
            static void Posy(V p,bool west){
                int enamel=west?0x288d92:0xe7ac39;
                Disk(p,.039f,.082f,enamel,china,16,.049f);
                Disk(p+y*.082f,.049f,.036f,enamel,china,16,.021f);
                Disk(p+y*.118f,.021f,.034f,enamel,china,16,.018f);
                Disk(p+y*.152f,.024f,.008f,rim,gold,16);
                for(int i=0;i<5;i++){
                    float a=2.4f*i;
                    V d=Cos(a)*x+Sin(a)*z;
                    V stem=p+y*.147f;
                    V mid=stem+d*(.085f-.009f*i)+y*(.083f+.033f*i);
                    Tube(stem,mid,.0025f,0x598340,1102,4);
                    V leaf=V.Lerp(stem,mid,.47f),side=V.Cross(y,d)*.014f;
                    Quad(leaf,leaf+side+y*.028f,leaf+d*.071f+y*.05f,leaf-side+y*.026f,0x689346,1102);
                    int yellow=i%2==0?0xffda49:west?0xf25435:0xfff7d0;
                    V n=(z+y*1.1f+d*.4f).normalized,u=V.Cross(x,n).normalized,v=V.Cross(n,u);
                    for(int j=0;j<9;j++){
                        V ray=Cos(j*2*PI/9)*u+Sin(j*2*PI/9)*v;
                        Tube(mid+ray*.005f,mid+ray*.034f+n*.007f,.004f,yellow,1130,5,.009f,true);
                    }
                    Tube(mid,mid+n*.011f,.012f,0x8c481f,1130,8,.01f,true);
                }
            }
            static void Book(V p,float angle,int c){
                Q q=Q.Euler(0,angle,0);
                V a=q*x,b=q*z;
                PlainBox(p+y*.018f,.068f*a,.015f*y,.098f*b,0xe1c490,1161);
                for(int i=0;i<2;i++)PlainBox(p+y*(.002f+.032f*i),a*.073f,y*.002f,b*.101f,c,cloth);
                PlainBox(p-a*.069f+y*.018f,a*.004f,y*.018f,b*.1f,c,cloth);
                for(int i=-1;i<=1;i++)PlainBox(p+y*.037f+b*(.035f+i*.011f),a*(.035f-.011f*Abs(i)),y*.0008f,b*.0019f,rim,gold);
                V crest=p+y*.037f-b*.028f;
                Band(crest,a*.024f,b*.024f,.0013f,rim,gold,18);
                Tube(crest-b*.024f,crest+b*.024f,.0013f,rim,gold,4);
                for(int i=-1;i<=1;i+=2)Tube(crest,crest-b*.017f+a*(i*.017f),.0013f,rim,gold,4);
                PlainBox(p-a*.032f+y*.02f+b*.107f,a*.007f,y*.001f,b*.024f,0xb8362a,cloth);
            }
            static void Folk(V p){
                Q q=Q.Euler(-17,-13,9);
                V a=q*x,b=q*y,c=q*z;
                V P(float h,float l,float d=0)=>p+a*h+b*l+c*d;
                // A matched pair of curved sides, spruce soundboard and binding.
                float[] widths={0,.094f,.153f,.184f,.198f,.194f,.157f,.116f,.117f,.145f,.15f,.134f,.084f,.031f};
                float[] heights={0,.013f,.046f,.092f,.149f,.191f,.243f,.284f,.316f,.367f,.4f,.44f,.477f,.486f};
                for(int s=-1;s<=1;s+=2){
                    for(int j=1;j<widths.Length;j++){
                        float t=heights[j-1],u=heights[j];
                        V l=P(s*widths[j-1],t),r=P(s*widths[j],u);
                        V m=P(0,t),n=P(0,u);
                        if(s==1){
                            if(j==1)Face(m,r,n,0xda934c,timber);else Quad(m,l,r,n,0xda934c,timber);
                            Quad(l,l-c*.108f,r-c*.108f,r,walnut,timber);
                            if(j==1)Face(m-c*.108f,n-c*.108f,r-c*.108f,walnut,timber);
                            else Quad(m-c*.108f,n-c*.108f,r-c*.108f,l-c*.108f,walnut,timber);
                        }else{
                            if(j==1)Face(m,n,r,0xe3a055,timber);else Quad(l,m,n,r,0xe3a055,timber);
                            Quad(r,r-c*.108f,l-c*.108f,l,walnut,timber);
                            if(j==1)Face(m-c*.108f,r-c*.108f,n-c*.108f,walnut,timber);
                            else Quad(m-c*.108f,l-c*.108f,r-c*.108f,n-c*.108f,walnut,timber);
                        }
                        Tube(l,r,.0046f,cream,china,5);
                    }
                    for(int j=0;j<3;j++){
                        V key=P(s*.033f,.941f+j*.035f,-.012f);
                        Tube(key,key+a*(s*.021f),.0055f,rim,gold,5);
                        Tube(key+a*(s*.021f),key+a*(s*.029f),.012f,cream,china,7,-1,true);
                    }
                }
                PlainBox(P(0,.492f,-.054f),a*.031f,b*.011f,c*.054f,walnut,timber);
                PlainBox(P(0,.685f,-.019f),a*.028f,b*.232f,c*.021f,walnut,timber);
                PlainBox(P(0,.647f,.006f),a*.03f,b*.262f,c*.005f,0x342529,timber);
                PlainBox(P(0,.972f,-.01f),a*.037f,b*.066f,c*.017f,walnut,timber);
                Tube(P(0,.319f),P(0,.319f,.004f),.053f,0x251613,timber,28,-1,true);
                for(int i=0;i<3;i++){
                    float radius=.054f+.005f*i;
                    Band(P(0,.319f,.003f),a*radius,b*radius,.0024f,i==1?cream:walnut,timber,26);
                }
                PlainBox(P(0,.159f,.007f),a*.081f,b*.014f,c*.008f,walnut,timber);
                PlainBox(P(0,.168f,.015f),a*.042f,b*.0022f,c*.002f,cream,china);
                V Guard(float t)=>P(.082f+.031f*Cos(t)-.011f*Sin(t),.275f+.071f*Sin(t),.002f);
                for(int j=0;j<21;j++)
                    Face(P(.082f,.275f,.002f),Guard(2*PI*j/21),Guard(2*PI*(j+1)/21),0x572621,timber);
                for(int j=0;j<19;j++){
                    float fret=.159f+.75f*Pow(2,-j/12f);
                    Tube(P(-.031f,fret,.012f),P(.031f,fret,.012f),.0011f,rim,gold,5);
                    if(j==3||j==5||j==7||j==9||j==12||j==15)
                        Tube(P(0,fret+.011f,.011f),P(0,fret+.011f,.0125f),.0036f,cream,china,6,-1,true);
                }
                for(int i=0;i<6;i++){
                    float s=(i-2.5f)*.009f;
                    Tube(P(s*1.43f,.158f,.016f),P(s,.915f,.015f),.00065f,cream,gold,4);
                }
            }
            public static void Pair(float u,float w,bool left){
                V p=new V(u,0,w),table=p+y*.748f;
                Bentwood(p-x*.641f+z*(left?.047f:-.09f),left?66:89,walnut);
                Bentwood(p+x*.635f+z*(left?-.089f:.13f),left?-93:-114,honey);
                Disk(p,.212f,.026f,iron,steel,22,.188f);
                Disk(p+y*.026f,.141f,.076f,iron,steel,16,.046f);
                Disk(p+y*.098f,.038f,.554f,iron,steel,12,.025f);
                Disk(p+y*.641f,.04f,.061f,iron,steel,14,.132f);
                foreach(float h in new[]{.107f,.135f,.619f})Disk(p+y*h,.045f,.013f,rim,gold,12);
                Disk(p+y*.70f,.37f,.041f,walnut,timber,36,.385f);
                Disk(p+y*.741f,.381f,.007f,0xe2ccad,1161,36);
                Band(table,x*.381f,z*.381f,.006f,rim,gold,34);
                Espresso(table+x*.186f+z*.101f,1);
                if(!left)Espresso(table-x*.183f-z*.14f,-1);
                Posy(table-z*.134f+x*.06f,left);
                Book(table-x*.154f+z*.105f,16,0x743528);
                Book(table-x*.152f+z*.096f+y*.036f,-8,left?0x295e55:0x973b29);
                if(left)Folk(new V(-2.617f,.0335f,1.337f));
            }
        }
    }
  }
}
