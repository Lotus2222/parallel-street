using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Reverie(){
            // The pool continues past the first arcade, under a fading aqueduct.
            for(int layer=0;layer<2;layer++){
                float z=153+58*layer,y=26+layer*19;
                for(int j=-8;j<=8;j++){
                    float x=j*26+layer*13;
                    B(x-13,y*.5f,z,2.82f,y,7.56f,0x9773bd,wall);
                    BathArch(At(x,y,z),13,14,2.81f,7.52f,0xd98fba,wall);
                    B(x,y+15.34f,z,26,1.417f,7.64f,creamLight,wall);
                    for(int k=-2;k<=2;k++)B(x+k*5.2f,y+17,z-3.55f,.32f,2.29f,.33f,paper,wall);
                    B(x,y+18.07f,z-3.54f,26,.36f,.36f,paper,wall);
                }
            }
            for(int j=-6;j<=6;j++){
                float x=j*18-9;
                B(x,12,117,2.83f,.846f,6.56f,paper,wall);
                B(x,.73f,117,3.42f,1.61f,6.56f,0xda979a,tiles);
                B(x+9,23.92f,117,18,1.342f,6,0xffc5be,wall);
                for(int l=0;l<6;l++)B(x+3*l,25.594f,114.21f,.139f,2.084f,.147f,paper,rail);
                B(x+9,26.61f,114.21f,18,.17f,.154f,paper,rail);
                if(j%2==0)continue;
                for(int s=-1;s<=1;s+=2)
                    Tube(At(x+s*4.312f,1,113.99f),At(x+s*4.312f,22,113.99f),.065f,paper,rail);
            }
            for(int s=-1;s<=1;s+=2)for(int j=0;j<6;j++){
                float x=s*(32+1.62f*j),z=57+j*10;
                B(x,.07f,z,8,1.091f,9.961f,0xfdccbf,tiles);
                B(x,4.42f,z,1.482f,8.458f,3.1f,0xf3bece,wall);
                B(x,8.794f,z,8.71f,.448f,10,0xffefe6,tiles);
                for(int l=-2;l<3;l++)B(x-s*3.84f,9.699f,z+l*2,.089f,1.401f,.097f,0xfa8d98,rail);
                B(x-s*3.84f,10.371f,z,.082f,.095f,10,0xfa8d98,rail);
            }
        }
        static void VerticalCity(){
            // Capsules hang from a continuous service core. The box girders
            // terminate at setbacks reserved between neighbouring towers.
            for(int row=0;row<2;row++){
                float pitch=row==0?19.4f:23;
                for(int j=-5;j<=5;j++){
                    float x=j*pitch+(row==0?0:6),z=row==0?99:139;
                    int n=row==0?new[]{9,14,8,12,8,6,11,15,9,7,12}[j+5]:Random.Range(12,22);
                    float top=3.14f*n;
                    int accent=(j+row)%3==0?0xc26b39:0x55676e;
                    B(x,top*.5f+1.5f,z+4,7.84f,top+3,8.32f,0x858987,stone);
                    B(x,top+3.14f,z+4,8.48f,.34f,8.85f,lead,rail);
                    for(int s=-1;s<=1;s+=2){
                        float a=x+s*4.089f;
                        B(a,top*.5f,z+3,1.061f,top,6.616f,0x485255,rail);
                        Tube(At(a,0,z-.422f),At(a,top+3.27f,z-.422f),.265f,accent,rail,10,-1,true);
                        for(int f=0;f<n;f++){
                            B(a,1.6f+f*3.14f,z-.351f,1.363f,.306f,1.222f,0x9a9f96,rail);
                            B(a+s*.567f,1.674f+f*3.14f,z+3.6f,.162f,1.378f,4.869f,0x273847,pane);
                        }
                    }
                    for(int f=0;f<n;f++){
                        float y=1.74f+f*3.14f;
                        bool deck=(f==2||f==6||f==11);
                        B(x,y-1.45f,z-.85f,10.99f,.291f,6.63f,0x3d474f,rail);
                        if(row==0&&f<2)continue;
                        if(deck){
                            B(x,y,z-.78f,10.53f,2.717f,5.693f,0x384b58,pane);
                            for(int m=-4;m<=4;m++)B(x+1.28f*m,y,z-3.64f,.112f,2.68f,.211f,0x909494,rail);
                            B(x,y-1.069f,z-3.672f,10.588f,.455f,.29f,accent,rail);
                        }else for(int m=-1;m<=1;m++){
                            float u=x+3.212f*m,v=z-4.132f-(R()<.43f?.893f:.18f);
                            B(u,y,z-.253f,2.913f,2.814f,3.05f,0x4a5354,rail);
                            if((m+f+17+j)%10!=0)Capsule(At(u,y,v),false,4*f+m+j);
                            else for(int s=-1;s<=1;s+=2)Edge(At(u-1.34f,y+s*1.354f,z-1.84f),At(u+1.34f,y-s*1.354f,z-1.84f),.153f,accent);
                        }
                    }
                    for(int k=-1;k<=1;k++){
                        B(x+k*2.17f,top+3.96f,z+3,1.92f,1.375f,3.152f,0x647071,rail);
                        B(x+k*2.17f,top+4.712f,z+3,1.954f,.157f,3.228f,0xb0b5b1,rail);
                    }
                    if(j%2==0)Tube(At(x,top+4,z+3),At(x,top+9,z+3),.092f,lead,rail,6,.049f);
                    if(j<5){
                        float y=8.028f;
                        B(x+pitch*.5f,y,z+2,pitch-8.91f,2.671f,4.569f,terracotta,rail);
                        B(x+pitch*.5f,y,z-.263f,pitch-9.361f,1.473f,.191f,lead,pane);
                        for(int l=0;l<9;l++)B(x+5.03f+(pitch-10.06f)*l/8,y,z-.372f,.121f,1.611f,.112f,0xb0a693,rail);
                    }
                }
            }
        }
        static void GardenCity(){
            for(int j=-5;j<=5;j++){
                if(j==0)continue;
                float x=j*21.36f,z=96+Abs(j)*1.47f+R(0,3)+(j==1?3.76f:0);
                int n=new[]{6,5,8,4,5,0,4,6,4,7,5}[j+5];
                for(int f=0;f<n;f++){
                    float y=f*3.326f,d=z+f*1.056f;
                    int c=(j+f)%4==3?0xc79253:j%3==-1?0x9fbb9b:j%3==1?0xe4b481:0xf0e9ce;
                    B(x,y+1.581f,d+5,18.31f,3.34f,10,c,wall);
                    B(x,y+.021f,d+3.611f,19.21f,.319f,13.758f,0xe3e6cf,wall);
                    B(x,y-.109f,d-3.27f,19.216f,.239f,.198f,bottle,rail);
                    bool door=f==0;
                    for(int l=-4;l<=4;l++){
                        float u=x+1.941f*l;
                        B(u,y+1.544f,d-.036f,1.748f,2.573f,.175f,(l+f)%5==2?0x97b5a3:0x446a76,pane);
                        B(u,y+2.201f,d-.139f,1.809f,.091f,.112f,0x834c29,rail);
                        B(u+.88f,y+1.567f,d-.147f,.12f,2.91f,.26f,0xae7235,oak);
                        if((l%3==0||Abs(l)==4)&&(!door||l!=0))Tube(At(u,y,d-1.77f),At(u,y+3.33f,d-1.77f),.123f,0xb87f44,oak);
                        if(l==0&&door)continue;
                        bool garden=(l+7+f+j)%4!=0;
                        if(garden){
                            int col=Pick(0x4b722d,0x668837,0x71973c,0x345c34);
                            B(u,y+.409f,d-2.733f,1.911f,.496f,.896f,0x926031,oak);
                            Bush(At(u,y+.841f,d-2.77f),At(.86f,.316f,.437f),col,58,1.986f);
                            if(f>0&&(l+f*j)%3==1)Fall(At(u,y+.761f,d-3.267f),col,1.742f,7);
                            if((f+l+5)%5==0)LowerTree(At(u,y+.579f,d-2.71f),2.371f,col);
                        }
                        for(int t=0;t<3;t++)B(u+.647f*(t-1),y+.637f,d-3.203f,.046f,1.09f,.055f,bottle,rail);
                        B(u,y+1.161f,d-3.205f,1.943f,.084f,.119f,bottle,rail);
                    }
                    if(door){
                        B(x,1.588f,d-.218f,2.832f,3.27f,.276f,bottle,rail);
                        B(x,1.414f,d-.374f,2.42f,2.723f,.151f,0x365553,pane);
                        B(x,1.432f,d-.472f,.086f,2.796f,.079f,paper,rail);
                        B(x,2.954f,d-1.732f,4.135f,.169f,3.614f,0x926331,oak);
                        for(int s=-1;s<=1;s+=2)Tube(At(x+s*1.676f,0,d-2.693f),At(x+s*1.676f,2.956f,d-2.693f),.105f,bottle,rail,9);
                    }
                    for(int s=-1;s<=1;s+=2)for(int k=0;k<3;k++){
                        B(x+s*9.16f,y+1.543f,d+1.88f+k*2.956f,.104f,2.426f,2.37f,0x4f767e,pane);
                        B(x+s*9.24f,y+1.575f,d+1.86f+k*2.956f,.131f,2.51f,.132f,bottle,rail);
                    }
                }
                float h=n*3.326f,front=z+n*1.056f;
                B(x,h,front+2.391f,19.151f,.346f,13.383f,paper,wall);
                for(int l=-4;l<=4;l++){
                    float u=x+2.28f*l;
                    Edge(At(u,h+.277f,front-3.412f),At(u,h+.283f,front+.277f),.229f,bottle,rail);
                    Edge(At(u,h+.281f,front+.215f),At(u,h+1.579f,front-3.411f),.093f,bottle,rail);
                    Edge(At(u,h+.339f,front-3.391f),At(u,h+1.57f,front-3.391f),.128f,bottle,rail);
                }
                B(x,h+1.502f,front-3.387f,18.391f,.151f,.149f,bottle,rail);
                SolarRoof(At(x,h+1.086f,front-1.532f),18.253f,4.11f,10);
                for(int l=0;l<6;l++)LowerTree(At(x-7.61f+l*2.941f,h+.09f,front+4.71f),R(2.3f,4.6f),Pick(0x347347,0x7d9c3c));
            }
            Commons();
            for(int j=-7;j<=7;j++){
                int count=Random.Range(3,7)+(j%3==0?2:0);
                float x=j*22.611f,z=190+R(-7,12);
                for(int f=0;f<count;f++){
                    float y=6.32f*f,r=8.47f-.491f*f;
                    Disc(At(x,y+3.14f,z),r,6.371f,0x457684,pane,22);
                    for(int l=0;l<20;l++){
                        V v=At(x,y+3.11f,z)+Polar(l*tau/20)*r;
                        B(v.x,v.y,v.z,.247f,6.33f,.241f,porcelain,stone);
                    }
                    Disc(At(x,y+6.014f,z),r+1.847f,.712f,paper,wall,24);
                    Disc(At(x,y+6.561f,z),r+1.422f,.81f,0x488043,hedge,24);
                }
            }
        }
    }
}
