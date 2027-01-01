using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    const int gorgeSlot=StreetIndex.Gorge-StreetIndex.FirstExtra;
    const int gorgeIndex=StreetIndex.Gorge-1;
    static void BindGorge(Walk walk){
        walk.bharataSkin=null;
        walk.gorgeSkin=Surface("Gorge");
        // Unity keeps obsolete texture slots on the material after a shader swap.
        // Release both panorama dependencies, including in existing scene files.
        var bindings=new SerializedObject(walk.gorgeSkin);
        var slots=bindings.FindProperty("m_SavedProperties.m_TexEnvs");
        if(slots!=null){
            for(int i=slots.arraySize-1;i>=0;i--){
                var key=slots.GetArrayElementAtIndex(i).FindPropertyRelative("first").stringValue;
                if(key=="_GorgeValley"||key=="_GorgeBend")slots.DeleteArrayElementAtIndex(i);
            }
            bindings.ApplyModifiedPropertiesWithoutUndo();
        }
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/GorgeType.png");
        if(!tex)throw new InvalidDataException("Missing Gorge sign lettering");
        walk.gorgeSkin.SetTexture("_GorgeType",tex);
        foreach(string key in new[]{"Masonry","Enamel","Weeds","Print"}){
            string file="Assets/Street/Gorge"+key+".png";
            var ti=AssetImporter.GetAtPath(file) as TextureImporter;
            if(!ti)throw new FileNotFoundException(file);
            bool cutout=key=="Weeds";
            if(ti.npotScale!=TextureImporterNPOTScale.None||ti.textureCompression!=TextureImporterCompression.Uncompressed||
               ti.maxTextureSize!=4096||ti.alphaIsTransparency!=cutout||ti.wrapMode!=TextureWrapMode.Clamp||!ti.mipmapEnabled){
                ti.npotScale=TextureImporterNPOTScale.None;ti.wrapMode=TextureWrapMode.Clamp;
                ti.maxTextureSize=4096;ti.textureCompression=TextureImporterCompression.Uncompressed;
                ti.filterMode=FilterMode.Trilinear;ti.anisoLevel=cutout?3:6;ti.mipmapEnabled=true;
                ti.alphaIsTransparency=cutout;ti.mipMapsPreserveCoverage=cutout;ti.alphaTestReferenceValue=.34f;
                ti.sRGBTexture=true;ti.SaveAndReimport();
            }
            walk.gorgeSkin.SetTexture("_Gorge"+key,AssetDatabase.LoadAssetAtPath<Texture2D>(file));
        }
        EditorUtility.SetDirty(walk.gorgeSkin);
        Surface("Day");Surface("Contact");
    }
    static void ReplaceGorge(Walk walk){
        var previous=walk.additions[gorgeSlot];
        if(walk.additions.Length!=StreetIndex.ExtraCount||!previous||
           (previous.name!="AD   Bharata"&&previous.name!="AD   Three Gorges"))
            throw new InvalidDataException("Unexpected district in slot 30");
        int order=previous.transform.GetSiblingIndex();
        Object.DestroyImmediate(previous);
        occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
        BindGorge(walk);
        walk.additions[gorgeSlot]=Trio.Districts(gorgeSlot,gorgeSlot+1)[gorgeSlot];
        walk.additions[gorgeSlot].transform.SetSiblingIndex(order);
    }
    [MenuItem("Lane/Update Three Gorges")]
    public static void GorgeMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        ReplaceGorge(walk);
        BakeGorge(walk);
        if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Opening street changed");
        EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
        WindowSurvey();StalkerSurvey();
        Debug.Log("GORGE MERGED slot 30 triangles "+triangles);
    }
    static void BakeGorge(Walk walk){
        BindGorge(walk);
        var root=walk.BakeRoot(gorgeIndex);
        walk.laneOcclusion[gorgeIndex]=Occlusion(root,StreetIndex.Gorge,true);
        walk.courtOcclusion[gorgeIndex]=Occlusion(root,StreetIndex.Gorge,false);
        BakeElevations(walk,gorgeIndex);
    }
    public static void GorgeRelease(){GorgeMerge();Package();}
    public static void GorgeStudy(){
        var path=System.Environment.GetEnvironmentVariable("GORGE_STUDY")??"Review/Gorge";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=GameObject.Find("Walking").GetComponent<Walk>();
            ReplaceGorge(walk);
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.High;
            QualitySettings.shadowDistance=62;QualitySettings.shadowCascades=4;
            QualitySettings.antiAliasing=4;
            walk.GorgeSetup();
            walk.GorgePhotos(path,1344);
            Debug.Log("GORGE STUDY "+triangles+" triangles");
        }finally{studyOnly=false;}
    }
}
