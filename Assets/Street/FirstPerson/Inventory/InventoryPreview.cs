using UnityEngine;
using UnityEngine.Rendering;
using A=StreetSidearm;
using M=UnityEngine.Matrix4x4;
using Q=UnityEngine.Quaternion;
using V=UnityEngine.Vector3;

public partial class Walk {
    readonly RenderTexture[] itemIcons=new RenderTexture[ItemCount];
    Material previewFinish;
    CommandBuffer previewDraw;

    bool PreviewStudio(){
        if(previewFinish)return true;
        var shader=Resources.Load<Shader>("InventoryPreview");
        if(!shader||!shader.isSupported){Debug.LogError("Missing inventory preview shader");return false;}
        previewFinish=new Material(shader){name="Inventory • studio",hideFlags=HideFlags.HideAndDontSave};
        StreetSidearm.ApplyFinish(previewFinish);
        previewDraw=new CommandBuffer{name="Inventory • item portrait"};
        return true;
    }

    // One shared depth buffer, released after opening the pack. Keep only
    // downsampled hardware images for the repeated GUI draws.
    void PrepareIcons(){
        if(cargo==null||sidearm==null||respirator==null||!PreviewStudio())return;
        const int size=192;
        RenderTexture scratch=null,previous=RenderTexture.active;
        try{
            for(int id=0;id<ItemCount;id++){
                if(id==FilterSlot)continue;
                var icon=itemIcons[id];
                if(icon&&icon.IsCreated())continue;
                if(!icon)itemIcons[id]=icon=new RenderTexture(size,size,0,RenderTextureFormat.ARGB32){
                    name="Inventory • slot "+id,hideFlags=HideFlags.HideAndDontSave,
                    filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,
                    useMipMap=false,autoGenerateMips=false
                };
                if(!icon.Create())continue;
                if(!scratch){
                    scratch=RenderTexture.GetTemporary(2*size,2*size,24,RenderTextureFormat.ARGB32);
                    scratch.filterMode=FilterMode.Bilinear;
                }
                DrawItemPortrait(scratch,id);
                Graphics.Blit(scratch,icon);
            }
        }finally{
            if(scratch){
                RenderTexture.active=previous;
                previewDraw.Clear();
                RenderTexture.ReleaseTemporary(scratch);
            }
        }
    }
    Texture IconFor(int id)=>id==FilterSlot?maskArt:id>=0&&id<itemIcons.Length?itemIcons[id]:null;

    // The displayed parts are the original meshes, in centimetres. Their pose
    // belongs only to this command buffer, even if a parcel is mid-transfer.
    void DrawItemPortrait(RenderTexture target,int id){
        if(id==CoreSlot){
            // Render the real relay, including the metal and normal maps.
            // The studio camera never inherits the street's rain or film.
            var box=relay.mesh.bounds;
            float span=1.25f*Mathf.Max(box.size.x,Mathf.Max(box.size.y,box.size.z));
            M lensCore=M.Ortho(-span*.5f,span*.5f,-span*.5f,span*.5f,.1f,2);
            M view=M.Translate(V.back)*M.Rotate(Q.Euler(13,-22,-9))*M.Translate(-box.center);
            var paint=new MaterialPropertyBlock();
            paint.SetMatrix("_Portrait",GL.GetGPUProjectionMatrix(lensCore,true));
            paint.SetFloat("_Studio",1);
            previewDraw.Clear();
            previewDraw.SetRenderTarget(target);
            previewDraw.ClearRenderTarget(true,true,Color.clear);
            previewDraw.DrawMesh(relay.mesh,view,relay.finish,0,3,paint);
            Graphics.ExecuteCommandBuffer(previewDraw);
            return;
        }
        bool mag=id==Magazine;
        // The pistol meshes have oversized bounds for the viewmodel animation.
        // Centre on each physical object and keep magnification fixed for
        // the hardware cells. The virtual lens looks along -Z, as in the wrist rig.
        bool open=id==Receiver&&cargo.slideLocked;
        V pivot=mag?ParcelPivot(Magazine):
            new V(0,cargo.Complete?-5.04f:-4.82f,open?-3.72f:-4.93f);
        float half=mag?7.29f:open?15.25f:13.59f;
        float tilt=mag?18:9,turn=mag?129:108,roll=mag?-16:-8;
        Q pose=Q.AngleAxis(roll,V.forward)*Q.AngleAxis(tilt,V.right)*Q.AngleAxis(turn,V.up);
        M model=M.Rotate(pose)*M.Translate(-pivot);
        const float distance=94;
        M lens=M.Perspective(2*Mathf.Atan(half/distance)*Mathf.Rad2Deg,1,45,150);
        previewFinish.SetMatrix("_Portrait",GL.GetGPUProjectionMatrix(lens,true)*M.Translate(V.back*distance));
        previewFinish.SetFloat("_EyeDistance",distance);
        previewFinish.SetFloat("_MaskFinish",0);
        var cmd=previewDraw;
        cmd.Clear();
        cmd.SetRenderTarget(target);
        cmd.ClearRenderTarget(true,true,Color.clear);
        {
            void Part(int index,M poseMatrix)=>cmd.DrawMesh(sidearm.parts[index],poseMatrix,previewFinish,0,0);
            if(!mag){
                Part(A.Frame,model);
                Part(A.Trigger,model);
                Part(A.Hammer,model);
                Part(A.Slide,open?model*M.Translate(V.forward*3.55f):model);
            }
            if(mag||cargo.Complete){
                M seat=mag?model:model*M.TRS(A.Well,A.Cant,V.one);
                Part(A.Mag,seat);
                if(cargo.rounds>0)Part(A.Round,seat);
            }
        }
        Graphics.ExecuteCommandBuffer(cmd);
    }
    void ReleaseItemPreview(){
        previewDraw?.Release();
        previewDraw=null;
        for(int id=0;id<itemIcons.Length;id++){
            var icon=itemIcons[id];
            if(icon){icon.Release();Destroy(icon);}
            itemIcons[id]=null;
        }
        if(previewFinish)Destroy(previewFinish);
        previewFinish=null;
    }
}
