using UnityEngine;
using System.Collections;

public partial class Walk {
    [HideInInspector] public Material gorgeSkin;
    internal bool GorgeMenuPreview=>settingsOpen||previewVeil;
    void LightGorge(){
        if(streetPaving)streetPaving.enabled=false;
        foreach(var tex in fellMaps)if(tex)Shader.SetGlobalTexture("_"+tex.name,tex);
        Shader.SetGlobalVector("_GorgeSun",SunAngle(StreetIndex.Gorge)*Vector3.back);
    }
#if UNITY_EDITOR
    public void GorgeSetup(){
        proof=true;eye.GetComponent<Contact>().player=this;
        Survey(StreetIndex.Gorge-1);
    }
#endif
    public void GorgePhotos(string path,int width){
        void Look(string name,float x,float z,float turn,float tilt,float field=56){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(tilt,turn,0);
            eye.fieldOfView=field;
            depthWait=0;depthWorld=0;
            Snap(path,name,width);
        }
        Look("Start",start.x,start.z,angle.y,angle.x);
        Look("A",-.17f,-3.76f,angle.y,angle.x);
        Look("Fourteen",-1.05f,2.16f,73,0);
        Look("Above",1.25f,-10,7,-7);
        Look("Inn",-.34f,-4.19f,-44,-9);
        Look("Hall",-.86f,.17f,-63,-2);
        Look("Galerie",1.35f,10.61f,-19,-18);
        Look("Wires",1.66f,16.86f,-7,-10);
        Look("Upper",-.65f,17.97f,68,-12);
        Look("Market",-1.36f,27.64f,31,-5);
        Look("Town",.01f,51.48f,9,-6,44);
        Look("Bridge",.61f,8.52f,-3,-5);
        Look("B",-.48f,25.46f,0,0);
        Look("UpRiver",1.11f,27.64f,-22,-16,62);
        Look("Through",.92f,32.62f,-91,-4);
        Look("Tenement",1.32f,20,-56,-21);
        Look("Hillside",-.48f,51.41f,-96,-9);
        Look("Downstream",1.2f,51.3f,83,-7);
        Look("West",-.8f,50.82f,-45,-14);
        Look("East",0,50.3f,45,-10);
        Look("Stair",-1.21f,47.96f,-112,-21);
        Look("Landing",1.25f,43.78f,-31,-4);
        Look("Break",1.59f,27.62f,-48,3);
        Look("Flight",.76f,18.94f,-91,-12);
        Look("Quay",.69f,45.81f,-12,-6);
        Look("FromSteps",-.68f,-8.7f,183,-16,62);
        Look("Windows",2.14f,18.77f,-42,-27,70);
        Look("Stalls",-1.41f,23.7f,14,-9,62);
        Look("Mark",-.54f,-11.54f,175,-10);
        Look("Tea",-1.32f,28.5f,61,0);
        Look("Lower",.57f,39,0,3);
        Look("Frame",0,47.22f,0,1);
        Look("Side",-.32f,32.52f,-72,0);
        Look("C",0,51.47f,0,0);
        Look("Left",-1.72f,51.47f,-25,12);
        Look("Right",1.72f,51.47f,21,12);
        Look("Steps",-1.94f,51.16f,-38,38);
        Look("Back",.51f,51.47f,179,-4);
        Look("Return",-1.68f,29.8f,181,-7);
        Look("SideBrick",1.95f,-12.89f,209,-27,65);
        Look("ArchCorner",1.61f,-13.31f,197,-31,66);
        Look("Threshold",-1.45f,-.46f,-61,16,55);
        Look("ThresholdNear",-2.33f,.48f,-72,29,65);
        Look("RightDoor",1.86f,3.55f,66,13,63);
        Look("Gap",1.86f,-5.72f,58,8,68);
        Look("LookUp",0,.05f,0,-67,58);
        Look("Awnings",-.33f,9.53f,-1,-77,68);
        Look("AwningLeft",-1.14f,16.82f,-85,-51,68);
        Look("AwningRight",.25f,12.82f,86,-50,64);
        Look("InnTiles",.68f,-1.97f,-83,-58,62);
        Look("Meter",-1.08f,1.69f,-52,-10,62);
        Look("Gable",-1.82f,37.89f,-115,-17,67);
        Look("AwningNear",1.46f,32.07f,79,-26,68);
        Look("Lintel",-1.85f,13.02f,-21,-41,58);
        Look("Lantern",-1.61f,16.82f,-133,-29,69);
        Look("RainRibs",-.52f,-1.81f,1,-50,61);
        Look("RainRibs2",.352f,-1.84f,1,-50,61);
        Look("RainRibs3",.105f,-1.72f,1,-50,61);
        Look("ViewStep",-.68f,.61f,-78,10,56);
        Look("BrickWall",1.03f,-12.66f,210,-31,56);
        Look("Gate",.28f,-9.72f,181,-14);
        var river=System.Array.Find(Street(StreetIndex.Gorge).GetComponentsInChildren<GorgeWater>(),m=>!m.Pavement);
        if(river){
            var wet=Street(StreetIndex.Gorge).GetComponentsInChildren<GorgeWater>();
            foreach(var view in wet)view.Reflections=false;
            Look("Still",.29f,51.47f,0,0,46.692f);
            foreach(var view in wet)view.Reflections=true;
        }
    }
    IEnumerator GorgeProof(string path){
        int w=StreetIndex.Gorge;
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var original=bike.sharedMesh;
        var box=bike.GetComponent<BoxCollider>();
        var turn=bike.transform.rotation;
        bool Anchor()=>bike.sharedMesh==original&&bike.transform.position==new Vector3(2.453f,-.072f*4.57f,4.57f)&&
            bike.transform.rotation==turn&&box.enabled&&box.size==new Vector3(1.79f,1.07f,.45f);
        bool ok=true;
        void Check(bool result,string name){
            ok&=result;Debug.Log("GORGE "+(result?"PASS ":"FAIL ")+name);
        }
        DirectTravel(w-1);Place(start,angle.y,angle.x);
        TapTab(2);yield return null;
        Check(World==w&&EarthCode(w)=="earth-175"&&TravelSlot(17,true)==w&&KeyName(w)=="Ctrl + '"&&
            TravelSlot(17,false)==0&&StreetIndex.Recording(w)==43&&sound.Audible(w)&&!Refuge(w),"slot, travel, hostile, audio");
        Check(Anchor()&&transform.position==start,"shared bicycle mesh, transform and collision");
        var basin=System.Array.Find(Street(w).GetComponentsInChildren<GorgeWater>(),m=>!m.Pavement);
        bool invert=GL.invertCulling;
        bool correct=gorgeSkin.shader.isSupported&&basin&&Shader.GetGlobalFloat("_Season")==21;
        foreach(var mr in Street(w).GetComponentsInChildren<MeshRenderer>())correct&=mr.sharedMaterial==gorgeSkin||mr.sharedMaterial.shader.name=="Lane/GorgeRiver";
        Check(correct&&!streetPaving.enabled&&pavingColliders[0].enabled&&bike.GetComponent<MeshRenderer>().sharedMaterial==gorgeSkin,"Gorge river and original road colliders");
        PrepareVeil();
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(site=>site.window)&&haunts[w].Exists(site=>!site.window),"ground and window encounters");
        foreach(float z in new[]{start.z,25.46f,51.47f}){
            Place(new Vector3(.15f,-.072f*z+.025f,z),-7,3);
            var before=transform.position;var r=eye.transform.rotation;
            DirectTravel(StreetIndex.Portico);
            bool clear=sound.GorgeQuiet;
            DirectTravel(w);
            Check(before==transform.position&&eye.transform.rotation==r&&clear&&Anchor()&&sound.Audible(w),"return and audio at z="+z);
        }
        body.enabled=false;
        GorgePhotos(path,1600);
        Check(basin&&basin.HasView&&GL.invertCulling==invert,"reflection renders and restores winding");
        body.enabled=true;
        Place(start,angle.y,angle.x);
        OpenSettings();Snap(path,"Menu",1440);CloseSettings(false);
        Check(World==w&&Anchor()&&sound.Audible(w)&&!basin.HasView,"menu round trip and mirror release");
        for(int i=0;i<22;i++)Advance(Vector3.forward,true,i==14,1f/60);
        var mid=transform.position;
        float up=gravity;bool jumped=up>0&&jumping;
        for(int j=0;j<20;j++){
            TapTab(5+j);
            jumped&=World==w%Worlds+1&&transform.position==mid&&gravity==up&&Anchor();
            DirectTravel(w);
            jumped&=World==w&&transform.position==mid&&gravity==up&&Anchor();
        }
        Check(jumped,"twenty airborne switches");
        for(int s=-1;s<=1;s++){
            Place(new Vector3(s*1.63f,start.y,start.z),180,0);
            for(int i=0;i<310;i++)Advance(Vector3.forward,true,i==174,1f/60);
            Check(body.isGrounded&&transform.position.z> -13.825f&&transform.position.z< -13.27f,"gate "+transform.position);
            Place(new Vector3(s*1.63f,start.y,start.z),0,0);
            for(int i=0;i<960;i++)Advance(Vector3.forward,true,i==247||i==813,1f/60);
            Check(body.isGrounded&&transform.position.z>51.26f&&transform.position.z<51.8f,"square "+transform.position);
        }
        DirectTravel(StreetIndex.Portico);
        Check(Anchor()&&bike.GetComponent<MeshRenderer>().sharedMaterial==porticoSkin&&Shader.GetGlobalFloat("_Season")!=21&&!Street(w).activeInHierarchy,"exit and restore");
        // Exercise every pair from a fixed, unobstructed point. This also
        // covers worlds which hide the shared road or use their own collider.
        Place(start,angle.y,angle.x);
        bool isolated=true;
        for(int i=1;i<=Worlds;i++){
            if(i==w)continue;
            DirectTravel(w);
            isolated&=World==w&&!streetPaving.enabled&&pavingColliders[0].enabled&&Anchor()&&
                Shader.GetGlobalFloat("_Season")==21&&Street(w).activeInHierarchy;
            DirectTravel(i);
            int season=i<StreetIndex.FirstExtra?0:1+StreetIndex.Style(i);
            isolated&=World==i&&Anchor()&&!basin.HasView&&GL.invertCulling==invert&&!Street(w).activeInHierarchy&&Shader.GetGlobalFloat("_Season")==season;
            foreach(var surface in sharedStreet)if(surface)isolated&=surface.sharedMaterial!=gorgeSkin;
        }
        Check(isolated,"round trips to all "+(Worlds-1)+" other streets");
        Debug.Log("GORGE CHECK "+ok);
        Application.Quit(ok?0:8);
    }
}
