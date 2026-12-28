using System.Collections;
using UnityEngine;
public partial class Walk {
#if UNITY_EDITOR
    public void RidgeSetup(){
        proof=true;
        eye.GetComponent<Contact>().player=this;
        Survey(StreetIndex.Shambhala-1);
    }
#endif
    public void RidgePhotos(string path,int width){
        void Frame(string name,float x,float z,float turn,float tilt,float fov){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(tilt,turn,0);
            eye.fieldOfView=fov;
            Snap(path,name,width);
        }
        Frame("Lane",-.56f,-1.14f,1.34f,-3,56);
        Frame("Home",-1.2f,1.31f,61,-4,64);
        Frame("Door",.65f,2.91f,80,1,51);
        Frame("Garden",.74f,-1.32f,56,21,49);
        Frame("Path",-.78f,5.1f,4,21,62);
        Frame("Wheels",-.93f,10.5f,59,-2,59);
        Frame("Flags",.15f,13.53f,-5,-13,60);
        Frame("Temple",-1.42f,21.04f,71,-9,68);
        Frame("Shrine",1.11f,23.6f,89,-4,47);
        Frame("Portrait",2.23f,23.6f,90,-17,27);
        Frame("Lamps",1.61f,22.21f,74,-9,34);
        Frame("Square",.55f,31.4f,-6,-8,62);
        Frame("Terrace",-1.45f,39.2f,0,8,63);
        Frame("Bell",-1.63f,46.12f,-27,-7,55);
        Frame("Bronze",-2.03f,47.27f,-39,-11,53);
        Frame("Palace",-.6f,51.52f,3,-5,34);
        Frame("Peak",-.6f,51.5f,1,-7,65);
        Frame("Gulf",.63f,51.52f,29,27,67);
        Frame("Return",.69f,48.13f,183,-6,63);
        Frame("Uphill",.21f,-13.58f,181,-9,60);
        Frame("Gate",0,-9.66f,180,-9,58);
        for(int j=-3;j<=3;j++){
            float x=.68f*j,z=-13.58f+.123f*j;
            float yaw=180+Mathf.Atan2(x,z+15.24f)*Mathf.Rad2Deg;
            Frame("Jamb"+(j+3),x,z,yaw,-6,62);
        }
    }
    IEnumerator RidgeProof(string path){
        const int w=StreetIndex.Shambhala;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-ridgeGate")>=0){
            DirectTravel(w);yield return null;
            Time.captureFramerate=30;
            body.enabled=false;eye.enabled=false;
            for(int i=0;i<180;i++){
                float t=i/179f;
                float ramp=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.46f,t));
                float x=1.96f*Mathf.Sin(2*Mathf.PI*t)*Mathf.Sin(Mathf.PI*t);
                float z=-8.65f-5.244f*ramp+1.36f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.81f,1,t));
                transform.position=new Vector3(x,-.072f*z+.025f,z);
                eye.transform.localPosition=Vector3.up*(height+.013f*Mathf.Sin(7*t*Mathf.PI));
                eye.fieldOfView=58;
                eye.transform.localRotation=Quaternion.Euler(-7+10*ramp,180+Mathf.Atan2(x,z+15.26f)*Mathf.Rad2Deg,0);
                Snap(path,"Gate"+i.ToString("D3"),1280);
                yield return null;
            }
            Debug.Log("RIDGE GATE 180");Application.Quit(0);yield break;
        }
        bool ok=true;
        void Check(bool v,string message){ok&=v;Debug.Log("RIDGE "+(v?"PASS ":"FAIL ")+message);}
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var mesh=bike.sharedMesh;var location=bike.transform.position;int saved=World;
        DirectTravel(w-1);Place(start,angle.y,angle.x);TapTab(2);
        yield return null;
        Check(OnRidge&&Worlds==StreetIndex.Total&&EarthCode(w)=="earth-108"&&TravelSlot(15,true)==w&&
            !Refuge(w)&&sound.Audible(w)&&transform.position==start,"transfer from Sunshower");
        Check(ridgeSkin.shader.isSupported&&ridgeAir.shader.isSupported&&ridgeArt&&showerLeaves&&
            !streetPaving.enabled&&pavingColliders[0].enabled&&bike.GetComponent<BoxCollider>().enabled&&
            bike.sharedMesh==mesh&&location==new Vector3(2.453f,-.072f*4.57f,4.57f),"original grade and bicycle");
        PrepareVeil();
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(s=>s.window)&&haunts[w].Exists(s=>!s.window),"window and road routes");
        RidgePhotos(path,1920);
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();Snap(path,"Menu",1440);CloseSettings(false);
        Check(OnRidge&&sound.Audible(w)&&!streetPaving.enabled,"silent preview and return");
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
        Debug.Log("SHAMBHALA CHECK "+ok);Application.Quit(ok?0:7);
    }
}
