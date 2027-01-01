using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Walk {
    StreetMerchant dustTrader,brassTrader;
    void PrepareMerchants(){
        if(steam)brassTrader=StreetMerchant.Install(this,steam,true,sound);
        if(Worlds>=StreetIndex.Bastion)
            dustTrader=StreetMerchant.Install(this,Street(StreetIndex.Bastion),false,sound);
        if(dustTrader)dustTrader.ApplyStory(false,-1);
    }
    StreetMerchant LocalMerchant=>World==6?brassTrader:World==StreetIndex.Bastion?dustTrader:null;
    internal bool MerchantLive(StreetMerchant npc)=>LocalMerchant==npc&&
        !falling&&!previewVeil&&!settingsOpen&&!inventoryOpen&&chapter!=Beat.Torn&&departingView==null;
    internal bool MerchantTest=>proof;
    internal bool MerchantAttention=>!StowForWatch&&action==Manipulation.None&&aimWeight<.1f;
    internal void ClearReminder(){
        if(maskHint!=null&&!maskHint.StartsWith("E "))maskHint=null;
    }
    bool AddressMerchant(){
        var npc=LocalMerchant;
        return npc&&MerchantLive(npc)&&npc.Ask();
    }
}

// Keep the skin, boot contact, speaker and debris in the same street so
// LiveStreet can retain the outgoing view without retaining its physics.
[DefaultExecutionOrder(110)]
public sealed partial class StreetMerchant:MonoBehaviour {
    static readonly string[] JointNames={"Chassis","Waist","Optics","Coin elbow","Pincer","Ledger","Third arm","Scales","Winding key",
        "Left hip","Left knee","Left boot","Right hip","Right knee","Right boot"};
    static readonly int[] Parents={-1,0,1,1,3,1,1,6,2,0,9,10,0,12,13};
    readonly Transform[] joint=new Transform[JointNames.Length];
    readonly V[] rest=new V[JointNames.Length];
    readonly RaycastHit[] hits=new RaycastHit[12];
    Walk owner;
    SummerSound mix;
    Transform eye,card;
    bool steam,near,invitation;
    MerchantVoice voice;
    AudioSource speaker;
    Material enamel,ink,shade;
    Mesh paper,footprint;
    MeshRenderer printed;
    MeshRenderer wreck,contact;
    Texture2D replies,thanks;
    SkinnedMeshRenderer skin;
    CapsuleCollider solid;
    static readonly V Rail=new V(-1.68f,-.072f*50.65f,50.65f);
    internal V DropPoint=>new V(-1.05f,-.072f*50.06f,50.06f);
    bool ruined;
    float charge=1;
    bool Alive=>!ruined&&charge>=1;
    int reply;
    float phase,watch,turn,lift,attention,wait,keyAngle,lookTime,focus;
    internal int Sentence {get;private set;}=-1;
    internal float Age {get;private set;}=10;
    internal int Cell {get;private set;}=-1;
    internal V Face=>ruined?transform.TransformPoint(new V(-.031f,.341f,-.932f)):
        joint[2].TransformPoint(steam?new V(.003f,.068f,.281f):new V(.027f,.064f,.213f));
    internal float Gain=>speaker.volume;
    internal float Pan=>speaker.panStereo;
    internal AudioClip CurrentClip=>speaker.clip;

