using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static partial class Orbital
    {
        static void Horizon(){
            Random.InitState(25618);
            Begin("OR sky terraces");
            B(0,-19.713f,269,720,3.141f,308,0x487b71,city);
            // Across the valley the low, horizontal apartments give way to
            // slender residential towers with continuous window ribbons.
            for(int side=-1;side<=1;side+=2)for(int j=-3;j<=3;j++){
                float x=side*R(24.5f,33.71f),z=14.32f+j*16.18f;
                if(j==3)z=59.27f;
                float h=R(6.72f,10.8f);
                Blocks(x,z,14.4f,12.42f,h);
                if(j>=2)Gable(x-7.2f*side,z,h,side);
            }
            Blocks(-39,107,21.46f,14.7f,5.67f);
            Blocks(-11.73f,116,17.74f,15.45f,-.24f);
            Blocks(8.745f,125.34f,18.19f,14.74f,2.46f);
            Blocks(47,108,23.14f,15.47f,6.412f);
            for(int i=0;i<5;i++){
                float z=162+i*39.24f;
                for(float x=-1.233f*z;x<z*1.192f;){
                    float w=R(8.16f,20);
                    float y=R(.617f,18.739f)+i*4.77f;
                    if(Mathf.Abs(x)<17)y*=.41f;
                    if(Mathf.Abs(x)>27&&R()<.19f)y+=21;
                    if(i<=1&&R()<.394f)Blocks(x,z+R(-6.718f,7.324f),w,13.546f,y);
                    else Office(x,z,w,y);
                    x+=w+R(1,5);
                }
            }
            for(int i=-96;i<96;i++){
                float y(int j)=>19+22*Mathf.PerlinNoise(j*.104f,7.71f)+8*Mathf.PerlinNoise(j*.56f,17.31f);
                Quad(new V(i*4,-25,376),new V(i*4,y(i),376),new V((i+1)*4,y(i+1),376),new V((i+1)*4,-25,376),0x4e8484,city);
            }
            Finish(false);
            Lookout(-26.76f,157.34f,29.221f,8.546f,0);
            Lookout(-68.49f,147.21f,17.29f,6.38f,1);
            Lookout(48.955f,184.38f,24.645f,7.773f,2);
            DrumTower(31.617f,142.04f,15,7.135f,0);
            DrumTower(42.51f,154.708f,11,6.79f,1);
            DrumTower(-53.925f,143.69f,13,6.861f,2);
            DrumTower(72.56f,153.11f,14,7.24f,3);
            Pavilion();
            Conservatory();
        }
        static void Gable(float face,float z,float top,int side){
            int accent=side>0?sea:cherry;
            B(face-side*.061f,(top-11.764f)*.5f,z+4.212f,.158f,top+11.764f,.95f,accent,gel);
            for(int j=0;j<8;j++){
                float y=top-1.412f-j*3.06f;
                for(int i=-1;i<=1;i++){
                    float along=z-1.16f+i*2.976f;
                    B(face-side*.096f,y,along,.219f,1.995f,2.664f,pearl,gel);
                    B(face-side*.214f,y,along,.08f,1.731f,2.422f,(i+j)%2==0?0x285868:blue,tint);
                    B(face-side*.27f,y,along+.313f,.069f,1.779f,.079f,ivory,gel);
                    if((i+11*j+side)%4==0){
                        for(int k=0;k<4;k++)B(face-side*.306f,y+.716f-.147f*k,along,.17f,.085f,2.421f,almond,gel);
                    }
                }
                Tray(face-side*.339f,y+1.143f,z-1.163f,1.305f,.189f,9.962f,.529f,ivory);
                if((j+side)%3==0){
                    Tray(face-side*.454f,y-.876f,z+.146f,1.158f,.508f,6.7f,.418f,mint);
                    for(int k=0;k<5;k++)Pod(new V(face-side*.796f,y-.621f,z-2.36f+k*1.277f),.39f,.341f,.827f,0x547742,grass,9);
                }
                V a=new V(face-side*.113f,y,z+4.212f);
                Tube(a,a+V.left*side*.123f,.562f,ivory,gel,16,-1,true);
                Tube(a,a+V.left*side*.164f,.414f,ink,tint,16,-1,true);
            }
        }
        static void Blocks(float x,float z,float w,float d,float top){
            int c=Pick(0xe5d3ab,0xf1dfca,0xe8a95c,0xb8d1b7);
            B(x,(top-18)*.5f,z,w,top+18,d,c,city);
            float front=z-d*.5f;
            for(float y=top-1.31f;y>-12.5f;y-=3.06f){
                B(x,y,front-.193f,w*.921f,2.34f,.426f,Pick(ink,blue,lagoon),city);
                B(x,y-.877f,front-.869f,w+.121f,1.043f,.491f,ivory,city);
                B(x,y-1.397f,front-.36f,w+.611f,.279f,1.844f,pearl,city);
                for(int j=-3;j<=3;j++)B(x+j*w*.143f,y,front-.719f,.176f,2.997f,.787f,pearl,city);
                if(R()<.37f)B(x-w*.31f,y-.36f,front-1.18f,w*.224f,.679f,.391f,0x4b7954,city);
            }
            Tray(x,top,z,w+1.226f,.898f,d+2.613f,1.793f,ivory,city,.408f);
            Pod(new V(x,top+.286f,z),w*.29f,2.34f,3.22f,sea,city,14);
        }
        static void Office(float x,float z,float w,float y){
            int c=Pick(0xbadad6,0xf6ddaf,0xe2dbc7,0x81babb,0xb2d3ce);
            B(x,(y-21)*.5f,z,w,y+21,w*.87f,c,city);
            float f=z-w*.435f;
            for(float h=y-1.814f;h>-9;h-=3.526f)B(x,h,f,w*.901f,2.372f,.384f,0x327087,city);
            B(x-w*.235f,(y-16)*.5f,f-.12f,w*.223f,y+18,.879f,c,city);
            B(x,y+.9f,z,w*.667f,1.814f,w*.522f,ivory,city);
        }
        static void Lookout(float x,float z,float height,float radius,int id){
            Begin("OR sky room "+id,x,0,z);
            V At(float y)=>V.up*y;
            float r=radius;
            Tube(At(-16),At(height),r*.289f,pearl,city,20,r*.186f,true);
            for(int i=0;i<3;i++){
                float a=(.25f+i*2)*Mathf.PI/3;
                V d=new V(Mathf.Cos(a),0,Mathf.Sin(a));
                V middle=At(height-12.9f)+d*r*.253f;
                Tube(At(-15)+d*r*.852f,middle,.758f,ivory,city,10,.616f);
                Tube(middle,At(height-.66f)+d*r*.647f,.613f,ivory,city,10,.946f);
            }
            Saucer(At(height-3.343f),r*.543f,.841f,cherry,city);
            Tube(At(height-3.101f),At(height-.366f),r*.447f,ivory,city,28,r*.938f,true);
            Pod(At(height-.561f),r*1.125f,.853f,r*1.125f,pearl,city,36);
            Tube(At(height),At(height+2.693f),r*.881f,0x22516b,city,32,r*1.061f,true);
            for(int i=0;i<32;i++){
                float a=i*Mathf.PI/16;
                V d=new V(Mathf.Sin(a),0,Mathf.Cos(a));
                Edge(At(height)+d*r*.882f,At(height+2.731f)+d*r*1.067f,.102f,pearl,city);
            }
            Saucer(At(height+2.937f),r*1.274f,.749f,ivory,city,44);
            Pod(At(height+3.68f),r*.642f,2.34f,r*.648f,0x399698,city,30);
            Tube(At(height+3.91f),At(height+17.94f),.586f,ivory,city,12,.074f);
            Tube(At(height+6.3f),At(height+8.321f),1.099f,cherry,city,16,.618f);
            Pod(At(height+10.36f),1.637f,.236f,1.63f,mango,city,16);
            Pod(At(height+17.992f),.324f,.322f,.331f,cherry,city,12);
            Finish(false);
        }
        static void DrumTower(float x,float z,int floors,float r,int id){
            Begin("OR acacia towers "+id,x,0,z);
            int accent=id%2==0?cherry:mango;
            for(int i=0;i<floors;i++){
                V a=V.up*(i*2.962f-11.12f);
                float radius=i==floors-1?r*.768f:r;
                Tube(a,a+V.up*2.94f,radius*.867f,0x2c6576,city,22,-1,true);
                Tube(a,a+V.up*.881f,radius,ivory,city,28,radius*1.009f,true);
                if(i%4==0)Tube(a+V.up*.838f,a+V.up*1.098f,radius*1.011f,accent,city,28,-1,true);
                for(int j=0;j<24;j++){
                    float t=j*Mathf.PI/12+i*.045f;
                    V b=a+new V(Mathf.Cos(t),0,Mathf.Sin(t))*radius*.929f;
                    B(b.x,b.y+1.452f,b.z,.14f,2.982f,.138f,pearl,city);
                }
            }
            float y=floors*2.962f-11.12f;
            Pod(V.up*y,r*.914f,.9f,r*.914f,pearl,city,28);
            for(int l=0;l<12;l++){
                float turn=l*Mathf.PI/6;
                V d=new V(Mathf.Cos(turn),0,Mathf.Sin(turn));
                Tube(V.up*(y+.253f)+d*r*.711f,V.up*(y+1.74f)+d*r*.787f,.082f,ivory,city,6);
            }
            Loop(V.up*(y+1.71f),V.right*r*.787f,V.forward*r*.787f,.096f,accent,36);
            if(id%2==0){
                Tube(V.up*(y+2),V.up*(y+7.525f),.179f,pearl,city,12,.041f,true);
                for(int k=0;k<3;k++)Pod(V.up*(y+4.774f+k*.43f),.893f-.204f*k,.136f,.893f-.204f*k,accent,city,18);
            }
            Pod(V.up*(y+.639f),r*.529f,2.829f,r*.529f,sea,city,24);
            for(int s=-1;s<=1;s+=2){
                B(r*.797f*s,(y-12)*.5f,0,r*.491f,y+14,3.261f,ivory,city);
                B(r*.797f*s,(y-12)*.5f,-1.635f,.636f,y+13,.16f,accent,city);
            }
            Finish(false);
        }
        static void Pavilion(){
            Begin("OR lounge",22.13f,-12.312f,99.665f,17);
            Tray(0,.175f,0,27.781f,.526f,16.88f,3.711f,pearl,paving);
            Tray(0,3.685f,.993f,21.36f,6.572f,10.42f,2.117f,lagoon,tint);
            for(int j=-5;j<=5;j++)B(j*1.593f,3.612f,-4.221f,.182f,6.523f,.217f,almond,gel);
            B(0,5.224f,-4.233f,16.1f,.184f,.24f,pearl,gel);
            for(int i=-2;i<=2;i++){
                V a=new V(i*4.46f,.32f,-6.108f);
                for(int j=-1;j<=1;j+=2){
                    float across=(i*4.46f+2*j)/1.24f;
                    float top=7.91f+across*across*.032f-.19f*across*.8f;
                    Tube(a,a+new V(2*j,top-.643f,-1.434f),.161f,ivory,gel,9,.236f);
                }
            }
            for(int i=-12;i<12;i++){
                V P(int a,int s)=>new V(a*1.24f,7.91f+a*a*.032f+.19f*a*s,9.438f*s);
                V a=P(i,-1),b=P(i+1,-1),c=P(i+1,1),d=P(i,1);
                V drop=V.up*.566f;
                Quad(a,d,c,b,ivory,city);Quad(a-drop,b-drop,c-drop,d-drop,almond,city);
                Quad(a,b,b-drop,a-drop,cherry,city);Quad(c,d,d-drop,c-drop,ivory,city);
                if(i==-12)Quad(d,a,a-drop,d-drop,travertine,city);
                if(i==11)Quad(b,c,c-drop,b-drop,travertine,city);
                Edge(a,b,.562f,cherry,gel);Edge(c,d,.562f,ivory,gel);
            }
            Finish();
        }
        static void Conservatory(){
            Begin("OR winter dome",-24.56f,-12.287f,99.551f);
            Tube(V.zero,V.up*2.351f,13.301f,pearl,city,44,13.334f,true);
            V Globe(int i,int j){
                float a=Mathf.PI*i/14.0f+(j%2)*Mathf.PI/28,b=Mathf.PI*j/20;
                return new V(12.94f*Mathf.Cos(a)*Mathf.Cos(b),2.243f+12.94f*Mathf.Sin(b),12.94f*Mathf.Sin(a)*Mathf.Cos(b));
            }
            for(int i=0;i<28;i++)for(int j=0;j<10;j++){
                V a=Globe(i,j),b=Globe(i+1,j),c=Globe(i+1,j+1),d=Globe(i,j+1);
                int col=Pick(0x37817d,0x428c94,0x428d91);
                Face(a,j%2==0?d:c,b,col,tint);if(j<9)Face(j%2==0?b:a,d,c,col,tint);
                Edge(a,b,.103f,pearl,gel);Edge(a,d,.093f,pearl,gel);
                if(j<9)Edge(j%2==0?d:c,j%2==0?b:a,.087f,pearl,gel);
            }
            Loop(V.up*2.418f,V.right*13.161f,V.forward*13.161f,.197f,mango,45);
            Finish(false);
        }
    }
}
