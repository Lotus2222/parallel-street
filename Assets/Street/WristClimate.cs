using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public partial class Walk {
    void DressHands(int slot,float dt){
        // The first twelve streets predate Daylight. Use the colours of their skies.
        Color fill=new Color(.86f,.9f,1),sun=new Color(1,.91f,.78f);
        float power=1,rainfall=0,bolt=0;
        if(slot>=StreetIndex.FirstExtra){
            var sky=days[slot-StreetIndex.FirstExtra];
            fill=Color.Lerp(sky.fill,sky.top,.26f);
            sun=sky.sun;
            // Preserve chromaticity but leave some exposure for the eye's adaptation.
            fill=Color.Lerp(fill,Color.white,.32f);
            sun=Color.Lerp(sun,Color.white,.22f);
        }
        switch(slot){
            case Unlisted: fill=new Color(.66f,.72f,.86f);sun=new Color(.96f,.96f,.91f);break;
            case 2: fill=new Color(.73f,.88f,.96f);break;
            case 3: fill=new Color(.64f,.58f,.83f);sun=new Color(1,.58f,.34f);power=.86f;break;
            case 4: fill=new Color(.48f,.61f,.76f);sun=new Color(1,.65f,.38f);power=.53f;rainfall=.98f;break;
            case 5: fill=new Color(.95f,.77f,.8f);break;
            case 6: fill=new Color(.71f,.69f,.63f);sun=new Color(1,.76f,.43f);power=.79f;break;
            case 8: fill=new Color(.7f,.93f,1);break;
            case 9: fill=new Color(.72f,.84f,1);sun=new Color(.79f,.88f,1);break;
            case 10: fill=new Color(.58f,.61f,.78f);sun=new Color(1,.75f,.52f);power=.6f;break;
            case 11: fill=new Color(.62f,.66f,.68f);sun=new Color(1,.8f,.46f);power=.83f;break;
            case StreetIndex.Shaft: power=.54f;break;
            case StreetIndex.Empire: power=.57f;break;
            case StreetIndex.Sunshower: rainfall=.72f;break;
            case StreetIndex.Moor:
                rainfall=Squall;power=Lerp(.98f,.44f,Squall);
                bolt=Lens.flicker?Shader.GetGlobalVector("_FellWeather").z:0;
                break;
        }
        Vector3 light=SunAngle(slot)*Vector3.back;
        wrist.Weather(slot,dt,light,fill,sun*power,rainfall,bolt,CrossingFraction);
    }
}

