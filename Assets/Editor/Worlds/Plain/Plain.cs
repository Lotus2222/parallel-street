using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Plain {
        static readonly V X=V.right,Y=V.up,Z=V.forward;
        const int Mason=980,Brick=981,Steel=982,Wood=983,Glass=984,Leaf=985,Grass=986,Asphalt=987,
            GoldLight=988,WhiteLight=989,RedBeacon=990,Icon=991,Works=992,Ink=993,Tile=994,Water=996;
        public static bool Detail(int k)=>k==Leaf||k==Grass||k==997||k>=1000;
        static V GroundAt(float x,float z,float dy=0)=>new V(x,G(z)+dy,z);
        static void Quarters(){
            Begin("PN Verges");
            V along=new V(0,-.072f,1);
            for(int s=-1;s<=1;s+=2){
                for(int n=0;n<66;n++){
                    float z=-13.5f+n;
                    float w=z<29?9.13f:z<40?5.2f:3.42f;
                    float lift=z<29?.08f:.051f;
                    PlainBox(GroundAt(s*(w+2.357f)*.5f,z,lift-.104f),X*((w-2.357f)*.5f),Y*.104f,along*.4996f,
                        Tone(0x948f82,.937f+.066f*Sin(27*n)),Mason);
                    PlainBox(GroundAt(s*2.407f,z,lift-.027f),X*.052f,Y*.039f,along*.495f,0xb3afa1,Mason);
                }
                // A concrete channel cuts across the cropland beneath the parapets.
                foreach(var span in new[]{new Vector2(-15,41),new Vector2(47,56)}){
                    float a=span.x,b=span.y;
                    Quad(GroundAt(3.4f*s,a,-.06f),GroundAt(490*s,a,-.06f),GroundAt(490*s,b,-.06f),GroundAt(3.4f*s,b,-.06f),0x4a5635,Grass,Y);
                }
                Quad(GroundAt(0,52,-.06f),GroundAt(3.42f*s,52,-.06f),GroundAt(3.42f*s,56,-.06f),GroundAt(0,56,-.06f),0x5f6344,Grass,Y);
                for(int i=0;i<98;i++){
                    float x=(3.42f+5*i)*s;
                    foreach(float z in new[]{41f,47f}){
                        float v=z==41?1:-1;
                        V a=GroundAt(x,z,-.06f),u=X*(5*s),b=new V(x,-5.16f,z+v*.85f);
                        Quad(a,a+u,b+u,b,0x817f6e,Mason);
                        B(x+2.5f*s,a.y+.04f,z,4.98f,.144f,.32f,0x888579,Mason);
                    }
                }
                B(s*3.213f,G(44)-1.42f,44,.39f,2.43f,6.39f,0x655e50,Mason);
                PlainBox(GroundAt(s*3.19f,44,-.164f),X*.284f,Y*.243f,along*3.35f,0x948e81,Mason);
                for(int i=0;i<31;i++){
                    float x=s*R(4.7f,23),z=i%2==0?40.82f:47.18f;
                    for(int j=0;j<26;j++){
                        V b=GroundAt(x+R(-.42f,.42f),z+R(-.14f,.14f),-.086f),d=X*.026f;
                        Face(b-d,b+Y*R(.24f,.76f)+X*R(-.23f,.23f)+Z*R(-.12f,.12f),b+d,Pick(0x818944,0x536e37,0x777741),Leaf);
                    }
                }
            }
            Quad(new V(-493.42f,-4.52f,41),new V(-493.42f,-4.52f,47),new V(493.42f,-4.52f,47),new V(493.42f,-4.52f,41),0x244651,Water,Y);
            Finish(false);
        }
        static void Crossing(){
            Begin("PN Sluice bridge");
            // The road terminates at the same invisible limit as the other
            // streets. A closed steel safety rail marks the canal inspection deck.
            void Rail(V a,V b,int n){
                for(int i=0;i<=n;i++){
                    V p=V.Lerp(a,b,i/(float)n);
                    PlainBox(p+Y*.092f,X*.121f,Y*.149f,Z*.121f,0x9b9987,Mason);
                    PlainBox(p+Y*.642f,X*.056f,Y*.473f,Z*.055f,0x879a91,Steel);
                    PlainBox(p+Y*.95f,X*.057f,Y*.072f,Z*.056f,0x89271c,Steel);
                    if(i==n)continue;
                    V end=V.Lerp(a,b,(i+1f)/n);
                    for(int j=1;j<=5;j++){
                        V q=V.Lerp(p,end,j/6f);
                        Tube(q+Y*.28f,q+Y*.831f,.018f,0x77867a,Steel,6);
                    }
                    Edge(p+Y*.288f,end+Y*.288f,.067f,0x727f7b,Steel);
                    Edge(p+Y*.821f,end+Y*.821f,.052f,0x8a998e,Steel);
                    Tube(p+Y*1.084f,end+Y*1.084f,.052f,0xb2b8a7,Steel,10,-1,true);
                }
            }
            for(int s=-1;s<=1;s+=2){
                V a=GroundAt(3.205f*s,39.78f),b=GroundAt(3.205f*s,51.88f);
                Rail(a,b,8);
                for(int j=0;j<2;j++){
                    V p=V.Lerp(a,b,j);
                    PlainBox(p+Y*.544f,X*.166f,Y*.641f,Z*.171f,0x989989,Mason);
                    PlainBox(p+Y*1.216f,X*.183f,Y*.053f,Z*.187f,0xc3bca7,Mason);
                }
                // Flared wing walls and square traffic reflectors.
                V c=GroundAt(3.84f*s,37.32f);
                Edge(c+Y*.325f,a+Y*.325f,.58f,0x938c78,Mason,.34f);
                for(int j=0;j<3;j++){
                    V p=V.Lerp(c,a,(j+.5f)/3)-X*s*.181f;
                    Edge(p+Y*.12f,p+Y*.51f,.074f,0xc3b179,Steel);
                }
            }
            Rail(GroundAt(-3.205f,51.888f),GroundAt(3.205f,51.888f),6);
            Finish();
        }
        static void Standards(){
            Begin("PN Sodium lamps");
            void Lamp(float x,float z){
                V a=GroundAt(x,z),u=-Sign(x)*X;
                Tube(a-Y*.09f,a+Y*5.64f,.101f,0x626e6f,Steel,12,.054f,true);
                Tube(a,a+Y*.48f,.139f,0x394744,Steel,10,.124f,true);
                for(int i=0;i<3;i++)Tube(a+Y*(.6f+.28f*i),a+Y*(.743f+.28f*i),.103f,0xbe9137,Steel,10);
                V b=a+Y*5.31f,c=a+Y*5.88f+u*1.06f,d=c+u*.49f;
                Tube(b,c,.045f,0x667270,Steel);
                Tube(b-Y*.5f,c-u*.29f-Y*.155f,.024f,0x69746d,Steel);
                Tube(c,d,.043f,0x566665,Steel);
                PlainBox(d,X*.35f,Y*.073f,Z*.161f,0x676c68,Steel);
                PlainBox(d-Y*.083f,X*.333f,Y*.026f,Z*.156f,0xa38a57,Steel);
                PlainBox(d-Y*.143f,X*.306f,Y*.043f,Z*.125f,0xffdda2,z==31.3f?Steel:GoldLight);
                PlainBox(a+Y*1.53f+u*.085f,X*.056f,Y*.147f,Z*.09f,0x797267,Steel);
            }
            Lamp(-3.32f,-4.21f);Lamp(3.31f,9.4f);Lamp(-3.42f,16.5f);Lamp(3.31f,31.3f);Lamp(-4.86f,33.64f);
            Finish();
        }
        static void Weathering(){
            // Old paper wraps, scraped enamel and weeds growing out of the joints.
            var saved=Random.state;
            Random.InitState(13052);
            Begin("PN Worn edges");
            void Notice(float x,float z,float h){
                V origin=GroundAt(x,z,h);
                float start=x>0?PI*.82f:-.92f;
                V Wrap(float a,float b,float r)=>origin+Y*b+(Cos(start+a)*X+Sin(start+a)*Z)*r;
                for(int j=0;j<9;j++){
                    float a=j*.26f, b=a+.262f;
                    float low=R(-.164f,-.109f);
                    Quad(Wrap(a,low,.111f),Wrap(a,.172f,.109f),Wrap(b,.172f,.109f),Wrap(b,low-.021f,.111f),0xb1a485,Mason);
                    if(j==8||j==0)continue;
                    for(int i=0;i<6;i++){
                        if(i>1&&R()<.29f)continue;
                        float y=.131f-i*.036f;
                        int col=i==0?0x6a3729:0x514e40;
                        Quad(Wrap(a,y,.114f),Wrap(a,y+.009f,.114f),Wrap(b,y+.009f,.114f),Wrap(b,y,.114f),col,Ink);
                    }
                }
            }
            Notice(-3.32f,-4.21f,1.16f);Notice(3.31f,9.4f,1.24f);Notice(-3.42f,16.5f,1.19f);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<98;i++){
                    float z=R(-12.5f,50.76f),x=s*R(2.44f,2.49f);
                    float h=R(.036f,.185f);
                    if(i%4==0){x=s*R(2.72f,2.98f);z=Floor(z);h*=1.46f;}
                    if(z>2&&z<6&&s>0)continue;
                    for(int j=0;j<11;j++){
                        V b=GroundAt(x+R(-.03f,.03f),z+R(-.046f,.046f),z>29?.049f:.078f);
                        V v=new V(R(-.078f,.078f),h*R(.43f,1.18f),R(-.1f,.1f));
                        V mid=b+v*.56f+Y*.029f,w=(X*R(-1,1)+Z*R(-1,1))*.013f;
                        int c=Pick(0x5b6137,0x778353,0x8e8554,0x444b2d);
                        Quad(b-w,b+w,mid+w,mid-w,c,Grass);Face(mid-w,b+v,mid+w,c,Grass);
                    }
                }
            }
            Finish(false);
            Random.state=saved;
        }
        static void OrchardEdge(){
            Begin("PN Edge of town");
            Poplar(GroundAt(-3.83f,-9.8f),8.1f);
            Poplar(GroundAt(4.53f,11.3f),6.6f);
            Poplar(GroundAt(-6.8f,28.4f),6.75f);
            Poplar(GroundAt(11.42f,31.02f),7.34f);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<8;i++){
                    float z=R(30,39.5f),x=s*R(11,31);
                    Poplar(GroundAt(x,z,-.13f),R(4,8));
                }
            }
            Finish(false);
        }
        public static void Build(){
            var keep=mat;
            try{
                mat=Surface("Plain");
                Random.InitState(130023);
                Quarters();
                Trio.StartKerbs();
                try{Town();}finally{outlinePixels=null;}
                Standards();
                Trio.EndKerbs();
                BackStreet();Crossing();Conveyor();Weathering();
                OrchardEdge();Poplars();Fields();
                Effigies();Steelworks();
                Outskirts();
                BakePools(parent,mat);
                mat=Surface("PlainMist");WorksVapour();
            }finally{mat=keep;}
        }
    }
}