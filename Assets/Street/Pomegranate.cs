using UnityEngine;
using System.Collections;

public partial class Walk {
    [HideInInspector] public Material narSkin;
    [HideInInspector] public Texture2D narArt;
    bool OnNar=>World==StreetIndex.Pomegranate;
    void LightNar(){
        if(streetPaving)streetPaving.enabled=false;
        foreach(var tex in fellMaps)if(tex)Shader.SetGlobalTexture("_"+tex.name,tex);
        Shader.SetGlobalTexture("_NarLeaves",showerLeaves);
        Shader.SetGlobalTexture("_NarLoom",narArt);
        Shader.SetGlobalVector("_NarSun",SunAngle(StreetIndex.Pomegranate)*Vector3.back);
    }
    void NarJourney(float t,float k,ref float x,ref float z,ref float look,ref float tilt){
        float Ease(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        float court=Ease(.32f,1.97f)-Ease(3.14f,4.24f);
        float bike=Ease(4.14f,5.18f)-Ease(5.33f,7.17f);
        float chapel=Ease(8.27f,10.13f)-Ease(11.07f,12.84f);
        float stone=Ease(14.2f,15.75f)-Ease(16.15f,17.78f);
        float end=Ease(17.6f,21.1f);
        z+=3.91f*Ease(12,21);
        x+=.83f*chapel+.61f*stone+1.47f*court;
        look=1.3f+135*bike+(-91+Mathf.Clamp(z-3.15f,-3,3)*8)*court+83*chapel+49*stone-4*end;
        tilt=-4+6*bike+3*court-3*chapel+4*stone+6*end;
        eye.fieldOfView=57+7*bike-9*court-8*chapel-19*end;
    }
#if UNITY_EDITOR
    public void NarSetup(){
        proof=true;
        eye.GetComponent<Contact>().player=this;
        Survey(StreetIndex.Pomegranate-1);
    }
#endif
    public void NarPhotos(string path,int width){
        void Frame(string name,float x,float z,float turn,float tilt,float fov){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(tilt,turn,0);
            eye.fieldOfView=fov;
            Snap(path,name,width);
        }
        Frame("Lane",-.56f,-1.14f,1.34f,-3,56);
        Frame("Garnet",-.86f,2.43f,75,3,55);
        Frame("Still",1.97f,1.82f,87,23,43);
        Frame("Home",-1.18f,1.12f,61,-3,64);
        Frame("Door",.38f,3.4f,83,0,53);
        Frame("Table",1.28f,1.32f,78,16,39);
        Frame("Fruit",2.17f,1.42f,84,26,29);
        Frame("Loom",.21f,3.15f,-90,-8,50);
        Frame("Rug",.7f,3.15f,-90,-16,39);
        Frame("Vespers",.886f,3.15f,-90,-.74f,45);
        Frame("Twins",-1.34f,3.15f,-90,-21,29);
        Frame("Wool",-.79f,4.22f,-90,12,36);
        Frame("Linen",-2.24f,4.23f,-90,23,33);
        Frame("Wheel",-1.61f,1.77f,-90,14,36);
        Frame("Oblique",-.33f,-.34f,-54,-2,56);
        Frame("Tooling",2.08f,2.45f,85,-7,32);
        Frame("Paving",1.41f,11.87f,0,52,46);
        Frame("Path",-.78f,5.1f,4,22,62);
        Frame("Arch",.15f,9.2f,-3,-9,57);
        Frame("Vault",.7f,15.1f,-14,-5,62);
        Frame("Chapel",-1.68f,22.4f,85,-10,66);
        Frame("Altar",1.73f,23,90,-5,47);
        Frame("Court",.4f,28,4,-4,60);
        Frame("Stone",.98f,40.6f,79,0,53);
        Frame("Pass",-.74f,43.2f,0,-5,60);
        Frame("Church",-.21f,51.5f,0,-8,46);
        Frame("Valley",.22f,51.52f,0,-2,68);
        Frame("Fountain",-.37f,51.51f,-1,14,54);
        Frame("Gulf",.52f,51.5f,-39,21,63);
        Frame("Return",.48f,50.63f,180,-4,61);
        Frame("Gate",0,-8.73f,180,-11,58);
        Frame("Uphill",.27f,-13.58f,181,-6,60);
    }
    IEnumerator NarProof(string path){
        const int w=StreetIndex.Pomegranate;
        bool ok=true;
        void Check(bool v,string message){ok&=v;Debug.Log("NAR "+(v?"PASS ":"FAIL ")+message);}
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var mesh=bike.sharedMesh;var location=bike.transform.position;int saved=World;
        DirectTravel(w-1);Place(start,angle.y,angle.x);TapTab(2);
        yield return null;
        Check(OnNar&&Worlds==StreetIndex.Total&&EarthCode(w)=="earth-1969"&&w==14&&
            !Refuge(w)&&sound.Audible(w)&&transform.position==start,"transfer from summer break");
        Check(narSkin.shader.isSupported&&narArt&&showerLeaves&&
            !streetPaving.enabled&&pavingColliders[0].enabled&&bike.GetComponent<BoxCollider>().enabled&&
            bike.sharedMesh==mesh&&location==new Vector3(2.453f,-.072f*4.57f,4.57f),"original grade and bicycle");
        PrepareVeil();
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(s=>s.window)&&haunts[w].Exists(s=>!s.window),"window and road routes");
        NarPhotos(path,1920);
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();Snap(path,"Menu",1440);CloseSettings(false);
        Check(OnNar&&sound.Audible(w)&&!streetPaving.enabled,"silent preview and return");
        for(int i=0;i<22;i++)Advance(Vector3.forward,true,i==14,1f/60);
        var mid=transform.position;float vertical=gravity;
        for(int j=0;j<12;j++){
            TapTab(j+10);ok&=World==w%Worlds+1&&transform.position==mid&&gravity==vertical;
            DirectTravel(w);ok&=World==w&&transform.position==mid&&!streetPaving.enabled;
        }
        Check(ok&&jumping&&vertical>0,"transfer in air");
        Place(start,0,0);
        for(int i=0;i<934;i++)Advance(Vector3.forward,true,i==198,1f/60);
        Check(transform.position.z>51.3f&&body.isGrounded,"terrace "+transform.position);
        DirectTravel(saved);
        Check(World==saved&&streetPaving.enabled&&bike.sharedMesh==mesh&&bike.transform.position==location&&sound.Audible(saved),"original scene restored");
        Debug.Log("POMEGRANATE CHECK "+ok);Application.Quit(ok?0:7);
    }
}
