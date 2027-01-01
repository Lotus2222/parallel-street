using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    // Selective rebuild. Keep every other root and its authored bindings intact.
    static void Refit(Walk walk,int slot,System.Action<Transform> create){
        occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
        var old=walk.BakeRoot(slot-1);
        var root=new GameObject(old.name);
        int order=old.transform.GetSiblingIndex();
        create(root.transform);
        root.SetActive(old.activeSelf);
        root.transform.SetSiblingIndex(order);
        if(slot==5)walk.patio=root;
        else if(slot==8)walk.aero=root;
        else if(slot==7)walk.orbit=root;
        else if(slot==12)walk.bauhaus=root;
        else throw new InvalidDataException("unexpected street");
        Object.DestroyImmediate(old);
        walk.laneOcclusion[slot-1]=Occlusion(root,slot,true);
        walk.courtOcclusion[slot-1]=Occlusion(root,slot,false);
        occluders.Clear();
        BakeElevations(walk,slot-1);
        Debug.Log($"REFIT {slot} faces={triangles}");
    }
    static void SaveRefit(Walk walk){
        if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Start changed");
        EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(walk.gameObject.scene))throw new IOException("Scene save failed");
    }
    public static void RebuildAvenues(){
        GorgeMerge();
        Prospects();
    }
    public static void Prospects(){
        EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        Refit(walk,7,OrbitLane);
        Refit(walk,12,Trio.Werk);
        SaveRefit(walk);
        foreach(int slot in new[]{7,12})new SkinAudit().Check(walk,slot);
        WindowSurvey();
        StalkerSurvey();
        Package();
    }
    public static void CabinetAndStone(){
        GorgeMerge();
        EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        Refit(walk,8,Aero.Create);
        SaveRefit(walk);
        SurveyJoins();
        Package();
    }
}
