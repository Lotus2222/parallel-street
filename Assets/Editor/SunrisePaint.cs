using UnityEngine;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Sunrise {
        // Four channels of tileable oil paint. Each dab has a pressure profile,
        // independent tint, split hairs and a small ridge at its trailing edge.
        static Texture2D Paint(){
            const int size=1024;
            var state=Random.state;
            Random.InitState(1872);
            var pixels=new Color32[size*size];
            for(int j=0;j<pixels.Length;j++)pixels[j]=new Color32(119,127,127,123);
            void Layer(int count,float length,float width,bool fine){
                for(int j=0;j<count;j++){
                    int ox=Random.Range(0,size),oy=Random.Range(0,size);
                    float l=length*R(.53f,1.41f),w=width*R(.48f,1.37f),skew=R(-.42f,.42f),curve=R(-.34f,.34f);
                    float pressure=R(.52f,.97f),c=R(3,251),tint=R(12,242);
                    var hairs=new float[64];
                    for(int i=0;i<hairs.Length;i++)hairs[i]=R();
                    for(int x=-(int)l;x<l;x++){
                        float u=x/l;
                        float y0=w*(skew*u+curve*(1-u*u)),half=w*(1-.45f*u*u);
                        for(int y=FloorToInt(y0-half);y<=y0+half;y++){
                            float v=(y-y0)/half;
                            float bristle=hairs[Clamp((int)(24+21*v),0,63)];
                            float rim=1-u*u*.78f-v*v*.53f+bristle*.26f;
                            if(rim<.32f)continue;
                            float a=pressure*Clamp01((rim-.32f)*6f);
                            int index=((y+oy)&1023)*size+((x+ox)&1023);
                            Color32 p=pixels[index];
                            if(fine)p.g=(byte)Lerp(p.g,c,a);
                            else{
                                p.r=(byte)Lerp(p.r,c,a);
                                p.b=(byte)Lerp(p.b,tint,a);
                            }
                            float ridge=Clamp01(.42f+.36f*bristle+(v<-.63f?.33f:0)-(v>.45f?.27f:0)+R(-.15f,.15f));
                            p.a=(byte)Lerp(p.a,255*ridge,a*(fine?.57f:.92f));
                            pixels[index]=p;
                        }
                    }
                }
            }
            Layer(780,61,19,false);Layer(4160,23,7,true);
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,true,true){
                name="Port pigments",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=4};
            tex.SetPixels32(pixels);tex.Apply(true,false);
            if(!studyOnly)StoreLight(ref tex,"Port pigments");
            Random.state=state;return tex;
        }
    }
}
