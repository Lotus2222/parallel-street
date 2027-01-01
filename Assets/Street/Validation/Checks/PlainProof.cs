using UnityEngine;
using System.Collections;

public partial class Walk {
    [HideInInspector] public Material plainSkin;
    public bool InPlain=>World==StreetIndex.Plain;
#if UNITY_EDITOR
    public void PlainSetup(){
        proof=true;eye.GetComponent<Contact>().player=this;eye.GetComponent<Contact>().optics=eye.GetComponent<RainOptics>();Survey(StreetIndex.Plain-1);
    }
#endif
    public void PlainPhotos(string path,int width){
        void Photo(string name,float x,float z,float yaw,float pitch,float field=59){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
            eye.fieldOfView=field;
            depthWait=0;depthWorld=0;
            Snap(path,name,width);
        }
        Photo("Start",start.x,start.z,angle.y,angle.x,56);
        Photo("Summit",.1f,-10.7f,0,-5,66);
        Photo("Middle",-.42f,21,1,-4,58);
        Photo("Bridge",.18f,34.12f,0,-6,60);
        Photo("Plain",-.19f,51.42f,0,-5,52);
        Photo("Panorama",0,50.76f,0,-5,40);
        Photo("Factory",1.62f,51.31f,20,-7,27);
        Photo("Statues",-.41f,50,-16,-8,26);
        Photo("Bank",1.56f,-5.84f,-55,-19,65);
        Photo("Shops",1.4f,3.04f,-44,-4,58);
        Photo("Fourteen",-.94f,2.13f,68,-6,67);
        Photo("School",1.61f,16,-49,-8,65);
        Photo("Housing",-1.09f,10.35f,58,-8,65);
        Photo("West",0,46,-82,0);
        Photo("East",-.64f,48,87,0);
        Photo("Return",0,49,180,-8,61);
        Photo("Top",0,-7.35f,180,-6,65);
        Photo("Hardware",1.7f,9.4f,-95,-4,53);
        Photo("Shutter",-.64f,7.6f,-69,0,56);
        Photo("SelfService",-.55f,3.05f,-90,0,53);
        Photo("Vestibule",-.15f,1.47f,-69,0,55);
        Photo("Doors",-.56f,-6.86f,-92,-8,51);
        Photo("Branch",1.63f,1.2f,-107,-18,70);
        Photo("Gate",1.72f,21.4f,-85,-14,62);
        Photo("Tower",1.73f,20.16f,-75,-20,62);
        Photo("Flats", -1.85f,1.15f,57,-30,73);
        Photo("Dorm", -1.7f,7.8f,51,-24,65);
        Photo("CanalWest",-1.3f,44,-90,-3,60);
        Photo("CanalEast",1.3f,44,90,-3,60);
        Photo("Hotel",-.3f,51.4f,-13.5f,-8,22);
        Photo("Lower",1.35f,46,-17,-1,65);
    }
    IEnumerator PlainProof(string path){
        const int w=StreetIndex.Plain;
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var mesh=bike.sharedMesh;var rot=bike.transform.rotation;
        bool Anchor()=>bike.sharedMesh==mesh&&bike.transform.rotation==rot&&
            bike.transform.position==new Vector3(2.453f,-.072f*4.57f,4.57f)&&
            bike.GetComponent<BoxCollider>().enabled&&bike.GetComponent<BoxCollider>().size==new Vector3(1.79f,1.07f,.45f);
        bool ok=true;
        void Check(bool pass,string name){
            ok&=pass;Debug.Log("PLAIN "+(pass?"PASS ":"FAIL ")+name);
        }
        DirectTravel(w-1);Place(start,angle.y,angle.x);
        TapTab(2);yield return null;
        Check(World==w&&EarthCode(w)=="earth-130"&&Worlds==32&&StreetIndex.Recording(w)==42&&sound.Audible(w)&&
            !Refuge(w)&&transform.position==start&&Anchor(),"slot 13, audio and anchor");
        bool mill=false,icons=false,line=false;
        foreach(var r in Street(w).GetComponentsInChildren<MeshRenderer>()){
            if(r.name=="PN Ironworks")mill=r.bounds.size.y>90&&r.bounds.size.x>170;
            if(r.name=="PN Three immortals")icons=r.bounds.size.y>35&&r.bounds.size.x>35;
            if(r.name=="PN Conveyor")line=true;
            if(r.name=="PN Entrance glazing")Check(r.sharedMaterial.shader.name=="Lane/PlainPane"&&
                r.sharedMaterial.shader.isSupported&&r.sharedMaterial.renderQueue>=3000&&r.bounds.size.z>14f,
                "transparent banking hall and ATM doors");
        }
        Check(icons&&mill&&line&&plainSkin&&plainSkin.shader.isSupported&&plainSkin.GetTexture("_PlainType")&&plainSkin.GetTexture("_PNDepth")&&
            streetPaving.enabled&&pavingColliders[0].enabled&&bike.GetComponent<MeshRenderer>().sharedMaterial==plainSkin,
            "monuments, pipeline, paving and night material");
        PrepareVeil();
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(site=>site.window)&&haunts[w].Exists(site=>!site.window),"ground and window encounters");
        body.enabled=false;PlainPhotos(path,1600);body.enabled=true;
        Place(start,angle.y,angle.x);
        OpenSettings();Snap(path,"Menu",1440);CloseSettings(false);
        Check(World==w&&Anchor()&&sound.Audible(w),"menu and audio");
        for(int i=0;i<22;i++)Advance(Vector3.forward,true,i==14,1f/60);
        var mid=transform.position;var view=eye.transform.rotation;
        float up=gravity;bool jumped=up>0&&jumping;
        for(int j=0;j<20;j++){
            TapTab(5+j);jumped&=World==w+1&&transform.position==mid&&gravity==up&&Anchor()&&!Street(w).activeInHierarchy;
            DirectTravel(w);jumped&=World==w&&transform.position==mid&&gravity==up&&Anchor()&&Quaternion.Angle(view,eye.transform.rotation)<.1f;
        }
        Check(jumped,"twenty airborne switches");
        for(int s=-1;s<=1;s++){
            Place(new Vector3(s*1.63f,start.y,start.z),180,0);
            for(int i=0;i<310;i++)Advance(Vector3.forward,true,i==174,1f/60);
            Check(body.isGrounded&&transform.position.z> -13.825f&&transform.position.z< -13.27f,"town "+transform.position);
            Place(new Vector3(s*1.63f,start.y,start.z),0,0);
            for(int i=0;i<960;i++)Advance(Vector3.forward,true,i==247||i==813,1f/60);
            Check(body.isGrounded&&transform.position.z>51.26f&&transform.position.z<51.8f,"bridge "+transform.position);
        }
        Place(start,angle.y,angle.x);bool isolated=true;
        for(int i=1;i<=Worlds;i++){
            if(i==w)continue;
            DirectTravel(w);isolated&=World==w&&streetPaving.enabled&&Anchor()&&Shader.GetGlobalFloat("_Season")==1;
            DirectTravel(i);
            isolated&=World==i&&Anchor()&&!Street(w).activeInHierarchy&&Shader.GetGlobalFloat("_Season")!=1;
            foreach(var surface in sharedStreet)if(surface)isolated&=surface.sharedMaterial!=plainSkin;
        }
        Check(isolated,"round trips to all other streets");
        Debug.Log("PLAIN CHECK "+ok);Application.Quit(ok?0:8);
    }
}

public partial class SummerSound {
    AudioSource plainTrain;
    float freightIn=9;
    void RailFreight(float dt){
        if(!plainTrain){plainTrain=Voice(false);plainTrain.clip=Sample("PlainFreight");plainTrain.mute=Muted;}
        freightIn-=dt;
        if(freightIn<=0){plainTrain.Play();freightIn=76;}
        if(!plainTrain.isPlaying)return;
        float t=plainTrain.time/plainTrain.clip.length;
        var offset=new Vector3(Mathf.Lerp(164,-114,t),-3,150)-ears.position;
        plainTrain.panStereo=.83f*Vector3.Dot(ears.right,offset.normalized);
        plainTrain.volume=.105f*Air*Air*Mathf.Clamp(124/offset.magnitude,.35f,1.1f);
    }
}