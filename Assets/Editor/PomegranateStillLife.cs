using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Nar {
            // Revolve an irregular profile around an arbitrary axis. Use shared rings
            // and the profile derivative for the specular roll on fruit and glazed clay.
            static void Throw(V p,V axis,V radial,float radius,float height,float[] profile,int c,int k,int steps=24){
                V u=radial.normalized,v=V.Cross(axis,u).normalized;
                int n=profile.Length/2;
                for(int i=0;i<n;i++){
                    int a=Max(0,i-1)*2,b=Min(n-1,i+1)*2;
                    float dr=radius*(profile[b+1]-profile[a+1]),dh=height*(profile[b]-profile[a]);
                    for(int j=0;j<=steps;j++){
                        float t=2*PI*j/steps;
                        V r=u*Cos(t)+v*Sin(t);
                        float width=radius*profile[i*2+1]*(k==rind?1+.038f*Cos(t*6):1+.008f*Sin(t*3+i*.23f));
                        Pt(p+axis*height*profile[2*i]+width*r,(r*dh-axis*dr).normalized,c,k);
                        int z=pts.Count-1;
                        if(i*j>0)Joint(z-steps-2,z-steps-1,z,z-1);
                    }
                }
            }
            static readonly float[] jug={0,.39f,.063f,.42f,.176f,.595f,.47f,.962f,.63f,1,.762f,.925f,.86f,.59f,.91f,.41f,.95f,.436f,.98f,.524f,1,.508f,.996f,.339f,.83f,.371f,.63f,.577f};
            static readonly float[] bowl={0,.42f,.094f,.478f,.356f,.773f,.86f,.997f,.967f,1,1,.939f,.741f,.82f,.374f,.627f,.236f,.001f};
            static readonly float[] apple={-.98f,.02f,-.925f,.432f,-.74f,.751f,-.39f,.941f,.06f,1,.38f,.966f,.653f,.841f,.827f,.61f,.899f,.293f,.856f,.074f};
            static readonly float[] jewel={-1,.02f,-.523f,.82f,.25f,1,.89f,.719f,1,.08f};
            static void Vessel(V p,float h,int id){
                int c=id%3==0?0xa5482e:id%3==1?0x412120:0xc77548;
                float r=h*(.32f+.05f*(id%3));
                Throw(p,Y,X,r,h,jug,c,clay);
                Tube(p+Y*.711f*h,p+Y*.724f*h,.485f*r,0x130c0b,night,21,-1,true);
                for(int i=0;i<4;i++){
                    float y=.611f+i*.037f;
                    Loop(p+Y*y*h,X*r*(1.014f-i*.017f),Z*r*(1.014f-i*.017f),r*(i==1?.042f:.018f),i==1?ivory:0x572b21,28);
                }
                for(int s=-1;s<=1;s+=2)for(int i=0;i<10;i++){
                    V Handle(float a)=>p+X*s*r*(.524f+.598f*Sin(a)+.183f*(1-Cos(a)))+Y*h*(.773f+.162f*Cos(a));
                    Tube(Handle(i*PI/10),Handle((i+1)*PI/10),r*.094f,c,clay,9,-1,true);
                }
            }
            static void Fruit(V p,float r,bool split=false,bool far=false){
                V up=new V(R(-.49f,.41f),1,R(-.47f,.42f)).normalized;
                V u=V.Cross(up,Z).normalized,v=V.Cross(up,u);
                int col=Pick(0x840e19,0x981929,0xbe291d,0x6f0f1b,0x8b1720);
                if(split){
                    up=new V(.04f,.59f,.806f).normalized;u=X;v=V.Cross(up,X);
                    Throw(p,up,X,r,r,new[]{-.98f,.01f,-.91f,.47f,-.63f,.827f,-.265f,.979f,.035f,1,.074f,.938f},col,rind);
                    Tube(p,p+up*r*.074f,r*.932f,0xffc899,clay,32,-1,true);
                    for(int i=0;i<7;i++){
                        float a=i*2*PI/7;
                        V A(float t)=>u*Cos(t)+v*Sin(t);
                        V q=p+up*r*.085f;
                        Tube(q+A(a)*.08f*r,q+A(a)*.904f*r,.036f*r,cream,clay,6);
                        for(int j=0;j<4;j++)for(int m=0;m<j+2;m++){
                            float t=a+(.12f+.76f*(m+.5f)/(j+2))*2*PI/7;
                            V point=q+A(t+.041f*Sin(i*3+j*7+m))*r*(.213f+j*.185f+.037f*Sin(3*m+j*9))+up*R(.001f,.004f);
                            Throw(point,up,X,r*R(.082f,.119f),r*.124f,jewel,Pick(0xde1724,0x96031a,0x750d1d,0xb2181d),seed,10);
                        }
                    }
                    return;
                }
                Throw(p,up,u,r,r,apple,col,rind,far?13:36);
                V baseC=p+up*r*.854f;
                Tube(baseC,baseC+up*r*.194f,r*.163f,0x80241a,rind,12,r*.174f,true);
                for(int j=0;j<6;j++){
                    float a=j*PI/3;
                    V C(float t)=>u*Cos(t)+v*Sin(t);
                    V tip=baseC+r*(up*R(.322f,.447f)+C(a)*.306f);
                    V m=baseC+r*(up*.246f+C(a)*.173f);
                    Face(baseC+r*(up*.103f+C(a-.54f)*.168f),m,tip,0xb04a25,rind);
                    Face(m,baseC+r*(up*.103f+C(a+.54f)*.168f),tip,0x7e2919,rind);
                    Face(m,baseC+r*(up*.103f+C(a+.54f)*.168f),baseC+r*(up*.103f+C(a-.54f)*.168f),0x7e2718,rind);
                }
            }
            static void Table(V p){
                Stone(p+Y*.746f,1.967f,.127f,.792f,oak,wood,.021f);
                for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2){
                    V q=p+X*s*.823f+Z*t*.292f;
                    Tube(q-Y*.136f,q+Y*.731f,.056f,iron,wood,9,.091f);
                }
                V m=p+Y*.816f;
                Stone(m+X*.111f,.981f,.012f,.836f,ivory,linen,0);
                Hanging(m+Z*.412f+X*.11f,X,.985f,.552f,3,false);
                Vessel(m-X*.716f-Z*.067f,.655f,1);
                Throw(m+X*.634f-Z*.048f,Y,X,.313f,.157f,bowl,0xad5534,clay,30);
                for(int i=0;i<7;i++)Fruit(m+X*.634f-Z*.048f+Polar(i*PI/3)*(i==6?0:.182f)+Y*(i==6?.314f:.181f),.097f);
                Fruit(m+new V(-.247f,.128f,-.098f),.131f);
                Fruit(m+new V(.069f,.127f,-.041f),.131f);
                Fruit(m+new V(-.142f,.122f,.208f),.128f,true);
                Fruit(m+new V(.227f,.104f,.24f),.102f);
                for(int i=0;i<27;i++)Throw(m+new V(R(-.46f,.139f),.016f,R(.08f,.388f)),Y,X,.009f,.011f,jewel,ruby,seed,8);
                for(int j=0;j<6;j++){
                    V u=Polar(.17f+j*.763f)*.16f;
                    V q=m+new V(.34f,.016f,-.227f);
                    V a=q+u*.64f+Y*.029f,side=V.Cross(u,Y)*.193f;
                    Face(q,a-side,q+u,0x46442a,rock);
                    Face(q,a+side,q+u,0x77703a,rock);
                    Tube(q,a,.002f,0x978342,wood,4);
                }
            }
            static void Hanging(V p,V along,float w,float h,int pattern,bool rod=true){
                V front=V.Cross(along,Y);
                float phase=R(.1f,6.23f);
                if(rod)Tube(p-along*(w*.5f+.11f),p+along*(w*.5f+.11f),.039f,iron,wood,10,-1,true);
                const int n=36,rows=15;
                V Point(float u,float v){
                    float t=u*28+phase+.39f*v;
                    float d=(.037f+.025f*v)*Sin(t)+.015f*Sin(t*1.86f+.3f)+.018f*Sin(7*u+v*3);
                    if(!rod)d*=v;
                    return p+along*(w*(u-.5f))+front*((rod?.103f:0)+d*Min(1,w)*(.5f+v*.5f))+Y*(-h*v-.071f*Sin(u*PI)*v+.026f*v*Sin(t*.4f));
                }
                for(int y=0;y<=rows;y++)for(int j=0;j<=n;j++){
                    float u=j/(float)n,v=y/(float)rows;
                    V tangent=Point(u+.01f,v)-Point(u-.01f,v);
                    V normal=V.Cross(tangent,Y).normalized;
                    UV(Point(u,v),normal,0xffffff,carpet+pattern,u,v);
                    int a=pts.Count-1;
                    if(j*y>0)Joint(a-n-2,a-n-1,a,a-1);
                }
                for(int j=0;j<77;j++){
                    V a=Point((j+.5f)/77,1);
                    V b=a-Y*R(.052f,.129f)*Min(h,1)+along*R(-.017f,.017f);
                    Quad(a-along*.006f,a+along*.006f,b+along*.003f,b-along*.003f,j%3==0?0x947158:ivory,yarn,front);
                }
            }
        }
    }
}
