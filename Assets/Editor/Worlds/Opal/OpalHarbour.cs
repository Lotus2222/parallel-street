using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Opal {
            public static void Harbour(){
                // Both local facades face +Z. A positive local X goes downhill at 14,
                // uphill at the landing, with the bicycle on the street in between.
                Begin("Opal   14 shell house",5.9f,G(6.45f),6.45f,-90);
                HarbourDoor();
                Finish();
                Begin("Opal   14 singing stone",5.9f,G(6.45f),6.45f,-90);
                HarbourSail();
                Finish();
                // Turn the berth towards the approach. At right angles its glass
                // projects to less than a face at the other end of the street.
                const float berth=100.5f;
                Begin("Opal   Sand skiff",-6.16f,G(31),31,berth);
                HarbourSkiff();
                Finish();
                Begin("Opal   Sounding mast",-6.16f,G(31),31,berth);
                HarbourMast();
                Finish();
            }

            // Smooth across a hoop, hard along the cut edges of each shell section.
            static void HarbourSkin(int n,int bands,System.Func<int,int,V> at,System.Func<int,(int col,int tag)> coat){
                var ring=new V[n,bands+1];
                for(int i=0;i<n;i++)for(int j=0;j<=bands;j++)ring[i,j]=at(i,j);
                for(int j=0;j<bands;j++){
                    var c=coat(j);
                    int start=pts.Count;
                    for(int i=0;i<n;i++){
                        V across=ring[i,j+1]-ring[i,j];
                        for(int b=j;b<=j+1;b++){
                            V p=ring[i,b];
                            V tangent=(p-ring[(i+n-1)%n,b]).normalized+(ring[(i+1)%n,b]-p).normalized;
                            Pt(p,V.Cross(tangent,across).normalized,c.col,c.tag);
                        }
                    }
                    for(int i=0;i<n;i++){
                        int a=start+2*i,b=start+2*((i+1)%n);
                        Joint(a,b,b+1,a+1);
                    }
                }
            }

            static void HarbourCase(V centre,V u,V v,bool closed,
                params (float depth,float w,float h,float fillet,int col,int tag)[] profile){
                V axis=V.Cross(u,v);
                const int n=28;
                V Rim(int i,int j){
                    var s=profile[j];
                    float a=((i/7)+(i%7)/6f)*Mathf.PI*.5f;
                    float dx=(i<7||i>=21?1:-1)*(s.w-s.fillet);
                    float dy=(i<14?1:-1)*(s.h-s.fillet);
                    return centre+u*(dx+s.fillet*Mathf.Cos(a))+v*(dy+s.fillet*Mathf.Sin(a))+axis*s.depth;
                }
                int end=profile.Length-1;
                HarbourSkin(n,end,Rim,j=>(profile[j+1].col,profile[j+1].tag));
                if(!closed)return;
                for(int i=0;i<n;i++){
                    int k=(i+1)%n;
                    Face(centre+axis*profile[0].depth,Rim(k,0),Rim(i,0),profile[0].col,profile[0].tag);
                    Face(centre+axis*profile[end].depth,Rim(i,end),Rim(k,end),profile[end].col,profile[end].tag);
                }
            }

            static void HarbourLine(V a,V control,V b,float thickness,int col,int tag=401){
                V p=a;
                for(int i=1;i<=18;i++){
                    float t=i/18f;
                    V q=(1-t)*(1-t)*a+2*t*(1-t)*control+t*t*b;
                    Tube(p,q,thickness,col,tag,6);
                    p=q;
                }
            }

            static void HarbourLens(V p,float width,float height,int tint){
                float a=width*.5f,b=height*.5f;
                // Seat the rear of the lens inside the blue gasket. PlainBox keeps the
                // survey quad intact and avoids the automatic woodwork for ordinary glass.
                HarbourCase(p,V.right,V.up,false,
                    (-.052f,a+.105f,b+.132f,.196f,0x365561,401),
                    (.062f,a+.108f,b+.134f,.198f,0xbccdc3,400),
                    (.115f,a+.092f,b+.098f,.169f,0xfff6db,400),
                    (.124f,a+.054f,b+.055f,.111f,0xe5e5cc,400),
                    (.121f,a-.008f,b-.008f,.089f,0x16434f,401),
                    (.014f,a-.013f,b-.012f,.081f,0x2b6267,401));
                PlainBox(p+V.forward*.023f,V.right*a,V.up*b,V.forward*.021f,tint,144);
                B(p.x,p.y-b-.075f,p.z+.123f,.234f,.038f,.033f,0x68e6da,404);
                // An eyebrow, set into the top casing, shades the glass without
                // masking its sight line. A tiny brass lock at either end.
                V brow=p+J*(b+.074f);
                HarbourCase(brow,I,-K,true,
                    (-.014f,a-.04f,.045f,.032f,blue,seam),
                    (.006f,a-.025f,.204f,.086f,tea,glaze),
                    (.031f,a-.03f,.217f,.094f,vermilion,dye),
                    (.052f,a-.045f,.198f,.079f,milk,shell));
                for(int s=-1;s<=1;s+=2){
                    V bolt=brow+I*(s*(a-.179f))+J*.013f;
                    Tube(bolt+K*.19f,bolt+K*.229f,.031f,blue,seam,10,-1,true);
                    Tube(bolt+K*.224f,bolt+K*.236f,.018f,gold,dye,8,-1,true);
                }
            }

            // An enamel relief of the tidal engine on the station and the skiff.
            static void HarbourSeal(V p,float r){
                V a=(I+J*.334f).normalized,b=V.Cross(K,a);
                Arch(p,a,b,r,.113f*r,.112f*r,blue,seam,36,.23f,6.05f);
                Arch(p,a,b,r*.819f,.071f*r,.118f*r,vermilion,dye,22,1.24f,5.85f);
                Tube(p-K*.045f*r,p+K*.089f*r,.429f*r,gold,dye,24,.373f*r,true);
                V moon=p+a*(r*.928f);
                Tube(moon-K*.044f*r,moon+K*.082f*r,r*.121f,tea,glaze,14,-1,true);
                Box(p+K*.094f*r,a*(r*.526f),b*(r*.039f),K*(r*.019f),blue,seam);
            }

            static void HarbourDoor(){
                V x=V.right,y=V.up,z=V.forward;
                HarbourCase(new V(0,.02f,-.108f),x,-z,true,
                    (-.421f,2.789f,1.429f,.791f,0x796760,401),
                    (.078f,2.794f,1.431f,.79f,0xc1967a,400),
                    (.244f,2.622f,1.34f,.709f,0x285159,401));
                // A low soft-sided cabin gathered into a narrow dark belt.
                HarbourCase(new V(0,1.48f,0),x,y,true,
                    (-2.223f,2.289f,1.206f,.852f,0xd3bc9d,400),
                    (-2.054f,2.723f,1.402f,1.01f,0xe4caaa,400),
                    (-1.52f,3.124f,1.58f,1.105f,0xffeed3,400),
                    (-.47f,3.322f,1.682f,1.119f,0xfff7df,400),
                    (-.249f,3.29f,1.68f,1.112f,0xe9dfbe,400),
                    (-.207f,3.228f,1.623f,1.101f,0x193d4c,401),
                    (.183f,3.211f,1.611f,1.068f,0x338995,403),
                    (.218f,3.286f,1.66f,1.089f,0x244555,401),
                    (.659f,3.258f,1.659f,.986f,0xf6eed1,400),
                    (1.169f,3.108f,1.58f,.761f,0xfff4d5,400),
                    (1.379f,2.963f,1.469f,.655f,0xf4e6c4,400),
                    (1.418f,2.871f,1.388f,.562f,0xfff4da,400));
                HarbourLens(new V(.762f,1.677f,1.419f),1.04f,1.472f,0x297386);
                HarbourLens(new V(2.044f,1.677f,1.419f),1.04f,1.472f,0x327988);

                // Keep the crown under the roof and the complete seal above the tread.
                V door=new V(-.931f,1.56f,1.417f);
                HarbourCase(door,x,y,false,
                    (-.033f,.954f,1.28f,.747f,0x28525c,401),
                    (.05f,.947f,1.279f,.745f,0xc0cabc,400),
                    (.081f,.935f,1.262f,.735f,0x303e46,401),
                    (.161f,.908f,1.247f,.704f,0xfff2ce,400),
                    (.206f,.852f,1.208f,.673f,0xfffae7,400),
                    (.214f,.802f,1.168f,.61f,0xf27943,402),
                    (.201f,.772f,1.129f,.586f,0x294755,401),
                    (.095f,.731f,1.107f,.555f,0x456367,401));
                HarbourCase(door,x,y,true,
                    (-.031f,.795f,1.172f,.541f,0x184655,401),
                    (.107f,.768f,1.144f,.541f,0x286879,403));
                V Join(float dx,float dy)=>door+new V(dx,dy,.114f);
                V[] seam={Join(.043f,-1.11f),Join(.043f,-.403f),Join(-.185f,-.143f),Join(-.185f,.499f),Join(.069f,.785f),Join(.069f,1.11f)};
                for(int i=1;i<seam.Length;i++)Tube(seam[i-1],seam[i],.014f,0x153b4b,401,8);
                HarbourSeal(Join(.347f,.626f),.196f);
                for(int s=-1;s<=1;s+=2){
                    float a=s*.421f;
                    V seat=Join(a,.224f);
                    Tube(seat-z*.017f,seat+z*.031f,.141f,0x1b404c,401,28,-1,true);
                    Tube(seat+z*.024f,seat+z*.061f,.106f,s>0?0xf9ad37:0x87e4dc,s>0?402:404,24,.08f,true);
                    Arch(seat+z*.002f,x,y,.183f,.018f,.023f,0xf6e4bf,400,20,.21f,5.83f,.16f);
                    for(int i=0;i<3;i++)
                        B(door.x+a,1.39f-i*.084f,1.535f,.176f-.034f*i,.026f,.034f,0x7bb7ae,403);
                }
                // Rounded boarding tread steps down to the sloping sand behind the bicycle.
                HarbourCase(new V(door.x,0,1.891f),x,-z,true,
                    (-.142f,1.131f,.638f,.395f,0x37505a,401),
                    (.151f,1.135f,.642f,.397f,0xc8ad8c,400),
                    (.209f,1.078f,.601f,.369f,0xfdcb66,402),
                    (.242f,1.051f,.573f,.332f,0xf6e1bc,400));
                for(int i=0;i<4;i++)
                    B(door.x,.243f,1.768f+i*.142f,1.59f-.074f*i,.012f,.029f,0x42616a,401);
                HarbourSeal(new V(1.403f,.498f,1.424f),.256f);
                for(int s=-1;s<=1;s+=2)for(int i=0;i<3;i++)
                    B(1.403f+s*(.697f-.065f*i),.564f-.068f*i,1.427f,.72f-.13f*i,.025f,.031f,
                        i==0?0xe95935:0x315561,i==0?402:401);
                // The address reads from +Z and sits above the handlebar line.
                V plaque=new V(-2.379f,1.933f,1.423f);
                Tube(plaque-z*.061f,plaque+z*.077f,.433f,0x31515a,401,36,.416f,true);
                Tube(plaque+z*.071f,plaque+z*.102f,.391f,0xe55936,402,36,-1,true);
                Number14(plaque.x,plaque.y,plaque.z+.111f,.411f,0xfff8dd,400);
                for(int j=0;j<4;j++){
                    float v=j*.105f;
                    B(plaque.x,1.287f-v,1.441f,.527f-v,.059f,.088f,0x3d6567,401);
                }
            }

            static void HarbourSail(){
                // A pierced, leaning shell with a continuous lining. Its opening
                // is turned uphill toward the first view down the lane.
                V Section(float a,float t,float depth){
                    float u=Mathf.Cos(a),v=Mathf.Sin(a);
                    float x=Mathf.Lerp(-.79f+1.924f*u-.389f*v,-.07f+3.678f*u-.686f*v+.498f*u*v,t);
                    float y=Mathf.Lerp(4.539f+1.292f*v,3.635f+2.874f*v,t);
                    return new V(x,y,-.493f+.413f*x+(.538f-.113f*v)*depth);
                }
                var seam=new (float t,float depth,int colour,int tag)[]{
                    (.92f,-.82f,0xe8d5b4,400),(.99f,-.43f,0xe5ccac,400),
                    (1,.42f,0xffedd1,400),(.974f,.87f,0xf9e6c3,400),
                    (.925f,1,0xfff9e6,400),(.846f,1.029f,0xfff6dc,400),
                    (.82f,1.011f,0xd45b36,402),(.79f,1.025f,0xffefd4,400),
                    (.53f,1.119f,0xfff2d4,400),(.243f,1.037f,0xf4dfc0,400),
                    (.097f,.941f,0xfff5dc,400),(.041f,.763f,0xb7c4b7,400),
                    (.006f,.379f,0x205365,401),(0,.157f,0x5ab7b5,403),
                    (.009f,-.374f,0x204656,401),(.043f,-.755f,0x7cbdb6,403),
                    (.136f,-.98f,0xefd7af,400),(.756f,-1.097f,0xffebcb,400),
                    (.92f,-.82f,0xe8d5b4,400)
                };
                HarbourSkin(56,seam.Length-1,(i,j)=>Section(i*Mathf.PI/28,seam[j].t,seam[j].depth),
                    j=>(seam[j+1].colour,seam[j+1].tag));

                // A little sounding weight hung across the opening.
                V head=new V(-1.056f,4.818f,-.926f);
                for(int s=-1;s<=1;s+=2){
                    V anchor=Section(1.45f+s*.736f,.048f,.14f);
                    V d=(head-anchor).normalized;
                    Tube(anchor,anchor+d*.194f,.092f,0xd26736,402,10,.052f,true);
                    HarbourLine(anchor+d*.16f,(anchor+head)*.5f-V.up*.145f,head,.014f,0x1d4957);
                }
                V At(float h)=>head+V.up*h;
                Tube(At(.064f),At(-.117f),.061f,0x295162,401,10,.064f,true);
                Tube(At(-.065f),At(-.248f),.069f,0xf9a539,402,16,.244f);
                Tube(At(-.248f),At(-.326f),.244f,0xd15236,402,16,.24f);
                Tube(At(-.326f),At(-.526f),.24f,0x56c0bb,403,16,.163f);
                Tube(At(-.526f),At(-.577f),.163f,0x90fff0,404,16,.118f);
                Tube(At(-.577f),At(-.799f),.118f,0x285461,401,16,.019f,true);
            }

            static void HarbourSpindle(V centre,V u,V v,int n,
                params (float pos,float offset,float a,float b,int col,int tag)[] sections){
                V axis=V.Cross(u,v);
                V Core(int j)=>centre+axis*sections[j].pos+u*sections[j].offset;
                V Skin(int i,int j){
                    float t=i*(2*Mathf.PI/n);
                    return Core(j)+u*(sections[j].a*Mathf.Cos(t))+v*(sections[j].b*Mathf.Sin(t));
                }
                int end=sections.Length-1;
                HarbourSkin(n,end,Skin,j=>(sections[j+1].col,sections[j+1].tag));
                for(int i=0;i<n;i++){
                    int k=(i+1)%n;
                    Face(Core(0),Skin(k,0),Skin(i,0),sections[0].col,sections[0].tag);
                    Face(Core(end),Skin(i,end),Skin(k,end),sections[end].col,sections[end].tag);
                }
            }

            static void HarbourSkiff(){
                V x=V.right,y=V.up,z=V.forward;
                // The pier floats visually clear of the wing roots, but the central
                // swivel and its four raked feet bear directly on the sloping sand.
                V pin=x*1.033f;
                HarbourSpindle(pin,x,-z,24,
                    (-.284f,0,1.347f,1.173f,0x927259,400),
                    (.163f,0,1.334f,1.169f,0xb8a487,400),
                    (.273f,0,1.19f,1.056f,0xffeed0,400),
                    (.288f,0,.547f,.48f,0x24444c,401),
                    (.725f,0,.426f,.389f,0x397781,403));
                for(int i=0;i<4;i++){
                    float t=(i+.5f)*Mathf.PI*.5f;
                    V right=x*Mathf.Cos(t)+z*Mathf.Sin(t);
                    V foot=pin+right*1.088f+y*.225f,knee=pin+right*.712f+y*.859f;
                    Tube(foot,knee,.081f,0x2e5057,401,10,.046f);
                    Tube(foot,V.Lerp(foot,knee,.52f),.107f,0xf39546,402,10,.122f,true);
                }

                // A raised prow, narrow waist, and a small sealed stern socket.
                HarbourSpindle(V.zero,y,z,32,
                    (-1.731f,1.981f,.178f,.191f,0x84e4db,404),
                    (-1.697f,1.976f,.295f,.323f,0x164353,401),
                    (-1.418f,1.947f,.364f,.409f,0x274a58,401),
                    (-1.346f,1.924f,.457f,.509f,0xf29b3e,402),
                    (-1.202f,1.901f,.512f,.571f,0xce582f,402),
                    (-.806f,1.782f,.824f,1.097f,0xe6d4b7,400),
                    (-.211f,1.702f,1.067f,1.384f,0xffedcd,400),
                    (.667f,1.669f,1.155f,1.482f,0xfff4d8,400),
                    (1.642f,1.685f,1.133f,1.454f,0xfff9de,400),
                    (2.331f,1.746f,1.008f,1.235f,0xffefd2,400),
                    (2.954f,1.837f,.829f,.924f,0xf1e2c2,400),
                    (3.042f,1.872f,.776f,.855f,0x28535b,401),
                    (3.427f,1.993f,.621f,.707f,0x3b9ea4,403),
                    (3.513f,2.021f,.592f,.661f,0x244756,401),
                    (4.065f,2.284f,.422f,.455f,0xffedca,400),
                    (4.384f,2.487f,.301f,.279f,0xfff5de,400),
                    (4.483f,2.567f,.247f,.231f,0xd95131,402),
                    (4.58f,2.635f,.143f,.128f,0xee7434,402),
                    (4.605f,2.644f,.077f,.068f,0x98f6e4,404));
                HarbourSpindle(V.zero,x,-z,28,
                    (2.139f,1.014f,1.814f,1.001f,0x254659,401),
                    (2.719f,1.113f,1.569f,.913f,0x1d4655,401),
                    (2.806f,1.149f,1.495f,.884f,0xffd88e,400),
                    (3.113f,1.287f,1.147f,.682f,0x218094,403),
                    (3.25f,1.39f,.78f,.483f,0x56b5b4,403),
                    (3.327f,1.453f,.331f,.21f,0x90d2c7,403),
                    (3.342f,1.457f,.133f,.093f,0xe4f8dc,404));
                HarbourCase(new V(1.007f,1.781f,0),x,y,true,
                    (.434f,1.852f,.887f,.647f,0x26485b,401),
                    (1.139f,1.818f,.947f,.571f,0xffedcb,400),
                    (1.559f,1.664f,.899f,.39f,0xf6e2c5,400),
                    (1.636f,1.574f,.837f,.282f,0x266176,401));
                HarbourLens(new V(.279f,1.781f,1.638f),1.198f,1.227f,0x256079);
                HarbourLens(new V(1.735f,1.781f,1.638f),1.198f,1.227f,0x236e7e);

                // Two swept blades, rising again just above the sand at their tips.
                for(int s=-1;s<=1;s+=2){
                    HarbourSpindle(new V(0,.799f,0),x,y*s,18,
                        (.541f,1.12f,1.431f,.263f,0xe8d7b8,400),
                        (1.031f,1.014f,1.346f,.217f,0xf9e5be,400),
                        (1.527f,.811f,1.113f,.168f,0xfff7d9,400),
                        (2.181f,.414f,.789f,.119f,0xfff8e2,400),
                        (2.302f,.333f,.711f,.112f,0xf7a03a,402),
                        (2.543f,.127f,.538f,.092f,0xf4dfbb,400),
                        (2.654f,-.022f,.391f,.087f,0x2c525e,401),
                        (2.731f,-.139f,.178f,.057f,0x57d6dc,404));
                }
            }

            static void HarbourMast(){
                V x=V.right,y=V.up,z=V.forward,root=new V(-2.957f,0,-.739f);
                HarbourSpindle(root,x,-z,36,
                    (-.52f,0,.886f,.849f,0x957469,400),
                    (-.098f,0,.877f,.838f,0xbb9576,400),
                    (.062f,0,.763f,.722f,0xffe3bb,400),
                    (.105f,0,.564f,.532f,0x385563,401),
                    (.254f,0,.527f,.503f,0x43898e,403),
                    (.364f,0,.513f,.496f,0xf7ab46,402),
                    (.719f,0,.393f,.383f,0xffedce,400),
                    (1.816f,.061f,.255f,.262f,0xfff4d5,400),
                    (2.616f,.072f,.203f,.223f,0xf8e4c2,400),
                    (3.516f,.041f,.213f,.234f,0x315462,401),
                    (3.581f,.036f,.268f,.286f,0xe36836,402),
                    (4.119f,-.014f,.336f,.364f,0xffead1,400),
                    (4.386f,-.066f,.619f,.616f,0xf9e3b9,400),
                    (4.563f,-.067f,1.245f,1.24f,0x2b6770,401),
                    (4.649f,-.063f,1.601f,1.556f,0x58bbb7,403),
                    (4.672f,-.063f,1.684f,1.641f,0xb1fce7,404),
                    (4.746f,-.063f,1.831f,1.756f,0x294956,401),
                    (4.857f,-.063f,1.866f,1.791f,0xe5d6b3,400),
                    (5.166f,-.083f,1.622f,1.517f,0xfff6dd,400),
                    (5.414f,-.131f,1.086f,.969f,0xffffe5,400),
                    (5.549f,-.23f,.562f,.497f,0xffe9c3,400),
                    (5.616f,-.226f,.396f,.342f,0xe97042,402),
                    (5.816f,-.218f,.251f,.216f,0xfc993d,402),
                    (5.894f,-.213f,.109f,.097f,0x85e3d7,404));
                V tip=root+new V(-.211f,5.853f,0);
                Tube(tip,tip+y*1.286f,.041f,0x315563,401,10,.013f);
                Tube(tip+y*1.221f,tip+y*1.372f,.056f,0xe65f39,402,10,.046f,true);
                // A crescent of loose sounding rods in the shade of the canopy.
                for(int i=0;i<5;i++){
                    float a=.342f*i-.568f;
                    V anchor=root+new V(-.062f-1.58f*Mathf.Cos(a),4.673f,1.556f*Mathf.Sin(a));
                    V end=anchor-y*(.781f+i*.179f);
                    Tube(anchor,end,.016f,0x213b50,401,6);
                    Tube(end+y*(.359f+.149f*i),end,.062f,0xfdd29b,400,10,.039f,true);
                    Tube(end+y*.057f,end-y*.081f,.06f,i%2==0?0xe56b3b:0x5accc6,i%2==0?402:403,10,.049f,true);
                }
                V socket=new V(-1.72f,1.981f,0),port=root+new V(.174f,3.222f,.083f);
                Tube(port-x*.041f,port+x*.202f,.132f,0xffe5bb,400,12,.097f,true);
                Tube(socket-x*.134f,socket+x*.07f,.097f,0xf9993d,402,12,.071f,true);
                HarbourLine(socket-x*.093f,new V(-2.417f,1.969f,-.336f),port+x*.161f,.031f,0x203e50);
                V post=new V(-.567f,2.969f,.354f);
                Tube(post-y*.493f,post,.076f,0x264856,401,10,.036f,true);
                Tube(post-y*.104f,post+y*.083f,.067f,0xed7440,402,10,.041f,true);
                HarbourLine(post,new V(-1.622f,2.765f,.226f),root+new V(.151f,4.281f,.134f),.014f,0x30505a);
            }
        }
    }
}