internal sealed partial class WristRig {
    // Many roofs and awnings are non-colliding scenery. Two tiny orthographic
    // depth maps trace real opaque meshes toward the sun and toward the rain.
    // Reuse them while walking within a 4 m patch, including during camera turns.
    sealed class Cover {
        public RenderTexture map;
        public Matrix4x4 projection;
        public Vector3 centre;
        public int slot;
        public float openness=1;
        const float radius=3.6f;
        const int samples=192;
        int pending;
        public void Trace(Camera probe,Shader shader,int id,Vector3 point,Vector3 incoming,bool rain){
            if(slot==id&&map&&(point-centre).sqrMagnitude<3.24f)return;
            if(!map){
                map=new RenderTexture(samples,samples,16,RenderTextureFormat.RFloat,RenderTextureReadWrite.Linear){
                    name=rain?"Local shelter":"Local sun",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
                map.Create();
            }
            slot=id;centre=point;
            var tr=probe.transform;
            tr.SetPositionAndRotation(point+incoming*47,Quaternion.LookRotation(-incoming,
                Abs(incoming.y)>.99f?Vector3.forward:Vector3.up));
            probe.targetTexture=map;
            probe.orthographicSize=radius;
            probe.aspect=1;
            var save=RenderTexture.active;
            try{probe.RenderWithShader(shader,"RenderType");}
            finally{probe.targetTexture=null;RenderTexture.active=save;}
            projection=Matrix4x4.Scale(new Vector3(.5f/radius,.5f/radius,1f/64))*tr.worldToLocalMatrix;
            if(rain&&SystemInfo.supportsAsyncGPUReadback){
                var anchor=point;
                pending++;
                AsyncGPUReadback.Request(map,0,req=>{
                    pending--;
                    if(!map||slot!=id||centre!=anchor||req.hasError)return;
                    var pixels=req.GetData<float>();
                    int clear=0;
                    for(int j=-4;j<=4;j+=2)for(int i=-4;i<=4;i+=2)
                        if(pixels[(samples/2+j)*samples+samples/2+i]>=46.85f/64)clear++;
                    openness=clear/25f;
                });
            }
        }
        public void Release(){
            // Release is only called when the rig is torn down. No blocking during play.
            if(pending>0)AsyncGPUReadback.WaitAllRequests();
            if(map){map.Release();Object.Destroy(map);map=null;}
        }
    }
    readonly Cover shade=new Cover(),roof=new Cover();
    Camera probe;
    Shader depthPass;
    RenderTexture surroundings;
    Vector3 lastDirection,fromDirection;
    Color fromFill,fromSun,liveFill,liveSun;
    int climateSlot;
    float film,fromFilm,ink,fromInk,water,beads,wetTime;
    Vector2 downGlass;
    internal float RainOpenness=>roof.openness;
    internal float ReadSunForCheck(){
        if(!shade.map)return -1;
        var old=RenderTexture.active;
        var patch=new Texture2D(8,8,TextureFormat.RFloat,false,true);
        try{
            RenderTexture.active=shade.map;
            patch.ReadPixels(new Rect(shade.map.width/2-4,shade.map.height/2-4,8,8),0,0,false);
            patch.Apply(false);
            int clear=0;
            foreach(var px in patch.GetPixels())if(px.r>=46.88f/64)clear++;
            return clear/64f;
        }finally{RenderTexture.active=old;Object.Destroy(patch);}
    }
    internal float Moisture=>water;
    internal float Monochrome=>film;
    public void SampleEnvironment(RenderTexture frame){
        if(!active)return;
        if(!surroundings){
            surroundings=new RenderTexture(64,32,0,RenderTextureFormat.ARGB32){
                name="Street light on receiver",useMipMap=true,autoGenerateMips=true,
                wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
            material.SetTexture("_StreetLight",surroundings);
        }
        var save=RenderTexture.active;
        try{Graphics.Blit(frame,surroundings);}
        finally{RenderTexture.active=save;}
    }
    void ReleaseClimate(){
        if(probe)Object.Destroy(probe.gameObject);
        if(surroundings){surroundings.Release();Object.Destroy(surroundings);}
        shade.Release();roof.Release();
    }
    public void Weather(int slot,float dt,Vector3 light,Color fill,Color key,float rain,float lightning,float passage){
        if(!probe){
            depthPass=Resources.Load<Shader>("WristCover");
            probe=new GameObject("Weather above the hands"){hideFlags=HideFlags.HideAndDontSave}.AddComponent<Camera>();
            probe.enabled=false;probe.orthographic=true;probe.useOcclusionCulling=false;
            probe.allowHDR=false;probe.allowMSAA=false;probe.cullingMask=eye.cullingMask;
            probe.nearClipPlane=.05f;probe.farClipPlane=63.9f;
            probe.clearFlags=CameraClearFlags.SolidColor;probe.backgroundColor=Color.white;
        }
        if(slot!=climateSlot){
            fromDirection=lastDirection;fromSun=liveSun;fromFill=liveFill;
            fromFilm=film;fromInk=ink;climateSlot=slot;
            if(fromDirection.sqrMagnitude<.1f)passage=1;
        }
        // At arm's length the change starts before it reaches the street.
        // Keep the dial legible through the returning echo.
        float k=.48f*Ease(.015f,.152f,passage)+.52f*Ease(.216f,.46f,passage);
        film=Lerp(fromFilm,slot==StreetIndex.Paris?1:0,k);
        ink=Lerp(fromInk,slot==StreetIndex.Expressionism?1:0,k);
        lastDirection=Vector3.Slerp(fromDirection,light,k).normalized;
        liveFill=Color.Lerp(fromFill,fill,k);liveSun=Color.Lerp(fromSun,key,k);
        var t=eye.transform;
        var point=t.position-Vector3.up*.19f;
        if(depthPass&&depthPass.isSupported){
            shade.Trace(probe,depthPass,slot,point,light,false);
            material.SetTexture("_Occluders",shade.map);
            material.SetMatrix("_SunMap",shade.projection);
            if(rain>0){
                Vector3 wind=slot==StreetIndex.Moor?new Vector3(-.35f,1,.17f):new Vector3(.084f,1,.043f);
                roof.Trace(probe,depthPass,slot,point,wind.normalized,true);
                material.SetTexture("_Shelter",roof.map);
                material.SetMatrix("_RainMap",roof.projection);
            }
        }
        float gain=rain*roof.openness*k;
        // Wet weave retains moisture much longer than water on coated glass.
        water=MoveTowards(water,gain,dt*(gain>water?.51f:.061f));
        beads=MoveTowards(beads,gain,dt*(gain>beads?1.11f:.152f));
        wetTime+=dt;
        var basis=t.localToWorldMatrix*Matrix4x4.TRS(new Vector3(0,0,.515f),Quaternion.identity,
                                                     new Vector3(.01f,.01f,-.01f));
        // The face moves with the receiver and the fingertip with its distal joint.
        // Project gravity into glass coordinates so the run-off follows a tilted wrist.
        var rack=world[nodes[crown].parent];
        var x=basis.MultiplyVector(rack.MultiplyVector(Vector3.right)).normalized;
        var y=basis.MultiplyVector(rack.MultiplyVector(Vector3.up)).normalized;
        downGlass=Vector2.Lerp(downGlass,new Vector2(-x.y,-y.y),1-Exp(-12*dt));
        var contact=skin[right+6].MultiplyPoint3x4(new Vector3(16.792f,-3.976f,-.453f));
        var face=rack.MultiplyPoint3x4(new Vector3(-.604f,.116f,1.042f));
        material.SetVector("_Tip",contact);
        material.SetVector("_GlassOrigin",face);
        material.SetVector("_GlassDown",downGlass);
        material.SetMatrix("_HandWorld",basis);
        material.SetVector("_KeyDirection",lastDirection);
        material.SetColor("_SkyTint",liveFill);
        material.SetColor("_KeyTint",liveSun);
        material.SetVector("_Weather",new Vector4(water,beads,rain*k,lightning));
        material.SetVector("_Emulsion",new Vector4(film,ink,wetTime,k));
    }
}
