using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Spore {
            public static void Submarine(){
                var state=Random.state;
                try{
                    Random.InitState(721961);
                    Begin("Spore Sub - bathyscaphe",0,-5.9f,66);
                    group.localRotation=Quaternion.Euler(-8.3f,11.4f,-5.2f);
                    Bathyscaphe.Build();
                    Finish();
                }finally{Random.state=state;}
            }

            // The old survey boat. Distances along the keel are in metres,
            // angle zero faces the foot of the lane. The bow is down in the peat.
            static class Bathyscaphe {
                static readonly V x=V.right,y=V.up,z=V.forward;
                const int enamel=1120,steel=1121,glass=1122,brass=1123,leafSkin=1102,root=1104,petal=1130;
                const int yolk=0xffc820,ochre=0xda8916,pale=0xffe08c,umber=0x744129,oxide=0xa45127,
                    coal=0x232d2f,tar=0x162126,gun=0x516562,patina=0x418175,copper=0xc1823c;
                const float circle=2*PI;
                static V Out(float t)=>y*Sin(t)-z*Cos(t);
                static float Radius(float u){
                    if(u< -2.3f){
                        float a=InverseLerp(-10.25f,-2.3f,u);
                        return .28f+2.12f*(a+a*a-a*a*a);
                    }
                    float h=Max(0,(u-6.52f)/4.04f);
                    return 2.4f*Sqrt(Max(0,1-h*h));
                }
                static V Skin(float u,float t,float lift=0)=>x*u+Out(t)*(Radius(u)+lift);
                static V Normal(float u,float t)=>(Out(t)-x*((Radius(u+.01f)-Radius(u-.01f))*50)).normalized;
                static void Pipe(V a,V b,float r,int c=coal,int k=steel,int n=7,float end=-1,bool cap=false)
                    =>Tube(a,b,r,c,k,n,end,cap);
                static void Rod(V a,V b,float sag,int c,float r,int steps=12){
                    V last=a;
                    for(int i=1;i<=steps;i++){
                        float f=(float)i/steps;
                        V p=V.Lerp(a,b,f)-y*(4*f*(1-f)*sag);
                        Pipe(last,p,r,c,steel,5);last=p;
                    }
                }
                static void Ring(V o,V a,V b,float r,int c,int k=brass,int steps=24){
                    V last=o+a;
                    for(int i=1;i<=steps;i++){
                        float t=circle*i/steps;
                        V p=o+a*Cos(t)+b*Sin(t);
                        Pipe(last,p,r,c,k,6);last=p;
                    }
                }
                static void BuildShell(){
                    // Shared profile for the pressure vessel, strakes and running gear.
                    float[] us={-10.25f,-9.6f,-9,-8.2f,-7.6f,-7,-6.5f,-5.8f,-5.2f,-4.5f,-3.85f,-3.2f,-2.3f,
                        -1.1f,.1f,1.4f,2.6f,3.8f,5,6.52f,7.2f,7.95f,8.55f,9.16f,9.65f,10.05f,10.31f,10.5f,10.56f};
                    const int slices=72;
                    for(int i=1;i<us.Length;i++){
                        float a=us[i-1],b=us[i];
                        for(int j=0;j<slices;j++){
                            float s=circle*(j-18)/slices,t=circle*(j-17)/slices;
                            float level=Sin(.5f*(s+t));
                            int baseTint=level<-.34f?0x333d39:level<-.26f?0x9b441f:level<-.18f?0x543b24:
                                level<-.1f?0xe49d20:level<.71f?yolk:0xffd441;
                            float exposure=.983f+.019f*Sin((i/2)*9.3f+(j/3)*2.79f);
                            int col=Tone(baseTint,exposure),k=level<-.18f?steel:enamel;
                            int h=pts.Count;
                            Pt(Skin(a,s),Normal(a,s),col,k);
                            Pt(Skin(a,t),Normal(a,t),col,k);
                            Pt(Skin(b,t),Normal(b,t),col,k);
                            Pt(Skin(b,s),Normal(b,s),col,k);
                            Tri(h,h+1,h+2);
                            if(i!=us.Length-1)Tri(h,h+2,h+3);
                        }
                    }
                    // Rolled lap joints with heads proud of the plating. Less regular
                    // streaks follow the cylindrical hull instead of floating off it.
                    foreach(float u in new[]{-8.2f,-6.5f,-4.5f,-1.1f,2.6f,6.52f,8.55f,9.65f}){
                        float rad=Radius(u);
                        for(int j=0;j<48;j++){
                            float a=circle*j/48,b=circle*(j+1)/48;
                            if(Sin(a)<-.45f)continue;
                            V p=Skin(u,a,.017f),q=Skin(u,b,.017f);
                            Pipe(p,q,.027f,Sin(a)<-.11f?coal:0xad671e,steel,5);
                            if(Cos(a)<0)continue;
                            V n=Normal(u,a);
                            V r=Skin(u+.069f,a,.007f);
                            Pipe(r-n*.013f,r+n*.033f,.033f,Pick(0xbd7821,0xa36820,0xd69429),brass,6,.022f,true);
                            if(R()<.24f){
                                float fall=R(.04f,.39f)/rad;
                                Face(Skin(u+.025f,a,.012f),Skin(u+.087f,a,.012f),Skin(u+.042f,a-fall,.014f),oxide,steel);
                            }
                        }
                    }
                    for(int i=0;i<74;i++){
                        float u=R(-7.7f,9.3f),a=R(-.13f,1.48f);
                        if(i<48){a=R(-.17f,-.04f);u=R(-5,8);}
                        float w=R(.016f,.175f),h=R(.007f,.067f);
                        V p=Skin(u,a,.012f);
                        for(int j=0;j<7;j++){
                            V Chip(float t)=>Skin(u+w*Cos(t)*R(.66f,1.27f),a+h*Sin(t)*R(.52f,1.13f),.012f);
                            Face(p,Chip((j+1)*circle/7),Chip(j*circle/7),Pick(oxide,umber,0x98502a),steel);
                        }
                    }
                    // A fascia along the rubbing rail carries the last of the ivory inlay.
                    for(int i=0;i<us.Length-4;i++){
                        float u=us[i],v=us[i+1];
                        Pipe(Skin(u,-.142f,.015f),Skin(v,-.142f,.015f),.044f,umber,steel);
                        Pipe(Skin(u,-.114f,.015f),Skin(v,-.114f,.015f),.019f,pale,brass,5);
                    }
                }
                static void Scuttle(float u,float t,float r){
                    V o=Skin(u,t),n=Normal(u,t),up=Out(t+PI*.5f),side=V.Cross(n,up);
                    V At(float depth)=>o+n*(depth*r);
                    void Bezel(float d,float e,float w,float h,int c,int k=steel){
                        Pipe(At(d),At(e),w*r,c,k,36,h*r,true);
                    }
                    Bezel(-.36f,.046f,1.1f,1.09f,umber);
                    Bezel(.045f,.095f,1.08f,1.01f,0x956335,brass);
                    Bezel(.09f,.145f,.89f,.835f,coal);
                    Bezel(.14f,.188f,.808f,.774f,patina,brass);
                    Bezel(.18f,.195f,.737f,.704f,tar);
                    // Convex deadlight. A deep, cold reflection under an unlit hood.
                    int core=pts.Count;
                    Pt(At(.309f),n,0x12393f,glass);
                    for(int j=1;j<=4;j++){
                        float f=j*.25f;
                        V p=At(.309f-.114f*f*f);
                        int row=pts.Count;
                        for(int i=0;i<32;i++){
                            float theta=circle*i/32;
                            V radial=side*Cos(theta)-up*Sin(theta);
                            Pt(p+radial*(.694f*r*f),(n+radial*(.329f*f)).normalized,
                                j==4?0x0b2227:0x12393f,glass);
                            int a=row+i,b=row+(i+1)%32;
                            if(j==1)Tri(core,a,b);
                            else{Tri(a-32,a,b);Tri(a-32,b,b-32);}
                        }
                    }
                    Ring(At(.106f),side*r*1.01f,up*r*1.01f,r*.027f,0xe6af5b,brass,32);
                    Ring(At(.211f),side*r*.71f,up*r*.71f,r*.032f,0xe3b66c,brass,32);
                    int bolts=r>.6f?18:12;
                    for(int j=0;j<bolts;j++){
                        float a=circle*(j+.5f)/bolts;
                        V p=At(.096f)+(side*Cos(a)+up*Sin(a))*(r*.941f);
                        Pipe(p,p+n*.034f,.044f*r,Pick(0xe2b97a,0x9f7747,0xe0aa5b),brass,6,-1,true);
                        if(j>bolts/2&&R()<.48f){
                            V q=Skin(u+Cos(a)*r*.95f,t+Sin(a)*r/Radius(u),.014f);
                            Face(q-x*.021f,q+x*.04f,Skin(q.x+.028f,t+Sin(a)*r/Radius(u)-R(.03f,.12f),.014f),oxide,steel);
                        }
                    }
                    if(r<.6f)return;
                    V a0=At(.087f)-side*r*.97f+up*r*.31f;
                    for(int i=1;i<=22;i++){
                        float a=Lerp(PI-.31f,.31f,i/22f);
                        V p=At(.094f)+(side*Cos(a)+up*Sin(a))*r*1.027f;
                        V lip=n*r*.29f;
                        Quad(a0,p,p+lip,a0+lip,ochre,enamel);
                        Pipe(a0+lip,p+lip,.032f,0xffce54,brass,5);
                        a0=p;
                    }
                }
                static void FreeingPorts(){
                    // Flood grilles and a pipe running forwards from the pump room.
                    for(int j=0;j<9;j++){
                        float u=-6.11f+j*.157f;
                        V at=Skin(u,.199f,.009f),a=Normal(u,.199f),b=Out(.199f+PI*.5f);
                        RoundBox(at,V.Cross(a,b)*.049f,b*.214f,-a*.031f,.021f,tar,steel);
                        Pipe(at+b*.23f,at-b*.17f,.016f,umber,steel,5);
                    }
                    for(int j=0;j<22;j++){
                        float u=-7.02f+j*.435f,v=u+.435f;
                        V Start(float f)=>Skin(f,.67f+.065f*Cos(f*1.1f),.123f);
                        V p=Start(u),q=Start(v);
                        Pipe(p,q,.054f,0x935a32,brass);
                        Pipe(p,p+(q-p)*.14f,.078f,j%4==0?patina:copper,brass,8,-1,true);
                        if(j%2==0)Pipe(p,p-Out(.7f)*.177f,.029f,coal);
                    }
                }
                static void ConningTower(){
                    // The lower fairing trails into the deck. Over it the window
                    // ribbon rakes outwards and finishes under a flanged sun visor.
                    static float Flatten(float a)=>Sign(a)*Pow(Abs(a),.69f);
                    V Rib(float t,float h,float a,float b,float offset){
                        return new V(offset+a*Flatten(Cos(t)),h,-b*Flatten(Sin(t)));
                    }
                    const int seg=40;
                    V[] below=new V[seg],above=new V[seg];
                    void Loft(float h,float halfLength,float beam,float offset,int tint,int k,bool panes=false,bool lid=false){
                        for(int j=0;j<seg;j++)above[j]=Rib(circle*j/seg,h,halfLength,beam,offset);
                        for(int j=0;j<seg;j++){
                            int next=(j+1)%seg;
                            if(below[j]!=V.zero)Quad(below[j],below[next],above[next],above[j],Tone(tint,.974f+.026f*Sin(j*13.71f)),k);
                            if(panes&&j%2==0)Pipe(below[j],above[j],.045f,j%4==0?ochre:0xbc8b4d,brass,6);
                            if(lid)Face(above[j],above[next],new V(offset,h,0),0x5e6047,steel);
                        }
                        (below,above)=(above,below);
                    }
                    Loft(1.95f,3.25f,1.28f,-.55f,coal,steel);
                    Loft(2.51f,2.79f,1.22f,-.26f,ochre,enamel);
                    Loft(2.58f,2.71f,1.215f,-.21f,umber,steel);
                    Loft(2.64f,2.61f,1.19f,-.145f,pale,brass);
                    Loft(3.59f,2.094f,1.021f,.146f,yolk,enamel);
                    Loft(3.674f,2.164f,1.083f,.14f,umber,steel);
                    Loft(3.74f,2.169f,1.103f,.138f,ochre,brass);
                    Loft(4.228f,2.297f,1.13f,.143f,0x16353a,glass,true);
                    Loft(4.237f,2.447f,1.237f,.152f,coal,steel);
                    Loft(4.329f,2.45f,1.246f,.147f,0xffb222,enamel);
                    Loft(4.39f,2.397f,1.213f,.14f,0xffd465,enamel);
                    Loft(4.482f,2.18f,1.01f,.13f,yolk,enamel,false,true);
                    for(int j=0;j<seg;j++){
                        V p=below[j],q=below[(j+1)%seg];
                        float f=Clamp01((1.71f-p.x)*1.87f);
                        V peak=p+y*.572f*f;
                        V end=q+y*.572f*Clamp01((1.71f-q.x)*1.87f);
                        if(f>.02f){
                            if(j%2==0)Pipe(p,peak,.022f,gun);
                            Pipe(peak,end,.022f,copper,brass,6);
                        }
                        V rivet=Rib(circle*j/seg,3.494f,2.157f,1.045f,.113f);
                        Pipe(rivet,rivet+new V(Cos(circle*j/seg),0,-Sin(circle*j/seg))*.035f,.027f,copper,brass,6,.021f,true);
                    }
                    // A single cable ladder and the torn remains of the red buoy.
                    V Rung(float u,float h)=>new V(-.974f+u,h,-1.56f+.105f*(h-2.05f));
                    for(int s=-1;s<=1;s+=2){
                        float u=s*.229f;
                        Pipe(Rung(u,1.62f),Rung(u,4.78f),.028f,0x996531,brass);
                        Pipe(Rung(u,4.78f),Rung(u,4.78f)+z*.27f,.023f,copper,brass);
                        Pipe(Rung(u,4.78f)+z*.27f,Rung(u,4.42f)+z*.31f,.022f,copper,brass);
                        for(int j=0;j<3;j++)Pipe(Rung(u,2.62f+j*.75f),Rung(u,2.62f+j*.75f)+z*.333f,.024f,coal);
                    }
                    for(int j=0;j<10;j++)Pipe(Rung(-.23f,1.97f+.276f*j),Rung(.23f,1.97f+.276f*j),.021f,gun);
                    V buoy=new V(.471f,3.141f,-1.234f);
                    for(int j=0;j<36;j++){
                        V Point(int i)=>buoy+(x*Sin(i*circle/36)+y*Cos(i*circle/36))*.317f;
                        Pipe(Point(j),Point(j+1),.074f,(j+1)%9<2?0xe6d4a2:0xae3325,steel,9);
                    }
                    Pipe(buoy+y*.337f,buoy+y*.39f+z*.23f,.025f,coal);
                    // A long optical mast with a dog-leg eyepiece, a second broken one.
                    void Periscope(float u,float v,float top,bool broken){
                        V At(float h)=>new V(u,h,v);
                        Pipe(At(4.36f),At(4.64f),.28f,coal,steel,16,.216f,true);
                        Pipe(At(4.61f),At(5.03f),.198f,yolk,enamel,16,.186f,true);
                        Pipe(At(5),At(5.146f),.217f,umber,brass,16,-1,true);
                        Pipe(At(5.11f),At(top),.131f,0x88967e,steel,16,.108f,true);
                        foreach(float h in new[]{5.201f,top-.29f,top-.106f})
                            Pipe(At(h),At(h+.058f),.146f,copper,brass,12,-1,true);
                        if(broken)return;
                        V a=At(top-.072f),b=a+x*.417f-z*.21f,d=(b-a).normalized;
                        Pipe(a-y*.1f,a+y*.147f,.153f,ochre,brass,16,-1,true);
                        Pipe(a,b,.152f,0xe39f23,enamel,14,.159f,true);
                        Pipe(b-d*.084f,b+d*.043f,.177f,coal,steel,16,-1,true);
                        Pipe(b+d*.043f,b+d*.051f,.142f,0x0b3542,glass,14,-1,true);
                    }
                    Periscope(.64f,.139f,6.97f,false);
                    Periscope(-.126f,-.098f,5.77f,true);
                    V aerial=new V(-1.471f,4.447f,.24f);
                    V tip=aerial+y*1.839f-x*.25f;
                    Pipe(aerial,tip,.059f,gun,steel,8,.029f);
                    Pipe(tip-y*.251f,tip+y*.026f,.059f,patina,brass,8,-1,true);
                    Pipe(tip-x*.445f,tip+x*.41f,.025f,copper,brass);
                    Rod(tip-x*.38f,new V(-9.65f,2.214f,0),.69f,0x373022,.015f,24);
                }
                static void FinsAndScrew(){
                    // Reed-like swept control surfaces. The underside is lost in mud.
                    void Plane(V u,V v,float span){
                        V rootPt=-x*8.277f;
                        V[] edge={rootPt+x*1.66f,rootPt+x*1.17f+u*.91f,rootPt-x*.169f+u*span,
                            rootPt-x*1.43f+u*span,rootPt-x*1.47f+u*.1f};
                        for(int i=0;i<edge.Length;i++){
                            V a=edge[i],b=edge[(i+1)%edge.Length],mid=rootPt-x*.33f+u*(span*.53f);
                            V t=v*.043f;
                            Face(a+t,b+t,mid+v*.119f,i==3?ochre:yolk,enamel);
                            Face(b-t,a-t,mid-v*.119f,i<2?ochre:yolk,enamel);
                            Quad(a-t,b-t,b+t,a+t,umber,steel);
                        }
                        Pipe(edge[2],edge[3],.059f,0x96552d,brass);
                        Pipe(edge[0],edge[1],.053f,ochre,brass);
                        Pipe(edge[3],edge[4],.061f,gun,steel);
                        Pipe(rootPt-x*.91f,rootPt-x*.91f+u*span,.041f,copper,brass);
                    }
                    Plane(y,z,2.214f);Plane(-y,-z,1.91f);Plane(-z,y,2.57f);Plane(z,-y,2.57f);
                    V axle=x*(-10.808f);
                    Pipe(-x*10.16f,axle,.227f,gun,steel,16);
                    Pipe(axle+x*.24f,axle-x*.16f,.329f,copper,brass,16,.27f,true);
                    Pipe(axle-x*.159f,axle-x*.496f,.265f,patina,brass,16,.089f,true);
                    for(int j=0;j<5;j++){
                        float a=circle*j/5+.32f;
                        V blade=Out(a),sweep=Out(a+PI*.5f);
                        V EdgeAt(float h,float sign){
                            float w=.088f+.312f*Sin(h*PI*.98f);
                            return axle+blade*(.21f+h*1.307f)+sweep*(.32f*h*h+w*sign)+x*(w*sign*(.74f-.48f*h));
                        }
                        for(int i=0;i<8;i++){
                            float h=i*.125f,f=h+.125f;
                            V a0=EdgeAt(h,-1),a1=EdgeAt(f,-1),b0=EdgeAt(h,1),b1=EdgeAt(f,1);
                            V thick=x*.032f;
                            Quad(a0,a1,b1,b0,i<6?0xb2783f:0x808357,brass);
                            Quad(b0-thick,b1-thick,a1-thick,a0-thick,patina,brass);
                            Quad(b0,b1,b1-thick,b0-thick,ochre,brass);
                            Quad(a0-thick,a1-thick,a1,a0,0xd5a857,brass);
                            if(i==7)Quad(a1,b1,b1-thick,a1-thick,gun,steel);
                        }
                    }
                }
                static void Rails(){
                    for(int side=-1;side<=1;side+=2){
                        V last=V.zero;
                        for(int j=0;j<=17;j++){
                            float u=-7.09f+j*.908f;
                            if(u> -3.2f&&u<2.9f){last=V.zero;continue;}
                            V p=Skin(u,PI*.5f+side*.3f,-.045f);
                            V rail=p+y*R(.601f,.659f);
                            if(j==15)rail+=x*.334f-y*.173f;
                            Pipe(p,rail,.024f,gun);
                            Pipe(p, p+y*.139f,.068f,umber,brass,6,.046f,true);
                            if(last!=V.zero){
                                Pipe(last,rail,.027f,copper,brass);
                                if(j!=15)Rod(last-y*.279f,rail-y*.279f,j==16?.406f:.044f,coal,.013f,6);
                            }
                            last=rail;
                        }
                    }
                    V hatch=new V(4.66f,2.397f,0);
                    Pipe(hatch-y*.16f,hatch+y*.17f,.677f,umber,steel,24,.635f,true);
                    Pipe(hatch+y*.17f,hatch+y*.249f,.713f,coal,steel,24,-1,true);
                    Pipe(hatch+y*.249f,hatch+y*.297f,.663f,0xb3843f,brass,24,.568f,true);
                    Pipe(hatch+y*.291f,hatch+y*.537f,.046f,patina,brass);
                    Ring(hatch+y*.526f,x*.259f,z*.259f,.025f,oxide,steel,18);
                    for(int j=0;j<3;j++){
                        V u=(x*Cos(j*PI/3)+z*Sin(j*PI/3))*.261f;
                        Pipe(hatch+y*.526f-u,hatch+y*.526f+u,.021f,oxide);
                    }
                    V drum=Skin(-4.66f,PI*.5f);
                    Pipe(drum-y*.15f,drum+y*.482f,.341f,0xcc821b,enamel,20,-1,true);
                    for(int j=0;j<4;j++){
                        V p=drum+y*(.28f+j*.082f);
                        Pipe(p,p+y*.061f,.362f,j%2==0?coal:patina,steel,20,-1,true);
                    }
                    Pipe(drum+y*.551f,drum+y*.691f,.419f,yolk,enamel,22,.264f,true);
                }
                static void Frond(V p,V up,V dir,float len,int c){
                    V a=p,b=p;
                    for(int j=1;j<=5;j++){
                        float f=j*.2f;
                        V mid=p+len*(dir*f+up*(.61f*Sin(f*2.49f)+.06f*f)-y*(.36f*f*f));
                        V wide=V.Cross(dir,up).normalized*len*(.013f+.117f*Sin(PI*f));
                        if(j==1)Face(p,mid+wide,mid-wide,Tone(c,.748f),leafSkin);
                        else Quad(a,b,mid+wide,mid-wide,Tone(c,.664f+.084f*j),leafSkin);
                        a=mid-wide;b=mid+wide;
                    }
                }
                static void Orchid(V p,V n,float size,int c){
                    V a=V.Cross(n,x).normalized,b=V.Cross(n,a);
                    for(int j=0;j<5;j++){
                        float theta=j*circle/5;
                        V longAxis=(a*Cos(theta)+b*Sin(theta))*size;
                        V shortAxis=V.Cross(n,longAxis)*.39f;
                        V m=p+longAxis*.72f+n*size*.22f;
                        V end=p+longAxis+n*size*(.37f+.12f*Sin(theta));
                        Face(p,m-shortAxis,m+shortAxis,Tone(c,.84f),petal);
                        Face(m-shortAxis,end,m+shortAxis,c,petal);
                    }
                    Pipe(p,p+n*(size*.46f),size*.207f,0xffaa39,petal,5,size*.097f,true);
                }
                static void Rosette(V p,V n,float size){
                    V a=V.Cross(n,x).normalized,b=V.Cross(a,n);
                    for(int j=0;j<11;j++){
                        float t=j*2.39996f;
                        V dir=Cos(t)*a+Sin(t)*b;
                        Frond(p+dir*.017f,n,dir,size*R(.412f,1.11f),Pick(0x226651,0x438453,0x8b9e35,0x3c793c));
                    }
                    int flowers=Pick(0xffede1,0xff6274,0xffab9f,0xfffcd2);
                    for(int j=0;j<6;j++){
                        V bud=p+(R(.23f,.76f)*n+y*R(.11f,.69f)+a*R(-.38f,.38f)+b*R(-.38f,.38f))*size;
                        Pipe(p,bud,.013f,0x675231,root,4);
                        Orchid(bud,(n-z+x*R(-.47f,.47f)).normalized,size*R(.136f,.26f),flowers);
                    }
                }
                static void Raceme(V p,float len){
                    // Hang plumb even after the hull has rolled.
                    V down=group.InverseTransformDirection(V.down),last=p;
                    int tint=Pick(0xf9bfef,0xdda5ff,0xf9eddb);
                    for(int j=1;j<=13;j++){
                        float f=j/13f;
                        V here=p+len*(f*down+x*.032f*Sin(f*5.63f));
                        Pipe(last,here,.009f,0x8a814b,root,4);
                        last=here;
                        for(int k=0;k<3;k++){
                            V d=(x*Cos(j*.83f+k*2.094f)+z*Sin(j*.83f+k*2.094f))*(.126f-.083f*f);
                            V q=here+d*.68f;
                            V edge=V.Cross(d,down)*.53f;
                            int hue=Tone(tint,R(.67f,1.05f));
                            Face(here,q-edge,q+d*.46f+down*.088f,hue,petal);
                            Face(here,q+d*.46f+down*.088f,q+edge,Tone(hue,.85f),petal);
                        }
                    }
                }
                static void Trail(float u,float span,float terminal){
                    V last=V.zero;
                    for(int j=0;j<=24;j++){
                        float f=j/24f,t=Lerp(1.82f,terminal,f);
                        float a=u+f*span+.139f*Sin(f*15.81f+u);
                        V n=Out(t);
                        V p=Skin(a,t,.055f+.049f*Cos(f*21.35f));
                        if(j>0)Pipe(last,p,.041f*(1-.77f*f),0x514d24,root,6);
                        if(j%2==0){
                            V tangent=x*R(.5f,.97f)*(j%4==0?1:-1)-Out(t+PI*.5f)*.66f;
                            Frond(p,n,tangent,R(.138f,.326f),Pick(0x5e9f52,0x638e32,0x317d4f,0x8dab3d));
                        }
                        last=p;
                    }
                }
                static void Garden(){
                    foreach(float u in new[]{-6.78f,-5.17f,-3.94f,-1.15f,1.374f,2.66f,6.57f,7.258f,8.11f}){
                        float t=R(.871f,1.51f);
                        Rosette(Skin(u,t,.02f),Out(t),R(.422f,.817f));
                        Trail(u,R(-.53f,.57f),R(.127f,.603f));
                    }
                    Trail(-1.07f,.056f,-.437f);
                    Trail(2.71f,-.24f,-.41f);
                    Trail(6.94f,-.126f,-.11f);
                    Rosette(new V(-1.84f,4.41f,-.381f),y,.53f);
                    Rosette(new V(-1.606f,4.412f,-.86f),(y-z).normalized,.774f);
                    Rosette(new V(1.515f,4.46f,-.735f),(y-z).normalized,.447f);
                    Rosette(new V(4.552f,2.61f,-.413f),y,.417f);
                    for(int j=0;j<9;j++){
                        float f=j/8f;
                        V p=new V(-2.21f+f*1.015f,4.34f,-.56f-Sin(f*PI*.5f)*.642f);
                        Raceme(p,R(.45f,1.28f));
                    }
                    for(int j=0;j<8;j++){
                        V p=Skin(R(6.54f,7.91f),R(.446f,.71f),.311f);
                        Raceme(p-z*.069f,R(.43f,1.184f));
                    }
                }
                public static void Build(){
                    BuildShell();
                    FreeingPorts();
                    Scuttle(-3.546f,.211f,.418f);
                    Scuttle(-1.967f,.216f,.428f);
                    Scuttle(-.161f,.216f,.431f);
                    Scuttle(1.56f,.216f,.438f);
                    Scuttle(4.794f,.284f,.934f);
                    Scuttle(7.867f,.198f,.293f);
                    FinsAndScrew();
                    ConningTower();
                    Rails();
                    Garden();
                }
            }
        }
    }
}
