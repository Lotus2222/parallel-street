using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Hot-rolled deformed bar. Keep the ribs on the broken ends where
            // the player sees them, and use a plain dark core inside the concrete.
            static void Rebar(V a,V b,float r,int seed){
                V u=(b-a).normalized;
                Tube(a,b,r,0x5c3526,tin,8,r*.8f,true);
                int ribs=Min(19,FloorToInt((a-b).magnitude/.062f));
                for(int i=0;i<ribs;i++){
                    V p=V.Lerp(a,b,(i+.4f)/ribs);
                    V dir=(u+Z*(.18f*(i%2==0?1:-1))).normalized;
                    Tube(p-dir*.005f,p+dir*.006f,r*1.243f,(i+seed)%4==0?0x442b20:0x9b5031,tin,7,-1,true);
                }
            }
            // Real helical wire with paired barbs. Pitch, lean and sag drift
            // between tied ends so consecutive coils never look like railings.
            static void Razor(V a,V b,float radius,int seed){
                int turns=Max(4,RoundToInt(V.Distance(a,b)/(radius*1.093f)));
                V axis=(b-a).normalized;
                V radial=V.Cross(axis,Y).normalized;
                V At(float t){
                    float angle=t*turns*tau79+seed*1.844f;
                    V y=Y*Cos(angle),z=radial*Sin(angle);
                    V sag=Y*(radius*.314f*Sin(PI*t)+.038f*Sin(t*14.86f+seed));
                    return V.Lerp(a,b,t)-sag+(y+z)*radius*(.981f+.051f*Sin(t*21.27f+seed))+axis*radius*(.326f*Cos(angle)+.181f*Sin(t*10));
                }
                int n=turns*14;
                V prev=At(0);
                for(int i=1;i<=n;i++){
                    V q=At((float)i/n);
                    Tube(prev,q+(q-prev)*.047f,.0133f,i%14<4?0x874832:0x493328,tin,5);
                    if((i+seed)%6==0){
                        V v=(q-prev).normalized,u=V.Cross(v,axis).normalized;
                        Tube(q-v*.022f,q+v*.025f,.024f,0x3d3029,steel,5);
                        Tube(q-u*.067f-v*.055f,q+u*.067f+v*.055f,.015f,0x78503a,tin,5,.006f);
                        Tube(q+axis*.062f-v*.052f,q-axis*.062f+v*.052f,.013f,iron,steel,5,.006f);
                    }
                    prev=q;
                }
                for(int i=0;i<2;i++){
                    V p=i==0?a:b;
                    Beam(p-Y*radius*1.796f,p+Y*radius*1.19f,.065f,rust,tin);
                    Tube(p,At(i),.021f,iron,steel,6);
                }
                Wire(a,b,radius*.17f,.016f,ink,18);
            }
            static void BrokenWall(int side,float z,float w,float offset,int seed){
                Lot("Fort - exposed core "+seed,side,z,offset);
                int n=Max(6,RoundToInt(w/.177f));
                V EdgePoint(int i){
                    float u=(float)i/n;
                    return new V(w*(u-.5f),.951f+.331f*Sin(13*u+seed)+.218f*Sin(i*32.64f+2.45f)+.48f*u,.116f*Cos(2.087f*i+seed));
                }
                for(int i=0;i<n;i++){
                    V a=EdgePoint(i),b=EdgePoint(i+1);
                    V p=new V(a.x,-.355f,.04f),q=new V(b.x,-.355f,.04f);
                    V back=-Z*.617f;
                    V m=a-Y*(.193f+.072f*Sin(i+seed))+Z*.083f;
                    V next=b-Y*(.193f+.072f*Sin(i+1+seed))+Z*.083f;
                    Quad(p,q,next,m,0xa4866a,cast);
                    Face(a,m,next,0x785d48,cast);Face(a,next,b,0x846245,cast);
                    Quad(a,b,b+back,a+back,0x705744,cast);
                    Quad(p+back,q+back,b+back,a+back,0x99836b,cast);
                    if(i==0)Quad(p,p+back,a+back,a,0xa68467,cast);
                    if(i==n-1)Quad(q,b,b+back,q+back,0x92755d,cast);
                    if(i%2==0){
                        V r=a-Z*.129f-Y*.32f+X*.061f;
                        V j=r+Y*(1.117f+.473f*Sin(i*3.959f+seed));
                        V tip=j+X*(.319f*Sin(i*1.879f+seed))+Y*(.366f+.194f*Sin(i*1.614f+seed))+Z*.145f;
                        Rebar(r,j,.027f,i);
                        Rebar(j,tip,.024f,i+1);
                        if(i%4==0)Tube(tip,tip+Y*.126f+X*.175f,.021f,0x944622,tin,7,-1,true);
                    }
                    for(int j=0;j<4;j++){
                        float r=.032f+.053f*Abs(Sin(j*2.849f+i));
                        V v=V.Lerp(m,next,j*.237f)-Y*.158f*j+Z*.022f;
                        Tube(v-Z*r,v+Z*r*.63f,r,j%2==0?0x80624b:0x675547,cast,5,r*.37f,true);
                    }
                    V stone=new V(a.x,.018f-.072f*a.x*side,.149f+.204f*Abs(Sin(i*348.7f)));
                    Tube(stone-Y*.117f,stone+Y*(.121f+.087f*Sin(i+seed))+X*.067f,.147f,i%2==0?0x846248:tan,cast,5,.089f,true);
                }
                for(int tie=-1;tie<=1;tie+=2){
                    V post=new V(w*.442f*tie,.397f,-.104f);
                    Rebar(post,post+Y*(1.51f+tie*.094f),.023f,seed);
                    Ring(post+Y*(.976f-tie*.046f),X*.046f,Z*.048f,.011f,iron,tin,9);
                }
                for(int j=0;j<2;j++){
                    V p=new V(-w*.48f,1.381f+j*.405f,-.104f);
                    V b=p+X*w*.933f-Y*(j*.217f+.084f);
                    Wire(p,b,.145f,.019f,0x6e3927,14);
                    Tube(p,p-X*.104f-Y*.132f,.017f,0x96502b,tin,6);
                    Tube(b,b+X*.098f-Y*.158f,.019f,0x743223,tin,6);
                }
                Finish();
            }
            static void Cage(V p,float w,float h,int sign){
                // Cut chain-link sheet. Each diagonal ends exactly on its frame.
                V a=p-X*w*.5f,b=p+X*w*.5f;
                for(int j=0;j<2;j++){
                    V post=j==0?a:b;
                    Tube(post-Y*.239f,post+Y*(h+.159f),.063f,iron,steel,9,-1,true);
                    Tube(post+Y*h,post+Y*(h+.471f)+Z*.276f,.043f,rust,tin,7);
                    Tube(a+Y*h*j,b+Y*h*j,.053f,0x705043,tin,7);
                }
                for(int s=-1;s<=1;s+=2){
                    for(float x=-h;x<w;x+=.228f){
                        float l=Max(0,-x),r=Min(h,w-x);
                        V Picket(float t)=>p+X*s*(x+t-w*.5f)+Y*t+Z*.009f*s;
                        if(r>l+.003f)Tube(Picket(l),Picket(r),.0083f,0x44382f,steel,4);
                    }
                }
                V m=p+Y*(h+.369f)+Z*.177f;
                Razor(m-X*w*.501f,m+X*w*.48f,.303f,sign+4);
                for(int j=0;j<4;j++){
                    V q=p+X*(j-1.5f)*w*.243f+Z*.087f+Y*(.532f+.137f*Sin(sign*7+j*4));
                    float r=w*.112f;
                    V dir=(Y+X*(.117f*Sin(j+2))).normalized*.613f;
                    PlainBox(q,X*r,dir,Z*.041f,j==1?0x365352:0x874229,tin);
                    for(int i=-1;i<=1;i+=2)Bolt(q+dir*.637f+X*r*.76f*i+Z*.044f,.026f);
                }
            }
            static void SalvagedEdges(){
                BrokenWall(1,9.944f,1.324f,4.349f,1);
                BrokenWall(-1,9.468f,1.393f,4.098f,2);
                BrokenWall(1,21.474f,1.018f,4.691f,3);
                BrokenWall(-1,32.006f,1.577f,4.917f,4);
                BrokenWall(1,-1.363f,2.369f,4.487f,5);
                BrokenWall(-1,-1.619f,2.009f,4.868f,6);
                BrokenWall(-1,43.146f,1.016f,5.172f,7);
                // Remnants of a chain-link perimeter. All the footings leave
                // the full original walking strip and the bicycle untouched.
                Lot("Fort - fence by boiler",-1,-1.731f,4.976f);
                Cage(new V(0,.152f,.051f),2.066f,2.191f,1);
                Finish();
                Lot("Fort - wire above fourteen",1,4.57f,4.821972f);
                Razor(new V(-4.31f,4.694f,1.274f),new V(2.26f,4.694f,1.274f),.239f,8);
                Razor(new V(-4.499f,7.758f,2.769f),new V(4.67f,7.758f,2.769f),.301f,7);
                for(int s=-1;s<=1;s+=2){
                    V u=new V(4.293f*s,2.873f,1.131f);
                    Tube(u,u+Y*.853f,.105f,0x713820,tin,9);
                    for(int j=0;j<7;j++){
                        V p=u+Y*j*.112f;
                        Ring(p,X*.281f,Z*.211f,.024f,j%2==0?ink:0x754631,tin,11);
                    }
                    Hose(u+X*.188f,u+X*.568f-Y*1.372f,u+X*.379f-Y*1.098f,u+X*.393f-Y*2.399f,.032f,soot);
                }
                // A patched conduit, hinge straps and padlock on the original door.
                V lead=new V(1.422f,1.84f,.256f);
                Pipe(lead,lead+Y*.638f,.037f,rust,tin);
                Bend(lead+Y*.638f+X*.322f,-X*.322f,Y*.322f,.041f,iron);
                Pipe(lead+Y*.96f+X*.321f,lead+Y*.96f+X*2.662f,.041f,iron);
                for(int j=0;j<3;j++){
                    V p=new V(.792f,.237f+.938f*j,.307f);
                    Slab(p,.461f,.089f,.048f,0x76533c,tin,.019f);
                    Tube(p+X*.124f-Y*.112f,p+X*.124f+Y*.121f,.036f,iron,tin,9,-1,true);
                    for(int i=0;i<3;i++)Bolt(p+X*(i*.093f-.172f)+Z*.028f,.024f,0xa58e71);
                }
                Ring(new V(-.611f,1.118f,.404f),X*.047f,Y*.073f,.012f,silver,steel,12);
                Slab(new V(-.612f,1.021f,.417f),.151f,.124f,.078f,0xc58a33,steel,.024f);
                Bolt(new V(-.612f,1.027f,.461f),.023f,ink);
                for(int j=0;j<5;j++){
                    V p=new V(-1.526f-j*.078f,2.742f-.071f*j,.213f);
                    Hose(p+X*.897f-Z*.241f,p+X*.111f-Y*.497f,p-X*2.412f+Y*.342f,p-X*2.258f+Y*.516f-Z*.341f,.019f,j==2?rust:ink);
                }
                Finish();
                Lot("Fort - junk screen",1,-1.447f,4.611f);
                Cage(new V(0,.025f,.047f),2.407f,2.768f,-1);
                Finish();
                Lot("Fort - screen at pipes",-1,26.07f,5.412f);
                Cage(new V(-3.946f,-.253f,.941f),2.658f,2.729f,1);
                Cage(new V(3.954f,.217f,.672f),2.481f,2.213f,-1);
                Finish();
                Lot("Fort - shop wire",1,15.88f,5.399f);
                Razor(new V(-4.963f,5.446f,1.666f),new V(4.987f,5.444f,1.676f),.293f,5);
                Finish();
                Begin("Fort - last fence");
                Razor(P(-5.381f,52.423f,1.169f),P(-2.121f,52.42f,1.191f),.274f,2);
                Razor(P(3.807f,52.432f,1.182f),P(5.649f,52.439f,1.157f),.263f,3);
                Razor(P(-5.918f,19.849f,8.284f),P(5.803f,19.849f,8.284f),.321f,7);
                Finish();
            }
        }
    }
}
