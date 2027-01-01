using UnityEngine;
using V=UnityEngine.Vector3;

// The far side of the hill belongs to the same estate. Keep the slab edges
// and the warm service doors from the lane readable at much larger scales.
public static partial class BuildLane
{
    const int estate=13;
    const int shell=0xc8c0ac,stone=0xb7b09e,recess=0x363e43,oxide=0xb0522c;

    static void ValleyEstate(Transform root){
        Folder("14   Across the valley",root);
        Random.InitState(14958);
        CivicHall();
        // Leave the slot between the two towers open to the ridge.
        SteppedHomes(1,-62,188,-14,7,6.7f,25.2f,1,0xb9855a);
        SteppedHomes(2, 58,201, 11,6,7.6f,17.9f,-1,0x8b5541);
        CourtTower(1, 33f,170,-13,12.5f);
        CourtTower(2, 54f,165,-13,21.7f);
        CourtTower(3, 75f,161,-13,15.9f);
        SteppedHomes(3,-31,137,13,5,7.6f,5.6f,1,0xab6140);
        SteppedHomes(4, 39,138,-9,6,7.36f,-.69f,-1,0xae7950);
        ForegroundDecks();
        DistantSlabs();
        PodiumGarden();
    }

    // The left service block carries stacked rooms. The narrow right
    // core contains a lift and projects past the shared meeting hall.
    static void CivicHall(){
        Begin("Civic hall",.562f,0,215,-9);
        const float lower=-28, crown=28.3f;
        float mid=(crown+lower)*.5f;
        B(-5.62f,mid,0,10.14f,crown-lower,11.1f,stone,estate);
        B(-5.66f,mid,-5.79f,9.56f,crown-lower,.52f,recess,estate);
        for(int i=0;i<15;i++){
            float y=crown-1.44f-3.54f*i;
            B(-5.63f,y,-6.37f,9.64f,2.9f,1.1f,0x2e383e,estate);
            B(-5.63f,y+.953f,-7.23f,9.64f,.63f,.94f,0x262528,estate);
            B(-5.63f,y-.337f,-7.91f,9.44f,.142f,.214f,0x8c7562,estate);
            B(-5.63f,y-.94f,-6.77f,10.16f,1.05f,2.16f,i%3==1?0xb49071:shell,estate);
            B(-5.66f,y-1.53f,-6.77f,10.42f,.257f,2.34f,0x948b7f,estate);
            for(int j=0;j<3;j++)
                B(-8.67f+3.06f*j,y,-7.11f,.32f,3.2f,.99f,0x918779,estate);
        }
        for(int dir=-1;dir<=1;dir+=2){
            B(-5.62f+dir*4.99f,mid,-6.14f,1.04f,crown-lower,3.7f,shell,estate);
            B(-5.62f+dir*5.22f,mid,3.65f,1.16f,crown-lower,5.74f,stone,estate);
        }
        B(-10.77f,mid,-1.65f,.56f,crown-lower,2.69f,0x735f52,estate);
        B(-5.62f,mid,-7.84f,.74f,crown-lower,.89f,stone,estate);
        // Lift tower with a deeply recessed red stair slot and split blades.
        B(8.64f,5.56f,.08f,5.67f,67.15f,10.39f,stone,estate);
        B(8.78f,5.56f,-5.56f,5.18f,67.15f,1.09f,0x4b4137,estate);
        B(8.64f,5.6f,-6.16f,1.04f,66.87f,.39f,oxide,estate);
        for(int j=0;j<2;j++){
            float y=j==0?39.16f:37.82f;
            B(6.72f+j*3.89f,(y+lower)*.5f,-6.08f,2.46f,y-lower,3.56f,j==0?shell:stone,estate);
            for(int k=0;k<6;k++){
                B(6.72f+j*3.89f,k*7.1f-13.74f,-7.88f,1.09f,.58f,.132f,0x564937,estate);
            }
        }
        // The suspended hall has a broad brow and a stepped, splayed soffit.
        B(.46f,28.55f,-.46f,25.21f,1.99f,13.4f,stone,estate);
        B(.46f,29.77f,-.3f,26.62f,1.63f,16.74f,0xd4cab6,estate);
        for(int j=-1;j<=1;j+=2){
            var x=new V(12.63f,0,0);
            Box(new V(.46f,28.58f,-.4f+7.64f*j),x,new V(0,.871f,1.41f*j),new V(0,0,1.36f),0x968e80,estate);
        }
        B(.46f,32.01f,-.36f,24.91f,3.01f,15.16f,0x1d2829,estate);
        B(.46f,33.02f,-8.12f,25.14f,.59f,.57f,0x20201f,estate);
        B(.46f,30.61f,-.36f,27.23f,.55f,17.09f,shell,estate);
        for(int j=-5;j<=5;j++)
            B(.46f+2.391f*j,32.01f,-8.04f,.24f,2.67f,.58f,0x8e8167,estate);
        B(.46f,33.99f,-.36f,27.93f,1.67f,17.78f,shell,estate);
        B(.46f,34.91f,-.36f,28.21f,.36f,17.98f,0x9e9684,estate);
        B(-4.75f,35.72f,1.53f,9.38f,1.45f,6.14f,stone,estate);
        B(-5.55f,36.54f,1.3f,7.22f,.41f,6.25f,0x726959,estate);
        // Thin maintenance crossing. Keep the large vertical opening intact.
        B(2.89f,2.36f,.4f,7.65f,1.47f,4.19f,stone,estate);
        B(2.89f,3.26f,-.83f,7.65f,.38f,2.67f,0x895336,estate);
        for(int i=0;i<3;i++)
            Tube(new V(7.22f,38.89f+i*1.65f,-.72f),new V(7.22f,40.54f+i*1.65f,-.72f),
                .21f-.031f*i,i%2==0?oxide:shell,estate,8);
        B(10.32f,38.84f,-.42f,.23f,3.74f,.23f,0x65574d,estate);
        Finish(false);
    }

