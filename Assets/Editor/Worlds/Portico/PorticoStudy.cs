using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

public static partial class BuildLane {
    // A disposable study of the new district with the real street and camera.
    // No user scene is opened, overwritten or saved.
    static bool studyOnly;
    public static void PorticoStudy(){
        try{studyOnly=true; DrawStudy();}
        finally{studyOnly=false;}
    }
    static void DrawStudy(){
        string path=System.Environment.GetEnvironmentVariable("PORTICO_STUDY")??"Review/Study";
        Directory.CreateDirectory(path);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        // All study meshes live in memory until the batch editor closes.
        mat=Surface("Summer");
        Random.InitState(83543);
        var background=new GameObject("Old houses");
        Lane(background.transform); background.SetActive(false);
        var portico=new GameObject("Study");
        Folder("The last wheel",portico.transform);
        Random.InitState(7642);
        Trio.Portico.Build("The last wheel");
        var sun=new GameObject("Late light").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.shadows=LightShadows.Soft;sun.shadowStrength=.96f;sun.shadowBias=.022f;sun.shadowNormalBias=.17f;
        sun.shadowNearPlane=.14f;sun.shadowCustomResolution=4096;
        RenderSettings.sun=sun;RenderSettings.skybox=Surface("Day");
        QualitySettings.antiAliasing=4;QualitySettings.shadows=ShadowQuality.All;
        QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
        QualitySettings.shadowDistance=66;QualitySettings.shadowCascades=4;
        QualitySettings.shadowCascade4Split=new Vector3(.095f,.258f,.55f);
        var walk=new GameObject("Study eye").AddComponent<Walk>();
        var eye=new GameObject("Camera").AddComponent<Camera>();
        eye.transform.SetParent(walk.transform,false);
        eye.nearClipPlane=.055f;eye.farClipPlane=568;eye.allowHDR=false;eye.allowMSAA=true;eye.renderingPath=RenderingPath.Forward;
        eye.gameObject.AddComponent<Contact>().effect=Surface("Contact");
        walk.eye=eye;
        walk.sharedStreet=GameObject.Find("01   Slope").GetComponentsInChildren<MeshRenderer>(true);
        GameObject.Find("Hill anchors").GetComponent<MeshRenderer>().enabled=false;
        walk.usualSkin=mat;walk.zoneSkin=Surface("Backwater");walk.porticoSkin=Surface("Tempera");
        walk.StudyPortico(path,portico.GetComponentInChildren<PorticoTrain>());
        Debug.Log("PORTICO STUDY "+path);
    }
}
