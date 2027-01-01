using UnityEngine;
using V=UnityEngine.Vector3;
using System.Collections;

// Retain the original slot, shortcut and test entry point.
public partial class Walk {
    public void OpalViews(string path,int width){
        ShowWorld(StreetIndex.Futuro);
        GetComponent<CharacterController>().enabled=false;
        void View(string key,float x,float z,float yaw,float pitch,float fov=56){
            transform.position=new V(x,-.072f*z+.025f,z);
            eye.transform.localPosition=V.up*height;
            eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
            eye.fieldOfView=fov;
            Physics.SyncTransforms();
            Snap(path,"earth-303-"+key,width);
        }
        View("Arrival",start.x,start.z,angle.y,angle.x);
        View("Door",.23f,.75f,43,-12);
        View("Cabin",.22f,5.38f,79,-7);
        View("Shells",-1.67f,4.55f,-52,13,35);
        View("Canopy",1.15f,20,47,1,50);
        View("Pier",.26f,26.59f,-53,-14);
        View("Path",.47f,19,1,-4,58);
        View("Sea",0,51.45f,5,-9,58);
        View("Engine",0,51.45f,-14,-16,43);
        View("Sails",0,51.45f,29,-13,28);
        View("Carrier",0,51.45f,32.7f,-14.4f,14);
        View("Compass",.54f,46.6f,0,24,62);
        View("Return",-.15f,51.407f,180,-6);
        View("West",.57f,44.7f,-70,4);
        View("East",.03f,41,76,5);
        View("End",-.5f,-10,178,-7);
    }
    IEnumerator FuturoProof(string path){
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetTriptych")>=0){
            TriptychViews(path,1600);
            Application.Quit();
            yield break;
        }
        int w=StreetIndex.Futuro;
        DirectTravel(w);yield return null;
        var root=Street(w);
        bool ok=World==w&&EarthCode(w)=="earth-303"&&sound.Audible(w)&&
            root.GetComponentsInChildren<Traction>(true).Length==0&&!ponente&&
            !streetPaving.enabled&&pavingColliders[0].enabled&&dinamoSkin.shader.name=="Lane/Opal";
        int count=0,faces=0;
        foreach(var m in root.GetComponentsInChildren<MeshFilter>(true)){
            ok&=m.sharedMesh&&m.GetComponent<MeshRenderer>().sharedMaterial==dinamoSkin;
            count++;faces+=(int)m.sharedMesh.GetIndexCount(0)/3;
        }
        ok&=count>=15&&faces>=100000&&root.GetComponentsInChildren<Collider>(true).Length==0;
        OpalViews(path,1920);
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();yield return null;
        Snap(path,"Menu",1440);
        ok&=PickZone(Zone(w).center)==w;
        RevealCard(StreetIndex.Moor);
        ok&=selected==w&&PickZone(Zone(StreetIndex.Moor).center)==StreetIndex.Moor;
        Press(StreetIndex.Zone);Press(goButton);
        ok&=World==StreetIndex.Zone&&streetPaving.enabled&&sharedStreet[0].sharedMaterial==zoneSkin;
        OpenSettings();Press(w);Press(goButton);
        ok&=World==w&&!streetPaving.enabled&&sound.Audible(w)&&sharedStreet[0].sharedMaterial==dinamoSkin;
        yield return null;
        Place(start,0,0);
        for(int i=0;i<940;i++)Advance(V.forward,true,i==418,1f/60);
        ok&=transform.position.z>51.3f&&transform.position.z<51.8f&&body.isGrounded;
        Debug.Log($"FUTURO CHECK {ok} worlds={Worlds} end={transform.position} skin={dinamoSkin.name} meshes={count} faces={faces}");
        Application.Quit(ok?0:3);
    }
}
