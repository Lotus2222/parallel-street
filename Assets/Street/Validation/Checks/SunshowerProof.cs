using System.Collections;
using UnityEngine;

public partial class Walk {
#if UNITY_EDITOR
    public void ShowerSetup(){
        proof=true;
        eye.GetComponent<Contact>().player=this;
        foreach(var r in sharedStreet)r.sharedMaterial=showerSkin;
        RenderSettings.sun.transform.rotation=SunAngle(StreetIndex.Sunshower);
        Shader.SetGlobalFloat("_Season",18);
        LightSunshower();
    }
#endif
    public void ShowerPhotos(string path,int width){
        void Frame(string name,float x,float z,float turn,float tilt,float fov){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(tilt,turn,0);
            eye.fieldOfView=fov;
#if UNITY_EDITOR
            if(!Application.isPlaying)eye.GetComponent<RainOptics>().StudyShower(this);
#endif
            Snap(path,name,width);
        }
        Frame("Lane",-.56f,-1.14f,1.34f,-3,56);
        Frame("Home",-.76f,1.41f,60,-4,58);
        Frame("Door",.83f,2.51f,84,1,50);
        Frame("FirstGate",-.44f,7.9f,3,-7,54);
        Frame("Eaves",-.16f,11.76f,-127,-18,65);
        Frame("Paving",-.74f,4.92f,-19,27,62);
        Frame("Stone",.28f,1.25f,1,51,61);
        Frame("Flowers",.52f,-.7f,58,22,43);
        Frame("Water",1.28f,5.8f,25,42,51);
        Frame("Fox",1.26f,32.16f,74,4,37);
        Frame("Shrine",-.82f,31.23f,69,-9,61);
        Frame("Cedars",.59f,33.5f,-3,-6,59);
        Frame("Valley",-.13f,51.48f,6,-4,59);
        Frame("Island",.65f,51.48f,9,1,34);
        Frame("Return",.54f,48.9f,185,-14,57);
        Frame("Sun",.26f,42.75f,200,-27,66);
        Frame("Bark",-1.89f,36.29f,-60,-13,49);
        Frame("Sapwood",1.8f,36.05f,62,-17,48);
        Frame("Roots",1.63f,35.02f,52,12,43);
        Frame("Trunks",-1.24f,41.03f,-36,-22,63);
    }
    IEnumerator SunshowerProof(string path){
        const int w=StreetIndex.Sunshower;
        bool ok=true;
        void Verify(bool pass,string what){
            ok&=pass;
            Debug.Log("SUNSHOWER "+(pass?"PASS ":"FAIL ")+what);
        }
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var original=bike.sharedMesh;
        var position=bike.transform.position;
        var before=World;
        DirectTravel(w-1);
        Place(start,angle.y,angle.x);
        TapTab(2);
        yield return null;
        Verify(World==w&&Worlds==StreetIndex.Total&&EarthCode(w)=="earth-42"&&TravelSlot(14,true)==w&&
              !Refuge(w)&&sound.Audible(w)&&transform.position==start,"Tab, address, danger and ambience");
        Verify(showerAir.shader.isSupported&&showerSkin.shader.isSupported&&showerLeaves&&showerDepth&&
              !streetPaving.enabled&&pavingColliders[0].enabled&&bike.GetComponent<BoxCollider>().enabled&&
              bike.sharedMesh==original&&position==new Vector3(2.453f,-.072f*4.57f,4.57f),"slope, bicycle, canopy depth");
        PrepareVeil();
        Verify(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(s=>s.window)&&haunts[w].Exists(s=>!s.window),
               "window and road encounters");
        ShowerPhotos(path,1920);
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();Snap(path,"Menu",1440);CloseSettings(false);
        Verify(World==w&&sound.Audible(w)&&!streetPaving.enabled,"silent menu preview and restore");
        for(int i=0;i<22;i++)Advance(Vector3.forward,true,i==14,1f/60);
        var mid=transform.position;
        float up=gravity;
        for(int j=0;j<12;j++){
            TapTab(j+10);
            ok&=World==w%Worlds+1&&transform.position==mid&&gravity==up&&streetPaving.enabled==!OnRidge;
            DirectTravel(w);
            ok&=World==w&&transform.position==mid&&!streetPaving.enabled;
        }
        Verify(ok&&jumping&&up>0,"midair transfer and return");
        Place(start,0,0);
        for(int i=0;i<934;i++)Advance(Vector3.forward,true,i==198,1f/60);
        Verify(transform.position.z>51.3f&&body.isGrounded,"run, jump and end "+transform.position);
        DirectTravel(before);
        Verify(World==before&&streetPaving.enabled&&bike.sharedMesh==original&&position==bike.transform.position&&
               sound.Audible(before)&&Shader.GetGlobalFloat("_Season")==1+StreetIndex.Style(before),"original world restored");
        Debug.Log("SUNSHOWER CHECK "+ok);
        Application.Quit(ok?0:7);
    }
}
