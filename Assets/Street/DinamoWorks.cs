using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

// Fixed additions share the station's metre grid. Everything uses the same
// opaque street material, depth pass and shadows as the existing masonry.
internal sealed class DinamoWorks {
    const int Cream=0xffe5b8, Stone=0xd4ad80, Bronze=0xbc6b32, Copper=0xf3a03d,
              Red=0xb6341d, Iron=0x172b38, Blue=0x215769, Glass=0x326674, Dark=0x142c32;
    static readonly V X=V.right,Y=V.up,Z=V.forward;
    readonly List<V> pos=new List<V>(),normals=new List<V>();
    readonly List<Color32> colors=new List<Color32>();
    readonly List<Vector2> uv=new List<Vector2>();
    readonly List<int> tris=new List<int>();
    V origin; Q rotation=Q.identity;
    static V P(float x,float y,float z)=>new V(x,y,z);
    void Frame(V center,float yaw=0){origin=center;rotation=Q.Euler(0,yaw,0);}
    void Panel(V a,V b,V c,V d,int tint,int kind=141,float u=0){
        int i=pos.Count;
        V n=rotation*V.Cross(b-a,d-a).normalized;
        Color32 color=new Color32((byte)(tint>>16),(byte)(tint>>8),(byte)tint,255);
        void Vertex(V p){
            pos.Add(origin+rotation*p);normals.Add(n);uv.Add(new Vector2(kind,u));colors.Add(color);
        }
        Vertex(a);Vertex(b);Vertex(c);Vertex(d);
        tris.Add(i);tris.Add(i+1);tris.Add(i+2);
        tris.Add(i+2);tris.Add(i+3);tris.Add(i);
    }
    void Block(V p,V a,V b,V c,int tint,int kind=141){
        void Face(V mid,V v,V w){Panel(mid-v-w,mid+v-w,mid+v+w,mid-v+w,tint,kind);}
        Face(p+c,a,b);Face(p-c,b,a);Face(p+a,b,c);Face(p-a,c,b);Face(p+b,c,a);Face(p-b,a,c);
    }
    void Box(float x,float y,float z,float w,float h,float d,int color,int k=141)
        =>Block(P(x,y,z),X*(w*.5f),Y*(h*.5f),Z*(d*.5f),color,k);
    void Beam(V a,V b,float w,float h,int color,int k=143){
        V f=(b-a).normalized;
        V r=V.Cross(Abs(f.y)>.95f?Z:Y,f).normalized;
        Block((a+b)*.5f,r*(w*.5f),V.Cross(f,r)*(h*.5f),(b-a)*.5f,color,k);
    }
    void Ring(V p,float radius,float width,float h,int tint,int k=143){
        V last=p+X*radius;
        for(int i=1;i<=28;i++){
            float t=i*PI/14;
            V next=p+P(radius*Cos(t),0,radius*Sin(t));
            Beam(last,next,width,h,tint,k);last=next;
        }
    }
    // A pair of unequal fan-shaped concourses. The open ends of every
    // cantilever land on a raking concrete pier, above the railway clearance.
    void Concourse(){
        for(int s=-1;s<=1;s+=2){
            Frame(P(s*22,0,104),s<0?-5:7);
            float shoulder=s>0?3.8f:0;
            Box(s*3,14.9f+shoulder*.5f,2.7f,8.2f,13+shoulder,6.2f,Stone);
            for(int j=0;j<4;j++){
                float x=s*(j*1.73f+.12f), y=31.4f+shoulder-j*3.64f;
                float reach=3.42f+j*.78f;
                Box(x,(y+12)*.5f,.75f,1.79f,y-12,4.12f,Stone);
                Box(x,y-.21f,.46f,2.15f,.51f,5.48f,Cream);
                Box(x,y-2.17f,-1.53f,1.47f,3.32f,.52f,Glass,240);
                for(int b=0;b<3;b++)Box(x,y-.99f-b*.97f,-1.86f,1.55f,.088f,.18f,Iron,143);
                Box(x-s*.8f,y-3.83f,-1.81f,.31f,7.69f,.98f,Cream);
                Box(x,y-3.95f,-2.09f,2.03f,.22f,1.81f,Red,242);
                V high=P(x-s*.7f,y-3.76f,-1.95f),low=P(x+s*.46f,12.63f,-reach);
                Beam(low,high,.69f,.81f,Cream,141);
                Beam(low+X*s*.31f-Z*.37f,high+X*s*.31f-Z*.37f,.075f,.15f,Bronze,242);
                Box(low.x,12.58f,low.z,1.2f,.63f,1.35f,Stone);
            }
            for(int j=0;j<3;j++){
                float y=12.22f+3.27f*j,d=7.98f-j*1.65f;
                Box(s*3.1f,y,-d*.5f,9.2f,.5f,d,Cream);
                Box(s*3.1f,y-.26f,-d*.5f,9.38f,.18f,d+.1f,Iron,143);
                Box(s*3.1f,y+.34f,-d+.63f,9.25f,.27f,1.33f,j==0?Red:Stone,242);
                Box(s*3.1f,y+1.57f,-d+2.14f,8.72f,2.55f,2.45f,Glass,240);
                for(int k=-4;k<=4;k++)Box(s*3.1f+k*1.04f,y+1.55f,-d+.85f,.084f,2.52f,.24f,Iron,143);
                Box(s*3.1f,y+2.97f,-d+1.6f,9.21f,.23f,3.49f,Cream);
            }
            // Tall concrete blades lean back towards a recessed machine room.
            // Alternate flat terraces and a curved observation gallery.
            for(int k=0;k<3;k++){
                float x=s*(.12f+1.73f*k),y=31.4f+shoulder-3.64f*k;
                Beam(P(x-.77f*s,18.84f,-3.33f),P(x-.77f*s,y+3.48f,-.39f),.48f,1.62f,Cream,141);
                Beam(P(x-.49f*s,19.02f,-4.03f),P(x-.49f*s,y+3.45f,-1.06f),.086f,.17f,Red,242);
                Box(x-.77f*s,y+3.48f,-.39f,.53f,.18f,1.78f,Copper,242);
                Box(x-.13f*s,y+.87f,.45f,1.72f,2.1f,1.79f,Iron,143);
                for(int m=0;m<4;m++)
                    Box(x-.13f*s,y+.45f+.382f*m,-.534f,1.39f,.087f,.32f,Blue,143);
            }
            for(int tier=0;tier<2;tier++){
                float y=21.72f+tier*3.69f,d=3.55f-.48f*tier;
                V o=P(s*3.24f,y,-1.51f);
                V Arc(int k,float r)=>o+P(r*Sin(PI*(k/16f-.5f)),0,-r*Cos(PI*(k/16f-.5f)));
                for(int k=0;k<16;k++){
                    V u=Arc(k,d),v=Arc(k+1,d);
                    Beam(u,v,.53f,.38f,Cream,141);
                    Beam(u+Y*.15f,v+Y*.15f,.59f,.131f,Red,242);
                    Beam(u+Y*1.29f,v+Y*1.29f,.095f,.091f,Iron);
                    Beam(u,u+Y*1.3f,.086f,.078f,Iron);
                    Panel(o,u,v,Arc(k+1,d*.5f),Stone);
                    V b=Arc(k,d-.85f),c=Arc(k+1,d-.85f);
                    Panel(b,c,c+Y*3.48f,b+Y*3.48f,Glass,240);
                    Beam(b,b+Y*3.46f,.107f,.21f,Iron);
                    Beam(b+Y*3.37f,c+Y*3.37f,.65f,.33f,Cream,141);
                    Panel(o+Y*3.37f,b+Y*3.37f,c+Y*3.37f,Arc(k+1,(d-.85f)*.5f)+Y*3.37f,Stone);
                }
            }
            for(int j=0;j<4;j++){
                float x=s*(j*2.61f-.72f);
                // On the west side the viaduct crosses under the terrace.
                // Keep the supports behind the train and carry the roof out
                // above the contact wire, instead of through the loading gauge.
                if(s<0){
                    Beam(P(x,-11,5.37f),P(x,12.14f,.81f),.89f,1.24f,Cream,141);
                    Box(x,12.38f,-3.39f,1.16f,.65f,8.82f,Stone);
                }else{
                    Beam(P(x,-11,1.33f),P(x,12,-6.88f),.89f,1.26f,Cream,141);
                    Box(x,11.67f,-5.25f,1.16f,.67f,4.31f,Stone);
                }
            }
        }
        Frame(P(1.8f,0,121.3f),-11);
        Ring(P(0,41.56f,-.774f),7.86f,.48f,.25f,Iron);
        Ring(P(0,43.94f,-.774f),7.59f,.47f,.18f,Copper,243);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<3;j++){
                float x=s*(5.54f+j*.492f),y=39.64f-j*2.39f;
                Box(x,(y+17)*.5f,-7.12f+j*.43f,.374f,y-17,1.48f,Cream);
                Box(x,y-.71f,-7.92f+j*.43f,.256f,1.09f,.17f,Red,242);
            }
            for(int j=0;j<3;j++){
                Box(s*7.47f,31.88f-j*4.19f,-4.78f,3.47f,.33f,2.1f,Cream);
                Box(s*7.47f,31.61f-j*4.19f,-5.48f,3.43f,.18f,.78f,Iron,143);
            }
        }
        // Depth under the front canopy. The platform follows the oblique line.
        Frame(Ferrovia.Origin(1),Ferrovia.Angle(1));
        // The west end of this canopy meets the open lift shaft.
        for(int j=-2;j<=3;j++){
            float x=j*5.642f;
            Beam(P(x,3.88f,3.48f),P(x,5.74f,6.47f),.24f,.27f,Blue);
            Box(x,5.68f,4.1f,.22f,.29f,5.34f,Iron,143);
            Box(x,2.02f,3.42f,.46f,4.07f,.43f,Stone);
            if(j==3)continue;
            Box(x+2.82f,5.43f,2.21f,3.49f,.095f,.22f,0xffe19b,244);
            Box(x+2.82f,2.87f,6.7f,5.4f,5.4f,.32f,Dark,240);
            for(int k=0;k<4;k++)Box(x+.66f+1.4f*k,2.86f,6.49f,.12f,5.46f,.35f,Bronze,242);
            Box(x+2.82f,3.85f,6.08f,5.65f,.305f,.99f,Cream);
        }
    }
    void PowerHall(){
        Frame(P(-43,22.86f,102.6f));
        // North lights with a steep glazed face and a shallow sheet-metal back.
        for(int i=0;i<5;i++){
            float x=-13.34f+i*5.34f;
            V a=P(x,0,0),b=P(x+1.16f,3.05f,0),c=P(x+5.34f,0,0);
            Panel(a,b,b+Z*8.72f,a+Z*8.72f,Glass,241);
            Panel(b,c,c+Z*8.72f,b+Z*8.72f,Blue,242);
            Panel(a,b,c,(a+c)*.5f-Y*.08f,Bronze,158);
            for(int k=0;k<6;k++)Beam(a+Z*k*1.69f,b+Z*k*1.69f,.12f,.1f,Iron);
            Beam(b,b+Z*8.8f,.23f,.216f,Red,242);
            Beam(a,b,.24f,.24f,Cream,141);Beam(b,c,.21f,.23f,Cream,141);
        }
        Box(0,.06f,-.24f,27.34f,.52f,1.53f,Cream);
        Box(0,-.53f,-.36f,27.65f,.34f,1.4f,Iron,143);
        for(int j=0;j<4;j++){
            V top=P(8.6f-5.34f*j,7.74f+j*4.73f,14.67f-2.14f*j);
            Ring(top-Y*2.54f,1.74f,.91f,.18f,Iron);
            Ring(top-Y*1.69f,2.04f,.083f,.093f,Copper);
            for(int k=0;k<12;k++){
                float a=k*PI/6;
                V p=top+P(2.04f*Cos(a),-2.54f,2.04f*Sin(a));
                Beam(p,p+Y*.89f,.068f,.067f,Iron);
            }
            V heel=P(top.x,0,top.z-2.23f);
            Beam(heel,top-P(0,2.39f,1.73f),.18f,.16f,Red,242);
        }
        // Slotted extraction louvres in the short wall facing the tracks.
        for(int j=0;j<5;j++){
            float x=10.77f-j*5.449f;
            for(int k=0;k<6;k++)Box(x,-6.1f-k*.47f,-1.23f,3.93f,.11f,.52f,Blue,143);
            Box(x,-5.62f,-1.41f,4.12f,.21f,1.31f,Cream);
        }
    }
    void Lifts(){
        // Terraces wrap the sides of the two shafts, outside the moving cars.
        for(int i=0;i<2;i++){
            int s=i==0?-1:1,stops=i==0?6:7;
            float z=i==0?15.02f:27.08f;
            Frame(P(i==0?-4.11f:4.05f,.343f-.072f*(i==0?16.5f:29.4f),z),-s*90);
            for(int j=1;j<=stops;j++){
                float y=j*3.34f;
                for(int side=-1;side<=1;side+=2){
                    float w=2.39f+(j%3)*.535f;
                    float x=side*(1.37f+.5f*w);
                    float d=1.44f+(stops-j)*.123f;
                    Box(x,y,-.14f,w,.236f,2*d,Cream);
                    Box(x,y-.145f,d-.274f,w,.1f,.33f,Red,242);
                    Box(x,y-.194f,.17f,w,.135f,d,Iron,143);
                    // Recessed ribbon windows, forward-projecting slab and sunshade.
                    Box(x,y+1.21f,-.37f,w-.08f,2.05f,1.42f,Glass,240);
                    Box(x,y+2.34f,.418f,w,.26f,2.038f,Stone);
                    for(int n=0;n<=4;n++){
                        float q=x+w*(n/4f-.5f);
                        Box(q,y+1.2f,.426f,.082f,2.14f,.193f,Iron,143);
                        Box(q,y+.568f,d-.24f,.044f,.92f,.052f,Blue,143);
                    }
                    for(int n=0;n<3;n++)Box(x,y+.43f+n*.261f,d-.224f,w,.034f,.048f,n==2?Copper:Iron,143);
                    for(int k=0;k<2;k++){
                        float u=x+w*(k==0?-.36f:.36f);
                        // At street level tie the slab right through the masonry.
                        // The full-height diagonals would cross the shop signs.
                        if(j==1){
                            Box(u,y-.27f,-.04f,.23f,.203f,2*d-.22f,Blue,143);
                            Box(u,y-.431f,-.33f,.22f,.163f,2*d-1.21f,Stone);
                        }else{
                            Beam(P(u,y-.86f,.53f),P(u,y-.164f,d-.26f),.145f,.159f,Blue);
                        }
                    }
                }
                Box(0,y+.195f,1.46f,2.65f,.16f,.34f,Iron,143);
                Box(0,y+.227f,1.65f,1.92f,.053f,.075f,Copper,243);
                for(int sgn=-1;sgn<=1;sgn+=2){
                    Box(sgn*1.31f,y+1.51f,1.381f,.136f,2.49f,.162f,Blue,143);
                    for(int k=0;k<3;k++)
                        Box(sgn*1.31f,y+1.06f+.125f*k,1.493f,.22f,.054f,.076f,Stone,243);
                }
            }
            float top=stops*3.34f+2.99f;
            for(int j=0;j<3;j++){
                float h=4.59f-j*.92f;
                Box(0,top+.98f+h*.5f,-.86f+j*.65f,1.63f,h,.427f,j==0?Red:Stone);
                Box(0,top+h+.96f,-.86f+j*.65f,1.81f,.186f,.586f,Iron,143);
            }
            // The lintel above the sidewalk stops well above head height.
            Box(0,3.063f,1.832f,3.46f,.194f,1.266f,Cream);
            Box(0,3.02f,2.524f,3.53f,.243f,.178f,Red,242);
            for(int sgn=-1;sgn<=1;sgn+=2){
                Beam(P(1.17f*sgn,4.07f,1.425f),P(1.17f*sgn,3.138f,2.44f),.056f,.063f,Iron);
                Box(sgn*1.13f,2.872f,1.965f,.379f,.088f,.267f,0xffde9f,244);
            }
        }
    }
    void Signals(){
        // Small hooded glass route repeaters on alternate truss bays.
        for(int line=0;line<3;line++){
            Frame(Ferrovia.Origin(line),Ferrovia.Angle(line));
            for(int k=-12;k<=12;k++){
                float x=(k*2+.5f)*1.81f;
                if(Abs(x)>Ferrovia.Mouth(line,(int)Sign(x))-1.8f)continue;
                Box(x,-.781f,-2.314f,.937f,.458f,.187f,Iron,143);
                Box(x,-.541f,-2.406f,1.003f,.072f,.364f,Stone,143);
                for(int j=-1;j<=1;j++){
                    float a=x+j*.238f;
                    float dx=line==1?-.058f:.058f;
                    Panel(P(a-.075f-dx,-.926f,-2.419f),P(a+.075f-dx,-.926f,-2.419f),
                          P(a+.075f+dx,-.633f,-2.419f),P(a-.075f+dx,-.633f,-2.419f),Copper,247+line,x);
                }
            }
        }
    }
    public static Mesh Build(){
        var g=new DinamoWorks();
        g.Concourse();g.PowerHall();g.Lifts();g.Signals();
        var m=new Mesh{name="Milano | pensiline e trasmissioni"};
        if(g.pos.Count>65534)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        m.SetVertices(g.pos);m.SetNormals(g.normals);m.SetColors(g.colors);m.SetUVs(0,g.uv);
        m.SetTriangles(g.tris,0);m.RecalculateBounds();
        return m;
    }
}
