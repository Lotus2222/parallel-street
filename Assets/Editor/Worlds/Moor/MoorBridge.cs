using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static FellGround;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Moor {
            // The original two spans met above a thick, pointed river pier.
            // The village arch survives. Only the heels of the outer arch remain.
            static void Crossing(){
                var seed=UnityEngine.Random.state;
                UnityEngine.Random.InitState(140033);
                Start("Keystone bridge");
                const float spring=44.28f, pier=50.57f;
                V bow(float a,float x,float r){
                    float z=(spring+pier)*.5f-(pier-spring)*.5f*r*Cos(a);
                    return A(x,G(z)-4.36f+3.52f*r*Sin(a),z);
                }
                for(int i=0;i<27;i++){
                    float a=PI*i/27,b=PI*(i+1)/27;
                    Quad(bow(a,-2.55f,1),bow(b,-2.55f,1),bow(b,2.55f,1),bow(a,2.55f,1),granite,courses);
                    for(int s=-1;s<=1;s+=2){
                        V p=bow(a,2.55f*s,1),q=bow(b,2.55f*s,1);
                        Quad(p,q,A(q.x,G(q.z)-.081f,q.z),A(p.x,G(p.z)-.081f,p.z),stoneGrey,courses);
                        float x=2.631f*s;
                        V l=bow(a,x,1),h=bow(a,x,1.146f),u=bow(b-.004f,x,1),v=bow(b-.004f,x,1.146f);
                        int c=Tone(granite,R(.754f,1.2f));
                        Quad(l,u,v,h,c,ashlar);
                        Quad(l,u,u-X*.107f*s,l-X*.107f*s,c,ashlar);
                        Quad(h,v,v-X*.107f*s,h-X*.107f*s,c,ashlar);
                    }
                }
                B(0,G(43)-3.14f,42.91f,5.1f,6f,2.76f,granite,courses);
                B(0,G(51.22f)-3.23f,51.22f,5.1f,5.91f,1.31f,stoneGrey,courses);
                for(int s=-1;s<=1;s+=2){
                    // The cutwater carries the spring of the missing arch.
                    B(2.52f*s,G(44.1f)-3.29f,44.1f,.94f,6.89f,1.46f,stoneGrey,courses);
                    Pier(s*2.39f,G(44.1f),44.1f,1.16f,.629f);
                    V p=A(2.48f*s,-9.8f,50.39f),q=p+1.57f*Z,v=p+Z*.785f+X*1.163f*s;
                    V h=Y*5.04f;
                    Quad(p,v,v+h,p+h,granite,courses);Quad(v,q,q+h,v+h,stoneGrey,courses);
                    V crown=p+Y*5.98f+Z*.793f;
                    Face(p+h,v+h,crown,stoneGrey,ashlar);Face(v+h,q+h,crown,granite,ashlar);
                    for(int n=0;n<6;n++){
                        V a=p+Y*(.95f+.713f*n),b=a+v-p;
                        Strut(a,b,.047f,.074f,0x666254,ashlar);
                        Strut(b,a+q-p,.047f,.074f,0x666254,ashlar);
                    }
                    for(int k=0;k<15;k++){
                        float z=42.2f+k*.698f;
                        if(k<(s<0?10:12)){
                            Box(A(2.399f*s,G(z)+.334f,z),X*.173f,Y*.416f,(Z-Y*.072f)*.354f,0x8a8374,rubble);
                            Box(A(2.399f*s,G(z)+.797f+R(-.016f,.016f),z),X*.206f,Y*.074f,(Z-Y*.072f)*.345f,Tone(granite,R(.84f,1.14f)),ashlar);
                        }else{
                            // Uneven coursing, missing coping and stones rolling outwards.
                            float level=(s<0?49.11f:50.46f)-z;
                            for(int u=0;u<4;u++){
                                if(level+.41f*R()<(u-2.74f)*.701f&&u>0)continue;
                                V o=A(2.397f*s,G(z)+u*.184f+.031f,z);
                                Box(o+X*R(-.048f,.039f),X*.192f,Y*.109f,(Z+Y*R(-.267f,.118f))*.349f,Tone(granite,R(.63f,1.05f)),ashlar);
                                if(R()>.48f)Crag(o+X*.141f*s+Y*.04f,A(.154f,.134f,.301f),stoneGrey,ashlar,6);
                            }
                        }
                    }
                    Hit(2.406f*s,-2.54f,46.9f,.44f,5.7f,10.2f);
                }
                // A single sloping slab supports all the original pavers up to
                // the last 1.5 m. The exposed end has its own irregular outline.
                Box(A(0,G(46.14f)-.237f,46.14f),X*2.557f,Y*.224f,(Z-Y*.072f)*4.37f,stoneGrey,courses);
                const int nCols=24;
                float[] lip=new float[nCols+1];
                for(int i=0;i<=nCols;i++){
                    lip[i]=BridgeEnd+.137f*Sin(i*1.151f)+.116f*Cos(i*.51f)+R(-.065f,.067f);
                }
                V at(int u,float f,float y){
                    float z=Lerp(50.5f,lip[u],f);
                    return A((u/12f-1)*2.555f,G(z)+y,z);
                }
                for(int u=0;u<nCols;u++){
                    Quad(at(u,0,-.027f),at(u,1,-.027f),at(u+1,1,-.027f),at(u+1,0,-.027f),0x615849,rubble);
                    Quad(at(u,1,-.027f),at(u,1,-.619f),at(u+1,1,-.619f),at(u+1,1,-.027f),0x665e52,rubble);
                    if(u==0||u==23){
                        int m=u==0?0:24;
                        Quad(at(m,0,-.026f),at(m,1,-.026f),at(m,1,-.614f),at(m,0,-.614f),granite,courses);
                    }
                    V stone=at(u,1,-.316f);
                    Crag(stone,A(.164f,.242f,.235f),Tone(granite,R(.661f,1.061f)),ashlar,6);
                }
                // Carry the wet paving into the breach. Only the last loose
                // courses lift free of the mortar, at different angles.
                Grid(nCols,7,(i,j)=>{
                    float f=j/7f;
                    float z=Lerp(50.5f,lip[i]-.134f,f);
                    return A((i/12f-1)*2.37f,G(z)+.029f+f*f*(.02f*Sin(i*2.78f+j)-.012f),z);
                },0x857e6e,setts);
                for(int j=5;j<7;j++){
                    float u=-2.56f;
                    while(u<2.55f){
                        float width=Min(R(.215f,.473f),2.56f-u);
                        float x=u+.5f*width;
                        float end=lip[Clamp(RoundToInt(12+x*4.69f),0,24)];
                        float hl=R(.086f,.151f);
                        float z=end-hl-(j==5?.216f:.0f);
                        float tilt=R(-.41f,.26f);
                        float dy=R(-.056f,.036f);
                        Box(A(x,G(z)-.071f+dy,z),X*(width*.492f)+Y*tilt*.088f+Z*R(-.045f,.042f),
                            Y*.104f,(Z+Y*(tilt-.072f))*hl,Tone(0x847d6f,R(.586f,1.096f)),ashlar);
                        u+=width;
                    }
                }
                for(int j=0;j<157;j++){
                    int s=R()<.5f?1:-1;
                    float x=R(-2.469f,2.46f),z=R(50.687f,51.94f);
                    if(j<84){x=s*R(1.48f,2.42f);z=R(s<0?48.81f:49.61f,51.92f);}
                    float r=R(.009f,.067f)+(Abs(x)>1.9f?R(.026f,.196f):.0f);
                    Crag(A(x,G(z)+r*.202f+.031f,z),A(r,r*.661f,r*R(.72f,1.62f)),Tone(0x908978,R(.55f,1.18f)),ashlar,5);
                }
                UnityEngine.Random.InitState(34563);
                FallenSpan();
                Finish();
                // No collider spans the breach. The series' shared end stop
                // rests on the final course, exactly as in the other streets.
                Start("Bridge walk");
                float mid=(BridgeStart+BridgeEnd)*.5f;
                Hit(0,G(mid)-.17f,mid,5.26f,.34f,(BridgeEnd-BridgeStart)*1.00259f,Atan(.072f)*Rad2Deg);
                foreach(var c in group.GetComponentsInChildren<BoxCollider>())c.gameObject.layer=2;
                Finish(false);
                // Keep the same seeded houses, tombs and oaks when replacing the span.
                UnityEngine.Random.state=seed;
                for(int n=0;n<192;n++)R();
            }
            static void FallenSpan(){
                // The far abutment is scoured down to its footings. The two
                // shoulders still mark the missing arch, at different heights.
                B(0,-7.971f,60.495f,5.12f,4.56f,2.46f,0x756d62,courses);
                for(int s=-1;s<=1;s+=2){
                    float x=2.287f*s;
                    float z=s<0?59.62f:60.13f;
                    float top=s<0?-3.95f:-4.97f;
                    B(x,(top-10)*.5f,z,.92f,10+top,1.46f,stoneGrey,courses);
                    if(s<0){
                        Pier(x,top-.447f,z+.037f,.831f,.615f);
                        Box(A(x,-4.093f,z+1.01f),X*.197f,Y*.486f,Z*.717f+Y*.082f,stoneGrey,rubble);
                        Box(A(x,-3.58f,z+1.03f),X*.221f,Y*.083f,Z*.753f+Y*.114f,granite,ashlar);
                    }else{
                        Box(A(x,-4.97f,z+.05f),X*.395f+Y*.28f,Y*.257f,Z*.66f-Y*.41f,granite,ashlar);
                    }
                    for(int i=0;i<12;i++){
                        V b=A(x+R(-.331f,.43f),top-.621f+R(-1,.21f),z+R(-.914f,.673f));
                        Crag(b,A(.457f,.473f,.45f),Tone(0x797363,R(.66f,1.21f)),ashlar,6);
                    }
                }
                // Chipped voussoirs, radial joints and the exposed rubble core.
                for(int n=0;n<14;n++){
                    float x=-2.47f+n*.38f,t=R(-.239f,.182f);
                    int left=n<4?5:n<7?3:n<11?1:2;
                    float lim=-6.62f;
                    for(int j=0;j<left;j++){
                        float a=.087f+j*.169f+t*.25f;
                        V q=A(x,-8.17f+3.53f*Sin(a),56.1f+3.21f*Cos(a));
                        V radial=Y*Sin(a)+Z*Cos(a),tangent=Y*Cos(a)-Z*Sin(a);
                        Box(q+.344f*radial,X*.199f,tangent*.328f,radial*.397f,Tone(granite,R(.67f,1.09f)),ashlar);
                        lim=q.y;
                    }
                    float top=G(60)+R(-.297f,.11f)-.121f*n;
                    for(float y=Min(lim,-6.52f);y<top;y+=.47f){
                        V o=A(x,y,59.77f+R(-.441f,.24f));
                        if(n<3||n>10||R()<.28f)
                            Crag(o,A(.438f,.347f,.746f),Tone(0x767163,R(.67f,1.11f)),ashlar,7);
                        else
                            Box(o+Z*.174f,X*.209f,Y*.24f,Z*.85f+Y*R(-.19f,.17f),0x736d5f,courses);
                    }
                    for(float z=59.83f;z<62.36f;z+=.583f){
                        float h=Lerp(top,G(60)-.194f,Ease(59.96f,62.26f,z));
                        Crag(A(x,h-.23f,z),A(.356f,.414f,.61f),Pick(0x817f62,0x606044,0x736e55),ashlar,6);
                    }
                }
                // On the broken upstream shoulder three ashlar courses still
                // stand over a short overhanging arc. The gully is growing in.
                for(int n=0;n<6;n++){
                    float a=.34f+n*.162f;
                    V r=Y*Sin(a)+Z*Cos(a);
                    V q=A(-1.943f,-8.136f,56.112f)+Y*3.53f*Sin(a)+Z*3.21f*Cos(a);
                    Box(q+r*.369f,X*.622f,(Y*Cos(a)-Z*Sin(a))*.285f,r*.381f,Tone(granite,R(.81f,1.11f)),ashlar);
                }
                for(int j=0;j<3;j++)for(int i=0;i<4-j;i++){
                    V o=A(-2.149f+i*.652f+j*.131f,-4.93f+j*.307f,59.093f+R(-.224f,.235f));
                    Box(o,X*.329f,Y*.155f,Z*.638f+Y*R(-.085f,.047f),Tone(granite,R(.74f,.94f)),ashlar);
                }
                for(int i=0;i<131;i++){
                    float x=R(-4.91f,5.73f),z=R(61.27f,66.1f);
                    V p=Land(x,z)-Y*.035f;
                    if(i%10==0)Frond(p,A(R(-1,1),0,-1),R(.39f,.81f));
                    for(int j=0;j<13;j++){
                        V a=p+A(R(-.16f,.16f),0,R(-.13f,.13f));
                        float h=R(.21f,.588f);
                        V b=a+A(R(-.257f,.08f),h,R(-.22f,.153f));
                        int m=pts.Count;
                        Pt(a-X*.014f,Y,0x4f482e,sedge,0);Pt(a+X*.014f,Y,0x55482f,sedge,0);
                        Pt(b,Y,Pick(0x908043,0xb69c63,0x847d47),sedge,h);Tri(m,m+1,m+2);
                    }
                }
                // The river has carried fragments of the parapet downstream.
                for(int j=0;j<37;j++){
                    float x=R(-2.13f,5.8f),z=R(53.13f,58.536f);
                    if(Abs(x)<1.86f&&z<56.61f&&j%6!=0)continue;
                    float l=R(.206f,.766f),h=R(.222f,.916f),d=R(.36f,.74f);
                    V p=A(x,-8.087f+R(-.298f,.361f),z);
                    if(j%3==2){
                        var rot=Quaternion.Euler(R(-47,33),R(-180,180),R(-25,29));
                        Box(p,rot*X*l,rot*Y*h,rot*Z*d,granite,courses);
                    }else Crag(p,A(l,h,d),Pick(0x726d5d,0x68645e,0x837d6d),ashlar,6);
                }
                for(int i=0;i<515;i++){
                    V o=A(R(-1.94f,4.67f),-8.065f,R(53.01f,58.057f));
                    if(Abs(o.x)<1.86f&&o.z<56.61f)continue;
                    int j=pts.Count;float seed=R(0,33);
                    Pt(o-X*.009f,Y,0xb1c2c4,spray,seed);Pt(o+X*.012f,Y,0x9bb6bf,spray,seed);
                    Pt(o+Y*R(.019f,.068f)+X*.024f,Y,0xc1cecf,spray,seed);
                    Tri(j,j+1,j+2);
                }
            }

            static void Water(){
                Start("River in spate");
                Grid(430,34,(i,j)=>{float x=i*.5f-107.5f;return A(x,-8.06f,Stream(x)+j*.5f-8.5f);},0x475451,stream,false);
                group.gameObject.layer=28;Finish(false);
                Start("Shingle");
                for(int i=0;i<521;i++){
                    float x=R(-81,89),z=Stream(x)+R(-5.91f,5.92f);
                    if(Abs(x)<3)continue;
                    float w=Pow(R(),2)*1.29f+.14f;
                    Crag(A(x,-8.432f+w*.33f,z),A(w*1.2f,w*.78f,w*.9f),Pick(0x666661,0x4b4a46,0x525652));
                    if(Abs(x)>42||w<.62f)continue;
                    for(int k=0;k<8;k++){
                        int a=pts.Count;float seed=R(0,34);
                        V o=A(x+w*R(.52f,1.37f),-8.06f,z+R(-.73f,.73f)*w);
                        Pt(o-X*.027f,Y,0x9cabb1,spray,seed);Pt(o+X*.027f,Y,0xb8c4c3,spray,seed);
                        Pt(o+Y*R(.031f,.161f)+X*.064f,Y,0xbdc6cd,spray,seed);
                        Tri(a,a+1,a+2);
                    }
                }
                var keep=UnityEngine.Random.state;
                for(int n=0;n<378;n++){
                    float x=R(-59,59),z=Stream(x)+(n%2==0?-1:1)*R(4.41f,6.4f);
                    if(Abs(x)<3.1f)continue;
                    float r=R(.16f,.821f);
                    Crag(Land(x,z)-Y*.039f,A(r,r*.714f,r*.799f),Pick(0x615b4d,0x66665b,0x534f4b));
                }
                UnityEngine.Random.state=keep;
                Finish();
            }
            static void Border(){
                Start("Upland dykes");
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<23;i++){
                        float z=i*2.75f-14.5f;
                        if(Abs(z-Stream(38*s))<9)continue;
                        float x=s*(38.39f+.31f*Sin(i*.56f));
                        B(x,Slope(x,z)-.52f,z,1.35f,2.31f,2.84f,stoneGrey,rubble);
                    }
                    for(int k=0;k<19;k++){
                        float x=s*(1.2f+k*2.01f),z=-14;
                        B(x,Slope(x,z)-.4f,z,2.15f,2.48f,.34f,stoneGrey,rubble);
                        B(x,Slope(x,z)+.87f,z,2,.16f,.381f,granite,ashlar);
                    }
                }
                Finish();
                Start("Upper farm");
                B(0,G(-14)-.36f,-14,.51f,2.5f,.34f,granite,rubble);
                for(int j=0;j<15;j++)B(j*.139f-1,.22f+G(-14),-13.96f,.132f,1.23f,.19f,umber,wood);
                for(int s=-1;s<=1;s+=2)Pier(s*1.19f,G(-14),-14,1.48f,.48f);
                Finish();
            }
        }
    }
}
