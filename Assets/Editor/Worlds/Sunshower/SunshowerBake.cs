using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static void BindSunshower(Walk walk){
        walk.showerSkin=Surface("Sunshower");
        walk.showerAir=Surface("SunshowerAir");
        walk.showerLeaves=FoliageAtlas();
        Surface("Day");Surface("Contact");
    }
    static void BakeShowerLight(Walk walk){
        int before=walk.BakeIndex;
        walk.Survey(StreetIndex.Sunshower-1);
        try{RecordSun(walk);}
        finally{walk.Survey(before);}
    }
    static void BakeShowerSlot(Walk walk){
        BindSunshower(walk);
        int index=StreetIndex.Sunshower-1;
        var root=walk.BakeRoot(index);
        walk.laneOcclusion[index]=Occlusion(root,index+1,true);
        walk.courtOcclusion[index]=Occlusion(root,index+1,false);
        BakeShowerLight(walk);
        BakeElevations(walk,index);
    }
    [MenuItem("Lane/Update Sunshower")]
    public static void SunshowerMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        int index=StreetIndex.Sunshower-StreetIndex.FirstExtra;
        if(walk.additions.Length<=index){
            AppendStreets();
        }else{
            var old=walk.additions[index];
            if(!old||!old.name.EndsWith("Sunshower"))throw new InvalidDataException("Sunshower slot occupied");
            occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
            var root=Trio.Districts(index,index+1)[index];
            walk.additions[index]=root;
            Object.DestroyImmediate(old);
            BakeShowerSlot(walk);
            if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Starting world changed");
            EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Scene save failed");
        }
        WindowSurvey();
        StalkerSurvey();
        Debug.Log("SUNSHOWER MERGED "+StreetIndex.Sunshower+" triangles "+triangles);
    }
    public static void SunshowerRelease(){SunshowerMerge();Package();}
    static void RecordSun(Walk walk){
        // One orthographic depth capture from the real directional light. This
        // also covers the trees beyond the camera's cascaded shadow distance.
        var cam=new GameObject("Sunshower visibility").AddComponent<Camera>();
        cam.enabled=false;cam.orthographic=true;cam.orthographicSize=39;cam.aspect=1;
        cam.transform.rotation=Walk.SunAngle(StreetIndex.Sunshower);
        cam.transform.position=new V(0,6,19)-cam.transform.forward*91;
        cam.nearClipPlane=1;cam.farClipPlane=181;cam.allowHDR=false;cam.allowMSAA=false;
        cam.cullingMask=~((1<<28)|(1<<29));
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.white;
        var proj=Matrix4x4.identity;
        V[] axes={cam.transform.right/78,cam.transform.up/78,cam.transform.forward/180};
        for(int j=0;j<3;j++){
            V a=axes[j];
            proj.SetRow(j,new Vector4(a.x,a.y,a.z,(j<2?.5f:0)-V.Dot(a,cam.transform.position)));
        }
        walk.showerProject=proj;
        walk.LightSunshower();
        const int size=2048;
        var previous=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(size,size,24,RenderTextureFormat.RFloat,RenderTextureReadWrite.Linear);
        var shader=Shader.Find("Hidden/SunshowerDepth");
        try{
            cam.targetTexture=rt;
            cam.RenderWithShader(shader,"");
            if(!shader||ShaderUtil.ShaderHasError(shader))throw new System.Exception("Bad sun projection");
            RenderTexture.active=rt;
            var tex=new Texture2D(size,size,TextureFormat.RFloat,false,true){
                filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            tex.ReadPixels(new Rect(0,0,size,size),0,0);tex.Apply(false,false);
            if(!studyOnly)StoreLight(ref tex,"Sunshower depth");
            walk.showerDepth=tex;
            walk.LightSunshower();
        }finally{
            RenderTexture.active=previous;
            cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(cam.gameObject);
        }
    }
    static GameObject ShowerRoot(){
        int index=StreetIndex.Sunshower-StreetIndex.FirstExtra;
        var root=Trio.Districts(index,index+1)[index];
        root.SetActive(true);
        return root;
    }
    public static void SunshowerStudy(){
        var path=System.Environment.GetEnvironmentVariable("SHOWER_STUDY")??"Review/Sunshower";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=GameObject.Find("Walking").GetComponent<Walk>();
            walk.BakeRoot(walk.BakeIndex).SetActive(false);
            mat=Surface("Summer");triangles=0;shaping=false;occluders.Clear();
            var root=ShowerRoot();
            System.Array.Resize(ref walk.additions,StreetIndex.Sunshower-StreetIndex.FirstExtra+1);
            walk.additions[walk.additions.Length-1]=root;
            BindSunshower(walk);
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
            QualitySettings.shadowDistance=66;QualitySettings.shadowCascades=4;
            QualitySettings.shadowCascade4Split=new V(.095f,.258f,.55f);
            QualitySettings.antiAliasing=4;
            walk.ShowerSetup();
            RecordSun(walk);
            walk.ShowerPhotos(path,1280);
            foreach(string s in new[]{"Sunshower","SunshowerRain","SunshowerAir","Day","Contact"})Surface(s);
            Debug.Log("SUNSHOWER STUDY "+triangles+" triangles");
        }finally{studyOnly=false;}
    }
}
