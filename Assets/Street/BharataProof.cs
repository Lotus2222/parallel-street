using UnityEngine;
using System.Collections;

public partial class Walk {
    [HideInInspector] public Material bharataSkin;
    void LightBharata(){
        foreach(var tex in fellMaps)if(tex)Shader.SetGlobalTexture("_"+tex.name,tex);
        Shader.SetGlobalVector("_PallavaSun",SunAngle(StreetIndex.Bharata)*Vector3.back);
    }
#if UNITY_EDITOR
    public void BharataSetup(){
        proof=true;eye.GetComponent<Contact>().player=this;
        Survey(StreetIndex.Bharata-1);
    }
#endif
    public void BharataPhotos(string path,int width){
        void Look(string name,float x,float z,float turn,float tilt,float field=56){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(tilt,turn,0);
            eye.fieldOfView=field;
            depthWait=0;depthWorld=0;
            Snap(path,name,width);
        }
        Look("Street",start.x,start.z,angle.y,angle.x);
        Look("Fourteen",-1.41f,2.1f,73,0,61);
        Look("Home",.07f,2.28f,77,-4,57);
        Look("Gate",-.26f,-4.19f,178,-6,68);
        Look("Uphill",1.7f,-12.6f,202,-6,66);
        Look("Kiln",.64f,7.12f,-53,4,60);
        Look("Plants",.13f,9.63f,6,-4,58);
        Look("Portico",-.87f,14.94f,45,-4,60);
        Look("Icon",-1.04f,22.7f,90,-3,44);
        Look("Courtyard",1.18f,22.13f,-56,2,66);
        Look("Weaver",1.83f,28.32f,-23,4,64);
        Look("Tree",1.26f,33.45f,-23,-17,64);
        Look("Return",-1.82f,34.4f,178,-5,59);
        Look("Lower",-.24f,42.63f,2,-3,62);
        Look("Tank",.47f,51.5f,0,0,66);
        Look("Lotus",.17f,51.52f,-32,25,51);
        Look("Tower",1.15f,51.14f,-1,-13,37);
        Look("Carving",.08f,51.52f,-2,-18,24);
        Look("Hill",-1.95f,51.41f,46,-4,62);
        Look("Rock",1.56f,15.97f,-66,3,69);
        Look("Back",1.76f,51.45f,188,-8,64);
    }
    IEnumerator BharataProof(string path){
        int w=StreetIndex.Bharata;
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var original=bike.sharedMesh;
        var box=bike.GetComponent<BoxCollider>();
        var turn=bike.transform.rotation;
        bool Anchor()=>bike.sharedMesh==original&&bike.transform.position==new Vector3(2.453f,-.072f*4.57f,4.57f)&&
            bike.transform.rotation==turn&&box.enabled&&box.size==new Vector3(1.79f,1.07f,.45f);
        bool ok=true;
        void Check(bool result,string name){
            ok&=result;Debug.Log("BHARATA "+(result?"PASS ":"FAIL ")+name);
        }
        DirectTravel(w-1);Place(start,angle.y,angle.x);
        TapTab(2);yield return null;
        Check(World==w&&EarthCode(w)=="earth-700"&&TravelSlot(17,true)==w&&KeyName(w)=="Ctrl + '"&&
            TravelSlot(17,false)==0&&StreetIndex.Recording(w)==38&&sound.Audible(w)&&!Refuge(w),"slot, travel, hostile, audio");
        Check(Anchor()&&transform.position==start,"shared bicycle mesh, transform and collision");
        var basin=Street(w).GetComponentInChildren<BharataTank>();
        bool invert=GL.invertCulling;
        bool correct=bharataSkin.shader.isSupported&&basin&&Shader.GetGlobalFloat("_Season")==21;
        foreach(var mr in Street(w).GetComponentsInChildren<MeshRenderer>())correct&=mr.sharedMaterial==bharataSkin;
        Check(correct&&streetPaving.enabled&&pavingColliders[0].enabled&&bike.GetComponent<MeshRenderer>().sharedMaterial==bharataSkin,"Bharata town material, pool and original road");
        PrepareVeil();
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(site=>site.window)&&haunts[w].Exists(site=>!site.window),"ground and window encounters");
        body.enabled=false;
        BharataPhotos(path,1600);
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
            isolated&=World==w&&streetPaving.enabled&&pavingColliders[0].enabled&&Anchor()&&
                Shader.GetGlobalFloat("_Season")==21&&Street(w).activeInHierarchy;
            DirectTravel(i);
            int season=i<StreetIndex.FirstExtra?0:1+StreetIndex.Style(i);
            isolated&=World==i&&Anchor()&&!basin.HasView&&GL.invertCulling==invert&&!Street(w).activeInHierarchy&&Shader.GetGlobalFloat("_Season")==season;
            foreach(var surface in sharedStreet)if(surface)isolated&=surface.sharedMaterial!=bharataSkin;
        }
        Check(isolated,"round trips to all "+(Worlds-1)+" other streets");
        Debug.Log("BHARATA CHECK "+ok);
        Application.Quit(ok?0:8);
    }
}
