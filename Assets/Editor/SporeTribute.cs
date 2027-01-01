using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Spore {
            public static void Tribute(){
                var state=Random.state;
                try{
                    Random.InitState(610831);
                    Begin("Spore Sub - last procession",-5.8f,FloorY(-5.8f,60),60,-29);
                    Procession.Build();
                    Finish();
                }finally{Random.state=state;}
            }

            static class Procession {
                static readonly V x=V.right,y=V.up,z=V.forward;
                static readonly V up=(y+z*.172f).normalized,front=V.Cross(up,x),center=y*1.302f;
                const float tau=2*PI;
                const int floret=1130,leafKind=1102,bark=1104,cloth=1130,brass=1123;
                const int ivy=0x365a2e,gold=0xebb25d,deepGold=0xa7692a,patina=0x4c8977,black=0x201929;
                static V Ground(float u,float v){
                    V w=group.TransformPoint(x*u+z*v);
                    return new V(u,FloorY(w.x,w.z)-group.position.y,v);
                }
                static V Rad(float a)=>Cos(a)*x+Sin(a)*up;
                static V Ring(float a,float r=.879f,float h=0)=>center+Rad(a)*r+front*h;
                static void Limb(V a,V b,float r,int c,int k=bark,int sides=6,float end=-1,bool cap=false)
                    =>Tube(a,b,r,c,k,sides,end,cap);
                static void Sprig(V p,V d,V n,int tint,float width=.262f){
                    V half=V.Cross(d,n).normalized*width*d.magnitude;
                    V mid=p+d*.431f;
                    V ridge=mid+n*.123f*d.magnitude;
                    Face(p,mid-half,ridge,Tone(tint,.71f),leafKind);
                    Face(ridge,mid-half,p+d,tint,leafKind);
                    Face(p,ridge,mid+half,Tone(tint,.89f),leafKind);
                    Face(ridge,p+d,mid+half,Tone(tint,1.14f),leafKind);
                }
                static void Mum(V p,V n,float size,bool doubleBloom){
                    V a=V.Cross(n,y).normalized,b=V.Cross(n,a);
                    int col=Pick(0xfff9d9,0xfaf2d4,0xffefd8,0xfff8ee,0xf3f5d4);
                    void Whorl(int count,float radius,float offset,float cup){
                        for(int j=0;j<count;j++){
                            float t=j*tau/count+offset;
                            V d=(a*Cos(t)+b*Sin(t))*radius*R(.917f,1.14f);
                            V w=V.Cross(n,d)*(3.6f/count);
                            V tip=p+d+n*radius*(cup+R(-.12f,.12f));
                            V m=p+d*.681f+n*radius*cup*.43f;
                            Face(p,m-w,m+w,Tone(col,R(.71f,.92f)),floret);
                            Face(m-w,tip,m+w,col,floret);
                        }
                    }
                    Whorl(10,size,0,.26f);
                    if(doubleBloom){
                        Whorl(9,size*.784f,.311f,.69f);
                        Whorl(7,size*.536f,.544f,.942f);
                    }
                    Limb(p,p+n*size*(doubleBloom?.59f:.269f),.24f*size,Pick(0xd9a137,0xa49a3c,0xe9b657),floret,6,.159f*size,true);
                }
                static void Garland(){
                    for(int i=0;i<88;i++){
                        float t=i*tau/88,u=(i+1)*tau/88;
                        Limb(Ring(t),Ring(u),R(.117f,.155f),0x233b22,bark,9);
                        for(int j=0;j<8;j++){
                            float a=R(t,u);
                            float f=R(-1.97f,1.97f);
                            V n=front*Cos(f)+Rad(a)*Sin(f);
                            V p=Ring(a)+n*.087f;
                            V direction=(Rad(a+PI*.5f)*R(-.37f,1.38f)+n*.68f-y*R(.04f,.44f)).normalized;
                            Sprig(p,direction*R(.129f,.29f),front+Rad(a)*R(-.3f,.3f),
                                Pick(0x32725a,0x5c8847,ivy,0x5c8536,0x91aa49),R(.166f,.357f));
                        }
                        // A thick dark circular core shelters the ivory flower heads.
                        for(int j=-1;j<=1;j++){
                            float f=j*.893f+R(-.31f,.31f),a=t+j*.033f+R(-.019f,.019f);
                            V n=front*Cos(f)+Rad(a)*Sin(f);
                            V p=Ring(a)+n*R(.127f,.18f);
                            Mum(p,(n+front*.49f+x*R(-.31f,.31f)).normalized,R(.045f,.087f),i%3==0||j==0);
                        }
                    }
                    // The asymmetric corsage ties both tails just off the centre line.
                    for(int j=0;j<23;j++){
                        float a=R(3.89f,4.31f);
                        V p=Ring(a,R(.796f,1.04f),R(.189f,.266f));
                        Mum(p,(front+Rad(a)*R(-.5f,.5f)+x*R(-.24f,.24f)).normalized,R(.067f,.098f),true);
                    }
                }
                static void Ribbon(float side){
                    const int count=22;
                    V EdgeAt(int j,float u){
                        float t=(float)j/count;
                        V dir=x*Cos(t*3.2f)+front*Sin(t*3.2f);
                        V p=Ring(4.087f,.90f,.187f)+x*(side*t*.332f+.051f*Sin(t*9.3f))
                            -y*((side>0?.611f:.773f)*t)+front*(.091f*Sin(t*9.86f)+t*.204f);
                        return p+dir*.085f*u+z*.015f*(1-Abs(u))+y*(j==count?.074f*(1-Abs(u)):0);
                    }
                    for(int j=0;j<count;j++){
                        for(int s=-1;s<=1;s+=2){
                            Quad(EdgeAt(j,0),EdgeAt(j,s),EdgeAt(j+1,s),EdgeAt(j+1,0),s==1?0x3e2e4a:black,cloth);
                            Quad(EdgeAt(j,s),EdgeAt(j,s*1.079f),EdgeAt(j+1,s*1.079f),EdgeAt(j+1,s),0xb19462,cloth);
                        }
                    }
                }
                static void Easel(){
                    V joint=new V(.035f,2.17f,.214f);
                    foreach(int s in new[]{-1,1}){
                        V foot=Ground(s*.618f,-.1f)-y*.23f;
                        V top=joint-x*.083f*s+y*.198f;
                        Limb(foot,top,.052f,0x603f23,bark,7,.031f,true);
                        for(int j=0;j<6;j++){
                            V p=V.Lerp(foot,top,R(.19f,.76f));
                            V q=p+x*s*R(.033f,.152f)+y*R(.069f,.21f);
                            Limb(p,q,.016f,0x473224,bark,5,.006f);
                            Sprig(q,(y+x*s)*.067f,front,ivy);
                        }
                    }
                    Limb(joint,Ground(.11f,.96f)-y*.143f,.046f,0x49301f,bark,8,.065f);
                    Limb(new V(-.56f,.493f,-.067f),new V(.56f,.462f,-.057f),.034f,0x7d572f);
                    for(int j=0;j<9;j++){
                        V p=joint+y*.014f*j;
                        Limb(p-x*.064f-z*.041f,p+x*.079f-z*.044f,.012f,0xb79f69);
                    }
                }
                static void Cornet(){
                    // Fallen across a rotting branch. Keep the mouthpiece, three piston
                    // valves and open flare on separate axes so sunlight gets between them.
                    V ground=Ground(.824f,-.674f);
                    Limb(Ground(.073f,-.78f),Ground(1.33f,-.641f)+y*.052f,.111f,0x483221,bark,11,.172f,true);
                    V rest=ground+y*.271f;
                    var tilt=Quaternion.Euler(-31,26,12);
                    V a=tilt*x,b=tilt*y,c=tilt*z;
                    V At(float u,float v,float w=0)=>rest+a*u+b*v+c*w;
                    void Pipe(V p,V q,float radius=.016f,int color=gold,int sides=10,float end=-1,bool cap=false){
                        Limb(p,q,radius,color,brass,sides,end,cap);
                    }
                    void Return(V o,V d,V n,float r,float bore,int hue){
                        V last=o-d*r;
                        for(int j=1;j<=13;j++){
                            float t=j*PI/13;
                            V p=o+r*(n*Sin(t)-d*Cos(t));
                            Pipe(last,p,bore,j==3||j==4?patina:hue,9);
                            last=p;
                        }
                    }
                    // Mouthpiece, tuning slide, valve cluster, and a wider return.
                    Pipe(At(-.471f,.034f,-.04f),At(.194f,.034f,-.04f));
                    Pipe(At(-.496f,.034f,-.04f),At(-.391f,.034f,-.04f),.021f,deepGold);
                    Pipe(At(-.571f,.034f,-.04f),At(-.482f,.034f,-.04f),.043f,0xc3c4a1,14,.014f);
                    Pipe(At(-.582f,.034f,-.04f),At(-.566f,.034f,-.04f),.048f,0xebe3c8,16,-1,true);
                    Return(At(.194f,-.031f,-.04f),b,a,.065f,.016f,gold);
                    Pipe(At(.194f,-.096f,-.04f),At(-.027f,-.096f,0));
                    Pipe(At(-.149f,-.094f),At(-.302f,-.094f),.019f);
                    Return(At(-.302f,.015f),b,-a,.109f,.019f,deepGold);
                    Pipe(At(-.303f,.124f),At(.201f,.124f),.02f,gold);
                    for(int j=0;j<3;j++){
                        float u=-.155f+j*.068f;
                        Pipe(At(u,-.16f),At(u,.144f),.029f,j==2?patina:deepGold,14,-1,true);
                        foreach(float v in new[]{-.157f,-.119f,.072f,.132f})
                            Pipe(At(u,v),At(u,v+.016f),.034f,gold,14,-1,true);
                        float h=j==1?.188f:.222f;
                        Pipe(At(u,.145f),At(u,h),.011f,0xaaa998);
                        Pipe(At(u,h),At(u,h+.014f),.029f,gold,12,-1,true);
                        Pipe(At(u,h+.014f),At(u,h+.02f),.022f,0xe6ddb6,12,-1,true);
                        Pipe(At(u,-.02f),At(u,-.02f,-.096f),.012f,deepGold);
                        Pipe(At(u,-.08f),At(u,-.08f,-.096f),.012f,gold);
                        Return(At(u,-.05f,-.096f),b,-c,.03f,.012f,gold);
                    }
                    Pipe(At(.132f,.026f,-.038f),At(.132f,.124f),.012f,patina);
                    Pipe(At(-.258f,.029f,-.038f),At(-.258f,.122f),.009f,gold);
                    // The reflected light warms towards the lip, with a rolled edge
                    // and a dark throat. Both surfaces continue inside the bell.
                    for(int j=0;j<18;j++){
                        float f=j/18f,g=(j+1)/18f;
                        float Flare(float t)=>.0201f+.052f*t*t+.093f*Pow(t,7);
                        V p=At(.199f+f*.339f,.124f),q=At(.199f+g*.339f,.124f);
                        Pipe(p,q,Flare(f),j==4?patina:gold,28,Flare(g));
                        Pipe(q,p,Flare(g)-.005f,Tone(deepGold,.23f+1.11f*f*f),28,Flare(f)-.005f);
                    }
                    for(int j=0;j<30;j++){
                        V Lip(int i)=>At(.538f,.124f)+.163f*(b*Cos(i*tau/30)+c*Sin(i*tau/30));
                        Pipe(Lip(j),Lip(j+1),.007f,gold,6);
                    }
                    // A runner loops over the instrument and roots itself in the log.
                    V last=Ground(.377f,-.752f);
                    for(int j=0;j<25;j++){
                        float f=j/24f;
                        V p=V.Lerp(Ground(.377f,-.752f),Ground(.996f,-.679f),f)
                            +y*.399f*Sin(f*PI)+z*(.041f*Cos(j*.777f)-.045f);
                        if(j>0)Limb(last,p,.007f,0x406038,bark,5);
                        last=p;
                        V d=(x*(j%2==0?1:-1)+y*R(-.57f,.81f)).normalized;
                        Sprig(p,d*R(.063f,.116f),front,Pick(ivy,0x769039,0x497443));
                    }
                    for(int i=0;i<23;i++){
                        V p=Ground(R(.04f,1.26f),R(-.96f,-.771f));
                        V h=p+y*R(.09f,.181f)+x*R(-.091f,.091f);
                        Limb(p,h,.005f,ivy,bark,4);
                        Sprig(p,(h-p)+x*.06f,front,0x468458);
                        Mum(h,(front+y).normalized,R(.033f,.052f),i%3==0);
                    }
                }
                public static void Build(){
                    Easel();
                    Garland();
                    Ribbon(-1);
                    Ribbon(1);
                    Cornet();
                }
            }
        }
    }
}
