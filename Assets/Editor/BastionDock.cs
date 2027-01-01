using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // A stranded trawler forms the inhabited bridge. The ribs flare above
            // a narrow keel and sweep up into a raised foredeck at the port end.
            static void DryDock(){
                Begin("Fort - high and dry",0,G(19.18f)+8.568f,19.18f,180);
                const int ribs=26;
                V Shell(float u,float v,int s){
                    float bow=Pow(Max(0,(u-.514f)/.486f),2.63f);
                    float stern=Pow(Max(0,(.195f-u)/.195f),2);
                    float reach=3.279f*(1-bow)*(.999f-.172f*stern);
                    float flare=Sqrt(v)*(1.352f-.352f*v);
                    return new V(Lerp(-11.738f,10.26f,u)+2.496f*bow*v-1.122f*v*stern,
                        4.238f*v+(1.914f+.602f*v)*bow+.791f*stern,reach*flare*s);
                }
                float[] cuts={0,.07f,.197f,.357f,.42f,.61f,.797f,.845f,.963f,1};
                int[] patina79={0x3b2421,0x763322,0x913824,0xaa6035,0x244549,0x254b50,0xc8a978,0x295559,0x633825};
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<ribs;i++){
                        float u=(float)i/ribs,t=(i+1f)/ribs;
                        for(int j=0;j<cuts.Length-1;j++){
                            float y=cuts[j],z=cuts[j+1];
                            V a=Shell(u,y,s),b=Shell(t,y,s),c=Shell(t,z,s),d=Shell(u,z,s);
                            int tint=Tone(patina79[j],.972f+.07f*Sin(i*14.3f+j*.1f));
                            Quad(a,b,c,d,tint,j<4?steel:enamel);
                            if(j==5||j==3||j==8)Beam(a,b,j==8?.197f:.089f,j==5?iron:rust);
                            if(i%4==0&&j<8)Beam(a,d,.045f,0x483632);
                            if(i==0&&s==1)Quad(a,d,Shell(u,z,-s),Shell(u,y,-s),rust);
                        }
                        V rail=Shell(u,1,s);
                        if(i%2==0)Tube(rail,rail+Y*.918f,.043f,iron,steel,6);
                        for(int j=1;j<=2;j++)Tube(rail+Y*(.446f*j),Shell(t,1,s)+Y*(.446f*j),.029f,0xad8866,steel,6);
                        if(s==1)Quad(rail,Shell(t,1,s),Shell(t,1,-s),Shell(u,1,-s),timber,plank);
                        if(i>=3&&i<=19&&i%2==1&&i!=13&&i!=15){
                            V p=Shell(u,.693f,s);
                            Tube(p-Z*.24f*s,p+Z*.083f*s,.315f,iron,steel,16,-1,true);
                            Tube(p+Z*.089f*s,p+Z*.106f*s,.241f,0x223234,window,16,-1,true);
                            Ring(p+Z*.108f*s,X*.295f,Y*.295f,.036f,tan,steel,16);
                        }
                    }
                    V hawse=Shell(21f/ribs,.682f,s);
                    Tube(hawse-Z*.623f*s,hawse+Z*.144f*s,.339f,iron,steel,18,-1,true);
                    Ring(hawse+Z*.173f*s,X*.331f,Y*.331f,.079f,silver,steel,15);
                    V crown=hawse+Z*s*.255f-Y*2.442f;
                    Chain(hawse+Z*s*.255f,2.23f,.081f);
                    Ring(crown,X*.209f,Y*.209f,.094f,soot,steel,13);
                    Beam(crown,crown-Y*1.937f,.194f,coal);
                    Beam(crown-Y*.4f-X*.632f,crown-Y*.4f+X*.632f,.146f,iron);
                    for(int j=-1;j<=1;j+=2){
                        V f=crown-Y*1.106f+X*.985f*j;
                        Bend(crown-Y*.963f,X*.986f*j,-Y*.962f,.138f,coal);
                        Face(f-X*.393f*j,f+Y*.716f-X*.021f*j,f+X*.29f*j,coal,steel);
                    }
                    for(int j=0;j<3;j++){
                        V p=Shell(.141f+j*.112f,.416f,s)+Z*.539f*s-Y*(.262f*j);
                        Ring(p,X*.739f,Y*.739f,.273f,soot,tyre,18);
                        Ring(p+Z*.118f*s,X*.719f,Y*.719f,.24f,0x342a24,tyre,18);
                        for(int l=-1;l<=1;l+=2)Strap(p+Y*.735f+X*.247f*l,Shell(.141f+j*.112f+.014f*l,1,s),.052f);
                    }
                }
                Slab(new V(.966f,2.963f,3.351f),2.491f,1.549f,.124f,0x2b4140);
                // White gull painted over the trawler's former registry.
                V gull=new V(.966f,2.931f,3.42f);
                for(int j=-1;j<=1;j+=2){
                    V u=X*j;
                    Face(gull-Y*.349f,gull+u*.468f+Y*.368f,gull+u*.458f+Y*.044f,0xe0ca94,paintMetal);
                    Face(gull+u*.458f+Y*.044f,gull+u*.468f+Y*.368f,gull+u*1.117f+Y*.17f,0xe0ca94,paintMetal);
                }
                V deck=new V(-2.441f,4.289f,.166f);
                Slab(deck+Y*1.42f,6.324f,2.864f,4.576f,0x934829,enamel,.173f);
                Glass(deck+Y*1.522f+Z*2.351f,4.794f,1.212f,6,ivory);
                Deck(deck+Y*2.864f,7.672f,5.461f);
                V cabin=deck+Y*4.137f;
                Slab(cabin,5.048f,2.442f,3.588f,0xcfaf78,enamel,.13f);
                for(int s=-1;s<=1;s+=2){
                    Glass(cabin+Y*.206f+Z*1.834f*s,4.784f,1.162f,7,iron);
                    Slab(cabin+X*2.528f*s+Y*.184f,.15f,1.278f,3.473f,0x203133,window);
                    for(int j=-2;j<=2;j++)Slab(cabin+X*2.623f*s+Y*.185f+Z*j*.839f,.136f,1.338f,.097f,tan);
                    Fence(deck+Z*s*2.689f-X*3.81f+Y*2.946f,deck+Z*s*2.689f+X*3.81f+Y*2.946f,.884f,yolk,8);
                    MarkerLight(cabin+Y*1.36f+X*2.638f*s+Z*2.257f,.159f);
                }
                Deck(cabin+Y*1.28f,5.964f,4.332f,rowan);
                V stack=deck-X*5.52f;
                Tube(stack,stack+Y*5.521f,1.187f,rowan,enamel,22,.856f,true);
                Tube(stack+Y*3.512f,stack+Y*4.432f,.987f,linen,steel,22,.945f,true);
                Tube(stack+Y*5.177f,stack+Y*6.167f,.948f,soot,steel,22,.987f,true);
                for(int j=0;j<3;j++)Chimney(stack-X*(1.731f+.421f*j)+Z*.442f*j,5.344f-.817f*j,.154f);
                Ladder(stack+Z*1.21f,5.91f);
                V mast=deck+X*6.714f+Y*.481f;
                Tube(mast,mast+Y*10.816f,.212f,ochre,steel,12,.095f,true);
                for(int j=0;j<3;j++){
                    V q=mast+Y*(6.168f+j*1.88f);
                    float r=2.436f-.691f*j;
                    Beam(q-X*r,q+X*r,.11f,rust);
                    for(int s=-1;s<=1;s+=2)Wire(q+X*r*s,mast+Y*10.779f,.215f,.034f);
                }
                for(int j=0;j<3;j++){
                    Wire(stack+Y*(6.09f-.691f*j),mast+Y*(10.227f-j*.948f),1.626f,.037f);
                    Wire(mast+Y*(9.967f-j*1.053f),Shell(.964f,1,1)+Y*.846f,1.08f-.227f*j,.044f);
                }
                Tube(cabin+Y*1.264f,cabin+Y*4.291f,.104f,ivory);
                Slab(cabin+Y*4.181f,2.869f,.32f,.303f,tan);
                Finish();
            }
            static void Cradles(){
                Begin("Fort - slipway girders",0,G(19.18f),19.18f,180);
                for(int s=-1;s<=1;s+=2){
                    for(int f=-1;f<=1;f+=2){
                        V p=new V(4.447f*s,0,1.442f*f);
                        V q=new V(3.676f*s,8.479f,1.249f*f);
                        Beam(p-Y*.435f,q,.422f,iron);
                        Beam(p-X*s*.308f-Y*.439f,q-X*s*.308f,.149f,rowan);
                        Beam(p+Y*6.323f,q-X*2.114f*s,.29f,0x7d3823);
                        Beam(p+Y*7.164f,q+Z*f*1.488f+Y*1.472f,.412f,rust);
                        for(int j=0;j<4;j++){
                            V end=V.Lerp(p,q,.133f+j*.226f);
                            Slab(end,.791f,.239f,.656f,tan);
                            if(f==1&&j<3)Beam(end,end-Z*2.744f+Y*1.926f,.133f,rust);
                        }
                        Slab(p,.904f,1.891f,.901f,rust);
                        Slab(p+Y*.744f,1.045f,.188f,1.059f,ochre);
                    }
                    Slab(new V(0,8.342f,s*.851f),21.164f,.611f,.467f,rust);
                    for(int j=-1;j<=1;j+=2)Slab(new V(0,8.342f+j*.293f,s*.851f),21.166f,.108f,.698f,iron);
                    for(int j=-4;j<=4;j++)Beam(new V(j*2,8.57f,s*.736f),new V(j*2,10.43f,s*3.103f),.267f,iron);
                    V t=new V(s*9.887f,8.642f,2.676f);
                    for(int j=0;j<3;j++)Wire(t+X*j*.437f,t+X*s*1.94f+Z*12.844f+Y*4.77f,.774f+j*.732f,.068f);
                }
                Finish();
            }
        }
    }
}
