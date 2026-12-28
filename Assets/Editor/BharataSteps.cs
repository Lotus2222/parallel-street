using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Bharata {
        static void TempleTank(){
            const float water=BharataTank.Level;
            const float centre=63.34f;
            Begin("BA Granite ghats");
            // All courses meet at the same outside rectangle. Each successive
            // ring narrows the opening, descending from the street to the tank.
            for(int i=0;i<10;i++){
                float half=18.68f-i*.462f,depth=11.34f-i*.462f;
                float y=G(52)+.015f-i*.224f;
                for(int s=-1;s<=1;s+=2){
                    int c=Tone(i%3==0?ocher:0xd4b38b,1-i*.028f);
                    int count=CeilToInt(half/1.2f);
                    for(int j=0;j<count;j++){
                        V p=new V(((j+.5f)*2f/count-1)*half,y-.129f,centre+s*(depth-.231f));
                        Block(p,2*half/count-.006f,.258f,.472f,Shade(c),granite,.014f);
                    }
                    count=CeilToInt(depth/1.14f);
                    for(int j=0;j<count;j++){
                        V p=new V((half-.231f)*s,y-.129f,centre+((j+.5f)*2f/count-1)*(depth-.462f));
                        Block(p,.473f,.258f,2*(depth-.462f)/count-.005f,Shade(c),granite,.014f);
                    }
                }
            }
            Block(new V(0,water-1,centre),40,1.2f,24,0x285752,granite);
            Block(new V(0,courtY-.55f,76.177f),62,1.283f,3.01f,0xbc9067,stoneTile);
            for(int s=-1;s<=1;s+=2){
                Block(new V(29*s,courtY-.6f,centre),20.64f,1.359f,23.41f,0xb98755,stoneTile);
                Block(new V(55*s,courtY-3.83f,81),50,7.44f,63,0x73723a,soil);
                Block(new V(11.076f*s,G(52)-.716f,50.46f),16.19f,1.393f,3.11f,0xd5b584,stoneTile);
                // A low lip at the shared stopping plane. Leave the pool clearly visible.
                Block(new V(1.508f*s,G(52)+.076f,52.073f),3.018f,.255f,.32f,sand,granite,.025f);
                for(int j=0;j<6;j++)Column(new V(21.36f*s,courtY,54.318f+j*3.51f),4.4f,.341f,sand,1);
                Block(new V(21.36f*s,courtY+4.52f,63.34f),4.32f,.455f,21.94f,caramel);
                Course(new V(21.36f*s,courtY+4.73f,63.34f),4.942f,.58f,22.557f,.436f,honey);
                for(int i=0;i<5;i++)Rooflet(new V(21.36f*s,courtY+5.266f,54.56f+4.24f*i),3.51f,1.313f,2.59f,false);
                for(int i=0;i<5;i++){
                    V a=new V((3.32f+i*3.52f)*s,G(52),52.19f);
                    Block(a+Y*.122f,.793f,.34f,.817f,caramel);
                    ShrineLamp(a+Y*.291f,i==0?1.034f:.775f);
                }
            }
            Finish();
            Begin("BA Mirror of the sanctuary",0,water,centre);
            Quad(-X*15.43f-Z*8.02f,-X*15.43f+Z*8.02f,X*15.43f+Z*8.02f,X*15.43f-Z*8.02f,0x3a9185,pond,Y);
            group.gameObject.AddComponent<BharataTank>();
            Finish(false);
            Begin("BA Lotus beds",0,water,centre);
            void Pad(V p,float r){
                int c=Pick(0x588239,0x617e39,0x799f49,0x468251);
                float phase=R(0,circle);
                float up=R(.02f,.17f);
                for(int k=0;k<13;k++){
                    V Q(int i)=>p+Rad(phase+i*.4527f)*r+Y*r*(up+.044f*Sin(i*2.66f));
                    Face(p,Q(k+1),Q(k),Shade(c,.04f),frond);
                    if(k%2==0)Face(p+Y*.003f,Q(k)+Y*.004f,Q(k)+Rad(k*.4527f+phase+PI*.5f)*.009f+Y*.003f,0x91a451,frond);
                }
            }
            for(int j=0;j<27;j++){
                float x=R(-13.57f,13.57f),z=R(-6.33f,6.4f);
                if(j<5){x=-5.624f+2.612f*j;z=-6.89f;}
                if(Abs(x)<2.26f&&z> -4)continue;
                V p=new V(x,.014f,z);
                for(int k=0;k<13;k++){
                    V a=p+Rad(k*2.395f)*Sqrt(k)*.361f+Y*R(.002f,.036f);
                    Pad(a,R(.165f,.388f));
                    if(k%4!=0)continue;
                    V b=a+Y*R(.199f,.517f)+X*R(-.15f,.15f);
                    Tube(a-Y*.113f,b,.012f,0x637a32,frond,6);
                    Blossom(b,R(.134f,.242f),Pick(0xffb2ae,0xff96a8,0xffdece,0xe97b88));
                }
            }
            Finish();
        }
    }
}
