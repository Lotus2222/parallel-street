using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static float Bend(float x)=>SignalTrolley.Road(x);

    static void LowerCourt(Transform root){
        Folder("25   Below the cinema",root);
        Random.InitState(417237);
        Begin("Linden lane");
        const float y=courtLevel;
        for(int i=-118;i<109;i++){
            V Rim(float x,float advance,float h)=>new V(x,y+h,Bend(x)+advance);
            void Band(float a,float b,float h1,float h2,int c,int kind){
                Quad(Rim(i,a,h1),Rim(i,b,h2),Rim(i+1,b,h2),Rim(i+1,a,h1),c,kind);
            }
            // Join the slope to the verge with a convex toe. Vary the
            // profile according to the width of the verge at this bend.
            for(int j=0;j<9;j++){
                V Foot(float x,float t){
                    float z=Mathf.Lerp(bankEnd,Bend(x)-3.67f,t);
                    float h=BankHeight(x,bankEnd)-y;
                    float roll=(.42f*Mathf.Sin(.36f*x)+.18f*Mathf.Sin(.87f*x))*t*(1-t)*4;
                    return new V(x,y+h*(1-t)*(1-t)+roll,z);
                }
                Quad(Foot(i,j/9f),Foot(i,(j+1)/9f),Foot(i+1,(j+1)/9f),Foot(i+1,j/9f),0x677b47,turf);
            }
            Band(-3.67f,-2.66f,0,.12f,0x6a764d,turf);
            Band(-2.66f,-2.46f,.12f,.12f,0xb4a699,flagstone);
            Band(-2.46f,-2.46f,.12f,0,0x645e63,retainingStone);
            Band(-2.46f,2.46f,0,0,0x6d6973,laneSurface);
            Band(2.46f,2.46f,0,.164f,0x746861,retainingStone);
            Band(2.46f,2.71f,.164f,.164f,0xbcaca2,flagstone);
            Band(2.71f,4.79f,.131f,.131f,0x9d9190,flagstone);
            Band(4.79f,4.79f,.131f,0,0x665859,retainingStone);
            Quad(Rim(i,4.4f,0),new V(i,y,92),new V(i+1,y,92),Rim(i+1,4.4f,0),0x617451,turf);
            // Bring the paving to the back of the curving footway, then
            // splay it to the two corners of the straight cinema stair.
            if(i>=14 && i<29){
                V End(float x){
                    float u=21.5f+(x-21.5f)*1.274f;
                    return new V(u,y+.103f,91.08f-.1228f*(u-21.58f));
                }
                Quad(Rim(i,4.72f,.104f),End(i),End(i+1),Rim(i+1,4.72f,.104f),0xa29591,flagstone);
            }
            if(i==-30||i==-11||i==9||i==31){
                var p=Rim(i,2.191f,.018f);
                B(p.x,p.y,p.z,.687f,.029f,.284f,0x3c3a40,retainingStone);
                for(int j=-3;j<=3;j++)B(p.x+j*.097f,p.y+.024f,p.z,.032f,.026f,.291f,0x89817a,retainingStone);
            }
        }
        foreach(float x in new[]{-23.56f,1.86f,22.57f}){
            var p=new V(x,y+.013f,Bend(x)-.574f);
            Tube(p,p+V.up*.017f,.401f,0x4c4750,retainingStone,22,-1,true);
            Tube(p+V.up*.017f,p+V.up*.029f,.316f,0x655f65,retainingStone,22,-1,true);
        }
        Finish();
        Begin("Quiet paths");
        // Extend the gardens beyond the first row so there is no visible
        // horizon through the side gaps between blocks.
        B(0,y-.271f,141.5f,268,.542f,99,0x617451,turf);
        void Path(float width,float level,params Vector2[] nodes){
            for(int i=0;i<nodes.Length-1;i++){
                V a=new V(nodes[i].x,y+level,nodes[i].y);
                V b=new V(nodes[i+1].x,y+level,nodes[i+1].y);
                V side=V.Cross(V.up,b-a).normalized*width*.5f;
                V off=(b-a).normalized*.06f;
                Quad(a-side-off,b-side+off,b+side+off,a+side-off,0xae9c88,flagstone);
                if(i>0)Tube(a-V.up*.09f,a-V.up*.009f,width*.5f,0xae9c88,flagstone,14,-1,true);
            }
        }
        Path(2.42f,.072f,new Vector2(-37,83),new Vector2(-30,91.6f),new Vector2(-19,98),
             new Vector2(-9,98.7f),new Vector2(-1.72f,96.365f));
        Path(1.92f,.044f,new Vector2(-9.93f,122.8f),new Vector2(-11,112),new Vector2(-9,98.7f),new Vector2(-4,82.94f));
        Path(1.57f,.029f,new Vector2(-30.38f,124.4f),new Vector2(-30,110.9f),new Vector2(-19,98));
        Path(1.84f,.053f,new Vector2(1.5f,132),new Vector2(-1.87f,105),new Vector2(2.2f,95));
        Path(1.66f,.046f,new Vector2(38.38f,90.21f),new Vector2(49.8f,86.6f),new Vector2(64,85));
        Path(1.74f,.032f,new Vector2(-40.3f,91.1f),new Vector2(-41.43f,83.54f));
        Path(1.26f,.036f,new Vector2(-17.74f,104.27f),new Vector2(-15.22f,98.04f));
        // A quiet sand circle, with enamel mushroom shade and an empty bench.
        V pit=new V(-18.3f,y,107.64f);
        Tube(pit,pit+V.up*.067f,4.89f,0xb89670,retainingStone,28,-1,true);
        Tube(pit,pit+V.up*.341f,2.34f,0xa46346,retainingStone,20,-1,true);
        Tube(pit+V.up*.341f,pit+V.up*.354f,2.092f,0xceb084,retainingStone,20,-1,true);
        Tube(pit,pit+V.up*2.91f,.113f,0x746968,metal,8);
        Tube(pit+V.up*2.61f,pit+V.up*3.82f,2.013f,0xc75233,retainingStone,12,.085f,true);
        Tube(pit+V.up*2.52f,pit+V.up*2.61f,2.032f,0xffc071,lighted,12,-1,true);
        Bench(-19.53f,y+.066f,111.68f);
        Bench(-15.42f,y,96.38f);
        Finish();
        CourtPlanting();
        CourtLantern(0,-33,1);
        CourtLantern(1,-14,-1);
        CourtLantern(2,6,1);
        CourtLantern(3,30,-1);
        CourtLantern(4,47,1);
        CourtLantern(5,-9,0,102.8f);
        CourtLantern(6,-27,0,115.9f);
        LastTrolley(root);
    }

    static void CourtPlanting(){
        Begin("Lindens and poplars");
        // Long silhouettes at the ends of the slabs, open crowns near the paths.
        void Plant(float x,float z,float height,bool tall=false){
            V p=new V(x,courtLevel,z);
            int leafColor=tall?Pick(0x66824a,0x577048,0x727d4c):Pick(0x777c41,0x52724f,0x717d3d,0x4b7152);
            float radius=height*(tall?.154f:.389f);
            int bark=Pick(0x615352,0x584842,0x716157);
            var fork=p+new V(R(-.28f,.28f),height*.31f,R(-.2f,.2f));
            Tube(p-V.up*.074f,fork,height*.028f,bark,metal,7,height*.018f);
            Tube(fork,p+V.up*height*.9f,height*.019f,bark,metal,7,.046f);
            // Soft ambient shade survives at the limit of the shadow cascades.
            int n=pts.Count;
            Pt(p+V.up*.022f,V.up,0x26393a,turf);
            for(int j=0;j<=15;j++){
                float a=j*2*Mathf.PI/15;
                Pt(p+V.up*.013f+new V(Mathf.Cos(a),0,Mathf.Sin(a))*radius*1.45f,V.up,0x617451,turf);
                if(j>0)Tri(n,n+j+1,n+j);
            }
            for(int i=0;i<10;i++){
                float a=x+i*2.4f;
                V dir=new V(Mathf.Sin(a),0,Mathf.Cos(a));
                float k=i/9f;
                var centre=p+V.up*height*(tall?.338f+.566f*k:.546f+.311f*k)
                     +dir*radius*(1-k*.71f)*R(.39f,.84f);
                Tube(fork,centre,.076f,bark,metal,5,.018f);
                var r=new V(radius*.72f,height*(tall?.166f:.208f),radius*.72f)*R(.76f,1.21f);
                int c=Tone(leafColor,R(.83f,1.13f)*(.84f+.22f*k));
                // A folded mass inside the leaf sprays keeps the trees full
                // even when individual leaves become subpixel.
                V e=centre+V.right*r.x*.52f;
                for(int j=1;j<=7;j++){
                    float b=j*2*Mathf.PI/7;
                    V next=centre+V.Scale(r,new V(Mathf.Cos(b),R(-.26f,.26f),Mathf.Sin(b)))*R(.46f,.61f);
                    Face(e,centre+V.up*r.y*.64f,next,Tone(c,R(.87f,1.03f)),leaf);
                    Face(e,next,centre-V.up*r.y*.61f,Tone(c,.78f),leaf);e=next;
                }
                Bush(centre,r,c,Mathf.Abs(x)<52?64:29,2.68f);
            }
        }
        Plant(-29,97.4f,8.7f,true); Plant(-26.5f,100.6f,10.69f,true);
        Plant(-24.36f,90.57f,5.44f); Plant(-17.9f,85.1f,3.55f);
        Plant(-8.95f,89.92f,3.47f); Plant(-3.2f,101.53f,8.92f,true);
        Plant(-3.86f,105,7.41f,true); Plant(-6,114.7f,6.4f);
        Plant(-23.52f,116.7f,6.94f); Plant(-19.2f,117.36f,4.97f);
        Plant(1.42f,87.17f,4.83f);
        Plant(47.13f,90.67f,6.31f,true);
        Plant(50.8f,92.21f,7.72f,true); Plant(52.75f,92.57f,6.28f,true);
        for(int s=-1;s<=1;s+=2)for(int i=0;i<17;i++){
            float x=s*R(s==1?56:40,85);
            Plant(x,Bend(x)+R(6.92f,16.78f),R(4.92f,9.12f),i%3==0);
        }
        for(int j=0;j<11;j++){
            float x=-65+j*11.83f+R(-3.2f,3.2f);
            if(Mathf.Abs(x)<11)continue;
            Plant(x,Bend(x)-3.94f,R(3.28f,5.09f));
        }
        for(int i=0;i<98;i++){
            float x=R(-50,58);
            float z=Bend(x)+(i<58?R(-5.43f,-3.76f):R(5.42f,6.18f));
            if((x>13 && x<30 && i>=58)||Mathf.Abs(x+6.4f)<4.83f)continue;
            Bush(new V(x,courtLevel+.37f,z),new V(1.03f,.618f,.77f),
                Pick(0x66743e,0x648049,0x6c6743,0x406449),32,2.06f);
        }
        for(int i=0;i<7;i++)Plant(-70-i*2.41f,112+R(-3,4),R(4.89f,8.62f),i<2);
        for(int j=0;j<14;j++){
            float x=R(3.9f,10.51f);
            Bush(new V(x,courtLevel+.29f,92.5f-.111f*x),new V(.92f,.522f,.811f),
                Pick(0x5e6f46,0x6c7737,0x465747),39,1.97f);
        }
        Finish();
    }
    static void CourtLantern(int id,float x,int side,float yardZ=0){
        float z=side==0?yardZ:Bend(x)+side*2.88f;
        float height=side==0?3.63f:4.83f;
        var foot=new V(x,courtLevel,z);
        var bulb=foot+new V(0,height,-side*1.34f);
        Begin("Lower lamp-"+id);
        Tube(foot,foot+V.up*height,.108f,0x544a52,metal,9,.063f);
        Tube(foot,foot+V.up*.478f,.169f,0x837574,retainingStone,8,.14f,true);
        if(side!=0){
            Tube(foot+V.up*(height-.466f),bulb+V.up*.169f,.059f,0x695958,metal,7);
            Tube(bulb,bulb+V.up*.186f,.369f,0x615555,metal,12,.167f,true);
            Tube(bulb-V.up*.148f,bulb,.244f,0xffbb61,luminous,12,.335f,true);
        }else{
            Tube(bulb-V.up*.24f,bulb+V.up*.259f,.204f,0xffbb65,luminous,10,.317f,true);
            Tube(bulb+V.up*.259f,bulb+V.up*.362f,.387f,0x584853,metal,10,.085f,true);
        }
        Finish();
        var old=mat;mat=Surface("Afterglow");
        Begin("Garden light-"+id,bulb.x,bulb.y-.079f,bulb.z);
        Picture(5.56f,5.56f,0xff9240);Finish(false);mat=old;
    }
}
