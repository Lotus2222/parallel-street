using System.Collections;
using UnityEngine;

public partial class Walk {
    // The old courtyard, skyline and pools as seen by someone on the street.
    IEnumerator CourtyardProof(string path){
        void View(string label,float x,float z,float heading,float tilt,float fov=60,int width=1664){
            Place(new Vector3(x,-z*.072f+.025f,z),heading,tilt);
            eye.fieldOfView=fov;
            Snap(path,label,width);
        }
        DirectTravel(3);yield return null;
        if(World!=3)throw new System.Exception("Dusk not active");
        View("Lane",-.56f,-1.14f,1.34f,-5,61,1920);
        View("Mural",.88f,-.8f,-23,-13,59,1920);
        View("Door",-.47f,1.04f,55,-4);
        View("Play",-.74f,4.95f,-61,-9,58,1920);
        View("Swing",1.2f,6.4f,-47,-13,69);
        View("Right",-.3f,7.58f,48,-6,72);
        View("Press",-.65f,12.73f,63,-3,58);
        View("Kiosk",1.69f,14.38f,71,-6,62);
        View("Yard",.34f,10.8f,3,-3);
        View("Middle",-.23f,20.45f,0,-7,63);
        View("House",.1f,21.95f,-51,-11,69);
        View("Back",-.53f,33.72f,181,-8,61);
        View("Walk",.2f,37.81f,0,-4,57,1920);
        View("Signal",0,51.45f,0,-6,65,1920);
        View("Evening",.36f,51.42f,0,-1,61,2048);
        View("Stop",0,51.42f,-9,19,39,1920);
        View("Spire",.17f,51.44f,-1,-4.73f,42,1920);
        View("South",-.71f,51.39f,-44,9,68);
        View("East",.7f,51.39f,47,8,68);
        View("Down",0,51.4f,3,24,65);
        View("Arch",.48f,48.84f,175,-10,64);
        View("Uphill",-.4f,10.76f,183,-7,62);
        var trolley=dusk.GetComponentInChildren<SignalTrolley>();
        if(!trolley)throw new System.Exception("Missing route 7");
        float error=0, wheelError=0;
        for(int i=0;i<168;i++){
            trolley.Animate(.25f*i);
            error=Mathf.Max(error,trolley.ContactError);
            foreach(var w in trolley.wheels)
                wheelError=Mathf.Max(wheelError,Mathf.Abs(w.position.y-.512f-SignalTrolley.curb));
        }
        trolley.Animate(20);
        var parked=trolley.transform.position;
        View("Arrival",-.28f,51.4f,-10,18,34,1920);
        trolley.Animate(23.99f);
        if(parked!=trolley.transform.position||error>.003f||wheelError>.001f)
            throw new System.Exception("Route 7 drift "+error+" "+wheelError);
        trolley.Animate(27.9f);
        View("Leaving",-.28f,51.4f,-10,18,34,1920);
        if(trolley.transform.position.x>parked.x-11)throw new System.Exception("Route 7 stationary");
        Debug.Log("TROLLEY CHECK 168 samples, pole error "+error+", tyre error "+wheelError);
        Debug.Log("COURTYARD CHECK 3");
        DirectTravel(10);yield return null;
        if(World!=10)throw new System.Exception("Palace not active");
        View("Baroque",-.56f,-1.14f,1.34f,-5,61,1920);
        View("NicheSide",-.26f,1.6f,-46,-1,54);
        View("Niche",1.51f,3.87f,-90,-1,54);
        View("LaneEnd",.47f,38.26f,0,2);
        View("Palace",0,51.41f,0,1.5f,63,1920);
        View("Basin",0,51.46f,0,10.6f,40,1920);
        View("Oblique",-2.11f,51.23f,20,13.5f,59);
        View("Detail",.58f,51.48f,-1.4f,9.96f,25,1920);
        yield return new WaitForSecondsRealtime(.39f);
        Snap(path,"Later",1920);
        Debug.Log("COURTYARD CHECK 10");
        Application.Quit();
    }
}
