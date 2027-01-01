using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        static void Steelworks()=>RollingMill.Build();
        static void WorksVapour()=>RollingMill.Vapour();

        // All distances here are in the mill's own metres. The mill and its
        // steam share a foundation so they can be resited as a single unit.
        static class RollingMill {
            const int coal=0x293341, oxide=0x904735, beam=0x46505b, zinc=0x84929c,
                      plate=0x6a7274, sand=0xb1a28c, sill=0x39424a, dark=0x202936,
                      ochre=0xab6b34, brass=0xffb452, tube=0xd5e7df;
            static void StartMill(string label)=>Begin(label,130,-4.8f,395,-14);
            static void Slab(float x,float y,float z,float w,float h,float d,int c,int k=Works){
                PlainBox(new V(x,y,z),X*(.5f*w),Y*(.5f*h),Z*(.5f*d),c,k);
            }
            static void Beam(V a,V b,float w,int c=beam)=>Edge(a,b,w,c,Works);
            static void Pipe(V a,V b,float r,int c=plate)=>Tube(a,b,r,c,Works,10,-1,true);
            // The thin window and fascia details are fixed to the wall, with
            // front and return faces treated separately. No lit glass volume.
            static void Pane(V p,V axis,float w,float h,int c,int k=Works){
                V u=axis*(w*.5f),v=Y*(h*.5f);
                Quad(p-u-v,p-u+v,p+u+v,p+u-v,c,k);
            }
            static void Bulb(V p,bool white=false){
                Slab(p.x,p.y,p.z,1.16f,.77f,.7f,white?tube:brass,white?WhiteLight:GoldLight);
            }

            // Concrete frames with continuous clerestories, laid out by bay.
            // Only a few whole work areas are lit on the night shift.
            static void Wall(V start,V along,float length,float height,int bays,int levels,int colour,int seed){
                V outwards=V.Cross(Y,along);
                float pitch=length/bays,storey=height/levels;
                for(int j=0;j<levels;j++){
                    V floor=start+Y*(j*storey);
                    V strip=floor+Y*(storey*.59f)+outwards*.27f;
                    float glass=storey*.31f;
                    Pane(strip+along*(length*.5f),along,length,glass+.89f,dark);
                    Pane(floor+along*(length*.5f)+outwards*.18f,along,length,.92f,sill);
                    for(int i=0;i<bays;i++){
                        int id=i*31+seed*17+j*47;
                        V p=strip+along*((i+.5f)*pitch);
                        float tone=.74f+.049f*(id%8);
                        Pane(p-outwards*.13f-Y*(storey*.358f),along,pitch-.21f,storey*.297f,Tone(colour,tone));
                        bool lit=(j==levels-2&&i>=bays/3&&i<bays/3+3&&seed%2==0)||
                                 ((i/3+seed*3+j*2)%13==0&&j>0)||(id%53==3);
                        for(int pane=0;pane<3;pane++){
                            float w=(pitch-1.71f)/3;
                            bool on=lit&&(id+pane)%5==1;
                            bool hot=j<2&&seed!=2;
                            int k=on?(hot?GoldLight:WhiteLight):Works;
                            int tint=on?(hot?0xe8843c:id%3==1?0x95b6ba:0xc2dad5):Tone(beam,tone*.9f);
                            Pane(p+along*((pane-1)*w)+outwards*.16f,along,w-.38f,glass-.23f,tint,k);
                        }
                    }
                    Beam(floor+outwards*.66f+Y*.42f,floor+outwards*.66f+along*length+Y*.42f,.71f,coal);
                }
                for(int i=0;i<=bays;i++){
                    V a=start+along*(i*pitch)+outwards*.63f;
                    Beam(a,a+Y*height,i%4==0?1.45f:.74f,i%4==0?plate:sill);
                }
                V rim=start+Y*(height-.82f)+outwards*.74f;
                Beam(rim,rim+along*length,1.33f,colour==oxide?ochre:zinc);
            }
            static void Hall(float left,float right,float front,float depth,float baseY,float roof,int bays,int levels,int colour,int seed){
                float w=right-left,h=roof-baseY;
                Slab(left+w*.5f,baseY+h*.5f,front+depth*.5f,w,h,depth,colour);
                Slab(left+w*.5f,roof+.4f,front+depth*.5f,w+2.6f,.86f,depth+2.6f,coal);
                Wall(new V(left,baseY,front),X,w,h,bays,levels,colour,seed);
                Wall(new V(left,baseY,front+depth),-Z,depth,h,Max(1,RoundToInt(depth*bays/w)),levels,beam,seed+7);
            }
            // Long open trusses and conveyor inclines. Chords are continuous
            // and terminate inside the landing houses at the ends.
            static void Trestle(V a,V b,float h,int sections,bool covered){
                V hY=Y*h;
                V q=(a+b)*.5f;
                PlainBox(q,(b-a)*.5f,.53f*Y,3.1f*Z,coal,Works);
                PlainBox(q+hY,(b-a)*.5f,.33f*Y,3.12f*Z,plate,Works);
                if(covered)PlainBox(q+hY*.5f,(b-a)*.5f,hY*.5f,2.37f*Z,oxide,Works);
                for(int s=-1;s<=1;s+=2){
                    V p=a+Z*(s*2.88f);
                    V step=(b-a)/sections;
                    Beam(p+Y*1.4f,p+Y*1.4f+(b-a),.33f,ochre);
                    for(int j=0;j<sections;j++){
                        V foot=p+step*j;
                        Beam(foot,foot+hY,.53f,beam);
                        Beam(foot+hY*(j%2),foot+step+hY*(1-j%2),.58f,sill);
                        if(s<0&&j%4==1)Bulb(foot+hY*.86f-Z*.5f);
                    }
                }
            }
            static void Gantry(float x,float z,float bottom,float top,float span,int levels,bool stairs){
                float h=(top-bottom)/levels;
                V p=new V(x,bottom,z);
                for(int s=-1;s<=1;s+=2){
                    V corner=p+X*(span*.5f*s);
                    Beam(corner,corner+Y*(top-bottom),1.03f,sill);
                    Beam(corner+Z*4,corner+Z*4+Y*(top-bottom),.94f,sill);
                }
                for(int j=0;j<levels;j++){
                    V a=p+Y*(h*j)-X*(span*.5f),b=a+X*span;
                    Slab(x,a.y,z+2,span+1.69f,.86f,6.1f,j%3==0?oxide:beam);
                    Beam(a,a+Z*4+Y*h,.49f,plate);
                    if(stairs){
                        V low=j%2==0?a:b,high=(j%2==0?b:a)+Y*h;
                        Beam(low,high,1.07f,plate);
                        Beam(low+Y*1.61f,high+Y*1.61f,.34f,ochre);
                        for(int k=1;k<9;k++){
                            V point=V.Lerp(low,high,k/9f);
                            Slab(point.x,point.y+.45f,point.z+.67f,span*.13f,.38f,2,beam);
                            if(k%3==0)Beam(point,point+Y*1.6f,.27f,ochre);
                        }
                        if((j&1)==0)Bulb(low+Y*1.83f-Z*.63f,j%4==0);
                    }else{
                        Beam(a,b+Y*h,.6f,sill);
                        Beam(b,a+Y*h,.58f,sill);
                    }
                }
                Slab(x,top,z+2,span+1.9f,1.2f,6.42f,coal);
            }
            static void Gallery(float left,float right,float z,float floor,int bays){
                float span=right-left;
                Slab((left+right)*.5f,floor,z,span,1.09f,4.1f,sill);
                Slab((left+right)*.5f,floor+1.86f,z-1.83f,span,.32f,.42f,ochre);
                for(int i=0;i<=bays;i++){
                    V a=new V(left+i*span/bays,floor,z-1.86f);
                    Beam(a,a+Y*1.9f,.31f,oxide);
                    Beam(a,a+Z*3.6f-Y*3.6f,.71f,beam);
                    if(i%4==2||i%7==0)Bulb(a-Y*.76f);
                }
            }
            static void Chimney(V top,float baseY,float r,bool bands,bool beacon){
                V basePoint=new V(top.x,baseY,top.z);
                Tube(basePoint,top,r*1.37f,bands?zinc:beam,Works,12,r,true);
                if(bands)for(int i=0;i<3;i++){
                    V collar=top-Y*(.27f+i*7.65f);
                    Tube(collar-3.96f*Y,collar,r*1.17f,oxide,Works,12);
                }
                for(int j=0;j<3;j++){
                    V lip=top-Y*(.4f+j*(top.y-baseY)*.33f);
                    Tube(lip-Y*.68f,lip,r*(1.18f+j*.12f)+.21f,coal,Works,10,-1,true);
                }
                if(beacon){
                    Slab(top.x,top.y-.91f,top.z,r*2+3.1f,.63f,r*2+2,coal);
                    Slab(top.x-r-.88f,top.y+.17f,top.z-r-.28f,1.31f,1.54f,1.32f,0xff3c20,RedBeacon);
                }
            }
            static void Stacks(){
                // The tallest stacks are paired. Narrow bundles of off-gas
                // risers emerge both behind and in front of the monitor roof.
                Chimney(new V(53,132,31),76,3.06f,true,true);
                Chimney(new V(72,121,24),73,2.68f,true,true);
                Chimney(new V(-63,125,9),72,2.48f,true,true);
                Chimney(new V(-78,108,2),72,1.66f,false,false);
                Chimney(new V(-13,117,-6),57,1.41f,false,true);
                Chimney(new V(29,106,15),83,1.83f,false,false);
                for(int i=0;i<27;i++){
                    float x=-88+6.3f*i,top=91+i*23%19+5*Cos(i*2.9f);
                    bool near=i%4==2&&x> -58;
                    Chimney(new V(x,top,near?-9:34+(i%2)*8),near?52:69,i%3==0?1.1f:.72f,false,false);
                }
                Gantry(-55,-14,52,116,7.29f,8,false);
                Gantry(14,13,82,113,6.51f,5,false);
                Gantry(79,-3,51,102,8.16f,7,false);
                Gantry(-92,6,7,97,6.59f,10,false);
                Trestle(new V(-56,89,-12),new V(14,89,15),3.5f,12,false);
                Trestle(new V(15,94,15),new V(54,94,29),3.13f,7,false);
                for(int i=0;i<4;i++){
                    V foot=new V(70+i*4.11f,57.6f,-7);
                    V shoulder=foot+Y*(23.8f+i*1.73f);
                    Pipe(foot,shoulder,1.64f,sill);
                    Pipe(shoulder,shoulder+Y*17,1.27f,plate);
                    Pipe(shoulder,new V(103,57.7f,-11+i*2.68f),1.62f,beam);
                }
            }
            static void Ducts(){
                // A row of furnace intakes beneath the western staircase.
                for(int i=0;i<4;i++){
                    float x=-96.3f+i*8.91f;
                    V origin=new V(x,0,-23.72f);
                    Tube(origin,origin+Y*34,4.12f,i%2==0?oxide:beam,Works,14);
                    Tube(origin+Y*34,origin+Y*38,4.12f,sill,Works,12,2.27f,true);
                    for(int j=0;j<5;j++){
                        V lip=origin+Y*(5+j*6);
                        Tube(lip,lip+Y*.81f,4.29f,sill,Works,14,-1,true);
                    }
                    Pipe(origin+Y*37,origin+Y*49,1.94f);
                    Pipe(origin+Y*48,origin+Y*58+Z*18,1.93f);
                    Pipe(origin+Y*58+Z*18,origin+Y*58+Z*29,1.93f);
                }
                Trestle(new V(-101,26,-31),new V(-54,26,-31),4.08f,9,false);
                for(int i=0;i<3;i++){
                    float r=i==1?1.37f:.87f;
                    int c=i==0?oxide:i==1?zinc:plate;
                    V a=new V(-45+3.3f*i,0,-41.5f);
                    V turn=a+Y*(46.3f-i*3.01f);
                    V elbow=turn+X*3.9f+Y*3.9f;
                    Pipe(a,turn,r,c);
                    Pipe(turn,elbow,r,c);
                    V last=elbow+X*(28+i*6.67f);
                    Pipe(elbow,last,r,c);
                    Pipe(last,last+Z*16,r,c);
                    V b=new V(38+i*3.11f,0,-45.78f);
                    Pipe(b,b+Y*36,r,i==0?sand:sill);
                    Pipe(b+Y*36,b+Y*49+Z*13.2f,r,i==0?sand:sill);
                }
                for(int i=0;i<12;i++){
                    float x=-36+11.68f*i;
                    V foot=new V(x,13,-38.6f);
                    Beam(foot,foot+Y*14,1.05f,i%4==0?oxide:beam);
                    Beam(foot+Y*10.4f,foot+Y*14+Z*4,.88f,beam);
                }
                Pipe(new V(-45,26,-39),new V(93,26,-39),1.35f,sill);
                Pipe(new V(-45,23,-39),new V(93,23,-39),.88f,plate);
                Trestle(new V(-87,14,-50),new V(16,14,-50),3.72f,18,true);
                for(int i=0;i<7;i++)Gantry(-85+i*16.38f,-52,0,14,3.19f,2,false);
            }
            static void Outbuildings(){
                // Ore conveyor rising over the open stockyard to the east.
                Hall(112,153,-11,33,-.8f,23,6,3,plate,5);
                Hall(181,218,-8,29,-.7f,16,5,2,oxide,3);
                Slab(81,47,-37,13,16,12,oxide);
                Slab(81,55,-37,14,1.2f,13,coal);
                Gantry(158,-29,-1,28,5.55f,4,false);
                Gantry(116,-34,-1,43,5.62f,6,false);
                Trestle(new V(81,48,-37),new V(202,10,-26),4.78f,17,true);
                Slab(196,7,-17,18,16,23,plate);
                Slab(158,26,-27,9,6,9,oxide);
                Trestle(new V(152,10,5),new V(181,10,5),3.31f,5,false);
                for(int i=0;i<5;i++){
                    V p=new V(113+i*9.3f,0,-41.5f);
                    Tube(p,p+Y*13,4.11f,i==1?sand:zinc,Works,12);
                    Tube(p+Y*13,p+Y*15,4.11f,beam,Works,12,1.63f,true);
                    Pipe(p+Y*14,p+Y*18,.75f);
                }
                Pipe(new V(100,18,-41.5f),new V(151,18,-41.5f),.87f);
                // Lower electric arc hall. Thin raised monitor vents and
                // angled roofs are visible between the loading galleries.
                Hall(-57,67,-64,23,-.9f,11.8f,19,2,oxide,8);
                for(int i=0;i<9;i++){
                    float x=-57+i*13.77f;
                    V a=new V(x,12.4f,-64),b=a+X*13.65f+Y*3.56f;
                    PlainBox((a+b)*.5f+Z*11,(b-a)*.5f,Y*.39f,Z*11.62f,plate,Works);
                    Face(a,b,b-Y*3.56f,coal,Works);
                    Slab(b.x,14,b.z+11,.51f,3.52f,22,sill);
                    if(i==2||i==5||i==6){
                        Slab(x+6.9f,5,-65.01f,8.26f,8.7f,1.5f,coal);
                        Pane(new V(x+6.9f,4.38f,-65.93f),X,6.8f,7.74f,i==2?0x974627:dark,i==2?GoldLight:Works);
                        for(int j=0;j<3;j++)Bulb(new V(x+4.36f+j*2.49f,9.47f,-65.6f),i==5);
                    }
                }
                for(int i=0;i<3;i++){
                    // Separated silhouettes of the more distant coke works.
                    int x=226+35*i;
                    Slab(x,4.89f,43,34.8f,11.34f,37,beam);
                    Chimney(new V(x-5,46+i*10,41),10,1.8f,true,i==1);
                    for(int j=0;j<5;j++)
                        Pane(new V(x-13+j*6.11f,8.75f,24),X,3.36f,1.29f,j==i?tube:beam,j==i?WhiteLight:Works);
                }
                // A few isolated pools of light across the rail apron.
                for(int i=0;i<8;i++){
                    V a=new V(-83+i*39,0,-76+i%3*1.71f);
                    V mast=a+Y*(i%3==0?19:14);
                    Pipe(a,mast,.37f,sill);
                    Beam(mast-X*2,mast+X*2,.51f);
                    Bulb(mast-X*1.72f-Z*.58f,i%4==2);
                    Bulb(mast+X*1.72f-Z*.58f,i%4==2);
                }
            }
            public static void Build(){
                StartMill("PN Ironworks");
                // Three interlocking volumes step back towards the stacks.
                Hall(-90,84,1,47,-1.2f,76,19,8,beam,3);
                Hall(-48,57,11,27,76,85,12,1,plate,6);
                Hall(-60,102,-32,34,-1,51,19,6,oxide,2);
                Hall(-58,91,-21,22,51,57,18,1,plate,9);
                Hall(70,110,-42,22,-1,39,6,4,beam,1);
                Hall(-101,-66,-11,29,-1,28,5,3,sill,7);
                Gallery(-84,83,-1.49f,61.4f,21);
                Gallery(-62,72,-33.59f,35.4f,21);
                Gallery(-60,69,-33.72f,17.15f,21);
                Gallery(-56,101,-33.51f,50.1f,23);
                Gantry(-60,-39,0,57,9.81f,9,true);
                Gantry(24,-38,0,51,9.51f,8,true);
                Gantry(99,-48,0,39,8.24f,6,true);
                Gantry(-4,-42,0,55,5.26f,7,false);
                Trestle(new V(-59,53,-37),new V(24,47,-36),3.48f,13,false);
                Stacks();
                Ducts();
                Outbuildings();
                Finish(false);
            }

            // A broad irregular plume with a narrow mouth. UV.y follows the
            // flow along the curve rather than along the vertical world axis.
            static void Plume(V origin,float height,float width,float drift,int tint,byte density){
                const int steps=16;
                int start=pts.Count;
                var c=ColorFor(tint);
                c.a=density;
                for(int j=0;j<=steps;j++){
                    float t=(float)j/steps;
                    V p=origin+Y*(height*t)+X*(drift*t*t+Sin(9*t+origin.x)*t*2.6f);
                    float half=width*(.092f+t*(1.04f+.075f*Cos(21*t)));
                    for(int s=0;s<2;s++){
                        pts.Add(p+X*((s*2-1)*half));
                        normals.Add(-Z);
                        ids.Add(new Vector2(s,t));
                        paint.Add(c);
                    }
                    if(j==0)continue;
                    int i=start+(j-1)*2;
                    Tri(i,i+2,i+1);
                    Tri(i+1,i+2,i+3);
                }
            }
            public static void Vapour(){
                StartMill("PN Foundry vapour");
                // Back-to-front along the common line of sight.
                Plume(new V(256,55.5f,41),39,23,72,0x827c75,53);
                Plume(new V(53,131.5f,31),58,33,92,0x7a848a,87);
                Plume(new V(72,120.5f,24),44,25,82,0x737c82,52);
                Plume(new V(-63,124.5f,9),65,29,122,0x869097,76);
                Plume(new V(-13,116.5f,-6),36,18,67,0x878f96,58);
                Plume(new V(-96.3f,48,-23.72f),30,22,46,0xa28573,84);
                Plume(new V(122,17,-41.5f),46,28,61,0xb5b3a4,80);
                Plume(new V(-24,14,-56),25,18,51,0xd5b08c,91);
                Finish(false);
            }
        }
    }
}