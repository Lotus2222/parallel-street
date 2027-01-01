using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Nar {
            static void Drum(V p,float r,int c,bool detailed){
                V m=p+Y*(1.41f*r);
                Tube(p,m,r,c,tuff,12,r*.96f,true);
                for(int j=0;j<12;j++){
                    float a=(j+.5f)*PI/6;
                    V v=Polar(a),u=Polar(a+PI*.5f);
                    V q=p+v*(.97f*r)+Y*.736f*r;
                    PlainBox(q,u*.067f*r,Y*.324f*r,v*.034f*r,black,night);
                    Tube(p+v*.975f*r+u*.253f*r,m+v*.943f*r+u*.241f*r,.047f*r,ivory,rock,7);
                    if(detailed){
                        for(int s=-1;s<=1;s+=2)
                            Tube(q+u*s*.092f*r-Y*.35f*r,q+u*s*.092f*r+Y*.354f*r,.024f*r,cream,carved,6);
                        for(int i=0;i<9;i++){
                            V A(float angle)=>q+Y*.354f*r+(u*Cos(angle)+Y*Sin(angle))*.092f*r;
                            Tube(A(i*PI/9),A((i+1)*PI/9),.025f*r,cream,carved,6);
                        }
                    }
                }
                V top=m+Y*(1.51f*r);
                Tube(m-Y*r*.123f,m,1.011f*r,ivory,rock,12,1.071f*r,true);
                Tube(m,top,1.14f*r,0x433333,shingle,12,.037f*r,true);
                for(int j=0;j<12;j++)Tube(m+Polar(j*PI/6)*r*1.141f,top,.025f*r,ash,slate,6,.011f*r);
                V high=top+Y*.31f*r;
                Tube(top,top+Y*.508f*r,.021f*r,iron,bronze,7);
                Tube(high-X*.165f*r,high+X*.165f*r,.021f*r,iron,bronze,7);
            }
            static void Abbey(V p,float r,int c,bool detail){
                Stone(p+Y*r*.726f,3.26f*r,1.642f*r,2.13f*r,c,tuff,0);
                Stone(p+Y*r*.73f,2.19f*r,1.68f*r,3.29f*r,c,tuff,0);
                Gable(p+Y*1.549f*r,X*1.722f*r,Z*1.14f*r,.619f*r,iron);
                Gable(p+Y*1.574f*r,Z*1.748f*r,X*1.164f*r,.644f*r,iron);
                Drum(p+Y*1.671f*r,r*.793f,c,detail);
                for(int s=-1;s<=1;s+=2){
                    for(int j=-2;j<=2;j++){
                        if(s==-1&&detail&&r>6)continue;
                        V q=p+X*j*r*.415f+Z*s*1.646f*r;
                        Stone(q+Y*.876f*r,.098f*r,.594f*r,.24f,black,night,0);
                        Tube(q+X*.156f*r,q+X*.156f*r+Y*1.586f*r,.039f*r,ivory,rock,8);
                    }
                    Stone(p+Z*s*1.672f*r+Y*1.544f*r,2.346f*r,.074f*r,.154f*r,ivory);
                }
            }
            static void Highlands(){
                Begin("Nar - cliff monastery");
                V p=new V(1,-5.724f,99);
                Stone(p-Y*7.07f,44,14,34,ash,rock,0);
                Stone(p+Y*.166f,43.9f,.477f,34.3f,ivory,rock,0);
                Abbey(p+new V(-1.83f,.357f,4.7f),7.18f,0xb68768,true);
                Abbey(p+new V(12.68f,.361f,-4.14f),4.29f,0xe0b995,true);
                Abbey(p+new V(-15.76f,.361f,-3.83f),3.57f,ash,true);
                for(int i=-7;i<=7;i++){
                    if(i>=-1&&i<=1)continue;
                    V a=p+X*2.89f*i-Z*16.46f;
                    Stone(a+Y*.994f,2.86f,2.126f,.94f,0xc29471);
                    Stone(a+Y*2.141f,2.91f,.186f,1.21f,iron,slate);
                }
                SanctuaryFront();
                for(int j=0;j<72;j++){
                    float a=R(.186f,1.82f)*(j%2==0?-1:1),d=R(55,142);
                    V q=new V(d*Sin(a),R(-32,-12)+.108f*d,56+d*Cos(a));
                    if(Abs(q.x)<20)continue;
                    float r=R(2,7);
                    Stone(q-Y*19,r*2.07f,38,2.43f*r,Tone(0x805948,R(.71f,1.13f)),cliff,0);
                    if(j%8==0)Abbey(q,r*.769f,ivory,false);
                    else{
                        Stone(q+Y*r*.411f,1.583f*r,r,1.419f*r,Pick(ash,ivory,0xb78d6b),tuff,0);
                        Gable(q+Y*r*.907f,X*.881f*r,Z*.756f*r,.39f*r,iron);
                    }
                }
                Finish(false);
                // Fold a continuous ring toward the town. Long spurs originate on
                // the same notches as the silhouettes rather than a row of flat cards.
                for(int layer=0;layer<3;layer++){
                    Begin("Nar - gorge "+layer);
                    int n=layer==0?840:564,rows=layer==0?32:24;
                    V[,] point=new V[n,rows+1];
                    for(int i=0;i<n;i++){
                        float a=2*PI*i/n,x=Sin(a),z=Cos(a);
                        float Noise(float f,float o)=>PerlinNoise(71+x*f+o,48+z*f+layer*3)-.5f;
                        float radius=layer==0?344:layer==1?217:128;
                        float angle=Abs(DeltaAngle(a*Rad2Deg,0));
                        float near=SmoothStep(0,1,Clamp01((angle-12)/51));
                        float Peak(float az,float width)=>Pow(Max(0,1-Abs(DeltaAngle(a*Rad2Deg,az))/width),1.157f);
                        float height=layer==0?48+92*Peak(-22,27)+43*Peak(-12,23)+83*Peak(23,26)+62*Peak(42,23)+46*Peak(125,120):
                            layer==1?26+near*32+29*Peak(26,17)+19*Peak(-33,14): -19+near*46+12*Peak(-37,23)+11*Peak(34,22);
                        float noise=Noise(6,4)+.34f*Noise(18,1)+.197f*Noise(39,4)+.101f*Noise(96,13)+.068f*Noise(164,9);
                        height+=noise*radius*.127f;
                        for(int y=0;y<=rows;y++){
                            float t=y/(float)rows;
                            float rib=Noise(21,1.7f*t)+.47f*Noise(48,t*2)+.25f*Noise(112,t*4);
                            float d=radius*(1-.504f*t+.067f*noise+.056f*rib*(.32f+Sin(t*PI)));
                            float b=a+t*(.151f*Noise(4,2)+.096f*Sin(a*4));
                            point[i,y]=new V(d*Sin(b),Lerp(height,layer==0?-42:layer==1?-52:-83,t)+radius*Noise(21,t*5)*.053f,39+d*Cos(b));
                        }
                    }
                    for(int i=0;i<n;i++)for(int j=0;j<=rows;j++){
                        V u=point[(i+1)%n,j]-point[(i+n-1)%n,j],v=point[i,Min(rows,j+1)]-point[i,Max(0,j-1)];
                        Pt(point[i,j],V.Cross(u,v).normalized,ivory,layer==0?range:layer==1?hills:cliff);
                    }
                    for(int i=0;i<n;i++)for(int j=0;j<rows;j++){
                        int a=i*(rows+1)+j,b=(i+1)%n*(rows+1)+j;
                        Joint(a,b,b+1,a+1);
                    }
                    Finish(false);
                }
            }
            static void Garden(){
                Begin("Nar - fruit trees");
                foreach(V p in new[]{P(-3.98f,-3.32f),P(3.92f,8.89f),P(-3.92f,18.49f),P(4.18f,28.5f),P(4.97f,46.2f)}){
                    V m=p+new V(.074f,1.64f,.01f);
                    Tube(p-Y*.16f,m,.131f,iron,bark,9,.086f);
                    for(int j=0;j<10;j++){
                        V a=m+Polar(j*2.47f)*R(.35f,.89f)+Y*R(.73f,1.62f);
                        Tube(m-Y*.17f,a,.061f,oak,bark,7,.03f);
                        for(int i=0;i<5;i++){
                            V b=a+Polar(i*2.34f+j)*R(.57f,1.11f)+Y*R(.27f,1.43f);
                            Tube(a,b,.036f,iron,bark,6,.008f);
                            for(int l=0;l<5;l++){
                                V q=b+Polar(l*2.61f)*R(.01f,.4f)+Y*R(-.24f,.37f);
                                V u=Polar(R(0,6.28f))*R(.228f,.556f);
                                V v=V.Cross(u,Y).normalized*R(-.271f,.419f)+Y*R(.151f,.48f);
                                Card(q,u,v,Pick(0x373922,0x4d4c26,0x717036,0x33351e,0x777242),leaf);
                            }
                            if(i==1&&j%2==0){
                                V q=b-Y*R(.32f,.57f);
                                Tube(b,q,.008f,oak,bark,4);
                                Fruit(q,R(.062f,.105f),false,true);
                            }
                        }
                    }
                }
                for(int i=0;i<69;i++){
                    V p=i<13?P((i%2==0?1:-1)*R(5.39f,8.62f),R(37,56)):new V((i%2==0?1:-1)*R(7.46f,32),-10,R(58,112));
                    float h=R(6,14);
                    Tube(p,p+Y*h,.19f,iron,bark,7,.013f);
                    for(int j=0;j<48;j++){
                        float t=j/48f,w=h*.1f*Pow(1-t,.55f);
                        V dir=Polar(j*2.4f);
                        Card(p+Y*h*(.25f+.73f*t)+dir*w*.49f,V.Cross(dir,Y)*w,dir*w*.286f+Y*.141f*h,Pick(0x22251a,0x383d24,0x323320),leaf);
                    }
                }
                Finish();
            }
        }
    }
}
