using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    static partial class Expressionism {
        public static void Build(){
            Material previous=mat;
            mat=studyOnly?new Material(Shader.Find("Lane/Expressionism")):Surface("Expressionism");
            try{
                PaintStones(mat);
                Trio.StartKerbs();
                LaneHouses();
                StreetFurniture();
                Trio.EndKerbs();
                SouthGate();
                MarketSquare();
                DistantHills();
            }finally{mat=previous;}
        }
    }
    static void BindExpressionism(Walk walk){
        walk.woodcutSkin=Surface("Expressionism");
        Surface("Day");Surface("Contact");
    }
    static void BakeExpressionism(Walk walk){
        BindExpressionism(walk);
        int slot=StreetIndex.Expressionism;
        var root=walk.BakeRoot(slot-1);
        walk.laneOcclusion[slot-1]=Occlusion(root,slot,true);
        walk.courtOcclusion[slot-1]=Occlusion(root,slot,false);
        occluders.Clear();BakeElevations(walk,slot-1);
    }
    [MenuItem("Lane/Update German Expressionism")]
    public static void ExpressionismMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        int i=StreetIndex.Expressionism-StreetIndex.FirstExtra;
        if(walk.additions.Length<i)throw new InvalidDataException("Append the preceding streets first");
        if(walk.additions.Length==i)AppendStreets();
        else{
            var old=walk.additions[i];
            if(!old||!old.name.EndsWith("German Expressionism"))throw new InvalidDataException("Street slot occupied");
            occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
            walk.additions[i]=Trio.Districts(i,i+1)[i];
            Object.DestroyImmediate(old);
            BakeExpressionism(walk);
            if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Starting street changed");
            EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Failed to save street");
        }
        Debug.Log("EXPRESSIONISM MERGED slot="+StreetIndex.Expressionism+" triangles="+triangles);
        WindowSurvey();StalkerSurvey();
    }
    public static void ExpressionismRelease(){ExpressionismMerge();Package();}
    public static void ExpressionismStudy(){
        string path=System.Environment.GetEnvironmentVariable("EXPRESSIONISM_STUDY")??"Review/Expressionism";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=GameObject.Find("Walking").GetComponent<Walk>();
            walk.BakeRoot(walk.BakeIndex).SetActive(false);
            int i=StreetIndex.Expressionism-StreetIndex.FirstExtra;
            mat=Surface("Summer");triangles=0;occluders.Clear();shaping=false;
            var town=Trio.Districts(i,i+1)[i];
            System.Array.Resize(ref walk.additions,i+1);
            walk.additions[i]=town;
            walk.woodcutSkin=town.GetComponentInChildren<MeshRenderer>(true).sharedMaterial;
            Surface("Expressionism");Surface("Day");Surface("Contact");
            QualitySettings.antiAliasing=4;
            walk.Survey(StreetIndex.Expressionism-1);
            walk.ExpressionPhotos(path,1280);
            Debug.Log("EXPRESSIONISM STUDY triangles="+triangles);
        }finally{studyOnly=false;}
    }
}
