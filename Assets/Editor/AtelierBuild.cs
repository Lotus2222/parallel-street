using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using V=UnityEngine.Vector3;

// Only the small, named subtrees are replaceable. Keep all baked gameplay,
// camera and world references, including inactive worlds, on their original roots.
public static partial class BuildLane {
    const string atelierRoot="Atelier";
    static void AssembleAtelier(Walk walk,bool save,bool renewDesert=true){
        if(walk.BakeCount!=StreetIndex.Total+1 || walk.BakeIndex!=StreetIndex.Portico-1)
            throw new InvalidDataException("Unexpected street catalogue or arrival");
        void Layer(int slot,System.Action<Transform> model,Material skin){
            Transform host=walk.BakeRoot(slot-1).transform;
            if(!skin||host.localToWorldMatrix!=Matrix4x4.identity)
                throw new InvalidDataException("Missing skin or shifted world "+slot);
            var previous=host.Find(atelierRoot);
            if(previous)Object.DestroyImmediate(previous.gameObject);
            var layer=new GameObject(atelierRoot).transform;
            layer.SetParent(host,false);
            Random.InitState(3691+slot);
            mat=skin;triangles=0;shaping=false;
            model(layer);
            var parts=layer.GetComponentsInChildren<MeshFilter>(true);
            if(pts.Count!=0 || parts.Length==0 || layer.GetComponentInChildren<Collider>(true))
                throw new InvalidDataException("Unfinished or solid layer "+slot);
            int centre=0,bad=0;float reach=100;
            foreach(var part in parts){
                var mesh=part.sharedMesh;
                var vertices=mesh.vertices;
                if(!part.GetComponent<Renderer>().sharedMaterial || mesh.vertexCount==0 ||
                    mesh.normals.Length!=vertices.Length || mesh.uv.Length!=vertices.Length ||
                    mesh.colors32.Length!=vertices.Length)
                    throw new InvalidDataException("Invalid mesh "+part.name);
                var m=part.transform.localToWorldMatrix;
                for(int i=0;i<vertices.Length;i++){
                    V p=m.MultiplyPoint3x4(vertices[i]);
                    if(!(p.sqrMagnitude<1000000f))throw new InvalidDataException("Invalid vertex "+part.name);
                    p.y-=G(p.z);
                    vertices[i]=p;
                }
                // Test the swept width of each triangle, not just its end points.
                var index=mesh.triangles;
                for(int i=0;i<index.Length;i+=3){
                    V a=vertices[index[i]],b=vertices[index[i+1]],c=vertices[index[i+2]];
                    if(V.Cross(b-a,c-a).sqrMagnitude<1e-17f)bad++;
                    V lo=V.Min(a,V.Min(b,c)),hi=V.Max(a,V.Max(b,c));
                    if(hi.z< -13.7f||lo.z>51.6f||hi.y<.04f||lo.y>2.19f)continue;
                    float x=Mathf.Max(lo.x,-hi.x);
                    reach=Mathf.Min(reach,x);
                    if(x<2.2f)centre++;
                }
            }
            Debug.Log($"ATELIER slot={slot} meshes={parts.Length} faces={triangles} centre={centre} closest={reach:F3} degenerate={bad}");
            if(centre!=0)throw new InvalidDataException("Street clearance lost in "+slot);
            if(save){
                for(int i=0;i<parts.Length;i++){
                    var mesh=parts[i].sharedMesh;
                    string path=cache+$"Atelier-{slot:00}-{i:00}.asset";
                    var baked=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                    if(!baked)AssetDatabase.CreateAsset(mesh,path);
                    else{
                        EditorUtility.CopySerialized(mesh,baked);
                        parts[i].sharedMesh=baked;
                        Object.DestroyImmediate(mesh);
                    }
                }
            }
            occluders.Clear();
        }
        var random=Random.state;
        var prior=mat;
        bool studying=studyOnly;
        try{
            studyOnly=true;
            if(renewDesert){
                // Replace the complete former 303 hierarchy in one operation,
                // including moving traction roots, their sensors and local colliders.
                int id=StreetIndex.Futuro;
                var old=walk.BakeRoot(id-1);
                int order=old.transform.GetSiblingIndex();
                studyOnly=!save;
                mat=walk.usualSkin;triangles=0;shaping=false;
                var tidal=Trio.Districts(id-StreetIndex.FirstExtra,id-StreetIndex.FirstExtra+1)[id-StreetIndex.FirstExtra];
                tidal.transform.SetSiblingIndex(order);
                walk.additions[id-StreetIndex.FirstExtra]=tidal;
                walk.dinamoSkin=tidal.GetComponentInChildren<MeshRenderer>(true).sharedMaterial;
                walk.dinamoPrint=null;
                Object.DestroyImmediate(old);
                if(!walk.dinamoSkin||walk.dinamoSkin.shader.name!="Lane/Opal"||
                    tidal.GetComponentsInChildren<Traction>(true).Length!=0)
                    throw new InvalidDataException("Unexpected 303 surface or moving stock");
                Debug.Log($"ATELIER 303 meshes={tidal.GetComponentsInChildren<MeshFilter>(true).Length} faces={triangles}");
            }
            studyOnly=true;
            Layer(3,AtelierEvening,walk.usualSkin);
            Layer(6,AtelierFoundry,walk.usualSkin);
            Layer(StreetIndex.Empire,AtelierCanal,walk.usualSkin);
            Layer(StreetIndex.Portico,Trio.Portico.Station,walk.porticoSkin);
        }finally{
            Random.state=random;mat=prior;studyOnly=studying;
        }
    }

    // Dry run uses the actual serialized world without updating its scene or assets.
    public static void AtelierStudy(){
        string path=System.Environment.GetEnvironmentVariable("ATELIER_REVIEW");
        if(string.IsNullOrWhiteSpace(path))throw new InvalidDataException("Set ATELIER_REVIEW");
        EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        AssembleAtelier(walk,false);
        Directory.CreateDirectory(path);
        if(System.Environment.GetEnvironmentVariable("OPAL_ONLY")!="1")walk.AtelierViews(path,1280);
        walk.OpalViews(path,1440);
        if(System.Environment.GetEnvironmentVariable("ATELIER_SEAMS")=="1")
            foreach(int slot in new[]{3,6,StreetIndex.Empire,StreetIndex.Portico})
                new SkinAudit().Check(walk,slot);
    }

    public static void AtelierBake(){
        var scene=EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        AssembleAtelier(walk,true);
        AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene))throw new IOException("Atelier scene save failed");
        Debug.Log("ATELIER saved "+scenePath);
        WindowSurvey();
        StalkerSurvey();
    }
}
