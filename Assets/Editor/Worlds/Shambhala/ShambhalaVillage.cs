using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Shambhala {
            const int lime=600,painted=601,bark=602,masonry=603,stone=604,brass=605,copper=606,fascia=607,
                      windhorse=608,stringCord=609,art=610,flame=611,cloudrock=612,summit=613,spurs=614,
                      valley=615,forest=616,plaza=617,carving=618,pane=16,cloth=619,pine=620,
                      green=621,petal=622,grass=623,needles=624,brocade=625,distantFlag=626,foil=627,roof=628;
            const int milk=0xfff4dc, cinnabar=0xb53321, madder=0x842126, blue=0x145369, turquoise=0x13867c,
                      saffron=0xf3ab25, gold=0xffc443, charcoal=0x241d23, wine=0x4a1a1a, oak=0x754325;
            static readonly V X=V.right,Y=V.up,Z=V.forward,D=new V(0,-.072f,1),N=new V(0,1,.072f).normalized;
            public static bool Soft(int k)=>k>=pine&&k<=needles;
            static V Land(float x,float z,float y=0)=>new V(x,G(z)+y,z);
            static void Block(V p,float w,float h,float d,int c,int k=painted,float r=0){
                if(r>0)RoundBox(p,X*(w*.5f),Y*(h*.5f),Z*(d*.5f),Min(r,Min(w,Min(h,d))*.34f),c,k);
                else B(p.x,p.y,p.z,w,h,d,c,k);
            }
            static void Batter(V p,float w,float h,float d,float inset,int c,int k=lime){
                V a=X*w*.5f,b=Z*d*.5f,e=a-X*inset,f=b-Z*inset,t=p+Y*h;
                Quad(p-a+b,p+a+b,t+e+f,t-e+f,c,k);
                Quad(p+a-b,p-a-b,t-e-f,t+e-f,c,k);
                Quad(p+a+b,p+a-b,t+e-f,t+e+f,c,k);
                Quad(p-a-b,p-a+b,t-e+f,t-e-f,c,k);
                Quad(t-e+f,t+e+f,t+e-f,t-e-f,c,k,Y);
            }
            static void PointUV(V p,V n,int c,int k,float u,float v){
                Pt(p,n,c,k,v);
                ids[ids.Count-1]=new Vector2(k+.25f*u,v);
            }
            static void Panel(V p,V u,V v,int tile,int col=0xffffff){
                int k=art+30+tile,i=pts.Count;
                V n=V.Cross(u,v).normalized;
                PointUV(p-u-v,n,col,k,0,0);PointUV(p+u-v,n,col,k,1,0);
                PointUV(p+u+v,n,col,k,1,1);PointUV(p-u+v,n,col,k,0,1);
                Joint(i,i+1,i+2,i+3);
            }
            static void Slab(V p,float w,float d,float h,int c,int k=masonry){
                RoundBox(p,X*(w*.5f),Y*(h*.5f),D*(d*.5f),.014f,c,k);
            }
            public static void Build(){
                var save=mat;
                mat=Surface("Shambhala");
                try{
                    Street();
                    StartKerbs();
                    House(1,3.62f,4.13f,8.48f,2,true);
                    House(-1,3.75f,4.75f,7.2f,1);
                    House(-1,-6.48f,5.04f,8.41f,2);
                    House(1,-7.77f,4.99f,7.86f,1);
                    House(-1,14.5f,4.91f,8.34f,2);
                    House(1,12.73f,5.35f,7.62f,1);
                    House(-1,23.84f,6.13f,6.61f,1);
                    House(-1,34.86f,7.13f,8.91f,2);
                    House(1,34.17f,6.86f,7.81f,1);
                    PrayerGallery();
                    Assembly();
                    Forecourt();
                    Belfry();
                    Garden();
                    EndKerbs();
                    Strings();
                    Hinterland();
                    Ranges();
                    Choughs();
                }finally{mat=save;}
            }
            static void Street(){
                Begin("Shambhala - worn slate");
                Box(Land(0,19,-.114f),X*4.38f,Y*.094f,D*34,0x675443,masonry);
                Paving();
                for(int s=-1;s<=1;s+=2){
                    for(float z=-15;z<52;z+=.619f){
                        Slab(Land(s*3.22f,z,.044f),.24f,.608f,.17f,0x8b7962);
                        if(z<29){
                            Box(Land(s*4.23f,z,-.114f),X*1.2f,Y*.12f,D*.316f,0x454226,valley);
                        }else{
                            Slab(Land(s*5.48f,z,-.084f),4.41f,.611f,.149f,Tone(0xa78c74,R(.88f,1.12f)),stone);
                        }
                    }
                }
                foreach(var lid in new[]{new V(-.63f,.32f,5),new V(.76f,.279f,19),new V(-.4f,.314f,39)}){
                    V p=Land(lid.x,lid.z,.021f);
                    Tube(p-Y*.071f,p,lid.y,0x48382a,copper,36,-1,true);
                    for(int j=1;j<=3;j++)Loop(p+N*.003f,X*(lid.y*.289f*j),D*(lid.y*.289f*j),.007f,0x836646,32);
                    for(int j=0;j<12;j++){
                        V v=X*Sin(j*PI/6)+D*Cos(j*PI/6);
                        Tube(p+v*.057f,p+v*lid.y*.86f,.008f,0x82633c,copper,6);
                    }
                }
                // Inlaid stone lotus in the communal threshing court. Keep the shared cover exposed.
                V c0=Land(0,43.76f,.021f);
                for(int j=0;j<144;j++){
                    V Rad(float t)=>X*Cos(t*tau/144)+D*Sin(t*tau/144);
                    V a=Rad(j),b=Rad(j+1);
                    float r=.721f+.672f*Pow(Abs(Sin(j*PI/9)),.691f);
                    float v=.721f+.672f*Pow(Abs(Sin((j+1)*PI/9)),.691f);
                    void Stripe(float lo,float hi,int col)=>Quad(c0+a*lo,c0+b*lo,c0+b*hi,c0+a*hi,col,plaza,N);
                    Stripe(.153f,.64f,j%9<4?0xac5a39:0xb97641);
                    Stripe(.641f,.707f,0x364c4f);
                    Quad(c0+a*.711f,c0+b*.711f,c0+b*v,c0+a*r,j%9<5?0xb15b42:0x954532,plaza,N);
                    Stripe(1.44f,1.54f,0xf2d49b);
                    Stripe(1.544f,1.749f,j%6<3?0x47736c:0x536c6c);
                    Stripe(1.75f,1.879f,0xb78541);
                    Stripe(1.884f,1.978f,0x704232);
                }
                Finish();
            }
            static void Trim(V p,float length,float depth,bool close=true){
                Block(p,length,.412f,depth,madder,fascia);
                Block(p+Y*.205f,length+.17f,.091f,depth+.17f,0x48231c,bark);
                Block(p+Y*.288f,length+.24f,.081f,depth+.269f,0xb64b26,painted);
                Block(p+Y*.34f,length+.31f,.066f,depth+.35f,0x462920,bark);
                if(!close)return;
                int n=CeilToInt(length/.213f);
                for(int i=0;i<n;i++){
                    V a=p+X*(length*((i+.5f)/n-.5f))+Z*depth*.5f;
                    Block(a+Y*.078f,.112f,.101f,.147f,i%4==0?saffron:milk,painted);
                    if(i%5==1)Block(a-Y*.092f+Z*.021f,.073f,.072f,.052f,0xecdfb9,painted);
                }
            }
            static void Window(V p,float w,int dye,bool fine=true){
                float h=w*.93f;
                Block(p,w+.24f,h+.239f,.149f,charcoal,bark,.015f);
                Block(p+Z*.098f,w,h,.057f,Pick(0x506577,0x304352,0x60493f,0x344451),pane);
                for(int s=-1;s<=1;s+=2){
                    Block(p+X*s*(w*.5f+.036f)+Z*.13f,.087f,h+.164f,.143f,dye,painted);
                    Block(p+X*s*(w*.5f-.032f)+Z*.137f,.018f,h,.05f,saffron);
                    Block(p+Y*s*(h*.5f+.063f)+Z*.138f,w+.161f,.122f,.143f,dye);
                }
                for(int j=-1;j<=1;j++){
                    Block(p+X*j*w*.25f+Z*.139f,j==0?.061f:.03f,h,.054f,0x352021,bark);
                    Block(p+Y*j*h*.25f+Z*.14f,w,.032f,.044f,oak,bark);
                }
                V e=p+Y*(h*.5f+.166f);
                Block(e+Z*.13f,w+.44f,.109f,.353f,0x492118,bark);
                Block(e+Y*.096f+Z*.21f,w+.517f,.098f,.52f,dye,painted);
                Block(e+Y*.155f+Z*.24f,w+.566f,.038f,.588f,0x362425,bark);
                if(fine)for(int i=-4;i<=4;i++){
                    V v=e+X*i*(w+.319f)/9+Z*.351f;
                    Block(v,.089f,.092f,.135f,i%2==0?turquoise:saffron);
                    Block(v+Z*.069f,.052f,.055f,.014f,milk);
                }
            }
            static void House(int side,float z,float face,float width,int floors,bool home=false){
                Lot("Shambhala - courtyard "+side+" "+RoundToInt(z),side,z,face);
                float h=floors*2.72f+.34f;
                int trim=home?cinnabar:Pick(0x97291a,0x6b231a,blue);
                int white=Pick(0xfff2d7,0xfff8df,0xeee0c6,0xfff0d5);
                Mass(group.TransformPoint(At(0,h*.5f,-3)),X*width*.5f,Y*h*.5f,Z*3,lime);
                Batter(At(0,-.73f,-3),width+.43f,1.21f,6.43f,.134f,0x998677,masonry);
                Batter(At(0,.379f,-3),width+.196f,h-.358f,6.196f,.119f,white);
                Trim(At(0,h+.03f,-3),width+.223f,6.36f);
                for(int j=0;j<floors;j++){
                    for(int i=-1;i<=1;i++){
                        if(j==0&&i==0)continue;
                        V p=At(i*width*.329f,1.69f+2.66f*j,.124f-j*.051f);
                        Window(p,Min(width*.199f,1.5f),trim);
                        if(j==0&&i>0)BoxGarden(p-Y*.927f+Z*.27f);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    V v=At(s*width*.5f,h+.51f,-.09f);
                    Block(v,.37f,.736f,.392f,white,lime);
                    Block(v+Y*.372f,.426f,.102f,.446f,madder);
                    Tube(v+Y*.429f,v+Y*1.463f,.028f,oak,bark,7);
                    Tube(v+Y*1.412f,v+Y*1.594f,.066f,gold,brass,9,.016f,true);
                    for(int j=0;j<3;j++)Block(At(s*width*.5f,2.19f,-1.773f-j*1.164f),.235f,.348f,.207f,charcoal,bark);
                    for(int i=0;i<3;i++)Block(At(s*(width*.5f-.24f),.68f+.239f*i,.082f),.376f,.219f,.057f,Tone(white,.733f),masonry);
                }
                Block(At(-width*.316f,h+.681f,-4.271f),.69f,1.21f,.745f,white,lime);
                Block(At(-width*.316f,h+1.312f,-4.271f),.861f,.168f,.924f,wine);
                Portal(home,trim);
                Finish();
            }
            static void Portal(bool home,int dye){
                Block(At(0,1.342f,.105f),2.12f,2.46f,.199f,charcoal,bark);
                for(int i=0;i<3;i++)Block(At(0,.066f+i*.092f,.875f-i*.268f),2.125f-.156f*i,.135f,.35f,0xa9947d,masonry,.021f);
                for(int j=-1;j<=1;j+=2){
                    V q=At(.413f*j,1.34f,.237f);
                    for(int k=-2;k<=2;k++){
                        V a=q+X*.162f*k;
                        Block(a,.16f,2.161f,.085f,Tone(home?0x9f2a1a:dye,.932f+.073f*Sin(k*2.31f+.5f*j)),painted,.006f);
                    }
                    for(int k=0;k<4;k++){
                        V rail=q+Y*(k*.538f-.807f)+Z*.059f;
                        Block(rail,.815f,.081f,.059f,0x59291a,bark,.009f);
                        for(int m=-1;m<=1;m++){
                            V b=rail+X*m*.297f+Z*.025f;
                            Tube(b,b+Z*.013f,.031f,0x70402c,bronze,12,.029f,true);
                            Ovoid(b+Z*.013f,At(.021f,.021f,.014f),0xc18642,brass,10,6);
                        }
                    }
                    V plate=q-X*j*.237f+Z*.039f;
                    Tube(plate,plate+Z*.023f,.154f,0x724020,bronze,32,.147f,true);
                    Tube(plate+Z*.022f,plate+Z*.038f,.119f,0xd19549,brass,24,.097f,true);
                    for(int m=0;m<12;m++){
                        V a=plate+Z*.024f+.129f*(X*Sin(m*PI/6)+Y*Cos(m*PI/6));
                        Ovoid(a,At(.009f,.009f,.008f),agedGold,brass,8,4);
                    }
                    Tube(plate+Z*.034f,plate+Z*.105f,.037f,0x794623,bronze,16,.029f,true);
                    Ovoid(plate+Z*.098f,At(.046f,.044f,.036f),0xb87a33,brass,18,10);
                    Loop(plate+Z*.105f-Y*.108f,X*.082f,Y*.12f,.016f,0x442c18,32);
                    Block(At(.991f*j,1.34f,.31f),.182f,2.57f,.309f,oak,bark,.013f);
                    for(int m=0;m<4;m++)Block(At(.991f*j,2.31f+.079f*m,.323f),.217f+.093f*m,.089f,.36f+.094f*m,m==2?saffron:m==0?turquoise:cinnabar);
                    for(int m=0;m<6;m++)Panel(At(.991f*j,.613f+m*.286f,.467f),X*.071f,Y*.077f,10);
                }
                Block(At(0,2.693f,.41f),2.692f,.244f,.421f,dye);
                for(int j=0;j<8;j++)Panel(At((j-3.5f)*.308f,2.699f,.627f),X*.117f,Y*.119f,j);
                Block(At(0,2.854f,.423f),2.988f,.111f,.744f,wine,bark);
                Block(At(0,2.924f,.465f),3.15f,.063f,.828f,saffron);
                if(home){
                    V plaque=At(-1.248f,1.986f,.348f);
                    Block(plaque-Z*.115f,.557f,.682f,.28f,wine,bark,.022f);
                    Block(plaque+Z*.041f,.566f,.666f,.073f,gold,brass,.014f);
                    Block(plaque+Z*.081f,.522f,.627f,.054f,blue,painted,.016f);
                    Block(plaque+Z*.112f,.46f,.506f,.021f,0x74301e,bark);
                    Number14(plaque.x+.006f,plaque.y-.006f,.481f,.32f,wine,bark);
                    Number14(plaque.x,plaque.y,.492f,.301f,0xffdf8e,foil);
                    for(int j=-1;j<=1;j+=2)Panel(plaque+Y*j*.239f+Z*.134f,X*.061f,Y*.058f,10);
                    Pendant(At(1.12f,2.83f,.76f),.65f);
                }
            }
        }
    }
}
