using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // A barter counter. The containers here also fit the carrier over the street.
            static void Flask(V p,float h,int col){
                float r=h*.153f;
                Tube(p,p+Y*h*.639f,r,col,enamel,9);
                Tube(p+Y*h*.639f,p+Y*h*.764f,r,col,enamel,9,r*.425f);
                Tube(p+Y*h*.76f,p+Y*h*.961f,r*.426f,col,enamel,8);
                Tube(p+Y*h*.944f,p+Y*h,.551f*r,coal,steel,8,-1,true);
                Tube(p+Y*h*.229f,p+Y*h*.497f,r+.003f,linen,canvas,9);
            }
            static void Can(V p,int c,float s=1){
                V a=p+Y*.264f*s;
                Slab(a,s*.371f,s*.515f,s*.226f,c,enamel,.052f*s);
                for(int i=-1;i<=1;i+=2){
                    V d=X*i*.127f*s+Y*.153f*s;
                    Beam(a+Z*.119f*s-d,a+Z*.119f*s+d,.024f*s,Tone(c,.71f),enamel);
                    Beam(a+Y*.223f*s+X*.073f*i*s,a+Y*.328f*s+X*.106f*i*s,.036f*s,c);
                }
                Beam(a+Y*.326f*s-X*.114f*s,a+Y*.326f*s+X*.114f*s,.034f*s,c);
                V cap=p+Y*.501f*s-X*.131f*s;
                Tube(cap,cap+Y*.047f*s,.046f*s,iron,steel,8,-1,true);
            }
            static void Crate(V p,float w,float h,float d,int c=timber){
                Slab(p+Y*(h*.455f),w-.038f,h*.894f,d-.056f,0x3e2a1a,plank);
                for(int j=0;j<4;j++)Slab(p+Z*(d*.5f)+Y*(h*(j+.5f)/4),w,h*.214f,.051f,Tone(c,.863f+.081f*((j+1)%3)),plank);
                for(int i=-1;i<=1;i+=2){
                    V a=p+X*i*(w*.5f-.071f);
                    Slab(a+Y*h*.5f+Z*(d*.5f+.035f),.071f,h,.05f,c,plank);
                    Slab(p+Y*(i>0?h-.043f:.04f),w+.027f,.063f,d+.047f,c,plank);
                    for(int j=0;j<2;j++)Bolt(a+Y*(j==0?.063f:h-.063f)+Z*(d*.5f+.062f),.018f,iron);
                }
                Beam(p-X*(w*.5f-.066f)+Z*(d*.5f+.042f),p+X*(w*.5f-.066f)+Y*h+Z*(d*.5f+.042f),.054f,c,plank);
            }
            static void CageLamp(V p,float s=1){
                Tube(p+Y*.271f*s,p+Y*.106f*s,.034f*s,coal,steel,9,.167f*s,true);
                Tube(p+Y*.092f*s,p-Y*.066f*s,.091f*s,0xffb449,bulb,11,.083f*s,true);
                Tube(p-Y*.06f*s,p-Y*.112f*s,.084f*s,0xffcc78,bulb,10,.025f*s,true);
                for(int i=0;i<5;i++){
                    V f=Rad(i*tau79/5);
                    Tube(p+f*.131f*s+Y*.131f*s,p+f*.106f*s-Y*.139f*s,.011f*s,soot,steel,5);
                }
                Tube(p-Y*.127f*s,p-Y*.157f*s,.119f*s,coal,steel,10,-1,true);
            }
            static void ClothLine(V a,V b,int pieces,float sag,int seed){
                V F(float t)=>V.Lerp(a,b,t)-Y*(4*t*(1-t)*sag);
                Wire(a,b,sag,.015f,ink,20);
                int[] dyes={0x602d20,0xa69773,0xb85c29,0x40585b,0xc0ad8b,0x62543b};
                for(int j=0;j<pieces;j++){
                    float u=(j+.093f)/pieces,v=(j+.726f+.133f*Sin(j+seed))/pieces;
                    float drop=.511f+.271f*Cos(seed+j*3)+.277f*(j%3==1?1:0);
                    V p=F(u),q=F(v);
                    V Q(float x,float y){
                        V f=V.Lerp(p,q,x);
                        f.y-=y*(drop+.049f*Sin(x*PI*2+seed)+.073f*Sin(30*x+seed));
                        f.z+=.035f+.069f*Sin(15.7f*x+j+y)+.201f*y*y;
                        return f;
                    }
                    int col=dyes[(seed+5*j)%6];
                    for(int k=0;k<9;k++)for(int i=0;i<4;i++){
                        float t=k/9f,l=(k+1)/9f,y=i*.25f;
                        int n=pts.Count;
                        Quad(Q(t,y),Q(l,y),Q(l,y+.25f),Q(t,y+.25f),j%3==2&&i==2?linen:col,cloth);
                        for(int h=0;h<4;h++)ids[n+h]=new Vector2(cloth,1.92f*(y+(h>1?.25f:0)));
                    }
                    for(int s=0;s<2;s++)Slab(V.Lerp(p,q,.084f+s*.812f)+Z*.085f,.033f,.154f,.052f,0xb3824e,plank);
                }
            }
            static void Exchange(){
                Lot("Fort - scale and scrap",-1,15,5.318f);
                V counter=new V(1.691f,1.076f,1.137f);
                Slab(counter,4.413f,.135f,1.041f,0x805236,plank,.026f);
                Flute(counter-Y*.534f+Z*.437f,4.136f,.985f,0x654430);
                for(int i=0;i<5;i++)Slab(counter-Y*.579f+X*(i-2)*.988f+Z*.498f,.072f,1.093f,.123f,ink);
                for(int k=0;k<3;k++){
                    float h=1.281f+.475f*k;
                    Slab(new V(2.343f,h,.511f),2.804f,.061f,.389f,timber,plank);
                    for(int j=0;j<11;j++){
                        V a=new V(1.226f+.234f*j,h+.033f,.499f);
                        int c=Pick(0x42472f,0x863d1d,china,0x775b28,iron);
                        if((j+2*k)%3==1||k==2)Flask(a,R(.213f,.443f),c);
                        else Tube(a,a+Y*R(.141f,.235f),.089f,c,enamel,9,-1,true);
                    }
                }
                // A counterweight scale and two suspended pans.
                V hinge=counter-X*1.319f+Z*.144f+Y*1.104f;
                Tube(hinge-Y*1.071f,hinge+Y*.137f,.049f,iron,steel,12);
                Beam(hinge-X*.642f-Y*.061f,hinge+X*.642f+Y*.061f,.053f,0xa78244);
                for(int i=-1;i<=1;i+=2){
                    V hub=hinge+(X*.557f+Y*.055f)*i;
                    V pan=hub-Y*.694f;
                    Tube(pan-Y*.069f,pan,.147f,0x926838,steel,14,.271f,true);
                    for(int j=0;j<3;j++)Tube(hub,pan+Rad(j*tau79/3)*.265f,.008f,silver,steel,5);
                    for(int j=-1;j<=1;j++)Tube(pan+X*j*.089f,pan+X*j*.089f+Y*(.087f+.089f*(j==0?1:0)),.042f,iron,steel,8,-1,true);
                }
                V table=counter+Y*.081f+X*.213f+Z*.101f;
                Crate(table,.846f,.317f,.621f);
                for(int j=0;j<5;j++)Flask(table+Y*.302f+X*(j-2)*.134f,R(.318f,.501f),j%2==0?0x594321:jade);
                Can(table+X*.819f,ochre,.77f);Can(table+X*1.223f,china,.849f);
                for(int j=0;j<6;j++)Can(new V(-2.242f+j*.406f,(-2.242f+j*.406f)*.072f,1.712f),Pick(0x967146,china,rust,0x5c6047));
                Crate(new V(-1.431f,-.096f,.572f),1.217f,.561f,.629f);
                Crate(new V(-1.345f,.477f,.572f),1.039f,.47f,.568f);
                V post=new V(-.448f,0,1.512f);
                Beam(post,post+Y*3.821f,.132f,iron);
                Beam(post+Y*2.929f,post+Y*2.929f+Z*.641f,.096f,rust);
                Chain(post+Y*2.957f+Z*.561f,.584f,.025f);
                CageLamp(post+Y*2.164f+Z*.561f,.913f);
                Slab(counter+Z*.581f-Y*.439f,2.353f,.519f,.092f,0x314b48,enamel);
                Text79(counter+Z*.638f-Y*.439f,"TRADE",.329f,linen);
                ClothLine(new V(4.239f,3.217f,1.217f),new V(-.447f,3.487f,1.554f),6,.247f,1);
                // Brass ratios and two salvage flywheels decorate the end of the stall.
                Gear(new V(-3.23f,1.558f,.513f),1.119f,rust,27);
                Gear(new V(-2.018f,.776f,.54f),.389f,silver,13);
                Finish();
            }
            static void Still(){
                Lot("Fort - rooftop still",-1,3.92f,5.049f);
                // A copper still heated by the cafe stove, radiator and reclaimed coil.
                V p=new V(2.36f,3.142f,-.807f);
                Tank(p,.72f,1.779f,0xaf672e,false);
                Tube(p+Y*1.757f,p+Y*2.162f,.728f,0x8b572c,steel,18,.143f,true);
                Tube(p+Y*2.116f,p+Y*2.671f,.126f,0xb07239,steel,12,.089f);
                V condenser=new V(3.696f,3.497f,-.808f);
                Hose(p+Y*2.62f,p+Y*3.011f,condenser+Y*2.476f,condenser+Y*1.477f,.08f,0xb77746,steel);
                for(int i=0;i<71;i++){
                    V Coil(int j)=>condenser+Rad(j*.581f)*.321f+Y*(1.487f-.02f*j);
                    Tube(Coil(i),Coil(i+1),.042f,0xc47c43,steel,7);
                }
                Pipe(condenser-Y*.371f,condenser+Y*1.603f,.133f,iron);
                Pipe(p+Z*.724f+Y*.733f,p+Z*1.223f+Y*.733f,.066f,rust);
                Pipe(p+Z*1.223f+Y*.733f,p+Z*1.223f-Y*1.361f,.066f,rust);
                WheelTap(p+Z*1.414f+Y*.713f,.203f);
                Dial(p+Z*.749f+Y*1.183f,.159f);
                Chimney(new V(-3.701f,3.028f,-.722f),3.736f,.183f);
                V rack=new V(-2.624f,3.196f,-1.014f);
                Deck(rack,1.774f,1.441f,rust);
                Crate(rack+Y*.109f,1.416f,.561f,.867f);
                Ring(rack+Y*.847f,X*.472f,Z*.472f,.134f,soot,tyre,19);
                for(int i=0;i<4;i++)Bolt(new V((i-2)*1.85f,.931f,.105f),.036f);
                // Skid plates and lugs still attached where the original route doors were cut.
                for(int j=0;j<4;j++){
                    V a=new V(1.98f+j*.617f,.989f,.127f);
                    Slab(a,.48f,.396f,.062f,j==3?rust:0x406b65,steel);
                    for(int i=0;i<4;i++)Slab(a+Y*(i-.5f)*.048f+Z*.044f,.354f,.017f,.03f,soot);
                }
                V pipe=new V(4.003f,2.937f,.296f);
                Beam(pipe,pipe-Y*2.812f,.109f,iron);
                Slab(pipe-Y*.945f+Z*.082f,.881f,1.199f,.105f,0x242724,plank);
                for(int i=0;i<3;i++)Text79(pipe+Z*.144f-Y*(.618f+i*.299f),i==0?"BEANS":i==1?"BREW":"SOUP",.148f,0xd9c39e);
                for(int i=-1;i<=1;i++){
                    V t=new V(i*1.288f,2.408f,.658f);
                    Tube(t+Y*.186f,t+Y*.29f,.017f,ink);
                    CageLamp(t,.746f);
                }
                for(int s=-1;s<=1;s+=2){
                    V table=new V(2.47f*s,.187f*s+.809f,1.183f);
                    Flask(table+X*.191f,.287f,s==1?jade:rust);
                    Tube(table-X*.154f,table-X*.154f+Y*.139f,.071f,linen,enamel,11,-1,true);
                    Tube(table-X*.154f+Y*.143f,table-X*.154f+Y*.148f,.058f,ink,tyre,11,-1,true);
                }
                Finish();
            }
        }
    }
}
