using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Spore {
            // Each frontage is an instrument. Keep the brick walls and fire escapes
            // visible through the scrollwork; the whole layer can fade independently.
            public static void Fable(int side,int id,float w){
                new FancifulFront(side,id,w).Build();
            }

            sealed class FancifulFront {
                const int silk=1150,metalwork=1151,bloom=1152,light=1153,brass=1170,oil=1171;
                const int gold=0xffbf37,lemon=0xffeb84,ochre=0xba5416,cream=0xfff2cb,ink=0x170e37,
                    coral=0xff3b38,rose=0xfc1373,iris=0x663ce0,mint=0x30fcd3,blue=0x1746ad;
                static readonly V x=V.right,y=V.up,z=V.forward;
                const float turn=PI*2;
                readonly float half;
                readonly int side,id,coat,lining;
                public FancifulFront(int s,int i,float width){
                    side=s;id=i;half=width*.5f-.048f;
                    int[] c={0x009baf,0xbd2156,0x7b23bb,0x00755d,0xf94d1a,0x752cb6,0xec4729,0x053eba,0xe32c87,0x127aaf};
                    int k=id+(side==1?5:0);
                    coat=c[k];lining=c[(k+3)%10];
                }
                static V Ray(float t)=>x*Cos(t)+y*Sin(t);
                static V Cubic(V a,V b,V c,V d,float t){
                    float v=1-t;
                    return a*v*v*v+3*b*v*v*t+3*c*v*t*t+d*t*t*t;
                }
                // Parallel transport avoids the pinches and discontinuities a fixed
                // up vector would introduce in the long bends of a wind instrument.
                static void Reed(System.Func<float,V> path,float radius,int shade,int kind=brass,int steps=18,int sides=7,float taper=1){
                    V across=V.zero;
                    for(int i=0;i<=steps;i++){
                        float t=i/(float)steps;
                        V p=path(t),dir=(path(Min(t+.003f,1))-path(Max(0,t-.003f))).normalized;
                        if(i==0)across=V.Cross(dir,Abs(dir.z)>.93f?x:z).normalized;
                        V up=V.Cross(dir,across).normalized;
                        across=V.Cross(up,dir);
                        int a=pts.Count;
                        for(int j=0;j<sides;j++){
                            float u=j*turn/sides;
                            V n=across*Cos(u)+up*Sin(u);
                            Pt(p+n*radius*Lerp(1,taper,t),n,shade,kind);
                        }
                        if(i==0)continue;
                        for(int j=0;j<sides;j++){
                            int s=a+j,e=a+(j+1)%sides;
                            Tri(s-sides,e-sides,e);Tri(s-sides,e,s);
                        }
                    }
                }
                static void LoopAt(V p,V u,V v,float r,int c,int k=brass,int steps=32)
                    =>Reed(f=>p+u*Cos(turn*f)+v*Sin(turn*f),r,c,k,steps,5);
                static void Coin(V p,V n,float r,float h,int c,int k=metalwork,int count=28)
                    =>Tube(p-h*n,p,r,c,k,count,-1,true);
                static void Foil(V foot,V reach,V halfWidth,V bow,int c,int edge){
                    V lastA=foot,lastB=foot,lastC=foot;
                    for(int j=1;j<=7;j++){
                        float f=j/7f,arch=Sin(f*PI);
                        V mid=foot+reach*f+bow*(.8f*arch+.31f*f);
                        V a=mid-halfWidth*(arch+.016f)-bow*.48f*arch;
                        V b=mid+halfWidth*(arch+.016f)-bow*.48f*arch;
                        int hue=j==7?edge:Tone(c,.53f+.53f*f);
                        if(j==1){Face(foot,a,mid,hue,bloom);Face(foot,mid,b,hue,bloom);}
                        else{
                            Quad(lastA,a,mid,lastC,hue,bloom);
                            Quad(lastC,mid,b,lastB,j>4?edge:Tone(c,.84f),bloom);
                        }
                        lastA=a;lastB=b;lastC=mid;
                    }
                }
                void Flourish(int s,float h,float r,float depth,bool hanging){
                    V o=new V(s*(half-r-.168f),h,depth);
                    V Curl(float f){
                        float angle=(hanging?-1:1)*f*turn*1.31f;
                        return o+(x*s*Cos(angle)+y*Sin(angle))*r*(1-.882f*f)+z*.198f*Sin(f*3.7f);
                    }
                    Reed(Curl,.086f,gold,brass,25,6,.296f);
                    Reed(t=>Curl(t)+z*.078f,.024f,mint,light,24,4,.333f);
                    Coin(Curl(1)+z*.058f,z,.122f,.097f,rose,oil,12);
                    for(int j=0;j<6;j++){
                        float f=.116f+.06f*j;
                        V p=Curl(f),d=(p-o).normalized;
                        V u=V.Cross(z,d).normalized;
                        Foil(p,d*r*.322f+u*r*.257f,u*r*.096f,z*.132f,j%2==0?lining:coat,lemon);
                    }
                }
                void Arch(){
                    // Continuous architrave narrowing to a fan of ebony and ivory
                    // keys above the shops. The crown and scallop vary along the block.
                    float jump=id==2?1.415f:id==4?.876f:.492f;
                    V Lintel(float t){
                        float p=t*PI;
                        return new V((2*t-1)*(half-.136f),3.927f+jump*Sin(p)+.19f*Sin((id%2==0?3:5)*p),1.343f+.382f*Sin(p));
                    }
                    Reed(Lintel,.17f,coat,silk,40,9);
                    Reed(f=>Lintel(f)+z*.139f+y*.119f,.042f,lemon,brass,40,6);
                    Reed(f=>Lintel(f)+z*.142f-y*.116f,.038f,gold,brass,40,6);
                    int keys=7*Max(3,FloorToInt(half*1.44f));
                    for(int j=0;j<keys;j++){
                        float t=(j+.5f)/keys;
                        V p=Lintel(t),q=Lintel((j+1f)/keys);
                        V a=(q-p).normalized,b=V.Cross(z,a);
                        float l=.13f+.058f*Cos(t*PI*6);
                        PlainBox(p+z*.218f,(q-p)*.902f,b*l,z*.057f,j%7==0?0xffc479:cream,metalwork);
                        if(j%7!=2&&j%7!=6)PlainBox(q+z*.29f+b*l*.44f,(q-p)*.451f,b*l*.64f,z*.051f,ink,metalwork);
                    }
                    for(int s=-1;s<=1;s+=2){
                        V Start(float h)=>new V(s*(half-.204f),h,.049f);
                        V p=Lintel(s<0?0:1);
                        Reed(t=>Cubic(Start(3.731f),Start(3.96f)+z*.841f,p-z*.341f,p,t),.144f,ochre,brass,8);
                        V Vine(float f)=>new V(s*(half-.198f-.084f*Sin(12*f)),Lerp(p.y,11.38f,f),1.31f+.227f*Sin(f*12));
                        Reed(Vine,.087f,gold,brass,21,6,.42f);
                        Reed(f=>Vine(f)+x*.092f*Cos(f*turn*4)+z*.092f*Sin(f*turn*4),.037f,lining,oil,41,4);
                        for(int j=0;j<3;j++){
                            V a=Vine(j*.389f+.12f);
                            Tube(a,a-z*a.z,.066f,ochre,brass);
                        }
                        float rad=Min(.915f,half*.285f);
                        Flourish(s,5.29f+.197f*side*s,rad*.716f,1.59f,false);
                        Flourish(s,9.1f+.34f*Sin(id+s),rad,1.429f,true);
                    }
                }
                void Record(V p,V n,float r,int label,bool needle=false){
                    V u=V.Cross(y,n).normalized,v=V.Cross(n,u);
                    Coin(p,n,r,r*.093f,ink,metalwork,44);
                    LoopAt(p,u*r,v*r,r*.043f,gold,brass,42);
                    for(int j=0;j<5;j++){
                        float a=r*(.43f+j*.106f);
                        LoopAt(p+n*.013f,u*a,v*a,.009f,j%2==0?0x413082:0x2c526c,oil,36);
                    }
                    Coin(p+n*.034f,n,.353f*r,.035f,label,silk);
                    Coin(p+n*.055f,n,.099f*r,.027f,lemon,brass,12);
                    Coin(p+n*.064f,n,.043f*r,.017f,ink,metalwork,10);
                    for(int k=0;k<2;k++){
                        V Radial(float a,float len)=>p+(u*Cos(a)+v*Sin(a))*len*r+n*.018f;
                        float a=PI*(k+.217f);
                        Quad(Radial(a,.37f),Radial(a,.964f),Radial(a+.136f,.964f),Radial(a+.136f,.37f),0x6d4f99,oil);
                    }
                    if(!needle)return;
                    V pivot=p+u*(r*.89f)+v*(r*.611f);
                    Coin(pivot+n*.102f,n,r*.141f,.218f,gold,brass,16);
                    V tip=p+u*(r*.392f)-v*(r*.376f)+n*.096f;
                    Reed(t=>Cubic(pivot+n*.11f,pivot-v*r*.35f+n*.25f,tip+u*r*.314f,tip,t),.032f,cream,brass,16);
                    PlainBox(tip,u*.124f,v*.066f,n*.064f,coral,silk);
                }
                void Eye(V p,V n,float r,bool sun){
                    V u=V.Cross(y,n).normalized,v=V.Cross(n,u);
                    V Lid(float f,float sign){
                        float t=f*PI;
                        return p-u*r*Cos(t)+v*sign*Sin(t)*(.415f*r)+n*(.108f*r*Sin(t));
                    }
                    for(int i=0;i<32;i++){
                        float a=i/32f,b=(i+1f)/32;
                        if(i==0)Face(Lid(a,-1),Lid(b,-1),Lid(b,1),cream,metalwork);
                        else if(i==31)Face(Lid(a,-1),Lid(b,-1),Lid(a,1),cream,metalwork);
                        else Quad(Lid(a,-1),Lid(b,-1),Lid(b,1),Lid(a,1),cream,metalwork);
                    }
                    foreach(int s in new[]{-1,1}){
                        Reed(f=>Lid(f,s),.07f,ink,silk,24);
                        Reed(f=>Lid(f,s)+v*s*.089f,.044f,gold,brass,24);
                        int count=s==1?15:11;
                        for(int j=1;j<count;j++){
                            float t=j*PI/count;
                            V d=v*Sin(t)*s-u*Cos(t),a=Lid((float)j/count,s);
                            float len=r*(sun?.71f:.333f)*(j%2==0?1:.653f);
                            Foil(a,d*len,u*(r*.073f),n*.147f,j%2==0?lining:coat,lemon);
                            if(j%2==0)Coin(a+d*len+n*.064f,n,r*.038f,.049f,lemon,light,9);
                        }
                    }
                    V q=p+n*(r*.149f);
                    Coin(q,n,.414f*r,.101f,ink,silk);
                    Coin(q+n*.02f,n,.371f*r,.042f,mint,oil);
                    for(int j=0;j<28;j++){
                        V d=(u*Cos(j*turn/28)+v*Sin(j*turn/28))*r;
                        Tube(q+n*.029f+d*.199f,q+n*.031f+d*.347f,.015f,j%2==0?blue:gold,brass,5);
                    }
                    Coin(q+n*.049f,n,.23f*r,.038f,ink,metalwork);
                    Coin(q+n*.077f+(-u+v)*r*.105f,n,r*.087f,.033f,cream,light,14);
                }
                // The trumpet throat opens into a fluted corolla. Its ribs keep
                // twisting after they leave the rolled edge, turning into petals.
                void Horn(V p,V n,float r,int lobes,int color,bool pupil){
                    V u=V.Cross(y,n).normalized,v=V.Cross(n,u);
                    V D(float a)=>u*Cos(a)+v*Sin(a);
                    V At(float f,float a){
                        float t=a+.42f*f;
                        float lobe=Cos(a*lobes);
                        float spread=.108f+.134f*f+.712f*Pow(f,3.6f);
                        return p+n*r*((f-1)*1.26f+.074f*lobe*f*f)+D(t)*r*spread*(1+.107f*lobe*f*f);
                    }
                    int count=lobes*5;
                    for(int i=0;i<count;i++){
                        float a=turn*i/count,b=turn*(i+1)/count;
                        for(int j=0;j<11;j++){
                            float t=j/11f,h=(j+1)/11f;
                            int hue=i%5==0?gold:i%5==1?lemon:i%5==2?color:i%5==3?lining:gold;
                            Quad(At(t,a),At(h,a),At(h,b),At(t,b),Tone(hue,.27f+.76f*Pow(t,.82f)),i%5<2?brass:oil);
                        }
                    }
                    Reed(f=>At(1,f*turn),r*.032f,lemon,brass,count,6);
                    for(int j=0;j<lobes;j++){
                        float t=j*turn/lobes;
                        V d=D(t+.42f),w=D(t+.42f+PI*.5f);
                        V foot=At(.89f,t);
                        Foil(foot,d*(r*.505f)+w*r*.223f-n*.065f,w*r*.207f,n*r*.379f,j%2==0?color:lining,gold);
                        if(j%2==0){
                            V tip=foot+d*r*.594f-w*r*.153f+n*r*.071f;
                            Reed(f=>Cubic(foot,foot+n*r*.327f,tip+n*r*.266f,tip,f),.018f,gold,brass,9,5);
                            Coin(tip,n,r*.062f,.076f,mint,light,9);
                        }
                    }
                    if(pupil)Eye(p-n*r*.123f,n,r*.533f,false);
                    else{
                        Coin(p-n*r*.769f,n,.183f*r,.083f,ink,metalwork);
                        LoopAt(p-n*r*.659f,u*r*.219f,v*r*.219f,.032f,gold);
                    }
                }
                void Organ(int type){
                    int pipes=half>3.45f?11:9;
                    float dx=(half-.174f)*2/pipes;
                    for(int j=0;j<pipes;j++){
                        float f=2*(j+.5f)/pipes-1;
                        float u=f*(half-.167f);
                        float r=Min(.224f,.386f*dx);
                        float top=type==0?10.73f+3.8f*(1-Abs(f)):type==1?10.7f+3.38f*Abs(f):
                            11.2f+1.61f*(1+Cos(PI*(f+.315f*side)));
                        if(id==3)top=10.44f+3.69f*Pow(Abs(Sin(f*PI)),1.66f);
                        if(id==0)top=11.1f+1.246f*(1+f*side);
                        top+=(j%2==0?.417f:.053f);
                        V heel=new V(u*.72f,8.13f,.26f);
                        V toe=new V(u,9.71f+.5f*Abs(f),.992f);
                        V lip=new V(u,top,1.066f);
                        var c=j%3==1?coat:j%3==2?gold:0xe67a26;
                        Reed(t=>Cubic(heel,heel+y*.66f,toe-y*.58f,toe,t),r,c,brass,7,8,.974f);
                        Tube(toe,lip,r,c,brass,10);
                        Tube(lip,lip+y*r*.393f,r*1.12f,lemon,brass,10,r*1.27f,true);
                        Tube(lip+y*r*.394f,lip+y*r*.401f,r*.934f,ink,metalwork,10,-1,true);
                        V mid=lip-y*.633f;
                        for(int k=0;k<3;k++){
                            V band=mid+y*(.275f*k);
                            Tube(band,band+y*.074f,r*1.121f,k==1?lining:gold,brass,10);
                        }
                        PlainBox(mid+y*.164f+z*r,x*r*.56f,y*.127f,z*.012f,ink,metalwork);
                        if(j%2==0){
                            V tip=lip+y*(r+.457f);
                            Tube(lip,tip,.033f,gold,brass);
                            Foil(lip+y*.119f,y*.561f+x*.182f,x*.126f,z*.161f,lining,lemon);
                            Coin(tip+z*.076f,z,.095f,.126f,lemon,light,10);
                        }
                    }
                    Reed(t=>new V((2*t-1)*(half-.193f),9.638f+.473f*Sin(PI*t),1.302f),.105f,ochre,brass,28);
                }
                void Sax(int s){
                    // One sweeping bent tube with a bank of pads and a separate
                    // key rod. It climbs directly out of the arch of piano keys.
                    V heel=new V(-s*.12f,5.373f,1.721f),foot=new V(-s*half*.36f,7.74f,1.528f);
                    V crest=new V(s*half*.336f,7.21f,2.297f);
                    V axis=new V(-side*.487f,-.332f,1).normalized;
                    float r=Min(1.312f,half*.454f);
                    V throat=crest-axis*r*1.26f;
                    V Main(float f)=>Cubic(foot,foot-y*1.92f,heel-s*x*1.217f,heel,f);
                    Reed(Main,.146f,gold,brass,29,12,1.42f);
                    Reed(f=>Cubic(heel,heel+s*x*1.483f,throat-axis*.976f,throat,f),.205f,gold,brass,26,12,.708f);
                    Reed(f=>Main(f)+x*.237f*s+z*.116f,.027f,cream,brass,21);
                    for(int j=0;j<8;j++){
                        V p=Main(j*.088f+.041f);
                        V q=p+x*s*.224f+z*.21f;
                        Tube(p,q,.033f,ochre,brass);
                        Coin(q,z,j%2==0?.143f:.106f,.06f,ochre,brass,14);
                        Coin(q+z*.027f,z,j%2==0?.106f:.077f,.034f,cream,metalwork,14);
                    }
                    V mouth=new V(s*.195f,9.469f,1.42f);
                    Reed(f=>Cubic(foot,foot+y*1.13f,mouth-x*s*1.16f,mouth,f),.147f,gold,brass,17,9,.416f);
                    Tube(mouth,mouth+x*s*.491f+y*.086f,.092f,ink,metalwork,10,.039f,true);
                    Horn(crest,axis,r,11,coral,false);
                    Record(new V(-s*.361f,8.935f,1.671f),new V(-side*.46f,-.18f,1).normalized,.574f,rose);
                }
                void Duet(int s){
                    for(int k=-1;k<=1;k+=2){
                        float r=Min(k==s?1.174f:.963f,half*.389f);
                        V p=new V(k*half*.411f,7.305f+.986f*k*s,2.271f);
                        V n=new V(k*.34f-side*.236f,-.312f,1).normalized;
                        V a=new V(-k*half*.391f,4.286f,1.4f);
                        V b=p-n*r*1.26f;
                        V Path(float f)=>Cubic(a,a+y*2.112f+x*k*half*.893f,b-n*1.26f,b,f);
                        Reed(Path,.084f,gold,brass,27,8,1.477f);
                        Reed(t=>Path(t)+z*.128f,.027f,mint,light,27,5,.28f);
                        Horn(p,n,r,k==1?9:12,k==1?rose:iris,k==s);
                    }
                }
                void Phonograph(){
                    V tilt=new V(-side*.46f,-.281f,1).normalized;
                    float r=Min(1.92f,.458f*half);
                    V p=new V(-.066f*half,6.887f,1.983f);
                    for(int s=-1;s<=1;s+=2){
                        V q=p+x*s*half*.507f+y*s*.845f-z*.587f;
                        Record(q,new V(-side*.37f,.113f*s,1).normalized,r*.623f,s==1?mint:coral);
                        Reed(t=>Cubic(q,q+y*1.66f,p+s*x*half*.351f+y*3.45f,p+y*3.44f,t),.074f,gold,brass,22);
                    }
                    Record(p,tilt,r,rose,true);
                    Horn(new V(.11f,9.612f,2.238f),tilt,1.014f,12,rose,false);
                }
                void Peacock(bool rays){
                    float r=Min(1.637f,half*.451f);
                    V p=new V(0,6.988f,1.866f);
                    V n=new V(-side*.286f,-.238f,1).normalized;
                    V a=V.Cross(y,n).normalized,b=V.Cross(n,a);
                    for(int j=0;j<21;j++){
                        float t=(j+1)*PI/22;
                        V d=a*Cos(t)+b*Sin(t),v=a*Sin(t)-b*Cos(t);
                        float len=r*(1.47f+.83f*Sin(t)+.201f*Cos(j*PI));
                        V end=d*len+x*.21f*side;
                        Foil(p-n*.367f,end,v*r*.196f,n*.286f,j%2==0?coat:lining,j%2==0?rose:mint);
                        V q=p+end*.856f-n*.166f;
                        Coin(q,n,r*.121f,.082f,lemon,brass,14);
                        Coin(q+n*.014f,n,r*.098f,.024f,ink,silk,12);
                        Coin(q+n*.032f,n,r*.044f,.022f,j%2==0?mint:rose,light,10);
                    }
                    for(int k=0;k<3;k++){
                        V ArchPoint(float t)=>p+(a*Cos(t*PI)+b*1.224f*Sin(t*PI))*(r*(1.177f+.095f*k))-n*.061f;
                        Reed(ArchPoint,.038f,k==1?cream:gold,k==1?light:brass,34,6);
                    }
                    Eye(p+n*.122f,n,r,rays);
                    for(int s=-1;s<=1;s+=2){
                        V hanger=p+a*s*.676f*r;
                        for(int j=0;j<3;j++){
                            V top=hanger+a*s*.136f*j-b*r*.285f;
                            V tip=top-y*(.763f+.226f*Cos(j*3.11f));
                            Tube(top,tip,.016f,gold,brass,6);
                            Tube(tip,tip-y*.155f,.021f,mint,oil,7,.104f);
                            Tube(tip-y*.155f,tip-y*.311f,.104f,lining,oil,7,.013f);
                        }
                    }
                }
                public void Build(){
                    Arch();
                    if(id==1&&side<0){Organ(1);Phonograph();}
                    else if(id==1){Organ(0);Peacock(false);}
                    else if(id==2){Organ(side==1?1:2);Sax(side);}
                    else if(id==3){Organ(2);Duet(side);}
                    else if(id==4&&side<0){Organ(0);Peacock(true);}
                    else if(id==4){Organ(1);Duet(-side);}
                    else if(side>0){Organ(2);Phonograph();}
                    else{Organ(0);Sax(-side);}
                }
            }
        }
    }
}
