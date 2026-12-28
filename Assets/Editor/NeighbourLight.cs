using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    // Store only static occluders. Same locations in parallel worlds have
    // entirely separate sky visibility, right down to balcony overhangs.
    struct Blocker {public V low,high;public byte density;}
    static readonly Dictionary<Transform,List<Blocker>> occluders=new Dictionary<Transform,List<Blocker>>();
    static V SizeOf(V v)=>new V(Abs(v.x),Abs(v.y),Abs(v.z));
    static void Mass(V p,V x,V y,V z,int kind){
        if(kind==1||kind==48||kind==49||kind==65||kind==96||kind==150||kind==180||kind==149||kind==181||kind==182)return;
        V e=SizeOf(local.MultiplyVector(x))+SizeOf(local.MultiplyVector(y))+SizeOf(local.MultiplyVector(z));
        if(e.x>42||e.z>49||p.z>182+e.z||Abs(p.x)>69+e.x||p.z< -17-e.z)return;
        bool plant=kind==5||kind==151||kind==102;
        var root=group.root;
        if(!occluders.TryGetValue(root,out var data))occluders.Add(root,data=new List<Blocker>());
        data.Add(new Blocker{low=p-e,high=p+e,density=(byte)(plant?103:IsPane(kind)?154:238)});
    }
    const string lightDir="Assets/Street/Light/";
    static void StoreLight<T>(ref T asset,string title) where T:Texture{
        string path=lightDir+title+".asset";
        var old=AssetDatabase.LoadAssetAtPath<T>(path);
        asset.name=title;
        if(!old)AssetDatabase.CreateAsset(asset,path);
        else{EditorUtility.CopySerialized(asset,old);Object.DestroyImmediate(asset);asset=old;}
    }
    static Texture3D Occlusion(GameObject root,int id,bool close){
        int w=close?80:128,h=close?72:64,d=close?352:128;
        float scale=close?5:1;
        V origin=close?new V(-8,-1,-16):new V(-64,-24,48);
        var voxels=new byte[w*h*d];
        void Raster(Transform t){
            if(!occluders.TryGetValue(t,out var list))return;
            foreach(var ob in list){
                V a=(ob.low-origin)*scale,b=(ob.high-origin)*scale;
                if(a.x>w||b.x<0||a.z>d||b.z<0)continue;
                int i0=Max(0,FloorToInt(a.x)),i1=Min(w,CeilToInt(b.x));
                int z0=Max(0,FloorToInt(a.z)),z1=Min(d,CeilToInt(b.z));
                for(int z=z0;z<z1;z++){
                    float slope=close?(.072f*(z+.5f+origin.z*scale)):0;
                    float lo=a.y+slope,hi=b.y+slope;
                    int y0=Max(0,FloorToInt(lo)),y1=Min(h,CeilToInt(hi));
                    float depth=Min(b.z-z,1f)-Max(0,a.z-z);
                    for(int y=y0;y<y1;y++){
                        int offset=(z*h+y)*w;
                        float density=ob.density*depth*(Min(1,hi-y)-Max(0,lo-y));
                        for(int x=i0;x<i1;x++){
                            int k=offset+x;
                            float f=density*(Min(1,b.x-x)-Max(0,a.x-x));
                            if(voxels[k]<f)voxels[k]=(byte)f;
                        }
                    }
                }
            }
        }
        Raster(root.transform);
        if(close)Raster(GameObject.Find("01   Slope").transform);
        var tex=new Texture3D(w,h,d,TextureFormat.R8,true){filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp};
        tex.SetPixelData(voxels,0);tex.Apply(true,false);
        StoreLight(ref tex,(close?"Lane ":"Court ")+id);
        return tex;
    }
    static void BakeStreet(Walk walk){
        if(!AssetDatabase.IsValidFolder("Assets/Street/Light"))AssetDatabase.CreateFolder("Assets/Street","Light");
        walk.grain=Aggregate();
        int count=walk.BakeCount;
        walk.laneOcclusion=new Texture3D[count];
        walk.courtOcclusion=new Texture3D[count];
        walk.streetGlass=new Texture2D[count];
        for(int j=0;j<count;j++){
            GameObject root=walk.BakeRoot(j);
            walk.laneOcclusion[j]=Occlusion(root,j+1,true);
            walk.courtOcclusion[j]=Occlusion(root,j+1,false);
        }
        occluders.Clear();
        BakeElevations(walk);
    }
    // Parallax-correct the view of the opposite frontage in the windows.
    // Capture once at build time instead of adding a camera on every frame.
    static void BakeElevations(Walk walk,int only=-1){
        const int width=1024,height=512;
        var previous=RenderTexture.active;
        var cam=new GameObject("Facade survey").AddComponent<Camera>();
        cam.enabled=false;cam.orthographic=true;cam.orthographicSize=10.5f;
        cam.aspect=72f/21f;
        cam.nearClipPlane=.15f;cam.farClipPlane=47;cam.allowHDR=false;
        cam.clearFlags=CameraClearFlags.SolidColor;
        var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
        cam.targetTexture=rt;
        int active=walk.BakeIndex;
        try{
            Shader.SetGlobalFloat("_Survey",1);
            for(int j=0;j<walk.streetGlass.Length;j++){
                if(only>=0&&j!=only)continue;
                walk.Survey(j);
                cam.backgroundColor=walk.BakeHorizon;
                var texture=new Texture2D(width,2*height,TextureFormat.RGB24,true){
                    filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp,anisoLevel=2};
                for(int s=0;s<2;s++){
                    cam.transform.position=new V(0,3.5f,19);
                    cam.transform.rotation=Quaternion.LookRotation(s==0?V.left:V.right);
                    cam.Render();
                    RenderTexture.active=rt;
                    texture.ReadPixels(new Rect(0,0,width,height),0,s*height,false);
                }
                texture.Apply(true,false);
                // Opaque facades need no alpha. Keep mipmaps for metal highlights.
                EditorUtility.CompressTexture(texture,TextureFormat.DXT1,TextureCompressionQuality.Normal);
                texture.Apply(false,false);
                StoreLight(ref texture,"Opposite "+(j+1));
                walk.streetGlass[j]=texture;
            }
        }finally{
            Shader.SetGlobalFloat("_Survey",0);
            walk.Survey(active);
            RenderTexture.active=previous;
            cam.targetTexture=null;
            RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(cam.gameObject);
        }
        EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
    }
    [MenuItem("Lane/Refresh facade reflections")]
    public static void Elevations(){
        var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenePath);
        BakeElevations(GameObject.Find("Walking").GetComponent<Walk>());
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
    }
}