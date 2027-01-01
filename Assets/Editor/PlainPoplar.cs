using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        // Individual street trees share the windbreak palette, but carry
        // forked branches, limewash and small sprays on the outer canopy.
        static void Poplar(V p,float h)=>new Shelterbelt(p).Tree(p,h,2);

        static void Poplars(){
            // Keep the main sight lines clear of tall trees. Each run is a
            // separate mesh so the off-axis belts can be culled as a group.
            void Belt(string name,V start,V finish,int count,float height,int detail){
                Begin("PN "+name);
                var row=new Shelterbelt(start);
                for(int i=0;i<count;i++){
                    if(row.Range(0,1)<.128f)continue;
                    float t=Clamp01((i+row.Range(-.34f,.34f))/(count-1));
                    V point=V.Lerp(start,finish,t);
                    point+=X*row.Range(-1.43f,1.43f)+Z*row.Range(-1.66f,1.66f);
                    float crown=height*(.91f+.18f*Sin(i*.614f+start.z));
                    row.Tree(point,crown*row.Range(.74f,1.18f),detail);
                    if(detail==0&&row.Range(0,1)<.16f)
                        row.Tree(point-X*1.8f+Z*2.14f,crown*row.Range(.46f,.84f),0);
                }
                Finish(false);
            }
            V At(float x,float z)=>new V(x,-4.71f,z);
            Belt("West ditch",At(-27,71),At(-73,122),12,10,1);
            Belt("East ditch",At(31,69),At(81,128),14,9.3f,1);
            Belt("Shrine grove",At(-53,142),At(-17,144),10,6.7f,1);
            Belt("West plain",At(-81,184),At(-317,181),57,15,0);
            Belt("Eastern fields",At(104,171),At(284,216),44,15,0);
            Belt("West avenue",At(-83,208),At(-91,377),35,11.7f,0);
            Belt("Mill trees",At(270,257),At(158,354),32,9.4f,0);
            Belt("Distant village",At(-88,422),At(22,469),28,10.5f,0);
            Belt("Far bank",At(-49,382),At(-8,360),12,7.7f,0);
            for(int s=-1;s<=1;s+=2){
                Begin("PN Field hedges "+s);
                var row=new Shelterbelt(At(21*s,81));
                for(int j=0;j<3;j++){
                    V a=At(s*(19+2.9f*j),73+25*j);
                    V along=(s*X+Z*(j%2==0?.33f:-.51f)).normalized;
                    for(int i=0;i<13;i++){
                        V post=a+along*(i*2.78f);
                        Tube(post,post+Y*row.Range(1.17f,1.42f)+Z*row.Range(-.04f,.04f),.068f,0x645e54,Wood,5,.052f,true);
                        if(i>0)for(int rail=0;rail<2;rail++){
                            V p=post+Y*(.45f+.56f*rail);
                            Tube(p-along*2.78f,p,.037f,0x695449,Wood,4);
                        }
                        if(row.Range(0,1)<.23f)continue;
                        float mass=row.Range(.63f,1.27f);
                        for(int k=0;k<3;k++){
                            V p=post+along*row.Range(-1.55f,1.55f)+Z*row.Range(-.88f,.88f);
                            row.Bush(p,mass*row.Range(.64f,1.24f));
                        }
                    }
                }
                Finish(false);
            }
        }

        // Deterministic sampling per tree or row, independent of the editor's
        // global random stream and of all the other towns.
        sealed class Shelterbelt {
            readonly System.Random random;
            public Shelterbelt(V p){
                random=new System.Random(RoundToInt(p.x*857)+RoundToInt(p.z*1787)+130);
            }
            public float Range(float lo,float hi)=>Lerp(lo,hi,(float)random.NextDouble());
            public int Foliage(){
                switch(random.Next(5)){
                    case 0:return 0x476c46;
                    case 1:return 0x355137;
                    case 2:return 0x597043;
                    case 3:return 0x677c53;
                    default:return 0x405f46;
                }
            }
            V Azimuth(float a)=>X*Cos(a)+Z*Sin(a);

            // Crossed, non-camera-facing sprays attach to each twig in
            // model space. The coverage mask uses the same packed UV as the
            // lettering atlas, with independent colours across the crown.
            void Spray(V origin,V stem,float width,int colour,int planes){
                V along=stem.normalized,side=V.Cross(along,Abs(along.z)<.91f?Z:X).normalized;
                V normal=V.Cross(side,along);
                float roll=Range(0,PI);
                for(int j=0;j<planes;j++){
                    float a=roll+j*PI/planes+Range(-.214f,.214f);
                    V u=(side*Cos(a)+normal*Sin(a))*width*Range(.79f,1.12f);
                    V v=stem*Range(.87f,1.17f)+u*Range(-.33f,.33f);
                    V mid=origin+u*Range(-.23f,.23f)+v*Range(.08f,.37f);
                    V n=V.Cross(u,v).normalized;
                    int start=pts.Count;
                    for(int k=0;k<4;k++){
                        float sx=(k==1||k==2)?1:-1,sy=k<2?-1:1;
                        pts.Add(mid+u*sx+v*sy);
                        normals.Add((n+side*.13f*sx+along*.28f*sy).normalized);
                        ids.Add(new Vector2(sx<0?997f:997.4f,sy<0?0:1));
                        paint.Add(ColorFor(Tone(colour,Range(.76f,1.21f)+sy*.155f)));
                    }
                    Tri(start,start+1,start+2);
                    Tri(start,start+2,start+3);
                }
            }

            public void Bush(V p,float h){
                V b=p+Y*.12f;
                int green=Foliage();
                for(int i=0;i<7;i++){
                    V d=Azimuth(i*2.4f+Range(-.53f,.53f));
                    V m=b+(Y*Range(.21f,.69f)+d*Range(.18f,.74f))*h;
                    if(i<4)Tube(p,m,.027f,0x594b3e,Wood,3,.008f);
                    Spray(m,(Y*.52f+d*.34f)*h,h*Range(.46f,.81f),Tone(green,Range(.64f,1.12f)),2);
                }
            }

            // Lower trunks carry a short band of limewash. Use vertical
            // streaks in the wood and knotty bark above the paint line.
            void Stem(V a,V b,float r,float end,int baseColour,int sides){
                int first=pts.Count;
                for(int i=0;i<sides;i++){
                    V n=Azimuth(2*PI*i/sides);
                    float ridge=1+.039f*Sin(12.97f*i+3.9f);
                    int c=Tone(baseColour,Range(.68f,1.13f));
                    Pt(a+n*(r*ridge),n,Tone(c,.87f),Wood);
                    Pt(b+n*(end*ridge),n,c,Wood);
                    int j=first+2*i,k=first+2*((i+1)%sides);
                    Tri(j,j+1,k);Tri(k,j+1,k+1);
                }
            }

            // Edge leaves near the player break the outline in small groups
            // along the same twigs that carry the larger sprays.
            void Fringe(V point,V facing,float w,int c){
                for(int j=0;j<9;j++){
                    V d=Azimuth(Range(0,2*PI));
                    V root=point+(d*Range(.24f,.91f)+Y*Range(-.68f,.81f))*w;
                    V v=(d*Range(.4f,1.2f)+facing*.53f+Y*Range(-1.26f,.68f))*.114f;
                    V u=V.Cross(d,Y)*Range(.024f,.054f);
                    V m=root+v*.375f;
                    Quad(root,m-u,root+v,m+u,Tone(c,Range(.81f,1.37f)),Leaf);
                }
            }

            public void Tree(V p,float h,int detail){
                int bark=random.Next(2)==0?0x75675a:0x8a806d,green=Foliage();
                V drift=Azimuth(Range(0,6.28f))*Range(.014f,.095f);
                V kink=Azimuth(Range(0,6.28f))*Range(.009f,.027f);
                V Centre(float t)=>p+h*(Y*t+drift*t*t+kink*Sin(t*5));
                float w=Range(.121f,.19f)*h, radius=h*Range(.012f,.018f);
                if(detail==2&&Abs(p.x)<5)w=Min(w,1.09f);
                float start=Range(0,2*PI);
                if(detail==0){
                    V baseFork=Centre(.417f);
                    Tube(p,baseFork,h*.013f,bark,Wood,4,h*.008f);
                    Tube(baseFork,Centre(.879f),h*.008f,bark,Wood,4,h*.002f);
                    for(int j=0;j<10;j++){
                        float f=j/10f;
                        V d=Azimuth(start+j*2.398f+Range(-.28f,.28f));
                        float t=Range(.287f,.429f)+f*.479f;
                        V at=Centre(t),end=at+Y*h*Range(.089f,.156f)+d*w*Range(.32f,.92f);
                        Tube(at,end,radius*.42f,bark,Wood,3,radius*.122f);
                        Spray(end,(d*.042f+Y*Range(.113f,.198f))*h,w*Range(.48f,.85f),Tone(green,Range(.76f,1.16f)),3);
                        Spray(at+Y*h*.035f,(Y+d*.42f)*h*.121f,w*.51f,green,2);
                    }
                    return;
                }
                float lime=Min(Range(.91f,1.36f)/h,.24f);
                int n=detail==1?6:12;
                Stem(p-Y*.061f,Centre(lime),radius*1.27f,radius,detail==2?0xc7c1b3:0x918e83,n);
                float last=lime;
                for(int i=1;i<=6;i++){
                    float t=Lerp(lime,.937f,i/6f);
                    Stem(Centre(last),Centre(t),radius*(1-(i-1)*.155f),radius*(1-i*.155f),bark,n);
                    last=t;
                }
                // Branch heights and lengths drift independently, so the leader
                // can fork and the lower perimeter is not a continuous skirt.
                int count=detail==1?12:19;
                float baseLift=Range(.215f,.346f);
                for(int i=0;i<count;i++){
                    float f=i/(float)count,t=Lerp(baseLift,.839f,f)+Range(-.023f,.023f);
                    V d=Azimuth(start+i*2.39996f+Range(-.436f,.436f));
                    V u=V.Cross(d,Y),a=Centre(t);
                    float reach=w*Range(.57f,1.11f)*(1-.463f*f*f);
                    V joint=a+d*reach*.49f+Y*h*Range(.026f,.107f);
                    V end=joint+d*reach*.47f+Y*h*Range(.052f,.119f)+u*reach*Range(-.34f,.34f);
                    float r=radius*Range(.282f,.467f)*(1-.49f*f);
                    Tube(a,joint,r,bark,Wood,5,r*.63f);
                    Tube(joint,end,r*.63f,bark,Wood,4,r*.14f);
                    int c=Tone(green,Range(.74f,1.21f));
                    int twigs=detail==1?3:6;
                    for(int j=0;j<twigs;j++){
                        float angle=j*2.41f+Range(-.567f,.567f);
                        V dir=d*Cos(angle)+u*Sin(angle);
                        V root=V.Lerp(joint,end,j/(float)twigs);
                        V tip=root+w*(dir*Range(.22f,.58f)+Y*Range(.11f,.67f));
                        float span=w*Range(.294f,.594f);
                        Tube(root,tip,r*Range(.143f,.316f),bark,Wood,3,r*.042f);
                        V stem=(Y*Range(.8f,1.32f)+dir*Range(.24f,.67f))*span;
                        Spray(tip,stem,span*Range(.83f,1.32f),Tone(c,Range(.82f,1.167f)),3);
                        if(detail==1)continue;
                        V side=Azimuth(angle+start);
                        V apex=tip+span*(Y*Range(-.61f,1.09f)+side*Range(.66f,1.21f));
                        Tube(tip,apex,r*.135f,bark,Wood,3,.003f);
                        Spray(apex,span*(Y*.54f+side*.38f),span*.56f,c,2);
                        Fringe(apex,side,span*.62f,c);
                    }
                }
                Spray(Centre(.928f),Y*(h*.098f),w*.462f,green,3);
            }
        }
    }
}
