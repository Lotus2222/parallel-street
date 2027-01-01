using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    const int plainIndex=StreetIndex.Plain-1;
    static void BindPlain(Walk walk){
        walk.plainSkin=Surface("Plain");
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/PlainType.png");
        if(!tex)throw new InvalidDataException("Missing Plain sign lettering");
        walk.plainSkin.SetTexture("_PlainType",tex);
        EditorUtility.SetDirty(walk.plainSkin);
        Surface("Day");Surface("Contact");
    }
    static void ReplacePlain(Walk walk){
        var previous=walk.additions[0];
        if(walk.additions.Length!=StreetIndex.ExtraCount||!previous||
           (previous.name!="M   Summer break"&&previous.name!="M   Night on the Plain"))
            throw new InvalidDataException("Unexpected district in slot 13");
        int order=previous.transform.GetSiblingIndex();
        Object.DestroyImmediate(previous);
        occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
        BindPlain(walk);
        walk.additions[0]=Trio.Districts(0,1)[0];
        walk.additions[0].transform.SetSiblingIndex(order);
    }
    [MenuItem("Lane/Update Night on the Plain")]
    public static void PlainMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        ReplacePlain(walk);
        var root=walk.BakeRoot(plainIndex);
        walk.laneOcclusion[plainIndex]=Occlusion(root,StreetIndex.Plain,true);
        walk.courtOcclusion[plainIndex]=Occlusion(root,StreetIndex.Plain,false);
        BakeElevations(walk,plainIndex);
        if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Opening street changed");
        EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
        WindowSurvey();StalkerSurvey();
        Debug.Log("PLAIN MERGED slot 13 triangles "+triangles);
    }
    public static void PlainRelease(){PlainMerge();Package();}
    public static void PlainStudy(){
        var path=System.Environment.GetEnvironmentVariable("PLAIN_STUDY")??"Review/Plain130";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=GameObject.Find("Walking").GetComponent<Walk>();
            ReplacePlain(walk);
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.High;
            QualitySettings.shadowDistance=62;QualitySettings.shadowCascades=4;
            QualitySettings.antiAliasing=4;
            walk.PlainSetup();
            walk.PlainPhotos(path,1280);
            Debug.Log("PLAIN STUDY "+triangles+" triangles");
        }finally{studyOnly=false;}
    }
}