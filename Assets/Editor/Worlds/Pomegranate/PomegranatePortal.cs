using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Nar {
            static V Arc(float a,float r,float h)=>X*(r*Cos(a))+Y*(h*Sin(a));
            // A complete archivolt. The intrados, jambs and individual wedge joints
            // remain visible from either direction as the player walks under the arch.
            static void Arch(V p,float r,float h,float border,float depth,int col,bool wallFill=false){
                int n=r>1.6f?25:15;
                V back=Z*depth;
                for(int j=0;j<n;j++){
                    float a=j*PI/n,b=(j+1)*PI/n,gap=.006f/r;
                    V v=p+Arc(a+gap,r,h),w=p+Arc(b-gap,r,h);
                    float key=j==n/2?.078f:0;
                    V u=p+Arc(a+gap,r+border+key,h+border+key),t=p+Arc(b-gap,r+border+key,h+border+key);
                    float f=R(.003f,.023f)+.31f*key;
                    int c=Tone(col,R(.83f,1.12f));
                    Quad(v+Z*f,u+Z*f,t+Z*f,w+Z*f,c,rock);
                    Quad(w-back,t-back,u-back,v-back,c,rock);
                    Quad(v-back,v+Z*f,w+Z*f,w-back,c,rock);
                    Quad(u-back,t-back,t+Z*f,u+Z*f,c,rock);
                    Quad(v-back,u-back,u+Z*f,v+Z*f,Tone(c,.58f),rock);
                    Quad(w-back,t-back,t+Z*f,w+Z*f,Tone(c,.58f),rock);
                    if(wallFill){
                        V A=p+Arc(a,r+.012f,h+.012f)-Z*.085f,B=p+Arc(b,r+.012f,h+.012f)-Z*.085f;
                        V C=B+Y*(p.y+h+border+.39f-B.y),E=A+Y*(p.y+h+border+.39f-A.y);
                        Quad(A,B,C,E,col,tuff);Quad(E-back,C-back,B-back,A-back,col,tuff);
                    }
                    V q=p+Arc(a,r+border*.64f,h+border*.64f)+Z*.041f;
                    V e=p+Arc(b,r+border*.64f,h+border*.64f)+Z*.041f;
                    Tube(q,e,border*.101f,Tone(col,.85f),carved,7);
                    if(r>.78f)Rosette((q+e)*.5f+Z*.026f,border*.244f,carved,col,6);
                }
            }
            static void Rosette(V p,float r,int k,int c,int n){
                Tube(p-Z*.022f,p+Z*.009f,r,Tone(c,.49f),k,n*2,-1,true);
                for(int i=0;i<n;i++){
                    float a=i*PI*2/n;
                    V A=p+Arc(a,r*.98f,r*.98f)+Z*.018f;
                    V B=p+Arc(a+PI/n,r*.481f,r*.481f)+Z*.011f;
                    V C=p+Arc(a-PI/n,r*.481f,r*.481f)+Z*.011f;
                    V m=p+Z*.037f;
                    Face(A,B,m,c,k);Face(C,A,m,Tone(c,.78f),k);
                }
            }
            static void Disc(V p,float r,int c,int k){
                for(int j=0;j<18;j++)Face(p,p+Arc(j*PI/18,r,r),p+Arc((j+1)*PI/18,r,r),c,k);
            }
            static void Column(V p,float h,float r,int c){
                Stone(p+Y*.093f,2.96f*r,.186f,2.96f*r,c,rock);
                Tube(p+Y*.158f,p+Y*(h-.165f),r,c,carved,12,r*.879f,true);
                for(int j=0;j<10;j++){
                    V v=Polar(j*PI/5)*r;
                    Tube(p+Y*.367f+v*.973f,p+Y*(h-.4f)+v*.862f,r*.124f,Tone(c,.84f),carved,6);
                }
                for(int j=0;j<4;j++){
                    float y=j<2?.18f+j*.122f:h-.43f+(j-2)*.123f;
                    Tube(p+Y*y,p+Y*(y+.119f),r*(j==0?1.32f:1.12f),c,rock,14,r*(j==3?1.47f:1.16f),true);
                }
                Stone(p+Y*(h-.103f),3.03f*r,.21f,3.03f*r,c,rock);
                Rosette(p+Y*(h-.111f)+Z*1.525f*r,.092f,carved,c,8);
            }
            static void Window(float u,float y,float w,float h,int id){
                V p=new V(u,y,.116f),a=X*(w*.5f),b=Y*(h*.5f);
                Quad(p-a-b,p+a-b,p+a+b,p-a+b,0x342423,glass,Z);
                Disc(p+b,w*.505f,black,night);
                Arch(p+b+Z*.16f,.5f*w,.5f*w,.152f,.24f,0xc5a684);
                foreach(int s in new[]{-1,1}){
                    Stone(p+s*(a+X*.079f),.163f,h,.309f,0xcaa787);
                    if(id%3==0){
                        V panel=p+s*(a+X*.442f);
                        Stone(panel,.492f,h,.071f,oak,wood);
                        for(int i=0;i<11;i++)Stone(panel+Y*(i-5)*h/11+Z*.05f,.413f,h/15,.052f,iron,wood,0);
                    }
                }
                Stone(p-b+Z*.04f,w+.55f,.128f,.46f,0xdbbf9e);
                Stone(p+b+Z*.038f,w+.23f,.075f,.14f,iron,wood);
                Stone(p+Y*.17f+Z*.066f,.044f,h+.375f,.056f,iron,wood,0);
                Stone(p+Y*.286f+Z*.064f,w,.049f,.052f,iron,wood,0);
            }
            static void Door(V p,float r,float h,int id){
                V o=p+Z*.115f;
                Stone(o+Y*h*.5f,2*r,h,.12f,black,wood);
                Disc(o+Y*h+Z*.057f,r,0x241618,wood);
                for(int j=0;j<14;j++){
                    float u=((j+.5f)/7-1)*r;
                    float rise=h+Sqrt(Max(0,r*r-u*u))-.042f;
                    Stone(o+X*u+Y*(rise*.5f)+Z*.078f,2*r/14-.007f,rise,.041f,Tone(id%2==0?0x4b2420:0x382628,R(.8f,1.1f)),wood,.008f);
                }
                Arch(p+Y*h+Z*.451f,r,r,.318f,.409f,ivory);
                for(int s=-1;s<=1;s+=2){
                    Column(p+X*s*(r+.162f)+Z*.284f,h,.136f,ivory);
                    for(int k=0;k<3;k++){
                        V q=p+s*X*r*.505f+Y*(.26f+k*.765f)+Z*.23f;
                        Stone(q,r*.909f,.076f,.052f,black,bronze,.008f);
                        for(int j=-2;j<=2;j++)Tube(q+X*.176f*j+Z*.03f,q+X*.176f*j+Z*.051f,.016f,0xbd8954,bronze,6,-1,true);
                    }
                    if(id==0||id==3||id==8){
                        V o2=p+X*s*r*.51f+Y*2.303f+Z*.227f;
                        Rosette(o2,.231f,wood,0x96532e,12);
                        Rosette(o2+Y*-.788f,.131f,wood,0x803f27,8);
                        for(int j=0;j<20;j++){
                            float a=j*PI/10;
                            V e=o2+X*(.304f*Sin(a))+Y*(.478f*Cos(a));
                            V e2=o2+X*(.304f*Sin(a+.31416f))+Y*(.478f*Cos(a+.31416f));
                            Tube(e,e2,.013f,0x885437,wood,5);
                        }
                    }
                    V m=p+X*s*.211f+Y*1.27f+Z*.254f;
                    Rosette(m,.132f,bronze,0x986439,10);
                    Loop(m+Z*.057f-Y*.067f,X*.079f,Y*.089f,.016f,gilt,18);
                }
                for(int j=0;j<2;j++)Stone(p+new V(0,.046f-j*.12f,.422f+j*.221f),r*2+.86f+j*.193f,.122f,.614f,ash,rock);
            }
            // A flared, branching cross rooted in a wheel. The relief is built in
            // layers so the loops and buds pick up raking light at grazing angles.
            static void CrossStone(V p,float scale){
                V A(float x,float y,float z)=>p+new V(x,y,z)*scale;
                void Cord(V a,V b,float r,int c)=>Tube(a,b,r*scale,c,carved,7,-1,true);
                int c=0xc79570;
                Stone(A(0,1.41f,0),1.27f*scale,2.796f*scale,.337f*scale,c,rock,.061f);
                Stone(A(0,.127f,0),1.53f*scale,.31f*scale,.65f*scale,ash);
                Stone(A(0,2.814f,0),1.42f*scale,.169f*scale,.51f*scale,c);
                Stone(A(0,1.478f,.167f),.925f*scale,2.16f*scale,.034f*scale,0x744432,carved);
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<50;i++){
                        float a=PI*i/5,b=PI*(i+1)/5;
                        for(int l=-1;l<=1;l+=2)
                            Cord(A((.523f+l*.052f*Sin(a))*s,.31f+i*.048f,.197f+.026f*l*Cos(a)),A((.523f+l*.052f*Sin(b))*s,.31f+(i+1)*.048f,.197f+.026f*l*Cos(b)),.022f,ivory);
                    }
                    for(int j=0;j<2;j++)Rosette(A(.31f*s,1.33f+1.003f*j,.191f),.12f*scale,carved,c,9);
                }
                Rosette(A(0,.795f,.214f),.405f*scale,carved,ivory,18);
                V mid=A(0,1.85f,.232f);
                foreach(V v in new[]{X,-X,Y,-Y}){
                    V f=V.Cross(v,Z);float r=v==Y?.56f:v==-Y?.72f:.382f;
                    V end=mid+v*scale*r;
                    Cord(mid,end,.061f,ivory);
                    for(int s=-1;s<=1;s+=2){
                        V e=end+f*s*.112f*scale;
                        Cord(mid+s*f*.073f*scale,e,.018f,ivory);
                        Cord(end,e,.033f,c);
                        Rosette(e,.063f*scale,carved,ivory,6);
                    }
                }
                Rosette(mid+Z*.069f,.113f*scale,carved,ivory,8);
                for(int i=-3;i<=3;i++)Rosette(A(i*.163f,2.678f,.19f),.077f*scale,carved,cream,7);
            }
        }
    }
}
