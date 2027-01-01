using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Marsh {
            static void Ivy(V at,float height,float width,int count){
                for(int j=0;j<count;j++){
                    float u=R(-width,width);
                    V p=at+X*u+Z*R(-.034f,.08f);
                    float drop=height*R(.54f,1.07f)*(1-.42f*Abs(u/width));
                    int n=Max(3,RoundToInt(drop/.104f));
                    for(int i=0;i<n;i++){
                        V next=p-Y*(drop/n)+X*R(-.054f,.054f)+Z*R(-.009f,.01f);
                        Tube(p,next,.008f,0x4a4328,timber,4);
                        for(int k=-1;k<=1;k+=2){
                            V a=new V(k*R(.041f,.114f),-R(.046f,.153f),R(.026f,.108f));
                            V b=new V(-a.y,a.x,.017f)*.49f;
                            V stem=p+a*.289f;
                            int c=Tone(Pick(0x304428,0x586232,0x445529,0x3a4e2c),R(.701f,1.189f));
                            Face(p,stem+b,p+a,c,foliage);
                            Face(p,stem-b,p+a,Tone(c,.812f),foliage);
                        }
                        p=next;
                    }
                }
            }

            // A bent, tapered grass blade. Only the free end moves with the wind.
            static void Sedge(V p,float h,float width,int c,float tilt,bool seed=false){
                V v=Dir(R(0,6.283f)),normal=V.Cross(v,Y);
                V w=normal*width,dir=v*tilt*h;
                V elbow=p+Y*(h*.609f)+dir*.198f,tip=p+Y*(h*(1-.422f*tilt))+dir;
                V n=(Y*.594f-v).normalized;
                int k=pts.Count;
                Pt(p-w,n,Tone(c,.51f),stems,0);Pt(p+w,n,Tone(c,.51f),stems,0);
                Pt(elbow+w*.736f,n,c,stems,.34f*h);Pt(elbow-w*.736f,n,c,stems,.34f*h);
                Pt(tip,n,Tone(c,1.239f),stems,h);
                Tri(k,k+1,k+2);Tri(k,k+2,k+3);Tri(k+2,k+3,k+4);
                if(!seed)return;
                V end=tip+(tip-elbow).normalized*h*.174f;
                int reed=Pick(0xb49c64,0x8f8051,0x725c3f,0x847644);
                Quad(tip-w,tip+w,end+w*.426f,end-w*.426f,reed,stems,n,h);
            }
            static void Grass(V p,float radius,float h,int count,bool marsh=false){
                int c=marsh?Pick(0x525c2e,0x636d31,0x8a8b48,0x404c2d):Pick(0x637037,0x777a43,0x536027,0x728143,0x526834,0x859045);
                for(int k=0;k<count;k++){
                    V offset=Dir(R(0,6.28f))*radius*Sqrt(R());
                    V basePos=p+offset;
                    if(p.z<52.05f)basePos.y-=offset.z*.072f;
                    float len=h*R(.372f,1.161f);
                    Sedge(basePos,len,Min(.037f,len*.056f)*R(.7f,1.35f),Tone(c,R(.685f,1.3f)),R(.134f,.88f),k%11==0);
                    if(k%10==0&&h>.36f)Sedge(basePos,h*R(1.14f,1.6f),.011f,Tone(c,1.16f),.111f,true);
                }
            }
            static void Fern(V root,float scale){
                int col=Pick(0x58692b,0x49612c,0x718435);
                for(int i=0;i<8;i++){
                    V v=Dir(i*2.399f),n=V.Cross(Y,v);
                    float len=R(.52f,1.17f)*scale;
                    V C(float t)=>root+len*(v*t*.668f+Y*(1.484f*t-1.149f*t*t));
                    for(int j=0;j<13;j++){
                        float t=(j+1f)/13;
                        V p=C(t);
                        Tube(C(j/13f),p,.005f*scale,col,stems,4);
                        for(int s=-1;s<=1;s+=2){
                            V tip=p+len*(s*n*Sin(t*2.957f)*.161f+.061f*v+.029f*Y);
                            V d=.5f*(p+tip)+Y*.012f;
                            Quad(p,d-.029f*v*scale,tip,d+.029f*v*scale,Tone(col,R(.748f,1.31f)),foliage,Y);
                        }
                    }
                }
            }
            static void Flower(V root,float height){
                V top=root+Y*height+Dir(R(0,6.28f))*.126f;
                Tube(root,top,.0045f,0x52632b,stems,4);
                V n=Dir(R(0,6.28f));
                for(int j=0;j<8;j++){
                    V t=Dir(j*2.4f)*R(.011f,.061f),end=top+t+Y*R(.013f,.036f);
                    Quad(top,top+n*.011f,end+.012f*X,end,0x878c5a,stems);
                    Blade(end-X*.017f,X*.034f+.011f*Y,.015f,0xe2d7b1,0);
                }
            }
            static void Verge(){
                for(int band=0;band<4;band++){
                    Begin("MR   Verge "+band);
                    for(int j=0;j<181;j++){
                        float z=R(-14+16.42f*band,2.38f+16.42f*band);
                        float sign=j%2==0?1:-1;
                        float x=sign*R(1.671f,3.582f);
                        if(sign>0&&z>3.077f&&z<6.3f)continue;
                        float f=.53f+.359f*Sin(.917f*z)+.21f*Sin(.518f*z+sign);
                        float h=R(.29f,.931f)*Clamp01((Abs(x)-1.477f)*.813f)*(.572f+f*.746f);
                        h=Min(h,1.19f);
                        Grass(P(x,z,-.017f),.319f,h,27);
                        if(j%7==0&&h>.431f)Fern(P(x,z),R(.637f,1.227f));
                        if(j%4==1&&h>.214f)for(int k=0;k<5;k++)Flower(P(x+R(-.189f,.187f),z+R(-.302f,.335f)),R(.701f,1.219f)*h);
                    }
                    for(int j=0;j<151;j++){
                        float z=R(-13.786f+band*16.12f,2.301f+band*16.12f);
                        if(Abs(z-5)<.45f||Abs(z-19)<.46f||Abs(z-39)<.5f)continue;
                        float spread=z>33?.63f:.365f;
                        float x=MarshTrack.Axis(z)+(j%2==0?1:-1)*R(.013f,1.381f);
                        if(MarshTrack.Wet(x,z))continue;
                        float patch=.41f+.28f*Sin(z*.943f)+.312f*Sin(z*1.615f);
                        Grass(P(x,z,-.014f),.178f,Max(.08f,spread*patch*R(.63f,1.42f)),18);
                    }
                    Finish();
                }
                // Moist soil between the last ties has turned into a small meadow.
                var growthSeed=Random.state;
                Begin("MR   End of the line");
                for(int j=47;j<65;j++){
                    if(j==52||j==56||j==57||j==58)continue;
                    float z=(j+.5f)*MarshTrack.Pitch, x=MarshTrack.Axis(z);
                    int tufts=j>58?6:3;
                    for(int i=0;i<tufts;i++){
                        float x0=x+R(-1.06f,1.14f);
                        if(MarshTrack.Wet(x0,z)||MarshTrack.Rail(x0,z))continue;
                        Grass(P(x0,z,-.024f),.157f,R(.186f,j>58?.82f:.516f),17);
                    }
                }
                Finish();
                Random.state=growthSeed;
                Begin("MR   Brambles");
                for(int side=-1;side<=1;side+=2)for(int j=0;j<107;j++){
                    float x=side*R(3.036f,4.017f),z=R(-13,51);
                    if(side>0&&(z>2.64f&&z<7.371f||z>16.993f&&z<20.99f))continue;
                    if(side<0&&(z<-.442f&&z> -3.141f||z>12.13f&&z<16.52f))continue;
                    float h=R(.24f,.978f);
                    Bush(P(x,z,.427f*h),new V(.473f,h*.621f,.624f),Pick(0x4f572d,0x3e5025,0x536235),93,.837f);
                }
                Finish();
                Begin("MR   Doorway birches");
                Birch(P(-4.149f,9.668f),8.413f,1.876f,.293f,true);
                Birch(P(5.032f,13.935f),8.113f,1.99f,-1.118f,true);
                Birch(P(4.216f,28.471f),6.139f,1.82f,.496f,true);
                Birch(P(-4.116f,42.485f),9.313f,2.55f,-.909f,true);
                Birch(P(6.11f,47.862f),7.64f,2.19f,-1.65f,true);
                Birch(P(-5.548f,48.8f),6.612f,2.117f,-.26f,true);
                Finish();
            }
            static void Birch(V root,float height,float span,float lean,bool close){
                int col=Pick(0x465a29,0x314a2c,0x50602d,0x737736,0x48542a);
                int bark=close?whitebark:timber;
                int woodTint=close?0xb3b098:0x4d4839;
                V At(float f)=>root+height*f*Y+X*(lean*f+.166f*Sin(6.28f*f))+Z*.187f*Sin(9.41f*f);
                for(int j=0;j<7;j++)
                    Tube(At(j/7f)-(j==0?.21f:.002f)*Y,At((j+1)/7f),height*(.019f-.00239f*j),woodTint,bark,close?9:6,height*(.019f-.00239f*(j+1)));
                int count=close?21:10;
                for(int j=0;j<count;j++){
                    float v=j/(float)count,a=.204f+.697f*v;
                    V stem=At(a),d=Dir(j*2.4f);
                    float r=R(.49f,.919f)*span*Sqrt(1-v*v);
                    V knee=stem+r*.548f*d+height*R(.04f,.138f)*Y,tip=knee+r*.573f*d+.048f*height*Y;
                    Tube(stem,knee,.0058f*height,woodTint,bark,6,.0034f*height);
                    Tube(knee,tip,.0036f*height,0x483e2d,timber,5,.014f);
                    for(int i=0;i<(close?4:2);i++){
                        V end=V.Lerp(knee,tip,.24f+i*.228f)+R(-.433f,.433f)*span*V.Cross(d,Y)+Y*R(-.166f,.473f);
                        float length=R(.38f,1.287f);
                        Tube(knee,end,.02f,0x433b2b,timber,4,.008f);
                        int c=Tone(col,R(.782f,1.294f));
                        if(close){
                            Bush(end,new V(.359f*span,.655f,.334f*span),c,72,1.079f);
                            V stop=end-Y*length+d*.189f;
                            Tube(end,stop,.008f,0x504733,timber,4);
                            Bush((end+stop)*.5f,new V(.293f,length*.68f,.179f),Tone(c,.877f),38,.773f);
                        }else{
                            Bush(end,new V(.54f*span,.134f*height,.557f*span),c,41,1.78f);
                        }
                    }
                }
            }
        }
    }
}
