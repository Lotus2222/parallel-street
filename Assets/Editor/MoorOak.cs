using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static FellGround;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Moor {
            static void Creeper(float x,float z,float high,float spread,int side){
                int lanes=CeilToInt(spread*2.92f);
                for(int j=0;j<lanes;j++){
                    float top=high*R(.51f,1.037f),phase=R(0,13);
                    V p=A(x,0,z);
                    for(int k=1;k<37;k++){
                        float f=k/36f;
                        float u=x-side*spread*.563f*(f*.52f+Sin(phase+f*3)*.47f*Pow(f,.4f));
                        V q=A(u+.097f*Sin(16*f+phase),top*f,z+.033f*Cos(6*f));
                        Tube(p,q,.011f*(1-.67f*f),umber,bark,5);
                        for(int m=0;m<6;m++){
                            V o=V.Lerp(p,q,R())+A(R(-.096f,.096f),R(-.06f,.06f),R(0,.074f));
                            V c=o+A(R(-.123f,.123f),R(-.117f,.01f),R(.045f,.109f));
                            V l=V.Cross(c-o,Z).normalized*R(.024f,.068f);
                            int tint=Pick(0x434a25,0x606032,0x455332,0x35452d,0x72662e);
                            Quad(o,V.Lerp(o,c,.32f)-l,c,V.Lerp(o,c,.44f)+l,tint,ivy,V.zero,R(.07f,.17f));
                        }
                        p=q;
                    }
                }
            }
            static void Limb(V p,V q,float width,float tip,int col,int sections,float weight,float bend){
                int a=pts.Count;
                V dir=(q-p).normalized;
                p-=dir*(.57f*width);q+=dir*(.49f*tip);
                V u=V.Cross(dir,Abs(dir.y)>.8f?Z:Y).normalized;
                V v=V.Cross(dir,u);
                for(int k=0;k<=sections;k++){
                    V n=u*Sin(tau*k/sections)+v*Cos(tau*k/sections);
                    Pt(p+n*width,n,col,twig,weight);Pt(q+n*tip,n,col,twig,bend);
                    if(k>0){
                        int b=a+2*k;
                        Tri(b-2,b,b+1);Tri(b-2,b+1,b-1);
                    }
                }
            }
            static V Aim()=>A(R(-1,1),R(-1,1),R(-1,1)).normalized;
            static void Bough(V p,V direction,float length,float r,int level,float weight,bool foliage){
                V n=direction.normalized;
                V o=p;
                int steps=level>2?4:2;
                int tone=Pick(0x3e332d,0x483e32,0x3b332c,0x504635);
                for(int j=0;j<steps;j++){
                    float f=(j+1)/(float)steps;
                    n=(n+Aim()*R(.132f,.568f)+Y*.124f-X*.104f).normalized;
                    if(o.y<2.7f)n.y=Max(n.y,.263f);
                    V q=p+n*length/steps;
                    float t=weight+(level>3?.029f:level>1?.059f:.081f);
                    Limb(p,q,r*(1-.274f*(j/(float)steps)),r*(1-.342f*f),tone,level>3?8:level>1?5:3,weight,t);
                    if(j>0&&level>0&&(j==steps-1||R()>.481f)){
                        V split=Aim();
                        V d=n*.459f+split+Y*R(-.28f,.39f)-X*.177f;
                        if((q+d*length*.733f).y<.44f)d.y=Abs(d.y)+.22f;
                        Bough(q,d,length*R(.46f,.786f),r*R(.429f,.622f),level-1,t,foliage);
                    }
                    weight=t;p=q;
                }
                if(level>0){
                    V dir=n+Aim()*.62f+Y*.216f;
                    Bough(p,dir,length*R(.62f,.829f),r*.571f,level-1,weight,foliage);
                }else{
                    // Finer ramification at the end of each shoot.
                    V thin=(p-o).normalized;
                    V side=V.Cross(thin,Z).normalized;
                    V q=p+thin*.159f-X*.071f+Y*.038f;
                    Limb(p,q,.009f,.0024f,0x332d20,3,weight,weight+.016f);
                    Limb(p,p+thin*.085f+side*.127f+Y*.077f,.007f,.002f,0x322f29,3,weight,weight+.024f);
                    if(foliage||R()<.052f){
                        int colour=Pick(0x65582e,0x695028,0x827242,0x675637,0x504d30);
                        for(int j=0;j<(foliage?7:3);j++){
                            V c=p+Aim()*R(.018f,.184f),u=Aim()*R(.041f,.119f),v=Aim()*R(.037f,.114f);
                            Quad(c-u,c-v,c+u,c+v,colour,gorse,V.zero,weight);
                        }
                    }
                }
            }
            static void Oak(float x,float z,float h,int id,bool leaves,bool ancient){
                float y=Slope(x,z);
                Start("Wind oak "+id,x,y,z);
                float r=h*(ancient?.054f:.037f);
                V p=-Y*.73f;
                var spine=new V[8];spine[0]=p;
                for(int k=0;k<7;k++){
                    V q=Y*(k*h*.069f)+A(-h*.00179f*k*k,.0f,.131f*Sin(k*1.19f))+.129f*Aim();
                    spine[k+1]=q;
                    if(k>=3){
                        float phase=k*2.161f+id*.17f;
                        V d=A(Sin(phase)-.274f,R(.19f,.98f),Cos(phase));
                        Bough(q,d,h*R(.167f,.291f),r*R(.264f,.46f),ancient?5:3,.029f,leaves);
                    }
                    p=q;
                }
                Bough(p,A(-.267f,1,.176f),.23f*h,.486f*r,ancient?5:4,.024f,leaves);
                // One fluted bole, including the root flare. Adjacent rings
                // share vertices through each kink and taper into the crown.
                int start=pts.Count;
                const int segments=24;
                for(int ring=0;ring<=28;ring++){
                    float f=ring/4f;
                    int l=Min(6,FloorToInt(f));
                    V centre=V.Lerp(spine[l],spine[l+1],f-l);
                    float rad=r*(1.07f-.092f*f+.712f*Exp(-Max(0,centre.y)*2.16f));
                    for(int side=0;side<=segments;side++){
                        float a=tau*side/segments+.117f*f;
                        V n=Sin(a)*X+Cos(a)*Z;
                        float rib=Sin(a*7+f*.84f)+.779f*Cos(4*a+f*1.09f);
                        V q=centre+n*rad*(1+.102f*rib)+Y*.032f*Sin(4*a+f);
                        Pt(q,n,Tone(umber,.93f+rib*.12f),bark);
                        int b=pts.Count-1;
                        if(side>0&&ring>0){Tri(b-segments-2,b-1,b);Tri(b-segments-2,b,b-segments-1);}
                    }
                }
                for(int i=0;i<10;i++){
                    float a=i*tau/10;
                    V ray=Sin(a)*X+Cos(a)*Z;
                    V end=ray*r*R(1.76f,3.39f)-Y*.196f;
                    V middle=ray*r*1.28f+Y*.145f;
                    Limb(ray*r*.529f+Y*.786f,middle,r*.571f,r*.331f,umber,9,0,0);
                    Limb(middle,end,r*.341f,.047f,umber,8,0,0);
                }
                Hit(-.19f,1.56f,0,1.76f*r,4.77f,1.8f*r);
                Finish();
            }
            static void Groves(){
                int k=0;
                Oak(-4.52f,7.8f,10.58f,k++,true,true);
                Oak(6.81f,19.18f,11.18f,k++,true,true);
                Oak(-6.61f,29.82f,13.64f,k++,false,true);
                Oak(-8.88f,38.54f,10.77f,k++,false,true);
                Oak(7.67f,38.53f,11.96f,k++,false,true);
                Oak(18.8f,24.64f,13.2f,k++,false,true);
                Oak(-22.47f,35.18f,14.83f,k++,false,true);
                Oak(-18.48f,70.28f,10.66f,k++,true,true);
                Oak(20.31f,69.585f,11.11f,k++,false,true);
                Oak(1.22f,80.15f,9.01f,k++,false,true);
                for(int j=0;j<51;j++){
                    float x=R(19,66)*(R()<.5f?1:-1),z=R(-16,89);
                    if(Abs(z-Stream(x))<9.8f||x<35&&z<39&&z> -5)continue;
                    Oak(x,z,R(5f,11.43f),k++,R()<.54f,false);
                }
                for(int i=0;i<5;i++){
                    Start("Copses "+i);
                    for(int j=0;j<191;j++){
                        float x=(i*2-4)*24+R(-17,17),z=R(-49,-15);
                        if(R()<.76f){x=R(49,89)*(R()<.5f?-1:1);z=R(-4,98);}
                        if(Abs(z-Stream(x))<9)continue;
                        V p=Land(x,z)-Y*.39f;
                        float h=R(2.46f,8.88f);
                        Tube(p,p+Y*h,.131f,peat,bark,5,.023f);
                        for(int n=0;n<3;n++){
                            V off=A(R(-.39f,.39f),.22f+n*.21f,0);
                            V top=p+off*h;
                            Tube(p,top,.072f,umber,bark,5,.056f);
                            int tone=Pick(0x394336,0x414533,0x374239,0x4d4936);
                            // Fine, overlapping fans break up the far treeline.
                            for(int m=0;m<9;m++){
                                float a=m*2.391f+17*n;
                                V v=X*Sin(a)+Z*Cos(a),u=V.Cross(v,Y);
                                float r=(.19f-.014f*m)*h;
                                V foot=top+Y*(m-3)*.03f*h;
                                V head=foot+v*r+Y*(.43f*r);
                                Quad(foot-u*.59f*r,foot+v*r*.416f-Y*r*.17f,head,foot+u*r*.63f+Y*r*.77f,tone,gorse);
                                Face(foot+u*r*.56f,head,foot+Y*r*.99f,Tone(tone,1.151f),gorse);
                            }
                        }
                    }
                    Finish(false);
                }
            }
            static void Frond(V p,V d,float h){
                V q=p;
                V side=V.Cross(Y,d).normalized;
                for(int j=1;j<=10;j++){
                    float t=j*.1f;
                    V o=p+h*(d*t+Y*(2.16f*t-1.58f*t*t));
                    Limb(q,o,.006f,.004f,0x65512e,3,t*.157f,t*.187f);
                    for(int s=-1;s<=1;s+=2){
                        V v=(s*side*.18f+d*.112f-Y*.034f)*Sin(PI*Pow(t,.661f))*h;
                        if(j!=10)Quad(q,q+(o-q)*.51f+v*.36f,o+v,o,Pick(0x54572b,0x616133,0x464421),sedge,V.zero,t*.38f);
                    }
                    q=o;
                }
            }
            static void Moorland(){
                for(int m=0;m<28;m++){
                    Start("Molinia "+m);
                    float lo=(m%4-2)*19,baseZ=(m/4)*15-15;
                    for(int j=0;j<3671;j++){
                        float x=R(lo,lo+19),z=R(baseZ,baseZ+15);
                        float d=Abs(x);
                        if(x>1.8f&&x<26&&Abs(z-26.77f)<.793f)continue;
                        if((z<BridgeEnd&&d<2.272f+.16f*Sin(z))||Abs(z-Stream(x))<5.02f||Abs(x)>16&&j%3==0)continue;
                        if(z<19&&Abs(x)>3.32f&&Abs(x)<9&&Sin(z)>.071f)continue;
                        V p=Land(x,z);
                        float wet=Noise(x*.229f,z*.204f);
                        if(wet<.267f&&R()<.682f)continue;
                        float ht=R(.142f,.581f)*(.45f+wet)*Lerp(.336f,1,Ease(2.29f,4,d));
                        int c=Pick(0x888253,0xb79b5a,0x8e784a,0x73703e,0x69642d,0x7d7348);
                        bool flower=wet>.61f&&R()<.31f;
                        for(int i=0;i<6;i++){
                            V o=p+A(R(-.153f,.153f),-.042f,R(-.151f,.156f));
                            V top=o+(Y*R(.527f,1.261f)+A(R(-.55f,.196f),0,R(-.37f,.32f)))*ht;
                            V w=A(R(-1,1),0,R(-1,1)).normalized*R(.009f,.028f);
                            int b=pts.Count;
                            Pt(o-w,Y,Tone(c,.471f),sedge,0);Pt(o+w,Y,Tone(c,.57f),sedge,0);Pt(top,Y,c,sedge,ht);
                            Tri(b,b+1,b+2);
                            if(flower){
                                V q=top-Y*ht*.34f;
                                Quad(q-w*.73f,q+w*.73f,top+Y*.02f,top-w,Pick(0x8d6870,0x926269,0xa58e68),sedge,Y,ht);
                            }
                        }
                    }
                    for(int j=0;j<18;j++){
                        float x=R(lo,lo+19),z=R(baseZ,baseZ+15);
                        if(x>1.8f&&x<26&&Abs(z-26.77f)<1.48f)continue;
                        if(Abs(z-Stream(x))<6||(z<BridgeEnd&&Abs(x)<3))continue;
                        V p=Land(x,z);
                        if(j%2==1&&Abs(x)<15){
                            for(int n=0;n<6;n++)Frond(p,A(Cos(n),0,Sin(n)),R(.361f,.745f));
                        }else{
                            float s=R(.168f,1.012f);
                            Crag(p-Y*s*.32f,A(s,.714f*s,.8f*s),stoneGrey);
                        }
                    }
                    Finish(false);
                }
                Start("Broken limestone");
                for(int i=0;i<1413;i++){
                    float x=R(-110,110),z=R(-22,106),d=Abs(x);
                    if(d<35||Abs(z-Stream(x))<6)continue;
                    V p=Land(x,z);
                    float size=R(.44f,5.5f);
                    Crag(p-Y*size*.25f,A(size,size*R(.49f,1.34f),size*.816f),0x6e6962);
                }
                Finish(false);
            }
        }
    }
}
