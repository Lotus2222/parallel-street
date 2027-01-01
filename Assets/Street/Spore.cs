using UnityEngine;
using System.Collections;
using static UnityEngine.Mathf;

public partial class Walk {
    [HideInInspector] public Material sporeLens,sporeSkin;
    public bool InSpores=>World==StreetIndex.Spore;
    float clearance,sporeClock;
    float VeilAmount=>1-SmoothStep(0,1,clearance);
    void LightSpore(int id){
        bool here=id==StreetIndex.Spore;
        Shader.SetGlobalFloat("_SporeCity",here?1:0);
        if(!here)return;
        if(streetPaving)streetPaving.enabled=false;
        foreach(var texture in fellMaps)if(texture)Shader.SetGlobalTexture("_"+texture.name,texture);
        Shader.SetGlobalVector("_SporeSun",SunAngle(StreetIndex.Spore)*Vector3.back);
        SendSpores();
    }
    void SendSpores(){
        Shader.SetGlobalFloat("_BloomVeil",VeilAmount);
        Shader.SetGlobalFloat("_SporesTime",sporeClock);
        Shader.SetGlobalFloat("_SporesMotion",ForcedMotion);
    }
    void BreatheSpores(float dt){
        if(!InSpores){
            if(!RetainStreet(StreetIndex.Spore))clearance=0;
            return;
        }
        sporeClock+=dt;
        clearance=MoveTowards(clearance,MaskWorn?1:0,dt/(MaskWorn?6.8f:4.6f));
        SendSpores();
    }
    public void SporeImage(RenderTexture src,RenderTexture dest){
        if(!sporeLens.shader.isSupported){Graphics.Blit(src,dest);return;}
        Vector3 axis=eye.transform.forward;
        sporeLens.SetVector("_Look",axis);
        Graphics.Blit(src,dest,sporeLens);
    }
    void SporeViews(string path,int size){
        void Look(string name,float x,float z,float turn,float tilt,float field=56){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(tilt,turn,0);
            eye.fieldOfView=field;depthWait=0;depthWorld=0;
            Snap(path,name,size);
        }
        sporeClock=2.9f;
        for(int i=0;i<2;i++){
            string mode=i==0?"Dream":"Still";
            clearance=i;SendSpores();
            Look(mode+"Street",start.x,start.z,angle.y,angle.x);
            Look(mode+"Canopy",.4f,11.2f,-12,-10);
            Look(mode+"Gate",.15f,26.5f,3,-5);
            Look(mode+"Club",-.52f,14.93f,45,-3,68);
            Look(mode+"Parade",.31f,-3.81f,-8,-14,65);
            Look(mode+"Vinyl",1.46f,-2.76f,-49,-26,68);
            Look(mode+"Marquee",-1.19f,-2.06f,39,-21,69);
            Look(mode+"Procession",-.04f,48.94f,0,1,57);
            Look(mode+"Records",1.16f,-.17f,-58,-10,69);
            Look(mode+"Cafe",1.1f,16.48f,-68,-4,62);
            Look(mode+"Escape",-.5f,9.05f,137,-26,69);
            Look(mode+"Slope",-.3f,43.4f,0,1);
            Look(mode+"End",0,51.46f,0,6);
            Look(mode+"Return",.6f,48.1f,178,-7);
            Look(mode+"Door",-.6f,1.4f,66,-5);
            Look(mode+"Fungi",.6f,35.3f,48,8);
            Look(mode+"Choir",-.51f,51.37f,0,7,44);
            Look(mode+"Sky",-.5f,18,35,-49);
            Look(mode+"Wreath",-.88f,51.44f,-32,19,38);
        }
        clearance=.52f;SendSpores();
        Look("Half",0,51.46f,0,6);
        clearance=0;SendSpores();
    }
#if UNITY_EDITOR
    public void SporeStudy(string path){
        proof=true;ReadLens(null);eye.GetComponent<Contact>().player=this;
        Survey(StreetIndex.Spore-1);SporeViews(path,1280);
    }
#endif
    IEnumerator SporeProof(string path){
        int w=StreetIndex.Spore;
        bool ok=true;
        void Check(bool test,string what){Debug.Log("SPORE "+(test?"PASS ":"FAIL ")+what);ok&=test;}
        Place(start,angle.y,angle.x);DirectTravel(StreetIndex.Matera);TapTab(1);
        Check(World==w&&EarthCode(w)=="earth-1967"&&sound.Audible(w)&&!streetPaving.enabled&&pavingColliders[0].enabled,"arrival on shared slope");
        Check(sporeSkin.shader.isSupported&&sporeLens.shader.isSupported&&Street(w).GetComponentsInChildren<MeshRenderer>().Length>8,"mesh and shaders");
        PrepareVeil();
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(s=>s.window)&&haunts[w].Exists(s=>!s.window),"window and foot survey");
        for(int i=0;i<900;i++){Advance(Vector3.forward,true,false,1f/60);if(i%180==0)yield return null;}
        Check(transform.position.z>51.3f&&body.isGrounded,"unbroken descent");
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetSporeFilm")>=0){
            yield return SporeFilm(path);
        }else{
            SporeViews(path,1920);
            Place(start,angle.y,angle.x);
            OpenSettings();
            Check(selected==w&&MenuRow(w)==7&&StreetIndex.Position(w)==32,"last card");
            Snap(path,"Last",1600);CloseSettings(false);
        }
        Place(start,angle.y,angle.x);
        TapTab(3);Check(World==1&&streetPaving.enabled&&!Street(w).activeSelf,"wrap to first");
        TapTab(4);Check(World==3&&EarthCode(World)=="earth-1922","second stop");
        Debug.Log("SPORE CHECK "+ok);Application.Quit(ok?0:7);
    }
    IEnumerator SporeFilm(string path){
        const int fps=24;
        Time.captureFramerate=fps;
        for(int i=0;i<fps*23;i++){
            float t=i/(float)fps;
            float z=Lerp(38,51.45f,SmoothStep(0,1,t/6));
            clearance=Clamp01((t-6.1f)/6.8f);
            sporeClock=t+1.4f;SendSpores();
            float pan=SmoothStep(0,1,Clamp01((t-15)/6));
            Place(new Vector3(-.36f-.6f*pan,-.072f*z+.025f,z),-26*pan,Lerp(2,6,(z-38)/13.45f)+11*pan);
            eye.fieldOfView=56-11*SmoothStep(0,1,Clamp01((t-12)/8));
            Snap(path,"Film"+i.ToString("D4"),1440);
            yield return null;
        }
    }
}
