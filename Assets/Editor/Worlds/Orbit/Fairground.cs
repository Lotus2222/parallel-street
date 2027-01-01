using UnityEngine;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Meridian {
        const float plaza=-12.45f;
        static V Radius(float u)=>X*Cos(u)+Z*Sin(u);
        static void Band(V centre,V u,V v,float thickness,int c,int tag,int count=64){
            V a=centre+u;
            for(int k=1;k<=count;k++){
                float t=k*(2*PI/count);
                V b=centre+Cos(t)*u+Sin(t)*v;
                Tube(a,b,thickness,c,tag,7);a=b;
            }
        }
        static void FairGarden(){
            Begin("ME sun dial",-2.136f,plaza,78.884f);
            // Brass inlaid rays and concentric terrazzo steps beneath the mobile.
            Tube(Y*(-.04f),Y*.094f,4.182f,0x98542e,stone,68,4.11f,true);
            Tube(Y*.095f,Y*.167f,4.064f,0xfde7bb,stone,68,4.014f,true);
            for(int j=0;j<24;j++){
                float t=PI*j/12;
                Face(Y*.174f+Radius(t)*3.97f,Y*.174f+Radius(t+.099f)*2.12f,
                    Y*.174f+Radius(t-.099f)*2.12f,j%2==0?petrol:oxide,enamel);
            }
            for(int j=0;j<3;j++){
                float r=4.31f+.26f*j;
                Band(Y*.014f,X*r,Z*r,.047f,j==1?oxide:brass,stone);
            }
            Finish();
            for(int s=-1;s<=1;s+=2){
                Begin("ME jet garden "+s,15.2f*s,plaza+.406f,77.22f);
                // Paired water fans tilt into the basins. Tubes taper as the
                // streams break up, individual crests move in the water shader.
                for(int j=-3;j<=3;j++){
                    float x=j*1.897f,peak=1.21f+2.52f*Cos(.453f*j);
                    V p=P3(x,0,.48f);
                    Tube(p-Y*.2f,p+Y*.17f,.369f,cream,stone,12,.292f,true);
                    for(int k=-1;k<=1;k++){
                        V Arc(float t)=>p+P3((.28f*j+k*.61f)*t,.18f*(1-t)+4*t*(1-t)*(peak-.736f*Abs(k)),t*(k==0?-2.12f:1.81f));
                        for(int i=0;i<12;i++)Tube(Arc(i/12f),Arc((i+1)/12f),
                            k==0?.061f:.038f,0xb1eff4,87,5);
                    }
                }
                Finish();
                Begin("ME radial planters "+s);
                for(int j=0;j<5;j++){
                    float x=(7.5f+8.05f*j)*s,z=89.82f+1.8f*Sin(1.61f*j+s);
                    if(s<0)z-=1.83f;
                    V baseP=P3(x,plaza,z);
                    Tray(x,plaza+.35f,z,6.62f,.71f,2.092f,.68f,chalk,stone);
                    for(int b=-4;b<=4;b++){
                        V p=baseP+P3(b*.671f,1.1f,R(-.4f,.4f));
                        Bush(p,new V(.838f,.653f,.617f),Pick(0x326043,0x6b8b44,0x244c35),44,1.08f);
                        Bush(p+Y*.432f,new V(.585f,.23f,.361f),Pick(oxide,0xf39913,0xead655),14,.79f);
                    }
                }
                for(int j=0;j<6;j++){
                    V a=P3(s*(24+j*3.42f),plaza,70.36f+.17f*j*j);
                    float slope=j*.088f;
                    V outwards=Radius(slope);
                    Tube(a,a+Y*3.25f,.085f,petrol,enamel);
                    V c=a+Y*3.24f;
                    Tube(c-Y*.52f,c+Y*.2f,.26f,0xe95823,enamel,32,2.09f,true);
                    Tube(c+Y*.2f,c+Y*.35f,2.11f,cream,enamel,32,.11f,true);
                    for(int k=-1;k<=1;k+=2){
                        V seat=a+Z*k;
                        Box(seat+Y*.46f,outwards*1.06f,Y*.074f,Z*.29f,teal,enamel);
                        for(int h=-1;h<=1;h+=2)Strut(seat+outwards*h*.78f,seat+outwards*h*.78f+Y*.47f,.055f,petrol);
                    }
                }
                Finish();
                for(int j=0;j<5;j++)Palm(s*(6.86f+j*5.64f),67.3f+.675f*j,R(5.7f,8.12f),s*R(-.71f,1.149f),200+10*s+j,plaza);
            }
        }
        static void TerminalApron(){
            Begin("ME observatory walk",0,plaza,0);solid=false;
            // Behind the station, two rows of lamps and a low parterre
            // converge on the elevated entrance of the observatory.
            for(int s=-1;s<=1;s+=2){
                float x=-4.97f+s*4.379f;
                B(x,.042f,111.21f,.417f,.131f,35.093f,teal,enamel);
                for(int i=0;i<(s<0?3:5);i++){
                    float z=96+5.15f*i;
                    V post=P3(x,.072f,z);
                    Tube(post,post+Y*4.69f,.094f,petrol,enamel,8,.067f);
                    Tube(post+Y*4.09f,post+Y*4.279f,.226f,brass,steel,10,.546f,true);
                    Pod(post+Y*4.536f,.535f,.451f,.535f,light,burn,10);
                    Tube(post+Y*4.842f,post+Y*5.048f,.72f,teal,enamel,16,.042f,true);
                    float u=x+s*2.058f;
                    Tray(u,.41f,z,3.291f,.836f,4.563f,1.212f,chalk,stone);
                    for(int k=-1;k<=1;k++){
                        V p=P3(u,1.06f,z+1.113f*k);
                        Bush(p,P3(1.325f,.724f,1.072f),0x28603a,54,1.271f);
                        Bush(p+Y*.613f,P3(.944f,.352f,.912f),i%2==0?0xe66d27:0xe8b83a,28,1.027f);
                    }
                }
            }
            Finish(false);
            Begin("ME arrival ramps");
            for(int s=-1;s<=1;s+=2){
                V a=P3(s*26,plaza+.32f,85),b=a+X*s*29+Y*3+Z*6;
                for(int j=0;j<10;j++){
                    V p=V.Lerp(a,b,j*.1f),q=V.Lerp(a,b,(j+1)*.1f);
                    p.z+=2.14f*Sin(j*PI*.1f);q.z+=2.14f*Sin((j+1)*PI*.1f);
                    Box((p+q)*.5f,(q-p)*.506f,Y*.18f,Z*1.29f,chalk,stone);
                    if(j%3==1)Tube(p,p-Y*(p.y-plaza),.35f,petrol,enamel);
                    for(int k=-1;k<=1;k+=2){
                        V o=Z*k*1.22f;
                        Strut(p+o,p+o+Y,.052f,petrol);
                        Strut(p+o+Y,q+o+Y,.061f,oxide,enamel);
                    }
                }
            }
            Finish();
            Begin("ME turbine lounge",17.1f,plaza,104,166);
            for(int j=-1;j<=1;j++){
                Orbital.Panel(2.117f*j,1.81f,5.084f,2.06f,3.62f,.201f,.19f,brass,steel);
                Orbital.Panel(2.117f*j,1.81f,5.173f,1.909f,3.494f,.124f,.18f,0x213444,glazing);
                B(2.117f*j,1.79f,5.265f,.055f,3.5f,.092f,cream,enamel);
                B(2.117f*j,1.219f,5.278f,1.946f,.133f,.13f,brass,steel);
            }
            Tray(0,3.621f,6.08f,12.01f,.235f,4.316f,2.02f,oxide);
            for(int i=-6;i<=6;i++)Pod(P3(i*.739f,3.485f,7.492f),.101f,.058f,.094f,cream,burn,8);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<4;i++){
                    float dx=s*(6.66f+i*1.04f);
                    V p=P3(dx,0,6+.238f*i);
                    Tube(p,p+Y*(5.15f+i*.93f),.049f,brass,steel);
                    Face(p+Y*(5.15f+i*.93f),p+Y*(3.61f+i*.93f),p+Y*(5.21f+i*.93f)+X*1.66f,i%2==0?teal:oxide,enamel);
                }
                Strut(P3(3.99f*s,0,7),P3(4.69f*s,3.62f,7),.105f,brass);
            }
            Finish();
        }
        static void RailDetails(int j){
            B(0,.288f,0,7.714f,.278f,2.35f,jet,steel);
            for(int s=-1;s<=1;s+=2){
                float u=s*3.49f;
                Orbital.Panel(u,1.48f,-1.467f,1.084f,2.016f,.12f,.128f,petrol,enamel);
                Orbital.Panel(u,1.48f,-1.511f,1.013f,1.95f,.105f,.113f,chalk,enamel);
                Orbital.Panel(u,1.95f,-1.562f,.818f,.878f,.07f,.138f,0x122b33,glazing);
                B(u,1.44f,-1.609f,.042f,1.91f,.034f,jet,enamel);
            }
            Tray(0,2.99f,0,5.84f,.271f,1.851f,.719f,cream);
            for(int i=-3;i<=3;i++)B(i*.54f,3.03f,-.88f,.128f,.165f,.161f,petrol,steel);
            if(j==1)return;
            int front=1-j;
            V nose=X*front*4.19f;
            Pod(nose+Y*1.362f,2.09f,1.186f,1.449f,chalk,enamel,28);
            Pod(nose+Y*1.914f,1.78f,.81f,1.382f,0x19394e,glazing,28);
            Pod(nose+Y*.891f,2.019f,.63f,1.406f,oxide,enamel,28);
            for(int k=-1;k<=1;k+=2){
                V lamp=nose+P3(1.845f*front,1.16f,.583f*k);
                Pod(lamp,.214f,.218f,.193f,brass,steel,12);
                Pod(lamp+X*front*.115f,.158f,.155f,.151f,front>0?cream:oxide,burn,12);
            }
        }
    }
}
