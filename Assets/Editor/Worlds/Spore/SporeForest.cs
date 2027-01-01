using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Spore {
            public static void Forest(){
                var state=Random.state;
                int before=triangles;
                Random.InitState(630215);
                Rainwood.Grow();
                Random.state=state;
                Debug.Log("Spore / Rainforest "+(triangles-before)+" triangles");
            }
            static class Rainwood {
                const int wood=1100,moss=1101,fern=1103,cord=1104,mist=1105,spray=1106;
                static readonly V up=V.up;
                const float turn=2*PI;
                static V D(float angle)=>new V(Cos(angle),0,Sin(angle));
                static V Bed(float x,float z,float h=0)=>new V(x,FloorY(x,z)+h,z);
                static V Bow(V a,V b,V c,V d,float t){
                    float u=1-t;
                    return u*u*(a*u+b*(3*t))+t*t*(c*(3*u)+d*t);
                }
                static int Shade(int c)=>Tone(c,R(.78f,1.27f));
                static int Jade()=>Shade(Pick(0x518453,0x2c7755,0x28655a,0x67934c,0x347658,0x4b805e));
                static int Lime()=>Shade(Pick(0x89a649,0x79a947,0x839846,0x50a664,0x639e4d));
                // Parallel transport of the profile keeps the flutes in the bark
                // running continuously along even the most crooked woody limbs.
                static void Sweep(System.Func<float,V> arc,float radius,float end,int c,int kind,
                    int steps,int sides,float fold=0,float flat=0){
                    int start=pts.Count;
                    float seed=R(0,turn);
                    V across=Vector3.zero;
                    for(int i=0;i<=steps;i++){
                        float t=i/(float)steps;
                        V a=arc(t);
                        V tangent=(arc(Min(1,t+.24f/steps))-arc(Max(0,t-.24f/steps))).normalized;
                        if(i==0)across=V.Cross(tangent,Abs(tangent.x)<.84f?V.right:V.forward).normalized;
                        V side=V.Cross(tangent,across).normalized;
                        across=V.Cross(side,tangent);
                        float r=Lerp(radius,end,t);
                        if(sides>8)r*=.93f+.078f*Cos(7.2f*t)+.043f*Sin(29*t+seed);
                        for(int j=0;j<sides;j++){
                            float a0=j*turn/sides+t*.453f;
                            float flute=Sin(a0*5+seed)*.63f+.29f*Sin(a0*9+seed*1.8f+t*4)+.16f*Sin(a0*3-t*7);
                            V radial=across*Cos(a0)+side*Sin(a0);
                            float sz=r*(1+fold*flute*(1-.66f*t));
                            V offset=radial*sz;
                            offset.y*=1+flat*(1-.8f*t);
                            Pt(a+offset,radial,Tone(c,(.85f+.15f*t)+fold*.72f*flute),kind);
                            if(i==0)continue;
                            int u=start+i*sides+j,v=start+i*sides+(j+1)%sides;
                            Tri(u-sides,v-sides,v);Tri(u-sides,v,u);
                        }
                    }
                    if(sides<7)return;
                    for(int i=0;i<=steps;i++)for(int j=0;j<sides;j++){
                        int u=start+i*sides;
                        V h=pts[u+(j+1)%sides]-pts[u+(j+sides-1)%sides];
                        V v=pts[u+j+(i<steps?sides:0)]-pts[u+j-(i>0?sides:0)];
                        normals[u+j]=V.Cross(h,v).normalized;
                    }
                }
                // Herbarium coordinates occupy the fractional part of the mesh's
                // surface id. Arc, midrib and rolled edges all have separate normals.
                static void Leaf(int tile,V p,V axis,V cross,float arch,int c,int detail=0,float twist=0){
                    int start=pts.Count;
                    int cols=detail>0?3:2,rows=detail>0?detail:1;
                    V across=cross.normalized;
                    int k=tile<=7||tile==15?fern:spray;
                    float fold=detail>0?cross.magnitude*.29f:0;
                    for(int j=0;j<=rows;j++){
                        float t=j/(float)rows;
                        float raise=4*t*(1-t);
                        var centre=p+axis*t+up*(arch*raise);
                        V tx=cross+up*(twist*t),ty=axis+up*(arch*4*(1-2*t));
                        V normal=V.Cross(tx,ty).normalized;
                        if(normal.y<0)normal=-normal;
                        for(int h=0;h<cols;h++){
                            float u=h/(float)(cols-1),d=u*2-1;
                            var q=centre+tx*d-up*(fold*Abs(d)*(.31f+.69f*raise));
                            var n=(normal+up*.23f+across*(d*.34f)).normalized;
                            Pt(q,n,Tone(c,.74f+.32f*t+.074f*d),k);
                            ids[ids.Count-1]=new Vector2(k+((tile%4)+u)*.0625f,(tile/4+t)*.25f);
                            if(j==0||h==0)continue;
                            int v=start+j*cols+h;
                            Tri(v-cols-1,v-cols,v);Tri(v-cols-1,v,v-1);
                        }
                    }
                }
                static void Fronds(V p,float size,int tile,int count,int c,int detail){
                    float angle=R(0,turn);
                    for(int i=0;i<count;i++){
                        V d=D(angle+i*2.39996f),w=V.Cross(d,up);
                        float f=i/(float)count;
                        float len=size*R(.74f,1.22f);
                        float halfWidth=tile==4||tile==5||tile==6?.34f:tile==7?.12f:tile==2?.19f:.39f;
                        V v=(d*(.95f-.61f*f)+up*(f*1.08f+R(-.224f,.192f)))*len;
                        Leaf(tile,p,v,w*(len*halfWidth),len*(.39f-.28f*f),Shade(c),detail,R(-.14f,.14f)*len);
                    }
                }
                static void Pendant(V p,float h,bool leaves){
                    V drift=D(R(0,turn));
                    V Strand(float t)=>p-up*(h*t)+drift*((.098f*Sin(11*t)+.11f*Sin(6*t))*t);
                    int c=Shade(0x69653c);
                    Sweep(Strand,R(.012f,.038f),.004f,c,cord,9,4);
                    if(!leaves)return;
                    int tile=Pick(12,13,13,14);
                    for(int i=0;i<3;i++){
                        float f=i*.327f;
                        V dir=D(i*2.4f+p.x);
                        Leaf(tile,Strand(f),Strand(f+.41f)-Strand(f),dir*R(.19f,.5f),0,
                            tile==13?Shade(0x899d65):Jade(),1);
                    }
                }
                static void Liana(V a,V b,float drop,bool dense){
                    V kink=D(R(0,turn))*R(.11f,.58f);
                    V Festoon(float t)=>Bow(a,a-up*drop*1.23f+kink,b-up*drop*1.42f-kink,b,t)+kink*Sin(13*t)*.073f;
                    float r=R(.022f,.086f);
                    Sweep(Festoon,r,r*.94f,Shade(0x556334),cord,21,5,.126f);
                    V Twist(float t)=>Festoon(t)+D(t*41)*(r+.027f)+up*(Cos(t*41)*.095f);
                    if(dense)Sweep(Twist,.014f,.023f,Shade(0x9b903f),cord,45,4);
                    for(int i=0;i<(dense?17:6);i++){
                        float s=R(.017f,.973f);
                        V p=Festoon(s),dir=D(2.4f*i);
                        float height=Min(R(.37f,2.36f),p.y-G(p.z)-4.85f);
                        if(height<.14f)continue;
                        if(i%4==1&&dense)Pendant(p,height,true);
                        else Leaf(Pick(12,13,14),p,-up*height,dir*R(.16f,.46f),0,Jade(),1);
                        if(dense&&i%3==0)Fronds(p,.41f,7,5,Lime(),2);
                    }
                }
                // Flared plank roots grow into the ground at different heights.
                // Their exposed upper ridges are crowded with small epiphytes.
                static void Buttress(V centre,float trunk,int bark,int n){
                    float angle=R(0,turn);
                    for(int j=0;j<n;j++){
                        float a=angle+j*turn/n+R(-.13f,.13f);
                        V d=D(a),w=V.Cross(d,up);
                        float r=trunk*R(.186f,.362f),span=R(2.5f,4.6f)*trunk;
                        float curl=R(-.84f,.84f);
                        V begin=centre+up*R(1.41f,3.26f)+d*(trunk*.57f);
                        V tip=centre+d*span+w*curl;
                        tip.y=FloorY(tip.x,tip.z)-.29f;
                        V q=centre+d*(trunk*1.15f)+up*R(.36f,1.25f);
                        V r1=tip-d*.65f+up*R(.77f,1.46f)-w*(curl*1.6f);
                        V Root(float t)=>Bow(begin,q,r1,tip,t)+w*(.11f*Sin(12*t));
                        Sweep(Root,r,.048f,bark,wood,14,9,.25f,2.6f);
                        V Ridge(float t)=>Root(t)+up*(r*(2.53f-2.36f*t));
                        Sweep(Ridge,r*.37f,.04f,Shade(0x698038),moss,13,5,.32f);
                        for(int k=0;k<6;k++){
                            float t=R(.31f,.93f);
                            V p=Ridge(t);
                            Leaf(11,p,up*R(.16f,.44f)+d*.17f,w*R(.13f,.37f),.056f,Jade(),1);
                            if(k==0)Fronds(p,.47f,5,4,Lime(),2);
                        }
                    }
                }
                static void Crown(V p,float size,int n,bool close){
                    int tint=Pick(0x376f49,0x477547,0x356545,0x637d36,0x2c6041,0x407953);
                    for(int i=0;i<n;i++){
                        float f=i/(float)n;
                        V d=D(i*2.4f+p.y),v=V.Cross(d,up);
                        V dir=d*(1-.55f*f)+up*(f*.95f-.28f);
                        float len=size*R(.83f,1.47f);
                        Leaf(i%3==0?8:9,p,dir*len,(v+up*R(-.85f,.85f))*len*.51f,len*.15f,
                            Tone(tint,R(.67f,1.11f)+.33f*f),close?1:0,len*R(-.32f,.32f));
                    }
                }
                static void Tree(V p,float h,float r,int level){
                    bool large=level==2,mid=level==1;
                    int bark=Shade(Pick(0x52453b,0x66523b,0x675444,0x4c4842,0x534337));
                    int k=level==0?mist:wood;
                    V lean=D(R(0,turn))*h*R(.047f,.17f),crook=D(R(0,turn))*r;
                    V Spine(float t)=>p+up*(h*t-.41f)+lean*(t*t)+crook*(Sin(9*t)*(.84f*t+.196f));
                    float Waist(float t)=>r*Lerp(1,.28f,t);
                    Sweep(Spine,r,.28f*r,bark,k,large?26:mid?11:6,large?26:mid?11:6,.34f);
                    if(large){
                        Mass(p+up*5,V.right*r*.87f,up*5,V.forward*r*.87f,wood);
                        Buttress(p,r,bark,8);
                        for(int j=0;j<6;j++){
                            float angle=j*2.408f;
                            float sweep=R(3.14f,9.8f),len=R(.31f,.85f);
                            V Wrap(float t)=>Spine(t*len)+D(angle+sweep*t+Sin(12*t)*.216f)*Waist(t*len);
                            Sweep(Wrap,r*R(.05f,.143f),.017f,Shade(j%2==1?0x78723f:0x614533),cord,41,6,.28f);
                            for(int b=0;b<17;b++){
                                float t=(b+R(.2f,.64f))/17;
                                V a=Wrap(t),d=D(angle+t*sweep),w=V.Cross(d,up);
                                if(b%6==1)Fronds(a,R(.55f,.97f),Pick(1,4,7),6,Jade(),3);
                                Leaf(j%2==0?12:13,a,-up*R(.47f,1.78f)+d*.3f,w*.43f,.12f,Jade(),2);
                            }
                        }
                    }
                    int arms=large?8:mid?6:4;
                    float phase=R(0,turn);
                    for(int j=0;j<arms;j++){
                        float f=j/(float)arms;
                        float s=Lerp(large?.3f:.41f,.92f,f);
                        V root=Spine(s),d=D(phase+j*2.39996f),w=V.Cross(d,up);
                        float len=h*R(.17f,.34f)*(1-.46f*f);
                        V end=root+d*len+up*len*R(.38f,1.21f);
                        V a=root+(d*.26f+up*.53f)*len;
                        V b=root+(d*.83f+w*R(-.36f,.36f)+up*.29f)*len;
                        V Rib(float t)=>Bow(root,a,b,end,t);
                        float thickness=Waist(s)*.573f;
                        Sweep(Rib,thickness,.034f,bark,k,large?9:mid?5:3,large?9:5,.24f);
                        for(int i=0;i<(large?3:mid?2:1);i++){
                            V e=end;
                            if(i>0){
                                V foot=Rib(R(.34f,.75f));
                                e=foot+(d*.33f+w*(i==1?.48f:-.59f)+up*R(.14f,.59f))*len;
                                Sweep(t=>V.Lerp(foot,e,t)-up*(t*(1-t)),thickness*.32f,.014f,bark,k,4,5);
                            }
                            Crown(e,h*(large?.119f:mid?.148f:.186f),large?16:mid?12:10,large);
                        }
                        if(large||mid&&j%2==0){
                            for(int v=0;v<(large?5:2);v++){
                                V q=Rib(R(.31f,.97f));
                                float drop=Min(R(1.4f,6.37f),q.y-G(q.z)-4.97f);
                                if(drop>.47f)Pendant(q,drop,v%3!=0);
                            }
                            if(large&&j<4){
                                V q=Rib(.43f);
                                Fronds(q,1.54f,6,8,Jade(),2);
                                Leaf(13,q,-up*2.85f,w*.73f,0,Shade(0x7c9657),2);
                            }
                        }
                    }
                    Crown(Spine(1),h*.15f,14,false);
                }
                static void Understory(V p,float r,bool fancy){
                    int choice=Pick(0,1,2,3,4,5,6,7,10,11,15);
                    int c=choice==15?Pick(0x8e4141,0x86355e,0x409274,0x43878c):
                        choice==4||choice==5||choice==7?Lime():Jade();
                    if(!fancy){
                        Fronds(p,r,Pick(3,8,9,10,11,11),8,c,0);
                        return;
                    }
                    if(choice==0||choice==1||choice==2||choice==15){
                        for(int i=0;i<7;i++){
                            V d=D(i*2.4f+p.x),w=V.Cross(d,up);
                            float len=r*R(.63f,1.11f);
                            V foot=p+(d*.37f+up*(.44f+i*.11f))*len;
                            Sweep(t=>V.Lerp(p,foot,t)-d*(t*(1-t)*len*.5f),len*.018f,len*.006f,0x7b8a39,cord,4,4);
                            Leaf(choice,foot,(d*.77f+up*(i*.155f-.33f))*len,w*(choice==2?.18f:.32f)*len,
                                .19f*len,Shade(c),5,R(-.13f,.13f)*len);
                        }
                    }else Fronds(p,r,choice,9,c,4);
                }
                static bool Home(float z)=>(z>-7.7f&&z<10.45f)||(z>15.45f&&z<22.77f)||(z>27.3f&&z<33.05f)||(z>38&&z<43.71f);
                static void Borders(int s){
                    for(int section=0;section<4;section++){
                        Begin("Spore - Conservatory "+s+" "+section);
                        for(int i=0;i<45;i++){
                            float z=-14+16.5f*(section+i/45f);
                            bool wall=Home(z);
                            float x=wall?R(3.52f,3.91f):R(3.52f,4.87f);
                            if(wall&&z<35)x=R(2.88f,3.29f);
                              V p=Bed(x*s,z,-.04f);
                            float size=wall?R(.18f,.38f):R(.49f,1.25f);
                            if(!wall&&i%5==0)size*=1.45f;
                            Understory(p,size,i%2==1);
                            if(!wall){
                                V far=Bed(s*R(5.38f,8.8f),z,-.15f);
                                Understory(far,R(1.74f,3.33f),false);
                            }
                            Fronds(Bed(s*R(3.27f,3.78f),z+.13f,-.022f),R(.18f,.45f),Pick(3,4,5,7),4,Jade(),1);
                        }
                        ClearWalk();
                        Finish();
                    }
                }
                // Compress only the tips inside the verge, preserving a visible
                // meander at the boundary and the whole shared jump corridor.
                static void ClearWalk(){
                    for(int i=0;i<pts.Count;i++){
                        V p=pts[i];
                        if(p.z< -15||p.z>53||p.y-G(p.z)>4.58f||Abs(p.x)>3.76f)continue;
                        float x=3.17f+.59f*Exp((Abs(p.x)-3.76f)/.59f);
                        p.x=Sign(p.x)*x;
                        pts[i]=p;
                    }
                }
                static void Elder(float x,float z,float h,float r){
                    Begin("Spore - Strangler "+RoundToInt(z*10));
                    Tree(Bed(x,z),h,r,2);
                    ClearWalk();
                    Finish();
                }
                static void Grove(int s){
                    for(int zone=0;zone<3;zone++){
                        Begin("Spore - Canopy "+s+" "+zone);
                        for(int i=0;i<35;i++){
                            float z=-35+(zone+(i+R())/35)*48;
                            float x=R(z>43&&z<82?23:17,48);
                            bool back=z>84||z< -23;
                            if(back&&i%2==1)x=R(0,22);
                            V p=Bed(s*x,z,-.61f);
                            Tree(p,R(17,42),R(.36f,1.31f),0);
                            if(i%2==0)Crown(p,R(4,7),12,false);
                        }
                        Finish(false);
                    }
                    for(int zone=0;zone<2;zone++){
                        Begin("Spore - Liana forest "+s+" "+zone);
                        for(int i=0;i<10;i++){
                            float z=-21+(zone+(i+R())/10)*55;
                            float x=z<42?R(9.6f,16):z<78?R(15.7f,22.4f):R(3.5f,17);
                            V p=Bed(s*x,z,-.34f);
                            Tree(p,R(16,31),R(.57f,1.41f),1);
                            for(int k=0;k<7;k++){
                                V bush=Bed(s*(x-R(-2.1f,2.13f)),z+R(-3.7f,3.7f),-.21f);
                                Understory(bush,R(2.3f,5.11f),false);
                            }
                        }
                        Finish();
                    }
                }
                public static void Grow(){
                    Grove(-1);Grove(1);
                    Begin("Spore - Beyond the clearing");
                    for(int i=0;i<8;i++){
                        float x=-21+i*5.82f+R(-1,1),z=R(79,84);
                        Tree(Bed(x,z,-.37f),R(17,34),R(.82f,1.92f),1);
                        for(int k=0;k<11;k++){
                            var a=Bed(x+R(-3,3),z+R(-3,4),-.1f);
                            Understory(a,R(2.7f,5.37f),false);
                        }
                    }
                    for(int j=0;j<29;j++){
                        float x=R(-17,17);
                        Understory(Bed(x,R(74,77)),R(1.57f,3.54f),true);
                    }
                    Finish();
                    Elder(-5.21f,-10.8f,22,.88f); Elder(5.37f,-12.9f,21,.79f);
                    Elder(-5.04f,12.61f,24,1.06f); Elder(5.76f,14.07f,21,.83f);
                    Elder(-5.63f,25.78f,23,.87f); Elder(4.91f,24.35f,26,1.13f);
                    Elder(-5.17f,35.97f,27,1.41f); Elder(5.87f,38.12f,21,1.04f);
                    Elder(-6.1f,44.5f,23,1.13f); Elder(6.7f,45.77f,28,1.48f);
                    Begin("Spore - Living arches");
                    Liana(Bed(-5.21f,-10.8f,9.4f),Bed(5.37f,-12.9f,8.35f),2.34f,true);
                    Liana(Bed(-5.04f,12.61f,8.7f),Bed(5.76f,14.07f,10.58f),2.66f,true);
                    Liana(Bed(-5.63f,25.78f,9.4f),Bed(4.91f,24.35f,7.2f),2.09f,true);
                    Liana(Bed(-5.17f,35.97f,10.1f),Bed(5.87f,38.12f,8.34f),2.85f,true);
                    Liana(Bed(-5.17f,35.97f,8.2f),Bed(-6.1f,44.5f,6.5f),3.28f,true);
                    Liana(Bed(5.87f,38.12f,7.7f),Bed(6.7f,45.77f,9.88f),3.43f,true);
                    ClearWalk();
                    Finish();
                    Borders(-1);Borders(1);
                }
            }
        }
    }
}
