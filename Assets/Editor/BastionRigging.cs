using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            const int sail=972, shuttle=973, rowan=0x933420, linen=0xdbc696, soot=0x272725,
                      jade=0x246861, ochre=0xcc7a22, smokeBlue=0x344954;
            static void Hose(V a,V b,V c,V d,float r,int col,int k=tyre,int n=14){
                V p=a;
                for(int j=1;j<=n;j++){
                    float t=(float)j/n,u=1-t;
                    V q=u*u*u*a+3*t*u*u*b+3*t*t*u*c+t*t*t*d;
                    Tube(p,q+(q-p)*.028f,r,col,k,7);p=q;
                }
            }
            static void Drop(V p,float size,int col,int k=paintMetal){
                // The same raindrop stamp on the pump, the hanging load and the well.
                V F(float t)=>p+X*(size*.34f*Sin(t)*(1-.493f*Cos(t)))+Y*size*.546f*Cos(t);
                for(int j=0;j<24;j++)Face(p,F(j*tau79/24),F((j+1)*tau79/24),col,k);
            }
            static void Strap(V a,V b,float r=.022f,int col=0x61412d){
                Tube(a,b,r,col,canvas,6);
                V v=(b-a).normalized;
                Tube(a,a+v*.147f,r*1.785f,linen,canvas,7);
                Tube(b,b-v*.134f,r*1.785f,linen,canvas,7);
            }
            // The curves are tensioned towards four real fixings. Cut-away panels,
            // split edges and stitching cast the same moving shadow as the canvas.
            static void Fly(V a,V b,V c,V d,float sag,int col,int patch,int seed){
                const int nu=28,nv=15;
                float Wave(float u,float v)=>Sin(PI*u)*Sin(PI*v);
                V Sheet(float u,float v){
                    float su=Sin(u*PI),sv=Sin(v*PI);
                    V p=V.LerpUnclamped(V.LerpUnclamped(a,b,u),V.LerpUnclamped(c,d,u),v);
                    p+=.081f*su*(1-2*v)*V.Lerp(c-a,d-b,u);
                    p+=.051f*sv*(1-2*u)*V.Lerp(b-a,d-c,v);
                    float fold=.091f*Sin(v*17+u*4+seed)+.037f*Sin(v*39-3*u)+.021f*Cos(8*u+seed);
                    return p-Y*(sag*(.667f*su+.411f*sv)+fold*su+.07f*Cos(18*u+5*v)*sv);
                }
                void Corner(float u,float v,int colour){
                    V du=Sheet(u+.002f,v)-Sheet(u-.002f,v),dv=Sheet(u,v+.002f)-Sheet(u,v-.002f);
                    Pt(Sheet(u,v),V.Cross(dv,du).normalized,colour,sail,Wave(u,v));
                }
                for(int i=0;i<nu;i++)for(int j=0;j<nv;j++){
                    float u=i/(float)nu,v=j/(float)nv,du=1f/nu,dv=1f/nv;
                    bool tear=(i*13+j*127+seed)%93==0 || (j==nv-1&&(i+seed)%5==2);
                    if(j>0&&i>0&&i<nu-1&&j<nv-1&&((5*j+seed)%11==0&&i>4&&i<10 || (i==20&&j>7&&j<11)))continue;
                    bool mend=(i>=3+seed%4&&i<=10&&j>=2&&j<=6)||(i>=18&&i<=24&&j>=10&&j<14);
                    int paint=mend?patch:j==1||j==12?Tone(col,.743f):Tone(col,.871f+.045f*((i/7+seed)%5));
                    int n=pts.Count;
                    Corner(u,v,paint);Corner(u+du,v,paint);Corner(u+du,v+dv,paint);Corner(u,v+dv,paint);
                    Tri(n,n+1,n+2);if(!tear)Tri(n,n+2,n+3);
                }
                for(int i=0;i<nu;i++){
                    float u=i/(float)nu;
                    for(int side=0;side<=1;side++){
                        V p=Sheet(u,side),q=Sheet(u+1f/nu,side);
                        Tube(p,q,.026f,0x5a3926,canvas,6);
                        if((i+seed*3)%7==0){
                            V end=p-Y*(.218f+.212f*Sin(5*i+seed)+.136f);
                            Quad(p,q,end+X*.073f,end,patch,cloth,-Z,.83f);
                        }
                    }
                }
                for(int j=0;j<nv;j++)for(int s=0;s<=1;s++){
                    V p=Sheet(s,j/(float)nv),q=Sheet(s,(j+1)/(float)nv);
                    Tube(p,q,.024f,0x695033,canvas,6);
                }
                foreach(var p in new[]{a,b,c,d}){
                    Ring(p,X*.069f,Y*.068f,.016f,iron,steel,9);
                    Bolt(p,.043f,iron);
                }
            }
            static void SkyMarket(){
                Begin("Fort - skin of sails");
                V Hook(int side,float z,float h,float radius){
                    V p=P(radius*side,z,h);
                    V wall=P(side*(side<0&&z<8.8f?8.87f:6.313f),z,h-.781f);
                    Beam(p,wall,.126f,iron);
                    Beam(wall,wall-Y*1.032f,.173f,rust);
                    Beam(p-Y*.046f,wall-Y*.971f,.087f,rust);
                    Beam(p+Y*.395f,p-Y*.474f,.109f);
                    for(int i=0;i<4;i++)Tube(p+Y*(.117f*i),p+Y*(.117f*i+.065f),.087f,linen,canvas,7);
                    return p;
                }
                // Short diagonal pieces leave irregular sky holes and a view of the torch.
                V a=Hook(-1,1.27f,6.019f,3.59f),b=Hook(-1,2.838f,6.881f,1.137f);
                V c=Hook(-1,7.91f,5.021f,3.364f),d=Hook(-1,6.146f,6.597f,1.088f);
                Fly(a,b,c,d,.762f,0xac4b29,0xd1a367,9);
                V e=Hook(1,5.32f,6.469f,3.621f),f=Hook(1,7.416f,7.028f,1.271f);
                Fly(e,f,Hook(1,10.586f,5.25f,3.497f),Hook(1,10.487f,6.111f,2.086f),.469f,linen,0x944325,13);
                Wire(b,f,.83f,.032f); Wire(d,f,.619f,.025f);
                V aa=Hook(-1,29.76f,6.946f,3.699f),bb=Hook(1,25.51f,5.773f,3.833f);
                V cc=Hook(-1,31.78f,6.182f,3.574f),dd=Hook(1,30.647f,5.066f,3.769f);
                Fly(aa,bb,cc,dd,.64f,0xb28048,0x476660,19);
                // Asymmetric lower eaves over the trading stalls.
                V Anchor(V p,int side){
                    Beam(p,p+X*side*2.21f,.09f,coal);
                    Wire(p,p+X*side*2.206f+Y*1.47f,.156f,.024f);return p;
                }
                Fly(P(-4.971f,10.314f,4.197f),Anchor(P(-1.918f,10.879f,3.582f),-1),
                    P(-5.172f,16.391f,4.41f),Anchor(P(-1.699f,16.648f,3.224f),-1),.373f,0xa84728,0x72341d,11);
                Fly(P(5.31f,32.776f,5.834f),Anchor(P(2.224f,33.617f,4.152f),1),
                    P(5.416f,38,5.146f),Anchor(P(2.394f,38.672f,4.413f),1),.384f,0x6b897b,0xb15e31,16);
                Finish();
            }
            static void Tram(){
                // A gravity carrier over the alley shuttles returnable water cans.
                float z=19.266f;
                V p=P(0,z,6.091f);
                Begin("Fort - chain hoist");
                for(int s=-1;s<=1;s+=2){
                    V anchor=p+X*s*3.538f;
                    Beam(anchor,anchor+Z*1.69f,.322f,rust);
                    Beam(anchor,anchor+Z*1.16f-Y*.92f,.194f,iron);
                    Tube(anchor-Z*.259f,anchor+Z*.31f,.401f,coal,steel,22,-1,true);
                    Tube(anchor-Z*.284f,anchor-Z*.266f,.296f,ochre,steel,22,-1,true);
                    Ring(anchor-Z*.317f,X*.225f,Y*.225f,.023f,ink);
                }
                for(int s=-1;s<=1;s+=2)Tube(p-X*3.522f+Y*s*.347f,p+X*3.522f+Y*s*.347f,.046f,ink,steel,7);
                Slab(p,7.142f,.138f,.194f,iron);
                Finish();
                Begin("Fort - crossing cradle");
                V q=p-Y*2.319f;
                Slab(q,1.671f,.126f,1.143f,iron);
                Slab(p-Y*.197f,1.004f,.372f,.531f,ochre,enamel);
                for(int s=-1;s<=1;s+=2){
                    Tube(p+X*s*.347f-Z*.341f,p+X*s*.347f+Z*.31f,.187f,coal,steel,14,-1,true);
                    Slab(q+Z*s*.539f+Y*.449f,1.66f,.652f,.045f,0x934329,steel);
                    for(int i=-1;i<=1;i+=2){
                        V a=q+X*s*.789f+Z*i*.529f;
                        Beam(a,a+Y*.982f,.065f,iron);
                        Tube(a+Y*.98f,p+X*s*.32f-Y*.383f,.031f,iron,steel,6);
                        Beam(a+Y*.931f,a-X*s*1.578f+Y*.931f,.047f,silver);
                    }
                    Barrel(q+X*s*.352f+Y*.067f,s==-1?denim:lime,.90f);
                }
                Drop(q-Z*.582f+Y*.447f,.476f,ivory);
                for(int i=0;i<ids.Count;i++)ids[i]=new Vector2(shuttle,ids[i].x);
                Finish();
                Mesh data=group.GetComponent<MeshFilter>().sharedMesh;
                data.bounds=new Bounds(p-Y*1.164f,new V(8.6f,3.42f,1.852f));
            }
        }
    }
}
