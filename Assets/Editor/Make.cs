using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using System.IO;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    const string scenePath="Assets/Street/Undertow.unity";
    static Material Surface(string name){
        var s=Shader.Find("Lane/"+name);
        if(!s)throw new System.Exception("Missing shader "+name);
        foreach(var err in ShaderUtil.GetShaderMessages(s)) Debug.Log(name+": "+err.message+" "+err.line);
        if(ShaderUtil.ShaderHasError(s)) throw new System.Exception("Broken shader "+name);
        string path="Assets/Street/"+name+".mat";
        Material m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(s);AssetDatabase.CreateAsset(m,path);}
        return m;
    }
    [MenuItem("Lane/Rebuild the generated scene")]
    public static void Generate(){
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        if(!AssetDatabase.IsValidFolder("Assets/Street/Geometry"))AssetDatabase.CreateFolder("Assets/Street","Geometry");
        Random.InitState(83543);
        occluders.Clear();shaping=false;
        triangles=0;mat=Surface("Summer");
        var afternoon=new GameObject("A   Afternoon");
        var terrace=new GameObject("B   Concrete terraces");
        var dusk=new GameObject("C   Evening broadcast");
        var rain=new GameObject("D   Night ferry");
        var patio=new GameObject("E   Calle de la jacaranda");
        var steam=new GameObject("F   Clockhaven");
        var orbit=new GameObject("G   Orbital Gardens");
        var aero=new GameObject("H   Morning Meadow");
        var rime=new GameObject("I   Winter basin");
        Lane(afternoon.transform);City(afternoon.transform);
        var hills=GameObject.Find("06   Ridge and trees");
        Terraces(terrace.transform);ValleyEstate(terrace.transform);
        Evening(dusk.transform);
        DayBank(afternoon.transform,false);
        DayBank(terrace.transform,true);
        Overlook(afternoon.transform,1);
        Overlook(terrace.transform,2);
        Overlook(dusk.transform,3);
        Rainport(rain.transform);
        JacarandaLane(patio.transform);
        Clockhaven(steam.transform);
        OrbitLane(orbit.transform);
        Aero.Create(aero.transform);orbit.SetActive(false);
        Rime.Create(rime.transform);aero.SetActive(false);
        var baroque=new GameObject("J   Fontana");
        var deco=new GameObject("K   The Luma");
        var bauhaus=new GameObject("L   Werkhof");
        Trio.Create(baroque.transform,deco.transform,bauhaus.transform);
        var undertow=new GameObject("Unlisted");
        Unlisted.Create(undertow.transform);
        undertow.SetActive(false);
        rime.SetActive(false);deco.SetActive(false);bauhaus.SetActive(false);
        steam.SetActive(false);
        patio.SetActive(false);
        rain.SetActive(false);
        afternoon.SetActive(false);terrace.SetActive(false);dusk.SetActive(false);hills.SetActive(false);
        var additions=Trio.Districts();
        baroque.SetActive(false);additions[StreetIndex.Shaft-StreetIndex.FirstExtra].SetActive(true);
        var sun=new GameObject("Late summer").AddComponent<Light>();
        sun.type=LightType.Directional;sun.color=new Color(1,.92f,.83f);
        sun.transform.rotation=Walk.SunAngle(StreetIndex.Shaft);
        sun.shadows=LightShadows.Soft; sun.shadowStrength=.96f;
        sun.shadowBias=.022f;sun.shadowNormalBias=.17f;sun.shadowNearPlane=.14f;sun.shadowCustomResolution=4096;
        RenderSettings.sun=sun; RenderSettings.skybox=Surface("Day"); RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.59f,.69f,.825f);
        RenderSettings.fog=false;
        var go=new GameObject("Walking"); go.transform.position=Walk.start;
        CharacterController cc=go.AddComponent<CharacterController>();cc.center=V.up*.886f;cc.height=1.77f;
        cc.radius=.253f;cc.skinWidth=.025f;cc.stepOffset=.2f;cc.minMoveDistance=0;
        var eye=new GameObject("Eye");eye.tag="MainCamera";eye.transform.SetParent(go.transform,false);
        eye.transform.localPosition=V.up*1.595f;eye.transform.localRotation=Quaternion.Euler(Walk.angle);
        var cam=eye.AddComponent<Camera>();cam.fieldOfView=56f;cam.nearClipPlane=.055f;cam.farClipPlane=568;
        cam.allowHDR=false;cam.allowMSAA=true;cam.renderingPath=RenderingPath.Forward;
        eye.AddComponent<Contact>().effect=Surface("Contact");
        eye.AddComponent<RainOptics>().glow=Surface("Spill");
        eye.AddComponent<AudioListener>();
        var walk=go.AddComponent<Walk>();
        walk.additions=additions;
        walk.shaftPrint=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/ShaftPrint.png");
        if(!walk.shaftPrint)throw new System.InvalidOperationException("Missing shaft signs");
        walk.parisPrint=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/ParisPrint.png");
        if(!walk.parisPrint)throw new System.InvalidOperationException("Missing Paris print atlas");
        // Keep the two shared limit colliders active. Only the older streets
        // need the brick retaining wall in front of their upper court.
        walk.hillWall=GameObject.Find("Hill anchors").GetComponent<MeshRenderer>();
        walk.hillWall.enabled=false;
        walk.menuInk=Surface("Letterpress");
        walk.eye=cam;walk.afternoon=afternoon;walk.terrace=terrace;walk.dusk=dusk;
        walk.rain=rain;walk.hills=hills;walk.patio=patio;walk.steam=steam;walk.orbit=orbit;walk.aero=aero;walk.rime=rime;
        walk.baroque=baroque;walk.deco=deco;walk.bauhaus=bauhaus;walk.undertow=undertow;
        PlayerSettings.companyName="Yard";
        PlayerSettings.productName="Parallel Street";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1440;
        PlayerSettings.defaultScreenHeight=810; PlayerSettings.resizableWindow=true;PlayerSettings.defaultIsNativeResolution=false;
        PlayerSettings.SplashScreen.show=false;
        QualitySettings.antiAliasing=4;QualitySettings.shadowDistance=66;
        QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
        AssetDatabase.SaveAssets();
        BakeStreet(walk);
        EditorSceneManager.SaveScene(scene,scenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};
        AssetDatabase.SaveAssets();
        Debug.Log("LANE: saved "+triangles+" triangles.");
    }
    [MenuItem("Lane/Build Windows player")]
    public static void Package(){
        string folder=System.Environment.GetEnvironmentVariable("LANE_PLAYER_DIRECTORY");
        if(string.IsNullOrWhiteSpace(folder))folder=Path.Combine(Application.dataPath,"../Builds/ParallelStreet-Loop");
        var path=Path.GetFullPath(Path.Combine(folder,"ParallelStreet.exe"));
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var r=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{scenePath},locationPathName=path,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
        Debug.Log("LANE build: "+r.summary.result+" "+path);
        if(r.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
    }
    public static void Build(){Generate();Package();}
}
