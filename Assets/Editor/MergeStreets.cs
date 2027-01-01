using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.IO;

public static partial class BuildLane {
    // Extend an authored scene without regenerating any of its previous streets.
    // The final entry of each lighting array belongs to the hidden world.
    static T[] AddLightSlots<T>(T[] original,int first,int total,string label) where T:Texture {
        if(original.Length!=first+1)throw new InvalidOperationException("Unexpected lighting array "+label);
        var data=new T[total+1];
        Array.Copy(original,data,first);
        data[total]=original[first];
        for(int i=first;i<total;i++){
            if(i+1==StreetIndex.Matera||i+1==StreetIndex.Arles||i+1==StreetIndex.Gorge||i+1==StreetIndex.Expressionism||i+1==StreetIndex.Sunrise||i+1==StreetIndex.Sunshower||i+1==StreetIndex.Shambhala)continue;
            var file=lightDir+"MoorEdition/"+label+" "+(i+1)+".asset";
            data[i]=AssetDatabase.LoadAssetAtPath<T>(file);
            if(!data[i])throw new FileNotFoundException(file);
        }
        return data;
    }
    public static void AppendStreets(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        int old=walk.additions.Length,first=StreetIndex.FirstExtra-1+old;
        if(old>StreetIndex.ExtraCount||first<22)throw new InvalidOperationException("Unexpected source world count");
        if(old<StreetIndex.ExtraCount){
            occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
            var extra=Trio.Districts(old);
            Array.Copy(walk.additions,extra,old);
            walk.additions=extra;
            if(first<StreetIndex.Futuro-1)BindNewStreets(walk);
            else if(first==StreetIndex.Futuro-1)BindDinamo(walk);
            walk.laneOcclusion=AddLightSlots(walk.laneOcclusion,first,StreetIndex.Total,"Lane");
            walk.courtOcclusion=AddLightSlots(walk.courtOcclusion,first,StreetIndex.Total,"Court");
            walk.streetGlass=AddLightSlots(walk.streetGlass,first,StreetIndex.Total,"Opposite");
            if(first<StreetIndex.Shambhala)BakeRidgeSlot(walk);
            if(first<StreetIndex.Gorge)BakeGorge(walk);
            if(first<StreetIndex.Arles)BakeArles(walk);
            if(first<StreetIndex.Matera)BakeMatera(walk);
            if(first<StreetIndex.Expressionism)BakeExpressionism(walk);
            if(first<StreetIndex.Sunshower)BakeShowerSlot(walk);
            if(first<StreetIndex.Sunrise){
                BindSunrise(walk);
                BakeSunrise(walk);
            }
            if(!walk.hfContact||walk.hfLeft.Length<350||walk.fellMaps.Length!=Walk.FellMaps.Length)
                throw new InvalidOperationException("Missing pavement data or surfaces");
            if(!walk.additions[StreetIndex.Portico-StreetIndex.FirstExtra].activeSelf)
                throw new InvalidOperationException("The original starting world changed");
            EditorUtility.SetDirty(walk);
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
            Debug.Log("MERGED "+first+" -> "+StreetIndex.Total+" new triangles "+triangles);
        }
    }
    public static void MergeAndSurvey(){
        AppendStreets();
        WindowSurvey();
        StalkerSurvey();
    }
    public static void MergeBuild(){
        MergeAndSurvey();
        Package();
    }
}
