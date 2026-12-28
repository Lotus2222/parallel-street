using UnityEngine;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Meridian {
        static void WorkshopDistrict(){
            var state=Random.state;
            Random.InitState(192603);
            // Three depths, kept low enough for the clock, stack and tower
            // to read separately from the upper walk.
            for(int i=0;i<2;i++){
                Begin("DM outskirts "+i,0,campus,0);solid=false;
                for(int j=-12;j<=12;j++){
                    float x=18.5f*j+7.02f*i,z=155+34*i+R(-6,6);
                    float h=R(10,24)+i*4;
                    if(j%4==2||j%6==-3)h+=R(4,13);
                    if(i==0&&j%3!=0){
                        float w=R(11,15.5f);
                        B(x,h*.5f,z,w,h,11,0xcaaf93,render);
                        B(x,h*.52f,z-5.536f,w-.8f,h-.97f,.175f,0x675548,159);
                        int tile=Pick(0x643427,0x903d22,0x804331);
                        for(int s=-1;s<=1;s+=2){
                            Box(P3(x,h+1.975f,z+s*2.872f),X*(w*.5f+.38f),Y*.228f,Z*2.976f-Y*(s*2.114f),tile,render);
                            float side=x+s*w*.5f;
                            Face(P3(side,h,z-5.5f),P3(side,h+4,z),P3(side,h,z+5.5f),0xb19b76,render);
                            B(x+s*w*.249f,h+3.721f,z+s*1.411f,1.214f,4.947f,.95f,0x773820,brickwork);
                        }
                        for(int l=1;l<h/3.7f;l++)B(x,l*3.7f,z-5.6f,w+.15f,1.37f,.32f,0xc2a488,render);
                    }
                }
                Finish(false);
                Begin("DM foundries "+i);solid=false;
                for(int j=-12;j<=12;j++){
                    if(i==0&&j%3!=0)continue;
                    HorizonBlock(18.5f*j+7.02f*i,155+34*i+R(-6,6),R(14,28)+i*5,R(12,16),j+15+i,true);
                }
                Finish(false);
            }
            Begin("DM high street");solid=false;
            for(int i=-9;i<=9;i++)
                HorizonBlock(i*16.8f,-57+R(-5,5),R(16,31),R(11,15),i+11,true);
            for(int side=-1;side<=1;side+=2){
                for(int i=0;i<15;i++){
                    float z=-32+11.64f*i;
                    HorizonBlock(side*(93+R(-3,3)),z,R(13,32),R(16,21),i+3,true);
                    HorizonBlock(side*128,z+4.52f,R(17,41),R(18,23),i+5,true);
                }
            }
            Finish(false);
            ClockWorks();
            WaterTank();
            Begin("DM power and heat",0,campus,0);solid=false;
            Stack(-56,128,35.2f,1.54f);
            Stack(-11.92f,138,43.54f,2.07f);
            Stack(-17.52f,135,34.94f,1.41f);
            Stack(67.8f,110,34.37f,1.443f);
            Stack(-41,-36,37.876f,1.671f);
            Stack(4.87f,-46,42.44f,1.844f);
            Finish(false);
            Mill(-53.32f,101.49f,5,14.84f,6);
            Mill(-5.25f,116.8f,4,14.2f,0);
            Mill(49.4f,103.34f,6,16.6f,-7);
            Mill(1.7f,-31.62f,5,17.4f,180);
            for(int s=-1;s<=1;s+=2)PrintPavilion(s);
            DyeYard();
            Random.state=state;
        }
        static void DyeYard(){
            // Continue the paving under the bridge into a service court. The
            // sightline through the two piers ends at a set of loading doors.
            Begin("DM dyehouse court",0,campus,0);solid=false;
            B(11.22f,.009f,106.28f,16.48f,.092f,50.088f,0xb18d72,156);
            for(int side=-1;side<=1;side+=2){
                float x=10.65f+side*2.72f;
                B(x,.064f,96.92f,.176f,.035f,26.214f,0x5e5244,140);
                B(x+side*1.58f,.223f,88.179f,2.316f,.422f,7.783f,0x88391e,brickwork);
                for(int k=0;k<11;k++)
                    Bush(P3(x+side*1.58f,.688f,84.995f+.621f*k),P3(1.15f,.567f,.662f),Pick(0x3d5429,0x49641c),36,.928f);
                for(int j=0;j<3;j++){
                    V a=P3(x+side*(1.532f+j*.816f),.074f,103.962f+6.442f*j);
                    Grove(a,7.822f+j*1.865f,j==1,Pick(0x765324,0x6d8528,0x40592a));
                    B(a.x,.23f,a.z,2.754f,.489f,3.321f,0x883e29,brickwork);
                    for(int k=-1;k<=1;k++)
                        Bush(a+Y*.574f+Z*k,P3(1.282f,.603f,1.231f),0x56672b,52,1.076f);
                }
                V post=P3(x,.072f,91.48f);
                Tube(post,post+Y*2.711f,.059f,soot,iron);
                Pod(post+Y*2.916f,.247f,.247f,.247f,0xf1dcb9,bulb);
            }
            B(23.77f,4.052f,113.44f,17.471f,8.13f,7.547f,0x9b4724,brickwork);
            B(23.77f,6.883f,109.591f,16.487f,1.731f,.163f,0x28383c,159);
            B(23.77f,8.137f,113.44f,18.33f,.239f,8.343f,soot,iron);
            B(23.77f,4.423f,108.771f,18.01f,.21f,2.867f,creamWhite,render);
            for(int k=-1;k<=1;k++){
                float x=23.77f+5.41f*k;
                B(x,1.912f,109.61f,4.589f,3.92f,.236f,soot,iron);
                for(int j=-5;j<=5;j++)B(x+.39f*j,1.862f,109.454f,.363f,3.703f,.129f,k==0?oxideRed:0x355458,plank);
                B(x,2.738f,109.374f,3.84f,.965f,.121f,0x232829,159);
            }
            // Roof of an older industrial building beyond the new school.
            V basePt=P3(33,0,143.09f);
            B(basePt.x,14.55f,basePt.z,7.877f,29.15f,7.89f,0xa45739,brickwork);
            for(int k=-1;k<=1;k++)B(basePt.x+2.08f*k,25.91f,basePt.z,1.233f,4.437f,8.06f,0x2c3636,159);
            B(basePt.x,29.185f,basePt.z,8.632f,.762f,8.625f,0xe7d9be,render);
            Tube(basePt+Y*29.494f,basePt+Y*34.153f,6.442f,0x583327,iron,4,1.011f,true);
            Tube(basePt+Y*34.062f,basePt+Y*36.87f,1.006f,0x36322c,iron,8,-1,true);
            Tube(basePt+Y*36.75f,basePt+Y*40.76f,1.326f,0x443125,iron,8,.014f,true);
            Finish(false);
        }
        static void Stack(float x,float z,float h,float r){
            V o=P3(x,0,z);
            Tube(o,o+Y*h,r*1.29f,0x903d27,brickwork,20,.69f*r,true);
            for(int i=0;i<9;i++){
                float a=.28f+i*.09f;
                Tube(o+Y*h*a,o+Y*(h*a+.17f),r*(1.335f-a*.6f),soot,iron,20);
            }
            Tube(o+Y*(h-1.74f),o+Y*(h-.25f),r*.802f,0xb75735,brickwork,20,-1,true);
            Tube(o+Y*(h-.35f),o+Y*h,.88f*r,soot,iron,20,-1,true);
            for(int s=-1;s<=1;s+=2)
                Strut(o+X*(s*.31f)-Z*(r*1.33f),o+X*(s*.31f)+Y*h-Z*(r*.848f),.043f,soot,iron);
            for(float u=5;u<h;u+=.68f)
                B(x,u,z-r*(1.33f-.482f*u/h),.731f,.061f,.124f,soot,iron);
        }
        static void WaterTank(){
            Begin("DM reservoir",-29.454f,campus+4.76f,117.82f,13);solid=false;
            const int n=10;
            for(int i=0;i<n;i++){
                V a=Radius(2*PI*i/n),b=Radius(2*PI*(i+1)/n);
                Strut(a*5.496f-Y*4.76f,a*4.08f+Y*23.85f,.263f,soot,iron);
                for(int j=0;j<4;j++){
                    V c=a*(5.26f-.295f*j)+Y*5.96f*j,d=b*(4.965f-.295f*j)+Y*5.96f*(j+1);
                    Strut(c,d,.069f,soot,iron);
                    Strut(b*(5.26f-.295f*j)+Y*5.96f*j,a*(4.965f-.295f*j)+Y*5.96f*(j+1),.069f,soot,iron);
                    Strut(c,b*(5.26f-.295f*j)+Y*5.96f*j,.169f,soot,iron);
                }
            }
            Tube(-Y*4.76f,Y*23.31f,1.171f,0x6b4937,iron,16);
            Tube(Y*20,Y*24,1.162f,0x603c2b,iron,32,5.214f);
            Tube(Y*23.794f,Y*30.447f,5.198f,0xb8542d,brickwork,40,-1,true);
            Tube(Y*23.59f,Y*24,6.074f,soot,iron,40,-1,true);
            for(int i=0;i<4;i++)Tube(Y*(24.247f+1.984f*i),Y*(24.454f+1.984f*i),5.326f,soot,iron,40);
            for(int i=0;i<36;i++){
                V a=Radius(i*PI/18);
                Strut(a*5.921f+Y*24,a*5.921f+Y*25.217f,.063f,soot,iron);
                Strut(a*5.22f+Y*24,a*5.22f+Y*30.47f,.077f,0x703523,iron);
            }
            Band(Y*25.217f,X*5.921f,Z*5.921f,.068f,soot,iron);
            Tube(Y*30.26f,Y*30.76f,5.86f,0x563729,iron,40,-1,true);
            Tube(Y*30.68f,Y*33.529f,5.842f,0x393633,iron,40,.85f,true);
            Tube(Y*33,Y*34.596f,.874f,0xad5637,brickwork,16,-1,true);
            Tube(Y*34.58f,Y*35.21f,1.184f,soot,iron,16,.105f,true);
            Tube(Y*35,Y*37.59f,.076f,soot,iron);
            Finish(false);
        }
        static void ClockWorks(){
            Begin("DM municipal clock",15.45f,campus,124.16f,-11);solid=false;
            B(0,14.47f,0,10.57f,28.97f,9.1f,0x9c4b32,brickwork);
            B(0,13.64f,0,8.66f,25.72f,9.26f,0x393c39,159);
            for(int k=-2;k<=2;k++)B(k*1.861f,13.55f,0,.421f,26.93f,9.601f,0x964536,brickwork);
            for(int s=-1;s<=1;s+=2){
                B(s*5.328f,13.64f,0,.143f,25.45f,7.34f,0x423e39,159);
                for(int k=-1;k<=1;k++)B(s*5.344f,13.55f,k*2.038f,.435f,26.93f,.56f,0x9e4a33,brickwork);
            }
            B(0,29.93f,0,11.1f,8.55f,9.914f,0xeadbc1,render);
            B(0,25.77f,0,11.374f,.516f,10.33f,0x762f1a,brickwork);
            B(0,34.458f,0,11.98f,.547f,10.737f,soot,iron);
            B(-1.277f,35.66f,1,6.295f,2.311f,6.31f,0x984632,brickwork);
            B(-1.277f,36.88f,1,6.813f,.279f,6.824f,soot,iron);
            for(int face=0;face<2;face++){
                V n=face==0?-Z:-X,right=face==0?X:-Z;
                V o=Y*30.115f+n*(face==0?4.974f:5.566f);
                Tube(o,o+n*.158f,3.661f,soot,iron,48,-1,true);
                Tube(o+n*.15f,o+n*.241f,3.319f,creamWhite,render,48,-1,true);
                o+=n*.284f;
                for(int i=0;i<12;i++){
                    V v=right*Sin(i*PI/6)+Y*Cos(i*PI/6);
                    Strut(o+v*2.572f,o+v*3.11f,.123f,soot,iron);
                }
                Strut(o-right*1.504f+Y*.719f,o,.202f,soot,iron);
                Strut(o,o+right*1.237f+Y*2.116f,.147f,soot,iron);
                Tube(o,o+n*.153f,.307f,oxideRed,iron,12,-1,true);
            }
            Finish(false);
        }
        static void Mill(float x,float z,int bays,float h,float yaw){
            Begin("DM sawtooth "+x,x,campus,z,yaw);solid=false;
            float w=bays*7.2f;
            B(0,h*.5f,0,w,h,13.2f,0x924931,brickwork);
            for(int j=0;j<bays;j++){
                float a=(j+.5f)*7.2f-w*.5f;
                B(a,h*.516f,0,6.48f,h-2.43f,13.35f,0x373e40,159);
                for(int k=0;k<3;k++)B(a,h*(.125f+k*.295f),0,6.98f,.742f,13.612f,0x883e22,brickwork);
                for(int k=-1;k<=1;k++)B(a+k*1.625f,h*.51f,0,.135f,h-.281f,13.541f,soot,iron);
                for(int s=-1;s<=1;s+=2){
                    Face(P3(a-3.6f,h,6.6f*s),P3(a+2.02f,h+4.03f,6.6f*s),P3(a+3.6f,h,6.6f*s),0x924331,brickwork);
                    B(a-3.6f,h*.505f,6.714f*s,.621f,h+.504f,.4f,0x8e4025,brickwork);
                    B(a+1.461f,h+1.673f,6.613f*s,1.838f,1.22f,.163f,0x3b3940,159);
                }
                Box(P3(a-.792f,h+2.062f,0),X*2.856f+Y*2.03f,Y*.138f,Z*7.07f,soot,iron);
                Box(P3(a+2.814f,h+2.007f,0),X*.845f-Y*2.057f,Y*.123f,Z*6.86f,0x41606b,159);
                for(int t=-3;t<=3;t++)Strut(P3(a+2.01f,h+4.11f,t*2.252f),P3(a+3.76f,h,t*2.252f),.086f,soot,iron);
            }
            B(0,h-.243f,0,w+.646f,.454f,13.969f,0xd0bc9d,render);
            Finish(false);
        }
        static void PrintPavilion(int s){
            // Long print works flank the line. An arcade shields the streetcar
            // turning points beyond the end of the campus.
            Begin("DM print court "+s,0,campus,0);solid=false;
            B(s*64,.075f,65.36f,76,.19f,18.77f,0xa38a74,156);
            B(s*61,.059f,82.49f,75,.178f,8.029f,0xc1b1a0,156);
            B(s*64,9.996f,74.344f,27.9f,7.826f,20.62f,0xa85031,brickwork);
            B(s*64,10.617f,74.352f,28.128f,4.883f,19.47f,0x3f4b4f,159);
            B(s*64,14.064f,74.344f,28.39f,.564f,21.27f,soot,iron);
            for(int i=0;i<6;i++){
                B(s*64,4.193f,64.912f+i*3.192f,27.89f,8.414f,.934f,0x9a492f,brickwork);
                B(s*64,10.62f,64.912f+i*3.192f,28.5f,5.129f,.371f,0xa75032,brickwork);
            }
            B(s*64,3.21f,67.366f,28.05f,6.574f,11.071f,0x733928,brickwork);
            for(int i=0;i<7;i++){
                V u=P3(s*(26.85f+(i%2)*4.388f),.184f,56.443f+2.861f*i);
                if(i!=4)Grove(u,R(6.4f,10.25f),i%3!=0,Pick(0x40602c,0x667f2e,0x947e29));
            }
            for(int i=0;i<4;i++)Grove(P3(s*(36.79f+i*3.721f),.125f,80.71f+i*.799f),R(8f,12f),i%3==0,0x526f2c);
            Finish(false);
            Begin("DM exhibition hall "+s,37.7f*s,campus,58.107f,s<0?90:-90);solid=false;
            B(0,7.68f,-5.27f,28,15.407f,10.01f,creamWhite,render);
            for(int k=0;k<4;k++){
                float y=2.13f+3.52f*k;
                B(0,y,-5.174f,28.21f,2.502f,10.216f,0x2c4146,159);
                for(int i=-9;i<=9;i++)
                    B(1.433f*i,y,-.062f,.106f,2.573f,.192f,soot,iron);
                B(0,y-1.378f,-5.165f,28.43f,.349f,10.692f,k==0?oxideRed:creamWhite,render);
                for(int i=-3;i<=3;i++)B(0,y,i*1.325f-5.171f,28.376f,2.506f,.088f,soot,iron);
            }
            B(0,15.518f,-5.17f,28.87f,.338f,10.961f,soot,iron);
            B(s*6.917f,17.238f,-5.111f,12.16f,3.431f,8.61f,0x934627,brickwork);
            B(s*6.917f,17.507f,-5.075f,12.411f,1.553f,8.778f,0x26383f,159);
            B(s*6.917f,19.12f,-5.075f,12.72f,.32f,9,soot,iron);
            B(-6.93f*s,8.196f,.412f,8.613f,16.451f,1.034f,creamWhite,render);
            V mark=P3(-6.93f*s,11.41f,.949f);
            Tube(mark,mark+Z*.116f,3.01f,s==1?ochre:oxideRed,iron,52,-1,true);
            if(s>0){
                for(int k=0;k<4;k++){
                    float r=1.28f+k*.586f;
                    Band(mark+X*.664f-Y*.944f+Z*.167f,X*r,Y*r,.113f,k==1?oxideRed:soot,iron);
                }
                Box(mark-X*1.411f-Y*1.382f+Z*.311f,X*.511f+Y*.379f,Y*2.041f-X*1.513f,Z*.071f,ultra,iron);
            }else for(int i=0;i<4;i++){
                B(-6.93f*s+(i-1.5f)*1.348f,9.117f,1.189f,1.102f,4.612f,.174f,i==3?ultra:soot,iron);
            }
            Letters(s<0?"DRUCK":"BUEHNE",P3(-6.93f*s,5.35f,1.148f),1.183f,soot,iron,1.18f);
            B(-6.93f*s,3.582f,1.443f,9.513f,.23f,3.145f,oxideRed,iron);
            B(-6.93f*s,1.831f,.991f,5.341f,3.656f,.276f,0x37484b,159);
            Finish(false);
        }
    }
}
