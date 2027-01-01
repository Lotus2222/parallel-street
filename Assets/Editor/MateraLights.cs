using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Matera {
        // One row per fixture, six square faces in +X,-X,+Y,-Y,+Z,-Z order.
        // Rasterize before the skyline is built, using only the actual local
        // architecture. The player reads a single atlas, even in a headless build.
        public static Texture2D shadows;
        const int faceSize=224, atlasWidth=faceSize*6;
        static void BakeLampShadows(){
            int height=faceSize*lamps.Count;
            var depth=new ushort[height*atlasWidth];
            System.Array.Fill(depth,ushort.MaxValue);
            foreach(var filter in parent.GetComponentsInChildren<MeshFilter>(true)){
                var mesh=filter.sharedMesh;
                var bounds=filter.GetComponent<Renderer>().bounds;
                var vertices=mesh.vertices;
                var indices=mesh.triangles;
                var uv=mesh.uv;
                var m=filter.transform.localToWorldMatrix;
                for(int i=0;i<vertices.Length;i++)vertices[i]=m.MultiplyPoint3x4(vertices[i]);
                for(int j=0;j<lamps.Count;j++){
                    V source=lamps[j];
                    if(bounds.SqrDistance(source)>53)continue;
                    for(int k=0;k<indices.Length;k+=3){
                        int i=indices[k];
                        if(uv[i].x==LampGlass||uv[i].x==Flame||uv[i].x==Water)continue;
                        V a=vertices[i]-source,b=vertices[indices[k+1]]-source,c=vertices[indices[k+2]]-source;
                        // The lantern's own cage should not shade its entire wall.
                        if(uv[i].x==Iron&&(a+b+c).sqrMagnitude<1.6f)continue;
                        for(int f=0;f<6;f++){
                            V u=Cube(a,f),v=Cube(b,f),w=Cube(c,f);
                            if((u.z<.24f&&v.z<.24f&&w.z<.24f)||
                               (u.z>7.4f&&v.z>7.4f&&w.z>7.4f)||
                               (u.x>u.z&&v.x>v.z&&w.x>w.z)||(u.x< -u.z&&v.x< -v.z&&w.x< -w.z)||
                               (u.y>u.z&&v.y>v.z&&w.y>w.z)||(u.y< -u.z&&v.y< -v.z&&w.y< -w.z))continue;
                            int offset=faceSize*(j*atlasWidth+f);
                            // Clip straddling triangles before perspective division.
                            if(u.z>v.z)(u,v)=(v,u);
                            if(v.z>w.z)(v,w)=(w,v);
                            if(u.z>v.z)(u,v)=(v,u);
                            if(u.z<.24f){
                                if(v.z<.24f)v=ClipLamp(v,w);
                                else RasterShadow(v,ClipLamp(u,v),ClipLamp(u,w),offset,depth);
                                u=ClipLamp(u,w);
                            }
                            RasterShadow(u,v,w,offset,depth);
                        }
                    }
                }
            }
            shadows=new Texture2D(atlasWidth,height,TextureFormat.R16,false,true){
                filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp
            };
            shadows.SetPixelData(depth,0);shadows.Apply(false,false);
            if(!studyOnly)StoreLight(ref shadows,"Matera - Lantern shadows");
        }
        static V Cube(V p,int f){
            float s=(f&1)==0?1:-1;
            return f<2?new V(p.z,p.y,p.x*s):f<4?new V(p.x,p.z,p.y*s):new V(p.x,p.y,p.z*s);
        }
        static V ClipLamp(V a,V b)=>a+(b-a)*((.24f-a.z)/(b.z-a.z));
        static V LampPixel(V p)=>new V((p.x/p.z+1)*(.5f*faceSize)-.5f,(p.y/p.z+1)*(.5f*faceSize)-.5f,1/p.z);
        static void RasterShadow(V u,V v,V w,int offset,ushort[] depth){
            V a=LampPixel(u),b=LampPixel(v),c=LampPixel(w);
            int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(faceSize-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
            int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(faceSize-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
            b-=a;c-=a;
            float det=b.x*c.y-b.y*c.x;
            if(Abs(det)<1e-5f)return;
            for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                float s=((x-a.x)*c.y-(y-a.y)*c.x)/det;
                float t=(b.x*(y-a.y)-b.y*(x-a.x))/det;
                if(s<0||t<0||s+t>1)continue;
                int pixel=offset+y*atlasWidth+x;
                float z=(65535f/8)/(a.z+b.z*s+c.z*t);
                if(z<depth[pixel])depth[pixel]=(ushort)z;
            }
        }
        // Cache the indirect light from the hundreds of lamps across the
        // Gravina. All roofs, plants, masonry and stair treads sample the
        // same three-dimensional field, even when moving along the parapet.
        public static Texture3D CityLight(){
            const int width=240,height=64,depth=192;
            const float cell=.8f;
            V origin=new V(-96,-30,12);
            var light=new Color32[width*height*depth];
            foreach(var g in halos){
                V lamp=g.centre;
                if(lamp.z<53&&Abs(lamp.x)<14)continue;
                Color32 glass=ColorFor(g.tint);
                bool pearl=glass.g>207;
                float scale=Clamp(g.radius*.48f,.54f,1.4f);
                V point=(lamp-origin)/cell-V.one*.5f;
                int x0=RoundToInt(point.x),y0=RoundToInt(point.y),z0=RoundToInt(point.z);
                for(int z=Max(0,z0-8);z<=Min(z0+8,depth-1);z++)
                for(int y=Max(0,y0-10);y<=Min(y0+6,height-1);y++)
                for(int x=Max(0,x0-8);x<=Min(x0+8,width-1);x++){
                    float dx=x-point.x,dy=y-point.y,dz=z-point.z;
                    float d2=(dx*dx+dy*dy*(dy>0?1.76f:.56f)+dz*dz)*cell*cell/(scale*scale);
                    if(d2>34)continue;
                    // Narrow mounted lamps cast a broad fan downward but only
                    // a little light upward through the metal hoods.
                    float f=Max(0,1-d2/34);
                    float power=225*f*f/(1+.401f*d2);
                    int i=(z*height+y)*width+x;
                    var c=light[i];
                    c.r=(byte)Min(255,c.r+power);
                    c.g=(byte)Min(255,c.g+power*(pearl?.802f:.414f));
                    c.b=(byte)Min(255,c.b+power*(pearl?.479f:.124f));
                    light[i]=c;
                }
            }
            var tex=new Texture3D(width,height,depth,TextureFormat.RGBA32,false){
                filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp
            };
            tex.SetPixelData(light,0);tex.Apply(false,false);
            if(!studyOnly)StoreLight(ref tex,"Matera - Vespers");
            return tex;
        }
    }
}
