using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            const int steel=950, sandBed=951, enamel=952, cast=953, plank=954, copper=955, oxide=956, tyre=957,
                tin=958, paintMetal=959, window=16, neon=960, road=961, darkIron=962, cliffs=963, grate=964,
                canvas=965, cloth=966, blades=967, tagBoard=968, grit=969, bulb=970;
            const int iron=0x434245,rust=0x91442b,ink=0x231f20,coal=0x2c3030,yolk=0xf2b731,ivory=0xf2dbb1,
                redOx=0xba4628,china=0x35777b,denim=0x37586c,lime=0x94977c,tan=0xd3af82,silver=0xb0aca1,
                timber=0x895139,patina=0x72988c;
            const float tau79=PI*2;
            static readonly V X=V.right,Y=V.up,Z=V.forward,D=new V(0,-.072f,1),N=new V(0,1,.072f).normalized;
            public static bool Soft(int k)=>k>=cloth&&k<=bulb||k==sail||k==shuttle||k==974||k==975;
            static V P(float x,float z,float dy=0)=>new V(x,G(z)+dy,z);
            static V Rad(float t)=>X*Cos(t)+Z*Sin(t);
            static V Arc79(float t)=>X*Cos(t)+Y*Sin(t);
            static void Slab(V p,float w,float h,float d,int c,int k=steel,float lip=0){
                V x=X*w*.5f,y=Y*h*.5f,z=Z*d*.5f;
                if(lip>0)RoundBox(p,x,y,z,Min(lip,Min(w,Min(h,d))*.32f),c,k);
                else PlainBox(p,x,y,z,c,k);
            }
            static void Ring(V p,V x,V y,float r,int c,int k=steel,int n=28){
                V a=p+x;
                for(int t=1;t<=n;t++){
                    V b=p+x*Cos(t*tau79/n)+y*Sin(t*tau79/n);
                    Tube(a,b,r,c,k,7);
                    a=b;
                }
            }
            static void Bolt(V p,float r=.019f,int c=silver){
                Tube(p-Z*.004f,p+Z*r*.58f,r,c,steel,6,-1,true);
            }
            static void Beam(V a,V b,float w,int c=iron,int k=steel){
                V u=(b-a)*.5f,v=V.Cross(u,Abs(u.normalized.z)>.91f?Y:Z).normalized*w*.5f;
                PlainBox(a+u,u,v,V.Cross(u,v).normalized*w*.5f,c,k);
            }
            static void Bend(V p,V u,V v,float r,int c,int k=steel,int n=9){
                V a=p+u;
                for(int j=1;j<=n;j++){
                    float t=PI*.5f*j/n;V b=p+u*Cos(t)+v*Sin(t);
                    Tube(a,b+(b-a)*.036f,r,c,k,12);a=b;
                }
            }
            static void Pipe(V a,V b,float r,int c,int k=steel){
                V d=(b-a).normalized;
                Tube(a,b,r,c,k,14,-1,true);
                for(int i=0;i<2;i++){
                    V u=i==0?a:b;
                    Tube(u-d*r*.137f,u+d*r*.137f,r*1.261f,iron,steel,14,-1,true);
                }
            }
            static void Deck(V p,float w,float d,int c=iron){
                Slab(p,w,.159f,d,coal,grate);
                for(int s=-1;s<=1;s+=2){
                    V q=p+Z*(s*d*.5f);
                    Slab(q,w,.231f,.061f,c,steel);
                    Slab(q+Y*.105f,w,.034f,.124f,c);
                    Slab(q-Y*.099f,w,.034f,.124f,c);
                }
                for(float u=.08f;u<w;u+=1.31f)Slab(p+X*(u-w*.5f)-Y*.122f,.103f,.133f,d+.03f,c);
            }
            static void Fence(V a,V b,float h=1,int c=yolk,int n=4){
                for(int i=0;i<=n;i++){
                    V p=V.Lerp(a,b,(float)i/n);
                    Tube(p,p+Y*h,.025f,c,enamel,8);
                    Tube(p,p+Y*.121f,.054f,iron,steel,8,-1,true);
                }
                for(int i=1;i<=2;i++)Tube(a+Y*(h*i*.5f),b+Y*(h*i*.5f),.024f,c,enamel,8,-1,true);
            }
            static void Ladder(V p,float h,float w=.604f,int c=yolk){
                for(int s=-1;s<=1;s+=2){
                    V a=p+X*(w*.5f*s);
                    Tube(a,a+Y*h,.032f,c,enamel);
                    for(float y=.16f;y<h;y+=1.74f)Beam(a+Y*y,a+Y*y-Z*.32f,.058f,iron);
                }
                for(float y=.183f;y<h-.186f;y+=.324f)
                    Tube(p+Y*y-X*(w*.5f),p+Y*y+X*(w*.5f),.024f,c,enamel);
            }
            static void Steps(V p,int sign,float h,float reach){
                int n=RoundToInt(h/.198f);
                V dx=X*(reach*sign),rise=dx+Y*h;
                for(int s=-1;s<=1;s+=2){
                    V a=p+Z*(s*.537f);
                    Beam(a-Y*.09f,a+rise-Y*.09f,.156f,iron);
                    Fence(a,a+rise,.964f,redOx,4);
                }
                for(int i=0;i<n;i++){
                    V a=p+rise*((i+.5f)/n);
                    Slab(a,reach/n+.023f,.065f,1.067f,silver,grate);
                    Slab(a-X*(sign*reach*.49f/n),.034f,.059f,1.055f,yolk,enamel);
                }
                for(int i=1;i<=2;i++){
                    V b=p+rise*(.5f*i);
                    Beam(b,b-Y*(h*.5f*i+.27f),.116f,iron);
                }
            }
            // Rigid strips stay continuous around each seam, tapered crests catch real shadows.
            static void Flute(V p,float w,float h,int c,int k=enamel){
                int n=Max(2,RoundToInt(w/.306f));V last=p-Y*(h*.5f)-X*(w*.5f);
                for(int j=1;j<=n*4;j++){
                    float dz=j%4==1||j%4==2?.042f:0;
                    V b=p+X*((j*.25f/n-.5f)*w)+Z*dz-Y*(h*.5f);
                    Quad(last,b,b+Y*h,last+Y*h,c,k);last=b;
                }
            }
            static void Boxcar(V p,float w,float h,float d,int c,bool rib=true){
                Slab(p-Z*d*.5f,w,h,d,c,enamel);
                if(rib)Flute(p+Z*.006f,w-.13f,h-.18f,c);
                for(int s=-1;s<=1;s+=2){
                    V q=p+X*(s*(w*.5f-.055f));
                    Slab(q,.137f,h,.162f,Tone(c,.83f));
                    Slab(p+Y*(h*.5f-.058f)*s,w,.122f,.145f,Tone(c,.92f));
                    for(int t=-1;t<=1;t+=2){
                        V a=q+Y*(t*(h*.5f-.113f));
                        Slab(a,.191f,.201f,.216f,iron);
                        Bolt(a+Z*.113f,.041f,ink);
                    }
                }
            }
            static void Glass(V p,float w,float h,int count=2,int col=denim,bool lit=false){
                Slab(p-Z*.097f,w+.194f,h+.182f,.179f,col,steel);
                V u=X*w*.5f,v=Y*h*.5f;
                Quad(p-u-v,p+u-v,p+u+v,p-u+v,lit?0xd4a960:0x24333b,window,Z);
                for(int j=0;j<=count;j++)Slab(p+X*(w*((float)j/count-.5f))+Z*.021f,.048f,h+.064f,.07f,col);
                Slab(p+Y*(h*.205f)+Z*.019f,w,.044f,.059f,col);
                Slab(p-Y*(h*.5f+.06f),w+.302f,.091f,.32f,col);
                Slab(p+Y*(h*.5f+.06f),w+.226f,.082f,.177f,col);
            }
            static void Street(){
                Begin("Fort - bitumen");
                PlainBox(P(0,18,-.155f),X*16.5f,Y*.15f,D*35.1f,0x997854,road);
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<326;j++){
                        V p=P(s*R(1.554f,4.7f),R(-15.8f,52.4f),.007f);
                        float w=R(.008f,.048f);
                        Tube(p-N*w*.619f,p+N*w*.53f,w*1.47f,Pick(tan,0x816953,0xae8a67),sandBed,5,w*.41f,true);
                    }
                    for(int j=0;j<132;j++){
                        float z=j*.519f-16;
                        V F(float f,float l){
                            float u=z+l*.519f;
                            float rim=3.071f+.213f*Sin(u*1.561f)+.157f*Cos(u*3.291f);
                            float y=.019f+.127f*Sin(.5f*u)*Sin(.5f*u)+.103f*Cos(2.43f*u)*Cos(2.43f*u);
                            return P(s*(rim+.9f*f),u,y*(1-Abs(f))-.011f);
                        }
                        for(int i=-3;i<3;i++)Quad(F(i/3f,0),F((i+1)/3f,0),F((i+1)/3f,1),F(i/3f,1),tan,sandBed,N);
                    }
                }
                foreach(V a in new[]{new V(-.63f,.339f,5),new V(.76f,.314f,19),new V(-.4f,.358f,39)}){
                    V p=P(a.x,a.z,.011f);float r=a.y;
                    Tube(p-N*.041f,p,r,coal,steel,36,-1,true);
                    for(int j=0;j<4;j++)Ring(p+N*.005f,X*r*(.32f+.204f*j),D*r*(.32f+.204f*j),.008f,j==3?rust:iron,steel,28);
                    for(int j=0;j<24;j++){
                        float t=j*PI/12;V v=(X*Sin(t)+D*Cos(t))*r;
                        Tube(p+v*.337f+N*.005f,p+v*.871f+N*.005f,.007f,0x675444,steel,6);
                    }
                }
                Finish();
            }
            // Extend the yards behind the first row. The bays overlap in plan,
            // so an oblique view down a slot still ends on a building.
            static void BackLots(){
                float[] cuts={-16,4,14,26,38,52};
                for(int side=-1;side<=1;side+=2){
                    Lot("Fort - back lots "+side,side,20,13);
                    for(int i=0;i<cuts.Length-1;i++){
                        float mid=(cuts[i]+cuts[i+1])*.5f;
                        float width=cuts[i+1]-cuts[i]+.26f;
                        float h=4.96f+.68f*((i*2+side+2)%4);
                        V p=new V((mid-20)*side,G(mid-20),.53f*Sin(i*2.61f+side));
                        Slab(p+Y*(h*.5f-.71f)-Z*1.68f,width,h+1.42f,3.36f,i%2==0?0x937057:0x8a7962,cast);
                        Slab(p+Y*h-Z*1.382f,width+.14f,.193f,4.16f,iron);
                        int c=(i+side+1)%3==0?0x495f5d:0x88452f;
                        Flute(p+Y*(h-1.287f)+Z*.032f,width-.187f,2.238f,c);
                        Slab(p+Y*(h-2.454f)+Z*.183f,width,.146f,.388f,rust);
                        V vent=p+Y*(h-1.293f)+Z*.117f;
                        Slab(vent,3.167f,1.086f,.121f,coal);
                        for(int j=-2;j<=2;j++)Slab(vent+Y*(j*.19f)+Z*.099f,3.219f,.071f,.164f,iron);
                        if(i==3&&side==1){
                            // The slot between the tyre and the yellow ladder leads
                            // to a recessed service door below the upper works.
                            V door=p+X*.406f+Y*1.177f+Z*.088f;
                            Slab(door,1.936f,2.791f,.157f,coal);
                            Flute(door+Z*.087f,1.738f,2.589f,0x3b6263);
                            Beam(door-Y*.241f-X*.346f+Z*.175f,door-Y*.241f+X*.482f+Z*.175f,.069f,iron);
                            Deck(door+Y*1.481f+Z*.566f,3.384f,1.379f,rust);
                            V lamp=door+Y*1.063f+Z*.835f;
                            Tube(lamp,lamp+Y*.389f,.022f,iron);
                            CageLamp(lamp);
                            V run=new V(12.946f,G(12.946f)+1.1f,5.763f);
                            Pipe(run,run-Z*6.329f,.096f,rust);
                            Pipe(run,run+Y*2.321f,.096f,rust);
                            for(int j=0;j<2;j++){
                                V cross=run+Y*(1.931f+j*.281f)-Z*(.68f+j*.468f);
                                Wire(cross+X*.33f,cross-X*1.596f,.331f+.165f*j,.023f);
                            }
                        }
                    }
                    Finish();
                }
            }
            public static void Build(){
                Material keep=mat;mat=Surface("Bastion");
                try{
                    Random.InitState(79053);
                    Street();StartKerbs();
                    Residence();Coach();Repair();Water();
                    Tenements();Utility();EndKerbs();
                    Desert();Monument();LostCity();
                    SkyMarket();Tram();Foundry();Exchange();Still();
                    DryDock();Cradles();HighStreet();BoilerStack();
                    SalvagedEdges();Aqueduct();LowerEnd();KerbScatter();BackLots();
                    FurnaceMask();HighKeep();Bastions();SignalHall();UpperWorks();
                }finally{mat=keep;}
            }
        }
    }
}
