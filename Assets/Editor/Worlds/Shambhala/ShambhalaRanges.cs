using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Shambhala {
            // Far ridges use an inner, folded apron. Ridge creases fan down the slope
            // from the same peaks that break the skyline, like painted couloirs.
            static float Noise(float a,float b)=>PerlinNoise(a+61.57f,b+19.84f)-.5f;
            static float Horn(float a,float azimuth,float left,float right){
                float x=DeltaAngle(azimuth,a);
                return Pow(Clamp01(1-Abs(x)/(x<0?left:right)),1.04f);
            }
            static float Profile(float az,int layer){
                float a=az*Deg2Rad;
                float crest=0;
                void Peak(float angle,float height,float l,float r)=>crest=Max(crest,height*Horn(az,angle,l,r));
                if(layer==0){
                    Peak(-6.1f,191,26,18);Peak(-10,165,15,27);Peak(-19.5f,131,21,31);
                    Peak(3.9f,100,25,32);Peak(22,135,26,18);Peak(29,127,34,19);
                    Peak(-36,82,28,27);Peak(-49,115,27,32);Peak(51,102,26,19);
                    Peak(-95,91,27,14);Peak(88,124,24,20);Peak(-135,126,41,18);
                    Peak(129,153,22,33);Peak(172,127,21,36);Peak(-165,91,13,22);
                }else{
                    float t=layer==1?0:25;
                    for(int i=-4;i<4;i++)Peak(40*i+t+11*Sin(i*5.1f)-24,61+18*Cos(i*16.32f),34,37);
                    crest*=layer==1?.975f:.657f;
                    crest*=1-.848f*Horn(az,1,58,53);
                }
                float crag=0,weight=1;
                for(int j=0;j<6;j++){
                    float f=(8<<j)*.921f;
                    crag+=weight*(.184f-Abs(Noise(Cos(a)*f+layer*9,Sin(a)*f)));
                    weight*=.54f;
                }
                return (layer==0?24:layer==1?4:-16)+crest+crag*(layer==0?24:14);
            }
            static void Ranges(){
                for(int layer=0;layer<3;layer++){
                    Begin("Shambhala - cirque "+layer);
                    int count=layer==0?1890:980,rows=layer==0?57:29;
                    float radius=layer==0?406:layer==1?272:179;
                    for(int i=0;i<=count;i++){
                        float angle=i%count*tau/count;
                        float a=Sin(angle),b=Cos(angle);
                        float h=Profile(angle*Rad2Deg,layer);
                        float ridge=Noise(a*4,b*4)*15;
                        for(int j=0;j<=rows;j++){
                            float t=(float)j/rows;
                            float f=t*t*.518f+t*.482f;
                            float offset=Sin(t*PI);
                            float fold=0,amp=1;
                            for(int u=0;u<5;u++){
                                float freq=8<<u;
                                float sample=Noise(freq*(a+t*.216f*b)+layer*3.74f,freq*(b-t*.046f-a*t*.207f));
                                fold+=amp*(.17f-Abs(sample));amp*=.519f;
                            }
                            float m=Noise(a*24+t*6,b*24-t*5);
                            float r=radius+ridge+fold*(layer==0?26:13)*(.318f+offset)-f*radius*.396f;
                            float y=Lerp(h,-134,f)+offset*(m*7+fold*11);
                            Pt(At(a*r,y,22+b*r),At(-a,.53f,-b).normalized,0xffffff,layer==0?summit:layer==1?spurs:cloudrock);
                            if(i*j!=0){int k=pts.Count-1;Joint(k-rows-2,k-1,k,k-rows-1);}
                        }
                    }
                    // Average a narrow ribbon, preserving the larger folds.
                    int stride=rows+1;
                    for(int i=0;i<=count;i++)for(int j=0;j<=rows;j++){
                        int u=i*stride+j;
                        V hor=pts[((i+3)%count)*stride+j]-pts[((i+count-3)%count)*stride+j];
                        V down=pts[u+Min(2,rows-j)]-pts[u-Min(2,j)];
                        normals[u]=V.Cross(hor,down).normalized;
                    }
                    Finish(false);
                }
            }
            static void Wood(V p,float h){
                int c=Pick(0x1b4636,0x28553c,0x355a2f,0x516737,0x205334);
                float w=h*R(.197f,.394f),a=R(0,tau);
                V t=p+Y*h+X*R(-.29f,.29f);
                for(int j=0;j<3;j++){
                    V u=Polar(a+j*PI/3)*w;
                    V q=p-Y*h*.283f;
                    int i=pts.Count;
                    V n=(Y+Polar(a)).normalized;
                    PointUV(q-u,n,c,forest,0,0);PointUV(q+u,n,c,forest,1,0);
                    PointUV(t+u,n,c,forest,1,1);PointUV(t-u,n,c,forest,0,1);
                    Joint(i,i+1,i+2,i+3);
                }
            }
            static void Hermitage(V p,float w){
                float h=w*R(.54f,.812f);
                Batter(p-Y*h,w,2*h,w*.73f,.135f,milk);
                Block(p+Y*h,w+.28f,.406f,w*.772f,madder,fascia);
                Block(p+Y*(h+.242f),w+.41f,.12f,w*.798f,oak,bark);
                for(int j=-1;j<=1;j++)Block(p+Y*(h*.518f)+X*w*.27f*j-Z*w*.354f,w*.172f,h*.382f,.34f,charcoal);
            }
            static void PalaceWing(V p,float w,float d,float h,int rows,int col,bool golden=false){
                Batter(p-Y*4,w+1.41f,4.691f,d+1.41f,.539f,0xbfb199,masonry);
                Batter(p,w,h,d,.493f,col);
                Trim(p+Y*h,w+.02f,d+.02f,false);
                Block(p+Y*(h-.33f),w-.47f,.445f,d-.271f,0x762621,fascia);
                Block(p+Y*(h-.527f),w-.28f,.061f,d-.187f,0xe9ac3f,painted);
                int m=FloorToInt(w/1.873f);
                for(int j=0;j<rows;j++){
                    float v=(j+.51f)/rows;
                    for(int i=0;i<m;i++){
                        V a=p+Y*h*v+X*(w-1.13f)*((i+.5f)/m-.5f)-Z*(d*.5f-v*.49f);
                        Block(a,.912f,1.139f,.236f,0x281b22,bark);
                        Block(a+Y*.647f,1.337f,.184f,.424f,col==milk?madder:gold,painted);
                        Block(a+Y*.511f-Z*.148f,1.086f,.114f,.084f,0x543b2b);
                        Block(a-Z*.141f,.072f,1.037f,.071f,0x8a5732);
                        if(col!=milk)Block(a-Z*.148f,.819f,.065f,.084f,saffron);
                    }
                    for(int i=-1;i<=1;i++)for(int s=-1;s<=1;s+=2){
                        V a=p+Y*h*v+X*s*(w*.5f-v*.493f)+Z*d*(i*.247f);
                        Block(a,.254f,1.213f,.894f,charcoal);
                    }
                }
                if(golden){
                    Block(p+Y*(h+1.06f),w*.689f,1.723f,d*.761f,madder,fascia);
                    GoldRoof(p+Y*(h+1.972f),w*.455f,d*.541f,1.833f,true);
                }
            }
            static void Palace(){
                Begin("Shambhala - high red palace",10,-5,147);
                PalaceWing(At(0,2,1),36,17,6.86f,3,milk);
                PalaceWing(At(-2,8.77f,1),17,12,9.21f,4,cinnabar,true);
                PalaceWing(At(1,16,6),8,7,4.93f,2,madder,true);
                for(int s=-1;s<=1;s+=2){
                    PalaceWing(At(s*12.89f,7.17f,2),8.37f,11,6.77f+s,3,milk,true);
                    PalaceWing(At(20.25f*s,.34f,-4),9.81f,10,8.66f,4,milk);
                    PalaceWing(At(26.72f*s,-3.72f,-.89f),7.42f,9,7.81f,3,cinnabar);
                    PalaceWing(At(12.61f*s,-2.76f,-9.05f),10.421f,7,7.23f,3,milk);
                    PalaceWing(At(4.6f*s,-4.64f,-12.68f),6.072f,7.2f,5.28f,2,milk);
                    Stupa(At(19.51f*s,9.13f,-5.41f),.946f,false);
                    for(int i=0;i<3;i++)Stupa(At(s*(21.23f+2.54f*i),-3.6f,-11.41f),.846f,false);
                }
                PalaceWing(At(-23,-2.47f,6),7.1f,8,14.6f,6,milk,true);
                PalaceWing(At(16.87f,6.93f,5),5,6,6.37f,3,cinnabar);
                PalaceWing(At(0,-1.15f,-8.38f),7.927f,4.332f,7.017f,3,madder,true);
                for(int s=-1;s<=1;s+=2){
                    Block(At(3.426f*s,11.436f,-5.172f),.413f,5.375f,.46f,0x821e17);
                    Block(At(3.426f*s,12.236f,-5.457f),.186f,3.664f,.09f,gold,brass);
                    for(int i=0;i<4;i++){
                        V v=At(s*(12.66f+2.62f*i),-3.9f,-17.48f);
                        Stupa(v,1.25f,false);
                        Block(v-Y*2.74f,2.71f,5.54f,2.729f,0xb2a193,masonry);
                    }
                }
                Block(At(0,1.11f,-10.59f),2.628f,3.812f,.312f,0x331f27,bark);
                for(int i=0;i<22;i++){
                    float y=Knoll(0,-10.86f-i*.936f,57,42);
                    float baseHeight=Min(2.49f-.236f*i,y+.412f);
                    Block(At(0,baseHeight-3,-10.86f-i*.936f),3.67f,6.091f,1.047f,0xd5b589,masonry);
                    for(int s=-1;s<=1;s+=2){
                        Block(At(s*1.98f,baseHeight-1.89f,-10.86f-i*.936f),.47f,4.953f,1.047f,milk,lime);
                        Block(At(s*1.98f,baseHeight+.646f,-10.86f-i*.936f),.52f,.144f,1.051f,madder);
                    }
                }
                Batter(At(0,-21,-31),11.885f,16.814f,6.834f,1.475f,0x927862,masonry);
                PalaceWing(At(0,-6.235f,-31),8.641f,3.58f,4.152f,2,milk);
                Block(At(0,-4.797f,-32.831f),2.135f,2.84f,.319f,0x44201a);
                GoldRoof(At(0,-1.63f,-31.03f),3.36f,2.071f,.943f,true);
                Finish(false);
            }
            static float Knoll(float x,float z,float w,float d){
                float a=x/w,b=z/d,t=Sqrt(a*a+b*b);
                float r=Noise(x*.052f,z*.069f)*12+Noise(x*.161f,z*.19f)*3.8f;
                float peak=1-13*t*t-72*Max(0,t-.67f)+r*(.321f+Min(t,1));
                if(w>44&&z< -9){
                    float stair=1.817f+.264f*(z+10)-Max(0,-z-25)*.667f;
                    peak=Lerp(peak,stair,Clamp01((8-Abs(x))*.221f)*Clamp01((z+37)/6));
                }
                return peak;
            }
            static void Spur(string label,V centre,float w,float d,bool palace){
                Begin("Shambhala - spur "+label,centre.x,centre.y,centre.z);
                const int side=87;
                for(int i=0;i<=side;i++)for(int j=0;j<=side;j++){
                    float x=w*3.21f*(i/(float)side-.5f),z=d*3.21f*(j/(float)side-.5f);
                    float y=Knoll(x,z,w,d);
                    Pt(At(x,y,z),Y,0x64854a,valley);
                    if(i*j>0){int k=pts.Count-1;Joint(k-side-2,k-side-1,k,k-1);}
                }
                for(int i=0;i<(palace?2803:1363);i++){
                    float x=R(-w,w),z=R(-d,d);
                    if(palace?(Abs(x)<31&&Abs(z)<19||Abs(x)<4.59f&&z<0):Abs(x)<5&&Abs(z)<7)continue;
                    float y=Knoll(x,z,w,d);
                    V p=At(x,y-.714f,z);
                    if(i%293==0&&y>-17&&Abs(x)>13)Hermitage(p,R(3.121f,5.789f));
                    else Wood(p,R(2.14f,6.337f));
                }
                if(!palace){
                    Stupa(At(0,.933f,0),1.216f,false);
                    Tube(-Y*2,Y*6.39f,.109f,oak,bark,7);
                    Hermitage(At(6,-1.08f,5),6.17f);
                }
                if(palace){
                    for(int s=-1;s<=1;s+=2)for(int i=0;i<3;i++){
                        float x=s*(7.53f+i*3.81f),z=-25.071f-i*.639f,y=Knoll(x,z,w,d);
                        V p=At(x,y-.41f,z);
                        Hermitage(p,R(3.13f,4.24f));
                        Block(p-Y*2.86f,3.83f,4.23f,3.27f,0x7d684c,masonry);
                    }
                }
                Finish(false);
            }
            static void Hinterland(){
                Begin("Shambhala - crest");
                // The upper plateau ends at the stone parapet. Both flanks descend
                // another hundred metres before they disappear in the banks of cloud.
                for(int i=-56;i<=56;i++)for(int j=-61;j<=61;j++){
                    float x=i*.824f,z=17.37f+j*1.19f;
                    float a=Max(Abs(x)-(z<28?6.72f:7.42f),0),b=Max(z-51.72f,0);
                    float u=Noise(x*.12f,z*.103f)*1.678f+Noise(z*.414f,x*.39f)*.449f;
                    float depth=Max(0,a-3.63f)+b*1.682f;
                    float h=-.245f-depth*1.438f-Min(a,3.63f)*.141f+(Max(a,b)>.62f?u*Min(7,.19f+depth*.67f):0);
                    Pt(Land(x,z,h),Y,0x697a40,valley);
                    if(i> -56&&j> -61){int k=pts.Count-1;Joint(k-124,k-123,k,k-1);}
                }
                for(int i=0;i<1191;i++){
                    float z=R(-38,51);
                    float x=(z< -20?R(0,25):R(z<37?11.73f:14.55f,27))*Pick(-1,1);
                    Wood(Land(x,z,-3-Max(0,Abs(x)-11)*1.36f),R(5.9f,13.7f));
                }
                Finish(false);
                Spur("palace",At(10,-5,147),57,42,true);
                for(int s=-1;s<=1;s+=2)Spur("retreat "+s,At(49*s,-9,91),26,31,false);
                Palace();
            }
        }
    }
}
