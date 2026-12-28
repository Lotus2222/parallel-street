using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    static partial class Bharata {
        public static void Build(){
            Material previous=mat;
            mat=studyOnly?new Material(Shader.Find("Lane/Bharata")):Surface("Bharata");
            try{

                Trio.StartKerbs();
                LaneHouses();
                Courts();
                Trio.EndKerbs();
                NorthGate();
                TempleTank();
                Temple();
                Hills();
            }finally{mat=previous;}
        }
    }
    static void BindBharata(Walk walk){
        walk.bharataSkin=Surface("Bharata");
        Surface("Day");Surface("Contact");
    }
    static void BakeBharata(Walk walk){
        BindBharata(walk);
        int slot=StreetIndex.Bharata;
        var root=walk.BakeRoot(slot-1);
        walk.laneOcclusion[slot-1]=Occlusion(root,slot,true);
        walk.courtOcclusion[slot-1]=Occlusion(root,slot,false);
        occluders.Clear();BakeElevations(walk,slot-1);
    }
    [MenuItem("Lane/Update Bharata")]
    public static void BharataMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        int i=StreetIndex.Bharata-StreetIndex.FirstExtra;
        if(walk.additions.Length<i)throw new InvalidDataException("Append the preceding streets first");
        if(walk.additions.Length==i)AppendStreets();
        else{
            var old=walk.additions[i];
            if(!old||!old.name.EndsWith("Bharata"))throw new InvalidDataException("Street slot occupied");
            occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
            walk.additions[i]=Trio.Districts(i,i+1)[i];
            Object.DestroyImmediate(old);
            BakeBharata(walk);
            if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Starting street changed");
            EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Failed to save street");
        }
        Debug.Log("BHARATA MERGED slot="+StreetIndex.Bharata+" triangles="+triangles);
        WindowSurvey();StalkerSurvey();
    }
    public static void BharataRelease(){BharataMerge();Package();}
    public static void BharataStudy(){
        string path=System.Environment.GetEnvironmentVariable("BHARATA_STUDY")??"Review/Bharata";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=GameObject.Find("Walking").GetComponent<Walk>();
            walk.BakeRoot(walk.BakeIndex).SetActive(false);
            int i=StreetIndex.Bharata-StreetIndex.FirstExtra;
            mat=Surface("Summer");triangles=0;occluders.Clear();shaping=false;
            var town=Trio.Districts(i,i+1)[i];
            System.Array.Resize(ref walk.additions,i+1);
            walk.additions[i]=town;
            walk.bharataSkin=town.GetComponentInChildren<MeshRenderer>(true).sharedMaterial;
            Surface("Bharata");Surface("Day");Surface("Contact");
            QualitySettings.antiAliasing=4;
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
            QualitySettings.shadowDistance=66f;QualitySettings.shadowCascades=4;
            QualitySettings.shadowCascade4Split=new Vector3(.095f,.258f,.55f);
            walk.BharataSetup();
            walk.BharataPhotos(path,1280);
            Debug.Log("BHARATA STUDY triangles="+triangles);
        }finally{studyOnly=false;}
    }
}
