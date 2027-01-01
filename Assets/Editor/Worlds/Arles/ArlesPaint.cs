using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    // All three surfaces use the same loaded flat brush. The paint thickness is
    // accumulated before lighting it, so a fresh stroke buries the ridges below.
    partial class ArlesFirmament {
        const int H=1024;
        readonly int W;
        const float px=4096/(2*PI);
        readonly Color32[] pixels;
        readonly float[] relief;
        bool stars;
        // Two small angular lookup tables in a single texture. Each cell stores
        // an exact rotation centre, a signed radius and the aspect of its orbit.
        // The upper half encodes star haloes, independent of the moving air.
        const int MW=1024,MH=256;
        readonly Color[] orbits=new Color[MW*MH*2];
        void Orbit(float x,float y,float size,float aspect,float direction){
            const float s=MW/(2*PI);
            int cx=RoundToInt((x+PI)*s),cy=RoundToInt(y*s),d=CeilToInt(size*s)+2;
            for(int j=Max(0,cy-d);j<=Min(MH-1,cy+d);j++)
                for(int i=cx-d;i<=cx+d;i++){
                    float a=(i+.5f)/s-PI,h=(j+.5f)/s;
                    float Dist(float lon,float lat,float r,float oval){
                        float u=lon-a,v=(lat-h)/oval;
                        u-=Round(u/(PI*2))*PI*2;
                        return (u*u+v*v)/(r*r);
                    }
                    int k=(j+(stars?MH:0))*MW+(i&(MW-1));
                    var old=orbits[k];
                    float rad=Dist(x,y,size,aspect);
                    if(rad>1.1f||old.b!=0&&rad>Dist(old.r,old.g,old.b,old.a))continue;
                    orbits[k]=new Color(x,y,size*direction,aspect);
                }
        }
        Texture2D Flow(){
            var map=new Texture2D(MW,2*MH,TextureFormat.RGBAHalf,false,true){
                name="ArlesTurn",filterMode=FilterMode.Point,wrapModeU=TextureWrapMode.Repeat,wrapModeV=TextureWrapMode.Clamp};
            map.SetPixels(orbits);map.Apply();
            return map;
        }
        readonly System.Random roll=new System.Random(188809);
        float Rnd(float a,float b)=>a+(float)roll.NextDouble()*(b-a);
        int One(int[] set)=>set[roll.Next(set.Length)];
        readonly float[] tip=new float[256],pile=new float[256];
        ArlesFirmament(int width){
            W=width; pixels=new Color32[width*H];relief=new float[width*H];
        }
        static byte Ink(float n)=>(byte)(n>255?255:n<0?0:n);
        static Color32 Tint(int c,float light=1)=>new Color32(Ink((c>>16)*light),Ink(((c>>8)&255)*light),Ink((c&255)*light),255);
        static int Mix(int a,int b,float t){
            t=Clamp01(t);
            return (Ink((a>>16)*(1-t)+(b>>16)*t)<<16)|(Ink(((a>>8)&255)*(1-t)+((b>>8)&255)*t)<<8)|Ink((a&255)*(1-t)+(b&255)*t);
        }
        // Length and radius are half-extents in texels. The ends of individual
        // bristles vary along a gently arched centreline. Tiles wrap on both axes.
        void Load(float x,float y,float angle,float len,float r,int color,float opacity=1,float bow=0,float body=1){
            float u=Cos(angle),v=Sin(angle);
            float side=r*(1+Abs(bow)),sx=Abs(len*u)+Abs(side*v)+2,sy=Abs(len*v)+Abs(side*u)+2;
            float taper=Rnd(-.15f,.15f),light=Rnd(.91f,1.08f);
            int count=Clamp(CeilToInt(2*r),3,253);
            float density=Rnd(.76f,1.24f)*body,z=Rnd(.8f,1.2f);
            for(int j=0;j<=count+1;j++){
                float w=Abs(j*2f/count-1);
                tip[j]=Rnd(.82f,1.03f)-.19f*w*w*w;
                z=.36f*z+Rnd(.34f,.95f);
                pile[j]=z+(w>.64f?.27f:0);
            }
            Color32 c=Tint(color,light);
            int k0=FloorToInt(x-sx),k1=CeilToInt(x+sx),j0=FloorToInt(y-sy),j1=CeilToInt(y+sy);
            float du=u/len,dv=v/r;
            for(int j=j0;j<=j1;j++){
                if(W>H&&(j<0||j>=H))continue;
                float a=((k0-x)*u+(j-y)*v)/len,b=((j-y)*u-(k0-x)*v)/r;
                int row=(j&(H-1))*W;
                for(int i=k0;i<=k1;i++,a+=du,b-=dv){
                    if(a>1.04f||a< -1.04f)continue;
                    float f=(b+bow*a*a)*(1+a*taper);
                    if(f>=1||f<=-1)continue;
                    float k=(.5f+.5f*f)*count;
                    int lo=(int)k;
                    float t=k-lo;
                    float d=tip[lo]+t*(tip[lo+1]-tip[lo])-Abs(a);
                    if(d<=0)continue;
                    float h=pile[lo]+t*(pile[lo+1]-pile[lo]);
                    float mask=opacity*Min(1,d*13)*Min(1,(1-Abs(f))*10);
                    float tint=.81f+.19f*h-.055f*a;
                    int index=row+(i&(W-1));
                    var prev=pixels[index];
                    pixels[index]=new Color32(Ink(prev.r+mask*(c.r*tint-prev.r)),Ink(prev.g+mask*(c.g*tint-prev.g)),Ink(prev.b+mask*(c.b*tint-prev.b)),stars?Ink(prev.a+mask*(255-prev.a)):(byte)255);
                    float old=relief[index];
                    relief[index]=old+mask*(density*(h-.11f*a+.28f*Min(1,d*4))-.78f*old);
                }
            }
        }
        Texture2D Varnish(string name,bool sky,bool neutral=false){
            for(int y=0;y<H;y++)for(int x=0;x<W;x++){
                int i=y*W+x;
                int l=y*W+((x-1)&(W-1)),r=y*W+((x+1)&(W-1));
                int up=((y+1)&(H-1))*W+x,down=((y-1)&(H-1))*W+x;
                float slope=(relief[l]-relief[r])*.69f+(relief[up]-relief[down])*.87f;
                float edge=relief[i]-(relief[l]+relief[r]+relief[up]+relief[down])*.25f;
                float sheen=Clamp(.75f*slope+.5f*edge,-1,1);
                float spec=Max(0,sheen-.27f);
                Color32 c=pixels[i];
                float value=1+sheen*(sky?.29f:.36f);
                float glint=spec*spec*99*(stars?c.a/255f:1);
                pixels[i]=neutral?new Color32(c.r,c.g,Ink(126+127*sheen),Ink(relief[i]*94)):
                    new Color32(Ink(c.r*value+glint),Ink(c.g*value+glint),Ink(c.b*value+glint*.83f),
                        stars?c.a:Ink(relief[i]*91));
            }
            var t=new Texture2D(W,H,TextureFormat.RGBA32,true,true){
                name=name,wrapModeU=TextureWrapMode.Repeat,wrapModeV=sky?TextureWrapMode.Clamp:TextureWrapMode.Repeat,
                filterMode=FilterMode.Trilinear,anisoLevel=sky?2:8};
            t.SetPixels32(pixels);t.Apply();
            return t;
        }
        Texture2D Plaster(){
            // R varies by brushload, G separates ochre and cool scumbles,
            // B stores raking light and A stores the paint height.
            for(int i=0;i<pixels.Length;i++)pixels[i]=Tint(0x767e00);
            for(int pass=0;pass<3;pass++)for(int j=0;j<(pass==0?1000:pass==1?3900:5400);j++){
                float x=Rnd(0,W),y=Rnd(0,H);
                float tilt=.18f*Sin(.02454f*x+.01227f*y)+.11f*Cos(.03682f*y)+Rnd(-.2f,.2f);
                int c=(roll.Next(22,238)<<16)|(roll.Next(14,235)<<8);
                float s=pass==0?2.6f:pass==1?1:.29f;
                Load(x,y,tilt,Rnd(21,68)*s,Rnd(3,12)*s,c,pass==2?.57f:.95f,Rnd(-.59f,.59f),pass==2?1.19f:1);
            }
            return Varnish("ArlesGround",false,true);
        }
        Texture2D Cobbles(){
            // A dark violet ground shows through the split edges of each curved paver.
            int[] baseBlue={0x172f4c,0x142633,0x332d42,0x254d54,0x2b3142};
            int[] grey={0x607278,0x617e86,0x7593a2,0x736984,0x797694,0x2c5655,0x454b6c,0x946853,0xb58057,0x714d4b,0x556b85};
            int[] lights={0xaf9673,0xb3a598,0x92b2ac,0x69998b,0xb8b59a,0x958685,0x8096a0,0x7c849f,0xbe965a,0x879599};
            for(int i=0;i<pixels.Length;i++)pixels[i]=Tint(0x272834);
            for(int i=0;i<3100;i++)Load(Rnd(0,W),Rnd(0,H),Rnd(-.8f,.8f),Rnd(10,43),Rnd(2,9),One(baseBlue));
            for(int j=0;j<27;j++){
                int n=roll.Next(11,17);
                float spacing=W/(float)n,start=Rnd(0,spacing);
                for(int i=0;i<n;i++){
                    float x=start+i*spacing+Rnd(-5,5);
                    float y=j*H/27f+Rnd(-4,4)+5*Sin(4*PI*x/W+2*PI*j/27);
                    float w=spacing*Rnd(.46f,.6f),arc=Rnd(4,15),a=Rnd(-.23f,.23f);
                    int c=One(grey);
                    Load(x,y,a,w,15,c,1,arc/15);
                    Load(x,y-8,a,w*.97f,6,One(baseBlue),.93f,arc/6);
                    Load(x,y+6,a,w,9,Mix(c,One(lights),.62f),.97f,arc/9,1.3f);
                    for(int k=0;k<5;k++){
                        float s=Rnd(-.62f,.62f);
                        float yy=Rnd(-7,12);
                        int p=roll.Next(7)==0?0xd59549:k==0?One(baseBlue):k>2?One(lights):One(grey);
                        Load(x+s*w,y+yy+Sin(a)*s*w-s*s*arc,a-.51f*s+Rnd(-.18f,.18f),Rnd(7,22),Rnd(1.2f,4.8f),p,.89f,Rnd(.16f,.71f),1.34f);
                    }
                }
            }
            return Varnish("ArlesStone",false);
        }
        // Keep the stable asset GUID used by Undertow. Repainting is explicit so
        // rebuilding another world never rebakes these textures.
        static Texture2D Save(Texture2D fresh){
            string path="Assets/Street/"+fresh.name+".asset";
            var asset=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(!asset){AssetDatabase.CreateAsset(fresh,path);return fresh;}
            EditorUtility.CopySerialized(fresh,asset);
            Object.DestroyImmediate(fresh);
            EditorUtility.SetDirty(asset);
            return asset;
        }
        public static void Set(Walk w,bool redraw=false){
            Texture2D Find(string name)=>AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/"+name+".asset");
            w.arlesNight=Find("ArlesNight");
            w.arlesStars=Find("ArlesStars");
            w.arlesTurn=Find("ArlesTurn");
            if(redraw||!w.arlesNight||!w.arlesStars||!w.arlesTurn){
                var dome=new ArlesFirmament(4096);
                w.arlesNight=Save(dome.Paint());
                w.arlesStars=Save(dome.Starlight());
                w.arlesTurn=Save(dome.Flow());
            }
            w.arlesLight=Find("ArlesLight");
            if(redraw||!w.arlesLight)w.arlesLight=Save(new ArlesFirmament(1024).Aureole());
            w.arlesGround=Find("ArlesGround");
            w.arlesStone=Find("ArlesStone");
            if(redraw||!w.arlesGround)w.arlesGround=Save(new ArlesFirmament(1024).Plaster());
            if(redraw||!w.arlesStone)w.arlesStone=Save(new ArlesFirmament(1024).Cobbles());
        }
    }
}