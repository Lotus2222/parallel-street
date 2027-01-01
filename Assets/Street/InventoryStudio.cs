using UnityEngine;
using UnityEngine.Rendering;

public partial class Walk {
    const int StudioLayer=26;
    Camera studioCamera;
    SoldierRig studioRig;
    Transform studioFigure;
    readonly SkinnedMeshRenderer[] studioSkins=new SkinnedMeshRenderer[2];
    RenderTexture studioImage;
    float lastPortrait=-1;
    int lastSuit=-1;
    void OpenStudio(){
        if(!studioCamera){
            var go=new GameObject("Equipment • preview");
            studioCamera=go.AddComponent<Camera>();studioCamera.enabled=false;
            studioCamera.cullingMask=1<<StudioLayer;
            studioCamera.clearFlags=CameraClearFlags.SolidColor;
            studioCamera.backgroundColor=Color.clear;
            studioCamera.orthographic=true;studioCamera.orthographicSize=.938f;
            studioCamera.nearClipPlane=.1f;studioCamera.farClipPlane=8;
            studioCamera.useOcclusionCulling=false;studioCamera.allowHDR=false;
            studioFigure=new GameObject("Equipment • pose").transform;
            studioFigure.position=Vector3.down*400;
            studioFigure.localScale=new Vector3(-1,1,1);
            studioRig=new SoldierRig(studioFigure);
            Vector3 target=studioFigure.position+Vector3.up*.894f;
            go.transform.position=target+new Vector3(-1.29f,.19f,3.9f);
            go.transform.LookAt(target);
            var studioBlock=new MaterialPropertyBlock();
            studioBlock.SetFloat("_Studio",1f);
            for(int i=0;i<2;i++){
                var obj=new GameObject("Uniform "+i){layer=StudioLayer};
                obj.transform.SetParent(studioFigure,false);
                var skin=studioSkins[i]=obj.AddComponent<SkinnedMeshRenderer>();
                skin.sharedMesh=uniforms[i];skin.sharedMaterial=cloth[i];
                skin.SetPropertyBlock(studioBlock);
                studioRig.Apply(skin);
                skin.receiveShadows=false;skin.shadowCastingMode=ShadowCastingMode.Off;
            }
        }
        studioImage=RenderTexture.GetTemporary(512,1024,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,2);
        studioImage.filterMode=FilterMode.Bilinear;
        studioCamera.targetTexture=studioImage;
        studioCamera.aspect=.5f;
        studioFigure.gameObject.SetActive(true);
        lastSuit=-1;PaintPortrait(Time.unscaledTime);
    }
    void PaintPortrait(float time){
        if(!studioImage)return;
        int next=MaskWorn?1:0;
        if(lastSuit==next&&Mathf.Abs(time-lastPortrait)<1f/36)return;
        lastPortrait=time;lastSuit=next;
        for(int i=0;i<2;i++)studioSkins[i].enabled=i==next;
        studioRig.Portrait(time);
        studioCamera.Render();
    }
    void CloseStudio(){
        if(studioFigure)studioFigure.gameObject.SetActive(false);
        if(studioCamera)studioCamera.targetTexture=null;
        if(studioImage)RenderTexture.ReleaseTemporary(studioImage);
        studioImage=null;
    }
    void DisposeStudio(){
        CloseStudio();
        if(studioCamera)Destroy(studioCamera.gameObject);
        if(studioFigure)Destroy(studioFigure.gameObject);
        if(packGlass)Destroy(packGlass);
    }
}
