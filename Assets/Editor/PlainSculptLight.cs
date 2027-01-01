using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        // Before Finish(false), bake only the three cast figures. All surfaces
        // in this mesh, including their plinth, may interrupt the light.
        static void ShadeEffigies(){
            if(pts.Count==0)return;
            V key=group.InverseTransformDirection(new V(-.5f,-.6f,-.82f).normalized);
            new EffigyLight().Bake(key);
        }

        sealed class EffigyLight {
            // One reused orthographic depth image, about 4 cm per sample.
            // Depth stays in metres; larger values are closer to the source.
            const int size=1280;
            readonly float[] depth=new float[size*size];
            readonly V[] image=new V[pts.Count];
            readonly float[] ao=new float[pts.Count],weight=new float[pts.Count],
                shadow=new float[pts.Count];
            float pitch;

            public void Bake(V key){
                const int directions=24;
                // Equal-area points on the sphere. Hemisphere and cosine
                // weighting are evaluated per surface normal below.
                for(int j=0;j<directions;j++){
                    float y=1-(2f*j+1)/directions;
                    float r=Sqrt(1-y*y),phi=(j+.5f)*2.39996323f;
                    Expose(new V(r*Cos(phi),y,r*Sin(phi)),false);
                }
                // A small bank of lamps rather than one sharp shadow edge.
                V u=V.Cross(Y,key).normalized,v=V.Cross(key,u);
                const int lights=7;
                Expose(key,true);
                for(int i=0;i<lights-1;i++){
                    float t=2*PI*i/(lights-1);
                    Expose((key+u*(.128f*Cos(t))+v*(.086f*Sin(t))).normalized,true);
                }
                for(int i=0;i<image.Length;i++){
                    if(ids[i].x!=Icon)continue;
                    float cavity=ao[i]/Max(.001f,weight[i]);
                    float blocked=shadow[i]/lights;
                    ao[i]=Clamp01(1-.36f*cavity-.26f*blocked);
                }
                // Suppress isolated dots on low-tessellation folds without
                // washing the contact out of the nostrils and eyelids.
                System.Array.Clear(shadow,0,shadow.Length);
                System.Array.Clear(weight,0,weight.Length);
                for(int i=0;i<idx.Count;i+=3){
                    int a=idx[i],b=idx[i+1],c=idx[i+2];
                    Neighbours(a,b);Neighbours(b,c);Neighbours(c,a);
                }
                for(int i=0;i<image.Length;i++){
                    Vector2 tag=ids[i];
                    if(tag.x!=Icon)continue;
                    tag.y=(ao[i]*5+shadow[i])/(5+weight[i]);
                    ids[i]=tag;
                }
            }
            void Neighbours(int a,int b){
                if(ids[a].x!=Icon||ids[b].x!=Icon)return;
                float s=V.Dot(normals[a],normals[b]);
                if(s<.55f)return;
                float w=.5f*s/(1+6*(pts[a]-pts[b]).sqrMagnitude);
                shadow[a]+=w*ao[b];weight[a]+=w;
                shadow[b]+=w*ao[a];weight[b]+=w;
            }

            void Expose(V source,bool key){
                V u=V.Cross(Y,source).normalized,v=V.Cross(source,u);
                float minX=float.PositiveInfinity,minY=minX,maxX=-minX,maxY=-minX;
                for(int i=0;i<image.Length;i++){
                    V p=pts[i];
                    float x=V.Dot(p,u),y=V.Dot(p,v);
                    image[i]=new V(x,y,V.Dot(p,source));
                    if(x<minX)minX=x;if(x>maxX)maxX=x;
                    if(y<minY)minY=y;if(y>maxY)maxY=y;
                }
                // Two texels of guard band guarantee that the four depth
                // comparisons are in bounds, even on the outermost vertices.
                float scale=(size-5)/Max(.01f,Max(maxX-minX,maxY-minY));
                pitch=1/scale;
                for(int i=0;i<image.Length;i++){
                    image[i].x=2+(image[i].x-minX)*scale;
                    image[i].y=2+(image[i].y-minY)*scale;
                }
                for(int i=0;i<depth.Length;i++)depth[i]=float.NegativeInfinity;
                for(int i=0;i<idx.Count;i+=3)
                    Raster(image[idx[i]],image[idx[i+1]],image[idx[i+2]]);

                for(int i=0;i<image.Length;i++){
                    if(ids[i].x!=Icon)continue;
                    V n=normals[i];
                    float facing=V.Dot(n,source);
                    if(facing<.065f)continue;
                    V q=image[i];
                    int x=(int)q.x,y=(int)q.y,index=x+size*y;
                    float tx=q.x-x,ty=q.y-y;
                    // Compare to the local tangent plane at each texel, not
                    // a flat depth threshold. This avoids grazing-angle acne.
                    float dx=V.Dot(n,u)*pitch,dy=V.Dot(n,v)*pitch;
                    float off=-(tx*dx+ty*dy);
                    float bl=Stop(depth[index]-q.z,facing,off,key);
                    float br=Stop(depth[index+1]-q.z,facing,off+dx,key);
                    float tl=Stop(depth[index+size]-q.z,facing,off+dy,key);
                    float tr=Stop(depth[index+size+1]-q.z,facing,off+dx+dy,key);
                    float cover=(bl+(br-bl)*tx)*(1-ty)+(tl+(tr-tl)*tx)*ty;
                    if(key)shadow[i]+=cover*Min(1,(facing-.065f)*2.07f);
                    else{
                        ao[i]+=cover*facing;
                        weight[i]+=facing;
                    }
                }
            }
            static float Stop(float gap,float facing,float correction,bool key){
                if(gap<=0)return 0;
                float d=Clamp01((gap*facing+correction-.014f)*21f);
                float shade=d*d*(3-2*d);
                // Other statues reduce ambient light less than a nearby cuff,
                // but still cast full shadows across the direct uplighting.
                return key?shade:shade*(.28f+.72f/(1+.082f*gap*gap));
            }

            // Increment barycentric weights and depth across each scanline.
            // Keep both windings because some robe borders are open sheets.
            void Raster(V a,V b,V c){
                float bx=b.x-a.x,by=b.y-a.y,cx=c.x-a.x,cy=c.y-a.y;
                float area=bx*cy-by*cx;
                if(area>-.0001f&&area<.0001f)return;
                int left=CeilToInt(Min(a.x,Min(b.x,c.x)));
                int right=(int)Max(a.x,Max(b.x,c.x));
                int low=CeilToInt(Min(a.y,Min(b.y,c.y)));
                int high=(int)Max(a.y,Max(b.y,c.y));
                float inv=1/area,db=cy*inv,dc=-by*inv;
                float zb=b.z-a.z,zc=c.z-a.z,dz=zb*db+zc*dc;
                float sx=left-a.x;
                for(int y=low;y<=high;y++){
                    float sy=y-a.y;
                    float t=(sx*cy-sy*cx)*inv,s=(sy*bx-sx*by)*inv;
                    float z=a.z+t*zb+s*zc;
                    int pixel=y*size+left;
                    for(int x=left;x<=right;x++,pixel++,t+=db,s+=dc,z+=dz){
                        if(t>=-.00001f&&s>=-.00001f&&s+t<=1.00001f&&z>depth[pixel])
                            depth[pixel]=z;
                    }
                }
            }
        }
    }
}
