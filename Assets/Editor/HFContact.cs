using UnityEditor;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    // Capture the underside of small objects separately from the half-metre
    // neighbourhood lighting. At the table each texel spans about 20 mm.
    static Texture2D FootprintHF(GameObject district){
        if(!AssetDatabase.IsValidFolder("Assets/Street/Light"))AssetDatabase.CreateFolder("Assets/Street","Light");
        const int w=1024,h=4096;
        const float scale=w/20f;
        var field=new byte[w*h];
        foreach(var mesh in district.GetComponentsInChildren<MeshFilter>(true)){
            string name=mesh.name;
            if(!name.StartsWith("HF   ")||name.Contains("block")||name.Contains("Roofscape")||
               name.Contains("Asphalt")||name.Contains("Rain channel")||name.Contains("Uphill"))continue;
            var model=mesh.sharedMesh;
            var v=model.vertices;
            var index=model.triangles;
            var mat=mesh.transform.localToWorldMatrix;
            for(int i=0;i<v.Length;i++){
                V p=mat.MultiplyPoint3x4(v[i]);
                float y=p.y+.072f*Min(p.z,52f);
                if(p.z>61.9f)y-=.108f;
                v[i]=new V((p.x+10)*scale,y,(p.z+15)*scale);
            }
            for(int i=0;i<index.Length;i+=3){
                V a=v[index[i]],b=v[index[i+1]],c=v[index[i+2]];
                V lo=V.Min(a,V.Min(b,c)),hi=V.Max(a,V.Max(b,c));
                if(lo.y>1.48f||hi.y<-.052f||hi.x<0||hi.z<0||lo.x>w||lo.z>h)continue;
                int x0=Max(0,FloorToInt(lo.x)),x1=Min(w-1,CeilToInt(hi.x));
                int z0=Max(0,FloorToInt(lo.z)),z1=Min(h-1,CeilToInt(hi.z));
                V u=b-a,t=c-a;
                float det=u.x*t.z-t.x*u.z;
                if(Abs(det)<.0001f)continue;
                for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++){
                    float dx=x+.5f-a.x,dz=z+.5f-a.z;
                    float m=(dx*t.z-dz*t.x)/det,n=(dz*u.x-dx*u.z)/det;
                    if(m<-.008f||n<-.008f||m+n>1.008f)continue;
                    float above=Max(0,a.y+u.y*m+t.y*n);
                    int ix=z*w+x;
                    float density=249/(1+above*2.58f);
                    if(field[ix]<density)field[ix]=(byte)density;
                }
            }
        }
        var buffer=new byte[w*h];
        var result=new byte[w*h];
        void Blur(int radius){
            int samples=radius*2+1;
            for(int y=0;y<h;y++){
                int sum=0,ix=y*w;
                for(int x=-radius;x<w;x++){
                    sum+=field[ix+Min(w-1,x+radius)];
                    if(x-radius>0)sum-=field[ix+x-radius-1];
                    if(x>=0)buffer[ix+x]=(byte)(sum/samples);
                }
            }
            for(int x=0;x<w;x++){
                int sum=0;
                for(int y=-radius;y<h;y++){
                    sum+=buffer[x+w*Min(h-1,y+radius)];
                    if(y-radius>0)sum-=buffer[x+w*(y-radius-1)];
                    if(y>=0)field[x+w*y]=(byte)(sum/samples);
                }
            }
        }
        void Accumulate(float strength){
            for(int i=0;i<result.Length;i++)result[i]=(byte)Min(255,result[i]+strength*field[i]);
        }
        Blur(1);Accumulate(.49f);
        Blur(3);Blur(2);Accumulate(.56f);
        Blur(9);Blur(6);Accumulate(.66f);
        var tex=new Texture2D(w,h,TextureFormat.R8,true,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
        tex.SetPixelData(result,0);tex.Apply(true,false);StoreLight(ref tex,"Haifeng object contact");
        return tex;
    }
}
