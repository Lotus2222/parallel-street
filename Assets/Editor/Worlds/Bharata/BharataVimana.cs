using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Bharata {
        const float courtY=-3.86f;
        // The sanctuary is axially behind the pool. Each tala has a recessed
        // gallery, a shadow line, a projecting cornice and its own roof shrines.
        static void Rooflet(V p,float w,float h,float d,bool detailed){
            Block(p+Y*h*.09f,w,h*.18f,d,caramel);
            Block(p+Y*h*.31f,w*.88f,h*.325f,d*.84f,sand);
            Block(p+Y*h*.492f,w*1.09f,h*.113f,d*1.05f,buff);
            Course(p+Y*h*.546f,w,h*.248f,d,.205f*d,honey);
            Course(p+Y*h*.789f,w-d*.398f,h*.143f,d*.602f,.136f*d,ocher);
            if(detailed){
                Kudu(p+Y*h*.591f+Z*d*.584f,h*.259f,sand,false);
                for(int j=-1;j<=1;j+=2)Block(p+X*j*w*.357f+Y*h*.311f+Z*d*.444f,w*.062f,h*.331f,d*.123f,honey);
            }
            Tube(p+Y*h*.911f,p+Y*h*1.169f,h*.112f,caramel,sandstone,6,h*.04f,true);
        }
        static void Tower(V basePoint,bool main){
            float[] heights={0,4.86f,8.16f,11.04f,13.59f,15.88f,17.85f};
            for(int i=0;i<6;i++){
                float w=16.2f-2.09f*i,h=heights[i+1]-heights[i];
                V p=basePoint+Y*heights[i];
                int c=Shade(i==0?honey:ocher,.064f);
                Block(p+Y*h*.41f,w,h*.844f,w,Tone(c,.842f));
                Block(p+Y*h*.079f,w+.46f,h*.151f,w+.46f,c);
                Course(p+Y*h*.146f,w+.641f,h*.082f,w+.641f,.257f,c);
                int n=Max(3,8-i);
                float bay=w/n;
                for(int side=0;side<4;side++){
                    V f=side==0?Z:side==1?X:side==2?-Z:-X,u=V.Cross(Y,f);
                    bool front=side==0;
                    for(int j=0;j<=n;j++){
                        V a=p+u*(bay*(j-n*.5f))+f*(w*.496f)+Y*(.21f*h);
                        Block(a+Y*.296f*h,.428f,.592f*h,.43f,Shade(sand));
                        Block(a+Y*.492f*h,.589f,.126f*h,.565f,c);
                        if(j==n)continue;
                        V b=a+u*.5f*bay;
                        Block(b+Y*h*.29f,bay*.6f,h*.58f,bay*.6f,honey);
                        if(front&&main){
                            V t=b+Z*(bay*.32f);
                            if(i==0&&(j==2||j==5))Sri(t,.97f,false);
                            else{
                                Block(t+Y*h*.22f,bay*.425f,h*.429f,.149f,caramel);
                                LotusWheel(t+Y*h*.229f+Z*.099f,Min(.396f,h*.16f),9,sand);
                            }
                            Kudu(t+Y*h*.521f+Z*.092f,h*.136f,buff,i<3);
                        }
                    }
                    if(main&&front){
                        for(int j=0;j<n*3;j++)Block(p+u*((j+.5f-n*1.5f)*bay/3)+Y*h*.831f+f*(w*.5f+.471f),.221f,.289f,.39f,sand);
                    }
                }
                Block(p+Y*h*.799f,w+1.202f,.121f*h,w+1.202f,caramel);
                Block(p+Y*h*.854f,w+1.427f,.069f*h,w+1.427f,sand);
                Course(p+Y*h*.878f,w+1.599f,h*.119f,w+1.599f,.312f,Shade(ocher));
                Block(p+Y*h*.999f,w+1.084f,.094f,w+1.084f,buff);
                int count=i<3?5:3;
                float unit=Min(2.16f,w/count*.774f);
                for(int j=0;j<count;j++){
                    float x=(w-.658f)*(j/(float)(count-1)-.5f);
                    bool mid=j==count/2;
                    Rooflet(p+X*x+Y*h+Z*(w*.5f-.229f),unit*(mid?1.39f:.888f),unit*(mid?.784f:.672f),unit*.699f,main);
                    if(j>0&&j<count-1)for(int s=-1;s<=1;s+=2)Rooflet(p+Z*x+Y*h+X*s*(w*.5f-.191f),unit*.69f,unit*.646f,unit*.739f,false);
                }
            }
            V cap=basePoint+Y*17.85f;
            // Broad faceted crowning roof with carved dormers, then a small kalasha.
            Turn(cap,1,honey,sandstone,8,0,2.34f,.72f,2.34f,.84f,2.65f,1.112f,2.673f,1.228f,2.03f,1.426f,2.034f,1.56f,3.067f,1.754f,3.067f,2.596f,2.701f,3.362f,1.91f,3.74f,.976f,3.899f,.374f);
            for(int j=0;j<8;j++){
                V v=Rad(j*PI*.25f);
                Tube(cap+v*3.06f+Y*1.712f,cap+v*2.706f+Y*2.61f,.093f,buff,sandstone,6);
                Tube(cap+v*2.706f+Y*2.61f,cap+v*1.912f+Y*3.364f,.092f,buff,sandstone,6);
            }
            Kudu(cap+Z*2.967f+Y*2.065f,.814f,sand,true);
            Turn(cap+Y*3.86f,1,brass,gold,12,0,.54f,.192f,.56f,.407f,.292f,.731f,.478f,1.11f,.272f,1.223f,.322f,1.662f,.066f);
        }
        static void Temple(){
            Begin("BA Great vimana",0,courtY,94,180);
            Block(Y*.431f,21.12f,1.13f,21.12f,slate,granite);
            Block(Y*1.082f,20.6f,.38f,20.6f,caramel);
            Course(Y*1.247f,20.94f,.623f,20.94f,.619f,sand);
            Tower(Y*1.85f,true);
            Finish();
            Begin("BA Inner court",0,courtY,94,180);
            Block(new V(0,-1.78f,-7.66f),116,3.456f,53,slate,stoneTile);
            for(int j=0;j<11;j++)
                Block(new V(0,.088f+j*.167f,17.86f-j*.36f),8.89f,.211f,.498f,Shade(ocher),granite);
            Block(new V(0,.87f,11.36f),18.62f,1.922f,6.26f,caramel);
            Block(new V(0,1.755f,11.486f),18.76f,.194f,6.27f,sand);
            Sanctuary();
            for(int j=-3;j<=3;j++){
                if(j==0)continue;
                for(int i=0;i<2;i++)Column(new V(j*2.68f,1.83f,13.77f-3.46f*i),4.447f,.452f,sand,i==0?1:0);
                if(Abs(j)==1)for(int step=0;step<3;step++)Block(new V(6.54f*Sign(j),.216f+step*.47f,14.98f+(2-step)*.732f),3.73f,.5f,1.09f,ocher);
            }
            Block(new V(0,6.383f,11.26f),19.22f,.423f,7.5f,caramel);
            Course(new V(0,6.558f,11.26f),19.89f,.627f,8.115f,.391f,ocher);
            for(int j=-4;j<=4;j++)Kudu(new V(j*2.178f,6.84f,15.424f),.55f,sand,j==0);
            Rooflet(new V(0,7.094f,13.91f),4.93f,2.14f,2.9f,true);
            for(int j=-1;j<=1;j+=2){
                for(int i=0;i<6;i++)Column(new V(j*(11.82f+i*3.288f),-.106f,12.6f),3.97f,.367f,sand,0);
                Block(new V(j*20.04f,4,12.06f),20.771f,.423f,4.76f,caramel);
                Course(new V(j*20.04f,4.21f,12.06f),21.034f,.426f,5.27f,.27f,sand);
                for(int i=0;i<6;i++)Rooflet(new V(j*(12.26f+i*3.18f),4.59f,12.7f),2.439f,1.63f,1.811f,false);
                Block(new V(j*20.1f,1.67f,9.72f),21,3.65f,.59f,rust,granite);
                Niche(new V(j*6.632f,1.9f,10.29f),1.374f,false);
                ShrineLamp(new V(j*4.996f,.022f,17.144f),1.976f);
            }
            Finish();
            for(int j=-1;j<=1;j+=2){
                Begin("BA Side vimana "+j,j*26.64f,courtY,113+j*3,180+21*j);
                Tower(V.zero,false);group.localScale=V.one*(j>0?.829f:.761f);Finish();
            }
        }
    }
}
