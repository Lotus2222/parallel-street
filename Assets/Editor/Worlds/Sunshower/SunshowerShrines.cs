using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Sunshower {
            static void Fences(){
                Begin("Sunshower - garden walls and bamboo");
                for(int side=-1;side<=1;side+=2){
                    for(int j=0;j<39;j++){
                        float z=-12.8f+1.31f*j;
                        bool opening=false;
                        foreach(float gate in side>0?new[]{-8.6f,3.36f,14.1f,24.7f,33.4f}:new[]{-6.6f,6.8f,21.4f,32.1f})
                            if(Abs(z-gate)<1.66f)opening=true;
                        if(opening||z>31&&side==1)continue;
                        bool bamboo=(j+(side+1)*2)%11<5;
                        float x=(side>0&&z<9&&z>0?3.52f:3.86f)*side;
                        for(int k=0;k<(bamboo?2:4);k++)for(int t=0;t<2;t++){
                            var p=Ground(x,z+(t-.5f)*.65f+(k%2)*.14f,k*.23f+.07f);
                            Block(p,.492f+R(0,.102f),.222f,.639f, Tone(ash,R(.57f,1.06f)),rock);
                            if(k==(bamboo?1:3))Block(p+Y*.118f,.57f,.057f,.64f,0x637731,moss);
                        }
                        if(!bamboo)continue;
                        V basePoint=Ground(x,z,.32f);
                        for(int i=-6;i<=6;i++){
                            V a=basePoint+D*(i*.1f);
                            float l=R(.83f,.917f);
                            Tube(a,a+Y*l,.046f,Tone(0xb79b57,R(.73f,1f)),bambooCane,12,.041f,true);
                            Tube(a+Y*l,a+Y*(l+.002f),.031f,0x3c3021,bronze,12,-1,true);
                            float node=.52f+.056f*Sin(i*8.8f+j);
                            Tube(a+Y*node,a+Y*(node+.018f),.047f,0x99824b,bambooCane,12,.046f);
                            Tube(a+Y*(node+.018f),a+Y*(node+.027f),.046f,0x503a19,bambooCane,12,.044f);
                        }
                        for(int i=0;i<2;i++){
                            V p=basePoint-X*(side*.055f)+Y*(.29f+i*.43f);
                            Tube(p-D*.66f,p+D*.66f,.048f,0x846c34,straw);
                            for(int k=-1;k<=1;k++)for(int l=-1;l<=1;l+=2){
                                V a=p+D*(k*.409f)-X*(side*.046f),e=Y*.075f+D*(.05f*l);
                                for(int h=-1;h<=1;h++)Tube(a-e+D*(h*.012f),a+e+D*(h*.012f),.0063f,dark,straw,5);
                                if(l==1)Tube(a-X*side*.014f-Y*.021f,a-X*side*.014f+Y*.021f,.019f,0x523426,straw,7,-1,true);
                            }
                        }
                    }
                }
                Close();
            }
            static void Rope(V a,V b,float sag,float size,int count){
                V C(float t)=>V.Lerp(a,b,t)-Y*(sag*4*t*(1-t));
                V along=(b-a).normalized,right=V.Cross(along,Y);
                for(int i=0;i<3;i++){
                    V S(float t){
                        float s=(i/3f+t*(b-a).magnitude/(4*size))*tau;
                        return C(t)+(Y*Cos(s)+right*Sin(s))*size*.49f;
                    }
                    int n=CeilToInt((b-a).magnitude/size*2.3f);
                    for(int j=0;j<n;j++)Tube(S(j/(float)n),S((j+1f)/n),size*.535f,Tone(0xc8a96a,.81f+i*.089f),straw,5);
                }
                for(int i=0;i<count;i++){
                    V p=C((i+.5f)/count);
                    float scale=Min(size*2,.12f);
                    if(i%2==0){
                        for(int j=0;j<15;j++){
                            V d=Polar(j*2.4f);
                            Tube(p+d*scale*.14f,p+scale*(d*R(.23f,.5f)-Y*R(2.4f,3.33f)),scale*.062f,0xd3b168,straw,4);
                        }
                    }else for(int j=0;j<5;j++){
                        V q=p+scale*(along*(j%2==0?.67f:-.67f)-Y*.68f+right*R(-.32f,.27f)),h=along*scale*.44f;
                        Quad(p-h,p+h,q+h,q-h,j%2==0?0xfffae9:0xe1e5d7,silk);p=q;
                    }
                }
            }
            static void Torii(V p,float scale){
                V T(float x,float y)=>p+(X*x+Y*y)*scale;
                for(int i=-1;i<=1;i+=2){
                    V a=T(i*2.68f,0),b=T(i*2.48f,4.75f);
                    Tube(a-Y*scale*.19f,b,.237f*scale,vermilion,red,24,.199f*scale,true);
                    Tube(a-Y*.26f*scale,a+Y*.24f*scale,.353f*scale,0x635f53,rock,12,.328f*scale,true);
                    Tube(a+Y*.213f*scale,V.Lerp(a,b,.183f),.258f*scale,ink,bronze,18,.246f*scale,true);
                    foreach(float t in new[]{.18f,.76f,.951f})Tube(V.Lerp(a,b,t),V.Lerp(a,b,t+.017f),.247f*scale,0x30271e,bronze,18,-1,true);
                    Block(T(i*2.49f,4.5f),.57f*scale,.152f*scale,.575f*scale,dark,timber);
                }
                Block(T(0,3.756f),6.69f*scale,.236f*scale,.186f*scale,0xc4290d,red);
                Block(T(0,4.193f),.43f*scale,.749f*scale,.161f*scale,vermilion,red);
                for(int i=-12;i<12;i++){
                    V A(int j)=>T(j*.327f,4.72f+.315f*Pow(Abs(j/12f),3.6f));
                    V a=A(i),b=A(i+1);
                    Span(a,b,.29f*scale,.381f*scale,vermilion,red);
                    Span(a+Y*.199f*scale,b+Y*.199f*scale,.184f*scale,.564f*scale,ink,kawara);
                    Span(a+Y*.307f*scale,b+Y*.307f*scale,.053f*scale,.613f*scale,0x38443e,kawara);
                }
                for(int i=-1;i<=1;i+=2){
                    Block(T(0,4.144f)+Z*(i*.16f*scale),.539f*scale,.79f*scale,.086f*scale,0xb68745,bronze);
                    Block(T(0,4.144f)+Z*(i*.207f*scale),.472f*scale,.72f*scale,.033f*scale,0x162728,bronze);
                    V sun=T(0,4.197f)+Z*i*.23f*scale;
                    Tube(sun,sun+Z*i*.02f*scale,.118f*scale,0xecba5e,crest,36,-1,true);
                    Loop(sun,X*.166f*scale,Y*.166f*scale,.008f*scale,0xdea151);
                    for(int j=-1;j<=1;j+=2){
                        V key=T(j*2.155f,3.922f)+Z*(i*.018f*scale);
                        Block(key,.268f*scale,.093f*scale,.253f*scale,0xae3013,red);
                        for(int k=0;k<3;k++){
                            V pt=T(j*(2.99f+k*.108f),3.756f)+Z*(i*.103f*scale);
                            Tube(pt,pt+Z*(i*.016f*scale),.028f*scale,0xd28d36,crest,10,-1,true);
                        }
                    }
                }
                Rope(T(-2.57f,3.584f),T(2.57f,3.584f),.397f*scale,.071f*scale,11);
            }
            static void Lantern(V p,float scale){
                void Ring(float h,float a,float b,float w,int col=ash,int kind=rock,int n=8)=>
                    Tube(p+Y*(h*scale),p+Y*((h+w)*scale),a*scale,col,kind,n,b*scale,true);
                Ring(-.12f,.333f,.306f,.31f);
                Ring(.19f,.312f,.137f,.151f);
                Ring(.34f,.115f,.13f,.491f);
                foreach(float h in new[]{.351f,.398f,.715f,.753f})Ring(h,.149f,.152f,.03f,0x64685b,rock,16);
                Ring(.788f,.173f,.348f,.129f);
                Ring(.915f,.344f,.329f,.061f,0x788945,moss);
                Ring(.976f,.245f,.222f,.38f,0x534f41);
                for(int side=-1;side<=1;side+=2){
                    V a=p+Y*1.17f*scale;
                    Tube(a,a+Z*(side*.235f*scale),.122f*scale,0xffac45,lamp,24,-1,true);
                    Loop(a+Z*(side*.238f*scale),X*.13f*scale,Y*.13f*scale,.014f*scale,0x464532,16);
                    for(int j=-1;j<=1;j++){
                        V bar=a+X*j*.059f*scale+Z*side*.24f*scale;
                        Edge(bar-Y*.112f*scale,bar+Y*.112f*scale,.011f*scale,0x302f25,bronze);
                    }
                    Block(a+X*side*.217f*scale,.025f*scale,.201f*scale,.124f*scale,0xffc372,lamp);
                }
                Ring(1.35f,.409f,.426f,.066f);
                Ring(1.415f,.424f,.166f,.166f,0x72833b,moss);
                Ring(1.58f,.168f,.09f,.091f);
                Ring(1.67f,.094f,.114f,.089f);
                Ring(1.759f,.114f,.014f,.151f,0x72724c);
            }
            // Paired stone foxes guard the side shrine. A vermilion bib is
            // tied under each muzzle, and the two raised tails face outward.
            static void Kitsune(V origin,int side){
                V A(float x,float y,float z)=>origin+X*(side*x)+Y*y+Z*z;
                int stoneColor=0xa29e88;
                void Carve(V a,V b,float r,float end,int c=0xa29e88)=>Tube(a,b,r,c,granite,18,end,true);
                Block(A(0,.114f,0),.584f,.477f,.707f,0x747567,rock);
                Block(A(0,.397f,0),.65f,.105f,.773f,0x828771,rock);
                Block(A(0,.458f,0),.643f,.046f,.745f,0x607034,moss);
                Carve(A(0,.486f,-.066f),A(0,.731f,-.048f),.18f,.192f);
                Carve(A(0,.717f,-.068f),A(0,1.049f,.063f),.19f,.117f);
                Carve(A(0,.978f,.046f),A(0,1.192f,.079f),.127f,.104f);
                for(int s=-1;s<=1;s+=2){
                    Carve(A(.124f*s,.516f,-.08f),A(.124f*s,.726f,-.044f),.086f,.062f);
                    Carve(A(.078f*s,.927f,.086f),A(.074f*s,.497f,.169f),.066f,.034f);
                    for(int j=-1;j<=1;j++)Carve(A(s*.076f+j*.026f,.491f,.204f),A(s*.076f+j*.026f,.544f,.182f),.02f,.017f,stoneColor);
                }
                FoxHead(origin,side);
                Tube(A(0,1.028f,.059f),A(0,1.106f,.082f),.151f,vermilion,red,13,.134f,true);
                for(int j=0;j<24;j++){
                    V Fold(int u,float t){
                        float x=u/12f-1;
                        return A(x*(.124f+.023f*t),1.094f-(.236f-x*x*.056f)*t,.235f+.034f*t-.078f*x*x+.012f*Cos(x*13f));
                    }
                    Quad(Fold(j,0),Fold(j+1,0),Fold(j+1,1),Fold(j,1),0xd33111,foxCloth);
                    Tube(Fold(j,.96f),Fold(j+1,.96f),.004f,0xe7a74f,crest,4);
                }
                Tassel(A(0,1.092f,.25f),.12f);
                Carve(A(.05f,.557f,-.127f),A(.219f,.711f,-.219f),.067f,.099f);
                Carve(A(.219f,.71f,-.219f),A(.256f,.951f,-.221f),.099f,.108f);
                Carve(A(.256f,.951f,-.221f),A(.217f,1.191f,-.211f),.109f,.021f);
            }
            static void Shrine(float x,float z,float y,float angle,int steps,float s){
                Begin("Sunshower - shrine "+steps,x,y,z,angle);
                for(int i=0;i<steps;i++){
                    V v=At(0,.155f*i,(steps-i)*.378f+.46f)*s;
                    Block(v,2.94f*s,.224f*s,.411f*s,ash,rock);
                    for(int a=-1;a<=1;a+=2)Block(v+X*a*1.249f*s+Y*.104f*s,(.386f+.076f*Sin(i*7))*s,.029f*s,.34f*s,0x586d35,moss);
                }
                V p=Y*(steps*.155f*s);
                Block(p-Z*1.26f*s-Y*.56f*s,4.05f*s,1.27f*s,4.16f*s,ash,rock);
                Block(p-Z*1.35f*s+Y*.21f*s,4.39f*s,.26f*s,4.58f*s,dark);
                Block(p-Z*1.55f*s+Y*1.61f*s,3.689f*s,2.67f*s,2.88f*s,0x92321b,red);
                Block(p+Y*1.49f*s,2.139f*s,2.121f*s,.32f*s,0x301e18);
                for(int j=-5;j<=5;j++)Block(p+Y*1.5f*s+X*j*.188f*s+Z*.17f*s,.051f*s,2.18f*s,.044f*s,kiri);
                for(int j=-1;j<=1;j+=2){
                    V a=p+X*j*1.641f*s+Z*.526f*s;
                    Tube(a,a+Y*3.1f*s,.114f*s,vermilion,red,16);
                    Tube(a,a+Y*.66f*s,.133f*s,ink,bronze,14);
                    Block(a+Y*2.872f*s,.48f*s,.273f*s,.62f*s,vermilion,red);
                    Block(a+Y*2.684f*s,.29f*s,.105f*s,.43f*s,0xeab764,bronze);
                    if(steps==9)Kitsune(At(j*1.216f,0,2.696f),j);
                    else Lantern(a+Z*steps*.33f*s-Y*.155f*steps*s,.767f*s);
                }
                Block(p+Y*3.05f*s+Z*.45f*s,4.68f*s,.316f*s,.347f*s,vermilion,red);
                V middle=p+Y*2.781f*s+Z*.57f*s;
                Rope(middle-X*1.61f*s,middle+X*1.61f*s,.254f*s,.046f*s,7);
                Offerings(p,s);
                Roof(p+Y*3.38f*s-Z*1.267f*s,2.8f*s,2.99f*s,1.19f*s,s,s<1.1f,0x32413f);
                for(int j=-1;j<=1;j+=2)Block(p+X*j*1.812f*s+Y*3.904f*s-Z*1.267f*s,.173f*s,1.42f*s,2.39f*s,dark);
                Close();
            }
            static void Sacred(){
                Begin("Sunshower - two thresholds");
                Torii(Ground(0,15.72f),1);
                Torii(Ground(0,42.27f),.943f);
                foreach(float z in new[]{-11.5f,11.74f,18.2f,29.64f,38.7f,46.82f,50.86f}){
                    for(int s=-1;s<=1;s+=2)Lantern(Ground(s*2.795f,z),z<30?.846f:1.057f);
                }
                for(int j=-5;j<=5;j++)Block(Ground(j*.684f,52,.042f),.673f,.268f,.439f,ash,rock);
                Gully(0,-15,-.14f,12,.23f,5,0x556433,moss);
                Close();
                Shrine(6.37f,33.4f,G(33.4f),-90,9,.731f);
                Shrine(0,-19.49f,G(-14),0,13,1);
            }
        }
    }
}
