using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            // Cross-sections of the reservoir. The valley is open downstream; the
            // old bluff, orchard terraces and back ridges have separate watersheds.
            const int hillside=1210,treetop=1211,farTown=1212,farGlass=1213;
            static float Belly(float a,float c,float w){float d=(a-c)/w;return Exp(-d*d);}
            static float NoiseAt(float x,float z)=>2*PerlinNoise(x+56.23f,z+31.51f)-1;
            static float Reach(float a,int pass){
                if(pass==2)return 419+7*Sin(5*a);
                if(pass==1)return 354+14*Sin(7*a)+15*Cos(5*a+.8f);
                return 217+39*Cos(2*a-.43f)+54*Belly(a,.235f,.248f)
                         +13*Sin(7*a+.23f)+10*Cos(11*a)+8*NoiseAt(7*a,.712f);
            }
            static V Contour(float a,float f,int pass,out float cavity,out float cut){
                float foot=Reach(a,pass);
                float span=pass==2?64:pass==1?81:108;
                float r=foot+f*span;
                float x=Sin(a)*r,z=Cos(a)*r;
                float drift=NoiseAt(x*.017f,z*.0141f);
                float g=f+Clamp01(f*6)*(.034f*drift+.018f*NoiseAt(x*.04f,z*.037f));
                float phi=a+.017f*drift+.009f*NoiseAt(x*.024f,z*.025f);
                float h;
                if(pass==0){
                    float west=91*Belly(phi,-.823f,.673f)+57*Belly(phi,-1.73f,.559f)
                              +18*Belly(phi,-.253f,.281f)-19*Belly(phi,.102f,.219f);
                    float east=62*Belly(phi,.683f,.455f)+73*Belly(phi,1.466f,.499f)+25*Belly(phi,1.94f,.393f);
                    h=Max(4.3f,west+east+12-11*Belly(phi,.09f,.198f));
                }else if(pass==1)h=82+30*Cos(3.98f*phi+1.87f)+10*Sin(8*phi+2.49f)+24*Belly(phi,.73f,.425f);
                else h=132+21*Sin(5*phi-1.63f)+11*Cos(13*phi)+15*NoiseAt(6*phi,3.7f);
                float groove=NoiseAt(a*8+f*.91f,f*1.6f+17.3f);
                float fingers=1-Abs(NoiseAt(phi*13+2.64f*g,g*2.3f));
                float lift=Clamp01((g+.014f)*1.49f);
                float grade=(.43f*Sin(1.57f*lift)+.57f*SmoothStep(0,1,lift))*(.935f+.091f*groove+.086f*fingers);
                float draw=NoiseAt(x*.041f,z*.052f)*4.02f+NoiseAt(x*.103f,z*.12f)*1.75f+NoiseAt(x*.286f,z*.26f)*.598f;
                float y=grade*h+draw*Clamp01(f*8)*.852f-2.16f;
                y-=h*SmoothStep(0,1,InverseLerp(.718f,1.02f,g));
                // A broken limestone face above the eroded high-water bench.
                float scar=Max(Belly(a,-.409f+.197f*f+.025f*drift,.036f+.012f*groove),Belly(a,-.626f+.22f*f,.011f+.018f*Abs(drift)));
                float delta=NoiseAt(x*.133f,z*.118f);
                cut=pass==0?Clamp01((scar+.255f*delta-.254f)*1.84f)*Clamp01((.285f-f+.071f*groove)*11):0;
                if(pass==0){
                    float threshold=.067f+.04f*drift+.024f*groove;
                    y+=Clamp01(h*.013f)*(SmoothStep(0,1,InverseLerp(threshold,threshold+.031f,f))*9-4.5f);
                    y-=cut*Clamp01(f*10)*2.43f;
                    float step=4.54f;
                    float terrace=Clamp01(.7f+NoiseAt(x*.029f,z*.032f))*(1-cut);
                    y+=terrace*(Round(y/step)*step-y)*.69f*Clamp01(f*16);
                }
                if(pass==0&&a>.12f&&a<1.161f){
                    float settle=SmoothStep(0,1,InverseLerp(.12f,.32f,a))*(1-SmoothStep(0,1,InverseLerp(.88f,1.161f,a)));
                    // Blasted benches are level along their length, with a vegetated
                    // scarp between blocks. Roads and foundations share this profile.
                    float bench=4.27f+10*SmoothStep(0,1,InverseLerp(.061f,.127f,f))
                                    +13*SmoothStep(0,1,InverseLerp(.215f,.291f,f))
                                    +11*SmoothStep(0,1,InverseLerp(.389f,.459f,f))
                                    +3.79f*Sin(a*14)+draw*.308f;
                    y=Lerp(y,bench,settle*SmoothStep(0,1,InverseLerp(.01f,.075f,f))*(1-SmoothStep(0,1,InverseLerp(.51f,.78f,f))));
                }
                y=Min(y,Lerp(-6.24f,208f,Clamp01(f*7)));
                cavity=Clamp01(.41f+.34f*groove+.23f*drift+.17f*fingers-.057f*draw);
                return new V(x,level+y,46+z);
            }
            static void Karst(){
                Random.InitState(190213);
                for(int pass=2;pass>=0;pass--){
                    Begin("Gorge - fold "+pass);
                    int nx=pass==0?796:363,ny=pass==0?86:41;
                    var map=new V[nx+1,ny+1];
                    for(int i=0;i<=nx;i++)for(int j=0;j<=ny;j++){
                        float a=Lerp(-2.618f,2.618f,(i+R(-.25f,.25f))/nx);
                        float f=(j+R(-.232f,.232f))/ny*1.1f;
                        V p=Contour(a,f,pass,out float shade,out float cut);
                        map[i,j]=p;
                        int t=pts.Count;
                        int col=(RoundToInt(shade*255)<<16)+(RoundToInt(cut*255)<<8)+pass*100;
                        Pt(p,Y,col,hillside);
                        if(i==0||j==0)continue;
                        Tri(t-ny-2,t-1,t);Tri(t-ny-2,t,t-ny-1);
                    }
                    for(int i=0;i<=nx;i++)for(int j=0;j<=ny;j++){
                        V a=map[Min(nx,i+1),j]-map[Max(0,i-1),j];
                        V b=map[i,Min(ny,j+1)]-map[i,Max(0,j-1)];
                        normals[i*(ny+1)+j]=V.Cross(b,a).normalized;
                    }
                    Finish(false);
                    if(pass>0)continue;
                    // The tree crowns belong to specific triangles, even at the skyline.
                    Begin("Gorge - second growth");
                    for(int k=0;k<39100;k++){
                        int i=Random.Range(0,nx),j=Random.Range(1,54);
                        V p=map[i,j],u=map[i+1,j]-p,v=map[i,j+1]-p;
                        float s=R(),t=R();
                        p=s+t<1?p+u*s+v*t:map[i+1,j+1]-(1-s)*u-(1-t)*v;
                        float a=Atan2(p.x,p.z-46);
                        if(p.y<level+2.42f || Abs(a+.409f-.184f*j/ny)<.033f&&j<21 || Abs(a+.626f-.21f*j/ny)<.018f&&j<18)continue;
                        float r=R(.59f,1.735f)*(1+.28f*NoiseAt(p.x*.088f,p.z*.088f));
                        V tangent=new V(Cos(a),0,-Sin(a));
                        int c=Tone(Pick(0x424e35,0x344633,0x495b42,0x394932,0x495539),R(.75f,1.21f));
                        Crown(p-Y*r*.68f,p+Y*r*1.024f,tangent*r,c);
                    }
                    Finish(false);
                }
                Resettlement();
            }
            static void Crown(V low,V high,V span,int c){
                int b=pts.Count;
                Pt(low-span,Y,c,treetop);Pt(low+span,Y,c,treetop);
                Pt(high+span,Y,c,treetop);Pt(high-span,Y,c,treetop);
                ids[b+1]=new Vector2(treetop+.25f,0);ids[b+2]=new Vector2(treetop+.25f,1);ids[b+3]=new Vector2(treetop,1);
                Tri(b,b+1,b+2);Tri(b,b+2,b+3);
            }
            static void Resettlement(){
                Begin("Gorge - new county");
                // Three staggered bands of walk-ups. Set each building into a retaining cut.
                void Estate(float az,float terrace,int count,int low,int high,float pitch){
                    for(int i=0;i<count;i++){
                        float a=az+i*pitch+R(-.002f,.002f),f=terrace+R(-.015f,.017f);
                        V p=Contour(a,f,0,out _,out _);
                        float axis=a+(terrace>.263f?.463f:-.367f)+R(-.072f,.079f);
                        V along=new V(Cos(axis),0,-Sin(axis)),face=V.Cross(along,Y);
                        float w=Min(R(7.63f,13.42f),pitch*Reach(a,0)*1.088f);
                        int storeys=Random.Range(low,high+1);
                        int c=Pick(0xe5e0c9,0xc9c6b2,0xc8b8a4,0xa69786,0xdcd5bd,0xf4f1de);
                        void Block(float x,float y,float z,float dx,float dy,float dz,int tint,int tag=farTown){
                            PlainBox(p+along*x+Y*y+face*z,along*dx*.5f,Y*dy*.5f,face*dz*.5f,tint,tag);
                        }
                        Block(0,-1.94f,.33f,w+.91f,4.21f,8.24f,0x4d5641);
                        // Shrubs break up the retaining wall below the housing.
                        for(int j=0;j<5;j++){
                            float sx=.25f*w*(j-2);
                            V hedge=p+along*sx-face*4.58f-Y*(.624f+.813f*Cos(j*7+i));
                            Crown(hedge-Y*3.68f,hedge+Y*(1.999f+.631f*Sin(j+i)),along*2.5f,j%2==0?0x434f39:0x344738);
                        }
                        if(i%4==1){
                            Block(w*.384f,storeys-1,-2.43f,w*.247f,storeys*2+2,3.53f,Tone(c,.817f));
                            Block(w*.384f,storeys*2,-2.43f,w*.272f,.38f,3.966f,0x747574);
                        }
                        Block(0,storeys-1,0,w,storeys*2+2,6.7f,c);
                        Block(0,storeys*2+.12f,0,w+.69f,.38f,7.13f,0x777a76);
                        Block(w*.17f,storeys*2+.736f,.44f,w*.34f,1.52f,3.7f,c);
                        int n=RoundToInt(w/1.61f);
                        for(int m=0;m<storeys;m++){
                            for(int j=0;j<n;j++){
                                if(R()<.062f)continue;
                                Block(((j+.5f)/n-.5f)*w,1.19f+m*2,i%4==1&&j==n-1?-4.251f:-3.405f,1.128f,.817f,.14f,Pick(0x48575b,0x484946,0x737a79),farGlass);
                            }
                            if(i%3!=2)Block(-w*.187f,.52f+m*2,-3.59f,w*.602f,.391f,.76f,Tone(c,.891f));
                            if(i%2==1)Block(-w*.117f,1.06f+m*2,-3.52f,w*.372f,.815f,.38f,0x767c78,farGlass);
                            for(int j=-1;j<=1;j+=2)Block(w*.504f*j,1.16f+m*2,-.9f,.16f,.86f,1.32f,0x49504c,farGlass);
                        }
                    }
                }
                Estate(.471f,.337f,6,4,7,.0381f);
                Estate(.371f,.164f,4,4,6,.039f);
                Estate(.551f,.173f,5,3,5,.033f);
                Estate(.291f,.359f,3,8,10,.043f);
                Estate(.392f,.426f,4,5,7,.037f);
                Estate(.696f,.483f,4,4,7,.054f);
                Estate(.251f,.177f,3,1,3,.031f);
                // Old county road. A short reinforced-concrete arch takes it over
                // the tributary, then the deck follows the bench into the town.
                V Road(float a){
                    V bank=Contour(a,.109f,0,out _,out _);
                    float y=level+14.4f+1.3f*Sin(a*12.6f)+2.18f*Sin(a*4.7f);
                    return new V(bank.x,y,bank.z);
                }
                for(int j=0;j<60;j++){
                    float a=.266f+j*.0085f;
                    V from=Road(a),to=Road(a+.0085f);
                    V side=new V(Sin(a),0,Cos(a));
                    PlainBox((from+to)*.5f,(to-from)*.533f,Y*.453f,side*1.857f,0x6c6659,farTown);
                    Beam(from+Y*.61f-side*1.75f,to+Y*.61f-side*1.75f,.255f,0xb6afa1,farTown);
                    if(j%4!=0)continue;
                    V foot=Contour(a,.108f,0,out _,out _);
                    float height=Max(1,from.y-foot.y+4.5f);
                    Slab(from-Y*height*.5f,.959f,height,2.55f,0x575c51,farTown);
                }
                V left=Contour(.071f,.257f,0,out _,out _),right=Road(.266f);
                left.y=right.y-1.078f;
                V span=right-left;
                V normal=V.Cross(span,Y).normalized;
                PlainBox(left+span*.5f,span*.5f,Y*.524f,normal*1.89f,0x938e7f,farTown);
                for(int j=0;j<=20;j++){
                    float t=j/20f;
                    V top=left+t*span,low=top-Y*(.643f+12.94f*Pow(2*t-1,2));
                    if(j<20){
                        V next=left+(t+.05f)*span-Y*(.643f+12.94f*Pow(2*t-.9f,2));
                        PlainBox((next+low)*.5f,(next-low)*.554f,Y*.698f,normal*1.62f,0x817d6e,farTown);
                    }
                    if(j%2==0)Beam(top,low,.538f,0x8a8373,farTown,2.935f);
                    if(j==0||j==20)Slab(top-Y*11,2.112f,22,4.236f,0x70766a,farTown);
                }
                // Keep the road running into the low western abutment.
                V footHill=Contour(-.065f,.38f,0,out _,out _);
                footHill.y=left.y;
                for(int i=0;i<6;i++){
                    V x=V.Lerp(left,footHill,i/6f),end=V.Lerp(left,footHill,(i+1)/6f);
                    Beam(x,end,1.036f,0x857e73,farTown,3.51f);
                    Slab(x-Y*9,1.156f,18,3.421f,0x555953,farTown);
                }
                for(int i=0;i<5;i++){
                    float a=Pick(-1,1)*R(.72f,1.83f);
                    for(int j=0;j<7;j++){
                        V b=Contour(a+.017f*j,R(.097f,.13f),0,out _,out _);
                        if(b.y<level+3)continue;
                        Slab(b,3.871f,5.13f,3.48f,Pick(old,dirty,0xab9079),farTown);
                        Slab(b+Y*2.611f,4.248f,.351f,3.75f,0x474942,farTown);
                        for(int n=0;n<2;n++)for(int e=-1;e<=1;e+=2){
                            Slab(b+X*(e*1.96f)+Y*(.49f+1.32f*n),.14f,.791f,2.112f,0x454443,farTown);
                            Slab(b+Z*(e*1.76f)+Y*(.49f+1.32f*n),2.38f,.75f,.12f,0x484c4b,farTown);
                        }
                    }
                }
                // Transmission pylons cresting the ridge.
                V previous=V.zero;
                for(int i=0;i<5;i++){
                    V p=Contour(.228f+i*.173f,.544f,0,out _,out _);
                    for(int j=0;j<4;j++){
                        V e=Rad((j+.5f)*PI*.5f);
                        V q=p+e*2.81f-Y*3;
                        Beam(q,p+Y*16.28f+e*.37f,.193f,0x444343,farTown);
                        for(int k=0;k<5;k++){
                            V from=p+Y*(k*2.693f)+e*(2.304f-k*.314f);
                            V to=p+Y*((k+1)*2.693f)+Rad((j+1.5f)*PI*.5f)*(1.967f-k*.314f);
                            Beam(from,to,.108f,pipe,farTown);
                        }
                    }
                    for(int n=0;n<2;n++){
                        V tip=p+Y*(12.78f+3.19f*n);
                        Slab(tip,6.88f-n,.264f,.427f,pipe,farTown);
                        if(i!=0)Wire(previous+Y*(12.78f+3.19f*n),tip,6.13f,.062f,0x504e49,15);
                    }
                    previous=p;
                }
                Finish(false);
            }
        }
    }
}