    static void SteppedHomes(int id,float x,float z,float yaw,int bays,float pitch,float high,int step,int lining){
        Begin("Hillside-"+id,x,0,z,yaw);
        const float floor=3.29f;
        for(int i=0;i<bays;i++){
            float u=(i-(bays-1)*.5f)*pitch;
            int down=step>0?i:bays-i-1;
            float top=high-(id==4?(down>=4?1:0):Mathf.Max(0,down-1))*floor;
            float front=-7.61f+Mathf.Max(0,down-2)*1.36f;
            B(u,top*.5f-14,front+7.34f,pitch+.012f,top+28,14.68f,stone,estate);
            B(u,top*.5f-14,front-.19f,pitch-.67f,top+28,.608f,Tone(lining,.73f),estate);
            for(float y=top-.65f;y> -25;y-=floor){
                B(u,y-.97f,front-.67f,pitch-.98f,2.18f,.48f,0x2a3339,estate);
                B(u,y-.13f,front-1.15f,pitch-.89f,.49f,.25f,0x222529,estate);
                B(u,y-1.255f,front-2.04f,pitch-.27f,.129f,.135f,0x654e3f,estate);
                B(u-.83f,y-.93f,front-.99f,.297f,2.15f,.616f,stone,estate);
                B(u+1.16f,y-1.25f,front-.99f,.19f,2.1f,.42f,0x756855,estate);
                B(u,y-1.994f,front-1.489f,pitch-.197f,1.097f,1.143f,R()>.87f?lining:shell,estate);
                B(u,y-2.592f,front-1.14f,pitch-.012f,.299f,2.167f,0xa09889,estate);
            }
            for(int s=-1;s<=1;s+=2)
                B(u+s*(pitch*.5f-.248f),top*.5f-14,front-.946f,.488f,top+28,2.61f,shell,estate);
            B(u,top-.243f,front+5.87f,pitch+.029f,.599f,16.33f,shell,estate);
            B(u,top+.16f,front-1.85f,pitch,.54f,.537f,stone,estate);
            if(down==1){
                B(u,top*.5f-12,front-1.96f,3.75f,top+32,5.1f,stone,estate);
                B(u-.314f,top*.5f-12,front-4.62f,.682f,top+31.8f,.28f,0x514336,estate);
                for(float y=top+1.47f;y>-23;y-=floor)
                    B(u-.314f,y,front-4.83f,.736f,.35f,.47f,shell,estate);
                B(u,top+4.03f,front-1.61f,4.195f,.41f,5.879f,shell,estate);
            }
        }
        Finish(false);
    }

