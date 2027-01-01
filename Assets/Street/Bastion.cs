using UnityEngine;
using System.Collections;

public partial class Walk {
    [HideInInspector] public Material bastionSkin;
    bool OnFort=>World==StreetIndex.Bastion;
    void LightFort(){
        if(streetPaving)streetPaving.enabled=false;
        foreach(var tex in fellMaps)if(tex)Shader.SetGlobalTexture("_"+tex.name,tex);
        Shader.SetGlobalVector("_FortSun",SunAngle(StreetIndex.Bastion)*Vector3.back);
    }
    void FortJourney(float t,float k,ref float x,ref float z,ref float look,ref float tilt){
        float Ease(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        // Start far enough back to see the wheelhouse. Follow the old
        // road at eye height, keeping the statue reveal for the last bend.
        float cafe=Ease(.93f,3.13f)-Ease(3.75f,5.94f);
        float shop=Ease(5.88f,8.09f)-Ease(8.43f,10.29f);
        float tap=Ease(10.18f,11.78f)-Ease(12.12f,14.31f);
        float wing=Ease(14.21f,15.54f)-Ease(15.89f,17.8f);
        float end=Ease(17.62f,21.39f);
        z+=3.98f*Mathf.SmoothStep(0,1,k)-3.14f*(1-Ease(.61f,4.1f));
        x+=1.18f*cafe-1.29f*shop+1.07f*tap;
        look=1.2f-77*cafe+76*shop-85*tap+33*wing-3.9f*end;
        tilt=-14+10*cafe-7*shop-9*tap+8*wing+12*Ease(14.99f,17.83f)-15*end;
        eye.fieldOfView=66-5*cafe+2*tap+2*shop-9*Ease(14.93f,19.94f);
    }
#if UNITY_EDITOR
    public void FortSetup(){
        proof=true;
        eye.GetComponent<Contact>().player=this;
        Survey(StreetIndex.Bastion-1);
    }
#endif
    public void FortPhotos(string path,int width){
        void Frame(string name,float x,float z,float turn,float tilt,float fov){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(tilt,turn,0);
            eye.fieldOfView=fov;
            Snap(path,name,width);
        }
        Frame("Lane",-.56f,-1.14f,1.34f,-3,56);
        Frame("Entry",.55f,-3.2f,0,-9,67);
        Frame("Home",-1.45f,2.49f,72,-6,64);
        Frame("Door",1.03f,3.26f,81,0,49);
        Frame("Plate",2.21f,2.68f,73,-7,36);
        Frame("Cafe",1.22f,2.72f,-76,-5,59);
        Frame("Hatch",-1.18f,3.37f,-90,2,46);
        Frame("Cab",.11f,-1.91f,-48,-1,56);
        Frame("Sign",-.57f,6,-84,-18,42);
        Frame("Lid",.18f,3.26f,-22,37,48);
        Frame("Tarmac",-.33f,10.1f,0,36,54);
        Frame("Garage",-.81f,15.55f,84,-4,56);
        Frame("Diesel",1.68f,14.21f,72,14,45);
        Frame("Steel",.32f,10.2f,-6,-11,61);
        Frame("Span",.25f,16.6f,2,-12,59);
        Frame("Water",1.61f,24.59f,-79,-17,66);
        Frame("Valve",-1.23f,26.77f,-92,7,51);
        Frame("Yard",-.37f,25.12f,2,-6,56);
        Frame("Sideyard",.61f,32.41f,90,-7,56);
        Frame("Backlot",-1.12f,32.17f,-89,-4,56);
        Frame("Stairs",.54f,29.36f,55,-13,59);
        Frame("Lookout",.75f,34.61f,0,-7,54);
        Frame("Crossing",-.68f,39.22f,-3,-3,62);
        Frame("Surveyor",-.37f,48.34f,-3,-12,55);
        Frame("Liberty",.21f,51.41f,-3,-17,52);
        Frame("Fortress",-.61f,51.42f,-3,-18.7f,47);
        Frame("Gown",-.32f,51.41f,-2,-8,19);
        Frame("Face",.27f,51.49f,2,-15.5f,19);
        Frame("Eyes",.41f,51.47f,2,-16.4f,12.6f);
        Frame("Crown",.24f,51.43f,2,-17.7f,17);
        Frame("Portrait",.12f,51.45f,1.88f,-16.34f,8.9f);
        Frame("Torch",-.21f,51.35f,-7,-35,19);
        Frame("Winch",.28f,51.49f,-10,-26,21);
        Frame("Mesa",-.2f,51.47f,-2,-15,55);
        Frame("Works",.25f,51.47f,-29,-6,35);
        Frame("Forecourt",-.33f,51.47f,-1,-12,62);
        Frame("Skyline",.16f,51.48f,29,-5,34);
        Frame("Dunes",-.21f,51.51f,0,13,55);
        Frame("Cars",0,51.48f,3,14,28);
        Frame("Pickup",.77f,51.47f,-16,17,16);
        Frame("Overlook",.61f,51.47f,-3,-14,63);
        Frame("Hauler",-1.5f,15.43f,84,-29,68);
        Frame("Trawler",.88f,-4.33f,0,-19,65);
        Frame("Hull",.32f,3.7f,-6,-33,67);
        Frame("Masts",-.21f,-9.12f,0,-17,54);
        Frame("Towers",-.12f,-3.12f,27,-36,72);
        Frame("Loft",.4f,6.11f,-93,-33,79);
        Frame("Deckhouse",-.14f,-9.55f,3,-23,36);
        Frame("Cisterns",1.14f,31.26f,-114,-40,79);
        Frame("Hangar",-1.2f,24.55f,76,-20,67);
        Frame("Watch",-.33f,28.75f,11,-29,70);
        Frame("Return",.44f,50.97f,180,-6,58);
        Frame("Alley",.64f,30.11f,187,-6,55);
        Frame("Cable",-.07f,14.73f,3,-33,61);
        Frame("Stalls",1.92f,12.23f,-70,-5,60);
        Frame("Decks",.08f,7.775f,-2,-12,57);
        Frame("Well",1.06f,21.816f,-56,-17,64);
        Frame("Forge",-.32f,12.231f,45,-21,69);
        Frame("Reef",-.43f,22.55f,68,-14,62);
        Frame("Pods",1.533f,35.63f,-74,-18,64);
        Frame("Temper",1.96f,8.83f,68,-3,49);
        Frame("Barbs",-1.931f,8.967f,-78,-9,61);
        Frame("Concertina",1.59f,-1.42f,91,-16,57);
        Frame("Weld",.69f,1.76f,107,-23,59);
        Frame("Wires",-1.871f,-2.47f,-70,-16,69);
        Frame("Scrap",-.02f,5.648f,36,1,55);
        Frame("Lock",2.335f,3.399f,77,11,39);
        Frame("Throttle",-1.006f,20.799f,-19,-21,67);
        Frame("Aerie",-.491f,8.474f,111,-40,79);
        Frame("Gantry",.744f,11.65f,8,-24,61);
        Frame("Drydock",.39f,-6.842f,1,-15,68);
        Frame("Plant",.61f,17.86f,-46,-30,76);
        Frame("Outlet",-1.716f,26.44f,-92,11,36);
        Frame("Pressure",1.935f,25.42f,-84,-27,76);
        Frame("Counter",-.41f,13.02f,-80,1,52);
        Frame("Sentries",-.67f,34.484f,52,-15,67);
        Frame("Mooring",.113f,12.118f,-24,-32,63);
        Frame("Chips",2.27f,-1.688f,85,-28,41);
        Frame("Rebar",1.72f,9.524f,82,2,52);
        Frame("Hinge",2.27f,4.37f,109,2,42);
        Frame("Bypass",.54f,25.66f,0,-14,71);
        Frame("Gate",-.3f,-6.59f,180,-16,61);
        Frame("Palace",-.12f,-2.512f,180,-30,56);
        Frame("Kiln",.421f,-5.148f,181,-37,52);
        Frame("Founders",.012f,-1.491f,180,-36.5f,30);
        Frame("Apron",-1.287f,-9.201f,178,-48,65);
        Frame("Flank",1.842f,32.413f,90,-11,56);
        Frame("Lift",.424f,32.447f,89,-35,65);
        Frame("Yards",1.418f,32.59f,-90,-26,63);
        Frame("Piers",1.457f,43.21f,96,-31,66);
        Frame("Uphill",.342f,4.965f,180,-26,64);
        Frame("Wicket",1.215f,-3.14f,52,-6,67);
        Frame("Splinter",1.898f,-1.366f,88,4,54);
        Frame("Guard",1.39f,-.254f,42,-18,66);
        Frame("Workshop",-.947f,14.126f,69,-16,64);
        Frame("Freeport",-.042f,39.36f,-2,-12,58);
        Frame("Lamps",-.541f,.025f,17,-1,61);
    }
    IEnumerator FortProof(string path){
        const int w=StreetIndex.Bastion;
        bool ok=true;
        void Check(bool v,string message){ok&=v;Debug.Log("FORT "+(v?"PASS ":"FAIL ")+message);}
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var mesh=bike.sharedMesh;var location=bike.transform.position;int saved=World;
        DirectTravel(w-1);Place(start,angle.y,angle.x);TapTab(2);
        yield return null;
        Check(OnFort&&Worlds==StreetIndex.Total&&StreetIndex.Recording(w)==41&&EarthCode(w)=="earth-79"&&w==17&&
            !Refuge(w)&&sound.Audible(w)&&transform.position==start,"transfer from orchard");
        Check(bastionSkin.shader.isSupported&&fellMaps!=null&&
            !streetPaving.enabled&&pavingColliders[0].enabled&&bike.GetComponent<BoxCollider>().enabled&&
            bike.sharedMesh==mesh&&location==new Vector3(2.453f,-.072f*4.57f,4.57f),"original grade and bicycle");
        PrepareVeil();
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(s=>s.window)&&haunts[w].Exists(s=>!s.window),"window and road routes");
        FortPhotos(path,1920);
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();Snap(path,"Menu",1440);CloseSettings(false);
        Check(OnFort&&sound.Audible(w)&&!streetPaving.enabled,"silent preview and return");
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
        Debug.Log("BASTION CHECK "+ok);Application.Quit(ok?0:7);
    }
}
