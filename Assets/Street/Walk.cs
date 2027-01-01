using System;
using System.IO;
using System.Collections;
using UnityEngine;

// First-person, optional centre mark. The mesh and collision are stored in the scene.
[RequireComponent(typeof(CharacterController))]
public partial class Walk : MonoBehaviour
{
    public Camera eye;
    public MeshRenderer hillWall;
    public GameObject afternoon,terrace,dusk,rain,patio,steam,orbit,aero,rime,hills;
    public GameObject baroque,deco,bauhaus;
    public Texture2D parisPrint,shaftPrint,streetPrint,kosmosPrint;
    public GameObject[] additions;
    int Worlds=>additions!=null&&additions.Length>0?12+additions.Length:bauhaus?12:deco?11:baroque?10:rime?9:aero?8:orbit?7:steam?6:patio?5:rain?4:dusk?3:terrace?2:1;
    GameObject Street(int id)=>id>=13?additions[id-13]:id==Unlisted?undertow:id==12?bauhaus:id==11?deco:id==10?baroque:id==9?rime:id==8?aero:id==7?orbit:id==6?steam:id==5?patio:id==4?rain:id==3?dusk:id==2?terrace:afternoon;
    int World{
        get{if(renderingSlot>0)return renderingSlot;
            if(departingView!=null&&presentSlot>0)return presentSlot;
            if(undertow&&undertow.activeSelf)return Unlisted;for(int i=Worlds;i>1;i--)if(Street(i).activeSelf)return i;return 1;}
    }
    [HideInInspector] public Material materaSkin;
    public bool InMatera=>World==StreetIndex.Matera;
    public bool InZone=>World==StreetIndex.Zone;
    public const float MarshLevel=-8.12f;
    [HideInInspector] public MeshRenderer[] sharedStreet;
    [HideInInspector] public Material zoneSkin,usualSkin,porticoSkin,hfSkin,dinamoSkin,sunriseSkin;
    public Texture2D hfPrint,dinamoPrint;
    public bool InEmpire=>World==StreetIndex.Empire;
    public bool InShaft=>World==StreetIndex.Shaft;
    public bool Raining=>World==4;
    public bool InPatio=>World==5;
    public bool InSteam=>World==6;
    public bool InAero=>World==8;
    public bool InRime=>World==9;
    public bool InTrio=>World>=10&&World<=12;
    public const float PiazzaFloor=-8.984f,FountainScale=1.264f,FountainZ=73.9f;
    public const float FountainLevel=PiazzaFloor+(.199f+.741f)*FountainScale;
    public float PlazaWater{
        get{
            switch(World){
                case 10:return FountainLevel;
                case 11:return -9.0675f;
                case 14:return -8.802f;
                case StreetIndex.Zone:return MarshLevel;
                case StreetIndex.Empire:return CanalLevel;
                case StreetIndex.Orchard:return -8.6325f;
                case StreetIndex.Sunrise:return Tide;
                default:return 0;
            }
        }
    }
    // Leave 0–9 free, including Ctrl chords and input in the world menu.
    static readonly KeyCode[] travelKeys={KeyCode.Minus,KeyCode.Equals,KeyCode.LeftBracket,KeyCode.RightBracket,
        KeyCode.Backslash,KeyCode.Slash,KeyCode.Semicolon,KeyCode.Quote,KeyCode.Comma,KeyCode.Period};
    int TravelSlot(int key,bool more){
        if(key<10||key>=10+travelKeys.Length||(!more&&key>=12))return 0;
        int slot=key+1+(more?12:0);
        return slot<=Worlds?slot:0;
    }
    int Shortcut(){
        bool more=ControlHeld;
        for(int j=0;j<travelKeys.Length;j++)if(Input.GetKeyDown(travelKeys[j]))return TravelSlot(j+10,more);
        return 0;
    }
    public const float CanalLevel=-9.04f;
    // xyz is the centre of the lantern, w its throw. Shared by the mesh builder and the fragment shader.
    public static readonly Vector4[] CanalLights={
        new Vector4(-2.54f,3.428f,7.94f,10.76f),
        new Vector4(2.658f,2.383f,22.48f,10.42f),
        new Vector4(-2.66f,1.177f,39.21f,9.787f),
        new Vector4(2.63f,4.902f,-12.54f,8.657f),
        new Vector4(-1.834f,-4.218f,82.574f,14.6f),
        new Vector4(32.476f,-4.218f,82.803f,12.96f),
        new Vector4(-38.58f,-4.218f,82.317f,12.4f)
    };
    public const float LakeLevel=-9.36f;
    public const float LockLevel=-10.6f;
    public const float BasinLevel=-2.248f;
    readonly Collider[] overlaps=new Collider[32];
    public float speed=2.05f, lookSensitivity=1.68f;
    CharacterController body;
    float yaw,pitch,step,pace,groundSpeed,gravity,targetFov=56;
    Vector3 velocity;
    bool proof,jumping;
    SummerSound sound;
    const float height=1.595f;
    public static readonly Vector3 start=new Vector3(-.56f,.107f,-1.14f);
    public static readonly Vector3 angle=new Vector3(-3,1.34f,0);
    public static Quaternion SunAngle(int world)=>Quaternion.LookRotation(
        world>=13?days[world-13].direction:
        world==Unlisted?new Vector3(.62f,-1,.56f):
        world==10?new Vector3(.57f,-.87f,.79f):
        world==11?new Vector3(-.45f,-.71f,-.59f):
        world==12?new Vector3(-.573f,-1,.725f):
        world==9?new Vector3(-.87f,-.56f,.43f):
        world==8?new Vector3(.641f,-1,.43f):
        world==7?new Vector3(.495f,-1,.725f):
        world==6?new Vector3(.318f,-.44f,-1):
        world==5?new Vector3(-.51f,-1,.56f):
        world==4?new Vector3(.24f,-.94f,-.43f):world==3?new Vector3(-.6f,-.31f,-1):world==StreetIndex.Spore?new Vector3(-.61f,-1,.34f):new Vector3(-.546f,-1,-.664f));
    void SetParcelLight(int world){
        SetLooseLight(world);
        if(droppedMetal){
            droppedMetal.SetFloat("_Film",world==StreetIndex.Paris?1:0);
            droppedMetal.SetFloat("_Wet",world==4||world==StreetIndex.Gorge||world==StreetIndex.Sunshower||world==StreetIndex.Moor?1:0);
        }
    }
    void Atmosphere(int world){
        SetParcelLight(world);
        Shader.SetGlobalFloat("_TerraceLight",0);
        Shader.SetGlobalFloat("_LaneDusk",world==3?1:0);
        Shader.SetGlobalFloat("_Rainport",world==4?1:0);
        Shader.SetGlobalFloat("_Jacaranda",world==5?1:0);
        Shader.SetGlobalFloat("_Clockhaven",world==6?1:0);
        Shader.SetGlobalFloat("_Orbit",world==7?1:0);
        Shader.SetGlobalFloat("_Aero",world==8?1:0);
        Shader.SetGlobalFloat("_Rime",world==9?1:0);
        // Keep the original bicycle, drains and walking surface in register with the rail yard.
        if(sharedStreet!=null&&sharedStreet.Length>0&&zoneSkin&&usualSkin){
            Material skin=world==StreetIndex.Spore?sporeSkin:world==StreetIndex.Plain?plainSkin:world==StreetIndex.Bastion?bastionSkin:world==StreetIndex.Pomegranate?narSkin:world==StreetIndex.Matera?materaSkin:world==StreetIndex.Arles?arlesSkin:world==StreetIndex.Gorge?gorgeSkin:world==StreetIndex.Expressionism?woodcutSkin:world==StreetIndex.Shambhala?ridgeSkin:world==StreetIndex.Sunshower?showerSkin:world==StreetIndex.Sunrise?sunriseSkin:world==StreetIndex.Futuro?dinamoSkin:world==StreetIndex.Moor?moorSkin:world==StreetIndex.Haifeng?hfSkin:world==StreetIndex.Portico?porticoSkin:world==StreetIndex.Zone?zoneSkin:usualSkin;
            if(sharedStreet[0]&&sharedStreet[0].sharedMaterial!=skin)
                foreach(var r in sharedStreet)if(r)r.sharedMaterial=skin;
        }
        SetDay(world);
        LightSpore(world);
        StreetTextures(world);
        Shader.SetGlobalFloat("_Trio",world>=10&&world<=12?world-9:0);
        Shader.SetGlobalFloat("_Undertow",world==Unlisted?1:0);
        if(world!=0&&RenderSettings.sun)RenderSettings.sun.transform.rotation=SunAngle(world);
    }
    void OnEnable(){Atmosphere(World);}
    void OnDisable(){ClearPassage(true);wrist?.Dispose();wrist=null;PauseSigns();VeilWait(0);ResetTravel();Atmosphere(0);Shader.SetGlobalFloat("_FallMask",0);}