    // Three point blocks on the eastern edge. The stair landings form a
    // solid zig-zag in the central slot between the inhabited bays.
    static void CourtTower(int id,float x,float z,float yaw,float top){
        Begin("Point block-"+id,x,0,z,yaw);
        B(0,top*.5f-14,1.32f,13.5f,top+28,12.5f,stone,estate);
        B(0,top*.5f-14,-5.59f,13.48f,top+28,1.45f,recess,estate);
        for(int s=-1;s<=1;s+=2){
            B(s*6.55f,top*.5f-14,-2.29f,1.27f,top+28,11.52f,stone,estate);
            B(s*2.78f,top*.5f-14,-6.61f,.82f,top+28,3.22f,shell,estate);
            B(s*7.07f,top*.5f-14,.97f,1.09f,top+28,3.77f,0x90775c,estate);
            for(float y=top-3.26f;y>-25;y-=3.26f){
                B(s*7.214f,y+1.69f,-2.04f,.224f,1.63f,1.28f,0x383633,estate);
                B(s*4.59f,y+1.93f,-6.79f,.243f,1.84f,.869f,0x806e56,estate);
                B(s*4.59f,y+2.762f,-6.721f,3.19f,.404f,.869f,0x242424,estate);
                B(s*4.59f,y+.61f,-7.16f,3.67f,1.11f,2.34f,stone,estate);
                B(s*4.59f,y+1.291f,-8.18f,3.67f,.131f,.18f,0x644e42,estate);
                B(s*4.59f,y+.07f,-7.25f,4.74f,.314f,2.74f,shell,estate);
            }
        }
        for(int i=0;i<(top+24)/3.26f;i++){
            float y=top-(i+.5f)*3.26f;
            float direction=i%2==0?1:-1;
            V pitch=new V(1.96f,direction*1.63f,0);
            Box(new V(0,y,-7.49f),pitch,V.up*.472f,V.forward*.39f,0xc4ad94,estate);
            Box(new V(0,y+.658f,-7.67f),pitch,V.up*.069f,V.forward*.073f,oxide,estate);
            B(2.197f*direction,y+1.63f,-7.46f,1.02f,1.08f,1.77f,shell,estate);
        }
        B(0,top,-.25f,15.01f,1.05f,16.23f,shell,estate);
        B(-1.83f,top+1.78f,.85f,6.63f,2.74f,6.94f,stone,estate);
        B(-1.83f,top+3.22f,.85f,7.42f,.37f,7.79f,0x938e7b,estate);
        Finish(false);
    }

    static void ForegroundDecks(){
        Begin("Lower crescent",-2,-1.76f,99,-6);
        // This first row sits below eye level. Its roof forms a long low
        // line at the bottom of the view across the railing.
        B(0,-18.28f,0,74,19.29f,13.16f,stone,estate);
        B(0,-18.29f,-6.86f,73.85f,18.78f,.675f,0x413c35,estate);
        for(int j=-6;j<=6;j++){
            float u=j*5.67f;
            B(u-2.69f,-18.42f,-7.41f,.51f,19.21f,2.91f,shell,estate);
            for(int k=0;k<5;k++){
                float y=-10.04f-k*3.31f;
                B(u-1.38f,y-1.49f,-7.38f,1.86f,2.77f,.33f,Pick(0x965432,0xb48151,0x835239),estate);
                B(u+.28f,y-1.51f,-7.43f,.24f,2.84f,.63f,0x818078,estate);
                B(u,y-2.57f,-8.37f,5.37f,1.16f,.36f,0xb9b29f,estate);
                B(u,y-3.17f,-7.82f,5.63f,.34f,2.12f,shell,estate);
            }
        }
        B(0,-9.63f,-.88f,74.7f,.69f,15.95f,shell,estate);
        B(0,-9.12f,-8.45f,74.4f,.48f,.56f,stone,estate);
        B(0,-9.228f,-.65f,73.89f,.162f,14.68f,0x726f60,estate);
        B(0,-8.826f,-8.45f,74.5f,.13f,.701f,shell,estate);
        for(int j=-8;j<=8;j++){
            float x=j*4.03f;
            B(x,-8.87f,2.73f,3.18f,.6f,2.26f,0x5f6155,estate);
            B(x,-8.54f,2.73f,3.34f,.175f,2.42f,stone,estate);
            if(j%4!=0)continue;
            B(x,-8.51f,-4.58f,3.75f,1.3f,1.71f,0x82796b,estate);
            for(int k=-1;k<=1;k++){
                B(x+k*1.17f,-7.73f,-4.58f,.78f,.46f,1.111f,0x41443e,estate);
                B(x+k*1.17f,-7.51f,-4.58f,.969f,.105f,1.27f,stone,estate);
            }
        }
        for(int s=-1;s<=1;s+=2){
            float u=s==1?20.36f:-14.74f;
            B(u,-17.8f,-7.68f,4.68f,24.94f,5.86f,stone,estate);
            B(u+.364f,-17.82f,-10.71f,.795f,24.52f,.28f,0x564434,estate);
            B(u,-5.15f,-7.5f,4.91f,.36f,6.66f,shell,estate);
            B(u,-4.57f,-6.93f,2.96f,.82f,2.64f,0x7c6755,estate);
            B(u,-5.94f,-10.74f,3.28f,.34f,.21f,0x5e4d40,estate);
            B(u,-4.13f,-6.93f,3.38f,.176f,3.17f,shell,estate);
            Tube(new V(u+1.36f,-5,-8),new V(u+1.36f,-1.45f,-8),.059f,steel,estate,6);
            B(u+1.36f,-1.76f,-8,1.77f,.077f,.077f,steel,estate);
        }
        Finish(false);
        // Short end blocks are visible only from the sides of the overlook.
        for(int s=-1;s<=1;s+=2){
            SteppedHomes(5+(s+1)/2,s*39,77,-s*29,4,6.55f,-4.9f,-s,0x905736);
            SteppedHomes(7+(s+1)/2,s*33,30,s*87,7,6.34f,8.12f,1,0xb68860);
            SteppedHomes(9+(s+1)/2,s*82,129,-s*17,7,6.41f,4.19f,-s,0x81543c);
            SteppedHomes(11+(s+1)/2,s*109,177,s*9,5,7.12f,13.5f,s,0xb47d50);
        }
    }

