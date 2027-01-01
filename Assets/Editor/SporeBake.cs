using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    static void BindSpore(Walk walk){
        var skin=walk.sporeSkin=Surface("Spore");
        walk.sporeLens=Surface("SporeLens");
        Trio.Spore.BindForest(skin);
        skin.SetTexture("_SporeType",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/SporeType.png"));
        foreach(string token in new[]{"Sub","Choir"}){
            string path=cache+"Spore "+token+".mat";
            Material m=studyOnly?null:AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){
                m=new Material(skin){name="Spore "+token};
                if(!studyOnly)AssetDatabase.CreateAsset(m,path);
            }
            m.CopyPropertiesFromMaterial(skin);m.SetFloat("_SporeLayer",token=="Sub"?-1:1);
            if(!studyOnly)EditorUtility.SetDirty(m);
            foreach(var r in walk.terrace.GetComponentsInChildren<MeshRenderer>(true))
                if(r.name.StartsWith("Spore "+token))r.sharedMaterial=m;
        }
        if(!studyOnly)EditorUtility.SetDirty(skin);
        Surface("Day");
    }
    static Walk InstallSpore(){
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        var old=walk.terrace;
        if(!old||(!old.name.Contains("Concrete terraces")&&!old.name.Contains("Spore City")))
            throw new InvalidDataException("Unexpected district "+old);
        int i=old.transform.GetSiblingIndex();
        Object.DestroyImmediate(old);
        occluders.Clear();triangles=0;shaping=false;
        walk.terrace=new GameObject("B   Spore City");
        walk.terrace.transform.SetSiblingIndex(i);
        Trio.Spore.Build(walk.terrace);
        BindSpore(walk);
        return walk;
    }
    public static void SporeStudy(){
        string path=System.Environment.GetEnvironmentVariable("SPORE_STUDY")??"Review/Spore/Study";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=InstallSpore();
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
            QualitySettings.shadowDistance=66;QualitySettings.shadowCascades=4;
            QualitySettings.shadowCascade4Split=new Vector3(.095f,.258f,.55f);QualitySettings.antiAliasing=4;
            walk.SporeStudy(path);
            Debug.Log("SPORE STUDY "+triangles);
        }finally{studyOnly=false;}
    }
    [MenuItem("Lane/Update Spore City")]
    public static void SporeMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=InstallSpore();
        const int i=StreetIndex.Spore-1;
        walk.laneOcclusion[i]=Occlusion(walk.terrace,i+1,true);
        walk.courtOcclusion[i]=Occlusion(walk.terrace,i+1,false);
        BakeElevations(walk,i);
        if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Opening district changed");
        EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene))throw new IOException("Scene save failed");
        WindowSurvey();StalkerSurvey();
        Debug.Log("SPORE MERGED "+triangles);
    }
    public static void SporeRelease(){SporeMerge();Package();}
}