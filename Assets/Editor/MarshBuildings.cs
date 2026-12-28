using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Marsh {
            // Front is local +Z. The annexes have level roofs, but their doors meet the inclined pavement.
            static void Shed(string name,int side,float z,float distance,float width,float h,int id){
                Begin("MR   "+name,side*distance,G(z),z,-90*side);
                bool plastered=id==3||id==6||id==0||id==5;
                int material=plastered?chipped:clay;
                int baseTint=plastered?(id==3?0xb3aa8d:0x959383):id==4?0x92543b:0x854a34;
                float a=width*.5f,d=3.38f+.413f*(id%3);
                B(0,h*.5f-.47f,-d,width,h+.94f,2*d,baseTint,material);
                B(0,-.165f,-d,width+.156f,1.841f,d*2+.177f,0x736e61,cement);
                B(0,.76f,-d,width+.233f,.143f,2*d+.266f,0x807768,cement);
                B(0,h-.347f,-d,width+.267f,.146f,2*d+.245f,0x786f57,cement);
                int bays=width>=12.01f?4:3;
                int entry=id==3?1:id%2==0?bays-1:0;
                float span=width/bays;
                for(int i=0;i<=bays;i++){
                    float u=(i-bays*.5f)*span;
                    B(u,h*.5f-.37f,.026f,.413f,h+.687f,.286f,baseTint,material);
                    B(u,h-.35f,.084f,.522f,.356f,.35f,0x8a826e,cement);
                    B(u,.179f,.067f,.524f,1.419f,.362f,grey,cement);
                    if(i==bays)continue;
                    float x=u+span*.5f,foot=-.072f*x*side;
                    if(i==entry){
                        Door(x,foot,id,id==3?1.412f:span-.616f);
                        if(h>5.82f)Fanlight(x,h-1.516f,span-.837f,1.352f,4,2);
                    }else if(h>=6.1f&&id!=3){
                        Fanlight(x,(h+1.13f)*.5f,span-1.12f,h-2.24f,4,7);
                        if(i==0||i==bays-1)for(int j=0;j<2;j++){
                            B(x,1.43f+j*.267f,.218f,span-.944f,.221f,.077f,wood,timber);
                            for(int q=-1;q<=1;q+=2)Tube(new V(x+q*(span*.5f-.65f),1.45f+j*.267f,.251f),new V(x+q*(span*.5f-.65f),1.45f+j*.267f,.277f),.018f,0x453424,corrosion,6,-1,true);
                        }
                    }else {
                        Fanlight(x,2.104f,span-1.332f,1.793f,3,4);
                        if(h>5)Fanlight(x,h-1.627f,span-1.451f,1.68f,3,3);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<3;j++){
                        float depth=-d*(.34f+j*.653f);
                        float x=s*(a+.041f);
                        float th=Min(h-2.38f,3.56f);
                        B(x,h*.555f,depth,.099f,th+.16f,1.695f,0x504d41,cement);
                        B(x+s*.056f,h*.555f,depth,.087f,th,1.53f,0x263535,bottleGlass);
                        for(int i=-1;i<=1;i++)B(x+.12f*s,h*.555f,depth+.387f*i,.057f,th,.04f,green,ironwork);
                        for(int i=-2;i<=2;i++)B(x+.119f*s,h*.555f+th*i/6,depth,.057f,.047f,1.576f,green,ironwork);
                        B(x+.071f*s,h*.555f-th/2-.087f,depth,.327f,.151f,1.813f,lichen,cement);
                    }
                }
                float pipe=(a-.302f)*(id%2==1?1:-1);
                V tip=new V(pipe,h+.033f,.361f),basePoint=new V(pipe,-pipe*side*.072f+.36f,.36f);
                Tube(basePoint,tip,.083f,0x684933,corrosion,14,-1,true);
                Tube(basePoint,basePoint-Y*.213f+Z*.216f,.083f,oxidised,corrosion,12);
                Tube(tip,tip-Z*.413f,.087f,oxidised,corrosion);
                for(float f=.84f;f<h;f+=1.681f){
                    B(pipe,f,.171f,.118f,.095f,.395f,dark,ironwork);
                    Tube(new V(pipe,f-.044f,.36f),new V(pipe,f+.041f,.36f),.107f,green,ironwork,12,-1,true);
                }
                if(id==3||id==4||id==5){
                    float panel=id==3?-1.192f:a-.617f;
                    B(panel,1.45f,.168f,.619f,.963f,.286f,0x495c54,enamel);
                    B(panel,1.461f,.324f,.55f,.867f,.041f,0x55665b,enamel);
                    for(int j=0;j<4;j++)B(panel,1.156f+j*.049f,.361f,.348f,.019f,.023f,dark,ironwork);
                    B(panel,1.724f,.358f,.253f,.118f,.024f,dark,ironwork);
                    Tube(new V(panel,1.877f,.199f),new V(panel,3.196f,.199f),.027f,dark,ironwork);
                    Tube(new V(panel,3.192f,.199f),new V(a,3.192f,.199f),.027f,dark,ironwork);
                }
                Ridge(a,d,h,id==3?.92f:id%3==0?.681f:1.722f,id==4||id==2,material,baseTint);
                for(int j=0;j<4;j++){
                    float u=(-.841f+j*.507f)*a;
                    if(id==3&&Abs(u)<1.5f)continue;
                    Ivy(new V(u,h-.226f,.252f),R(1.53f,4.03f),R(.27f,.741f),id%3==1?4:7);
                }
                Finish();
            }

            // Keep fragments seated in the glazing bars, with the break running
            // in a different direction on each pane. Preserve the layout seed.
            static void Fracture(float u,float b,float dx,float dy,int tint){
                var state=Random.state;
                bool swap=R()<.51f,flipX=R()<.5f,flipY=R()<.5f;
                V Point(float x,float y){
                    float s=swap?y:x,t=swap?x:y;
                    return new V(u+dx*(flipX?1-s:s),b+dy*(flipY?1-t:t),.068f);
                }
                int count=Random.Range(4,9);
                float a=R(.12f,.98f),end=R(.08f,.92f),dent=R(.06f,.57f);
                float top=1-a,prevX=0;
                V prev=Point(0,a);
                for(int n=1;n<=count;n++){
                    float x=n==count?1:(n+R(-.29f,.32f))/count;
                    float y=Clamp(Lerp(a,end,x)-Sin(x*PI)*dent+R(-.13f,.145f),.026f,1);
                    V cur=Point(x,y);
                    Quad(Point(prevX,0),Point(x,0),cur,prev,tint,bottleGlass);
                    prev=cur;prevX=x;top=Min(top,1-y);
                }
                if(top>.157f){
                    float x=R(.084f,.514f);
                    Face(Point(.0f,1),Point(x,1),Point(x*.32f,1-top*.81f),tint,bottleGlass);
                }
                Random.state=state;
            }
            static void Fanlight(float x,float y,float w,float h,int cols,int rows){
                const int frame=0x37433e;
                B(x,y,.017f,w+.151f,h+.148f,.061f,0x282721,ironwork);
                B(x,y-h*.5f-.082f,.104f,w+.381f,.144f,.39f,0x968d72,cement);
                B(x,y+h*.5f+.102f,.05f,w+.405f,.2f,.22f,0x827a65,cement);
                float dx=w/cols,dy=h/rows;
                for(int i=0;i<=cols;i++){
                    float u=x-w*.5f+i*dx;
                    B(u,y,.087f,i==0||i==cols?.078f:.045f,h+.06f,.088f,frame,ironwork);
                    if(i==cols)continue;
                    for(int j=0;j<rows;j++){
                        float b=y-h*.5f+j*dy;
                        if(R()<.084f)continue;
                        int c=Tone(Pick(0x344444,0x293d3b,0x44504b,0x303d3b),R(.714f,1.26f));
                        if(R()<.148f){
                            Fracture(u,b,dx,dy,c);
                        }else B(u+.5f*dx,b+.5f*dy,.061f,dx-.015f,dy-.013f,.025f,c,bottleGlass);
                    }
                }
                for(int j=0;j<=rows;j++)B(x,y-.5f*h+j*dy,.091f,w+.087f,j%3==0?.062f:.037f,.102f,frame,ironwork);
            }

            static void Door(float x,float y,int id,float w){
                float h=id==3?2.51f:2.895f;
                int c=id==3?0x375451:id%2==0?0x584632:0x455348;
                B(x,y+.018f,.242f,w+.45f,.202f,.789f,0x6f6a59,cement);
                B(x,y+h*.5f,.073f,w+.24f,h+.211f,.213f,0x2a241c,ironwork);
                for(int i=-1;i<=1;i+=2){
                    float u=x+i*w*.25f;
                    B(u,y+h*.5f,.172f,w*.5f-.026f,h,.087f,c,enamel);
                    for(int j=0;j<=5;j++)B(u+w*(j-2.5f)*.084f,y+h*.5f,.231f,.034f,h-.13f,.042f,c,enamel);
                    for(int j=0;j<3;j++){
                        float at=y+.391f+j*(h-.7f)*.5f;
                        B(u,at,.233f,w*.5f,.083f,.072f,dark,ironwork);
                        B(u+.192f*w*i,at,.277f,.217f,.138f,.063f,oxidised,corrosion);
                    }
                    Tube(new V(x+i*.118f,y+.968f,.308f),new V(x+i*.118f,y+1.231f,.308f),.029f,oxidised,ironwork);
                    B(x+i*(w*.5f+.129f),y+h*.5f,.085f,.155f,h+.42f,.327f,0x8e846e,cement);
                }
                B(x,y+h+.154f,.135f,w+.65f,.261f,.363f,0x8f8672,cement);
                if(id!=3)return;
                B(x+1.198f,y+1.871f,.087f,.481f,.372f,.181f,0xb9ae8c,porcelainCap);
                B(x+1.198f,y+1.871f,.191f,.437f,.324f,.042f,0x2e4b48,enamel);
                Number14(x+1.198f,y+1.871f,.221f,.219f,0xe7d7b0,porcelainCap);
                for(int i=-1;i<=1;i+=2){
                    V stud=new V(x+1.198f+i*.191f,y+1.871f,.209f);
                    Tube(stud,stud+.012f*Z,.013f,0x746c54,ironwork,6,-1,true);
                }
                B(x,y+2.918f,.619f,2.74f,.119f,1.45f,0x4a5040,corrosion);
                for(int i=-1;i<=1;i+=2)Edge(new V(x+i*1.162f,y+2.913f,1.17f),new V(x+i*1.162f,y+3.653f,.011f),.041f,oxidised,corrosion);
                Tube(new V(x,y+2.771f,.452f),new V(x,y+2.883f,.452f),.173f,0x383f38,enamel,16,.059f,true);
                Tube(new V(x,y+2.666f,.452f),new V(x,y+2.773f,.452f),.047f,0xa6a895,porcelainCap,12,.081f,true);
            }

            // Watertight gables, individual standing seams and a continuous ridge roll.
            static void Ridge(float a,float d,float h,float rise,bool monitor,int k,int color){
                for(int s=-1;s<=1;s+=2){
                    V peak=new V(s*a,h+rise,-d);
                    Face(peak-Y*rise-Z*d,peak-Y*rise+Z*d,peak,color,k);
                    V pitch=Z*(s*(d+.322f))-Y*(rise+.101f);
                    V crest=new V(0,h+rise,-d),normal=V.Cross(pitch,X).normalized*s;
                    Box(crest+pitch*.5f,X*(a+.29f),normal*.095f,pitch*.5f,0x434841,roofing);
                    Tube(crest+pitch-X*(a+.33f),crest+pitch+X*(a+.33f),.11f,0x473c30,corrosion,10,-1,true);
                    for(float x=-a;x<a;x+=.622f){
                        V u=crest+X*x+normal*.102f;
                        Tube(u,u+pitch,.021f,0x51534a,roofing,5);
                    }
                }
                Tube(new V(-a-.36f,h+rise,-d),new V(a+.36f,h+rise,-d),.147f,0x525143,roofing,12,-1,true);
                if(!monitor)return;
                B(0,h+rise+.217f,-d,1.418f*a,1.426f,2.061f,0x373936,ironwork);
                B(0,h+rise+.998f,-d,1.44f*a+.497f,.21f,2.523f,0x535244,roofing);
                for(int s=-1;s<=1;s+=2)for(float x=-a*.701f;x<a*.7f-.496f;x+=.632f)
                    B(x+.316f,h+rise+.471f,-d+s*1.027f,.566f,.683f,.072f,0x394745,bottleGlass);
            }
        }
    }
}
