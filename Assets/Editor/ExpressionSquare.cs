using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public static partial class BuildLane {
    static partial class Expressionism {
        const float square=-6.62f;
        static void MarketSquare(){
            Begin("DX Clock stair");
            B(0,-6.93f,49.48f,26,5.82f,4.93f,lead,stucco);
            B(0,square-1.83f,89,157,3.63f,75,0x483c43,stucco);
            // The cobbled fans are flush with the court. A row of pylons
            // stands at the same Z as the shared end stop of the street.
            V pivot=new V(2.74f,square,71.86f);
            for(int j=0;j<52;j++){
                V a=pivot+Dir(j*PI/26)*40,b=pivot+Dir((j+1)*PI/26)*40;
                Face(pivot,a,b,Pick(pewter,0x686277,0x70615a,0x54515b,0xbbaa8c),path);
            }
            for(int i=0;i<17;i++){
                float y=G(52)-(i+1)*(G(52)-square)/17;
                B(-.14f*i,y-.33f,52.08f+.375f*i,6.74f+i*.12f,.66f,.393f,Pick(0xb9a891,0x988475,0xa9a594),stucco);
                B(-.14f*i,y-.094f,52.273f+.375f*i,6.74f+i*.12f,.17f,.036f,soot,wood);
            }
            Fence(51.92f,G(52),10,1);
            for(int s=-1;s<=1;s+=2){
                B(8.25f*s,square+.83f,55,6.45f,2.3f,6.52f,slate,stucco);
                Thorn(new V(s*6.8f,square+1.92f,54.64f),s,1.46f);
                for(int j=0;j<4;j++){
                    float x=s*(14.66f+j*1.1f),z=56.96f+j*8.48f;
                    Village(new V(x,square,z),4.31f,R(6.3f,12.4f),s>0?-62:61,j);
                }
            }
            for(int j=-5;j<=5;j++){
                if(j==0||j==1)continue;
                Village(new V(1.4f+j*7.17f,square,80+R(0,4)),3.6f,R(5.56f,11.91f),180+R(-7,7),j);
            }
            for(int j=0;j<5;j++){
                int s=j%2==0?1:-1;
                Lamp(new V(s*(6.7f+j*.64f),square,59.34f+3.28f*j),s,1.34f);
            }
            Finish();
            Clock();
        }
        static void Clock(){
            Begin("DX Thirteenth hour",4.1f,square,76.81f,180);
            V Base(float y)=>new V(y<7?-.21f*y:.29f*(y-7)-1.47f,y,0);
            void Stage(float low,float high,float a,float b,int c){
                for(int s=-1;s<=1;s+=2){
                    V u=Base(low)+Z(s*a),v=Base(high)+Z(s*b);
                    Quad(u-X(a),u+X(a),v+X(b),v-X(b),s>0?c:lead,stucco);
                    Quad(Base(low)+X(s*a)-Z(a),Base(low)+X(s*a)+Z(a),Base(high)+X(s*b)+Z(b),Base(high)+X(s*b)-Z(b),s>0?carbon:slate,stucco);
                    Bar(u+X(a),v+X(b),.284f,.26f,pitch);
                    Bar(u-X(a),v-X(b),.284f,.26f,pitch);
                }
                Face(Base(low)+new V(-a,0,a+.029f),Base(high)+new V(-b,0,b+.029f),Base(low)+new V(.715f*a,0,a+.029f),lead,brush);
            }
            Stage(-1,7,4.03f,2.59f,0xb8aa8d);
            Stage(7,9.28f,2.59f,3.83f,0x897566);
            Stage(9.28f,16.32f,3.83f,3.81f,0xbfa977);
            foreach(float y in new[]{7f,9.28f,16.32f}){
                V at=Base(y);float r=y==7?6.2f:8.49f;
                B(at.x,y,0,r,.396f,r,pitch,wood);
                B(at.x,y+.214f,0,r-.25f,.117f,r-.2f,pearl,stucco);
            }
            for(int j=-1;j<=1;j++){
                V u=Base(.37f)+X(j*1.72f)+Z(4.13f),v=Base(5.9f)+X(j*1.39f)+Z(3.13f);
                Bar(u,v,.82f,.37f,pitch);
                Bar(u+Z(.21f)+Y(.86f),v+Z(.18f),.187f,.195f,lamp,glow);
            }
            V dial=Base(12.91f)+Z(4.1f);
            V U=new V(1,-.126f,0),T=new V(.22f,1,0);
            V At(float a,float r)=>dial+(U*Sin(a)+T*Cos(a))*r;
            for(int j=0;j<60;j++){
                float a=j*PI/30,b=(j+1)*PI/30;
                Face(dial,At(a,2.91f),At(b,2.91f),butter,glow);
                Quad(At(a,2.91f),At(b,2.91f),At(b,3.35f),At(a,3.35f),soot,wood);
                Quad(At(a,3.35f),At(b,3.35f),At(b,3.35f)-Z(1),At(a,3.35f)-Z(1),lead,wood);
                Bar(At(a,j%5==0?2.12f:2.59f)+Z(.045f),At(a,2.81f)+Z(.045f),j%5==0?.159f:.047f,.052f,pitch);
                if(j%5==0)Diamond(At(a,3.133f)+Z(.04f),.084f,.133f,pearl,type);
            }
            foreach(float a in new[]{-.39f,1.99f}){
                V tip=At(a,a<0?2.54f:1.87f)+Z(.164f);
                Face(dial-X(.256f)+Z(.164f),dial+X(.256f)+Z(.164f),tip,pitch,wood);
                Bar(dial+Z(.142f),tip,.109f,.08f,pitch);
            }
            Tube(dial,dial+Z(.26f),.241f,pitch,wood,10,-1,true);
            V spire=Base(16.37f)+Y(8.82f)-X(3.14f);
            for(int j=0;j<4;j++){
                V a=Base(16.37f)+Dir((j+.5f)*PI/2)*6.297f;
                V b=Base(16.37f)+Dir((j+1.5f)*PI/2)*6.297f;
                Face(a,b,spire,j==0?slate:pitch,roof);Bar(a,spire,.242f,.24f,pitch);
                Tube(a,a+Y(2.1f)+X(.63f),.68f,carbon,roof,5,.018f);
            }
            Bar(spire,spire+Y(2.6f),.113f,.104f,pitch);
            Face(spire+Y(2.48f),spire+Y(1.24f),spire+Y(2.96f)+X(3.96f),oxblood,brush);
            Finish();
        }
        static void SouthGate(){
            Begin("DX Gate of the weavers");
            float y=G(-14);
            B(0,y-1.28f,-38.1f,112,2.5f,48.52f,carbon,stucco);
            Fence(-13.98f,y,8,-1);
            for(int j=0;j<22;j++){
                float h=y+.262f*j;
                B(.15f*j,h-3.1f,-14.34f-.494f*j,9.06f-j*.146f,6.18f,.504f,j%2==0?0xa99b84:pewter,stucco);
                B(.15f*j,h-.188f,-14.079f-.494f*j,9.05f-j*.146f,.166f,.042f,soot,wood);
            }
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<3;j++)
                    Village(new V(s*(8.03f+7.47f*j),y,-20.8f-R(0,2)),3.83f,j==0?12:8,0,j);
                Thorn(new V(s*5.81f,y,-16.9f),s,1.25f);
            }
            B(3,y+2.73f,-37.54f,23,5.43f,25,pewter,stucco);
            for(int j=-3;j<=3;j++)Village(new V(j*6.52f,y+5.32f,-34.6f-R(0,3.72f)),3.5f,j==0?9.7f:6.16f,4,j);
            V apex=new V(2.68f,11.08f,-18.6f);
            for(int s=-1;s<=1;s+=2){
                V a=new V(s*4.92f,.92f,-18.6f),b=new V(s*3.6f+1.13f,6.49f+s*1.03f,-18.6f);
                Bar(a,b,1.36f,1.36f,soot);Bar(b,apex,1.29f,1.39f,pitch);
                Bar(a+Z(.71f),b+Z(.71f),.251f,.11f,pearl);Bar(b+Z(.71f),apex+Z(.71f),.177f,.11f,pearl);
                Bar(b,b+Y(2.48f)+X(s*1.21f),.46f,.482f,soot);
                Diamond(b+Z(.81f),.492f,.7f,carbon,wood);
                Diamond(b+Z(.85f),.29f,.43f,butter,glow);
                Bar(b,new V(6.12f*s,9.16f,-21.04f),.32f,.542f,carbon);
            }
            Tube(apex,apex-Y(2.21f),.061f,pitch,wrought);
            Lantern(apex-Y(2.2f),1.89f);
            Finish();
        }
        static void Fence(float z,float y,int count,int s){
            B(0,y-.21f,z,2*count,.76f,.31f,lead,stucco);
            B(0,y+.177f,z,2*count,.108f,.379f,pewter,stucco);
            for(int j=-count;j<count;j++){
                float top=.81f+.152f*Sin(j*1.93f);
                V a=new V(j,y+.2f,z),b=a+X(1);
                V d=a+Y(top),c=b+Y(.81f+.152f*Sin((j+1)*1.93f));
                Bar(a,d+Y(.14f),.074f,.076f,pitch);
                Bar(c,d,.069f,.092f,pitch);
                for(int k=1;k<=3;k++){
                    V foot=a+X(k*.25f),head=V.Lerp(d,c,k*.25f)+X(.089f*(k==2?1:-1));
                    Bar(foot,head+Y(.114f),.036f,.046f,soot);
                    Face(head-X(.058f),head+X(.058f),head+Y(k==2?.311f:.207f),pitch,wood);
                }
                if(j%3==0&&j!=0)Lantern(d+Y(.73f),.82f);
            }
        }
        static void Village(V basePt,float w,float h,float yaw,int id){
            V u=Dir(-yaw*Deg2Rad),n=V.Cross(u,V.up);
            float lean=R(-1.79f,1.79f),slant=R(-.21f,.21f);
            V F(float x,float y,float d=0)=>basePt+u*(x+lean*y/h)+Y(y+slant*x*y/h)+n*d;
            V a=F(-w,-1.25f),b=F(w,-1.25f),d=F(-w,h),c=F(w,h),tip=F(w*R(-.73f,.73f),h+R(3.2f,8.65f));
            int tint=Pick(0xbaa283,0x907570,0x88899a,0xa29b8d,0x534e61);
            Quad(a,b,c,d,tint,stucco);
            Face(c,d,tip,tint,stucco);
            V back=n*6.31f;
            Quad(c,d,d-back,c-back,carbon,stucco);
            Quad(a-back,b-back,c-back,d-back,carbon,stucco);
            Face(c-back,d-back,tip-back,slate,roof);
            for(int s=-1;s<=1;s+=2){
                V p=s<0?a:b,q=s<0?d:c;
                Quad(p,q,q-back,p-back,s<0?lead:carbon,stucco);
                Quad(q+n*.41f,tip+n*.41f,tip-back,q-back,s<0?slate:soot,roof);
                Bar(q+n*.42f,tip+n*.42f,.288f,.29f,pitch);
                Bar(p,q,.207f,.199f,carbon);
            }
            Face(a+n*.027f,d+n*.027f,c+n*.027f,0x534c57,brush);
            Face(c+n*.047f,d+n*.047f,tip+n*.047f,Tone(tint,.718f),brush);
            Bar(c,d,.223f,.17f,pitch);
            V attic=V.Lerp((d+c)*.5f,tip,.349f)+n*.119f;
            Quad(attic-u*.522f,attic-Y(.862f),attic+u*.522f,attic+Y(.862f),pitch,wood);
            Bar(attic+Y(.53f),attic-Y(.347f),.141f,.145f,lamp,glow);
            V L=F(-w,.36f,.126f),Rim=F(w,.36f,.126f);
            Bar(L,Rim,.123f,.161f,carbon);
            for(int k=0;k<h/3-.18f;k++){
              if(k>0)Bar(F(-w,k*2.73f,.092f),F(w,k*2.73f,.092f),.122f,.13f,soot);
              for(int j=-1;j<=1;j++){
                float x=j*w*.584f,y=1.48f+2.73f*k;
                if(y>h-1.07f)continue;
                if(k==0&&j==0){
                    V l=F(-.92f,-.06f,.173f),r=F(.83f,-.06f,.173f);
                    V z=F(.67f,2.56f,.173f),v=F(-.91f,2.07f,.173f);
                    Quad(l,r,z,v,pitch,wood);
                    Bar(l,v,.187f,.158f,lead);
                    Bar(v,z,.199f,.161f,pewter);
                    Bar(r,z,.178f,.155f,carbon);
                    V q=F(0,1.4f,.213f);
                    Quad(q-u*.294f,q-Y(.54f),q+u*.294f,q+Y(.541f),id%3==0?lamp:lead,glow);
                    Bar(l+n*.16f,r+n*.16f,.31f,.543f,pewter);
                    continue;
                }
                int tone=R()<.34f?lamp:pitch;
                Quad(F(x-.49f,y-.99f,.077f),F(x+.49f,y-.81f,.077f),F(x+.417f,y+.86f,.077f),F(x-.29f,y+.683f,.077f),tone,glow);
                Bar(F(x-.07f,y-.98f,.134f),F(x+.13f,y+.89f,.134f),.078f,.085f,carbon);
                Bar(F(x-.58f,y+.14f,.135f),F(x+.62f,y+.33f,.135f),.082f,.086f,soot);
                Bar(F(x-.643f,y-.99f,.147f),F(x+.641f,y-.81f,.147f),.124f,.311f,soot);
                Face(F(x-.51f,y-.97f,.054f),F(x-.31f,y+.69f,.054f),F(x-1.27f,y+.04f,.054f),carbon,brush);
              }
            }
            V chimney=V.Lerp(c,tip,.26f)-n*2;
            Bar(chimney-Y(1.38f),chimney+Y(3.37f)-u*.86f,.684f,.799f,carbon);
        }
        static void DistantHills(){
            Begin("DX Gallows hill");
            for(int j=0;j<64;j++){
                float a=j*(PI/32),r=R(78,97);
                V dir=Dir(a),across=V.Cross(dir,V.up);
                V p=new V(0,-24,18)+dir*r;
                float height=R(17,28)+3.07f*Sin(7*a);
                V top=p+Y(height);
                Box(p+Y((height-5)*.5f),across*8,Y((height+5)*.5f),dir*12,Pick(lead,carbon,slate),backdrop);
                Tube(top,top+Y(R(5,13))+across*R(-9,9),9.47f,Pick(carbon,soot,lead),roof,4,.032f);
                if(j%3==0&&dir.z<.91f)Tube(top,top+Y(17.33f)+X(2.76f),2.13f,pitch,wood,5,.083f);
            }
            Finish(false);
        }
    }
}
