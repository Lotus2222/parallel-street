using UnityEngine;
using UnityEditor;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        // Perspective depth, looking down from the sodium fixtures and ATM.
        // The unused atlas corners stay clear. Only used by this skin.
        const int sidePx=512;
        static readonly V[] pools={
            new V(-1.77f,5.99f,-4.21f),new V(1.76f,5.01f,9.4f),new V(-1.87f,4.50f,16.5f),
            new V(1.76f,3.43f,31.3f),new V(-3.31f,3.27f,33.64f),new V(-6.777f,3.116f,3.04f)
        };
        public static void BakePools(Transform root,Material skin){
            var depth=new float[8*sidePx*sidePx];
            System.Array.Fill(depth,80f);
            void ShadowMesh(MeshFilter mf){
                if(!mf||!mf.sharedMesh||!mf.TryGetComponent<MeshRenderer>(out var renderer))return;
                Bounds bounds=renderer.bounds;
                if(bounds.min.z>53||bounds.max.z< -19||bounds.min.x>12||bounds.max.x< -12)return;
                var mesh=mf.sharedMesh;
                var points=mesh.vertices;
                var tr=mf.transform.localToWorldMatrix;
                for(int i=0;i<points.Length;i++)points[i]=tr.MultiplyPoint3x4(points[i]);
                var tri=mesh.triangles;
                var tags=mesh.uv;
                var view=new V[points.Length];
                for(int slot=0;slot<pools.Length;slot++){
                    var lamp=pools[slot];
                    if(bounds.SqrDistance(lamp)>180)continue;
                    int offset=(slot/4*4*sidePx+slot%4)*sidePx;
                    for(int j=0;j<view.Length;j++){
                        V p=points[j]-lamp;
                        float rh=1/Max(.05f,-p.y);
                        view[j]=new V((.5f+p.x*.15f*rh)*sidePx,(.5f+p.z*.15f*rh)*sidePx,rh);
                    }
                    for(int i=0;i<tri.Length;i+=3){
                        int ia=tri[i],ib=tri[i+1],ic=tri[i+2];
                        if(points[ia].y>=lamp.y-.075f||points[ib].y>=lamp.y-.075f||points[ic].y>=lamp.y-.075f)continue;
                        int k=RoundToInt(tags[ia].x);
                        if(k==976||Detail(k)||k==GoldLight||k==WhiteLight||k==19||k==3)continue;
                        V a=view[ia],b=view[ib],c=view[ic];
                        V lo=V.Min(a,V.Min(b,c)),hi=V.Max(a,V.Max(b,c));
                        int left=Max(0,FloorToInt(lo.x)),right=Min(sidePx-1,FloorToInt(hi.x));
                        int bottom=Max(0,FloorToInt(lo.y)),top=Min(sidePx-1,FloorToInt(hi.y));
                        if(left>right||top<bottom)continue;
                        b-=a;c-=a;
                        float det=b.x*c.y-b.y*c.x;
                        if(Abs(det)<.0001f)continue;
                        float inv=1/det;
                        for(int y=bottom;y<=top;y++){
                            float dy=y+.5f-a.y;
                            int line=offset+y*sidePx*4;
                            for(int x=left;x<=right;x++){
                                float dx=x+.5f-a.x;
                                float u=(dx*c.y-dy*c.x)*inv,v=(dy*b.x-dx*b.y)*inv;
                                if(u<0||v<0||u+v>1)continue;
                                float h=1/(a.z+b.z*u+c.z*v);
                                depth[line+x]=Min(depth[line+x],h);
                            }
                        }
                    }
                }
            }
            foreach(var mf in root.GetComponentsInChildren<MeshFilter>(true)){
                if(mf.name.StartsWith("PN ")&&!mf.name.Contains("wheat")&&!mf.name.Contains("Farm lanes"))ShadowMesh(mf);
            }
            ShadowMesh(GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>());
            const string path="Assets/Street/PlainPools.asset";
            var map=studyOnly?null:AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(!map)map=new Texture2D(sidePx*4,sidePx*2,TextureFormat.RFloat,false,true){name="PlainPools",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            map.SetPixelData(depth,0);map.Apply(false,false);
            if(!studyOnly){
                if(!AssetDatabase.Contains(map))AssetDatabase.CreateAsset(map,path);
                EditorUtility.SetDirty(map);
            }
            skin.SetTexture("_PNDepth",map);
            if(!studyOnly)EditorUtility.SetDirty(skin);
        }
    }
}