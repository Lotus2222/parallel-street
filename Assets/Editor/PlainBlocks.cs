using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        const int pnPorcelain=970,pnRender=971,pnConcrete=972;
        // A chipped edge or a damp patch on a wall. Keep the irregular contour
        // in local metres, even on the narrow sides of the tiled pillars.
        static void PnScar(V p,float w,float h,int color,int kind,int steps=15){
            V start=p+X*w,prev=start;
            for(int i=1;i<=steps;i++){
                float a=i*2f*PI/steps, r=R(.55f,1.03f);
                V q=i==steps?start:p+(X*(Cos(a)*w)+Y*(Sin(a)*h))*r;
                Face(p,prev,q,color,kind);
                prev=q;
            }
        }
        static void PnSchool(){
            var save=Random.state;
            Random.InitState(13707);
            Begin("PN County school",-5.81f,G(22),22,90);
            const int old=0xb2aa91, chalk=0xd4ceae, rust=0x6b4937, wet=0x534f40;
            const float inner=1.805f,outer=3.183f;
            for(int s=-1;s<=1;s+=2){
                // Brick enclosure follows the incline in courses, with traces
                // of the limewashed render still clinging around each slogan.
                float x=5.15f*s, y=.365f*s;
                B(x,y+.942f,-.357f,3.51f,3.24f,.544f,0x88553f,Brick);
                B(x,y+1.338f,-.07f,3.487f,2.438f,.145f,0xc6bda0,pnRender);
                B(x,y+2.624f,-.316f,3.55f,.145f,.777f,0x736b58,Mason);
                B(x,y+2.524f,-.312f,3.495f,.05f,.714f,wet,Mason);
                B(x,y+.948f,.024f,3.5f,.058f,.136f,0x80775e,Mason);
                B(x,y+.061f,-.252f,3.527f,.403f,.64f,0x6a6450,Mason);
                B(s*6.82f,y+1.242f,-.25f,.371f,3.253f,.754f,0x885239,Brick);
                B(s*6.82f,y+2.927f,-.257f,.467f,.12f,.811f,0x867964,Mason);
                for(int i=0;i<19;i++){
                    float u=x+R(-1.53f,1.53f),rise=R(.093f,.397f);
                    PnScar(new V(u,y+.245f+rise*.42f,.007f+i*.00025f),R(.09f,.327f),rise,Pick(0x856254,0x7c614f,0x564639),Brick,21);
                }
                for(int i=0;i<15;i++){
                    float u=x+R(-1.51f,1.51f),v=R(.069f,.221f);
                    PnScar(new V(u,y+2.494f-v*.27f,.007f+i*.00026f),R(.07f,.286f),v,Pick(0x625746,0x554538,0x493f33),Mason);
                }
                for(int i=0;i<9;i++){
                    V a=new V(x+R(-1.41f,1.41f),y+2.395f,.015f);
                    Face(a,a+X*R(.012f,.044f),a-Y*R(.14f,.64f)+X*R(-.034f,.034f),0x776f5e,Mason);
                }
                Letter(s==1?"好好学习":"天天向上",new V(s*5.061f,y+1.619f,.019f),Z,2.968f,.715f,0x39231d,1003);
                // Long side wall and the high, dark windows behind it.
                B(s*6.865f,y+.937f,-8.388f,.322f,3.262f,15.601f,0x78685c,pnRender);
                B(s*6.865f,y+2.62f,-8.386f,.422f,.108f,15.61f,0x5d544a,Mason);
                for(int j=0;j<5;j++){
                    float z=-1.84f-j*3.19f;
                    B(s*6.865f,y+.945f,z,.448f,3.438f,.387f,0x754c40,Brick);
                    B(s*6.865f,y+2.723f,z,.521f,.138f,.439f,0x837765,Mason);
                }

                // Two deep pairs of square piers, an open barred frieze above,
                // and a separate pedestrian gate well behind each shadow line.
                foreach(float u in new[]{inner,outer}){
                    B(u*s,1.251f,.056f,.55f,4.244f,1.11f,chalk,pnPorcelain);
                    B(u*s,3.33f,.049f,.585f,.126f,1.201f,old,pnPorcelain);
                    B(u*s,3.217f,.05f,.557f,.057f,1.141f,0x998d76,pnPorcelain);
                    for(int i=0;i<9;i++){
                        V p=new V(s*u+R(-.169f,.169f),R(.15f,3.136f),.616f+i*.0003f);
                        PnScar(p,R(.008f,.086f),R(.014f,.09f),0x6f6653,Mason,11);
                    }
                }
                B(2.496f*s,1.029f,-.469f,.863f,3.215f,.096f,0x242523,Steel);
                B(2.497f*s,2.677f,-.421f,.872f,.134f,.13f,pnJoint,Steel);
                for(int j=0;j<7;j++)B((2.109f+.13f*j)*s,2.969f,-.475f,.033f,.668f,.042f,pnIron,Steel);
                for(int j=0;j<7;j++)B((1.822f+.236f*j)*s,3.839f,.139f,.093f,.785f,.712f,old,pnPorcelain);
                B(s*3.403f,3.838f,.083f,.22f,.794f,.943f,old,pnPorcelain);

                // Riveted enamel leaves. Keep the folds shallow; much of the
                // original cobalt has oxidised to a dull slate around the seam.
                B(.765f*s,1.279f,-.021f,1.535f,2.233f,.116f,0x19325a,Steel);
                for(int i=0;i<4;i++){
                    float u=(.19f+i*.378f)*s;
                    B(u,1.284f,.04f,.364f,2.164f,.026f,Pick(0x203f68,0x20395f,0x1d3861),Steel);
                    for(int j=0;j<3;j++){
                        V p=new V(u+R(-.107f,.107f),R(.221f,.602f),.056f+j*.0004f);
                        PnScar(p,R(.013f,.071f),R(.012f,.081f),0x745240,Steel,11);
                    }
                }
                foreach(float h in new[]{.212f,2.341f}){
                    B(s*.766f,h,.059f,1.518f,.082f,.068f,0x24395a,Steel);
                    for(int j=0;j<8;j++){
                        V p=new V(s*(.112f+j*.18f),h,.09f);
                        Tube(p,p+Z*.021f,.012f,0x675549,Steel,6,-1,true);
                    }
                }
                B(s*.027f,1.282f,.057f,.047f,2.236f,.077f,0x1e2c40,Steel);
                for(int j=0;j<3;j++){
                    float v=.366f+j*.899f;
                    B(1.434f*s,v,.082f,.247f,.087f,.048f,0x2e3941,Steel);
                    Tube(new V(1.49f*s,v-.091f,.105f),new V(1.49f*s,v+.091f,.105f),.039f,rust,Steel,8,-1,true);
                }
                Tube(new V(s*.144f,1.031f,.141f),new V(s*.144f,1.276f,.141f),.014f,0x63544a,Steel,7);
                foreach(float h in new[]{1.029f,1.28f})B(.144f*s,h,.096f,.038f,.052f,.106f,rust,Steel);
            }
            B(0,1.393f,.106f,.56f,.054f,.038f,pnIron,Steel);
            B(.064f,1.342f,.143f,.083f,.114f,.042f,0xb69962,Steel);
            B(.064f,1.35f,.167f,.012f,.036f,.009f,pnJoint,Steel);
            B(0,1.929f,.062f,.37f,.286f,.022f,0x676960,Steel);
            for(int i=0;i<5;i++)B(0,2.025f-i*.041f,.077f,i==0?.132f:.303f,.016f,.007f,0x433c35,Wood);
            B(inner,1.773f,.633f,.207f,.249f,.041f,0x254363,Steel);
            Letter("36",new V(inner,1.775f,.656f),Z,.174f,.148f,0xb7bcb1);
            // The name was painted on a plaster patch. Only fragments of the
            // first two characters remain, and there is no working light.
            B(0,3.409f,.077f,7.193f,.165f,1.28f,old,pnPorcelain);
            B(0,3.842f,.06f,3.59f,.768f,1.068f,old,pnPorcelain);
            B(0,3.856f,.607f,3.273f,.599f,.062f,0xb7ac91,pnRender);
            B(0,4.277f,.055f,7.421f,.202f,1.559f,0xb5ab93,pnPorcelain);
            B(0,4.408f,.049f,7.462f,.067f,1.609f,wet,Mason);
            B(0,4.153f,.666f,7.335f,.049f,.109f,0x4c453a,Mason);
            for(int i=0;i<4;i++){
                float x=1.11f-i*.74f;
                Letter("红星小学".Substring(i,1),new V(x,3.839f,.642f),Z,.548f,.537f,
                    i<2?0x80725b:i==2?0x534733:0x3d352a,1003);
                for(int j=0;j<15-i*4;j++)
                    PnScar(new V(x+R(-.204f,.204f),3.858f+R(-.16f,.16f),.645f+j*.00031f),
                        R(.022f,.14f),R(.024f,.113f),Pick(0xb8af97,0xa29b82,0x998e74),Mason);
            }
            for(int i=-5;i<=5;i++){
                V p=new V(i*.646f,4.433f,.629f);
                Tube(p,p+Y*R(.07f,.12f),.011f,rust,Steel,5);
                if(i<5)Tube(p+Y*.053f,p+Y*.053f+X*.647f,.009f,pnIron,Steel,5);
            }
            PnCable(new V(-3.449f,4.074f,.211f),new V(-6.788f,2.783f,-.291f),.237f,.015f);
            // Match the existing inclined pavement. A patched concrete apron
            // and short concrete stubs stop well short of the playable lane.
            V slope=X+Y*.072f;
            PlainBox(new V(0,.041f,1.203f),slope*3.745f,Y*.056f,Z*1.289f,0x777564,Mason);
            B(0,.005f,.123f,3.14f,.326f,.739f,0x7c7867,Mason);
            for(int i=0;i<6;i++){
                V a=slope*(3.833f+.492f*i)+Z*1.84f+Y*.065f;
                V b=a+Y*.482f+X*R(-.043f,.047f);
                Tube(a,b,.082f,0xb6b29d,Mason,10,.063f,true);
                Tube(a,a+Y*.066f,.106f,0x675d50,Mason,9,-1,true);
            }
            for(int i=0;i<16;i++){
                V p=slope*R(-3.1f,3.1f)+Z*R(.81f,1.42f)+Y*.099f;
                for(int j=0;j<11;j++){
                    V t=p+slope*R(-.086f,.085f)+Z*R(.026f,.091f);
                    Quad(p,t,t+slope*.014f,p+slope*.012f,0x3d3b34,Mason,Y);
                    p=t;
                }
            }
            B(.12f,1.662f,-12.483f,12.941f,4.864f,5.821f,0x736f5e,pnRender);
            B(.12f,4.158f,-12.425f,13.422f,.181f,6.217f,0x585343,Mason);
            for(int i=-2;i<=2;i++)PnWindow(2.432f*i,2.47f,-9.485f,1.737f,1.748f,3,0x675f4b);
            Finish();
            PnRelay();
            Random.state=save;
        }
        static void PnRelay(){
            Begin("PN County relay",-33.6f,G(22),22.84f);
            V corner(int ix,float y){
                float angle=.36f+ix*PI*.5f;
                return Y*y+(X*Cos(angle)+Z*Sin(angle))*(.625f+2.096f*Pow(Clamp01(1f-y/23.55f),1.26f));
            }
            for(int k=0;k<4;k++){
                V foot=corner(k,0);
                B(foot.x,-.177f,foot.z,1.087f,1.486f,1.087f,pnShale,Mason);
                for(int j=0;j<15;j++){
                    float f=1.57f*j;
                    V a=corner(k,f),b=corner(k+1,f),c=corner(k,f+1.57f),d=corner(k+1,f+1.57f);
                    Tube(a,c,.092f-j*.0035f,0x625f56,Steel,6);
                    Edge(a,b,.064f,pnIron,Steel);
                    Edge(a,d,.043f,pnIron,Steel);
                    Edge(b,c,.038f,pnIron,Steel);
                    if(j%3==1)Edge((a+c)/2,(b+d)/2,.047f,0x554c42,Steel);
                    if(k==1){
                        Tube(a+Z*.164f,c+Z*.164f,.01f,pnJoint,Steel,5);
                        Tube(a+Z*.531f,c+Z*.531f,.01f,pnJoint,Steel,5);
                        for(int i=0;i<5;i++){
                            V step=V.Lerp(a,c,i*.2f);
                            Tube(step+Z*.162f,step+Z*.535f,.014f,pnIron,Steel,5);
                        }
                    }
                }
            }
            // Uneven bays of sector panels, a bent feeder loop and landings.
            for(int j=0;j<3;j++){
                float h=new[]{11.03f,17.31f,21.99f}[j],r=2.14f-j*.442f;
                V hub=Y*h;
                Tube(hub,hub+Y*.111f,r,pnIron,Steel,14,-1,true);
                for(int t=0;t<2;t++)PnLoop(hub+Y*(.48f+t*.451f),X*r,Z*r,.023f,pnJoint,14);
                for(int k=0;k<14;k++){
                    float a=k*PI/7;
                    V n=X*Cos(a)+Z*Sin(a),u=V.Cross(n,Y),p=hub+n*r;
                    Tube(p,p+Y*.924f,.027f,pnJoint,Steel,5);
                    if(k%5!=0)continue;
                    Edge(p-Y*.013f,hub-Y*.71f+n*(r*.502f),.063f,pnIron,Steel);
                    V b=p+n*.16f;
                    for(int t=0;t<2;t++){
                        V t0=b+u*(t*.477f-.21f);
                        PlainBox(t0+Y*1.419f,u*.147f,Y*.937f,n*.084f,t==0?0x77766e:0x645f50,Steel);
                        PnCable(t0+Y*.483f,p-Y*.157f,.448f,.023f);
                    }
                }
            }
            Tube(Y*21.4f,Y*26.3f,.083f,pnIron,Steel,8,.044f);
            Tube(Y*26.297f,Y*27.55f,.033f,pnIron,Steel,6,.014f);
            Finish(false);
        }
        // Shallow pressed-metal dishes lean up and slightly away from the
        // building. Each has a mounting arm, receiver and loose coax return.
        static void PnDish(V p,float yaw,float r){
            V n=new V(Sin(yaw),.333f,Cos(yaw)).normalized;
            V u=V.Cross(Y,n).normalized,t=V.Cross(n,u);
            V point(int step,float d){
                float a=step*PI/10;
                return p+(u*Cos(a)+t*Sin(a))*(r*d)+n*(r*.242f*d*d);
            }
            int col=Pick(0xb2b4b1,0xaca9a0,0x989999,0xc0bbad);
            for(int i=0;i<20;i++){
                Face(p,point(i,.57f),point(i+1,.57f),col,Steel);
                Quad(point(i,.57f),point(i,1),point(i+1,1),point(i+1,.57f),col,Steel);
                Quad(point(i,1),point(i,1)-n*.016f,point(i+1,1)-n*.016f,point(i+1,1),0x858580,Steel);
            }
            Tube(p-n*.051f,p+n*.013f,r*.101f,0x783c33,Steel,7,-1,true);
            V a=new V(p.x,p.y-.267f,.027f);
            B(a.x,a.y,a.z,.136f,.187f,.107f,0x684435,Steel);
            Edge(a,p-Y*.194f-Z*.068f,.041f,0x644c43,Steel);
            Tube(p-Y*.217f-Z*.068f,p-n*.015f,.021f,pnIron,Steel,7);
            V tip=p+n*(r*1.125f)-t*r*.387f;
            Tube(point(15,1),tip,.012f,pnIron,Steel,6);
            Tube(tip-n*.018f,tip+n*.053f,.022f,0x7b7364,Steel,6,-1,true);
            PnCable(p-n*.043f,a+X*.143f,.34f,.008f);
        }
        // A full pane is kept behind the sash so WindowSurvey still reads
        // the actual opening. Glass and transoms never emit light.
        static void PnSash(float x,float y,float w,float h,int bay,int floor,float depth){
            int count=bay==0||w<1.36f?2:(floor+bay)%3==0?3:2;
            int frame=Pick(0x848278,0x62635e,0x5a5851,0x645345,0xada99d);
            int pane=Pick(0x1b262c,0x14212a,0x22292b,0x14181d,0x222e32,0x12161a);
            float low=y-h*.5f,high=y+h*.5f,bar=high-R(.333f,.413f);
            V a=new V(x-w*.5f,low,depth);
            Quad(a,a+X*w,a+X*w+Y*h,a+Y*h,pane,3,Z);
            for(int s=-1;s<=1;s+=2){
                B(x,y+s*h*.5f,depth+.029f,w+.024f,.067f,.093f,frame,Steel);
                B(x+s*w*.5f,y,depth+.029f,.055f,h,.093f,frame,Steel);
            }
            B(x,bar,depth+.038f,w,.054f,.093f,frame,Steel);
            for(int j=1;j<count;j++){
                float u=x+w*(j/(float)count-.5f);
                B(u,y,depth+.027f,.045f,h,.089f,frame,Steel);
                B(u-.043f,(low+bar)*.5f,depth+.053f,.028f,bar-low,.071f,frame,Steel);
                B(u-.059f,y-.21f,depth+.096f,.019f,.113f,.018f,pnIron,Steel);
            }
            if((bay+floor*2)%4==0){
                // A top light left ajar.
                float left=x-w*.5f+.031f,width=w/count-.064f;
                V hinge=new V(left,high-.036f,depth+.073f);
                V tip=hinge+Y*(bar-high+.073f)+Z*.103f;
                Quad(hinge,tip,tip+X*width,hinge+X*width,0x18252c,Glass);
                Edge(hinge,tip,.024f,frame,Steel);
                Edge(hinge+X*width,tip+X*width,.024f,frame,Steel);
                Edge(tip,tip+X*width,.034f,frame,Steel);
            }
            if(floor>0)return;
            // Welded grilles project past the sill, with a turned return.
            int bars=CeilToInt(w/.121f);
            for(int i=0;i<=bars;i++){
                float dx=w*(i/(float)bars-.5f);
                B(x+dx,y,.157f,.016f,h+.128f,.022f,0x473e36,Steel);
            }
            for(int i=-1;i<=1;i++){
                float v=y+i*(h*.5f+.041f);
                B(x,v,.168f,w+.031f,.029f,.032f,pnIron,Steel);
                for(int s=-1;s<=1;s+=2)B(x+w*s*.5f,v,.046f,.024f,.029f,.264f,0x554238,Steel);
            }
            B(x,high+.086f,.052f,w+.123f,.053f,.411f,0x4c4940,Steel);
            if(bay==-2||bay==1){
                for(int i=0;i<9;i++)
                    B(x-w*.238f,bar-.071f-i*.106f,depth+.069f,w*.413f,.069f,.012f,0x434743,Steel);
            }
        }
        static void PnFlats(float z,float dist,float width,int floors,int color,bool home){
            var save=Random.state;
            Random.InitState(13013+floors);
            Begin(home?"PN Number fourteen":"PN Family block "+floors,dist,G(z),z,-90);
            // The old work-unit flats step down the road. A continuous
            // concrete spandrel between each storey is the main silhouette.
            int levels=floors==2?4:5;
            int ash=home?0x897e74:floors==3?0x787064:0x928a7d;
            int edge=Tone(ash,.77f);
            const float pitch=2.905f;
            float height=pitch*levels+.476f,bay=width/5;
            B(0,height*.5f-.495f,-4.47f,width,height+.99f,8.56f,0x302d2b,pnConcrete);
            B(0,-.16f,-.083f,width,1.63f,.292f,edge,pnConcrete);
            B(0,.662f,-.034f,width,.061f,.231f,0x58564f,Mason);
            for(int i=0;i<3;i++){
                B(0,height+.096f*i,-4.241f,width+.24f*i,.108f,8.759f+.241f*i,i==1?0x55504a:ash,pnConcrete);
            }
            for(int s=-1;s<=1;s+=2){
                // Deep return into the alley and high patched side wall.
                B(s*(width*.5f-.149f),height*.5f-.235f,-4.373f,.309f,height+.451f,8.638f,ash,pnConcrete);
                for(int f=0;f<levels;f++)for(int j=0;j<2;j++){
                    float y=1.838f+pitch*f,d=-2.09f-j*3.974f;
                    B(s*(width*.5f+.028f),y,d,.056f,1.433f,1.574f,0x14181c,Glass);
                    for(int k=-1;k<=1;k++)B(s*(width*.5f+.069f),y,d+k*.776f,.061f,1.493f,.05f,0x636259,Steel);
                    B(s*(width*.5f+.083f),y+.323f,d,.066f,.059f,1.58f,0x77746c,Steel);
                    B(s*(width*.5f+.075f),y-.764f,d,.191f,.131f,1.721f,edge,Mason);
                }
            }
            B(.505f,height+.936f,-3.342f,3.446f,1.667f,3.806f,edge,pnConcrete);
            B(.505f,height+1.795f,-3.342f,3.718f,.17f,4.192f,0x655f5b,pnConcrete);
            for(int f=0;f<levels;f++){
                float y=1.856f+pitch*f,low=y-.814f,high=y+.814f;
                float top=f==levels-1?height:low+pitch;
                B(0,(high+top)*.5f,-.105f,width,top-high,.206f,Tone(ash,R(.93f,1.05f)),pnConcrete);
                B(0,high+.058f,.018f,width,.119f,.13f,edge,pnConcrete);
                if(f==0)for(int s=-1;s<=1;s+=2)
                    B(s*(width*.25f+.46f),.826f,-.117f,width*.5f-.92f,.439f,.225f,ash,pnConcrete);
                for(int j=-2;j<=2;j++){
                    float x=bay*j,w=j==0?1.084f:bay*(Abs(j)==2?.641f:.729f);
                    if(j==0&&f==0)w=1.79f;
                    for(int s=-1;s<=1;s+=2){
                        float u=x+s*(bay+w)*.25f;
                        B(u,y,-.103f,(bay-w)*.5f,1.641f,.214f,ash,pnConcrete);
                    }
                    if(j==0&&f==0)continue;
                    PnSash(x,y,w,1.628f,j,f,-.155f);
                    B(x,low-.055f,-.021f,w+.224f,.112f,.263f,edge,pnConcrete);
                    B(x,low-.119f,.021f,w+.219f,.024f,.129f,0x4e483e,pnConcrete);
                    if(f==0)continue;
                    for(int k=0;k<9;k++){
                        float drop=R(.108f,.955f);
                        V a=new V(x+R(-.49f,.49f)*w,low-.125f,.004f+.00019f*k);
                        Face(a,a-X*R(.007f,.063f),a-Y*drop+X*R(-.024f,.026f),Tone(ash,R(.56f,.87f)),pnConcrete);
                    }
                    if(Abs(j)==1||f%2==1){
                        for(int s=-1;s<=1;s+=2){
                            V a=new V(x+s*(w*.5f-.092f),low+.129f,.013f);
                            Edge(a-Z*.139f,a+Z*.427f,.024f,0x45372f,Steel);
                            Edge(a-Y*.215f,a+Z*.222f,.014f,0x45372f,Steel);
                        }
                        if((j+f)%3!=0){
                            V a=new V(x,low+.112f,.39f);
                            Tube(a-X*w*.5f,a+X*w*.5f,.011f,0x64594f,Steel,5);
                        }
                    }
                    if(j!=0 && (f*5+j*3+floors*2+13)%7<2 && (f!=1||j!=2))
                        PnDish(new V(x+w*R(-.24f,.24f),low+.266f,.37f),R(-.88f,.26f),R(.235f,.293f));
                }
            }
            for(int j=0;j<3;j++){
                float x=j==0?-width*.477f:j==1?width*.476f:-bay*1.495f;
                float baseY=.231f-.072f*x;
                int pc=j==1?0x797468:0xa9a399;
                V a=new V(x,baseY,.103f);
                Tube(a,new V(x,height,.103f),.055f,pc,Steel,9);
                Tube(a,a+Z*.127f-Y*.078f,.061f,pc,Steel,8);
                Tube(a+Z*.123f-Y*.077f,a+Z*.131f-Y*.082f,.044f,pnJoint,Steel,8,-1,true);
                for(float yy=baseY+.316f;yy<height;yy+=1.492f){
                    V p=new V(x,yy,.103f);
                    Tube(p,p+Y*.052f,.068f,0x473d34,Steel,7);
                    B(x,yy+.024f,.038f,.193f,.04f,.079f,0x483c31,Steel);
                }
            }
            for(int i=0;i<3;i++){
                V a=new V(-width*.5f,3.492f+i*.082f,.178f);
                V b=a+X*(width*.52f)+Y*.173f;
                PnCable(a,b,.27f+i*.074f,.011f);
                PnCable(b,a+X*width+Y*.242f,.323f+i*.08f,.013f);
            }
            V meter=new V(-width*.313f,2.931f,.104f);
            B(meter.x,meter.y,meter.z,.326f,.509f,.195f,0x615f54,Steel);
            B(meter.x,meter.y+.084f,.208f,.173f,.131f,.026f,0x242522,Steel);
            PnLoop(meter+X*.291f-Y*.047f,X*.142f,Y*.17f,.018f,pnJoint,16);
            PnCable(meter+Y*.23f,meter+Y*.537f+X*.269f,.081f,.016f);
            PnCable(meter+X*.152f,meter+X*.392f+Y*.474f,.173f,.013f);
            // The door and the blue enamel '14' share the original anchor.
            PnStairs(0,.268f,2.139f,.746f,2,.134f);
            B(0,1.395f,-.052f,1.809f,2.709f,.302f,edge,pnConcrete);
            B(0,1.394f,.131f,1.651f,2.331f,.111f,pnJoint,Steel);
            for(int s=-1;s<=1;s+=2){
                B(s*.395f,1.404f,.194f,.765f,2.212f,.092f,0x35413c,Steel);
                B(s*.395f,.822f,.238f,.588f,.844f,.046f,0x252e2b,Steel);
                B(s*.395f,1.863f,.237f,.589f,.869f,.051f,0x11181c,Glass);
                for(int j=0;j<6;j++)B(s*.395f,1.481f+.146f*j,.282f,.611f,.02f,.034f,0x4c4943,Steel);
                B(s*.118f,1.359f,.311f,.038f,.392f,.066f,0x958876,Steel);
                Edge(new V(s*.83f,2.752f,.708f),new V(s*.83f,3.129f,.022f),.037f,0x555048,Steel);
            }
            B(0,2.765f,.355f,2.427f,.153f,.868f,edge,pnConcrete);
            B(0,2.761f,.797f,2.457f,.173f,.07f,0x554f43,Steel);
            B(1.099f,1.589f,.106f,.212f,.354f,.141f,0x595e61,Steel);
            for(int j=0;j<4;j++)B(1.099f,1.473f+j*.048f,.184f,.107f,.023f,.021f,pnChrome,Steel);
            B(1.099f,1.694f,.183f,.082f,.047f,.017f,pnJoint,Glass);
            if(home){
                const float x=-1.315f,y=1.85f;
                B(x,y,.332f,.122f,.209f,.658f,pnIron,Steel);
                B(x,y,.697f,.502f,.382f,.09f,0x1d5986,Steel);
                for(int s=-1;s<=1;s+=2){
                    B(x+s*.234f,y,.748f,.009f,.341f,.008f,pnWhite,Steel);
                    B(x,y+s*.167f,.748f,.474f,.009f,.008f,pnWhite,Steel);
                }
                Letter("14",new V(x,y,.759f),Z,.337f,.259f,pnWhite);
            }
            float u0=bay*1.517f;
            B(u0,1.697f,.016f,.464f,.787f,.041f,0x7f3627,Wood);
            Letter("通知",new V(u0,1.967f,.041f),Z,.298f,.138f,0xc7b496,1003);
            for(int i=0;i<10;i++)B(u0,1.842f-.046f*i,.041f,R(.197f,.385f),.016f,.011f,0xb2a790,Wood);
            for(int i=0;i<14;i++)PnScar(new V(u0+R(-.205f,.19f),R(1.237f,1.549f),.048f+i*.0003f),
                R(.042f,.117f),R(.03f,.14f),Tone(ash,R(.71f,.97f)),pnConcrete);
            Finish();
            Random.state=save;
        }
        static void PnCourt(){
            Begin("PN Courtyard",6.14f,G(25.63f),25.63f,-90);
            for(int s=-1;s<=1;s+=2){
                float y=-.24f*s;
                B(3.229f*s,y+.715f,-.243f,3.249f,2.378f,.461f,0x794a3d,Brick);
                B(3.229f*s,y+1.116f,-.015f,3.238f,1.569f,.045f,0x988e78,pnRender);
                B(3.229f*s,y+1.943f,-.228f,3.294f,.113f,.634f,0x69655a,Mason);
                B(s*1.618f,1.143f,-.114f,.421f,3.234f,.688f,0x7f4b3b,Brick);
                B(s*.714f,1.217f,.033f,1.409f,2.317f,.138f,0x642f25,Steel);
                for(int i=0;i<3;i++){
                    float h=.49f+i*.749f;
                    B(s*.715f,h,.095f,1.374f,.64f,.055f,0x743a2e,Steel);
                    for(int k=-1;k<=1;k+=2){
                        B(s*.715f,h+.286f*k,.131f,1.359f,.042f,.055f,0x532e27,Steel);
                        B(s*.715f+.655f*k,h,.131f,.039f,.585f,.054f,0x512d27,Steel);
                    }
                }
                B(s*.144f,1.173f,.176f,.066f,.304f,.071f,0x664e3d,Steel);
                PnLoop(new V(s*.144f,1.209f,.222f),X*.058f,Y*.062f,.012f,0x463e31,14);
                B(s*4.747f,y+.408f,-4.764f,.23f,2.967f,9.314f,0x764c42,Brick);
                B(s*4.747f,y+1.935f,-4.764f,.346f,.102f,9.314f,0x776f63,Mason);
                for(int i=0;i<4;i++){
                    float a=-1.962f-i*2.169f;
                    B(s*4.747f,y+.438f,a,.342f,3.036f,.317f,0x694d40,Brick);
                    B(s*4.747f,y+2.003f,a,.401f,.123f,.412f,0x897964,Mason);
                }
            }
            B(0,2.498f,-.094f,3.634f,.326f,.621f,0x7d6755,pnRender);
            B(0,2.721f,-.154f,3.959f,.171f,1.113f,0x676056,Mason);
            for(int i=0;i<29;i++){
                V p=new V(.143f*(i-14),2.795f,.548f);
                Tube(p,p-Z*1.27f+Y*.182f,.069f,0x53504b,Mason,8,-1,true);
                Tube(p,p+Z*.006f,.046f,0x35342f,Mason,8,-1,true);
            }
            B(0,1.364f,-9.822f,9.491f,4.038f,5.011f,0x776655,pnRender);
            B(0,3.415f,-9.822f,9.921f,.167f,5.715f,0x68625b,Mason);
            for(int i=-1;i<=1;i++)PnWindow(i*2.979f,2.151f,-7.244f,1.728f,1.689f,3,0x575349);
            PnCable(new V(-4.742f,3.316f,.102f),new V(4.733f,3.387f,-7.103f),.39f,.015f);
            Finish();
        }
    }
}