using UnityEngine;
using System.Collections;

public partial class Walk {
    [HideInInspector] public Material arlesSkin;
    [HideInInspector] public Texture2D arlesNight,arlesGround,arlesStone,arlesStars,arlesTurn,arlesLight;
    void LightArles(){
        Shader.SetGlobalTexture("_ArlesLight",arlesLight);
        Shader.SetGlobalTexture("_ArlesNight",arlesNight);
        Shader.SetGlobalTexture("_ArlesStars",arlesStars);
        Shader.SetGlobalTexture("_ArlesTurn",arlesTurn);
        Shader.SetGlobalTexture("_ArlesGround",arlesGround);
        Shader.SetGlobalTexture("_ArlesStone",arlesStone);
    }
#if UNITY_EDITOR
    public void ArlesSetup(){
        proof=true;eye.GetComponent<Contact>().player=this;
        Survey(StreetIndex.Arles-1);
    }
#endif
    public void ArlesPhotos(string path,int width){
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
        Look("Cafe",1.54f,-2.7f,-44,-6,63);
        Look("TerraceWide",1.80f,-2.9f,-37,-6,66);
        Look("Terrace",-.47f,2.2f,-52,0,61);
        Look("Table",-1.85f,6.3f,-76,9,57);
        Look("Flowers",.93f,6.34f,143,6,52);
        Look("Sign",1.01f,9.5f,-110,-15,63);
        Look("Arcade",-.06f,12.87f,-142,-9,60);
        Look("Ascent",.22f,-13.42f,180,-6,56);
        Look("Bend",1.69f,-13.39f,184,-5,43);
        Look("Foothills",-.22f,-13.45f,180,-9,32);
        Look("EndStreet",-1.6f,-2.5f,177,-9,66);
        Look("FromLeft",-1.6f,-12.96f,175,-5,59);
        Look("Oil",1.87f,46.88f,47,39,67);
        Look("Embers",.42f,26.16f,34,7,62);
        Look("Windows",1.04f,23.38f,83,-8,66);
        Look("Gold",-1.72f,5.35f,-76,-14,71);
        Look("Gate",.27f,-7.8f,180,-7,68);
        Look("Grille",-.15f,-9.63f,180,3,60);
        Look("Latch",.28f,-12.2f,188,21,67);
        Look("Hinge",1.53f,-10.64f,151,8,70);
        Look("FenceEdge",1.28f,-13.47f,180,33,74);
        Look("Up",-.56f,-12.53f,182,-6,65);
        Look("Village",-.8f,11.21f,2,-5,64);
        Look("Lane",1.1f,19.93f,-5,-5,66);
        Look("Corner",-1.86f,23.3f,64,-2,61);
        Look("Sunflowers",-1.72f,1.60f,-69,14,40);
        Look("Forum",-.91f,-2.25f,-22,-3,63);
        Look("Seating",-1.27f,-2.34f,-48,6,51);
        Look("Chairs",-1.62f,1.88f,-62,9,57);
        Look("TerraceLong",-1.19f,-1.43f,-28,1,68);
        Look("Bentwood",-1.68f,6.84f,-86,13,51);
        Look("ChairBack",-.28f,4.81f,-75,6,49);
        Look("Rhone",.87f,51.45f,0,1,52);
        Look("Return",-1.08f,26.8f,178,-6,69);
        Look("Square",-.62f,33.28f,-5,-7,65);
        Look("Quay",.84f,43.9f,-1,-3,69);
        Look("Lamp",-.8f,44.62f,38,6,63);
        Look("Lamplight",-.83f,43.9f,5,1,69);
        Look("Halo",.86f,46.06f,40,26,59);
        Look("Shore",0,39.3f,2,-7,76);
        Look("Gaslit",.8f,15.98f,-38,3,58);
        Look("River",.47f,51.3f,0,-9,62);
        Look("Panorama",-.1f,49.67f,1,-7,67);
        Look("Boats",1.27f,51.47f,-15,8,50);
        Look("Eddies",1.05f,50.6f,3,-19,64);
        Look("Roofline",-1.3f,1.2f,-18,-29,78);
        Look("Tower",.5f,51.3f,-7,-4,32);
        Look("Bank",1.7f,51.42f,78,-4,70);
        Look("Back",1.49f,51.46f,185,-7,68);
    }
    IEnumerator ArlesProof(string path){
        int w=StreetIndex.Arles;
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var original=bike.sharedMesh;
        var box=bike.GetComponent<BoxCollider>();
        var turn=bike.transform.rotation;
        bool Anchor()=>bike.sharedMesh==original&&bike.transform.position==new Vector3(2.453f,-.072f*4.57f,4.57f)&&
            bike.transform.rotation==turn&&box.enabled&&box.size==new Vector3(1.79f,1.07f,.45f);
        bool ok=true;
        void Check(bool result,string name){
            ok&=result;Debug.Log("ARLES "+(result?"PASS ":"FAIL ")+name);
        }
        DirectTravel(w-1);Place(start,angle.y,angle.x);
        TapTab(2);yield return null;
        Check(World==w&&EarthCode(w)=="earth-1888"&&TravelSlot(18,true)==w&&KeyName(w)=="Ctrl + ,"&&
            TravelSlot(18,false)==0&&StreetIndex.Recording(w)==39&&sound.Audible(w)&&!Refuge(w),"slot, travel, hostile, audio");
        Check(Anchor()&&transform.position==start,"shared bicycle mesh, transform and collision");
        bool correct=arlesSkin.shader.isSupported&&arlesNight&&arlesStars&&arlesTurn&&arlesLight&&arlesGround&&arlesStone&&Shader.GetGlobalFloat("_Season")==22;
        bool halos=false,mountains=false,road=false,grille=false;
        foreach(var mr in Street(w).GetComponentsInChildren<MeshRenderer>()){
            if(mr.name=="AR Painted haloes"){
                halos=mr.sharedMaterial.shader.name=="Lane/ArlesHalo"&&mr.sharedMaterial.shader.isSupported;
            }else correct&=mr.sharedMaterial==arlesSkin;
            if(mr.name=="AR Les Alpilles de minuit")mountains=true;
            if(mr.name=="AR Route des Alpilles")road=true;
            if(mr.name=="AR Grille des Alpilles"){
                var b=mr.bounds;
                grille=b.min.x< -4.8f&&b.max.x>4.95f&&b.max.z<=-13.825f&&b.max.z> -13.87f&&
                    b.min.y<1.008f&&b.max.y>2.5f&&!mr.GetComponent<Collider>();
            }
        }
        Check(grille,"closed grille at shared uphill limit without extra collision");
        Check(halos&&mountains&&road,"lamp haloes, winding road and mountains");
        Check(correct&&streetPaving.enabled&&pavingColliders[0].enabled&&bike.GetComponent<MeshRenderer>().sharedMaterial==arlesSkin,"Arles town material, night sky and original road");
        PrepareVeil();
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(site=>site.window)&&haunts[w].Exists(site=>!site.window),"ground and window encounters");
        body.enabled=false;
        ArlesPhotos(path,1600);
        body.enabled=true;
        Place(start,angle.y,angle.x);
        OpenSettings();Snap(path,"Menu",1440);CloseSettings(false);
        Check(World==w&&Anchor()&&sound.Audible(w),"menu round trip and audio");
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
        Check(Anchor()&&bike.GetComponent<MeshRenderer>().sharedMaterial==porticoSkin&&Shader.GetGlobalFloat("_Season")!=22&&!Street(w).activeInHierarchy,"exit and restore");
        // Exercise every pair from a fixed, unobstructed point. This also
        // covers worlds which hide the shared road or use their own collider.
        Place(start,angle.y,angle.x);
        bool isolated=true;
        for(int i=1;i<=Worlds;i++){
            if(i==w)continue;
            DirectTravel(w);
            isolated&=World==w&&streetPaving.enabled&&pavingColliders[0].enabled&&Anchor()&&
                Shader.GetGlobalFloat("_Season")==22&&Street(w).activeInHierarchy;
            DirectTravel(i);
            int season=i<StreetIndex.FirstExtra?0:1+StreetIndex.Style(i);
            isolated&=World==i&&Anchor()&&!Street(w).activeInHierarchy&&Shader.GetGlobalFloat("_Season")==season;
            foreach(var surface in sharedStreet)if(surface)isolated&=surface.sharedMaterial!=arlesSkin;
        }
        Check(isolated,"round trips to all "+(Worlds-1)+" other streets");
        Debug.Log("ARLES CHECK "+ok);
        Application.Quit(ok?0:8);
    }
}