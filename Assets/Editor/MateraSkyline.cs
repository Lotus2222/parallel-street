using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Matera {
        static void Skyline(){
            var state=Random.state;
            Random.InitState(19641207);
            try{
                int first=parent.childCount,points=halos.Count;
                Sassi.Build();
                // Leave a band of air between the overlooking terrace and
                // the inhabited slope. Shift the real lamps with their walls.
                var shift=V.forward*15.7f;
                for(int j=first;j<parent.childCount;j++)parent.GetChild(j).position+=shift;
                for(int j=points;j<halos.Count;j++){
                    var g=halos[j];halos[j]=(g.centre+shift,g.radius,g.tint);
                }
                Sassi.Ravine();
                Sassi.WestBend();
            }
            finally{Random.state=state;}
        }

        // The city occupies a fan centred on the belvedere. Streets wind around
        // both shoulders of the Civita. Beyond the ravine, distances and storey
        // heights contract together, so the campanile keeps its slender profile.
        static class Sassi {
            static readonly V X=V.right,Y=V.up,Z=V.forward,O=V.forward*51.2f;
            const int cream=0xe6d4b4,umber=0x6b4d43,dusk=0x211e28,oxide=0x4b3d40;
            const float wing=2.28f;
            static V Out(float a)=>new V(Sin(a),0,Cos(a));
            static V Right(float a)=>new V(Cos(a),0,-Sin(a));
            static float Hill(float x)=>Exp(-x*x);
            static float Rough(float a,float r)=>PerlinNoise(23+r*.066f,63+a*5.8f)-.5f;
            static float Ridge(float a)=>-4.2f+6.92f*Hill((a+.19f)*2.92f)+
                7.84f*Hill((a-.887f)*2.37f)+5.18f*Hill((a+1.248f)*2.64f)+
                4.47f*Hill((Abs(a)-2.117f)*3.23f)+1.09f*Sin(7*a+.381f)
                -10.14f*Hill((a+.815f)*3.79f)+1.776f*Hill((a-.658f)*6.71f);
            static float Contour(float a,float r){
                float top=76+9*Sin(a*4+.52f)+3*Cos(a*8.73f);
                float t=Clamp01((r-16)/(top-16));
                float h=Lerp(-16.1f,Ridge(a),t)+1.56f*Sin(4.22f*a+.63f)*(1-t)
                    +2.23f*Rough(a,r)+1.17f*Rough(a*2.3f,r*2.23f)-Max(0,r-top)*.061f;
                return Lerp(-26.55f,h,SmoothStep(0,1,(r-6)/12));
            }
            static V Ground(float a,float r)=>O+Out(a)*r+Y*Contour(a,r);
            static void Basin(){
                Begin("Matera - Gravina and Murgia");
                const int cols=262,rows=52;
                for(int i=0;i<=cols;i++){
                    float a=Lerp(-wing,wing,i/(float)cols);
                    for(int j=0;j<=rows;j++){
                        float r=j<45?j*2.114f:95+(j-45)*8.21f;
                        V p=Ground(a,r);
                        if(j>45){
                            // The treeless Murgia emerges behind the shoulder
                            // of Caveoso, cut by a ragged limestone escarpment.
                            float fold=Rough(a*1.4f,r)+.31f*Rough(a*6,r*3);
                            float ledge=2.34f+1.26f*Cos(a*8.4f)+fold*1.52f;
                            float valley=Min(Contour(a,93)-5,-2)+4*fold;
                            p.y=Lerp(valley,ledge,SmoothStep(0,1,(j-47)*.25f+fold*.43f));
                        }
                        int c=j>=51?0x897760:j>=48?0x9d8f79:0x8e8070;
                        Pt(p,(Y-Out(a)*.48f).normalized,Tone(c,R(.71f,1.119f)),Tufa);
                        if(i*j>0){
                            int k=pts.Count-1;
                            Tri(k-rows-2,k-rows-1,k);
                            if(j>1)Tri(k-rows-2,k,k-1);
                        }
                    }
                }
                // Low shelves exposed immediately below the parapet.
                for(int i=0;i<184;i++){
                    float a=R(-wing,wing),r=R(4,17);
                    V p=Ground(a,r)-Y*R(.2f,2.3f);
                    Clump(p,R(1,3.2f),R(1,4.1f),Tone(0x90806d,R(.66f,1.09f)),Tufa,7);
                    if(i%3==0)Grove(p+Y*.71f,R(.7f,2.1f));
                }
                Finish(false);
            }

            // Simple faceted crowns occupy gaps in the masonry. The skew between
            // successive rings breaks up the silhouette against the sky.
            static void Clump(V p,float w,float h,int col,int kind,int n=6){
                int first=pts.Count;
                V lean=X*R(-.27f,.27f)*w;
                for(int j=0;j<3;j++)for(int i=0;i<n;i++){
                    V v=Out(2*PI*(i+j*.29f)/n);
                    float f=j==0?-.54f:j==1?.07f:.72f;
                    V q=p+v*(w*R(.76f,1.14f)*(j==0?.48f:j==1?1:.59f))
                        +Y*h*(f+R(-.126f,.116f))+lean*f;
                    Pt(q,(v+Y*f).normalized,Tone(col,R(.81f,1.11f)),kind);
                    if(j>0){
                        int a=first+j*n+i,b=first+j*n+(i+1)%n;
                        Joint(a-n,b-n,b,a);
                    }
                }
                int t=pts.Count;
                Pt(p+Y*h+lean,Y,col,kind);
                for(int i=0;i<n;i++)Tri(t-n+i,t-n+(i+1)%n,t);
            }
            static void Grove(V p,float size){
                int c=Pick(0x364733,0x3c5041,0x55563a,0x414838);
                Tube(p-Y*size*.774f,p+Y*size*.653f,size*.081f,0x584334,Timber,5,size*.038f);
                if(R()<.28f){
                    Clump(p+Y*size*.65f,size*.22f,size*1.34f,c,Greenery);
                    return;
                }
                for(int j=0;j<3;j++){
                    Clump(p+Out(j*2.39f)*(size*.55f)+Y*(size*R(.17f,.64f)),
                        size*.754f,size*R(.51f,.82f),Tone(c,R(.89f,1.21f)),Greenery);
                }
            }
            static void Panel(V p,V u,float w,float h,int c,int k){
                V a=u*(.5f*w),b=Y*(.5f*h);
                Quad(p-a-b,p-a+b,p+a+b,p+a-b,c,k);
            }
            static void Elevation(V foot,V u,float w,float h,int c,int k){
                // The lower courses and the narrow strip under the eaves are
                // sheltered even where the realtime shadow map has ended.
                V left=foot-u*w*.5f;
                for(int j=0;j<4;j++){
                    float y=j==0?0:j==1?h*.34f:j==2?h-.166f:h;
                    float f=j==0?.61f:j==1?.93f:j==2?1f:.653f;
                    V p=left+Y*y,n=V.Cross(Y,u);
                    Pt(p,n,Tone(c,f*.934f),k);Pt(p+u*w,n,Tone(c,f),k);
                    int m=pts.Count-1;
                    if(j>0)Joint(m-3,m-1,m,m-2);
                }
            }
            static void Slab(V p,V u,V v,float w,float h,float d,int c,int k){
                Box(p,u*(.5f*w),Y*(.5f*h),v*(.5f*d),c,k);
            }
            static void Arch(V foot,V u,float w,float h,int c,int k,int segments=6){
                float r=w*.5f;
                V q=foot+Y*(h-r),last=q-u*r;
                Quad(foot-u*r,last,q+u*r,foot+u*r,c,k);
                for(int i=1;i<=segments;i++){
                    float t=PI*i/segments;
                    V next=q+r*(Y*Sin(t)-u*Cos(t));
                    Face(q,last,next,c,k);last=next;
                }
            }
            static void Roof(V p,V u,V v,float w,float d,float rise,int c,int k,int tiles){
                V a=u*w*.5f,b=v*d*.5f,t=p+Y*rise;
                Face(p-a-b,t-b,p+a-b,c,k);Face(p+a+b,t+b,p-a+b,c,k);
                for(int s=-1;s<=1;s+=2){
                    V e=p+s*(a+u*.115f)-Y*.038f,z=s*(b+v*.105f);
                    Quad(t-z,t+z,e+z,e-z,tiles,Clay);
                    Quad(e-z,e+z,e+z-Y*.097f,e-z-Y*.097f,umber,Clay);
                }
            }
            static void Lamp(V p,float radius,int c){
                Panel(p,X,.154f,.212f,c,Flame);
                Glow(p,radius,c);
            }
            // Bake each pool of lamplight into the wall itself. The bright
            // ellipses point down, with little spill above the mounting arm.
            static void GrazingLight(V p,V u,V v,float w,float h,float f){
                float lx=w*f,ly=Min(h-.231f,R(2.01f,3.44f));
                bool white=R()<.205f;
                var warm=ColorFor(white?0xf7d690:0xf78a36);
                int cold=Pick(0x424566,0x454b72,0x604a5c);
                for(int i=0;i<=7;i++)for(int j=0;j<=6;j++){
                    float x=w*(i/7f-.5f),y=h*j/6f;
                    float light=Hill((lx-x)*.48f)*Hill((ly-y)*(y>ly?1.32f:.59f));
                    float shade=.642f+.358f*SmoothStep(0,1,y*.87f);
                    Pt(p+u*x+Y*y,-v,0,DimLit);
                    int id=pts.Count-1;
                    paint[id]=Color32.Lerp(ColorFor(Tone(cold,shade)),warm,light*shade);
                    if(i*j>0)Joint(id-8,id-7,id,id-1);
                }
                V pole=p+u*lx+Y*ly;
                Slab(pole-v*.15f,u,v,.053f,.064f,.39f,oxide,Iron);
                Lamp(pole-v*.368f,R(1.73f,3.16f),white?0xffedba:0xffa046);
            }
            static void Windows(V p,V u,V v,float w,float floor,int count,bool detail,bool ground,int entry,int bays=0){
                if(bays==0)bays=Max(1,RoundToInt(w/(floor*R(.863f,1.17f))));
                float sep=w/bays,ww=Min(sep*.52f,floor*R(.205f,.34f)),wh=floor*R(.33f,.52f);
                int shutters=Pick(0x377177,0x655046,0x2a627c,0x4d6a54);
                bool gallery=ground&&entry>=0&&R()<.124f;
                for(int j=0;j<count;j++)for(int i=0;i<bays;i++){
                    V q=p+u*((i+.5f)*sep-w*.5f)+Y*(j*floor);
                    bool lit=R()<(j==0?.126f:.19f);
                    int c=lit?Pick(0xffb464,0xffd48c,0xf3a564,0xe38148,0xeabd89):Pick(0x281e22,0x192332,shutters);
                    int k=lit?Lit:Timber;
                    if(ground&&j==0&&(i==entry%bays||gallery)){
                        float span=Min(sep*.794f,floor*(gallery?.74f:.581f));
                        if(detail||gallery)Arch(q-v*.018f,u,span+.19f,floor*.866f,cream,Limestone);
                        Arch(q-v*.036f,u,span,floor*.811f,lit?0xa75d38:dusk,lit?DimLit:Timber);
                        if(lit)Panel(q+Y*floor*.304f-v*.051f,u,span*.56f,floor*.573f,c,Lit);
                        if(detail&&!gallery){
                            V door=q-v*.069f;
                            float height=floor*.811f-span*.5f;
                            if(!lit)Panel(door+Y*height*.49f,u,span*.87f,height*.98f,shutters,Timber);
                            Panel(door+Y*height*.5f-v*.016f,u,.041f,height,oxide,Timber);
                            Panel(door+Y*height-v*.016f,u,span,.049f,oxide,Timber);
                            Panel(door+Y*.044f-v*.026f,u,span+.22f,.088f,cream,Limestone);
                        }
                        continue;
                    }
                    if(R()<.119f)continue;
                    q+=Y*floor*.533f-v*.024f;
                    if(detail&&R()<.68f){
                        Panel(q,u,ww+.138f,wh+.151f,R()<.5f?cream:shutters,Limestone);
                        if(R()<.5f)Panel(q-Y*(wh*.5f+.059f)-v*.035f,u,ww+.238f,.1f,cream,Limestone);
                    }
                    Panel(q-v*.012f,u,ww,wh,c,k);
                    if(detail&&lit)Panel(q-v*.027f,u,.048f,wh,oxide,Timber);
                    if(detail&&R()<.255f){
                        for(int s=-1;s<=1;s+=2){
                            V shutter=q+u*s*(ww*.738f)-v*.022f;
                            Panel(shutter,u,ww*.414f,wh,shutters,Timber);
                            Panel(shutter+Y*wh*.35f-v*.009f,u,ww*.421f,.045f,oxide,Iron);
                            Panel(shutter-Y*wh*.35f-v*.009f,u,ww*.421f,.045f,oxide,Iron);
                        }
                    }
                    if(detail&&j>0&&R()<.17f){
                        V b=q-Y*wh*.66f-v*.266f;
                        Slab(b,u,v,ww+.559f,.084f,.536f,cream,Limestone);
                        Panel(b+Y*.383f-v*.274f,u,ww+.512f,.042f,oxide,Iron);
                        for(int m=-3;m<=3;m++)
                            Panel(b+Y*.197f-v*.274f+u*(m*(ww+.483f)/6),u,.032f,.385f,oxide,Iron);
                    }
                }
            }
            static void Forecourt(V p,V u,V v,float w,bool lamp){
                // The shallow landing over a cellar doubles as the next
                // house's entrance. Its outside stair runs along the facade.
                float d=R(.874f,1.419f);
                V lip=p-v*d;
                int c=Pick(0xd2bfa2,0xdac4a4,0xc6ae98);
                Slab(p-v*d*.48f-Y*2.031f,u,v,w,4.01f,d,c,Tufa);
                Slab(p-v*d*.51f-Y*.053f,u,v,w+.086f,.101f,d*1.04f,cream,Limestone);
                float side=Pick(-1,1);
                if(R()<.46f){
                    V stair=lip+u*(.172f*w*side)-v*.411f;
                    for(int j=0;j<11;j++){
                        V q=stair-u*(side*j*w*.055f)-Y*(.156f*j);
                        Slab(q-Y*1.621f,u,v,w*.056f,3.23f,.942f,c,Limestone);
                    }
                    V start=stair-v*.426f+Y*.279f,end=start-u*side*w*.55f-Y*1.56f;
                    Quad(start-Y*.598f,start,end,end-Y*.598f,c,Limestone);
                    Edge(start,end,.132f,cream,Limestone);
                    Arch(lip+u*side*w*.322f-Y*2.11f-v*.031f,u,1.025f,1.819f,dusk,Timber);
                }else{
                    Slab(lip+u*side*w*.12f+Y*.133f,u,v,w*.741f,.342f,.153f,cream,Limestone);
                }
                if(lamp)Panel(lip+Y*.076f-v*.105f,u,w,.142f,0xc9834d,DimLit);
            }
            static void Fixtures(V p,V u,V v,float w,float h,float unit,int stoneColor,bool flat){
                // A second rhythm of drain pipes, repair stones and projecting
                // beam ends gives each vicinato a distinct, uneven edge.
                float phase=Sin(p.x*7.163f+p.z*4.69f);
                V eave=p+Y*h-v*.068f;
                if(phase<.124f){
                    float dx=w*(phase<-.494f?-.456f:.462f);
                    V foot=p+u*dx-v*.076f+Y*.19f;
                    Tube(foot,eave+u*dx,.041f,0x705448,Iron,5);
                    for(int j=1;j<=h/unit;j++)
                        Panel(foot+Y*(j-.5f)*unit-v*.052f,u,.156f,.053f,0x453833,Iron);
                }
                if(phase>.18f){
                    Panel(eave-Y*.1f,u,w+.068f,.087f,Tone(stoneColor,.76f),Limestone);
                    for(int i=-3;i<=3;i++)
                        Panel(eave+u*i*w*.146f-Y*.197f,u,.139f,.149f,0x675648,Timber);
                }
                if(phase<-.297f||phase>.737f){
                    V corner=p+u*(phase<0?-.5f:.5f)*w-v*.015f;
                    float step=unit*.144f;
                    for(int j=0;j<h/step-1;j++){
                        float span=step*(j%2==0?.786f:1.173f);
                        V q=corner+u*(phase<0?.5f:-.5f)*span+Y*(j+.5f)*step;
                        int color=Tone(stoneColor,.917f+.22f*Cos(j*7+phase));
                        Panel(q,u,span,step*.947f,color,Limestone);
                    }
                }
                if(flat&&phase>.876f&&unit>1.489f){
                    V left=eave-u*w*.337f+v*.21f,right=eave+u*w*.337f+v*.21f;
                    Edge(left,left+Y*.877f,.032f,oxide,Iron);
                    Edge(right,right+Y*.877f,.032f,oxide,Iron);
                    V start=left+Y*.831f,end=right+Y*.831f;
                    Edge(start,end,.018f,oxide,Iron);
                    for(int j=0;j<4;j++){
                        float l=.31f+.171f*Cos(j*2.81f+phase);
                        V b=start+(end-start)*(.17f+j*.217f);
                        V spread=u*w*.053f;
                        Quad(b-spread,b+spread,b+spread-Y*l-v*.104f,b-spread-Y*l-v*.047f,
                            j==1?0xbf8771:0xe3dbc9,Linen);
                    }
                }
            }
            static void House(V foot,float a,float w,float d,int floors,float unit,bool lamp,bool detailed){
                V u=Right(a),v=Out(a);
                int c=Tone(Pick(0xf3d7ba,0xe8dac7,0xc1ab96,0xc49f84,0xe5bca6,0xf6e4cd,0x927e71,0xc8bdaf),R(.724f,1.115f));
                int kind=R()<.54f?Limestone:Stucco;
                float h=floors*unit;
                V p=foot+v*(.5f*d),top=p+Y*h;
                int bays=Max(1,RoundToInt(w/(unit*R(.856f,1.183f))));
                if(lamp)GrazingLight(foot,u,v,w,h,Pick(1,-1)*(R()<.64f?.435f:.5f-1f/bays));
                else Elevation(foot,u,w,h,c,kind);
                Panel(foot-Y*2.52f,u,w,5.04f,Tone(c,.61f),Tufa);
                Panel(p+v*(.5f*d)+Y*(h-5)*.5f,-u,w,h+5,c,kind);
                for(int s=-1;s<=1;s+=2){
                    V side=p+u*(s*w*.5f);
                    Elevation(side-Y*5,v*s,d,h+5,Tone(c,.711f),kind);
                    if(detailed||R()<.47f)Windows(side,v*s,-u*s,d,unit,floors,false,false,-1);
                }
                Windows(foot,u,v,w,unit,floors,detailed,true,Random.Range(0,4),bays);
                if(detailed&&R()<.57f&&unit>1.44f)Forecourt(foot,u,v,w,lamp);
                bool pitched=R()<.51f;
                if(detailed)Fixtures(foot,u,v,w,h,unit,c,!pitched);
                if(pitched){
                    int clay=Pick(0x875947,0x764d43,0x8f6356,0x665257,0x604441);
                    bool gable=R()<.41f;
                    if(gable)Roof(top,u,v,w,d,.188f*w,c,kind,clay);
                    else Roof(top,v,-u,d,w,.176f*d,c,kind,clay);
                    if(detailed){
                        float rise=gable?w*.188f:d*.176f;
                        Slab(top+Y*rise,u,v,gable?.123f:w+.14f,.097f,gable?d+.146f:.124f,clay,Clay);
                        if(unit>1.531f){
                            V along=gable?v:-u,across=gable?u:v;
                            float length=gable?d:w,span=(gable?w:d)*.5f;
                            int tiles=Max(4,RoundToInt(length/.156f));
                            for(int t=0;t<tiles;t++){
                                V ridge=top+along*length*((t+.5f)/tiles-.5f)+Y*(rise+.014f);
                                for(int s=-1;s<=1;s+=2){
                                    V eave=ridge+across*(s*(span+.121f))-Y*(rise+.024f);
                                    V half=along*(length*.428f/tiles);
                                    int hue=Tone(clay,.856f+.357f*Abs(Sin(t*21.731f+foot.x)));
                                    Quad(ridge-half,eave-half,eave+half,ridge+half,hue,Clay);
                                    Face(eave-half,eave+Y*.038f,eave+half,Tone(hue,1.23f),Clay);
                                }
                            }
                        }
                    }
                }else{
                    Slab(top,u,v,w+.16f,.148f,d+.16f,Tone(c,.81f),Limestone);
                    Slab(top-v*(d*.5f)+Y*.185f,u,v,w+.112f,.31f,.142f,c,kind);
                    if(detailed)for(int s=-1;s<=1;s+=2)
                        Slab(top+u*(s*w*.5f)+Y*.156f,u,v,.142f,.277f,d,c,kind);
                    if(R()<.285f){
                        V attic=top+u*(w*R(-.16f,.16f))+v*(d*.15f);
                        float dh=unit*R(.44f,.701f);
                        Slab(attic+Y*dh*.5f,u,v,w*.56f,dh,d*.549f,c,kind);
                        Panel(attic+Y*dh*.5f-v*(d*.275f+.02f),u,.35f,.382f,dusk,Timber);
                        Slab(attic+Y*dh,u,v,w*.58f,.103f,d*.571f,umber,Clay);
                    }
                }
                if(R()<.484f){
                    V q=top+u*(w*R(-.38f,.38f))+v*(d*R(-.36f,.36f));
                    float y=unit*R(.526f,.861f);
                    Slab(q+Y*y*.5f,u,v,.359f,y,.371f,c,Limestone);
                    Slab(q+Y*y,u,v,.532f,.121f,.534f,umber,Clay);
                    Panel(q+Y*(y-.175f)-v*.207f,u,.241f,.181f,dusk,Timber);
                }
            }
            static float Lane(float r)=>.183f+.098f*Sin(r*.198f-1.77f)+.035f*Cos(r*.394f);
            static float Terrace(float a)=>19.34f+1.671f*Sin(3.674f*a+.68f)+1.191f*Sin(6.72f*a+.537f);
            static void Quarters(int sector){
                Begin("Matera - Sassi "+sector);
                for(int j=0;j<18;j++){
                    float radius=23+j*(5.27f-.063f*j);
                    float scale=Lerp(1.013f,.651f,j/12f);
                    float a=Lerp(-wing,wing,sector/6f)+R(-.021f,.021f);
                    float end=Lerp(-wing,wing,(sector+1)/6f);
                    while(a<end){
                        float w=R(3.12f,6.13f)*scale;
                        float delta=w/radius;
                        float t=a+delta*.5f;
                        a+=delta+R(-.437f,.965f)*scale/radius;
                        float r=radius+2.36f*Sin(t*6.28f+j*.63f)+1.19f*Cos(t*13+j*.57f)+R(-1.39f,1.47f);
                        r=Max(r,Terrace(t)+1.946f);
                        V foot=Ground(t,r);
                        if(r>79&&Abs(t)>1.36f)continue;
                        if(r>78-52*Hill((t+.809f)*4.93f)&&t<-.524f&&t> -1.102f)continue;
                        if(r<79&&Abs(t-Lane(r))*r<w*.441f+1.269f)continue;
                        // Keep both church terraces free of random roof intrusions.
                        if(foot.x> -18.3f&&foot.x<14&&foot.z>113.7f&&foot.z<137.45f)continue;
                        if(Abs(foot.x-33)<8.77f&&Abs(foot.z-94)<8.16f)continue;
                        float angle=t+R(-.348f,.348f);
                        float route=(r-(55+10*Sin(t*5.5f)))*.311f;
                        bool lit=R()<.318f+.249f*Hill((t-Lane(r))/.22f)+.47f*Hill(route);
                        bool detail=r<52||r<75&&Abs(t)<.84f;
                        if(R()<.088f){
                            Grove(foot,R(.831f,2.56f));
                            continue;
                        }
                        int floors=Pick(1,1,2,2,2,3);
                        if(r<31||r>86||Abs(t+.124f)<.37f&&r>54)floors=Min(floors,2);
                        float unit=R(1.701f,2.069f)*scale;
                        House(foot+Y*R(-.358f,.566f),angle,w,R(3.26f,5.369f)*scale,floors,unit,lit,detail);
                        if(R()<.249f)Grove(foot+Right(angle)*w*.51f,R(.81f,1.8f)*scale);
                    }
                }
                Finish(false);
            }
            static void Post(V p,float f,int c){
                Tube(p-Y*.28f,p+Y*f,.036f,oxide,Iron,6,.024f);
                V q=p+Y*f;
                Tube(q-Y*.162f,q+Y*.124f,.096f,c,Flame,6,.138f);
                Tube(q+Y*.12f,q+Y*.251f,.19f,oxide,Iron,6,.021f);
                Glow(q,R(1.75f,2.84f),c);
            }
            static void PoolStripe(V p,V q,V v,V z,float a,float b,int shade,int edge,int warm){
                int id=pts.Count;
                Pt(p,Y,0,DimLit);Pt(p+v,Y,0,DimLit);
                Pt(q+z,Y,0,DimLit);Pt(q,Y,0,DimLit);
                paint[id]=Color32.Lerp(ColorFor(shade),ColorFor(warm),a);
                paint[id+1]=Color32.Lerp(ColorFor(edge),ColorFor(warm),a*.57f);
                paint[id+2]=Color32.Lerp(ColorFor(edge),ColorFor(warm),b*.57f);
                paint[id+3]=Color32.Lerp(ColorFor(shade),ColorFor(warm),b);
                Joint(id,id+1,id+2,id+3);
            }
            static void Promenade(){
                Begin("Matera - Via panoramica");
                V Road(float a){
                    float r=Terrace(a);
                    V p=Ground(a,r);
                    p.y=-12.84f+1.47f*Sin(a*3.32f+.647f)+.57f*Cos(5.82f*a);
                    return p;
                }
                const int n=93;
                float PoolAt(int i)=>Hill(((i+2)%6-3)*.616f);
                // Rock undercuts the road at a different height on each turn.
                // Break the long retaining wall into buttresses and cave mouths.
                for(int i=0;i<n;i++){
                    float a=Lerp(-wing,wing,i/(float)n),b=Lerp(-wing,wing,(i+1f)/n);
                    V p=Road(a),q=Road(b),v=Out(a),z=Out(b),u=q-p;
                    float w=u.magnitude;
                    V d=Y*15;
                    Quad(p-d,p,q,q-d,Tone(0xbdac98,R(.81f,1)),Tufa);
                    V back=p+v*2.29f,other=q+z*2.29f;
                    Quad(back,back-d,other-d,other,0x786853,Tufa);
                    if(i%3!=1){
                        Quad(back,back+Y*.327f,other+Y*.327f,other,0xbda688,Limestone);
                        Edge(back+Y*.32f,other+Y*.32f,.132f,0xd1c0ad,Limestone);
                    }
                    PoolStripe(p,q,v*2.29f,z*2.29f,PoolAt(i),PoolAt(i+1),0x594861,0x433e57,0xf7a453);
                    PoolStripe(p+Y*.143f-v*.087f,q+Y*.143f-z*.087f,
                        -Y*.277f,-Y*.277f,PoolAt(i),PoolAt(i+1),0x695e62,0x655b6c,0xf3b879);
                    Edge(p+Y*.134f,q+Y*.134f,.32f,cream,Limestone,.162f);
                    Edge(p-Y*.163f,q-Y*.163f,.121f,umber,Limestone,.191f);
                    if(i%6==1)Post(p,1.97f,i%4==1?0xffecaf:0xffa443);
                    if(i%3==0){
                        V lip=p-Y*R(4.4f,6.2f)-v*.752f;
                        Clump(lip-Y*2.93f,2.282f,3.18f,0x8e7e6e,Tufa,7);
                        Grove(lip,R(1.32f,2.01f));
                    }
                    if(i%4==1){
                        V root=p-Y*4.252f;
                        Tube(root-Y*6.38f,root+Y*3.48f,.913f,0x948570,Tufa,6,.424f,true);
                        Slab(root+Y*3.494f,Right(a),v,.937f,.12f,.937f,0xbda590,Limestone);
                        Clump(root-Y*4.301f-v*.826f,R(1.06f,2.18f),R(2.42f,4.71f),0x998774,Tufa,8);
                    }
                    V s=V.Cross(u.normalized,Y);
                    if(i%4!=1){
                        float floor=3.756f+.521f*Sin(i*.374f);
                        V foot=(p+q)*.5f-s*.066f-Y*floor;
                        Arch(foot,u.normalized,w*.877f,floor-.646f,0xc6b29a,Limestone);
                        Arch(foot-s*.036f,u.normalized,w*.733f,floor-.811f,dusk,Timber);
                        if(i%11==0){
                            Arch(foot-s*.072f,u.normalized,w*.576f,floor-1.071f,0xad6733,DimLit);
                            Lamp(foot+Y*(floor-1.294f)-s*.14f,1.474f,0xff9328);
                        }
                    }
                }
                for(int i=0;i<144;i++){
                    float a=R(-wing,wing);
                    V face=Road(a)-Out(a)*R(.167f,3.488f);
                    V root=face-Y*R(5.14f,10.538f);
                    float size=R(.84f,2.51f);
                    Clump(root-Y*2.814f,size*1.243f,3.413f,Tone(0xa89782,R(.71f,1.07f)),Tufa,7);
                    Grove(root,size);
                    for(int j=0;j<4;j++)Clump(root+Out(j*2.42f)*size*.74f+Y*size*R(.12f,.487f),
                        size*.689f,size*.561f,Pick(0x485231,0x253a29,0x4b5c44),Greenery,5);
                }
                // The steep side lane crosses the switchback and threads between
                // neighbouring roofs. Segment heights follow the local rock bed.
                V Step(float r)=>Ground(Lane(r),r)+Y*1.23f;
                const int stairCount=161;
                for(int i=0;i<stairCount;i++){
                    float r=Lerp(22,79,i/(float)stairCount);
                    V a=Step(r),b=Step(r+57f/stairCount);
                    V u=Right(Lane(r))*.95f,v=Right(Lane(r+57f/stairCount))*.95f;
                    V c=b;c.y=a.y;
                    int tint=Tone(0xe9b17c,.48f+.457f*Pow(Cos(i*.168f),4));
                    Quad(a-u,c-v,c+v,a+u,tint,DimLit);
                    if(c.y<b.y)Quad(c-v,b-v,b+v,c+v,cream,Limestone);
                    else Quad(b-v,c-v,c+v,b+v,cream,Limestone);
                    for(int side=-1;side<=1;side+=2){
                        V l=a+u*side,m=b+v*side;
                        Slab((l+m)*.5f-Y*.898f,Right(Lane(r)),Out(Lane(r)),.318f,2.32f,.48f,0xbea78d,Limestone);
                        if(i%19==2&&(i%38==2)==(side<0))Post(l,1.811f,0xffad56);
                    }
                    if(i==31||i==104){
                        V z=Out(Lane(r)),x=Right(Lane(r));
                        Slab(a+Y*3.081f,x,z,5.872f,1.353f,2.177f,cream,Stucco);
                        V spring=a+Y*1.117f-z*1.097f;
                        V last=spring-x*1.16f;
                        for(int j=1;j<=9;j++){
                            V next=spring+1.16f*(Y*Sin(j*PI/9)-x*Cos(j*PI/9));
                            V topA=last,topB=next;
                            topA.y=topB.y=spring.y+1.344f;
                            Quad(last,topA,topB,next,0xdca674,DimLit);
                            Quad(last,next,next+z*2.19f,last+z*2.19f,0xb77e50,DimLit);
                            Edge(last,next,.162f,0xebcb96,Floodlit);last=next;
                        }
                        for(int s=-1;s<=1;s+=2){
                            Slab(a+u*(s*2.075f)-Y*.44f,x,z,1.74f,5.14f,2.176f,cream,Limestone);
                            Slab(a+u*(s*2.075f)+Y*2.277f,x,z,1.74f,.342f,2.176f,cream,Limestone);
                            Arch(a+u*s*.848f-z*1.118f+Y*2.45f,x,.574f,1.02f,dusk,Timber);
                        }
                        Lamp(a+x*1.494f-z*1.329f+Y*1.821f,2.862f,0xffb85e);
                        Roof(a+Y*3.751f,z,-x,2.21f,5.91f,.51f,cream,Stucco,umber);
                    }
                }
                Finish(false);
            }

            static void Cross(V p,float h){
                Edge(p,p+Y*h,.068f*h,oxide,Iron);
                Edge(p+Y*h*.656f-X*(h*.291f),p+Y*h*.656f+X*(h*.291f),.068f*h,oxide,Iron);
            }
            static void TowerStone(V p,V u,V v,float w,float h,int shade,int level){
                // The grazing light reaches the projecting cornices. An amber
                // uplight falls off at each corner and behind the nave.
                int n=level==0?14:10;
                for(int i=0;i<=8;i++)for(int j=0;j<=n;j++){
                    float x=i*.125f-.5f,y=(float)j/n;
                    float light=.83f+.147f*Hill((x+.131f)*3.54f)
                        -.114f*Pow(y,5)+.055f*Rough(x+j*.18f,y*32);
                    if(level==0)light*=.691f+.239f*y;
                    else if(level==3)light*=1.089f;
                    Pt(p+u*(w*x)+Y*(h*y),-v,Tone(shade,light),Floodlit);
                    int id=pts.Count-1;
                    if(i*j>0)Joint(id-n-2,id-n-1,id,id-1);
                }
            }
            static void Campanile(){
                Begin("Matera - Campanile della Civita",-11.87f,1.68f,121.64f,-17);
                const int chalk=0xffd79c,shadow=0x905e40,pale=0xffebbc;
                B(0,-1.876f,0,4.068f,5.378f,4.068f,cream,DimLit);
                for(int i=0;i<4;i++){
                    float w=i<3?3.772f:3.19f,h=i==0?4.38f:i<3?3.222f:3.419f;
                    float y=i==0?0:4.38f+(i-1)*3.222f;
                    B(0,y+h*.5f,0,w,h,w,shadow,Floodlit);
                    for(int j=0;j<4;j++){
                        V u=Right(j*PI*.5f),v=Out(j*PI*.5f);
                        V f=Y*y-v*(w*.5f+.018f);
                        int shade=j==0?chalk:j==1?0xd7ad76:0xf4ce91;
                        TowerStone(f,u,v,w,h,shade,i);
                        for(int s=-1;s<=1;s+=2){
                            Slab(f+u*s*(w*.5f-.13f)+Y*h*.5f,u,v,.162f,h,.095f,pale,Floodlit);
                            for(int n=0;n<3;n++)Panel(f+Y*(.44f+n*(h-.94f)*.5f)+u*s*w*.281f-v*.034f,u,.107f,.12f,shadow,DimLit);
                        }
                        for(int n=0;n<(i==3?1:2);n++){
                            float aw=i==3?.423f:.523f,ah=i==3?1.04f:1.61f;
                            V b=f+u*(i==3?0:(n-.5f)*.689f)+Y*(h*.47f-ah*.5f)-v*.023f;
                            Arch(b,u,aw+.166f,ah+.119f,pale,Floodlit,9);
                            Arch(b-v*.021f,u,aw,ah,0x3a2726,DimLit,9);
                            Arch(b+u*.042f-v*.036f,u,aw*.778f,ah*.94f,0x1d1723,Timber,9);
                            Slab(b-v*.039f,u,v,aw+.263f,.082f,.211f,0xd7aa74,Floodlit);
                            if(i<3)Slab(b+Y*(ah-aw*.5f)-v*.055f,u,v,aw+.181f,.091f,.168f,0xe2b17a,Floodlit);
                        }
                        if(i==2)for(int t=-6;t<=6;t++){
                            V q=f+Y*(h-.51f)+u*t*.251f-v*.036f;
                            Arch(q,u,.212f,.276f,0x906b50,DimLit);
                            Arch(q-Y*.027f-v*.014f,u,.176f,.23f,shade,Floodlit);
                        }
                    }
                    float e=w+(i==2?.577f:.282f);
                    B(0,y+h-.133f,0,e-.179f,.084f,e-.179f,shadow,DimLit);
                    B(0,y+h-.033f,0,e,.152f,e,pale,Floodlit);
                    B(0,y+h+.076f,0,e-.076f,.076f,e-.076f,0xb99771,DimLit);
                }
                const float top=14.243f;
                for(int i=0;i<4;i++){
                    V a=Out(PI*.5f*i+PI*.25f)*1.945f,b=Out(PI*.5f*(i+1)+PI*.25f)*1.945f;
                    V At(V v,float t)=>Y*(top+.095f+2.632f*t)+v*(1-.91f*t);
                    for(int j=0;j<5;j++){
                        float f=j*.2f,g=f+.191f;
                        Quad(At(a,f),At(b,f),At(b,g),At(a,g),i==1?0xb99c7c:0xd9c9b1,DimLit);
                        Quad(At(a,g),At(b,g),At(b,f+.2f),At(a,f+.2f),pale,Floodlit);
                    }
                    Edge(At(a,0),At(a,1),.081f,pale,Floodlit);
                }
                V cap=Y*(top+2.811f);
                Tube(cap-Y*.11f,cap+Y*.17f,.22f,pale,Floodlit,8,.14f,true);
                Tube(cap+Y*.14f,cap+Y*.414f,.105f,oxide,Iron,7);
                Clump(cap+Y*.491f,.203f,.241f,0xe1a858,Gold,8);
                Cross(cap+Y*.58f,1.131f);
                Finish(false);
            }
            static void Cathedral(){
                Begin("Matera - Santa Maria della Bruna",-3.88f,1.54f,124.69f,23);
                B(0,-3.477f,0,24,6.891f,14.19f,0xb39a7f,Limestone);
                B(0,0,0,24.18f,.223f,14.36f,0xe2ba83,DimLit);
                for(int j=-5;j<=5;j++){
                    V p=X*(j*2.084f)-Z*7.112f;
                    Arch(p-Y*2.194f,X,1.74f,1.76f,cream,DimLit);
                    Arch(p-Y*2.195f-Z*.031f,X,1.434f,1.591f,dusk,Timber);
                    if((j+5)%3==1)Post(p,1.45f,0xffbc67);
                }
                // Raised clerestory, projecting transept, lower side aisles.
                B(0,3.217f,0,19.22f,6.428f,4.737f,0xb9a497,DimLit);
                B(0,6.426f,0,19.43f,.178f,4.91f,0xf3dcb0,DimLit);
                Roof(Y*6.51f,-Z,X,4.99f,19.43f,1.05f,cream,DimLit,umber);
                B(-5.414f,3.339f,0,4.61f,6.847f,10.07f,0xc5986b,DimLit);
                Roof(new V(-5.414f,6.76f,0),X,Z,4.69f,10.17f,1.078f,cream,DimLit,umber);
                for(int s=-1;s<=1;s+=2){
                    B(.48f,1.968f,s*3.48f,17.91f,3.862f,2.273f,0xc39e7d,DimLit);
                    B(.48f,3.91f,s*3.48f,18.08f,.202f,2.406f,0xd9b796,Floodlit);
                    V e=Y*4.02f+Z*s*4.75f,r=Y*4.69f+Z*s*2.29f;
                    Quad(e+X*(s*9.62f),e-X*(s*9.62f),r-X*(s*9.62f),r+X*(s*9.62f),0x875342,Clay);
                }
                for(int j=0;j<8;j++){
                    V b=new V(-2.499f+j*1.501f,4.956f,-2.404f);
                    B(b.x,2.032f,-4.62f,.318f,3.767f,.363f,0xebba82,DimLit);
                    for(int s=-1;s<=1;s+=2){
                        V f=b+X*s*.22f;
                        Arch(f,X,.467f,1.113f,cream,Floodlit);
                        Arch(f-Z*.02f,X,.32f,1.028f,j%5==1?0xf5a657:dusk,j%5==1?Lit:Timber);
                    }
                    V lower=b+X*.741f-Z*2.26f-Y*4.39f;
                    Arch(lower,X,1.105f,2.81f,0x836148,DimLit);
                    if(j==2||j==6)Arch(lower-Z*.031f,X,.957f,2.646f,0x473539,DimLit);
                    else Arch(lower-Z*.031f,X,.958f,2.646f,j%3==1?0xe9b277:0xb79781,DimLit);
                }
                // Romanesque gable and sixteen spokes in the rose window.
                B(9.654f,3.29f,0,.32f,6.612f,5.11f,0xf0c58f,Floodlit);
                B(9.587f,2.132f,0,.353f,4.279f,9.448f,0xe5ba83,Floodlit);
                V baseGable=X*9.826f+Y*6.57f,tip=baseGable+Y*1.454f;
                Face(baseGable-Z*2.623f,tip,baseGable+Z*2.623f,cream,Floodlit);
                for(int s=-1;s<=1;s+=2){
                    Edge(baseGable+Z*s*2.63f,tip,.201f,cream,Floodlit);
                    B(9.855f,3.275f,s*2.41f,.271f,6.628f,.241f,cream,Floodlit);
                }
                V rose=X*9.857f+Y*4.922f;
                Tube(rose-X*.041f,rose+X*.044f,1.093f,dusk,Timber,32,-1,true);
                for(int i=0;i<16;i++){
                    V Spoke(int n)=>rose+X*.075f+Y*Cos(n*PI/8)+Z*Sin(n*PI/8);
                    Edge(rose+X*.075f,Spoke(i),.066f,cream,Floodlit);
                    Edge(Spoke(i),Spoke(i+1),.149f,cream,Floodlit);
                }
                Arch(X*9.844f,Z,1.465f,2.911f,0x654131,DimLit);
                Cross(tip,1.018f);
                Finish(false);
                Campanile();
            }
            static void CaveChurch(){
                Begin("Matera - Monterrone",33,-4.41f,94,27);
                B(0,-4.61f,0,14,9.25f,11,0x958476,Tufa);
                B(0,.052f,0,14.16f,.136f,11.24f,cream,Limestone);
                for(int i=-2;i<=2;i++){
                    V cave=new V(i*2.668f,-2.785f,-5.56f);
                    Arch(cave,X,2.108f,2.409f,0xc5a884,Limestone);
                    Arch(cave-Z*.043f,X,1.82f,2.212f,dusk,Timber);
                    B(cave.x,-.227f,-5.66f,2.54f,.233f,.436f,0xe3b57a,DimLit);
                    if(i%2==0)Post(cave+X*1.199f-Z*.206f,2.41f,0xffb35c);
                }
                for(int i=0;i<24;i++)B(4.4f-i*.365f,-1.86f-i*.14f,-6.122f,.372f,3.84f,1.3f,0xbdab94,Limestone);
                for(int i=0;i<26;i++){
                    float x=R(-6.4f,5.9f),y=R(3.12f,5.88f)-.317f*Abs(x);
                    Clump(new V(x,.6f,R(-.14f,4.67f)),R(1.88f,3.321f),y,Pick(0x918377,0xb5a794,0xd2b99c),Tufa,8);
                }
                B(.48f,1.27f,-2.74f,7.381f,2.611f,3.141f,0xf1b575,DimLit);
                B(.48f,2.624f,-2.74f,7.577f,.157f,3.42f,cream,Floodlit);
                for(int j=-1;j<=1;j++){
                    V p=new V(.48f+2.318f*j,.03f,-4.341f);
                    Arch(p,X,j==0?1.49f:1.21f,2.271f,cream,Floodlit);
                    Arch(p-Z*.033f,X,j==0?1.17f:.886f,2.129f,dusk,Timber);
                    if(j!=0)Post(p+X*j*.844f-Z*.53f,1.98f,0xffb860);
                }
                V bell=new V(-2.382f,2.69f,-4.09f);
                Slab(bell+Y*1.046f,X,Z,1.33f,2.144f,.459f,cream,Floodlit);
                Roof(bell+Y*2.101f,X,Z,1.391f,.491f,.48f,cream,Floodlit,0x8c4d3a);
                Arch(bell+Y*.517f-Z*.257f,X,.819f,1.333f,dusk,Timber);
                Tube(bell+Y*.872f-Z*.351f,bell+Y*1.442f-Z*.351f,.276f,0xb48144,Gold,8,.128f,true);
                Cross(bell+Y*2.59f,.832f);
                Cross(new V(.6f,4.79f,2.38f),2.73f);
                for(int i=0;i<9;i++)Grove(new V(Pick(-1,1)*R(4.5f,6.17f),.06f,R(-4.8f,-2.1f)),R(.57f,1.424f));
                Finish(false);
            }
            static void Escarpment(){
                Begin("Matera - Murgia ledges and wild olives");
                // Broken bands of rock and narrow scrub gullies on the bare
                // plateau visible through the notch west of the cathedral.
                for(int i=0;i<241;i++){
                    float a=R(-1.153f,-.498f),r=R(68,125);
                    V p=Ground(a,r);
                    float h=R(.74f,3.24f);
                    if(r>96)p.y+=Clamp01((r-96)/28)*8;
                    int color=Tone(0xa89784,R(.79f,1.224f));
                    Clump(p,R(1.62f,4.3f),h,color,Tufa,6);
                    if(i%3==0)Clump(p-Out(a)*1.63f,R(.671f,1.677f),h*.638f,0x394333,Greenery,5);
                }
                // Irregular outer twigs keep the silhouettes of the olives
                // recognisable where they overlap the bright, dressed stone.
                for(int j=0;j<47;j++){
                    float a=R(-1.87f,1.91f),r=Terrace(a)-R(.483f,2.035f);
                    V p=Ground(a,r);
                    p.y=-18.54f+1.47f*Sin(a*3.32f+.647f)+.57f*Cos(5.82f*a)-R(0,2.27f);
                    float size=R(.96f,2.07f);
                    Tube(p-Y*3.7f,p,size*.143f,0x513d30,Timber,6,size*.106f);
                    for(int i=0;i<5;i++){
                        V arm=p+Out(i*2.402f)*(size*.72f)+Y*size*R(.173f,.73f);
                        Tube(p-Y*.571f,arm,.118f,0x493a31,Timber,5,.036f);
                        Clump(arm,size*.677f,size*.484f,Pick(0x435434,0x253d32,0x455039),Greenery,5);
                        for(int s=0;s<5;s++){
                            V b=arm+Out(s*1.23f+i)*R(.448f,.627f)*size;
                            V leaf=Y*(size*.26f),u=Right(a+s)*size*.247f;
                            Face(b-u,b+leaf*R(.61f,1.56f),b+u,0x405433,Greenery);
                        }
                    }
                }
                Finish(false);
            }
            static void HighLane(){
                // The upper lane doubles back above the staircase, disappearing
                // behind a few projecting houses before crossing the spur.
                Begin("Matera - Upper parapets");
                V Way(float f){
                    float a=.176f+.616f*f-.168f*Sin(PI*f);
                    float r=45.1f+12.74f*f+3.37f*Sin(f*PI*2);
                    V p=Ground(a,r);
                    p.y=-7.858f+5.712f*f+.269f*Sin(PI*f*2);
                    return p;
                }
                const int n=33;
                for(int i=0;i<n;i++){
                    V p=Way(i/(float)n),q=Way((i+1f)/n);
                    V v=Out(.176f+.616f*i/n);
                    V u=(q-p).normalized,facing=V.Cross(u,Y);
                    int c=Tone(0xd7bca2,R(.813f,.976f));
                    Quad(p-Y*6,p,q,q-Y*6,c,Limestone);
                    Quad(p,p+v*1.617f,q+v*1.617f,q,0xbb8259,DimLit);
                    Edge(p+Y*.183f,q+Y*.183f,.279f,0xdebf9d,Limestone,.153f);
                    if(i%4==2)Post(p,1.595f,0xff9e38);
                    if(i>7&&i%5!=1){
                        V b=(p+q)*.5f-Y*2.276f-facing*.038f;
                        float w=(p-q).magnitude;
                        Arch(b,u,w*.849f,1.917f,cream,Limestone);
                        Arch(b-facing*.029f,u,w*.71f,1.83f,i%6==2?0x97613b:dusk,i%6==2?DimLit:Timber);
                    }
                    if(i%5==1){
                        V root=p-Y*2.335f-v*.317f;
                        Clump(root-Y*1.74f,1.416f,2.06f,c,Tufa,7);
                        Grove(root,R(.73f,1.197f));
                    }
                }
                Finish(false);
            }
            static void HolmOak(V root,float size,int tone){
                Tube(root-Y*3,root+Y*size*.92f,size*.059f,0x4b392c,Timber,7,size*.025f);
                for(int j=0;j<9;j++){
                    V d=Out(j*2.399f);
                    V crown=root+Y*size*(.85f+.07f*j)+d*(size*(.57f-.054f*j));
                    Tube(root+Y*size*.45f,crown,.063f,0x594332,Timber,5,.021f);
                    int c=Tone(tone,R(.65f,1.093f));
                    Clump(crown,size*.353f,size*.29f,c,Greenery,8);
                    for(int n=0;n<132;n++){
                        float f=R(0,PI*2);
                        V up=new V(Cos(f),R(-.8f,1.26f),Sin(f)).normalized;
                        V m=crown+up*(size*R(.263f,.485f));
                        V a=Right(f)*R(.015f,.063f)*size;
                        V b=(up+Y*.493f)*size*R(.025f,.074f);
                        Quad(m-a,m+b,m+a,m-b*.88f,Tone(c,R(.64f,1.58f)),Greenery);
                    }
                }
            }
            public static void Ravine(){
                // Rooftops on the near lip are seen from above, with a
                // winding flight of lamps behind them across the dark cleft.
                Begin("Matera - Below the belvedere");
                Random.InitState(6561);
                B(0,-32.91f,66,172,9.1f,62,0x323a34,Tufa);
                for(int j=-15;j<=15;j++){
                    float x=j*3.71f,z=63+2.3f*Cos(.8f*j);
                    V p=new V(x,-20+R(-1.4f,1.7f),z);
                    Clump(p-Y*6.26f,4.63f,8.121f,0xa69180,Tufa,8);
                    if(j%3==1||j%4==-2)Grove(p,2.044f);
                    float h=R(.96f,2.27f);
                    House(p+Y*3.11f,PI+R(-.31f,.25f),R(3.2f,4.18f),R(3.4f,4.83f),2,h,j%4==0,true);
                }
                for(int j=-6;j<=6;j++){
                    float x=j*4.369f+R(-.88f,.54f);
                    if(Abs(j)==2||j==0)continue;
                    V p=new V(x,R(-15.26f,-13.21f),69.47f+R(-1.66f,.93f));
                    Clump(p-Y*6.98f,4.36f,7.53f,0x8f806b,Tufa,8);
                    House(p,R(-.37f,.41f),R(3.7f,4.76f),4.01f,2,1.608f,j%3!=0,true);
                    if(j==1||j==-4||j==4)Post(p+X*1.53f-Z*.43f,2.192f,0xffbd70);
                }
                for(int j=0;j<42;j++){
                    float x=R(-24,23),z=R(57,69),y=R(-21,-14);
                    Clump(new V(x,y-7,z),4.32f,7.96f,0x726554,Tufa,8);
                }
                Finish(false);
                Begin("Matera - Oaks at dusk");
                for(int j=0;j<21;j++){
                    float x=R(-22,24);
                    HolmOak(new V(x,R(-17.37f,-13.29f),R(60.1f,72)),R(1.31f,2.43f),Pick(0x314032,0x445535,0x414e3a));
                }
                HolmOak(new V(1.37f,-14.37f,70.721f),2.413f,0x3a573d);
                HolmOak(new V(-9.88f,-10.029f,69.137f),2.16f,0x395340);
                HolmOak(new V(14.26f,-9.39f,74.22f),2.07f,0x374938);
                Finish(false);
                Begin("Matera - Bell gable of the lower chapel",18.27f,-8.86f,75.87f,155);
                B(0,-3.08f,-2.31f,7.66f,13.44f,5.33f,0x947b62,Limestone);
                Roof(Y*3.622f-Z*2.37f,X,Z,7.92f,5.834f,1.031f,0x9a896c,Limestone,0x704836);
                for(int s=-1;s<=1;s+=2)Arch(X*s*2.311f+Z*.412f,X,1.073f,2.73f,dusk,Timber);
                V basePoint=new V(-.42f,3.56f,.73f);
                Vault(basePoint,3.41f,.814f,1.739f,3.34f,.762f,0xad997a,true);
                Cut(basePoint+Y*3.237f-Z*.354f,3.61f,.23f,1.07f,0xc8aa85);
                V top=basePoint+Y*3.348f;
                Vault(top,2.781f,.592f,1.203f,2.194f,.699f,0xa99479,true);
                Cut(top+Y*2.22f-Z*.32f,2.914f,.17f,.912f,0xc0b294);
                V peak=top+Y*2.333f-Z*.313f;
                Face(peak-X*1.29f+Z*.38f,peak+X*1.29f+Z*.38f,peak+Y*2.318f+Z*.38f,0xa79577,Tufa);
                for(int s=-1;s<=1;s+=2)Edge(peak+X*1.348f*s,peak+Y*2.316f,.143f,0xb7a891,Limestone,.846f);
                Cross(peak+Y*2.31f,.934f);
                V hanger=top+Y*1.313f-Z*.242f;
                Edge(hanger-X*.596f,hanger+X*.596f,.112f,oxide,Iron);
                Tube(hanger-Y*.67f,hanger,.381f,0x977951,Gold,12,.156f,true);
                Tube(hanger-Y*.667f,hanger-Y*.78f,.452f,0xac915d,Gold,12,.491f,true);
                Post(new V(3.28f,.52f,1.314f),2.33f,0xffc986);
                Finish(false);
            }
            // The far road reappears from behind the dark shoulder at left.
            // Sparse terraces and the tops of trees break the bare rock line.
            public static void WestBend(){
                Random.InitState(5439);
                Begin("Matera - West bend");
                V Track(float t)=>new V(-50+24*t+3.88f*Sin(t*6.93f),
                    -12.6f+9.3f*t+.55f*Sin(15*t),99+36*t);
                V last=Track(0);
                for(int j=1;j<=61;j++){
                    V p=Track(j/61f),u=X*1.73f;
                    Quad(last-u,last+u,p+u,p-u,0x9b8066,Limestone);
                    Quad(last+u,last+u-Y*14,p+u-Y*14,p+u,0x9d8a74,Tufa);
                    Edge(last+u,p+u,.34f,0xc3ad8d,Limestone);
                    if(j%7==3)Post(p+u,1.616f,j%2==0?0xff8d30:0xffbc74);
                    if(j%4==2){
                        V a=p+X*R(2.9f,5.11f)-Y*R(4.82f,6.55f);
                        House(a,.43f,R(2.83f,4.032f),2.619f,2,1.59f,j%3!=0,true);
                    }
                    if(j%3==1)Grove(p+X*2.77f-Y*1.82f,R(.78f,2.31f));
                    last=p;
                }
                for(int i=0;i<102;i++){
                    V p=new V(R(-71,-36),R(-6.3f,-1.74f),R(119,147));
                    Clump(p-Y*4.44f,3.323f,5.28f,0x6a6054,Tufa,8);
                    Grove(p,R(.57f,1.46f));
                }
                for(int i=0;i<9;i++){
                    V p=new V(-18+3.23f*i, -1.38f+.667f*Sin(i),122+R(-.82f,2.434f));
                    House(p,R(-.24f,.393f),R(2.88f,3.61f),3.36f,i%3==1?1:2,1.361f,i==6||i==1,true);
                }
                Finish(false);
            }
            public static void Build(){
                Basin();
                for(int i=0;i<6;i++)Quarters(i);
                Promenade();
                Cathedral();
                CaveChurch();
                Escarpment();
                HighLane();
            }
        }
    }
}
