using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void RadioCity(Transform root){
        Folder("24   Signal over the reservoir",root);
        Random.InitState(53597);
        Begin("Broadcast spire",-2.35f,0,232);
        // A tapered shaft on a wide hollow crown of inclined legs.
        for(int j=0;j<10;j++){
            float a=j*.2f*Mathf.PI;
            V rad=new V(Mathf.Cos(a),0,Mathf.Sin(a));
            Tube(rad*12.86f-V.up*18.61f,rad*2.94f+V.up*3.71f,1.39f,0x988a86,microdistrict,8,.79f);
        }
        Tube(V.down*19,V.up*42.43f,3.79f,0xb39e8b,microdistrict,24,1.34f);
        for(int i=0;i<3;i++){
            float y=28.71f+i*2.21f;
            float r=6.47f-i*.46f;
            Tube(V.up*y,V.up*(y+1.89f),r-.53f,0x524955,microdistrict,32,-1,true);
            Tube(V.up*(y+1.71f),V.up*(y+2.21f),r,0xc6b0a3,microdistrict,32,-1,true);
            for(int j=0;j<30;j++){
                float a=.06666667f*j*Mathf.PI;
                V p=new V(Mathf.Cos(a),0,Mathf.Sin(a))*(r-.544f)+V.up*(y+1.109f);
                B(p.x,p.y,p.z,.624f,.69f,.624f,j%5==0?0x594858:0xffb462,lighted);
            }
        }
        Tube(V.up*24.21f,V.up*28.72f,2.17f,0x6f5b63,microdistrict,24,6.28f,true);
        for(int j=0;j<7;j++){
            float y=41.23f+j*3.81f,r=1.33f-j*.171f;
            Tube(V.up*y,V.up*(y+3.81f),r,j%2==0?0x8b3736:0xd9b49b,microdistrict,12,r-.167f);
        }
        for(int i=0;i<4;i++){
            float y=38.68f+i*5.677f;
            float r=3.61f-i*.736f;
            Tube(V.up*y,V.up*(y+.634f),r,0x594c59,microdistrict,20,-1,true);
        }
        // Maintenance rings and diagonal braces on the transmission mast.
        for(int l=0;l<3;l++){
            float r=3.315f-l*.736f,level=45.021f+l*5.677f;
            Loop(V.up*level,V.right*r,V.forward*r,.099f,0x584251,28);
            for(int j=0;j<12;j++){
                V radial=new V(Mathf.Sin(j*Mathf.PI/6),0,Mathf.Cos(j*Mathf.PI/6));
                Tube(V.up*(level-1.733f)+radial*.557f,V.up*level+radial*r,.084f,0x6b5866,microdistrict,6);
            }
        }
        for(int k=0;k<2;k++){
            float r=k==0?6.91f:5.81f,h=k==0?28.41f:35.37f;
            Loop(V.up*h,V.right*r,V.forward*r,.102f,0x4b4152,44);
            Loop(V.up*(h+.899f),V.right*r,V.forward*r,.064f,0x583d4c,44);
            for(int i=0;i<22;i++){
                float a=i*Mathf.PI/11;
                V dir=new V(Mathf.Cos(a),0,Mathf.Sin(a)),p=V.up*h+dir*r;
                Tube(p,p+V.up*.918f,.063f,0x55454d,microdistrict,6);
                Tube(p,p-.97f*dir-V.up*.13f,.088f,0x605059,microdistrict,6);
                if(k==0)Tube(p,p-dir*3.61f-V.up*3.42f,.128f,0x8b7070,microdistrict,6);
            }
        }
        B(0,68.23f,0,.886f,.867f,.86f,0xff4427,beacon);
        B(0,39.32f,-3.54f,.67f,.75f,.62f,0xff4e26,beacon);
        Finish(false);
        for(int row=0;row<3;row++){
            float z=204+row*55;
            for(int a=-5;a<=5;a++){
                float x=a*54f+R(-5,5);
                float top=R(7,22)+4*row;
                if(a==0)top=R(-3,3)+1.3f*row;
                Microrayon("Ridge-"+row+"-"+a,x,z+R(-6,6),R(-14,14),top,Random.Range(9,15),row==0?8:7,false);
            }
        }
        Microrayon("Reservoir west",-59,167,14,10.1f,14,10,true);
        WaveHouse();
        Microrayon("Reservoir east",41,155,-8,10.97f,12,9,true);
        Microrayon("Reservoir stair",60.8f,139,72,5.22f,6,7,true);
        Microrayon("Reservoir east high",76,129,-16,15.2f,5,12,true);
        Reception();
        Microrayon("Side flats",-47,106,32,-.16f,11,8,true);
        Microrayon("Side flats east",65,101,-24,-1.89f,8,7,true);
        Microrayon("Riverside",-2,178,3,3.76f,14,9,true);
        Microrayon("The kitchens",-19,131,7,-2.09f,9,7,true);
        for(int i=-1;i<=1;i+=2){
            Microrayon("Lane return"+i,34*i,44,i*85,-2.7f,16,6,false);
            Microrayon("Court return"+i,25*i,-8,i*88,7.58f,13,9,false);
        }
        Cinema();
        Microrayon("West courtyard",-78,132,-18,-2.23f,7,6,true);
        LowerCourt(root);
    }
    static void Microrayon(string title,float x,float z,float yaw,float top,int count,int floors,bool close){
        Begin(title,x,0,z,yaw);
        float w=count*3.41f;
        bool atCourt=close && z<140;
        for(int s=-1;s<=1;s+=2){
            float u=s*(w*.5f+.029f);
            B(u,top*.5f-13.98f,-4.779f,.188f,top+28.19f,.399f,0x816463,microdistrict);
            for(int j=0;j<floors;j++){
                float y=top-1.614f-j*2.977f;
                B(u,y,-2.86f,.209f,1.435f,1.259f,0x3c3545,microdistrict);
                B(u+s*.11f,y-.827f,-2.86f,.403f,.111f,1.533f,0xc9a693,microdistrict);
                if((j+count)%5==2)B(u+s*.119f,y,-2.49f,.082f,1.379f,.478f,0xf4bd77,lighted);
            }
            if(close)for(int j=0;j<2;j++){
                float v=s*(w*.5f-1.188f-j*1.303f);
                B(v,top+.479f,-1.92f,.689f,1.027f,.984f,0x725964,microdistrict);
                B(v,top+1.042f,-1.92f,.931f,.153f,1.157f,0x403546,microdistrict);
            }
        }
        int stucco=Pick(0xbcaca4,0xa2989b,0xd3b391,0x9d7573,0xd1c1ba);
        int unlit=Pick(0x333243,0x43394b,0x53404c);
        B(0,top*.5f-14,0,w,top+28,11.6f,stucco,microdistrict);
        B(0,top-.094f,-.164f,w+.578f,.396f,12.56f,0x796a6b,microdistrict);
        for(int j=0;j<count;j++){
            float u=(j-(count-1)*.5f)*3.41f;
            if(j%5==1){
                B(u,top+.654f,.674f,3.36f,1.47f,3.782f,0x9c8787,microdistrict);
                if(close){
                    B(u,top+2.401f,.76f,.086f,2.54f,.086f,dark,microdistrict);
                    V head=new V(u,top+3.424f,.76f);
                    V axis=new V(.894f,.067f,-.403f), boom=new V(.299f,0,.667f);
                    Tube(head-axis*1.05f,head+axis*1.35f,.062f,dark,microdistrict,6);
                    for(int i=0;i<4;i++){
                        V fork=head+axis*(.731f*i-.941f);
                        Tube(fork-boom,fork+boom,.047f,dark,microdistrict,5);
                    }
                }
            }
            if(j%4==2)B(u,top*.5f-13.95f,-6.01f,2.83f,top+27.79f,.51f,0x83625c,microdistrict);
            for(int f=0;f<floors;f++){
                float y=top-1.74f-f*2.998f;
                if(y<-24)break;
                bool lit=R()<.213f;
                int tint=lit?Pick(0xf5bc6f,0xffd080,0xcb7650,0xffe6bb,0x95afcb):unlit;
                if(atCourt && y<courtLevel+1.22f)continue;
                if(atCourt && y<courtLevel+3.94f && (j==1||j==count-2))continue;
                B(u,y,-6.16f,1.942f,1.49f,.38f,tint,lit?lighted:microdistrict);
                if(close){
                    B(u+.236f,y,-6.381f,.127f,1.55f,.145f,0x66565c,microdistrict);
                    if(j%4==2){
                        B(u,y-.731f,-6.671f,2.92f,.883f,1.16f,f==2?0x916669:stucco,microdistrict);
                        B(u,y-1.241f,-6.68f,3.16f,.18f,1.45f,0x726570,microdistrict);
                    }
                    if(j==0||j==count-1){
                        float u2=(j==0?-1:1)*w*.5f;
                        bool stairLit=atCourt && (f==2||f==4&&z>110);
                        B(u2,y,1.491f,.21f,1.47f,1.89f,stairLit?0xffba71:unlit,stairLit?lighted:microdistrict);
                        if(atCourt){
                            B(u2,y,1.73f,.34f,1.532f,.109f,0x76686b,microdistrict);
                            B(u2,y+.39f,1.49f,.34f,.118f,1.94f,0x76686b,microdistrict);
                            B(u2,y-.78f,1.49f,.51f,.104f,2.04f,0xb1a098,microdistrict);
                        }
                    }
                }
            }
        }
        if(atCourt)LowerPortals(w,top);
        Finish(atCourt);
    }
    static void Cinema(){
        Begin("Kosmos",24.8f,.5f,117,7);
        // A shallow copper dome, fan of ribs and recessed lobby.
        B(0,-17.2f,0,48,17.3f,24.1f,0xa39a93,microdistrict);
        B(0,-10.58f,-12.5f,46.9f,3.24f,.931f,0x444155,microdistrict);
        for(int i=-11;i<=11;i++){
            int tint=i< -8||i>7?0x504557:i%4==0?0xc87c59:0xe99a5a;
            B(i*2.1f,-10.43f,-13.03f,1.877f,2.81f,.212f,tint,lighted);
            B(i*2.1f-.943f,-10.68f,-13.24f,.193f,3.42f,.94f,0x51485b,microdistrict);
            B(i*2.1f,-9.92f,-13.164f,2.1f,.12f,.104f,0x51485b,microdistrict);
            if(i%3==0)B(i*2.1f,-10.68f,-13.584f,.31f,3.69f,.44f,0xb9a497,microdistrict);
        }
        B(0,-12.13f,-13.66f,46.94f,.434f,2.76f,0xa39a93,microdistrict);
        CinemaApproach();
        B(0,-8.51f,-.64f,50,.836f,26.18f,0xcab8a6,microdistrict);
        const int slices=36;
        V dome(float a,float t)=>new V(Mathf.Cos(a)*15.1f*Mathf.Cos(t),-8.03f+7.57f*Mathf.Sin(t),Mathf.Sin(a)*10.94f*Mathf.Cos(t));
        for(int i=0;i<slices;i++){
            float a=2*Mathf.PI*i/slices,b=2*Mathf.PI*(i+1)/slices;
            for(int j=0;j<9;j++){
                float t=j*Mathf.PI/18,k=(j+1)*Mathf.PI/18;
                Quad(dome(a,t),dome(a,k),dome(b,k),dome(b,t),i%2==0?0x728085:0x65717d,microdistrict);
                Tube(dome(a,t),dome(a,k),.074f,0xae9173,microdistrict,5);
            }
        }
        B(0,-7.296f,-13.28f,24.43f,.115f,.24f,0x493a48,microdistrict);
        B(0,-5.03f,-13.28f,24.43f,.115f,.24f,0x493a48,microdistrict);
        for(int i=0;i<6;i++){
            float x=(i-2.5f)*3.871f;
            B(x,-6.185f,-13.09f,.135f,4.436f,.235f,0x373746,microdistrict);
            void Stroke(float a,float b,float c,float d){
                Edge(new V(x+a,-6.118f+b,-13.609f),new V(x+c,-6.118f+d,-13.609f),.421f,0x613e51,microdistrict,.303f);
                Edge(new V(x+a,-6.118f+b,-13.826f),new V(x+c,-6.118f+d,-13.826f),.193f,i==2?0xe85943:0xff8953,neon,.106f);
            }
            if(i==0){Stroke(-1,-1.45f,-1,1.45f);Stroke(-1,0,1.13f,1.47f);Stroke(-1,0,1.13f,-1.47f);}
            else if(i==3){
                Stroke(-1.19f,-1.45f,-1.19f,1.45f);Stroke(-1.19f,1.45f,0,-.047f);
                Stroke(0,-.047f,1.19f,1.45f);Stroke(1.19f,1.45f,1.19f,-1.45f);
            }else{
                float angle=i==2||i==5?.624f:0;
                for(int j=0;j<19;j++){
                    float a=angle+(2*Mathf.PI-2*angle)*j/19,b=angle+(2*Mathf.PI-2*angle)*(j+1)/19;
                    Stroke(1.159f*Mathf.Cos(a),1.44f*Mathf.Sin(a),1.159f*Mathf.Cos(b),1.44f*Mathf.Sin(b));
                }
            }
        }
        Finish(false);
    }
}
