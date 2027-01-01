using System;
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
}
