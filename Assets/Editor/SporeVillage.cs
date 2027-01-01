using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Spore {
            // Local frontage coordinates, in metres. The shop below the
            // apartments, the shop sign and the stoop belong to the caller.
            public static void VillageUpper(int side,int id,float w){
                var was=Random.state;
                int house=id+(side>0?5:0);
                try{
                    Random.InitState(1947108+house*197);
                    Village.Raise(house,w);
                }finally{Random.state=was;}
            }
            static class Village {
                const int brick=1160,stone=1161,iron=1162,timber=1163,window=144,lit=1164,
                    calico=1165,leaf=1102,bloom=1130;
                const int black=0x23242a,ironwork=0x343434,bronze=0x765444,verde=0x40796c,
                    bone=0xe7d3ab,cream=0xffe9be,ochre=0xe99c37,red=0xcf4732,blue=0x2c6385;
                static readonly V X=V.right,Y=V.up,Z=V.forward;
                static readonly int[] floors={2,3,4,3,2,3,4,2,3,2};
                static readonly int[] clay={0xb96a45,0x9c4935,0x994530,0xc4885c,0xa33e27,
                    0xa74433,0x894838,0xc57754,0x954631,0xb56449};
                static readonly int[] trim={0xe2c999,0xc8946f,0xb98b78,0xe8c89b,0xd3936e,
                    0xe2b68e,0xb78b6e,0xffdba2,0xbd8268,0xf0c698};
                static readonly int[] paint={0x456c5a,0x345450,0x313536,0x803833,0x328e80,
                    0x1e5040,0x484349,0x517996,0x422926,0x396d64};
                static void Bar(V a,V b,float radius=.017f,int tint=ironwork,int k=iron,int sides=6)
                    =>Tube(a,b,radius,tint,k,sides);
                static void Rail(float x,float y,float z,float w,float h,float d,int c=ironwork)
                    =>B(x,y,z,w,h,d,c,iron);

                // Actual masonry reveals. The rectangle of glass sits 24 cm
                // behind the face, clear of the drip mould and the sash frame.
                static void Drape(float x,float y,float w,float h,int side,int tint,float open){
                    V Point(float u,float t){
                        float fold=Sin(33*u+.49f*Sin(t*5));
                        float width=w*open*(.96f-.45f*Sin(t*PI)+.14f*Cos(t*8));
                        return new V(x+side*(w*.5f-u*width),y+h*t-.025f*(1-t)*fold,
                            -.202f+.013f*fold+.028f*Sin(t*PI));
                    }
                    for(int j=0;j<19;j++){
                        float u=j/19f,v=(j+1)/19f;
                        int c=Tone(tint,.79f+.189f*Sin(u*33)+.086f*Cos(u*51));
                        for(int i=0;i<5;i++){
                            float t=i*.2f,s=t+.2f;
                            Quad(Point(u,t),Point(v,t),Point(v,s),Point(u,s),c,calico);
                        }
                    }
                }
                static void Moulding(float x,float y,float w,int house,int type){
                    int c=trim[house];
                    if(type==1||type==3){
                        float rise=type==1?.244f:.116f;
                        // Wedge-shaped stones with a slightly proud keystone.
                        V Arc(float t,float h,float z)=>new V(x+(2*t-1)*(w*.5f+h*.09f),
                            y+rise*4*t*(1-t)+h*.197f,z);
                        for(int i=0;i<11;i++){
                            float a=(i+.022f)/11,b=(i+.978f)/11;
                            int col=i==5?c:Tone(type==1?clay[house]:c,R(.78f,1.23f));
                            float z=i==5?.177f:.092f;
                            Quad(Arc(a,0,z),Arc(b,0,z),Arc(b,1,z),Arc(a,1,z),col,i==5?stone:brick);
                            Quad(Arc(a,0,-.02f),Arc(b,0,-.02f),Arc(b,0,z),Arc(a,0,z),Tone(col,.71f),stone);
                            Quad(Arc(b,1,z),Arc(a,1,z),Arc(a,1,-.02f),Arc(b,1,-.02f),col,stone);
                            Quad(Arc(a,0,z),Arc(a,1,z),Arc(a,1,-.02f),Arc(a,0,-.02f),col,stone);
                            Quad(Arc(b,0,z),Arc(b,1,z),Arc(b,1,-.02f),Arc(b,0,-.02f),col,stone);
                            float r=w*.5f;
                            Quad(new V(x-r+a*w,y-.013f,.016f),new V(x-r+b*w,y-.013f,.016f),
                                Arc(b,0,.016f),Arc(a,0,.016f),Tone(c,.72f),stone);
                        }
                        if(type==1)B(x,y+.097f,.043f,.062f,.209f,.13f,paint[house],timber);
                    }else{
                        B(x,y+.087f,.013f,w+.236f,.205f,.232f,c,stone);
                        B(x,y+.21f,.094f,w+.348f,.075f,.268f,Tone(c,1.1f),stone);
                        B(x,y+.148f,.112f,w+.28f,.044f,.139f,Tone(c,.82f),stone);
                        if(type==0){
                            for(int s=-1;s<=1;s+=2){
                                float u=x+s*(w*.5f+.063f);
                                B(u,y-.064f,.067f,.127f,.168f,.167f,Tone(c,.86f),stone);
                                B(u,y-.135f,.067f,.148f,.035f,.186f,c,stone);
                                Tube(new V(u,y+.067f,.121f),new V(u,y+.067f,.157f),
                                    .054f,Tone(c,.77f),stone,9,.032f,true);
                            }
                        }
                    }
                }
                static void Geraniums(float x,float y,float w,int count){
                    int c=Pick(0xb85331,0x37635e,0xad603d,0x365375);
                    B(x,y+.058f,.121f,w,.172f,.282f,c,timber);
                    B(x,y+.142f,.125f,w+.046f,.035f,.31f,Tone(c,1.26f),timber);
                    B(x,y+.155f,.121f,w-.039f,.014f,.247f,0x483228,timber);
                    for(int s=-1;s<=1;s+=2){
                        float u=x+s*w*.37f;
                        Rail(u,y-.06f,.145f,.035f,.043f,.31f);
                        Rail(u,y+.006f,.287f,.036f,.173f,.027f);
                    }
                    int tint=Pick(0xfc784c,0xf65650,0xfd628a,0xf2ce5a,0xefe3d2);
                    for(int j=0;j<count;j++){
                        float baseX=x+w*((j+.5f)/count-.5f);
                        V a=new V(baseX,y+.148f,R(.068f,.201f));
                        V top=a+new V(R(-.053f,.053f),R(.119f,.376f),R(.02f,.195f));
                        Bar(a,top,.009f,0x497033,leaf,4);
                        for(int k=0;k<9;k++){
                            float angle=j+2.39996f*k;
                            V d=X*Cos(angle)+Z*Sin(angle);
                            V q=V.Lerp(a,top,k*.091f),b=q+d*R(.077f,.142f)+Y*R(-.048f,.086f);
                            V m=(q+b)*.5f+Y*.038f,u=V.Cross(Y,d)*.053f;
                            Quad(q,m+u,b,m-u,Pick(0x67934b,0x4f8439,0x366442),leaf);
                        }
                        for(int k=0;k<7;k++){
                            float t=k*2.39996f;
                            V d=(X*Cos(t)+Y*Sin(t))*.064f,s=(X*Sin(t)-Y*Cos(t))*.024f;
                            Quad(top,top+d*.6f+s,top+d+Z*.036f,top+d*.6f-s,Tone(tint,R(.8f,1.17f)),bloom);
                        }
                    }
                }
                static void Sash(float x,float y,float w,float h,int house,int row,int bay,bool landing){
                    float lo=x-w*.5f,hi=x+w*.5f;
                    int type=house%4,frame=type==2?paint[house]:house==4?verde:bone;
                    bool warm=R()<.219f;
                    int col=warm?Pick(0xe7ac61,0xefbc79,0xe1a264):Pick(0x19262d,0x222531,0x2b383b,0x283742);
                    Quad(new V(lo,y,-.245f),new V(hi,y,-.245f),new V(hi,y+h,-.245f),new V(lo,y+h,-.245f),
                        col,warm?lit:window,Z);
                    float centre=y+h*.5f;
                    bool blinds=R()<.28f;
                    if(blinds){
                        int count=Random.Range(3,13);
                        int shade=Pick(0x997962,0x9b886d,0xb78b58,0xad967f);
                        B(x,y+h-count*.0275f,-.216f,w,.055f*count,.019f,Tone(shade,.71f),timber);
                        for(int j=0;j<count;j++)
                            B(x,y+h-.029f-j*.055f,-.189f,w-.018f,.041f,.025f,shade,timber);
                        Bar(new V(lo+.14f,y+h,-.163f),new V(lo+.14f,y+h-count*.055f-.18f,-.163f),.007f,bone,calico,4);
                    }else if(R()<.64f){
                        int tint=Pick(0xe5cdb7,0xde9969,0x779b87,0x9d5556,0xdfdaba);
                        Drape(x,y+.08f,w,h-.14f,1,tint,R(.13f,.34f));
                        Drape(x,y+.08f,w,h-.14f,-1,tint,R(.12f,.44f));
                    }
                    for(int s=-1;s<=1;s+=2){
                        float u=x+s*(w*.5f-.036f);
                        B(u,centre,-.132f,.081f,h,.171f,Tone(frame,.87f),timber);
                        B(x,centre+s*(h*.5f-.036f),-.105f,w,.072f,.101f,frame,timber);
                        B(u-s*.041f,centre,-.089f,.026f,h-.043f,.083f,frame,timber);
                        if(type==0||type==3)B(u+s*.087f,centre,.017f,.101f,h+.023f,.104f,trim[house],stone);
                    }
                    B(x,centre,-.091f,w,.086f,.128f,frame,timber);
                    B(x,centre+.044f,-.119f,w,.026f,.064f,0x503d31,timber);
                    int lites=type==2?3:2;
                    if(type!=1||row==0)for(int i=1;i<lites;i++)
                        B(lo+w*i/lites,centre,-.115f,.031f,h-.063f,.05f,frame,timber);
                    if(type==2||type==0)for(int s=-1;s<=1;s+=2)
                        B(x,centre+s*h*.238f,-.119f,w-.058f,.031f,.047f,frame,timber);
                    B(x,y-.064f,.007f,w+.262f,.132f,.46f,trim[house],stone);
                    B(x,y-.129f,.074f,w+.197f,.051f,.242f,Tone(trim[house],.72f),stone);
                    Moulding(x,y+h,w,house,type);
                    if(row==0&&bay==(house%2)||R()<(landing?.15f:.24f))
                        Geraniums(x,y+.016f,w*.77f,Random.Range(5,10));
                }

                static void Hanging(float x,float y,float z,float w,float len,int design){
                    // Worn cotton thrown over an iron rail. Each radial motif
                    // follows the surface folds rather than floating over them.
                    V Point(float u,float v){
                        float a=Sin(19*u+1.3f*Sin(v*2.5f))+Cos(33*u+.5f*Cos(5*v));
                        return new V(x+w*(u-.5f)+.029f*Sin(7*v)*v,y-v*len+.033f*v*a,
                            z+.016f*a+.038f*v*v);
                    }
                    int[] tints=design==0?new[]{0x7e2363,0xc4365b,0xef7c3d,0xf8ce6d,0xeb6755,0x592966}:
                        new[]{0x22435b,0x38b4a4,0xe9c584,0xe9584a,0xf9ddaf,0x597982};
                    const int nx=28,ny=24;
                    for(int i=0;i<nx;i++)for(int j=0;j<ny;j++){
                        float u=i/(float)nx,v=j/(float)ny,a=u+1f/nx,b=v+1f/ny;
                        float du=u-.49f,dv=v-.484f,angle=Atan2(dv,du);
                        float r=Sqrt(du*du+dv*dv);
                        int band=FloorToInt(22*r+.83f*Sin(8*angle+r*11)+.42f*Cos(14*angle)+2)%6;
                        int col=i==0||i==nx-1||j==0||j==ny-1?tints[2]:tints[band];
                        Quad(Point(u,v),Point(u,b),Point(a,b),Point(a,v),col,calico);
                        if(j==ny-1){
                            V p=Point(u,b);
                            Face(p,p-Y*R(.042f,.142f)+Z*.011f,p+X*.018f,cream,calico);
                        }
                    }
                }
                static void Escape(float x,float deck,float width,float pitch,int row,int house,bool top){
                    const float nose=1.018f;
                    float l=x-width*.5f,r=x+width*.5f;
                    // Grated landings with kick plates and diagonal brackets.
                    for(int i=0;i<14;i++)Rail(x,deck,.044f+i*.073f,width,.029f,.037f,black);
                    Rail(x,deck-.038f,nose,width+.078f,.132f,.048f);
                    for(int i=0;i<=4;i++){
                        float u=Lerp(l,r,i*.25f);
                        Rail(u,deck-.076f,.504f,.047f,.091f,1.055f);
                        float bracket=row==0?.221f:.633f;
                        if(i!=2)Bar(new V(u,deck-bracket,.011f),new V(u,deck-.098f,.898f),.031f,black);
                        B(u,deck-bracket,.017f,.164f,.167f,.063f,ironwork,iron);
                    }
                    for(int s=-1;s<=1;s+=2){
                        float u=x+s*width*.5f;
                        for(int j=0;j<=6;j++)Rail(u,deck+.49f,.045f+.155f*j,.028f,.992f,.03f);
                        Rail(u,deck+.985f,.522f,.057f,.058f,1.032f);
                        Bar(new V(u,deck-.09f,nose),new V(u,deck+1.031f,nose),.037f);
                    }
                    int bars=CeilToInt(width/.139f);
                    for(int i=0;i<=bars;i++){
                        float u=Lerp(l,r,i/(float)bars);
                        Rail(u,deck+.492f,nose,.022f,.991f,.024f);
                        if(i%4!=0)continue;
                        Rail(u,deck+.758f,nose,.039f,.071f,.04f,black);
                        Rail(u,deck+.148f,nose,.046f,.067f,.051f,black);
                    }
                    foreach(float t in new[]{.104f,.831f,.985f})Rail(x,deck+t,nose,width+.053f,.039f,.052f);
                    // A flight of open treads, then a smaller retractable ladder
                    // on the first apartment's landing.
                    int sign=(house+row)%2==0?-1:1;
                    if(!top){
                        float inset=Min(1.135f,width*.5f-.263f);
                        V a=new V(x-sign*inset,deck+.076f,.247f);
                        V b=new V(x+sign*inset,deck+pitch,.247f);
                        for(int j=0;j<2;j++){
                            V offset=Z*(j*.505f);
                            Bar(a+offset,b+offset,.057f,black);
                            Bar(a+offset+Y*.91f,b+offset+Y*.91f,.026f);
                            for(int f=0;f<=5;f++){
                                V p=V.Lerp(a,b,f*.2f)+offset;
                                Bar(p,p+Y*.91f,.021f);
                            }
                        }
                        for(int j=0;j<15;j++){
                            V p=V.Lerp(a,b,j/15f);
                            Rail(p.x,p.y,.5f,.166f,.041f,.56f,Tone(ironwork,1.35f));
                        }
                    }
                    if(row==0){
                        float ax=x+sign*(width*.5f-.443f);
                        for(int i=-1;i<=1;i+=2)Rail(ax+i*.238f,deck+.643f,1.087f,.036f,1.872f,.042f);
                        for(int i=0;i<8;i++)Rail(ax,deck-.239f+i*.242f,1.087f,.483f,.032f,.034f);
                    }
                    if((row==0&&house%2==0)||(row==1&&house%2==1))
                        Hanging(x-sign*width*.218f,deck+1.016f,1.076f,Min(1.06f,width*.401f),.84f,house%2);
                }
                static void Cornice(float w,float y,int house){
                    int c=paint[house],light=Tone(c,1.42f);
                    B(0,y+.23f,-3.5f,w,.46f,7,clay[house],brick);
                    B(0,y+.475f,-3.5f,w,.081f,7,trim[house],stone);
                    B(0,y-.15f,.024f,w,.342f,.216f,c,iron);
                    B(0,y-.336f,.045f,w,.075f,.303f,light,iron);
                    B(0,y-.404f,.018f,w,.064f,.223f,c,iron);
                    B(0,y+.05f,.201f,w,.099f,.499f,Tone(c,.77f),iron);
                    B(0,y+.137f,.211f,w,.081f,.556f,light,iron);
                    B(0,y+.202f,.161f,w,.078f,.525f,c,iron);
                    B(0,y+.255f,.25f,w,.055f,.596f,light,iron);
                    int bays=RoundToInt((w-.4f)/.786f);
                    for(int i=0;i<=bays;i++){
                        float u=(w-.447f)*(i/(float)bays-.5f);
                        B(u,y-.166f,.192f,.146f,.331f,.184f,c,iron);
                        B(u,y-.251f,.211f,.183f,.064f,.226f,light,iron);
                        B(u,y-.053f,.254f,.196f,.098f,.307f,light,iron);
                        Tube(new V(u-.092f,y-.148f,.311f),new V(u+.092f,y-.148f,.311f),.077f,c,iron,10,.077f,true);
                        if(i==bays)continue;
                        float m=u+(w-.447f)/bays*.5f;
                        B(m,y-.165f,.153f,.386f,.141f,.053f,Tone(c,.67f),iron);
                        B(m,y-.165f,.182f,.298f,.092f,.023f,light,iron);
                        Tube(new V(m,y-.165f,.187f),new V(m,y-.165f,.237f),.08f,c,iron,8,.034f,true);
                    }
                }
                static void Tank(V p){
                    const float radius=1.192f;
                    for(int s=-1;s<=1;s+=2){
                        V a=p+X*s*.926f-Z*.861f,b=a+Z*1.722f;
                        Bar(a,a+Y*2,.078f);Bar(b,b+Y*2,.078f);
                        Bar(a,b+Y*1.96f,.043f);Bar(b,a+Y*1.96f,.043f);
                        var u=p+Z*s*.861f-X*.926f;
                        Bar(u,u+X*1.852f+Y*1.86f,.044f);
                        Bar(u+X*1.852f,u+Y*1.86f,.044f);
                        Rail(p.x,p.y+1.984f,p.z+s*.861f,2.504f,.189f,.166f);
                    }
                    V root=p+Y*2.046f;
                    Tube(root,root+Y*2.861f,radius,0x795036,timber,36,radius,true);
                    for(int i=0;i<46;i++){
                        float a=i*2*PI/46,b=(i+.94f)*2*PI/46;
                        V u=root+(X*Cos(a)+Z*Sin(a))*(radius+.015f),v=root+(X*Cos(b)+Z*Sin(b))*(radius+.015f);
                        Quad(u,v,v+Y*2.858f,u+Y*2.858f,Tone(0x996a45,R(.74f,1.15f)),timber);
                    }
                    foreach(float h in new[]{.116f,.296f,.614f,1.026f,1.645f,2.338f,2.756f})
                        Tube(root+Y*h,root+Y*(h+.048f),radius+.034f,black,iron,34);
                    Tube(root+Y*2.835f,root+Y*3.551f,1.374f,0x5c6867,iron,32,.104f,true);
                    for(int s=-1;s<=1;s+=2)Bar(p+Z*1.32f+X*s*.234f,p+Y*5.332f+Z*1.32f+X*s*.234f,.024f);
                    for(int j=0;j<19;j++)
                        Bar(p+Z*1.32f-X*.234f+Y*(.247f+j*.276f),p+Z*1.32f+X*.234f+Y*(.247f+j*.276f),.018f);
                    Bar(p,p+Y*2.09f,.105f);
                }
                static void Roof(float w,float y,int house){
                    Cornice(w,y,house);
                    float top=y+.506f;
                    int s=house%2==0?1:-1;
                    float x=s*(w*.5f-.64f);
                    B(x,top+.609f,-2.74f,.692f,1.294f,1.114f,clay[house],brick);
                    B(x,top+1.272f,-2.74f,.839f,.168f,1.283f,trim[house],stone);
                    for(int i=-1;i<=1;i++){
                        V p=new V(x,top+1.27f,-2.74f+i*.364f);
                        Tube(p,p+Y*.41f,.138f,0xa45131,stone,10,.121f,true);
                        Tube(p+Y*.369f,p+Y*.416f,.149f,0xc76b3d,stone,10);
                    }
                    if(house==1||house==8)Tank(new V(-s*.561f,top,-2.23f));
                    else if(house%3!=1){
                        V p=new V(-s*w*.206f,top,-1.573f);
                        V tip=p+Y*R(2.59f,3.75f);
                        Bar(p,tip,.031f);
                        for(int j=0;j<2;j++){
                            V a=tip-Y*(j*.57f+.18f);
                            V d=(X+Z*(j==0?.41f:-.34f)).normalized,wave=V.Cross(d,Y);
                            Bar(a-d*.94f,a+d*.94f,.016f);
                            for(int k=-3;k<=3;k++){
                                V q=a+d*(k*.274f);
                                Bar(q-wave*(.39f+k*.036f),q+wave*(.39f+k*.036f),.014f);
                            }
                        }
                    }
                }
                public static void Raise(int house,float w){
                    const float baseY=3.57f;
                    float pitch=house%3==1?3.186f:house%3==2?2.875f:3.038f;
                    int rows=floors[house],bays=Clamp(RoundToInt((w-.43f)/2.006f),2,5);
                    float span=(w-.38f)/bays;
                    float aperture=Min(house%4==2?1.582f:1.269f,span*.671f);
                    float roof=baseY+rows*pitch+.199f,half=w*.5f;
                    bool fire=house==1||house==2||house==4||house==5||house==6||house==8;
                    float escapeWidth=Min(w-.756f,span*1.21f+aperture);
                    float escapeX=Sign(house%3-1)*(w-escapeWidth)*.291f;
                    int tint=clay[house];
                    B(0,(baseY+roof)*.5f,-3.674f,w,roof-baseY,6.652f,tint,brick);
                    B(0,baseY+.047f,.011f,w,.093f,.216f,trim[house],stone);
                    for(int j=0;j<rows;j++){
                        float baseLine=baseY+pitch*j;
                        float sill=baseLine+.518f,h=pitch-1.055f;
                        float crown=sill+h;
                        B(0,baseLine+.259f,-.174f,w,.518f,.348f,tint,brick);
                        B(0,crown+.2685f,-.174f,w,.537f,.348f,tint,brick);
                        float previous=-half;
                        for(int i=0;i<bays;i++){
                            float u=(i-(bays-1)*.5f)*span;
                            float end=u-aperture*.5f;
                            B((previous+end)*.5f,sill+h*.5f,-.174f,end-previous,h,.348f,tint,brick);
                            previous=u+aperture*.5f;
                            Sash(u,sill,aperture,h,house,j,i,fire);
                        }
                        B((previous+half)*.5f,sill+h*.5f,-.174f,half-previous,h,.348f,tint,brick);
                        if(fire)Escape(escapeX,sill-.213f,escapeWidth,pitch,j,house,j==rows-1);
                        if(house%4==3||house%4==0){
                            B(0,sill-.054f,.009f,w,.079f,.104f,trim[house],stone);
                            for(int s=-1;s<=1;s+=2)for(int f=0;f<9;f++){
                                float d=f%2==0?.239f:.153f;
                                B(s*(half-d*.5f),baseLine+pitch*(f+.5f)/9,.017f,d,pitch/9-.017f,.085f,
                                    Tone(trim[house],R(.64f,.91f)),stone);
                            }
                        }
                    }
                    B(0,roof-.0995f,-.174f,w,.199f,.348f,tint,brick);
                    V pipe=new V((house%2==0?1:-1)*(half-.139f),baseY,.149f);
                    Bar(pipe,pipe+Y*(roof-baseY-.43f),.057f,paint[house],iron,10);
                    for(int k=0;k<rows*2;k++){
                        V a=pipe+Y*(.263f+k*pitch*.5f);
                        Bar(a,a+Y*.081f,.078f,bronze,iron,9);
                    }
                    Roof(w,roof,house);
                }
            }
        }
    }
}
