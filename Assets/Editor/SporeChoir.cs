using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Spore {
            // A crowded formal portrait. The three terraces form a shallow
            // amphitheatre, each rank growing out of gaps in the previous rank.
            public static void Choir(){
                int start=triangles;
                var state=Random.state;
                Random.InitState(662751);
                try{
                    for(int rank=0;rank<3;rank++){
                        Begin("Spore Choir - Rank "+rank);
                        int count=rank==0?8:rank==1?10:9;
                        for(int i=0;i<count;i++){
                            float x=rank==0?(i<4?i-4:i-3)*2.64f:(i-(count-1)*.5f)*2.31f;
                            float u=Abs(x)/11f;
                            float y=-.88f+rank*1.886f+R(-.211f,.161f)+(.70f-.49f*rank)*u*u;
                            float z=65.34f+rank*2.65f-.97f*u*u;
                            Hymn.Bust(new V(x,y,z),i,rank);
                        }
                        Finish();
                    }
                    Begin("Spore Choir - Corollas");
                    Hymn.Drum(new V(0,-2.23f,63.71f));
                    Finish();
                    Debug.Log("Spore / Choir "+(triangles-start)+" triangles");
                }finally{Random.state=state;}
            }
            static class Hymn {
                const int cloth=1150,alloy=1151,bud=1152,aura=1153;
                const int foil=0xf5ac37,lemon=0xffdc62,citrine=0xffef97,rust=0xb64120,
                    mint=0x46e4bb,jade=0x0ca990,acid=0xcbf246,scarlet=0xff3943,pink=0xff2985,
                    iris=0x5837c9,plum=0x5f164c,milk=0xffeed4,ink=0x22103c,violet=0x982b94;
                static readonly V x=V.right,y=V.up,n=V.back;
                static readonly int[] satin={pink,0x1644bc,0x19d6bc,0xe34518,0x802ccb,0x009ca5,0xdd165a,0x42328c};
                const float turn=2*PI;
                static V Ray(float a)=>x*Cos(a)+y*Sin(a);
                static V Curve(V a,V b,V c,float t){
                    float u=1-t;return a*(u*u)+b*(2*t*u)+c*(t*t);
                }
                static void Join(int a,int count){
                    for(int i=0;i<count;i++){
                        int b=a+i,c=a+(i+1)%count;
                        Tri(b,c,c+count);Tri(b,c+count,b+count);
                    }
                }
                static void Braid(System.Func<float,V> curve,float width,int col,int steps=8,int seg=5,int tag=alloy,float tip=1){
                    V side=V.zero;
                    for(int i=0;i<=steps;i++){
                        float t=i/(float)steps;
                        V p=curve(t);
                        var tangent=(curve(Min(1,t+.006f))-curve(Max(t-.006f,0))).normalized;
                        if(i==0)side=V.Cross(tangent,Abs(tangent.z)>.87f?x:n).normalized;
                        V line=V.Cross(tangent,side).normalized;
                        side=V.Cross(line,tangent);
                        int start=pts.Count;
                        for(int j=0;j<seg;j++){
                            float a=j*turn/seg;
                            var dir=side*Cos(a)+line*Sin(a);
                            Pt(p+dir*width*Lerp(1,tip,t),dir,col,tag);
                        }
                        if(i>0)Join(start-seg,seg);
                    }
                }
                static void Ring(V p,V u,V v,float width,int color,int count=24){
                    Braid(t=>p+u*Cos(turn*t)+v*Sin(turn*t),width,color,count,5);
                }
                static void Disc(V p,float r,float depth,int c,int tag=alloy,int seg=24){
                    Tube(p-n*depth,p,r,c,tag,seg,r,true);
                }
                static void Seed(V p,V a,V b,V c,int color,int tag=bud,int slices=10,int rings=6){
                    for(int i=0;i<=rings;i++){
                        float t=(i/(float)rings-.5f)*PI;
                        int start=pts.Count;
                        for(int j=0;j<slices;j++){
                            float s=j*turn/slices;
                            V norm=(a.normalized*Cos(s)+b.normalized*Sin(s))*Cos(t)+c.normalized*Sin(t);
                            Pt(p+(a*Cos(s)+b*Sin(s))*Cos(t)+c*Sin(t),norm,Tone(color,.89f+.11f*Sin(t)),tag);
                        }
                        if(i>0)Join(start-slices,slices);
                    }
                }
                // Convex folded petals. The inner surface picks up colour from
                // the next row of bracts and a pale line catches the raised lip.
                static void Petal(V root,V dir,V wide,V convex,int shade,int lit,int stages=5){
                    V face=V.Cross(wide,dir).normalized;
                    if(V.Dot(face,convex)<0)face=-face;
                    for(int j=0;j<=stages;j++){
                        float t=j/(float)stages,fold=Sin(PI*t);
                        V p=root+dir*t+convex*(fold*.83f+.28f*t);
                        for(int i=-1;i<=1;i++){
                            V a=p+wide*(i*(.061f+.94f*Pow(Max(0,fold),.667f)))-convex*(Abs(i)*fold*.57f);
                            V normal=(face+wide.normalized*(.72f*i)+dir.normalized*(t-.41f)).normalized;
                            int col=j==stages||i!=0&&t>.46f?lit:shade;
                            Pt(a,normal,Tone(col,.61f+.53f*t),bud);
                            if(j==0||i==-1)continue;
                            int q=pts.Count-1;
                            Tri(q-4,q-3,q);Tri(q-4,q,q-1);
                        }
                    }
                }
                static void Eye(V p,float r,int col){
                    Seed(p,x*r,y*(r*.59f),-n*(r*.284f),milk,bud,16);
                    V c=p+n*(r*.292f);
                    Disc(c,r*.47f,r*.106f,ink,cloth,20);
                    Disc(c+n*.019f,r*.39f,.023f,col,aura,20);
                    Disc(c+n*.038f,r*.21f,.024f,ink,cloth,14);
                    Disc(c+n*.054f+(x+y)*(r*.115f),r*.077f,.014f,0xfffae5,aura,9);
                    for(int s=-1;s<=1;s+=2)
                        Braid(t=>p+x*((2*t-1)*r)+y*(s*Sin(t*PI)*r*.659f)+n*.071f,r*.062f,foil,12,5);
                }
                static void Blossom(V p,float scale,int a,int b,int type){
                    if(type==0){
                        // A trumpet lily still closed over the neck, with a
                        // plume of arched stamens growing through the seam.
                        for(int j=0;j<11;j++){
                            float f=j*turn/11;
                            V d=x*Cos(f)+n*Sin(f),w=x*Sin(f)-n*Cos(f);
                            float s=j%2==0?1:.81f;
                            Petal(p-y*(.63f*scale),(y*1.38f+d*.25f)*scale*s,w*(.29f*scale),d*(.59f*scale),j%2==0?a:b,citrine,8);
                        }
                        for(int i=-2;i<=2;i++){
                            V tip=p+(x*(i*.23f)+y*(1.19f-.049f*i*i))*scale;
                            Braid(t=>Curve(p,p+y*.93f*scale,tip,t),.025f,lemon,6,4);
                            Seed(tip,x*.086f,-n*.071f,y*.141f,citrine,aura,7,4);
                        }
                    }else if(type==1){
                        // Ribbed translucent bells and their luminous gills.
                        Seed(p-y*.25f,x*.32f,n*.33f,y*.47f,b);
                        int count=28;
                        for(int i=0;i<=7;i++){
                            float t=i/7f;
                            int start=pts.Count;
                            for(int j=0;j<count;j++){
                                float phi=j*turn/count;
                                V d=x*Cos(phi)+n*Sin(phi);
                                float r=.93f*Cos(t*PI*.5f)*(.91f+.087f*Cos(7*phi));
                                V q=p+(d*r+y*(.88f*t-.147f+.13f*Sin(7*phi)*(1-t)))*scale;
                                var norm=(d*(1-t)+y*t).normalized;
                                Pt(q,norm,i==0?lemon:j%4==0?b:a,i==0?aura:bud);
                            }
                            if(i>0)Join(start-count,count);
                        }
                        for(int j=0;j<15;j++){
                            float phi=j*turn/15;
                            V d=x*Cos(phi)+n*Sin(phi);
                            V tip=p+(d*.768f-y*(.14f-.115f*Sin(7*phi)))*scale;
                            Tube(p-y*.23f,tip,.058f,citrine,aura,4,.016f);
                            Tube(tip,tip-y*R(.09f,.47f),.023f,lemon,alloy,4,.013f);
                        }
                    }else{
                        int count=type==2?14:21;
                        for(int j=0;j<count;j++){
                            float f=(j+.51f)*turn/count;
                            V d=Ray(f),w=Ray(f+PI*.5f);
                            float len=scale*(j%2==0?1:.86f);
                            Petal(p,d*len,w*(type==2?.245f:.119f),n*(.237f*scale),j%2==0?a:b,citrine);
                        }
                        if(type==2)Eye(p+n*(.26f*scale),.54f*scale,b);
                        else{
                            Seed(p+n*.26f,x*.356f,y*.356f,-n*.167f,foil,alloy,14);
                            for(int j=0;j<13;j++){
                                float f=2.39996f*j;
                                Disc(p+Ray(f)*(.074f*Sqrt(j))+n*.439f,.055f,.09f,j%2==0?ink:citrine,j%2==0?bud:aura,6);
                            }
                        }
                    }
                }
                static void Coat(V p,int c,int piping,int rank){
                    int nSide=rank==2?12:16;
                    // Taper from the ruff into a waist, opening again below it
                    // as the marchers merge with the flower bed.
                    float[] radii={.32f,.43f,.86f,.79f,.555f,.51f,.72f,.51f};
                    float[] dip={.51f,.8f,1.02f,1.54f,2.12f,2.51f,2.97f,3.34f};
                    for(int i=0;i<radii.Length;i++){
                        int start=pts.Count;
                        for(int j=0;j<nSide;j++){
                            float t=j*turn/nSide;
                            V d=x*Cos(t)+n*(.683f*Sin(t));
                            var q=p+d*radii[i]-y*dip[i];
                            int color=i<2?piping:i==5?foil:c;
                            Pt(q,(d+y*(i==2?.42f:-.089f)).normalized,Tone(color,.78f+.18f*Cos(t*3)),i==5?alloy:cloth);
                        }
                        if(i>0)Join(start-nSide,nSide);
                    }
                    Tube(p-y*.746f,p-y*.51f,.407f,lemon,alloy,16,.371f,true);
                    for(int s=-1;s<=1;s+=2){
                        V shoulder=p-y*1.08f+x*(s*.786f);
                        V elbow=shoulder+x*(s*.233f)-y*1.22f+n*.261f;
                        Tube(shoulder,elbow,.256f,c,cloth,10,.186f,true);
                        Tube(elbow,elbow+y*.18f,.201f,piping,cloth,8,.211f,true);
                        Seed(shoulder+y*.091f,x*.342f,n*.34f,y*.17f,foil,alloy,10,4);
                        for(int j=0;j<7;j++){
                            float t=.14f+j*.476f;
                            V a=shoulder+(x*Cos(t)+n*Sin(t))*.322f+y*.077f;
                            Tube(a,a-y*(.264f+.097f*Sin(t)),.028f,lemon,alloy,4,.036f);
                        }
                        for(int j=0;j<4;j++){
                            float drop=1.073f+j*.266f;
                            V a=p-y*drop+n*(.619f-.046f*j);
                            V b=p-y*(drop-.081f)+x*s*(.606f-.062f*j)+n*(.437f-.041f*j);
                            Braid(t=>Curve(a,(a+b)*.5f-y*.22f+n*.11f,b,t),.029f,lemon,6,4);
                            Disc(b+n*.028f,.063f,.071f,foil,alloy,7);
                        }
                    }
                    V foot=Bedrock(p);
                    for(int j=-1;j<=1;j++){
                        V end=foot+x*(j*.78f);
                        Braid(t=>Curve(p-y*2.85f,p-y*3.49f+x*(j*.217f),end,t),.25f,j==0?jade:piping,9,6,bud,1.34f);
                    }
                }
                static V Bedrock(V p)=>new V(p.x,-7.53f,p.z);
                static void Horn(V p,int sign,float size){
                    V u=x*sign;
                    V hub=p+(u*.57f-y*2.17f+n*.88f)*size;
                    Ring(hub,u*(.48f*size),y*(.72f*size),.123f*size,foil);
                    Ring(hub+n*.091f,u*(.29f*size),y*(.47f*size),.043f*size,lemon,19);
                    for(int i=-1;i<=1;i++){
                        V a=hub+u*(i*.148f)+n*.171f;
                        Tube(a-y*.27f,a+y*.36f,.05f,citrine,alloy,7,.063f,true);
                        Tube(a+y*.36f,a+y*.5f,.023f,rust,alloy,6);
                        Tube(a+y*.5f,a+y*.54f,.071f,milk,alloy,7,.069f,true);
                    }
                    V root=hub+u*(.48f*size);
                    V throat=root+(y*.83f+u*.046f+n*.13f)*size;
                    Braid(t=>Curve(root,root+y*.61f,throat,t),.119f*size,foil,9,8,alloy,1.18f);
                    V axis=(y*.72f+u*.39f+n*.72f).normalized;
                    V e=V.Cross(axis,y).normalized,w=V.Cross(axis,e);
                    int parts=22;
                    for(int i=0;i<=9;i++){
                        int start=pts.Count;
                        float t=i/9f;
                        float width=.133f+.49f*t*t*t;
                        for(int j=0;j<parts;j++){
                            float a=j*turn/parts;
                            V d=e*Cos(a)+w*Sin(a);
                            var q=throat+(axis*t+d*width)*size;
                            Pt(q,(d-axis*(1.47f*t*t)).normalized,i==9?lemon:foil,alloy);
                        }
                        if(i>0)Join(start-parts,parts);
                    }
                    V bell=throat+axis*size;
                    Ring(bell,e*.624f*size,w*.624f*size,.043f,lemon,24);
                    Tube(throat,throat+axis*(.25f*size),.131f*size,plum,cloth,16,.134f*size,true);
                }
                public static void Bust(V p,int index,int rank){
                    int sign=p.x<0?-1:1;
                    int c=satin[(index*3+rank)%satin.Length],stripe=satin[(index*3+rank+3)%satin.Length];
                    Coat(p,c,stripe,rank);
                    int type=(index+rank*2)%4;
                    int[] flowers={pink,acid,0xff6422,0x74fbd9,violet,scarlet,0xeebd32,0x6dcfff};
                    Blossom(p,R(.83f,1.097f),flowers[(index+rank*3)%8],flowers[(index+rank*3+3)%8],type);
                    if(rank==0&&(index==0||index==2||index==5||index==7)||rank==1&&(index==2||index==7))
                        Horn(p,sign,rank==0?1:.84f);
                    if(rank==0)for(int i=0;i<6;i++){
                        V root=Bedrock(p)+n*.57f;
                        V v=x*R(-1.4f,1.4f)+y*R(2.49f,3.66f)+n*R(.43f,1.35f);
                        Petal(root,v,x*.32f,n*.61f,i%2==0?jade:iris,mint,7);
                    }
                }
                public static void Drum(V p){
                    // A processional bass drum with enamel rosette, brass
                    // tensioning rods and a single watchful seed at the centre.
                    Tube(p-n*.97f,p,2.192f,scarlet,cloth,64,2.192f,true);
                    Ring(p-n*.94f,x*2.229f,y*2.229f,.097f,lemon,64);
                    Ring(p,x*2.246f,y*2.246f,.119f,foil,64);
                    Disc(p+n*.035f,2.107f,.076f,ink,cloth,64);
                    Ring(p+n*.084f,x*2.046f,y*2.046f,.056f,citrine,64);
                    Ring(p+n*.105f,x*1.668f,y*1.668f,.038f,lemon,56);
                    Disc(p+n*.106f,1.613f,.061f,iris,cloth,64);
                    for(int i=0;i<36;i++){
                        float a=i*turn/36;
                        V d=Ray(a),w=Ray(a+PI*.5f);
                        if(i%2==0){
                            V peg=p+d*2.332f+n*.056f;
                            Tube(peg-n*1.157f,peg,.042f,lemon,alloy,8);
                            Disc(peg+n*.035f,.098f,.144f,citrine,alloy,9);
                        }
                        var q=p+n*.131f+d*1.848f;
                        Petal(q-d*.146f,d*.301f,w*.123f,n*.052f,i%2==0?mint:pink,citrine);
                        if(i%2==0){
                            Petal(p+n*.168f,d*1.57f,w*.278f,n*.32f,scarlet,lemon,7);
                            Petal(p+n*.274f,Ray(a+.173f)*1.26f,w*.197f,n*.367f,pink,citrine,6);
                        }
                    }
                    Ring(p+n*.56f,x*.821f,y*.821f,.075f,lemon,36);
                    Disc(p+n*.594f,.784f,.22f,ink,cloth,48);
                    Eye(p+n*.63f,.741f,mint);
                    for(int i=0;i<20;i++){
                        float t=turn*i/20;
                        V d=Ray(t),w=Ray(t+PI*.5f);
                        Petal(p+d*2.165f-n*.566f,d*R(.693f,1.142f),w*.269f,n*.224f,i%2==0?pink:jade,lemon,7);
                    }
                    for(int s=-1;s<=1;s+=2){
                        V basePoint=p-n*.773f+x*s*1.71f;
                        Tube(basePoint,basePoint-y*5.6f+x*s*.48f,.121f,foil,alloy,12);
                        V tip=p+n*.34f+y*1.732f+x*s*1.99f;
                        Tube(p-n*.31f-y*1.54f+x*s*2.63f,tip,.048f,lemon,alloy,9);
                        Seed(tip,x*.163f,y*.18f,-n*.163f,milk,bud);
                    }
                }
            }
        }
    }
}
