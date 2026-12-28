using UnityEngine;
using System.Collections;

public partial class Walk {
    [HideInInspector] public Material woodcutSkin;
    public void ExpressionPhotos(string path,int width){
        void Look(string name,float x,float z,float turn,float tilt,float field=56){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(tilt,turn,0);
            eye.fieldOfView=field;
            depthWait=0;depthWorld=0;
            Snap(path,name,width);
        }
        Look("Street",start.x,start.z,angle.y,angle.x);
        Look("Fourteen",-1.29f,2.86f,86,1,62);
        Look("Sign",.58f,1.76f,-49,-22,59);
        Look("Gate",.29f,-3.11f,179,-13,59);
        Look("Weavers",-1.98f,-12.41f,168,-16,67);
        Look("Moon",.46f,7.56f,-2,-19,59);
        Look("Wall",-1.54f,9.37f,59,-13,64);
        Look("Thorns",-1.23f,14.14f,14,-9,58);
        Look("Cut",1.75f,25.52f,-14,21,65);
        Look("Lane",-.81f,29.06f,6,-6,57);
        Look("Return",-1.38f,33.76f,173,-8,62);
        Look("Lower",.43f,41.42f,-5,-4,57);
        Look("Tower",.42f,50.7f,1,-11,59);
        Look("Dial",-.46f,51.45f,7,-21,34);
        Look("Square",1.55f,51.33f,-38,5,62);
        Look("Back",1.47f,50.2f,188,-8,64);
        Look("High",.45f,11.52f,-2,-57,66);
    }
    IEnumerator ExpressionismProof(string path){
        int w=StreetIndex.Expressionism;
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var original=bike.sharedMesh;
        var box=bike.GetComponent<BoxCollider>();
        var turn=bike.transform.rotation;
        bool Anchor()=>bike.sharedMesh==original&&bike.transform.position==new Vector3(2.453f,-.072f*4.57f,4.57f)&&
            bike.transform.rotation==turn&&box.enabled&&box.size==new Vector3(1.79f,1.07f,.45f);
        bool ok=true;
        void Check(bool result,string name){
            ok&=result;Debug.Log("EXPRESSIONISM "+(result?"PASS ":"FAIL ")+name);
        }
        DirectTravel(w-1);Place(start,angle.y,angle.x);
        TapTab(2);yield return null;
        Check(World==w&&EarthCode(w)=="earth-1920"&&TravelSlot(16,true)==w&&KeyName(w)=="Ctrl + ;"&&
            TravelSlot(16,false)==0&&StreetIndex.Recording(w)==37&&sound.Audible(w)&&!Refuge(w),"slot, travel, hostile, audio");
        Check(Anchor()&&transform.position==start,"shared bicycle mesh, transform and collision");
        bool correct=woodcutSkin.shader.isSupported&&woodcutSkin.GetTexture("_Cuts")&&Shader.GetGlobalFloat("_Season")==20;
        foreach(var mr in Street(w).GetComponentsInChildren<MeshRenderer>())correct&=mr.sharedMaterial==woodcutSkin;
        Check(correct&&streetPaving.enabled&&pavingColliders[0].enabled&&bike.GetComponent<MeshRenderer>().sharedMaterial==woodcutSkin,"woodcut skin and painted shadows");
        PrepareVeil();
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(site=>site.window)&&haunts[w].Exists(site=>!site.window),"ground and window encounters");
        body.enabled=false;
        ExpressionPhotos(path,1600);
        body.enabled=true;
        Place(start,angle.y,angle.x);
        OpenSettings();Snap(path,"Menu",1440);CloseSettings(false);
        Check(World==w&&Anchor()&&sound.Audible(w),"menu round trip");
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
        Check(Anchor()&&bike.GetComponent<MeshRenderer>().sharedMaterial==porticoSkin&&Shader.GetGlobalFloat("_Season")!=20&&!Street(w).activeInHierarchy,"exit and restore");
        // Exercise every pair from a fixed, unobstructed point. This also
        // covers worlds which hide the shared road or use their own collider.
        Place(start,angle.y,angle.x);
        bool isolated=true;
        for(int i=1;i<=Worlds;i++){
            if(i==w)continue;
            DirectTravel(w);
            isolated&=World==w&&streetPaving.enabled&&pavingColliders[0].enabled&&Anchor()&&
                Shader.GetGlobalFloat("_Season")==20&&Street(w).activeInHierarchy;
            DirectTravel(i);
            int season=i<StreetIndex.FirstExtra?0:1+StreetIndex.Style(i);
            isolated&=World==i&&Anchor()&&!Street(w).activeInHierarchy&&Shader.GetGlobalFloat("_Season")==season;
            foreach(var surface in sharedStreet)if(surface)isolated&=surface.sharedMaterial!=woodcutSkin;
        }
        Check(isolated,"round trips to all "+(Worlds-1)+" other streets");
        Debug.Log("EXPRESSIONISM CHECK "+ok);
        Application.Quit(ok?0:8);
    }
}
