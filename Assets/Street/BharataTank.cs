using UnityEngine;

// Owned only by the tank mesh. A clipped, reduced-resolution mirror camera
// includes the temple, steps and foliage as the viewer walks along the coping.
[ExecuteAlways, DisallowMultipleComponent]
public sealed class BharataTank : MonoBehaviour {
    public const float Level=-5.493f;
    Camera mirror;
    RenderTexture view;
    Renderer surface;
    MaterialPropertyBlock properties;
    bool busy;
    public bool HasView=>view&&view.IsCreated();
    void OnWillRenderObject(){
        var src=Camera.current;
        if(busy||!src||!src.GetComponent<Contact>()||src.transform.position.z<23||src.transform.position.y<Level+.05f)return;
        if(!mirror){
            var go=new GameObject("Lotus pool reflection",typeof(Camera)){hideFlags=HideFlags.HideAndDontSave};
            mirror=go.GetComponent<Camera>();mirror.enabled=false;
            surface=GetComponent<Renderer>();
            properties=new MaterialPropertyBlock();
            view=new RenderTexture(768,432,24,RenderTextureFormat.ARGB32){
                name="Bharata tank",hideFlags=HideFlags.HideAndDontSave,
                useMipMap=true,autoGenerateMips=true,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear
            };
            view.Create();
        }
        bool invert=GL.invertCulling;
        busy=true;
        try{
            mirror.CopyFrom(src);mirror.enabled=false;
            mirror.cullingMask=StreetReflection.Layers(mirror.cullingMask);
            mirror.depthTextureMode=DepthTextureMode.None;
            mirror.allowMSAA=false;mirror.allowHDR=false;
            mirror.useOcclusionCulling=false;mirror.targetTexture=view;
            var flip=Matrix4x4.identity;
            flip.m11=-1;flip.m13=2*Level;
            var m=src.worldToCameraMatrix*flip;
            var loc=flip.MultiplyPoint3x4(src.transform.position);
            mirror.transform.SetPositionAndRotation(loc,Quaternion.LookRotation(flip.MultiplyVector(src.transform.forward),-flip.MultiplyVector(src.transform.up)));
            mirror.worldToCameraMatrix=m;
            Vector3 normal=m.MultiplyVector(Vector3.up).normalized;
            var point=m.MultiplyPoint3x4(Vector3.up*(Level+.013f));
            mirror.projectionMatrix=src.CalculateObliqueMatrix(new Vector4(normal.x,normal.y,normal.z,-Vector3.Dot(normal,point)));
            GL.invertCulling=!invert;
            mirror.Render();
            properties.SetTexture("_TankView",view);
            properties.SetFloat("_TankReady",1);
            surface.SetPropertyBlock(properties);
        }finally{
            GL.invertCulling=invert;
            busy=false;
        }
    }
    static void Drop(Object thing){
        if(Application.isPlaying)Destroy(thing);
        else DestroyImmediate(thing);
    }
    void OnDisable(){
        if(surface)surface.SetPropertyBlock(null);
        if(mirror){mirror.targetTexture=null;Drop(mirror.gameObject);mirror=null;}
        if(view){view.Release();Drop(view);view=null;}
    }
}
