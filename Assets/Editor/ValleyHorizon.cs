using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        // Three independent contours around the whole street. The skirts meet the
        // basin below eye level, so turning sideways never exposes an end cap.
        internal static void Hills(int seed,float radius,float height,int forest,int blue,int material){
            var state=Random.state;
            Random.InitState(seed*721);
            for(int layer=2;layer>=0;layer--){
                const int n=496;
                V last=V.zero,foot=V.zero;
                float phase=R(0,6),baseRad=radius+39*layer;
                for(int j=0;j<=n;j++){
                    float a=(j%n)*tau/n;
                    float x=Cos(a),z=Sin(a);
                    float Noise(float f)=>PerlinNoise(19+phase+f*x,71+seed+z*f)-.5f;
                    float h=height*(.531f+layer*.247f+.555f*Noise(3)+.349f*Noise(7)+.173f*Noise(16)+.079f*Noise(39)+.058f*Noise(113));
                    float r=baseRad+Noise(5)*23;
                    V v=At(x*h*.074f+x*r,h,z*r+27),q=At(x*(r-18),-19,z*(r-18)+27);
                    int col=Tone(layer==2?blue:forest,.812f+layer*.087f+.322f*Noise(7)+.141f*Noise(27));
                    if(j>0){
                        Quad(foot,last,v,q,col,material,(V.up*.4f-Polar(a)).normalized);
                        if(layer==0)for(int k=0;k<4;k++){
                            V p=V.Lerp(last,v,k*.25f);
                            float l=R(.5f,2.93f);
                            V w=Polar(a+PI/2)*R(.27f,1.25f);
                            Face(p-w-V.up*1.36f,p+V.up*l,p+w-V.up*1.36f,Tone(col,.89f),material);
                        }
                    }
                    last=v;foot=q;
                }
            }
            Random.state=state;
        }
        static void OuterDistrict(int i){
            Hills(i+31,249,i==7?81:i==6?48:62,i==6?0x487e62:i==7?0x223f37:i==0?0x5f6247:0x67616c,i==6?0x598da0:0x79758d,wall);
            if(i==6||i==7){OrchardEdges(i);return;}
            int tint=i==0?0xb68c70:i==3?0x7a8489:0x8a8390;
            for(int s=-1;s<=1;s+=2)for(int j=0;j<6;j++){
                float x=s*(54+R(0,9)),z=8+j*13;
                if(i==3&&z>=58)continue;
                TowerBlock(i,x,z,Random.Range(4,8),5,Tone(tint,R(.91f,1.251f)));
            }
            for(int layer=0;layer<2;layer++)for(int j=-9;j<=9;j++){
                float x=j*20.31f+layer*8,z=158+layer*44+R(-3,7);
                if(i==3&&layer==0||i==0&&Abs(j)<2)continue;
                int n=Random.Range(4,11)+layer*4;
                if(i==3)n+=7;
                int bays=Random.Range(4,8);
                int col=Tone(tint,R(.76f,1.14f));
                TowerBlock(i,x,z,n,bays,col);
                float y=n*3.13f;
                if(i==0){
                    Hip(x,y+.286f,z+5,bays*1.274f+.318f,5.32f,2.167f,0x624443);
                }else{
                    B(x,y+1.14f,z+4,6.95f,2.54f,5.71f,col,wall);
                    if(j%3==0)Tube(At(x,y+1,z+4),At(x,y+9,z+4),.182f,lead,rail,6,.073f);
                }
            }
        }
        static void Frontage(int i,float x,float z,int n,int bays,int c,float baseY){
            float h=n*3.13f,w=bays*2.55f;
            bool farAway=z>149;
            for(int s=-1;s<=1;s+=2){
                float u=x+s*(w/2+.049f);
                for(int l=0;l<3;l++){
                    float v=z+1.897f+3.15f*l;
                    for(int j=0;j<n;j++){
                        float y=baseY+1.542f+j*3.13f;
                        if(s*x>0||i==0&&l==1&&z<111)continue;
                        bool lit=R()<.067f;
                        B(u,y,v,.117f,1.63f,1.574f,lit?0xffcd78:0x364154,lit?glow:pane);
                        if(!farAway)B(u+s*.091f,y-.849f,v,.249f,.126f,1.742f,Tone(c,1.15f),stone);
                    }
                }
            }
            if(farAway)return;
            for(int l=0;l<bays;l++){
                float u=x+(l-(bays-1)*.5f)*2.55f;
                for(int j=0;j<n;j++){
                    if(j==0&&baseY==0&&z<111&&Abs(x)<54&&l==bays/2)continue;
                    float y=baseY+1.47f+j*3.13f;
                    int frame=i==0?0x686050:trim[i];
                    B(u+.151f,y,z-.252f,.065f,1.651f,.083f,frame,rail);
                    B(u,y+.353f,z-.257f,1.563f,.072f,.067f,frame,rail);
                    B(u,y-.862f,z-.205f,1.833f,.106f,.468f,Tone(c,1.32f),stone);
                    if(i==0&&j>0&&l%3==1&&(j+l)%3!=0){
                        B(u,y+.786f,z-.488f,2.286f,.137f,1.331f,0x7f7261,rail);
                        B(u,y+.237f,z-.919f,2.122f,.979f,.063f,0x536466,pane);
                        for(int m=-2;m<=2;m++)B(u+.519f*m,y+.241f,z-.972f,.053f,1.027f,.092f,0xbcb098,rail);
                    }
                }
            }
        }
    }
}