    internal static StreetMerchant Install(Walk walk,GameObject street,bool brass,SummerSound sound){
        var root=new GameObject(brass?"The weighmaster":"The change keeper");
        root.transform.SetParent(street.transform,false);
        root.transform.SetPositionAndRotation(brass?Rail:new V(-3.76f,-.322f,4.77f),
            Q.Euler(0,brass?151:124,0));
        var trader=root.AddComponent<StreetMerchant>();
        trader.Bind(walk,sound,brass);
        return trader;
    }
    static T Load<T>(string name) where T:UnityEngine.Object=>Resources.Load<T>("Clockwork/"+name);
    void Bind(Walk walk,SummerSound sound,bool brass){
        steam=brass;owner=walk;eye=walk.eye.transform;mix=sound;
        string id=steam?"Steam":"Merchant";
        var mesh=Load<Mesh>(id);
        var pose=mesh.bindposes;
        for(int i=0;i<joint.Length;i++){
            var t=joint[i]=new GameObject(JointNames[i]).transform;
            t.SetParent(Parents[i]<0?transform:joint[Parents[i]],false);
            rest[i]=-((V)pose[i].GetColumn(3));
            t.position=transform.TransformPoint(rest[i]);
        }
        enamel=new Material(Load<Shader>("Merchant"));
        enamel.mainTexture=Load<Texture2D>(id+"_Albedo");
        enamel.SetTexture("_BumpMap",Load<Texture2D>(id+"_Normal"));
        enamel.SetTexture("_Metal",Load<Texture2D>(id+"_MetallicSmoothness"));
        enamel.SetColor("_Lens",steam?new Color(1,.57f,.15f):new Color(.33f,.87f,.89f));
        skin=gameObject.AddComponent<SkinnedMeshRenderer>();
        skin.sharedMesh=mesh;skin.bones=joint;skin.rootBone=transform;
        skin.sharedMaterial=enamel;skin.quality=SkinQuality.Bone2;
        skin.localBounds=new Bounds(new V(0,.64f,0),new V(1.75f,2.88f,1.95f));
        skin.shadowCastingMode=ShadowCastingMode.On;skin.receiveShadows=true;
        // The cafe is behind the lane's continuous invisible kerb.
        if(steam){
            solid=gameObject.AddComponent<CapsuleCollider>();
            solid.center=new V(0,.855f,-.012f);solid.height=1.71f;solid.radius=.32f;
            var parts=new GameObject("Scattered instruments");
            parts.transform.SetParent(transform,false);
            parts.AddComponent<MeshFilter>().sharedMesh=Load<Mesh>("SteamWreck");
            wreck=parts.AddComponent<MeshRenderer>();
            wreck.sharedMaterial=enamel;wreck.enabled=false;
        }else{
            BuildRepair();
            thanks=Load<Texture2D>("ThanksInk");
        }
        speaker=gameObject.AddComponent<AudioSource>();
        speaker.playOnAwake=false;speaker.loop=false;speaker.spatialBlend=0;speaker.volume=0;
        voice=new MerchantVoice(steam);
        card=new GameObject("Ink on paper").transform;
        card.SetParent(transform,false);
        paper=new Mesh{name="Thought"};
        paper.vertices=new[]{new V(-.5f,-.5f,0),new V(-.5f,.5f,0),new V(.5f,.5f,0),new V(.5f,-.5f,0)};
        paper.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};
        paper.triangles=new[]{0,1,2,0,2,3};
        card.gameObject.AddComponent<MeshFilter>().sharedMesh=paper;
        ink=new Material(Load<Shader>("MerchantInk"));
        ink.mainTexture=replies=Load<Texture2D>(steam?"BrassInk":"DustInk");
        ink.mainTextureScale=new Vector2(.25f,.25f);
        printed=card.gameObject.AddComponent<MeshRenderer>();
        printed.sharedMaterial=ink;printed.enabled=false;printed.shadowCastingMode=ShadowCastingMode.Off;
        printed.receiveShadows=false;
        ContactShadow();
        Plant();
        Pose(0);
    }
    void ContactShadow(){
        // Faint ambient occlusion inside the awning's shadow and under
        // the lock railing. Follow the same sand ridge as BastionStreet.
        const int row=29;
        var v=new V[row*row];var c=new Color32[v.Length];
        var tri=new int[(row-1)*(row-1)*6];
        int j=0;
        for(int i=0;i<v.Length;i++){
            float x=(i%row-14)*.045f,z=(i/row-14)*.045f;
            V point=transform.TransformPoint(x,0,z);
            point.y=steam?transform.position.y+.005f:GroundY(point,false)+.012f;
            v[i]=transform.InverseTransformPoint(point);
            float foot=Exp(-58*(Pow((Abs(x)-.20f)*1.32f,2)+Pow(z+.025f,2)));
            float penumbra=Exp(-9*(x*x+1.5f*z*z));
            c[i]=new Color(.055f,.036f,.027f,.52f*foot+.21f*penumbra);
            if(i%row==0||i<row)continue;
            tri[j++]=i-row-1;tri[j++]=i-1;tri[j++]=i;
            tri[j++]=i;tri[j++]=i-row;tri[j++]=i-row-1;
        }
        var patch=new GameObject("Boot contact");
        patch.transform.SetParent(transform,false);
        footprint=new Mesh{name="Local grade",vertices=v,colors32=c,triangles=tri};
        patch.AddComponent<MeshFilter>().sharedMesh=footprint;
        shade=new Material(ink.shader);
        contact=patch.AddComponent<MeshRenderer>();
        contact.sharedMaterial=shade;contact.shadowCastingMode=ShadowCastingMode.Off;
        contact.receiveShadows=false;
        if(steam){
            footprint.MarkDynamic();
            PrepareShade();
        }
    }
    void OnDestroy(){
        DisposeRepair();
        voice?.Dispose();
        if(enamel)Destroy(enamel);
        if(ink)Destroy(ink);
        if(paper)Destroy(paper);
        if(shade)Destroy(shade);
        if(footprint)Destroy(footprint);
        if(partsShade)Destroy(partsShade);
    }
    void LateUpdate(){
        if(!owner||owner.MerchantTest)return;
        if(!owner.MerchantLive(this)||!Application.isFocused){
            Quiet();return;
        }
        Step(Min(Time.deltaTime,.08f));
    }
    void Quiet(){
        if(speaker&&speaker.isPlaying)speaker.Stop();
        if(printed)printed.enabled=false;
        Sentence=-1;Age=10;Cell=-1;
    }
    void OnDisable(){
        Quiet();near=invitation=false;
        wait=lookTime=attention=watch=focus=turn=lift=0;
    }
    void OnEnable(){if(ruined&&solid)solid.enabled=false;}
    internal bool Visible(V target){
        var d=target-eye.position;
        int count=Physics.RaycastNonAlloc(eye.position,d.normalized,hits,d.magnitude,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        for(int i=0;i<count;i++){
            var t=hits[i].transform;
            if(t==transform||t==owner.transform)continue;
            // Layer 28 is the shared flat street, including the movement
            // limit at x = -3.045 between the viewer and the cafe window.
            if(!steam&&t.gameObject.layer==28&&t.name=="Street")continue;
            return false;
        }
        return true;
    }
    bool InSight(bool speak){
        V chest=transform.TransformPoint(new V(-.03f,1.11f,0));
        V a=Face-eye.position,b=chest-eye.position;
        if(a.sqrMagnitude>(speak?3.5f*3.5f:5.65f*5.65f))return false;
        if(V.Dot(eye.position-transform.position,transform.forward)<-.28f)return false;
        if(speak){
            // Aim along the whole upper body. The player may be crouching.
            float miss=Min(V.Cross(eye.forward,a).magnitude,V.Cross(eye.forward,b).magnitude);
            if(V.Dot(eye.forward,a)<0||miss>.48f+.048f*a.magnitude)return false;
        }else if(V.Dot(eye.forward,a.normalized)<.79f)return false;
        return Visible(Face);
    }
    internal bool Ask(){
        if(!Alive||!InSight(true))return false;
        if(Sentence==4&&Age<2.9f)return true;
        if(Sentence is 1 or 2&&Age<2.38f)return true;
        near=true;invitation=false;lookTime=focus=0;
        Speak(1+reply);reply^=1;
        return true;
    }
    void Speak(int index){
        Sentence=index;Age=0;
        ink.mainTexture=index==4&&thanks?thanks:replies;
        speaker.Stop();speaker.clip=voice.Phrase(index);
        Volume();speaker.Play();
    }
    void Volume(){
        var toward=Face-eye.position;
        speaker.panStereo=Clamp(.84f*V.Dot(eye.right,toward.normalized),-.82f,.82f);
        speaker.mute=mix.Muted;
        speaker.volume=.75f*mix.Air*(1-SmoothStep(0,1,InverseLerp(1.7f,8,toward.magnitude)));
    }
    internal void Step(float dt){
        if(!Alive)return;
        phase+=dt;Age+=dt;wait=Max(0,wait-dt);
        if(steam)Promenade(dt);
        var toEye=eye.position-Face;
        float distance=toEye.magnitude;
        if(distance>10){
            near=invitation=false;lookTime=attention=focus=0;
            if(Sentence>=0)Quiet();
            if(steam)Pose(dt);
            return;
        }
        bool visible=InSight(false);
        if(!near){
            lookTime=visible?lookTime+dt:0;
            if(lookTime>.25f&&wait<=0){near=invitation=true;Speak(0);}
        }else if(distance>6.45f){
            if(distance<8f&&Age>1.55f)Speak(3);
            near=invitation=false;wait=2.6f;lookTime=focus=0;
        }
        // One invitation after a sustained, close look. A passing glance
        // gets just the greeting. Further exchanges use the interaction key.
        if(invitation&&Age>1.46f){
            focus=visible&&owner.MerchantAttention&&distance<3.15f&&V.Dot(eye.forward,-toEye.normalized)>.965f?focus+dt:0;
            if(focus>.98f)Ask();
        }
        if(Age>3.08f&&Sentence>=0)Quiet();
        if(Sentence>=0)Volume();
        attention=MoveTowards(attention,near&&distance<6.3f?1:0,dt*(near?3.9f:1.62f));
        V local=transform.InverseTransformDirection(toEye);
        float azimuth=Clamp(Atan2(local.x,Max(.08f,local.z))*Rad2Deg,-49,49);
        turn=Lerp(turn,azimuth,1-Exp(-dt*6.3f));
        lift=Lerp(lift,Clamp(Atan2(local.y,Max(.45f,new Vector2(local.x,local.z).magnitude))*Rad2Deg,-26,24),
            1-Exp(-dt*7.8f));
        Pose(dt);
        DrawThought(visible&&distance<4.85f);
    }
    static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
    static float Hold(float t,float a,float b,float c,float d)=>Ease(a,b,t)*(1-Ease(c,d,t));
    void Pose(float dt){
        float t=Age;
        float accent=Sentence<0?0:MerchantVoice.Accent(Sentence,t);
        float greet=Sentence==0?Hold(t,0,.23f,.6f,1.32f):0;
        float offer=Sentence==1?Hold(t,.16f,.73f,1.87f,2.57f):0;
        float weigh=Sentence==2?Hold(t,.1f,.52f,1.96f,2.76f):0;
        float bow=Sentence==3?Hold(t,.02f,.36f,.69f,1.38f):0;
        float beat=Sin(phase*(steam?2*PI/SteamTime.Period:1.79f));
        float leaf=Hold(Repeat(phase,8.2f),1.29f,1.81f,3.4f,4.25f)*(1-attention);
        float recoil=t<1.65f?Sin(t*16)*Exp(-t*2.9f):0;
        float busy=offer+weigh;
        watch=Lerp(watch,attention,1-Exp(-dt*9));
        float swivel=turn*watch;
        // One look at the viewer, one at the object, then back for an answer.
        float glance=busy*Hold(t,.47f,.86f,1.09f,1.52f);
        float tilt=steam?5.5f:8.5f;
        float ratchet=Hold(Repeat(phase,6.9f),3.12f,3.39f,4.06f,4.65f)*(1-attention);
        float proud=steam?greet:0;
        float twice=!steam&&Sentence==0?Hold(t,.08f,.19f,.22f,.36f)+Hold(t,.38f,.5f,.54f,.69f):0;
        joint[1].localRotation=Q.Euler(1.25f*beat+5*bow-2*greet-6*proud+.68f*accent,
            swivel*.18f+1.7f*Sin(phase*.82f),-1.2f*beat-1.5f*busy);
        float pitch=4+leaf*5-((steam?22:20)+lift)*attention+glance*15-6*greet+bow*7+2.1f*accent+6*twice+6*ratchet;
        joint[2].localRotation=Q.Euler(pitch,swivel*.82f-10*attention-12*leaf+
            glance*(weigh>0?-13:17)+2.9f*Sin(phase*1.41f)+ratchet*(steam?-11:14),-2+tilt*(offer-weigh)+greet*6+3*recoil+beat*1.9f);
        // The coin rotates WITH the pincer. The ledger stays rigid in the
        // opposite hand. Lower it first to clear the swinging balance.
        joint[3].localRotation=Q.Euler(beat*2-(steam?9:15)*offer-5*greet-2*accent-6*ratchet,
            (steam?9:14)*offer+6*greet+3*leaf+5*weigh,3*beat+4*offer);
        joint[4].localRotation=Q.Euler(6*leaf-3*accent,6*Sin(phase*2.1f)-16*offer,
            offer*13+greet*12+accent*3+ratchet*16);
        joint[5].localRotation=Q.Euler(2.5f*beat-7*leaf+11*busy+3*bow,
            -7*busy+3*leaf-(steam?17:0)*weigh,3*leaf-4*busy);
        joint[6].localRotation=Q.Euler(-(steam?23:16)*weigh-2*accent+2*Sin(phase*2-1),
            (steam?15:7)*weigh+3*leaf,4*weigh);
        if(steam){
            // Chin first, then the lifted book. Even his farewell turns
            // away mid-note, before the balance has stopped swinging.
            float sniff=Hold(Repeat(phase,6.4f),.7f,1.1f,1.8f,2.54f);
            joint[1].localRotation*=Q.Euler(-3-10*bow,4*strideSway,3*strideSway);
            joint[2].localRotation*=Q.Euler(-8-7*sniff-8*proud-13*bow,
                15*sniff+23*bow+6*proud,-8*proud+6*sniff);
            joint[3].localRotation*=Q.Euler(7*strideSway,6*sniff,5*proud);
            joint[5].localRotation*=Q.Euler(-12*proud-6*sniff-5*strideSway,8*proud,-4*sniff);
            float ring=Max(0,t-.31f);
            float swing=(Sentence==2?15*Sin(ring*11)*Exp(-ring*1.56f):0)+beat*3+accent*1.7f;
            joint[7].localRotation=Q.Euler(23*weigh+2*accent,-14*weigh,swing-4*weigh);
            keyAngle=Repeat(keyAngle+dt*(12+43*offer+78*accent),360);
            joint[8].localRotation=Q.AngleAxis(keyAngle,new V(1,.09f,-.195f).normalized);
        }else if(Sentence==4){
            float nod=Hold(t,.27f,.69f,.82f,1.28f)+.42f*Hold(t,1.32f,1.55f,1.62f,2.05f);
            joint[1].localRotation*=Q.Euler(10*nod,0,0);
            joint[2].localRotation*=Q.Euler(14*nod-5,0,5*nod);
            joint[3].localRotation*=Q.Euler(-14*nod,-7*nod,5*nod);
            joint[5].localRotation*=Q.Euler(10*nod,-9*nod,0);
        }
        float blink=Hold(Repeat(phase,5.43f),3.87f,3.94f,3.98f,4.12f);
        enamel.SetVector("_Pulse",new Vector4(.16f+.13f*attention+.42f*accent+.035f*beat,
            .94f-1.06f*blink,0,0));
    }
    void DrawThought(bool visible){
        float t=Age;
        printed.enabled=visible&&(Sentence==1||Sentence==2||Sentence==4)&&t>.12f&&t<3.04f;
        if(!printed.enabled){Cell=-1;return;}
        owner.ClearReminder();
        Cell=(Sentence==2?8:0)+Min(7,(int)((t-.12f)/.293f));
        ink.mainTextureOffset=new Vector2((Cell%4)*.25f,.75f-(Cell/4)*.25f);
        float opacity=Hold(t,.12f,.31f,2.73f,3.04f);
        ink.SetFloat("_Amount",opacity);
        var p=eye.InverseTransformPoint(Face);
        // Keep the drawing at the speaker's depth, never on the HUD.
        float h=Tan(.5f*owner.eye.fieldOfView*Deg2Rad)*p.z;
        float w=h*owner.eye.aspect;
        float size=Min(1.07f,Min(h*.96f,w*.88f));
        p.x=Clamp(p.x-.65f*size,-w+.54f*size,w-.54f*size);
        p.y=Clamp(p.y+(.385f+.015f*Sin(t*4))*size,-h+.35f*size,h-.35f*size);
        card.SetPositionAndRotation(eye.TransformPoint(p),eye.rotation*Q.Euler(0,0,1.6f*Sin(t*3)));
        card.localScale=new V(1,.625f,1)*(size*(.76f+.24f*opacity));
    }
}
