using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    const int ridgeSlot=StreetIndex.Shambhala;
    static void BindRidge(Walk walk){
        walk.ridgeSkin=Surface("Shambhala");
        walk.ridgeAir=Surface("RidgeAir");
        walk.ridgeArt=RidgeArt();
        Surface("Day");Surface("Contact");
    }
    static void BakeRidgeSlot(Walk walk){
        BindRidge(walk);
        int i=ridgeSlot-1;
        var root=walk.BakeRoot(i);
        walk.laneOcclusion[i]=Occlusion(root,ridgeSlot,true);
        walk.courtOcclusion[i]=Occlusion(root,ridgeSlot,false);
        BakeElevations(walk,i);
    }
    static void RidgeBuild(Walk walk){
        int i=ridgeSlot-StreetIndex.FirstExtra;
        if(walk.additions.Length>i){
            var previous=walk.additions[i];
            if(!previous||!previous.name.EndsWith("Shambhala"))throw new InvalidDataException("Slot 28 occupied");
            Object.DestroyImmediate(previous);
        }else if(walk.additions.Length==i)System.Array.Resize(ref walk.additions,i+1);
        else throw new InvalidDataException("Missing preceding worlds");
        occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
        walk.additions[i]=Trio.Districts(i,i+1)[i];
    }
    [MenuItem("Lane/Update Shambhala")]
    public static void ShambhalaMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        if(walk.additions.Length<=ridgeSlot-StreetIndex.FirstExtra)AppendStreets();
        else{
            RidgeBuild(walk);BakeRidgeSlot(walk);
            if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Opening street changed");
            EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
        }
        WindowSurvey();StalkerSurvey();
        Debug.Log("SHAMBHALA MERGED "+ridgeSlot+" triangles "+triangles);
    }
    public static void ShambhalaRelease(){ShambhalaMerge();Package();}
    public static void ShambhalaStudy(){
        var path=System.Environment.GetEnvironmentVariable("RIDGE_STUDY")??"Review/Shambhala";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=GameObject.Find("Walking").GetComponent<Walk>();
            RidgeBuild(walk);BindRidge(walk);
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
            QualitySettings.shadowDistance=66;QualitySettings.shadowCascades=4;
            QualitySettings.shadowCascade4Split=new Vector3(.095f,.258f,.55f);
            QualitySettings.antiAliasing=4;
            walk.RidgeSetup();
            walk.RidgePhotos(path,1280);
            Debug.Log("SHAMBHALA STUDY "+triangles+" triangles");
        }finally{studyOnly=false;}
    }
}
