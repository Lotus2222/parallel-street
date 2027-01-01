using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    const int narSlot=StreetIndex.Pomegranate;
    static void BindNar(Walk walk){
        walk.narSkin=Surface("Pomegranate");
        walk.narArt=NarArt();
        Surface("Day");Surface("Contact");
    }
    static void BakeNarSlot(Walk walk){
        BindNar(walk);
        int i=narSlot-1;
        var root=walk.BakeRoot(i);
        walk.laneOcclusion[i]=Occlusion(root,narSlot,true);
        walk.courtOcclusion[i]=Occlusion(root,narSlot,false);
        BakeElevations(walk,i);
    }
    static void NarBuild(Walk walk){
        int i=narSlot-StreetIndex.FirstExtra;
        var previous=walk.additions[i];
        if(!previous||!(previous.name.EndsWith("Pomegranate")||previous.name.EndsWith("The deep end")))
            throw new InvalidDataException("Slot 14 occupied");
        int order=previous.transform.GetSiblingIndex();
        Object.DestroyImmediate(previous);
        occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
        walk.additions[i]=Trio.Districts(i,i+1)[i];
        walk.additions[i].transform.SetSiblingIndex(order);
    }
    [MenuItem("Lane/Update Pomegranate")]
    public static void PomegranateMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        if(walk.additions.Length!=StreetIndex.ExtraCount)throw new InvalidDataException("Missing streets");
        {
            NarBuild(walk);BakeNarSlot(walk);
            if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Opening street changed");
            EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
        }
        WindowSurvey();StalkerSurvey();
        Debug.Log("POMEGRANATE MERGED "+narSlot+" triangles "+triangles);
    }
    public static void PomegranateRelease(){PomegranateMerge();Package();}
    public static void PomegranateStudy(){
        var path=System.Environment.GetEnvironmentVariable("NAR_STUDY")??"Review/Pomegranate";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=GameObject.Find("Walking").GetComponent<Walk>();
            NarBuild(walk);BindNar(walk);
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
            QualitySettings.shadowDistance=66;QualitySettings.shadowCascades=4;
            QualitySettings.shadowCascade4Split=new Vector3(.095f,.258f,.55f);
            QualitySettings.antiAliasing=4;
            walk.NarSetup();
            walk.NarPhotos(path,1280);
            Debug.Log("POMEGRANATE STUDY "+triangles+" triangles");
        }finally{studyOnly=false;}
    }
}
