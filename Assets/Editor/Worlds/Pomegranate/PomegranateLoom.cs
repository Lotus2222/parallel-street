using UnityEngine;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    // Design on a 240 x 384 knot grid. Each knot occupies four texels,
    // with a slightly lighter warp and a darker weft.
    static Texture2D NarArt(){
        const int W=512,H=800,red=0x861e2a,dark=0x3a2323,white=0xe9d5ad,ochre=0xb39462,indigo=0x362c26;
        var paint=new Color32[4*W*H];
        var random=new System.Random(1969);
        int variant=0;
        void Knot(int x,int y,int c){
            int a=x*2+256,b=y*2+400;
            if(a<0||a>=W||b<0||b>=H)return;
            float f=.873f+(float)random.NextDouble()*.223f+.034f*Sin(.19f*y);
            int k=variant*W+b*W*4+a;
            paint[k]=ColorFor(Tone(c,f));paint[k+1]=ColorFor(Tone(c,f*1.047f));
            paint[k+4*W]=ColorFor(Tone(c,f*.83f));paint[k+4*W+1]=ColorFor(Tone(c,f*.93f));
        }
        void Box(int x,int y,int w,int h,int c){
            for(int u=-w;u<=w;u++)for(int v=-h;v<=h;v++)Knot(x+u,y+v,c);
        }
        void Path(int x,int y,int r,int c,params int[] pairs){
            for(int i=2;i<pairs.Length;i+=2){
                int dx=pairs[i]-pairs[i-2],dy=pairs[i+1]-pairs[i-1],n=Max(1,Max(Abs(dx),Abs(dy)));
                for(int j=0;j<=n;j++)Box(x+pairs[i-2]+RoundToInt(dx*j/(float)n),y+pairs[i-1]+RoundToInt(dy*j/(float)n),r,r,c);
            }
        }
        void Star(int x,int y,int r,int c,int a,int b){
            for(int j=-r;j<=r;j++)for(int i=-r;i<=r;i++){
                float u=Max(Abs(i),Abs(j)),v=Min(Abs(i),Abs(j));
                float d=Min(u+.79f*v,1.215f*u+.09f*v);
                if(d>r)continue;
                Knot(x+i,y+j,d>r*.863f?a:d>r*.695f?c:d>r*.523f?b:d>r*.248f?a:c);
            }
            Box(x,y,1,1,b);
        }
        for(variant=0;variant<3;variant++){
            int field=variant==0?red:variant==1?indigo:0x84111b;
            int med=variant==0?indigo:variant==1?red:0xe4c18a;
            int trim=variant==2?0x471418:white;
            for(int x=-128;x<128;x++)for(int y=-200;y<200;y++){
                int a=127-Abs(x),b=199-Abs(y),t=Min(a,b),s=a<b?Abs(y):Abs(x);
                int c=t<6?dark:t<9?red:t<11?white:t<19?(Abs((s+3)%8-4)<Abs(t-15)?dark:ochre):
                     t<20?dark:t<22?white:t<42?med:t<45?white:t<47?red:t<54?((t+s)%5<2?indigo:ochre):t<56?white:field;
                if(t>=56&&(x+y)%6==0)c=Tone(c,.872f);
                Knot(x,y,c);
            }
            for(int side=-1;side<=1;side+=2){
                for(int j=-7;j<=7;j++)Star(side*96,j*24,9,red,trim,ochre);
                for(int j=-3;j<=3;j++)Star(j*24,side*168,10,red,trim,dark);
            }
            for(int j=-3;j<=3;j++)for(int t=-6;t<=6;t++)
                if((Abs(j)+Abs(t))%2==0)Star(j*21,t*22,6,med,white,ochre);
            if(variant==1){
                // Two birds drinking from one fruit. Profiles are stepped on
                // the actual knot grid, including the individual flight feathers.
                const int silk=0xd5bd8c, wine=0x621f2a, ink=0x38272c, moss=0x7d7b61;
                void Disk(int x,int y,int w,int h,int dye){
                    for(int j=-h;j<=h;j++)for(int i=-w;i<=w;i++)
                        if(i*i*h*h+j*j*w*w<=w*w*h*h)Knot(x+i,y+j,dye);
                }
                Box(0,0,72,144,wine);
                Box(0,0,67,139,silk);
                Box(0,0,64,136,0xd9bc88);
                for(int s=-1;s<=1;s+=2){
                    int cy=s*72;
                    for(int i=-1;i<=1;i++){
                        Star(53*s,i*42,7,wine,white,ink);
                        Star(i*25,124*s,7,ink,ochre,wine);
                    }
                    for(int i=0;i<2;i++){
                        int r=3-i*2,co=i==0?ink:wine;
                        Path(0,cy,r,co,-54*s,31*s,22*s,31*s,36*s,22*s,52*s,22*s);
                        Path(0,cy,r,co,9*s,31*s,19*s,12*s,42*s,9*s);
                        Path(0,cy,r,co,-11*s,31*s,2*s,11*s);
                        Path(0,cy,r,co,-46*s,-8*s,-53*s,-29*s,-28*s,-42*s,-21*s,-37*s);
                    }
                    Disk(-22*s,cy-18*s,16,19,ink);
                    Disk(-22*s,cy-18*s,14,17,wine);
                    Disk(-25*s,cy-21*s,9,10,white);
                    Disk(-27*s,cy-22*s,5,5,ink);
                    Knot(-28*s,cy-23*s,white);
                    Path(0,cy,2,ink,-35*s,-18*s,-48*s,-12*s,-34*s,-13*s);
                    Disk(-10*s,cy+3*s,26,18,ink);
                    Disk(-10*s,cy+3*s,24,16,wine);
                    Disk(-9*s,cy,17,12,white);
                    for(int i=4;i>=0;i--){
                        int f=i*6;
                        void Wing(int r,int co){
                            Path(0,cy,r,co,-13*s,(7-i*3)*s,17*s,(8-f)*s,(51-i*5)*s,(-9-f)*s,(54-i*6)*s,(-26-f/2)*s);
                        }
                        Wing(4,ink);Wing(2,i%2==0?moss:white);
                    }
                    Star(-5*s,cy,9,red,ochre,ink);
                    for(int j=-4;j<=4;j++){
                        int t=j*29;
                        Path(s*96,t,1,white,-5,-9,5,0,5,7,-5,9,-5,3,2,0);
                    }
                }
                Disk(0,0,22,19,ink);Disk(0,0,20,17,wine);
                Star(0,0,15,white,ochre,red);
                for(int s=-1;s<=1;s+=2){
                    Path(0,0,2,wine,s*7,-16,s*11,-27,0,-20);
                    Path(0,0,2,moss,s*19,0,s*31,-11,s*40,0,s*31,11,s*19,0);
                }
                continue;
            }
            if(variant==2){
                // A second design, arranged around a fruiting stem and hooked leaves.
                Path(0,0,3,dark,0,-134,0,133);
                Path(0,0,1,ochre,0,-134,0,133);
                for(int j=-2;j<=2;j++){
                    int y=j*53;
                    for(int s=-1;s<=1;s+=2){
                        void Branch(int r,int dye){
                            Path(0,y,r,dye,0,-24,s*18,-18,s*36,0,s*50,0,s*56,-8,s*50,-13,s*45,-9);
                            Path(0,y,r,dye,s*25,-11,s*23,4,s*35,16,s*47,16);
                        }
                        Branch(3,indigo);Branch(1,white);
                        Star(s*52,y+15,10,red,ochre,dark);
                    }
                    Star(0,y+1,19,indigo,white,ochre);
                    Star(0,y+1,12,dark,red,white);
                    for(int side=-1;side<=1;side+=2)Path(0,y,1,ochre,0,17,side*5,23,side*7,20);
                }
                continue;
            }
            for(int center=-1;center<=1;center++){
                int y=center*92;
                for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2){
                    void Hook(int radius,int col){
                        int[] seq={9,29,26,40,39,28,31,20,22,28,36,36,51,22,51,12,41,12,41,17};
                        for(int i=0;i<seq.Length;i++)seq[i]*=i%2==0?a:b;
                        Path(0,y,radius,col,seq);
                    }
                    Hook(4,dark);Hook(3,trim);Hook(1,ochre);
                    Star(a*58,y+b*36,7,indigo,white,red);
                }
                Star(0,y,38,med,trim,dark);
                Star(0,y,22,indigo,ochre,white);
                Star(0,y,14,red,white,dark);
                for(int s=-1;s<=1;s+=2){
                    Star(s*51,y,9,white,red,dark);
                    Path(0,y,1,white,s*32,0,s*44,0);
                }
            }
        }
        // Stylised miniature with an arch, a branching fruit tree and paired birds.
        variant=3;
        Box(0,0,128,200,white);
        Box(0,0,116,188,red);Box(0,0,112,184,ochre);Box(0,0,107,178,indigo);
        Box(0,0,95,164,white);
        for(int s=-1;s<=1;s+=2){
            for(int i=-9;i<=9;i++)Star(s*101,i*18,5,red,white,ochre);
            for(int i=-5;i<=5;i++)Star(i*18,s*172,5,red,white,ochre);
        }
        for(int x=-82;x<=82;x++){
            int y=FloorToInt(63+Sqrt(84*84-x*x));
            for(int v=-111;v<y;v++)Knot(x,v,Abs(x)>76||v>y-5?ochre:0x6c111b);
        }
        Path(0,0,3,ochre,0,-92,0,94);
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<4;i++){
                int y=-81+i*42;
                Path(0,y,2,ochre,0,0,s*33,18,s*46,42,s*43,52);
                Star(s*43,y+46,13,red,white,ochre);
                Path(0,y,2,white,s*22,13,s*16,27,s*24,24,s*27,17);
            }
            Path(0,-58,4,white,s*46,0,s*26,6,s*27,20,s*16,23);
            Path(0,-58,2,ochre,s*54,12,s*24,8,s*34,1);
        }
        Star(0,105,18,red,white,ochre);
        for(int i=-3;i<=3;i++)Star(i*24,-138,10,red,ochre,indigo);
        var tex=new Texture2D(4*W,H,TextureFormat.RGBA32,true,false){name="NarLoom",filterMode=FilterMode.Trilinear,anisoLevel=8,wrapMode=TextureWrapMode.Clamp};
        tex.SetPixels32(paint);tex.Apply();
        if(!studyOnly)StoreLight(ref tex,"Pomegranate textiles");
        return tex;
    }
}
