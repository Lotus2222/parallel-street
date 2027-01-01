using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            const int limeCoat=1020, redBrick=1021, chinaTile=1022, steel=1023, paint=1024, wood=1025,
                paving=1026, step=1027, dado=1028, rough=1029, foliage=1030,
                fleck=1034, water=1035, stack=1036, roller=1037, roof=1038, flue=1039, lit=1040, paneGlass=16, write=1050;
            const int ink=0x24282a, pipe=0x544d43, rust=0x894e39, blueGrey=0x72827f, dirty=0xbdb6a2, old=0x96917e,
                plasterWhite=0xdedccc, dark=0x202423, stoneGrey=0x87877e, cream=0xeee6ca, enamel=0x34665f,
                brickRed=0xa35d43, frame=0x574333, redPaint=0xb2402e, waterBlue=0x375d69;
            const float tau=PI*2, level=GorgeWater.Level;
            static readonly V X=V.right,Y=V.up,Z=V.forward,D=new V(0,-.072f,1),N=new V(0,1,.072f).normalized;
            static V P(float x,float z,float dy=0)=>new V(x,G(z)+dy,z);
            static V Rad(float t)=>X*Cos(t)+Z*Sin(t);
            static void Slab(V p,float w,float h,float d,int c,int k=limeCoat,float lip=0){
                V x=X*w*.5f,y=Y*h*.5f,z=Z*d*.5f;
                if(lip>0)RoundBox(p,x,y,z,Min(lip,Min(w,Min(h,d))*.32f),c,k);
                else PlainBox(p,x,y,z,c,k);
            }
            static void Ring(V p,V x,V y,float r,int c,int k=steel,int n=24){
                V a=p+x;
                for(int t=1;t<=n;t++){
                    V b=p+x*Cos(t*tau/n)+y*Sin(t*tau/n);
                    Tube(a,b,r,c,k,6);a=b;
                }
            }
            static void Beam(V a,V b,float w,int c=pipe,int k=steel,float thick=0){
                V u=(b-a)*.5f,v=V.Cross(u,Abs(u.normalized.z)>.91f?Y:Z).normalized*w*.5f;
                PlainBox(a+u,u,v,V.Cross(u,v).normalized*(thick>0?thick:w)*.5f,c,k);
            }
            public static void Build(){
                Material previous=mat;
                var seed=Random.state;
                try{
                    mat=Surface("Gorge");Random.InitState(175053);
                    Lane();
                    StartKerbs();
                    InnCourt();
                    BalconyDistrict();
                    StairCourt();
                    Wharf();
                    StreetMarket();
                    EndKerbs();
                    Cables();
                    Bank();
                    Karst();
                    Ferries();
                    Reservoir();
                }finally{mat=previous;Random.state=seed;}
            }
            static void Lid(float x,float z,float r){
                V p=P(x,z,.012f);
                Tube(p-N*.048f,p,r+.042f,pipe,steel,44,-1,true);
                Tube(p,p+N*.006f,r,0x373a37,steel,44,-1,true);
                p+=N*.009f;
                Ring(p,X*r,D*r,.008f,stoneGrey,steel,36);
                Ring(p,X*r*.73f,D*r*.73f,.006f,old,steel,30);
                for(int j=-6;j<=6;j++){
                    float t=j*r*.133f,w=Sqrt(.78f*r*r-t*t);
                    Beam(p+D*t-X*w,p+D*t+X*w,.011f,pipe);
                }
            }
            static void Lane(){
                Begin("Gorge - graded lane");
                group.gameObject.layer=28;
                group.gameObject.AddComponent<GorgeWater>().Pavement=true;
                // Crossfalls and the two offset drainage runs keep the walking line
                // continuous through the changing widths of the courts.
                PlainBox(P(0,10,-1.056f),X*14.23f,Y*1.048f,D*27.65f,0x69665c,step);
                PlainBox(P(0,44.76f,-1.056f),X*4.02f,Y*1.048f,D*7.128f,0x766e62,step);
                for(int j=0;j<2;j++){
                    float from=j==0?-15.92f:8.03f;
                    float end=j==0?8.03f:51.82f;
                    while(from<end-.008f){
                        float span=Min(end-from,j==0?R(.44f,.82f):R(.786f,1.24f));
                        float z=from+.5f*span;
                        float mid=.264f*Sin(z*.217f)-.112f;
                        float width=2.138f+.268f*Sin(z*.195f);
                        float a=mid-width;
                        while(a<mid+width-.012f){
                            float b=Min(mid+width,a+R(.69f,1.62f));
                            if(mid+width-b<.36f)b=mid+width;
                            V p=P((a+b)*.5f,z,-.164f+R(.0f,.01f));
                            V run=j==0?D:Z;
                            PlainBox(p,X*((b-a)*.5f-.004f),Y*.172f,run*(span*.5f-.004f),Tone(0x847e74,R(.88f,1.064f)),paving);
                            if(j==1)PlainBox(p+Y*.159f+Z*(span*.5f-.023f),X*((b-a)*.5f-.006f),Y*.015f,Z*.023f,0x968d7c,step);
                            a=b;
                        }
                        foreach(int s in new[]{-1,1}){
                            float lip=mid+s*width;
                            PlainBox(P(lip+s*.086f,z,-.063f),X*.086f,Y*.068f,D*span*.5f,0x464541,rough);
                            if(z<42&&R()<.165f){
                                for(int i=0;i<11;i++)PlainBox(P(lip+s*.086f,z+span*(i-5)/11,.021f),X*.082f,Y*.012f,D*.015f,0x534d45,steel);
                            }
                            PlainBox(P(lip+s*.349f,z,-.105f),X*.177f,Y*.174f,D*(span*.5f-.005f),Tone(old,R(.68f,.943f)),step);
                            PlainBox(P(lip+s*1.317f,z,-.147f),X*.794f,Y*.212f,D*(span*.5f-.002f),0x776d5f,step);
                        }
                        from+=span;
                    }
                }
                Lid(-.63f,5,.359f);Lid(.76f,19,.321f);Lid(-.4f,39,.375f);
                Finish();
            }
            static void Bank(){
                Begin("Gorge - drowned steps");
                const float rise=.167f,run=.372f;
                float y=G(51.82f);
                for(int i=0;i<43;i++){
                    float z=51.82f+(i+.5f)*run;
                    float tread=y-i*rise;
                    float split=.29f*Sin(i*4.27f);
                    for(int j=0;j<4;j++){
                        float a=j==0?-3.62f:-3.62f+1.81f*j+split;
                        float b=j==3?3.62f:-3.62f+1.81f*(j+1)+split;
                        Slab(new V((a+b)*.5f,tread-.536f,z),b-a-.006f,1.072f,run+.012f,Tone(0x837b70,R(.783f,1.12f)),step,.022f);
                    }
                    for(int s=-1;s<=1;s+=2){
                        Slab(new V(s*3.479f,tread-.548f,z),.513f,1.38f,run+.018f,0x71685d,1041);
                        if(i%4==0){
                            V foot=new V(s*(s>0?3.218f:2.767f),tread,z);
                            V rail=foot+Y*.923f;
                            Tube(foot-Y*.18f,rail,.039f,0x7c472e,steel,10);
                            Tube(foot,foot+Y*.078f,.091f,pipe,steel,12,-1,true);
                            if(i>0){
                                V riseTo=rail+Y*(4*rise)-Z*(4*run);
                                Tube(rail,riseTo,.044f,0x8c5538,steel,12);
                                Tube(rail-Y*.423f,riseTo-Y*.423f,.013f,pipe);
                            }else{
                                V b=P(foot.x,49.44f,1.032f);
                                Tube(b-Y*1.063f,b,.039f,rust);
                                Tube(b,rail,.047f,rust);
                            }
                        }
                    }
                }
                Finish();
            }
            static void Reservoir(){
                Begin("Gorge - lone chimney");
                var b=new V(-13.47f,level,228);
                const float height=23.8f;
                Tube(b-Y*3,b+Y*height,2.91f,0x894d3e,stack,72,1.76f);
                Tube(b+Y*(height-.39f),b+Y*height,1.92f,0x633f32,stack,72,1.93f);
                Tube(b+Y*(height-.59f),b+Y*(height-.42f),1.845f,0x583e34,flue,72);
                Tube(b+Y*(height-1.35f),b+Y*height,1.41f,ink,flue,72);
                for(int i=0;i<72;i++){
                    V a=Rad(i*tau/72),d=Rad((i+1)*tau/72),p=b+Y*height;
                    Quad(p+a*1.405f,p+d*1.405f,p+d*1.93f,p+a*1.93f,0x815746,stack);
                }
                Finish(false);
                mat=Surface("GorgeRiver");
                Begin("Gorge - high water");
                group.gameObject.layer=4;
                group.gameObject.AddComponent<GorgeWater>();
                Quad(new V(-560,level,-456),new V(-560,level,610),new V(560,level,610),new V(560,level,-456),old,water);
                Finish(false);
            }
        }
    }
}
