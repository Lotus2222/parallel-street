using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static void AtelierCanal(Transform root){
        Folder("Les deux heures   Canal fittings",root);
        Trio.CanalFittings();
    }

    static partial class Trio {
        public static void CanalFittings()=>Empire.Fittings();

        static partial class Empire {
            public static void Fittings(){
                Begin("HL   Marquise",3.98f,G(4.57f),4.57f,-90);
                Marquise();
                Finish();

                Begin("HL   Garden finials");
                GateCaps(-1,4.86f);
                GateCaps(1,19.52f);
                GateCaps(-1,40.99f);
                Finish();

                Begin("HL   House at the water",.76f,quay,88.023f,180);
                QuayDoor();
                Attic();
                Finish(false);

                GableVent("garden",P(-7.66f,4.861f),90,6.976f);
                GableVent("lower",P(6.616f,19.52f),-90,6.976f);
                GableVent("east",new V(14.365f,quay,89.414f),179,6.976f);
                GableVent("west",new V(-20.639f,quay,89.354f),188,6.734f);

                Begin("HL   Landing",0,surface,0);
                Landing();
                Finish(false);

                Begin("HL   Moored tender",5.16f,surface,79.99f);
                Tender();
                Finish(false);
            }

            // A bent flat bar or a stone moulding. p is on the exposed face.
            static void Moulding(V p,V u,V v,V depth,float band,int c,int k,int n,float arc=PI){
                V a=p+u,b=a-u.normalized*band;
                if(arc<tau)Quad(a,b,b+depth,a+depth,c,k);
                for(int i=1;i<=n;i++){
                    float t=arc*i/n;
                    V d=p+Cos(t)*u+Sin(t)*v;
                    V e=d-band*(Cos(t)*u.normalized+Sin(t)*v.normalized);
                    Quad(a,d,e,b,c,k);
                    Quad(a,a+depth,d+depth,d,c,k);
                    Quad(b,e,e+depth,b+depth,c,k);
                    Quad(b+depth,e+depth,d+depth,a+depth,c,k);
                    a=d;b=e;
                }
                if(arc<tau)Quad(b,a,a+depth,b+depth,c,k);
            }

            // The two braces support the original hood outside the stone door head.
            static void Marquise(){
                const int verdigris=0x547265,rim=0x829180,gilt=0xc09a59;
                B(0,3.103f,1.236f,2.245f,.151f,.047f,verdigris,metal);
                B(0,3.176f,1.227f,2.284f,.034f,.098f,rim,metal);
                B(0,3.028f,1.224f,2.259f,.045f,.118f,iron,rail);
                for(int j=-2;j<=2;j++){
                    B(.369f*j,3.027f,.864f,.033f,.045f,.714f,verdigris,metal);
                    Tube(new V(.369f*j,3.102f,1.253f),new V(.369f*j,3.102f,1.277f),.021f,gilt,brass,10,.016f,true);
                }
                for(int s=-1;s<=1;s+=2){
                    float x=s*1.033f;
                    B(s*1.083f,3.096f,.596f,.053f,.156f,1.207f,verdigris,metal);
                    B(s*1.089f,3.169f,.588f,.075f,.031f,1.201f,rim,metal);
                    B(x,2.838f,.036f,.104f,.422f,.084f,iron,rail);
                    B(x,3.011f,.625f,.064f,.077f,1.16f,iron,rail);
                    // The quarter ellipse runs from the bracket's shoe to the outer beam.
                    Moulding(new V(x+.022f,2.655f,1.105f),-V.forward*1.062f,V.up*.363f,
                        -V.right*.044f,.039f,verdigris,metal,16,PI*.5f);
                    Moulding(new V(x+.02f,2.897f,.151f),V.forward*.094f,V.up*.096f,
                        -V.right*.04f,.022f,rim,metal,18,tau);
                    B(s*.942f,3.66f,.046f,.143f,.194f,.098f,iron,metal);
                    V foot=new V(s*.942f,3.157f,1.108f),head=new V(s*.942f,3.677f,.034f);
                    Tube(foot,V.Lerp(foot,head,.105f),.059f,rim,metal,12,.038f,true);
                    Tube(V.Lerp(foot,head,.876f),head,.033f,rim,metal,12,.057f,true);
                }
                // The knocker stands just proud of the panel frames, on the centre stile.
                B(0,1.929f,.349f,.113f,.289f,.088f,0x84663a,brass);
                Tube(new V(0,1.999f,.383f),new V(0,1.999f,.438f),.073f,gilt,brass,18,.049f,true);
                Tube(new V(0,1.805f,.38f),new V(0,1.805f,.423f),.048f,gilt,brass,14,.039f,true);
                Moulding(new V(0,1.902f,.443f),V.right*.093f,V.up*.119f,-V.forward*.033f,
                    .022f,gilt,brass,32,tau);
                B(0,1.307f,.441f,.342f,.022f,.031f,gilt,brass);
                Tube(new V(-1.073f,1.445f,.153f),new V(-1.073f,1.445f,.169f),.061f,gilt,brass,18,.052f,true);
            }

            static void GateCaps(int s,float z){
                for(int q=-1;q<=1;q+=2){
                    V p=P(3.278f*s,z+q*1.034f);
                    B(p.x,p.y+1.325f,p.z,.475f,.059f,.477f,stoneBlue,stone);
                    Tube(p+V.up*1.479f,p+V.up*1.537f,.176f,putty,stone,14,.144f,true);
                    Tube(p+V.up*1.597f,p+V.up*1.672f,.155f,putty,stone,14,.091f,true);
                    Tube(p+V.up*1.654f,p+V.up*1.768f,.081f,stoneBlue,stone,14,.152f);
                    Tube(p+V.up*1.768f,p+V.up*1.895f,.152f,stoneBlue,stone,14,.114f);
                    Tube(p+V.up*1.895f,p+V.up*1.967f,.114f,stoneBlue,stone,14,.027f,true);
                }
            }

            static void QuayDoor(){
                B(0,3.111f,.253f,2.337f,.116f,.574f,putty,stone);
                Moulding(new V(0,3.15f,.547f),V.right*1.137f,V.up*.503f,
                    -V.forward*.56f,.132f,putty,stone,24);
                Moulding(new V(0,3.15f,.581f),V.right*1.148f,V.up*.528f,
                    -V.forward*.086f,.045f,stoneBlue,slate,24);
                B(0,3.579f,.512f,.224f,.237f,.207f,chalk,stone);
                for(int s=-1;s<=1;s+=2){
                    float x=s*.943f;
                    B(x,1.56f,.147f,.176f,2.871f,.311f,0xc5b598,stone);
                    B(x,.4f,.182f,.26f,.588f,.392f,stoneBlue,stone);
                    B(x,2.844f,.204f,.26f,.069f,.418f,putty,stone);
                    B(x,2.966f,.234f,.286f,.183f,.486f,putty,stone);
                    B(x,3.056f,.265f,.327f,.055f,.539f,stoneBlue,stone);
                }
                // One narrow string course supports the existing upper sill brackets.
                B(0,4.345f,.071f,13.207f,.141f,.169f,0xb2ab99,stone);
                B(0,4.406f,.114f,13.239f,.041f,.117f,putty,stone);
            }

            // The hood returns to the slate slope below the old ridge. Keep the chimney
            // alone against the sky and leave the pair of occupied windows untouched.
            static void Attic(){
                const float eave=8.094f,front=-.484f;
                const int zinc=0x697779;
                B(0,eave-.275f,.136f,13.256f,.128f,.305f,0x817d70,stone);
                for(int j=-3;j<=3;j++)for(int s=-1;s<=1;s+=2)
                    B(j*2.068f+s*.169f,eave-.392f,.088f,.111f,.175f,.216f,putty,stone);
                // Cheeks, sill and a divided, unlit sash. Small individual panes do
                // not introduce another human-sized opening into the window survey.
                B(0,eave+1.139f,front-.866f,1.696f,1.441f,1.732f,zinc,slate);
                B(0,eave+.764f,front+.063f,1.858f,.146f,.237f,putty,stone);
                B(0,eave+1.312f,front+.034f,1.344f,.991f,.095f,bottleGreen,oak);
                for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
                    B(i*.302f,eave+1.31f+j*.212f,front+.086f,.533f,.357f,.03f,0x273547,pane);
                for(int s=-1;s<=1;s+=2){
                    B(s*.749f,eave+1.319f,front+.047f,.093f,1.041f,.142f,putty,stone);
                    B(s*.91f,eave+1.833f,front-.768f,.251f,.107f,2.07f,zinc,metal);
                }
                V centre=new V(0,eave+1.857f,front+.019f);
                V ArchPoint(float t)=>centre+new V(.937f*Cos(t),.426f*Sin(t),0);
                for(int i=0;i<20;i++){
                    V a=ArchPoint(i*PI/20),b=ArchPoint((i+1)*PI/20);
                    Face(centre,a,b,zinc,slate);
                }
                Moulding(centre+V.forward*.152f,V.right*1.018f,V.up*.507f,
                    -V.forward*2.822f,.129f,tileBlue,slate,20);
                Moulding(centre+V.forward*.182f,V.right*1.039f,V.up*.537f,
                    -V.forward*.097f,.088f,zinc,metal,20);
            }

            static void GableVent(string title,V p,float yaw,float eave){
                Begin("HL   Oeil de boeuf "+title,p.x,p.y,p.z,yaw);
                V centre=V.up*(eave+1.219f);
                Tube(centre-V.forward*.018f,centre+V.forward*.063f,.545f,ink,oak,28,-1,true);
                for(int j=-3;j<=3;j++){
                    float y=.122f*j;
                    B(0,centre.y+y,.081f,2*Sqrt(.512f*.512f-y*y),.068f,.066f,copper,oak);
                }
                Moulding(centre+V.forward*.185f,V.right*.656f,V.up*.656f,-V.forward*.199f,.184f,putty,stone,32,tau);
                Moulding(centre+V.forward*.208f,V.right*.553f,V.up*.553f,-V.forward*.07f,.066f,stoneBlue,slate,32,tau);
                B(0,centre.y+.586f,.117f,.235f,.251f,.229f,chalk,stone);
                Finish(p.z<64);
            }

            // Heights here and on the tender are relative to the reflected water plane.
            const float leftEye=1.658f,rightEye=7.966f;
            static void Landing(){
                for(int i=-12;i<=12;i++){
                    B(1.665f*i,.156f,81.366f,1.647f,.414f,.173f,
                        i%3==0?0x414946:0x39403d,stone);
                    B(1.665f*(i+.5f),.547f,81.372f,1.644f,.349f,.138f,
                        i%4==1?0x736f67:0x666664,stone);
                }
                foreach(float x in new[]{-11.65f,-4.158f,leftEye,rightEye,15.819f}){
                    B(x,.573f,81.284f,.221f,.219f,.096f,iron,rail);
                    Tube(new V(x,.581f,81.25f),new V(x,.581f,81.031f),.054f,copper,metal,10,-1,true);
                    Moulding(new V(x,.463f,81.051f),V.right*.145f,V.up*.145f,V.forward*.04f,.04f,iron,metal,16,tau);
                }
                const float ladder=-6.633f;
                for(int s=-1;s<=1;s+=2){
                    float x=ladder+s*.326f;
                    B(x,.434f,80.974f,.069f,1.413f,.063f,copper,metal);
                    Moulding(new V(x-.032f,1.133f,81.381f),V.forward*.436f,V.up*.321f,
                        V.right*.064f,.062f,copper,metal,16);
                    B(x,.968f,81.786f,.069f,.347f,.063f,copper,metal);
                    B(x,.865f,81.786f,.167f,.076f,.162f,iron,rail);
                    B(x,.407f,81.138f,.061f,.068f,.35f,iron,rail);
                }
                for(int j=0;j<4;j++)Tube(new V(ladder-.325f,.072f+j*.284f,80.974f),
                    new V(ladder+.325f,.072f+j*.284f,80.974f),.031f,iron,rail,8);

                // The two low railings end at the existing hedges. The opening follows
                // the paving, with the lantern and its standing figure out in front.
                for(int s=-1;s<=1;s+=2){
                    float x=.866f+s*3.417f,end=5.32f*s,mid=(x+end)*.5f,w=Abs(x-end);
                    const float z=85.664f;
                    B(x,1.244f,z,.397f,.94f,.398f,0x897d6b,stone);
                    B(x,.933f,z,.485f,.241f,.492f,stoneBlue,stone);
                    B(x,1.724f,z,.511f,.106f,.509f,putty,stone);
                    Tube(new V(x,1.769f,z),new V(x,1.893f,z),.208f,putty,stone,8,.067f,true);
                    B(mid,.926f,z,w,.277f,.207f,stoneBlue,stone);
                    B(mid,1.572f,z,w,.047f,.051f,copper,rail);
                    for(float d=.268f;d<w;d+=.211f)
                        B(x+s*d,1.343f,z,.034f,.628f,.034f,iron,rail);
                }
            }

            // A narrow stem, wider transom and higher bow. The lowest strake continues
            // below the clip plane so that the edge stays closed in the reflection.
            static void Tender(){
                const int plank=0x805637,painted=0x64827c,rubRail=0xc79c65;
                float Sheer(float t)=>.418f+.183f*t*t-.041f*t;
                V Hull(float t,float h,int s){
                    float beam=.041f+.697f*(1-t*t)+.145f*t*(1+t);
                    return new V(t*(2.17f+.18f*h),Lerp(-.273f,Sheer(t),h),
                        s*beam*(.37f+.63f*Sqrt(h)));
                }
                float[] course={0,.359f,.542f,.709f,.849f,1};
                int[] colour={0x2b3430,painted,0x798d83,painted,0xe1cd9a};
                const int count=24;
                for(int i=0;i<count;i++){
                    float a=2f*i/count-1,b=2f*(i+1)/count-1;
                    for(int s=-1;s<=1;s+=2){
                        for(int j=0;j<colour.Length;j++){
                            float h=course[j],k=course[j+1];
                            Quad(Hull(a,h,s),Hull(b,h,s),Hull(b,k,s),Hull(a,k,s),colour[j],oak);
                        }
                        V p=Hull(a,1,s),q=Hull(b,1,s),lip=V.forward*(s*.037f),up=V.up*.043f;
                        Quad(p-lip+up,q-lip+up,q+lip+up,p+lip+up,rubRail,oak);
                        Quad(p+lip+up,q+lip+up,q+lip-up,p+lip-up,rubRail,oak);
                        Quad(p-lip-up,q-lip-up,q-lip+up,p-lip+up,plank,oak);
                        Quad(p+lip-up,q+lip-up,q-lip-up,p-lip-up,plank,oak);
                    }
                    float deck=i<2||i>=count-2?1:.489f;
                    Quad(Hull(a,deck,-1),Hull(b,deck,-1),Hull(b,deck,1),Hull(a,deck,1),deck==1?plank:0x463628,oak);
                }
                for(int s=-1;s<=1;s+=2){
                    float bulkhead=s*(1-4f/count);
                    Quad(Hull(bulkhead,.489f,-1),Hull(bulkhead,.489f,1),
                        Hull(bulkhead,1,1),Hull(bulkhead,1,-1),plank,oak);
                    for(int j=0;j<colour.Length;j++){
                        float h=course[j],k=course[j+1];
                        Quad(Hull(s,h,-1),Hull(s,h,1),Hull(s,k,1),Hull(s,k,-1),colour[j],oak);
                    }
                    Tube(Hull(s,1,-1)+V.up*.011f,Hull(s,1,1)+V.up*.011f,.053f,rubRail,oak,8,-1,true);
                    // Each thwart meets both sides at the same height. The oars rest on it.
                    V Seat(float t,float y,int side)=>Hull(t,(y+.273f)/(Sheer(t)+.273f),side);
                    float inner=.329f*s,outer=.472f*s;
                    const float low=.244f,top=.314f;
                    foreach(float t in new[]{inner,outer})
                        Quad(Seat(t,low,-1),Seat(t,low,1),Seat(t,top,1),Seat(t,top,-1),plank,oak);
                    foreach(float y in new[]{low,top})
                        Quad(Seat(inner,y,-1),Seat(inner,y,1),Seat(outer,y,1),Seat(outer,y,-1),rubRail,oak);
                    V o=new V(0,top+.031f,.118f*s),axis=V.right*s;
                    Tube(o-axis*1.147f,o+axis*1.607f,.034f,rubRail,oak,9,.026f,true);
                    Tube(o+axis*1.397f,o+axis*1.629f,.037f,plank,oak,8,-1,true);
                    Box(o-axis*1.364f,axis*.247f,V.up*.025f,V.forward*.097f,0xa98051,oak);

                    V cleat=Hull(.942f*s,1,0);
                    Tube(cleat-V.up*.026f,cleat+V.up*.146f,.046f,iron,metal,9,-1,true);
                    Tube(cleat+V.up*.132f-V.forward*.104f,cleat+V.up*.132f+V.forward*.104f,.029f,copper,metal,8,-1,true);
                    // Both painters terminate in actual wall rings below the projecting coping.
                    V eye=new V((s<0?leftEye:rightEye)-s*.12f-5.16f,.497f,81.073f-79.99f);
                    Wire(cleat+V.up*.099f,eye,.138f,.019f,0xc1a378,12);
                }
            }
        }
    }
}
