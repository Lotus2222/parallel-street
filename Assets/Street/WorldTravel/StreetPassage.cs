using UnityEngine;
using System.Collections.Generic;

// Keep the outgoing geometry alive until the last crest has gone past it.
// The secondary eye has no hands, listener, input or character controller.
public partial class Walk {
    // The travelling player and outgoing camera use the same radial clock.
    // The approach to the horizon is asymptotic so even a very distant
    // window is reached before the final echo is over.
    static readonly Vector4 radialClock=new Vector4(.046f,.54f,9f,0);
    Vector3 PulseOrigin=>transform.position+Vector3.up*1.03f;
    static float RadiusAt(float phase){
        float u=Mathf.Clamp01((phase-radialClock.x)/radialClock.y);
        return radialClock.z*u/Mathf.Max(.0001f,1-u);
    }

    // Keep the one rig in the departing view only. The AI, physics and
    // audio have already left the street. No clone or saved screen image.
    sealed class OutgoingActor {
        readonly bool pane,charging;
        readonly Vector3 at,heading;
        readonly HollowBody.Action pose;
        readonly Flight arc;
        readonly float flightAge,reach,scattered;
        public bool passed;
        public OutgoingActor(Walk w){
            scattered=w.veilSkin.GetFloat("_Scattered");
            pane=w.veilSkin.IsKeywordEnabled("PANE_VIEW");
            charging=w.chapter==Beat.Rush&&!w.airborne&&!w.Stunned;
            at=w.tenant.position;
            heading=Direction(w.tenant.forward);
            pose=w.puppet.LastPose;
            arc=w.flight;
            flightAge=w.flightTime-w.launchAt;
            reach=Mathf.Clamp(Flat(w.transform.position-at).magnitude-1.03f,0,.98f);
        }
        public bool Present(Walk w,Vector3 centre,float t,float seconds){
            if(passed||!w.tenant||w.tenant.gameObject.activeSelf||w.chapter!=Beat.Wait)return false;
            float radius=RadiusAt(t);
            if(radius>Vector3.Distance(centre,at)+4f+(arc.kind==Passage.None?0:Vector3.Distance(arc.from,arc.to))){
                passed=true;
                return false;
            }
            // Let the current stride decelerate, or finish the already
            // chosen jump. This never aims a new attack at the new street.
            if(seconds>0f&&(charging||arc.kind!=Passage.None)){
                var a=pose;
                float age=Mathf.Min(seconds,.48f);
                a.time+=age;
                if(charging){
                    float stride=Mathf.Min(reach,.92f*(1-Mathf.Exp(-age*8.4f))*a.run);
                    w.tenant.position=at+heading*stride+Vector3.up*(a.grade*heading.z*stride);
                    a.phase+=stride*(2*Mathf.PI/3.39f);
                }else if(arc.time>0){
                    float u=Mathf.Clamp01((flightAge+age)/arc.time);
                    w.tenant.position=arc.At(u);
                    a.tuck=Mathf.Sin(Mathf.PI*u);
                    a.aloft=u>0&&u<1;
                    a.coil=Mathf.Max(a.coil,.58f*Ease(.81f,1,u));
                }
                w.puppet.Perform(a);
            }
            if(w.shell)w.shell.enabled=false;
            w.veilSkin.SetFloat("_Scattered",scattered);
            if(pane)w.veilSkin.EnableKeyword("PANE_VIEW");
            // The face can lead the ribs by half a metre. Keep the whole
            // silhouette together over a few frames, retaining the direction
            // of the wave across the skin. Scale the feather by dr/dt.
            float chest=Vector3.Distance(centre,w.puppet.Chest);
            float d=chest+radialClock.z;
            float width=Mathf.Clamp(.032f*d*d/(radialClock.y*radialClock.z),.65f,5.8f);
            var band=new Vector4(.68f*(chest-radius),.32f,1f/width,0);
            w.puppet.SetReleaseSphere(new Vector4(centre.x,centre.y,centre.z,radius),band);
            w.tenant.gameObject.SetActive(true);
            return true;
        }
        public void Conceal(Walk w){
            w.tenant.gameObject.SetActive(false);
            w.puppet.SetReleaseSphere(Vector4.zero,Vector4.zero);
            w.veilSkin.SetFloat("_Scattered",0);
            if(pane)w.veilSkin.DisableKeyword("PANE_VIEW");
        }
    }
    sealed class LiveStreet {
        public OutgoingActor actor;
        public ReleasedParcel parcel;
        public float seconds;
        public readonly int slot;
        public readonly GameObject root;
        public readonly List<Renderer> surfaces=new List<Renderer>();
        readonly List<Collider> solids=new List<Collider>();
        public Vector3 offset;
        public RenderTexture view;
        public LiveStreet(int id,GameObject street){
            slot=id;root=street;
            FindSurfaces(root,surfaces);
            foreach(var c in street.GetComponentsInChildren<Collider>(true))
                if(c.enabled){solids.Add(c);c.enabled=false;}
            Show(surfaces,false);
        }
        public void Dispose(){
            root.SetActive(false);
            Show(surfaces,true);
            foreach(var c in solids)if(c)c.enabled=true;
            DropView();
        }
        public void DropView(){
            if(view)RenderTexture.ReleaseTemporary(view);
            view=null;
        }
    }
    static void FindSurfaces(GameObject root,List<Renderer> list){
        root.GetComponentsInChildren<Renderer>(true,list);
        for(int i=list.Count-1;i>=0;i--)if(list[i].forceRenderingOff)list.RemoveAt(i);
    }
    static void Show(List<Renderer> list,bool value){
        for(int i=0;i<list.Count;i++)if(list[i])list[i].forceRenderingOff=!value;
    }
    readonly List<Renderer> destinationMeshes=new List<Renderer>();
    LiveStreet departingView,carry;
    Camera otherEye;
    Material passage;
    int presentSlot,renderingSlot;
    bool passageProof,passageUnavailable;
    float passageTime,passageDuration,carryPhase,carrySpeed;
    Vector3 beforeLanding;
    const float crossingSeconds=1.10f,quickSeconds=.49f;
    float CrossingFraction=>departingView==null?1:Mathf.Clamp01(passageTime/passageDuration);
    bool LivePassage=>!proof||passageProof;
    public bool RecordingStreet=>renderingSlot!=0;
    public bool ComposeStreet=>departingView!=null&&!falling&&!settingsOpen&&!previewVeil&&chapter!=Beat.Torn;
    bool RetainStreet(int id)=>departingView?.slot==id||carry?.slot==id;
    bool EnsurePassage(){
        if(passage)return true;
        if(passageUnavailable)return false;
        var s=Resources.Load<Shader>("StreetPassage");
        if(!s||!s.isSupported){passageUnavailable=true;return false;}
        passage=new Material(s);
        return true;
    }
    void ClearPassage(bool dispose=false){
        if(passage){
            passage.SetTexture("_Departure",null);
            passage.SetTexture("_Carry",null);
        }
        if(otherEye)otherEye.targetTexture=null;
        departingView?.Dispose();carry?.Dispose();
        departingView=carry=null;
        destinationMeshes.Clear();
        presentSlot=renderingSlot=0;
        passageTime=carryPhase=0;
        if(dispose){
            if(otherEye)Destroy(otherEye.gameObject);
            otherEye=null;
            if(passage)Destroy(passage);
            passage=null;
        }
    }
    void PassageStep(float dt){
        if(departingView==null)return;
        dt=Mathf.Min(dt,.05f);
        if(carry!=null){
            carryPhase+=dt*carrySpeed;
            if(carryPhase>=1){
                passage.SetTexture("_Carry",null);
                carry.Dispose();carry=null;
            }
        }
        passageTime+=dt;
        if(passageTime>=passageDuration||chapter==Beat.Torn)ClearPassage();
    }
    void BeginPassage(int next){
        int from=World;
        if(!LivePassage||falling||settingsOpen||next<=0||from<=0||!eye||!EnsurePassage()){
            ClearPassage();return;
        }
        bool rapid=departingView!=null;
        float progress=CrossingFraction;
        beforeLanding=eye.transform.position;
        // Retarget while only the immediate foreground has started to change. In
        // particular, no intermediate street is flashed on very rapid taps.
        if(rapid&&progress<.115f&&next!=departingView.slot&&next!=carry?.slot){
            passageDuration=quickSeconds;
            passageTime=progress*passageDuration;
            presentSlot=next;
            return;
        }
        if(carry!=null){carry.Dispose();carry=null;}
        if(departingView!=null){
            if(next==departingView.slot||progress>.94f)departingView.Dispose();
            else{
                // Complete the earlier front during the first 100 ms of the
                // new one. Both sides are rendered live even when interrupted.
                carry=departingView;carryPhase=progress;
                carrySpeed=(1-progress)/.10f;
            }
        }
        departingView=new LiveStreet(from,Street(from));
        if(tenant&&tenant.gameObject.activeInHierarchy&&!Refuge(from)&&chapter!=Beat.Torn)
            departingView.actor=new OutgoingActor(this);
        presentSlot=next;
        passageTime=0;
        passageDuration=rapid?quickSeconds:crossingSeconds;
        departingView.seconds=passageDuration;
    }
    void PrepareDestination(int world){
        FindSurfaces(Street(world),destinationMeshes);
    }
    void FinishLanding(){
        if(departingView==null)return;
        // A few destinations move the player out of a wall or off a side
        // path. Apply only this one correction to the departing camera.
        var delta=beforeLanding-eye.transform.position;
        departingView.offset+=delta;
        if(carry!=null)carry.offset+=delta;
    }
    void SetViewLight(int slot){
        if(hills)hills.SetActive(slot==1||slot==3);
        if(hillWall)hillWall.enabled=slot<13&&slot!=StreetIndex.Spore;
        Atmosphere(slot);
    }
    void MakeEye(){
        var node=new GameObject("Parallel street · second eye"){hideFlags=HideFlags.HideAndDontSave};
        node.transform.SetParent(eye.transform,false);
        otherEye=node.AddComponent<Camera>();
        otherEye.enabled=false;
        var src=eye.GetComponent<Contact>();
        var finish=node.AddComponent<Contact>();
        finish.effect=src.effect;finish.player=this;
        if(src.optics)node.AddComponent<RainOptics>().glow=src.optics.glow;
    }
    void RenderLayer(LiveStreet layer){
        renderingSlot=layer.slot;
        Show(layer.surfaces,true);
        bool showedActor=false;
        try{
            SetViewLight(layer.slot);
            var tr=eye.transform;
            otherEye.transform.SetPositionAndRotation(tr.position+layer.offset,tr.rotation);
            int w=eye.pixelWidth,h=eye.pixelHeight;
            layer.DropView();
            layer.view=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,
                eye.allowMSAA?Mathf.Max(1,QualitySettings.antiAliasing):1);
            layer.view.wrapMode=TextureWrapMode.Clamp;
            layer.view.filterMode=FilterMode.Bilinear;
            otherEye.targetTexture=layer.view;
            otherEye.aspect=eye.aspect;
            otherEye.projectionMatrix=eye.projectionMatrix;
            otherEye.ResetWorldToCameraMatrix();
            if(layer.actor!=null){
                float t=layer==carry?carryPhase:CrossingFraction;
                showedActor=layer.actor.Present(this,PulseOrigin+layer.offset,t,t*layer.seconds);
            }
            layer.parcel?.Present((layer==carry?carryPhase:CrossingFraction)*layer.seconds);
            otherEye.Render();
        }finally{
            layer.parcel?.Restore();
            if(showedActor)layer.actor.Conceal(this);
            otherEye.targetTexture=null;
            Show(layer.surfaces,false);
        }
    }
    // Called by the main eye before its reflections, shadow maps and scene.
    // The second eye observes the same pose, viewport and projection this frame.
    public void RenderDeparture(Camera camera){
        if(RecordingStreet||camera!=eye||!ComposeStreet)return;
        if(!otherEye)MakeEye();
        otherEye.CopyFrom(eye);
        otherEye.enabled=false;
        otherEye.depthTextureMode=DepthTextureMode.Depth;
        var active=RenderTexture.active;
        Show(destinationMeshes,false);
        try{
            if(carry!=null)RenderLayer(carry);
            RenderLayer(departingView);
        }finally{
            Show(destinationMeshes,true);
            SetViewLight(presentSlot);
            renderingSlot=0;
            RenderTexture.active=active;
        }
    }
    public void AmbientFrame(RenderTexture source){
        if(!RecordingStreet&&!settingsOpen&&!previewVeil&&departingView==null)wrist?.SampleEnvironment(source);
    }
    public void ComposeFrame(RenderTexture street,RenderTexture output){
        // Both eyes use the current projection. The outgoing eye may have
        // a landing correction, so express its origin in the same body frame.
        var tr=eye.transform;
        var projection=eye.projectionMatrix;
        var center=PulseOrigin;
        passage.SetVector("_RadialClock",radialClock);
        passage.SetVector("_HalfView",new Vector4(1f/projection.m00,1f/projection.m11,0,0));
        passage.SetVector("_EyeFromBody",tr.InverseTransformDirection(tr.position-center));
        if(RecordingStreet){
            Graphics.Blit(street,output,passage,0);
            return;
        }
        if(departingView==null||!departingView.view){Graphics.Blit(street,output);return;}
        passage.SetTexture("_Departure",departingView.view);
        passage.SetTexture("_Carry",carry?.view);
        float echo=ForcedMotion*(Lens.flicker?1f:.25f)*(passageDuration<crossingSeconds?.18f:1f);
        passage.SetVector("_Wave",new Vector4(CrossingFraction,carry==null?1:carryPhase,
                    echo,Lens.flicker?1:.45f));
        passage.SetFloat("_Comfort",ForcedMotion);
        Graphics.Blit(street,output,passage,1);
        if(output)wrist?.SampleEnvironment(output);
    }
}