    // Large distant masses, with simple rhythm rather than hundreds of
    // little window units. None of these meshes are in the afternoon scene.
    static void DistantSlabs(){
        for(int j=0;j<3;j++){
            Begin("Ridge terraces-"+j);
            float z=235+44*j;
            for(int i=-7;i<=7;i++){
                float x=i*49+R(-1.1f,1.1f);
                float w=R(33,46),height=R(7,28)+j*5;
                if(i==0)height=R(-5,1);
                if(Mathf.Abs(i)==1)height*=j==2?1.42f:.68f;
                int tint=Pick(0xc5b8a1,0x9f9484,0xacab9a,0xa49a88);
                B(x,height*.5f-14,z,w,height+28,17.77f,tint,estate);
                for(float y=height-3.17f;y>-19;y-=3.38f)
                    B(x,y+1.11f,z-9.03f,w-.86f,2.03f,.48f,0x494648,estate);
                for(int b=-3;b<=3;b++)B(x+b*w*.138f,height*.5f-14,z-9.21f,.97f,height+28,.92f,tint,estate);
                float core=x+w*(i%2==0?.27f:-.36f);
                B(core,height*.5f-12,z-8.92f,5.48f,height+32,5.19f,stone,estate);
                // Recessed circulation and a second, lower wing behind the lift.
                if(i!=0&&(i+j)%2==0){
                    float u=2*x-core;
                    B(u,height+1.711f,z+1.2f,7.432f,4.29f,12.86f,0x766d61,estate);
                    B(u,height+3.967f,z+1.2f,8.742f,.542f,13.451f,shell,estate);
                    B(u,height+2.489f,z-5.238f,6.947f,1.201f,.455f,0x343635,estate);
                    for(int k=-2;k<=2;k++)B(u+k*1.431f,height+2.149f,z-5.526f,.188f,3.193f,.686f,tint,estate);
                }
                for(float y=height+1.7f;y> -19;y-=3.38f){
                    B(core,y,z-11.57f,3.81f,.948f,.188f,0x363532,estate);
                    B(core,y-.574f,z-11.79f,4.54f,.214f,.652f,shell,estate);
                    if(i%2==0)B(core+.82f,y,z-11.746f,.81f,.857f,.082f,0xbe7848,estate);
                }
                B(core,height+4,z-9.06f,6.28f,.73f,6.33f,tint,estate);
                B(x,height,z-8.83f,w+1.22f,.863f,3.42f,shell,estate);
            }
            Finish(false);
        }
    }

    // A lower public terrace closes the view to the valley floor when the
    // player is leaning over the railing. Its parapet is below the vista.
    static void PodiumGarden(){
        Begin("Civic garden",0,0,161,4);
        B(0,-19.73f,5.2f,68,16.8f,20.2f,0x8a8774,estate);
        B(0,-13.79f,-5.31f,65,3.71f,1.03f,recess,estate);
        B(0,-11.43f,-5.7f,67.32f,.961f,4.67f,shell,estate);
        for(int i=-7;i<=7;i++)
            B(i*4.45f,-14.07f,-6.19f,.81f,4.69f,1.97f,stone,estate);
        for(int i=-11;i<=11;i++){
            float x=i*2.88f;
            float z=R(-1,4);
            float top=R(-9.47f,-6.82f);
            Tube(new V(x,-11.53f,z),new V(x,top,z),.2f,0x514d41,estate,6);
            int tint=Pick(0x697347,0x617040,0x525e43,0x768647);
            for(int k=-1;k<2;k++){
                float y=top-Mathf.Abs(k)*.62f;
                var center=new V(x+k*1.07f,y,z+R(-1,1));
                for(int j=0;j<9;j++){
                    float a=j*2*Mathf.PI/9,b=(j+1)*2*Mathf.PI/9;
                    V p=new V(Mathf.Cos(a),0,Mathf.Sin(a))*1.39f;
                    V q=new V(Mathf.Cos(b),0,Mathf.Sin(b))*1.39f;
                    V h=V.up*.787f;
                    Face(center+1.57f*h,center+p*.7f+h,center+q*.7f+h,tint,estate);
                    Quad(center+p,center+p*.7f+h,center+q*.7f+h,center+q,tint,estate);
                    Face(center-h*1.38f,center+p,center+q,Tone(tint,.73f),estate);
                }
            }
        }
        Finish(false);
    }
}
