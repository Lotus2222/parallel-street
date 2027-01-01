using UnityEngine;

// A second, unlit-by-shadows view in the actual plane of the downhill road.
// Its contents include the overhanging signs, windows, train and sky.
[RequireComponent(typeof(Camera))]
public sealed class RainOptics:MonoBehaviour
{
    public Material glow;
    Camera source,mirror;
    RenderTexture wet,water;
    Walk walk;
    void Awake(){
        source=GetComponent<Camera>();
        walk=GetComponentInParent<Walk>();
        GetComponent<Contact>().optics=this;
    }
    void Release(ref RenderTexture view,string slot){
        Shader.SetGlobalTexture(slot,Texture2D.blackTexture);
        if(view){view.Release();Destroy(view);view=null;}
    }
    void OnDisable(){
        Release(ref wet,"_WetImage");Release(ref water,"_WaterImage");
        if(mirror)Destroy(mirror.gameObject);
    }
#if UNITY_EDITOR
    internal void StudyShower(Walk study){
        walk=study;source=study.eye;OnPreCull();
    }
#endif
    void OnPreCull(){
        if(!walk)return;
        walk.RenderDeparture(source);
        float plane=walk.PlazaWater;
        bool morning=walk.InSunrise;
        bool plaza=morning||plane<0&&source.transform.position.z>19&&source.transform.forward.z>-.14f;
        Shader.SetGlobalFloat("_CourtLevel",plaza?plane:0);
        bool summer=walk.InHaifeng||walk.InMoor||walk.InSunshower;
        if(!summer&&!walk.InZone&&!plaza&&!walk.Raining && (!walk.InPatio || Mathf.Abs(source.transform.position.z-38)>16)
            &&(!walk.InSteam || source.transform.position.z<26)
            &&(!walk.InAero || source.transform.position.z<12 || source.transform.forward.z<-.62f))return;
        if(!mirror){
            var g=new GameObject("Rain reflection"){hideFlags=HideFlags.HideAndDontSave};
            mirror=g.AddComponent<Camera>();mirror.enabled=false;
        }
        // Give nearby boots, fingers and armour trim enough samples without
        // changing target sizes (or allocating a new buffer) as pitch changes.
        int w=Mathf.Clamp(walk.Raining?source.pixelWidth*2/3:source.pixelWidth/2,320,walk.Raining?1408:1024);
        int h=Mathf.Max(180,Mathf.RoundToInt(w/source.aspect));
        if(morning){
            // The water wraps the long western quay as well as its lower end.
            Reflect(ref water,"_WaterImage",Vector3.up,plane,source.cullingMask&~(1<<28),w,h,12);
            return;
        }
        if(walk.InSunshower){
            Reflect(ref wet,"_WetImage",new Vector3(0,1,.072f).normalized,0,source.cullingMask&~((1<<28)|(1<<29)),w,h,11);
            return;
        }
        if(walk.InMoor){
            var pos=source.transform.position;
            bool nearRoad=pos.z<67&&Mathf.Abs(pos.x)<12;
            bool stream=pos.z>19&&pos.z<87;
            int mask=source.cullingMask&~((1<<28)|(1<<29));
            if(nearRoad)Reflect(ref wet,"_WetImage",new Vector3(0,1,.072f).normalized,0,mask,w,h,9);
            if(stream)Reflect(ref water,"_WaterImage",Vector3.up,FellGround.Level(walk.Squall),mask,w,h,10);
            Shader.SetGlobalVector("_FellViews",new Vector4(nearRoad?1:0,stream?1:0,0,0));
            return;
        }
        if(summer){
            // The lane falls 72 mm per metre, and flattens at the crossing.
            // The horizontal plane is only needed as we approach the junction.
            var eye=source.transform;
            int mask=source.cullingMask&~(1<<28);
            bool junction=eye.position.z>29f && eye.forward.z>-.72f;
            bool slope=eye.position.z<51.36f || eye.forward.z<.57f || eye.forward.y<-.56f;
            if(junction)Reflect(ref water,"_WaterImage",Vector3.up,-3.757f,mask,w,h,8);
            if(slope)Reflect(ref wet,"_WetImage",new Vector3(0,1,.072f).normalized,0,mask,w,h,7);
            Shader.SetGlobalVector("_HFViews",new Vector4(slope?1:0,junction?1:0,0,0));
            return;
        }
        if(walk.InZone){
            // Two basins. Reflections of the standing water between the rails use the
            // grade of the street. The flooded lowland has its own horizontal waterline.
            if(plaza)Reflect(ref water,"_WaterImage",Vector3.up,plane,source.cullingMask&~(1<<28),w,h,6);
            if(source.transform.position.z<49.9f||source.transform.forward.z<.66f)
                Reflect(ref wet,"_WetImage",new Vector3(0,1,.072f).normalized,0,source.cullingMask&~(1<<28),w,h,1);
            return;
        }
        if(plaza){
            Reflect(ref water,"_WaterImage",Vector3.up,plane,source.cullingMask&~(1<<28),w,h,6);
            return;
        }
        if(walk.InAero){
            Reflect(ref water,"_WaterImage",Vector3.up,Walk.LakeLevel,1<<30,w,h,5);
            return;
        }
        if(walk.InSteam){
            Reflect(ref water,"_WaterImage",Vector3.up,Walk.LockLevel,source.cullingMask&~((1<<28)|(1<<29)),w,h,4);
            return;
        }
        if(walk.InPatio){
            Reflect(ref water,"_WaterImage",Vector3.up,Walk.BasinLevel,source.cullingMask&~((1<<28)|(1<<29)),w,h,3);
            return;
        }
        if(source.transform.position.z>30 && source.transform.forward.z>-.36f)
            Reflect(ref water,"_WaterImage",Vector3.up,-12.23f,1<<30,w,h,2);
        Reflect(ref wet,"_WetImage",new Vector3(0,1,.072f).normalized,0,source.cullingMask&~((1<<28)|(1<<29)),w,h,1);
    }
    void Reflect(ref RenderTexture view,string slot,Vector3 n,float level,int mask,int w,int h,int pass){
        if(!view||view.width!=w||view.height!=h){
            Release(ref view,slot);
            view=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32){name=slot,useMipMap=true,autoGenerateMips=true,
                filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp};
            view.Create();
        }
        mirror.CopyFrom(source);
        mirror.enabled=false;
        mirror.cullingMask=StreetReflection.Layers(mask);
        mirror.depthTextureMode=DepthTextureMode.None;
        mirror.allowMSAA=false;mirror.useOcclusionCulling=false;
        mirror.targetTexture=view;
        var reflection=Matrix4x4.identity;
        for(int i=0;i<3;i++)for(int j=0;j<3;j++)reflection[i,j]-=2*n[i]*n[j];
        reflection.SetColumn(3,new Vector4(2*level*n.x,2*level*n.y,2*level*n.z,1));
        mirror.transform.position=reflection.MultiplyPoint(source.transform.position);
        mirror.worldToCameraMatrix=source.worldToCameraMatrix*reflection;
        mirror.projectionMatrix=source.projectionMatrix;
        Shader.SetGlobalTexture(slot,Texture2D.blackTexture);
        Shader.SetGlobalFloat("_BelowStreet",pass);
        try{mirror.Render();}
        finally{
            Shader.SetGlobalFloat("_BelowStreet",0);
            Shader.SetGlobalTexture(slot,view);
            mirror.targetTexture=null;
        }
    }
    public void Finish(RenderTexture src,RenderTexture dest,Material grade){
        int w=Mathf.Max(1,src.width/4),h=Mathf.Max(1,src.height/4);
        var a=RenderTexture.GetTemporary(w,h,0);
        var b=RenderTexture.GetTemporary(w,h,0);
        var c=RenderTexture.GetTemporary(Mathf.Max(1,w/3),Mathf.Max(1,h/3),0);
        a.filterMode=b.filterMode=c.filterMode=FilterMode.Bilinear;
        Graphics.Blit(src,a,glow,0);
        Graphics.Blit(a,b,glow,1);Graphics.Blit(b,a,glow,1);
        Graphics.Blit(a,c,glow,1);Graphics.Blit(c,b,glow,1);
        grade.SetTexture("_Veil",a);grade.SetTexture("_Halo",b);
        Graphics.Blit(src,dest,grade);
        RenderTexture.ReleaseTemporary(c);RenderTexture.ReleaseTemporary(b);RenderTexture.ReleaseTemporary(a);
    }
}
