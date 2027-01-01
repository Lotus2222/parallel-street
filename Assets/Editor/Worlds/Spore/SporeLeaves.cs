using UnityEngine;
using UnityEditor;
using P=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Spore {
            // The green channel carries the lamina, the warm channel the veins.
            // Leaves, shadow casters and the delicate airborne roots share one atlas.
            public static void BindForest(Material skin){
                var state=Random.state;
                Random.InitState(660277);
                var tex=new Epiphytes().Paint();
                Random.state=state;
                if(!studyOnly)StoreLight(ref tex,"Spore - Herbarium");
                skin.SetTexture("_SporeLeaves",tex);
                if(!studyOnly)EditorUtility.SetDirty(skin);
            }
            sealed class Epiphytes {
                const int span=512,width=span*4;
                readonly Color32[] map=new Color32[width*width];
                int offset;
                static P Vane(float a)=>new P(Sin(a),Cos(a));
                static byte Channel(float v)=>(byte)Clamp(v,0,255);
                void Dot(int x,int y,float lum,float gold,float alpha=1){
                    map[offset+y*width+x]=new Color32(Channel(lum+gold),Channel(lum),Channel(lum-.62f*gold),Channel(alpha*255));
                }
                // A tapered line drawn a row at a time. Narrow veins stay visible
                // even where two leaves overlap.
                void Ink(P a,P b,float r0,float r1,float light,float warmth=0,bool cut=false){
                    P d=b-a;
                    float length=d.magnitude;
                    if(length<.015f)return;
                    d/=length;
                    float w=Max(r0,r1)+1;
                    int y0=Max(3,FloorToInt(Min(a.y,b.y)-w)),y1=Min(span-4,CeilToInt(Max(a.y,b.y)+w));
                    float dx=w/Max(.001f,Abs(d.y));
                    for(int y=y0;y<=y1;y++){
                        float cy=y-a.y;
                        float cx=a.x+cy*d.x/(Abs(d.y)<.001f?.001f:d.y);
                        int x0=Max(3,FloorToInt(Max(Min(a.x,b.x)-w,cx-dx))),x1=Min(span-4,CeilToInt(Min(Max(a.x,b.x)+w,cx+dx)));
                        for(int x=x0;x<=x1;x++){
                            float t=Clamp((x-a.x)*d.x+cy*d.y,0,length);
                            float u=x-a.x-d.x*t,v=cy-d.y*t;
                            float dist=Sqrt(u*u+v*v);
                            float r=r0+(r1-r0)*t/length;
                            if(dist>r+.5f)continue;
                            int i=offset+y*width+x;
                            if(cut){map[i].a=0;continue;}
                            float shade=light*(.95f+.11f*t/length+(u*d.y-v*d.x)*.114f/Max(1,r));
                            Dot(x,y,shade,warmth,Max(map[i].a/255f,Clamp01(r+.5f-dist)));
                        }
                    }
                }
                void Blade(P p,P d,float r,float light,float gold){
                    P m=p+d*.41f;
                    Ink(m,p,r,.2f,light*.93f,gold);
                    Ink(m,p+d,r,.2f,light,gold);
                    if(r>6)Ink(p,p+d*.84f,r*.09f,.23f,light*1.16f,gold+8);
                }
                // Curving longitudinal ribs and slits follow each blade's own
                // contour. The tears run from the edge inwards like a split sail.
                void Shield(int variant){
                    bool broad=variant==0||variant==1,spot=variant==15;
                    for(int y=4;y<508;y++){
                        float t=(y-4)/504f;
                        float axis=256+12*Sin(6*t);
                        float a=Pow(Sin(PI*Pow(t,broad?.66f:.88f)),broad?.84f:.68f);
                        for(int x=5;x<507;x++){
                            float side=x-axis,u=Abs(side)/205f;
                            float edge=a*(1+.026f*Sin(61*t+Sign(side)*1.7f)+.012f*Cos(117*t));
                            if(broad)edge+=.144f*Exp(-42*(t-.19f)*(t-.19f));
                            if(variant==7)edge*=.79f+.18f*Sin(t*55-1.85f*u);
                            if(u>edge)continue;
                            float rib=t-(.276f*u+.084f*u*u)*(broad?1:.43f);
                            float f=Abs(Repeat(rib*(broad?9:25)+.12f*Sign(side),1)-.5f);
                            float v=Exp(-1170*f*f);
                            float high=Exp(-255*f*f);
                            float grain=Sin(rib*1377)*.5f+Cos(rib*449);
                            float shade=155+26*t+14*Sin(t*17+side*.017f)+14*Sign(side)+grain*6+R(-6,6);
                            shade+=v*(broad?72:29)-21*high+25*Exp(-88*(edge-u));
                            float gold=variant==0?36*v-8:10*v+2;
                            if(spot&&Sin(.123f*x+1.5f*Sin(y*.053f))+Cos(y*.131f+.9f*Cos(.069f*x))>1.66f)shade+=56;
                            Dot(x,y,shade,gold);
                        }
                    }
                    if(variant==1||variant==2)for(int s=-1;s<=1;s+=2)for(int i=0;i<9;i++){
                        if(variant==2&&R()<.61f)continue;
                        float y=48+i*45+R(-7,7);
                        P a=new P(256+s*R(43,96),y);
                        Ink(a,a+new P(218*s,variant==2?R(15,57):R(81,128)),.8f,variant==2?R(3,9):R(17,24),0,0,true);
                        if(variant==1&&i<7){
                            var b=a+new P(-s*26,2);
                            Ink(b,b+new P(17*s,11),R(2,5),4,0,0,true);
                        }
                    }
                    P last=new P(256,4);
                    for(int j=1;j<=32;j++){
                        P q=new P(256+12*Sin(6*j/32f),4+15.69f*j);
                        Ink(last,q,6-.17f*j,5.88f-.17f*j,228,23);
                        last=q;
                    }
                }
                void Fern(int tile){
                    bool fine=tile==4;
                    int n=fine?24:tile==5?13:36;
                    for(int s=-1;s<=1;s+=2)for(int i=0;i<n;i++){
                        float t=(i+(s+1)*.21f)/n;
                        P p=new P(256,27+t*458);
                        float len=215*Pow(1-t,.6f)*R(.89f,1.12f)*(.72f+.28f*Min(1,t*8));
                        P d=Vane(s*(1.31f-.61f*t))*len;
                        float brightness=R(158,206);
                        if(tile==6){Blade(p,d,R(5,8),brightness,8);continue;}
                        Ink(p,p+d,2.2f,.56f,184,16);
                        int count=fine?16:8;
                        for(int j=0;j<count;j++)for(int k=-1;k<=1;k+=2){
                            P a=p+d*((j+.2f*k+.47f)/count);
                            P b=Vane(s*(1.23f-.62f*t)+k*.86f)*(fine?R(10,21):R(16,29))*(1-.53f*t);
                            if(fine)Blade(a,b,R(3.2f,5.2f),brightness+R(-24,26),7);
                            else{
                                Ink(a,a+b,1,7,brightness+R(-19,19),6);
                                Ink(a,a+b,.83f,.16f,211,19);
                            }
                        }
                    }
                    Ink(new P(256,3),new P(256,498),5,.63f,218,24);
                }
                void Tuft(int tile){
                    bool fan=tile==10,grass=tile==3;
                    int n=fan?39:grass?26:tile==9?152:tile==8?98:55;
                    for(int i=0;i<n;i++){
                        float r=Sqrt((i+.5f)/n),a=i*2.39996f;
                        P foot=new P(256,4);
                        P p=new P(256,245)+Vane(a)*r*188;
                        P d=Vane(a+R(-.82f,.82f))*R(48,84);
                        float w=R(8,16);
                        if(fan||grass){
                            p=foot+Vector2.up*(fan?141:5);
                            float yaw=(i/(n-1f)-.5f)*(fan?2.42f:1.78f);
                            d=Vane(yaw)*(fan?R(304,354):R(233,495))*(1-.34f*yaw*yaw);
                            w=fan?9:R(6,13);
                        }else if(tile==8||tile==9){p-=d*.4f;w*=1.39f;}
                        float val=R(114,222)*(.87f+.18f*r);
                        Ink(foot,p,3.06f,.87f,132,14);
                        Blade(p,d,w,val,R(-8,18));
                    }
                }
                void Trail(int tile){
                    int count=tile==13?32:8;
                    for(int i=0;i<count;i++){
                        float x=R(29,483);
                        int steps=RoundToInt(R(15,41));
                        P a=new P(x,5);
                        for(int j=1;j<=steps;j++){
                            P b=a+new P(Sin(i+j*.57f)*4+R(-1,1),12);
                            Ink(a,b,2,1.9f,142,14);
                            P d=Vane((j%2==0?1:-1)*R(.28f,1.13f))*R(15,37);
                            if(tile==13)Ink(a,a+d*.46f,2,.4f,R(92,221),17);
                            else Blade(a,d,tile==12?R(7,16):R(3,6),R(111,222),R(-5,27));
                            a=b;
                        }
                    }
                }
                public Texture2D Paint(){
                    for(int t=0;t<16;t++){
                        offset=(t%4)*span+(t/4)*width*span;
                        if(t<3||t==7||t==15)Shield(t);
                        else if(t>=4&&t<=6)Fern(t);
                        else if(t>=12)Trail(t);
                        else Tuft(t);
                    }
                    // Preserve the colour of the blade right up to a cut edge.
                    for(int i=0;i<map.Length;i++)if(map[i].a==0)map[i]=new Color32(165,167,163,0);
                    var tex=new Texture2D(width,width,TextureFormat.RGBA32,true,true){
                        name="Spore - Herbarium",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,anisoLevel=4,mipMapBias=-.32f
                    };
                    tex.SetPixels32(map);tex.Apply(true,false);
                    return tex;
                }
            }
        }
    }
}
