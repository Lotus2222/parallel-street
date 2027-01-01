using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    const int bastionSlot=StreetIndex.Bastion;
    static void BindFort(Walk walk){
        walk.bastionSkin=Surface("Bastion");
        Surface("Day");Surface("Contact");
    }
    static void BakeFortSlot(Walk walk){
        BindFort(walk);
        int i=bastionSlot-1;
        var root=walk.BakeRoot(i);
        walk.laneOcclusion[i]=Occlusion(root,bastionSlot,true);
        walk.courtOcclusion[i]=Occlusion(root,bastionSlot,false);
        BakeElevations(walk,i);
    }
    static void FortBuild(Walk walk){
        int i=bastionSlot-StreetIndex.FirstExtra;
        var previous=walk.additions[i];
        if(!previous||!(previous.name.EndsWith("Salvage City")||previous.name.EndsWith("After rain")))
            throw new InvalidDataException("Slot 17 occupied");
        int order=previous.transform.GetSiblingIndex();
        Object.DestroyImmediate(previous);
        occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
        walk.additions[i]=Trio.Districts(i,i+1)[i];
        walk.additions[i].transform.SetSiblingIndex(order);
    }
    [MenuItem("Lane/Update Bastion")]
    public static void BastionMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        if(walk.additions.Length!=StreetIndex.ExtraCount)throw new InvalidDataException("Missing streets");
        {
            FortBuild(walk);BakeFortSlot(walk);
            if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Opening street changed");
            EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
        }
        WindowSurvey();StalkerSurvey();
        Debug.Log("BASTION MERGED "+bastionSlot+" triangles "+triangles);
    }
    public static void BastionRelease(){BastionMerge();Package();}
    public static void BastionStudy(){
        var path=System.Environment.GetEnvironmentVariable("BASTION_STUDY")??"Review/Bastion";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=GameObject.Find("Walking").GetComponent<Walk>();
            FortBuild(walk);BindFort(walk);
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
            QualitySettings.shadowDistance=66;QualitySettings.shadowCascades=4;
            QualitySettings.shadowCascade4Split=new Vector3(.095f,.258f,.55f);
            QualitySettings.antiAliasing=4;
            walk.FortSetup();
            walk.FortPhotos(path,1280);
            Debug.Log("BASTION STUDY "+triangles+" triangles");
        }finally{studyOnly=false;}
    }
}
