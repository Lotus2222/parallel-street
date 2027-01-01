using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    // Front-facing panes in the final combined meshes. Read, never regenerate, the scene.
    [MenuItem("Lane/Window veil/Collect glass sites")]
    public static void WindowSurvey(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorSceneManager.OpenScene(scenePath);
        var walk=Object.FindAnyObjectByType<Walk>();
        const string dest="Assets/Resources/WindowVeil/Glass.txt";
        var lines=new List<string>();
        for(int w=1;w<=StreetIndex.Total;w++){
            if(w==11)continue;
            int count=lines.Count;
            var slots=new List<V>();
            foreach(var mf in walk.BakeRoot(w-1).GetComponentsInChildren<MeshFilter>(true)){
                if(w==StreetIndex.Futuro&&mf.GetComponentInParent<Traction>(true)!=null)continue;
                var mesh=mf.sharedMesh;
                if(!mesh||!mesh.isReadable||!mf.TryGetComponent<MeshRenderer>(out var r))continue;
                var bounds=r.bounds;
                if(bounds.min.z>108||bounds.max.z< -29||bounds.min.x>24||bounds.max.x< -24)continue;
                var mat=mf.transform.localToWorldMatrix;
                var p=mesh.vertices;var uv=mesh.uv;var normals=mesh.normals;
                if(p.Length!=uv.Length||normals.Length!=p.Length)continue;
                for(int j=0;j+3<p.Length;j++){
                    int tag=Mathf.RoundToInt(uv[j].x);
                    if(w==StreetIndex.Moor){if(tag!=407&&tag!=408)continue;}
                    else if(w==StreetIndex.Arles){if(tag!=916&&!IsPane(tag))continue;}
                    else if(w==StreetIndex.Haifeng||w==StreetIndex.Futuro){if(!IsPane(tag))continue;}
                    else if(!IsPane(tag)&&!(w==StreetIndex.Spore&&tag==1164)&&tag!=215&&tag!=219&&tag!=154&&tag!=19&&tag!=38&&!(w==22&&tag==264))continue;
                    if(Mathf.Abs(normals[j].y)>.01f||normals[j]!=normals[j+3]||uv[j].x!=uv[j+3].x)continue;
                    V up=p[j+3]-p[j],right=p[j+1]-p[j];
                    if(up.y<.82f||up.y>3.4f||Mathf.Abs(right.y)>.002f||right.sqrMagnitude<.46f||right.sqrMagnitude>26f||up!=V.up*up.y||p[j+2]-p[j+1]!=up)continue;
                    var site=mat.MultiplyPoint3x4((p[j]+p[j+2])*.5f);
                    V normal=mat.MultiplyVector(normals[j]).normalized;
                    if(site.z< -23||site.z>106||Mathf.Abs(site.x)>22||site.y< -7||site.y>10)continue;
                    bool close=site.z> -14&&site.z<52;
                    if(close&&(Mathf.Abs(site.x)>7||site.y-G(site.z)<.92f||site.y-G(site.z)>7.7f))continue;
                    V toLane=new V(0,site.y,Mathf.Clamp(site.z,-10,49))-site;
                    if(V.Dot(toLane.normalized,normal)<.47f)continue;
                    if(slots.Exists(a=>(a-site).sqrMagnitude<.47f))continue;
                    slots.Add(site);
                    // Keep the shoulders below the lintel. Large shop fronts take a single tenant.
                    lines.Add(string.Format(CultureInfo.InvariantCulture,"{0} {1:F3} {2:F3} {3:F3} {4:F3} {5:F3} {6:F3} {7:F3} {8}",
                        w,site.x,site.y-up.y*.5f,site.z,normal.x,normal.z,right.magnitude,up.y,tag));
                    j+=3;
                }
            }
            Debug.Log("GLASS SITES "+w+" "+(lines.Count-count));
        }
        File.WriteAllLines(dest,lines);
        AssetDatabase.ImportAsset(dest);
    }
}
public sealed class WindowImageImport:AssetPostprocessor {
    void OnPreprocessTexture(){
        if(!assetPath.StartsWith("Assets/Resources/WindowVeil/V")||!assetPath.EndsWith(".png"))return;
        var a=(TextureImporter)assetImporter;
        a.textureType=TextureImporterType.Default;a.alphaIsTransparency=true;
        a.mipmapEnabled=true;a.npotScale=TextureImporterNPOTScale.None;a.wrapMode=TextureWrapMode.Clamp;
        a.filterMode=FilterMode.Trilinear;a.sRGBTexture=true;a.textureCompression=TextureImporterCompression.CompressedHQ;
    }
}
