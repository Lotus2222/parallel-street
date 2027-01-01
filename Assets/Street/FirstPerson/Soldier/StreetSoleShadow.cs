using UnityEngine;
using UnityEngine.Rendering;

internal sealed partial class SoldierRig {
    // Contact centres in the original ankle frames. EARTH-1's left boot
    // turns out farther than the right. Both versions share these pads.
    static Vector3 HeelPad(int foot)=>foot==0?new Vector3(-.008f,-.148f,-.042f):new Vector3(.021f,-.148f,-.032f);
    static Vector3 ToePad(int foot)=>foot==0?new Vector3(.084f,-.147f,.147f):new Vector3(-.011f,-.147f,.167f);
    internal bool SolePads(Vector4[] heels,Vector4[] toes,Vector4[] planes){
        if(!wasGrounded)return false;
        bool visible=false;
        for(int i=0;i<2;i++){
            var ankle=bones[Side(i==0?1:-1)+Boot];
            var n=root.TransformVector(grounds[i]).normalized;
            if(n.y<.6f)n=Vector3.up;
            Vector3 floor=ankle.position;
            floor.y=root.position.y+heights[i];
            Vector3 heel=ankle.TransformPoint(HeelPad(i));
            Vector3 toe=ankle.TransformPoint(ToePad(i));
            heels[i]=Pad(heel,floor,n);
            toes[i]=Pad(toe,floor,n);
            planes[i]=n;
            visible|=Mathf.Min(heels[i].w,toes[i].w)<.115f;
        }
        return visible;
    }
    static Vector4 Pad(Vector3 point,Vector3 floor,Vector3 normal){
        float h=Vector3.Dot(point-floor,normal);
        point-=normal*h;
        return new Vector4(point.x,point.y,point.z,Mathf.Max(0,h));
    }
}

public partial class Walk {
    readonly Vector4[] padHeels=new Vector4[2],padToes=new Vector4[2],padNormals=new Vector4[2];
    MeshRenderer soleShade;
    Mesh solePatch;
    Material soleFinish;

    void UpdateSoleShadow(){
        if(onStool||soldierRig==null||!soldierRig.SolePads(padHeels,padToes,padNormals)){
            if(soleShade)soleShade.enabled=false;
            return;
        }
        if(!soleShade){
            // Two quads in one draw. The first-person layer is already
            // excluded from the water and equipment portrait cameras.
            var shader=Resources.Load<Shader>("SoleShadow");
            if(!shader||!shader.isSupported)return;
            soleFinish=new Material(shader){name="EARTH-1 • ground contact"};
            solePatch=new Mesh{name="Boot contact patches"};
            var corners=new Vector3[8];
            for(int i=0;i<8;i++)corners[i]=new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,i/4);
            solePatch.vertices=corners;
            solePatch.triangles=new[]{0,1,2,2,1,3,4,5,6,6,5,7};
            solePatch.bounds=new Bounds(Vector3.zero,new Vector3(3,1.6f,3));
            solePatch.UploadMeshData(true);
            var go=new GameObject("EARTH-1 • boot occlusion"){layer=LegsLayer};
            go.transform.SetParent(soldierRoot,false);
            go.AddComponent<MeshFilter>().sharedMesh=solePatch;
            soleShade=go.AddComponent<MeshRenderer>();
            soleShade.sharedMaterial=soleFinish;
            soleShade.shadowCastingMode=ShadowCastingMode.Off;
            soleShade.receiveShadows=false;
            soleShade.lightProbeUsage=LightProbeUsage.Off;
            soleShade.reflectionProbeUsage=ReflectionProbeUsage.Off;
            soleShade.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
        }
        soleFinish.SetVectorArray("_PadHeels",padHeels);
        soleFinish.SetVectorArray("_PadToes",padToes);
        soleFinish.SetVectorArray("_PadNormals",padNormals);
        soleShade.enabled=true;
    }
    void ReleaseSoleShadow(){
        if(soleShade)Destroy(soleShade.gameObject);
        if(soleFinish)Destroy(soleFinish);
        if(solePatch)Destroy(solePatch);
    }
}
