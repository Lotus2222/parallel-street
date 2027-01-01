using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;

public partial class Walk {
    // One snapshot of real scene depth includes the arcade, the bus and
    // mullions even where the walkable slope only has a perimeter collider.
    const int eyeW=512,eyeH=288;
    Material veilPost,veilSkin;
    HollowBody puppet;
    Transform tenant;
    RenderTexture viewDepth;
    Texture2D readDepth;
    float[] distanceMap;
    Matrix4x4 sampleView;
    float sampleAspect,sampleFov,depthAge,depthWait;
    int depthWorld,revision;
    bool depthBusy;
    int lastDress;
    void PrepareVeil(){
        if(veilPost)return;
        veilPost=new Material(Resources.Load<Shader>("WindowVeil/Sight"));
        veilSkin=new Material(Resources.Load<Shader>("WindowVeil/Tenant"));
        puppet=new HollowBody(veilSkin);tenant=puppet.root;
        sound.WarmVoice();
        distanceMap=new float[eyeW*eyeH];
        viewDepth=new RenderTexture(eyeW,eyeH,0,RenderTextureFormat.RFloat,RenderTextureReadWrite.Linear);
        viewDepth.Create();
        LoadSites();FitSites();BindLiftWindow();upper=PassageAir.Read(Worlds);
    }
    void CloseVeil(){
        if(liftCarrier)liftCarrier.LiftMoved-=FollowLift;
        revision++;
        puppet?.Release();
        if(veilSkin)Destroy(veilSkin);if(veilPost)Destroy(veilPost);
        if(viewDepth){viewDepth.Release();Destroy(viewDepth);}
        ShutRoom();
        if(room)Destroy(room.gameObject);
        if(readDepth)Destroy(readDepth);
    }
    void HideVeil(){
        if(tenant)tenant.gameObject.SetActive(false);
        if(veilSkin&&veilSkin.IsKeywordEnabled("PANE_VIEW"))veilSkin.DisableKeyword("PANE_VIEW");
        if(!vacantRoom||previewVeil)ShutRoom();
        puppet?.Relax();
    }
    void ClearView(){
        revision++;depthWorld=0;depthWait=0;depthAge=10;focusTime=0;tracked=false;
    }
    bool Snapshot=>depthWorld==World&&depthAge<.27f;
    public void SampleStreet(RenderTexture src){
        if(!veilPost||(!veilTest&&proof)||quiet<Grace||settingsOpen||falling||previewVeil||!isActiveAndEnabled||
           Refuge(World)||depthBusy||depthWait>0||(!proof&&(!Application.isFocused||Cursor.lockState!=CursorLockMode.Locked)))return;
        if(chapter==Beat.Rush||chapter==Beat.Leap||chapter==Beat.Hook||chapter==Beat.Torn||chapter==Beat.Wait&&timer>.25f&&!StudyingPane)return;
        int token=revision,w=World;
        var pose=eye.transform.worldToLocalMatrix;
        var origin=eye.transform.position;var forward=eye.transform.forward;
        float slope=Mathf.Tan(eye.fieldOfView*Mathf.Deg2Rad*.5f);
        float aspect=(float)src.width/src.height;
        var old=RenderTexture.active;
        Graphics.Blit(src,viewDepth,veilPost,0);
        RenderTexture.active=old;
        depthWait=.073f;
        void Mark(){
            sampleView=pose;sampleFov=slope;sampleAspect=aspect;depthWorld=w;depthAge=0;
            depthEye=origin;depthDirection=forward;
        }
        if((!proof||asyncVeilTest)&&SystemInfo.supportsAsyncGPUReadback&&!forceRead){
            depthBusy=true;
            AsyncGPUReadback.Request(viewDepth,0,request=>{
                if(!this)return;
                depthBusy=false;
                if(request.hasError){forceRead=true;return;}
                if(token!=revision)return;
                request.GetData<float>().CopyTo(distanceMap);Mark();
            });
        }else{
            if(!readDepth)readDepth=new Texture2D(eyeW,eyeH,TextureFormat.RFloat,false,true);
            RenderTexture.active=viewDepth;
            readDepth.ReadPixels(new Rect(0,0,eyeW,eyeH),0,0,false);
            readDepth.GetRawTextureData<float>().CopyTo(distanceMap);
            RenderTexture.active=old;Mark();
        }
    }
    bool forceRead;
    public bool Shredding=>chapter==Beat.Torn&&!previewVeil&&!settingsOpen&&!falling&&!Refuge(World);
    public void Rip(RenderTexture from,RenderTexture to){
        veilPost.SetFloat("_Cut",timer);
        Graphics.Blit(from,to,veilPost,1);
    }
    // For a masked occupant compare each probe to the original glass,
    // just as the material does. Geometry in front still blocks the ray.
    bool AtGlass(V p){
        V dir=p-depthEye;
        float front=V.Dot(depthEye-visitor.foot,visitor.normal);
        float along=-V.Dot(dir,visitor.normal);
        if(front<.23f||along<.001f)return false;
        V at=depthEye+dir*(front/along);
        V local=room.InverseTransformPoint(at);
        if(Mathf.Abs(local.x)>=visitor.span*.5f-.025f||local.y<.022f||local.y>visitor.rise-.019f)return false;
        // At shallow angles a single texel spans appreciable depth.
        // Intersect the sampled texel centre with the glass, instead of
        // comparing that texel to a different ray through the cheek.
        V view=sampleView.MultiplyPoint3x4(p);
        if(view.z<.1f)return false;
        float x=.5f*(1+view.x/(view.z*sampleFov*sampleAspect));
        float y=.5f*(1+view.y/(view.z*sampleFov));
        int u=Mathf.FloorToInt(x*eyeW),v=Mathf.FloorToInt(y*eyeH);
        if((uint)u>=eyeW||(uint)v>=eyeH)return false;
        V ray=new V(((u+.5f)*2/eyeW-1)*sampleAspect*sampleFov,((v+.5f)*2/eyeH-1)*sampleFov,1);
        float incidence=-V.Dot(sampleView.MultiplyVector(visitor.normal),ray);
        return incidence>.001f&&distanceMap[u+v*eyeW]*incidence>=front-.045f;
    }
    int PaneExposure(V point,float radius){
        V col=V.up*radius,row=eye.transform.right*radius;
        return (AtGlass(point)?2:0)+(AtGlass(point+col)?1:0)+(AtGlass(point-col)?1:0)
            +(AtGlass(point+row)?1:0)+(AtGlass(point-row)?1:0);
    }
    bool InSight(V p){
        var v=sampleView.MultiplyPoint3x4(p);
        if(v.z<.1f)return false;
        float d=.5f/(sampleFov*v.z);
        int x=Mathf.FloorToInt(eyeW*(.5f+v.x*d/sampleAspect));
        int y=Mathf.FloorToInt(eyeH*(.5f+v.y*d));
        if(x<0||x>=eyeW||y<0||y>=eyeH)return false;
        float z=distanceMap[x+y*eyeW];
        return z+Mathf.Min(.095f,.025f+v.z*.002f)>=v.z;
    }
    int Exposed(V point,float radius){
        V col=V.up*radius,row=eye.transform.right*radius;
        int n=InSight(point)?2:0;
        if(InSight(point+col))n++;
        if(InSight(point-col))n++;
        if(InSight(point-row))n++;
        if(InSight(point+row))n++;
        return n;
    }
    Color LocalDye(int w){
        switch(w){
            case 3:return new Color(.92f,.82f,.99f);
            case 4:case 19:return new Color(.71f,.91f,.96f);
            case 6:case 13:case 17:case 20:return new Color(.92f,.81f,.72f);
            case 9:return new Color(.88f,.93f,1.05f);
            case 14:return new Color(1.14f,.92f,1.06f);
            case 21:return new Color(.88f,.93f,.76f);
            case 22:return new Color(1.09f,.94f,.78f);
            case StreetIndex.Matera:return new Color(.81f,.86f,1.03f);
            default:return Color.white;
        }
    }
    V anchorDirection;
    HollowBody.Action Gesture(Site s,float elapsed){
        lastDress=s.pose;
        if(!tenant.gameObject.activeSelf)tenant.gameObject.SetActive(true);
        var position=s.foot;
        var heading=Quaternion.LookRotation(anchorDirection,V.up);
        if(s.window){
            if(!room||room.position!=s.foot)OpenRoom(s);
            else if(!room.gameObject.activeSelf)ActivateRoom(s);
            float retreat=foldAway*(.78f+.22f*foldAway);
            bool sideReveal=jambWindow&&(peeking||chapter==Beat.Leave&&paneAct!=PaneAct.Lower);
            float slip=sideReveal?rimSign*(.76f*retreat):.075f*retreat*(s.flip?-1:1);
            position=room.TransformPoint(paneOffset+slip,paneFloor-(sideReveal?.38f:1.27f)*retreat,-.724f-.18f*retreat);
        }
        tenant.SetPositionAndRotation(position,heading);
        if(!s.window&&puppet.surface.HasPropertyBlock()){
            veilSkin.DisableKeyword("PANE_VIEW");
            puppet.surface.SetPropertyBlock(null);
        }
        shell.enabled=!s.window&&!s.overhead&&s.foot.z<52&&!airborne;
        var dye=LocalDye(World);
        if(World==18)dye=new Color(.88f,.88f,.88f);
        if(s.place=="shelter"||s.place=="stop sign")dye=new Color(1.08f,.90f,.81f);
        if(s.window)dye*=s.bright?.93f:.875f;
        veilSkin.SetColor("_Dye",dye);
        return new HollowBody.Action{time=elapsed,pose=s.pose,side=s.flip?1:-1,look=eye.transform.position,
            window=s.window,grade=!s.window&&s.foot.z<52?-.072f:0};
    }
    void WatchPose(){
        var a=Gesture(visitor,bodyClock);
        int p=visitor.pose;
        float hold=1-turnAmount;
        // Feet stay put. A slow turn of the neck is followed much later by
        // the shoulders. No visibility, screen-space or scale animation.
        if(visitor.window){
            a.duck=Mathf.Lerp(p==6?.68f:.13f,.89f,foldAway);
            a.tilt=hold*(p==4?.42f:p==5?-.31f:.11f)+.29f*foldAway;a.fold=.12f;
            if(jambWindow){
                a.leanOut=-rimSign*(.89f-.42f*foldAway);
                a.cant=-rimSign*19;
                a.tilt=.08f*hold;
            }else if(Mathf.Abs(paneLean)<.23f)a.duck=Mathf.Max(.43f,a.duck);
        }else{
            a.tilt=(p==8?.91f:p==1||p==7?.61f:.14f)*hold;
            a.fold=(p==13?.74f:p==14?.7f:p==9?.41f:.13f)*hold;
            a.duck=(p==14?.91f:p==9||p==15?.76f:0)*(.83f+.17f*hold);
            a.turn=(p==10?.94f:p==2?.62f:.19f)*hold;
            if(sentryTime>0&&visitor.place=="alley"){
                a.turn=.17f*hold;a.tilt=.27f*hold;a.fold=.31f+.25f*hold;
            }
        }
        a.tilt+=visitor.flip?-.087f:.12f;
        a.stare=visitor.window?Mathf.Max(Mathf.Abs(paneLean)*2.95f,turnAmount):turnAmount;
        if(!visitor.window){
            a.creep=creepBlend;a.phase=paceLength*Mathf.PI/.465f;
        }
        a.cant+=(returnPose?1:turnAmount)*personalTilt*8f;
        if(beyondRail)DistantPose(ref a);
        else if(!visitor.window)GroundAttention(ref a);
        if(visitor.window&&hasStepped)a.tilt+=Mathf.Sin(slideClock*Mathf.PI)*Mathf.Sign(sidestep)*.22f;
        if(visitor.window&&avert>0){
            a.avert=paneSide*avert;
            a.turn=a.side*paneSide*.96f*Ease(.09f,.93f,avert);
        }
        a.study=true;
        a.call=Mathf.Max(ThroatOpen,RaspMotion);
        LowShape(ref a);
        puppet.Perform(a);
    }
}
