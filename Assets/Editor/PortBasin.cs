using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void PortBasin(Transform root){
        Folder("33   Channel and wharves",root);
        var quays=parent;
        Random.InitState(70471);
        Begin("Storm parapet",0,G(52),52);
        B(0,-.596f,0,14.99f,1.812f,.36f,0x72736b,cement);
        B(0,.318f,0,15.17f,.103f,.412f,0x96998c,cement);
        for(int j=-4;j<=4;j++){
            float x=j*1.74f;
            int paint=j==-1?0x814434:0x51655f;
            B(x,.788f,0,.089f,.96f,.14f,paint,alloy);
            B(x,.381f,0,.191f,.046f,.206f,oil,alloy);
            if(j>=4)continue;
            if(j==1){
                for(int n=1;n<8;n++)B(x+n*.217f,.702f,0,.035f,.708f,.038f,0x566264,alloy);
            }else{
                for(int n=0;n<2;n++)Tube(new V(x,.548f+.269f*n,0),new V(x+1.74f,.548f+.269f*n,0),
                    .028f,paint,alloy,9);
            }
        }
        Tube(new V(-7.57f,1.123f,0),new V(7.57f,1.123f,0),.065f,0x829693,alloy,14);
        B(0,-3.03f,-2.29f,116,6.02f,4.41f,0x5c6264,cement);
        Finish(false);
        Begin("Service quay");
        B(0,-10.49f,55,242,4.37f,18.23f,0x656e6d,cement);
        B(0,-10.61f,93.53f,242,4.75f,9.92f,0x616766,cement);
        for(int i=-8;i<=8;i++){
            float x=-4+16*i;
            V p=new V(x,-8.2f,89.57f);
            Tube(p-V.up*.33f,p+V.up*3.45f,.097f,alloyGray,alloy,8,.067f);
            B(x,p.y+3.43f,p.z,.63f,.21f,.46f,i%2==0?celadon:0xffb163,tubeLight);
            B(x,-8.33f,89.78f,15.9f,.23f,2.35f,0xb2926d,cement);
            B(x,-10.44f,88.51f,.467f,4.32f,.31f,oil,alloy);
            B(x,-10.48f,64.12f,.56f,4.37f,.36f,oil,alloy);
            for(int j=0;j<4;j++){
                float u=x+4*j;
                B(u,-8.041f,63.57f,.11f,.823f,.117f,0x9d7148,alloy);
                B(u,-7.717f,63.57f,4.36f,.068f,.069f,alloyGray,alloy);
                Loop(new V(u,-10.1f,88.36f),V.right*.455f,V.up*.455f,.137f,oil,14);
                B(u,-7.986f,89.11f,.113f,.673f,.105f,0xad8655,alloy);
            }
        }
        for(int j=0;j<3;j++){
            float y=-8.02f+j*.73f;
            Tube(new V(-95,y,55.81f),new V(95,y,55.81f),.334f,j==1?pipeRust:0x7f8179,alloy,12);
            for(int k=-9;k<=9;k++)Tube(new V(k*6,y,55.81f),new V(k*6+.206f,y,55.81f),.408f,oil,alloy,12);
        }
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<6;i++){
                float x=side*(11.19f+i*8.56f),y=R(3.2f,6.19f);
                B(x,-8.31f+y*.5f,57.7f,7.77f,y,7,0x637674,cement);
                B(x,-8.28f+y,57.79f,8.23f,.228f,7.82f,0x627171,zinc);
                B(x,-8.31f+y,57.1f,2.41f,1.53f,1.66f,alloyGray,alloy);
                B(x,-9.47f+y,61.27f,5.72f,.76f,.18f,0x607e77,smoked);
                if(i<3)B(x,-8.03f+y,61.57f,1.26f,.118f,.13f,celadon,stripLight);
            }
        }
        DockDetails();
        WharfMarket();
        Finish(false);
        Begin("High water");
        Quad(new V(-147,-12.23f,62.8f),new V(-147,-12.23f,90),new V(147,-12.23f,90),new V(147,-12.23f,62.8f),0x346766,canal);
        group.gameObject.layer=29;Finish(false);

        IceLaunch();
        Begin("Harbour line viaduct",0,0,93.8f,-6);
        B(0,-4.33f,0,207,1.17f,5.76f,0x696d6c,cement);
        B(0,-4.635f,-2.77f,207,.13f,.48f,0x9a7855,alloy);
        B(0,-3.659f,-2.88f,207,.226f,.129f,0x3e5050,alloy);
        for(int j=-7;j<=7;j++){
            float x=j*14.19f+5.48f;
            B(x,-7.61f,0,1.387f,6.17f,3.87f,0x676b6d,cement);
            B(x,-5.21f,0,4.54f,.866f,4.76f,0x67706c,cement);
            B(x,-4.96f,-2.53f,1.37f,.14f,.191f,j%3==0?0xffb465:0x82bfb3,stripLight);
            for(int i=0;i<7;i++)B(x+i*2.027f,-3.53f,-2.756f,.068f,.818f,.104f,oil,alloy);
            B(x,-3.163f,-2.79f,14.35f,.074f,.07f,0x69706e,alloy);
        }
        Finish(false);
        Begin("Local to the sea",0,0,93.8f,-6);
        for(int j=0;j<4;j++){
            float x=(j-1.5f)*12.21f;
            B(x,-2.113f,0,11.97f,2.85f,3.08f,0xb1b4a9,alloy);
            B(x,-2.67f,-1.529f,11.96f,.29f,.096f,0xc45f43,alloy);
            B(x,-2.469f,-1.618f,11.86f,.055f,.067f,0xc6965a,portLight);
            B(x,-3.351f,-1.525f,11.91f,.165f,.16f,oil,alloy);
            B(x,-1.737f,-1.552f,11.97f,1.31f,.174f,oil,docks);
            B(x,-.714f,0,11.734f,.43f,2.709f,0x65706e,alloy);
            B(x+1,-.406f,.14f,3.46f,.39f,1.64f,oil,docks);
            for(int i=0;i<10;i++){
                float u=x+(i-4.5f)*1.132f;
                bool door=i==1||i==8;
                if(door){
                    B(u,-2.09f,-1.634f,1.176f,2.391f,.176f,0xa7aaa4,alloy);
                    B(u,-2.09f,-1.865f,.09f,2.438f,.083f,oil,alloy);
                }
                B(u,-1.684f,-1.748f,door?.738f:.961f,1.023f,.125f,
                    door?0x658b83:Pick(0xaac8ab,0x8bb5a9,0xb5c1a2,0xddc991),portLight);
                B(u,-1.264f,-1.836f,.974f,.063f,.055f,0x506062,alloy);
                if(i%3!=0)B(u,-2.135f,-1.844f,.947f,.17f,.047f,0x70775b,alloy);
            }
        }
        B(24.27f,-2.62f,-1.601f,.313f,.226f,.19f,0xc94124,tubeLight);
        group.gameObject.AddComponent<LastTrain>();
        Finish(false);
        foreach(Transform piece in quays)if(piece.gameObject.layer!=29)piece.gameObject.layer=30;

        Folder("34   Above the fog",root);
        for(int row=0;row<4;row++){
            float z=new[]{113,151,212,302}[row];
            int id=0;
            for(float start=-z*1.38f;start<z*1.38f;){
                float width=R(9,21)+row*4, x=start+width*.5f;
                float crown=R(5,19)+row*R(6,16)+Mathf.Min(22,Mathf.Abs(x)*.28f);
                if(row==0)crown=Mathf.Min(crown,10.66f+Mathf.Abs(x)*.46f);
                if(row==1&&Mathf.Abs(x)<31)crown*=.57f;
                if(row==2&&Mathf.Abs(x-8)<27){start+=width;continue;}
                HarbourBlock("Port skyline "+row+"-"+id++,x,z+R(-5,5),R(-11,11),width,crown,row);
                start+=width+R(.86f,5.3f);
            }
        }
        HarbourBlock("Left mooring",-37,69,33,23,16.93f,0);
        HarbourBlock("North lift",43,72,-32,24,25.75f,0);
        RelayExchange();
        HarbourBlock("Waterworks",-44,174,8,17.28f,45,4);
        foreach(Transform piece in parent)piece.gameObject.layer=30;
    }

    static void DockDetails(){
        // A service path under the railway. Sleeves, utility doors and the
        // marks left by the tide give scale between the train and water.
        for(int j=-7;j<=7;j++){
            float x=8.14f*j-4;
            B(x,-7.044f,96.82f,7.88f,2.733f,1.22f,0x627375,shutter);
            B(x,-5.646f,96.29f,8.07f,.163f,1.564f,0x515a54,alloy);
            B(x,-5.755f,95.71f,2.355f,.105f,.11f,j%3==0?0xe9b475:0x82b29e,stripLight);
            B(x,-10.14f,88.476f,7.79f,.112f,.075f,0x7b7769,alloy);
            B(x,-11.68f,88.41f,8.145f,.387f,.28f,0x344246,docks);
            if(j%2==0){
                for(int i=-1;i<=1;i+=2)B(x+i*.36f,-10.223f,88.27f,.077f,4.594f,.08f,0xc3a665,alloy);
                for(int i=0;i<12;i++)B(x,-8.27f-i*.334f,88.252f,.799f,.074f,.083f,0xb69a5d,alloy);
            }
        }
        const float grade=-8.305f;
        for(int i=0;i<2;i++){
            float x=i==0?-4.71f:5.29f,z=i==0?61.17f:58.55f;
            V p=new V(x,grade,z);
            Tube(p,p+V.up*3.22f,.087f,alloyGray,alloy,9,.062f);
            Tube(p+V.up*2.93f,p+V.up*3.11f,.206f,i==0?0xe49c56:0x76c3be,tubeLight,12,.29f,true);
            Tube(p+V.up*3.11f,p+V.up*3.25f,.386f,oil,alloy,12,.064f,true);
            B(x,grade+.32f,z,.41f,.64f,.41f,0x827b68,cement);
            for(int j=0;j<(i==0?5:1);j++){
                int c=j==2?0x7e5b34:0x396260;
                V pos=new V(x+(i==0?1:-1)*(1.72f+j%3*.744f),grade+.225f+j/3*.464f,z+.54f);
                B(pos.x,pos.y,pos.z,.687f,.44f,.514f,c,alloy);
                B(pos.x,pos.y+.216f,pos.z,.74f,.054f,.558f,0x7e8675,alloy);
                B(pos.x,pos.y+.245f,pos.z,.646f,.015f,.465f,oil,alloy);
            }
        }
        for(int i=-7;i<=7;i++){
            B(i*1.27f,grade+.017f,62.91f,1.16f,.021f,.185f,0xaa8c51,alloy);
            B(i*1.27f,grade+.015f,59.53f,.032f,.026f,6.557f,0x384447,alloy);
        }
        B(0,grade+.024f,57.67f,27,.028f,.416f,0x34403d,alloy);
        for(int j=-68;j<=68;j++)B(j*.155f,grade+.058f,57.65f,.059f,.032f,.451f,0x7a8376,alloy);
        for(int j=-1;j<=1;j+=2){
            float x=j*6.12f;
            if(j>0){
                V hub=new V(3.61f,grade+.897f,63.41f);
                B(hub.x,hub.y-.22f,63.52f,.135f,1.32f,.088f,oil,alloy);
                Loop(hub,V.right*.382f,V.up*.382f,.117f,0xc25234,22);
                for(int m=-1;m<=1;m+=2){
                    B(hub.x+.38f*m,hub.y,hub.z-.05f,.171f,.16f,.191f,0xb7c1ab,alloy);
                    B(hub.x,hub.y+.38f*m,hub.z-.05f,.165f,.178f,.188f,0xb7c1ab,alloy);
                }
                continue;
            }
            Tube(new V(x,grade,60.7f),new V(x,grade+1.55f,60.7f),.59f,0x4c6562,alloy,12,-1,true);
            Tube(new V(x,grade+1.13f,60.7f),new V(x,grade+1.39f,60.7f),.61f,0xc3ab77,alloy,12);
        }
    }
    static void HarbourBlock(string label,float x,float z,float yaw,float w,float y,int row){
        Begin(label,x,0,z,yaw);
        int stucco=Pick(0x748080,0x70706c,0x869090,0x797973,0x9e9a8c);
        int type=row==4?4:Random.Range(0,4);
        float d=w*(row==0?.704f:.839f);
        float front=-d*.5f;
        B(0,(y-15)*.5f,0,w,y+15,d,stucco,docks);
        B(0,y-.117f,0,w+.59f,.45f,d+.554f,0x455558,docks);
        // Service balconies and radio equipment catch a few strips of light.
        if(row<3){
            float u=(x>0?-1:1)*w*.387f;
            for(float t=y-3;t> -8;t-=5.68f){
                B(u,t,front-.781f,2.192f,.189f,1.659f,0x364044,docks);
                B(u,t+.896f,front-1.494f,2.136f,.069f,.092f,0x858881,alloy);
                for(int n0=-1;n0<=1;n0++)B(u+1.028f*n0,t+.469f,front-1.492f,.069f,.861f,.071f,0x48565a,alloy);
                if(type==1||type==2)B(u,t-.119f,front-1.299f,1.544f,.059f,.123f,0x698783,portLight);
            }
        }
        if(row>0&&row<4&&type!=4){
            float u=-.316f*w;
            B(u,y+1.642f,0,2.638f,3.339f,3.112f,0x4d5b60,docks);
            for(int k=-1;k<=1;k+=2){
                float v=u+k*.816f;
                Tube(new V(v,y+3,0),new V(v,y+7.842f,0),.081f,0x677a7a,alloy,6);
                B(v,y+6.23f,0,.221f,1.754f,.466f,0x7a817a,docks);
            }
            B(u,y+6.413f,0,1.82f,.131f,.18f,0x3a4140,alloy);
        }
        float step=row==0?2.84f:3.46f;
        int n=Mathf.FloorToInt(w/(row==0?2.31f:2.82f));
        for(int f=0;f<30;f++){
            float v=y-1.99f-f*step;if(v< -7.13f)break;
            if(type==1||type==4||f%4==2)
                B(0,v,front-.099f,w+.058f,1.76f,.39f,0x34434a,docks);
            if(type==0&&f%4!=2)B(0,v-1.048f,front-.261f,w,.286f,.911f,0x849693,docks);
            int bank=Pick(0x9fbbb2,0x9eccca,0xadab85,0x8cadaa,0xaebab3);
            bool office=type==4 && f%7==1;
            for(int j=0;j<n;j++){
                float u=(j-(n-1)*.5f)*w/n;
                bool on=R()<(office?.79f:row==0?.288f:.181f);
                int tint=on?Tone(row==0&&R()<.52f?Pick(0xf1b274,0xefb479,0xc77b51):bank,R(.56f,.97f)):0x303c44;
                B(u,v,front-.351f,w/n*(type==0?.69f:.853f),type==2?1.86f:1.19f,.166f,tint,on?portLight:docks);
                if(row==0)B(u+.21f,v,front-.463f,.095f,1.94f,.09f,0x4f5d5e,docks);
                if(j<n/2){
                    float side=(x>0?-1:1)*w*.5f;
                    B(side,v,(j-n*.256f)*d*1.62f/n,.23f,1.36f,1.896f,tint,on?portLight:docks);
                }
            }
        }
        if(type>=2){
            for(int j=-1;j<=1;j+=2){
                float u=j*w*.32f;
                B(u,(y-12)*.5f,front-.232f,type==4?1.46f:.73f,y+14,1.57f,0x767c75,docks);
                if(type==4)B(u,(y+23)*.5f,front-1.06f,.187f,y-20,.084f,0x74c9c0,portLight);
            }
        }
        for(int i=0;i<4;i++){
            float u=R(-w*.35f,w*.35f),h=R(1.16f,4.9f);
            B(u,y+.5f*h,R(-.25f,.23f)*d,w*R(.13f,.35f),h,d*.42f,0x526464,docks);
        }
        float pole=type==4?14.3f:R(3.1f,8.1f);
        B(w*.145f,y+pole*.5f,0,.257f,pole,.24f,0x66716f,docks);
        if(row==0){
            HarbourWindows(w,y,front,x,type);
            // Utilities collect along the party walls. Each group ends in a
            // rooftop tank, a stair enclosure or a shallow service gallery.
            float u=w*(x>0?-.373f:.348f);
            B(u,(y-11)*.5f,front-.67f,1.275f,y+11,1.86f,0x5c675f,docks);
            for(float v=y-2.36f;v> -5;v-=step){
                B(u,v,front-1.656f,.583f,.654f,.212f,Mathf.Cos(v+x)>.52f?0xd9a36a:0x40534e,
                    Mathf.Cos(v+x)>.52f?portLight:docks);
                B(-u*.77f,v-.66f,front-.997f,3.29f,.259f,1.72f,0x718580,docks);
                B(-u*.77f,v-.36f,front-1.789f,3.29f,.481f,.088f,0x526964,docks);
            }
            B(0,-5.71f,front-.93f,w+.19f,.406f,2.73f,0x617c70,docks);
            if(type<2)Tube(new V(-u,y,-1),new V(-u,y+3.44f,-1),1.274f,0x536463,docks,14,-1,true);
            for(int j=0;j<5;j++)B(u*.75f+j*.28f,y*.5f-2,front-.914f,.103f,y+6,.132f,0x818c85,alloy);
        }
        if(type==4){
            if(x>0){
                // Asymmetrical communications deck. Its red pin lights are
                // visible through the slot of sky above the tenements.
                B(-w*.38f,y-3,2.24f,11.74f,19.49f,12.1f,0x829290,docks);
                B(-w*.38f,y+6.87f,2.24f,12.36f,.454f,12.79f,0x586b66,alloy);
                Tube(new V(-w*.38f,y+7.12f,2.24f),new V(-w*.38f,y+10.58f,2.24f),3.96f,0x79928f,docks,20,2.35f,true);
                B(-w*.38f,y+12,2.24f,.62f,11.39f,.62f,0x486061,docks);
                B(-w*.38f,y+17.97f,2.24f,.57f,.57f,.57f,0xff5242,tubeLight);
                B(w*.29f,y-12.9f,front-.841f,5.75f,3.83f,2.488f,0x516869,docks);
                for(int i=0;i<6;i++)
                    B(w*.29f,y-11.52f-i*.49f,front-2.21f,5.17f,.162f,.21f,i==0?0x85ae97:0x3d5555,i==0?portLight:docks);
                B(-w*.43f,y+6.454f,-4.061f,4.02f,.301f,.17f,0xd36944,portLight);
            }
            B(0,y+2.266f,0,w*.715f,4.62f,d*.84f,0x516262,docks);
            B(0,y+4.7f,0,w*.82f,.317f,d*.88f,0x98af9e,alloy);
            for(int i=0;i<4;i++){
                B(w*.145f,y+5.16f+i*1.94f,0,5.8f-i,.285f,.35f,0x586569,docks);
                B(-w*.23f,y+5.83f+i*.696f,0,1.14f,.781f,1.8f,0x60716f,docks);
            }
            B(0,y+2.67f,front*.85f,w*.62f,.57f,.13f,0x8bdbd3,portLight);
            B(-.23f*w,y+8.54f,0,.732f,.521f,.566f,0xff3d28,tubeLight);
        }
        if(type!=0)B(w*.145f,y+pole,0,.557f,.521f,.594f,0xff381d,marker);
        Finish(false);
    }
}