    bool Blocked(Vector3 at,Transform root){
        if(hfLeft!=null&&hfLeft.Length>1&&root==Street(StreetIndex.Haifeng).transform&&Mathf.Abs(at.x)>HaifengEdge(at.x,at.z))return true;
        var delta=Vector3.up*(body.height*.5f-body.radius);
        var centre=at+body.center;
        int n=Physics.OverlapCapsuleNonAlloc(centre-delta,centre+delta,body.radius-.02f,overlaps,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        for(int j=0;j<n;j++)if(overlaps[j].transform.IsChildOf(root))return true;
        return false;
    }
    void ShowWorld(int world){
        for(int i=1;i<=Worlds;i++)Street(i).SetActive(world==i||RetainStreet(i));
        if(undertow)undertow.SetActive(world==Unlisted);
        if(hills)hills.SetActive(world==1||world==3);
        if(hillWall)hillWall.enabled=world<13&&world!=StreetIndex.Spore;
        Atmosphere(world);
    }
    void Switch(int world){
        if(!terrace||!afternoon||world==World||world>Worlds||(world<1&&(world!=Unlisted||!undertow)))return;
        LeaveStool();
        var released=DepartCargo();
        BeginPassage(world);
        if(departingView!=null&&released!=null)departingView.parcel=released;
        ShowWorld(world);
        if(world==6)steamAway=0;
        if(departingView!=null)PrepareDestination(world);
        VeilTravel(world);
        if(sound)sound.Choose(world);
        if(!body.enabled)return;
        var p=Arrival(world);
        if(p==transform.position)return;
        body.enabled=false;transform.position=p;body.enabled=true;
        FinishLanding();
    }
    Vector3 Arrival(int world){
        // The player and menu camera use the same clearance at a narrow door.
        Physics.SyncTransforms();
        var target=Street(world).transform;
        var p=transform.position;
        // The back gate and planter in the blue street project in
        // front of the common end fence. Keep the eyes on the lane side.
        if(world==8&&p.z<AeroBackStop){
            p.y-=.072f*(AeroBackStop-p.z);p.z=AeroBackStop;
        }
        // Side paths rejoin at their current station. Never shift along the street.
        if(world!=StreetIndex.Moor&&Mathf.Abs(p.x)>2.74f){
            p.x=0;
            p.y=-.072f*p.z+.025f;
        }
        while(p.x!=0 && Blocked(p,target))p.x=Mathf.MoveTowards(p.x,0,.04f);
        return p;
    }

    void Awake(){
        proof=Array.IndexOf(Environment.GetCommandLineArgs(),"-streetProof")>=0;
        ReadLens(proof?null:PlayerPrefs.GetString(lensPref,""));
        QualitySettings.antiAliasing=4;
        QualitySettings.shadows=ShadowQuality.All;
        QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
        QualitySettings.shadowDistance=66f;
        QualitySettings.shadowCascades=4;
        QualitySettings.shadowCascade4Split=new Vector3(.095f,.258f,.55f);
        body=GetComponent<CharacterController>();
        standingHeight=body.height;standingCenter=body.center;
        eye.GetComponent<Contact>().player=this;
        sound=gameObject.AddComponent<SummerSound>();
        sound.Choose(World);
        yaw=angle.y; pitch=angle.x;
        PrepareSoldier();
        PrepareMerchants();
        if(proof){Application.runInBackground=true;StartCoroutine(Proof());}
        else {PrepareHands();PrepareCargo();Lock(true);}
    }
    void Lock(bool on){
        Cursor.visible=!on;Cursor.lockState=on?CursorLockMode.Locked:CursorLockMode.None;
    }
    void Place(Vector3 v,float a,float b){
        pressPending=false;
        carried=drive=Vector3.zero;
        LeaveStool();
        body.enabled=false;ResetStance();transform.position=v;body.enabled=true;
        yaw=a;pitch=b;
        ClearFootWater();
        eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
        eye.transform.localPosition=Vector3.up*height;
        step=pace=groundSpeed=gravity=0;jumping=false;velocity=Vector3.zero;targetFov=Lens.fov;
        soldierRig?.Reset();SoldierPose(Vector3.zero,0);
    }
    // Sample before the wrist changes state or the last queued Tab lands.
    bool TossKey(bool q,bool watch,bool travel,int shortcut)=>
        q&&!watch&&!travel&&shortcut==0&&!StowForWatch&&HasThrowable;
    void Update(){
        if(proof)return;
        if(!Application.isFocused||settingsOpen||chapter==Beat.Torn||Cursor.lockState!=CursorLockMode.Locked)pressPending=false;
        if(!Application.isFocused){if(inventoryOpen)CancelItemDrag();return;}
        float veilDelta=Mathf.Min(Time.unscaledDeltaTime,.2f);
        if(chapter==Beat.Torn){
            if(Input.GetKeyDown(KeyCode.M))sound.ToggleMute();
            TickVeil(veilDelta);return;
        }
        if(InMoor&&!settingsOpen&&!falling)TickFell();
        if(undertow&&undertow.activeSelf&&!settingsOpen){
            noon+=Time.deltaTime;
            Shader.SetGlobalFloat("_Noon",noon);
        }
        if(Input.GetKeyDown(KeyCode.M))sound.ToggleMute();
        if(Input.GetKeyDown(KeyCode.F11))ToggleScreen();
        if(inventoryOpen){InventoryKeys();if(inventoryOpen)PaintPortrait(Time.unscaledTime);return;}
        if(Input.GetKeyDown(KeyCode.B)&&!settingsOpen&&!falling&&menuInk&&cargo!=null){
            OpenInventory();return;
        }
        if(Input.GetKeyDown(KeyCode.F2)&&menuInk&&afternoon&&terrace&&dusk){
            if(lensPage)LeaveLens();
            else{
                bool direct=!settingsOpen;
                if(direct)OpenSettings(true);
                ShowLens(direct);
            }
            return;
        }
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(lensPage)LeaveLens();
            else if(settingsOpen)CloseSettings(false);
            else if(afternoon&&terrace&&dusk&&menuInk)OpenSettings();
            else Lock(Cursor.lockState!=CursorLockMode.Locked);
            return;
        }
        if(settingsOpen){SettingsKeys();return;}
        TickCoreStory(veilDelta);
        BreatheSpores(veilDelta);
        if(Input.GetMouseButtonDown(0)&&Cursor.lockState!=CursorLockMode.Locked){Lock(true);return;}
        if(falling){TickFall(Mathf.Min(.0625f,Time.unscaledDeltaTime));return;}
        int shortcut=Shortcut();
        bool use=Input.GetKeyDown(KeyCode.E),q=Input.GetKeyDown(KeyCode.Q);
        bool watch=Input.GetKeyDown(KeyCode.F),travel=Input.GetKeyDown(KeyCode.Tab);
        bool interact=use&&!wristRaised&&!watch&&!travel&&shortcut==0;
        bool toss=TossKey(q,watch,travel,shortcut);
        if(shortcut!=0)DirectTravel(shortcut);
        else if(terrace){
            if(watch)ToggleWrist();
            int turn=(use?1:0)-(q?1:0);
            WristKeys(Time.unscaledTimeAsDouble,turn,travel);
            if(falling)return;
        }
        if(Cursor.lockState!=CursorLockMode.Locked)return;
        float dt=Mathf.Min(Time.deltaTime,.055f);
        float look=LensSpeed;
        yaw+=Input.GetAxisRaw("Mouse X")*look;
        pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*look,-83,87);
        bool run=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
        Vector3 raw=new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
        Vector3 feet=transform.position;
        StreetCorner(raw,run,Input.GetKeyDown(KeyCode.Space),Input.GetKeyDown(KeyCode.G),dt,
            ControlHeld&&(shortcut==0||LowStance));
        eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
        SoldierPose((transform.position-feet)/Mathf.Max(.001f,dt),dt);
        StreetLens(Input.mouseScrollDelta.y,Input.GetMouseButton(1),dt);
        HandleCargoKeys(dt,interact||Input.GetMouseButtonDown(2),Input.GetKeyDown(KeyCode.X),
            Input.GetMouseButtonDown(0),Input.GetMouseButton(1),toss,Input.GetKeyDown(KeyCode.R),Input.GetKeyDown(KeyCode.V));
        TickVeil(veilDelta);
    }
    const float AeroBackStop=-12.44f;
    void Advance(Vector3 raw,bool run,bool jump,float dt,bool crouch=false){
        if(settingsOpen||dt<=0)return;
        bool grounded=body.isGrounded&&!jumping;
        StepStance(crouch,dt);
        run&=!LowStance;
        float rate=LowStance?SneakSpeed:run?1.88f:1;
        Vector3 wish=Quaternion.Euler(0,yaw,0)*Vector3.ClampMagnitude(raw,1)*(speed*rate);
        // Fast ground stops and counter-strafes, limited steering in the air.
        // Keep the street's walk / sprint / sneak caps and footstep distances.
        float acceleration=!grounded?4.6f:wish.sqrMagnitude<.001f?24:
            Vector3.Dot(velocity,wish)<0?34:19;
        velocity=Vector3.MoveTowards(velocity,wish,dt*acceleration);
        if(grounded&&jump){gravity=4.8f;jumping=true;grounded=false;}
        // Integrate the arc at the midpoint to keep the jump height stable
        // at different frame rates. Ground contact follows the downhill grade.
        float up=grounded?-2:gravity-9*dt;
        gravity=grounded?-2:Mathf.Max(-12,gravity-18*dt);
        var old=transform.position;
        var motion=(velocity+Vector3.up*Mathf.Max(-12,up))*dt;
        if(World==StreetIndex.Haifeng)motion=SlideHF(old,motion,wish,dt);
        if(World==8&&motion.z<0)motion.z=Mathf.Max(motion.z,Mathf.Min(0,AeroBackStop-old.z));
        var flags=body.Move(motion);
        if((flags&CollisionFlags.Above)!=0)gravity=Mathf.Min(0,gravity);
        float travelled=Vector3.ProjectOnPlane(transform.position-old,Vector3.up).magnitude;
        if((flags&CollisionFlags.Below)!=0){
            if(jumping&&gravity<=0){jumping=false;sound.Land();}
            else if(!jumping&&wish.sqrMagnitude>.0001f)sound.Track(travelled,run,LowStance);
        }else travelled=0;
        step+=travelled*(LowStance?5.62f:run?3.64f:4.21f);
        groundSpeed=travelled/Mathf.Max(.0001f,dt*speed);
        pace=Mathf.Lerp(pace,Mathf.Clamp01(groundSpeed),dt*8);
        // No extra head motion when walking through the long arcades.
        float bob=World==StreetIndex.Portico?0f:Mathf.Sin(2*step)*.010f*pace*(Lens.bob*.01f);
        eye.transform.localPosition=Vector3.up*(height-stanceDrop+bob*(LowStance?.42f:1));
        if(undertow&&undertow.activeSelf)WalkLoop(wish.z,dt);
    }
    IEnumerator Proof(){
        yield return null;yield return null;
        string[] args=Environment.GetCommandLineArgs();
        string path=args[Array.IndexOf(args,"-streetProof")+1];
        Directory.CreateDirectory(path);
        Debug.Log("Alley graphics: "+SystemInfo.graphicsDeviceName+" | "+SystemInfo.graphicsDeviceType);
        if(Array.IndexOf(args,"-streetStory")>=0){yield return CoreStoryProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMerchants")>=0){yield return MerchantProof(path);yield break;}
        if(Array.IndexOf(args,"-streetSoldier")>=0){yield return SoldierProof(path);yield break;}
        if(Array.IndexOf(args,"-streetSpore")>=0){yield return SporeProof(path);yield break;}
        if(Array.IndexOf(args,"-streetInventory")>=0){yield return InventoryProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMask")>=0){yield return MaskProof(path);yield break;}
        if(Array.IndexOf(args,"-streetStance")>=0){yield return StanceProof(path);yield break;}
        if(Array.IndexOf(args,"-streetGunKeys")>=0){yield return GunKeysProof(path);yield break;}
        if(Array.IndexOf(args,"-streetPunch")>=0){yield return PunchProof(path);yield break;}
        if(Array.IndexOf(args,"-streetRain")>=0){yield return WristRainProof(path);yield break;}
        if(Array.IndexOf(args,"-streetStrike")>=0){yield return StrikeProof(path);yield break;}
        if(Array.IndexOf(args,"-streetSidearm")>=0){yield return SidearmProof(path);yield break;}
        if(Array.IndexOf(args,"-streetWave")>=0){yield return WaveProof(path);yield break;}
        if(Array.IndexOf(args,"-streetFieldBook")>=0){yield return FieldBookProof(path);yield break;}
        if(Array.IndexOf(args,"-streetOptics")>=0){yield return PassageOpticsProof(path);yield break;}
        if(Array.IndexOf(args,"-streetWrist")>=0){yield return WristProof(path);yield break;}
        if(Array.IndexOf(args,"-streetAtelier")>=0){AtelierViews(path,1600);Application.Quit();yield break;}
        if(Array.IndexOf(args,"-streetGrid")>=0){yield return GridProof(path);yield break;}
        if(Array.IndexOf(args,"-streetLens")>=0){yield return LensProof(path,args);yield break;}
        if(Array.IndexOf(args,"-streetPlain")>=0){yield return PlainProof(path);yield break;}
        if(Array.IndexOf(args,"-streetBastion")>=0){yield return FortProof(path);yield break;}
        if(Array.IndexOf(args,"-streetPomegranate")>=0){yield return NarProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMatera")>=0){yield return MateraProof(path);yield break;}
        if(Array.IndexOf(args,"-streetGorge")>=0){yield return GorgeProof(path);yield break;}
        if(Array.IndexOf(args,"-streetArles")>=0){yield return ArlesProof(path);yield break;}
        if(Array.IndexOf(args,"-streetArlesFilm")>=0){yield return ArlesFilm(path);yield break;}
        if(Array.IndexOf(args,"-streetExpressionism")>=0){yield return ExpressionismProof(path);yield break;}
        if(Array.IndexOf(args,"-streetExpressionismFilm")>=0){yield return ExpressionismFilm(path);yield break;}
        if(Array.IndexOf(args,"-streetSunshower")>=0){yield return SunshowerProof(path);yield break;}
        if(Array.IndexOf(args,"-streetShambhala")>=0){yield return RidgeProof(path);yield break;}
        if(Array.IndexOf(args,"-streetSunriseFilm")>=0){yield return SunriseFilm(path);yield break;}
        if(Array.IndexOf(args,"-streetSunrise")>=0){yield return SunriseProof(path);yield break;}
        if(Array.IndexOf(args,"-streetVeil")>=0){yield return VeilProof(path);yield break;}
        if(Array.IndexOf(args,"-streetAudio")>=0){yield return StreetAudioCheck(path);yield break;}
        if(Array.IndexOf(args,"-streetKerbs")>=0){yield return KerbProof();yield break;}
        if(Array.IndexOf(args,"-streetMoorFilm")>=0){yield return MoorFilm(path);yield break;}
        if(Array.IndexOf(args,"-streetFuturo")>=0){yield return FuturoProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMoor")>=0){yield return MoorProof(path);yield break;}
        if(Array.IndexOf(args,"-streetDongmen")>=0){yield return DongmenProof(path);yield break;}
        if(Array.IndexOf(args,"-streetPortico")>=0){yield return PorticoProof(path);yield break;}
        if(Array.IndexOf(args,"-streetZone")>=0){yield return ZoneProof(path);yield break;}
        if(Array.IndexOf(args,"-streetEmpire")>=0){yield return EmpireProof(path);yield break;}
        if(Array.IndexOf(args,"-streetShaft")>=0){yield return CheckShaft(path);yield break;}
        if(Array.IndexOf(args,"-streetParis")>=0){yield return ParisProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMemory")>=0){yield return MemoryProof(path);yield break;}
        if(Array.IndexOf(args,"-streetVista")>=0){yield return VistaProof(path);yield break;}
        if(Array.IndexOf(args,"-streetMotion")>=0){yield return MotionProof(path);yield break;}
        if(Array.IndexOf(args,"-streetCourtyard")>=0){yield return CourtyardProof(path);yield break;}
        if(Array.IndexOf(args,"-streetDistrict")>=0){yield return DistrictProof(path);yield break;}
        if(Array.IndexOf(args,"-streetCraft")>=0){yield return CraftProof(path);yield break;}
        if(Array.IndexOf(args,"-streetEight")>=0){yield return EightProof(path);yield break;}
        if(undertow&&Array.IndexOf(args,"-streetLoopMovie")>=0){
            yield return RecordLoop(path);
            yield break;
        }
        if(undertow&&Array.IndexOf(args,"-streetTaps")>=0){
            yield return CheckTaps(path,Array.IndexOf(args,"-streetMovie")>=0);
            yield break;
        }
        if(Array.IndexOf(args,"-streetCrossings")>=0){
            yield return CheckCrossings(path);
            yield break;
        }
        if(Array.IndexOf(args,"-streetMovie")>=0){
            int which=Array.IndexOf(args,"-streetWorld");
            if(which>=0&&which+1<args.Length&&int.TryParse(args[which+1],out int id)&&id>0&&id<=Worlds)Switch(id);
            yield return Tour(path,Array.IndexOf(args,"-streetPan")>=0);Application.Quit();yield break;
        }
        Snap(path,"Start",1920);
        if(terrace && Array.IndexOf(args,"-streetLightStudy")>=0){
            var light=RenderSettings.sun.transform;
            var previous=light.rotation;
            Vector3[] directions={new Vector3(-.41f,-1,.61f),new Vector3(-.48f,-1,1.63f),
                new Vector3(-.67f,-1,-1.246f),new Vector3(-.625f,-1,-.51f),
                new Vector3(-.33f,-1,-1.485f),new Vector3(.32f,-1,1.24f)};
            if(patio)directions=new[]{new Vector3(-.595f,-1,-.546f),new Vector3(-.48f,-1,.987f),
                new Vector3(-.55f,-1,-.772f),new Vector3(-.577f,-1,.347f),
                new Vector3(-.32f,-1,-.677f),new Vector3(.462f,-1,.863f)};
            for(int j=0;j<directions.Length;j++){
                light.rotation=Quaternion.LookRotation(directions[j]);
                Snap(path,"Study-"+j,1024);
            }
            light.rotation=previous;
        }
        bool transfer=true;
        if(terrace){
            Switch(1);Snap(path,"Afternoon",1600);
            transfer=afternoon.activeSelf&&!terrace.activeSelf;
            Switch(StreetIndex.Spore);Snap(path,"Spore",1600);
            transfer&=terrace.activeSelf&&!afternoon.activeSelf&&transform.position==start;
            if(dusk){Switch(3);transfer&=dusk.activeSelf&&!terrace.activeSelf&&transform.position==start;}
            if(rain){Snap(path,"Dusk",1280);Switch(4);transfer&=Raining&&!dusk.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(patio){Snap(path,"Night",1280);Switch(5);transfer&=World==5&&!rain.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(steam){Snap(path,"Petals",1280);Switch(6);transfer&=InSteam&&!patio.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(orbit){Snap(path,"Steam",1280);Switch(7);transfer&=World==7&&!steam.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(aero){Snap(path,"Orbit",1280);Switch(8);transfer&=World==8&&!orbit.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(rime){Snap(path,"Aero",1280);Switch(9);transfer&=InRime&&!aero.activeSelf&&!hills.activeSelf&&transform.position==start;}
            if(baroque)Snap(path,"Winter",1280);
            for(int w=10;w<=Worlds;w++){
                Switch(w);transfer&=World==w&&!Street(w-1).activeSelf&&transform.position==start;
                Snap(path,"Arrival"+w,1920);
            }
        }
        for(int i=0;i<540;i++){
            body.Move(new Vector3(0,-.045f,.1f));
            if(terrace && i%50==13){
                var p=transform.position;var r=eye.transform.rotation;
                for(int j=1;j<=Worlds;j++)Switch(j);
                transfer&=p==transform.position&&r==eye.transform.rotation;
            }
            if(i==159||i==353||i==498||i==446){
                eye.transform.localRotation=Quaternion.Euler(i==498?2:-3,0,0);
                Snap(path,"Walk-"+i,1600);
            }
        }
        Vector3 end=transform.position;
        if(dusk){
            Switch(1);Snap(path,"SummerEdge",1280);Switch(2);Snap(path,"TerraceEdge",1280);
            Switch(3);Snap(path,"Signal",1920);
            if(rain){Switch(4);eye.transform.localRotation=Quaternion.Euler(-8.5f,0,0);Snap(path,"Harbour",1920);}
            if(patio){Switch(5);eye.transform.localRotation=Quaternion.Euler(4,0,0);Snap(path,"Valley",1920);}
            if(steam){
                Switch(6);eye.transform.localRotation=Quaternion.Euler(1.3f,0,0);eye.fieldOfView=62;
                Snap(path,"Lock",1920);eye.fieldOfView=56;
            }
            if(orbit){
                Switch(7);eye.transform.localRotation=Quaternion.Euler(.5f,1,0);eye.fieldOfView=63;
                orbit.GetComponent<Skyrail>().Pose(20.13f);
                Snap(path,"Park",1920);eye.fieldOfView=56;
            }
            if(aero){
                Switch(8);eye.transform.localRotation=Quaternion.Euler(-2,1,0);eye.fieldOfView=62;
                Snap(path,"Meadow",1920);eye.fieldOfView=56;
            }
            if(rime){
                Switch(9);eye.transform.localRotation=Quaternion.Euler(-10,0,0);eye.fieldOfView=64;
                Snap(path,"Mass",1920);eye.fieldOfView=56;
            }
            if(baroque)Switch(Worlds);
            var lightView=eye.transform.localRotation;
            float field=eye.fieldOfView;
            void Inspect(string label,float tilt,float yaw,float fov=56,int width=1280){
                eye.transform.localRotation=Quaternion.Euler(tilt,yaw,0);
                eye.fieldOfView=fov;
                Snap(path,label,width);
            }
            Inspect("Down",11.5f,-11.6f,49,1920);
            Inspect("Overlook",13.2f,-11.4f,50.5f,1920);
            Inspect("Basin",22,0,56,1920);
            Inspect("West",33,-33);Inspect("East",29,32);
            Inspect("Foot",55,0);Inspect("Cinema",12,24,34,1600);
            Inspect("Courtyard",15,-22,32,1600);
            Switch(1);Inspect("SummerDown",24,0);
            Switch(2);Inspect("TerraceDown",24,0);
            Switch(Worlds);eye.fieldOfView=field;eye.transform.localRotation=lightView;
            transfer&=end==transform.position;
        }
        for(int i=0;i<100;i++)body.Move(new Vector3(-.1f,-.04f,0));
        Vector3 left=transform.position;
        if(dusk){eye.transform.localRotation=Quaternion.Euler(22,-53,0);Snap(path,"FarLeft",1280);}
        for(int i=0;i<200;i++)body.Move(new Vector3(.1f,-.04f,0));
        Vector3 right=transform.position;
        if(dusk){eye.transform.localRotation=Quaternion.Euler(22,53,0);Snap(path,"FarRight",1280);}
        Place(start,0,0);
        for(int i=0;i<180;i++)body.Move(new Vector3(0,-.04f,-.1f));
        Vector3 back=transform.position;
        bool ok=end.z>50 && end.z<52 && Mathf.Abs(end.y+.072f*end.z)<.15f && left.x>-3.4f&&left.x< -2f &&right.x<3.4f&&right.x>2f&&back.z> -14&&back.z< -13;
        if(terrace){
            // A post in Afternoon coincides with empty paving in Terraces.
            Place(new Vector3(2.256f,-.072f*7.17f+.03f,7.17f),31,8);
            Switch(1);
            transfer&=transform.position.x<2.24f&&!Blocked(transform.position,afternoon.transform);
            Switch(Worlds);
        }
        ok&=transfer;
        Debug.Log($"LANE CHECK {ok} switch={transfer} end={end}, sides={left} {right} back={back}");
        Place(new Vector3(.45f,-.072f*15+.03f,15),190,-6);
        Snap(path,"Reverse",1600);
        Place(new Vector3(.9f,-.072f*6+.03f,6),-62,-9);
        Snap(path,"Door",1600);
        if(rain){
            Place(new Vector3(-.46f,-.072f*2.31f+.03f,2.31f),51,12);
            eye.fieldOfView=45;
            for(int w=1;w<=Worlds;w++){Switch(w);Snap(path,"Anchor"+w,1280);}
            eye.fieldOfView=56;
            if(baroque){
                TrioProof(path);Application.Quit(ok?0:2);yield break;
            }
            if(rime){
                WinterProof(path);
                Application.Quit(ok?0:2);yield break;
            }
            if(aero){
                MeadowProof(path);
                Application.Quit(ok?0:2);yield break;
            }
            if(orbit){
                void AtOrbit(string label,float x,float z,float yaw,float pitch,float fov=56){
                    Place(new Vector3(x,-.072f*z+.025f,z),yaw,pitch);eye.fieldOfView=fov;
                    Snap(path,label,1920);
                }
                AtOrbit("Nook",.69f,.2f,-43,1);
                AtOrbit("Home",-.65f,1.15f,36,-9);
                AtOrbit("Mail",.72f,2.12f,-32,-7);
                AtOrbit("Garden",-.43f,9.62f,29,-2);
                AtOrbit("Soda",1.19f,20.56f,-44,-4);
                AtOrbit("Upper",-.66f,27.13f,44,-13);
                AtOrbit("Bay",.62f,34.72f,-41,-7);
                AtOrbit("Back",-.36f,-3.46f,182,-6);
                AtOrbit("Hill",-.51f,51.13f,179,-6);
                AtOrbit("Rail",-.51f,51.47f,-2,9);
                AtOrbit("Horizon",-.42f,51.44f,2,-7.5f,49);
                Application.Quit(ok?0:2);yield break;
            }
            if(steam){
                void Look(string label,float x,float z,float turn,float tilt,float fov=56){
                    Place(new Vector3(x,-.072f*z+.025f,z),turn,tilt);eye.fieldOfView=fov;
                    Snap(path,label,1920);
                }
                Look("Clockmaker",.95f,.41f,-35,-12);
                Look("Fourteen",-.66f,1.16f,42,-3);
                Look("Gables",.38f,7.67f,-13,-26);
                Look("Back",.59f,-4.04f,178,-6);
                Look("Arch",-.42f,11,12,-14);
                Look("Boiler",-.91f,21.36f,49,-6);
                Look("Yard",1.66f,34.8f,-47,3);
                Look("UpHill",-.35f,50.45f,179,-9);
                Look("Engine",.01f,51.4f,12.4f,3.6f,36);
                Look("Balloon",-.64f,51.45f,-2,-18,45);
                Application.Quit(ok?0:2);yield break;
            }
            if(patio){
                void At(string label,float x,float z,float turn,float tilt){
                    Place(new Vector3(x,-.072f*z+.025f,z),turn,tilt);
                    Snap(path,label,1920);
                }
                At("Fountain",1.25f,33,-51,6);
                At("Spout",-.82f,37,-67,14);
                At("Violet",-1.36f,1.75f,39,-8);
                At("Patio",1.22f,12.6f,-55,-6);
                At("Stairs",-.85f,21.5f,56,-7);
                At("Roof",.05f,50,180,-8);
                At("Behind",-.7f,-5,175,-5);
                At("Bloom",.69f,3.33f,-18,-27);
                At("Corner",1.2f,27.6f,-35,-4);
                Application.Quit(ok?0:2);yield break;
            }
            Place(new Vector3(.9f,.10f,-.75f),-16,-12);Snap(path,"Ice",1600);
            Place(new Vector3(-.49f,-.072f*6+.02f,6),29,-6);Snap(path,"Laundrette",1600);
            Place(new Vector3(.16f,-.072f*21+.02f,21),-5,14);Snap(path,"Rain",1600);
            Place(new Vector3(-.32f,-.072f*35+.02f,35),4,-5);Snap(path,"Out",1600);
        }else if(dusk){
            Place(new Vector3(.88f,.09f,-.8f),-23,-13);
            Snap(path,"Mosaic",1920);
            Place(new Vector3(-.61f,-.072f*2+.025f,2),59,-7);
            Snap(path,"Kitchen",1600);
            Place(new Vector3(.43f,-.072f*27+.025f,27),-64,-9);
            Snap(path,"Porch",1600);
        }else if(terrace){
            Place(new Vector3(1.52f,-.072f*2.42f+.03f,2.42f),-40,-16);
            Snap(path,"Stair",1920);
            Place(new Vector3(-1.3f,-.072f*10+.03f,10),42,-12);
            Snap(path,"Court",1600);
        }
        Application.Quit(ok?0:2);
    }
    IEnumerator Tour(string path,bool atRail){
        Time.captureFramerate=30;
        sound.Export(Path.Combine(path,"Air.wav"),atRail);
        const int w=1600,h=900;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var shot=new Texture2D(w,h,TextureFormat.RGB24,false);
        eye.enabled=false;eye.targetTexture=rt;
        body.enabled=false;
        for(int i=0;i<30*SummerSound.seconds;i++){
            float t=i/30f, travel=World==Unlisted?SummerSound.TapeDistance(t):SummerSound.TourDistance(t),z=start.z+travel;
            float k=travel/48.65f;
            float x=start.x+.68f*Mathf.SmoothStep(0,1,k*1.8f)-.36f*Mathf.Sin(k*2*Mathf.PI);
            float look=1.34f-4.83f*Mathf.Sin(k*2*Mathf.PI)+.63f*Mathf.Sin(14*k);
            float tilt=-3.0f-1.69f*Mathf.Sin(k*4*Mathf.PI)+2.09f*Mathf.SmoothStep(0,1,k);
            if(atRail){
                // Let the viewer follow the path from the courtyard to the
                // stairs and then look up again without moving the player.
                float Drift(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
                x=-.56f;z=51.52f;travel=0;
                look=-2.5f-8.9f*Drift(.45f,4.48f)-9.2f*Drift(5,8.92f)
                    +44.3f*Drift(9,16.37f)-22.1f*Drift(17.38f,21.65f);
                tilt=-2.7f+15.9f*Drift(.49f,4.62f)+2.3f*Drift(5,8.75f)
                    +11.8f*Drift(8.9f,11.89f)-15.9f*Drift(11.89f,16.28f)-14.1f*Drift(17.28f,21.61f);
                eye.fieldOfView=56-5.5f*Drift(.39f,4.53f)-13.5f*Drift(5,8.93f)
                    +16.6f*Drift(9,11.82f)-15.2f*Drift(12.02f,16.52f)+17.6f*Drift(17.33f,21.78f);
            }else if(World==Unlisted){
                HiddenJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(World==StreetIndex.Plain){
                float Drift(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
                float home=Drift(.34f,2.4f)-Drift(2.55f,4.32f);
                float shops=Drift(3.32f,5.16f)-Drift(5.45f,7.1f);
                float school=Drift(7.46f,9.21f)-Drift(9.8f,11.72f);
                float open=Drift(12.6f,16.6f);
                z+=3.98f*Mathf.SmoothStep(0,1,k);
                look=-31*(1-Drift(0,1.48f))+53*home-43*shops-41*school
                     -12*open+32*Drift(16.54f,18.77f)-19*Drift(19.05f,21.49f);
                tilt=-6+2*home+2*shops-6*school-6*(Drift(11.7f,13.93f)-Drift(14.27f,16.4f));
                eye.fieldOfView=64+3*home-14*open-9*Drift(18.73f,21.56f);
            }else if(World==StreetIndex.Bastion){
                FortJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(World==StreetIndex.Pomegranate){
                NarJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(World==StreetIndex.Shambhala){
                RidgeJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(World==StreetIndex.Sunshower){
                float Cue(float from,float to)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,t));
                float home=Cue(.38f,2.82f)-Cue(2.97f,5.34f);
                float shrine=Cue(10.79f,13.68f)-Cue(13.74f,16.09f);
                float canopy=Cue(6.51f,8.04f)-Cue(8.06f,10.82f);
                float valley=Cue(17.15f,21.05f);
                x-=.33f*home+.83f*shrine;
                z+=3.98f*Mathf.SmoothStep(0,1,k);
                look=1.34f+55*home+66*shrine-12*canopy+8*valley;
                tilt=-3+4*home-5*shrine-14*canopy-2*valley;
                eye.fieldOfView=56+6*home+5*shrine+7*canopy+3*valley;
            }else if(World==StreetIndex.Paris){
                ParisJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(World>=13){
                look+=Mathf.Sin(k*6.28f)*-12+24*Mathf.Sin(k*12.56f);
                tilt-=Mathf.Sin(k*3.14f)*8;
                eye.fieldOfView=61;
            }else if(InTrio){
                TrioJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(rime){
                WinterJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(aero){
                MeadowJourney(t,k,ref x,ref z,ref look,ref tilt);
            }else if(orbit){
                // Turn towards the bicycle before crossing its front wheel.
                float Ease(float from,float to)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,t));
                float towardDoor=Ease(1.32f,3.19f);
                float breakfast=Ease(.09f,1.30f)-towardDoor,porch=towardDoor-Ease(3.23f,5.24f);
                float Pan(float a,float b)=>Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.InverseLerp(a,b,k)),2);
                float kiosk=Pan(.293f,.532f);
                float terraceView=Pan(.556f,.744f),opening=Pan(.736f,.963f);
                x+=.627f*breakfast-.49f*porch+1.28f*kiosk-.36f*terraceView;
                look+=-29*breakfast+63*porch-31*kiosk+19*terraceView-7*opening;
                tilt+=3*breakfast+15*porch-4*kiosk-7*terraceView-4*opening+4*Mathf.SmoothStep(0,1,(k-.9f)*10);
                z+=3.958f*Mathf.SmoothStep(0,1,k);
                eye.fieldOfView=56+7*Mathf.SmoothStep(0,1,(k-.808f)*5.2f);
                orbit.GetComponent<Skyrail>().Pose(t);
            }else if(steam){
                float Glance(float a,float b)=>Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.InverseLerp(a,b,k)),2);
                float clock=Glance(.001f,.151f),bridge=Glance(.149f,.339f);
                float works=Glance(.313f,.527f),garden=Glance(.552f,.765f);
                x+=.543f*clock+.84f*garden-.61f*works;
                z+=3.95f*Mathf.SmoothStep(0,1,k);
                look+=-26*clock+7*bridge+28*works-17*garden+6*Mathf.SmoothStep(0,1,(k-.825f)*5.9f);
                tilt+=-8*clock-6*bridge-5*works+2*garden-6*Glance(.731f,.959f)+3*Mathf.SmoothStep(0,1,(k-.916f)*12);
                eye.fieldOfView=56+6*Mathf.SmoothStep(0,1,(k-.818f)*5.5f);
                steam.GetComponent<SteamTime>().SetTime(t);
            }else if(patio){
                float Glance(float a,float b)=>Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.InverseLerp(a,b,k)),2);
                float bike=Glance(.003f,.135f), garden=Glance(.124f,.365f);
                float stairs=Glance(.36f,.58f), fountain=Glance(.584f,.827f);
                x+=.95f*garden+1.16f*fountain-.57f*stairs;
                z+=3.96f*Mathf.SmoothStep(0,1,k);
                look+=31*bike-21*garden+23*stairs-45*fountain;
                tilt+=11*bike-7*garden-4*stairs+11*fountain+6*Mathf.SmoothStep(0,1,(k-.83f)*6);
            }else if(rain){
                float cafe=Mathf.Sin(Mathf.PI*Mathf.Clamp01(k/.23f));
                float wash=Mathf.Sin(Mathf.PI*Mathf.Clamp01((k-.23f)/.22f));
                float bicycle=Mathf.Sin(Mathf.PI*Mathf.Clamp01(k/.113f));
                x+=.45f*cafe*cafe;
                look+=20*bicycle*bicycle-8*cafe*cafe+15*wash*wash;
                tilt+=10*bicycle*bicycle-4*cafe*cafe-5*wash*wash+6*Mathf.Sin(Mathf.Clamp01((k-.46f)/.23f)*Mathf.PI);
                z+=3.99f*Mathf.SmoothStep(0,1,k);
                tilt-=4.89f*Mathf.SmoothStep(0,1,(k-.68f)*3.2f);
            }else if(dusk){
                float mural=Mathf.Sin(Mathf.Clamp01(k/.286f)*Mathf.PI);
                float kitchens=Mathf.Sin(Mathf.Clamp01((k-.25f)/.339f)*Mathf.PI);
                float porch=Mathf.Sin(Mathf.Clamp01((k-.55f)/.297f)*Mathf.PI);
                x+=1.49f*mural*mural;
                look+=-26*mural*mural+15*kitchens*kitchens-17*porch*porch;
                tilt-=13*mural*mural+7*kitchens*kitchens+5*porch*porch;
            }else if(terrace){
                // Glance up the folded stair and take in the connecting
                // gallery before settling on the skyline.
                float glance=Mathf.Sin(Mathf.Clamp01(k/.231f)*Mathf.PI);
                float passage=Mathf.Sin(Mathf.Clamp01((k-.193f)/.31f)*Mathf.PI);
                float yard=Mathf.Sin(Mathf.Clamp01((k-.433f)/.275f)*Mathf.PI);
                x+=glance*glance*.86f;
                look+=-16*glance*glance+10*yard*yard;
                tilt-=7*glance*glance+9*passage*passage+4*yard*yard;
            }
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*(height+.009f*Mathf.Sin(travel*2*Mathf.PI/.843f));
            eye.transform.localRotation=Quaternion.Euler(tilt,look,0);
            var prev=RenderTexture.active;eye.Render();RenderTexture.active=rt;
            shot.ReadPixels(new Rect(0,0,w,h),0,0,false);
            File.WriteAllBytes(Path.Combine(path,"Street"+i.ToString("D4")+".jpg"),shot.EncodeToJPG(95));
            RenderTexture.active=prev;
            if(i%150==0)Debug.Log("Tour "+i);
            yield return null;
        }
        eye.targetTexture=null;
        RenderTexture.ReleaseTemporary(rt);Destroy(shot);
        Debug.Log("Tour complete.");
    }
    void Snap(string path,string name,int w,int overrideHeight=0){
        int h=overrideHeight>0?overrideHeight:w*9/16;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var prev=RenderTexture.active;eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
        var t=new Texture2D(w,h,TextureFormat.RGB24,false);
        t.ReadPixels(new Rect(0,0,w,h),0,0);t.Apply();
        File.WriteAllBytes(Path.Combine(path,name+".png"),t.EncodeToPNG());
        eye.targetTexture=null;RenderTexture.active=prev;
        if(Application.isPlaying)Destroy(t);else DestroyImmediate(t);
        RenderTexture.ReleaseTemporary(rt);
    }
}
