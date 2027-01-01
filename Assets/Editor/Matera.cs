using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Matera {
        const int Limestone=900,Tufa=901,Stucco=902,Pavement=903,Timber=904,Iron=905,Clay=906,
            Greenery=907,Linen=908,Lit=909,Flame=910,Gold=911,Water=912,Floodlit=913,DimLit=914,LampGlass=915;
        public static readonly List<Vector4> lamps=new List<Vector4>();
        static readonly List<(V centre,float radius,int tint)> halos=new List<(V,float,int)>();
        static void Glow(V p,float radius,int color)=>halos.Add((group.TransformPoint(p),radius,color));
        static void Pool(V p,float intensity){
            var t=group.TransformPoint(p);
            lamps.Add(new Vector4(t.x,t.y,t.z,intensity));
        }
        static void Light(V p,float intensity=1){
            Lantern(p);
            Pool(p+V.forward*.58f,intensity);
        }
        public static void Build(){
            var previous=mat;
            try{
                mat=Surface("Matera");
                lamps.Clear();halos.Clear();
                Random.InitState(1964);
                Trio.StartKerbs();
                Alleys();
                Trio.EndKerbs();
                BakeLampShadows();
                Skyline();
                // The render pass expands each point in camera space. Keeping
                // the mesh at the bulb makes these flares invisible to surveys.
                mat=Surface("MateraHalo");
                Begin("MT   Lights of the Civita");
                foreach(var g in halos){
                    int s=pts.Count;
                    for(int i=0;i<4;i++){
                        float u=i==0||i==3?-1:1, v=i<2?-1:1;
                        pts.Add(g.centre);normals.Add(V.up);paint.Add(ColorFor(g.tint));
                        ids.Add(new Vector2(u,v)*g.radius);
                    }
                    Tri(s,s+1,s+2);Tri(s,s+2,s+3);
                }
                Finish(false);
                Debug.Log($"MATERA {lamps.Count} local lights, {halos.Count} points");
            }finally{mat=previous;}
        }
    }
    static void BindMatera(Walk walk){
        walk.materaSkin=Surface("Matera");
        walk.materaShadows=Matera.shadows;
        walk.materaCity=Matera.CityLight();
        if(Matera.lamps.Count>Walk.MateraLimit)throw new InvalidDataException("Matera lamp budget exceeded");
        walk.materaLights=new Vector4[Walk.MateraLimit];
        Matera.lamps.CopyTo(walk.materaLights);
    }
    static void BakeMatera(Walk walk){
        BindMatera(walk);
        int slot=StreetIndex.Matera;
        var root=walk.BakeRoot(slot-1);
        walk.laneOcclusion[slot-1]=Occlusion(root,slot,true);
        walk.courtOcclusion[slot-1]=Occlusion(root,slot,false);
        occluders.Clear();BakeElevations(walk,slot-1);
    }
    [MenuItem("Lane/Update Matera")]
    public static void MateraMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        int i=StreetIndex.Matera-StreetIndex.FirstExtra;
        if(walk.additions.Length<i)throw new InvalidDataException("Merge the preceding streets first");
        if(walk.additions.Length==i)AppendStreets();
        else{
            var previous=walk.additions[i];
            if(!previous||!previous.name.EndsWith("Matera"))throw new InvalidDataException("Street slot occupied");
            occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
            walk.additions[i]=Trio.Districts(i,i+1)[i];
            Object.DestroyImmediate(previous);
            BakeMatera(walk);
            if(walk.BakeIndex!=StreetIndex.Portico-1)throw new InvalidDataException("Starting street changed");
            EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
        }
        Debug.Log("MATERA MERGED slot="+StreetIndex.Matera+" triangles="+triangles);
        WindowSurvey();StalkerSurvey();
    }
    public static void MateraRelease(){MateraMerge();Package();}
    public static void MateraStudy(){
        string path=System.Environment.GetEnvironmentVariable("MATERA_STUDY")??"Review/Matera";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.OpenScene(scenePath);
            var walk=GameObject.Find("Walking").GetComponent<Walk>();
            walk.BakeRoot(walk.BakeIndex).SetActive(false);
            int i=StreetIndex.Matera-StreetIndex.FirstExtra;
            mat=Surface("Summer");triangles=0;occluders.Clear();shaping=false;
            var town=Trio.Districts(i,i+1)[i];
            if(walk.additions.Length==i)System.Array.Resize(ref walk.additions,i+1);
            else Object.DestroyImmediate(walk.additions[i]);
            walk.additions[i]=town;
            BindMatera(walk);
            QualitySettings.antiAliasing=4;
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
            QualitySettings.shadowDistance=66;QualitySettings.shadowCascades=4;
            QualitySettings.shadowCascade4Split=new Vector3(.095f,.258f,.55f);
            walk.MateraSetup();
            walk.MateraPhotos(path,1280);
            Debug.Log("MATERA STUDY triangles="+triangles);
        }finally{studyOnly=false;}
    }
}
