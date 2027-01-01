using UnityEngine;
using UnityEngine.Rendering;

public partial class Walk {
    // Layer 27 is reserved for the figure in planar mirrors. Its twin is
    // visible to the sun on the normal street layer but never writes eye depth.
    internal const int SoldierLayer=27, SoldierBit=1<<SoldierLayer;
    Transform soldierRoot;
    // A renderer's skinning buffers can survive until the end of a frame.
    // Switch enabled pairs instead of replacing differently sized geometry.
    readonly SkinnedMeshRenderer[] mirrors=new SkinnedMeshRenderer[2],shadows=new SkinnedMeshRenderer[2];
    SkinnedMeshRenderer soldierMirror=>mirrors[MaskWorn?1:0];
    SkinnedMeshRenderer soldierShadow=>shadows[MaskWorn?1:0];
    SoldierRig soldierRig;
    readonly Mesh[] uniforms=new Mesh[2];
    readonly Material[] cloth=new Material[2];
    void PrepareSoldier(){
        eye.cullingMask=(eye.cullingMask|LegsBit)&~(SoldierBit|(1<<StudioLayer));
        soldierRoot=new GameObject("EARTH-1 • field body").transform;
        soldierRoot.SetParent(transform,false);
        soldierRoot.localScale=new Vector3(-1,1,1);
        soldierRig=new SoldierRig(soldierRoot);
        for(int i=0;i<2;i++){
            string id=i==0?"Open":"Masked";
            var source=Resources.Load<Mesh>("Earth1/"+id);
            uniforms[i]=Instantiate(source);
            soldierRig.Bind(uniforms[i]);
            cloth[i]=Respirator.Surface(id);
        }
        SkinnedMeshRenderer Skin(int i,string label,int layer,ShadowCastingMode mode){
            var obj=new GameObject(label){layer=layer};
            obj.transform.SetParent(soldierRoot,false);
            var skin=obj.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=uniforms[i];
            skin.sharedMaterial=cloth[i];
            soldierRig.Apply(skin);
            skin.receiveShadows=false;
            skin.shadowCastingMode=mode;
            skin.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
            return skin;
        }
        var eyeBlock=new MaterialPropertyBlock();
        eyeBlock.SetFloat("_EyeLegs",1);
        for(int i=0;i<2;i++){
            mirrors[i]=Skin(i,"Mirror "+i,SoldierLayer,ShadowCastingMode.Off);
            shadows[i]=Skin(i,"Sun "+i,0,ShadowCastingMode.ShadowsOnly);
            legs[i]=Skin(i,"First person "+i,LegsLayer,ShadowCastingMode.Off);
            legs[i].SetPropertyBlock(eyeBlock);
            soldierRig.BindLegs(legs[i],uniforms[i]);
        }
        DressSoldier();
        SoldierPose(Vector3.zero,0);
    }
    void DressSoldier(){
        if(!soldierRoot)return;
        int suit=MaskWorn?1:0;
        if(inventoryOpen)PaintPortrait(Time.unscaledTime);
        for(int i=0;i<2;i++){
            legs[i].enabled=mirrors[i].enabled=shadows[i].enabled=i==suit;
        }
    }
    void SoldierPose(Vector3 worldVelocity,float dt){
        if(!soldierRoot)return;
        soldierRoot.localRotation=Quaternion.Euler(0,yaw,0);
        var local=Quaternion.Inverse(soldierRoot.rotation)*worldVelocity;
        local.x=-local.x;
        var seat=eye.transform.localPosition-Vector3.up*1.129f;
        seat.y=0;
        soldierRoot.localPosition=(onStool?seat:Vector3.zero)-soldierRoot.localRotation*Vector3.forward*.13f;
        float low=onStool?Mathf.Clamp01((height-eye.transform.localPosition.y)/CrouchDepth):stanceDrop/CrouchDepth;
        soldierRig.Pose(onStool?Vector3.zero:local,low,!jumping&&(onStool||body.isGrounded||gravity>=-2),pitch,dt,sound.FootPhase,gravity);
        FootWater(soldierRig.Sole(1),soldierRig.Sole(-1),soldierRig.strike[0],soldierRig.strike[1],local.magnitude,dt);
        UpdateSoleShadow();
    }
    void ReleaseSoldier(){
        ClearFootWater();
        ReleaseHandLinks();
        ReleaseSoleShadow();
        for(int i=0;i<2;i++){
            if(legs[i])Destroy(legs[i].sharedMesh);
            if(uniforms[i])Destroy(uniforms[i]);
            if(cloth[i])Destroy(cloth[i]);
        }
        if(soldierRoot)Destroy(soldierRoot.gameObject);
    }
}
