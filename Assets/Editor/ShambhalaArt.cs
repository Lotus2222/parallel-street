using UnityEngine;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    // Coordinates on each woodblock run from -100 to 100, bottom to top.
    // Tiles eleven and twelve are stencils for copper repoussé and printed linen.
    static Texture2D RidgeArt(){
        const int tile=320,size=4*tile,ochre=0xf2b337,gilt=0xffde76,paper=0xffedc2,
                  red=0xcb3923,indigo=0x103861,jade=0x149c85,wine=0x721d27,ink=0x261935;
        var pixels=new Color32[size*size];
        int id=0;
        void Dot(float x,float y,float rx,float ry,int c,float a=0){
            float u=Cos(a),v=Sin(a),f=tile/200f;
            int i1=FloorToInt((x+100)*f),j1=FloorToInt((y+100)*f);
            int r=CeilToInt(Max(rx,ry)*f+1);
            var col=ColorFor(c);
            for(int j=Max(0,j1-r);j<=Min(tile-1,j1+r);j++)
                for(int i=Max(0,i1-r);i<=Min(tile-1,i1+r);i++){
                    float h=(i+.5f)/f-100-x,k=(j+.5f)/f-100-y;
                    float s=(h*u+k*v)/rx,t=(k*u-h*v)/ry;
                    if(s*s+t*t<=1)pixels[(id/4*tile+j)*size+id%4*tile+i]=col;
                }
        }
        void Disc(float x,float y,float r,int c)=>Dot(x,y,r,r,c);
        void Pen(float r,int c,params float[] xy){
            for(int j=2;j<xy.Length;j+=2){
                float x=xy[j-2],y=xy[j-1],u=xy[j]-x,v=xy[j+1]-y;
                int m=1+CeilToInt(Sqrt(u*u+v*v)/Max(.48f,r*.62f));
                for(int i=0;i<=m;i++)Disc(x+u*i/m,y+v*i/m,r,c);
            }
        }
        void Rim(int r,float w,int c)=>Pen(w,c,-r,-r,r,-r,r,r,-r,r,-r,-r);
        void Lotus(float x,float y,float w,int n,int col){
            for(int j=-n;j<=n;j++){
                float a=j*1.23f/n;
                float dx=x+w*Sin(a),dy=y+w*Cos(a)*.473f;
                Dot(dx,dy,w*.283f,w*.652f,gilt,-a);
                Dot(dx,dy,w*.198f,w*.565f,col,-a);
                Dot(dx,dy,w*.077f,w*.383f,paper,-a);
            }
            Dot(x,y-.163f*w,w*.812f,w*.182f,ochre);
        }
        void Rosette(float x,float y,float r,int n,int c){
            for(int i=0;i<n;i++){
                float a=6.2831853f*i/n;
                Dot(x+r*Cos(a),y+r*Sin(a),r*.646f,2.355f*r/n,gilt,a);
                Dot(x+r*Cos(a),y+r*Sin(a),r*.546f,1.641f*r/n,c,a);
            }
            Disc(x,y,.53f*r,ochre);Disc(x,y,.353f*r,wine);Disc(x,y,.21f*r,paper);
        }
        for(id=0;id<=10;id++){
            int dye=id%3==1?wine:id%3==0?indigo:0x125558;
            Disc(0,0,146,dye);Rim(97,2,gilt);Rim(89,1.1f,ochre);
            for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2){
                Rosette(76*j,76*k,9,5,red);
                Pen(1.5f,gilt,82*j,49*k,68*j,59*k,53*j,55*k,56*j,66*k,51*j,81*k);
            }
            switch(id){
                case 0:
                    for(int j=-1;j<=1;j+=2){
                        Dot(31*j,4,19,39,gilt,-.302f*j);
                        Dot(30*j,3,14,31,red,-.302f*j);
                        Dot(42*j,41,19,18,gilt);Disc(33*j,42,5,ink);Disc(34*j,44,2,paper);
                        for(int k=-1;k<=1;k+=2)Dot(j*(26+k*12),-48,8,24,gilt,.6f*k*j);
                        for(int k=0;k<5;k++)Pen(1.4f,ochre,j*(19+2*k),-16+9*k,j*(28+k*2),-22+9*k,j*(37+2*k),-14+9*k);
                        Dot(j*48,4,6,22,gilt,-.74f*j);
                    }
                    break;
                case 1:Lotus(0,-27,57,4,red);Disc(0,45,12,gilt);break;
                case 2:
                    Pen(3,gilt,0,-61,0,70);Disc(0,59,9,red);Disc(0,-54,7,gilt);
                    Dot(0,17,62,28,gilt);Dot(0,15,57,22,jade);
                    for(int i=-3;i<=3;i++){
                        Pen(2.2f,gilt,0,44,i*20,11,i*20,-22-Abs(i)*6);
                        Disc(i*20,-22-Abs(i)*6,4,ochre);
                    }
                    Pen(3,gilt,-65,11,65,11);break;
                case 3:
                    Pen(3,gilt,0,-68,0,71);Disc(0,61,6,gilt);
                    for(int i=0;i<4;i++){
                        int y=39-i*23;
                        Pen(5,ochre,-43,y,0,y+8,43,y);Pen(2,paper,-46,y+2,0,y+10,46,y+2);
                        for(int j=-2;j<=2;j++)Pen(2,i%2==1?paper:jade,j*18,y-7,j*18,y-14);
                    }
                    for(int i=-2;i<=2;i++)Dot(i*18,-47,4,12,gilt);
                    break;
                case 4:
                    Dot(0,-11,43,39,gilt);Dot(0,-12,36,32,jade);Rosette(0,-14,16,7,red);
                    for(int i=-1;i<=1;i+=2)Dot(i*21,51,8,25,gilt,-i*.736f);
                    Dot(0,52,9,21,red);Dot(0,29,32,6,gilt);Dot(0,-53,34,6,gilt);break;
                case 5:
                    for(int i=-1;i<=1;i+=2)for(int k=-1;k<=1;k+=2){
                        float[] path={0,23*k,46*i,-23*k,23*i,-46*k,-23*i,0,0,23*k};
                        Pen(8,ink,path);Pen(5,gilt,path);Pen(1,red,path);
                    }
                    for(int i=0;i<4;i++){
                        float a=i*PI/2;
                        Pen(4,gilt,46*Sin(a),46*Cos(a),69*Sin(a)+23*Cos(a),69*Cos(a)-23*Sin(a),46*Sin(a)+46*Cos(a),46*Cos(a)-46*Sin(a));
                    }
                    break;
                case 6:
                    Dot(-2,10,37,58,paper,.498f);Dot(28,-33,17,43,gilt,.802f);
                    Disc(-12,23,28,ochre);Disc(-12,23,23,paper);
                    for(float t=0;t<12;t+=.06f)Disc(-12+1.84f*t*Cos(t),23+1.84f*t*Sin(t),1.69f,wine);
                    Pen(2.5f,red,-29,-4,-11,-17,13,-18,30,-11);break;
                case 7:
                    Disc(0,0,61,gilt);Disc(0,0,55,ochre);Disc(0,0,51,dye);
                    for(int i=0;i<8;i++){
                        float a=i*PI/4;
                        Pen(3.6f,gilt,0,0,69*Sin(a),69*Cos(a));Disc(68*Sin(a),68*Cos(a),5,paper);
                    }
                    Disc(0,0,18,gilt);Disc(0,0,12,red);Disc(0,0,5,paper);break;
                case 8:
                    Rosette(0,0,58,36,red);Disc(0,0,74,ochre);Disc(0,0,71,indigo);
                    Rosette(0,0,42,24,jade);Disc(0,0,51,gilt);Disc(0,0,47,red);
                    Rosette(0,0,29,16,wine);break;
                case 9:
                    for(int j=0;j<26;j++){
                        float a=j*PI/13;
                        Dot(65*Cos(a),2+68*Sin(a),11,4,ochre,a);
                        Dot(65*Cos(a),2+68*Sin(a),9,3,red,a);
                    }
                    Disc(0,2,61,ochre);Disc(0,2,58,jade);
                    for(int j=0;j<31;j++){
                        float a=j*PI/15.5f;
                        Pen(.614f,0x40bc9a,31*Cos(a),2+31*Sin(a),57*Cos(a),2+57*Sin(a));
                    }
                    Disc(0,37,36,gilt);Disc(0,37,32,red);
                    Disc(0,37,28,wine);Disc(0,37,26,0xc8461c);
                    Lotus(0,-59,49,5,red);
                    for(int i=-1;i<=1;i+=2){
                        for(int j=0;j<4;j++){
                            float x=i*(63+Sin(j*4)*6),y=-37+j*28;
                            for(int k=-2;k<=2;k++)Disc(x+i*k*7,y+4*Cos(k),k==0?10:6,gilt);
                            for(int k=-2;k<=2;k++)Disc(x+i*k*7,y+4*Cos(k),k==0?8:5,j%2==0?paper:jade);
                            for(float t=0;t<9;t+=.154f)Disc(x+.92f*t*Sin(t),y+4+.91f*t*Cos(t),.794f,indigo);
                        }
                        Dot(17*i,-25,24,13,gilt,.21f*i);
                        Dot(17*i,-25,22,11,red,.21f*i);
                        Pen(1.14f,ochre,2*i,-31,18*i,-29,32*i,-21);
                        Rosette(62*i,-62,13,7,red);
                    }
                    Dot(0,-3,23,32,gilt);Dot(0,-3,21,30,red);
                    for(int k=0;k<5;k++)Pen(.8f,ochre,-17,15-k*4,9,-k*3,17,-1-k*3);
                    Pen(3,gilt,-13,18,8,1,21,-4);Dot(0,-12,12,4,gilt);
                    Disc(0,53,8,ink);Dot(0,35,17,20,ink);Dot(0,31,14,14,gilt);
                    for(int i=-1;i<=1;i+=2){
                        Pen(.77f,wine,3*i,32,6*i,31,9*i,33);
                        Pen(.89f,wine,2*i,35,7*i,37,10*i,36);
                    }
                    Disc(0,38,1,red);
                    Pen(.89f,red,-3,25,3,25);break;
                case 10:Rosette(0,0,48,8,red);Rosette(0,0,23,8,jade);break;
            }
        }
        id=11;
        Rosette(0,0,40,8,gilt);
        for(int s=-1;s<=1;s+=2)Pen(4,gilt,0,51*s,23,66*s,0,86*s,-23,66*s,0,51*s);
        id=12;
        Rim(94,1.51f,ink);Rim(86,1.19f,ink);
        for(int j=-1;j<=1;j+=2){
            Rosette(68*j,68,10,6,ink);Rosette(68*j,-68,10,6,ink);
            Pen(1.55f,ink,-47,66*j,47,66*j);Pen(1.51f,ink,-32,72*j,32,72*j);
        }
        Dot(-2,0,36,14,ink,.126f);Dot(28,15,11,24,ink,-.433f);
        Dot(43,29,15,7,ink,-.25f);Pen(3,ink,32,29,33,42,40,33);
        Pen(3.4f,ink,-21,-6,-29,-26,-52,-36,-57,-45);
        Pen(3.5f,ink,-26,-3,-11,-23,-23,-49);
        Pen(3,ink,14,-6,31,-29,49,-36);Pen(3,ink,25,0,52,-10,47,-25);
        for(int k=0;k<3;k++)Pen(2.4f,ink,-27,4,-43,13+k*3,-57,7+k*5,-74,16+k*6);
        for(int i=-1;i<=1;i++){Disc(-7+i*10,26-Abs(i)*8,8,ink);Disc(-7+i*10,26-Abs(i)*8,4,paper);}
        id=13;
        var brush=new System.Random(29);
        float Rand(float s,float t)=>Lerp(s,t,(float)brush.NextDouble());
        Pen(2.2f,0x545454,0,-99,0,94);
        for(int i=0;i<198;i++){
            float y=-64+i*.793f;
            int s=i%2==0?1:-1;
            float span=Rand(14,91)*Pow((100-y)/167,.744f);
            float dip=Rand(.194f,.431f);
            int dye=Tone(0xa5a5a5,Rand(.689f,1.23f));
            Pen(1.4f,dye,0,y,s*span*.58f,y-span*dip*.857f,s*span,y-span*dip);
            for(int j=0;j<=15;j++){
                float x=span*j/15f;
                float u=s*x,v=y-dip*x*(1.618f-.618f*j/15f);
                float r=Rand(2,9)*(.37f+.63f*span/91);
                Pen(Rand(.68f,1.83f),Tone(dye,Rand(.822f,1.273f)),u,v,u+s*r,v+Rand(-1.37f,1.276f)*r);
            }
        }
        var tex=new Texture2D(size,size,TextureFormat.RGBA32,true,false){name="RidgePrint",filterMode=FilterMode.Trilinear,anisoLevel=4,wrapMode=TextureWrapMode.Clamp};
        tex.SetPixels32(pixels);tex.Apply();
        if(!studyOnly)StoreLight(ref tex,"Shambhala prints");
        return tex;
    }
}
