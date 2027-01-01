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
        // Sunrise stores its pigment atlas before the street lighting pass runs.
        if(!AssetDatabase.IsValidFolder("Assets/Street/Light"))AssetDatabase.CreateFolder("Assets/Street","Light");
        Random.InitState(83543);
        occluders.Clear();shaping=false;
        triangles=0;mat=Surface("Summer");
        var afternoon=new GameObject("A   Afternoon");
        var terrace=new GameObject("B   Spore City");
        var dusk=new GameObject("C   Evening broadcast");
        var rain=new GameObject("D   Night ferry");
        var patio=new GameObject("E   Calle de la jacaranda");
        var steam=new GameObject("F   Clockhaven");
        var orbit=new GameObject("G   Orbital Gardens");
        var aero=new GameObject("H   Morning Meadow");
        var rime=new GameObject("I   Winter basin");
        Lane(afternoon.transform);City(afternoon.transform);
        var hills=GameObject.Find("06   Ridge and trees");
        Trio.Spore.Build(terrace);
        Evening(dusk.transform);
        DayBank(afternoon.transform,false);

        Overlook(afternoon.transform,1);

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
        baroque.SetActive(false);additions[StreetIndex.Portico-StreetIndex.FirstExtra].SetActive(true);
        var sun=new GameObject("Late summer").AddComponent<Light>();
        sun.type=LightType.Directional;sun.color=new Color(1,.92f,.83f);
        sun.transform.rotation=Walk.SunAngle(StreetIndex.Portico);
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
        walk.additions=additions;BindNewStreets(walk);
        walk.zoneSkin=Surface("Backwater");
        walk.usualSkin=mat;
        walk.porticoSkin=Surface("Tempera");
        walk.sharedStreet=GameObject.Find("01   Slope").GetComponentsInChildren<MeshRenderer>(true);
        foreach(var renderer in additions[StreetIndex.Zone-StreetIndex.FirstExtra].GetComponentsInChildren<MeshRenderer>(true))
            renderer.sharedMaterial=walk.zoneSkin;
        walk.kosmosPrint=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/KosmosPrint.png");
        if(!walk.kosmosPrint)throw new System.InvalidOperationException("Missing Kosmos newsstand, film bills and bus print");
        walk.streetPrint=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/StreetPrint.png");
        if(!walk.streetPrint)throw new System.InvalidOperationException("Missing storefront lettering");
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
        BindSpore(walk);
        PlayerSettings.companyName="Yard";
        PlayerSettings.productName="Parallel Street - 26";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1440;
        PlayerSettings.defaultScreenHeight=810; PlayerSettings.resizableWindow=true;PlayerSettings.defaultIsNativeResolution=false;
        PlayerSettings.SplashScreen.show=false;
        QualitySettings.antiAliasing=4;QualitySettings.shadowDistance=66;
        QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
        AssetDatabase.SaveAssets();
        BindSunshower(walk);
        BindRidge(walk);
        BakeShowerLight(walk);
        BakeStreet(walk);
        // Districts has just built the desert. Keep this path in sync with
        // selective updates and with the generated meshes in Undertow.
        AssembleAtelier(walk,true,false);
        EditorSceneManager.SaveScene(scene,scenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};
        AssetDatabase.SaveAssets();
        Debug.Log("LANE: saved "+triangles+" triangles.");
    }
    static void BindDinamo(Walk walk){
        var additions=walk.additions;
        walk.dinamoSkin=Surface("Opal");
        walk.dinamoPrint=null;
        foreach(var r in additions[StreetIndex.Futuro-StreetIndex.FirstExtra].GetComponentsInChildren<MeshRenderer>(true))
            if(r.sharedMaterial==mat)r.sharedMaterial=walk.dinamoSkin;
    }
    static void BindNewStreets(Walk walk){
        if(walk.additions.Length>0)BindPlain(walk);
        if(walk.additions.Length>StreetIndex.Pomegranate-StreetIndex.FirstExtra)BindNar(walk);
        if(walk.additions.Length>StreetIndex.Bastion-StreetIndex.FirstExtra)BindFort(walk);
        if(walk.additions.Length>StreetIndex.Gorge-StreetIndex.FirstExtra)BindGorge(walk);
        if(walk.additions.Length>StreetIndex.Arles-StreetIndex.FirstExtra)BindArles(walk);
        if(walk.additions.Length>StreetIndex.Matera-StreetIndex.FirstExtra)BindMatera(walk);
        if(walk.additions.Length>StreetIndex.Expressionism-StreetIndex.FirstExtra)BindExpressionism(walk);
        if(walk.additions.Length>StreetIndex.Sunrise-StreetIndex.FirstExtra)BindSunrise(walk);
        BindDinamo(walk);
        var additions=walk.additions;
        Trio.StoreEdges(walk);
        walk.moorSkin=Surface("Fell");
        foreach(var r in additions[StreetIndex.Moor-StreetIndex.FirstExtra].GetComponentsInChildren<MeshRenderer>(true))
            if(r.sharedMaterial==mat)r.sharedMaterial=walk.moorSkin;
        walk.fellMaps=new Texture2D[Walk.FellMaps.Length];
        for(int i=0;i<walk.fellMaps.Length;i++){
            var file=Walk.FellMaps[i];
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/"+file+".jpg");
            if(!tex)throw new System.InvalidOperationException("Missing material "+file);
            walk.fellMaps[i]=tex;
        }
        walk.hfSkin=Surface("Haifeng");
        // Keep the source textures on the scene, as for the other world-specific atlases.
        walk.hfSurfaces=new Texture2D[Walk.SummerMaps.Length];
        for(int i=0;i<Walk.SummerMaps.Length;i++){
            string file=Walk.SummerMaps[i];
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/"+file);
            if(!tex)throw new System.InvalidOperationException("Missing Haifeng surface "+file);
            walk.hfSurfaces[i]=tex;
        }
        walk.hfContact=FootprintHF(additions[StreetIndex.Haifeng-StreetIndex.FirstExtra]);
        walk.hfPrint=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Street/ShopType.png");
        if(!walk.hfPrint)throw new System.InvalidOperationException("Missing Haifeng shopfront lettering");
        foreach(var r in additions[StreetIndex.Haifeng-StreetIndex.FirstExtra].GetComponentsInChildren<MeshRenderer>(true))
            if(r.sharedMaterial==mat)r.sharedMaterial=walk.hfSkin;
        walk.streetPaving=GameObject.Find("01   Slope/Street").GetComponent<MeshRenderer>();
        // Swap only the floor and side kerbs. The two Hill anchors belong to every street.
        walk.pavingColliders=walk.streetPaving.GetComponentsInChildren<BoxCollider>(true);
    }
    [MenuItem("Lane/Build Windows player")]
    public static void Package(){
        string folder=System.Environment.GetEnvironmentVariable("LANE_PLAYER_DIRECTORY");
        if(string.IsNullOrWhiteSpace(folder))folder=Path.Combine(Application.dataPath,"../Atelier/ParallelStreet-26");
        var path=Path.GetFullPath(Path.Combine(folder,"ParallelStreet.exe"));
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var r=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{scenePath},locationPathName=path,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
        Debug.Log("LANE build: "+r.summary.result+" "+path);
        if(r.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
    }
    public static void Build(){Generate();WindowSurvey();StalkerSurvey();Package();}
}
