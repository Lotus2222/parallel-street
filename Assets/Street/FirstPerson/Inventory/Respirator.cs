using UnityEngine;

// A single mesh and material, shared by the street renderer and the wrist
// command buffer. Meshes arrive either in metres or in hand-rig centimetres.
internal class LooseModel {
    internal readonly Mesh mesh;
    internal readonly Material finish;
    internal readonly Transform item;
    internal readonly float scale;
    internal Matrix4x4 grip;

    internal static Material Surface(string id){
        var m=new Material(Resources.Load<Shader>("Respirator")){name="Street • "+id};
        string asset=id.Contains("/")?id:"Earth1/"+id;
        m.mainTexture=Resources.Load<Texture2D>(asset+"_Albedo");
        m.SetTexture("_BumpMap",Resources.Load<Texture2D>(asset+"_Normal"));
        m.SetTexture("_Metal",Resources.Load<Texture2D>(asset+"_MetallicSmoothness"));
        return m;
    }
    internal LooseModel(string asset,string label,float metresPerUnit){
        mesh=Resources.Load<Mesh>(asset);
        finish=Surface(asset);
        scale=metresPerUnit;
        item=new GameObject(label).transform;
        item.gameObject.SetActive(false);
        item.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        item.gameObject.AddComponent<MeshRenderer>().sharedMaterial=finish;
        item.localScale=Vector3.one*scale;
    }
    internal void Release(){
        if(item)Object.Destroy(item.gameObject);
        Object.Destroy(finish);
    }
}

internal sealed class Respirator:LooseModel {
    internal Respirator():base("Earth1/Respirator","79   Magnetic half mask",.01f){}
}