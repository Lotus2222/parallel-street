using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public static partial class BuildLane {
    static partial class Sunrise {
        const float tide=Walk.Tide;
        const int stone=601,timber=602,tuiles=603,lit=604,painted=607,boat=608,linen=612,leaves=615;
        const int chalk=0xe3d8bf,iron=0x303f48,tar=0x343b40,pine=0x8f6345,slate=0x4c5f70,cream=0xd2c8b1;
        static readonly List<Transform> floats=new List<Transform>();
        static V Up(float y)=>V.up*y;
        static V East(float x)=>V.right*x;
        static V North(float z)=>V.forward*z;
        static V Polar(float a)=>new V(Cos(a),0,Sin(a));
        static Material Oil(string name)=>studyOnly?new Material(Shader.Find("Lane/"+name)):Surface(name);
        public static void Build(GameObject root){
            floats.Clear();
            var fleet=root.AddComponent<SunriseHarbour>();
            fleet.pigment=Paint();
            var facade=Oil("Sunrise");
            Trio.StartKerbs();
            Quay();
            Town();
            Trio.EndKerbs();
            Port();
            SouthBasin();
            fleet.boats=floats.ToArray();
            foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true))r.sharedMaterial=facade;
            Begin("IS Tidal basin",0,tide,0);
            group.gameObject.layer=28;
            Quad(new V(-225,0,-180),new V(-225,0,252),new V(193,0,252),new V(193,0,-180),0x708f99,616);
            Finish(false);
            group.GetComponent<MeshRenderer>().sharedMaterial=Oil("HarbourWater");
            Smoke();
            group.GetComponent<MeshRenderer>().sharedMaterial=Oil("QuaySmoke");
        }
    }
    static void BindSunrise(Walk walk){
        var root=walk.additions[StreetIndex.Sunrise-StreetIndex.FirstExtra];
        walk.dawnPaint=root.GetComponent<SunriseHarbour>().pigment;
        walk.sunriseSkin=Surface("Sunrise");
        walk.dawnFinish=Surface("SunriseFinish");
    }
    static SunriseHarbour BuildMorning(Walk walk){
        occluders.Clear();shaping=false;triangles=0;mat=Surface("Summer");
        int index=StreetIndex.Sunrise-StreetIndex.FirstExtra;
        var saved=walk.additions;
        if(saved.Length>index){
            var old=saved[index];
            if(!old||!old.GetComponent<SunriseHarbour>())
                throw new InvalidDataException("Unexpected occupant in 26");
            Object.DestroyImmediate(old);
        }else if(saved.Length!=index)throw new InvalidDataException("Incorrect street count");
        var roots=Trio.Districts(index,index+1);
        System.Array.Resize(ref roots,Max(saved.Length,index+1));
        for(int j=0;j<saved.Length;j++)if(j!=index)roots[j]=saved[j];
        walk.additions=roots;
        BindSunrise(walk);
        return roots[index].GetComponent<SunriseHarbour>();
    }
    static void BakeSunrise(Walk walk){
        const int slot=StreetIndex.Sunrise;
        var district=walk.additions[slot-StreetIndex.FirstExtra];
        if(walk.BakeCount!=walk.laneOcclusion.Length)throw new InvalidDataException("Run the street merge before updating the harbour");
        walk.laneOcclusion[slot-1]=Occlusion(district,slot,true);
        walk.courtOcclusion[slot-1]=Occlusion(district,slot,false);
        occluders.Clear();BakeElevations(walk,slot-1);
    }
    [MenuItem("Lane/Update Impression Sunrise")]
    public static void SunriseMerge(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        var harbour=BuildMorning(walk);
        var bicycle=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var mesh=bicycle.sharedMesh;
        BakeSunrise(walk);
        if(walk.BakeIndex!=StreetIndex.Portico-1||harbour.gameObject.activeSelf||mesh!=bicycle.sharedMesh)
            throw new InvalidDataException("Shared anchor or starting street changed");
        EditorUtility.SetDirty(walk);AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene))throw new IOException("Scene save failed");
        Debug.Log($"SUNRISE MERGED slot={StreetIndex.Sunrise} boats={harbour.boats.Length} triangles={triangles}");
        WindowSurvey();StalkerSurvey();
    }
    public static void SunriseRelease(){SunriseMerge();Package();}
    public static void SunriseStudy(){
        string path=System.Environment.GetEnvironmentVariable("SUNRISE_STUDY")??"Review/Sunrise";
        Directory.CreateDirectory(path);
        studyOnly=true;
        try{
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            mat=Surface("Summer");Random.InitState(83543);
            var background=new GameObject("Street study");
            Lane(background.transform);background.SetActive(false);
            var sun=new GameObject("Sun").AddComponent<Light>();
            sun.type=LightType.Directional;
            RenderSettings.sun=sun;RenderSettings.skybox=Surface("Day");
            var walk=new GameObject("Study").AddComponent<Walk>();
            walk.eye=new GameObject("Eye").AddComponent<Camera>();
            var eye=walk.eye;eye.transform.SetParent(walk.transform,false);
            eye.nearClipPlane=.055f;eye.farClipPlane=568;eye.allowHDR=false;
            eye.allowMSAA=true;eye.renderingPath=RenderingPath.Forward;
            var grade=eye.gameObject.AddComponent<Contact>();
            grade.effect=Surface("Contact");grade.player=walk;
            walk.sharedStreet=GameObject.Find("01   Slope").GetComponentsInChildren<MeshRenderer>(true);
            GameObject.Find("Hill anchors").GetComponent<MeshRenderer>().enabled=false;
            walk.usualSkin=mat;walk.zoneSkin=Surface("Backwater");
            walk.additions=new GameObject[StreetIndex.Sunrise-StreetIndex.FirstExtra];
            var harbour=BuildMorning(walk);
            harbour.gameObject.SetActive(true);
            QualitySettings.antiAliasing=4;
            eye.gameObject.AddComponent<RainOptics>();
            walk.StudySunrise(path);
            Debug.Log("SUNRISE STUDY "+triangles+" triangles");
        }finally{studyOnly=false;}
    }
}
