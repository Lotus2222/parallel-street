using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        static void Effigies(){
            Begin("PN Three immortals",-32,-4.67f,183,-12);

            // A single hotel, ten floors. Four vertical strips of dark tile
            // and inset guest rooms remain exposed between the long robes.
            B(0,15.2f,1.67f,45.92f,31.8f,11.7f,0x443837,Icon);
            B(0,31.18f,1.61f,45.93f,.35f,11.72f,0x282529,Icon);
            B(0,.14f,-.12f,46.88f,1.49f,14.06f,0x44382e,Icon);
            B(0,.94f,-.16f,47.21f,.23f,14.49f,0x837667,Icon);
            for(int i=-3;i<=3;i+=2){
                float x=6.92f*i;
                B(x,10.83f,-4.27f,3.72f,20.04f,.71f,0x1e2027,Icon);
                for(int j=0;j<6;j++){
                    float y=2.7f+3.22f*j;
                    int glass=Tone(0x676059,.51f+.25f*Cos(11*i+7*j));
                    B(x,y,-4.66f,2.3f,1.98f,.11f,0x151723,Icon);
                    B(x,y,-4.74f,1.88f,1.51f,.07f,glass,Icon);
                    for(int side=-1;side<=1;side+=2){
                        B(x+.512f*side,y,-4.79f,.074f,1.58f,.08f,0x282222,Icon);
                        B(x,y+.821f*side,-4.8f,2.12f,.131f,.33f,0x4b4039,Icon);
                    }
                    B(x,y+.39f,-4.78f,1.91f,.057f,.08f,0x332b2c,Icon);
                    for(int k=0;k<4;k++)
                        B(x,y+1.08f+.269f*k,-4.64f,3.49f,.046f,.033f,0x383238,Icon);
                }
            }
            // Wrapped end wall. From the bridge only the corners are seen.
            for(int side=-1;side<=1;side+=2){
                B(22.84f*side,12.18f,-4.89f,.77f,23.16f,1.91f,0x9b3428,Icon);
                for(int k=0;k<2;k++)
                    B((22.59f+k*.53f)*side,12.21f,-5.9f,.087f,22.83f,.168f,0xe79f4a,Icon);
                for(int j=0;j<18;j++){
                    float y=1.62f+1.19f*j;
                    B(22.84f*side,y,-5.95f,.51f,.121f,.11f,0xe5ae58,Icon);
                    B(22.84f*side,y+.57f,-5.95f,.51f,.121f,.11f,0xe5ae58,Icon);
                    B(22.96f*side,y+.31f,-5.95f,.117f,.54f,.11f,0xe5ae58,Icon);
                }
                for(int j=0;j<9;j++)for(int k=0;k<3;k++){
                    V p=X*23*side+Y*(2.71f+3.21f*j)+Z*(3.61f*k-2.09f);
                    PlainBox(p,X*.095f,Y*.86f,Z*.95f,0x1c1d21,Icon);
                    PlainBox(p+X*.09f*side,X*.109f,Y*.061f,Z*1.12f,0x716453,Icon);
                }
            }
            for(int i=-1;i<=1;i++)new Effigy(i).Carve();
            ShadeEffigies();
            Finish(false);
        }

        // Upright sections, facing -Z. Depth measures forward projection.
        sealed class Effigy {
            const int ochre=0xe3992c,gilt=0xffd673,jade=0x4c9184,red=0xcb3221,
                cochineal=0x9e2024,sable=0x292025,ash=0xffefcd;
            readonly int order,robe,trim,hair,skin;
            readonly float level,shoulder;
            readonly V foot;
            public Effigy(int i){
                order=i;
                foot=X*(13.84f*i)-Z*(i==0?.18f:0);
                shoulder=i<0?33.88f:i==0?33.34f:33.19f;
                level=i<0?37.37f:i==0?37.12f:37.03f;
                robe=i<0?0xd87926:i==0?0xc64440:0x4e9c82;
                trim=i<0?0x91c8c4:i==0?0xbc2439:0x407a70;
                hair=i<0?ash:i==0?0x393032:0x372a2c;
                skin=i<0?0xffc9ac:i==0?0xf8aa80:0xf09a6b;
            }
            V P(float x,float y,float d)=>foot+X*x+Y*y-Z*d;

            // Wrapped surface. Derive each normal from the actual neighbouring
            // vertices, including flutes, so the light follows the cast folds.
            static void Skin(int n,int rows,int c,System.Func<float,float,V> point){
                int first=pts.Count;
                for(int j=0;j<=rows;j++)
                    for(int i=0;i<n;i++)Pt(point(i*2*PI/n,(float)j/rows),Y,c,Icon);
                for(int j=0;j<=rows;j++)for(int i=0;i<n;i++){
                    int k=first+j*n+i,l=i==0?k+n-1:k-1,r=i+1==n?k-n+1:k+1;
                    V a=pts[r]-pts[l],b=pts[j<rows?k+n:k]-pts[j>0?k-n:k];
                    normals[k]=V.Cross(a,b).normalized;
                    if(j==rows)continue;
                    Tri(k,r,r+n);Tri(k,r+n,k+n);
                }
            }
            static void Bulb(V p,float w,float h,float d,int c,int n=10){
                Skin(n,n/2,c,(a,v)=>{
                    float t=(v-.5f)*(PI-.014f);
                    return p+Y*(Sin(t)*h)-(X*(w*Sin(a))+Z*(d*Cos(a)))*Cos(t);
                });
            }
            // Sweep once with a transported section, so changing curvature
            // does not produce open joints on fingers, brows or the beard.
            static void Curve(V a,V b,V c,V d,float width,float tip,int color,int steps=8,float swell=0){
                V axis=V.zero;
                int n=width>.29f?9:6;
                for(int i=0;i<=steps;i++){
                    float t=(float)i/steps,s=1-t;
                    V p=s*s*s*a+3*t*s*s*b+3*t*t*s*c+t*t*t*d;
                    V forward=(s*s*(b-a)+2*s*t*(c-b)+t*t*(d-c)).normalized;
                    if(i==0)axis=Abs(forward.z)<.93f?Z:X;
                    V ortho=V.Cross(forward,axis).normalized;
                    axis=V.Cross(ortho,forward).normalized;
                    float radius=Max(.007f,Lerp(width,tip,t)+swell*Sin(t*PI));
                    float slope=(width-tip-PI*swell*Cos(t*PI))/Max(.1f,(d-a).magnitude);
                    for(int j=0;j<n;j++){
                        float rad=2*PI*j/n;
                        V dir=axis*Cos(rad)+ortho*Sin(rad);
                        int k=pts.Count,l=j==n-1?k-n+1:k+1;
                        Pt(p+radius*dir,(dir+forward*slope).normalized,color,Icon);
                        if(i==0)continue;
                        Tri(k-n,l-n,l);Tri(k-n,l,k);
                    }
                }
            }
            static void Band(V p,float w,float d,float r,int c,int n=24){
                V prev=p-Z*d;
                for(int i=1;i<=n;i++){
                    float t=i*2*PI/n;
                    V next=p+X*(Sin(t)*w)-Z*(Cos(t)*d);
                    Tube(prev,next,r,c,Icon,6);
                    prev=next;
                }
            }
            static void Rod(V a,V b,float w,int c)=>Tube(a,b,w,c,Icon,6);
            public void Carve(){
                Coat();

                // Model the features in head space, then fit the whole
                // assembly, including ears, cap and beard, to its bay.
                int first=pts.Count;
                Portrait();
                if(order>=0)Crown();
                V origin=P(0,level,.39f), mount=P(0,level,4.58f);
                V scale=new V(order<0?.69f:.657f,.68f,.731f);
                V reciprocal=new V(1/scale.x,1/scale.y,1/scale.z);
                for(int i=first;i<pts.Count;i++){
                    pts[i]=mount+V.Scale(pts[i]-origin,scale);
                    normals[i]=V.Scale(normals[i],reciprocal).normalized;
                }
                if(order<0)Elder();
                if(order==0)Scroll();
                if(order>0)Tablet();
            }

            // Plumb mosaic cladding rounds gently over the concrete. It
            // widens into the joined shoulders above the exposed window bays.
            float Reach(float y,int side){
                float outside=side==order?2.32f:0;
                float h=SmoothStep(0,1,(y-19.68f)/6.81f);
                float low=5.04f+.19f*Sin(y*.125f);
                return Lerp(low,6.92f+outside,h)-(outside>.001f?1.77f:0)*SmoothStep(0,1,(y-32.15f)/1.8f);
            }
            float DepthAt(float x,float y){
                float t=SmoothStep(0,1,(y-20)/9);
                float u=x/Reach(y,x<0?-1:1);
                float fold=.11f*Cos(x*2.32f+.09f*y+order)*t;
                float tuck=SmoothStep(0,1,(y-32.24f)/1.88f);
                return 6.56f+.19f*Sin(y*.102f)-.63f*u*u-.56f*Pow(Abs(u),8)+fold-1.29f*tuck;
            }
            V A(float x,float y,float offset=.1f)=>P(x,y,DepthAt(x,y)+offset);
            void Coat(){
                const int cols=32,rows=48;
                for(int i=0;i<=rows;i++){
                    float y=Lerp(.92f,shoulder,(float)i/rows);
                    for(int j=0;j<=cols;j++){
                        float u=j*2f/cols-1;
                        float x=u*Reach(y,u<0?-1:1),h=y-.55f*Pow(u,6)*SmoothStep(0,1,(y-30)/3);
                        float nx=DepthAt(x+.1f,h)-DepthAt(x-.1f,h);
                        float ny=DepthAt(x,h+.1f)-DepthAt(x,h-.1f);
                        V n=(X*nx+Y*ny-Z*.2f).normalized;
                        float shade=.965f+.031f*Cos(j*2.71f+i)+.036f*Sin(j*4.72f)-.159f*u*u;
                        int c=order<0&&h<26.5f&&Abs(x)<5.08f?trim:robe;
                        int k=pts.Count;
                        Pt(A(x,h,0),n,Tone(c,shade),Icon);
                        if(i!=0&&j!=0){
                            Tri(k-cols-2,k-1,k);
                            Tri(k,k-cols-1,k-cols-2);
                        }
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    V last=V.zero;
                    for(int i=0;i<=rows;i++){
                        float y=Lerp(.92f,shoulder,(float)i/rows);
                        float h=y-.55f*SmoothStep(0,1,(y-30)/3);
                        V p=A(s*Reach(y,s),h,0);
                        float depth=s==order?12.76f:4;
                        if(i>0){
                            Quad(last,p,p+Z*depth,last+Z*depth,Tone(robe,.67f),Icon,X*s);
                            Rod(last-Z*.053f,p-Z*.053f,.083f,i<30?gilt:ochre);
                        }
                        last=p;
                    }
                }
                // Dome of the shoulders with a collared seat for each head.
                Bulb(P(0,shoulder-.69f,1.38f),6.86f,1.04f,4.98f,robe,20);
                Bulb(P(0,shoulder+.17f,4.14f),2.33f,2.41f,2.17f,skin,18);
                for(int s=-1;s<=1;s+=2){
                    V Collar(float t,float w){
                        float x=Lerp(3.72f,.05f,t)+w;
                        float y=shoulder-.14f-7.65f*Pow(t,.68f)+.41f*w;
                        return A(x*s,y,.141f);
                    }
                    for(int i=0;i<18;i++){
                        float a=(float)i/18,b=(i+1f)/18;
                        Quad(Collar(a,-.34f),Collar(a,.49f),Collar(b,.49f),Collar(b,-.34f),
                            order>0?0xb55027:0x842731,Icon,-Z);
                        Rod(Collar(a,.49f),Collar(b,.49f),.081f,gilt);
                        Rod(Collar(a,-.34f),Collar(b,-.34f),.083f,gilt);
                        if(i%2==0)Rod(Collar(a,-.19f)-Z*.067f,Collar(b,.31f)-Z*.067f,.081f,ochre);
                    }
                }
                float waist=order<0?26.35f:order==0?25.51f:22.7f;
                Strip(waist,1.22f,.32f,order<0?0xb32327:0x952731);
                Strip(waist+.62f,.14f,.32f,gilt);
                Strip(waist-.63f,.15f,.32f,ochre);
                for(int i=-3;i<=3;i++){
                    float x=1.64f*i;
                    V p=A(x,waist-.31f+.009f*x*x,.25f);
                    if(order<0)PlainBox(p,X*.54f,Y*.3f,Z*.11f,0x99ac95,Icon);
                    else Bulb(p,.43f,.36f,.14f,i%2==0?ash:gilt,8);
                }
                if(order<=0){
                    for(int s=-1;s<=1;s+=2){
                        int rowsOfSeals=order<0?6:5;
                        for(int j=0;j<rowsOfSeals;j++)
                            Seal(s*(order<0?3.29f:3.49f),8.3f+j*3.11f,1.19f,j+s);
                    }
                }
                if(order<0)Longevity();
                if(order==0)Fortune();
                if(order>0)Clouds();
            }
            void Strip(float h,float width,float drop,int c,float rise=.116f){
                V At(int i,float dy){
                    float t=i/16f;
                    return A(4.98f*t,h+dy-drop*(1-t*t),rise);
                }
                for(int i=-16;i<16;i++){
                    float w=width*.5f;
                    Quad(At(i,-w),At(i,w),At(i+1,w),At(i+1,-w),c,Icon,-Z);
                }
            }
            // Circular seal-script medallions. The engraved bar layouts
            // rotate between round, squared and crossed variants.
            void Seal(float x,float y,float r,int variation){
                V center=A(x,y,.217f);
                int color=order<0?0xb61628:0x922126;
                V EdgeAt(float a)=>A(x+r*Sin(a),y+r*Cos(a),.21f);
                for(int i=0;i<20;i++){
                    V a=EdgeAt(i*PI*.1f),b=EdgeAt((i+1)*PI*.1f);
                    Face(center,a,b,color,Icon);
                    Rod(a,b,.049f,order<0?0x852124:red);
                }
                V Bar(float x0,float y0)=>A(x+x0*r,y+y0*r,.27f);
                float w=.095f*r;
                void Mark(float a,float b,float c,float d)=>Rod(Bar(a,b),Bar(c,d),w,0x34191a);
                Mark(-.83f,0,.83f,0);
                for(int s=-1;s<=1;s+=2){
                    if(variation%3==0){
                        Mark(-.56f,s*.61f,.56f,s*.61f);
                        Mark(s*.47f,-.45f,s*.47f,.45f);
                        Mark(0,.96f*s,0,.45f*s);
                    }else{
                        Mark(-.78f,.36f*s,.78f,.36f*s);
                        Mark(s*.39f,.47f,s*.39f,.82f);
                        Mark(s*.58f,-.24f,s*.58f,-.62f);
                    }
                }
                if(variation%2==0)Mark(0,-.85f,0,.85f);
                else Mark(-.3f,-.68f,.28f,-.68f);
            }
            void Pendant(float y,int color){
                V Knot(float x,float h)=>A(x,y+h,.277f);
                for(int i=0;i<8;i++){
                    float a=i*PI*.25f;
                    Bulb(Knot(.87f*Cos(a),.93f*Sin(a)),.39f,.42f,.181f,color,8);
                }
                Bulb(Knot(0,0),.82f,.95f,.26f,color,12);
                Bulb(Knot(0,0)-Z*.219f,.36f,.43f,.181f,gilt,12);
                for(int s=-1;s<=1;s+=2){
                    Curve(Knot(0,-2.14f),Knot(s*1.82f,-1.24f),Knot(s*1.86f,-3.26f),Knot(0,-2.16f),.112f,.104f,color);
                    Curve(Knot(0,-2.17f),Knot(.31f*s,-2.68f),Knot(.76f*s,-2.91f),Knot(.95f*s,-3.34f),.148f,.071f,color);
                }
            }
            void Longevity(){
                Strip(6.16f,1.62f,.15f,ochre);
                Strip(6.96f,.13f,.15f,cochineal,.168f);
                Strip(5.31f,.21f,.15f,cochineal,.168f);
                for(int j=0;j<6;j++)if(j!=4)Seal(0,7.91f+j*3.27f,1.17f,j+3);
                for(int j=-3;j<=3;j++){
                    int c=j==0?red:Abs(j)==1?gilt:Abs(j)==2?cochineal:0x31392d;
                    V p=A(j*.359f,3.12f,.15f);
                    PlainBox(p,X*.182f,Y*2.143f,Z*.112f,c,Icon);
                }
                for(int s=-1;s<=1;s+=2){
                    Bulb(A(3.82f*s,6.51f,.31f),.54f,.47f,.21f,red,10);
                    for(int j=0;j<2;j++){
                        V m=A(s*(3.17f+j*1.21f),6.17f,.29f);
                        Curve(m,m+Y*.32f,m-X*.41f,m-X*.62f-Y*.37f,.32f,.046f,0x376957);
                    }
                }
                for(int side=-1;side<=1;side+=2){
                    Curve(A(0,21.08f),A(1.76f*side,22.32f),A(1.39f*side,19.53f),A(0,21.06f),.104f,.08f,ochre);
                    Curve(A(0,21.04f),A(.34f*side,20.73f),A(.61f*side,20.31f),A(.83f*side,19.82f),.119f,.086f,ochre);
                }
                Rod(A(0,18.25f,.35f),A(0,22.92f,.37f),.079f,ochre);
            }
            void Fortune(){
                Seal(0,6.42f,1.25f,4);Seal(0,14.64f,1.47f,1);
                Pendant(19.81f,0x7ab397);
                Pendant(11.21f,ochre);
                Strip(6.14f,.78f,.08f,0xe19244,.157f);
                Strip(6.14f,.18f,.08f,sable,.169f);
                for(int i=-9;i<=9;i++){
                    float x=i*.516f;
                    Bulb(A(x,4.81f+.013f*x*x,.27f),.134f,.139f,.107f,ash,8);
                    Bulb(A(x,4.24f+.018f*x*x,.27f),.211f,.21f,.156f,ash,8);
                }
                for(int j=0;j<6;j++)for(int s=-1;s<=1;s+=2){
                    int c=j%3==0?gilt:j%3==1?0x32616c:0x791b2a;
                    V W(float x,float y)=>A(s*x,y-j*.279f,.19f);
                    Rod(W(0,3.72f),W(2.68f,2.12f),.17f,c);
                    Rod(W(2.68f,2.12f),W(5,3.33f),.17f,c);
                }
            }

            void Cloud(float x,float y,float scale=1){
                V C(float a,float b)=>A(x+a*scale,y+b*scale,.244f);
                V[] rim={C(-1.3f,-.28f),C(-1.34f,.02f),C(-1.13f,.28f),C(-.83f,.29f),
                    C(-.62f,.66f),C(-.23f,.8f),C(.1f,.79f),C(.46f,.6f),C(.58f,.28f),
                    C(.81f,.37f),C(1.12f,.26f),C(1.31f,.11f),C(1.33f,-.12f),C(1.23f,-.29f)};
                V core=C(-.12f,-.16f);
                for(int i=0;i<rim.Length;i++){
                    V a=rim[i],b=rim[(i+1)%rim.Length];
                    Face(core,a,b,ash,Icon);
                    Rod(a,b,.09f*scale,sable);
                }
                V lift=-Z*.048f;
                Curve(C(.92f,-.22f)+lift,C(-1.18f,-.49f)+lift,C(-.58f,.87f)+lift,C(-.07f,.49f)+lift,.071f,.063f,sable,7);
                Curve(C(-.07f,.49f)+lift,C(.42f,.34f)+lift,C(.29f,.07f)+lift,C(-.08f,.14f)+lift,.065f,.056f,sable,5);
            }
            void Clouds(){
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<2;j++){
                        float x=s*(2.37f+.22f*j);
                        Rod(A(x,6.32f,.132f),A(x,21.77f,.131f),.097f,j==0?gilt:cochineal);
                    }
                    for(int j=0;j<7;j++)
                        Cloud(s*(2.56f+.39f*Sin(j*2)),3.14f+3.24f*j,.968f);
                    Cloud(s*4.73f,30.88f,.84f);
                    Cloud(s*3.41f,28.16f,.79f);
                    Cloud(s*2.87f,24.91f,.75f);
                    for(int j=0;j<3;j++){
                        V Q(float x,float h)=>A(s*x,h,.264f);
                        float h=16.71f+1.73f*j;
                        Curve(Q(.14f,h),Q(2.21f,h+.24f),Q(1.69f,h+2.18f),Q(.62f,h+1.43f),.243f,.089f,ochre,8);
                    }
                    for(int j=0;j<3;j++){
                        int c=j==0?cochineal:j==1?gilt:sable;
                        Rod(A(0,1.3f+j*.33f,.19f),A(s*3.12f,4.56f+j*.33f,.22f),.171f,c);
                    }
                }
                V p=A(0,9.61f,.21f);
                Bulb(p,1.62f,1.54f,.32f,ochre,16);
                Bulb(p-Z*.27f,.921f,.939f,.213f,sable,14);
                PlainBox(p-Z*.44f,X*.32f,Y*.32f,Z*.089f,gilt,Icon);
                for(int i=-2;i<=2;i++){
                    V v=p+X*i*.59f;
                    Curve(v+Y*.61f,v+Y*1.72f-X*.67f,v+Y*2.46f+X*.43f,
                        v+Y*(4.29f-.73f*Abs(i)),.36f,.013f,0xcc231b,9);
                }
                Cloud(0,14.7f,1.05f);
                // Nested semicircles in the hem of the sea-green robe.
                for(int j=0;j<3;j++){
                    for(int i=0;i<3;i++){
                        float cy=2.05f+1.16f*j,r=.98f+.24f*i;
                        int c=i==0?red:i==1?gilt:sable;
                        Curve(A(-r,cy,.277f),A(-r,cy+1.33f*r,.277f),A(r,cy+1.33f*r,.277f),A(r,cy,.277f),.135f,.134f,c,10);
                    }
                }
            }
            // The heads turn independently towards the road. The headdress,
            // features and beard are carved in the same coordinates.
            V Head(float x,float y,float d){
                float turn=order<0?.042f:order==0?.018f:-.032f;
                float tilt=order<0?.047f:order==0?.071f:.09f;
                return P(x*Cos(turn)+d*Sin(turn),level+y-tilt*d+.034f*order*x,
                    .39f+d*Cos(turn)-x*Sin(turn)+tilt*y);
            }
            void Portrait(){
                bool old=order<0;
                float width=old?3.82f:order==0?3.97f:3.68f;
                float Bell(float x)=>Exp(-x*x);
                // One continuous surface from the cheekbones to the eyes,
                // philtrum, bridge and tip. No separate balls on the cheeks.
                float Relief(float x,float y){
                    x=Abs(x);
                    float cheek=(old?.46f:.32f)*Bell((x-1.97f)/1.05f)*Bell((y+1.08f)/.81f);
                    float eyelid=-.18f*Bell((x-1.34f)/.75f)*Bell((y-.12f)/.38f);
                    float brow=.145f*Bell((x-1.37f)/1.22f)*Bell((y-.87f)/.48f);
                    float nose=.61f*Bell(x/.42f)*Bell((y+.26f)/1.2f)+.48f*Bell(x/.63f)*Bell((y+.88f)/.37f);
                    float mouth=.57f*Bell(x/1.35f)*Bell((y+1.89f)/.8f);
                    float temple=old?.36f*Bell((y-2.67f)/1.03f):0;
                    return cheek+eyelid+brow+nose+mouth+temple-(old?.26f*Bell(x/.214f)*Bell((y-3.6f)/1.58f):0);
                }
                float Side(float y)=>width+.22f*Bell((y+1.71f)/1.06f)+(old?.35f*Bell((y-3.81f)/1.56f):0);
                float Depth(float y)=>3.74f+(old?.51f*Bell((y-2.61f)/1.38f):0);
                float Section(float y)=>old&&y>0?Pow(y/5.73f,1.66f):y/(y<0?4.56f:4.39f);
                float Front(float x,float y){
                    float q=Section(y),r=x/Side(y);
                    return Depth(y)*Sqrt(Max(.001f,1-q*q-r*r))+Relief(x,y);
                }
                V Spot(float x,float y,float lift)=>Head(x,y,Front(x,y)+lift);
                int start=pts.Count;
                Skin(64,42,skin,(a,t)=>{
                    float v=Sin((t-.5f)*(PI-.006f));
                    float y=old&&v>0?5.73f*Pow(v,1f/1.66f):v*(v<0?4.56f:4.39f);
                    float r=Sqrt(1-v*v),x=-Sin(a)*r*Side(y);
                    float d=r*Cos(a)*Depth(y)+Relief(x,y)*SmoothStep(0,1,Cos(a)*2);
                    return Head(x,y,d);
                });
                // Warm the cheekbones, darken the sockets in the fired glaze.
                for(int k=start;k<pts.Count;k++){
                    V q=pts[k]-Head(0,0,0);
                    if(q.z>0)continue;
                    float x=Abs(q.x),y=q.y-.06f*q.z;
                    float blush=Bell((x-2.07f)/1.21f)*Bell((y+1.18f)/.68f);
                    float shade=1-.21f*Bell((x-1.55f)/1.36f)*Bell((y-.27f)/.56f);
                    paint[k]=Color32.Lerp(ColorFor(Tone(skin,shade)),ColorFor(0xd77c59),blush*.38f);
                }
                for(int s=-1;s<=1;s+=2){
                    V F(float x,float y,float d)=>Head(x*s,y,d);
                    V D(float x,float y,float h=.05f)=>Spot(x*s,y,h);
                    Bulb(F(width-.09f,-.51f,.31f),.67f,1.32f,.72f,skin,14);
                    Bulb(F(width+.15f,-.45f,.91f),.29f,.74f,.23f,0xb5684a);
                    Curve(F(width-.13f,-1.33f,1),F(width+.57f,-.44f,1.12f),F(width+.32f,.58f,1.22f),F(width-.16f,.1f,1),.133f,.082f,skin);
                    float lift=old?.15f:order==0?.01f:-.13f;
                    if(!old){
                        // Almond-shaped eyes inset behind the raised eyelid.
                        for(int j=0;j<12;j++){
                            V Lid(int i,float edge){
                                float t=i/12f;
                                return D(.63f+t*1.68f,.05f+.09f*t+Sin(t*PI)*edge,.094f);
                            }
                            Quad(Lid(j,.17f),Lid(j+1,.17f),Lid(j+1,-.238f),Lid(j,-.238f),0xe2c3a0,Icon,-Z);
                        }
                        Bulb(D(1.39f,.013f,.119f),.193f,.194f,.131f,0x433029,10);
                        Curve(D(.65f,.06f),D(1.11f,-.24f,.166f),D(1.96f,-.3f,.162f),D(2.34f,.14f),.035f,.027f,0x8a4b35,7);
                    }
                    Curve(D(.59f,.039f,.088f),D(1,.29f+lift,.21f),D(1.89f,.44f+lift,.21f),D(2.49f,.07f+lift,.057f),.031f,.043f,sable,9,.061f);
                    Curve(D(.83f,.45f),D(1.38f,.57f+lift,.118f),D(2.04f,.65f+lift,.14f),D(2.71f,.13f),.018f,.021f,Tone(skin,.72f),8,.013f);
                    Curve(D(.56f,.93f+lift,.08f),D(1.08f,.91f+lift,.212f),D(2.1f,1.95f+lift,.34f),D(2.96f,.57f),.101f,.015f,hair,11,.141f);
                    if(old){
                        Curve(D(.55f,1.15f),D(1.72f,1.48f,.401f),D(2.87f,1.59f,.24f),D(3.28f,-.13f),.102f,.024f,ash,10,.063f);
                        Curve(D(2.12f,-.32f),D(2.52f,-.16f),D(2.68f,-.22f),D(2.93f,-.41f),.021f,.012f,0xb87453,6);
                    }
                    Bulb(D(.48f,-.94f,-.008f),.331f,.26f,.301f,skin,12);
                    Bulb(D(.4f,-1.08f,.179f),.131f,.065f,.089f,0x693320,8);
                    Curve(D(.72f,-1.14f),D(1.23f,-1.27f,.12f),D(1.36f,-1.62f,.117f),D(1.42f,-2.04f),.015f,.013f,0xb9704f,6,.022f);
                }
                float smile=old?.39f:order==0?.205f:.142f;
                Curve(Spot(-1.23f,-2.08f+smile,.045f),Head(-.71f,-2.32f,4.35f),Head(.71f,-2.32f,4.35f),Spot(1.23f,-2.08f+smile,.045f),
                    .048f,.048f,0x762e25,12,old?.177f:.092f);
                if(old)Curve(Head(-1.02f,-1.87f,3.61f),Head(-.37f,-2.14f,4.32f),Head(.43f,-2.14f,4.32f),Head(1.02f,-1.87f,3.61f),.049f,.05f,ash,10,.051f);
                Curve(Spot(-1.04f,-2.29f+smile,.062f),Head(-.29f,-2.58f,4.15f),Head(.29f,-2.58f,4.15f),Spot(1.04f,-2.29f+smile,.062f),.047f,.048f,0xc5644a,11,.085f);
                Whiskers();
            }

            void Whiskers(){
                float length=order<0?10.96f:order==0?9.71f:9.36f;
                V Lock(float a,float t,float raised=0){
                    float r=1-.086f*t-.818f*Pow(t,6);
                    float phase=order+.34f*Sin(t*6);
                    float channel=.149f*Cos(17*a+phase)+.054f*Sin(27*a+3*t);
                    float x=-Sin(a)*r*((order<0?3.28f:2.61f)+.47f*Sin(t*PI)+channel);
                    float y=-2.89f-length*t+.97f*Sin(a)*Sin(a)+.19f*Sin(9*a+t)*t;
                    float d=2.97f+1.89f*Sin(2.03f*t)+Cos(a)*(1.075f*r+channel*r+raised);
                    return Head(x+.11f*Sin(5*t+order)+.089f*t,y,d);
                }
                Skin(78,21,hair,(a,t)=>Lock(a,t));
                // Layered, slightly uneven ends and lighter raised ridges.
                for(int i=-5;i<=5;i++){
                    float f=i/5f,r=f*.98f;
                    V root=Lock(-r,.012f,-.014f),finish=Lock(-r,.936f);
                    float hanging=.76f+.41f*Cos(i*4.7f+order)-.52f*f*f;
                    int c=Tone(hair,1.05f+.19f*Cos(i*2.59f));
                    Curve(root,Lock(-r,.25f,.49f),Lock(-r,.71f,.41f),
                        finish+X*(.83f*f+.19f*Sin(i))-Y*hanging,.091f,.026f,c,13,.206f);
                }
                for(int s=-1;s<=1;s+=2){
                    V F(float x,float y,float d)=>Head(x*s,y,d);
                    Curve(F(3.53f,1.89f,.84f),F(3.74f,.34f,1.13f),F(3.22f,-2.57f,2.71f),F(1.31f,-4.38f,3.41f),.33f,.28f,hair,11,.057f);
                    Curve(F(3.48f,1.92f,1.03f),F(3.52f,-.37f,1.71f),F(3.32f,-1.86f,2.81f),F(1.77f,-3.44f,3.32f),.126f,.053f,Tone(hair,1.21f),9,.084f);
                    Curve(F(.06f,-1.57f,4.02f),F(.84f,-1.24f,4.51f),F(1.97f,-1.84f,4.22f),F(1.87f,-3.29f,3.47f),.119f,.163f,hair,12,.186f);
                    Curve(F(.26f,-1.51f,4.1f),F(1.34f,-1.49f,4.66f),F(2.37f,-2.44f,4.08f),F(2.04f,-4.13f,3.93f),.078f,.017f,Tone(hair,1.19f),11,.096f);
                }
            }

            void Crown(){
                bool chief=order==0;
                int c=chief?0xc5803f:0x322b2c;
                float h=chief?3.39f:3.09f;
                V A(float x,float y,float d)=>Head(x,2.31f+y,d-.12f);
                Skin(44,5,c,(a,t)=>{
                    float w=3.86f+.57f*t;
                    return A(-w*Sin(a),h*t+.13f*Cos(a),w*Cos(a));
                });
                Bulb(A(0,h-.13f,0),4.44f,.295f,4.43f,c,20);
                for(int i=0;i<2;i++){
                    float radius=3.86f+.58f*i;
                    V last=A(0,h*i+.13f,radius);
                    for(int j=1;j<=36;j++){
                        float a=2*PI*j/36;
                        V p=A(radius*Sin(a),h*i+.13f*Cos(a),radius*Cos(a));
                        Rod(last,p,.145f,sable);
                        last=p;
                    }
                }
                V F(float x,float y)=>A(x,y,4.02f+.17f*y);
                float w0=chief?2.37f:1.62f;
                Quad(F(-w0,.03f),F(-w0,h),F(w0,h),F(w0,.03f),chief?0xad3b22:0xf49926,Icon,-Z);
                if(!chief)Face(F(-w0,h),F(0,h+.89f),F(w0,h),0xf49926,Icon);
                for(int s=-1;s<=1;s+=2){
                    if(chief){
                        V b=Head(s*9.29f,-2.05f,-.21f);
                        Edge(Head(s*3.1f,-2.25f,-.21f),b,.53f,sable,Icon,.31f);
                        Edge(b,Head(s*9.97f,.47f,-.22f),.327f,sable,Icon,.239f);
                    }else{
                        V b=Head(5.46f*s,-2.86f,-.2f);
                        Curve(Head(s*3.37f,-2.89f,.31f),Head(s*4.25f,-2.07f,0),b,
                            Head(6.11f*s,-3.63f,-.28f),.43f,.27f,sable);
                        Curve(Head(5.43f*s,-3.01f,-.28f),Head(7.42f*s,-3.02f,-.3f),
                            Head(8.44f*s,-5.14f,-.21f),Head(6.01f*s,-3.62f,-.27f),.148f,.068f,ash);
                    }
                    int edge=chief?ochre:cochineal;
                    Rod(F(s*w0,.03f),F(s*w0,h),.161f,edge);
                    Rod(F(s*w0,h),F(0,h+(chief?0:.89f)),.139f,edge);
                    if(chief){
                        Bulb(F(s*1.77f,.57f),.31f,.36f,.18f,gilt,8);
                        Bulb(F(s*1.77f,h-.47f),.31f,.36f,.18f,gilt,8);
                    }
                }
                PlainBox(F(0,1.22f)-Z*.143f,X*.91f,Y*.53f,Z*.126f,0xb19a72,Icon);
                if(chief)Bulb(A(0,h+1.02f,2.22f),1.08f,1.07f,1.11f,red,16);
            }
            // Sleeves gathered at the wrist. The forearm projects forward
            // from the shoulder while the cloth hangs well below the elbow.
            V Wrist(int s,float x,float y,float d,bool grip=false){
                V hand=P(x,y,d);
                V begin=P(s*4.96f,Min(y+.78f,level-6),4.4f);
                V end=hand+Z*1.59f-Y*.144f;
                V Fabric(float a,float t){
                    float w=Lerp(2.07f,1.48f,t)+.117f*Sin(a*9+.6f*t);
                    float drop=.59f*Sin(t*PI);
                    float gather=Sin(7*a+t*1.81f)*(.12f+.21f*Sin(t*PI));
                    float h=Lerp(3.23f,1.51f,t)+drop+.12f*Sin(a*7);
                    V bunch=X*s*(.72f*Sin(t*PI))-.29f*Y*Cos(a);
                    return V.Lerp(begin,end,t)+bunch+X*((w+gather)*Cos(a))-Y*((h+gather)*Sin(a)+drop);
                }
                Skin(36,13,robe,Fabric);
                for(int j=0;j<3;j++){
                    float d0=.865f+.061f*j;
                    Skin(36,2,j==1?trim:gilt,(a,t)=>{
                        V p=Fabric(a,d0+t*.06f);
                        return p+(X*Cos(a)-Y*Sin(a))*.063f;
                    });
                }
                Bulb(end,1.49f,1.53f,.51f,0x533531,16);
                // Turn the palm towards the held object and curl each finger
                // by a slightly different amount. Fingernails are pale glaze.
                Tube(end,hand,.91f,skin,Icon,12,.79f);
                Bulb(hand-Y*.07f,grip?.93f:1.35f,grip?1.18f:.78f,.97f,skin,14);
                for(int i=0;i<4;i++){
                    float offset=(i-1.5f)*.548f;
                    float length=i==1?1.61f:i==2?1.51f:i==0?1.36f:1.19f;
                    float bend=.093f*Sin((i+1)*1.71f);
                    V a=hand+Y*(grip?offset:-.26f+bend)+X*(grip?.51f*s:offset);
                    V b=a-Z*.92f+(grip?X*.61f*s:-Y*.19f);
                    V c=a-Z*(grip?1.45f:1.78f)+(grip?X*.21f*s:Y*.85f);
                    V e=a-Z*(grip?1.09f+bend:1.39f+bend)+(grip?-X*(length-.49f)*s:Y*length+X*offset*.087f);
                    Curve(a,b,c,e,.302f,.203f,skin,10,.024f);
                    Bulb(e,.21f,.22f,.207f,skin,8);
                    Bulb(e-Z*.178f,.125f,.149f,.057f,Tone(skin,1.12f),8);
                }
                V thumb=hand-X*(s*.74f)+Y*(grip?1.03f:.84f)-Z*.77f;
                Curve(hand-X*(s*.84f),hand-X*(s*1.57f)+Y*.24f,hand-X*(1.44f*s)+Y*1.36f-Z*.51f,
                    thumb,.42f,.28f,skin,11);
                Bulb(thumb,.31f,.292f,.274f,skin,10);
                // Woven cuff with vine motif.
                for(int j=0;j<7;j++){
                    float a=.3f+j*.424f;
                    V v=Fabric(a,.89f)+(X*Cos(a)-Y*Sin(a))*.128f;
                    Bulb(v,.128f,.14f,.119f,gilt,8);
                }
                return hand;
            }
            void Elder(){
                // Longevity peach, split at the tip and cupped in two leaves.
                V p=Wrist(1,3.36f,23.96f,8.41f);
                for(int s=-1;s<=1;s+=2){
                    V m=p+X*(s*.48f)+Y*2.21f+Z*.15f;
                    Bulb(m,1.46f,1.71f,1.79f,0xe7a63b,16);
                    Curve(m,m+Y*1.22f,m-X*.47f*s+Y*1.46f,m-X*.6f*s+Y*2.42f,
                        1.23f,.03f,0xd66639,8,.31f);
                    Curve(p+Y*.54f,p+Y*.84f+X*1.57f*s,p+Y*1.03f+X*s*1.78f,p+Y*2.16f+X*s*2.38f,
                        .38f,.028f,0x578258,8,.17f);
                }
                Wrist(-1,-5.71f,24.09f,8.42f,true);
                const int lacquer=0x743923;
                V K(float x,float y)=>P(x,y,9.14f);
                Curve(K(-5.26f,.97f),K(-5.31f,9),K(-6.11f,21),K(-5.54f,28.1f),.29f,.341f,lacquer,16);
                Curve(K(-5.54f,28.1f),K(-5.31f,32.44f),K(-6.21f,38.65f),K(-5.76f,40.33f),.34f,.44f,lacquer);
                Curve(K(-5.76f,40.31f),K(-4.46f,41.51f),K(-6.74f,41.48f),K(-6.34f,42.2f),.443f,.26f,lacquer);
                Bulb(K(-6.21f,41.91f),.991f,.647f,.641f,ochre,12);
                Curve(K(-6.46f,42.13f),K(-7.43f,42.44f),K(-7.24f,41.49f),K(-8.44f,42.68f),.314f,.066f,ochre);
                Curve(K(-5.88f,42.23f),K(-5.07f,42.43f),K(-5.72f,43.18f),K(-4.76f,43.61f),.172f,.018f,ochre);
                Bulb(K(-6.34f,41.99f)-Z*.6f,.186f,.121f,.091f,sable,8);
                for(int j=0;j<3;j++)Band(K(-5.71f-.057f*j,28.87f+j*.336f),.362f,.364f,.078f,ochre,8);
                Rod(K(-5.75f,40.02f),K(-7.93f,35.27f),.11f,ochre);
                Rod(K(-6.19f,39.64f),K(-7.61f,35.24f),.117f,red);
                Bulb(K(-7.73f,34.61f),.812f,.877f,.79f,ochre,12);
                Bulb(K(-7.92f,33.22f),1.72f,1.83f,1.69f,0xe4ad38,14);
                Band(K(-7.87f,34.48f),.77f,.77f,.16f,cochineal,12);
            }
            void Tablet(){
                V p=Wrist(-1,-3.62f,22.02f,8.38f);
                PlainBox(p+Y*1.36f+Z*.11f,X*1.73f,Y*.91f,Z*1.08f,ochre,Icon);
                PlainBox(p+Y*2.23f+Z*.11f,X*1.84f,Y*.16f,Z*1.18f,gilt,Icon);
                Bulb(p+Y*2.97f,.91f,.79f,.86f,gilt,12);
                Curve(p+Y*3.79f-X*1.87f,p+Y*2.13f-X*1.1f,p+Y*2.13f+X*1.1f,
                    p+Y*3.79f+X*1.87f,.119f,.119f,ochre,12,.481f);
                p=Wrist(1,6.69f,21.18f,8.72f);
                V up=(Y+X*.105f+Z*.068f).normalized;
                V right=V.Cross(up,Z).normalized;
                V n=V.Cross(right,up);
                PlainBox(p+up*5.47f,right*1.044f,up*5.08f,n*.176f,0xe9daae,Icon);
                for(int i=0;i<2;i++)
                    PlainBox(p+up*(1.64f+i*8.5f),right*1.113f,up*.16f,n*.192f,ochre,Icon);
            }
            void Scroll(){
                Wrist(-1,-5.34f,33.92f,8.72f,true);
                Wrist(1,5.13f,19.18f,8.95f);
                V Strip(float u,float v){
                    float angle=.19f+.68f*Sin(v*PI*.68f);
                    return P(-5.22f+9.91f*Pow(v,1.52f)+Cos(angle)*u,
                        33.95f-14.14f*v+Sin(angle)*u,9.17f+.91f*Sin(v*PI)-.079f*u*u);
                }
                void Ribbon(float l,float r,float offset,int color){
                    for(int j=0;j<22;j++){
                        float t=j/22f,b=(j+1)/22f;
                        V a=Strip(l,t)-Z*offset,c=Strip(r,b)-Z*offset;
                        Quad(a,Strip(r,t)-Z*offset,c,Strip(l,b)-Z*offset,color,Icon);
                    }
                }
                for(int i=0;i<6;i++)Ribbon(-1.57f+3.14f*i/6,-1.57f+3.14f*(i+1)/6,0,0xd61e31);
                for(int i=-1;i<=1;i+=2){
                    float u=i*1.47f;
                    Ribbon(u-.044f,u+.044f,.089f,gilt);
                    float v=i<0?0:1;
                    Rod(Strip(-1.97f,v),Strip(1.97f,v),.193f,ochre);
                }
                // Four seal-style characters on the curved silk, 福星高照.
                void Stroke(int row,params int[] marks){
                    V Letter(int mark){
                        float x=mark/10,y=mark%10;
                        return Strip((x-4)*.262f,.103f+row*.226f+y*.017f)-Z*.089f;
                    }
                    for(int i=1;i<marks.Length;i++)
                        Rod(Letter(marks[i-1]),Letter(marks[i]),.113f,0xffe099);
                }
                Stroke(0,0,11);Stroke(0,2,22,4);Stroke(0,13,18);Stroke(0,13,25);
                Stroke(0,30,80);Stroke(0,41,71,73,43,41);Stroke(0,34,84,88,38,34);
                Stroke(0,36,86);Stroke(0,54,58);
                Stroke(1,10,70,73,13,10);Stroke(1,12,72);Stroke(1,24,6);
                Stroke(1,15,75);Stroke(1,16,76);Stroke(1,8,88);Stroke(1,44,48);
                Stroke(2,40,41);Stroke(2,1,81);Stroke(2,22,62,63,23,22);
                Stroke(2,8,4,84,88,78);Stroke(2,25,65,67,27,25);
                Stroke(3,0,30,35,5,0);Stroke(3,2,32);
                Stroke(3,40,80,82,72);Stroke(3,60,42);Stroke(3,43,83,85,45,43);
                for(int j=0;j<4;j++)Stroke(3,j*20+16,j==0?8:j*20+28);
            }
        }
    }
}
