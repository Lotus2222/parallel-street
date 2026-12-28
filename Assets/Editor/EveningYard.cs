using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void EveningYard(Transform root){
        Folder("22   Courtyard and play",root);
        Begin("Small gardens");
        GardenFence(-1,-4.24f,4.21f,2.67f,0);
        GardenFence(-1,6.48f,15.66f,2.76f,1);
        GardenFence(1,1.11f,4.97f,2.82f,2);
        GardenFence(1,10.28f,13.17f,2.76f,0);
        GardenFence(1,16.094f,18.78f,2.76f,0);
        GardenFence(-1,23.12f,28.65f,2.84f,2);
        GardenFence(1,27.6f,36.22f,2.92f,1);
        GardenFence(-1,36.38f,43.93f,3.11f,1);
        GardenFence(1,40.42f,48.61f,3.26f,2);
        for(int j=0;j<2;j++){
            int s=j==0?1:-1;
            float z=s==1?14.99f:7.98f,back=s==1?11.185f:13.96f;
            B(back*s,G(z)+.75f,z,1.17f,4.89f,17.24f,0x8f8587,clay);
            for(int i=0;i<4;i++){
                float a=z-5.38f+3.2f*i;
                B((back-.629f)*s,G(a)+1,a,.23f,2.251f,2.93f,i==0?0x6f6365:0x555d6a,worn);
                B((back-.769f)*s,G(a)+1,a,.044f,2.24f,.036f,0x322d32);
                B((back-.818f)*s,G(a)+1.07f,a-.153f,.11f,.206f,.044f,0xa09584,metal);
                B((back-.818f)*s,G(a)+1.426f,a-.66f,.071f,.395f,.682f,0x44444c);
                for(int m=0;m<4;m++)B((back-.858f)*s,G(a)+1.277f+.095f*m,a-.66f,.068f,.036f,.712f,0x8b8e90);
            }
            B((back-.075f)*s,G(z)+3.22f,z,1.61f,.15f,17.58f,0x514b50);
        }
        for(int j=0;j<3;j++){
            float x=j==0?-3.21f:j==1?3.12f:-3.42f;
            float z=j==0?12.63f:j==1?16.7f:42.74f;
            Bush(P(x,z,.45f),new V(.39f,.57f,.825f),0x54643d,189,1.15f);
        }
        // Chalk left on the road. The lines wear off next to the drain.
        for(int j=0;j<7;j++){
            float z=8.34f+.458f*j;
            int places=j==2||j==4?2:1;
            for(int q=0;q<places;q++){
                float x=-1.24f+(q-(places-1)*.5f)*.435f+.027f*Mathf.Sin(j);
                int tone=j%3==1?0xae989b:0xbdbbb1;
                for(int s=-1;s<=1;s+=2){
                    if(j!=5||s==1)
                        Edge(P(x+s*.216f,z,.022f),P(x+s*.219f,z+.443f,.021f),.019f,tone,0,.004f);
                    Edge(P(x-.222f,z,.022f),P(x+.221f,z+.014f,.021f),.005f,tone,0,.014f);
                }
            }
        }
        Finish();
        YardBench(1,-1,3.26f,3.14f);
        YardBench(2,1,3.12f,9.034f);
        YardBench(3,-1,3.27f,33.55f);
        YardBench(4,1,4.17f,49.78f);
        Swing();
        for(int i=0;i<4;i++){
            int s=i==0||i==2?-1:1;
            float start=i==0?2.81f:i==1?12.82f:i==2?39.81f:40.19f;
            WhiteBark(i,s*(i==0?6.48f:i==1?4.54f:4.93f),start,i==0?6.68f:i==1?7.9f:6.61f);
        }
        Tree(70,6.41f,18.328f,7.66f,-.53f,0x667141);
        Tree(71,-4.97f,45.11f,6.08f,.196f,0x777944);
        Tree(72,5.87f,50.14f,4.96f,.52f,0x525d36);
        Tree(73,-4.83f,-6.17f,5.93f,.96f,0x576a35);
        Planters(71,-1,2.52f,27.54f,2);
        Planters(72,1,2.61f,41.16f,3);
        PlaySurface();
        Folder("23   First lamps",root);
        YardLamp(1,1,10.65f,1.95f,3.95f);
        YardLamp(2,-1,35.19f,1.68f,2.361f);
        YardLamp(3,1,46.58f,2.17f,1.068f);
        Begin("Short service drops");
        Wire(P(3.66f,9.88f,6.01f),P(2.77f,10.65f,5.16f),.21f,.015f);
        Wire(P(2.77f,10.65f,5.16f),P(4.126f,21.84f,6.43f),.97f,.017f);
        Wire(P(-3.51f,22.57f,6.5f),P(-2.77f,35.19f,5.04f),.87f,.017f);
        Wire(P(-2.77f,35.19f,5.04f),P(-6.11f,42.72f,6.62f),.86f,.018f);
        Finish();
    }
    static void PlaySurface(){
        Begin("Footprints under the swing");
        // Worn sand in the two arcs, a narrow path to the gate and a bed
        // against the garages. Follow the actual grade of the courtyard.
        Strip(-9.12f,-3.85f,8.94f,14.77f,.012f,0x9f8466);
        Strip(-9.11f,-3.86f,8.95f,14.76f,.019f,0xa28c70,25);
        for(int i=0;i<12;i++){
            float x=-9.09f+.433f*i;
            for(float z=8.94f;z<15;z+=5.82f)B(x+.212f,G(z)+.035f,z,.427f,.104f,.125f,0x9a8b7b);
        }
        for(int i=0;i<10;i++){
            float z=9.29f+i*.557f;
            B(-9.12f,G(z)+.035f,z,.124f,.113f,.548f,0x9f8c76);
            if(i>=3&&i<=5)continue;
            B(-3.846f,G(z)+.035f,z,.127f,.123f,.544f,0xa99883);
        }
        for(int j=0;j<7;j++){
            float z=5.42f+j*.51f;
            Strip(-5.35f,-4.39f,z,z+.49f,.026f,Pick(0xa09887,0x8f8b84,0x9a9489));
        }
        for(int j=0;j<18;j++){
            float x=j<10?-12.28f+j*.373f:-12.19f;
            float z=j<10?16.31f:16.44f-(j-10)*.486f;
            Bush(P(x,z,.263f),new V(.442f,R(.313f,.728f),.449f),Pick(0x5d773c,0x617145,0x45624a),87,.91f);
        }
        for(int j=0;j<88;j++){
            float z=R(3,16),x=j%2==0?R(-11.58f,-9.23f):R(-3.71f,-3.27f);
            for(int k=0;k<7;k++)Blade(P(x,z,.019f),new V(R(-.117f,.127f),R(.056f,.312f),R(-.143f,.143f)),.023f,0x687446,.14f);
        }
        Finish();
        Tree(75,-11.84f,12.32f,6.43f,-.557f,0x717c45);
    }
    static void GardenFence(int side,float from,float to,float offset,int kind){
        float x=side*offset;
        int bays=Mathf.CeilToInt((to-from)/1.91f);
        float w=(to-from)/bays;
        int col=kind==0?0x3d797e:kind==1?0x8f6052:0x618986;
        Strip((offset+.09f)*side,(offset+.856f)*side,from,to,.055f,0x5c5d41);
        Edge(P(x,from,.064f),P(x,to,.064f),.141f,0xa79e91,0,.159f);
        for(int i=0;i<=bays;i++){
            float z=from+i*w;
            var post=P(x,z);
            Tube(post,post+V.up*.647f,.036f,col,worn,8,-1,true);
            if(i==bays)break;
            int painted=i==1&&kind==1?0x4c6468:col;
            V a=P(x,z,.204f),b=P(x,z+w,.204f);
            Tube(a,b,.02f,painted,worn,6);
            Tube(a+V.up*.386f,b+V.up*.386f,.022f,painted,worn,6);
            int pieces=kind==2?5:3;
            for(int q=0;q<pieces;q++){
                float u=z+(q+.5f)*w/pieces;
                var m=P(x,u,.393f);
                if(kind==0){
                    Loop(m,new V(0,-.072f,1)*(w/pieces*.426f),V.up*.186f,.015f,painted,16);
                    Tube(m-V.up*.18f,m+V.up*.18f,.014f,col,worn,6);
                }else if(kind==1){
                    V right=new V(0,-.072f,1)*w/pieces*.473f;
                    for(int s=-1;s<=1;s+=2){
                        Tube(m-right,m+V.up*(s*.19f),.016f,painted,worn,6);
                        Tube(m+right,m+V.up*(s*.19f),.016f,painted,worn,6);
                    }
                }else{
                    Tube(m-V.up*.18f,m+V.up*.18f,.013f,col,worn,6);
                    if(q%2==1)Loop(m,V.forward*.079f,V.up*.137f,.013f,painted,10);
                }
                V clump=P(x+side*.481f,u,.075f);
                for(int j=0;j<11;j++)
                    Blade(clump,new V(R(-.36f,.36f),R(.085f,.48f),R(-.31f,.31f)),.035f,Pick(0x638044,0x899147,0x475e3a),.47f);
            }
        }
        Hit(x,G((from+to)*.5f)+.11f,(from+to)*.5f,.176f,1.39f,to-from);
    }
    static void YardBench(int id,int side,float edge,float z){
        Begin("Painted bench-"+id,side*edge,G(z),z,-side*90);
        int color=id==1?0xb77436:id==3?0x676f66:0x438484;
        for(int q=-1;q<=1;q+=2){
            V leg=new V(q*.775f,.44f,.18f);
            Tube(leg,new V(leg.x,-.123f,.198f),.049f,0x423e41,worn);
            Tube(leg,new V(leg.x,.44f,-.178f),.05f,0x423e41,worn);
            Tube(new V(leg.x,-.13f,-.17f),new V(leg.x,.452f,-.17f),.049f,0x423e41,worn);
            if(id!=3)Tube(new V(leg.x,.431f,-.181f),new V(leg.x,.963f,-.294f),.039f,0x423e41,worn);
        }
        for(int j=-1;j<=1;j++){
            B(0,.496f,j*.153f,2.148f,.073f,.133f,j==1&&id==1?0x996543:color,worn);
            if(id!=3)B(0,.774f+j*.124f,-.192f-.021f*j,2.117f,.103f,.059f,j==-1?Tone(color,.75f):color,worn);
        }
        Hit(0,.35f,0,2.162f,1.05f,.49f);Finish();
    }
    static void Swing(){
        Begin("Empty swing",-6.13f,G(11.74f),11.74f);
        for(int q=-1;q<=1;q+=2)for(int k=-1;k<=1;k+=2)
            Tube(new V(q*1.775f,-.11f,k*.841f),new V(q*1.52f,2.33f,0),.049f,sea,worn,10);
        Tube(new V(-1.629f,2.32f,0),new V(1.629f,2.32f,0),.062f,redrail,worn,10);
        for(int j=-1;j<=1;j+=2){
            B(.743f*j,.436f,0,.684f,.071f,.362f,j==1?0xb66831:0x744333,worn);
            for(int k=-1;k<=1;k+=2){
                float x=.743f*j+.295f*k;
                Tube(new V(x,.447f,0),new V(x,2.32f,0),.014f,0x48404a,worn,6);
                Loop(new V(x,2.251f,0),V.forward*.086f,V.up*.129f,.013f,dark,12);
            }
        }
        Finish();
    }
    static void WhiteBark(int id,float x,float z,float h){
        Begin("Birch-"+id,x,G(z),z);
        V a=new V(0,-.23f,0);
        for(int i=1;i<=8;i++){
            V b=new V(.092f*i+.13f*Mathf.Sin(i*2),h*i/8,.12f*Mathf.Cos(i));
            Tube(a,b,.157f-.016f*i,0xe4d9bd,birch,9,.14f-.016f*i);
            if(i>=3)for(int j=0;j<4;j++){
                float t=i*.473f+j*1.57f;
                V p=b+new V(Mathf.Sin(t),.626f,Mathf.Cos(t))*(9-i)*R(.23f,.426f);
                Tube(a,p,.031f,0x4f403c,0,7,.008f);
                Bush(p,new V(.896f,1.08f,.818f),Pick(0x727b37,0x6e813e,0x87904c),112,.86f);
            }
            a=b;
        }
        Finish();
    }
    static void YardLamp(int id,int side,float z,float reach,float height){
        float x=side*2.77f; V bulb=new V(reach*side,height,z);
        Begin("Porcelain lantern-"+id);
        V foot=P(x,z),bend=new V(x,height+.151f,z);
        Tube(foot,bend,.085f,0x526974,worn,10,.049f);
        Tube(foot,foot+V.up*.697f,.136f,0x444957,worn,10,.116f);
        Tube(bend,bulb+V.up*.151f,.046f,0x414853,worn,10);
        Tube(bend-V.up*.54f,bulb+V.up*.133f,.019f,0x414853,worn);
        Tube(bulb,bulb+V.up*.133f,.256f,0x46454c,worn,16,.104f,true);
        Tube(bulb-V.up*.108f,bulb,.149f,0xffbc62,luminous,16,.216f,true);
        Hit(x,foot.y+1,z,.22f,3,.221f);
        Finish();
        var old=mat;mat=Surface("Afterglow");
        Begin("Lantern light-"+id,bulb.x,bulb.y-.092f,z);
        Picture(3.15f,3.15f,0xffa051);Finish(false);
        mat=old;
    }
}
