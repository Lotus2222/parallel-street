using UnityEngine;

// Reflect only the above-water half of the city and the gorge. The water layer
// is excluded from the mirror camera to prevent feedback and double tinting.
[ExecuteAlways, DisallowMultipleComponent]
public sealed class GorgeWater : MonoBehaviour {
    public const float Level=-7.84f;
    Camera mirror;
    RenderTexture view;
    Renderer surface;
    MaterialPropertyBlock properties;
    bool busy;
    public bool Reflections=true;
    public bool Pavement;
    public bool HasView=>view&&view.IsCreated();
    void OnWillRenderObject(){
        var src=Camera.current;
        if(busy||!src||!src.TryGetComponent<Contact>(out var contact))return;
        // The settings carousel renders every street, then restores the camera
        // behind its frozen card. Leave mirrors unallocated on both passes.
        if(contact.player&&contact.player.GorgeMenuPreview){
            ReleaseView();return;
        }
        bool outOfView=!Pavement&&(src.transform.forward.z<-.68f);
        if(!Reflections||outOfView||src.transform.position.y<Level+.05f){
            if(surface)surface.SetPropertyBlock(null);
            return;
        }
        if(!mirror){
            var go=new GameObject(Pavement?"Lane reflection":"Reservoir reflection",typeof(Camera)){hideFlags=HideFlags.HideAndDontSave};
            mirror=go.GetComponent<Camera>();mirror.enabled=false;
            surface=GetComponent<Renderer>();
            properties=new MaterialPropertyBlock();
            view=new RenderTexture(Pavement?640:896,Pavement?360:504,24,RenderTextureFormat.ARGB32){
                name=Pavement?"Shallow puddles":"Yangtze",useMipMap=true,autoGenerateMips=true,hideFlags=HideFlags.HideAndDontSave,
                wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear
            };
            view.Create();
        }
        bool invert=GL.invertCulling;
        busy=true;
        try{
            mirror.CopyFrom(src);mirror.enabled=false;
            mirror.cullingMask=StreetReflection.Layers((src.cullingMask&~((1<<4)|(1<<28))));
            mirror.depthTextureMode=DepthTextureMode.None;
            mirror.allowMSAA=false;mirror.allowHDR=false;
            mirror.useOcclusionCulling=false;mirror.targetTexture=view;
            var flip=Matrix4x4.identity;
            var axis=Pavement?new Vector3(0,1,.072f).normalized:Vector3.up;
            float plane=Pavement?0:Level;
            for(int j=0;j<3;j++)for(int k=0;k<3;k++)flip[j,k]-=2*axis[j]*axis[k];
            flip.SetColumn(3,new Vector4(2*plane*axis.x,2*plane*axis.y,2*plane*axis.z,1));
            var m=src.worldToCameraMatrix*flip;
            var loc=flip.MultiplyPoint3x4(src.transform.position);
            mirror.transform.SetPositionAndRotation(loc,Quaternion.LookRotation(flip.MultiplyVector(src.transform.forward),-flip.MultiplyVector(src.transform.up)));
            mirror.worldToCameraMatrix=m;
            Vector3 normal=m.MultiplyVector(axis).normalized;
            var point=m.MultiplyPoint3x4(axis*(plane+.013f));
            mirror.projectionMatrix=src.CalculateObliqueMatrix(new Vector4(normal.x,normal.y,normal.z,-Vector3.Dot(normal,point)));
            GL.invertCulling=!invert;
            mirror.Render();
            properties.SetTexture("_GorgeView",view);
            properties.SetFloat("_GorgeReady",1);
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
    void OnDisable()=>ReleaseView();
    void ReleaseView(){
        if(surface)surface.SetPropertyBlock(null);
        if(mirror){mirror.targetTexture=null;Drop(mirror.gameObject);mirror=null;}
        if(view){view.Release();Drop(view);view=null;}
    }
}
