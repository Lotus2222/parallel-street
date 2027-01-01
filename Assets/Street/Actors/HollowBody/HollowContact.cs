using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public sealed partial class HollowBody {
    readonly V[] shadowPts=new V[5*25];
    readonly Color32[] shade=new Color32[5*25];
    Material contact;
    Mesh patch;
    GameObject footprint;
    // The body and the contact patch must leave on the same front.
    internal void SetReleaseSphere(Vector4 sphere,Vector4 band){
        skin.SetVector("_ReleaseSphere",sphere);
        contact.SetVector("_ReleaseSphere",sphere);
        skin.SetVector("_ReleaseBand",band);
        contact.SetVector("_ReleaseBand",band);
    }
    void PrepareContact(){
        footprint=new GameObject("Floor contact");footprint.transform.SetParent(root,false);
        patch=new Mesh{name="Weighted contact"};patch.MarkDynamic();
        var tris=new int[5*24*3];
        for(int n=0;n<5;n++)for(int j=0;j<24;j++){
            int k=(n*24+j)*3;tris[k]=25*n;tris[k+1]=25*n+j+1;tris[k+2]=25*n+(j+1)%24+1;
        }
        patch.vertices=shadowPts;patch.triangles=tris;
        footprint.AddComponent<MeshFilter>().sharedMesh=patch;
        contact=new Material(Resources.Load<Shader>("WindowVeil/Occlusion"));
        var renderer=footprint.AddComponent<MeshRenderer>();renderer.sharedMaterial=contact;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
    }
    public void Contact(float slope,float strength,float crawl=0){
        if(strength<.02f){footprint.SetActive(false);return;}
        footprint.SetActive(true);
        V center=root.position;
        for(int j=0;j<5;j++){
            V at=j==2?center:j>=3?Hand(j-3)+root.forward*.084f:joints[ankle[j]].TransformPoint(0,0,.05f);
            float high=j==2?0:Max(0,at.y-center.y-.106f);
            float r=j==2?.54f:.157f+high*.37f;
            shade[25*j]=new Color(0,0,0,(j==2?.37f:.62f)*strength*(j>=3?crawl:1)*Clamp01(1-high*2.6f));
            for(int k=0;k<25;k++){
                float a=tau*k/24f;
                V p=at;
                if(k>0)p+=root.right*(r*Sin(a))+root.forward*(r*Cos(a)*(j==2?.91f:1.47f));
                p.y=center.y+.009f+slope*(p.z-center.z);
                shadowPts[25*j+k]=root.InverseTransformPoint(p);
            }
        }
        patch.vertices=shadowPts;patch.colors32=shade;patch.RecalculateBounds();
    }
}
