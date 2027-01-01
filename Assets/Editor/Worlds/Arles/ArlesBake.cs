using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    static void BindArles(Walk walk){
        ArlesFirmament.Set(walk);
        walk.arlesSkin=Surface("Arles");
        Surface("Day");Surface("Contact");
    }
    static void BakeArles(Walk walk){
        BindArles(walk);
        int slot=StreetIndex.Arles;
        var root=walk.BakeRoot(slot-1);
        walk.laneOcclusion[slot-1]=Occlusion(root,slot,true);
        walk.courtOcclusion[slot-1]=Occlusion(root,slot,false);
        occluders.Clear();BakeElevations(walk,slot-1);
    }
    [MenuItem("Lane/Update Arles")]
    public static void ArlesMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        int i=StreetIndex.Arles-StreetIndex.FirstExtra;
        if(walk.additions.Length<i)throw new InvalidDataException("Append the preceding streets first");
        if(walk.additions.Length==i)AppendStreets();
        else{
            var old=walk.additions[i];
            if(!old||!old.name.EndsWith("Arles"))throw new InvalidDataException("Street slot occupied");
            occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
            walk.additions[i]=Trio.Districts(i,i+1)[i];
            Object.DestroyImmediate(old);
            ArlesFirmament.Set(walk,true);
            BakeArles(walk);
            if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Starting street changed");
            EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Failed to save street");
        }
        Debug.Log("ARLES MERGED slot="+StreetIndex.Arles+" triangles="+triangles);
        WindowSurvey();StalkerSurvey();
    }
    public static void ArlesRelease(){ArlesMerge();Package();}
    public static void ArlesStudy(){
        string path=System.Environment.GetEnvironmentVariable("ARLES_STUDY")??"Review/Arles";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=GameObject.Find("Walking").GetComponent<Walk>();
            walk.BakeRoot(walk.BakeIndex).SetActive(false);
            if(walk.additions.Length>StreetIndex.Arles-StreetIndex.FirstExtra)walk.additions[StreetIndex.Arles-StreetIndex.FirstExtra].SetActive(false);
            int i=StreetIndex.Arles-StreetIndex.FirstExtra;
            mat=Surface("Summer");triangles=0;occluders.Clear();shaping=false;
            var town=Trio.Districts(i,i+1)[i];
            if(walk.additions.Length<=i)System.Array.Resize(ref walk.additions,i+1);
            walk.additions[i]=town;
            ArlesFirmament.Set(walk,true);
            walk.arlesSkin=town.GetComponentInChildren<MeshRenderer>(true).sharedMaterial;
            Surface("Arles");Surface("Day");Surface("Contact");
            QualitySettings.antiAliasing=4;
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
            QualitySettings.shadowDistance=66f;QualitySettings.shadowCascades=4;
            QualitySettings.shadowCascade4Split=new Vector3(.095f,.258f,.55f);
            walk.ArlesSetup();
            walk.ArlesPhotos(path,1440);
            Debug.Log("ARLES STUDY triangles="+triangles);
        }finally{studyOnly=false;}
    }
}