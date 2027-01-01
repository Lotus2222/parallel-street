using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        static void Outskirts(){
            var seed=Random.state;
            Random.InitState(13444);
            try {
                // The low workers' flats have a different rhythm on each side
                // of the hotel. The gap beyond the farm track remains open.
                Estate(1,-72,193,8,6,-16);
                Estate(2,-101,215,11,5,13);
                Estate(3,4,203,7,5,-7);
                Estate(4,-2,239,11,6,10);
                Estate(5,36,284,7,4,-28);
                Estate(6,-94,261,10,7,-8);
                for(int s=-1;s<=1;s+=2)CanalReach(s);
            }finally{Random.state=seed;}
        }

        static void Estate(int index,float x,float z,int count,int floors,float yaw){
            Begin("PN Workers flats "+index,x,-4.69f,z,yaw);
            const float pitch=3.43f,storey=2.96f;
            float width=pitch*count+1.48f,h=floors*storey+.53f;
            const int reveal=0x23272a,trim=0x747678;
            int stone=Pick(0x878071,0x888276,0x787b7c,0xa29885);
            B(0,h*.5f,0,width,h,11,stone,972);
            B(0,h,0,width+.7f,.27f,11.58f,0x545457,Mason);
            B(0,h+.28f,0,width+.11f,.39f,11.06f,stone,Mason);
            B(0,.66f,-5.55f,width+.12f,1.41f,.23f,0x585454,Brick);
            for(int i=0;i<count;i++){
                float u=(i-(count-1)*.5f)*pitch;
                bool bay=i%4==0||i%4==3;
                float front=bay?-6.54f:-5.5f;
                if(bay)B(u,h*.50f,-5.98f,3.3f,h,1.12f,Tone(stone,.84f),972);
                if(i%4==1){
                    B(u+.85f,h+.96f,-.68f,4.42f,2.34f,5.74f,stone,Mason);
                    B(u+.85f,h+2.14f,-.68f,4.68f,.17f,6.01f,0x5a5959,Steel);
                    Tube(new V(u,h,-.4f),new V(u,h+R(3.8f,6.1f),-.4f),.073f,trim,Steel,5);
                    B(u+.75f,1.21f,-5.62f,2.12f,2.51f,.27f,reveal,Steel);
                    B(u+.75f,2.6f,-6.01f,2.68f,.175f,1.21f,0xa59983,Mason);
                }
                for(int j=0;j<floors;j++){
                    if(j==0&&i%4==1)continue;
                    float y=1.89f+j*storey,w=bay?2.98f:1.79f;
                    int glass=Pick(0x171d21,0x30353c,0x282c30,0x13191f,0x242d36);
                    B(u,y,front-.049f,w,1.69f,.12f,glass,Glass);
                    B(u,y-.886f,front-.114f,w+.18f,.123f,.35f,trim,Mason);
                    B(u,y+.826f,front-.057f,w+.15f,.104f,.23f,reveal,Steel);
                    B(u,y+.42f,front-.11f,w,.078f,.071f,trim,Steel);
                    B(u,y,front-.13f,.085f,1.66f,.07f,trim,Steel);
                    if(!bay)continue;
                    B(u,y-.94f,front-.15f,3.34f,.54f,.23f,Tone(stone,.77f),Mason);
                    foreach(int s in new[]{-1,1})B(u+s*.76f,y,front-.122f,.082f,1.6f,.06f,trim,Steel);
                    if(R()<.42f)B(u+.93f,y-1.25f,front-.25f,.79f,.52f,.45f,0xa59e8e,Steel);
                }
            }
            for(int s=-1;s<=1;s+=2){
                B(0,h*.5f,s*5.52f,.113f,h,.18f,trim,Steel);
                for(int j=0;j<floors;j++)for(int i=0;i<2;i++)
                    B(s*(width*.5f+.03f),j*storey+1.8f,2.57f-i*5.23f,.096f,1.51f,1.17f,reveal,Glass);
            }
            B(0,.94f,-11.01f,width+4,1.88f,.35f,0x675650,Brick);
            B(0,1.92f,-11.01f,width+4.15f,.128f,.53f,trim,Mason);
            var line=new Shelterbelt(new V(x,0,z));
            for(int i=0;i<count;i++){
                V p=new V(R(-width*.59f,width*.59f),0,R(-16,-11.6f));
                if(R()<.67f)line.Tree(p,R(4.6f,9.3f),0);
                line.Bush(p,R(1.4f,2.54f));
            }
            Finish(false);
        }

        static void CanalReach(int s){
            Begin("PN Outfall "+s);
            float x=s*(s==1?62:50);
            const int stone=0x87857c,cap=0xb2ada1,iron=0x4a5150;
            // Dark soffit, flared aprons and an arch with an actual passage.
            // Continue the bed right under the far field crossing.
            float face=x-s*2.56f;
            B(x,-2.543f,44,5.12f,.426f,10.12f,stone,Mason);
            B(x,-2.302f,44,5.31f,.153f,10.6f,cap,Mason);
            B(x+s*2.4f,-3.95f,44,.5f,2.47f,6,0x0c1216,Mason);
            for(int j=0;j<24;j++){
                V Ring(float a,float radius)=>new V(face,-4.31f+1.47f*Sin(a)*radius,44+2.24f*Cos(a)*radius);
                float l=PI*j/24,r=PI*(j+1)/24;
                V a=Ring(l,1),b=Ring(r,1);
                V L=new V(face,-2.552f,a.z),H=new V(face,-2.552f,b.z);
                Quad(a,b,H,L,stone,Mason);
                Quad(a,b,b+X*s*5.12f,a+X*s*5.12f,0x343734,Mason);
                V d=-X*s*.043f;
                Quad(a+d,b+d,Ring(r,1.124f)+d,Ring(l,1.124f)+d,Tone(cap,R(.67f,.99f)),Mason);
            }
            for(int t=-1;t<=1;t+=2){
                B(x,-3.82f,44+t*3.16f,5.13f,2.48f,1.84f,stone,Mason);
                B(x,-1.997f,44+t*4.71f,5.35f,.59f,.49f,cap,Mason);
                V a=new V(face,-3.89f,44+t*2.58f),b=a-X*s*2.65f+Z*t*1.54f;
                Edge(a,b,2.55f,stone,Mason,.46f);
                Edge(a+Y*1.3f,b+Y*1.3f,.13f,cap,Mason,.58f);
                for(int i=0;i<9;i++){
                    V post=new V(face+.19f*s,-2.28f,39.28f+i*1.18f);
                    PlainBox(post+Y*.43f,X*.115f,Y*.574f,Z*.098f,cap,Mason);
                    if(i>0)Edge(post+Y*.88f,post+Y*.88f-Z*1.18f,.096f,cap,Mason);
                }
                face+=s*t*-5.12f;
            }
            var grove=new Shelterbelt(new V(x,-3,44));
            for(int i=0;i<28;i++){
                float z=i*1.92f+16;
                V p=GroundAt(x+s*R(4,11),z,-.1f);
                if(z>56)p.y=-4.67f;
                if(z<40||z>48)grove.Tree(p,R(5.3f,11.4f),0);
                if(i%5==0){
                    V u=GroundAt(x,z,-.06f);
                    Tube(u,u+Y*6.41f,.125f,stone,Mason,7,.069f);
                    Edge(u+Y*5.94f-X*.86f,u+Y*5.94f+X*.86f,.092f,iron,Steel);
                    if(i>0)for(int j=-1;j<=1;j++)PnCable(u+Y*6+X*j*.72f,GroundAt(x,z-9.6f,5.94f)+X*j*.72f,.37f,.015f);
                }
            }
            // Field roads ramp down to the local grade, avoiding a floating deck.
            foreach(int t in new[]{-1,1}){
                float z=44+t*5.3f;
                Quad(new V(x-2.6f,-2.23f,z),new V(x+2.6f,-2.23f,z),
                    GroundAt(x+2.6f,z+t*6.2f),GroundAt(x-2.6f,z+t*6.2f),0x666459,Mason);
                for(int i=0;i<21;i++){
                    V p=GroundAt(s*R(15,49),44+t*R(3.4f,5.65f),-.095f);
                    grove.Bush(p,R(.36f,1.24f));
                }
                for(int i=0;i<10;i++){
                    V p=GroundAt(x+s*R(18,98),44+t*R(9,39),-.11f);
                    if(p.z>56)p.y=-4.72f;
                    float h=R(3.6f,7.24f);
                    PlainBox(p+Y*(h*.5f),X*5,Y*(h*.5f+.32f),Z*3.8f,0x594e46,Brick);
                    PlainBox(p+Y*(h+.44f),X*5.32f,Y*.16f,Z*4.12f,iron,Mason);
                    grove.Tree(p-X*s*6,R(5,10),0);
                }
            }
            Finish(false);
        }
    }
}